using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.Rgb;

internal readonly record struct HidFeatureSendTiming(byte ReportId, int LogicalLength, int HidLength, long PortLockWaitUs, long GatePreparationUs, long TotalUs, long StartedUs, long EndedUs, TxResult Result, bool GateRefused, bool BackendAttempted, bool Exception, HidFeatureBackendTiming Backend, long FrameSequence = 0L, long PublishSequence = 0L, long OperationSequence = 0L, bool SystemStopwatchEpoch = false)
{
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eB());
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
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eb());
		builder.Append(ReportId.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eC());
		builder.Append(LogicalLength.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ec());
		builder.Append(HidLength.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eD());
		builder.Append(PortLockWaitUs.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ed());
		builder.Append(GatePreparationUs.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ey());
		builder.Append(TotalUs.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eE());
		builder.Append(StartedUs.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ee());
		builder.Append(EndedUs.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eF());
		builder.Append(Result.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ef());
		builder.Append(GateRefused.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eG());
		builder.Append(BackendAttempted.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eg());
		builder.Append(Exception.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eH());
		builder.Append(Backend.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eh());
		builder.Append(FrameSequence.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eI());
		builder.Append(PublishSequence.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ei());
		builder.Append(OperationSequence.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eJ());
		builder.Append(SystemStopwatchEpoch.ToString());
		return true;
	}
}
