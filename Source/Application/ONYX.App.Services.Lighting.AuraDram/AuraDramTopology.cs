using System.IO;
using System.Linq;
using ONYX.Rgb;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services.Lighting.AuraDram;

internal static class AuraDramTopology
{
	internal const int MaxDevices = 32;

	internal const int MaxDeviceLeds = 1024;

	internal const int MaxTotalLeds = 4800;

	internal static RgbGroup Group(uint type)
	{
		return type switch
		{
			65536u => RgbGroup.Mb, 
			69632u => RgbGroup.Argb, 
			131072u => RgbGroup.Gpu, 
			458752u => RgbGroup.Ram, 
			_ => throw new InvalidDataException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EzB()), 
		};
	}

	internal static void Validate(AuraDramInfo[] devices)
	{
		int num = devices.Length;
		if (num < 1 || num > 32 || false || devices.Select((AuraDramInfo d) => d.Id).Distinct().Count() != devices.Length || devices.Any(delegate(AuraDramInfo d)
		{
			int leds = d.Leds;
			return leds < 1 || leds > 1024 || false || string.IsNullOrWhiteSpace(d.Name) || d.Name.Length > 512;
		}) || devices.Sum((AuraDramInfo d) => d.Leds) > 4800)
		{
			throw new InvalidDataException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ezb());
		}
		foreach (AuraDramInfo auraDramInfo in devices)
		{
			if (Group(auraDramInfo.Type) == RgbGroup.Ram && auraDramInfo.Leds > 300)
			{
				throw new InvalidDataException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EzC());
			}
		}
		num = devices.Count((AuraDramInfo d) => d.Type == 458752);
		if (num < 1 || num > 16)
		{
			throw new InvalidDataException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ezc());
		}
	}
}
