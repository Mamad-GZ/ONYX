using System;

namespace ONYX.Rgb;

internal sealed class TlLcdWirelessClockException : InvalidOperationException
{
	public TlLcdWirelessClockException()
		: base("clock_exhausted")
	{
	}
}
