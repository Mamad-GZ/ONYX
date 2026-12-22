using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json.Serialization;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Models;

public sealed record AccountHeartbeatRequest([property: JsonPropertyName("action")] string Action, [property: JsonPropertyName("device_uuid")] string DeviceUuid, [property: JsonPropertyName("device_token")] string DeviceToken, [property: JsonPropertyName("app_version")] string AppVersion, [property: JsonPropertyName("recipe_source")] string? RecipeSource, [property: JsonPropertyName("engine_generation")] string? EngineGeneration, [property: JsonPropertyName("shadow_verdict")] string? ShadowVerdict, [property: JsonPropertyName("banner_stats")] List<BannerStatDto> BannerStats, [property: JsonPropertyName("slot_views")] List<SlotViewDto> SlotViews, [property: JsonPropertyName("banner_stats_lost")] int BannerStatsLost, [property: JsonPropertyName("fingerprint")] DeviceFingerprintPayload? Fingerprint = null, [property: JsonPropertyName("gpu_pci")] string? GpuPci = null, [property: JsonPropertyName("gpu_model")] string? GpuModel = null, [property: JsonPropertyName("client_telemetry"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] ClientTelemetryPayload? ClientTelemetry = null) : IHasAction
{
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GSN());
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
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GSn());
		builder.Append((object?)RecipeSource);
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GSO());
		builder.Append((object?)EngineGeneration);
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GSo());
		builder.Append((object?)ShadowVerdict);
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GSP());
		builder.Append(BannerStats);
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GSp());
		builder.Append(SlotViews);
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GSQ());
		builder.Append(BannerStatsLost.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GSq());
		builder.Append(Fingerprint);
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GSR());
		builder.Append((object?)GpuPci);
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cq());
		builder.Append((object?)GpuModel);
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GSr());
		builder.Append(ClientTelemetry);
		return true;
	}
}
