using System.Net;
using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services;

internal sealed record PingControlRoute(string Peer, string InterfaceId, int InterfaceIndex, string LocalAddress, IPAddress[] ServerAddresses, long ValidUntilTick)
{
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EdV());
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
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Edv());
		builder.Append((object?)Peer);
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EdW());
		builder.Append((object?)InterfaceId);
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Edw());
		builder.Append(InterfaceIndex.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EdX());
		builder.Append((object?)LocalAddress);
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Edx());
		builder.Append(ServerAddresses);
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EdY());
		builder.Append(ValidUntilTick.ToString());
		return true;
	}
}
