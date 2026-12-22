using System;

namespace ONYX.HydroShift2LcdLab;

internal interface IServiceRecoveryLeaseBackend
{
	IDisposable Acquire(string sessionId);

	ServiceRecoveryRecord Read(string sessionId);

	void Write(ServiceRecoveryRecord record);

	void Delete(string sessionId);

	IServiceRecoveryWatchdog Arm(ServiceRecoveryRecord record);

	void Release(IServiceRecoveryWatchdog watchdog);
}
