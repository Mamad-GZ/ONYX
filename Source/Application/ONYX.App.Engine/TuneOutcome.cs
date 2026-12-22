using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Engine;

internal sealed record TuneOutcome(bool Finished, AbortReason Reason, ShippedOffsetKhz Shipped, string CurveNv, int MvFloor, int LadderRungs, bool LockUnverified, string Note, IReadOnlyList<string> Trace, IReadOnlyList<string> Observations, string Human = "", MeasurementFailure Failure = default(MeasurementFailure))
{
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.esz());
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
		RuntimeHelpers.EnsureSufficientExecutionStack();
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eTA());
		builder.Append(Finished.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EAx());
		builder.Append(Reason.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eTa());
		builder.Append(Shipped.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eTB());
		builder.Append((object?)CurveNv);
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eTb());
		builder.Append(MvFloor.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eTC());
		builder.Append(LadderRungs.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eTc());
		builder.Append(LockUnverified.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eTD());
		builder.Append((object?)Note);
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eTd());
		builder.Append(Trace);
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eTE());
		builder.Append(Observations);
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eTe());
		builder.Append((object?)Human);
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eRj());
		builder.Append(Failure.ToString());
		return true;
	}
}
