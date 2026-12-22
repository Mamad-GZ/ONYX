namespace ONYX.Rgb.Drivers;

public sealed class ZotacGpuFacts
{
	public string Variant { get; }

	public GpuBusKey Bus { get; }

	public string Version { get; }

	public int Zones { get; }

	public bool External { get; }

	public ZotacLook? Seed { get; }

	public RgbDeviceCaps Caps { get; }

	public GpuRegisterPolicy Policy { get; }

	internal ZotacGpuFacts(string variant, GpuBusKey bus, string version, int zones, bool external, ZotacLook? seed)
	{
		Variant = variant;
		Bus = bus;
		Version = version;
		Zones = zones;
		External = external;
		Seed = seed;
		Caps = ZotacGpuFamily.CapsFor(variant);
		Policy = new ZotacGpuWritePolicy(variant);
	}
}
