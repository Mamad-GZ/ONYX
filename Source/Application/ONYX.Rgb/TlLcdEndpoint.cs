using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.Rgb;

public sealed record TlLcdEndpoint(string Id, string? Serial = null, int? Port = null, int? Index = null, string State = "ok", string? Why = null, string Transport = "hid")
{
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Pt());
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
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fQ());
		builder.Append((object?)Id);
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FL());
		builder.Append((object?)Serial);
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.PU());
		builder.Append(Port.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eg());
		builder.Append(Index.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Mn());
		builder.Append((object?)State);
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MO());
		builder.Append((object?)Why);
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Pu());
		builder.Append((object?)Transport);
		return true;
	}
}
