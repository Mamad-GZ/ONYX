using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Engine;

internal readonly record struct MemObserved(double Gbps, long Errors, bool Ok, float? MemC = null, bool TimedOut = false, bool MemThrottled = false, MeasurementFailure Failure = default(MeasurementFailure), int? WorkerExitCode = null, MemBenchEvidence? Evidence = null)
{
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.esM());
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
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.esm());
		builder.Append(Gbps.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.esN());
		builder.Append(Errors.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dgc());
		builder.Append(Ok.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.erL());
		builder.Append(MemC.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.esn());
		builder.Append(TimedOut.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.esO());
		builder.Append(MemThrottled.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eRj());
		builder.Append(Failure.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eso());
		builder.Append(WorkerExitCode.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.erM());
		builder.Append(Evidence);
		return true;
	}
}
