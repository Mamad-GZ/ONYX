namespace ONYX.Rgb;

public readonly record struct RgbLedPoint(RgbGroup Group, double X, double Y, int K, double U = 0.0)
{
	public RgbFxPoint Fx => new RgbFxPoint(X, Y, K, U);

	public bool Enabled { get; init; } = true;

	internal double? FreeWaveU { get; init; } = null;

	internal bool PreserveFreeWaveHue { get; init; } = false;

	internal int StrimerRow { get; init; } = -1;
}
