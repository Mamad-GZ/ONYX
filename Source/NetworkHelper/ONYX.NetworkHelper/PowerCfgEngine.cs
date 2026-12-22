using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;

namespace ONYX.NetworkHelper;

internal static class PowerCfgEngine
{
	private const string SubSleep = "238c9fa8-0aad-41ed-83f4-97be242c8f20";

	private const string AllowWakeSetting = "bd3b718a-0680-4d9d-8ab2-e1d2b4ac806d";

	private static (int Code, string Out) Run(params string[] args)
	{
		try
		{
			ProcessStartInfo processStartInfo = new ProcessStartInfo
			{
				FileName = Path.Combine(Environment.SystemDirectory, "powercfg.exe"),
				RedirectStandardOutput = true,
				RedirectStandardError = true,
				UseShellExecute = false,
				CreateNoWindow = true,
				StandardOutputEncoding = Encoding.UTF8
			};
			foreach (string item in args)
			{
				processStartInfo.ArgumentList.Add(item);
			}
			using Process process = Process.Start(processStartInfo);
			if (process == null)
			{
				return (Code: -1, Out: string.Empty);
			}
			string text = process.StandardOutput.ReadToEnd();
			string text2 = process.StandardError.ReadToEnd();
			process.WaitForExit(15000);
			return (Code: process.HasExited ? process.ExitCode : (-1), Out: text + ((text2.Length > 0) ? ("\n" + text2) : ""));
		}
		catch (Exception ex)
		{
			HelperLog.Warn("powercfg failed: " + ex.Message);
			return (Code: -1, Out: string.Empty);
		}
	}

	public static List<PowerInfoDto> Requests()
	{
		var (num, text) = Run("/requests");
		if (num == 0 && text.Length != 0)
		{
			return ParseRequests(text);
		}
		return new List<PowerInfoDto>();
	}

	internal static List<PowerInfoDto> ParseRequests(string outp)
	{
		List<PowerInfoDto> list = new List<PowerInfoDto>();
		string text = "system";
		string[] array = outp.Replace("\r", "").Split('\n');
		for (int i = 0; i < array.Length; i++)
		{
			string text2 = array[i].Trim();
			if (text2.Length == 0)
			{
				continue;
			}
			string text3 = text2.ToUpperInvariant();
			bool flag;
			switch (text3)
			{
			case "DISPLAY:":
			case "SYSTEM:":
			case "AWAYMODE:":
			case "EXECUTION:":
			case "PERFBOOST:":
			case "ACTIVELOCKSCREEN:":
				flag = true;
				break;
			default:
				flag = false;
				break;
			}
			if (flag)
			{
				text = text3.TrimEnd(':') switch
				{
					"DISPLAY" => "display", 
					"EXECUTION" => "execution", 
					"AWAYMODE" => "awaymode", 
					_ => "system", 
				};
			}
			else
			{
				if (text3 == "NONE." || text3 == "NONE")
				{
					continue;
				}
				string text4 = text2;
				string detail = text;
				int num = text2.IndexOf(']');
				if (text2.StartsWith("[") && num > 0)
				{
					string text5 = text2.Substring(1, num - 1);
					string text6 = text2;
					int num2 = num + 1;
					string text7 = text6.Substring(num2, text6.Length - num2).Trim();
					int num3 = text7.IndexOf("  ", StringComparison.Ordinal);
					string text8 = ((num3 > 0) ? text7.Substring(0, num3).Trim() : text7);
					string text9;
					if (num3 <= 0)
					{
						text9 = "";
					}
					else
					{
						text6 = text7;
						num2 = num3;
						text9 = text6.Substring(num2, text6.Length - num2).Trim();
					}
					string text10 = text9;
					string text11 = text8;
					int num4 = text8.LastIndexOfAny(new char[2] { '\\', '/' });
					if (num4 >= 0 && num4 < text8.Length - 1)
					{
						text6 = text8;
						num2 = num4 + 1;
						text11 = text6.Substring(num2, text6.Length - num2);
					}
					text4 = ((text11.Length > 0) ? text11 : text5);
					detail = ((text10.Length > 0) ? text10 : text5);
				}
				list.Add(new PowerInfoDto
				{
					Id = text4,
					Title = text4,
					Detail = detail,
					Kind = text
				});
				if (list.Count >= 40)
				{
					break;
				}
			}
		}
		return list;
	}

	public static List<PowerInfoDto> WakeTimers()
	{
		var (num, text) = Run("/waketimers");
		if (num == 0 && text.Length != 0)
		{
			return ParseWakeTimers(text);
		}
		return new List<PowerInfoDto>();
	}

	internal static List<PowerInfoDto> ParseWakeTimers(string outp)
	{
		List<PowerInfoDto> list = new List<PowerInfoDto>();
		PowerInfoDto powerInfoDto = null;
		string[] array = outp.Replace("\r", "").Split('\n');
		for (int i = 0; i < array.Length; i++)
		{
			string text = array[i].Trim();
			if (text.Length == 0)
			{
				continue;
			}
			string text2 = text.ToUpperInvariant();
			if (text2.StartsWith("THERE ARE NO") || text2.Contains("NO ACTIVE WAKE TIMERS"))
			{
				break;
			}
			int num = text.IndexOf('[');
			int num2 = ((num >= 0) ? text.IndexOf(']', num) : (-1));
			if (num2 > num && num >= 0 && (text.StartsWith("Timer", StringComparison.OrdinalIgnoreCase) || text.StartsWith("[")))
			{
				if (powerInfoDto != null)
				{
					list.Add(powerInfoDto);
				}
				string text3 = text;
				int num3 = num2 + 1;
				string text4 = text3.Substring(num3, text3.Length - num3).Trim();
				int num4 = text4.IndexOf(" expires", StringComparison.OrdinalIgnoreCase);
				string text5 = ((num4 > 0) ? text4.Substring(0, num4).Trim() : text4);
				string text6 = text5;
				int num5 = text5.IndexOf('(');
				int num6 = text5.IndexOf(')');
				if (num5 >= 0 && num6 > num5)
				{
					num3 = num5 + 1;
					text6 = text5.Substring(num3, num6 - num3).Trim();
				}
				else
				{
					int num7 = text5.LastIndexOfAny(new char[2] { '\\', '/' });
					if (num7 >= 0 && num7 < text5.Length - 1)
					{
						text3 = text5;
						num3 = num7 + 1;
						text6 = text3.Substring(num3, text3.Length - num3).Trim();
					}
				}
				powerInfoDto = new PowerInfoDto
				{
					Id = text6,
					Title = ((text6.Length > 0) ? text6 : "تایمر"),
					Detail = "",
					Kind = "timer"
				};
			}
			else if (powerInfoDto != null && powerInfoDto.Detail.Length == 0)
			{
				string text7 = text;
				int num8 = text7.IndexOf(':');
				if (text7.StartsWith("Reason", StringComparison.OrdinalIgnoreCase) && num8 >= 0)
				{
					string text3 = text7;
					int num3 = num8 + 1;
					text7 = text3.Substring(num3, text3.Length - num3).Trim();
				}
				powerInfoDto.Detail = ((text7.Length > 100) ? text7.Substring(0, 100) : text7);
			}
			if (list.Count >= 30)
			{
				break;
			}
		}
		if (powerInfoDto != null && list.Count < 30)
		{
			list.Add(powerInfoDto);
		}
		return list;
	}

	public static List<PowerInfoDto> WakeDevices()
	{
		HashSet<string> armed = DeviceLines("wake_armed");
		HashSet<string> programmable = DeviceLines("wake_programmable");
		List<PowerInfoDto> list = new List<PowerInfoDto>();
		HashSet<string> seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		void Add(string name)
		{
			if (seen.Add(name) && list.Count < 40)
			{
				list.Add(new PowerInfoDto
				{
					Id = name,
					Title = name,
					Detail = "",
					Kind = "device",
					On = armed.Contains(name)
				});
			}
		}
		// wake_programmable is exactly the set whose wake permission Windows lets
		// us change; wake_armed adds whatever is enabled right now.
		foreach (string item in programmable)
		{
			Add(item);
		}
		foreach (string item2 in armed)
		{
			Add(item2);
		}
		return list;
	}

	private static HashSet<string> DeviceLines(string query)
	{
		HashSet<string> hashSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		var (num, text) = Run("-devicequery", query);
		if (num != 0)
		{
			return hashSet;
		}
		string[] array = text.Replace("\r", "").Split('\n');
		for (int i = 0; i < array.Length; i++)
		{
			string text2 = array[i].Trim();
			if (text2.Length > 0 && !text2.StartsWith("NONE", StringComparison.OrdinalIgnoreCase))
			{
				hashSet.Add(text2);
			}
		}
		return hashSet;
	}

	public static (bool Ok, string? Error) SetDeviceWake(string deviceName, bool enable)
	{
		if (string.IsNullOrWhiteSpace(deviceName))
		{
			return (Ok: false, Error: "invalid_device");
		}
		bool flag = DeviceLines("wake_programmable").Contains(deviceName);
		bool flag2 = DeviceLines("wake_armed").Contains(deviceName);
		if (!flag && !flag2)
		{
			return (Ok: false, Error: "device_not_wake_capable");
		}
		if (enable == flag2)
		{
			return (Ok: true, Error: null);
		}
		var (code, text) = Run(enable ? "-deviceenablewake" : "-devicedisablewake", deviceName);
		if (code != 0)
		{
			HelperLog.Warn($"pwr: device wake '{deviceName}' {(enable ? "on" : "off")} powercfg exit={code}: {text.Trim()}");
			return (Ok: false, Error: (IsAccessDenied(text) ? "access_denied" : "powercfg_failed"));
		}
		bool flag3 = DeviceLines("wake_armed").Contains(deviceName);
		if (flag3 == enable)
		{
			return (Ok: true, Error: null);
		}
		HelperLog.Warn($"pwr: device wake '{deviceName}' {(enable ? "on" : "off")} did not take effect (armed={flag3})");
		return (Ok: false, Error: (enable ? "not_armed" : "still_armed"));
	}

	private static bool IsAccessDenied(string output)
	{
		return output.IndexOf("denied", StringComparison.OrdinalIgnoreCase) >= 0 || output.IndexOf("permission", StringComparison.OrdinalIgnoreCase) >= 0 || output.IndexOf("0x5", StringComparison.OrdinalIgnoreCase) >= 0 || output.IndexOf("دسترسی", StringComparison.Ordinal) >= 0;
	}

	public static bool SetAllowWakeTimers(bool enable)
	{
		string text = (enable ? "1" : "0");
		bool flag = true;
		foreach (string item3 in Schemes())
		{
			int item = Run("/setacvalueindex", item3, "238c9fa8-0aad-41ed-83f4-97be242c8f20", "bd3b718a-0680-4d9d-8ab2-e1d2b4ac806d", text).Code;
			int item2 = Run("/setdcvalueindex", item3, "238c9fa8-0aad-41ed-83f4-97be242c8f20", "bd3b718a-0680-4d9d-8ab2-e1d2b4ac806d", text).Code;
			if (item != 0 || item2 != 0)
			{
				flag = false;
				HelperLog.Warn($"pwr: allow-wake write failed on scheme {item3} (ac={item} dc={item2})");
			}
		}
		var (num, text2) = Run("/setactive", "SCHEME_CURRENT");
		if (num != 0)
		{
			flag = false;
			HelperLog.Warn($"pwr: /setactive failed ({num}): {text2.Trim()}");
		}
		var (num2, input) = Run("/query", "SCHEME_CURRENT", "238c9fa8-0aad-41ed-83f4-97be242c8f20", "bd3b718a-0680-4d9d-8ab2-e1d2b4ac806d");
		if (num2 != 0)
		{
			HelperLog.Warn($"pwr: allow-wake verify query failed ({num2})");
			return false;
		}
		int want = (enable ? 1 : 0);
		List<int> list = new List<int>();
		foreach (Match item4 in Regex.Matches(input, "0x([0-9a-fA-F]{1,8})\\b"))
		{
			if (int.TryParse(item4.Groups[1].Value, NumberStyles.HexNumber, null, out var result))
			{
				list.Add(result);
			}
		}
		if (list.Count < 2 || list.Exists((int v) => v != want))
		{
			HelperLog.Warn($"pwr: allow-wake readback mismatch — wanted {want} on AC+DC, read [{string.Join(",", list)}]");
			return false;
		}
		if (!flag)
		{
			HelperLog.Info("pwr: some non-active schemes were not written, but the active scheme verified — reporting success");
		}
		HelperLog.Info($"pwr: allow wake timers verified = {want} on active scheme (AC+DC)");
		return true;
	}

	private static List<string> Schemes()
	{
		List<string> list = new List<string>();
		var (num, input) = Run("/list");
		if (num == 0)
		{
			foreach (Match item in Regex.Matches(input, "GUID:\\s*([0-9a-fA-F]{8}-[0-9a-fA-F-]{27})"))
			{
				if (!list.Contains(item.Groups[1].Value))
				{
					list.Add(item.Groups[1].Value);
				}
			}
		}
		if (list.Count == 0)
		{
			list.Add("SCHEME_CURRENT");
		}
		return list;
	}
}
