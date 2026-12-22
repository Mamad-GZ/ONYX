using System.Runtime.CompilerServices;
using System.Text;
using ONYX.App.Services;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Engine;

internal static class AmdCoolJudge
{
	internal readonly record struct Stock(double Score, float? PowerW, float? TempC, float? HotC, float? Mv)
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gzu());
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
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.esp());
			builder.Append(Score.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Mj());
			builder.Append(PowerW.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FyW());
			builder.Append(TempC.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eRP());
			builder.Append(HotC.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eRN());
			builder.Append(Mv.ToString());
			return true;
		}
	}

	internal readonly record struct Floors(double PowerW, double TempC, double PerfPct)
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GzV());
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
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gzv());
			builder.Append(PowerW.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FyW());
			builder.Append(TempC.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FZF());
			builder.Append(PerfPct.ToString());
			return true;
		}
	}

	internal static AmdClockCoolPhase.Judge Of(BenchObserved o, Stock s, Floors f, bool voltageVeto)
	{
		float? powerW = s.PowerW;
		float? num;
		if (powerW.HasValue)
		{
			float valueOrDefault = powerW.GetValueOrDefault();
			powerW = o.Watt;
			if (powerW.HasValue)
			{
				float valueOrDefault2 = powerW.GetValueOrDefault();
				num = valueOrDefault - valueOrDefault2;
				goto IL_01ae;
			}
		}
		num = null;
		goto IL_01ae;
		IL_015c:
		float? num2;
		float? num3 = num2;
		float? num4;
		int num5 = (((num4.HasValue && (double)num4.GetValueOrDefault() >= f.TempC) || (num3.HasValue && (double)num3.GetValueOrDefault() >= f.TempC)) ? 1 : 0);
		bool tempWin = (byte)num5 != 0;
		double num6 = ((s.Score > 0.0) ? (o.Score / s.Score * 100.0) : 0.0);
		bool voltAbove = voltageVeto && GpuTuneService.UvCapAboveAdaptive(s.Mv, o.Mv ?? o.PeakMv);
		bool worthIt = GpuTuneService.CoolingTradeIsWorthIt(s.PowerW, o.Watt, s.Score, o.Score);
		int num7;
		return new AmdClockCoolPhase.Judge((byte)num7 != 0, tempWin, num6 >= f.PerfPct, voltAbove, num6, worthIt);
		IL_01ae:
		float? num8 = num;
		num7 = ((num8.HasValue && (double)num8.GetValueOrDefault() >= f.PowerW) ? 1 : 0);
		powerW = s.TempC;
		float? num9;
		if (powerW.HasValue)
		{
			float valueOrDefault3 = powerW.GetValueOrDefault();
			powerW = o.EdgeC;
			if (powerW.HasValue)
			{
				float valueOrDefault4 = powerW.GetValueOrDefault();
				num9 = valueOrDefault3 - valueOrDefault4;
				goto IL_0052;
			}
		}
		num9 = null;
		goto IL_0052;
		IL_0052:
		num4 = num9;
		powerW = s.HotC;
		if (powerW.HasValue)
		{
			float valueOrDefault5 = powerW.GetValueOrDefault();
			powerW = o.PeakHotC;
			if (powerW.HasValue)
			{
				float valueOrDefault6 = powerW.GetValueOrDefault();
				num2 = valueOrDefault5 - valueOrDefault6;
				goto IL_015c;
			}
		}
		num2 = null;
		goto IL_015c;
	}

	internal static bool Accepts(AmdClockCoolPhase.Judge j)
	{
		if (j.PerfOk && !j.VoltAbove && (j.PowerWin || j.TempWin))
		{
			return j.WorthIt;
		}
		return false;
	}

	internal static string NotOffered(bool bad, bool leverSet, AmdClockCoolPhase.Judge j, double perfFloorPct, string leverWord)
	{
		if (!bad)
		{
			if (leverSet)
			{
				if (j.PerfOk)
				{
					if (!j.VoltAbove)
					{
						if (j.PowerWin || j.TempWin)
						{
							return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.epP();
						}
						return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.epp();
					}
					return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.epQ();
				}
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(26, 2);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cpk());
				defaultInterpolatedStringHandler.AppendFormatted(j.PerfPct, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uo());
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.epq());
				defaultInterpolatedStringHandler.AppendFormatted(perfFloorPct, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BUR());
				return defaultInterpolatedStringHandler.ToStringAndClear();
			}
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dUZ() + leverWord + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.epR();
		}
		return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.epr();
	}
}
