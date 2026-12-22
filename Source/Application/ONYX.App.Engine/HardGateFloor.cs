using System;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Engine;

internal static class HardGateFloor
{
	internal static double Undervolt(double stockHotScore, double unstableRatio)
	{
		if (!(stockHotScore > 0.0) || !(unstableRatio > 0.0))
		{
			return 0.0;
		}
		return stockHotScore * unstableRatio;
	}

	internal static double UndervoltSameRegime(double sameRegimeScore, double freeStockScore, double unstableRatio)
	{
		if (!(sameRegimeScore > 0.0))
		{
			return Undervolt(freeStockScore, unstableRatio);
		}
		return Undervolt(sameRegimeScore, unstableRatio);
	}

	internal static double Perf(double hotStockScore, double coldBaseline, EngineTuning.GateT g)
	{
		return ((hotStockScore > 0.0) ? hotStockScore : coldBaseline) * g.PerfFloorRatio;
	}

	internal static double Combined(double uvPlBaseScore, EngineTuning.GateT g)
	{
		if (!(uvPlBaseScore > 0.0))
		{
			return 0.0;
		}
		return uvPlBaseScore * g.PerfFloorRatio;
	}

	internal static double Cooling(double stockHotScore, EngineTuning.GateT g)
	{
		if (!(stockHotScore > 0.0))
		{
			return 0.0;
		}
		return stockHotScore * g.CoolingFloorRatio;
	}

	internal static double ForLabel(string label, double stockHotScore, double unstableRatio, double uvPlBaseScore, EngineTuning.GateT g)
	{
		if (!label.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eRf(), StringComparison.Ordinal))
		{
			if (!label.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eRG(), StringComparison.Ordinal))
			{
				if (!label.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eRg(), StringComparison.Ordinal) && !label.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eRH(), StringComparison.Ordinal))
				{
					return 0.0;
				}
				return Cooling(stockHotScore, g);
			}
			return Combined(uvPlBaseScore, g);
		}
		return Undervolt(stockHotScore, unstableRatio);
	}
}
