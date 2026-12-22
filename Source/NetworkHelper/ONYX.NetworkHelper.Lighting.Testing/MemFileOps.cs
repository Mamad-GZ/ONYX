using System;
using System.Collections.Generic;
using System.IO;
using ONYX.NetworkHelper.Lighting.Host;

namespace ONYX.NetworkHelper.Lighting.Testing;

public sealed class MemFileOps : IRgbFileOps
{
	private readonly object _sync = new object();

	private readonly HashSet<string> _secured = new HashSet<string>(StringComparer.Ordinal);

	public Dictionary<string, string> Files { get; } = new Dictionary<string, string>(StringComparer.Ordinal);

	public bool SecureOk { get; set; } = true;

	public bool FailWrites { get; set; }

	public int Writes { get; private set; }

	public int EnsureCalls { get; private set; }

	public List<string> WriteLog { get; } = new List<string>();

	public void Put(string relPath, string text)
	{
		lock (_sync)
		{
			Files[relPath] = text;
		}
	}

	public void Delete(string relPath)
	{
		lock (_sync)
		{
			Files.Remove(relPath);
		}
	}

	public bool Exists(string relPath)
	{
		if (!RgbFileOpsWin32.IsSafeRelPath(relPath))
		{
			return false;
		}
		lock (_sync)
		{
			return Files.ContainsKey(relPath);
		}
	}

	public string? ReadText(string relPath)
	{
		if (!RgbFileOpsWin32.IsSafeRelPath(relPath))
		{
			return null;
		}
		lock (_sync)
		{
			string value;
			return Files.TryGetValue(relPath, out value) ? value : null;
		}
	}

	public void WriteAtomic(string relPath, string text)
	{
		if (!RgbFileOpsWin32.IsSafeRelPath(relPath))
		{
			throw new ArgumentException("unsafe relative path", "relPath");
		}
		string item = RgbFileOpsWin32.FolderOf(relPath) ?? throw new IOException("writes only inside a secured folder");
		lock (_sync)
		{
			if (!_secured.Contains(item))
			{
				throw new IOException("folder not secured in this session");
			}
			if (FailWrites)
			{
				throw new IOException("simulated write failure");
			}
			Files[relPath] = text;
			Writes++;
			WriteLog.Add(relPath);
		}
	}

	public bool EnsureSecureFolder(string relFolder)
	{
		lock (_sync)
		{
			EnsureCalls++;
			if (!RgbFileOpsWin32.IsSafeRelPath(relFolder) || RgbFileOpsWin32.FolderOf(relFolder) != null || !SecureOk)
			{
				return false;
			}
			_secured.Add(relFolder);
			return true;
		}
	}
}
