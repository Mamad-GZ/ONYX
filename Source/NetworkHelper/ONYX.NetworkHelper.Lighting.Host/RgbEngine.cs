using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Threading;
using ONYX.NetworkHelper.Lighting.Drivers;
using ONYX.NetworkHelper.Lighting.Transports;
using ONYX.Rgb;

namespace ONYX.NetworkHelper.Lighting.Host;

internal sealed class RgbEngine : IDisposable
{
	private sealed record CmdRegister(RgbHostDevice Device, string? ReplacesId, string? Extra);

	private sealed record CmdRemove(string Id);

	private sealed record CmdRescan;

	private sealed record CmdRelayout(IReadOnlyList<string> Ids);

	private sealed record CmdConsent(bool On);

	private sealed record CmdRamOwnerWait;

	private sealed record CmdArrival(string Path, bool Arrived, long UsbRecoverySequence = 0L);

	private sealed record CmdPower(RgbPowerEvent Event, ManualResetEventSlim? Done);

	private sealed record CmdScanAt(long AtMs);

	private sealed record CmdLianLiBlocked(string Reason);

	private sealed record CmdDefer(RgbDiscoveryKind Kind, string[]? Paths, long NotBeforeMs);

	private sealed record CmdBoot;

	private sealed record CmdBootPassDone(RgbDiscoveryKind Kind, int Generation);

	private sealed record CmdUsbRecovery(RgbHostDevice Target);

	private sealed record CmdLifecycle(int Value, bool Immediate, ManualResetEventSlim? Done = null);

	private long _frameSequence;

	private const long Never = long.MaxValue;

	public const int ConflictScanMs = 30000;

	public const int SnapshotFreshMs = 2000;

	public const int ResumeReapplyMs = 3000;

	public const int ResumeLostWindowMs = 10000;

	public const int RemovalLostWindowMs = 2000;

	public const int ArrivalDebounceMs = 2000;

	public static readonly int[] BootNvDelaysMs = new int[3] { 0, 10000, 30000 };

	public const int BootSmbusDelayMs = 20000;

	private readonly RgbHost _h;

	private readonly ConcurrentQueue<object> _cmds = new ConcurrentQueue<object>();

	private readonly AutoResetEvent _wake = new AutoResetEvent(initialState: false);

	private readonly List<RgbHostDevice> _devices = new List<RgbHostDevice>();

	private readonly Dictionary<string, long> _removalWindows = new Dictionary<string, long>(StringComparer.OrdinalIgnoreCase);

	private readonly HashSet<string> _arrivedPaths = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

	private readonly HashSet<string> _pendingRevivePaths = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

	private readonly List<long> _extraScansAt = new List<long>();

	private readonly long _t0Ms;

	private volatile RgbHostDevice[] _snapshot = Array.Empty<RgbHostDevice>();

	private Thread? _thread;

	private volatile bool _stop;

	private RgbPolicy _policy = RgbPolicy.HoldNoLease;

	private int _nextOrdinal;

	private bool _bootActive;

	private long _bootStartMs;

	private int _bootNvNext = int.MaxValue;

	private bool _bootSmbusDone = true;

	private long _bootSmbusRetryAtMs;

	private int _bootInitialGeneration;

	private RgbDiscoveryKind _bootInitialPending;

	private long _resumeReapplyAt = long.MaxValue;

	private long _lostWindowEndAt = long.MaxValue;

	private long _arrivalDueAt = long.MaxValue;

	private long _nextConflictScanAt = long.MaxValue;

	private long _lastScanMs = long.MaxValue;

	private long _lastScanAttemptMs = long.MaxValue;

	private bool _lianLiScanHealthy;

	private bool _strictOwnershipHealthy;

	private RgbConflictSnapshot? _lastSnap;

	private RgbDiscoveryKind _deferred;

	private long _deferredUntilMs;

	private bool _smbusAwaitConflict;

	private volatile string? _lianLiScanReason = "unchecked";

	private volatile string? _lianLiBlockReason = "unchecked";

	private long _lianLiCheckAt;

	private long _lianLiQuietSince = long.MaxValue;

	private bool _lianLiWasBlocked;

	private volatile bool _suspended;

	private int _resumeGen;

	private bool _ioMarked;

	private bool _powerPauseAttempted;

	private volatile bool _ioArmingBlocked;

	private volatile bool _powerWorkersParked;

	private bool _didWork;

	private bool _lastStreaming;

	private bool? _lastPremiumAllowed;

	private RgbHostDevice[] _ramCohort = Array.Empty<RgbHostDevice>();

	private RgbLanePublication[] _ramPublications = Array.Empty<RgbLanePublication>();

	private readonly ConcurrentDictionary<RgbHostDevice, byte> _retiringRegistrations = new ConcurrentDictionary<RgbHostDevice, byte>();

	private readonly object _registrationGate = new object();

	private readonly object _stepGate = new object();

	private bool _stepping;

	private readonly RgbStorageIdentityJob _storageIdentity;

	private long _nextStorageIdentityAt;

	private const int SuspendOffRetryRounds = 4;

	public const int RamPacingMarginMs = 5;

	private bool? _powerPrevOn;

	private RgbScene? _powerLit;

	private RgbScene? _powerLitUsed;

	private RgbScene? _powerEff;

	private RgbPowerTrans? _power;

	private long _powerEndMs;

	internal const int LifecycleReadyDeadlineMs = 45000;

	private volatile string _lifecycleState = "disabled";

	private volatile bool _lifecycleDone;

	private volatile bool _appReady;

	private long _lifecycleReadyDeadline;

	private long _lifecycleShutdownAt;

	private long _lifecycleStartedAt;

	private RgbScene? _lifecycleDarkSource;

	private RgbScene? _lifecycleDark;

	private int _lifecycleGeneration;

	private int _exitFlushGen;

	internal string? LianLiBlockReason => _lianLiBlockReason;

	internal bool LianLiAccessAllowed
	{
		get
		{
			if (!_h.UsbRecoveryFenced && _lianLiBlockReason == null && _lianLiScanReason == null)
			{
				RgbScene? scene = _h.Scene;
				if ((scene == null || scene.On) && !LifecycleWantsOff && _h.OffReason == null && !_h.KillHid && !_suspended && !_powerWorkersParked)
				{
					return !_stop;
				}
			}
			return false;
		}
	}

	internal bool LianLiOffWriteAllowed
	{
		get
		{
			if (!_h.UsbRecoveryFenced && _lianLiBlockReason == "scene-off" && _lianLiScanReason == null)
			{
				RgbScene? scene = _h.Scene;
				if (((scene != null && !scene.On) || LifecycleWantsOff) && _h.OffReason == null && !_h.KillHid && !_suspended && !_powerWorkersParked)
				{
					return !_stop;
				}
			}
			return false;
		}
	}

	internal bool IoArmingBlocked => _ioArmingBlocked;

	internal IEnumerable<IRgbDevice> PowerIoOwners => from d in _devices.Concat(_retiringRegistrations.Keys)
		select d.Inner;

	internal bool StorageOutputAllowed
	{
		get
		{
			if (!_stop && !_powerWorkersParked && _h.Configured && _h.OffReason == null)
			{
				return !_h.KillHid;
			}
			return false;
		}
	}

	internal bool StorageIdentityAllowed
	{
		get
		{
			if (!_h.UsbRecoveryFenced && !_stop && !_suspended && !_powerWorkersParked && _resumeReapplyAt == long.MaxValue && _h.Configured)
			{
				RgbScene? scene = _h.Scene;
				if (scene != null && scene.On && _h.OffReason == null && !_h.KillHid && _h.Hold.Policy == RgbPolicy.Animate)
				{
					return _h.ComputePolicy(_h.Clock.NowMs) == RgbPolicy.Animate;
				}
			}
			return false;
		}
	}

	public long EpochUnixMs { get; }

	public RgbPolicy Policy => _policy;

	public bool Suspended => _suspended;

	public bool BootActive => _bootActive;

	internal bool BootInitialPassesComplete
	{
		get
		{
			if (_bootInitialGeneration == 0)
			{
				return _h.Discovery.Scanned;
			}
			return _bootInitialPending == RgbDiscoveryKind.None;
		}
	}

	public IReadOnlyList<RgbHostDevice> Devices => _snapshot;

	internal bool UsbRecoveryPowerBlocked
	{
		get
		{
			if (!_suspended && !_powerWorkersParked && !LifecycleWantsOff)
			{
				return _lifecycleState == "shutting-down";
			}
			return true;
		}
	}

	internal string Lifecycle => _lifecycleState;

	internal bool LifecycleDone => _lifecycleDone;

	private bool LifecycleWantsOff
	{
		get
		{
			switch (_lifecycleState)
			{
			case "waiting-ready":
			case "waiting-devices":
			case "off":
				return true;
			default:
				return false;
			}
		}
	}

	public RgbEngine(RgbHost host)
	{
		_h = host;
		_storageIdentity = new RgbStorageIdentityJob(host);
		_t0Ms = host.Clock.NowMs;
		EpochUnixMs = new DateTimeOffset(DateTime.SpecifyKind(host.Clock.UtcNow, DateTimeKind.Utc)).ToUnixTimeMilliseconds();
	}

	public void Wake()
	{
		try
		{
			_wake.Set();
		}
		catch (ObjectDisposedException)
		{
		}
	}

	public void EnqueueRegister(RgbHostDevice dev, string? replacesId, string? extra)
	{
		lock (_registrationGate)
		{
			if (!_stop)
			{
				Enqueue(new CmdRegister(dev, replacesId, extra));
				return;
			}
		}
		dev.Removed = true;
		dev.Close();
	}

	public void EnqueueRemove(string id)
	{
		Enqueue(new CmdRemove(id));
	}

	public void EnqueueRescan()
	{
		Enqueue(new CmdRescan());
	}

	public void EnqueueRelayout(IReadOnlyList<string> ids)
	{
		Enqueue(new CmdRelayout(ids));
	}

	public void EnqueueConsent(bool on)
	{
		Enqueue(new CmdConsent(on));
	}

	internal void ReportRamOwnerWait()
	{
		Enqueue(new CmdRamOwnerWait());
	}

	public void EnqueueArrival(string path, bool arrived, long usbRecoverySequence = 0L)
	{
		Enqueue(new CmdArrival(path, arrived, usbRecoverySequence));
	}

	public void EnqueueScanAt(long atMs)
	{
		Enqueue(new CmdScanAt(atMs));
	}

	internal void ReportLianLiAcquireBlocked(string reason)
	{
		Enqueue(new CmdLianLiBlocked(reason));
	}

	public void EnqueueBoot()
	{
		Enqueue(new CmdBoot());
	}

	public void Defer(RgbDiscoveryKind kind, string[]? paths, int delayMs = 0)
	{
		Enqueue(new CmdDefer(kind, paths, _h.Clock.NowMs + Math.Max(0, delayMs)));
	}

	public void EnqueueResume()
	{
		Enqueue(new CmdPower(RgbPowerEvent.Resume, null));
	}

	public void Suspend()
	{
		if (!_h.Threaded || _thread == null)
		{
			lock (_stepGate)
			{
				if (!_stop)
				{
					DoSuspend(_h.Clock.NowMs);
				}
				return;
			}
		}
		ManualResetEventSlim manualResetEventSlim = new ManualResetEventSlim(initialState: false);
		Enqueue(new CmdPower(RgbPowerEvent.Suspend, manualResetEventSlim));
		manualResetEventSlim.Wait(1750);
	}

	private void Enqueue(object cmd)
	{
		_cmds.Enqueue(cmd);
		Wake();
	}

	public void Start()
	{
		if (_h.Threaded && _thread == null)
		{
			(_thread = new Thread(Loop)
			{
				IsBackground = true,
				Priority = ThreadPriority.BelowNormal,
				Name = "rgb-engine"
			}).Start();
		}
	}

	public bool Stop(int timeoutMs)
	{
		lock (_registrationGate)
		{
			_stop = true;
		}
		Wake();
		Thread thread = _thread;
		if (thread == null)
		{
			if (!Monitor.TryEnter(_stepGate, Math.Max(0, timeoutMs)))
			{
				return false;
			}
			try
			{
				return !_stepping;
			}
			finally
			{
				Monitor.Exit(_stepGate);
			}
		}
		if (thread == Thread.CurrentThread)
		{
			return false;
		}
		bool flag = thread.Join(Math.Max(0, timeoutMs));
		if (flag)
		{
			_thread = null;
		}
		return flag;
	}

	public void Dispose()
	{
		if (Stop(500))
		{
			_wake.Dispose();
		}
	}

	private void Loop()
	{
		RgbThreadQos qos = new RgbThreadQos("engine");
		using RgbHiResWaiter rgbHiResWaiter = new RgbHiResWaiter(_wake);
		RunLoop(qos, rgbHiResWaiter.Wait);
	}

	internal void RunLoop(RgbThreadQos qos, Action<int> waitForWork)
	{
		while (!_stop)
		{
			int obj;
			try
			{
				UpdateQos(qos);
				try
				{
					obj = Step();
				}
				finally
				{
					UpdateQos(qos);
				}
			}
			catch (Exception ex)
			{
				RgbLog.Once("host:engine:" + ex.GetType().Name, "engine error " + ex.GetType().Name);
				obj = 100;
			}
			if (!_stop)
			{
				waitForWork(obj);
				continue;
			}
			break;
		}
		// stop requested: run exactly one final step so queued commands are drained
		// and the current scene (the OFF scene on a clean app exit) reaches the
		// hardware before teardown. StepCore no longer early-returns on _stop.
		try
		{
			Step();
		}
		catch (Exception ex)
		{
			RgbLog.Once("host:engine:" + ex.GetType().Name, "engine final step error " + ex.GetType().Name);
		}
	}

	private void UpdateQos(RgbThreadQos qos)
	{
		qos.SetActive(RgbThreadQos.Responsive(_suspended || _powerWorkersParked, !_cmds.IsEmpty, _h.Hold.Policy == RgbPolicy.Animate, _snapshot.Length));
	}

	internal bool StepForTest()
	{
		Step();
		return _didWork;
	}

	internal int Step()
	{
		lock (_stepGate)
		{
			_stepping = true;
			try
			{
				return StepCore();
			}
			finally
			{
				_stepping = false;
			}
		}
	}

	private int StepCore()
	{
		_didWork = false;
		long nowMs = _h.Clock.NowMs;
		DrainCommands(nowMs);
		// no early return on _stop here: a stop must still publish the current
		// scene once. On app exit the app commits the OFF scene right before it
		// stops the service, so this final pass is what actually writes the off
		// state to every device; discarding it left the lights lit after quit.
		nowMs = _h.Clock.NowMs;
		RgbPolicy rgbPolicy = _h.ComputePolicy(nowMs);
		if (rgbPolicy != _policy)
		{
			OnPolicyChange(rgbPolicy, nowMs);
		}
		long next = long.MaxValue;
		bool flag = _h.OffReason != null;
		if (!flag && !_suspended && !_powerWorkersParked)
		{
			RunSchedules(nowMs);
		}
		PrepareLifecycle(_h.Scene, nowMs);
		UpdateLianLiAccess(nowMs);
		bool flag2 = false;
		if (!flag && !_suspended && !_powerWorkersParked && _resumeReapplyAt == long.MaxValue && _h.Configured)
		{
			RgbScene scene = _h.Scene;
			if (scene != null)
			{
				flag2 = Publish(scene, nowMs, ref next);
			}
		}
		if (!flag && !_suspended && !_powerWorkersParked)
		{
			ScheduleNext(nowMs, ref next);
		}
		if (flag2 != _lastStreaming)
		{
			_lastStreaming = flag2;
		}
		next = Math.Min(next, RgbFieldLog.MaybeRuntime(nowMs, _snapshot, _h.FieldLog.RuntimeEvidenceSinkForTest));
		_h.FieldLog.MaybeStats(nowMs, flag2, force: false, _snapshot, _h.Lanes, RgbWireNames.Policy(_policy));
		_h.Discovery.PollNvDiagnostics();
		if (next == long.MaxValue)
		{
			return -1;
		}
		return (int)Math.Clamp(next - _h.Clock.NowMs, 1L, 2147483647L);
	}

	private void DrainCommands(long now)
	{
		object result;
		while (_cmds.TryDequeue(out result))
		{
			_didWork = true;
			object obj = result;
			if (!(obj is CmdRegister r))
			{
				if (!(obj is CmdRemove cmdRemove))
				{
					if (!(obj is CmdUsbRecovery cmdUsbRecovery))
					{
						if (!(obj is CmdRescan))
						{
							if (!(obj is CmdRelayout cmdRelayout))
							{
								if (!(obj is CmdRamOwnerWait))
								{
									if (!(obj is CmdConsent cmdConsent))
									{
										if (!(obj is CmdArrival cmdArrival))
										{
											if (!(obj is CmdPower cmdPower))
											{
												if (!(obj is CmdScanAt cmdScanAt))
												{
													if (!(obj is CmdLianLiBlocked cmdLianLiBlocked))
													{
														if (!(obj is CmdDefer cmdDefer))
														{
															if (!(obj is CmdBoot))
															{
																if (!(obj is CmdBootPassDone cmdBootPassDone))
																{
																	if (obj is CmdLifecycle command)
																	{
																		BeginLifecycle(command, now);
																	}
																}
																else if (cmdBootPassDone.Generation == _bootInitialGeneration)
																{
																	_bootInitialPending &= ~cmdBootPassDone.Kind;
																}
															}
															else
															{
																BeginBoot(now);
															}
														}
														else
														{
															_deferred |= cmdDefer.Kind;
															_deferredUntilMs = Math.Max(_deferredUntilMs, cmdDefer.NotBeforeMs);
															if (cmdDefer.Paths != null)
															{
																_arrivedPaths.UnionWith(cmdDefer.Paths);
															}
														}
													}
													else
													{
														_lianLiBlockReason = cmdLianLiBlocked.Reason;
														_lianLiWasBlocked = true;
														_lianLiQuietSince = long.MaxValue;
														_lianLiCheckAt = now + 1000;
													}
												}
												else
												{
													_extraScansAt.Add(cmdScanAt.AtMs);
												}
											}
											else if (cmdPower.Event == RgbPowerEvent.Suspend)
											{
												try
												{
													DoSuspend(now);
												}
												finally
												{
													cmdPower.Done?.Set();
												}
											}
											else
											{
												DoResume(now);
											}
										}
										else if (!cmdArrival.Arrived || !_h.ReconciledUsbRecoveryArrival(cmdArrival.Path, cmdArrival.UsbRecoverySequence))
										{
											OnArrival(cmdArrival.Path, cmdArrival.Arrived, now);
										}
									}
									else if (cmdConsent.On)
									{
										ScanConflicts(now, fresh: true);
										RequestDiscovery(RgbDiscoveryKind.Smbus, null);
									}
									else
									{
										_h.SmbusLane.Post(() =>
										{
											_h.Discovery.CloseSmbus();
										});
									}
								}
								else
								{
									_smbusAwaitConflict = true;
								}
							}
							else
							{
								_h.Discovery.RequestRelayout(cmdRelayout.Ids);
								RequestDiscovery(RgbDiscoveryKind.Hid, null);
							}
						}
						else
						{
							DoRescan(now);
						}
					}
					else
					{
						RecoverUsb(cmdUsbRecovery.Target);
					}
				}
				else
				{
					RemoveEntry(cmdRemove.Id);
				}
			}
			else
			{
				Register(r);
			}
		}
	}

	private void BeginBoot(long now)
	{
		if (_h.OffReason == null && _h.Configured)
		{
			_bootActive = true;
			_bootStartMs = now;
			_bootNvNext = 0;
			_bootSmbusDone = false;
			_bootInitialGeneration++;
			_bootInitialPending = RgbDiscoveryKind.Hid | RgbDiscoveryKind.Nv;
			if (_policy != RgbPolicy.HoldGame)
			{
				ScanConflicts(now, fresh: true);
			}
			RequestDiscovery(RgbDiscoveryKind.Hid, null, _bootInitialGeneration);
		}
	}

	private void DoRescan(long now)
	{
		_h.RefreshKillSwitches();
		if (_h.OffReason == null)
		{
			if (_policy != RgbPolicy.HoldGame)
			{
				ScanConflicts(now, fresh: true);
			}
			_h.Discovery.RequestNvRecovery();
			_h.Discovery.RequestHidRecovery(HidRecoveryReason.ExplicitRescan);
			RequestDiscovery(RgbDiscoveryKind.All, null);
		}
	}

	private void RequestDiscovery(RgbDiscoveryKind kind, string[]? paths, int initialGeneration = 0)
	{
		if (_h.UsbRecoveryFenced || _h.OffReason != null || kind == RgbDiscoveryKind.None)
		{
			return;
		}
		if (_suspended || _powerWorkersParked)
		{
			Defer(kind, paths);
			return;
		}
		if ((kind & RgbDiscoveryKind.Smbus) != 0 && RamConflictPresent(out string who))
		{
			if (!_smbusAwaitConflict)
			{
				RgbLog.Info("smbus detection waits for " + who + " to close");
			}
			_smbusAwaitConflict = true;
			kind &= ~RgbDiscoveryKind.Smbus;
			if (kind == RgbDiscoveryKind.None)
			{
				return;
			}
		}
		if (!MarkIo())
		{
			return;
		}
		RgbDiscovery d = _h.Discovery;
		if ((kind & RgbDiscoveryKind.Smbus) != 0)
		{
			_deferred &= ~RgbDiscoveryKind.Smbus;
		}
		if ((kind & RgbDiscoveryKind.Hid) != 0)
		{
			if (_h.KillHid)
			{
				d.NoteHidOff();
				if (initialGeneration != 0)
				{
					Enqueue(new CmdBootPassDone(RgbDiscoveryKind.Hid, initialGeneration));
				}
			}
			else
			{
				d.BeginPass();
				_h.HidLane.Post(() =>
				{
					try
					{
						d.HidPass(paths);
					}
					finally
					{
						if (initialGeneration != 0)
						{
							Enqueue(new CmdBootPassDone(RgbDiscoveryKind.Hid, initialGeneration));
						}
					}
				});
			}
		}
		if ((kind & RgbDiscoveryKind.Nv) != 0)
		{
			if (_h.KillNv)
			{
				d.NoteNvOff();
				if (initialGeneration != 0)
				{
					Enqueue(new CmdBootPassDone(RgbDiscoveryKind.Nv, initialGeneration));
				}
			}
			else
			{
				d.BeginPass();
				_h.NvLane.Post(() =>
				{
					try
					{
						d.NvPass();
					}
					finally
					{
						if (initialGeneration != 0)
						{
							Enqueue(new CmdBootPassDone(RgbDiscoveryKind.Nv, initialGeneration));
						}
					}
				});
			}
		}
		if ((kind & RgbDiscoveryKind.Smbus) != 0 && _h.Consent)
		{
			if (_h.KillSmbus)
			{
				d.NoteSmbusOff();
			}
			else
			{
				d.BeginPass();
				_h.SmbusLane.Post(d.SmbusPass);
			}
		}
		_didWork = true;
	}

	private bool MarkIo(bool force = false)
	{
		if (IoArmingBlocked)
		{
			return false;
		}
		if (_ioMarked && !force)
		{
			return true;
		}
		try
		{
			if (_h.Breaker.TryMarkIoActive())
			{
				_ioMarked = true;
				return true;
			}
		}
		catch (Exception ex)
		{
			RgbLog.Once("host:breaker-mark", "crash breaker mark failed " + ex.GetType().Name);
		}
		_ioArmingBlocked = true;
		RgbLog.Evidence("support/lifecycle:io_arm_blocked", "host:io-arm-blocked", "rgb io arm result=blocked discovery_output_resume=denied auto_retry=0", failure: true);
		return false;
	}

	internal bool ArmIoForTeardown()
	{
		if (_powerPauseAttempted)
		{
			return MarkIo(force: true);
		}
		return true;
	}

	private void CheckpointPowerPause(long deadline)
	{
		if (!_powerWorkersParked)
		{
			_powerWorkersParked = true;
			_h.ParkPowerWorkers();
			if (_ioMarked && _h.OffReason == null)
			{
				_powerPauseAttempted = true;
				_h.CheckpointPowerQuiescence((int)Math.Max(0L, deadline - _h.Clock.NowMs));
			}
		}
	}

	private bool ReleasePowerPause()
	{
		if (_powerPauseAttempted && !MarkIo(force: true))
		{
			return false;
		}
		if (!_h.ResumePowerWorkers())
		{
			return false;
		}
		_powerPauseAttempted = false;
		_powerWorkersParked = false;
		return true;
	}

	private void OnArrival(string path, bool arrived, long now)
	{
		if (string.IsNullOrEmpty(path) || !HidPathParse.TryParse(path, out var ids) || !HidPathParse.IsAllowedDevice(ids.Vid, ids.Pid))
		{
			return;
		}
		if (!arrived)
		{
			foreach (RgbHostDevice device in _devices)
			{
				if (device.HidPort != null && string.Equals(device.HidPath, path, StringComparison.OrdinalIgnoreCase))
				{
					device.HidPort.LostWindow = true;
					_removalWindows[path] = now + 2000;
					device.HidPort.MarkLost();
				}
			}
			return;
		}
		bool flag = false;
		foreach (RgbHostDevice device2 in _devices)
		{
			if (device2.HidPort != null && string.Equals(device2.HidPath, path, StringComparison.OrdinalIgnoreCase))
			{
				flag = true;
				device2.HidPort.MarkLost();
			}
		}
		if (_h.OffReason != null || _h.KillHid || (!_h.Configured && !_h.Discovery.Scanned))
		{
			return;
		}
		if (!_bootActive && !_h.LeaseFresh(now))
		{
			if (flag)
			{
				_pendingRevivePaths.Add(path);
			}
		}
		else
		{
			_arrivedPaths.Add(path);
			_arrivalDueAt = now + 2000;
		}
	}

	private void Register(CmdRegister r)
	{
		RgbHostDevice d = r.Device;
		if (_stop || _h.OffReason != null)
		{
			RetireUnregistered(d);
			return;
		}
		int? num = ((r.ReplacesId == null) ? ((int?)null) : RemoveEntry(r.ReplacesId));
		d.Ordinal = num ?? _nextOrdinal++;
		d.EngineWake = Wake;
		d.LifecycleOutputAllowed = (RgbOutput output) => !_h.UsbRecoveryFenced && _h.DirectRouteAllowed(d.Family) && LifecycleAllows(output);
		_h.ObserveAsusDomain(d.Family);
		bool flag;
		switch (_lifecycleState)
		{
		case "waiting-ready":
		case "waiting-devices":
		case "running":
		case "shutting-down":
		case "off":
			flag = true;
			break;
		default:
			flag = false;
			break;
		}
		if (flag)
		{
			RgbScene? scene = _h.Scene;
			if (scene != null && scene.SystemPower)
			{
				d.LifecycleArrivalAtMs = _h.Clock.NowMs;
			}
		}
		d.PointsScene = _h.Scene;
		RgbHostDevice rgbHostDevice = d;
		RgbScene pointsScene = d.PointsScene;
		rgbHostDevice.Points = ((pointsScene != null) ? RgbLedMap.Map(d.Inner, pointsScene, d.Ordinal) : RgbLedMap.Map(d.Inner, d.Ordinal));
		d.Scratch = new Rgb8[Math.Max(1, d.Points.Length)];
		try
		{
			d.Lane.Add(d);
		}
		catch (InvalidOperationException)
		{
			RgbLog.Once("host:dup:" + d.Id, "device " + d.Id + " already registered, second instance closed");
			RetireUnregistered(d);
			return;
		}
		d.Reinit((r.ReplacesId != null) ? RgbReinitReason.Reenumerated : RgbReinitReason.Takeover);
		d.ConflictChecked = _h.ConflictSource == null;
		_devices.Add(d);
		_snapshot = _devices.ToArray();
		RgbFieldLog.Device(d.Inner, r.Extra);
		_h.BumpRevision();
	}

	private void RetireUnregistered(RgbHostDevice device)
	{
		device.Removed = true;
		_retiringRegistrations.TryAdd(device, 0);
		if (!_stop)
		{
			device.Lane.Post(() =>
			{
				device.Close();
				_retiringRegistrations.TryRemove(device, out var _);
			});
		}
	}

	private int? RemoveEntry(string id)
	{
		for (int i = 0; i < _devices.Count; i++)
		{
			RgbHostDevice rgbHostDevice = _devices[i];
			if (string.Equals(rgbHostDevice.Id, id, StringComparison.Ordinal))
			{
				rgbHostDevice.Removed = true;
				rgbHostDevice.Lane.Remove(id);
				_devices.RemoveAt(i);
				_snapshot = _devices.ToArray();
				return rgbHostDevice.Ordinal;
			}
		}
		return null;
	}

	private RgbHostDevice? Find(string id)
	{
		foreach (RgbHostDevice device in _devices)
		{
			if (string.Equals(device.Id, id, StringComparison.Ordinal))
			{
				return device;
			}
		}
		return null;
	}

	private void OnPolicyChange(RgbPolicy p, long now)
	{
		RgbPolicy policy = _policy;
		_policy = p;
		_h.Hold.SetPolicy(p);
		_h.BumpRevision();
		if (policy != RgbPolicy.Animate && p == RgbPolicy.Animate)
		{
			foreach (RgbHostDevice device in _devices)
			{
				device.Reinit(RgbReinitReason.GameEdge);
			}
		}
		if (p != RgbPolicy.HoldNoLease && _pendingRevivePaths.Count > 0)
		{
			_arrivedPaths.UnionWith(_pendingRevivePaths);
			_pendingRevivePaths.Clear();
			_arrivalDueAt = now + 2000;
		}
		_nextConflictScanAt = ((p == RgbPolicy.Animate) ? (now + 30000) : long.MaxValue);
		string text = p switch
		{
			RgbPolicy.HoldGame => "game", 
			RgbPolicy.HoldNoLease => "no_lease", 
			_ => "lease", 
		};
		RgbLog.Info("policy " + RgbWireNames.Policy(policy) + " -> " + RgbWireNames.Policy(p) + " (" + text + ")");
		_h.FieldLog.MaybeStats(now, streaming: false, force: true, _snapshot, _h.Lanes, RgbWireNames.Policy(p));
		_didWork = true;
	}

	private void RunSchedules(long now)
	{
		if (_storageIdentity.Pending && StorageIdentityAllowed && now >= _nextStorageIdentityAt)
		{
			_nextStorageIdentityAt = now + 30000;
			_storageIdentity.Queue();
		}
		if (_bootActive)
		{
			while (_bootNvNext < BootNvDelaysMs.Length && now >= _bootStartMs + BootNvDelaysMs[_bootNvNext])
			{
				if (_bootNvNext == 0 || _h.Discovery.NvBusCount == 0)
				{
					RequestDiscovery(RgbDiscoveryKind.Nv, null, (_bootNvNext == 0) ? _bootInitialGeneration : 0);
				}
				_bootNvNext++;
			}
			if (!_bootSmbusDone && now >= _bootStartMs + 2500)
			{
				RgbDiscovery bootSmbus = _h.Discovery;
				// Settled once a smbus pass is running or has produced a bus verdict,
				// detection is parked on a ram conflict (its own re-arm resumes it),
				// or smbus detection is switched off / consent-gated (the consent
				// flow re-arms it). Otherwise keep retrying: the boot pass used to be
				// one-shot, so a single dropped request (usb-recovery fence, io-arm
				// contention) or a pass that could not open the bus left the RAM
				// route at "pending" forever and the app showed "Searching" with no
				// way out but a full restart.
				if (bootSmbus.Scanning || bootSmbus.SmbusOpenState != null || bootSmbus.SmbusPassComplete || _smbusAwaitConflict || !_h.Consent || _h.KillSmbus)
				{
					_bootSmbusDone = true;
				}
				else if (now >= _bootSmbusRetryAtMs)
				{
					_bootSmbusRetryAtMs = now + 10000;
					RequestDiscovery(RgbDiscoveryKind.Smbus, null);
				}
			}
			if (_bootNvNext >= BootNvDelaysMs.Length && _bootSmbusDone)
			{
				_bootActive = false;
			}
		}
		if (_resumeReapplyAt != long.MaxValue && now >= _resumeReapplyAt)
		{
			_resumeReapplyAt = long.MaxValue;
			_h.Discovery.RequestHidRecovery(HidRecoveryReason.Resume);
			RequestDiscovery(RgbDiscoveryKind.Hid, null);
			_h.BumpRevision();
			_didWork = true;
		}
		if (_removalWindows.Count > 0)
		{
			foreach (KeyValuePair<string, long> item in _removalWindows.Where((KeyValuePair<string, long> kv) => now >= kv.Value).ToList())
			{
				_removalWindows.Remove(item.Key);
				if (_lostWindowEndAt == long.MaxValue)
				{
					SetLostWindow(item.Key, on: false);
				}
			}
		}
		if (_lostWindowEndAt != long.MaxValue && now >= _lostWindowEndAt)
		{
			_lostWindowEndAt = long.MaxValue;
			foreach (RgbHostDevice device in _devices)
			{
				if (device.HidPort != null && (device.HidPath == null || !_removalWindows.ContainsKey(device.HidPath)))
				{
					device.HidPort.LostWindow = false;
				}
			}
			_h.Discovery.RequestHidRecovery(HidRecoveryReason.Resume);
			RequestDiscovery(RgbDiscoveryKind.Hid, null);
		}
		if (_arrivalDueAt != long.MaxValue && now >= _arrivalDueAt)
		{
			_arrivalDueAt = long.MaxValue;
			string[] paths = _arrivedPaths.ToArray();
			_arrivedPaths.Clear();
			RequestDiscovery(RgbDiscoveryKind.Hid, paths);
		}
		if (_deferred != RgbDiscoveryKind.None && now >= _deferredUntilMs)
		{
			RgbDiscoveryKind deferred = _deferred;
			_deferred = RgbDiscoveryKind.None;
			string[] paths2 = null;
			if (_arrivedPaths.Count > 0)
			{
				paths2 = _arrivedPaths.ToArray();
				_arrivedPaths.Clear();
			}
			RequestDiscovery(deferred, paths2);
		}
		if (_policy == RgbPolicy.HoldGame)
		{
			return;
		}
		bool flag = false;
		foreach (RgbHostDevice device2 in _devices)
		{
			if (!device2.ConflictChecked)
			{
				flag = true;
				break;
			}
		}
		bool flag2 = false;
		for (int num = _extraScansAt.Count - 1; num >= 0; num--)
		{
			if (now >= _extraScansAt[num])
			{
				_extraScansAt.RemoveAt(num);
				flag2 = true;
			}
		}
		bool flag3 = _policy == RgbPolicy.Animate && _nextConflictScanAt != long.MaxValue && now >= _nextConflictScanAt;
		if ((_devices.Count > 0 || _smbusAwaitConflict || _h.Discovery.HidAwaitingOwner) && (flag2 | flag3))
		{
			ScanConflicts(now, fresh: true);
		}
		else if (flag)
		{
			ScanConflicts(now, _lastScanMs == long.MaxValue || now - _lastScanMs > 2000);
		}
	}

	private void SetLostWindow(string path, bool on)
	{
		foreach (RgbHostDevice device in _devices)
		{
			if (device.HidPort != null && string.Equals(device.HidPath, path, StringComparison.OrdinalIgnoreCase))
			{
				device.HidPort.LostWindow = on;
			}
		}
	}

	private void ScheduleNext(long now, ref long next)
	{
		if (_storageIdentity.Pending && StorageIdentityAllowed)
		{
			next = Math.Min(next, Math.Max(now + 1, _nextStorageIdentityAt));
		}
		if (_h.Discovery.LianLiSeen && !_suspended)
		{
			next = Math.Min(next, Math.Max(now + 1, _lianLiCheckAt));
		}
		if (_bootActive)
		{
			if (_bootNvNext < BootNvDelaysMs.Length)
			{
				next = Math.Min(next, _bootStartMs + BootNvDelaysMs[_bootNvNext]);
			}
			if (!_bootSmbusDone)
			{
				// wake exactly when the boot smbus arm/retry is due so the first RAM
				// detection attempt is not delayed until some unrelated deadline
				next = Math.Min(next, Math.Max(_bootSmbusRetryAtMs, _bootStartMs + 2500));
			}
		}
		next = Math.Min(next, _resumeReapplyAt);
		next = Math.Min(next, _lostWindowEndAt);
		foreach (long value in _removalWindows.Values)
		{
			next = Math.Min(next, value);
		}
		next = Math.Min(next, _arrivalDueAt);
		if (_deferred != RgbDiscoveryKind.None)
		{
			next = Math.Min(next, Math.Max(now, _deferredUntilMs));
		}
		if (_policy != RgbPolicy.HoldGame)
		{
			foreach (long item in _extraScansAt)
			{
				next = Math.Min(next, item);
			}
			if (_policy == RgbPolicy.Animate)
			{
				next = Math.Min(next, _nextConflictScanAt);
			}
		}
		if (_policy != RgbPolicy.HoldNoLease)
		{
			long num = _h.LeasePolicyExpiresAt();
			if (num > now && num != long.MaxValue)
			{
				next = Math.Min(next, num);
			}
		}
	}

	private void ScanConflicts(long now, bool fresh)
	{
		IRgbConflictSource conflictSource = _h.ConflictSource;
		if (conflictSource == null)
		{
			SetNewHidOwnershipHealth(now, healthy: false, observedNow: false);
			_lianLiScanReason = null;
			{
				foreach (RgbHostDevice device in _devices)
				{
					device.ConflictChecked = true;
				}
				return;
			}
		}
		RgbConflictSnapshot rgbConflictSnapshot = _lastSnap;
		bool flag = false;
		if (fresh || (object)rgbConflictSnapshot == null)
		{
			_lastScanAttemptMs = now;
			try
			{
				rgbConflictSnapshot = conflictSource.Snapshot();
				flag = true;
				_lastSnap = rgbConflictSnapshot;
				_lastScanMs = now;
				_lianLiScanHealthy = true;
				_strictOwnershipHealthy = rgbConflictSnapshot.Complete;
			}
			catch (Exception ex)
			{
				_lianLiScanReason = "scan-failed";
				_lianLiScanHealthy = false;
				_strictOwnershipHealthy = false;
				RgbLog.Once("host:conflict-scan:" + ex.GetType().Name, "conflict scan failed " + ex.GetType().Name);
				rgbConflictSnapshot = _lastSnap;
			}
		}
		_didWork = true;
		if (_policy == RgbPolicy.Animate)
		{
			_nextConflictScanAt = now + 30000;
		}
		bool flag2 = _strictOwnershipHealthy && (rgbConflictSnapshot?.Complete ?? false);
		if (!flag2)
		{
			SetNewHidOwnershipHealth(now, healthy: false, flag);
		}
		if ((object)rgbConflictSnapshot == null)
		{
			foreach (RgbHostDevice device2 in _devices)
			{
				device2.ConflictChecked = true;
			}
			return;
		}
		if (flag || (!fresh && _lianLiScanHealthy))
		{
			HashSet<string> presentSources = new HashSet<string>(RgbConflictTable.PresentFrom(rgbConflictSnapshot.Processes, rgbConflictSnapshot.RunningServices, rgbConflictSnapshot.OpenRgbPort));
			string text = RgbConflictTable.YieldSource("lianli", RgbFamily.LianLiWireless, presentSources)?.Id;
			if (text != _lianLiScanReason)
			{
				_lianLiCheckAt = 0L;
			}
			_lianLiScanReason = text;
		}
		List<RgbConflictDevice> list = new List<RgbConflictDevice>(_devices.Count);
		foreach (RgbHostDevice device3 in _devices)
		{
			list.Add(new RgbConflictDevice(device3.Id, device3.Brand, device3.Family, device3.Groups));
		}
		IReadOnlyList<RgbConflictChange> readOnlyList = _h.Tracker.Update(rgbConflictSnapshot, list, flag);
		long nextReownAt = _h.Tracker.NextReownAt;
		if (nextReownAt != long.MaxValue)
		{
			long item = Math.Max(now + 3000, nextReownAt);
			if (!_extraScansAt.Contains(item))
			{
				_extraScansAt.Add(item);
			}
		}
		bool flag3 = false;
		bool flag4 = false;
		foreach (RgbConflictChange item2 in readOnlyList)
		{
			RgbHostDevice rgbHostDevice = Find(item2.DeviceId);
			if (rgbHostDevice == null)
			{
				continue;
			}
			if (item2.Yielded)
			{
				rgbHostDevice.Yielded = true;
				rgbHostDevice.YieldSource = item2.SourceId;
				continue;
			}
			rgbHostDevice.Yielded = false;
			rgbHostDevice.YieldSource = null;
			rgbHostDevice.Reinit(RgbReinitReason.ReOwn);
			HidPort hidPort = rgbHostDevice.HidPort;
			if (hidPort != null && HidRecoveryBudget.Recoverable(rgbHostDevice.Family, hidPort.Promoted, hidPort.Health, hidPort.TerminalFailure))
			{
				flag4 = true;
			}
			flag3 = true;
			if (rgbHostDevice.Inner is LianLiBusyDevice)
			{
				RequestDiscovery(RgbDiscoveryKind.Hid, null);
			}
		}
		foreach (RgbHostDevice device4 in _devices)
		{
			device4.ConflictChecked = true;
		}
		if (flag2)
		{
			SetNewHidOwnershipHealth(now, healthy: true, flag);
		}
		if (flag3)
		{
			_h.BumpRevision();
		}
		if (flag4)
		{
			_h.Discovery.RequestHidRecovery(HidRecoveryReason.OwnerReturn);
			RequestDiscovery(RgbDiscoveryKind.Hid, null);
		}
		if (_smbusAwaitConflict && !RamConflictPresent(out string _))
		{
			_smbusAwaitConflict = false;
			RgbLog.Info("smbus detection resumes (ram software closed)");
			RequestDiscovery(RgbDiscoveryKind.Smbus, null);
		}
		if (_h.Discovery.HidAwaitingOwner & flag)
		{
			RequestDiscovery(RgbDiscoveryKind.Hid, null);
		}
	}

	private void SetNewHidOwnershipHealth(long now, bool healthy, bool observedNow)
	{
		bool flag = false;
		foreach (RgbHostDevice device in _devices)
		{
			RgbFamily family = device.Family;
			if ((uint)(family - 14) > 1u)
			{
				continue;
			}
			if (!healthy)
			{
				device.OwnershipHold = "ownership_unknown";
				device.StrictOwnerClearAt = long.MaxValue;
				RgbLog.Once("hid:ownership-unknown:" + device.Id, "hid ownership held id=" + device.Id + " reason=ownership_unknown reports=0");
			}
			else
			{
				if (!observedNow || !(device.OwnershipHold == "ownership_unknown"))
				{
					continue;
				}
				if (device.StrictOwnerClearAt == long.MaxValue)
				{
					device.StrictOwnerClearAt = now + 3000;
					if (!_extraScansAt.Contains(device.StrictOwnerClearAt))
					{
						_extraScansAt.Add(device.StrictOwnerClearAt);
					}
				}
				else if (now >= device.StrictOwnerClearAt)
				{
					device.Reinit(RgbReinitReason.ReOwn);
					device.NeedPublish = true;
					device.StrictOwnerClearAt = long.MaxValue;
					device.OwnershipHold = null;
					flag = true;
				}
			}
		}
		if (flag)
		{
			_h.BumpRevision();
		}
	}

	private void UpdateLianLiAccess(long now)
	{
		if (!_h.Discovery.LianLiSeen || _suspended)
		{
			return;
		}
		if (now < _lianLiCheckAt)
		{
			RgbScene? scene = _h.Scene;
			if ((scene == null || scene.On) && !LifecycleWantsOff && _h.OffReason == null && !_h.KillHid)
			{
				return;
			}
		}
		_lianLiCheckAt = now + 1000;
		string text;
		if (_h.OffReason != null || _h.KillHid)
		{
			text = "disabled";
		}
		else
		{
			RgbScene? scene2 = _h.Scene;
			if ((scene2 != null && !scene2.On) || LifecycleWantsOff)
			{
				text = "scene-off";
			}
			else
			{
				if (_lastScanAttemptMs == long.MaxValue || now - _lastScanAttemptMs >= 30000)
				{
					ScanConflicts(now, fresh: true);
				}
				text = _lianLiScanReason;
				try
				{
					Func<bool>? lianLiServicePresent = _h.Deps.LianLiServicePresent;
					if (lianLiServicePresent != null && lianLiServicePresent())
					{
						text = "C11";
					}
				}
				catch (Exception ex)
				{
					text = "service-unknown";
					RgbLog.Once("lianli:service-check:" + ex.GetType().Name, "lianli ownership check failed " + ex.GetType().Name);
				}
			}
		}
		if (text != null)
		{
			_lianLiWasBlocked = true;
			_lianLiQuietSince = long.MaxValue;
		}
		else if (_lianLiWasBlocked)
		{
			if (_lianLiQuietSince == long.MaxValue)
			{
				_lianLiQuietSince = now;
			}
			if (now - _lianLiQuietSince < 3000)
			{
				text = "settling";
			}
			else
			{
				_lianLiWasBlocked = false;
			}
		}
		if (!(text == _lianLiBlockReason))
		{
			_lianLiBlockReason = text;
			_h.Discovery.ReconcileLianLiAccess();
		}
	}

	internal bool RamConflictPresent(out string who)
	{
		who = "";
		IReadOnlyList<string> presentSources;
		try
		{
			presentSources = _h.Tracker.PresentSources;
		}
		catch
		{
			return false;
		}
		foreach (string item in presentSources)
		{
			RgbConflictSourceDef rgbConflictSourceDef = RgbConflictTable.ById(item);
			if ((object)rgbConflictSourceDef != null && !(rgbConflictSourceDef.Id == "C10") && (rgbConflictSourceDef.Families.Count == 0 || rgbConflictSourceDef.Families.Any((RgbFamily f) => (f == RgbFamily.CorsairDram || (uint)(f - 9) <= 1u || (uint)(f - 18) <= 3u) ? true : false)))
			{
				who = rgbConflictSourceDef.BannerName;
				return true;
			}
		}
		return false;
	}

	private void DoSuspend(long now)
	{
		if (_suspended)
		{
			return;
		}
		RgbScene scene = _h.Scene;
		int num = 0;
		int num2 = 0;
		long deadline = now + 1500;
		List<RgbHostDevice> list = null;
		RgbOutput rgbOutput = null;
		foreach (RgbHostDevice device in _devices)
		{
			if (device.Inner is IRgbOwnedSessionRestoration { HasOwnedSession: not false } rgbOwnedSessionRestoration)
			{
				rgbOwnedSessionRestoration.RequestSessionRelease(requested: true);
			}
		}
		if (_h.OffReason == null && _h.Configured && scene != null && scene.SleepOff)
		{
			long revision = _h.BumpRevision();
			rgbOutput = new RgbOutput
			{
				Kind = RgbOutputKind.Off,
				Revision = revision
			};
			list = new List<RgbHostDevice>();
			foreach (RgbHostDevice device2 in _devices)
			{
				if (!device2.Removed && !device2.Yielded && device2.OwnershipHold == null && device2.ConflictChecked && !device2.Caps.ReadOnly && Usable(device2) && (device2.Bus != RgbBusKind.NvI2c || !_h.NvDeferred(now, out var _)))
				{
					device2.LastComposed = rgbOutput;
					device2.NeedPublish = false;
					device2.TakeRetry(device2.RetryAtMs);
					if (device2.Lane.Publish(device2.Id, rgbOutput))
					{
						num++;
						list.Add(device2);
					}
				}
			}
		}
		if (_h.OffReason == null && _h.Configured && (scene == null || !scene.SleepOff))
		{
			RgbHostDevice[] array = _devices.Where((RgbHostDevice d) => d.Inner is IRgbOwnedSessionRestoration { HasOwnedSession: not false } && !d.Removed && !d.Yielded && d.OwnershipHold == null && d.ConflictChecked && Usable(d)).ToArray();
			if (array.Length != 0)
			{
				rgbOutput = new RgbOutput
				{
					Kind = RgbOutputKind.Off,
					Revision = _h.BumpRevision()
				};
				list = new List<RgbHostDevice>();
				RgbHostDevice[] array2 = array;
				foreach (RgbHostDevice rgbHostDevice in array2)
				{
					rgbHostDevice.LastComposed = rgbOutput;
					rgbHostDevice.NeedPublish = false;
					rgbHostDevice.TakeRetry(rgbHostDevice.RetryAtMs);
					if (rgbHostDevice.Lane.Publish(rgbHostDevice.Id, rgbOutput))
					{
						list.Add(rgbHostDevice);
						num++;
					}
				}
			}
		}
		FlushLanes(deadline);
		if (list != null && list.Count > 0 && rgbOutput != null)
		{
			num2 = RetrySuspendOff(list, rgbOutput, deadline);
		}
		foreach (RgbHostLane lane in _h.Lanes)
		{
			lane.Pause();
		}
		_suspended = true;
		CheckpointPowerPause(deadline);
		RgbLog.Info("suspend: off=" + num + ((num2 > 0) ? (" retried=" + num2) : "") + " lanes paused");
	}

	private int RetrySuspendOff(List<RgbHostDevice> targets, RgbOutput off, long deadline, Func<bool>? permitted = null)
	{
		int num = 0;
		for (int i = 0; i < 4; i++)
		{
			long num2 = long.MaxValue;
			foreach (RgbHostDevice target in targets)
			{
				long retryAtMs = target.RetryAtMs;
				if (retryAtMs != long.MinValue)
				{
					num2 = Math.Min(num2, Math.Max(retryAtMs, target.RamDutyReadyAtMs));
				}
			}
			if (num2 == long.MaxValue)
			{
				break;
			}
			if (num2 >= deadline)
			{
				RgbLog.Once("host:suspend-off-late", "suspend: ram off frame rate-limited past the deadline, left as is");
				break;
			}
			long num3 = num2 - _h.Clock.NowMs;
			if (num3 > 0)
			{
				_h.Clock.Sleep((int)num3);
			}
			long nowMs = _h.Clock.NowMs;
			foreach (RgbHostDevice target2 in targets)
			{
				long retryAtMs2 = target2.RetryAtMs;
				if (retryAtMs2 == long.MinValue || Math.Max(retryAtMs2, target2.RamDutyReadyAtMs) > nowMs || target2.Removed || target2.Yielded || !target2.TakeRetry(retryAtMs2))
				{
					continue;
				}
				RgbHostDevice dev = target2;
				int gen = Volatile.Read(in _resumeGen);
				dev.Lane.Post(() =>
				{
					if (Volatile.Read(in _resumeGen) == gen)
					{
						Func<bool>? func = permitted;
						if (func == null || func())
						{
							dev.ApplyInBurst(off);
						}
					}
				});
				num++;
			}
			FlushLanes(deadline);
		}
		return num;
	}

	private void FlushLanes(long deadline)
	{
		if (_h.Threaded)
		{
			foreach (RgbHostLane lane in _h.Lanes)
			{
				int timeoutMs = (int)Math.Max(0L, deadline - _h.Clock.NowMs);
				lane.WaitIdle(timeoutMs);
			}
			return;
		}
		for (int i = 0; i < 10000; i++)
		{
			bool flag = false;
			int num = int.MaxValue;
			foreach (RgbHostLane lane2 in _h.Lanes)
			{
				if (lane2.IsIdle || _h.Clock.NowMs >= deadline)
				{
					continue;
				}
				int? num2 = lane2.TryPumpForPowerFlush();
				if (num2.HasValue)
				{
					int valueOrDefault = num2.GetValueOrDefault();
					if (valueOrDefault == 0)
					{
						flag = true;
					}
					else if (valueOrDefault > 0)
					{
						num = Math.Min(num, valueOrDefault);
					}
				}
			}
			if (!flag)
			{
				if (num == int.MaxValue || _h.Clock.NowMs + num >= deadline)
				{
					break;
				}
				_h.Clock.Sleep(num);
			}
		}
	}

	private void DoResume(long now)
	{
		bool suspended = _suspended;
		bool flag = !suspended && _powerWorkersParked;
		if (flag)
		{
			string lifecycleState = _lifecycleState;
			bool flag2 = ((lifecycleState == "off" || lifecycleState == "shutting-down") ? true : false);
			flag = flag2;
		}
		if (flag || !ReleasePowerPause())
		{
			return;
		}
		Interlocked.Increment(ref _resumeGen);
		_suspended = false;
		if (suspended)
		{
			ResumeLifecycle(now);
		}
		foreach (RgbHostDevice device in _devices)
		{
			if (device.Inner is IRgbOwnedSessionRestoration rgbOwnedSessionRestoration)
			{
				rgbOwnedSessionRestoration.RequestSessionRelease(requested: false);
			}
			device.Reinit(RgbReinitReason.Resume);
			if (device.HidPort != null)
			{
				device.HidPort.LostWindow = true;
			}
		}
		_resumeReapplyAt = now + 3000;
		_lostWindowEndAt = now + 10000;
		if (_policy != RgbPolicy.HoldGame && _h.OffReason == null)
		{
			ScanConflicts(now, fresh: true);
		}
		RgbLog.Info("resume: reinit " + _devices.Count + " device(s), re-apply in " + 3000 + " ms");
	}

	private static bool Usable(RgbHostDevice d)
	{
		DeviceHealthState health = d.Inner.Port.Health;
		if ((uint)health <= 2u)
		{
			return true;
		}
		return false;
	}

	public static int IntervalMs(int fps)
	{
		if (fps > 0)
		{
			return (1000 + fps - 1) / fps;
		}
		return 0;
	}

	public static int RamShare(int n)
	{
		return Math.Clamp(50 / Math.Max(1, n), 5, 25);
	}

	public static int RamPacingMs(int fps)
	{
		return IntervalMs(Math.Max(1, fps)) + ((fps < 30) ? 5 : 0);
	}

	internal static long NextFrameDue(long previousDue, long now, int intervalMs)
	{
		if (previousDue > now)
		{
			return previousDue;
		}
		int num = Math.Max(1, intervalMs);
		ulong num2 = (ulong)(now - previousDue);
		ulong num3 = (ulong)num - num2 % (ulong)num;
		if (now <= (long)(long.MaxValue - num3))
		{
			return now + (long)num3;
		}
		return long.MaxValue;
	}

	public static int LanePaceMs(int intervalMs, RgbDeviceCaps caps)
	{
		return Math.Max(intervalMs * 3 / 4, caps.MinChangeMs);
	}

	private RgbScene PowerScene(RgbScene scene, long now, double t, ref long next)
	{
		bool? powerPrevOn = _powerPrevOn;
		_powerPrevOn = scene.On;
		if (_policy != RgbPolicy.Animate || scene.PowerFx == RgbPowerFx.None)
		{
			_power = null;
		}
		else if (powerPrevOn.HasValue)
		{
			bool valueOrDefault = powerPrevOn == true;
			if (valueOrDefault != scene.On)
			{
				RgbScene? obj = (scene.On ? scene : _powerLit);
				double num = RgbPower.Dur(scene.PowerFx, scene.On);
				if (obj != null && num > 0.0)
				{
					RgbPowerTrans power = _power;
					double num2 = (((object)power != null && now < _powerEndMs) ? power.Progress(t) : 1.0);
					double num3 = t - (1.0 - num2) * num;
					_power = new RgbPowerTrans(scene.PowerFx, num3, num, scene.On);
					_powerEndMs = now + (long)Math.Ceiling((num3 + num - t) * 1000.0);
					_powerEff = null;
				}
			}
		}
		if (scene.On)
		{
			_powerLit = scene;
		}
		if ((object)_power == null || now >= _powerEndMs)
		{
			_power = null;
			_powerEff = null;
			return scene;
		}
		next = Math.Min(next, _powerEndMs);
		RgbScene rgbScene = (_power.On ? scene : _powerLit);
		if (rgbScene == null)
		{
			_power = null;
			return scene;
		}
		if (_powerEff == null || _powerLitUsed != rgbScene)
		{
			_powerLitUsed = rgbScene;
			_powerEff = rgbScene.WithPower(_power);
		}
		return _powerEff;
	}

	private bool Publish(RgbScene userScene, long now, ref long next)
	{
		RgbScene rgbScene = PowerScene(LifecycleScene(userScene, now, ref next), now, (double)(now - _t0Ms) / 1000.0, ref next);
		DateTime utcNow = _h.Clock.UtcNow;
		bool flag = rgbScene.PremiumRenderable(utcNow);
		if (flag)
		{
			long num = (long)(DateTimeOffset.FromUnixTimeSeconds(rgbScene.PremUntilUnix).UtcDateTime - utcNow).TotalMilliseconds;
			next = Math.Min(next, now + Math.Max(1L, num + 1));
		}
		bool? lastPremiumAllowed = _lastPremiumAllowed;
		if (lastPremiumAllowed.HasValue)
		{
			bool valueOrDefault = lastPremiumAllowed == true;
			if (valueOrDefault != flag)
			{
				_h.BumpRevision();
			}
		}
		_lastPremiumAllowed = flag;
		int num2 = ((_policy != RgbPolicy.Animate || _h.SmbusLane.BoostFailed) ? 1 : 30);
		int num3 = 0;
		foreach (RgbHostDevice device in _devices)
		{
			if (!device.Removed && !device.Yielded && device.Inner.Caps.Class == RgbClass.SmbusRam && Usable(device))
			{
				num3++;
			}
		}
		int num4 = RamShare(num3);
		long revision = _h.Revision;
		double t = (double)(now - _t0Ms) / 1000.0;
		bool result = false;
		RgbAudioFeed.Current = RgbAudioFeed.Read();
		foreach (RgbHostDevice device2 in _devices)
		{
			RgbRuntimeGate rgbRuntimeGate = (device2.Removed ? RgbRuntimeGate.Removed : (device2.Yielded ? RgbRuntimeGate.Yielded : ((device2.OwnershipHold != null) ? RgbRuntimeGate.OwnershipHold : ((!device2.ConflictChecked) ? RgbRuntimeGate.ConflictUnchecked : ((!Usable(device2)) ? RgbRuntimeGate.Unusable : ((!_h.DirectRouteAllowed(device2.Family)) ? RgbRuntimeGate.RouteDisabled : RgbRuntimeGate.None))))));
			RgbRuntimeGate rgbRuntimeGate2 = ((rgbRuntimeGate == RgbRuntimeGate.None && device2.Caps.ReadOnly) ? RgbRuntimeGate.ReadOnly : rgbRuntimeGate);
			if (rgbRuntimeGate2 == RgbRuntimeGate.None && device2.Bus == RgbBusKind.NvI2c && _h.NvDeferred(now, out var _))
			{
				rgbRuntimeGate2 = RgbRuntimeGate.NvDeferred;
			}
			device2.RuntimeEvidence.HostGate(rgbRuntimeGate2, now);
			if (rgbRuntimeGate != RgbRuntimeGate.None)
			{
				continue;
			}
			RgbScene rgbScene2 = LifecycleDeviceScene(rgbScene, device2, now, ref next);
			if (device2.PointsScene != rgbScene2)
			{
				bool num5 = RgbScene.ArgbSegmentsChangedDevices(device2.PointsScene, rgbScene2).Contains(device2.Id, StringComparer.Ordinal) || device2.PointsScene?.Opt("strimer", "legacy") != rgbScene2.Opt("strimer", "legacy") || (device2.Id.StartsWith("strimer-wired:", StringComparison.Ordinal) && (device2.PointsScene == null || device2.PointsScene.Opt("strimer", "gpu") != rgbScene2.Opt("strimer", "gpu")));
				device2.PointsScene = rgbScene2;
				if (num5)
				{
					device2.Points = RgbLedMap.Map(device2.Inner, rgbScene2, device2.Ordinal);
					if (device2.Scratch.Length != Math.Max(1, device2.Points.Length))
					{
						device2.Scratch = new Rgb8[Math.Max(1, device2.Points.Length)];
					}
					device2.LastComposed = null;
					device2.NeedPublish = true;
				}
			}
			if (!device2.PlanValid || device2.PlanScene != rgbScene2 || device2.PlanPolicy != _policy || device2.PlanRamFps != num2 || device2.PlanRamShare != num4 || device2.PlanPremium != flag)
			{
				device2.Plan = RgbResolver.Resolve(rgbScene2, device2.Inner, _policy, flag, num2);
				device2.PlanValid = true;
				device2.PlanScene = rgbScene2;
				device2.PlanPolicy = _policy;
				device2.PlanRamFps = num2;
				device2.PlanRamShare = num4;
				device2.PlanPremium = flag;
				device2.PlanLogPending = true;
				if (device2.Plan != null)
				{
					device2.IntervalMs = (device2.Plan.Streaming ? IntervalMs(device2.Plan.Fps) : 0);
					if (device2.Inner.Caps.Class == RgbClass.SmbusRam)
					{
						RgbDeviceCaps caps = device2.Inner.Caps;
						int num6 = RamPacingMs((caps.StreamMaxFps > 0) ? Math.Min(num2, caps.StreamMaxFps) : num2);
						if (device2.Plan.Streaming)
						{
							device2.IntervalMs = num6;
						}
						device2.RamDutyPct = num4;
						device2.Lane.SetPacing(device2.Id, num6, num4);
					}
					else
					{
						device2.Lane.SetPacing(device2.Id, LanePaceMs(device2.IntervalMs, device2.Inner.Caps), device2.Plan.DutyPct);
					}
					device2.NextFrameMs = now;
				}
			}
			RgbFieldLog.MaybePlan(device2, now);
		}
		int num7 = PrepareRamCohort(rgbScene, now, revision, out var due, out var nextFrame);
		int num8 = 0;
		bool flag2 = false;
		foreach (RgbHostDevice device3 in _devices)
		{
			if (device3.Removed || device3.Yielded || device3.OwnershipHold != null || !device3.ConflictChecked || !Usable(device3) || !_h.DirectRouteAllowed(device3.Family))
			{
				continue;
			}
			RgbScene planScene = device3.PlanScene;
			RgbDevicePlan plan = device3.Plan;
			if (plan == null)
			{
				device3.RuntimeEvidence.HostGate(RgbRuntimeGate.ReadOnly, now);
				continue;
			}
			bool flag3 = false;
			for (int i = 0; i < num7; i++)
			{
				if (_ramCohort[i] == device3)
				{
					flag3 = true;
					break;
				}
			}
			bool num9 = (flag3 ? due : (!plan.Streaming || now >= device3.NextFrameMs || device3.LastComposed == null || device3.LastComposed.Revision != revision));
			if (plan.Streaming)
			{
				result = true;
			}
			if (num9)
			{
				long nowUs = _h.Clock.NowUs;
				RgbOutput rgbOutput = RgbRenderer.Compose(plan, planScene, device3.Points, t, flag, device3.Scratch, device3.LastComposed, revision);
				if (rgbOutput != device3.LastComposed)
				{
					device3.LastComposed = rgbOutput.Published(++_frameSequence, 0L, -1L, Math.Max(0L, _h.Clock.NowUs - nowUs));
					device3.NeedPublish = true;
				}
				if (plan.Streaming)
				{
					device3.NextFrameMs = (flag3 ? nextFrame : NextFrameDue(device3.NextFrameMs, now, device3.IntervalMs));
				}
			}
			if (plan.Streaming)
			{
				next = Math.Min(next, device3.NextFrameMs);
			}
			int num10 = MaintenanceInterval(device3.Inner.Caps, _policy);
			if (num10 > 0 && device3.LastComposed != null)
			{
				if (now >= device3.NextKeepAliveMs)
				{
					device3.NeedPublish = true;
					device3.NextKeepAliveMs = now + num10;
				}
				next = Math.Min(next, device3.NextKeepAliveMs);
			}
			if (device3.TakeRepublish())
			{
				device3.NeedPublish = true;
			}
			long refreshAtMs = device3.RefreshAtMs;
			if (refreshAtMs != long.MinValue)
			{
				if (_policy != RgbPolicy.Animate)
				{
					device3.TakeRefresh(refreshAtMs);
				}
				else if (now >= refreshAtMs)
				{
					if (device3.TakeRefresh(refreshAtMs))
					{
						device3.NeedPublish = true;
					}
				}
				else
				{
					next = Math.Min(next, refreshAtMs);
				}
			}
			long retryAtMs = device3.RetryAtMs;
			if (retryAtMs != long.MinValue)
			{
				if (now >= retryAtMs)
				{
					if (device3.TakeRetry(retryAtMs))
					{
						device3.NeedPublish = true;
					}
				}
				else
				{
					next = Math.Min(next, retryAtMs);
				}
			}
			if ((!device3.NeedPublish && !(flag3 & due)) || device3.LastComposed == null)
			{
				continue;
			}
			long untilMs2;
			if (flag3)
			{
				flag2 |= device3.NeedPublish;
				_ramPublications[num8++] = new RgbLanePublication(device3.Id, device3.LastComposed);
			}
			else if (device3.Bus == RgbBusKind.NvI2c && _h.NvDeferred(now, out untilMs2))
			{
				device3.RuntimeEvidence.HostGate(RgbRuntimeGate.NvDeferred, now);
				if (untilMs2 != long.MaxValue)
				{
					next = Math.Min(next, untilMs2);
				}
			}
			else
			{
				if (device3.Lane.Publish(device3.Id, device3.LastComposed))
				{
					_didWork = true;
				}
				device3.NeedPublish = false;
			}
		}
		if (num8 > 0)
		{
			RgbHostLane lane = _ramCohort[0].Lane;
			if (flag2 && num8 >= 2 && lane.PublishBatch(_ramPublications.AsSpan(0, num8)))
			{
				_didWork = true;
			}
			else if (flag2)
			{
				for (int j = 0; j < num8; j++)
				{
					if (lane.Publish(_ramPublications[j].DeviceId, _ramPublications[j].Output))
					{
						_didWork = true;
					}
				}
			}
			for (int k = 0; k < num7; k++)
			{
				_ramCohort[k].NeedPublish = false;
			}
			Array.Clear(_ramPublications, 0, num8);
		}
		Array.Clear(_ramCohort, 0, num7);
		return result;
	}

	private int PrepareRamCohort(RgbScene scene, long now, long revision, out bool due, out long nextFrame)
	{
		due = false;
		nextFrame = long.MaxValue;
		if (_policy != RgbPolicy.Animate || (object)scene.Power != null)
		{
			return 0;
		}
		if (_ramCohort.Length < _devices.Count)
		{
			_ramCohort = new RgbHostDevice[_devices.Count];
			_ramPublications = new RgbLanePublication[_devices.Count];
		}
		int num = 0;
		int num2 = 0;
		RgbHostLane rgbHostLane = null;
		int num3 = 1;
		foreach (RgbHostDevice device in _devices)
		{
			if (!RamCohortEligible(device, scene))
			{
				continue;
			}
			int num4 = 0;
			foreach (RgbHostDevice device2 in _devices)
			{
				if (RamCohortEligible(device2, scene) && device2.IntervalMs == device.IntervalMs && device2.Lane == device.Lane)
				{
					num4++;
				}
			}
			if (num4 > num3 || (num4 == num3 && device.IntervalMs < num2))
			{
				num3 = num4;
				num2 = device.IntervalMs;
				rgbHostLane = device.Lane;
			}
		}
		if (rgbHostLane == null)
		{
			return 0;
		}
		foreach (RgbHostDevice device3 in _devices)
		{
			if (RamCohortEligible(device3, scene) && device3.IntervalMs == num2 && device3.Lane == rgbHostLane)
			{
				_ramCohort[num++] = device3;
				nextFrame = Math.Min(nextFrame, device3.NextFrameMs);
				due |= now >= device3.NextFrameMs || device3.LastComposed == null || device3.LastComposed.Revision != revision || device3.NeedPublish || (device3.RetryAtMs != long.MinValue && now >= device3.RetryAtMs);
			}
		}
		if (num < 2)
		{
			Array.Clear(_ramCohort, 0, num);
			return 0;
		}
		nextFrame = NextFrameDue(nextFrame, now, num2);
		return num;
	}

	private static bool RamCohortEligible(RgbHostDevice d, RgbScene scene)
	{
		if (!d.Removed && !d.Yielded && d.OwnershipHold == null && d.ConflictChecked && Usable(d) && !d.Lane.Lane.IsFaulted(d.Id) && d.Inner.Caps.Class == RgbClass.SmbusRam && d.Bus == RgbBusKind.Smbus)
		{
			RgbDevicePlan plan = d.Plan;
			if (plan != null && plan.Streaming && plan.Kind == RgbOutputKind.Frame)
			{
				return d.PlanScene == scene;
			}
		}
		return false;
	}

	internal static int MaintenanceInterval(RgbDeviceCaps caps, RgbPolicy policy)
	{
		if (policy != RgbPolicy.Animate || caps.ReadOnly || caps.KeepAliveMs <= 0)
		{
			return 0;
		}
		return Math.Max(1000, caps.KeepAliveMs);
	}

	internal void CloseAll()
	{
		object result;
		while (_cmds.TryDequeue(out result))
		{
			if (result is CmdRegister cmdRegister)
			{
				cmdRegister.Device.Removed = true;
				cmdRegister.Device.Close();
			}
			else if (result is CmdPower { Done: { } done })
			{
				done.Set();
			}
		}
		foreach (RgbHostDevice key in _retiringRegistrations.Keys)
		{
			key.Close();
		}
		_retiringRegistrations.Clear();
		foreach (RgbHostDevice device in _devices)
		{
			device.RestoreBeforeClose();
			device.Removed = true;
			device.Close();
		}
		_devices.Clear();
		_snapshot = Array.Empty<RgbHostDevice>();
	}

	internal void EnqueueUsbRecovery(RgbHostDevice target)
	{
		Enqueue(new CmdUsbRecovery(target));
	}

	private void RecoverUsb(RgbHostDevice target)
	{
		long seq = _h.UsbRecovery.Sequence;
		List<IDisposable> list = new List<IDisposable>();
		string error = null;
		bool detached = false;
		try
		{
			_h.SetUsbRecovery(new RgbUsbRecoveryOutcome(seq, "quiescing"));
			foreach (RgbHostLane lane in _h.Lanes)
			{
				lane.ParkForUsbRecovery();
			}
			long num = Environment.TickCount64 + 1000;
			HashSet<RgbHostLane> seen = new HashSet<RgbHostLane>();
			foreach (RgbHostLane lane2 in _h.Lanes)
			{
				IDisposable disposable = lane2.TryEnterUsbRecoveryQuiescence((int)Math.Max(0L, num - Environment.TickCount64));
				if (disposable == null)
				{
					error = "worker_busy";
					return;
				}
				list.Add(disposable);
				seen.Add(lane2);
			}
			foreach (RgbHostLane item in _h.Lanes.Where((RgbHostLane l) => !seen.Contains(l)))
			{
				item.ParkForUsbRecovery();
				IDisposable disposable2 = item.TryEnterUsbRecoveryQuiescence(0);
				if (disposable2 == null)
				{
					error = "worker_busy";
					return;
				}
				list.Add(disposable2);
			}
			IDisposable disposable3 = _h.TryEnterAuxiliaryQuiescence((int)Math.Max(0L, num - Environment.TickCount64));
			if (disposable3 == null)
			{
				error = "auxiliary_io_busy";
				return;
			}
			list.Add(disposable3);
			if (!_h.UsbRecoveryPermitted() || !_h.IsCurrentUsbRecoveryTarget(target))
			{
				error = "admission_changed";
			}
			else
			{
				if (!_h.UsbRecoveryOwnerClear(out error))
				{
					return;
				}
				if (!MarkIo(force: true))
				{
					error = "recovery_unavailable";
					return;
				}
				IRgbUsbRecoveryBackend rgbUsbRecoveryBackend = _h.Deps.UsbRecoveryFactory?.Invoke();
				if (rgbUsbRecoveryBackend == null)
				{
					error = "usb_recovery_unsupported";
					return;
				}
				UsbRecoveryResult usbRecoveryResult = rgbUsbRecoveryBackend.Recover(target.HidPort.Info, _h.UsbRecoveryPermitted, () =>
				{
					if (!_h.UsbRecoveryOwnerClear(out string error2))
					{
						return error2;
					}
					if (!_h.CommitUsbRecoveryAttempt(out string error3))
					{
						return error3;
					}
					_h.SetUsbRecovery(new RgbUsbRecoveryOutcome(seq, "cycling"));
					_h.Discovery.DetachUsbRecovery(target);
					RemoveEntry(target.Id);
					target.Close();
					detached = true;
					return (string?)null;
				});
				RgbLog.Evidence("support/lifecycle:usb_recovery_native", "usb-recovery:native:" + seq, "usb recovery native seq=" + seq + " cycle_attempted=" + (usbRecoveryResult.Attempted ? 1 : 0) + " completed=" + (usbRecoveryResult.Completed ? 1 : 0) + " win32=" + usbRecoveryResult.Win32 + " error=" + (usbRecoveryResult.Error ?? "none") + " detached=" + (int)(detached ? 1 : 0) + " physical_output=not_verified", !usbRecoveryResult.Completed);
				if (!usbRecoveryResult.Completed)
				{
					error = usbRecoveryResult.Error ?? "usb_cycle_failed";
					return;
				}
				if (!usbRecoveryResult.Attempted || !detached)
				{
					error = "cycle_not_dispatched";
					return;
				}
				if (!_h.UsbRecoveryPermitted())
				{
					error = "admission_changed";
					return;
				}
				_h.SetUsbRecovery(new RgbUsbRecoveryOutcome(seq, "rediscovering"));
				RgbHostDevice rgbHostDevice = _h.Discovery.ReidentifyUsbRecovery(target, out error);
				if (rgbHostDevice != null)
				{
					_h.NoteUsbRecoveryPath(rgbHostDevice.HidPath);
					Register(new CmdRegister(rgbHostDevice, null, "explicit_usb_recovery=1 identity=validated physical_output=not_verified"));
					_h.SetUsbRecovery(new RgbUsbRecoveryOutcome(seq, "rediscovered"));
					RgbLog.Info("usb recovery seq=" + seq + " identity=validated frame_replay=queued physical_output=not_verified");
				}
			}
		}
		catch (Exception ex)
		{
			error = "rgb_internal";
			int num2 = ((ex is Win32Exception ex2) ? ex2.NativeErrorCode : 0);
			RgbLog.Info("usb recovery seq=" + seq + " exception=" + ex.GetType().Name + " hr=" + ex.HResult.ToString("X8") + " win32=" + num2);
		}
		finally
		{
			if (error != null)
			{
				_h.SetUsbRecovery(new RgbUsbRecoveryOutcome(seq, "failed", error));
			}
			for (int num3 = list.Count - 1; num3 >= 0; num3--)
			{
				list[num3].Dispose();
			}
			_h.FinishUsbRecoveryFence();
		}
	}

	internal RgbScene LifecycleStatusScene(RgbScene desired)
	{
		RgbScene rgbScene;
		if (desired.SystemPower)
		{
			if (LifecycleWantsOff)
			{
				return desired.WithOn(on: false);
			}
			rgbScene = Volatile.Read(in _powerEff);
			if (rgbScene == null)
			{
				return desired;
			}
		}
		else
		{
			rgbScene = desired;
		}
		return rgbScene;
	}

	internal bool LifecycleAllows(RgbOutput output)
	{
		if (LifecycleWantsOff)
		{
			return output.Kind == RgbOutputKind.Off;
		}
		return true;
	}

	internal void EnqueueLifecycle(int value)
	{
		Enqueue(new CmdLifecycle(value, Immediate: false));
	}

	internal void ShutdownFromService()
	{
		_h.CancelUsbRecoveryForPower();
		RgbScene? scene = _h.Scene;
		if (scene != null && scene.SystemPower && !_stop)
		{
			if (!_h.Threaded)
			{
				BeginLifecycle(new CmdLifecycle(2, Immediate: true), _h.Clock.NowMs);
				return;
			}
			ManualResetEventSlim manualResetEventSlim = new ManualResetEventSlim();
			Enqueue(new CmdLifecycle(2, Immediate: true, manualResetEventSlim));
			manualResetEventSlim.Wait(2000);
		}
	}

	private void PrepareLifecycle(RgbScene? scene, long now)
	{
		if (scene == null || !scene.SystemPower)
		{
			if (_lifecycleState != "disabled")
			{
				_lifecycleState = "disabled";
				_lifecycleDone = false;
				_power = null;
				Interlocked.Increment(ref _lifecycleGeneration);
				_h.BumpRevision();
			}
		}
		else if (_lifecycleState == "disabled")
		{
			_lifecycleState = (_appReady ? "waiting-devices" : "waiting-ready");
			_lifecycleStartedAt = now;
			_lifecycleReadyDeadline = now + 45000;
			_lifecycleDone = false;
			_power = null;
			_powerPrevOn = false;
			if (!_bootActive && !_h.Discovery.Scanned)
			{
				BeginBoot(now);
			}
			_h.BumpRevision();
			RgbLog.Info("lifecycle: startup dark; waiting for app-ready and discovery; deadline_ms=" + 45000);
		}
	}

	private void BeginLifecycle(CmdLifecycle command, long now)
	{
		try
		{
			if (command.Value == 1)
			{
				_appReady = true;
			}
			PrepareLifecycle(_h.Scene, now);
			RgbScene? scene = _h.Scene;
			if (scene == null || !scene.SystemPower)
			{
				return;
			}
			if (command.Value == 1)
			{
				if (_lifecycleState == "waiting-ready")
				{
					_lifecycleState = "waiting-devices";
				}
			}
			else if (command.Value == 3)
			{
				string lifecycleState = _lifecycleState;
				bool flag = ((lifecycleState == "off" || lifecycleState == "shutting-down") ? true : false);
				if (flag && (!_powerWorkersParked || (!_suspended && ReleasePowerPause())))
				{
					Interlocked.Increment(ref _lifecycleGeneration);
					if (_lifecycleState == "off")
					{
						_power = null;
					}
					_lifecycleState = "starting";
					_lifecycleDone = false;
					_powerPrevOn = false;
					_h.BumpRevision();
					RgbLog.Info("lifecycle: shutdown cancelled; desired scene preserved");
				}
			}
			else
			{
				if (command.Value != 2 || _lifecycleState == "off")
				{
					return;
				}
				if (command.Immediate)
				{
					FinishShutdown(now, 1500);
				}
				else if (!(_lifecycleState == "shutting-down"))
				{
					bool lifecycleWantsOff = LifecycleWantsOff;
					_lifecycleState = "shutting-down";
					_lifecycleDone = false;
					RgbScene scene2 = _h.Scene;
					ref RgbScene? powerLit = ref _powerLit;
					RgbScene? rgbScene;
					if (lifecycleWantsOff)
					{
						rgbScene = null;
					}
					else
					{
						rgbScene = (scene2.On ? scene2 : _powerLit);
					}
					powerLit = rgbScene;
					_powerPrevOn = !lifecycleWantsOff && scene2.On;
					if (lifecycleWantsOff)
					{
						_power = null;
					}
					double num = ((!lifecycleWantsOff && _h.ComputePolicy(now) == RgbPolicy.Animate && scene2.On) ? RgbPower.Dur(scene2.PowerFx, on: false) : 0.0);
					_lifecycleShutdownAt = now + (long)Math.Ceiling(num * 1000.0) + ((num > 0.0) ? 100 : 0);
					_h.BumpRevision();
					RgbLog.Info("lifecycle: shutdown accepted; transient_off=true animation_ms=" + (long)(num * 1000.0));
				}
			}
		}
		finally
		{
			command.Done?.Set();
		}
	}

	private RgbScene DarkScene(RgbScene scene)
	{
		if (_lifecycleDarkSource != scene)
		{
			_lifecycleDarkSource = scene;
			_lifecycleDark = scene.WithOn(on: false);
		}
		return _lifecycleDark;
	}

	private void ResumeLifecycle(long now)
	{
		RgbScene? scene = _h.Scene;
		bool flag = scene == null || !scene.SystemPower;
		if (!flag)
		{
			string lifecycleState = _lifecycleState;
			bool flag2 = ((lifecycleState == "off" || lifecycleState == "shutting-down") ? true : false);
			flag = !flag2;
		}
		if (!flag)
		{
			string lifecycleState2 = _lifecycleState;
			Interlocked.Increment(ref _lifecycleGeneration);
			_lifecycleState = "waiting-ready";
			_lifecycleDone = false;
			_appReady = false;
			_lifecycleStartedAt = now;
			_lifecycleReadyDeadline = now + 45000;
			_lifecycleShutdownAt = 0L;
			_power = null;
			_powerEff = null;
			_powerLitUsed = null;
			_powerPrevOn = false;
			_powerEndMs = 0L;
			_h.BumpRevision();
			RgbLog.Info("lifecycle: resumed after shutdown; previous=" + lifecycleState2 + " state=waiting-ready fresh_app_ready_required=true desired_scene_preserved=true reapply_ms=" + 3000);
		}
	}

	private RgbScene LifecycleScene(RgbScene scene, long now, ref long next)
	{
		PrepareLifecycle(scene, now);
		string lifecycleState = _lifecycleState;
		if ((lifecycleState == "waiting-ready" || lifecycleState == "waiting-devices") ? true : false)
		{
			if (!_appReady || (!BootInitialPassesComplete && now < _lifecycleReadyDeadline))
			{
				if (_appReady)
				{
					next = Math.Min(next, Math.Min(_lifecycleReadyDeadline, now + 250));
				}
				return DarkScene(scene);
			}
			_lifecycleState = "starting";
			_powerPrevOn = false;
			_power = null;
			_h.BumpRevision();
			RgbLog.Info("lifecycle: startup ready; initial_discovery_complete=" + BootInitialPassesComplete + " background_discovery=" + _h.Discovery.Scanning + " boot_retries_pending=" + _bootActive + " waited_ms=" + Math.Max(0L, now - _lifecycleStartedAt) + " deadline_reached=" + (now >= _lifecycleReadyDeadline));
		}
		if (_lifecycleState == "starting")
		{
			_lifecycleState = "running";
			return scene;
		}
		if (_lifecycleState == "shutting-down")
		{
			if (now >= _lifecycleShutdownAt)
			{
				FinishShutdown(now, 800);
			}
			else
			{
				next = Math.Min(next, _lifecycleShutdownAt);
			}
			return DarkScene(scene);
		}
		if (!(_lifecycleState == "off"))
		{
			return scene;
		}
		return DarkScene(scene);
	}

	// App-exit flush (called from RgbHost.Stop after the engine loop has stopped
	// and before the lanes are torn down): writes a literal OFF frame to every
	// controllable device, re-drives dropped, held and duty-paced writes via
	// RetrySuspendOff (direct lane posts, no engine loop needed), and verifies
	// each device's LastOffOutcome. With the loop stopped nothing republishes an
	// older scene against these writes, so the off state is the final state. A
	// Completed* outcome is the only per-write confirmation this stack provides -
	// per-LED hardware read-back does not exist - so false means "not every
	// device confirmed a clean off within the budget"; never a success claim.
	internal bool FinalizeExitOff(int budgetMs)
	{
		long now = _h.Clock.NowMs;
		long revision = _h.BumpRevision();
		RgbOutput off = new RgbOutput
		{
			Kind = RgbOutputKind.Off,
			Revision = revision
		};
		List<RgbHostDevice> list = new List<RgbHostDevice>();
		int generation = Interlocked.Increment(ref _exitFlushGen);
		foreach (RgbHostDevice device in _devices)
		{
			string text;
			if (device.Removed)
			{
				text = "removed";
			}
			else
			{
				text = (device.Yielded ? "yielded" : (device.OwnershipHold ?? ((!device.ConflictChecked) ? "conflict-unchecked" : (device.Caps.ReadOnly ? "read-only" : ((!Usable(device)) ? "unavailable" : null)))));
			}
			if (text == null && device.Bus == RgbBusKind.NvI2c && _h.NvDeferred(now, out var _))
			{
				text = "gpu-busy";
			}
			if (text != null || _h.OffReason != null || _suspended)
			{
				RgbLog.Info("exit: final_off id=" + device.Id + " result=skipped reason=" + (text ?? _h.OffReason ?? "suspended"));
				continue;
			}
			device.Lane.Publish(device.Id, off);
			RgbHostDevice dev = device;
			device.Lane.Post(delegate
			{
				if (Volatile.Read(in _exitFlushGen) == generation)
				{
					dev.ApplyInBurst(off);
				}
			});
			list.Add(device);
		}
		long deadline = now + Math.Clamp(budgetMs, 0, 4000);
		FlushLanes(deadline);
		RetrySuspendOff(list, off, deadline, () => Volatile.Read(in _exitFlushGen) == generation);
		int confirmed = 0;
		foreach (RgbHostDevice item in list)
		{
			bool flag = Interlocked.Read(in item.LastOffRevision) == revision;
			RgbFrameOutcome rgbFrameOutcome = (flag ? item.LastOffOutcome : RgbFrameOutcome.Unknown);
			bool flag2 = rgbFrameOutcome == RgbFrameOutcome.CompletedChanged || rgbFrameOutcome == RgbFrameOutcome.CompletedUnchanged;
			if (flag2)
			{
				confirmed++;
			}
			RgbLog.Info("exit: final_off id=" + item.Id + " revision=" + revision + " result=" + (flag ? item.LastOffOutcome.ToString() : "deadline") + " persistence=volatile");
		}
		RgbLog.Info("exit: final_off attempts complete; devices=" + list.Count + " confirmed=" + confirmed + " physical_state=unverified");
		return confirmed == list.Count;
	}

	private void FinishShutdown(long now, int budgetMs)
	{
		_lifecycleState = "off";
		_power = null;
		_powerPrevOn = false;
		int generation = Interlocked.Increment(ref _lifecycleGeneration);
		long num = _h.BumpRevision();
		RgbOutput output = new RgbOutput
		{
			Kind = RgbOutputKind.Off,
			Revision = num
		};
		List<RgbHostDevice> list = new List<RgbHostDevice>();
		foreach (RgbHostDevice device2 in _devices)
		{
			string text;
			if (device2.Removed)
			{
				text = "removed";
			}
			else
			{
				text = (device2.Yielded ? "yielded" : (device2.OwnershipHold ?? ((!device2.ConflictChecked) ? "conflict-unchecked" : (device2.Caps.ReadOnly ? "read-only" : ((!Usable(device2)) ? "unavailable" : null)))));
			}
			if (text == null && device2.Bus == RgbBusKind.NvI2c && _h.NvDeferred(now, out var _))
			{
				text = "gpu-busy";
			}
			if (text != null || _h.OffReason != null || _suspended)
			{
				RgbLog.Info("lifecycle: final_off id=" + device2.Id + " result=skipped reason=" + (text ?? _h.OffReason ?? "suspended"));
				continue;
			}
			list.Add(device2);
			RgbHostDevice device = device2;
			device2.Lane.Publish(device2.Id, output);
			device2.Lane.Post(() =>
			{
				if (Volatile.Read(in _lifecycleGeneration) == generation && _lifecycleState == "off")
				{
					device.ApplyInBurst(output);
				}
			});
		}
		long deadline = now + Math.Clamp(budgetMs, 0, 1500);
		FlushLanes(deadline);
		RetrySuspendOff(list, output, deadline, () => Volatile.Read(in _lifecycleGeneration) == generation && _lifecycleState == "off");
		foreach (RgbHostDevice item in list)
		{
			RgbLog.Info("lifecycle: final_off id=" + item.Id + " revision=" + num + " result=" + ((Interlocked.Read(in item.LastOffRevision) == num) ? item.LastOffOutcome.ToString() : "deadline") + " persistence=volatile");
		}
		_lifecycleDone = true;
		CheckpointPowerPause(deadline);
		RgbLog.Info("lifecycle: final_off attempts complete; devices=" + list.Count + " physical_state=unverified");
	}

	private RgbScene LifecycleDeviceScene(RgbScene scene, RgbHostDevice device, long now, ref long next)
	{
		if (_lifecycleState == "shutting-down" && device.LifecycleArrivalAtMs != long.MinValue && device.LifecycleArrivalFadeAtMs == long.MinValue)
		{
			return DarkScene(scene);
		}
		if (_lifecycleState != "running" || device.LifecycleArrivalAtMs == long.MinValue)
		{
			return scene;
		}
		bool flag = Interlocked.Read(in device.LastOffRevision) == 0;
		if (!flag)
		{
			RgbFrameOutcome lastOffOutcome = device.LastOffOutcome;
			bool flag2 = (uint)(lastOffOutcome - 3) <= 3u;
			flag = flag2;
		}
		if (flag)
		{
			next = Math.Min(next, now + 100);
			return DarkScene(scene);
		}
		if (device.LifecycleArrivalFadeAtMs == long.MinValue)
		{
			device.LifecycleArrivalFadeAtMs = now;
			RgbLog.Info("lifecycle: late_start id=" + device.Id + " dark_result=" + device.LastOffOutcome.ToString() + " persistence=volatile");
		}
		double num = ((_policy == RgbPolicy.Animate && scene.On) ? RgbPower.Dur(scene.PowerFx, on: true) : 0.0);
		long num2 = device.LifecycleArrivalFadeAtMs + (long)Math.Ceiling(num * 1000.0);
		if (now >= num2)
		{
			device.LifecycleArrivalAtMs = long.MinValue;
			device.LifecycleArrivalScene = null;
			return scene;
		}
		next = Math.Min(next, num2);
		if (device.LifecycleArrivalSource != scene)
		{
			device.LifecycleArrivalSource = scene;
			device.LifecycleArrivalScene = scene.WithPower(new RgbPowerTrans(scene.PowerFx, (double)(device.LifecycleArrivalFadeAtMs - _t0Ms) / 1000.0, num, On: true));
		}
		return device.LifecycleArrivalScene;
	}
}
