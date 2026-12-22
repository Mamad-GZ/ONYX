using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using ONYX.NetworkHelper.Lighting.Drivers;
using ONYX.Rgb;
using ONYX.Rgb.Testing;

namespace ONYX.NetworkHelper.Lighting.Testing;

public sealed class Fusion2UsbSuite : IRgbSelftestSuite
{
	private sealed class TraceClock : IRgbClock
	{
		private readonly FakeClock _c;

		private readonly RgbTrace _t;

		public long NowMs => _c.NowMs;

		public DateTime UtcNow => _c.UtcNow;

		public TraceClock(FakeClock c, RgbTrace t)
		{
			_c = c;
			_t = t;
		}

		public void Sleep(int ms)
		{
			_t.Add("sleep " + ms);
			_c.Sleep(ms);
		}
	}

	private sealed class World
	{
		public HidCandidate Cand;

		public SimHidBackend B;

		public HidPort P;

		public RgbDriverContext Ctx;

		public string PortId = "";

		public byte[]? Table;

		public byte[]? Block2;

		public GigabyteFusion2UsbDevice? Dev;

		public long Rev;

		public RgbTrace T { get; } = new RgbTrace();

		public FakeClock Fc { get; } = new FakeClock(1000000L);

		public TraceClock C { get; }

		public HoldGate H { get; } = new HoldGate();

		public GigabyteFusion2UsbFamily F { get; } = new GigabyteFusion2UsbFamily();

		public Queue<byte[]?> Replies { get; } = new Queue<byte[]>();

		public int Sets => B.FeatureSetLog.Count;

		public World()
		{
			C = new TraceClock(Fc, T);
		}

		public List<byte[]> SetsFrom(int mark)
		{
			return B.FeatureSetLog.Skip(mark).ToList();
		}
	}

	private const uint Grb = 65538u;

	private const uint Bgr = 131328u;

	private static readonly Rgb8 Red = new Rgb8(byte.MaxValue, 0, 0);

	private static readonly Rgb8 Green = new Rgb8(0, byte.MaxValue, 0);

	private static readonly Rgb8 Blue = new Rgb8(0, 0, byte.MaxValue);

	private static readonly Rgb8 White = new Rgb8(byte.MaxValue, byte.MaxValue, byte.MaxValue);

	private static readonly Rgb8 Orange = new Rgb8(byte.MaxValue, 33, 0);

	private static readonly RgbPlatformFacts Giga = new RgbPlatformFacts(SimSmbios.Build("Gigabyte Technology Co., Ltd.", "Z790 AORUS ELITE AX"));

	private static readonly RgbPlatformFacts Asus = new RgbPlatformFacts(SimSmbios.Build("ASUSTeK COMPUTER INC.", "ROG STRIX Z890-F GAMING WIFI"));

	private const string V2Hex = "CC 01 00 01 02 00 0A 00 21 00 00 03 49 54 35 37 30 32 2D 45 58 41 4D 50 4C 45 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 02 00 01 00 02 00 01 00 00 01 02 00 78 56 34 12 00 00 00 00";

	private static readonly string V3Hex = P64("CC 00 00 00 02 00 01 00 02 00 01 00 00 01 02 00");

	private static readonly string V11Breath = P64("CC 25 20 00 00 00 00 00 00 00 00 02 64 00 FF 00 00 00 00 00 00 00 20 03 20 03 C8 00");

	private static readonly string V12Cycle = P64("CC 20 FF 00 00 00 00 00 00 00 00 04 FF 00 00 00 00 00 00 00 00 00 BC 02 F4 01 00 00 00 00 07");

	private readonly List<SimHidBackend> _all = new List<SimHidBackend>();

	private int _worlds;

	public string Name => "fusion2-usb";

	public int Order => 31;

	public RgbHostKind Host => RgbHostKind.Helper;

	public void Run(RgbTest t)
	{
		HeaderLeds(t);
		Builders(t);
		Parse(t);
		Family(t);
		B760Mi1(t);
		B850Force(t);
		B850ControllerReset(t);
		Identity(t);
		NegativeIdentity(t);
		TakeControl(t);
		Frames(t);
		Slots(t);
		Hw(t);
		Off(t);
		Counts(t);
		Refusals(t);
		Isolation(t);
		Sweep(t);
	}

	private static void Builders(RgbTest t)
	{
		t.Hex("v1/request", P64("CC 60 00 00"), Fusion2Packets.Identity60());
		t.Hex("v3/request", P64("CC 61 00 00"), Fusion2Packets.Identity61());
		t.Hex("gv1/x1-bytes", P64("CC 48 00"), Fusion2Packets.LampArrayOff());
		t.Hex("gv3/x2-bytes-builder-only", P64("CC 48 01"), Fusion2Packets.LampArrayOn());
		t.Eq("v5/bucket-0", 0, Fusion2Packets.CountEnum(0));
		t.Eq("v5/bucket-32", 0, Fusion2Packets.CountEnum(32));
		t.Eq("v5/bucket-33", 1, Fusion2Packets.CountEnum(33));
		t.Eq("v5/bucket-60", 1, Fusion2Packets.CountEnum(60));
		t.Eq("v5/bucket-120", 2, Fusion2Packets.CountEnum(120));
		t.Eq("v5/bucket-256", 2, Fusion2Packets.CountEnum(256));
		t.Eq("v5/bucket-257", 3, Fusion2Packets.CountEnum(257));
		t.Eq("v5/bucket-513", 4, Fusion2Packets.CountEnum(513));
		t.Eq("v5/bucket-1024", 4, Fusion2Packets.CountEnum(1024));
		t.Hex("v5/two-channels-60-120", P64("CC 34 21 00 00"), Fusion2Packets.LedCounts(new int[6] { 60, 120, 0, 0, 0, 0 }.Select(Fusion2Packets.CountEnum).ToArray()));
		t.Hex("v5/it5711-60-60-0-0-27-2", P64("CC 34 11 00 00"), Fusion2Packets.LedCounts(new int[6] { 60, 60, 0, 0, 27, 2 }.Select(Fusion2Packets.CountEnum).ToArray()));
		t.Eq("v5/nibbles-5-7-15-map-to-1024", "4 4 4 4 3", string.Join(" ", new int[5] { 5, 7, 15, 4, 3 }.Select(Fusion2Packets.DecodeCountNibble)));
		Fusion2ColorOrder order = Fusion2ColorOrder.Decode(65538u);
		t.Hex("v6/direct-3-leds-grb", P64("CC 58 00 00 09 00 FF 00 FF 00 00 00 00 FF"), Fusion2Packets.Direct(88, 0, new Rgb8[3] { Red, Green, Blue }, order));
		Rgb8[] array = Enumerable.Repeat(White, 20).ToArray();
		t.Hex("v7/packet-1", "CC 59 00 00 39 " + Rep("FF", 57) + " 00 00", Fusion2Packets.Direct(89, 0, array.AsSpan(0, 19), order));
		t.Hex("v7/packet-2", P64("CC 59 39 00 03 FF FF FF"), Fusion2Packets.Direct(89, 19, array.AsSpan(19, 1), order));
		t.Hex("v8/static-orange-slot0", P64("CC 20 01 00 00 00 00 00 00 00 00 01 FF 00 00 21 FF 00"), Fusion2Packets.Static(0, 1u, Orange, byte.MaxValue));
		t.Hex("v8/apply", P64("CC 28 01 00 00 00 00 00 00 00"), Fusion2Packets.Apply(1u));
		t.Hex("v9/orgb-byte12-128", P64("CC 21 02 00 00 00 00 00 00 00 00 01 80 00 00 00 FF 00"), Fusion2Packets.Static(1, 2u, Red, 128));
		t.Hex("v9/apply", P64("CC 28 02 00 00 00"), Fusion2Packets.Apply(2u));
		t.Hex("v9/our-path-prescaled", P64("CC 21 02 00 00 00 00 00 00 00 00 01 FF 00 00 00 80 00"), Fusion2Packets.Static(1, 2u, Red.ScalePct(50), byte.MaxValue));
		Rgb8 c = new Rgb8(0, 155, 222);
		t.Hex("v10/all-zones-it5702", P64("CC 20 FF 00 00 00 00 00 00 00 00 01 FF 00 DE 9B 00 00"), Fusion2Packets.Static(-1, 255u, c, byte.MaxValue));
		t.Hex("v10/apply-it5702", P64("CC 28 FF 00 00 00 00 00 00 00"), Fusion2Packets.Apply(255u));
		t.Hex("v10/all-zones-it5711", P64("CC 20 FF 07 00 00 00 00 00 00 00 01 FF 00 DE 9B 00 00"), Fusion2Packets.Static(-1, 2047u, c, byte.MaxValue));
		t.Hex("v10/apply-it5711", P64("CC 28 FF 07 00 00"), Fusion2Packets.Apply(2047u));
		t.Hex("v11/header-mode-02", P64("CC 32 02"), Fusion2Packets.HeaderMode(2));
		t.Hex("v11/breathing-blue-s4", V11Breath, Fusion2Packets.Breathing(5, 32u, Blue, 4, 100));
		t.Hex("v11/apply-20", P64("CC 28 20 00 00 00 00 00 00 00"), Fusion2Packets.Apply(32u));
		t.Hex("v12/color-cycle-all-s4", V12Cycle, Fusion2Packets.ColorCycle(-1, 255u, 4, byte.MaxValue));
		t.Hex("v12/apply", P64("CC 28 FF 00 00 00"), Fusion2Packets.Apply(255u));
		int[] source = new int[4] { 0, 4, 6, 9 };
		t.Eq("speed/breath-table", "400 800 1000 1600", string.Join(" ", source.Select(Fusion2Packets.BreathP0)));
		t.Eq("speed/cycle-table", "300/100 700/500 900/700 2500/2300", string.Join(" ", source.Select((int x) => Fusion2Packets.CycleP0(x) + "/" + (Fusion2Packets.CycleP0(x) - 200))));
		t.Eq("speed/wave-table", "30 100 165 300", string.Join(" ", source.Select(Fusion2Packets.WaveP0)));
		t.Eq("speed/index-round-9-minus-9s", "9 5 5 4 0", string.Join(" ", new int[5] { 0, 44, 50, 56, 100 }.Select(Fusion2Packets.SpeedIndex)));
		t.Hex("v13/all-zones-black", P64("CC 20 FF 00 00 00 00 00 00 00 00 01 FF 00 00 00 00 00"), Fusion2Packets.Static(-1, 255u, Rgb8.Black, byte.MaxValue));
		t.Hex("v13/apply", P64("CC 28 FF 00 00 00"), Fusion2Packets.Apply(255u));
		t.Hex("v13/zero-strip-58", P64("CC 58 00 00 09"), Fusion2Packets.Direct(88, 0, new Rgb8[3], order));
		t.Hex("v13/zero-strip-59", P64("CC 59 00 00 09"), Fusion2Packets.Direct(89, 0, new Rgb8[3], order));
		t.Hex("v13/reset-style-clear", P64("CC 23 00 00"), Fusion2Packets.ClearSlot(3));
		t.Hex("v13/reset-style-clear-it5711", P64("CC 92 00 00"), Fusion2Packets.ClearSlot(10));
		t.Hex("v14/header-mode-00", P64("CC 32 00"), Fusion2Packets.HeaderMode(0));
		t.Hex("v14/all-static-black", P64("CC 20 FF 00 00 00 00 00 00 00 00 01 FF 00 00 00"), Fusion2Packets.Static(-1, 255u, Rgb8.Black, byte.MaxValue));
		t.Hex("v14/apply-ff", P64("CC 28 FF 00 00 00 00 00 00 00"), Fusion2Packets.Apply(255u));
		t.Hex("v14/wave-on-carrier-slot-22", P64("CC 22 04 00 00 00 00 00 00 00 00 06 FF 00 00 00 00 00 00 00 00 00 64 00 00 00 00 00 00 00 07 01 00 00"), Fusion2Packets.Wave(2, 4u, 4));
		t.Hex("v14/apply-04", P64("CC 28 04 00 00 00 00 00 00 00"), Fusion2Packets.Apply(4u));
		t.Hex("v15/scan-ch0", P64("CC 3C 00 00"), Fusion2Packets.Gen2Scan(0));
		t.Hex("v15/info-ch0", P64("CC 3E 00 00"), Fusion2Packets.Gen2Info(0));
		t.Eq("v15/command-map", "3C/3E 3D/3F 38/3A 39/3B", string.Join(" ", from ch in Enumerable.Range(0, 4)
			select Fusion2Packets.Gen2ScanCommand(ch).ToString("X2") + "/" + Fusion2Packets.Gen2InfoCommand(ch).ToString("X2")));
		bool flag = Fusion2Packets.TryParseGen2Info(Bytes(P64("CC 02 1E 00 0C 00")), out int[] counts, out int total);
		t.Check("v15/parse-two-strips-30-12-total-42", flag && string.Join(",", counts) == "30,12" && total == 42, string.Join(",", counts) + " total " + total);
		(uint, string)[] array2 = new (uint, string)[10]
		{
			(65538u, "GRB"),
			(131328u, "BGR"),
			(258u, "RGB"),
			(0u, "OFF"),
			(16842754u, "INVALID"),
			(771u, "INVALID"),
			(65537u, "INVALID"),
			(131073u, "GBR"),
			(66048u, "BRG"),
			(513u, "RBG")
		};
		for (int num = 0; num < array2.Length; num++)
		{
			var (word, expected) = array2[num];
			t.Eq("v16/decode-" + word.ToString("x8"), expected, Fusion2ColorOrder.Decode(word).Name);
		}
		t.Hex("v16/place-red-gbr", "00 00 FF", PlaceRed(131073u));
		t.Hex("v16/place-red-brg", "00 FF 00", PlaceRed(66048u));
		t.Hex("v16/place-red-off-falls-back-grb", "00 FF 00", PlaceRed(0u));
		t.Hex("v16/place-red-invalid-falls-back-grb", "00 FF 00", PlaceRed(771u));
		t.Eq("v16/off-effective-is-grb", "GRB", Fusion2ColorOrder.Decode(0u).Effective().Name);
		t.Hex("v17/srgb-variant-5a", P64("CC 21 02 00 00 00 00 00 00 00 00 01 5A 00 00 00 FF"), Fusion2Packets.Static(1, 2u, Red, 90));
		t.Hex("v17/srgb-apply-ff", P64("CC 28 FF"), Fusion2Packets.Apply(255u));
	}

	private static byte[] PlaceRed(uint word)
	{
		byte[] array = new byte[3];
		Fusion2ColorOrder.Decode(word).Place(Red, array);
		return array;
	}

	private static void Parse(RgbTest t)
	{
		bool flag = Fusion2ConfigTable.TryParse(Bytes("CC 01 00 01 02 00 0A 00 21 00 00 03 49 54 35 37 30 32 2D 45 58 41 4D 50 4C 45 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 02 00 01 00 02 00 01 00 00 01 02 00 78 56 34 12 00 00 00 00"), 64, out Fusion2ConfigTable table, out string reason);
		t.Check("v2/identity-checks-pass", flag && table != null, reason);
		if (table == null)
		{
			return;
		}
		t.Eq("v2/device-num", (byte)0, table.DeviceNum);
		t.Eq("v2/strip-detect", (byte)1, table.StripDetect);
		t.Eq("v2/firmware", "2.0.10.0", table.Firmware);
		t.Eq("v2/fw-id-and-rev", "00/0A", table.FwId.ToString("X2") + "/" + table.FwRev.ToString("X2"));
		t.Eq("v2/count-enums", "1 2 0 0 0 0", string.Join(" ", Enumerable.Range(0, 6).Select(table.CountEnum)));
		t.Check("v2/flags-persist-and-lamparray", table.Flags == 3 && table.SupportsPersist && table.HasLampArray);
		t.Eq("v2/product", "IT5702-EXAMPLE", table.ProductString);
		t.Eq("v2/cal-strips", "GRB GRB", Fusion2ColorOrder.Decode(table.CalStrip0).Name + " " + Fusion2ColorOrder.Decode(table.CalStrip1).Name);
		t.Eq("v2/rgb-cali", "BGR", Fusion2ColorOrder.Decode(table.RgbCali).Name);
		t.Eq("v2/chip-id", "0x12345678", table.ChipIdText);
		t.Check("v2/n-plus-one-count-passes", Fusion2ConfigTable.TryParse(Bytes("CC 01 00 01 02 00 0A 00 21 00 00 03 49 54 35 37 30 32 2D 45 58 41 4D 50 4C 45 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 02 00 01 00 02 00 01 00 00 01 02 00 78 56 34 12 00 00 00 00"), 65, out Fusion2ConfigTable _, out string reason2));
		bool flag2 = Fusion2CalBlock2.TryParse(Bytes(V3Hex), 64, out uint[] words, out reason2);
		t.Check("v3/parses", flag2 && words != null && words.Length == 4);
		if (words != null)
		{
			t.Eq("v3/strip2-5", "GRB GRB BGR OFF", string.Join(" ", words.Select((uint x) => Fusion2ColorOrder.Decode(x).Name)));
			t.Eq("v3/strip5-off-uses-grb", "GRB", Fusion2ColorOrder.Decode(words[3]).Effective().Name);
		}
		t.Check("v3/bad-report-id-refused", !Fusion2CalBlock2.TryParse(Bytes(P64("00 00 00 00 02")), 64, out uint[] _, out reason2));
		bool flag3 = Fusion2ConfigTable.TryParse(Tab(3, 7, 245, 0, 0, 0, 10), 64, out Fusion2ConfigTable table3, out reason2);
		t.Check("gv2/example-d-identity-passes", flag3 && table3 != null);
		if (table3 != null)
		{
			t.Eq("gv2/example-d-raw-nibbles", "7 0 5 15 0 0", string.Join(" ", Enumerable.Range(0, 6).Select(table3.RawNibble)));
			t.Eq("gv2/example-d-1024-bucket", "4 0 4 4 0 0", string.Join(" ", Enumerable.Range(0, 6).Select(table3.CountEnum)));
		}
		byte[] array = Bytes("CC 01 00 01 02 00 0A 00 21 00 00 03 49 54 35 37 30 32 2D 45 58 41 4D 50 4C 45 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 02 00 01 00 02 00 01 00 00 01 02 00 78 56 34 12 00 00 00 00");
		array[0] = 0;
		t.Eq("parse/report-id", "report_id", Reason(array, 64));
		t.Eq("parse/short-63", "short", Reason(Bytes("CC 01 00 01 02 00 0A 00 21 00 00 03 49 54 35 37 30 32 2D 45 58 41 4D 50 4C 45 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 02 00 01 00 02 00 01 00 00 01 02 00 78 56 34 12 00 00 00 00"), 63));
		t.Eq("parse/device-num-2", "device_num", Reason(Tab(3, 33, 0, 0, 2, 0, 10), 64));
		byte[] array2 = Tab(3, 33, 0, 0, 0, 0, 10);
		array2[20] = 7;
		t.Eq("parse/non-printable", "product_string", Reason(array2, 64));
		t.Eq("parse/empty-product", "product_string", Reason(Tab(3, 33, 0, 0, 0, 0, 10, ""), 64));
	}

	private static string Reason(byte[] b, int count)
	{
		Fusion2ConfigTable.TryParse(b, count, out Fusion2ConfigTable _, out string reason);
		return reason;
	}

	private static void Family(RgbTest t)
	{
		GigabyteFusion2UsbFamily gigabyteFusion2UsbFamily = new GigabyteFusion2UsbFamily();
		t.Check("family/enum", gigabyteFusion2UsbFamily.Family == RgbFamily.Fusion2Usb);
		t.Check("family/four-pids", gigabyteFusion2UsbFamily.MatchesIds(1165, 33431) && gigabyteFusion2UsbFamily.MatchesIds(1165, 22274) && gigabyteFusion2UsbFamily.MatchesIds(1165, 22289) && gigabyteFusion2UsbFamily.MatchesIds(1165, 35152));
		t.Check("family/unknown-pid-refused", !gigabyteFusion2UsbFamily.MatchesIds(1165, 22275) && !gigabyteFusion2UsbFamily.MatchesIds(1165, 35088));
		t.Check("family/gc-usb-0414-a100-excluded", !gigabyteFusion2UsbFamily.MatchesIds(1044, 41216));
		t.Check("family/other-vid-refused", !gigabyteFusion2UsbFamily.MatchesIds(2821, 22274));
		t.Check("family/collection-good", gigabyteFusion2UsbFamily.AcceptsCollection(Cand(22274, 0, 65417, 204, 64, 1165)));
		t.Check("family/collection-no-interface", gigabyteFusion2UsbFamily.AcceptsCollection(Cand(22274, -1, 65417, 204, 64, 1165)));
		t.Check("family/collection-it5702-mi-01-accepted", gigabyteFusion2UsbFamily.AcceptsCollection(Cand(22274, 1, 65417, 204, 64, 1165)));
		t.Check("family/collection-it5711-mi-01-accepted", gigabyteFusion2UsbFamily.AcceptsCollection(Cand(22289, 1, 65417, 204, 64, 1165)));
		t.Check("family/collection-it5711-ordinal-independent", gigabyteFusion2UsbFamily.AcceptsCollection(Cand(22289, 2, 65417, 204, 64, 1165)) && gigabyteFusion2UsbFamily.AcceptsCollection(Cand(22289, 3, 65417, 204, 64, 1165)));
		t.Check("family/collection-it5711-lamparray-refused", !gigabyteFusion2UsbFamily.AcceptsCollection(Cand(22289, 1, 89, 1, 64, 1165)));
		t.Check("family/collection-it5711-invalid-descriptor-refused", !gigabyteFusion2UsbFamily.AcceptsCollection(Cand(22289, 1, 65417, 204, 32, 1165)) && !gigabyteFusion2UsbFamily.AcceptsCollection(Cand(22289, 1, 65417, 205, 64, 1165)) && !gigabyteFusion2UsbFamily.AcceptsCollection(Cand(22289, -2, 65417, 204, 64, 1165)));
		t.Check("family/collection-other-chip-mi-01-refused", !gigabyteFusion2UsbFamily.AcceptsCollection(Cand(33431, 1, 65417, 204, 64, 1165)));
		t.Check("family/collection-page-ff72-refused", !gigabyteFusion2UsbFamily.AcceptsCollection(Cand(22274, 0, 65394, 204, 64, 1165)));
		t.Check("family/collection-usage-cd-refused", !gigabyteFusion2UsbFamily.AcceptsCollection(Cand(22274, 0, 65417, 205, 64, 1165)));
		t.Check("family/collection-feature-32-refused", !gigabyteFusion2UsbFamily.AcceptsCollection(Cand(22274, 0, 65417, 204, 32, 1165)));
		t.Check("family/registry-discovers-it", RgbFamilyRegistry.Hid.Any((IHidFamily x) => x is GigabyteFusion2UsbFamily));
	}

	private void B760Mi1(RgbTest t)
	{
		RgbPlatformFacts facts = new RgbPlatformFacts(SimSmbios.Build("Gigabyte Technology Co., Ltd.", "B760M DS3H AX DDR4"));
		World world = Make(22274, null, null, RgbPolicy.Animate, 1, 65417, 204, 64, 1165);
		GigabyteFusion2UsbDevice gigabyteFusion2UsbDevice = Ident(world, facts);
		t.Check("b760/mi1-identifies-before-control", gigabyteFusion2UsbDevice != null && world.Sets == 1 && world.B.FeatureGetLog.Count == 1 && world.B.FeatureSetLog[0][1] == 96);
		if (gigabyteFusion2UsbDevice != null)
		{
			t.Check("b760/one-argb-and-two-single-zones", Enumerable.Count(gigabyteFusion2UsbDevice.Zones, (RgbZone z) => z.Group == RgbGroup.Argb) == 1 && gigabyteFusion2UsbDevice.Layout.SingleSlots.SequenceEqual(new int[2] { 1, 3 }) && gigabyteFusion2UsbDevice.Layout.Headers[0].DirectId == 88 && gigabyteFusion2UsbDevice.Layout.AllSlots.SequenceEqual(new int[3] { 1, 3, 5 }) && gigabyteFusion2UsbDevice.Layout.FullMask == 42);
			t.Check("b760/field-identifies-interface-and-profile", gigabyteFusion2UsbDevice.FieldLine.Contains("mi=1 profile=b760m-ds3h-ax-ddr4 argb_headers=1 slots=1,3,5"));
			gigabyteFusion2UsbDevice.Reinit(RgbReinitReason.Takeover);
			int sets = world.Sets;
			Run(world, FrameOf(gigabyteFusion2UsbDevice, (int _) => Orange));
			List<byte[]> source = world.SetsFrom(sets);
			t.Check("b760/controls-rgb-accent-and-argb", source.Any((byte[] p) => p[1] == 33 && !IsClear(p)) && source.Any((byte[] p) => p[1] == 35 && !IsClear(p)) && source.Any((byte[] p) => p[1] == 88) && source.All((byte[] p) => p[1] != 89) && world.P.Health == DeviceHealthState.Active);
			t.Check("b760/no-phantom-slot-writes", source.Where((byte[] p) => Fusion2Packets.SlotIndex(p[1]) >= 0).All((byte[] p) => new int[3] { 1, 3, 5 }.Contains(Fusion2Packets.SlotIndex(p[1]))) && source.Where((byte[] p) => p[1] == 40).All((byte[] p) => (Fusion2ConfigTable.U32(p, 2) & 0xFFFFFFD5u) == 0));
			GigabyteFusion2UsbActivePolicy gigabyteFusion2UsbActivePolicy = new GigabyteFusion2UsbActivePolicy(gigabyteFusion2UsbDevice.Layout, lampArrayFlag: false, 64);
			t.Check("b760/policy-refuses-unused-channels", !gigabyteFusion2UsbActivePolicy.Allows(HidReportKind.FeatureSet, Fusion2Packets.Direct(89, 0, new Rgb8[1] { Red }, Fusion2ColorOrder.Grb), out HidRateClass rate, out string reason) && !gigabyteFusion2UsbActivePolicy.Allows(HidReportKind.FeatureSet, Fusion2Packets.ClearSlot(0), out rate, out reason) && !gigabyteFusion2UsbActivePolicy.Allows(HidReportKind.FeatureSet, Fusion2Packets.Apply(255u), out rate, out reason));
			sets = world.Sets;
			world.Fc.Advance(1000L);
			Run(world, FrameOf(gigabyteFusion2UsbDevice, (int _) => Orange));
			t.Eq("b760/unchanged-frame-no-traffic", sets, world.Sets);
			CheckSparseOff(t, "b760/from-frame", world, gigabyteFusion2UsbDevice);
			world.Fc.Advance(1000L);
			Run(world, HwOf(gigabyteFusion2UsbDevice, (int _) => new RgbHwIntent(HwMode.Breath, Red, 50, 100)));
			t.Check("b760/hardware-effect-only-mapped-slots", world.P.Health == DeviceHealthState.Active && world.SetsFrom(sets).Any((byte[] p) => p[1] == 37) && (from p in world.SetsFrom(sets)
				where p[1] == 40
				select p).All((byte[] p) => (Fusion2ConfigTable.U32(p, 2) & 0xFFFFFFD5u) == 0));
			CheckSparseOff(t, "b760/from-hw", world, gigabyteFusion2UsbDevice);
			t.Check("b760/off-remains-valid", world.P.Health == DeviceHealthState.Active && world.SetsFrom(sets).All((byte[] p) => p[1] != 89));
			Fusion2Layout fusion2Layout = Fusion2Layout.ForBoard(Fusion2Chip.It5702, 0, 0, 10, "B760M DS3H AX");
			Fusion2Layout fusion2Layout2 = Fusion2Layout.ForBoard(Fusion2Chip.It5702, 1, 0, 10, "B760M DS3H AX DDR4");
			t.Check("b760/profile-exact-model-and-primary-only", fusion2Layout.Profile == "generic" && fusion2Layout.Headers.Count == 2 && fusion2Layout2.Profile == "generic" && fusion2Layout2.Headers.Count == 0);
			World world2 = Make(22274, null, null, RgbPolicy.Animate, 1, 65417, 204, 64, 1165);
			t.Check("b760/mi1-non-gigabyte-zero-io", Ident(world2, Asus) == null && world2.B.CallCount == 0);
			World world3 = Make(22274, new byte[64], null, RgbPolicy.Animate, 1, 65417, 204, 64, 1165);
			t.Check("b760/mi1-invalid-identity-no-active-writes", Ident(world3, facts) == null && world3.Sets == 2 && world3.B.FeatureSetLog.All((byte[] p) => p[1] == 96));
		}
	}

	private void B850Force(RgbTest t)
	{
		RgbPlatformFacts facts = new RgbPlatformFacts(SimSmbios.Build("Gigabyte Technology Co., Ltd.", "B850M FORCE"));
		World world = Make(22289, Tab5711(95, 17, 17, 0), Bytes(V3Hex), RgbPolicy.Animate, 1, 65417, 204, 64, 1165);
		GigabyteFusion2UsbDevice d = Ident(world, facts);
		t.Check("b850/mi1-identity-before-control", d != null && world.Sets == 2 && world.B.FeatureSetLog.Select((byte[] p) => p[1]).SequenceEqual(new byte[2] { 96, 97 }));
		if (d == null)
		{
			return;
		}
		t.Check("b850/one-rgb-three-argb-no-phantom-zones", d.Layout.SingleSlots.SequenceEqual(new int[1] { 4 }) && d.Layout.Headers.Count == 3 && d.Layout.OnboardStrips.Count == 0 && d.Zones.Count == 4 && d.Layout.AllSlots.SequenceEqual(new int[4] { 4, 5, 6, 7 }) && d.Layout.FullMask == 240 && d.Layout.DirectModeBits == 11);
		t.Check("b850/field-profile", d.FieldLine.Contains("mi=1 profile=b850m-force argb_headers=3 slots=4,5,6,7"));
		Fusion2Layout fusion2Layout = d.Layout.WithHeaderLeds((int _, int _) => 90);
		t.Check("b850/relayout-keeps-profile", fusion2Layout.Profile == "b850m-force" && fusion2Layout.FullMask == 240 && fusion2Layout.Headers.All((Fusion2DirectChannel h) => h.StreamLeds == 90));
		d.Reinit(RgbReinitReason.Takeover);
		int sets = world.Sets;
		Run(world, FrameOf(d, (int _) => Orange));
		List<byte[]> sent = world.SetsFrom(sets);
		t.Check("b850/rgb-and-all-three-argb-traffic", new byte[4] { 36, 88, 89, 98 }.All((byte cmd) => sent.Any((byte[] p) => p[1] == cmd)) && world.P.Health == DeviceHealthState.Active);
		world.Fc.Advance(1000L);
		sets = world.Sets;
		Run(world, FrameOf(d, (int _) => Orange));
		t.Eq("b850/unchanged-frame-no-traffic", sets, world.Sets);
		CheckSparseOff(t, "b850/from-frame", world, d);
		world.Fc.Advance(1000L);
		Run(world, HwOf(d, (int _) => new RgbHwIntent(HwMode.Breath, Red, 50, 100)));
		CheckSparseOff(t, "b850/from-hw", world, d);
		t.Check("b850/reinit-frame-effect-off-no-unmapped-writes", world.P.Health == DeviceHealthState.Active && world.B.FeatureSetLog.All((byte[] p) =>
		{
			byte b = p[1];
			bool flag = (uint)(b - 99) <= 2u;
			return !flag;
		}) && world.B.FeatureSetLog.Where((byte[] p) => Fusion2Packets.SlotIndex(p[1]) >= 0).All((byte[] p) => d.Layout.HasSlot(Fusion2Packets.SlotIndex(p[1]))) && world.B.FeatureSetLog.Where((byte[] p) => p[1] == 40).All((byte[] p) => (Fusion2ConfigTable.U32(p, 2) & 0xFFFFFF0Fu) == 0));
		GigabyteFusion2UsbActivePolicy gigabyteFusion2UsbActivePolicy = new GigabyteFusion2UsbActivePolicy(d.Layout, lampArrayFlag: false, 64);
		t.Check("b850/off-does-not-widen-slot-zero-policy", !gigabyteFusion2UsbActivePolicy.Allows(HidReportKind.FeatureSet, Fusion2Packets.ClearSlot(0), out HidRateClass rate, out string reason) && !gigabyteFusion2UsbActivePolicy.Allows(HidReportKind.FeatureSet, Fusion2Packets.Static(-1, 240u, Rgb8.Black, byte.MaxValue), out rate, out reason));
		world.Fc.Advance(1000L);
		Run(world, FrameOf(d, (int _) => Red));
		world.Fc.Advance(1000L);
		sets = world.Sets;
		world.B.FailAt.Add(world.B.CallCount + 2);
		Run(world, new RgbOutput
		{
			Kind = RgbOutputKind.Off
		});
		List<byte[]> list = world.SetsFrom(sets);
		t.Check("b850/off-partial-failure-stops-before-apply-and-direct", list.Count == 1 && list[0][1] == 36 && world.P.Health == DeviceHealthState.Disabled, Cmds(list));
		int callCount = world.B.CallCount;
		Run(world, new RgbOutput
		{
			Kind = RgbOutputKind.Off
		});
		t.Eq("b850/off-disabled-does-not-retry", callCount, world.B.CallCount);
		World world2 = Make(22289, Tab5711(0, 17, 17, 0), Bytes(V3Hex), RgbPolicy.Animate, 1, 65417, 204, 64, 1165);
		t.Check("b850/non-gigabyte-zero-io", Ident(world2, Asus) == null && world2.B.CallCount == 0);
		World world3 = Make(22289, new byte[64], Bytes(V3Hex), RgbPolicy.Animate, 1, 65417, 204, 64, 1165);
		t.Check("b850/invalid-identity-no-active-writes", Ident(world3, facts) == null && world3.Sets == 2 && world3.B.FeatureSetLog.All((byte[] p) => p[1] == 96));
		t.Check("b850/profile-model-chip-primary-only", Fusion2Layout.ForBoard(Fusion2Chip.It5711, 1, 95, 0, "B850M FORCE").Profile == "generic" && Fusion2Layout.ForBoard(Fusion2Chip.It5702, 0, 95, 0, "B850M FORCE").Profile == "generic" && Fusion2Layout.ForBoard(Fusion2Chip.It5711, 0, 95, 0, "B850M FORCE OTHER").Profile == "generic");
	}

	private void B850ControllerReset(RgbTest t)
	{
		RgbPlatformFacts facts = new RgbPlatformFacts(SimSmbios.Build("Gigabyte Technology Co., Ltd.", "B850M FORCE"));
		World world = B850ResetWorld(null, 22289);
		GigabyteFusion2UsbDevice gigabyteFusion2UsbDevice = Ident(world, facts);
		t.Check("b850-controller-reset/identity-only-before-takeover", gigabyteFusion2UsbDevice != null && world.Sets == 2 && world.B.FeatureSetLog.Select((byte[] x) => x[1]).SequenceEqual(new byte[2] { 96, 97 }));
		if (gigabyteFusion2UsbDevice == null)
		{
			return;
		}
		t.Check("b850-controller-reset/physical-zones-stay-sparse", gigabyteFusion2UsbDevice.Zones.Count == 4 && gigabyteFusion2UsbDevice.Layout.SingleSlots.SequenceEqual(new int[1] { 4 }) && gigabyteFusion2UsbDevice.Layout.AllSlots.SequenceEqual(new int[4] { 4, 5, 6, 7 }) && gigabyteFusion2UsbDevice.Layout.FullMask == 240 && gigabyteFusion2UsbDevice.Layout.DirectModeBits == 11 && Enumerable.Count(gigabyteFusion2UsbDevice.Zones, (RgbZone z) => z.Group == RgbGroup.Argb && z.LedCount == 20) == 3);
		World world2 = B850ResetWorld(null, 22289);
		GigabyteFusion2UsbDevice gigabyteFusion2UsbDevice2 = Ident(world2, facts);
		int sets = world2.Sets;
		if (gigabyteFusion2UsbDevice2 != null)
		{
			Run(world2, FrameOf(gigabyteFusion2UsbDevice2, (int _) => Red));
		}
		List<byte[]> initialSent = world2.SetsFrom(sets);
		t.Check("b850-controller-reset/initial-without-reinit-remains-physical-no-x1", gigabyteFusion2UsbDevice2 != null && world2.P.Health == DeviceHealthState.Active && gigabyteFusion2UsbDevice2.LampArrayOffSent == 0 && Enumerable.Count(initialSent, IsClear) == 4 && (from x in initialSent.Where(IsClear)
			select Fusion2Packets.SlotIndex(x[1])).SequenceEqual(new int[4] { 4, 5, 6, 7 }) && initialSent.All((byte[] x) => x[1] != 72) && initialSent.Where((byte[] x) => x[1] == 40).All((byte[] x) => (Fusion2ConfigTable.U32(x, 2) & 0xFFFFFF0Fu) == 0) && initialSent.Any((byte[] x) => x[1] == 50 && x[2] == 11) && new byte[3] { 88, 89, 98 }.All((byte cmd) => Enumerable.Count(initialSent, (byte[] x) => x[1] == cmd) == 2 && RgbTest.ToHex(initialSent.Single((byte[] x) => x[1] == cmd && x[2] == 57)) == P64("CC " + cmd.ToString("X2") + " 39 00 03 00 FF 00")));
		gigabyteFusion2UsbDevice.Reinit(RgbReinitReason.Takeover);
		int sets2 = world.Sets;
		Run(world, FrameOf(gigabyteFusion2UsbDevice, (int _) => Red));
		List<byte[]> sent = world.SetsFrom(sets2);
		Seq(t, "b850-controller-reset/documented-controller-reset-before-mode", B850ResetHeads(x1: true).Concat(new string[1] { "CC 32 0B" }).ToArray(), sent);
		t.Check("b850-controller-reset/active-output-only-physical-slots-and-three-headers", (from x in sent.Skip(14)
			where Fusion2Packets.SlotIndex(x[1]) >= 0
			select x).All((byte[] x) => Fusion2Packets.SlotIndex(x[1]) == 4) && (from x in sent.Skip(14)
			where x[1] == 40
			select x).All((byte[] x) => Fusion2ConfigTable.U32(x, 2) == 16) && new byte[3] { 88, 89, 98 }.All((byte cmd) => Enumerable.Count(sent, (byte[] x) => x[1] == cmd) == 2) && !sent.Any((byte[] x) =>
		{
			byte b = x[1];
			return (b == 52 || (uint)(b - 99) <= 2u) ? true : false;
		}));
		t.Check("b850-controller-reset/positive-golden-red-payload", new byte[3] { 88, 89, 98 }.All((byte cmd) => RgbTest.ToHex(sent.Single((byte[] x) => x[1] == cmd && x[2] == 57)) == P64("CC " + cmd.ToString("X2") + " 39 00 03 00 FF 00")));
		sets2 = world.Sets;
		Run(world, FrameOf(gigabyteFusion2UsbDevice, (int _) => Red));
		t.Eq("b850-controller-reset/unchanged-frame-no-reset-or-write", sets2, world.Sets);
		RgbReinitReason[] array = new RgbReinitReason[4]
		{
			RgbReinitReason.Resume,
			RgbReinitReason.GameEdge,
			RgbReinitReason.ReOwn,
			RgbReinitReason.Reenumerated
		};
		for (int num = 0; num < array.Length; num++)
		{
			RgbReinitReason rgbReinitReason = array[num];
			world.Fc.Advance(1000L);
			gigabyteFusion2UsbDevice.Reinit(rgbReinitReason);
			sets2 = world.Sets;
			Run(world, FrameOf(gigabyteFusion2UsbDevice, (int _) => Blue));
			sent = world.SetsFrom(sets2);
			if ((rgbReinitReason == RgbReinitReason.ReOwn || rgbReinitReason == RgbReinitReason.Reenumerated) ? true : false)
			{
				Seq(t, "b850-controller-reset/" + rgbReinitReason.ToString() + "-full-reset", B850ResetHeads(rgbReinitReason == RgbReinitReason.Reenumerated), sent);
			}
			else
			{
				t.Check("b850-controller-reset/" + rgbReinitReason.ToString() + "-no-reset-or-x1", !sent.Any(IsClear) && sent.All((byte[] x) => x[1] != 72));
			}
			t.Check("b850-controller-reset/" + rgbReinitReason.ToString() + "-x1-rule", Enumerable.Count(sent, (byte[] x) => x[1] == 72) == ((rgbReinitReason == RgbReinitReason.Reenumerated) ? 1 : 0));
		}
		t.Eq("b850-controller-reset/takeover-plus-reenumerated-x1-total-two", 2, gigabyteFusion2UsbDevice.LampArrayOffSent);
		CheckSparseOff(t, "b850-controller-reset/off-remains-physical", world, gigabyteFusion2UsbDevice);
		GigabyteFusion2UsbActivePolicy gigabyteFusion2UsbActivePolicy = ResetPolicy(gigabyteFusion2UsbDevice);
		t.Check("b850-controller-reset/family-passes-exact-identity-to-policy", gigabyteFusion2UsbActivePolicy != null && ResetSupported(gigabyteFusion2UsbActivePolicy));
		if (gigabyteFusion2UsbActivePolicy != null)
		{
			B850ResetPolicy(t, gigabyteFusion2UsbActivePolicy);
		}
		string[] array2 = new string[6] { "fw", "chip-id", "flags", "device", "profile", "chip" };
		foreach (string text in array2)
		{
			byte[] array3 = B850ResetTable();
			string boardProduct = "B850M FORCE";
			ushort pid = 22289;
			switch (text)
			{
			case "fw":
				array3[6] = 28;
				break;
			case "chip-id":
				W32(array3, 56, 1460781057u);
				break;
			case "flags":
				array3[11] = 2;
				break;
			case "device":
				array3[2] = 1;
				break;
			case "profile":
				boardProduct = "B850M FORCE OTHER";
				break;
			default:
				pid = 22274;
				break;
			}
			World world3 = B850ResetWorld(array3, pid);
			GigabyteFusion2UsbDevice gigabyteFusion2UsbDevice3 = Ident(world3, new RgbPlatformFacts(SimSmbios.Build("Gigabyte", boardProduct)));
			GigabyteFusion2UsbActivePolicy gigabyteFusion2UsbActivePolicy2 = ((gigabyteFusion2UsbDevice3 == null) ? null : ResetPolicy(gigabyteFusion2UsbDevice3));
			t.Check("b850-controller-reset/" + text + "-does-not-admit-controller-window", gigabyteFusion2UsbDevice3 != null && gigabyteFusion2UsbActivePolicy2 != null && !ResetSupported(gigabyteFusion2UsbActivePolicy2) && !ArmReset(gigabyteFusion2UsbActivePolicy2, RgbReinitReason.Takeover));
			bool flag = gigabyteFusion2UsbDevice3 != null;
			if (flag)
			{
				bool flag2;
				switch (text)
				{
				case "fw":
				case "chip-id":
				case "flags":
					flag2 = true;
					break;
				default:
					flag2 = false;
					break;
				}
				flag = flag2;
			}
			if (flag)
			{
				gigabyteFusion2UsbDevice3.Reinit(RgbReinitReason.Takeover);
				int sets3 = world3.Sets;
				Run(world3, FrameOf(gigabyteFusion2UsbDevice3, (int _) => Red));
				List<byte[]> source = world3.SetsFrom(sets3);
				t.Check("b850-controller-reset/" + text + "-retains-four-physical-reset", Enumerable.Count(source, IsClear) == 4 && source.Where(IsClear).All((byte[] x) => new int[4] { 4, 5, 6, 7 }.Contains(Fusion2Packets.SlotIndex(x[1]))) && source.Where((byte[] x) => x[1] == 40).All((byte[] x) => (Fusion2ConfigTable.U32(x, 2) & 0xFFFFFF0Fu) == 0));
			}
		}
		B850ResetFailures(t, facts);
	}

	private static void B850ResetPolicy(RgbTest t, GigabyteFusion2UsbActivePolicy policy)
	{
		Type typeFromHandle = typeof(GigabyteFusion2UsbActivePolicy);
		t.Check("b850-reset-policy/bounded-window-api-present", (object)typeFromHandle.GetMethod("ArmControllerReset", BindingFlags.Instance | BindingFlags.NonPublic) != null);
		t.Check("b850-reset-policy/outside-window-zero-extra-and-global-apply-refused", !A(Bytes(P64("CC 20"))) && !A(Bytes(P64("CC 90"))) && !A(Bytes(P64("CC 28 FF 07"))) && A(Fusion2Packets.Static(4, 16u, Red, byte.MaxValue)));
		t.Check("b850-reset-policy/resume-and-game-edge-cannot-arm", !ArmReset(policy, RgbReinitReason.Resume) && !ArmReset(policy, RgbReinitReason.GameEdge));
		bool flag = ArmReset(policy, RgbReinitReason.Takeover);
		t.Check("b850-reset-policy/takeover-arms-once", flag && !ArmReset(policy, RgbReinitReason.Takeover));
		if (flag)
		{
			t.Check("b850-reset-policy/armed-forbids-save-gen2-x2", new byte[6] { 51, 71, 94, 56, 60, 63 }.All((byte cmd) => !A(Fusion2Packets.Command(cmd))) && !A(Fusion2Packets.LampArrayOn()));
			byte[] array = Bytes(P64("CC 20"));
			array[63] = 1;
			t.Check("b850-reset-policy/armed-refuses-nonzero-extra-and-unexpected-output", !A(Fusion2Packets.Static(0, 1u, Red, byte.MaxValue)) && !A(Fusion2Packets.Static(4, 16u, Red, byte.MaxValue)) && !A(array) && !A(Bytes(P64("CC 21"))) && !A(Bytes(P64("CC 28 F0"))) && !A(Bytes(P64("CC 32 0B"))) && !A(Bytes(P64("CC 58 00 00 03 00 FF 00"))));
			bool ok = new string[11]
			{
				"CC 20", "CC 21", "CC 22", "CC 23", "CC 24", "CC 25", "CC 26", "CC 27", "CC 90", "CC 91",
				"CC 92"
			}.All((string head) => A(Bytes(P64(head))));
			t.Check("b850-reset-policy/refusals-do-not-advance-eleven-ordered-clears", ok);
			t.Check("b850-reset-policy/apply-requires-exact-controller-mask", !A(Bytes(P64("CC 28 F0"))) && !A(Bytes(P64("CC 28 FF 0F"))) && A(Bytes(P64("CC 28 FF 07"))));
			t.Check("b850-reset-policy/beat-requires-zero-and-completes-once", !A(Bytes(P64("CC 31 01"))) && A(Bytes(P64("CC 31"))) && !A(Bytes(P64("CC 31"))) && !A(Bytes(P64("CC 20"))));
			DisarmReset(policy);
			t.Check("b850-reset-policy/finally-disarm-restores-sparse-policy", ResetStage(policy) == -1 && !A(Bytes(P64("CC 20"))) && !A(Bytes(P64("CC 28 FF 07"))) && A(Bytes(P64("CC 24"))));
			RgbReinitReason[] array2 = new RgbReinitReason[2]
			{
				RgbReinitReason.ReOwn,
				RgbReinitReason.Reenumerated
			};
			for (int num = 0; num < array2.Length; num++)
			{
				RgbReinitReason reason = array2[num];
				t.Check("b850-reset-policy/" + reason.ToString() + "-can-arm-new-window", ArmReset(policy, reason) && A(Bytes(P64("CC 20"))));
				DisarmReset(policy);
			}
			GigabyteFusion2UsbActivePolicy p = new GigabyteFusion2UsbActivePolicy(Fusion2Layout.ForBoard(Fusion2Chip.It5711, 0, 6, 29, "B850M FORCE"), lampArrayFlag: true, 64);
			t.Check("b850-reset-policy/layout-without-table-cannot-arm", !ResetSupported(p) && !ArmReset(p, RgbReinitReason.Takeover));
		}
		bool A(byte[] packet)
		{
			HidRateClass rate;
			string reason2;
			return policy.Allows(HidReportKind.FeatureSet, packet, out rate, out reason2);
		}
	}

	private void B850ResetFailures(RgbTest t, RgbPlatformFacts facts)
	{
		for (int i = 0; i < 14; i++)
		{
			World world = B850ResetWorld(null, 22289);
			GigabyteFusion2UsbDevice gigabyteFusion2UsbDevice = Ident(world, facts);
			if (gigabyteFusion2UsbDevice == null)
			{
				continue;
			}
			GigabyteFusion2UsbActivePolicy gigabyteFusion2UsbActivePolicy = ResetPolicy(gigabyteFusion2UsbDevice);
			gigabyteFusion2UsbDevice.Reinit(RgbReinitReason.Takeover);
			int sets = world.Sets;
			world.B.FailAt.Add(world.B.CallCount + i + 1);
			Run(world, FrameOf(gigabyteFusion2UsbDevice, (int _) => Red));
			List<byte[]> list = world.SetsFrom(sets);
			t.Check("b850-reset-failure/" + i + "-stops-and-disarms", world.P.Health == DeviceHealthState.Disabled && list.Count == i && gigabyteFusion2UsbActivePolicy != null && ResetStage(gigabyteFusion2UsbActivePolicy) == -1 && list.All((byte[] x) =>
			{
				byte b = x[1];
				bool flag = ((b == 50 || (uint)(b - 88) <= 1u || b == 98) ? true : false);
				return !flag;
			}) && gigabyteFusion2UsbDevice.LampArrayOffSent == ((i != 0) ? 1 : 0), Cmds(list));
			int callCount = world.B.CallCount;
			Run(world, FrameOf(gigabyteFusion2UsbDevice, (int _) => Blue));
			t.Eq("b850-reset-failure/" + i + "-disabled-no-retry-io", callCount, world.B.CallCount);
			World world2 = B850ResetWorld(null, 22289);
			GigabyteFusion2UsbDevice gigabyteFusion2UsbDevice2 = Ident(world2, facts);
			if (gigabyteFusion2UsbDevice2 != null)
			{
				gigabyteFusion2UsbDevice2.Reinit(RgbReinitReason.Reenumerated);
				int sets2 = world2.Sets;
				Run(world2, FrameOf(gigabyteFusion2UsbDevice2, (int _) => Blue));
				Seq(t, "b850-reset-failure/" + i + "-fresh-handle-restarts-all-banks", B850ResetHeads(x1: true), world2.SetsFrom(sets2));
				t.Eq("b850-reset-failure/" + i + "-fresh-handle-single-x1", 1, gigabyteFusion2UsbDevice2.LampArrayOffSent);
			}
		}
	}

	private World B850ResetWorld(byte[]? table = null, ushort pid = 22289)
	{
		byte[] array = new byte[64];
		array[0] = 204;
		W32(array, 4, 65538u);
		World world = Make(pid, table ?? B850ResetTable(), array, RgbPolicy.Animate, 1, 65417, 204, 64, 1165);
		world.Ctx = new RgbDriverContext
		{
			Clock = world.C,
			Host = RgbHostKind.Helper,
			Hold = world.H,
			ArgbLeds = (string _, int _) => 20
		};
		return world;
	}

	private static byte[] B850ResetTable()
	{
		byte[] array = Tab(3, 0, 0, 0, 0, 6, 29, "IT5711-GIGABYTE V1.0.29.6");
		array[1] = 1;
		array[3] = 0;
		array[4] = 1;
		array[5] = 0;
		W32(array, 52, 131328u);
		W32(array, 56, 1460781056u);
		return array;
	}

	private static string[] B850ResetHeads(bool x1)
	{
		return ((!x1) ? Array.Empty<string>() : new string[1] { "CC 48 00" }).Concat(new string[13]
		{
			"CC 20", "CC 21", "CC 22", "CC 23", "CC 24", "CC 25", "CC 26", "CC 27", "CC 90", "CC 91",
			"CC 92", "CC 28 FF 07", "CC 31"
		}).ToArray();
	}

	private static GigabyteFusion2UsbActivePolicy? ResetPolicy(GigabyteFusion2UsbDevice d)
	{
		return typeof(GigabyteFusion2UsbDevice).GetField("_policy", BindingFlags.Instance | BindingFlags.NonPublic)?.GetValue(d) as GigabyteFusion2UsbActivePolicy;
	}

	private static bool ResetSupported(GigabyteFusion2UsbActivePolicy p)
	{
		object obj = typeof(GigabyteFusion2UsbActivePolicy).GetProperty("ControllerWideResetSupported", BindingFlags.Instance | BindingFlags.NonPublic)?.GetValue(p);
		if (obj is bool)
		{
			return (bool)obj;
		}
		return false;
	}

	private static bool ArmReset(GigabyteFusion2UsbActivePolicy p, RgbReinitReason reason)
	{
		object obj = typeof(GigabyteFusion2UsbActivePolicy).GetMethod("ArmControllerReset", BindingFlags.Instance | BindingFlags.NonPublic)?.Invoke(p, new object[1] { reason });
		if (obj is bool)
		{
			return (bool)obj;
		}
		return false;
	}

	private static void DisarmReset(GigabyteFusion2UsbActivePolicy p)
	{
		typeof(GigabyteFusion2UsbActivePolicy).GetMethod("DisarmControllerReset", BindingFlags.Instance | BindingFlags.NonPublic)?.Invoke(p, null);
	}

	private static int ResetStage(GigabyteFusion2UsbActivePolicy p)
	{
		object obj = typeof(GigabyteFusion2UsbActivePolicy).GetField("_controllerResetStage", BindingFlags.Instance | BindingFlags.NonPublic)?.GetValue(p);
		if (obj is int)
		{
			return (int)obj;
		}
		return int.MinValue;
	}

	private void Identity(RgbTest t)
	{
		World world = Make(22274, null, null, RgbPolicy.Animate, 0, 65417, 204, 64, 1165);
		GigabyteFusion2UsbDevice gigabyteFusion2UsbDevice = Ident(world);
		t.Check("identity/it5702-identified", gigabyteFusion2UsbDevice != null);
		t.Hex("v1/device-first-set", P64("CC 60 00 00"), At(world.B.FeatureSetLog, 0));
		t.Hex("v1/device-get-request", P64("CC"), At(world.B.FeatureGetLog, 0));
		t.Eq("identity/only-identity-writes", 1, world.Sets);
		if (gigabyteFusion2UsbDevice != null)
		{
			t.Eq("identity/stable-id", "fusion2:5702:0", gigabyteFusion2UsbDevice.Id);
			t.Check("identity/brand-family-bus", gigabyteFusion2UsbDevice.Brand == "gigabyte" && gigabyteFusion2UsbDevice.Family == RgbFamily.Fusion2Usb && gigabyteFusion2UsbDevice.Bus == RgbBusKind.Hid);
			t.Check("identity/caps", gigabyteFusion2UsbDevice.Caps == new RgbDeviceCaps(RgbClass.UsbDirect, RgbHwModes.Static | RgbHwModes.Breath | RgbHwModes.Cycle, 30, HwSpeed: true, HwBrightness: false, PreferHwForFree: false), gigabyteFusion2UsbDevice.Caps.ToString());
			t.Check("identity/stream-cap-within-usb-limit", gigabyteFusion2UsbDevice.Caps.StreamMaxFps <= 30);
			t.Check("identity/port-promoted", world.P.Promoted && world.P.Health == DeviceHealthState.Identified && gigabyteFusion2UsbDevice.Port == world.P);
			t.Eq("zones/it5702", "Mb/MbStrip/0/1 Mb/MbStrip/1/1 Mb/MbStrip/2/1 Mb/MbStrip/3/1 Mb/MbStrip/4/1 Mb/MbStrip/5/1 Argb/ArgbHeader/0/60 Argb/ArgbHeader/1/60", ZoneStr(gigabyteFusion2UsbDevice));
			t.Check("identity/field-line", gigabyteFusion2UsbDevice.FieldLine.Contains("product=IT5702-EXAMPLE") && gigabyteFusion2UsbDevice.FieldLine.Contains("flags=0x03") && gigabyteFusion2UsbDevice.FieldLine.Contains("fw=2.0.10.0") && gigabyteFusion2UsbDevice.FieldLine.Contains("chip_id=0x12345678"), gigabyteFusion2UsbDevice.FieldLine);
			t.Check("identity/name-printable-64", gigabyteFusion2UsbDevice.Name.Length <= 64 && gigabyteFusion2UsbDevice.Name.All((char ch) => ch >= ' ' && ch <= '~'), gigabyteFusion2UsbDevice.Name);
			World world2 = Make(22274, null, null, RgbPolicy.Animate, 0, 65417, 204, 64, 1165);
			world2.B.FeatureCountPlusOne = true;
			t.Check("identity/n-plus-one-count", Ident(world2) != null);
			World world3 = Make(22274, null, null, RgbPolicy.Animate, 0, 65417, 204, 65, 1165);
			GigabyteFusion2UsbDevice gigabyteFusion2UsbDevice2 = Ident(world3);
			t.Check("identity/feature-len-65-pads", gigabyteFusion2UsbDevice2 != null && world3.B.FeatureSetLog[0].Length == 65 && RgbTest.ToHex(world3.B.FeatureSetLog[0].AsSpan(0, 64)) == P64("CC 60 00 00"));
			World world4 = Make(22289, Tab5711(0, 17, 17, 0), Bytes(V3Hex), RgbPolicy.Animate, 0, 65417, 204, 64, 1165);
			GigabyteFusion2UsbDevice gigabyteFusion2UsbDevice3 = Ident(world4);
			t.Check("identity/it5711-identified", gigabyteFusion2UsbDevice3 != null);
			t.Eq("identity/it5711-reads-60-then-61", "60 61", string.Join(" ", world4.B.FeatureSetLog.Select((byte[] p) => p[1].ToString("X2"))));
			if (gigabyteFusion2UsbDevice3 != null)
			{
				t.Eq("zones/it5711-fw00", "Mb/MbStrip/0/1 Mb/MbStrip/1/1 Mb/MbStrip/2/1 Mb/MbStrip/3/1 Mb/MbStrip/4/1 Mb/MbStrip/5/27 Mb/MbStrip/6/2 Argb/ArgbHeader/0/60 Argb/ArgbHeader/1/60 Argb/ArgbHeader/2/60 Argb/ArgbHeader/3/60", ZoneStr(gigabyteFusion2UsbDevice3));
				t.Eq("identity/it5711-mode-bits-7b", (byte)123, gigabyteFusion2UsbDevice3.Layout.DirectModeBits);
				t.Check("identity/it5711-cal2-read", gigabyteFusion2UsbDevice3.FieldLine.Contains("cal2=ok"), gigabyteFusion2UsbDevice3.FieldLine);
			}
			GigabyteFusion2UsbDevice gigabyteFusion2UsbDevice4 = Ident(Make(22289, Tab5711(7, 17, 17, 0), Bytes(V3Hex), RgbPolicy.Animate, 0, 65417, 204, 64, 1165));
			t.Check("identity/it5711-unknown-fw-strips-single", gigabyteFusion2UsbDevice4 != null && gigabyteFusion2UsbDevice4.Layout.DirectModeBits == 27 && ZoneStr(gigabyteFusion2UsbDevice4) == "Mb/MbStrip/0/1 Mb/MbStrip/1/1 Mb/MbStrip/2/1 Mb/MbStrip/3/1 Mb/MbStrip/4/1 Mb/MbStrip/5/1 Mb/MbStrip/6/1 Argb/ArgbHeader/0/60 Argb/ArgbHeader/1/60 Argb/ArgbHeader/2/60 Argb/ArgbHeader/3/60", (gigabyteFusion2UsbDevice4 == null) ? "null" : ZoneStr(gigabyteFusion2UsbDevice4));
			byte[] array = Bytes(V3Hex);
			array[0] = 0;
			t.Check("identity/it5711-cal2-unreadable-still-identified", Ident(Make(22289, Tab5711(0, 17, 17, 0), array, RgbPolicy.Animate, 0, 65417, 204, 64, 1165))?.FieldLine.Contains("cal2=unread") ?? false);
			t.Eq("identity/it5711-cal2-unreadable-logged-once", 1, RgbSelftestRunner.Capture.Count("calibration block 2 unreadable"));
			GigabyteFusion2UsbDevice gigabyteFusion2UsbDevice5 = Ident(Make(35152, Tab(3, 33, 0, 0, 0, 0, 10, "IT82950-EXAMPLE"), null, RgbPolicy.Animate, 0, 65417, 204, 64, 1165));
			t.Check("zones/it82950-headers-only", gigabyteFusion2UsbDevice5 != null && ZoneStr(gigabyteFusion2UsbDevice5) == "Argb/ArgbHeader/0/60 Argb/ArgbHeader/1/60", (gigabyteFusion2UsbDevice5 == null) ? "null" : ZoneStr(gigabyteFusion2UsbDevice5));
			GigabyteFusion2UsbDevice gigabyteFusion2UsbDevice6 = Ident(Make(22274, Tab(3, 33, 0, 0, 1, 0, 10), null, RgbPolicy.Animate, 0, 65417, 204, 64, 1165));
			t.Check("zones/it5702-mcu1-singles", gigabyteFusion2UsbDevice6 != null && gigabyteFusion2UsbDevice6.Id == "fusion2:5702:1" && ZoneStr(gigabyteFusion2UsbDevice6) == string.Join(" ", from i in Enumerable.Range(0, 8)
				select "Mb/MbStrip/" + i + "/1"), (gigabyteFusion2UsbDevice6 == null) ? "null" : ZoneStr(gigabyteFusion2UsbDevice6));
			GigabyteFusion2UsbDevice gigabyteFusion2UsbDevice7 = Ident(Make(33431, Tab(3, 33, 0, 0, 0, 0, 10, "IT8297-EXAMPLE"), null, RgbPolicy.Animate, 0, 65417, 204, 64, 1165));
			t.Check("zones/it8297-like-it5702", gigabyteFusion2UsbDevice7 != null && gigabyteFusion2UsbDevice7.Zones.Count == 8 && gigabyteFusion2UsbDevice7.Zones.Sum((RgbZone z) => z.LedCount) == 126);
		}
	}

	private void NegativeIdentity(RgbTest t)
	{
		World world = Make(22274, null, null, RgbPolicy.Animate, 0, 65417, 204, 64, 1165);
		t.Check("neg/dmi-asus-zero-io", Ident(world, Asus) == null && world.B.CallCount == 0);
		World world2 = Make(22274, null, null, RgbPolicy.Animate, 0, 65417, 204, 64, 1165);
		t.Check("neg/dmi-empty-zero-io", Ident(world2, new RgbPlatformFacts(SmbiosInfo.Empty)) == null && world2.B.CallCount == 0);
		World world3 = Make(22274, null, null, RgbPolicy.Animate, 0, 65394, 204, 64, 1165);
		t.Check("neg/usage-page-zero-io", Ident(world3) == null && world3.B.CallCount == 0);
		World world4 = Make(22274, null, null, RgbPolicy.Animate, 2, 65417, 204, 64, 1165);
		t.Check("neg/interface-2-zero-io", Ident(world4) == null && world4.B.CallCount == 0);
		World world5 = Make(22275, null, null, RgbPolicy.Animate, 0, 65417, 204, 64, 1165);
		t.Check("neg/unknown-pid-zero-io", Ident(world5) == null && world5.B.CallCount == 0);
		World world6 = Make(41216, null, null, RgbPolicy.Animate, 0, 65417, 204, 64, 1044);
		t.Check("neg/gc-usb-zero-io", Ident(world6) == null && world6.B.CallCount == 0);
		World world7 = Make(22274, null, null, RgbPolicy.Animate, 0, 65417, 204, 32, 1165);
		t.Check("neg/feature-len-32-zero-io", Ident(world7) == null && world7.B.CallCount == 0);
		World w = Make(22274, null, null, RgbPolicy.HoldGame, 0, 65417, 204, 64, 1165);
		t.Check("game/in-game-detects", Ident(w) != null);
		World world8 = Make(22274, null, null, RgbPolicy.Animate, 0, 65417, 204, 64, 1165);
		byte[] array = Tab(3, 33, 0, 0, 0, 0, 10);
		array[0] = 0;
		world8.Replies.Enqueue(array);
		world8.Replies.Enqueue(Tab(3, 33, 0, 0, 0, 0, 10));
		GigabyteFusion2UsbDevice gigabyteFusion2UsbDevice = Ident(world8);
		List<string> list = world8.T.Events.ToList();
		int num = list.IndexOf("hid getf CC");
		int num2 = list.IndexOf("sleep 50");
		int num3 = list.FindIndex(num + 1, (string e) => e.StartsWith("hid setf CC 60", StringComparison.Ordinal));
		t.Check("gv2/race-retry-once-after-50ms", gigabyteFusion2UsbDevice != null && world8.Sets == 2 && num >= 0 && num2 > num && num3 > num2, string.Join(" | ", list));
		World world9 = Make(22274, array, null, RgbPolicy.Animate, 0, 65417, 204, 64, 1165);
		t.Check("gv2/example-c-bad-id-twice-rejected", Ident(world9) == null && world9.Sets == 2 && world9.B.FeatureSetLog.All((byte[] p) => p[1] == 96) && world9.Fc.SleptMs == 50);
		World world10 = Make(22274, Tab(3, 33, 0, 0, 0, 0, 10).AsSpan(0, 40).ToArray(), null, RgbPolicy.Animate, 0, 65417, 204, 64, 1165);
		t.Check("gv2/example-c-short-rejected", Ident(world10) == null && world10.Sets == 2);
		byte[] array2 = Tab(3, 33, 0, 0, 0, 0, 10);
		array2[20] = 7;
		World world11 = Make(22274, array2, null, RgbPolicy.Animate, 0, 65417, 204, 64, 1165);
		t.Check("gv2/example-c-non-printable-rejected", Ident(world11) == null && world11.Sets == 2);
		World w2 = Make(22274, Tab(3, 33, 0, 0, 0, 0, 10, ""), null, RgbPolicy.Animate, 0, 65417, 204, 64, 1165);
		t.Check("neg/empty-product-rejected", Ident(w2) == null);
		World world12 = Make(22274, Tab(3, 33, 0, 0, 2, 0, 10), null, RgbPolicy.Animate, 0, 65417, 204, 64, 1165);
		t.Check("neg/device-num-2-rejected", Ident(world12) == null && world12.B.FeatureSetLog.All((byte[] p) => p[1] == 96));
		World world13 = Make(22274, null, null, RgbPolicy.Animate, 0, 65417, 204, 64, 1165);
		world13.B.FailAt.Add(2);
		t.Check("neg/transport-failure-no-retry", Ident(world13) == null && world13.Sets == 1 && world13.P.Health == DeviceHealthState.Rejected);
		World wq = Make(22274, null, null, RgbPolicy.Animate, 0, 65417, 204, 64, 1165);
		TxResult txResult = wq.P.Send(HidReportKind.FeatureSet, Fusion2Packets.Static(0, 1u, Red, byte.MaxValue));
		TxResult txResult2 = wq.P.Send(HidReportKind.FeatureSet, Fusion2Packets.Identity61());
		TxResult txResult3 = wq.P.Send(HidReportKind.FeatureSet, Fusion2Packets.LampArrayOff());
		t.Check("neg/identity-policy-refuses-writes", txResult == TxResult.NotPermitted && txResult2 == TxResult.NotPermitted && txResult3 == TxResult.NotPermitted && wq.B.SendCount == 0);
		Fusion2Layout lay = Fusion2Layout.For(Fusion2Chip.It5702, 0, 0, 0);
		t.Throws<InvalidOperationException>("neg/promote-without-identity-throws", () =>
		{
			wq.P.Promote(new GigabyteFusion2UsbActivePolicy(lay, lampArrayFlag: true, 64), GigabyteFusion2UsbDevice.CapsFor());
		});
	}

	private void TakeControl(RgbTest t)
	{
		World world = Ready(22274);
		GigabyteFusion2UsbDevice dev = world.Dev;
		if (dev == null)
		{
			t.Check("v4/setup", ok: false, "not identified");
			return;
		}
		int sets = world.Sets;
		world.T.Clear();
		Run(world, FrameOf(dev, (int _) => Red));
		List<byte[]> list = world.SetsFrom(sets);
		Seq(t, "v4/it5702-sequence", new string[12]
		{
			"CC 48 00", "CC 20 00 00", "CC 21 00 00", "CC 22 00 00", "CC 23 00 00", "CC 24 00 00", "CC 25 00 00", "CC 26 00 00", "CC 27 00 00", "CC 28 FF 00",
			"CC 31 00", "CC 32 03"
		}, list);
		List<string> list2 = world.T.Events.ToList();
		int num = list2.IndexOf("hid setf CC 32 03 len 64");
		t.Check("v4/settle-50ms-after-0x32-before-data", num >= 0 && num + 1 < list2.Count && list2[num + 1] == "sleep 50" && list2.Skip(num + 2).FirstOrDefault((string e) => e.StartsWith("hid setf", StringComparison.Ordinal)) == "hid setf CC 58 00 len 64", (num < 0) ? "no 0x32" : string.Join(" | ", list2.Skip(num).Take(3)));
		t.Check("v4/no-0x34-when-table-matches", list.All((byte[] p) => p[1] != 52));
		t.Eq("v4/state-right-after-control", 27, list.Count);
		t.Hex("gv1/x1-first-and-exact", P64("CC 48 00"), At(list, 0));
		t.Eq("gv1/x1-count", 1, dev.LampArrayOffSent);
		sets = world.Sets;
		Run(world, FrameOf(dev, (int _) => Green));
		t.Check("gv1/x1-once-per-takeover", world.SetsFrom(sets).All((byte[] p) => p[1] != 72) && dev.LampArrayOffSent == 1);
		dev.Reinit(RgbReinitReason.Resume);
		sets = world.Sets;
		Run(world, FrameOf(dev, (int _) => Green));
		List<byte[]> list3 = world.SetsFrom(sets);
		t.Check("gv1/resume-no-x1-no-reset", list3.All((byte[] p) => p[1] != 72) && !list3.Any(IsClear) && Enumerable.Count(list3, (byte[] p) => p[1] == 50) == 1 && Enumerable.Count(list3, (byte[] p) => p[1] == 88) == 4, Cmds(list3));
		dev.Reinit(RgbReinitReason.GameEdge);
		sets = world.Sets;
		Run(world, FrameOf(dev, (int _) => Green));
		List<byte[]> list4 = world.SetsFrom(sets);
		t.Check("reinit/game-edge-colors-only", list4.All((byte[] p) =>
		{
			byte b = p[1];
			bool flag = ((b == 50 || b == 72) ? true : false);
			return !flag;
		}) && !list4.Any(IsClear) && Enumerable.Count(list4, (byte[] p) => p[1] == 88) == 4 && Enumerable.Count(list4, (byte[] p) => p[1] == 89) == 4, Cmds(list4));
		dev.Reinit(RgbReinitReason.ReOwn);
		sets = world.Sets;
		Run(world, FrameOf(dev, (int _) => Green));
		List<byte[]> list5 = world.SetsFrom(sets);
		t.Check("reinit/reown-resets-without-x1", list5.All((byte[] p) => p[1] != 72) && Enumerable.Count(list5, IsClear) == 8, Cmds(list5));
		dev.Reinit(RgbReinitReason.Reenumerated);
		sets = world.Sets;
		Run(world, FrameOf(dev, (int _) => Green));
		List<byte[]> list6 = world.SetsFrom(sets);
		t.Check("gv1/reenumerated-x1-again", RgbTest.ToHex(At(list6, 0)) == P64("CC 48 00") && dev.LampArrayOffSent == 2, Cmds(list6));
		World world2 = Ready(22289, Tab5711(0, 17, 17, 0), Bytes(V3Hex));
		if (world2.Dev != null)
		{
			int sets2 = world2.Sets;
			Run(world2, FrameOf(world2.Dev, (int _) => Blue));
			Seq(t, "v4/it5711-sequence", new string[15]
			{
				"CC 48 00", "CC 20 00 00", "CC 21 00 00", "CC 22 00 00", "CC 23 00 00", "CC 24 00 00", "CC 25 00 00", "CC 26 00 00", "CC 27 00 00", "CC 90 00 00",
				"CC 91 00 00", "CC 92 00 00", "CC 28 FF 07", "CC 31 00", "CC 32 7B"
			}, world2.SetsFrom(sets2));
		}
		else
		{
			t.Check("v4/it5711-sequence", ok: false, "not identified");
		}
		World world3 = Ready(22274, Tab(1, 33, 0, 0, 0, 0, 10));
		int sets3 = world3.Sets;
		if (world3.Dev != null)
		{
			Run(world3, FrameOf(world3.Dev, (int _) => Red));
		}
		List<byte[]> list7 = world3.SetsFrom(sets3);
		t.Check("gv2/example-b-flag-01-no-x1", list7.All((byte[] p) => p[1] != 72) && RgbTest.ToHex(At(list7, 0)) == P64("CC 20 00 00"), Cmds(list7));
		world3.Dev?.Reinit(RgbReinitReason.Reenumerated);
		sets3 = world3.Sets;
		if (world3.Dev != null)
		{
			Run(world3, FrameOf(world3.Dev, (int _) => Blue));
		}
		t.Check("gv2/flag-01-reenumerated-still-no-x1", world3.SetsFrom(sets3).All((byte[] p) => p[1] != 72));
		World world4 = Make(22274, null, null, RgbPolicy.Animate, 0, 65417, 204, 64, 1165);
		GigabyteFusion2UsbDevice gigabyteFusion2UsbDevice = Ident(world4);
		int sets4 = world4.Sets;
		if (gigabyteFusion2UsbDevice != null)
		{
			Run(world4, FrameOf(gigabyteFusion2UsbDevice, (int _) => Red));
		}
		List<byte[]> list8 = world4.SetsFrom(sets4);
		t.Check("gv1/no-takeover-no-x1", gigabyteFusion2UsbDevice != null && list8.All((byte[] p) => p[1] != 72) && Enumerable.Count(list8, IsClear) == 8, Cmds(list8));
	}

	private void Frames(RgbTest t)
	{
		World world = Ready(22274);
		GigabyteFusion2UsbDevice d = world.Dev;
		int sets = world.Sets;
		Run(world, Out(ZoneFrame(d, (int z, int i) => (d.Zones[z].Kind != RgbZoneKind.ArgbHeader) ? Rgb8.Black : White)));
		List<byte[]> actual = (from p in world.SetsFrom(sets)
			where p[1] == 89
			select p).ToList();
		Seq(t, "v7/device-60-leds-four-packets", new string[4]
		{
			"CC 59 00 00 39 " + Rep("FF", 57),
			"CC 59 39 00 39 " + Rep("FF", 57),
			"CC 59 72 00 39 " + Rep("FF", 57),
			"CC 59 AB 00 09 " + Rep("FF", 9)
		}, actual);
		sets = world.Sets;
		Run(world, Out(ZoneFrame(d, (int z, int i) => (d.Zones[z].Kind != RgbZoneKind.ArgbHeader) ? Rgb8.Black : White)));
		t.Eq("frame/unchanged-zero-sends", 0, world.Sets - sets);
		sets = world.Sets;
		Rgb8[] h0 = new Rgb8[3] { Red, Green, Blue };
		Run(world, Out(ZoneFrame(d, (int z, int i) =>
		{
			if (d.Zones[z].Kind != RgbZoneKind.ArgbHeader)
			{
				return Rgb8.Black;
			}
			if (d.Zones[z].Index != 0)
			{
				return White;
			}
			return (i >= 3) ? Rgb8.Black : h0[i];
		})));
		List<byte[]> list = world.SetsFrom(sets);
		t.Check("frame/changed-channel-only", list.Count == 4 && list.All((byte[] p) => p[1] == 88), Cmds(list));
		t.Hex("v6/device-colour-order-grb", P64("CC 58 00 00 39 00 FF 00 FF 00 00 00 00 FF"), At(list, 0));
		t.Eq("frame/header-mode-once", 1, Enumerable.Count(world.B.FeatureSetLog, (byte[] p) => p[1] == 50));
		t.Hex("frame/bgr-calibration-places-red-last", "00 00 FF", FirstDirectLed(Tab(3, 33, 0, 0, 0, 0, 10, "IT5702-EXAMPLE", 65538u, 131328u), 22274, 89, 1));
		t.Hex("frame/cal-zero-falls-back-grb", "00 FF 00", FirstDirectLed(Tab(3, 33, 0, 0, 0, 0, 10, "IT5702-EXAMPLE", 0u), 22274, 88, 0));
		t.Hex("frame/cal-invalid-falls-back-grb", "00 FF 00", FirstDirectLed(Tab(3, 33, 0, 0, 0, 0, 10, "IT5702-EXAMPLE", 771u), 22274, 88, 0));
		byte[] array = Bytes(V3Hex);
		array[0] = 0;
		t.Hex("frame/it5711-cal2-unread-0x62-grb", "00 FF 00", FirstDirectLed(Tab5711(0, 17, 17, 0), 22289, 98, 2, array));
		t.Hex("frame/it5711-v3-strip4-bgr-0x64", "00 00 FF", FirstDirectLed(Tab5711(0, 17, 17, 0), 22289, 100, -1, Bytes(V3Hex)));
		t.Hex("frame/it5711-v3-strip5-off-0x65-grb", "00 FF 00", FirstDirectLed(Tab5711(0, 17, 17, 0), 22289, 101, -2, Bytes(V3Hex)));
		World world2 = Ready(22289, Tab5711(0, 17, 17, 0), Bytes(V3Hex));
		int sets2 = world2.Sets;
		if (world2.Dev != null)
		{
			Run(world2, FrameOf(world2.Dev, (int _) => Red));
		}
		List<byte[]> list2 = world2.SetsFrom(sets2);
		t.Check("frame/it5711-onboard-strips-streamed", Enumerable.Count(list2, (byte[] p) => p[1] == 100) == 2 && Enumerable.Count(list2, (byte[] p) => p[1] == 101) == 1 && Enumerable.Count(list2, (byte[] p) => p[1] == 99) == 4, Cmds(list2));
		sets = world.Sets;
		d.Apply(new RgbOutput
		{
			Kind = RgbOutputKind.Frame,
			Frame = new Rgb8[5]
		});
		t.Check("frame/size-mismatch-zero-sends-logged", world.Sets == sets && RgbSelftestRunner.Capture.Count("frame size 5") == 1);
	}

	private byte[] FirstDirectLed(byte[] table, ushort pid, byte channelId, int headerOrStrip, byte[]? block2 = null)
	{
		World world = Ready(pid, table, block2);
		if (world.Dev == null)
		{
			return Array.Empty<byte>();
		}
		GigabyteFusion2UsbDevice dev = world.Dev;
		List<int> list = (from x in dev.Zones.Select((RgbZone z, int i) => (z: z, i: i))
			where x.z.Kind == RgbZoneKind.MbStrip && x.z.LedCount > 1
			select x.i).ToList();
		int target = ((headerOrStrip >= 0) ? dev.Zones.Select((RgbZone z, int i) => (z: z, i: i)).First(((RgbZone z, int i) x) => x.z.Kind == RgbZoneKind.ArgbHeader && x.z.Index == headerOrStrip).i : list[-headerOrStrip - 1]);
		int sets = world.Sets;
		Run(world, Out(ZoneFrame(dev, (int z, int i) => (z != target || i != 0) ? Rgb8.Black : Red)));
		byte[] array = world.SetsFrom(sets).FirstOrDefault((byte[] x) => x[1] == channelId);
		if (array != null)
		{
			return array.AsSpan(5, 3).ToArray();
		}
		return Array.Empty<byte>();
	}

	private void Slots(RgbTest t)
	{
		World world = Ready(22274);
		GigabyteFusion2UsbDevice d = world.Dev;
		Run(world, FrameOf(d, (int _) => Rgb8.Black));
		world.Fc.Advance(1000L);
		int sets = world.Sets;
		Run(world, Out(ZoneFrame(d, (int z, int i) => (z != 0) ? Rgb8.Black : Orange)));
		List<byte[]> list = world.SetsFrom(sets);
		t.Eq("v8/device-exactly-two-reports", 2, list.Count);
		t.Hex("v8/device-static-orange", P64("CC 20 01 00 00 00 00 00 00 00 00 01 FF 00 00 21 FF 00"), At(list, 0));
		t.Hex("v8/device-apply", P64("CC 28 01 00 00 00 00 00 00 00"), At(list, 1));
		world.Fc.Advance(1000L);
		int num = 0;
		int num2 = 0;
		long num3 = -1L;
		long num4 = long.MaxValue;
		for (int num5 = 1; num5 <= 30; num5++)
		{
			world.Fc.Advance(33L);
			long nowMs = world.Fc.NowMs;
			int sets2 = world.Sets;
			Rgb8 c = new Rgb8((byte)(num5 * 8), 0, 0);
			Rgb8 hc = new Rgb8(0, (byte)num5, 0);
			Run(world, Out(ZoneFrame(d, (int z, int _) =>
			{
				Rgb8 result = ((z != 0) ? ((d.Zones[z].Kind != RgbZoneKind.ArgbHeader) ? Rgb8.Black : hc) : c);
				return result;
			}), streaming: true));
			List<byte[]> source = world.SetsFrom(sets2);
			num2 += Enumerable.Count(source, (byte[] p) => p[1] == 88);
			if (source.Any((byte[] p) => p[1] == 32))
			{
				num++;
				if (num3 >= 0)
				{
					num4 = Math.Min(num4, nowMs - num3);
				}
				num3 = nowMs;
			}
		}
		t.Check("slots/stream-self-limit-10-per-second", num >= 5 && num <= 10, "sent " + num);
		t.Check("slots/stream-gap-at-least-100ms", num4 >= 100, "gap " + num4);
		t.Eq("slots/stream-direct-every-frame", 120, num2);
		t.Check("slots/port-still-healthy", world.P.Health == DeviceHealthState.Active);
		world.Fc.Advance(1000L);
		Run(world, Out(ZoneFrame(d, (int z, int _) => (z != 0) ? Rgb8.Black : Blue)));
		world.Fc.Advance(20L);
		world.T.Clear();
		sets = world.Sets;
		Rgb8 last2 = new Rgb8(18, 52, 86);
		Run(world, Out(ZoneFrame(d, (int z, int _) => (z != 0) ? Rgb8.Black : last2)));
		byte[] array = world.SetsFrom(sets).FirstOrDefault((byte[] p) => p[1] == 32);
		t.Check("slots/one-shot-waits-its-turn", world.T.Events.Contains("sleep 80") && array != null && array[14] == 86 && array[15] == 52 && array[16] == 18, string.Join(" | ", world.T.Events));
	}

	private void Hw(RgbTest t)
	{
		World world = Ready(22274);
		GigabyteFusion2UsbDevice dev = world.Dev;
		Run(world, FrameOf(dev, (int _) => Rgb8.Black));
		world.Fc.Advance(1000L);
		int sets = world.Sets;
		world.T.Clear();
		Run(world, HwOf(dev, (int _) => new RgbHwIntent(HwMode.Breath, Blue, 56, 100)));
		List<byte[]> list = world.SetsFrom(sets);
		t.Hex("v11/device-header-mode-00-first", P64("CC 32 00"), At(list, 0));
		List<string> list2 = world.T.Events.ToList();
		int num = list2.IndexOf("hid setf CC 32 00 len 64");
		t.Check("v11/device-settle-after-0x32", num >= 0 && num + 1 < list2.Count && list2[num + 1] == "sleep 50");
		t.Hex("v11/device-breathing-d-led1", V11Breath, list.FirstOrDefault((byte[] p) => p[1] == 37) ?? Array.Empty<byte>());
		t.Hex("v11/device-apply-all", P64("CC 28 FF 00"), At(list, list.Count - 1));
		t.Eq("v11/device-report-count", 10, list.Count);
		sets = world.Sets;
		Run(world, HwOf(dev, (int _) => new RgbHwIntent(HwMode.Breath, Blue, 56, 100)));
		t.Eq("hw/unchanged-zero-sends", 0, world.Sets - sets);
		sets = world.Sets;
		Run(world, FrameOf(dev, (int _) => Red));
		List<byte[]> list3 = world.SetsFrom(sets);
		t.Check("hw/back-to-frame-sets-0x32-03", RgbTest.ToHex(At(list3, 0)) == P64("CC 32 03"));
		t.Eq("hw/0x32-only-on-transitions", "03 00 03", string.Join(" ", from p in world.B.FeatureSetLog
			where p[1] == 50
			select p[2].ToString("X2")));
		World world2 = Ready(22274);
		if (world2.Dev != null)
		{
			Run(world2, FrameOf(world2.Dev, (int _) => Rgb8.Black));
			world2.Fc.Advance(1000L);
			int sets2 = world2.Sets;
			Run(world2, HwOf(world2.Dev, (int z) => (z != 1) ? new RgbHwIntent(HwMode.Off, Red, 0, 0) : new RgbHwIntent(HwMode.Static, Red, 0, 50)));
			t.Hex("v9/device-prescaled-red-byte12-ff", P64("CC 21 02 00 00 00 00 00 00 00 00 01 FF 00 00 00 80"), world2.SetsFrom(sets2).FirstOrDefault((byte[] p) => p[1] == 33) ?? Array.Empty<byte>());
		}
		string expectedHex = P64("CC 20 01 00 00 00 00 00 00 00 00 04 FF 00 00 00 00 00 00 00 00 00 BC 02 F4 01 00 00 00 00 07");
		t.Hex("v12/device-color-cycle-s4", expectedHex, FirstSlotPacket(HwMode.Cycle, 56, 100, 32));
		t.Hex("hw/rainbow-maps-to-cycle-type-4", expectedHex, FirstSlotPacket(HwMode.Rainbow, 56, 100, 32));
		byte[] array = FirstSlotPacket(HwMode.Cycle, 56, 50, 32);
		t.Check("hw/cycle-brightness-in-byte12", array.Length == 64 && array[12] == 128);
		byte[] array2 = FirstSlotPacket(HwMode.Breath, 0, 50, 32);
		t.Check("hw/breath-colour-prescaled-byte12-100", array2.Length == 64 && array2[12] == 100 && array2[14] == 128 && array2[11] == 2 && array2[22] == 64 && array2[23] == 6, (array2.Length == 64) ? RgbTest.ToHex(array2.AsSpan(0, 30)) : "none");
		World world3 = Ready(35152, Tab(3, 33, 0, 0, 0, 0, 10, "IT82950-EXAMPLE"));
		if (world3.Dev != null)
		{
			Run(world3, FrameOf(world3.Dev, (int _) => Rgb8.Black));
			world3.Fc.Advance(1000L);
			int sets3 = world3.Sets;
			Run(world3, HwOf(world3.Dev, (int _) => new RgbHwIntent(HwMode.Static, Red, 0, 100)));
			List<byte[]> actual = world3.SetsFrom(sets3);
			Seq(t, "hw/it82950-argb-on-slots-2-3", new string[4] { "CC 32 00", "CC 22 04 00 00 00 00 00 00 00 00 01 FF 00 00 00 FF", "CC 23 08 00 00 00 00 00 00 00 00 01 FF 00 00 00 FF", "CC 28 0C 00" }, actual);
		}
		else
		{
			t.Check("hw/it82950-argb-on-slots-2-3", ok: false, "not identified");
		}
		World world4 = Ready(22274);
		if (world4.Dev != null)
		{
			Run(world4, FrameOf(world4.Dev, (int _) => Rgb8.Black));
			world4.Fc.Advance(1000L);
			int sets4 = world4.Sets;
			world4.Dev.Apply(new RgbOutput
			{
				Kind = RgbOutputKind.Hw,
				Hw = new RgbHwIntent[2]
			});
			t.Check("hw/size-mismatch-zero-sends", world4.Sets == sets4);
		}
	}

	private byte[] FirstSlotPacket(HwMode mode, int speed, int bright, byte cmd)
	{
		World world = Ready(22274);
		if (world.Dev == null)
		{
			return Array.Empty<byte>();
		}
		Run(world, FrameOf(world.Dev, (int _) => Rgb8.Black));
		world.Fc.Advance(1000L);
		int sets = world.Sets;
		Run(world, HwOf(world.Dev, (int _) => new RgbHwIntent(mode, Blue, speed, bright)));
		return world.SetsFrom(sets).FirstOrDefault((byte[] p) => p[1] == cmd) ?? Array.Empty<byte>();
	}

	private static void CheckSparseOff(RgbTest t, string name, World w, GigabyteFusion2UsbDevice d)
	{
		w.Fc.Advance(1000L);
		int sets = w.Sets;
		Run(w, new RgbOutput
		{
			Kind = RgbOutputKind.Off
		});
		List<byte[]> list = w.SetsFrom(sets);
		byte[][] array = list.Where((byte[] p) => Fusion2Packets.SlotIndex(p[1]) >= 0).ToArray();
		t.Check(name + "/off-black-each-mapped-slot", array.Length == d.Layout.AllSlots.Count && array.Select((byte[] p) => Fusion2Packets.SlotIndex(p[1])).SequenceEqual(d.Layout.AllSlots) && array.All((byte[] p) => Fusion2ConfigTable.U32(p, 2) == (uint)(1 << Fusion2Packets.SlotIndex(p[1])) && p[11] == 1 && p[12] == byte.MaxValue && p[14] == 0 && p[15] == 0 && p[16] == 0), Cmds(list));
		t.Check(name + "/off-applies-full-profile-mask", Enumerable.Count(list, (byte[] p) => p[1] == 40) == 1 && list.Any((byte[] p) => p[1] == 40 && Fusion2ConfigTable.U32(p, 2) == d.Layout.FullMask));
		byte[][] direct = list.Where((byte[] p) => (object)d.Layout.DirectById(p[1]) != null).ToArray();
		t.Check(name + "/off-clears-every-direct-header", d.Layout.Headers.All((Fusion2DirectChannel h) => direct.Where((byte[] p) => p[1] == h.DirectId).Sum((byte[] p) => p[4]) == h.StreamLeds * 3) && direct.All((byte[] p) => p.Skip(5).All((byte b) => b == 0)) && list.All((byte[] p) =>
		{
			byte b = p[1];
			bool flag = ((b == 32 || b == 50 || b == 72) ? true : false);
			return !flag;
		}) && !list.Any(IsClear));
		sets = w.Sets;
		Run(w, new RgbOutput
		{
			Kind = RgbOutputKind.Off
		});
		t.Eq(name + "/off-repeated-zero-sends", 0, w.Sets - sets);
	}

	private void Off(RgbTest t)
	{
		World world = Ready(22274);
		GigabyteFusion2UsbDevice dev = world.Dev;
		Run(world, FrameOf(dev, (int _) => Red));
		world.Fc.Advance(1000L);
		int sets = world.Sets;
		Run(world, new RgbOutput
		{
			Kind = RgbOutputKind.Off
		});
		List<byte[]> list = world.SetsFrom(sets);
		t.Hex("v13/device-all-zones-black", P64("CC 20 FF 00 00 00 00 00 00 00 00 01 FF 00 00 00 00 00"), At(list, 0));
		t.Hex("v13/device-apply-full", P64("CC 28 FF 00 00 00"), At(list, 1));
		t.Hex("v13/device-zero-58-first", P64("CC 58 00 00 39"), At(list, 2));
		t.Hex("v13/device-zero-58-last", P64("CC 58 AB 00 09"), At(list, 5));
		t.Hex("v13/device-zero-59-first", P64("CC 59 00 00 39"), At(list, 6));
		t.Check("v13/device-count-and-modes-kept", list.Count == 10 && list.All((byte[] p) =>
		{
			byte b = p[1];
			bool flag = ((b == 50 || b == 72) ? true : false);
			return !flag;
		}) && !list.Any(IsClear), Cmds(list));
		sets = world.Sets;
		Run(world, new RgbOutput
		{
			Kind = RgbOutputKind.Off
		});
		t.Eq("off/already-dark-zero-sends", 0, world.Sets - sets);
		world.Fc.Advance(1000L);
		sets = world.Sets;
		Run(world, FrameOf(dev, (int _) => Blue));
		t.Check("off/turn-on-is-one-frame-no-mode-change", world.SetsFrom(sets).All((byte[] p) => p[1] != 50));
		World world2 = Ready(22289, Tab5711(0, 17, 17, 0), Bytes(V3Hex));
		if (world2.Dev != null)
		{
			Run(world2, FrameOf(world2.Dev, (int _) => Red));
			world2.Fc.Advance(1000L);
			int sets2 = world2.Sets;
			Run(world2, new RgbOutput
			{
				Kind = RgbOutputKind.Off
			});
			List<byte[]> list2 = world2.SetsFrom(sets2);
			t.Check("off/it5711-full-mask-7ff", RgbTest.ToHex(At(list2, 0)) == P64("CC 20 FF 07 00 00 00 00 00 00 00 01 FF") && RgbTest.ToHex(At(list2, 1)) == P64("CC 28 FF 07"), Cmds(list2));
		}
	}

	private void Counts(RgbTest t)
	{
		World world = Ready(22274, Tab(3, 0, 0, 0, 0, 0, 10));
		int sets = world.Sets;
		if (world.Dev != null)
		{
			Run(world, FrameOf(world.Dev, (int _) => Red));
		}
		List<byte[]> list = world.SetsFrom(sets);
		int num = list.FindIndex((byte[] p) => p[1] == 52);
		int num2 = list.FindIndex((byte[] p) => p[1] == 50);
		t.Hex("v5/device-raises-to-60-leds", P64("CC 34 11 00 00"), At(list, (num < 0) ? 999 : num));
		t.Check("v5/device-0x34-right-before-0x32", num >= 0 && num2 == num + 1);
		sets = world.Sets;
		if (world.Dev != null)
		{
			Run(world, FrameOf(world.Dev, (int _) => Blue));
		}
		world.Dev?.Reinit(RgbReinitReason.Takeover);
		if (world.Dev != null)
		{
			Run(world, FrameOf(world.Dev, (int _) => Green));
		}
		t.Check("counts/sent-once-not-on-takeover-again", world.SetsFrom(sets).All((byte[] p) => p[1] != 52));
		world.Dev?.Reinit(RgbReinitReason.Reenumerated);
		sets = world.Sets;
		if (world.Dev != null)
		{
			Run(world, FrameOf(world.Dev, (int _) => Red));
		}
		t.Eq("counts/re-enumerated-rechecks-once", 1, Enumerable.Count(world.SetsFrom(sets), (byte[] p) => p[1] == 52));
		t.Check("counts/equal-to-table-suppressed", CountsSent(Tab(3, 33, 0, 0, 0, 0, 10), 22274).Count == 0);
		t.Check("counts/never-lowered", CountsSent(Tab(3, 34, 0, 0, 0, 0, 10), 22274).Count == 0);
		t.Hex("gv2/example-d-raw-nibbles-preserved", P64("CC 34 17 F5 00"), At(CountsSent(Tab(3, 7, 245, 0, 0, 0, 10), 22274), 0));
		t.Hex("v5/device-it5711-four-headers", P64("CC 34 11 11 00"), At(CountsSent(Tab5711(0, 0, 0, 0), 22289, Bytes(V3Hex)), 0));
		World world2 = Ready(22274, Tab(3, 0, 0, 0, 1, 0, 10));
		if (world2.Dev != null)
		{
			Run(world2, FrameOf(world2.Dev, (int _) => Red));
			Run(world2, HwOf(world2.Dev, (int _) => new RgbHwIntent(HwMode.Breath, Red, 50, 100)));
		}
		t.Check("counts/mcu1-no-0x34-no-0x32", world2.Dev != null && world2.B.FeatureSetLog.All((byte[] p) =>
		{
			byte b = p[1];
			bool flag = ((b == 50 || b == 52) ? true : false);
			return !flag;
		}));
	}

	private List<byte[]> CountsSent(byte[] table, ushort pid, byte[]? block2 = null)
	{
		World world = Ready(pid, table, block2);
		if (world.Dev != null)
		{
			Run(world, FrameOf(world.Dev, (int _) => Red));
		}
		return world.B.FeatureSetLog.Where((byte[] p) => p[1] == 52).ToList();
	}

	private void Refusals(RgbTest t)
	{
		World w = Ready(22274);
		GigabyteFusion2UsbDevice dev = w.Dev;
		Run(w, FrameOf(dev, (int _) => Red));
		int sendCount = w.B.SendCount;
		int count = w.B.FeatureGetLog.Count;
		Rgb8[] array = Enumerable.Repeat(Red, 19).ToArray();
		Fusion2ColorOrder order = Fusion2ColorOrder.Decode(65538u);
		byte[] array2 = Fusion2Packets.Direct(88, 0, array, order);
		array2[4] = 60;
		t.Check("refuse/0x33-calibration-write", R(Fusion2Packets.Command(51, 2, 0, 1, 0)) != TxResult.Ok);
		t.Check("refuse/0x5e-flash-save", R(Fusion2Packets.Command(94, default(byte))) != TxResult.Ok);
		t.Check("refuse/0x47-persist-on", R(Fusion2Packets.Command(71, 1)) != TxResult.Ok);
		t.Check("refuse/0x47-persist-off", R(Fusion2Packets.Command(71, default(byte))) != TxResult.Ok);
		t.Check("gv3/refuse-x2-48-01", R(Fusion2Packets.LampArrayOn()) != TxResult.Ok);
		t.Check("refuse/x1-48-00-unarmed", R(Fusion2Packets.LampArrayOff()) != TxResult.Ok);
		t.Check("refuse/gen2-scan-3c", R(Fusion2Packets.Gen2Scan(0)) != TxResult.Ok);
		t.Check("refuse/gen2-info-3e", R(Fusion2Packets.Gen2Info(0)) != TxResult.Ok);
		t.Check("refuse/gen2-scan-38", R(Fusion2Packets.Gen2Scan(2)) != TxResult.Ok);
		t.Check("refuse/identity-60-after-promote", R(Fusion2Packets.Identity60()) != TxResult.Ok);
		t.Check("refuse/unknown-command-99", R(Fusion2Packets.Command(153)) != TxResult.Ok);
		t.Check("refuse/0x62-not-on-it5702", R(Fusion2Packets.Direct(98, 0, new Rgb8[1] { Red }, order)) != TxResult.Ok);
		t.Check("refuse/slot-0x90-not-on-it5702", R(Fusion2Packets.Static(8, 256u, Red, byte.MaxValue)) != TxResult.Ok);
		t.Check("refuse/v14-wave-type-6", R(Fusion2Packets.Wave(2, 4u, 4)) != TxResult.Ok);
		t.Check("refuse/flash-type-3", R(Fusion2Packets.Effect(0, 1u, 3, byte.MaxValue, 0, Red, 100, 100, 1500, 0, 0, 0, 0, 0)) != TxResult.Ok);
		t.Check("refuse/0x32-bit-04", R(Fusion2Packets.HeaderMode(7)) != TxResult.Ok);
		t.Check("refuse/0x31-beat-on", R(Fusion2Packets.Command(49, 1)) != TxResult.Ok);
		t.Check("refuse/apply-mask-beyond-chip", R(Fusion2Packets.Apply(2047u)) != TxResult.Ok);
		t.Check("refuse/direct-count-over-57", R(array2) != TxResult.Ok);
		t.Check("refuse/direct-past-strip-end", R(Fusion2Packets.Direct(88, 1020, array, order)) != TxResult.Ok);
		byte[] array3 = new byte[64];
		array3[0] = 204;
		t.Check("refuse/feature-get-after-promote", w.P.GetFeature(array3, out var _) != TxResult.Ok);
		t.Check("refuse/output-report", w.P.Send(HidReportKind.Output, Fusion2Packets.BeatOff()) != TxResult.Ok);
		t.Check("refuse/zero-sends", w.B.SendCount == sendCount && w.B.FeatureGetLog.Count == count, "sent " + (w.B.SendCount - sendCount));
		t.Check("refuse/device-still-healthy", w.P.Health == DeviceHealthState.Active);
		Fusion2Layout layout = Fusion2Layout.For(Fusion2Chip.It5702, 0, 0, 0);
		GigabyteFusion2UsbActivePolicy gigabyteFusion2UsbActivePolicy = new GigabyteFusion2UsbActivePolicy(layout, lampArrayFlag: true, 64);
		byte[] array4 = Fusion2Packets.LampArrayOff();
		t.Check("x1-policy/unarmed-refused", !gigabyteFusion2UsbActivePolicy.Allows(HidReportKind.FeatureSet, array4, out HidRateClass rate, out string reason));
		gigabyteFusion2UsbActivePolicy.ArmLampArrayOff();
		t.Check("x1-policy/armed-allows-exactly-once", gigabyteFusion2UsbActivePolicy.Allows(HidReportKind.FeatureSet, array4, out rate, out reason) && !gigabyteFusion2UsbActivePolicy.Allows(HidReportKind.FeatureSet, array4, out rate, out reason));
		GigabyteFusion2UsbActivePolicy gigabyteFusion2UsbActivePolicy2 = new GigabyteFusion2UsbActivePolicy(layout, lampArrayFlag: false, 64);
		gigabyteFusion2UsbActivePolicy2.ArmLampArrayOff();
		t.Check("x1-policy/no-flag-bit1-refused-even-armed", !gigabyteFusion2UsbActivePolicy2.Allows(HidReportKind.FeatureSet, array4, out rate, out reason));
		gigabyteFusion2UsbActivePolicy.ArmLampArrayOff();
		t.Check("x1-policy/x2-refused-even-armed", !gigabyteFusion2UsbActivePolicy.Allows(HidReportKind.FeatureSet, Fusion2Packets.LampArrayOn(), out rate, out reason));
		t.Check("x1-policy/identity-policy-refuses-x1", !new GigabyteFusion2UsbIdentityPolicy(allowCal2: false, 64).Allows(HidReportKind.FeatureSet, array4, out rate, out reason));
		t.Check("save-shape/0x5e-0x33-0x47-flagged", gigabyteFusion2UsbActivePolicy.IsSaveShaped(HidReportKind.FeatureSet, Fusion2Packets.Command(94)) && gigabyteFusion2UsbActivePolicy.IsSaveShaped(HidReportKind.FeatureSet, Fusion2Packets.Command(51)) && gigabyteFusion2UsbActivePolicy.IsSaveShaped(HidReportKind.FeatureSet, Fusion2Packets.Command(71, 1)) && !gigabyteFusion2UsbActivePolicy.IsSaveShaped(HidReportKind.FeatureSet, Fusion2Packets.Apply(255u)));
		TxResult R(byte[] p)
		{
			return w.P.Send(HidReportKind.FeatureSet, p);
		}
	}

	private void Isolation(RgbTest t)
	{
		World world = Ready(22274);
		GigabyteFusion2UsbDevice dev = world.Dev;
		Run(world, FrameOf(dev, (int _) => Red));
		world.B.FailAll = true;
		world.Fc.Advance(1000L);
		Run(world, FrameOf(dev, (int _) => Blue));
		t.Check("iso/failure-disables", world.P.Health == DeviceHealthState.Disabled);
		t.Eq("iso/failure-logged-once", 1, RgbSelftestRunner.Capture.Count("disabled " + world.PortId + ":"));
		int callCount = world.B.CallCount;
		world.Fc.Advance(1000L);
		Run(world, FrameOf(dev, (int _) => Green));
		Run(world, new RgbOutput
		{
			Kind = RgbOutputKind.Off
		});
		t.Check("iso/no-retry-after-failure", world.B.CallCount == callCount);
		t.Eq("iso/still-logged-once", 1, RgbSelftestRunner.Capture.Count("disabled " + world.PortId + ":"));
		World world2 = Make(22274, null, null, RgbPolicy.HoldNoLease, 0, 65417, 204, 64, 1165);
		GigabyteFusion2UsbDevice gigabyteFusion2UsbDevice = Ident(world2);
		t.Check("hold/identity-allowed-without-lease", gigabyteFusion2UsbDevice != null);
		if (gigabyteFusion2UsbDevice != null)
		{
			gigabyteFusion2UsbDevice.Reinit(RgbReinitReason.Takeover);
			int sendCount = world2.B.SendCount;
			gigabyteFusion2UsbDevice.Apply(FrameOf(gigabyteFusion2UsbDevice, (int _) => Red));
			t.Check("hold/apply-outside-burst-held-zero-sends", world2.B.SendCount == sendCount && world2.P.Health == DeviceHealthState.Identified);
			bool flag = world2.P.BeginBurst(7L);
			gigabyteFusion2UsbDevice.Apply(FrameOf(gigabyteFusion2UsbDevice, (int _) => Red));
			world2.P.EndBurst();
			List<byte[]> list = world2.SetsFrom(sendCount);
			t.Check("hold/one-burst-sends-full-takeover", flag && list.Count == 27 && RgbTest.ToHex(At(list, 0)) == P64("CC 48 00"), Cmds(list));
			t.Check("hold/same-revision-no-second-burst", !world2.P.BeginBurst(7L));
			world2.H.SetPolicy(RgbPolicy.HoldGame);
			int sendCount2 = world2.B.SendCount;
			bool flag2 = world2.P.BeginBurst(7L);
			gigabyteFusion2UsbDevice.Apply(HwOf(gigabyteFusion2UsbDevice, (int _) => new RgbHwIntent(HwMode.Cycle, Red, 50, 100)));
			world2.P.EndBurst();
			t.Check("hold/game-policy-one-hw-burst", flag2 && world2.B.SendCount > sendCount2 && !world2.P.BeginBurst(7L));
			int sendCount3 = world2.B.SendCount;
			gigabyteFusion2UsbDevice.Close();
			t.Check("iso/close-sends-nothing", world2.B.SendCount == sendCount3 && world2.B.Disposed);
		}
	}

	private void Sweep(RgbTest t)
	{
		List<byte[]> list = _all.SelectMany((SimHidBackend simHidBackend) => simHidBackend.FeatureSetLog).ToList();
		List<byte[]> source = list.Where((byte[] p) => Fusion2Packets.SlotIndex(p[1]) >= 0).ToList();
		t.Check("sweep/sent-plenty", list.Count > 500, "sent " + list.Count);
		t.Check("sweep/never-0x33-calibration-write", list.All((byte[] p) => p[1] != 51));
		t.Check("sweep/never-0x5e-flash-save", list.All((byte[] p) => p[1] != 94));
		t.Check("sweep/never-0x47-persistence", list.All((byte[] p) => p[1] != 71));
		t.Check("sweep/gv3-never-x2", list.All((byte[] p) => p[1] != 72 || p[2] == 0));
		t.Check("sweep/v15-never-gen2-38-3f", list.All((byte[] p) =>
		{
			byte b2 = p[1];
			return (b2 < 56 || b2 > 63) ? true : false;
		}));
		t.Check("sweep/v14-never-wave-type-6", source.All((byte[] p) => p[11] != 6));
		t.Check("sweep/effect-types-0-1-2-4-only", source.All((byte[] p) =>
		{
			byte b2 = p[11];
			return ((uint)b2 <= 2u || b2 == 4) ? true : false;
		}));
		t.Check("sweep/never-beat-on", list.All((byte[] p) => p[1] != 49 || p[2] == 0));
		t.Check("sweep/all-cc-reports-64-plus", list.All((byte[] p) => p.Length >= 64 && p[0] == 204 && p.Skip(64).All((byte b2) => b2 == 0)));
		HashSet<byte> table = new HashSet<byte>
		{
			40, 49, 50, 52, 72, 88, 89, 96, 97, 98,
			99, 100, 101, 144, 145, 146
		};
		for (byte b = 32; b <= 39; b++)
		{
			table.Add(b);
		}
		t.Check("sweep/only-phase1-commands", list.All((byte[] p) => table.Contains(p[1])), string.Join(" ", from c in (from p in list
				select p[1] into c
				where !table.Contains(c)
				select c).Distinct()
			select c.ToString("X2")));
	}

	private World Make(ushort pid = 22274, byte[]? table = null, byte[]? block2 = null, RgbPolicy policy = RgbPolicy.Animate, int iface = 0, ushort page = 65417, ushort usage = 204, int featLen = 64, ushort vid = 1165)
	{
		World w = new World();
		w.H.SetPolicy(policy);
		w.Table = table ?? Tab(3, 33, 0, 0, 0, 0, 10);
		w.Block2 = block2;
		w.Cand = Cand(pid, iface, page, usage, featLen, vid);
		SimHidBackend b = new SimHidBackend(w.T, w.Cand);
		w.B = b;
		_all.Add(b);
		b.FeatureResponder = (byte[] _) =>
		{
			if (w.Replies.Count > 0)
			{
				return w.Replies.Dequeue();
			}
			object obj;
			if (b.FeatureSetLog.Count <= 0)
			{
				obj = null;
			}
			else
			{
				List<byte[]> featureSetLog = b.FeatureSetLog;
				obj = featureSetLog[featureSetLog.Count - 1];
			}
			byte[] array = (byte[])obj;
			return (array == null) ? null : (array[1] switch
			{
				96 => w.Table, 
				97 => w.Block2, 
				_ => null, 
			});
		};
		w.PortId = "fusion2:" + pid.ToString("x4") + ":sim" + ++_worlds;
		w.P = new HidPort(b, w.F.IdentityPolicy(in w.Cand), w.H, w.C, w.PortId);
		w.Ctx = new RgbDriverContext
		{
			Clock = w.C,
			Host = RgbHostKind.Helper,
			Hold = w.H
		};
		return w;
	}

	private World Ready(ushort pid = 22274, byte[]? table = null, byte[]? block2 = null)
	{
		World world = Make(pid, table, block2, RgbPolicy.Animate, 0, 65417, 204, 64, 1165);
		GigabyteFusion2UsbDevice? gigabyteFusion2UsbDevice = Ident(world);
		if (gigabyteFusion2UsbDevice != null)
		{
			gigabyteFusion2UsbDevice.Reinit(RgbReinitReason.Takeover);
			return world;
		}
		return world;
	}

	private static GigabyteFusion2UsbDevice? Ident(World w, RgbPlatformFacts? facts = null)
	{
		w.Dev = w.F.Identify(w.P, in w.Cand, facts ?? Giga, w.Ctx) as GigabyteFusion2UsbDevice;
		return w.Dev;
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
		}
	}

	private static HidCandidate Cand(ushort pid, int iface = 0, ushort page = 65417, ushort usage = 204, int featLen = 64, ushort vid = 1165)
	{
		return new HidCandidate("\\\\?\\hid#vid_" + vid.ToString("x4") + "&pid_" + pid.ToString("x4") + ((iface >= 0) ? ("&mi_" + iface.ToString("x2")) : "") + "#sim", vid, pid, iface, page, usage, 0, 0, featLen, "{sim}", "");
	}

	private static byte[] Tab(byte flags = 3, byte c8 = 33, byte c9 = 0, byte c10 = 0, byte devNum = 0, byte fwId = 0, byte fwRev = 10, string product = "IT5702-EXAMPLE", uint cal0 = 65538u, uint cal1 = 65538u)
	{
		byte[] array = Bytes("CC 01 00 01 02 00 0A 00 21 00 00 03 49 54 35 37 30 32 2D 45 58 41 4D 50 4C 45 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 02 00 01 00 02 00 01 00 00 01 02 00 78 56 34 12 00 00 00 00");
		array[2] = devNum;
		array[6] = fwRev;
		array[7] = fwId;
		array[8] = c8;
		array[9] = c9;
		array[10] = c10;
		array[11] = flags;
		Array.Clear(array, 12, 28);
		byte[] bytes = Encoding.ASCII.GetBytes(product);
		Array.Copy(bytes, 0, array, 12, Math.Min(bytes.Length, 28));
		W32(array, 44, cal0);
		W32(array, 48, cal1);
		return array;
	}

	private static byte[] Tab5711(byte fwId = 0, byte c8 = 17, byte c9 = 17, byte c10 = 0)
	{
		byte fwId2 = fwId;
		return Tab(3, c8, c9, c10, 0, fwId2, 10, "IT5711-EXAMPLE");
	}

	private static void W32(byte[] b, int at, uint v)
	{
		b[at] = (byte)v;
		b[at + 1] = (byte)(v >> 8);
		b[at + 2] = (byte)(v >> 16);
		b[at + 3] = (byte)(v >> 24);
	}

	private static Rgb8[] ZoneFrame(IRgbDevice d, Func<int, int, Rgb8> color)
	{
		List<Rgb8> list = new List<Rgb8>();
		for (int i = 0; i < d.Zones.Count; i++)
		{
			for (int j = 0; j < d.Zones[i].LedCount; j++)
			{
				list.Add(color(i, j));
			}
		}
		return list.ToArray();
	}

	private static RgbOutput Out(Rgb8[] frame, bool streaming = false)
	{
		return new RgbOutput
		{
			Kind = RgbOutputKind.Frame,
			Frame = frame,
			Streaming = streaming
		};
	}

	private static RgbOutput FrameOf(IRgbDevice d, Func<int, Rgb8> color)
	{
		return Out(Enumerable.Range(0, d.Zones.Sum((RgbZone z) => z.LedCount)).Select(color).ToArray());
	}

	private static RgbOutput HwOf(IRgbDevice d, Func<int, RgbHwIntent> intent)
	{
		return new RgbOutput
		{
			Kind = RgbOutputKind.Hw,
			Hw = Enumerable.Range(0, d.Zones.Count).Select(intent).ToArray()
		};
	}

	private static string ZoneStr(IRgbDevice d)
	{
		return string.Join(" ", d.Zones.Select((RgbZone z) => z.Group.ToString() + "/" + z.Kind.ToString() + "/" + z.Index + "/" + z.LedCount));
	}

	private static bool IsClear(byte[] p)
	{
		if (Fusion2Packets.SlotIndex(p[1]) >= 0)
		{
			return p.Skip(2).All((byte b) => b == 0);
		}
		return false;
	}

	private static string Cmds(IEnumerable<byte[]> s)
	{
		return string.Join(" ", s.Select((byte[] p) => p[1].ToString("X2")));
	}

	private static byte[] At(IReadOnlyList<byte[]> list, int i)
	{
		if (i < 0 || i >= list.Count)
		{
			return Array.Empty<byte>();
		}
		return list[i];
	}

	private static void Seq(RgbTest t, string row, IReadOnlyList<string> heads, IReadOnlyList<byte[]> actual)
	{
		for (int i = 0; i < heads.Count; i++)
		{
			string text = P64(heads[i]);
			string text2 = ((i < actual.Count) ? RgbTest.ToHex(actual[i]) : "(missing)");
			if (text != text2)
			{
				t.Check(row, ok: false, "report " + i + " expected [" + text + "] got [" + text2 + "]");
				return;
			}
		}
		t.Check(row, ok: true);
	}

	private static string P64(string head)
	{
		List<string> list = (from x in head.Split(new char[1] { ' ' }, StringSplitOptions.RemoveEmptyEntries)
			select x.ToUpperInvariant()).ToList();
		while (list.Count < 64)
		{
			list.Add("00");
		}
		return string.Join(" ", list);
	}

	private static string Rep(string token, int n)
	{
		return string.Join(" ", Enumerable.Repeat(token, n));
	}

	private static byte[] Bytes(string hex)
	{
		return (from h in hex.Split(new char[1] { ' ' }, StringSplitOptions.RemoveEmptyEntries)
			select Convert.ToByte(h, 16)).ToArray();
	}

	private static void HeaderLeds(RgbTest t)
	{
		Fusion2Layout fusion2Layout = Fusion2Layout.For(Fusion2Chip.It5702, 0, 0, 0);
		Fusion2Layout fusion2Layout2 = fusion2Layout.WithHeaderLeds((int h, int max) => (h != 0) ? 5000 : 120);
		t.Check("leds/default-60", fusion2Layout.Headers.All((Fusion2DirectChannel h) => h.StreamLeds == 60));
		t.Check("leds/user-120-and-capped-300", fusion2Layout2.Headers[0].StreamLeds == 120 && fusion2Layout2.Headers[1].StreamLeds == 300 && fusion2Layout2.Headers[0].MaxLeds == 1024 && Fusion2Layout.HeaderMax(fusion2Layout2.Headers[0]) == 300 && fusion2Layout2.DirectModeBits == fusion2Layout.DirectModeBits && fusion2Layout2.SingleSlots.SequenceEqual(fusion2Layout.SingleSlots));
		Fusion2Layout fusion2Layout3 = Fusion2Layout.For(Fusion2Chip.It82950, 0, 0, 0).WithHeaderLeds((int h, int max) => max);
		t.Check("leds/it82950-cap-256", fusion2Layout3.Headers.All((Fusion2DirectChannel h) => h.StreamLeds == 256 && Fusion2Layout.HeaderMax(h) == 256));
		t.Check("leds/count-bucket-for-120", Fusion2Packets.CountEnum(120) == 2 && Fusion2Packets.CountEnum(60) == 1 && Fusion2Packets.CountEnum(300) == 3);
	}
}
