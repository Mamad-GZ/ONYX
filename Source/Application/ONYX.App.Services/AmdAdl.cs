using System.Runtime.InteropServices;

namespace ONYX.App.Services;

internal static class AmdAdl
{
	public delegate nint ADL_Main_Memory_Alloc(int size);

	public struct AdapterInfo
	{
		public int Size;

		public int AdapterIndex;

		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 256)]
		public string UDID;

		public int BusNumber;

		public int DeviceNumber;

		public int FunctionNumber;

		public int VendorID;

		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 256)]
		public string AdapterName;

		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 256)]
		public string DisplayName;

		public int Present;

		public int Exist;

		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 256)]
		public string DriverPath;

		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 256)]
		public string DriverPathExt;

		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 256)]
		public string PNPString;

		public int OSDisplayIndex;
	}

	public struct OD8SingleInitSetting
	{
		public int featureID;

		public int minValue;

		public int maxValue;

		public int defaultValue;
	}

	public struct OD8InitSetting
	{
		public int count;

		public int overdrive8Capabilities;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 77)]
		public OD8SingleInitSetting[] od8SettingTable;
	}

	public struct OD8CurrentSetting
	{
		public int count;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 77)]
		public int[] Od8SettingTable;
	}

	public struct OD8SingleSetSetting
	{
		public int value;

		public int requested;

		public int reset;
	}

	public struct OD8SetSetting
	{
		public int count;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 77)]
		public OD8SingleSetSetting[] od8SettingTable;
	}

	public struct SingleSensorData
	{
		public int supported;

		public int value;
	}

	public struct PMLogDataOutput
	{
		public int size;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 256)]
		public SingleSensorData[] sensors;
	}

	public const int ADL_OK = 0;

	public const int ADL_MAX_PATH = 256;

	public const int OD8_COUNT = 77;

	public const int ADL_PMLOG_MAX_SENSORS = 256;

	public const int IdGfxFmax = 0;

	public const int IdGfxFmin = 1;

	public const int IdUclkFmax = 8;

	public const int IdPowerPct = 9;

	public const int IdAcTiming = 14;

	public const int IdZeroRpm = 15;

	public const int IdFanTemp1 = 19;

	public const int IdFanSpeed1 = 20;

	public const int IdOdVoltage = 37;

	public const int IdGfxVolt1 = 3;

	public const int IdGfxVolt2 = 5;

	public const int IdGfxVolt3 = 7;

	public const int IdPerZoneVolt1 = 39;

	public const int IdGfxVoltageLimit = 46;

	public static readonly ADL_Main_Memory_Alloc AllocDelegate = Alloc;

	private const CallingConvention CC = CallingConvention.Cdecl;

	public const int PmCoreMhz = 1;

	public const int PmMemMhz = 2;

	public const int PmEdgeC = 8;

	public const int PmFanRpm = 14;

	public const int PmFanPct = 15;

	public const int PmUsagePct = 19;

	public const int PmCoreMv = 21;

	public const int PmPowerW = 23;

	public const int PmHotspotC = 27;

	public const int PmSocPowerW = 17;

	public const int PmGfxPowerW = 30;

	public const int PmSsPairedPowerW = 46;

	public const int PmBoardPowerNavi48 = 73;

	public const int PmMemC = 9;

	public const int PmMemThrottlePct = 53;

	private static nint Alloc(int size)
	{
		return Marshal.AllocCoTaskMem(size);
	}

	[DllImport("atiadlxx.dll", CallingConvention = CallingConvention.Cdecl)]
	public static extern int ADL2_Main_Control_Create(ADL_Main_Memory_Alloc cb, int enumConnected, out nint context);

	[DllImport("atiadlxx.dll", CallingConvention = CallingConvention.Cdecl)]
	public static extern int ADL2_Main_Control_Destroy(nint context);

	[DllImport("atiadlxx.dll", CallingConvention = CallingConvention.Cdecl)]
	public static extern int ADL2_Adapter_NumberOfAdapters_Get(nint context, out int num);

	[DllImport("atiadlxx.dll", CallingConvention = CallingConvention.Cdecl)]
	public static extern int ADL2_Adapter_AdapterInfo_Get(nint context, nint info, int inputSize);

	[DllImport("atiadlxx.dll", CallingConvention = CallingConvention.Cdecl)]
	public static extern int ADL2_Adapter_Active_Get(nint context, int adapterIndex, out int active);

	[DllImport("atiadlxx.dll", CallingConvention = CallingConvention.Cdecl)]
	public static extern int ADL2_Overdrive_Caps(nint context, int adapterIndex, out int supported, out int enabled, out int version);

	[DllImport("atiadlxx.dll", CallingConvention = CallingConvention.Cdecl)]
	public static extern int ADL2_Overdrive8_Init_Setting_Get(nint context, int adapterIndex, ref OD8InitSetting init);

	[DllImport("atiadlxx.dll", CallingConvention = CallingConvention.Cdecl)]
	public static extern int ADL2_Overdrive8_Current_Setting_Get(nint context, int adapterIndex, ref OD8CurrentSetting current);

	[DllImport("atiadlxx.dll", CallingConvention = CallingConvention.Cdecl)]
	public static extern int ADL2_Overdrive8_Setting_Set(nint context, int adapterIndex, ref OD8SetSetting set, ref OD8CurrentSetting current);

	[DllImport("atiadlxx.dll", CallingConvention = CallingConvention.Cdecl)]
	public static extern int ADL2_New_QueryPMLogData_Get(nint context, int adapterIndex, ref PMLogDataOutput data);
}
