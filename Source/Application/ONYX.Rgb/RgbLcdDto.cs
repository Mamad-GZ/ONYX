using System.Text.Json.Serialization;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.Rgb;

public sealed class RgbLcdDto
{
	[JsonPropertyName("target_key")]
	public string? TargetKey { get; set; }

	[JsonPropertyName("service_state")]
	public string? ServiceState { get; set; }

	[JsonPropertyName("recovery_error")]
	public string? RecoveryError { get; set; }

	[JsonPropertyName("pending_recovery")]
	public bool PendingRecovery { get; set; }

	[JsonPropertyName("streaming")]
	public bool Streaming { get; set; }

	[JsonPropertyName("media")]
	public string[]? Media { get; set; }

	[JsonPropertyName("width")]
	public int Width { get; set; }

	[JsonPropertyName("height")]
	public int Height { get; set; }

	[JsonPropertyName("rotation")]
	public int Rotation { get; set; } = -1;


	[JsonPropertyName("storage_map_known")]
	public bool StorageMapKnown { get; set; } = true;


	[JsonPropertyName("state")]
	public string State { get; set; } = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CP();


	[JsonPropertyName("why")]
	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
	public string? Why { get; set; }

	[JsonPropertyName("total_kb")]
	public int TotalKb { get; set; }

	[JsonPropertyName("free_kb")]
	public int FreeKb { get; set; }

	[JsonPropertyName("jpg")]
	public int Jpg { get; set; }

	[JsonPropertyName("gif")]
	public int Gif { get; set; }

	[JsonPropertyName("backlight")]
	public int Backlight { get; set; } = -1;


	[JsonPropertyName("native_power")]
	public bool NativePower { get; set; }

	[JsonPropertyName("control_epoch")]
	public long? ControlEpoch { get; set; }

	[JsonPropertyName("control_instance")]
	public string? ControlInstance { get; set; }

	[JsonPropertyName("standby_backlight")]
	public int StandbyBacklight { get; set; } = -1;


	[JsonPropertyName("staged")]
	public int Staged { get; set; }

	[JsonPropertyName("job")]
	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
	public RgbLcdJobDto? Job { get; set; }

	[JsonPropertyName("model")]
	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
	public string? Model { get; set; }

	[JsonPropertyName("gen")]
	public int Gen { get; set; }

	[JsonPropertyName("sys_max")]
	public int SysMax { get; set; }

	[JsonPropertyName("sys")]
	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
	public string? Sys { get; set; }

	[JsonPropertyName("kind")]
	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
	public string? Kind { get; set; }

	[JsonPropertyName("family")]
	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
	public string? Family { get; set; }

	[JsonPropertyName("fw")]
	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
	public string? Fw { get; set; }

	[JsonPropertyName("content")]
	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
	public string? Content { get; set; }

	[JsonPropertyName("foreign")]
	public bool Foreign { get; set; }

	[JsonPropertyName("coolant")]
	public int Coolant { get; set; } = -1;


	[JsonPropertyName("pump_rpm")]
	public int PumpRpm { get; set; } = -1;


	[JsonPropertyName("fan_rpm")]
	public int FanRpm { get; set; } = -1;

}
