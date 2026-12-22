using System;
using System.Collections.Generic;
using ONYX.App.Engine;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services;

internal static class AmdMemFloor
{
	internal enum Verdict
	{
		Abstain,
		FloorBound,
		NotBound
	}

	internal enum Depth
	{
		NotBelow,
		MeasuredAtFloor,
		Overstated,
		Contradicted,
		Unknown
	}

	internal const float VidStepMv = 6.25f;

	internal static bool MemAtTop(float memMhzMin, int topMhz, int prevMhz)
	{
		if (topMhz > 0)
		{
			return memMhzMin > (float)(prevMhz + topMhz) / 2f;
		}
		return false;
	}

	internal static Verdict Classify(float? stockLoadMv, float? stockMemMhzMin, int memTopMv, int memTopMhz, int memPrevMhz)
	{
		if (memTopMv > 0 && memTopMhz > 0 && stockLoadMv.HasValue)
		{
			float valueOrDefault = stockLoadMv.GetValueOrDefault();
			if (!(valueOrDefault <= 0f))
			{
				if (stockMemMhzMin.HasValue && MemAtTop(stockMemMhzMin.GetValueOrDefault(), memTopMhz, memPrevMhz))
				{
					if (Math.Abs(valueOrDefault - (float)memTopMv) <= 6.25f)
					{
						return Verdict.FloorBound;
					}
					if (valueOrDefault > (float)memTopMv + 12.5f)
					{
						return Verdict.NotBound;
					}
					return Verdict.Abstain;
				}
				return Verdict.Abstain;
			}
		}
		return Verdict.Abstain;
	}

	internal static bool BelowFloor(int? shippedMv, int memTopMv)
	{
		if (shippedMv.HasValue)
		{
			int valueOrDefault = shippedMv.GetValueOrDefault();
			if (valueOrDefault > 0 && memTopMv > 0)
			{
				return valueOrDefault < memTopMv;
			}
		}
		return false;
	}

	internal static Depth JudgeShippedDepth(int? shippedMv, int memTopMv, float? soakMv, float? soakMemMhzMin, int memTopMhz, int memPrevMhz)
	{
		if (!BelowFloor(shippedMv, memTopMv))
		{
			return Depth.NotBelow;
		}
		if (soakMv.HasValue)
		{
			if (soakMv.GetValueOrDefault() < (float)memTopMv - 6.25f)
			{
				if (soakMemMhzMin.HasValue && MemAtTop(soakMemMhzMin.GetValueOrDefault(), memTopMhz, memPrevMhz))
				{
					return Depth.Contradicted;
				}
				return Depth.Overstated;
			}
			return Depth.MeasuredAtFloor;
		}
		return Depth.Unknown;
	}

	internal static bool FloorStop(AmdUvPhase.Stop? stop, string? uvWhy)
	{
		if (stop.GetValueOrDefault() == AmdUvPhase.Stop.MechanismFloor)
		{
			return uvWhy == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bop();
		}
		return false;
	}

	internal static bool NoUvBecauseOfFloor(Verdict cls, int shippedUvDeltaMv, AmdUvPhase.Stop? stop, string? uvWhy, IEnumerable<float?> curveMeasuredMv, int memTopMv)
	{
		if (cls != Verdict.FloorBound || shippedUvDeltaMv != 0 || !FloorStop(stop, uvWhy))
		{
			return false;
		}
		foreach (float? item in curveMeasuredMv)
		{
			if (item.HasValue && item.GetValueOrDefault() < (float)memTopMv - 6.25f)
			{
				return false;
			}
		}
		return true;
	}
}
