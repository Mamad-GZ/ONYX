using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.Json;
using ONYX.App.Models;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services;

internal static class HudArrange
{
	public static readonly string[] GroupIds = new string[4]
	{
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bDe(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bDf(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CII(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CIi()
	};

	public const int MaxColumns = 3;

	private static bool Known(string? id)
	{
		if (id != null)
		{
			return Array.IndexOf<string>(GroupIds, id) >= 0;
		}
		return false;
	}

	private static int Count(params bool[] flags)
	{
		int num = 0;
		for (int i = 0; i < flags.Length; i++)
		{
			if (flags[i])
			{
				num++;
			}
		}
		return num;
	}

	public static List<(string Id, int Items)> ActiveGroups(AgentSettings s)
	{
		(string, int)[] obj = new(string, int)[4]
		{
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bDe(), Count(s.OverlayShowGpuTemp, s.OverlayShowGpuLoad, s.OverlayShowGpuClock, s.OverlayShowGpuPower, s.OverlayShowGpuVolt, s.OverlayShowGpuHotspot, s.OverlayShowGpuFan, s.OverlayShowGpuFanRpm, s.OverlayShowGpuMemClock, s.OverlayShowVramTemp, s.OverlayShowVram)),
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bDf(), Count(s.OverlayShowCpuTemp, s.OverlayShowCpuLoad, s.OverlayShowCpuPower, s.OverlayShowCpuClock)),
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CII(), Count(s.OverlayShowRam)),
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CIi(), Count(s.OverlayShowNetDown, s.OverlayShowNetUp))
		};
		List<(string, int)> list = new List<(string, int)>();
		(string, int)[] array = obj;
		for (int i = 0; i < array.Length; i++)
		{
			(string, int) item = array[i];
			if (item.Item2 > 0)
			{
				list.Add(item);
			}
		}
		return list;
	}

	public static List<List<string>> Columns(IReadOnlyList<(string Id, int Items)> active, IReadOnlyList<IReadOnlyList<string>?>? custom)
	{
		Dictionary<string, int> items = new Dictionary<string, int>(StringComparer.Ordinal);
		foreach (var item2 in active)
		{
			items[item2.Id] = item2.Items;
		}
		List<List<string>> list;
		if (custom == null)
		{
			list = AutoColumns(active);
		}
		else
		{
			list = new List<List<string>>
			{
				new List<string>(),
				new List<string>(),
				new List<string>()
			};
			HashSet<string> hashSet = new HashSet<string>(StringComparer.Ordinal);
			for (int i = 0; i < 3 && i < custom.Count; i++)
			{
				IReadOnlyList<string> readOnlyList = custom[i];
				if (readOnlyList == null)
				{
					continue;
				}
				foreach (string item3 in readOnlyList)
				{
					if (Known(item3) && hashSet.Add(item3))
					{
						list[i].Add(item3);
					}
				}
			}
			foreach (var item4 in active)
			{
				string item = item4.Id;
				if (hashSet.Contains(item))
				{
					continue;
				}
				int index = 0;
				float num = float.PositiveInfinity;
				for (int j = 0; j < 3; j++)
				{
					if (j == 2 && !list[j].Exists(items.ContainsKey))
					{
						continue;
					}
					float num2 = 0f;
					foreach (string item5 in list[j])
					{
						if (items.TryGetValue(item5, out var value))
						{
							num2 += (float)value + 1.4f;
						}
					}
					if (num2 < num)
					{
						num = num2;
						index = j;
					}
				}
				list[index].Add(item);
				hashSet.Add(item);
			}
		}
		return list.ConvertAll((List<string> c) => c.FindAll(items.ContainsKey));
	}

	private static List<List<string>> AutoColumns(IReadOnlyList<(string Id, int Items)> groups)
	{
		int num = 0;
		foreach (var group in groups)
		{
			num += group.Items;
		}
		List<string> list = new List<string>();
		List<string> list2 = new List<string>();
		if (groups.Count <= 1 || num <= 3)
		{
			foreach (var group2 in groups)
			{
				list.Add(group2.Id);
			}
			return new List<List<string>>
			{
				list,
				list2,
				new List<string>()
			};
		}
		List<(string, int)> list3 = new List<(string, int)>(groups);
		list3.Sort(((string Id, int Items) a, (string Id, int Items) b) => W(b).CompareTo(W(a)));
		List<(string, int)> list4 = new List<(string, int)>();
		List<(string, int)> list5 = new List<(string, int)>();
		float num2 = 0f;
		float num3 = 0f;
		foreach (var item in list3)
		{
			if (num2 <= num3)
			{
				list4.Add(item);
				num2 += W(item);
			}
			else
			{
				list5.Add(item);
				num3 += W(item);
			}
		}
		list4.Sort(((string Id, int Items) a, (string Id, int Items) b) => Rank(a).CompareTo(Rank(b)));
		list5.Sort(((string Id, int Items) a, (string Id, int Items) b) => Rank(a).CompareTo(Rank(b)));
		foreach (var item2 in list4)
		{
			list.Add(item2.Item1);
		}
		foreach (var item3 in list5)
		{
			list2.Add(item3.Item1);
		}
		return new List<List<string>>
		{
			list,
			list2,
			new List<string>()
		};
		int Rank((string Id, int Items) g)
		{
			for (int i = 0; i < groups.Count; i++)
			{
				if (groups[i].Id == g.Id)
				{
					return i;
				}
			}
			return int.MaxValue;
		}
		static float W((string Id, int Items) g)
		{
			return (float)g.Items + 1.4f;
		}
	}

	public static List<string> RowOrder(IReadOnlyList<(string Id, int Items)> active, IReadOnlyList<string>? seq)
	{
		HashSet<string> hashSet = new HashSet<string>(StringComparer.Ordinal);
		foreach (var item in active)
		{
			hashSet.Add(item.Id);
		}
		List<string> list = new List<string>();
		if (seq != null)
		{
			foreach (string item2 in seq)
			{
				if (item2 != null && hashSet.Remove(item2))
				{
					list.Add(item2);
				}
			}
		}
		foreach (var item3 in active)
		{
			if (hashSet.Contains(item3.Id))
			{
				list.Add(item3.Id);
			}
		}
		return list;
	}

	public static List<List<string>>? MergeColumns(IReadOnlyList<IReadOnlyList<string>?>? visible, IReadOnlyList<IReadOnlyList<string>?>? saved, IReadOnlyCollection<string> activeIds)
	{
		if (visible == null)
		{
			return null;
		}
		List<List<string>> list = new List<List<string>>
		{
			new List<string>(),
			new List<string>(),
			new List<string>()
		};
		HashSet<string> hashSet = new HashSet<string>(StringComparer.Ordinal);
		for (int i = 0; i < 3 && i < visible.Count; i++)
		{
			IReadOnlyList<string> readOnlyList = visible[i];
			if (readOnlyList == null)
			{
				continue;
			}
			foreach (string item in readOnlyList)
			{
				if (Known(item) && hashSet.Add(item))
				{
					list[i].Add(item);
				}
			}
		}
		if (saved != null)
		{
			for (int j = 0; j < 3 && j < saved.Count; j++)
			{
				IReadOnlyList<string> readOnlyList2 = saved[j];
				if (readOnlyList2 == null)
				{
					continue;
				}
				foreach (string item2 in readOnlyList2)
				{
					if (Known(item2) && !activeIds.Contains(item2) && hashSet.Add(item2))
					{
						list[j].Add(item2);
					}
				}
			}
		}
		return list;
	}

	public static List<string>? MergeRowOrder(IReadOnlyList<string>? visible, IReadOnlyList<string>? saved, IReadOnlyCollection<string> activeIds)
	{
		if (visible == null)
		{
			return null;
		}
		List<string> list = new List<string>();
		HashSet<string> hashSet = new HashSet<string>(StringComparer.Ordinal);
		foreach (string item in visible)
		{
			if (Known(item) && hashSet.Add(item))
			{
				list.Add(item);
			}
		}
		if (saved != null)
		{
			for (int i = 0; i < saved.Count; i++)
			{
				string text = saved[i];
				if (!Known(text) || activeIds.Contains(text) || hashSet.Contains(text))
				{
					continue;
				}
				int index = 0;
				for (int num = i - 1; num >= 0; num--)
				{
					int num2 = list.IndexOf(saved[num]);
					if (num2 >= 0)
					{
						index = num2 + 1;
						break;
					}
				}
				list.Insert(index, text);
				hashSet.Add(text);
			}
		}
		return list;
	}

	public static List<List<string>>? ParseColumns(JsonElement v)
	{
		if (v.ValueKind != JsonValueKind.Array)
		{
			return null;
		}
		List<List<string>> list = new List<List<string>>();
		foreach (JsonElement item in v.EnumerateArray())
		{
			if (list.Count == 3)
			{
				break;
			}
			List<string> list2 = new List<string>();
			if (item.ValueKind == JsonValueKind.Array)
			{
				foreach (JsonElement item2 in item.EnumerateArray())
				{
					if (item2.ValueKind == JsonValueKind.String)
					{
						string @string = item2.GetString();
						if (@string != null)
						{
							list2.Add(@string);
						}
					}
				}
			}
			list.Add(list2);
		}
		while (list.Count < 3)
		{
			list.Add(new List<string>());
		}
		return list;
	}

	public static List<string>? ParseRowOrder(JsonElement v)
	{
		if (v.ValueKind != JsonValueKind.Array)
		{
			return null;
		}
		List<string> list = new List<string>();
		foreach (JsonElement item in v.EnumerateArray())
		{
			if (item.ValueKind == JsonValueKind.String)
			{
				string @string = item.GetString();
				if (@string != null)
				{
					list.Add(@string);
				}
			}
		}
		return list;
	}

	public static object WebState(AgentSettings s)
	{
		List<(string, int)> active = ActiveGroups(s);
		return new
		{
			cols = Columns(active, s.OverlayColumns),
			seq = RowOrder(active, s.OverlayRowOrder),
			customCols = (s.OverlayColumns != null),
			customSeq = (s.OverlayRowOrder != null)
		};
	}

	public static bool IsHot(float? value, float? threshold, bool alarmOn)
	{
		if (alarmOn && threshold.HasValue)
		{
			float valueOrDefault = threshold.GetValueOrDefault();
			if (value.HasValue)
			{
				return value.GetValueOrDefault() >= valueOrDefault;
			}
		}
		return false;
	}

	public static string ClockText(DateTime local)
	{
		return local.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DtR(), CultureInfo.InvariantCulture);
	}

	public static string SessionText(TimeSpan? elapsed)
	{
		if (elapsed.HasValue)
		{
			TimeSpan timeSpan = elapsed.GetValueOrDefault();
			if (timeSpan < TimeSpan.Zero)
			{
				timeSpan = TimeSpan.Zero;
			}
			return ((long)timeSpan.TotalHours).ToString(CultureInfo.InvariantCulture) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CU() + timeSpan.Minutes.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dwG(), CultureInfo.InvariantCulture) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CU() + timeSpan.Seconds.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dwG(), CultureInfo.InvariantCulture);
		}
		return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BGr();
	}
}
