using System.Text.Json.Serialization;

namespace ONYX.NetworkHelper;

public sealed class HelperRuleDto
{
	[JsonPropertyName("name")]
	public string? Name { get; set; }

	[JsonPropertyName("path")]
	public string? Path { get; set; }
}
