using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Threading;
using ONYX.Rgb;

namespace ONYX.NetworkHelper.Lighting.Drivers;

internal sealed class MysticBoardTable
{
	public const string ResourceName = "rgb-mystic-boards.json";

	public const ushort VidMsi = 5218;

	public const ushort VidCommon = 3504;

	public const ushort PidCommon = 118;

	public const ushort UsagePageBoard = 1;

	public const ushort UsageBoard = 0;

	public const ushort UsagePage761 = 65280;

	public const ushort Usage761 = 1;

	public const int Min761FeatureLenFloor = 727;

	private static readonly Lazy<MysticBoardTable> LazyShared = new Lazy<MysticBoardTable>(Load, LazyThreadSafetyMode.ExecutionAndPublication);

	private readonly Dictionary<ushort, MysticBoard185> _b185;

	private readonly Dictionary<ushort, MysticBoard162> _b162;

	private readonly Dictionary<ushort, string> _v761;

	private readonly HashSet<string> _dmi761;

	public static MysticBoardTable Shared => LazyShared.Value;

	public static MysticBoardTable Empty { get; } = new MysticBoardTable(loaded: false, 32003, 727, new Dictionary<ushort, MysticBoard185>(), new Dictionary<ushort, MysticBoard162>(), new Dictionary<ushort, string>(), new HashSet<string>(StringComparer.Ordinal));

	public bool Loaded { get; }

	public ushort MixedMinPid { get; }

	public int Min761FeatureLen { get; }

	public int Count185 => _b185.Count;

	public int Count185Own => Enumerable.Count(_b185.Values, (MysticBoard185 b) => b.OwnPid);

	public int Count185PerLed => Enumerable.Count(_b185.Values, (MysticBoard185 b) => b.PerLed);

	public int Count162 => _b162.Count;

	public int Count761Pids => _v761.Count;

	public int Count761Names => _dmi761.Count;

	private MysticBoardTable(bool loaded, ushort mixedMinPid, int min761FeatureLen, Dictionary<ushort, MysticBoard185> b185, Dictionary<ushort, MysticBoard162> b162, Dictionary<ushort, string> v761, HashSet<string> dmi761)
	{
		Loaded = loaded;
		MixedMinPid = mixedMinPid;
		Min761FeatureLen = min761FeatureLen;
		_b185 = b185;
		_b162 = b162;
		_v761 = v761;
		_dmi761 = dmi761;
	}

	public MysticBoard185? Board185(ushort pid)
	{
		if (!_b185.TryGetValue(pid, out MysticBoard185 value))
		{
			return null;
		}
		return value;
	}

	public MysticBoard185? Board185Own(ushort pid)
	{
		if (!_b185.TryGetValue(pid, out MysticBoard185 value) || !value.OwnPid)
		{
			return null;
		}
		return value;
	}

	public MysticBoard162? Board162(ushort pid)
	{
		if (!_b162.TryGetValue(pid, out MysticBoard162 value))
		{
			return null;
		}
		return value;
	}

	public bool Is761Pid(ushort pid)
	{
		return _v761.ContainsKey(pid);
	}

	public bool IsDmi761(string? name)
	{
		if (name != null)
		{
			return _dmi761.Contains(name);
		}
		return false;
	}

	private static MysticBoardTable Load()
	{
		try
		{
			using Stream stream = RgbData.Open("rgb-mystic-boards.json");
			if (stream == null)
			{
				RgbLog.Once("mystic:table:missing", "mystic board table missing; no MSI board will be driven");
				return Empty;
			}
			return Parse(stream);
		}
		catch (Exception ex)
		{
			RgbLog.Once("mystic:table:invalid", "mystic board table invalid (" + ex.GetType().Name + "); no MSI board will be driven");
			return Empty;
		}
	}

	public static MysticBoardTable Parse(Stream s)
	{
		using JsonDocument jsonDocument = JsonDocument.Parse(s);
		JsonElement rootElement = jsonDocument.RootElement;
		if (rootElement.GetProperty("schema").GetInt32() != 1)
		{
			throw new FormatException("schema");
		}
		if (Hex16(rootElement.GetProperty("vid")) != 5218)
		{
			throw new FormatException("vid");
		}
		ushort num = Hex16(rootElement.GetProperty("mixedModeMinPid"));
		HashSet<ushort> hashSet = new HashSet<ushort>();
		foreach (JsonElement item in rootElement.GetProperty("untestedPids").EnumerateArray())
		{
			hashSet.Add(Hex16(item));
		}
		Dictionary<ushort, MysticBoard185> dictionary = new Dictionary<ushort, MysticBoard185>();
		foreach (JsonElement item2 in rootElement.GetProperty("boards185").EnumerateArray())
		{
			ushort num2 = Hex16(item2.GetProperty("pid"));
			IReadOnlyList<MysticZone> zones = Zones(item2.GetProperty("zones"), is162: false);
			MysticBoard185 mysticBoard = new MysticBoard185(num2, Name(item2.GetProperty("name")), item2.GetProperty("ownPid").GetBoolean(), Int(item2.GetProperty("onboard"), 0, 9), Int(item2.GetProperty("pipe1"), 0, 40), Int(item2.GetProperty("pipe2"), 0, 40), Int(item2.GetProperty("jrgb"), 0, 2), zones, Mode(item2.GetProperty("directMode")), Int(item2.GetProperty("minFirmware"), 0, 255), item2.GetProperty("mixed").GetBoolean());
			if (mysticBoard.Mixed != num2 >= num)
			{
				throw new FormatException("mixed flag " + num2.ToString("X4"));
			}
			if (mysticBoard.PerLed && !PerLedCovers(mysticBoard))
			{
				throw new FormatException("per-LED coverage " + num2.ToString("X4"));
			}
			if (hashSet.Contains(num2) || !dictionary.TryAdd(num2, mysticBoard))
			{
				throw new FormatException("185 pid " + num2.ToString("X4"));
			}
		}
		Dictionary<ushort, MysticBoard162> dictionary2 = new Dictionary<ushort, MysticBoard162>();
		foreach (JsonElement item3 in rootElement.GetProperty("boards162").EnumerateArray())
		{
			ushort num3 = Hex16(item3.GetProperty("pid"));
			IReadOnlyList<MysticZone> zones2 = Zones(item3.GetProperty("zones"), is162: true);
			MysticSlot141 mysticSlot = item3.GetProperty("slot141").GetString() switch
			{
				"unused" => MysticSlot141.Unused, 
				"onboard_led_10" => MysticSlot141.OnboardLed10, 
				"j_rainbow_2" => MysticSlot141.Jrainbow2, 
				_ => throw new FormatException("slot141"), 
			};
			MysticBoard162 mysticBoard2 = new MysticBoard162(num3, Name(item3.GetProperty("name")), Int(item3.GetProperty("onboard"), 0, 10), zones2, mysticSlot);
			if (mysticSlot == MysticSlot141.OnboardLed10 != (mysticBoard2.Onboard == 10) || mysticSlot == MysticSlot141.Jrainbow2 != mysticBoard2.Lists(MysticZone.Jrainbow2))
			{
				throw new FormatException("slot141 " + num3.ToString("X4"));
			}
			if (hashSet.Contains(num3) || !dictionary2.TryAdd(num3, mysticBoard2))
			{
				throw new FormatException("162 pid " + num3.ToString("X4"));
			}
		}
		JsonElement property = rootElement.GetProperty("variant761");
		int @int = property.GetProperty("minFeatureLen").GetInt32();
		if (@int < 727 || @int > 1024)
		{
			throw new FormatException("minFeatureLen");
		}
		HashSet<string> hashSet2 = new HashSet<string>(StringComparer.Ordinal);
		foreach (JsonElement item4 in property.GetProperty("dmiNames").EnumerateArray())
		{
			string text = item4.GetString();
			if (string.IsNullOrEmpty(text) || !text.StartsWith("MSI ", StringComparison.Ordinal) || text.Length > 96 || !hashSet2.Add(text))
			{
				throw new FormatException("dmi name");
			}
		}
		Dictionary<ushort, string> dictionary3 = new Dictionary<ushort, string>();
		foreach (JsonElement item5 in property.GetProperty("pids").EnumerateArray())
		{
			ushort num4 = Hex16(item5.GetProperty("pid"));
			string text2 = "";
			foreach (JsonElement item6 in item5.GetProperty("names").EnumerateArray())
			{
				string text3 = item6.GetString() ?? "";
				if (!hashSet2.Contains(text3))
				{
					throw new FormatException("761 name");
				}
				if (text2.Length == 0)
				{
					text2 = text3;
				}
			}
			if (hashSet.Contains(num4) || !dictionary3.TryAdd(num4, text2))
			{
				throw new FormatException("761 pid " + num4.ToString("X4"));
			}
		}
		foreach (MysticBoard185 value in dictionary.Values)
		{
			if (value.OwnPid && (dictionary2.ContainsKey(value.Pid) || dictionary3.ContainsKey(value.Pid)))
			{
				throw new FormatException("pid in two variants " + value.Pid.ToString("X4"));
			}
		}
		foreach (ushort key in dictionary2.Keys)
		{
			if (dictionary3.ContainsKey(key))
			{
				throw new FormatException("pid in two variants " + key.ToString("X4"));
			}
		}
		return new MysticBoardTable(loaded: true, num, @int, dictionary, dictionary2, dictionary3, hashSet2);
	}

	public static bool PerLedCovers(MysticBoard185 b)
	{
		if (b.Lists(MysticZone.Onboard) && b.Onboard < 1)
		{
			return false;
		}
		if (b.Lists(MysticZone.Pipe1) && b.Pipe1 < 1)
		{
			return false;
		}
		if (b.Lists(MysticZone.Pipe2) && b.Pipe2 < 1)
		{
			return false;
		}
		if (b.Lists(MysticZone.Jrgb1) && b.Jrgb < 1)
		{
			return false;
		}
		if (b.Lists(MysticZone.Jrgb2) && b.Jrgb < 2)
		{
			return false;
		}
		return b.Onboard + b.Pipe1 + b.Pipe2 + b.Jrgb + 200 <= 240;
	}

	public static bool TryParseSerialPid(string? serial, out ushort pid)
	{
		pid = 0;
		if (serial == null || serial.Length < 4)
		{
			return false;
		}
		int num = 0;
		for (int i = 0; i < 4; i++)
		{
			char c = serial[i];
			int num2;
			if (c >= '0' && c <= '9')
			{
				num2 = c - 48;
			}
			else if (c >= 'A' && c <= 'F')
			{
				num2 = c - 65 + 10;
			}
			else
			{
				if (c < 'a' || c > 'f')
				{
					return false;
				}
				num2 = c - 97 + 10;
			}
			num = (num << 4) | num2;
		}
		pid = (ushort)num;
		return true;
	}

	public static IReadOnlyList<MysticZonePlan> Plan185(MysticBoard185 b)
	{
		return Plan(b.Zones, (MysticZone z) =>
		{
			switch (z)
			{
			case MysticZone.Onboard:
				return Math.Max(1, b.Onboard);
			case MysticZone.Pipe1:
				return Math.Max(1, b.Pipe1);
			case MysticZone.Pipe2:
				return Math.Max(1, b.Pipe2);
			case MysticZone.Jrgb1:
			case MysticZone.Jrgb2:
				return 1;
			case MysticZone.Jrainbow1:
				return 40;
			case MysticZone.Jrainbow2:
				return 40;
			default:
				return 120;
			}
		});
	}

	public static IReadOnlyList<MysticZonePlan> Plan162(MysticBoard162 b)
	{
		return Plan(b.Zones, (MysticZone z) =>
		{
			switch (z)
			{
			case MysticZone.Onboard:
				return Math.Max(1, b.Onboard);
			case MysticZone.Jrgb1:
			case MysticZone.Jrgb2:
				return 1;
			case MysticZone.Jcorsair:
				return 120;
			default:
				return 40;
			}
		});
	}

	public static IReadOnlyList<MysticZonePlan> Plan761(Func<int, int>? count = null, Mystic761Profile? profile = null)
	{
		if ((object)profile == null || !profile.HasJrgb)
		{
			return Plan(new MysticZone[4]
			{
				MysticZone.Jargb1,
				MysticZone.Jargb2,
				MysticZone.Jargb3,
				MysticZone.Jaf
			}, (MysticZone z) => Math.Clamp(count?.Invoke((int)(z - 9)) ?? 240, 1, 240));
		}
		MysticZone[] array = new MysticZone[4]
		{
			MysticZone.Jargb1,
			MysticZone.Jargb2,
			MysticZone.Jargb3,
			MysticZone.Jrgb1
		};
		MysticZonePlan[] array2 = new MysticZonePlan[4];
		int num = 0;
		for (int num2 = 0; num2 < array2.Length; num2++)
		{
			int num3 = ((num2 == 3) ? 1 : Math.Clamp(count?.Invoke(num2) ?? 240, 1, 240));
			array2[num2] = new MysticZonePlan(array[num2], num, num3);
			num += num3;
		}
		return array2;
	}

	public static IReadOnlyList<RgbZone> ToRgbZones(IReadOnlyList<MysticZonePlan> plan)
	{
		List<RgbZone> list = new List<RgbZone>(plan.Count);
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		foreach (MysticZonePlan item2 in plan)
		{
			List<RgbZone> list2 = list;
			RgbZone item;
			switch (item2.Zone)
			{
			case MysticZone.Onboard:
			case MysticZone.Pipe1:
			case MysticZone.Pipe2:
				item = new RgbZone(RgbGroup.Mb, RgbZoneKind.MbStrip, num++, item2.LedCount);
				break;
			case MysticZone.Jrgb1:
			case MysticZone.Jrgb2:
				item = new RgbZone(RgbGroup.Argb, RgbZoneKind.Rgb12vHeader, num2++, item2.LedCount);
				break;
			default:
				item = new RgbZone(RgbGroup.Argb, RgbZoneKind.ArgbHeader, num3++, item2.LedCount);
				break;
			}
			list2.Add(item);
		}
		return list;
	}

	private static IReadOnlyList<MysticZonePlan> Plan(IReadOnlyList<MysticZone> listed, Func<MysticZone, int> leds)
	{
		List<MysticZonePlan> list = new List<MysticZonePlan>();
		int num = 0;
		foreach (MysticZone value in Enum.GetValues(typeof(MysticZone)))
		{
			if (listed.Contains(value))
			{
				int num2 = leds(value);
				list.Add(new MysticZonePlan(value, num, num2));
				num += num2;
			}
		}
		return list;
	}

	private static IReadOnlyList<MysticZone> Zones(JsonElement arr, bool is162)
	{
		List<MysticZone> list = new List<MysticZone>();
		foreach (JsonElement item2 in arr.EnumerateArray())
		{
			MysticZone mysticZone;
			switch (item2.GetString())
			{
			case "ON_BOARD_LED_0":
				mysticZone = MysticZone.Onboard;
				break;
			case "J_PIPE_1":
				if (!is162)
				{
					mysticZone = MysticZone.Pipe1;
					break;
				}
				goto default;
			case "J_PIPE_2":
				if (!is162)
				{
					mysticZone = MysticZone.Pipe2;
					break;
				}
				goto default;
			case "J_RGB_1":
				mysticZone = MysticZone.Jrgb1;
				break;
			case "J_RGB_2":
				mysticZone = MysticZone.Jrgb2;
				break;
			case "J_RAINBOW_1":
				mysticZone = MysticZone.Jrainbow1;
				break;
			case "J_RAINBOW_2":
				mysticZone = MysticZone.Jrainbow2;
				break;
			case "J_RAINBOW_3":
				if (!is162)
				{
					mysticZone = MysticZone.Jrainbow3;
					break;
				}
				goto default;
			case "J_CORSAIR":
				mysticZone = MysticZone.Jcorsair;
				break;
			default:
				throw new FormatException("zone");
			}
			MysticZone item = mysticZone;
			if (list.Contains(item))
			{
				throw new FormatException("duplicate zone");
			}
			list.Add(item);
		}
		if (list.Count == 0 || (list.Contains(MysticZone.Jcorsair) && list.Contains(MysticZone.Jrainbow3)))
		{
			throw new FormatException("zones");
		}
		return list.AsReadOnly();
	}

	private static bool Mode(JsonElement e)
	{
		string text = e.GetString();
		if (!(text == "PER_LED"))
		{
			if (text == "NONE")
			{
				return false;
			}
			throw new FormatException("directMode");
		}
		return true;
	}

	private static ushort Hex16(JsonElement e)
	{
		string text = e.GetString();
		if (text == null || text.Length != 6 || !text.StartsWith("0x", StringComparison.Ordinal))
		{
			throw new FormatException("hex");
		}
		return ushort.Parse(text.AsSpan(2), NumberStyles.AllowHexSpecifier, CultureInfo.InvariantCulture);
	}

	private static int Int(JsonElement e, int min, int max)
	{
		int @int = e.GetInt32();
		if (@int < min || @int > max)
		{
			throw new FormatException("range");
		}
		return @int;
	}

	private static string Name(JsonElement e)
	{
		string text = e.GetString();
		if (string.IsNullOrWhiteSpace(text) || text.Length > 60)
		{
			throw new FormatException("name");
		}
		string text2 = text;
		foreach (char c in text2)
		{
			if (c < ' ' || c > '~')
			{
				throw new FormatException("name chars");
			}
		}
		return text;
	}
}
