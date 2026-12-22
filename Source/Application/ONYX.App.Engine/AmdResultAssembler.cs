using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Text;
using ONYX.App.Models;
using ONYX.App.Services;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Engine;

internal static class AmdResultAssembler
{
	internal readonly record struct Inputs(int RunLevel, string HwSignature, string ValidatedAtUtc, bool FanPinHeld, float? FallbackTempC, float? FallbackPowerW)
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eTF());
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
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gaL());
			builder.Append(RunLevel.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gal());
			builder.Append((object?)HwSignature);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gaM());
			builder.Append((object?)ValidatedAtUtc);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gak());
			builder.Append(FanPinHeld.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gam());
			builder.Append(FallbackTempC.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gaN());
			builder.Append(FallbackPowerW.ToString());
			return true;
		}
	}

	internal readonly record struct Assembled(TuneResult Result, int OffsetKhz, double ReportBaseline, double TunedScore, double ColdBaseline, double StockHotScore, float? TempStock, float? TempEff, float? PowerStock, float? PowerEff, int UvDeltaMv, int AmdUvDeltaMv, double AmdUvGainPct, int AmdCoolDeltaMhz, int AmdCoolPowerPct, bool MaxCoolSaved, double PowerFloor, double TempFloor)
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gan());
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
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gaO());
			builder.Append(Result);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gau());
			builder.Append(OffsetKhz.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gao());
			builder.Append(ReportBaseline.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gaP());
			builder.Append(TunedScore.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gap());
			builder.Append(ColdBaseline.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gaQ());
			builder.Append(StockHotScore.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gaq());
			builder.Append(TempStock.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gaR());
			builder.Append(TempEff.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gar());
			builder.Append(PowerStock.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gaS());
			builder.Append(PowerEff.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gas());
			builder.Append(UvDeltaMv.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gav());
			builder.Append(AmdUvDeltaMv.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gaw());
			builder.Append(AmdUvGainPct.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GaZ());
			builder.Append(AmdCoolDeltaMhz.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gaz());
			builder.Append(AmdCoolPowerPct.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GaY());
			builder.Append(MaxCoolSaved.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FZB());
			builder.Append(PowerFloor.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FZc());
			builder.Append(TempFloor.ToString());
			return true;
		}
	}

	internal enum CoolSlot
	{
		None,
		Clock,
		Paired,
		Power
	}

	private static float? Pick(float? measured, float? fallback)
	{
		return measured ?? fallback;
	}

	internal static CoolSlot CoolOwner(AmdClockCoolPhase.Outcome? cc, AmdPairedPhase.Outcome? pr, AmdPowerCoolPhase.Outcome? pc)
	{
		CoolSlot best = CoolSlot.None;
		float? bestW = null;
		Offer(CoolSlot.Clock, cc?.Accepted ?? false, cc?.PowerW);
		Offer(CoolSlot.Paired, pr?.Accepted ?? false, pr?.PowerW);
		Offer(CoolSlot.Power, pc?.Accepted ?? false, pc?.PowerW);
		return best;
		void Offer(CoolSlot slot, bool accepted, float? w)
		{
			if (accepted)
			{
				if (best == CoolSlot.None)
				{
					best = slot;
					bestW = w;
				}
				else if (w.HasValue)
				{
					float valueOrDefault = w.GetValueOrDefault();
					if (bestW.HasValue)
					{
						float valueOrDefault2 = bestW.GetValueOrDefault();
						if (valueOrDefault < valueOrDefault2 - 0.5f)
						{
							best = slot;
							bestW = w;
						}
					}
				}
			}
		}
	}

	internal static string CurveText(IReadOnlyList<AmdUvPhase.Point>? curve)
	{
		if (curve == null || curve.Count == 0)
		{
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		}
		List<string> list = new List<string>(curve.Count);
		foreach (AmdUvPhase.Point item in curve)
		{
			IFormatProvider invariantCulture = CultureInfo.InvariantCulture;
			DefaultInterpolatedStringHandler handler = new DefaultInterpolatedStringHandler(5, 6, invariantCulture);
			handler.AppendFormatted(item.Mv);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CU());
			handler.AppendFormatted(item.Score, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CU());
			handler.AppendFormatted(item.EdgeC.GetValueOrDefault(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CU());
			handler.AppendFormatted(item.Watt.GetValueOrDefault(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CU());
			handler.AppendFormatted(item.Mhz.GetValueOrDefault(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CU());
			handler.AppendFormatted(item.MeasuredMv.GetValueOrDefault(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
			list.Add(string.Create(invariantCulture, ref handler));
		}
		return string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.PZ(), list);
	}

	internal static Assembled Assemble(TuneCtx ctx, Inputs i, TuneEngine.Mutation mut = TuneEngine.Mutation.None)
	{
		AmdRun.Outcome outcome = ctx.Amd ?? throw new InvalidOperationException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.epS());
		BaselinePhase.Outcome outcome2 = outcome.Cold ?? throw new InvalidOperationException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eps());
		BaselinePhase.Outcome? hot = outcome.Hot;
		double num = hot?.Score ?? 0.0;
		GpuTuneService.NoiseFloor noise = outcome2.Noise;
		AmdMaxCoolPhase.Outcome? amdMaxCool = ctx.AmdMaxCool;
		AmdClockCoolPhase.Outcome? amdClockCool = ctx.AmdClockCool;
		AmdPowerCoolPhase.Outcome? amdPowerCool = ctx.AmdPowerCool;
		AmdPairedPhase.Outcome? amdPaired = ctx.AmdPaired;
		int num2 = outcome.LastGoodMhz * 1000;
		double num3 = ((!mut.HasFlag(TuneEngine.Mutation.AmdAssemblerReportBaselineIsCold)) ? ((num > 0.0) ? num : outcome2.Score) : outcome2.Score);
		double num4 = ((outcome.LastGoodScore > 0.0) ? outcome.LastGoodScore : num3);
		float? num5 = null;
		float? num6 = null;
		float? num7 = null;
		float? stockHotC = null;
		float? stockFanPct = null;
		if (hot.HasValue)
		{
			BaselinePhase.Outcome valueOrDefault = hot.GetValueOrDefault();
			num7 = valueOrDefault.Last.Mv ?? valueOrDefault.Last.PeakMv;
			if (num > 0.0)
			{
				num5 = Pick(valueOrDefault.Last.EdgeC, i.FallbackTempC);
			}
			num6 = Pick(valueOrDefault.Last.Watt, i.FallbackPowerW);
			stockHotC = valueOrDefault.Last.PeakHotC.GetValueOrDefault();
			stockFanPct = valueOrDefault.Last.FanPct.GetValueOrDefault();
		}
		float? num8 = null;
		float? num9 = null;
		float? num10 = null;
		float? effHotC = 0f;
		float? effFanPct = 0f;
		double num11 = 0.0;
		int num12 = outcome.UvCapMv;
		AmdUvPhase.Outcome? amdUv;
		if (mut.HasFlag(TuneEngine.Mutation.AmdAssemblerPerfWithUvFromRequest))
		{
			amdUv = ctx.AmdUv;
			if (amdUv.HasValue && amdUv.GetValueOrDefault().CapMv < 0)
			{
				num12 = ctx.AmdUv.Value.CapMv;
			}
		}
		amdUv = ctx.AmdUv;
		bool flag = amdUv.HasValue && amdUv.GetValueOrDefault().BoughtClock && !mut.HasFlag(TuneEngine.Mutation.AmdAssemblerBoughtClockOwnsCooling);
		CoolSlot coolSlot = CoolOwner(amdClockCool, amdPaired, amdPowerCool);
		if (outcome.UvCapMv < 0)
		{
			BenchObserved? uvSoak = outcome.UvSoak;
			if (uvSoak.HasValue)
			{
				BenchObserved valueOrDefault2 = uvSoak.GetValueOrDefault();
				if (!flag)
				{
					num8 = Pick(valueOrDefault2.EdgeC, i.FallbackTempC);
					num9 = Pick(valueOrDefault2.Watt, i.FallbackPowerW);
					num10 = valueOrDefault2.PeakMv;
					effHotC = valueOrDefault2.PeakHotC.GetValueOrDefault();
					effFanPct = valueOrDefault2.FanPct.GetValueOrDefault();
					num11 = outcome.UvFinalScore;
					goto IL_0567;
				}
			}
		}
		if (coolSlot == CoolSlot.Clock && amdClockCool.HasValue)
		{
			AmdClockCoolPhase.Outcome valueOrDefault3 = amdClockCool.GetValueOrDefault();
			num8 = Pick(valueOrDefault3.TempC, i.FallbackTempC);
			num9 = Pick(valueOrDefault3.PowerW, i.FallbackPowerW);
			num10 = valueOrDefault3.Mv;
			effHotC = valueOrDefault3.HotC.GetValueOrDefault();
			effFanPct = valueOrDefault3.FanPct.GetValueOrDefault();
			num11 = valueOrDefault3.Score;
		}
		else if (coolSlot == CoolSlot.Paired && amdPaired.HasValue)
		{
			AmdPairedPhase.Outcome valueOrDefault4 = amdPaired.GetValueOrDefault();
			num8 = Pick(valueOrDefault4.TempC, i.FallbackTempC);
			num9 = Pick(valueOrDefault4.PowerW, i.FallbackPowerW);
			num10 = valueOrDefault4.Mv;
			effHotC = valueOrDefault4.HotC.GetValueOrDefault();
			effFanPct = valueOrDefault4.FanPct.GetValueOrDefault();
			num11 = valueOrDefault4.Score;
		}
		else if (coolSlot == CoolSlot.Power && amdPowerCool.HasValue)
		{
			AmdPowerCoolPhase.Outcome valueOrDefault5 = amdPowerCool.GetValueOrDefault();
			num8 = Pick(valueOrDefault5.TempC, i.FallbackTempC);
			num9 = Pick(valueOrDefault5.PowerW, i.FallbackPowerW);
			num10 = valueOrDefault5.Mv;
			effHotC = valueOrDefault5.HotC.GetValueOrDefault();
			effFanPct = valueOrDefault5.FanPct.GetValueOrDefault();
			num11 = valueOrDefault5.Score;
		}
		goto IL_0567;
		IL_05f0:
		bool flag2;
		string amdMaxCoolCrash = ((!flag2) ? ((amdMaxCool.HasValue && amdMaxCool.GetValueOrDefault().Hung) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CRS() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oF());
		TuneResult tuneResult;
		tuneResult.AmdMaxCoolCrash = amdMaxCoolCrash;
		TuneResult.MaxCool maxCool;
		tuneResult.MaxCooling = maxCool;
		tuneResult.CoolBlockedReason = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		int num13;
		double num14;
		return new Assembled(tuneResult, num2, num3, num4, outcome2.Score, num, num5, num8, num6, num9, num13, outcome.UvCapMv, num14, (coolSlot == CoolSlot.Clock) ? amdClockCool.Value.DeltaMhz : 0, 0, (object)maxCool != null, noise.PowerFloor, noise.TempFloor);
		IL_0525:
		int value;
		tuneResult.AmdMaxCoolDeltaMhz = value;
		int num15;
		if (amdMaxCool.HasValue)
		{
			AmdMaxCoolPhase.Outcome valueOrDefault6 = amdMaxCool.GetValueOrDefault();
			if (valueOrDefault6.Accepted)
			{
				num15 = (valueOrDefault6.AtFactoryVolt ? 1 : 0);
				goto IL_0699;
			}
		}
		num15 = 0;
		goto IL_0699;
		IL_0567:
		num14 = ((num11 > 0.0 && num > 0.0) ? Math.Round((num11 / num - 1.0) * 100.0, 1) : 0.0);
		int num16;
		if (num7.HasValue)
		{
			float valueOrDefault7 = num7.GetValueOrDefault();
			if (num10.HasValue)
			{
				float valueOrDefault8 = num10.GetValueOrDefault();
				if (valueOrDefault7 > valueOrDefault8)
				{
					num16 = (int)Math.Round(valueOrDefault7 - valueOrDefault8);
					goto IL_06e8;
				}
			}
		}
		num16 = 0;
		goto IL_06e8;
		IL_06e8:
		num13 = num16;
		maxCool = null;
		if (amdMaxCool.HasValue)
		{
			AmdMaxCoolPhase.Outcome valueOrDefault9 = amdMaxCool.GetValueOrDefault();
			if (valueOrDefault9.Accepted)
			{
				maxCool = new TuneResult.MaxCool
				{
					LockMhz = 0,
					OffsetKhz = 0,
					TempC = valueOrDefault9.TempC.GetValueOrDefault(),
					PowerW = valueOrDefault9.PowerW.GetValueOrDefault(),
					HotC = valueOrDefault9.HotC.GetValueOrDefault(),
					FanPct = valueOrDefault9.FanPct.GetValueOrDefault(),
					UvMv = valueOrDefault9.UvMv,
					PerfPct = valueOrDefault9.PerfPct
				};
			}
		}
		BenchObserved? perfObs = outcome.PerfObs;
		tuneResult = new TuneResult
		{
			HwSignature = i.HwSignature,
			ValidatedAtUtc = i.ValidatedAtUtc,
			CalibLevel = i.RunLevel,
			BaselineMpxs = num3,
			TempStockC = num5,
			StockHotC = stockHotC,
			PowerStockW = num6,
			StockFanPct = stockFanPct,
			OffsetKhz = num2,
			TunedMpxs = num4,
			PerfHotC = (perfObs?.PeakHotC).GetValueOrDefault(),
			PerfPowerW = (perfObs?.Watt).GetValueOrDefault(),
			PerfFanPct = (perfObs?.FanPct).GetValueOrDefault(),
			PerfPlPct = outcome.PerfPlPct,
			EffOffsetKhz = 0,
			EffLockMhz = 0,
			EffCapPcm = 0,
			TempEffC = num8,
			EffHotC = effHotC,
			PowerEffW = num9,
			EffFanPct = effFanPct,
			FanPinHeld = (i.FanPinHeld && !outcome.PinBroken),
			UvCurve = CurveText(ctx.AmdUv?.Curve),
			UvLastGoodMv = (ctx.AmdUv?.LastGoodMv ?? 0),
			UvDeltaMv = num13,
			Ladder = new TuneResult.LadderBase
			{
				L3CoreKhz = num2,
				L3UvOffKhz = 0,
				L3AmdUvMv = outcome.UvCapMv,
				L3McLockMhz = 0,
				L3McOffKhz = 0
			},
			AmdUvDeltaMv = num12,
			AmdUvCapMv = 0,
			AmdUvGainPct = num14,
			AmdPerfWithUv = (num12 < 0),
			AmdUvBoughtClock = (ctx.AmdUv?.BoughtClock ?? false),
			AmdCoolDeltaMhz = ((coolSlot == CoolSlot.Clock) ? amdClockCool.Value.DeltaMhz : ((coolSlot == CoolSlot.Paired && amdPaired.Value.PinKind == AmdPairedPhase.Pin.Fmax) ? amdPaired.Value.PinFmaxMhz : 0)),
			AmdCoolUvMv = ((coolSlot == CoolSlot.Paired) ? amdPaired.Value.UvMv : 0),
			AmdCoolPowerPct = ((coolSlot == CoolSlot.Power) ? amdPowerCool.Value.PowerPct : ((coolSlot == CoolSlot.Paired && amdPaired.Value.PinKind == AmdPairedPhase.Pin.Power) ? amdPaired.Value.PinPowerPct : 0))
		};
		if (amdMaxCool.HasValue)
		{
			AmdMaxCoolPhase.Outcome valueOrDefault10 = amdMaxCool.GetValueOrDefault();
			if (valueOrDefault10.Accepted)
			{
				value = valueOrDefault10.FmaxDeltaMhz;
				goto IL_0525;
			}
		}
		value = 0;
		goto IL_0525;
		IL_0699:
		tuneResult.AmdMaxCoolFactoryVolt = (byte)num15 != 0;
		if (amdMaxCool.HasValue)
		{
			AmdMaxCoolPhase.Outcome valueOrDefault11 = amdMaxCool.GetValueOrDefault();
			if (valueOrDefault11.Retired || (valueOrDefault11.Hung && valueOrDefault11.AtFactoryVolt))
			{
				flag2 = true;
				goto IL_05f0;
			}
		}
		flag2 = false;
		goto IL_05f0;
	}
}
