using System;
using ONYX.NetworkHelper.Lighting.Host;
using ONYX.NetworkHelper.Lighting.Transports;
using ONYX.Rgb;

namespace ONYX.NetworkHelper.Lighting.Drivers;

internal sealed class S40GPort : IRgbPortControl, IRgbFrameDropSource, IDisposable
{
	private readonly IS40GIdentityIo _io;

	private readonly S40GProfile _profile;

	private readonly HoldGate _hold;

	private readonly string _id;

	private readonly Func<bool, bool> _allowed;

	private bool _burst;

	private bool _closed;

	private bool _dropped;

	private readonly IRgbClock _clock;

	private long _retryAt;

	internal const int OwnershipRetryMs = 1000;

	private int _writes;

	internal string Failure { get; private set; } = "none";

	public DeviceHealthState Health { get; private set; } = DeviceHealthState.Identified;

	internal S40GPort(IS40GIdentityIo io, S40GProfile profile, string id, HoldGate hold, Func<bool, bool> allowed, IRgbClock clock)
	{
		_io = io;
		_profile = profile;
		_id = id;
		_hold = hold;
		_allowed = allowed;
		_clock = clock;
	}

	public bool BeginBurst(long revision)
	{
		_burst = false;
		_writes = 0;
		_dropped = false;
		bool flag = _closed;
		if (!flag)
		{
			DeviceHealthState health = Health;
			bool flag2 = (uint)(health - 4) <= 1u;
			flag = flag2;
		}
		if (flag)
		{
			return false;
		}
		if (!_allowed(arg: true))
		{
			DeferOwnership();
			return false;
		}
		return _burst = _hold.TryBeginBurst(_id, revision);
	}

	public void EndBurst()
	{
		_burst = false;
	}

	private void DeferOwnership()
	{
		_dropped = true;
		_retryAt = ((_clock.NowMs > 9223372036854774807L) ? long.MaxValue : (_clock.NowMs + 1000));
	}

	public bool TakeFrameDrop(out long retryAtMs)
	{
		retryAtMs = _retryAt;
		bool dropped = _dropped;
		_dropped = false;
		return dropped;
	}

	internal TxResult Write(S40GRequest request)
	{
		if (_closed)
		{
			return TxResult.TransportClosed;
		}
		if (Health == DeviceHealthState.Disabled)
		{
			return TxResult.DeviceDisabled;
		}
		if (!_burst)
		{
			return TxResult.Held;
		}
		if (!_allowed(arg: false))
		{
			DeferOwnership();
			return TxResult.Held;
		}
		if (_writes >= 4)
		{
			return TxResult.RateLimited;
		}
		if (!S40GControlProtocol.Allowed(_profile, request))
		{
			return TxResult.ShapeRefused;
		}
		_writes++;
		S40GReply s40GReply;
		try
		{
			s40GReply = _io.Execute(request);
		}
		catch (Exception ex)
		{
			return Fault("exception_" + ex.GetType().Name);
		}
		if (!S40GControlProtocol.Completion(s40GReply, request, out string why))
		{
			return Fault(s40GReply.Ok ? why : S40GIdentityProtocol.Token(s40GReply.Result));
		}
		Health = DeviceHealthState.Active;
		return TxResult.Ok;
	}

	private TxResult Fault(string why)
	{
		Failure = why;
		Health = DeviceHealthState.Disabled;
		_burst = false;
		_dropped = false;
		RgbLog.Once("s40g:terminal:" + _id, "transport storage terminal device=" + _id + " result=" + why + " retry_writes=0 physical_state=unknown");
		return TxResult.BusError;
	}

	public void Dispose()
	{
		if (!_closed)
		{
			_closed = true;
			_burst = false;
			Health = DeviceHealthState.Lost;
			_io.Dispose();
		}
	}
}
