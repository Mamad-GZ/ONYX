using System;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.Json;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services;

internal static class DurableFile
{
	private const uint MoveFileReplaceExisting = 1u;

	private const uint MoveFileWriteThrough = 8u;

	internal const string SetAsideTag = ".unreadable-";

	internal const int SetAsideKeep = 3;

	[DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	private static extern bool MoveFileEx(string existingFileName, string newFileName, uint flags);

	internal static void WriteAllText(string path, string text, bool durable = true)
	{
		string directoryName = Path.GetDirectoryName(path);
		if (!string.IsNullOrEmpty(directoryName))
		{
			Directory.CreateDirectory(directoryName);
		}
		string text2 = path + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dd() + Environment.ProcessId + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.iU();
		try
		{
			using (FileStream fileStream = new FileStream(text2, FileMode.Create, FileAccess.Write, FileShare.None))
			{
				byte[] bytes = Encoding.UTF8.GetBytes(text);
				fileStream.Write(bytes, 0, bytes.Length);
				if (durable)
				{
					fileStream.Flush(flushToDisk: true);
				}
			}
			if (!durable)
			{
				File.Move(text2, path, overwrite: true);
			}
			else if (!MoveFileEx(text2, path, 9u))
			{
				File.Move(text2, path, overwrite: true);
			}
		}
		catch
		{
			try
			{
				if (File.Exists(text2))
				{
					File.Delete(text2);
				}
			}
			catch
			{
			}
			throw;
		}
	}

	internal static bool IsContentCorruption(Exception ex, string? text)
	{
		if (text != null && text.Length > 0 && text.All((char c) => c == '\0'))
		{
			return true;
		}
		if (ex is JsonException)
		{
			return !IsWellFormedJson(text);
		}
		return false;
	}

	internal static bool IsWellFormedJson(string? text)
	{
		if (string.IsNullOrWhiteSpace(text))
		{
			return false;
		}
		try
		{
			using (JsonDocument.Parse(text, new JsonDocumentOptions
			{
				AllowTrailingCommas = true,
				CommentHandling = JsonCommentHandling.Skip
			}))
			{
				return true;
			}
		}
		catch (JsonException)
		{
			return false;
		}
	}

	internal static string? SetAside(string path, DateTime? utcNow = null)
	{
		if (!File.Exists(path))
		{
			return null;
		}
		string text = (utcNow ?? DateTime.UtcNow).ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dtw(), CultureInfo.InvariantCulture);
		string text2 = path + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DtX() + text;
		int num = 1;
		while (File.Exists(text2))
		{
			text2 = path + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DtX() + text + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bw() + num.ToString(CultureInfo.InvariantCulture);
			num++;
		}
		File.Move(path, text2);
		PruneSetAside(path);
		return text2;
	}

	internal static string[] SetAsideCopies(string path)
	{
		string text = Path.GetDirectoryName(path);
		if (string.IsNullOrEmpty(text))
		{
			text = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dd();
		}
		if (!Directory.Exists(text))
		{
			return Array.Empty<string>();
		}
		string prefix = Path.GetFileName(path) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DtX();
		return (from f in Directory.GetFiles(text, prefix + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.adB())
			where Path.GetFileName(f).StartsWith(prefix, StringComparison.OrdinalIgnoreCase)
			select f).OrderByDescending<string, string>((string f) => Path.GetFileName(f), StringComparer.Ordinal).ToArray();
	}

	private static void PruneSetAside(string path)
	{
		foreach (string item in SetAsideCopies(path).Skip(3))
		{
			try
			{
				File.Delete(item);
			}
			catch
			{
			}
		}
	}
}
