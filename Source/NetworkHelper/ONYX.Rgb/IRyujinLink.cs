using System;

namespace ONYX.Rgb;

public interface IRyujinLink : IDisposable
{
	bool Send(byte[] report);

	byte[]? Read(int timeoutMs);

	bool Bulk(byte[] chunk);
}
