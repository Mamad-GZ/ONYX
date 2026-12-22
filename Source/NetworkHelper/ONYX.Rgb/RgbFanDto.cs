using System.Text.Json.Serialization;

namespace ONYX.Rgb;

public sealed class RgbFanDto
{
	[JsonPropertyName("brand")]
	public string? Brand { get; set; }

	[JsonPropertyName("fans")]
	public int Fans { get; set; }

	[JsonPropertyName("groups")]
	public int Groups { get; set; }
}
