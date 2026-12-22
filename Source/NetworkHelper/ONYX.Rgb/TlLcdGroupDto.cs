using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace ONYX.Rgb;

public sealed class TlLcdGroupDto
{
	[JsonPropertyName("id")]
	public string Id { get; set; } = "";

	[JsonPropertyName("state")]
	public string State { get; set; } = "preparing";

	[JsonPropertyName("layout")]
	public string Layout { get; set; } = "duplicate";

	[JsonPropertyName("members")]
	public List<string> Members { get; set; } = new List<string>();

	[JsonPropertyName("position_ms")]
	public long PositionMs { get; set; }

	[JsonPropertyName("duration_ms")]
	public long DurationMs { get; set; }

	[JsonPropertyName("speed")]
	public double Speed { get; set; } = 1.0;

	[JsonPropertyName("loop")]
	public bool Loop { get; set; } = true;

	[JsonPropertyName("job")]
	public TlLcdJobDto? Job { get; set; }

	[JsonPropertyName("error")]
	public string? Error { get; set; }
}
