using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace ONYX.Rgb;

public sealed class TlLcdControllerDto
{
	[JsonPropertyName("id")]
	public string Id { get; set; } = "";

	[JsonPropertyName("name")]
	public string Name { get; set; } = "";

	[JsonPropertyName("fans")]
	public List<TlLcdControllerFanReading> Fans { get; set; } = new List<TlLcdControllerFanReading>();

	[JsonPropertyName("sample_at_ms")]
	public long SampleAtMs { get; set; }

	[JsonPropertyName("state")]
	public string State { get; set; } = "unknown";

	[JsonPropertyName("error")]
	public string? Error { get; set; }
}
