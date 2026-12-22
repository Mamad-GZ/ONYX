using System;
using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Engine;

internal static class ThermalRules
{
	internal readonly record struct StockPeak(float? EdgeC, float? HotC)
	{
		internal StockPeak Merge(float? edgeC, float? hotC)
		{
			return new StockPeak(Max(EdgeC, edgeC), Max(HotC, hotC));
		}

		private static float? Max(float? a, float? b)
		{
			if (a.HasValue)
			{
				if (b.HasValue)
				{
					return Math.Max(a.Value, b.Value);
				}
				return a;
			}
			return b;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.geQ());
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ci());
			if (PrintMembers(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool PrintMembers(StringBuilder builder)
		{
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.geq());
			builder.Append(EdgeC.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eRP());
			builder.Append(HotC.ToString());
			return true;
		}
	}

	internal const int PreCoolCapSeconds = 90;

	internal const int PreCoolPollMs = 3000;

	internal const int RecoveryMarginC = 6;

	internal const int RecoveryCapSeconds = 60;

	internal const int RecoveryPollMs = 3000;

	internal const int StockLimitedMarginC = 3;

	internal const int StockLimitedCeilingC = 5;

	internal static bool StartCoolEnough(float? edgeC, float? hotC, EngineTuning.ThermT t)
	{
		return BrakeReason(edgeC, hotC, t) == null;
	}

	internal static bool StartCoolEnough(float? edgeC, float? hotC)
	{
		return StartCoolEnough(edgeC, hotC, EngineTuning.Builtin.Therm);
	}

	internal static string? BrakeReason(float? edgeC, float? hotC)
	{
		return BrakeReason(edgeC, hotC, EngineTuning.Builtin.Therm);
	}

	internal static string? BrakeReason(float? edgeC, float? hotC, EngineTuning.ThermT t)
	{
		if (edgeC.HasValue)
		{
			float valueOrDefault = edgeC.GetValueOrDefault();
			if (valueOrDefault >= (float)t.BrakeEdgeC)
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(7, 1);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dJb());
				defaultInterpolatedStringHandler.AppendFormatted(valueOrDefault, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dFl());
				return defaultInterpolatedStringHandler.ToStringAndClear();
			}
		}
		if (hotC.HasValue)
		{
			float valueOrDefault2 = hotC.GetValueOrDefault();
			if (valueOrDefault2 >= (float)t.BrakeHotspotC)
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(10, 1);
				defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dFt());
				defaultInterpolatedStringHandler2.AppendFormatted(valueOrDefault2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
				defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dFl());
				return defaultInterpolatedStringHandler2.ToStringAndClear();
			}
		}
		return null;
	}

	internal static bool Recovered(float? edgeC, float? hotC)
	{
		return Recovered(edgeC, hotC, EngineTuning.Builtin.Therm);
	}

	internal static bool Recovered(float? edgeC, float? hotC, EngineTuning.ThermT t)
	{
		if ((edgeC.HasValue || hotC.HasValue) && (!edgeC.HasValue || edgeC.GetValueOrDefault() <= (float)(t.BrakeEdgeC - 6)))
		{
			if (hotC.HasValue)
			{
				return hotC.GetValueOrDefault() <= (float)(t.BrakeHotspotC - 6);
			}
			return true;
		}
		return false;
	}

	internal static float StockLimitedLine(int brakeC, float? stockPeakC)
	{
		if (stockPeakC.HasValue)
		{
			float valueOrDefault = stockPeakC.GetValueOrDefault();
			return Math.Min(brakeC + 5, Math.Max(brakeC, valueOrDefault + 3f));
		}
		return brakeC;
	}

	internal static string? BrakeReason(float? edgeC, float? hotC, EngineTuning.ThermT t, StockPeak? stock)
	{
		if (stock.HasValue)
		{
			StockPeak valueOrDefault = stock.GetValueOrDefault();
			float num = StockLimitedLine(t.BrakeEdgeC, valueOrDefault.EdgeC);
			float num2 = StockLimitedLine(t.BrakeHotspotC, valueOrDefault.HotC);
			if (edgeC.HasValue)
			{
				float valueOrDefault2 = edgeC.GetValueOrDefault();
				if (valueOrDefault2 >= num)
				{
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(38, 2);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dJb());
					defaultInterpolatedStringHandler.AppendFormatted(valueOrDefault2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eSh());
					defaultInterpolatedStringHandler.AppendFormatted(num, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dFl());
					return defaultInterpolatedStringHandler.ToStringAndClear();
				}
			}
			if (hotC.HasValue)
			{
				float valueOrDefault3 = hotC.GetValueOrDefault();
				if (valueOrDefault3 >= num2)
				{
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(41, 2);
					defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dFt());
					defaultInterpolatedStringHandler2.AppendFormatted(valueOrDefault3, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
					defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eSh());
					defaultInterpolatedStringHandler2.AppendFormatted(num2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
					defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dFl());
					return defaultInterpolatedStringHandler2.ToStringAndClear();
				}
			}
			return null;
		}
		return BrakeReason(edgeC, hotC, t);
	}
}
