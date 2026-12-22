namespace ONYX.Rgb;

public readonly record struct RgbZone(RgbGroup Group, RgbZoneKind Kind, int Index, int LedCount)
{
	public int MaxLeds { get; init; } = 0;

	internal double? FreeWaveStepDegrees { get; init; } = null;

	internal bool PreserveFreeWaveHue { get; init; } = false;
}
