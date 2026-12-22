using System.Collections.Generic;
using System.Text.Json.Serialization;
using ONYX.Rgb;

namespace ONYX.NetworkHelper;

public sealed class HelperRequest
{
	[JsonPropertyName("request_id")]
	public string? RequestId { get; set; }

	[JsonPropertyName("op")]
	public string? Op { get; set; }

	[JsonPropertyName("rules")]
	public List<HelperRuleDto>? Rules { get; set; }

	[JsonPropertyName("names")]
	public List<string>? Names { get; set; }

	[JsonPropertyName("client_version")]
	public string? ClientVersion { get; set; }

	[JsonPropertyName("services")]
	public List<string>? Services { get; set; }

	[JsonPropertyName("mm_sysresp")]
	public int? MmSysResp { get; set; }

	[JsonPropertyName("mm_netthrottle")]
	public int? MmNetThrottle { get; set; }

	[JsonPropertyName("value")]
	public int? Value { get; set; }

	[JsonPropertyName("policies")]
	public List<string>? Policies { get; set; }

	[JsonPropertyName("pids")]
	public List<int>? Pids { get; set; }

	[JsonPropertyName("pids_flat")]
	public List<int>? PidsFlat { get; set; }

	[JsonPropertyName("tasks")]
	public List<string>? Tasks { get; set; }

	[JsonPropertyName("range")]
	public string? Range { get; set; }

	[JsonPropertyName("from")]
	public long? From { get; set; }

	[JsonPropertyName("to")]
	public long? To { get; set; }

	[JsonPropertyName("arg")]
	public string? Arg { get; set; }

	[JsonPropertyName("wake_time")]
	public string? WakeTime { get; set; }

	[JsonPropertyName("wake_days")]
	public int? WakeDays { get; set; }

	[JsonPropertyName("want_inventory")]
	public bool WantInventory { get; set; }

	[JsonPropertyName("want_partner_snapshot")]
	public bool WantPartnerSnapshot { get; set; }

	[JsonPropertyName("ps_enabled")]
	public bool? PsEnabled { get; set; }

	[JsonPropertyName("ps_game_active")]
	public bool? PsGameActive { get; set; }

	[JsonPropertyName("ps_game")]
	public string? PsGame { get; set; }

	[JsonPropertyName("ps_game_name")]
	public string? PsGameName { get; set; }

	[JsonPropertyName("ps_games")]
	public List<string>? PsGames { get; set; }

	[JsonPropertyName("ps_threshold")]
	public int? PsThreshold { get; set; }

	[JsonPropertyName("ps_manual")]
	public bool? PsManual { get; set; }

	[JsonPropertyName("ps_manual_up")]
	public double? PsManualUp { get; set; }

	[JsonPropertyName("rgb_scene")]
	public RgbSceneDto? RgbScene { get; set; }

	[JsonPropertyName("rgb_lease")]
	public RgbLeaseDto? RgbLease { get; set; }

	[JsonPropertyName("rgb_lcd")]
	public RgbLcdRequestDto? RgbLcd { get; set; }

	[JsonPropertyName("rgb_tl_lcd")]
	public TlLcdRequestDto? TlLcd { get; set; }
}
