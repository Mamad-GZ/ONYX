using System;
using System.IO;
using System.Text.Json;
using ONYX.App;

namespace ONYX.NetworkHelper;

internal static class SysBackupIo
{
	public static string Dir => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData), InstallationIdentity.Current.FolderName);

	public static void Save(string path, string json)
	{
		Directory.CreateDirectory(Path.GetDirectoryName(path));
		string text = path + ".tmp";
		File.WriteAllText(text, json);
		File.Move(text, path, overwrite: true);
	}

	internal static T LoadOrNew<T>(string path, Func<T> empty) where T : class
	{
		string json;
		try
		{
			json = File.ReadAllText(path);
		}
		catch (FileNotFoundException)
		{
			return empty();
		}
		catch (DirectoryNotFoundException)
		{
			return empty();
		}
		return JsonSerializer.Deserialize<T>(json) ?? throw new InvalidDataException("Recovery ledger is null: " + Path.GetFileName(path));
	}
}
