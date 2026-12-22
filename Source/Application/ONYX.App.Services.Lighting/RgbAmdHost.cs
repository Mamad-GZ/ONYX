using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using ONYX.Rgb;
using ONYX.Rgb.Drivers;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services.Lighting;

public sealed class RgbAmdHost : IDisposable
{
	public sealed class Options
	{
		public Func<IGpuI2cBackend?> BackendFactory { get; init; } = () => (IGpuI2cBackend?)null;


		public Func<bool> Eligible { get; init; } = () => false;


		public Func<bool> GpuBusy { get; init; } = () => false;


		public Func<bool> FanCommandActive { get; init; } = () => false;


		public IRgbClock Clock { get; init; } = SystemRgbClock.Instance;


		public bool Inline { get; init; }
	}

	private sealed class Dev
	{
		public readonly IRgbDevice Device;

		public readonly RgbLedPoint[] Points;

		public readonly Rgb8[] Scratch;

		public RgbOutput? Last;

		public bool Yielded;

		public string? YieldSource;

		public Dev(IRgbDevice device, RgbLedPoint[] points)
		{
			Device = device;
			Points = points;
			Scratch = new Rgb8[Math.Max(1, points.Length)];
		}
	}

	private sealed record Inputs(RgbScene Scene, bool InGame, IReadOnlySet<string> Sources, long EpochMs = 0L, bool ActualGame = false, string SapphireSource = "preserve")
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eTF());
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ci());
			if (PrintMembers(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool PrintMembers(StringBuilder builder)
		{
			RuntimeHelpers.EnsureSufficientExecutionStack();
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Exl());
			builder.Append(Scene);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ExP());
			builder.Append(InGame.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GQm());
			builder.Append(Sources);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GQN());
			builder.Append(EpochMs.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GQn());
			builder.Append(ActualGame.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ExT());
			builder.Append((object?)SapphireSource);
			return true;
		}
	}

	private enum WriteEvent
	{
		NotDetected,
		GpuBusy,
		InGame,
		FanCommand,
		Processed,
		FrameDropped
	}

	public const int ResumeSettleMs = 3000;

	public const int RecoveryCooldownMs = 60000;

	public const int MaxRecoveries = 3;

	public const int FanQuietMs = 500;

	public const int FanRetryMs = 250;

	public const int FanMaxHoldMs = 10000;

	private const long NotHeld = long.MinValue;

	private const long NoRetry = long.MinValue;

	private AmdCycleBackend? _cycleBackend;

	private bool _cycleStopped;

	private long _cycleEpoch;

	private long _cycleOriginMs;

	private long _cycleDue;

	private long _cycleResumeUntil;

	private bool _cycleFrame;

	private long _cycleFrames;

	private long _cycleMaxFrameMs;

	private long _cycleReportAt;

	private RgbAudio _audio;

	private long _audioAt = -4611686018427387904L;

	private readonly Options _o;

	private readonly object _sync = new object();

	private readonly BlockingCollection<Action>? _queue;

	private readonly Thread? _worker;

	private readonly HoldGate _hold = new HoldGate();

	private readonly RgbLane _lane;

	private readonly List<Dev> _devs = new List<Dev>();

	private readonly List<GuardedGpuI2c> _buses = new List<GuardedGpuI2c>();

	private readonly Dictionary<string, RgbAmdDeviceView> _failedCandidates = new Dictionary<string, RgbAmdDeviceView>(StringComparer.Ordinal);

	private bool _recoverableIdentityFailure;

	private bool _automaticRecoveryUsed;

	private bool _recoveryPending;

	private bool _writeRequested;

	private int _recoveries;

	private long _lastRecoveryMs = -4611686018427387904L;

	private long _recoveryDueMs;

	private IGpuI2cBackend? _backend;

	private Inputs _in = new Inputs(RgbScene.Default, InGame: false, new HashSet<string>(StringComparer.Ordinal), 0L, ActualGame: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EWl());

	private IReadOnlyList<RgbAmdDeviceView> _views = Array.Empty<RgbAmdDeviceView>();

	private RgbAmdWriteReason _pending;

	private bool _detectPending;

	private bool _detected;

	private bool _scanning;

	private bool _scanned;

	private bool _recreated;

	private bool _disposed;

	private volatile bool _systemPowerWaiting;

	private volatile bool _systemShuttingDown;

	private long _rev;

	private long _fanHeldSinceMs = long.MinValue;

	private bool _fanRetryArmed;

	private bool _dropRetryArmed;

	private bool _resumeCheck;

	private int _publishes;

	private readonly long[] _writeEvents = new long[6];

	private long _writeLogAt = long.MinValue;

	private long _writeWaitSince = long.MinValue;

	private bool _writeReleaseLogged;

	private int _recoveryWaitLogged;

	private readonly List<(long Due, Action Job)> _timers = new List<(long, Action)>();

	private volatile bool _otherAsusDomain;

	private volatile bool _auraDomainHeld;

	public IReadOnlyList<RgbAmdDeviceView> Views
	{
		get
		{
			lock (_sync)
			{
				return _views;
			}
		}
	}

	internal bool OtherAsusDomain => _otherAsusDomain;

	public bool Scanning
	{
		get
		{
			lock (_sync)
			{
				return _scanning;
			}
		}
	}

	public bool Scanned
	{
		get
		{
			lock (_sync)
			{
				return _scanned;
			}
		}
	}

	public bool Detected
	{
		get
		{
			lock (_sync)
			{
				return _detected;
			}
		}
	}

	internal int Publishes
	{
		get
		{
			lock (_sync)
			{
				return _publishes;
			}
		}
	}

	private bool IsDisposed
	{
		get
		{
			lock (_sync)
			{
				return _disposed;
			}
		}
	}

	public event Action? Changed;

	internal void SetAudio(RgbAudio audio)
	{
		lock (_sync)
		{
			_audio = audio;
			_audioAt = _o.Clock.NowMs;
		}
	}

	public RgbAmdHost(Options options)
	{
		_o = options ?? throw new ArgumentNullException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EWM());
		_lane = new RgbLane(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dx(), _o.Clock);
		if (!_o.Inline)
		{
			_queue = new BlockingCollection<Action>();
			_worker = new Thread(WorkerLoop)
			{
				IsBackground = true,
				Priority = ThreadPriority.BelowNormal,
				Name = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EWm()
			};
			_worker.SetApartmentState(ApartmentState.MTA);
			_worker.Start();
		}
	}

	public void SetInputs(RgbScene scene, bool inGame, IReadOnlyCollection<string>? conflictSources, long epochMs = 0L, bool actualGame = false, string sapphireSource = "preserve", bool auraDomainHeld = false)
	{
		HashSet<string> sources = new HashSet<string>((IEnumerable<string>)(((object)conflictSources) ?? ((object)Array.Empty<string>())), StringComparer.Ordinal);
		string text = ((sapphireSource == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EWN() || ((sapphireSource == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dfg()) ? true : false)) ? sapphireSource : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EWl());
		bool sourceChanged;
		lock (_sync)
		{
			sourceChanged = _in.SapphireSource != text;
			_auraDomainHeld = auraDomainHeld;
			_in = new Inputs(scene, inGame, sources, epochMs, actualGame, text);
		}
		Post(delegate
		{
			RefreshYields();
			if (sourceChanged && _writeRequested)
			{
				WriteJob(RgbAmdWriteReason.ReOwn);
			}
		});
	}

	public void Detect()
	{
		Post(DetectJob);
	}

	public void Rescan()
	{
		Post(delegate
		{
			if (!_detected)
			{
				DetectJob();
			}
			else
			{
				RequestRecovery(manual: true);
			}
		});
	}

	public void RequestWrite(RgbAmdWriteReason why)
	{
		Post(delegate
		{
			WriteJob(why);
		});
	}

	public void OnResume()
	{
		Interlocked.Exchange(ref _cycleResumeUntil, _o.Clock.NowMs + 3000);
		Post(ResumeJob, 3000);
	}

	public void Pulse()
	{
		if (_queue == null)
		{
			RunDueTimers();
		}
		Post(RecoveryJob);
		bool flag;
		lock (_sync)
		{
			flag = _pending != 0 || _detectPending;
		}
		if (flag)
		{
			Post(PulseJob);
		}
		Post(ExternalSourcePulse);
		if (_queue == null)
		{
			SafeRun(CycleTick);
		}
	}

	private void ExternalSourcePulse()
	{
		Inputs inp;
		lock (_sync)
		{
			if (!_writeRequested || !_detected || _disposed || _systemShuttingDown || _systemPowerWaiting || _recoveryPending || _pending != 0)
			{
				return;
			}
			inp = _in;
		}
		if (!inp.ActualGame && !inp.InGame && _o.Clock.NowMs >= Interlocked.Read(ref _cycleResumeUntil) && _o.Eligible() && !_o.GpuBusy() && !_o.FanCommandActive() && _devs.Any(delegate(Dev d)
		{
			bool flag = !d.Yielded && d.Device is SapphireGpuDevice sapphireGpuDevice && sapphireGpuDevice.ResolveControlSource(inp.SapphireSource) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EWN() && sapphireGpuDevice.ExternalRefreshDue;
			if (flag)
			{
				flag = (uint)(d.Device.Port.Health - 1) <= 1u;
			}
			return flag;
		}))
		{
			WriteJob(RgbAmdWriteReason.SourceRefresh);
		}
	}

	public void WaitForSystemStartup()
	{
		lock (_sync)
		{
			_systemPowerWaiting = true;
		}
	}

	public void CompleteSystemStartup()
	{
		lock (_sync)
		{
			if (_disposed || _systemShuttingDown)
			{
				return;
			}
			_systemPowerWaiting = false;
		}
		RequestWrite(RgbAmdWriteReason.AppStart);
	}

	public Task BeginSystemShutdown(DateTime deadlineUtc)
	{
		TaskCompletionSource done = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
		lock (_sync)
		{
			if (_disposed || _systemShuttingDown)
			{
				return Task.CompletedTask;
			}
			_systemShuttingDown = true;
			_systemPowerWaiting = false;
			_pending = RgbAmdWriteReason.None;
			_writeRequested = false;
			_timers.Clear();
		}
		Post(delegate
		{
			try
			{
				Inputs @in;
				lock (_sync)
				{
					@in = _in;
				}
				if (_systemShuttingDown && !_disposed && !(DateTime.UtcNow >= deadlineUtc))
				{
					if (!_detected || !_o.Eligible() || @in.ActualGame || @in.InGame || _o.GpuBusy() || _o.FanCommandActive())
					{
						RgbLog.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GQO());
					}
					else
					{
						_hold.SetPolicy(RgbPolicy.Animate);
						_rev++;
						foreach (Dev dev in _devs)
						{
							if (!_systemShuttingDown || DateTime.UtcNow >= deadlineUtc)
							{
								break;
							}
							bool flag = dev.Yielded || dev.Device.Caps.ReadOnly || _lane.IsFaulted(dev.Device.Id);
							if (!flag)
							{
								flag = (uint)(dev.Device.Port.Health - 1) > 1u;
							}
							if (!flag)
							{
								RgbOutput rgbOutput = new RgbOutput
								{
									Kind = RgbOutputKind.Off,
									Revision = _rev
								};
								if (_lane.Publish(dev.Device.Id, rgbOutput))
								{
									dev.Last = rgbOutput;
								}
							}
						}
						for (int i = 0; i < 64; i++)
						{
							if (!_systemShuttingDown)
							{
								break;
							}
							if (!(DateTime.UtcNow < deadlineUtc))
							{
								break;
							}
							if (_o.GpuBusy())
							{
								break;
							}
							if (_o.FanCommandActive())
							{
								break;
							}
							int num = _lane.Pump();
							if (num < 0)
							{
								break;
							}
							if (num > 0)
							{
								int num2 = Math.Max(0, (int)(deadlineUtc - DateTime.UtcNow).TotalMilliseconds);
								if (num2 <= 0)
								{
									break;
								}
								_o.Clock.Sleep(Math.Min(Math.Min(num, 50), num2));
							}
						}
						RgbLog.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GQo() + _lane.HasPending + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GQP());
					}
				}
			}
			finally
			{
				done.TrySetResult();
			}
		});
		return done.Task;
	}

	public void CancelSystemShutdown()
	{
		lock (_sync)
		{
			if (_disposed || !_systemShuttingDown)
			{
				return;
			}
			_systemShuttingDown = false;
		}
		RequestWrite(RgbAmdWriteReason.AppStart);
	}

	public void Dispose()
	{
		lock (_sync)
		{
			if (_disposed)
			{
				return;
			}
			_disposed = true;
		}
		if (_queue == null)
		{
			lock (_sync)
			{
				_timers.Clear();
			}
			DisposeTransport();
			_lane.Dispose();
			return;
		}
		try
		{
			_queue.Add(delegate
			{
				DisposeTransport();
				_lane.Dispose();
			});
			_queue.CompleteAdding();
		}
		catch (InvalidOperationException)
		{
		}
		_worker?.Join(2000);
	}

	private void Post(Action job, int delayMs = 0)
	{
		if (_queue == null)
		{
			if (IsDisposed)
			{
				return;
			}
			if (delayMs > 0)
			{
				lock (_sync)
				{
					_timers.Add((_o.Clock.NowMs + delayMs, job));
					return;
				}
			}
			SafeRun(job);
		}
		else if (delayMs > 0)
		{
			Task.Delay(delayMs).ContinueWith(delegate
			{
				TryEnqueue(job);
			}, TaskScheduler.Default);
		}
		else
		{
			TryEnqueue(job);
		}
	}

	private void TryEnqueue(Action job)
	{
		try
		{
			if (!IsDisposed)
			{
				_queue.Add(job);
			}
		}
		catch (InvalidOperationException)
		{
		}
	}

	private void RunDueTimers()
	{
		while (true)
		{
			Action action = null;
			lock (_sync)
			{
				long nowMs = _o.Clock.NowMs;
				int num = -1;
				for (int i = 0; i < _timers.Count; i++)
				{
					if (_timers[i].Due <= nowMs && (num < 0 || _timers[i].Due < _timers[num].Due))
					{
						num = i;
					}
				}
				if (num >= 0)
				{
					action = _timers[num].Job;
					_timers.RemoveAt(num);
				}
			}
			if (action != null)
			{
				if (!IsDisposed)
				{
					SafeRun(action);
				}
				continue;
			}
			break;
		}
	}

	private void WorkerLoop()
	{
		try
		{
			while (!_queue.IsCompleted)
			{
				int millisecondsTimeout = ((!CycleWanted()) ? (-1) : (CycleAllowed() ? AmdCycleSync.WaitMs(_o.Clock.NowMs, _cycleDue) : 250));
				if (_queue.TryTake(out var item, millisecondsTimeout))
				{
					SafeRun(item);
				}
				if (!IsDisposed)
				{
					SafeRun(CycleTick);
				}
			}
		}
		catch (Exception ex)
		{
			RgbLog.Once(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EWn(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EWO() + ex.GetType().Name);
		}
	}

	private void SafeRun(Action job)
	{
		try
		{
			job();
		}
		catch (Exception ex)
		{
			RgbLog.Once(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EWo() + ex.GetType().Name, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EWP() + ex.GetType().Name);
		}
	}

	private void PulseJob()
	{
		bool detectPending;
		RgbAmdWriteReason pending;
		lock (_sync)
		{
			detectPending = _detectPending;
			pending = _pending;
		}
		if (detectPending)
		{
			DetectJob();
		}
		if (pending != 0)
		{
			WriteJob(pending);
		}
	}

	private void DetectJob()
	{
		Inputs @in;
		lock (_sync)
		{
			if (_detected || _disposed || _systemShuttingDown)
			{
				return;
			}
			@in = _in;
		}
		if (!_o.Eligible())
		{
			lock (_sync)
			{
				_detected = true;
				_scanned = true;
				_detectPending = false;
			}
			Raise();
			return;
		}
		if (_o.GpuBusy() || @in.InGame)
		{
			lock (_sync)
			{
				_detectPending = true;
				_fanHeldSinceMs = long.MinValue;
				return;
			}
		}
		if (FanHolds())
		{
			lock (_sync)
			{
				_detectPending = true;
			}
			ArmFanRetry();
			return;
		}
		lock (_sync)
		{
			_detectPending = false;
			_scanning = true;
		}
		Raise();
		try
		{
			RunDetection();
		}
		finally
		{
			lock (_sync)
			{
				_detected = true;
				_scanning = false;
				_scanned = true;
			}
			RefreshYields();
		}
		RequestRecovery(manual: false);
		RgbAmdWriteReason pending;
		lock (_sync)
		{
			pending = _pending;
		}
		if (pending != 0)
		{
			WriteJob(pending);
		}
	}

	private void RunDetection()
	{
		_failedCandidates.Clear();
		_recoverableIdentityFailure = false;
		_hold.SetPolicy(RgbPolicy.Animate);
		IGpuI2cBackend gpuI2cBackend = _o.BackendFactory();
		if (gpuI2cBackend == null)
		{
			RgbLog.Once(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EWp(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EWQ());
			return;
		}
		_cycleBackend = new AmdCycleBackend(gpuI2cBackend, _o.Clock, CycleAllowed, () => _cycleStopped);
		gpuI2cBackend = (_backend = _cycleBackend);
		IReadOnlyList<GpuBusInfo> readOnlyList;
		try
		{
			readOnlyList = gpuI2cBackend.Enumerate();
		}
		catch (Exception ex)
		{
			RgbLog.Once(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EWq(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EWR() + ex.GetType().Name);
			return;
		}
		RgbDriverContext ctx = new RgbDriverContext
		{
			Clock = _o.Clock,
			Host = RgbHostKind.App,
			Hold = _hold
		};
		foreach (GpuBusInfo item in readOnlyList)
		{
			if (item.Key.Type != GpuBusType.Amd)
			{
				continue;
			}
			GuardedGpuI2c guardedGpuI2c = new GuardedGpuI2c(gpuI2cBackend, item, _hold, _o.Clock);
			_buses.Add(guardedGpuI2c);
			IReadOnlyList<GpuAllowRow> readOnlyList2 = GpuAllowlist.For(item.Quad, GpuBusType.Amd);
			if (readOnlyList2.Count == 0)
			{
				RgbLog.Once(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EWr() + item.Quad, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EWS() + item.Quad.ToString().ToLowerInvariant() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EWs() + item.Key.BusNumber + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EWT());
				continue;
			}
			foreach (GpuAllowRow item2 in readOnlyList2)
			{
				if (_recoveries > 0)
				{
					SapphireGpuFamily.AllowRecovery(item2, item.Key);
				}
				IRgbDevice rgbDevice = TryCandidate(guardedGpuI2c, item, item2, ctx);
				if (rgbDevice != null)
				{
					try
					{
						_lane.Add(rgbDevice);
						_lane.SetPacing(rgbDevice.Id, 200);
					}
					catch (InvalidOperationException)
					{
						break;
					}
					lock (_sync)
					{
						_devs.Add(new Dev(rgbDevice, RgbLedMap.Map(rgbDevice)));
					}
					_failedCandidates.Remove(rgbDevice.Id);
					RgbLog.Once(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EWr() + rgbDevice.Id, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EWS() + rgbDevice.FieldLine);
					break;
				}
			}
		}
	}

	private IRgbDevice? TryCandidate(GuardedGpuI2c g, GpuBusInfo bus, GpuAllowRow row, RgbDriverContext ctx)
	{
		IGpuFamily gpuFamily = null;
		foreach (IGpuFamily item in RgbFamilyRegistry.Gpu)
		{
			if (item.Handles(row))
			{
				gpuFamily = item;
				break;
			}
		}
		if (gpuFamily == null)
		{
			return null;
		}
		if (RgbRamRoute.IsOtherAsusFamily(gpuFamily.Family))
		{
			_otherAsusDomain = true;
			if (_auraDomainHeld)
			{
				return null;
			}
		}
		try
		{
			GpuIdentityChannel ch = g.ForCandidate(row);
			if (!gpuFamily.Identify(ch, row, ctx, out object facts))
			{
				string text = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EQ() + bus.Quad.ToString().ToLowerInvariant() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CU() + bus.Key.BusNumber;
				_failedCandidates[text] = new RgbAmdDeviceView(text, (row.Name.Length > 0) ? row.Name : row.Family.ToString(), RgbWireNames.BrandOf(row.Family), row.Family, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dQ(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.HT(), MultiLed: false, null);
				if ((facts is SapphireGpuRejection { Reason: var reason } && (reason == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EWt() || reason == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EWU())) ? true : false)
				{
					_recoverableIdentityFailure = true;
				}
				RgbLog.Once(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EWu() + row.Quad.ToString() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CU() + row.Addr7, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EWS() + row.Quad.ToString().ToLowerInvariant() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ES() + row.Addr7.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ER()) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET() + row.Family.ToString() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EWV());
				return null;
			}
			if (!BindParts(facts, out RgbDeviceCaps caps, out GpuRegisterPolicy policy))
			{
				RgbLog.Once(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EWv() + row.Family, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EWS() + row.Family.ToString() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EWW());
				return null;
			}
			string deviceId = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EQ() + bus.Quad.ToString().ToLowerInvariant() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CU() + bus.Key.BusNumber;
			GpuI2cTarget target = g.Bind(ch, deviceId, caps, policy);
			return gpuFamily.Bind(target, row, facts, ctx);
		}
		catch (InvalidOperationException ex)
		{
			RgbLog.Once(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EWw() + row.Quad.ToString() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CU() + row.Addr7, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EWX() + ex.Message);
			return null;
		}
	}

	internal static bool BindParts(object? facts, out RgbDeviceCaps caps, out GpuRegisterPolicy? policy)
	{
		if (!(facts is AsusGpuBindFacts asusGpuBindFacts))
		{
			if (!(facts is GigabyteGpuFacts gigabyteGpuFacts))
			{
				if (!(facts is MsiGpuFacts msiGpuFacts))
				{
					if (facts is SapphireGpuFacts sapphireGpuFacts)
					{
						caps = sapphireGpuFacts.Caps;
						policy = sapphireGpuFacts.Policy;
						return true;
					}
					caps = null;
					policy = null;
					return false;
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

	private void RefreshYields()
	{
		Inputs @in;
		lock (_sync)
		{
			@in = _in;
		}
		List<Dev> reown = new List<Dev>();
		lock (_sync)
		{
			foreach (Dev dev in _devs)
			{
				RgbConflictSourceDef rgbConflictSourceDef = RgbConflictTable.YieldSource(dev.Device.Brand, dev.Device.Family, @in.Sources);
				bool yielded = dev.Yielded;
				dev.Yielded = (object)rgbConflictSourceDef != null;
				dev.YieldSource = rgbConflictSourceDef?.BannerName;
				if (yielded && !dev.Yielded)
				{
					reown.Add(dev);
				}
				if (!yielded && dev.Yielded)
				{
					RgbLog.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EWS() + dev.Device.Id + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EWx() + rgbConflictSourceDef.BannerName);
				}
			}
		}
		RebuildViews();
		if (reown.Count > 0)
		{
			Interlocked.Exchange(ref _cycleResumeUntil, _o.Clock.NowMs + 3000);
			Post(delegate
			{
				List<Dev> list = new List<Dev>();
				lock (_sync)
				{
					foreach (Dev item in reown)
					{
						if (!item.Yielded && _devs.Contains(item))
						{
							list.Add(item);
						}
					}
				}
				if (list.Count != 0)
				{
					foreach (Dev item2 in list)
					{
						item2.Device.Reinit(RgbReinitReason.ReOwn);
						item2.Last = null;
					}
					WriteJob(RgbAmdWriteReason.ReOwn);
				}
			}, 3000);
		}
		Raise();
	}

	private void WriteJob(RgbAmdWriteReason why)
	{
		_writeRequested = true;
		Inputs inp;
		bool detected;
		lock (_sync)
		{
			if (_disposed || _systemShuttingDown)
			{
				return;
			}
			inp = _in;
			detected = _detected;
		}
		if (_systemPowerWaiting)
		{
			Defer();
			return;
		}
		if (!detected)
		{
			Defer();
			ResetFanHold();
			NoteWriteEvent(why, WriteEvent.NotDetected);
			return;
		}
		if (_o.GpuBusy())
		{
			Defer();
			ResetFanHold();
			NoteWriteEvent(why, WriteEvent.GpuBusy);
			return;
		}
		if (inp.InGame && why != RgbAmdWriteReason.UserChange)
		{
			Defer();
			ResetFanHold();
			NoteWriteEvent(why, WriteEvent.InGame);
			return;
		}
		if (why == RgbAmdWriteReason.SourceRefresh && inp.ActualGame)
		{
			Defer();
			ResetFanHold();
			NoteWriteEvent(why, WriteEvent.InGame);
			return;
		}
		if (_devs.Any((Dev d) => d.Device is SapphireGpuDevice sapphireGpuDevice && (sapphireGpuDevice.ResolveControlSource(inp.SapphireSource) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EWN() || sapphireGpuDevice.ControlSource == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EWN())) && _o.FanCommandActive())
		{
			Defer();
			ResetFanHold();
			NoteWriteEvent(why, WriteEvent.FanCommand);
			return;
		}
		if (FanHolds())
		{
			Defer();
			ArmFanRetry();
			NoteWriteEvent(why, WriteEvent.FanCommand);
			return;
		}
		lock (_sync)
		{
			_pending = RgbAmdWriteReason.None;
		}
		int publishes = _publishes;
		long num = WriteNow(inp, why == RgbAmdWriteReason.SourceRefresh);
		NoteWriteEvent(why, (num == long.MinValue) ? WriteEvent.Processed : WriteEvent.FrameDropped, _publishes - publishes, num);
		if (!CheckResumeWrite(num != long.MinValue))
		{
			if (num != long.MinValue)
			{
				ArmDropRetry(why, num);
			}
			RequestRecovery(manual: false);
		}
		void Defer()
		{
			lock (_sync)
			{
				if (_pending == RgbAmdWriteReason.None || why == RgbAmdWriteReason.UserChange)
				{
					_pending = why;
				}
			}
		}
	}

	private void NoteWriteEvent(RgbAmdWriteReason why, WriteEvent what, int published = 0, long retryAt = long.MinValue)
	{
		long nowMs = _o.Clock.NowMs;
		bool num = (uint)what <= 3u;
		if (num && _writeWaitSince == long.MinValue)
		{
			_writeWaitSince = nowMs;
		}
		long num2 = ((_writeWaitSince == long.MinValue) ? 0 : Math.Max(0L, nowMs - _writeWaitSince));
		bool flag = !num && _writeWaitSince != long.MinValue;
		if (!num)
		{
			_writeWaitSince = long.MinValue;
		}
		_writeEvents[(int)what]++;
		bool flag2 = _writeLogAt == long.MinValue || nowMs - _writeLogAt >= 60000;
		if (flag2 || (flag && !_writeReleaseLogged))
		{
			if (flag2)
			{
				_writeReleaseLogged = false;
			}
			if (flag)
			{
				_writeReleaseLogged = true;
			}
			RgbLog.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EWY() + why.ToString() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EWy() + what.ToString() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EWZ() + num2 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EWz() + _writeEvents[0] + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EwA() + _writeEvents[1] + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ewa() + _writeEvents[2] + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EwB() + _writeEvents[3] + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ewb() + _writeEvents[4] + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EwC() + _writeEvents[5] + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ewc() + published + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EwD() + ((retryAt == long.MinValue) ? 0 : Math.Max(0L, retryAt - nowMs)) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ewd() + _devs.Count + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EwE() + _devs.Count((Dev d) => d.Yielded) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cCh() + _devs.Count((Dev d) => d.Device.Port.Health == DeviceHealthState.Active) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bAP() + _devs.Count((Dev d) => d.Device.Port.Health == DeviceHealthState.Disabled) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ewe());
			_writeLogAt = nowMs;
			Array.Clear(_writeEvents);
		}
	}

	private bool NeedsRecovery()
	{
		if (!_recoverableIdentityFailure)
		{
			return _devs.Any((Dev d) => (!_cycleStopped || !AmdCycleSync.Supports(d.Device)) && (d.Device.Port.Health == DeviceHealthState.Disabled || _lane.IsFaulted(d.Device.Id)));
		}
		return true;
	}

	private bool CycleWanted()
	{
		lock (_sync)
		{
			return !_disposed && !_systemShuttingDown && !_systemPowerWaiting && !_cycleStopped && _in.EpochMs > 0 && AmdCycleSync.SceneEligible(_in.Scene, true) && _devs.Any(delegate(Dev d)
			{
				bool flag = !d.Yielded && AmdCycleSync.Supports(d.Device);
				if (flag)
				{
					flag = (uint)(d.Device.Port.Health - 1) <= 1u;
				}
				return flag;
			});
		}
	}

	private bool CycleAllowed()
	{
		Inputs @in;
		lock (_sync)
		{
			if (_disposed || _systemShuttingDown || _systemPowerWaiting || _cycleStopped)
			{
				return false;
			}
			@in = _in;
		}
		if (@in.EpochMs > 0 && !@in.InGame && !@in.ActualGame && _o.Clock.NowMs >= Interlocked.Read(ref _cycleResumeUntil) && _o.Eligible() && !_o.GpuBusy() && !_o.FanCommandActive() && AmdCycleSync.SceneEligible(@in.Scene, true))
		{
			return !RgbConflictTable.Yields(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.La(), RgbFamily.MsiGpu, @in.Sources);
		}
		return false;
	}

	private RgbDevicePlan? PlanFor(Inputs inp, IRgbDevice dev, RgbPolicy policy)
	{
		if (!_cycleStopped && inp.EpochMs > 0 && !inp.ActualGame && !inp.InGame && AmdCycleSync.Supports(dev) && AmdCycleSync.SceneEligible(inp.Scene, true))
		{
			return AmdCycleSync.PlanFor(inp.Scene, true);
		}
		return RgbResolver.Resolve(inp.Scene, dev, policy, true);
	}

	private void CycleTick()
	{
		if (!CycleWanted() || _o.Clock.NowMs < _cycleDue || !CycleAllowed())
		{
			return;
		}
		Inputs @in;
		lock (_sync)
		{
			@in = _in;
		}
		_cycleFrame = true;
		try
		{
			WriteNow(@in);
		}
		finally
		{
			_cycleFrame = false;
		}
	}

	private void RequestRecovery(bool manual)
	{
		if (_disposed || _recoveryPending || !NeedsRecovery() || _recoveries >= 3)
		{
			return;
		}
		long nowMs = _o.Clock.NowMs;
		if ((!manual || nowMs - _lastRecoveryMs >= 60000) && (manual || !_automaticRecoveryUsed))
		{
			if (!manual)
			{
				_automaticRecoveryUsed = true;
			}
			_recoveryPending = true;
			_recoveryWaitLogged = 0;
			_recoveryDueMs = nowMs + 3000;
			RgbLog.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EwF() + (manual ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.pr() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.SC()) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cUd() + (_recoveries + 1) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ewf() + 3000 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EwG() + (_recoverableIdentityFailure ? 1 : 0));
			Post(RecoveryJob, 3000);
		}
	}

	private void RecoveryJob()
	{
		if (_disposed || _systemShuttingDown || !_recoveryPending || _o.Clock.NowMs < _recoveryDueMs)
		{
			return;
		}
		if (!_o.Eligible())
		{
			_recoveryPending = false;
			return;
		}
		Inputs inp;
		lock (_sync)
		{
			inp = _in;
		}
		if (inp.InGame)
		{
			NoteRecoveryWait(1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ewg());
			return;
		}
		if (_o.GpuBusy())
		{
			NoteRecoveryWait(2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EwH());
			return;
		}
		if (_o.FanCommandActive())
		{
			NoteRecoveryWait(4, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ewh());
			return;
		}
		if (_devs.Any((Dev d) => RgbConflictTable.Yields(d.Device.Brand, d.Device.Family, inp.Sources)) || _failedCandidates.Values.Any((RgbAmdDeviceView d) => RgbConflictTable.Yields(d.Brand, d.Family, inp.Sources)))
		{
			NoteRecoveryWait(8, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EwI());
			return;
		}
		_recoveryPending = false;
		if (NeedsRecovery() && _recoveries < 3)
		{
			bool writeRequested = _writeRequested;
			_recoveries++;
			_lastRecoveryMs = _o.Clock.NowMs;
			RgbLog.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ewi() + _recoveries + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL() + 3 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
			DisposeTransport();
			lock (_sync)
			{
				_detected = false;
				_scanned = false;
			}
			DetectJob();
			if (writeRequested)
			{
				WriteJob(RgbAmdWriteReason.AppStart);
			}
			RgbLog.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EwJ() + _recoveries + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ewj() + (_detected ? 1 : 0) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ewd() + _devs.Count + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cCh() + _devs.Count((Dev d) => d.Device.Port.Health == DeviceHealthState.Active) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EwK() + (NeedsRecovery() ? 1 : 0) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ewk() + (writeRequested ? 1 : 0) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EwL());
		}
	}

	private void NoteRecoveryWait(int bit, string reason)
	{
		if ((_recoveryWaitLogged & bit) == 0)
		{
			_recoveryWaitLogged |= bit;
			RgbLog.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ewl() + (_recoveries + 1) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.em() + reason);
		}
	}

	private long WriteNow(Inputs inp, bool sourceRefreshOnly = false)
	{
		if (_systemShuttingDown || _systemPowerWaiting)
		{
			return long.MinValue;
		}
		List<Dev> list;
		lock (_sync)
		{
			list = _devs.ToList();
			RgbAudioFeed.Current = ((_o.Clock.NowMs - _audioAt <= 400) ? _audio : RgbAudio.Silent);
		}
		if (list.Count == 0)
		{
			return long.MinValue;
		}
		RgbPolicy policy = (inp.InGame ? RgbPolicy.HoldGame : RgbPolicy.Animate);
		_hold.SetPolicy(policy);
		_rev++;
		foreach (Dev item in list)
		{
			if (_systemShuttingDown || _systemPowerWaiting)
			{
				break;
			}
			if (item.Yielded)
			{
				continue;
			}
			if (item.Device is SapphireGpuDevice sapphireGpuDevice)
			{
				if (sapphireGpuDevice.SetControlSource(inp.SapphireSource))
				{
					item.Last = null;
				}
				if (sourceRefreshOnly && !sapphireGpuDevice.ExternalRefreshDue)
				{
					continue;
				}
				if (sapphireGpuDevice.ExternalRefreshDue)
				{
					item.Last = null;
				}
			}
			else if (sourceRefreshOnly)
			{
				continue;
			}
			if (_cycleStopped && AmdCycleSync.Supports(item.Device))
			{
				continue;
			}
			RgbDevicePlan rgbDevicePlan = PlanFor(inp, item.Device, policy);
			if (rgbDevicePlan == null || (_cycleFrame && !rgbDevicePlan.Streaming) || (rgbDevicePlan.Streaming && (!CycleAllowed() || _o.Clock.NowMs < _cycleDue)))
			{
				continue;
			}
			if (rgbDevicePlan.Streaming && _cycleEpoch != inp.EpochMs)
			{
				_cycleEpoch = inp.EpochMs;
				_cycleOriginMs = _o.Clock.NowMs - (new DateTimeOffset(_o.Clock.UtcNow).ToUnixTimeMilliseconds() - inp.EpochMs);
				RgbLog.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EwM() + inp.EpochMs);
			}
			double t = (rgbDevicePlan.Streaming ? Math.Max(0.0, (double)(_o.Clock.NowMs - _cycleOriginMs) / 1000.0) : 3.1);
			RgbOutput rgbOutput = RgbRenderer.Compose(rgbDevicePlan, inp.Scene, item.Points, t, true, item.Scratch, item.Last, item.Last?.Revision ?? long.MinValue);
			if (item.Last != null && rgbOutput == item.Last)
			{
				continue;
			}
			RgbOutput rgbOutput2 = new RgbOutput
			{
				Kind = rgbOutput.Kind,
				Frame = rgbOutput.Frame,
				Streaming = rgbDevicePlan.Streaming,
				Hw = rgbOutput.Hw,
				Revision = _rev,
				Prem = rgbOutput.Prem
			};
			if (_lane.Publish(item.Device.Id, rgbOutput2))
			{
				item.Last = rgbOutput2;
				lock (_sync)
				{
					_publishes++;
				}
			}
		}
		if (_systemShuttingDown || _systemPowerWaiting)
		{
			return long.MinValue;
		}
		bool flag = CycleWanted() && list.Any((Dev d) => d.Last?.Streaming ?? false);
		long nowMs = _o.Clock.NowMs;
		long num = _cycleBackend?.Calls ?? 0;
		if (_cycleBackend != null)
		{
			_cycleBackend.Streaming = flag;
		}
		try
		{
			PumpLane();
		}
		finally
		{
			if (_cycleBackend != null)
			{
				_cycleBackend.Streaming = false;
			}
		}
		if (flag)
		{
			_cycleDue = AmdCycleSync.NextDue(nowMs, _o.Clock.NowMs);
			_cycleStopped |= _cycleBackend?.Stopped ?? false;
			if ((_cycleBackend?.Calls ?? 0) > num)
			{
				_cycleFrames++;
				_cycleMaxFrameMs = Math.Max(_cycleMaxFrameMs, _o.Clock.NowMs - nowMs);
				if (_cycleReportAt == 0L)
				{
					_cycleReportAt = _o.Clock.NowMs + 60000;
				}
				else if (_o.Clock.NowMs >= _cycleReportAt)
				{
					RgbLog.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ewm() + _cycleFrames + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cut() + _cycleBackend.Calls + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EwN() + _cycleMaxFrameMs + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ewn() + (_cycleStopped ? 1 : 0));
					_cycleReportAt = _o.Clock.NowMs + 60000;
				}
			}
		}
		long result = TakeDrops(list);
		RebuildViews();
		Raise();
		if (!_cycleStopped && !_cycleFrame)
		{
			return result;
		}
		return long.MinValue;
	}

	private static long TakeDrops(List<Dev> devs)
	{
		long num = long.MinValue;
		foreach (Dev dev in devs)
		{
			if (dev.Device.Port is IRgbFrameDropSource rgbFrameDropSource && rgbFrameDropSource.TakeFrameDrop(out var retryAtMs))
			{
				dev.Last = null;
				if (num == long.MinValue || retryAtMs < num)
				{
					num = retryAtMs;
				}
			}
		}
		return num;
	}

	private void ArmDropRetry(RgbAmdWriteReason why, long at)
	{
		lock (_sync)
		{
			if (_dropRetryArmed || _disposed)
			{
				return;
			}
			_dropRetryArmed = true;
		}
		int delayMs = (int)Math.Clamp(at - _o.Clock.NowMs, 1L, 5000L);
		Post(delegate
		{
			lock (_sync)
			{
				_dropRetryArmed = false;
			}
			WriteJob(why);
		}, delayMs);
	}

	private bool FanHolds()
	{
		bool flag;
		try
		{
			flag = _o.FanCommandActive();
		}
		catch
		{
			flag = true;
		}
		long nowMs = _o.Clock.NowMs;
		lock (_sync)
		{
			if (flag)
			{
				if (_fanHeldSinceMs == long.MinValue)
				{
					_fanHeldSinceMs = nowMs;
				}
				if (nowMs - _fanHeldSinceMs < 10000)
				{
					return true;
				}
			}
			_fanHeldSinceMs = long.MinValue;
		}
		if (flag)
		{
			RgbLog.Once(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EwO(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ewo() + 10000 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EwP());
		}
		return false;
	}

	private void ResetFanHold()
	{
		lock (_sync)
		{
			_fanHeldSinceMs = long.MinValue;
		}
	}

	private void ArmFanRetry()
	{
		lock (_sync)
		{
			if (_fanRetryArmed || _disposed)
			{
				return;
			}
			_fanRetryArmed = true;
		}
		Post(delegate
		{
			lock (_sync)
			{
				_fanRetryArmed = false;
			}
			PulseJob();
		}, 250);
	}

	private void PumpLane()
	{
		for (int i = 0; i < 64; i++)
		{
			int num = _lane.Pump();
			if (num >= 0)
			{
				if (num > 0)
				{
					_o.Clock.Sleep(Math.Min(num, 200));
				}
				continue;
			}
			break;
		}
	}

	private void ResumeJob()
	{
		List<Dev> list;
		lock (_sync)
		{
			if (!_detected || _disposed || _systemShuttingDown)
			{
				return;
			}
			list = _devs.ToList();
			_resumeCheck = true;
		}
		foreach (Dev item in list)
		{
			if (!_cycleStopped || !AmdCycleSync.Supports(item.Device))
			{
				item.Device.Reinit(RgbReinitReason.Resume);
				item.Last = null;
			}
		}
		WriteJob(RgbAmdWriteReason.Resume);
	}

	private bool CheckResumeWrite(bool dropped)
	{
		bool flag;
		lock (_sync)
		{
			if (!_resumeCheck)
			{
				return false;
			}
			_resumeCheck = false;
			flag = !_recreated && (dropped || _devs.Any((Dev d) => (!_cycleStopped || !AmdCycleSync.Supports(d.Device)) && (d.Device.Port.Health == DeviceHealthState.Disabled || _lane.IsFaulted(d.Device.Id))));
		}
		if (!flag)
		{
			return false;
		}
		RgbLog.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ewp());
		lock (_sync)
		{
			_recreated = true;
			_detected = false;
			_scanned = false;
		}
		DisposeTransport();
		DetectJob();
		lock (_sync)
		{
			foreach (Dev dev in _devs)
			{
				dev.Last = null;
			}
		}
		WriteJob(RgbAmdWriteReason.Resume);
		return true;
	}

	private void DisposeTransport()
	{
		List<Dev> list;
		lock (_sync)
		{
			list = _devs.ToList();
			_devs.Clear();
			_buses.Clear();
		}
		foreach (Dev item in list)
		{
			try
			{
				_lane.Remove(item.Device.Id);
			}
			catch
			{
			}
			try
			{
				item.Device.Close();
			}
			catch
			{
			}
		}
		try
		{
			_backend?.Dispose();
		}
		catch
		{
		}
		_backend = null;
	}

	private void RebuildViews()
	{
		lock (_sync)
		{
			Inputs @in = _in;
			RgbPolicy policy = (@in.InGame ? RgbPolicy.HoldGame : RgbPolicy.Animate);
			List<RgbAmdDeviceView> list = new List<RgbAmdDeviceView>(_devs.Count);
			foreach (Dev dev in _devs)
			{
				IRgbDevice device = dev.Device;
				DeviceHealthState health = device.Port.Health;
				string text = (device.Caps.ReadOnly ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EwQ() : (((uint)(health - 3) > 2u && !_lane.IsFaulted(device.Id)) ? ((!dev.Yielded) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EwR() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ewq()) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dQ()));
				RgbDevicePlan rgbDevicePlan = PlanFor(@in, device, policy);
				string anim = rgbDevicePlan?.Anim ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.HT();
				RgbOutput last = dev.Last;
				if (last != null && last.Streaming && (rgbDevicePlan == null || !rgbDevicePlan.Streaming))
				{
					anim = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.HT();
				}
				string text2 = ((_cycleStopped && AmdCycleSync.Supports(device)) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ewr() : null);
				if (text2 != null)
				{
					text = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dQ();
					anim = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.HT();
				}
				string text3 = ((device is SapphireGpuDevice sapphireGpuDevice) ? sapphireGpuDevice.ResolveControlSource(@in.SapphireSource) : null);
				list.Add(new RgbAmdDeviceView(SourceStatus: (!(device is SapphireGpuDevice sapphireGpuDevice2)) ? null : ((!(text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ewq())) ? ((!(text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dQ())) ? ((sapphireGpuDevice2.ControlSource == text3 && sapphireGpuDevice2.SourceApplied) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dsy() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.nY()) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.My()) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ewq()), Id: device.Id, Name: device.Name, Brand: device.Brand, Family: device.Family, State: text, Anim: anim, MultiLed: RgbLedMap.LedCount(device.Zones) > 1, YieldSource: dev.YieldSource, Fps: rgbDevicePlan?.Fps ?? 0, Issue: text2, ControlSource: text3));
			}
			foreach (RgbAmdDeviceView failed in _failedCandidates.Values)
			{
				if (!list.Any((RgbAmdDeviceView v) => v.Id == failed.Id))
				{
					list.Add(failed);
				}
			}
			_views = list;
		}
	}

	private void Raise()
	{
		try
		{
			this.Changed?.Invoke();
		}
		catch (Exception ex)
		{
			RgbLog.Once(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EwS(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ews() + ex.GetType().Name);
		}
	}
}
