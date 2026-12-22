using System;
using System.Text.Json.Serialization;

namespace ONYX.NetworkHelper;

public sealed class NetUsageLiveDto
{
	[JsonPropertyName("key")]
	public string Key { get; set; } = "";

	[JsonPropertyName("name")]
	public string Name { get; set; } = "";

	[JsonPropertyName("exe")]
	public string Exe { get; set; } = "";

	[JsonPropertyName("via")]
	public string Via { get; set; } = "";

	[JsonPropertyName("up10")]
	public long Up10 { get; set; }

	[JsonPropertyName("down10")]
	public long Down10 { get; set; }

	[JsonPropertyName("up60")]
	public long Up60 { get; set; }

	[JsonPropertyName("down60")]
	public long Down60 { get; set; }

	[JsonPropertyName("spark")]
	public long[] Spark { get; set; } = Array.Empty<long>();
}
