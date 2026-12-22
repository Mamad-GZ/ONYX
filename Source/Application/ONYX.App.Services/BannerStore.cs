using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using ONYX.App.Models;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services;

public static class BannerStore
{
	public readonly record struct PendingStats(List<BannerStatDto> Stats, List<SlotViewDto> Slots, int Lost)
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GMV());
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ci());
			if (PrintMembers(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool PrintMembers(StringBuilder builder)
		{
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GMv());
			builder.Append(Stats);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Pb());
			builder.Append(Slots);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GMW());
			builder.Append(Lost.ToString());
			return true;
		}
	}

	private const int MaxRows = 60;

	private const int MaxPerBeat = 40;

	private const int MaxImpPerRow = 200;

	private const int MaxClkPerRow = 20;

	private const int MaxLost = 9999;

	private static readonly object Gate = new object();

	private static AgentSettingsService? _settings;

	private static bool _unboundLogged;

	private const string SlotPrefix = "s:";

	public static void Bind(AgentSettingsService settings)
	{
		lock (Gate)
		{
			if (_settings != null)
			{
				LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Elj());
			}
			else
			{
				_settings = settings;
			}
		}
	}

	public static void NoteImpression(int id)
	{
		Add(id, 1, 0);
	}

	public static void NoteClick(int id)
	{
		Add(id, 0, 1);
	}

	public static PendingStats Take()
	{
		lock (Gate)
		{
			AgentSettings agentSettings = _settings?.Settings;
			if (agentSettings == null)
			{
				return new PendingStats(new List<BannerStatDto>(0), new List<SlotViewDto>(0), 0);
			}
			int lost = Math.Clamp(agentSettings.BannerStatsLostCount, 0, 9999);
			Dictionary<string, string> bannerStatsPending = agentSettings.BannerStatsPending;
			if (bannerStatsPending == null || bannerStatsPending.Count == 0)
			{
				return new PendingStats(new List<BannerStatDto>(0), new List<SlotViewDto>(0), lost);
			}
			List<BannerStatDto> list = new List<BannerStatDto>(Math.Min(bannerStatsPending.Count, 40));
			List<SlotViewDto> list2 = new List<SlotViewDto>();
			foreach (KeyValuePair<string, string> item in bannerStatsPending.OrderBy((KeyValuePair<string, string> kv) => ParseId(kv.Key)).ThenBy<KeyValuePair<string, string>, string>((KeyValuePair<string, string> kv) => kv.Key, StringComparer.Ordinal))
			{
				if (!TryParseRow(item.Value, out var imp, out var clk))
				{
					continue;
				}
				if (item.Key.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ElK(), StringComparison.Ordinal))
				{
					if (imp > 0)
					{
						string text = item.Key.Substring(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ElK().Length);
						if (text.Length != 0)
						{
							list2.Add(new SlotViewDto(text, imp));
						}
					}
				}
				else if (list.Count < 40)
				{
					int num = ParseId(item.Key);
					if (num > 0 && (imp > 0 || clk > 0))
					{
						list.Add(new BannerStatDto(num, imp, clk));
					}
				}
			}
			return new PendingStats(list, list2, lost);
		}
	}

	public static void Ack(PendingStats sent)
	{
		if (sent.Stats.Count == 0 && sent.Slots.Count == 0 && sent.Lost <= 0)
		{
			return;
		}
		int count;
		lock (Gate)
		{
			AgentSettings agentSettings = _settings?.Settings;
			if (agentSettings == null)
			{
				return;
			}
			Dictionary<string, string> bannerStatsPending = agentSettings.BannerStatsPending;
			if (bannerStatsPending != null)
			{
				foreach (BannerStatDto stat in sent.Stats)
				{
					string key = stat.Id.ToString(CultureInfo.InvariantCulture);
					if (bannerStatsPending.TryGetValue(key, out var value) && TryParseRow(value, out var imp, out var clk))
					{
						imp = Math.Max(0, imp - stat.Imp);
						clk = Math.Max(0, clk - stat.Clk);
						if (imp == 0 && clk == 0)
						{
							bannerStatsPending.Remove(key);
						}
						else
						{
							bannerStatsPending[key] = Row(imp, clk);
						}
					}
				}
				foreach (SlotViewDto slot in sent.Slots)
				{
					string key2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ElK() + slot.Slot;
					if (bannerStatsPending.TryGetValue(key2, out var value2) && TryParseRow(value2, out var imp2, out var clk2))
					{
						imp2 = Math.Max(0, imp2 - slot.Imp);
						if (imp2 == 0 && clk2 == 0)
						{
							bannerStatsPending.Remove(key2);
						}
						else
						{
							bannerStatsPending[key2] = Row(imp2, clk2);
						}
					}
				}
			}
			if (sent.Lost > 0)
			{
				agentSettings.BannerStatsLostCount = Math.Max(0, agentSettings.BannerStatsLostCount - sent.Lost);
			}
			count = sent.Stats.Count;
			_settings.Save();
		}
		if (count > 0)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(31, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Elk());
			defaultInterpolatedStringHandler.AppendFormatted(count);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ElL());
			LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear());
		}
	}

	public static void NoteSlotView(string slot)
	{
		if (!string.IsNullOrWhiteSpace(slot))
		{
			AddKey(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ElK() + slot.Trim(), 1, 0);
		}
	}

	private static void Add(int id, int imp, int clk)
	{
		if (id > 0)
		{
			AddKey(id.ToString(CultureInfo.InvariantCulture), imp, clk);
		}
	}

	private static void AddKey(string key, int imp, int clk)
	{
		lock (Gate)
		{
			AgentSettings agentSettings = _settings?.Settings;
			if (agentSettings == null)
			{
				if (!_unboundLogged)
				{
					_unboundLogged = true;
					LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ell());
				}
				return;
			}
			AgentSettings agentSettings2 = agentSettings;
			Dictionary<string, string> dictionary2 = agentSettings2.BannerStatsPending ?? (agentSettings2.BannerStatsPending = new Dictionary<string, string>(StringComparer.Ordinal));
			if (dictionary2.TryGetValue(key, out var value) && TryParseRow(value, out var imp2, out var clk2))
			{
				imp += imp2;
				clk += clk2;
			}
			dictionary2[key] = Row(Math.Min(200, imp), Math.Min(20, clk));
			Prune(agentSettings, dictionary2);
			_settings.Save();
		}
	}

	private static void Prune(AgentSettings s, Dictionary<string, string> dict)
	{
		if (dict.Count <= 60)
		{
			return;
		}
		List<string> list = dict.OrderBy((KeyValuePair<string, string> kv) => RowValue(kv.Value)).ThenBy<KeyValuePair<string, string>, string>((KeyValuePair<string, string> kv) => kv.Key, StringComparer.Ordinal).Take(dict.Count - 60)
			.Select(delegate(KeyValuePair<string, string> kv)
			{
				KeyValuePair<string, string> keyValuePair = kv;
				return keyValuePair.Key;
			})
			.ToList();
		foreach (string item in list)
		{
			dict.Remove(item);
		}
		s.BannerStatsLostCount = Math.Clamp(s.BannerStatsLostCount + list.Count, 0, 9999);
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(58, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ElM());
		defaultInterpolatedStringHandler.AppendFormatted(list.Count);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Elm());
		defaultInterpolatedStringHandler.AppendFormatted(60);
		LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear());
	}

	private static int RowValue(string? raw)
	{
		if (!TryParseRow(raw, out var imp, out var clk))
		{
			return 0;
		}
		return imp + clk * 10;
	}

	private static int ParseId(string key)
	{
		if (!int.TryParse(key, NumberStyles.Integer, CultureInfo.InvariantCulture, out var result))
		{
			return 0;
		}
		return result;
	}

	private static string Row(int imp, int clk)
	{
		return imp.ToString(CultureInfo.InvariantCulture) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG() + clk.ToString(CultureInfo.InvariantCulture);
	}

	private static bool TryParseRow(string? raw, out int imp, out int clk)
	{
		imp = 0;
		clk = 0;
		if (string.IsNullOrEmpty(raw))
		{
			return false;
		}
		int num = raw.IndexOf(',');
		if (num <= 0 || num == raw.Length - 1)
		{
			return false;
		}
		if (!int.TryParse(raw.AsSpan(0, num), NumberStyles.Integer, CultureInfo.InvariantCulture, out imp) || !int.TryParse(raw.AsSpan(num + 1), NumberStyles.Integer, CultureInfo.InvariantCulture, out clk))
		{
			imp = 0;
			clk = 0;
			return false;
		}
		imp = Math.Clamp(imp, 0, 200);
		clk = Math.Clamp(clk, 0, 20);
		return true;
	}
}
