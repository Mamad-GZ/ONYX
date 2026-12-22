using System.Text.Json.Serialization;

namespace ONYX.NetworkHelper;

public sealed class ThirdPartyDto
{
	[JsonPropertyName("key")]
	public string Key { get; set; } = "";

	[JsonPropertyName("name")]
	public string Name { get; set; } = "";

	[JsonPropertyName("publisher")]
	public string Publisher { get; set; } = "";

	[JsonPropertyName("ram")]
	public long RamBytes { get; set; }

	[JsonPropertyName("running")]
	public bool Running { get; set; }

	[JsonPropertyName("risk")]
	public string Risk { get; set; } = "";

	[JsonPropertyName("why")]
	public string Why { get; set; } = "";
}
