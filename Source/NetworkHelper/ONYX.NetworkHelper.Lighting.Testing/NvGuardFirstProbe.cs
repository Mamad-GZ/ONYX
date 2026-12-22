using System;
using ONYX.Rgb;

namespace ONYX.NetworkHelper.Lighting.Testing;

internal sealed class NvGuardFirstProbe
{
	public NvGuardFirstProbe()
	{
		RgbHardwareGuard.OnConstruct("probe");
		_ = Environment.TickCount64;
	}
}
