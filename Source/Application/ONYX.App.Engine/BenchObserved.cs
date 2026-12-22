using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Engine;

internal readonly record struct BenchObserved(double Score, string Hash, float? EdgeC, float? HotC, float? Watt, float? Mhz, float? Mv, float? PeakMv, float? FanPct, int Samples, bool TimedOut, bool Sampled, float? MaxEdgeC = null, float? MaxHotC = null, float? MvStep = null, float? EdgeStep = null, float? WStep = null, float? MvIqr = null, float? WIqr = null, bool PinBroken = false, float? MemC = null, int Hz = 0, float? InLoadMhz = null, MeasurementFailure Failure = default(MeasurementFailure), int? WorkerExitCode = null, LightCoverageEvidence? LightCoverage = null, float? InLoadClockUpperMhz = null, float? InLoadClockStepMhz = null)
{
	internal bool Died
	{
		get
		{
			if (!Failure.Present)
			{
				if (!TimedOut)
				{
					return Score <= 0.0;
				}
				return true;
			}
			return false;
		}
	}

	internal float? PeakEdgeC => MaxEdgeC ?? EdgeC;

	internal float? PeakHotC => MaxHotC ?? HotC;

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.esP());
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
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.esQ());
		builder.Append((object?)Hash);
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eRo());
		builder.Append(EdgeC.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eRP());
		builder.Append(HotC.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eRO());
		builder.Append(Watt.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eRm());
		builder.Append(Mhz.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eRN());
		builder.Append(Mv.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.esq());
		builder.Append(PeakMv.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.esR());
		builder.Append(FanPct.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eRR());
		builder.Append(Samples.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.esn());
		builder.Append(TimedOut.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.esr());
		builder.Append(Sampled.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.esS());
		builder.Append(MaxEdgeC.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ess());
		builder.Append(MaxHotC.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.esT());
		builder.Append(MvStep.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.est());
		builder.Append(EdgeStep.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.esU());
		builder.Append(WStep.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.esu());
		builder.Append(MvIqr.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.esV());
		builder.Append(WIqr.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.esv());
		builder.Append(PinBroken.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.erL());
		builder.Append(MemC.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.esW());
		builder.Append(Hz.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.esw());
		builder.Append(InLoadMhz.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eRj());
		builder.Append(Failure.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eso());
		builder.Append(WorkerExitCode.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.esX());
		builder.Append(LightCoverage);
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.esx());
		builder.Append(InLoadClockUpperMhz.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.esY());
		builder.Append(InLoadClockStepMhz.ToString());
		return true;
	}
}
