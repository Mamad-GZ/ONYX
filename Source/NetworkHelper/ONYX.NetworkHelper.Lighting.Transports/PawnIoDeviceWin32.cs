using System;
using System.Runtime.InteropServices;
using Microsoft.Win32;
using Microsoft.Win32.SafeHandles;
using ONYX.Rgb;

namespace ONYX.NetworkHelper.Lighting.Transports;

public sealed class PawnIoDeviceWin32 : IPawnIoDevice, IDisposable
{
	public const string DevicePath = "\\\\?\\GLOBALROOT\\Device\\PawnIO";

	public const string UninstallKey = "SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Uninstall\\PawnIO";

	private const uint FileReadData = 1u;

	private const uint FileWriteData = 2u;

	private const uint FileShareRead = 1u;

	private const uint FileShareWrite = 2u;

	private const uint OpenExisting = 3u;

	private const uint FileAttributeNormal = 128u;

	private const uint Infinite = uint.MaxValue;

	private const int MaxModuleBytes = 1048576;

	private readonly object _sync = new object();

	private SafeFileHandle? _handle;

	public PawnIoDeviceWin32()
	{
		RgbHardwareGuard.OnConstruct("pawnio");
	}

	public string? InstalledVersion()
	{
		RegistryView[] array = new RegistryView[2]
		{
			RegistryView.Registry64,
			RegistryView.Registry32
		};
		foreach (RegistryView view in array)
		{
			try
			{
				using RegistryKey registryKey = RegistryKey.OpenBaseKey(RegistryHive.LocalMachine, view);
				using RegistryKey registryKey2 = registryKey.OpenSubKey("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Uninstall\\PawnIO", writable: false);
				if (registryKey2?.GetValue("DisplayVersion") is string text)
				{
					string text2 = text.Trim();
					if (text2.Length > 0 && text2.Length <= 32)
					{
						return text2;
					}
				}
			}
			catch
			{
			}
		}
		return null;
	}

	public PawnIoOpenResult Open()
	{
		lock (_sync)
		{
			SafeFileHandle handle = _handle;
			if (handle != null && !handle.IsInvalid && !handle.IsClosed)
			{
				return PawnIoOpenResult.Failed;
			}
			SafeFileHandle safeFileHandle = CreateFileW("\\\\?\\GLOBALROOT\\Device\\PawnIO", 3u, 3u, IntPtr.Zero, 3u, 128u, IntPtr.Zero);
			if (safeFileHandle.IsInvalid)
			{
				int lastWin32Error = Marshal.GetLastWin32Error();
				safeFileHandle.Dispose();
				PawnIoOpenResult result;
				switch (lastWin32Error)
				{
				case 2:
				case 3:
					result = PawnIoOpenResult.NotFound;
					break;
				case 5:
					result = PawnIoOpenResult.AccessDenied;
					break;
				default:
					result = PawnIoOpenResult.Failed;
					break;
				}
				return result;
			}
			_handle = safeFileHandle;
			return PawnIoOpenResult.Ok;
		}
	}

	public int LoadModule(ReadOnlySpan<byte> image)
	{
		if (image.Length == 0 || image.Length > 1048576)
		{
			return -1073741811;
		}
		lock (_sync)
		{
			long information;
			return Ioctl(2712805508u, image.ToArray(), null, out information);
		}
	}

	public int Execute(string function, ReadOnlySpan<ulong> input, Span<ulong> output, out int returnedCells)
	{
		returnedCells = 0;
		if (output.Length > 64 || !PawnIoCells.TryBuildExecuteInput(function, input, out byte[] buffer))
		{
			return -1073741811;
		}
		byte[] array = ((output.Length > 0) ? new byte[output.Length * 8] : null);
		int num;
		long information;
		lock (_sync)
		{
			num = Ioctl(2712805636u, buffer, array, out information);
		}
		if (num >= 0 && array != null)
		{
			PawnIoCells.CellsFromBytes(array, output);
			returnedCells = (int)Math.Clamp(information / 8, 0L, output.Length);
		}
		return num;
	}

	public void Close()
	{
		lock (_sync)
		{
			try
			{
				_handle?.Dispose();
			}
			catch
			{
			}
			_handle = null;
		}
	}

	public void Dispose()
	{
		Close();
	}

	private int Ioctl(uint code, byte[]? input, byte[]? output, out long information)
	{
		information = 0L;
		SafeFileHandle handle = _handle;
		if (handle == null || handle.IsInvalid || handle.IsClosed)
		{
			return -1073741816;
		}
		nint num = Marshal.AllocHGlobal(2 * IntPtr.Size);
		GCHandle gCHandle = default;
		GCHandle gCHandle2 = default;
		try
		{
			Marshal.WriteIntPtr(num, 0, IntPtr.Zero);
			Marshal.WriteIntPtr(num, IntPtr.Size, IntPtr.Zero);
			if (input != null && input.Length > 0)
			{
				gCHandle = GCHandle.Alloc(input, GCHandleType.Pinned);
			}
			if (output != null && output.Length > 0)
			{
				gCHandle2 = GCHandle.Alloc(output, GCHandleType.Pinned);
			}
			int num2 = NtDeviceIoControlFile(handle, IntPtr.Zero, IntPtr.Zero, IntPtr.Zero, num, code, gCHandle.IsAllocated ? gCHandle.AddrOfPinnedObject() : IntPtr.Zero, (uint)(input?.Length ?? 0), gCHandle2.IsAllocated ? gCHandle2.AddrOfPinnedObject() : IntPtr.Zero, (uint)(output?.Length ?? 0));
			if (num2 == 259)
			{
				WaitForSingleObject(handle, uint.MaxValue);
				num2 = Marshal.ReadInt32(num);
			}
			else if (num2 >= 0)
			{
				int num3 = Marshal.ReadInt32(num);
				if (num3 < 0)
				{
					num2 = num3;
				}
			}
			if (num2 >= 0)
			{
				information = Marshal.ReadIntPtr(num, IntPtr.Size);
			}
			return num2;
		}
		catch
		{
			return -1073741823;
		}
		finally
		{
			if (gCHandle.IsAllocated)
			{
				gCHandle.Free();
			}
			if (gCHandle2.IsAllocated)
			{
				gCHandle2.Free();
			}
			Marshal.FreeHGlobal(num);
		}
	}

	[DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	private static extern SafeFileHandle CreateFileW(string name, uint access, uint share, nint security, uint disposition, uint flags, nint template);

	[DllImport("ntdll.dll")]
	private static extern int NtDeviceIoControlFile(SafeFileHandle file, nint evt, nint apc, nint apcContext, nint ioStatusBlock, uint ioControlCode, nint inBuffer, uint inLength, nint outBuffer, uint outLength);

	[DllImport("kernel32.dll", SetLastError = true)]
	private static extern uint WaitForSingleObject(SafeFileHandle handle, uint milliseconds);
}
