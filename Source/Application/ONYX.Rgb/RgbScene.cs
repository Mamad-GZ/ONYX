using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.Rgb;

public sealed class RgbScene
{
	private static readonly IReadOnlyDictionary<string, RgbPremCfg> NoCfg = new ReadOnlyDictionary<string, RgbPremCfg>(new Dictionary<string, RgbPremCfg>(StringComparer.Ordinal));

	internal static readonly IReadOnlyDictionary<string, int> NoLeds = new ReadOnlyDictionary<string, int>(new Dictionary<string, int>(StringComparer.Ordinal));

	internal static readonly IReadOnlyDictionary<string, string> NoOpt = new ReadOnlyDictionary<string, string>(new Dictionary<string, string>(StringComparer.Ordinal));

	internal static readonly IReadOnlyList<RgbCustomFx> NoMine = Array.Empty<RgbCustomFx>();

	public const RgbPowerFx DefaultPower = RgbPowerFx.Ignite;

	public const string OptSeg = "seg";

	public const string SegCore = "core";

	public const string SegLines = "lines";

	public const string SegAll = "all";

	public const string ZonePrefix = "z:";

	public const string Off = "off";

	public const string OptMsiNative = "msi-native";

	public const string NativeScene = "scene";

	public const string NativeMeteor = "meteor";

	public long Rev { get; }

	public bool On { get; }

	public RgbPowerFx PowerFx { get; }

	public RgbPowerTrans? Power { get; }

	public bool SleepOff { get; }

	public bool SystemPower { get; }

	public IReadOnlyDictionary<string, RgbLook> Looks { get; }

	public IReadOnlyDictionary<RgbGroup, bool> DevOn { get; }

	public string? PremActive { get; }

	public int PremBright { get; }

	public IReadOnlyDictionary<string, RgbPremCfg> PremCfg { get; }

	public long PremUntilUnix { get; }

	public bool Smooth { get; }

	public IReadOnlyDictionary<string, int> ArgbLeds { get; }

	public IReadOnlyDictionary<string, IReadOnlyList<RgbArgbSegment>> ArgbSegments { get; }

	public IReadOnlyDictionary<string, string> DevOpt { get; }

	public IReadOnlyList<RgbCustomFx> Mine { get; }

	public static RgbScene Default { get; } = new RgbScene(0L, on: true, sleepOff: true, new ReadOnlyDictionary<string, RgbLook>(new Dictionary<string, RgbLook>(StringComparer.Ordinal) { [_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.KE()] = new RgbLook(FreeFx.Static, new Rgb8(124, 77, byte.MaxValue), 85, 45) }), new ReadOnlyDictionary<RgbGroup, bool>(new Dictionary<RgbGroup, bool>
	{
		[RgbGroup.Mb] = true,
		[RgbGroup.Argb] = true,
		[RgbGroup.Ram] = true,
		[RgbGroup.Gpu] = true
	}), null, 90, NoCfg, 0L);


	internal RgbScene(long rev, bool on, bool sleepOff, IReadOnlyDictionary<string, RgbLook> looks, IReadOnlyDictionary<RgbGroup, bool> devOn, string? premActive, int premBright, IReadOnlyDictionary<string, RgbPremCfg> premCfg, long premUntilUnix, bool smooth = true, IReadOnlyDictionary<string, int>? argbLeds = null, IReadOnlyDictionary<string, string>? devOpt = null, IReadOnlyList<RgbCustomFx>? mine = null, RgbPowerFx powerFx = RgbPowerFx.Ignite, RgbPowerTrans? power = null, IReadOnlyDictionary<string, IReadOnlyList<RgbArgbSegment>>? argbSegments = null, bool systemPower = false)
	{
		Mine = mine ?? NoMine;
		PowerFx = powerFx;
		Power = power;
		Smooth = smooth;
		ArgbLeds = argbLeds ?? NoLeds;
		ArgbSegments = argbSegments ?? RgbTopology.Empty;
		DevOpt = devOpt ?? NoOpt;
		Rev = rev;
		On = on;
		SleepOff = sleepOff;
		SystemPower = systemPower;
		Looks = looks;
		DevOn = devOn;
		PremActive = premActive;
		PremBright = premBright;
		PremCfg = premCfg;
		PremUntilUnix = premUntilUnix;
	}

	public static string ArgbKey(string deviceId, int header)
	{
		return deviceId + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fH() + header;
	}

	public static string OptKey(string deviceId, string opt)
	{
		return deviceId + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kc() + opt;
	}

	public RgbCustomFx? MineBy(string? id)
	{
		foreach (RgbCustomFx item in Mine)
		{
			if (string.Equals(item.Id, id, StringComparison.Ordinal))
			{
				return item;
			}
		}
		return null;
	}

	public PremiumDef? PremDef(string? id)
	{
		object obj;
		if (id != null)
		{
			obj = RgbCatalog.ById(id);
			if (obj == null)
			{
				return MineBy(id)?.Def;
			}
		}
		else
		{
			obj = null;
		}
		return (PremiumDef)obj;
	}

	public bool PremOn(RgbGroup g)
	{
		return MineBy(PremActive)?.On(g) ?? true;
	}

	public string? Opt(string deviceId, string opt)
	{
		if (!DevOpt.TryGetValue(OptKey(deviceId, opt), out var value))
		{
			return null;
		}
		return value;
	}

	public bool ZoneOn(string deviceId, string zone)
	{
		return Opt(deviceId, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.KD() + zone) != _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kd();
	}

	public static IReadOnlyList<string> ArgbChangedDevices(RgbScene? a, RgbScene b)
	{
		List<string> list = new List<string>();
		IReadOnlyDictionary<string, int> readOnlyDictionary = a?.ArgbLeds ?? NoLeds;
		foreach (string item in readOnlyDictionary.Keys.Union<string>(b.ArgbLeds.Keys, StringComparer.Ordinal))
		{
			readOnlyDictionary.TryGetValue(item, out var value);
			b.ArgbLeds.TryGetValue(item, out var value2);
			string text = item.Substring(0, Math.Max(0, item.LastIndexOf('#')));
			if (value != value2 && text.Length > 0 && !list.Contains(text))
			{
				list.Add(text);
			}
		}
		return list;
	}

	public static IReadOnlyList<string> ArgbSegmentsChangedDevices(RgbScene? a, RgbScene b)
	{
		List<string> list = new List<string>();
		IReadOnlyDictionary<string, IReadOnlyList<RgbArgbSegment>> readOnlyDictionary = a?.ArgbSegments ?? RgbTopology.Empty;
		foreach (string item in readOnlyDictionary.Keys.Union<string>(b.ArgbSegments.Keys, StringComparer.Ordinal))
		{
			readOnlyDictionary.TryGetValue(item, out var value);
			b.ArgbSegments.TryGetValue(item, out var value2);
			if (!RgbTopology.Equal(value, value2))
			{
				string text = item.Substring(0, Math.Max(0, item.LastIndexOf('#')));
				if (text.Length > 0 && !list.Contains(text))
				{
					list.Add(text);
				}
			}
		}
		return list;
	}

	public RgbLook LookFor(RgbGroup g)
	{
		if (!Looks.TryGetValue(RgbWireNames.Group(g), out var value))
		{
			return Looks[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.KE()];
		}
		return value;
	}

	public bool GroupOn(RgbGroup g)
	{
		bool value;
		if (On)
		{
			return !DevOn.TryGetValue(g, out value) || value;
		}
		return false;
	}

	public RgbPremCfg CfgFor(string premId)
	{
		if (PremCfg.TryGetValue(premId, out var value))
		{
			return value;
		}
		return new RgbPremCfg(50, PremDef(premId)?.DefaultDir ?? FxDir.None);
	}

	public bool PremiumRenderable(DateTime utcNow)
	{
		if (PremActive != null && PremUntilUnix > 0)
		{
			return utcNow < DateTimeOffset.FromUnixTimeSeconds(PremUntilUnix).UtcDateTime;
		}
		return false;
	}

	public RgbScene WithRev(long rev)
	{
		return new RgbScene(rev, On, SleepOff, Looks, DevOn, PremActive, PremBright, PremCfg, PremUntilUnix, Smooth, ArgbLeds, DevOpt, Mine, PowerFx, null, ArgbSegments, SystemPower);
	}

	public RgbScene WithPremUntil(long unix)
	{
		return new RgbScene(Rev, On, SleepOff, Looks, DevOn, PremActive, PremBright, PremCfg, unix, Smooth, ArgbLeds, DevOpt, Mine, PowerFx, null, ArgbSegments, SystemPower);
	}

	public RgbScene WithoutPremium()
	{
		return new RgbScene(Rev, On, SleepOff, Looks, DevOn, null, PremBright, PremCfg, PremUntilUnix, Smooth, ArgbLeds, DevOpt, Mine, PowerFx, null, ArgbSegments, SystemPower);
	}

	public RgbScene WithPower(RgbPowerTrans power)
	{
		return new RgbScene(Rev, on: true, SleepOff, Looks, DevOn, PremActive, PremBright, PremCfg, PremUntilUnix, Smooth, ArgbLeds, DevOpt, Mine, PowerFx, power, ArgbSegments, SystemPower);
	}

	public RgbScene WithOn(bool on)
	{
		return new RgbScene(Rev, on, SleepOff, Looks, DevOn, PremActive, PremBright, PremCfg, PremUntilUnix, Smooth, ArgbLeds, DevOpt, Mine, PowerFx, null, ArgbSegments, SystemPower);
	}

	public RgbSceneDto ToDto()
	{
		Dictionary<string, RgbLookDto> dictionary = new Dictionary<string, RgbLookDto>(StringComparer.Ordinal);
		foreach (KeyValuePair<string, RgbLook> look in Looks)
		{
			dictionary[look.Key] = new RgbLookDto
			{
				Fx = RgbWireNames.Fx(look.Value.Fx),
				Color = look.Value.Color.ToHex(),
				Bright = look.Value.Bright,
				Speed = look.Value.Speed,
			Rainbow = look.Value.Rainbow
			};
		}
		Dictionary<string, bool> dictionary2 = new Dictionary<string, bool>(StringComparer.Ordinal);
		foreach (KeyValuePair<RgbGroup, bool> item in DevOn)
		{
			dictionary2[RgbWireNames.Group(item.Key)] = item.Value;
		}
		Dictionary<string, RgbPremCfgDto> dictionary3 = new Dictionary<string, RgbPremCfgDto>(StringComparer.Ordinal);
		foreach (KeyValuePair<string, RgbPremCfg> item2 in PremCfg)
		{
			dictionary3[item2.Key] = new RgbPremCfgDto
			{
				Speed = item2.Value.Speed,
				Dir = RgbWireNames.Dir(item2.Value.Dir),
				Style = ((item2.Value.Style == PremStyle.Default) ? null : RgbWireNames.Style(item2.Value.Style))
			};
		}
		return new RgbSceneDto
		{
			V = 1,
			Rev = Rev,
			On = On,
			SleepOff = SleepOff,
			SystemPower = SystemPower,
			Looks = dictionary,
			DevOn = dictionary2,
			Prem = new RgbPremDto
			{
				Active = PremActive,
				Bright = PremBright,
				Cfg = dictionary3
			},
			PremUntilUnix = PremUntilUnix,
			Smooth = Smooth,
			ArgbLeds = ((ArgbLeds.Count == 0) ? null : new Dictionary<string, int>(ArgbLeds, StringComparer.Ordinal)),
			ArgbSegments = ((ArgbSegments.Count == 0) ? null : ArgbSegments.ToDictionary<KeyValuePair<string, IReadOnlyList<RgbArgbSegment>>, string, List<RgbArgbSegmentDto>>((KeyValuePair<string, IReadOnlyList<RgbArgbSegment>> kv) => kv.Key, (KeyValuePair<string, IReadOnlyList<RgbArgbSegment>> kv) => kv.Value.Select((RgbArgbSegment s) => s.ToDto()).ToList(), StringComparer.Ordinal)),
			DevOpt = ((DevOpt.Count == 0) ? null : new Dictionary<string, string>(DevOpt, StringComparer.Ordinal)),
			Mine = ((Mine.Count == 0) ? null : Mine.Select((RgbCustomFx m) => m.ToDto()).ToList()),
			PowerFx = ((PowerFx == RgbPowerFx.Ignite) ? null : RgbWireNames.Power(PowerFx))
		};
	}
}
