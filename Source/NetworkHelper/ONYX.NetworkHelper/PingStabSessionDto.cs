using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace ONYX.NetworkHelper;

public sealed class PingStabSessionDto
{
	[JsonPropertyName("game")]
	public string Game { get; set; } = "";

	[JsonPropertyName("ended_ts")]
	public long EndedTs { get; set; }

	[JsonPropertyName("dur_sec")]
	public int DurationSec { get; set; }

	[JsonPropertyName("apps")]
	public List<PingStabSessionAppDto>? Apps { get; set; }
}
