using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading;

namespace ONYX.HydroShift2LcdLab;

public sealed class ServiceSession
{
	private sealed class ServiceWaiter : IServiceWaiter
	{
		private readonly Stopwatch _clock = Stopwatch.StartNew();

		public long ElapsedMilliseconds => _clock.ElapsedMilliseconds;

		public void Wait(int milliseconds, CancellationToken cancellationToken)
		{
			if (cancellationToken.WaitHandle.WaitOne(milliseconds))
			{
				cancellationToken.ThrowIfCancellationRequested();
			}
		}
	}

	public const int StatusTimeoutMilliseconds = 30000;

	private readonly IManagedServiceControl _control;

	private readonly IServiceJournalStore _store;

	private readonly IServiceWaiter _waiter;

	private readonly IServiceProcessProbe _processProbe;

	public ServiceJournal Journal { get; }

	public ServiceSession(IManagedServiceControl control, IServiceJournalStore store, ServiceJournal recovered = null, IServiceWaiter waiter = null)
	{
		_control = control ?? throw new ArgumentNullException("control");
		_store = store ?? throw new ArgumentNullException("store");
		_waiter = waiter ?? new ServiceWaiter();
		_processProbe = control as IServiceProcessProbe;
		Journal = recovered ?? new ServiceJournal();
		ServicePolicy.ValidateJournal(Journal);
	}

	public ServiceOperationResult StopWithConsent(bool consent, CancellationToken cancellationToken)
	{
		if (!consent)
		{
			return Result(success: false, "consent_required");
		}
		if (Journal.Phase != "New")
		{
			return Result(success: false, "service_session_already_used");
		}
		try
		{
			cancellationToken.ThrowIfCancellationRequested();
			List<ServiceJournalEntry> list = new List<ServiceJournalEntry>();
			string[] names = ServicePolicy.Names;
			foreach (string name in names)
			{
				ServiceSnapshot serviceSnapshot = Query(name);
				if (serviceSnapshot.Exists && serviceSnapshot.Status != "Running" && serviceSnapshot.Status != "Stopped")
				{
					throw new ServiceControlException("service_state_not_stable");
				}
				if (serviceSnapshot.Exists && serviceSnapshot.Status == "Running" && (!serviceSnapshot.CanStop || (serviceSnapshot.StartMode != 2 && serviceSnapshot.StartMode != 3)))
				{
					throw new ServiceControlException((!serviceSnapshot.CanStop) ? "service_cannot_stop" : "service_cannot_restore_start_mode");
				}
				list.Add(new ServiceJournalEntry
				{
					Name = name,
					OriginalStatus = (serviceSnapshot.Exists ? serviceSnapshot.Status : "Absent")
				});
			}
			Journal.Entries = list;
			Journal.Phase = "Prepared";
			Event("", "preflight_complete");
			Save();
			foreach (ServiceJournalEntry entry in Journal.Entries)
			{
				cancellationToken.ThrowIfCancellationRequested();
				ServiceSnapshot serviceSnapshot2 = Query(entry.Name);
				if ((serviceSnapshot2.Exists ? serviceSnapshot2.Status : "Absent") != entry.OriginalStatus)
				{
					throw new ServiceControlException("service_state_changed");
				}
				if (entry.OriginalStatus != "Running")
				{
					continue;
				}
				if (!serviceSnapshot2.CanStop || (serviceSnapshot2.StartMode != 2 && serviceSnapshot2.StartMode != 3))
				{
					throw new ServiceControlException("service_configuration_changed");
				}
				Journal.Phase = "Stopping";
				entry.StopIntent = true;
				Event(entry.Name, "stop_intent");
				try
				{
					Save();
					cancellationToken.ThrowIfCancellationRequested();
					serviceSnapshot2 = Query(entry.Name);
					if (!serviceSnapshot2.Exists || serviceSnapshot2.Status != "Running")
					{
						throw new ServiceControlException("service_state_changed");
					}
					if (!serviceSnapshot2.CanStop || (serviceSnapshot2.StartMode != 2 && serviceSnapshot2.StartMode != 3))
					{
						throw new ServiceControlException("service_configuration_changed");
					}
					cancellationToken.ThrowIfCancellationRequested();
				}
				catch
				{
					entry.Restored = true;
					throw;
				}
				try
				{
					_control.Stop(entry.Name);
				}
				catch (ServiceControlException ex)
				{
					if (StopRequestWasRejected(ex))
					{
						entry.Restored = true;
					}
					throw;
				}
				WaitFor(entry.Name, "Stopped", cancellationToken);
				entry.StopConfirmed = true;
				Event(entry.Name, "stop_confirmed");
				Save();
			}
			foreach (ServiceJournalEntry entry2 in Journal.Entries)
			{
				ServiceSnapshot serviceSnapshot3 = Query(entry2.Name);
				if ((serviceSnapshot3.Exists ? serviceSnapshot3.Status : "Absent") != ((entry2.OriginalStatus == "Absent") ? "Absent" : "Stopped"))
				{
					throw new ServiceControlException("service_restarted_during_preparation");
				}
			}
			cancellationToken.ThrowIfCancellationRequested();
			Journal.Phase = "Stopped";
			Event("", "temporary_stop_complete");
			Save();
			return Result(success: true, "services_temporarily_stopped");
		}
		catch (Exception ex2)
		{
			string code = Code(ex2);
			Event("", code, NativeError(ex2));
			if (Journal.PendingRecovery)
			{
				Restore();
			}
			else
			{
				Journal.Phase = ((Journal.Entries.Count == 0) ? "New" : "Failed");
				TrySave();
			}
			return Result(success: false, code);
		}
	}

	public ServiceOperationResult Restore()
	{
		try
		{
			ServicePolicy.ValidateJournal(Journal);
		}
		catch (ServiceControlException ex)
		{
			return Result(success: false, ex.Code);
		}
		if (Journal.Entries.Count == 0)
		{
			return Result(success: true, "nothing_to_restore");
		}
		Journal.Phase = "Restoring";
		TrySave();
		List<ServiceJournalEntry> list = new List<ServiceJournalEntry>();
		foreach (ServiceJournalEntry item in Journal.Entries.AsEnumerable().Reverse())
		{
			if (item.OriginalStatus != "Running" || !item.StopIntent || item.Restored)
			{
				continue;
			}
			try
			{
				ServiceSnapshot serviceSnapshot = Query(item.Name);
				if (!serviceSnapshot.Exists)
				{
					throw new ServiceControlException("restore_service_missing");
				}
				if (!item.StopConfirmed && serviceSnapshot.Status == "Running")
				{
					serviceSnapshot = WaitFor(item.Name, "Stopped", CancellationToken.None);
				}
				if (serviceSnapshot.Status == "StopPending")
				{
					serviceSnapshot = WaitFor(item.Name, "Stopped", CancellationToken.None);
				}
				if (serviceSnapshot.Status == "StartPending")
				{
					serviceSnapshot = WaitFor(item.Name, "Running", CancellationToken.None);
				}
				if (serviceSnapshot.Status == "Stopped")
				{
					if (!item.StopConfirmed)
					{
						item.StopConfirmed = true;
						Event(item.Name, "stop_confirmed_during_recovery");
						TrySave();
					}
					Event(item.Name, "restore_intent");
					TrySave();
					serviceSnapshot = WaitForProcessExitBeforeStart(item.Name);
					if (serviceSnapshot.Status == "StartPending")
					{
						serviceSnapshot = WaitFor(item.Name, "Running", CancellationToken.None);
					}
					if (serviceSnapshot.Status == "Stopped")
					{
						if (serviceSnapshot.StartMode != 2 && serviceSnapshot.StartMode != 3)
						{
							throw new ServiceControlException("restore_start_mode_changed");
						}
						try
						{
							_control.Start(item.Name);
						}
						catch (ServiceControlException ex2)
						{
							if (ex2.NativeError != 1053)
							{
								throw;
							}
							Event(item.Name, "restore_start_response_timeout", ex2.NativeError);
							TrySave();
						}
						serviceSnapshot = WaitFor(item.Name, "Running", CancellationToken.None);
					}
				}
				if (serviceSnapshot.Status != "Running")
				{
					throw new ServiceControlException("restore_state_not_supported");
				}
				item.Restored = true;
				list.Add(item);
				Event(item.Name, "restore_confirmed");
				TrySave();
			}
			catch (Exception ex3)
			{
				Event(item.Name, Code(ex3), NativeError(ex3));
				TrySave();
			}
		}
		foreach (ServiceJournalEntry item2 in list)
		{
			try
			{
				ServiceSnapshot serviceSnapshot2 = Query(item2.Name);
				if (!serviceSnapshot2.Exists || serviceSnapshot2.Status != "Running")
				{
					throw new ServiceControlException("restore_running_not_retained");
				}
			}
			catch (Exception ex4)
			{
				item2.Restored = false;
				Event(item2.Name, Code(ex4), NativeError(ex4));
				TrySave();
			}
		}
		Journal.Phase = (Journal.PendingRecovery ? "RestorePending" : "Restored");
		bool flag = TrySave();
		ServiceSession serviceSession = this;
		bool success = !Journal.PendingRecovery & flag;
		string code;
		if (Journal.PendingRecovery)
		{
			code = "service_restore_pending";
		}
		else
		{
			code = (flag ? "services_restored" : "service_journal_failed");
		}
		return serviceSession.Result(success, code);
	}

	private ServiceSnapshot Query(string name)
	{
		ServicePolicy.RequireAllowed(name);
		ServiceSnapshot serviceSnapshot = _control.Query(name);
		if (serviceSnapshot == null || !string.Equals(serviceSnapshot.Name, name, StringComparison.OrdinalIgnoreCase) || (serviceSnapshot.Exists && string.IsNullOrEmpty(serviceSnapshot.Status)))
		{
			throw new ServiceControlException("service_query_invalid");
		}
		return serviceSnapshot;
	}

	private ServiceSnapshot WaitForProcessExitBeforeStart(string name)
	{
		long elapsedMilliseconds = _waiter.ElapsedMilliseconds;
		bool flag = false;
		while (true)
		{
			ServiceSnapshot serviceSnapshot = Query(name);
			if (!serviceSnapshot.Exists)
			{
				throw new ServiceControlException("restore_service_missing");
			}
			if (serviceSnapshot.Status == "Running" || serviceSnapshot.Status == "StartPending")
			{
				return serviceSnapshot;
			}
			if (serviceSnapshot.Status != "Stopped")
			{
				throw new ServiceControlException("restore_state_changed");
			}
			if (serviceSnapshot.StartMode != 2 && serviceSnapshot.StartMode != 3)
			{
				throw new ServiceControlException("restore_start_mode_changed");
			}
			bool flag2 = false;
			try
			{
				flag2 = _processProbe != null && _processProbe.IsProcessPresent(name);
			}
			catch (ServiceControlException)
			{
				throw;
			}
			catch
			{
				throw new ServiceControlException("service_process_query_failed");
			}
			if (!flag2)
			{
				if (flag)
				{
					Event(name, "restore_process_exit_confirmed");
					TrySave();
				}
				serviceSnapshot = Query(name);
				if (!serviceSnapshot.Exists)
				{
					throw new ServiceControlException("restore_service_missing");
				}
				if (serviceSnapshot.Status != "Stopped" && serviceSnapshot.Status != "Running" && serviceSnapshot.Status != "StartPending")
				{
					throw new ServiceControlException("restore_state_changed");
				}
				return serviceSnapshot;
			}
			if (!flag)
			{
				Event(name, "restore_waiting_for_process_exit");
				TrySave();
				flag = true;
			}
			if (_waiter.ElapsedMilliseconds - elapsedMilliseconds >= 30000)
			{
				break;
			}
			_waiter.Wait(100, CancellationToken.None);
		}
		throw new ServiceControlException("restore_process_exit_timeout");
	}

	private ServiceSnapshot WaitFor(string name, string expected, CancellationToken cancellationToken)
	{
		long elapsedMilliseconds = _waiter.ElapsedMilliseconds;
		while (true)
		{
			cancellationToken.ThrowIfCancellationRequested();
			ServiceSnapshot serviceSnapshot = Query(name);
			if (!serviceSnapshot.Exists)
			{
				throw new ServiceControlException("service_disappeared");
			}
			if (serviceSnapshot.Status == expected)
			{
				return serviceSnapshot;
			}
			if (_waiter.ElapsedMilliseconds - elapsedMilliseconds >= 30000)
			{
				break;
			}
			_waiter.Wait(100, cancellationToken);
		}
		throw new ServiceControlException((expected == "Stopped") ? "service_stop_timeout" : "service_start_timeout");
	}

	private void Save()
	{
		try
		{
			ServicePolicy.ValidateJournal(Journal);
			_store.Save(Journal);
		}
		catch (Exception)
		{
			throw new ServiceControlException("service_journal_failed");
		}
	}

	private bool TrySave()
	{
		try
		{
			Save();
			return true;
		}
		catch
		{
			Event("", "service_journal_failed");
			return false;
		}
	}

	private void Event(string name, string code, int native = 0)
	{
		if (Journal.Events.Count >= 256)
		{
			Journal.Events.RemoveAt(0);
		}
		Journal.Events.Add(new ServiceActionEvent
		{
			Name = name,
			Code = code,
			NativeError = native
		});
	}

	private ServiceOperationResult Result(bool success, string code)
	{
		return new ServiceOperationResult
		{
			Success = success,
			Code = code,
			Journal = Journal
		};
	}

	private static string Code(Exception ex)
	{
		string text;
		if (!(ex is OperationCanceledException))
		{
			text = (ex as ServiceControlException)?.Code;
			if (text == null)
			{
				return "service_operation_failed";
			}
		}
		else
		{
			text = "service_operation_cancelled";
		}
		return text;
	}

	private static int NativeError(Exception ex)
	{
		return (ex as ServiceControlException)?.NativeError ?? 0;
	}

	private static bool StopRequestWasRejected(ServiceControlException ex)
	{
		if (ex.Code == "service_manager_open_failed" || ex.Code == "service_stop_open_failed")
		{
			return true;
		}
		if (ex.NativeError != 5 && ex.NativeError != 6 && ex.NativeError != 87 && ex.NativeError != 1051 && ex.NativeError != 1052 && ex.NativeError != 1060 && ex.NativeError != 1061)
		{
			return ex.NativeError == 1062;
		}
		return true;
	}
}
