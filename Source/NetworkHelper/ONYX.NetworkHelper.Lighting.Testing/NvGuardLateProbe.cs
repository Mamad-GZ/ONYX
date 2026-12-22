using System;
using ONYX.Rgb;

namespace ONYX.NetworkHelper.Lighting.Testing;

internal sealed class NvGuardLateProbe
{
	public NvGuardLateProbe()
	{
		_ = Environment.TickCount64;
		RgbHardwareGuard.OnConstruct("probe");
	}
}
