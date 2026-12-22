using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json.Serialization;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services;

internal sealed record OnyxPendingPurchase([property: JsonPropertyName("RequestId")] string RequestId, [property: JsonPropertyName("QuoteId")] string QuoteId, [property: JsonPropertyName("Reference")] string Reference, [property: JsonPropertyName("CreatedAt")] long CreatedAt)
{
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ENg());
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
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ENH());
		builder.Append((object?)RequestId);
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ENh());
		builder.Append((object?)QuoteId);
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ENI());
		builder.Append((object?)Reference);
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ENi());
		builder.Append(CreatedAt.ToString());
		return true;
	}
}
