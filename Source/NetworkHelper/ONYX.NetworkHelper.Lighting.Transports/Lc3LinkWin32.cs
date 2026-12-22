using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Security;
using System.Text;
using Microsoft.Win32;
using Microsoft.Win32.SafeHandles;
using ONYX.Rgb;

namespace ONYX.NetworkHelper.Lighting.Transports;

internal sealed class Lc3LinkWin32 : IRyujinLink, IDisposable
{
	private sealed class BulkOut : IDisposable
	{
		private struct PipeInfo
		{
			public int Type;

			public byte Address;

			public ushort PacketSize;

			public byte Interval;
		}

		[StructLayout(LayoutKind.Sequential, Pack = 1)]
		private struct InterfaceInfo
		{
			public byte Length;

			public byte Type;

			public byte Number;

			public byte Alternate;

			public byte EndpointCount;

			public byte Class;

			public byte Subclass;

			public byte Protocol;

			public byte StringIndex;
		}

		private readonly SafeFileHandle _file;

		private nint _interface;

		[DllImport("winusb.dll", SetLastError = true)]
		private static extern bool WinUsb_Initialize(SafeFileHandle file, out nint iface);

		[DllImport("winusb.dll", SetLastError = true)]
		private static extern bool WinUsb_Free(nint iface);

		[DllImport("winusb.dll", SetLastError = true)]
		private static extern bool WinUsb_GetDescriptor(nint iface, byte type, byte index, ushort language, [Out] byte[] data, uint length, out uint returned);

		[DllImport("winusb.dll", SetLastError = true)]
		private static extern bool WinUsb_QueryInterfaceSettings(nint iface, byte alternate, out InterfaceInfo info);

		[DllImport("winusb.dll", SetLastError = true)]
		private static extern bool WinUsb_QueryPipe(nint iface, byte alternate, byte index, out PipeInfo info);

		[DllImport("winusb.dll", SetLastError = true)]
		private static extern bool WinUsb_SetPipePolicy(nint iface, byte pipe, uint policy, uint length, ref uint value);

		[DllImport("winusb.dll", SetLastError = true)]
		private static extern bool WinUsb_WritePipe(nint iface, byte pipe, byte[] data, uint length, out uint transferred, nint overlapped);

		private BulkOut(SafeFileHandle file, nint iface)
		{
			_file = file;
			_interface = iface;
		}

		internal static BulkOut? Open(string path, out int error, out string stage)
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
			nint iface = IntPtr.Zero;
			bool flag = false;
			try
			{
				stage = "winusb_initialize";
				if (!WinUsb_Initialize(safeFileHandle, out iface))
				{
					error = Marshal.GetLastWin32Error();
					return null;
				}
				stage = "device_identity";
				byte[] array = new byte[18];
				if (!WinUsb_GetDescriptor(iface, 1, 0, 0, array, 18u, out var returned))
				{
					error = Marshal.GetLastWin32Error();
					return null;
				}
				if (!Lc3Discovery.DeviceDescriptorMatches(array, returned))
				{
					error = -2;
					return null;
				}
				stage = "interface_identity";
				if (!WinUsb_QueryInterfaceSettings(iface, 0, out var info))
				{
					error = Marshal.GetLastWin32Error();
					return null;
				}
				if (info.Length != 9 || info.Type != 4 || info.Number != 0 || info.Alternate != 0 || info.Class != byte.MaxValue || info.EndpointCount != 2)
				{
					error = -2;
					return null;
				}
				stage = "bulk_endpoints_02_82";
				bool flag2 = false;
				bool flag3 = false;
				for (byte b = 0; b < info.EndpointCount; b++)
				{
					if (!WinUsb_QueryPipe(iface, 0, b, out var info2))
					{
						error = Marshal.GetLastWin32Error();
						return null;
					}
					flag2 |= Lc3Discovery.BulkPipeMatches(info2.Address, info2.Type, info2.PacketSize, input: false);
					flag3 |= Lc3Discovery.BulkPipeMatches(info2.Address, info2.Type, info2.PacketSize, input: true);
				}
				if (!flag2 || !flag3)
				{
					error = -2;
					return null;
				}
				stage = "pipe_timeout";
				uint value = 10000u;
				if (!WinUsb_SetPipePolicy(iface, 2, 3u, 4u, ref value))
				{
					error = Marshal.GetLastWin32Error();
					return null;
				}
				BulkOut result = new BulkOut(safeFileHandle, iface);
				flag = true;
				stage = "ok";
				return result;
			}
			finally
			{
				if (!flag)
				{
					if (iface != IntPtr.Zero)
					{
						WinUsb_Free(iface);
					}
					safeFileHandle.Dispose();
				}
			}
		}

		internal bool Write(byte[] data)
		{
			if (_interface == IntPtr.Zero)
			{
				return false;
			}
			bool flag = WinUsb_WritePipe(_interface, 2, data, (uint)data.Length, out var transferred, IntPtr.Zero);
			if (!flag || transferred != data.Length)
			{
				RgbLog.Once("lcd:lc3:bulk_write", $"lcd lc3 bulk write failed error={((!flag) ? Marshal.GetLastWin32Error() : 0)} requested={data.Length} completed={transferred}");
			}
			if (flag)
			{
				return transferred == data.Length;
			}
			return false;
		}

		public void Dispose()
		{
			if (_interface != IntPtr.Zero)
			{
				WinUsb_Free(_interface);
				_interface = IntPtr.Zero;
			}
			_file.Dispose();
		}
	}

	private const int MaxListChars = 65536;

	private readonly IHidBackend _hid;

	private readonly BulkOut? _bulk;

	private readonly byte[] _input = new byte[65];

	private Lc3LinkWin32(IHidBackend hid, BulkOut? bulk)
	{
		_hid = hid;
		_bulk = bulk;
	}

	public static Lc3Open Open()
	{
		return Open(bulkToo: true);
	}

	public static Lc3Open OpenHid()
	{
		return Open(bulkToo: false);
	}

	private static Lc3Open Open(bool bulkToo)
	{
		RgbHardwareGuard.OnConstruct("lc3");
		IReadOnlyList<HidCandidate> readOnlyList = new WinHidEnumerator().Enumerate();
		HidCandidate? hidCandidate = Lc3Discovery.SelectHid(readOnlyList, out string state);
		foreach (HidCandidate item in readOnlyList.Where((HidCandidate c) => c.Vid == 2821 && c.Pid == 6991))
		{
			RgbLog.Once("lcd:lc3:descriptor:" + item.Path, $"lcd lc3 descriptor pid=1b4f mi={item.Interface} usage={item.UsagePage:x4}/{item.Usage:x4} in={item.InputLen} out={item.OutputLen} feature={item.FeatureLen}");
		}
		if (hidCandidate.HasValue)
		{
			HidCandidate valueOrDefault = hidCandidate.GetValueOrDefault();
			WinHidBackend winHidBackend = new WinHidBackend(valueOrDefault);
			if (!winHidBackend.IsOpen)
			{
				int openError = winHidBackend.OpenError;
				winHidBackend.Dispose();
				bool flag = ((openError == 5 || openError == 32) ? true : false);
				return new Lc3Open(null, flag ? "busy" : "error", "pid=1b4f stage=hid_open error=" + openError);
			}
			BulkOut bulkOut = null;
			bool flag2 = false;
			try
			{
				List<Guid> list = RegistryGuids();
				string text = "pid=1b4f hid=65/65 bulk=not_requested registered_guids=" + list.Count;
				if (bulkToo)
				{
					string parent = CompositeParent(valueOrDefault.Path);
					if (parent.Length == 0)
					{
						return new Lc3Open(null, "unsupported", "pid=1b4f stage=bulk_pair reason=hid_parent_unavailable");
					}
					string[] array = (from path2 in list.SelectMany(List).Where(Lc3Discovery.IsBulkPath).Distinct(StringComparer.OrdinalIgnoreCase)
						where Lc3Discovery.SamePhysicalDevice(parent, CompositeParent(path2))
						select path2).ToArray();
					int num = 0;
					string value = "no_bulk_interface";
					string[] array2 = array;
					foreach (string path in array2)
					{
						if (Lc3Discovery.SamePhysicalDevice(parent, CompositeParent(path)))
						{
							bulkOut = BulkOut.Open(path, out int error, out string stage);
							if (bulkOut != null)
							{
								break;
							}
							RgbLog.Info($"lcd lc3 bulk open stage={stage} error={error} candidates={array.Length}");
							if ((num != 5 && num != 32) || 1 == 0)
							{
								num = error;
								value = stage;
							}
						}
					}
					if (bulkOut == null)
					{
						bool flag = ((num == 5 || num == 32) ? true : false);
						return new Lc3Open(null, flag ? "busy" : "unsupported", $"pid=1b4f stage={value} error={num} registered_guids={list.Count} same_device_candidates={array.Length}");
					}
					text = "pid=1b4f hid=65/65 bulk=02/82 packet=512 physical_pair=verified";
				}
				RgbLog.Once("lcd:lc3:opened:" + text, "lcd lc3 transport " + text);
				Lc3Open result = new Lc3Open(new Lc3LinkWin32(winHidBackend, bulkOut), "ok", text);
				flag2 = true;
				return result;
			}
			finally
			{
				if (!flag2)
				{
					winHidBackend.Dispose();
					bulkOut?.Dispose();
				}
			}
		}
		return new Lc3Open(null, state, (state == "none") ? "" : ("pid=1b4f stage=hid_selection reason=" + state));
	}

	public bool Send(byte[] report)
	{
		if (!Lc3LcdProtocol.Allowed(report))
		{
			RgbLog.Once("lcd:lc3:command_guard", "lcd lc3 rejected command outside LCD allowlist");
			return false;
		}
		bool flag = _hid.Write(report);
		if (!flag)
		{
			RgbLog.Once("lcd:lc3:write:" + report[1], $"lcd lc3 HID write failed command={report[1]:x2}");
		}
		return flag;
	}

	public byte[]? Read(int timeoutMs)
	{
		long num = Environment.TickCount64 + Math.Clamp(timeoutMs, 1, 30000);
		long tickCount;
		int num3;
		do
		{
			long num2 = num - Environment.TickCount64;
			if (num2 <= 0)
			{
				if (timeoutMs >= 100)
				{
					RgbLog.Once("lcd:lc3:read_timeout", "lcd lc3 HID read deadline expired");
				}
				return null;
			}
			tickCount = Environment.TickCount64;
			num3 = (int)Math.Min(num2, 5000L);
			int num4 = _hid.Read(_input, num3);
			if (num4 > _input.Length)
			{
				RgbLog.Once("lcd:lc3:read_length", "lcd lc3 HID response exceeds admitted report size");
				return null;
			}
			if (num4 > 0)
			{
				return _input.AsSpan(0, num4).ToArray();
			}
		}
		while (Environment.TickCount64 - tickCount + 10 >= num3);
		RgbLog.Once("lcd:lc3:read_failure", "lcd lc3 HID read failed before deadline");
		return null;
	}

	public bool Bulk(byte[] chunk)
	{
		int num = chunk.Length;
		if (num > 0 && num <= 4096 && _bulk != null)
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

	private static List<Guid> RegistryGuids()
	{
		List<Guid> list = new List<Guid>();
		try
		{
			using RegistryKey registryKey = Registry.LocalMachine.OpenSubKey("SYSTEM\\CurrentControlSet\\Enum\\USB\\VID_0B05&PID_1B4F&MI_00", writable: false);
			if (registryKey == null)
			{
				return list;
			}
			string[] subKeyNames = registryKey.GetSubKeyNames();
			foreach (string name in subKeyNames)
			{
				using RegistryKey registryKey2 = registryKey.OpenSubKey(name, writable: false);
				using RegistryKey registryKey3 = registryKey2?.OpenSubKey("Device Parameters", writable: false);
				string source = (registryKey2?.GetValue("Service") as string) ?? "none";
				source = new string(source.Where((char ch) =>
				{
					bool flag = char.IsAsciiLetterOrDigit(ch);
					if (!flag)
					{
						bool flag2 = ((ch == '-' || ch == '.' || ch == '_') ? true : false);
						flag = flag2;
					}
					return flag;
				}).Take(64).ToArray());
				Guid[] array = RyujinBulkDiscovery.Guids(registryKey2?.GetValue("DeviceInterfaceGUIDs"), registryKey2?.GetValue("DeviceInterfaceGUID"), registryKey3?.GetValue("DeviceInterfaceGUIDs"), registryKey3?.GetValue("DeviceInterfaceGUID")).ToArray();
				RgbLog.Once("lcd:lc3:driver:" + source + ":" + array.Length, $"lcd lc3 bulk registry service={source} registered_guids={array.Length}");
				list.AddRange(array);
			}
		}
		catch (Exception ex) when ((ex is SecurityException || ex is UnauthorizedAccessException || ex is IOException) ? true : false)
		{
			RgbLog.Once("lcd:lc3:registry", "lcd lc3 registry unavailable " + ex.GetType().Name);
		}
		return list.Distinct().ToList();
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

	[DllImport("cfgmgr32.dll")]
	private static extern int CM_Get_Parent(out uint parent, uint child, int flags);

	[DllImport("cfgmgr32.dll", CharSet = CharSet.Unicode)]
	private static extern int CM_Get_Device_IDW(uint devInst, [Out] StringBuilder buffer, int bufferLength, int flags);

	private static string CompositeParent(string path)
	{
		HidNative.DevPropKey propertyKey = HidNative.DevpkeyDeviceInstanceId;
		byte[] array = new byte[2048];
		int bufferSize = array.Length;
		bool flag = HidNative.CM_Get_Device_Interface_PropertyW(path, ref propertyKey, out var propertyType, array, ref bufferSize, 0) != 0 || propertyType != 18;
		if (!flag)
		{
			bool flag2 = ((bufferSize < 2 || bufferSize > 2048) ? true : false);
			flag = flag2;
		}
		if (flag || (bufferSize & 1) != 0)
		{
			return "";
		}
		string deviceId = Encoding.Unicode.GetString(array, 0, bufferSize).TrimEnd('\0');
		if (HidNative.CM_Locate_DevNodeW(out var devInst, deviceId, 0) != 0)
		{
			return "";
		}
		for (int i = 0; i < 8; i++)
		{
			StringBuilder stringBuilder = new StringBuilder(512);
			if (CM_Get_Device_IDW(devInst, stringBuilder, stringBuilder.Capacity, 0) != 0)
			{
				return "";
			}
			if (Lc3Discovery.IsCompositeId(stringBuilder.ToString()))
			{
				return stringBuilder.ToString();
			}
			if (CM_Get_Parent(out var parent, devInst, 0) != 0)
			{
				return "";
			}
			devInst = parent;
		}
		return "";
	}
}
