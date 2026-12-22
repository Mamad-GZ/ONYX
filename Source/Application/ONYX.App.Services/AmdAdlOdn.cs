using System.Runtime.InteropServices;

namespace ONYX.App.Services;

internal static class AmdAdlOdn
{
	private const CallingConvention CC = CallingConvention.Cdecl;

	private const string Dll = "atiadlxx.dll";

	public const int ModeCurrent = 0;

	public const int ModeDefault = 1;

	public const int ModeAuto = 2;

	public const int ModeManual = 3;

	public const int HeaderInts = 3;

	public const int LevelInts = 4;

	public const int LevelBytes = 16;

	public const int FieldClock = 0;

	public const int FieldVddc = 1;

	public const int FieldEnabled = 2;

	public const int FieldControl = 3;

	public const int TableBufBytes = 8192;

	public const int MaxLevelsCeiling = 32;

	public const int CapsHeaderInts = 2;

	public const int RangeInts = 5;

	public const int CapsInts = 52;

	public const int RngEngineClock = 0;

	public const int RngMemoryClock = 1;

	public const int RngVddc = 2;

	public const int RngPower = 3;

	public const int RngPowerTuneTemp = 4;

	public const int RngFanTemp = 5;

	public const int RngFanSpeed = 6;

	public const int RngMinPerfClock = 7;

	public const int PsInts = 18;

	public const int PsCoreClock = 0;

	public const int PsMemoryClock = 1;

	public const int PsActivityPct = 6;

	public const int PsCoreLevel = 7;

	public const int PsVddc = 16;

	public const int PsVddci = 17;

	public const int PowerInts = 3;

	public const int PowerTdp = 1;

	public const int PowerMaxTemp = 2;

	public const int Od5FanStructSize = 20;

	public const int Od5FanInts = 5;

	public const int Od5FanSpeedIdx = 2;

	public const int Od5SpeedTypePercent = 1;

	public const int Od5SpeedTypeRpm = 2;

	[DllImport("atiadlxx.dll", CallingConvention = CallingConvention.Cdecl)]
	public static extern int ADL2_OverdriveN_CapabilitiesX2_Get(nint ctx, int adapter, nint caps);

	[DllImport("atiadlxx.dll", CallingConvention = CallingConvention.Cdecl)]
	public static extern int ADL2_OverdriveN_SystemClocksX2_Get(nint ctx, int adapter, nint levels);

	[DllImport("atiadlxx.dll", CallingConvention = CallingConvention.Cdecl)]
	public static extern int ADL2_OverdriveN_SystemClocksX2_Set(nint ctx, int adapter, nint levels);

	[DllImport("atiadlxx.dll", CallingConvention = CallingConvention.Cdecl)]
	public static extern int ADL2_OverdriveN_MemoryClocksX2_Get(nint ctx, int adapter, nint levels);

	[DllImport("atiadlxx.dll", CallingConvention = CallingConvention.Cdecl)]
	public static extern int ADL2_OverdriveN_MemoryClocksX2_Set(nint ctx, int adapter, nint levels);

	[DllImport("atiadlxx.dll", CallingConvention = CallingConvention.Cdecl)]
	public static extern int ADL2_OverdriveN_PowerLimit_Get(nint ctx, int adapter, nint setting);

	[DllImport("atiadlxx.dll", CallingConvention = CallingConvention.Cdecl)]
	public static extern int ADL2_OverdriveN_PowerLimit_Set(nint ctx, int adapter, nint setting);

	[DllImport("atiadlxx.dll", CallingConvention = CallingConvention.Cdecl)]
	public static extern int ADL2_OverdriveN_PerformanceStatus_Get(nint ctx, int adapter, nint status);

	[DllImport("atiadlxx.dll", CallingConvention = CallingConvention.Cdecl)]
	public static extern int ADL2_OverdriveN_Temperature_Get(nint ctx, int adapter, int tempType, out int temperature);

	[DllImport("atiadlxx.dll", CallingConvention = CallingConvention.Cdecl)]
	public static extern int ADL2_Overdrive5_FanSpeed_Get(nint ctx, int adapter, int thermalControllerIndex, nint fanSpeedValue);

	[DllImport("atiadlxx.dll", CallingConvention = CallingConvention.Cdecl)]
	public static extern int ADL2_Overdrive6_CurrentPower_Get(nint ctx, int adapter, int powerType, out int power);

	public static nint AllocZeroed(int bytes)
	{
		nint num = Marshal.AllocHGlobal(bytes);
		for (int i = 0; i < bytes / 4; i++)
		{
			Marshal.WriteInt32(num, i * 4, 0);
		}
		return num;
	}

	public static void PutInt(nint p, int intIndex, int value)
	{
		Marshal.WriteInt32(p, intIndex * 4, value);
	}

	public static int GetInt(nint p, int intIndex)
	{
		return Marshal.ReadInt32(p, intIndex * 4);
	}

	public static int[] ReadInts(nint p, int count)
	{
		int[] array = new int[count];
		for (int i = 0; i < count; i++)
		{
			array[i] = Marshal.ReadInt32(p, i * 4);
		}
		return array;
	}

	public static int LevelField(int level, int field)
	{
		return 3 + 4 * level + field;
	}
}
