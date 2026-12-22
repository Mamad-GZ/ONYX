namespace ONYX.Rgb;

public readonly record struct RgbF(double R, double G, double B)
{
	public static RgbF From(Rgb8 c)
	{
		return new RgbF((int)c.R, (int)c.G, (int)c.B);
	}

	public Rgb8 ToRgb8()
	{
		return new Rgb8(RgbMath.ClampByte(R), RgbMath.ClampByte(G), RgbMath.ClampByte(B));
	}
}
