using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.Rgb;

public static class RgbCustom
{
	public const int Max = 12;

	public const int NameMax = 24;

	private static readonly (string M, string Dirs, FxDir D0, string? Grad, PremStyle Def)[] Legacy = new(string, string, FxDir, string, PremStyle)[9]
	{
		(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.IM(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fX(), FxDir.R, null, PremStyle.Star),
		(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Im(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fX(), FxDir.R, null, PremStyle.Star),
		(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.IN(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fX(), FxDir.R, null, PremStyle.Star),
		(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gl(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Go(), FxDir.R, null, PremStyle.Star),
		(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GT(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gs(), FxDir.U, null, PremStyle.Star),
		(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gL(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fX(), FxDir.D, null, PremStyle.Star),
		(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gq(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), FxDir.None, null, PremStyle.Star),
		(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.In(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Go(), FxDir.R, null, PremStyle.Star),
		(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.HP(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), FxDir.None, null, PremStyle.Star)
	};

	public const string Music = "music";

	public const string MsiWave = "msi-wave";

	private static readonly (string M, string Dirs, FxDir D0, string? Grad, PremStyle Def)[] Table = RgbCatalog.Premium.Select((PremiumDef p) => (Motion: p.Motion, Dirs: p.Dirs, DefaultDir: p.DefaultDir, GradMotion: p.GradMotion, DefaultStyle: p.DefaultStyle)).Append((_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.HV(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), FxDir.None, null, PremStyle.Star)).Append((_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Il(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Go(), FxDir.R, null, PremStyle.Star))
		.Concat(Legacy)
		.ToArray();

	public static IReadOnlyList<string> Motions { get; } = Array.AsReadOnly(Table.Select(((string M, string Dirs, FxDir D0, string Grad, PremStyle Def) x) => x.M).ToArray());


	public static bool IsId(string? id)
	{
		bool flag = id == null;
		if (!flag)
		{
			int length = id.Length;
			flag = ((length < 3 || length > 4) ? true : false);
		}
		bool flag2 = flag || !id.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.IL(), StringComparison.Ordinal);
		if (!flag2)
		{
			char c = id[2];
			flag2 = ((c < '1' || c > '9') ? true : false);
		}
		if (flag2)
		{
			return false;
		}
		if (id.Length != 3)
		{
			char c2 = id[3];
			if (c2 >= '0')
			{
				return c2 <= '9';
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
		RgbMineDto d2 = d;
		bool flag = d2 == null || !IsId(d2.Id) || !NameOk(d2.Name) || d2.Pal == null;
		if (!flag)
		{
			int count = d2.Pal.Count;
			flag = ((count < 2 || count > 4) ? true : false);
		}
		if (flag)
		{
			return null;
		}
		int num = Array.FindIndex(Table, ((string M, string Dirs, FxDir D0, string Grad, PremStyle Def) x) => x.M == d2.Motion);
		if (num < 0)
		{
			return null;
		}
		string[] array = new string[d2.Pal.Count];
		for (int i = 0; i < array.Length; i++)
		{
			if (!Rgb8.TryParseHex(d2.Pal[i], out var c))
			{
				return null;
			}
			array[i] = c.ToHex();
		}
		Dictionary<RgbGroup, bool> dictionary = new Dictionary<RgbGroup, bool>();
		if (d2.Devs != null)
		{
			if (d2.Devs.Count > 4)
			{
				return null;
			}
			foreach (KeyValuePair<string, bool> dev in d2.Devs)
			{
				if (!RgbWireNames.TryGroup(dev.Key, out var g))
				{
					return null;
				}
				dictionary[g] = dev.Value;
			}
		}
		(string, string, FxDir, string, PremStyle) tuple = Table[num];
		if (tuple.Item1 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Il())
		{
			dictionary[RgbGroup.Mb] = false;
			dictionary[RgbGroup.Ram] = false;
			dictionary[RgbGroup.Gpu] = false;
		}
		Dictionary<RgbGroup, RgbBand> dictionary2 = new Dictionary<RgbGroup, RgbBand>();
		Dictionary<string, string> bands = d2.Bands;
		if (bands != null && bands.Count > 0)
		{
			if (tuple.Item1 != _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.HV() || d2.Bands.Count > 4)
			{
				return null;
			}
			foreach (KeyValuePair<string, string> band in d2.Bands)
			{
				if (!RgbWireNames.TryGroup(band.Key, out var g2) || !RgbWireNames.TryBand(band.Value, out var b))
				{
					return null;
				}
				dictionary2[g2] = b;
			}
		}
		List<string> list = array.ToList();
		while (tuple.Item1 != _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.HV() && tuple.Item1 != _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Il() && list.Count < 4)
		{
			list.Add(list[list.Count % array.Length]);
		}
		return new RgbCustomFx(new PremiumDef(d2.Id, d2.Name, tuple.Item1, list.ToArray(), tuple.Item2, tuple.Item3, Fresh: false, tuple.Item4, tuple.Item5), array, new ReadOnlyDictionary<RgbGroup, bool>(dictionary), new ReadOnlyDictionary<RgbGroup, RgbBand>(dictionary2));
	}
}
