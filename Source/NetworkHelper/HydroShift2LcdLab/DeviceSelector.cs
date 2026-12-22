using System;
using System.Collections.Generic;
using System.Linq;

namespace ONYX.HydroShift2LcdLab;

public static class DeviceSelector
{
	public static CandidateDevice Select(InventoryReport report, string exactSelector = null)
	{
		if (report == null)
		{
			throw new ArgumentNullException("report");
		}
		if (!report.DiscoveryComplete)
		{
			throw new LabTransportException("inventory_incomplete", "PnP discovery was incomplete. Resolve inventory warnings before opening a device.");
		}
		List<CandidateDevice> list = report.Candidates.Where((CandidateDevice x) => !x.DiagnosticOnly && x.Identity == "1CBE:A021").ToList();
		if (!string.IsNullOrEmpty(exactSelector))
		{
			list = list.Where((CandidateDevice x) => string.Equals(x.Selector, exactSelector, StringComparison.OrdinalIgnoreCase)).ToList();
		}
		if (list.Count == 0)
		{
			throw new LabTransportException("lcd_absent", "No present 1CBE:A021 LCD matches the selected fingerprint. Desktop-mode 1A86:AD20 is diagnostic only.");
		}
		if (list.Count != 1)
		{
			throw new LabTransportException("device_ambiguous", "More than one LCD matches. Select one exact physical-device fingerprint.");
		}
		CandidateDevice candidateDevice = list[0];
		if (!candidateDevice.CanOpenWinUsb || candidateDevice.EligibleWinUsbPathCount != 1)
		{
			throw new LabTransportException("driver_or_interface_unavailable", "Selected LCD has no unique interface-0 WinUSB path. Keep the installed driver unchanged and inspect the inventory.");
		}
		return candidateDevice;
	}

	public static void RequireNoWriters(InventoryReport report)
	{
		if (report == null)
		{
			throw new ArgumentNullException("report");
		}
		if (!report.ConflictScanComplete)
		{
			throw new LabTransportException("writer_inventory_incomplete", "Running-process/service inventory was incomplete; upload is blocked.");
		}
		string[] array = (from x in report.Processes
			where x.BlocksUpload
			select x.Name).Concat(from x in report.Services
			where x.BlocksUpload
			select x.Name).Distinct().ToArray();
		if (array.Length != 0)
		{
			throw new LabTransportException("writer_running", "Upload blocked by running writers: " + string.Join(", ", array) + ". Arrange independent pump and fan control, close conflicting applications and use the consented service preparation before rescanning. No image is sent while writers remain.");
		}
	}
}
