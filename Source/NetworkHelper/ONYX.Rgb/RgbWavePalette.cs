using System;

namespace ONYX.Rgb;

public readonly record struct RgbWavePalette(int Count, Rgb8 C0, Rgb8 C1, Rgb8 C2, Rgb8 C3, bool Reverse)
{
	public Rgb8 At(int index)
	{
		return index switch
		{
			0 => C0, 
			1 => C1, 
			2 => C2, 
			3 => C3, 
			_ => throw new ArgumentOutOfRangeException("index"), 
		};
	}
}
