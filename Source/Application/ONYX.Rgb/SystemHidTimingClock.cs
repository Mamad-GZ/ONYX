using System.Diagnostics;

namespace ONYX.Rgb;

public sealed class SystemHidTimingClock : IHidTimingClock
{
	public static readonly SystemHidTimingClock Instance = new SystemHidTimingClock();

	public long NowUs
	{
		get
		{
			long timestamp = Stopwatch.GetTimestamp();
			long frequency = Stopwatch.Frequency;
			return timestamp / frequency * 1000000 + timestamp % frequency * 1000000 / frequency;
		}
	}

	private SystemHidTimingClock()
	{
	}
}
