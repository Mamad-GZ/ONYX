using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace ONYX.NetworkHelper;

internal static class SysServiceBackup
{
	private static readonly string BackupPath = Path.Combine(SysBackupIo.Dir, "service_backup.json");

	private static readonly object Gate = new object();

	private static List<string> Load()
	{
		return SysBackupIo.LoadOrNew(BackupPath, () => new List<string>());
	}

	private static void Store(List<string> list)
	{
		SysBackupIo.Save(BackupPath, JsonSerializer.Serialize(list));
	}

	public static void MarkStopped(IEnumerable<string> names)
	{
		lock (Gate)
		{
			List<string> list = Load();
			bool flag = false;
			foreach (string n in names)
			{
				if (!string.IsNullOrWhiteSpace(n) && !list.Any((string x) => string.Equals(x, n, StringComparison.OrdinalIgnoreCase)))
				{
					list.Add(n);
					flag = true;
				}
			}
			if (flag)
			{
				Store(list);
			}
		}
	}

	public static void MarkStarted(IEnumerable<string> names)
	{
		lock (Gate)
		{
			List<string> list = Load();
			int count = list.Count;
			foreach (string n in names)
			{
				if (!string.IsNullOrWhiteSpace(n))
				{
					list.RemoveAll((string x) => string.Equals(x, n, StringComparison.OrdinalIgnoreCase));
				}
			}
			if (list.Count != count)
			{
				Store(list);
			}
		}
	}

	public static IReadOnlyList<string> Outstanding()
	{
		lock (Gate)
		{
			return Load();
		}
	}
}
