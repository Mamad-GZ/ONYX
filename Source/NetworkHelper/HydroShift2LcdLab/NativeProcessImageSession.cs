using System;
using System.Runtime.InteropServices;
using System.Text;
using Microsoft.Win32.SafeHandles;

namespace ONYX.HydroShift2LcdLab;

internal sealed class NativeProcessImageSession : IProcessImageSession, IDisposable
{
	private static class Native
	{
		[DllImport("kernel32.dll", SetLastError = true)]
		internal static extern SafeProcessHandle OpenProcess(uint access, [MarshalAs(UnmanagedType.Bool)] bool inheritHandle, int processId);

		[DllImport("kernel32.dll", SetLastError = true)]
		internal static extern uint GetProcessId(SafeProcessHandle process);

		[DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
		[return: MarshalAs(UnmanagedType.Bool)]
		internal static extern bool QueryFullProcessImageNameW(SafeProcessHandle process, uint flags, StringBuilder path, ref int size);

		[DllImport("kernel32.dll", SetLastError = true)]
		[return: MarshalAs(UnmanagedType.Bool)]
		internal static extern bool GetProcessTimes(SafeProcessHandle process, out long created, out long exited, out long kernel, out long user);

		[DllImport("kernel32.dll", SetLastError = true)]
		[return: MarshalAs(UnmanagedType.Bool)]
		internal static extern bool GetExitCodeProcess(SafeProcessHandle process, out uint exitCode);
	}

	internal const uint QueryLimitedInformation = 4096u;

	private readonly SafeProcessHandle handle;

	private readonly int requestedId;

	private readonly int openError;

	internal NativeProcessImageSession(int processId)
	{
		requestedId = processId;
		handle = Native.OpenProcess(4096u, inheritHandle: false, processId);
		if (handle.IsInvalid)
		{
			openError = Marshal.GetLastWin32Error();
		}
	}

	public ProcessImageSnapshot Read()
	{
		if (handle.IsInvalid)
		{
			return ProcessImageSnapshot.Failed("process_open_failed", openError);
		}
		uint processId = Native.GetProcessId(handle);
		if (processId == 0)
		{
			return ProcessImageSnapshot.Failed("process_id_query_failed", Marshal.GetLastWin32Error());
		}
		if (processId != requestedId)
		{
			return ProcessImageSnapshot.Failed("process_identity_changed");
		}
		StringBuilder stringBuilder = new StringBuilder(32768);
		int size = stringBuilder.Capacity;
		if (!Native.QueryFullProcessImageNameW(handle, 0u, stringBuilder, ref size))
		{
			int lastWin32Error = Marshal.GetLastWin32Error();
			return ProcessImageSnapshot.Failed("process_image_query_failed", lastWin32Error);
		}
		if (size <= 0 || size >= stringBuilder.Capacity)
		{
			return ProcessImageSnapshot.Failed("process_image_invalid");
		}
		if (!Native.GetProcessTimes(handle, out var created, out var _, out var _, out var _))
		{
			return ProcessImageSnapshot.Failed("process_lifetime_query_failed", Marshal.GetLastWin32Error());
		}
		if (!Native.GetExitCodeProcess(handle, out var exitCode))
		{
			return ProcessImageSnapshot.Failed("process_status_query_failed", Marshal.GetLastWin32Error());
		}
		if (exitCode != 259)
		{
			return ProcessImageSnapshot.Failed("process_exited_during_scan");
		}
		if (created <= 0)
		{
			return ProcessImageSnapshot.Failed("process_lifetime_invalid");
		}
		return new ProcessImageSnapshot
		{
			ProcessId = (int)processId,
			Path = stringBuilder.ToString(),
			CreationTime = created,
			Reason = "process_image_resolved"
		};
	}

	public void Dispose()
	{
		handle.Dispose();
	}
}
