using System;
using System.IO;
using System.Linq;
using Microsoft.Win32;
using ONYX.HydroShift2LcdLab;
using ONYX.App;

namespace ONYX.NetworkHelper.Lighting.Transports;

internal static class HydroShift2HostInventory
{
	internal static void ClassifyOwnInstallation(InventoryReport report)
	{
		if (!report.Candidates.Any((CandidateDevice c) => c.Identity == "1CBE:A021" && !c.DiagnosticOnly))
		{
			return;
		}
		string processPath = Environment.ProcessPath;
		if (processPath == null || !string.Equals(Path.GetFileName(processPath), "ONYX.NetworkHelper.exe", StringComparison.OrdinalIgnoreCase))
		{
			return;
		}
		string text = Directory.GetParent(Path.GetDirectoryName(processPath))?.FullName;
		if (text == null)
		{
			return;
		}
		string b = Path.Combine(text, "ONYX.exe");
		foreach (ProcessRecord item in report.Processes.Where((ProcessRecord p) => p.BlocksUpload))
		{
			using NativeProcessImageSession nativeProcessImageSession = new NativeProcessImageSession(item.Id);
			ProcessImageSnapshot processImageSnapshot = nativeProcessImageSession.Read();
			ProcessImageSnapshot processImageSnapshot2 = nativeProcessImageSession.Read();
			if (processImageSnapshot.Available && processImageSnapshot2.Available && processImageSnapshot.CreationTime == item.CreationTime && processImageSnapshot2.CreationTime == processImageSnapshot.CreationTime && processImageSnapshot.Path == processImageSnapshot2.Path && (string.Equals(Path.GetFullPath(processImageSnapshot.Path), b, StringComparison.OrdinalIgnoreCase) || HydroShift2Worker.IsParent(processImageSnapshot, processPath)))
			{
				item.BlocksUpload = false;
				item.ConflictReason = "own_app_no_a021_writer";
			}
		}
		string serviceName = InstallationIdentity.Current.ServiceName;
		foreach (ServiceRecord item2 in report.Services.Where((ServiceRecord s) => s.Name == serviceName))
		{
			using RegistryKey registryKey = Registry.LocalMachine.OpenSubKey("SYSTEM\\CurrentControlSet\\Services\\" + serviceName);
			if (string.Equals(InventoryScanner.ServiceExecutable((registryKey?.GetValue("ImagePath") as string) ?? ""), processPath, StringComparison.OrdinalIgnoreCase))
			{
				item2.BlocksUpload = false;
				item2.ConflictReason = "own_helper_no_a021_rgb_driver";
			}
		}
	}
}
