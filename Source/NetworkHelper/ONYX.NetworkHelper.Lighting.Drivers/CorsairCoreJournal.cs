using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text.Json;
using ONYX.NetworkHelper.Lighting.Host;

namespace ONYX.NetworkHelper.Lighting.Drivers;

internal sealed class CorsairCoreJournal : ICorsairCoreJournal
{
	private readonly IRgbFileOps _files;

	private readonly ICorsairCoreCipher _cipher;

	private readonly bool _secure;

	internal CorsairCoreJournal(IRgbFileOps files, ICorsairCoreCipher cipher)
	{
		_files = files;
		_cipher = cipher;
		_secure = files.EnsureSecureFolder("rgb");
	}

	internal static ICorsairCoreJournal CreateWindows()
	{
		return new CorsairCoreJournal(new RgbFileOpsWin32(), new CorsairCoreDpapi());
	}

	private static string PathFor(string key)
	{
		return "rgb\\cc238-" + key.Substring(0, 32) + ".bin";
	}

	public CorsairCoreReceipt? Load(string key)
	{
		if (!_secure)
		{
			throw new IOException("commander_core_journal_unsecured");
		}
		string relPath = PathFor(key);
		string text = _files.ReadText(relPath);
		if (text == null)
		{
			if (_files.Exists(relPath))
			{
				throw new IOException("commander_core_journal_unreadable");
			}
			return null;
		}
		if (text.Length > 16384)
		{
			throw new InvalidDataException("commander_core_journal_size");
		}
		byte[] array = _cipher.Unprotect(Convert.FromBase64String(text));
		if (array.Length > 4096)
		{
			throw new InvalidDataException("commander_core_journal_plain_size");
		}
		using JsonDocument jsonDocument = JsonDocument.Parse(array, new JsonDocumentOptions
		{
			MaxDepth = 4
		});
		string[] array2 = (from p in jsonDocument.RootElement.EnumerateObject()
			select p.Name).ToArray();
		string[] array3 = new string[9] { "Version", "DeviceKey", "Firmware", "Epoch", "OwnerPid", "OwnerTicks", "Original", "ModePending", "TopologyPending" };
		if (array2.Length != array3.Length || array2.Distinct(StringComparer.Ordinal).Count() != array2.Length || array2.Except(array3, StringComparer.Ordinal).Any())
		{
			throw new InvalidDataException("commander_core_journal_shape");
		}
		CorsairCoreReceipt? corsairCoreReceipt = JsonSerializer.Deserialize<CorsairCoreReceipt>(array) ?? throw new InvalidDataException("commander_core_journal_empty");
		corsairCoreReceipt.Validate(key);
		return corsairCoreReceipt;
	}

	public void Save(string key, CorsairCoreReceipt receipt)
	{
		if (!_secure)
		{
			throw new IOException("commander_core_journal_unsecured");
		}
		receipt.Validate(key);
		string text = Convert.ToBase64String(_cipher.Protect(JsonSerializer.SerializeToUtf8Bytes(receipt)));
		_files.WriteAtomic(PathFor(key), text);
		if (_files.ReadText(PathFor(key)) != text)
		{
			throw new IOException("commander_core_journal_not_durable");
		}
	}

	public bool OtherOwnerAlive(CorsairCoreReceipt receipt)
	{
		try
		{
			using Process process = Process.GetProcessById(receipt.OwnerPid);
			return receipt.OwnerPid != Environment.ProcessId && !process.HasExited && process.StartTime.ToUniversalTime().Ticks == receipt.OwnerTicks;
		}
		catch (ArgumentException)
		{
			return false;
		}
		catch (InvalidOperationException)
		{
			return false;
		}
		catch
		{
			return true;
		}
	}
}
