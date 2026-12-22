using System;
using System.Runtime.InteropServices;

namespace ONYX.NetworkHelper;

internal static class GpuLockEngine
{
	private const string Nvml = "nvml.dll";

	private const int NvmlSuccess = 0;

	private const double LockFloorFraction = 0.65;

	private const int ClockStepMhz = 15;

	public static string? LastFail { get; private set; }

	[DllImport("nvml.dll", EntryPoint = "nvmlInit_v2")]
	private static extern int NvmlInit();

	[DllImport("nvml.dll", EntryPoint = "nvmlShutdown")]
	private static extern int NvmlShutdown();

	[DllImport("nvml.dll", EntryPoint = "nvmlDeviceGetHandleByIndex_v2")]
	private static extern int NvmlGetHandle(uint index, out nint device);

	[DllImport("nvml.dll", EntryPoint = "nvmlDeviceSetGpuLockedClocks")]
	private static extern int NvmlSetLocked(nint device, uint minMhz, uint maxMhz);

	[DllImport("nvml.dll", EntryPoint = "nvmlDeviceResetGpuLockedClocks")]
	private static extern int NvmlResetLocked(nint device);

	public static bool SetLocked(int minMhz, int maxMhz)
	{
		if (minMhz <= 0 || maxMhz < minMhz || maxMhz > 6000)
		{
			LastFail = $"sanity rejected before any driver call (min={minMhz}, max={maxMhz})";
			return false;
		}
		return WithDevice("nvmlDeviceSetGpuLockedClocks", (nint dev) => NvmlSetLocked(dev, (uint)minMhz, (uint)maxMhz));
	}

	public static int FloorFor(int targetMhz)
	{
		if (targetMhz <= 0)
		{
			return 0;
		}
		int num = (int)((double)targetMhz * 0.65);
		num -= num % 15;
		if (num < 15 || num >= targetMhz)
		{
			return targetMhz;
		}
		return num;
	}

	public static bool SetLockedForTune(int targetMhz, out int usedMin, out int usedMax)
	{
		usedMax = targetMhz;
		usedMin = FloorFor(targetMhz);
		return SetLocked(usedMin, usedMax);
	}

	public static bool Reset()
	{
		return WithDevice("nvmlDeviceResetGpuLockedClocks", NvmlResetLocked);
	}

	private static bool WithDevice(string what, Func<nint, int> action)
	{
		bool flag = false;
		try
		{
			int num = NvmlInit();
			if (num != 0)
			{
				return Fail($"nvmlInit_v2 rc={num}");
			}
			flag = true;
			int num2 = NvmlGetHandle(NvmlDevicePicker.PrimaryIndex(), out var device);
			if (num2 != 0 || device == IntPtr.Zero)
			{
				return Fail($"nvmlDeviceGetHandleByIndex_v2 rc={num2}");
			}
			int num3 = action(device);
			if (num3 != 0)
			{
				return Fail($"{what} rc={num3}");
			}
			LastFail = null;
			return true;
		}
		catch (DllNotFoundException)
		{
			return Fail("nvml.dll not found (driver too old?)");
		}
		catch (EntryPointNotFoundException)
		{
			return Fail(what + " export missing");
		}
		catch (Exception ex3)
		{
			return Fail(what + " threw " + ex3.GetType().Name);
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
		static bool Fail(string why)
		{
			LastFail = why;
			HelperLog.Info("gpu lock: " + why);
			return false;
		}
	}
}
