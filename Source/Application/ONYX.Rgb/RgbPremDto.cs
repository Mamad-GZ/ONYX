using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace ONYX.Rgb;

public sealed class RgbPremDto
{
	[JsonPropertyName("active")]
	public string? Active { get; set; }

	[JsonPropertyName("bright")]
	public int Bright { get; set; }

	[JsonPropertyName("cfg")]
	public Dictionary<string, RgbPremCfgDto>? Cfg { get; set; }
}
