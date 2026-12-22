using System;
using System.Runtime.InteropServices;
using System.Threading;
using Microsoft.Win32.SafeHandles;

namespace ONYX.NetworkHelper.Lighting.Transports;

internal sealed class WinHidOverlappedIo : IHidOverlappedIo, IHidOverlappedFeatureIo
{
	private readonly SafeFileHandle _handle;

	private readonly SafeWaitHandle _event;

	private readonly nint _overlapped;

	private bool _closed;

	public int LastWin32Error { get; private set; }

	public bool LastNativeCalled { get; private set; }

	public WinHidOverlappedIo(SafeFileHandle handle)
	{
		_handle = handle;
		_event = HidNative.CreateEventW(IntPtr.Zero, manualReset: true, initialState: false, null);
		if (_event.IsInvalid)
		{
			throw new InvalidOperationException("CreateEvent failed " + Marshal.GetLastWin32Error());
		}
		_overlapped = Marshal.AllocHGlobal(Marshal.SizeOf<NativeOverlapped>());
	}

	public HidIoStart Begin(HidIoKind kind, nint buffer, int length)
	{
		LastNativeCalled = false;
		LastWin32Error = 0;
		if (_closed || !SupportsKind(kind))
		{
			LastWin32Error = (_closed ? 6 : 87);
			return HidIoStart.Failed;
		}
		if (!HidNative.ResetEvent(_event))
		{
			LastWin32Error = Marshal.GetLastWin32Error();
			return HidIoStart.Failed;
		}
		Marshal.StructureToPtr(new NativeOverlapped
		{
			EventHandle = _event.DangerousGetHandle()
		}, _overlapped, fDeleteOld: false);
		LastNativeCalled = true;
		if (kind switch
		{
			HidIoKind.Write => HidNative.WriteFile(_handle, buffer, length, IntPtr.Zero, _overlapped), 
			HidIoKind.Read => HidNative.ReadFile(_handle, buffer, length, IntPtr.Zero, _overlapped), 
			HidIoKind.GetFeature => HidNative.DeviceIoControl(_handle, 721298u, buffer, length, buffer, length, IntPtr.Zero, _overlapped), 
			HidIoKind.GetProductString => HidNative.DeviceIoControl(_handle, 721342u, IntPtr.Zero, 0, buffer, length, IntPtr.Zero, _overlapped), 
			HidIoKind.GetSerialString => HidNative.DeviceIoControl(_handle, 721346u, IntPtr.Zero, 0, buffer, length, IntPtr.Zero, _overlapped), 
			HidIoKind.SetFeature => HidNative.DeviceIoControl(_handle, 721297u, buffer, length, IntPtr.Zero, 0, IntPtr.Zero, _overlapped), 
			HidIoKind.GetInputReport => HidNative.DeviceIoControl(_handle, 721314u, buffer, length, buffer, length, IntPtr.Zero, _overlapped), 
			_ => false, 
		})
		{
			return HidIoStart.Completed;
		}
		LastWin32Error = Marshal.GetLastWin32Error();
		if (LastWin32Error != 997)
		{
			return HidIoStart.Failed;
		}
		return HidIoStart.Pending;
	}

	internal static bool SupportsKind(HidIoKind kind)
	{
		if ((uint)kind <= 6u)
		{
			return true;
		}
		return false;
	}

	public bool Wait(int timeoutMs)
	{
		return HidNative.WaitForSingleObject(_event, (uint)Math.Max(0, timeoutMs)) == 0;
	}

	public void Cancel()
	{
		HidNative.CancelIoEx(_handle, _overlapped);
	}

	public bool Result(out int transferred)
	{
		if (!HidNative.GetOverlappedResult(_handle, _overlapped, out transferred, wait: false))
		{
			LastWin32Error = Marshal.GetLastWin32Error();
			transferred = 0;
			return false;
		}
		LastWin32Error = 0;
		return true;
	}

	public bool SetFeature(nint buffer, int length, out int win32Error)
	{
		win32Error = (_closed ? 6 : 50);
		return false;
	}

	public void Close(bool freeMemory)
	{
		if (!_closed)
		{
			_closed = true;
			_handle.Dispose();
			_event.Dispose();
			if (freeMemory)
			{
				Marshal.FreeHGlobal(_overlapped);
			}
		}
	}
}
