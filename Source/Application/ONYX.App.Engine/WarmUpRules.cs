using System;

namespace ONYX.App.Engine;

internal static class WarmUpRules
{
	internal static bool TempPlateau(float? current, float? previous, EngineTuning.WarmT w)
	{
		if (current.HasValue)
		{
			float valueOrDefault = current.GetValueOrDefault();
			if (previous.HasValue)
			{
				float valueOrDefault2 = previous.GetValueOrDefault();
				return Math.Abs(valueOrDefault - valueOrDefault2) <= w.TempPlateauC;
			}
		}
		return false;
	}

	internal static bool ScorePlateau(double current, double previous, EngineTuning.WarmT w)
	{
		if (previous > 0.0)
		{
			return Math.Abs(current - previous) <= previous * w.ScorePlateauRatio;
		}
		return false;
	}

	internal static bool NearBrake(float? edgeC, float? hotC, int brakeEdgeC, int brakeHotC, int headroomC)
	{
		if (edgeC.HasValue && edgeC.GetValueOrDefault() >= (float)(brakeEdgeC - headroomC))
		{
			return true;
		}
		if (hotC.HasValue)
		{
			return hotC.GetValueOrDefault() >= (float)(brakeHotC - headroomC);
		}
		return false;
	}

	internal static int NextFanPct(int currentPct, int stepPct, int ceilingPct)
	{
		return Math.Min(ceilingPct, currentPct + stepPct);
	}
}
