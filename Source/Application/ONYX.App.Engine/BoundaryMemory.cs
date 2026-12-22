using System;
using ONYX.App.Services;

namespace ONYX.App.Engine;

internal static class BoundaryMemory
{
	internal static bool UvStepAllowed(int anchorMv, int mv, int diedAbsMv)
	{
		if (diedAbsMv < 0)
		{
			return anchorMv + mv > diedAbsMv;
		}
		return true;
	}

	internal static int MergeUvDeath(int prevMv, int diedMv)
	{
		if (diedMv < 0)
		{
			if (prevMv >= 0)
			{
				return diedMv;
			}
			return Math.Max(prevMv, diedMv);
		}
		return prevMv;
	}

	internal static int ClampCeiling(int maxScanKhz, int fatalKhz, int stepKhz)
	{
		if (fatalKhz > 0 && maxScanKhz >= fatalKhz)
		{
			return Math.Max(0, fatalKhz - stepKhz);
		}
		return maxScanKhz;
	}

	internal static int MergeFatal(int prevKhz, int newKhz)
	{
		if (newKhz > 0)
		{
			if (prevKhz <= 0)
			{
				return newKhz;
			}
			return Math.Min(prevKhz, newKhz);
		}
		return prevKhz;
	}

	internal static int MergeAnchor(int prevKhz, int newKhz)
	{
		if (newKhz > 0)
		{
			if (prevKhz <= 0 || prevKhz > newKhz)
			{
				return newKhz;
			}
			return prevKhz;
		}
		return prevKhz;
	}

	internal static int Remembered(int storedKhz, string storedSig, string currentSig, bool currentKnown)
	{
		if (storedKhz <= 0 || !GpuIdentity.MemoryApplies(storedSig, currentSig, currentKnown))
		{
			return 0;
		}
		return storedKhz;
	}

	internal static int Remembered(int storedKhz, string storedSig, string currentSig)
	{
		return Remembered(storedKhz, storedSig, currentSig, GpuIdentity.Known(currentSig));
	}

	internal static int RememberedByCard(int khz, string storedKey, string currentKey)
	{
		if (khz <= 0 || (storedKey.Length != 0 && currentKey.Length != 0 && !string.Equals(storedKey, currentKey, StringComparison.Ordinal)))
		{
			return 0;
		}
		return khz;
	}
}
