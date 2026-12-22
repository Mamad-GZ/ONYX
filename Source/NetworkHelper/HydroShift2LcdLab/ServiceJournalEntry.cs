namespace ONYX.HydroShift2LcdLab;

public sealed class ServiceJournalEntry
{
	public string Name { get; set; } = "";

	public string OriginalStatus { get; set; } = "";

	public bool StopIntent { get; set; }

	public bool StopConfirmed { get; set; }

	public bool Restored { get; set; }
}
