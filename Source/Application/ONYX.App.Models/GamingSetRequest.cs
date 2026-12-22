using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json.Serialization;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Models;

public sealed record GamingSetRequest([property: JsonPropertyName("action")] string Action, [property: JsonPropertyName("device_uuid")] string DeviceUuid, [property: JsonPropertyName("device_token")] string DeviceToken, [property: JsonPropertyName("app_version")] string AppVersion, [property: JsonPropertyName("enabled")] int? Enabled = null, [property: JsonPropertyName("scope")] string? Scope = null, [property: JsonPropertyName("ms_auto_block")] int? MsAutoBlock = null, [property: JsonPropertyName("app_id")] long? AppId = null, [property: JsonPropertyName("decision")] string? Decision = null) : IHasAction
{
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GTq());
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
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.frU());
		builder.Append((object?)AppVersion);
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lJ());
		builder.Append(Enabled.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cn());
		builder.Append((object?)Scope);
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GTR());
		builder.Append(MsAutoBlock.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GTr());
		builder.Append(AppId.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GTS());
		builder.Append((object?)Decision);
		return true;
	}
}
