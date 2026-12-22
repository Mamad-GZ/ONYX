using System;
using System.Runtime.InteropServices;
using Microsoft.Win32.SafeHandles;
using ONYX.Rgb;

namespace ONYX.NetworkHelper.Lighting.Transports;

public sealed class SmbusMutexWin32 : ISmbusMutex, IDisposable
{
	private struct SecurityAttributes
	{
		public int Length;

		public nint SecurityDescriptor;

		public int InheritHandle;
	}

	public const string MutexName = "Global\\Access_SMBUS.HTP.Method";

	public const string CreateSddl = "D:(A;;0x001F0001;;;SY)(A;;0x001F0001;;;BA)";

	internal const uint Synchronize = 1048576u;

	internal const uint MutexModifyState = 1u;

	internal const uint OpenAccess = 1048577u;

	internal const uint WaitObject0 = 0u;

	internal const uint WaitAbandoned0 = 128u;

	internal const uint WaitTimeout = 258u;

	internal const uint WaitFailed = uint.MaxValue;

	internal const int MaxWaitMs = 5000;

	private const int ErrorFileNotFound = 2;

	private const int ErrorAlreadyExists = 183;

	private const uint SddlRevision1 = 1u;

	private readonly SafeWaitHandle? _handle;

	private int _ownerThread;

	private int _holds;

	private bool _disposed;

	public string Detail { get; }

	public bool Available
	{
		get
		{
			if (!_disposed)
			{
				SafeWaitHandle handle = _handle;
				if (handle != null && !handle.IsInvalid)
				{
					return !handle.IsClosed;
				}
				return false;
			}
			return false;
		}
	}

	public SmbusMutexWin32()
	{
		RgbHardwareGuard.OnConstruct("smbus-mutex");
		_handle = OpenOrCreate(out string detail);
		Detail = detail;
	}

	public SmbusMutexWait Acquire(int timeoutMs)
	{
		if (!Available)
		{
			return SmbusMutexWait.Unavailable;
		}
		uint milliseconds = (uint)Math.Clamp(timeoutMs, 0, 5000);
		uint r;
		try
		{
			r = WaitForSingleObject(_handle, milliseconds);
		}
		catch
		{
			r = uint.MaxValue;
		}
		SmbusMutexWait smbusMutexWait = MapWait(r);
		if ((uint)smbusMutexWait <= 1u)
		{
			_ownerThread = Environment.CurrentManagedThreadId;
			_holds++;
		}
		return smbusMutexWait;
	}

	public void Release()
	{
		if (_handle == null || _holds <= 0)
		{
			return;
		}
		if (_ownerThread != Environment.CurrentManagedThreadId)
		{
			RgbLog.Once("smbus:mutex:thread", "smbus: mutex release from a foreign thread ignored");
			return;
		}
		bool flag;
		try
		{
			flag = ReleaseMutex(_handle);
		}
		catch
		{
			flag = false;
		}
		if (flag)
		{
			_holds--;
		}
		else
		{
			RgbLog.Once("smbus:mutex:release", "smbus: mutex release failed win32 " + Marshal.GetLastWin32Error());
		}
	}

	public void Dispose()
	{
		if (_disposed)
		{
			return;
		}
		while (_holds > 0 && _handle != null && _ownerThread == Environment.CurrentManagedThreadId)
		{
			try
			{
				if (!ReleaseMutex(_handle))
				{
					break;
				}
			}
			catch
			{
				break;
			}
			_holds--;
		}
		_disposed = true;
		_handle?.Dispose();
	}

	internal static SmbusMutexWait MapWait(uint r)
	{
		return r switch
		{
			0u => SmbusMutexWait.Acquired, 
			128u => SmbusMutexWait.Abandoned, 
			258u => SmbusMutexWait.Timeout, 
			_ => SmbusMutexWait.Unavailable, 
		};
	}

	private static SafeWaitHandle? OpenOrCreate(out string detail)
	{
		try
		{
			SafeWaitHandle safeWaitHandle = OpenMutexW(1048577u, inheritHandle: false, "Global\\Access_SMBUS.HTP.Method");
			if (!safeWaitHandle.IsInvalid)
			{
				detail = "opened";
				return safeWaitHandle;
			}
			int lastWin32Error = Marshal.GetLastWin32Error();
			safeWaitHandle.Dispose();
			if (lastWin32Error != 2)
			{
				detail = "unavailable open win32 " + lastWin32Error;
				return null;
			}
			if (!ConvertStringSecurityDescriptorToSecurityDescriptorW("D:(A;;0x001F0001;;;SY)(A;;0x001F0001;;;BA)", 1u, out var securityDescriptor, IntPtr.Zero))
			{
				detail = "unavailable sddl win32 " + Marshal.GetLastWin32Error();
				return null;
			}
			try
			{
				SecurityAttributes attributes = new SecurityAttributes
				{
					Length = Marshal.SizeOf<SecurityAttributes>(),
					SecurityDescriptor = securityDescriptor,
					InheritHandle = 0
				};
				SafeWaitHandle safeWaitHandle2 = CreateMutexExW(ref attributes, "Global\\Access_SMBUS.HTP.Method", 0u, 1048577u);
				int lastWin32Error2 = Marshal.GetLastWin32Error();
				if (safeWaitHandle2.IsInvalid)
				{
					safeWaitHandle2.Dispose();
					detail = "unavailable create win32 " + lastWin32Error2;
					return null;
				}
				detail = ((lastWin32Error2 == 183) ? "opened after race" : "created");
				return safeWaitHandle2;
			}
			finally
			{
				LocalFree(securityDescriptor);
			}
		}
		catch (Exception ex)
		{
			detail = "unavailable " + ex.GetType().Name;
			return null;
		}
	}

	[DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	private static extern SafeWaitHandle OpenMutexW(uint desiredAccess, bool inheritHandle, string name);

	[DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	private static extern SafeWaitHandle CreateMutexExW(ref SecurityAttributes attributes, string name, uint flags, uint desiredAccess);

	[DllImport("kernel32.dll", SetLastError = true)]
	private static extern uint WaitForSingleObject(SafeWaitHandle handle, uint milliseconds);

	[DllImport("kernel32.dll", SetLastError = true)]
	[return: MarshalAs(UnmanagedType.Bool)]
	private static extern bool ReleaseMutex(SafeWaitHandle handle);

	[DllImport("advapi32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	[return: MarshalAs(UnmanagedType.Bool)]
	private static extern bool ConvertStringSecurityDescriptorToSecurityDescriptorW(string sddl, uint revision, out nint securityDescriptor, nint securityDescriptorSize);

	[DllImport("kernel32.dll")]
	private static extern nint LocalFree(nint mem);
}
