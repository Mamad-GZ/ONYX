using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace ONYX.NetworkHelper;

internal static class SysRestoreEngine
{
	internal static void LogRecoveryState(string reason)
	{
		string[] array = new string[8] { "policy_backup.json", "gpo_backup.json", "task_backup.json", "service_backup.json", "svcstart_backup.json", "svchost_merge.json", "hwopt_msi_backup.json", "hwopt_hags_backup.json" };
		foreach (string text in array)
		{
			try
			{
				string text2 = Path.Combine(SysBackupIo.Dir, text);
				if (!File.Exists(text2))
				{
					HelperLog.Info($"recovery snapshot: reason={reason} ledger={text} present=false");
					continue;
				}
				if (new FileInfo(text2).Length > 4194304)
				{
					throw new InvalidDataException("ledger exceeds diagnostic size limit");
				}
				using JsonDocument jsonDocument = JsonDocument.Parse(File.ReadAllText(text2));
				JsonElement rootElement = jsonDocument.RootElement;
				int value = ((rootElement.ValueKind == JsonValueKind.Array) ? rootElement.GetArrayLength() : ((rootElement.ValueKind != JsonValueKind.Object) ? 1 : rootElement.EnumerateObject().Count()));
				HelperLog.Info($"recovery snapshot: reason={reason} ledger={text} present=true entries={value}");
			}
			catch (Exception ex)
			{
				HelperLog.Warn($"recovery snapshot: reason={reason} ledger={text} unreadable={ex.GetType().Name}");
			}
		}
		(int?, int) tuple = HwOptAdvancedEngine.MsiGpuGet();
		HelperLog.Info($"recovery GPU registry: hags={HwOptAdvancedEngine.HagsGet()?.ToString() ?? "default-or-unreadable"} msi={tuple.Item1?.ToString() ?? "mixed-or-unreadable"} gpu_count={tuple.Item2}; effective state may require reboot");
	}

	public static SysRestoreResult RestoreAll()
	{
		List<string> failed = new List<string>();
		(int Ok, int Failed) tuple = Attempt("tasks", () => ((int, int))SysTaskEngine.RestoreAll(failed));
		int item = tuple.Ok;
		int item2 = tuple.Failed;
		(int Ok, int Failed) tuple2 = Attempt("policies", () => ((int, int))SysPolicyEngine.RestoreAll(failed));
		int item3 = tuple2.Ok;
		int item4 = tuple2.Failed;
		(int Ok, int Failed) tuple3 = Attempt("ifeo", () => ((int, int))SysIfeoEngine.Restore(failed));
		int item5 = tuple3.Ok;
		int item6 = tuple3.Failed;
		(int Ok, int Failed) tuple4 = Attempt("svchost", () => ((int, int))SvcHostMergeEngine.RestoreAll(failed));
		int item7 = tuple4.Ok;
		int item8 = tuple4.Failed;
		(int Ok, int Failed) tuple5 = Attempt("advanced", () => ((int, int))HwOptAdvancedEngine.RestoreAll(failed));
		int item9 = tuple5.Ok;
		int item10 = tuple5.Failed;
		(int Ok, int Failed) tuple6 = Attempt("service-start", () => ((int, int))SysServiceStartEngine.RestoreAll(failed));
		int item11 = tuple6.Ok;
		int item12 = tuple6.Failed;
		(int Ok, int Failed) tuple7 = Attempt("services", () => ((int, int))RestoreServices(failed));
		int item13 = tuple7.Ok;
		int item14 = tuple7.Failed;
		item13 += item11;
		item14 += item12;
		SysRestoreResult sysRestoreResult = new SysRestoreResult(item3 + item7 + item5 + item9, item4 + item8 + item6 + item10, item, item2, item13, item14, failed);
		if (sysRestoreResult.Clean)
		{
			HelperLog.Info($"sys restore-all: {sysRestoreResult}");
		}
		else
		{
			HelperLog.Warn($"sys restore-all INCOMPLETE: {sysRestoreResult}");
		}
		LogRecoveryState("after-restore-all");
		return sysRestoreResult;
		(int Ok, int Failed) Attempt(string component, Func<(int, int)> run)
		{
			try
			{
				return run();
			}
			catch (Exception ex)
			{
				failed.Add(component + ":backup-or-operation");
				HelperLog.Warn($"sys restore component failed: component={component} error={ex.GetType().Name} {ex.Message}; continuing other components");
				return (Ok: 0, Failed: 1);
			}
		}
	}

	private static (int Ok, int Failed) RestoreServices(List<string> failed)
	{
		IReadOnlyList<string> readOnlyList = SysServiceBackup.Outstanding();
		if (readOnlyList.Count == 0)
		{
			return (Ok: 0, Failed: 0);
		}
		HwOptEngine.StartServices(readOnlyList, out var rejected);
		IReadOnlyList<string> readOnlyList2 = SysServiceBackup.Outstanding();
		foreach (string item in readOnlyList2)
		{
			failed.Add("service:" + item);
		}
		if (rejected > 0)
		{
			HelperLog.Warn($"sys restore-all: {rejected} service(s) rejected");
		}
		return (Ok: readOnlyList.Count - readOnlyList2.Count, Failed: readOnlyList2.Count);
	}
}
