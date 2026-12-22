using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Text.Json;

namespace ONYX.Rgb;

public static class RgbSceneValidator
{
	public const int MaxWebJsonBytes = 8192;

	private static readonly string[] LookKeys = new string[5] { "all", "mb", "argb", "ram", "gpu" };

	private static readonly string[] GroupKeys = new string[4] { "mb", "argb", "ram", "gpu" };

	private static readonly string[] WebTopKeys = new string[2] { "rev", "scene" };

	private static readonly string[] WebSceneKeys = new string[12]
	{
		"on", "sleep_off", "system_power", "looks", "dev_on", "prem", "smooth", "argb_leds", "argb_segments", "dev_opt",
		"mine", "power_fx"
	};

	private static readonly string[] WebSegmentKeys = new string[4] { "offset", "count", "order", "reverse" };

	private static readonly string[] WebMineKeys = new string[6] { "id", "name", "m", "pal", "devs", "bands" };

	private static readonly string[] WebLookKeys = new string[5] { "fx", "color", "bright", "speed", "rainbow" };

	private static readonly string[] WebPremKeys = new string[3] { "active", "bright", "cfg" };

	private static readonly string[] WebCfgKeys = new string[3] { "speed", "dir", "style" };

	private static readonly JsonSerializerOptions WebJson = new JsonSerializerOptions
	{
		PropertyNameCaseInsensitive = false
	};

	public static bool TryParse(RgbSceneDto? dto, DateTime utcNow, out RgbScene scene, out string reason)
	{
		scene = RgbScene.Default;
		reason = "";
		if (dto == null)
		{
			reason = "null";
			return false;
		}
		if (dto.V != 1)
		{
			reason = "version";
			return false;
		}
		if (dto.Rev < 0)
		{
			reason = "bad_range";
			return false;
		}
		if (dto.Looks == null || dto.Looks.Count == 0)
		{
			reason = "looks_missing_all";
			return false;
		}
		if (dto.Looks.Count > LookKeys.Length)
		{
			reason = "too_many";
			return false;
		}
		Dictionary<string, RgbLook> dictionary = new Dictionary<string, RgbLook>(StringComparer.Ordinal);
		foreach (KeyValuePair<string, RgbLookDto> look2 in dto.Looks)
		{
			if (Array.IndexOf(LookKeys, look2.Key) < 0)
			{
				reason = "bad_key";
				return false;
			}
		}
		if (!dto.Looks.ContainsKey("all"))
		{
			reason = "looks_missing_all";
			return false;
		}
		foreach (KeyValuePair<string, RgbLookDto> look3 in dto.Looks)
		{
			if (!TryLook(look3.Value, out RgbLook look, out reason))
			{
				return false;
			}
			dictionary[look3.Key] = look;
		}
		Dictionary<RgbGroup, bool> dictionary2 = new Dictionary<RgbGroup, bool>();
		if (dto.DevOn != null)
		{
			if (dto.DevOn.Count > GroupKeys.Length)
			{
				reason = "too_many";
				return false;
			}
			foreach (KeyValuePair<string, bool> item in dto.DevOn)
			{
				if (!RgbWireNames.TryGroup(item.Key, out var g))
				{
					reason = "bad_key";
					return false;
				}
				dictionary2[g] = item.Value;
			}
		}
		List<RgbCustomFx> mine = new List<RgbCustomFx>();
		List<RgbMineDto> mine2 = dto.Mine;
		if (mine2 != null && mine2.Count > 0)
		{
			if (mine2.Count > 12)
			{
				reason = "too_many";
				return false;
			}
			foreach (RgbMineDto item2 in mine2)
			{
				RgbCustomFx fx = RgbCustom.Build(item2);
				if (fx == null || mine.Any((RgbCustomFx x) => x.Id == fx.Id))
				{
					reason = "bad_mine";
					return false;
				}
				mine.Add(fx);
			}
		}
		string text = null;
		int num = RgbScene.Default.PremBright;
		Dictionary<string, RgbPremCfg> dictionary3 = new Dictionary<string, RgbPremCfg>(StringComparer.Ordinal);
		if (dto.Prem != null)
		{
			if (dto.Prem.Active != null && (object)DefOf(dto.Prem.Active) == null)
			{
				reason = "bad_prem_id";
				return false;
			}
			text = dto.Prem.Active;
			if (dto.Prem.Bright < 0 || dto.Prem.Bright > 100)
			{
				reason = "bad_range";
				return false;
			}
			num = dto.Prem.Bright;
			if (dto.Prem.Cfg != null)
			{
				if (dto.Prem.Cfg.Count > RgbCatalog.Premium.Count + 12)
				{
					reason = "too_many";
					return false;
				}
				foreach (KeyValuePair<string, RgbPremCfgDto> item3 in dto.Prem.Cfg)
				{
					PremiumDef premiumDef = DefOf(item3.Key);
					if ((object)premiumDef == null)
					{
						reason = "bad_prem_id";
						return false;
					}
					if (item3.Value == null || item3.Value.Speed < 0 || item3.Value.Speed > 100)
					{
						reason = "bad_range";
						return false;
					}
					if (!RgbWireNames.TryDir(item3.Value.Dir, out var d))
					{
						reason = "bad_dir";
						return false;
					}
					if (!RgbCatalog.DirAllowed(premiumDef, d))
					{
						if (d != FxDir.None || !RgbCatalog.GainedDirs.Contains(premiumDef.Id))
						{
							reason = "bad_dir";
							return false;
						}
						d = premiumDef.DefaultDir;
					}
					if (!RgbWireNames.TryStyle(item3.Value.Style, out var st) || (st != PremStyle.Default && !premiumDef.HasStyle))
					{
						reason = "bad_style";
						return false;
					}
					dictionary3[item3.Key] = new RgbPremCfg(item3.Value.Speed, d, st);
				}
			}
		}
		if (dto.PremUntilUnix < 0)
		{
			reason = "bad_range";
			return false;
		}
		if (dto.PremUntilUnix != 0L)
		{
			long num2 = new DateTimeOffset(DateTime.SpecifyKind(utcNow, DateTimeKind.Utc)).AddDays(8.0).ToUnixTimeSeconds();
			if (dto.PremUntilUnix > num2)
			{
				reason = "lease_too_far";
				return false;
			}
		}
		IReadOnlyDictionary<string, int> readOnlyDictionary = RgbScene.NoLeds;
		Dictionary<string, int> argbLeds = dto.ArgbLeds;
		if (argbLeds != null && argbLeds.Count > 0)
		{
			if (argbLeds.Count > 32)
			{
				reason = "bad_leds";
				return false;
			}
			Dictionary<string, int> dictionary4 = new Dictionary<string, int>(StringComparer.Ordinal);
			foreach (KeyValuePair<string, int> item4 in argbLeds)
			{
				if (!ArgbKeyOk(item4.Key) || item4.Value < 1 || item4.Value > 300)
				{
					reason = "bad_leds";
					return false;
				}
				dictionary4[item4.Key] = item4.Value;
			}
			readOnlyDictionary = new ReadOnlyDictionary<string, int>(dictionary4);
		}
		IReadOnlyDictionary<string, IReadOnlyList<RgbArgbSegment>> argbSegments = RgbTopology.Empty;
		Dictionary<string, List<RgbArgbSegmentDto>> argbSegments2 = dto.ArgbSegments;
		if (argbSegments2 != null && argbSegments2.Count > 0)
		{
			Dictionary<string, IReadOnlyList<RgbArgbSegment>> dictionary5 = new Dictionary<string, IReadOnlyList<RgbArgbSegment>>(StringComparer.Ordinal);
			int num3 = 0;
			if (argbSegments2.Count > 32)
			{
				reason = "bad_segments";
				return false;
			}
			foreach (KeyValuePair<string, List<RgbArgbSegmentDto>> item5 in argbSegments2)
			{
				int leds = (readOnlyDictionary.TryGetValue(item5.Key, out var value) ? value : 300);
				if (!ArgbKeyOk(item5.Key) || !RgbTopology.TryRead(item5.Value, leds, out IReadOnlyList<RgbArgbSegment> segments) || (num3 += segments.Count) > 64)
				{
					reason = "bad_segments";
					return false;
				}
				dictionary5[item5.Key] = segments;
			}
			argbSegments = new ReadOnlyDictionary<string, IReadOnlyList<RgbArgbSegment>>(dictionary5);
		}
		IReadOnlyDictionary<string, string> readOnlyDictionary2 = RgbScene.NoOpt;
		Dictionary<string, string> devOpt = dto.DevOpt;
		if (devOpt != null && devOpt.Count > 0)
		{
			if (devOpt.Count > 32)
			{
				reason = "bad_opt";
				return false;
			}
			Dictionary<string, string> dictionary6 = new Dictionary<string, string>(StringComparer.Ordinal);
			foreach (KeyValuePair<string, string> item6 in devOpt)
			{
				if (!DevOptOk(item6.Key, item6.Value))
				{
					reason = "bad_opt";
					return false;
				}
				dictionary6[item6.Key] = item6.Value;
			}
			readOnlyDictionary2 = new ReadOnlyDictionary<string, string>(dictionary6);
		}
		RgbPowerFx p = RgbPowerFx.Ignite;
		if (dto.PowerFx != null && !RgbWireNames.TryPower(dto.PowerFx, out p))
		{
			reason = "bad_power";
			return false;
		}
		long rev = dto.Rev;
		bool flag = dto.On;
		bool sleepOff = dto.SleepOff;
		ReadOnlyDictionary<string, RgbLook> looks = new ReadOnlyDictionary<string, RgbLook>(dictionary);
		ReadOnlyDictionary<RgbGroup, bool> devOn = new ReadOnlyDictionary<RgbGroup, bool>(dictionary2);
		string premActive = text;
		int premBright = num;
		ReadOnlyDictionary<string, RgbPremCfg> premCfg = new ReadOnlyDictionary<string, RgbPremCfg>(dictionary3);
		long premUntilUnix = dto.PremUntilUnix;
		bool smooth = dto.Smooth ?? true;
		IReadOnlyDictionary<string, int> argbLeds2 = readOnlyDictionary;
		IReadOnlyDictionary<string, string> devOpt2 = readOnlyDictionary2;
		IReadOnlyList<RgbCustomFx> mine3;
		if (mine.Count != 0)
		{
			IReadOnlyList<RgbCustomFx> readOnlyList = mine.AsReadOnly();
			mine3 = readOnlyList;
		}
		else
		{
			mine3 = RgbScene.NoMine;
		}
		scene = new RgbScene(rev, flag, sleepOff, looks, devOn, premActive, premBright, premCfg, premUntilUnix, smooth, argbLeds2, devOpt2, mine3, p, null, argbSegments, dto.SystemPower);
		return true;
		PremiumDef? DefOf(string? id)
		{
			object obj;
			if (id != null)
			{
				obj = RgbCatalog.ById(id);
				if (obj == null)
				{
					return mine.FirstOrDefault((RgbCustomFx x) => x.Id == id)?.Def;
				}
			}
			else
			{
				obj = null;
			}
			return (PremiumDef?)obj;
		}
	}

	public static bool TryParseWeb(JsonElement value, out long webRev, out RgbScene scene, out string reason)
	{
		webRev = 0L;
		scene = RgbScene.Default;
		reason = "";
		try
		{
			if (value.ValueKind != JsonValueKind.Object)
			{
				reason = "null";
				return false;
			}
			if (Encoding.UTF8.GetByteCount(value.GetRawText()) > 8192)
			{
				reason = "too_big";
				return false;
			}
			if (!KeysIn(value, WebTopKeys))
			{
				reason = "bad_key";
				return false;
			}
			if (!value.TryGetProperty("rev", out var value2) || value2.ValueKind != JsonValueKind.Number || !value2.TryGetInt64(out webRev) || webRev < 0)
			{
				webRev = 0L;
				reason = "bad_range";
				return false;
			}
			if (!value.TryGetProperty("scene", out var value3) || value3.ValueKind != JsonValueKind.Object)
			{
				reason = "null";
				return false;
			}
			if (!KeysIn(value3, WebSceneKeys) || !NestedKeysOk(value3))
			{
				reason = "bad_key";
				return false;
			}
			RgbSceneDto rgbSceneDto;
			try
			{
				rgbSceneDto = JsonSerializer.Deserialize<RgbSceneDto>(value3.GetRawText(), WebJson);
			}
			catch (JsonException)
			{
				reason = "bad_range";
				return false;
			}
			if (rgbSceneDto == null)
			{
				reason = "null";
				return false;
			}
			rgbSceneDto.V = 1;
			rgbSceneDto.Rev = 0L;
			rgbSceneDto.PremUntilUnix = 0L;
			return TryParse(rgbSceneDto, DateTime.UnixEpoch, out scene, out reason);
		}
		catch (InvalidOperationException)
		{
			reason = "bad_range";
			return false;
		}
	}

	private static bool TryLook(RgbLookDto? l, out RgbLook look, out string reason)
	{
		look = RgbScene.Default.Looks["all"];
		reason = "";
		if (l == null || !RgbWireNames.TryFx(l.Fx, out var fx))
		{
			reason = "bad_fx";
			return false;
		}
		if (!Rgb8.TryParseHex(l.Color, out var c))
		{
			reason = "bad_color";
			return false;
		}
		if (l.Bright < 0 || l.Bright > 100 || l.Speed < 0 || l.Speed > 100)
		{
			reason = "bad_range";
			return false;
		}
		look = new RgbLook(fx, c, l.Bright, l.Speed, l.Rainbow);
		return true;
	}

	private static bool KeysIn(JsonElement obj, string[] allowed)
	{
		foreach (JsonProperty item in obj.EnumerateObject())
		{
			if (Array.IndexOf(allowed, item.Name) < 0)
			{
				return false;
			}
		}
		return true;
	}

	private static bool DevOptOk(string? k, string? v)
	{
		if (string.IsNullOrEmpty(k) || k.Length > 40 || v == null)
		{
			return false;
		}
		int num = k.IndexOf('|');
		if (num <= 0 || num != k.LastIndexOf('|'))
		{
			return false;
		}
		for (int i = 0; i < num; i++)
		{
			bool flag;
			switch (k[i])
			{
			case '-':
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
			case ':':
			case 'a':
			case 'b':
			case 'c':
			case 'd':
			case 'e':
			case 'f':
			case 'g':
			case 'h':
			case 'i':
			case 'j':
			case 'k':
			case 'l':
			case 'm':
			case 'n':
			case 'o':
			case 'p':
			case 'q':
			case 'r':
			case 's':
			case 't':
			case 'u':
			case 'v':
			case 'w':
			case 'x':
			case 'y':
			case 'z':
				flag = true;
				break;
			default:
				flag = false;
				break;
			}
			if (!flag)
			{
				return false;
			}
		}
		string text = k;
		int num2 = num + 1;
		string text2 = text.Substring(num2, text.Length - num2);
		if (k.StartsWith("strimer|", StringComparison.Ordinal))
		{
			switch (text2)
			{
			case "pattern":
				return StrimerEffects.IsPattern(v);
			case "direction":
				return (v == "left" || v == "right") ? true : false;
			case "speed":
			case "brightness":
			{
				int result2;
				return v.Length <= 3 && v.All(char.IsAsciiDigit) && int.TryParse(v, out result2) && result2 >= 0 && result2 <= 100;
			}
			case "legacy":
				return ArgbKeyOk(v);
			case "gpu":
			{
				bool result;
				switch (v)
				{
				case "0":
				case "4":
				case "6":
					result = true;
					break;
				default:
					result = false;
					break;
				}
				return result;
			}
			default:
				return false;
			}
		}
		if (text2 == "seg")
		{
			switch (v)
			{
			case "core":
			case "lines":
			case "all":
				return true;
			default:
				return false;
			}
		}
		if (text2 == "msi-native")
		{
			if (v == "scene" || v == "meteor")
			{
				return true;
			}
			return false;
		}
		if (text2.StartsWith("z:", StringComparison.Ordinal))
		{
			text = text2;
			num2 = "z:".Length;
			string text3 = text.Substring(num2, text.Length - num2);
			num2 = text3.Length;
			if ((num2 < 1 || num2 > 8) ? true : false)
			{
				return false;
			}
			text = text3;
			for (num2 = 0; num2 < text.Length; num2++)
			{
				bool flag;
				switch (text[num2])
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
				case 'a':
				case 'b':
				case 'c':
				case 'd':
				case 'e':
				case 'f':
				case 'g':
				case 'h':
				case 'i':
				case 'j':
				case 'k':
				case 'l':
				case 'm':
				case 'n':
				case 'o':
				case 'p':
				case 'q':
				case 'r':
				case 's':
				case 't':
				case 'u':
				case 'v':
				case 'w':
				case 'x':
				case 'y':
				case 'z':
					flag = true;
					break;
				default:
					flag = false;
					break;
				}
				if (!flag)
				{
					return false;
				}
			}
			if (v == "off" || v == "on")
			{
				return true;
			}
			return false;
		}
		return false;
	}

	private static bool ArgbKeyOk(string? k)
	{
		if (string.IsNullOrEmpty(k) || k.Length > 40)
		{
			return false;
		}
		int num = k.LastIndexOf('#');
		if (num <= 0 || num == k.Length - 1 || k.Length - num - 1 > 2)
		{
			return false;
		}
		for (int i = 0; i < num; i++)
		{
			bool flag;
			switch (k[i])
			{
			case '-':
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
			case ':':
			case 'a':
			case 'b':
			case 'c':
			case 'd':
			case 'e':
			case 'f':
			case 'g':
			case 'h':
			case 'i':
			case 'j':
			case 'k':
			case 'l':
			case 'm':
			case 'n':
			case 'o':
			case 'p':
			case 'q':
			case 'r':
			case 's':
			case 't':
			case 'u':
			case 'v':
			case 'w':
			case 'x':
			case 'y':
			case 'z':
				flag = true;
				break;
			default:
				flag = false;
				break;
			}
			if (!flag)
			{
				return false;
			}
		}
		for (int j = num + 1; j < k.Length; j++)
		{
			char c = k[j];
			if ((c < '0' || c > '9') ? true : false)
			{
				return false;
			}
		}
		return true;
	}

	private static bool NestedKeysOk(JsonElement sc)
	{
		if (sc.TryGetProperty("argb_segments", out var value) && value.ValueKind == JsonValueKind.Object)
		{
			foreach (JsonProperty item in value.EnumerateObject())
			{
				if (item.Value.ValueKind != JsonValueKind.Array)
				{
					continue;
				}
				foreach (JsonElement item2 in item.Value.EnumerateArray())
				{
					if (item2.ValueKind == JsonValueKind.Object && !KeysIn(item2, WebSegmentKeys))
					{
						return false;
					}
				}
			}
		}
		if (sc.TryGetProperty("mine", out var value2) && value2.ValueKind == JsonValueKind.Array)
		{
			foreach (JsonElement item3 in value2.EnumerateArray())
			{
				if (item3.ValueKind == JsonValueKind.Object && !KeysIn(item3, WebMineKeys))
				{
					return false;
				}
			}
		}
		if (sc.TryGetProperty("looks", out var value3) && value3.ValueKind == JsonValueKind.Object)
		{
			foreach (JsonProperty item4 in value3.EnumerateObject())
			{
				if (item4.Value.ValueKind == JsonValueKind.Object && !KeysIn(item4.Value, WebLookKeys))
				{
					return false;
				}
			}
		}
		if (sc.TryGetProperty("prem", out var value4) && value4.ValueKind == JsonValueKind.Object)
		{
			if (!KeysIn(value4, WebPremKeys))
			{
				return false;
			}
			if (value4.TryGetProperty("cfg", out var value5) && value5.ValueKind == JsonValueKind.Object)
			{
				foreach (JsonProperty item5 in value5.EnumerateObject())
				{
					if (item5.Value.ValueKind == JsonValueKind.Object && !KeysIn(item5.Value, WebCfgKeys))
					{
						return false;
					}
				}
			}
		}
		return true;
	}
}
