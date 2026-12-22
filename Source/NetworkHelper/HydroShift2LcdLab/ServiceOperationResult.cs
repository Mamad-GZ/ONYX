namespace ONYX.HydroShift2LcdLab;

public sealed class ServiceOperationResult
{
	public bool Success { get; set; }

	public string Code { get; set; } = "";

	public ServiceJournal Journal { get; set; }
}
