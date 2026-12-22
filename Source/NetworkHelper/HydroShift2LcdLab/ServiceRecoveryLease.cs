using System;

namespace ONYX.HydroShift2LcdLab;

internal sealed class ServiceRecoveryLease : IServiceRecoveryLease, IServiceJournalStore, IDisposable
{
	private readonly ServiceRecoveryRecord record;

	private readonly bool armWatchdog;

	private readonly IServiceRecoveryLeaseBackend backend;

	private IServiceRecoveryWatchdog watchdog;

	private bool watchdogArmFailed;

	private bool completed;

	internal string SessionId => record.SessionId;

	internal int WatchdogProcessId
	{
		get
		{
			if (watchdog != null)
			{
				return watchdog.Id;
			}
			return 0;
		}
	}

	internal long WatchdogStartTimeTicks
	{
		get
		{
			if (watchdog != null)
			{
				return watchdog.StartUtcTicks;
			}
			return 0L;
		}
	}

	public bool WatchdogHealthy
	{
		get
		{
			try
			{
				return watchdog != null && !watchdog.HasExited;
			}
			catch (Exception)
			{
				return false;
			}
		}
	}

	internal ServiceRecoveryLease(ServiceRecoveryRecord record, bool armWatchdog, IServiceRecoveryLeaseBackend backend = null)
	{
		this.record = record;
		this.armWatchdog = armWatchdog;
		this.backend = backend ?? new NativeRecoveryLeaseBackend();
	}

	public void Save(ServiceJournal journal)
	{
		if (completed || journal == null)
		{
			throw new InvalidOperationException("recovery_lease_closed");
		}
		journal.SessionId = record.SessionId;
		ServicePolicy.ValidateJournal(journal);
		using (backend.Acquire(record.SessionId))
		{
			record.Journal = journal;
			backend.Write(record);
		}
		if (!RequiresArmedWatchdog(journal.Phase))
		{
			return;
		}
		if (armWatchdog && watchdogArmFailed)
		{
			throw new InvalidOperationException("recovery_watchdog_not_ready");
		}
		if (armWatchdog && watchdog == null)
		{
			try
			{
				watchdog = backend.Arm(record);
			}
			catch
			{
				watchdogArmFailed = true;
				throw;
			}
		}
		if (!armWatchdog || !watchdog.HasExited)
		{
			return;
		}
		throw new InvalidOperationException("recovery_watchdog_exited");
	}

	internal static bool RequiresArmedWatchdog(string phase)
	{
		if (!(phase == "Prepared") && !(phase == "Stopping"))
		{
			return phase == "Stopped";
		}
		return true;
	}

	public void Complete()
	{
		if (completed)
		{
			return;
		}
		using (backend.Acquire(record.SessionId))
		{
			ServiceRecoveryRecord serviceRecoveryRecord = backend.Read(record.SessionId);
			if (serviceRecoveryRecord.Journal != null && serviceRecoveryRecord.Journal.PendingRecovery)
			{
				throw new InvalidOperationException("service_recovery_pending");
			}
			backend.Delete(record.SessionId);
			completed = true;
		}
		if (watchdog != null)
		{
			try
			{
				watchdog.WaitForExit(1500);
			}
			catch (Exception)
			{
			}
			try
			{
				backend.Release(watchdog);
			}
			catch (Exception)
			{
			}
			watchdog = null;
		}
	}

	public void Dispose()
	{
	}
}
