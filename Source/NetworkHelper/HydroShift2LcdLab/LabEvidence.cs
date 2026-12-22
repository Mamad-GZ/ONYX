using System;
using System.Collections.Generic;
using System.Globalization;
using System.Reflection;

namespace ONYX.HydroShift2LcdLab;

internal sealed class LabEvidence
{
	public int AnimationFrames { get; set; }

	public long FramesWritten { get; set; }

	public long FramesAcknowledged { get; set; }

	public int? LastJpegBufferLevel { get; set; }

	public int? LastBufferQueryLevel { get; set; }

	public long BufferQueries { get; set; }

	public long BufferWaitMilliseconds { get; set; }

	public long FramesSkipped { get; set; }

	public int? BacklightRequested { get; set; }

	public long DroppedTransferEvents { get; set; }

	public long EmptyReplyWaitMilliseconds { get; set; }

	public string Schema { get; set; } = "onyx-hydroshift2-lcd-lab-v1";

	public string ReferenceCommit { get; set; } = "7c0de10cc47be1836adc2d6813f6f509910eb1f9";

	public string ExperimentSequence { get; set; } = "stop_play, get_version_optional_metadata, stop_clock, transparent_png_overlay, one_jpeg";

	public string OverlayCleanup { get; set; } = "not_attempted";

	public string OverlaySha256 { get; set; }

	public int OverlayBytes { get; set; }

	public string FirmwareReplyPhase { get; set; }

	public string FirmwareReplyRelation { get; set; }

	public string ReplyPolicy { get; set; } = "Opcode/byte8 classification only; no documented timestamp correlation, semantic ACK or rendering proof. Version metadata is advisory. Stream requires >=9-byte JPEG and fresh QueryBlock opcode replies; query reply opcode is not field verified. Buffer admission <=2, 50ms busy polls, max8000ms/160queries within each20000ms frame phase. Individual replies max8reads/2000ms. No uncertain command retries.";

	public int NativeBulkTimeoutMilliseconds { get; set; } = 2000;

	public string TimingLimit { get; set; } = "Bulk calls use finite overlapped deadlines; PnP inventory, WinUsb_Initialize and synchronous USB descriptor setup are Windows-driver-controlled and may delay cancellation. No automatic retries or resets.";

	public string ToolVersion { get; set; } = Assembly.GetExecutingAssembly().GetName().Version.ToString();

	public string StartedUtc { get; set; } = DateTime.UtcNow.ToString("O", CultureInfo.InvariantCulture);

	public string Outcome { get; set; } = "inventory_only";

	public string PreparationState { get; set; } = "Start";

	public string PreparationAction { get; set; } = "Scan";

	public bool InventoryElevated { get; set; }

	public string ElevationOutcome { get; set; } = "not_requested";

	public bool UserConfirmedTemporaryServiceStop { get; set; }

	public string ServiceState { get; set; } = "None";

	public string ServiceOperationCode { get; set; }

	public string ServicePreparationCode { get; set; }

	public string ServiceRecoveryCode { get; set; }

	public object InventoryAtServicePreparation { get; set; }

	public ServiceJournal ServiceJournal { get; set; }

	public ServiceDrainResult ServiceProcessDrain { get; set; }

	public string Rendering { get; set; } = "unverified";

	public string UserObservation { get; set; } = "not_recorded";

	public string UserLConnectVersion { get; set; }

	public string UserControllerFirmware { get; set; }

	public string UserReceiverFirmware { get; set; }

	public bool UserConfirmedBaseline { get; set; }

	public bool UserConfirmedIndependentCooling { get; set; }

	public string Selector { get; set; }

	public string FirmwareReadback { get; set; }

	public string SampleSha256 { get; set; }

	public string SampleSessionCode { get; set; }

	public int SampleBytes { get; set; }

	public string ErrorCode { get; set; }

	public int? TransportNativeError { get; set; }

	public string TransportDetail { get; set; }

	public object InventoryBefore { get; set; }

	public object InventoryAtOpen { get; set; }

	public List<TransferEvent> Events { get; set; } = new List<TransferEvent>();

	public string Limits { get; set; } = "USB completion is not proof of visible pixels. User observation is self-reported. No physical LCD, pump, fan, temperature or firmware behavior is verified by offline tests. USB inventory is a non-atomic snapshot. No device serial, raw interface path, username or command line is exported.";

	public static string Utc()
	{
		return DateTime.UtcNow.ToString("O", CultureInfo.InvariantCulture);
	}
}
