using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Management;
using System.Runtime.InteropServices;
using System.ServiceProcess;
using Microsoft.Win32;
using Microsoft.Win32.SafeHandles;
using ONYX.Rgb;

namespace ONYX.NetworkHelper.Lighting.Host;

public sealed class RgbConflictCloseExecutor : IRgbConflictCloser
{
	private enum StopOutcome
	{
		Done,
		Skip,
		Deps
	}

	public const int CameBackWindowMs = 10000;

	public const int CameBackPollMs = 1000;

	public const int ServiceStopWaitSec = 5;

	public const int ServiceBudgetMs = 12000;

	private const uint ProcessTerminate = 1u;

	private const uint ProcessQueryLimitedInformation = 4096u;

	private const uint Synchronize = 1048576u;

	private static readonly string[] NeverTouchExact = new string[23]
	{
		"ArmourySwAgent", "DCv2", "Dragon Center", "MSI Center", "MSI.CentralServer", "MSI.TerminalServer", "MSI_Center_Service", "MSI_Central_Service", "MSI_Case_Service", "EasyTuneEngineService",
		"AorusLcdService", "iCUEUpdateService", "FlashBios", "amdvbflash", "amdvbflashWin", "amdvbflashV3", "BragiFwUpd", "CorsairFWUpd", "CorsairFwUpdMc", "CorsairAudioFWUpd",
		"CorsairCmaFwUpd", "XmcBootloader", "efm8load"
	};

	private readonly IRgbClock _clock;

	public RgbConflictCloseExecutor()
	{
		RgbHardwareGuard.OnConstruct("conflict-close");
		_clock = SystemRgbClock.Instance;
	}

	public RgbCloseResultDto Close(int closeId)
	{
		if (!TryResolve(closeId, out RgbCloseDef def))
		{
			throw new ArgumentOutOfRangeException("closeId", "rgb: close id not in the compiled table");
		}
		string folderPath = Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles);
		string folderPath2 = Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86);
		SortedSet<string> sortedSet = new SortedSet<string>(StringComparer.Ordinal);
		SortedSet<string> sortedSet2 = new SortedSet<string>(StringComparer.Ordinal);
		SortedSet<string> sortedSet3 = new SortedSet<string>(StringComparer.Ordinal);
		SortedSet<string> sortedSet4 = new SortedSet<string>(StringComparer.OrdinalIgnoreCase);
		string text = FirstRunning(def.FlashNames);
		if (text != null)
		{
			RgbLog.Info("conflict close id=" + closeId + " refused: flash tool running (" + text + ")");
			return new RgbCloseResultDto
			{
				Found = new List<string>(),
				Stopped = new List<string>(),
				Terminated = new List<string>(),
				CameBack = false,
				Refused = "flash"
			};
		}
		HashSet<int> serviceHosts = ServiceHostPids();
		if (def.ClientsFirst)
		{
			TerminateMatching(def, folderPath, folderPath2, serviceHosts, sortedSet, sortedSet3);
		}
		StopServices(def, folderPath, folderPath2, sortedSet, sortedSet2, sortedSet4);
		if (!def.ClientsFirst)
		{
			TerminateMatching(def, folderPath, folderPath2, ServiceHostPids(), sortedSet, sortedSet3);
		}
		bool cameBack = false;
		if (sortedSet2.Count > 0 || sortedSet3.Count > 0)
		{
			long num = _clock.NowMs + 10000;
			while (_clock.NowMs < num)
			{
				_clock.Sleep(1000);
				if (AnyBack(sortedSet4, sortedSet3, def))
				{
					cameBack = true;
					break;
				}
			}
		}
		RgbLog.Info("conflict close id=" + closeId + " found=[" + string.Join(",", sortedSet) + "] stopped=[" + string.Join(",", sortedSet2) + "] terminated=[" + string.Join(",", sortedSet3) + "] (fallback) came_back=" + cameBack);
		return new RgbCloseResultDto
		{
			Found = sortedSet.ToList(),
			Stopped = sortedSet2.ToList(),
			Terminated = sortedSet3.ToList(),
			CameBack = cameBack
		};
	}

	public static bool TryResolve(int closeId, out RgbCloseDef def)
	{
		def = null;
		if (!RgbConflictTable.CloseIds.Contains(closeId))
		{
			return false;
		}
		RgbCloseDef rgbCloseDef = RgbConflictTable.Close(closeId);
		if ((object)rgbCloseDef == null || rgbCloseDef.Id != closeId)
		{
			return false;
		}
		if (rgbCloseDef.Services.Any(IsNeverTouch) || rgbCloseDef.Processes.Any(IsNeverTouch))
		{
			return false;
		}
		def = rgbCloseDef;
		return true;
	}

	public static bool IsNeverTouch(string? name)
	{
		if (string.IsNullOrEmpty(name))
		{
			return false;
		}
		if (name.StartsWith("ArmouryCrate", StringComparison.OrdinalIgnoreCase))
		{
			return true;
		}
		string[] neverTouchExact = NeverTouchExact;
		for (int i = 0; i < neverTouchExact.Length; i++)
		{
			if (string.Equals(neverTouchExact[i], name, StringComparison.OrdinalIgnoreCase))
			{
				return true;
			}
		}
		return false;
	}

	public static string? MatchImageName(string? processName, IReadOnlyList<string> allowed)
	{
		if (string.IsNullOrEmpty(processName))
		{
			return null;
		}
		foreach (string item in allowed)
		{
			if (string.Equals(item, processName, StringComparison.OrdinalIgnoreCase))
			{
				return item;
			}
		}
		return null;
	}

	public static bool IsUnderProgramFiles(string? imagePath, string? programFiles, string? programFilesX86)
	{
		if (!IsPlainLocalPath(imagePath))
		{
			return false;
		}
		string[] array = new string[2] { programFiles, programFilesX86 };
		foreach (string text in array)
		{
			if (IsPlainLocalPath(text))
			{
				string text2 = text.TrimEnd('\\') + "\\";
				if (text2.Length > 3 && imagePath.Length > text2.Length && imagePath.StartsWith(text2, StringComparison.OrdinalIgnoreCase))
				{
					return true;
				}
			}
		}
		return false;
	}

	public static string? ParseServiceImage(string? imagePathValue)
	{
		if (string.IsNullOrWhiteSpace(imagePathValue) || imagePathValue.Length > 2048)
		{
			return null;
		}
		string text = imagePathValue.Trim();
		if (text.StartsWith("\\??\\", StringComparison.Ordinal))
		{
			text = text.Substring(4);
		}
		string text2;
		if (text.StartsWith('"'))
		{
			int num = text.IndexOf('"', 1);
			if (num <= 1)
			{
				return null;
			}
			text2 = text.Substring(1, num - 1);
		}
		else
		{
			int num2 = text.IndexOf(".exe", StringComparison.OrdinalIgnoreCase);
			if (num2 <= 0)
			{
				return null;
			}
			text2 = text.Substring(0, num2 + 4);
		}
		if (!text2.EndsWith(".exe", StringComparison.OrdinalIgnoreCase))
		{
			return null;
		}
		return text2;
	}

	public static bool ServiceImageAllowed(string? imagePathValue, RgbCloseDef def, string? programFiles, string? programFilesX86)
	{
		string text = ParseServiceImage(imagePathValue);
		if (text != null && IsUnderProgramFiles(text, programFiles, programFilesX86) && IsInVendorFolder(text, def.VendorFolder, programFiles, programFilesX86))
		{
			return MatchImageName(Path.GetFileNameWithoutExtension(text), def.AllowedServiceImages) != null;
		}
		return false;
	}

	internal static bool OpenRgbImageOwnerAllowed(string? serviceKey, string? imagePathValue, RgbCloseDef def, string? programFiles, string? programFilesX86)
	{
		if (def.Id == 8 && string.Equals(def.SourceId, "C8", StringComparison.Ordinal) && !string.IsNullOrWhiteSpace(serviceKey) && serviceKey.Length <= 256 && serviceKey.IndexOfAny(new char[5] { '\\', '/', '\r', '\n', '\0' }) < 0 && !IsNeverTouch(serviceKey) && ServiceImageAllowed(imagePathValue, def, programFiles, programFilesX86))
		{
			return string.Equals(Path.GetFileNameWithoutExtension(ParseServiceImage(imagePathValue)), "OpenRGB", StringComparison.OrdinalIgnoreCase);
		}
		return false;
	}

	internal static bool OpenRgbLiveServiceImageAllowed(string? serviceKey, string? configuredImage, string? liveImage, RgbCloseDef def, string? programFiles, string? programFilesX86)
	{
		if (OpenRgbImageOwnerAllowed(serviceKey, configuredImage, def, programFiles, programFilesX86))
		{
			return string.Equals(ParseServiceImage(configuredImage), liveImage, StringComparison.OrdinalIgnoreCase);
		}
		return false;
	}

	internal static void CompleteServiceStop(ServiceControllerStatus status, Action requestStop, Action waitForStopped)
	{
		switch (status)
		{
		case ServiceControllerStatus.Stopped:
			return;
		default:
			requestStop();
			break;
		case ServiceControllerStatus.StopPending:
			break;
		}
		waitForStopped();
	}

	internal static int RemainingServiceWaitMs(long elapsedMs)
	{
		return (int)Math.Max(0L, Math.Min(5000L, 12000 - Math.Max(0L, elapsedMs)));
	}

	public static bool IsInVendorFolder(string? imagePath, string? vendorFolder, string? programFiles, string? programFilesX86)
	{
		if (string.IsNullOrEmpty(vendorFolder))
		{
			return true;
		}
		if (!IsUnderProgramFiles(imagePath, programFiles, programFilesX86))
		{
			return false;
		}
		string[] array = new string[2] { programFiles, programFilesX86 };
		foreach (string text in array)
		{
			if (!IsPlainLocalPath(text))
			{
				continue;
			}
			string text2 = text.TrimEnd('\\') + "\\";
			if (text2.Length > 3 && imagePath.StartsWith(text2, StringComparison.OrdinalIgnoreCase))
			{
				string text3 = imagePath.Substring(text2.Length);
				int num = text3.IndexOf('\\');
				if (num > 0 && string.Equals(text3.Substring(0, num), vendorFolder, StringComparison.OrdinalIgnoreCase))
				{
					return true;
				}
			}
		}
		return false;
	}

	private static bool IsPlainLocalPath(string? p)
	{
		if (string.IsNullOrEmpty(p) || p.Length > 1024 || p.Length < 3)
		{
			return false;
		}
		char c = p[0];
		if (((c < 'A' || c > 'Z') && (c < 'a' || c > 'z')) || p[1] != ':' || p[2] != '\\')
		{
			return false;
		}
		if (p.IndexOf('/') >= 0 || p.IndexOf(':', 2) >= 0 || p.IndexOfAny(Path.GetInvalidPathChars()) >= 0 || p.IndexOf('*') >= 0 || p.IndexOf('?') >= 0)
		{
			return false;
		}
		string text = p.Substring(3).TrimEnd('\\');
		if (text.Length == 0)
		{
			return true;
		}
		string[] array = text.Split('\\');
		foreach (string text2 in array)
		{
			if (text2.Length == 0 || text2 == "." || text2 == "..")
			{
				return false;
			}
		}
		return true;
	}

	private void StopServices(RgbCloseDef def, string pf, string pf86, SortedSet<string> found, SortedSet<string> stopped, SortedSet<string> stoppedServiceKeys)
	{
		if (def.Services.Count == 0)
		{
			return;
		}
		long nowMs = _clock.NowMs;
		HashSet<string> hashSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		List<string> list = new List<string>();
		foreach (string service in def.Services)
		{
			if (_clock.NowMs - nowMs >= 12000)
			{
				RgbLog.Once("close-svc-budget:" + def.Id + ":" + service, "conflict close: service " + service + " left running (budget spent)");
			}
			else if (StopService(service, def, pf, pf86, found, stopped, stoppedServiceKeys, hashSet, nowMs) == StopOutcome.Deps)
			{
				list.Add(service);
			}
		}
		foreach (string item in list)
		{
			if (_clock.NowMs - nowMs >= 12000)
			{
				break;
			}
			hashSet.Remove(item);
			StopService(item, def, pf, pf86, found, stopped, stoppedServiceKeys, hashSet, nowMs, secondPass: true);
		}
		if (def.Id != 8 || _clock.NowMs - nowMs >= 12000)
		{
			return;
		}
		foreach (string item2 in OpenRgbImageOwnerKeys(def, pf, pf86, nowMs))
		{
			if (_clock.NowMs - nowMs >= 12000)
			{
				break;
			}
			StopService(item2, def, pf, pf86, found, stopped, stoppedServiceKeys, hashSet, nowMs, secondPass: false, "OpenRGB");
		}
	}

	private IReadOnlyList<string> OpenRgbImageOwnerKeys(RgbCloseDef def, string pf, string pf86, long startedAt)
	{
		SortedSet<string> sortedSet = new SortedSet<string>(StringComparer.OrdinalIgnoreCase);
		try
		{
			using ManagementObjectSearcher managementObjectSearcher = new ManagementObjectSearcher("SELECT Name, PathName, ProcessId FROM Win32_Service WHERE ProcessId <> 0");
			managementObjectSearcher.Options.Timeout = TimeSpan.FromSeconds(2.0);
			foreach (ManagementBaseObject item in managementObjectSearcher.Get())
			{
				using (item)
				{
					if (_clock.NowMs - startedAt >= 12000)
					{
						break;
					}
					if (!(item["Name"] is string text) || !(item["ProcessId"] is uint num) || num <= 4 || !OpenRgbImageOwnerAllowed(text, item["PathName"] as string, def, pf, pf86))
					{
						continue;
					}
					using (SafeProcessHandle safeProcessHandle = OpenProcess(4096u, inheritHandle: false, (int)num))
					{
						if (!safeProcessHandle.IsInvalid && OpenRgbLiveServiceImageAllowed(text, item["PathName"] as string, QueryImagePath(safeProcessHandle), def, pf, pf86))
						{
							sortedSet.Add(text);
						}
					}
					continue;
				}
			}
		}
		catch (Exception ex)
		{
			RgbLog.Once("close-c8-image-owners", "conflict close: OpenRGB image owner query failed " + ex.GetType().Name);
		}
		return sortedSet.ToArray();
	}

	private StopOutcome StopService(string name, RgbCloseDef def, string pf, string pf86, SortedSet<string> found, SortedSet<string> stopped, SortedSet<string> stoppedServiceKeys, HashSet<string> seenKeys, long startedAt, bool secondPass = false, string? canonicalName = null)
	{
		string text = canonicalName ?? name;
		try
		{
			ServiceController sc = new ServiceController(name);
			try
			{
				ServiceControllerStatus status;
				string serviceName;
				try
				{
					status = sc.Status;
					serviceName = sc.ServiceName;
				}
				catch (InvalidOperationException)
				{
					return StopOutcome.Skip;
				}
				if (!secondPass && !seenKeys.Add(serviceName))
				{
					return StopOutcome.Skip;
				}
				found.Add(text);
				if (status == ServiceControllerStatus.Stopped)
				{
					return StopOutcome.Skip;
				}
				string imagePathValue = ReadServiceImagePath(serviceName);
				if (IsNeverTouch(serviceName) || !ServiceImageAllowed(imagePathValue, def, pf, pf86) || (canonicalName != null && (!OpenRgbImageOwnerAllowed(serviceName, imagePathValue, def, pf, pf86) || (sc.ServiceType & ServiceType.Win32OwnProcess) == 0 || (sc.ServiceType & ServiceType.Win32ShareProcess) != 0)))
				{
					RgbLog.Once("close-svc-image:" + text, "conflict close: service " + text + " left running (image not the expected exe in the vendor folder)");
					return StopOutcome.Skip;
				}
				List<ServiceController> list = ((status == ServiceControllerStatus.StopPending) ? new List<ServiceController>() : sc.DependentServices.Where((ServiceController d) => d.Status != ServiceControllerStatus.Stopped).ToList());
				if (list.Count > 0)
				{
					bool flag = list.All((ServiceController d) => def.Services.Any((string s) => string.Equals(s, d.ServiceName, StringComparison.OrdinalIgnoreCase) || string.Equals(s, d.DisplayName, StringComparison.OrdinalIgnoreCase)));
					foreach (ServiceController item in list)
					{
						item.Dispose();
					}
					RgbLog.Once("close-svc-deps:" + text + (secondPass ? ":2" : ""), "conflict close: service " + text + " left running (has running dependents)");
					return (!flag || secondPass) ? StopOutcome.Skip : StopOutcome.Deps;
				}
				if (RemainingServiceWaitMs(_clock.NowMs - startedAt) == 0)
				{
					RgbLog.Once("close-svc-budget:" + def.Id + ":" + text, "conflict close: service " + text + " left running (budget spent)");
					return StopOutcome.Skip;
				}
				CompleteServiceStop(status, sc.Stop, () =>
				{
					int num = RemainingServiceWaitMs(_clock.NowMs - startedAt);
					if (num == 0)
					{
						throw new System.TimeoutException();
					}
					sc.WaitForStatus(ServiceControllerStatus.Stopped, TimeSpan.FromMilliseconds(num));
				});
				stopped.Add(text);
				stoppedServiceKeys.Add(serviceName);
				return StopOutcome.Done;
			}
			finally
			{
				if (sc != null)
				{
					((IDisposable)sc).Dispose();
				}
			}
		}
		catch (Exception ex2)
		{
			RgbLog.Once("close-svc-fault:" + text, "conflict close: service " + text + " stop failed " + ex2.GetType().Name);
			return StopOutcome.Skip;
		}
	}

	private static string? FirstRunning(IReadOnlyList<string> names)
	{
		if (names.Count == 0)
		{
			return null;
		}
		foreach (string name in names)
		{
			try
			{
				Process[] processesByName = Process.GetProcessesByName(name);
				bool flag = processesByName.Length != 0;
				Process[] array = processesByName;
				for (int i = 0; i < array.Length; i++)
				{
					array[i].Dispose();
				}
				if (flag)
				{
					return name;
				}
			}
			catch
			{
				return name;
			}
		}
		return null;
	}

	private static HashSet<int>? ServiceHostPids()
	{
		try
		{
			HashSet<int> hashSet = new HashSet<int>();
			using ManagementObjectSearcher managementObjectSearcher = new ManagementObjectSearcher("SELECT ProcessId FROM Win32_Service WHERE ProcessId <> 0");
			foreach (ManagementBaseObject item in managementObjectSearcher.Get())
			{
				using (item)
				{
					if (item["ProcessId"] is uint num && num != 0)
					{
						hashSet.Add((int)num);
					}
				}
			}
			return hashSet;
		}
		catch (Exception ex)
		{
			RgbLog.Once("close-svc-pids", "conflict close: service host list failed " + ex.GetType().Name + " (no process will be terminated)");
			return null;
		}
	}

	internal static string? ReadServiceImagePath(string serviceName)
	{
		try
		{
			using RegistryKey registryKey = Registry.LocalMachine.OpenSubKey("SYSTEM\\CurrentControlSet\\Services\\" + serviceName);
			return registryKey?.GetValue("ImagePath") as string;
		}
		catch
		{
			return null;
		}
	}

	private static void TerminateMatching(RgbCloseDef def, string pf, string pf86, HashSet<int>? serviceHosts, SortedSet<string> found, SortedSet<string> terminated)
	{
		Process[] processes;
		try
		{
			processes = Process.GetProcesses();
		}
		catch (Exception ex)
		{
			RgbLog.Once("close-proc-fault", "conflict close: process list failed " + ex.GetType().Name);
			return;
		}
		try
		{
			Process[] array = processes;
			foreach (Process process in array)
			{
				string processName;
				int id;
				try
				{
					processName = process.ProcessName;
					id = process.Id;
				}
				catch
				{
					continue;
				}
				string text = MatchImageName(processName, def.Processes);
				if (text != null && !IsNeverTouch(processName) && id != Environment.ProcessId && id > 4)
				{
					found.Add(text);
					if (serviceHosts == null || serviceHosts.Contains(id))
					{
						RgbLog.Once("close-proc-svchost:" + def.Id + ":" + text, "conflict close: " + text + " left running (hosts a service)");
					}
					else if (TryTerminate(id, def, pf, pf86))
					{
						terminated.Add(text);
					}
				}
			}
		}
		finally
		{
			Process[] array = processes;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].Dispose();
			}
		}
	}

	private static bool TryTerminate(int pid, RgbCloseDef def, string pf, string pf86)
	{
		using SafeProcessHandle safeProcessHandle = OpenProcess(1052673u, inheritHandle: false, pid);
		if (safeProcessHandle.IsInvalid)
		{
			return false;
		}
		string text = QueryImagePath(safeProcessHandle);
		if (text == null || !IsUnderProgramFiles(text, pf, pf86) || !IsInVendorFolder(text, def.VendorFolder, pf, pf86) || !text.EndsWith(".exe", StringComparison.OrdinalIgnoreCase) || MatchImageName(Path.GetFileNameWithoutExtension(text), def.Processes) == null)
		{
			RgbLog.Once("close-proc-path:" + def.Id + ":" + pid, "conflict close: process left running (image not in the expected folder)");
			return false;
		}
		if (!TerminateProcess(safeProcessHandle, 1u))
		{
			RgbLog.Once("close-proc-term:" + def.Id, "conflict close: terminate failed " + Marshal.GetLastWin32Error());
			return false;
		}
		WaitForSingleObject(safeProcessHandle, 3000u);
		return true;
	}

	private static string? QueryImagePath(SafeProcessHandle h)
	{
		char[] array = new char[1024];
		uint size = (uint)array.Length;
		if (!QueryFullProcessImageNameW(h, 0u, array, ref size) || size == 0 || size >= array.Length)
		{
			return null;
		}
		return new string(array, 0, (int)size);
	}

	private static bool AnyBack(SortedSet<string> stoppedServices, SortedSet<string> terminatedProcesses, RgbCloseDef def)
	{
		foreach (string stoppedService in stoppedServices)
		{
			try
			{
				using ServiceController serviceController = new ServiceController(stoppedService);
				if (RgbConflictSourceWin32.ServiceMayOwnLighting(serviceController.Status))
				{
					return true;
				}
			}
			catch
			{
			}
		}
		if (terminatedProcesses.Count == 0)
		{
			return false;
		}
		Process[] processes;
		try
		{
			processes = Process.GetProcesses();
		}
		catch
		{
			return false;
		}
		try
		{
			Process[] array = processes;
			foreach (Process process in array)
			{
				try
				{
					string text = MatchImageName(process.ProcessName, def.Processes);
					if (text != null && terminatedProcesses.Contains(text))
					{
						return true;
					}
				}
				catch
				{
				}
			}
		}
		finally
		{
			Process[] array = processes;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].Dispose();
			}
		}
		return false;
	}

	[DllImport("kernel32.dll", SetLastError = true)]
	private static extern SafeProcessHandle OpenProcess(uint desiredAccess, bool inheritHandle, int processId);

	[DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	[return: MarshalAs(UnmanagedType.Bool)]
	private static extern bool QueryFullProcessImageNameW(SafeProcessHandle process, uint flags, [Out] char[] exeName, ref uint size);

	[DllImport("kernel32.dll", SetLastError = true)]
	[return: MarshalAs(UnmanagedType.Bool)]
	private static extern bool TerminateProcess(SafeProcessHandle process, uint exitCode);

	[DllImport("kernel32.dll", SetLastError = true)]
	private static extern uint WaitForSingleObject(SafeProcessHandle handle, uint milliseconds);
}
