using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices;
using System.Security;
using System.Threading;
using Microsoft.Win32;
using Microsoft.Win32.SafeHandles;
using ONYX.Rgb;

namespace ONYX.NetworkHelper.Lighting.Transports;

internal sealed class RyujinLinkWin32 : IRyujinLink, IDisposable
{
	private sealed class BulkOut : IDisposable
	{
		private struct PipeInfo
		{
			public int PipeType;

			public byte PipeId;

			public ushort MaximumPacketSize;

			public byte Interval;
		}

		private readonly SafeFileHandle _file;

		private nint _iface;

		[DllImport("winusb.dll", SetLastError = true)]
		private static extern bool WinUsb_Initialize(SafeFileHandle device, out nint iface);

		[DllImport("winusb.dll", SetLastError = true)]
		private static extern bool WinUsb_Free(nint iface);

		[DllImport("winusb.dll", SetLastError = true)]
		private static extern bool WinUsb_QueryPipe(nint iface, byte alt, byte index, out PipeInfo info);

		[DllImport("winusb.dll", SetLastError = true)]
		private static extern bool WinUsb_SetPipePolicy(nint iface, byte pipe, uint policy, uint len, ref uint value);

		[DllImport("winusb.dll", SetLastError = true)]
		private static extern bool WinUsb_WritePipe(nint iface, byte pipe, byte[] buf, uint len, out uint done, nint ov);

		private BulkOut(SafeFileHandle f, nint iface)
		{
			_file = f;
			_iface = iface;
		}

		public static BulkOut? Open(string path, out int error, out string stage)
		{
			RgbHardwareGuard.OnConstruct("winusb");
			error = 0;
			stage = "create_file";
			SafeFileHandle safeFileHandle = HidNative.CreateFileW(path, 3221225472u, 3u, IntPtr.Zero, 3u, 1073741952u, IntPtr.Zero);
			if (safeFileHandle.IsInvalid)
			{
				error = Marshal.GetLastWin32Error();
				safeFileHandle.Dispose();
				return null;
			}
			stage = "winusb_initialize";
			if (!WinUsb_Initialize(safeFileHandle, out var iface))
			{
				error = Marshal.GetLastWin32Error();
				safeFileHandle.Dispose();
				return null;
			}
			stage = "bulk_out_01";
			BulkOut bulkOut = new BulkOut(safeFileHandle, iface);
			bool flag = false;
			byte b = 0;
			PipeInfo info;
			while (b < 8 && WinUsb_QueryPipe(iface, 0, b, out info))
			{
				if (info.PipeId == 1 && info.PipeType == 2)
				{
					flag = true;
				}
				b++;
			}
			if (!flag)
			{
				error = -1;
				bulkOut.Dispose();
				return null;
			}
			uint value = 5000u;
			stage = "pipe_timeout";
			if (!WinUsb_SetPipePolicy(iface, 1, 3u, 4u, ref value))
			{
				error = Marshal.GetLastWin32Error();
				bulkOut.Dispose();
				return null;
			}
			stage = "ok";
			return bulkOut;
		}

		public bool Write(byte[] data)
		{
			if (_iface != IntPtr.Zero && WinUsb_WritePipe(_iface, 1, data, (uint)data.Length, out var done, IntPtr.Zero))
			{
				return done == data.Length;
			}
			return false;
		}

		public void Dispose()
		{
			if (_iface != IntPtr.Zero)
			{
				WinUsb_Free(_iface);
				_iface = IntPtr.Zero;
			}
			_file.Dispose();
		}
	}

	private static readonly Guid KnownGuid = new Guid("6de38b4b-569d-47f4-830e-6e84b65f0b50");

	private const byte OutPipe = 1;

	private const int MaxListChars = 65536;

	private readonly IHidBackend _hid;

	private readonly BulkOut? _bulk;

	private readonly byte[] _in;

	private RyujinLinkWin32(IHidBackend hid, BulkOut? bulk)
	{
		_hid = hid;
		_bulk = bulk;
		_in = new byte[Math.Max(65, hid.Info.InputLen)];
	}

	public static RyujinOpen Open()
	{
		return Open(bulkToo: true);
	}

	public static RyujinOpen OpenHid()
	{
		return Open(bulkToo: false);
	}

	private static RyujinOpen Open(bool bulkToo)
	{
		RgbHardwareGuard.OnConstruct("ryujin");
		HidCandidate? hidCandidate = null;
		RyujinModel model = null;
		foreach (HidCandidate item in new WinHidEnumerator().Enumerate())
		{
			if (item.Vid == 2821 && item.UsagePage == 65394)
			{
				RyujinModel ryujinModel = RyujinModel.ByPid(item.Pid);
				if ((object)ryujinModel != null)
				{
					hidCandidate = item;
					model = ryujinModel;
					break;
				}
			}
		}
		if (!hidCandidate.HasValue || (object)model == null)
		{
			return new RyujinOpen(null, "none", "");
		}
		BulkOut bulkOut = null;
		if (bulkToo)
		{
			IReadOnlyList<string> paths = FindBulkPaths(model.Pid);
			bulkOut = RyujinBulkDiscovery.Open(paths, (string path) => (Link: BulkOut.Open(path, out int error2, out string stage2), Error: error2, Stage: stage2), (int attempt, int code, string step) =>
			{
				RgbLog.Info("lcd bulk open pid=" + model.Pid.ToString("x4") + " candidate=" + attempt + "/" + paths.Count + " stage=" + step + " error=" + code);
			}, out int error, out string stage);
			if (bulkOut == null)
			{
				bool flag = ((error == 5 || error == 32) ? true : false);
				return new RyujinOpen(null, flag ? "busy" : "error", "pid=" + model.Pid.ToString("x4") + " stage=" + stage + " error=" + error + " candidates=" + paths.Count, model);
			}
		}
		WinHidBackend winHidBackend = new WinHidBackend(hidCandidate.Value);
		if (!winHidBackend.IsOpen || winHidBackend.Info.OutputLen < 64)
		{
			string why = "hid " + winHidBackend.OpenError;
			winHidBackend.Dispose();
			bulkOut?.Dispose();
			return new RyujinOpen(null, "error", why, model);
		}
		return new RyujinOpen(new RyujinLinkWin32(winHidBackend, bulkOut), "ok", "", model);
	}

	public bool Send(byte[] report)
	{
		byte[] array = new byte[_hid.Info.OutputLen];
		Array.Copy(report, array, Math.Min(report.Length, array.Length));
		return _hid.Write(array);
	}

	public byte[]? Read(int timeoutMs)
	{
		long num = Environment.TickCount64 + Math.Max(1, timeoutMs);
		int num2 = 0;
		while (true)
		{
			long num3 = num - Environment.TickCount64;
			if (num3 <= 0)
			{
				return null;
			}
			long tickCount = Environment.TickCount64;
			num2 = _hid.Read(_in, (int)Math.Min(num3, 5000L));
			if (num2 > 0)
			{
				break;
			}
			if (_hid is WinHidBackend { IsOpen: false })
			{
				return null;
			}
			if (Environment.TickCount64 - tickCount < 50)
			{
				Thread.Sleep(50);
			}
		}
		byte[] array = new byte[Math.Min(num2, _in.Length)];
		Array.Copy(_in, array, array.Length);
		return array;
	}

	public bool Bulk(byte[] chunk)
	{
		if (_bulk != null)
		{
			return _bulk.Write(chunk);
		}
		return false;
	}

	public void Dispose()
	{
		_hid.Dispose();
		_bulk?.Dispose();
	}

	private static IReadOnlyList<string> FindBulkPaths(ushort pid)
	{
		List<Guid> list = RegistryGuids(pid);
		list.Add(KnownGuid);
		return RyujinBulkDiscovery.Paths(pid, list, List);
	}

	private static List<Guid> RegistryGuids(ushort pid)
	{
		List<Guid> list = new List<Guid>();
		try
		{
			using RegistryKey registryKey = Registry.LocalMachine.OpenSubKey("SYSTEM\\CurrentControlSet\\Enum\\USB\\VID_0B05&PID_" + pid.ToString("X4") + "&MI_00", writable: false);
			if (registryKey == null)
			{
				return list;
			}
			string[] subKeyNames = registryKey.GetSubKeyNames();
			foreach (string name in subKeyNames)
			{
				using RegistryKey registryKey2 = registryKey.OpenSubKey(name, writable: false);
				using RegistryKey registryKey3 = registryKey2?.OpenSubKey("Device Parameters", writable: false);
				foreach (Guid item in RyujinBulkDiscovery.Guids(registryKey2?.GetValue("DeviceInterfaceGUIDs"), registryKey2?.GetValue("DeviceInterfaceGUID"), registryKey3?.GetValue("DeviceInterfaceGUIDs"), registryKey3?.GetValue("DeviceInterfaceGUID")))
				{
					if (!list.Contains(item))
					{
						list.Add(item);
					}
				}
			}
		}
		catch (Exception ex) when ((ex is SecurityException || ex is UnauthorizedAccessException || ex is IOException) ? true : false)
		{
			RgbLog.Once("lcd:reg", "lcd: registry " + ex.GetType().Name);
		}
		return list;
	}

	private static IReadOnlyList<string> List(Guid guid)
	{
		for (int i = 0; i < 3; i++)
		{
			if (HidNative.CM_Get_Device_Interface_List_SizeW(out var length, ref guid, null, 0) != 0 || length <= 1 || length > 65536)
			{
				return Array.Empty<string>();
			}
			char[] array = new char[length];
			switch (HidNative.CM_Get_Device_Interface_ListW(ref guid, null, array, length, 0))
			{
			case 0:
				return HidPathParse.SplitMultiSz(array);
			default:
				return Array.Empty<string>();
			case 26:
				break;
			}
		}
		return Array.Empty<string>();
	}
}
