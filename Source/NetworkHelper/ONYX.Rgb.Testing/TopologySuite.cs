using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;

namespace ONYX.Rgb.Testing;

public sealed class TopologySuite : IRgbSelftestSuite
{
	private sealed class Port : IRgbPortControl
	{
		public DeviceHealthState Health => DeviceHealthState.Identified;

		public bool BeginBurst(long revision)
		{
			return true;
		}

		public void EndBurst()
		{
		}
	}

	private sealed class Device : IRgbDevice
	{
		public string Id { get; init; } = "mystic:7e56:0";

		public RgbFamily Family { get; init; } = RgbFamily.MysticLight;

		public RgbBusKind Bus => RgbBusKind.Hid;

		public string Brand => "msi";

		public string Name => "MSI B850 P (layout fixture)";

		public string FieldLine => "synthetic layout fixture";

		public RgbDeviceCaps Caps { get; set; } = new RgbDeviceCaps(RgbClass.UsbDirect, RgbHwModes.Rainbow, 15, HwSpeed: true, HwBrightness: true, PreferHwForFree: true);

		public IReadOnlyList<RgbZone> Zones { get; set; } = new RgbZone[3]
		{
			new RgbZone(RgbGroup.Argb, RgbZoneKind.ArgbHeader, 0, 12)
			{
				MaxLeds = 240
			},
			new RgbZone(RgbGroup.Argb, RgbZoneKind.ArgbHeader, 1, 8)
			{
				MaxLeds = 240
			},
			new RgbZone(RgbGroup.Mb, RgbZoneKind.Rgb12vHeader, 3, 1)
		};

		public IRgbPortControl Port { get; } = new Port();

		public void Apply(RgbOutput output)
		{
		}

		public void Reinit(RgbReinitReason reason)
		{
		}

		public void Close()
		{
		}
	}

	private const string DeviceId = "mystic:7e56:0";

	private const string Key = "mystic:7e56:0#0";

	private static readonly DateTime Now = new DateTime(2026, 10, 8, 12, 0, 0, DateTimeKind.Utc);

	public string Name => "argb-topology";

	public int Order => 12;

	public RgbHostKind Host => RgbHostKind.Helper;

	private static RgbArgbSegmentDto Part(int offset, int count, int order, bool reverse = false)
	{
		return new RgbArgbSegmentDto
		{
			Offset = offset,
			Count = count,
			Order = order,
			Reverse = reverse
		};
	}

	private static RgbSceneDto Dto(params RgbArgbSegmentDto[] parts)
	{
		RgbSceneDto rgbSceneDto = RgbScene.Default.ToDto();
		rgbSceneDto.ArgbLeds = new Dictionary<string, int> { ["mystic:7e56:0#0"] = 12 };
		rgbSceneDto.ArgbSegments = new Dictionary<string, List<RgbArgbSegmentDto>> { ["mystic:7e56:0#0"] = parts.ToList() };
		return rgbSceneDto;
	}

	private static RgbScene Parse(RgbSceneDto dto)
	{
		if (!RgbSceneValidator.TryParse(dto, Now, out RgbScene scene, out string reason))
		{
			throw new InvalidOperationException(reason);
		}
		return scene;
	}

	public void Run(RgbTest t)
	{
		Validator(t);
		Persistence(t);
		Mapping(t);
		Plans(t);
		Strimer(t);
		Web(t);
	}

	private static void Validator(RgbTest t)
	{
		RgbSceneDto dto = Dto(Part(0, 3, 1), Part(6, 3, 0, reverse: true));
		t.Check("validator/gaps-and-reordered-reversed-components", RgbSceneValidator.TryParse(dto, Now, out RgbScene scene, out string _) && scene.ArgbSegments["mystic:7e56:0#0"].Count == 2);
		Reject("overlap", Dto(Part(0, 4, 0), Part(3, 4, 1)));
		Reject("duplicate-order", Dto(Part(0, 3, 0), Part(6, 3, 0)));
		Reject("order-out-of-range", Dto(Part(0, 3, 1)));
		Reject("negative-offset", Dto(Part(-1, 3, 0)));
		Reject("zero-count", Dto(Part(0, 0, 0)));
		Reject("out-of-length", Dto(Part(10, 3, 0)));
		Reject("integer-overflow", Dto(Part(int.MaxValue, int.MaxValue, 0)));
		Reject("empty-header", Dto());
		Reject("null-part", Dto(new RgbArgbSegmentDto[1]));
		RgbSceneDto rgbSceneDto = Dto(Part(0, 1, 0));
		rgbSceneDto.ArgbSegments["mystic:7e56:0#0"] = null;
		Reject("null-list", rgbSceneDto);
		RgbSceneDto rgbSceneDto2 = Dto(Part(0, 1, 0));
		rgbSceneDto2.ArgbSegments["../other#0"] = new List<RgbArgbSegmentDto> { Part(0, 1, 0) };
		Reject("foreign-key", rgbSceneDto2);
		RgbSceneDto rgbSceneDto3 = Dto((from i in Enumerable.Range(0, 17)
			select Part(i, 1, i)).ToArray());
		rgbSceneDto3.ArgbLeds["mystic:7e56:0#0"] = 30;
		Reject("per-header-cap", rgbSceneDto3);
		RgbSceneDto rgbSceneDto4 = Dto(Part(0, 1, 0));
		rgbSceneDto4.ArgbSegments.Clear();
		for (int num = 0; num < 5; num++)
		{
			rgbSceneDto4.ArgbSegments["mystic:7e56:0#" + num] = (from i in Enumerable.Range(0, 13)
				select Part(i, 1, i)).ToList();
		}
		rgbSceneDto4.ArgbLeds["mystic:7e56:0#0"] = 60;
		Reject("total-cap", rgbSceneDto4);
		RgbSceneDto rgbSceneDto5 = Dto(Part(0, 1, 0));
		rgbSceneDto5.ArgbSegments.Clear();
		for (int num2 = 0; num2 <= 32; num2++)
		{
			rgbSceneDto5.ArgbSegments["mystic:7e56:0#" + num2] = new List<RgbArgbSegmentDto> { Part(0, 1, 0) };
		}
		Reject("header-cap", rgbSceneDto5);
		RgbSceneDto dto2 = RgbScene.Default.ToDto();
		t.Check("validator/legacy-null-and-empty-preserve-default", Parse(dto2).ArgbSegments.Count == 0 && Parse(dto2).ToDto().ArgbSegments == null);
		RgbSceneDto rgbSceneDto6 = RgbScene.Default.ToDto();
		rgbSceneDto6.ArgbSegments = new Dictionary<string, List<RgbArgbSegmentDto>> { ["mystic:7e56:0#0"] = new List<RgbArgbSegmentDto> { Part(100, 20, 0) } };
		RgbScene rgbScene = Parse(rgbSceneDto6);
		t.Check("validator/discovered-long-chain-layout-does-not-invent-length", rgbScene.ArgbSegments["mystic:7e56:0#0"][0].Offset == 100 && rgbScene.ArgbLeds.Count == 0 && RgbScene.ArgbChangedDevices(RgbScene.Default, rgbScene).Count == 0);
		rgbSceneDto6.ArgbSegments["mystic:7e56:0#0"] = new List<RgbArgbSegmentDto> { Part(300, 1, 0) };
		Reject("unknown-hardware-global-bound", rgbSceneDto6);
		RgbSceneDto rgbSceneDto7 = RgbScene.Default.ToDto();
		rgbSceneDto7.ArgbLeds = new Dictionary<string, int> { ["lianli-wired:a100:fixture#0"] = 4 };
		rgbSceneDto7.DevOpt = new Dictionary<string, string>
		{
			["lianli-wired:a100:fixture|z:ch1"] = "off",
			["lianli-wired:a100:fixture|z:ch4"] = "on"
		};
		RgbScene rgbScene2 = Parse(rgbSceneDto7);
		t.Check("validator/lianli-wired-count-and-four-channel-options-roundtrip", rgbScene2.ArgbLeds["lianli-wired:a100:fixture#0"] == 4 && !rgbScene2.ZoneOn("lianli-wired:a100:fixture", "ch1") && rgbScene2.ZoneOn("lianli-wired:a100:fixture", "ch4"));
		rgbSceneDto7.ArgbLeds = new Dictionary<string, int> { ["lianli_wired:a100:fixture#0"] = 4 };
		t.Check("validator/unapproved-underscore-id-remains-rejected", !RgbSceneValidator.TryParse(rgbSceneDto7, Now, out RgbScene _, out string reason2) && reason2 == "bad_leds");
		void Reject(string row, RgbSceneDto dto3)
		{
			t.Check("validator/reject-" + row, !RgbSceneValidator.TryParse(dto3, Now, out RgbScene _, out string reason3) && reason3 == "bad_segments");
		}
	}

	private static void Persistence(RgbTest t)
	{
		RgbSceneDto rgbSceneDto = Dto(Part(0, 3, 1), Part(6, 3, 0, reverse: true));
		RgbScene rgbScene = Parse(rgbSceneDto);
		rgbSceneDto.ArgbSegments["mystic:7e56:0#0"][0].Count = 12;
		rgbScene.ToDto().ArgbSegments["mystic:7e56:0#0"][0].Offset = 10;
		RgbArgbSegment rgbArgbSegment = rgbScene.ArgbSegments["mystic:7e56:0#0"][0];
		t.Check("persistence/immutable-copy-from-and-to-dto", (object)rgbArgbSegment != null && rgbArgbSegment.Offset == 0 && rgbArgbSegment.Count == 3 && rgbArgbSegment.Order == 1);
		string text = JsonSerializer.Serialize(rgbScene.ToDto());
		RgbScene b = Parse(JsonSerializer.Deserialize<RgbSceneDto>(text));
		t.Check("persistence/json-wire-pinned-and-equal", text.Contains("\"argb_segments\"") && text.Contains("\"reverse\":true") && RgbScene.ArgbSegmentsChangedDevices(rgbScene, b).Count == 0);
		(string, RgbScene)[] array = new (string, RgbScene)[4]
		{
			("revision", rgbScene.WithRev(44L)),
			("lease", rgbScene.WithPremUntil(123L)),
			("without-premium", rgbScene.WithoutPremium()),
			("power", rgbScene.WithPower(new RgbPowerTrans(RgbPowerFx.Fade, 0.0, 1.0, On: true)))
		};
		for (int i = 0; i < array.Length; i++)
		{
			var (text2, rgbScene2) = array[i];
			t.Check("persistence/" + text2 + "-preserves-layout", rgbScene.ArgbSegments == rgbScene2.ArgbSegments);
		}
		RgbSceneDto rgbSceneDto2 = rgbScene.ToDto();
		rgbSceneDto2.ArgbSegments["mystic:7e56:0#0"].Reverse();
		t.Check("changed/logical-order-not-list-storage-order", RgbScene.ArgbSegmentsChangedDevices(rgbScene, Parse(rgbSceneDto2)).Count == 0);
		RgbSceneDto rgbSceneDto3 = rgbScene.ToDto();
		rgbSceneDto3.ArgbSegments["mystic:7e56:0#0"][0].Reverse = true;
		t.Check("changed/direction-only-invalidates-one-device", RgbScene.ArgbSegmentsChangedDevices(rgbScene, Parse(rgbSceneDto3)).SequenceEqual(new string[1] { "mystic:7e56:0" }) && RgbScene.ArgbChangedDevices(rgbScene, Parse(rgbSceneDto3)).Count == 0);
		t.Check("changed/add-and-remove-without-length-rediscovery", RgbScene.ArgbSegmentsChangedDevices(null, rgbScene).SequenceEqual(new string[1] { "mystic:7e56:0" }) && RgbScene.ArgbSegmentsChangedDevices(rgbScene, RgbScene.Default).SequenceEqual(new string[1] { "mystic:7e56:0" }));
	}

	private static void Mapping(RgbTest t)
	{
		Device device = new Device();
		RgbScene rgbScene = Parse(Dto(Part(0, 3, 1), Part(6, 3, 0, reverse: true)));
		RgbLedPoint[] array = RgbLedMap.Map(device, 2);
		RgbLedPoint[] mapped = RgbLedMap.Map(device, rgbScene, 2);
		t.Check("mapping/frame-count-and-physical-k-preserved", mapped.Length == 21 && mapped.Select((RgbLedPoint p) => p.K).SequenceEqual(array.Select((RgbLedPoint p) => p.K)));
		t.Check("mapping/order-and-reverse-only-change-coordinate-route", mapped[0].U == 0.5 && mapped[1].U == 2.0 / 3.0 && mapped[6].U == 1.0 / 3.0 && mapped[7].U == 1.0 / 6.0 && mapped[8].U == 0.0);
		t.Check("mapping/explicit-gaps-disabled", Enumerable.Range(0, 12).All((int k) =>
		{
			bool enabled = mapped[k].Enabled;
			if (k >= 6)
			{
				if (k < 9)
				{
					goto IL_0020;
				}
			}
			else if (k < 3)
			{
				goto IL_0020;
			}
			bool flag = false;
			goto IL_0026;
			IL_0026:
			return enabled == flag;
			IL_0020:
			flag = true;
			goto IL_0026;
		}));
		t.Check("mapping/other-header-and-jrgb12v-unchanged", mapped.Skip(12).SequenceEqual(array.Skip(12)) && mapped[^1].Group == RgbGroup.Mb && mapped[^1].Enabled);
		RgbSceneDto rgbSceneDto = rgbScene.ToDto();
		rgbSceneDto.Looks["all"] = new RgbLookDto
		{
			Fx = "static",
			Color = "#ffffff",
			Bright = 100,
			Speed = 50
		};
		Rgb8[] colour = new Rgb8[mapped.Length];
		RgbRenderer.Render(Parse(rgbSceneDto), device, mapped, 0.0, premiumAllowed: false, colour);
		t.Check("mapping/gaps-black-and-active-leds-rendered", Enumerable.Range(0, 12).All((int k) => colour[k] == (mapped[k].Enabled ? new Rgb8(byte.MaxValue, byte.MaxValue, byte.MaxValue) : Rgb8.Black)));
		t.Check("mapping/no-layout-exact-legacy-points", RgbLedMap.Map(device, RgbScene.Default, 2).SequenceEqual(array));
		Device device2 = new Device
		{
			Zones = new RgbZone[1]
			{
				new RgbZone(RgbGroup.Argb, RgbZoneKind.ArgbHeader, 0, 6)
				{
					MaxLeds = 240
				}
			}
		};
		RgbLedPoint[] array2 = RgbLedMap.Map(device2, rgbScene);
		t.Check("mapping/changed-hardware-length-safe-fallback", array2.Length == 6 && array2.All((RgbLedPoint p) => p.Enabled) && array2.SequenceEqual(RgbLedMap.Map(device2)));
		RgbSceneDto rgbSceneDto2 = RgbScene.Default.ToDto();
		rgbSceneDto2.ArgbSegments = new Dictionary<string, List<RgbArgbSegmentDto>> { ["mystic:7e56:0#3"] = new List<RgbArgbSegmentDto> { Part(0, 1, 0, reverse: true) } };
		t.Check("mapping/jrgb1-cannot-be-treated-as-argb-chain", !RgbTopology.AppliesTo(Parse(rgbSceneDto2), device) && RgbLedMap.Map(device, Parse(rgbSceneDto2)).SequenceEqual(RgbLedMap.Map(device)));
		Device device3 = new Device
		{
			Zones = new RgbZone[1]
			{
				new RgbZone(RgbGroup.Mb, RgbZoneKind.StorageStrip, 0, 8)
			}
		};
		RgbLedPoint[] storagePoints = RgbLedMap.Map(device3, 2);
		t.Check("mapping/storage-is-linear-board-strip-with-stable-order", storagePoints.Length == 8 && storagePoints.All((RgbLedPoint p) => p.Group == RgbGroup.Mb && p.Enabled && p.Y == 224.0) && Enumerable.Range(0, 8).All((int i) => storagePoints[i].K == RgbLedMap.K(RgbGroup.Mb, 2, 0, i) && storagePoints[i].U == (double)i / 8.0 && (i == 0 || storagePoints[i].X > storagePoints[i - 1].X)) && !RgbTopology.AppliesTo(Parse(rgbSceneDto2), device3));
	}

	private static void Plans(RgbTest t)
	{
		RgbSceneDto rgbSceneDto = Dto(Part(0, 6, 0));
		rgbSceneDto.Looks["all"] = new RgbLookDto
		{
			Fx = "wave",
			Color = "#ffffff",
			Bright = 100,
			Speed = 50
		};
		RgbScene rgbScene = Parse(rgbSceneDto);
		Device device = new Device();
		RgbSceneDto rgbSceneDto2 = rgbSceneDto;
		rgbSceneDto2.ArgbSegments = null;
		RgbDevicePlan? rgbDevicePlan = RgbResolver.Resolve(Parse(rgbSceneDto2), device, RgbPolicy.Animate, premiumAllowed: false);
		t.Check("plan/native-default-retained", rgbDevicePlan != null && rgbDevicePlan.Kind == RgbOutputKind.Hw);
		RgbDevicePlan rgbDevicePlan2 = RgbResolver.Resolve(rgbScene, device, RgbPolicy.Animate, premiumAllowed: false);
		t.Check("plan/explicit-layout-uses-existing-bounded-direct-path", rgbDevicePlan2 != null && rgbDevicePlan2.Kind == RgbOutputKind.Frame && rgbDevicePlan2.Fps == 15 && rgbDevicePlan2.Streaming);
		RgbDevicePlan rgbDevicePlan3 = RgbResolver.Resolve(rgbScene, device, RgbPolicy.HoldGame, premiumAllowed: false);
		t.Check("plan/hold-layout-is-static-snapshot", rgbDevicePlan3 != null && rgbDevicePlan3.Kind == RgbOutputKind.Frame && rgbDevicePlan3.Fps == 0 && rgbDevicePlan3.Snapshot);
		Device device2 = new Device
		{
			Zones = new RgbZone[1]
			{
				new RgbZone(RgbGroup.Argb, RgbZoneKind.ArgbHeader, 0, 3)
				{
					MaxLeds = 240
				}
			}
		};
		int ok;
		if (!RgbTopology.AppliesTo(rgbScene, device2))
		{
			RgbDevicePlan? rgbDevicePlan4 = RgbResolver.Resolve(rgbScene, device2, RgbPolicy.Animate, premiumAllowed: false);
			ok = ((rgbDevicePlan4 != null && rgbDevicePlan4.Kind == RgbOutputKind.Hw) ? 1 : 0);
		}
		else
		{
			ok = 0;
		}
		t.Check("plan/stale-out-of-bounds-layout-retains-native-default", (byte)ok != 0);
		Device device3 = new Device
		{
			Id = "lianli-wired:a100:fixture",
			Family = RgbFamily.LianLiWired,
			Zones = new RgbZone[1]
			{
				new RgbZone(RgbGroup.Argb, RgbZoneKind.ArgbHeader, 0, 4)
				{
					MaxLeds = 4
				}
			}
		};
		RgbSceneDto rgbSceneDto3 = rgbScene.ToDto();
		rgbSceneDto3.ArgbSegments = new Dictionary<string, List<RgbArgbSegmentDto>> { [device3.Id + "#0"] = new List<RgbArgbSegmentDto> { Part(0, 2, 0, reverse: true) } };
		RgbScene scene = Parse(rgbSceneDto3);
		int ok2;
		if (!RgbTopology.SupportsSegments(device3, device3.Zones[0]) && !RgbTopology.AppliesTo(scene, device3))
		{
			RgbDevicePlan? rgbDevicePlan5 = RgbResolver.Resolve(scene, device3, RgbPolicy.Animate, premiumAllowed: false);
			if (rgbDevicePlan5 != null && rgbDevicePlan5.Kind == RgbOutputKind.Hw)
			{
				ok2 = (RgbLedMap.Map(device3, scene).SequenceEqual(RgbLedMap.Map(device3)) ? 1 : 0);
				goto IL_0269;
			}
		}
		ok2 = 0;
		goto IL_0269;
		IL_0342:
		int ok3;
		t.Check("plan/no-per-led-promise-for-zone-only-hardware", (byte)ok3 != 0);
		return;
		IL_0269:
		t.Check("plan/lianli-a100-fan-points-do-not-promise-per-led-layout", (byte)ok2 != 0);
		Device device4 = new Device
		{
			Id = "lianli-wired:a103:fixture",
			Family = RgbFamily.LianLiWired,
			Zones = new RgbZone[1]
			{
				new RgbZone(RgbGroup.Argb, RgbZoneKind.ArgbHeader, 0, 96)
				{
					MaxLeds = 96
				}
			}
		};
		t.Check("plan/lianli-v2-per-led-layout-capability-retained", RgbTopology.SupportsSegments(device4, device4.Zones[0]));
		device.Caps = device.Caps with
		{
			Class = RgbClass.UsbZone,
			StreamMaxFps = 0
		};
		if (!RgbTopology.AppliesTo(rgbScene, device))
		{
			RgbDevicePlan? rgbDevicePlan6 = RgbResolver.Resolve(rgbScene, device, RgbPolicy.Animate, premiumAllowed: false);
			if (rgbDevicePlan6 != null && rgbDevicePlan6.Kind == RgbOutputKind.Hw)
			{
				ok3 = (RgbLedMap.Map(device, rgbScene).SequenceEqual(RgbLedMap.Map(device)) ? 1 : 0);
				goto IL_0342;
			}
		}
		ok3 = 0;
		goto IL_0342;
	}

	private static void Strimer(RgbTest t)
	{
		RgbSceneDto rgbSceneDto = RgbScene.Default.ToDto();
		rgbSceneDto.Looks["all"] = new RgbLookDto
		{
			Fx = "static",
			Color = "#ffffff",
			Bright = 100,
			Speed = 50
		};
		rgbSceneDto.DevOpt = new Dictionary<string, string>
		{
			["strimer|legacy"] = "mystic:7e56:0#0",
			["strimer|pattern"] = "wave",
			["strimer|direction"] = "left",
			["strimer|speed"] = "100",
			["strimer|brightness"] = "40"
		};
		RgbScene rgbScene = Parse(rgbSceneDto);
		RgbStrimerSettings rgbStrimerSettings = RgbStrimerSettings.From(Parse(JsonSerializer.Deserialize<RgbSceneDto>(JsonSerializer.Serialize(rgbScene.ToDto()))));
		t.Check("strimer/validated-settings-roundtrip", rgbStrimerSettings.Pattern == "wave" && rgbStrimerSettings.Direction == "left" && rgbStrimerSettings.Speed == 100 && rgbStrimerSettings.Brightness == 40 && rgbScene.Opt("strimer", "legacy") == "mystic:7e56:0#0");
		Device device = new Device
		{
			Caps = new RgbDeviceCaps(RgbClass.UsbDirect, RgbHwModes.Static, 15, HwSpeed: true, HwBrightness: true, PreferHwForFree: true, ReadOnly: false, 0, StreamKeepAlive: false, 0, PreferHwForStatic: true)
		};
		RgbLedPoint[] array = RgbLedMap.Map(device, rgbScene);
		t.Check("strimer/legacy-maps-only-explicit-header", (from p in array.Take(12)
			select p.StrimerRow).SequenceEqual(Enumerable.Range(0, 12)) && array.Skip(12).SequenceEqual(RgbLedMap.Map(device).Skip(12)));
		RgbDevicePlan rgbDevicePlan = RgbResolver.Resolve(rgbScene, device, RgbPolicy.Animate, premiumAllowed: false);
		RgbDevicePlan rgbDevicePlan2 = RgbResolver.Resolve(rgbScene, device, RgbPolicy.HoldGame, premiumAllowed: false);
		t.Check("strimer/static-source-streams-on-explicit-header", rgbDevicePlan != null && rgbDevicePlan.Kind == RgbOutputKind.Frame && rgbDevicePlan.Fps == 15);
		t.Check("strimer/hold-uses-static-snapshot", rgbDevicePlan2 != null && rgbDevicePlan2.Kind == RgbOutputKind.Frame && rgbDevicePlan2.Fps == 0 && rgbDevicePlan2.Snapshot);
		Rgb8[] array2 = new Rgb8[array.Length];
		Rgb8[] array3 = new Rgb8[array.Length];
		RgbRenderer.Render(rgbScene, device, array, 0.0, premiumAllowed: false, array2);
		RgbRenderer.Render(rgbScene, device, array, 1.0, premiumAllowed: false, array3);
		t.Check("strimer/animation-and-brightness-do-not-spill", !array2.Take(12).SequenceEqual(array3.Take(12)) && array2.Skip(12).Concat(array3.Skip(12)).All((Rgb8 c) => c == new Rgb8(byte.MaxValue, byte.MaxValue, byte.MaxValue)));
		rgbSceneDto.DevOpt.Remove("strimer|legacy");
		RgbScene scene = Parse(rgbSceneDto);
		int ok;
		if (RgbLedMap.Map(device, scene).SequenceEqual(RgbLedMap.Map(device)))
		{
			RgbDevicePlan? rgbDevicePlan3 = RgbResolver.Resolve(scene, device, RgbPolicy.Animate, premiumAllowed: false);
			ok = ((rgbDevicePlan3 != null && rgbDevicePlan3.Kind == RgbOutputKind.Hw) ? 1 : 0);
		}
		else
		{
			ok = 0;
		}
		t.Check("strimer/unassigned-header-retains-native-output", (byte)ok != 0);
		(string, string)[] array4 = new (string, string)[5]
		{
			("legacy", "../other#0"),
			("pattern", "unknown"),
			("direction", "up"),
			("speed", "101"),
			("brightness", "-1")
		};
		for (int num = 0; num < array4.Length; num++)
		{
			(string, string) tuple = array4[num];
			string item = tuple.Item1;
			string item2 = tuple.Item2;
			RgbSceneDto rgbSceneDto2 = rgbScene.ToDto();
			rgbSceneDto2.DevOpt["strimer|" + item] = item2;
			t.Check("strimer/validator-rejects-" + item, !RgbSceneValidator.TryParse(rgbSceneDto2, Now, out RgbScene _, out string reason) && reason == "bad_opt");
		}
	}

	private static void Web(RgbTest t)
	{
		(string, string, string)[] array = new (string, string, string)[5]
		{
			("valid", "[{\"offset\":0,\"count\":3,\"order\":0,\"reverse\":true}]", ""),
			("unknown-property", "[{\"offset\":0,\"count\":3,\"order\":0,\"reverse\":true,\"extra\":0}]", "bad_key"),
			("wrong-type", "[{\"offset\":0,\"count\":3,\"order\":0,\"reverse\":\"yes\"}]", "bad_range"),
			("fractional-offset", "[{\"offset\":0.5,\"count\":3,\"order\":0,\"reverse\":false}]", "bad_range"),
			("out-of-bounds", "[{\"offset\":11,\"count\":3,\"order\":0,\"reverse\":false}]", "bad_segments")
		};
		for (int i = 0; i < array.Length; i++)
		{
			var (text, text2, text3) = array[i];
			using JsonDocument jsonDocument = JsonDocument.Parse("{\"rev\":1,\"scene\":{\"looks\":{\"all\":{\"fx\":\"static\",\"color\":\"#ffffff\",\"bright\":100,\"speed\":50}},\"argb_leds\":{\"mystic:7e56:0#0\":12},\"argb_segments\":{\"mystic:7e56:0#0\":" + text2 + "}}}");
			bool flag = RgbSceneValidator.TryParseWeb(jsonDocument.RootElement, out long webRev, out RgbScene scene, out string reason);
			t.Check("web/" + text, flag == (text3 == "") && reason == text3 && (text3 != "" || (webRev == 1 && scene.ArgbSegments["mystic:7e56:0#0"][0].Reverse)), reason);
		}
	}
}
