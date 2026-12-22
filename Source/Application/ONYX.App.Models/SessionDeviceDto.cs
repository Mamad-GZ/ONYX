using System.Text.Json.Serialization;

namespace ONYX.App.Models;

public sealed class SessionDeviceDto
{
	[JsonPropertyName("device_id")]
	public long DeviceId { get; set; }

	[JsonPropertyName("name")]
	public string Name { get; set; } = string.Empty;


	[JsonPropertyName("is_self")]
	public bool IsSelf { get; set; }

	[JsonPropertyName("app_version")]
	public string AppVersion { get; set; } = string.Empty;


	[JsonPropertyName("reports")]
	public bool Reports { get; set; }
}
