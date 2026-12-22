using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services;

public sealed class ApiBreaker
{
	private static readonly HashSet<string> Exempt = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
	{
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.xI(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.xJ(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DqQ(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.xK(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dqq(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DqR(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Wi(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BGZ(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BGy(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Wj(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.WM(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Wn(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.xl(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dqr(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ZX(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DqS(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dqs(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DqT(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dqt(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DqU(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.vv()
	};

	private const string CanaryAction = "heartbeat";

	private static readonly TimeSpan OpenCanaryEvery = TimeSpan.FromMinutes(15.0);

	private static readonly TimeSpan ColdCanaryEvery = TimeSpan.FromMinutes(60.0);

	private static readonly TimeSpan ColdAfterOpenFor = TimeSpan.FromHours(2.0);

	private readonly string _label;

	private readonly object _gate = new object();

	private int _fails;

	private int _step;

	private DateTime _openSinceUtc = DateTime.MinValue;

	private DateTime _lastCanaryUtc = DateTime.MinValue;

	public int Step
	{
		get
		{
			lock (_gate)
			{
				return _step;
			}
		}
	}

	public int Failures
	{
		get
		{
			lock (_gate)
			{
				return _fails;
			}
		}
	}

	public ApiBreaker(string label)
	{
		_label = label;
	}

	public bool Allow(string action)
	{
		if (Exempt.Contains(action))
		{
			return true;
		}
		lock (_gate)
		{
			Recompute();
			if (_step <= 2)
			{
				return true;
			}
			if (!string.Equals(action, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.xm(), StringComparison.OrdinalIgnoreCase))
			{
				return false;
			}
			TimeSpan timeSpan = ((_step >= 4) ? ColdCanaryEvery : OpenCanaryEvery) - TimeSpan.FromSeconds(30.0);
			if (DateTime.UtcNow - _lastCanaryUtc < timeSpan)
			{
				return false;
			}
			_lastCanaryUtc = DateTime.UtcNow;
			return true;
		}
	}

	public void NoteSuccess()
	{
		int step;
		lock (_gate)
		{
			if (_fails == 0 && _step == 0)
			{
				return;
			}
			step = _step;
			_fails = 0;
			_step = 0;
			_openSinceUtc = DateTime.MinValue;
			_lastCanaryUtc = DateTime.MinValue;
		}
		if (step >= 3)
		{
			LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dqn() + _label + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DqO());
		}
	}

	public void NoteFailure()
	{
		int step;
		int step2;
		int fails;
		lock (_gate)
		{
			_fails++;
			step = _step;
			Recompute();
			step2 = _step;
			fails = _fails;
		}
		if (step2 != step)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(43, 4);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dqn());
			defaultInterpolatedStringHandler.AppendFormatted(_label);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dqo());
			defaultInterpolatedStringHandler.AppendFormatted(step);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vx());
			defaultInterpolatedStringHandler.AppendFormatted(step2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DqP());
			defaultInterpolatedStringHandler.AppendFormatted(fails);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
			LogService.Warn(defaultInterpolatedStringHandler.ToStringAndClear());
		}
	}

	public void Rearm(string reason)
	{
		bool flag;
		lock (_gate)
		{
			flag = _step >= 3;
			_fails = 0;
			_step = 0;
			_openSinceUtc = DateTime.MinValue;
			_lastCanaryUtc = DateTime.MinValue;
		}
		if (flag)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(22, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dqn());
			defaultInterpolatedStringHandler.AppendFormatted(_label);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dqp());
			defaultInterpolatedStringHandler.AppendFormatted(reason);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
			LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear());
		}
	}

	public int IntervalHintMs(int baseMs)
	{
		lock (_gate)
		{
			Recompute();
			return _step switch
			{
				0 => baseMs, 
				1 => _fails switch
				{
					1 => 15000, 
					2 => 30000, 
					_ => 60000, 
				}, 
				2 => baseMs, 
				3 => (int)OpenCanaryEvery.TotalMilliseconds, 
				_ => (int)ColdCanaryEvery.TotalMilliseconds, 
			};
		}
	}

	private void Recompute()
	{
		int fails = _fails;
		int num = ((fails > 8) ? ((fails > 20) ? 4 : 3) : ((fails > 3) ? 2 : ((fails != 0) ? 1 : 0)));
		int num2 = num;
		if (num2 >= 3)
		{
			if (_openSinceUtc == DateTime.MinValue)
			{
				_openSinceUtc = DateTime.UtcNow;
			}
			if (DateTime.UtcNow - _openSinceUtc >= ColdAfterOpenFor)
			{
				num2 = 4;
			}
		}
		else
		{
			_openSinceUtc = DateTime.MinValue;
		}
		_step = num2;
	}
}
