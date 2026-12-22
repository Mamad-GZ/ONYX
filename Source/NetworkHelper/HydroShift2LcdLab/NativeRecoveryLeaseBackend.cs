using System;
using System.Diagnostics;

namespace ONYX.HydroShift2LcdLab;

internal sealed class NativeRecoveryLeaseBackend : IServiceRecoveryLeaseBackend
{
	private sealed class NativeWatchdog : IServiceRecoveryWatchdog
	{
		internal readonly Process Process;

		public int Id => Process.Id;

		public long StartUtcTicks => Process.StartTime.ToUniversalTime().Ticks;

		public bool HasExited => Process.HasExited;

		internal NativeWatchdog(Process process)
		{
			Process = process;
		}

		public bool WaitForExit(int milliseconds)
		{
			return Process.WaitForExit(milliseconds);
		}
	}

	public IDisposable Acquire(string sessionId)
	{
		return ServiceRecovery.AcquireSession(sessionId);
	}

	public ServiceRecoveryRecord Read(string sessionId)
	{
		return ServiceRecovery.ReadRecord(sessionId);
	}

	public void Write(ServiceRecoveryRecord record)
	{
		ServiceRecovery.WriteRecord(record);
	}

	public void Delete(string sessionId)
	{
		ServiceRecovery.DeleteRecord(sessionId);
	}

	public IServiceRecoveryWatchdog Arm(ServiceRecoveryRecord record)
	{
		return new NativeWatchdog(ServiceRecovery.ArmWatchdog(record));
	}

	public void Release(IServiceRecoveryWatchdog watchdog)
	{
		ServiceRecovery.ReleaseWatchdog(((NativeWatchdog)watchdog).Process);
	}
}
