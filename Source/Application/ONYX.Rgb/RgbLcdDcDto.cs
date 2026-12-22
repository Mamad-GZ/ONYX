using System.Text.Json.Serialization;

namespace ONYX.Rgb;

public sealed class RgbLcdDcDto
{
	[JsonPropertyName("mode")]
	public string? Mode { get; set; }

	[JsonPropertyName("temp")]
	public float Temp { get; set; }

	[JsonPropertyName("usage")]
	public int Usage { get; set; }

	[JsonPropertyName("power")]
	public int Power { get; set; }

	[JsonPropertyName("freq")]
	public int Freq { get; set; }
}
