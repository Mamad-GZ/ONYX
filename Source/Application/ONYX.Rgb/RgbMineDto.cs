using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace ONYX.Rgb;

public sealed class RgbMineDto
{
	[JsonPropertyName("id")]
	public string? Id { get; set; }

	[JsonPropertyName("name")]
	public string? Name { get; set; }

	[JsonPropertyName("m")]
	public string? Motion { get; set; }

	[JsonPropertyName("pal")]
	public List<string>? Pal { get; set; }

	[JsonPropertyName("devs")]
	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
	public Dictionary<string, bool>? Devs { get; set; }

	[JsonPropertyName("bands")]
	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
	public Dictionary<string, string>? Bands { get; set; }
}
