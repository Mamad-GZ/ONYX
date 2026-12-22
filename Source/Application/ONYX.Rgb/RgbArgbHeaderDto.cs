using System.Text.Json.Serialization;

namespace ONYX.Rgb;

public sealed class RgbArgbHeaderDto
{
	[JsonPropertyName("h")]
	public int H { get; set; }

	[JsonPropertyName("leds")]
	public int Leds { get; set; }

	[JsonPropertyName("max")]
	public int Max { get; set; }

	[JsonPropertyName("segments_supported")]
	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
	public bool SegmentsSupported { get; set; }
}
