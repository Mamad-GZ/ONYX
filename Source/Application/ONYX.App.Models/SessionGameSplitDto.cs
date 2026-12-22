using System.Text.Json.Serialization;

namespace ONYX.App.Models;

public sealed class SessionGameSplitDto
{
	[JsonPropertyName("device_id")]
	public long DeviceId { get; set; }

	[JsonPropertyName("seconds")]
	public long Seconds { get; set; }
}
