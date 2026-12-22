using System.Text.Json.Serialization;

namespace ONYX.Rgb;

public sealed class TlLcdPlaybackDto
{
	[JsonPropertyName("state")]
	public string State { get; set; } = "playing";

	[JsonPropertyName("position_ms")]
	public long PositionMs { get; set; }

	[JsonPropertyName("duration_ms")]
	public long DurationMs { get; set; }

	[JsonPropertyName("frame_index")]
	public int FrameIndex { get; set; }

	[JsonPropertyName("frame_count")]
	public int FrameCount { get; set; }

	[JsonPropertyName("speed")]
	public double Speed { get; set; } = 1.0;

	[JsonPropertyName("loop")]
	public bool Loop { get; set; } = true;
}
