using System;
using System.Runtime.InteropServices;
using Microsoft.Win32.SafeHandles;
using ONYX.Rgb;

namespace ONYX.NetworkHelper.Lighting.Drivers;

internal sealed class CorsairCommanderCoreGuard : ICorsairCommanderCoreGuard, IDisposable
{
	private struct SecurityAttributes
	{
		internal int Length;

		internal nint Descriptor;

		[MarshalAs(UnmanagedType.Bool)]
		internal bool Inherit;
	}

	private readonly SafeWaitHandle _handle;

	private bool _held;

	internal CorsairCommanderCoreGuard()
	{
		RgbHardwareGuard.OnConstruct("corsair-core-mutex");
		nint num = Marshal.AllocHGlobal(64);
		try
		{
			if (!InitializeSecurityDescriptor(num, 1u) || !SetSecurityDescriptorDacl(num, present: true, IntPtr.Zero, defaulted: false))
			{
				throw new InvalidOperationException("Corsair shared mutex security unavailable");
			}
			SecurityAttributes attributes = new SecurityAttributes
			{
				Length = Marshal.SizeOf<SecurityAttributes>(),
				Descriptor = num
			};
			_handle = CreateMutexW(ref attributes, owner: false, "Global\\CorsairLinkReadWriteGuardMutex");
			if (_handle.IsInvalid)
			{
				_handle.Dispose();
				throw new InvalidOperationException("Corsair shared mutex unavailable");
			}
		}
		finally
		{
			Marshal.FreeHGlobal(num);
		}
	}

	public bool TryEnter()
	{
		if (_held)
		{
			throw new InvalidOperationException("Nested Corsair mutex acquisition");
		}
		switch (WaitForSingleObject(_handle, 100u))
		{
		case 0u:
			_held = true;
			return true;
		case 128u:
			ReleaseMutex(_handle);
			break;
		}
		return false;
	}

	public void Exit()
	{
		if (_held)
		{
			_held = false;
			ReleaseMutex(_handle);
		}
	}

	public void Dispose()
	{
		Exit();
		_handle.Dispose();
	}

	[DllImport("advapi32.dll", SetLastError = true)]
	[return: MarshalAs(UnmanagedType.Bool)]
	private static extern bool InitializeSecurityDescriptor(nint descriptor, uint revision);

	[DllImport("advapi32.dll", SetLastError = true)]
	[return: MarshalAs(UnmanagedType.Bool)]
	private static extern bool SetSecurityDescriptorDacl(nint descriptor, [MarshalAs(UnmanagedType.Bool)] bool present, nint dacl, [MarshalAs(UnmanagedType.Bool)] bool defaulted);

	[DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	private static extern SafeWaitHandle CreateMutexW(ref SecurityAttributes attributes, [MarshalAs(UnmanagedType.Bool)] bool owner, string name);

	[DllImport("kernel32.dll", SetLastError = true)]
	private static extern uint WaitForSingleObject(SafeWaitHandle handle, uint milliseconds);

	[DllImport("kernel32.dll", SetLastError = true)]
	[return: MarshalAs(UnmanagedType.Bool)]
	private static extern bool ReleaseMutex(SafeWaitHandle handle);
}
