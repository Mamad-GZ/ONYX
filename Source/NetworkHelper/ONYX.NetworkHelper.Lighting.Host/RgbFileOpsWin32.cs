using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.AccessControl;
using System.Security.Principal;
using System.Text;
using ONYX.App;
using ONYX.Rgb;

namespace ONYX.NetworkHelper.Lighting.Host;

public sealed class RgbFileOpsWin32 : IRgbFileOps
{
	public const int MaxFileBytes = 1048576;

	public const int MaxRelPathLength = 64;

	private const int SynchronizeBit = 1048576;

	private const InheritanceFlags SubtreeInherit = InheritanceFlags.ContainerInherit | InheritanceFlags.ObjectInherit;

	private readonly string _root;

	private readonly bool _rootUsable;

	private readonly object _gate = new object();

	private readonly HashSet<string> _secured = new HashSet<string>(StringComparer.Ordinal);

	public static IReadOnlyList<string> ExpectedRules { get; } = new string[3] { "S-1-5-18|allow|F01FF|3|0", "S-1-5-32-544|allow|F01FF|3|0", "S-1-5-32-545|allow|200A9|3|0" };

	public RgbFileOpsWin32()
	{
		RgbHardwareGuard.OnConstruct("fileops");
		string folderPath = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData);
		_root = (string.IsNullOrEmpty(folderPath) ? "" : Path.Combine(folderPath, InstallationIdentity.Current.FolderName));
		_rootUsable = _root.Length > 0 && Path.IsPathFullyQualified(_root);
	}

	public bool Exists(string relPath)
	{
		if (!_rootUsable || !IsSafeRelPath(relPath))
		{
			return false;
		}
		string path = Path.Combine(_root, relPath);
		try
		{
			return File.Exists(path) || Directory.Exists(path);
		}
		catch
		{
			return false;
		}
	}

	public string? ReadText(string relPath)
	{
		if (!_rootUsable || !IsSafeRelPath(relPath))
		{
			return null;
		}
		string text = Path.Combine(_root, relPath);
		try
		{
			FileInfo fileInfo = new FileInfo(text);
			if (!fileInfo.Exists)
			{
				return null;
			}
			if ((fileInfo.Attributes & FileAttributes.ReparsePoint) != 0)
			{
				RgbLog.Once("fileops-read-reparse:" + relPath, "file ignored (reparse point): " + relPath);
				return null;
			}
			if (fileInfo.Length > 1048576)
			{
				RgbLog.Once("fileops-read-big:" + relPath, "file ignored (oversized): " + relPath);
				return null;
			}
			using FileStream fileStream = new FileStream(text, FileMode.Open, FileAccess.Read, FileShare.Read | FileShare.Delete);
			byte[] array = new byte[Math.Min(fileInfo.Length, 1048576L) + 1];
			int i;
			int num;
			for (i = 0; i < array.Length; i += num)
			{
				if ((num = fileStream.Read(array, i, array.Length - i)) <= 0)
				{
					break;
				}
			}
			if (i >= array.Length)
			{
				RgbLog.Once("fileops-read-big:" + relPath, "file ignored (changed while reading): " + relPath);
				return null;
			}
			return new UTF8Encoding(encoderShouldEmitUTF8Identifier: false, throwOnInvalidBytes: false).GetString(array, 0, i);
		}
		catch (Exception ex)
		{
			RgbLog.Once("fileops-read-fail:" + relPath, "file read failed: " + relPath + " " + ex.GetType().Name);
			return null;
		}
	}

	public void WriteAtomic(string relPath, string text)
	{
		if (!_rootUsable)
		{
			throw new IOException("rgb: storage root unavailable");
		}
		if (!IsSafeRelPath(relPath))
		{
			throw new ArgumentException("rgb: unsafe relative path", "relPath");
		}
		string text2 = FolderOf(relPath) ?? throw new IOException("rgb: writes are only allowed inside a secured folder");
		lock (_gate)
		{
			if (!_secured.Contains(text2))
			{
				throw new IOException("rgb: folder not secured in this session");
			}
		}
		byte[] bytes = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false).GetBytes(text ?? "");
		if (bytes.Length > 1048576)
		{
			throw new IOException("rgb: payload too large");
		}
		if ((new DirectoryInfo(Path.Combine(_root, text2)).Attributes & FileAttributes.ReparsePoint) != 0)
		{
			throw new IOException("rgb: secured folder became a reparse point");
		}
		string text3 = Path.Combine(_root, relPath);
		string text4 = text3 + "." + Guid.NewGuid().ToString("N") + ".tmp";
		try
		{
			using (FileStream fileStream = new FileStream(text4, FileMode.CreateNew, FileAccess.Write, FileShare.None, 4096, FileOptions.WriteThrough))
			{
				fileStream.Write(bytes, 0, bytes.Length);
				fileStream.Flush(flushToDisk: true);
			}
			File.Move(text4, text3, overwrite: true);
		}
		catch
		{
			try
			{
				if (File.Exists(text4))
				{
					File.Delete(text4);
				}
			}
			catch
			{
			}
			throw;
		}
	}

	public bool EnsureSecureFolder(string relFolder)
	{
		if (!_rootUsable)
		{
			return Fail(relFolder, "root");
		}
		if (!IsSafeRelPath(relFolder) || FolderOf(relFolder) != null)
		{
			return Fail(relFolder, "bad_name");
		}
		lock (_gate)
		{
			try
			{
				DirectoryInfo directoryInfo = new DirectoryInfo(_root);
				if (!directoryInfo.Exists)
				{
					directoryInfo.Create();
					directoryInfo.Refresh();
				}
				if ((directoryInfo.Attributes & FileAttributes.ReparsePoint) != 0)
				{
					return Fail(relFolder, "root_reparse");
				}
				DirectoryInfo directoryInfo2 = new DirectoryInfo(Path.Combine(_root, relFolder));
				DirectorySecurity directorySecurity = BuildSecureFolderSecurity();
				if (!directoryInfo2.Exists)
				{
					directoryInfo2.Create(directorySecurity);
					directoryInfo2.Refresh();
				}
				if ((directoryInfo2.Attributes & FileAttributes.ReparsePoint) != 0)
				{
					return Fail(relFolder, "reparse");
				}
				directoryInfo2.SetAccessControl(directorySecurity);
				if (!MatchesSecureIntent(directoryInfo2.GetAccessControl(AccessControlSections.Access | AccessControlSections.Owner)))
				{
					return Fail(relFolder, "verify");
				}
				CleanStaleTemps(directoryInfo2);
				_secured.Add(relFolder);
				return true;
			}
			catch (Exception ex)
			{
				return Fail(relFolder, ex.GetType().Name);
			}
		}
	}

	public static bool IsSafeRelPath(string? rel)
	{
		if (string.IsNullOrEmpty(rel) || rel.Length > 64)
		{
			return false;
		}
		string[] array = rel.Split('\\');
		if (array.Length > 2)
		{
			return false;
		}
		string[] array2 = array;
		foreach (string text in array2)
		{
			if (text.Length == 0 || text == "." || text == "..")
			{
				return false;
			}
			string text2 = text;
			for (int j = 0; j < text2.Length; j++)
			{
				bool flag;
				switch (text2[j])
				{
				case '-':
				case '.':
				case '0':
				case '1':
				case '2':
				case '3':
				case '4':
				case '5':
				case '6':
				case '7':
				case '8':
				case '9':
				case '_':
				case 'a':
				case 'b':
				case 'c':
				case 'd':
				case 'e':
				case 'f':
				case 'g':
				case 'h':
				case 'i':
				case 'j':
				case 'k':
				case 'l':
				case 'm':
				case 'n':
				case 'o':
				case 'p':
				case 'q':
				case 'r':
				case 's':
				case 't':
				case 'u':
				case 'v':
				case 'w':
				case 'x':
				case 'y':
				case 'z':
					flag = true;
					break;
				default:
					flag = false;
					break;
				}
				if (!flag)
				{
					return false;
				}
			}
			if (text.EndsWith('.'))
			{
				return false;
			}
		}
		return true;
	}

	public static string? FolderOf(string rel)
	{
		int num = rel.IndexOf('\\');
		if (num <= 0)
		{
			return null;
		}
		return rel.Substring(0, num);
	}

	public static DirectorySecurity BuildSecureFolderSecurity()
	{
		DirectorySecurity directorySecurity = new DirectorySecurity();
		directorySecurity.SetOwner(new SecurityIdentifier(WellKnownSidType.LocalSystemSid, null));
		directorySecurity.SetAccessRuleProtection(isProtected: true, preserveInheritance: false);
		directorySecurity.AddAccessRule(new FileSystemAccessRule(new SecurityIdentifier(WellKnownSidType.LocalSystemSid, null), FileSystemRights.FullControl, InheritanceFlags.ContainerInherit | InheritanceFlags.ObjectInherit, PropagationFlags.None, AccessControlType.Allow));
		directorySecurity.AddAccessRule(new FileSystemAccessRule(new SecurityIdentifier(WellKnownSidType.BuiltinAdministratorsSid, null), FileSystemRights.FullControl, InheritanceFlags.ContainerInherit | InheritanceFlags.ObjectInherit, PropagationFlags.None, AccessControlType.Allow));
		directorySecurity.AddAccessRule(new FileSystemAccessRule(new SecurityIdentifier(WellKnownSidType.BuiltinUsersSid, null), FileSystemRights.ReadAndExecute, InheritanceFlags.ContainerInherit | InheritanceFlags.ObjectInherit, PropagationFlags.None, AccessControlType.Allow));
		return directorySecurity;
	}

	public static IReadOnlyList<string> DescribeRules(FileSystemSecurity s)
	{
		List<string> list = new List<string>();
		foreach (FileSystemAccessRule accessRule in s.GetAccessRules(includeExplicit: true, includeInherited: true, typeof(SecurityIdentifier)))
		{
			int num = (int)(accessRule.FileSystemRights & ~FileSystemRights.Synchronize);
			list.Add(((SecurityIdentifier)accessRule.IdentityReference).Value + "|" + ((accessRule.AccessControlType == AccessControlType.Allow) ? "allow" : "deny") + "|" + num.ToString("X") + "|" + (int)accessRule.InheritanceFlags + "|" + (int)accessRule.PropagationFlags + (accessRule.IsInherited ? "|inherited" : ""));
		}
		list.Sort(StringComparer.Ordinal);
		return list;
	}

	public static bool MatchesSecureIntent(FileSystemSecurity s)
	{
		if (!(s.GetOwner(typeof(SecurityIdentifier)) is SecurityIdentifier securityIdentifier) || securityIdentifier.Value != "S-1-5-18" || !s.AreAccessRulesProtected)
		{
			return false;
		}
		return DescribeRules(s).SequenceEqual(ExpectedRules, StringComparer.Ordinal);
	}

	private static void CleanStaleTemps(DirectoryInfo dir)
	{
		try
		{
			foreach (FileInfo item in dir.EnumerateFiles("*.tmp"))
			{
				try
				{
					item.Delete();
				}
				catch
				{
				}
			}
		}
		catch
		{
		}
	}

	private static bool Fail(string folder, string why)
	{
		RgbLog.Once("fileops-secure-fail:" + folder, "state folder not secured (" + why + "), running without persistence");
		return false;
	}
}
