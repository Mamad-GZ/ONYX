using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using ONYX.App.Services;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Engine;

internal static class BaselinePhase
{
	internal readonly record struct Setup(LeverSet Levers, int Runs, int Seconds, GpuTuneService.NoiseFloor Stored, bool FanPinned, bool GateOnNoise, string Axis = "baseline", int Stage = 0, bool Optional = false, EngineTuning? Tuning = null, AbortReason RefusedReason = AbortReason.HelperRefused, string? RefusedHuman = null)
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
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gBs());
			builder.Append(Levers.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gbd());
			builder.Append(Runs.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.erB());
			builder.Append(Seconds.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gBT());
			builder.Append(Stored);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gau());
			builder.Append(FanPinned.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gBt());
			builder.Append(GateOnNoise.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gBU());
			builder.Append((object?)Axis);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EZx());
			builder.Append(Stage.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gBu());
			builder.Append(Optional.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GZQ());
			builder.Append(Tuning.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gBV());
			builder.Append(RefusedReason.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gBv());
			builder.Append((object?)RefusedHuman);
			return true;
		}
	}

	internal readonly record struct Outcome(double Score, string Golden, BenchObserved Last, GpuTuneService.NoiseFloor Fresh, GpuTuneService.NoiseFloor Noise, bool Retried, bool NoiseRemeasured)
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
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.esp());
			builder.Append(Score.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GZp());
			builder.Append((object?)Golden);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gBW());
			builder.Append(Last.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fs());
			builder.Append(Fresh);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eQP());
			builder.Append(Noise);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gBw());
			builder.Append(Retried.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gBX());
			builder.Append(NoiseRemeasured.ToString());
			return true;
		}
	}

	internal static IEnumerable<TuneIntent> Run(TuneCtx ctx, Setup s, Action<Outcome> emit, TuneEngine.Mutation mut = TuneEngine.Mutation.None)
	{
		yield return new TuneIntent.SetLevers(s.Levers, s.Axis + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.erc());
		if (!ctx.LeversSeated)
		{
			string text = s.Axis + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gBx();
			if (s.RefusedReason == AbortReason.LeverNotSeated && ctx.Last is TuneObs.Levers levers)
			{
				text = text + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CU() + AmdGpuPort.RefusedKind(levers.Why);
			}
			yield return new TuneIntent.DeclareStop(s.RefusedReason, text, s.RefusedHuman ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cwp());
			yield break;
		}
		bool retried = false;
		bool remeasured = false;
		int runs = Math.Max(2, s.Runs);
		Outcome obj;
		while (true)
		{
			List<BenchObserved> benches = new List<BenchObserved>(runs);
			bool dead = false;
			for (int i = 1; i <= runs; i++)
			{
				int seconds = s.Seconds;
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(2, 3);
				defaultInterpolatedStringHandler.AppendFormatted(s.Axis);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
				defaultInterpolatedStringHandler.AppendFormatted(i);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
				defaultInterpolatedStringHandler.AppendFormatted(runs);
				yield return new TuneIntent.Bench(seconds, Sampled: true, defaultInterpolatedStringHandler.ToStringAndClear());
				BenchObserved bench = ctx.Bench;
				if (bench.Died)
				{
					dead = true;
					break;
				}
				benches.Add(bench);
			}
			if (dead)
			{
				if (retried || mut.HasFlag(TuneEngine.Mutation.BaselineNoRetry))
				{
					if (s.Optional)
					{
						yield return new TuneIntent.Say(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gBY(), s.Stage);
					}
					else
					{
						yield return new TuneIntent.DeclareStop(AbortReason.BenchTimedOut, s.Axis + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gBy(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CXO());
					}
					yield break;
				}
				retried = true;
				continue;
			}
			double mean2 = 0.0;
			foreach (BenchObserved item in benches)
			{
				mean2 += item.Score;
			}
			mean2 /= (double)benches.Count;
			EngineTuning.NoiseT tn = (s.Tuning ?? EngineTuning.Builtin).Noise;
			GpuTuneService.NoiseFloor fresh = NoiseRules.Fresh(benches, s.FanPinned && benches.TrueForAll((BenchObserved b) => !b.PinBroken), tn);
			if (!mut.HasFlag(TuneEngine.Mutation.BaselineNoNoisePersist))
			{
				yield return new TuneIntent.RememberNoise(fresh);
			}
			GpuTuneService.NoiseFloor noiseFloor = NoiseRules.Winner(fresh, s.Stored);
			obj = new Outcome(mean2, benches[benches.Count - 1].Hash, benches[benches.Count - 1], fresh, noiseFloor, retried, remeasured);
			if (!s.GateOnNoise || mut.HasFlag(TuneEngine.Mutation.BaselineNoNoiseGate) || NoiseGate.Usable(noiseFloor.ScorePct, tn))
			{
				break;
			}
			if (!remeasured)
			{
				remeasured = true;
				yield return new TuneIntent.Say(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gBZ(), s.Stage);
				continue;
			}
			emit(obj);
			yield return new TuneIntent.DeclareStop(AbortReason.None, s.Axis + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gBz(), NoiseGate.StopNote(noiseFloor.ScorePct, tn));
			yield break;
		}
		emit(obj);
	}
}
