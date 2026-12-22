using System;
using System.Text.Json.Serialization;
using ONYX.App.Models;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services;

public sealed class PingApiRequest : IHasAction
{
	[JsonPropertyName("action")]
	public string Action { get; set; } = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();


	[JsonPropertyName("edition")]
	public string Edition { get; set; } = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cc();


	[JsonPropertyName("app_version")]
	public string AppVersion { get; set; } = AppInfo.Version;


	[JsonPropertyName("device_uuid")]
	public string DeviceUuid { get; set; } = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();


	[JsonPropertyName("device_token")]
	public string DeviceToken { get; set; } = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();


	[JsonPropertyName("package_id")]
	public long? PackageId { get; set; }

	[JsonPropertyName("node_id")]
	public long? NodeId { get; set; }

	[JsonPropertyName("request_id")]
	public string? RequestId { get; set; }

	[JsonPropertyName("session_id")]
	public string? SessionId { get; set; }

	[JsonIgnore]
	internal DateTimeOffset? ControlExpiresAtUtc { get; set; }
}
