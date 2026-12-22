using System.Text.Json.Serialization;

namespace ONYX.Rgb;

public sealed class RgbStrimerDeviceDto
{
	[JsonPropertyName("id")]
	public string Id { get; set; } = "";

	[JsonPropertyName("name")]
	public string Name { get; set; } = "";

	[JsonPropertyName("kind")]
	public string Kind { get; set; } = "";

	[JsonPropertyName("state")]
	public string State { get; set; } = "";

	[JsonPropertyName("lanes")]
	public int Lanes { get; set; }

	[JsonPropertyName("ledsPerLane")]
	public int LedsPerLane { get; set; }
}
