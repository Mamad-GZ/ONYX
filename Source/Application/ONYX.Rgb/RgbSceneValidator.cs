using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Text.Json;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.Rgb;

public static class RgbSceneValidator
{
	public const int MaxWebJsonBytes = 8192;

	private static readonly string[] LookKeys = new string[5]
	{
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.KE(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JH(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Jh(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JI(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ji()
	};

	private static readonly string[] GroupKeys = new string[4]
	{
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JH(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Jh(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JI(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ji()
	};

	private static readonly string[] WebTopKeys = new string[2]
	{
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Km(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.iR()
	};

	private static readonly string[] WebSceneKeys = new string[12]
	{
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kv(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ky(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.KZ(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.KX(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kz(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kx(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kA(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ka(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.KW(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kB(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kw(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kb()
	};

	private static readonly string[] WebSegmentKeys = new string[4]
	{
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kC(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kc(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dW(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kD()
	};

	private static readonly string[] WebMineKeys = new string[6]
	{
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kd(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dw(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bu(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kE(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ke(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kF()
	};

	private static readonly string[] WebLookKeys = new string[5]
	{
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kf(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kG(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kg(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kp(),
		"rainbow"
	};

	private static readonly string[] WebPremKeys = new string[3]
	{
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kH(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kg(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.KY()
	};

	private static readonly string[] WebCfgKeys = new string[3]
	{
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kp(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kh(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kI()
	};

	private static readonly JsonSerializerOptions WebJson = new JsonSerializerOptions
	{
		PropertyNameCaseInsensitive = false
	};

	public static bool TryParse(RgbSceneDto? dto, DateTime utcNow, out RgbScene scene, out string reason)
	{
		scene = RgbScene.Default;
		reason = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		if (dto == null)
		{
			reason = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ke();
			return false;
		}
		if (dto.V != 1)
		{
			reason = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.KF();
			return false;
		}
		if (dto.Rev < 0)
		{
			reason = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kf();
			return false;
		}
		if (dto.Looks == null || dto.Looks.Count == 0)
		{
			reason = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.KG();
			return false;
		}
		if (dto.Looks.Count > LookKeys.Length)
		{
			reason = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kg();
			return false;
		}
		Dictionary<string, RgbLook> dictionary = new Dictionary<string, RgbLook>(StringComparer.Ordinal);
		foreach (KeyValuePair<string, RgbLookDto> look2 in dto.Looks)
		{
			if (Array.IndexOf(LookKeys, look2.Key) < 0)
			{
				reason = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.KH();
				return false;
			}
		}
		if (!dto.Looks.ContainsKey(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.KE()))
		{
			reason = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.KG();
			return false;
		}
		foreach (KeyValuePair<string, RgbLookDto> look3 in dto.Looks)
		{
			if (!TryLook(look3.Value, out var look, out reason))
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
				reason = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kg();
				return false;
			}
			foreach (KeyValuePair<string, bool> item in dto.DevOn)
			{
				if (!RgbWireNames.TryGroup(item.Key, out var g))
				{
					reason = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.KH();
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
				reason = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kg();
				return false;
			}
			foreach (RgbMineDto item2 in mine2)
			{
				RgbCustomFx fx = RgbCustom.Build(item2);
				if (fx == null || mine.Any((RgbCustomFx x) => x.Id == fx.Id))
				{
					reason = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kh();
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
				reason = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.KI();
				return false;
			}
			text = dto.Prem.Active;
			if (dto.Prem.Bright < 0 || dto.Prem.Bright > 100)
			{
				reason = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kf();
				return false;
			}
			num = dto.Prem.Bright;
			if (dto.Prem.Cfg != null)
			{
				if (dto.Prem.Cfg.Count > RgbCatalog.Premium.Count + 12)
				{
					reason = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kg();
					return false;
				}
				foreach (KeyValuePair<string, RgbPremCfgDto> item3 in dto.Prem.Cfg)
				{
					PremiumDef premiumDef = DefOf(item3.Key);
					if ((object)premiumDef == null)
					{
						reason = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.KI();
						return false;
					}
					if (item3.Value == null || item3.Value.Speed < 0 || item3.Value.Speed > 100)
					{
						reason = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kf();
						return false;
					}
					if (!RgbWireNames.TryDir(item3.Value.Dir, out var d))
					{
						reason = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ki();
						return false;
					}
					if (!RgbCatalog.DirAllowed(premiumDef, d))
					{
						if (d != 0 || !RgbCatalog.GainedDirs.Contains(premiumDef.Id))
						{
							reason = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ki();
							return false;
						}
						d = premiumDef.DefaultDir;
					}
					if (!RgbWireNames.TryStyle(item3.Value.Style, out var st) || (st != 0 && !premiumDef.HasStyle))
					{
						reason = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.KJ();
						return false;
					}
					dictionary3[item3.Key] = new RgbPremCfg(item3.Value.Speed, d, st);
				}
			}
		}
		if (dto.PremUntilUnix < 0)
		{
			reason = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kf();
			return false;
		}
		if (dto.PremUntilUnix != 0L)
		{
			long num2 = new DateTimeOffset(DateTime.SpecifyKind(utcNow, DateTimeKind.Utc)).AddDays(8.0).ToUnixTimeSeconds();
			if (dto.PremUntilUnix > num2)
			{
				reason = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kj();
				return false;
			}
		}
		IReadOnlyDictionary<string, int> readOnlyDictionary = RgbScene.NoLeds;
		Dictionary<string, int> argbLeds = dto.ArgbLeds;
		if (argbLeds != null && argbLeds.Count > 0)
		{
			if (argbLeds.Count > 32)
			{
				reason = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.KK();
				return false;
			}
			Dictionary<string, int> dictionary4 = new Dictionary<string, int>(StringComparer.Ordinal);
			foreach (KeyValuePair<string, int> item4 in argbLeds)
			{
				if (!ArgbKeyOk(item4.Key) || item4.Value < 1 || item4.Value > 300)
				{
					reason = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.KK();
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
				reason = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kk();
				return false;
			}
			foreach (KeyValuePair<string, List<RgbArgbSegmentDto>> item5 in argbSegments2)
			{
				int value;
				int leds = (readOnlyDictionary.TryGetValue(item5.Key, out value) ? value : 300);
				if (!ArgbKeyOk(item5.Key) || !RgbTopology.TryRead(item5.Value, leds, out var segments) || (num3 += segments.Count) > 64)
				{
					reason = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kk();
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
				reason = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.KL();
				return false;
			}
			Dictionary<string, string> dictionary6 = new Dictionary<string, string>(StringComparer.Ordinal);
			foreach (KeyValuePair<string, string> item6 in devOpt)
			{
				if (!DevOptOk(item6.Key, item6.Value))
				{
					reason = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.KL();
					return false;
				}
				dictionary6[item6.Key] = item6.Value;
			}
			readOnlyDictionary2 = new ReadOnlyDictionary<string, string>(dictionary6);
		}
		RgbPowerFx p = RgbPowerFx.Ignite;
		if (dto.PowerFx != null && !RgbWireNames.TryPower(dto.PowerFx, out p))
		{
			reason = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kl();
			return false;
		}
		long rev = dto.Rev;
		bool on = dto.On;
		bool sleepOff = dto.SleepOff;
		ReadOnlyDictionary<string, RgbLook> looks = new ReadOnlyDictionary<string, RgbLook>(dictionary);
		ReadOnlyDictionary<RgbGroup, bool> devOn = new ReadOnlyDictionary<RgbGroup, bool>(dictionary2);
		string premActive = text;
		int premBright = num;
		ReadOnlyDictionary<string, RgbPremCfg> premCfg = new ReadOnlyDictionary<string, RgbPremCfg>(dictionary3);
		long premUntilUnix = dto.PremUntilUnix;
		bool valueOrDefault = dto.Smooth.GetValueOrDefault(true);
		IReadOnlyDictionary<string, int> argbLeds2 = readOnlyDictionary;
		IReadOnlyDictionary<string, string> devOpt2 = readOnlyDictionary2;
		IReadOnlyList<RgbCustomFx> mine3 = ((mine.Count == 0) ? RgbScene.NoMine : mine.AsReadOnly());
		scene = new RgbScene(rev, on, sleepOff, looks, devOn, premActive, premBright, premCfg, premUntilUnix, valueOrDefault, argbLeds2, devOpt2, mine3, p, null, argbSegments, dto.SystemPower);
		return true;
		PremiumDef? DefOf(string? id)
		{
			string id2 = id;
			object obj;
			if (id2 != null)
			{
				obj = RgbCatalog.ById(id2);
				if (obj == null)
				{
					return mine.FirstOrDefault((RgbCustomFx x) => x.Id == id2)?.Def;
				}
			}
			else
			{
				obj = null;
			}
			return (PremiumDef)obj;
		}
	}

	public static bool TryParseWeb(JsonElement value, out long webRev, out RgbScene scene, out string reason)
	{
		webRev = 0L;
		scene = RgbScene.Default;
		reason = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		try
		{
			if (value.ValueKind != JsonValueKind.Object)
			{
				reason = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ke();
				return false;
			}
			if (Encoding.UTF8.GetByteCount(value.GetRawText()) > 8192)
			{
				reason = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.KM();
				return false;
			}
			if (!KeysIn(value, WebTopKeys))
			{
				reason = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.KH();
				return false;
			}
			if (!value.TryGetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Km(), out var value2) || value2.ValueKind != JsonValueKind.Number || !value2.TryGetInt64(out webRev) || webRev < 0)
			{
				webRev = 0L;
				reason = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kf();
				return false;
			}
			if (!value.TryGetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.iR(), out var value3) || value3.ValueKind != JsonValueKind.Object)
			{
				reason = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ke();
				return false;
			}
			if (!KeysIn(value3, WebSceneKeys) || !NestedKeysOk(value3))
			{
				reason = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.KH();
				return false;
			}
			RgbSceneDto rgbSceneDto;
			try
			{
				rgbSceneDto = JsonSerializer.Deserialize<RgbSceneDto>(value3.GetRawText(), WebJson);
			}
			catch (JsonException)
			{
				reason = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kf();
				return false;
			}
			if (rgbSceneDto == null)
			{
				reason = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ke();
				return false;
			}
			rgbSceneDto.V = 1;
			rgbSceneDto.Rev = 0L;
			rgbSceneDto.PremUntilUnix = 0L;
			return TryParse(rgbSceneDto, DateTime.UnixEpoch, out scene, out reason);
		}
		catch (InvalidOperationException)
		{
			reason = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kf();
			return false;
		}
	}

	private static bool TryLook(RgbLookDto? l, out RgbLook look, out string reason)
	{
		look = RgbScene.Default.Looks[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.KE()];
		reason = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		if (l == null || !RgbWireNames.TryFx(l.Fx, out var fx))
		{
			reason = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.KN();
			return false;
		}
		if (!Rgb8.TryParseHex(l.Color, out var c))
		{
			reason = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kn();
			return false;
		}
		if (l.Bright < 0 || l.Bright > 100 || l.Speed < 0 || l.Speed > 100)
		{
			reason = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kf();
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
		if (k.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.KO(), StringComparison.Ordinal))
		{
			if (!(text2 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ko()))
			{
				if (!(text2 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.KP()))
				{
					if (!(text2 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kp()) && !(text2 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.KQ()))
					{
						if (!(text2 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kq()))
						{
							if (text2 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ji())
							{
								if (!(v == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs()) && !(v == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.KS()) && !(v == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ks()))
								{
									return false;
								}
								return true;
							}
							return false;
						}
						return ArgbKeyOk(v);
					}
					if (v.Length <= 3 && v.All(char.IsAsciiDigit) && int.TryParse(v, out var result) && result >= 0)
					{
						return result <= 100;
					}
					return false;
				}
				if (!(v == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.KR()) && !(v == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kr()))
				{
					return false;
				}
				return true;
			}
			return StrimerEffects.IsPattern(v);
		}
		if (text2 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.KT())
		{
			if (v == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kt() || v == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.KU() || v == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.KE())
			{
				return true;
			}
			return false;
		}
		if (text2 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ku())
		{
			if (v == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.iR() || v == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.KV())
			{
				return true;
			}
			return false;
		}
		if (text2.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.KD(), StringComparison.Ordinal))
		{
			text = text2;
			num2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.KD().Length;
			string text3 = text.Substring(num2, text.Length - num2);
			num2 = text3.Length;
			if (num2 < 1 || num2 > 8)
			{
				return false;
			}
			text = text3;
			for (num2 = 0; num2 < text.Length; num2++)
			{
				bool flag2;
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
					flag2 = true;
					break;
				default:
					flag2 = false;
					break;
				}
				if (!flag2)
				{
					return false;
				}
			}
			if (v == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kd() || v == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kv())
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
			if (c < '0' || c > '9')
			{
				return false;
			}
		}
		return true;
	}

	private static bool NestedKeysOk(JsonElement sc)
	{
		if (sc.TryGetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.KW(), out var value) && value.ValueKind == JsonValueKind.Object)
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
		if (sc.TryGetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kw(), out var value2) && value2.ValueKind == JsonValueKind.Array)
		{
			foreach (JsonElement item3 in value2.EnumerateArray())
			{
				if (item3.ValueKind == JsonValueKind.Object && !KeysIn(item3, WebMineKeys))
				{
					return false;
				}
			}
		}
		if (sc.TryGetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.KX(), out var value3) && value3.ValueKind == JsonValueKind.Object)
		{
			foreach (JsonProperty item4 in value3.EnumerateObject())
			{
				if (item4.Value.ValueKind == JsonValueKind.Object && !KeysIn(item4.Value, WebLookKeys))
				{
					return false;
				}
			}
		}
		if (sc.TryGetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kx(), out var value4) && value4.ValueKind == JsonValueKind.Object)
		{
			if (!KeysIn(value4, WebPremKeys))
			{
				return false;
			}
			if (value4.TryGetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.KY(), out var value5) && value5.ValueKind == JsonValueKind.Object)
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
