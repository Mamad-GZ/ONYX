namespace ONYX.Rgb;

public sealed class DeviceHealth
{
	public const int MaxRevives = 3;

	private readonly object _sync = new object();

	private readonly BusHealth _bus;

	private DeviceHealthState _state;

	private int _revives;

	public string DeviceId { get; }

	public DeviceHealthState State
	{
		get
		{
			lock (_sync)
			{
				return _state;
			}
		}
	}

	public bool Usable
	{
		get
		{
			DeviceHealthState state = State;
			if ((uint)state <= 2u)
			{
				return true;
			}
			return false;
		}
	}

	public DeviceHealth(string deviceId, BusHealth bus)
	{
		DeviceId = deviceId;
		_bus = bus;
	}

	public void Identified()
	{
		lock (_sync)
		{
			if (_state == DeviceHealthState.Unknown)
			{
				_state = DeviceHealthState.Identified;
			}
		}
	}

	public void Activated()
	{
		lock (_sync)
		{
			if (_state == DeviceHealthState.Identified)
			{
				_state = DeviceHealthState.Active;
			}
		}
	}

	public void Reject(string reason)
	{
		lock (_sync)
		{
			if (_state != DeviceHealthState.Unknown)
			{
				return;
			}
			_state = DeviceHealthState.Rejected;
		}
		RgbLog.Once("health:reject:" + DeviceId, "reject " + DeviceId + ": " + reason);
	}

	public void Fail(TxResult r, string detail)
	{
		bool flag;
		lock (_sync)
		{
			switch (_state)
			{
			default:
				return;
			case DeviceHealthState.Identified:
			case DeviceHealthState.Active:
				_state = DeviceHealthState.Disabled;
				flag = true;
				break;
			case DeviceHealthState.Unknown:
				_state = DeviceHealthState.Rejected;
				flag = false;
				break;
			}
		}
		if (flag)
		{
			_bus.CountDisable();
			RgbLog.Once("health:disable:" + DeviceId, "disabled " + DeviceId + ": " + r.ToString() + " " + detail);
		}
		else
		{
			RgbLog.Once("health:reject:" + DeviceId, "reject " + DeviceId + ": " + r.ToString() + " " + detail);
		}
	}

	public void Lose()
	{
		lock (_sync)
		{
			DeviceHealthState state = _state;
			if ((uint)state <= 2u)
			{
				_state = DeviceHealthState.Lost;
			}
		}
	}

	public bool TryRevive()
	{
		lock (_sync)
		{
			if (_state != DeviceHealthState.Lost || _revives >= 3)
			{
				return false;
			}
			_revives++;
			_state = DeviceHealthState.Unknown;
			return true;
		}
	}
}
