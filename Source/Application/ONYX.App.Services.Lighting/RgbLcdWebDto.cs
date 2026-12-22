using System.Collections.Generic;
using System.Text.Json.Serialization;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services.Lighting;

public sealed class RgbLcdWebDto
{
	[JsonPropertyName("serviceState")]
	public string? ServiceState { get; set; }

	[JsonPropertyName("recoveryError")]
	public string? RecoveryError { get; set; }

	[JsonPropertyName("pendingRecovery")]
	public bool PendingRecovery { get; set; }

	[JsonPropertyName("state")]
	public string State { get; set; } = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CP();


	[JsonPropertyName("why")]
	public string? Why { get; set; }

	[JsonPropertyName("totalKb")]
	public int TotalKb { get; set; }

	[JsonPropertyName("freeKb")]
	public int FreeKb { get; set; }

	[JsonPropertyName("jpg")]
	public int Jpg { get; set; }

	[JsonPropertyName("gif")]
	public int Gif { get; set; }

	[JsonPropertyName("backlight")]
	public int Backlight { get; set; } = -1;


	[JsonPropertyName("power")]
	public RgbLcdPowerWebDto Power { get; set; } = new RgbLcdPowerWebDto();


	[JsonPropertyName("standby")]
	public RgbLcdStandbyWebDto Standby { get; set; } = new RgbLcdStandbyWebDto();


	[JsonPropertyName("files")]
	public List<RgbLcdFileDto> Files { get; set; } = new List<RgbLcdFileDto>();


	[JsonPropertyName("shown")]
	public RgbLcdSlotDto? Shown { get; set; }

	[JsonPropertyName("send")]
	public RgbLcdPctDto? Send { get; set; }

	[JsonPropertyName("job")]
	public RgbLcdJobWebDto? Job { get; set; }

	[JsonPropertyName("result")]
	public RgbLcdResultDto Result { get; set; } = new RgbLcdResultDto();


	[JsonPropertyName("old")]
	public bool Old { get; set; }

	[JsonPropertyName("model")]
	public string? Model { get; set; }

	[JsonPropertyName("gen")]
	public int Gen { get; set; }

	[JsonPropertyName("sysMax")]
	public int SysMax { get; set; }

	[JsonPropertyName("width")]
	public int Width { get; set; }

	[JsonPropertyName("height")]
	public int Height { get; set; }

	[JsonPropertyName("rotation")]
	public int Rotation { get; set; } = -1;


	[JsonPropertyName("storageMapKnown")]
	public bool StorageMapKnown { get; set; } = true;


	[JsonPropertyName("sys")]
	public RgbLcdSysWebDto? Sys { get; set; }

	[JsonPropertyName("family")]
	public string? Family { get; set; }

	[JsonPropertyName("fw")]
	public string? Fw { get; set; }

	[JsonPropertyName("kind")]
	public string? Kind { get; set; }

	[JsonPropertyName("content")]
	public string? Content { get; set; }

	[JsonPropertyName("streaming")]
	public bool Streaming { get; set; }

	[JsonPropertyName("media")]
	public string[]? Media { get; set; }

	[JsonPropertyName("foreign")]
	public bool Foreign { get; set; }

	[JsonPropertyName("coolant")]
	public int Coolant { get; set; } = -1;


	[JsonPropertyName("pumpRpm")]
	public int PumpRpm { get; set; } = -1;


	[JsonPropertyName("now")]
	public RgbLcdFileDto? Now { get; set; }
}
