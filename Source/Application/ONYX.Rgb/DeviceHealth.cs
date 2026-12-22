using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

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
			if ((uint)State <= 2u)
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
			if (_state != 0)
			{
				return;
			}
			_state = DeviceHealthState.Rejected;
		}
		RgbLog.Once(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Qp() + DeviceId, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.QQ() + DeviceId + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cz() + reason);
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
			RgbLog.Once(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Qq() + DeviceId, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.QR() + DeviceId + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cz() + r.ToString() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET() + detail);
		}
		else
		{
			RgbLog.Once(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Qp() + DeviceId, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.QQ() + DeviceId + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cz() + r.ToString() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET() + detail);
		}
	}

	public void Lose()
	{
		lock (_sync)
		{
			if ((uint)_state <= 2u)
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
