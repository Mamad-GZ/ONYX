using System;

namespace ONYX.Rgb;

public static class RgbMath
{
	public static int RoundHalfUp(double x)
	{
		if (double.IsNaN(x))
		{
			return 0;
		}
		double num = Math.Floor(x);
		double num2 = ((x - num >= 0.5) ? (num + 1.0) : num);
		if (num2 >= 2147483647.0)
		{
			return int.MaxValue;
		}
		if (num2 <= -2147483648.0)
		{
			return int.MinValue;
		}
		return (int)num2;
	}

	public static byte ClampByte(double x)
	{
		int num = RoundHalfUp(x);
		if (num > 0)
		{
			if (num < 255)
			{
				return (byte)num;
			}
			return byte.MaxValue;
		}
		return 0;
	}
}
