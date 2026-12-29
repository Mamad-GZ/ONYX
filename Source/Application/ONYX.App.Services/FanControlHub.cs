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
using ONYX.App.Engine;

namespace ONYX.App.Services;

public sealed class FanControlHub : IDisposable
{
	/// <summary>
	/// Read-only projection of the GPU Smart Fan Curve profile that GPU Tuning
	/// has selected. It is derived from the tuning settings on every push; the
	/// Fan Control tab never edits or stores an independent copy.
	/// </summary>
	public sealed record SmartFanProfile(string Profile, IReadOnlyList<double[]> Curve, double StartC, double MinPct, bool Active);

	private static readonly string[] BuiltinNames = FanProfileRules.BuiltinNames;
	private const int CurrentProfileVersion = 2;

	private static readonly string[] ConflictExes =
	{
		"FanControl", "MSIAfterburner", "RivaTuner", "EVGA.PrecisionX.Srv", "EVGA Precision X1", "iCUE",
		"GTLive", "GPU Tweak", "NZXT CAM", "SapphireTriXX", "TriXX", "AORUS Engine", "RazerCortex",
	};

	private sealed class FanInfo
	{
		public string Id = "";
		public string StableKey = "";
		public string Name = "";
		public string Group = "";
		public string Controller = "";
		public string Role = FanSafetyRules.RoleCase;
		public bool Gpu;
		public string GpuVendor = "";
		public string GpuModel = "";
		public int SharedCount = 1;
		public bool CanControl;
		public bool CanStop;
		public bool Calibrated;
		public bool StopObserved;
		public double StartDuty;
		public double StopDuty;
		public double? Rpm;
		public double? Duty;
		public double ControlMin;
		public double ControlMax = 100.0;
		public List<double> TachRpms = new List<double>();
		public string Aio = "";
		public string AioReason = "";
	}

	private sealed class CalibrationRecord
	{
		public bool Calibrated;
		public bool StopObserved;
		public double StartDuty;
		public double StopDuty;
	}

	private sealed class SourceInfo
	{
		public string Id = "";
		public string Name = "";
		public string Group = "";
		public string Kind = "other";
		public double? Value;
	}

	// FanSettings and Profile live in ONYX.App.Engine (FanProfileStore) so the
	// persistence rules are pure and the rules harness can round-trip them.

	private sealed class LiveFan
	{
		public FanInfo Info = new FanInfo();
		public IHardware? Hardware;
		public IControl? Control;
		public ISensor? RpmSensor;
		public ISensor? DutySensor;
		public List<ISensor> TachSensors = new List<ISensor>();
		public Func<double, Task<bool>>? AsyncSetter;
		public Func<Task<bool>>? ResetOp;
		public double? LastWritten;
		public string LastError = "";
		public bool Calibrating;
		public int CalibrationStep;
		public int CalibrationTotal;
		public string CalibrationStatus = "";
		public double CalibrationDuty;
		public double EmaTemp;
		public DateTime LastTickUtc;
		public double LastCurveTemp;
		public double? LastCurveDuty;
		public bool Confirmed = true;
		public bool StartAssistActive;
		public DateTime StartAssistUntilUtc;
		public double StartAssistDuty;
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
	// Names that were actually present in the store on the last Load(). Used to
	// tell a persisted profile apart from one EnsureProfiles() just rebuilt
	// from defaults (legacy stores never persisted built-in profiles).
	private readonly HashSet<string> _storeProfileNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
	private readonly Dictionary<string, string> _nameOverrides = new Dictionary<string, string>();

private readonly Dictionary<string, CancellationTokenSource> _identify = new Dictionary<string, CancellationTokenSource>();
	private readonly Dictionary<string, CancellationTokenSource> _calibration = new Dictionary<string, CancellationTokenSource>(StringComparer.Ordinal);

	private readonly HashSet<string> _hidden = new HashSet<string>(StringComparer.Ordinal);
	private readonly Dictionary<string, CalibrationRecord> _calibrationSaved = new Dictionary<string, CalibrationRecord>(StringComparer.Ordinal);
	private SmartFanProfile? _smartProfile;

	private string _aioDevice = "";
	private bool _aioSuspectDevice;
	private Computer? _computer;
	private bool _scanned;
	private bool _amdGpu;
	private string _active = "Balanced";
	private int _profileVersion;
	private Profile _working = new Profile();
	private Profile _applied = new Profile();
	private bool _dirty;
	private readonly Dictionary<string, (FanSettings Settings, double? Duty)> _planJournal = new Dictionary<string, (FanSettings, double?)>(StringComparer.Ordinal);
	private DateTime _planConfirmUntil = DateTime.MinValue;
	private string _planState = "idle";
	private int _planFailed;
	private string _pendingSwitch = "";
	private bool _engineOn;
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

	public void SetSmartProfile(SmartFanProfile? profile)
	{
		lock (_gate)
		{
			_smartProfile = profile;
		}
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

	// Ownership gates hardware writes; it never edits the user's settings.
	// The control loop already skips an owned GPU fan, so this only tracks
	// transitions and clears stale ramp state. Releasing the lease lets the
	// loop resume from the saved settings.
	public void SyncGpuOwnership()
	{
		lock (_gate)
		{
			if (!_scanned)
			{
				return;
			}
			foreach (LiveFan f in _fans)
			{
				if (!f.Info.Gpu)
				{
					continue;
				}
				GpuFanOwner owner = _gpuOwn.OwnerFor(GpuFanTarget.OfFan(f.Info.GpuVendor, f.Info.GpuModel), out string reason);
				_appliedOwner.TryGetValue(f.Info.Id, out GpuFanOwner prev);
				if (owner != prev)
				{
					f.RampTo = null;
					f.LastCurveDuty = null;
					if (owner != GpuFanOwner.Normal)
					{
						LogService.Info("fanhub: " + owner + " owns gpu fan '" + f.Info.Name + "'" + ((reason.Length > 0) ? (" (" + reason + ")") : ""));
					}
					else
					{
						LogService.Info("fanhub: gpu fan '" + f.Info.Name + "' returned to fan control");
					}
					_appliedOwner[f.Info.Id] = owner;
				}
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
				CopySettings(AppliedSettingsFor(item.Key), item.Value);
			}
		}
		_pendingGpuRestore = null;
		Save();
	}

	private static void CopySettings(FanSettings dst, FanSettings src)
	{
		dst.Enabled = src.Enabled;
		dst.Mode = src.Mode;
		dst.Preset = src.Preset;
		dst.SourceId = src.SourceId;
		dst.MinTemp = src.MinTemp;
		dst.MinPct = src.MinPct;
		dst.MaxTemp = src.MaxTemp;
		dst.MaxPct = src.MaxPct;
		dst.FixedPct = src.FixedPct;
		dst.AllowStop = src.AllowStop;
		dst.StartPct = src.StartPct;
		dst.StopPct = src.StopPct;
		dst.SpinUp = src.SpinUp;
		dst.SpinDown = src.SpinDown;
		dst.ResponseSeconds = src.ResponseSeconds;
		dst.HysteresisC = src.HysteresisC;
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
				if (f.TachSensors.Count > 0)
				{
					f.Info.TachRpms = f.TachSensors.Select(x => (double)(x.Value ?? 0f)).ToList();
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
		return t;
	}

	private void Scan()
	{
		try
		{
			NormalizeProfileNames();
			MigrateProfileReferences();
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
									Group = partName,
									Kind = FanSafetyRules.KindOf(part.HardwareType.ToString()),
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
					string partName = (part.Name ?? "").Trim();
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
											StableKey = FanIdentityRules.StableKey(FanIdentityRules.CleanHardwareName(part.HardwareType.ToString(), partName), FanIdentityRules.DisplayGroup(part.HardwareType.ToString(), s.Name), s.Index, gpu),
											Name = FriendlyBoardName(s.Name),
											Group = FanIdentityRules.DisplayGroup(part.HardwareType.ToString(), s.Name),
											Controller = FanIdentityRules.CleanHardwareName(part.HardwareType.ToString(), partName),
											Role = FanSafetyRules.RoleOf(s.Name),
											Gpu = gpu,
											GpuVendor = isNv ? "nvidia" : isAmd ? "amd" : (isIntelGpu ? "intel" : ""),
											CanControl = false,
											Rpm = s.Value,
											TachRpms = new List<double> { s.Value ?? 0.0 },
											ControlMin = 0.0,
											ControlMax = 100.0
										},
										Hardware = part,
										RpmSensor = s,
										TachSensors = new List<ISensor> { s }
									});
									continue;
								}
							}
						}

						IControl? control = s.Control;
						bool canControl = control != null;
						string controller = FanIdentityRules.CleanHardwareName(part.HardwareType.ToString(), partName);
						string groupName = FanIdentityRules.DisplayGroup(part.HardwareType.ToString(), isCtrlSensor ? (rpmPair?.Name ?? s.Name) : s.Name);
						string name = gpu
							? FanIdentityRules.GpuTitle(hwName, s.Name, fans.Count(o => !string.IsNullOrEmpty(o.Info.GpuModel) && string.Equals(o.Info.Controller, controller, StringComparison.Ordinal)) + 1)
							: FriendlyBoardName(groupName);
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
						string role = FanSafetyRules.RoleOf(name + " " + hay);
						if (gpu)
						{
							role = FanSafetyRules.RoleGpu;
						}
						if (aioLvl == "confirmed" && !gpu)
						{
							role = FanSafetyRules.RolePump;
						}
						double cMin = control?.MinSoftwareValue ?? 0.0;
						List<ISensor> tachSensors = part.Sensors
							.Where(x => x.SensorType == SensorType.Fan && x.Index == s.Index && x.Value.HasValue)
							.ToList();
						List<double> tachRpms = tachSensors.Select(x => (double)x.Value.GetValueOrDefault()).ToList();
						if (tachRpms.Count == 0 && rpmPair?.Value.HasValue == true)
						{
							tachRpms.Add(rpmPair.Value.GetValueOrDefault());
						}
						fans.Add(new LiveFan
						{
							Info = new FanInfo
							{
								Id = "lhm:f" + n++,
								StableKey = FanIdentityRules.StableKey(controller, groupName, s.Index, gpu),
								Name = name,
								Group = groupName,
								Controller = controller,
								Role = role,
								Gpu = gpu,
								GpuVendor = isNv ? "nvidia" : isAmd ? "amd" : (isIntelGpu ? "intel" : ""),
								GpuModel = gpu ? hwName : "",
								CanControl = canControl && !isNv, // NVIDIA handled via helper pipe below
								CanStop = canControl && cMin <= 0.0 && role != FanSafetyRules.RolePump,
								ControlMin = cMin,
								ControlMax = control?.MaxSoftwareValue ?? 100.0,
								Rpm = rpmPair?.Value ?? (s.SensorType == SensorType.Fan ? s.Value : null),
								Duty = s.SensorType == SensorType.Control ? s.Value : (float?)null,
								TachRpms = tachRpms,
								Aio = aioLvl,
								AioReason = aioWhy
							},
							Hardware = part,
							Control = canControl && !isNv ? control : null,
							RpmSensor = rpmPair ?? (s.SensorType == SensorType.Fan ? s : null),
							DutySensor = s.SensorType == SensorType.Control ? s : (control as ISensor),
							TachSensors = tachSensors
						});
					}
				}
			}

			_amdGpu = amdGpu;
			Computer? old = _computer;
			_computer = c;
			try { old?.Close(); } catch { }

			// NVIDIA GPU fans: control through helper (NVAPI w/ manual hold)
			foreach (LiveFan f in fans.Where(f => f.Info.GpuVendor == "nvidia").ToList())
			{
				f.Info.CanControl = true;
				f.AsyncSetter = PinNvidiaAsync;
				f.ResetOp = ResetNvidiaAsync;
			}
			// AMD GPU fans: control through ODN
			foreach (LiveFan f2 in fans.Where(f => f.Info.GpuVendor == "amd").ToList())
			{
				f2.Info.CanControl = true;
				f2.AsyncSetter = delegate(double pct)
				{
					return Task.FromResult(ONYX.App.Engine.LeverIo.AmdSetFanFlatPct((int)Math.Round(pct)));
				};
				f2.ResetOp = delegate
				{
					return Task.FromResult(ONYX.App.Engine.LeverIo.AmdResetFan());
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
				Info = new SourceInfo { Id = "cpu:pkg", Name = "دمای پردازنده (CPU Package)", Group = "CPU", Kind = "cpu", Value = _health?.LastCpuTempC },
				Reader = () => _health?.LastCpuTempC
			});
			sources.Add(new LiveSource
			{
				Info = new SourceInfo { Id = "gpu:core", Name = "دمای کارت گرافیک (Core)", Group = "GPU", Kind = "gpu", Value = _health?.LastGpuTempC },
				Reader = () => _health?.LastGpuTempC
			});
			sources.Add(new LiveSource
			{
				Info = new SourceInfo { Id = "gpu:hot", Name = "هات‌اسپات کارت گرافیک", Group = "GPU", Kind = "gpu", Value = _health?.LastGpuHotspotC },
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

			// Name overrides, hidden state and calibration are keyed by the
			// stable hardware identity. Legacy "lhm:fN" entries are migrated once.
			foreach (LiveFan f in _fans)
			{
				string stable = f.Info.StableKey;
				if (_nameOverrides.TryGetValue(stable, out string? ov) && !string.IsNullOrWhiteSpace(ov))
				{
					f.Info.Name = ov;
				}
				else if (_nameOverrides.TryGetValue(f.Info.Id, out string? legacy) && !string.IsNullOrWhiteSpace(legacy))
				{
					_nameOverrides[stable] = legacy;
					_nameOverrides.Remove(f.Info.Id);
					f.Info.Name = legacy;
				}
				if (_hidden.Contains(f.Info.Id))
				{
					_hidden.Remove(f.Info.Id);
					_hidden.Add(stable);
				}
				if (_calibrationSaved.TryGetValue(stable, out CalibrationRecord? cal) && cal != null && cal.Calibrated)
				{
					if (FanSafetyRules.IsAcceptableCalibration(cal.StartDuty, f.Info.ControlMin, f.Info.ControlMax))
					{
						f.Info.Calibrated = true;
						f.Info.StartDuty = cal.StartDuty;
						// Legacy records have no measured stop boundary. Keep the
						// start result but require a new calibration for stopping.
						if (cal.StopObserved && FanSafetyRules.IsPlausibleStopDuty(cal.StopDuty, f.Info.ControlMin, f.Info.ControlMax))
						{
							f.Info.StopObserved = true;
							f.Info.StopDuty = cal.StopDuty;
						}
					}
					else
					{
						// A stored 100% (or otherwise pinned) start duty from an
						// older calibration must never disable fan control.
						f.CalibrationStatus = "invalid";
						f.LastError = "cal-invalid";
					}
				}
			}
			foreach (LiveFan f in _fans)
			{
				f.Info.SharedCount = string.IsNullOrEmpty(f.Info.Controller)
					? 1
					: Math.Max(1, _fans.Count(o => string.Equals(o.Info.Controller, f.Info.Controller, StringComparison.Ordinal)));
			}

			EnsureProfiles(prev);
			Profile? act2 = _profiles.FirstOrDefault(x => x.Name.Equals(_active, StringComparison.OrdinalIgnoreCase));
			if (act2 != null)
			{
				// Legacy stores hold no entry for a built-in active profile, so
				// EnsureProfiles just rebuilt it from defaults while the persisted
				// "working" copy still carries the state the user applied. Adopt
				// it before the snapshots are cloned from the profile, otherwise
				// the defaults overwrite the user's settings on every start.
				if (FanProfileStore.ShouldAdoptWorking(_dirty, _working.Fans.Count, _storeProfileNames.Contains(act2.Name)))
				{
					foreach (KeyValuePair<string, FanSettings> kv in _working.Fans)
					{
						act2.Fans[kv.Key] = Clone(kv.Value);
					}
					_storeProfileNames.Add(act2.Name);
					LogService.Info("fanhub: adopted persisted working state into profile '" + act2.Name + "'");
				}
				// _applied is the snapshot the engine is allowed to drive. Staged
				// edits live in _working until the user presses Apply.
				_applied = CloneProfile(act2);
				if (!_dirty)
				{
					_working = CloneProfile(act2);
				}
			}
			_scanned = true;
			LogService.Info("fanhub: scan complete fans=" + fans.Count + " controllable=" + fans.Count(f2 => f2.Info.CanControl) + " sources=" + sources.Count);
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

	private async Task<bool> ResetNvidiaAsync()
	{
		try
		{
			return await _helper.GpuFanResetAsync().ConfigureAwait(false);
		}
		catch (Exception ex)
		{
			LogService.Warn("fanhub: nvidia fan reset failed: " + ex.GetType().Name + " " + ex.Message);
			return false;
		}
	}

	private void MigrateProfileReferences()
	{
		if (_profileVersion >= CurrentProfileVersion)
		{
			return;
		}
		string oldActive = _active;
		_active = FanProfileRules.MigrateLegacyProfileName(_active);
		_pendingSwitch = FanProfileRules.MigrateLegacyProfileName(_pendingSwitch);
		if (_working.Fans.Count > 0)
		{
			_working.Name = FanProfileRules.MigrateLegacyProfileName(_working.Name);
		}
		if (_applied.Fans.Count > 0)
		{
			_applied.Name = FanProfileRules.MigrateLegacyProfileName(_applied.Name);
		}
		_profileVersion = CurrentProfileVersion;
		LogService.Info("fanhub: migrated profile references '" + oldActive + "' -> '" + _active + "'");
		Save();
	}

	private void NormalizeProfileNames()
	{
		HashSet<string> taken = new HashSet<string>(_profiles.Select(p => p.Name), StringComparer.OrdinalIgnoreCase);
		foreach (Profile p in _profiles.Where(x => !x.Builtin && FanProfileRules.IsBuiltinName(x.Name)).ToList())
		{
			string old = p.Name;
			p.Name = FanProfileRules.UniqueCustomName(old, taken);
			taken.Add(p.Name);
			if (_active.Equals(old, StringComparison.OrdinalIgnoreCase))
			{
				_active = p.Name;
			}
			if (_working.Name.Equals(old, StringComparison.OrdinalIgnoreCase))
			{
				_working.Name = p.Name;
			}
			if (_applied.Name.Equals(old, StringComparison.OrdinalIgnoreCase))
			{
				_applied.Name = p.Name;
			}
			LogService.Info("fanhub: kept custom profile '" + old + "' as '" + p.Name + "'");
		}
	}

	private void EnsureProfiles(Dictionary<string, FanSettings>? prev)
	{
		foreach (string name in BuiltinNames)
		{
			Profile? p = _profiles.FirstOrDefault(x => x.Builtin && x.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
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
		bool gpu = fan.Info.Gpu;
		if (gpu)
		{
			return _sources.FirstOrDefault(s => s.Info.Id == "gpu:core")?.Info.Id ?? _sources.FirstOrDefault()?.Info.Id ?? "";
		}
		return _sources.FirstOrDefault(s => s.Info.Id == "cpu:pkg")?.Info.Id ?? _sources.FirstOrDefault()?.Info.Id ?? "";
	}

	private FanSettings DefaultFor(string profile, LiveFan fan)
	{
		string preset = profile == "Silent" ? "silent" : profile == "Cool" ? "cool" : "balanced";
		(double T, double P)[] pts = FanSafetyRules.PresetCurve(preset, fan.Info.Role);
		return new FanSettings
		{
			Enabled = true,
			Mode = "curve",
			Preset = preset,
			SourceId = PickSource(fan),
			Curve = pts.Select(t => new double[] { t.T, t.P }).ToList()
		};
	}

	private static FanSettings Clone(FanSettings s) => FanProfileStore.Clone(s);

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
			profile = AppliedProfile();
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
			if (f.Info.Gpu && _gpuOwn.OwnerFor(GpuFanTarget.OfFan(f.Info.GpuVendor, f.Info.GpuModel)) != GpuFanOwner.Normal)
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
			if (f.Calibrating)
			{
				continue;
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
			double rawTemp = temp.Value;
			double dt = f.LastTickUtc == default ? 2.0 : Math.Clamp((nowUtc - f.LastTickUtc).TotalSeconds, 0.2, 10.0);
			f.LastTickUtc = nowUtc;
			f.EmaTemp = FanSafetyRules.ShapedTemp(f.EmaTemp, rawTemp, dt, fs.ResponseSeconds);
			bool emergency = IsEmergency(rawTemp);
			double curveTemp = FanSafetyRules.HoldsHysteresis(f.EmaTemp, f.LastCurveTemp, f.LastCurveDuty, fs.HysteresisC)
				? f.LastCurveTemp : f.EmaTemp;
			double desired = fs.Mode == "linear" ? LinearPoint(fs, curveTemp) : fs.Mode == "fixed" ? fs.FixedPct : CurvePoint(fs, curveTemp);
			if (!emergency && fs.Mode != "fixed")
			{
				f.LastCurveTemp = f.EmaTemp;
				f.LastCurveDuty = desired;
			}
			double startPct = fs.StartPct >= 0.0 ? fs.StartPct : f.Info.StartDuty;
			double stopPct = fs.StopPct >= 0.0 ? fs.StopPct : f.Info.StopDuty;
			bool stopAvailable = f.Info.CanStop && f.Info.Calibrated && f.Info.StopObserved &&
				!FanSafetyRules.IsPump(f.Info.Role);
			bool allowStop = fs.AllowStop && stopAvailable;
			FanSafetyRules.DutyDecision safety = FanSafetyRules.ResolveDuty(
				desired, f.Info.ControlMin, f.Info.ControlMax, stopPct, allowStop, f.Info.Role, emergency);
			desired = Math.Clamp(safety.Duty, f.Info.ControlMin, f.Info.ControlMax);
			desired = UpdateStartAssist(f, desired, nowUtc, startPct);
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
				f.LastError = "";
				f.LastWritten = target;
				if (f.Info.GpuVendor == "nvidia")
				{
					foreach (LiveFan twin in fans.Where(x => x != f && x.Info.GpuVendor == "nvidia"))
					{
						twin.LastWritten = target;
					}
				}
			}
			else
			{
				f.LastError = "write-failed";
			}
		}
		if (_planConfirmUntil != DateTime.MinValue)
		{
			await FinishPlanConfirmation().ConfigureAwait(false);
		}
	}

	// Verifies that a freshly applied plan actually reached the hardware. A
	// channel with a duty sensor must report within 15% of what was commanded;
	// channels that fail are put back on their pre-apply setting. Fans without
	// a duty sensor cannot be verified and are treated as confirmed.
	private async Task FinishPlanConfirmation()
	{
		if (_planConfirmUntil == DateTime.MinValue)
		{
			return;
		}
		DateTime now = DateTime.UtcNow;
		List<string> unconfirmed;
		lock (_gate)
		{
			foreach (KeyValuePair<string, (FanSettings Settings, double? Duty)> kv in _planJournal)
			{
				LiveFan? f = FanById(kv.Key);
				if (f == null)
				{
					continue;
				}
				if (f.DutySensor == null)
				{
					f.Confirmed = true;
					continue;
				}
				double? reported = f.Info.Duty;
				double? commanded = f.LastWritten;
				if (FanSafetyRules.DutyMatches(reported, commanded))
				{
					f.Confirmed = true;
				}
				else if (!f.Confirmed && f.LastError.Length == 0)
				{
					f.LastError = "confirm-pending";
				}
			}
			if (now < _planConfirmUntil)
			{
				return;
			}
			unconfirmed = _planJournal.Keys
				.Where(id => FanById(id) is LiveFan uf && !uf.Confirmed)
				.ToList();
		}
		foreach (string id in unconfirmed)
		{
			LiveFan? f = FanById(id);
			if (f == null)
			{
				continue;
			}
			FanSettings restore;
			double? duty;
			lock (_gate)
			{
				if (!_planJournal.TryGetValue(id, out (FanSettings Settings, double? Duty) entry))
				{
					continue;
				}
				restore = entry.Settings;
				duty = entry.Duty;
				if (_applied.Fans.TryGetValue(id, out FanSettings? cur))
				{
					CopySettings(cur, restore);
				}
			}
			if (duty.HasValue && restore.Enabled)
			{
				if (await ApplyAsync(f, duty.Value).ConfigureAwait(false))
				{
					f.LastWritten = duty.Value;
				}
			}
			else
			{
				ReleaseFan(f);
				f.LastWritten = null;
			}
			f.LastError = "plan-restored";
			f.Confirmed = true;
			f.RampTo = null;
		}
		lock (_gate)
		{
			_planFailed = unconfirmed.Count;
			_planState = unconfirmed.Count > 0 ? "failed" : "confirmed";
			_planJournal.Clear();
			_planConfirmUntil = DateTime.MinValue;
		}
	}

	// A user floor may only raise the hardware/calibration floor, never lower
	// it: ControlMin is a driver contract and a calibrated start duty is a
	// measured physical limit.
	// A short kick at the calibrated start duty gets a stopped fan spinning.
	// It is bounded in time and bypasses nothing except the user's normal cap;
	// the hardware maximum still applies. Once RPM is seen, or the window
	// expires, the ordinary curve target takes over again.
	private double UpdateStartAssist(LiveFan f, double desired, DateTime nowUtc, double startPct)
	{
		bool running = FanSafetyRules.StartupConfirmed(f.Info.Rpm);
		if (desired <= 0.0)
		{
			f.StartAssistActive = false;
			return desired;
		}
		if (!f.StartAssistActive)
		{
			bool wasOff = !f.LastWritten.HasValue || f.LastWritten.Value <= 0.5;
			if (running || !wasOff || !f.Info.Calibrated || startPct <= 0.0)
			{
				return desired;
			}
			f.StartAssistActive = true;
			f.StartAssistUntilUtc = nowUtc.AddSeconds(4.0);
			f.StartAssistDuty = startPct;
		}
		if (running)
		{
			f.StartAssistActive = false;
			return desired;
		}
		if (nowUtc >= f.StartAssistUntilUtc)
		{
			f.StartAssistActive = false;
			LogService.Info("fanhub: start assist expired for '" + f.Info.Name + "' without RPM");
			return desired;
		}
		return FanSafetyRules.StartupKick(desired, f.StartAssistDuty, f.Info.ControlMax, false);
	}

	private bool SourceValid(string id)
	{
		LiveSource? s = _sources.FirstOrDefault(x => x.Info.Id == id);
		return s != null && FanSafetyRules.IsValidTemp(s.Info.Value);
	}

	private bool IsHidden(LiveFan f)
	{
		return _hidden.Contains(f.Info.Id) || (!string.IsNullOrEmpty(f.Info.StableKey) && _hidden.Contains(f.Info.StableKey));
	}

	private bool IsOwned(LiveFan f)
	{
		return f.Info.Gpu && _gpuOwn.OwnerFor(GpuFanTarget.OfFan(f.Info.GpuVendor, f.Info.GpuModel)) != GpuFanOwner.Normal;
	}

	private bool StillEnabled(LiveFan f)
	{
		return _engineOn && AppliedProfile().Fans.TryGetValue(f.Info.Id, out FanSettings? s) && s != null && s.Enabled;
	}

	private void AppendSmart(StringBuilder sb, LiveFan f)
	{
		if (!f.Info.Gpu)
		{
			return;
		}
		sb.Append(",\"smart\":");
		SmartFanProfile? smart = _smartProfile;
		if (smart == null)
		{
			sb.Append("null");
			return;
		}
		sb.Append("{\"profile\":\"").Append(E(smart.Profile))
			.Append("\",\"active\":").Append(smart.Active ? "true" : "false")
			.Append(",\"start\":").Append(Num(smart.StartC))
			.Append(",\"min\":").Append(Num(smart.MinPct))
			.Append(",\"curve\":[").Append(string.Join(",", smart.Curve.Select(p => "[" + Num(p[0]) + "," + Num(p[1]) + "]")))
			.Append("]}");
	}

	private static bool SameSettings(FanSettings a, FanSettings b) => FanProfileStore.SameSettings(a, b);

	// Safety fuse only: at critical temperature the slew limits are bypassed
	// so cooling snaps to full. Ordinary spikes are handled by spin-up.
	private static bool IsEmergency(double temp)
	{
		return temp >= FanSafetyRules.EmergencyTempC;
	}

	// The duty window the engine will actually honor for this fan right now,
	// mirroring FanSafetyRules.ResolveDuty so the chart preview and the point
	// editor agree with what is written to hardware:
	//  - cap is the hardware control maximum (ONYX sets no ceiling of its own);
	//  - floor is the Stop % boundary while stopping is disabled, the pump's
	//    cooling floor for pumps, and the hardware minimum once stopping is
	//    genuinely allowed (the curve may then run down to a full stop).
	private static double EffectiveFloor(LiveFan f, FanSettings fs)
	{
		double min = FanSafetyRules.Clamp(f.Info.ControlMin, 0.0, 100.0);
		double max = FanSafetyRules.Clamp(f.Info.ControlMax, 0.0, 100.0);
		if (max < min)
		{
			max = min;
		}
		bool pump = FanSafetyRules.IsPump(f.Info.Role);
		bool stopAvailable = f.Info.CanStop && f.Info.Calibrated && f.Info.StopObserved && !pump;
		if (fs.AllowStop && stopAvailable)
		{
			return min;
		}
		double stopPct = fs.StopPct >= 0.0 ? fs.StopPct : f.Info.StopDuty;
		double floor = FanSafetyRules.Clamp(stopPct, min, max);
		if (pump)
		{
			floor = Math.Max(floor, Math.Min(max, FanSafetyRules.PumpFloorPct));
		}
		return floor;
	}

	private static double EffectiveCap(LiveFan f)
	{
		double max = FanSafetyRules.Clamp(f.Info.ControlMax, 0.0, 100.0);
		return Math.Max(max, FanSafetyRules.Clamp(f.Info.ControlMin, 0.0, 100.0));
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
		bool gpu = f.Info.Gpu;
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
				LiveFan? f = FanById(id);
				bool allowed = want && f != null && f.Info.CanControl;
				FanSettings fs = SettingsFor(id);
				FanSettings afs = AppliedSettingsFor(id);
				fs.Enabled = allowed;
				afs.Enabled = allowed;
				// Mirror the toggle into the named profile: the applied snapshot
				// is rebuilt from it on the next start. Only the enable flag is
				// mirrored - a hardware action must never rewrite the profile's
				// preset, curve or sensor data.
				Profile? named = _profiles.FirstOrDefault(x => x.Name.Equals(_active, StringComparison.OrdinalIgnoreCase));
				MirrorOwned(named, id, afs, (dst, src) => dst.Enabled = src.Enabled);
				if (f != null)
				{
					_planJournal.Remove(id);
					f.Confirmed = true;
					f.RampTo = null;
					f.LastCurveDuty = null;
					f.StartAssistActive = false;
					if (!allowed && f.Info.CanControl && !IsOwned(f))
					{
						// Hand this one fan back to its firmware now. Other fans
						// and the engine keep running.
						CancelCalibration(id);
						if (!f.Calibrating)
						{
							ReleaseFan(f);
							f.LastWritten = null;
							f.LastError = "";
						}
					}
				}
				RefreshDirty();
				break;
			}
			case "mode":
			{
				string mid = ParseStr(payload, "id");
				FanSettings fs = SettingsFor(mid);
				string md = ParseStr(payload, "p");
				fs.Mode = md == "linear" ? "linear" : md == "fixed" ? "fixed" : "curve";
				if (fs.Mode == "curve" && fs.Curve.Count == 0)
				{
					fs.Curve = FanSafetyRules.PresetCurve("balanced", FanById(mid)?.Info.Role ?? FanSafetyRules.RoleCase)
						.Select(t => new double[] { t.T, t.P }).ToList();
				}
				fs.Preset = "custom";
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
				fs.Preset = "custom";
				break;
			}
			case "fixed":
			{
				FanSettings fsfx = SettingsFor(ParseStr(payload, "id"));
				fsfx.FixedPct = Math.Clamp(ParseD(payload, "p", fsfx.FixedPct), 0.0, 100.0);
				fsfx.Preset = "custom";
				break;
			}
			case "curve":
			{
				FanSettings fs = SettingsFor(ParseStr(payload, "id"));
				List<double[]> pts = ParseCurve(payload);
				// Editing points makes the fan custom and records the edit as
				// its stored custom curve, so the next preset hop can restore it.
				FanProfileStore.SetCurve(fs, pts);
				break;
			}
			case "spin":
			{
				FanSettings fs = SettingsFor(ParseStr(payload, "id"));
				double? up = ParseOptD(payload, "up");
				double? dn = ParseOptD(payload, "down");
				double? rs = ParseOptD(payload, "response");
				double? hy = ParseOptD(payload, "hysteresis");
				if (up.HasValue)
				{
					fs.SpinUp = Math.Clamp(up.Value, 0.0, 100.0);
				}
				if (dn.HasValue)
				{
					fs.SpinDown = Math.Clamp(dn.Value, 0.0, 100.0);
				}
				if (rs.HasValue)
				{
					fs.ResponseSeconds = Math.Clamp(rs.Value, 0.0, 5.0);
				}
				if (hy.HasValue)
				{
					fs.HysteresisC = Math.Clamp(hy.Value, 0.0, 10.0);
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
					string storeKey = string.IsNullOrEmpty(f.Info.StableKey) ? f.Info.Id : f.Info.StableKey;
					if (name.Length > 0 && name.Length <= 60)
					{
						f.Info.Name = name;
						_nameOverrides[storeKey] = name;
					}
					else
					{
						_nameOverrides.Remove(storeKey);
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
				LiveFan? hf = FanById(hid);
				string storeKey = hf == null || string.IsNullOrEmpty(hf.Info.StableKey) ? hid : hf.Info.StableKey;
				if (ParseBool(payload, "p"))
				{
					_hidden.Add(storeKey);
				}
				else
				{
					_hidden.Remove(storeKey);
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
				_applied = CloneProfile(p);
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
			case "apply":
			{
				ApplyStaged();
				break;
			}
			case "revert":
			{
				ReloadWorking();
				break;
			}
			case "applyFan":
			{
				string afid = ParseStr(payload, "id");
				if (afid.Length > 0)
				{
					ApplyStaged(new[] { afid });
				}
				break;
			}
			case "revertFan":
			{
				string rfid = ParseStr(payload, "id");
				if (_applied.Fans.TryGetValue(rfid, out FanSettings? ap))
				{
					_working.Fans[rfid] = Clone(ap);
					RefreshDirty();
				}
				break;
			}
			case "restore":
			{
				StopEngineAndRelease();
				_engineOn = false;
				break;
			}
			case "preset":
			{
				string pid = ParseStr(payload, "id");
				LiveFan? pf = FanById(pid);
				FanSettings fs = SettingsFor(pid);
				// Preset selection mutates the staged settings only, and the
				// user's own curve is kept in its own field so picking another
				// preset can never destroy it (FanProfileStore.SelectPreset).
				FanProfileStore.SelectPreset(fs, ParseStr(payload, "p"), pf?.Info.Role ?? FanSafetyRules.RoleCase);
				break;
			}
			case "copy":
			{
				string from = ParseStr(payload, "id");
				LiveFan? srcFan = FanById(from);
				if (srcFan == null)
				{
					break;
				}
				FanSettings src = SettingsFor(from);
				foreach (string to in ParseStrArray(payload, "to"))
				{
					LiveFan? dest = FanById(to);
					if (to == from || dest == null)
					{
						continue;
					}
					FanSettings dst = SettingsFor(to);
					dst.Mode = src.Mode;
					dst.Preset = src.Preset;
					dst.SourceId = src.SourceId;
					dst.Curve = src.Curve.Select(pt => new double[] { pt[0], pt[1] }).ToList();
					dst.CustomCurve = FanProfileStore.CloneCurve(src.CustomCurve);
					dst.MinTemp = src.MinTemp;
					dst.MinPct = src.MinPct;
					dst.MaxTemp = src.MaxTemp;
					dst.MaxPct = src.MaxPct;
					dst.FixedPct = src.FixedPct;
					dst.SpinUp = src.SpinUp;
					dst.SpinDown = src.SpinDown;
					dst.ResponseSeconds = src.ResponseSeconds;
					dst.HysteresisC = src.HysteresisC;
					dst.AllowStop = src.AllowStop;
					// Never carry a value the destination hardware cannot honor.
					dst.Curve = FanSafetyRules.SanitizeCurve(dst.Curve);
					dst.CustomCurve = FanSafetyRules.SanitizeCurve(dst.CustomCurve);
					if (dst.AllowStop && (!dest.Info.CanStop || FanSafetyRules.IsPump(dest.Info.Role)))
					{
						dst.AllowStop = false;
					}
				}
				break;
			}
			case "calValues":
			{
				string cvid = ParseStr(payload, "id");
				LiveFan? cvf = FanById(cvid);
				FanSettings cfs = SettingsFor(cvid);
				FanSettings cafs = AppliedSettingsFor(cvid);
				double cvMax = cvf != null ? Math.Clamp(cvf.Info.ControlMax, 0.0, 100.0) : 100.0;
				double? sp = ParseOptD(payload, "start");
				double? tp = ParseOptD(payload, "stop");
				bool? allow = ParseOptBool(payload, "allowStop");
				if (sp.HasValue)
				{
					double v = Math.Clamp(sp.Value, 0.0, cvMax);
					cfs.StartPct = v;
					cafs.StartPct = v;
				}
				if (tp.HasValue)
				{
					double v = Math.Clamp(tp.Value, 0.0, cvMax);
					cfs.StopPct = v;
					cafs.StopPct = v;
				}
				if (allow.HasValue)
				{
					bool can = allow.Value && cvf != null && cvf.Info.CanStop && cvf.Info.Calibrated &&
						cvf.Info.StopObserved && !FanSafetyRules.IsPump(cvf.Info.Role);
					cfs.AllowStop = can;
					cafs.AllowStop = can;
				}
				Profile? cvNamed = _profiles.FirstOrDefault(px => px.Name.Equals(_active, StringComparison.OrdinalIgnoreCase));
				// The calibration result belongs to the profile, but it must not
				// rewrite the preset, curve or sensor the profile was saved with.
				MirrorOwned(cvNamed, cvid, cafs, (dst, src) =>
				{
					dst.StartPct = src.StartPct;
					dst.StopPct = src.StopPct;
					dst.AllowStop = src.AllowStop;
				});
				if (cvf != null)
				{
					cvf.RampTo = null;
					cvf.LastCurveDuty = null;
					cvf.StartAssistActive = false;
				}
				RefreshDirty();
				break;
			}
			case "calibrate":
			{
				LiveFan? cf = FanById(ParseStr(payload, "id"));
				if (cf != null)
				{
					StartCalibration(cf);
				}
				break;
			}
			case "calibrateCancel":
			{
				CancelCalibration(ParseStr(payload, "id"));
				break;
			}
			case "calibrationReset":
			{
				string rid = ParseStr(payload, "id");
				LiveFan? rf = FanById(rid);
				if (rf != null)
				{
					rf.Info.Calibrated = false;
					rf.Info.StartDuty = 0.0;
					rf.Info.StopDuty = 0.0;
					rf.Info.StopObserved = false;
					rf.StartAssistActive = false;
					rf.CalibrationStatus = "reset";
					rf.LastError = "";
					if (!string.IsNullOrEmpty(rf.Info.StableKey))
					{
						_calibrationSaved.Remove(rf.Info.StableKey);
					}
					FanSettings rfs = SettingsFor(rid);
					FanSettings rafs = AppliedSettingsFor(rid);
					rfs.StartPct = -1.0;
					rfs.StopPct = -1.0;
					rfs.AllowStop = false;
					rafs.StartPct = -1.0;
					rafs.StopPct = -1.0;
					rafs.AllowStop = false;
					Profile? rNamed = _profiles.FirstOrDefault(px => px.Name.Equals(_active, StringComparison.OrdinalIgnoreCase));
					// Resetting a calibration only clears the measured duty
					// boundaries in the saved profile, nothing else.
					MirrorOwned(rNamed, rid, rafs, (dst, src) =>
					{
						dst.StartPct = src.StartPct;
						dst.StopPct = src.StopPct;
						dst.AllowStop = src.AllowStop;
					});
					RefreshDirty();
				}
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
			wasManaged = _engineOn && AppliedProfile().Fans.TryGetValue(f.Info.Id, out FanSettings? fsx) && fsx != null && fsx.Enabled;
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

	// ---------------- fan calibration ----------------

	// Calibration is an explicit, cancellable hardware walk. It never goes
	// below the driver's ControlMin, always restores the pre-calibration duty,
	// and only records a start duty when the tachometer actually responded.
	private void StartCalibration(LiveFan f)
	{
		if (!f.Info.CanControl)
		{
			return;
		}
		if (f.Info.Gpu && _gpuOwn.OwnerFor(GpuFanTarget.OfFan(f.Info.GpuVendor, f.Info.GpuModel)) != GpuFanOwner.Normal)
		{
			return;
		}
		CancellationTokenSource cts = new CancellationTokenSource();
		lock (_gate)
		{
			if (_calibration.TryGetValue(f.Info.Id, out CancellationTokenSource? old))
			{
				try { old.Cancel(); } catch { }
			}
			_calibration[f.Info.Id] = cts;
			f.Calibrating = true;
			f.StartAssistActive = false;
			f.CalibrationStatus = "running";
			f.CalibrationStep = 0;
			f.CalibrationTotal = FanSafetyRules.CalibrationPlan(f.LastWritten ?? f.Info.Duty ?? 50.0, Math.Max(f.Info.ControlMin, FanSafetyRules.IsPump(f.Info.Role) ? FanSafetyRules.PumpFloorPct : 0.0), f.Info.ControlMax).Count;
			f.LastError = "";
		}
		_ = Task.Run(() => CalibrationLoop(f, cts));
	}

	private void CancelCalibration(string id)
	{
		CancellationTokenSource? cts;
		lock (_gate)
		{
			if (!_calibration.TryGetValue(id, out cts))
			{
				return;
			}
		}
		try { cts.Cancel(); } catch { }
	}

	// Takes three fresh tach reads for one calibration step (300 ms apart,
	// each from its own hardware update cycle). Reads that could not be taken
	// — missing sensor value or a failed update — are dropped so a stale,
	// non-updated value is never recorded as a sample. Two fresh reads are the
	// minimum evidence for a step; below that the step is reported as "no
	// sample" (null) and skipped entirely instead of being guessed.
	private async Task<List<double>?> SampleRpmReadsAsync(LiveFan f, CancellationToken token)
	{
		List<double> reads = new List<double>(3);
		for (int i = 0; i < 3; i++)
		{
			if (i > 0)
			{
				await Task.Delay(300, token).ConfigureAwait(false);
			}
			double? value = null;
			lock (_gate)
			{
				try
				{
					f.Hardware?.Update();
					value = f.RpmSensor?.Value;
				}
				catch
				{
					value = null;
				}
			}
			if (value.HasValue && !double.IsNaN(value.Value) && value.Value >= 0.0f)
			{
				reads.Add(Math.Max(0.0, value.Value));
			}
		}
		return reads.Count >= 2 ? reads : null;
	}

	private static string CalibrationCode(FanSafetyRules.CalibrationOutcome outcome)
	{
		return outcome switch
		{
			FanSafetyRules.CalibrationOutcome.NoTachometer => "no-tachometer",
			FanSafetyRules.CalibrationOutcome.DidNotStart => "did-not-start",
			FanSafetyRules.CalibrationOutcome.Inconclusive => "inconclusive",
			FanSafetyRules.CalibrationOutcome.HighStartUnverified => "high-start",
			_ => "done"
		};
	}

	private async Task CalibrationLoop(LiveFan f, CancellationTokenSource cts)
	{
		CancellationToken token = cts.Token;
		double savedDuty = f.LastWritten ?? f.Info.Duty ?? 50.0;
		bool wasEnabled;
		lock (_gate)
		{
			wasEnabled = _engineOn && AppliedProfile().Fans.TryGetValue(f.Info.Id, out FanSettings? s) && s != null && s.Enabled;
		}
		List<FanSafetyRules.CalibrationSample> samples = new List<FanSafetyRules.CalibrationSample>();
		string outcome = "failed";
		try
		{
			List<FanSafetyRules.CalibrationStep> plan = FanSafetyRules.CalibrationPlan(savedDuty, Math.Max(f.Info.ControlMin, FanSafetyRules.IsPump(f.Info.Role) ? FanSafetyRules.PumpFloorPct : 0.0), f.Info.ControlMax);
			for (int i = 0; i < plan.Count; i++)
			{
				token.ThrowIfCancellationRequested();
				FanSafetyRules.CalibrationStep step = plan[i];
				lock (_gate)
				{
					f.CalibrationStep = i + 1;
					f.CalibrationTotal = plan.Count;
					f.CalibrationDuty = step.Duty;
				}
				bool wrote = await ApplyAsync(f, step.Duty).ConfigureAwait(false);
				if (!wrote)
				{
					outcome = "write-failed";
					f.LastError = "write-failed";
					break;
				}
				await Task.Delay(step.HoldMs, token).ConfigureAwait(false);
				List<double>? reads = f.RpmSensor == null
					? new List<double> { 0.0 }
					: await SampleRpmReadsAsync(f, token).ConfigureAwait(false);
				if (reads == null)
				{
					// Fewer than two fresh reads: the sensor produced no new
					// value for this step. Skip the step rather than count a
					// stale reading as an independent sample.
					continue;
				}
				samples.Add(new FanSafetyRules.CalibrationSample(step.Duty, reads));
				// Once the ascending walk has confirmed a restart with a
				// rolling majority of running samples (two of the last three),
				// further steps add no information. A single dropout zero in
				// the window does not keep the walk going.
				if (step.Ascending && samples.Count >= 5)
				{
					double runThreshold = Math.Max(50.0, FanSafetyRules.MaxSampleRpm(samples) * 0.10);
					FanSafetyRules.RpmState last = FanSafetyRules.Classify(samples[samples.Count - 1], runThreshold);
					FanSafetyRules.RpmState prev1 = FanSafetyRules.Classify(samples[samples.Count - 2], runThreshold);
					FanSafetyRules.RpmState prev2 = FanSafetyRules.Classify(samples[samples.Count - 3], runThreshold);
					int runningInWindow = (last == FanSafetyRules.RpmState.Running ? 1 : 0)
						+ (prev1 == FanSafetyRules.RpmState.Running ? 1 : 0)
						+ (prev2 == FanSafetyRules.RpmState.Running ? 1 : 0);
					if (last == FanSafetyRules.RpmState.Running && runningInWindow >= 2)
					{
						break;
					}
				}
			}
			if (samples.Count >= 3 && outcome != "write-failed")
			{
				double threshold = Math.Max(50.0, FanSafetyRules.MaxSampleRpm(samples) * 0.10);
				FanSafetyRules.CalibrationResult result = FanSafetyRules.EvaluateCalibration(samples, threshold);
				lock (_gate)
				{
					if (result.Usable)
					{
						f.Info.Calibrated = true;
						f.Info.StartDuty = result.StartDuty;
						f.Info.StopDuty = result.MinDuty;
						f.Info.StopObserved = result.ObservedStop;
						f.LastError = "";
						if (!string.IsNullOrEmpty(f.Info.StableKey))
						{
							_calibrationSaved[f.Info.StableKey] = new CalibrationRecord
							{
								Calibrated = true,
								StartDuty = result.StartDuty,
								StopDuty = result.MinDuty,
								StopObserved = result.ObservedStop
							};
						}
					}
					else
					{
						// A failed attempt must never replace a working floor.
						// When a valid result already exists, keep it and report
						// the attempt through the calibration status only.
						if (!f.Info.Calibrated)
						{
							f.LastError = CalibrationCode(result.Outcome);
						}
					}
				}
				outcome = result.Usable ? "done" : CalibrationCode(result.Outcome);
			}
			else if (outcome != "write-failed")
			{
				// Not a single usable tach sample (the sensor never produced a
				// fresh value): inconclusive, never a stop and never a start.
				outcome = "inconclusive";
				if (!f.Info.Calibrated)
				{
					f.LastError = "inconclusive";
				}
			}
		}
		catch (OperationCanceledException)
		{
			outcome = "cancelled";
		}
		catch (Exception ex)
		{
			f.LastError = ex.GetType().Name;
			outcome = "failed";
		}
		finally
		{
			try
			{
				bool stillEnabled;
				lock (_gate)
				{
					stillEnabled = StillEnabled(f);
				}
				if (wasEnabled && stillEnabled)
				{
					if (await ApplyAsync(f, savedDuty).ConfigureAwait(false))
					{
						f.LastWritten = savedDuty;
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
			lock (_gate)
			{
				f.Calibrating = false;
				f.CalibrationStatus = outcome;
				f.CalibrationDuty = 0.0;
				f.RampTo = null;
				f.LastCurveDuty = null;
				f.LastCurveTemp = 0.0;
				f.EmaTemp = 0.0;
				f.LastTickUtc = default;
				if (_calibration.TryGetValue(f.Info.Id, out CancellationTokenSource? cur) && cur == cts)
				{
					_calibration.Remove(f.Info.Id);
				}
			}
			try { cts.Dispose(); } catch { }
			lock (_gate)
			{
				Save();
			}
		}
	}

	private void CancelAllCalibrations()
	{
		List<CancellationTokenSource> all;
		lock (_gate)
		{
			all = _calibration.Values.ToList();
			_calibration.Clear();
		}
		foreach (CancellationTokenSource c in all)
		{
			try { c.Cancel(); } catch { }
		}
	}

	private bool StopEngineAndRelease()
	{
		foreach (CancellationTokenSource ci in _identify.Values)
		{
			try { ci.Cancel(); } catch { }
		}
		_identify.Clear();
		CancelAllCalibrations();
		_timer?.Dispose();
		_timer = null;
		bool flag = true;
		foreach (LiveFan f in _fans)
		{
			flag &= ReleaseFan(f);
			f.LastWritten = null;
		}
		_lastNvPinMs = 0;
		ClearPlan("idle");
		return flag;
	}

	private void ClearPlan(string state)
	{
		lock (_gate)
		{
			_planJournal.Clear();
			_planConfirmUntil = DateTime.MinValue;
			_planState = state;
		}
	}

	private bool ReleaseFan(LiveFan f)
	{
		f.StartAssistActive = false;
		try
		{
			if (f.ResetOp != null)
			{
				bool flag = f.ResetOp().GetAwaiter().GetResult();
				if (!flag)
				{
					LogService.Warn("fanhub: fan reset reported failure for " + f.Info.Id);
				}
				return flag;
			}
			if (f.Control != null)
			{
				f.Control.SetDefault();
			}
			return true;
		}
		catch (Exception ex)
		{
			LogService.Warn("fanhub: fan release failed for " + f.Info.Id + ": " + ex.GetType().Name + " " + ex.Message);
			return false;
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

	private FanSettings AppliedSettingsFor(string id)
	{
		Profile p = AppliedProfile();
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
			p = _profiles.FirstOrDefault(x => x.Name.Equals("Balanced", StringComparison.OrdinalIgnoreCase)) ?? _profiles.FirstOrDefault();
			if (p == null)
			{
				p = new Profile { Name = "Balanced", Builtin = true };
				_profiles.Add(p);
			}
		}
		_working = CloneProfile(p);
		return _working;
	}

	// The engine only ever drives this snapshot. Staged edits in _working stay
	// inert until the user presses Apply, which is what makes Preview/Revert
	// meaningful and keeps a half-edited curve off the hardware.
	private Profile AppliedProfile()
	{
		if (_applied.Fans.Count > 0)
		{
			return _applied;
		}
		Profile? p = _profiles.FirstOrDefault(x => x.Name.Equals(_active, StringComparison.OrdinalIgnoreCase))
			?? _profiles.FirstOrDefault(x => x.Name.Equals("Balanced", StringComparison.OrdinalIgnoreCase))
			?? _profiles.FirstOrDefault();
		if (p == null)
		{
			p = new Profile { Name = "Balanced", Builtin = true };
			_profiles.Add(p);
		}
		_applied = CloneProfile(p);
		return _applied;
	}

private static Profile CloneProfile(Profile p) => FanProfileStore.CloneProfile(p);

private void MarkDirty()
{
		ActiveProfile();
		RefreshDirty();
		_pendingSwitch = "";
}

private void ReloadWorking()
{
		_working = CloneProfile(AppliedProfile());
		_dirty = false;
		_pendingSwitch = "";
}

// Commits the staged edits to the live snapshot (always) and to the named
// profile (only for a profile-wide Apply, which is the explicit Save/Apply).
// A per-fan Apply Fan is a hardware action and never rewrites the saved
// profile. Fans that were switched off are released immediately instead of
// being left spinning under the previous setting.
private void ApplyStaged(IReadOnlyCollection<string>? only = null)
{
	Profile staged = ActiveProfile();
	HashSet<string>? filter = only == null ? null : new HashSet<string>(only, StringComparer.Ordinal);
	Dictionary<string, bool> wasEnabled = _applied.Fans.ToDictionary(kv => kv.Key, kv => kv.Value.Enabled, StringComparer.Ordinal);
	_planJournal.Clear();
	foreach (LiveFan jf in _fans)
	{
		if (filter != null && !filter.Contains(jf.Info.Id))
		{
			continue;
		}
		if (jf.Info.CanControl && !jf.Calibrating && !IsOwned(jf) && _applied.Fans.TryGetValue(jf.Info.Id, out FanSettings? prevSetting))
		{
			_planJournal[jf.Info.Id] = (Clone(prevSetting), jf.LastWritten);
		}
	}
	Profile? named = _profiles.FirstOrDefault(x => x.Name.Equals(_active, StringComparison.OrdinalIgnoreCase));
	// The applied snapshot always follows the staged settings. The saved
	// profile is only written by a profile-wide Apply (filter == null);
	// "Apply Fan" targets one fan's hardware and must leave the profile the
	// user saved untouched.
	FanProfileStore.CommitApply(staged, _applied, named, filter);
	RefreshDirty();
	foreach (LiveFan f in _fans)
	{
		if (filter != null && !filter.Contains(f.Info.Id))
		{
			continue;
		}
		f.RampTo = null;
		if (f.Calibrating)
		{
			continue;
		}
		f.LastCurveDuty = null;
		bool nowEnabled = _applied.Fans.TryGetValue(f.Info.Id, out FanSettings? now) && now != null && now.Enabled;
		if (wasEnabled.TryGetValue(f.Info.Id, out bool before) && before && !nowEnabled)
		{
			ReleaseFan(f);
			f.LastWritten = null;
		}
	}
	// Ownership is authoritative: a GPU fan owned by tuning or the smart
	// curve must not be re-enabled by an Apply.
	SyncGpuOwnership();
	if (_engineOn && _planJournal.Count > 0)
	{
		_planState = "confirming";
		_planConfirmUntil = DateTime.UtcNow.AddSeconds(6);
		_planFailed = 0;
		foreach (LiveFan f in _fans)
		{
			if (filter == null || filter.Contains(f.Info.Id))
			{
				f.Confirmed = f.DutySensor == null || IsOwned(f);
			}
		}
	}
	else
	{
		_planState = "confirmed";
		_planJournal.Clear();
	}
}

// Copies only the fields a command owns into the saved profile. A command
// that changes one property (an enable toggle, a calibration result) must not
// rewrite the profile's preset, curve or sensor assignment: those change only
// through an explicit profile Save/Apply.
private static void MirrorOwned(Profile? named, string id, FanSettings source, Action<FanSettings, FanSettings> own)
{
	if (named == null)
	{
		return;
	}
	if (named.Fans.TryGetValue(id, out FanSettings? entry))
	{
		own(entry, source);
	}
	else
	{
		named.Fans[id] = Clone(source);
	}
}

private void RefreshDirty()
{
	_dirty = !ProfilesEqual(_working, _applied);
	if (!_dirty)
	{
		_pendingSwitch = "";
	}
}

private static bool ProfilesEqual(Profile a, Profile b) => FanProfileStore.ProfilesEqual(a, b);

private static bool EditKey(string key)
{
		// Every key that mutates the staged per-fan settings must be listed
		// here, otherwise the edit never raises _dirty and a profile switch,
		// Revert or Discard drops it without the save/discard prompt. "spin"
		// carries Response Time, Spin Up/Spin Down and Hysteresis.
		return key == "enable" || key == "mode" || key == "source" || key == "linear" || key == "fixed" || key == "curve" || key == "spin" || key == "rate" || key == "offset" || key == "resetFan" || key == "preset" || key == "copy" || key == "limits";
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
		ApplyStaged();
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
		if (_working.Name.Equals(from, StringComparison.OrdinalIgnoreCase))
		{
			_working.Name = to;
		}
		if (_applied.Name.Equals(from, StringComparison.OrdinalIgnoreCase))
		{
			_applied.Name = to;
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
			_active = "Balanced";
			Profile? next = _profiles.FirstOrDefault(x => x.Name.Equals(_active, StringComparison.OrdinalIgnoreCase));
			if (next != null)
			{
				_applied = CloneProfile(next);
			}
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
			if (root.TryGetProperty("profileVersion", out v) && v.ValueKind == JsonValueKind.Number)
			{
				_profileVersion = v.GetInt32();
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
				Profile wp = FanProfileStore.ParseWorking(_active, wv);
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
			if (root.TryGetProperty("calibration", out JsonElement calv) && calv.ValueKind == JsonValueKind.Object)
			{
				foreach (JsonProperty cal in calv.EnumerateObject())
				{
					if (cal.Value.ValueKind != JsonValueKind.Object)
					{
						continue;
					}
					CalibrationRecord rec = new CalibrationRecord();
					if (cal.Value.TryGetProperty("calibrated", out JsonElement ce))
					{
						rec.Calibrated = ce.ValueKind == JsonValueKind.True;
					}
					if (cal.Value.TryGetProperty("startDuty", out ce) && ce.ValueKind == JsonValueKind.Number)
					{
						rec.StartDuty = Math.Clamp(ce.GetDouble(), 0.0, 100.0);
					}
					if (cal.Value.TryGetProperty("stopDuty", out ce) && ce.ValueKind == JsonValueKind.Number)
					{
						rec.StopDuty = Math.Clamp(ce.GetDouble(), 0.0, 100.0);
					}
					if (cal.Value.TryGetProperty("stopObserved", out ce))
					{
						rec.StopObserved = ce.ValueKind == JsonValueKind.True;
					}
					_calibrationSaved[cal.Name] = rec;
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
				foreach (Profile p in FanProfileStore.ParseProfiles(v))
				{
					// Remember what the store actually contained: a profile absent
					// here was rebuilt from defaults by EnsureProfiles on scan.
					_storeProfileNames.Add(p.Name);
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

	private static FanSettings ParseSettings(JsonElement e) => FanProfileStore.ParseSettings(e);

	public void Save()
	{
		try
		{
			Directory.CreateDirectory(StoreDir);
			Dictionary<string, object> data = new Dictionary<string, object>
			{
				["active"] = _active,
				["profileVersion"] = _profileVersion,
				["dirty"] = _dirty,
				["working"] = FanProfileStore.WorkingJson(_working),
				["engine"] = _engineOn,
				["gpuOwnership"] = _gpuSaved.ToDictionary(kv => kv.Key, kv => (object)SettingsDict(kv.Value)),
				["overrides"] = new Dictionary<string, string>(_nameOverrides),
				["hidden"] = _hidden.ToList(),
				["calibration"] = _calibrationSaved.ToDictionary(kv => kv.Key, kv => (object)new Dictionary<string, object>
				{
					["calibrated"] = kv.Value.Calibrated,
					["startDuty"] = kv.Value.StartDuty,
					["stopDuty"] = kv.Value.StopDuty,
					["stopObserved"] = kv.Value.StopObserved
				}),
				["profiles"] = FanProfileStore.ProfilesJson(_profiles)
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

	private static Dictionary<string, object> SettingsDict(FanSettings v) => FanProfileStore.SettingsDict(v);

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
			if (f.Info.Gpu)
			{
				gpuOwner = _gpuOwn.OwnerFor(GpuFanTarget.OfFan(f.Info.GpuVendor, f.Info.GpuModel), out gpuReason);
			}
			sb.Append("{\"id\":\"").Append(E(f.Info.Id))
				.Append("\",\"name\":\"").Append(E(f.Info.Name))
				.Append("\",\"group\":\"").Append(E(f.Info.Group))
				.Append("\",\"canControl\":").Append(f.Info.CanControl ? "true" : "false")
				.Append(",\"identifying\":").Append(_identify.ContainsKey(f.Info.Id) ? "true" : "false")
				.Append(",\"aio\":\"").Append(E(f.Info.Aio)).Append("\",\"aioreason\":\"").Append(E(f.Info.AioReason)).Append("\"")
				.Append(",\"hidden\":").Append(IsHidden(f) ? "true" : "false")
				.Append(",\"locked\":").Append(gpuOwner != GpuFanOwner.Normal ? "true" : "false")
				.Append(",\"owner\":\"").Append(E(gpuOwner.ToString())).Append("\",\"lockReason\":\"").Append(E(gpuReason)).Append("\"");
			AppendSmart(sb, f);
			sb.Append(",\"rpm\":").Append(f.Info.Rpm.HasValue ? Num(f.Info.Rpm.Value) : "null")
				.Append(",\"duty\":").Append(f.LastWritten.HasValue ? Num(f.LastWritten.Value) : (f.Info.Duty.HasValue ? Num(f.Info.Duty.Value) : "null"))
				.Append(",\"reportedDuty\":").Append(f.Info.Duty.HasValue ? Num(f.Info.Duty.Value) : "null")
				.Append(",\"min\":").Append(Num(f.Info.ControlMin))
				.Append(",\"max\":").Append(Num(f.Info.ControlMax))
				.Append(",\"role\":\"").Append(E(f.Info.Role)).Append("\"")
				.Append(",\"controller\":\"").Append(E(f.Info.Controller)).Append("\"")
				.Append(",\"shared\":").Append(f.Info.SharedCount)
				.Append(",\"monitorOnly\":").Append((!f.Info.CanControl && (f.Info.Rpm.HasValue || f.Info.Duty.HasValue)) ? "true" : "false")
				.Append(",\"confirmed\":").Append(f.Confirmed ? "true" : "false")
				.Append(",\"required\":[").Append(string.Join(",", _fans.Where(o => o != f && o.Info.CanControl && f.Info.Controller.Length > 0 && string.Equals(o.Info.Controller, f.Info.Controller, StringComparison.Ordinal)).Select(o => "\"" + E(o.Info.Id) + "\""))).Append("]")
				.Append(",\"tachRpms\":[").Append(string.Join(",", f.Info.TachRpms.Select(Num))).Append("]")
				.Append(",\"canStop\":").Append(f.Info.CanStop ? "true" : "false")
				.Append(",\"calibrated\":").Append(f.Info.Calibrated ? "true" : "false")
				.Append(",\"stopObserved\":").Append(f.Info.StopObserved ? "true" : "false")
				.Append(",\"startDuty\":").Append(Num(f.Info.StartDuty))
				.Append(",\"stopDuty\":").Append(Num(f.Info.StopDuty))
				.Append(",\"calibrating\":").Append(f.Calibrating ? "true" : "false")
				.Append(",\"calStep\":").Append(f.CalibrationStep)
				.Append(",\"calTotal\":").Append(f.CalibrationTotal)
				.Append(",\"calStatus\":\"").Append(E(f.CalibrationStatus)).Append("\"")
				.Append(",\"calDuty\":").Append(Num(f.CalibrationDuty))
				.Append(",\"lastError\":\"").Append(E(f.LastError)).Append("\"")
				.Append(",\"pending\":").Append(SameSettings(fs, AppliedSettingsFor(f.Info.Id)) ? "false" : "true")
				.Append(",\"sourceValid\":").Append(SourceValid(fs.SourceId) ? "true" : "false")
				.Append(",\"floor\":").Append(Num(EffectiveFloor(f, fs)))
				.Append(",\"cap\":").Append(Num(EffectiveCap(f)))
				.Append(",\"settings\":{\"enabled\":").Append(fs.Enabled ? "true" : "false")
				.Append(",\"mode\":\"").Append(E(fs.Mode))
				.Append("\",\"preset\":\"").Append(E(fs.Preset))
				.Append("\",\"source\":\"").Append(E(fs.SourceId))
				.Append("\",\"minTemp\":").Append(Num(fs.MinTemp))
				.Append(",\"minPct\":").Append(Num(fs.MinPct))
				.Append(",\"maxTemp\":").Append(Num(fs.MaxTemp))
				.Append(",\"maxPct\":").Append(Num(fs.MaxPct))
				.Append(",\"fixedPct\":").Append(Num(fs.FixedPct))
				.Append(",\"allowStop\":").Append(fs.AllowStop ? "true" : "false")
				.Append(",\"startPct\":").Append(Num(fs.StartPct))
				.Append(",\"stopPct\":").Append(Num(fs.StopPct))
				.Append(",\"spinUp\":").Append(Num(fs.SpinUp)).Append(",\"spinDown\":").Append(Num(fs.SpinDown))
				.Append(",\"response\":").Append(Num(fs.ResponseSeconds))
				.Append(",\"hysteresis\":").Append(Num(fs.HysteresisC))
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
				.Append("\",\"group\":\"").Append(E(s.Info.Group))
				.Append("\",\"kind\":\"").Append(E(s.Info.Kind))
				.Append("\",\"valid\":").Append(FanSafetyRules.IsValidTemp(s.Info.Value) ? "true" : "false")
				.Append(",\"value\":").Append(s.Info.Value.HasValue ? Num(s.Info.Value.Value) : "null")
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
		sb.Append(",\"session\":{\"state\":\"").Append(E(_planState)).Append("\",\"failed\":").Append(_planFailed).Append("}");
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

	private static bool? ParseOptBool(string payload, string name)
	{
		try
		{
			using JsonDocument d = JsonDocument.Parse(payload);
			if (d.RootElement.TryGetProperty(name, out JsonElement v))
			{
				return v.ValueKind == JsonValueKind.True || (v.ValueKind == JsonValueKind.String && v.GetString() == "1");
			}
		}
		catch
		{
		}
		return null;
	}

	private static List<string> ParseStrArray(string payload, string name)
	{
		List<string> list = new List<string>();
		try
		{
			using JsonDocument d = JsonDocument.Parse(payload ?? "");
			if (d.RootElement.TryGetProperty(name, out JsonElement v) && v.ValueKind == JsonValueKind.Array)
			{
				foreach (JsonElement e in v.EnumerateArray())
				{
					if (e.ValueKind == JsonValueKind.String)
					{
						string? s = e.GetString();
						if (!string.IsNullOrWhiteSpace(s))
						{
							list.Add(s);
						}
					}
				}
			}
		}
		catch
		{
		}
		return list;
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

	public bool ReleaseForExit()
	{
		bool flag = true;
		try
		{
			_gpuOwn.Changed -= OnGpuOwnershipChanged;
			CancelAllCalibrations();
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
				flag = StopEngineAndRelease();
				_engineOn = false;
			}
			_computer?.Close();
		}
		catch (Exception ex)
		{
			flag = false;
			LogService.Warn("fanhub: exit release failed: " + ex.GetType().Name + " " + ex.Message);
		}
		if (flag)
		{
			LogService.Info("fanhub: exit release complete");
		}
		else
		{
			LogService.Warn("fanhub: exit release incomplete; some fan overrides may remain");
		}
		return flag;
	}

	public void Dispose()
	{
		ReleaseForExit();
	}
}
