using System;
using System.Runtime.CompilerServices;
using System.Text;
using ONYX.App.Models;
using ONYX.App.Services;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Engine;

internal static class ResultAssembler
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

	internal readonly record struct Assembled(TuneResult Result, int OffsetKhz, double ReportBaseline, double TunedScore, double ColdBaseline, double StockHotScore, float? TempStock, float? TempEff, float? PowerStock, float? PowerEff, int UvDeltaMv, int EffLockMhz, int EffCapPcm, bool MaxCoolSaved, double PowerFloor, double TempFloor)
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
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GaW());
			builder.Append(EffLockMhz.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gay());
			builder.Append(EffCapPcm.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GaY());
			builder.Append(MaxCoolSaved.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FZB());
			builder.Append(PowerFloor.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FZc());
			builder.Append(TempFloor.ToString());
			return true;
		}
	}

	private static float? Pick(float? measured, float? fallback)
	{
		return measured ?? fallback;
	}

	internal static Assembled Assemble(TuneCtx ctx, Inputs i, TuneEngine.Mutation mut = TuneEngine.Mutation.None)
	{
		NvRun.Outcome outcome = ctx.Run ?? throw new InvalidOperationException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eSg());
		BaselinePhase.Outcome outcome2 = outcome.Cold ?? throw new InvalidOperationException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eps());
		PerfGatePhase.Outcome outcome3 = ctx.Perf ?? throw new InvalidOperationException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eSH());
		BaselinePhase.Outcome? hot = outcome.Hot;
		TuneEngine.UvOutcome? uv = ctx.Uv;
		MaxCoolPhase.Outcome? maxCool = ctx.MaxCool;
		PowerCapPhase.Outcome? powerCap = ctx.PowerCap;
		double num = hot?.Score ?? 0.0;
		GpuTuneService.NoiseFloor noise = outcome2.Noise;
		int offsetKhz = outcome3.OffsetKhz;
		double num2 = (mut.HasFlag(TuneEngine.Mutation.AssemblerReportBaselineIsCold) ? outcome2.Score : ((offsetKhz <= 0 || !(outcome3.AbStockScore > 0.0)) ? ((num > 0.0) ? num : outcome2.Score) : outcome3.AbStockScore));
		double num3 = ((offsetKhz > 0) ? outcome3.TunedScore : num2);
		bool flag = offsetKhz > 0;
		BenchObserved? perf = outcome3.Perf;
		float? num4 = null;
		float? num5 = null;
		float? num6 = null;
		float? stockHotC = null;
		float? stockFanPct = null;
		if (hot.HasValue)
		{
			BenchObserved last = hot.GetValueOrDefault().Last;
			num6 = (uv?.LockedRef?.Mv ?? uv?.LockedRef?.PeakMv) ?? last.Mv ?? last.PeakMv;
			if (num > 0.0)
			{
				num4 = Pick(last.EdgeC, i.FallbackTempC);
			}
			num5 = Pick(last.Watt, i.FallbackPowerW);
			stockHotC = last.PeakHotC.GetValueOrDefault();
			stockFanPct = last.FanPct.GetValueOrDefault();
		}
		int num7 = 0;
		int value = 0;
		int num8 = 0;
		float? num9 = null;
		float? num10 = null;
		float? num11 = null;
		float? effHotC = null;
		float? effFanPct = null;
		BenchObserved? benchObserved = null;
		if (uv.HasValue)
		{
			TuneEngine.UvOutcome valueOrDefault = uv.GetValueOrDefault();
			if (valueOrDefault.Accepted && !valueOrDefault.NoLockPath)
			{
				num7 = valueOrDefault.LockMhz;
				value = valueOrDefault.ShippedKhz;
				benchObserved = valueOrDefault.Soak;
				goto IL_0391;
			}
		}
		if (uv.HasValue && uv.GetValueOrDefault().NoLockPath && powerCap.HasValue)
		{
			PowerCapPhase.Outcome valueOrDefault2 = powerCap.GetValueOrDefault();
			if (valueOrDefault2.Accepted)
			{
				value = valueOrDefault2.OffsetKhz;
				num8 = valueOrDefault2.CapPcm;
				benchObserved = valueOrDefault2.Confirm;
			}
		}
		goto IL_0391;
		IL_0391:
		if (benchObserved.HasValue)
		{
			BenchObserved valueOrDefault3 = benchObserved.GetValueOrDefault();
			num9 = Pick(valueOrDefault3.EdgeC, i.FallbackTempC);
			num10 = Pick(valueOrDefault3.Watt, i.FallbackPowerW);
			num11 = valueOrDefault3.Mv ?? valueOrDefault3.PeakMv;
			effHotC = valueOrDefault3.PeakHotC.GetValueOrDefault();
			effFanPct = valueOrDefault3.FanPct.GetValueOrDefault();
		}
		int num12;
		if (num6.HasValue)
		{
			float valueOrDefault4 = num6.GetValueOrDefault();
			if (num11.HasValue)
			{
				float valueOrDefault5 = num11.GetValueOrDefault();
				if (valueOrDefault4 > valueOrDefault5)
				{
					num12 = (int)Math.Round(valueOrDefault4 - valueOrDefault5);
					goto IL_045a;
				}
			}
		}
		num12 = 0;
		goto IL_045a;
		IL_045a:
		int num13 = num12;
		string coolBlockedReason = ((!uv.HasValue || !uv.GetValueOrDefault().NoLockPath) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX() : ((num8 > 0 && !mut.HasFlag(TuneEngine.Mutation.AssemblerCoolBlockedIgnoresCap)) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX() : ((powerCap.HasValue && !(powerCap.Value.Why == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cwP())) ? ((powerCap.Value.Why == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cwh()) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.egC() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.egb()) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CQj())));
		TuneResult.MaxCool maxCool2 = null;
		if (maxCool.HasValue)
		{
			MaxCoolPhase.Outcome valueOrDefault6 = maxCool.GetValueOrDefault();
			if (valueOrDefault6.Accepted)
			{
				maxCool2 = new TuneResult.MaxCool
				{
					LockMhz = valueOrDefault6.LockMhz,
					OffsetKhz = valueOrDefault6.OffsetKhz,
					TempC = valueOrDefault6.TempC.GetValueOrDefault(),
					PowerW = valueOrDefault6.PowerW.GetValueOrDefault(),
					HotC = valueOrDefault6.HotC.GetValueOrDefault(),
					FanPct = valueOrDefault6.FanPct.GetValueOrDefault(),
					UvMv = valueOrDefault6.UvMv,
					PerfPct = valueOrDefault6.PerfPct
				};
			}
		}
		return new Assembled(new TuneResult
		{
			HwSignature = i.HwSignature,
			ValidatedAtUtc = i.ValidatedAtUtc,
			CalibLevel = i.RunLevel,
			BaselineMpxs = num2,
			TempStockC = num4,
			StockHotC = stockHotC,
			PowerStockW = num5,
			StockFanPct = stockFanPct,
			OffsetKhz = offsetKhz,
			TunedMpxs = num3,
			PerfHotC = (flag ? (perf?.PeakHotC).GetValueOrDefault() : 0f),
			PerfPowerW = (flag ? (perf?.Watt).GetValueOrDefault() : 0f),
			PerfFanPct = (flag ? (perf?.FanPct).GetValueOrDefault() : 0f),
			PerfPlPct = 0,
			EffOffsetKhz = value,
			EffLockMhz = num7,
			EffCapPcm = num8,
			TempEffC = num9,
			EffHotC = effHotC,
			PowerEffW = num10,
			EffFanPct = effFanPct,
			FanPinHeld = (i.FanPinHeld && !outcome.PinBroken),
			UvCurveNv = (uv?.CurveNv ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()),
			UvDeltaMv = num13,
			UvMvFloor = (uv?.MvFloor ?? 0),
			Ladder = new TuneResult.LadderBase
			{
				L3CoreKhz = offsetKhz,
				L3UvOffKhz = value,
				L3AmdUvMv = 0,
				L3McLockMhz = (maxCool2?.LockMhz).GetValueOrDefault(),
				L3McOffKhz = (maxCool2?.OffsetKhz).GetValueOrDefault()
			},
			MaxCooling = maxCool2,
			CoolBlockedReason = coolBlockedReason
		}, offsetKhz, num2, num3, outcome2.Score, num, num4, num9, num5, num10, num13, num7, num8, (object)maxCool2 != null, noise.PowerFloor, noise.TempFloor);
	}
}
