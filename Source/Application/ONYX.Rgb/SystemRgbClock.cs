using System;
using System.Diagnostics;
using System.Threading;

namespace ONYX.Rgb;

public sealed class SystemRgbClock : IRgbClock
{
	public static readonly SystemRgbClock Instance = new SystemRgbClock();

	private static readonly Stopwatch Mono = Stopwatch.StartNew();

	public long NowMs => Mono.ElapsedMilliseconds;

	public long NowUs
	{
		get
		{
			long timestamp = Stopwatch.GetTimestamp();
			return timestamp / Stopwatch.Frequency * 1000000 + timestamp % Stopwatch.Frequency * 1000000 / Stopwatch.Frequency;
		}
	}

	public DateTime UtcNow => DateTime.UtcNow;

	private SystemRgbClock()
	{
	}

	public void Sleep(int ms)
	{
		if (ms > 0)
		{
			Thread.Sleep(ms);
		}
	}
}
