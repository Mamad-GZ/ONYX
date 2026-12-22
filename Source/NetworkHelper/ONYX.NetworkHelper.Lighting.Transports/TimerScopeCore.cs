using ONYX.Rgb;

namespace ONYX.NetworkHelper.Lighting.Transports;

internal sealed class TimerScopeCore : ISmbusTimerScope
{
	private readonly TimerRequestLedger _ledger;

	private readonly object _sync = new object();

	private bool _on;

	public bool On
	{
		get
		{
			lock (_sync)
			{
				return _on;
			}
		}
	}

	public TimerScopeCore(TimerRequestLedger ledger)
	{
		_ledger = ledger;
	}

	public void Want(bool on)
	{
		lock (_sync)
		{
			if (on != _on)
			{
				if (on)
				{
					_on = _ledger.Add();
					return;
				}
				_ledger.Remove();
				_on = false;
			}
		}
	}
}
