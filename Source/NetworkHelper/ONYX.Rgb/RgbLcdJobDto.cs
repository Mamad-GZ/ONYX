using System.Text.Json.Serialization;

namespace ONYX.Rgb;

public sealed class RgbLcdJobDto
{
	[JsonPropertyName("act")]
	public string Act { get; set; } = "";

	[JsonPropertyName("running")]
	public bool Running { get; set; }

	[JsonPropertyName("ok")]
	public bool Ok { get; set; }

	[JsonPropertyName("err")]
	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
	public string? Err { get; set; }

	[JsonPropertyName("pct")]
	public int Pct { get; set; }

	[JsonPropertyName("type")]
	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
	public string? Type { get; set; }

	[JsonPropertyName("slot")]
	public int Slot { get; set; } = -1;

	[JsonPropertyName("id")]
	public int Id { get; set; }
}
