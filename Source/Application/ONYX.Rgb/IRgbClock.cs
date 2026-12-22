using System;

namespace ONYX.Rgb;

public interface IRgbClock
{
	long NowMs { get; }

	long NowUs => NowMs * 1000;

	DateTime UtcNow { get; }

	void Sleep(int ms);
}
