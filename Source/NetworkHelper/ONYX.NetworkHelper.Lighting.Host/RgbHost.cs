using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Hosting.WindowsServices;
using ONYX.App;
using ONYX.NetworkHelper.Lighting.Drivers;
using ONYX.NetworkHelper.Lighting.Transports;
using ONYX.Rgb;

namespace ONYX.NetworkHelper.Lighting.Host;

public sealed class RgbHost
{
	private sealed class HidDiscoveryLease : IDisposable
	{
		private RgbHost? _host;

		private readonly List<IDisposable> _held;

		public HidDiscoveryLease(RgbHost host, List<IDisposable> held)
		{
			_host = host;
			_held = held;
		}

		public void Dispose()
		{
			Interlocked.Exchange(ref _host, null)?.FinishHidDiscovery(_held);
		}
	}

	private sealed class LianLiVideoRequest
	{
		private int _cancelled;

		private readonly long _deadline = Environment.TickCount64 + 1500;

		private readonly Func<bool>? _callerCancelled;

		internal readonly TaskCompletionSource<string?> Completion = new TaskCompletionSource<string>(TaskCreationOptions.RunContinuationsAsynchronously);

		internal bool CallerCancelled => IsCancelled(_callerCancelled);

		internal bool Live
		{
			get
			{
				if (Volatile.Read(in _cancelled) == 0 && Environment.TickCount64 < _deadline)
				{
					return !CallerCancelled;
				}
				return false;
			}
		}

		internal string CancellationResult
		{
			get
			{
				if (!CallerCancelled)
				{
					return "wireless_rf_busy";
				}
				return "cancelled";
			}
		}

		internal LianLiVideoRequest(Func<bool>? cancelled)
		{
			_callerCancelled = cancelled;
		}

		internal static bool IsCancelled(Func<bool>? cancelled)
		{
			try
			{
				return cancelled?.Invoke() ?? false;
			}
			catch
			{
				return true;
			}
		}

		internal void Cancel()
		{
			Interlocked.Exchange(ref _cancelled, 1);
		}
	}

	private sealed class NoBreaker : IRgbCrashBreaker
	{
		public bool Tripped => false;

		public void MarkIoActive()
		{
		}

		public void MarkCleanStop()
		{
		}
	}

	private sealed class HelperLogSink : IRgbLogSink
	{
		public void Line(string text)
		{
			HelperLog.Info(text);
		}
	}

	private sealed class AuxiliaryLease(List<IDisposable> held) : IDisposable
	{
		public void Dispose()
		{
			for (int num = held.Count - 1; num >= 0; num--)
			{
				held[num].Dispose();
			}
			held.Clear();
		}
	}

	internal const int MaxPhysicalHidWorkers = 8;

	internal const int HidDiscoveryLeaseMs = 250;

	private readonly Dictionary<Guid, RgbHostLane> _physicalHid = new Dictionary<Guid, RgbHostLane>();

	private RgbHostLane[] _lanes = Array.Empty<RgbHostLane>();

	private bool _hidDiscoveryActive;

	private readonly object _corsairOwnershipGate = new object();

	private long _corsairObservedAt = long.MinValue;

	private bool _corsairOwnerClear;

	public const int CloseReplyWaitMs = 2000;

	public const int CloseMinMs = 10000;

	public const int ApplyLogMinMs = 5000;

	private static readonly object SharedGate = new object();

	private static volatile RgbHost? _shared;

	private static bool _sharedEverCreated;

	private static bool _sharedStarting;

	private static bool _sharedStopRequested;

	private readonly object _opGate = new object();

	private RgbScene? _scene;

	private RgbLeaseState? _lease;

	private long _revision;

	private volatile bool _configured;

	private volatile bool _consent;

	private int _auraScope;

	private bool _ramTripped;

	private bool _kingmaxControlConsent;

	private volatile bool _killAll;

	private volatile bool _killHid;

	private volatile bool _killNv;

	private volatile bool _killSmbus;

	private volatile bool _breakerTripped;

	private long _diagnosticIntent;

	private long _lastRescanMs = long.MinValue;

	private long _lastCloseMs = long.MinValue;

	private long _lastApplyLogMs = long.MinValue;

	private string? _lastApplyKey;

	private bool _started;

	private bool _stopped;

	private bool _closeRunning;

	private long _closeSeq;

	private readonly AutoResetEvent _blockKick = new AutoResetEvent(initialState: false);

	private Thread? _blockThread;

	private RgbCloseOutcome? _lastClose;

	private LianLiVideoRequest? _lianLiVideoRequest;

	private LianLiWirelessDevice? _lianLiVideoOwner;

	internal const string PregateOk = "ok";

	internal const string PregateNoRgbRam = "no_rgb_ram";

	internal const string PregateUnsupported = "unsupported";

	private bool _powerParking;

	private RgbUsbRecoveryOutcome _usbRecovery = new RgbUsbRecoveryOutcome(0L, "idle");

	private volatile bool _usbRecoveryFence;

	private volatile bool _usbRecoveryPowerTransition;

	private int _usbRecoveryPowerEpoch;

	private int _usbRecoveryAdmittedPowerEpoch;

	private string? _usbRecoveryPath;

	private bool _usbRecoveryUsed;

	internal string RamRoute => "direct";

	internal bool RamRouteReady => !Volatile.Read(in _stopped);

	internal string? RamRouteIssue => null;

	internal int AuraScope => Volatile.Read(in _auraScope);

	internal bool UseAura => false;

	internal RgbConflictBlocker? Blocker { get; }

	public static RgbHost? Shared => _shared;

	internal static bool SharedEverCreated
	{
		get
		{
			lock (SharedGate)
			{
				return _sharedEverCreated;
			}
		}
	}

	internal RgbHostDeps Deps { get; }

	internal IRgbClock Clock { get; }

	internal bool Threaded { get; }

	internal HoldGate Hold { get; }

	internal RgbDriverContext Ctx { get; }

	internal RgbQuietStamp Quiet { get; }

	internal RgbConflictTracker Tracker { get; }

	internal RgbHostLane HidLane { get; }

	internal RgbHostLane SmbusLane { get; }

	internal RgbHostLane NvLane { get; }

	internal RgbHostLane StorageLane { get; }

	internal IReadOnlyList<RgbHostLane> Lanes => Volatile.Read(in _lanes);

	internal RgbFieldLog FieldLog { get; }

	internal RgbEngine Engine { get; }

	internal RgbDiscovery Discovery { get; }

	internal IRgbCrashBreaker Breaker { get; }

	internal IRgbConflictSource? ConflictSource => Deps.Conflicts;

	internal SmbiosInfo Smbios { get; private set; }

	internal RgbPlatformFacts Facts { get; private set; }

	internal SmbusDimmGen DimmGen { get; private set; }

	internal string RamSmbiosClass { get; private set; } = "unknown";

	internal string RamPregate { get; private set; } = "no_rgb_ram";

	internal RgbScene? Scene => Volatile.Read(in _scene);

	internal bool Configured => _configured;

	internal bool Consent => _consent;

	internal bool RamTripped => Volatile.Read(in _ramTripped);

	internal long Revision => Interlocked.Read(in _revision);

	internal RgbLeaseState? Lease => Volatile.Read(in _lease);

	internal RgbCloseOutcome? LastClose => Volatile.Read(in _lastClose);

	internal bool KillHid
	{
		get
		{
			if (!_killAll)
			{
				return _killHid;
			}
			return true;
		}
	}

	internal bool KillNv
	{
		get
		{
			if (!_killAll)
			{
				return _killNv;
			}
			return true;
		}
	}

	internal bool KillSmbus
	{
		get
		{
			if (!_killAll)
			{
				return _killSmbus;
			}
			return true;
		}
	}

	internal string? OffReason
	{
		get
		{
			if (!_killAll)
			{
				if (!_breakerTripped && !Engine.IoArmingBlocked)
				{
					return null;
				}
				return "crash_breaker";
			}
			return "kill_switch";
		}
	}

	internal bool RecoveryAvailable
	{
		get
		{
			if (_breakerTripped && !Engine.IoArmingBlocked && !_killAll && !_stopped && _configured && !Engine.Suspended && !Discovery.Scanning && Engine.Devices.Count == 0 && Lanes.All((RgbHostLane l) => l.IsIdle) && ComputePolicy(Clock.NowMs) == RgbPolicy.Animate)
			{
				if (Breaker.Tripped)
				{
					return Breaker.RecoveryAvailable;
				}
				return true;
			}
			return false;
		}
	}

	internal bool UsbRecoveryFenced => _usbRecoveryFence;

	internal RgbUsbRecoveryOutcome UsbRecovery => Volatile.Read(in _usbRecovery);

	internal bool UsbRecoveryAvailable
	{
		get
		{
			if (!_usbRecoveryUsed && !_usbRecoveryFence && Deps.UsbRecoveryFactory != null && UsbRecoveryAdmission() == null)
			{
				return UsbRecoveryTarget() != null;
			}
			return false;
		}
	}

	internal RgbHostLane GetHidLane(HidCandidate candidate)
	{
		if (!Guid.TryParse(candidate.ContainerId, out var result) || result == Guid.Empty)
		{
			return HidLane;
		}
		lock (_opGate)
		{
			if (_physicalHid.TryGetValue(result, out RgbHostLane value))
			{
				return value;
			}
			if (_stopped || _physicalHid.Count >= 8)
			{
				return HidLane;
			}
			RgbHostLane rgbHostLane = new RgbHostLane("hid-physical-" + (_physicalHid.Count + 1), Clock, Hold, Threaded);
			if (HidLane.Paused)
			{
				rgbHostLane.Pause();
			}
			if (_powerParking)
			{
				rgbHostLane.ParkForPower();
			}
			if (UsbRecoveryFenced)
			{
				rgbHostLane.ParkForUsbRecovery();
			}
			_physicalHid.Add(result, rgbHostLane);
			Volatile.Write(ref _lanes, new RgbHostLane[4] { HidLane, SmbusLane, NvLane, StorageLane }.Concat(_physicalHid.Values).ToArray());
			if (_started && !_hidDiscoveryActive)
			{
				rgbHostLane.Start();
			}
			RgbLog.Once("host:hid-worker:" + rgbHostLane.Name, "hid worker " + rgbHostLane.Name + " identity=container serialized_collections=1");
			return rgbHostLane;
		}
	}

	internal IDisposable? TryHidDiscoveryLease(int timeoutMs = 250)
	{
		RgbHostLane[] array;
		lock (_opGate)
		{
			if (_stopped || _hidDiscoveryActive)
			{
				return null;
			}
			_hidDiscoveryActive = true;
			array = _physicalHid.Values.ToArray();
		}
		long num = Environment.TickCount64 + Math.Max(0, timeoutMs);
		List<IDisposable> list = new List<IDisposable>();
		RgbHostLane[] array2 = array;
		for (int i = 0; i < array2.Length; i++)
		{
			IDisposable disposable = array2[i].TryEnterExclusivePump((int)Math.Max(0L, num - Environment.TickCount64));
			if (disposable == null)
			{
				FinishHidDiscovery(list);
				return null;
			}
			list.Add(disposable);
		}
		return new HidDiscoveryLease(this, list);
	}

	private void FinishHidDiscovery(List<IDisposable> held)
	{
		for (int num = held.Count - 1; num >= 0; num--)
		{
			held[num].Dispose();
		}
		lock (_opGate)
		{
			_hidDiscoveryActive = false;
			if (!_started || _stopped)
			{
				return;
			}
			foreach (RgbHostLane value in _physicalHid.Values)
			{
				value.Start();
			}
		}
	}

	internal bool CorsairOwnershipAllowed(string id, bool fresh)
	{
		if (KillHid || UsbRecoveryFenced || Deps.NativeIoState.Unsettled)
		{
			return false;
		}
		RgbHostDevice rgbHostDevice = Engine.Devices.FirstOrDefault((RgbHostDevice d) => d.Id == id);
		if (rgbHostDevice == null || rgbHostDevice.Removed || rgbHostDevice.Yielded || rgbHostDevice.OwnershipHold != null)
		{
			return false;
		}
		lock (_corsairOwnershipGate)
		{
			if (fresh || _corsairObservedAt == long.MinValue || Clock.NowMs - _corsairObservedAt >= 1000)
			{
				_corsairOwnerClear = false;
				_corsairObservedAt = Clock.NowMs;
				try
				{
					RgbConflictSnapshot rgbConflictSnapshot = Deps.Conflicts?.Snapshot();
					if ((object)rgbConflictSnapshot != null && rgbConflictSnapshot.Complete)
					{
						HashSet<string> presentSources = new HashSet<string>(RgbConflictTable.PresentFrom(rgbConflictSnapshot.Processes, rgbConflictSnapshot.RunningServices, rgbConflictSnapshot.OpenRgbPort), StringComparer.Ordinal);
						_corsairOwnerClear = (object)RgbConflictTable.YieldSource("corsair", RgbFamily.CorsairCommanderCore, presentSources) == null;
					}
				}
				catch
				{
				}
			}
			return _corsairOwnerClear;
		}
	}

	internal void ObserveAsusDomain(RgbFamily family)
	{
		if (RgbRamRoute.IsOtherAsusFamily(family))
		{
			RgbLog.Evidence("support/lifecycle:asus_route:" + family, "host:asus-route:" + family, "asus route family=" + family.ToString() + " route=direct sdk=disabled physical_output=not_verified");
			Interlocked.Or(ref _auraScope, (family == RgbFamily.AuraUsb) ? 1 : 2);
		}
	}

	internal bool DirectRouteAllowed(RgbFamily family)
	{
		if (UseAura)
		{
			return !RgbRamRoute.IsOtherAsusFamily(family);
		}
		return true;
	}

	private RgbHost(RgbHostDeps deps, bool threaded)
	{
		Deps = deps ?? throw new ArgumentNullException("deps");
		if (deps.Store == null)
		{
			throw new ArgumentException("store required", "deps");
		}
		Clock = deps.Clock ?? SystemRgbClock.Instance;
		Threaded = threaded;
		Hold = new HoldGate();
		Quiet = (threaded ? RgbGpuQuiet.Shared : new RgbQuietStamp(Clock));
		Ctx = new RgbDriverContext
		{
			Clock = Clock,
			Host = RgbHostKind.Helper,
			Hold = Hold,
			GpuDeferred = () => NvDeferred(Clock.NowMs, out var _),
			RamDetectionAllowed = () =>
			{
				if (_consent && !KillSmbus && !UsbRecoveryFenced && !Volatile.Read(in _stopped))
				{
					RgbEngine engine = Engine;
					if (engine != null && !engine.Suspended)
					{
						RgbHostLane smbusLane = SmbusLane;
						string who;
						if (smbusLane != null && !smbusLane.Paused)
						{
							return !engine.RamConflictPresent(out who);
						}
					}
				}
				return false;
			},
			ArgbLeds = (string id, int h) =>
			{
				RgbScene? rgbScene = Volatile.Read(in _scene);
				int value;
				return (rgbScene != null && rgbScene.ArgbLeds.TryGetValue(RgbScene.ArgbKey(id, h), out value)) ? value : 0;
			},
			DevOpt = (string id, string opt) => Volatile.Read(in _scene)?.Opt(id, opt),
			CorsairOwnershipAllowed = CorsairOwnershipAllowed
		};
		Tracker = new RgbConflictTracker(Clock);
		HidLane = new RgbHostLane("hid", Clock, Hold, threaded);
		SmbusLane = new RgbHostLane("smbus", Clock, Hold, threaded);
		NvLane = new RgbHostLane("nvapi", Clock, Hold, threaded);
		StorageLane = new RgbHostLane("storage", Clock, Hold, threaded);
		_lanes = new RgbHostLane[4] { HidLane, SmbusLane, NvLane, StorageLane };
		FieldLog = new RgbFieldLog();
		Engine = new RgbEngine(this);
		Discovery = new RgbDiscovery(this);
		Breaker = deps.Breaker ?? new NoBreaker();
		Smbios = SmbiosInfo.Empty;
		Facts = new RgbPlatformFacts(Smbios);
		if (deps.Files != null && deps.ServiceStart != null && deps.Closer != null)
		{
			Blocker = new RgbConflictBlocker(deps.Files, deps.ServiceStart, BlockClose, () => Deps.Conflicts?.Snapshot(), null, (int id) => id == 1 && _consent && UseAura, (int id) => id != 1 || (_consent && UseAura && RamRouteReady));
		}
	}

	private RgbCloseResultDto? BlockClose(int id)
	{
		IRgbConflictCloser closer = Deps.Closer;
		if (closer == null)
		{
			return null;
		}
		lock (_opGate)
		{
			if (_closeRunning || _stopped)
			{
				return null;
			}
			_closeRunning = true;
		}
		try
		{
			return closer.Close(id);
		}
		finally
		{
			lock (_opGate)
			{
				_closeRunning = false;
			}
			try
			{
				Engine.EnqueueScanAt(Clock.NowMs + 3000 + 500);
			}
			catch
			{
			}
		}
	}

	private void BlockLoop()
	{
		while (true)
		{
			lock (_opGate)
			{
				if (_stopped)
				{
					break;
				}
			}
			RunBlockOnce();
			_blockKick.WaitOne(5000);
		}
	}

	internal void RunBlockOnce()
	{
		RgbConflictBlocker blocker = Blocker;
		if (blocker == null || OffReason != null)
		{
			return;
		}
		try
		{
			blocker.Work();
		}
		catch (Exception ex)
		{
			RgbLog.Once("host:block:" + ex.GetType().Name, "conflict block work failed " + ex.GetType().Name);
		}
	}

	public bool ConflictBlock(int? value, out RgbStatusDto? status, out string? error)
	{
		status = null;
		error = null;
		try
		{
			bool flag;
			if (value.HasValue)
			{
				int valueOrDefault = value.GetValueOrDefault();
				if ((uint)valueOrDefault <= 1u)
				{
					flag = true;
					goto IL_0021;
				}
			}
			flag = false;
			goto IL_0021;
			IL_0021:
			if (!flag)
			{
				error = "bad_value";
				return false;
			}
			RgbConflictBlocker blocker = Blocker;
			if (blocker == null)
			{
				error = "unavailable";
				return false;
			}
			bool flag2 = value == 1;
			if (blocker.On != flag2)
			{
				blocker.SetOn(flag2);
				RgbLog.Info("conflict block request " + (int)(flag2 ? 1 : 0));
				if (Threaded)
				{
					_blockKick.Set();
				}
				else
				{
					RunBlockOnce();
				}
			}
			status = RgbStatusBuilder.Build(this);
			return true;
		}
		catch (Exception ex)
		{
			RgbLog.Once("host:block-op:" + ex.GetType().Name, "rgb_conflict_block failed " + ex.GetType().Name);
			error = "rgb_internal";
			return false;
		}
	}

	public int RestoreConflictBlock()
	{
		try
		{
			RgbConflictBlocker blocker = Blocker;
			if (blocker == null)
			{
				return 0;
			}
			blocker.Load();
			return (blocker.Journal.Services.Count > 0 || blocker.Journal.On) ? blocker.Restore("uninstall") : 0;
		}
		catch (Exception ex)
		{
			RgbLog.Once("host:block-restore:" + ex.GetType().Name, "conflict block restore failed " + ex.GetType().Name);
			return 0;
		}
	}

	public string? EnsureLianLiLcdVideoMode(Func<bool>? cancelled = null)
	{
		if (LianLiVideoRequest.IsCancelled(cancelled))
		{
			return "cancelled";
		}
		if (!Volatile.Read(in _stopped) && OffReason == null && !KillHid && !Engine.Suspended && !UsbRecoveryFenced)
		{
			RgbScene? scene = Scene;
			if (scene == null || scene.On)
			{
				if (Threaded && !HidLane.Running)
				{
					return "wireless_rf_unavailable";
				}
				LianLiWirelessDevice lianLiWirelessDevice = Volatile.Read(in _lianLiVideoOwner);
				if (lianLiWirelessDevice != null && lianLiWirelessDevice == Discovery.PowerIoOwner && lianLiWirelessDevice.LcdVideoModeReady && Engine.LianLiAccessAllowed && !Tracker.IsYielded(lianLiWirelessDevice.Id))
				{
					return null;
				}
				LianLiVideoRequest request = new LianLiVideoRequest(cancelled);
				if (Interlocked.CompareExchange(ref _lianLiVideoRequest, request, null) != null)
				{
					return "wireless_rf_busy";
				}
				HidLane.Post(() =>
				{
					string text = "wireless_rf_busy";
					try
					{
						if (!request.Live)
						{
							text = request.CancellationResult;
						}
						else
						{
							if (!Volatile.Read(in _stopped) && OffReason == null && !KillHid && !Engine.Suspended && !UsbRecoveryFenced)
							{
								RgbScene? scene2 = Scene;
								if (scene2 == null || scene2.On)
								{
									if (!Engine.LianLiAccessAllowed)
									{
										string text2;
										switch (Engine.LianLiBlockReason)
										{
										case "scene-off":
										case "disabled":
											text2 = "wireless_rf_off";
											break;
										case null:
											text2 = "wireless_rf_unavailable";
											break;
										case "unchecked":
										case "service-unknown":
											text2 = "wireless_rf_ownership_unknown";
											break;
										default:
											text2 = "wireless_rf_foreign";
											break;
										}
										text = text2;
									}
									else
									{
										LianLiWirelessDevice powerIoOwner = Discovery.PowerIoOwner;
										if (powerIoOwner == null || powerIoOwner.IsClosed)
										{
											text = "wireless_rf_unavailable";
										}
										else if (Tracker.IsYielded(powerIoOwner.Id))
										{
											text = "wireless_rf_foreign";
										}
										else
										{
											try
											{
												Func<bool>? lianLiServicePresent = Deps.LianLiServicePresent;
												if (lianLiServicePresent != null && lianLiServicePresent())
												{
													text = "wireless_rf_foreign";
													return;
												}
											}
											catch
											{
												text = "wireless_rf_ownership_unknown";
												return;
											}
											text = powerIoOwner.EnsureLcdVideoMode(() => request.Live && Engine.LianLiAccessAllowed);
											if (text == "wireless_rf_busy" && request.CallerCancelled)
											{
												text = "cancelled";
											}
											if (text == null)
											{
												Volatile.Write(ref _lianLiVideoOwner, powerIoOwner);
											}
										}
									}
									return;
								}
							}
							text = "wireless_rf_off";
						}
					}
					catch (Exception ex)
					{
						text = "wireless_rf_io";
						RgbLog.Once("host:lianli-video:" + ex.GetType().Name, "lianli video preparation failed " + ex.GetType().Name);
					}
					finally
					{
						request.Completion.TrySetResult(text);
						Interlocked.CompareExchange(ref _lianLiVideoRequest, null, request);
					}
				});
				if (request.Completion.Task.Wait(1500))
				{
					return request.Completion.Task.Result;
				}
				request.Cancel();
				return request.CancellationResult;
			}
		}
		return "wireless_rf_off";
	}

	public static void StartShared(CancellationToken ct)
	{
		try
		{
			if (RgbHardwareGuard.SelftestRunning)
			{
				return;
			}
			if (!WindowsServiceHelpers.IsWindowsService())
			{
				HelperLog.Info("rgb: host not started (not running as a service)");
				return;
			}
			lock (SharedGate)
			{
				if (_sharedStarting || _sharedStopRequested)
				{
					return;
				}
				_sharedStarting = true;
			}
			RgbDiagnosticJournal.Start(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData), InstallationIdentity.Current.FolderName, "logs"), "helper");
			if (RgbLog.Sink == null)
			{
				RgbLog.Sink = new HelperLogSink();
			}
			Thread thread = new Thread(() =>
			{
				StartSharedCore(ct);
			});
			thread.IsBackground = true;
			thread.Priority = ThreadPriority.BelowNormal;
			thread.Name = "rgb-start";
			thread.Start();
		}
		catch (Exception ex)
		{
			HelperLog.Error("rgb: host start failed", ex);
		}
	}

	private static void StartSharedCore(CancellationToken ct)
	{
		try
		{
			if (ct.IsCancellationRequested)
			{
				return;
			}
			SystemRgbClock instance = SystemRgbClock.Instance;
			RgbFileOpsWin32 files = new RgbFileOpsWin32();
			RgbHostDeps deps = new RgbHostDeps
			{
				Clock = instance,
				HidFactory = () => new WinHidEnumerator(),
				UsbRecoveryFactory = () => new WinRgbUsbRecovery(),
				LianLi = () => new WinUsbLianLiSource(),
				LianLiServicePresent = RgbConflictSourceWin32.LianLiServicePresent,
				NvFactory = () => new NvapiI2cBackend(new NvapiNative()),
				SmbusBackend = (SmbusDimmGen gen) => new PawnIoSmbusBackend(new PawnIoDeviceWin32(), PawnIoSmbusBackend.EmbeddedModule, gen),
				SmbusMutex = () => new SmbusMutexWin32(),
				SmbusTimer = () => new SmbusTimerScopeWin32(),
				Store = new RgbStateStore(files, instance, new RgbOneShotTimer()),
				Power = new RgbPowerWatchWin32(),
				Arrival = new RgbDeviceWatchWin32(),
				Conflicts = new RgbConflictSourceWin32(),
				Closer = new RgbConflictCloseExecutor(),
				Files = files,
				ServiceStart = new RgbServiceStartControlWin32(),
				Kill = new RgbKillSwitch(files),
				Breaker = new RgbCrashBreaker(files, instance),
				Smbios = SmbiosReader.Read
			};
			RgbAudioSection audio = RgbAudioSection.Create(out string error);
			if (audio == null)
			{
				RgbLog.Once("rgb:audio-section", "rgb: audio section unavailable (" + error + "); music effect stays silent");
			}
			else
			{
				RgbAudioFeed.Source = () => audio.Read(Environment.TickCount64);
			}
			RgbHost rgbHost = new RgbHost(deps, threaded: true);
			lock (SharedGate)
			{
				if (_sharedStopRequested)
				{
					return;
				}
				_shared = rgbHost;
				_sharedEverCreated = true;
			}
			rgbHost.Start();
			RgbDiagnosticJournal.Current?.State("host_lifecycle", "running");
		}
		catch (Exception ex)
		{
			RgbDiagnosticJournal.Current?.State("host_lifecycle", "start_failed=" + ex.GetType().Name + " hr=" + ex.HResult.ToString("X8"));
			HelperLog.Error("rgb: host start failed", ex);
		}
	}

	public static void StopShared()
	{
		RgbHost shared;
		lock (SharedGate)
		{
			_sharedStopRequested = true;
			shared = _shared;
			_shared = null;
		}
		try
		{
			shared?.Stop();
		}
		catch (Exception ex)
		{
			HelperLog.Error("rgb: host stop failed", ex);
		}
	}

	internal static RgbHost CreateForTest(RgbHostDeps deps)
	{
		RgbHost rgbHost = new RgbHost(deps, threaded: false);
		rgbHost.Start();
		return rgbHost;
	}

	internal static string BoardIdentityLine(SmbiosInfo smbios)
	{
		return "platform board manufacturer=\"" + Clean(smbios.BoardManufacturer) + "\" product=\"" + Clean(smbios.BoardProduct) + "\"";
		static string Clean(string? value)
		{
			return new string((value ?? "").Where((char c) => c >= ' ' && c < '\u007f' && c != '"').Take(80).ToArray()).Trim();
		}
	}

	internal static string PlatformEvidenceLine(SmbiosInfo smbios)
	{
		return "diagnostic platform board_vendor=\"" + Clean(smbios.BoardManufacturer) + "\" board_product=\"" + Clean(smbios.BoardProduct) + "\" board_revision=\"" + Clean(smbios.BoardRevision) + "\" bios_vendor=\"" + Clean(smbios.BiosVendor) + "\" bios_version=\"" + Clean(smbios.BiosVersion) + "\" bios_date=\"" + Clean(smbios.BiosReleaseDate) + "\" source=cached_smbios additional_io=0 physical_wiring=unknown";
		static string Clean(string? value)
		{
			return new string((value ?? "").Where((char c) => c >= ' ' && c < '\u007f' && c != '"').Take(96).ToArray()).Trim();
		}
	}

	internal static string RamDimmsLine(SmbiosInfo smbios)
	{
		return "[" + string.Join(" ", from m in smbios.Memory.Take(8)
			select Clean(m.Locator) + "|" + Clean(m.Manufacturer) + "|" + Clean(m.PartNumber) + "|t" + m.MemoryType + "|f" + m.FormFactor) + "] count=" + smbios.Memory.Count + " board=" + Clean(smbios.BoardProduct);
		static string Clean(string? s)
		{
			string text = new string((s ?? "").Where((char c) => c >= ' ' && c < '\u007f' && c != '|' && c != ']').Take(40).ToArray()).Trim();
			if (text.Length != 0)
			{
				return text;
			}
			return "-";
		}
	}

	internal static string ClassifyRam(SmbiosInfo smbios)
	{
		if (GeilAuraDramCohort.Matches(smbios))
		{
			return "geil_aura_sdk_ddr5";
		}
		if (smbios.Memory.Count == 0)
		{
			return "unknown";
		}
		string text = KingstonFuryFamily.SmbiosClass(smbios) ?? CrucialDram.SmbiosClass(smbios) ?? AorusDramFamily.SmbiosClass(smbios) ?? LegacyCorsairDramFamily.SmbiosClass(smbios) ?? HyperXDramModels.SmbiosClass(smbios);
		if (text != null)
		{
			return text;
		}
		string text2 = CorsairDramFamily.SmbiosClass(smbios);
		if (text2 == "unknown")
		{
			return "corsair_mixed";
		}
		if (text2 != "none")
		{
			return text2;
		}
		string text3 = EneDramFamily.SmbiosClass(smbios) ?? PatriotDram.SmbiosClass(smbios);
		if (text3 != null)
		{
			return text3;
		}
		if (smbios.Memory.Any((SmbiosMemory m) => CorsairDramFamily.ManufacturerMatches(m.Manufacturer)))
		{
			return "corsair_other";
		}
		if (smbios.Memory.Any((SmbiosMemory m) => DramIdentity.IsGeilManufacturer(m.Manufacturer)))
		{
			if (!smbios.Memory.All((SmbiosMemory m) => DramIdentity.IsGeilManufacturer(m.Manufacturer) && m.MemoryType == 34))
			{
				return "geil_other";
			}
			return "geil_ddr5";
		}
		string text4 = RgbRamIdentityDiagnostic.Classify(smbios);
		if (text4 != null)
		{
			return text4;
		}
		if (smbios.Memory.Any((SmbiosMemory m) => DramIdentity.IsKingmaxManufacturer(m.Manufacturer)))
		{
			if (!smbios.Memory.All((SmbiosMemory m) => DramIdentity.IsKingmaxManufacturer(m.Manufacturer) && m.MemoryType == 34))
			{
				return "kingmax_other";
			}
			return "kingmax_ddr5";
		}
		if (!smbios.Memory.Any((SmbiosMemory m) => DramIdentity.IsUnknown(m.Manufacturer) || DramIdentity.IsUnknown(m.PartNumber)))
		{
			return "none";
		}
		return "unidentified";
	}

	internal long BumpRevision()
	{
		return Interlocked.Increment(ref _revision);
	}

	internal bool LeaseFresh(long nowMs)
	{
		RgbLeaseState lease = Lease;
		if ((object)lease != null)
		{
			return nowMs - lease.AtMs < 15000;
		}
		return false;
	}

	internal RgbPolicy ComputePolicy(long nowMs)
	{
		RgbLeaseState lease = Lease;
		if ((object)lease == null)
		{
			return RgbPolicy.HoldNoLease;
		}
		long num = nowMs - lease.AtMs;
		if (num < 15000)
		{
			if (!lease.Game)
			{
				return RgbPolicy.Animate;
			}
			return RgbPolicy.HoldGame;
		}
		if (!GameSticky(lease, num))
		{
			return RgbPolicy.HoldNoLease;
		}
		return RgbPolicy.HoldGame;
	}

	private static bool GameSticky(RgbLeaseState l, long age)
	{
		if (l.Game)
		{
			return age < 14400000;
		}
		return false;
	}

	internal long LeasePolicyExpiresAt()
	{
		RgbLeaseState lease = Lease;
		if ((object)lease == null)
		{
			return long.MaxValue;
		}
		return lease.AtMs + (lease.Game ? 14400000 : 15000);
	}

	internal bool NvDeferred(long nowMs, out long untilMs)
	{
		RgbLeaseState lease = Lease;
		if ((object)lease != null && lease.GpuBusy && (nowMs - lease.AtMs < 15000 || GameSticky(lease, nowMs - lease.AtMs)))
		{
			untilMs = long.MaxValue;
			return true;
		}
		long num = Quiet.RemainingMs(nowMs);
		if (num > 0)
		{
			untilMs = nowMs + num;
			return true;
		}
		untilMs = 0L;
		return false;
	}

	internal void RefreshKillSwitches()
	{
		IRgbKillSwitch k = Deps.Kill;
		if (k != null)
		{
			_killAll = Safe(() => k.AllOff);
			_killHid = Safe(() => k.NoHid);
			_killNv = Safe(() => k.NoNvapi);
			_killSmbus = Safe(() => k.NoSmbus);
		}
	}

	private static bool Safe(Func<bool> f)
	{
		try
		{
			return f();
		}
		catch
		{
			return false;
		}
	}

	private void Start()
	{
		if (_started)
		{
			return;
		}
		_started = true;
		RefreshKillSwitches();
		_breakerTripped = Safe(() => Breaker.Tripped);
		try
		{
			Smbios = Deps.Smbios?.Invoke() ?? SmbiosInfo.Empty;
		}
		catch (Exception ex)
		{
			RgbLog.Once("host:smbios", "smbios read failed " + ex.GetType().Name);
			Smbios = SmbiosInfo.Empty;
		}
		Facts = new RgbPlatformFacts(Smbios);
		DimmGen = SmbusDimm.FromSmbios(Smbios);
		RgbFieldLog.Identity("platform-board", BoardIdentityLine(Smbios));
		RgbLog.Evidence("support/platform:board_bios", "diagnostic:platform", PlatformEvidenceLine(Smbios));
		RgbLog.Evidence("support/platform:dimms", "diagnostic:platform-dimms", "diagnostic platform dimms=" + RamDimmsLine(Smbios) + " source=cached_smbios additional_io=0");
		if (DimmGen == SmbusDimmGen.Ddr5 && CorsairDramFamily.Ddr5Gate(Smbios))
		{
			DimmGen = SmbusDimmGen.Ddr5Corsair;
		}
		if (DimmGen == SmbusDimmGen.Ddr5 && KingstonFuryFamily.Ddr5Gate(Smbios))
		{
			DimmGen = SmbusDimmGen.Ddr5Fury;
		}
		if (DimmGen == SmbusDimmGen.Ddr4 && CrucialDram.IsPopulationSupported(Smbios))
		{
			DimmGen = SmbusDimmGen.Ddr4Crucial;
		}
		if (DimmGen == SmbusDimmGen.Ddr4 && AorusDramFamily.IsPopulationSupported(Smbios))
		{
			DimmGen = SmbusDimmGen.Ddr4Aorus;
		}
		RamSmbiosClass = ClassifyRam(Smbios);
		bool flag = RgbRamClass.KnownBrand(RamSmbiosClass);
		string reason;
		if (!flag)
		{
			reason = RamSmbiosClass;
			bool flag2 = ((reason == "unidentified" || reason == "unknown") ? true : false);
			flag = flag2;
		}
		RamPregate = (flag ? "unsupported" : "no_rgb_ram");
		foreach (ISmbusFamily smbu in RgbFamilyRegistry.Smbus)
		{
			if (smbu.PreGate(Facts, out reason))
			{
				RamPregate = "ok";
				break;
			}
		}
		RgbStoredState rgbStoredState;
		try
		{
			rgbStoredState = Deps.Store.Load();
		}
		catch (Exception ex2)
		{
			RgbLog.Once("host:store-load", "state load failed " + ex2.GetType().Name);
			rgbStoredState = new RgbStoredState(null, Configured: false, RamConsent: false);
		}
		RgbScene rgbScene = null;
		if (rgbStoredState.Scene != null)
		{
			if (RgbSceneValidator.TryParse(rgbStoredState.Scene, Clock.UtcNow, out RgbScene scene, out string reason2))
			{
				rgbScene = scene.WithRev(BumpRevision());
			}
			else
			{
				RgbLog.Once("host:store-scene", "stored scene ignored (" + reason2 + ")");
			}
		}
		Volatile.Write(ref _scene, rgbScene);
		_configured = rgbStoredState.Configured && rgbScene != null;
		if (rgbStoredState.RamRoute == "aura")
		{
			RgbLog.Once("ram-route-retired", "saved Aura SDK route retired; using direct RGB without SDK activation");
		}
		_kingmaxControlConsent = rgbStoredState.KingmaxControlConsent;
		_consent = rgbStoredState.RamConsent && !rgbStoredState.RamTripped;
		_ramTripped = rgbStoredState.RamTripped;
		if (DramIdentity.KingmaxArchonPopulation(Smbios) && !_kingmaxControlConsent)
		{
			_consent = false;
			if (rgbStoredState.RamConsent)
			{
				RgbLog.Once("host:kingmax-control-consent", "kingmax lighting consent required: prior diagnostic permission not promoted");
			}
		}
		try
		{
			IRgbPowerEvents power = Deps.Power;
			if (power != null)
			{
				power.Changed += OnPower;
				power.Start();
			}
		}
		catch (Exception ex3)
		{
			RgbLog.Once("host:power", "power notifications unavailable " + ex3.GetType().Name);
		}
		try
		{
			IRgbDeviceArrival arrival = Deps.Arrival;
			if (arrival != null)
			{
				arrival.Changed += OnArrival;
				arrival.Start();
			}
		}
		catch (Exception ex4)
		{
			RgbLog.Once("host:arrival", "device notifications unavailable " + ex4.GetType().Name);
		}
		foreach (RgbHostLane lane in Lanes)
		{
			lane.Start();
		}
		Engine.Start();
		RgbConflictBlocker blocker = Blocker;
		if (blocker != null)
		{
			blocker.Load();
			if (blocker.On)
			{
				RgbLog.Info("conflict block on at start (" + blocker.Journal.Services.Count + " service(s) held)");
			}
			if (Threaded)
			{
				_blockThread = new Thread(BlockLoop)
				{
					IsBackground = true,
					Name = "rgb-block"
				};
				_blockThread.Start();
			}
		}
		RgbLog.Info("host started configured=" + (int)(_configured ? 1 : 0) + " consent=" + (int)(_consent ? 1 : 0) + " persistent=" + (Deps.Store.Persistent ? 1 : 0) + " ram_smbios=" + RamSmbiosClass + ((OffReason == null) ? "" : (" off=" + OffReason)));
		RgbLog.Info("ram dimms " + RamDimmsLine(Smbios));
		List<string> list = new List<string>();
		foreach (ISmbusFamily smbu2 in RgbFamilyRegistry.Smbus)
		{
			bool flag3 = smbu2.PreGate(Facts, out string reason3);
			list.Add(smbu2.Family.ToString() + "=" + (flag3 ? "candidate" : reason3));
		}
		RgbLog.Info("ram assessment=" + RamPregate + " " + string.Join(" ", list) + ((RamSmbiosClass.StartsWith("geil_", StringComparison.Ordinal) && RamPregate != "ok") ? " detail=geil_controller_unverified" : "") + ((RamSmbiosClass.StartsWith("kingmax_", StringComparison.Ordinal) && RamPregate != "ok") ? " detail=kingmax_controller_unverified" : ""));
		Discovery.LogRamEligibility(_consent ? "pending" : "no_consent");
		if (_configured && OffReason == null)
		{
			Engine.EnqueueBoot();
		}
	}

	internal void Stop()
	{
		lock (_opGate)
		{
			if (_stopped)
			{
				return;
			}
			_stopped = true;
		}
		// deliberate stop: record it before teardown so an OS-shutdown kill mid-stop
		// is never counted as a crash by the crash breaker
		Breaker.MarkStopBegun();
		RgbLog.Evidence("support/lifecycle:stop_begin", "host:stop-begin", "host stop requested observed_rev=" + Revision + " completion=pending");
		_blockKick.Set();
		// Phase 1 - stop the engine loop first: its last step publishes the current
		// scene once (the OFF scene on a clean app exit) and after the join nothing
		// can republish an older scene against the flush below. Watchdog stops with
		// a still-ON scene behave as before at this point (last state persists).
		long num = Environment.TickCount64 + 1500;
		bool flag = Engine.Stop(1500);
		// Phase 2 - finalize the off transition with per-device verification BEFORE
		// the lanes/handles are torn down: write a literal OFF frame to every
		// controllable device, re-drive dropped/held/duty-paced/partial writes
		// through RetrySuspendOff, and confirm each device's LastOffOutcome. A
		// Completed* outcome is the only per-write confirmation this stack has
		// (per-LED hardware read-back does not exist); an unconfirmed device is
		// logged as such instead of being falsely reported as off.
		if (Threaded)
		{
			Engine.FinalizeExitOff(2500);
		}
		foreach (RgbHostLane lane in Lanes)
		{
			lane.WaitIdle((int)Math.Max(0L, num - Environment.TickCount64));
		}
		foreach (RgbHostLane lane in Lanes)
		{
			lane.RequestStop();
		}
		bool flag2 = flag;
		foreach (RgbHostLane lane2 in Lanes)
		{
			flag2 &= lane2.Stop((int)Math.Max(0L, num - Environment.TickCount64));
		}
		bool flag3 = flag2;
		using IDisposable disposable = (flag2 ? TryEnterAuxiliaryQuiescence((int)Math.Max(0L, num - Environment.TickCount64)) : null);
		string text;
		if (flag2)
		{
			text = ((disposable == null) ? "busy" : "idle");
		}
		else
		{
			text = "not_checked";
		}
		flag2 &= disposable != null;
		bool unsettled = Deps.NativeIoState.Unsettled;
		flag2 &= !unsettled;
		try
		{
			Deps.Store.Flush();
		}
		catch (Exception ex)
		{
			RgbLog.Once("host:flush", "state flush failed " + ex.GetType().Name);
		}
		bool flag4 = !flag2 || Engine.ArmIoForTeardown();
		if (flag2 & flag4)
		{
			RgbFieldLog.MaybeRuntime(Clock.NowMs, Engine.Devices, null, force: true);
			Engine.CloseAll();
			Discovery.DisposeBackends();
		}
		else
		{
			RgbLog.Once("host:stop-late", flag2 ? "native teardown not armed; handles left to process exit" : "native quiescence not verified; handles left to process exit");
		}
		try
		{
			Deps.Power?.Dispose();
		}
		catch
		{
		}
		try
		{
			Deps.Arrival?.Dispose();
		}
		catch
		{
		}
		try
		{
			if (flag2 & flag4)
			{
				Breaker.MarkCleanStop();
			}
			else
			{
				Breaker.MarkIncompleteStop();
			}
		}
		catch (Exception ex2)
		{
			RgbLog.Once("host:breaker-stop", "crash breaker clean stop failed " + ex2.GetType().Name);
		}
		RgbLog.Evidence("support/lifecycle:stop_end", "host:stop-end", "host stop engine_stopped=" + (int)(flag ? 1 : 0) + " all_lanes_stopped=" + (int)(flag3 ? 1 : 0) + " auxiliary=" + text + " native_unsettled=" + (int)(unsettled ? 1 : 0) + " teardown_armed=" + (int)(flag4 ? 1 : 0) + " handles=" + ((flag2 & flag4) ? "close_attempted" : "left_to_process_exit") + " physical_output=not_verified", !flag2 || !flag4);
		RgbLog.Info("host stopped");
	}

	internal void OnPower(RgbPowerEvent e)
	{
		try
		{
			if (e == RgbPowerEvent.Suspend)
			{
				CancelUsbRecoveryForPower();
				Engine.Suspend();
			}
			else
			{
				ResumeUsbRecoveryPower();
				Engine.EnqueueResume();
			}
		}
		catch (Exception ex)
		{
			RgbLog.Once("host:power-evt:" + ex.GetType().Name, "power event failed " + ex.GetType().Name);
		}
	}

	internal void OnArrival(string path, bool arrived)
	{
		try
		{
			if (UsbRecoveryArrival(path))
			{
				RgbLog.Info("usb recovery arrival deferred to explicit reidentification arrived=" + (int)(arrived ? 1 : 0));
			}
			else if (!string.IsNullOrEmpty(path) && path.Length <= 512)
			{
				Engine.EnqueueArrival(path, arrived, UsbRecoveryFenced ? UsbRecovery.Sequence : 0);
			}
		}
		catch (Exception ex)
		{
			RgbLog.Once("host:arrival-evt:" + ex.GetType().Name, "arrival event failed " + ex.GetType().Name);
		}
	}

	public RgbStatusDto Status(RgbLeaseDto? lease)
	{
		try
		{
			if (lease != null)
			{
				Renew(lease);
			}
			return RgbStatusBuilder.Build(this);
		}
		catch (Exception ex)
		{
			RgbLog.Once("host:status:" + ex.GetType().Name, "status build failed " + ex.GetType().Name);
			return new RgbStatusDto
			{
				Rev = Revision,
				Policy = RgbWireNames.Policy(RgbPolicy.HoldNoLease),
				OffReason = OffReason
			};
		}
	}

	public bool Lifecycle(int? value, RgbLeaseDto? lease, out RgbStatusDto? status, out string? error)
	{
		status = null;
		error = null;
		bool flag;
		if (value.HasValue)
		{
			int valueOrDefault = value.GetValueOrDefault();
			if ((uint)(valueOrDefault - 1) <= 2u)
			{
				flag = true;
				goto IL_0024;
			}
		}
		flag = false;
		goto IL_0024;
		IL_0024:
		if (!flag)
		{
			error = "bad_range";
			return false;
		}
		if (lease != null)
		{
			Renew(lease);
		}
		if (value == 2)
		{
			CancelUsbRecoveryForPower();
		}
		if (value == 3)
		{
			ResumeUsbRecoveryPower();
		}
		Engine.EnqueueLifecycle(value.Value);
		status = Status(null);
		return true;
	}

	private void Renew(RgbLeaseDto l)
	{
		long nowMs = Clock.NowMs;
		RgbLeaseState rgbLeaseState = new RgbLeaseState(l.Game, l.GpuBusy, nowMs);
		RgbLeaseState rgbLeaseState2 = Interlocked.Exchange(ref _lease, rgbLeaseState);
		if ((object)rgbLeaseState2 == null || nowMs - rgbLeaseState2.AtMs >= 15000 || rgbLeaseState2.Game != rgbLeaseState.Game || rgbLeaseState2.GpuBusy != rgbLeaseState.GpuBusy)
		{
			Engine.Wake();
		}
	}

	public bool Apply(RgbSceneDto? dto, out RgbStatusDto? status, out string? error)
	{
		status = null;
		error = null;
		long intent = Interlocked.Increment(ref _diagnosticIntent);
		bool accepted = false;
		long? committedRevision = null;
		try
		{
			if (!RgbSceneValidator.TryParse(dto, Clock.UtcNow, out RgbScene scene, out string reason))
			{
				RgbLog.Once("host:apply-reject:" + reason, "rgb_apply rejected (" + reason + ")");
				error = "bad_scene:" + reason;
				return false;
			}
			IReadOnlyList<string> readOnlyList;
			lock (_opGate)
			{
				RgbScene rgbScene = scene.WithRev(BumpRevision());
				readOnlyList = RgbScene.ArgbChangedDevices(Volatile.Read(in _scene), rgbScene);
				Volatile.Write(ref _scene, rgbScene);
				committedRevision = rgbScene.Rev;
				_configured = true;
				SaveState();
				LogApply(rgbScene);
			}
			if (readOnlyList.Count > 0)
			{
				Engine.EnqueueRelayout(readOnlyList);
			}
			Engine.Wake();
			status = RgbStatusBuilder.Build(this);
			accepted = true;
			return true;
		}
		catch (Exception ex)
		{
			RequestFailure("apply", intent, ex);
			RgbLog.Once("host:apply:" + ex.GetType().Name, "rgb_apply failed " + ex.GetType().Name);
			error = "rgb_internal";
			return false;
		}
		finally
		{
			RequestEvidence("apply", intent, accepted, error, recovery: false, committedRevision);
		}
	}

	public bool Rescan(out string? error)
	{
		return Rescan(null, out error);
	}

	public bool Rescan(int? value, out string? error)
	{
		error = null;
		long num = Interlocked.Increment(ref _diagnosticIntent);
		bool flag = false;
		bool flag2;
		try
		{
			if (value.HasValue)
			{
				int valueOrDefault = value.GetValueOrDefault();
				if ((uint)(valueOrDefault - 1) > 1u)
				{
					flag2 = false;
					goto IL_0030;
				}
			}
			flag2 = true;
			goto IL_0030;
			IL_0030:
			if (!flag2)
			{
				error = "bad_value";
				flag2 = false;
			}
			else if (value == 2)
			{
				flag2 = (flag = QueueUsbRecovery(out error));
			}
			else if (UsbRecoveryFenced)
			{
				error = "busy";
				flag2 = false;
			}
			else if (value == 1)
			{
				flag2 = (flag = RecoverAndScan(out error));
			}
			else if (_killAll)
			{
				error = "kill_switch";
				flag2 = false;
			}
			else if (_breakerTripped)
			{
				error = "crash_breaker";
				flag2 = false;
			}
			else
			{
				long nowMs = Clock.NowMs;
				lock (_opGate)
				{
					if (_lastRescanMs == long.MinValue || nowMs - _lastRescanMs >= 10000)
					{
						_lastRescanMs = nowMs;
						goto end_IL_00d7;
					}
					error = "rate_limited";
					flag2 = false;
					goto end_IL_0011;
					end_IL_00d7:;
				}
				Engine.EnqueueRescan();
				flag = true;
				flag2 = true;
			}
			end_IL_0011:;
		}
		catch (Exception ex)
		{
			RequestFailure("rescan", num, ex);
			RgbLog.Once("host:rescan:" + ex.GetType().Name, "rgb_rescan failed " + ex.GetType().Name);
			error = "rgb_internal";
			flag2 = false;
		}
		finally
		{
			string operation = ((value == 2) ? "usb_recovery" : "rescan");
			long intent = num;
			bool accepted = flag;
			string error2 = error;
			bool recovery;
			if (value.HasValue)
			{
				int valueOrDefault = value.GetValueOrDefault();
				if ((uint)(valueOrDefault - 1) <= 1u)
				{
					recovery = true;
					goto IL_01c8;
				}
			}
			recovery = false;
			goto IL_01c8;
			IL_01c8:
			RequestEvidence(operation, intent, accepted, error2, recovery);
		}
		return flag2;
	}

	private void RequestEvidence(string operation, long intent, bool accepted, string? error, bool recovery = false, long? committedRevision = null)
	{
		try
		{
			string text = error ?? "none";
			if (text.Length > 96)
			{
				text = text.Substring(0, 96);
			}
			string text2;
			if (accepted)
			{
				text2 = "queued";
			}
			else
			{
				text2 = ((error == "rgb_internal") ? "request_failed" : "rejected");
			}
			RgbLog.Evidence("support/lifecycle:intent:" + operation, "host:intent:" + operation + ":" + text2 + ":" + text, "intent operation=" + operation + " seq=" + intent + " observed_rev=" + Revision + " now_ms=" + Clock.NowMs + " result=" + text2 + " reason=" + text + " scene_committed=" + (committedRevision.HasValue ? 1 : 0) + " committed_rev=" + (committedRevision?.ToString() ?? "none") + " explicit_recovery=" + (int)(recovery ? 1 : 0) + " breaker=" + (int)(_breakerTripped ? 1 : 0) + " configured=" + (int)(_configured ? 1 : 0) + " ram_consent=" + (int)(_consent ? 1 : 0) + " physical_output=not_verified");
		}
		catch
		{
		}
	}

	private static void RequestFailure(string operation, long intent, Exception error)
	{
		RgbLog.Evidence("support/lifecycle:intent_error:" + operation, "host:intent-error:" + operation, "intent operation=" + operation + " seq=" + intent + " exception=" + error.GetType().Name + " hr=" + error.HResult.ToString("X8") + " physical_output=not_verified", failure: true);
	}

	private bool RecoverAndScan(out string? error)
	{
		lock (_opGate)
		{
			error = null;
			RefreshKillSwitches();
			if (_killAll)
			{
				error = "kill_switch";
				return false;
			}
			if (Engine.IoArmingBlocked)
			{
				error = "recovery_unavailable";
				return false;
			}
			if (_stopped || Engine.Suspended || Discovery.Scanning || Engine.Devices.Count != 0 || Lanes.Any((RgbHostLane l) => !l.IsIdle))
			{
				error = "busy";
				return false;
			}
			if (!_configured || !LeaseFresh(Clock.NowMs) || ComputePolicy(Clock.NowMs) != RgbPolicy.Animate)
			{
				error = "busy_game";
				return false;
			}
			if (!_breakerTripped)
			{
				error = "not_blocked";
				return false;
			}
			if (Breaker.Tripped && !Breaker.TryRecover(out error))
			{
				return false;
			}
			_breakerTripped = false;
			_lastRescanMs = Clock.NowMs;
			BumpRevision();
			RgbLog.Info("recovery scan requested explicit=1 completion=queued ram_consent_unchanged=1");
			Engine.EnqueueBoot();
			return true;
		}
	}

	internal void TripRam(string deviceId, string reason)
	{
		bool consent;
		lock (_opGate)
		{
			consent = _consent;
			if (consent)
			{
				_consent = false;
				Volatile.Write(ref _ramTripped, value: true);
				SaveState();
			}
		}
		if (consent)
		{
			RgbFieldLog.Transport("smbus", "tripped", deviceId + " " + reason + ", ram lighting off until the user turns it on again");
			Engine.EnqueueConsent(on: false);
		}
	}

	public bool SelectRamRoute(int? value, out RgbStatusDto? status, out string? error)
	{
		status = null;
		error = null;
		bool flag;
		if (value.HasValue)
		{
			int valueOrDefault = value.GetValueOrDefault();
			if ((uint)valueOrDefault <= 1u)
			{
				flag = true;
				goto IL_0021;
			}
		}
		flag = false;
		goto IL_0021;
		IL_0021:
		if (!flag)
		{
			error = "bad_value";
			return false;
		}
		if (value == 1)
		{
			error = "aura_route_removed";
			return false;
		}
		status = RgbStatusBuilder.Build(this);
		return true;
	}

	public bool RamConsent(int? value, out RgbStatusDto? status, out string? error)
	{
		status = null;
		error = null;
		try
		{
			bool flag;
			if (value.HasValue)
			{
				int valueOrDefault = value.GetValueOrDefault();
				if ((uint)valueOrDefault <= 1u)
				{
					flag = true;
					goto IL_0021;
				}
			}
			flag = false;
			goto IL_0021;
			IL_0021:
			if (!flag)
			{
				error = "bad_value";
				return false;
			}
			bool flag2 = value == 1;
			bool flag3;
			lock (_opGate)
			{
				flag3 = _consent != flag2;
				bool flag4 = flag2 && (_kingmaxControlConsent || DramIdentity.KingmaxArchonPopulation(Smbios));
				if (flag3 || _kingmaxControlConsent != flag4)
				{
					_kingmaxControlConsent = flag4;
					_consent = flag2;
					if (flag2)
					{
						Volatile.Write(ref _ramTripped, value: false);
						Discovery.ForgiveIoFailuresOnNextOpen();
					}
					SaveState();
				}
			}
			if (!flag3)
			{
				status = RgbStatusBuilder.Build(this);
				return true;
			}
			Engine.EnqueueConsent(flag2);
			RgbLog.Info("ram consent " + (int)(flag2 ? 1 : 0));
			Discovery.LogRamEligibility(flag2 ? "pending" : "no_consent");
			status = RgbStatusBuilder.Build(this);
			return true;
		}
		catch (Exception ex)
		{
			RgbLog.Once("host:consent:" + ex.GetType().Name, "rgb_ram_consent failed " + ex.GetType().Name);
			error = "rgb_internal";
			return false;
		}
	}

	public bool ConflictClose(int? id, out RgbCloseResultDto? result, out string? error)
	{
		result = null;
		error = null;
		try
		{
			if (id.HasValue)
			{
				int valueOrDefault = id.GetValueOrDefault();
				if (RgbConflictTable.IsValidCloseId(valueOrDefault))
				{
					if (valueOrDefault == 1 && _consent && UseAura)
					{
						error = "rgb_sdk_dependency";
						return false;
					}
					IRgbConflictCloser closer = Deps.Closer;
					if (closer == null)
					{
						error = "unavailable";
						return false;
					}
					long nowMs = Clock.NowMs;
					RgbCloseOutcome pending;
					lock (_opGate)
					{
						if (_closeRunning || (_lastCloseMs != long.MinValue && nowMs - _lastCloseMs < 10000))
						{
							error = "rate_limited";
							return false;
						}
						_lastCloseMs = nowMs;
						_closeRunning = true;
						pending = new RgbCloseOutcome(++_closeSeq, valueOrDefault, Done: false, null, null);
						Volatile.Write(ref _lastClose, pending);
					}
					RgbCloseOutcome rgbCloseOutcome;
					if (Threaded)
					{
						Task<RgbCloseOutcome> task;
						try
						{
							task = Task.Factory.StartNew(() => RunClose(closer, pending), CancellationToken.None, TaskCreationOptions.LongRunning, TaskScheduler.Default);
						}
						catch
						{
							FinishClose(pending with
							{
								Done = true,
								Error = "rgb_internal"
							});
							throw;
						}
						if (!task.Wait(2000))
						{
							return true;
						}
						rgbCloseOutcome = task.Result;
					}
					else
					{
						rgbCloseOutcome = RunClose(closer, pending);
					}
					if (rgbCloseOutcome.Error != null)
					{
						error = rgbCloseOutcome.Error;
						return false;
					}
					result = rgbCloseOutcome.Result;
					return true;
				}
			}
			error = "bad_close_id";
			return false;
		}
		catch (Exception ex)
		{
			RgbLog.Once("host:close:" + ex.GetType().Name, "rgb_conflict_close failed " + ex.GetType().Name);
			error = "rgb_internal";
			return false;
		}
	}

	private RgbCloseOutcome RunClose(IRgbConflictCloser closer, RgbCloseOutcome pending)
	{
		RgbCloseOutcome rgbCloseOutcome;
		try
		{
			RgbCloseResultDto result = closer.Close(pending.Id);
			rgbCloseOutcome = pending with
			{
				Done = true,
				Result = result
			};
		}
		catch (Exception ex)
		{
			RgbLog.Once("host:close:" + ex.GetType().Name, "rgb_conflict_close failed " + ex.GetType().Name);
			rgbCloseOutcome = pending with
			{
				Done = true,
				Error = "rgb_internal"
			};
		}
		FinishClose(rgbCloseOutcome);
		try
		{
			bool stopped;
			lock (_opGate)
			{
				stopped = _stopped;
			}
			if (!stopped)
			{
				long nowMs = Clock.NowMs;
				Engine.EnqueueScanAt(nowMs + 3000 + 500);
				Engine.EnqueueScanAt(nowMs + 10500);
			}
		}
		catch (Exception ex2)
		{
			RgbLog.Once("host:close-scan:" + ex2.GetType().Name, "rgb_conflict_close rescan failed " + ex2.GetType().Name);
		}
		return rgbCloseOutcome;
	}

	private void FinishClose(RgbCloseOutcome done)
	{
		lock (_opGate)
		{
			_closeRunning = false;
			Volatile.Write(ref _lastClose, done);
		}
	}

	private void SaveState()
	{
		try
		{
			Deps.Store.SaveDebounced(new RgbStoredState(Volatile.Read(in _scene)?.ToDto(), _configured, _consent, Volatile.Read(in _ramTripped), _kingmaxControlConsent));
		}
		catch (Exception ex)
		{
			RgbLog.Once("host:save:" + ex.GetType().Name, "state save failed " + ex.GetType().Name);
		}
	}

	private void LogApply(RgbScene scene)
	{
		RgbFieldLog.Scene(scene);
		long nowMs = Clock.NowMs;
		string text = RgbFieldLog.SceneLine(scene.WithRev(0L));
		if (!(text == _lastApplyKey) && (_lastApplyLogMs == long.MinValue || nowMs - _lastApplyLogMs >= 5000))
		{
			_lastApplyKey = text;
			_lastApplyLogMs = nowMs;
			RgbLog.Info("apply rev=" + scene.Rev + " look=" + RgbWireNames.Fx(scene.LookFor(RgbGroup.Mb).Fx) + "/" + (scene.PremActive ?? "-") + "/" + (scene.On ? "on" : "off") + " " + text);
		}
	}

	internal int PumpForTest(int maxRounds = 500)
	{
		int i;
		for (i = 0; i < maxRounds; i++)
		{
			bool flag = Engine.StepForTest();
			foreach (RgbHostLane lane in Lanes)
			{
				if (lane.PumpOnce() == 0)
				{
					flag = true;
				}
			}
			if (!flag)
			{
				break;
			}
		}
		return i;
	}

	internal void NoteGpuQuietForTest()
	{
		Quiet.Note();
	}

	internal void ParkPowerWorkers()
	{
		lock (_opGate)
		{
			_powerParking = true;
			foreach (RgbHostLane lane in Lanes)
			{
				lane.ParkForPower();
			}
		}
	}

	internal bool ResumePowerWorkers()
	{
		lock (_opGate)
		{
			if (_stopped)
			{
				return false;
			}
			_powerParking = false;
			foreach (RgbHostLane lane in Lanes)
			{
				lane.Resume();
			}
			return true;
		}
	}

	internal bool CheckpointPowerQuiescence(int budgetMs)
	{
		long num = Environment.TickCount64 + Math.Clamp(budgetMs, 0, 1500);
		List<IDisposable> list = new List<IDisposable>();
		HashSet<RgbHostLane> hashSet = new HashSet<RgbHostLane>();
		string text = "worker_busy";
		try
		{
			foreach (RgbHostLane lane in Lanes)
			{
				IDisposable disposable = lane.TryEnterPowerQuiescence((int)Math.Max(0L, num - Environment.TickCount64));
				if (disposable == null)
				{
					return false;
				}
				list.Add(disposable);
				hashSet.Add(lane);
			}
			lock (_opGate)
			{
				if (_stopped || !_powerParking)
				{
					text = "host_stopping";
					return false;
				}
				foreach (RgbHostLane lane2 in Lanes)
				{
					if (!hashSet.Contains(lane2))
					{
						IDisposable disposable2 = lane2.TryEnterPowerQuiescence(0);
						if (disposable2 == null)
						{
							return false;
						}
						list.Add(disposable2);
					}
				}
			}
			IDisposable disposable3 = TryEnterAuxiliaryQuiescence((int)Math.Max(0L, num - Environment.TickCount64));
			if (disposable3 == null)
			{
				text = "auxiliary_io_busy";
				return false;
			}
			list.Add(disposable3);
			lock (_opGate)
			{
				if (_stopped)
				{
					text = "host_stopping";
					return false;
				}
				if (Deps.NativeIoState.Unsettled)
				{
					text = "native_io_unsettled";
					return false;
				}
				bool flag = Breaker.TryMarkPowerQuiescent();
				text = (flag ? "verified" : "marker_not_checkpointed");
				return flag;
			}
		}
		finally
		{
			for (int num2 = list.Count - 1; num2 >= 0; num2--)
			{
				list[num2].Dispose();
			}
			RgbLog.Evidence("support/lifecycle:power_quiescence", "host:power-quiescence:" + text, "rgb power quiescence result=" + text + " workers_fenced=1 native_operations_cancelled=0");
		}
	}

	internal IDisposable? TryEnterAuxiliaryQuiescence(int budgetMs)
	{
		long num = Environment.TickCount64 + Math.Max(0, budgetMs);
		List<IDisposable> list = new List<IDisposable>();
		try
		{
			foreach (LianLiWirelessDevice item in Engine.PowerIoOwners.Concat(new LianLiWirelessDevice[1] { Discovery.PowerIoOwner }).OfType<LianLiWirelessDevice>().Distinct())
			{
				IDisposable disposable = item.TryEnterPowerQuiescence((int)Math.Max(0L, num - Environment.TickCount64));
				if (disposable == null)
				{
					new AuxiliaryLease(list).Dispose();
					return null;
				}
				list.Add(disposable);
			}
			return new AuxiliaryLease(list);
		}
		catch
		{
			new AuxiliaryLease(list).Dispose();
			return null;
		}
	}

	internal void CancelUsbRecoveryForPower()
	{
		_usbRecoveryPowerTransition = true;
		Interlocked.Increment(ref _usbRecoveryPowerEpoch);
	}

	internal void ResumeUsbRecoveryPower()
	{
		_usbRecoveryPowerTransition = false;
	}

	internal bool UsbRecoveryArrival(string path)
	{
		if (UsbRecoveryFenced)
		{
			return string.Equals(path, Volatile.Read(in _usbRecoveryPath), StringComparison.OrdinalIgnoreCase);
		}
		return false;
	}

	internal void NoteUsbRecoveryPath(string path)
	{
		Volatile.Write(ref _usbRecoveryPath, path);
	}

	internal bool ReconciledUsbRecoveryArrival(string path, long sequence)
	{
		if (sequence > 0 && sequence == UsbRecovery.Sequence && UsbRecovery.State == "rediscovered")
		{
			return string.Equals(path, Volatile.Read(in _usbRecoveryPath), StringComparison.OrdinalIgnoreCase);
		}
		return false;
	}

	private RgbHostDevice? UsbRecoveryTarget()
	{
		RgbHostDevice[] array = Engine.Devices.Where((RgbHostDevice d) =>
		{
			HidPort hidPort = default;
			int num;
			if (!d.Removed && d.Inner is AsusAuraUsbDevice { SupportsUsbRecovery: not false })
			{
				hidPort = d.HidPort;
				num = ((hidPort?.Promoted ?? false) ? 1 : 0);
			}
			else
			{
				num = 0;
			}
			bool flag = (byte)num != 0;
			if (flag)
			{
				DeviceHealthState health = hidPort.Health;
				bool flag2 = (uint)(health - 1) <= 1u;
				flag = flag2;
			}
			return flag && RgbUsbRecoveryIdentity.Allowed(hidPort.Info);
		}).Take(2).ToArray();
		if (array.Length != 1)
		{
			return null;
		}
		return array[0];
	}

	internal bool IsCurrentUsbRecoveryTarget(RgbHostDevice target)
	{
		return UsbRecoveryTarget() == target;
	}

	private string? UsbRecoveryAdmission()
	{
		if (!_stopped)
		{
			if (OffReason == null && !KillHid && !Engine.IoArmingBlocked)
			{
				if (!Deps.NativeIoState.Unsettled)
				{
					if (!_usbRecoveryPowerTransition && !Engine.UsbRecoveryPowerBlocked && (!_usbRecoveryFence || _usbRecoveryAdmittedPowerEpoch == Volatile.Read(in _usbRecoveryPowerEpoch)))
					{
						if (_configured && LeaseFresh(Clock.NowMs) && ComputePolicy(Clock.NowMs) == RgbPolicy.Animate)
						{
							if (!Discovery.Scanning)
							{
								return null;
							}
							return "busy";
						}
						return "busy_game";
					}
					return "power_transition";
				}
				return "native_io_unsettled";
			}
			return "recovery_unavailable";
		}
		return "host_stopping";
	}

	private bool QueueUsbRecovery(out string? error)
	{
		lock (_opGate)
		{
			object obj;
			if (_usbRecoveryFence)
			{
				obj = "busy";
			}
			else
			{
				obj = (_usbRecoveryUsed ? "recovery_exhausted" : UsbRecoveryAdmission());
			}
			error = (string?)obj;
			if (error != null)
			{
				return false;
			}
			RgbHostDevice rgbHostDevice = UsbRecoveryTarget();
			if (rgbHostDevice == null || Deps.UsbRecoveryFactory == null)
			{
				error = "usb_recovery_unsupported";
				return false;
			}
			_usbRecoveryAdmittedPowerEpoch = Volatile.Read(in _usbRecoveryPowerEpoch);
			NoteUsbRecoveryPath(rgbHostDevice.HidPath);
			_usbRecoveryFence = true;
			SetUsbRecovery(new RgbUsbRecoveryOutcome(UsbRecovery.Sequence + 1, "queued"));
			Engine.EnqueueUsbRecovery(rgbHostDevice);
			return true;
		}
	}

	internal bool UsbRecoveryPermitted()
	{
		return UsbRecoveryAdmission() == null;
	}

	internal bool UsbRecoveryOwnerClear(out string? error)
	{
		error = null;
		try
		{
			RgbConflictSnapshot rgbConflictSnapshot = Deps.Conflicts?.Snapshot();
			if ((object)rgbConflictSnapshot == null || !rgbConflictSnapshot.Complete)
			{
				error = "ownership_unknown";
				return false;
			}
			HashSet<string> presentSources = new HashSet<string>(RgbConflictTable.PresentFrom(rgbConflictSnapshot.Processes, rgbConflictSnapshot.RunningServices, rgbConflictSnapshot.OpenRgbPort));
			if ((object)RgbConflictTable.YieldSource("asus", RgbFamily.AuraUsb, presentSources) != null)
			{
				error = "conflict_present";
				return false;
			}
			return true;
		}
		catch
		{
			error = "ownership_unknown";
			return false;
		}
	}

	internal bool CommitUsbRecoveryAttempt(out string? error)
	{
		error = null;
		lock (_opGate)
		{
			if (!UsbRecoveryPermitted())
			{
				error = "admission_changed";
				return false;
			}
			_usbRecoveryUsed = true;
			try
			{
				if (Threaded && Deps.Files == null)
				{
					throw new IOException("persistent receipt unavailable");
				}
				string text = "{\"v\":1,\"board\":\"TUF GAMING Z590-PLUS WIFI\",\"firmware\":\"AULA3-AR32-0207\",\"sequence\":" + UsbRecovery.Sequence + ",\"utc_ms\":" + new DateTimeOffset(Clock.UtcNow).ToUnixTimeMilliseconds() + "}";
				IRgbFileOps files = Deps.Files;
				if (files != null)
				{
					if (!files.EnsureSecureFolder("rgb"))
					{
						throw new IOException("secure receipt folder unavailable");
					}
					files.WriteAtomic("rgb\\aura-usb-recovery.json", text);
					if (files.ReadText("rgb\\aura-usb-recovery.json") != text)
					{
						throw new IOException("receipt not verified");
					}
				}
				return true;
			}
			catch
			{
				error = "recovery_persist_failed";
				return false;
			}
		}
	}

	internal void SetUsbRecovery(RgbUsbRecoveryOutcome outcome)
	{
		Volatile.Write(ref _usbRecovery, outcome);
		RgbLog.Evidence("support/lifecycle:usb_recovery", "usb-recovery:" + outcome.Sequence + ":" + outcome.State, "usb recovery seq=" + outcome.Sequence + " state=" + outcome.State + " error=" + (outcome.Error ?? "none") + " target=0b05:19af:mi02 profile=tuf_z590_0207 auto_retry=0 physical_output=not_verified", outcome.Error != null);
	}

	internal void FinishUsbRecoveryFence()
	{
		lock (_opGate)
		{
			if (Deps.NativeIoState.Unsettled)
			{
				return;
			}
			_usbRecoveryFence = false;
			foreach (RgbHostLane lane in Lanes)
			{
				lane.ReleaseUsbRecovery();
			}
		}
	}
}
