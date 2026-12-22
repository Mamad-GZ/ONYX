using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.InteropServices;
using Microsoft.Win32.SafeHandles;

namespace ONYX.HydroShift2LcdLab;

public sealed class NativeServiceControl : IManagedServiceControl, IServiceProcessProbe
{
	private struct SERVICE_STATUS
	{
		public uint ServiceType;

		public uint CurrentState;

		public uint ControlsAccepted;

		public uint Win32ExitCode;

		public uint ServiceSpecificExitCode;

		public uint CheckPoint;

		public uint WaitHint;
	}

	private struct QUERY_SERVICE_CONFIG
	{
		public uint ServiceType;

		public uint StartType;

		public uint ErrorControl;

		public nint BinaryPathName;

		public nint LoadOrderGroup;

		public uint TagId;

		public nint Dependencies;

		public nint ServiceStartName;

		public nint DisplayName;
	}

	private sealed class ServiceHandle : SafeHandleZeroOrMinusOneIsInvalid
	{
		public ServiceHandle()
			: base(ownsHandle: true)
		{
		}

		protected override bool ReleaseHandle()
		{
			return CloseServiceHandle(handle);
		}
	}

	public bool IsProcessPresent(string serviceName)
	{
		string processName = ServicePolicy.ProcessNameForService(serviceName);
		Process[] array = null;
		try
		{
			array = Process.GetProcessesByName(processName);
			return array.Length != 0;
		}
		catch (Win32Exception ex)
		{
			throw Error("service_process_query_failed", ex.NativeErrorCode);
		}
		catch
		{
			throw Error("service_process_query_failed", 0);
		}
		finally
		{
			if (array != null)
			{
				Process[] array2 = array;
				for (int i = 0; i < array2.Length; i++)
				{
					array2[i].Dispose();
				}
			}
		}
	}

	public ServiceSnapshot Query(string name)
	{
		ServicePolicy.RequireAllowed(name);
		using ServiceHandle manager = OpenManager();
		using ServiceHandle serviceHandle = OpenServiceW(manager, name, 5u);
		if (serviceHandle.IsInvalid)
		{
			int lastWin32Error = Marshal.GetLastWin32Error();
			if (lastWin32Error == 1060)
			{
				return new ServiceSnapshot
				{
					Name = name,
					Exists = false
				};
			}
			throw Error("service_query_open_failed", lastWin32Error);
		}
		if (!QueryServiceStatus(serviceHandle, out var status))
		{
			throw Error("service_query_failed");
		}
		QueryServiceConfigW(serviceHandle, IntPtr.Zero, 0u, out var bytesNeeded);
		int lastWin32Error2 = Marshal.GetLastWin32Error();
		if (lastWin32Error2 != 122 || bytesNeeded < Marshal.SizeOf(typeof(QUERY_SERVICE_CONFIG)) || bytesNeeded > 8192)
		{
			throw Error("service_configuration_query_failed", lastWin32Error2);
		}
		nint num = Marshal.AllocHGlobal((int)bytesNeeded);
		try
		{
			if (!QueryServiceConfigW(serviceHandle, num, bytesNeeded, out bytesNeeded))
			{
				throw Error("service_configuration_query_failed");
			}
			QUERY_SERVICE_CONFIG qUERY_SERVICE_CONFIG = (QUERY_SERVICE_CONFIG)Marshal.PtrToStructure(num, typeof(QUERY_SERVICE_CONFIG));
			if ((qUERY_SERVICE_CONFIG.ServiceType & 0x30) == 0)
			{
				throw Error("service_type_not_supported", 0);
			}
			return new ServiceSnapshot
			{
				Name = name,
				Exists = true,
				Status = Status(status.CurrentState),
				CanStop = ((status.ControlsAccepted & 1) != 0),
				StartMode = (int)qUERY_SERVICE_CONFIG.StartType
			};
		}
		finally
		{
			Marshal.FreeHGlobal(num);
		}
	}

	public void Stop(string name)
	{
		ServicePolicy.RequireAllowed(name);
		using ServiceHandle manager = OpenManager();
		using ServiceHandle serviceHandle = OpenServiceW(manager, name, 32u);
		if (serviceHandle.IsInvalid)
		{
			throw Error("service_stop_open_failed");
		}
		if (!ControlService(serviceHandle, 1u, out var _))
		{
			throw Error("service_stop_failed");
		}
	}

	public void Start(string name)
	{
		ServicePolicy.RequireAllowed(name);
		using ServiceHandle manager = OpenManager();
		using ServiceHandle serviceHandle = OpenServiceW(manager, name, 16u);
		if (serviceHandle.IsInvalid)
		{
			throw Error("service_start_open_failed");
		}
		if (!StartServiceW(serviceHandle, 0u, IntPtr.Zero))
		{
			int lastWin32Error = Marshal.GetLastWin32Error();
			if (lastWin32Error != 1056)
			{
				throw Error("service_start_failed", lastWin32Error);
			}
		}
	}

	private static ServiceHandle OpenManager()
	{
		ServiceHandle serviceHandle = OpenSCManagerW(null, null, 1u);
		if (!serviceHandle.IsInvalid)
		{
			return serviceHandle;
		}
		int lastWin32Error = Marshal.GetLastWin32Error();
		serviceHandle.Dispose();
		throw Error("service_manager_open_failed", lastWin32Error);
	}

	private static ServiceControlException Error(string code)
	{
		return Error(code, Marshal.GetLastWin32Error());
	}

	private static ServiceControlException Error(string code, int native)
	{
		return new ServiceControlException(code, native);
	}

	private static string Status(uint value)
	{
		return value switch
		{
			1u => "Stopped", 
			2u => "StartPending", 
			3u => "StopPending", 
			4u => "Running", 
			5u => "ContinuePending", 
			6u => "PausePending", 
			7u => "Paused", 
			_ => "Unknown", 
		};
	}

	[DllImport("advapi32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	private static extern ServiceHandle OpenSCManagerW(string machineName, string databaseName, uint access);

	[DllImport("advapi32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	private static extern ServiceHandle OpenServiceW(ServiceHandle manager, string serviceName, uint access);

	[DllImport("advapi32.dll", SetLastError = true)]
	[return: MarshalAs(UnmanagedType.Bool)]
	private static extern bool QueryServiceStatus(ServiceHandle service, out SERVICE_STATUS status);

	[DllImport("advapi32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	[return: MarshalAs(UnmanagedType.Bool)]
	private static extern bool QueryServiceConfigW(ServiceHandle service, nint buffer, uint bufferBytes, out uint bytesNeeded);

	[DllImport("advapi32.dll", SetLastError = true)]
	[return: MarshalAs(UnmanagedType.Bool)]
	private static extern bool ControlService(ServiceHandle service, uint control, out SERVICE_STATUS status);

	[DllImport("advapi32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	[return: MarshalAs(UnmanagedType.Bool)]
	private static extern bool StartServiceW(ServiceHandle service, uint argumentCount, nint arguments);

	[DllImport("advapi32.dll", SetLastError = true)]
	[return: MarshalAs(UnmanagedType.Bool)]
	private static extern bool CloseServiceHandle(nint handle);
}
