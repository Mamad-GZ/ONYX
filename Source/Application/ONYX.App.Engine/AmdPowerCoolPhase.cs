using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Engine;

internal static class AmdPowerCoolPhase
{
	internal readonly record struct Setup(int PowerFloorPct, double StockScore, float? StockPowerW, float? StockTempC, float? StockHotC, float? StockMv, double PowerFloor, double TempFloor, int BenchSeconds, string Golden = "", bool Gate = true, EngineTuning? Tuning = null, bool VoltageVeto = true)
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
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gaG());
			builder.Append(PowerFloorPct.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GZn());
			builder.Append(StockScore.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GZO());
			builder.Append(StockPowerW.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GZo());
			builder.Append(StockTempC.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FZD());
			builder.Append(StockHotC.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FZE());
			builder.Append(StockMv.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FZB());
			builder.Append(PowerFloor.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FZc());
			builder.Append(TempFloor.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gAT());
			builder.Append(BenchSeconds.ToString());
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

	internal readonly record struct Outcome(bool Accepted, int PowerPct, double PerfPct, float? TempC, float? PowerW, float? Mv, float? HotC, float? FanPct, double Score, bool Unstable, string Why, BenchObserved? Soak = null, IReadOnlyList<Point>? Curve = null)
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
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GZP());
			builder.Append(PowerPct.ToString());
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
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gAv());
			builder.Append(Curve);
			return true;
		}
	}

	internal readonly record struct Point(int Pct, double Score, double PerfPct, float? Watt, float? EdgeC, float? HotC)
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fRG());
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
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gag());
			builder.Append(Pct.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FyV());
			builder.Append(Score.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FZF());
			builder.Append(PerfPct.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eRO());
			builder.Append(Watt.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eRo());
			builder.Append(EdgeC.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eRP());
			builder.Append(HotC.ToString());
			return true;
		}
	}

	internal static int[] Ladder(int floorPct)
	{
		if (floorPct < 0)
		{
			return new int[3]
			{
				floorPct,
				floorPct / 2,
				floorPct / 4
			};
		}
		return Array.Empty<int>();
	}

	public static IEnumerable<TuneIntent> Run(TuneCtx ctx, Setup s, TuneEngine.Mutation mut = TuneEngine.Mutation.None)
	{
		double floorPct = (s.Tuning ?? EngineTuning.Builtin).Amd.PowerCoolPerfFloorPct;
		AmdCoolJudge.Stock stock = new AmdCoolJudge.Stock(s.StockScore, s.StockPowerW, s.StockTempC, s.StockHotC, s.StockMv);
		AmdCoolJudge.Floors floors = new AmdCoolJudge.Floors(s.PowerFloor, s.TempFloor, floorPct);
		int[] ladder = Ladder(s.PowerFloorPct);
		if (ladder.Length == 0)
		{
			ctx.AmdPowerCool = new Outcome(Accepted: false, 0, 0.0, null, null, null, null, null, 0.0, Unstable: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gaH());
			yield return new TuneIntent.ClosePhase(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bOf(), 0, Degenerate: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bBB());
			yield break;
		}
		yield return new TuneIntent.Say(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gah(), 4);
		List<Point> curve = new List<Point>();
		int bestPct = 0;
		BenchObserved best = default(BenchObserved);
		int attempts = 0;
		int[] array = ladder;
		foreach (int pct in array)
		{
			string braked = ctx.Braked;
			if (braked != null)
			{
				ctx.AmdPowerCool = new Outcome(Accepted: false, 0, 0.0, null, null, null, null, null, 0.0, Unstable: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GZw() + braked, null, curve);
				yield return new TuneIntent.ClosePhase(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bOf(), attempts, attempts == 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cvr());
				yield break;
			}
			attempts++;
			LeverSet want = Levers(pct);
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(23, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gaI());
			defaultInterpolatedStringHandler.AppendFormatted(pct);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BUR());
			yield return new TuneIntent.SetLevers(want, defaultInterpolatedStringHandler.ToStringAndClear());
			if (!ctx.LeversSeated)
			{
				break;
			}
			int benchSeconds = s.BenchSeconds;
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(16, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fCI());
			defaultInterpolatedStringHandler.AppendFormatted(pct);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BUR());
			yield return new TuneIntent.Bench(benchSeconds, Sampled: true, defaultInterpolatedStringHandler.ToStringAndClear());
			BenchObserved bench = ctx.Bench;
			if (bench.Died || bench.Score <= 0.0)
			{
				break;
			}
			double num = ((s.StockScore > 0.0) ? (bench.Score / s.StockScore * 100.0) : 0.0);
			curve.Add(new Point(pct, bench.Score, num, bench.Watt, bench.EdgeC, bench.PeakHotC));
			if (bestPct == 0 && num >= floorPct)
			{
				bestPct = pct;
				best = bench;
			}
		}
		if (bestPct == 0)
		{
			string text;
			if (curve.Count != 0)
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(48, 1);
				defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gai());
				defaultInterpolatedStringHandler2.AppendFormatted(100.0 - floorPct, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ui());
				defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gaJ());
				text = defaultInterpolatedStringHandler2.ToStringAndClear();
			}
			else
			{
				text = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gaj();
			}
			string why = text;
			ctx.AmdPowerCool = new Outcome(Accepted: false, 0, 0.0, null, null, null, null, null, 0.0, Unstable: false, why, null, curve);
			yield return new TuneIntent.ClosePhase(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bOf(), attempts, Degenerate: true, why);
			yield break;
		}
		bool flag = s.Golden.Length > 0 && best.Hash.Length > 0 && best.Hash != s.Golden;
		bool flag2 = best.Died || best.Score <= 0.0 || flag;
		bool veto = s.VoltageVeto && !mut.HasFlag(TuneEngine.Mutation.AmdCoolIgnoresVoltageVeto);
		AmdClockCoolPhase.Judge i = AmdCoolJudge.Of(best, stock, floors, veto);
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
		if (flag2 || !AmdCoolJudge.Accepts(i))
		{
			string why2 = AmdCoolJudge.NotOffered(flag2, leverSet: true, i, floorPct, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gaK());
			ctx.AmdPowerCool = new Outcome(Accepted: false, bestPct, i.PerfPct, best.EdgeC, best.Watt, best.Mv ?? best.PeakMv, best.PeakHotC, best.FanPct, best.Score, flag2, why2, null, curve);
			yield return new TuneIntent.ClosePhase(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bOf(), attempts, Degenerate: true, why2);
			yield break;
		}
		BenchObserved final = best;
		if (s.Gate && !mut.HasFlag(TuneEngine.Mutation.AmdCoolNoGate))
		{
			LeverSet levers = Levers(bestPct);
			double floorScore = HardGateFloor.Cooling(s.StockScore, (s.Tuning ?? EngineTuning.Builtin).Gate);
			string golden = s.Golden;
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler3 = new DefaultInterpolatedStringHandler(19, 1);
			defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gak());
			defaultInterpolatedStringHandler3.AppendFormatted(bestPct);
			defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BUR());
			yield return new TuneIntent.HardGate(levers, floorScore, golden, defaultInterpolatedStringHandler3.ToStringAndClear());
			TuneObs.Gate gate = ctx.Gate;
			if (!gate.Ok)
			{
				string why3 = (gate.LeverNotSeated ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GZz() : (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GZZ() + gate.Why + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh()));
				ctx.AmdPowerCool = new Outcome(Accepted: false, bestPct, i.PerfPct, best.EdgeC, best.Watt, best.Mv ?? best.PeakMv, best.PeakHotC, best.FanPct, best.Score, gate.Died, why3, null, curve);
				yield return new TuneIntent.ClosePhase(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bOf(), attempts, Degenerate: true, why3);
				yield break;
			}
			if (!mut.HasFlag(TuneEngine.Mutation.AmdCoolVerdictFromProbe))
			{
				final = gate.Soak;
				AmdClockCoolPhase.Judge judge = AmdCoolJudge.Of(final, stock, floors, veto);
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
					string why4 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GzA() + AmdCoolJudge.NotOffered(bad: false, leverSet: true, judge, floorPct, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gaK());
					ctx.AmdPowerCool = new Outcome(Accepted: false, bestPct, judge.PerfPct, final.EdgeC, final.Watt, final.Mv ?? final.PeakMv, final.PeakHotC, final.FanPct, final.Score, Unstable: false, why4, final, curve);
					yield return new TuneIntent.ClosePhase(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bOf(), attempts, Degenerate: true, why4);
					yield break;
				}
				i = judge;
			}
		}
		ctx.AmdPowerCool = new Outcome(Accepted: true, bestPct, i.PerfPct, final.EdgeC, final.Watt, final.Mv ?? final.PeakMv, final.PeakHotC, final.FanPct, final.Score, Unstable: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BkU(), final, curve);
		yield return new TuneIntent.ClosePhase(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bOf(), attempts, Degenerate: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BkV());
		static LeverSet Levers(int amdPowerPct)
		{
			return new LeverSet(0, 0, 0, 0, 0, amdPowerPct);
		}
	}
}
