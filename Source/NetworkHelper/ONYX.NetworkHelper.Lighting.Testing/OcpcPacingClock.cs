using System;
using ONYX.Rgb;
using ONYX.Rgb.Testing;

namespace ONYX.NetworkHelper.Lighting.Testing;

internal sealed class OcpcPacingClock : IRgbClock
{
	private readonly FakeClock _clock = new FakeClock(1000000L);

	internal Action? AfterSleep;

	public long NowMs => _clock.NowMs;

	public DateTime UtcNow => _clock.UtcNow;

	internal void Advance(long milliseconds)
	{
		_clock.Advance(milliseconds);
	}

	public void Sleep(int milliseconds)
	{
		_clock.Sleep(milliseconds);
		AfterSleep?.Invoke();
	}
}
