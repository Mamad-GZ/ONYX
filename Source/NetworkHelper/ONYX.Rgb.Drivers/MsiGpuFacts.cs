namespace ONYX.Rgb.Drivers;

public sealed class MsiGpuFacts
{
	public bool V2 { get; }

	public bool V1StartFlag { get; }

	public GpuBusKey Bus { get; }

	public byte Reg22 { get; }

	public RgbDeviceCaps Caps { get; }

	public GpuRegisterPolicy Policy { get; }

	internal MsiGpuFacts(bool v2, GpuBusKey bus, byte reg22, bool v1StartFlag)
	{
		V2 = v2;
		Bus = bus;
		Reg22 = reg22;
		Caps = ((bus.Type == GpuBusType.Amd) ? MsiGpuFamily.CapsFor(v2) with
		{
			Class = RgbClass.GpuAmd,
			StreamMaxFps = 0
		} : MsiGpuFamily.CapsFor(v2));
		V1StartFlag = v1StartFlag;
		Policy = new MsiGpuWritePolicy(v2, v1StartFlag);
	}
}
