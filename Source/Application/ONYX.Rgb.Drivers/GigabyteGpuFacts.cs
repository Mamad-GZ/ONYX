namespace ONYX.Rgb.Drivers;

public sealed class GigabyteGpuFacts
{
	public GigabyteGpuVariant Variant { get; }

	public string ReplyHex { get; }

	public RgbDeviceCaps Caps { get; }

	internal GigabyteGpuFacts(GigabyteGpuVariant variant, string replyHex, RgbDeviceCaps caps)
	{
		Variant = variant;
		ReplyHex = replyHex;
		Caps = caps;
	}
}
