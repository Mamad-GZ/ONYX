using System;
using System.Runtime.InteropServices;
using System.Threading;

namespace ONYX.Rgb;

public sealed class RgbLane : IDisposable
{
	private sealed class Slot
	{
		public readonly IRgbDevice Device;

		public readonly RgbMailbox Mailbox = new RgbMailbox();

		public long NotBefore;

		public int MinIntervalMs;

		public int DutyPct = 100;

		public volatile bool Faulted;

		public volatile bool Removed;

		public long BatchToken;

		public long RunAt;

		public Slot(IRgbDevice device)
		{
			Device = device;
		}
	}

	private struct ThreadPowerThrottlingState
	{
		public uint Version;

		public uint ControlMask;

		public uint StateMask;
	}

	private readonly object _sync = new object();

	private readonly AutoResetEvent _wake = new AutoResetEvent(initialState: false);

	private readonly ManualResetEventSlim _idle = new ManualResetEventSlim(initialState: true);

	private readonly IRgbClock _clock;

	private Slot[] _slots = Array.Empty<Slot>();

	private Thread? _thread;

	private volatile bool _stop;

	private volatile bool _paused;

	private int _rr;

	private volatile int _busy;

	private long _nextBatchToken;

	private long _runSequence;

	private Slot[] _batchSlots = Array.Empty<Slot>();

	private RgbOutput[] _batchOutputs = Array.Empty<RgbOutput>();

	private long _applied;

	private long _held;

	private long _skipped;

	private long _faults;

	private long _wakeups;

	private const int ThreadPowerThrottling = 3;

	private const uint PowerThrottlingCurrentVersion = 1u;

	private const uint PowerThrottlingExecutionSpeed = 1u;

	public string Name { get; }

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

	public bool Paused => _paused;

	public long Applied => Interlocked.Read(in _applied);

	public long Held => Interlocked.Read(in _held);

	public long Superseded
	{
		get
		{
			long num = 0L;
			Slot[] array = Volatile.Read(in _slots);
			foreach (Slot slot in array)
			{
				num += slot.Mailbox.Superseded;
			}
			return num;
		}
	}

	public long Skipped => Interlocked.Read(in _skipped);

	public long Faults => Interlocked.Read(in _faults);

	public long Wakeups => Interlocked.Read(in _wakeups);

	public int DeviceCount => Volatile.Read(in _slots).Length;

	public bool HasPending
	{
		get
		{
			Slot[] array = Volatile.Read(in _slots);
			foreach (Slot slot in array)
			{
				if (!slot.Faulted && slot.Mailbox.HasValue)
				{
					return true;
				}
			}
			return false;
		}
	}

	public RgbLane(string name, IRgbClock? clock = null)
	{
		Name = (string.IsNullOrWhiteSpace(name) ? "lane" : name);
		_clock = clock ?? SystemRgbClock.Instance;
	}

	public string StatsLine()
	{
		return "lane " + Name + ": devices=" + DeviceCount + " applied=" + Applied + " held=" + Held + " superseded=" + Superseded + " skipped=" + Skipped + " faults=" + Faults + " wakeups=" + Wakeups;
	}

	public void Add(IRgbDevice device)
	{
		ArgumentNullException.ThrowIfNull(device, "device");
		lock (_sync)
		{
			Slot[] slots = _slots;
			for (int i = 0; i < slots.Length; i++)
			{
				if (string.Equals(slots[i].Device.Id, device.Id, StringComparison.Ordinal))
				{
					throw new InvalidOperationException("ProgrammingError: device already on lane " + Name);
				}
			}
			Slot[] array = new Slot[_slots.Length + 1];
			Array.Copy(_slots, array, _slots.Length);
			array[^1] = new Slot(device);
			Volatile.Write(ref _slots, array);
			if (_batchSlots.Length < array.Length)
			{
				_batchSlots = new Slot[array.Length];
				_batchOutputs = new RgbOutput[array.Length];
			}
		}
	}

	public bool Remove(string deviceId)
	{
		lock (_sync)
		{
			int num = Array.FindIndex(_slots, (Slot s) => string.Equals(s.Device.Id, deviceId, StringComparison.Ordinal));
			if (num < 0)
			{
				return false;
			}
			_slots[num].Removed = true;
			_slots[num].Mailbox.Clear();
			Slot[] array = new Slot[_slots.Length - 1];
			Array.Copy(_slots, 0, array, 0, num);
			Array.Copy(_slots, num + 1, array, num, _slots.Length - num - 1);
			Volatile.Write(ref _slots, array);
			return true;
		}
	}

	public void SetPacing(string deviceId, int minIntervalMs, int dutyPct = 100)
	{
		Slot slot = Find(deviceId);
		if (slot != null)
		{
			slot.MinIntervalMs = Math.Max(0, minIntervalMs);
			slot.DutyPct = Math.Clamp(dutyPct, 1, 100);
		}
	}

	public bool Publish(string deviceId, RgbOutput output)
	{
		ArgumentNullException.ThrowIfNull(output, "output");
		lock (_sync)
		{
			Slot slot = Find(deviceId);
			if (slot == null || slot.Faulted || slot.Removed)
			{
				return false;
			}
			_idle.Reset();
			slot.BatchToken = 0L;
			slot.Mailbox.Post(output);
		}
		_wake.Set();
		return true;
	}

	public bool PublishBatch(ReadOnlySpan<RgbLanePublication> publications)
	{
		if (publications.Length < 2)
		{
			return false;
		}
		lock (_sync)
		{
			for (int i = 0; i < publications.Length; i++)
			{
				RgbLanePublication rgbLanePublication = publications[i];
				Slot slot = Find(rgbLanePublication.DeviceId);
				if (rgbLanePublication.Output == null || rgbLanePublication.Output.Kind != RgbOutputKind.Frame || slot == null || slot.Faulted || slot.Removed || slot.Device.Caps.Class != RgbClass.SmbusRam || slot.Device.Bus != RgbBusKind.Smbus || rgbLanePublication.Output.Revision != publications[0].Output.Revision)
				{
					return false;
				}
				for (int j = 0; j < i; j++)
				{
					if (string.Equals(rgbLanePublication.DeviceId, publications[j].DeviceId, StringComparison.Ordinal))
					{
						return false;
					}
				}
			}
			long num = ++_nextBatchToken;
			if (num == 0L)
			{
				num = ++_nextBatchToken;
			}
			_idle.Reset();
			ReadOnlySpan<RgbLanePublication> readOnlySpan = publications;
			for (int k = 0; k < readOnlySpan.Length; k++)
			{
				RgbLanePublication rgbLanePublication2 = readOnlySpan[k];
				Slot? slot2 = Find(rgbLanePublication2.DeviceId);
				slot2.BatchToken = num;
				slot2.Mailbox.Post(rgbLanePublication2.Output);
			}
		}
		_wake.Set();
		return true;
	}

	public bool IsFaulted(string deviceId)
	{
		Slot? slot = Find(deviceId);
		if (slot == null)
		{
			return false;
		}
		return slot.Faulted;
	}

	public void Start()
	{
		lock (_sync)
		{
			if (_thread == null)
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
	}

	public bool Stop(int timeoutMs)
	{
		Thread thread;
		lock (_sync)
		{
			thread = _thread;
			_stop = true;
		}
		_wake.Set();
		if (thread == null)
		{
			return true;
		}
		bool flag = thread.Join(Math.Max(0, timeoutMs));
		if (flag)
		{
			lock (_sync)
			{
				_thread = null;
			}
		}
		return flag;
	}

	public void Pause()
	{
		_paused = true;
	}

	public void Resume()
	{
		_paused = false;
		_wake.Set();
	}

	public bool WaitIdle(int timeoutMs)
	{
		if (_thread == null)
		{
			if (!HasPending)
			{
				return _busy == 0;
			}
			return false;
		}
		long num = Environment.TickCount64 + Math.Max(0, timeoutMs);
		while (true)
		{
			if (!HasPending && _busy == 0)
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

	public int Pump()
	{
		if (_thread != null)
		{
			throw new InvalidOperationException("ProgrammingError: Pump on a started lane");
		}
		if (!_paused)
		{
			return RunDue();
		}
		return -1;
	}

	public void Dispose()
	{
		if (Stop(1000))
		{
			_wake.Dispose();
			_idle.Dispose();
		}
	}

	private Slot? Find(string deviceId)
	{
		Slot[] array = Volatile.Read(in _slots);
		foreach (Slot slot in array)
		{
			if (string.Equals(slot.Device.Id, deviceId, StringComparison.Ordinal))
			{
				return slot;
			}
		}
		return null;
	}

	private void Loop()
	{
		TryEcoQos();
		while (!_stop)
		{
			try
			{
				int num = (_paused ? (-1) : RunDue());
				if (num != 0)
				{
					if (num < 0 && !HasPending)
					{
						_idle.Set();
					}
					_wake.WaitOne((num < 0) ? (-1) : num);
					Interlocked.Increment(ref _wakeups);
				}
			}
			catch (Exception ex)
			{
				RgbLog.Once("lane-loop:" + Name, "lane " + Name + " loop error " + ex.GetType().Name);
				_wake.WaitOne(100);
			}
		}
		_idle.Set();
	}

	private int RunDue()
	{
		Slot[] array = Volatile.Read(in _slots);
		int num = array.Length;
		if (num == 0)
		{
			return -1;
		}
		int num2 = (_rr = (_rr + 1) % num);
		long num3 = ++_runSequence;
		bool flag = false;
		long nextDue = long.MaxValue;
		for (int i = 0; i < num; i++)
		{
			Slot slot = array[(num2 + i) % num];
			if (slot.Faulted || slot.Removed || slot.RunAt == num3 || !slot.Mailbox.HasValue)
			{
				continue;
			}
			if (TryTakeBatch(slot, num3, ref nextDue, out Slot[] frozenSlots, out RgbOutput[] frozenOutputs, out int count))
			{
				if (count == 0)
				{
					continue;
				}
				try
				{
					for (int j = 0; j < count; j++)
					{
						ApplyOne(frozenSlots[j], frozenOutputs[j]);
					}
					flag = true;
				}
				finally
				{
					Array.Clear(frozenSlots, 0, count);
					Array.Clear(frozenOutputs, 0, count);
					Interlocked.Decrement(ref _busy);
				}
				continue;
			}
			if (_clock.NowMs < slot.NotBefore)
			{
				nextDue = Math.Min(nextDue, slot.NotBefore);
				continue;
			}
			RgbOutput value;
			lock (_sync)
			{
				if (slot.BatchToken != 0L || slot.Removed || !slot.Mailbox.TryTake(out value))
				{
					continue;
				}
				goto IL_016e;
			}
			IL_016e:
			ApplyOne(slot, value);
			flag = true;
		}
		if (flag)
		{
			return 0;
		}
		if (nextDue == long.MaxValue)
		{
			return -1;
		}
		return (int)Math.Clamp(nextDue - _clock.NowMs, 1L, 2147483647L);
	}

	private bool TryTakeBatch(Slot candidate, long run, ref long nextDue, out Slot[] frozenSlots, out RgbOutput[] frozenOutputs, out int count)
	{
		lock (_sync)
		{
			frozenSlots = _batchSlots;
			frozenOutputs = _batchOutputs;
			count = 0;
			long batchToken = candidate.BatchToken;
			if (batchToken == 0L)
			{
				return false;
			}
			long num = long.MinValue;
			Slot[] slots = _slots;
			foreach (Slot slot in slots)
			{
				if (slot.BatchToken == batchToken && !slot.Faulted && !slot.Removed && slot.Mailbox.HasValue)
				{
					num = Math.Max(num, slot.NotBefore);
				}
			}
			if (_clock.NowMs < num)
			{
				nextDue = Math.Min(nextDue, num);
				return true;
			}
			Interlocked.Increment(ref _busy);
			slots = _slots;
			foreach (Slot slot2 in slots)
			{
				if (slot2.BatchToken == batchToken && !slot2.Faulted && !slot2.Removed && slot2.Mailbox.TryTake(out RgbOutput value))
				{
					slot2.BatchToken = 0L;
					slot2.RunAt = run;
					frozenSlots[count] = slot2;
					frozenOutputs[count++] = value;
				}
			}
			if (count == 0)
			{
				Interlocked.Decrement(ref _busy);
			}
			return true;
		}
	}

	private void ApplyOne(Slot s, RgbOutput output)
	{
		IRgbDevice device = s.Device;
		IRgbOutputObserver rgbOutputObserver = device as IRgbOutputObserver;
		rgbOutputObserver?.OutputDequeued(output, _clock.NowUs);
		long nowMs = _clock.NowMs;
		bool flag = false;
		Interlocked.Increment(ref _busy);
		try
		{
			IRgbPortControl port = device.Port;
			DeviceHealthState health = port.Health;
			bool flag2 = s.Removed;
			if (!flag2)
			{
				bool flag3 = (uint)(health - 3) <= 2u;
				flag2 = flag3;
			}
			if (flag2)
			{
				Interlocked.Increment(ref _skipped);
				rgbOutputObserver?.OutputSkipped(output, RgbFrameOutcome.Failed);
				return;
			}
			flag = port.BeginBurst(output);
			if (!flag)
			{
				Interlocked.Increment(ref _held);
				rgbOutputObserver?.OutputSkipped(output, RgbFrameOutcome.Held);
			}
			else
			{
				device.Apply(output);
				Interlocked.Increment(ref _applied);
			}
		}
		catch (Exception ex)
		{
			s.Faulted = true;
			s.Mailbox.Clear();
			Interlocked.Increment(ref _faults);
			RgbLog.Once("lane-fault:" + device.Id, "lane " + Name + " device " + device.Id + " stopped after " + ex.GetType().Name);
		}
		finally
		{
			if (flag)
			{
				try
				{
					device.Port.EndBurst();
				}
				catch (Exception ex2)
				{
					s.Faulted = true;
					Interlocked.Increment(ref _faults);
					RgbLog.Once("lane-fault:" + device.Id, "lane " + Name + " device " + device.Id + " stopped after " + ex2.GetType().Name + " in EndBurst");
				}
			}
			long val = Math.Max(0L, _clock.NowMs - nowMs) * 100 / Math.Max(1, s.DutyPct);
			s.NotBefore = nowMs + Math.Max(s.MinIntervalMs, val);
			Interlocked.Decrement(ref _busy);
		}
	}

	[DllImport("kernel32.dll")]
	private static extern nint GetCurrentThread();

	[DllImport("kernel32.dll", SetLastError = true)]
	private static extern bool SetThreadInformation(nint thread, int infoClass, ref ThreadPowerThrottlingState info, int size);

	private void TryEcoQos()
	{
		try
		{
			ThreadPowerThrottlingState info = new ThreadPowerThrottlingState
			{
				Version = 1u,
				ControlMask = 1u,
				StateMask = 1u
			};
			if (!SetThreadInformation(GetCurrentThread(), 3, ref info, Marshal.SizeOf<ThreadPowerThrottlingState>()))
			{
				RgbLog.Once("lane-ecoqos", "lane EcoQoS unavailable (" + Marshal.GetLastWin32Error() + ")");
			}
		}
		catch (Exception ex)
		{
			RgbLog.Once("lane-ecoqos", "lane EcoQoS unavailable (" + ex.GetType().Name + ")");
		}
	}
}
