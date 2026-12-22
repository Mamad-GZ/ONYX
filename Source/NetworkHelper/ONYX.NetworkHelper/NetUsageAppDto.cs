using System.Text.Json.Serialization;

namespace ONYX.NetworkHelper;

public sealed class NetUsageAppDto
{
	[JsonPropertyName("key")]
	public string Key { get; set; } = "";

	[JsonPropertyName("name")]
	public string Name { get; set; } = "";

	[JsonPropertyName("exe")]
	public string Exe { get; set; } = "";

	[JsonPropertyName("publisher")]
	public string Publisher { get; set; } = "";

	[JsonPropertyName("up")]
	public long Up { get; set; }

	[JsonPropertyName("down")]
	public long Down { get; set; }

	[JsonPropertyName("via")]
	public string Via { get; set; } = "";
}
