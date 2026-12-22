using System.Collections.Generic;

namespace ONYX.HydroShift2LcdLab;

public sealed class CandidateDevice
{
	public string Selector { get; set; } = "";

	public string Identity { get; set; } = "";

	public bool DiagnosticOnly { get; set; }

	public string Description { get; set; } = "";

	public string DriverService { get; set; } = "";

	public string DriverVersion { get; set; } = "";

	public string DriverProvider { get; set; } = "";

	public string DriverInf { get; set; } = "";

	public List<PnpInterfaceRecord> Interfaces { get; set; } = new List<PnpInterfaceRecord>();

	public int EligibleWinUsbPathCount { get; set; }

	public bool CanOpenWinUsb { get; set; }

	public string Readiness { get; set; } = "";

	internal string PhysicalInstanceId { get; set; } = "";

	internal List<ResolvedInterface> ResolvedPaths { get; } = new List<ResolvedInterface>();
}
