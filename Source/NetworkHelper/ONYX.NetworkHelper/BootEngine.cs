using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using Microsoft.Win32;

namespace ONYX.NetworkHelper;

internal static class BootEngine
{
	private static readonly HashSet<string> StorageGroups = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "Boot Bus Extender", "System Bus Extender", "SCSI Miniport", "Primary Disk", "SCSI Class", "Filter", "PNP Filter" };

	private static (int Code, string Out) Run(string exe, params string[] args)
	{
		try
		{
			ProcessStartInfo processStartInfo = new ProcessStartInfo
			{
				FileName = Path.Combine(Environment.SystemDirectory, exe),
				RedirectStandardOutput = true,
				RedirectStandardError = true,
				UseShellExecute = false,
				CreateNoWindow = true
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
			HelperLog.Warn(exe + " failed: " + ex.Message);
			return (Code: -1, Out: string.Empty);
		}
	}

	public static List<PowerInfoDto> BootEntries()
	{
		List<PowerInfoDto> list = new List<PowerInfoDto>();
		var (num, text) = Run("bcdedit.exe", "/enum", "firmware");
		if (num != 0 || text.Length == 0)
		{
			return list;
		}
		string id = null;
		string desc = null;
		string[] array = text.Replace("\r", "").Split('\n');
		for (int i = 0; i < array.Length; i++)
		{
			string text2 = array[i].Trim();
			if (text2.Length == 0)
			{
				Flush();
				continue;
			}
			if (text2.StartsWith("identifier", StringComparison.OrdinalIgnoreCase))
			{
				id = AfterKey(text2);
			}
			else if (text2.StartsWith("description", StringComparison.OrdinalIgnoreCase))
			{
				desc = AfterKey(text2);
			}
			if (list.Count >= 20)
			{
				break;
			}
		}
		Flush();
		return list;
		void Flush()
		{
			if (id != null && id.Length > 0 && desc != null && desc.Length > 0)
			{
				string text3 = desc.ToLowerInvariant();
				if (!text3.Contains("boot manager") && !text3.Contains("firmware application"))
				{
					list.Add(new PowerInfoDto
					{
						Id = id,
						Title = desc,
						Detail = "os",
						Kind = "os"
					});
				}
			}
			id = (desc = null);
		}
	}

	private static string AfterKey(string line)
	{
		int i;
		for (i = 0; i < line.Length && !char.IsWhiteSpace(line[i]); i++)
		{
		}
		int num = i;
		return line.Substring(num, line.Length - num).Trim();
	}

	public static bool RebootFirmware(int graceSec)
	{
		string text = Math.Clamp(graceSec, 0, 600).ToString();
		return Run("shutdown.exe", "/r", "/fw", "/f", "/t", text).Code == 0;
	}

	public static bool BootOnce(string entryId, int graceSec)
	{
		if (!LooksLikeGuid(entryId))
		{
			return false;
		}
		if (Run("bcdedit.exe", "/set", "{fwbootmgr}", "bootsequence", entryId).Code != 0)
		{
			return false;
		}
		string text = Math.Clamp(graceSec, 0, 600).ToString();
		return Run("shutdown.exe", "/r", "/f", "/t", text).Code == 0;
	}

	private static bool LooksLikeGuid(string s)
	{
		s = s.Trim();
		if (s.StartsWith("{") && s.EndsWith("}"))
		{
			string text = s;
			s = text.Substring(1, text.Length - 1 - 1);
		}
		Guid result;
		return Guid.TryParse(s, out result);
	}

	public static bool SafebootWithAutoRevert(int graceSec, out string error)
	{
		error = string.Empty;
		if (!SafeModeCanReachBootDisk(out string blocker))
		{
			error = "unsafe_storage:" + blocker;
			HelperLog.Warn("safeboot: refused — boot storage driver '" + blocker + "' is not permitted in SafeBoot\\Minimal");
			return false;
		}
		string text = CopyCurrentEntry();
		if (text == null)
		{
			error = "copy_failed";
			return false;
		}
		if (Run("bcdedit.exe", "/set", text, "safeboot", "minimal").Code != 0)
		{
			DeleteEntry(text);
			error = "set_failed";
			return false;
		}
		if (Run("bcdedit.exe", "/bootsequence", text).Code != 0)
		{
			DeleteEntry(text);
			error = "seq_failed";
			return false;
		}
		SetRunOnceCleanup(text);
		HelperLog.Info("safeboot: one-shot entry " + text + " armed via bootsequence");
		Run("shutdown.exe", "/r", "/f", "/t", Math.Clamp(graceSec, 0, 600).ToString());
		return true;
	}

	private static bool SafeModeCanReachBootDisk(out string blocker)
	{
		blocker = string.Empty;
		try
		{
			using RegistryKey registryKey = Registry.LocalMachine.OpenSubKey("SYSTEM\\CurrentControlSet\\Control\\SafeBoot\\Minimal");
			if (registryKey == null)
			{
				blocker = "SafeBoot\\Minimal";
				return false;
			}
			HashSet<string> hashSet = new HashSet<string>(registryKey.GetSubKeyNames(), StringComparer.OrdinalIgnoreCase);
			using RegistryKey registryKey2 = Registry.LocalMachine.OpenSubKey("SYSTEM\\CurrentControlSet\\Services");
			if (registryKey2 == null)
			{
				blocker = "Services";
				return false;
			}
			string[] subKeyNames = registryKey2.GetSubKeyNames();
			foreach (string text in subKeyNames)
			{
				using RegistryKey registryKey3 = registryKey2.OpenSubKey(text);
				if (registryKey3 != null)
				{
					object value = registryKey3.GetValue("Start");
					if (value is int && (int)value == 0 && registryKey3.GetValue("Type") is int num && (num == 1 || num == 2) && registryKey3.GetValue("Group") is string item && StorageGroups.Contains(item) && !hashSet.Contains(text) && !hashSet.Contains(item))
					{
						blocker = text;
						return false;
					}
				}
			}
			return true;
		}
		catch (Exception ex)
		{
			HelperLog.Warn("safeboot preflight failed: " + ex.Message);
			blocker = "preflight_error";
			return false;
		}
	}

	private static string? CopyCurrentEntry()
	{
		var (num, text) = Run("bcdedit.exe", "/copy", "{current}", "/d", "ONYX Safe Mode (one-time)");
		if (num != 0)
		{
			return null;
		}
		int num2 = text.IndexOf('{');
		int num3 = text.IndexOf('}');
		if (num2 < 0 || num3 <= num2)
		{
			return null;
		}
		int num4 = num2;
		string text2 = text.Substring(num4, num3 + 1 - num4);
		if (!LooksLikeGuid(text2))
		{
			return null;
		}
		return text2;
	}

	private static void DeleteEntry(string id)
	{
		if (LooksLikeGuid(id))
		{
			Run("bcdedit.exe", "/delete", id, "/cleanup");
		}
	}

	private static void SetRunOnceCleanup(string id)
	{
		try
		{
			using RegistryKey registryKey = Registry.LocalMachine.CreateSubKey("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\RunOnce");
			registryKey?.SetValue("*OnyxSafebootCleanup", "cmd.exe /c bcdedit /delete " + id + " /cleanup & bcdedit /deletevalue {current} safeboot");
		}
		catch (Exception ex)
		{
			HelperLog.Warn("safeboot cleanup RunOnce failed: " + ex.Message);
		}
	}
}
