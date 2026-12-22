using System;
using System.Collections.Generic;

namespace ONYX.HydroShift2LcdLab;

public sealed class InventoryReport
{
	public string TimestampUtc { get; set; } = DateTime.UtcNow.ToString("o");

	public string OperatingSystem { get; set; } = Environment.OSVersion.VersionString;

	public bool DiscoveryComplete { get; set; }

	public bool ConflictScanComplete { get; set; }

	public List<CandidateDevice> Candidates { get; set; } = new List<CandidateDevice>();

	public List<ProcessRecord> Processes { get; set; } = new List<ProcessRecord>();

	public List<ServiceRecord> Services { get; set; } = new List<ServiceRecord>();

	public List<string> Warnings { get; set; } = new List<string>();

	public string DiscoveryPolicy { get; } = "Read-only present PnP, registry, processes/services and known helper binary hashes; no USB device handles, service changes or protocol writes.";
}
