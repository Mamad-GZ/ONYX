using System.Text.Json.Serialization;

namespace ONYX.Rgb;

public sealed class RgbTransportsDto
{
	[JsonPropertyName("hid")]
	public string? Hid { get; set; }

	[JsonPropertyName("smbus")]
	public string? Smbus { get; set; }

	[JsonPropertyName("nvapi")]
	public string? Nvapi { get; set; }
}
