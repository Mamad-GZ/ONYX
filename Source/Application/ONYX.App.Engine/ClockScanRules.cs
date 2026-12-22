using System;

namespace ONYX.App.Engine;

internal static class ClockScanRules
{
	internal const int HardCapKhz = 450000;

	internal static int FallbackCeilingKhz => EngineTuning.Builtin.Scan.FallbackCeilingKhz;

	internal static int Ceiling(bool driverAnswered, int driverMaxKhz, int recipeCapKhz, EngineTuning.ScanT t)
	{
		if (!driverAnswered || driverMaxKhz < t.StepKhz)
		{
			return Math.Min(t.FallbackCeilingKhz, SafetyCap(recipeCapKhz));
		}
		return Math.Min(driverMaxKhz, SafetyCap(recipeCapKhz));
	}

	internal static int Ceiling(bool driverAnswered, int driverMaxKhz, int recipeCapKhz)
	{
		return Ceiling(driverAnswered, driverMaxKhz, recipeCapKhz, EngineTuning.Builtin.Scan);
	}

	internal static int SafetyCap(int recipeCapKhz)
	{
		return Math.Min(450000, (recipeCapKhz > 0) ? recipeCapKhz : 450000);
	}

	internal static bool Unstable(double score, string hash, string golden, bool stalled, double warmBaseline, EngineTuning.ScanT t)
	{
		if (!stalled && !(score <= 0.0) && (golden.Length <= 0 || hash.Length <= 0 || !(hash != golden)))
		{
			if (warmBaseline > 0.0)
			{
				return score < warmBaseline * t.StableFloorRatio;
			}
			return false;
		}
		return true;
	}

	internal static bool Unstable(double score, string hash, string golden, bool stalled, double warmBaseline)
	{
		return Unstable(score, hash, golden, stalled, warmBaseline, EngineTuning.Builtin.Scan);
	}

	internal static bool WasHang(double score, bool stalled)
	{
		if (score <= 0.0)
		{
			return !stalled;
		}
		return false;
	}

	internal static bool LooksLikeKnee(double score, double bestScore, EngineTuning.ScanT t)
	{
		if (bestScore > 0.0)
		{
			return score < bestScore * t.KneeRatio;
		}
		return false;
	}

	internal static bool KneeConfirmed(double confirmScore, string confirmHash, string golden, double bestScore, EngineTuning.ScanT t)
	{
		if (confirmScore > 0.0 && (golden.Length <= 0 || confirmHash.Length <= 0 || !(confirmHash != golden)))
		{
			return !(confirmScore >= bestScore * t.KneeRatio);
		}
		return true;
	}

	internal static int? ReadbackCeiling(bool readOk, int reportedKhz, int askedKhz)
	{
		if (!readOk || reportedKhz >= askedKhz)
		{
			return null;
		}
		return reportedKhz;
	}

	internal static double MergedPeak(double bestScore, double recheckScore)
	{
		if (!(recheckScore > 0.0))
		{
			return bestScore;
		}
		return (bestScore + recheckScore) / 2.0;
	}

	internal static bool AnchorIsEvidenced(bool knee, int failedKhz, int bestKhz, int stepKhz)
	{
		if (failedKhz <= 0)
		{
			if (knee)
			{
				return bestKhz > stepKhz;
			}
			return false;
		}
		return true;
	}
}
