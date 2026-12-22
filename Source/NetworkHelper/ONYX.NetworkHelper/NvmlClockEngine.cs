using System;
using System.Runtime.InteropServices;

namespace ONYX.NetworkHelper;

internal static class NvmlClockEngine
{
	private struct ClockOffsetV1
	{
		public uint Version;

		public int Type;

		public int Pstate;

		public int ClockOffsetMHz;

		public int MinClockOffsetMHz;

		public int MaxClockOffsetMHz;
	}

	private const string Nvml = "nvml.dll";

	private const int Success = 0;

	private const int ClockGraphics = 0;

	private const int ClockMem = 2;

	private static readonly uint ClockOffsetV1Version = (uint)(Marshal.SizeOf<ClockOffsetV1>() | 0x1000000);

	[DllImport("nvml.dll", EntryPoint = "nvmlInit_v2")]
	private static extern int Init();

	[DllImport("nvml.dll", EntryPoint = "nvmlShutdown")]
	private static extern int Shutdown();

	[DllImport("nvml.dll", EntryPoint = "nvmlDeviceGetHandleByIndex_v2")]
	private static extern int GetHandle(uint index, out nint device);

	[DllImport("nvml.dll", EntryPoint = "nvmlDeviceGetClockOffsets")]
	private static extern int GetClockOffsets(nint device, ref ClockOffsetV1 info);

	[DllImport("nvml.dll", EntryPoint = "nvmlDeviceSetClockOffsets")]
	private static extern int SetClockOffsets(nint device, ref ClockOffsetV1 info);

	[DllImport("nvml.dll", EntryPoint = "nvmlDeviceGetCurrentClocksEventReasons")]
	private static extern int GetEventReasons(nint device, out ulong reasons);

	[DllImport("nvml.dll", EntryPoint = "nvmlDeviceGetCurrentClocksThrottleReasons")]
	private static extern int GetThrottleReasons(nint device, out ulong reasons);

	private static int DomainToType(int pstatesDomain)
	{
		if (pstatesDomain != 4)
		{
			return 0;
		}
		return 2;
	}

	public static GpuClockEngine.ClockState? Read(int pstatesDomain, out string fail)
	{
		string localFail = "";
		GpuClockEngine.ClockState? result = WithDevice((nint dev) =>
		{
			ClockOffsetV1 info = new ClockOffsetV1
			{
				Version = ClockOffsetV1Version,
				Type = DomainToType(pstatesDomain),
				Pstate = 0
			};
			int clockOffsets = GetClockOffsets(dev, ref info);
			if (clockOffsets != 0)
			{
				localFail = $"nvmlDeviceGetClockOffsets rc={clockOffsets}";
				return (GpuClockEngine.ClockState?)null;
			}
			if (info.MinClockOffsetMHz > 0 || info.MaxClockOffsetMHz < 0 || info.MaxClockOffsetMHz > 6000 || info.MinClockOffsetMHz < -6000 || info.ClockOffsetMHz < info.MinClockOffsetMHz || info.ClockOffsetMHz > info.MaxClockOffsetMHz)
			{
				localFail = $"nvml offsets sanity failed (delta={info.ClockOffsetMHz}, min={info.MinClockOffsetMHz}, max={info.MaxClockOffsetMHz})";
				return (GpuClockEngine.ClockState?)null;
			}
			bool editable = info.MinClockOffsetMHz != 0 || info.MaxClockOffsetMHz != 0;
			return new GpuClockEngine.ClockState(info.ClockOffsetMHz * 1000, info.MinClockOffsetMHz * 1000, info.MaxClockOffsetMHz * 1000, editable);
		}, out string fail2);
		fail = ((localFail.Length > 0) ? localFail : fail2);
		return result;
	}

	public static bool Set(int deltaKhz, int pstatesDomain, out string fail)
	{
		string localFail = "";
		bool result = WithDevice((nint dev) =>
		{
			ClockOffsetV1 info = new ClockOffsetV1
			{
				Version = ClockOffsetV1Version,
				Type = DomainToType(pstatesDomain),
				Pstate = 0,
				ClockOffsetMHz = (int)Math.Round((double)deltaKhz / 1000.0)
			};
			int num = SetClockOffsets(dev, ref info);
			if (num != 0)
			{
				localFail = $"nvmlDeviceSetClockOffsets rc={num}";
				return (object?)null;
			}
			return new object();
		}, out string fail2) != null;
		fail = ((localFail.Length > 0) ? localFail : fail2);
		return result;
	}

	public static ulong? ReadThrottleReasons(out string via, out string fail)
	{
		string localVia = "";
		string localFail = "";
		ulong? result = WithDevice((nint dev) =>
		{
			try
			{
				if (GetEventReasons(dev, out var reasons) == 0)
				{
					localVia = "EventReasons";
					return reasons;
				}
			}
			catch (EntryPointNotFoundException)
			{
			}
			try
			{
				if (GetThrottleReasons(dev, out var reasons2) == 0)
				{
					localVia = "ThrottleReasons";
					return reasons2;
				}
				localFail = "both throttle-reason APIs returned non-zero";
			}
			catch (EntryPointNotFoundException)
			{
				localFail = "neither throttle-reason export exists";
			}
			return (ulong?)null;
		}, out string fail2);
		via = localVia;
		fail = ((localFail.Length > 0) ? localFail : fail2);
		return result;
	}

	private static T? WithDevice<T>(Func<nint, T?> action, out string fail)
	{
		fail = "";
		bool flag = false;
		try
		{
			int num = Init();
			if (num != 0)
			{
				fail = $"nvmlInit_v2 rc={num}";
				return default;
			}
			flag = true;
			int handle = GetHandle(NvmlDevicePicker.PrimaryIndex(), out var device);
			if (handle != 0 || device == IntPtr.Zero)
			{
				fail = $"nvmlDeviceGetHandleByIndex_v2 rc={handle}";
				return default;
			}
			return action(device);
		}
		catch (DllNotFoundException)
		{
			fail = "nvml.dll not found";
			return default;
		}
		catch (EntryPointNotFoundException)
		{
			fail = "nvml export missing (driver older than R555?)";
			return default;
		}
		catch (Exception ex3)
		{
			fail = "nvml threw " + ex3.GetType().Name;
			return default;
		}
		finally
		{
			if (flag)
			{
				try
				{
					Shutdown();
				}
				catch
				{
				}
			}
		}
	}
}
