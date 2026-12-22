using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using ONYX.App.Services;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Engine;

internal static class AmdCombinedPhase
{
	internal readonly record struct Setup(double BaseScore, int CeilingMhz, int StepMhz, int UvCapMv = 0, int PowerPct = 0, string Golden = "", int Level = 3, int AnchorMhz = 0, int FatalMhz = 0, double ScoreGainFactor = 1.0, bool BenchBase = false, int Stage = 0, EngineTuning? Tuning = null, bool ClockMustRise = false, int StockTopClockMhz = 0)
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
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gza());
			builder.Append(BaseScore.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GzB());
			builder.Append(CeilingMhz.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gzb());
			builder.Append(StepMhz.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GzC());
			builder.Append(UvCapMv.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GZP());
			builder.Append(PowerPct.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GZp());
			builder.Append((object?)Golden);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GAB());
			builder.Append(Level.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gzc());
			builder.Append(AnchorMhz.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GzD());
			builder.Append(FatalMhz.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GaS());
			builder.Append(ScoreGainFactor.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gzd());
			builder.Append(BenchBase.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EZx());
			builder.Append(Stage.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GZQ());
			builder.Append(Tuning.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GzE());
			builder.Append(ClockMustRise.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gze());
			builder.Append(StockTopClockMhz.ToString());
			return true;
		}
	}

	internal readonly record struct Outcome(int BestMhz, double BestScore, int StepsWalked, string Why, int RawBestMhz = 0, int ShippedMhz = 0, BenchObserved? Best = null, bool BaseFailed = false, double BaseScore = 0.0, int CeilingMhz = 0, bool AnchorCapped = false, int LastGoodMhz = 0, double LastGoodScore = 0.0, BenchObserved? Perf = null, int GateAttempts = 0, string GateWhy = "", BenchObserved? Base = null)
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
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GzF());
			builder.Append(BestMhz.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gzf());
			builder.Append(BestScore.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GzG());
			builder.Append(StepsWalked.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MO());
			builder.Append((object?)Why);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gzg());
			builder.Append(RawBestMhz.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GzH());
			builder.Append(ShippedMhz.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gzh());
			builder.Append(Best.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GzI());
			builder.Append(BaseFailed.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gzi());
			builder.Append(BaseScore.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GzB());
			builder.Append(CeilingMhz.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GzJ());
			builder.Append(AnchorCapped.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gzj());
			builder.Append(LastGoodMhz.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GzK());
			builder.Append(LastGoodScore.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gzk());
			builder.Append(Perf.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GzL());
			builder.Append(GateAttempts.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gzl());
			builder.Append((object?)GateWhy);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eQo());
			builder.Append(Base.ToString());
			return true;
		}
	}

	internal static IEnumerable<TuneIntent> Run(TuneCtx ctx, Setup s, TuneEngine.Mutation mut = TuneEngine.Mutation.None)
	{
		EngineTuning t = s.Tuning ?? EngineTuning.Builtin;
		double baseScore = s.BaseScore;
		BenchObserved? baseObs = null;
		if (s.BenchBase)
		{
			yield return new TuneIntent.SetLevers(Levers(0), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GzM());
			if (!ctx.LeversSeated)
			{
				ctx.AmdCombined = new Outcome(0, 0.0, 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gzm(), 0, 0, null, BaseFailed: true, 0.0, 0, AnchorCapped: false, 0, 0.0, null, 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
				yield return new TuneIntent.ClosePhase(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GzN(), 0, Degenerate: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gzm());
				yield break;
			}
			yield return new TuneIntent.Bench(10, Sampled: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gzn());
			BenchObserved b = ctx.Bench;
			if (b.Died || b.Score <= 0.0 || (s.Golden.Length > 0 && b.Hash.Length > 0 && b.Hash != s.Golden))
			{
				yield return new TuneIntent.Say(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GzO(), s.Stage);
				string why3 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CQZ();
				double score = b.Score;
				ctx.AmdCombined = new Outcome(0, 0.0, 0, why3, 0, 0, null, BaseFailed: true, score, 0, AnchorCapped: false, 0, 0.0, null, 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
				yield return new TuneIntent.ClosePhase(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GzN(), 0, Degenerate: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CQZ());
				yield break;
			}
			baseScore = b.Score;
			baseObs = b;
		}
		if (s.ClockMustRise)
		{
			string text = FactoryPowerBaseVerdict(baseObs?.InLoadMhz, s.StockTopClockMhz, s.StepMhz);
			if (text != null)
			{
				ctx.AmdCombined = new Outcome(BestScore: baseScore, Why: text, BaseScore: baseScore, Base: baseObs, BestMhz: 0, StepsWalked: 0, RawBestMhz: 0, ShippedMhz: 0, Best: null, BaseFailed: false, CeilingMhz: 0, AnchorCapped: false, LastGoodMhz: 0, LastGoodScore: 0.0, Perf: null, GateAttempts: 0, GateWhy: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CPd());
				yield return new TuneIntent.ClosePhase(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GzN(), 0, Degenerate: true, text);
				yield break;
			}
		}
		int ceiling = (mut.HasFlag(TuneEngine.Mutation.AmdCombIgnoresFatalCeiling) ? s.CeilingMhz : (BoundaryMemory.ClampCeiling(s.CeilingMhz * 1000, s.FatalMhz * 1000, s.StepMhz * 1000) / 1000));
		yield return new TuneIntent.Say(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gzo(), s.Stage);
		yield return new TuneIntent.PlanSweep(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GzN(), s.StepMhz, ceiling, s.StepMhz);
		int best = 0;
		double bestScore = baseScore;
		BenchObserved? bestObs = null;
		int rawBest = 0;
		double rawBestScore = baseScore;
		int flat = 0;
		int lastStable = 0;
		int walked = 0;
		string why2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CQu();
		for (int d = s.StepMhz; d <= ceiling; d += s.StepMhz)
		{
			LeverSet want = Levers(d);
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(9, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BmR());
			defaultInterpolatedStringHandler.AppendFormatted(d);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aeb());
			yield return new TuneIntent.SetLevers(want, defaultInterpolatedStringHandler.ToStringAndClear());
			if (!ctx.LeversSeated)
			{
				why2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CBi();
				break;
			}
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(13, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fCG());
			defaultInterpolatedStringHandler.AppendFormatted(d);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aeb());
			yield return new TuneIntent.Bench(10, Sampled: true, defaultInterpolatedStringHandler.ToStringAndClear());
			walked++;
			BenchObserved b = ctx.Bench;
			bool flag = !mut.HasFlag(TuneEngine.Mutation.AmdCombIgnoresArtifact) && s.Golden.Length > 0 && b.Hash.Length > 0 && b.Hash != s.Golden;
			if (b.Died || b.Score <= 0.0 || flag || b.Score < baseScore * t.Scan.StableFloorRatio)
			{
				why2 = ((!(b.Score <= 0.0)) ? (flag ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aES() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.epT()) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CEz());
				if (lastStable > 0)
				{
					yield return new TuneIntent.RememberAnchor(lastStable * 1000, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GzP());
				}
				if (b.Score <= 0.0 && !mut.HasFlag(TuneEngine.Mutation.AmdCombForgetsTheHang))
				{
					yield return new TuneIntent.RememberFatal(d * 1000, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gzp());
				}
				break;
			}
			if (s.ClockMustRise && !StepClockRose(b.InLoadMhz, baseObs?.InLoadMhz, d, s.StepMhz))
			{
				why2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Crq();
				break;
			}
			lastStable = d;
			if (b.Score > rawBestScore)
			{
				rawBestScore = b.Score;
				rawBest = d;
			}
			double num = (mut.HasFlag(TuneEngine.Mutation.AmdCombRawBest) ? 1.0 : s.ScoreGainFactor);
			if (b.Score > bestScore * num)
			{
				bestScore = b.Score;
				best = d;
				bestObs = b;
				flat = 0;
				continue;
			}
			int num2 = flat + 1;
			flat = num2;
			if (num2 >= t.Amd.CombPlateauSteps && !mut.HasFlag(TuneEngine.Mutation.AmdCombNoPlateauStop))
			{
				why2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CQl();
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(67, 1);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GzQ());
				defaultInterpolatedStringHandler.AppendFormatted(best);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gzq());
				yield return new TuneIntent.Say(defaultInterpolatedStringHandler.ToStringAndClear(), s.Stage);
				break;
			}
		}
		bool anchored = false;
		if (best > 0 && s.AnchorMhz > 0 && s.AnchorMhz < best && !mut.HasFlag(TuneEngine.Mutation.AmdCombIgnoresAnchor))
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(70, 1);
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GzR());
			defaultInterpolatedStringHandler2.AppendFormatted(s.AnchorMhz);
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gzr());
			yield return new TuneIntent.Say(defaultInterpolatedStringHandler2.ToStringAndClear(), s.Stage);
			best = s.AnchorMhz;
			anchored = true;
		}
		int shipped = (mut.HasFlag(TuneEngine.Mutation.AmdCombNoMargin) ? best : GpuTuneService.AmdCoreMarginMhz(best, s.FatalMhz, s.Level, t.Margin));
		int lastGood = 0;
		double lastGoodScore = 0.0;
		BenchObserved? perf = null;
		int gateAttempts = 0;
		string gateWhy = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CPd();
		if (shipped > 0)
		{
			if (mut.HasFlag(TuneEngine.Mutation.AmdCombNoGate))
			{
				lastGood = shipped;
				lastGoodScore = bestScore;
				perf = bestObs;
				gateWhy = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GzS();
			}
			else
			{
				double floor = HardGateFloor.Combined(baseScore, t.Gate);
				LeverSet levers = Levers(shipped);
				string golden = s.Golden;
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler3 = new DefaultInterpolatedStringHandler(18, 1);
				defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FZp());
				defaultInterpolatedStringHandler3.AppendFormatted(shipped);
				defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aeb());
				yield return new TuneIntent.HardGate(levers, floor, golden, defaultInterpolatedStringHandler3.ToStringAndClear());
				TuneObs.Gate gate = ctx.Gate;
				gateAttempts = 1;
				if (gate.LeverNotSeated)
				{
					gateWhy = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GZY();
				}
				else if (gate.Ok)
				{
					lastGood = shipped;
					lastGoodScore = gate.Soak.Score;
					perf = gate.Soak;
					gateWhy = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bmr();
				}
				else
				{
					int fatalMhz = s.FatalMhz;
					if (gate.Died && !mut.HasFlag(TuneEngine.Mutation.AmdCombGateDeathNotFatal))
					{
						yield return new TuneIntent.RememberFatal(shipped * 1000, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gzs());
						fatalMhz = shipped;
					}
					int d = (mut.HasFlag(TuneEngine.Mutation.AmdCombGateBackOffHalfStep) ? (shipped - s.StepMhz / 2) : GpuTuneService.AmdCoreMarginMhz(shipped, fatalMhz, s.Level, t.Margin));
					if (d <= 0 || mut.HasFlag(TuneEngine.Mutation.AmdCombGateNoRetry))
					{
						gateWhy = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cZO();
					}
					else
					{
						defaultInterpolatedStringHandler3 = new DefaultInterpolatedStringHandler(48, 1);
						defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GzT());
						defaultInterpolatedStringHandler3.AppendFormatted(d);
						defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dpl());
						yield return new TuneIntent.Say(defaultInterpolatedStringHandler3.ToStringAndClear(), s.Stage);
						LeverSet levers2 = Levers(d);
						string golden2 = s.Golden;
						defaultInterpolatedStringHandler3 = new DefaultInterpolatedStringHandler(26, 1);
						defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FZp());
						defaultInterpolatedStringHandler3.AppendFormatted(d);
						defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gzt());
						yield return new TuneIntent.HardGate(levers2, floor, golden2, defaultInterpolatedStringHandler3.ToStringAndClear());
						TuneObs.Gate gate2 = ctx.Gate;
						gateAttempts = 2;
						if (gate2.LeverNotSeated)
						{
							gateWhy = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bor();
						}
						else if (gate2.Ok)
						{
							lastGood = d;
							lastGoodScore = gate2.Soak.Score;
							perf = gate2.Soak;
							gateWhy = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CQX();
						}
						else
						{
							if (gate2.Died && !mut.HasFlag(TuneEngine.Mutation.AmdCombGateDeathNotFatal))
							{
								yield return new TuneIntent.RememberFatal(d * 1000, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GzU());
							}
							gateWhy = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BoQ();
						}
					}
				}
			}
		}
		ctx.AmdCombined = new Outcome(best, bestScore, walked, why2, rawBest, shipped, bestObs, BaseFailed: false, baseScore, ceiling, anchored, lastGood, lastGoodScore, perf, gateAttempts, gateWhy, baseObs);
		yield return new TuneIntent.ClosePhase(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GzN(), walked, best == 0, why2);
		LeverSet Levers(int dMhz)
		{
			return new LeverSet(dMhz * 1000, 0, 0, 0, s.UvCapMv, s.PowerPct);
		}
	}

	internal static string? FactoryPowerBaseVerdict(float? baseMhz, int stockTopMhz, int stepMhz)
	{
		if (baseMhz.HasValue)
		{
			float valueOrDefault = baseMhz.GetValueOrDefault();
			if (stockTopMhz > 0 && (double)valueOrDefault < (double)stockTopMhz - (double)stepMhz / 2.0)
			{
				return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aSI();
			}
			return null;
		}
		return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aSh();
	}

	internal static bool StepClockRose(float? stepMhz, float? baseMhz, int requestedMhz, int sweepStepMhz)
	{
		if (stepMhz.HasValue)
		{
			float valueOrDefault = stepMhz.GetValueOrDefault();
			if (baseMhz.HasValue)
			{
				float valueOrDefault2 = baseMhz.GetValueOrDefault();
				return (double)(valueOrDefault - valueOrDefault2) >= (double)requestedMhz - (double)sweepStepMhz / 2.0;
			}
		}
		return false;
	}
}
