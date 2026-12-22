using System;
using System.Diagnostics;
using System.Linq;
using System.Threading;

namespace ONYX.HydroShift2LcdLab;

internal static class ServiceWriterDrain
{
	private sealed class DrainClock : IServiceWaiter
	{
		private readonly Stopwatch clock = Stopwatch.StartNew();

		public long ElapsedMilliseconds => clock.ElapsedMilliseconds;

		public void Wait(int milliseconds, CancellationToken cancellationToken)
		{
			if (cancellationToken.WaitHandle.WaitOne(milliseconds))
			{
				cancellationToken.ThrowIfCancellationRequested();
			}
		}
	}

	internal const int TimeoutMilliseconds = 30000;

	internal const int PollMilliseconds = 250;

	internal static ServiceDrainResult Wait(InventoryReport beforeStop, ServiceJournal journal, string selectedSelector, CancellationToken token, Func<InventoryReport> scan = null, IServiceWaiter waiter = null)
	{
		ServiceDrainResult serviceDrainResult = new ServiceDrainResult();
		scan = scan ?? ((Func<InventoryReport>)(() => InventoryScanner.Scan()));
		waiter = waiter ?? new DrainClock();
		long elapsedMilliseconds = waiter.ElapsedMilliseconds;
		try
		{
			token.ThrowIfCancellationRequested();
			try
			{
				ServicePolicy.ValidateJournal(journal);
				if (journal.Phase != "Stopped" || journal.Entries.Count != ServicePolicy.Names.Length || journal.Entries.Any((ServiceJournalEntry x) => x.OriginalStatus == "Running" && (!x.StopIntent || !x.StopConfirmed)) || journal.Entries.Any((ServiceJournalEntry x) => x.StopIntent && (!x.StopConfirmed || x.Restored)))
				{
					return Finish(serviceDrainResult, "service_process_journal_invalid", waiter, elapsedMilliseconds);
				}
			}
			catch (Exception)
			{
				return Finish(serviceDrainResult, "service_process_journal_invalid", waiter, elapsedMilliseconds);
			}
			if (!Complete(beforeStop))
			{
				return Finish(serviceDrainResult, "service_process_inventory_incomplete", waiter, elapsedMilliseconds);
			}
			if (!Selected(beforeStop, selectedSelector))
			{
				return Finish(serviceDrainResult, "post_stop_device_changed", waiter, elapsedMilliseconds);
			}
			InventoryReport inventoryReport;
			while (true)
			{
				token.ThrowIfCancellationRequested();
				if (waiter.ElapsedMilliseconds - elapsedMilliseconds >= 30000)
				{
					return Finish(serviceDrainResult, "service_process_exit_timeout", waiter, elapsedMilliseconds);
				}
				serviceDrainResult.Scans++;
				inventoryReport = scan();
				if (serviceDrainResult.FirstInventory == null)
				{
					serviceDrainResult.FirstInventory = inventoryReport;
				}
				serviceDrainResult.LastInventory = inventoryReport;
				token.ThrowIfCancellationRequested();
				if (waiter.ElapsedMilliseconds - elapsedMilliseconds >= 30000)
				{
					return Finish(serviceDrainResult, "service_process_exit_timeout", waiter, elapsedMilliseconds);
				}
				if (!Complete(inventoryReport))
				{
					return Finish(serviceDrainResult, "service_process_inventory_incomplete", waiter, elapsedMilliseconds);
				}
				if (!Selected(inventoryReport, selectedSelector))
				{
					return Finish(serviceDrainResult, "post_stop_device_changed", waiter, elapsedMilliseconds);
				}
				foreach (ServiceJournalEntry entry in journal.Entries)
				{
					ServiceRecord[] array = inventoryReport.Services.Where((ServiceRecord x) => string.Equals(x.Name, entry.Name, StringComparison.OrdinalIgnoreCase)).ToArray();
					if (entry.OriginalStatus == "Absent")
					{
						if (array.Length != 0)
						{
							return Finish(serviceDrainResult, "post_stop_service_state_changed", waiter, elapsedMilliseconds);
						}
					}
					else if (array.Length != 1 || array[0].Status != "Stopped" || array[0].BlocksUpload)
					{
						return Finish(serviceDrainResult, "post_stop_service_state_changed", waiter, elapsedMilliseconds);
					}
				}
				if (inventoryReport.Services.Any((ServiceRecord x) => x.BlocksUpload))
				{
					return Finish(serviceDrainResult, "post_stop_unexpected_writer", waiter, elapsedMilliseconds);
				}
				ProcessRecord[] array2 = inventoryReport.Processes.Where((ProcessRecord x) => x.BlocksUpload).ToArray();
				ProcessRecord[] array3 = array2;
				foreach (ProcessRecord writer in array3)
				{
					if (journal.Entries.SingleOrDefault((ServiceJournalEntry x) => x.OriginalStatus == "Running" && x.StopIntent && x.StopConfirmed && !x.Restored && string.Equals(ServicePolicy.ProcessNameForService(x.Name), writer.Name, StringComparison.OrdinalIgnoreCase)) == null || writer.Id <= 0 || !beforeStop.Processes.Any((ProcessRecord x) => SameOriginalProcessOrExitRace(x, writer)))
					{
						return Finish(serviceDrainResult, "post_stop_unexpected_writer", waiter, elapsedMilliseconds);
					}
				}
				if (array2.Length == 0)
				{
					break;
				}
				long val = 30000 - (waiter.ElapsedMilliseconds - elapsedMilliseconds);
				waiter.Wait((int)Math.Min(250L, Math.Max(1L, val)), token);
			}
			DeviceSelector.RequireNoWriters(inventoryReport);
			token.ThrowIfCancellationRequested();
			if (waiter.ElapsedMilliseconds - elapsedMilliseconds >= 30000)
			{
				return Finish(serviceDrainResult, "service_process_exit_timeout", waiter, elapsedMilliseconds);
			}
			serviceDrainResult.Success = true;
			return Finish(serviceDrainResult, "service_processes_exited", waiter, elapsedMilliseconds);
		}
		catch (OperationCanceledException)
		{
			return Finish(serviceDrainResult, "service_process_wait_cancelled", waiter, elapsedMilliseconds);
		}
		catch (Exception)
		{
			return Finish(serviceDrainResult, "service_process_inventory_failed", waiter, elapsedMilliseconds);
		}
	}

	private static bool Complete(InventoryReport report)
	{
		if (report != null && report.DiscoveryComplete && report.ConflictScanComplete && report.Candidates != null && report.Processes != null && report.Services != null && report.Candidates.All((CandidateDevice x) => x != null) && report.Processes.All((ProcessRecord x) => x != null))
		{
			return report.Services.All((ServiceRecord x) => x != null);
		}
		return false;
	}

	private static bool SameOriginalProcessOrExitRace(ProcessRecord original, ProcessRecord current)
	{
		if (!original.BlocksUpload || original.Id != current.Id || original.CreationTime <= 0 || !string.Equals(original.Name, current.Name, StringComparison.OrdinalIgnoreCase))
		{
			return false;
		}
		if (current.CreationTime > 0)
		{
			return current.CreationTime == original.CreationTime;
		}
		if (!(current.ImageQueryReason == "process_exited_during_scan"))
		{
			if (current.ImageQueryReason == "process_open_failed")
			{
				return current.ImageQueryNativeError == 87;
			}
			return false;
		}
		return true;
	}

	private static bool Selected(InventoryReport report, string selector)
	{
		if (string.IsNullOrEmpty(selector))
		{
			return false;
		}
		try
		{
			return string.Equals(DeviceSelector.Select(report, selector).Selector, selector, StringComparison.OrdinalIgnoreCase);
		}
		catch (Exception)
		{
			return false;
		}
	}

	private static ServiceDrainResult Finish(ServiceDrainResult result, string code, IServiceWaiter waiter, long started)
	{
		result.Code = code;
		result.ElapsedMilliseconds = Math.Max(0L, waiter.ElapsedMilliseconds - started);
		return result;
	}
}
