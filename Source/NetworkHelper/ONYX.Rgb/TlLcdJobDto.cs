using System.Text.Json.Serialization;

namespace ONYX.Rgb;

public sealed class TlLcdJobDto
{
	[JsonPropertyName("id")]
	public long Id { get; set; }

	[JsonPropertyName("running")]
	public bool Running { get; set; }

	[JsonPropertyName("ok")]
	public bool Ok { get; set; }

	[JsonPropertyName("error")]
	public string? Error { get; set; }
}
