using System;
using System.Collections.Generic;
using System.IO;
using Microsoft.Win32;

namespace ONYX.NetworkHelper;

internal static class SysIfeoEngine
{
	private const string Root = "SOFTWARE\\Microsoft\\Windows NT\\CurrentVersion\\Image File Execution Options";

	private static readonly string[] Blocked = new string[2] { "CompatTelRunner.exe", "DeviceCensus.exe" };

	private static string Killer => Path.Combine(Environment.SystemDirectory, "taskkill.exe");

	public static bool IsSeated()
	{
		string[] blocked = Blocked;
		foreach (string text in blocked)
		{
			try
			{
				using RegistryKey registryKey = Registry.LocalMachine.OpenSubKey("SOFTWARE\\Microsoft\\Windows NT\\CurrentVersion\\Image File Execution Options\\" + text);
				if (registryKey?.GetValue("Debugger") is string text2 && text2.EndsWith("taskkill.exe", StringComparison.OrdinalIgnoreCase))
				{
					return true;
				}
			}
			catch
			{
			}
		}
		return false;
	}

	public static (int Ok, int Failed) Set()
	{
		int num = 0;
		int num2 = 0;
		string[] blocked = Blocked;
		foreach (string text in blocked)
		{
			try
			{
				using RegistryKey registryKey = Registry.LocalMachine.OpenSubKey("SOFTWARE\\Microsoft\\Windows NT\\CurrentVersion\\Image File Execution Options\\" + text, writable: true) ?? Registry.LocalMachine.CreateSubKey("SOFTWARE\\Microsoft\\Windows NT\\CurrentVersion\\Image File Execution Options\\" + text, writable: true);
				if (registryKey == null)
				{
					num2++;
					continue;
				}
				if (registryKey.GetValue("Debugger") is string text2 && !text2.EndsWith("taskkill.exe", StringComparison.OrdinalIgnoreCase))
				{
					HelperLog.Info("ifeo: " + text + " already has someone else's debugger; left alone");
					continue;
				}
				registryKey.SetValue("Debugger", Killer, RegistryValueKind.String);
				if (registryKey.GetValue("Debugger") is string text3 && text3 == Killer)
				{
					num++;
				}
				else
				{
					num2++;
				}
			}
			catch (Exception ex)
			{
				num2++;
				HelperLog.Warn("ifeo set failed " + text + ": " + ex.Message);
			}
		}
		HelperLog.Info($"ifeo set: ok={num} failed={num2}");
		return (Ok: num, Failed: num2);
	}

	public static (int Ok, int Failed) Restore(List<string>? failed = null)
	{
		int num = 0;
		int num2 = 0;
		string[] blocked = Blocked;
		foreach (string text in blocked)
		{
			try
			{
				using RegistryKey registryKey = Registry.LocalMachine.OpenSubKey("SOFTWARE\\Microsoft\\Windows NT\\CurrentVersion\\Image File Execution Options\\" + text, writable: true);
				if (registryKey == null)
				{
					num++;
					continue;
				}
				if (!(registryKey.GetValue("Debugger") is string text2) || !text2.EndsWith("taskkill.exe", StringComparison.OrdinalIgnoreCase))
				{
					num++;
					continue;
				}
				registryKey.DeleteValue("Debugger", throwOnMissingValue: false);
				if (registryKey.GetValue("Debugger") == null)
				{
					num++;
					continue;
				}
				num2++;
				failed?.Add("ifeo:" + text);
			}
			catch (Exception ex)
			{
				num2++;
				failed?.Add("ifeo:" + text);
				HelperLog.Warn("ifeo restore failed " + text + ": " + ex.Message);
			}
		}
		blocked = Blocked;
		foreach (string text3 in blocked)
		{
			try
			{
				using RegistryKey registryKey2 = Registry.LocalMachine.OpenSubKey("SOFTWARE\\Microsoft\\Windows NT\\CurrentVersion\\Image File Execution Options\\" + text3);
				if (registryKey2 != null && registryKey2.ValueCount == 0 && registryKey2.SubKeyCount == 0)
				{
					registryKey2.Dispose();
					Registry.LocalMachine.DeleteSubKey("SOFTWARE\\Microsoft\\Windows NT\\CurrentVersion\\Image File Execution Options\\" + text3, throwOnMissingSubKey: false);
				}
			}
			catch
			{
			}
		}
		HelperLog.Info($"ifeo restore: ok={num} failed={num2}");
		return (Ok: num, Failed: num2);
	}
}
