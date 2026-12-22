using System;

namespace ONYX.NetworkHelper.Lighting.Host;

public interface IRgbPowerEvents : IDisposable
{
	event Action<RgbPowerEvent>? Changed;

	void Start();
}
