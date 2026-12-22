using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;
using Microsoft.Win32.SafeHandles;
using ONYX.Rgb;

namespace ONYX.NetworkHelper.Lighting.Transports;

public sealed class WinHidEnumerator : IHidEnumerator
{
	internal const uint DescriptorAccess = 0u;

	internal const uint DescriptorFlags = 1073741824u;

	private const int MaxListChars = 1048576;

	private static readonly RgbHidDiagnosticCensus DiagnosticCensus = new RgbHidDiagnosticCensus();

	public WinHidEnumerator()
	{
		RgbHardwareGuard.OnConstruct("hid-enum");
	}

	public IReadOnlyList<HidCandidate> Enumerate()
	{
		IReadOnlyList<string> paths = ListInterfaces();
		DiagnosticCensus.Capture(paths, DescribeDiagnostic, (string line) =>
		{
			if (TryCensusEvidenceKey(line, out string key))
			{
				RgbLog.Evidence(key, "diagnostic:hid:" + line, line);
			}
			else
			{
				RgbLog.Once("diagnostic:hid:" + line, line);
			}
		}, () => Environment.TickCount64);
		IReadOnlyList<HidPathIds> readOnlyList = HidPathParse.SelectPaths(paths);
		List<HidCandidate> list = new List<HidCandidate>(readOnlyList.Count);
		int num = 0;
		foreach (HidPathIds item in readOnlyList)
		{
			if (TryDescribe(item, out var candidate))
			{
				list.Add(candidate);
			}
			else
			{
				num++;
			}
		}
		if (num > 0)
		{
			RgbLog.Once("hid:enum:dropped", "hid enumerate: " + num + " vendor collection(s) without readable attributes/caps");
		}
		return list;
	}

	public IHidBackend Open(in HidCandidate c)
	{
		return new WinHidBackend(c);
	}

	internal static bool TryCensusEvidenceKey(string line, out string key)
	{
		key = "";
		if (line.StartsWith("diagnostic hid_census ", StringComparison.Ordinal))
		{
			key = "support/hid_descriptor:census:summary";
			return true;
		}
		if (!line.StartsWith("diagnostic hid_candidate key=", StringComparison.Ordinal))
		{
			return false;
		}
		if (line.IndexOf(' ', "diagnostic hid_candidate key=".Length) != "diagnostic hid_candidate key=".Length + 16)
		{
			return false;
		}
		ReadOnlySpan<char> readOnlySpan = line.AsSpan("diagnostic hid_candidate key=".Length, 16);
		ReadOnlySpan<char> readOnlySpan2 = readOnlySpan;
		for (int i = 0; i < readOnlySpan2.Length; i++)
		{
			bool flag;
			switch (readOnlySpan2[i])
			{
			case '0':
			case '1':
			case '2':
			case '3':
			case '4':
			case '5':
			case '6':
			case '7':
			case '8':
			case '9':
			case 'a':
			case 'b':
			case 'c':
			case 'd':
			case 'e':
			case 'f':
				flag = true;
				break;
			default:
				flag = false;
				break;
			}
			if (!flag)
			{
				return false;
			}
		}
		key = "support/hid_descriptor:census:" + readOnlySpan.ToString();
		return true;
	}

	internal static bool ReadIdentity(SafeFileHandle handle, out ushort vid, out ushort pid, out HidNative.HidpCaps caps)
	{
		ushort usbRelease;
		return ReadIdentity(handle, out vid, out pid, out usbRelease, out caps);
	}

	private static bool ReadIdentity(SafeFileHandle handle, out ushort vid, out ushort pid, out ushort usbRelease, out HidNative.HidpCaps caps)
	{
		vid = 0;
		pid = 0;
		usbRelease = 0;
		caps = default;
		HidNative.HiddAttributes attributes = new HidNative.HiddAttributes
		{
			Size = Marshal.SizeOf<HidNative.HiddAttributes>()
		};
		if (!HidNative.HidD_GetAttributes(handle, ref attributes))
		{
			return false;
		}
		if (!HidNative.HidD_GetPreparsedData(handle, out var preparsedData) || preparsedData == IntPtr.Zero)
		{
			return false;
		}
		try
		{
			if (HidNative.HidP_GetCaps(preparsedData, out caps) != 1114112)
			{
				return false;
			}
		}
		finally
		{
			HidNative.HidD_FreePreparsedData(preparsedData);
		}
		vid = attributes.VendorId;
		pid = attributes.ProductId;
		usbRelease = attributes.VersionNumber;
		return true;
	}

	private static RgbHidDescriptor DescribeDiagnostic(HidPathIds ids)
	{
		if (!RgbHidDiagnosticCensus.TryOpenPlan(in ids, out var plan))
		{
			return new RgbHidDescriptor(RgbHidDescriptorStatus.IdentityMismatch, 0, 0, 0, 0, 0, 0, 0, 0);
		}
		using SafeFileHandle safeFileHandle = HidNative.CreateFileW(ids.Path, plan.Access, 3u, IntPtr.Zero, 3u, plan.Flags, IntPtr.Zero);
		if (safeFileHandle.IsInvalid)
		{
			return new RgbHidDescriptor(RgbHidDescriptorStatus.OpenFailed, 0, 0, 0, 0, 0, 0, 0, 0, "", Marshal.GetLastWin32Error());
		}
		if (!ReadIdentity(safeFileHandle, out var vid, out var pid, out var usbRelease, out var caps))
		{
			return new RgbHidDescriptor(RgbHidDescriptorStatus.IdentityUnavailable, 0, 0, 0, 0, 0, 0, 0, 0, "", Marshal.GetLastWin32Error());
		}
		if (vid != ids.Vid || pid != ids.Pid)
		{
			return new RgbHidDescriptor(RgbHidDescriptorStatus.IdentityMismatch, 0, 0, 0, 0, 0, 0, 0, 0);
		}
		string product = "";
		WinHidOverlappedIo winHidOverlappedIo = null;
		try
		{
			winHidOverlappedIo = new WinHidOverlappedIo(safeFileHandle);
			using HidTransferCore hidTransferCore = new HidTransferCore(winHidOverlappedIo, 0, 0, 0, "diagnostic:" + HidPathParse.IdKey(vid, pid), null, RgbNativeIoState.Shared);
			hidTransferCore.TryGetProductString(out product);
		}
		catch
		{
			winHidOverlappedIo?.Close(freeMemory: true);
		}
		return new RgbHidDescriptor(RgbHidDescriptorStatus.Ok, vid, pid, usbRelease, caps.UsagePage, caps.Usage, caps.InputReportByteLength, caps.OutputReportByteLength, caps.FeatureReportByteLength, product);
	}

	private static IReadOnlyList<string> ListInterfaces()
	{
		Guid interfaceClassGuid = HidNative.GuidDevInterfaceHid;
		for (int i = 0; i < 3; i++)
		{
			if (HidNative.CM_Get_Device_Interface_List_SizeW(out var length, ref interfaceClassGuid, null, 0) != 0)
			{
				return Array.Empty<string>();
			}
			if (length <= 1 || length > 1048576)
			{
				return Array.Empty<string>();
			}
			char[] array = new char[length];
			switch (HidNative.CM_Get_Device_Interface_ListW(ref interfaceClassGuid, null, array, length, 0))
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

	private static bool TryDescribe(in HidPathIds ids, out HidCandidate candidate)
	{
		candidate = default;
		using SafeFileHandle safeFileHandle = HidNative.CreateFileW(ids.Path, 0u, 3u, IntPtr.Zero, 3u, 1073741824u, IntPtr.Zero);
		if (safeFileHandle.IsInvalid)
		{
			return false;
		}
		if (!ReadIdentity(safeFileHandle, out var vid, out var pid, out var usbRelease, out var caps))
		{
			return false;
		}
		if (vid != ids.Vid || pid != ids.Pid || !HidPathParse.IsAllowedDevice(vid, pid))
		{
			return false;
		}
		if (TryDescriptorEvidence(in ids, vid, pid, usbRelease, in caps, out string retentionKey, out string line))
		{
			RgbLog.Evidence(retentionKey, "hid:descriptor:" + line, line);
		}
		string serial = ReadSerial(safeFileHandle);
		string containerId = ReadContainerId(ids.Path);
		candidate = new HidCandidate(ids.Path, vid, pid, ids.Interface, caps.UsagePage, caps.Usage, caps.InputReportByteLength, caps.OutputReportByteLength, caps.FeatureReportByteLength, containerId, serial);
		return true;
	}

	internal static bool TryDescriptorEvidence(in HidPathIds ids, ushort vid, ushort pid, ushort usbRelease, in HidNative.HidpCaps caps, out string retentionKey, out string line)
	{
		retentionKey = (line = "");
		if (vid != ids.Vid || pid != ids.Pid || !HidPathParse.IsAllowedDevice(vid, pid) || !HidPathParse.TryParse(ids.Path, out var ids2) || ids2.Vid != vid || ids2.Pid != pid || ids2.Interface != ids.Interface)
		{
			return false;
		}
		string text = RgbHidDiagnosticCensus.IdentityKey(ids.Path);
		retentionKey = "support/hid_descriptor:" + text;
		line = "diagnostic hid_descriptor key=" + text + " vid=" + vid.ToString("X4") + " pid=" + pid.ToString("X4") + " interface=" + ids.Interface + " usage=" + caps.UsagePage.ToString("X4") + ":" + caps.Usage.ToString("X4") + " input=" + caps.InputReportByteLength + " output=" + caps.OutputReportByteLength + " feature=" + caps.FeatureReportByteLength + " usb_release=" + usbRelease.ToString("X4") + " source=verified_os_descriptors additional_io=0 rgb_report_reads=0 rgb_report_writes=0";
		return true;
	}

	private static string ReadSerial(SafeFileHandle h)
	{
		WinHidOverlappedIo winHidOverlappedIo = null;
		try
		{
			winHidOverlappedIo = new WinHidOverlappedIo(h);
			using HidTransferCore hidTransferCore = new HidTransferCore(winHidOverlappedIo, 0, 0, 0, "hid-enum:serial", null, RgbNativeIoState.Shared);
			string serial;
			return hidTransferCore.TryGetSerialString(out serial) ? NormalizeSerial(serial) : "";
		}
		catch
		{
			winHidOverlappedIo?.Close(freeMemory: true);
			return "";
		}
	}

	internal static string NormalizeSerial(string? value)
	{
		string text = value?.Trim() ?? "";
		int length = text.Length;
		if ((length < 1 || length > 125) ? true : false)
		{
			return "";
		}
		string text2 = text;
		foreach (char c in text2)
		{
			if (c < ' ' || c > '~')
			{
				return "";
			}
		}
		return text;
	}

	private static string ReadContainerId(string path)
	{
		HidNative.DevPropKey propertyKey = HidNative.DevpkeyDeviceInstanceId;
		int bufferSize = 0;
		HidNative.CM_Get_Device_Interface_PropertyW(path, ref propertyKey, out var _, null, ref bufferSize, 0);
		if (bufferSize <= 2 || bufferSize > 2048)
		{
			return "";
		}
		byte[] array = new byte[bufferSize];
		if (HidNative.CM_Get_Device_Interface_PropertyW(path, ref propertyKey, out var propertyType2, array, ref bufferSize, 0) != 0 || propertyType2 != 18)
		{
			return "";
		}
		string text = Encoding.Unicode.GetString(array, 0, Math.Min(bufferSize, array.Length)).TrimEnd('\0');
		if (text.Length == 0 || HidNative.CM_Locate_DevNodeW(out var devInst, text, 0) != 0)
		{
			return "";
		}
		HidNative.DevPropKey propertyKey2 = HidNative.DevpkeyDeviceContainerId;
		byte[] array2 = new byte[16];
		int bufferSize2 = array2.Length;
		if (HidNative.CM_Get_DevNode_PropertyW(devInst, ref propertyKey2, out var propertyType3, array2, ref bufferSize2, 0) != 0 || propertyType3 != 13 || bufferSize2 != 16)
		{
			return "";
		}
		return HidPathParse.NormalizeContainer(new Guid(array2).ToString("B"));
	}

	IHidBackend IHidEnumerator.Open(in HidCandidate c)
	{
		return Open(in c);
	}
}
