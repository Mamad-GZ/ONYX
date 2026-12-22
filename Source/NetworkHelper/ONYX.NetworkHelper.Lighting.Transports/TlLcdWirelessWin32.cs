using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Security;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using Microsoft.Win32;
using Microsoft.Win32.SafeHandles;
using ONYX.Rgb;

namespace ONYX.NetworkHelper.Lighting.Transports;

internal sealed class TlLcdWirelessWin32 : ITlLcdLink, IDisposable
{
	internal sealed record PresentPath(string Path, string OwnerPhysicalId);

	internal sealed record PnpRecord(string PhysicalId, string InstanceId, string Driver, IReadOnlyList<Guid> RegisteredGuids, IReadOnlyList<PresentPath> Paths, bool Complete = true);

	internal sealed record Candidate(string Id, string PhysicalId, string? Path, string State, string? Why);

	internal sealed record Snapshot(IReadOnlyList<TlLcdEndpoint> Endpoints, Dictionary<string, Candidate> Candidates);

	internal readonly record struct Pipe(byte Address, int Type, ushort PacketSize);

	internal interface IIoBackend : IDisposable
	{
		Pending Create(int capacity);

		bool SetTimeout(byte pipe, int ms, out int error);

		bool Submit(byte pipe, bool write, nint buffer, uint length, nint overlapped, out int error);

		bool Wait(EventWaitHandle signal, int ms);

		bool Complete(nint overlapped, out uint length, out int error);

		void Cancel(nint overlapped);
	}

	internal sealed class Pending : IDisposable
	{
		internal nint Buffer;

		internal nint Overlapped;

		internal readonly EventWaitHandle Signal = new EventWaitHandle(initialState: false, EventResetMode.ManualReset);

		internal bool Disposed;

		internal Pending(int capacity)
		{
			try
			{
				Buffer = Marshal.AllocHGlobal(capacity);
				Overlapped = Marshal.AllocHGlobal(Marshal.SizeOf<Native.Overlapped>());
				Marshal.StructureToPtr(new Native.Overlapped
				{
					Event = Signal.SafeWaitHandle.DangerousGetHandle()
				}, Overlapped, fDeleteOld: false);
			}
			catch
			{
				Dispose();
				throw;
			}
		}

		public void Dispose()
		{
			if (!Disposed)
			{
				Disposed = true;
				if (Overlapped != IntPtr.Zero)
				{
					Marshal.FreeHGlobal(Overlapped);
				}
				if (Buffer != IntPtr.Zero)
				{
					Marshal.FreeHGlobal(Buffer);
				}
				Overlapped = (Buffer = IntPtr.Zero);
				Signal.Dispose();
			}
		}
	}

	private sealed class NativeIo(SafeFileHandle file, SafeUsbHandle usb) : IIoBackend, IDisposable
	{
		public Pending Create(int capacity)
		{
			return new Pending(capacity);
		}

		public bool SetTimeout(byte pipe, int ms, out int error)
		{
			uint value = (uint)ms;
			bool flag = Native.WinUsb_SetPipePolicy(usb, pipe, 3u, 4u, ref value) != 0;
			error = ((!flag) ? Marshal.GetLastWin32Error() : 0);
			return flag;
		}

		public bool Submit(byte pipe, bool write, nint buffer, uint length, nint overlapped, out int error)
		{
			bool flag = ((pipe == 0 && !write && length == 1) ? Native.WinUsb_ControlTransfer(usb, new Native.SetupPacket
			{
				Type = 128,
				Request = 8,
				Length = 1
			}, buffer, 1u, IntPtr.Zero, overlapped) : (write ? Native.WinUsb_WritePipe(usb, pipe, buffer, length, IntPtr.Zero, overlapped) : Native.WinUsb_ReadPipe(usb, pipe, buffer, length, IntPtr.Zero, overlapped))) != 0;
			error = ((!flag) ? Marshal.GetLastWin32Error() : 0);
			return flag;
		}

		public bool Wait(EventWaitHandle signal, int ms)
		{
			return signal.WaitOne(ms);
		}

		public bool Complete(nint overlapped, out uint length, out int error)
		{
			bool flag = Native.WinUsb_GetOverlappedResult(usb, overlapped, out length, 0) != 0;
			error = ((!flag) ? Marshal.GetLastWin32Error() : 0);
			return flag;
		}

		public void Cancel(nint overlapped)
		{
			Native.CancelIoEx(file, overlapped);
		}

		public void Dispose()
		{
			usb.Dispose();
			file.Dispose();
		}
	}

	private sealed class SafeUsbHandle : SafeHandleZeroOrMinusOneIsInvalid
	{
		private SafeUsbHandle()
			: base(ownsHandle: true)
		{
		}

		protected override bool ReleaseHandle()
		{
			return Native.WinUsb_Free(handle) != 0;
		}
	}

	private static class Native
	{
		internal struct DevPropKey(Guid fmt, uint pid)
		{
			public Guid Format = fmt;

			public uint Id = pid;
		}

		internal struct Overlapped
		{
			internal nuint Internal;

			internal nuint InternalHigh;

			internal uint Offset;

			internal uint OffsetHigh;

			internal nint Event;
		}

		[StructLayout(LayoutKind.Sequential, Pack = 1)]
		internal struct Interface
		{
			internal byte Length;

			internal byte Type;

			internal byte Number;

			internal byte Alternate;

			internal byte Endpoints;

			internal byte Class;

			internal byte Subclass;

			internal byte Protocol;

			internal byte String;
		}

		[StructLayout(LayoutKind.Sequential, Pack = 1)]
		internal struct SetupPacket
		{
			internal byte Type;

			internal byte Request;

			internal ushort Value;

			internal ushort Index;

			internal ushort Length;
		}

		internal struct PipeInfo
		{
			internal int Type;

			internal byte Id;

			internal ushort PacketSize;

			internal byte Interval;
		}

		[DllImport("cfgmgr32.dll", CharSet = CharSet.Unicode)]
		internal static extern uint CM_Get_Device_ID_List_SizeW(out uint size, string filter, uint flags);

		[DllImport("cfgmgr32.dll", CharSet = CharSet.Unicode)]
		internal static extern uint CM_Get_Device_ID_ListW(string filter, [Out] char[] buffer, uint length, uint flags);

		[DllImport("cfgmgr32.dll", CharSet = CharSet.Unicode)]
		internal static extern uint CM_Locate_DevNodeW(out uint node, string id, uint flags);

		[DllImport("cfgmgr32.dll")]
		internal static extern uint CM_Get_Parent(out uint parent, uint child, uint flags);

		[DllImport("cfgmgr32.dll", CharSet = CharSet.Unicode)]
		internal static extern uint CM_Get_Device_IDW(uint node, [Out] char[] buffer, uint length, uint flags);

		[DllImport("cfgmgr32.dll", CharSet = CharSet.Unicode)]
		internal static extern uint CM_Get_Device_Interface_List_SizeW(out uint length, ref Guid guid, string? id, uint flags);

		[DllImport("cfgmgr32.dll", CharSet = CharSet.Unicode)]
		internal static extern uint CM_Get_Device_Interface_ListW(ref Guid guid, string? id, [Out] char[] buffer, uint length, uint flags);

		[DllImport("cfgmgr32.dll", CharSet = CharSet.Unicode)]
		internal static extern uint CM_Get_Device_Interface_PropertyW(string path, ref DevPropKey key, out uint type, [Out] byte[] data, ref uint length, uint flags);

		[DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
		internal static extern SafeFileHandle CreateFileW(string path, uint access, uint share, nint security, uint create, uint flags, nint template);

		[DllImport("kernel32.dll", SetLastError = true)]
		internal static extern int CancelIoEx(SafeFileHandle file, nint overlapped);

		[DllImport("winusb.dll", SetLastError = true)]
		internal static extern int WinUsb_Initialize(SafeFileHandle file, out SafeUsbHandle usb);

		[DllImport("winusb.dll", SetLastError = true)]
		internal static extern int WinUsb_Free(nint usb);

		[DllImport("winusb.dll", SetLastError = true)]
		internal static extern int WinUsb_GetDescriptor(SafeUsbHandle usb, byte type, byte index, ushort language, [Out] byte[] data, uint length, out uint actual);

		[DllImport("winusb.dll", SetLastError = true)]
		internal static extern int WinUsb_GetCurrentAlternateSetting(SafeUsbHandle usb, out byte setting);

		[DllImport("winusb.dll", SetLastError = true)]
		internal static extern int WinUsb_QueryInterfaceSettings(SafeUsbHandle usb, byte alternate, out Interface info);

		[DllImport("winusb.dll", SetLastError = true)]
		internal static extern int WinUsb_ControlTransfer(SafeUsbHandle usb, SetupPacket setup, nint buffer, uint length, nint transferred, nint overlapped);

		[DllImport("winusb.dll", SetLastError = true)]
		internal static extern int WinUsb_QueryPipe(SafeUsbHandle usb, byte alternate, byte index, out PipeInfo info);

		[DllImport("winusb.dll", SetLastError = true)]
		internal static extern int WinUsb_SetPipePolicy(SafeUsbHandle usb, byte pipe, uint policy, uint size, ref uint value);

		[DllImport("winusb.dll", SetLastError = true)]
		internal static extern int WinUsb_WritePipe(SafeUsbHandle usb, byte pipe, nint buffer, uint length, nint transferred, nint overlapped);

		[DllImport("winusb.dll", SetLastError = true)]
		internal static extern int WinUsb_ReadPipe(SafeUsbHandle usb, byte pipe, nint buffer, uint length, nint transferred, nint overlapped);

		[DllImport("winusb.dll", SetLastError = true)]
		internal static extern int WinUsb_GetOverlappedResult(SafeUsbHandle usb, nint overlapped, out uint actual, int wait);
	}

	private const int MaxListChars = 131072;

	private const int TimeoutMs = 2000;

	private const int IoPending = 997;

	private const int IoIncomplete = 996;

	private const int SemaphoreTimeout = 121;

	private const byte OutPipe = 1;

	private const byte InPipe = 129;

	private static readonly object DiscoveryGate = new object();

	private static Dictionary<string, Candidate> _admitted = new Dictionary<string, Candidate>(StringComparer.Ordinal);

	private static readonly List<object> Quarantine = new List<object>();

	private static int _completionUnconfirmed;

	private readonly object _sync = new object();

	private readonly IIoBackend _io;

	private readonly bool _native;

	private bool _faulted;

	private bool _disposed;

	private bool _quarantined;

	internal string? LastFailure { get; private set; }

	private TlLcdWirelessWin32(SafeFileHandle file, SafeUsbHandle usb)
	{
		_io = new NativeIo(file, usb);
		_native = true;
	}

	internal TlLcdWirelessWin32(IIoBackend backend)
	{
		_io = backend;
	}

	public static IReadOnlyList<TlLcdEndpoint> Discover()
	{
		RgbHardwareGuard.OnConstruct("tl-wireless-discovery");
		Snapshot snapshot = Select(NativeInventory());
		lock (DiscoveryGate)
		{
			_admitted = snapshot.Candidates;
		}
		RgbLog.Once("tl-wireless:inventory:" + string.Join(',', snapshot.Endpoints.Select((TlLcdEndpoint e) => e.State + ":" + e.Why)), "tl wireless discovery vid=1cbe pid=0006 targets=" + snapshot.Endpoints.Count + " ready=" + snapshot.Candidates.Count + " states=" + string.Join(',', snapshot.Endpoints.Select((TlLcdEndpoint e) => e.State + ":" + e.Why)) + " source=present_pnp_registered_driver protocol_io=0");
		return snapshot.Endpoints;
	}

	internal static Snapshot Select(IReadOnlyList<PnpRecord> records)
	{
		if (records.Count > 128)
		{
			throw new InvalidOperationException("wireless_inventory_limit");
		}
		List<TlLcdEndpoint> list = new List<TlLcdEndpoint>();
		Dictionary<string, Candidate> dictionary = new Dictionary<string, Candidate>(StringComparer.Ordinal);
		foreach (IGrouping<string, PnpRecord> group in records.Where((PnpRecord r) => IsPhysical(r.PhysicalId) && IsInstance(r.InstanceId)).GroupBy((PnpRecord r) => r.PhysicalId, StringComparer.OrdinalIgnoreCase).OrderBy((IGrouping<string, PnpRecord> g) => g.Key, StringComparer.OrdinalIgnoreCase))
		{
			string id = EndpointId(group.Key);
			bool flag = group.All((PnpRecord r) => r.Complete);
			PnpRecord[] array = group.Where((PnpRecord r) => r.Driver.Equals("WinUSB", StringComparison.OrdinalIgnoreCase)).ToArray();
			string[] array2 = (from p in array.SelectMany((PnpRecord r) => r.Paths.Where((PresentPath p) => IsPath(p.Path, r.RegisteredGuids) && p.OwnerPhysicalId.Equals(@group.Key, StringComparison.OrdinalIgnoreCase)))
				select p.Path).Distinct(StringComparer.OrdinalIgnoreCase).ToArray();
			string text;
			if (flag)
			{
				if (array.Length != 0)
				{
					if (array2.Length != 0)
					{
						text = ((array2.Length != 1) ? "usb_interface_ambiguous" : null);
					}
					else
					{
						text = "usb_interface_missing";
					}
				}
				else
				{
					text = "unsupported_driver";
				}
			}
			else
			{
				text = "wireless_inventory_incomplete";
			}
			Candidate candidate = new Candidate(id, group.Key, (array2.Length == 1) ? array2[0] : null, (text == null) ? "ok" : "unsupported", text);
			if (list.Any((TlLcdEndpoint e) => e.Id == id))
			{
				throw new InvalidOperationException("wireless_identity_ambiguous");
			}
			string id2 = id;
			string state = candidate.State;
			string why = text;
			list.Add(new TlLcdEndpoint(id2, null, null, null, state, why, "wireless-usb"));
			if (text == null)
			{
				dictionary.Add(id, candidate);
			}
		}
		foreach (IGrouping<string, Candidate> item in from g in dictionary.Values.GroupBy((Candidate c) => c.Path, StringComparer.OrdinalIgnoreCase)
			where g.Count() > 1
			select g)
		{
			Candidate[] array3 = item.ToArray();
			foreach (Candidate candidate2 in array3)
			{
				dictionary.Remove(candidate2.Id);
				int index = list.FindIndex((TlLcdEndpoint e) => e.Id == candidate2.Id);
				list[index] = list[index] with
				{
					State = "unsupported",
					Why = "usb_interface_ambiguous"
				};
			}
		}
		return new Snapshot(list, dictionary);
	}

	internal static string EndpointId(string physicalId)
	{
		return "tlw-" + Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(physicalId.ToUpperInvariant()))).ToLowerInvariant();
	}

	internal static bool IsPhysical(string instance)
	{
		if (ParseInstance(instance, out var mi))
		{
			return !mi.HasValue;
		}
		return false;
	}

	internal static bool IsInstance(string instance)
	{
		bool flag = ParseInstance(instance, out var mi);
		if (flag)
		{
			bool flag2 = ((!mi.HasValue || mi.GetValueOrDefault() == 0) ? true : false);
			flag = flag2;
		}
		return flag;
	}

	private static bool ParseInstance(string instance, out byte? mi)
	{
		mi = null;
		string[] array = (instance ?? "").Split('\\');
		if (array.Length != 3 || !array[0].Equals("USB", StringComparison.OrdinalIgnoreCase) || array[2].Length == 0)
		{
			return false;
		}
		string[] array2 = array[1].Split('&');
		int num = array2.Length;
		bool flag = ((num < 2 || num > 4) ? true : false);
		if (flag || !array2[0].Equals("VID_1CBE", StringComparison.OrdinalIgnoreCase) || !array2[1].Equals("PID_0006", StringComparison.OrdinalIgnoreCase))
		{
			return false;
		}
		HashSet<string> hashSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		foreach (string item in array2.Skip(2))
		{
			byte result;
			if (item.StartsWith("REV_", StringComparison.OrdinalIgnoreCase) && item.Length == 8 && item.AsSpan(4).ToString().All(Uri.IsHexDigit))
			{
				if (hashSet.Add("REV"))
				{
					continue;
				}
				flag = false;
			}
			else if (item.StartsWith("MI_", StringComparison.OrdinalIgnoreCase) && item.Length == 5 && byte.TryParse(item.AsSpan(3), NumberStyles.HexNumber, null, out result))
			{
				if (hashSet.Add("MI"))
				{
					mi = result;
					continue;
				}
				flag = false;
			}
			else
			{
				flag = false;
			}
			goto IL_017f;
		}
		return true;
		IL_017f:
		return flag;
	}

	internal static bool IsPath(string path, IReadOnlyList<Guid> registered)
	{
		if (!path.StartsWith("\\\\?\\usb#", StringComparison.OrdinalIgnoreCase))
		{
			return false;
		}
		string[] array = path.Substring(4, path.Length - 4).Split('#');
		if (array.Length == 4 && IsInstance("USB\\" + array[1] + "\\" + array[2]) && Guid.TryParse(array[3], out var result) && result != Guid.Empty)
		{
			return registered.Contains(result);
		}
		return false;
	}

	internal static Candidate? Fresh(Candidate prior, Snapshot snapshot, out string? why)
	{
		why = null;
		TlLcdEndpoint tlLcdEndpoint = snapshot.Endpoints.FirstOrDefault((TlLcdEndpoint e) => e.Id == prior.Id);
		if ((object)tlLcdEndpoint == null)
		{
			why = "target_missing";
			return null;
		}
		if (!snapshot.Candidates.TryGetValue(prior.Id, out Candidate value))
		{
			why = tlLcdEndpoint.Why ?? "unsupported_driver";
			return null;
		}
		if (!value.PhysicalId.Equals(prior.PhysicalId, StringComparison.OrdinalIgnoreCase) || !string.Equals(value.Path, prior.Path, StringComparison.OrdinalIgnoreCase))
		{
			why = "usb_interface_changed";
			return null;
		}
		return value;
	}

	public static TlLcdOpen Open(string id)
	{
		Candidate value;
		lock (DiscoveryGate)
		{
			if (!_admitted.TryGetValue(id, out value))
			{
				return new TlLcdOpen(null, "gone", "unknown_endpoint");
			}
		}
		if (Volatile.Read(in _completionUnconfirmed) != 0)
		{
			return new TlLcdOpen(null, "error", "native_completion_unconfirmed");
		}
		RgbHardwareGuard.OnConstruct("tl-wireless-winusb");
		Candidate candidate;
		try
		{
			candidate = Fresh(value, Select(NativeInventory()), out string why);
			if ((object)candidate == null)
			{
				return new TlLcdOpen(null, "unsupported", why);
			}
		}
		catch (Exception)
		{
			return new TlLcdOpen(null, "error", "wireless_inventory_incomplete");
		}
		SafeFileHandle safeFileHandle = Native.CreateFileW(candidate.Path, 3221225472u, 0u, IntPtr.Zero, 3u, 1073741952u, IntPtr.Zero);
		if (safeFileHandle.IsInvalid)
		{
			int lastWin32Error = Marshal.GetLastWin32Error();
			safeFileHandle.Dispose();
			RgbLog.Once("tl-wireless:open:" + lastWin32Error, "tl wireless open stage=file error=" + lastWin32Error);
			bool flag = ((lastWin32Error == 5 || lastWin32Error == 32) ? true : false);
			string state = (flag ? "busy" : "error");
			bool flag2 = ((lastWin32Error == 5 || lastWin32Error == 32) ? true : false);
			return new TlLcdOpen(null, state, flag2 ? "foreign" : "usb_open_failed");
		}
		if (Native.WinUsb_Initialize(safeFileHandle, out SafeUsbHandle usb) == 0)
		{
			int lastWin32Error2 = Marshal.GetLastWin32Error();
			usb?.Dispose();
			safeFileHandle.Dispose();
			RgbLog.Once("tl-wireless:init:" + lastWin32Error2, "tl wireless open stage=winusb error=" + lastWin32Error2);
			bool flag2 = ((lastWin32Error2 == 5 || lastWin32Error2 == 32) ? true : false);
			string state = (flag2 ? "busy" : "unsupported");
			bool flag = ((lastWin32Error2 == 5 || lastWin32Error2 == 32) ? true : false);
			return new TlLcdOpen(null, state, flag ? "foreign" : "unsupported_driver");
		}
		TlLcdWirelessWin32 tlLcdWirelessWin = new TlLcdWirelessWin32(safeFileHandle, usb);
		try
		{
			byte[] array = new byte[18];
			if (Native.WinUsb_GetDescriptor(usb, 1, 0, 0, array, 18u, out var actual) == 0 || actual != 18 || !DeviceDescriptorMatches(array))
			{
				return FailedOpen(tlLcdWirelessWin, "usb_descriptor_mismatch");
			}
			if (Native.WinUsb_GetCurrentAlternateSetting(usb, out var setting) == 0 || Native.WinUsb_QueryInterfaceSettings(usb, setting, out var info) == 0)
			{
				return FailedOpen(tlLcdWirelessWin, "usb_descriptor_unavailable");
			}
			if (setting != 0 || info.Length != 9 || info.Type != 4 || info.Number != 0 || info.Alternate != 0)
			{
				return FailedOpen(tlLcdWirelessWin, "usb_descriptor_mismatch");
			}
			List<Pipe> list = new List<Pipe>();
			if (info.Endpoints > 8)
			{
				return FailedOpen(tlLcdWirelessWin, "usb_descriptor_mismatch");
			}
			for (byte b = 0; b < info.Endpoints; b++)
			{
				if (Native.WinUsb_QueryPipe(usb, setting, b, out var info2) == 0)
				{
					return FailedOpen(tlLcdWirelessWin, "usb_descriptor_unavailable");
				}
				list.Add(new Pipe(info2.Id, info2.Type, info2.PacketSize));
			}
			if (!tlLcdWirelessWin.ReadConfiguration(out var configuration))
			{
				return FailedOpen(tlLcdWirelessWin, tlLcdWirelessWin.LastFailure ?? "usb_configuration_unavailable", "error");
			}
			if (!DescriptorsMatch(array, configuration, info.Length, info.Type, info.Number, info.Alternate, list))
			{
				return FailedOpen(tlLcdWirelessWin, "usb_descriptor_mismatch");
			}
			string serial = ReadSerial(usb, array[16]);
			RgbLog.Once("tl-wireless:opened:" + id, "tl wireless transport vid=1cbe pid=0006 interface=0 config=1 bulk=01/81 descriptors=verified");
			return new TlLcdOpen(tlLcdWirelessWin, "ok", null, new TlLcdWirelessDevice(tlLcdWirelessWin, serial));
		}
		catch (Exception)
		{
			tlLcdWirelessWin.Dispose();
			return new TlLcdOpen(null, "error", tlLcdWirelessWin.LastFailure ?? "usb_descriptor_unavailable");
		}
	}

	private static TlLcdOpen FailedOpen(TlLcdWirelessWin32 transport, string why, string state = "unsupported")
	{
		transport.Dispose();
		return new TlLcdOpen(null, state, why);
	}

	private static bool DeviceDescriptorMatches(byte[] descriptor)
	{
		if (descriptor.Length == 18 && descriptor[0] == 18 && descriptor[1] == 1 && descriptor[8] == 190 && descriptor[9] == 28 && descriptor[10] == 6)
		{
			return descriptor[11] == 0;
		}
		return false;
	}

	internal static bool DescriptorsMatch(byte[] descriptor, byte configuration, byte length, byte type, byte number, byte alternate, IReadOnlyList<Pipe> pipes)
	{
		if (DeviceDescriptorMatches(descriptor) && configuration == 1 && length == 9 && type == 4 && number == 0 && alternate == 0 && pipes.Count == 2 && pipes.All((Pipe p) => p.Type == 2 && p.PacketSize > 0) && Enumerable.Count(pipes, (Pipe p) => p.Address == 1) == 1)
		{
			return Enumerable.Count(pipes, (Pipe p) => p.Address == 129) == 1;
		}
		return false;
	}

	private static string? ReadSerial(SafeUsbHandle usb, byte index)
	{
		if (index == 0)
		{
			return null;
		}
		byte[] array = new byte[256];
		bool flag = Native.WinUsb_GetDescriptor(usb, 3, 0, 0, array, 256u, out var actual) == 0;
		if (!flag)
		{
			bool flag2 = ((actual < 4 || actual > 256) ? true : false);
			flag = flag2;
		}
		if (flag || array[1] != 3 || array[0] < 4 || array[0] > actual || (array[0] & 1) != 0)
		{
			return null;
		}
		byte[] array2 = new byte[256];
		ushort language = (ushort)(array[2] | (array[3] << 8));
		flag = Native.WinUsb_GetDescriptor(usb, 3, index, language, array2, 256u, out actual) == 0;
		if (!flag)
		{
			bool flag2 = ((actual < 2 || actual > 256) ? true : false);
			flag = flag2;
		}
		if (flag || array2[1] != 3 || array2[0] > actual || array2[0] < 2 || (array2[0] & 1) != 0)
		{
			return null;
		}
		string text = Encoding.Unicode.GetString(array2, 2, array2[0] - 2).TrimEnd('\0');
		int length = text.Length;
		if (length <= 0 || length > 120 || text.Any(char.IsControl))
		{
			return null;
		}
		return text;
	}

	private static IReadOnlyList<PnpRecord> NativeInventory()
	{
		IReadOnlyList<string> readOnlyList = null;
		for (int i = 0; i < 3; i++)
		{
			if (Native.CM_Get_Device_ID_List_SizeW(out var size, "USB", 257u) != 0 || size > 131072)
			{
				throw new IOException("wireless_inventory");
			}
			if (size <= 1)
			{
				return Array.Empty<PnpRecord>();
			}
			char[] buffer = new char[size];
			switch (Native.CM_Get_Device_ID_ListW("USB", buffer, size, 257u))
			{
			case 0u:
				break;
			default:
				throw new IOException("wireless_inventory");
			case 26u:
				continue;
			}
			readOnlyList = SplitMultiSz(buffer);
			break;
		}
		if (readOnlyList == null)
		{
			throw new IOException("wireless_inventory_race");
		}
		List<PnpRecord> list = new List<PnpRecord>();
		foreach (string item in readOnlyList.Where(IsInstance).Take(129))
		{
			string text = PhysicalParent(item);
			if (text == null)
			{
				throw new IOException("wireless_parent_unavailable");
			}
			List<Guid> list2 = new List<Guid>();
			bool flag = true;
			string driver = "";
			try
			{
				using RegistryKey registryKey = Registry.LocalMachine.OpenSubKey("SYSTEM\\CurrentControlSet\\Enum\\" + item, writable: false);
				if (registryKey == null)
				{
					flag = false;
				}
				else
				{
					driver = (registryKey.GetValue("Service") as string) ?? "";
					flag &= ReadGuids(registryKey, list2);
					using RegistryKey registryKey2 = registryKey.OpenSubKey("Device Parameters", writable: false);
					if (registryKey2 != null)
					{
						flag &= ReadGuids(registryKey2, list2);
					}
				}
			}
			catch (Exception ex) when ((ex is UnauthorizedAccessException || ex is SecurityException || ex is IOException) ? true : false)
			{
				flag = false;
			}
			List<PresentPath> list3 = new List<PresentPath>();
			foreach (Guid item2 in list2.Distinct())
			{
				foreach (string item3 in ListInterfaces(item2))
				{
					if (IsPath(item3, new Guid[1] { item2 }))
					{
						string text2 = InterfaceInstance(item3);
						string text3 = ((text2 != null && IsInstance(text2)) ? PhysicalParent(text2) : null);
						if (text3 != null)
						{
							list3.Add(new PresentPath(item3, text3));
						}
						else
						{
							flag = false;
						}
					}
				}
			}
			list.Add(new PnpRecord(text, item, driver, list2.Distinct().ToArray(), list3, flag));
		}
		return list;
	}

	internal static IReadOnlyList<string> SplitMultiSz(char[] buffer)
	{
		return new string(buffer).Split('\0', StringSplitOptions.RemoveEmptyEntries);
	}

	private static bool ReadGuids(RegistryKey key, List<Guid> output)
	{
		bool result = true;
		string[] array = new string[2] { "DeviceInterfaceGUIDs", "DeviceInterfaceGUID" };
		foreach (string name in array)
		{
			object value = key.GetValue(name, null, RegistryValueOptions.DoNotExpandEnvironmentNames);
			string[] array2 = (value as string[]) ?? ((!(value is string text)) ? Array.Empty<string>() : new string[1] { text });
			if (value != null && !(value is string) && !(value is string[]))
			{
				result = false;
			}
			if (array2.Length > 32)
			{
				result = false;
				continue;
			}
			string[] array3 = array2;
			for (int j = 0; j < array3.Length; j++)
			{
				if (Guid.TryParse(array3[j], out var result2) && result2 != Guid.Empty)
				{
					output.Add(result2);
				}
				else
				{
					result = false;
				}
			}
		}
		return result;
	}

	private static IReadOnlyList<string> ListInterfaces(Guid guid)
	{
		for (int i = 0; i < 3; i++)
		{
			if (Native.CM_Get_Device_Interface_List_SizeW(out var length, ref guid, null, 0u) != 0 || length > 131072)
			{
				throw new IOException("wireless_interfaces");
			}
			if (length <= 1)
			{
				return Array.Empty<string>();
			}
			char[] buffer = new char[length];
			switch (Native.CM_Get_Device_Interface_ListW(ref guid, null, buffer, length, 0u))
			{
			case 0u:
				return SplitMultiSz(buffer);
			default:
				throw new IOException("wireless_interfaces");
			case 26u:
				break;
			}
		}
		throw new IOException("wireless_interfaces_race");
	}

	private static string? InterfaceInstance(string path)
	{
		Native.DevPropKey key = new Native.DevPropKey(new Guid("78c34fc8-104a-4aca-9ea4-524d52996e57"), 256u);
		byte[] array = new byte[4096];
		uint length = (uint)array.Length;
		if (Native.CM_Get_Device_Interface_PropertyW(path, ref key, out var type, array, ref length, 0u) != 0 || type != 18 || length < 2 || length > 4096 || (length & 1) != 0)
		{
			return null;
		}
		return Encoding.Unicode.GetString(array, 0, (int)length).TrimEnd('\0');
	}

	private static string? PhysicalParent(string id)
	{
		if (Native.CM_Locate_DevNodeW(out var node, id, 0u) != 0)
		{
			return null;
		}
		for (int i = 0; i < 8; i++)
		{
			char[] array = new char[1024];
			if (Native.CM_Get_Device_IDW(node, array, (uint)array.Length, 0u) != 0)
			{
				return null;
			}
			string text = new string(array).TrimEnd('\0');
			if (IsPhysical(text))
			{
				return text;
			}
			if (Native.CM_Get_Parent(out node, node, 0u) != 0)
			{
				return null;
			}
		}
		return null;
	}

	public bool Write(byte[] report)
	{
		bool flag = report == null;
		bool flag2;
		if (!flag)
		{
			int num = report.Length;
			flag2 = ((num == 512 || num == 102400) ? true : false);
			flag = !flag2;
		}
		if (flag)
		{
			return false;
		}
		byte[] array = (byte[])report.Clone();
		if (!TlLcdWirelessProtocol.Allowed(array))
		{
			return false;
		}
		lock (_sync)
		{
			if (_disposed || _faulted)
			{
				flag2 = false;
			}
			else
			{
				try
				{
					if (!_io.SetTimeout(1, 2000, out var error))
					{
						Fault("usb_timeout_policy_" + error);
						flag2 = false;
					}
					else
					{
						int num2 = Transfer(1, array, write: true, 2000);
						if (num2 < 0)
						{
							flag2 = false;
						}
						else if (num2 != array.Length)
						{
							Fault("usb_short_write");
							flag2 = false;
						}
						else
						{
							flag2 = true;
						}
					}
				}
				catch (Exception)
				{
					Fault(LastFailure ?? "usb_write_failed");
					flag2 = false;
				}
			}
		}
		return flag2;
	}

	internal bool ReadConfiguration(out byte configuration)
	{
		lock (_sync)
		{
			configuration = 0;
			if (_disposed || _faulted)
			{
				return false;
			}
			byte[] array = new byte[1];
			if (Transfer(0, array, write: false, 2000) != 1)
			{
				return false;
			}
			configuration = array[0];
			return true;
		}
	}

	public byte[]? Read(int timeoutMs)
	{
		lock (_sync)
		{
			if (_disposed || _faulted)
			{
				return null;
			}
			try
			{
				int num = Math.Clamp(timeoutMs, 1, 3000);
				if (!_io.SetTimeout(129, num, out var error))
				{
					Fault("usb_timeout_policy_" + error);
					return null;
				}
				byte[] array = new byte[512];
				int num2 = Transfer(129, array, write: false, num);
				return (num2 > 0) ? array.AsSpan(0, num2).ToArray() : null;
			}
			catch (Exception)
			{
				Fault(LastFailure ?? "usb_read_failed");
				return null;
			}
		}
	}

	private void Fault(string why)
	{
		_faulted = true;
		LastFailure = why;
		if (_native)
		{
			RgbLog.Once("tl-wireless:io:" + why, "tl wireless native failure=" + why + " no_retry=1");
		}
	}

	private int Transfer(byte pipe, byte[] bytes, bool write, int timeout)
	{
		Pending pending = _io.Create(bytes.Length);
		bool flag = false;
		bool flag2 = false;
		bool flag3 = false;
		try
		{
			if (write)
			{
				Marshal.Copy(bytes, 0, pending.Buffer, bytes.Length);
			}
			flag = true;
			bool flag4 = _io.Submit(pipe, write, pending.Buffer, (uint)bytes.Length, pending.Overlapped, out var error);
			flag = flag4 || error == 997;
			if (!flag4 && error != 997)
			{
				if (!write && error == 121)
				{
					return 0;
				}
				Fault("usb_submit_" + error);
				return -1;
			}
			if (!flag4 && !_io.Wait(pending.Signal, timeout + 250))
			{
				if (!CancelAndConfirm(pending))
				{
					Retain(pending);
					flag3 = true;
				}
				flag2 = !flag3;
				Fault(flag3 ? "native_completion_unconfirmed" : "usb_deadline");
				return -1;
			}
			if (!_io.Complete(pending.Overlapped, out var length, out error))
			{
				if (!Terminal(error) && !CancelAndConfirm(pending))
				{
					Retain(pending);
					flag3 = true;
				}
				flag2 = !flag3;
				if (!flag3 && !write && error == 121)
				{
					return 0;
				}
				Fault(flag3 ? "native_completion_unconfirmed" : ("usb_complete_" + error));
				return -1;
			}
			flag2 = true;
			if (length > bytes.Length)
			{
				Fault("usb_invalid_length");
				return -1;
			}
			if (!write && length != 0)
			{
				Marshal.Copy(pending.Buffer, bytes, 0, (int)length);
			}
			return (int)length;
		}
		catch
		{
			if (flag && !flag2 && !flag3 && !CancelAndConfirm(pending))
			{
				Retain(pending);
				flag3 = true;
			}
			throw;
		}
		finally
		{
			if (!flag3)
			{
				pending.Dispose();
			}
		}
	}

	private bool CancelAndConfirm(Pending operation)
	{
		try
		{
			_io.Cancel(operation.Overlapped);
			if (!_io.Wait(operation.Signal, 1000))
			{
				return false;
			}
			uint length;
			int error;
			return _io.Complete(operation.Overlapped, out length, out error) || Terminal(error);
		}
		catch (Exception)
		{
			return false;
		}
	}

	internal static bool Terminal(int error)
	{
		bool flag;
		switch (error)
		{
		case 0:
		case 6:
		case 87:
		case 996:
		case 997:
			flag = true;
			break;
		default:
			flag = false;
			break;
		}
		return !flag;
	}

	private void Retain(Pending operation)
	{
		_quarantined = true;
		Fault("native_completion_unconfirmed");
		Interlocked.Exchange(ref _completionUnconfirmed, 1);
		lock (Quarantine)
		{
			Quarantine.Add(this);
			Quarantine.Add(operation);
		}
	}

	public void Dispose()
	{
		lock (_sync)
		{
			if (!_disposed && !_quarantined)
			{
				_disposed = true;
				_io.Dispose();
			}
		}
	}
}
