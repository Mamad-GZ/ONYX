using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using ONYX.NetworkHelper.Lighting.Drivers;
using ONYX.NetworkHelper.Lighting.Transports;
using ONYX.Rgb;
using ONYX.Rgb.Drivers;

namespace ONYX.NetworkHelper.Lighting.Host;

internal sealed class RgbDiscovery
{
	public const int MaxRevives = 3;

	public const int MaxSmbusOpens = 4;

	private const int NvBusyPollMs = 2000;

	private const int NvQuietMarginMs = 50;

	private readonly RgbHost _h;

	private readonly RgbDiscoveryEvidence _passEvidence = new RgbDiscoveryEvidence();

	private readonly BusHealth _hidBus = new BusHealth();

	private readonly Dictionary<string, RgbHostDevice> _hidOwned = new Dictionary<string, RgbHostDevice>(StringComparer.OrdinalIgnoreCase);

	private RgbHostDevice? _lianli;

	internal volatile bool LianLiSeen;

	internal volatile bool HidAwaitingOwner;

	private int _lianLiReconcileQueued;

	private string? _lianLiLoggedReason;

	private readonly Dictionary<string, int> _revives = new Dictionary<string, int>(StringComparer.Ordinal);

	private readonly HidRecoveryBudget _hidRecovery = new HidRecoveryBudget();

	private int _hidRecoveryRequested;

	private readonly ConcurrentDictionary<string, byte> _relayout = new ConcurrentDictionary<string, byte>(StringComparer.Ordinal);

	private readonly Dictionary<string, bool> _hidRejected = new Dictionary<string, bool>(StringComparer.OrdinalIgnoreCase);

	private IHidEnumerator? _hid;

	private bool _hidFailed;

	private readonly HashSet<GpuBusKey> _nvBound = new HashSet<GpuBusKey>();

	private readonly Dictionary<GpuBusKey, (GpuBusInfo Bus, RgbHostDevice Device)> _nvOwned = new Dictionary<GpuBusKey, (GpuBusInfo, RgbHostDevice)>();

	private int _nvRecoveryRequested;

	private volatile bool _nvHasBound;

	private IGpuI2cBackend? _nv;

	private bool _nvFailed;

	private volatile int _nvBusCount;

	private readonly object _nvRetryGate = new object();

	private IRgbDebounceTimer? _nvRetryTimer;

	private bool _nvRetryArmed;

	private bool _disposed;

	private readonly List<RgbHostDevice> _ram = new List<RgbHostDevice>();

	private ISmbusBackend? _smbusBackend;

	private ISmbusMutex? _smbusMutex;

	private ISmbusTimerScope? _smbusTimer;

	private GuardedSmbus? _smbus;

	private ISmbusFamily[]? _smbusFamilies;

	private bool _smbusOpenFailed;

	private string? _smbusDead;

	private int _smbusOpens;

	private bool _ramDiagnosticAttempted;

	private readonly RgbRamEligibilityEvidence _ramEligibilityEvidence = new RgbRamEligibilityEvidence();

	private volatile bool _forgiveIoFailures;

	private int _inFlight;

	private volatile bool _scanned;

	public volatile string HidState = "ok";

	public volatile string NvState = "none";

	public volatile string? SmbusOpenState;

	public volatile bool SmbusPassComplete;

	public bool Scanning => Volatile.Read(in _inFlight) > 0;

	internal LianLiWirelessDevice? PowerIoOwner => _lianli?.Inner as LianLiWirelessDevice;

	public bool Scanned => _scanned;

	public int NvBusCount => _nvBusCount;

	internal string CurrentNvState
	{
		get
		{
			if (!(_nv is NvapiI2cBackend { LatencyTripped: not false } nvapiI2cBackend))
			{
				return NvState;
			}
			if (!_nvHasBound)
			{
				return "latency_restart";
			}
			return nvapiI2cBackend.LatencyState;
		}
	}

	public BusHealth HidBus => _hidBus;

	public GuardedSmbus? Smbus => _smbus;

	internal bool NvRetryArmed
	{
		get
		{
			lock (_nvRetryGate)
			{
				return _nvRetryArmed;
			}
		}
	}

	internal void ReconcileLianLiAccess()
	{
		if (Interlocked.Exchange(ref _lianLiReconcileQueued, 1) != 0)
		{
			return;
		}
		_h.HidLane.Post(() =>
		{
			Interlocked.Exchange(ref _lianLiReconcileQueued, 0);
			if (!_disposed)
			{
				LianLiPass();
			}
		});
	}

	private void HoldLianLi(string reason)
	{
		if (_lianli != null)
		{
			_lianli.OwnershipHold = reason;
		}
		IRgbDevice rgbDevice = _lianli?.Inner;
		LianLiWirelessDevice dev = rgbDevice as LianLiWirelessDevice;
		if (dev != null && !dev.IsClosed)
		{
			if (reason == "scene-off")
			{
				dev.TurnOffAndClose(() =>
				{
					if (_h.Engine.LianLiOffWriteAllowed && !_h.Tracker.IsYielded(dev.Id))
					{
						Func<bool>? lianLiServicePresent = _h.Deps.LianLiServicePresent;
						if (lianLiServicePresent == null)
						{
							return true;
						}
						return !lianLiServicePresent();
					}
					return false;
				});
			}
			_lianli.Close();
			RgbFieldLog.Identity("lianli-release:" + reason, "lianli ownership released tx=closed rx=closed heartbeat=stopped reason=" + reason);
		}
		if (_lianli == null)
		{
			LianLiBusyDevice inner = new LianLiBusyDevice("lianli:busy", _h.Ctx, () =>
			{
			}, reason);
			_lianli = new RgbHostDevice(inner, _h.HidLane, _h.Clock, null, null, "winusb:lianli:busy");
			_lianli.OwnershipHold = reason;
			_h.Engine.EnqueueRegister(_lianli, null, "rule=winusb waiting");
		}
		if (_lianLiLoggedReason != reason)
		{
			_lianLiLoggedReason = reason;
			RgbFieldLog.Identity("lianli-wait:" + reason, "lianli ownership waiting reason=" + reason);
		}
	}

	internal void RequestHidRecovery(HidRecoveryReason reason)
	{
		Interlocked.Or(ref _hidRecoveryRequested, (int)reason);
	}

	public void RequestRelayout(IEnumerable<string> ids)
	{
		foreach (string id in ids)
		{
			_relayout[id] = 0;
		}
	}

	internal void RequestNvRecovery()
	{
		Interlocked.Exchange(ref _nvRecoveryRequested, 1);
	}

	public void ForgiveIoFailuresOnNextOpen()
	{
		_forgiveIoFailures = true;
	}

	public RgbDiscovery(RgbHost host)
	{
		_h = host;
	}

	internal void PollNvDiagnostics()
	{
		if (_nv is NvapiI2cBackend nvapiI2cBackend)
		{
			nvapiI2cBackend.PollDiagnostics();
		}
	}

	public void BeginPass()
	{
		Interlocked.Increment(ref _inFlight);
	}

	private void EndPass()
	{
		if (Interlocked.Decrement(ref _inFlight) <= 0)
		{
			Volatile.Write(ref _inFlight, 0);
			_scanned = true;
		}
		_h.Engine.Wake();
	}

	public void NoteHidOff()
	{
		HidState = "off";
		RgbFieldLog.Transport("hid", "off", "kill switch");
	}

	public void NoteNvOff()
	{
		NvState = "unavailable";
		RgbFieldLog.Transport("nvapi", "off", "kill switch");
	}

	public void NoteSmbusOff()
	{
		LogRamEligibility("kill_switch");
		RgbFieldLog.Transport("smbus", "off", "kill switch");
	}

	internal void LogRamEligibility(string admission)
	{
		_ramEligibilityEvidence.Capture(RgbFamilyRegistry.Smbus, _h.Facts, admission, RgbRamIdentityDiagnostic.Candidate(_h.Smbios), (string line) =>
		{
			RgbLog.Evidence("support/ram_eligibility:" + admission, "diagnostic:ram:" + line, line);
		});
	}

	public void HidPass(string[]? arrived)
	{
		RgbDiscoveryEvidence.Pass pass = _passEvidence.Begin("hid", _h.Clock, _h.Hold.DetectionAllowed, _h.KillHid, _h.Consent);
		bool complete = false;
		try
		{
			pass.Phase("lifecycle_gate");
			using IDisposable disposable = _h.TryHidDiscoveryLease();
			if (disposable == null)
			{
				_h.Engine.Defer(RgbDiscoveryKind.Hid, arrived, 1000);
				RgbLog.Once("host:hid-lifecycle-busy", "hid discovery deferred reason=physical_worker_busy no_handle_mutation=1");
				return;
			}
			pass.Phase("kill_gate");
			if (_h.KillHid)
			{
				NoteHidOff();
				return;
			}
			pass.Phase("policy_gate");
			if (!_h.Hold.DetectionAllowed)
			{
				_h.Engine.Defer(RgbDiscoveryKind.Hid, arrived);
				return;
			}
			pass.Phase("backend");
			if (_hid == null)
			{
				if (_hidFailed)
				{
					return;
				}
				try
				{
					_hid = _h.Deps.CreateHid();
				}
				catch (Exception ex)
				{
					pass.Failed(ex);
					RgbLog.Once("host:hid-enum-ctor", "hid enumerator unavailable " + ex.GetType().Name);
				}
				if (_hid == null)
				{
					_hidFailed = true;
					HidState = "error";
					RgbFieldLog.Transport("hid", "error", "no enumerator");
					return;
				}
			}
			pass.Phase("enumerate");
			IReadOnlyList<HidCandidate> readOnlyList;
			try
			{
				readOnlyList = _hid.Enumerate();
			}
			catch (Exception ex2)
			{
				pass.Failed(ex2);
				HidState = "error";
				RgbFieldLog.Transport("hid", "error", ex2.GetType().Name);
				return;
			}
			HidState = "ok";
			RgbFieldLog.Transport("hid", "ok");
			HidRecoveryReason hidRecoveryReason = (HidRecoveryReason)Interlocked.Exchange(ref _hidRecoveryRequested, 0);
			IReadOnlyList<IHidFamily> families = RgbFamilyRegistry.Hid;
			foreach (HidCandidate item in readOnlyList.Where((HidCandidate c) => HidPathParse.IsAllowedVid(c.Vid) && FamilyFor(families, c.Vid, c.Pid) == null).Take(8))
			{
				string text = $"{item.Vid:X4}:{item.Pid:X4}:mi{item.Interface}:up{item.UsagePage:X4}:{item.Usage:X4}";
				RgbFieldLog.Identity("hid-unmapped:" + text, "hid unmapped " + text + " feature=" + item.FeatureLen + " reason=no_family");
			}
			List<HidCandidate> list = new List<HidCandidate>();
			foreach (HidCandidate item2 in readOnlyList)
			{
				if (HidPathParse.IsAllowedDevice(item2.Vid, item2.Pid) && FamilyFor(families, item2.Vid, item2.Pid) != null)
				{
					list.Add(item2);
				}
			}
			HidGrouping hidGrouping = HidPathParse.Group(list);
			foreach (string ambiguou in hidGrouping.Ambiguous)
			{
				RgbFieldLog.Identity("hid-amb:" + ambiguou, "hid ambiguous " + ambiguou + ", no device");
			}
			Dictionary<string, int> dictionary = new Dictionary<string, int>(StringComparer.Ordinal);
			HidAwaitingOwner = false;
			HashSet<string> hashSet = null;
			bool flag = false;
			pass.Phase("identify_candidates");
			foreach (HidDeviceGroup group in hidGrouping.Groups)
			{
				if (!_h.Hold.DetectionAllowed)
				{
					_h.Engine.Defer(RgbDiscoveryKind.Hid, arrived);
					return;
				}
				IHidFamily hidFamily = FamilyFor(families, group.Vid, group.Pid);
				if (hidFamily == null)
				{
					continue;
				}
				_h.ObserveAsusDomain(hidFamily.Family);
				if (!_h.DirectRouteAllowed(hidFamily.Family))
				{
					continue;
				}
				bool flag2 = hidFamily.Family == RgbFamily.LianLiWired && group.Pid == 41472;
				bool flag3 = flag2;
				if (!flag3)
				{
					RgbFamily family = hidFamily.Family;
					bool flag4 = (uint)(family - 14) <= 1u;
					flag3 = flag4;
				}
				if (flag3)
				{
					if (hashSet == null && !flag)
					{
						try
						{
							RgbConflictSnapshot rgbConflictSnapshot = _h.ConflictSource?.Snapshot();
							if ((object)rgbConflictSnapshot == null || !rgbConflictSnapshot.Complete)
							{
								flag = true;
							}
							else
							{
								hashSet = new HashSet<string>(RgbConflictTable.PresentFrom(rgbConflictSnapshot.Processes, rgbConflictSnapshot.RunningServices, rgbConflictSnapshot.OpenRgbPort));
							}
						}
						catch
						{
							flag = true;
						}
					}
					RgbConflictSourceDef rgbConflictSourceDef = ((hashSet == null) ? null : RgbConflictTable.YieldSource(RgbWireNames.BrandOf(hidFamily.Family), hidFamily.Family, hashSet));
					if (flag || (object)rgbConflictSourceDef != null)
					{
						HidAwaitingOwner = true;
						string text2 = (flag ? "ownership_unknown" : rgbConflictSourceDef.Id);
						RgbLog.Once("hid:identity-owner:" + hidFamily.Family.ToString() + ":" + text2, "hid identity deferred family=" + hidFamily.Family.ToString() + " reason=" + text2 + " reports=0");
						continue;
					}
				}
				string text3 = (flag2 ? "strimer-wired" : Prefix(hidFamily.Family));
				string text4 = text3 + ":" + group.Pid.ToString("x4");
				dictionary.TryGetValue(text4, out var value);
				dictionary[text4] = value + 1;
				if (!Choose(hidFamily, group.Collections, _h.Facts, out HidCandidate chosen, out string rule))
				{
					string text5 = string.Join("; ", from c in @group.Collections.Take(8)
						select "mi=" + c.Interface + " up=" + c.UsagePage.ToString("X4") + ":" + c.Usage.ToString("X4") + " in=" + c.InputLen + " out=" + c.OutputLen + " feature=" + c.FeatureLen);
					string key = "hid-coll:" + text4 + ":" + value + ":" + rule;
					string[] array = new string[12]
					{
						"hid ",
						group.Vid.ToString("X4"),
						":",
						group.Pid.ToString("X4"),
						" no collection (",
						rule,
						") candidates=",
						group.Collections.Count.ToString(),
						" [",
						text5,
						"]",
						null
					};
					MysticLightFamily msi = hidFamily as MysticLightFamily;
					if (msi != null)
					{
						List<string> decisions = new List<string>();
						foreach (var c in @group.Collections.Take(8))
						{
							decisions.Add(msi.CollectionDiagnostic(in c, _h.Facts));
						}
						array[11] = " decisions=[" + string.Join("; ", decisions) + "]";
					}
					else
					{
						array[11] = "";
					}
					RgbFieldLog.Identity(key, string.Concat(array));
					continue;
				}
				bool flag5 = arrived?.Contains(chosen.Path, StringComparer.OrdinalIgnoreCase) ?? false;
				RgbHostDevice rgbHostDevice = null;
				bool flag6 = false;
				int attempt = 0;
				if (_hidOwned.TryGetValue(chosen.Path, out RgbHostDevice value2))
				{
					bool flag7 = (value2.Inner.Port.Health == DeviceHealthState.Lost) & flag5;
					flag3 = _relayout.TryRemove(value2.Id, out var _);
					if (flag3)
					{
						DeviceHealthState health = value2.Inner.Port.Health;
						bool flag4 = (uint)(health - 1) <= 1u;
						flag3 = flag4;
					}
					bool flag8 = flag3;
					if (!flag7 && !flag8 && hidRecoveryReason != HidRecoveryReason.None)
					{
						HidPort hidPort = value2.HidPort;
						if (hidPort != null && HidRecoveryBudget.Recoverable(hidFamily.Family, hidPort.Promoted, hidPort.Health, hidPort.TerminalFailure))
						{
							RgbConflictSnapshot rgbConflictSnapshot2 = null;
							try
							{
								rgbConflictSnapshot2 = _h.ConflictSource?.Snapshot();
							}
							catch
							{
							}
							HashSet<string> hashSet2 = (((object)rgbConflictSnapshot2 != null && rgbConflictSnapshot2.Complete) ? new HashSet<string>(RgbConflictTable.PresentFrom(rgbConflictSnapshot2.Processes, rgbConflictSnapshot2.RunningServices, rgbConflictSnapshot2.OpenRgbPort)) : null);
							RgbConflictSourceDef rgbConflictSourceDef2 = ((hashSet2 == null) ? null : RgbConflictTable.YieldSource(RgbWireNames.BrandOf(hidFamily.Family), hidFamily.Family, hashSet2));
							string text6;
							if ((object)rgbConflictSnapshot2 == null || !rgbConflictSnapshot2.Complete)
							{
								text6 = "ownership_unknown";
							}
							else
							{
								text6 = (((object)rgbConflictSourceDef2 != null || value2.Yielded || value2.OwnershipHold != null) ? "owner_present" : null);
							}
							if (text6 == null && !_h.Hold.DetectionAllowed)
							{
								text6 = "policy_held";
							}
							if (text6 == null && _hidBus.Closed)
							{
								text6 = "bus_closed";
							}
							_revives.TryGetValue(value2.Id, out var value4);
							if (text6 == null && value4 >= 3)
							{
								text6 = "revive_limit";
							}
							if (text6 == null && !_hidRecovery.TryBegin(hidPort.Info, in chosen, _h.Clock.NowMs, out attempt, out string refused))
							{
								text6 = refused;
							}
							if (text6 != null)
							{
								RgbLog.Once("hid:recovery-refused:" + value2.Id + ":" + text6, "hid recovery refused id=" + value2.Id + " reason=" + text6 + " reports=0");
							}
							else
							{
								flag6 = true;
								_revives[value2.Id] = value4 + 1;
								RgbLog.Info("hid recovery begin id=" + value2.Id + " reason=" + hidRecoveryReason.ToString() + " health=" + hidPort.Health.ToString() + " fault=" + (hidPort.TerminalFailure?.ToString() ?? "none") + " attempt=" + attempt + "/" + 2 + " identity=required");
							}
						}
					}
					if (!flag7 && !flag8 && !flag6)
					{
						continue;
					}
					if (!flag8 && !flag6)
					{
						_revives.TryGetValue(value2.Id, out var value5);
						if (value5 >= 3)
						{
							RgbLog.Once("host:revive-limit:" + value2.Id, "lost device " + value2.Id + " not re-identified (limit " + 3 + ")");
							continue;
						}
						_revives[value2.Id] = value5 + 1;
					}
					rgbHostDevice = value2;
				}
				string text7 = text3 + "|" + chosen.Path;
				bool flag9 = false;
				if (rgbHostDevice == null && _hidRejected.TryGetValue(text7, out var value6))
				{
					if (!flag5 | value6)
					{
						RgbLog.Once("host:hid-rejected:" + text7, "hid " + text4 + ":" + value + " rejected earlier this session, not probed again");
						continue;
					}
					_hidRejected[text7] = true;
					flag9 = true;
				}
				string text8 = rgbHostDevice?.HidPort?.DeviceId ?? (text4 + ":" + value);
				if (flag6)
				{
					rgbHostDevice.Close();
				}
				IHidBackend backend;
				try
				{
					backend = _hid.Open(in chosen);
				}
				catch (Exception ex3)
				{
					pass.Failed(ex3);
					RgbFieldLog.Identity("hid-open:" + text8 + ":" + ex3.GetType().Name, "hid " + text8 + " open failed " + ex3.GetType().Name);
					if (flag6)
					{
						RgbLog.Info("hid recovery failed id=" + text8 + " stage=open attempt=" + attempt);
					}
					continue;
				}
				HidReportPolicy identityPolicy = ((hidFamily is MysticLightFamily mysticLightFamily) ? mysticLightFamily.IdentityPolicy(in chosen, _h.Facts) : hidFamily.IdentityPolicy(in chosen));
				HidPort hidPort2 = new HidPort(backend, identityPolicy, _h.Hold, _h.Clock, text8, _hidBus);
				IRgbDevice rgbDevice = null;
				try
				{
					rgbDevice = hidFamily.Identify(hidPort2, in chosen, _h.Facts, _h.Ctx);
				}
				catch (Exception ex4)
				{
					pass.Failed(ex4);
					RgbLog.Once("host:identify:" + text8 + ":" + ex4.GetType().Name, "hid " + text8 + " identify threw " + ex4.GetType().Name);
					rgbDevice = null;
				}
				if (rgbDevice == null)
				{
					hidPort2.Close();
					if (flag6)
					{
						RgbLog.Info("hid recovery failed id=" + text8 + " stage=identity attempt=" + attempt + " old_latch=preserved");
					}
					if (hidFamily is CorsairCommanderCoreFamily { LastIdentifyRetryable: not false })
					{
						HidAwaitingOwner = true;
						continue;
					}
					if (!_h.Hold.DetectionAllowed)
					{
						if (flag9)
						{
							_hidRejected[text7] = false;
						}
						_h.Engine.Defer(RgbDiscoveryKind.Hid, arrived);
						return;
					}
					if (rgbHostDevice == null && !_hidRejected.ContainsKey(text7))
					{
						_hidRejected[text7] = false;
					}
					continue;
				}
				_hidRejected.Remove(text7);
				bool flag10 = HidPathParse.HasLampArraySibling(readOnlyList, in chosen);
				RgbHostDevice rgbHostDevice2 = new RgbHostDevice(rgbDevice, _h.GetHidLane(chosen), _h.Clock, null, hidPort2, chosen.Path);
				if (rgbHostDevice != null)
				{
					rgbHostDevice.Removed = true;
					rgbHostDevice.Close();
				}
				_hidOwned[chosen.Path] = rgbHostDevice2;
				if (flag6)
				{
					RgbLog.Info("hid recovery identified id=" + text8 + " attempt=" + attempt + " config=validated color=unverified");
				}
				_h.Engine.EnqueueRegister(rgbHostDevice2, rgbHostDevice?.Id, "rule=" + rule + (flag10 ? " lamparray=1" : " lamparray=0") + ((rgbHostDevice == null) ? "" : " revived"));
				if (rgbHostDevice != null)
				{
					string text9 = string.Join("/", from z in rgbDevice.Zones
						where z.MaxLeds > 0
						select z.LedCount);
					RgbLog.Once("host:reid:" + text8 + ":" + text9, "hid " + text8 + " re-identified, argb leds " + text9);
				}
			}
			LianLiPass();
			complete = true;
		}
		catch (Exception error)
		{
			pass.Failed(error);
			throw;
		}
		finally
		{
			pass.End(HidState, _hidOwned.Count, _h.Hold.DetectionAllowed, complete);
			EndPass();
		}
	}

	private void LianLiPass()
	{
		RgbHostDevice lianli = _lianli;
		bool flag = lianli != null && lianli.Inner is LianLiWirelessDevice;
		if (_h.Deps.LianLi == null)
		{
			return;
		}
		ILianLiDongleSource lianLiDongleSource;
		try
		{
			lianLiDongleSource = _h.Deps.LianLi();
		}
		catch (Exception ex)
		{
			RgbLog.Once("host:lianli-src:" + ex.GetType().Name, "lianli source unavailable " + ex.GetType().Name);
			return;
		}
		if (lianLiDongleSource == null)
		{
			return;
		}
		if (!LianLiSeen)
		{
			if (!lianLiDongleSource.IsPresent())
			{
				return;
			}
			LianLiSeen = true;
			RgbFieldLog.Identity("lianli-ownership-guard", "lianli ownership guard=v2 dongle=present watch_ms=1000");
			_h.Engine.Wake();
		}
		if (!_h.Engine.LianLiAccessAllowed)
		{
			HoldLianLi(_h.Engine.LianLiBlockReason ?? "inactive");
			return;
		}
		try
		{
			Func<bool>? lianLiServicePresent = _h.Deps.LianLiServicePresent;
			if (lianLiServicePresent != null && lianLiServicePresent())
			{
				HoldLianLi("C11");
				_h.Engine.ReportLianLiAcquireBlocked("C11");
				return;
			}
		}
		catch (Exception ex2)
		{
			HoldLianLi("service-unknown");
			_h.Engine.ReportLianLiAcquireBlocked("service-unknown");
			RgbLog.Once("lianli:service-check:" + ex2.GetType().Name, "lianli ownership check failed " + ex2.GetType().Name);
			return;
		}
		bool flag2 = flag && _lianli.Inner is LianLiWirelessDevice lianLiWirelessDevice && !lianLiWirelessDevice.IsClosed;
		if (flag2)
		{
			DeviceHealthState health = _lianli.Inner.Port.Health;
			bool flag3 = (uint)(health - 1) <= 1u;
			flag2 = flag3;
		}
		if (flag2)
		{
			return;
		}
		if (flag && !_lianli.Removed)
		{
			_lianli.Removed = true;
			_lianli.Close();
		}
		IUsbPipe tx = null;
		IUsbPipe rx = null;
		LianLiLink lianLiLink = null;
		try
		{
			if (!lianLiDongleSource.TryOpen(out tx, out rx, out string why))
			{
				if (why == "none")
				{
					return;
				}
				RgbFieldLog.Identity("lianli-open:" + why, "lianli dongle not opened (" + why + "), L-Connect may hold it");
				if (why.EndsWith(" 5", StringComparison.Ordinal))
				{
					lianli = _lianli;
					if (lianli == null || !(lianli.Inner is LianLiBusyDevice) || lianli.Removed)
					{
						LianLiBusyDevice inner = new LianLiBusyDevice("lianli:busy", _h.Ctx, () =>
						{
						}, why);
						RgbHostDevice lianli2 = _lianli;
						_lianli = new RgbHostDevice(inner, _h.HidLane, _h.Clock, null, null, "winusb:lianli:busy");
						_h.Engine.EnqueueRegister(_lianli, lianli2?.Id, "rule=winusb busy");
					}
				}
				return;
			}
			lianLiLink = new LianLiLink(tx, rx, _h.Clock);
			if (!lianLiLink.Connect(200))
			{
				RgbFieldLog.Identity("lianli-connect", "lianli dongle gave no connect reply");
				lianLiLink.Dispose();
				return;
			}
			byte[] master = lianLiLink.Guard.Master;
			List<LianLiGroup> list = (from g in lianLiLink.Discover()
				where g.Master.AsSpan().SequenceEqual(master) && LianLiProtocol.GroupLeds(g) > 0
				select g).ToList();
			if (list.Count == 0)
			{
				RgbFieldLog.Identity("lianli-groups", "lianli dongle ch=" + lianLiLink.Channel + " has no paired fan groups");
				lianLiLink.Dispose();
				return;
			}
			if (_h.Engine.LianLiAccessAllowed)
			{
				Func<bool>? lianLiServicePresent2 = _h.Deps.LianLiServicePresent;
				if (lianLiServicePresent2 == null || !lianLiServicePresent2())
				{
					string id = "lianli:" + Convert.ToHexString(master, 3, 3).ToLowerInvariant();
					Func<Action, IDisposable> every = _h.Deps.Every ?? ((Func<Action, IDisposable>)((Action a) => new Timer((object? _) =>
					{
						a();
					}, null, 1000, 1000)));
					LianLiWirelessDevice inner2 = new LianLiWirelessDevice(lianLiLink, list, _h.Ctx, id, every, null, () => _h.Engine.LianLiAccessAllowed && !_h.Tracker.IsYielded(id));
					lianLiLink = null;
					RgbHostDevice lianli3 = _lianli;
					_lianli = new RgbHostDevice(inner2, _h.HidLane, _h.Clock, null, null, "winusb:" + id);
					_h.Engine.EnqueueRegister(_lianli, lianli3?.Id, "rule=winusb groups=" + list.Count);
					_lianLiLoggedReason = null;
					RgbFieldLog.Identity("lianli-acquire", "lianli ownership acquired tx=open rx=open");
					return;
				}
			}
			lianLiLink.Dispose();
			lianLiLink = null;
			HoldLianLi(_h.Engine.LianLiBlockReason ?? "C11");
			_h.Engine.ReportLianLiAcquireBlocked(_h.Engine.LianLiBlockReason ?? "C11");
		}
		catch (Exception ex3)
		{
			RgbLog.Once("host:lianli:" + ex3.GetType().Name, "lianli pass threw " + ex3.GetType().Name + " " + ex3.Message);
			if (lianLiLink != null)
			{
				lianLiLink.Dispose();
				return;
			}
			tx?.Dispose();
			rx?.Dispose();
		}
	}

	private static IHidFamily? FamilyFor(IReadOnlyList<IHidFamily> families, ushort vid, ushort pid)
	{
		foreach (IHidFamily family in families)
		{
			if (family.MatchesIds(vid, pid))
			{
				return family;
			}
		}
		return null;
	}

	private static bool Choose(IHidFamily fam, IReadOnlyList<HidCandidate> cols, RgbPlatformFacts facts, out HidCandidate chosen, out string rule)
	{
		if (fam is AsusAuraUsbFamily)
		{
			return AsusAuraUsbFamily.SelectCollection(cols, out chosen, out rule);
		}
		chosen = default;
		int num = 0;
		foreach (HidCandidate col in cols)
		{
			HidCandidate c = col;
			if ((fam is MysticLightFamily mysticLightFamily) ? mysticLightFamily.AcceptsCollection(in c, facts, out string _) : fam.AcceptsCollection(in c))
			{
				num++;
				chosen = c;
			}
		}
		rule = num switch
		{
			0 => "none", 
			1 => "single", 
			_ => "ambiguous", 
		};
		if (num != 1)
		{
			chosen = default;
			return false;
		}
		return true;
	}

	private static string Prefix(RgbFamily f)
	{
		return f switch
		{
			RgbFamily.AuraUsb => "aura", 
			RgbFamily.Fusion2Usb => "fusion2", 
			RgbFamily.MysticLight => "mystic", 
			RgbFamily.MsiEz120 => "ez120", 
			RgbFamily.LianLiWired => "lianli-wired", 
			_ => f.ToString().ToLowerInvariant(), 
		};
	}

	public void NvPass()
	{
		RgbDiscoveryEvidence.Pass pass = _passEvidence.Begin("nvapi", _h.Clock, _h.Hold.DetectionAllowed, _h.KillNv, _h.Consent);
		bool complete = false;
		Dictionary<GpuBusKey, (GpuBusInfo, RgbHostDevice)> dictionary = null;
		int num = 0;
		try
		{
			pass.Phase("kill_gate");
			if (_h.KillNv)
			{
				NoteNvOff();
				return;
			}
			pass.Phase("policy_gate");
			if (!_h.Hold.DetectionAllowed)
			{
				_h.Engine.Defer(RgbDiscoveryKind.Nv, null);
				return;
			}
			if (_nvBound.Count > 0)
			{
				if (Volatile.Read(in _nvRecoveryRequested) == 0 || NvMustWait())
				{
					return;
				}
				Interlocked.Exchange(ref _nvRecoveryRequested, 0);
				if (!(_nv is NvapiI2cBackend { LatencyTripped: not false } nvapiI2cBackend))
				{
					return;
				}
				Dictionary<GpuBusKey, (GpuBusInfo, RgbHostDevice)> dictionary2 = _nvOwned.Where((KeyValuePair<GpuBusKey, (GpuBusInfo Bus, RgbHostDevice Device)> kv) =>
				{
					GpuI2cTarget gpuI2cTarget2 = default;
					int num2;
					if (!kv.Value.Device.Removed && !kv.Value.Device.Yielded)
					{
						gpuI2cTarget2 = kv.Value.Device.Inner.Port as GpuI2cTarget;
						if (gpuI2cTarget2 != null)
						{
							num2 = ((gpuI2cTarget2.Endpoint.LastBackendStatus == -910010) ? 1 : 0);
							goto IL_005e;
						}
					}
					num2 = 0;
					goto IL_005e;
					IL_005e:
					bool flag3 = (byte)num2 != 0;
					if (flag3)
					{
						DeviceHealthState health2 = gpuI2cTarget2.Health;
						bool flag4 = (((uint)(health2 - 1) <= 1u || health2 == DeviceHealthState.Disabled) ? true : false);
						flag3 = flag4;
					}
					return flag3;
				}).ToDictionary((KeyValuePair<GpuBusKey, (GpuBusInfo Bus, RgbHostDevice Device)> kv) => kv.Key, (KeyValuePair<GpuBusKey, (GpuBusInfo Bus, RgbHostDevice Device)> kv) => kv.Value);
				if (dictionary2.Count == 0 || !nvapiI2cBackend.TryRecoverLatency())
				{
					return;
				}
				dictionary = dictionary2;
			}
			else
			{
				Interlocked.Exchange(ref _nvRecoveryRequested, 0);
			}
			if (NvMustWait())
			{
				return;
			}
			pass.Phase("backend");
			if (_nv == null)
			{
				if (_nvFailed)
				{
					return;
				}
				try
				{
					_nv = _h.Deps.CreateNv();
				}
				catch (Exception ex)
				{
					pass.Failed(ex);
					RgbLog.Once("host:nv-ctor", "nvapi backend unavailable " + ex.GetType().Name);
				}
				if (_nv == null)
				{
					_nvFailed = true;
					NvState = "unavailable";
					RgbFieldLog.Transport("nvapi", "unavailable", "no backend");
					return;
				}
			}
			pass.Phase("enumerate");
			IReadOnlyList<GpuBusInfo> readOnlyList3;
			try
			{
				IReadOnlyList<GpuBusInfo> readOnlyList2;
				if (dictionary != null)
				{
					IReadOnlyList<GpuBusInfo> readOnlyList = dictionary.Values.Select(((GpuBusInfo Bus, RgbHostDevice Device) x) => x.Bus).ToArray();
					readOnlyList2 = readOnlyList;
				}
				else
				{
					readOnlyList2 = _nv.Enumerate();
				}
				readOnlyList3 = readOnlyList2;
			}
			catch (Exception ex2)
			{
				pass.Failed(ex2);
				NvState = "unavailable";
				RgbFieldLog.Transport("nvapi", "unavailable", ex2.GetType().Name);
				return;
			}
			if (dictionary == null)
			{
				_nvBusCount = readOnlyList3.Count;
			}
			NvState = StateOf(_nv, readOnlyList3.Count);
			pass.Phase("identify_candidates");
			foreach (GpuBusInfo item in readOnlyList3)
			{
				if (item.Key.Type != GpuBusType.Nv || (dictionary == null && _nvBound.Contains(item.Key)))
				{
					continue;
				}
				IReadOnlyList<GpuAllowRow> readOnlyList4 = GpuAllowlist.For(item.Quad, GpuBusType.Nv);
				if (readOnlyList4.Count == 0)
				{
					RgbFieldLog.Identity("nv-none:" + item.Quad.ToString() + ":" + item.Key.Index, "nv " + item.Quad.ToString() + " #" + item.Key.Index + " not in the rgb allowlist");
					continue;
				}
				GuardedGpuI2c guardedGpuI2c = new GuardedGpuI2c(_nv, item, _h.Hold, _h.Clock);
				foreach (GpuAllowRow item2 in readOnlyList4)
				{
					if (dictionary != null && dictionary[item.Key].Item2.Inner.Port is GpuI2cTarget gpuI2cTarget && item2 != gpuI2cTarget.Row)
					{
						continue;
					}
					if (!_h.Hold.DetectionAllowed)
					{
						_h.Engine.Defer(RgbDiscoveryKind.Nv, null);
						return;
					}
					if (NvMustWait())
					{
						return;
					}
					IGpuFamily gpuFamily = GpuFamilyFor(item2);
					if (gpuFamily == null)
					{
						continue;
					}
					_h.ObserveAsusDomain(gpuFamily.Family);
					if (!_h.DirectRouteAllowed(gpuFamily.Family))
					{
						continue;
					}
					string text = item.Quad.ToString() + " #" + item.Key.Index + " @0x" + item2.Addr7.ToString("X2") + " " + gpuFamily.Family;
					GpuIdentityChannel gpuIdentityChannel;
					try
					{
						gpuIdentityChannel = guardedGpuI2c.ForCandidate(item2);
					}
					catch (Exception ex3)
					{
						pass.Failed(ex3);
						RgbLog.Once("host:nv-cand:" + text, "nv candidate " + text + " refused " + ex3.GetType().Name);
						continue;
					}
					object facts = null;
					bool flag;
					try
					{
						flag = gpuFamily.Identify(gpuIdentityChannel, item2, _h.Ctx, out facts);
					}
					catch (Exception ex4)
					{
						pass.Failed(ex4);
						RgbLog.Once("host:nv-identify:" + text, "nv identify " + text + " threw " + ex4.GetType().Name);
						flag = false;
					}
					RgbFieldLog.Identity("nv:" + text, "nv identity " + text + " " + (flag ? "ok" : "rejected"));
					if (!flag)
					{
						continue;
					}
					if (!TryBindFacts(facts, out RgbDeviceCaps caps, out GpuRegisterPolicy policy))
					{
						gpuIdentityChannel.MarkRejected("host: unknown identity facts");
						RgbLog.Once("host:nv-facts:" + text, "nv " + text + " identity facts not understood, not bound");
						continue;
					}
					if (NvMustWait())
					{
						return;
					}
					IRgbDevice rgbDevice;
					try
					{
						GpuI2cTarget target = guardedGpuI2c.Bind(gpuIdentityChannel, NvId(item, item2), caps, policy);
						rgbDevice = gpuFamily.Bind(target, item2, facts, _h.Ctx);
					}
					catch (Exception ex5)
					{
						pass.Failed(ex5);
						RgbLog.Once("host:nv-bind:" + text, "nv bind " + text + " failed " + ex5.GetType().Name);
						continue;
					}
					DeviceHealthState health = rgbDevice.Port.Health;
					bool flag2 = (uint)(health - 3) <= 1u;
					if (flag2 && (!_h.Hold.DetectionAllowed || _h.NvDeferred(_h.Clock.NowMs, out var _)))
					{
						try
						{
							rgbDevice.Close();
						}
						catch
						{
						}
						if (!_h.Hold.DetectionAllowed)
						{
							_h.Engine.Defer(RgbDiscoveryKind.Nv, null);
						}
						else
						{
							NvMustWait();
						}
						return;
					}
					_nvBound.Add(item.Key);
					RgbHostDevice rgbHostDevice = new RgbHostDevice(rgbDevice, _h.NvLane, _h.Clock, () => _h.NvDeferred(_h.Clock.NowMs, out var _), null, null, _h.Engine.Wake);
					RgbHostDevice rgbHostDevice2 = null;
					if (dictionary != null)
					{
						health = rgbDevice.Port.Health;
						if ((uint)(health - 1) > 1u)
						{
							rgbDevice.Close();
							break;
						}
						rgbHostDevice2 = dictionary[item.Key].Item2;
						rgbHostDevice2.Removed = true;
						rgbHostDevice2.Close();
						num++;
					}
					_nvOwned[item.Key] = (item, rgbHostDevice);
					_nvHasBound = true;
					_h.Engine.EnqueueRegister(rgbHostDevice, rgbHostDevice2?.Id, (rgbHostDevice2 == null) ? null : "latency recovery");
					break;
				}
			}
			NvState = StateOf(_nv, readOnlyList3.Count);
			RgbFieldLog.Transport("nvapi", NvState, "buses=" + readOnlyList3.Count);
			complete = true;
		}
		catch (Exception error)
		{
			pass.Failed(error);
			throw;
		}
		finally
		{
			if (dictionary != null && num != dictionary.Count && _nv is NvapiI2cBackend nvapiI2cBackend2)
			{
				nvapiI2cBackend2.StopFailedRecovery();
			}
			pass.End(NvState, _nvOwned.Count, _h.Hold.DetectionAllowed, complete);
			EndPass();
		}
	}

	private bool NvMustWait()
	{
		long nowMs = _h.Clock.NowMs;
		if (!_h.NvDeferred(nowMs, out var untilMs))
		{
			return false;
		}
		RgbLog.Once("host:nv-wait", "nv detection waits (gpu_busy or quiet window after hw_gpu_*)");
		ArmNvRetry(nowMs, untilMs);
		return true;
	}

	private void ArmNvRetry(long now, long untilMs)
	{
		int delayMs = (int)((untilMs == long.MaxValue) ? 2000 : Math.Clamp(untilMs - now + 50, 1L, 5050L));
		lock (_nvRetryGate)
		{
			if (_disposed)
			{
				return;
			}
			_nvRetryArmed = true;
			if (_h.Threaded)
			{
				if (_nvRetryTimer == null)
				{
					_nvRetryTimer = new RgbOneShotTimer();
				}
				_nvRetryTimer.Arm(delayMs, PumpNvRetry);
			}
		}
	}

	private void PumpNvRetry()
	{
		lock (_nvRetryGate)
		{
			if (_disposed || !_nvRetryArmed)
			{
				return;
			}
			long nowMs = _h.Clock.NowMs;
			if (_h.NvDeferred(nowMs, out var untilMs))
			{
				_nvRetryArmed = false;
				ArmNvRetry(nowMs, untilMs);
				return;
			}
			_nvRetryArmed = false;
		}
		_h.Engine.Defer(RgbDiscoveryKind.Nv, null);
	}

	internal void PumpNvRetryForTest()
	{
		PumpNvRetry();
	}

	private static IGpuFamily? GpuFamilyFor(GpuAllowRow row)
	{
		foreach (IGpuFamily item in RgbFamilyRegistry.Gpu)
		{
			if (item.Family == row.Family && item.Handles(row))
			{
				return item;
			}
		}
		return null;
	}

	private static string StateOf(IGpuI2cBackend nv, int buses)
	{
		if (!(nv is NvapiI2cBackend nvapiI2cBackend))
		{
			if (buses <= 0)
			{
				return "none";
			}
			return "ok";
		}
		return nvapiI2cBackend.TransportState;
	}

	public static string NvId(GpuBusInfo bus, GpuAllowRow row)
	{
		return "nv:" + bus.Quad.ToString().ToLowerInvariant() + ":" + bus.Key.Index + ":" + row.Addr7.ToString("x2");
	}

	public static bool TryBindFacts(object? facts, out RgbDeviceCaps caps, out GpuRegisterPolicy? policy)
	{
		if (!(facts is AsusGpuBindFacts asusGpuBindFacts))
		{
			if (!(facts is GigabyteGpuFacts gigabyteGpuFacts))
			{
				if (!(facts is MsiGpuFacts msiGpuFacts))
				{
					if (!(facts is SapphireGpuFacts sapphireGpuFacts))
					{
						if (facts is ZotacGpuFacts zotacGpuFacts)
						{
							caps = zotacGpuFacts.Caps;
							policy = zotacGpuFacts.Policy;
							return true;
						}
						caps = null;
						policy = null;
						return false;
					}
					caps = sapphireGpuFacts.Caps;
					policy = sapphireGpuFacts.Policy;
					return true;
				}
				caps = msiGpuFacts.Caps;
				policy = msiGpuFacts.Policy;
				return true;
			}
			caps = gigabyteGpuFacts.Caps;
			policy = null;
			return true;
		}
		caps = asusGpuBindFacts.Caps;
		policy = asusGpuBindFacts.Policy;
		return true;
	}

	public void SmbusPass()
	{
		RgbDiscoveryEvidence.Pass pass = _passEvidence.Begin("smbus", _h.Clock, _h.Hold.DetectionAllowed, _h.KillSmbus, _h.Consent);
		bool complete = false;
		try
		{
			pass.Phase("route_gate");
			if (_h.UseAura)
			{
				SmbusOpenState = "aura_sdk_app";
				SmbusPassComplete = true;
				LogRamEligibility("aura_sdk_app");
				return;
			}
			pass.Phase("route_ready");
			if (!_h.RamRouteReady)
			{
				return;
			}
			pass.Phase("unsupported_geil_direct");
			if (GeilAuraDramCohort.Matches(_h.Smbios))
			{
				SmbusOpenState = "unsupported";
				SmbusPassComplete = true;
				return;
			}
			pass.Phase("kill_gate");
			if (_h.KillSmbus)
			{
				NoteSmbusOff();
				return;
			}
			pass.Phase("consent_gate");
			if (!_h.Consent)
			{
				LogRamEligibility("no_consent");
				return;
			}
			pass.Phase("suspend_gate");
			if (_h.Engine.Suspended || _h.SmbusLane.Paused)
			{
				LogRamEligibility("suspended");
				return;
			}
			pass.Phase("policy_gate");
			if (!_h.Hold.DetectionAllowed)
			{
				LogRamEligibility("detection_held");
				_h.Engine.Defer(RgbDiscoveryKind.Smbus, null);
				return;
			}
			if (_h.Engine.RamConflictPresent(out string who))
			{
				LogRamEligibility("owner_present");
				_h.Engine.ReportRamOwnerWait();
				return;
			}
			bool flag = false;
			foreach (ISmbusFamily smbu in RgbFamilyRegistry.Smbus)
			{
				if (smbu.PreGate(_h.Facts, out who))
				{
					flag = true;
				}
			}
			if (!flag)
			{
				LogRamEligibility("no_control_family");
				if (_ramDiagnosticAttempted || !RgbRamIdentityDiagnostic.Candidate(_h.Smbios))
				{
					return;
				}
				if (_h.Hold.Policy != RgbPolicy.Animate || _h.Engine.RamConflictPresent(out who))
				{
					LogRamEligibility((_h.Hold.Policy != RgbPolicy.Animate) ? "diagnostic_wait_idle_app" : "diagnostic_wait_owner");
					RgbLog.Once("ram-diagnostic:held", "ram identity diagnostic waiting=idle_app");
					return;
				}
				_ramDiagnosticAttempted = true;
				try
				{
					string text = (EnsureSmbus() ? RgbRamIdentityDiagnostic.Run(_smbus, _h.Smbios, _h.Clock, () => _h.Consent && !_h.KillSmbus && _h.Hold.Policy == RgbPolicy.Animate && !_h.Engine.RamConflictPresent(out string _), RgbRamIdentityDiagnostic.RetainEvidence) : "open_failed reads=0 writes=0");
					RgbLog.Evidence("support/address_scan:ram-diagnostic-summary", "diagnostic:ram-completed:" + text, "ram identity diagnostic " + text);
					return;
				}
				catch (Exception ex)
				{
					pass.Failed(ex);
					RgbLog.Once("diagnostic:ram-stopped:" + ex.GetType().Name, "ram identity diagnostic stopped=" + ex.GetType().Name);
					return;
				}
				finally
				{
					CloseSmbus();
				}
			}
			pass.Phase("open_bus");
			if (!EnsureSmbus())
			{
				RgbDiscovery rgbDiscovery = this;
				string admission;
				if (_smbusDead != null)
				{
					admission = "bus_closed";
				}
				else
				{
					admission = ((!_smbusOpenFailed && _smbusOpens >= 4) ? "open_limit" : "open_unavailable");
				}
				rgbDiscovery.LogRamEligibility(admission);
				return;
			}
			SmbusPassComplete = false;
			bool flag2 = false;
			pass.Phase("detect_families");
			ISmbusFamily[] smbusFamilies = _smbusFamilies;
			foreach (ISmbusFamily smbusFamily in smbusFamilies)
			{
				if (!_h.Hold.DetectionAllowed)
				{
					_h.Engine.Defer(RgbDiscoveryKind.Smbus, null);
					return;
				}
				if (!smbusFamily.PreGate(_h.Facts, out who))
				{
					continue;
				}
				IReadOnlyList<IRgbDevice> readOnlyList;
				try
				{
					LogRamEligibility("before_detect");
					readOnlyList = smbusFamily.Detect(_smbus, _h.Facts, _h.Ctx);
				}
				catch (Exception ex2)
				{
					pass.Failed(ex2);
					RgbLog.Once("host:smbus-detect:" + ex2.GetType().Name, "smbus detect threw " + ex2.GetType().Name);
					continue;
				}
				foreach (IRgbDevice item in readOnlyList)
				{
					RgbHostDevice rgbHostDevice = OwnedRam(item);
					if (rgbHostDevice != null)
					{
						RgbLog.Once("host:ram-dup:" + item.Id, "smbus " + item.Id + " already owned, duplicate from detect ignored");
						if (rgbHostDevice.Inner != item)
						{
							try
							{
								item.Close();
							}
							catch
							{
							}
						}
					}
					else
					{
						RgbHostDevice rgbHostDevice2 = new RgbHostDevice(item, _h.SmbusLane, _h.Clock)
						{
							PersistentFault = _h.TripRam
						};
						_ram.Add(rgbHostDevice2);
						_h.Engine.EnqueueRegister(rgbHostDevice2, null, null);
					}
				}
				if (smbusFamily is ISmbusPassResult smbusPassResult)
				{
					string lastAbort = smbusPassResult.LastAbort;
					if (lastAbort != null)
					{
						LogRamEligibility("detect_aborted_" + lastAbort);
						flag2 = true;
						HandleSmbusAbort(lastAbort);
					}
				}
			}
			GuardedSmbus smbus = _smbus;
			if (smbus != null && smbus.Closed)
			{
				NoteSmbusDead();
			}
			SmbusOpenState = ((_smbus == null || _smbus.Closed) ? "error" : "ok");
			int smbusPassComplete;
			if (!flag2)
			{
				smbus = _smbus;
				smbusPassComplete = ((smbus != null && !smbus.Closed) ? 1 : 0);
			}
			else
			{
				smbusPassComplete = 0;
			}
			SmbusPassComplete = (byte)smbusPassComplete != 0;
			complete = SmbusPassComplete;
		}
		catch (Exception error)
		{
			pass.Failed(error);
			throw;
		}
		finally
		{
			pass.End(SmbusOpenState, _ram.Count, _h.Hold.DetectionAllowed, complete);
			EndPass();
		}
	}

	internal void HandleSmbusAbort(string abort)
	{
		bool flag;
		switch (abort)
		{
		case "candidate_stage_pending":
			RgbFieldLog.Identity("smbus-abort:" + abort, "smbus detection staged (" + abort + "), automatic_retry=true delay_ms=1000 progress=verified");
			_h.Engine.Defer(RgbDiscoveryKind.Smbus, null, 1000);
			return;
		case "candidate_budget":
		case "crasx_budget":
		case "candidate_session_budget":
		case "candidate_pass_limit":
		case "candidate_lifetime_exhausted":
			flag = true;
			break;
		default:
			flag = false;
			break;
		}
		bool flag2 = flag;
		RgbFieldLog.Identity("smbus-abort:" + abort, "smbus detection aborted (" + abort + "), automatic_retry=false " + (flag2 ? "bounded_work=exhausted session_latches=retained" : "external_trigger_required=true session_latches=retained"));
	}

	private RgbHostDevice? OwnedRam(IRgbDevice dev)
	{
		foreach (RgbHostDevice item in _ram)
		{
			if (item.Inner == dev || string.Equals(item.Id, dev.Id, StringComparison.Ordinal))
			{
				return item;
			}
		}
		return null;
	}

	private void NoteSmbusDead()
	{
		if (_smbusDead == null)
		{
			_smbusDead = "bus closed";
			RgbFieldLog.Transport("smbus", "error", "bus closed for the session");
		}
	}

	private bool EnsureSmbus()
	{
		if (_smbus != null)
		{
			if (_smbus.Closed)
			{
				NoteSmbusDead();
				SmbusOpenState = "error";
				return false;
			}
			return true;
		}
		if (_smbusDead != null)
		{
			SmbusOpenState = "error";
			return false;
		}
		if (_smbusOpenFailed)
		{
			SmbusOpenState = "unavailable";
			return false;
		}
		if (_smbusOpens >= 4)
		{
			SmbusOpenState = "unavailable";
			RgbLog.Once("host:smbus-open-cap", "smbus not reopened, " + 4 + " opens this session already");
			return false;
		}
		_smbusOpens++;
		ISmbusBackend smbusBackend = null;
		ISmbusMutex smbusMutex = null;
		string detail;
		try
		{
			smbusBackend = _h.Deps.SmbusBackend?.Invoke(_h.DimmGen);
			if (smbusBackend == null)
			{
				detail = "no backend";
			}
			else
			{
				SmbusOpenResult smbusOpenResult = smbusBackend.Open();
				if (smbusOpenResult.Status != SmbusOpenStatus.Ok)
				{
					detail = "open " + smbusOpenResult.Status;
				}
				else
				{
					smbusMutex = _h.Deps.SmbusMutex?.Invoke();
					if (smbusMutex != null && !(smbusMutex is SmbusMutexWin32 { Available: false }))
					{
						_smbusTimer = _h.Deps.SmbusTimer?.Invoke();
						_h.SmbusLane.Timer = _smbusTimer;
						_smbusBackend = smbusBackend;
						_smbusMutex = smbusMutex;
						_smbus = new GuardedSmbus(smbusBackend, smbusMutex, _h.Hold, _h.Clock, _h.DimmGen);
						StartFamilySession();
						SmbusOpenState = "ok";
						RgbFieldLog.Transport("smbus", "ok", "controller=" + smbusBackend.ControllerId + " piix4=" + (smbusBackend.IsPiix4 ? 1 : 0));
						return true;
					}
					detail = "mutex unavailable";
				}
			}
		}
		catch (Exception ex)
		{
			detail = ex.GetType().Name;
		}
		try
		{
			smbusMutex?.Dispose();
		}
		catch
		{
		}
		try
		{
			smbusBackend?.Dispose();
		}
		catch
		{
		}
		_smbusOpenFailed = true;
		SmbusOpenState = "unavailable";
		RgbFieldLog.Transport("smbus", "unavailable", detail);
		return false;
	}

	private void StartFamilySession()
	{
		IReadOnlyList<ISmbusFamily> smbus = RgbFamilyRegistry.Smbus;
		if (_smbusFamilies == null || _smbusFamilies.Length != smbus.Count)
		{
			_smbusFamilies = smbus.Select((ISmbusFamily f) => (ISmbusFamily)Activator.CreateInstance(f.GetType())).ToArray();
			return;
		}
		bool forgiveIoFailures = _forgiveIoFailures;
		_forgiveIoFailures = false;
		for (int num = 0; num < _smbusFamilies.Length; num++)
		{
			if (_smbusFamilies[num] is ISmbusSessionLatches smbusSessionLatches)
			{
				smbusSessionLatches.BeginBusSession();
				if (forgiveIoFailures && _smbusFamilies[num] is ISmbusIoAmnesty smbusIoAmnesty)
				{
					int num2 = smbusIoAmnesty.ForgetIoFailures();
					if (num2 > 0)
					{
						RgbLog.Info("smbus: " + num2 + " ram module(s) that failed I/O are checked again (user turned ram lighting on)");
					}
				}
			}
			else
			{
				_smbusFamilies[num] = (ISmbusFamily)Activator.CreateInstance(_smbusFamilies[num].GetType());
			}
		}
	}

	public void CloseSmbus()
	{
		GuardedSmbus smbus = _smbus;
		if (smbus != null && smbus.Closed)
		{
			NoteSmbusDead();
		}
		List<string> list = new List<string>();
		foreach (RgbHostDevice item in _ram)
		{
			item.Removed = true;
			item.Close();
			list.Add(item.Id);
		}
		_ram.Clear();
		_h.SmbusLane.DetachTimer();
		try
		{
			(_smbusTimer as IDisposable)?.Dispose();
		}
		catch
		{
		}
		try
		{
			_smbusMutex?.Dispose();
		}
		catch
		{
		}
		try
		{
			_smbusBackend?.Dispose();
		}
		catch
		{
		}
		_smbusTimer = null;
		_smbusMutex = null;
		_smbusBackend = null;
		_smbus = null;
		SmbusPassComplete = false;
		ref string? smbusOpenState = ref SmbusOpenState;
		string? text;
		if (_smbusDead != null)
		{
			text = "error";
		}
		else
		{
			text = (_smbusOpenFailed ? "unavailable" : null);
		}
		smbusOpenState = text;
		foreach (string item2 in list)
		{
			_h.Engine.EnqueueRemove(item2);
		}
		if (list.Count > 0)
		{
			RgbLog.Info("smbus closed (consent off), " + list.Count + " module(s) keep their last frame");
		}
	}

	public void DisposeBackends()
	{
		lock (_nvRetryGate)
		{
			_disposed = true;
			_nvRetryArmed = false;
			try
			{
				_nvRetryTimer?.Dispose();
			}
			catch
			{
			}
			_nvRetryTimer = null;
		}
		try
		{
			_smbusTimer?.Want(on: false);
		}
		catch
		{
		}
		try
		{
			(_smbusTimer as IDisposable)?.Dispose();
		}
		catch
		{
		}
		try
		{
			_smbusMutex?.Dispose();
		}
		catch
		{
		}
		try
		{
			_smbusBackend?.Dispose();
		}
		catch
		{
		}
		try
		{
			_nv?.Dispose();
		}
		catch
		{
		}
		try
		{
			(_hid as IDisposable)?.Dispose();
		}
		catch
		{
		}
		_smbus = null;
	}

	internal void DetachUsbRecovery(RgbHostDevice target)
	{
		string hidPath = target.HidPath;
		if (hidPath != null && _hidOwned.TryGetValue(hidPath, out RgbHostDevice value) && value == target)
		{
			_hidOwned.Remove(hidPath);
		}
	}

	internal RgbHostDevice? ReidentifyUsbRecovery(RgbHostDevice previous, out string? error)
	{
		error = "device_not_returned";
		HidCandidate expected = previous.HidPort.Info;
		if (_hid == null)
		{
			return null;
		}
		for (int i = 0; i < 50; i++)
		{
			if (!_h.UsbRecoveryPermitted())
			{
				error = "admission_changed";
				return null;
			}
			HidCandidate[] array = (from b in _hid.Enumerate()
				where RgbUsbRecoveryIdentity.SamePhysical(expected, b)
				select b).Take(2).ToArray();
			if (array.Length > 1)
			{
				error = "identity_ambiguous";
				return null;
			}
			if (array.Length == 1)
			{
				if (!_h.UsbRecoveryOwnerClear(out error))
				{
					return null;
				}
				HidCandidate c = array[0];
				AsusAuraUsbFamily asusAuraUsbFamily = RgbFamilyRegistry.Hid.OfType<AsusAuraUsbFamily>().Single();
				HidPort hidPort = new HidPort(_hid.Open(in c), asusAuraUsbFamily.IdentityPolicy(in c), _h.Hold, _h.Clock, previous.Id, _hidBus);
				try
				{
					if (!(asusAuraUsbFamily.Identify(hidPort, in c, _h.Facts, _h.Ctx) is AsusAuraUsbDevice { SupportsUsbRecovery: not false } asusAuraUsbDevice))
					{
						hidPort.Close();
						error = "identity_changed";
						return null;
					}
					RgbHostDevice rgbHostDevice = new RgbHostDevice(asusAuraUsbDevice, _h.GetHidLane(c), _h.Clock, null, hidPort, c.Path);
					if (!_h.UsbRecoveryPermitted())
					{
						rgbHostDevice.Close();
						error = "admission_changed";
						return null;
					}
					_hidOwned[c.Path] = rgbHostDevice;
					error = null;
					return rgbHostDevice;
				}
				catch
				{
					hidPort.Close();
					throw;
				}
			}
			if (!_h.Threaded)
			{
				break;
			}
			Thread.Sleep(100);
		}
		return null;
	}

	internal void ExhaustRevivesForTest(string id)
	{
		_revives[id] = 3;
	}
}
