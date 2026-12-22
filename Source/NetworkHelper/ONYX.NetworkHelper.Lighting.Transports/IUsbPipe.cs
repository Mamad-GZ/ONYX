using System;

namespace ONYX.NetworkHelper.Lighting.Transports;

public interface IUsbPipe : IDisposable
{
	bool Write(byte[] frame);

	int Read(byte[] buffer, int timeoutMs);
}
