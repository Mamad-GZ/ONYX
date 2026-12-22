using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace ONYX.App.Models;

public class GamingStateDto
{
	[JsonPropertyName("enabled")]
	public int Enabled { get; set; }

	[JsonPropertyName("profile_id")]
	public long ProfileId { get; set; }

	[JsonPropertyName("profile_name")]
	public string? ProfileName { get; set; }

	[JsonPropertyName("blocked_keys")]
	public List<string>? BlockedKeys { get; set; }

	[JsonPropertyName("ms_auto_block")]
	public int MsAutoBlock { get; set; }

	[JsonPropertyName("enforcement_scope")]
	public string? EnforcementScope { get; set; }
}
