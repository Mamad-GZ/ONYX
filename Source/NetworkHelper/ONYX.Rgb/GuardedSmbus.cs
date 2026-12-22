using System;
using System.Collections.Generic;

namespace ONYX.Rgb;

public sealed class GuardedSmbus
{
	internal sealed class DetectionScope : IDisposable
	{
		private readonly GuardedSmbus _bus;

		private readonly Func<bool> _allowed;

		private readonly List<SmbusDeviceHandle> _created = new List<SmbusDeviceHandle>();

		private readonly HashSet<SmbusDeviceHandle> _retained = new HashSet<SmbusDeviceHandle>();

		private readonly HashSet<byte> _existingPermits;

		private bool _disposed;

		internal bool Cancelled { get; private set; }

		internal bool Allowed
		{
			get
			{
				if (_disposed || Cancelled)
				{
					return false;
				}
				try
				{
					if (_bus._hold.DetectionAllowed && _allowed())
					{
						return true;
					}
				}
				catch
				{
				}
				Cancelled = true;
				return false;
			}
		}

		internal DetectionScope(GuardedSmbus bus, Func<bool> allowed)
		{
			_bus = bus;
			_allowed = allowed;
			lock (bus._sync)
			{
				_existingPermits = new HashSet<byte>(bus._permits);
			}
		}

		internal void Track(SmbusDeviceHandle handle)
		{
			_created.Add(handle);
		}

		internal void Retain(SmbusDeviceHandle handle)
		{
			_retained.Add(handle);
		}

		public void Dispose()
		{
			if (_disposed)
			{
				return;
			}
			_disposed = true;
			if (Cancelled)
			{
				foreach (SmbusDeviceHandle item in _created)
				{
					if (!item.Promoted && !_retained.Contains(item) && !_existingPermits.Contains(item.Address))
					{
						_bus.RemovePermit(item.Address);
					}
				}
			}
			_bus._detectionScope = null;
		}
	}

	private readonly ISmbusBackend _backend;

	private readonly ISmbusMutex _mutex;

	private readonly HoldGate _hold;

	private readonly IRgbClock _clock;

	private readonly SmbusDimmGen _gen;

	private readonly BusHealth _bus = new BusHealth();

	private readonly object _sync = new object();

	private readonly HashSet<byte> _permits = new HashSet<byte>();

	private readonly Dictionary<byte, int> _evidence = new Dictionary<byte, int>();

	private readonly RateGate _probeRate = new RateGate(0, 100);

	private int _consecutiveTimeouts;

	private long _pausedUntil = long.MinValue;

	internal const int TransientRetryMs = 200;

	private DetectionScope? _detectionScope;

	public SmbusDimmGen Generation => _gen;

	public SmbusProbe Probe { get; }

	public bool Closed => _bus.Closed;

	public int ConsecutiveMutexTimeouts
	{
		get
		{
			lock (_sync)
			{
				return _consecutiveTimeouts;
			}
		}
	}

	public BusHealth Health => _bus;

	public bool Paused
	{
		get
		{
			lock (_sync)
			{
				return _clock.NowMs < _pausedUntil;
			}
		}
	}

	internal bool DetectionAdmissionAllowed => _detectionScope?.Allowed ?? true;

	public GuardedSmbus(ISmbusBackend backend, ISmbusMutex mutex, HoldGate hold, IRgbClock clock, SmbusDimmGen gen)
	{
		_backend = backend;
		_mutex = mutex;
		_hold = hold;
		_clock = clock;
		_gen = gen;
		Probe = new SmbusProbe(this);
	}

	public void BeginDetectionPass()
	{
		lock (_sync)
		{
			_evidence.Clear();
		}
	}

	public SmbusDeviceHandle Bind(byte addr7, SmbusRegisterPolicy policy, RgbDeviceCaps caps, string deviceId)
	{
		if (policy == null)
		{
			throw new ArgumentNullException("policy");
		}
		lock (_sync)
		{
			if (_bus.Closed)
			{
				throw new InvalidOperationException("ProgrammingError: SMBus transport is closed");
			}
			if (SmbusDenylist.Denies(addr7, write: true, SmbusProtocol.ByteData, _gen) || !SmbusAllowlist.Allows(addr7, write: true, _gen))
			{
				throw new InvalidOperationException("ProgrammingError: address not bindable 0x" + addr7.ToString("X2"));
			}
			if (!_evidence.TryGetValue(addr7, out var value) || value < 2)
			{
				throw new InvalidOperationException("ProgrammingError: Bind without probe evidence at 0x" + addr7.ToString("X2"));
			}
			if (!DetectionAdmissionAllowed)
			{
				throw new InvalidOperationException("SMBus detection held");
			}
			_permits.Add(addr7);
		}
		return TrackDetectionHandle(new SmbusDeviceHandle(this, addr7, policy, caps, deviceId, new DeviceHealth(deviceId, _bus), _hold, _clock));
	}

	public SmbusDeviceHandle BindWithoutProbe(byte addr7, SmbusRegisterPolicy policy, RgbDeviceCaps caps, string deviceId)
	{
		if (policy == null)
		{
			throw new ArgumentNullException("policy");
		}
		if (addr7 != 119 || _gen != SmbusDimmGen.Ddr4)
		{
			throw new InvalidOperationException("ProgrammingError: unprobed bind only at 0x77 on a DDR4 bus");
		}
		for (int i = 0; i <= 255; i++)
		{
			if (policy.AllowsRead((byte)i))
			{
				throw new InvalidOperationException("ProgrammingError: unprobed bind needs a policy without reads");
			}
		}
		lock (_sync)
		{
			if (_bus.Closed)
			{
				throw new InvalidOperationException("ProgrammingError: SMBus transport is closed");
			}
			if (SmbusDenylist.Denies(addr7, write: true, SmbusProtocol.ByteData, _gen) || !SmbusAllowlist.Allows(addr7, write: true, _gen))
			{
				throw new InvalidOperationException("ProgrammingError: address not bindable 0x" + addr7.ToString("X2"));
			}
			if (!DetectionAdmissionAllowed)
			{
				throw new InvalidOperationException("SMBus detection held");
			}
			_permits.Add(addr7);
		}
		return TrackDetectionHandle(new SmbusDeviceHandle(this, addr7, policy, caps, deviceId, new DeviceHealth(deviceId, _bus), _hold, _clock));
	}

	internal bool HasPermit(byte addr7)
	{
		lock (_sync)
		{
			return _permits.Contains(addr7);
		}
	}

	internal void RemovePermit(byte addr7)
	{
		lock (_sync)
		{
			_permits.Remove(addr7);
		}
	}

	internal TxResult Run(byte addr7, IReadOnlyList<SmbusOp> ops, Span<byte> readInto, SmbusDeviceHandle? dev)
	{
		if (ops.Count < 1 || ops.Count > 4)
		{
			return TxResult.ProgrammingError;
		}
		foreach (SmbusOp op2 in ops)
		{
			if (SmbusDenylist.Denies(addr7, op2.Write, op2.Protocol, _gen))
			{
				return TxResult.Denied;
			}
		}
		foreach (SmbusOp op3 in ops)
		{
			if (!SmbusAllowlist.Allows(addr7, op3.Write, _gen))
			{
				return TxResult.Denied;
			}
		}
		foreach (SmbusOp op4 in ops)
		{
			if (op4.Write && (dev == null || !HasPermit(addr7)))
			{
				return TxResult.NotPermitted;
			}
		}
		int num = 0;
		foreach (SmbusOp op5 in ops)
		{
			SmbusOp op = op5;
			if (!ShapeOk(in op))
			{
				return TxResult.ShapeRefused;
			}
			if (!op.Write)
			{
				num += op.ReadLen;
			}
		}
		if (num > readInto.Length)
		{
			return TxResult.ProgrammingError;
		}
		if (dev == null)
		{
			if (ops.Count != 1 || ops[0].Write || ops[0].Protocol != SmbusProtocol.ByteData)
			{
				return TxResult.NotPermitted;
			}
		}
		else
		{
			SmbusRegisterPolicy policy = dev.Policy;
			foreach (SmbusOp op6 in ops)
			{
				if (op6.Write)
				{
					byte[] array = op6.Data ?? Array.Empty<byte>();
					if (policy.IsSaveShaped(op6.Command, array))
					{
						return TxResult.SaveRefused;
					}
					if (!policy.AllowsWrite(op6.Command, op6.Protocol, array))
					{
						return TxResult.NotPermitted;
					}
				}
				else if (!policy.AllowsRead(op6.Command))
				{
					return TxResult.NotPermitted;
				}
			}
			if (!policy.AllowsBatch(ops))
			{
				return TxResult.NotPermitted;
			}
		}
		if (!DetectionAdmissionAllowed)
		{
			return TxResult.Held;
		}
		if (dev == null || !dev.Promoted)
		{
			if (!_hold.DetectionAllowed)
			{
				return TxResult.Held;
			}
		}
		else if (_hold.Policy != RgbPolicy.Animate && !dev.BurstOpen)
		{
			return TxResult.Held;
		}
		if (dev != null && dev.BackoffUntil(out var untilMs) && _clock.NowMs < untilMs)
		{
			dev.NoteTransientDrop(untilMs);
			return TxResult.RateLimited;
		}
		bool flag = true;
		bool tripped = false;
		if (dev == null)
		{
			flag = _probeRate.TryPass(_clock.NowMs);
		}
		else
		{
			bool writes = false;
			foreach (SmbusOp op7 in ops)
			{
				if (op7.Write)
				{
					writes = true;
					break;
				}
			}
			flag = dev.TryPassRate(_clock.NowMs, writes, out tripped);
		}
		if (!flag)
		{
			if (tripped && dev != null)
			{
				FailDevice(dev, TxResult.RateLimited, "governor trip");
			}
			return TxResult.RateLimited;
		}
		if (_bus.Closed)
		{
			return TxResult.TransportClosed;
		}
		if (dev != null && !dev.HealthObj.Usable)
		{
			return TxResult.DeviceDisabled;
		}
		TxResult result = TxResult.Ok;
		lock (_sync)
		{
			if (_clock.NowMs < _pausedUntil)
			{
				return TxResult.Timeout;
			}
			if (!DetectionAdmissionAllowed)
			{
				return TxResult.Held;
			}
			RgbLog.BeginDefer();
			bool flag2 = false;
			try
			{
				switch (_mutex.Acquire(250))
				{
				case SmbusMutexWait.Timeout:
					_consecutiveTimeouts++;
					if (_consecutiveTimeouts % 20 == 0)
					{
						_pausedUntil = _clock.NowMs + 60000;
						RgbLog.Once("smbus:mutex:pause", "smbus: mutex busy " + _consecutiveTimeouts + "x, pausing 60s");
					}
					return TxResult.Timeout;
				case SmbusMutexWait.Unavailable:
					_bus.Close("mutex_unavailable");
					RgbLog.Once("smbus:mutex:unavailable", "smbus: mutex unavailable, transport closed");
					return TxResult.TransportClosed;
				case SmbusMutexWait.Abandoned:
					flag2 = true;
					_consecutiveTimeouts = 0;
					RgbLog.Once("smbus:mutex:abandoned", "smbus: mutex abandoned by previous owner, proceeding");
					break;
				default:
					flag2 = true;
					_consecutiveTimeouts = 0;
					break;
				}
				if (!DetectionAdmissionAllowed)
				{
					return TxResult.Held;
				}
				result = TransfersInsideHold(addr7, ops, readInto);
			}
			finally
			{
				if (flag2)
				{
					_mutex.Release();
				}
				RgbLog.EndDefer();
			}
		}
		return Interpret(addr7, result, ops, dev);
	}

	private TxResult TransfersInsideHold(byte addr7, IReadOnlyList<SmbusOp> ops, Span<byte> readInto)
	{
		long nowMs = _clock.NowMs;
		int port = 0;
		bool flag = false;
		TxResult txResult = TxResult.Ok;
		if (_backend.IsPiix4)
		{
			txResult = _backend.PortQuery(out port);
			if (txResult == TxResult.Ok && port != 0)
			{
				txResult = _backend.PortSelect(0);
				flag = txResult == TxResult.Ok;
			}
		}
		if (txResult == TxResult.Ok)
		{
			int num = 0;
			for (int i = 0; i < ops.Count; i++)
			{
				if (i > 0 && _clock.NowMs - nowMs > 150)
				{
					txResult = TxResult.Aborted;
					break;
				}
				SmbusOp op = ops[i];
				Span<byte> readInto2 = (op.Write ? Span<byte>.Empty : readInto.Slice(num, op.ReadLen));
				TxResult txResult2 = _backend.Xfer(addr7, in op, readInto2, out var readLen);
				if (txResult2 == TxResult.Busy)
				{
					txResult2 = _backend.Xfer(addr7, in op, readInto2, out readLen);
				}
				if (txResult2 != TxResult.Ok)
				{
					txResult = txResult2;
					break;
				}
				if (!op.Write)
				{
					num += op.ReadLen;
				}
			}
		}
		if (flag)
		{
			TxResult txResult3 = _backend.PortSelect(port);
			if (txResult3 != TxResult.Ok)
			{
				RgbLog.Once("smbus:piix4:restore", "smbus: piix4 port restore failed " + txResult3);
			}
		}
		return txResult;
	}

	private TxResult Interpret(byte addr7, TxResult result, IReadOnlyList<SmbusOp> ops, SmbusDeviceHandle? dev)
	{
		switch (result)
		{
		case TxResult.Ok:
			if (dev == null)
			{
				lock (_sync)
				{
					_evidence[addr7] = ((!_evidence.TryGetValue(addr7, out var value)) ? 1 : (value + 1));
				}
			}
			else if (dev.Promoted)
			{
				foreach (SmbusOp op in ops)
				{
					if (op.Write)
					{
						dev.HealthObj.Activated();
						break;
					}
				}
			}
			return result;
		case TxResult.Aborted:
			return result;
		case TxResult.Denied:
			RgbLog.Once("smbus:backend:denied", "smbus: backend refused 0x" + addr7.ToString("X2"));
			return result;
		case TxResult.Nack:
		case TxResult.Timeout:
		case TxResult.Busy:
		case TxResult.BusError:
			if (dev != null)
			{
				if (dev.Promoted && dev.HealthObj.State == DeviceHealthState.Active)
				{
					int num = dev.TransientStrike(_clock.NowMs);
					if (num < 8)
					{
						int num2 = (int)Math.Min(5000L, 200L << Math.Min(num - 1, 16));
						RgbLog.Info("smbus: transient " + result.ToString() + " at 0x" + addr7.ToString("X2") + " (" + num + "/" + 8 + " in 60s), retried in " + num2 + "ms");
						dev.SetBackoff(_clock.NowMs + num2);
						dev.NoteTransientDrop(_clock.NowMs + num2);
						return result;
					}
				}
				FailDevice(dev, result, "addr 0x" + addr7.ToString("X2"));
			}
			return result;
		default:
			_bus.Close("programming_error");
			RgbLog.Once("smbus:programming", "smbus: programming error " + result.ToString() + " at 0x" + addr7.ToString("X2") + ", transport closed");
			return TxResult.ProgrammingError;
		}
	}

	private void FailDevice(SmbusDeviceHandle dev, TxResult r, string detail)
	{
		dev.HealthObj.Fail(r, detail);
		if (!dev.HealthObj.Usable)
		{
			RemovePermit(dev.Address);
		}
	}

	private static bool ShapeOk(in SmbusOp op)
	{
		int num = op.Data?.Length ?? 0;
		switch (op.Protocol)
		{
		case SmbusProtocol.ByteData:
			if (!op.Write)
			{
				if (num == 0)
				{
					return op.ReadLen == 1;
				}
				return false;
			}
			if (num == 1)
			{
				return op.ReadLen == 0;
			}
			return false;
		case SmbusProtocol.WordData:
			if (!op.Write)
			{
				if (num == 0)
				{
					return op.ReadLen == 2;
				}
				return false;
			}
			if (num == 2)
			{
				return op.ReadLen == 0;
			}
			return false;
		case SmbusProtocol.BlockData:
			if (!op.Write)
			{
				if (num == 0 && op.ReadLen >= 1)
				{
					return op.ReadLen <= 32;
				}
				return false;
			}
			if (num >= 1 && num <= 32)
			{
				return op.ReadLen == 0;
			}
			return false;
		default:
			return false;
		}
	}

	internal DetectionScope BeginDetectionScope(Func<bool> allowed)
	{
		if (_detectionScope != null)
		{
			throw new InvalidOperationException("ProgrammingError: nested SMBus detection scope");
		}
		return _detectionScope = new DetectionScope(this, allowed);
	}

	private SmbusDeviceHandle TrackDetectionHandle(SmbusDeviceHandle handle)
	{
		_detectionScope?.Track(handle);
		return handle;
	}
}
