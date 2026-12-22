using System;
using System.Runtime.InteropServices;
using System.Text;

namespace ONYX.App.Services;

internal static class ProcessPath
{
	private const int PROCESS_QUERY_LIMITED_INFORMATION = 4096;

	[DllImport("kernel32.dll", SetLastError = true)]
	private static extern nint OpenProcess(int access, bool inheritHandle, int processId);

	[DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	private static extern bool QueryFullProcessImageNameW(nint hProcess, int flags, StringBuilder buffer, ref int size);

	[DllImport("kernel32.dll", SetLastError = true)]
	private static extern bool CloseHandle(nint handle);

	public static string Of(int pid)
	{
		if (pid <= 4)
		{
			return string.Empty;
		}
		nint num = OpenProcess(4096, inheritHandle: false, pid);
		if (num == IntPtr.Zero)
		{
			return string.Empty;
		}
		try
		{
			StringBuilder stringBuilder = new StringBuilder(1024);
			int size = stringBuilder.Capacity;
			return QueryFullProcessImageNameW(num, 0, stringBuilder, ref size) ? stringBuilder.ToString() : string.Empty;
		}
		catch
		{
			return string.Empty;
		}
		finally
		{
			CloseHandle(num);
		}
	}
}
