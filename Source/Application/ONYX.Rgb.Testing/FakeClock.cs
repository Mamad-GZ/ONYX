using System;
using System.Threading;

namespace ONYX.Rgb.Testing;

public sealed class FakeClock : IRgbClock
{
	private long _nowMs;

	public long NowMs => Interlocked.Read(ref _nowMs);

	public DateTime UtcNow { get; set; } = new DateTime(2026, 9, 26, 0, 0, 0, DateTimeKind.Utc);


	public long SleptMs { get; private set; }

	public FakeClock(long startMs = 1000000L)
	{
		_nowMs = startMs;
	}

	public void Advance(long ms)
	{
		Interlocked.Add(ref _nowMs, ms);
		UtcNow = UtcNow.AddMilliseconds(ms);
	}

	public void Sleep(int ms)
	{
		if (ms > 0)
		{
			SleptMs += ms;
			Advance(ms);
		}
	}
}
