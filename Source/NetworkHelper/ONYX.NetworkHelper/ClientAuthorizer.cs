using System;
using System.IO;
using System.IO.Pipes;
using System.Security.Cryptography;
using System.Collections.Concurrent;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;
using System.Text;
using Microsoft.Win32;
using ONYX.App;

namespace ONYX.NetworkHelper;

[SupportedOSPlatform("windows")]
internal static class ClientAuthorizer
{
	private const string ExpectedExeName = "ONYX.exe";

	private const string TrustRegValue = "AllowedClientDirs";

	private const uint ProcessQueryLimitedInformation = 4096u;

	private static string TrustRegKey => "SOFTWARE\\" + (InstallationIdentity.Current.IsStore ? InstallationIdentity.Current.FolderName : "ONYX");

	public static bool IsAuthorized(NamedPipeServerStream pipe, out string clientPath)
	{
		clientPath = "?";
		try
		{
			if (!GetNamedPipeClientProcessId(pipe.SafePipeHandle.DangerousGetHandle(), out var clientProcessId) || clientProcessId == 0)
			{
				return false;
			}
			string processImagePath = GetProcessImagePath(clientProcessId);
			if (string.IsNullOrEmpty(processImagePath))
			{
				return false;
			}
			clientPath = processImagePath;
			if (!string.Equals(Path.GetFileName(processImagePath), "ONYX.exe", StringComparison.OrdinalIgnoreCase))
			{
				return false;
			}
			string text = Path.GetDirectoryName(Path.GetFullPath(processImagePath)) ?? string.Empty;
			if (text.Length == 0)
			{
				return false;
			}
			if (InstallationIdentity.Current.Edition != "legacy")
			{
				string directoryName = Path.GetDirectoryName(Path.TrimEndingDirectorySeparator(ToLongPath(AppContext.BaseDirectory)));
				if (directoryName != null && string.Equals(Path.TrimEndingDirectorySeparator(ToLongPath(text)), directoryName, StringComparison.OrdinalIgnoreCase))
				{
					return true;
				}
				if (IsTrustedCopyOfInstalledApp(processImagePath, directoryName))
				{
					return true;
				}
				foreach (string prefix2 in ReadAllowedDirs())
				{
					if (PathStartsWith(text, prefix2))
					{
						return true;
					}
				}
				return false;
			}
			if (IsUnderProgramFiles(text))
			{
				return true;
			}
			if (IsUnderHelperRoot(text))
			{
				return true;
			}
			string[] array = ReadAllowedDirs();
			foreach (string prefix in array)
			{
				if (PathStartsWith(text, prefix))
				{
					return true;
				}
			}
			return false;
		}
		catch
		{
			return false;
		}
	}

	public static bool IsOwnHelperBinary(NamedPipeServerStream pipe, out string clientPath)
	{
		clientPath = "?";
		try
		{
			if (!GetNamedPipeClientProcessId(pipe.SafePipeHandle.DangerousGetHandle(), out var clientProcessId) || clientProcessId == 0)
			{
				return false;
			}
			string processImagePath = GetProcessImagePath(clientProcessId);
			if (string.IsNullOrEmpty(processImagePath))
			{
				return false;
			}
			clientPath = processImagePath;
			string fileName = Path.GetFileName(Environment.ProcessPath ?? string.Empty);
			if (fileName.Length == 0 || !string.Equals(Path.GetFileName(processImagePath), fileName, StringComparison.OrdinalIgnoreCase))
			{
				return false;
			}
			string text = Path.GetDirectoryName(Path.GetFullPath(processImagePath)) ?? string.Empty;
			string path = Path.TrimEndingDirectorySeparator(ToLongPath(AppContext.BaseDirectory));
			return text.Length > 0 && Path.TrimEndingDirectorySeparator(Path.GetFullPath(text)).Equals(Path.GetFullPath(path), StringComparison.OrdinalIgnoreCase);
		}
		catch
		{
			return false;
		}
	}

	private static bool IsTrustedCopyOfInstalledApp(string clientExePath, string? installDir)
	{
		if (string.IsNullOrEmpty(clientExePath) || string.IsNullOrEmpty(installDir))
		{
			return false;
		}
		try
		{
			string text = Path.Combine(installDir, "ONYX.exe");
			if (!File.Exists(text))
			{
				return false;
			}
			string text2 = FileSha256Cached(clientExePath);
			string text3 = FileSha256Cached(text);
			return text2 != null && string.Equals(text2, text3, StringComparison.OrdinalIgnoreCase);
		}
		catch
		{
			return false;
		}
	}

	private static string? FileSha256Cached(string path)
	{
		try
	{
			FileInfo fileInfo = new FileInfo(path);
			if (!fileInfo.Exists || fileInfo.Length > 0x4000000L)
			{
				return null;
			}
			string key = path.ToLowerInvariant();
			DateTime lastWriteTimeUtc = fileInfo.LastWriteTimeUtc;
			long length = fileInfo.Length;
			if (FileHashCache.TryGetValue(key, out var value) && value.Length == length && value.Stamp == lastWriteTimeUtc.Ticks)
			{
				return value.Hash;
			}
			using FileStream stream = File.OpenRead(path);
			string value2 = Convert.ToHexString(SHA256.HashData(stream));
			FileHashCache[key] = (value2, lastWriteTimeUtc.Ticks, length);
			return value2;
		}
		catch
		{
			return null;
		}
	}

	private static readonly ConcurrentDictionary<string, (string Hash, long Stamp, long Length)> FileHashCache = new ConcurrentDictionary<string, (string, long, long)>();

	private static bool IsUnderHelperRoot(string dir)
	{
		try
		{
			string directoryName = Path.GetDirectoryName(Path.TrimEndingDirectorySeparator(ToLongPath(AppContext.BaseDirectory)));
			return !string.IsNullOrEmpty(directoryName) && PathStartsWith(dir, directoryName);
		}
		catch
		{
			return false;
		}
	}

	private static bool IsUnderProgramFiles(string dir)
	{
		string folderPath = Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles);
		string folderPath2 = Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86);
		if (folderPath.Length <= 0 || !PathStartsWith(dir, folderPath))
		{
			if (folderPath2.Length > 0)
			{
				return PathStartsWith(dir, folderPath2);
			}
			return false;
		}
		return true;
	}

	private static bool PathStartsWith(string path, string prefix)
	{
		if (string.IsNullOrWhiteSpace(prefix))
		{
			return false;
		}
		string text = Path.TrimEndingDirectorySeparator(Path.GetFullPath(path));
		string text2 = Path.TrimEndingDirectorySeparator(Path.GetFullPath(prefix));
		if (!text.Equals(text2, StringComparison.OrdinalIgnoreCase))
		{
			return text.StartsWith(text2 + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase);
		}
		return true;
	}

	private static string[] ReadAllowedDirs()
	{
		try
		{
			using RegistryKey registryKey = Registry.LocalMachine.OpenSubKey(TrustRegKey);
			return (registryKey?.GetValue("AllowedClientDirs") as string[]) ?? Array.Empty<string>();
		}
		catch
		{
			return Array.Empty<string>();
		}
	}

	private static string? GetProcessImagePath(uint pid)
	{
		nint num = OpenProcess(4096u, inheritHandle: false, pid);
		if (num == IntPtr.Zero)
		{
			return null;
		}
		try
		{
			StringBuilder stringBuilder = new StringBuilder(2048);
			int size = 2048;
			return QueryFullProcessImageName(num, 0u, stringBuilder, ref size) ? ToLongPath(stringBuilder.ToString(0, size)) : null;
		}
		finally
		{
			CloseHandle(num);
		}
	}

	internal static string ToLongPath(string path)
	{
		if (path.IndexOf('~') < 0)
		{
			return path;
		}
		try
		{
			StringBuilder stringBuilder = new StringBuilder(1024);
			uint longPathName = GetLongPathName(path, stringBuilder, stringBuilder.Capacity);
			if (longPathName > stringBuilder.Capacity)
			{
				stringBuilder = new StringBuilder((int)longPathName);
				longPathName = GetLongPathName(path, stringBuilder, stringBuilder.Capacity);
			}
			return (longPathName != 0 && longPathName <= stringBuilder.Capacity) ? stringBuilder.ToString(0, (int)longPathName) : path;
		}
		catch
		{
			return path;
		}
	}

	[DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	private static extern uint GetLongPathName(string shortPath, StringBuilder longPath, int bufferSize);

	[DllImport("kernel32.dll", SetLastError = true)]
	[return: MarshalAs(UnmanagedType.Bool)]
	private static extern bool GetNamedPipeClientProcessId(nint pipeHandle, out uint clientProcessId);

	[DllImport("kernel32.dll", SetLastError = true)]
	private static extern nint OpenProcess(uint desiredAccess, bool inheritHandle, uint processId);

	[DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	[return: MarshalAs(UnmanagedType.Bool)]
	private static extern bool QueryFullProcessImageName(nint process, uint flags, StringBuilder exeName, ref int size);

	[DllImport("kernel32.dll", SetLastError = true)]
	[return: MarshalAs(UnmanagedType.Bool)]
	private static extern bool CloseHandle(nint handle);
}
