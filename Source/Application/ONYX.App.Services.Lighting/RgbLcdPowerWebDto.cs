using System.Text.Json.Serialization;

namespace ONYX.App.Services.Lighting;

public sealed class RgbLcdPowerWebDto
{
	[JsonPropertyName("supported")]
	public bool Supported { get; set; }

	[JsonPropertyName("off")]
	public bool Off { get; set; }

	[JsonPropertyName("pending")]
	public bool Pending { get; set; }

	[JsonPropertyName("err")]
	public string? Err { get; set; }

	[JsonPropertyName("suspended")]
	public bool Suspended { get; set; }
}
