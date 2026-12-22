using System;

namespace ONYX.Rgb;

public static class RgbPower
{
	private static readonly RgbF Gold = new RgbF(255.0, 190.0, 90.0);

	private static readonly RgbF Ember = new RgbF(255.0, 90.0, 20.0);

	private static readonly RgbF DarkEdge = new RgbF(255.0, 79.0, 176.0);

	private const double CaseCx = 200.0;

	private const double CaseCy = 215.0;

	public static double Dur(RgbPowerFx kind, bool on)
	{
		return kind switch
		{
			RgbPowerFx.Sweep => on ? 1.3 : 1.0, 
			RgbPowerFx.Bloom => on ? 1.3 : 1.0, 
			RgbPowerFx.Ignite => on ? 1.4 : 1.2, 
			RgbPowerFx.Dark => on ? 1.3 : 1.2, 
			RgbPowerFx.Fade => on ? 0.9 : 0.8, 
			_ => 0.0, 
		};
	}

	public static RgbF Apply(RgbPowerFx kind, in RgbFxPoint l, double p, in RgbF c, bool on, in RgbF off)
	{
		switch (kind)
		{
		case RgbPowerFx.Sweep:
		{
			double num = 1.0 - l.Y / 430.0;
			double num2 = p * 1.3 - 0.15;
			double t;
			double num3;
			RgbF a;
			RgbF b;
			if (on)
			{
				t = RgbFxMath.Smooth(Clamp01((num2 - num) / 0.12));
				num3 = Math.Exp((0.0 - (num - num2) * (num - num2)) / 0.0025) * (1.0 - p * 0.6);
				a = RgbFxMath.Mix(in off, in c, t);
				b = RgbFxMath.Mix(in c, in RgbFxMath.White, 0.6);
				return RgbFxMath.Mix(in a, in b, num3 * 0.85);
			}
			double num4 = 1.0 - num;
			t = 1.0 - RgbFxMath.Smooth(Clamp01((num2 - num4) / 0.12));
			num3 = Math.Exp((0.0 - (num4 - num2) * (num4 - num2)) / 0.0025) * (1.0 - p * 0.6);
			a = RgbFxMath.Mix(in off, in c, t);
			b = RgbFxMath.Mix(in c, in RgbFxMath.White, 0.5);
			return RgbFxMath.Mix(in a, in b, num3 * 0.6 * t);
		}
		case RgbPowerFx.Bloom:
		{
			double num8 = l.X - 200.0;
			double num9 = l.Y - 215.0;
			double num10 = Math.Sqrt(num8 * num8 + num9 * num9) / 290.0;
			double num11 = (on ? (p * 1.25) : ((1.0 - p) * 1.25));
			double t4 = RgbFxMath.Smooth(Clamp01((num11 - num10) / 0.1));
			double v3 = Math.Exp((0.0 - (num10 - num11) * (num10 - num11)) / 0.003) * (on ? (1.0 - p * 0.5) : (0.5 + 0.5 * (1.0 - p)));
			RgbF a = RgbFxMath.Mix(in off, in c, t4);
			RgbF b = RgbFxMath.Mix(in c, in RgbFxMath.White, 0.55);
			return RgbFxMath.Mix(in a, in b, Clamp01(v3) * 0.8);
		}
		case RgbPowerFx.Ignite:
		{
			double num7 = (p - RgbFxMath.Hash((double)l.K * 1.9 + 3.0) * 0.6) / 0.4;
			RgbF a;
			if (on)
			{
				double t3 = RgbFxMath.Smooth(Clamp01(num7));
				double v2 = Math.Exp((0.0 - (num7 - 0.3) * (num7 - 0.3)) / 0.03);
				a = RgbFxMath.Mix(in off, in c, t3);
				return RgbFxMath.Mix(in a, in Gold, Clamp01(v2) * 0.75);
			}
			a = RgbFxMath.Mix(in c, in Ember, Clamp01(num7 * 1.6) * 0.7);
			return RgbFxMath.Mix(in off, in a, 1.0 - RgbFxMath.Smooth(Clamp01(num7)));
		}
		case RgbPowerFx.Dark:
		{
			double num5 = (on ? (1.0 - l.X / 400.0) : (l.X / 400.0));
			double num6 = p * 1.3 - 0.15 + 0.05 * Math.Sin(l.Y * 0.03);
			double t2 = (on ? RgbFxMath.Smooth(Clamp01((num6 - num5) / 0.14)) : (1.0 - RgbFxMath.Smooth(Clamp01((num6 - num5) / 0.14))));
			double v = Math.Exp((0.0 - (num5 - num6) * (num5 - num6)) / 0.004);
			RgbF a = RgbFxMath.Mix(in off, in c, t2);
			RgbF b = RgbFxMath.Mix(in DarkEdge, in RgbFxMath.White, 0.25);
			return RgbFxMath.Mix(in a, in b, Clamp01(v) * 0.7);
		}
		case RgbPowerFx.Fade:
			return RgbFxMath.Mix(in off, in c, on ? RgbFxMath.Smooth(p) : (1.0 - RgbFxMath.Smooth(p)));
		default:
			if (!on)
			{
				return off;
			}
			return c;
		}
	}

	private static double Clamp01(double v)
	{
		if (!(v < 0.0))
		{
			if (!(v > 1.0))
			{
				return v;
			}
			return 1.0;
		}
		return 0.0;
	}
}
