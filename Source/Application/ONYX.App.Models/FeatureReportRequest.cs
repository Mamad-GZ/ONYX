using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json.Serialization;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Models;

public sealed record FeatureReportRequest([property: JsonPropertyName("action")] string Action, [property: JsonPropertyName("device_uuid")] string DeviceUuid, [property: JsonPropertyName("device_token")] string DeviceToken, [property: JsonPropertyName("app_version")] string AppVersion, [property: JsonPropertyName("feature")] string Feature, [property: JsonPropertyName("outcome")] string Outcome, [property: JsonPropertyName("summary")] string Summary, [property: JsonPropertyName("log_gzip_base64")] string LogGzipBase64, [property: JsonPropertyName("run_id")] string RunId = "", [property: JsonPropertyName("lost_before")] int LostBefore = 0, [property: JsonPropertyName("diag_json")] string DiagJson = "", [property: JsonPropertyName("view_json")] string ViewJson = "") : IHasAction
{
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GsB());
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
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gsb());
		builder.Append((object?)Feature);
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GaG());
		builder.Append((object?)Outcome);
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GsC());
		builder.Append((object?)Summary);
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GsA());
		builder.Append((object?)LogGzipBase64);
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gsc());
		builder.Append((object?)RunId);
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gsa());
		builder.Append(LostBefore.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GsD());
		builder.Append((object?)DiagJson);
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gsd());
		builder.Append((object?)ViewJson);
		return true;
	}
}
