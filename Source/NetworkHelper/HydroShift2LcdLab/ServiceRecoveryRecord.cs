namespace ONYX.HydroShift2LcdLab;

internal sealed class ServiceRecoveryRecord
{
	public string Schema { get; set; } = "onyx-h2-service-recovery-v1";

	public string SessionId { get; set; }

	public int OwnerProcessId { get; set; }

	public long OwnerStartUtcTicks { get; set; }

	public ServiceJournal Journal { get; set; }
}
