namespace ONYX.Rgb;

public readonly record struct RgbHwIntent(HwMode Mode, Rgb8 Color, int Speed, int Bright)
{
	public RgbWavePalette? Wave { get; init; } = null;
}
