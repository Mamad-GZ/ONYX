using System.Text.Json.Serialization;

namespace ONYX.Rgb;

public sealed class RgbLookDto
{
	[JsonPropertyName("fx")]
	public string? Fx { get; set; }

	[JsonPropertyName("color")]
	public string? Color { get; set; }

	[JsonPropertyName("bright")]
	public int Bright { get; set; }

	[JsonPropertyName("speed")]
	public int Speed { get; set; }

	[JsonPropertyName("rainbow")]
	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
	public bool Rainbow { get; set; }
}
