using System;
using System.Diagnostics;
using System.ServiceProcess;

namespace ONYX.App.Services;

// Lifecycle ownership for ONYX background processes (the Telegram relay and the
// NetworkHelper service). They must not outlive the app: quitting from the tray
// or ending the task in Task Manager has to take them down too, and starting the
// app again has to bring them back up (relay via TelegramBotService.Ensure-
// RelayRunning, the service via NetworkHelperClient.EnsureServiceRunning).
internal static class OnyxBgProcesses
{
	private const uint KillOnJobClose = 8192u; // JOB_OBJECT_LIMIT_KILL_ON_JOB_CLOSE

	private const string RelayProcessName = "OnyxTelegramRelay";

	private static readonly object Lk = new object();

	private static nint _job;

	// Kill-on-close job: when the app dies - including Task Manager "End task",
	// which runs no cleanup code - Windows terminates every tracked process the
	// moment this process's handle to the job goes away.
	private static nint Job
	{
		get
		{
			lock (Lk)
			{
				if (_job == nint.Zero)
				{
					_job = WorkerRunner.CreateJob(KillOnJobClose);
				}
				return _job;
			}
		}
	}

	public static void Track(Process p)
	{
		try
		{
			nint job = Job;
			if (job != nint.Zero)
			{
				WorkerRunner.AssignToJob(job, p);
			}
		}
		catch
		{
		}
	}

	// Put already-running background processes (e.g. a relay started by the
	// "ONYX Telegram Relay" logon task instead of by the app) under the same
	// kill-on-close job. Assigning twice is harmless.
	public static void AdoptRunning(string processName)
	{
		try
		{
			nint job = Job;
			if (job == nint.Zero)
			{
				return;
			}
			foreach (Process p in Process.GetProcessesByName(processName))
			{
				using (p)
				{
					WorkerRunner.AssignToJob(job, p);
				}
			}
		}
		catch
		{
		}
	}

	// App shutdown (tray quit): take every background ONYX process down with it.
	public static void ShutdownAll(bool stopHelper = true)
	{
		// from here on nothing may bring the helper service back up
		NetworkHelperClient.BeginAppShutdown();
		KillRelay();
		if (stopHelper)
		{
			StopHelperService();
		}
	}

	private static void KillRelay()
	{
		foreach (Process p in Process.GetProcessesByName(RelayProcessName))
		{
			using (p)
			{
				try
				{
					p.Kill(entireProcessTree: true);
				}
				catch
				{
				}
			}
		}
	}

	private static void StopHelperService()
	{
		try
		{
			using ServiceController sc = new ServiceController(NetworkHelperClient.ServiceName);
			ServiceControllerStatus status = sc.Status;
			if (status == ServiceControllerStatus.Stopped || status == ServiceControllerStatus.StopPending)
			{
				return;
			}
			sc.Stop();
			// the helper's RGB engine now drains its final off-write on stop (up to a
			// bounded ~4s in the worst case); wait for the service to actually stop so
			// the app does not walk away while the lights-off teardown is still running
			sc.WaitForStatus(ServiceControllerStatus.Stopped, TimeSpan.FromSeconds(6));
		}
		catch
		{
		}
	}
}
