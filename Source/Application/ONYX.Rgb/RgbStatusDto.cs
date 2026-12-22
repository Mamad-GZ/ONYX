using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace ONYX.Rgb;

public sealed class RgbStatusDto
{
	[JsonPropertyName("proto")]
	public int Proto { get; set; } = 1;


	[JsonPropertyName("rev")]
	public long Rev { get; set; }

	[JsonPropertyName("epoch_ms")]
	public long EpochMs { get; set; }

	[JsonPropertyName("policy")]
	public string? Policy { get; set; }

	[JsonPropertyName("lease_ok")]
	public bool LeaseOk { get; set; }

	[JsonPropertyName("configured")]
	public bool Configured { get; set; }

	[JsonPropertyName("lifecycle")]
	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
	public string? Lifecycle { get; set; }

	[JsonPropertyName("lifecycle_done")]
	public bool LifecycleDone { get; set; }

	[JsonPropertyName("block")]
	public bool Block { get; set; }

	[JsonPropertyName("scanned")]
	public bool Scanned { get; set; }

	[JsonPropertyName("scanning")]
	public bool Scanning { get; set; }

	[JsonPropertyName("off_reason")]
	public string? OffReason { get; set; }

	[JsonPropertyName("recovery_available")]
	public bool RecoveryAvailable { get; set; }

	[JsonPropertyName("usb_recovery_available")]
	public bool UsbRecoveryAvailable { get; set; }

	[JsonPropertyName("usb_recovery_seq")]
	public long UsbRecoverySequence { get; set; }

	[JsonPropertyName("usb_recovery_state")]
	public string? UsbRecoveryState { get; set; }

	[JsonPropertyName("usb_recovery_error")]
	public string? UsbRecoveryError { get; set; }

	[JsonPropertyName("transports")]
	public RgbTransportsDto? Transports { get; set; }

	[JsonPropertyName("ram")]
	public RgbRamDto? Ram { get; set; }

	[JsonPropertyName("groups")]
	public List<RgbGroupDto>? Groups { get; set; }

	[JsonPropertyName("devices")]
	public List<RgbDeviceDto>? Devices { get; set; }

	[JsonPropertyName("strimer_devices")]
	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
	public List<RgbStrimerDeviceDto>? StrimerDevices { get; set; }

	[JsonPropertyName("conflict_sources")]
	public List<string>? ConflictSources { get; set; }

	[JsonPropertyName("conflict")]
	public RgbConflictDto? Conflict { get; set; }

	[JsonPropertyName("last_close")]
	public RgbLastCloseDto? LastClose { get; set; }
}
