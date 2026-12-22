using System.Collections.Generic;
using System.Text.Json.Serialization;
using ONYX.Rgb;
using ONYX.Shared;

namespace ONYX.NetworkHelper;

public sealed class HelperResponse
{
	[JsonPropertyName("ping_routing_modes")]
	public List<string>? PingRoutingModes { get; set; }

	[JsonPropertyName("ping_routing_mode")]
	public string? PingRoutingMode { get; set; }

	[JsonPropertyName("ping_routing_selection_digest")]
	public string? PingRoutingSelectionDigest { get; set; }

	[JsonPropertyName("ping_product_carrier_channel")]
	public string? PingProductCarrierChannel { get; set; }

	[JsonPropertyName("ping_product_management_channel")]
	public string? PingProductManagementChannel { get; set; }

	[JsonPropertyName("ping_tunnel_state")]
	public string? PingTunnelState { get; set; }

	[JsonPropertyName("ping_tunnel_interface_id")]
	public string? PingTunnelInterfaceId { get; set; }

	[JsonPropertyName("ping_tunnel_connected_at")]
	public long PingTunnelConnectedAt { get; set; }

	[JsonPropertyName("pending")]
	public int Pending { get; set; }

	[JsonPropertyName("ok")]
	public bool Ok { get; set; }

	[JsonPropertyName("op")]
	public string? Op { get; set; }

	[JsonPropertyName("applied")]
	public int Applied { get; set; }

	[JsonPropertyName("removed")]
	public int Removed { get; set; }

	[JsonPropertyName("rejected")]
	public int Rejected { get; set; }

	[JsonPropertyName("rule_count")]
	public int RuleCount { get; set; }

	[JsonPropertyName("firewall_access")]
	public bool FirewallAccess { get; set; }

	[JsonPropertyName("error")]
	public string? Error { get; set; }

	[JsonPropertyName("helper_version")]
	public string? HelperVersion { get; set; }

	[JsonPropertyName("services")]
	public List<string>? Services { get; set; }

	[JsonPropertyName("mm_prev_sysresp")]
	public int? MmPrevSysResp { get; set; }

	[JsonPropertyName("mm_prev_netthrottle")]
	public int? MmPrevNetThrottle { get; set; }

	[JsonPropertyName("value")]
	public int? Value { get; set; }

	[JsonPropertyName("supported")]
	public bool Supported { get; set; }

	[JsonPropertyName("device_count")]
	public int DeviceCount { get; set; }

	[JsonPropertyName("clock_min")]
	public int ClockMinKhz { get; set; }

	[JsonPropertyName("clock_max")]
	public int ClockMaxKhz { get; set; }

	[JsonPropertyName("clock_max_hw")]
	public int? ClockMaxHwKhz { get; set; }

	[JsonPropertyName("fail")]
	public string? Fail { get; set; }

	[JsonPropertyName("via")]
	public string? Via { get; set; }

	[JsonPropertyName("gpu_target_count")]
	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
	public int? PhysicalGpuCount { get; set; }

	[JsonPropertyName("reasons")]
	public ulong? Reasons { get; set; }

	[JsonPropertyName("usage")]
	public List<NetUsageAppDto>? Usage { get; set; }

	[JsonPropertyName("series")]
	public List<NetUsagePointDto>? Series { get; set; }

	[JsonPropertyName("live")]
	public List<NetUsageLiveDto>? Live { get; set; }

	[JsonPropertyName("live_slot_sec")]
	public int LiveSlotSec { get; set; }

	[JsonPropertyName("live_rate_sec")]
	public int LiveRateSec { get; set; }

	[JsonPropertyName("tracking")]
	public bool Tracking { get; set; }

	[JsonPropertyName("first")]
	public long? First { get; set; }

	[JsonPropertyName("power_items")]
	public List<PowerInfoDto>? PowerItems { get; set; }

	[JsonPropertyName("pingstab")]
	public PingStabStatusDto? PingStab { get; set; }

	[JsonPropertyName("cpu_temp")]
	public float CpuTemp { get; set; }

	[JsonPropertyName("cpu_power")]
	public float CpuPower { get; set; }

	[JsonPropertyName("cpu_clock")]
	public float CpuClock { get; set; }

	[JsonPropertyName("cpu_age_ms")]
	public int CpuAgeMs { get; set; } = -1;

	[JsonPropertyName("cpu_temp_src")]
	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
	public string? CpuTempSrc { get; set; }

	[JsonPropertyName("cpu_power_src")]
	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
	public string? CpuPowerSrc { get; set; }

	[JsonPropertyName("cpu_clock_src")]
	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
	public string? CpuClockSrc { get; set; }

	[JsonPropertyName("cpu_sensors")]
	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
	public List<string>? CpuSensors { get; set; }

	[JsonPropertyName("partner_snapshot")]
	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
	public PartnerSensorSnapshot? PartnerSnapshot { get; set; }

	[JsonPropertyName("gpu_power_pcm")]
	public int GpuPowerPcm { get; set; }

	[JsonPropertyName("gpu_hotspot_c")]
	public float GpuHotspotC { get; set; }

	[JsonPropertyName("power_min_pcm")]
	public int PowerMinPcm { get; set; }

	[JsonPropertyName("power_default_pcm")]
	public int PowerDefaultPcm { get; set; }

	[JsonPropertyName("power_max_pcm")]
	public int PowerMaxPcm { get; set; }

	[JsonPropertyName("fps_alive")]
	public bool FpsAlive { get; set; }

	[JsonPropertyName("fps_lines")]
	public long FpsLines { get; set; }

	[JsonPropertyName("ram")]
	public RamReleaseDto? Ram { get; set; }

	[JsonPropertyName("third_party")]
	public List<ThirdPartyDto>? ThirdParty { get; set; }

	[JsonPropertyName("rgb_status")]
	public RgbStatusDto? RgbStatus { get; set; }

	[JsonPropertyName("rgb_close")]
	public RgbCloseResultDto? RgbClose { get; set; }

	[JsonPropertyName("rgb_lcd")]
	public RgbLcdDto? RgbLcd { get; set; }

	[JsonPropertyName("rgb_tl_lcd")]
	public TlLcdDto? TlLcd { get; set; }

	internal HelperResponse WithPartnerSnapshot(PartnerSensorSnapshot? snapshot, bool requested)
	{
		PartnerSnapshot = (requested ? snapshot : null);
		return this;
	}

	internal HelperResponse WithCpuSnapshot(SensorEngine.CpuSnapshot cpu, bool wantInventory)
	{
		CpuTemp = cpu.Temp;
		CpuPower = cpu.Power;
		CpuClock = cpu.Clock;
		CpuAgeMs = cpu.AgeMs;
		CpuTempSrc = cpu.TempSrc;
		CpuPowerSrc = cpu.PowerSrc;
		CpuClockSrc = cpu.ClockSrc;
		CpuSensors = SensorCadence.InventoryOnWire(cpu.Inventory, wantInventory);
		return this;
	}
}
