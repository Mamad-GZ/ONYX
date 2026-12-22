using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.Json;
using ONYX.App.Models;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services;

internal static class HudPalette
{
	public static readonly Color FpsMid = Color.FromArgb(255, 224, 138, 0);

	public static readonly Color FpsLow = Color.FromArgb(255, 232, 53, 44);

	public static readonly Color Alarm = Color.FromArgb(255, 255, 90, 82);

	public static readonly IReadOnlyList<HudPreset> Presets = new HudPreset[12]
	{
		new HudPreset(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ajU(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dXG(), Rgb(9, 9, 12), C(2080668), C(16777215, 0.72), C(16777215), C(16777215, 0.62), C(5170090), C(9232565), C(16762457), C(5170090), C(7843327), C(16762457), C(12032767)),
		new HudPreset(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dXg(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dXH(), Rgb(10, 10, 11), C(16777215), C(16777215, 0.64), C(16777215), C(16777215, 0.55), C(16053493), C(12105917), C(16762457), C(16053493), C(13948120), C(15000807), C(10592682)),
		new HudPreset(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dXh(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dXI(), Rgb(0, 0, 0), C(16777215), C(16777215), C(16770560), C(16777215, 0.9), C(16770560), C(16774042), C(16747069), C(16770560), C(4122879), C(16777215), C(16747248)),
		new HudPreset(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dXi(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dXJ(), Rgb(8, 9, 12), C(5682409), C(16777215, 0.74), C(16777215), C(16777215, 0.62), C(5682409), C(10934517), C(15113984), C(5682409), C(15113984), C(15787074), C(13400487)),
		new HudPreset(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bcn(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dXj(), Rgb(46, 52, 64), C(8962256), C(14212841, 0.78), C(15527924), C(14212841, 0.62), C(8962256), C(9419963), C(15453067), C(8962256), C(8495553), C(10731148), C(11833005)),
		new HudPreset(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ChS(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dXK(), Rgb(40, 42, 54), C(5307003), C(16316658, 0.74), C(16316658), C(16316658, 0.6), C(5307003), C(11140285), C(16758892), C(12424185), C(9169405), C(16742854), C(15858316)),
		new HudPreset(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Chs(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dXk(), Rgb(29, 32, 33), C(12106534), C(15457202, 0.76), C(16511431), C(15457202, 0.62), C(12106534), C(9355388), C(16678937), C(12106534), C(8627608), C(16432431), C(13862555)),
		new HudPreset(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gV(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gv(), Rgb(18, 9, 16), C(16751317), C(16769520, 0.74), C(16777215), C(16769520, 0.62), C(16751317), C(16765162), C(16762457), C(16748487), C(13214463), C(16766696), C(9425151)),
		new HudPreset(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dXL(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dXl(), Rgb(2, 10, 4), C(65345), C(11206590, 0.72), C(14221280), C(11206590, 0.6), C(65345), C(7995292), C(16767322), C(65345), C(6094725), C(11927494), C(1624410)),
		new HudPreset(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dXM(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GF(), Rgb(8, 6, 18), C(4063138), C(16777215, 0.78), C(16777215), C(16777215, 0.64), C(4063138), C(10747859), C(16769357), C(58879), C(16732120), C(16769357), C(10980351)),
		new HudPreset(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dXm(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dXN(), Rgb(16, 8, 18), C(16777215), C(16768724, 0.76), C(16777215), C(16768724, 0.62), C(16757596), C(16766632), C(16738908), C(16753228), C(16740255), C(13073919), C(8227839)),
		new HudPreset(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dXn(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dXO(), Rgb(14, 10, 6), C(16777215), C(16763010, 0.82), C(16777215), C(16763010, 0.72), C(16756736), C(16765562), C(16738908), C(16756736), C(16747069), C(16765562), C(16743074))
	};

	internal static readonly string[] ColorRoles = new string[17]
	{
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dwI(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bDh(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.SN(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dwY(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bDC(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bDc(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bDX(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bDx(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ji(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ChO(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cdg(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Sn(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bDD(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dwy(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oC(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dwZ(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bDs()
	}.Concat(new string[1] { _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bDr() }).Concat(new string[1] { _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.iy() }).ToArray();

	public static readonly IReadOnlyList<HudPreset> EditionPresets = new HudPreset[3]
	{
		new HudPreset(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BHo(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bcP(), Rgb(12, 10, 14), C(16775162), C(12828105), C(16118519), C(11182771), C(14409964), C(11450056), C(16761198), C(15251394), C(13358310), C(13748694), C(10861255))
		{
			UnitInk = C(12893644),
			RuleInk = C(13418708, 0.18),
			TrackInk = C(3156532),
			FrameInk = C(6312027),
			Edition = new HudEdition(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BHo(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bcP(), C(16721960), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dXp(), 8)
		},
		new HudPreset(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BHP(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.jO(), Rgb(12, 11, 10), C(16775406), C(13156793), C(16118508), C(11182744), C(15061698), C(11905953), C(16764791), C(16756083), C(14015459), C(12892839), C(10467273))
		{
			UnitInk = C(12564654),
			RuleInk = C(14075570, 0.19),
			TrackInk = C(3353894),
			FrameInk = C(6574918),
			Edition = new HudEdition(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BHP(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.jO(), C(16737280), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dXQ(), 16)
		},
		new HudPreset(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.La(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dXq(), Rgb(10, 13, 18), C(16054527), C(12371669), C(15660026), C(10332860), C(11913699), C(9676996), C(16761198), C(13687528), C(11846878), C(13094361), C(10730956))
		{
			UnitInk = C(11845841),
			RuleInk = C(12373994, 0.18),
			TrackInk = C(2700098),
			FrameInk = C(5069163),
			Edition = new HudEdition(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.La(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dXq(), C(14096672), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dXR(), 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dXr())
		}
	};

	internal static readonly string[] ColorPresetIds = new string[4]
	{
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fa(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BHo(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BHP(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.La()
	};

	public static readonly object[] WebList = ((IEnumerable<HudPreset>)Presets).Select((Func<HudPreset, object>)((HudPreset p) => new
	{
		id = p.Id,
		name = p.Name,
		bg = Hex(p.Bg),
		c = new string[4]
		{
			Hex(p.Gpu),
			Hex(p.Cpu),
			Hex(p.Mem),
			Hex(p.Net)
		}
	})).ToArray();

	public static HudPreset Default => Presets[0];

	public static HudPreset Custom { get; } = Default with
	{
		Id = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fa(),
		Name = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dXo(),
		FrameInk = C(3421758),
		Edition = new HudEdition(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fa(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dXP(), C(2080668), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bdA(), 0)
	};


	internal static object WebColorDefaults => ColorPresetIds.ToDictionary((string id) => id, ColorDefaults);

	internal static object WebColorPalettes => ColorPresetIds.Where(UiThemes.IsEdition).ToDictionary((string id) => id, ColorPalette);

	private static Color C(int rgb)
	{
		return Color.FromArgb(255, (rgb >> 16) & 0xFF, (rgb >> 8) & 0xFF, rgb & 0xFF);
	}

	private static Color C(int rgb, double alpha)
	{
		return Color.FromArgb((int)Math.Round(alpha * 255.0), C(rgb));
	}

	private static Color Rgb(int r, int g, int b)
	{
		return Color.FromArgb(255, r, g, b);
	}

	public static HudPreset For(string? id)
	{
		if (id == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fa())
		{
			return Custom;
		}
		foreach (HudPreset preset in Presets)
		{
			if (string.Equals(preset.Id, id, StringComparison.Ordinal))
			{
				return preset;
			}
		}
		foreach (HudPreset editionPreset in EditionPresets)
		{
			if (string.Equals(editionPreset.Id, id, StringComparison.Ordinal))
			{
				return editionPreset;
			}
		}
		return Default;
	}

	public static HudPreset ForEdition(string? id, string? edition)
	{
		edition = UiThemes.Normalize(edition);
		HudPreset hudPreset = For(id);
		if ((object)hudPreset.Edition != null && !string.Equals(hudPreset.Id, edition, StringComparison.Ordinal) && (!(hudPreset.Id == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fa()) || UiThemes.IsEdition(edition)))
		{
			return Default;
		}
		return hudPreset;
	}

	internal static Dictionary<string, string> ColorDefaults(string id)
	{
		HudPreset hudPreset = For(id);
		Dictionary<string, string> dictionary = new Dictionary<string, string>(StringComparer.Ordinal)
		{
			[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dwI()] = Hex(hudPreset.Edition?.Accent ?? hudPreset.FpsGood),
			[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bDh()] = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.HG(),
			[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.SN()] = Hex(hudPreset.FpsGood),
			[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dwY()] = Hex(hudPreset.Value),
			[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bDC()] = Hex(hudPreset.Value),
			[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bDc()] = Hex(hudPreset.Value),
			[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bDX()] = Hex(hudPreset.Value),
			[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bDx()] = Hex(hudPreset.Value),
			[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ji()] = Hex(hudPreset.Gpu),
			[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ChO()] = Hex(hudPreset.Cpu),
			[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cdg()] = Hex(hudPreset.Mem),
			[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Sn()] = Hex(hudPreset.Net),
			[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bDD()] = Hex(hudPreset.SparkGood),
			[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dwy()] = Hex(hudPreset.Label),
			[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oC()] = Hex(hudPreset.FrameInk ?? Color.FromArgb(41, 255, 255, 255)),
			[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dwZ()] = Hex(hudPreset.TrackInk ?? Color.FromArgb(33, 255, 255, 255)),
			[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bDs()] = Hex(hudPreset.Bg)
		};
		dictionary[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bDr()] = Hex(hudPreset.LogoDividerInk ?? hudPreset.RuleInk ?? Color.FromArgb(36, Color.White));
		dictionary[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.iy()] = Hex(hudPreset.StatusInk ?? Color.FromArgb(255, 224, 138, 0));
		return dictionary;
	}

	internal static string[] ColorPalette(string id)
	{
		if (!UiThemes.IsEdition(id) || !ColorPresetIds.Contains<string>(id, StringComparer.Ordinal))
		{
			return Array.Empty<string>();
		}
		HudPreset hudPreset = For(id);
		string[] first = ((id == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BHo()) ? new string[5]
		{
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bDN(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dwz(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dXA(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.HG(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dXa()
		} : ((!(id == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BHP())) ? new string[5]
		{
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dXE(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dXe(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dXF(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.HG(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dXf()
		} : new string[5]
		{
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dXB(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dXb(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dXC(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.HG(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dXc()
		}));
		return first.Concat(ColorDefaults(id).Values).Concat(new string[5]
		{
			Hex(hudPreset.Dim),
			Hex(hudPreset.UnitInk ?? hudPreset.Dim),
			Hex(hudPreset.SparkGood),
			Hex(hudPreset.SparkMid),
			Hex(hudPreset.SparkLow)
		}).Distinct<string>(StringComparer.Ordinal)
			.ToArray();
	}

	private static bool ParseHex(string? text, out Color color)
	{
		color = default(Color);
		if (text == null || text.Length != 7 || text[0] != '#' || !int.TryParse(text.AsSpan(1), NumberStyles.AllowHexSpecifier, CultureInfo.InvariantCulture, out var result))
		{
			return false;
		}
		color = C(result);
		return true;
	}

	internal static Dictionary<string, string> NormalizeColors(string id, IEnumerable<KeyValuePair<string, string>>? values)
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>(StringComparer.Ordinal);
		if (!ColorPresetIds.Contains<string>(id, StringComparer.Ordinal) || values == null)
		{
			return dictionary;
		}
		string[] source = ColorPalette(id);
		foreach (KeyValuePair<string, string> item in values.Take(ColorRoles.Length + 1))
		{
			if (ColorRoles.Contains<string>(item.Key, StringComparer.Ordinal) && ParseHex(item.Value, out var color) && (id == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fa() || source.Contains<string>(Hex(color), StringComparer.Ordinal)))
			{
				dictionary[item.Key] = Hex(color);
			}
		}
		return dictionary;
	}

	internal static bool TryReadColors(string id, JsonElement value, out Dictionary<string, string> colors)
	{
		colors = new Dictionary<string, string>(StringComparer.Ordinal);
		if (!ColorPresetIds.Contains<string>(id, StringComparer.Ordinal) || value.ValueKind != JsonValueKind.Object)
		{
			return false;
		}
		JsonProperty[] array = value.EnumerateObject().ToArray();
		if (array.Length > ColorRoles.Length || array.Any((JsonProperty p) => p.Value.ValueKind != JsonValueKind.String))
		{
			return false;
		}
		if (array.Select((JsonProperty p) => p.Name).Distinct<string>(StringComparer.Ordinal).Count() != array.Length)
		{
			return false;
		}
		Dictionary<string, string> dictionary = array.ToDictionary<JsonProperty, string, string>((JsonProperty p) => p.Name, (JsonProperty p) => p.Value.GetString() ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), StringComparer.Ordinal);
		colors = NormalizeColors(id, dictionary);
		return colors.Count == dictionary.Count;
	}

	internal static bool SanitizeColors(AgentSettings settings)
	{
		string text = JsonSerializer.Serialize(settings.OverlayColors);
		settings.OverlayColors = ColorPresetIds.ToDictionary((string id) => id, (string id) => NormalizeColors(id, (settings.OverlayColors != null && settings.OverlayColors.TryGetValue(id, out var value)) ? value : null));
		return text != JsonSerializer.Serialize(settings.OverlayColors);
	}

	internal static HudPreset Resolve(AgentSettings settings)
	{
		HudPreset hudPreset = ForEdition(settings.OverlayPreset, settings.UiTheme);
		Dictionary<string, string> value;
		return WithColors(hudPreset, (settings.OverlayColors != null && settings.OverlayColors.TryGetValue(hudPreset.Id, out value)) ? value : null);
	}

	internal static HudPreset WithColors(HudPreset p, IEnumerable<KeyValuePair<string, string>>? values)
	{
		if ((object)p.Edition == null)
		{
			return p;
		}
		Dictionary<string, string> colors = NormalizeColors(p.Id, values);
		if (colors.Count == 0)
		{
			return p;
		}
		Color? color = Get(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oC());
		Color? color2 = Get(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dwy());
		Color? color3 = Get(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bDD());
		Color color4 = p.LogoDividerInk ?? p.RuleInk ?? Color.FromArgb(36, Color.White);
		HudPreset obj = p with
		{
			Edition = p.Edition with
			{
				Accent = (Get(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dwI()) ?? p.Edition.Accent)
			},
			LogoInk = Get(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bDh()),
			StatusInk = (Get(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.iy()) ?? p.StatusInk),
			FpsGood = (Get(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.SN()) ?? p.FpsGood),
			FpsInk = Get(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.SN()),
			Value = (Get(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dwY()) ?? p.Value),
			SessionInk = (Get(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dwY()) ?? p.Dim),
			GpuValue = (Get(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bDC()) ?? p.Value),
			CpuValue = (Get(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bDc()) ?? p.Value),
			MemValue = (Get(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bDX()) ?? p.Value),
			NetValue = (Get(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bDx()) ?? p.Value),
			Gpu = (Get(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ji()) ?? p.Gpu),
			Cpu = (Get(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ChO()) ?? p.Cpu),
			Mem = (Get(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cdg()) ?? p.Mem),
			Net = (Get(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Sn()) ?? p.Net),
			SparkGood = (color3 ?? p.SparkGood),
			SparkMid = (color3 ?? p.SparkMid),
			SparkLow = (color3 ?? p.SparkLow),
			Label = (color2 ?? p.Label),
			Dim = (color2 ?? p.Dim),
			UnitInk = (color2 ?? p.UnitInk),
			FrameInk = (color ?? p.FrameInk)
		};
		Color? logoDividerInk;
		Color? color5 = Get(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bDr());
		logoDividerInk = ((!color5.HasValue) ? color4 : Color.FromArgb(baseColor: color5.GetValueOrDefault(), alpha: color4.A));
		obj.LogoDividerInk = logoDividerInk;
		obj.RuleInk = ((!color.HasValue) ? p.RuleInk : new Color?(Color.FromArgb(baseColor: color.GetValueOrDefault(), alpha: (p.RuleInk ?? Color.FromArgb(36, 255, 255, 255)).A)));
		obj.TrackInk = Get(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dwZ()) ?? p.TrackInk;
		return obj with
		{
			Bg = (Get(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bDs()) ?? p.Bg)
		};
		Color? Get(string role)
		{
			if (!colors.TryGetValue(role, out var value) || !ParseHex(value, out var color6))
			{
				return null;
			}
			return color6;
		}
	}

	private static string Hex(Color c)
	{
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 3);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fH());
		defaultInterpolatedStringHandler.AppendFormatted(c.R, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ER());
		defaultInterpolatedStringHandler.AppendFormatted(c.G, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ER());
		defaultInterpolatedStringHandler.AppendFormatted(c.B, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ER());
		return defaultInterpolatedStringHandler.ToStringAndClear();
	}

	public static object[] WebListForEdition(string? edition)
	{
		string edition2 = edition;
		edition2 = UiThemes.Normalize(edition2);
		HudPreset hudPreset = EditionPresets.FirstOrDefault((HudPreset p) => string.Equals(p.Id, edition2, StringComparison.Ordinal));
		if ((object)hudPreset == null)
		{
			hudPreset = Custom;
		}
		return WebList.Concat(new object[1]
		{
			new
			{
				id = hudPreset.Id,
				name = hudPreset.Name,
				bg = Hex(hudPreset.Bg),
				c = new string[4]
				{
					Hex(hudPreset.Gpu),
					Hex(hudPreset.Cpu),
					Hex(hudPreset.Mem),
					Hex(hudPreset.Net)
				}
			}
		}).ToArray();
	}
}
