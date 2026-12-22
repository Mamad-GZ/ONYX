using System.Text.Json.Serialization;

namespace ONYX.Rgb;

public sealed class RgbArgbSegmentDto
{
	[JsonPropertyName("offset")]
	public int Offset { get; set; }

	[JsonPropertyName("count")]
	public int Count { get; set; }

	[JsonPropertyName("order")]
	public int Order { get; set; }

	[JsonPropertyName("reverse")]
	public bool Reverse { get; set; }
}
