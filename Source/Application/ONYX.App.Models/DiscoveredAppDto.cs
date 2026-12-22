using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json.Serialization;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Models;

public sealed record DiscoveredAppDto([property: JsonPropertyName("app_key")] string AppKey, [property: JsonPropertyName("display_name")] string DisplayName, [property: JsonPropertyName("exe_name")] string ExeName, [property: JsonPropertyName("publisher")] string Publisher, [property: JsonPropertyName("path_hash")] string PathHash, [property: JsonPropertyName("is_microsoft")] int IsMicrosoft, [property: JsonPropertyName("connections")] int Connections)
{
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eBk());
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
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eBL());
		builder.Append((object?)AppKey);
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eBl());
		builder.Append((object?)DisplayName);
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eBM());
		builder.Append((object?)ExeName);
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eBm());
		builder.Append((object?)Publisher);
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eBN());
		builder.Append((object?)PathHash);
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eBn());
		builder.Append(IsMicrosoft.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eBO());
		builder.Append(Connections.ToString());
		return true;
	}
}
