using System;

namespace ONYX.NetworkHelper.Lighting.Transports;

internal interface IUsbHubIo : IDisposable
{
	bool Begin(uint code, nint buffer, int input, int output, out bool pending, out int error);

	bool Wait(int ms);

	void Cancel();

	bool Result(out int transferred, out int error);
}
