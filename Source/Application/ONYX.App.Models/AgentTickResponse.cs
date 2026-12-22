using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace ONYX.App.Models;

public class AgentTickResponse : SimpleResponse
{
	[JsonPropertyName("changed")]
	public bool Changed { get; set; }

	[JsonPropertyName("changed_parts")]
	public List<string>? ChangedParts { get; set; }

	[JsonPropertyName("power_rev")]
	public long PowerRev { get; set; }

	[JsonPropertyName("gaming_rev")]
	public long GamingRev { get; set; }

	[JsonPropertyName("network_rev")]
	public long NetworkRev { get; set; }

	[JsonPropertyName("config_rev")]
	public long ConfigRev { get; set; }

	[JsonPropertyName("next_poll_seconds")]
	public int NextPollSeconds { get; set; }

	[JsonPropertyName("server_utc")]
	public string? ServerUtc { get; set; }

	[JsonPropertyName("power_command")]
	public PowerCommandDto? PowerCommand { get; set; }

	[JsonPropertyName("alert_settings")]
	public AlertSettingsDto? AlertSettings { get; set; }
}
