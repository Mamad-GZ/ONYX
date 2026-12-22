using System.Collections.Generic;

namespace ONYX.HydroShift2LcdLab;

public sealed class PnpInterfaceRecord
{
	public string InstanceFingerprint { get; set; } = "";

	public int? InterfaceNumber { get; set; }

	public string Description { get; set; } = "";

	public string DriverService { get; set; } = "";

	public string DriverVersion { get; set; } = "";

	public string DriverProvider { get; set; } = "";

	public string DriverInf { get; set; } = "";

	public List<string> RegisteredInterfaceGuids { get; set; } = new List<string>();

	public List<string> PresentPathFingerprints { get; set; } = new List<string>();
}
