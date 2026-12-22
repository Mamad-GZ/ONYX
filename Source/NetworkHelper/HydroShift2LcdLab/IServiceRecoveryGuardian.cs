namespace ONYX.HydroShift2LcdLab;

internal interface IServiceRecoveryWatchdog
{
	int Id { get; }

	long StartUtcTicks { get; }

	bool HasExited { get; }

	bool WaitForExit(int milliseconds);
}
