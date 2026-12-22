using System;
using System.Collections.Generic;

namespace ONYX.App.Models;

public sealed class DebloatState
{
	public bool Merge { get; set; }

	public bool Services { get; set; }

	public bool KeepPrinter { get; set; }

	public bool KeepBluetooth { get; set; }

	public bool KeepXbox { get; set; }

	public bool KeepSearch { get; set; } = true;


	public bool KeepPrefetch { get; set; } = true;


	public bool Sleep { get; set; }

	public bool Chores { get; set; }

	public List<string> ThirdParty { get; set; } = new List<string>();


	public List<string> SleepApps { get; set; } = new List<string>();


	public List<string> SleepBlocked { get; set; } = new List<string>();


	public List<string> AppliedServices { get; set; } = new List<string>();


	public List<string> AppliedPolicies { get; set; } = new List<string>();


	public List<string> DisabledStartup { get; set; } = new List<string>();


	public DebloatSample? Before { get; set; }

	public DebloatSample? AfterBoot { get; set; }

	public DebloatSample? After { get; set; }

	public bool MergeLive { get; set; }

	public DateTime? MergeLiveBootUtc { get; set; }

	public DateTime? RebootPendingSinceBootUtc { get; set; }

	public DateTime? AppliedUtc { get; set; }
}
