using System;
using System.Collections.Generic;
using System.Linq;
using ONYX.NetworkHelper.Lighting.Drivers;
using ONYX.Rgb;
using ONYX.Rgb.Testing;

namespace ONYX.NetworkHelper.Lighting.Testing;

public sealed class MsiGodlikeSuite : IRgbSelftestSuite
{
	private sealed class World
	{
		public SimHidBackend B;

		public HidPort P;

		public long Rev;

		public IRgbDevice? Dev;

		public readonly Dictionary<string, string> Opt = new Dictionary<string, string>(StringComparer.Ordinal);

		public RgbTrace T { get; } = new RgbTrace();

		public FakeClock Fc { get; } = new FakeClock(1000000L);

		public HoldGate H { get; } = new HoldGate();
	}

	private const string FieldBase50 = "50 09 FF 00 00 00 FF 00 00 00 FF FF FF FF 03 14 1E 09 FF 00 00 00 FF 00 00 00 FF FF FF FF 03 14 1E 09 FF 00 00 00 FF 00 00 00 FF FF FF FF 03 14 1E 09 FF 00 00 00 FF 00 00 00 FF FF FF FF 03 14 1E 09 FF 00 00 00 FF 00 00 00 FF FF FF FF 03 94 00 09 FF 00 00 00 FF 00 00 00 FF FF FF FF 03 94 00 09 FF 00 00 00 FF 00 00 00 FF FF FF FF 03 94 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 09 FF 00 00 00 FF 00 00 00 FF FF FF FF 03 94 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 09 FF 00 00 00 FF 00 00 00 FF FF FF FF 03 94 00 00";

	private static readonly Rgb8 Red = new Rgb8(byte.MaxValue, 0, 0);

	private static readonly Rgb8 Blue = new Rgb8(0, 0, byte.MaxValue);

	private static readonly Rgb8 Green = new Rgb8(0, byte.MaxValue, 0);

	private readonly List<SimHidBackend> _all = new List<SimHidBackend>();

	public string Name => "msi-godlike";

	public int Order => 37;

	public RgbHostKind Host => RgbHostKind.Helper;

	public void Run(RgbTest t)
	{
		byte[] base50 = Bytes("50 09 FF 00 00 00 FF 00 00 00 FF FF FF FF 03 14 1E 09 FF 00 00 00 FF 00 00 00 FF FF FF FF 03 14 1E 09 FF 00 00 00 FF 00 00 00 FF FF FF FF 03 14 1E 09 FF 00 00 00 FF 00 00 00 FF FF FF FF 03 14 1E 09 FF 00 00 00 FF 00 00 00 FF FF FF FF 03 94 00 09 FF 00 00 00 FF 00 00 00 FF FF FF FF 03 94 00 09 FF 00 00 00 FF 00 00 00 FF FF FF FF 03 94 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 09 FF 00 00 00 FF 00 00 00 FF FF FF FF 03 94 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 09 FF 00 00 00 FF 00 00 00 FF FF FF FF 03 94 00 00");
		t.Check("fixture/field-base-290-save-0", base50.Length == 290 && base50[0] == 80 && base50[289] == 0);
		World w = Make(out IRgbDevice dev);
		t.Check("id/godlike-own-driver", dev != null && dev.Id == "mystic:7e48" && dev.Name == "MSI MEG X870E GODLIKE (MS-7E48)" && w.P.Promoted, dev?.FieldLine ?? "null");
		t.Check("id/read-only", w.B.FeatureSetLog.Count == 0 && w.B.OutputLog.Count == 0 && w.B.FeatureGetLog.Count == 1 && w.B.FeatureGetLog[0][0] == 80);
		int ok;
		if (dev != null)
		{
			IReadOnlyList<RgbZone> zones = dev.Zones;
			if (zones != null && zones.Count == 4 && dev.Zones.Take(3).All((RgbZone z) => z.Group == RgbGroup.Mb && z.Kind == RgbZoneKind.MbStrip && z.LedCount == 1))
			{
				RgbZone rgbZone = dev.Zones[3];
				ok = ((rgbZone.Group == RgbGroup.Argb && rgbZone.Kind == RgbZoneKind.ArgbHeader && rgbZone.Index == 0 && rgbZone.LedCount == 60 && rgbZone.MaxLeds == 60) ? 1 : 0);
				goto IL_01d4;
			}
		}
		ok = 0;
		goto IL_01d4;
		IL_01d4:
		t.Check("id/zones", (byte)ok != 0);
		t.Check("id/extras", dev is IRgbDeviceExtras { Fans: null } rgbDeviceExtras && string.Join(",", rgbDeviceExtras.NamedZones) == "io,pch,m2");
		RgbDeviceCaps rgbDeviceCaps = dev?.Caps;
		t.Check("id/caps", (object)rgbDeviceCaps != null && rgbDeviceCaps.Class == RgbClass.UsbDirect && rgbDeviceCaps.HwModes == (RgbHwModes.Static | RgbHwModes.Rainbow) && !rgbDeviceCaps.PreferHwForFree && rgbDeviceCaps.HwSpeed);
		World world = Make(out IRgbDevice dev2, Bytes("50 01 02"));
		t.Check("id/short-get50-rejected", dev2 == null && world.B.FeatureSetLog.Count == 0);
		Make(out IRgbDevice dev3, null, "MAG X870 TOMAHAWK WIFI (MS-7E51)");
		t.Check("id/other-761-not-godlike", !(dev3 is MsiGodlikeDevice));
		Run(w, HwAll(dev, new RgbHwIntent(HwMode.Static, Red, 0, 100)));
		IRgbFrameOutcomeSource rgbFrameOutcomeSource = (IRgbFrameOutcomeSource)dev;
		t.Check("outcome/static-accepted-changed-and-consumed", rgbFrameOutcomeSource.TakeFrameOutcome() == RgbFrameOutcome.CompletedChanged && rgbFrameOutcomeSource.TakeFrameOutcome() == RgbFrameOutcome.Unknown);
		t.Check("static/handshake-first", w.B.OutputLog.Count == 1 && w.B.OutputLog[0].AsSpan(0, 9).SequenceEqual(MsiGodlikePackets.Handshake) && w.B.CallCount > 0);
		List<byte[]> featureSetLog = w.B.FeatureSetLog;
		byte[] cfg = featureSetLog[featureSetLog.Count - 1];
		t.Check("static/290-save-0", cfg.Length == 290 && cfg[0] == 80 && cfg[289] == 0);
		t.Eq("static/row4-like-field", "02 FF 00 00 00 FF 00 00 00 FF FF FF FF 00 14 00", Row(cfg, 4));
		t.Eq("static/row0-aio", "02 FF 00 00 00 FF 00 00 00 FF FF FF FF 00 14 1E", Row(cfg, 0));
		t.Check("static/other-rows-untouched", Enumerable.Range(0, 18).Where((int num6) =>
		{
			bool flag = ((num6 == 0 || (uint)(num6 - 4) <= 2u) ? true : false);
			return !flag;
		}).All((int r2) => Row(cfg, r2) == Row(base50, r2)));
		int count = w.B.FeatureSetLog.Count;
		Run(w, HwAll(dev, new RgbHwIntent(HwMode.Static, Red, 0, 100)));
		t.Eq("static/same-no-traffic", count, w.B.FeatureSetLog.Count);
		t.Check("outcome/static-shadow-unchanged", rgbFrameOutcomeSource.TakeFrameOutcome() == RgbFrameOutcome.CompletedUnchanged);
		w.Fc.Advance(300L);
		Run(w, HwAll(dev, new RgbHwIntent(HwMode.Rainbow, Red, 80, 100)));
		List<byte[]> featureSetLog2 = w.B.FeatureSetLog;
		cfg = featureSetLog2[featureSetLog2.Count - 1];
		t.Eq("rainbow/master-row-like-field", "01 FF 00 00 00 FF 00 00 00 FF FF FF FF 03 95 00", Row(cfg, 17));
		t.Check("rainbow/zones-synced", new int[4] { 0, 4, 5, 6 }.All((int num6) => (cfg[1 + 16 * num6 + 14] & 0x80) != 0));
		w.Fc.Advance(300L);
		Run(w, HwAll(dev, new RgbHwIntent(HwMode.Rainbow, Red, 10, 100)));
		List<byte[]> featureSetLog3 = w.B.FeatureSetLog;
		t.Check("rainbow/slow-speed-00", featureSetLog3[featureSetLog3.Count - 1][286] == 0);
		w.Opt[RgbScene.OptKey(dev.Id, "z:io")] = "off";
		w.Fc.Advance(300L);
		Run(w, HwAll(dev, new RgbHwIntent(HwMode.Static, Green, 0, 100)));
		List<byte[]> featureSetLog4 = w.B.FeatureSetLog;
		cfg = featureSetLog4[featureSetLog4.Count - 1];
		t.Check("zone-off/io-black-others-green", Row(cfg, 4).StartsWith("02 00 00 00") && Row(cfg, 5).StartsWith("02 00 FF 00") && Row(cfg, 6).StartsWith("02 00 FF 00"));
		w.Fc.Advance(300L);
		Run(w, HwAll(dev, new RgbHwIntent(HwMode.Rainbow, Red, 80, 100)));
		List<byte[]> featureSetLog5 = w.B.FeatureSetLog;
		cfg = featureSetLog5[featureSetLog5.Count - 1];
		t.Check("zone-off/rainbow-keeps-io-black", Row(cfg, 4).StartsWith("02 00 00 00") && (cfg[79] & 0x80) == 0 && (cfg[95] & 0x80) != 0);
		w.Opt.Clear();
		w.Fc.Advance(300L);
		Rgb8[] array = new Rgb8[63];
		array[0] = Blue;
		array[1] = Green;
		array[2] = Red;
		for (int num = 0; num < 60; num++)
		{
			array[3 + num] = ((num % 2 == 0) ? Red : Blue);
		}
		count = w.B.FeatureSetLog.Count;
		Run(w, new RgbOutput
		{
			Kind = RgbOutputKind.Frame,
			Frame = array,
			Streaming = true
		});
		List<byte[]> list = w.B.FeatureSetLog.Skip(count).ToList();
		t.Check("frame/config-then-51", list.Count == 2 && list[0][0] == 80 && list[1][0] == 81);
		t.Eq("frame/row0-back-to-base", Row(base50, 0), Row(list[0], 0));
		t.Eq("frame/51-header-like-field", "51 09 04 00 00 00 3C FF 00 00 00 00 FF", RgbTest.ToHex(list[1].AsSpan(0, 13)));
		t.Check("frame/51-length", list[1].Length == 187);
		t.Check("outcome/frame-complete-changed", rgbFrameOutcomeSource.TakeFrameOutcome() == RgbFrameOutcome.CompletedChanged);
		Rgb8[] array2 = (Rgb8[])array.Clone();
		array2[0] = Red;
		count = w.B.FeatureSetLog.Count;
		Run(w, new RgbOutput
		{
			Kind = RgbOutputKind.Frame,
			Frame = array2,
			Streaming = true
		});
		t.Check("outcome/board-deferred-aio-unchanged", rgbFrameOutcomeSource.TakeFrameOutcome() == RgbFrameOutcome.Deferred && w.B.FeatureSetLog.Count == count);
		count = w.B.FeatureSetLog.Count;
		int num2 = 0;
		int num3 = 0;
		for (int num4 = 0; num4 < 10; num4++)
		{
			w.Fc.Advance(66L);
			Rgb8[] array3 = (Rgb8[])array.Clone();
			array3[0] = new Rgb8((byte)(num4 * 20), 0, 0);
			array3[3] = new Rgb8(0, (byte)(num4 * 20 + 1), 0);
			Run(w, new RgbOutput
			{
				Kind = RgbOutputKind.Frame,
				Frame = array3,
				Streaming = true
			});
			RgbFrameOutcome rgbFrameOutcome = rgbFrameOutcomeSource.TakeFrameOutcome();
			if (rgbFrameOutcome == RgbFrameOutcome.Partial)
			{
				num2++;
			}
			if (rgbFrameOutcome == RgbFrameOutcome.CompletedChanged)
			{
				num3++;
			}
		}
		List<byte[]> list2 = w.B.FeatureSetLog.Skip(count).ToList();
		int num5 = Enumerable.Count(list2, (byte[] x) => x[0] == 80);
		bool ok2 = num5 >= 2 && num5 <= 3 && Enumerable.Count(list2, (byte[] x) => x[0] == 81) == 10;
		string text = Enumerable.Count(list2, (byte[] x) => x[0] == 80).ToString();
		num5 = Enumerable.Count(list2, (byte[] x) => x[0] == 81);
		t.Check("frame/config-paced-250ms", ok2, "50x" + text + " 51x" + num5);
		t.Check("outcome/aio-only-partial-never-complete", num2 + num3 == 10 && num3 == Enumerable.Count(list2, (byte[] x) => x[0] == 80) && num2 > 0);
		Run(w, new RgbOutput
		{
			Kind = RgbOutputKind.Frame,
			Frame = new Rgb8[5]
		});
		t.Check("frame/wrong-length-ignored", w.B.FeatureSetLog.Count == count + list2.Count);
		t.Check("outcome/wrong-length-failed", rgbFrameOutcomeSource.TakeFrameOutcome() == RgbFrameOutcome.Failed);
		w.Fc.Advance(300L);
		Run(w, new RgbOutput
		{
			Kind = RgbOutputKind.Off
		});
		List<byte[]> featureSetLog6 = w.B.FeatureSetLog;
		cfg = featureSetLog6[featureSetLog6.Count - 1];
		t.Check("off/all-rows-black", new int[4] { 0, 4, 5, 6 }.All((int r2) => Row(cfg, r2).StartsWith("02 00 00 00")));
		dev.Reinit(RgbReinitReason.Resume);
		count = w.B.OutputLog.Count;
		w.Fc.Advance(300L);
		Run(w, HwAll(dev, new RgbHwIntent(HwMode.Static, Blue, 0, 100)));
		t.Check("reinit/handshake-again", w.B.OutputLog.Count == count + 1);
		int callCount = w.B.CallCount;
		byte[] array4 = (byte[])base50.Clone();
		array4[289] = 1;
		byte[] array5 = (byte[])base50.Clone();
		array5[113] = 2;
		byte[] array6 = (byte[])base50.Clone();
		array6[18] = 16;
		byte[] r = MsiGodlikePackets.Rainbow(base50, 3, aio: true, io: true, pch: true, m2: true);
		byte[] array7 = MsiGodlikePackets.Frame51(new Rgb8[1] { Red });
		array7[2] = 8;
		byte[] array8 = MsiGodlikePackets.Frame51(new Rgb8[1] { Red });
		array8[3] = 1;
		byte[] array9 = new byte[190];
		array9[0] = 81;
		array9[1] = 9;
		array9[2] = 4;
		array9[6] = 61;
		byte[] array10 = MsiGodlikePackets.Frame51(new Rgb8[2] { Red, Red });
		array10[6] = 3;
		TxResult txResult = S(HidReportKind.FeatureSet, array4);
		bool ok3 = ((txResult == TxResult.NotPermitted || txResult == TxResult.SaveRefused) ? true : false);
		t.Check("refuse/save-byte", ok3);
		t.Check("refuse/row-7-and-row-1", S(HidReportKind.FeatureSet, array5) == TxResult.NotPermitted && S(HidReportKind.FeatureSet, array6) == TxResult.NotPermitted);
		t.Check("refuse/51-kind-08-header-1-count-61-length", S(HidReportKind.FeatureSet, array7) == TxResult.NotPermitted && S(HidReportKind.FeatureSet, array8) == TxResult.NotPermitted && S(HidReportKind.FeatureSet, array9) == TxResult.NotPermitted && S(HidReportKind.FeatureSet, array10) == TxResult.NotPermitted);
		t.Check("refuse/other-output", S(HidReportKind.Output, new byte[3] { 1, 176, 204 }) == TxResult.NotPermitted);
		t.Check("refuse/v11-style-0x51-727", S(HidReportKind.FeatureSet, Bytes727()) == TxResult.NotPermitted);
		t.Check("refuse/nothing-reached", w.B.CallCount == callCount);
		t.Check("allow/master-rainbow-row", S(HidReportKind.FeatureSet, r) == TxResult.Ok);
		byte[] array11 = new byte[290];
		array11[0] = 80;
		t.Check("refuse/no-get-after-promote", w.P.GetFeature(array11, out num5) == TxResult.NotPermitted);
		World world2 = Make(out IRgbDevice dev4);
		world2.B.FailAt.Add(world2.B.CallCount + 2);
		Run(world2, HwAll(dev4, new RgbHwIntent(HwMode.Static, Red, 0, 100)));
		t.Check("outcome/handshake-only-not-completed-colour", ((IRgbFrameOutcomeSource)dev4).TakeFrameOutcome() == RgbFrameOutcome.Failed && world2.B.OutputLog.Count == 1 && world2.B.FeatureSetLog.Count == 0);
		List<byte[]> list3 = _all.SelectMany((SimHidBackend b) => b.FeatureSetLog).ToList();
		t.Check("sweep/sent-something", list3.Count > 10);
		t.Check("sweep/never-save", list3.Where((byte[] p) => p[0] == 80).All((byte[] p) => p[289] == 0));
		t.Check("sweep/only-allowed-rows", list3.Where((byte[] p) => p[0] == 80).All((byte[] p) => Enumerable.Range(1, 288).All((int i) => p[i] == base50[i] || MsiGodlikePackets.AllowedRows.Contains(MsiGodlikePackets.RowOf(i)))));
		t.Check("sweep/outputs-only-handshake", _all.SelectMany((SimHidBackend b) => b.OutputLog).All((byte[] o) => o.AsSpan(0, 9).SequenceEqual(MsiGodlikePackets.Handshake)));
		TxResult S(HidReportKind k, byte[] array12)
		{
			long revision = ++w.Rev;
			if (!w.P.BeginBurst(revision))
			{
				return TxResult.Held;
			}
			try
			{
				return w.P.Send(k, array12);
			}
			finally
			{
				w.P.EndBurst();
				w.Fc.Advance(300L);
			}
		}
	}

	private World Make(out IRgbDevice? dev, byte[]? base50 = null, string product = "MEG X870E GODLIKE (MS-7E48)")
	{
		World w = new World();
		w.H.SetPolicy(RgbPolicy.Animate);
		HidCandidate c = new HidCandidate("\\\\?\\hid#vid_0db0&pid_0076#sim", 3504, 118, -1, 65280, 1, 65, 65, 761, "{sim}", "");
		w.B = new SimHidBackend(w.T, c);
		_all.Add(w.B);
		byte[] reply = base50 ?? Bytes("50 09 FF 00 00 00 FF 00 00 00 FF FF FF FF 03 14 1E 09 FF 00 00 00 FF 00 00 00 FF FF FF FF 03 14 1E 09 FF 00 00 00 FF 00 00 00 FF FF FF FF 03 14 1E 09 FF 00 00 00 FF 00 00 00 FF FF FF FF 03 14 1E 09 FF 00 00 00 FF 00 00 00 FF FF FF FF 03 94 00 09 FF 00 00 00 FF 00 00 00 FF FF FF FF 03 94 00 09 FF 00 00 00 FF 00 00 00 FF FF FF FF 03 94 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 09 FF 00 00 00 FF 00 00 00 FF FF FF FF 03 94 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 09 FF 00 00 00 FF 00 00 00 FF FF FF FF 03 94 00 00");
		w.B.FeatureResponder = (byte[] req) => (req.Length == 0 || req[0] != 80) ? null : reply;
		MysticLightFamily mysticLightFamily = new MysticLightFamily();
		w.P = new HidPort(w.B, mysticLightFamily.IdentityPolicy(in c), w.H, w.Fc, "mystic:sim-godlike");
		RgbDriverContext ctx = new RgbDriverContext
		{
			Clock = w.Fc,
			Host = RgbHostKind.Helper,
			Hold = w.H,
			DevOpt = (string id, string o) => (!w.Opt.TryGetValue(RgbScene.OptKey(id, o), out string value)) ? null : value
		};
		dev = mysticLightFamily.Identify(w.P, in c, new RgbPlatformFacts(SimSmbios.Build("Micro-Star International Co., Ltd.", product)), ctx);
		w.Dev = dev;
		return w;
	}

	private static void Run(World w, RgbOutput o)
	{
		long revision = ++w.Rev;
		if (!w.P.BeginBurst(revision))
		{
			return;
		}
		try
		{
			w.Dev?.Apply(o);
		}
		finally
		{
			w.P.EndBurst();
		}
	}

	private static RgbOutput HwAll(IRgbDevice d, RgbHwIntent i)
	{
		return new RgbOutput
		{
			Kind = RgbOutputKind.Hw,
			Hw = Enumerable.Repeat(i, d.Zones.Count).ToArray()
		};
	}

	private static string Row(byte[] cfg, int r)
	{
		return RgbTest.ToHex(cfg.AsSpan(1 + 16 * r, 16));
	}

	private static byte[] Bytes727()
	{
		byte[] array = new byte[727];
		array[0] = 81;
		array[1] = 9;
		array[2] = 4;
		array[6] = 240;
		return array;
	}

	private static byte[] Bytes(string hex)
	{
		return (from h in hex.Split(' ', StringSplitOptions.RemoveEmptyEntries)
			select Convert.ToByte(h, 16)).ToArray();
	}
}
