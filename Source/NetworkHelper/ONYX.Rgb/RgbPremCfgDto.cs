using System.Text.Json.Serialization;

namespace ONYX.Rgb;

public sealed class RgbPremCfgDto
{
	[JsonPropertyName("speed")]
	public int Speed { get; set; }

	[JsonPropertyName("dir")]
	public string? Dir { get; set; }

	[JsonPropertyName("style")]
	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
	public string? Style { get; set; }
}
