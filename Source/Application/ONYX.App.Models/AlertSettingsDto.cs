using System.Text.Json.Serialization;

namespace ONYX.App.Models;

public class AlertSettingsDto
{
	[JsonPropertyName("alerts_enabled")]
	public int AlertsEnabled { get; set; } = 1;


	[JsonPropertyName("cpu_warn_c")]
	public int CpuWarnC { get; set; } = 90;


	[JsonPropertyName("cpu_crit_c")]
	public int CpuCritC { get; set; } = 95;


	[JsonPropertyName("gpu_warn_c")]
	public int GpuWarnC { get; set; } = 85;


	[JsonPropertyName("gpu_crit_c")]
	public int GpuCritC { get; set; } = 90;


	[JsonPropertyName("ram_warn_pct")]
	public int RamWarnPct { get; set; } = 90;


	[JsonPropertyName("disk_free_gb")]
	public int DiskFreeGb { get; set; } = 10;


	[JsonPropertyName("disk_free_pct")]
	public int DiskFreePct { get; set; } = 5;


	[JsonPropertyName("cooldown_minutes")]
	public int CooldownMinutes { get; set; } = 30;


	[JsonPropertyName("fps_enabled")]
	public int FpsEnabled { get; set; }
}
