using System.Runtime.CompilerServices;
using System.Text;
using ONYX.App.Models;
using ONYX.App.Services;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Engine;

internal static class VramResultAssembler
{
	internal readonly record struct Assembled(TuneResult? Result, int FinalOffKhz, int LastCleanKhz, bool BoundaryUnknown, VramSweepRules.BandwidthResponse Bandwidth, bool Slower, string Band, bool CapBound = false)
	{
		internal bool Responded => Bandwidth != VramSweepRules.BandwidthResponse.DidNotRespond;

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gan());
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
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gaO());
			builder.Append(Result);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gfM());
			builder.Append(FinalOffKhz.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gfm());
			builder.Append(LastCleanKhz.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gfN());
			builder.Append(BoundaryUnknown.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gfn());
			builder.Append(Bandwidth.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gfO());
			builder.Append(Slower.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gfo());
			builder.Append((object?)Band);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gfP());
			builder.Append(CapBound.ToString());
			return true;
		}
	}

	internal static Assembled Assemble(VramPhase.Outcome o, VramGainPhase.Outcome? gain, string? profile, int? crashCapKhz, int sweepMaxKhz, int stepKhz, TuneEngine.Mutation mut = TuneEngine.Mutation.None, EngineTuning? tuning = null)
	{
		EngineTuning.VramT vram = (tuning ?? EngineTuning.Builtin).Vram;
		VramSweepRules.BandwidthResponse bandwidth = VramSweepRules.BandwidthVerdict(o.FirstGbps, o.LastGbps, o.CleanSteps, vram);
		int num = GpuTuneService.MemFinalOffsetKhz(o.LastCleanKhz, profile, crashCapKhz);
		bool flag = num < GpuTuneService.MemFinalOffsetKhz(o.LastCleanKhz, profile, null);
		if (GpuTuneService.MemRunIsNotAResult(o.StepsTested) && o.StopReason == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ctc())
		{
			return new Assembled(new TuneResult
			{
				MemOffsetKhz = 0,
				MemLastCleanKhz = 0,
				MemValidatedMin = 0,
				MemGainBand = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(),
				MemBoundaryUnknown = false,
				MemProfile = (profile ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX())
			}, 0, 0, BoundaryUnknown: false, bandwidth, Slower: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		}
		if (GpuTuneService.MemRunIsNotAResult(o.StepsTested))
		{
			return new Assembled(null, 0, o.LastCleanKhz, BoundaryUnknown: false, bandwidth, Slower: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		}
		if (VramSweepRules.MemRunMeasuredNothing(o.StopReason, o.CleanSteps))
		{
			return new Assembled(null, 0, o.LastCleanKhz, BoundaryUnknown: false, bandwidth, Slower: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		}
		bool flag2 = VramSweepRules.BoundaryUnknown(o.LastCleanKhz, o.LastTriedKhz, stepKhz, sweepMaxKhz);
		double gainPct = gain?.GainPct ?? 0.0;
		int pairs = gain?.Pairs ?? 0;
		bool flag3 = VramSweepRules.MeasuredSlower(gainPct, pairs, vram);
		if (flag3 && num > 0 && !mut.HasFlag(TuneEngine.Mutation.VramAssemblerAppliesSlowerOffset))
		{
			num = 0;
		}
		string text = VramSweepRules.GainBand(gainPct, flag3, pairs);
		return new Assembled(new TuneResult
		{
			MemOffsetKhz = num,
			MemLastCleanKhz = o.LastCleanKhz,
			MemValidatedMin = 0,
			MemGainBand = text,
			MemBoundaryUnknown = flag2,
			MemProfile = (profile ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX())
		}, num, o.LastCleanKhz, flag2, bandwidth, flag3, text, flag && !flag3);
	}
}
