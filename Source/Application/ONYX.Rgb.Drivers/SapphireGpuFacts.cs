namespace ONYX.Rgb.Drivers;

public sealed class SapphireGpuFacts
{
	public GpuBusKey Bus { get; }

	public SapphireV3Snapshot Snapshot { get; }

	public bool External => Snapshot.External == 1;

	public RgbDeviceCaps Caps => SapphireGpuFamily.Caps;

	public GpuRegisterPolicy Policy => SapphireV3WritePolicy.Instance;

	internal SapphireGpuFacts(GpuBusKey bus, SapphireV3Snapshot snapshot)
	{
		Bus = bus;
		Snapshot = snapshot;
	}
}
