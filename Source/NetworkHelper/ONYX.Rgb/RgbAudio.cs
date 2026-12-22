namespace ONYX.Rgb;

public readonly record struct RgbAudio(double Level, double Bass, double Mid, double Treble, double Beat)
{
	public static readonly RgbAudio Silent;

	public double Band(RgbBand b)
	{
		return b switch
		{
			RgbBand.Bass => Bass, 
			RgbBand.Mid => Mid, 
			RgbBand.Treble => Treble, 
			_ => Level, 
		};
	}
}
