using System;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Engine;

internal static class VramSweepRules
{
	internal enum BandwidthResponse
	{
		NotJudgeable,
		Responded,
		DidNotRespond
	}

	internal enum Step
	{
		Take,
		StopCrash,
		StopDataErrors,
		StopRegression,
		StopMemHot
	}

	internal static bool Regressed(double gbps, double bestGbps, EngineTuning.VramT v)
	{
		if (bestGbps > 0.0 && gbps > 0.0)
		{
			return gbps < bestGbps * v.RegressionRatio;
		}
		return false;
	}

	internal static bool Regressed(double gbps, double bestGbps)
	{
		return Regressed(gbps, bestGbps, EngineTuning.Builtin.Vram);
	}

	internal static bool MemTooHot(float memC, EngineTuning.VramT v)
	{
		return memC >= MemCeilingC(null, v);
	}

	internal static bool MemTooHot(float memC)
	{
		return MemTooHot(memC, EngineTuning.Builtin.Vram);
	}

	internal static bool MemOverCeiling(float? memC, float? stockMemC, EngineTuning.VramT v)
	{
		if (memC.HasValue)
		{
			return memC.GetValueOrDefault() >= MemCeilingC(stockMemC, v);
		}
		return false;
	}

	internal static float MemCeilingC(float? stockMemC, EngineTuning.VramT v)
	{
		float num = MemFloorC(v);
		float max = v.MemTempCeilingC;
		if (stockMemC.HasValue)
		{
			float valueOrDefault = stockMemC.GetValueOrDefault();
			if (float.IsFinite(valueOrDefault) && valueOrDefault > 0f)
			{
				return Math.Clamp(valueOrDefault + (float)v.MemTempRiseC, num, max);
			}
		}
		return num;
	}

	internal static bool StockTooHot(float? stockMemC, EngineTuning.VramT v)
	{
		if (stockMemC.HasValue)
		{
			float valueOrDefault = stockMemC.GetValueOrDefault();
			if (float.IsFinite(valueOrDefault) && valueOrDefault >= (float)v.MemTempCeilingC)
			{
				return RelativeCeiling(v);
			}
		}
		return false;
	}

	internal static float MemFloorC(EngineTuning.VramT v)
	{
		return Math.Min(v.MemTempFloorC, v.MemTempCeilingC);
	}

	internal static bool RelativeCeiling(EngineTuning.VramT v)
	{
		return v.MemTempCeilingC > v.MemTempFloorC;
	}

	internal static bool StockReferenceWanted(bool isAmd, EngineTuning.VramT v)
	{
		if (!isAmd)
		{
			return RelativeCeiling(v);
		}
		return false;
	}

	internal static bool SoakCanBuyCeiling(float readingC, float floorC, float riseC)
	{
		if (float.IsFinite(readingC) && readingC < floorC)
		{
			return readingC + riseC > floorC;
		}
		return false;
	}

	internal static bool SoakCanBuyCeiling(float readingC, EngineTuning.VramT v)
	{
		return SoakCanBuyCeiling(readingC, MemFloorC(v), v.MemTempRiseC);
	}

	internal static float? UsableStockC(float? readingC, bool settled, bool atCap, bool atFloor, bool exhausted)
	{
		if (!(settled || atCap || atFloor || exhausted))
		{
			return null;
		}
		return readingC;
	}

	internal static bool MemRunMeasuredNothing(string stopReason, int cleanSteps)
	{
		if (cleanSteps == 0)
		{
			return stopReason == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CTb();
		}
		return false;
	}

	internal static BandwidthResponse BandwidthVerdict(double firstGbps, double lastGbps, int cleanSteps, EngineTuning.VramT v)
	{
		if (cleanSteps >= 2)
		{
			if (!BandwidthResponded(firstGbps, lastGbps, cleanSteps, v))
			{
				return BandwidthResponse.DidNotRespond;
			}
			return BandwidthResponse.Responded;
		}
		return BandwidthResponse.NotJudgeable;
	}

	internal static int MemSweepCap(int sweepMaxKhz, int fatalKhz)
	{
		return Math.Max(0, fatalKhz - 2 * Math.Clamp(sweepMaxKhz / 8, 50000, 250000));
	}

	internal static bool GainMeasured(int pairs)
	{
		return pairs > 0;
	}

	internal static bool GainComplete(int pairs, EngineTuning.VramT v)
	{
		return pairs >= v.GainPairs;
	}

	internal static bool MeasuredSlower(double gainPct, int pairs, EngineTuning.VramT v)
	{
		if (GainComplete(pairs, v))
		{
			return gainPct <= v.MeasuredLossPct;
		}
		return false;
	}

	internal static string GainBand(double gainPct, bool slower, int pairs)
	{
		if (GainMeasured(pairs))
		{
			if (!slower)
			{
				if (!(gainPct >= 10.0))
				{
					if (!(gainPct >= 5.0))
					{
						return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bKL();
					}
					return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CtN();
				}
				return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ctn();
			}
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CTK();
		}
		return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
	}

	internal static bool BoundaryUnknown(int lastCleanKhz, int lastTriedKhz, int stepKhz, int sweepMaxKhz)
	{
		if (lastCleanKhz > 0 && lastCleanKhz == lastTriedKhz)
		{
			return lastTriedKhz + stepKhz > sweepMaxKhz;
		}
		return false;
	}

	internal static bool BandwidthResponded(double firstGbps, double lastGbps, int steps, EngineTuning.VramT v)
	{
		if (steps >= 2 && firstGbps > 0.0)
		{
			return (lastGbps - firstGbps) / firstGbps * 100.0 >= v.MinBandwidthGainPct;
		}
		return false;
	}

	internal static bool BandwidthResponded(double firstGbps, double lastGbps, int steps)
	{
		return BandwidthResponded(firstGbps, lastGbps, steps, EngineTuning.Builtin.Vram);
	}

	internal static Step Judge(bool benchOk, long errors, double gbps, double bestGbps, float? memC)
	{
		return Judge(benchOk, errors, gbps, bestGbps, memC, EngineTuning.Builtin.Vram);
	}

	internal static Step Judge(bool benchOk, long errors, double gbps, double bestGbps, float? memC, EngineTuning.VramT v)
	{
		return Judge(benchOk, errors, gbps, bestGbps, memC, v, null);
	}

	internal static Step Judge(bool benchOk, long errors, double gbps, double bestGbps, float? memC, EngineTuning.VramT v, float? stockMemC, bool memThrottled = false)
	{
		if (!benchOk)
		{
			return Step.StopCrash;
		}
		if (errors > 0)
		{
			return Step.StopDataErrors;
		}
		if (Regressed(gbps, bestGbps, v))
		{
			return Step.StopRegression;
		}
		if (memThrottled || MemOverCeiling(memC, stockMemC, v))
		{
			return Step.StopMemHot;
		}
		return Step.Take;
	}
}
