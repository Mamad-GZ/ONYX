using System;

namespace ONYX.NetworkHelper.Lighting.Transports;

internal sealed class TimerRequestLedger
{
	private readonly Func<bool> _begin;

	private readonly Action _end;

	private readonly object _sync = new object();

	private int _refs;

	public int Refs
	{
		get
		{
			lock (_sync)
			{
				return _refs;
			}
		}
	}

	public TimerRequestLedger(Func<bool> begin, Action end)
	{
		_begin = begin;
		_end = end;
	}

	public bool Add()
	{
		lock (_sync)
		{
			if (_refs == 0 && !_begin())
			{
				return false;
			}
			_refs++;
			return true;
		}
	}

	public void Remove()
	{
		lock (_sync)
		{
			if (_refs != 0)
			{
				_refs--;
				if (_refs == 0)
				{
					_end();
				}
			}
		}
	}
}
