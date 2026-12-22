using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security;
using System.Security.AccessControl;
using System.Security.Principal;
using System.Text.Json;
using Microsoft.Win32;

namespace ONYX.NetworkHelper;

internal static class SysPolicyEngine
{
	private sealed record PolicyDef(string SubKey, string ValueName, int BlockValue, bool Protected = false, int? RestoreValue = null, bool GpFallback = false);

	private static readonly Dictionary<string, PolicyDef> Defs = new Dictionary<string, PolicyDef>(StringComparer.Ordinal)
	{
		["wu.noauto"] = new PolicyDef("SOFTWARE\\Policies\\Microsoft\\Windows\\WindowsUpdate\\AU", "NoAutoUpdate", 1),
		["wu.nonet"] = new PolicyDef("SOFTWARE\\Policies\\Microsoft\\Windows\\WindowsUpdate", "DoNotConnectToWindowsUpdateInternetLocations", 1),
		["wu.nodrv"] = new PolicyDef("SOFTWARE\\Policies\\Microsoft\\Windows\\WindowsUpdate", "ExcludeWUDriversInQualityUpdate", 1),
		["drv.searchorder"] = new PolicyDef("SOFTWARE\\Policies\\Microsoft\\Windows\\DriverSearching", "SearchOrderConfig", 0),
		["tel.notel"] = new PolicyDef("SOFTWARE\\Policies\\Microsoft\\Windows\\DataCollection", "AllowTelemetry", 0),
		["cloud.noonedrive"] = new PolicyDef("SOFTWARE\\Policies\\Microsoft\\Windows\\OneDrive", "DisableFileSyncNGSC", 1),
		["push.notoast"] = new PolicyDef("SOFTWARE\\Policies\\Microsoft\\Windows\\CurrentVersion\\PushNotifications", "NoCloudApplicationNotification", 1),
		["store.noauto"] = new PolicyDef("SOFTWARE\\Policies\\Microsoft\\WindowsStore", "AutoDownload", 2),
		["wid.nonews"] = new PolicyDef("SOFTWARE\\Policies\\Microsoft\\Dsh", "AllowNewsAndInterests", 0, Protected: false, null, GpFallback: true),
		["wu.medicoff"] = new PolicyDef("SYSTEM\\CurrentControlSet\\Services\\WaaSMedicSvc", "Start", 4, Protected: true, 3),
		["bg.deny"] = new PolicyDef("SOFTWARE\\Policies\\Microsoft\\Windows\\AppPrivacy", "LetAppsRunInBackground", 2),
		["do.mode0"] = new PolicyDef("SOFTWARE\\Policies\\Microsoft\\Windows\\DeliveryOptimization", "DODownloadMode", 0),
		["svc.merge"] = new PolicyDef("SYSTEM\\CurrentControlSet\\Control", "SvcHostSplitThresholdInKB", int.MaxValue, Protected: false, 3670016),
		["edge.nobg"] = new PolicyDef("SOFTWARE\\Policies\\Microsoft\\Edge", "BackgroundModeEnabled", 0),
		["edge.noboost"] = new PolicyDef("SOFTWARE\\Policies\\Microsoft\\Edge", "StartupBoostEnabled", 0),
		["copilot.off"] = new PolicyDef("SOFTWARE\\Policies\\Microsoft\\Windows\\WindowsCopilot", "TurnOffWindowsCopilot", 1)
	};

	private static readonly string BackupPath = Path.Combine(SysBackupIo.Dir, "policy_backup.json");

	private static readonly object Gate = new object();

	public static IReadOnlyList<string> AllIds => Defs.Keys.ToArray();

	private static bool TryUnprotect(string subKey)
	{
		try
		{
			using RegistryKey registryKey = Registry.LocalMachine.OpenSubKey(subKey, RegistryKeyPermissionCheck.ReadWriteSubTree, RegistryRights.TakeOwnership);
			if (registryKey == null)
			{
				return false;
			}
			SecurityIdentifier securityIdentifier = new SecurityIdentifier(WellKnownSidType.BuiltinAdministratorsSid, null);
			RegistrySecurity accessControl = registryKey.GetAccessControl();
			accessControl.SetOwner(securityIdentifier);
			registryKey.SetAccessControl(accessControl);
			using RegistryKey registryKey2 = Registry.LocalMachine.OpenSubKey(subKey, RegistryKeyPermissionCheck.ReadWriteSubTree, RegistryRights.ChangePermissions);
			if (registryKey2 == null)
			{
				return false;
			}
			RegistrySecurity accessControl2 = registryKey2.GetAccessControl();
			accessControl2.AddAccessRule(new RegistryAccessRule(securityIdentifier, RegistryRights.FullControl, InheritanceFlags.None, PropagationFlags.None, AccessControlType.Allow));
			registryKey2.SetAccessControl(accessControl2);
			return true;
		}
		catch (Exception ex)
		{
			HelperLog.Warn("take ownership failed for " + subKey + ": " + ex.Message);
			return false;
		}
	}

	private static Dictionary<string, int?> LoadBackup()
	{
		return SysBackupIo.LoadOrNew(BackupPath, () => new Dictionary<string, int?>(StringComparer.Ordinal));
	}

	private static void SaveBackup(Dictionary<string, int?> map)
	{
		SysBackupIo.Save(BackupPath, JsonSerializer.Serialize(map));
	}

	private static RegistryKey? OpenWritable(PolicyDef d)
	{
		try
		{
			return Registry.LocalMachine.OpenSubKey(d.SubKey, writable: true);
		}
		catch (Exception) when (d.Protected)
		{
			TryUnprotect(d.SubKey);
			return Registry.LocalMachine.OpenSubKey(d.SubKey, writable: true);
		}
	}

	public static (int Applied, int Rejected) Set(IReadOnlyList<string> ids)
	{
		lock (Gate)
		{
			Dictionary<string, int?> dictionary = LoadBackup();
			int num = 0;
			int num2 = 0;
			bool flag = default;
			foreach (string id in ids)
			{
				if (!HelperProtocol.IsValidPolicyId(id) || !Defs.TryGetValue(id, out PolicyDef value))
				{
					HelperLog.Warn("policy rejected (unknown id): " + id);
					num2++;
					continue;
				}
				try
				{
					if (LocalGpoEngine.Holds(id))
					{
						if (LocalGpoEngine.Set(id, value.SubKey, value.ValueName, value.BlockValue))
						{
							num++;
						}
						else
						{
							num2++;
						}
						continue;
					}
					using (RegistryKey registryKey = Registry.LocalMachine.OpenSubKey(value.SubKey))
					{
						if (registryKey?.GetValue(value.ValueName) is int num3 && num3 == value.BlockValue)
						{
							num++;
							continue;
						}
					}
					if (value.Protected)
					{
						TryUnprotect(value.SubKey);
					}
					using RegistryKey registryKey2 = Registry.LocalMachine.CreateSubKey(value.SubKey, writable: true);
					if (registryKey2 == null)
					{
						num2++;
						continue;
					}
					if (!dictionary.ContainsKey(id))
					{
						dictionary[id] = ((registryKey2.GetValue(value.ValueName) is int value2) ? new int?(value2) : ((int?)null));
						SysBackupIo.Save(BackupPath, JsonSerializer.Serialize(dictionary));
					}
					registryKey2.SetValue(value.ValueName, value.BlockValue, RegistryValueKind.DWord);
					num++;
				}
				catch (Exception ex) when (((Func<bool>)delegate
				{
					// Could not convert BlockContainer to single expression
					flag = value.GpFallback;
					if (flag)
					{
						flag = ((ex is UnauthorizedAccessException || ex is SecurityException) ? true : false);
					}
					return flag;
				}).Invoke())
				{
					HelperLog.Info($"policy {id}: direct write refused ({ex.Message}); trying Local Group Policy");
					if (LocalGpoEngine.Set(id, value.SubKey, value.ValueName, value.BlockValue))
					{
						num++;
					}
					else
					{
						num2++;
					}
				}
				catch (Exception ex2)
				{
					HelperLog.Warn("policy set failed " + id + ": " + ex2.Message);
					num2++;
				}
			}
			SaveBackup(dictionary);
			HelperLog.Info($"policy set: applied={num} rejected={num2}");
			return (Applied: num, Rejected: num2);
		}
	}

	public static (int Applied, int Rejected) Restore(IReadOnlyList<string> ids)
	{
		return RestoreCore(ids, null);
	}

	public static (int Applied, int Rejected) RestoreAll(List<string> failed)
	{
		return RestoreCore(AllIds, failed);
	}

	private static (int Applied, int Rejected) RestoreCore(IReadOnlyList<string> ids, List<string>? failed)
	{
		lock (Gate)
		{
			Dictionary<string, int?> dictionary = LoadBackup();
			int num = 0;
			int num2 = 0;
			int num3 = 0;
			foreach (string id in ids)
			{
				if (!Defs.TryGetValue(id, out PolicyDef value))
				{
					num2++;
					failed?.Add("policy:" + id);
					continue;
				}
				if (LocalGpoEngine.Holds(id))
				{
					if (LocalGpoEngine.Restore(id, value.SubKey, value.ValueName))
					{
						dictionary.Remove(id);
						num++;
					}
					else
					{
						num2++;
						failed?.Add("policy:" + id);
					}
					continue;
				}
				if (!dictionary.ContainsKey(id))
				{
					num3++;
					continue;
				}
				try
				{
					using RegistryKey registryKey = OpenWritable(value);
					if (registryKey == null)
					{
						dictionary.Remove(id);
						num++;
						continue;
					}
					int? num4 = dictionary[id];
					if (num4.HasValue)
					{
						int valueOrDefault = num4.GetValueOrDefault();
						registryKey.SetValue(value.ValueName, valueOrDefault, RegistryValueKind.DWord);
					}
					else
					{
						try
						{
							registryKey.DeleteValue(value.ValueName, throwOnMissingValue: false);
						}
						catch
						{
						}
					}
					int? num5 = registryKey.GetValue(value.ValueName) as int?;
					if (num5 != num4)
					{
						num2++;
						failed?.Add("policy:" + id);
						HelperLog.Warn($"policy restore verify failed {id}: want={num4?.ToString() ?? "absent"} got={num5?.ToString() ?? "absent"}");
					}
					else
					{
						dictionary.Remove(id);
						num++;
					}
				}
				catch (Exception ex)
				{
					HelperLog.Warn("policy restore failed " + id + ": " + ex.Message);
					num2++;
					failed?.Add("policy:" + id);
				}
			}
			SaveBackup(dictionary);
			HelperLog.Info($"policy restore: applied={num} rejected={num2} skipped-not-ours={num3}");
			return (Applied: num, Rejected: num2);
		}
	}
}
