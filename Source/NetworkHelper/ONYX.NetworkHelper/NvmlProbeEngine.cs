using System;
using System.Runtime.InteropServices;

namespace ONYX.NetworkHelper;

internal static class NvmlProbeEngine
{
	private const string Nvml = "nvml.dll";

	private const int Success = 0;

	private const int ClockGraphics = 0;

	private const int ClockMem = 2;

	private const int ThresholdAcousticMin = 4;

	private const int ThresholdAcousticCurr = 5;

	private const int ThresholdAcousticMax = 6;

	[DllImport("nvml.dll", EntryPoint = "nvmlInit_v2")]
	private static extern int Init();

	[DllImport("nvml.dll", EntryPoint = "nvmlShutdown")]
	private static extern int Shutdown();

	[DllImport("nvml.dll", EntryPoint = "nvmlDeviceGetHandleByIndex_v2")]
	private static extern int GetHandle(uint index, out nint device);

	[DllImport("nvml.dll", EntryPoint = "nvmlDeviceGetMaxClockInfo")]
	private static extern int GetMaxClockInfo(nint device, int type, out uint clockMhz);

	[DllImport("nvml.dll", EntryPoint = "nvmlDeviceGetTemperatureThreshold")]
	private static extern int GetTempThreshold(nint device, int thresholdType, out uint tempC);

	public static int? MaxClockKhz(int pstatesDomain, out string fail)
	{
		string localFail = "";
		int type = ((pstatesDomain == 4) ? 2 : 0);
		int? result = WithDevice((nint dev) =>
		{
			int maxClockInfo = GetMaxClockInfo(dev, type, out var clockMhz);
			if (maxClockInfo != 0)
			{
				localFail = $"nvmlDeviceGetMaxClockInfo(type={type}) rc={maxClockInfo}";
				return (int?)null;
			}
			if ((clockMhz < 100 || clockMhz > 60000) ? true : false)
			{
				localFail = $"max clock sanity failed (type={type}, {clockMhz}MHz)";
				return (int?)null;
			}
			return (int)(clockMhz * 1000);
		}, out string fail2);
		fail = ((localFail.Length > 0) ? localFail : fail2);
		return result;
	}

	public static string? AcousticThreshold(out string fail)
	{
		string localFail = "";
		string? result = WithDevice((nint dev) =>
		{
			int tempThreshold = GetTempThreshold(dev, 5, out var tempC);
			if (tempThreshold == 0)
			{
				int num = ((GetTempThreshold(dev, 4, out var tempC2) == 0) ? ((int)tempC2) : (-1));
				int num2 = ((GetTempThreshold(dev, 6, out var tempC3) == 0) ? ((int)tempC3) : (-1));
				return $"curr={tempC}°C min={((num < 0) ? "—" : (num + "°C"))} max={((num2 < 0) ? "—" : (num2 + "°C"))}";
			}
			localFail = $"nvmlDeviceGetTemperatureThreshold(ACOUSTIC_CURR) rc={tempThreshold}";
			return (string?)null;
		}, out string fail2);
		fail = ((localFail.Length > 0) ? localFail : fail2);
		return result;
	}

	public static void LogSurvey()
	{
		int? num = MaxClockKhz(0, out string fail);
		int? num2 = MaxClockKhz(4, out string fail2);
		string text;
		if (num.HasValue)
		{
			int valueOrDefault = num.GetValueOrDefault();
			text = $"{valueOrDefault / 1000}MHz";
		}
		else
		{
			text = "— (" + fail + ")";
		}
		string text2;
		if (num2.HasValue)
		{
			int valueOrDefault2 = num2.GetValueOrDefault();
			text2 = $"{valueOrDefault2 / 1000}MHz";
		}
		else
		{
			text2 = "— (" + fail2 + ")";
		}
		HelperLog.Info("nvml probe: factory max clocks — core " + text + " · mem " + text2);
		string text3 = AcousticThreshold(out string fail3);
		HelperLog.Info("nvml probe: acoustic (target temperature) threshold — " + (text3 ?? ("not available (" + fail3 + ")")) + " · read-only, nothing is wired to this yet");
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
			fail = "nvml export missing";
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
