using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace ONYX.NetworkHelper;

internal static class GpuFanEngine
{
	private const string Nvml = "nvml.dll";

	private const int NvmlSuccess = 0;

	public const int MinSafePercent = 30;

	// ---------------- NVML (fallback; duty reads + datacenter GPUs) ----------------

	[DllImport("nvml.dll", EntryPoint = "nvmlInit_v2")]
	private static extern int NvmlInit();

	[DllImport("nvml.dll", EntryPoint = "nvmlShutdown")]
	private static extern int NvmlShutdown();

	[DllImport("nvml.dll", EntryPoint = "nvmlDeviceGetHandleByIndex_v2")]
	private static extern int NvmlGetHandle(uint index, out nint device);

	[DllImport("nvml.dll", EntryPoint = "nvmlDeviceGetNumFans")]
	private static extern int NvmlGetNumFans(nint device, out uint count);

	[DllImport("nvml.dll", EntryPoint = "nvmlDeviceSetFanSpeed_v2")]
	private static extern int NvmlSetFanSpeed(nint device, uint fan, uint speed);

	[DllImport("nvml.dll", EntryPoint = "nvmlDeviceSetDefaultFanSpeed_v2")]
	private static extern int NvmlSetDefaultFanSpeed(nint device, uint fan);

	[DllImport("nvml.dll", EntryPoint = "nvmlDeviceGetFanSpeed_v2")]
	private static extern int NvmlGetFanSpeed(nint device, uint fan, out uint speed);

	// ---------------- NVAPI (primary on GeForce; SYSTEM permission required) ----------------

	private const string Nvapi = "nvapi64.dll";

	[DllImport(Nvapi, CallingConvention = CallingConvention.Cdecl, EntryPoint = "nvapi_QueryInterface")]
	private static extern nint QueryInterface(uint id);

	private const uint FnInitialize = 22079528u;

	private const uint FnEnumPhysicalGPUs = 3853292063u;

	private const uint FnGetCoolerSettings = 3658748736u;

	private const uint FnSetCoolerLevels = 2300551342u;

	private const uint FnClientFanCoolersGetStatus = 900650472u;

	private const uint FnClientFanCoolersGetControl = 2169184415u;

	private const uint FnClientFanCoolersSetControl = 2777248165u;

	private const uint FnGetTachReading = 1600160533u;

	private delegate int InitDelegate();

	private delegate int EnumGpusDelegate([Out] nint[] handles, out int count);

	private delegate int CoolerSettingsDelegate(nint gpu, int target, ref NvCoolerSettings settings);

	private delegate int CoolerLevelsDelegate(nint gpu, int coolerIndex, ref NvCoolerLevels levels);

	private delegate int FanCoolersGetStatusDelegate(nint gpu, ref NvFanCoolersStatus status);

	private delegate int FanCoolersGetControlDelegate(nint gpu, ref NvFanCoolerControl control);

	private delegate int FanCoolersSetControlDelegate(nint gpu, ref NvFanCoolerControl control);

	private delegate int TachReadingDelegate(nint gpu, out uint rpm);

	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	private struct NvLevel
	{
		public int Level;

		public uint Policy;
	}

	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	private struct NvCoolerLevels
	{
		public uint Version;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 20)]
		public NvLevel[] Levels;
	}

	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	private struct NvCooler
	{
		public int Type;

		public int Controller;

		public int DefaultMin;

		public int DefaultMax;

		public int CurrentMin;

		public int CurrentMax;

		public int CurrentLevel;

		public int DefaultPolicy;

		public int CurrentPolicy;

		public int Target;

		public int ControlType;

		public int Reserved1;

		public int Reserved2;
	}

	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	private struct NvCoolerSettings
	{
		public uint Version;

		public uint Count;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 20)]
		public NvCooler[] Cooler;
	}

	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	private struct NvFanCoolerControlItem
	{
		public uint CoolerId;

		public uint Level;

		public uint ControlMode;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 8)]
		public uint[] Reserved;
	}

	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	private struct NvFanCoolerControl
	{
		public uint Version;

		public uint Reserved0;

		public uint Count;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 8)]
		public uint[] Reserved1;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 32)]
		public NvFanCoolerControlItem[] Items;
	}

	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	private struct NvFanCoolersStatusItem
	{
		public uint CoolerId;

		public uint CurrentRpm;

		public uint CurrentMinLevel;

		public uint CurrentMaxLevel;

		public uint CurrentLevel;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 8)]
		public uint[] Reserved;
	}

	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	private struct NvFanCoolersStatus
	{
		public uint Version;

		public uint Count;

		public ulong R1;

		public ulong R2;

		public ulong R3;

		public ulong R4;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 32)]
		public NvFanCoolersStatusItem[] Items;
	}

	private static int MakeVersion<T>(int ver)
	{
		return Marshal.SizeOf<T>() | (ver << 16);
	}

	private static T GetDelegate<T>(uint id) where T : Delegate
	{
		try
		{
			nint num = QueryInterface(id);
			return (num == IntPtr.Zero) ? null : Marshal.GetDelegateForFunctionPointer<T>(num);
		}
		catch
		{
			return null;
		}
	}

	private static readonly object _nvGate = new object();

	private static bool _nvInitTried;

	private static bool _nvInitOk;

	private static nint _nvGpu;

	private static bool _nvManualCapable;

	private static InitDelegate _nvInitFn;

	private static CoolerLevelsDelegate _nvSetLevels;

	private static FanCoolersGetControlDelegate _nvGetCtrl;

	private static FanCoolersSetControlDelegate _nvSetCtrl;

	private static FanCoolersGetStatusDelegate _nvGetStatus;

	private static CoolerSettingsDelegate _nvGetSettings;

	private static TachReadingDelegate _nvTach;

	private static uint _lastPinLevel;

	private static long _lastPinUtcMs;

	private static bool _pinViaNvapi;

	public static string LastVia = "none";

	private static System.Threading.Timer _repinTimer;

	private static void EnsureRepin()
	{
		try
		{
			_repinTimer ??= new System.Threading.Timer(callback: delegate
			{
				try
				{
					lock (_nvGate)
					{
						if (!_pinViaNvapi || _lastPinUtcMs == 0L)
						{
							return;
						}
						if (_lastPinLevel == 0)
						{
							NvRestoreFanCoolers();
							return;
						}
						NvSetFanCoolers(_lastPinLevel);
					}
				}
				catch
				{
				}
			}, state: null, dueTime: 1500, period: 1500);
		}
		catch
		{
		}
	}

	private static void StopRepin()
		{
		_pinViaNvapi = false;
	}

	private static bool NvApiReady()
	{
		lock (_nvGate)
		{
			if (_nvInitTried)
			{
				return _nvInitOk;
			}
			_nvInitTried = true;
			try
			{
				_nvInitFn = GetDelegate<InitDelegate>(22079528u);
				if (_nvInitFn == null || _nvInitFn() != 0)
				{
					return false;
				}
				EnumGpusDelegate enumGpus = GetDelegate<EnumGpusDelegate>(3853292063u);
				if (enumGpus == null)
				{
					return false;
				}
				nint[] array = new nint[64];
				if (enumGpus(array, out var count) != 0 || count <= 0)
				{
					return false;
				}
				_nvGpu = array[count - 1];
				_nvSetLevels = GetDelegate<CoolerLevelsDelegate>(2300551342u);
				_nvGetCtrl = GetDelegate<FanCoolersGetControlDelegate>(2169184415u);
				_nvSetCtrl = GetDelegate<FanCoolersSetControlDelegate>(2777248165u);
				_nvGetStatus = GetDelegate<FanCoolersGetStatusDelegate>(900650472u);
				_nvGetSettings = GetDelegate<CoolerSettingsDelegate>(3658748736u);
				_nvTach = GetDelegate<TachReadingDelegate>(1600160533u);
				_nvInitOk = _nvSetCtrl != null && _nvGetCtrl != null || _nvSetLevels != null;
				if (_nvInitOk)
				{
					HelperLog.Info("gpu fan: nvapi ready, coolerApis levels=" + (_nvSetLevels != null) + " fanCtrl=" + (_nvSetCtrl != null));
				}
				return _nvInitOk;
			}
			catch (Exception ex)
			{
				HelperLog.Info("gpu fan: nvapi init failed (" + ex.GetType().Name + ")");
				return false;
			}
		}
	}

	private static bool NvGetControl(out NvFanCoolerControl control)
	{
		control = default(NvFanCoolerControl);
		if (_nvGetCtrl == null)
		{
			return false;
		}
		NvFanCoolerControl value = new NvFanCoolerControl
		{
			Version = (uint)MakeVersion<NvFanCoolerControl>(1),
			Reserved1 = new uint[8],
			Items = new NvFanCoolerControlItem[32]
		};
		for (int i = 0; i < 32; i++)
		{
			value.Items[i] = new NvFanCoolerControlItem { Reserved = new uint[8] };
		}
		if (_nvGetCtrl(_nvGpu, ref value) != 0 || value.Count == 0 || value.Count > 32)
		{
			return false;
		}
		control = value;
		return true;
	}

	private static bool NvSetFanCoolers(uint percent)
	{
		if (!NvGetControl(out var control))
		{
			return false;
		}
		for (int i = 0; i < control.Count; i++)
		{
			NvFanCoolerControlItem nvFanCoolerControlItem = control.Items[i];
			nvFanCoolerControlItem.ControlMode = 1u;
			nvFanCoolerControlItem.Level = percent;
			control.Items[i] = nvFanCoolerControlItem;
		}
		return _nvSetCtrl(_nvGpu, ref control) == 0;
	}

	private static bool NvRestoreFanCoolers()
	{
		if (!NvGetControl(out var control))
		{
			return false;
		}
		for (int i = 0; i < control.Count; i++)
		{
			NvFanCoolerControlItem nvFanCoolerControlItem = control.Items[i];
			nvFanCoolerControlItem.ControlMode = 0u;
			nvFanCoolerControlItem.Level = 0u;
			control.Items[i] = nvFanCoolerControlItem;
		}
		return _nvSetCtrl(_nvGpu, ref control) == 0;
	}

	private static bool NvSetCoolerLevels(uint percent)
	{
		if (_nvSetLevels == null)
		{
			return false;
		}
		for (int idx = 0; idx < 2; idx++)
		{
			NvCoolerLevels nvCoolerLevels = new NvCoolerLevels
			{
				Version = (uint)MakeVersion<NvCoolerLevels>(1),
				Levels = new NvLevel[20]
			};
			for (int j = 0; j < 20; j++)
			{
				nvCoolerLevels.Levels[j].Policy = 0u;
			}
			nvCoolerLevels.Levels[0].Level = (int)percent;
			nvCoolerLevels.Levels[0].Policy = 1u;
			if (_nvSetLevels(_nvGpu, idx, ref nvCoolerLevels) == 0)
			{
				return true;
			}
		}
		return false;
	}

	private static bool NvRestoreCoolerLevels()
	{
		if (_nvSetLevels == null)
		{
			return false;
		}
		bool result = false;
		for (int idx = 0; idx < 2; idx++)
		{
			NvCoolerLevels nvCoolerLevels = new NvCoolerLevels
			{
				Version = (uint)MakeVersion<NvCoolerLevels>(1),
				Levels = new NvLevel[20]
			};
			nvCoolerLevels.Levels[0].Policy = 0x20u;
			if (_nvSetLevels(_nvGpu, idx, ref nvCoolerLevels) == 0)
			{
				result = true;
			}
		}
		return result;
	}

	private static bool NvProbeManual()
	{
		if (!_nvInitOk)
		{
			return false;
		}
		try
		{
			if (_nvGetSettings != null)
			{
				NvCoolerSettings nvCoolerSettings = new NvCoolerSettings
				{
					Version = (uint)MakeVersion<NvCoolerSettings>(2),
					Cooler = new NvCooler[20]
				};
				if (_nvGetSettings(_nvGpu, 0, ref nvCoolerSettings) == 0 && nvCoolerSettings.Count > 0 && nvCoolerSettings.Count <= 20)
				{
					for (int i = 0; i < nvCoolerSettings.Count; i++)
					{
						if ((nvCoolerSettings.Cooler[i].DefaultPolicy | nvCoolerSettings.Cooler[i].CurrentPolicy) != 0)
						{
							return true;
						}
					}
				}
			}
			return _nvSetCtrl != null && NvGetControl(out _);
		}
		catch
		{
			return false;
		}
	}

	public static bool NvManualControlAvailable
	{
		get
		{
			if (!NvApiReady())
			{
				return false;
			}
			bool nvManualCapable = _nvManualCapable;
			if (!nvManualCapable)
			{
				nvManualCapable = (_nvManualCapable = NvProbeManual());
			}
			return nvManualCapable;
		}
	}

	public static bool SetPercent(int percent)
	{
		if (percent < 0 || percent > 100)
		{
			return false;
		}
		if (percent < 30)
		{
			HelperLog.Info($"gpu fan: {percent}% clamped to safe floor {30}%");
			percent = 30;
		}
		if (NvManualControlAvailable)
		{
			bool flag = false;
			try
			{
				flag = NvSetCoolerLevels((uint)percent) || NvSetFanCoolers((uint)percent);
			}
			catch (Exception ex2)
			{
				HelperLog.Info("gpu fan: nvapi set error (" + ex2.GetType().Name + ")");
			}
			if (flag)
			{
				_lastPinLevel = (uint)percent;
				_lastPinUtcMs = DateTime.UtcNow.Ticks / 10000L;
				_pinViaNvapi = true;
				LastVia = "nvapi";
				EnsureRepin();
				return true;
			}
		}
		bool flag2 = NvmlSetPercent(percent);
		LastVia = flag2 ? "nvml" : "none";
		return flag2;
	}

	public static bool Reset()
	{
		StopRepin();
		if (_nvInitOk && _nvManualCapable)
		{
			try
			{
				bool flag = NvRestoreCoolerLevels();
				bool flag2 = NvRestoreFanCoolers();
				if (flag || flag2)
				{
					_lastPinLevel = 0u;
					_lastPinUtcMs = 0L;
					return true;
				}
			}
			catch
			{
			}
		}
		return NvmlReset();
	}

	public static int? GetPercent()
	{
		if (NvManualControlAvailable && _lastPinUtcMs != 0L)
		{
			return (int)_lastPinLevel;
		}
		return NvmlGetPercent();
	}

	public static (int? Rpm, bool Fresh) GetFanRpm()
	{
		if (_nvInitOk && _nvTach != null)
		{
			try
			{
				if (_nvTach(_nvGpu, out var rpm) == 0)
				{
					return ((int)rpm, true);
				}
			}
			catch
			{
			}
		}
		return (null, false);
	}

	public static (uint Level, long AgeMs) PinState()
	{
		if (_nvInitOk && _nvManualCapable && _lastPinUtcMs != 0L)
		{
			long num = DateTime.UtcNow.Ticks / 10000L - _lastPinUtcMs;
			return (_lastPinLevel, num);
		}
		int? num2 = NvmlGetPercent();
		return (num2.GetValueOrDefault() > 0 ? ((uint)num2.Value) : 0u, 86400000L);
	}

	private static bool NvmlSetPercent(int percent)
	{
		return WithDevice(delegate(nint dev)
		{
			uint num = FanCount(dev);
			bool result = false;
			for (uint num2 = 0u; num2 < num; num2++)
			{
				if (NvmlSetFanSpeed(dev, num2, (uint)percent) == 0)
				{
					result = true;
				}
			}
			return result;
		});
	}

	private static bool NvmlReset()
	{
		return WithDevice(delegate(nint dev)
		{
			uint num = FanCount(dev);
			bool result = false;
			for (uint num2 = 0u; num2 < num; num2++)
			{
				if (NvmlSetDefaultFanSpeed(dev, num2) == 0)
				{
					result = true;
				}
			}
			return result;
		});
	}

	private static int? NvmlGetPercent()
	{
		int? result = null;
		WithDevice(delegate(nint dev)
		{
			if (NvmlGetFanSpeed(dev, 0u, out var speed) == 0 && speed <= 100)
			{
				result = (int)speed;
				return true;
			}
			return false;
		});
		return result;
	}

	private static uint FanCount(nint dev)
	{
		if (NvmlGetNumFans(dev, out var count) != 0 || count == 0 || count > 8)
		{
			return 1u;
		}
		return count;
	}

	private static bool WithDevice(Func<nint, bool> action)
	{
		bool flag = false;
		try
		{
			if (NvmlInit() != 0)
			{
				return false;
			}
			flag = true;
			if (NvmlGetHandle(NvmlDevicePicker.PrimaryIndex(), out var device) != 0 || device == IntPtr.Zero)
			{
				return false;
			}
			return action(device);
		}
		catch (DllNotFoundException)
		{
			HelperLog.Info("gpu fan: nvml.dll not found (driver too old?)");
			return false;
		}
		catch (EntryPointNotFoundException)
		{
			HelperLog.Info("gpu fan: nvmlDeviceSetFanSpeed_v2 missing (driver too old)");
			return false;
		}
		catch (Exception ex3)
		{
			HelperLog.Info("gpu fan: nvml error (" + ex3.GetType().Name + ")");
			return false;
		}
		finally
		{
			if (flag)
			{
				try
				{
					NvmlShutdown();
				}
				catch
				{
				}
			}
		}
	}
}
