using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using ONYX.Rgb;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services.Lighting;

public sealed class RgbWebStateDto
{
	[JsonPropertyName("helper")]
	public string Helper { get; set; } = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT();


	[JsonPropertyName("rev")]
	public long Rev { get; set; }

	[JsonPropertyName("epochMs")]
	public long EpochMs { get; set; }

	[JsonPropertyName("on")]
	public bool On { get; set; }

	[JsonPropertyName("sleepOff")]
	public bool SleepOff { get; set; }

	[JsonPropertyName("smooth")]
	public bool Smooth { get; set; } = true;


	[JsonPropertyName("powerFx")]
	public string PowerFx { get; set; } = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kv();


	[JsonPropertyName("systemPower")]
	public bool SystemPower { get; set; }

	[JsonPropertyName("offOnExit")]
	public bool OffOnExit { get; set; } = true;

	[JsonPropertyName("lifecycle")]
	public string Lifecycle { get; set; } = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dQ();


	[JsonPropertyName("lifecycleDone")]
	public bool LifecycleDone { get; set; }

	[JsonPropertyName("block")]
	public bool Block { get; set; }

	[JsonPropertyName("blockOld")]
	public bool BlockOld { get; set; }

	[JsonPropertyName("pauseGame")]
	public bool PauseGame { get; set; }

	[JsonPropertyName("sapphireAvailable")]
	public bool SapphireAvailable { get; set; }

	[JsonPropertyName("sapphireSource")]
	public string SapphireSource { get; set; } = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dfg();


	[JsonPropertyName("sapphireSourceStatus")]
	public string SapphireSourceStatus { get; set; } = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kw();


	[JsonPropertyName("argbLeds")]
	public Dictionary<string, int> ArgbLeds { get; set; } = new Dictionary<string, int>(StringComparer.Ordinal);


	[JsonPropertyName("argbSegments")]
	public Dictionary<string, List<RgbArgbSegmentDto>> ArgbSegments { get; set; } = new Dictionary<string, List<RgbArgbSegmentDto>>(StringComparer.Ordinal);


	[JsonPropertyName("argbHeaders")]
	public List<RgbWebArgbHeaderDto> ArgbHeaders { get; set; } = new List<RgbWebArgbHeaderDto>();


	[JsonPropertyName("devOpt")]
	public Dictionary<string, string> DevOpt { get; set; } = new Dictionary<string, string>(StringComparer.Ordinal);


	[JsonPropertyName("mine")]
	public List<RgbMineDto> Mine { get; set; } = new List<RgbMineDto>();


	[JsonPropertyName("lcd")]
	public RgbLcdWebDto? Lcd { get; set; }

	[JsonPropertyName("tl_lcd")]
	public TlLcdWebState? TlLcd { get; set; }

	[JsonPropertyName("fans")]
	public List<RgbWebFanDto> Fans { get; set; } = new List<RgbWebFanDto>();


	[JsonPropertyName("devZones")]
	public List<RgbWebZoneDto> DevZones { get; set; } = new List<RgbWebZoneDto>();


	[JsonPropertyName("nativeMeteorDevices")]
	public List<RgbWebNativeMeteorDto> NativeMeteorDevices { get; set; } = new List<RgbWebNativeMeteorDto>();


	[JsonPropertyName("nativeWaveDevices")]
	public List<RgbWebNativeMeteorDto> NativeWaveDevices { get; set; } = new List<RgbWebNativeMeteorDto>();


	[JsonPropertyName("strimerDevices")]
	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
	public List<RgbStrimerDeviceDto>? StrimerDevices { get; set; }

	[JsonPropertyName("looks")]
	public Dictionary<string, RgbLookDto> Looks { get; set; } = new Dictionary<string, RgbLookDto>(StringComparer.Ordinal);


	[JsonPropertyName("devOn")]
	public Dictionary<string, bool> DevOn { get; set; } = new Dictionary<string, bool>(StringComparer.Ordinal);


	[JsonPropertyName("prem")]
	public RgbPremDto Prem { get; set; } = new RgbPremDto();


	[JsonPropertyName("devices")]
	public List<RgbWebDeviceDto> Devices { get; set; } = new List<RgbWebDeviceDto>();


	[JsonPropertyName("zones")]
	public RgbWebZonesDto Zones { get; set; } = new RgbWebZonesDto();


	[JsonPropertyName("conflict")]
	public RgbWebConflictDto? Conflict { get; set; }

	[JsonPropertyName("ram")]
	public RgbWebRamDto Ram { get; set; } = new RgbWebRamDto();


	[JsonPropertyName("scanning")]
	public bool Scanning { get; set; }

	[JsonPropertyName("scanned")]
	public bool Scanned { get; set; }

	[JsonPropertyName("inGame")]
	public bool InGame { get; set; }

	[JsonPropertyName("offReason")]
	public string? OffReason { get; set; }

	[JsonPropertyName("recoveryAvailable")]
	public bool RecoveryAvailable { get; set; }

	[JsonPropertyName("recoveryIssue")]
	public string? RecoveryIssue { get; set; }

	[JsonPropertyName("usbRecoveryAvailable")]
	public bool UsbRecoveryAvailable { get; set; }

	[JsonPropertyName("usbRecoveryState")]
	public string? UsbRecoveryState { get; set; }

	[JsonPropertyName("usbRecoveryError")]
	public string? UsbRecoveryError { get; set; }

	[JsonPropertyName("lastSub")]
	public string LastSub { get; set; } = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ExK();

}
