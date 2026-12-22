using System;

namespace ONYX.Rgb;

public interface ITlLcdDevice
{
	TlLcdIdentity? ReadIdentity(out string? error);

	string? Configure(int brightness, int rotation, Func<bool>? cancelled = null);

	string? SendFrame(byte[] jpeg, bool streaming = true, Func<bool>? cancelled = null);
}
