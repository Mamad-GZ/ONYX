using System;
using System.Collections.Generic;

namespace ONYX.Rgb.Drivers;

internal sealed class AsusGpuPacer
{
	public const int WindowMs = 1000;

	public const int Budget = 80;

	private readonly IRgbClock _clock;

	private readonly Queue<long> _stamps = new Queue<long>();

	public AsusGpuPacer(IRgbClock clock)
	{
		_clock = clock;
	}

	public void Before(int calls)
	{
		long nowMs = _clock.NowMs;
		Prune(nowMs);
		while (_stamps.Count > 0 && _stamps.Count + calls > 80)
		{
			long num = _stamps.Peek() + 1000 - nowMs;
			if (num > 0)
			{
				_clock.Sleep((int)Math.Min(num, 1000L));
			}
			nowMs = _clock.NowMs;
			Prune(nowMs);
		}
		for (int i = 0; i < calls; i++)
		{
			_stamps.Enqueue(nowMs);
		}
	}

	private void Prune(long now)
	{
		while (_stamps.Count > 0 && now - _stamps.Peek() >= 1000)
		{
			_stamps.Dequeue();
		}
	}
}
