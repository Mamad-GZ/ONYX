using System;
using System.Buffers.Binary;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using Microsoft.Win32.SafeHandles;
using ONYX.Rgb;

namespace ONYX.NetworkHelper.Lighting.Transports;

internal sealed class WinRgbUsbRecovery(RgbNativeIoState nativeState) : IRgbUsbRecoveryBackend
{
	private sealed record Location(string PhysicalId, string HubPath, uint Port, Guid Container);

	private sealed class NativeHubIo : IUsbHubIo, IDisposable
	{
		private readonly SafeFileHandle _handle;

		private readonly SafeWaitHandle _event;

		private readonly nint _overlapped;

		internal NativeHubIo(string path)
		{
			_handle = HidNative.CreateFileW(path, 3221225472u, 3u, IntPtr.Zero, 3u, 1073741824u, IntPtr.Zero);
			if (_handle.IsInvalid)
			{
				int lastWin32Error = Marshal.GetLastWin32Error();
				_handle.Dispose();
				throw new Win32Exception(lastWin32Error);
			}
			_event = HidNative.CreateEventW(IntPtr.Zero, manualReset: true, initialState: false, null);
			if (_event.IsInvalid)
			{
				_handle.Dispose();
				_event.Dispose();
				throw new IOException("hub event unavailable");
			}
			try
			{
				_overlapped = Marshal.AllocHGlobal(Marshal.SizeOf<NativeOverlapped>());
			}
			catch
			{
				_handle.Dispose();
				_event.Dispose();
				throw;
			}
		}

		public bool Begin(uint code, nint buffer, int input, int output, out bool pending, out int error)
		{
			pending = false;
			error = 0;
			if (!HidNative.ResetEvent(_event))
			{
				error = Marshal.GetLastWin32Error();
				return false;
			}
			Marshal.StructureToPtr(new NativeOverlapped
			{
				EventHandle = _event.DangerousGetHandle()
			}, _overlapped, fDeleteOld: false);
			if (HidNative.DeviceIoControl(_handle, code, buffer, input, buffer, output, IntPtr.Zero, _overlapped))
			{
				return true;
			}
			error = Marshal.GetLastWin32Error();
			pending = error == 997;
			return pending;
		}

		public bool Wait(int ms)
		{
			return HidNative.WaitForSingleObject(_event, (uint)Math.Max(0, ms)) == 0;
		}

		public void Cancel()
		{
			HidNative.CancelIoEx(_handle, _overlapped);
		}

		public bool Result(out int transferred, out int error)
		{
			bool overlappedResult = HidNative.GetOverlappedResult(_handle, _overlapped, out transferred, wait: false);
			error = ((!overlappedResult) ? Marshal.GetLastWin32Error() : 0);
			return overlappedResult;
		}

		public void Dispose()
		{
			_handle.Dispose();
			_event.Dispose();
			Marshal.FreeHGlobal(_overlapped);
		}
	}

	private static readonly Guid HubGuid = new Guid("f18a0e88-c30c-11d0-8815-00a0c906bed8");

	internal WinRgbUsbRecovery()
		: this(RgbNativeIoState.Shared)
	{
	}

	public UsbRecoveryResult Recover(HidCandidate target, Func<bool> permitted, Func<string?> beforeCycle)
	{
		if (!permitted() || !RgbUsbRecoveryIdentity.Allowed(target))
		{
			return new UsbRecoveryResult(Attempted: false, Completed: false, "identity_changed");
		}
		RgbHardwareGuard.OnConstruct("usb-recovery");
		Location location = Resolve(target);
		if ((object)location == null)
		{
			return new UsbRecoveryResult(Attempted: false, Completed: false, "usb_location_unverified");
		}
		using UsbHubControl usbHubControl = new UsbHubControl(new NativeHubIo(location.HubPath), nativeState);
		byte[] array = new byte[1024];
		BinaryPrimitives.WriteUInt32LittleEndian(array, location.Port);
		if (!usbHubControl.Execute(2229320u, array, array.Length, out var returned, out var win) || !UsbHubControl.ConnectedTarget(array, returned, location.Port))
		{
			return new UsbRecoveryResult(Attempted: false, Completed: false, nativeState.Unsettled ? "native_io_unsettled" : "port_identity_unverified", win);
		}
		if (!permitted() || Resolve(target) != location)
		{
			return new UsbRecoveryResult(Attempted: false, Completed: false, "identity_changed");
		}
		string text = beforeCycle();
		if (text != null)
		{
			return new UsbRecoveryResult(Attempted: false, Completed: false, text);
		}
		if (!permitted() || nativeState.Unsettled)
		{
			return new UsbRecoveryResult(Attempted: false, Completed: false, "admission_changed");
		}
		BinaryPrimitives.WriteUInt32LittleEndian(array, location.Port);
		if (!usbHubControl.Execute(2229320u, array, array.Length, out returned, out win) || !UsbHubControl.ConnectedTarget(array, returned, location.Port))
		{
			return new UsbRecoveryResult(Attempted: false, Completed: false, nativeState.Unsettled ? "native_io_unsettled" : "port_identity_unverified", win);
		}
		if (!permitted() || Resolve(target) != location)
		{
			return new UsbRecoveryResult(Attempted: false, Completed: false, "admission_changed");
		}
		byte[] array2 = new byte[8];
		BinaryPrimitives.WriteUInt32LittleEndian(array2, location.Port);
		if (!usbHubControl.Execute(2229316u, array2, 8, out returned, out win))
		{
			return new UsbRecoveryResult(Attempted: true, Completed: false, nativeState.Unsettled ? "native_io_unsettled" : "usb_cycle_failed", win);
		}
		bool flag = ((returned == 0 || returned == 8) ? true : false);
		if (!flag || (returned == 8 && BinaryPrimitives.ReadUInt32LittleEndian(array2.AsSpan(4)) != 0))
		{
			return new UsbRecoveryResult(Attempted: true, Completed: false, "usb_cycle_status");
		}
		return new UsbRecoveryResult(Attempted: true, Completed: true);
	}

	private static Location? Resolve(HidCandidate target)
	{
		HidNative.DevPropKey propertyKey = HidNative.DevpkeyDeviceInstanceId;
		byte[] array = new byte[2048];
		int bufferSize = array.Length;
		int num = HidNative.CM_Get_Device_Interface_PropertyW(target.Path, ref propertyKey, out var propertyType, array, ref bufferSize, 0);
		bool flag = num != 0 || propertyType != 18;
		if (!flag)
		{
			bool flag2 = ((bufferSize < 4 || bufferSize > 2048) ? true : false);
			flag = flag2;
		}
		if (flag || (bufferSize & 1) != 0)
		{
			return Fail("interface_instance", num, propertyType, bufferSize);
		}
		string deviceId = Encoding.Unicode.GetString(array, 0, bufferSize).TrimEnd('\0');
		num = HidNative.CM_Locate_DevNodeW(out var devInst, deviceId, 0);
		if (num != 0 || !SameContainer(devInst, target))
		{
			return Fail("interface_container", num);
		}
		for (int i = 0; i < 12; i++)
		{
			StringBuilder stringBuilder = new StringBuilder(1024);
			num = CM_Get_Device_IDW(devInst, stringBuilder, stringBuilder.Capacity, 0);
			if (num != 0)
			{
				return Fail("ancestor_id", num);
			}
			if (stringBuilder.ToString().StartsWith("USB\\VID_0B05&PID_19AF\\", StringComparison.OrdinalIgnoreCase))
			{
				if (!SameContainer(devInst, target))
				{
					return Fail("physical_container");
				}
				HidNative.DevPropKey propertyKey2 = new HidNative.DevPropKey(new Guid("a45c254e-df1c-4efd-8020-67d146a850e0"), 30u);
				byte[] array2 = new byte[4];
				int bufferSize2 = 4;
				num = HidNative.CM_Get_DevNode_PropertyW(devInst, ref propertyKey2, out var propertyType2, array2, ref bufferSize2, 0);
				if (num != 0 || propertyType2 != 7 || bufferSize2 != 4)
				{
					return Fail("port_property", num, propertyType2, bufferSize2);
				}
				uint num2 = BinaryPrimitives.ReadUInt32LittleEndian(array2);
				if ((num2 < 1 || num2 > 255) ? true : false)
				{
					return Fail("port_range", 0, 0u, (int)num2);
				}
				num = CM_Get_Parent(out var parent, devInst, 0);
				if (num != 0)
				{
					return Fail("hub_parent", num);
				}
				StringBuilder stringBuilder2 = new StringBuilder(1024);
				num = CM_Get_Device_IDW(parent, stringBuilder2, stringBuilder2.Capacity, 0);
				if (num != 0)
				{
					return Fail("hub_id", num);
				}
				Guid interfaceClassGuid = HubGuid;
				num = HidNative.CM_Get_Device_Interface_List_SizeW(out var length, ref interfaceClassGuid, stringBuilder2.ToString(), 0);
				flag = num != 0;
				if (!flag)
				{
					bool flag2 = ((length < 2 || length > 65536) ? true : false);
					flag = flag2;
				}
				if (flag)
				{
					return Fail("hub_list_size", num, 0u, length);
				}
				char[] array3 = new char[length];
				num = HidNative.CM_Get_Device_Interface_ListW(ref interfaceClassGuid, stringBuilder2.ToString(), array3, length, 0);
				if (num != 0)
				{
					return Fail("hub_list", num);
				}
				IReadOnlyList<string> readOnlyList = HidPathParse.SplitMultiSz(array3);
				if (readOnlyList.Count != 1)
				{
					return Fail("hub_ambiguous", 0, 0u, readOnlyList.Count);
				}
				RgbLog.Evidence("support/hid_descriptor:usb_recovery_location", "usb-recovery:location:verified", "usb recovery location stage=verified physical_container=matched hub_interfaces=1 port=" + num2 + " cycle_attempted=0 physical_output=not_verified");
				return new Location(stringBuilder.ToString(), readOnlyList[0], num2, Guid.Parse(target.ContainerId));
			}
			num = CM_Get_Parent(out devInst, devInst, 0);
			if (num != 0)
			{
				return Fail("ancestor_parent", num);
			}
		}
		return Fail("physical_ancestor_not_found");
		static Location? Fail(string stage, int cr = 0, uint type = 0u, int size = 0)
		{
			RgbLog.Evidence("support/hid_descriptor:usb_recovery_location", "usb-recovery:location:" + stage, "usb recovery location stage=" + stage + " result=unverified cr=" + cr + " property_type=" + type + " bytes=" + size + " cycle_attempted=0 physical_output=not_verified", failure: true);
			return null;
		}
	}

	private static bool SameContainer(uint node, HidCandidate target)
	{
		HidNative.DevPropKey propertyKey = HidNative.DevpkeyDeviceContainerId;
		byte[] array = new byte[16];
		int bufferSize = 16;
		if (HidNative.CM_Get_DevNode_PropertyW(node, ref propertyKey, out var propertyType, array, ref bufferSize, 0) == 0 && propertyType == 13 && bufferSize == 16)
		{
			return new Guid(array) == Guid.Parse(target.ContainerId);
		}
		return false;
	}

	[DllImport("cfgmgr32.dll")]
	private static extern int CM_Get_Parent(out uint parent, uint node, int flags);

	[DllImport("cfgmgr32.dll", CharSet = CharSet.Unicode)]
	private static extern int CM_Get_Device_IDW(uint node, StringBuilder id, int chars, int flags);
}
