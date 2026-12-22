using System;

namespace ONYX.App.Engine;

internal static class ClockReadbackTrust
{
	internal static bool Stuck(double scoreA, float? clockA, double scoreB, float? clockB, double noisePct)
	{
		return Stuck(scoreA, clockA, scoreB, clockB, noisePct, EngineTuning.Builtin.Guard);
	}

	internal static bool Stuck(double scoreA, float? clockA, double scoreB, float? clockB, double noisePct, EngineTuning.GuardT g)
	{
		if (clockA.HasValue)
		{
			float valueOrDefault = clockA.GetValueOrDefault();
			if (clockB.HasValue)
			{
				float valueOrDefault2 = clockB.GetValueOrDefault();
				if (valueOrDefault != valueOrDefault2)
				{
					return false;
				}
				if (scoreA <= 0.0 || scoreB <= 0.0)
				{
					return false;
				}
				return Math.Abs(scoreB - scoreA) / Math.Max(scoreA, 1.0) * 100.0 > Math.Max(noisePct, g.ClockStuckMinGainPct) * g.ClockStuckGainMultiple;
			}
		}
		return false;
	}
}
