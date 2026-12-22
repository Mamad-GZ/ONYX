using System;

namespace ONYX.App.Services;

internal static class MemOffsetUnits
{
	internal static int DisplayMhz(int offsetKhz)
	{
		return DisplayMhz(offsetKhz, GpuInfo.Primary);
	}

	internal static int DisplayMhz(int offsetKhz, GpuVendor vendor)
	{
		double num = (double)offsetKhz / 1000.0;
		if (vendor != GpuVendor.Amd)
		{
			num /= 2.0;
		}
		return (int)Math.Round(num, MidpointRounding.AwayFromZero);
	}
}
