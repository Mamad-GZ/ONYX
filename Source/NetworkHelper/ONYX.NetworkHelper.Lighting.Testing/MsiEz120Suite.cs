using System;
using System.Collections.Generic;
using System.Linq;
using ONYX.NetworkHelper.Lighting.Drivers;
using ONYX.NetworkHelper.Lighting.Host;
using ONYX.Rgb;
using ONYX.Rgb.Testing;

namespace ONYX.NetworkHelper.Lighting.Testing;

public sealed class MsiEz120Suite : IRgbSelftestSuite
{
	private sealed class World
	{
		public HidCandidate Cand;

		public SimHidBackend B;

		public HidPort P;

		public RgbDriverContext Ctx;

		public readonly Dictionary<string, string> Opt = new Dictionary<string, string>(StringComparer.Ordinal);

		public string PortId = "";

		public MsiEz120Device? Dev;

		public long Rev;

		public RgbTrace T { get; } = new RgbTrace();

		public FakeClock Fc { get; } = new FakeClock(1000000L);

		public HoldGate H { get; } = new HoldGate();

		public MsiEz120Family F { get; } = new MsiEz120Family();

		public int Sets => B.FeatureSetLog.Count;
	}

	private static readonly Rgb8 Red = new Rgb8(byte.MaxValue, 0, 0);

	private static readonly Rgb8 Green = new Rgb8(0, byte.MaxValue, 0);

	private static readonly Rgb8 Blue = new Rgb8(0, 0, byte.MaxValue);

	private static readonly Rgb8 Magenta = new Rgb8(byte.MaxValue, 0, byte.MaxValue);

	private static readonly RgbPlatformFacts Facts = new RgbPlatformFacts(SimSmbios.Build("Gigabyte Technology Co., Ltd.", "Z790 AORUS MASTER X"));

	private readonly List<SimHidBackend> _all = new List<SimHidBackend>();

	private int _worlds;

	public string Name => "msi-ez120";

	public int Order => 36;

	public RgbHostKind Host => RgbHostKind.Helper;

	public void Run(RgbTest t)
	{
		Packets(t);
		Capture(t);
		Projection(t);
		Family(t);
		Identity(t);
		Apply(t);
		Segments(t);
		FanSeg(t);
		Premium(t);
		HwModes(t);
		Refusals(t);
		Plans(t);
		Pacing(t);
		Conflict(t);
		Sweep(t);
	}

	private static void Packets(RgbTest t)
	{
		t.Hex("v1/begin", P32("09 01 00 61"), MsiEz120Packets.Begin());
		t.Hex("v1/select-ff", P32("09 03 FF"), MsiEz120Packets.SelectFF());
		t.Hex("v1/ff-row-static", P32("09 01 FF 01 00 01 0A 02"), MsiEz120Packets.FFRowStatic());
		t.Hex("v1/channels", P32("09 09 00 01 FF 00 01 FF 00 01 FF 00 01 FF"), MsiEz120Packets.Channels());
		t.Hex("v1/colour-red", P32("09 03 FE FF 00 00 00 FF 00 00 00 FF FF FF FF 0F"), MsiEz120Packets.Colour(Red));
		t.Hex("v1/apply-static", P32("09 01 FE 01 00 01 0A 02 0F"), MsiEz120Packets.ApplyStatic());
		t.Hex("v1/end", P32("09 01 00 63"), MsiEz120Packets.End());
		byte[][] source = MsiEz120Packets.StaticSequence(Red);
		t.Eq("v1/static-sequence-is-round-1-red", "09 01 00 61|09 03 FF|09 01 FF 01 00 01 0A 02|09 09 00 01 FF 00 01 FF 00 01 FF 00 01 FF|09 03 FE FF 00 00 00 FF 00 00 00 FF FF FF FF 0F|09 01 FE 01 00 01 0A 02 0F|09 01 00 63", string.Join("|", source.Select(Head)));
		t.Hex("v2/black-is-off", P32("09 03 FE 00 00 00 00 FF 00 00 00 FF FF FF FF 0F"), MsiEz120Packets.Colour(Rgb8.Black));
		t.Hex("v2/status-request-65", "09 " + string.Join(" ", Enumerable.Repeat("00", 64)), MsiEz120Packets.StatusRequest(65));
		t.Hex("v3/apply-rainbow-04", P32("09 01 FE 04 00 01 0A 02 0F"), MsiEz120Packets.ApplyRainbow());
		t.Eq("v3/rainbow-sequence-is-round-4-step-4", "09 01 00 61|09 03 FF|09 01 FF 01 00 01 0A 02|09 09 00 01 FF 00 01 FF 00 01 FF 00 01 FF|09 03 FE FF 00 00 00 FF 00 00 00 FF FF FF FF 0F|09 01 FE 04 00 01 0A 02 0F|09 01 00 63", string.Join("|", MsiEz120Packets.RainbowSequence().Select(Head)));
		t.Check("v2/colour-row-recognised", MsiEz120Packets.IsColourRow(MsiEz120Packets.Colour(Magenta)) && !MsiEz120Packets.IsColourRow(MsiEz120Packets.ApplyStatic()));
	}

	private static void Family(RgbTest t)
	{
		MsiEz120Family msiEz120Family = new MsiEz120Family();
		t.Check("family/registered", RgbFamilyRegistry.Hid.Any((IHidFamily x) => x is MsiEz120Family));
		t.Check("family/ids", msiEz120Family.MatchesIds(3504, 7966) && !msiEz120Family.MatchesIds(3504, 118) && !msiEz120Family.MatchesIds(5218, 7966));
		t.Check("family/mystic-does-not-claim-1f1e", !RgbFamilyRegistry.Hid.Any((IHidFamily x) => !(x is MsiEz120Family) && x.MatchesIds(3504, 7966)));
		t.Check("family/live-collection", msiEz120Family.AcceptsCollection(Cand(1, 65394, 161)));
		t.Check("family/other-collections-refused", !msiEz120Family.AcceptsCollection(Cand(0, 65394, 161)) && !msiEz120Family.AcceptsCollection(Cand(1, 65280, 161)) && !msiEz120Family.AcceptsCollection(Cand(1, 65394, 1)) && !msiEz120Family.AcceptsCollection(Cand(1, 65394, 161, 33)) && !msiEz120Family.AcceptsCollection(Cand(1, 65394, 161, 32, 0)) && !msiEz120Family.AcceptsCollection(Cand(1, 65394, 161, 32, 66)));
		t.Eq("family/brand-msi", "msi", RgbWireNames.BrandOf(RgbFamily.MsiEz120));
	}

	private void Identity(RgbTest t)
	{
		World world = Make();
		IRgbDevice rgbDevice = world.F.Identify(world.P, in world.Cand, Facts, world.Ctx);
		t.Check("identity/09-f1-identifies", rgbDevice is MsiEz120Device && world.P.Promoted && world.P.Health == DeviceHealthState.Identified);
		t.Check("identity/one-clean-get-input-9", world.B.InputGetLog.Count == 1 && world.B.InputGetLog[0].Length == 65 && world.B.InputGetLog[0][0] == 9 && world.B.InputGetLog[0].Skip(1).All((byte b) => b == 0));
		t.Check("identity/no-write-no-feature-read", world.B.SendCount == 0 && world.B.FeatureGetLog.Count == 0);
		t.Eq("identity/device-id-is-port-id", world.PortId, rgbDevice?.Id);
		RgbDeviceCaps rgbDeviceCaps = rgbDevice?.Caps;
		int ok;
		if ((object)rgbDeviceCaps != null && rgbDeviceCaps.Class == RgbClass.UsbDirect && rgbDeviceCaps.HwModes == (RgbHwModes.Static | RgbHwModes.Cycle | RgbHwModes.Rainbow) && rgbDeviceCaps.StreamMaxFps == 3 && rgbDeviceCaps.MinChangeMs == 350 && rgbDeviceCaps.HwSpeed && rgbDeviceCaps.HwBrightness && rgbDeviceCaps.PreferHwForFree && rgbDevice.Zones.Count == 1)
		{
			RgbZone rgbZone = rgbDevice.Zones[0];
			if (rgbZone.Group == RgbGroup.Argb && rgbZone.Kind == RgbZoneKind.ArgbHeader && rgbZone.Index == 1 && rgbZone.LedCount == 24 && rgbZone.MaxLeds == 0)
			{
				ok = ((rgbDevice.Name == "MSI EZ120") ? 1 : 0);
				goto IL_020d;
			}
		}
		ok = 0;
		goto IL_020d;
		IL_020d:
		t.Check("identity/caps", (byte)ok != 0);
		RgbLedPoint[] array = RgbLedMap.Map(rgbDevice.Zones);
		t.Check("identity/leds-map-onto-the-three-fans", array.Length == 24 && array[0].Y == CaseGeometry.Fans[0][0].Y && array[8].Y == CaseGeometry.Fans[1][0].Y && array[23].X == CaseGeometry.Fans[2][7].X);
		World world2 = Make(new byte[2] { 9, 0 });
		t.Check("identity/other-status-refused", world2.F.Identify(world2.P, in world2.Cand, Facts, world2.Ctx) == null && !world2.P.Promoted && world2.B.SendCount == 0);
		World world3 = Make(null, silent: true);
		t.Check("identity/no-reply-refused", world3.F.Identify(world3.P, in world3.Cand, Facts, world3.Ctx) == null && world3.B.SendCount == 0);
		World world4 = Make();
		t.Check("identity/no-set-before-promote", world4.P.Send(HidReportKind.FeatureSet, MsiEz120Packets.Colour(Red)) == TxResult.NotPermitted && world4.B.SendCount == 0);
		byte[] array2 = new byte[32];
		array2[0] = 9;
		t.Check("identity/no-get-feature", world4.P.GetFeature(array2, out var count) == TxResult.NotPermitted && world4.B.FeatureGetLog.Count == 0);
		byte[] array3 = new byte[65];
		array3[0] = 9;
		array3[1] = 1;
		t.Check("identity/dirty-status-request-refused", world4.P.GetInputReport(array3, out count) == TxResult.NotPermitted && world4.B.InputGetLog.Count == 0);
	}

	private void Apply(RgbTest t)
	{
		World world = Ready();
		long nowMs = world.Fc.NowMs;
		Run(world, Frame(Red, 0L));
		t.Eq("apply/first-frame-is-the-full-static-sequence", string.Join("|", MsiEz120Packets.StaticSequence(Red).Select(Head)), string.Join("|", world.B.FeatureSetLog.Select(Head)));
		t.Eq("apply/sequence-gaps-46ms", 276, (int)(world.Fc.NowMs - nowMs) - 350);
		int sets = world.Sets;
		Run(world, Frame(Red, 0L));
		t.Eq("apply/same-colour-no-traffic", sets, world.Sets);
		Run(world, Frame(Blue, 0L));
		string expectedHex = P32("09 03 FE 00 00 FF 00 FF 00 00 00 FF FF FF FF 0F");
		List<byte[]> featureSetLog = world.B.FeatureSetLog;
		t.Hex("apply/next-colour-one-row", expectedHex, featureSetLog[featureSetLog.Count - 1]);
		t.Eq("apply/next-colour-exactly-one-packet", sets + 1, world.Sets);
		t.Check("apply/active-after-write", world.P.Health == DeviceHealthState.Active);
		Run(world, new RgbOutput
		{
			Kind = RgbOutputKind.Off
		});
		string expectedHex2 = P32("09 03 FE 00 00 00 00 FF 00 00 00 FF FF FF FF 0F");
		List<byte[]> featureSetLog2 = world.B.FeatureSetLog;
		t.Hex("apply/off-is-black-row", expectedHex2, featureSetLog2[featureSetLog2.Count - 1]);
		Run(world, new RgbOutput
		{
			Kind = RgbOutputKind.Hw,
			Hw = new RgbHwIntent[1]
			{
				new RgbHwIntent(HwMode.Static, Red, 0, 50)
			}
		});
		string expectedHex3 = P32("09 03 FE 80 00 00 00 FF 00 00 00 FF FF FF FF 0F");
		List<byte[]> featureSetLog3 = world.B.FeatureSetLog;
		t.Hex("apply/hw-static-prescaled", expectedHex3, featureSetLog3[featureSetLog3.Count - 1]);
		sets = world.Sets;
		world.Dev.Reinit(RgbReinitReason.Resume);
		t.Eq("apply/reinit-no-traffic", sets, world.Sets);
		Run(world, Frame(Green, 0L));
		t.Eq("apply/after-resume-full-sequence-again", string.Join("|", MsiEz120Packets.StaticSequence(Green).Select(Head)), string.Join("|", world.B.FeatureSetLog.Skip(sets).Select(Head)));
		Run(world, Frame(Magenta, 0L));
		string expectedHex4 = P32("09 03 FE FF 00 FF 00 FF 00 00 00 FF FF FF FF 0F");
		List<byte[]> featureSetLog4 = world.B.FeatureSetLog;
		t.Hex("apply/then-rows-again", expectedHex4, featureSetLog4[featureSetLog4.Count - 1]);
		sets = world.Sets;
		Run(world, Rainbow());
		t.Eq("apply/hw-rainbow-sends-the-rainbow-sequence", string.Join("|", MsiEz120Packets.RainbowSequence().Select(Head)), string.Join("|", world.B.FeatureSetLog.Skip(sets).Select(Head)));
		sets = world.Sets;
		Run(world, Rainbow());
		Run(world, Rainbow());
		t.Eq("apply/hw-rainbow-again-no-traffic", sets, world.Sets);
		Run(world, Frame(Blue, 0L));
		t.Eq("apply/static-after-rainbow-full-sequence", string.Join("|", MsiEz120Packets.StaticSequence(Blue).Select(Head)), string.Join("|", world.B.FeatureSetLog.Skip(sets).Select(Head)));
		sets = world.Sets;
		Run(world, Rainbow());
		Run(world, new RgbOutput
		{
			Kind = RgbOutputKind.Off
		});
		t.Check("apply/off-after-rainbow-full-black-sequence", world.Sets == sets + 14 && string.Join("|", world.B.FeatureSetLog.Skip(sets + 7).Select(Head)) == string.Join("|", MsiEz120Packets.StaticSequence(Rgb8.Black).Select(Head)));
		sets = world.Sets;
		world.Dev.Reinit(RgbReinitReason.ReOwn);
		Run(world, Rainbow());
		t.Eq("apply/rainbow-after-reown-sent-again", sets + 7, world.Sets);
		Run(world, Frame(Magenta, 0L));
		sets = world.Sets;
		Run(world, new RgbOutput
		{
			Kind = RgbOutputKind.Frame,
			Frame = new Rgb8[2] { Red, Blue }
		});
		t.Eq("apply/wrong-frame-length-no-traffic", sets, world.Sets);
		World world2 = Ready();
		world2.B.FailAt.Add(world2.B.CallCount + 3);
		Run(world2, Frame(Red, 0L));
		t.Check("apply/failure-mid-sequence-cuts-and-disables", world2.Sets == 2 && world2.P.Health == DeviceHealthState.Disabled);
		Run(world2, Frame(Blue, 0L));
		t.Eq("apply/disabled-no-traffic", 2, world2.Sets);
	}

	private static void Capture(RgbTest t)
	{
		t.Hex("cap/channels-core-0049", P32("09 09 00 00 49 00 00 49 00 00 49 00 00 49"), MsiEz120Packets.Channels(73));
		t.Hex("cap/channels-line-0092", P32("09 09 00 00 92 00 00 92 00 00 92 00 00 92"), MsiEz120Packets.Channels(146));
		t.Hex("cap/channels-line-0124", P32("09 09 00 01 24 00 01 24 00 01 24 00 01 24"), MsiEz120Packets.Channels(292));
		t.Hex("cap/channels-both-lines-01b6", P32("09 09 00 01 B6 00 01 B6 00 01 B6 00 01 B6"), MsiEz120Packets.Channels(438));
		t.Hex("cap/ff-row-speed-04", P32("09 01 FF 01 04 01 0A 02"), MsiEz120Packets.FFRow(4, 10, 2));
		t.Hex("cap/ff-row-speed-01", P32("09 01 FF 01 01 01 0A 02"), MsiEz120Packets.FFRow(1, 10, 2));
		t.Hex("cap/apply-cycle-03", P32("09 01 FE 03 04 01 0A 02 0F"), MsiEz120Packets.Apply(3, 4, 10));
		t.Hex("cap/apply-rainbow-speed-01", P32("09 01 FE 04 01 01 0A 02 0F"), MsiEz120Packets.Apply(4, 1, 10));
		t.Hex("cap/apply-rainbow-speed-02", P32("09 01 FE 04 02 01 0A 02 0F"), MsiEz120Packets.Apply(4, 2, 10));
		t.Eq("cap/cycle-sequence-is-the-capture", "09 01 00 61|09 03 FF|09 01 FF 01 04 01 0A 02|09 09 00 01 FF 00 01 FF 00 01 FF 00 01 FF|09 03 FE FF 00 00 00 FF 00 00 00 FF FF FF FF 0F|09 01 FE 03 04 01 0A 02 0F|09 01 00 63", string.Join("|", MsiEz120Packets.HwSequence(3, 4, 10).Select(Head)));
		t.Check("cap/every-captured-shape-accepted", new string[6] { "09 01 FF 01 04 01 06 02", "09 01 FF 01 04 01 02 02", "09 01 FF 01 02 01 0A 02", "09 01 FE 04 04 01 0A 02 0F", "09 09 00 00 49 00 00 49 00 00 49 00 00 49", "09 09 00 01 B6 00 01 B6 00 01 B6 00 01 B6" }.All((string h) => MsiEz120Packets.IsFixedPacket(Bytes(P32(h)))));
		t.Eq("cap/speed-map", "00 00 01 02 04 06", string.Join(" ", new int[6] { 0, 19, 21, 50, 70, 100 }.Select((int v) => MsiEz120Packets.SpeedByte(v).ToString("X2"))));
		t.Eq("cap/bright-map", "1 1 5 6 10", string.Join(" ", ((IEnumerable<int>)new int[5] { 0, 10, 50, 55, 100 }).Select((Func<int, int>)((int v) => MsiEz120Packets.BrightByte(v)))));
		t.Check("cap/fan-bits-partition", Enumerable.Range(0, 3).Sum((int f) => 7 << f * 3) == 511);
	}

	private static void Projection(RgbTest t)
	{
		t.Eq("proj/uniform-all", "FF0000/1FF", P(Lit(Red, (int _) => true)));
		t.Eq("proj/dark-is-black-all", "000000/1FF", P(Lit(Red, (int _) => false)));
		t.Eq("proj/middle-fan-only", "0000FF/038", P(Lit(Blue, (int i) => i >= 8 && i < 16)));
		t.Eq("proj/right-halves-are-line-1", "00FF00/092", P(Lit(Green, (int i) => i % 8 < 4)));
		t.Eq("proj/left-halves-are-line-2", "00FF00/124", P(Lit(Green, (int i) => i % 8 >= 4)));
		Rgb8[] array = Lit(Red, (int i) => i < 8);
		for (int num = 16; num < 24; num++)
		{
			array[num] = new Rgb8(0, 0, 60);
		}
		t.Eq("proj/brightest-colour-wins-dim-other-dark", "FF0000/007", P(array));
		Rgb8[] array2 = Lit(Red, (int _) => true);
		for (int num2 = 8; num2 < 24; num2++)
		{
			array2[num2] = new Rgb8(100, 0, 0);
		}
		t.Eq("proj/dimmer-same-hue-closer-to-black-drops", "FF0000/007", P(array2));
		for (int num3 = 8; num3 < 24; num3++)
		{
			array2[num3] = new Rgb8(200, 0, 0);
		}
		t.Eq("proj/near-same-colour-kept", "FF0000/1FF", P(array2));
		static string P(Rgb8[] f)
		{
			var (rgb, num4) = MsiEz120Packets.Project(f);
			return rgb.R.ToString("X2") + rgb.G.ToString("X2") + rgb.B.ToString("X2") + "/" + num4.ToString("X3");
		}
	}

	private void Segments(RgbTest t)
	{
		World world = Ready();
		Run(world, Frame(Red, 0L));
		int sets = world.Sets;
		Run(world, new RgbOutput
		{
			Kind = RgbOutputKind.Frame,
			Frame = Lit(Blue, (int i) => i >= 8 && i < 16)
		});
		t.Eq("seg/new-mask-full-sequence", string.Join("|", MsiEz120Packets.StaticSequence(Blue, 56).Select(Head)), string.Join("|", world.B.FeatureSetLog.Skip(sets).Select(Head)));
		sets = world.Sets;
		Run(world, new RgbOutput
		{
			Kind = RgbOutputKind.Frame,
			Frame = Lit(Green, (int i) => i >= 8 && i < 16)
		});
		int ok;
		if (world.Sets == sets + 1)
		{
			Span<byte> span = MsiEz120Packets.Colour(Green).AsSpan();
			List<byte[]> featureSetLog = world.B.FeatureSetLog;
			ok = (span.SequenceEqual(featureSetLog[featureSetLog.Count - 1]) ? 1 : 0);
		}
		else
		{
			ok = 0;
		}
		t.Check("seg/same-mask-new-colour-one-row", (byte)ok != 0);
		sets = world.Sets;
		Run(world, new RgbOutput
		{
			Kind = RgbOutputKind.Frame,
			Frame = Lit(Green, (int i) => i >= 8 && i < 16)
		});
		t.Eq("seg/same-frame-no-traffic", sets, world.Sets);
		Run(world, new RgbOutput
		{
			Kind = RgbOutputKind.Off
		});
		int ok2;
		if (world.Sets == sets + 1)
		{
			Span<byte> span2 = MsiEz120Packets.Colour(Rgb8.Black).AsSpan();
			List<byte[]> featureSetLog2 = world.B.FeatureSetLog;
			ok2 = (span2.SequenceEqual(featureSetLog2[featureSetLog2.Count - 1]) ? 1 : 0);
		}
		else
		{
			ok2 = 0;
		}
		t.Check("seg/off-keeps-mask-black-row", (byte)ok2 != 0);
		sets = world.Sets;
		Run(world, Frame(Red, 0L));
		t.Eq("seg/back-to-all-full-sequence", string.Join("|", MsiEz120Packets.StaticSequence(Red).Select(Head)), string.Join("|", world.B.FeatureSetLog.Skip(sets).Select(Head)));
		sets = world.Sets;
		for (int num = 0; num < 3; num++)
		{
			int ff = num;
			Run(world, new RgbOutput
			{
				Kind = RgbOutputKind.Frame,
				Frame = Lit(Magenta, (int i) => i / 8 == ff)
			});
		}
		IEnumerable<string> values = from p in world.B.FeatureSetLog.Skip(sets)
			where p[1] == 9
			select ((p[3] << 8) | p[4]).ToString("X3");
		t.Eq("seg/chase-masks", "007 038 1C0", string.Join(" ", values));
	}

	private void HwModes(RgbTest t)
	{
		World world = Ready();
		Run(world, Frame(Red, 0L));
		int sets = world.Sets;
		Run(world, Hw(HwMode.Cycle, 100, 100));
		t.Eq("hw/cycle-fast-full", string.Join("|", MsiEz120Packets.HwSequence(3, 6, 10).Select(Head)), string.Join("|", world.B.FeatureSetLog.Skip(sets).Select(Head)));
		sets = world.Sets;
		Run(world, Hw(HwMode.Cycle, 100, 100));
		t.Eq("hw/same-cycle-no-traffic", sets, world.Sets);
		Run(world, Hw(HwMode.Rainbow, 50, 60));
		t.Eq("hw/rainbow-speed-02-bright-6", string.Join("|", MsiEz120Packets.HwSequence(4, 2, 6).Select(Head)), string.Join("|", world.B.FeatureSetLog.Skip(sets).Select(Head)));
		sets = world.Sets;
		Run(world, Hw(HwMode.Rainbow, 90, 60));
		int ok;
		if (world.Sets == sets + 7)
		{
			List<byte[]> featureSetLog = world.B.FeatureSetLog;
			ok = (featureSetLog[featureSetLog.Count - 2].AsSpan().SequenceEqual(MsiEz120Packets.Apply(4, 6, 6)) ? 1 : 0);
		}
		else
		{
			ok = 0;
		}
		t.Check("hw/speed-change-resends", (byte)ok != 0);
		sets = world.Sets;
		Run(world, Hw(HwMode.Rainbow, 90, 0));
		t.Eq("hw/bright-0-is-black-static", string.Join("|", MsiEz120Packets.StaticSequence(Rgb8.Black).Select(Head)), string.Join("|", world.B.FeatureSetLog.Skip(sets).Select(Head)));
		sets = world.Sets;
		Run(world, Hw(HwMode.Rainbow, 90, 60));
		Run(world, Frame(Blue, 0L));
		t.Check("hw/static-after-hw-full-sequence", world.Sets == sets + 14);
	}

	private void FanSeg(RgbTest t)
	{
		World world = Ready();
		MsiEz120Device dev = world.Dev;
		int ok;
		if (dev != null)
		{
			RgbFanInfo fans = ((IRgbDeviceExtras)dev).Fans;
			if ((object)fans != null && fans.Brand == "msi")
			{
				IReadOnlyList<string> namedZones = ((IRgbDeviceExtras)dev).NamedZones;
				if (namedZones != null)
				{
					ok = ((namedZones.Count == 0) ? 1 : 0);
					goto IL_004c;
				}
			}
		}
		ok = 0;
		goto IL_004c;
		IL_004c:
		t.Check("seg/extras", (byte)ok != 0);
		world.Opt[RgbScene.OptKey(world.Dev.Id, "seg")] = "core";
		Run(world, Frame(Red, 0L));
		t.Eq("seg/core-static-channels-0049", string.Join("|", MsiEz120Packets.StaticSequence(Red, 73).Select(Head)), string.Join("|", world.B.FeatureSetLog.Select(Head)));
		int sets = world.Sets;
		Run(world, new RgbOutput
		{
			Kind = RgbOutputKind.Frame,
			Frame = Lit(Blue, (int i) => i < 4)
		});
		t.Check("seg/core-projects-whole-fan", world.B.FeatureSetLog.Skip(sets).Any((byte[] p) => p.AsSpan().SequenceEqual(MsiEz120Packets.Channels(1))));
		world.Opt[RgbScene.OptKey(world.Dev.Id, "seg")] = "lines";
		sets = world.Sets;
		Run(world, Hw(HwMode.Rainbow, 50, 100));
		t.Eq("seg/lines-rainbow-01b6", string.Join("|", MsiEz120Packets.HwSequence(4, 2, 10, 438).Select(Head)), string.Join("|", world.B.FeatureSetLog.Skip(sets).Select(Head)));
		world.Opt.Remove(RgbScene.OptKey(world.Dev.Id, "seg"));
		sets = world.Sets;
		Run(world, Hw(HwMode.Rainbow, 50, 100));
		t.Check("seg/back-to-all-resends", world.Sets == sets + 7 && world.B.FeatureSetLog.Skip(sets).Any((byte[] p) => p.AsSpan().SequenceEqual(MsiEz120Packets.Channels())));
		t.Eq("seg/mask-of", "1FF 049 1B6 1FF", string.Join(" ", new string[4] { null, "core", "lines", "bogus" }.Select((string v) => MsiEz120Packets.SegMask(v).ToString("X3"))));
	}

	private static RgbOutput Prem(string id, int speed = 50, int bright = 90, PremStyle style = PremStyle.Default)
	{
		PremiumDef premiumDef = RgbCatalog.ById(id);
		Rgb8[] palette = premiumDef.PaletteHex.Select((string h) => RgbFxMath.H2R(h).ToRgb8()).ToArray();
		return new RgbOutput
		{
			Kind = RgbOutputKind.Frame,
			Streaming = true,
			Frame = Enumerable.Repeat(Red, 24).ToArray(),
			Prem = new RgbPremIntent(id, premiumDef.MotionFor(style), palette, speed, premiumDef.DefaultDir, style, bright)
		};
	}

	private void Premium(RgbTest t)
	{
		World world = Ready();
		Run(world, Prem("lava"));
		Rgb8 rgb = new Rgb8(byte.MaxValue, 40, 0);
		byte[] colourRow = MsiEz120Packets.Colour4(rgb, rgb, new Rgb8(byte.MaxValue, 192, 0), rgb);
		t.Eq("prem/lava-is-flow-06-red-orange-x3-yellow-third", string.Join("|", MsiEz120Packets.HwSequence(6, 2, 9, 511, colourRow).Select(Head)), string.Join("|", world.B.FeatureSetLog.Select(Head)));
		string expectedHex = P32("09 01 FE 06 02 01 09 04 0F");
		List<byte[]> featureSetLog = world.B.FeatureSetLog;
		t.Hex("prem/flow-rows-like-capture", expectedHex, featureSetLog[featureSetLog.Count - 2]);
		int sets = world.Sets;
		for (int i = 0; i < 6; i++)
		{
			Run(world, Prem("lava"));
		}
		t.Eq("prem/flow-then-silent", sets, world.Sets);
		Run(world, Prem("lava", 100));
		int ok;
		if (world.Sets == sets + 7)
		{
			List<byte[]> featureSetLog2 = world.B.FeatureSetLog;
			ok = (featureSetLog2[featureSetLog2.Count - 2].AsSpan().SequenceEqual(MsiEz120Packets.Apply(6, 6, 9)) ? 1 : 0);
		}
		else
		{
			ok = 0;
		}
		t.Check("prem/speed-change-resends", (byte)ok != 0);
		sets = world.Sets;
		Run(world, Prem("spin"));
		Rgb8 rgb2 = RgbFxMath.H2R("#00e5ff").ToRgb8();
		t.Eq("prem/spin-is-meteor-0b", string.Join("|", MsiEz120Packets.HwSequence(11, 2, 9, 511, MsiEz120Packets.Colour4(rgb2, rgb2, rgb2, rgb2)).Select(Head)), string.Join("|", world.B.FeatureSetLog.Skip(sets).Select(Head)));
		sets = world.Sets;
		Run(world, Prem("nebula", 50, 90, PremStyle.Grad));
		int ok2;
		if (world.Sets == sets + 7)
		{
			List<byte[]> featureSetLog3 = world.B.FeatureSetLog;
			ok2 = ((featureSetLog3[featureSetLog3.Count - 2][3] == 6) ? 1 : 0);
		}
		else
		{
			ok2 = 0;
		}
		t.Check("prem/star-in-grad-style-is-flow", (byte)ok2 != 0);
		sets = world.Sets;
		Run(world, Prem("poison"));
		Rgb8[] array = RgbCatalog.ById("poison").PaletteHex.Select((string h) => RgbFxMath.H2R(h).ToRgb8()).ToArray();
		t.Eq("prem/poison-is-flow-06", string.Join("|", MsiEz120Packets.HwSequence(6, 2, 9, 511, MsiEz120Packets.Colour4(array[0], array[0], array[1], array[0])).Select(Head)), string.Join("|", world.B.FeatureSetLog.Skip(sets).Select(Head)));
		sets = world.Sets;
		world.Fc.Advance(5000L);
		for (int num = 0; num < 6; num++)
		{
			Run(world, Prem("poison"));
		}
		t.Eq("prem/poison-then-silent", sets, world.Sets);
		sets = world.Sets;
		RgbOutput rgbOutput = Prem("siren");
		Run(world, new RgbOutput
		{
			Kind = RgbOutputKind.Frame,
			Streaming = true,
			Frame = Lit(Red, (int num2) => num2 % 8 < 4),
			Prem = rgbOutput.Prem
		});
		t.Check("prem/siren-projects-frames", world.B.FeatureSetLog.Skip(sets).Any((byte[] p) => p.AsSpan().SequenceEqual(MsiEz120Packets.Channels(146))));
		world.Opt[RgbScene.OptKey(world.Dev.Id, "seg")] = "lines";
		sets = world.Sets;
		Run(world, Prem("lava"));
		t.Check("prem/flow-respects-seg", world.B.FeatureSetLog.Skip(sets).Any((byte[] p) => p.AsSpan().SequenceEqual(MsiEz120Packets.Channels(438))));
		sets = world.Sets;
		Run(world, Prem("lava", 50, 0));
		t.Check("prem/bright-0-black", world.B.FeatureSetLog.Skip(sets).Any((byte[] p) => p.AsSpan().SequenceEqual(MsiEz120Packets.Colour(Rgb8.Black))));
		t.Eq("prem/palette4-dark-dominant", "a,a,c,a|a,a,b,a|a,a,a,a|b,b,c,b", string.Join("|", new string[4][]
		{
			new string[3] { "a", "b", "c" },
			new string[2] { "b", "a" },
			new string[1] { "a" },
			new string[3] { "c", "b", "c" }
		}.Select((string[] x) => string.Join(",", from c in MsiEz120Packets.Palette4(x.Select((string c) => new Rgb8((byte)c[0], 0, 0)).ToArray())
			select ((char)c.R).ToString()))));
	}

	private void Refusals(RgbTest t)
	{
		World w = Ready();
		Run(w, Frame(Red, 0L));
		int sendCount = w.B.SendCount;
		TxResult txResult = S("09 08");
		bool ok = ((txResult == TxResult.NotPermitted || txResult == TxResult.SaveRefused) ? true : false);
		t.Check("refuse/save-09-08", ok);
		t.Check("refuse/static-rainbow-07", S("09 01 FE 07 00 01 0A 02 0F") == TxResult.NotPermitted);
		t.Check("refuse/breathing-rainbow-08", S("09 01 FE 08 04 01 0A 02 0F") == TxResult.NotPermitted);
		t.Check("refuse/speed-08-freezes", S("09 01 FE 04 08 01 0A 02 0F") == TxResult.NotPermitted && S("09 01 FF 01 08 01 0A 02") == TxResult.NotPermitted);
		t.Check("refuse/speed-03-untested", S("09 01 FE 04 03 01 0A 02 0F") == TxResult.NotPermitted);
		t.Check("refuse/bright-0-and-0b", S("09 01 FF 01 00 01 00 02") == TxResult.NotPermitted && S("09 01 FE 04 00 01 0B 02 0F") == TxResult.NotPermitted);
		t.Check("refuse/flow-06-needs-04-meteor-0b-needs-02", S("09 01 FE 06 04 01 0A 02 0F") == TxResult.NotPermitted && S("09 01 FE 0B 00 01 0A 04 0F") == TxResult.NotPermitted);
		t.Check("refuse/untested-modes", S("09 01 FE 05 00 01 0A 02 0F") == TxResult.NotPermitted && S("09 01 FE 0C 00 01 0A 02 0F") == TxResult.NotPermitted);
		t.Check("refuse/colour-row-mask-not-0f", S("09 03 FE FF 00 00 00 FF 00 00 00 FF FF FF FF 07") == TxResult.NotPermitted);
		t.Check("refuse/channel-masks-differ-per-port", S("09 09 00 01 FF 00 00 49 00 01 FF 00 01 FF") == TxResult.NotPermitted);
		t.Check("refuse/channel-mask-over-9-bits", S("09 09 00 02 FF 00 02 FF 00 02 FF 00 02 FF") == TxResult.NotPermitted);
		t.Check("refuse/channel-row-dirty-tail", S("09 09 00 01 FF 00 01 FF 00 01 FF 00 01 FF 01") == TxResult.NotPermitted);
		t.Check("refuse/prep-05", S("09 01 FF 01 05 00 0A 02") == TxResult.NotPermitted);
		t.Check("refuse/keepalive-not-needed", S("09 02 0F 01 01 01 01") == TxResult.NotPermitted && S("09 05 01") == TxResult.NotPermitted);
		byte[] array = Bytes(P32("09 03 FE FF 00 00 00 FF 00 00 00 FF FF FF FF 0F"));
		array[20] = 1;
		long revision = ++w.Rev;
		w.P.BeginBurst(revision);
		t.Check("refuse/colour-row-dirty-tail", w.P.Send(HidReportKind.FeatureSet, array) == TxResult.NotPermitted);
		byte[] array2 = new byte[33];
		MsiEz120Packets.Colour(Red).CopyTo(array2, 0);
		t.Check("refuse/31-and-33-bytes", w.P.Send(HidReportKind.FeatureSet, MsiEz120Packets.Colour(Red).AsSpan(0, 31)) != TxResult.Ok && w.P.Send(HidReportKind.FeatureSet, array2) != TxResult.Ok);
		t.Check("refuse/output-report", w.P.Send(HidReportKind.Output, MsiEz120Packets.Colour(Red)) == TxResult.NotPermitted);
		byte[] array3 = new byte[65];
		array3[0] = 9;
		t.Check("refuse/no-status-poll-after-promote", w.P.GetInputReport(array3, out var _) == TxResult.NotPermitted);
		w.P.EndBurst();
		t.Eq("refuse/nothing-reached-the-device", sendCount, w.B.SendCount);
		TxResult S(string hex)
		{
			long revision2 = ++w.Rev;
			if (!w.P.BeginBurst(revision2))
			{
				return TxResult.Held;
			}
			try
			{
				return w.P.Send(HidReportKind.FeatureSet, Bytes(P32(hex)));
			}
			finally
			{
				w.P.EndBurst();
			}
		}
	}

	private static void Plans(RgbTest t)
	{
		RgbDeviceCaps deviceCaps = MsiEz120Device.DeviceCaps;
		RgbZone[] zones = new RgbZone[1]
		{
			new RgbZone(RgbGroup.Argb, RgbZoneKind.ArgbHeader, 1, 24)
		};
		RgbDevicePlan rgbDevicePlan = RgbResolver.Resolve(Scene("static"), deviceCaps, zones, RgbPolicy.Animate, premiumAllowed: false);
		t.Check("plan/static-one-shot", rgbDevicePlan != null && rgbDevicePlan.Kind == RgbOutputKind.Frame && !rgbDevicePlan.Streaming);
		RgbDevicePlan rgbDevicePlan2 = RgbResolver.Resolve(Scene("breath"), deviceCaps, zones, RgbPolicy.Animate, premiumAllowed: false);
		t.Check("plan/breath-slow-3fps", rgbDevicePlan2 != null && rgbDevicePlan2.Kind == RgbOutputKind.Frame && rgbDevicePlan2.Streaming && rgbDevicePlan2.Fps == 3 && rgbDevicePlan2.Anim == "slow", (rgbDevicePlan2 == null) ? "null" : (rgbDevicePlan2.Kind.ToString() + " " + rgbDevicePlan2.Fps + " " + rgbDevicePlan2.Anim));
		RgbDevicePlan rgbDevicePlan3 = RgbResolver.Resolve(Scene("wave"), deviceCaps, zones, RgbPolicy.Animate, premiumAllowed: false);
		t.Check("plan/wave-is-hw-rainbow", rgbDevicePlan3 != null && rgbDevicePlan3.Kind == RgbOutputKind.Hw && rgbDevicePlan3.Hw.Length == 1 && rgbDevicePlan3.Hw[0].Mode == HwMode.Rainbow, (rgbDevicePlan3 == null) ? "null" : (rgbDevicePlan3.Kind.ToString() + " " + rgbDevicePlan3.Anim));
		RgbDevicePlan rgbDevicePlan4 = RgbResolver.Resolve(Scene("cycle"), deviceCaps, zones, RgbPolicy.Animate, premiumAllowed: false);
		int ok;
		if (rgbDevicePlan4 != null && rgbDevicePlan4.Kind == RgbOutputKind.Hw)
		{
			RgbHwIntent rgbHwIntent = rgbDevicePlan4.Hw[0];
			ok = ((rgbHwIntent.Mode == HwMode.Cycle && rgbHwIntent.Speed == 50 && rgbHwIntent.Bright == 100) ? 1 : 0);
		}
		else
		{
			ok = 0;
		}
		t.Check("plan/cycle-is-hw-cycle-with-speed", (byte)ok != 0);
		RgbDevicePlan rgbDevicePlan5 = RgbResolver.Resolve(Scene("breath"), deviceCaps, zones, RgbPolicy.HoldGame, premiumAllowed: false);
		t.Check("plan/game-hold-static-snapshot", rgbDevicePlan5 != null && rgbDevicePlan5.Kind == RgbOutputKind.Frame && !rgbDevicePlan5.Streaming);
		RgbDevicePlan rgbDevicePlan6 = RgbResolver.Resolve(Scene("wave"), deviceCaps, zones, RgbPolicy.HoldGame, premiumAllowed: false);
		t.Check("plan/game-hold-rainbow-keeps-running", rgbDevicePlan6 != null && rgbDevicePlan6.Kind == RgbOutputKind.Hw && rgbDevicePlan6.Hw[0].Mode == HwMode.Rainbow);
		RgbDeviceCaps caps = new RgbDeviceCaps(RgbClass.UsbDirect, RgbHwModes.Static, 30, HwSpeed: false, HwBrightness: false, PreferHwForFree: false);
		RgbDevicePlan rgbDevicePlan7 = RgbResolver.Resolve(Scene("breath"), caps, zones, RgbPolicy.Animate, premiumAllowed: false);
		t.Check("plan/fast-usb-still-full", rgbDevicePlan7 != null && rgbDevicePlan7.Fps == 30 && rgbDevicePlan7.Anim == "full");
	}

	private void Pacing(RgbTest t)
	{
		RgbDeviceCaps deviceCaps = MsiEz120Device.DeviceCaps;
		t.Eq("pace/one-shot-waits-350", 350, RgbEngine.LanePaceMs(0, deviceCaps));
		t.Eq("pace/stream-waits-350-not-250", 350, RgbEngine.LanePaceMs(RgbEngine.IntervalMs(3), deviceCaps));
		t.Eq("pace/other-devices-unchanged", RgbEngine.IntervalMs(30) * 3 / 4, RgbEngine.LanePaceMs(RgbEngine.IntervalMs(30), new RgbDeviceCaps(RgbClass.UsbDirect, RgbHwModes.Static, 30, HwSpeed: false, HwBrightness: false, PreferHwForFree: false)));
		World w = Ready();
		RgbLane lane = new RgbLane("ez120-test", w.Fc);
		lane.Add(w.Dev);
		lane.SetPacing(w.Dev.Id, RgbEngine.LanePaceMs(0, deviceCaps));
		lane.Publish(w.Dev.Id, Frame(Red, 1L));
		lane.Pump();
		w.Fc.Advance(1000L);
		lane.Pump();
		int sets = w.Sets;
		List<long> stamps = new List<long>();
		for (int i = 0; i < 5; i++)
		{
			lane.Publish(w.Dev.Id, Frame(new Rgb8((byte)(10 * i), 0, byte.MaxValue), 2 + i));
			Pump();
			w.Fc.Advance(40L);
		}
		for (int j = 0; j < 20; j++)
		{
			w.Fc.Advance(50L);
			Pump();
		}
		int ok;
		if (stamps.Count == 2 && w.Sets == sets + 2)
		{
			Span<byte> span = MsiEz120Packets.Colour(new Rgb8(40, 0, byte.MaxValue)).AsSpan();
			List<byte[]> featureSetLog = w.B.FeatureSetLog;
			ok = (span.SequenceEqual(featureSetLog[featureSetLog.Count - 1]) ? 1 : 0);
		}
		else
		{
			ok = 0;
		}
		t.Check("pace/slider-coalesced-first-and-last", (byte)ok != 0, "writes at " + string.Join(",", stamps) + " sets +" + (w.Sets - sets));
		t.Check("pace/never-closer-than-350", stamps.Count == 2 && stamps[1] - stamps[0] >= 350);
		lane.Dispose();
		World world = Ready();
		RgbLane rgbLane = new RgbLane("ez120-gate", world.Fc);
		rgbLane.Add(world.Dev);
		rgbLane.SetPacing(world.Dev.Id, RgbEngine.LanePaceMs(0, deviceCaps));
		rgbLane.Publish(world.Dev.Id, Frame(Red, 1L));
		rgbLane.Pump();
		long num = 2L;
		Rgb8[] array = new Rgb8[3] { Blue, Green, Magenta };
		foreach (Rgb8 c in array)
		{
			int sets2 = world.Sets;
			rgbLane.Publish(world.Dev.Id, Frame(c, num++));
			for (int l = 0; l < 100; l++)
			{
				if (world.Sets != sets2)
				{
					break;
				}
				rgbLane.Pump();
				if (world.Sets == sets2)
				{
					world.Fc.Advance(10L);
				}
			}
		}
		int ok2;
		if (world.Sets == 10)
		{
			Span<byte> span2 = MsiEz120Packets.Colour(Magenta).AsSpan();
			List<byte[]> featureSetLog2 = world.B.FeatureSetLog;
			ok2 = (span2.SequenceEqual(featureSetLog2[featureSetLog2.Count - 1]) ? 1 : 0);
		}
		else
		{
			ok2 = 0;
		}
		t.Check("pace/three-changes-right-after-sequence-all-land", (byte)ok2 != 0, "sets " + world.Sets);
		rgbLane.Dispose();
		void Pump()
		{
			int sets3 = w.Sets;
			lane.Pump();
			if (w.Sets != sets3)
			{
				stamps.Add(w.Fc.NowMs);
			}
		}
	}

	private static void Conflict(RgbTest t)
	{
		HashSet<string> presentSources = new HashSet<string>(RgbConflictTable.PresentFrom(new HashSet<string>(StringComparer.Ordinal) { "LEDKeeper2", "Mystic_Light_Service" }, new HashSet<string>(StringComparer.Ordinal), openRgbPort: false), StringComparer.Ordinal);
		t.Check("conflict/msi-center-lighting-yields-ez120", RgbConflictTable.YieldSource("msi", RgbFamily.MsiEz120, presentSources)?.BannerName == "MSI Center");
		HashSet<string> presentSources2 = new HashSet<string>(StringComparer.Ordinal);
		t.Check("conflict/nothing-running-owns", !RgbConflictTable.Yields("msi", RgbFamily.MsiEz120, presentSources2));
	}

	private void Sweep(RgbTest t)
	{
		List<byte[]> list = _all.SelectMany((SimHidBackend b) => b.FeatureSetLog).ToList();
		t.Check("sweep/something-was-sent", list.Count > 20);
		t.Check("sweep/all-32-bytes-report-9", list.All((byte[] p) => p.Length == 32 && p[0] == 9));
		t.Check("sweep/never-09-08", list.All((byte[] p) => p[1] != 8));
		t.Check("sweep/only-live-tested-shapes", list.All((byte[] p) => MsiEz120Packets.IsColourRow(p) || MsiEz120Packets.IsFixedPacket(p)));
		t.Check("sweep/no-output-reports", _all.All((SimHidBackend b) => b.OutputLog.Count == 0));
	}

	private World Make(byte[]? reply = null, bool silent = false)
	{
		World w = new World();
		w.H.SetPolicy(RgbPolicy.Animate);
		w.Cand = Cand(1, 65394, 161);
		w.B = new SimHidBackend(w.T, w.Cand);
		_all.Add(w.B);
		byte[] r = (silent ? null : (reply ?? new byte[4] { 9, 241, 0, 0 }));
		w.B.InputReportResponder = (byte[] req) => (req.Length == 0 || req[0] != 9) ? null : r;
		w.PortId = "ez120:1f1e:sim" + ++_worlds;
		w.P = new HidPort(w.B, w.F.IdentityPolicy(in w.Cand), w.H, w.Fc, w.PortId);
		w.Ctx = new RgbDriverContext
		{
			Clock = w.Fc,
			Host = RgbHostKind.Helper,
			Hold = w.H,
			DevOpt = (string id, string o) => (!w.Opt.TryGetValue(RgbScene.OptKey(id, o), out string value)) ? null : value
		};
		return w;
	}

	private World Ready()
	{
		World world = Make();
		world.Dev = world.F.Identify(world.P, in world.Cand, Facts, world.Ctx) as MsiEz120Device;
		return world;
	}

	private static void Run(World w, RgbOutput o)
	{
		if (w.Dev == null)
		{
			return;
		}
		long revision = ++w.Rev;
		if (!w.P.BeginBurst(revision))
		{
			return;
		}
		try
		{
			w.Dev.Apply(o);
		}
		finally
		{
			w.P.EndBurst();
			w.Fc.Advance(350L);
		}
	}

	private static RgbOutput Frame(Rgb8 c, long rev = 0L)
	{
		return new RgbOutput
		{
			Kind = RgbOutputKind.Frame,
			Frame = Enumerable.Repeat(c, 24).ToArray(),
			Revision = rev
		};
	}

	private static Rgb8[] Lit(Rgb8 c, Func<int, bool> on)
	{
		return (from i in Enumerable.Range(0, 24)
			select (!@on(i)) ? Rgb8.Black : c).ToArray();
	}

	private static RgbOutput Hw(HwMode m, int speed, int bright)
	{
		return new RgbOutput
		{
			Kind = RgbOutputKind.Hw,
			Hw = new RgbHwIntent[1]
			{
				new RgbHwIntent(m, Rgb8.Black, speed, bright)
			}
		};
	}

	private static RgbOutput Rainbow()
	{
		return new RgbOutput
		{
			Kind = RgbOutputKind.Hw,
			Hw = new RgbHwIntent[1]
			{
				new RgbHwIntent(HwMode.Rainbow, Rgb8.Black, 0, 100)
			}
		};
	}

	private static RgbScene Scene(string fx)
	{
		RgbSceneValidator.TryParse(new RgbSceneDto
		{
			Looks = new Dictionary<string, RgbLookDto> { ["all"] = new RgbLookDto
			{
				Fx = fx,
				Color = "#ff0000",
				Bright = 100,
				Speed = 50
			} }
		}, new DateTime(2026, 9, 29, 0, 0, 0, DateTimeKind.Utc), out RgbScene scene, out string _);
		return scene;
	}

	private static HidCandidate Cand(int iface = 1, ushort page = 65394, ushort usage = 161, int feature = 32, int input = 65)
	{
		return new HidCandidate("\\\\?\\hid#vid_0db0&pid_1f1e&mi_0" + iface + "#sim", 3504, 7966, iface, page, usage, input, 353, feature, "{sim}", "");
	}

	private static string Head(byte[] p)
	{
		int num = p.Length;
		while (num > 1 && p[num - 1] == 0)
		{
			num--;
		}
		return RgbTest.ToHex(p.AsSpan(0, num));
	}

	private static string P32(string hex)
	{
		List<string> list = hex.Split(' ', StringSplitOptions.RemoveEmptyEntries).ToList();
		while (list.Count < 32)
		{
			list.Add("00");
		}
		return string.Join(" ", list);
	}

	private static byte[] Bytes(string hex)
	{
		return (from h in hex.Split(' ', StringSplitOptions.RemoveEmptyEntries)
			select Convert.ToByte(h, 16)).ToArray();
	}
}
