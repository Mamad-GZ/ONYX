using System;

namespace ONYX.HydroShift2LcdLab;

internal interface IServiceRecoveryLease : IServiceJournalStore, IDisposable
{
	bool WatchdogHealthy { get; }

	void Complete();
}
