using System;
using System.Linq;

namespace ONYX.HydroShift2LcdLab;

public static class ServicePolicy
{
	public const string JournalSchema = "onyx-h2-service-session-v1";

	public static string[] Names => new string[3] { "LConnectServiceWatcher", "LConnectService", "SignalRgb.Service" };

	public static bool IsAllowed(string name)
	{
		return Names.Contains(name, StringComparer.OrdinalIgnoreCase);
	}

	public static void RequireAllowed(string name)
	{
		if (!IsAllowed(name))
		{
			throw new ServiceControlException("service_not_allowed");
		}
	}

	public static string ProcessNameForService(string name)
	{
		RequireAllowed(name);
		if (string.Equals(name, "LConnectServiceWatcher", StringComparison.OrdinalIgnoreCase))
		{
			return "L-Connect-Service-Watcher";
		}
		if (string.Equals(name, "LConnectService", StringComparison.OrdinalIgnoreCase))
		{
			return "L-Connect-Service";
		}
		return "SignalRgbService";
	}

	public static void ValidateJournal(ServiceJournal journal)
	{
		if (journal == null || journal.Schema != "onyx-h2-service-session-v1" || !Guid.TryParseExact(journal.SessionId, "N", out var result) || result == Guid.Empty || journal.Entries == null || journal.Events == null || journal.Events.Count > 256 || !new string[8] { "New", "Prepared", "Stopping", "Stopped", "Restoring", "Restored", "RestorePending", "Failed" }.Contains(journal.Phase))
		{
			throw new ServiceControlException("journal_invalid");
		}
		if (journal.Entries.Count != 0 && journal.Entries.Count != Names.Length)
		{
			throw new ServiceControlException("journal_invalid");
		}
		for (int i = 0; i < journal.Entries.Count; i++)
		{
			ServiceJournalEntry serviceJournalEntry = journal.Entries[i];
			if (serviceJournalEntry == null || serviceJournalEntry.Name != Names[i] || !new string[3] { "Running", "Stopped", "Absent" }.Contains(serviceJournalEntry.OriginalStatus) || (serviceJournalEntry.OriginalStatus != "Running" && (serviceJournalEntry.StopIntent || serviceJournalEntry.StopConfirmed || serviceJournalEntry.Restored)) || ((serviceJournalEntry.StopConfirmed || serviceJournalEntry.Restored) && !serviceJournalEntry.StopIntent))
			{
				throw new ServiceControlException("journal_invalid");
			}
		}
		if (journal.Entries.Count == 0 && journal.Phase != "New")
		{
			throw new ServiceControlException("journal_invalid");
		}
	}
}
