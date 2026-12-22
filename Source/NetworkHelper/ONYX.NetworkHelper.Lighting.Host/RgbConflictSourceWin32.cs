using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Net;
using System.Net.NetworkInformation;
using System.ServiceProcess;
using ONYX.Rgb;

namespace ONYX.NetworkHelper.Lighting.Host;

public sealed class RgbConflictSourceWin32 : IRgbConflictSource
{
	public const int OpenRgbSdkPort = 6742;

	private readonly string[] _serviceNames;

	public RgbConflictSourceWin32()
	{
		RgbHardwareGuard.OnConstruct("conflict-source");
		_serviceNames = RgbConflictTable.Sources.SelectMany((RgbConflictSourceDef s) => s.Services).Distinct(StringComparer.OrdinalIgnoreCase).ToArray();
	}

	public RgbConflictSnapshot Snapshot()
	{
		IReadOnlySet<string> processes = ReadProcesses(out var complete);
		IReadOnlySet<string> runningServices = ReadServices(out var complete2);
		bool openRgbPort = ReadOpenRgbPort(out var complete3);
		return new RgbConflictSnapshot(processes, runningServices, openRgbPort, complete & complete2 & complete3);
	}

	private static IReadOnlySet<string> ReadProcesses(out bool complete)
	{
		complete = true;
		HashSet<string> hashSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		Process[] processes;
		try
		{
			processes = Process.GetProcesses();
		}
		catch (Exception ex)
		{
			RgbLog.Once("conflict-proc-fault", "conflict scan: process list failed " + ex.GetType().Name);
			complete = false;
			return hashSet;
		}
		try
		{
			string folderPath = Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles);
			string folderPath2 = Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86);
			Process[] array = processes;
			foreach (Process process in array)
			{
				try
				{
					string processName = process.ProcessName;
					if (!string.Equals(processName, "GCC", StringComparison.OrdinalIgnoreCase) || IsGigabyteGcc(process, folderPath, folderPath2))
					{
						hashSet.Add(processName);
					}
				}
				catch
				{
					complete = false;
				}
			}
			return hashSet;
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

	private static bool IsGigabyteGcc(Process p, string pf, string pf86)
	{
		string text;
		try
		{
			text = p.MainModule?.FileName;
		}
		catch
		{
			return true;
		}
		if (text != null)
		{
			return RgbConflictCloseExecutor.IsInVendorFolder(text, "GIGABYTE", pf, pf86);
		}
		return true;
	}

	private IReadOnlySet<string> ReadServices(out bool complete)
	{
		complete = true;
		HashSet<string> hashSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		string[] serviceNames = _serviceNames;
		foreach (string text in serviceNames)
		{
			try
			{
				using ServiceController serviceController = new ServiceController(text);
				if (ServiceMayOwnLighting(serviceController.Status))
				{
					hashSet.Add(text);
				}
			}
			catch (InvalidOperationException ex) when (ex.InnerException is Win32Exception ex2 && ex2.NativeErrorCode == 1060)
			{
			}
			catch (Exception ex3)
			{
				complete = false;
				RgbLog.Once("conflict-svc-fault:" + text, "conflict scan: service query failed " + text + " " + ex3.GetType().Name);
			}
		}
		return hashSet;
	}

	internal static bool ServiceMayOwnLighting(ServiceControllerStatus status)
	{
		return status != ServiceControllerStatus.Stopped;
	}

	internal static bool LianLiServicePresent()
	{
		foreach (string service in RgbConflictTable.ById("C11").Services)
		{
			try
			{
				using ServiceController serviceController = new ServiceController(service);
				if (ServiceMayOwnLighting(serviceController.Status))
				{
					return true;
				}
			}
			catch (InvalidOperationException ex) when (ex.InnerException is Win32Exception ex2 && ex2.NativeErrorCode == 1060)
			{
			}
		}
		return false;
	}

	private static bool ReadOpenRgbPort(out bool complete)
	{
		complete = true;
		try
		{
			IPEndPoint[] activeTcpListeners = IPGlobalProperties.GetIPGlobalProperties().GetActiveTcpListeners();
			for (int i = 0; i < activeTcpListeners.Length; i++)
			{
				if (activeTcpListeners[i].Port == 6742)
				{
					return true;
				}
			}
		}
		catch (Exception ex)
		{
			complete = false;
			RgbLog.Once("conflict-tcp-fault", "conflict scan: tcp listener table failed " + ex.GetType().Name);
		}
		return false;
	}
}
