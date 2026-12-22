using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using ONYX.App.Services;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Engine;

internal static class AmdMaxCoolPhase
{
	internal readonly record struct Setup(float LoadClockMhz, int DriverFloorDelta, int UvCapMv, double StockScore, float? CoolPowerW, float? CoolTempC, float? StockPowerW, float? StockTempC, double PowerFloor, double TempFloor, int PowerPct = 0, float? StockMv = null, string Golden = "", bool Gate = true, EngineTuning? Tuning = null, bool DiedBefore = false, int DiedUvMv = 0)
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GZM());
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
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GZm());
			builder.Append(LoadClockMhz.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GZN());
			builder.Append(DriverFloorDelta.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GzC());
			builder.Append(UvCapMv.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GZn());
			builder.Append(StockScore.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gAI());
			builder.Append(CoolPowerW.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gAi());
			builder.Append(CoolTempC.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GZO());
			builder.Append(StockPowerW.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GZo());
			builder.Append(StockTempC.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FZB());
			builder.Append(PowerFloor.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FZc());
			builder.Append(TempFloor.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GZP());
			builder.Append(PowerPct.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FZE());
			builder.Append(StockMv.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GZp());
			builder.Append((object?)Golden);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eQp());
			builder.Append(Gate.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GZQ());
			builder.Append(Tuning.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gAJ());
			builder.Append(DiedBefore.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gAj());
			builder.Append(DiedUvMv.ToString());
			return true;
		}
	}

	internal readonly record struct Outcome(bool Accepted, int FmaxDeltaMhz, double PerfPct, float? TempC, float? PowerW, float? Mv, bool Unstable, string Why, float? HotC = null, float? FanPct = null, int UvMv = 0, bool VoltageMediated = false, BenchObserved? Soak = null, bool AtFactoryVolt = false, bool Hung = false, bool Retired = false)
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GmS());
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
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GZR());
			builder.Append(Accepted.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gAK());
			builder.Append(FmaxDeltaMhz.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FZF());
			builder.Append(PerfPct.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FyW());
			builder.Append(TempC.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Mj());
			builder.Append(PowerW.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eRN());
			builder.Append(Mv.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GZS());
			builder.Append(Unstable.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MO());
			builder.Append((object?)Why);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eRP());
			builder.Append(HotC.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.esR());
			builder.Append(FanPct.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gAk());
			builder.Append(UvMv.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gAL());
			builder.Append(VoltageMediated.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GZs());
			builder.Append(Soak.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gAl());
			builder.Append(AtFactoryVolt.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gAM());
			builder.Append(Hung.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fBr());
			builder.Append(Retired.ToString());
			return true;
		}
	}

	internal readonly record struct Judge(bool PowerWin, bool TempWin, bool BeatsCool, bool VoltageCooling, bool PerfOk, float? SavesW, float? SavesC, string Basis, bool WorthIt)
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GZT());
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
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GZt());
			builder.Append(PowerWin.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GZU());
			builder.Append(TempWin.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gAm());
			builder.Append(BeatsCool.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FZj());
			builder.Append(VoltageCooling.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GZu());
			builder.Append(PerfOk.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gAN());
			builder.Append(SavesW.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gAn());
			builder.Append(SavesC.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FZJ());
			builder.Append((object?)Basis);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GZv());
			builder.Append(WorthIt.ToString());
			return true;
		}
	}

	internal static int? UvAfterDeath(int uvCap, bool diedBefore, int diedUvMv)
	{
		if (diedBefore)
		{
			if (diedUvMv >= 0)
			{
				return null;
			}
			return 0;
		}
		return uvCap;
	}

	internal static int FirstDelta(float loadClockMhz, int driverFloorDelta)
	{
		return Math.Max(driverFloorDelta, -(int)Math.Round((double)loadClockMhz * 0.07));
	}

	internal static bool ReachedTarget(float? measuredMhz, double targetMhz)
	{
		if (measuredMhz.HasValue)
		{
			return (double)measuredMhz.GetValueOrDefault() <= targetMhz * 1.01;
		}
		return false;
	}

	internal static int Deepen(int current, float measuredMhz, double targetMhz, int driverFloor)
	{
		return Math.Max(driverFloor, current - Math.Max((int)Math.Round((double)measuredMhz - targetMhz), 10));
	}

	internal static bool Accepts(Judge j)
	{
		if (j.BeatsCool && j.PerfOk)
		{
			return j.WorthIt;
		}
		return false;
	}

	internal static Judge JudgeOf(BenchObserved o, Setup s, bool ignoreTrade)
	{
		var (num, num2, basis) = GpuTuneService.MaxCoolBasis(s.CoolPowerW, s.CoolTempC, s.StockPowerW, s.StockTempC);
		float? num3;
		float? watt;
		if (num.HasValue)
		{
			float valueOrDefault = num.GetValueOrDefault();
			watt = o.Watt;
			if (watt.HasValue)
			{
				float valueOrDefault2 = watt.GetValueOrDefault();
				num3 = valueOrDefault - valueOrDefault2;
				goto IL_01cb;
			}
		}
		num3 = null;
		goto IL_01cb;
		IL_0080:
		float? num4;
		float? savesC = num4;
		float? savesW;
		int num5 = ((savesW.HasValue && (double)savesW.GetValueOrDefault() >= s.PowerFloor) ? 1 : 0);
		int num6 = ((savesC.HasValue && (double)savesC.GetValueOrDefault() >= s.TempFloor) ? 1 : 0);
		bool flag = (byte)num6 != 0;
		bool flag2 = !o.Watt.HasValue && !o.EdgeC.HasValue;
		bool beatsCool = (byte)(num5 | (flag ? 1 : 0) | (flag2 ? 1 : 0)) != 0;
		watt = o.Mhz;
		int num7 = ((watt.HasValue && (double)watt.GetValueOrDefault() >= (double)s.LoadClockMhz * (s.Tuning ?? EngineTuning.Builtin).Amd.CoolClockUnmovedRatio) ? 1 : 0);
		int num8;
		if (savesW.HasValue)
		{
			float valueOrDefault3 = savesW.GetValueOrDefault();
			if (num.HasValue)
			{
				num8 = (((double)valueOrDefault3 >= Math.Max(val2: 0.08 * (double)num.GetValueOrDefault(), val1: 5.0 * s.PowerFloor)) ? 1 : 0);
				goto IL_0219;
			}
		}
		num8 = 0;
		goto IL_0219;
		IL_01cb:
		savesW = num3;
		if (num2.HasValue)
		{
			float valueOrDefault4 = num2.GetValueOrDefault();
			watt = o.EdgeC;
			if (watt.HasValue)
			{
				float valueOrDefault5 = watt.GetValueOrDefault();
				num4 = valueOrDefault4 - valueOrDefault5;
				goto IL_0080;
			}
		}
		num4 = null;
		goto IL_0080;
		IL_0219:
		bool flag3 = (byte)num8 != 0;
		bool flag4 = s.StockScore > 0.0 && o.Score >= s.StockScore * 0.9;
		bool voltageCooling = (byte)(num7 & (flag3 ? 1 : 0) & (flag4 ? 1 : 0)) != 0;
		bool worthIt = ignoreTrade || GpuTuneService.CoolingTradeIsWorthIt(s.StockPowerW, o.Watt, s.StockScore, o.Score);
		return new Judge((byte)num5 != 0, flag, beatsCool, voltageCooling, flag4, savesW, savesC, basis, worthIt);
	}

	public static IEnumerable<TuneIntent> Run(TuneCtx ctx, Setup s, TuneEngine.Mutation mut = TuneEngine.Mutation.None)
	{
		EngineTuning engineTuning = s.Tuning ?? EngineTuning.Builtin;
		EngineTuning.MaxCoolT tune = engineTuning.MaxCool;
		EngineTuning.AmdT ta = engineTuning.Amd;
		double target = (double)s.LoadClockMhz * tune.LockRatio;
		int delta = FirstDelta(s.LoadClockMhz, s.DriverFloorDelta);
		int? num = UvAfterDeath(s.UvCapMv, s.DiedBefore, s.DiedUvMv);
		int uvMv;
		bool atFactoryVolt;
		int attempts;
		BenchObserved final;
		bool voltageMediated;
		int fmaxDeltaMhz;
		double perfPct;
		float? edgeC;
		float? watt;
		float? mv;
		string why3;
		float? peakHotC;
		float? fanPct;
		int uvMv2;
		if (num.HasValue)
		{
			uvMv = num.GetValueOrDefault();
			atFactoryVolt = uvMv == 0 && s.UvCapMv != 0;
			yield return new TuneIntent.Say(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eOR());
			BenchObserved o = default(BenchObserved);
			attempts = 0;
			bool hung = false;
			for (int attempt = 1; attempt <= ta.CoolMaxAttempts; attempt++)
			{
				string braked = ctx.Braked;
				if (braked != null)
				{
					ctx.AmdMaxCool = new Outcome(Accepted: false, 0, 0.0, null, null, null, Unstable: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GZw() + braked);
					yield return new TuneIntent.ClosePhase(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bOe(), attempt - 1, attempt == 1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cvr());
					yield break;
				}
				attempts = attempt;
				LeverSet want = Levers(delta);
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(21, 1);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gAP());
				defaultInterpolatedStringHandler.AppendFormatted(delta);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aeb());
				yield return new TuneIntent.SetLevers(want, defaultInterpolatedStringHandler.ToStringAndClear());
				if (!ctx.LeversSeated)
				{
					ctx.AmdMaxCool = new Outcome(Accepted: false, delta, 0.0, null, null, null, Unstable: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GZx());
					yield return new TuneIntent.ClosePhase(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bOe(), attempt, Degenerate: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GZY());
					yield break;
				}
				int benchSeconds = tune.BenchSeconds;
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(16, 1);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gAp());
				defaultInterpolatedStringHandler.AppendFormatted(attempt);
				yield return new TuneIntent.Bench(benchSeconds, Sampled: true, defaultInterpolatedStringHandler.ToStringAndClear());
				o = ctx.Bench;
				if (o.Died || o.Score <= 0.0)
				{
					if (ClockScanRules.WasHang(o.Score, o.Hash == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZx()))
					{
						hung = true;
						yield return new TuneIntent.RememberCrash(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bOe(), uvMv, delta, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gzp());
					}
					break;
				}
				if (!o.Mhz.HasValue || ReachedTarget(o.Mhz, target) || delta <= s.DriverFloorDelta)
				{
					break;
				}
				delta = Deepen(delta, o.Mhz.Value, target, s.DriverFloorDelta);
			}
			bool flag = s.Golden.Length > 0 && o.Hash.Length > 0 && o.Hash != s.Golden;
			bool flag2 = o.Died || o.Score <= 0.0 || flag;
			bool allowVoltage = !mut.HasFlag(TuneEngine.Mutation.AmdMaxCoolIgnoresTrade);
			Judge i = JudgeOf(o, s, !allowVoltage);
			if (flag2 || !Accepts(i))
			{
				string why = (flag2 ? (flag ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.epr() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.czg()) : ((!i.BeatsCool) ? (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.erD() + i.Basis + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.erc()) : ((!i.PerfOk) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gAQ() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.epP())));
				ctx.AmdMaxCool = new Outcome(Accepted: false, delta, 0.0, o.EdgeC, o.Watt, o.Mv, flag2, why, o.PeakHotC, o.FanPct, 0, VoltageMediated: false, null, atFactoryVolt, hung);
				yield return new TuneIntent.ClosePhase(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bOe(), attempts, Degenerate: true, why);
				yield break;
			}
			final = o;
			voltageMediated = i.VoltageCooling;
			if (s.Gate && !mut.HasFlag(TuneEngine.Mutation.AmdMaxCoolNoGate))
			{
				LeverSet levers = Levers(delta);
				double floorScore = HardGateFloor.Cooling(s.StockScore, (s.Tuning ?? EngineTuning.Builtin).Gate);
				string golden = s.Golden;
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(25, 2);
				defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fCH());
				defaultInterpolatedStringHandler2.AppendFormatted(delta);
				defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dia());
				defaultInterpolatedStringHandler2.AppendFormatted(uvMv);
				defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.adz());
				yield return new TuneIntent.HardGate(levers, floorScore, golden, defaultInterpolatedStringHandler2.ToStringAndClear());
				TuneObs.Gate g = ctx.Gate;
				if (!g.Ok)
				{
					bool gateHung = g.Died && !g.Stalled;
					if (gateHung)
					{
						yield return new TuneIntent.RememberCrash(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bOe(), uvMv, delta, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gAq());
					}
					string why2 = (g.LeverNotSeated ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GZz() : (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GZZ() + g.Why + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh()));
					ctx.AmdMaxCool = new Outcome(Accepted: false, delta, 0.0, o.EdgeC, o.Watt, o.Mv, g.Died, why2, o.PeakHotC, o.FanPct, 0, VoltageMediated: false, null, atFactoryVolt, gateHung);
					yield return new TuneIntent.ClosePhase(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bOe(), attempts, Degenerate: true, why2);
					yield break;
				}
				if (!mut.HasFlag(TuneEngine.Mutation.AmdMaxCoolVerdictFromProbe))
				{
					final = g.Soak;
					Judge judge = JudgeOf(final, s, !allowVoltage);
					if (!Accepts(judge))
					{
						ctx.AmdMaxCool = new Outcome(Accepted: false, delta, 0.0, final.EdgeC, final.Watt, final.Mv ?? final.PeakMv, Unstable: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gAR(), final.PeakHotC, final.FanPct, 0, VoltageMediated: false, final);
						yield return new TuneIntent.ClosePhase(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bOe(), attempts, Degenerate: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gAR());
						yield break;
					}
					voltageMediated = judge.VoltageCooling;
					i = judge;
				}
			}
			float? num2 = final.Mv ?? final.PeakMv;
			fmaxDeltaMhz = delta;
			perfPct = ((s.StockScore > 0.0) ? Math.Round(final.Score / s.StockScore * 100.0, 1) : 0.0);
			edgeC = final.EdgeC;
			watt = final.Watt;
			mv = num2;
			why3 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.erC() + i.Basis + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.erc() + (voltageMediated ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gAr() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			peakHotC = final.PeakHotC;
			fanPct = final.FanPct;
			float? stockMv = s.StockMv;
			if (stockMv.HasValue)
			{
				float valueOrDefault = stockMv.GetValueOrDefault();
				if (num2.HasValue)
				{
					float valueOrDefault2 = num2.GetValueOrDefault();
					if (valueOrDefault > valueOrDefault2)
					{
						uvMv2 = (int)Math.Round(valueOrDefault - valueOrDefault2);
						goto IL_0cba;
					}
				}
			}
			uvMv2 = 0;
			goto IL_0cba;
		}
		ctx.AmdMaxCool = new Outcome(Accepted: false, 0, 0.0, null, null, null, Unstable: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gAO(), null, null, 0, VoltageMediated: false, null, AtFactoryVolt: false, Hung: false, Retired: true);
		yield return new TuneIntent.ClosePhase(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bOe(), 0, Degenerate: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gAo());
		yield break;
		IL_0cba:
		ctx.AmdMaxCool = new Outcome(Accepted: true, fmaxDeltaMhz, perfPct, edgeC, watt, mv, Unstable: false, why3, peakHotC, fanPct, uvMv2, voltageMediated, final, atFactoryVolt);
		yield return new TuneIntent.ClosePhase(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bOe(), attempts, Degenerate: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BkV());
		LeverSet Levers(int d)
		{
			return new LeverSet(d * 1000, 0, 0, 0, uvMv, s.PowerPct);
		}
	}
}
