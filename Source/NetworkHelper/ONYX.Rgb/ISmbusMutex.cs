using System;

namespace ONYX.Rgb;

public interface ISmbusMutex : IDisposable
{
	SmbusMutexWait Acquire(int timeoutMs);

	void Release();
}
