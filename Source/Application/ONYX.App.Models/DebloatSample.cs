using System;

namespace ONYX.App.Models;

public sealed class DebloatSample
{
	public DateTime WhenUtc { get; set; }

	public bool AtBoot { get; set; }

	public int Processes { get; set; }

	public long RamInUseBytes { get; set; }

	public int SysProcesses { get; set; }

	public long SysRamBytes { get; set; }
}
