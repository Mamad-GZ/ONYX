using System;

namespace ONYX.Rgb;

public interface ILianLiLink : IDisposable
{
	bool Write(byte[] report);

	byte[]? Read(bool big, int timeoutMs);
}
