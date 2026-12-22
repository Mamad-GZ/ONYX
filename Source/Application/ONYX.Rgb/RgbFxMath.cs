using System;

namespace ONYX.Rgb;

public static class RgbFxMath
{
	public static readonly RgbF White = new RgbF(255.0, 255.0, 255.0);

	public const double LedGamma = 2.2;

	public static readonly RgbFxDir DirR = new RgbFxDir(1, 0);

	public static readonly RgbFxDir DirL = new RgbFxDir(-1, 0);

	public static readonly RgbFxDir DirD = new RgbFxDir(0, 1);

	public static readonly RgbFxDir DirU = new RgbFxDir(0, -1);

	public static Rgb8 ToLed(in RgbF c)
	{
		return new Rgb8(Led(c.R), Led(c.G), Led(c.B));
	}

	public static Rgb8 ToLed(Rgb8 c)
	{
		RgbF c2 = RgbF.From(c);
		return ToLed(in c2);
	}

	internal static Rgb8 ToLedPreserveHue(in RgbF c)
	{
		double num = Channel(c.R);
		double num2 = Channel(c.G);
		double num3 = Channel(c.B);
		double num4 = Math.Max(num, Math.Max(num2, num3));
		if (num4 == 0.0)
		{
			return Rgb8.Black;
		}
		double num5 = 255.0 * Math.Pow(num4 / 255.0, 2.2);
		return new Rgb8(RgbMath.ClampByte(num / num4 * num5), RgbMath.ClampByte(num2 / num4 * num5), RgbMath.ClampByte(num3 / num4 * num5));
		static double Channel(double v)
		{
			if (v > 0.0)
			{
				if (!(v >= 255.0))
				{
					return v;
				}
				return 255.0;
			}
			return 0.0;
		}
	}

	private static byte Led(double v)
	{
		if (!(v > 0.0))
		{
			return 0;
		}
		if (v >= 255.0)
		{
			return byte.MaxValue;
		}
		return RgbMath.ClampByte(255.0 * Math.Pow(v / 255.0, 2.2));
	}

	public static RgbFxDir Dir(FxDir d)
	{
		return d switch
		{
			FxDir.L => DirL, 
			FxDir.D => DirD, 
			FxDir.U => DirU, 
			_ => DirR, 
		};
	}

	public static RgbF H2R(string hex)
	{
		if (!Rgb8.TryParseHex(hex, out var c))
		{
			return default(RgbF);
		}
		return RgbF.From(c);
	}

	public static RgbF Mix(in RgbF a, in RgbF b, double t)
	{
		return new RgbF(a.R + (b.R - a.R) * t, a.G + (b.G - a.G) * t, a.B + (b.B - a.B) * t);
	}

	public static RgbF Hsv(double h, double s, double v)
	{
		h = (h % 360.0 + 360.0) % 360.0 / 60.0;
		double num = Math.Floor(h);
		double num2 = h - num;
		double num3 = v * (1.0 - s);
		double num4 = v * (1.0 - s * num2);
		double num5 = v * (1.0 - s * (1.0 - num2));
		double num6;
		double num7;
		double num8;
		switch ((int)(num % 6.0))
		{
		case 0:
			num6 = v;
			num7 = num5;
			num8 = num3;
			break;
		case 1:
			num6 = num4;
			num7 = v;
			num8 = num3;
			break;
		case 2:
			num6 = num3;
			num7 = v;
			num8 = num5;
			break;
		case 3:
			num6 = num3;
			num7 = num4;
			num8 = v;
			break;
		case 4:
			num6 = num5;
			num7 = num3;
			num8 = v;
			break;
		default:
			num6 = v;
			num7 = num3;
			num8 = num4;
			break;
		}
		return new RgbF(num6 * 255.0, num7 * 255.0, num8 * 255.0);
	}

	public static double Frac(double x)
	{
		return x - Math.Floor(x);
	}

	public static double Smooth(double x)
	{
		return x * x * (3.0 - 2.0 * x);
	}

	public static double Hash(double n)
	{
		return Frac(Math.Sin(n * 127.1 + 311.7) * 43758.5453);
	}

	public static RgbF PalAt(RgbF[] P, double u, bool wrap)
	{
		int num = P.Length;
		if (wrap)
		{
			u = Frac(u) * (double)num;
			int num2 = (int)(Math.Floor(u) % (double)num);
			double t = Smooth(u - Math.Floor(u));
			return Mix(in P[num2], in P[(num2 + 1) % num], t);
		}
		u = Math.Max(0.0, Math.Min(0.9999, u)) * (double)(num - 1);
		double num3 = Math.Floor(u);
		int num4 = (int)num3;
		return Mix(in P[num4], in P[num4 + 1], Smooth(u - num3));
	}

	public static RgbFxAxes Axes(in RgbFxPoint l, RgbFxDir D)
	{
		if (D.X != 0)
		{
			return new RgbFxAxes((D.X > 0) ? l.X : (400.0 - l.X), l.Y, 400.0);
		}
		return new RgbFxAxes((D.Y > 0) ? l.Y : (430.0 - l.Y), l.X, 430.0);
	}

	public static double Twinkle(int k, double t, double rate, double dens, double seed)
	{
		double num = t * rate + Hash((double)k * 1.37 + seed) * 7.0;
		if (!(Hash((double)k * 5.3 + Math.Floor(num) * 2.1 + seed) < dens))
		{
			return 0.0;
		}
		return Math.Sin(Math.PI * Frac(num));
	}

	public static double Streak(in RgbFxAxes ax, double t, double rate, double laneW, double tail, double seed)
	{
		double num = Math.Floor(ax.C / laneW);
		double num2 = -40.0 + Frac(t * rate + Hash(num + seed)) * (ax.Len + 90.0) - ax.A;
		if (!(num2 >= 0.0))
		{
			return Math.Exp((0.0 - num2 * num2) / 55.0);
		}
		return Math.Exp((0.0 - num2) / tail);
	}
}
