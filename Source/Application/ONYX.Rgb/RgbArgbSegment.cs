using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.Rgb;

public sealed record RgbArgbSegment(int Offset, int Count, int Order, bool Reverse)
{
	public RgbArgbSegmentDto ToDto()
	{
		return new RgbArgbSegmentDto
		{
			Offset = Offset,
			Count = Count,
			Order = Order,
			Reverse = Reverse
		};
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kN());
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
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kn());
		builder.Append(Offset.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kO());
		builder.Append(Count.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dK());
		builder.Append(Order.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.iA());
		builder.Append(Reverse.ToString());
		return true;
	}
}
