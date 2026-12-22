using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services;

public static class LegState
{
	private const int ServiceCacheLifetimeDays = 14;

	private const string KeyTgContact = "tg_contact";

	private const string KeyTgService = "tg_service";

	private const string KeyTgServiceUtc = "tg_service_utc";

	private const string KeyAcctRefresh = "acct_refresh";

	private static readonly object Gate = new object();

	private static Dictionary<string, string>? _map;

	private static string FilePath => Path.Combine(MachineProfilePaths.Current.LocalDirectory, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dZu());

	public static string TelegramLastContactUtc => Get(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dZx());

	public static string TelegramServiceEffective => EffectiveService(Get(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dZY()), UtcStamp.Parse(Get(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dZy())), DateTime.UtcNow);

	public static bool TelegramDeliveryAllowed => TelegramServiceEffective != _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kd();

	public static DateTime? AccountTokenRefreshAttemptUtc => UtcStamp.Parse(Get(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dza()));

	public static void MarkTelegramContact()
	{
		Set(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dZx(), UtcStamp.Format(DateTime.UtcNow));
		Mirror();
	}

	public static void ClearTelegramContact()
	{
		Set(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dZx(), string.Empty);
		Mirror();
	}

	public static void CacheTelegramService(string? raw)
	{
		if (raw == null)
		{
			return;
		}
		string text = Clamp(raw);
		if (Get(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dZY()) == text && Get(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dZy()).Length > 0)
		{
			Set(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dZy(), UtcStamp.Format(DateTime.UtcNow));
			Mirror();
			return;
		}
		lock (Gate)
		{
			Load();
			_map[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dZY()] = text;
			_map[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dZy()] = UtcStamp.Format(DateTime.UtcNow);
			Save();
		}
		LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dZZ() + text);
		Mirror();
	}

	public static string EffectiveService(string? raw, DateTime? stampedUtc, DateTime nowUtc)
	{
		string text = Clamp(raw);
		if (text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uh())
		{
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uh();
		}
		if (!stampedUtc.HasValue)
		{
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uh();
		}
		TimeSpan timeSpan = nowUtc - stampedUtc.Value;
		if (timeSpan.TotalDays > 14.0 || timeSpan < TimeSpan.Zero)
		{
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uh();
		}
		return text;
	}

	public static void ClearAccountTokenRefreshAttempt()
	{
		Set(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dza(), string.Empty);
	}

	public static void MarkAccountTokenRefreshAttempt()
	{
		Set(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dza(), UtcStamp.Format(DateTime.UtcNow));
	}

	public static void ClearAccount()
	{
		lock (Gate)
		{
			Load();
			_map.Remove(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dza());
			_map.Remove(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dZY());
			_map.Remove(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dZy());
			Save();
		}
		Mirror();
	}

	private static void Mirror()
	{
		RuntimeStatus.TelegramLastContactUtc = Get(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dZx());
		RuntimeStatus.TelegramService = TelegramServiceEffective;
	}

	public static void Prime()
	{
		Mirror();
	}

	private static string Clamp(string? raw)
	{
		string text = (raw ?? string.Empty).Trim().ToLowerInvariant();
		if (!(text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kv()))
		{
			if (text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kd())
			{
				return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kd();
			}
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uh();
		}
		return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kv();
	}

	private static string Get(string key)
	{
		lock (Gate)
		{
			Load();
			string value;
			return _map.TryGetValue(key, out value) ? value : string.Empty;
		}
	}

	private static void Set(string key, string value)
	{
		lock (Gate)
		{
			Load();
			if (!_map.TryGetValue(key, out var value2) || !(value2 == value))
			{
				_map[key] = value;
				Save();
			}
		}
	}

	private static void Load()
	{
		if (_map != null)
		{
			return;
		}
		_map = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
		try
		{
			if (!File.Exists(FilePath))
			{
				return;
			}
			string[] array = File.ReadAllLines(FilePath);
			for (int i = 0; i < array.Length; i++)
			{
				string text = array[i].Trim();
				int num = text.IndexOf('=');
				if (num > 0)
				{
					Dictionary<string, string>? map = _map;
					string key = text.Substring(0, num).Trim();
					string text2 = text;
					int num2 = num + 1;
					map[key] = text2.Substring(num2, text2.Length - num2).Trim();
				}
			}
		}
		catch
		{
		}
	}

	private static void Save()
	{
		try
		{
			string directoryName = Path.GetDirectoryName(FilePath);
			if (!string.IsNullOrEmpty(directoryName))
			{
				Directory.CreateDirectory(directoryName);
			}
			IOrderedEnumerable<string> contents = _map.Where(delegate(KeyValuePair<string, string> kv)
			{
				KeyValuePair<string, string> keyValuePair2 = kv;
				return keyValuePair2.Value.Length > 0;
			}).Select(delegate(KeyValuePair<string, string> kv)
			{
				KeyValuePair<string, string> keyValuePair = kv;
				string key = keyValuePair.Key;
				string text2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cz();
				keyValuePair = kv;
				return key + text2 + keyValuePair.Value;
			}).OrderBy<string, string>((string s) => s, StringComparer.Ordinal);
			string text = FilePath + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dd() + Environment.ProcessId + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.iU();
			File.WriteAllLines(text, contents);
			File.Move(text, FilePath, overwrite: true);
		}
		catch (Exception ex)
		{
			LogService.WarnException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dzB(), ex);
		}
	}
}
