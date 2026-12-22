namespace ONYX.HydroShift2LcdLab;

public sealed class ServiceSnapshot
{
	public string Name { get; set; } = "";

	public bool Exists { get; set; }

	public string Status { get; set; } = "Absent";

	public bool CanStop { get; set; }

	public int StartMode { get; set; }
}
