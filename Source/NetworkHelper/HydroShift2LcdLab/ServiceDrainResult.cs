namespace ONYX.HydroShift2LcdLab;

public sealed class ServiceDrainResult
{
	public bool Success { get; set; }

	public string Code { get; set; }

	public InventoryReport FirstInventory { get; set; }

	public InventoryReport LastInventory { get; set; }

	public int Scans { get; set; }

	public long ElapsedMilliseconds { get; set; }

	public int PollingBudgetMilliseconds { get; set; } = 30000;
}
