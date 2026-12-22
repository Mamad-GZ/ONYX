using System;
using System.Runtime.InteropServices;

namespace ONYX.NetworkHelper;

internal static class NvmlPowerEngine
{
	public sealed record PowerMwState(uint EnforcedMw, uint MinMw, uint DefaultMw, uint MaxMw);

	private const string Nvml = "nvml.dll";

	private const int Success = 0;

	private const uint MwSanityMin = 1000u;

	private const uint MwSanityMax = 2000000u;

	[DllImport("nvml.dll", EntryPoint = "nvmlInit_v2")]
	private static extern int Init();

	[DllImport("nvml.dll", EntryPoint = "nvmlShutdown")]
	private static extern int Shutdown();

	[DllImport("nvml.dll", EntryPoint = "nvmlDeviceGetHandleByIndex_v2")]
	private static extern int GetHandle(uint index, out nint device);

	[DllImport("nvml.dll", EntryPoint = "nvmlDeviceGetPowerManagementLimitConstraints")]
	private static extern int GetLimitConstraints(nint device, out uint minMw, out uint maxMw);

	[DllImport("nvml.dll", EntryPoint = "nvmlDeviceGetPowerManagementDefaultLimit")]
	private static extern int GetDefaultLimit(nint device, out uint mw);

	[DllImport("nvml.dll", EntryPoint = "nvmlDeviceGetEnforcedPowerLimit")]
	private static extern int GetEnforcedLimit(nint device, out uint mw);

	[DllImport("nvml.dll", EntryPoint = "nvmlDeviceSetPowerManagementLimit")]
	private static extern int SetLimit(nint device, uint mw);

	public static PowerMwState? Read(out string fail)
	{
		string localFail = "";
		PowerMwState? result = WithDevice((nint dev) =>
		{
			int limitConstraints = GetLimitConstraints(dev, out var minMw, out var maxMw);
			if (limitConstraints != 0)
			{
				localFail = $"nvmlDeviceGetPowerManagementLimitConstraints rc={limitConstraints}";
				return (PowerMwState?)null;
			}
			int defaultLimit = GetDefaultLimit(dev, out var mw);
			if (defaultLimit != 0)
			{
				localFail = $"nvmlDeviceGetPowerManagementDefaultLimit rc={defaultLimit}";
				return (PowerMwState?)null;
			}
			int enforcedLimit = GetEnforcedLimit(dev, out var mw2);
			if (enforcedLimit != 0)
			{
				localFail = $"nvmlDeviceGetEnforcedPowerLimit rc={enforcedLimit}";
				return (PowerMwState?)null;
			}
			bool flag = ((minMw < 1000 || minMw > 2000000) ? true : false);
			bool flag2 = flag;
			if (!flag2)
			{
				bool flag3 = ((maxMw < 1000 || maxMw > 2000000) ? true : false);
				flag2 = flag3;
			}
			bool flag4 = flag2;
			if (!flag4)
			{
				bool flag3 = ((mw < 1000 || mw > 2000000) ? true : false);
				flag4 = flag3;
			}
			bool flag5 = flag4;
			if (!flag5)
			{
				bool flag3 = ((mw2 < 1000 || mw2 > 2000000) ? true : false);
				flag5 = flag3;
			}
			if (flag5 || minMw > maxMw || mw < minMw || mw > maxMw)
			{
				localFail = $"nvml power sanity failed (enforced={mw2}, min={minMw}, def={mw}, max={maxMw})";
				return (PowerMwState?)null;
			}
			return new PowerMwState(mw2, minMw, mw, maxMw);
		}, out string fail2);
		fail = ((localFail.Length > 0) ? localFail : fail2);
		return result;
	}

	public static bool Set(uint mw, out string fail)
	{
		string localFail = "";
		bool result = WithDevice((nint dev) =>
		{
			int num = SetLimit(dev, mw);
			if (num != 0)
			{
				localFail = $"nvmlDeviceSetPowerManagementLimit({mw}) rc={num}";
				return (object?)null;
			}
			return new object();
		}, out string fail2) != null;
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
			fail = "nvml power export missing";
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
