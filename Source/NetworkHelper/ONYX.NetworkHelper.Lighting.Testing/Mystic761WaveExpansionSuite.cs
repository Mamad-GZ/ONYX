using System;
using System.Collections.Generic;
using System.Linq;
using ONYX.NetworkHelper.Lighting.Drivers;
using ONYX.Rgb;
using ONYX.Rgb.Testing;

namespace ONYX.NetworkHelper.Lighting.Testing;

public sealed class Mystic761WaveExpansionSuite : IRgbSelftestSuite
{
	private sealed record Model(string Product, string Ms, string Label, bool Jrgb = false);

	private sealed class Rig : IDisposable
	{
		internal readonly SimHidBackend Sim;

		internal readonly HidPort Port;

		internal readonly FakeClock Clock = new FakeClock(1000000L);

		internal readonly Dictionary<int, int> Counts = new Dictionary<int, int>();

		internal readonly Dictionary<string, string> Options = new Dictionary<string, string>(StringComparer.Ordinal);

		internal readonly byte[] Baseline;

		internal readonly MysticLightDevice? Dev;

		private long _revision;

		internal List<byte[]> Sets => Sim.FeatureSetLog;

		internal Rig(string product, byte[]? baseline = null, bool plusOne = false, HidCandidate? candidate = null)
		{
			Baseline = baseline ?? Baseline(290, 80);
			HidCandidate c = candidate ?? Candidate();
			Sim = new SimHidBackend(new RgbTrace(), c)
			{
				FeatureCountPlusOne = plusOne,
				FeatureResponder = (byte[] request) => (request[0] != 80) ? ((request[0] != 82) ? null : new byte[64]) : Baseline
			};
			HoldGate holdGate = new HoldGate();
			holdGate.SetPolicy(RgbPolicy.Animate);
			MysticLightFamily mysticLightFamily = new MysticLightFamily();
			RgbPlatformFacts facts = new RgbPlatformFacts(SimSmbios.Build("Micro-Star International Co., Ltd.", product));
			Port = new HidPort(Sim, mysticLightFamily.IdentityPolicy(in c, facts), holdGate, Clock, "wave-expansion-sim");
			RgbDriverContext ctx = new RgbDriverContext
			{
				Clock = Clock,
				Host = RgbHostKind.Helper,
				Hold = holdGate,
				ArgbLeds = (string _, int header) => Counts.GetValueOrDefault(header),
				DevOpt = (string _, string key) => Options.GetValueOrDefault(key)
			};
			Dev = mysticLightFamily.Identify(Port, in c, facts, ctx) as MysticLightDevice;
		}

		internal void Apply(RgbOutput output)
		{
			if (Dev == null)
			{
				return;
			}
			Clock.Advance(1000L);
			if (!Port.BeginBurst(++_revision))
			{
				return;
			}
			try
			{
				Dev.Apply(output);
			}
			finally
			{
				Port.EndBurst();
			}
		}

		public void Dispose()
		{
			Port.Close();
		}
	}

	private static readonly Model[] Models = new Model[18]
	{
		new Model("PRO B850-P WIFI (MS-7E56)", "7e56", "pro-b850-p", Jrgb: true),
		new Model("B850 GAMING PLUS WIFI (MS-7E56)", "7e56", "b850-gaming-plus"),
		new Model("B850 GAMING PLUS WIFI PZ (MS-7E75)", "7e75", "b850-gaming-plus-pz"),
		new Model("MAG B850 TOMAHAWK MAX WIFI (MS-7E62)", "7e62", "b850-tomahawk-max"),
		new Model("MPG B850 EDGE TI WIFI (MS-7E62)", "7e62", "b850-edge-ti"),
		new Model("MAG B850M MORTAR WIFI (MS-7E61)", "7e61", "b850m-mortar"),
		new Model("B850M GAMING PLUS WIFI (MS-7E66)", "7e66", "b850m-gaming-plus"),
		new Model("PRO B850M-A WIFI (MS-7E66)", "7e66", "pro-b850m-a", Jrgb: true),
		new Model("MAG X870 TOMAHAWK WIFI (MS-7E51)", "7e51", "x870-tomahawk"),
		new Model("X870 GAMING PLUS WIFI (MS-7E47)", "7e47", "x870-gaming-plus"),
		new Model("PRO X870-P WIFI (MS-7E47)", "7e47", "pro-x870-p"),
		new Model("MPG X870E CARBON WIFI (MS-7E49)", "7e49", "x870e-carbon"),
		new Model("MPG X870E EDGE TI WIFI (MS-7E59)", "7e59", "x870e-edge-ti"),
		new Model("MAG X870E TOMAHAWK WIFI (MS-7E59)", "7e59", "x870e-tomahawk"),
		new Model("MAG Z890 TOMAHAWK WIFI (MS-7E32)", "7e32", "z890-tomahawk"),
		new Model("Z890 GAMING PLUS WIFI (MS-7E34)", "7e34", "z890-gaming-plus"),
		new Model("PRO Z890-P WIFI (MS-7E34)", "7e34", "pro-z890-p"),
		new Model("MEG Z890 UNIFY-X (MS-7E20)", "7e20", "z890-unify-x")
	};

	private static readonly Rgb8[] Colors = new Rgb8[4]
	{
		new Rgb8(18, 52, 86),
		new Rgb8(120, 154, 188),
		new Rgb8(222, 18, 52),
		new Rgb8(86, 120, 154)
	};

	private static readonly RgbHwIntent Steady = new RgbHwIntent(HwMode.Static, new Rgb8(170, 187, 204), 0, 100);

	public string Name => "mystic-761-wave-expansion";

	public int Order => 34;

	public RgbHostKind Host => RgbHostKind.Helper;

	public void Run(RgbTest t)
	{
		t.Eq("catalogue/exact-expanded-model-count", Models.Length, Mystic761WaveProfiles.All.Count);
		Model[] models = Models;
		foreach (Model model in models)
		{
			try
			{
				CheckModel(t, model);
			}
			catch (Exception ex)
			{
				t.Check(model.Label + "/exception", ok: false, ex.GetType().Name + ": " + ex.Message);
			}
		}
		Admission(t);
		Malformed(t);
		FieldsAndPolicy(t);
		Failure(t);
	}

	private static void CheckModel(RgbTest t, Model model)
	{
		string text = model.Label + "/";
		Mystic761Profile profile = Mystic761Profile.ForName("MSI " + model.Product);
		int[] array = ((!model.Jrgb) ? new int[4] { 0, 1, 2, 3 } : new int[4] { 0, 1, 2, 9 });
		string row = text + "exact-profile-row-and-wave-capabilities";
		Mystic761WaveProfile waveProfile = profile.WaveProfile;
		t.Check(row, (object)waveProfile != null && waveProfile.MsNumber == model.Ms && Enumerable.Range(0, 4).Select(profile.Row).SequenceEqual(array) && Enumerable.Range(0, 4).All((int h) => profile.SupportsUserWave(h) == (!model.Jrgb || h < 3)));
		Rig rig = new Rig(model.Product);
		try
		{
			MysticLightDevice dev = rig.Dev;
			t.Check(text + "discovery-identifies-without-any-write", dev != null && rig.Port.Promoted && rig.Sim.SendCount == 0 && rig.Sim.FeatureGetLog.Count == 1 && rig.Sim.FeatureGetLog[0][0] == 80 && rig.Sim.OutputLog.Count == 0);
			if (dev == null)
			{
				return;
			}
			t.Check(text + "user-wave-advertised-without-expanding-meteor", (dev.Caps.HwModes & RgbHwModes.UserWave) != 0 && (dev.Caps.HwModes & RgbHwModes.Meteor) != 0 == (model.Label == "pro-b850-p") && dev.Caps.PreferHwForFree == (model.Ms == "7e56") && dev.Caps.PreferHwForStatic == (model.Ms == "7e56"));
			string row2 = text + "physical-fourth-header-and-group";
			int ok;
			if (dev.NamedZones.SequenceEqual(new string[4]
			{
				"jargb1",
				"jargb2",
				"jargb3",
				model.Jrgb ? "jrgb1" : "jaf"
			}) && dev.Zones.Count == 4 && dev.Zones.Take(3).All((RgbZone z) => z.Kind == RgbZoneKind.ArgbHeader && z.Group == RgbGroup.Argb))
			{
				if (!model.Jrgb)
				{
					RgbZone rgbZone = dev.Zones[3];
					ok = ((rgbZone.Kind == RgbZoneKind.ArgbHeader && rgbZone.Group == RgbGroup.Argb && rgbZone.LedCount == 240) ? 1 : 0);
				}
				else
				{
					RgbZone rgbZone = dev.Zones[3];
					ok = ((rgbZone.Kind == RgbZoneKind.Rgb12vHeader && rgbZone.Group == RgbGroup.Mb && rgbZone.LedCount == 1) ? 1 : 0);
				}
			}
			else
			{
				ok = 0;
			}
			t.Check(row2, (byte)ok != 0);
			if (model.Ms != "7e56")
			{
				RgbSceneDto rgbSceneDto = RgbScene.Default.ToDto();
				rgbSceneDto.On = true;
				rgbSceneDto.Looks["all"] = new RgbLookDto
				{
					Fx = "wave",
					Color = "#123456",
					Bright = 60,
					Speed = 50
				};
				if (!RgbSceneValidator.TryParse(rgbSceneDto, new DateTime(2026, 10, 15, 0, 0, 0, DateTimeKind.Utc), out RgbScene scene, out string reason))
				{
					throw new InvalidOperationException(reason);
				}
				string row3 = text + "ordinary-free-wave-retains-software-streaming";
				RgbDevicePlan rgbDevicePlan = RgbResolver.Resolve(scene, dev, RgbPolicy.Animate, premiumAllowed: true);
				t.Check(row3, rgbDevicePlan != null && rgbDevicePlan.Kind == RgbOutputKind.Frame && rgbDevicePlan.Streaming);
				rgbSceneDto.Looks["all"].Fx = "static";
				if (!RgbSceneValidator.TryParse(rgbSceneDto, new DateTime(2026, 10, 15, 0, 0, 0, DateTimeKind.Utc), out scene, out reason))
				{
					throw new InvalidOperationException(reason);
				}
				string row4 = text + "ordinary-static-retains-direct-output";
				rgbDevicePlan = RgbResolver.Resolve(scene, dev, RgbPolicy.Animate, premiumAllowed: true);
				t.Check(row4, rgbDevicePlan != null && rgbDevicePlan.Kind == RgbOutputKind.Frame);
			}
			int[] array2 = new int[3] { 2, 3, 4 };
			for (int num = 0; num < array2.Length; num++)
			{
				int n = array2[num];
				RgbScene scene2 = Scene(n, n == 3);
				RgbDevicePlan rgbDevicePlan2 = RgbResolver.Resolve(scene2, dev, RgbPolicy.Animate, premiumAllowed: true);
				t.Check(text + "resolver-selects-autonomous-wave-" + n, rgbDevicePlan2 != null && rgbDevicePlan2.Kind == RgbOutputKind.Hw && !rgbDevicePlan2.Streaming && rgbDevicePlan2.Hw.Length == 4 && rgbDevicePlan2.Hw.Take(model.Jrgb ? 3 : 4).All((RgbHwIntent i) => i.Mode == HwMode.UserWave) && (!model.Jrgb || rgbDevicePlan2.Hw[3].Mode == HwMode.Static));
				RgbOutput output = RgbRenderer.Compose(rgbDevicePlan2, scene2, RgbLedMap.Map(dev), 1.0, premiumAllowed: true, new Rgb8[dev.Zones.Sum((RgbZone z) => z.LedCount)], null, 1L);
				int count = rig.Sets.Count;
				rig.Apply(output);
				if (rig.Sets.Count <= count)
				{
					t.Check(text + "native-config-written-" + n, ok: false);
					continue;
				}
				List<byte[]> sets = rig.Sets;
				byte[] packet = sets[sets.Count - 1];
				byte[] palette = Colors.Take(n).SelectMany((Rgb8 c) => new byte[3] { c.R, c.G, c.B }).Concat(Enumerable.Repeat((byte)0, (4 - n) * 3))
					.ToArray();
				t.Check(text + "single-config-exact-palette-count-flags-" + n, rig.Sets.Count == count + 1 && packet.Length == 290 && packet[0] == 80 && Enumerable.Range(0, model.Jrgb ? 3 : 4).All((int h) => packet[1 + h * 16] == 1 && packet[14 + h * 16] == n - 1 && packet[15 + h * 16] == ((n == 3) ? 109 : 45) && packet[16 + h * 16] == 30 && packet.AsSpan(2 + h * 16, 12).SequenceEqual(palette)));
				t.Check(text + "untouched-controller-rows-and-volatile-only-" + n, Untouched(rig.Baseline, packet, array) && packet[289] == 0 && rig.Sim.OutputLog.Count == 0 && (!model.Jrgb || (packet[145] == 2 && packet[160] == 1)));
				for (int num2 = 0; num2 < 120; num2++)
				{
					rig.Apply(output);
				}
				t.Check(text + "no-recurring-frame-traffic-" + n, rig.Sets.Count == count + 1 && dev.TakeFrameOutcome() == RgbFrameOutcome.CompletedUnchanged && !dev.Policy761.ConfigDone);
			}
			RgbOutput output2 = Hw(model, Wave(4));
			for (int num3 = 0; num3 < 4; num3++)
			{
				rig.Counts[num3] = 7 + num3 * 2;
			}
			rig.Apply(output2);
			string row5 = text + "explicit-independent-wave-spans";
			int ok2;
			if (Enumerable.Range(0, model.Jrgb ? 3 : 4).All((int h) =>
			{
				List<byte[]> sets11 = rig.Sets;
				return sets11[sets11.Count - 1][16 + h * 16] == 7 + h * 2;
			}))
			{
				if (model.Jrgb)
				{
					List<byte[]> sets2 = rig.Sets;
					ok2 = ((sets2[sets2.Count - 1][160] == 1) ? 1 : 0);
				}
				else
				{
					ok2 = 1;
				}
			}
			else
			{
				ok2 = 0;
			}
			t.Check(row5, (byte)ok2 != 0);
			rig.Options["z:jargb2"] = "off";
			rig.Apply(output2);
			string row6 = text + "disabled-header-cleared-independently";
			List<byte[]> sets3 = rig.Sets;
			int ok3;
			if (sets3[sets3.Count - 1][17] == 0)
			{
				List<byte[]> sets4 = rig.Sets;
				if (sets4[sets4.Count - 1].AsSpan(18, 12).IndexOfAnyExcept<byte>(0) < 0)
				{
					List<byte[]> sets5 = rig.Sets;
					if (sets5[sets5.Count - 1][1] == 1)
					{
						List<byte[]> sets6 = rig.Sets;
						if (sets6[sets6.Count - 1][33] == 1)
						{
							if (model.Jrgb)
							{
								List<byte[]> sets7 = rig.Sets;
								ok3 = ((sets7[sets7.Count - 1][145] == 2) ? 1 : 0);
							}
							else
							{
								ok3 = 1;
							}
							goto IL_0a19;
						}
					}
				}
			}
			ok3 = 0;
			goto IL_0a19;
			IL_0e65:
			string row7;
			int ok4;
			t.Check(row7, (byte)ok4 != 0);
			return;
			IL_0a19:
			t.Check(row6, (byte)ok3 != 0);
			rig.Options.Clear();
			rig.Apply(output2);
			RgbOutput output3 = new RgbOutput
			{
				Kind = RgbOutputKind.Frame,
				Streaming = true,
				Frame = dev.Zones.SelectMany((RgbZone z, int i) => Enumerable.Repeat(Colors[i], z.LedCount)).ToArray()
			};
			int count2 = rig.Sets.Count;
			rig.Apply(output3);
			string[] first = (from p in rig.Sets.Skip(count2 + 1)
				select Convert.ToHexString(p.AsSpan(2, 2))).ToArray();
			t.Check(text + "native-to-direct-restores-mapped-headers", rig.Sets.Count == count2 + 5 && rig.Sets[count2][0] == 80 && first.SequenceEqual((!model.Jrgb) ? new string[4] { "0800", "0400", "0401", "0402" } : new string[4] { "0200", "0400", "0401", "0402" }) && rig.Sets.Skip(count2 + 1).All((byte[] p) => p[0] == 81 && p.Length == 727) && dev.Policy761.ConfigDone);
			if (model.Label != "pro-b850-p")
			{
				t.Check(text + "direct-entry-also-retains-unowned-and-master-rows", Untouched(rig.Baseline, rig.Sets[count2], array) && rig.Sets[count2][289] == 0);
			}
			count2 = rig.Sets.Count;
			rig.Apply(output3);
			t.Check(text + "duplicate-direct-frame-silent", rig.Sets.Count == count2);
			rig.Apply(output2);
			count2 = rig.Sets.Count;
			rig.Apply(output3);
			t.Check(text + "second-native-switch-repopulates-identical-old-frame", rig.Sets.Count == count2 + 5);
			rig.Apply(output2);
			dev.Reinit(RgbReinitReason.Resume);
			count2 = rig.Sets.Count;
			rig.Apply(output2);
			rig.Apply(output2);
			string row8 = text + "resume-restores-native-exactly-once";
			int ok5;
			if (rig.Sets.Count == count2 + 1 && !dev.Policy761.ConfigDone)
			{
				List<byte[]> sets8 = rig.Sets;
				if (sets8[sets8.Count - 1][0] == 80)
				{
					List<byte[]> sets9 = rig.Sets;
					ok5 = ((sets9[sets9.Count - 1][1] == 1) ? 1 : 0);
					goto IL_0da0;
				}
			}
			ok5 = 0;
			goto IL_0da0;
			IL_0da0:
			t.Check(row8, (byte)ok5 != 0);
			rig.Apply(new RgbOutput
			{
				Kind = RgbOutputKind.Off
			});
			row7 = text + "off-stops-only-owned-rows";
			if (array.All((int num4) =>
			{
				List<byte[]> sets11 = rig.Sets;
				return sets11[sets11.Count - 1][1 + num4 * 16] == 0;
			}))
			{
				byte[] baseline = rig.Baseline;
				List<byte[]> sets10 = rig.Sets;
				if (Untouched(baseline, sets10[sets10.Count - 1], array))
				{
					ok4 = (rig.Sets.Where((byte[] p) => p[0] == 80).All((byte[] p) => p[289] == 0) ? 1 : 0);
					goto IL_0e65;
				}
			}
			ok4 = 0;
			goto IL_0e65;
		}
		finally
		{
			if (rig != null)
			{
				((IDisposable)rig).Dispose();
			}
		}
	}

	private static void Admission(RgbTest t)
	{
		string[] array = new string[6] { "B850 GAMING PLUS WIFI II (MS-7E56)", "UNKNOWN (MS-7E56)", "MAG X870 TOMAHAWK WIFI (MS-7E99)", "MAG B850 TOMAHAWK MAX WIFI", "mag b850 tomahawk max wifi (ms-7e62)", "MAG Z790 TOMAHAWK MAX WIFI (MS-7E25)" };
		foreach (string text in array)
		{
			string text2 = text.Replace(' ', '_');
			t.Check("admission/not-inferred-from-shared-id/" + text2, (object)Mystic761WaveProfiles.FindExact("MSI " + text) == null && !Mystic761Profile.ForName("MSI " + text).SupportsUserWave(0));
			using Rig rig = new Rig(text);
			string row = "admission/no-wave-and-no-write/" + text2;
			MysticLightDevice? dev = rig.Dev;
			t.Check(row, (dev == null || (dev.Caps.HwModes & RgbHwModes.UserWave) != RgbHwModes.UserWave) && rig.Sim.SendCount == 0);
		}
		using Rig rig2 = new Rig("MAG Z890 TOMAHAWK WIFI (MS-7E32)", null, plusOne: false, Candidate() with
		{
			Vid = 5218,
			Pid = 32306,
			UsagePage = 1,
			Usage = 0
		});
		t.Check("admission/already-supported-own-pid-native-after-readonly-identity", rig2.Dev != null && rig2.Port.Promoted && (rig2.Dev.Caps.HwModes & RgbHwModes.UserWave) != 0 && rig2.Sim.SendCount == 0 && rig2.Sim.FeatureGetLog.Select((byte[] p) => p[0]).SequenceEqual(new byte[2] { 82, 80 }));
		using Rig rig3 = new Rig("MAG Z890 TOMAHAWK WIFI (MS-7E32)", null, plusOne: false, Candidate() with
		{
			Vid = 5218,
			Pid = 32288,
			UsagePage = 1,
			Usage = 0
		});
		MysticLightDevice? dev2 = rig3.Dev;
		t.Check("admission/contradictory-own-pid-cannot-enable-wave", (dev2 == null || (dev2.Caps.HwModes & RgbHwModes.UserWave) != RgbHwModes.UserWave) && rig3.Sim.SendCount == 0);
	}

	private static void Malformed(RgbTest t)
	{
		Model[] models = Models;
		foreach (Model model in models)
		{
			(string, byte[], bool)[] array = new (string, byte[], bool)[3]
			{
				("short", Baseline(289, 80), false),
				("wrong-report-id", Baseline(290, 144), false),
				("unconfirmed-return-count", Baseline(290, 80), true)
			};
			for (int j = 0; j < array.Length; j++)
			{
				var (text, baseline, plusOne) = array[j];
				using Rig rig = new Rig(model.Product, baseline, plusOne);
				t.Check("malformed/" + model.Label + "/" + text, rig.Dev == null && !rig.Port.Promoted && rig.Sim.SendCount == 0 && rig.Sim.FeatureGetLog.Count == 1);
			}
		}
	}

	private static void FieldsAndPolicy(RgbTest t)
	{
		Model model = Models.Single((Model m) => m.Label == "b850-gaming-plus");
		using Rig rig = new Rig(model.Product);
		MysticLightDevice dev = rig.Dev;
		if (dev == null)
		{
			t.Check("policy/identify", ok: false);
			return;
		}
		Mystic761Profile profile = Mystic761Profile.ForName("MSI " + model.Product);
		(int, int)[] array = new (int, int)[6]
		{
			(0, 0),
			(33, 0),
			(34, 1),
			(66, 1),
			(67, 2),
			(100, 2)
		};
		for (int num = 0; num < array.Length; num++)
		{
			var (speed, num2) = array[num];
			rig.Apply(Hw(model, Wave(4) with
			{
				Speed = speed
			}));
			string row = "fields/speed-three-level-boundary-" + speed;
			List<byte[]> sets = rig.Sets;
			int ok;
			if (sets[sets.Count - 1][15] == 44 + num2)
			{
				List<byte[]> sets2 = rig.Sets;
				ok = ((sets2[sets2.Count - 1][16] == 30) ? 1 : 0);
			}
			else
			{
				ok = 0;
			}
			t.Check(row, (byte)ok != 0);
		}
		int[] array2 = new int[6] { 0, 20, 40, 60, 80, 100 };
		for (int num = 0; num < array2.Length; num++)
		{
			int num3 = array2[num];
			rig.Apply(Hw(model, Wave(4) with
			{
				Bright = num3
			}));
			List<byte[]> sets3 = rig.Sets;
			byte[] array3 = sets3[sets3.Count - 1];
			t.Check("fields/brightness-step-" + num3, ((array3[15] >> 2) & 7) == num3 / 20 && (uint)array3[1] == ((num3 != 0) ? 1u : 0u) && (num3 != 0 || array3.AsSpan(2, 12).IndexOfAnyExcept<byte>(0) < 0));
		}
		RgbHwIntent rgbHwIntent = Wave(2);
		rig.Apply(Hw(model, rgbHwIntent));
		List<byte[]> sets4 = rig.Sets;
		byte[] array4 = sets4[sets4.Count - 1];
		Mystic761Policy policy = dev.Policy761;
		t.Check("policy/valid-expansion-vector", Mystic761Hardware.Valid(rig.Baseline, array4, profile));
		t.Check("policy/unarmed-wave-refused", !policy.Allows(HidReportKind.FeatureSet, array4, out HidRateClass rate, out string reason));
		(int, byte)[] array5 = new (int, byte)[12]
		{
			(0, 144),
			(14, 0),
			(14, 4),
			(15, 237),
			(15, 47),
			(15, 61),
			(8, 1),
			(75, 0),
			(287, 0),
			(289, 1),
			(16, 0),
			(16, 241)
		};
		for (int num = 0; num < array5.Length; num++)
		{
			(int, byte) tuple2 = array5[num];
			int item = tuple2.Item1;
			byte item2 = tuple2.Item2;
			byte[] array6 = array4.ToArray();
			array6[item] = item2;
			policy.ArmHardware(array6);
			t.Check("policy/refuse-unsafe-or-unowned-mutation-" + item + "-" + item2, !policy.Allows(HidReportKind.FeatureSet, array6, out rate, out reason));
		}
		policy.ArmHardware(null);
		int sendCount = rig.Sim.SendCount;
		RgbHwIntent[] array7 = new RgbHwIntent[4]
		{
			rgbHwIntent with
			{
				Wave = null
			},
			rgbHwIntent with
			{
				Color = Rgb8.Black
			},
			default,
			default
		};
		RgbWavePalette? wave = rgbHwIntent.Wave;
		RgbHwIntent rgbHwIntent2 = rgbHwIntent with
		{
			Wave = wave.Value with
			{
				Count = 1
			}
		};
		array7[2] = rgbHwIntent2;
		wave = rgbHwIntent.Wave;
		rgbHwIntent2 = rgbHwIntent with
		{
			Wave = wave.Value with
			{
				Count = 5
			}
		};
		array7[3] = rgbHwIntent2;
		RgbHwIntent[] array8 = array7;
		foreach (RgbHwIntent wave2 in array8)
		{
			rig.Apply(Hw(model, wave2));
		}
		t.Check("policy/malformed-user-intents-have-no-io", rig.Sim.SendCount == sendCount);
		using Rig rig2 = new Rig(Models.Single((Model m) => m.Label == "pro-b850m-a").Product);
		rig2.Apply(new RgbOutput
		{
			Kind = RgbOutputKind.Hw,
			Hw = Enumerable.Repeat(Wave(4), 4).ToArray()
		});
		t.Check("policy/pro-b850m-jrgb-is-never-treated-as-addressable-wave", rig2.Sim.SendCount == 0);
	}

	private static void Failure(RgbTest t)
	{
		Model model = Models.Single((Model m) => m.Label == "x870e-carbon");
		using Rig rig = new Rig(model.Product);
		MysticLightDevice dev = rig.Dev;
		if (dev == null)
		{
			t.Check("failure/identify", ok: false);
			return;
		}
		rig.Sim.FailAt.Add(rig.Sim.CallCount + 1);
		rig.Apply(Hw(model, Wave(4)));
		int callCount = rig.Sim.CallCount;
		rig.Apply(Hw(model, Wave(4)));
		dev.Reinit(RgbReinitReason.Resume);
		rig.Apply(Hw(model, Wave(4)));
		t.Check("failure/rejected-wave-never-cached-or-retried-on-disabled-port", rig.Sets.Count == 0 && rig.Sim.CallCount == callCount && rig.Port.Health == DeviceHealthState.Disabled && !dev.Policy761.ConfigDone);
	}

	private static RgbHwIntent Wave(int n, bool reverse = false)
	{
		return new RgbHwIntent(HwMode.UserWave, Colors[0], 50, 60)
		{
			Wave = new RgbWavePalette(n, Colors[0], Colors[1], (n > 2) ? Colors[2] : Rgb8.Black, (n > 3) ? Colors[3] : Rgb8.Black, reverse)
		};
	}

	private static RgbOutput Hw(Model model, RgbHwIntent wave)
	{
		return new RgbOutput
		{
			Kind = RgbOutputKind.Hw,
			Hw = new RgbHwIntent[4]
			{
				wave,
				wave,
				wave,
				model.Jrgb ? Steady : wave
			}
		};
	}

	private static bool Untouched(byte[] baseline, byte[] packet, int[] ownedRows)
	{
		return (from row in Enumerable.Range(0, 18)
			where !ownedRows.Contains(row)
			select row).All((int row) => packet.AsSpan(1 + row * 16, 16).SequenceEqual(baseline.AsSpan(1 + row * 16, 16)));
	}

	private static RgbScene Scene(int n, bool reverse)
	{
		RgbSceneDto rgbSceneDto = RgbScene.Default.ToDto();
		rgbSceneDto.On = true;
		rgbSceneDto.Smooth = false;
		rgbSceneDto.Looks["all"] = new RgbLookDto
		{
			Fx = "static",
			Color = "#aabbcc",
			Bright = 100,
			Speed = 0
		};
		rgbSceneDto.Mine = new List<RgbMineDto>
		{
			new RgbMineDto
			{
				Id = "my1",
				Name = "Source Wave",
				Motion = "msi-wave",
				Pal = new string[4] { "#123456", "#789abc", "#de1234", "#56789a" }.Take(n).ToList()
			}
		};
		rgbSceneDto.Prem = new RgbPremDto
		{
			Active = "my1",
			Bright = 60,
			Cfg = new Dictionary<string, RgbPremCfgDto> { ["my1"] = new RgbPremCfgDto
			{
				Speed = 50,
				Dir = (reverse ? "l" : "r")
			} }
		};
		if (!RgbSceneValidator.TryParse(rgbSceneDto, new DateTime(2026, 10, 15, 0, 0, 0, DateTimeKind.Utc), out RgbScene scene, out string reason))
		{
			throw new InvalidOperationException(reason);
		}
		return scene;
	}

	private static byte[] Baseline(int length = 290, byte id = 80)
	{
		byte[] array = (from i in Enumerable.Range(0, length)
			select (byte)((i * 37 + 11) % 251)).ToArray();
		array[0] = id;
		if (length == 290)
		{
			array[289] = 1;
		}
		return array;
	}

	private static HidCandidate Candidate()
	{
		return new HidCandidate("\\\\?\\hid#vid_0db0&pid_0076#wave-expansion-sim", 3504, 118, -1, 65280, 1, 65, 65, 761, "{wave-expansion}", "");
	}
}
