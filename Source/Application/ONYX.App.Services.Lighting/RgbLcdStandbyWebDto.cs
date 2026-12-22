using System.Text.Json.Serialization;

namespace ONYX.App.Services.Lighting;

public sealed class RgbLcdStandbyWebDto
{
	[JsonPropertyName("supported")]
	public bool Supported { get; set; }

	[JsonPropertyName("off")]
	public bool Off { get; set; }

	[JsonPropertyName("value")]
	public int Value { get; set; } = -1;


	[JsonPropertyName("pending")]
	public bool Pending { get; set; }

	[JsonPropertyName("err")]
	public string? Err { get; set; }
}
