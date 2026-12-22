using System.Text.Json.Serialization;

namespace ONYX.Rgb;

public sealed class RgbLcdSysItemDto
{
	[JsonPropertyName("label")]
	public string? Label { get; set; }

	[JsonPropertyName("value")]
	public string? Value { get; set; }
}
