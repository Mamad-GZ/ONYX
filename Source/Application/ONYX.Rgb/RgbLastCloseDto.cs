using System.Text.Json.Serialization;

namespace ONYX.Rgb;

public sealed class RgbLastCloseDto
{
	[JsonPropertyName("seq")]
	public long Seq { get; set; }

	[JsonPropertyName("id")]
	public int Id { get; set; }

	[JsonPropertyName("done")]
	public bool Done { get; set; }

	[JsonPropertyName("error")]
	public string? Error { get; set; }

	[JsonPropertyName("result")]
	public RgbCloseResultDto? Result { get; set; }
}
