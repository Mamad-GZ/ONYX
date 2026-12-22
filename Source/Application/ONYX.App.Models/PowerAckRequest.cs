using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json.Serialization;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Models;

public sealed record PowerAckRequest([property: JsonPropertyName("action")] string Action, [property: JsonPropertyName("device_uuid")] string DeviceUuid, [property: JsonPropertyName("device_token")] string DeviceToken, [property: JsonPropertyName("command_id")] long CommandId, [property: JsonPropertyName("status")] string Status, [property: JsonPropertyName("error_code")] string ErrorCode, [property: JsonPropertyName("error_message")] string ErrorMessage, [property: JsonPropertyName("completed_at_utc")] string CompletedAtUtc) : IHasAction
{
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GTD());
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
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fWx());
		builder.Append((object?)Action);
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EdO());
		builder.Append((object?)DeviceUuid);
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GSi());
		builder.Append((object?)DeviceToken);
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GTd());
		builder.Append(CommandId.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ExN());
		builder.Append((object?)Status);
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EFL());
		builder.Append((object?)ErrorCode);
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EFl());
		builder.Append((object?)ErrorMessage);
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GTE());
		builder.Append((object?)CompletedAtUtc);
		return true;
	}
}
