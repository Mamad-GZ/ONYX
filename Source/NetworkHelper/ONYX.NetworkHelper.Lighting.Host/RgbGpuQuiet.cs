using ONYX.Rgb;

namespace ONYX.NetworkHelper.Lighting.Host;

public static class RgbGpuQuiet
{
	public const int QuietMs = 5000;

	internal static readonly RgbQuietStamp Shared = new RgbQuietStamp(SystemRgbClock.Instance);

	public static void Note()
	{
		Shared.Note();
	}
}
