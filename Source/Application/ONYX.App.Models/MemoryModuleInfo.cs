namespace ONYX.App.Models;

public sealed class MemoryModuleInfo
{
	public string CapacityText { get; set; } = string.Empty;


	public long CapacityBytes { get; set; }

	public int SpeedMhz { get; set; }

	public int ConfiguredSpeedMhz { get; set; }

	public string Manufacturer { get; set; } = string.Empty;


	public string PartNumber { get; set; } = string.Empty;


	public string SlotLabel { get; set; } = string.Empty;

}
