using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Engine;

internal static class VramGainPhase
{
	internal readonly record struct Setup(int OffsetKhz, int Pairs = 0, EngineTuning? Tuning = null, float? StockMemC = null)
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
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gfa());
			builder.Append(Pairs.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GZQ());
			builder.Append(Tuning.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gfB());
			builder.Append(StockMemC.ToString());
			return true;
		}
	}

	internal readonly record struct Outcome(double GainPct, int Pairs, string Why)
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
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gfb());
			builder.Append(GainPct.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gfa());
			builder.Append(Pairs.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MO());
			builder.Append((object?)Why);
			return true;
		}
	}

	internal static IEnumerable<TuneIntent> Run(TuneCtx ctx, Setup s, TuneEngine.Mutation mut = TuneEngine.Mutation.None)
	{
		yield return new TuneIntent.Say(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dmU());
		EngineTuning.VramT tv = (s.Tuning ?? EngineTuning.Builtin).Vram;
		double baseSum = 0.0;
		double offSum = 0.0;
		int pairs = 0;
		string why = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bay();
		int wanted = (mut.HasFlag(TuneEngine.Mutation.VramGainSinglePair) ? 1 : ((s.Pairs > 0) ? s.Pairs : tv.GainPairs));
		for (int i = 0; i < wanted; i++)
		{
			yield return new TuneIntent.SetLevers(LeverSet.Stock, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gfC());
			if (!ctx.LeversSeated)
			{
				why = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CUA();
				break;
			}
			yield return new TuneIntent.MemBench(tv.StepBenchSeconds);
			TuneObs.Mem a = ctx.Mem;
			if (a.MemThrottled || VramSweepRules.MemOverCeiling(a.MemC, s.StockMemC, tv))
			{
				why = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CTb();
				break;
			}
			LeverSet want = new LeverSet(0, 0, s.OffsetKhz, 0, 0, 0);
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(16, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gfc());
			defaultInterpolatedStringHandler.AppendFormatted(s.OffsetKhz / 1000);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aeb());
			yield return new TuneIntent.SetLevers(want, defaultInterpolatedStringHandler.ToStringAndClear());
			if (!ctx.LeversSeated)
			{
				why = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CUa();
				break;
			}
			yield return new TuneIntent.MemBench(tv.StepBenchSeconds);
			TuneObs.Mem mem = ctx.Mem;
			if (mem.MemThrottled || VramSweepRules.MemOverCeiling(mem.MemC, s.StockMemC, tv))
			{
				why = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CTb();
				break;
			}
			if (!a.Ok || !mem.Ok || a.Gbps <= 0.0)
			{
				why = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CUB();
				break;
			}
			baseSum += a.Gbps;
			offSum += mem.Gbps;
			pairs++;
		}
		double gainPct = ((pairs > 0 && baseSum > 0.0) ? ((offSum / baseSum - 1.0) * 100.0) : 0.0);
		ctx.VramGain = new Outcome(gainPct, pairs, why);
		yield return new TuneIntent.ClosePhase(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gfD(), pairs, pairs == 0, why);
	}
}
