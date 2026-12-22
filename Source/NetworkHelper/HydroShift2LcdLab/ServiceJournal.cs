using System;
using System.Collections.Generic;
using System.Linq;

namespace ONYX.HydroShift2LcdLab;

public sealed class ServiceJournal
{
	public const int MaximumEvents = 256;

	public string Schema { get; set; } = "onyx-h2-service-session-v1";

	public string SessionId { get; set; } = Guid.NewGuid().ToString("N");

	public string Phase { get; set; } = "New";

	public List<ServiceJournalEntry> Entries { get; set; } = new List<ServiceJournalEntry>();

	public List<ServiceActionEvent> Events { get; set; } = new List<ServiceActionEvent>();

	public bool PendingRecovery
	{
		get
		{
			if (Entries != null)
			{
				return Entries.Any((ServiceJournalEntry x) => x != null && x.OriginalStatus == "Running" && x.StopIntent && !x.Restored);
			}
			return false;
		}
	}
}
