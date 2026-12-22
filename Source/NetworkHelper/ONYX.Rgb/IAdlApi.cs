using System;

namespace ONYX.Rgb;

public interface IAdlApi
{
	int CreateContext(int enumConnectedAdapters, int threadingModel);

	int AdapterCount(out int count);

	int AdapterInfo(int count, out byte[] records, out int stride);

	int WriteAndReadI2C(int adapterIndex, in AdlI2cRecord request, Span<byte> buffer);

	void Destroy();
}
