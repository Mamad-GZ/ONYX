using System;
using ONYX.Rgb;

namespace ONYX.NetworkHelper.Lighting.Testing;

internal sealed class NvGuardFieldInitProbe
{
	private readonly object _gate = new object();

	public NvGuardFieldInitProbe()
	{
		RgbHardwareGuard.OnConstruct("probe");
		GC.KeepAlive(_gate);
	}
}
