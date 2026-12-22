using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Engine;

internal static class VramPhase
{
	internal readonly record struct Setup(int StartKhz, int CeilingKhz, int StepKhz, EngineTuning? Tuning = null, float? StockMemC = null)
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
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gfd());
			builder.Append(StartKhz.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gbG());
			builder.Append(CeilingKhz.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GnK());
			builder.Append(StepKhz.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GZQ());
			builder.Append(Tuning.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gfB());
			builder.Append(StockMemC.ToString());
			return true;
		}
	}

	internal readonly record struct Outcome(int LastCleanKhz, int StepsTested, string StopReason, double FirstGbps = 0.0, double LastGbps = 0.0, double BestGbps = 0.0, int LastTriedKhz = 0, string RefusalWhy = "", int CleanSteps = 0)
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
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gfE());
			builder.Append(LastCleanKhz.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gfe());
			builder.Append(StepsTested.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gei());
			builder.Append((object?)StopReason);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gfF());
			builder.Append(FirstGbps.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gff());
			builder.Append(LastGbps.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gFs());
			builder.Append(BestGbps.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gfG());
			builder.Append(LastTriedKhz.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gfg());
			builder.Append((object?)RefusalWhy);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gfH());
			builder.Append(CleanSteps.ToString());
			return true;
		}
	}

	internal static IEnumerable<TuneIntent> Run(TuneCtx ctx, Setup s, TuneEngine.Mutation mut = TuneEngine.Mutation.None)
	{
		EngineTuning.VramT tv = (s.Tuning ?? EngineTuning.Builtin).Vram;
		if (s.StepKhz <= 0 || s.CeilingKhz < s.StartKhz)
		{
			ctx.Vram = new Outcome(0, 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bBB(), 0.0, 0.0, 0.0, 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			yield return new TuneIntent.ClosePhase(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aKa(), 0, Degenerate: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bBB());
			yield break;
		}
		if (VramSweepRules.StockTooHot(s.StockMemC, tv))
		{
			ctx.Vram = new Outcome(0, 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ctc(), 0.0, 0.0, 0.0, 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			yield return new TuneIntent.ClosePhase(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aKa(), 0, Degenerate: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ctc());
			yield break;
		}
		yield return new TuneIntent.Say(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gfh());
		yield return new TuneIntent.PlanSweep(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aKa(), s.StartKhz, s.CeilingKhz, s.StepKhz);
		double best = 0.0;
		double first = 0.0;
		double last = 0.0;
		int lastClean = 0;
		int lastTried = 0;
		int tested = 0;
		int clean = 0;
		string why = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.baY();
		string refusal = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		for (int off = s.StartKhz; off <= s.CeilingKhz; off += s.StepKhz)
		{
			lastTried = off;
			LeverSet want = new LeverSet(0, 0, off, 0, 0, 0);
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(8, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gfI());
			defaultInterpolatedStringHandler.AppendFormatted(off / 1000);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aeb());
			yield return new TuneIntent.SetLevers(want, defaultInterpolatedStringHandler.ToStringAndClear());
			if (!ctx.LeversSeated)
			{
				why = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CBi();
				refusal = ((ctx.Last is TuneObs.Levers levers) ? levers.Why : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
				break;
			}
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(18, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gfi());
			defaultInterpolatedStringHandler.AppendFormatted(off / 1000);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gfJ());
			yield return new TuneIntent.Say(defaultInterpolatedStringHandler.ToStringAndClear());
			yield return new TuneIntent.MemBench(tv.StepBenchSeconds);
			TuneObs.Mem mem = ctx.Mem;
			tested++;
			float? memC = (mut.HasFlag(TuneEngine.Mutation.VramPhaseDropsMemTemp) ? null : mem.MemC);
			string text;
			switch (VramSweepRules.Judge(mem.Ok, mem.Errors, mem.Gbps, best, memC, tv, s.StockMemC, mem.MemThrottled))
			{
			case VramSweepRules.Step.StopCrash:
				text = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CEz();
				break;
			case VramSweepRules.Step.StopDataErrors:
				text = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CTr();
				break;
			case VramSweepRules.Step.StopRegression:
				text = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CTJ();
				break;
			default:
				text = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CTb();
				break;
			case VramSweepRules.Step.Take:
				if (first <= 0.0)
				{
					first = mem.Gbps;
				}
				last = mem.Gbps;
				if (mem.Gbps > best)
				{
					best = mem.Gbps;
				}
				lastClean = off;
				clean++;
				yield return new TuneIntent.MemStep(off, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.azL(), mem.Gbps, best, mem.Errors, memC);
				continue;
			}
			why = text;
			yield return new TuneIntent.MemStep(off, why, mem.Gbps, best, mem.Errors, memC);
			if (why == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CTr())
			{
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(38, 1);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dMe());
				defaultInterpolatedStringHandler.AppendFormatted(off / 1000);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gfj());
				yield return new TuneIntent.Say(defaultInterpolatedStringHandler.ToStringAndClear());
			}
			else if (why == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CTJ())
			{
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(44, 1);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gfK());
				defaultInterpolatedStringHandler.AppendFormatted(off / 1000);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gfk());
				yield return new TuneIntent.Say(defaultInterpolatedStringHandler.ToStringAndClear());
			}
			else if (why == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CTb() && memC.HasValue)
			{
				float valueOrDefault = memC.GetValueOrDefault();
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(43, 1);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gfL());
				defaultInterpolatedStringHandler.AppendFormatted(valueOrDefault, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gfl());
				yield return new TuneIntent.Say(defaultInterpolatedStringHandler.ToStringAndClear());
			}
			break;
		}
		ctx.Vram = new Outcome(lastClean, tested, why, first, last, best, lastTried, refusal, clean);
		yield return new TuneIntent.ClosePhase(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aKa(), tested, lastClean == 0, why);
	}
}
