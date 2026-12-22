using System;
using System.Runtime.InteropServices;
using Microsoft.Win32.SafeHandles;
using ONYX.Rgb;

namespace ONYX.NetworkHelper.Lighting.Transports;

internal sealed class WinUsbPipe : IUsbPipe, IDisposable
{
	private struct PipeInfo
	{
		public int PipeType;

		public byte PipeId;

		public ushort MaximumPacketSize;

		public byte Interval;
	}

	private const byte OutPipe = 1;

	private const byte InPipe = 129;

	private const uint AutoClearStall = 2u;

	private const uint PipeTransferTimeout = 3u;

	private const uint AllowPartialReads = 5u;

	private const int ErrorSemTimeout = 121;

	private readonly SafeFileHandle _file;

	private nint _iface;

	private uint _readTimeout = uint.MaxValue;

	private uint _writeTimeout = uint.MaxValue;

	private readonly object _sync = new object();

	[DllImport("winusb.dll", SetLastError = true)]
	private static extern bool WinUsb_Initialize(SafeFileHandle device, out nint iface);

	[DllImport("winusb.dll", SetLastError = true)]
	private static extern bool WinUsb_Free(nint iface);

	[DllImport("winusb.dll", SetLastError = true)]
	private static extern bool WinUsb_QueryPipe(nint iface, byte alt, byte index, out PipeInfo info);

	[DllImport("winusb.dll", SetLastError = true)]
	private static extern bool WinUsb_SetPipePolicy(nint iface, byte pipe, uint policy, uint len, ref byte value);

	[DllImport("winusb.dll", SetLastError = true)]
	private static extern bool WinUsb_SetPipePolicy(nint iface, byte pipe, uint policy, uint len, ref uint value);

	[DllImport("winusb.dll", SetLastError = true)]
	private static extern bool WinUsb_WritePipe(nint iface, byte pipe, byte[] buf, uint len, out uint done, nint ov);

	[DllImport("winusb.dll", SetLastError = true)]
	private static extern bool WinUsb_ReadPipe(nint iface, byte pipe, byte[] buf, uint len, out uint done, nint ov);

	private WinUsbPipe(SafeFileHandle file, nint iface)
	{
		_file = file;
		_iface = iface;
	}

	public static WinUsbPipe? Open(string path, out string why)
	{
		RgbHardwareGuard.OnConstruct("winusb");
		SafeFileHandle safeFileHandle = HidNative.CreateFileW(path, 3221225472u, 3u, IntPtr.Zero, 3u, 1073741952u, IntPtr.Zero);
		if (safeFileHandle.IsInvalid)
		{
			why = "open " + Marshal.GetLastWin32Error();
			safeFileHandle.Dispose();
			return null;
		}
		if (!WinUsb_Initialize(safeFileHandle, out var iface))
		{
			why = "init " + Marshal.GetLastWin32Error();
			safeFileHandle.Dispose();
			return null;
		}
		WinUsbPipe winUsbPipe = new WinUsbPipe(safeFileHandle, iface);
		bool flag = false;
		bool flag2 = false;
		byte b = 0;
		PipeInfo info;
		while (b < 8 && WinUsb_QueryPipe(iface, 0, b, out info))
		{
			if (info.PipeId == 129)
			{
				flag = true;
			}
			if (info.PipeId == 1)
			{
				flag2 = true;
			}
			b++;
		}
		if (!flag || !flag2)
		{
			why = "pipes";
			winUsbPipe.Dispose();
			return null;
		}
		byte value = 1;
		WinUsb_SetPipePolicy(iface, 129, 2u, 1u, ref value);
		value = 1;
		WinUsb_SetPipePolicy(iface, 129, 5u, 1u, ref value);
		why = "";
		return winUsbPipe;
	}

	private void Timeout(byte pipe, uint ms, ref uint cached)
	{
		if (cached != ms && WinUsb_SetPipePolicy(_iface, pipe, 3u, 4u, ref ms))
		{
			cached = ms;
		}
	}

	public bool Write(byte[] frame)
	{
		lock (_sync)
		{
			if (_iface == IntPtr.Zero)
			{
				return false;
			}
			Timeout(1, 1000u, ref _writeTimeout);
			uint done;
			return WinUsb_WritePipe(_iface, 1, frame, (uint)frame.Length, out done, IntPtr.Zero) && done == frame.Length;
		}
	}

	public int Read(byte[] buffer, int timeoutMs)
	{
		lock (_sync)
		{
			if (_iface == IntPtr.Zero)
			{
				return -1;
			}
			Timeout(129, (uint)Math.Max(1, timeoutMs), ref _readTimeout);
			if (WinUsb_ReadPipe(_iface, 129, buffer, (uint)buffer.Length, out var done, IntPtr.Zero))
			{
				return (int)done;
			}
			return (Marshal.GetLastWin32Error() != 121) ? (-1) : 0;
		}
	}

	public void Dispose()
	{
		lock (_sync)
		{
			if (_iface != IntPtr.Zero)
			{
				WinUsb_Free(_iface);
				_iface = IntPtr.Zero;
			}
			_file.Dispose();
		}
	}
}
