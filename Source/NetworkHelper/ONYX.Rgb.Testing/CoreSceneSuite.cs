using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;

namespace ONYX.Rgb.Testing;

public sealed class CoreSceneSuite : IRgbSelftestSuite
{
	private static readonly DateTime Now = new DateTime(2026, 9, 26, 12, 0, 0, DateTimeKind.Utc);

	private const string WebOk = "{\"rev\":7,\"scene\":{\"on\":true,\"sleep_off\":false,\"looks\":{\"all\":{\"fx\":\"cycle\",\"color\":\"#00C8FF\",\"bright\":70,\"speed\":30}},\"dev_on\":{\"gpu\":false},\"prem\":{\"active\":\"aurora\",\"bright\":80,\"cfg\":{\"aurora\":{\"speed\":60,\"dir\":\"l\"}}}}}";

	private const string MineOne = "{\"id\":\"my1\",\"name\":\"موج من\",\"m\":\"flow\",\"pal\":[\"#FF0000\",\"#00ff00\"],\"devs\":{\"ram\":false}}";

	public string Name => "core-scene";

	public int Order => 11;

	public RgbHostKind Host => RgbHostKind.Helper;

	public void Run(RgbTest t)
	{
		Basics(t);
		DefaultScene(t);
		Validator(t);
		Web(t);
		PremiumGate(t);
		Json(t);
		Catalog(t);
		Conflicts(t);
		Mine(t);
	}

	private static RgbSceneDto Dto()
	{
		return RgbScene.Default.ToDto();
	}

	private static void Reject(RgbTest t, string row, RgbSceneDto? dto, string reason)
	{
		bool flag = RgbSceneValidator.TryParse(dto, Now, out RgbScene _, out string reason2);
		t.Check("validator/reject-" + row, !flag && reason2 == reason, "ok=" + flag + " reason=" + reason2);
	}

	private static void Accept(RgbTest t, string row, RgbSceneDto dto)
	{
		bool ok = RgbSceneValidator.TryParse(dto, Now, out RgbScene _, out string reason);
		t.Check("validator/accept-" + row, ok, reason);
	}

	private static void Basics(RgbTest t)
	{
		t.Check("rgb8/parse-mixed-case", Rgb8.TryParseHex("#7C4dFF", out var c) && c == new Rgb8(124, 77, byte.MaxValue));
		Rgb8 c2 = new Rgb8(124, 77, byte.MaxValue);
		t.Eq("rgb8/format-lowercase", "#7c4dff", c2.ToHex());
		t.Check("rgb8/reject-shapes", !Rgb8.TryParseHex("7c4dff", out c2) && !Rgb8.TryParseHex("#7c4df", out c2) && !Rgb8.TryParseHex("#7c4dfg", out c2) && !Rgb8.TryParseHex(null, out c2) && !Rgb8.TryParseHex("#7c4dff0", out c2));
		t.Eq("rgb8/scale-half-up", new Rgb8(128, 0, 3), new Rgb8(byte.MaxValue, 0, 5).ScalePct(50));
		t.Eq("math/round-2.5", 3, RgbMath.RoundHalfUp(2.5));
		t.Eq("math/round-minus-2.5-js", -2, RgbMath.RoundHalfUp(-2.5));
		t.Eq("math/round-0.49999999999999994", 0, RgbMath.RoundHalfUp(0.49999999999999994));
		t.Eq("math/round-nan", 0, RgbMath.RoundHalfUp(double.NaN));
		t.Check("math/clamp-byte", RgbMath.ClampByte(-3.0) == 0 && RgbMath.ClampByte(300.0) == byte.MaxValue && RgbMath.ClampByte(127.5) == 128);
		t.Check("wire/names-round-trip", Enum.GetValues<RgbGroup>().All((RgbGroup g) => RgbWireNames.TryGroup(RgbWireNames.Group(g), out var g2) && g2 == g) && Enum.GetValues<FreeFx>().All((FreeFx f) => RgbWireNames.TryFx(RgbWireNames.Fx(f), out var fx) && fx == f) && Enum.GetValues<FxDir>().All((FxDir d) => RgbWireNames.TryDir(RgbWireNames.Dir(d), out var d2) && d2 == d));
		t.Check("wire/policy-names", RgbWireNames.Policy(RgbPolicy.Animate) == "animate" && RgbWireNames.Policy(RgbPolicy.HoldNoLease) == "hold" && RgbWireNames.Policy(RgbPolicy.HoldGame) == "hold_game");
	}

	private static void DefaultScene(RgbTest t)
	{
		RgbScene rgbScene = RgbScene.Default;
		RgbLook rgbLook = rgbScene.Looks["all"];
		t.Check("default/look", rgbLook.Fx == FreeFx.Static && rgbLook.Color.ToHex() == "#7c4dff" && rgbLook.Bright == 85 && rgbLook.Speed == 45);
		t.Check("default/on-sleepoff", rgbScene.On && rgbScene.SleepOff);
		t.Check("default/groups-on", Enum.GetValues<RgbGroup>().All(rgbScene.GroupOn));
		t.Check("default/premium", rgbScene.PremActive == null && rgbScene.PremBright == 90 && rgbScene.PremUntilUnix == 0L && !rgbScene.PremiumRenderable(Now));
		t.Check("default/validates", RgbSceneValidator.TryParse(rgbScene.ToDto(), Now, out RgbScene scene, out string reason) && scene.ToDto().Looks["all"].Color == "#7c4dff");
		t.Eq("default/cfg-fallback", new RgbPremCfg(50, FxDir.U), rgbScene.CfgFor("lava"));
		RgbSceneDto rgbSceneDto = Dto();
		rgbSceneDto.Looks["gpu"] = new RgbLookDto
		{
			Fx = "breath",
			Color = "#FF0000",
			Bright = 10,
			Speed = 20
		};
		rgbSceneDto.DevOn = new Dictionary<string, bool> { ["ram"] = false };
		RgbSceneValidator.TryParse(rgbSceneDto, Now, out RgbScene scene2, out reason);
		t.Check("scene/look-for-fallback", scene2.LookFor(RgbGroup.Gpu).Fx == FreeFx.Breath && scene2.LookFor(RgbGroup.Mb).Fx == FreeFx.Static);
		t.Check("scene/color-stored-lowercase", scene2.Looks["gpu"].Color.ToHex() == "#ff0000" && scene2.ToDto().Looks["gpu"].Color == "#ff0000");
		t.Check("scene/group-on-missing-key-true", !scene2.GroupOn(RgbGroup.Ram) && scene2.GroupOn(RgbGroup.Mb));
		RgbScene rgbScene2 = PremScene("poison", 50, "d", 90, UnixIn(3.0));
		t.Check("scene/premium-renderable-in-lease", rgbScene2.PremiumRenderable(Now) && !rgbScene2.PremiumRenderable(Now.AddDays(4.0)));
		RgbScene rgbScene3 = rgbScene2.WithoutPremium();
		t.Check("scene/without-premium-keeps-choice", rgbScene3.PremActive == null && rgbScene3.PremBright == 90 && rgbScene3.PremCfg.ContainsKey("poison"));
		t.Check("scene/with-rev-and-until", rgbScene2.WithRev(9L).Rev == 9 && rgbScene2.WithPremUntil(0L).PremUntilUnix == 0L && !rgbScene2.WithPremUntil(0L).PremiumRenderable(Now));
	}

	private static long UnixIn(double days)
	{
		return new DateTimeOffset(Now).AddDays(days).ToUnixTimeSeconds();
	}

	private static RgbScene PremScene(string? active, int speed, string dir, int bright, long until = 0L, string lookColor = "#7c4dff")
	{
		RgbSceneDto rgbSceneDto = Dto();
		rgbSceneDto.Looks["all"].Color = lookColor;
		rgbSceneDto.Prem = new RgbPremDto
		{
			Active = active,
			Bright = bright,
			Cfg = new Dictionary<string, RgbPremCfgDto> { ["poison"] = new RgbPremCfgDto
			{
				Speed = speed,
				Dir = dir
			} }
		};
		rgbSceneDto.PremUntilUnix = until;
		if (!RgbSceneValidator.TryParse(rgbSceneDto, Now, out RgbScene scene, out string reason))
		{
			throw new InvalidOperationException("test scene invalid: " + reason);
		}
		return scene;
	}

	private static void Validator(RgbTest t)
	{
		Accept(t, "default", Dto());
		Reject(t, "null", null, "null");
		RgbSceneDto rgbSceneDto = Dto();
		rgbSceneDto.V = 2;
		Reject(t, "version", rgbSceneDto, "version");
		RgbSceneDto rgbSceneDto2 = Dto();
		rgbSceneDto2.Rev = -1L;
		Reject(t, "rev-negative", rgbSceneDto2, "bad_range");
		RgbSceneDto rgbSceneDto3 = Dto();
		rgbSceneDto3.Looks = new Dictionary<string, RgbLookDto>();
		Reject(t, "looks-empty", rgbSceneDto3, "looks_missing_all");
		RgbSceneDto rgbSceneDto4 = Dto();
		rgbSceneDto4.Looks = null;
		Reject(t, "looks-null", rgbSceneDto4, "looks_missing_all");
		RgbSceneDto rgbSceneDto5 = Dto();
		rgbSceneDto5.Looks = new Dictionary<string, RgbLookDto> { ["mb"] = rgbSceneDto5.Looks["all"] };
		Reject(t, "looks-no-all", rgbSceneDto5, "looks_missing_all");
		RgbSceneDto rgbSceneDto6 = Dto();
		rgbSceneDto6.Looks["cpu"] = rgbSceneDto6.Looks["all"];
		Reject(t, "looks-bad-key", rgbSceneDto6, "bad_key");
		RgbSceneDto rgbSceneDto7 = Dto();
		rgbSceneDto7.Looks["ALL"] = rgbSceneDto7.Looks["all"];
		Reject(t, "looks-key-case-sensitive", rgbSceneDto7, "bad_key");
		RgbSceneDto rgbSceneDto8 = Dto();
		string[] array = new string[5] { "mb", "argb", "ram", "gpu", "x1" };
		foreach (string key in array)
		{
			rgbSceneDto8.Looks[key] = rgbSceneDto8.Looks["all"];
		}
		Reject(t, "looks-too-many", rgbSceneDto8, "too_many");
		RgbSceneDto rgbSceneDto9 = Dto();
		array = new string[4] { "mb", "argb", "ram", "gpu" };
		foreach (string key2 in array)
		{
			rgbSceneDto9.Looks[key2] = new RgbLookDto
			{
				Fx = "wave",
				Color = "#000000",
				Bright = 0,
				Speed = 100
			};
		}
		Accept(t, "looks-five", rgbSceneDto9);
		RgbSceneDto rgbSceneDto10 = Dto();
		rgbSceneDto10.DevOn = new Dictionary<string, bool> { ["all"] = true };
		Reject(t, "dev-on-bad-key", rgbSceneDto10, "bad_key");
		RgbSceneDto rgbSceneDto11 = Dto();
		rgbSceneDto11.DevOn = new Dictionary<string, bool>
		{
			["mb"] = true,
			["argb"] = true,
			["ram"] = true,
			["gpu"] = true,
			["x"] = true
		};
		Reject(t, "dev-on-too-many", rgbSceneDto11, "too_many");
		RgbSceneDto rgbSceneDto12 = Dto();
		rgbSceneDto12.DevOn = new Dictionary<string, bool> { ["gpu"] = false };
		Accept(t, "dev-on-partial", rgbSceneDto12);
		RgbSceneDto rgbSceneDto13 = Dto();
		rgbSceneDto13.Looks["all"].Fx = "rainbow";
		Reject(t, "fx-unknown", rgbSceneDto13, "bad_fx");
		RgbSceneDto rgbSceneDto14 = Dto();
		rgbSceneDto14.Looks["all"] = null;
		Reject(t, "look-null", rgbSceneDto14, "bad_fx");
		RgbSceneDto rgbSceneDto15 = Dto();
		rgbSceneDto15.Looks["all"].Fx = "Static";
		Reject(t, "fx-case", rgbSceneDto15, "bad_fx");
		array = new string[5] { "#12345", "red", "#GGGGGG", "", "#1234567" };
		foreach (string text in array)
		{
			RgbSceneDto rgbSceneDto16 = Dto();
			rgbSceneDto16.Looks["all"].Color = text;
			Reject(t, "color-" + ((text.Length == 0) ? "empty" : text.TrimStart('#')), rgbSceneDto16, "bad_color");
		}
		RgbSceneDto rgbSceneDto17 = Dto();
		rgbSceneDto17.Looks["all"].Color = "#ABCDEF";
		Accept(t, "color-uppercase", rgbSceneDto17);
		RgbSceneDto rgbSceneDto18 = Dto();
		rgbSceneDto18.Looks["all"].Bright = 101;
		Reject(t, "bright-101", rgbSceneDto18, "bad_range");
		RgbSceneDto rgbSceneDto19 = Dto();
		rgbSceneDto19.Looks["all"].Bright = 100;
		Accept(t, "bright-100", rgbSceneDto19);
		RgbSceneDto rgbSceneDto20 = Dto();
		rgbSceneDto20.Looks["all"].Speed = -1;
		Reject(t, "speed-neg", rgbSceneDto20, "bad_range");
		RgbSceneDto rgbSceneDto21 = Dto();
		rgbSceneDto21.Prem = new RgbPremDto
		{
			Active = "foo",
			Bright = 90
		};
		Reject(t, "prem-active-unknown", rgbSceneDto21, "bad_prem_id");
		RgbSceneDto rgbSceneDto22 = Dto();
		rgbSceneDto22.Prem = new RgbPremDto
		{
			Active = "",
			Bright = 90
		};
		Reject(t, "prem-active-empty", rgbSceneDto22, "bad_prem_id");
		RgbSceneDto rgbSceneDto23 = Dto();
		rgbSceneDto23.Prem = new RgbPremDto
		{
			Active = "isfahan",
			Bright = 90
		};
		Accept(t, "prem-active-isfahan", rgbSceneDto23);
		RgbSceneDto rgbSceneDto24 = Dto();
		rgbSceneDto24.Prem = new RgbPremDto
		{
			Active = null,
			Bright = 101
		};
		Reject(t, "prem-bright-101", rgbSceneDto24, "bad_range");
		RgbSceneDto rgbSceneDto25 = Dto();
		rgbSceneDto25.Prem = new RgbPremDto
		{
			Bright = 90,
			Cfg = new Dictionary<string, RgbPremCfgDto> { ["foo"] = new RgbPremCfgDto
			{
				Speed = 1,
				Dir = ""
			} }
		};
		Reject(t, "cfg-key-unknown", rgbSceneDto25, "bad_prem_id");
		RgbSceneDto rgbSceneDto26 = Dto();
		rgbSceneDto26.Prem = new RgbPremDto
		{
			Bright = 90,
			Cfg = new Dictionary<string, RgbPremCfgDto> { ["poison"] = new RgbPremCfgDto
			{
				Speed = 101,
				Dir = "d"
			} }
		};
		Reject(t, "cfg-speed-101", rgbSceneDto26, "bad_range");
		RgbSceneDto rgbSceneDto27 = Dto();
		rgbSceneDto27.Prem = new RgbPremDto
		{
			Bright = 90,
			Cfg = new Dictionary<string, RgbPremCfgDto> { ["poison"] = null }
		};
		Reject(t, "cfg-null", rgbSceneDto27, "bad_range");
		(string, string, bool)[] array2 = new (string, string, bool)[12]
		{
			("cyber", "l", true),
			("cyber", "", true),
			("siren", "l", false),
			("ice", "d", false),
			("poison", "", false),
			("poison", "d", true),
			("aurora", "u", false),
			("aurora", "l", true),
			("lava", "r", false),
			("lava", "d", true),
			("poison", "x", false),
			("poison", "D", false)
		};
		string reason;
		for (int i = 0; i < array2.Length; i++)
		{
			(string, string, bool) tuple = array2[i];
			string item = tuple.Item1;
			string item2 = tuple.Item2;
			bool item3 = tuple.Item3;
			RgbSceneDto rgbSceneDto28 = Dto();
			RgbPremDto rgbPremDto = new RgbPremDto
			{
				Bright = 90
			};
			Dictionary<string, RgbPremCfgDto> dictionary = new Dictionary<string, RgbPremCfgDto>();
			reason = item;
			dictionary[reason] = new RgbPremCfgDto
			{
				Speed = 50,
				Dir = item2
			};
			rgbPremDto.Cfg = dictionary;
			rgbSceneDto28.Prem = rgbPremDto;
			string row = "dir-" + item + "-" + ((item2.Length == 0) ? "none" : item2);
			if (item3)
			{
				Accept(t, row, rgbSceneDto28);
			}
			else
			{
				Reject(t, row, rgbSceneDto28, "bad_dir");
			}
		}
		RgbSceneDto rgbSceneDto29 = Dto();
		rgbSceneDto29.Prem = new RgbPremDto
		{
			Bright = 90,
			Cfg = new Dictionary<string, RgbPremCfgDto> { ["poison"] = new RgbPremCfgDto
			{
				Speed = 1,
				Dir = null
			} }
		};
		Reject(t, "dir-null", rgbSceneDto29, "bad_dir");
		RgbSceneDto rgbSceneDto30 = Dto();
		rgbSceneDto30.Prem = new RgbPremDto
		{
			Bright = 90,
			Cfg = new Dictionary<string, RgbPremCfgDto>()
		};
		foreach (PremiumDef item4 in RgbCatalog.Premium)
		{
			rgbSceneDto30.Prem.Cfg[item4.Id] = new RgbPremCfgDto
			{
				Speed = 50,
				Dir = RgbWireNames.Dir(item4.DefaultDir)
			};
		}
		Accept(t, "cfg-all-twelve", rgbSceneDto30);
		RgbSceneDto rgbSceneDto31 = Dto();
		rgbSceneDto31.PremUntilUnix = UnixIn(8.0) + 1;
		Reject(t, "lease-too-far", rgbSceneDto31, "lease_too_far");
		RgbSceneDto rgbSceneDto32 = Dto();
		rgbSceneDto32.PremUntilUnix = UnixIn(8.0);
		Accept(t, "lease-8-days", rgbSceneDto32);
		RgbSceneDto rgbSceneDto33 = Dto();
		rgbSceneDto33.PremUntilUnix = -1L;
		Reject(t, "lease-negative", rgbSceneDto33, "bad_range");
		RgbSceneDto rgbSceneDto34 = Dto();
		rgbSceneDto34.Prem = null;
		t.Check("validator/prem-null-defaults", RgbSceneValidator.TryParse(rgbSceneDto34, Now, out RgbScene scene, out reason) && scene.PremActive == null && scene.PremBright == 90);
	}

	private static JsonElement Parse(string json)
	{
		return JsonDocument.Parse(json).RootElement.Clone();
	}

	private static void Web(RgbTest t)
	{
		bool flag = RgbSceneValidator.TryParseWeb(Parse("{\"rev\":7,\"scene\":{\"on\":true,\"sleep_off\":false,\"looks\":{\"all\":{\"fx\":\"cycle\",\"color\":\"#00C8FF\",\"bright\":70,\"speed\":30}},\"dev_on\":{\"gpu\":false},\"prem\":{\"active\":\"aurora\",\"bright\":80,\"cfg\":{\"aurora\":{\"speed\":60,\"dir\":\"l\"}}}}}"), out long webRev, out RgbScene scene, out string reason);
		t.Check("web/accept", flag && webRev == 7 && scene.Rev == 0L && scene.PremUntilUnix == 0L && !scene.SleepOff && scene.Looks["all"].Fx == FreeFx.Cycle && scene.Looks["all"].Color.ToHex() == "#00c8ff" && !scene.GroupOn(RgbGroup.Gpu) && scene.PremActive == "aurora" && scene.CfgFor("aurora") == new RgbPremCfg(60, FxDir.L), reason);
		t.Check("web/smooth-default-on", scene.Smooth && scene.CfgFor("aurora").Style == PremStyle.Default);
		bool flag2 = RgbSceneValidator.TryParseWeb(Parse("{\"rev\":7,\"scene\":{\"on\":true,\"sleep_off\":false,\"looks\":{\"all\":{\"fx\":\"cycle\",\"color\":\"#00C8FF\",\"bright\":70,\"speed\":30}},\"dev_on\":{\"gpu\":false},\"prem\":{\"active\":\"aurora\",\"bright\":80,\"cfg\":{\"aurora\":{\"speed\":60,\"dir\":\"l\"}}}}}".Replace("\"on\":true,", "\"on\":true,\"smooth\":false,").Replace("\"cfg\":{\"aurora\"", "\"cfg\":{\"poison\":{\"speed\":40,\"dir\":\"d\",\"style\":\"grad\"},\"nebula\":{\"speed\":40,\"dir\":\"r\",\"style\":\"star\"},\"aurora\"")), out long webRev2, out RgbScene scene2, out string reason2);
		t.Check("web/accept-smooth-off-and-grad", flag2 && !scene2.Smooth && scene2.CfgFor("poison") == new RgbPremCfg(40, FxDir.D, PremStyle.Grad) && scene2.CfgFor("nebula").Style == PremStyle.Star, reason2);
		t.Check("web/grad-roundtrips-through-dto", flag2 && RgbSceneValidator.TryParse(scene2.ToDto(), DateTime.UnixEpoch, out RgbScene scene3, out string reason3) && scene3.CfgFor("poison").Style == PremStyle.Grad && scene3.CfgFor("nebula").Style == PremStyle.Star && !scene3.Smooth && scene2.ToDto().Prem.Cfg["nebula"].Style == "star" && scene.ToDto().Prem.Cfg["aurora"].Style == null);
		bool flag3 = RgbSceneValidator.TryParseWeb(Parse("{\"rev\":7,\"scene\":{\"on\":true,\"sleep_off\":false,\"looks\":{\"all\":{\"fx\":\"cycle\",\"color\":\"#00C8FF\",\"bright\":70,\"speed\":30}},\"dev_on\":{\"gpu\":false},\"prem\":{\"active\":\"aurora\",\"bright\":80,\"cfg\":{\"aurora\":{\"speed\":60,\"dir\":\"l\"}}}}}".Replace("\"dir\":\"l\"}", "\"dir\":\"l\",\"style\":\"star\"}")), out webRev2, out RgbScene scene4, out reason3);
		t.Check("web/style-on-every-catalog-effect", flag3 && scene4.CfgFor("aurora").Style == PremStyle.Star && RgbCatalog.Premium.All((PremiumDef p) => p.HasStyle && p.DefaultStyle != PremStyle.Default));
		WebReject("style-on-custom-without-style", WebMine("{\"id\":\"my1\",\"name\":\"موج من\",\"m\":\"flow\",\"pal\":[\"#FF0000\",\"#00ff00\"],\"devs\":{\"ram\":false}}", "my1", "\"my1\":{\"speed\":40,\"dir\":\"l\",\"style\":\"grad\"}"), "bad_style");
		bool flag4 = RgbSceneValidator.TryParseWeb(Parse("{\"rev\":7,\"scene\":{\"on\":true,\"sleep_off\":false,\"looks\":{\"all\":{\"fx\":\"cycle\",\"color\":\"#00C8FF\",\"bright\":70,\"speed\":30}},\"dev_on\":{\"gpu\":false},\"prem\":{\"active\":\"aurora\",\"bright\":80,\"cfg\":{\"aurora\":{\"speed\":60,\"dir\":\"l\"}}}}}".Replace("\"active\":\"aurora\"", "\"active\":\"cyber\"").Replace("\"cfg\":{\"aurora\":{\"speed\":60,\"dir\":\"l\"}}", "\"cfg\":{\"cyber\":{\"speed\":60,\"dir\":\"\"}}")), out webRev2, out RgbScene scene5, out string reason4);
		t.Check("web/stale-dirless-cfg-takes-default-dir", flag4 && scene5.CfgFor("cyber").Dir == FxDir.R, reason4);
		WebReject("dirless-cfg-on-dirless-effect-still-checked", "{\"rev\":7,\"scene\":{\"on\":true,\"sleep_off\":false,\"looks\":{\"all\":{\"fx\":\"cycle\",\"color\":\"#00C8FF\",\"bright\":70,\"speed\":30}},\"dev_on\":{\"gpu\":false},\"prem\":{\"active\":\"aurora\",\"bright\":80,\"cfg\":{\"aurora\":{\"speed\":60,\"dir\":\"l\"}}}}}".Replace("\"cfg\":{\"aurora\":{\"speed\":60,\"dir\":\"l\"}}", "\"cfg\":{\"ice\":{\"speed\":60,\"dir\":\"r\"}}"), "bad_dir");
		bool flag5 = RgbSceneValidator.TryParseWeb(Parse("{\"rev\":7,\"scene\":{\"on\":true,\"sleep_off\":false,\"looks\":{\"all\":{\"fx\":\"cycle\",\"color\":\"#00C8FF\",\"bright\":70,\"speed\":30}},\"dev_on\":{\"gpu\":false},\"prem\":{\"active\":\"aurora\",\"bright\":80,\"cfg\":{\"aurora\":{\"speed\":60,\"dir\":\"l\"}}}}}".Replace("\"on\":true,", "\"on\":true,\"power_fx\":\"dark\",")), out webRev2, out RgbScene scene6, out string reason5);
		t.Check("web/power-fx-roundtrip", flag5 && scene6.PowerFx == RgbPowerFx.Dark && scene6.ToDto().PowerFx == "dark" && scene.PowerFx == RgbPowerFx.Ignite && scene.ToDto().PowerFx == null && RgbSceneValidator.TryParse(scene6.ToDto(), DateTime.UnixEpoch, out RgbScene scene7, out reason3) && scene7.PowerFx == RgbPowerFx.Dark && scene6.WithRev(3L).PowerFx == RgbPowerFx.Dark && scene6.WithoutPremium().PowerFx == RgbPowerFx.Dark && (object)scene6.Power == null, reason5);
		WebReject("power-fx-unknown", "{\"rev\":7,\"scene\":{\"on\":true,\"sleep_off\":false,\"looks\":{\"all\":{\"fx\":\"cycle\",\"color\":\"#00C8FF\",\"bright\":70,\"speed\":30}},\"dev_on\":{\"gpu\":false},\"prem\":{\"active\":\"aurora\",\"bright\":80,\"cfg\":{\"aurora\":{\"speed\":60,\"dir\":\"l\"}}}}}".Replace("\"on\":true,", "\"on\":true,\"power_fx\":\"boom\","), "bad_power");
		WebReject("style-unknown", "{\"rev\":7,\"scene\":{\"on\":true,\"sleep_off\":false,\"looks\":{\"all\":{\"fx\":\"cycle\",\"color\":\"#00C8FF\",\"bright\":70,\"speed\":30}},\"dev_on\":{\"gpu\":false},\"prem\":{\"active\":\"aurora\",\"bright\":80,\"cfg\":{\"aurora\":{\"speed\":60,\"dir\":\"l\"}}}}}".Replace("\"dir\":\"l\"}", "\"dir\":\"l\",\"style\":\"wave\"}"), "bad_style");
		bool flag6 = RgbSceneValidator.TryParseWeb(Parse("{\"rev\":7,\"scene\":{\"on\":true,\"sleep_off\":false,\"looks\":{\"all\":{\"fx\":\"cycle\",\"color\":\"#00C8FF\",\"bright\":70,\"speed\":30}},\"dev_on\":{\"gpu\":false},\"prem\":{\"active\":\"aurora\",\"bright\":80,\"cfg\":{\"aurora\":{\"speed\":60,\"dir\":\"l\"}}}}}".Replace("\"on\":true,", "\"on\":true,\"argb_leds\":{\"aura:19af:0#0\":120,\"fusion2:5702:0#1\":300},")), out webRev2, out RgbScene scene8, out string reason6);
		t.Check("web/accept-argb-leds", flag6 && scene8.ArgbLeds.Count == 2 && scene8.ArgbLeds["aura:19af:0#0"] == 120 && RgbSceneValidator.TryParse(scene8.ToDto(), DateTime.UnixEpoch, out RgbScene scene9, out reason3) && scene9.ArgbLeds["fusion2:5702:0#1"] == 300 && scene.ArgbLeds.Count == 0 && scene.ToDto().ArgbLeds == null && scene8.WithRev(9L).ArgbLeds.Count == 2 && scene8.WithoutPremium().ArgbLeds.Count == 2, reason6);
		(string, string)[] array = new (string, string)[7]
		{
			("zero", "{\"aura:19af:0#0\":0}"),
			("over-300", "{\"aura:19af:0#0\":301}"),
			("no-hash", "{\"aura:19af:0\":60}"),
			("upper", "{\"AURA:19af:0#0\":60}"),
			("header-3-digits", "{\"aura:19af:0#100\":60}"),
			("empty-id", "{\"#0\":60}"),
			("space", "{\"aura 19af#0\":60}")
		};
		for (int num = 0; num < array.Length; num++)
		{
			var (text, text2) = array[num];
			WebReject("argb-leds-" + text, "{\"rev\":7,\"scene\":{\"on\":true,\"sleep_off\":false,\"looks\":{\"all\":{\"fx\":\"cycle\",\"color\":\"#00C8FF\",\"bright\":70,\"speed\":30}},\"dev_on\":{\"gpu\":false},\"prem\":{\"active\":\"aurora\",\"bright\":80,\"cfg\":{\"aurora\":{\"speed\":60,\"dir\":\"l\"}}}}}".Replace("\"on\":true,", "\"on\":true,\"argb_leds\":" + text2 + ","), "bad_leds");
		}
		string text3 = string.Join(",", from i in Enumerable.Range(0, 33)
			select "\"aura:19af:" + i + "#0\":60");
		WebReject("argb-leds-33-keys", "{\"rev\":7,\"scene\":{\"on\":true,\"sleep_off\":false,\"looks\":{\"all\":{\"fx\":\"cycle\",\"color\":\"#00C8FF\",\"bright\":70,\"speed\":30}},\"dev_on\":{\"gpu\":false},\"prem\":{\"active\":\"aurora\",\"bright\":80,\"cfg\":{\"aurora\":{\"speed\":60,\"dir\":\"l\"}}}}}".Replace("\"on\":true,", "\"on\":true,\"argb_leds\":{" + text3 + "},"), "bad_leds");
		WebReject("argb-leds-fraction", "{\"rev\":7,\"scene\":{\"on\":true,\"sleep_off\":false,\"looks\":{\"all\":{\"fx\":\"cycle\",\"color\":\"#00C8FF\",\"bright\":70,\"speed\":30}},\"dev_on\":{\"gpu\":false},\"prem\":{\"active\":\"aurora\",\"bright\":80,\"cfg\":{\"aurora\":{\"speed\":60,\"dir\":\"l\"}}}}}".Replace("\"on\":true,", "\"on\":true,\"argb_leds\":{\"aura:19af:0#0\":60.5},"), "bad_range");
		RgbSceneValidator.TryParseWeb(Parse("{\"rev\":7,\"scene\":{\"on\":true,\"sleep_off\":false,\"looks\":{\"all\":{\"fx\":\"cycle\",\"color\":\"#00C8FF\",\"bright\":70,\"speed\":30}},\"dev_on\":{\"gpu\":false},\"prem\":{\"active\":\"aurora\",\"bright\":80,\"cfg\":{\"aurora\":{\"speed\":60,\"dir\":\"l\"}}}}}".Replace("\"on\":true,", "\"on\":true,\"argb_leds\":{\"aura:19af:0#0\":120,\"fusion2:5702:0#1\":90},")), out webRev2, out RgbScene scene10, out reason3);
		t.Check("scene/argb-changed-devices", string.Join(",", RgbScene.ArgbChangedDevices(scene8, scene10)) == "fusion2:5702:0" && string.Join(",", RgbScene.ArgbChangedDevices(null, scene8)) == "aura:19af:0,fusion2:5702:0" && RgbScene.ArgbChangedDevices(scene8, scene8).Count == 0 && string.Join(",", RgbScene.ArgbChangedDevices(scene8, scene)) == "aura:19af:0,fusion2:5702:0");
		RgbDriverContext rgbDriverContext = new RgbDriverContext
		{
			ArgbLeds = (string id, int h) =>
			{
				if (id == "x")
				{
					return h switch
					{
						1 => 500, 
						0 => 120, 
						_ => 0, 
					};
				}
				throw new InvalidOperationException();
			}
		};
		t.Check("ctx/argb-leds-for", rgbDriverContext.ArgbLedsFor("x", 0, 120) == 120 && rgbDriverContext.ArgbLedsFor("x", 1, 120) == 120 && rgbDriverContext.ArgbLedsFor("x", 2, 120) == 60 && rgbDriverContext.ArgbLedsFor("x", 2, 40) == 40 && rgbDriverContext.ArgbLedsFor("y", 0, 120) == 60 && new RgbDriverContext().ArgbLedsFor("x", 0, 120) == 60);
		bool flag7 = RgbSceneValidator.TryParseWeb(Parse("{\"rev\":7,\"scene\":{\"on\":true,\"sleep_off\":false,\"looks\":{\"all\":{\"fx\":\"cycle\",\"color\":\"#00C8FF\",\"bright\":70,\"speed\":30}},\"dev_on\":{\"gpu\":false},\"prem\":{\"active\":\"aurora\",\"bright\":80,\"cfg\":{\"aurora\":{\"speed\":60,\"dir\":\"l\"}}}}}".Replace("\"on\":true,", "\"on\":true,\"dev_opt\":{\"ez120:1f1e:0|seg\":\"core\",\"mystic:0076:0|z:io\":\"off\"},")), out webRev2, out RgbScene scene11, out string reason7);
		t.Check("web/accept-dev-opt", flag7 && scene11.Opt("ez120:1f1e:0", "seg") == "core" && !scene11.ZoneOn("mystic:0076:0", "io") && scene11.ZoneOn("mystic:0076:0", "pch") && scene11.Opt("x", "seg") == null && RgbSceneValidator.TryParse(scene11.ToDto(), DateTime.UnixEpoch, out RgbScene scene12, out reason3) && scene12.Opt("ez120:1f1e:0", "seg") == "core" && scene.DevOpt.Count == 0 && scene.ToDto().DevOpt == null && scene11.WithRev(3L).DevOpt.Count == 2 && scene11.WithoutPremium().DevOpt.Count == 2 && scene11.WithPremUntil(5L).DevOpt.Count == 2, reason7);
		array = new (string, string)[9]
		{
			("seg-value", "{\"ez120:1f1e:0|seg\":\"half\"}"),
			("no-bar", "{\"ez120:1f1e:0seg\":\"core\"}"),
			("two-bars", "{\"a|b|seg\":\"core\"}"),
			("upper-id", "{\"EZ120|seg\":\"core\"}"),
			("unknown-opt", "{\"ez120|speed\":\"core\"}"),
			("zone-value", "{\"m|z:io\":\"dim\"}"),
			("zone-long", "{\"m|z:abcdefghi\":\"off\"}"),
			("zone-upper", "{\"m|z:IO\":\"off\"}"),
			("empty-id", "{\"|seg\":\"core\"}")
		};
		for (int num = 0; num < array.Length; num++)
		{
			var (text4, text5) = array[num];
			WebReject("dev-opt-" + text4, "{\"rev\":7,\"scene\":{\"on\":true,\"sleep_off\":false,\"looks\":{\"all\":{\"fx\":\"cycle\",\"color\":\"#00C8FF\",\"bright\":70,\"speed\":30}},\"dev_on\":{\"gpu\":false},\"prem\":{\"active\":\"aurora\",\"bright\":80,\"cfg\":{\"aurora\":{\"speed\":60,\"dir\":\"l\"}}}}}".Replace("\"on\":true,", "\"on\":true,\"dev_opt\":" + text5 + ","), "bad_opt");
		}
		string text6 = string.Join(",", from i in Enumerable.Range(0, 33)
			select "\"d" + i + "|seg\":\"core\"");
		WebReject("dev-opt-33-keys", "{\"rev\":7,\"scene\":{\"on\":true,\"sleep_off\":false,\"looks\":{\"all\":{\"fx\":\"cycle\",\"color\":\"#00C8FF\",\"bright\":70,\"speed\":30}},\"dev_on\":{\"gpu\":false},\"prem\":{\"active\":\"aurora\",\"bright\":80,\"cfg\":{\"aurora\":{\"speed\":60,\"dir\":\"l\"}}}}}".Replace("\"on\":true,", "\"on\":true,\"dev_opt\":{" + text6 + "},"), "bad_opt");
		RgbDriverContext rgbDriverContext2 = new RgbDriverContext
		{
			DevOpt = (string id, string o) =>
			{
				if (!(id == "x"))
				{
					throw new InvalidOperationException();
				}
				return "core";
			}
		};
		t.Check("ctx/opt-for", rgbDriverContext2.OptFor("x", "seg") == "core" && rgbDriverContext2.OptFor("y", "seg") == null && new RgbDriverContext().OptFor("x", "seg") == null);
		WebReject("smooth-string", "{\"rev\":7,\"scene\":{\"on\":true,\"sleep_off\":false,\"looks\":{\"all\":{\"fx\":\"cycle\",\"color\":\"#00C8FF\",\"bright\":70,\"speed\":30}},\"dev_on\":{\"gpu\":false},\"prem\":{\"active\":\"aurora\",\"bright\":80,\"cfg\":{\"aurora\":{\"speed\":60,\"dir\":\"l\"}}}}}".Replace("\"on\":true,", "\"on\":true,\"smooth\":\"yes\","), "bad_range");
		WebReject("top-unknown-key", "{\"rev\":7,\"scene\":{\"on\":true,\"sleep_off\":false,\"looks\":{\"all\":{\"fx\":\"cycle\",\"color\":\"#00C8FF\",\"bright\":70,\"speed\":30}},\"dev_on\":{\"gpu\":false},\"prem\":{\"active\":\"aurora\",\"bright\":80,\"cfg\":{\"aurora\":{\"speed\":60,\"dir\":\"l\"}}}}}".Replace("{\"rev\":7,", "{\"rev\":7,\"x\":1,"), "bad_key");
		WebReject("prem-until-present", "{\"rev\":7,\"scene\":{\"on\":true,\"sleep_off\":false,\"looks\":{\"all\":{\"fx\":\"cycle\",\"color\":\"#00C8FF\",\"bright\":70,\"speed\":30}},\"dev_on\":{\"gpu\":false},\"prem\":{\"active\":\"aurora\",\"bright\":80,\"cfg\":{\"aurora\":{\"speed\":60,\"dir\":\"l\"}}}}}".Replace("\"on\":true,", "\"on\":true,\"prem_until\":1,"), "bad_key");
		WebReject("v-present", "{\"rev\":7,\"scene\":{\"on\":true,\"sleep_off\":false,\"looks\":{\"all\":{\"fx\":\"cycle\",\"color\":\"#00C8FF\",\"bright\":70,\"speed\":30}},\"dev_on\":{\"gpu\":false},\"prem\":{\"active\":\"aurora\",\"bright\":80,\"cfg\":{\"aurora\":{\"speed\":60,\"dir\":\"l\"}}}}}".Replace("\"on\":true,", "\"on\":true,\"v\":1,"), "bad_key");
		WebReject("look-unknown-key", "{\"rev\":7,\"scene\":{\"on\":true,\"sleep_off\":false,\"looks\":{\"all\":{\"fx\":\"cycle\",\"color\":\"#00C8FF\",\"bright\":70,\"speed\":30}},\"dev_on\":{\"gpu\":false},\"prem\":{\"active\":\"aurora\",\"bright\":80,\"cfg\":{\"aurora\":{\"speed\":60,\"dir\":\"l\"}}}}}".Replace("\"speed\":30}", "\"speed\":30,\"z\":1}"), "bad_key");
		WebReject("cfg-unknown-key", "{\"rev\":7,\"scene\":{\"on\":true,\"sleep_off\":false,\"looks\":{\"all\":{\"fx\":\"cycle\",\"color\":\"#00C8FF\",\"bright\":70,\"speed\":30}},\"dev_on\":{\"gpu\":false},\"prem\":{\"active\":\"aurora\",\"bright\":80,\"cfg\":{\"aurora\":{\"speed\":60,\"dir\":\"l\"}}}}}".Replace("\"dir\":\"l\"}", "\"dir\":\"l\",\"q\":1}"), "bad_key");
		WebReject("prem-unknown-key", "{\"rev\":7,\"scene\":{\"on\":true,\"sleep_off\":false,\"looks\":{\"all\":{\"fx\":\"cycle\",\"color\":\"#00C8FF\",\"bright\":70,\"speed\":30}},\"dev_on\":{\"gpu\":false},\"prem\":{\"active\":\"aurora\",\"bright\":80,\"cfg\":{\"aurora\":{\"speed\":60,\"dir\":\"l\"}}}}}".Replace("\"bright\":80,", "\"bright\":80,\"w\":2,"), "bad_key");
		WebReject("bright-string", "{\"rev\":7,\"scene\":{\"on\":true,\"sleep_off\":false,\"looks\":{\"all\":{\"fx\":\"cycle\",\"color\":\"#00C8FF\",\"bright\":70,\"speed\":30}},\"dev_on\":{\"gpu\":false},\"prem\":{\"active\":\"aurora\",\"bright\":80,\"cfg\":{\"aurora\":{\"speed\":60,\"dir\":\"l\"}}}}}".Replace("\"bright\":70", "\"bright\":\"70\""), "bad_range");
		WebReject("bright-fraction", "{\"rev\":7,\"scene\":{\"on\":true,\"sleep_off\":false,\"looks\":{\"all\":{\"fx\":\"cycle\",\"color\":\"#00C8FF\",\"bright\":70,\"speed\":30}},\"dev_on\":{\"gpu\":false},\"prem\":{\"active\":\"aurora\",\"bright\":80,\"cfg\":{\"aurora\":{\"speed\":60,\"dir\":\"l\"}}}}}".Replace("\"bright\":70", "\"bright\":70.5"), "bad_range");
		WebReject("rev-negative", "{\"rev\":7,\"scene\":{\"on\":true,\"sleep_off\":false,\"looks\":{\"all\":{\"fx\":\"cycle\",\"color\":\"#00C8FF\",\"bright\":70,\"speed\":30}},\"dev_on\":{\"gpu\":false},\"prem\":{\"active\":\"aurora\",\"bright\":80,\"cfg\":{\"aurora\":{\"speed\":60,\"dir\":\"l\"}}}}}".Replace("\"rev\":7", "\"rev\":-1"), "bad_range");
		WebReject("rev-missing", "{\"rev\":7,\"scene\":{\"on\":true,\"sleep_off\":false,\"looks\":{\"all\":{\"fx\":\"cycle\",\"color\":\"#00C8FF\",\"bright\":70,\"speed\":30}},\"dev_on\":{\"gpu\":false},\"prem\":{\"active\":\"aurora\",\"bright\":80,\"cfg\":{\"aurora\":{\"speed\":60,\"dir\":\"l\"}}}}}".Replace("\"rev\":7,", ""), "bad_range");
		WebReject("not-object", "[1,2]", "null");
		WebReject("scene-missing", "{\"rev\":1}", "null");
		WebReject("inner-validator-reason", "{\"rev\":7,\"scene\":{\"on\":true,\"sleep_off\":false,\"looks\":{\"all\":{\"fx\":\"cycle\",\"color\":\"#00C8FF\",\"bright\":70,\"speed\":30}},\"dev_on\":{\"gpu\":false},\"prem\":{\"active\":\"aurora\",\"bright\":80,\"cfg\":{\"aurora\":{\"speed\":60,\"dir\":\"l\"}}}}}".Replace("\"cycle\"", "\"plasma\""), "bad_fx");
		string text7 = "{\"rev\":7,\"scene\":{\"on\":true,\"sleep_off\":false,\"looks\":{\"all\":{\"fx\":\"cycle\",\"color\":\"#00C8FF\",\"bright\":70,\"speed\":30}},\"dev_on\":{\"gpu\":false},\"prem\":{\"active\":\"aurora\",\"bright\":80,\"cfg\":{\"aurora\":{\"speed\":60,\"dir\":\"l\"}}}}}".Replace("\"on\":true,", "\"on\":true,\"looks\":{\"all\":{\"fx\":\"static\",\"color\":\"#000000\",\"bright\":1,\"speed\":1}},");
		text7 = text7.Replace("{\"rev\":7,", "{\"rev\":7" + new string(' ', 8192) + ",");
		WebReject("too-big", text7, "too_big");
		void WebReject(string row, string json, string text8)
		{
			bool flag8 = RgbSceneValidator.TryParseWeb(Parse(json), out long _, out RgbScene _, out string reason8);
			t.Check("web/reject-" + row, !flag8 && reason8 == text8, "reason=" + reason8);
		}
	}

	private static void PremiumGate(RgbTest t)
	{
		RgbScene rgbScene = PremScene(null, 50, "d", 90, 0L);
		RgbScene rgbScene2 = PremScene("poison", 50, "d", 90, 0L);
		RgbScene next = new RgbScene(0L, on: true, sleepOff: false, rgbScene2.Looks, rgbScene2.DevOn, "poison", 90, new Dictionary<string, RgbPremCfg> { ["poison"] = new RgbPremCfg(50, FxDir.D, PremStyle.Grad) }, 0L);
	}

	private static void Json(RgbTest t)
	{
		JsonSerializerOptions options = new JsonSerializerOptions();
		string text = JsonSerializer.Serialize(PremScene("poison", 55, "l", 70, UnixIn(2.0)).ToDto(), options);
		string text2 = JsonSerializer.Serialize(JsonSerializer.Deserialize<RgbSceneDto>(text, options), options);
		t.Check("json/scene-round-trip-stable", text == text2);
		t.Check("json/scene-pinned-keys", text.Contains("\"sleep_off\":", StringComparison.Ordinal) && text.Contains("\"prem_until\":", StringComparison.Ordinal) && text.Contains("\"dev_on\":", StringComparison.Ordinal) && text.Contains("\"v\":1", StringComparison.Ordinal));
		RgbSceneDto dto = JsonSerializer.Deserialize<RgbSceneDto>(text, options);
		t.Check("json/scene-revalidates", RgbSceneValidator.TryParse(dto, Now, out RgbScene scene, out string _) && scene.PremActive == "poison" && scene.CfgFor("poison") == new RgbPremCfg(55, FxDir.L));
		string text3 = JsonSerializer.Serialize(new RgbStatusDto
		{
			Rev = 3L,
			EpochMs = 1790000000000L,
			Policy = "hold",
			LeaseOk = true,
			Configured = true,
			Scanned = true,
			Transports = new RgbTransportsDto
			{
				Hid = "ok",
				Smbus = "no_consent",
				Nvapi = "ok"
			},
			Ram = new RgbRamDto
			{
				Consent = false,
				Smbios = "corsair_ddr4",
				Sticks = 2,
				Slots = new List<int> { 1, 3 }
			},
			Groups = new List<RgbGroupDto>
			{
				new RgbGroupDto
				{
					Id = "gpu",
					Name = "RTX",
					Count = 1,
					Kind = "card",
					Anim = "slow",
					Fps = 2,
					Leds = "multi",
					State = "ok"
				}
			},
			Devices = new List<RgbDeviceDto>
			{
				new RgbDeviceDto
				{
					Id = "nv:10de:2c05:1458:4181:0:75",
					Family = "GigabyteGpu",
					Brand = "gigabyte",
					Name = "x",
					Groups = new List<string> { "gpu" },
					State = "owned"
				}
			},
			ConflictSources = new List<string> { "C8" },
			Conflict = new RgbConflictDto
			{
				Src = "C8",
				Name = "OpenRGB",
				CloseId = 8,
				Devices = new List<string> { "mb" }
			}
		}, options);
		t.Check("json/status-round-trip-stable", text3 == JsonSerializer.Serialize(JsonSerializer.Deserialize<RgbStatusDto>(text3, options), options) && text3.Contains("\"conflict_sources\":[\"C8\"]", StringComparison.Ordinal) && text3.Contains("\"close_id\":8", StringComparison.Ordinal) && text3.Contains("\"epoch_ms\":", StringComparison.Ordinal) && text3.Contains("\"lease_ok\":true", StringComparison.Ordinal));
		string actual = JsonSerializer.Serialize(new RgbLeaseDto
		{
			Game = true,
			GpuBusy = true
		}, options);
		t.Eq("json/lease-keys", "{\"game\":true,\"gpu_busy\":true}", actual);
		string actual2 = JsonSerializer.Serialize(new RgbCloseResultDto
		{
			Found = new List<string> { "OpenRGB" },
			Stopped = new List<string>(),
			Terminated = new List<string> { "OpenRGB" },
			CameBack = false
		}, options);
		t.Eq("json/close-keys", "{\"found\":[\"OpenRGB\"],\"stopped\":[],\"terminated\":[\"OpenRGB\"],\"came_back\":false}", actual2);
	}

	private static void Catalog(RgbTest t)
	{
		string actual = string.Join(",", RgbCatalog.Premium.Select((PremiumDef p) => p.Id));
		t.Eq("catalog/order", "poison,candy,onyx,cyber,vapor,aurora,lava,ocean,nebula,ice,sunset,isfahan,chase,siren,beat,spin,sakura,lagoon,darkmatter,blizzard,storm,maelstrom,bloom,duotone", actual);
		string actual2 = string.Join(",", RgbCatalog.Premium.Select((PremiumDef p) => p.Motion));
		t.Eq("catalog/motions", "drip,candy_s,embers,cyber_s,vapor_s,aurora_s,lava_s,ocean_s,stars,sparkle,sunset_s,isfahan_s,chase_s,siren_s,beat_s,spin,sakura,lagoon_s,darkmatter_s,snow,storm_s,maelstrom_s,bloom_s,duotone_s", actual2);
		t.Eq("catalog/grad-motions", "poison_g,candy_g,onyx_g,cyber_g,vapor_g,aurora_g,fire,ocean_g,nebula_g,ice_g,sunset_g,isfahan_g,chase_g,siren_g,beat,spin_g,sakura_g,water,dark,blizzard_g,storm_g,maelstrom_g,bloom,duotone_g", string.Join(",", RgbCatalog.Premium.Select((PremiumDef p) => p.GradMotion)));
		t.Eq("catalog/default-styles", "SGSSGGGGSSGGSSGSSGGSSGGG", string.Concat(RgbCatalog.Premium.Select((PremiumDef p) => (p.DefaultStyle != PremStyle.Grad) ? "S" : "G")));
		string actual3 = string.Join(",", RgbCatalog.Premium.Select((PremiumDef p) => p.Dirs + ":" + RgbWireNames.Dir(p.DefaultDir)));
		t.Eq("catalog/dirs-and-defaults", "lrud:d,lrud:r,lrud:u,lrud:r,lrud:r,lr:r,ud:u,lrud:r,lrud:r,:,lrud:d,lr:r,lrud:d,:,:,lr:r,ud:d,:,lrud:r,lrud:d,:,lr:r,:,lr:r", actual3);
		string actual4 = string.Join(",", RgbCatalog.Premium.Select((PremiumDef p) => string.Join("", p.PaletteHex)));
		t.Eq("catalog/palettes", "#2bff1c#e4ff00,#ff6fd8#6fd6ff,#6734ff#ff7a1a#ffd23f,#fcee0a#00f0ff#ff2a6d,#ff71ce#b967ff#01cdfe,#3dffa2#00d4c8#8a5cff,#ff1e00#ff6a00#ffb000,#0038ff#00b4ff#3dffe0,#7b2cff#ff3cac#2b86ff,#f2feff#7fd8ff#2f7bff,#ffb347#ff5e62#6a3cff,#18d2c3#1f4fff#ffc933,#ffd23f#ff5a00,#ff1e3c#2b6bff,#ff2e63#7a0a2a,#00e5ff#6a3cff,#3a0f22#ff8fab#ffd1dc,#0a3d62#1fb5d3#c8fbff,#6a0dad#ff4fb0,#ffffff#9fd3ff#1d4f8f,#00e5ff#ff2e97#7b2ff7#e6f7ff,#00b4d8#023e8a#90e0ef,#7b2ff7#ff4fb0#3a86ff,#ff2e97#00e5ff", actual4);
		t.Check("catalog/names", RgbCatalog.ById("candy").Name == "Cotton Candy" && RgbCatalog.ById("cyber").Name == "Cyberpunk");
		t.Check("catalog/no-fresh-badge", !RgbCatalog.Premium.Any((PremiumDef p) => p.Fresh));
		t.Check("catalog/lookup", RgbCatalog.IsPremiumId("ocean") && !RgbCatalog.IsPremiumId("Ocean") && !RgbCatalog.IsPremiumId(null) && (object)RgbCatalog.ById("nope") == null);
		t.Check("catalog/dir-allowed", RgbCatalog.DirAllowed("lava", FxDir.U) && !RgbCatalog.DirAllowed("lava", FxDir.L) && RgbCatalog.DirAllowed("ice", FxDir.None) && !RgbCatalog.DirAllowed("ice", FxDir.R) && !RgbCatalog.DirAllowed("poison", FxDir.None) && !RgbCatalog.DirAllowed("nope", FxDir.None));
		t.Eq("catalog/free-ids", "static,breath,wave,cycle,music,fill,softwave,comet,twinkle,heartbeat", string.Join(",", RgbCatalog.FreeFxIds));

		RgbSceneDto rainbowDto = Dto();
		rainbowDto.Looks["all"] = new RgbLookDto
		{
			Fx = "fill",
			Color = "#ff8000",
			Bright = 80,
			Speed = 40,
			Rainbow = true
		};
		bool rbOk = RgbSceneValidator.TryParse(rainbowDto, Now, out RgbScene rbScene, out string rbWhy) && rbScene.Looks["all"].Fx == FreeFx.Fill && rbScene.Looks["all"].Rainbow && rbScene.ToDto().Looks["all"].Rainbow && rbScene.ToDto().Looks["all"].Fx == "fill";
		t.Check("look/rainbow-round-trip", rbOk, rbWhy);
		RgbSceneDto plainDto = Dto();
		plainDto.Looks["all"] = new RgbLookDto
		{
			Fx = "comet",
			Color = "#00ff00",
			Bright = 80,
			Speed = 40
		};
		t.Check("look/rainbow-default-off", RgbSceneValidator.TryParse(plainDto, Now, out RgbScene plScene, out string plWhy) && !plScene.Looks["all"].Rainbow && !plScene.ToDto().Looks["all"].Rainbow, plWhy);
	}

	private static string WebMine(string mine, string active = "my1", string cfg = "\"my1\":{\"speed\":40,\"dir\":\"l\"}")
	{
		return "{\"rev\":3,\"scene\":{\"on\":true,\"sleep_off\":true,\"looks\":{\"all\":{\"fx\":\"static\",\"color\":\"#7c4dff\",\"bright\":85,\"speed\":45}},\"prem\":{\"active\":" + ((active == null) ? "null" : ("\"" + active + "\"")) + ",\"bright\":90,\"cfg\":{" + cfg + "}},\"mine\":[" + mine + "]}}";
	}

	private static void Mine(RgbTest t)
	{
		RgbTest t2 = t;
		bool flag = RgbSceneValidator.TryParseWeb(Parse(WebMine("{\"id\":\"my1\",\"name\":\"موج من\",\"m\":\"flow\",\"pal\":[\"#FF0000\",\"#00ff00\"],\"devs\":{\"ram\":false}}")), out long webRev, out RgbScene scene, out string reason);
		PremiumDef premiumDef = scene.PremDef("my1");
		t2.Check("mine/web-accept", flag && scene.Mine.Count == 1 && (object)premiumDef != null && premiumDef.Motion == "flow" && premiumDef.Name == "موج من" && premiumDef.PaletteHex.SequenceEqual(new string[4] { "#ff0000", "#00ff00", "#ff0000", "#00ff00" }) && scene.Mine[0].Hex.Count == 2 && scene.PremActive == "my1" && scene.CfgFor("my1") == new RgbPremCfg(40, FxDir.L) && !scene.PremOn(RgbGroup.Ram) && scene.PremOn(RgbGroup.Mb) && scene.PremOn(RgbGroup.Argb) && scene.PremOn(RgbGroup.Gpu), reason);
		t2.Check("mine/roundtrip", flag && RgbSceneValidator.TryParse(scene.ToDto(), DateTime.UnixEpoch, out RgbScene scene2, out string _) && scene2.Mine.Count == 1 && scene2.Mine[0].SameAs(scene.Mine[0]) && scene2.PremActive == "my1" && scene.WithRev(4L).Mine.Count == 1 && scene.WithPremUntil(9L).Mine.Count == 1 && scene.WithoutPremium().Mine.Count == 1 && scene.WithoutPremium().PremOn(RgbGroup.Ram), reason);
		RgbCustomFx rgbCustomFx = RgbCustom.Build(new RgbMineDto
		{
			Id = "my7",
			Name = "x",
			Motion = "fire",
			Pal = new List<string> { "#010203", "#040506", "#070809" }
		});
		t2.Check("mine/pad-three", rgbCustomFx != null && rgbCustomFx.Def.PaletteHex.SequenceEqual(new string[4] { "#010203", "#040506", "#070809", "#010203" }) && rgbCustomFx.Def.DefaultDir == FxDir.U && rgbCustomFx.Def.Dirs == "ud");
		t2.Check("mine/motions-table", RgbCustom.Motions.SequenceEqual(RgbCatalog.Premium.Select((PremiumDef p) => p.Motion).Concat(new string[11]
		{
			"music", "msi-wave", "flow", "soft", "ripple", "aurora", "fire", "chase", "beat", "vortex",
			"bloom"
		})));
		int[] array = new int[3] { 2, 3, 4 };
		RgbTest rgbTest;
		string row;
		int ok;
		for (int num = 0; num < array.Length; rgbTest.Check(row, (byte)ok != 0), num++)
		{
			int count = array[num];
			List<string> list = new string[4] { "#010203", "#040506", "#070809", "#0a0b0c" }.Take(count).ToList();
			RgbCustomFx rgbCustomFx2 = RgbCustom.Build(new RgbMineDto
			{
				Id = "my6",
				Name = "Wave",
				Motion = "msi-wave",
				Pal = list,
				Devs = new Dictionary<string, bool>
				{
					["mb"] = true,
					["ram"] = true,
					["gpu"] = true
				}
			});
			t2.Check("mine/native-wave-exact-palette-count-" + count, rgbCustomFx2 != null && rgbCustomFx2.Hex.SequenceEqual(list) && rgbCustomFx2.Def.PaletteHex.SequenceEqual(list) && rgbCustomFx2.Def.Dirs == "lr" && rgbCustomFx2.Def.DefaultDir == FxDir.R && !rgbCustomFx2.Def.HasStyle);
			rgbTest = t2;
			row = "mine/native-wave-argb-only-roundtrip-" + count;
			if (rgbCustomFx2 != null && rgbCustomFx2.On(RgbGroup.Argb) && !rgbCustomFx2.On(RgbGroup.Mb) && !rgbCustomFx2.On(RgbGroup.Ram) && !rgbCustomFx2.On(RgbGroup.Gpu))
			{
				RgbCustomFx rgbCustomFx3 = RgbCustom.Build(rgbCustomFx2.ToDto());
				if (rgbCustomFx3 != null)
				{
					ok = (rgbCustomFx3.SameAs(rgbCustomFx2) ? 1 : 0);
					continue;
				}
			}
			ok = 0;
		}
		RgbCustomFx rgbCustomFx4 = Mus("music", new Dictionary<string, string>
		{
			["mb"] = "bass",
			["gpu"] = "treble",
			["ram"] = "all"
		});
		RgbTest rgbTest2 = t2;
		int ok2;
		if (rgbCustomFx4 != null && rgbCustomFx4.BandFor(RgbGroup.Mb) == RgbBand.Bass && rgbCustomFx4.BandFor(RgbGroup.Gpu) == RgbBand.Treble && rgbCustomFx4.BandFor(RgbGroup.Argb) == RgbBand.All && rgbCustomFx4.Def.PaletteHex.Length == 2 && !rgbCustomFx4.Def.HasStyle)
		{
			Dictionary<string, string> bands = rgbCustomFx4.ToDto().Bands;
			if (bands != null && bands.Count == 2 && bands["mb"] == "bass")
			{
				ok2 = ((!bands.ContainsKey("ram")) ? 1 : 0);
				goto IL_0605;
			}
		}
		ok2 = 0;
		goto IL_0605;
		IL_0605:
		rgbTest2.Check("mine/music-bands", (byte)ok2 != 0);
		t2.Check("mine/music-bands-rejected", Mus("drip", new Dictionary<string, string> { ["mb"] = "bass" }) == null && Mus("music", new Dictionary<string, string> { ["mb"] = "sub" }) == null && Mus("music", new Dictionary<string, string> { ["cpu"] = "bass" }) == null && Mus("music", null) != null);
		t2.Check("mine/music-band-change-is-a-new-effect", rgbCustomFx4 != null && !rgbCustomFx4.SameAs(Mus("music", new Dictionary<string, string>
		{
			["mb"] = "mid",
			["gpu"] = "treble"
		})) && rgbCustomFx4.SameAs(Mus("music", new Dictionary<string, string>
		{
			["mb"] = "bass",
			["gpu"] = "treble"
		})));
		RgbCustomFx rgbCustomFx5 = RgbCustom.Build(new RgbMineDto
		{
			Id = "my8",
			Name = "x",
			Motion = "drip",
			Pal = new List<string> { "#010203", "#040506" }
		});
		PremiumDef premiumDef2 = RgbCatalog.ById("poison");
		t2.Check("mine/shape-carries-both-styles", rgbCustomFx5 != null && rgbCustomFx5.Def.GradMotion == premiumDef2.GradMotion && rgbCustomFx5.Def.DefaultStyle == premiumDef2.DefaultStyle && rgbCustomFx5.Def.Dirs == premiumDef2.Dirs && rgbCustomFx5.Def.DefaultDir == premiumDef2.DefaultDir && rgbCustomFx5.Def.HasStyle && RgbCatalog.Premium.All((PremiumDef p) =>
		{
			RgbCustomFx rgbCustomFx7 = RgbCustom.Build(new RgbMineDto
			{
				Id = "my9",
				Name = "x",
				Motion = p.Motion,
				Pal = new List<string> { "#010203", "#040506" }
			});
			return rgbCustomFx7 != null && rgbCustomFx7.Def.GradMotion == p.GradMotion && rgbCustomFx7.Def.DefaultStyle == p.DefaultStyle;
		}));
		RgbCustomFx rgbCustomFx6 = RgbCustom.Build(new RgbMineDto
		{
			Id = "my8",
			Name = "x",
			Motion = "flow",
			Pal = new List<string> { "#010203", "#040506" }
		});
		t2.Check("mine/legacy-motion-still-accepted", rgbCustomFx6 != null && !rgbCustomFx6.Def.HasStyle);
		t2.Check("mine/ids", RgbCustom.IsId("my1") && RgbCustom.IsId("my12") && RgbCustom.IsId("my99") && !RgbCustom.IsId("my0") && !RgbCustom.IsId("my01") && !RgbCustom.IsId("my100") && !RgbCustom.IsId("MY1") && !RgbCustom.IsId("m1") && !RgbCustom.IsId(null) && RgbCatalog.Premium.All((PremiumDef p) => !RgbCustom.IsId(p.Id)));
		t2.Check("mine/default-none", RgbScene.Default.Mine.Count == 0 && RgbScene.Default.ToDto().Mine == null && (object)RgbScene.Default.PremDef("my1") == null);
		(string, string, string)[] array2 = new (string, string, string)[15]
		{
			("id-zero", "\"my1\"", "\"my0\""),
			("id-upper", "\"my1\"", "\"MY1\""),
			("id-catalog", "\"my1\"", "\"lava\""),
			("name-empty", "\"موج من\"", "\"\""),
			("name-long", "\"موج من\"", "\"" + new string('x', 25) + "\""),
			("name-spaces", "\"موج من\"", "\" موج\""),
			("name-bidi", "\"موج من\"", "\"a\\u202eb\""),
			("name-control", "\"موج من\"", "\"a\\u0007\""),
			("motion-grad-key", "\"flow\"", "\"poison_g\""),
			("motion-glitch", "\"flow\"", "\"glitch\""),
			("motion-none", "\"m\":\"flow\",", ""),
			("pal-one", "[\"#FF0000\",\"#00ff00\"]", "[\"#FF0000\"]"),
			("pal-bad-hex", "\"#00ff00\"", "\"#00ff0\""),
			("pal-five", "[\"#FF0000\",\"#00ff00\"]", "[\"#000001\",\"#000002\",\"#000003\",\"#000004\",\"#000005\"]"),
			("devs-key", "\"ram\":false", "\"cpu\":false")
		};
		for (int num = 0; num < array2.Length; num++)
		{
			var (row2, oldValue, newValue) = array2[num];
			Bad(row2, WebMine("{\"id\":\"my1\",\"name\":\"موج من\",\"m\":\"flow\",\"pal\":[\"#FF0000\",\"#00ff00\"],\"devs\":{\"ram\":false}}".Replace(oldValue, newValue)), "bad_mine");
		}
		Bad("duplicate-id", WebMine("{\"id\":\"my1\",\"name\":\"موج من\",\"m\":\"flow\",\"pal\":[\"#FF0000\",\"#00ff00\"],\"devs\":{\"ram\":false}},{\"id\":\"my1\",\"name\":\"موج من\",\"m\":\"flow\",\"pal\":[\"#FF0000\",\"#00ff00\"],\"devs\":{\"ram\":false}}"), "bad_mine");
		Bad("thirteen", WebMine(string.Join(",", from i in Enumerable.Range(1, 13)
			select "{\"id\":\"my1\",\"name\":\"موج من\",\"m\":\"flow\",\"pal\":[\"#FF0000\",\"#00ff00\"],\"devs\":{\"ram\":false}}".Replace("\"my1\"", "\"my" + i + "\""))), "too_many");
		Bad("active-missing", WebMine("{\"id\":\"my1\",\"name\":\"موج من\",\"m\":\"flow\",\"pal\":[\"#FF0000\",\"#00ff00\"],\"devs\":{\"ram\":false}}", "my2", ""), "bad_prem_id");
		Bad("cfg-missing", WebMine("{\"id\":\"my1\",\"name\":\"موج من\",\"m\":\"flow\",\"pal\":[\"#FF0000\",\"#00ff00\"],\"devs\":{\"ram\":false}}", null, "\"my2\":{\"speed\":40,\"dir\":\"l\"}"), "bad_prem_id");
		Bad("cfg-dir-none-on-flow", WebMine("{\"id\":\"my1\",\"name\":\"موج من\",\"m\":\"flow\",\"pal\":[\"#FF0000\",\"#00ff00\"],\"devs\":{\"ram\":false}}", "my1", "\"my1\":{\"speed\":40,\"dir\":\"\"}"), "bad_dir");
		Bad("cfg-dir-on-beat", WebMine("{\"id\":\"my1\",\"name\":\"موج من\",\"m\":\"flow\",\"pal\":[\"#FF0000\",\"#00ff00\"],\"devs\":{\"ram\":false}}".Replace("\"flow\"", "\"beat\"")), "bad_dir");
		Bad("cfg-grad-on-flow", WebMine("{\"id\":\"my1\",\"name\":\"موج من\",\"m\":\"flow\",\"pal\":[\"#FF0000\",\"#00ff00\"],\"devs\":{\"ram\":false}}", "my1", "\"my1\":{\"speed\":40,\"dir\":\"l\",\"style\":\"grad\"}"), "bad_style");
		Bad("item-unknown-key", WebMine("{\"id\":\"my1\",\"name\":\"موج من\",\"m\":\"flow\",\"pal\":[\"#FF0000\",\"#00ff00\"],\"devs\":{\"ram\":false}}".Replace("\"id\":", "\"x\":1,\"id\":")), "bad_key");
		string mine = string.Join(",", from i in Enumerable.Range(1, 12)
			select "{\"id\":\"my1\",\"name\":\"موج من\",\"m\":\"flow\",\"pal\":[\"#FF0000\",\"#00ff00\"],\"devs\":{\"ram\":false}}".Replace("\"my1\"", "\"my" + i + "\"").Replace("موج من", "افکت شماره " + i));
		bool flag2 = RgbSceneValidator.TryParseWeb(Parse(WebMine(mine)), out webRev, out RgbScene scene3, out string reason3);
		t2.Check("mine/twelve-fit-8kb", flag2 && scene3.Mine.Count == 12 && Encoding.UTF8.GetByteCount(WebMine(mine)) < 8192, reason3);
		RgbScene prev = W("{\"id\":\"my1\",\"name\":\"موج من\",\"m\":\"flow\",\"pal\":[\"#FF0000\",\"#00ff00\"],\"devs\":{\"ram\":false}}");
		string mine2 = "{\"id\":\"my1\",\"name\":\"موج من\",\"m\":\"flow\",\"pal\":[\"#FF0000\",\"#00ff00\"],\"devs\":{\"ram\":false}}," + "{\"id\":\"my1\",\"name\":\"موج من\",\"m\":\"flow\",\"pal\":[\"#FF0000\",\"#00ff00\"],\"devs\":{\"ram\":false}}".Replace("\"my1\"", "\"my2\"");
		void Bad(string text, string json, string text2)
		{
			bool flag3 = RgbSceneValidator.TryParseWeb(Parse(json), out long _, out RgbScene _, out string reason4);
			t2.Check("mine/reject-" + text, !flag3 && reason4 == text2, "reason=" + reason4);
		}
		static RgbCustomFx? Mus(string m, Dictionary<string, string>? bands2)
		{
			return RgbCustom.Build(new RgbMineDto
			{
				Id = "my5",
				Name = "x",
				Motion = m,
				Pal = new List<string> { "#00ff00", "#ff0000" },
				Bands = bands2
			});
		}
		static RgbScene W(string mine3, string? active = "my1")
		{
			if (!RgbSceneValidator.TryParseWeb(Parse(WebMine(mine3, active, "")), out long _, out RgbScene scene4, out string reason4))
			{
				throw new InvalidOperationException(reason4);
			}
			return scene4;
		}
	}

	private static IReadOnlySet<string> Set(params string[] s)
	{
		return new HashSet<string>(s, StringComparer.Ordinal);
	}

	private static void Conflicts(RgbTest t)
	{
		IReadOnlySet<string> readOnlySet = Set();
		IReadOnlyList<string> readOnlyList = RgbConflictTable.PresentFrom(Set("LightingService"), readOnlySet, openRgbPort: false);
		t.Check("gv8/armoury-yields-asus-board-only", readOnlyList.SequenceEqual(new string[1] { "C1" }) && RgbConflictTable.YieldSource("asus", RgbFamily.AuraUsb, Set(readOnlyList.ToArray()))?.BannerName == "Armoury Crate" && !RgbConflictTable.Yields("gigabyte", RgbFamily.GigabyteGpu, Set(readOnlyList.ToArray())));
		IReadOnlySet<string> presentSources = Set(RgbConflictTable.PresentFrom(Set("RGBFusion"), readOnlySet, openRgbPort: false).ToArray());
		t.Eq("gv8/rgb-fusion-yields-gigabyte-gpu", "RGB Fusion", RgbConflictTable.YieldSource("gigabyte", RgbFamily.GigabyteGpu, presentSources)?.BannerName);
		IReadOnlySet<string> presentSources2 = Set(RgbConflictTable.PresentFrom(Set("LedKeeper", "LightKeeperService"), readOnlySet, openRgbPort: false).ToArray());
		t.Eq("gv8/msi-center-yields-mystic", "MSI Center", RgbConflictTable.YieldSource("msi", RgbFamily.MysticLight, presentSources2)?.BannerName);
		IReadOnlyList<string> readOnlyList2 = RgbConflictTable.PresentFrom(Set("DCv2", "LEDKeeper2", "MSI.CentralServer", "MSI.TerminalServer", "MSI_Case_Service", "MSI_Central_Service", "Mystic_Light_Service"), readOnlySet, openRgbPort: false);
		IReadOnlyList<string> readOnlyList3 = RgbConflictTable.PresentFrom(Set("DCv2", "MSI.CentralServer", "MSI.TerminalServer", "MSI_Case_Service", "MSI_Central_Service"), readOnlySet, openRgbPort: false);
		t.Check("gv8/msi-center-2071-lighting-parts-yield-gpu", readOnlyList2.SequenceEqual(new string[1] { "C5" }) && RgbConflictTable.YieldSource("msi", RgbFamily.MsiGpu, Set(readOnlyList2.ToArray()))?.BannerName == "MSI Center");
		t.Check("gv8/msi-center-suite-alone-is-no-conflict", readOnlyList3.Count == 0, string.Join(",", readOnlyList3));
		IReadOnlySet<string> presentSources3 = Set(RgbConflictTable.PresentFrom(Set("iCUE"), readOnlySet, openRgbPort: false).ToArray());
		t.Check("gv8/icue-yields-ram-not-board", RgbConflictTable.YieldSource("corsair", RgbFamily.CorsairDram, presentSources3)?.BannerName == "iCUE" && !RgbConflictTable.Yields("asus", RgbFamily.AuraUsb, presentSources3));
		IReadOnlySet<string> c8 = Set(RgbConflictTable.PresentFrom(readOnlySet, readOnlySet, openRgbPort: true).ToArray());
		t.Check("gv8/openrgb-port-yields-everything", Enum.GetValues<RgbFamily>().All((RgbFamily f) => RgbConflictTable.YieldSource(RgbWireNames.BrandOf(f), f, c8)?.BannerName == "OpenRGB"));
		IReadOnlySet<string> presentSources4 = Set(RgbConflictTable.PresentFrom(Set("LightingService"), readOnlySet, openRgbPort: false).ToArray());
		t.Check("gv8/brand-mismatch-no-yield", !RgbConflictTable.Yields("msi", RgbFamily.MysticLight, presentSources4) && !RgbConflictTable.Yields("msi", RgbFamily.MsiGpu, presentSources4));
		IReadOnlySet<string> presentSources5 = Set(RgbConflictTable.PresentFrom(Set("SignalRgb"), readOnlySet, openRgbPort: false).ToArray());
		t.Eq("gv8/signalrgb-yields-sapphire", "SignalRGB", RgbConflictTable.YieldSource("sapphire", RgbFamily.SapphireGpu, presentSources5)?.BannerName);
		t.Eq("conflict/banner-order-c8-first", "C8", RgbConflictTable.YieldSource("asus", RgbFamily.AuraUsb, Set("C1", "C7", "C8"))?.Id);
		t.Eq("conflict/banner-order-c7-before-brand", "C7", RgbConflictTable.YieldSource("asus", RgbFamily.AuraUsb, Set("C1", "C7"))?.Id);
		t.Check("conflict/case-insensitive-exact", RgbConflictTable.PresentFrom(Set("lightingservice"), readOnlySet, openRgbPort: false).Contains("C1") && !RgbConflictTable.PresentFrom(Set("LightingService2"), readOnlySet, openRgbPort: false).Contains("C1"));
		t.Check("conflict/service-detected", RgbConflictTable.PresentFrom(readOnlySet, Set("CorsairService"), openRgbPort: false).Contains("C6"));
		t.Check("conflict/dynamic-lighting-never-yields", !Enum.GetValues<RgbFamily>().Any((RgbFamily f) => RgbConflictTable.Yields(RgbWireNames.BrandOf(f), f, Set("C10"))));
		t.Check("conflict/l-connect-yields-lianli-only", RgbConflictTable.YieldSource("lianli", RgbFamily.LianLiWireless, Set("C11"))?.BannerName == "L-Connect" && !RgbConflictTable.Yields("msi", RgbFamily.MsiEz120, Set("C11")) && RgbConflictTable.PresentFrom(Set("l-connect 3"), readOnlySet, openRgbPort: false).Contains("C11") && RgbConflictTable.PresentFrom(readOnlySet, Set("L-Connect-Service"), openRgbPort: false).Contains("C11"));
		IReadOnlySet<string> presentSources6 = Set(RgbConflictTable.PresentFrom(Set("firestorm"), readOnlySet, openRgbPort: false).ToArray());
		t.Check("conflict/firestorm-yields-zotac-only-no-close", RgbConflictTable.YieldSource("zotac", RgbFamily.ZotacGpu, presentSources6)?.Id == "C12" && !RgbConflictTable.Yields("gigabyte", RgbFamily.Fusion2Usb, presentSources6) && RgbConflictTable.ById("C12").CloseId == 0 && !RgbConflictTable.IsValidCloseId(12) && !RgbConflictTable.PresentFrom(Set("FireStormOther"), readOnlySet, openRgbPort: false).Contains("C12"));
		t.Check("conflict/close-ids", RgbConflictTable.CloseIds.SequenceEqual(new int[7] { 1, 2, 3, 5, 6, 8, 11 }) && new int[5] { 0, 4, 7, 9, 10 }.All((int i) => !RgbConflictTable.IsValidCloseId(i)));
		t.Check("conflict/close-c3-gcc-exe-only", RgbConflictTable.Close(3).Services.Count == 0 && RgbConflictTable.Close(3).Processes.SequenceEqual(new string[1] { "GCC" }) && RgbConflictTable.Close(3).VendorFolder == "GIGABYTE" && RgbConflictTable.Close(3).FlashNames.Contains("FlashBios") && RgbConflictTable.Close(3).ClientsFirst);
		t.Check("conflict/close-c6-icue-device-services", RgbConflictTable.Close(6).Services.Contains("CorsairLLAService") && !RgbConflictTable.Close(6).Services.Any((string s) => s.Contains("Update", StringComparison.OrdinalIgnoreCase)) && RgbConflictTable.Close(6).Processes.SequenceEqual(new string[2] { "iCUE", "iCUEDevicePluginHost" }) && RgbConflictTable.Close(6).AllowedServiceImages.Contains("CueLLAccessService") && RgbConflictTable.Close(6).VendorFolder == "Corsair");
		t.Check("conflict/c6-presence-no-exe-name-as-service", !RgbConflictTable.ById("C6").Services.Contains("Corsair.Service"));
		t.Check("conflict/close-c1-lighting-service-only", RgbConflictTable.Close(1).Services.SequenceEqual(new string[1] { "LightingService" }) && RgbConflictTable.Close(1).Processes.SequenceEqual(new string[1] { "LightingService" }));
		t.Check("conflict/close-c5-no-suite", !RgbConflictTable.Close(5).Processes.Any((string p) =>
		{
			switch (p)
			{
			case "DCv2":
			case "Dragon Center":
			case "MSI Center":
				return true;
			default:
				return false;
			}
		}));
		t.Check("conflict/close-id-matches-source", RgbConflictTable.Sources.Where((RgbConflictSourceDef s) => s.CloseId != 0).All((RgbConflictSourceDef s) => RgbConflictTable.Close(s.CloseId).SourceId == s.Id));
	}
}
