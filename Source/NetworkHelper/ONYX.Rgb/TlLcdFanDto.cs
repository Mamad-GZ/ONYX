using System.Text.Json.Serialization;

namespace ONYX.Rgb;

public sealed class TlLcdFanDto
{
	[JsonPropertyName("id")]
	public string Id { get; set; } = "";

	[JsonPropertyName("transport")]
	public string Transport { get; set; } = "hid";

	[JsonPropertyName("serial")]
	public string? Serial { get; set; }

	[JsonPropertyName("port")]
	public int? Port { get; set; }

	[JsonPropertyName("position")]
	public int? Position { get; set; }

	[JsonPropertyName("state")]
	public string State { get; set; } = "unknown";

	[JsonPropertyName("error")]
	public string? Error { get; set; }

	[JsonPropertyName("brightness")]
	public int Brightness { get; set; } = 100;

	[JsonPropertyName("rotation")]
	public int Rotation { get; set; }

	[JsonPropertyName("content")]
	public string Content { get; set; } = "none";

	[JsonPropertyName("stage_token")]
	public string? StageToken { get; set; }

	[JsonPropertyName("staged")]
	public int Staged { get; set; }

	[JsonPropertyName("job")]
	public TlLcdJobDto? Job { get; set; }

	[JsonPropertyName("group_id")]
	public string? GroupId { get; set; }

	[JsonPropertyName("playback")]
	public TlLcdPlaybackDto? Playback { get; set; }

	[JsonPropertyName("prepared_token")]
	public string? PreparedToken { get; set; }

	[JsonPropertyName("prepared_frames")]
	public int PreparedFrames { get; set; }

	[JsonPropertyName("prepared_duration_ms")]
	public long PreparedDurationMs { get; set; }

	[JsonPropertyName("prepare_job")]
	public TlLcdJobDto? PrepareJob { get; set; }

	[JsonPropertyName("telemetry")]
	public TlLcdTelemetry? Telemetry { get; set; }

	[JsonPropertyName("controller_id")]
	public string? ControllerId { get; set; }

	[JsonPropertyName("rpm")]
	public int? Rpm { get; set; }
}
