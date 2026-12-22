using System.Collections.Generic;
using ONYX.Rgb;

namespace ONYX.NetworkHelper.Lighting.Drivers;

public sealed class LegacyCorsairDramDevice : IRgbDevice
{
	internal static readonly RgbDeviceCaps DeviceCaps = new RgbDeviceCaps(RgbClass.SmbusRam, RgbHwModes.None, 0, HwSpeed: false, HwBrightness: false, PreferHwForFree: false, ReadOnly: true);

	private readonly SmbusDeviceHandle _handle;

	private readonly RgbZone[] _zones;

	public string Id => DeviceIdFor(_handle.Address);

	public RgbFamily Family => RgbFamily.LegacyCorsairDram;

	public RgbBusKind Bus => RgbBusKind.Smbus;

	public string Brand => "corsair";

	public string Name => "Corsair Vengeance RGB (original, identity only)";

	public RgbDeviceCaps Caps => DeviceCaps;

	public IReadOnlyList<RgbZone> Zones => _zones;

	public IRgbPortControl Port => _handle;

	public string FieldLine { get; }

	public string Reason => "persistence_unverified";

	internal LegacyCorsairDramDevice(SmbusDeviceHandle handle, string fieldLine)
	{
		_handle = handle;
		FieldLine = fieldLine;
		_zones = new RgbZone[1]
		{
			new RgbZone(RgbGroup.Ram, RgbZoneKind.RamStick, handle.Address - 88, 1)
		};
	}

	public static string DeviceIdFor(byte address)
	{
		return "ram:legacy-corsair:" + (address - 88);
	}

	public void Apply(RgbOutput output)
	{
	}

	public void Reinit(RgbReinitReason reason)
	{
	}

	public void Close()
	{
	}
}
