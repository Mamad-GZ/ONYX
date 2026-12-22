using System;
using System.Runtime.InteropServices;
using System.Threading;

namespace ONYX.Rgb;

public sealed class RgbAudioSection : IDisposable
{
	private struct SecurityAttributes
	{
		public int Length;

		public nint Descriptor;

		public int Inherit;
	}

	private const string Sddl = "D:P(A;;GA;;;SY)(A;;0x6;;;IU)";

	private nint _map;

	private nint _view;

	private readonly byte[] _buf = new byte[44];

	private uint _seq;

	private RgbAudio _last;

	private const uint PageReadWrite = 4u;

	private const uint FileMapWrite = 2u;

	private const uint FileMapRead = 4u;

	private RgbAudioSection(nint map, nint view)
	{
		_map = map;
		_view = view;
	}

	public static RgbAudioSection? Create(out string error)
	{
		error = "";
		if (!ConvertStringSecurityDescriptorToSecurityDescriptorW("D:P(A;;GA;;;SY)(A;;0x6;;;IU)", 1u, out var sd, IntPtr.Zero))
		{
			error = "sddl " + Marshal.GetLastWin32Error();
			return null;
		}
		try
		{
			SecurityAttributes sa = new SecurityAttributes
			{
				Length = Marshal.SizeOf<SecurityAttributes>(),
				Descriptor = sd,
				Inherit = 0
			};
			nint num = CreateFileMappingW(new IntPtr(-1), ref sa, 4u, 0u, 44u, RgbAudioShm.Name);
			if (num == IntPtr.Zero)
			{
				error = "create " + Marshal.GetLastWin32Error();
				return null;
			}
			return Map(num, out error);
		}
		finally
		{
			LocalFree(sd);
		}
	}

	public static RgbAudioSection? Open(out string error)
	{
		error = "";
		nint num = OpenFileMappingW(6u, inherit: false, RgbAudioShm.Name);
		if (num == IntPtr.Zero)
		{
			error = "open " + Marshal.GetLastWin32Error();
			return null;
		}
		return Map(num, out error);
	}

	private static RgbAudioSection? Map(nint map, out string error)
	{
		error = "";
		nint num = MapViewOfFile(map, 6u, 0u, 0u, 44u);
		if (num == IntPtr.Zero)
		{
			error = "map " + Marshal.GetLastWin32Error();
			CloseHandle(map);
			return null;
		}
		return new RgbAudioSection(map, num);
	}

	public void Write(in RgbAudio a, long tickMs)
	{
		if (_view != IntPtr.Zero)
		{
			_seq += 2u;
			Marshal.WriteInt32(_view, 8, (int)(_seq | 1));
			Interlocked.MemoryBarrier();
			RgbAudioShm.Write(_buf, _seq | 1, tickMs, in a);
			Marshal.Copy(_buf, 12, _view + 12, 32);
			Marshal.Copy(_buf, 0, _view, 8);
			Interlocked.MemoryBarrier();
			Marshal.WriteInt32(_view, 8, (int)_seq);
		}
	}

	public RgbAudio Read(long nowTickMs)
	{
		if (_view == IntPtr.Zero)
		{
			return RgbAudio.Silent;
		}
		for (int i = 0; i < 3; i++)
		{
			int num = Marshal.ReadInt32(_view, 8);
			Interlocked.MemoryBarrier();
			Marshal.Copy(_view, _buf, 0, 44);
			Interlocked.MemoryBarrier();
			int num2 = Marshal.ReadInt32(_view, 8);
			if (num == num2 && (num & 1) == 0)
			{
				if (!RgbAudioShm.TryParse(_buf, nowTickMs, out var a))
				{
					return _last = RgbAudio.Silent;
				}
				return _last = a;
			}
		}
		return _last;
	}

	public void Dispose()
	{
		if (_view != IntPtr.Zero)
		{
			UnmapViewOfFile(_view);
			_view = IntPtr.Zero;
		}
		if (_map != IntPtr.Zero)
		{
			CloseHandle(_map);
			_map = IntPtr.Zero;
		}
	}

	[DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	private static extern nint CreateFileMappingW(nint file, ref SecurityAttributes sa, uint protect, uint sizeHigh, uint sizeLow, string name);

	[DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	private static extern nint OpenFileMappingW(uint access, bool inherit, string name);

	[DllImport("kernel32.dll", SetLastError = true)]
	private static extern nint MapViewOfFile(nint map, uint access, uint offHigh, uint offLow, nuint bytes);

	[DllImport("kernel32.dll", SetLastError = true)]
	private static extern bool UnmapViewOfFile(nint view);

	[DllImport("kernel32.dll", SetLastError = true)]
	private static extern bool CloseHandle(nint h);

	[DllImport("kernel32.dll")]
	private static extern nint LocalFree(nint h);

	[DllImport("advapi32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	private static extern bool ConvertStringSecurityDescriptorToSecurityDescriptorW(string sddl, uint revision, out nint sd, nint size);
}
