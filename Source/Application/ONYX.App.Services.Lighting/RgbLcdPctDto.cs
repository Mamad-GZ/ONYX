using System.Text.Json.Serialization;

namespace ONYX.App.Services.Lighting;

public sealed class RgbLcdPctDto
{
	[JsonPropertyName("pct")]
	public int Pct { get; set; }
}
