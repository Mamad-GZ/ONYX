using System;
using System.Collections.Generic;

namespace ONYX.Rgb;

public sealed class RateGate
{
	private readonly object _sync = new object();

	private readonly int _minIntervalMs;

	private readonly int _maxPerSecond;

	private readonly Queue<long> _passes = new Queue<long>();

	private readonly Queue<long> _attempts = new Queue<long>();

	private long _lastPass = long.MinValue;

	private bool _tripped;

	public bool Tripped
	{
		get
		{
			lock (_sync)
			{
				return _tripped;
			}
		}
	}

	public int Dropped { get; private set; }

	public RateGate(int minIntervalMs, int maxPerSecond)
	{
		_minIntervalMs = Math.Max(0, minIntervalMs);
		_maxPerSecond = maxPerSecond;
	}

	public bool TryPass(long nowMs)
	{
		lock (_sync)
		{
			_attempts.Enqueue(nowMs);
			while (_attempts.Count > 0 && nowMs - _attempts.Peek() >= 10000)
			{
				_attempts.Dequeue();
			}
			long num = Budget10();
			if (num > 0 && _attempts.Count > 2 * num)
			{
				_tripped = true;
			}
			while (_attempts.Count > 100000)
			{
				_attempts.Dequeue();
			}
			while (_passes.Count > 0 && nowMs - _passes.Peek() >= 1000)
			{
				_passes.Dequeue();
			}
			bool flag = true;
			if (_minIntervalMs > 0 && _lastPass != long.MinValue && nowMs - _lastPass < _minIntervalMs)
			{
				flag = false;
			}
			if (flag && _maxPerSecond > 0 && _passes.Count >= _maxPerSecond)
			{
				flag = false;
			}
			if (!flag)
			{
				Dropped++;
				return false;
			}
			_passes.Enqueue(nowMs);
			_lastPass = nowMs;
			return true;
		}
	}

	private long Budget10()
	{
		long num = long.MaxValue;
		if (_maxPerSecond > 0)
		{
			num = Math.Min(num, (long)_maxPerSecond * 10L);
		}
		if (_minIntervalMs > 0)
		{
			num = Math.Min(num, 10000 / _minIntervalMs);
		}
		if (num != long.MaxValue)
		{
			return Math.Max(1L, num);
		}
		return 0L;
	}
}
