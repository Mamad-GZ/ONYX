using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using ONYX.Rgb;

namespace ONYX.NetworkHelper.Lighting.Transports;

public static class HidPathParse
{
	public static readonly IReadOnlyList<ushort> AllowedVids = new ushort[4] { 2821, 1165, 5218, 3504 };

	public const int MaxPathLength = 512;

	public const int MaxCandidates = 256;

	private const string HidPrefix = "\\\\?\\hid#";

	private const ushort PerPathVid = 1165;

	private const ushort PerPathUsagePage = 65417;

	private const ushort PerPathUsage = 204;

	public static bool IsAllowedDevice(ushort vid, ushort pid)
	{
		bool flag = IsAllowedVid(vid) || (vid == 1046 && (object)LianLiModel.ByPid(pid) != null) || (vid == 1276 && pid == 29587) || (vid == 1046 && pid == 29554) || (vid == 13875 && (object)DeepCoolModel.ByPid(pid) != null);
		if (!flag)
		{
			bool flag2 = vid == 6940;
			if (flag2)
			{
				bool flag3 = (((uint)(pid - 3100) <= 1u || pid == 3122 || (uint)(pid - 3132) <= 2u) ? true : false);
				flag2 = flag3;
			}
			flag = flag2;
		}
		bool flag4 = flag;
		if (!flag4)
		{
			bool flag2 = vid == 3314;
			if (flag2)
			{
				bool flag3 = ((pid == 41216 || (uint)(pid - 41219) <= 2u || pid == 41472) ? true : false);
				flag2 = flag3;
			}
			flag4 = flag2;
		}
		if (!flag4)
		{
			if (vid == 9934)
			{
				return pid == 418;
			}
			return false;
		}
		return true;
	}

	public static bool IsAllowedVid(ushort vid)
	{
		foreach (ushort allowedVid in AllowedVids)
		{
			if (allowedVid == vid)
			{
				return true;
			}
		}
		return false;
	}

	public static bool TryParse(string? path, out HidPathIds ids)
	{
		ids = default;
		if (!PathShapeOk(path))
		{
			return false;
		}
		int length = "\\\\?\\hid#".Length;
		int num = path.IndexOf('#', length);
		if (num <= length)
		{
			return false;
		}
		string text = path.Substring(length, num - length);
		int value = -1;
		int value2 = -1;
		int value3 = -1;
		bool flag = false;
		string[] array = text.Split('&');
		foreach (string text2 in array)
		{
			if (StartsWithIgnoreCase(text2, "VID_"))
			{
				if (value >= 0 || !TryHex(text2, 4, 4, out value))
				{
					return false;
				}
			}
			else if (StartsWithIgnoreCase(text2, "PID_"))
			{
				if (value2 >= 0 || !TryHex(text2, 4, 4, out value2))
				{
					return false;
				}
			}
			else if (StartsWithIgnoreCase(text2, "MI_"))
			{
				if (flag || !TryHex(text2, 3, 2, out value3))
				{
					return false;
				}
				flag = true;
			}
		}
		if (value < 0 || value2 < 0)
		{
			return false;
		}
		ids = new HidPathIds(path, (ushort)value, (ushort)value2, value3);
		return true;
	}

	public static bool PassesVidPrefilter(string? path)
	{
		if (TryParse(path, out var ids))
		{
			return IsAllowedVid(ids.Vid);
		}
		return false;
	}

	public static IReadOnlyList<HidPathIds> SelectPaths(IEnumerable<string> paths)
	{
		HashSet<string> hashSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		List<HidPathIds> list = new List<HidPathIds>();
		foreach (string path in paths)
		{
			if (list.Count >= 256)
			{
				break;
			}
			if (hashSet.Add(path ?? "") && TryParse(path, out var ids) && IsAllowedDevice(ids.Vid, ids.Pid))
			{
				list.Add(ids);
			}
		}
		return list;
	}

	public static IReadOnlyList<string> SplitMultiSz(ReadOnlySpan<char> buffer)
	{
		List<string> list = new List<string>();
		int num = 0;
		while (num < buffer.Length)
		{
			int i;
			for (i = num; i < buffer.Length && buffer[i] != '\0'; i++)
			{
			}
			if (i == num)
			{
				break;
			}
			list.Add(new string(buffer.Slice(num, i - num)));
			num = i + 1;
		}
		return list;
	}

	public static string NormalizeContainer(string? containerId)
	{
		if (string.IsNullOrWhiteSpace(containerId) || !Guid.TryParse(containerId.Trim(), out var result) || result == Guid.Empty)
		{
			return "";
		}
		return result.ToString("B");
	}

	public static HidGrouping Group(IReadOnlyList<HidCandidate> candidates)
	{
		Dictionary<(ushort, ushort, string), List<HidCandidate>> dictionary = new Dictionary<(ushort, ushort, string), List<HidCandidate>>();
		foreach (HidCandidate candidate in candidates)
		{
			(ushort, ushort, string) key = (candidate.Vid, candidate.Pid, NormalizeContainer(candidate.ContainerId));
			if (!dictionary.TryGetValue(key, out var value))
			{
				value = (dictionary[key] = new List<HidCandidate>());
			}
			value.Add(candidate);
		}
		List<HidDeviceGroup> list2 = new List<HidDeviceGroup>();
		List<string> list3 = new List<string>();
		foreach (KeyValuePair<(ushort, ushort, string), List<HidCandidate>> item2 in dictionary.OrderBy((KeyValuePair<(ushort Vid, ushort Pid, string Container), List<HidCandidate>> k) => k.Key.Vid).ThenBy((KeyValuePair<(ushort Vid, ushort Pid, string Container), List<HidCandidate>> k) => k.Key.Pid).ThenBy((KeyValuePair<(ushort Vid, ushort Pid, string Container), List<HidCandidate>> k) => k.Key.Container, StringComparer.Ordinal))
		{
			(ushort, ushort, string) key2 = item2.Key;
			ushort vid = key2.Item1;
			ushort pid = key2.Item2;
			string item = key2.Item3;
			string text = IdKey(vid, pid);
			if (vid == 1165)
			{
				AddPerPathGroups(item2.Value, item, vid, pid, text, list2, list3);
				continue;
			}
			if (item.Length == 0 && dictionary.Keys.Any(((ushort Vid, ushort Pid, string Container) k) => k.Vid == vid && k.Pid == pid && k.Container.Length > 0))
			{
				list3.Add(text + ":no-container");
				continue;
			}
			List<HidCandidate> list4 = (from c in item2.Value
				orderby c.Interface, c.UsagePage, c.Usage
				select c).ThenBy((HidCandidate c) => c.Path, StringComparer.OrdinalIgnoreCase).ToList();
			if ((from c in list4
				group c by (Interface: c.Interface, UsagePage: c.UsagePage, Usage: c.Usage)).Any((IGrouping<(int Interface, ushort UsagePage, ushort Usage), HidCandidate> g) => g.Count() > 1))
			{
				list3.Add(text + ":duplicate-collection" + ((item.Length == 0) ? "" : (":" + item)));
			}
			else if ((from c in list4
				select (c.Serial ?? "").Trim() into s
				where s.Length > 0
				select s).Distinct(StringComparer.Ordinal).Count() > 1)
			{
				list3.Add(text + ":serial-mismatch" + ((item.Length == 0) ? "" : (":" + item)));
			}
			else
			{
				list2.Add(new HidDeviceGroup(item, vid, pid, list4));
			}
		}
		return new HidGrouping(list2, list3);
	}

	private static void AddPerPathGroups(List<HidCandidate> cols, string container, ushort vid, ushort pid, string name, List<HidDeviceGroup> groups, List<string> ambiguous)
	{
		List<HidCandidate> list = cols.Where((HidCandidate c) => c.UsagePage == 65417 && c.Usage == 204).OrderBy((HidCandidate c) => c.Path ?? "", StringComparer.OrdinalIgnoreCase).ThenBy((HidCandidate c) => c.Interface)
			.ToList();
		if (list.GroupBy((HidCandidate c) => c.Path ?? "", StringComparer.OrdinalIgnoreCase).Any((IGrouping<string, HidCandidate> g) => g.Count() > 1))
		{
			ambiguous.Add(name + ":duplicate-path" + ((container.Length == 0) ? "" : (":" + container)));
			return;
		}
		foreach (HidCandidate item in list)
		{
			groups.Add(new HidDeviceGroup(container, vid, pid, new HidCandidate[1] { item }));
		}
	}

	public static bool IsLampArray(in HidCandidate c)
	{
		if (c.UsagePage == 89)
		{
			return c.Usage == 1;
		}
		return false;
	}

	public static bool HasLampArraySibling(IReadOnlyList<HidCandidate> all, in HidCandidate board)
	{
		string text = NormalizeContainer(board.ContainerId);
		foreach (HidCandidate item in all)
		{
			HidCandidate c = item;
			if (c.Vid == board.Vid && c.Pid == board.Pid && IsLampArray(in c) && !string.Equals(c.Path, board.Path, StringComparison.OrdinalIgnoreCase))
			{
				string text2 = NormalizeContainer(c.ContainerId);
				if (text.Length <= 0 || text2.Length <= 0 || string.Equals(text2, text, StringComparison.Ordinal))
				{
					return true;
				}
			}
		}
		return false;
	}

	public static IReadOnlyList<string> LampArrayField(IReadOnlyList<HidCandidate> all, IEnumerable<HidCandidate> boards)
	{
		SortedSet<string> sortedSet = new SortedSet<string>(StringComparer.Ordinal);
		foreach (HidCandidate board2 in boards)
		{
			HidCandidate board = board2;
			if (HasLampArraySibling(all, in board))
			{
				sortedSet.Add(board.Vid.ToString("X4", CultureInfo.InvariantCulture) + ":" + board.Pid.ToString("X4", CultureInfo.InvariantCulture));
			}
		}
		return sortedSet.ToList();
	}

	public static bool IsOpenableUsage(ushort usagePage, ushort usage)
	{
		if (usagePage < 65280)
		{
			if (usagePage == 1)
			{
				return usage == 0;
			}
			return false;
		}
		return true;
	}

	public static bool OpenAllowed(in HidCandidate c, out string reason)
	{
		if (!TryParse(c.Path, out var ids))
		{
			reason = "path";
			return false;
		}
		if (ids.Vid != c.Vid || ids.Pid != c.Pid || ids.Interface != c.Interface)
		{
			reason = "ids";
			return false;
		}
		if (!IsAllowedDevice(c.Vid, c.Pid))
		{
			reason = "vid";
			return false;
		}
		bool flag = c.Vid == 13875;
		if (flag)
		{
			ushort pid = c.Pid;
			bool flag2 = ((pid == 8 || pid == 15 || pid == 31) ? true : false);
			flag = flag2;
		}
		bool flag3 = flag && c.Interface == -1 && c.UsagePage == 255 && c.Usage == 1 && c.InputLen == 64 && c.OutputLen == 64;
		if (!IsOpenableUsage(c.UsagePage, c.Usage) && !flag3)
		{
			reason = "usage";
			return false;
		}
		reason = "";
		return true;
	}

	public static bool SameIdentity(in HidCandidate c, ushort vid, ushort pid, ushort usagePage, ushort usage, int inputLen, int outputLen, int featureLen)
	{
		if (c.Vid == vid && c.Pid == pid && c.UsagePage == usagePage && c.Usage == usage && c.InputLen == inputLen && c.OutputLen == outputLen)
		{
			return c.FeatureLen == featureLen;
		}
		return false;
	}

	public static bool CapsLenUsable(int len)
	{
		if (len >= 1)
		{
			return len <= 1024;
		}
		return false;
	}

	public static bool LengthWithin(int len, int min)
	{
		if (len >= min)
		{
			return len <= 1024;
		}
		return false;
	}

	public static bool PadReport(ReadOnlySpan<byte> report, int capsLen, Span<byte> dst)
	{
		if (!CapsLenUsable(capsLen) || report.Length < 1 || report.Length > capsLen || dst.Length < capsLen)
		{
			return false;
		}
		dst.Slice(0, capsLen).Clear();
		report.CopyTo(dst);
		return true;
	}

	public static uint CtlCode(uint deviceType, uint function, uint method, uint access)
	{
		return (deviceType << 16) | (access << 14) | (function << 2) | method;
	}

	public static string IdKey(ushort vid, ushort pid)
	{
		return vid.ToString("x4", CultureInfo.InvariantCulture) + ":" + pid.ToString("x4", CultureInfo.InvariantCulture);
	}

	private static bool PathShapeOk(string? path)
	{
		if (string.IsNullOrEmpty(path) || path.Length > 512 || !path.StartsWith("\\\\?\\hid#", StringComparison.OrdinalIgnoreCase))
		{
			return false;
		}
		for (int i = "\\\\?\\hid#".Length; i < path.Length; i++)
		{
			char c = path[i];
			bool flag = (c >= 'a' && c <= 'z') || (c >= 'A' && c <= 'Z') || (c >= '0' && c <= '9');
			if (!flag)
			{
				bool flag2;
				switch (c)
				{
				case '#':
				case '&':
				case '-':
				case '.':
				case '_':
				case '{':
				case '}':
					flag2 = true;
					break;
				default:
					flag2 = false;
					break;
				}
				flag = flag2;
			}
			if (!flag)
			{
				return false;
			}
		}
		return true;
	}

	private static bool StartsWithIgnoreCase(string s, string prefix)
	{
		return s.StartsWith(prefix, StringComparison.OrdinalIgnoreCase);
	}

	private static bool TryHex(string token, int prefixLen, int digits, out int value)
	{
		value = -1;
		if (token.Length != prefixLen + digits)
		{
			return false;
		}
		int num = 0;
		for (int i = prefixLen; i < token.Length; i++)
		{
			int num2 = HexDigit(token[i]);
			if (num2 < 0)
			{
				return false;
			}
			num = (num << 4) | num2;
		}
		value = num;
		return true;
	}

	private static int HexDigit(char ch)
	{
		switch (ch)
		{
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
			return ch - 48;
		case 'a':
		case 'b':
		case 'c':
		case 'd':
		case 'e':
		case 'f':
			return ch - 97 + 10;
		case 'A':
		case 'B':
		case 'C':
		case 'D':
		case 'E':
		case 'F':
			return ch - 65 + 10;
		default:
			return -1;
		}
	}
}
