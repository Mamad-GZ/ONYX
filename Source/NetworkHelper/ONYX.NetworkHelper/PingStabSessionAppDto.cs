using System.Text.Json.Serialization;

namespace ONYX.NetworkHelper;

public sealed class PingStabSessionAppDto
{
	[JsonPropertyName("exe")]
	public string Exe { get; set; } = "";

	[JsonPropertyName("up_b")]
	public long UpBytes { get; set; }

	[JsonPropertyName("down_b")]
	public long DownBytes { get; set; }
}
