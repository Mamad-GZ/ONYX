using System;

namespace ONYX.Rgb;

public sealed record RgbPowerTrans(RgbPowerFx Kind, double StartT, double Dur, bool On)
{
	public double Progress(double t)
	{
		if (!(Dur <= 0.0))
		{
			return Math.Clamp((t - StartT) / Dur, 0.0, 1.0);
		}
		return 1.0;
	}
}
