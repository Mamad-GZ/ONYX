using System;
using System.Runtime.InteropServices;
using Microsoft.Win32.SafeHandles;

namespace ONYX.NetworkHelper.Lighting.Transports;

internal static class HidNative
{
	internal struct DevPropKey(Guid fmtId, uint pid)
	{
		public Guid FmtId = fmtId;

		public uint Pid = pid;
	}

	internal struct HiddAttributes
	{
		public int Size;

		public ushort VendorId;

		public ushort ProductId;

		public ushort VersionNumber;
	}

	internal struct HidpCaps
	{
		public ushort Usage;

		public ushort UsagePage;

		public ushort InputReportByteLength;

		public ushort OutputReportByteLength;

		public ushort FeatureReportByteLength;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 17)]
		public ushort[] Reserved;

		public ushort NumberLinkCollectionNodes;

		public ushort NumberInputButtonCaps;

		public ushort NumberInputValueCaps;

		public ushort NumberInputDataIndices;

		public ushort NumberOutputButtonCaps;

		public ushort NumberOutputValueCaps;

		public ushort NumberOutputDataIndices;

		public ushort NumberFeatureButtonCaps;

		public ushort NumberFeatureValueCaps;

		public ushort NumberFeatureDataIndices;
	}

	internal static readonly Guid GuidDevInterfaceHid = new Guid("4d1e55b2-f16f-11cf-88cb-001111000030");

	internal const uint IoctlHidGetFeature = 721298u;

	internal const uint IoctlHidSetFeature = 721297u;

	internal const uint IoctlHidGetInputReport = 721314u;

	internal const uint IoctlHidGetProductString = 721342u;

	internal const uint IoctlHidGetSerialNumberString = 721346u;

	internal const uint GenericRead = 2147483648u;

	internal const uint GenericWrite = 1073741824u;

	internal const uint FileShareRead = 1u;

	internal const uint FileShareWrite = 2u;

	internal const uint OpenExisting = 3u;

	internal const uint FileFlagOverlapped = 1073741824u;

	internal const int ErrorIoPending = 997;

	internal const uint WaitObject0 = 0u;

	internal const uint WaitTimeout = 258u;

	internal const int CrSuccess = 0;

	internal const int CrBufferSmall = 26;

	internal const int CmGetDeviceInterfaceListPresent = 0;

	internal const int CmLocateDevnodeNormal = 0;

	internal const uint DevpropTypeString = 18u;

	internal const uint DevpropTypeGuid = 13u;

	internal const int HidpStatusSuccess = 1114112;

	internal static readonly DevPropKey DevpkeyDeviceInstanceId = new DevPropKey(new Guid("78c34fc8-104a-4aca-9ea4-524d52996e57"), 256u);

	internal static readonly DevPropKey DevpkeyDeviceContainerId = new DevPropKey(new Guid("8c7ed206-3f8a-4827-b3ab-ae9e1faefc6c"), 2u);

	[DllImport("cfgmgr32.dll", CharSet = CharSet.Unicode)]
	internal static extern int CM_Get_Device_Interface_List_SizeW(out int length, ref Guid interfaceClassGuid, string? deviceId, int flags);

	[DllImport("cfgmgr32.dll", CharSet = CharSet.Unicode)]
	internal static extern int CM_Get_Device_Interface_ListW(ref Guid interfaceClassGuid, string? deviceId, [Out] char[] buffer, int bufferLength, int flags);

	[DllImport("cfgmgr32.dll", CharSet = CharSet.Unicode)]
	internal static extern int CM_Get_Device_Interface_PropertyW(string deviceInterface, ref DevPropKey propertyKey, out uint propertyType, [Out] byte[]? buffer, ref int bufferSize, int flags);

	[DllImport("cfgmgr32.dll", CharSet = CharSet.Unicode)]
	internal static extern int CM_Locate_DevNodeW(out uint devInst, string deviceId, int flags);

	[DllImport("cfgmgr32.dll", CharSet = CharSet.Unicode)]
	internal static extern int CM_Get_DevNode_PropertyW(uint devInst, ref DevPropKey propertyKey, out uint propertyType, [Out] byte[]? buffer, ref int bufferSize, int flags);

	[DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	internal static extern SafeFileHandle CreateFileW(string fileName, uint desiredAccess, uint shareMode, nint securityAttributes, uint creationDisposition, uint flagsAndAttributes, nint templateFile);

	[DllImport("kernel32.dll", SetLastError = true)]
	[return: MarshalAs(UnmanagedType.Bool)]
	internal static extern bool WriteFile(SafeFileHandle file, nint buffer, int numberOfBytesToWrite, nint numberOfBytesWritten, nint overlapped);

	[DllImport("kernel32.dll", SetLastError = true)]
	[return: MarshalAs(UnmanagedType.Bool)]
	internal static extern bool ReadFile(SafeFileHandle file, nint buffer, int numberOfBytesToRead, nint numberOfBytesRead, nint overlapped);

	[DllImport("kernel32.dll", SetLastError = true)]
	[return: MarshalAs(UnmanagedType.Bool)]
	internal static extern bool DeviceIoControl(SafeFileHandle device, uint ioControlCode, nint inBuffer, int inBufferSize, nint outBuffer, int outBufferSize, nint bytesReturned, nint overlapped);

	[DllImport("kernel32.dll", SetLastError = true)]
	[return: MarshalAs(UnmanagedType.Bool)]
	internal static extern bool CancelIoEx(SafeFileHandle file, nint overlapped);

	[DllImport("kernel32.dll", SetLastError = true)]
	[return: MarshalAs(UnmanagedType.Bool)]
	internal static extern bool GetOverlappedResult(SafeFileHandle file, nint overlapped, out int numberOfBytesTransferred, [MarshalAs(UnmanagedType.Bool)] bool wait);

	[DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	internal static extern SafeWaitHandle CreateEventW(nint eventAttributes, [MarshalAs(UnmanagedType.Bool)] bool manualReset, [MarshalAs(UnmanagedType.Bool)] bool initialState, string? name);

	[DllImport("kernel32.dll", SetLastError = true)]
	[return: MarshalAs(UnmanagedType.Bool)]
	internal static extern bool ResetEvent(SafeWaitHandle handle);

	[DllImport("kernel32.dll", SetLastError = true)]
	internal static extern uint WaitForSingleObject(SafeWaitHandle handle, uint milliseconds);

	[DllImport("hid.dll", SetLastError = true)]
	[return: MarshalAs(UnmanagedType.U1)]
	internal static extern bool HidD_GetAttributes(SafeFileHandle device, ref HiddAttributes attributes);

	[DllImport("hid.dll", SetLastError = true)]
	[return: MarshalAs(UnmanagedType.U1)]
	internal static extern bool HidD_GetPreparsedData(SafeFileHandle device, out nint preparsedData);

	[DllImport("hid.dll", SetLastError = true)]
	[return: MarshalAs(UnmanagedType.U1)]
	internal static extern bool HidD_FreePreparsedData(nint preparsedData);

	[DllImport("hid.dll")]
	internal static extern int HidP_GetCaps(nint preparsedData, out HidpCaps capabilities);
}
