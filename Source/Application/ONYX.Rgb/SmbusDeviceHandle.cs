using System;
using System.Collections.Generic;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.Rgb;

public sealed class SmbusDeviceHandle : IRgbPortControl, IRgbFrameDropSource
{
	internal const long NoRetry = long.MinValue;

	private readonly GuardedSmbus _bus;

	private readonly HoldGate _hold;

	private readonly RgbDeviceCaps _caps;

	private readonly object _frameSync = new object();

	private readonly Queue<(long At, long Epoch)> _frames = new Queue<(long, long)>();

	private int _frameCapAnimate = 4;

	private int _frameCapHold = 1;

	private bool _dropPending;

	private long _retryAtMs = long.MinValue;

	private long _burstRev = long.MinValue;

	private bool _burstWrote;

	private long _refundRev = long.MinValue;

	private long _refundEpoch = long.MinValue;

	private bool _frameOpen;

	private bool _frameCounted;

	private readonly Queue<long> _strikes = new Queue<long>();

	private long _backoffUntil = long.MinValue;

	public byte Address { get; }

	public string DeviceId { get; }

	public RgbDeviceCaps Caps => _caps;

	internal SmbusRegisterPolicy Policy { get; private set; }

	internal bool Promoted { get; private set; }

	internal bool BurstOpen { get; private set; }

	internal RateGate Rate { get; private set; }

	internal int FramesDropped { get; private set; }

	internal DeviceHealth HealthObj { get; }

	public DeviceHealthState Health => HealthObj.State;

	bool IRgbFrameDropSource.TakeFrameDrop(out long retryAtMs)
	{
		return TakeFrameDrop(out retryAtMs);
	}

	internal SmbusDeviceHandle(GuardedSmbus bus, byte addr7, SmbusRegisterPolicy policy, RgbDeviceCaps caps, string deviceId, DeviceHealth health, HoldGate hold, IRgbClock clock)
	{
		_bus = bus;
		Address = addr7;
		Policy = policy;
		_caps = caps;
		DeviceId = deviceId;
		HealthObj = health;
		_hold = hold;
		Rate = new RateGate(0, 100);
		health.Identified();
	}

	internal void SetBackoff(long untilMs)
	{
		lock (_strikes)
		{
			_backoffUntil = untilMs;
		}
	}

	internal bool BackoffUntil(out long untilMs)
	{
		lock (_strikes)
		{
			untilMs = _backoffUntil;
			return untilMs != long.MinValue;
		}
	}

	internal int TransientStrike(long now)
	{
		lock (_strikes)
		{
			while (_strikes.Count > 0 && now - _strikes.Peek() >= 60000)
			{
				_strikes.Dequeue();
			}
			_strikes.Enqueue(now);
			return _strikes.Count;
		}
	}

	public TxResult ReadByteData(byte reg, out byte value)
	{
		Span<byte> readInto = stackalloc byte[1];
		TxResult txResult = _bus.Run(Address, new SmbusOp[1] { SmbusOp.ReadByteData(reg) }, readInto, this);
		value = (byte)((txResult == TxResult.Ok) ? readInto[0] : 0);
		return txResult;
	}

	public TxResult Execute(SmbusBatch batch, Span<byte> readInto = default(Span<byte>))
	{
		if (batch == null)
		{
			return TxResult.ProgrammingError;
		}
		return _bus.Run(Address, batch.Ops, readInto, this);
	}

	public void Promote(SmbusRegisterPolicy activePolicy, int frameAuxiliaryCallsPerSecond = 0)
	{
		if (!TryPromote(activePolicy, frameAuxiliaryCallsPerSecond))
		{
			throw new InvalidOperationException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fn());
		}
	}

	internal bool TryPromote(SmbusRegisterPolicy activePolicy, int frameAuxiliaryCallsPerSecond = 0)
	{
		if (!_bus.DetectionAdmissionAllowed)
		{
			return false;
		}
		if (activePolicy == null)
		{
			throw new ArgumentNullException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eta());
		}
		if (Promoted)
		{
			throw new InvalidOperationException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.etE());
		}
		if (!HealthObj.Usable)
		{
			throw new InvalidOperationException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ete());
		}
		Policy = activePolicy;
		Promoted = true;
		int num = ((_caps.Class == RgbClass.SmbusRam && _caps.StreamMaxFps == 30) ? Math.Clamp(frameAuxiliaryCallsPerSecond, 0, 2) : ((_caps.Class == RgbClass.SmbusRam && _caps.StreamMaxFps == 4 && activePolicy is ISmbusFrameCallBudget smbusFrameCallBudget) ? Math.Clamp(frameAuxiliaryCallsPerSecond, 0, Math.Clamp(smbusFrameCallBudget.AuxiliaryCallsPerSecond, 0, 20)) : 0));
		Rate = new RateGate(0, Math.Max(_caps.StreamMaxFps, 4) * 8 + num);
		int val = ((_caps.StreamMaxFps > 0) ? Math.Min(_caps.StreamMaxFps, 30) : 4);
		_frameCapAnimate = Math.Max(1, val);
		_frameCapHold = Math.Max(1, Math.Min(_frameCapAnimate, 1));
		return true;
	}

	internal bool TryPassRate(long nowMs, bool writes, out bool tripped)
	{
		RateGate rate = Rate;
		bool flag = rate.TryPass(nowMs);
		tripped = rate.Tripped;
		if (!flag || !Promoted || !writes)
		{
			return flag;
		}
		lock (_frameSync)
		{
			if (_frameOpen && _frameCounted)
			{
				return true;
			}
			while (_frames.Count > 0 && nowMs - _frames.Peek().At >= 1000)
			{
				_frames.Dequeue();
			}
			long epoch = _hold.Epoch;
			bool flag2 = _hold.Policy == RgbPolicy.Animate;
			int num = (flag2 ? _frameCapAnimate : _frameCapHold);
			int num2 = 0;
			foreach (var frame in _frames)
			{
				if (flag2 || frame.Epoch == epoch)
				{
					num2++;
				}
			}
			if (num2 >= num)
			{
				FramesDropped++;
				int num3 = num2 - num;
				long retryAtMs = nowMs + 1;
				foreach (var frame2 in _frames)
				{
					if ((flag2 || frame2.Epoch == epoch) && num3-- == 0)
					{
						retryAtMs = frame2.At + 1000;
						break;
					}
				}
				_dropPending = true;
				_retryAtMs = retryAtMs;
				if (!flag2 && BurstOpen && !_burstWrote)
				{
					_refundRev = _burstRev;
					_refundEpoch = epoch;
				}
				return false;
			}
			_frames.Enqueue((nowMs, epoch));
			if (_frameOpen)
			{
				_frameCounted = true;
			}
			_dropPending = false;
			_retryAtMs = long.MinValue;
			if (BurstOpen)
			{
				_burstWrote = true;
			}
			return true;
		}
	}

	internal void NoteTransientDrop(long retryAtMs)
	{
		lock (_frameSync)
		{
			_dropPending = true;
			_retryAtMs = retryAtMs;
		}
	}

	internal bool TakeFrameDrop(out long retryAtMs)
	{
		lock (_frameSync)
		{
			retryAtMs = _retryAtMs;
			if (!_dropPending)
			{
				return false;
			}
			_dropPending = false;
			_retryAtMs = long.MinValue;
			return true;
		}
	}

	public bool BeginBurst(long revision)
	{
		lock (_frameSync)
		{
			bool flag = (_refundRev == revision && revision != long.MinValue && _hold.Policy != 0 && _refundEpoch == _hold.Epoch) || _hold.TryBeginBurst(DeviceId, revision);
			_refundRev = long.MinValue;
			_refundEpoch = long.MinValue;
			_burstRev = revision;
			_burstWrote = false;
			BurstOpen = flag;
			return flag;
		}
	}

	public void EndBurst()
	{
		lock (_frameSync)
		{
			BurstOpen = false;
		}
	}

	public void BeginFrame()
	{
		lock (_frameSync)
		{
			_frameOpen = true;
			_frameCounted = false;
		}
	}

	public void EndFrame()
	{
		lock (_frameSync)
		{
			_frameOpen = false;
			_frameCounted = false;
		}
	}
}
