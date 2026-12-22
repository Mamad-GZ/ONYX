using System;
using System.Collections.Concurrent;
using System.Threading;
using ONYX.NetworkHelper.Lighting.Transports;
using ONYX.Rgb;

namespace ONYX.NetworkHelper.Lighting.Host;

internal sealed class RgbHostLane : IDisposable
{
	private sealed class PumpLease : IDisposable
	{
		private object? _gate;

		public PumpLease(object gate)
		{
			_gate = gate;
		}

		public void Dispose()
		{
			object obj = Interlocked.Exchange(ref _gate, null);
			if (obj != null)
			{
				Monitor.Exit(obj);
			}
		}
	}

	private const int RingSize = 256;

	internal const int WorkItemsPerTurn = 8;

	internal const int WorkTimePerTurnMs = 4;

	private readonly ConcurrentQueue<Action> _work = new ConcurrentQueue<Action>();

	private readonly AutoResetEvent _wake = new AutoResetEvent(initialState: false);

	private readonly ManualResetEventSlim _idle = new ManualResetEventSlim(initialState: true);

	private readonly IRgbClock _clock;

	private readonly bool _threaded;

	private readonly HoldGate _hold;

	private readonly object _ringGate = new object();

	private readonly object _pumpGate = new object();

	private readonly long[] _ring = new long[256];

	private int _ringCount;

	private int _ringAt;

	private Thread? _thread;

	private volatile bool _stop;

	private volatile bool _paused;

	private volatile bool _powerParked;

	private volatile bool _usbRecoveryParked;

	private volatile bool _pumping;

	private volatile bool _inWork;

	private bool _timerWanted;

	private long _timerOnSinceMs;

	private long _boostMs;

	private long _publishSequence;

	internal bool UsbRecoveryParked => _usbRecoveryParked;

	public string Name { get; }

	public RgbLane Lane { get; }

	public bool Paused => _paused;

	internal bool PowerParked => _powerParked;

	public bool Running
	{
		get
		{
			if (_thread != null)
			{
				return !_stop;
			}
			return false;
		}
	}

	public ISmbusTimerScope? Timer { get; set; }

	public bool BoostFailed { get; private set; }

	public long BoostMs
	{
		get
		{
			long num = (_timerWanted ? Math.Max(0L, _clock.NowMs - _timerOnSinceMs) : 0);
			return Interlocked.Read(in _boostMs) + num;
		}
	}

	public bool HasWork => !_work.IsEmpty;

	public bool HasPending => Lane.HasPending;

	public bool IsIdle
	{
		get
		{
			if (_work.IsEmpty && !Lane.HasPending)
			{
				return !_pumping;
			}
			return false;
		}
	}

	internal void ParkForUsbRecovery()
	{
		_usbRecoveryParked = true;
		_wake.Set();
	}

	internal void ReleaseUsbRecovery()
	{
		_usbRecoveryParked = false;
		_wake.Set();
	}

	internal IDisposable? TryEnterUsbRecoveryQuiescence(int timeoutMs)
	{
		IDisposable disposable = TryEnterExclusivePump(timeoutMs);
		if (disposable != null && _usbRecoveryParked && !_pumping)
		{
			return disposable;
		}
		disposable?.Dispose();
		return null;
	}

	public RgbHostLane(string name, IRgbClock clock, HoldGate hold, bool threaded)
	{
		Name = name;
		_clock = clock;
		_hold = hold;
		_threaded = threaded;
		Lane = new RgbLane(name, clock);
	}

	public void Post(Action work)
	{
		_work.Enqueue(work);
		_idle.Reset();
		_wake.Set();
	}

	public void Add(IRgbDevice device)
	{
		Lane.Add(device);
	}

	public bool Remove(string deviceId)
	{
		return Lane.Remove(deviceId);
	}

	public void SetPacing(string deviceId, int minIntervalMs, int dutyPct)
	{
		Lane.SetPacing(deviceId, minIntervalMs, dutyPct);
	}

	public bool Publish(string deviceId, RgbOutput output)
	{
		if (_stop)
		{
			return false;
		}
		RgbOutput output2 = output.Published(output.FrameSequence, Interlocked.Increment(ref _publishSequence), _clock.NowUs, output.RenderUs);
		bool flag = Lane.Publish(deviceId, output2);
		if (flag)
		{
			_idle.Reset();
			_wake.Set();
		}
		return flag;
	}

	public bool PublishBatch(Span<RgbLanePublication> publications)
	{
		if (_stop)
		{
			return false;
		}
		long nowUs = _clock.NowUs;
		for (int i = 0; i < publications.Length; i++)
		{
			RgbLanePublication rgbLanePublication = publications[i];
			publications[i] = rgbLanePublication with
			{
				Output = rgbLanePublication.Output.Published(rgbLanePublication.Output.FrameSequence, Interlocked.Increment(ref _publishSequence), nowUs, rgbLanePublication.Output.RenderUs)
			};
		}
		bool flag = Lane.PublishBatch(publications);
		if (flag)
		{
			_idle.Reset();
			_wake.Set();
		}
		return flag;
	}

	public int PumpOnce()
	{
		lock (_pumpGate)
		{
			return PumpOnceCore();
		}
	}

	internal int? TryPumpForPowerFlush()
	{
		if (!Monitor.TryEnter(_pumpGate))
		{
			return null;
		}
		try
		{
			return _pumping ? ((int?)null) : new int?(PumpOnceCore());
		}
		finally
		{
			Monitor.Exit(_pumpGate);
		}
	}

	internal IDisposable? TryEnterExclusivePump(int timeoutMs)
	{
		if (!Monitor.TryEnter(_pumpGate, Math.Max(0, timeoutMs)))
		{
			return null;
		}
		return new PumpLease(_pumpGate);
	}

	private int PumpOnceCore()
	{
		if (_stop)
		{
			return -1;
		}
		if (_powerParked || _usbRecoveryParked)
		{
			ReleaseTimer();
			return -1;
		}
		_pumping = true;
		try
		{
			bool flag = false;
			long nowMs = _clock.NowMs;
			int num = 0;
			Action result;
			while (!_stop && !_powerParked && !_usbRecoveryParked && num < 8 && _work.TryDequeue(out result))
			{
				num++;
				flag = true;
				_inWork = true;
				UpdateTimer();
				try
				{
					result();
				}
				catch (Exception ex)
				{
					RgbLog.Once("host:lane-work:" + Name + ":" + ex.GetType().Name, "lane " + Name + " work failed " + ex.GetType().Name);
				}
				finally
				{
					_inWork = false;
				}
				if (_clock.NowMs - nowMs >= 4)
				{
					break;
				}
			}
			if (_stop || _powerParked || _usbRecoveryParked)
			{
				ReleaseTimer();
				return -1;
			}
			UpdateTimer();
			int num2 = (_paused ? (-1) : Lane.Pump());
			UpdateTimer();
			return (!flag && num2 != 0) ? num2 : 0;
		}
		finally
		{
			_pumping = false;
		}
	}

	public void Start()
	{
		if (_threaded && _thread == null)
		{
			_stop = false;
			(_thread = new Thread(Loop)
			{
				IsBackground = true,
				Priority = ThreadPriority.BelowNormal,
				Name = "rgb-lane-" + Name
			}).Start();
		}
	}

	public void RequestStop()
	{
		_stop = true;
		_wake.Set();
	}

	public bool Stop(int timeoutMs)
	{
		_stop = true;
		_wake.Set();
		Thread thread = _thread;
		if (thread == null)
		{
			using (IDisposable disposable = TryEnterExclusivePump(timeoutMs))
			{
				if (disposable == null || _pumping)
				{
					return false;
				}
				ReleaseTimer();
				return true;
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

	public void Pause()
	{
		_paused = true;
	}

	internal void ParkForPower()
	{
		_powerParked = true;
		_paused = true;
		_wake.Set();
	}

	internal IDisposable? TryEnterPowerQuiescence(int timeoutMs)
	{
		IDisposable disposable = TryEnterExclusivePump(timeoutMs);
		if (disposable != null && _powerParked && !_pumping)
		{
			return disposable;
		}
		disposable?.Dispose();
		return null;
	}

	public void Resume()
	{
		_powerParked = false;
		_paused = false;
		_wake.Set();
	}

	public bool WaitIdle(int timeoutMs)
	{
		if (_thread == null)
		{
			return IsIdle;
		}
		long num = Environment.TickCount64 + Math.Max(0, timeoutMs);
		while (true)
		{
			if (IsIdle)
			{
				return true;
			}
			long num2 = num - Environment.TickCount64;
			if (num2 <= 0)
			{
				break;
			}
			_idle.Wait((int)Math.Min(num2, 20L));
		}
		return false;
	}

	public void RecordApply(long ms)
	{
		lock (_ringGate)
		{
			_ring[_ringAt] = ms;
			_ringAt = (_ringAt + 1) % 256;
			if (_ringCount < 256)
			{
				_ringCount++;
			}
		}
	}

	public (long P50, long P99, int N) Percentiles()
	{
		long[] array;
		lock (_ringGate)
		{
			array = new long[_ringCount];
			Array.Copy(_ring, array, _ringCount);
		}
		if (array.Length == 0)
		{
			return (P50: 0L, P99: 0L, N: 0);
		}
		Array.Sort(array);
		return (P50: array[(array.Length - 1) * 50 / 100], P99: array[(array.Length - 1) * 99 / 100], N: array.Length);
	}

	public void Dispose()
	{
		if (Stop(500))
		{
			_wake.Dispose();
			_idle.Dispose();
		}
	}

	private void Loop()
	{
		RgbThreadQos qos = new RgbThreadQos("lane-" + Name);
		using RgbHiResWaiter rgbHiResWaiter = new RgbHiResWaiter(_wake);
		RunLoop(qos, rgbHiResWaiter.Wait);
	}

	internal void RunLoop(RgbThreadQos qos, Action<int> waitForWork)
	{
		while (!_stop)
		{
			try
			{
				UpdateQos(qos);
				int num;
				try
				{
					num = PumpOnce();
				}
				finally
				{
					UpdateQos(qos);
				}
				if (num != 0)
				{
					if (IsIdle)
					{
						_idle.Set();
					}
					waitForWork(num);
				}
			}
			catch (Exception ex)
			{
				RgbLog.Once("host:lane-loop:" + Name, "lane " + Name + " loop error " + ex.GetType().Name);
				_wake.WaitOne(100);
			}
		}
		ReleaseTimer();
		_idle.Set();
	}

	private void UpdateQos(RgbThreadQos qos)
	{
		qos.SetActive(RgbThreadQos.Responsive(_paused || _powerParked || _usbRecoveryParked, HasWork || HasPending, _hold.Policy == RgbPolicy.Animate, Lane.DeviceCount));
	}

	private void UpdateTimer()
	{
		ISmbusTimerScope timer = Timer;
		if (timer == null)
		{
			return;
		}
		bool flag = !_stop && !_paused && !_powerParked && (Lane.HasPending || !_work.IsEmpty || _inWork) && _hold.Policy == RgbPolicy.Animate;
		if (flag == _timerWanted)
		{
			return;
		}
		try
		{
			timer.Want(flag);
		}
		catch (Exception ex)
		{
			RgbLog.Once("host:timer:" + ex.GetType().Name, "smbus timer scope failed " + ex.GetType().Name);
			BoostFailed = true;
			return;
		}
		long nowMs = _clock.NowMs;
		if (flag)
		{
			_timerOnSinceMs = nowMs;
			if (timer is SmbusTimerScopeWin32 { On: false })
			{
				BoostFailed = true;
				RgbLog.Once("host:timer-off", "smbus 1 ms timer request not honoured, ram stays at the no-boost rate");
			}
		}
		else
		{
			Interlocked.Add(ref _boostMs, Math.Max(0L, nowMs - _timerOnSinceMs));
		}
		_timerWanted = flag;
	}

	public void DetachTimer()
	{
		ReleaseTimer();
		Timer = null;
		BoostFailed = false;
	}

	private void ReleaseTimer()
	{
		ISmbusTimerScope timer = Timer;
		if (timer != null && _timerWanted)
		{
			try
			{
				timer.Want(on: false);
			}
			catch
			{
			}
			Interlocked.Add(ref _boostMs, Math.Max(0L, _clock.NowMs - _timerOnSinceMs));
			_timerWanted = false;
		}
	}
}
