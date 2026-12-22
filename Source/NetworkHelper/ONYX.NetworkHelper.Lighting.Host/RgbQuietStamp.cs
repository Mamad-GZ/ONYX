using System.Threading;
using ONYX.Rgb;

namespace ONYX.NetworkHelper.Lighting.Host;

internal sealed class RgbQuietStamp
{
	private const long Never = long.MinValue;

	private readonly IRgbClock _clock;

	private long _lastMs = long.MinValue;

	public RgbQuietStamp(IRgbClock clock)
	{
		_clock = clock;
	}

	public void Note()
	{
		try
		{
			Interlocked.Exchange(ref _lastMs, _clock.NowMs);
		}
		catch
		{
		}
	}

	public long RemainingMs(long nowMs)
	{
		long num = Interlocked.Read(in _lastMs);
		if (num == long.MinValue)
		{
			return 0L;
		}
		long num2 = num + 5000 - nowMs;
		if (num2 <= 0)
		{
			return 0L;
		}
		return num2;
	}
}
