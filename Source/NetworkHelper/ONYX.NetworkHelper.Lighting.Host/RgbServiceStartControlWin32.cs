using System;
using System.Runtime.InteropServices;
using System.ServiceProcess;
using Microsoft.Win32;
using ONYX.Rgb;

namespace ONYX.NetworkHelper.Lighting.Host;

public sealed class RgbServiceStartControlWin32 : IRgbServiceStartControl
{
	private const uint ScManagerConnect = 1u;

	private const uint ServiceChangeConfig = 2u;

	private const uint ServiceQueryConfig = 1u;

	private const uint ServiceNoChange = uint.MaxValue;

	public RgbServiceStartControlWin32()
	{
		RgbHardwareGuard.OnConstruct("service-start");
	}

	public (string Key, int Start)? Query(string nameOrDisplay)
	{
		try
		{
			using ServiceController serviceController = new ServiceController(nameOrDisplay);
			string serviceName;
			try
			{
				serviceName = serviceController.ServiceName;
				_ = serviceController.Status;
			}
			catch (InvalidOperationException)
			{
				return null;
			}
			using RegistryKey registryKey = Registry.LocalMachine.OpenSubKey("SYSTEM\\CurrentControlSet\\Services\\" + serviceName);
			if (!(registryKey?.GetValue("Start") is int item))
			{
				return null;
			}
			return (serviceName, item);
		}
		catch
		{
			return null;
		}
	}

	public bool ImageAllowed(string key, RgbCloseDef def)
	{
		string folderPath = Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles);
		string folderPath2 = Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86);
		if (!RgbConflictCloseExecutor.IsNeverTouch(key))
		{
			return RgbConflictCloseExecutor.ServiceImageAllowed(RgbConflictCloseExecutor.ReadServiceImagePath(key), def, folderPath, folderPath2);
		}
		return false;
	}

	public bool SetStart(string key, int start)
	{
		bool flag = (uint)(start - 2) <= 2u;
		if (!flag)
		{
			return false;
		}
		nint num = IntPtr.Zero;
		nint num2 = IntPtr.Zero;
		try
		{
			num = OpenSCManagerW(null, null, 1u);
			if (num == IntPtr.Zero)
			{
				flag = false;
			}
			else
			{
				num2 = OpenServiceW(num, key, 3u);
				flag = num2 != IntPtr.Zero && ChangeServiceConfigW(num2, uint.MaxValue, (uint)start, uint.MaxValue, null, null, IntPtr.Zero, null, null, null, null);
			}
		}
		finally
		{
			if (num2 != IntPtr.Zero)
			{
				CloseServiceHandle(num2);
			}
			if (num != IntPtr.Zero)
			{
				CloseServiceHandle(num);
			}
		}
		return flag;
	}

	public bool Start(string key)
	{
		bool flag;
		try
		{
			using ServiceController serviceController = new ServiceController(key);
			ServiceControllerStatus status = serviceController.Status;
			flag = ((status == ServiceControllerStatus.StartPending || status == ServiceControllerStatus.Running) ? true : false);
			if (flag)
			{
				flag = true;
			}
			else
			{
				serviceController.Start();
				flag = true;
			}
		}
		catch
		{
			flag = false;
		}
		return flag;
	}

	[DllImport("advapi32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	private static extern nint OpenSCManagerW(string? machine, string? database, uint access);

	[DllImport("advapi32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	private static extern nint OpenServiceW(nint scm, string name, uint access);

	[DllImport("advapi32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	[return: MarshalAs(UnmanagedType.Bool)]
	private static extern bool ChangeServiceConfigW(nint service, uint serviceType, uint startType, uint errorControl, string? binaryPath, string? loadOrderGroup, nint tagId, string? dependencies, string? startName, string? password, string? displayName);

	[DllImport("advapi32.dll", SetLastError = true)]
	[return: MarshalAs(UnmanagedType.Bool)]
	private static extern bool CloseServiceHandle(nint handle);
}
