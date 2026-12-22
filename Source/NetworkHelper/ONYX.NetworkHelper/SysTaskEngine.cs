using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace ONYX.NetworkHelper;

internal static class SysTaskEngine
{
	private static readonly Dictionary<string, string> Tasks = new Dictionary<string, string>(StringComparer.Ordinal)
	{
		["wu.scan"] = "\\Microsoft\\Windows\\UpdateOrchestrator\\Schedule Scan",
		["wu.scanstatic"] = "\\Microsoft\\Windows\\UpdateOrchestrator\\Schedule Scan Static Task",
		["wu.model"] = "\\Microsoft\\Windows\\UpdateOrchestrator\\UpdateModelTask",
		["wu.start"] = "\\Microsoft\\Windows\\WindowsUpdate\\Scheduled Start",
		["store.scan"] = "\\Microsoft\\Windows\\InstallService\\ScanForUpdates",
		["store.scanuser"] = "\\Microsoft\\Windows\\InstallService\\ScanForUpdatesAsUser",
		["tel.appraiser"] = "\\Microsoft\\Windows\\Application Experience\\Microsoft Compatibility Appraiser",
		["tel.consolidator"] = "\\Microsoft\\Windows\\Customer Experience Improvement Program\\Consolidator",
		["dbl.progdata"] = "\\Microsoft\\Windows\\Application Experience\\ProgramDataUpdater",
		["dbl.startupapp"] = "\\Microsoft\\Windows\\Application Experience\\StartupAppTask",
		["dbl.pcapatch"] = "\\Microsoft\\Windows\\Application Experience\\PcaPatchDbTask",
		["dbl.aitagent"] = "\\Microsoft\\Windows\\Application Experience\\AitAgent",
		["dbl.usbceip"] = "\\Microsoft\\Windows\\Customer Experience Improvement Program\\UsbCeip",
		["dbl.kernelceip"] = "\\Microsoft\\Windows\\Customer Experience Improvement Program\\KernelCeipTask",
		["dbl.diskdiag"] = "\\Microsoft\\Windows\\DiskDiagnostic\\Microsoft-Windows-DiskDiagnosticDataCollector",
		["dbl.diskfootprint"] = "\\Microsoft\\Windows\\DiskFootprint\\Diagnostics",
		["dbl.poweff"] = "\\Microsoft\\Windows\\Power Efficiency Diagnostics\\AnalyzeSystem",
		["dbl.werqueue"] = "\\Microsoft\\Windows\\Windows Error Reporting\\QueueReporting",
		["dbl.winsat"] = "\\Microsoft\\Windows\\Maintenance\\WinSAT",
		["dbl.autochk"] = "\\Microsoft\\Windows\\Autochk\\Proxy",
		["dbl.memdiag1"] = "\\Microsoft\\Windows\\MemoryDiagnostic\\ProcessMemoryDiagnosticEvents",
		["dbl.memdiag2"] = "\\Microsoft\\Windows\\MemoryDiagnostic\\RunFullMemoryDiagnostic",
		["dbl.nettrace"] = "\\Microsoft\\Windows\\NetTrace\\GatherNetworkInfo",
		["dbl.cloudexp"] = "\\Microsoft\\Windows\\CloudExperienceHost\\CreateObjectTask",
		["dbl.siuf1"] = "\\Microsoft\\Windows\\Feedback\\Siuf\\DmClient",
		["dbl.siuf2"] = "\\Microsoft\\Windows\\Feedback\\Siuf\\DmClientOnScenarioDownload",
		["dbl.devinfo1"] = "\\Microsoft\\Windows\\Device Information\\Device",
		["dbl.devinfo2"] = "\\Microsoft\\Windows\\Device Information\\Device User",
		["dbl.flighting"] = "\\Microsoft\\Windows\\Flighting\\FeatureConfig\\UsageDataReporting"
	};

	private static readonly string BackupPath = Path.Combine(SysBackupIo.Dir, "task_backup.json");

	private static readonly object Gate = new object();

	private static readonly Dictionary<string, (long Until, int Failures)> DisableChecks = new Dictionary<string, (long, int)>();

	public static IReadOnlyList<string> AllIds => Tasks.Keys.ToArray();

	public static bool? IsDisabledForTest(string id)
	{
		if (!Tasks.TryGetValue(id, out string value) || !Exists(value))
		{
			return null;
		}
		bool? flag = QueryEnabled(value);
		if (flag.HasValue)
		{
			return !flag.Value;
		}
		return null;
	}

	public static bool IsValidTaskId(string? id)
	{
		if (id != null)
		{
			return Tasks.ContainsKey(id);
		}
		return false;
	}

	internal static int RetrySeconds(int failures)
	{
		if (failures != 0)
		{
			return Math.Min(1800, 60 << Math.Min(5, failures - 1));
		}
		return 300;
	}

	private static Dictionary<string, bool> LoadBackup()
	{
		return SysBackupIo.LoadOrNew(BackupPath, () => new Dictionary<string, bool>(StringComparer.Ordinal));
	}

	private static void SaveBackup(Dictionary<string, bool> map)
	{
		SysBackupIo.Save(BackupPath, JsonSerializer.Serialize(map));
	}

	private static (int Code, string Out) Run(params string[] args)
	{
		try
		{
			ProcessStartInfo processStartInfo = new ProcessStartInfo
			{
				FileName = Path.Combine(Environment.SystemDirectory, "schtasks.exe"),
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
			Task<string> task = process.StandardOutput.ReadToEndAsync();
			Task<string> task2 = process.StandardError.ReadToEndAsync();
			if (!process.WaitForExit(3000))
			{
				try
				{
					process.Kill(entireProcessTree: true);
				}
				catch
				{
				}
				HelperLog.Warn("schtasks timeout: args=[" + string.Join(' ', args) + "] limit_ms=3000");
				return (Code: -1, Out: string.Empty);
			}
			string text = task2.GetAwaiter().GetResult().Replace('\r', ' ')
				.Replace('\n', ' ')
				.Trim();
			if (process.ExitCode != 0)
			{
				HelperLog.Warn($"schtasks exit={process.ExitCode} args=[{string.Join(' ', args)}] stderr={text.Substring(0, Math.Min(text.Length, 320))}");
			}
			return (Code: process.ExitCode, Out: task.GetAwaiter().GetResult());
		}
		catch (Exception ex)
		{
			HelperLog.Warn("schtasks failed: " + ex.Message);
			return (Code: -1, Out: string.Empty);
		}
	}

	private static bool Exists(string path)
	{
		return Run("/Query", "/TN", path).Code == 0;
	}

	private static bool? QueryEnabled(string path)
	{
		var (num, text) = Run("/Query", "/TN", path, "/XML", "ONE");
		if (num != 0 || string.IsNullOrWhiteSpace(text))
		{
			return null;
		}
		return ParseEnabled(text);
	}

	internal static bool? ParseEnabled(string xml)
	{
		try
		{
			XDocument xDocument = XDocument.Parse(xml);
			if (xDocument.Root?.Name.LocalName != "Task")
			{
				return null;
			}
			XElement xElement = xDocument.Root?.Elements().FirstOrDefault((XElement e) => e.Name.LocalName == "Settings")?.Elements().FirstOrDefault((XElement e) => e.Name.LocalName == "Enabled");
			if (xElement == null)
			{
				return true;
			}
			return !string.Equals(xElement.Value.Trim(), "false", StringComparison.OrdinalIgnoreCase);
		}
		catch
		{
			return null;
		}
	}

	public static (int Applied, int Rejected) Disable(IReadOnlyList<string> ids)
	{
		lock (Gate)
		{
			Dictionary<string, bool> dictionary = LoadBackup();
			int num = 0;
			int num2 = 0;
			int num3 = 0;
			int num4 = 0;
			foreach (string item in ids.Distinct())
			{
				if (!IsValidTaskId(item))
				{
					HelperLog.Warn("task rejected (unknown id): " + item);
					num2++;
					continue;
				}
				string text = Tasks[item];
				DisableChecks.TryGetValue(item, out (long, int) value);
				if (Environment.TickCount64 < value.Item1)
				{
					num4++;
					if (value.Item2 > 0)
					{
						num2++;
					}
					else
					{
						num++;
					}
					continue;
				}
				bool? flag = QueryEnabled(text);
				if (flag == false)
				{
					num++;
					num3++;
					DisableChecks[item] = (Environment.TickCount64 + (long)RetrySeconds(0) * 1000L, 0);
					continue;
				}
				int num5 = -1;
				if (flag == true)
				{
					if (!dictionary.ContainsKey(item))
					{
						dictionary[item] = true;
						try
						{
							SysBackupIo.Save(BackupPath, JsonSerializer.Serialize(dictionary));
						}
						catch (Exception ex)
						{
							dictionary.Remove(item);
							num2++;
							HelperLog.Warn("task backup failed " + item + ": " + ex.Message);
							continue;
						}
					}
					num5 = Run("/Change", "/TN", text, "/DISABLE").Code;
				}
				if (num5 == 0 && QueryEnabled(text) == false)
				{
					num++;
					DisableChecks[item] = (Environment.TickCount64 + (long)RetrySeconds(0) * 1000L, 0);
					continue;
				}
				num2++;
				int num6 = Math.Min(6, value.Item2 + 1);
				int num7 = RetrySeconds(num6);
				DisableChecks[item] = (Environment.TickCount64 + (long)num7 * 1000L, num6);
				HelperLog.Warn($"task disable unconfirmed: id={item} code={num5} state_before={flag?.ToString() ?? "unknown"} retry_seconds={num7}");
			}
			HelperLog.Info($"task disable: satisfied={num} unchanged={num3} deferred={num4} rejected={num2}");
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
			Dictionary<string, bool> dictionary = LoadBackup();
			int num = 0;
			int num2 = 0;
			foreach (string id in ids)
			{
				if (!IsValidTaskId(id))
				{
					num2++;
					failed?.Add("task:" + id);
					continue;
				}
				string text = Tasks[id];
				DisableChecks.Remove(id);
				bool flag = dictionary.TryGetValue(id, out var value);
				if (!flag)
				{
					continue;
				}
				bool flag2 = value;
				if (QueryEnabled(text) == flag2)
				{
					num++;
					dictionary.Remove(id);
					continue;
				}
				int item = Run("/Change", "/TN", text, flag2 ? "/ENABLE" : "/DISABLE").Code;
				if (QueryEnabled(text) == flag2)
				{
					num++;
					dictionary.Remove(id);
					continue;
				}
				num2++;
				HelperLog.Warn($"task restore failed (code {item}, ours={flag}): {text}");
				if (flag)
				{
					failed?.Add("task:" + id);
				}
			}
			if (num > 0)
			{
				SaveBackup(dictionary);
			}
			HelperLog.Info($"task restore: applied={num} rejected={num2}");
			return (Applied: num, Rejected: num2);
		}
	}
}
