using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using LibreHardwareMonitor.Hardware;
using Microsoft.Win32;

namespace ONYX.App.Services;

public sealed class FanControlHub : IDisposable
{
	private static readonly string[] BuiltinNames = { "Silent", "Standard", "Advanced" };

	private static readonly (double T, double P)[] SilentCurve =
	{
		(35, 0), (45, 25), (55, 40), (62, 55), (70, 70), (78, 85), (86, 100), (94, 100),
	};

	private static readonly (double T, double P)[] StandardCurve =
	{
		(35, 20), (45, 35), (55, 50), (63, 65), (72, 82), (80, 95), (88, 100), (95, 100),
	};

	private static readonly (double T, double P)[] AdvancedCurve =
	{
		(30, 25), (40, 40), (50, 55), (58, 70), (66, 85), (74, 100), (82, 100), (90, 100),
	};

	private static readonly string[] ConflictExes =
	{
		"FanControl", "MSIAfterburner", "RivaTuner", "EVGA.PrecisionX.Srv", "EVGA Precision X1", "iCUE",
		"GTLive", "GPU Tweak", "NZXT CAM", "SapphireTriXX", "TriXX", "AORUS Engine", "RazerCortex",
	};

	private sealed class FanInfo
	{
		public string Id = "";
		public string Name = "";
		public string Group = "";
		public string GpuModel = "";
		public bool CanControl;
		public double? Rpm;
		public double? Duty;
		public double ControlMin;
		public double ControlMax = 100.0;
		public string Aio = "";
		public string AioReason = "";
	}

	private sealed class SourceInfo
	{
		public string Id = "";
		public string Name = "";
		public double? Value;
	}

	private sealed class FanSettings
	{
		public bool Enabled;
		public string Mode = "curve";
		public string SourceId = "";
		public double MinTemp = 40.0;
		public double MinPct = 20.0;
		public double MaxTemp = 75.0;
		public double MaxPct = 100.0;
		public double FixedPct = 50.0;
		// Duty slew limits in percent-per-second of the commanded fan speed.
		// Spin-up caps how fast the fan may accelerate (even during sudden
		// temperature spikes); spin-down caps how fast it may decelerate.
		// 0 = instant. Applied in every mode; hysteresis is unrelated.
		public double SpinUp = 12.0;
		public double SpinDown = 6.0;
		public List<double[]> Curve = new List<double[]>();
	}

	private sealed class Profile
	{
		public string Name = "";
		public bool Builtin;
		public Dictionary<string, FanSettings> Fans = new Dictionary<string, FanSettings>();
	}

	private sealed class LiveFan
	{
		public FanInfo Info = new FanInfo();
		public IControl? Control;
		public ISensor? RpmSensor;
		public ISensor? DutySensor;
		public Func<double, Task<bool>>? AsyncSetter;
		public Func<Task>? ResetOp;
		public double? LastWritten;
		// duration-based ramp state (memory only): the transition currently being
		// ridden — anchor position, endpoint, start time and total duration in seconds
		public DateTime RampStartUtc;
		public double? RampFrom;
		public double? RampTo;
		public double RampDur;
	}

	private sealed class LiveSource
	{
		public SourceInfo Info = new SourceInfo();
		public ISensor? Sensor;
		public Func<double?>? Reader;
	}

	private readonly object _gate = new object();
	private readonly NetworkHelperClient _helper = new NetworkHelperClient();
	private readonly HealthMonitorService _health;

	public FanControlHub(HealthMonitorService health)
	{
		_health = health;
		_gpuOwn.Changed += OnGpuOwnershipChanged;
	}
	private readonly GpuFanOwnership _gpuOwn = GpuFanOwnership.Shared;
	private readonly Dictionary<string, GpuFanOwner> _appliedOwner = new Dictionary<string, GpuFanOwner>(StringComparer.Ordinal);
	private readonly Dictionary<string, FanSettings> _gpuSaved = new Dictionary<string, FanSettings>(StringComparer.Ordinal);
	private Dictionary<string, FanSettings>? _pendingGpuRestore;
	private readonly List<LiveFan> _fans = new List<LiveFan>();
	private readonly List<LiveSource> _sources = new List<LiveSource>();
	private readonly List<Profile> _profiles = new List<Profile>();
	private readonly Dictionary<string, string> _nameOverrides = new Dictionary<string, string>();

private readonly Dictionary<string, CancellationTokenSource> _identify = new Dictionary<string, CancellationTokenSource>();

	private readonly HashSet<string> _hidden = new HashSet<string>(StringComparer.Ordinal);

	private string _aioDevice = "";
	private bool _aioSuspectDevice;
	private Computer? _computer;
	private bool _scanned;
	private bool _amdGpu;
	private string _active = "Standard";
	private Profile _working = new Profile();
	private bool _dirty;
	private string _pendingSwitch = "";
	private bool _engineOn;
	private string _suggested = "Standard";
	private Timer? _timer;
	private int _applying;
	private long _lastNvPinMs;

	public event Action? Changed;

	private static string StoreDir => Path.Combine(
		Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
		InstallationIdentity.Current.FolderName);

	private static string StorePath => Path.Combine(StoreDir, "fan-control.json");

	public bool IsEngineOn
	{
		get { lock (_gate) { return _engineOn; } }
	}

	public string Open()
	{
		lock (_gate)
		{
			if (!_scanned)
			{
				Load();
				Scan();
				RestorePendingGpuOwnership();
				SyncGpuOwnership();
			}
			return BuildStateJson();
		}
	}

	public string Cmd(string key, string payload)
	{
		lock (_gate)
		{
			HandleCmd(key, payload);
			Save();
			return BuildStateJson();
		}
	}

	private void OnGpuOwnershipChanged()
	{
		try
		{
			SyncGpuOwnership();
		}
		catch (Exception ex)
		{
			LogService.Warn("fanhub: gpu ownership sync failed: " + ex.GetType().Name + " " + ex.Message);
		}
	}

	// Applies the centralized ownership state to the GPU fan settings. The
	// first time a fan leaves Normal its settings are journaled and the engine
	// releases the hardware; when it returns to Normal the exact settings are
	// restored. Transitions are idempotent (per-fan applied state).
	public void SyncGpuOwnership()
	{
		lock (_gate)
		{
			if (!_scanned)
			{
				return;
			}
			bool dirty = false;
			foreach (LiveFan f in _fans)
			{
				if (!IsGpuGroup(f.Info.Group))
				{
					continue;
				}
				GpuFanOwner owner = _gpuOwn.OwnerFor(GpuFanTarget.OfFan(f.Info.Group, f.Info.GpuModel), out string reason);
				_appliedOwner.TryGetValue(f.Info.Id, out GpuFanOwner prev);
				if (owner != GpuFanOwner.Normal)
				{
					if (!_gpuSaved.ContainsKey(f.Info.Id))
					{
						_gpuSaved[f.Info.Id] = Clone(SettingsFor(f.Info.Id));
						dirty = true;
					}
					FanSettings fs = SettingsFor(f.Info.Id);
					// Re-assert on every sync: a rescan or profile reload may have
					// re-enabled a fan that is still owned by tuning or the curve.
					if (fs.Enabled)
					{
						fs.Enabled = false;
						ReleaseFan(f);
						f.LastWritten = null;
						f.RampTo = null;
						dirty = true;
					}
					if (prev != owner)
					{
						LogService.Info("fanhub: " + owner + " owns gpu fan '" + f.Info.Name + "'" + ((reason.Length > 0) ? (" (" + reason + ")") : ""));
						dirty = true;
					}
				}
				else if (prev != GpuFanOwner.Normal)
				{
					if (_gpuSaved.TryGetValue(f.Info.Id, out FanSettings? saved))
					{
						CopySettings(SettingsFor(f.Info.Id), saved);
						_gpuSaved.Remove(f.Info.Id);
						f.LastWritten = null;
						LogService.Info("fanhub: restored gpu fan '" + f.Info.Name + "' to its previous fan-control state");
						dirty = true;
					}
				}
				if (_appliedOwner.TryGetValue(f.Info.Id, out GpuFanOwner applied))
				{
					if (applied != owner)
					{
						_appliedOwner[f.Info.Id] = owner;
					}
				}
				else
				{
					_appliedOwner[f.Info.Id] = owner;
				}
			}
			if (dirty)
			{
				Save();
			}
		}
	}

	// Journaled settings from a previous process that exited while a GPU fan
	// was suspended are restored as soon as the fan list is available.
	private void RestorePendingGpuOwnership()
	{
		if (_pendingGpuRestore == null)
		{
			return;
		}
		foreach (KeyValuePair<string, FanSettings> item in _pendingGpuRestore)
		{
			if (FanById(item.Key) != null)
			{
				CopySettings(SettingsFor(item.Key), item.Value);
			}
		}
		_pendingGpuRestore = null;
		Save();
	}

	private static void CopySettings(FanSettings dst, FanSettings src)
	{
		dst.Enabled = src.Enabled;
		dst.Mode = src.Mode;
		dst.SourceId = src.SourceId;
		dst.MinTemp = src.MinTemp;
		dst.MinPct = src.MinPct;
		dst.MaxTemp = src.MaxTemp;
		dst.MaxPct = src.MaxPct;
		dst.FixedPct = src.FixedPct;
		dst.SpinUp = src.SpinUp;
		dst.SpinDown = src.SpinDown;
		dst.Curve = src.Curve.Select(p => new double[] { p.Length > 0 ? p[0] : 0, p.Length > 1 ? p[1] : 0 }).ToList();
	}

	public void RefreshLive()
	{
		lock (_gate)
		{
			if (!_scanned)
			{
				return;
			}
			foreach (LiveSource s in _sources)
			{
				if (s.Sensor != null)
				{
					s.Info.Value = s.Sensor.Value;
				}
				else if (s.Reader != null)
				{
					s.Info.Value = s.Reader();
				}
			}
			foreach (LiveFan f in _fans)
			{
				if (f.RpmSensor != null)
				{
					f.Info.Rpm = f.RpmSensor.Value;
				}
				if (f.DutySensor != null)
				{
					f.Info.Duty = f.DutySensor.Value;
				}
			}
		}
	}

	// ---------------- AIO / liquid-cooling inference ----------------
private static readonly string[] AioHardTokens =
		{
			"KRAKEN", "ASETEK", "CLC", "NAUTILUS", "ASCEND", "LIQUID FREEZER", "COOLIT",
			"NIUTRON", "AIO PUMP", "AIOUSB", "WATER COOL", "WATERCOOL", "H100i", "H115i",
			"H150i", "H170i", "MP400", "MP330", "GAC", "CLG", "GW06",
		};

private static readonly string[] AioSuspectTokens =
		{
			"NZXT", "COMMANDER CORE", "GRID PLUS", "ICUE",
		};

private void DetectAio()
{
		_aioDevice = "";
		_aioSuspectDevice = false;
		try
		{
			using RegistryKey root = Registry.LocalMachine.OpenSubKey(@"SYSTEM\CurrentControlSet\Enum\USB");
			if (root == null)
			{
				return;
			}
			foreach (string vid in root.GetSubKeyNames())
			{
				using RegistryKey? vk = root.OpenSubKey(vid);
				if (vk == null)
				{
					continue;
				}
				foreach (string dev in vk.GetSubKeyNames())
				{
					string label = "";
					try
					{
						using RegistryKey? dk = vk.OpenSubKey(dev);
						object? fv = dk?.GetValue("FriendlyName");
						if (fv is string fs2 && fs2.Length > 0)
						{
							label = fs2;
						}
					}
					catch
					{
					}
					string raw = (label + " " + vid + " " + dev).ToUpperInvariant();
					if (raw.Contains("CORSAIR") && (raw.Contains(" HYDRO") || raw.Contains("H1") || raw.Contains("H2") || raw.Contains("DOMINATOR")))
					{
						_aioDevice = Pick(label, vid);
						return;
					}
					foreach (string tok in AioHardTokens)
					{
						if (raw.Contains(tok))
						{
							_aioDevice = Pick(label, vid);
							return;
						}
					}
					if (!_aioSuspectDevice)
					{
						foreach (string tok in AioSuspectTokens)
						{
							if (raw.Contains(tok))
							{
								_aioDevice = Pick(label, vid);
								_aioSuspectDevice = true;
							break;
						}
						}
					}
				}
			}
		}
		catch
		{
		}
}

private static string Pick(string label, string vid)
{
		if (!string.IsNullOrWhiteSpace(label))
		{
			return label.Trim();
		}
		int p = vid.IndexOf('&', StringComparison.Ordinal);
		return p > 0 && p + 4 <= vid.Length ? vid.Substring(p + 1) : vid;
}
// ---------------- scanning ----------------

	private static string FriendlyBoardName(string sensorName)
	{
		string t = (sensorName ?? "").Trim();
		if (t.Contains("CPU", StringComparison.OrdinalIgnoreCase))
		{
			return "فن پردازنده (CPU_FAN)";
		}
		if (t.Contains("Chassis", StringComparison.OrdinalIgnoreCase) || t.Contains("Sys", StringComparison.OrdinalIgnoreCase) || t.Contains("SYS", StringComparison.Ordinal))
		{
			return "فن کیس (Chassis)";
		}
		if (t.Contains("Pump", StringComparison.OrdinalIgnoreCase) || t.Contains("AIO", StringComparison.OrdinalIgnoreCase))
		{
			return "پمپ واترکولینگ (PUMP)";
		}
		if (t.Contains("Aux", StringComparison.OrdinalIgnoreCase) || t.Contains("Opt", StringComparison.OrdinalIgnoreCase))
		{
			return "فن کمکی (AUX_FAN)";
		}
		return "مادربرد " + t;
	}

	private void Scan()
	{
		try
		{
			DetectAio();
			Computer c = new Computer
			{
				IsCpuEnabled = true,
				IsGpuEnabled = true,
				IsMotherboardEnabled = true,
				IsControllerEnabled = true,
				IsStorageEnabled = false,
				IsMemoryEnabled = false,
				IsNetworkEnabled = false
			};
			c.Open();
			foreach (IHardware hw in c.Hardware)
			{
				hw.Update();
				foreach (IHardware sub in hw.SubHardware)
				{
					sub.Update();
				}
			}

			List<LiveFan> fans = new List<LiveFan>();
			List<LiveSource> sources = new List<LiveSource>();
			bool amdGpu = false;
			int n = 0;

			foreach (IHardware hw in c.Hardware)
			{
				bool gpu = hw.HardwareType is HardwareType.GpuNvidia or HardwareType.GpuAmd or HardwareType.GpuIntel;
				if (hw.HardwareType == HardwareType.GpuAmd)
				{
					amdGpu = true;
				}
				string hwName = (hw.Name ?? "").Trim();
				IHardware[] parts = gpu
					? new[] { hw }
					: new[] { hw }.Concat(hw.SubHardware).ToArray();
				foreach (IHardware part in parts)
				{
					string partName = (part.Name ?? "").Trim();
					bool isGpu = hw.HardwareType is HardwareType.GpuNvidia or HardwareType.GpuAmd or HardwareType.GpuIntel;
					foreach (ISensor s in part.Sensors)
					{
						if (s.SensorType == SensorType.Temperature && s.Value.HasValue &&
						    !(!isGpu && !s.Name.Contains("TMPIN", StringComparison.OrdinalIgnoreCase)))
						{
							sources.Add(new LiveSource
							{
								Info = new SourceInfo
								{
									Id = "lhm:s" + sources.Count,
									Name = isGpu ? hwName + " " + s.Name : hwName + " " + s.Name,
									Value = s.Value
								},
								Sensor = s
							});
						}
					}
				}
			}

			// fan controllers: pair Fan (rpm) sensors with Control sensors
			foreach (IHardware hw in c.Hardware)
			{
				bool isNv = hw.HardwareType == HardwareType.GpuNvidia;
				bool isAmd = hw.HardwareType == HardwareType.GpuAmd;
				bool isIntelGpu = hw.HardwareType == HardwareType.GpuIntel;
				bool gpu = isNv || isAmd || isIntelGpu;
				string hwName = (hw.Name ?? "").Trim();
				IHardware[] parts = gpu ? new[] { hw } : new[] { hw }.Concat(hw.SubHardware).ToArray();
				foreach (IHardware part in parts)
				{
					foreach (ISensor s in part.Sensors)
					{
						bool isFanSensor = s.SensorType == SensorType.Fan;
						bool isCtrlSensor = s.SensorType == SensorType.Control && s.Control != null;
						if (!isFanSensor && !isCtrlSensor)
						{
							continue;
						}
						if (isFanSensor && gpu && false)
						{
							continue; // gpu fan rpm handled via control sensor below
						}
						ISensor? rpmPair = null;
						if (isCtrlSensor)
						{
							rpmPair = part.Sensors.FirstOrDefault(x => x.SensorType == SensorType.Fan && x.Index == s.Index);
						}
						else if (isFanSensor)
						{
							// board rpm headers usually have no control; only add when a control exists at same index elsewhere
							ISensor? ctrl = part.Sensors.FirstOrDefault(x => x.SensorType == SensorType.Control && x.Index == s.Index && x.Control != null);
							if (ctrl != null || !gpu)
							{
								if (ctrl != null)
								{
									continue; // control sensor entry covers it
								}
								if (s.Control == null && part.HardwareType != HardwareType.Motherboard)
								{
									// rpm-only sensor: show it, uncontrollable
									fans.Add(new LiveFan
									{
										Info = new FanInfo
										{
											Id = "lhm:f" + n++,
											Name = FriendlyBoardName(s.Name),
											Group = part.HardwareType + " " + s.Name,
											CanControl = false,
											Rpm = s.Value,
											ControlMin = 0.0,
											ControlMax = 100.0
										},
										RpmSensor = s
									});
									continue;
								}
							}
						}

						IControl? control = s.Control;
						bool canControl = control != null;
						string name = gpu
							? hwName + " " + s.Name
							: FriendlyBoardName((isCtrlSensor ? (rpmPair?.Name ?? s.Name) : s.Name));
						string hay = (s.Name + " " + (rpmPair?.Name ?? "") + " " + hwName).ToUpperInvariant();
						string aioLvl = "";
						string aioWhy = "";
						if (hay.Contains("PUMP") || hay.Contains("AIO") || hay.Contains("WATER") || hay.Contains("WC_") || hay.Contains("_WC") || hay.Contains("W_PUMP"))
						{
							aioLvl = "confirmed";
							aioWhy = "این خروجی به هدر پمپ/واترکولینگ مادربرد متصل است.";
						}
						else if (_aioDevice.Length > 0 && (hay.Contains("CPU") || hay.Contains("CPUFAN")))
						{
							aioLvl = "suspect";
							aioWhy = _aioSuspectDevice
								? "سخت‌افزاری مشکوک به خنک‌کننده آب پیدا شد؛ این فن ممکن است روی رادیاتور AIO نصب شده باشد."
								: "یک دستگاه خنک‌کننده آب (AIO) شناسایی شد؛ این فن ممکن است فن رادیاتور AIO باشد.";
						}
						fans.Add(new LiveFan
						{
							Info = new FanInfo
							{
								Id = "lhm:f" + n++,
								Name = name,
								Group = part.HardwareType + " " + (isCtrlSensor ? rpmPair?.Name ?? s.Name : s.Name),
								GpuModel = gpu ? hwName : "",
								CanControl = canControl && !isNv, // NVIDIA handled via helper pipe below
								ControlMin = control?.MinSoftwareValue ?? 0.0,
								ControlMax = control?.MaxSoftwareValue ?? 100.0,
								Rpm = rpmPair?.Value ?? (s.SensorType == SensorType.Fan ? s.Value : null),
								Duty = s.SensorType == SensorType.Control ? s.Value : (float?)null,
								Aio = aioLvl,
								AioReason = aioWhy
							},
							Control = canControl && !isNv ? control : null,
							RpmSensor = rpmPair ?? (s.SensorType == SensorType.Fan ? s : null),
							DutySensor = s.SensorType == SensorType.Control ? s : (control as ISensor)
						});
					}
				}
			}

			_amdGpu = amdGpu;
			Computer? old = _computer;
			_computer = c;
			try { old?.Close(); } catch { }

			// NVIDIA GPU fans: control through helper (NVAPI w/ manual hold)
			foreach (LiveFan f in fans.Where(f => f.Info.Group.Contains("GpuNvidia", StringComparison.Ordinal)).ToList())
			{
				f.Info.CanControl = true;
				f.AsyncSetter = PinNvidiaAsync;
				f.ResetOp = ResetNvidiaAsync;
			}
			// AMD GPU fans: control through ODN
			foreach (LiveFan f2 in fans.Where(f => f.Info.Group.Contains("GpuAmd", StringComparison.Ordinal)).ToList())
			{
				f2.Info.CanControl = true;
				f2.AsyncSetter = delegate(double pct)
				{
					return Task.FromResult(ONYX.App.Engine.LeverIo.AmdSetFanFlatPct((int)Math.Round(pct)));
				};
				f2.ResetOp = delegate
				{
					ONYX.App.Engine.LeverIo.AmdResetFan();
					return Task.CompletedTask;
				};
			}

			// synthetic sources (authoritative values from main health loop)
			// Seed Value from the health monitor's already-collected readings: the
			// health loop has been running since app startup, so these are available
			// now. Without this, the first BuildStateJson serializes them as null and
			// the fan cards' temperature marker waits for the first fanLive refresh
			// (the only RefreshLive caller) before it can be drawn.
			sources.Add(new LiveSource
			{
				Info = new SourceInfo { Id = "cpu:pkg", Name = "دمای پردازنده (CPU Package)", Value = _health?.LastCpuTempC },
				Reader = () => _health?.LastCpuTempC
			});
			sources.Add(new LiveSource
			{
				Info = new SourceInfo { Id = "gpu:core", Name = "دمای کارت گرافیک (Core)", Value = _health?.LastGpuTempC },
				Reader = () => _health?.LastGpuTempC
			});
			sources.Add(new LiveSource
			{
				Info = new SourceInfo { Id = "gpu:hot", Name = "هات‌اسپات کارت گرافیک", Value = _health?.LastGpuHotspotC },
				Reader = () => _health?.LastGpuHotspotC
			});

			Dictionary<string, FanSettings>? prev = null;
			Profile? act = _profiles.FirstOrDefault(p => p.Name == _active);
			if (act != null)
			{
				prev = act.Fans.ToDictionary(kv => kv.Key, kv => Clone(kv.Value));
			}

			_fans.Clear();
			_fans.AddRange(fans);
			_sources.Clear();
			_sources.AddRange(sources);

			// name overrides
			foreach (LiveFan f in _fans)
			{
				if (_nameOverrides.TryGetValue(f.Info.Id, out string? ov) && !string.IsNullOrWhiteSpace(ov))
				{
					f.Info.Name = ov;
				}
			}

			EnsureProfiles(prev);
			if (!_dirty)
			{
				Profile? act2 = _profiles.FirstOrDefault(x => x.Name.Equals(_active, StringComparison.OrdinalIgnoreCase));
				if (act2 != null)
				{
					_working = CloneProfile(act2);
				}
			}
			_suggested = Suggest();
			_scanned = true;
			LogService.Info("fanhub: scan complete fans=" + fans.Count + " controllable=" + fans.Count(f2 => f2.Info.CanControl) + " sources=" + sources.Count + " suggested=" + _suggested);
			if (_engineOn)
			{
				EnsureTimer();
			}
		}
		catch (Exception ex)
		{
			LogService.Error("fanhub: scan failed", ex);
		}
	}

	private async Task<bool> PinNvidiaAsync(double pct)
	{
		if (Environment.TickCount64 - _lastNvPinMs < 1400)
		{
			return true; // helper re-pin loop already holding
		}
		bool ok = await _helper.GpuFanSetAsync((int)Math.Round(pct)).ConfigureAwait(false);
		if (ok)
		{
			_lastNvPinMs = Environment.TickCount64;
		}
		return ok;
	}

	private async Task ResetNvidiaAsync()
	{
		try { await _helper.GpuFanResetAsync().ConfigureAwait(false); } catch { }
	}

	private void EnsureProfiles(Dictionary<string, FanSettings>? prev)
	{
		foreach (string name in BuiltinNames)
		{
			Profile? p = _profiles.FirstOrDefault(x => x.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
			if (p == null)
			{
				p = new Profile { Name = name, Builtin = true };
				_profiles.Add(p);
			}
			p.Builtin = true;
			foreach (LiveFan f in _fans)
			{
				if (!p.Fans.ContainsKey(f.Info.Id))
				{
					p.Fans[f.Info.Id] = DefaultFor(name, f);
				}
				else
				{
					FanSettings fs = p.Fans[f.Info.Id];
					if (string.IsNullOrEmpty(fs.SourceId) || _sources.All(s => s.Info.Id != fs.SourceId))
					{
						fs.SourceId = PickSource(f);
					}
				}
			}
		}
		foreach (Profile p in _profiles.Where(x => !x.Builtin).ToList())
		{
			foreach (LiveFan f in _fans)
			{
				if (!p.Fans.ContainsKey(f.Info.Id))
				{
					FanSettings copy = prev != null && prev.TryGetValue(f.Info.Id, out FanSettings? ps)
						? Clone(ps)
						: DefaultFor(_active, f);
					copy.Enabled = true;
					p.Fans[f.Info.Id] = copy;
				}
			}
		}
	}

	private string PickSource(LiveFan fan)
	{
		bool gpu = fan.Info.Group.Contains("Gpu", StringComparison.OrdinalIgnoreCase);
		if (gpu)
		{
			return _sources.FirstOrDefault(s => s.Info.Id == "gpu:core")?.Info.Id ?? _sources.FirstOrDefault()?.Info.Id ?? "";
		}
		return _sources.FirstOrDefault(s => s.Info.Id == "cpu:pkg")?.Info.Id ?? _sources.FirstOrDefault()?.Info.Id ?? "";
	}

	private FanSettings DefaultFor(string profile, LiveFan fan)
	{
		(double T, double P)[] pts = profile switch
		{
			"Silent" => SilentCurve,
			"Advanced" => AdvancedCurve,
			_ => StandardCurve,
		};
		return new FanSettings
		{
			Enabled = true,
			Mode = "curve",
			SourceId = PickSource(fan),
			Curve = pts.Select(t => new double[] { t.T, t.P }).ToList()
		};
	}

	private static FanSettings Clone(FanSettings s) => new FanSettings
	{
		Enabled = s.Enabled,
		Mode = s.Mode,
		SourceId = s.SourceId,
		MinTemp = s.MinTemp,
		MinPct = s.MinPct,
		MaxTemp = s.MaxTemp,
		MaxPct = s.MaxPct,
		FixedPct = s.FixedPct,
		SpinUp = s.SpinUp,
		SpinDown = s.SpinDown,
		Curve = s.Curve.Select(p => new double[] { p.Length > 0 ? p[0] : 0, p.Length > 1 ? p[1] : 0 }).ToList()
	};

	private string Suggest()
	{
		string gpu = _fans.FirstOrDefault(f => !string.IsNullOrEmpty(f.Info.GpuModel))?.Info.GpuModel ?? "";
		string g = gpu.ToUpperInvariant();
		bool modern = g.Contains("RTX 30") || g.Contains("RTX 40") || g.Contains("RTX 50") || g.Contains("RX 6") || g.Contains("RX 7") || g.Contains("RX 9");
		int controllable = _fans.Count(f => f.Info.CanControl);
		if (modern && controllable >= 3)
		{
			return "Advanced";
		}
		if (modern || controllable >= 2)
		{
			return "Standard";
		}
		return "Silent";
	}

	// ---------------- engine ----------------

	private void EnsureTimer()
	{
		_timer ??= new Timer(_ => ApplyTickSafe(), null, 2000, 2000);
	}

	public void StartIfEnabled()
	{
		lock (_gate)
		{
			if (_engineOn)
			{
				EnsureTimer();
			}
		}
	}

	private void ApplyTickSafe()
	{
		if (Interlocked.Exchange(ref _applying, 1) != 0)
		{
			return;
		}
		try
		{
			ApplyTick().GetAwaiter().GetResult();
		}
		catch (Exception ex)
		{
			LogService.Info("fanhub: tick error " + ex.GetType().Name + " " + ex.Message);
		}
		finally
		{
			Interlocked.Exchange(ref _applying, 0);
		}
	}

	private async Task ApplyTick()
	{
		Profile? profile;
		List<LiveFan> fans;
		bool on;
		lock (_gate)
		{
			on = _engineOn;
		}
		if (on && !_scanned)
		{
			Open();
		}
		lock (_gate)
		{
			on = _engineOn;
			profile = ActiveProfile();
			fans = _fans.ToList();
		}
		if (!on || profile == null)
		{
			return;
		}

		// refresh readings once per tick
		lock (_gate)
		{
			foreach (IHardware hw in _computer?.Hardware ?? Array.Empty<IHardware>())
			{
				try
				{
					hw.Update();
					foreach (IHardware sub in hw.SubHardware)
					{
						sub.Update();
					}
				}
				catch
				{
				}
			}
		}

		foreach (LiveFan f in fans)
		{
			if (IsGpuGroup(f.Info.Group) && _gpuOwn.OwnerFor(GpuFanTarget.OfFan(f.Info.Group, f.Info.GpuModel)) != GpuFanOwner.Normal)
			{
				continue;
			}
			lock (_gate)
			{
				if (_identify.ContainsKey(f.Info.Id))
				{
					continue;
				}
			}
			if (!profile.Fans.TryGetValue(f.Info.Id, out FanSettings fs) || !fs.Enabled || !f.Info.CanControl)
			{
				continue;
			}
			double? temp = ReadSource(fs.SourceId, f);
			if (!temp.HasValue)
			{
				continue;
			}
			DateTime nowUtc = DateTime.UtcNow;
			bool emergency = IsEmergency(fs, temp.Value);
			double desired = fs.Mode == "linear" ? LinearPoint(fs, temp.Value) : fs.Mode == "fixed" ? fs.FixedPct : CurvePoint(fs, temp.Value);
			desired = Math.Clamp(desired, f.Info.ControlMin, f.Info.ControlMax);
			// Duration-based ramp: SpinUp/SpinDown are the time in seconds for the
			// whole transition from the current output to the current target,
			// regardless of the percentage difference. The ramp always follows the
			// latest curve target: a stable target completes in the configured
			// duration; a moving target redirects from the ramp's current position
			// with a proportionally shortened duration (slope-preserving), so there
			// is no jump and no full-duration restart on every tick. Fluctuations
			// smaller than 0.25% do not disturb an active ramp. 0 seconds disables
			// the ramp (instant move) — the old "0 = no limit" behavior.
			double from = f.LastWritten ?? f.Info.Duty ?? desired;
			double cur = from;
			double oldTotal = 0.0;
			double oldElapsed = 0.0;
			if (f.RampTo.HasValue)
			{
				oldElapsed = (nowUtc - f.RampStartUtc).TotalSeconds;
				double q0 = f.RampDur <= 0.0 ? 1.0 : Math.Clamp(oldElapsed / f.RampDur, 0.0, 1.0);
				cur = f.RampFrom.Value + (f.RampTo.Value - f.RampFrom.Value) * q0;
				oldTotal = Math.Abs(f.RampTo.Value - f.RampFrom.Value);
			}
			double delta = desired - cur;
			double target;
			if (emergency)
			{
				// Safety fuse only: bypass the ramp and drop it, so the next ordinary
				// tick starts a fresh transition from the duty just written.
				target = desired;
				f.RampTo = null;
			}
			else
			{
				double dur = delta > 0.0 ? fs.SpinUp : fs.SpinDown;
				if (dur <= 0.0)
				{
					// 0 = instant move (old "no limit")
					target = desired;
					f.RampFrom = desired;
					f.RampTo = desired;
					f.RampStartUtc = nowUtc;
					f.RampDur = 0.0;
				}
				else if (!f.RampTo.HasValue || (oldElapsed >= f.RampDur && Math.Abs(desired - f.RampTo.Value) >= 0.25))
				{
					// no active ramp, or the previous one completed and the target has
					// since moved: start a fresh full-duration transition from the
					// current output — the configured duration always applies in full
					f.RampFrom = cur;
					f.RampTo = desired;
					f.RampStartUtc = nowUtc;
					f.RampDur = dur;
					target = cur;
				}
				else if (Math.Abs(desired - f.RampTo.Value) >= 0.25)
				{
					// target moved while the ramp is still running: redirect from the
					// ramp's current position, keeping the slope (and therefore the
					// original end time) instead of restarting the full duration
					double newDur = oldTotal > 0.25 ? f.RampDur * Math.Abs(desired - cur) / oldTotal : dur;
					f.RampFrom = cur;
					f.RampTo = desired;
					f.RampStartUtc = nowUtc;
					f.RampDur = Math.Clamp(newDur, 0.05, 100.0);
					target = cur;
				}
				else
				{
					// stable target: keep riding the active ramp
					double q = f.RampDur <= 0.0 ? 1.0 : Math.Clamp((nowUtc - f.RampStartUtc).TotalSeconds / f.RampDur, 0.0, 1.0);
					target = f.RampFrom.Value + (f.RampTo.Value - f.RampFrom.Value) * q;
				}
				target = Math.Clamp(target, f.Info.ControlMin, f.Info.ControlMax);
			}
			if (f.LastWritten.HasValue && Math.Abs(target - f.LastWritten.Value) < 0.25 && Math.Abs(desired - f.LastWritten.Value) < 0.25)
			{
				continue; // already holding the target duty
			}
			bool ok = await ApplyAsync(f, target).ConfigureAwait(false);
			if (ok)
			{
				f.LastWritten = target;
				if (f.Info.Group.Contains("GpuNvidia", StringComparison.Ordinal))
				{
					foreach (LiveFan twin in fans.Where(x => x != f && x.Info.Group.Contains("GpuNvidia", StringComparison.Ordinal)))
					{
						twin.LastWritten = target;
					}
				}
			}
		}
	}

	// Safety fuse only: at critical temperature the slew limits are bypassed
	// so cooling snaps to full. Ordinary spikes are handled by spin-up.
	private static bool IsEmergency(FanSettings fs, double temp)
	{
		return temp >= 92.0;
	}


	private static async Task<bool> ApplyAsync(LiveFan f, double pct)
	{
		try
		{
			if (f.AsyncSetter != null)
			{
				return await f.AsyncSetter(pct).ConfigureAwait(false);
			}
			if (f.Control != null)
			{
				f.Control.SetSoftware((float)pct);
				return true;
			}
		}
		catch
		{
		}
		return false;
	}

	private double? ReadSource(string sourceId, LiveFan f)
	{
		LiveSource? s = _sources.FirstOrDefault(x => x.Info.Id == sourceId);
		double? v = s?.Sensor?.Value ?? s?.Reader?.Invoke();
		if (v.HasValue && v.Value > 1.0 && v.Value < 130.0)
		{
			return v;
		}
		bool gpu = f.Info.Group.Contains("Gpu", StringComparison.OrdinalIgnoreCase);
		return gpu ? _health?.LastGpuTempC : _health?.LastCpuTempC;
	}

	private static double CurvePoint(FanSettings fs, double temp)
	{
		List<double[]> pts = (fs.Curve ?? new List<double[]>()).Where(p => p.Length == 2).OrderBy(p => p[0]).ToList();
		if (pts.Count == 0)
		{
			return temp <= fs.MinTemp ? fs.MinPct : fs.MaxPct;
		}
		if (temp <= pts[0][0])
		{
			return Math.Clamp(pts[0][1], 0, 100);
		}
		if (temp >= pts[^1][0])
		{
			return Math.Clamp(pts[^1][1], 0, 100);
		}
		for (int i = 0; i < pts.Count - 1; i++)
		{
			if (temp >= pts[i][0] && temp <= pts[i + 1][0])
			{
				double span = pts[i + 1][0] - pts[i][0];
				if (span < 0.001)
				{
					return Math.Clamp(pts[i][1], 0, 100);
				}
				return Math.Round(Math.Clamp(pts[i][1] + (temp - pts[i][0]) / span * (pts[i + 1][1] - pts[i][1]), 0, 100), 1);
			}
		}
		return Math.Clamp(pts[^1][1], 0, 100);
	}

	private static double LinearPoint(FanSettings fs, double temp)
	{
		double t0 = Math.Min(fs.MinTemp, fs.MaxTemp);
		double t1 = Math.Max(fs.MinTemp, fs.MaxTemp);
		if (t1 - t0 < 0.5)
		{
			t1 = t0 + 0.5;
		}
		double p0 = Math.Clamp(Math.Min(fs.MinPct, fs.MaxPct), 0, 100);
		double p1 = Math.Clamp(Math.Max(fs.MinPct, fs.MaxPct), 0, 100);
		if (temp <= t0)
		{
			return p0;
		}
		if (temp >= t1)
		{
			return p1;
		}
		return Math.Round(p0 + (temp - t0) / (t1 - t0) * (p1 - p0), 1);
	}

	// ---------------- commands ----------------

	private void HandleCmd(string key, string payload)
	{
		if (EditKey(key))
		{
			MarkDirty();
		}
		switch (key)
		{
			case "closeOthers":
			{
				int killed = CloseConflicts();
				LogService.Info("fanhub: closed " + killed + " conflicting tuner(s)");
				break;
			}
			case "engine":
			{
				bool want = ParseBool(payload, "engine");
				if (want == _engineOn)
				{
					break;
				}
				_engineOn = want;
				if (_engineOn)
				{
					EnsureTimer();
				}
				else
				{
					StopEngineAndRelease();
				}
				break;
			}
			case "enable":
			{
				string id = ParseStr(payload, "id");
				bool want = ParseBool(payload, "p");
				FanSettings fs = SettingsFor(id);
				fs.Enabled = want && FanById(id)?.Info.CanControl == true;
				if (!fs.Enabled)
				{
					LiveFan? f = FanById(id);
					if (f != null)
					{
						ReleaseFan(f);
						f.LastWritten = null;
						f.RampTo = null;
					}
				}
				break;
			}
			case "mode":
			{
				FanSettings fs = SettingsFor(ParseStr(payload, "id"));
				string md = ParseStr(payload, "p");
				fs.Mode = md == "linear" ? "linear" : md == "fixed" ? "fixed" : "curve";
				if (fs.Mode == "curve" && fs.Curve.Count == 0)
				{
					fs.Curve = StandardCurve.Select(t => new double[] { t.T, t.P }).ToList();
				}
				break;
			}
			case "source":
			{
				string sid = ParseStr(payload, "id");
				SettingsFor(sid).SourceId = ParseStr(payload, "p");
				LiveFan? sfan = FanById(sid);
				if (sfan != null)
				{
					sfan.RampTo = null;
				}
				break;
			}
			case "linear":
			{
				FanSettings fs = SettingsFor(ParseStr(payload, "id"));
				fs.MinTemp = Math.Clamp(ParseD(payload, "minTemp", fs.MinTemp), 0.0, 150.0);
				fs.MinPct = Math.Clamp(ParseD(payload, "minPct", fs.MinPct), 0.0, 100.0);
				fs.MaxTemp = Math.Clamp(ParseD(payload, "maxTemp", fs.MaxTemp), 0.0, 150.0);
				fs.MaxPct = Math.Clamp(ParseD(payload, "maxPct", fs.MaxPct), 0.0, 100.0);
				break;
			}
			case "fixed":
			{
				FanSettings fsfx = SettingsFor(ParseStr(payload, "id"));
				fsfx.FixedPct = Math.Clamp(ParseD(payload, "p", fsfx.FixedPct), 0.0, 100.0);
				break;
			}
			case "curve":
			{
				FanSettings fs = SettingsFor(ParseStr(payload, "id"));
				List<double[]> pts = ParseCurve(payload);
				if (pts.Count >= 2)
				{
					fs.Curve = pts;
				}
				break;
			}
			case "spin":
			{
				FanSettings fs = SettingsFor(ParseStr(payload, "id"));
				double? up = ParseOptD(payload, "up");
				double? dn = ParseOptD(payload, "down");
				if (up.HasValue)
				{
					fs.SpinUp = Math.Clamp(up.Value, 0.0, 100.0);
				}
				if (dn.HasValue)
				{
					fs.SpinDown = Math.Clamp(dn.Value, 0.0, 100.0);
				}
				break;
			}
			case "rate":
			{
				// legacy single-rate command (nothing in the current UI sends it):
				// p used to map to SpinUp = p*12 / SpinDown = p*6 %/s. Under duration
				// semantics the equivalent is the inverse (higher responsiveness =
				// shorter transition), p=1 keeps the shipped defaults (12 s / 6 s).
				FanSettings fs = SettingsFor(ParseStr(payload, "id"));
				double r = Math.Clamp(ParseD(payload, "p", 1.0), 0.0, 20.0);
				fs.SpinUp = r <= 0.0 ? 0.0 : Math.Clamp(12.0 / r, 0.5, 100.0);
				fs.SpinDown = r <= 0.0 ? 0.0 : Math.Clamp(6.0 / r, 0.5, 100.0);
				break;
			}
			case "rename":
			{
				string id = ParseStr(payload, "id");
				string name = ParseStr(payload, "p").Trim();
				LiveFan? f = FanById(id);
				if (f != null)
				{
					if (name.Length > 0 && name.Length <= 60)
					{
						f.Info.Name = name;
						_nameOverrides[id] = name;
					}
					else
					{
						_nameOverrides.Remove(id);
					}
				}
				break;
			}
			case "identify":
			{
				LiveFan? fi = FanById(ParseStr(payload, "id"));
				if (fi != null && fi.Info.CanControl)
				{
					StartIdentify(fi);
				}
				break;
			}
			case "identifyStop":
			{
				StopIdentify(ParseStr(payload, "id"));
				break;
			}
			case "hide":
			{
				string hid = ParseStr(payload, "id");
				if (ParseBool(payload, "p"))
				{
					_hidden.Add(hid);
				}
				else
				{
					_hidden.Remove(hid);
				}
				break;
			}
			case "unhideAll":
			{
				_hidden.Clear();
				break;
			}
			case "resetFan":
			{
				string id = ParseStr(payload, "id");
				LiveFan? f = FanById(id);
				if (f != null)
				{
					ReleaseFan(f);
					SettingsFor(id).Enabled = false;
				}
				break;
			}
			case "activate":
			{
				string name = ParseStr(payload, "p");
				Profile? p = _profiles.FirstOrDefault(x => x.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
				if (p == null)
				{
					break;
				}
				bool force = ParseBool(payload, "force");
				if (_dirty && !force)
				{
					_pendingSwitch = p.Name;
					break;
				}
				bool engineWasOn = _engineOn;
				if (engineWasOn)
				{
					// release the fans so the newly activated profile starts from a
					// clean slate - but the engine toggle SURVIVES the switch.
					// Regression: saving or switching a profile used to stop the engine
					// and leave the whole fan control toggle turned OFF.
					StopEngineAndRelease();
				}
				_active = p.Name;
				_working = CloneProfile(p);
				_dirty = false;
				_pendingSwitch = "";
				if (engineWasOn)
				{
					_engineOn = true;
					EnsureTimer();
				}
				break;
			}
			case "discard":
			{
				ReloadWorking();
				break;
			}
			case "saveCustom":
			{
				SaveCustom(ParseStr(payload, "p"));
				break;
			}
			case "renameProfile":
			{
				RenameProfile(ParseStr(payload, "from"), ParseStr(payload, "to"));
				break;
			}
			case "deleteProfile":
			{
				DeleteProfile(ParseStr(payload, "p"));
				break;
			}
			case "suggest":
			{
				_suggested = Suggest();
				break;
			}
		}
	}

	// ---------------- fan identification burst ----------------

	private void StartIdentify(LiveFan f)
	{
		CancellationTokenSource cts = new CancellationTokenSource();
		bool wasManaged;
		double? prevWritten;
		lock (_gate)
		{
			if (_identify.TryGetValue(f.Info.Id, out CancellationTokenSource? old))
			{
				try { old.Cancel(); } catch { }
			}
			_identify[f.Info.Id] = cts;
			wasManaged = _engineOn && ActiveProfile().Fans.TryGetValue(f.Info.Id, out FanSettings? fsx) && fsx != null && fsx.Enabled;
			prevWritten = f.LastWritten;
		}
		_ = Task.Run(async delegate
		{
			try
			{
				if (await ApplyAsync(f, 100.0).ConfigureAwait(false))
				{
					f.LastWritten = 100.0;
				}
				await Task.Delay(7000, cts.Token).ConfigureAwait(false);
			}
			catch (OperationCanceledException) { }
			catch { }
			bool mine = false;
			lock (_gate)
			{
				if (_identify.TryGetValue(f.Info.Id, out CancellationTokenSource? cur) && cur == cts)
				{
					_identify.Remove(f.Info.Id);
					mine = true;
				}
			}
			if (!mine)
			{
				return;
			}
			try
			{
				if (wasManaged)
				{
					// put the fan straight back on its pre-identify duty
					if (prevWritten.HasValue && await ApplyAsync(f, prevWritten.Value).ConfigureAwait(false))
					{
						f.LastWritten = prevWritten.Value;
					}
					else
					{
						f.LastWritten = null;
					}
				}
				else
				{
					ReleaseFan(f);
					f.LastWritten = null;
				}
			}
			catch { }
			try { cts.Dispose(); } catch { }
		});
}

	// Cancels a running identify for the given fan; the identify task then
	// restores the fan's previous speed/duty immediately.
	private void StopIdentify(string id)
	{
		CancellationTokenSource? cts;
		lock (_gate)
		{
			if (!_identify.TryGetValue(id, out cts))
			{
				return;
			}
		}
		try { cts.Cancel(); } catch { }
	}

	private void StopEngineAndRelease()
	{
		foreach (CancellationTokenSource ci in _identify.Values)
		{
			try { ci.Cancel(); } catch { }
		}
		_identify.Clear();
		_timer?.Dispose();
		_timer = null;
		foreach (LiveFan f in _fans)
		{
			ReleaseFan(f);
			f.LastWritten = null;
		}
		_lastNvPinMs = 0;
	}

	private void ReleaseFan(LiveFan f)
	{
		try
		{
			if (f.ResetOp != null)
			{
				f.ResetOp().GetAwaiter().GetResult();
			}
			else if (f.Control != null)
			{
				f.Control.SetDefault();
			}
		}
		catch
		{
		}
	}

	private LiveFan? FanById(string id) => _fans.FirstOrDefault(f => f.Info.Id == id);

	private FanSettings SettingsFor(string id)
	{
		Profile p = ActiveProfile();
		if (!p.Fans.TryGetValue(id, out FanSettings? fs))
		{
			LiveFan? f = FanById(id);
			fs = f != null ? DefaultFor(p.Name, f) : new FanSettings();
			p.Fans[id] = fs;
		}
		return fs;
	}

	private Profile ActiveProfile()
	{
		if (_working.Fans.Count > 0)
		{
			return _working;
		}
		Profile? p = _profiles.FirstOrDefault(x => x.Name.Equals(_active, StringComparison.OrdinalIgnoreCase));
		if (p == null)
		{
			p = _profiles.FirstOrDefault(x => x.Name.Equals("Standard", StringComparison.OrdinalIgnoreCase)) ?? _profiles.FirstOrDefault();
			if (p == null)
			{
				p = new Profile { Name = "Standard", Builtin = true };
				_profiles.Add(p);
			}
		}
		_working = CloneProfile(p);
		return _working;
	}

private static Profile CloneProfile(Profile p)
{
		Profile q = new Profile
		{
			Name = p.Name,
			Builtin = p.Builtin,
		};
		foreach (KeyValuePair<string, FanSettings> kv in p.Fans)
		{
			q.Fans[kv.Key] = Clone(kv.Value);
		}
		return q;
}

private static bool IsGpuGroup(string group)
{
		return group.Contains("GpuNvidia", StringComparison.Ordinal) || group.Contains("GpuAmd", StringComparison.Ordinal);
}

private void MarkDirty()
{
		ActiveProfile();
		_dirty = true;
		_pendingSwitch = "";
}

private void ReloadWorking()
{
		Profile? p = _profiles.FirstOrDefault(x => x.Name.Equals(_active, StringComparison.OrdinalIgnoreCase));
		if (p != null)
		{
			_working = CloneProfile(p);
		}
		_dirty = false;
		_pendingSwitch = "";
}

private static bool EditKey(string key)
{
		return key == "enable" || key == "mode" || key == "source" || key == "linear" || key == "fixed" || key == "curve" || key == "rate" || key == "offset" || key == "resetFan";
}
	private void SaveCustom(string name)
	{
		name = (name ?? "").Trim();
		if (name.Length == 0 || name.Length > 40)
		{
			return;
		}
		if (BuiltinNames.Any(b => b.Equals(name, StringComparison.OrdinalIgnoreCase)))
		{
			name = "Custom " + name;
		}
		Profile? existing = _profiles.FirstOrDefault(x => x.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
		if (existing != null && existing.Builtin)
		{
			name = "Custom " + name;
			existing = _profiles.FirstOrDefault(x => x.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
		}
		Profile target = existing ?? new Profile { Name = name };
		Profile src = ActiveProfile();
		target.Fans = src.Fans.ToDictionary(kv => kv.Key, kv => Clone(kv.Value));
		if (existing == null)
		{
			_profiles.Add(target);
		}
		_active = target.Name;
		_working = CloneProfile(target);
		_dirty = false;
		_pendingSwitch = "";
	}

	private void RenameProfile(string from, string to)
	{
		from = (from ?? "").Trim();
		to = (to ?? "").Trim();
		if (from.Length == 0 || to.Length == 0 || to.Length > 40)
		{
			return;
		}
		Profile? p = _profiles.FirstOrDefault(x => x.Name.Equals(from, StringComparison.OrdinalIgnoreCase));
		if (p == null || p.Builtin)
		{
			return;
		}
		if (_profiles.Any(x => x.Name.Equals(to, StringComparison.OrdinalIgnoreCase)))
		{
			return;
		}
		p.Name = to;
		if (_active.Equals(from, StringComparison.OrdinalIgnoreCase))
		{
			_active = to;
		}
	}

	private void DeleteProfile(string name)
	{
		Profile? p = _profiles.FirstOrDefault(x => x.Name.Equals(name, StringComparison.OrdinalIgnoreCase) && !x.Builtin);
		if (p == null)
		{
			return;
		}
		_profiles.Remove(p);
		if (_active.Equals(name, StringComparison.OrdinalIgnoreCase))
		{
			_active = "Standard";
			ReloadWorking();
		}
	}

	// ---------------- persistence ----------------

	public void Load()
	{
		try
		{
			if (!File.Exists(StorePath))
			{
				return;
			}
			using JsonDocument doc = JsonDocument.Parse(File.ReadAllText(StorePath));
			JsonElement root = doc.RootElement;
			if (root.TryGetProperty("active", out JsonElement v) && v.ValueKind == JsonValueKind.String)
			{
				_active = v.GetString() ?? _active;
			}
			if (root.TryGetProperty("engine", out v))
			{
				_engineOn = v.ValueKind == JsonValueKind.True;
			}
			if (root.TryGetProperty("overrides", out v) && v.ValueKind == JsonValueKind.Object)
			{
				foreach (JsonProperty prop in v.EnumerateObject())
			{
					_nameOverrides[prop.Name] = prop.Value.GetString() ?? "";
				}
			}
			if (root.TryGetProperty("dirty", out JsonElement dv) && dv.ValueKind == JsonValueKind.True)
			{
				_dirty = true;
			}
			if (root.TryGetProperty("working", out JsonElement wv) && wv.ValueKind == JsonValueKind.Object)
			{
				Profile wp = new Profile { Name = _active };
				foreach (JsonProperty fpw in wv.EnumerateObject())
				{
					wp.Fans[fpw.Name] = ParseSettings(fpw.Value);
				}
				if (wp.Fans.Count > 0)
				{
					_working = wp;
				}
			}
			if (root.TryGetProperty("hidden", out JsonElement hv) && hv.ValueKind == JsonValueKind.Array)
			{
				foreach (JsonElement he in hv.EnumerateArray())
				{
					if (he.ValueKind == JsonValueKind.String)
					{
						_hidden.Add(he.GetString() ?? "");
					}
				}
			}
			if (root.TryGetProperty("gpuOwnership", out JsonElement gov) && gov.ValueKind == JsonValueKind.Object)
			{
				_pendingGpuRestore = new Dictionary<string, FanSettings>(StringComparer.Ordinal);
				foreach (JsonProperty go in gov.EnumerateObject())
				{
					_pendingGpuRestore[go.Name] = ParseSettings(go.Value);
				}
			}
			if (root.TryGetProperty("profiles", out v) && v.ValueKind == JsonValueKind.Array)
			{
				foreach (JsonElement pe in v.EnumerateArray())
				{
					Profile p = new Profile();
					if (pe.TryGetProperty("name", out JsonElement nv) && nv.ValueKind == JsonValueKind.String)
					{
						p.Name = nv.GetString() ?? "";
					}
					if (string.IsNullOrWhiteSpace(p.Name))
					{
						continue;
					}
					if (pe.TryGetProperty("fans", out JsonElement fv) && fv.ValueKind == JsonValueKind.Object)
					{
						foreach (JsonProperty fp in fv.EnumerateObject())
						{
							p.Fans[fp.Name] = ParseSettings(fp.Value);
						}
					}
					if (!_profiles.Any(x => x.Name.Equals(p.Name, StringComparison.OrdinalIgnoreCase)))
					{
						_profiles.Add(p);
					}
				}
			}
		}
		catch (Exception ex)
		{
			LogService.Info("fanhub: load failed: " + ex.Message);
		}
	}

	private static FanSettings ParseSettings(JsonElement e)
	{
		FanSettings fs = new FanSettings();
		if (e.TryGetProperty("enabled", out JsonElement v))
		{
			fs.Enabled = v.ValueKind == JsonValueKind.True;
		}
		if (e.TryGetProperty("mode", out v) && v.ValueKind == JsonValueKind.String)
		{
			fs.Mode = v.GetString() ?? "curve";
		}
		if (e.TryGetProperty("source", out v) && v.ValueKind == JsonValueKind.String)
		{
			fs.SourceId = v.GetString() ?? "";
		}
		if (e.TryGetProperty("minTemp", out v) && v.ValueKind == JsonValueKind.Number)
		{
			fs.MinTemp = Math.Clamp(v.GetDouble(), 0.0, 150.0);
		}
		if (e.TryGetProperty("minPct", out v) && v.ValueKind == JsonValueKind.Number)
		{
			fs.MinPct = Math.Clamp(v.GetDouble(), 0.0, 100.0);
		}
		if (e.TryGetProperty("maxTemp", out v) && v.ValueKind == JsonValueKind.Number)
		{
			fs.MaxTemp = Math.Clamp(v.GetDouble(), 0.0, 150.0);
		}
		if (e.TryGetProperty("maxPct", out v) && v.ValueKind == JsonValueKind.Number)
		{
			fs.MaxPct = Math.Clamp(v.GetDouble(), 0.0, 100.0);
		}
		if (e.TryGetProperty("fixedPct", out JsonElement fv) && fv.ValueKind == JsonValueKind.Number)
		{
			fs.FixedPct = Math.Clamp(fv.GetDouble(), 0.0, 100.0);
		}
		if (e.TryGetProperty("spinUp", out v) && v.ValueKind == JsonValueKind.Number)
		{
			fs.SpinUp = Math.Clamp(v.GetDouble(), 0.0, 100.0);
		}
		if (e.TryGetProperty("spinDown", out v) && v.ValueKind == JsonValueKind.Number)
		{
			fs.SpinDown = Math.Clamp(v.GetDouble(), 0.0, 100.0);
		}
		if (e.TryGetProperty("rateCps", out v) && v.ValueKind == JsonValueKind.Number)
		{
			// legacy migration: the old model stored a °C/s responsiveness scalar
			// and mapped it to SpinUp = p*12 / SpinDown = p*6 as %/s rates. Under
			// duration semantics those numbers become seconds, so the old scalar is
			// migrated with the inverse mapping (higher old responsiveness = shorter
			// duration): p=1 keeps the shipped defaults (12 s up / 6 s down).
			double legacy = Math.Clamp(v.GetDouble(), 0.0, 20.0);
			if (legacy > 0.0)
			{
				fs.SpinUp = Math.Clamp(12.0 / legacy, 0.5, 100.0);
				fs.SpinDown = Math.Clamp(6.0 / legacy, 0.5, 100.0);
			}
		}
		if (e.TryGetProperty("curve", out v) && v.ValueKind == JsonValueKind.Array)
		{
			fs.Curve = v.EnumerateArray()
				.Select(p => p.EnumerateArray().Select(x => x.GetDouble()).ToArray())
				.Where(a => a.Length == 2)
				.ToList();
		}
		return fs;
	}

	public void Save()
	{
		try
		{
			Directory.CreateDirectory(StoreDir);
			Dictionary<string, object> data = new Dictionary<string, object>
			{
				["active"] = _active,
				["dirty"] = _dirty,
				["working"] = _working.Fans.ToDictionary(kv => kv.Key, kv => (object)new Dictionary<string, object>
					{
						["enabled"] = kv.Value.Enabled,
						["mode"] = kv.Value.Mode,
						["source"] = kv.Value.SourceId,
						["minTemp"] = kv.Value.MinTemp,
						["minPct"] = kv.Value.MinPct,
						["maxTemp"] = kv.Value.MaxTemp,
						["maxPct"] = kv.Value.MaxPct,
						["fixedPct"] = kv.Value.FixedPct,
						["spinUp"] = kv.Value.SpinUp,
						["spinDown"] = kv.Value.SpinDown,
						["curve"] = kv.Value.Curve.Select(x => x.ToArray()).ToList(),
					}),
				["engine"] = _engineOn,
				["gpuOwnership"] = _gpuSaved.ToDictionary(kv => kv.Key, kv => (object)SettingsDict(kv.Value)),
				["overrides"] = new Dictionary<string, string>(_nameOverrides),
				["hidden"] = _hidden.ToList(),
				["profiles"] = _profiles.Where(p => !p.Builtin).Select(p => new Dictionary<string, object>
				{
					["name"] = p.Name,
					["fans"] = p.Fans.ToDictionary(kv => kv.Key, kv => (object)new Dictionary<string, object>
					{
						["enabled"] = kv.Value.Enabled,
						["mode"] = kv.Value.Mode,
						["source"] = kv.Value.SourceId,
						["minTemp"] = kv.Value.MinTemp,
						["minPct"] = kv.Value.MinPct,
						["maxTemp"] = kv.Value.MaxTemp,
						["maxPct"] = kv.Value.MaxPct,
						["fixedPct"] = kv.Value.FixedPct,
						["spinUp"] = kv.Value.SpinUp,
						["spinDown"] = kv.Value.SpinDown,
						["curve"] = kv.Value.Curve
					})
				}).ToList()
			};
			string json = JsonSerializer.Serialize(data, new JsonSerializerOptions
			{
				WriteIndented = true,
				Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping
			});
			string tmp = StorePath + ".tmp";
			File.WriteAllText(tmp, json);
			File.Move(tmp, StorePath, overwrite: true);
		}
		catch (Exception ex)
		{
			LogService.Info("fanhub: save failed: " + ex.Message);
		}
	}

	private static Dictionary<string, object> SettingsDict(FanSettings v)
	{
		return new Dictionary<string, object>
		{
			["enabled"] = v.Enabled,
			["mode"] = v.Mode,
			["source"] = v.SourceId,
			["minTemp"] = v.MinTemp,
			["minPct"] = v.MinPct,
			["maxTemp"] = v.MaxTemp,
			["maxPct"] = v.MaxPct,
			["fixedPct"] = v.FixedPct,
			["spinUp"] = v.SpinUp,
			["spinDown"] = v.SpinDown,
			["curve"] = v.Curve.Select(x => x.ToArray()).ToList()
		};
	}

	// ---------------- state json ----------------

	public string BuildStateJson()
	{
		StringBuilder sb = new StringBuilder();
		sb.Append("{\"fans\":[");
		bool first = true;
		foreach (LiveFan f in _fans)
		{
			sb.Append(first ? "" : ",");
			first = false;
			FanSettings fs = f.Info.CanControl ? SettingsFor(f.Info.Id) : new FanSettings();
			GpuFanOwner gpuOwner = GpuFanOwner.Normal;
			string gpuReason = string.Empty;
			if (IsGpuGroup(f.Info.Group))
			{
				gpuOwner = _gpuOwn.OwnerFor(GpuFanTarget.OfFan(f.Info.Group, f.Info.GpuModel), out gpuReason);
			}
			sb.Append("{\"id\":\"").Append(E(f.Info.Id))
				.Append("\",\"name\":\"").Append(E(f.Info.Name))
				.Append("\",\"group\":\"").Append(E(f.Info.Group))
				.Append("\",\"canControl\":").Append(f.Info.CanControl ? "true" : "false")
				.Append(",\"identifying\":").Append(_identify.ContainsKey(f.Info.Id) ? "true" : "false")
				.Append(",\"aio\":\"").Append(E(f.Info.Aio)).Append("\",\"aioreason\":\"").Append(E(f.Info.AioReason)).Append("\"")
				.Append(",\"hidden\":").Append(_hidden.Contains(f.Info.Id) ? "true" : "false")
				.Append(",\"locked\":").Append(gpuOwner != GpuFanOwner.Normal ? "true" : "false")
				.Append(",\"owner\":\"").Append(E(gpuOwner.ToString())).Append("\",\"lockReason\":\"").Append(E(gpuReason)).Append("\"")
				.Append(",\"rpm\":").Append(f.Info.Rpm.HasValue ? Num(f.Info.Rpm.Value) : "null")
				.Append(",\"duty\":").Append(f.LastWritten.HasValue ? Num(f.LastWritten.Value) : (f.Info.Duty.HasValue ? Num(f.Info.Duty.Value) : "null"))
				.Append(",\"min\":").Append(Num(f.Info.ControlMin))
				.Append(",\"max\":").Append(Num(f.Info.ControlMax))
				.Append(",\"settings\":{\"enabled\":").Append(fs.Enabled ? "true" : "false")
				.Append(",\"mode\":\"").Append(E(fs.Mode))
				.Append("\",\"source\":\"").Append(E(fs.SourceId))
				.Append("\",\"minTemp\":").Append(Num(fs.MinTemp))
				.Append(",\"minPct\":").Append(Num(fs.MinPct))
				.Append(",\"maxTemp\":").Append(Num(fs.MaxTemp))
				.Append(",\"maxPct\":").Append(Num(fs.MaxPct))
				.Append(",\"fixedPct\":").Append(Num(fs.FixedPct))
				.Append(",\"spinUp\":").Append(Num(fs.SpinUp)).Append(",\"spinDown\":").Append(Num(fs.SpinDown))
				.Append(",\"curve\":[").Append(string.Join(",", fs.Curve.Select(p => "[" + Num(p[0]) + "," + Num(p[1]) + "]")))
				.Append("]}}");
		}
		sb.Append("],\"sources\":[");
		first = true;
		foreach (LiveSource s in _sources)
		{
			sb.Append(first ? "" : ",");
			first = false;
			sb.Append("{\"id\":\"").Append(E(s.Info.Id))
				.Append("\",\"name\":\"").Append(E(s.Info.Name))
				.Append("\",\"value\":").Append(s.Info.Value.HasValue ? Num(s.Info.Value.Value) : "null")
				.Append("}");
		}
		sb.Append("],\"profiles\":[");
		first = true;
		foreach (Profile p in _profiles)
		{
			sb.Append(first ? "" : ",");
			first = false;
			sb.Append("{\"name\":\"").Append(E(p.Name)).Append("\",\"builtin\":").Append(p.Builtin ? "true" : "false").Append("}");
		}
		sb.Append("],\"active\":\"").Append(E(_active)).Append("\"");
		sb.Append(",\"dirty\":").Append(_dirty ? "true" : "false").Append(",\"pendingSwitch\":\"").Append(E(_pendingSwitch)).Append("\"");
		sb.Append(",\"engine\":").Append(_engineOn ? "true" : "false");
		sb.Append(",\"suggested\":\"").Append(E(_suggested)).Append("\"");
		sb.Append(",\"aioDevice\":\"").Append(E(_aioDevice)).Append("\",\"aioSuspect\":").Append(_aioSuspectDevice ? "true" : "false");
		sb.Append(",\"conflicts\":[");
		first = true;
		foreach (ConflictInfo c in DetectConflicts())
		{
			sb.Append(first ? "" : ",");
			first = false;
			sb.Append("{\"name\":\"").Append(E(c.Name)).Append("\",\"pid\":").Append(c.Pid).Append("}");
		}
		sb.Append("]}");
		return sb.ToString();
	}

	private static string E(string? s)
	{
		if (string.IsNullOrEmpty(s))
		{
			return "";
		}
		StringBuilder sb = new StringBuilder();
		foreach (char ch in s)
		{
			switch (ch)
			{
				case '\\': sb.Append("\\\\"); break;
				case '"': sb.Append("\\\""); break;
				case '\n': sb.Append("\\n"); break;
				case '\r': sb.Append("\\r"); break;
				case '\t': sb.Append("\\t"); break;
				default:
					if (ch < 0x20)
					{
						sb.Append("\\u").Append(((int)ch).ToString("x4"));
					}
					else
					{
						sb.Append(ch);
					}
					break;
			}
		}
		return sb.ToString();
	}

	private static string Num(double d) => d.ToString("0.###", CultureInfo.InvariantCulture);

	// ---------------- payload parsing helpers ----------------

	private static string ParseStr(string payload, string name)
	{
		try
		{
			using JsonDocument doc = JsonDocument.Parse(payload ?? "");
			if (doc.RootElement.ValueKind == JsonValueKind.Object && doc.RootElement.TryGetProperty(name, out JsonElement v))
			{
				return v.ValueKind == JsonValueKind.String ? (v.GetString() ?? "") : v.GetRawText();
			}
		}
		catch
		{
		}
		return "";
	}

	private static bool ParseBool(string payload, string name)
	{
		string raw = ParseStr(payload, name);
		return raw == "1" || raw.Equals("true", StringComparison.OrdinalIgnoreCase);
	}

	private static double? ParseOptD(string payload, string name)
	{
		try
		{
			using JsonDocument d = JsonDocument.Parse(payload);
			if (d.RootElement.TryGetProperty(name, out JsonElement v) && v.ValueKind == JsonValueKind.Number)
			{
				return v.GetDouble();
			}
		}
		catch
		{
		}
		return null;
	}

	private static double ParseD(string payload, string name, double fallback)
	{
		string raw = ParseStr(payload, name);
		return double.TryParse(raw, NumberStyles.Float, CultureInfo.InvariantCulture, out double v) ? v : fallback;
	}

	private static List<double[]> ParseCurve(string payload)
	{
		List<double[]> pts = new List<double[]>();
		try
		{
			using JsonDocument doc = JsonDocument.Parse(payload ?? "");
			if (doc.RootElement.TryGetProperty("pts", out JsonElement arr) && arr.ValueKind == JsonValueKind.Array)
			{
				foreach (JsonElement p in arr.EnumerateArray())
				{
					if (p.ValueKind == JsonValueKind.Array && p.GetArrayLength() >= 2 &&
					    p[0].ValueKind == JsonValueKind.Number && p[1].ValueKind == JsonValueKind.Number)
					{
						pts.Add(new double[] { p[0].GetDouble(), p[1].GetDouble() });
					}
				}
			}
		}
		catch
		{
		}
		return pts;
	}

	// ---------------- conflicts ----------------

	private sealed class ConflictInfo
	{
		public string Name = "";
		public int Pid;
	}

	private static List<ConflictInfo> DetectConflicts()
	{
		List<ConflictInfo> list = new List<ConflictInfo>();
		foreach (Process p in Process.GetProcesses())
		{
			try
			{
				string n = (p.ProcessName ?? "").Trim();
				if (ConflictExes.Any(c => n.StartsWith(c, StringComparison.OrdinalIgnoreCase)))
				{
					list.Add(new ConflictInfo { Name = n, Pid = p.Id });
				}
			}
			catch
			{
			}
			finally
			{
				try { p.Dispose(); } catch { }
			}
		}
		return list;
	}

	public static int CloseConflicts()
	{
		int killed = 0;
		foreach (ConflictInfo c in DetectConflicts())
		{
			try
			{
				using Process p = Process.GetProcessById(c.Pid);
				p.Kill(entireProcessTree: true);
				killed++;
			}
			catch
			{
			}
		}
		return killed;
	}

	public void Dispose()
	{
		try
		{
			_gpuOwn.Changed -= OnGpuOwnershipChanged;
			lock (_gate)
			{
				foreach (KeyValuePair<string, FanSettings> item in _gpuSaved)
				{
					if (FanById(item.Key) != null)
					{
						CopySettings(SettingsFor(item.Key), item.Value);
					}
				}
				_gpuSaved.Clear();
				_appliedOwner.Clear();
				Save();
				StopEngineAndRelease();
				_engineOn = false;
			}
			_computer?.Close();
		}
		catch
		{
		}
	}
}
