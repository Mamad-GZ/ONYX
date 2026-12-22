using System;
using System.Collections.Generic;
using System.Linq;
using ONYX.NetworkHelper.Lighting.Drivers;
using ONYX.Rgb;
using ONYX.Rgb.Testing;

namespace ONYX.NetworkHelper.Lighting.Testing;

public sealed class MysticLegacyGen2Suite : IRgbSelftestSuite
{
	private sealed class Rig : IDisposable
	{
		internal readonly SimHidBackend Sim;

		internal readonly HidPort Port;

		internal readonly MysticLegacyGen2Device Dev;

		internal readonly FakeClock Clock = new FakeClock(1000000L);

		internal readonly Dictionary<string, string> Options = new Dictionary<string, string>(StringComparer.Ordinal);

		private long _revision;

		internal Rig(MysticLegacyGen2Profile profile, int[]? counts = null)
		{
			Rig rig = this;
			HoldGate holdGate = new HoldGate();
			holdGate.SetPolicy(RgbPolicy.Animate);
			Sim = new SimHidBackend(info: new HidCandidate("sim:legacy-gen2", 3504, 118, 0, 1, 0, 64, 64, 725, "sim", "7E25TEST"), trace: new RgbTrace())
			{
				FeatureResponder = (byte[] _) =>
				{
					byte[] array2 = new byte[185];
					array2[0] = 82;
					return array2;
				}
			};
			Port = new HidPort(Sim, new MysticIdentityPolicy(any: true, firmwareQuery: false, get50: false), holdGate, Clock, "sim:legacy-gen2");
			byte[] array = new byte[200];
			array[0] = 82;
			Port.GetFeature(array, out var _);
			RgbDriverContext ctx = new RgbDriverContext
			{
				Clock = Clock,
				Hold = holdGate,
				Host = RgbHostKind.Helper,
				ArgbLeds = (string _, int h) =>
				{
					int[]? array2 = counts;
					return (array2 != null) ? array2[h] : 0;
				},
				DevOpt = (string _, string key) => rig.Options.GetValueOrDefault(key)
			};
			int[] counts2 = (from h in Enumerable.Range(0, 3)
				select ctx.ArgbLedsFor("mystic:7e25", h, 200)).ToArray();
			MysticLegacyGen2Policy mysticLegacyGen2Policy = new MysticLegacyGen2Policy(profile, counts2);
			Port.Promote(mysticLegacyGen2Policy, MysticLegacyGen2Device.DirectCaps);
			Dev = MysticLegacyGen2Device.Create(Port, ctx, "mystic:7e25", profile, mysticLegacyGen2Policy, "fixture");
		}

		internal RgbOutput Frame()
		{
			List<Rgb8> list = new List<Rgb8>();
			foreach (RgbZone zone in Dev.Zones)
			{
				Rgb8 element;
				if (zone.Kind != RgbZoneKind.MbStrip)
				{
					if (zone.Kind == RgbZoneKind.Rgb12vHeader)
					{
						element = Blue;
					}
					else if (zone.Index != 0)
					{
						element = ((zone.Index == 1) ? Green : Blue);
					}
					else
					{
						element = Red;
					}
				}
				else
				{
					element = Red;
				}
				list.AddRange(Enumerable.Repeat(element, zone.LedCount));
			}
			return new RgbOutput
			{
				Kind = RgbOutputKind.Frame,
				Frame = list.ToArray(),
				Streaming = true
			};
		}

		internal void Apply(RgbOutput output)
		{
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
			Dev.Close();
		}
	}

	private static readonly MysticLegacyGen2Profile Tomahawk = MysticLegacyGen2Profile.TomahawkMax;

	private static readonly MysticLegacyGen2Profile Edge = MysticLegacyGen2Profile.EdgeTiMax;

	private static readonly Rgb8 Red = new Rgb8(241, 2, 3);

	private static readonly Rgb8 Green = new Rgb8(4, 229, 6);

	private static readonly Rgb8 Blue = new Rgb8(7, 8, 217);

	public string Name => "mystic-legacy-gen2";

	public int Order => 33;

	public RgbHostKind Host => RgbHostKind.Helper;

	public void Run(RgbTest t)
	{
		Vectors(t);
		Policies(t);
		Rendering(t);
		FailureAndRediscovery(t);
	}

	private static void Vectors(RgbTest t)
	{
		string s = "5201000000080000008000010000002A0000008000010000002A0000008000000000002800000080003C000000002800000080003C010000002800000082003C0100000028000000800025000000A90000009F00010000002800000080000100000028000000800001000000280000008000010000002800000080000100000028000000800001000000280000008000010000002800000080000100000028000000800001000000280000008000010000002A000000800000";
		string s2 = "5200000000080000008000000000002A0000008000000000002A000000800025000000290000008000C825000000290000008000C825000000290000008200C80100000028000000800025000000A9000000B100010000002800000080000100000028000000800001000000280000008000010000002800000080000100000028000000800001000000280000008000010000002800000080000100000028000000800001000000280000008000010000002A000000800000";
		t.Check("vectors/source-packed185", Convert.FromHexString(s).AsSpan().SequenceEqual(MysticLegacyGen2Builder.Config(Tomahawk, new int[3] { 60, 60, 60 })));
		t.Check("vectors/source-split185", Convert.FromHexString(s2).AsSpan().SequenceEqual(MysticLegacyGen2Builder.Config(Tomahawk, new int[3] { 200, 200, 200 })));
		t.Check("vectors/234-packed-235-split", MysticLegacyGen2Builder.Packed(Tomahawk, new int[3] { 77, 78, 78 }) && !MysticLegacyGen2Builder.Packed(Tomahawk, new int[3] { 78, 78, 78 }));
		t.Check("vectors/native-onboard-not-in-direct-boundary", Edge.Onboard == 6 && Edge.DirectOnboard == 0 && MysticLegacyGen2Builder.Packed(Edge, new int[3] { 77, 78, 78 }) && !MysticLegacyGen2Builder.Packed(Edge, new int[3] { 78, 78, 78 }));
		byte[] array = MysticLegacyGen2Builder.Config(Tomahawk, new int[3] { 1, 37, 200 });
		t.Check("vectors/independent-counts41-52-63", array[41] == 1 && array[52] == 37 && array[63] == 200 && array[184] == 0);
		t.Throws<ArgumentOutOfRangeException>("vectors/count-zero-refused", () =>
		{
			MysticLegacyGen2Builder.Config(Tomahawk, new int[3] { 0, 60, 60 });
		});
		t.Throws<ArgumentOutOfRangeException>("vectors/count201-refused", () =>
		{
			MysticLegacyGen2Builder.Config(Tomahawk, new int[3] { 60, 201, 60 });
		});
		t.Throws<ArgumentOutOfRangeException>("vectors/count-shape-refused", () =>
		{
			MysticLegacyGen2Builder.Config(Tomahawk, new int[2] { 60, 60 });
		});
		t.Throws<ArgumentOutOfRangeException>("vectors/unadmitted-onboard-refused", () =>
		{
			MysticLegacyGen2Builder.Config(new MysticLegacyGen2Profile("X", 32293, 10), new int[3] { 60, 60, 60 });
		});
	}

	private static bool Allows(MysticLegacyGen2Policy p, HidReportKind kind, byte[] b)
	{
		HidRateClass rate;
		string reason;
		return p.Allows(kind, b, out rate, out reason);
	}

	private static void Policies(RgbTest t)
	{
		int[] array = new int[3] { 200, 200, 200 };
		MysticLegacyGen2Policy mysticLegacyGen2Policy = new MysticLegacyGen2Policy(Tomahawk, array);
		array[0] = 1;
		t.Eq("policy/count-snapshot-immutable", 200, mysticLegacyGen2Policy.Counts[0]);
		byte[] config = mysticLegacyGen2Policy.Config;
		t.Check("policy/unarmed-config-refused", !Allows(mysticLegacyGen2Policy, HidReportKind.FeatureSet, config));
		mysticLegacyGen2Policy.ArmConfig();
		t.Check("policy/source-config-allowed", Allows(mysticLegacyGen2Policy, HidReportKind.FeatureSet, config));
		t.Check("policy/config-arm-consumed", !Allows(mysticLegacyGen2Policy, HidReportKind.FeatureSet, config));
		for (int i = 0; i < 6; i++)
		{
			byte[] config2 = mysticLegacyGen2Policy.Config;
			int num = (new int[6] { 41, 52, 63, 61, 82, 184 })[i];
			config2[num] ^= 1;
			mysticLegacyGen2Policy.ArmConfig();
			t.Check("policy/config-mutation-" + num + "-refused", !Allows(mysticLegacyGen2Policy, HidReportKind.FeatureSet, config2));
		}
		byte[] bytes = MysticLegacyGen2Builder.Reports(Tomahawk, mysticLegacyGen2Policy.Counts, Array.Empty<Rgb8>(), black: true, new bool[4] { true, true, true, true })[0].Bytes;
		t.Check("policy/frame-before-config-refused", !Allows(mysticLegacyGen2Policy, HidReportKind.FeatureSet, bytes));
		mysticLegacyGen2Policy.NoteConfigSent();
		t.Check("policy/gen2-header0-allowed", Allows(mysticLegacyGen2Policy, HidReportKind.FeatureSet, bytes));
		bytes[3] = 1;
		t.Check("policy/gen2-header1-allowed", Allows(mysticLegacyGen2Policy, HidReportKind.FeatureSet, bytes));
		bytes[3] = 2;
		t.Check("policy/gen2-header2-allowed", Allows(mysticLegacyGen2Policy, HidReportKind.FeatureSet, bytes));
		bytes[3] = 3;
		t.Check("policy/nonexistent-header3-refused", !Allows(mysticLegacyGen2Policy, HidReportKind.FeatureSet, bytes));
		bytes[2] = 5;
		bytes[3] = 0;
		t.Check("policy/gen1-corsair-selector05-refused", !Allows(mysticLegacyGen2Policy, HidReportKind.FeatureSet, bytes));
		bytes[2] = 4;
		bytes[605] = 1;
		t.Check("policy/nonzero-tail-refused", !Allows(mysticLegacyGen2Policy, HidReportKind.FeatureSet, bytes));
		bytes[605] = 0;
		bytes[4] = 1;
		t.Check("policy/nonzero-header-padding-refused", !Allows(mysticLegacyGen2Policy, HidReportKind.FeatureSet, bytes));
		bytes[4] = 0;
		t.Check("policy/wrong-report-length-refused", !Allows(mysticLegacyGen2Policy, HidReportKind.FeatureSet, bytes[..724]));
		t.Check("policy/output84-and-get51-refused", !Allows(mysticLegacyGen2Policy, HidReportKind.Output, new byte[2] { 1, 132 }) && !Allows(mysticLegacyGen2Policy, HidReportKind.FeatureGet, new byte[1] { 81 }) && !Allows(mysticLegacyGen2Policy, HidReportKind.FeatureSet, new byte[1] { 81 }));
		mysticLegacyGen2Policy.ForgetConfig();
		t.Check("policy/reinit-revokes-frame-authority", !Allows(mysticLegacyGen2Policy, HidReportKind.FeatureSet, bytes));
		MysticLegacyGen2Policy mysticLegacyGen2Policy2 = new MysticLegacyGen2Policy(Tomahawk, new int[3] { 60, 60, 60 });
		mysticLegacyGen2Policy2.NoteConfigSent();
		t.Check("policy/split-frame-on-packed-refused", !Allows(mysticLegacyGen2Policy2, HidReportKind.FeatureSet, bytes));
		byte[] config3 = mysticLegacyGen2Policy2.Config;
		config3[184] = 1;
		mysticLegacyGen2Policy2.ArmConfig();
		t.Check("policy/nvm-save-always-refused", mysticLegacyGen2Policy2.IsSaveShaped(HidReportKind.FeatureSet, config3) && !Allows(mysticLegacyGen2Policy2, HidReportKind.FeatureSet, config3));
	}

	private static void Rendering(RgbTest t)
	{
		using Rig rig = new Rig(Tomahawk);
		int ok;
		if (rig.Dev.Zones.Count == 4)
		{
			RgbZone rgbZone = rig.Dev.Zones[0];
			if (rgbZone.Group == RgbGroup.Argb && rgbZone.Kind == RgbZoneKind.Rgb12vHeader && rgbZone.LedCount == 1 && (from z in rig.Dev.Zones.Skip(1)
				select z.Index).SequenceEqual(new int[3] { 0, 1, 2 }))
			{
				ok = (rig.Dev.Zones.Skip(1).All((RgbZone z) => z.LedCount == 60 && z.MaxLeds == 200) ? 1 : 0);
				goto IL_00e4;
			}
		}
		ok = 0;
		goto IL_00e4;
		IL_00e4:
		t.Check("device/default60-three-independent-headers", (byte)ok != 0);
		t.Check("device/direct-only-caps-no-unproven-native", rig.Dev.Caps.Class == RgbClass.UsbDirect && rig.Dev.Caps.HwModes == RgbHwModes.None && !rig.Dev.Caps.PreferHwForFree);
		t.Check("device/independent-named-argb-and-rgb", rig.Dev.NamedZones.SequenceEqual(new string[4] { "jargb1", "jargb2", "jargb3", "jrgb1" }) && rig.Dev.NamedZoneGroups.Count == 4 && rig.Dev.NamedZoneGroups.All((KeyValuePair<string, RgbGroup> x) => x.Value == RgbGroup.Argb));
		t.Eq("device/creation-read-only", 0, rig.Sim.SendCount);
		rig.Apply(rig.Frame());
		t.Check("render/packed-one-config-one-frame", rig.Sim.FeatureSetLog.Count == 2 && rig.Sim.FeatureSetLog[0].Length == 185 && rig.Sim.FeatureSetLog[1].Length == 725 && rig.Dev.TakeFrameOutcome() == RgbFrameOutcome.CompletedChanged);
		byte[] array = rig.Sim.FeatureSetLog[1];
		t.Hex("render/packed-header", "53 25 06 00 00", array.AsSpan(0, 5));
		t.Hex("render/packed-rgb-first", "07 08 D9", array.AsSpan(5, 3));
		t.Hex("render/packed-header1-after-rgb", "F1 02 03", array.AsSpan(8, 3));
		t.Hex("render/packed-header2-after-header1", "04 E5 06", array.AsSpan(188, 3));
		t.Hex("render/packed-header3-after-header2", "07 08 D9", array.AsSpan(368, 3));
		t.Check("render/packed-tail-zero", array.Skip(548).All((byte v) => v == 0));
		rig.Apply(rig.Frame());
		t.Check("render/duplicate-no-io-complete-unchanged", rig.Sim.FeatureSetLog.Count == 2 && rig.Dev.TakeFrameOutcome() == RgbFrameOutcome.CompletedUnchanged && rig.Dev.CompletedUnchanged == 1);
		rig.Options["z:jargb2"] = "off";
		rig.Apply(rig.Frame());
		List<byte[]> featureSetLog = rig.Sim.FeatureSetLog;
		array = featureSetLog[featureSetLog.Count - 1];
		t.Check("render/disabled-header2-clear-others-retained", array.Skip(188).Take(180).All((byte v) => v == 0) && array[8] == Red.R && array[368] == Blue.R);
		rig.Options.Remove("z:jargb2");
		rig.Apply(rig.Frame());
		byte r = Green.R;
		List<byte[]> featureSetLog2 = rig.Sim.FeatureSetLog;
		t.Eq("render/reenabled-header2-repopulates", r, featureSetLog2[featureSetLog2.Count - 1][188]);
		rig.Options["z:jrgb1"] = "off";
		rig.Apply(rig.Frame());
		List<byte[]> featureSetLog3 = rig.Sim.FeatureSetLog;
		int ok2;
		if (featureSetLog3[featureSetLog3.Count - 1].Skip(5).Take(3).All((byte v) => v == 0))
		{
			List<byte[]> featureSetLog4 = rig.Sim.FeatureSetLog;
			ok2 = ((featureSetLog4[featureSetLog4.Count - 1][8] == Red.R) ? 1 : 0);
		}
		else
		{
			ok2 = 0;
		}
		t.Check("render/12v-independent-off", (byte)ok2 != 0);
		rig.Apply(new RgbOutput
		{
			Kind = RgbOutputKind.Off
		});
		List<byte[]> featureSetLog5 = rig.Sim.FeatureSetLog;
		t.Check("render/off-clears-every-group", featureSetLog5[featureSetLog5.Count - 1].Skip(5).All((byte v) => v == 0));
		int sendCount = rig.Sim.SendCount;
		rig.Apply(new RgbOutput
		{
			Kind = RgbOutputKind.Hw,
			Hw = new RgbHwIntent[1]
			{
				new RgbHwIntent(HwMode.Rainbow, Red, 50, 100)
			}
		});
		rig.Apply(new RgbOutput
		{
			Kind = RgbOutputKind.Frame,
			Frame = new Rgb8[1] { Red }
		});
		t.Check("render/unproven-native-and-wrong-frame-no-write", rig.Sim.SendCount == sendCount);
		using Rig rig2 = new Rig(Edge);
		rig2.Apply(rig2.Frame());
		t.Check("render/edge-native-onboard-not-exposed-as-perled", rig2.Dev.Zones.Count == 4 && rig2.Dev.Zones.All((RgbZone z) => z.Group == RgbGroup.Argb && z.Kind != RgbZoneKind.MbStrip));
		List<byte[]> featureSetLog6 = rig2.Sim.FeatureSetLog;
		array = featureSetLog6[featureSetLog6.Count - 1];
		t.Hex("render/edge-rgb-first-no-unproven-onboard-prefix", "07 08 D9", array.AsSpan(5, 3));
		t.Hex("render/edge-header1-after-rgb", "F1 02 03", array.AsSpan(8, 3));
		using Rig rig3 = new Rig(Tomahawk, new int[3] { 77, 78, 78 });
		rig3.Apply(rig3.Frame());
		t.Check("render/234-packed-last-led-and-zero-tail", rig3.Sim.FeatureSetLog.Count == 2 && rig3.Sim.FeatureSetLog[1][2] == 6 && rig3.Sim.FeatureSetLog[1][706] == Blue.B && rig3.Sim.FeatureSetLog[1].Skip(707).All((byte v) => v == 0));
		using Rig rig4 = new Rig(Tomahawk, new int[3] { 78, 78, 78 });
		rig4.Apply(rig4.Frame());
		t.Check("render/235-split-four-frame-reports", rig4.Sim.FeatureSetLog.Count == 5);
		for (int num = 0; num < 3; num++)
		{
			t.Hex("render/split-header-selector-" + num, "53 25 04 " + num.ToString("X2") + " 00", rig4.Sim.FeatureSetLog[1 + num].AsSpan(0, 5));
		}
		t.Hex("render/split-rgb-report06", "53 25 06 00 00 07 08 D9", rig4.Sim.FeatureSetLog[4].AsSpan(0, 8));
		int sendCount2 = rig4.Sim.SendCount;
		rig4.Apply(rig4.Frame());
		t.Check("render/split-duplicates-zero-sends", rig4.Sim.SendCount == sendCount2 && rig4.Dev.TakeFrameOutcome() == RgbFrameOutcome.CompletedUnchanged);
		rig4.Options["z:jargb2"] = "off";
		rig4.Apply(rig4.Frame());
		int ok3;
		if (rig4.Sim.SendCount == sendCount2 + 1)
		{
			List<byte[]> featureSetLog7 = rig4.Sim.FeatureSetLog;
			if (featureSetLog7[featureSetLog7.Count - 1][3] == 1)
			{
				List<byte[]> featureSetLog8 = rig4.Sim.FeatureSetLog;
				ok3 = (featureSetLog8[featureSetLog8.Count - 1].Skip(5).All((byte v) => v == 0) ? 1 : 0);
				goto IL_097a;
			}
		}
		ok3 = 0;
		goto IL_097a;
		IL_097a:
		t.Check("render/split-disable-single-header-clear-once", (byte)ok3 != 0);
		sendCount2 = rig4.Sim.SendCount;
		rig4.Apply(rig4.Frame());
		t.Check("render/split-disabled-header-not-repeated", rig4.Sim.SendCount == sendCount2);
		rig4.Options.Remove("z:jargb2");
		rig4.Apply(rig4.Frame());
		int ok4;
		if (rig4.Sim.SendCount == sendCount2 + 1)
		{
			List<byte[]> featureSetLog9 = rig4.Sim.FeatureSetLog;
			ok4 = ((featureSetLog9[featureSetLog9.Count - 1][5] == Green.R) ? 1 : 0);
		}
		else
		{
			ok4 = 0;
		}
		t.Check("render/split-reenable-single-header", (byte)ok4 != 0);
		sendCount2 = rig4.Sim.SendCount;
		rig4.Dev.Reinit(RgbReinitReason.Resume);
		t.Eq("render/resume-reinit-no-write", sendCount2, rig4.Sim.SendCount);
		rig4.Apply(rig4.Frame());
		t.Check("render/resume-reconfig-all-shadows-restored", rig4.Sim.SendCount == sendCount2 + 5);
		sendCount2 = rig4.Sim.SendCount;
		rig4.Apply(new RgbOutput
		{
			Kind = RgbOutputKind.Off
		});
		t.Check("render/split-off-clears-all-four-reports", rig4.Sim.SendCount == sendCount2 + 4 && rig4.Sim.FeatureSetLog.TakeLast(4).All((byte[] source) => source.Skip(5).All((byte v) => v == 0)));
		t.Check("render/no-read-after-identity-no-output-no-save", rig4.Sim.FeatureGetLog.Count == 1 && rig4.Sim.OutputLog.Count == 0 && rig4.Sim.FeatureSetLog.Where((byte[] array2) => array2[0] == 82).All((byte[] array2) => array2[184] == 0));
	}

	private static void FailureAndRediscovery(RgbTest t)
	{
		using Rig rig = new Rig(Tomahawk);
		rig.Sim.FailAt.Add(2);
		rig.Apply(rig.Frame());
		t.Check("failure/config-rejected-no-stream-no-direct-authority", rig.Sim.SendCount == 0 && !rig.Dev.Policy.ConfigDone && rig.Dev.TakeFrameOutcome() == RgbFrameOutcome.Failed);
		using Rig rig2 = new Rig(Tomahawk, new int[3] { 200, 200, 200 });
		rig2.Sim.FailAt.Add(4);
		rig2.Apply(rig2.Frame());
		t.Check("failure/partial-not-completed", rig2.Dev.TakeFrameOutcome() == RgbFrameOutcome.Partial && rig2.Dev.Partial == 1 && rig2.Dev.CompletedChanged == 0L && rig2.Dev.Sent == 1);
		t.Check("failure/failed-frame-not-shadowed-no-later-headers", rig2.Sim.FeatureSetLog.Count == 2 && rig2.Port.Health == DeviceHealthState.Disabled);
		int callCount = rig2.Sim.CallCount;
		rig2.Apply(rig2.Frame());
		t.Eq("failure/terminal-session-no-unsafe-retry", callCount, rig2.Sim.CallCount);
		using Rig rig3 = new Rig(Tomahawk, new int[3] { 200, 200, 200 });
		rig3.Apply(rig3.Frame());
		t.Check("failure/rediscovery-retries-entire-desired-frame", rig3.Sim.FeatureSetLog.Count == 5 && rig3.Dev.TakeFrameOutcome() == RgbFrameOutcome.CompletedChanged);
		using Rig rig4 = new Rig(Tomahawk, new int[3] { 1, 37, 200 });
		rig4.Apply(rig4.Frame());
		t.Check("rediscovery/independent-counts-render-and-config-agree", (from z in rig4.Dev.Zones.Skip(1)
			select z.LedCount).SequenceEqual(new int[3] { 1, 37, 200 }) && rig4.Sim.FeatureSetLog[0][41] == 1 && rig4.Sim.FeatureSetLog[0][52] == 37 && rig4.Sim.FeatureSetLog[0][63] == 200 && rig4.Sim.FeatureSetLog.Count == 5);
		using Rig rig5 = new Rig(Tomahawk, new int[3] { 1, 1, 1 });
		rig5.Apply(new RgbOutput
		{
			Kind = RgbOutputKind.Off
		});
		t.Check("rediscovery/minimum-one-count-off-never-zero", rig5.Sim.FeatureSetLog[0][41] == 1 && rig5.Sim.FeatureSetLog[0][52] == 1 && rig5.Sim.FeatureSetLog[0][63] == 1 && rig5.Sim.FeatureSetLog[1].Skip(5).All((byte v) => v == 0));
	}
}
