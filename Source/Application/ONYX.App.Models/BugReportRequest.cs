using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json.Serialization;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Models;

public sealed record BugReportRequest([property: JsonPropertyName("action")] string Action, [property: JsonPropertyName("device_uuid")] string DeviceUuid, [property: JsonPropertyName("device_token")] string DeviceToken, [property: JsonPropertyName("app_version")] string AppVersion, [property: JsonPropertyName("text")] string Text, [property: JsonPropertyName("image_base64")] string ImageBase64, [property: JsonPropertyName("image_name")] string ImageName, [property: JsonPropertyName("category")] string Category, [property: JsonPropertyName("log_gzip_base64")] string LogGzipBase64 = "") : IHasAction
{
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GsJ());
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
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eoW());
		builder.Append((object?)Text);
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gsj());
		builder.Append((object?)ImageBase64);
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GsK());
		builder.Append((object?)ImageName);
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eti());
		builder.Append((object?)Category);
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GsA());
		builder.Append((object?)LogGzipBase64);
		return true;
	}
}
