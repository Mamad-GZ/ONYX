using System.Text.Json.Serialization;

namespace ONYX.NetworkHelper;

public sealed class PingStabHogDto
{
	[JsonPropertyName("name")]
	public string Name { get; set; } = "";

	[JsonPropertyName("exe")]
	public string Exe { get; set; } = "";

	[JsonPropertyName("down")]
	public double DownMbps { get; set; }

	[JsonPropertyName("up")]
	public double UpMbps { get; set; }

	[JsonPropertyName("state")]
	public string State { get; set; } = "free";

	[JsonPropertyName("cap")]
	public double CapMbps { get; set; }
}
