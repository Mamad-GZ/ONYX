namespace ONYX.Rgb;

public readonly record struct RgbCasePoint(double X, double Y, int K, RgbGroup Group, double U = 0.0)
{
	public RgbFxPoint Fx => new RgbFxPoint(X, Y, K, U);
}
