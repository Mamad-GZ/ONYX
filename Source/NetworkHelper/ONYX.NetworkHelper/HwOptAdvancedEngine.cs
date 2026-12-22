using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.Versioning;
using System.Text.Json;
using Microsoft.Win32;
using ONYX.App;

namespace ONYX.NetworkHelper;

[SupportedOSPlatform("windows")]
public static class HwOptAdvancedEngine
{
	internal sealed class MsiBackupEntry
	{
		public string Path { get; set; } = string.Empty;

		public int? Prev { get; set; }
	}

	private const string GraphicsDriversKey = "SYSTEM\\CurrentControlSet\\Control\\GraphicsDrivers";

	private const string PciEnumKey = "SYSTEM\\CurrentControlSet\\Enum\\PCI";

	private const string DisplayClassGuid = "{4d36e968-e325-11ce-bfc1-08002be10318}";

	private static readonly string MsiBackupPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData), InstallationIdentity.Current.FolderName, "hwopt_msi_backup.json");

	private static readonly string HagsBackupPath = Path.Combine(SysBackupIo.Dir, "hwopt_hags_backup.json");

	private static readonly object Gate = new object();

	public static int? HagsGet()
	{
		try
		{
			using RegistryKey registryKey = Registry.LocalMachine.OpenSubKey("SYSTEM\\CurrentControlSet\\Control\\GraphicsDrivers");
			return registryKey?.GetValue("HwSchMode") as int?;
		}
		catch
		{
			return null;
		}
	}

	public static bool HagsSet(int value, out string error)
	{
		lock (Gate)
		{
			return HagsSetCore(value, out error);
		}
	}

	private static bool HagsSetCore(int value, out string error)
	{
		error = string.Empty;
		bool flag = (uint)(value - 1) <= 1u;
		if (!flag)
		{
			error = "bad_value";
			return false;
		}
		try
		{
			using RegistryKey registryKey = Registry.LocalMachine.OpenSubKey("SYSTEM\\CurrentControlSet\\Control\\GraphicsDrivers", writable: true);
			if (registryKey == null)
			{
				error = "no_key";
				flag = false;
			}
			else
			{
				object value2 = registryKey.GetValue("HwSchMode");
				if (value2 != null && !(value2 is int))
				{
					error = "unexpected_registry_type";
					flag = false;
				}
				else if (value2 is int num && num == value)
				{
					flag = true;
				}
				else
				{
					PreserveOriginalDword(HagsBackupPath, (int?)value2);
					registryKey.SetValue("HwSchMode", value, RegistryValueKind.DWord);
					if (!(registryKey.GetValue("HwSchMode") is int num2) || num2 != value)
					{
						error = "verify_failed";
						flag = false;
					}
					else
					{
						HelperLog.Info($"hwopt: HAGS before={value2?.ToString() ?? "driver_default"} after={value} original_backup=true reboot_required=true");
						flag = true;
					}
				}
			}
		}
		catch (Exception ex)
		{
			error = ex.GetType().Name;
			HelperLog.Error("hwopt: HAGS set failed", ex);
			flag = false;
		}
		return flag;
	}

	internal static void PreserveOriginalDword(string path, int? before)
	{
		if (File.Exists(path))
		{
			JsonSerializer.Deserialize<int?>(File.ReadAllText(path));
		}
		else
		{
			SysBackupIo.Save(path, JsonSerializer.Serialize(before));
		}
	}

	internal static void RememberMsi(List<MsiBackupEntry> backup, string path, int? before)
	{
		if (!backup.Any((MsiBackupEntry e) => e.Path.Equals(path, StringComparison.OrdinalIgnoreCase)))
		{
			backup.Add(new MsiBackupEntry
			{
				Path = path,
				Prev = before
			});
		}
	}

	private static List<string> FindGpuMsiPaths()
	{
		List<string> list = new List<string>();
		try
		{
			using RegistryKey registryKey = Registry.LocalMachine.OpenSubKey("SYSTEM\\CurrentControlSet\\Enum\\PCI");
			if (registryKey == null)
			{
				return list;
			}
			string[] subKeyNames = registryKey.GetSubKeyNames();
			foreach (string text in subKeyNames)
			{
				using RegistryKey registryKey2 = registryKey.OpenSubKey(text);
				if (registryKey2 == null)
				{
					continue;
				}
				string[] subKeyNames2 = registryKey2.GetSubKeyNames();
				foreach (string text2 in subKeyNames2)
				{
					using RegistryKey registryKey3 = registryKey2.OpenSubKey(text2);
					if (registryKey3 != null && ((registryKey3.GetValue("ClassGUID") as string) ?? string.Empty).Equals("{4d36e968-e325-11ce-bfc1-08002be10318}", StringComparison.OrdinalIgnoreCase))
					{
						string item = $"{"SYSTEM\\CurrentControlSet\\Enum\\PCI"}\\{text}\\{text2}\\Device Parameters\\Interrupt Management\\MessageSignaledInterruptProperties";
						list.Add(item);
					}
				}
			}
		}
		catch (Exception ex)
		{
			HelperLog.Warn("hwopt: MSI enum failed: " + ex.Message);
		}
		return list;
	}

	public static (int? Value, int Count) MsiGpuGet()
	{
		List<string> list = FindGpuMsiPaths();
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		foreach (string item2 in list)
		{
			num++;
			try
			{
				using RegistryKey registryKey = Registry.LocalMachine.OpenSubKey(item2);
				if (registryKey?.GetValue("MSISupported") is int num4)
				{
					num3++;
					if (num4 == 1)
					{
						num2++;
					}
				}
			}
			catch
			{
			}
		}
		if (num == 0)
		{
			return (Value: null, Count: 0);
		}
		int? item;
		if (num3 != 0)
		{
			if (num2 == num)
			{
				item = 1;
			}
			else
			{
				item = ((num2 == 0) ? new int?(0) : ((int?)null));
			}
		}
		else
		{
			item = 0;
		}
		return (Value: item, Count: num);
	}

	public static bool MsiGpuSet(int value, out int deviceCount, out string error)
	{
		lock (Gate)
		{
			return MsiGpuSetCore(value, out deviceCount, out error);
		}
	}

	private static bool MsiGpuSetCore(int value, out int deviceCount, out string error)
	{
		deviceCount = 0;
		error = string.Empty;
		if ((uint)value > 1u)
		{
			error = "bad_value";
			return false;
		}
		List<string> list = FindGpuMsiPaths();
		if (list.Count == 0)
		{
			error = "no_gpu";
			return false;
		}
		List<MsiBackupEntry> list2;
		try
		{
			list2 = (File.Exists(MsiBackupPath) ? (JsonSerializer.Deserialize(File.ReadAllText(MsiBackupPath), HelperJsonContext.Default.ListMsiBackupEntry) ?? throw new InvalidDataException("empty MSI backup")) : new List<MsiBackupEntry>());
		}
		catch (Exception ex)
		{
			error = "backup_unreadable";
			HelperLog.Warn("hwopt: MSI unchanged: " + ex.Message);
			return false;
		}
		int num = 0;
		foreach (string item in list)
		{
			try
			{
				using RegistryKey registryKey = Registry.LocalMachine.CreateSubKey(item);
				int? num2 = registryKey.GetValue("MSISupported") as int?;
				RememberMsi(list2, item, num2);
				SysBackupIo.Save(MsiBackupPath, JsonSerializer.Serialize(list2, HelperJsonContext.Default.ListMsiBackupEntry));
				registryKey.SetValue("MSISupported", value, RegistryValueKind.DWord);
				if (!(registryKey.GetValue("MSISupported") is int num3) || num3 != value)
				{
					throw new IOException("MSI read-back mismatch");
				}
				deviceCount++;
				HelperLog.Info($"hwopt: MSI device={item} before={num2?.ToString() ?? "absent"} after={value} original_backup_preserved=true reboot_required=true");
			}
			catch (Exception ex2)
			{
				num++;
				HelperLog.Warn("hwopt: MSI set failed on " + item + ": " + ex2.Message);
			}
		}
		if (deviceCount == 0)
		{
			error = "write_failed";
			return false;
		}
		HelperLog.Info($"hwopt: MSI Mode set to {value} verified={deviceCount} failed={num} (reboot required)");
		if (num > 0)
		{
			error = "partial_write";
		}
		return num == 0;
	}

	public static (int Ok, int Failed) RestoreAll(List<string> failed)
	{
		lock (Gate)
		{
			int num = 0;
			int num2 = 0;
			if (File.Exists(HagsBackupPath))
			{
				try
				{
					int? num3 = JsonSerializer.Deserialize<int?>(File.ReadAllText(HagsBackupPath));
					using RegistryKey registryKey = Registry.LocalMachine.OpenSubKey("SYSTEM\\CurrentControlSet\\Control\\GraphicsDrivers", writable: true) ?? throw new IOException("GraphicsDrivers unavailable");
					if (num3.HasValue)
					{
						int valueOrDefault = num3.GetValueOrDefault();
						registryKey.SetValue("HwSchMode", valueOrDefault, RegistryValueKind.DWord);
					}
					else
					{
						registryKey.DeleteValue("HwSchMode", throwOnMissingValue: false);
					}
					if (!object.Equals(registryKey.GetValue("HwSchMode"), num3))
					{
						throw new IOException("HAGS restore verification failed");
					}
					File.Delete(HagsBackupPath);
					num++;
				}
				catch (Exception ex)
				{
					num2++;
					failed.Add("advanced:hags");
					HelperLog.Warn("HAGS restore failed: " + ex.Message);
				}
			}
			if (File.Exists(MsiBackupPath))
			{
				try
				{
					List<MsiBackupEntry>? list = JsonSerializer.Deserialize(File.ReadAllText(MsiBackupPath), HelperJsonContext.Default.ListMsiBackupEntry) ?? throw new InvalidDataException("empty MSI backup");
					List<string> source = FindGpuMsiPaths();
					List<MsiBackupEntry> list2 = new List<MsiBackupEntry>();
					foreach (MsiBackupEntry item in list)
					{
						try
						{
							if (!source.Contains(item.Path, StringComparer.OrdinalIgnoreCase))
							{
								throw new IOException("GPU unavailable or backup path not in display allowlist");
							}
							using RegistryKey registryKey2 = Registry.LocalMachine.OpenSubKey(item.Path, writable: true) ?? throw new IOException("MSI key unavailable");
							int? prev = item.Prev;
							if (prev.HasValue)
							{
								int valueOrDefault2 = prev.GetValueOrDefault();
								registryKey2.SetValue("MSISupported", valueOrDefault2, RegistryValueKind.DWord);
							}
							else
							{
								registryKey2.DeleteValue("MSISupported", throwOnMissingValue: false);
							}
							if (!object.Equals(registryKey2.GetValue("MSISupported"), item.Prev))
							{
								throw new IOException("MSI restore verification failed");
							}
							num++;
						}
						catch (Exception ex2)
						{
							list2.Add(item);
							num2++;
							failed.Add("advanced:msi");
							HelperLog.Warn("MSI restore failed: " + ex2.Message);
						}
					}
					SysBackupIo.Save(MsiBackupPath, JsonSerializer.Serialize(list2, HelperJsonContext.Default.ListMsiBackupEntry));
				}
				catch (Exception ex3)
				{
					num2++;
					failed.Add("advanced:msi-backup");
					HelperLog.Warn("MSI restore backup failed: " + ex3.Message);
				}
			}
			HelperLog.Info($"advanced restore: verified={num} failed={num2} reboot_required={num > 0}; legacy changes without backup cannot be reconstructed");
			return (Ok: num, Failed: num2);
		}
	}
}
