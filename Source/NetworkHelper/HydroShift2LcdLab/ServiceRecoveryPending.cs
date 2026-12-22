namespace ONYX.HydroShift2LcdLab;

internal sealed class ServiceRecoveryPending
{
	public string SessionId { get; set; }

	public ServiceJournal Journal { get; set; }

	public bool OwnerAlive { get; set; }

	public string Code { get; set; }
}
