using System;

namespace ONYX.App.Engine;

internal static class PowerCapRules
{
	internal enum Rung
	{
		Take,
		TakeAndStop,
		StopBenchDied,
		StopArtifact,
		StopBelowIso
	}

	internal static readonly int[] Ladder = new int[6] { 95, 90, 85, 80, 75, 70 };

	internal static double IsoFloor(double scoreGainFactor)
	{
		return 1.0 - Math.Max(0.005, scoreGainFactor - 1.0);
	}

	internal static int RungPcm(int defPcm, int minPcm, int pct)
	{
		return Math.Max(minPcm, defPcm * pct / 100);
	}

	internal static bool CapFixed(int defPcm, int minPcm)
	{
		if (defPcm > 0)
		{
			return minPcm >= defPcm;
		}
		return false;
	}

	internal static Rung Judge(double score, string hash, string golden, double stockHotScore, double isoFloor, int pcm, int minPcm)
	{
		if (score <= 0.0)
		{
			return Rung.StopBenchDied;
		}
		if (golden.Length > 0 && hash.Length > 0 && hash != golden)
		{
			return Rung.StopArtifact;
		}
		if (score < stockHotScore * isoFloor)
		{
			return Rung.StopBelowIso;
		}
		if (pcm > minPcm)
		{
			return Rung.Take;
		}
		return Rung.TakeAndStop;
	}

	internal static bool Accept(double finalScore, double floorScore, string hash, string golden)
	{
		if (finalScore > 0.0 && finalScore >= floorScore)
		{
			if (golden.Length > 0 && hash.Length > 0)
			{
				return !(hash != golden);
			}
			return true;
		}
		return false;
	}
}
