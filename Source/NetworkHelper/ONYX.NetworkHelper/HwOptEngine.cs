using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;
using System.ServiceProcess;
using Microsoft.Win32;

namespace ONYX.NetworkHelper;

[SupportedOSPlatform("windows")]
public static class HwOptEngine
{
	internal interface IServiceControl : IDisposable
	{
		ServiceControllerStatus Status { get; }

		void Stop();

		void Start();

		void Refresh();

		void WaitForStatus(ServiceControllerStatus status, TimeSpan timeout);
	}

	private sealed class WindowsServiceControl(string name) : IServiceControl, IDisposable
	{
		private readonly ServiceController _controller = new ServiceController(name);

		public ServiceControllerStatus Status => _controller.Status;

		public void Stop()
		{
			_controller.Stop();
		}

		public void Start()
		{
			_controller.Start();
		}

		public void Refresh()
		{
			_controller.Refresh();
		}

		public void WaitForStatus(ServiceControllerStatus status, TimeSpan timeout)
		{
			_controller.WaitForStatus(status, timeout);
		}

		public void Dispose()
		{
			_controller.Dispose();
		}
	}

	private struct LUID
	{
		public uint LowPart;

		public int HighPart;
	}

	private struct TOKEN_PRIVILEGES
	{
		public int PrivilegeCount;

		public LUID Luid;

		public uint Attributes;
	}

	private const string MmProfileKey = "SOFTWARE\\Microsoft\\Windows NT\\CurrentVersion\\Multimedia\\SystemProfile";

	private const int ServiceWaitSeconds = 1;

	private static readonly object ServiceGate = new object();

	private const int SystemMemoryListInformation = 80;

	private const int MemoryFlushModifiedList = 3;

	private const int MemoryPurgeStandbyList = 4;

	private const int MemoryPurgeLowPriorityStandbyList = 5;

	internal const string SeProfileSingleProcessPrivilege = "SeProfileSingleProcessPrivilege";

	private const uint TOKEN_ADJUST_PRIVILEGES = 32u;

	private const uint TOKEN_QUERY = 8u;

	private const uint SE_PRIVILEGE_ENABLED = 2u;

	public static List<string> StopServices(IEnumerable<string> names, out int rejected)
	{
		int pending;
		return StopServices(names, out rejected, out pending);
	}

	public static List<string> StopServices(IEnumerable<string> names, out int rejected, out int pending)
	{
		lock (ServiceGate)
		{
			return StopServicesCore(names, out rejected, out pending);
		}
	}

	internal static List<string> StopServicesCore(IEnumerable<string> names, out int rejected, out int pending, Func<string, IServiceControl>? open = null, Func<IReadOnlyList<string>>? outstanding = null, Action<IEnumerable<string>>? record = null)
	{
		if (open == null)
		{
			open = (string name) => new WindowsServiceControl(name);
		}
		if (outstanding == null)
		{
			outstanding = SysServiceBackup.Outstanding;
		}
		if (record == null)
		{
			record = SysServiceBackup.MarkStopped;
		}
		List<string> list = new List<string>();
		rejected = 0;
		pending = 0;
		IReadOnlyList<string> source = outstanding();
		Stopwatch batch = Stopwatch.StartNew();
		foreach (string item in names.Distinct(StringComparer.OrdinalIgnoreCase))
		{
			string text = (item ?? string.Empty).Trim();
			if (!HelperProtocol.IsStoppableService(text))
			{
				rejected++;
				HelperLog.Warn("hwopt: service '" + text + "' rejected (not whitelisted)");
				continue;
			}
			bool flag = false;
			try
			{
				using IServiceControl serviceControl = open(text);
				ServiceControllerStatus status = serviceControl.Status;
				if (status != ServiceControllerStatus.Running)
				{
					if (source.Contains(text, StringComparer.OrdinalIgnoreCase))
					{
						list.Add(text);
						if (status != ServiceControllerStatus.Stopped)
						{
							pending++;
						}
					}
					continue;
				}
				Stopwatch stopwatch = Stopwatch.StartNew();
				record(new string[1] { text });
				flag = true;
				serviceControl.Stop();
				try
				{
					serviceControl.WaitForStatus(ServiceControllerStatus.Stopped, WaitBudget(batch, 1000));
				}
				catch (System.ServiceProcess.TimeoutException)
				{
				}
				serviceControl.Refresh();
				ServiceControllerStatus status2 = serviceControl.Status;
				list.Add(text);
				if (status2 != ServiceControllerStatus.Stopped)
				{
					pending++;
				}
				HelperLog.Info($"hwopt: service '{text}' stop before={status} after={status2} confirmed={status2 == ServiceControllerStatus.Stopped} elapsed_ms={stopwatch.ElapsedMilliseconds} recovery_owned=true");
			}
			catch (InvalidOperationException ex2)
			{
				if (flag)
				{
					list.Add(text);
					pending++;
				}
				int? num = (ex2.InnerException as Win32Exception)?.NativeErrorCode;
				if (num != 1060)
				{
					rejected++;
				}
				HelperLog.Warn($"hwopt: stop service '{text}' failed win32={num} error={ex2.Message}");
			}
			catch (Exception ex3)
			{
				if (flag)
				{
					list.Add(text);
					pending++;
				}
				rejected++;
				HelperLog.Warn($"hwopt: stop service '{text}' failed: {ex3.GetType().Name} {ex3.Message}");
			}
		}
		if (list.Count > 0)
		{
			record(list);
		}
		return list;
	}

	public static int StartServices(IEnumerable<string> names, out int rejected)
	{
		lock (ServiceGate)
		{
			return StartServicesCore(names, out rejected);
		}
	}

	internal static int StartServicesCore(IEnumerable<string> names, out int rejected, Func<string, IServiceControl>? open = null, Func<IReadOnlyList<string>>? outstanding = null, Action<IEnumerable<string>>? settle = null)
	{
		if (open == null)
		{
			open = (string name) => new WindowsServiceControl(name);
		}
		if (outstanding == null)
		{
			outstanding = SysServiceBackup.Outstanding;
		}
		if (settle == null)
		{
			settle = SysServiceBackup.MarkStarted;
		}
		int num = 0;
		rejected = 0;
		List<string> list = new List<string>();
		IReadOnlyList<string> source = outstanding();
		Stopwatch batch = Stopwatch.StartNew();
		foreach (string item in names.Distinct(StringComparer.OrdinalIgnoreCase))
		{
			string text = (item ?? string.Empty).Trim();
			if (!HelperProtocol.IsStoppableService(text))
			{
				rejected++;
				continue;
			}
			try
			{
				if (!source.Contains(text, StringComparer.OrdinalIgnoreCase))
				{
					continue;
				}
				using IServiceControl serviceControl = open(text);
				if (serviceControl.Status == ServiceControllerStatus.StopPending)
				{
					try
					{
						serviceControl.WaitForStatus(ServiceControllerStatus.Stopped, WaitBudget(batch, 1000));
					}
					catch (System.ServiceProcess.TimeoutException)
					{
					}
					serviceControl.Refresh();
				}
				if (serviceControl.Status != ServiceControllerStatus.Stopped)
				{
					goto IL_01ba;
				}
				serviceControl.Start();
				try
				{
					serviceControl.WaitForStatus(ServiceControllerStatus.Running, WaitBudget(batch, 2000));
				}
				catch (System.ServiceProcess.TimeoutException)
				{
				}
				serviceControl.Refresh();
				if (serviceControl.Status != ServiceControllerStatus.Running)
				{
					rejected++;
					HelperLog.Warn($"hwopt: service '{text}' start unconfirmed after={serviceControl.Status} recovery_owned=true");
					continue;
				}
				num++;
				HelperLog.Info("hwopt: service '" + text + "' started");
				goto IL_01ba;
				IL_01ba:
				if (serviceControl.Status == ServiceControllerStatus.Running)
				{
					list.Add(text);
					continue;
				}
				rejected++;
				HelperLog.Warn($"hwopt: restore service '{text}' pending status={serviceControl.Status}; keeping recovery ledger");
			}
			catch (InvalidOperationException ex3)
			{
				int? num2 = (ex3.InnerException as Win32Exception)?.NativeErrorCode;
				if (num2 == 1060)
				{
					list.Add(text);
					continue;
				}
				rejected++;
				HelperLog.Warn($"hwopt: restore service '{text}' failed win32={num2}; keeping recovery ledger");
			}
			catch (Exception ex4)
			{
				rejected++;
				HelperLog.Warn($"hwopt: start service '{text}' failed: {ex4.GetType().Name} {ex4.Message}");
			}
		}
		if (list.Count > 0)
		{
			settle(list);
		}
		return num;
	}

	private static TimeSpan WaitBudget(Stopwatch batch, int perServiceMs)
	{
		return TimeSpan.FromMilliseconds(Math.Min(perServiceMs, Math.Max(0L, 2000 - batch.ElapsedMilliseconds)));
	}

	[DllImport("ntdll.dll")]
	private static extern int NtSetSystemInformation(int infoClass, ref int info, int length);

	[DllImport("advapi32.dll", SetLastError = true)]
	private static extern bool OpenProcessToken(nint processHandle, uint desiredAccess, out nint tokenHandle);

	[DllImport("advapi32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	private static extern bool LookupPrivilegeValue(string? systemName, string name, out LUID luid);

	[DllImport("advapi32.dll", SetLastError = true)]
	private static extern bool AdjustTokenPrivileges(nint tokenHandle, bool disableAll, ref TOKEN_PRIVILEGES newState, int bufferLength, nint previousState, nint returnLength);

	[DllImport("kernel32.dll")]
	private static extern nint GetCurrentProcess();

	[DllImport("kernel32.dll", SetLastError = true)]
	private static extern bool CloseHandle(nint handle);

	public static bool PurgeStandbyList(out string error)
	{
		return SetMemoryList(4, "standby list purged", out error);
	}

	public static bool PurgeLowPriorityStandbyList(out string error)
	{
		return SetMemoryList(5, "low-priority standby list purged", out error);
	}

	public static bool FlushModifiedList(out string error)
	{
		return SetMemoryList(3, "modified list flushed", out error);
	}

	private static bool SetMemoryList(int command, string what, out string error)
	{
		error = string.Empty;
		try
		{
			if (command != 3 && !EnablePrivilege("SeProfileSingleProcessPrivilege"))
			{
				error = "privilege_denied";
				return false;
			}
			int info = command;
			int num = NtSetSystemInformation(80, ref info, 4);
			if (num != 0)
			{
				error = $"nt_status_0x{num:X8}";
				HelperLog.Warn($"hwopt: memory list command {command} failed {error}");
				return false;
			}
			HelperLog.Info("hwopt: " + what);
			return true;
		}
		catch (Exception ex)
		{
			error = ex.GetType().Name;
			HelperLog.Error($"hwopt: memory list command {command} exception", ex);
			return false;
		}
	}

	internal static bool EnablePrivilege(string privilege)
	{
		nint tokenHandle = IntPtr.Zero;
		try
		{
			if (!OpenProcessToken(GetCurrentProcess(), 40u, out tokenHandle))
			{
				return false;
			}
			if (!LookupPrivilegeValue(null, privilege, out var luid))
			{
				return false;
			}
			TOKEN_PRIVILEGES newState = new TOKEN_PRIVILEGES
			{
				PrivilegeCount = 1,
				Luid = luid,
				Attributes = 2u
			};
			return AdjustTokenPrivileges(tokenHandle, disableAll: false, ref newState, 0, IntPtr.Zero, IntPtr.Zero) && Marshal.GetLastWin32Error() == 0;
		}
		finally
		{
			if (tokenHandle != IntPtr.Zero)
			{
				CloseHandle(tokenHandle);
			}
		}
	}

	public static (bool Ok, int? PrevSysResp, int? PrevNetThrottle, string Error) MmSet()
	{
		try
		{
			using RegistryKey registryKey = Registry.LocalMachine.CreateSubKey("SOFTWARE\\Microsoft\\Windows NT\\CurrentVersion\\Multimedia\\SystemProfile");
			int? item = registryKey.GetValue("SystemResponsiveness") as int?;
			int? item2 = registryKey.GetValue("NetworkThrottlingIndex") as int?;
			registryKey.SetValue("SystemResponsiveness", 0, RegistryValueKind.DWord);
			registryKey.SetValue("NetworkThrottlingIndex", -1, RegistryValueKind.DWord);
			HelperLog.Info("hwopt: multimedia profile applied");
			return (Ok: true, PrevSysResp: item, PrevNetThrottle: item2, Error: string.Empty);
		}
		catch (Exception ex)
		{
			HelperLog.Error("hwopt: mm set failed", ex);
			return (Ok: false, PrevSysResp: null, PrevNetThrottle: null, Error: ex.GetType().Name);
		}
	}

	public static bool MmRestore(int? prevSysResp, int? prevNetThrottle, out string error)
	{
		error = string.Empty;
		try
		{
			using RegistryKey key = Registry.LocalMachine.CreateSubKey("SOFTWARE\\Microsoft\\Windows NT\\CurrentVersion\\Multimedia\\SystemProfile");
			RestoreDword(key, "SystemResponsiveness", prevSysResp);
			RestoreDword(key, "NetworkThrottlingIndex", prevNetThrottle);
			HelperLog.Info("hwopt: multimedia profile restored");
			return true;
		}
		catch (Exception ex)
		{
			error = ex.GetType().Name;
			HelperLog.Error("hwopt: mm restore failed", ex);
			return false;
		}
	}

	private static void RestoreDword(RegistryKey key, string name, int? previous)
	{
		if (previous.HasValue)
		{
			int valueOrDefault = previous.GetValueOrDefault();
			key.SetValue(name, valueOrDefault, RegistryValueKind.DWord);
		}
		else
		{
			key.DeleteValue(name, throwOnMissingValue: false);
		}
	}
}
