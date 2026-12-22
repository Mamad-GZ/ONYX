using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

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
		public string Id { get; init; } = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fvo();


		public RgbFamily Family { get; init; } = RgbFamily.MysticLight;


		public RgbBusKind Bus => RgbBusKind.Hid;

		public string Brand => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.La();

		public string Name => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ggV();

		public string FieldLine => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ggv();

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

	public string Name => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FVU();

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
		rgbSceneDto.ArgbLeds = new Dictionary<string, int> { [_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FVu()] = 12 };
		rgbSceneDto.ArgbSegments = new Dictionary<string, List<RgbArgbSegmentDto>> { [_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FVu()] = parts.ToList() };
		return rgbSceneDto;
	}

	private static RgbScene Parse(RgbSceneDto dto)
	{
		if (!RgbSceneValidator.TryParse(dto, Now, out var scene, out var reason))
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
		RgbSceneDto dto4 = Dto(Part(0, 3, 1), Part(6, 3, 0, reverse: true));
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FVV(), RgbSceneValidator.TryParse(dto4, Now, out var scene, out var _) && scene.ArgbSegments[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FVu()].Count == 2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		Reject(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FVv(), Dto(Part(0, 4, 0), Part(3, 4, 1)));
		Reject(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FVW(), Dto(Part(0, 3, 0), Part(6, 3, 0)));
		Reject(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FVw(), Dto(Part(0, 3, 1)));
		Reject(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FVX(), Dto(Part(-1, 3, 0)));
		Reject(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FVx(), Dto(Part(0, 0, 0)));
		Reject(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FVY(), Dto(Part(10, 3, 0)));
		Reject(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FVy(), Dto(Part(int.MaxValue, int.MaxValue, 0)));
		Reject(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FVZ(), Dto());
		Reject(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FVz(), Dto(new RgbArgbSegmentDto[1]));
		RgbSceneDto rgbSceneDto = Dto(Part(0, 1, 0));
		rgbSceneDto.ArgbSegments[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FVu()] = null;
		Reject(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FvA(), rgbSceneDto);
		RgbSceneDto rgbSceneDto2 = Dto(Part(0, 1, 0));
		rgbSceneDto2.ArgbSegments[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fva()] = new List<RgbArgbSegmentDto> { Part(0, 1, 0) };
		Reject(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FvB(), rgbSceneDto2);
		RgbSceneDto rgbSceneDto3 = Dto((from i in Enumerable.Range(0, 17)
			select Part(i, 1, i)).ToArray());
		rgbSceneDto3.ArgbLeds[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FVu()] = 30;
		Reject(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fvb(), rgbSceneDto3);
		RgbSceneDto rgbSceneDto4 = Dto(Part(0, 1, 0));
		rgbSceneDto4.ArgbSegments.Clear();
		for (int j = 0; j < 5; j++)
		{
			rgbSceneDto4.ArgbSegments[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FvC() + j] = (from i in Enumerable.Range(0, 13)
				select Part(i, 1, i)).ToList();
		}
		rgbSceneDto4.ArgbLeds[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FVu()] = 60;
		Reject(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fvc(), rgbSceneDto4);
		RgbSceneDto rgbSceneDto5 = Dto(Part(0, 1, 0));
		rgbSceneDto5.ArgbSegments.Clear();
		for (int k = 0; k <= 32; k++)
		{
			rgbSceneDto5.ArgbSegments[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FvC() + k] = new List<RgbArgbSegmentDto> { Part(0, 1, 0) };
		}
		Reject(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FvD(), rgbSceneDto5);
		RgbSceneDto dto5 = RgbScene.Default.ToDto();
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fvd(), Parse(dto5).ArgbSegments.Count == 0 && Parse(dto5).ToDto().ArgbSegments == null, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		RgbSceneDto rgbSceneDto6 = RgbScene.Default.ToDto();
		rgbSceneDto6.ArgbSegments = new Dictionary<string, List<RgbArgbSegmentDto>> { [_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FVu()] = new List<RgbArgbSegmentDto> { Part(100, 20, 0) } };
		RgbScene rgbScene = Parse(rgbSceneDto6);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FvE(), rgbScene.ArgbSegments[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FVu()][0].Offset == 100 && rgbScene.ArgbLeds.Count == 0 && RgbScene.ArgbChangedDevices(RgbScene.Default, rgbScene).Count == 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		rgbSceneDto6.ArgbSegments[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FVu()] = new List<RgbArgbSegmentDto> { Part(300, 1, 0) };
		Reject(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fve(), rgbSceneDto6);
		RgbSceneDto rgbSceneDto7 = RgbScene.Default.ToDto();
		rgbSceneDto7.ArgbLeds = new Dictionary<string, int> { [_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FvF()] = 4 };
		rgbSceneDto7.DevOpt = new Dictionary<string, string>
		{
			[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fvf()] = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kd(),
			[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FvG()] = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kv()
		};
		RgbScene rgbScene2 = Parse(rgbSceneDto7);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fvg(), rgbScene2.ArgbLeds[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FvF()] == 4 && !rgbScene2.ZoneOn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FvH(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fvh()) && rgbScene2.ZoneOn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FvH(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FvI()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		rgbSceneDto7.ArgbLeds = new Dictionary<string, int> { [_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fvi()] = 4 };
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FvJ(), !RgbSceneValidator.TryParse(rgbSceneDto7, Now, out var _, out var reason2) && reason2 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.KK(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		void Reject(string row, RgbSceneDto dto3)
		{
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fbi() + row, !RgbSceneValidator.TryParse(dto3, Now, out var _, out var reason3) && reason3 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kk(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		}
	}

	private static void Persistence(RgbTest t)
	{
		RgbSceneDto rgbSceneDto = Dto(Part(0, 3, 1), Part(6, 3, 0, reverse: true));
		RgbScene rgbScene = Parse(rgbSceneDto);
		rgbSceneDto.ArgbSegments[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FVu()][0].Count = 12;
		rgbScene.ToDto().ArgbSegments[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FVu()][0].Offset = 10;
		string row = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fvj();
		RgbArgbSegment rgbArgbSegment = rgbScene.ArgbSegments[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FVu()][0];
		t.Check(row, (object)rgbArgbSegment != null && rgbArgbSegment.Offset == 0 && rgbArgbSegment.Count == 3 && rgbArgbSegment.Order == 1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		string text = JsonSerializer.Serialize(rgbScene.ToDto());
		RgbScene b = Parse(JsonSerializer.Deserialize<RgbSceneDto>(text));
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FvK(), text.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fvk()) && text.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FvL()) && RgbScene.ArgbSegmentsChangedDevices(rgbScene, b).Count == 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		(string, RgbScene)[] array = new(string, RgbScene)[4]
		{
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fvl(), rgbScene.WithRev(44L)),
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BIv(), rgbScene.WithPremUntil(123L)),
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FvM(), rgbScene.WithoutPremium()),
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MM(), rgbScene.WithPower(new RgbPowerTrans(RgbPowerFx.Fade, 0.0, 1.0, On: true)))
		};
		for (int i = 0; i < array.Length; i++)
		{
			var (text2, rgbScene2) = array[i];
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fvm() + text2 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FvN(), rgbScene.ArgbSegments == rgbScene2.ArgbSegments, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		}
		RgbSceneDto rgbSceneDto2 = rgbScene.ToDto();
		rgbSceneDto2.ArgbSegments[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FVu()].Reverse();
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fvn(), RgbScene.ArgbSegmentsChangedDevices(rgbScene, Parse(rgbSceneDto2)).Count == 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		RgbSceneDto rgbSceneDto3 = rgbScene.ToDto();
		rgbSceneDto3.ArgbSegments[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FVu()][0].Reverse = true;
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FvO(), RgbScene.ArgbSegmentsChangedDevices(rgbScene, Parse(rgbSceneDto3)).SequenceEqual(new string[1] { _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fvo() }) && RgbScene.ArgbChangedDevices(rgbScene, Parse(rgbSceneDto3)).Count == 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FvP(), RgbScene.ArgbSegmentsChangedDevices(null, rgbScene).SequenceEqual(new string[1] { _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fvo() }) && RgbScene.ArgbSegmentsChangedDevices(rgbScene, RgbScene.Default).SequenceEqual(new string[1] { _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fvo() }), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
	}

	private static void Mapping(RgbTest t)
	{
		Device device = new Device();
		RgbScene rgbScene = Parse(Dto(Part(0, 3, 1), Part(6, 3, 0, reverse: true)));
		RgbLedPoint[] array = RgbLedMap.Map(device, 2);
		RgbLedPoint[] mapped = RgbLedMap.Map(device, rgbScene, 2);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fvp(), mapped.Length == 21 && mapped.Select((RgbLedPoint p) => p.K).SequenceEqual(array.Select((RgbLedPoint p) => p.K)), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FvQ(), mapped[0].U == 0.5 && mapped[1].U == 2.0 / 3.0 && mapped[6].U == 1.0 / 3.0 && mapped[7].U == 1.0 / 6.0 && mapped[8].U == 0.0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fvq(), Enumerable.Range(0, 12).All(delegate(int k)
		{
			bool enabled = mapped[k].Enabled;
			if (k >= 6)
			{
				if (k >= 9)
				{
					goto IL_0021;
				}
			}
			else if (k >= 3)
			{
				goto IL_0021;
			}
			bool flag = true;
			goto IL_0023;
			IL_0023:
			return enabled == flag;
			IL_0021:
			flag = false;
			goto IL_0023;
		}), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FvR(), mapped.Skip(12).SequenceEqual(array.Skip(12)) && mapped[^1].Group == RgbGroup.Mb && mapped[^1].Enabled, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		RgbSceneDto rgbSceneDto = rgbScene.ToDto();
		rgbSceneDto.Looks[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.KE()] = new RgbLookDto
		{
			Fx = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.HT(),
			Color = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.HG(),
			Bright = 100,
			Speed = 50
		};
		Rgb8[] colour = new Rgb8[mapped.Length];
		RgbRenderer.Render(Parse(rgbSceneDto), device, mapped, 0.0, premiumAllowed: false, colour);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fvr(), Enumerable.Range(0, 12).All((int k) => colour[k] == (mapped[k].Enabled ? new Rgb8(byte.MaxValue, byte.MaxValue, byte.MaxValue) : Rgb8.Black)), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FvS(), RgbLedMap.Map(device, RgbScene.Default, 2).SequenceEqual(array), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		Device device2 = new Device()
		{
			Zones = new RgbZone[1]
		{
			new RgbZone(RgbGroup.Argb, RgbZoneKind.ArgbHeader, 0, 6)
			{
				MaxLeds = 240
			}
		}
		};
		Device device3 = device2;
		RgbLedPoint[] array2 = RgbLedMap.Map(device3, rgbScene);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fvs(), array2.Length == 6 && array2.All((RgbLedPoint p) => p.Enabled) && array2.SequenceEqual(RgbLedMap.Map(device3)), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		RgbSceneDto rgbSceneDto2 = RgbScene.Default.ToDto();
		rgbSceneDto2.ArgbSegments = new Dictionary<string, List<RgbArgbSegmentDto>> { [_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FvT()] = new List<RgbArgbSegmentDto> { Part(0, 1, 0, reverse: true) } };
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fvt(), !RgbTopology.AppliesTo(Parse(rgbSceneDto2), device) && RgbLedMap.Map(device, Parse(rgbSceneDto2)).SequenceEqual(RgbLedMap.Map(device)), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		device2 = new Device()
		{
			Zones = new RgbZone[1]
		{
			new RgbZone(RgbGroup.Mb, RgbZoneKind.StorageStrip, 0, 8)
		}
		};
		Device device4 = device2;
		RgbLedPoint[] storagePoints = RgbLedMap.Map(device4, 2);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FvU(), storagePoints.Length == 8 && storagePoints.All((RgbLedPoint p) => p.Group == RgbGroup.Mb && p.Enabled && p.Y == 224.0) && Enumerable.Range(0, 8).All((int i) => storagePoints[i].K == RgbLedMap.K(RgbGroup.Mb, 2, 0, i) && storagePoints[i].U == (double)i / 8.0 && (i == 0 || storagePoints[i].X > storagePoints[i - 1].X)) && !RgbTopology.AppliesTo(Parse(rgbSceneDto2), device4), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
	}

	private static void Plans(RgbTest t)
	{
		RgbSceneDto rgbSceneDto = Dto(Part(0, 6, 0));
		rgbSceneDto.Looks[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.KE()] = new RgbLookDto
		{
			Fx = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.HU(),
			Color = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.HG(),
			Bright = 100,
			Speed = 50
		};
		RgbScene rgbScene = Parse(rgbSceneDto);
		Device device = new Device();
		rgbSceneDto.ArgbSegments = null;
		string row = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fvu();
		RgbDevicePlan rgbDevicePlan = RgbResolver.Resolve(Parse(rgbSceneDto), device, RgbPolicy.Animate, premiumAllowed: false);
		t.Check(row, rgbDevicePlan != null && rgbDevicePlan.Kind == RgbOutputKind.Hw, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		RgbDevicePlan rgbDevicePlan2 = RgbResolver.Resolve(rgbScene, device, RgbPolicy.Animate, premiumAllowed: false);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FvV(), rgbDevicePlan2 != null && rgbDevicePlan2.Kind == RgbOutputKind.Frame && rgbDevicePlan2.Fps == 15 && rgbDevicePlan2.Streaming, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		string row2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fvv();
		RgbDevicePlan rgbDevicePlan3 = RgbResolver.Resolve(rgbScene, device, RgbPolicy.HoldGame, premiumAllowed: false);
		t.Check(row2, rgbDevicePlan3 != null && rgbDevicePlan3.Kind == RgbOutputKind.Frame && rgbDevicePlan3.Fps == 0 && rgbDevicePlan3.Snapshot, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		Device device2 = new Device()
		{
			Zones = new RgbZone[1]
		{
			new RgbZone(RgbGroup.Argb, RgbZoneKind.ArgbHeader, 0, 3)
			{
				MaxLeds = 240
			}
		}
		};
		Device device3 = device2;
		string row3 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FvW();
		int num;
		if (!RgbTopology.AppliesTo(rgbScene, device3))
		{
			RgbDevicePlan rgbDevicePlan4 = RgbResolver.Resolve(rgbScene, device3, RgbPolicy.Animate, premiumAllowed: false);
			num = ((rgbDevicePlan4 != null && rgbDevicePlan4.Kind == RgbOutputKind.Hw) ? 1 : 0);
		}
		else
		{
			num = 0;
		}
		t.Check(row3, (byte)num != 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		device2 = new Device()
		{
			Id = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FvH(),
			Family = RgbFamily.LianLiWired,
			Zones = new RgbZone[1]
		{
			new RgbZone(RgbGroup.Argb, RgbZoneKind.ArgbHeader, 0, 4)
			{
				MaxLeds = 4
			}
		}
		};
		Device device4 = device2;
		RgbSceneDto rgbSceneDto2 = rgbScene.ToDto();
		rgbSceneDto2.ArgbSegments = new Dictionary<string, List<RgbArgbSegmentDto>> { [device4.Id + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fvw()] = new List<RgbArgbSegmentDto> { Part(0, 2, 0, reverse: true) } };
		RgbScene scene = Parse(rgbSceneDto2);
		string row4 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FvX();
		int num2;
		if (!RgbTopology.SupportsSegments(device4, device4.Zones[0]) && !RgbTopology.AppliesTo(scene, device4))
		{
			RgbDevicePlan rgbDevicePlan5 = RgbResolver.Resolve(scene, device4, RgbPolicy.Animate, premiumAllowed: false);
			if (rgbDevicePlan5 != null && rgbDevicePlan5.Kind == RgbOutputKind.Hw)
			{
				num2 = (RgbLedMap.Map(device4, scene).SequenceEqual(RgbLedMap.Map(device4)) ? 1 : 0);
				goto IL_02a3;
			}
		}
		num2 = 0;
		goto IL_02a3;
		IL_028f:
		string row5;
		int num3;
		t.Check(row5, (byte)num3 != 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		return;
		IL_02a3:
		t.Check(row4, (byte)num2 != 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		device2 = new Device()
		{
			Id = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fvx(),
			Family = RgbFamily.LianLiWired,
			Zones = new RgbZone[1]
		{
			new RgbZone(RgbGroup.Argb, RgbZoneKind.ArgbHeader, 0, 96)
			{
				MaxLeds = 96
			}
		}
		};
		Device device5 = device2;
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FvY(), RgbTopology.SupportsSegments(device5, device5.Zones[0]), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		device.Caps = device.Caps with
		{
			Class = RgbClass.UsbZone,
			StreamMaxFps = 0
		};
		row5 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fvy();
		if (!RgbTopology.AppliesTo(rgbScene, device))
		{
			RgbDevicePlan rgbDevicePlan6 = RgbResolver.Resolve(rgbScene, device, RgbPolicy.Animate, premiumAllowed: false);
			if (rgbDevicePlan6 != null && rgbDevicePlan6.Kind == RgbOutputKind.Hw)
			{
				num3 = (RgbLedMap.Map(device, rgbScene).SequenceEqual(RgbLedMap.Map(device)) ? 1 : 0);
				goto IL_028f;
			}
		}
		num3 = 0;
		goto IL_028f;
	}

	private static void Strimer(RgbTest t)
	{
		RgbSceneDto rgbSceneDto = RgbScene.Default.ToDto();
		rgbSceneDto.Looks[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.KE()] = new RgbLookDto
		{
			Fx = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.HT(),
			Color = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.HG(),
			Bright = 100,
			Speed = 50
		};
		rgbSceneDto.DevOpt = new Dictionary<string, string>
		{
			[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FvZ()] = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FVu(),
			[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lr()] = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.HU(),
			[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lS()] = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.KR(),
			[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ls()] = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CIB(),
			[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lT()] = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Chz()
		};
		RgbScene rgbScene = Parse(rgbSceneDto);
		RgbStrimerSettings rgbStrimerSettings = RgbStrimerSettings.From(Parse(JsonSerializer.Deserialize<RgbSceneDto>(JsonSerializer.Serialize(rgbScene.ToDto()))));
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fvz(), rgbStrimerSettings.Pattern == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.HU() && rgbStrimerSettings.Direction == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.KR() && rgbStrimerSettings.Speed == 100 && rgbStrimerSettings.Brightness == 40 && rgbScene.Opt(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lK(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kq()) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FVu(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		Device device = new Device
		{
			Caps = new RgbDeviceCaps(RgbClass.UsbDirect, RgbHwModes.Static, 15, HwSpeed: true, HwBrightness: true, PreferHwForFree: true, ReadOnly: false, 0, StreamKeepAlive: false, 0, PreferHwForStatic: true)
		};
		RgbLedPoint[] array = RgbLedMap.Map(device, rgbScene);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FWA(), array.Take(12).Select(delegate(RgbLedPoint p)
		{
			RgbLedPoint rgbLedPoint = p;
			return rgbLedPoint.StrimerRow;
		}).SequenceEqual(Enumerable.Range(0, 12)) && array.Skip(12).SequenceEqual(RgbLedMap.Map(device).Skip(12)), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		RgbDevicePlan rgbDevicePlan = RgbResolver.Resolve(rgbScene, device, RgbPolicy.Animate, premiumAllowed: false);
		RgbDevicePlan rgbDevicePlan2 = RgbResolver.Resolve(rgbScene, device, RgbPolicy.HoldGame, premiumAllowed: false);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FWa(), rgbDevicePlan != null && rgbDevicePlan.Kind == RgbOutputKind.Frame && rgbDevicePlan.Fps == 15, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FWB(), rgbDevicePlan2 != null && rgbDevicePlan2.Kind == RgbOutputKind.Frame && rgbDevicePlan2.Fps == 0 && rgbDevicePlan2.Snapshot, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		Rgb8[] array2 = new Rgb8[array.Length];
		Rgb8[] array3 = new Rgb8[array.Length];
		RgbRenderer.Render(rgbScene, device, array, 0.0, premiumAllowed: false, array2);
		RgbRenderer.Render(rgbScene, device, array, 1.0, premiumAllowed: false, array3);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FWb(), !array2.Take(12).SequenceEqual(array3.Take(12)) && array2.Skip(12).Concat(array3.Skip(12)).All((Rgb8 c) => c == new Rgb8(byte.MaxValue, byte.MaxValue, byte.MaxValue)), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		rgbSceneDto.DevOpt.Remove(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FvZ());
		RgbScene scene = Parse(rgbSceneDto);
		string row = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FWC();
		int num;
		if (RgbLedMap.Map(device, scene).SequenceEqual(RgbLedMap.Map(device)))
		{
			RgbDevicePlan rgbDevicePlan3 = RgbResolver.Resolve(scene, device, RgbPolicy.Animate, premiumAllowed: false);
			num = ((rgbDevicePlan3 != null && rgbDevicePlan3.Kind == RgbOutputKind.Hw) ? 1 : 0);
		}
		else
		{
			num = 0;
		}
		t.Check(row, (byte)num != 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		(string, string)[] array4 = new(string, string)[5]
		{
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kq(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fva()),
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ko(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CP()),
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.KP(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cbb()),
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kp(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FWc()),
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.KQ(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cQh())
		};
		for (int i = 0; i < array4.Length; i++)
		{
			(string, string) tuple = array4[i];
			string item = tuple.Item1;
			string item2 = tuple.Item2;
			RgbSceneDto rgbSceneDto2 = rgbScene.ToDto();
			rgbSceneDto2.DevOpt[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.KO() + item] = item2;
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FWD() + item, !RgbSceneValidator.TryParse(rgbSceneDto2, Now, out var _, out var reason) && reason == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.KL(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		}
	}

	private static void Web(RgbTest t)
	{
		(string, string, string)[] array = new(string, string, string)[5]
		{
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FWd(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FWE(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()),
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FWe(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FWF(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.KH()),
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FWf(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FWG(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kf()),
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FWg(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FWH(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kf()),
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FWh(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FWI(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kk())
		};
		for (int i = 0; i < array.Length; i++)
		{
			var (text, text2, text3) = array[i];
			using JsonDocument jsonDocument = JsonDocument.Parse(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FWi() + text2 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FWJ());
			long webRev;
			RgbScene scene;
			string reason;
			bool flag = RgbSceneValidator.TryParseWeb(jsonDocument.RootElement, out webRev, out scene, out reason);
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FWj() + text, flag == (text3 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()) && reason == text3 && (text3 != _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX() || (webRev == 1 && scene.ArgbSegments[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FVu()][0].Reverse)), reason);
		}
	}
}
