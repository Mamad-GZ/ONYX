using System;

namespace ONYX.NetworkHelper.Lighting.Host;

public interface IRgbDeviceArrival : IDisposable
{
	event Action<string, bool>? Changed;

	void Start();
}
