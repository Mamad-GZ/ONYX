using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using ONYX.Rgb;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services.Lighting.AuraDram;

internal static class AuraDramEnvironment
{
	private struct ServiceStatus
	{
		internal uint Type;

		internal uint State;

		internal uint Accepted;

		internal uint Win32Exit;

		internal uint ServiceExit;

		internal uint CheckPoint;

		internal uint WaitHint;

		internal uint ProcessId;

		internal uint Flags;
	}

	private struct ServiceConfig
	{
		internal uint Type;

		internal uint Start;

		internal uint Error;

		internal nint Binary;

		internal nint Group;

		internal uint Tag;

		internal nint Dependencies;

		internal nint Account;

		internal nint Display;
	}

	internal static RgbConflictSourceDef[] RamOwners()
	{
		return RgbConflictTable.Sources.Where((RgbConflictSourceDef s) => s.Id != _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.hd() && s.Id != _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.hD() && (s.Families.Count == 0 || s.Families.Any(RgbRamRoute.IsRamFamily))).ToArray();
	}

	internal static AuraDramEnvironmentState Probe()
	{
		RgbHardwareGuard.OnConstruct(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EzF());
		try
		{
			string fileName;
			try
			{
				fileName = AuraSdkImage.Resolve();
			}
			catch (FileNotFoundException)
			{
				return new AuraDramEnvironmentState(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ezf(), null, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			}
			string text = FileVersionInfo.GetVersionInfo(fileName).FileVersion ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CP();
			nint num = OpenSCManager(null, null, 1u);
			if (num == IntPtr.Zero)
			{
				return new AuraDramEnvironmentState(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EzG(), null, text, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			}
			uint processId;
			string item;
			try
			{
				nint num2 = OpenService(num, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.he(), 5u);
				if (num2 == IntPtr.Zero)
				{
					return new AuraDramEnvironmentState(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ezg(), null, text, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
				}
				try
				{
					if (!QueryServiceStatusEx(num2, 0, out var status, Marshal.SizeOf<ServiceStatus>(), out var needed))
					{
						return new AuraDramEnvironmentState(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EzG(), null, text, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
					}
					if (status.State != 4 || status.ProcessId == 0)
					{
						return new AuraDramEnvironmentState(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EzH(), null, text, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
					}
					processId = status.ProcessId;
					(string, long, int) tuple = ImagePath(processId);
					string configured = ConfiguredImage(num2);
					if (!QueryServiceStatusEx(num2, 0, out var status2, Marshal.SizeOf<ServiceStatus>(), out needed))
					{
						return new AuraDramEnvironmentState(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EzG(), null, text, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
					}
					(string, string) tuple2 = ServiceIdentity(processId, status2.State, status2.ProcessId, tuple.Item1, tuple.Item2, tuple.Item3, configured);
					if (tuple2.Item1 != null)
					{
						return new AuraDramEnvironmentState(tuple2.Item1, null, text, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
					}
					item = tuple2.Item2;
				}
				finally
				{
					CloseServiceHandle(num2);
				}
			}
			finally
			{
				CloseServiceHandle(num);
			}
			HashSet<string> hashSet = new HashSet<string>(RamOwners().SelectMany((RgbConflictSourceDef s) => s.Processes), StringComparer.OrdinalIgnoreCase)
			{
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.daT(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ezh(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EzI(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ezi(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EzJ()
			};
			Process[] processes = Process.GetProcesses();
			try
			{
				Process[] array = processes;
				foreach (Process process in array)
				{
					string processName = process.ProcessName;
					if (hashSet.Contains(processName) || (processName.Equals(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.he(), StringComparison.OrdinalIgnoreCase) && process.Id != processId))
					{
						return new AuraDramEnvironmentState(null, processName, text, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
					}
				}
			}
			finally
			{
				Process[] array2 = processes;
				for (int j = 0; j < array2.Length; j++)
				{
					array2[j].Dispose();
				}
			}
			nint ownerScm = OpenSCManager(null, null, 1u);
			if (ownerScm == IntPtr.Zero)
			{
				return new AuraDramEnvironmentState(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ezj(), null, text, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			}
			try
			{
				AuraDramEnvironmentState auraDramEnvironmentState = ProbeOwnerServices(delegate(string name)
				{
					nint num3 = OpenService(ownerScm, name, 4u);
					if (num3 == IntPtr.Zero)
					{
						return (State: 0u, Error: Marshal.GetLastWin32Error());
					}
					try
					{
						ServiceStatus status3;
						int needed2;
						return QueryServiceStatusEx(num3, 0, out status3, Marshal.SizeOf<ServiceStatus>(), out needed2) ? (State: status3.State, Error: 0) : (State: 0u, Error: Marshal.GetLastWin32Error());
					}
					finally
					{
						CloseServiceHandle(num3);
					}
				}, delegate(string display)
				{
					StringBuilder stringBuilder = new StringBuilder(1024);
					int length = stringBuilder.Capacity;
					return GetServiceKeyName(ownerScm, display, stringBuilder, ref length) ? (Key: stringBuilder.ToString(), Error: 0) : (Key: null, Error: Marshal.GetLastWin32Error());
				}, text);
				if ((object)auraDramEnvironmentState != null)
				{
					return auraDramEnvironmentState;
				}
			}
			finally
			{
				CloseServiceHandle(ownerScm);
			}
			return new AuraDramEnvironmentState(null, null, text, item);
		}
		catch (Exception ex2)
		{
			return new AuraDramEnvironmentState(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EzK() + ex2.GetType().Name, null, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		}
	}

	internal static AuraDramEnvironmentState? ProbeOwnerServices(Func<string, (uint State, int Error)> query, Func<string, (string? Key, int Error)> resolveDisplay, string version = "")
	{
		RgbConflictSourceDef[] array = RamOwners();
		foreach (RgbConflictSourceDef rgbConflictSourceDef in array)
		{
			foreach (string service in rgbConflictSourceDef.Services)
			{
				(uint, int) tuple = query(service);
				if (tuple.Item2 == 1060)
				{
					(string, int) tuple2 = resolveDisplay(service);
					if (tuple2.Item2 == 1060)
					{
						continue;
					}
					if (tuple2.Item2 != 0 || string.IsNullOrWhiteSpace(tuple2.Item1))
					{
						return new AuraDramEnvironmentState(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ezj(), null, version, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
					}
					tuple = query(tuple2.Item1);
					if (tuple.Item2 == 1060)
					{
						continue;
					}
				}
				if (tuple.Item2 != 0)
				{
					return new AuraDramEnvironmentState(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ezj(), null, version, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
				}
				if (tuple.Item1 != 1)
				{
					return new AuraDramEnvironmentState(null, rgbConflictSourceDef.BannerName, version, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
				}
			}
		}
		return null;
	}

	internal static (string? Error, string Identity) ServiceIdentity(uint beforePid, uint afterState, uint afterPid, string image, long created, int imageError, string? configured, IEnumerable<string>? roots = null)
	{
		if (beforePid == 0 || afterState != 4 || afterPid != beforePid)
		{
			return (Error: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ezk(), Identity: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		}
		if (roots == null)
		{
			roots = new string[2]
			{
				Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86),
				Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles)
			};
		}
		string[] approved = (from p in roots
			where !string.IsNullOrWhiteSpace(p)
			select Path.Combine(p, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.he(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fKm())).ToArray();
		switch (imageError)
		{
		case 0:
			if (!Allowed(image) || created <= 0)
			{
				return (Error: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EzL(), Identity: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			}
			return (Error: null, Identity: beforePid + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CU() + created);
		case 5:
		{
			if (image.Length > 0)
			{
				break;
			}
			string text = (configured ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()).Trim();
			if (text.Length >= 2 && text[0] == '"')
			{
				string text2 = text;
				if (text2[text2.Length - 1] == '"')
				{
					string text3 = text;
					text = text3.Substring(1, text3.Length - 1 - 1);
					if (!Allowed(text))
					{
						return (Error: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EzM(), Identity: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
					}
					return (Error: null, Identity: beforePid + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ezm() + text.ToUpperInvariant());
				}
			}
			return (Error: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EzM(), Identity: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		}
		}
		return (Error: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ezl() + imageError, Identity: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		bool Allowed(string p)
		{
			return approved.Any((string a) => string.Equals(a, p, StringComparison.OrdinalIgnoreCase));
		}
	}

	private static string? ConfiguredImage(nint service)
	{
		QueryServiceConfig(service, IntPtr.Zero, 0, out var needed);
		if (needed < Marshal.SizeOf<ServiceConfig>() || needed > 65536 || Marshal.GetLastWin32Error() != 122)
		{
			return null;
		}
		nint num = Marshal.AllocHGlobal(needed);
		try
		{
			int needed2;
			return QueryServiceConfig(service, num, needed, out needed2) ? Marshal.PtrToStringUni(Marshal.PtrToStructure<ServiceConfig>(num).Binary) : null;
		}
		finally
		{
			Marshal.FreeHGlobal(num);
		}
	}

	private static (string Path, long Created, int Error) ImagePath(uint pid)
	{
		nint num = OpenProcess(4096u, inherit: false, pid);
		if (num == IntPtr.Zero)
		{
			return (Path: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), Created: 0L, Error: Marshal.GetLastWin32Error());
		}
		try
		{
			StringBuilder stringBuilder = new StringBuilder(32768);
			int length = stringBuilder.Capacity;
			if (!QueryFullProcessImageName(num, 0u, stringBuilder, ref length))
			{
				return (Path: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), Created: 0L, Error: Marshal.GetLastWin32Error());
			}
			if (!GetProcessTimes(num, out var created, out var _, out var _, out var _))
			{
				return (Path: stringBuilder.ToString(), Created: 0L, Error: Marshal.GetLastWin32Error());
			}
			return (Path: stringBuilder.ToString(), Created: created, Error: 0);
		}
		finally
		{
			CloseHandle(num);
		}
	}

	[DllImport("advapi32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	private static extern bool QueryServiceConfig(nint service, nint buffer, int size, out int needed);

	[DllImport("advapi32.dll", CharSet = CharSet.Unicode)]
	private static extern nint OpenSCManager(string? machine, string? database, uint access);

	[DllImport("advapi32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	private static extern nint OpenService(nint scm, string name, uint access);

	[DllImport("advapi32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	private static extern bool GetServiceKeyName(nint scm, string display, StringBuilder key, ref int length);

	[DllImport("advapi32.dll", SetLastError = true)]
	private static extern bool QueryServiceStatusEx(nint service, int level, out ServiceStatus status, int size, out int needed);

	[DllImport("advapi32.dll")]
	private static extern bool CloseServiceHandle(nint handle);

	[DllImport("kernel32.dll", SetLastError = true)]
	private static extern nint OpenProcess(uint access, bool inherit, uint pid);

	[DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	private static extern bool QueryFullProcessImageName(nint process, uint flags, StringBuilder value, ref int length);

	[DllImport("kernel32.dll")]
	private static extern bool CloseHandle(nint handle);

	[DllImport("kernel32.dll", SetLastError = true)]
	private static extern bool GetProcessTimes(nint process, out long created, out long exit, out long kernel, out long user);
}
