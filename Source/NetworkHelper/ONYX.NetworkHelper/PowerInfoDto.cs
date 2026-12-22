using System.Text.Json.Serialization;

namespace ONYX.NetworkHelper;

public sealed class PowerInfoDto
{
	[JsonPropertyName("id")]
	public string Id { get; set; } = "";

	[JsonPropertyName("title")]
	public string Title { get; set; } = "";

	[JsonPropertyName("detail")]
	public string Detail { get; set; } = "";

	[JsonPropertyName("kind")]
	public string Kind { get; set; } = "";

	[JsonPropertyName("on")]
	public bool On { get; set; }
}
