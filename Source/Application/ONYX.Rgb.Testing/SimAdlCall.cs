using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.Rgb.Testing;

public sealed record SimAdlCall(int AdapterIndex, AdlI2cRecord Record, byte[] In, byte[] Bytes, int BufferLength, int Rc)
{
	public string Hex => RgbTest.ToHex(Bytes);

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qH());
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
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dw());
		builder.Append(AdapterIndex.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qh());
		builder.Append(Record.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qI());
		builder.Append(In);
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qi());
		builder.Append(Bytes);
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qJ());
		builder.Append(BufferLength.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qj());
		builder.Append(Rc.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qK());
		builder.Append((object?)Hex);
		return true;
	}
}
