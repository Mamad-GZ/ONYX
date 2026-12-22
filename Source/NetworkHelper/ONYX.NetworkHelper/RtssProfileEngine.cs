using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using Microsoft.Win32;
using ONYX.Shared;

namespace ONYX.NetworkHelper;

internal static class RtssProfileEngine
{
	private static readonly Regex SafeExe = new Regex("^[A-Za-z0-9 _\\-\\.\\(\\)\\[\\]]{1,96}\\.exe$", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

	internal static string? InstallDir()
	{
		string[] array = new string[2] { "SOFTWARE\\WOW6432Node\\Unwinder\\RTSS", "SOFTWARE\\Unwinder\\RTSS" };
		foreach (string name in array)
		{
			try
			{
				using RegistryKey registryKey = Registry.LocalMachine.OpenSubKey(name);
				if (registryKey?.GetValue("InstallDir") is string text && File.Exists(Path.Combine(text, "RTSS.exe")) && Directory.Exists(Path.Combine(text, "Profiles")))
				{
					return text;
				}
			}
			catch
			{
			}
		}
		return null;
	}

	internal static string? ProfileNameFor(string? exe)
	{
		if (exe == null || !SafeExe.IsMatch(exe) || !(Path.GetFileName(exe) == exe))
		{
			return null;
		}
		return exe + ".cfg";
	}

	public static (int Changed, string? Error) DisableOwnStats(string? exe, string? rtssDir = null)
	{
		string text = rtssDir ?? InstallDir();
		if (text == null)
		{
			return (Changed: 0, Error: "rtss_not_installed");
		}
		string path = Path.Combine(text, "Profiles");
		List<string> list = new List<string> { Path.Combine(path, "Global") };
		string text2 = ProfileNameFor(exe);
		if (text2 != null)
		{
			list.Add(Path.Combine(path, text2));
		}
		int num = 0;
		foreach (string item in list)
		{
			if (File.Exists(item))
			{
				string text3 = Encoding.Latin1.GetString(File.ReadAllBytes(item));
				string text4 = RtssIni.Set(text3, "OSD", "EnableStat", "0");
				if ((object)text4 != text3 && !(text4 == text3))
				{
					string text5 = item + ".pgtmp";
					File.WriteAllBytes(text5, Encoding.Latin1.GetBytes(text4));
					File.Move(text5, item, overwrite: true);
					num++;
				}
			}
		}
		return (Changed: num, Error: null);
	}
}
