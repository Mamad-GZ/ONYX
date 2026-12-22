using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using Microsoft.Win32;
using ONYX.App;

namespace ONYX.NetworkHelper;

internal static class SvcHostMergeEngine
{
	private const string ServicesKey = "SYSTEM\\CurrentControlSet\\Services";

	private const string ControlKey = "SYSTEM\\CurrentControlSet\\Control";

	private const string ValueName = "SvcHostSplitDisable";

	private const string ThresholdValue = "SvcHostSplitThresholdInKB";

	private const int WindowsDefaultThreshold = 3670016;

	private const string MarkerValue = "SvcHostMerged";

	private static readonly string LedgerPath = Path.Combine(SysBackupIo.Dir, "svchost_merge.json");

	private static readonly object Gate = new object();

	private static string MarkerKey => "SOFTWARE\\" + StoreEdition.DataFolder + "\\Debloat";

	internal static bool Eligible(int type, string? imagePath)
	{
		if ((type & 0x30) != 32 || (type & 0xF) != 0 || string.IsNullOrWhiteSpace(imagePath))
		{
			return false;
		}
		string text = Environment.ExpandEnvironmentVariables(imagePath.Trim());
		return string.Equals(text.StartsWith('"') ? text.Split('"').ElementAtOrDefault(1) : text.Split(' ', 2)[0], Path.Combine(Environment.SystemDirectory, "svchost.exe"), StringComparison.OrdinalIgnoreCase);
	}

	private static bool Excluded(string name)
	{
		if (!name.StartsWith("Xbl", StringComparison.OrdinalIgnoreCase) && !name.StartsWith("Xbox", StringComparison.OrdinalIgnoreCase))
		{
			return name.StartsWith("GamingServices", StringComparison.OrdinalIgnoreCase);
		}
		return true;
	}

	private static List<string> LoadLedger()
	{
		return SysBackupIo.LoadOrNew(LedgerPath, () => new List<string>());
	}

	private static void SaveLedger(List<string> l)
	{
		SysBackupIo.Save(LedgerPath, JsonSerializer.Serialize(l));
	}

	public static bool ThresholdIsOldMethodValue()
	{
		try
		{
			using RegistryKey registryKey = Registry.LocalMachine.OpenSubKey("SYSTEM\\CurrentControlSet\\Control");
			return registryKey?.GetValue("SvcHostSplitThresholdInKB") is int num && num == int.MaxValue;
		}
		catch
		{
			return false;
		}
	}

	public static bool IsSeated()
	{
		lock (Gate)
		{
			return LoadLedger().Count > 0;
		}
	}

	public static int Set()
	{
		lock (Gate)
		{
			List<string> list = LoadLedger();
			int num = 0;
			int num2 = 0;
			int num3 = 0;
			try
			{
				RestoreThresholdIfOurs();
				using RegistryKey registryKey = Registry.LocalMachine.OpenSubKey("SYSTEM\\CurrentControlSet\\Services");
				if (registryKey == null)
				{
					HelperLog.Warn("svchost-merge: services key unreadable");
					return 0;
				}
				string[] subKeyNames = registryKey.GetSubKeyNames();
				foreach (string text in subKeyNames)
				{
					try
					{
						using RegistryKey registryKey2 = registryKey.OpenSubKey(text);
						if (!(registryKey2?.GetValue("Start") is int))
						{
							continue;
						}
						if (Excluded(text) || !Eligible((registryKey2.GetValue("Type") as int?).GetValueOrDefault(), registryKey2.GetValue("ImagePath") as string))
						{
							num2++;
							if (!list.Contains(text) || !(registryKey2.GetValue("SvcHostSplitDisable") is int num4) || num4 != 1)
							{
								continue;
							}
							using (RegistryKey registryKey3 = registryKey.OpenSubKey(text, writable: true))
							{
								if (registryKey3 != null)
								{
									registryKey3.DeleteValue("SvcHostSplitDisable", throwOnMissingValue: false);
									if (registryKey3.GetValue("SvcHostSplitDisable") == null)
									{
										list.Remove(text);
										SaveLedger(list);
										num3++;
									}
								}
							}
							continue;
						}
						if (registryKey2.GetValue("SvcHostSplitDisable") != null)
						{
							continue;
						}
						using RegistryKey registryKey4 = registryKey.OpenSubKey(text, writable: true);
						if (registryKey4 != null && registryKey4.GetValue("SvcHostSplitDisable") == null)
						{
							if (!list.Contains(text))
							{
								list.Add(text);
							}
							SaveLedger(list);
							registryKey4.SetValue("SvcHostSplitDisable", 1, RegistryValueKind.DWord);
							if (registryKey4.GetValue("SvcHostSplitDisable") is int num5 && num5 == 1)
							{
								num++;
							}
						}
					}
					catch (Exception ex)
					{
						HelperLog.Warn("svchost-merge entry failed name=" + text + " error=" + ex.Message);
					}
				}
				if (num > 0)
				{
					SaveLedger(list);
					SetMarker(on: true);
				}
				SetMarker(list.Count > 0);
				HelperLog.Info($"svchost-merge set: registry_changed={num} legacy_ineligible_removed={num3} skipped={num2} ledger={list.Count} reboot_required={num + num3 > 0}; running process count not measured");
				return num;
			}
			catch (Exception ex2)
			{
				if (num > 0)
				{
					SaveLedger(list);
					SetMarker(on: true);
				}
				HelperLog.Warn("svchost-merge set failed: " + ex2.Message);
				return num;
			}
		}
	}

	public static (int Ok, int Failed) Restore()
	{
		return RestoreCore(null);
	}

	public static (int Ok, int Failed) RestoreAll(List<string> failed)
	{
		return RestoreCore(failed);
	}

	private static (int Ok, int Failed) RestoreCore(List<string>? failed)
	{
		lock (Gate)
		{
			List<string> list = LoadLedger();
			if (list.Count == 0)
			{
				RestoreThresholdIfOurs();
				SetMarker(on: false);
				return (Ok: 0, Failed: 0);
			}
			int num = 0;
			int num2 = 0;
			List<string> list2 = new List<string>();
			foreach (string item in list)
			{
				try
				{
					using RegistryKey registryKey = Registry.LocalMachine.OpenSubKey("SYSTEM\\CurrentControlSet\\Services\\" + item, writable: true);
					if (registryKey == null)
					{
						num++;
						continue;
					}
					registryKey.DeleteValue("SvcHostSplitDisable", throwOnMissingValue: false);
					if (registryKey.GetValue("SvcHostSplitDisable") == null)
					{
						num++;
						continue;
					}
					num2++;
					list2.Add(item);
					failed?.Add("svchost:" + item);
				}
				catch (Exception ex)
				{
					num2++;
					list2.Add(item);
					failed?.Add("svchost:" + item);
					HelperLog.Warn("svchost-merge restore failed " + item + ": " + ex.Message);
				}
			}
			SaveLedger(list2);
			RestoreThresholdIfOurs();
			SetMarker(list2.Count > 0);
			HelperLog.Info($"svchost-merge restore: ok={num} failed={num2}");
			return (Ok: num, Failed: num2);
		}
	}

	private static void RestoreThresholdIfOurs()
	{
		try
		{
			using RegistryKey registryKey = Registry.LocalMachine.OpenSubKey("SYSTEM\\CurrentControlSet\\Control", writable: true);
			if (registryKey?.GetValue("SvcHostSplitThresholdInKB") is int num && num == int.MaxValue)
			{
				registryKey.SetValue("SvcHostSplitThresholdInKB", 3670016, RegistryValueKind.DWord);
				HelperLog.Info("svchost-merge: migrated off the old threshold method");
			}
		}
		catch (Exception ex)
		{
			HelperLog.Warn("svchost-merge threshold migration failed: " + ex.Message);
		}
	}

	private static void SetMarker(bool on)
	{
		try
		{
			if (on)
			{
				using (RegistryKey registryKey = Registry.LocalMachine.CreateSubKey(MarkerKey, writable: true))
				{
					registryKey?.SetValue("SvcHostMerged", 1, RegistryValueKind.DWord);
					return;
				}
			}
			using RegistryKey registryKey2 = Registry.LocalMachine.OpenSubKey(MarkerKey, writable: true);
			registryKey2?.DeleteValue("SvcHostMerged", throwOnMissingValue: false);
		}
		catch
		{
		}
	}
}
