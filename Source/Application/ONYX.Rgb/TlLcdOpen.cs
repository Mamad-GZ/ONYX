using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.Rgb;

public sealed record TlLcdOpen(ITlLcdLink? Link, string State, string? Why = null, ITlLcdDevice? Device = null)
{
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.PV());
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
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MN());
		builder.Append(Link);
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Mn());
		builder.Append((object?)State);
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MO());
		builder.Append((object?)Why);
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Pv());
		builder.Append(Device);
		return true;
	}
}
