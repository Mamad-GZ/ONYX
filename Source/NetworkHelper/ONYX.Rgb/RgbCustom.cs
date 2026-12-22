using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;

namespace ONYX.Rgb;

public static class RgbCustom
{
	public const int Max = 12;

	public const int NameMax = 24;

	private static readonly (string M, string Dirs, FxDir D0, string? Grad, PremStyle Def)[] Legacy = new (string, string, FxDir, string, PremStyle)[9]
	{
		("flow", "lrud", FxDir.R, null, PremStyle.Star),
		("soft", "lrud", FxDir.R, null, PremStyle.Star),
		("ripple", "lrud", FxDir.R, null, PremStyle.Star),
		("aurora", "lr", FxDir.R, null, PremStyle.Star),
		("fire", "ud", FxDir.U, null, PremStyle.Star),
		("chase", "lrud", FxDir.D, null, PremStyle.Star),
		("beat", "", FxDir.None, null, PremStyle.Star),
		("vortex", "lr", FxDir.R, null, PremStyle.Star),
		("bloom", "", FxDir.None, null, PremStyle.Star)
	};

	public const string Music = "music";

	public const string MsiWave = "msi-wave";

	private static readonly (string M, string Dirs, FxDir D0, string? Grad, PremStyle Def)[] Table = RgbCatalog.Premium.Select((PremiumDef p) => (Motion: p.Motion, Dirs: p.Dirs, DefaultDir: p.DefaultDir, GradMotion: p.GradMotion, DefaultStyle: p.DefaultStyle)).Append(("music", "", FxDir.None, null, PremStyle.Star)).Append(("msi-wave", "lr", FxDir.R, null, PremStyle.Star))
		.Concat(Legacy)
		.ToArray();

	public static IReadOnlyList<string> Motions { get; } = Array.AsReadOnly(Table.Select(((string M, string Dirs, FxDir D0, string Grad, PremStyle Def) x) => x.M).ToArray());

	public static bool IsId(string? id)
	{
		bool flag = id == null;
		if (!flag)
		{
			int length = id.Length;
			bool flag2 = ((length < 3 || length > 4) ? true : false);
			flag = flag2;
		}
		bool flag3 = flag || !id.StartsWith("my", StringComparison.Ordinal);
		if (!flag3)
		{
			char c = id[2];
			bool flag2 = ((c < '1' || c > '9') ? true : false);
			flag3 = flag2;
		}
		if (flag3)
		{
			return false;
		}
		if (id.Length != 3)
		{
			char c = id[3];
			if (c >= '0')
			{
				return c <= '9';
			}
			return false;
		}
		return true;
	}

	public static bool NameOk(string? n)
	{
		if (n == null || n.Length == 0 || n.Length > 24 || n.Trim().Length != n.Length)
		{
			return false;
		}
		foreach (char c in n)
		{
			bool flag = char.IsControl(c);
			if (!flag)
			{
				bool flag2;
				switch (c)
				{
				case '\u200e':
				case '\u200f':
				case '\u202a':
				case '\u202b':
				case '\u202c':
				case '\u202d':
				case '\u202e':
				case '\u2066':
				case '\u2067':
				case '\u2068':
				case '\u2069':
					flag2 = true;
					break;
				default:
					flag2 = false;
					break;
				}
				flag = flag2;
			}
			if (flag)
			{
				return false;
			}
		}
		return true;
	}

	public static RgbCustomFx? Build(RgbMineDto? d)
	{
		bool flag = d == null || !IsId(d.Id) || !NameOk(d.Name) || d.Pal == null;
		if (!flag)
		{
			int count = d.Pal.Count;
			bool flag2 = ((count < 2 || count > 4) ? true : false);
			flag = flag2;
		}
		if (flag)
		{
			return null;
		}
		int num = Array.FindIndex(Table, ((string M, string Dirs, FxDir D0, string Grad, PremStyle Def) x) => x.M == d.Motion);
		if (num < 0)
		{
			return null;
		}
		string[] array = new string[d.Pal.Count];
		for (int num2 = 0; num2 < array.Length; num2++)
		{
			if (!Rgb8.TryParseHex(d.Pal[num2], out var c))
			{
				return null;
			}
			array[num2] = c.ToHex();
		}
		Dictionary<RgbGroup, bool> dictionary = new Dictionary<RgbGroup, bool>();
		if (d.Devs != null)
		{
			if (d.Devs.Count > 4)
			{
				return null;
			}
			foreach (KeyValuePair<string, bool> dev in d.Devs)
			{
				if (!RgbWireNames.TryGroup(dev.Key, out var g))
				{
					return null;
				}
				dictionary[g] = dev.Value;
			}
		}
		(string, string, FxDir, string, PremStyle) tuple = Table[num];
		if (tuple.Item1 == "msi-wave")
		{
			dictionary[RgbGroup.Mb] = false;
			dictionary[RgbGroup.Ram] = false;
			dictionary[RgbGroup.Gpu] = false;
		}
		Dictionary<RgbGroup, RgbBand> dictionary2 = new Dictionary<RgbGroup, RgbBand>();
		Dictionary<string, string> bands = d.Bands;
		if (bands != null && bands.Count > 0)
		{
			if (tuple.Item1 != "music" || d.Bands.Count > 4)
			{
				return null;
			}
			foreach (KeyValuePair<string, string> band in d.Bands)
			{
				if (!RgbWireNames.TryGroup(band.Key, out var g2) || !RgbWireNames.TryBand(band.Value, out var b))
				{
					return null;
				}
				dictionary2[g2] = b;
			}
		}
		List<string> list = array.ToList();
		while (tuple.Item1 != "music" && tuple.Item1 != "msi-wave" && list.Count < 4)
		{
			list.Add(list[list.Count % array.Length]);
		}
		return new RgbCustomFx(new PremiumDef(d.Id, d.Name, tuple.Item1, list.ToArray(), tuple.Item2, tuple.Item3, Fresh: false, tuple.Item4, tuple.Item5), array, new ReadOnlyDictionary<RgbGroup, bool>(dictionary), new ReadOnlyDictionary<RgbGroup, RgbBand>(dictionary2));
	}
}
