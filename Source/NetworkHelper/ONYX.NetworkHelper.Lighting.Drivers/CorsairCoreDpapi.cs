using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using ONYX.Rgb;

namespace ONYX.NetworkHelper.Lighting.Drivers;

internal sealed class CorsairCoreDpapi : ICorsairCoreCipher
{
	private struct Blob
	{
		internal int Size;

		internal nint Data;
	}

	internal CorsairCoreDpapi()
	{
		RgbHardwareGuard.OnConstruct("corsair-core-journal-dpapi");
	}

	public byte[] Protect(byte[] plain)
	{
		return Transform(plain, protect: true);
	}

	public byte[] Unprotect(byte[] encrypted)
	{
		return Transform(encrypted, protect: false);
	}

	private static byte[] Transform(byte[] bytes, bool protect)
	{
		int num = bytes.Length;
		if ((num < 1 || num > 16384) ? true : false)
		{
			throw new InvalidDataException("commander_core_dpapi_size");
		}
		Blob input = new Blob
		{
			Size = bytes.Length,
			Data = Marshal.AllocHGlobal(bytes.Length)
		};
		Blob output = default;
		try
		{
			Marshal.Copy(bytes, 0, input.Data, bytes.Length);
			bool flag = !(protect ? CryptProtectData(ref input, null, IntPtr.Zero, IntPtr.Zero, IntPtr.Zero, 1u, out output) : CryptUnprotectData(ref input, IntPtr.Zero, IntPtr.Zero, IntPtr.Zero, IntPtr.Zero, 1u, out output));
			if (!flag)
			{
				num = output.Size;
				bool flag2 = ((num < 1 || num > 16384) ? true : false);
				flag = flag2;
			}
			if (flag)
			{
				throw new CryptographicException("commander_core_dpapi_failed");
			}
			byte[] array = new byte[output.Size];
			Marshal.Copy(output.Data, array, 0, array.Length);
			return array;
		}
		finally
		{
			Marshal.FreeHGlobal(input.Data);
			if (output.Data != IntPtr.Zero)
			{
				LocalFree(output.Data);
			}
		}
	}

	[DllImport("crypt32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	private static extern bool CryptProtectData(ref Blob input, string? description, nint entropy, nint reserved, nint prompt, uint flags, out Blob output);

	[DllImport("crypt32.dll", SetLastError = true)]
	private static extern bool CryptUnprotectData(ref Blob input, nint description, nint entropy, nint reserved, nint prompt, uint flags, out Blob output);

	[DllImport("kernel32.dll")]
	private static extern nint LocalFree(nint memory);
}
