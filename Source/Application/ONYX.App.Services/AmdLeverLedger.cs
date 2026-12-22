using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.Json;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services;

internal static class AmdLeverLedger
{
	private static readonly object _gate = new object();

	private static Dictionary<int, int>? _map;

	private static bool _saveFailSaid;

	internal static string? PathOverride;

	internal const string FileName = "amd-levers.json";

	private const int PurgeMarkerId = -1;

	private static string FilePath => PathOverride ?? Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), InstallationIdentity.Current.FolderName, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aTI());

	private static Dictionary<int, int> Map()
	{
		Dictionary<int, int> map = _map;
		if (map != null)
		{
			return map;
		}
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		string text = null;
		try
		{
			if (File.Exists(FilePath))
			{
				text = File.ReadAllText(FilePath);
				Dictionary<string, int> dictionary2 = JsonSerializer.Deserialize<Dictionary<string, int>>(text);
				if (dictionary2 != null)
				{
					foreach (var (s, value) in dictionary2)
					{
						if (int.TryParse(s, out var result))
						{
							dictionary[result] = value;
						}
					}
				}
			}
		}
		catch (Exception ex)
		{
			string value2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
			if (DurableFile.IsContentCorruption(ex, text))
			{
				try
				{
					string text3 = DurableFile.SetAside(FilePath);
					value2 = ((text3 != null) ? (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DPc() + Path.GetFileName(text3)) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
				}
				catch (Exception ex2)
				{
					value2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DPD() + ex2.GetType().Name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DPd();
				}
			}
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(51, 3);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DPE());
			defaultInterpolatedStringHandler.AppendFormatted(FilePath);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EV());
			defaultInterpolatedStringHandler.AppendFormatted(ex.GetType().Name);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
			defaultInterpolatedStringHandler.AppendFormatted(value2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DPe());
			LogService.Warn(defaultInterpolatedStringHandler.ToStringAndClear());
		}
		_map = dictionary;
		return dictionary;
	}

	private static void Save()
	{
		try
		{
			Dictionary<string, int> dictionary = new Dictionary<string, int>();
			foreach (var (num3, value) in Map())
			{
				dictionary[num3.ToString(CultureInfo.InvariantCulture)] = value;
			}
			DurableFile.WriteAllText(FilePath, JsonSerializer.Serialize(dictionary));
		}
		catch (Exception ex)
		{
			if (!_saveFailSaid)
			{
				_saveFailSaid = true;
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(95, 2);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DPF());
				defaultInterpolatedStringHandler.AppendFormatted(FilePath);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EV());
				defaultInterpolatedStringHandler.AppendFormatted(ex.GetType().Name);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DPf());
				LogService.Warn(defaultInterpolatedStringHandler.ToStringAndClear());
			}
		}
	}

	internal static void Note(int id, int raw)
	{
		lock (_gate)
		{
			Dictionary<int, int> dictionary = Map();
			if (!dictionary.TryGetValue(id, out var value) || value != raw)
			{
				dictionary[id] = raw;
				Save();
			}
		}
	}

	internal static int? Noted(int id)
	{
		lock (_gate)
		{
			int value;
			return Map().TryGetValue(id, out value) ? new int?(value) : null;
		}
	}

	internal static void Forget(int id)
	{
		lock (_gate)
		{
			if (Map().Remove(id))
			{
				Save();
			}
		}
	}

	internal static void PurgePoisonedOnce()
	{
		lock (_gate)
		{
			Dictionary<int, int> dictionary = Map();
			if (!dictionary.ContainsKey(-1))
			{
				int count = dictionary.Count;
				dictionary.Clear();
				dictionary[-1] = 1;
				Save();
				if (count > 0)
				{
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(40, 2);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DPG());
					defaultInterpolatedStringHandler.AppendFormatted(count);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DPg());
					defaultInterpolatedStringHandler.AppendFormatted((count == 1) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.byL() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DPH());
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ti());
					LogService.Warn(defaultInterpolatedStringHandler.ToStringAndClear() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DPh());
				}
				else
				{
					LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DPI());
				}
			}
		}
	}

	internal static void RestoreDurably(IReadOnlyDictionary<int, int?> original)
	{
		lock (_gate)
		{
			Dictionary<int, int> dictionary = new Dictionary<int, int>(Map());
			foreach (var (key, num3) in original)
			{
				if (num3.HasValue)
				{
					int valueOrDefault = num3.GetValueOrDefault();
					dictionary[key] = valueOrDefault;
				}
				else
				{
					dictionary.Remove(key);
				}
			}
			Dictionary<string, int> dictionary2 = dictionary.ToDictionary((KeyValuePair<int, int> x) => x.Key.ToString(CultureInfo.InvariantCulture), (KeyValuePair<int, int> x) => x.Value);
			DurableFile.WriteAllText(FilePath, JsonSerializer.Serialize(dictionary2));
			Dictionary<string, int> check = JsonSerializer.Deserialize<Dictionary<string, int>>(File.ReadAllText(FilePath));
			if (check == null || check.Count != dictionary2.Count || dictionary2.Any((KeyValuePair<string, int> x) => !check.TryGetValue(x.Key, out var value) || value != x.Value))
			{
				throw new IOException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DPi());
			}
			_map = dictionary;
		}
	}

	internal static void PersistDurably()
	{
		RestoreDurably(new Dictionary<int, int?>());
	}

	internal static void Reload()
	{
		lock (_gate)
		{
			_map = null;
		}
	}
}
