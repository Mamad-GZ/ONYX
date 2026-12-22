using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Engine;

internal static class AmdClockCoolPhase
{
	internal readonly record struct Setup(float LoadClockMhz, int DriverFloorDelta, double StockScore, float? StockPowerW, float? StockTempC, float? StockMv, float? StockHotC, double PowerFloor, double TempFloor, int PowerPct = 0, string Golden = "", bool Gate = true, EngineTuning? Tuning = null, bool VoltageVeto = true)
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
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GZn());
			builder.Append(StockScore.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GZO());
			builder.Append(StockPowerW.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GZo());
			builder.Append(StockTempC.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FZE());
			builder.Append(StockMv.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FZD());
			builder.Append(StockHotC.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FZB());
			builder.Append(PowerFloor.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FZc());
			builder.Append(TempFloor.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GZP());
			builder.Append(PowerPct.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GZp());
			builder.Append((object?)Golden);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eQp());
			builder.Append(Gate.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GZQ());
			builder.Append(Tuning.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GZq());
			builder.Append(VoltageVeto.ToString());
			return true;
		}
	}

	internal readonly record struct Outcome(bool Accepted, int DeltaMhz, double PerfPct, float? TempC, float? PowerW, float? Mv, float? HotC, float? FanPct, double Score, bool Unstable, string Why, BenchObserved? Soak = null)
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
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GZr());
			builder.Append(DeltaMhz.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FZF());
			builder.Append(PerfPct.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FyW());
			builder.Append(TempC.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Mj());
			builder.Append(PowerW.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eRN());
			builder.Append(Mv.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eRP());
			builder.Append(HotC.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.esR());
			builder.Append(FanPct.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FyV());
			builder.Append(Score.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GZS());
			builder.Append(Unstable.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MO());
			builder.Append((object?)Why);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GZs());
			builder.Append(Soak.ToString());
			return true;
		}
	}

	internal readonly record struct Judge(bool PowerWin, bool TempWin, bool PerfOk, bool VoltAbove, double PerfPct, bool WorthIt)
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
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GZu());
			builder.Append(PerfOk.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GZV());
			builder.Append(VoltAbove.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FZF());
			builder.Append(PerfPct.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GZv());
			builder.Append(WorthIt.ToString());
			return true;
		}
	}

	internal static Judge JudgeOf(BenchObserved o, Setup s, bool voltageVeto)
	{
		return AmdCoolJudge.Of(o, new AmdCoolJudge.Stock(s.StockScore, s.StockPowerW, s.StockTempC, s.StockHotC, s.StockMv), new AmdCoolJudge.Floors(s.PowerFloor, s.TempFloor, (s.Tuning ?? EngineTuning.Builtin).Amd.ClockCoolPerfFloorPct), voltageVeto);
	}

	private static string NotOffered(bool bad, int applied, Judge j, double perfFloorPct)
	{
		return AmdCoolJudge.NotOffered(bad, applied < 0, j, perfFloorPct, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.epo());
	}

	public static IEnumerable<TuneIntent> Run(TuneCtx ctx, Setup s, TuneEngine.Mutation mut = TuneEngine.Mutation.None)
	{
		EngineTuning engineTuning = s.Tuning ?? EngineTuning.Builtin;
		EngineTuning.MaxCoolT tune = engineTuning.MaxCool;
		EngineTuning.AmdT ta = engineTuning.Amd;
		double target = (double)s.LoadClockMhz * tune.LockRatio;
		int delta = AmdMaxCoolPhase.FirstDelta(s.LoadClockMhz, s.DriverFloorDelta);
		yield return new TuneIntent.Say(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GZW(), 4);
		BenchObserved o = default(BenchObserved);
		int applied = 0;
		int attempts = 0;
		for (int attempt = 1; attempt <= ta.CoolMaxAttempts; attempt++)
		{
			string braked = ctx.Braked;
			if (braked != null)
			{
				ctx.AmdClockCool = new Outcome(Accepted: false, 0, 0.0, null, null, null, null, null, 0.0, Unstable: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GZw() + braked);
				yield return new TuneIntent.ClosePhase(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bOF(), attempt - 1, attempt == 1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cvr());
				yield break;
			}
			attempts = attempt;
			LeverSet want = Levers(delta);
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(24, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GZX());
			defaultInterpolatedStringHandler.AppendFormatted(delta);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aeb());
			yield return new TuneIntent.SetLevers(want, defaultInterpolatedStringHandler.ToStringAndClear());
			if (!ctx.LeversSeated)
			{
				ctx.AmdClockCool = new Outcome(Accepted: false, delta, 0.0, null, null, null, null, null, 0.0, Unstable: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GZx());
				yield return new TuneIntent.ClosePhase(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bOF(), attempt, Degenerate: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GZY());
				yield break;
			}
			applied = delta;
			int benchSeconds = tune.BenchSeconds;
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(19, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GZy());
			defaultInterpolatedStringHandler.AppendFormatted(attempt);
			yield return new TuneIntent.Bench(benchSeconds, Sampled: true, defaultInterpolatedStringHandler.ToStringAndClear());
			o = ctx.Bench;
			if (o.Died || o.Score <= 0.0 || !o.Mhz.HasValue || AmdMaxCoolPhase.ReachedTarget(o.Mhz, target) || delta <= s.DriverFloorDelta)
			{
				break;
			}
			delta = AmdMaxCoolPhase.Deepen(delta, o.Mhz.Value, target, s.DriverFloorDelta);
		}
		bool flag = s.Golden.Length > 0 && o.Hash.Length > 0 && o.Hash != s.Golden;
		bool flag2 = o.Died || o.Score <= 0.0 || flag;
		bool veto = s.VoltageVeto && !mut.HasFlag(TuneEngine.Mutation.AmdCoolIgnoresVoltageVeto);
		Judge i = JudgeOf(o, s, veto);
		if (mut.HasFlag(TuneEngine.Mutation.AmdCoolNoPerfFloor))
		{
			i = i with
			{
				PerfOk = true
			};
		}
		if (mut.HasFlag(TuneEngine.Mutation.AmdCoolIgnoresTrade))
		{
			i = i with
			{
				WorthIt = true
			};
		}
		if (flag2 || applied >= 0 || !AmdCoolJudge.Accepts(i))
		{
			string why = NotOffered(flag2, applied, i, ta.ClockCoolPerfFloorPct);
			ctx.AmdClockCool = new Outcome(Accepted: false, applied, i.PerfPct, o.EdgeC, o.Watt, o.Mv ?? o.PeakMv, o.PeakHotC, o.FanPct, o.Score, flag2, why);
			yield return new TuneIntent.ClosePhase(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bOF(), attempts, Degenerate: true, why);
			yield break;
		}
		BenchObserved final = o;
		if (s.Gate && !mut.HasFlag(TuneEngine.Mutation.AmdCoolNoGate))
		{
			LeverSet levers = Levers(applied);
			double floorScore = HardGateFloor.Cooling(s.StockScore, (s.Tuning ?? EngineTuning.Builtin).Gate);
			string golden = s.Golden;
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(26, 1);
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fCJ());
			defaultInterpolatedStringHandler2.AppendFormatted(applied);
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aeb());
			yield return new TuneIntent.HardGate(levers, floorScore, golden, defaultInterpolatedStringHandler2.ToStringAndClear());
			TuneObs.Gate gate = ctx.Gate;
			if (!gate.Ok)
			{
				string why2 = (gate.LeverNotSeated ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GZz() : (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GZZ() + gate.Why + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh()));
				ctx.AmdClockCool = new Outcome(Accepted: false, applied, i.PerfPct, o.EdgeC, o.Watt, o.Mv ?? o.PeakMv, o.PeakHotC, o.FanPct, o.Score, gate.Died, why2);
				yield return new TuneIntent.ClosePhase(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bOF(), attempts, Degenerate: true, why2);
				yield break;
			}
			if (!mut.HasFlag(TuneEngine.Mutation.AmdCoolVerdictFromProbe))
			{
				final = gate.Soak;
				Judge judge = JudgeOf(final, s, veto);
				if (mut.HasFlag(TuneEngine.Mutation.AmdCoolNoPerfFloor))
				{
					judge = judge with
					{
						PerfOk = true
					};
				}
				if (mut.HasFlag(TuneEngine.Mutation.AmdCoolIgnoresTrade))
				{
					judge = judge with
					{
						WorthIt = true
					};
				}
				if (!AmdCoolJudge.Accepts(judge))
				{
					string why3 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GzA() + NotOffered(bad: false, applied, judge, ta.ClockCoolPerfFloorPct);
					ctx.AmdClockCool = new Outcome(Accepted: false, applied, judge.PerfPct, final.EdgeC, final.Watt, final.Mv ?? final.PeakMv, final.PeakHotC, final.FanPct, final.Score, Unstable: false, why3, final);
					yield return new TuneIntent.ClosePhase(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bOF(), attempts, Degenerate: true, why3);
					yield break;
				}
				i = judge;
			}
		}
		ctx.AmdClockCool = new Outcome(Accepted: true, applied, i.PerfPct, final.EdgeC, final.Watt, final.Mv ?? final.PeakMv, final.PeakHotC, final.FanPct, final.Score, Unstable: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BkU(), final);
		yield return new TuneIntent.ClosePhase(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bOF(), attempts, Degenerate: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BkV());
		LeverSet Levers(int d)
		{
			return new LeverSet(d * 1000, 0, 0, 0, 0, s.PowerPct);
		}
	}
}
