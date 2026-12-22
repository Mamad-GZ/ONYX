using System;
using System.Collections.Generic;
using System.IO;
using System.Security.AccessControl;
using System.Security.Principal;
using System.Text;

namespace ONYX.App.Services;

internal static class PingAdapterOwnership
{
	private const string Prefix = "ONYX-Ping-";

	private static string Root => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData), InstallationIdentity.Current.FolderName + "-PingOwnership");

	private static string Journal => Path.Combine(Root, "adapter-owner.txt");

	private static string Legacy(string installRoot)
	{
		return Path.Combine(installRoot, "NetworkHelper", "PingSessions", "adapter-owner.txt");
	}

	private static void EnsureRoot()
	{
		DirectorySecurity directorySecurity = new DirectorySecurity();
		directorySecurity.SetAccessRuleProtection(isProtected: true, preserveInheritance: false);
		WellKnownSidType[] array = new WellKnownSidType[2]
		{
			WellKnownSidType.LocalSystemSid,
			WellKnownSidType.BuiltinAdministratorsSid
		};
		foreach (WellKnownSidType sidType in array)
		{
			directorySecurity.AddAccessRule(new FileSystemAccessRule(new SecurityIdentifier(sidType, null), FileSystemRights.FullControl, InheritanceFlags.ContainerInherit | InheritanceFlags.ObjectInherit, PropagationFlags.None, AccessControlType.Allow));
		}
		DirectoryInfo directoryInfo = new DirectoryInfo(Root);
		if (!directoryInfo.Exists)
		{
			directoryInfo.Create(directorySecurity);
		}
		directoryInfo.Refresh();
		if ((directoryInfo.Attributes & FileAttributes.ReparsePoint) != 0 || InstallSecurity.IsBroadWritable(directoryInfo.FullName, out List<string> _))
		{
			throw new IOException("unsafe_adapter_journal");
		}
	}

	private static bool ExistsOrThrow(string path)
	{
		try
		{
			File.GetAttributes(path);
			return true;
		}
		catch (FileNotFoundException)
		{
			return false;
		}
		catch (DirectoryNotFoundException)
		{
			return false;
		}
	}

	private static string ReadChecked(string file)
	{
		FileInfo fileInfo = new FileInfo(file);
		DirectoryInfo directoryInfo = fileInfo.Directory ?? throw new IOException("unsafe_adapter_owner");
		if ((directoryInfo.Attributes & FileAttributes.ReparsePoint) != 0 || InstallSecurity.IsBroadWritable(directoryInfo.FullName, out List<string> reasons) || (fileInfo.Attributes & FileAttributes.ReparsePoint) != 0 || fileInfo.Length > 128 || InstallSecurity.IsBroadWritable(fileInfo.GetAccessControl(), out reasons))
		{
			throw new IOException("unsafe_adapter_owner");
		}
		string text = File.ReadAllText(file);
		if (text.StartsWith("ONYX-Ping-", StringComparison.Ordinal))
		{
			string text2 = text;
			int length = "ONYX-Ping-".Length;
			if (Guid.TryParseExact(text2.Substring(length, text2.Length - length), "N", out var _))
			{
				return text;
			}
		}
		throw new IOException("invalid_adapter_owner");
	}

	private static void WriteNew(string name)
	{
		string text = Path.Combine(Root, "pending-" + Guid.NewGuid().ToString("N"));
		try
		{
			using (FileStream fileStream = new FileStream(text, FileMode.CreateNew, FileAccess.Write, FileShare.None, 4096, FileOptions.WriteThrough))
			{
				using StreamWriter streamWriter = new StreamWriter(fileStream, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false), 1024, leaveOpen: true);
				streamWriter.Write(name);
				streamWriter.Flush();
				fileStream.Flush(flushToDisk: true);
			}
			File.Move(text, Journal, overwrite: false);
		}
		finally
		{
			if (File.Exists(text))
			{
				File.Delete(text);
			}
		}
	}

	public static void ImportLegacy(string installRoot)
	{
		string text = Legacy(installRoot);
		if (!ExistsOrThrow(text))
		{
			return;
		}
		string text2 = Path.Combine(installRoot, "NetworkHelper");
		string[] array = new string[3]
		{
			installRoot,
			text2,
			Path.GetDirectoryName(text)
		};
		foreach (string path in array)
		{
			if ((new DirectoryInfo(path).Attributes & FileAttributes.ReparsePoint) != 0 || InstallSecurity.IsBroadWritable(path, out List<string> _))
			{
				throw new IOException("unsafe_adapter_root");
			}
		}
		string text3 = ReadChecked(text);
		EnsureRoot();
		if (ExistsOrThrow(Journal))
		{
			if (!string.Equals(ReadChecked(Journal), text3, StringComparison.Ordinal))
			{
				throw new IOException("adapter_owner_conflict");
			}
		}
		else
		{
			WriteNew(text3);
		}
	}

	public static string? Read(string installRoot)
	{
		ImportLegacy(installRoot);
		if (!ExistsOrThrow(Journal))
		{
			return null;
		}
		EnsureRoot();
		return ReadChecked(Journal);
	}

	public static void Record(string name)
	{
		if (name.StartsWith("ONYX-Ping-", StringComparison.Ordinal))
		{
			int length = "ONYX-Ping-".Length;
			if (Guid.TryParseExact(name.Substring(length, name.Length - length), "N", out var _))
			{
				EnsureRoot();
				WriteNew(name);
				return;
			}
		}
		throw new IOException("invalid_adapter_owner");
	}

	public static void Clear(string installRoot, string name)
	{
		string text = Legacy(installRoot);
		bool flag = ExistsOrThrow(text);
		bool flag2 = ExistsOrThrow(Journal);
		if (flag && !string.Equals(ReadChecked(text), name, StringComparison.Ordinal))
		{
			throw new IOException("adapter_owner_conflict");
		}
		if (flag2)
		{
			EnsureRoot();
			if (!string.Equals(ReadChecked(Journal), name, StringComparison.Ordinal))
			{
				throw new IOException("adapter_owner_conflict");
			}
		}
		if (flag)
		{
			File.Delete(text);
		}
		if (flag2)
		{
			File.Delete(Journal);
		}
	}
}
