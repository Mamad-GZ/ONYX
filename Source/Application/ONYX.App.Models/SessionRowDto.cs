using System.Text.Json.Serialization;

namespace ONYX.App.Models;

public sealed class SessionRowDto
{
	[JsonPropertyName("device_id")]
	public long DeviceId { get; set; }

	[JsonPropertyName("game_name")]
	public string GameName { get; set; } = string.Empty;


	[JsonPropertyName("started_at")]
	public string StartedAt { get; set; } = string.Empty;


	[JsonPropertyName("duration_seconds")]
	public int DurationSeconds { get; set; }

	[JsonPropertyName("avg_fps")]
	public double AvgFps { get; set; }

	[JsonPropertyName("low1_fps")]
	public double Low1Fps { get; set; }

	[JsonPropertyName("low01_fps")]
	public double Low01Fps { get; set; }

	[JsonPropertyName("avg_frame_ms")]
	public double AvgFrameMs { get; set; }

	[JsonPropertyName("p99_frame_ms")]
	public double P99FrameMs { get; set; }

	[JsonPropertyName("stutter_count")]
	public int StutterCount { get; set; }

	[JsonPropertyName("gaming_mode")]
	public int? GamingMode { get; set; }
}
