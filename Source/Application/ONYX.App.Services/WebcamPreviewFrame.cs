using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services;

public sealed record WebcamPreviewFrame(byte[] Jpeg, long Sequence, long ReceivedTick)
{
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EUl());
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
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EUM());
		builder.Append(Jpeg);
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EUm());
		builder.Append(Sequence.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EUN());
		builder.Append(ReceivedTick.ToString());
		return true;
	}
}
