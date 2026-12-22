using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using ONYX.App.Services;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Engine;

internal static class ClockScanPhase
{
	internal readonly record struct Setup(double Baseline, string Golden, int StepKhz, int MaxScanKhz, int FatalKhz, int AnchorKhz, int Level, int Stage = 3, EngineTuning? Tuning = null, bool PeakRecheck = true)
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
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fTo());
			builder.Append(Baseline.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GZp());
			builder.Append((object?)Golden);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GnK());
			builder.Append(StepKhz.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gbA());
			builder.Append(MaxScanKhz.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gba());
			builder.Append(FatalKhz.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gbB());
			builder.Append(AnchorKhz.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GAB());
			builder.Append(Level.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EZx());
			builder.Append(Stage.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GZQ());
			builder.Append(Tuning.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gbb());
			builder.Append(PeakRecheck.ToString());
			return true;
		}
	}

	internal readonly record struct Outcome(int LastGoodKhz, double LastGoodScore, int PreMarginKhz, int FailedKhz, bool FailedWasHang, int CoreFatalKhz, bool KneeConfirmed, int BestKhz, double BestScore, ScanStop Stop, int CeilingKhz, int CeilingBeforeClampKhz, int Steps, bool BisectTried, bool AnchorCapped)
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
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gbC());
			builder.Append(LastGoodKhz.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GzK());
			builder.Append(LastGoodScore.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gbc());
			builder.Append(PreMarginKhz.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gbD());
			builder.Append(FailedKhz.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gbd());
			builder.Append(FailedWasHang.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gbE());
			builder.Append(CoreFatalKhz.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gbe());
			builder.Append(KneeConfirmed.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gbF());
			builder.Append(BestKhz.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gzf());
			builder.Append(BestScore.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gbf());
			builder.Append(Stop.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gbG());
			builder.Append(CeilingKhz.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gbg());
			builder.Append(CeilingBeforeClampKhz.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GSH());
			builder.Append(Steps.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gbH());
			builder.Append(BisectTried.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GzJ());
			builder.Append(AnchorCapped.ToString());
			return true;
		}
	}

	internal static IEnumerable<TuneIntent> Run(TuneCtx ctx, Setup s, TuneEngine.Mutation mut = TuneEngine.Mutation.None)
	{
		EngineTuning.ScanT t = (s.Tuning ?? EngineTuning.Builtin).Scan;
		int ceiling = BoundaryMemory.ClampCeiling(s.MaxScanKhz, s.FatalKhz, s.StepKhz);
		int lastGood = 0;
		double lastGoodScore = s.Baseline;
		int failed = 0;
		bool failedWasHang = false;
		int best = 0;
		double bestScore = s.Baseline;
		int flat = 0;
		bool knee = false;
		bool peakRechecked = false;
		int steps = 0;
		ScanStop stop = ScanStop.Ceiling;
		yield return new TuneIntent.PlanSweep(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gbh(), s.StepKhz, ceiling, s.StepKhz);
		for (int step2 = s.StepKhz; step2 <= ceiling; step2 += s.StepKhz)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(21, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gbI());
			defaultInterpolatedStringHandler.AppendFormatted(step2 / 1000);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dpl());
			yield return new TuneIntent.Say(defaultInterpolatedStringHandler.ToStringAndClear(), s.Stage);
			LeverSet want = new LeverSet(step2, 0, 0, 0, 0, 0);
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(15, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gbi());
			defaultInterpolatedStringHandler.AppendFormatted(step2 / 1000);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aeb());
			yield return new TuneIntent.SetLevers(want, defaultInterpolatedStringHandler.ToStringAndClear());
			if (!ctx.LeversSeated)
			{
				stop = ((ctx.Last is TuneObs.Levers { Actual: { CoreOffsetKhz: >0 } actual } && ClockScanRules.ReadbackCeiling(readOk: true, actual.CoreOffsetKhz, step2).HasValue) ? ScanStop.ReadbackCeiling : ScanStop.LeverRefused);
				break;
			}
			int benchSeconds = t.BenchSeconds;
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(15, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gbi());
			defaultInterpolatedStringHandler.AppendFormatted(step2 / 1000);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aeb());
			yield return new TuneIntent.Bench(benchSeconds, Sampled: true, defaultInterpolatedStringHandler.ToStringAndClear());
			steps++;
			BenchObserved o = ctx.Bench;
			bool stalled = o.Hash == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZx();
			if (ClockScanRules.Unstable(o.Score, o.Hash, s.Golden, stalled, s.Baseline, t))
			{
				failed = step2;
				failedWasHang = ClockScanRules.WasHang(o.Score, stalled);
				if (failedWasHang && !mut.HasFlag(TuneEngine.Mutation.ScanForgetsTheHang))
				{
					yield return new TuneIntent.RememberFatal(step2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gzp());
				}
				stop = ScanStop.Unstable;
				break;
			}
			lastGood = step2;
			if (o.Score > bestScore)
			{
				bestScore = o.Score;
				best = step2;
				flat = 0;
				continue;
			}
			int num;
			if (ClockScanRules.LooksLikeKnee(o.Score, bestScore, t))
			{
				if (!mut.HasFlag(TuneEngine.Mutation.ScanKneeWithoutConfirm))
				{
					int benchSeconds2 = t.BenchSeconds;
					defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(23, 1);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gbJ());
					defaultInterpolatedStringHandler.AppendFormatted(step2 / 1000);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aeb());
					yield return new TuneIntent.Bench(benchSeconds2, Sampled: true, defaultInterpolatedStringHandler.ToStringAndClear());
					steps++;
					BenchObserved bench = ctx.Bench;
					if (!ClockScanRules.KneeConfirmed(bench.Score, bench.Hash, s.Golden, bestScore, t))
					{
						if (bench.Score > bestScore)
						{
							bestScore = bench.Score;
							best = step2;
							flat = 0;
							continue;
						}
						num = flat + 1;
						flat = num;
						if (!TuneEngine.ScanHitFlat(num, t))
						{
							continue;
						}
						stop = ScanStop.Flat;
						break;
					}
				}
				if (!peakRechecked && s.PeakRecheck && best > 0 && best != step2)
				{
					peakRechecked = true;
					LeverSet want2 = new LeverSet(best, 0, 0, 0, 0, 0);
					defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(29, 1);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gbj());
					defaultInterpolatedStringHandler.AppendFormatted(best / 1000);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aeb());
					yield return new TuneIntent.SetLevers(want2, defaultInterpolatedStringHandler.ToStringAndClear());
					if (ctx.LeversSeated)
					{
						int benchSeconds3 = t.BenchSeconds;
						defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(29, 1);
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gbj());
						defaultInterpolatedStringHandler.AppendFormatted(best / 1000);
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aeb());
						yield return new TuneIntent.Bench(benchSeconds3, Sampled: true, defaultInterpolatedStringHandler.ToStringAndClear());
						steps++;
						BenchObserved bench2 = ctx.Bench;
						if (bench2.Score > 0.0 && (s.Golden.Length <= 0 || bench2.Hash.Length <= 0 || !(bench2.Hash != s.Golden)))
						{
							bestScore = ClockScanRules.MergedPeak(bestScore, bench2.Score);
							if (!ClockScanRules.LooksLikeKnee(o.Score, bestScore, t))
							{
								num = flat + 1;
								flat = num;
								if (TuneEngine.ScanHitFlat(num, t))
								{
									stop = ScanStop.Flat;
									break;
								}
								continue;
							}
						}
					}
				}
				knee = true;
				stop = ScanStop.Knee;
				break;
			}
			num = flat + 1;
			flat = num;
			if (!TuneEngine.ScanHitFlat(num, t))
			{
				continue;
			}
			stop = ScanStop.Flat;
			break;
		}
		if (best < lastGood)
		{
			lastGood = best;
			lastGoodScore = ((best > 0) ? bestScore : s.Baseline);
		}
		bool bisect = false;
		if (failed > 0 && failed - lastGood > 15000 && !mut.HasFlag(TuneEngine.Mutation.ScanNoBisect))
		{
			int step2 = (lastGood + failed) / 2 / 15000 * 15000;
			LeverSet want3 = new LeverSet(step2, 0, 0, 0, 0, 0);
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(22, 1);
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gbK());
			defaultInterpolatedStringHandler2.AppendFormatted(step2 / 1000);
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aeb());
			yield return new TuneIntent.SetLevers(want3, defaultInterpolatedStringHandler2.ToStringAndClear());
			if (ctx.LeversSeated)
			{
				bisect = true;
				int benchSeconds4 = t.BenchSeconds;
				defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(22, 1);
				defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gbK());
				defaultInterpolatedStringHandler2.AppendFormatted(step2 / 1000);
				defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aeb());
				yield return new TuneIntent.Bench(benchSeconds4, Sampled: true, defaultInterpolatedStringHandler2.ToStringAndClear());
				steps++;
				BenchObserved bench3 = ctx.Bench;
				if (bench3.Score > bestScore && (s.Golden.Length <= 0 || bench3.Hash.Length <= 0 || !(bench3.Hash != s.Golden)))
				{
					lastGood = step2;
					lastGoodScore = Math.Max(lastGoodScore, bench3.Score);
				}
			}
		}
		int coreFatal = ((failedWasHang && failed > 0) ? failed : s.FatalKhz);
		int preMargin = lastGood;
		bool num2 = failed > 0 || knee;
		bool anchorCapped = false;
		if (!mut.HasFlag(TuneEngine.Mutation.ScanIgnoresRememberedAnchor) && s.AnchorKhz > 0 && s.AnchorKhz < lastGood)
		{
			lastGood = s.AnchorKhz;
			anchorCapped = true;
		}
		if (num2 && ClockScanRules.AnchorIsEvidenced(knee, failed, best, s.StepKhz))
		{
			yield return new TuneIntent.RememberAnchor(preMargin, knee ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gbL() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gbk());
		}
		int num3 = GpuTuneService.ApplySafetyMargin(lastGood, failed, failedWasHang, coreFatal, s.Level, (s.Tuning ?? EngineTuning.Builtin).Margin);
		if (num3 != lastGood)
		{
			lastGood = num3;
			lastGoodScore = s.Baseline;
		}
		ctx.Scan = new Outcome(lastGood, lastGoodScore, preMargin, failed, failedWasHang, coreFatal, knee, best, bestScore, stop, ceiling, s.MaxScanKhz, steps, bisect, anchorCapped);
		yield return new TuneIntent.ClosePhase(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gbh(), steps, steps == 0, stop.ToString());
	}
}
