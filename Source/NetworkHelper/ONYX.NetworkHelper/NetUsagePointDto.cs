using System.Text.Json.Serialization;

namespace ONYX.NetworkHelper;

public sealed class NetUsagePointDto
{
	[JsonPropertyName("b")]
	public long Bucket { get; set; }

	[JsonPropertyName("up")]
	public long Up { get; set; }

	[JsonPropertyName("down")]
	public long Down { get; set; }
}
