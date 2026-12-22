using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.Versioning;
using System.Text.Json;
using ONYX.App;

namespace ONYX.NetworkHelper;

[SupportedOSPlatform("windows")]
internal static class BlockStore
{
	private static readonly string Dir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData), InstallationIdentity.Current.FolderName);

	private static readonly string FilePath = Path.Combine(Dir, "netblock.json");

	private static readonly object Gate = new object();

	public static List<BlockEntry> Load()
	{
		lock (Gate)
		{
			List<BlockEntry> list = new List<BlockEntry>();
			foreach (BlockEntry item in LoadRaw())
			{
				string name = item.Name ?? string.Empty;
				string path = item.Path ?? string.Empty;
				if (HelperProtocol.IsValidRuleName(name) && HelperProtocol.IsValidExePath(path) && File.Exists(path))
				{
					list.Add(new BlockEntry
					{
						Name = name,
						Path = path
					});
				}
			}
			return list;
		}
	}

	public static void Add(string name, string path)
	{
		lock (Gate)
		{
			List<BlockEntry> list = LoadRaw();
			foreach (BlockEntry item in list)
			{
				if (string.Equals(item.Name, name, StringComparison.OrdinalIgnoreCase))
				{
					return;
				}
			}
			list.Add(new BlockEntry
			{
				Name = name,
				Path = path
			});
			Save(list);
		}
	}

	public static void Remove(string name)
	{
		lock (Gate)
		{
			List<BlockEntry> list = LoadRaw();
			if (list.RemoveAll((BlockEntry e) => string.Equals(e.Name, name, StringComparison.OrdinalIgnoreCase)) > 0)
			{
				Save(list);
			}
		}
	}

	public static void Clear()
	{
		lock (Gate)
		{
			try
			{
				if (File.Exists(FilePath))
				{
					File.Delete(FilePath);
				}
			}
			catch (Exception ex)
			{
				HelperLog.Warn("blockstore: clear failed: " + ex.Message);
			}
		}
	}

	private static List<BlockEntry> LoadRaw()
	{
		try
		{
			if (!File.Exists(FilePath))
			{
				return new List<BlockEntry>();
			}
			return JsonSerializer.Deserialize(File.ReadAllText(FilePath), HelperJsonContext.Default.ListBlockEntry) ?? new List<BlockEntry>();
		}
		catch (Exception ex)
		{
			HelperLog.Warn("blockstore: load failed: " + ex.Message);
			return new List<BlockEntry>();
		}
	}

	private static void Save(List<BlockEntry> list)
	{
		try
		{
			Directory.CreateDirectory(Dir);
			string contents = JsonSerializer.Serialize(list, HelperJsonContext.Default.ListBlockEntry);
			string text = FilePath + ".tmp";
			File.WriteAllText(text, contents);
			if (File.Exists(FilePath))
			{
				File.Replace(text, FilePath, null);
			}
			else
			{
				File.Move(text, FilePath);
			}
		}
		catch (Exception ex)
		{
			HelperLog.Warn("blockstore: save failed: " + ex.Message);
		}
	}
}
