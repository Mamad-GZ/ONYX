using System;

namespace ONYX.Rgb;

public interface ITlLcdLink : IDisposable
{
	bool Write(byte[] report);

	byte[]? Read(int timeoutMs);
}
