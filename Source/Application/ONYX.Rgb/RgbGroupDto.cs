using System.Text.Json.Serialization;

namespace ONYX.Rgb;

public sealed class RgbGroupDto
{
	[JsonPropertyName("id")]
	public string? Id { get; set; }

	[JsonPropertyName("name")]
	public string? Name { get; set; }

	[JsonPropertyName("count")]
	public int Count { get; set; }

	[JsonPropertyName("kind")]
	public string? Kind { get; set; }

	[JsonPropertyName("anim")]
	public string? Anim { get; set; }

	[JsonPropertyName("fps")]
	public int Fps { get; set; }

	[JsonPropertyName("leds")]
	public string? Leds { get; set; }

	[JsonPropertyName("state")]
	public string? State { get; set; }
}
