namespace ONYX.Rgb.Drivers;

public sealed class AsusGpuBindFacts
{
	public RgbDeviceCaps Caps { get; }

	public GpuRegisterPolicy Policy { get; }

	public string Identity { get; }

	internal AsusGpuBindFacts(RgbDeviceCaps caps, GpuRegisterPolicy policy, string identity)
	{
		Caps = caps;
		Policy = policy;
		Identity = identity;
	}
}
