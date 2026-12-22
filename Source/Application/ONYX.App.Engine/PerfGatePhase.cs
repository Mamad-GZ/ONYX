using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Engine;

internal static class PerfGatePhase
{
	internal readonly record struct Setup(int OffsetKhz, double OffsetScore, double Baseline, string Golden, double ScoreGainFactor, int StepKhz, int Stage = 4, EngineTuning? Tuning = null)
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
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.geA());
			builder.Append(OffsetKhz.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gea());
			builder.Append(OffsetScore.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.geB());
			builder.Append(Baseline.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GZp());
			builder.Append((object?)Golden);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GaS());
			builder.Append(ScoreGainFactor.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GnK());
			builder.Append(StepKhz.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EZx());
			builder.Append(Stage.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GZQ());
			builder.Append(Tuning.ToString());
			return true;
		}
	}

	internal readonly record struct Outcome(int OffsetKhz, double TunedScore, double AbStockScore, BenchObserved? Perf, int GateAttempts, double ClaimGainPct, double ClaimFloorPct, string Why)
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
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.geA());
			builder.Append(OffsetKhz.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gaP());
			builder.Append(TunedScore.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.geb());
			builder.Append(AbStockScore.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gzk());
			builder.Append(Perf.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GzL());
			builder.Append(GateAttempts.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.geC());
			builder.Append(ClaimGainPct.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gec());
			builder.Append(ClaimFloorPct.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MO());
			builder.Append((object?)Why);
			return true;
		}
	}

	internal static IEnumerable<TuneIntent> Run(TuneCtx ctx, Setup s, TuneEngine.Mutation mut = TuneEngine.Mutation.None)
	{
		EngineTuning.GateT t = (s.Tuning ?? EngineTuning.Builtin).Gate;
		int offset = s.OffsetKhz;
		double score = s.OffsetScore;
		BenchObserved? perf = null;
		int attempts = 0;
		double abStock = 0.0;
		double claimGain = 0.0;
		double claimFloor = (s.ScoreGainFactor - 1.0) * 100.0;
		if (offset <= 0)
		{
			ctx.Perf = new Outcome(0, score, 0.0, null, 0, 0.0, claimFloor, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CPd());
			yield break;
		}
		yield return new TuneIntent.Say(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eOP(), s.Stage);
		yield return new TuneIntent.SetLevers(LeverSet.Stock, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.geD());
		yield return new TuneIntent.Bench(t.BenchSeconds, Sampled: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.geD());
		BenchObserved a1 = ctx.Bench;
		double floor = (mut.HasFlag(TuneEngine.Mutation.PerfGateFloorFromColdBaseline) ? (s.Baseline * t.PerfFloorRatio) : HardGateFloor.Perf(a1.Died ? 0.0 : a1.Score, s.Baseline, t));
		string why = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BkV();
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(27, 1);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ged());
		defaultInterpolatedStringHandler.AppendFormatted(40);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dKx());
		yield return new TuneIntent.Say(defaultInterpolatedStringHandler.ToStringAndClear(), 6);
		LeverSet levers = new LeverSet(offset, 0, 0, 0, 0, 0);
		string golden = s.Golden;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(9, 1);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gCU());
		defaultInterpolatedStringHandler.AppendFormatted(offset / 1000);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aeb());
		yield return new TuneIntent.HardGate(levers, floor, golden, defaultInterpolatedStringHandler.ToStringAndClear());
		attempts++;
		TuneObs.Gate gate = ctx.Gate;
		if ((object)gate != null && gate.LeverNotSeated)
		{
			offset = 0;
			why = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CPC();
		}
		else if ((object)gate != null && !gate.Ok)
		{
			offset = Math.Max(0, offset - s.StepKhz / 2);
			yield return new TuneIntent.Say(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.geE(), 6);
			if (offset > 0 && !mut.HasFlag(TuneEngine.Mutation.PerfGateNoRetry))
			{
				LeverSet levers2 = new LeverSet(offset, 0, 0, 0, 0, 0);
				string golden2 = s.Golden;
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(17, 1);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gCU());
				defaultInterpolatedStringHandler.AppendFormatted(offset / 1000);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gzt());
				yield return new TuneIntent.HardGate(levers2, floor, golden2, defaultInterpolatedStringHandler.ToStringAndClear());
				attempts++;
				TuneObs.Gate gate2 = ctx.Gate;
				if ((object)gate2 != null && gate2.Ok)
				{
					score = gate2.Soak.Score;
					perf = gate2.Soak;
				}
				else
				{
					offset = 0;
					why = (((object)gate2 != null && gate2.LeverNotSeated) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CPC() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BoQ());
				}
			}
			else
			{
				offset = 0;
				why = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BoQ();
			}
		}
		else if ((object)gate != null && gate.Ok)
		{
			score = gate.Soak.Score;
			perf = gate.Soak;
		}
		if (offset > 0)
		{
			yield return new TuneIntent.SetLevers(LeverSet.Stock, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gee());
			yield return new TuneIntent.Bench(t.BenchSeconds, Sampled: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gee());
			BenchObserved bench = ctx.Bench;
			double num = (a1.Died ? 0.0 : a1.Score);
			double num2 = (bench.Died ? 0.0 : bench.Score);
			abStock = ((num > 0.0 && num2 > 0.0) ? ((num + num2) / 2.0) : Math.Max(num, num2));
			claimGain = ((abStock > 0.0) ? ((score / abStock - 1.0) * 100.0) : 0.0);
			if (!mut.HasFlag(TuneEngine.Mutation.PerfClaimWithoutFloor) && (abStock <= 0.0 || claimGain < claimFloor))
			{
				yield return new TuneIntent.Say(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.geF(), s.Stage);
				offset = 0;
				score = ((abStock > 0.0) ? abStock : s.Baseline);
				perf = null;
				why = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CoZ();
			}
		}
		ctx.Perf = new Outcome(offset, score, abStock, perf, attempts, claimGain, claimFloor, why);
	}
}
