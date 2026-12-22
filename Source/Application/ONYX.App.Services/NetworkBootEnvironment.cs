using System;
using System.Buffers.Binary;
using System.IO;
using System.Runtime.InteropServices;
using Microsoft.Win32.SafeHandles;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services;

internal static class NetworkBootEnvironment
{
	internal static bool IsImageBoot()
	{
		try
		{
			string pathRoot = Path.GetPathRoot(Environment.SystemDirectory);
			if (string.IsNullOrEmpty(pathRoot))
			{
				return false;
			}
			if (pathRoot.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cj(), StringComparison.Ordinal))
			{
				return true;
			}
			string[] array = new string[3]
			{
				pathRoot,
				Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles),
				Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86)
			};
			foreach (string text in array)
			{
				if (!string.IsNullOrEmpty(text) && File.Exists(Path.Combine(text, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EaJ(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eaj())))
				{
					return true;
				}
			}
			using SafeFileHandle safeFileHandle = Open(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EaK() + pathRoot.TrimEnd('\\'));
			if (safeFileHandle.IsInvalid)
			{
				return false;
			}
			byte[] array2 = new byte[4096];
			if (!DeviceIoControl(safeFileHandle, 5636096u, null, 0, array2, array2.Length, out var returned, IntPtr.Zero) || returned < 32)
			{
				return false;
			}
			uint num = BinaryPrimitives.ReadUInt32LittleEndian(array2.AsSpan(0, 4));
			if (num == 0 || num > (returned - 8) / 24)
			{
				return false;
			}
			for (int j = 0; j < num; j++)
			{
				uint num2 = BinaryPrimitives.ReadUInt32LittleEndian(array2.AsSpan(8 + j * 24, 4));
				using SafeFileHandle safeFileHandle2 = Open(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eak() + num2);
				if (!safeFileHandle2.IsInvalid)
				{
					byte[] array3 = new byte[4096];
					if (DeviceIoControl(safeFileHandle2, 2954240u, new byte[12], 12, array3, array3.Length, out var returned2, IntPtr.Zero) && IsImageDescriptor(array3.AsSpan(0, returned2)))
					{
						return true;
					}
				}
			}
		}
		catch
		{
		}
		return false;
	}

	internal static bool IsImageDescriptor(ReadOnlySpan<byte> descriptor)
	{
		if (descriptor.Length < 32)
		{
			return false;
		}
		uint num = BinaryPrimitives.ReadUInt32LittleEndian(descriptor.Slice(28, 4));
		if (num == 9 || num - 14 <= 1)
		{
			return true;
		}
		return false;
	}

	private static SafeFileHandle Open(string path)
	{
		return CreateFile(path, 0u, 3u, IntPtr.Zero, 3u, 0u, IntPtr.Zero);
	}

	[DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	private static extern SafeFileHandle CreateFile(string name, uint access, uint share, nint security, uint creation, uint flags, nint template);

	[DllImport("kernel32.dll", SetLastError = true)]
	[return: MarshalAs(UnmanagedType.Bool)]
	private static extern bool DeviceIoControl(SafeFileHandle handle, uint code, byte[]? input, int inputSize, [Out] byte[] output, int outputSize, out int returned, nint overlapped);
}
