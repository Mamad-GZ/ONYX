using System;

namespace ONYX.App.Engine;

internal static class TimeoutStrikes
{
	internal const int HardLimit = 2;

	internal static int EffectiveLimit(int recipeStrikes)
	{
		if (recipeStrikes > 0)
		{
			return Math.Min(2, recipeStrikes);
		}
		return 2;
	}

	internal static bool Untrustworthy(int strikesSoFar, int recipeStrikes)
	{
		return strikesSoFar >= EffectiveLimit(recipeStrikes);
	}
}
