using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Engine;

internal static class PowerCapPhase
{
	internal readonly record struct Setup(int ShippedOffsetKhz, int DefPcm, int MinPcm, double StockHotScore, double ScoreGainFactor, double FloorScore, int RecipeCapFloorPct, int PrevCapPcm, string Golden, EngineTuning? Tuning = null)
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
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gEf());
			builder.Append(ShippedOffsetKhz.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gef());
			builder.Append(DefPcm.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GAg());
			builder.Append(MinPcm.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gaQ());
			builder.Append(StockHotScore.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GaS());
			builder.Append(ScoreGainFactor.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.geG());
			builder.Append(FloorScore.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.geg());
			builder.Append(RecipeCapFloorPct.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.geH());
			builder.Append(PrevCapPcm.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GZp());
			builder.Append((object?)Golden);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GZQ());
			builder.Append(Tuning.ToString());
			return true;
		}
	}

	internal readonly record struct Outcome(bool Accepted, int CapPcm, int OffsetKhz, double FinalScore, int RungsProbed, string Why, string StopReason = "", BenchObserved? Confirm = null)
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
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gCh());
			builder.Append(CapPcm.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gau());
			builder.Append(OffsetKhz.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.geh());
			builder.Append(FinalScore.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.geI());
			builder.Append(RungsProbed.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MO());
			builder.Append((object?)Why);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gei());
			builder.Append((object?)StopReason);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.geJ());
			builder.Append(Confirm.ToString());
			return true;
		}
	}

	internal const string UnreadableWhy = "power-unreadable";

	internal const string FixedWhy = "cap-fixed";

	internal static IEnumerable<TuneIntent> Run(TuneCtx ctx, Setup s)
	{
		EngineTuning.CapT tuneCap = (s.Tuning ?? EngineTuning.Builtin).Cap;
		if (s.DefPcm <= 0 || PowerCapRules.CapFixed(s.DefPcm, s.MinPcm))
		{
			string gate = ((s.DefPcm <= 0) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cwP() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cwh());
			yield return new TuneIntent.ClosePhase(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gej(), 0, Degenerate: true, gate);
			ctx.PowerCap = new Outcome(Accepted: false, 0, s.ShippedOffsetKhz, 0.0, 0, gate, gate);
			yield break;
		}
		yield return new TuneIntent.Say(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.geK());
		yield return new TuneIntent.RememberPrevCap(s.PrevCapPcm);
		double isoFloor = PowerCapRules.IsoFloor(s.ScoreGainFactor);
		int bestPcm = 0;
		int probed = 0;
		string why = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ayu();
		int[] ladder = PowerCapRules.Ladder;
		int[] array = ladder;
		foreach (int pct in array)
		{
			if (pct < s.RecipeCapFloorPct)
			{
				why = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cwi();
				break;
			}
			int pcm = PowerCapRules.RungPcm(s.DefPcm, s.MinPcm, pct);
			LeverSet want = new LeverSet(s.ShippedOffsetKhz, 0, 0, pcm, 0, 0);
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(5, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gek());
			defaultInterpolatedStringHandler.AppendFormatted(pct);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BUR());
			yield return new TuneIntent.SetLevers(want, defaultInterpolatedStringHandler.ToStringAndClear());
			if (!ctx.LeversSeated)
			{
				why = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cwK();
				break;
			}
			int probeBenchSeconds = tuneCap.ProbeBenchSeconds;
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(11, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.geL());
			defaultInterpolatedStringHandler.AppendFormatted(pct);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BUR());
			yield return new TuneIntent.Bench(probeBenchSeconds, Sampled: false, defaultInterpolatedStringHandler.ToStringAndClear());
			BenchObserved bench = ctx.Bench;
			probed++;
			PowerCapRules.Rung rung = PowerCapRules.Judge(bench.Score, bench.Hash, s.Golden, s.StockHotScore, isoFloor, pcm, s.MinPcm);
			switch (rung)
			{
			case PowerCapRules.Rung.StopBenchDied:
				why = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cwQ();
				break;
			case PowerCapRules.Rung.StopArtifact:
				why = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aES();
				break;
			case PowerCapRules.Rung.StopBelowIso:
				why = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cwF();
				break;
			default:
				bestPcm = pcm;
				if (rung != PowerCapRules.Rung.TakeAndStop)
				{
					continue;
				}
				why = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cwg();
				break;
			}
			break;
		}
		if (bestPcm == 0)
		{
			yield return new TuneIntent.RememberPrevCap(0);
			yield return new TuneIntent.ClosePhase(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gej(), probed, Degenerate: true, why);
			ctx.PowerCap = new Outcome(Accepted: false, 0, s.ShippedOffsetKhz, 0.0, probed, why, why);
			yield break;
		}
		yield return new TuneIntent.SetLevers(new LeverSet(s.ShippedOffsetKhz, 0, 0, bestPcm, 0, 0), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gel());
		if (!ctx.LeversSeated)
		{
			yield return new TuneIntent.RememberPrevCap(0);
			yield return new TuneIntent.ClosePhase(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gej(), probed, Degenerate: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.geM());
			ctx.PowerCap = new Outcome(Accepted: false, 0, s.ShippedOffsetKhz, 0.0, probed, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.geM(), why);
			yield break;
		}
		yield return new TuneIntent.Bench(tuneCap.ProbeBenchSeconds * 2, Sampled: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gel());
		BenchObserved f = ctx.Bench;
		if (!PowerCapRules.Accept(f.Score, s.FloorScore, f.Hash, s.Golden))
		{
			yield return new TuneIntent.RememberPrevCap(0);
			yield return new TuneIntent.ClosePhase(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gej(), probed, Degenerate: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cwR());
			ctx.PowerCap = new Outcome(Accepted: false, 0, s.ShippedOffsetKhz, f.Score, probed, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cwR(), why);
		}
		else
		{
			ctx.PowerCap = new Outcome(Accepted: true, bestPcm, s.ShippedOffsetKhz, f.Score, probed, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BkV(), why, f);
			yield return new TuneIntent.RememberPrevCap(0);
			yield return new TuneIntent.ClosePhase(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gej(), probed, Degenerate: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BkV());
		}
	}
}
