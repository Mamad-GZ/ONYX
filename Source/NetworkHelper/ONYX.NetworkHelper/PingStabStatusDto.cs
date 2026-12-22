using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace ONYX.NetworkHelper;

public sealed class PingStabStatusDto
{
	[JsonPropertyName("enabled")]
	public bool Enabled { get; set; }

	[JsonPropertyName("phase")]
	public string Phase { get; set; } = "idle";

	[JsonPropertyName("note")]
	public string Note { get; set; } = "";

	[JsonPropertyName("vpn")]
	public bool Vpn { get; set; }

	[JsonPropertyName("game_active")]
	public bool GameActive { get; set; }

	[JsonPropertyName("game_name")]
	public string GameName { get; set; } = "";

	[JsonPropertyName("game_exe")]
	public string GameExe { get; set; } = "";

	[JsonPropertyName("rtt_base_ms")]
	public int RttBaseMs { get; set; }

	[JsonPropertyName("rtt_now_ms")]
	public int RttNowMs { get; set; }

	[JsonPropertyName("added_ms")]
	public int AddedMs { get; set; }

	[JsonPropertyName("manual_up_mbps")]
	public double ManualUpMbps { get; set; }

	[JsonPropertyName("manual_locked")]
	public int ManualLocked { get; set; }

	[JsonPropertyName("protected_sec")]
	public int ProtectedSec { get; set; }

	[JsonPropertyName("hogs")]
	public List<PingStabHogDto>? Hogs { get; set; }

	[JsonPropertyName("history")]
	public List<PingStabSessionDto>? History { get; set; }
}
