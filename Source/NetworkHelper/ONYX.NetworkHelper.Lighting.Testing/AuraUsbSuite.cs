using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using ONYX.NetworkHelper.Lighting.Drivers;
using ONYX.NetworkHelper.Lighting.Host;
using ONYX.NetworkHelper.Lighting.Transports;
using ONYX.Rgb;
using ONYX.Rgb.Testing;

namespace ONYX.NetworkHelper.Lighting.Testing;

public sealed class AuraUsbSuite : IRgbSelftestSuite
{
	private sealed class World
	{
		public RgbTrace T = new RgbTrace();

		public FakeClock C = new FakeClock(1000000L);

		public HoldGate H = new HoldGate();

		public HidCandidate Cand;

		public SimHidBackend B;

		public HidPort P;

		public RgbDriverContext Ctx;

		public byte[]? Fw;

		public byte[]? Cfg;

		public long Rev;
	}

	private sealed class DarkCoreBackend : IHidBackend, IDisposable
	{
		private readonly SimHidBackend _identityAndColours;

		private readonly int _pendingSelector;

		internal readonly FakeHidIo Io = new FakeHidIo();

		internal readonly HidTransferCore Core;

		public HidCandidate Info => _identityAndColours.Info;

		internal DarkCoreBackend(SimHidBackend sim, int pendingSelector)
		{
			_identityAndColours = sim;
			_pendingSelector = pendingSelector;
			Core = new HidTransferCore(Io, 65, 65, 0, "dark:offline-pending");
		}

		public bool Write(ReadOnlySpan<byte> report)
		{
			if (report[1] != 56)
			{
				return _identityAndColours.Write(report);
			}
			if (report[2] == _pendingSelector)
			{
				Io.Starts.Enqueue(HidIoStart.Pending);
				Io.Waits.Enqueue(item: false);
				Io.Waits.Enqueue(item: false);
			}
			return Core.Write(report);
		}

		public bool SetFeature(ReadOnlySpan<byte> report)
		{
			throw new InvalidOperationException("unexpected feature write");
		}

		public int GetFeature(Span<byte> buffer)
		{
			throw new InvalidOperationException("unexpected feature read");
		}

		public int Read(Span<byte> buffer, int timeoutMs)
		{
			return _identityAndColours.Read(buffer, timeoutMs);
		}

		public void Dispose()
		{
			Core.Dispose();
			_identityAndColours.Dispose();
		}
	}

	private const string AsusMfr = "ASUSTeK COMPUTER INC.";

	private const string OwnerBoard = "ROG STRIX Z890-F GAMING WIFI";

	private const string PlainFw = "AULA3-6K75-0207";

	private static readonly RgbPlatformFacts OwnerFacts = new RgbPlatformFacts(SimSmbios.Build("ASUSTeK COMPUTER INC.", "ROG STRIX Z890-F GAMING WIFI"));

	private static readonly Rgb8 Red = new Rgb8(byte.MaxValue, 0, 0);

	private static readonly Rgb8 Green = new Rgb8(0, byte.MaxValue, 0);

	private static readonly Rgb8 Blue = new Rgb8(0, 0, byte.MaxValue);

	private static readonly Rgb8 White = new Rgb8(byte.MaxValue, byte.MaxValue, byte.MaxValue);

	private readonly List<SimHidBackend> _all = new List<SimHidBackend>();

	private const string V1Reply = "EC 02 41 55 4C 41 33 2D 41 52 33 32 2D 30 32 30 37 20";

	private const string RefreshBoard = "TUF GAMING Z590-PLUS WIFI";

	private const string RefreshFw = "AULA3-AR32-0207";

	private const string RefreshTable = "1E9F02010000783C00010000783C0000000000000000000000000004060201F400000000000000000000000000000000000000000000000000000000";

	public string Name => "aura-usb";

	public int Order => 30;

	public RgbHostKind Host => RgbHostKind.Helper;

	public void Run(RgbTest t)
	{
		Facts(t);
		Collections(t);
		IdentityPolicyRows(t);
		V1(t);
		V2(t);
		V3(t);
		B560maField(t);
		TufZ590Field(t);
		BoundedDirectRefresh(t);
		TufOnboardWaveField(t);
		V4(t);
		V5V6(t);
		V7V8(t);
		V9V10V11(t);
		V12V13(t);
		V14(t);
		Gv4(t);
		NegativeIdentity(t);
		Diff(t);
		Hold(t);
		Isolation(t);
		ActivePolicy(t);
		GenA(t);
		Diagnostics(t);
		ProtocolEvidence(t);
		PartialHardwareReturn(t);
		ExceptionCacheReturn(t);
		FirmwareSaveRefused(t);
		DarkActivation(t);
		t.Check("v13/never-emitted-anywhere", _all.All((SimHidBackend b) => b.OutputLog.All((byte[] p) => p.Length < 2 || p[1] != 82)), "an EC 52 packet reached a backend");
	}

	private static void Facts(RgbTest t)
	{
		AsusAuraUsbFamily fam = new AsusAuraUsbFamily();
		ushort[] source = new ushort[9] { 6247, 6258, 6307, 6309, 6387, 6457, 6575, 6822, 7149 };
		t.Check("ids/nine-pids", AsusAuraUsbIds.AllowedPids.Count == 9 && source.All((ushort p) => fam.MatchesIds(2821, p)));
		string actual = string.Join(",", source.Select((ushort p) => (!AsusAuraUsbIds.TryGen(2821, p, out var gen)) ? "-" : gen.ToString()));
		t.Eq("ids/generations", "A,A,A,A,B,B,B,B,B", actual);
		t.Check("ids/excluded-never", AsusAuraUsbIds.ExcludedPids.Length == 3 && AsusAuraUsbIds.ExcludedPids.All((ushort p) => !fam.MatchesIds(2821, p)));
		t.Check("ids/wrong-vid", !fam.MatchesIds(1165, 6822) && !fam.MatchesIds(5218, 6575));
		t.Check("ids/unknown-pid", !fam.MatchesIds(2821, 6823) && !fam.MatchesIds(2821, 0));
		t.Eq("ids/family", RgbFamily.AuraUsb, fam.Family);
		IReadOnlyList<AuraUsbOverride> overrides = AsusAuraUsbIds.Overrides;
		t.Check("overrides/six-facts", overrides.Count == 6 && overrides.All((AuraUsbOverride o) => o.FixedLeds == o.Onboard + o.Rgb12v), "count " + overrides.Count);
		t.Eq("overrides/fixed-lengths", "4,3,6,8,5,4", string.Join(",", overrides.Select((AuraUsbOverride o) => o.FixedLeds)));
		t.Eq("overrides/firmware-first", "True,True,True,False,False,False", string.Join(",", overrides.Select((AuraUsbOverride o) => o.IsFirmwareKey)));
		t.Check("registry/registered-by-reflection", RgbFamilyRegistry.Hid.Any((IHidFamily h) => h is AsusAuraUsbFamily));
	}

	private static HidCandidate Cand(ushort pid, ushort page = 65394, ushort usage = 161, int iface = 2, int inLen = 65, int outLen = 65)
	{
		string text = ((iface < 0) ? "" : ("&mi_" + iface.ToString("x2")));
		return new HidCandidate("\\\\?\\hid#vid_0b05&pid_" + pid.ToString("x4") + text + "#sim&" + page.ToString("x4"), 2821, pid, iface, page, usage, inLen, outLen, 0, "{aura-sim}", "");
	}

	private static void Collections(RgbTest t)
	{
		AsusAuraUsbFamily asusAuraUsbFamily = new AsusAuraUsbFamily();
		t.Check("coll/primary-ff72-a1", asusAuraUsbFamily.AcceptsCollection(Cand(6575, 65394, 161)));
		t.Check("coll/primary-any-interface", asusAuraUsbFamily.AcceptsCollection(Cand(6822, 65394, 161, 0)));
		t.Check("coll/fallback-vendor-mi02", asusAuraUsbFamily.AcceptsCollection(Cand(6822, 65280, 1)));
		t.Check("coll/fallback-vendor-noncomposite", asusAuraUsbFamily.AcceptsCollection(Cand(6247, 65281, 1, -1)));
		t.Check("coll/fallback-mi00-refused", !asusAuraUsbFamily.AcceptsCollection(Cand(6822, 65280, 1, 0)));
		t.Check("coll/non-vendor-page-refused", !asusAuraUsbFamily.AcceptsCollection(Cand(6822, 1, 6)));
		t.Check("coll/caps-64-refused", !asusAuraUsbFamily.AcceptsCollection(Cand(6822, 65394, 161, 2, 65, 64)) && !asusAuraUsbFamily.AcceptsCollection(Cand(6822, 65394, 161, 2, 64)));
		t.Check("coll/caps-1025-refused", !asusAuraUsbFamily.AcceptsCollection(Cand(6822, 65394, 161, 2, 65, 1025)));
		t.Check("coll/caps-1024-ok", asusAuraUsbFamily.AcceptsCollection(Cand(6822, 65394, 161, 2, 1024, 1024)));
		HidCandidate c = Cand(6281, 65394, 161);
		t.Check("coll/excluded-pid-refused", !asusAuraUsbFamily.AcceptsCollection(in c) && !asusAuraUsbFamily.AcceptsCollection(Cand(6318, 65394, 161)));
		HidCandidate hidCandidate = Cand(6575, 65394, 161);
		HidCandidate hidCandidate2 = Cand(6575, 65280, 2);
		t.Check("coll/select-prefers-primary", AsusAuraUsbFamily.SelectCollection(new HidCandidate[2] { hidCandidate2, hidCandidate }, out HidCandidate chosen, out string rule) && chosen == hidCandidate && rule == "primary", "rule " + rule);
		HidCandidate hidCandidate3 = Cand(6247, 65280, 1);
		HidCandidate hidCandidate4 = Cand(6247, 65281, 1);
		t.Check("coll/select-two-fallbacks-none", !AsusAuraUsbFamily.SelectCollection(new HidCandidate[2] { hidCandidate3, hidCandidate4 }, out c, out string rule2) && rule2 == "ambiguous_fallback", "rule " + rule2);
		t.Check("coll/select-two-primaries-none", !AsusAuraUsbFamily.SelectCollection(new HidCandidate[2]
		{
			hidCandidate,
			Cand(6575, 65394, 161, 3)
		}, out c, out string rule3) && rule3 == "ambiguous_primary");
		t.Check("coll/select-single-fallback", AsusAuraUsbFamily.SelectCollection(new HidCandidate[2]
		{
			hidCandidate3,
			Cand(6247, 1, 6)
		}, out HidCandidate chosen2, out string rule4) && chosen2 == hidCandidate3 && rule4 == "fallback-mi02", "rule " + rule4);
		t.Check("coll/select-nothing", !AsusAuraUsbFamily.SelectCollection(Array.Empty<HidCandidate>(), out c, out string _));
	}

	private static void IdentityPolicyRows(RgbTest t)
	{
		HidReportPolicy pol = new AsusAuraUsbFamily().IdentityPolicy(Cand(6822, 65394, 161));
		t.Check("idpol/allows-82-and-b0", A(Bytes("EC 82", 65)) && A(Bytes("EC B0", 65)));
		t.Check("idpol/refuses-lighting", !A(Bytes("EC 35 00 00 00 FF", 65)) && !A(Bytes("EC 40 84 00 01 FF", 65)) && !A(Bytes("EC 3B 00 00 FF", 65)) && !A(Bytes("EC 3F 55", 65)) && !A(Bytes("EC 52 53 00 01", 65)));
		t.Check("idpol/refuses-nonzero-tail", !A(Bytes("EC 82 01", 65)) && !A(Bytes("EC B0 00 00 00 00 00 00 00 01", 65)));
		t.Check("idpol/refuses-wrong-length", !A(Bytes("EC 82", 64)) && !A(Bytes("EC 82", 66)));
		t.Check("idpol/refuses-feature", !pol.Allows(HidReportKind.FeatureSet, Bytes("EC 82", 65), out HidRateClass rate, out string reason) && !pol.Allows(HidReportKind.FeatureGet, Bytes("EC", 65), out rate, out reason));
		t.Check("idpol/input-read-allowed", pol.Allows(HidReportKind.InputRead, ReadOnlySpan<byte>.Empty, out HidRateClass rate2, out reason) && rate2 == HidRateClass.Identity);
		bool A(byte[] r)
		{
			HidRateClass rate3;
			string reason2;
			return pol.Allows(HidReportKind.Output, r, out rate3, out reason2);
		}
	}

	private void V1(RgbTest t)
	{
		t.Check("v1/firmware-trimmed", AsusAuraUsbConfig.TryParseFirmware(Bytes("EC 02 41 55 4C 41 33 2D 41 52 33 32 2D 30 32 30 37 20", 65), out string firmware) && firmware == "AULA3-AR32-0207", "fw '" + firmware + "'");
		t.Check("v1/nul-padding-ok", AsusAuraUsbConfig.TryParseFirmware(Bytes("EC 02 41 42 00 00 20", 65), out string firmware2) && firmware2 == "AB");
		t.Check("v1/non-printable-malformed", !AsusAuraUsbConfig.TryParseFirmware(Bytes("EC 02 41 01 42", 65), out string firmware3));
		t.Check("v1/text-after-padding-malformed", !AsusAuraUsbConfig.TryParseFirmware(Bytes("EC 02 41 00 42", 65), out firmware3));
		t.Check("v1/wrong-code-not-firmware", !AsusAuraUsbConfig.TryParseFirmware(Bytes("EC 30 41 42", 65), out firmware3));
		World world = Make(6822, Bytes("EC 02 41 55 4C 41 33 2D 41 52 33 32 2D 30 32 30 37 20", 65), CfgReply(1, 8, 2));
		AsusAuraUsbDevice asusAuraUsbDevice = Identify(world);
		t.Check("v1/device-identified", asusAuraUsbDevice != null);
		t.Hex("v1/request-bytes", Pad("EC 82"), world.B.OutputLog[0]);
		t.Check("v1/field-line-firmware", asusAuraUsbDevice != null && asusAuraUsbDevice.FieldLine.Contains("fw='AULA3-AR32-0207'", StringComparison.Ordinal) && asusAuraUsbDevice.FieldLine.Contains("pid=1AA6", StringComparison.Ordinal), asusAuraUsbDevice?.FieldLine ?? "");
		World world2 = Make(6822, CfgReply(1, 8, 2), CfgReply(1, 8, 2));
		t.Check("v1/negative-ec30-for-82-rejected", Identify(world2) == null && world2.B.SendCount == 1 && !world2.P.Promoted, "sends " + world2.B.SendCount);
	}

	private static byte[] V2ReplyBytes()
	{
		byte[] array = Bytes("EC 30 00 00 1E 9F 01 01 00 00 78 3C", 65);
		array[31] = 8;
		array[32] = 9;
		array[33] = 2;
		return array;
	}

	private void V2(RgbTest t)
	{
		World world = Make(6822, FwReply("AULA3-6K75-0207"), V2ReplyBytes());
		AsusAuraUsbDevice asusAuraUsbDevice = Identify(world);
		t.Hex("v2/request-bytes", Pad("EC B0"), (world.B.OutputLog.Count > 1) ? world.B.OutputLog[1] : Array.Empty<byte>());
		t.Eq("v2/genb-counts", "onboard 6 12v 2 fixed 8 argb 1", asusAuraUsbDevice?.Layout.Counts());
		t.Eq("v2/genb-zones", "Mb:MbStrip:0:6,Argb:Rgb12vHeader:0:1,Argb:Rgb12vHeader:1:1,Argb:ArgbHeader:0:60", Zones(asusAuraUsbDevice));
		t.Check("v2/raw-table-logged", asusAuraUsbDevice?.FieldLine.Contains("table=" + Convert.ToHexString(V2ReplyBytes(), 4, 60), StringComparison.Ordinal) ?? false, asusAuraUsbDevice?.FieldLine ?? "");
		if (asusAuraUsbDevice == null)
		{
			return;
		}
		List<byte[]> list = Apply(world, asusAuraUsbDevice, FrameOut(world, Solid(asusAuraUsbDevice, Red)));
		t.Hex("v2/genb-entry-effch0", Pad("EC 35 00 00 00 FF"), At(list, 0));
		t.Hex("v2/genb-entry-effch1", Pad("EC 35 01 00 00 FF"), At(list, 1));
		t.Check("v2/genb-entry-only-two", Enumerable.Count(list, (byte[] x) => x[1] == 53) == 2);
		World w = Make(6247, FwReply("AULA3-6K75-0207"), V2ReplyBytes());
		AsusAuraUsbDevice asusAuraUsbDevice2 = Identify(w);
		t.Eq("v2/gena-header-count-2", "argb 2", asusAuraUsbDevice2?.Layout.Counts());
		t.Check("v2/gena-log-line", RgbSelftestRunner.Capture.Count("table reports 1 ARGB header, using 2") == 1, string.Join(" | ", RgbSelftestRunner.Capture.Lines));
		t.Eq("v2/gena-zones-argb-only", "Argb:ArgbHeader:0:60,Argb:ArgbHeader:1:60", Zones(asusAuraUsbDevice2));
		if (asusAuraUsbDevice2 != null)
		{
			List<byte[]> list2 = Apply(w, asusAuraUsbDevice2, FrameOut(w, Solid(asusAuraUsbDevice2, Red)));
			t.Hex("v2/gena-entry-ch0", Pad("EC 3B 00 00 FF"), At(list2, 0));
			t.Hex("v2/gena-entry-ch1", Pad("EC 3B 01 00 FF"), At(list2, 1));
			t.Check("v2/gena-frames-dirch-0-1-only", list2.Skip(2).All((byte[] x) => x[1] == 64 && (x[2] & 0x7F) <= 1) && list2.Count == 8, "packets " + list2.Count);
		}
	}

	private static byte[] Tab(int argb, int total, int rgb)
	{
		byte[] array = new byte[60];
		array[2] = (byte)argb;
		array[27] = (byte)total;
		array[29] = (byte)rgb;
		return array;
	}

	private static string Counts(AuraUsbParse p)
	{
		if (!p.Ok || (object)p.Layout == null)
		{
			return "fail:" + p.Reason;
		}
		return p.Layout.Counts();
	}

	private static void V3(RgbTest t)
	{
		AuraUsbGen gen = AuraUsbGen.B;
		AuraUsbGen gen2 = AuraUsbGen.A;
		t.Eq("v3a/quirk-12v-3-is-1", "onboard 4 12v 1 fixed 5 argb 2", Counts(AsusAuraUsbConfig.Parse(gen, Tab(2, 5, 3), "AULA3-6K75-0207", "ROG STRIX Z890-F GAMING WIFI")));
		t.Eq("v3b/guard-total-lt-12v", "onboard 1 12v 0 fixed 1 argb 0", Counts(AsusAuraUsbConfig.Parse(gen, Tab(0, 1, 2), "AULA3-6K75-0207", "ROG STRIX Z890-F GAMING WIFI")));
		t.Eq("v3c/argb-4-is-four-headers", "onboard 0 12v 0 fixed 0 argb 4", Counts(AsusAuraUsbConfig.Parse(gen, Tab(4, 0, 0), "AULA3-6K75-0207", "ROG STRIX Z890-F GAMING WIFI")));
		AuraUsbParse auraUsbParse = AsusAuraUsbConfig.Parse(gen, Tab(0, 0, 0), "AULA3-AR32-0207", "ROG STRIX Z890-F GAMING WIFI");
		t.Check("v3d/firmware-override", Counts(auraUsbParse) == "onboard 3 12v 1 fixed 4 argb 3" && auraUsbParse.OverrideKey == "firmware:AULA3-AR32-0207", Counts(auraUsbParse) + " " + auraUsbParse.OverrideKey);
		t.Check("v3e/argb-10-fails-both-gens", Counts(AsusAuraUsbConfig.Parse(gen, Tab(10, 0, 0), "AULA3-6K75-0207", "")) == "fail:argb_limit" && Counts(AsusAuraUsbConfig.Parse(gen2, Tab(10, 0, 0), "AULA3-6K75-0207", "")) == "fail:argb_limit");
		t.Eq("v3f/quirk-then-guard-no-change", "onboard 1 12v 1 fixed 2 argb 1", Counts(AsusAuraUsbConfig.Parse(gen, Tab(1, 2, 3), "AULA3-6K75-0207", "ROG STRIX Z890-F GAMING WIFI")));
		t.Eq("v3g/quirk-then-guard-resets", "onboard 0 12v 0 fixed 0 argb 0", Counts(AsusAuraUsbConfig.Parse(gen, Tab(0, 0, 3), "AULA3-6K75-0207", "ROG STRIX Z890-F GAMING WIFI")));
		t.Check("v3h/argb-5-genb-fails-gena-ok", Counts(AsusAuraUsbConfig.Parse(gen, Tab(5, 0, 0), "AULA3-6K75-0207", "")) == "fail:argb_limit" && Counts(AsusAuraUsbConfig.Parse(gen2, Tab(5, 0, 0), "AULA3-6K75-0207", "")) == "argb 5");
		AuraUsbParse auraUsbParse2 = AsusAuraUsbConfig.Parse(gen2, Tab(0, 0, 0), "AULA3-6K75-0207", "");
		t.Check("v3i/gena-zero-becomes-2", Counts(auraUsbParse2) == "argb 2" && auraUsbParse2.Note == "table reports 0 ARGB headers, using 2", Counts(auraUsbParse2) + " " + auraUsbParse2.Note);
		AuraUsbParse auraUsbParse3 = AsusAuraUsbConfig.Parse(gen, Tab(4, 5, 3), "AULA3-AR32-0207", "ROG STRIX Z890-F GAMING WIFI");
		t.Check("v3j/override-precedence", Counts(auraUsbParse3) == "onboard 3 12v 1 fixed 4 argb 3", Counts(auraUsbParse3));
		t.Eq("v3j/parsed-counts-logged", "onboard 4 12v 1 argb 4", auraUsbParse3.ParsedCounts);
		t.Check("v3j/raw-table-and-key", auraUsbParse3.RawTableHex == Convert.ToHexString(Tab(4, 5, 3)) && auraUsbParse3.OverrideKey == "firmware:AULA3-AR32-0207");
		t.Eq("v3k/board-trailing-space-and-asus-prefix", "Asus ROG MAXIMUS Z690 EXTREME GLACIAL", AsusAuraUsbConfig.FindOverride(null, "ROG MAXIMUS Z690 EXTREME GLACIAL ")?.Key);
		t.Eq("v3k/board-case-insensitive", "PRIME Z790-A Wifi", AsusAuraUsbConfig.FindOverride("", "PRIME Z790-A WIFI")?.Key);
		t.Check("v3k/board-longer-name-no-match", (object)AsusAuraUsbConfig.FindOverride("", "PRIME Z790-A WIFI II") == null);
		t.Eq("v3k/board-asus-prefix-on-product", "PRIME Z790-A Wifi", AsusAuraUsbConfig.FindOverride(null, "ASUS PRIME Z790-A WIFI")?.Key);
		t.Eq("v3k/firmware-case-and-padding", "AULA3-AR32-0213", AsusAuraUsbConfig.FindOverride(" aula3-ar32-0213 \0", null)?.Key);
		t.Eq("v3k/firmware-before-board", "AULA3-AR32-0218", AsusAuraUsbConfig.FindOverride("AULA3-AR32-0218", "TUF GAMING X570-PRO (WI-FI)")?.Key);
		t.Check("v3k/disabled-source-keys-absent", (object)AsusAuraUsbConfig.FindOverride("AULA3-AR42-0207", null) == null && (object)AsusAuraUsbConfig.FindOverride("AULA3-AR32-0214", null) == null && (object)AsusAuraUsbConfig.FindOverride("AULA3-6K75-0206", null) == null);
		AuraUsbParse auraUsbParse4 = AsusAuraUsbConfig.Parse(gen, Tab(2, 5, 3), "AULA3-6K75-0207", "TUF GAMING X570-PRO (WI-FI)");
		t.Check("v3k/board-override-skips-quirk", Counts(auraUsbParse4) == "onboard 3 12v 2 fixed 5 argb 1" && auraUsbParse4.OverrideKey == "board:TUF GAMING X570-PRO (WI-FI)", Counts(auraUsbParse4));
		t.Eq("limits/fixed-61-fails", "fail:fixed_limit", Counts(AsusAuraUsbConfig.Parse(gen, Tab(0, 61, 0), "AULA3-6K75-0207", "")));
		t.Eq("limits/12v-9-fails", "fail:rgb12v_limit", Counts(AsusAuraUsbConfig.Parse(gen, Tab(0, 20, 9), "AULA3-6K75-0207", "")));
		t.Eq("limits/table-short-fails", "fail:table_short", Counts(AsusAuraUsbConfig.Parse(gen, new byte[10], "AULA3-6K75-0207", "")));
		t.Eq("limits/max-accepted", "onboard 52 12v 8 fixed 60 argb 4", Counts(AsusAuraUsbConfig.Parse(gen, Tab(4, 60, 8), "AULA3-6K75-0207", "")));
	}

	private void V4(RgbTest t)
	{
		World w = Make(6822, FwReply("AULA3-6K75-0207"), CfgReply(3, 4, 1));
		AsusAuraUsbDevice asusAuraUsbDevice = Identify(w);
		if (asusAuraUsbDevice == null)
		{
			t.Check("v4/identified", ok: false);
			return;
		}
		List<byte[]> list = Apply(w, asusAuraUsbDevice, FrameOut(w, Solid(asusAuraUsbDevice, Red)));
		for (int i = 0; i < 4; i++)
		{
			t.Hex("v4/entry-effch" + i, Pad("EC 35 0" + i + " 00 00 FF"), At(list, i));
		}
		t.Check("v4/exactly-four-entries", Enumerable.Count(list, (byte[] x) => x[1] == 53) == 4 && list.Count == 14, "packets " + list.Count);
		World w2 = Make(6822, FwReply("AULA3-6K75-0207"), CfgReply(2, 0, 0));
		AsusAuraUsbDevice asusAuraUsbDevice2 = Identify(w2);
		t.Eq("v4b/zones-no-fixed", "Argb:ArgbHeader:0:60,Argb:ArgbHeader:1:60", Zones(asusAuraUsbDevice2));
		if (asusAuraUsbDevice2 == null)
		{
			return;
		}
		List<byte[]> list2 = Apply(w2, asusAuraUsbDevice2, FrameOut(w2, Solid(asusAuraUsbDevice2, Red)));
		t.Hex("v4b/entry-effch0", Pad("EC 35 00 00 00 FF"), At(list2, 0));
		t.Hex("v4b/entry-effch1", Pad("EC 35 01 00 00 FF"), At(list2, 1));
		t.Hex("v4b/entry-effch2", Pad("EC 35 02 00 00 FF"), At(list2, 2));
		t.Check("v4b/frames-dirch-0-1-nothing-to-04", list2.Count == 9 && list2.Skip(3).All((byte[] x) =>
		{
			bool flag = x[1] == 64;
			if (flag)
			{
				int num = x[2] & 0x7F;
				bool flag2 = (uint)num <= 1u;
				flag = flag2;
			}
			return flag;
		}), "packets " + list2.Count);
	}

	private void V5V6(RgbTest t)
	{
		World w = Make(6822, FwReply("AULA3-6K75-0207"), CfgReply(0, 4, 1));
		AsusAuraUsbDevice asusAuraUsbDevice = Identify(w);
		t.Eq("v5/zones", "Mb:MbStrip:0:3,Argb:Rgb12vHeader:0:1", Zones(asusAuraUsbDevice));
		if (asusAuraUsbDevice != null)
		{
			List<byte[]> list = Apply(w, asusAuraUsbDevice, FrameOut(w, new Rgb8[4] { Red, Green, Blue, White }));
			t.Hex("v5/entry", Pad("EC 35 00 00 00 FF"), At(list, 0));
			t.Hex("v5/fixed-frame", Pad("EC 40 84 00 04 FF 00 00 00 FF 00 00 00 FF FF FF FF"), At(list, 1));
			t.Eq("v5/two-packets", 2, list.Count);
		}
		Rgb8 rgb = new Rgb8(16, 32, 48);
		List<byte[]> list2 = AsusAuraUsbPackets.DirectChunks(0, Enumerable.Repeat(rgb, 25).ToArray(), 65);
		t.Eq("v6/two-packets", 2, list2.Count);
		t.Hex("v6/packet1", Pad("EC 40 00 00 14" + Rep(" 10 20 30", 20)), At(list2, 0));
		t.Hex("v6/packet2", Pad("EC 40 80 14 05" + Rep(" 10 20 30", 5)), At(list2, 1));
		List<byte[]> source = AsusAuraUsbPackets.DirectChunks(2, Enumerable.Repeat(rgb, 120).ToArray(), 65);
		t.Eq("v6/header2-120-starts", "00 14 28 3C 50 64", string.Join(" ", source.Select((byte[] x) => x[3].ToString("X2"))));
		t.Eq("v6/header2-120-flags", "02 02 02 02 02 82", string.Join(" ", source.Select((byte[] x) => x[2].ToString("X2"))));
		t.Check("v6/header2-120-counts", source.All((byte[] x) => x[4] == 20 && x.Length == 65));
		List<byte[]> list3 = AsusAuraUsbPackets.DirectChunks(1, new Rgb8[1] { rgb }, 128);
		t.Check("v6/caps-length-buffer", list3.Count == 1 && list3[0].Length == 128 && list3[0].Skip(8).All((byte x) => x == 0));
	}

	private void V7V8(RgbTest t)
	{
		World w = Make(6822, FwReply("AULA3-6K75-0207"), CfgReply(0, 4, 1));
		AsusAuraUsbDevice asusAuraUsbDevice = Identify(w);
		if (asusAuraUsbDevice != null)
		{
			List<byte[]> list = Apply(w, asusAuraUsbDevice, HwOut(w, Hw(HwMode.Static, Red), Hw(HwMode.Static, Red)));
			t.Hex("v7/effect-static", Pad("EC 35 00 00 00 01"), At(list, 0));
			t.Hex("v7/effect-colour", Pad("EC 36 00 0F 00 FF 00 00 FF 00 00 FF 00 00 FF 00 00"), At(list, 1));
			t.Eq("v7/two-packets", 2, list.Count);
		}
		World w2 = Make(6822, FwReply("AULA3-6K75-0207"), CfgReply(2, 4, 1));
		AsusAuraUsbDevice asusAuraUsbDevice2 = Identify(w2);
		if (asusAuraUsbDevice2 != null)
		{
			RgbHwIntent rgbHwIntent = Hw(HwMode.Off, Red);
			List<byte[]> list2 = Apply(w2, asusAuraUsbDevice2, HwOut(w2, rgbHwIntent, rgbHwIntent, rgbHwIntent, Hw(HwMode.Breath, Blue)));
			t.Hex("v8/fixed-hw-off", Pad("EC 35 00 00 00 00"), At(list2, 0));
			t.Hex("v8/header0-hw-off", Pad("EC 35 01 00 00 00"), At(list2, 1));
			t.Hex("v8/header1-breath", Pad("EC 35 02 00 00 02"), At(list2, 2));
			t.Hex("v8/header1-colour-slot5", Pad("EC 36 00 20 00" + Rep(" 00", 15) + " 00 00 FF"), At(list2, 3));
			t.Eq("v8/four-packets", 4, list2.Count);
		}
	}

	private void V9V10V11(RgbTest t)
	{
		Rgb8 rgb = new Rgb8(byte.MaxValue, 128, 64);
		t.Eq("v9/scale-50", new Rgb8(128, 64, 32), AsusAuraUsbPackets.Scale(rgb, 50));
		t.Eq("v9/scale-0", Rgb8.Black, AsusAuraUsbPackets.Scale(rgb, 0));
		t.Eq("v9/scale-100", rgb, AsusAuraUsbPackets.Scale(rgb, 100));
		World w = Make(6822, FwReply("AULA3-6K75-0207"), CfgReply(0, 3, 0));
		AsusAuraUsbDevice asusAuraUsbDevice = Identify(w);
		if (asusAuraUsbDevice != null)
		{
			Rgb8 rgb2 = AsusAuraUsbPackets.Scale(rgb, 50);
			List<byte[]> list = Apply(w, asusAuraUsbDevice, FrameOut(w, new Rgb8[3] { rgb2, rgb2, rgb2 }));
			t.Hex("v9/direct-fixed-3", Pad("EC 40 84 00 03 80 40 20 80 40 20 80 40 20"), At(list, 1));
		}
		World world = Make(6822, FwReply("AULA3-6K75-0207"), CfgReply(1, 4, 1));
		AsusAuraUsbDevice asusAuraUsbDevice2 = Identify(world);
		if (asusAuraUsbDevice2 != null)
		{
			Apply(world, asusAuraUsbDevice2, FrameOut(world, Solid(asusAuraUsbDevice2, White)));
			List<byte[]> list2 = Apply(world, asusAuraUsbDevice2, new RgbOutput
			{
				Kind = RgbOutputKind.Off,
				Revision = ++world.Rev
			});
			t.Hex("v10/off-fixed", Pad("EC 40 84 00 04"), At(list2, 0));
			t.Hex("v10/off-header0-p1", Pad("EC 40 00 00 14"), At(list2, 1));
			t.Hex("v10/off-header0-p2", Pad("EC 40 00 14 14"), At(list2, 2));
			t.Hex("v10/off-header0-p3", Pad("EC 40 80 28 14"), At(list2, 3));
			t.Check("v10/off-no-mode-change", list2.Count == 4 && list2.All((byte[] x) => x[1] == 64), "packets " + list2.Count);
			t.Eq("v10/off-twice-silent", 0, Apply(world, asusAuraUsbDevice2, new RgbOutput
			{
				Kind = RgbOutputKind.Off,
				Revision = ++world.Rev
			}).Count);
		}
		t.Hex("v10/hw-off-genb", Pad("EC 35 01 00 00 00"), AsusAuraUsbPackets.Effect(1, 0, shutdown: false, 65));
		t.Hex("v10/hw-off-gena", Pad("EC 3B 01 00 00"), AsusAuraUsbPackets.EffectArgb(1, 0, Rgb8.Black, 65));
		World w2 = Make(6822, FwReply("AULA3-6K75-0207"), CfgReply(0, 4, 1));
		AsusAuraUsbDevice asusAuraUsbDevice3 = Identify(w2);
		if (asusAuraUsbDevice3 != null)
		{
			List<byte[]> list3 = Apply(w2, asusAuraUsbDevice3, HwOut(w2, Hw(HwMode.Rainbow, Red), Hw(HwMode.Rainbow, Red)));
			t.Hex("v11/rainbow", Pad("EC 35 00 00 00 05"), At(list3, 0));
			t.Eq("v11/rainbow-no-colour-packet", 1, list3.Count);
			List<byte[]> list4 = Apply(w2, asusAuraUsbDevice3, HwOut(w2, Hw(HwMode.Cycle, Red), Hw(HwMode.Cycle, Red)));
			t.Hex("v11/cycle", Pad("EC 35 00 00 00 04"), At(list4, 0));
			t.Eq("v11/cycle-one-packet", 1, list4.Count);
		}
	}

	private void V12V13(RgbTest t)
	{
		byte[] array = AsusAuraUsbPackets.Effect(0, 1, shutdown: true, 65);
		t.Hex("v12/shutdown-effect-bytes", Pad("EC 35 00 00 01 01"), array);
		bool ok = AsusAuraUsbPackets.TryEffectColour(0, new Rgb8[4] { White, White, White, White }, shutdown: true, 65, out byte[] packet);
		t.Check("v12/shutdown-colour-built", ok);
		t.Hex("v12/shutdown-colour-bytes", Pad("EC 36 00 0F 01" + Rep(" FF", 12)), packet);
		byte[] array2 = Bytes("EC 3F 55", 65);
		World world = Make(6822, FwReply("AULA3-6K75-0207"), CfgReply(0, 4, 1));
		AsusAuraUsbDevice asusAuraUsbDevice = Identify(world);
		if (asusAuraUsbDevice == null)
		{
			t.Check("v12/identified", ok: false);
			return;
		}
		Apply(world, asusAuraUsbDevice, FrameOut(world, Solid(asusAuraUsbDevice, Red)));
		int sendCount = world.B.SendCount;
		t.Eq("v12/shutdown-effect-refused", TxResult.SaveRefused, world.P.Send(HidReportKind.Output, array));
		t.Eq("v12/shutdown-colour-refused", TxResult.SaveRefused, world.P.Send(HidReportKind.Output, packet));
		t.Eq("v12/commit-refused", TxResult.SaveRefused, world.P.Send(HidReportKind.Output, array2));
		t.Check("v12/zero-sends", world.B.SendCount == sendCount && world.P.Health == DeviceHealthState.Active, "sends " + (world.B.SendCount - sendCount));
		t.Check("v12/identity-policy-refuses-commit", new AsusAuraUsbIdentityPolicy(65).IsSaveShaped(HidReportKind.Output, array2));
		t.Check("v13/compiled-off", ok: true);
		t.Eq("v13/policy-refuses", TxResult.NotPermitted, world.P.Send(HidReportKind.Output, Bytes("EC 52 53 00 01", 65)));
		t.Check("v13/zero-sends", world.B.SendCount == sendCount);
	}

	private void V14(RgbTest t)
	{
		t.Check("v14/builder-refuses-slot-16", !AsusAuraUsbPackets.TryEffectColour(16, new Rgb8[1] { Blue }, shutdown: false, 65, out byte[] packet) && packet.Length == 0);
		t.Check("v14/builder-refuses-overflow-run", !AsusAuraUsbPackets.TryEffectColour(10, new Rgb8[7], shutdown: false, 65, out byte[] _));
		t.Check("v14/builder-slot-15-ok", AsusAuraUsbPackets.TryEffectColour(15, new Rgb8[1] { Blue }, shutdown: false, 65, out byte[] packet3) && packet3[2] == 128 && packet3[3] == 0 && packet3[50] == 0 && packet3[52] == byte.MaxValue);
		World w = Make(6822, FwReply("AULA3-6K75-0207"), CfgReply(2, 15, 1));
		AsusAuraUsbDevice asusAuraUsbDevice = Identify(w);
		if (asusAuraUsbDevice == null)
		{
			t.Check("v14/identified", ok: false);
			return;
		}
		List<byte[]> list = Apply(w, asusAuraUsbDevice, HwOut(w, Hw(HwMode.Static, Red), Hw(HwMode.Static, Red), Hw(HwMode.Static, Green), Hw(HwMode.Static, Blue)));
		List<byte[]> list2 = list.Where((byte[] x) => x[1] == 54).ToList();
		t.Check("v14/only-two-colour-packets", list2.Count == 2 && ((list2[0][2] << 8) | list2[0][3]) == 32767 && ((list2[1][2] << 8) | list2[1][3]) == 32768, "0x36 packets " + list2.Count);
		t.Check("v14/header1-no-hw-mode", !list.Any((byte[] x) => x[1] == 53 && x[2] == 2 && x[5] != byte.MaxValue));
		t.Hex("v14/header1-enters-direct", Pad("EC 35 02 00 00 FF"), At(list, list.Count - 4));
		t.Hex("v14/header1-direct-last", Pad("EC 40 81 28 14" + Rep(" 00 00 FF", 20)), At(list, list.Count - 1));
		t.Check("v14/header1-direct-dirch1", list.Skip(list.Count - 3).All((byte[] x) => x[1] == 64 && (x[2] & 0x7F) == 1));
	}

	private void Gv4(RgbTest t)
	{
		byte[] cfg = V2ReplyBytes();
		World w = Make(6822, FwReply("AULA3-6K75-0207"), null);
		byte[] other = FwReply("AULA3-AR32-0207");
		Action<byte[]> prev = w.B.OnOutput;
		w.B.OnOutput = (byte[] pkt) =>
		{
			prev(pkt);
			if (pkt[1] == 176)
			{
				w.B.InputQueue.Enqueue(other);
				w.B.InputQueue.Enqueue(cfg);
			}
		};
		AsusAuraUsbDevice asusAuraUsbDevice = Identify(w);
		t.Check("gv4/foreign-report-discarded-config-accepted", asusAuraUsbDevice != null && asusAuraUsbDevice.Layout.Counts() == "onboard 6 12v 2 fixed 8 argb 1" && w.B.InputQueue.Count == 0, asusAuraUsbDevice?.Layout.Counts() ?? "null");
		t.Check("gv4/table-is-bytes-4-63", asusAuraUsbDevice?.FieldLine.Contains("table=" + Convert.ToHexString(cfg, 4, 60), StringComparison.Ordinal) ?? false);
		t.Check("gv4/firmware-from-own-reply", asusAuraUsbDevice != null && asusAuraUsbDevice.FieldLine.Contains("fw='AULA3-6K75-0207'", StringComparison.Ordinal) && !asusAuraUsbDevice.FieldLine.Contains("override", StringComparison.Ordinal), asusAuraUsbDevice?.FieldLine ?? "");
		World v = Make(6822, FwReply("AULA3-6K75-0207"), null);
		Action<byte[]> prevV = v.B.OnOutput;
		v.B.OnOutput = (byte[] pkt) =>
		{
			prevV(pkt);
			if (pkt[1] == 176)
			{
				v.B.InputQueue.Enqueue(other);
			}
		};
		AsusAuraUsbDevice asusAuraUsbDevice2 = Identify(v);
		t.Check("gv4/variant-no-ec30-fails", asusAuraUsbDevice2 == null && !v.P.Promoted);
		t.Check("gv4/variant-one-log-line", RgbSelftestRunner.Capture.Count("not identified") == 1, string.Join(" | ", RgbSelftestRunner.Capture.Lines));
		t.Check("gv4/variant-no-retry", v.B.SendCount == 2, "sends " + v.B.SendCount);
	}

	private void NegativeIdentity(RgbTest t)
	{
		World world = Make(6822, FwReply("AULA3-6K75-0207"), CfgReply(1, 8, 2), RgbPolicy.Animate, Cand(6822, 1, 6));
		t.Check("neg/wrong-usage-page-zero-writes", Identify(world) == null && world.B.SendCount == 0 && world.B.CallCount == 0);
		World world2 = Make(6281, FwReply("AULA3-6K75-0207"), CfgReply(1, 8, 2));
		t.Check("neg/excluded-pid-zero-writes", Identify(world2) == null && world2.B.SendCount == 0);
		World world3 = Make(6822, FwReply("AULA3-6K75-0207"), CfgReply(1, 8, 2), RgbPolicy.Animate, Cand(6822, 65394, 161, 2, 65, 64));
		t.Check("neg/caps-64-zero-writes", Identify(world3) == null && world3.B.SendCount == 0);
		World world4 = Make(6822, FwReply("AULA3-6K75-0207"), CfgReply(1, 8, 2));
		t.Check("neg/non-asus-smbios-zero-writes", Identify(world4, new RgbPlatformFacts(SimSmbios.Build("Gigabyte Technology Co., Ltd.", "Z790 AORUS ELITE"))) == null && world4.B.SendCount == 0 && RgbSelftestRunner.Capture.Count("smbios_not_asus") == 1);
		World world5 = Make(6822, FwReply("AULA3-6K75-0207"), CfgReply(1, 8, 2));
		t.Check("neg/empty-smbios-zero-writes", Identify(world5, new RgbPlatformFacts(SmbiosInfo.Empty)) == null && world5.B.SendCount == 0);
		byte[] array = FwReply("AULA3-6K75-0207");
		array[5] = 1;
		World world6 = Make(6822, array, CfgReply(1, 8, 2));
		t.Check("neg/malformed-firmware-one-request", Identify(world6) == null && world6.B.SendCount == 1 && !world6.P.Promoted);
		World world7 = Make(6822, null, CfgReply(1, 8, 2));
		t.Check("neg/missing-firmware-one-request", Identify(world7) == null && world7.B.SendCount == 1);
		World world8 = Make(6822, FwReply("AULA3-6K75-0207"), null);
		t.Check("neg/missing-config-two-requests", Identify(world8) == null && world8.B.SendCount == 2 && !world8.P.Promoted);
		byte[] cfg = CfgReply(1, 8, 2).AsSpan(0, 40).ToArray();
		World world9 = Make(6822, FwReply("AULA3-6K75-0207"), cfg);
		t.Check("neg/short-config-reply-two-requests", Identify(world9) == null && world9.B.SendCount == 2);
		World world10 = Make(6822, FwReply("AULA3-6K75-0207"), CfgReply(10, 8, 2));
		t.Check("neg/config-sanity-two-requests", Identify(world10) == null && world10.B.SendCount == 2 && !world10.P.Promoted);
		t.Check("neg/config-sanity-logs-raw-table", RgbSelftestRunner.Capture.Count("argb_limit") == 1 && RgbSelftestRunner.Capture.Count("table=" + Convert.ToHexString(CfgReply(10, 8, 2), 4, 60)) == 1, string.Join(" | ", RgbSelftestRunner.Capture.Lines));
		t.Eq("neg/unpromoted-port-refuses-lighting", TxResult.NotPermitted, world10.P.Send(HidReportKind.Output, Bytes("EC 40 84 00 01 FF", 65)));
		t.Check("neg/unpromoted-no-extra-writes", world10.B.SendCount == 2);
		World world11 = Make(6822, FwReply("AULA3-6K75-0207"), CfgReply(1, 8, 2), RgbPolicy.HoldGame);
		t.Check("game/in-game-detects", Identify(world11) != null && world11.B.SendCount == 2);
		World world12 = Make(6822, FwReply("AULA3-6K75-0207"), CfgReply(1, 8, 2));
		world12.B.InputQueue.Enqueue(CfgReply(10, 8, 2));
		world12.B.InputQueue.Enqueue(FwReply("STALE"));
		AsusAuraUsbDevice asusAuraUsbDevice = Identify(world12);
		t.Check("neg/stale-reports-flushed", asusAuraUsbDevice != null && asusAuraUsbDevice.Layout.Counts() == "onboard 6 12v 2 fixed 8 argb 1" && asusAuraUsbDevice.FieldLine.Contains("fw='AULA3-6K75-0207'", StringComparison.Ordinal), asusAuraUsbDevice?.FieldLine ?? "null");
		ushort[] array2 = new ushort[2] { 6822, 7149 };
		for (int i = 0; i < array2.Length; i++)
		{
			ushort pid = array2[i];
			World world13 = Make(pid, FwReply("AULA3-6K75-0207"), CfgReply(3, 4, 1));
			AsusAuraUsbDevice asusAuraUsbDevice2 = Identify(world13);
			t.Check("owner/" + pid.ToString("x4") + "-gen-b-identified", asusAuraUsbDevice2 != null && asusAuraUsbDevice2.Layout.Gen == AuraUsbGen.B && world13.P.Promoted && asusAuraUsbDevice2.Id == "aura:" + pid.ToString("x4") + ":0");
		}
	}

	private void Diff(RgbTest t)
	{
		World world = Make(6822, FwReply("AULA3-6K75-0207"), CfgReply(3, 4, 1));
		AsusAuraUsbDevice asusAuraUsbDevice = Identify(world);
		if (asusAuraUsbDevice == null)
		{
			t.Check("diff/identified", ok: false);
			return;
		}
		Rgb8[] array = Solid(asusAuraUsbDevice, Red);
		t.Eq("diff/first-frame-packets", 14, Apply(world, asusAuraUsbDevice, FrameOut(world, array)).Count);
		t.Eq("diff/static-twice-zero", 0, Apply(world, asusAuraUsbDevice, FrameOut(world, (Rgb8[])array.Clone())).Count);
		Rgb8[] array2 = (Rgb8[])array.Clone();
		for (int i = 64; i < 124; i++)
		{
			array2[i] = Blue;
		}
		List<byte[]> list = Apply(world, asusAuraUsbDevice, FrameOut(world, array2));
		t.Check("diff/only-changed-channel", list.Count == 3 && list.All((byte[] x) => x[1] == 64 && (x[2] & 0x7F) == 1), "packets " + list.Count);
		int callCount = world.B.CallCount;
		asusAuraUsbDevice.Reinit(RgbReinitReason.Resume);
		t.Eq("diff/reinit-sends-nothing", 0, world.B.CallCount - callCount);
		List<byte[]> list2 = Apply(world, asusAuraUsbDevice, FrameOut(world, array2));
		t.Check("diff/reinit-reenters-direct-and-resends", list2.Count == 14 && list2.Take(4).All((byte[] x) => x[1] == 53 && x[5] == byte.MaxValue), "packets " + list2.Count);
		List<byte[]> list3 = Apply(world, asusAuraUsbDevice, HwOut(world, Hw(HwMode.Static, Red), Hw(HwMode.Static, Red), Hw(HwMode.Static, Red), Hw(HwMode.Static, Red), Hw(HwMode.Static, Red)));
		List<byte[]> list4 = Apply(world, asusAuraUsbDevice, FrameOut(world, array2));
		t.Check("diff/back-from-hw-reenters-and-resends", list3.Count == 8 && list4.Count == 14 && list4.Take(4).All((byte[] x) => x[1] == 53 && x[5] == byte.MaxValue), "hw " + list3.Count + " frame " + list4.Count);
		t.Eq("diff/wrong-frame-length-ignored", 0, Apply(world, asusAuraUsbDevice, FrameOut(world, new Rgb8[5])).Count);
	}

	private void Hold(RgbTest t)
	{
		World world = Make(6822, FwReply("AULA3-6K75-0207"), CfgReply(1, 4, 1), RgbPolicy.HoldNoLease);
		AsusAuraUsbDevice asusAuraUsbDevice = Identify(world);
		if (asusAuraUsbDevice == null)
		{
			t.Check("hold/identified", ok: false);
			return;
		}
		int count = world.B.OutputLog.Count;
		asusAuraUsbDevice.Apply(FrameOut(world, Solid(asusAuraUsbDevice, Red)));
		t.Check("hold/no-burst-zero-sends", world.B.OutputLog.Count == count);
		Rgb8 c = new Rgb8(0, byte.MaxValue, 0);
		RgbHwIntent[] hw = new RgbHwIntent[3]
		{
			Hw(HwMode.Breath, c, 50),
			Hw(HwMode.Breath, c, 50),
			Hw(HwMode.Breath, c, 50)
		};
		RgbOutput rgbOutput = HwOut(world, hw);
		List<byte[]> list = Apply(world, asusAuraUsbDevice, rgbOutput);
		t.Hex("hold/fixed-breath", Pad("EC 35 00 00 00 02"), At(list, 0));
		t.Hex("hold/fixed-colour-scaled", Pad("EC 36 00 0F 00" + Rep(" 00 80 00", 4)), At(list, 1));
		t.Hex("hold/header0-breath", Pad("EC 35 01 00 00 02"), At(list, 2));
		t.Hex("hold/header0-colour-slot4", Pad("EC 36 00 10 00" + Rep(" 00", 12) + " 00 80 00"), At(list, 3));
		t.Eq("hold/four-packets", 4, list.Count);
		int count2 = world.B.OutputLog.Count;
		t.Check("hold/same-revision-no-second-burst", !asusAuraUsbDevice.Port.BeginBurst(rgbOutput.Revision) && world.B.OutputLog.Count == count2);
		asusAuraUsbDevice.Port.EndBurst();
		RgbHwIntent[] hw2 = new RgbHwIntent[3]
		{
			Hw(HwMode.Breath, c, 50) with
			{
				Speed = 90
			},
			Hw(HwMode.Breath, c, 50) with
			{
				Speed = 90
			},
			Hw(HwMode.Breath, c, 50) with
			{
				Speed = 90
			}
		};
		t.Eq("hold/speed-ignored-no-resend", 0, Apply(world, asusAuraUsbDevice, HwOut(world, hw2)).Count);
		t.Check("hold/caps-no-hw-speed-or-brightness", !asusAuraUsbDevice.Caps.HwSpeed && !asusAuraUsbDevice.Caps.HwBrightness && !asusAuraUsbDevice.Caps.PreferHwForFree);
	}

	private void Isolation(RgbTest t)
	{
		World world = Make(6822, FwReply("AULA3-6K75-0207"), CfgReply(0, 4, 1));
		AsusAuraUsbDevice asusAuraUsbDevice = Identify(world);
		if (asusAuraUsbDevice == null)
		{
			t.Check("fail/identified", ok: false);
			return;
		}
		t.Check("caps/usb-direct-30fps", asusAuraUsbDevice.Caps.Class == RgbClass.UsbDirect && asusAuraUsbDevice.Caps.StreamMaxFps == 30 && asusAuraUsbDevice.Caps.HwModes == (RgbHwModes.Static | RgbHwModes.Breath | RgbHwModes.Cycle | RgbHwModes.Rainbow) && !asusAuraUsbDevice.Caps.ReadOnly);
		t.Check("caps/identity", asusAuraUsbDevice.Family == RgbFamily.AuraUsb && asusAuraUsbDevice.Bus == RgbBusKind.Hid && asusAuraUsbDevice.Brand == "asus" && asusAuraUsbDevice.Name == "ASUS ROG STRIX Z890-F GAMING WIFI" && asusAuraUsbDevice.Port == world.P);
		int num = 0;
		bool flag = false;
		for (int i = 0; i < 31; i++)
		{
			Rgb8[] frame = Enumerable.Repeat(new Rgb8((byte)(i + 1), 0, 0), 4).ToArray();
			List<byte[]> list = Apply(world, asusAuraUsbDevice, FrameOut(world, frame), 0);
			if (list.Any((byte[] x) => x[1] == 64))
			{
				num++;
			}
			flag = list.Count == 0;
		}
		t.Check("rate/stream-30-per-second", ((num == 30) & flag) && world.P.Health == DeviceHealthState.Active, "sent " + num);
		World world2 = Make(6822, FwReply("AULA3-6K75-0207"), CfgReply(0, 4, 1));
		AsusAuraUsbDevice asusAuraUsbDevice2 = Identify(world2);
		if (asusAuraUsbDevice2 != null)
		{
			world2.B.FailAt.Add(world2.B.CallCount + 1);
			Apply(world2, asusAuraUsbDevice2, FrameOut(world2, Solid(asusAuraUsbDevice2, Red)));
			t.Check("fail/write-failure-disables", world2.P.Health == DeviceHealthState.Disabled);
			t.Eq("fail/one-log-line", 1, RgbSelftestRunner.Capture.Count("disabled aura:1aa6:0"));
			int callCount = world2.B.CallCount;
			Apply(world2, asusAuraUsbDevice2, FrameOut(world2, Solid(asusAuraUsbDevice2, Blue)));
			Apply(world2, asusAuraUsbDevice2, HwOut(world2, Hw(HwMode.Static, Red), Hw(HwMode.Static, Red)));
			t.Check("fail/no-retry-storm", world2.B.CallCount == callCount, "calls " + (world2.B.CallCount - callCount));
			asusAuraUsbDevice2.Close();
			t.Check("fail/close-releases-handle", world2.B.Disposed);
		}
	}

	private void ActivePolicy(RgbTest t)
	{
		World w = Make(6822, FwReply("AULA3-6K75-0207"), CfgReply(3, 4, 1));
		if (Identify(w) == null)
		{
			t.Check("apol/identified", ok: false);
			return;
		}
		w.P.BeginBurst(1L);
		int sendCount = w.B.SendCount;
		t.Eq("apol/40-count-21-refused", TxResult.NotPermitted, S("EC 40 00 00 15" + Rep(" 01 02 03", 19)));
		t.Eq("apol/40-beyond-60-refused", TxResult.NotPermitted, S("EC 40 00 32 14"));
		t.Eq("apol/40-fixed-beyond-total-refused", TxResult.NotPermitted, S("EC 40 84 02 03"));
		t.Eq("apol/40-unknown-dirch-refused", TxResult.NotPermitted, S("EC 40 03 00 01 FF"));
		t.Eq("apol/40-count-0-refused", TxResult.NotPermitted, S("EC 40 80 00 00"));
		t.Eq("apol/40-tail-garbage-refused", TxResult.NotPermitted, S("EC 40 00 00 01 FF 00 00 01"));
		t.Eq("apol/35-effch-beyond-argb-refused", TxResult.NotPermitted, S("EC 35 04 00 00 FF"));
		t.Eq("apol/35-unverified-mode-refused", TxResult.NotPermitted, S("EC 35 00 00 00 03"));
		t.Eq("apol/36-colour-outside-mask-refused", TxResult.NotPermitted, S("EC 36 00 01 00 FF 00 00 FF"));
		t.Eq("apol/36-mask-beyond-slots-refused", TxResult.NotPermitted, S("EC 36 00 80 00"));
		t.Eq("apol/3b-on-genb-refused", TxResult.NotPermitted, S("EC 3B 00 00 FF"));
		t.Eq("apol/identity-now-refused", TxResult.NotPermitted, S("EC 82"));
		t.Eq("apol/unknown-command-refused", TxResult.NotPermitted, S("EC 3C 00"));
		t.Check("apol/wrong-length-refused", w.P.Send(HidReportKind.Output, Bytes("EC 40 84 00 01 FF", 64)) != TxResult.Ok);
		t.Check("apol/feature-refused", w.P.Send(HidReportKind.FeatureSet, Bytes("EC 40 84 00 01 FF", 65)) != TxResult.Ok);
		t.Check("apol/refusals-zero-sends", w.B.SendCount == sendCount, "sends " + (w.B.SendCount - sendCount));
		t.Eq("apol/35-effch-argb-positive", TxResult.Ok, S("EC 35 03 00 00 FF"));
		t.Eq("apol/40-fixed-positive", TxResult.Ok, S("EC 40 84 00 04 01 02 03"));
		w.P.EndBurst();
		TxResult S(string hex)
		{
			return w.P.Send(HidReportKind.Output, Bytes(hex, 65));
		}
	}

	private void GenA(RgbTest t)
	{
		World world = Make(6309, FwReply("AULA3-6K75-0207"), CfgReply(3, 8, 2));
		AsusAuraUsbDevice asusAuraUsbDevice = Identify(world);
		t.Eq("gena/three-headers-no-fixed", "Argb:ArgbHeader:0:60,Argb:ArgbHeader:1:60,Argb:ArgbHeader:2:60", Zones(asusAuraUsbDevice));
		if (asusAuraUsbDevice != null)
		{
			List<byte[]> list = Apply(world, asusAuraUsbDevice, HwOut(world, Hw(HwMode.Static, Red), Hw(HwMode.Off, Red), Hw(HwMode.Rainbow, Red)));
			t.Hex("gena/hw-static-ch0", Pad("EC 3B 00 00 01 FF 00 00"), At(list, 0));
			t.Hex("gena/hw-off-ch1", Pad("EC 3B 01 00 00"), At(list, 1));
			t.Hex("gena/hw-rainbow-ch2", Pad("EC 3B 02 00 05"), At(list, 2));
			t.Eq("gena/three-packets", 3, list.Count);
			int sendCount = world.B.SendCount;
			t.Eq("gena/35-refused", TxResult.NotPermitted, world.P.Send(HidReportKind.Output, Bytes("EC 35 00 00 00 FF", 65)));
			t.Eq("gena/commit-refused", TxResult.NotPermitted, world.P.Send(HidReportKind.Output, Bytes("EC 3F 55", 65)));
			t.Eq("gena/fixed-dirch-refused", TxResult.NotPermitted, world.P.Send(HidReportKind.Output, Bytes("EC 40 84 00 01 FF", 65)));
			t.Check("gena/refusals-zero-sends", world.B.SendCount == sendCount);
			List<byte[]> list2 = Apply(world, asusAuraUsbDevice, FrameOut(world, Solid(asusAuraUsbDevice, Blue)));
			t.Check("gena/frame-reenters-direct", list2.Take(3).All((byte[] x) => x[1] == 59 && x[4] == byte.MaxValue) && list2.Count == 12, "packets " + list2.Count);
		}
	}

	private void B560maField(RgbTest t)
	{
		byte[] array = Convert.FromHexString("1E9F02010000783C00010000783C0000000000000000000000000002040201F400000000000000000000000000000000000000000000000000000000");
		AuraUsbParse auraUsbParse = AsusAuraUsbConfig.Parse(AuraUsbGen.B, array, "AULA3-AR32-0207", "PRIME B560M-A");
		t.Check("b560ma/field-table-preserved", Counts(auraUsbParse) == "onboard 0 12v 2 fixed 2 argb 2" && auraUsbParse.OverrideKey == null && auraUsbParse.RawTableHex == Convert.ToHexString(array));
		t.Check("b560ma/normalized-board-and-firmware", (object)AsusAuraUsbConfig.FindOverride(" aula3-ar32-0207 \0", " ASUS prime b560m-a ") == null);
		t.Check("b560ma/no-prefix-or-unknown-board-match", new string[3] { "", "PRIME B560M-A AC", "ROG STRIX Z890-F GAMING WIFI" }.All((string board) => AsusAuraUsbConfig.FindOverride("AULA3-AR32-0207", board)?.IsFirmwareKey ?? false));
		t.Check("b560ma/other-firmware-unchanged", AsusAuraUsbConfig.FindOverride("AULA3-AR32-0213", "PRIME B560M-A")?.IsFirmwareKey ?? false);
		t.Eq("b560ma/invalid-table-still-rejected", "fail:argb_limit", Counts(AsusAuraUsbConfig.Parse(AuraUsbGen.B, Tab(10, 2, 2), "AULA3-AR32-0207", "PRIME B560M-A")));
		byte[] array2 = new byte[65];
		array2[0] = 236;
		array2[1] = 48;
		array.CopyTo(array2, 4);
		World w = Make(6575, FwReply("AULA3-AR32-0207"), array2);
		AsusAuraUsbDevice asusAuraUsbDevice = Identify(w, new RgbPlatformFacts(SimSmbios.Build("ASUSTeK COMPUTER INC.", "PRIME B560M-A")));
		t.Eq("b560ma/actual-header-zones", "Argb:Rgb12vHeader:0:1,Argb:Rgb12vHeader:1:1,Argb:ArgbHeader:0:60,Argb:ArgbHeader:1:60", Zones(asusAuraUsbDevice));
		t.Check("b560ma/board-in-field-log", asusAuraUsbDevice?.FieldLine.Contains("board='PRIME B560M-A'", StringComparison.Ordinal) ?? false);
		if (asusAuraUsbDevice != null)
		{
			Rgb8[] array3 = Solid(asusAuraUsbDevice, Blue);
			array3[0] = Red;
			array3[1] = Green;
			List<byte[]> list = Apply(w, asusAuraUsbDevice, FrameOut(w, array3));
			t.Hex("b560ma/two-independent-rgb-slots", Pad("EC 40 84 00 02 FF 00 00 00 FF 00"), At(list, 3));
			t.Check("b560ma/only-two-argb-channels", list.Count == 10 && (from x in list.Take(3)
				select x[2]).SequenceEqual(new byte[3] { 0, 1, 2 }) && list.Skip(4).All((byte[] x) => x[1] == 64 && (x[2] & 0x7F) <= 1));
			t.Eq("b560ma/unchanged-frame-silent", 0, Apply(w, asusAuraUsbDevice, FrameOut(w, array3)).Count);
			List<byte[]> list2 = Apply(w, asusAuraUsbDevice, HwOut(w, Hw(HwMode.Static, Red), Hw(HwMode.Static, Green), Hw(HwMode.Static, Blue), Hw(HwMode.Static, Red)));
			t.Hex("b560ma/hw-argb1-slot-two", Pad("EC 36 00 04 00 00 00 00 00 00 00 00 00 FF"), At(list2, 3));
			t.Hex("b560ma/hw-argb2-slot-three", Pad("EC 36 00 08 00 00 00 00 00 00 00 00 00 00 FF 00 00"), At(list2, 5));
		}
	}

	private void TufZ590Field(RgbTest t)
	{
		byte[] array = Convert.FromHexString("1E9F02010000783C00010000783C0000000000000000000000000004060201F400000000000000000000000000000000000000000000000000000000");
		AuraUsbParse auraUsbParse = AsusAuraUsbConfig.Parse(AuraUsbGen.B, array, "AULA3-AR32-0207", "TUF GAMING Z590-PLUS WIFI");
		t.Check("z590/field-table-and-counts", auraUsbParse.Ok && auraUsbParse.OverrideKey == null && auraUsbParse.RawTableHex == Convert.ToHexString(array) && Counts(auraUsbParse) == "onboard 2 12v 2 fixed 4 argb 2");
		t.Check("z590/exact-normalized-identity", (object)AsusAuraUsbConfig.FindOverride(" aula3-ar32-0207 \0", " ASUS tuf gaming z590-plus wifi ") == null);
		t.Check("z590/variants-and-other-boards-preserved", new string[6] { "", "TUF GAMING Z590-PLUS", "TUF GAMING Z590-PLUS WIFI II", "TUF GAMING Z590-PLUS WIFI D4", "ROG STRIX Z890-F GAMING WIFI", "ROG STRIX Z690-A GAMING WIFI D4" }.All((string b) => AsusAuraUsbConfig.FindOverride("AULA3-AR32-0207", b)?.IsFirmwareKey ?? false));
		t.Check("z590/other-firmware-preserved", AsusAuraUsbConfig.FindOverride("AULA3-AR32-0213", "TUF GAMING Z590-PLUS WIFI")?.IsFirmwareKey ?? false);
		t.Eq("z590/invalid-table-not-hidden-by-override", "fail:argb_limit", Counts(AsusAuraUsbConfig.Parse(AuraUsbGen.B, Tab(10, 4, 2), "AULA3-AR32-0207", "TUF GAMING Z590-PLUS WIFI")));
		byte[] array2 = new byte[65];
		array2[0] = 236;
		array2[1] = 48;
		array.CopyTo(array2, 4);
		World world = Make(6575, FwReply("AULA3-AR32-0207"), array2);
		AsusAuraUsbDevice asusAuraUsbDevice = Identify(world, new RgbPlatformFacts(SimSmbios.Build("ASUSTeK COMPUTER INC.", "TUF GAMING Z590-PLUS WIFI")));
		t.Check("z590/identity-remains-read-only", world.B.OutputLog.Count == 2 && world.B.OutputLog.Select((byte[] p) => p[1]).SequenceEqual(new byte[2] { 130, 176 }));
		t.Eq("z590/actual-independent-zones", "Mb:MbStrip:0:2,Argb:Rgb12vHeader:0:1,Argb:Rgb12vHeader:1:1,Argb:ArgbHeader:0:60,Argb:ArgbHeader:1:60", Zones(asusAuraUsbDevice));
		if (asusAuraUsbDevice == null)
		{
			return;
		}
		t.Check("z590/discovery-records-count-source-and-raw-header-state", asusAuraUsbDevice.FieldLine.Contains("counts_source=table", StringComparison.Ordinal) && asusAuraUsbDevice.FieldLine.Contains("raw_header_protocols=00/00 raw_header_subchannels=00/00 header_snapshot=identity_not_live", StringComparison.Ordinal) && !asusAuraUsbDevice.FieldLine.Contains("override=", StringComparison.Ordinal));
		byte[] array3 = (byte[])array.Clone();
		array3[4] = 2;
		array3[32] = 3;
		t.Eq("z590/header-snapshot-preserves-observed-gen2-fields", "raw_header_protocols=02/00 raw_header_subchannels=03/00 header_snapshot=identity_not_live", AsusAuraUsbConfig.HeaderStateSnapshot(AuraUsbGen.B, array3));
		array3[4] = byte.MaxValue;
		t.Check("z590/unknown-header-value-is-data-not-a-route", AsusAuraUsbConfig.HeaderStateSnapshot(AuraUsbGen.B, array3).Contains("raw_header_protocols=FF/00", StringComparison.Ordinal) && Counts(AsusAuraUsbConfig.Parse(AuraUsbGen.B, array3, "AULA3-AR32-0207", "TUF GAMING Z590-PLUS WIFI")) == Counts(auraUsbParse));
		t.Check("z590/header-snapshot-bounds-and-gena", new string[3]
		{
			AsusAuraUsbConfig.HeaderStateSnapshot(AuraUsbGen.A, array),
			AsusAuraUsbConfig.HeaderStateSnapshot(AuraUsbGen.B, array.AsSpan(0, 12)),
			AsusAuraUsbConfig.HeaderStateSnapshot(AuraUsbGen.B, Tab(10, 4, 2))
		}.All((string s) => s == "header_snapshot=unavailable"));
		Rgb8[] array4 = Solid(asusAuraUsbDevice, Blue);
		array4[0] = Red;
		array4[1] = Green;
		array4[2] = Blue;
		array4[3] = White;
		array4[4] = Green;
		array4[64] = Red;
		List<byte[]> list = Apply(world, asusAuraUsbDevice, FrameOut(world, array4));
		t.Check("z590/no-phantom-entry-channel", list.Count == 10 && list.Take(3).All((byte[] p) => p[1] == 53) && (from p in list.Take(3)
			select p[2]).SequenceEqual(new byte[3] { 0, 1, 2 }));
		t.Hex("z590/four-fixed-slots-independent", Pad("EC 40 84 00 04 FF 00 00 00 FF 00 00 00 FF FF FF FF"), At(list, 3));
		t.Check("z590/two-argb-streams-separate", list.Count == 10 && (from p in list.Skip(4)
			select p[2]).SequenceEqual(new byte[6] { 0, 0, 128, 1, 1, 129 }) && (from p in list.Skip(4)
			select p[3]).SequenceEqual(new byte[6] { 0, 20, 40, 0, 20, 40 }) && At(list, 4).AsSpan(5, 3).SequenceEqual(new byte[3] { 0, 255, 0 }) && At(list, 7).AsSpan(5, 3).SequenceEqual(new byte[3] { 255, 0, 0 }));
		t.Eq("z590/unchanged-direct-silent", 0, Apply(world, asusAuraUsbDevice, FrameOut(world, array4)).Count);
		RgbReinitReason[] values = Enum.GetValues<RgbReinitReason>();
		for (int num = 0; num < values.Length; num++)
		{
			RgbReinitReason reason = values[num];
			asusAuraUsbDevice.Reinit(reason);
			List<byte[]> list2 = Apply(world, asusAuraUsbDevice, FrameOut(world, array4));
			t.Check("z590/reentry-replays-" + reason, list2.Count == 10 && list2.Select(Convert.ToHexString).SequenceEqual(list.Select(Convert.ToHexString)));
		}
		List<byte[]> list3 = Apply(world, asusAuraUsbDevice, HwOut(world, Hw(HwMode.Static, Red), Hw(HwMode.Static, Green), Hw(HwMode.Static, Blue), Hw(HwMode.Static, Blue), Hw(HwMode.Static, Green)));
		t.Check("z590/hardware-slots-four-and-five", list3.Count == 6 && At(list3, 1)[1] == 54 && At(list3, 1)[3] == 15 && At(list3, 3)[1] == 54 && At(list3, 3)[3] == 16 && At(list3, 5)[1] == 54 && At(list3, 5)[3] == 32);
		List<byte[]> list4 = Apply(world, asusAuraUsbDevice, FrameOut(world, array4));
		t.Check("z590/hardware-to-direct-restores-all", list4.Count == 10 && list4.Select(Convert.ToHexString).SequenceEqual(list.Select(Convert.ToHexString)));
		List<byte[]> list5 = Apply(world, asusAuraUsbDevice, new RgbOutput
		{
			Kind = RgbOutputKind.Off,
			Revision = ++world.Rev
		});
		t.Check("z590/off-clears-every-fixed-and-argb-slot", list5.Count == 7 && list5.All((byte[] p) => p[1] == 64 && p.AsSpan(5).ToArray().All((byte b) => b == 0)));
		int sendCount = world.B.SendCount;
		t.Eq("z590/phantom-direct-channel-refused", TxResult.NotPermitted, world.P.Send(HidReportKind.Output, Bytes("EC 40 82 00 01 FF 00 00", 65)));
		t.Eq("z590/phantom-effect-channel-refused", TxResult.NotPermitted, world.P.Send(HidReportKind.Output, Bytes("EC 35 03 00 00 FF", 65)));
		t.Check("z590/no-backend-for-phantom-channels", world.B.SendCount == sendCount);
		t.Check("z590/no-reset-gen-switch-or-persistent-write", world.B.OutputLog.All((byte[] p) =>
		{
			byte b = p[1];
			bool flag = ((b == 56 || (uint)(b - 62) <= 1u || b == 82) ? true : false);
			bool flag2 = !flag;
			if (flag2)
			{
				byte b2 = p[1];
				bool flag3 = (uint)(b2 - 53) <= 1u;
				flag2 = !flag3 || p[4] == 0;
			}
			return flag2;
		}));
	}

	private void TufOnboardWaveField(RgbTest t)
	{
		byte[] array = Convert.FromHexString("1E9F03010000783C00010000783C00010000783C0000000000000004070201F400000000000000000000000000000000000000000000000000000000");
		AuraUsbParse parsed = Parse(array);
		t.Check("tuf-wave/exact-field-profile", Step(parsed, 2821, 6575) == 40.0 && parsed.OverrideKey == null && parsed.Note == null && parsed.ParsedCounts == "onboard 2 12v 2 argb 3" && Counts(parsed) == "onboard 2 12v 2 fixed 4 argb 3");
		t.Check("tuf-wave/normalized-exact-identity", Step(parsed, 2821, 6575, " ASUS tuf gaming b760-plus wifi ", " aula3-ar32-0304 \0") == 40.0);
		t.Check("tuf-wave/wrong-board-and-variants-default", new string[5] { "", "ROG STRIX Z890-F GAMING WIFI", "TUF GAMING B760-PLUS WIFI D4", "TUF GAMING B760-PLUS WIFI II", "TUF GAMING B760M-PLUS WIFI" }.All((string model) => !Step(parsed, 2821, 6575, model).HasValue));
		t.Check("tuf-wave/wrong-firmware-default", new string[4] { "", "AULA3-6K75-0207", "AULA3-AR32-0303", "AULA3-AR32-0304X" }.All((string version) => !Step(parsed, 2821, 6575, "TUF GAMING B760-PLUS WIFI", version).HasValue));
		t.Check("tuf-wave/wrong-vid-pid-gen-default", !Step(parsed, 5218, 6575).HasValue && AsusAuraUsbIds.AllowedPids.Where((ushort pid) => pid != 6575).All((ushort pid) => !Step(parsed, 2821, pid).HasValue) && !Step(parsed, 2821, 0).HasValue && !Step(Parse(array, AuraUsbGen.A), 2821, 6575).HasValue);
		t.Check("tuf-wave/malformed-config-default", !Step(Parse(array.AsSpan(0, 59).ToArray()), 2821, 6575).HasValue && !Step(Parse(Tab(10, 4, 2)), 2821, 6575).HasValue);
		bool flag = true;
		for (int num = 0; num < array.Length; num++)
		{
			for (int num2 = 0; num2 < 8; num2++)
			{
				byte[] array2 = (byte[])array.Clone();
				array2[num] ^= (byte)(1 << num2);
				flag &= !Step(Parse(array2), 2821, 6575).HasValue;
			}
		}
		t.Check("tuf-wave/all-480-single-bit-table-mutations-default", flag);
		byte[] array3 = new byte[65];
		array3[0] = 236;
		array3[1] = 48;
		array.CopyTo(array3, 4);
		World world = Make(6575, FwReply("AULA3-AR32-0304"), array3);
		AsusAuraUsbDevice asusAuraUsbDevice = Identify(world, new RgbPlatformFacts(SimSmbios.Build("ASUSTeK COMPUTER INC.", "TUF GAMING B760-PLUS WIFI")));
		World world2 = Make(6575, FwReply("AULA3-AR32-0304"), array3);
		AsusAuraUsbDevice asusAuraUsbDevice2 = Identify(world2);
		t.Check("tuf-wave/identified-positive-and-negative-control", asusAuraUsbDevice != null && asusAuraUsbDevice2 != null);
		if (asusAuraUsbDevice == null || asusAuraUsbDevice2 == null)
		{
			return;
		}
		t.Eq("tuf-wave/counts-and-channel-slots-preserved", "onboard 2 12v 2 fixed 4 argb 3", asusAuraUsbDevice.Layout.Counts());
		t.Check("tuf-wave/zone-ownership-and-header-lengths-preserved", Zones(asusAuraUsbDevice) == Zones(asusAuraUsbDevice2) && asusAuraUsbDevice.Layout.SlotCount == 7 && asusAuraUsbDevice.Layout.HeaderLeds.SequenceEqual(new int[3] { 60, 60, 60 }) && asusAuraUsbDevice.Caps == asusAuraUsbDevice2.Caps && asusAuraUsbDevice.Zones.Sum((RgbZone z) => z.LedCount) == 184);
		t.Check("tuf-wave/only-onboard-has-hint", asusAuraUsbDevice.Zones[0].FreeWaveStepDegrees == 40.0 && asusAuraUsbDevice.Zones.Skip(1).All((RgbZone z) => !z.FreeWaveStepDegrees.HasValue) && asusAuraUsbDevice2.Zones.All((RgbZone z) => !z.FreeWaveStepDegrees.HasValue));
		t.Check("tuf-wave/profile-and-evidence-limit-in-field-log", asusAuraUsbDevice.FieldLine.Contains("onboard_wave_profile=tuf-b760-0304-local-spectrum", StringComparison.Ordinal) && asusAuraUsbDevice.FieldLine.Contains("wave_step_degrees=40 native_match=unverified", StringComparison.Ordinal) && asusAuraUsbDevice.FieldLine.Contains("parsed=onboard 2 12v 2 argb 3", StringComparison.Ordinal) && asusAuraUsbDevice.FieldLine.Contains("table=" + Convert.ToHexString(array), StringComparison.Ordinal) && !asusAuraUsbDevice2.FieldLine.Contains("onboard_wave_profile=", StringComparison.Ordinal));
		t.Check("tuf-wave/hue-preserving-gamma-only-admitted-onboard", asusAuraUsbDevice.Zones[0].PreserveFreeWaveHue && asusAuraUsbDevice.Zones.Skip(1).All((RgbZone z) => !z.PreserveFreeWaveHue) && asusAuraUsbDevice2.Zones.All((RgbZone z) => !z.PreserveFreeWaveHue) && asusAuraUsbDevice.FieldLine.Contains("wave_gamma=peak_preserve_hue", StringComparison.Ordinal));
		RgbLedPoint[] array4 = RgbLedMap.Map(asusAuraUsbDevice.Zones);
		RgbLedPoint[] array5 = RgbLedMap.Map(asusAuraUsbDevice2.Zones);
		t.Check("tuf-wave/hue-profile-only-two-onboard-points", array4.Take(2).All((RgbLedPoint p) => p.PreserveFreeWaveHue) && array4.Skip(2).All((RgbLedPoint p) => !p.PreserveFreeWaveHue) && array5.All((RgbLedPoint p) => !p.PreserveFreeWaveHue));
		t.Check("tuf-wave/map-keeps-generic-geometry-and-u", array4.Zip(array5).All(((RgbLedPoint First, RgbLedPoint Second) p) => p.First with
		{
			FreeWaveU = null,
			PreserveFreeWaveHue = false
		} == p.Second) && array4[0].U == 0.0 && array4[1].U == 0.5 && array4[0].FreeWaveU == 0.0 && Math.Abs(array4[1].FreeWaveU.Value - 1.0 / 9.0) < 1E-12);
		RgbSceneDto rgbSceneDto = RgbScene.Default.ToDto();
		rgbSceneDto.Smooth = false;
		rgbSceneDto.Looks["mb"] = new RgbLookDto
		{
			Fx = "wave",
			Color = "#ffffff",
			Bright = 100,
			Speed = 50
		};
		rgbSceneDto.Looks["argb"] = new RgbLookDto
		{
			Fx = "wave",
			Color = "#ffffff",
			Bright = 100,
			Speed = 50
		};
		if (!RgbSceneValidator.TryParse(rgbSceneDto, DateTime.UnixEpoch, out RgbScene scene, out string reason))
		{
			t.Check("tuf-wave/scene", ok: false, reason);
			return;
		}
		Rgb8[] array6 = Render(scene, array4);
		Rgb8[] array7 = Render(scene, array5);
		t.Check("tuf-wave/local-ordered-sector-replaces-opposite-hue", array6[0] == Red && array7[0] == Red && array6[1] == RgbFxMath.ToLedPreserveHue(RgbFxMath.Hsv(40.0, 1.0, 1.0)) && array7[1] == new Rgb8(0, byte.MaxValue, byte.MaxValue));
		t.Check("tuf-wave/all-182-rgb12v-and-argb-pixels-byte-identical", array6.AsSpan(2).SequenceEqual(array7.AsSpan(2)));
		List<byte[]> list = Apply(world, asusAuraUsbDevice, FrameOut(world, array6));
		List<byte[]> list2 = Apply(world2, asusAuraUsbDevice2, FrameOut(world2, array7));
		bool flag2 = list.Count == list2.Count;
		int num3 = 0;
		while (flag2 && num3 < list.Count)
		{
			byte[] array8 = (byte[])list[num3].Clone();
			byte[] array9 = (byte[])list2[num3].Clone();
			if (array8[1] == 64 && (array8[2] & 0x7F) == 4)
			{
				Array.Clear(array8, 8, 3);
				Array.Clear(array9, 8, 3);
			}
			flag2 &= array8.AsSpan().SequenceEqual(array9);
			num3++;
		}
		t.Check("tuf-wave/only-second-onboard-rgb-bytes-change-on-wire", flag2 && list.Count == 14 && (from p in list.Take(4)
			select p[2]).SequenceEqual(new byte[4] { 0, 1, 2, 3 }) && list.Skip(5).All((byte[] p) => p[1] == 64 && (p[2] & 0x7F) <= 2));
		t.Eq("tuf-wave/identical-frame-cache-still-silent", 0, Apply(world, asusAuraUsbDevice, FrameOut(world, array6)).Count);
		int sendCount = world.B.SendCount;
		asusAuraUsbDevice.Reinit(RgbReinitReason.Resume);
		t.Check("tuf-wave/reinit-no-write-and-retains-profile", world.B.SendCount == sendCount && asusAuraUsbDevice.Zones[0].FreeWaveStepDegrees == 40.0);
		List<byte[]> list3 = Apply(world, asusAuraUsbDevice, FrameOut(world, array6));
		t.Check("tuf-wave/reinit-same-complete-frame", list3.Count == list.Count && list3.Zip(list).All(((byte[] First, byte[] Second) p) => p.First.AsSpan().SequenceEqual(p.Second)));
		RgbSceneDto rgbSceneDto2 = rgbSceneDto;
		rgbSceneDto2.DevOn = new Dictionary<string, bool>
		{
			["mb"] = false,
			["argb"] = true
		};
		if (!RgbSceneValidator.TryParse(rgbSceneDto2, DateTime.UnixEpoch, out RgbScene scene2, out reason))
		{
			t.Check("tuf-wave/group-scenes", ok: false, reason);
			return;
		}
		Rgb8[] array10 = Render(scene2, array4);
		t.Check("tuf-wave/motherboard-off-keeps-header-colors", array10[0] == Rgb8.Black && array10[1] == Rgb8.Black && array10.AsSpan(2).SequenceEqual(array6.AsSpan(2)));
		rgbSceneDto2.DevOn = new Dictionary<string, bool>
		{
			["mb"] = true,
			["argb"] = false
		};
		if (!RgbSceneValidator.TryParse(rgbSceneDto2, DateTime.UnixEpoch, out RgbScene scene3, out reason))
		{
			t.Check("tuf-wave/group-scenes", ok: false, reason);
			return;
		}
		Rgb8[] array11 = Render(scene3, array4);
		t.Check("tuf-wave/headers-off-keeps-motherboard-gradient", array11.AsSpan(0, 2).SequenceEqual(array6.AsSpan(0, 2)) && array11.Skip(2).All((Rgb8 c) => c == Rgb8.Black));
		List<byte[]> list4 = Apply(world, asusAuraUsbDevice, new RgbOutput
		{
			Kind = RgbOutputKind.Off,
			Revision = ++world.Rev
		});
		List<byte[]> list5 = Apply(world2, asusAuraUsbDevice2, new RgbOutput
		{
			Kind = RgbOutputKind.Off,
			Revision = ++world2.Rev
		});
		t.Check("tuf-wave/off-packets-unchanged", list4.Count == list5.Count && list4.Zip(list5).All(((byte[] First, byte[] Second) p) => p.First.AsSpan().SequenceEqual(p.Second)));
		RgbHwIntent[] hw = Enumerable.Repeat(Hw(HwMode.Rainbow, White), asusAuraUsbDevice.Zones.Count).ToArray();
		List<byte[]> list6 = Apply(world, asusAuraUsbDevice, HwOut(world, hw));
		List<byte[]> list7 = Apply(world2, asusAuraUsbDevice2, HwOut(world2, hw));
		t.Check("tuf-wave/native-hold-output-unchanged", list6.Count == list7.Count && list6.Zip(list7).All(((byte[] First, byte[] Second) p) => p.First.AsSpan().SequenceEqual(p.Second)));
		t.Check("tuf-wave/no-protocol-init-save-or-shutdown-write", world.B.OutputLog.All((byte[] p) => p[1] != 82 && p[1] != 63 && ((p[1] != 53 && p[1] != 54) || p[4] == 0)));
		static AuraUsbParse Parse(byte[] tb, AuraUsbGen gen = AuraUsbGen.B)
		{
			return AsusAuraUsbConfig.Parse(gen, tb, "AULA3-AR32-0304", "TUF GAMING B760-PLUS WIFI");
		}
		static Rgb8[] Render(RgbScene sc, RgbLedPoint[] map)
		{
			Rgb8[] array12 = new Rgb8[map.Length];
			RgbRenderer.Render(sc, map, 0.0, premiumAllowed: true, array12, snapshot: false);
			return array12;
		}
		static double? Step(AuraUsbParse parse, ushort vid = 2821, ushort pid = 6575, string model = "TUF GAMING B760-PLUS WIFI", string firmware = "AULA3-AR32-0304")
		{
			return AsusAuraUsbConfig.OnboardWaveStepDegrees(vid, pid, parse, firmware, model);
		}
	}

	private void Diagnostics(RgbTest t)
	{
		World w = Make(6575, FwReply("AULA3-6K75-0207"), CfgReply(2, 2, 1));
		AsusAuraUsbDevice asusAuraUsbDevice = Identify(w);
		if (asusAuraUsbDevice == null)
		{
			t.Check("diagnostics/identified", ok: false);
			return;
		}
		AsusAuraUsbDevice asusAuraUsbDevice2 = new AsusAuraUsbDevice(w.P, asusAuraUsbDevice.Layout, w.Cand.OutputLen, asusAuraUsbDevice.Name, asusAuraUsbDevice.FieldLine, w.C);
		w.B.OnOutput = (byte[] _) =>
		{
			w.C.Advance(7L);
		};
		RgbSelftestRunner.Capture.Clear();
		List<byte[]> list = Apply(w, asusAuraUsbDevice2, FrameOut(w, Solid(asusAuraUsbDevice2, Red)));
		t.Eq("outcome/whole-frame-changed", RgbFrameOutcome.CompletedChanged, asusAuraUsbDevice2.TakeFrameOutcome());
		t.Eq("outcome/consumed-once", RgbFrameOutcome.Unknown, asusAuraUsbDevice2.TakeFrameOutcome());
		string[] source = RgbSelftestRunner.Capture.Lines.ToArray();
		t.Check("diagnostics/map-and-actual-channel-timing", list.Count == 10 && list.Take(3).All((byte[] p) => p[1] == 53) && list.Skip(3).All((byte[] p) => p[1] == 64) && source.Count((string s) => s.Contains("aura channel map")) == 3 && source.Any((string s) => s.Contains("channel=0 gen=B fixed=True direct=4 effect=0 first_slot=0 leds=2")) && source.Any((string s) => s.Contains("channel=2 gen=B fixed=False direct=1 effect=2 first_slot=3 leds=60")) && source.Any((string s) => s.Contains("applies=1 completed=1 apply_ms=70") && s.Contains("header_generation=unknown readback=not_sampled")) && source.Any((string s) => s.Contains("type=output channel=1 packets=3 completed=1 cache_skips=0 send_ms=21 max_ms=7 last=Ok operation=direct chunk=3 final_apply=True")) && source.All((string s) => !s.Contains("hid#") && !s.Contains("{aura-sim}")));
		int sendCount = w.B.SendCount;
		for (int num = 0; num < 40; num++)
		{
			Apply(w, asusAuraUsbDevice2, FrameOut(w, Solid(asusAuraUsbDevice2, Red)));
		}
		t.Eq("outcome/cached-frame-unchanged", RgbFrameOutcome.CompletedUnchanged, asusAuraUsbDevice2.TakeFrameOutcome());
		t.Check("diagnostics/unchanged-frames-no-traffic-or-log-flood", sendCount == w.B.SendCount && RgbSelftestRunner.Capture.Count("aura timing device=") == 1 && RgbSelftestRunner.Capture.Count("aura channel map") == 3);
		Apply(w, asusAuraUsbDevice2, FrameOut(w, Solid(asusAuraUsbDevice2, Red)), 60000);
		source = RgbSelftestRunner.Capture.Lines.ToArray();
		t.Check("diagnostics/window-reports-cache-separately", sendCount == w.B.SendCount && source.Count((string s) => s.Contains("aura timing device=")) == 2 && source.Any((string s) => s.Contains("applies=41 completed=41 apply_ms=0")) && source.Any((string s) => s.Contains("type=entry channel=1 packets=0 completed=0 cache_skips=41")) && source.Any((string s) => s.Contains("type=output channel=2 packets=0 completed=0 cache_skips=41")));
		w.B.FailAt.Add(w.B.CallCount + 3);
		List<byte[]> list2 = Apply(w, asusAuraUsbDevice2, FrameOut(w, Solid(asusAuraUsbDevice2, Blue)));
		t.Eq("outcome/partial-accepted-chunks-before-terminal-failure", RgbFrameOutcome.Partial, asusAuraUsbDevice2.TakeFrameOutcome());
		asusAuraUsbDevice2.Apply(FrameOut(w, Solid(asusAuraUsbDevice2, Blue)));
		t.Eq("outcome/disabled-does-not-reuse-old-completion", RgbFrameOutcome.Failed, asusAuraUsbDevice2.TakeFrameOutcome());
		source = RgbSelftestRunner.Capture.Lines.ToArray();
		t.Check("diagnostics/partial-channel-never-counted-complete", list2.Count == 2 && w.P.Health == DeviceHealthState.Disabled && source.Count((string s) => s.Contains("aura timing device=")) == 3 && source.Any((string s) => s.Contains("applies=1 completed=0 apply_ms=14")) && source.Any((string s) => s.Contains("type=output channel=1 packets=2 completed=0 cache_skips=0 send_ms=7 max_ms=7 last=BusError operation=direct chunk=2 final_apply=False")) && source.Any((string s) => s.Contains("type=output channel=2 packets=0 completed=0 cache_skips=0")));
		World world = Make(6575, FwReply("AULA3-6K75-0207"), CfgReply(2, 2, 1));
		asusAuraUsbDevice = Identify(world);
		if (asusAuraUsbDevice == null)
		{
			t.Check("diagnostics/held-identified", ok: false);
			return;
		}
		asusAuraUsbDevice2 = new AsusAuraUsbDevice(world.P, asusAuraUsbDevice.Layout, world.Cand.OutputLen, asusAuraUsbDevice.Name, asusAuraUsbDevice.FieldLine, world.C);
		Apply(world, asusAuraUsbDevice2, FrameOut(world, Solid(asusAuraUsbDevice2, Red)));
		sendCount = world.B.SendCount;
		world.H.SetPolicy(RgbPolicy.HoldGame);
		for (int num2 = 0; num2 < 100; num2++)
		{
			asusAuraUsbDevice2.Apply(FrameOut(world, Solid(asusAuraUsbDevice2, Blue)));
		}
		t.Eq("outcome/held-before-first-packet", RgbFrameOutcome.Held, asusAuraUsbDevice2.TakeFrameOutcome());
		t.Check("diagnostics/repeated-held-one-extra-summary-no-io", world.B.SendCount == sendCount && RgbSelftestRunner.Capture.Count("aura timing device=") == 2 && RgbSelftestRunner.Capture.Lines.Any((string s) => s.Contains("last=Held operation=direct chunk=1")));
		World world2 = Make(6575, FwReply("AULA3-6K75-0207"), CfgReply(2, 2, 1));
		asusAuraUsbDevice = Identify(world2);
		if (asusAuraUsbDevice == null)
		{
			t.Check("diagnostics/reinit-identified", ok: false);
			return;
		}
		asusAuraUsbDevice2 = new AsusAuraUsbDevice(world2.P, asusAuraUsbDevice.Layout, world2.Cand.OutputLen, asusAuraUsbDevice.Name, asusAuraUsbDevice.FieldLine, world2.C);
		Apply(world2, asusAuraUsbDevice2, FrameOut(world2, Solid(asusAuraUsbDevice2, Red)));
		asusAuraUsbDevice2.Reinit(RgbReinitReason.Resume);
		List<byte[]> list3 = Apply(world2, asusAuraUsbDevice2, FrameOut(world2, Solid(asusAuraUsbDevice2, Red)), 60000);
		t.Check("diagnostics/reinit-replays-existing-sequence", list3.Count == 10 && RgbSelftestRunner.Capture.Lines.Any((string s) => s.Contains("reinits=1 last_reinit=Resume")) && RgbSelftestRunner.Capture.Count("aura channel map") == 3);
		RgbHwIntent[] hw = Enumerable.Repeat(Hw(HwMode.Static, Green), asusAuraUsbDevice2.Zones.Count).ToArray();
		List<byte[]> list4 = Apply(world2, asusAuraUsbDevice2, HwOut(world2, hw));
		List<byte[]> list5 = Apply(world2, asusAuraUsbDevice2, HwOut(world2, hw), 60000);
		t.Eq("outcome/cached-hardware-unchanged", RgbFrameOutcome.CompletedUnchanged, asusAuraUsbDevice2.TakeFrameOutcome());
		Apply(world2, asusAuraUsbDevice2, new RgbOutput
		{
			Kind = RgbOutputKind.Frame,
			Frame = new Rgb8[1] { Red },
			Revision = ++world2.Rev
		});
		t.Eq("outcome/invalid-frame-not-completed", RgbFrameOutcome.Failed, asusAuraUsbDevice2.TakeFrameOutcome());
		t.Check("diagnostics/hardware-cache-and-completion", list4.Count == 6 && list5.Count == 0 && RgbSelftestRunner.Capture.Lines.Any((string s) => s.Contains("type=output channel=1 packets=2 completed=1 cache_skips=1") && s.Contains("last=Ok operation=hardware chunk=2 final_apply=False")));
		t.Check("diagnostics/bounded-lines-no-readback", RgbSelftestRunner.Capture.Lines.Where((string s) => s.StartsWith("aura ")).All((string s) => s.Length <= 1024) && world2.B.FeatureGetLog.Count == 0 && world2.B.InputGetLog.Count == 0 && world2.B.OutputLog.All((byte[] p) => p[1] != 82));
	}

	private void ProtocolEvidence(RgbTest t)
	{
		string root = Path.Combine(Path.GetTempPath(), "onyx--aura-protocol-" + Guid.NewGuid().ToString("N"));
		RgbDiagnosticJournal journalForTest = RgbLog.JournalForTest;
		RgbDiagnosticJournal journal = new RgbDiagnosticJournal(root, "helper-test", "fixture", manual: true, () => DateTime.UnixEpoch, "aura-protocol-fixture");
		try
		{
			RgbLog.JournalForTest = journal;
			World world = Make(6575, FwReply("AULA3-6K75-0207"), CfgReply(2, 2, 1));
			AsusAuraUsbDevice asusAuraUsbDevice = Identify(world);
			if (asusAuraUsbDevice == null)
			{
				t.Check("protocol/identified", ok: false);
				return;
			}
			AsusAuraUsbDevice asusAuraUsbDevice2 = new AsusAuraUsbDevice(world.P, asusAuraUsbDevice.Layout, world.Cand.OutputLen, asusAuraUsbDevice.Name, asusAuraUsbDevice.FieldLine, world.C);
			List<byte[]> list = Apply(world, asusAuraUsbDevice2, FrameOut(world, Solid(asusAuraUsbDevice2, Red)));
			string[] source = Evidence();
			t.Check("protocol/actual-entry-and-frame-are-distinct", list.Count == 10 && source.Any((string s) => s.Contains("type=entry channel=0 effect=0") && s.Contains("mode_cache=FF") && s.Contains("cache=mode cache_apply=1") && s.Contains("attempts=1 accepted=1 completed=1 cache_skips=0")) && source.Any((string s) => s.Contains("type=output channel=1 effect=1") && s.Contains("cache=frame cache_apply=1") && s.Contains("attempts=3 accepted=3 completed=1 cache_skips=0")) && source.All((string s) => s.Contains("physical_state=unverified")));
			int callCount = world.B.CallCount;
			int count = RgbSelftestRunner.Capture.Lines.Count;
			for (int num = 0; num < 120; num++)
			{
				Apply(world, asusAuraUsbDevice2, FrameOut(world, Solid(asusAuraUsbDevice2, Red)), 10);
			}
			t.Check("protocol/static-cache-keeps-traffic-and-general-log-silent", callCount == world.B.CallCount && count == RgbSelftestRunner.Capture.Lines.Count);
			Apply(world, asusAuraUsbDevice2, FrameOut(world, Solid(asusAuraUsbDevice2, Red)), 60000);
			source = Evidence();
			t.Check("protocol/cache-age-does-not-invent-new-transport-success", callCount == world.B.CallCount && source.Any((string s) => s.Contains("type=entry channel=0") && s.Contains("apply=122 revision=122") && s.Contains("mode_cache_age_ms=61200") && s.Contains("cache_apply=1 cache_age_ms=61200") && s.Contains("attempts=1 accepted=1 completed=1 cache_skips=121") && s.Contains("last_apply=1 last_generation=0")));
			world.H.SetPolicy(RgbPolicy.HoldGame);
			asusAuraUsbDevice2.Apply(FrameOut(world, Solid(asusAuraUsbDevice2, Blue)));
			JsonElement[] source2 = Rows();
			t.Check("protocol/held-refusal-is-visible-without-consuming-first-error", asusAuraUsbDevice2.TakeFrameOutcome() == RgbFrameOutcome.Held && callCount == world.B.CallCount && Evidence().Any((string s) => s.Contains("type=output channel=0") && s.Contains("last=Held operation=direct chunk=1 last_apply=123 last_generation=0") && s.Contains("first_non_ok=Held first_non_ok_apply=123") && s.Contains("first_failure=none")) && !source2.Any((JsonElement r) => r.GetProperty("kind").GetString() == "first_failure"));
			world.H.SetPolicy(RgbPolicy.Animate);
			Apply(world, asusAuraUsbDevice2, FrameOut(world, Solid(asusAuraUsbDevice2, Blue)));
			Apply(world, asusAuraUsbDevice2, FrameOut(world, Solid(asusAuraUsbDevice2, Blue)), 60000);
			source = Evidence();
			t.Check("protocol/later-success-keeps-refusal-separate-from-errors", source.Any((string s) => s.Contains("type=output channel=0") && s.Contains("last=Ok operation=direct chunk=1 last_apply=124 last_generation=0") && s.Contains("first_non_ok=Held first_non_ok_apply=123") && s.Contains("first_failure=none")) && !Rows().Any((JsonElement r) => r.GetProperty("kind").GetString() == "first_failure"));
			callCount = world.B.CallCount;
			asusAuraUsbDevice2.Reinit(RgbReinitReason.Resume);
			source = Evidence();
			t.Check("protocol/reinit-records-generation-with-zero-io", callCount == world.B.CallCount && source.Any((string s) => s.Contains("protocol reset") && s.Contains("generation=1 reason=Resume after_apply=125 revision=125") && s.Contains("mode_cache=invalidated frame_cache=invalidated writes=0")));
			List<byte[]> list2 = Apply(world, asusAuraUsbDevice2, FrameOut(world, Solid(asusAuraUsbDevice2, Blue)));
			source = Evidence();
			t.Check("protocol/reinit-refreshes-retained-state-before-next-window", list2.Count == list.Count && list2.Take(3).All((byte[] p) => p[1] == 53) && list2.Skip(3).All((byte[] p) => p[1] == 64) && source.Any((string s) => s.Contains("type=entry channel=0") && s.Contains("apply=126 revision=126 generation=1") && s.Contains("cache=mode cache_apply=126") && s.Contains("last_apply=126 last_generation=1")) && source.Any((string s) => s.Contains("type=output channel=0") && s.Contains("generation=1") && s.Contains("first_non_ok=Held first_non_ok_apply=123") && s.Contains("first_failure=none")));
			RgbHwIntent[] hw = Enumerable.Repeat(Hw(HwMode.Static, Green), asusAuraUsbDevice2.Zones.Count).ToArray();
			Apply(world, asusAuraUsbDevice2, HwOut(world, hw));
			t.Check("protocol/hardware-transition-refreshes-mode-and-cache-kind", Evidence().Any((string s) => s.Contains("type=output channel=1") && s.Contains("mode_cache=01") && s.Contains("cache=hardware cache_apply=127")));
			JsonElement[] source3 = Rows();
			t.Check("protocol/retention-is-small-private-and-hardware-read-free", source3.Count((JsonElement r) => r.GetProperty("kind").GetString() == "evidence" && r.GetProperty("category").GetString() == "protocol") == 9 && Evidence().Count((string s) => s.Contains("aura dark activation") && s.Contains("profile=none") && s.Contains("reason=firmware_unverified") && s.Contains("attempts=0 accepted=0")) == 1 && source3.Where((JsonElement r) => r.TryGetProperty("text", out var value) && value.GetString().Contains("aura protocol")).All((JsonElement r) => r.GetProperty("text").GetString().Length <= 1024) && !File.ReadAllText(Path.Combine(root, "rgb-diagnostics.jsonl")).Contains("{aura-sim}", StringComparison.Ordinal) && world.B.FeatureGetLog.Count == 0 && world.B.InputGetLog.Count == 0 && world.B.OutputLog.All((byte[] p) =>
			{
				byte b = p[1];
				bool flag = ((b == 56 || b == 63 || b == 82) ? true : false);
				return !flag;
			}));
			ProtocolErrorHistory(t, Rows, Evidence);
		}
		finally
		{
			RgbLog.JournalForTest = journalForTest;
			journal.Dispose();
			string[] array = new string[3] { "", ".tmp", ".previous" };
			foreach (string text in array)
			{
				File.Delete(Path.Combine(root, "rgb-diagnostics.jsonl" + text));
			}
			if (Directory.Exists(root))
			{
				Directory.Delete(root);
			}
		}
		string[] Evidence()
		{
			return (from r in Rows()
				where r.GetProperty("kind").GetString() == "evidence" && r.GetProperty("category").GetString() == "protocol"
				select r.GetProperty("text").GetString()).ToArray();
		}
		JsonElement[] Rows()
		{
			journal.Flush();
			string path = Path.Combine(root, "rgb-diagnostics.jsonl");
			if (!File.Exists(path))
			{
				(string, int) lastWriteFailure = journal.LastWriteFailure;
				throw new IOException("Protocol fixture journal write failed: " + (lastWriteFailure.Item1 ?? "unknown") + " hresult=" + lastWriteFailure.Item2);
			}
			return File.ReadLines(path).Select((string line) =>
			{
				using JsonDocument jsonDocument = JsonDocument.Parse(line);
				return jsonDocument.RootElement.Clone();
			}).ToArray();
		}
	}

	private void ProtocolErrorHistory(RgbTest t, Func<JsonElement[]> rows, Func<string[]> evidence)
	{
		TxResult[] array = new TxResult[9]
		{
			TxResult.Ok,
			TxResult.Held,
			TxResult.Busy,
			TxResult.RateLimited,
			TxResult.Aborted,
			TxResult.NotPermitted,
			TxResult.DeviceDisabled,
			TxResult.Denied,
			TxResult.SaveRefused
		};
		TxResult[] array2 = new TxResult[6]
		{
			TxResult.Nack,
			TxResult.Timeout,
			TxResult.BusError,
			TxResult.TransportClosed,
			TxResult.ShapeRefused,
			TxResult.ProgrammingError
		};
		t.Check("protocol-errors/expected-guards-do-not-classify-as-transport-faults", array.All((TxResult r) => !AsusAuraUsbDevice.IsProtocolError(r)));
		t.Check("protocol-errors/actual-results-and-explicit-exceptions-classify-as-errors", array2.All((TxResult r) => AsusAuraUsbDevice.IsProtocolError(r)) && AsusAuraUsbDevice.IsProtocolError(null, exception: true) && !AsusAuraUsbDevice.IsProtocolError(null));
		t.Check("protocol-errors/classification-covers-every-result", (from r in array.Concat(array2)
			orderby r
			select r).SequenceEqual(from r in Enum.GetValues<TxResult>()
			orderby r
			select r));
		World w = Make(6575, FwReply("AULA3-6K75-0207"), CfgReply(2, 2, 1));
		AsusAuraUsbDevice asusAuraUsbDevice = Identify(w);
		if (asusAuraUsbDevice == null)
		{
			t.Check("protocol-errors/identified", ok: false);
			return;
		}
		AsusAuraUsbDevice d = new AsusAuraUsbDevice(w.P, asusAuraUsbDevice.Layout, w.Cand.OutputLen, asusAuraUsbDevice.Name, asusAuraUsbDevice.FieldLine, w.C);
		Apply(w, d, FrameOut(w, Solid(d, Red)));
		int callCount = w.B.CallCount;
		w.H.SetPolicy(RgbPolicy.HoldGame);
		d.Apply(FrameOut(w, Solid(d, Blue)));
		t.Check("protocol-errors/refusal-does-not-admit-error-history", w.B.CallCount == callCount && d.TakeFrameOutcome() == RgbFrameOutcome.Held && !rows().Any((JsonElement r) =>
		{
			string text = r.GetProperty("kind").GetString();
			return (text == "first_failure" || text == "latest_failure") ? true : false;
		}) && evidence().Any((string s) => s.Contains("type=output channel=0") && s.Contains("first_non_ok=Held first_non_ok_apply=2") && s.Contains("first_failure=none")));
		w.H.SetPolicy(RgbPolicy.Animate);
		w.B.OnOutput = (byte[] p) =>
		{
			if (p[1] == 64)
			{
				throw new IOException("fixture actual transport error");
			}
		};
		t.Throws<IOException>("protocol-errors/actual-error-preserves-original-exception", () =>
		{
			Apply(w, d, FrameOut(w, Solid(d, Blue)));
		});
		t.Check("protocol-errors/first-actual-error-not-masked-by-prior-refusal", rows().Any((JsonElement r) => r.GetProperty("kind").GetString() == "first_failure" && r.GetProperty("category").GetString() == "protocol" && r.GetProperty("text").GetString().Contains("type=output channel=0") && r.GetProperty("text").GetString().Contains("first_non_ok=Held first_non_ok_apply=2") && r.GetProperty("text").GetString().Contains("first_failure=exception first_failure_operation=direct first_failure_chunk=1 first_failure_apply=3") && r.GetProperty("text").GetString().Contains("first_failure_exception=IOException")));
		t.Throws<IOException>("protocol-errors/second-actual-error-preserves-original-exception", () =>
		{
			Apply(w, d, FrameOut(w, Solid(d, Blue)));
		});
		t.Check("protocol-errors/each-actual-error-refreshes-inside-reported-window", rows().Any((JsonElement r) => r.GetProperty("kind").GetString() == "latest_failure" && r.GetProperty("category").GetString() == "protocol" && r.GetProperty("occurrences").GetInt64() == 2 && r.GetProperty("text").GetString().Contains("type=output channel=0") && r.GetProperty("text").GetString().Contains("last=exception operation=direct chunk=1 last_apply=4") && r.GetProperty("text").GetString().Contains("first_failure_apply=3")));
		w.B.OnOutput = null;
		List<byte[]> list = Apply(w, d, FrameOut(w, Solid(d, Blue)));
		List<byte[]> list2 = Apply(w, d, FrameOut(w, Solid(d, Blue)), 60000);
		t.Check("protocol-errors/recovery-keeps-first-actual-error-and-first-refusal", evidence().Any((string s) => s.Contains("type=output channel=0") && s.Contains("last=Ok operation=direct chunk=1 last_apply=5") && s.Contains("first_non_ok=Held first_non_ok_apply=2") && s.Contains("first_failure_apply=3") && s.Contains("first_failure_exception=IOException")) && rows().Any((JsonElement r) => r.GetProperty("kind").GetString() == "first_failure" && r.GetProperty("text").GetString().Contains("type=output channel=0") && r.GetProperty("text").GetString().Contains("last_apply=3")));
		t.Check("protocol-errors/only-next-owned-output-replays-no-probes-or-extra-commands", list.Count == 7 && list2.Count == 0 && w.B.FeatureGetLog.Count == 0 && w.B.InputGetLog.Count == 0 && w.B.OutputLog.All((byte[] p) =>
		{
			switch (p[1])
			{
			case 53:
			case 64:
			case 130:
			case 176:
				return true;
			default:
				return false;
			}
		}));
	}

	private void PartialHardwareReturn(RgbTest t)
	{
		World w = Make(6575, FwReply("AULA3-6K75-0207"), CfgReply(2, 2, 1));
		AsusAuraUsbDevice asusAuraUsbDevice = Identify(w);
		if (asusAuraUsbDevice == null)
		{
			t.Check("cache-partial/identified", ok: false);
			return;
		}
		AsusAuraUsbDevice asusAuraUsbDevice2 = new AsusAuraUsbDevice(w.P, asusAuraUsbDevice.Layout, w.Cand.OutputLen, asusAuraUsbDevice.Name, asusAuraUsbDevice.FieldLine, w.C);
		Apply(w, asusAuraUsbDevice2, FrameOut(w, Solid(asusAuraUsbDevice2, Red)));
		int count = w.B.OutputLog.Count;
		w.B.OnOutput = (byte[] p) =>
		{
			if (p[1] == 53 && p[5] != byte.MaxValue)
			{
				w.H.SetPolicy(RgbPolicy.HoldGame);
			}
		};
		w.C.Advance(200L);
		asusAuraUsbDevice2.Apply(HwOut(w, Enumerable.Repeat(Hw(HwMode.Static, Green), asusAuraUsbDevice2.Zones.Count).ToArray()));
		byte[][] array = w.B.OutputLog.Skip(count).ToArray();
		t.Check("cache-partial/35-accepted-36-held-stops-without-retry", array.Length == 1 && array[0][1] == 53 && array[0][5] == 1 && asusAuraUsbDevice2.TakeFrameOutcome() == RgbFrameOutcome.Partial && w.P.Health == DeviceHealthState.Active);
		int callCount = w.B.CallCount;
		asusAuraUsbDevice2.Apply(FrameOut(w, Solid(asusAuraUsbDevice2, Red)));
		t.Check("cache-partial/held-return-does-not-write-or-recover-permission", w.B.CallCount == callCount && asusAuraUsbDevice2.TakeFrameOutcome() == RgbFrameOutcome.Held);
		w.H.SetPolicy(RgbPolicy.Animate);
		w.B.OnOutput = null;
		List<byte[]> list = Apply(w, asusAuraUsbDevice2, FrameOut(w, Solid(asusAuraUsbDevice2, Red)));
		t.Check("cache-partial/same-direct-frame-is-replayed-after-partial-hardware", list.Count == 2 && list[0][1] == 53 && list[0][2] == 0 && list[0][5] == byte.MaxValue && list[1][1] == 64 && list[1][2] == 132 && list[1][5] == Red.R && asusAuraUsbDevice2.TakeFrameOutcome() == RgbFrameOutcome.CompletedChanged);
		t.Eq("cache-partial/replayed-frame-caches-only-after-completion", 0, Apply(w, asusAuraUsbDevice2, FrameOut(w, Solid(asusAuraUsbDevice2, Red))).Count);
		List<byte[]> list2 = Apply(w, asusAuraUsbDevice2, HwOut(w, Enumerable.Repeat(Hw(HwMode.Static, Green), asusAuraUsbDevice2.Zones.Count).ToArray()));
		list = Apply(w, asusAuraUsbDevice2, FrameOut(w, Solid(asusAuraUsbDevice2, Red)));
		t.Check("cache-partial/healthy-hardware-to-same-direct-keeps-full-sequence", list2.Count == 6 && list.Count == 10 && list.Take(3).All((byte[] p) => p[1] == 53) && list.Skip(3).All((byte[] p) => p[1] == 64));
		t.Check("cache-partial/no-probes-save-or-new-mode-command", w.B.OutputLog.All((byte[] p) =>
		{
			switch (p[1])
			{
			case 53:
			case 54:
			case 64:
			case 130:
			case 176:
				return true;
			default:
				return false;
			}
		}) && w.B.FeatureGetLog.Count == 0 && w.B.InputGetLog.Count == 0);
	}

	private void ExceptionCacheReturn(RgbTest t)
	{
		string[] array = new string[3] { "direct", "hardware", "entry" };
		foreach (string scenario in array)
		{
			World w = Make(6575, FwReply("AULA3-6K75-0207"), CfgReply(2, 2, 1));
			AsusAuraUsbDevice asusAuraUsbDevice = Identify(w);
			if (asusAuraUsbDevice == null)
			{
				t.Check("cache-exception/" + scenario + "-identified", ok: false);
				continue;
			}
			AsusAuraUsbDevice d = new AsusAuraUsbDevice(w.P, asusAuraUsbDevice.Layout, w.Cand.OutputLen, asusAuraUsbDevice.Name, asusAuraUsbDevice.FieldLine, w.C);
			Apply(w, d, FrameOut(w, Solid(d, Red)));
			RgbHwIntent[] green = Enumerable.Repeat(Hw(HwMode.Static, Green), d.Zones.Count).ToArray();
			if (scenario == "entry")
			{
				Apply(w, d, HwOut(w, green));
			}
			bool thrown = false;
			w.B.OnOutput = (byte[] p) =>
			{
				bool num;
				if (!(scenario == "direct"))
				{
					num = p[1] == 53;
				}
				else
				{
					if (p[1] != 64)
					{
						return;
					}
					num = (p[2] & 0x7F) == 0;
				}
				if (num && !thrown)
				{
					thrown = true;
					throw new IOException("fixture partial write");
				}
			};
			t.Throws<IOException>("cache-exception/" + scenario + "-original-exception-preserved", () =>
			{
				Apply(w, d, (scenario == "hardware") ? HwOut(w, green) : FrameOut(w, Solid(d, Blue)));
			});
			RgbFrameOutcome rgbFrameOutcome = d.TakeFrameOutcome();
			bool flag = w.B.FeatureGetLog.Count == 0 && w.B.InputGetLog.Count == 0;
			w.B.OnOutput = null;
			List<byte[]> list = Apply(w, d, (scenario == "entry") ? HwOut(w, green) : FrameOut(w, Solid(d, Red)));
			string text = scenario;
			bool flag2;
			if (text == "direct")
			{
				flag2 = list.Count == 4 && list.All((byte[] p) => p[1] == 64) && Enumerable.Count(list, (byte[] p) => (p[2] & 0x7F) == 0) == 3;
			}
			else
			{
				flag2 = ((!(text == "hardware")) ? (list.Count == 2 && list[0][1] == 53 && list[0][5] == 1 && list[1][1] == 54) : (list.Count == 2 && list[0][1] == 53 && list[0][5] == byte.MaxValue && list[1][1] == 64));
			}
			bool flag3 = flag2;
			t.Check("cache-exception/" + scenario + "-next-owned-output-reestablishes-lost-shadow", (thrown & flag3 & flag) && w.P.Health == DeviceHealthState.Active && rgbFrameOutcome == (RgbFrameOutcome)((scenario == "direct") ? 3 : 6));
			t.Check("cache-exception/" + scenario + "-transport-exception-is-not-success", RgbSelftestRunner.Capture.Lines.Any((string s) => s.Contains("aura channel timing") && s.Contains("last=exception") && s.Contains("operation=" + ((scenario == "direct") ? "direct" : ((scenario == "hardware") ? "hardware" : "entry")))));
		}
	}

	private void FirmwareSaveRefused(RgbTest t)
	{
		World world = Make(6575, FwReply("AULA3-AR32-0309"), CfgReply(3, 3, 1));
		AsusAuraUsbDevice asusAuraUsbDevice = Identify(world);
		t.Check("save-refusal/exact-owner-discovery-only", asusAuraUsbDevice != null && world.B.OutputLog.Count == 2);
		if (asusAuraUsbDevice != null)
		{
			byte[] array = AsusAuraUsbPackets.Request(63, world.Cand.OutputLen);
			array[2] = 85;
			byte[] array2 = AsusAuraUsbPackets.Effect(0, 0, shutdown: true, world.Cand.OutputLen);
			t.Check("save-refusal/shutdown-colour-vector", AsusAuraUsbPackets.TryEffectColour(0, new Rgb8[3], shutdown: true, world.Cand.OutputLen, out byte[] packet));
			int callCount = world.B.CallCount;
			byte[][] array3 = new byte[3][] { array, array2, packet };
			foreach (byte[] array4 in array3)
			{
				t.Eq("save-refusal/ordinary-packet-" + array4[1], TxResult.SaveRefused, world.P.Send(HidReportKind.Output, array4));
			}
			t.Check("save-refusal/no-backend-call", world.B.CallCount == callCount && world.B.OutputLog.Count == 2);
			world.H.SetPolicy(RgbPolicy.HoldGame);
			world.P.BeginBurst(900L);
			array3 = new byte[3][] { array, array2, packet };
			foreach (byte[] array5 in array3)
			{
				t.Eq("save-refusal/hold-burst-packet-" + array5[1], TxResult.SaveRefused, world.P.Send(HidReportKind.Output, array5));
			}
			world.P.EndBurst();
			world.H.SetPolicy(RgbPolicy.Animate);
			t.Eq("save-refusal/hold-burst-no-backend-call", callCount, world.B.CallCount);
			int count = world.B.OutputLog.Count;
			List<byte[]> list = Apply(world, asusAuraUsbDevice, FrameOut(world, Solid(asusAuraUsbDevice, Red)));
			List<byte[]> list2 = Apply(world, asusAuraUsbDevice, new RgbOutput
			{
				Kind = RgbOutputKind.Off,
				Revision = ++world.Rev
			});
			asusAuraUsbDevice.Reinit(RgbReinitReason.Resume);
			List<byte[]> list3 = Apply(world, asusAuraUsbDevice, FrameOut(world, Solid(asusAuraUsbDevice, Green)));
			byte[][] array6 = world.B.OutputLog.Skip(count).ToArray();
			t.Check("save-refusal/volatile-frame-off-resume-still-work", list.Count > 0 && list2.Count > 0 && list3.Count > 0 && world.P.Health == DeviceHealthState.Active);
			t.Check("save-refusal/runtime-no-commit-or-shutdown-preset", array6.Length != 0 && array6.All((byte[] p) => p[1] != 63 && p[1] != 82 && ((p[1] != 53 && p[1] != 54) || p[4] == 0)));
		}
	}

	private World Make(ushort pid, byte[]? fw, byte[]? cfg, RgbPolicy policy = RgbPolicy.Animate, HidCandidate? cand = null)
	{
		World w = new World();
		w.H.SetPolicy(policy);
		w.Cand = cand ?? Cand(pid, 65394, 161);
		w.B = new SimHidBackend(w.T, w.Cand);
		w.P = new HidPort(w.B, new AsusAuraUsbFamily().IdentityPolicy(in w.Cand), w.H, w.C, "aura:" + pid.ToString("x4") + ":0");
		w.Ctx = new RgbDriverContext
		{
			Clock = w.C,
			Host = RgbHostKind.Helper,
			Hold = w.H
		};
		w.Fw = fw;
		w.Cfg = cfg;
		w.B.OnOutput = (byte[] pkt) =>
		{
			if (pkt.Length >= 2 && pkt[0] == 236)
			{
				if (pkt[1] == 130 && w.Fw != null)
				{
					w.B.InputQueue.Enqueue(w.Fw);
				}
				if (pkt[1] == 176 && w.Cfg != null)
				{
					w.B.InputQueue.Enqueue(w.Cfg);
				}
			}
		};
		_all.Add(w.B);
		RgbLog.ResetLatchesForTest();
		RgbSelftestRunner.Capture.Clear();
		return w;
	}

	private static AsusAuraUsbDevice? Identify(World w, RgbPlatformFacts? facts = null)
	{
		return new AsusAuraUsbFamily().Identify(w.P, in w.Cand, facts ?? OwnerFacts, w.Ctx) as AsusAuraUsbDevice;
	}

	private static List<byte[]> Apply(World w, IRgbDevice d, RgbOutput o, int advanceMs = 200)
	{
		int count = w.B.OutputLog.Count;
		w.C.Advance(advanceMs);
		if (d.Port.BeginBurst(o.Revision))
		{
			try
			{
				d.Apply(o);
			}
			finally
			{
				d.Port.EndBurst();
			}
		}
		return w.B.OutputLog.Skip(count).ToList();
	}

	private static RgbOutput FrameOut(World w, Rgb8[] frame)
	{
		return new RgbOutput
		{
			Kind = RgbOutputKind.Frame,
			Frame = frame,
			Streaming = true,
			Revision = ++w.Rev
		};
	}

	private static RgbOutput HwOut(World w, params RgbHwIntent[] hw)
	{
		return new RgbOutput
		{
			Kind = RgbOutputKind.Hw,
			Hw = hw,
			Revision = ++w.Rev
		};
	}

	private static RgbHwIntent Hw(HwMode m, Rgb8 c, int bright = 100)
	{
		return new RgbHwIntent(m, c, 50, bright);
	}

	private static Rgb8[] Solid(IRgbDevice d, Rgb8 c)
	{
		return Enumerable.Repeat(c, d.Zones.Sum((RgbZone z) => z.LedCount)).ToArray();
	}

	private static string Zones(IRgbDevice? d)
	{
		if (d != null)
		{
			return string.Join(",", d.Zones.Select((RgbZone z) => z.Group.ToString() + ":" + z.Kind.ToString() + ":" + z.Index + ":" + z.LedCount));
		}
		return "null";
	}

	private static byte[] FwReply(string s)
	{
		byte[] array = new byte[65];
		array[0] = 236;
		array[1] = 2;
		byte[] bytes = Encoding.ASCII.GetBytes(s);
		Array.Copy(bytes, 0, array, 2, Math.Min(16, bytes.Length));
		return array;
	}

	private static byte[] CfgReply(int argb, int total, int rgb12v)
	{
		byte[] array = new byte[65];
		array[0] = 236;
		array[1] = 48;
		array[6] = (byte)argb;
		array[31] = (byte)total;
		array[33] = (byte)rgb12v;
		return array;
	}

	private static byte[] Bytes(string hex, int len)
	{
		string[] array = hex.Split(' ', StringSplitOptions.RemoveEmptyEntries);
		byte[] array2 = new byte[len];
		for (int i = 0; i < array.Length && i < len; i++)
		{
			array2[i] = Convert.ToByte(array[i], 16);
		}
		return array2;
	}

	private static string Pad(string lead, int len = 65)
	{
		return RgbTest.ToHex(Bytes(lead, len));
	}

	private static string Rep(string s, int n)
	{
		return string.Concat(Enumerable.Repeat(s, n));
	}

	private static byte[] At(List<byte[]> list, int i)
	{
		if (i < 0 || i >= list.Count)
		{
			return Array.Empty<byte>();
		}
		return list[i];
	}

	private static byte[] DarkConfig()
	{
		byte[] array = Bytes("EC 30", 65);
		Convert.FromHexString("101F03010000783C00010000783C00010000783C0000000000000003060301F400000000000000000000000000000000000000000000000000000000").CopyTo(array, 4);
		return array;
	}

	private World DarkWorld(RgbPolicy policy = RgbPolicy.Animate)
	{
		return Make(6575, FwReply("AULA3-AR32-0309"), DarkConfig(), policy);
	}

	private static int EnableCount(IEnumerable<byte[]> packets)
	{
		return packets.Count((byte[] p) => p[1] == 56);
	}

	private void DarkActivation(RgbTest t)
	{
		World world = DarkWorld();
		AsusAuraUsbDevice asusAuraUsbDevice = Identify(world);
		t.Check("dark/discovery-two-queries-only", asusAuraUsbDevice != null && world.B.OutputLog.Count == 2 && EnableCount(world.B.OutputLog) == 0 && asusAuraUsbDevice.FieldLine.Contains("dark_compatibility=verified_pair") && asusAuraUsbDevice.FieldLine.Contains("dark_state=unknown"));
		if (asusAuraUsbDevice == null)
		{
			return;
		}
		List<byte[]> list = Apply(world, asusAuraUsbDevice, FrameOut(world, Solid(asusAuraUsbDevice, Red)));
		int ok;
		if (list.Count == 16 && list.Take(4).All((byte[] p) => p[1] == 53) && list.Skip(4).Take(10).All((byte[] p) => p[1] == 64))
		{
			if (list[list.Count - 2].SequenceEqual(Bytes("EC 38 01 01", 65)))
			{
				if (list[list.Count - 1].SequenceEqual(Bytes("EC 38 00 01", 65)))
				{
					ok = ((asusAuraUsbDevice.TakeFrameOutcome() == RgbFrameOutcome.CompletedChanged) ? 1 : 0);
					goto IL_0154;
				}
			}
		}
		ok = 0;
		goto IL_0154;
		IL_03ab:
		int ok2;
		t.Check("dark/user-header-lengths-preserved-before-pair", (byte)ok2 != 0);
		DarkCompatibility(t);
		DarkPolicy(t, asusAuraUsbDevice.Layout);
		DarkLifecycle(t);
		DarkCancellation(t);
		DarkFailures(t);
		DarkPendingIo(t);
		t.Check("dark/no-save-headergen-feature-or-readback", _all.All((SimHidBackend b) => b.OutputLog.All((byte[] p) => p[1] != 63 && p[1] != 82 && ((p[1] != 53 && p[1] != 54) || p[4] == 0))) && world.B.FeatureSetLog.Count == 0 && world.B.FeatureGetLog.Count == 0 && world.B.InputGetLog.Count == 0);
		return;
		IL_0154:
		t.Check("dark/tested-order-complete-frame-before-exact-pair", (byte)ok != 0);
		List<byte[]> list2 = Apply(world, asusAuraUsbDevice, FrameOut(world, Solid(asusAuraUsbDevice, Red)));
		List<byte[]> list3 = Apply(world, asusAuraUsbDevice, FrameOut(world, Solid(asusAuraUsbDevice, Blue)));
		t.Check("dark/cached-static-silent-animation-no-enable-repeat", list2.Count == 0 && list3.Count == 10 && list3.All((byte[] p) => p[1] == 64) && EnableCount(world.B.OutputLog) == 2);
		t.Check("dark/evidence-transport-not-physical-success", RgbSelftestRunner.Capture.Lines.Any((string s) => s.Contains("aura dark activation") && s.Contains("stage=transport_complete") && s.Contains("attempts=2 accepted=2") && s.Contains("physical_state=unverified") && s.Contains("dark_state=unknown") && s.Contains("explicit_save=false")));
		World w = DarkWorld();
		AsusAuraUsbDevice d = Identify(w, new RgbPlatformFacts(SimSmbios.Build("ASUSTeK COMPUTER INC.", "ASUS same-controller test board")));
		t.Check("dark/shared-controller-not-board-name-allowlist", EnableCount(Apply(w, d, FrameOut(w, Solid(d, Green)))) == 2);
		World world2 = DarkWorld();
		world2.Ctx = new RgbDriverContext
		{
			Clock = world2.C,
			Host = RgbHostKind.Helper,
			Hold = world2.H,
			ArgbLeds = (string _, int i) => (new int[3] { 16, 15, 120 })[i]
		};
		AsusAuraUsbDevice asusAuraUsbDevice2 = Identify(world2);
		List<byte[]> list4 = Apply(world2, asusAuraUsbDevice2, FrameOut(world2, Solid(asusAuraUsbDevice2, Blue)));
		if (asusAuraUsbDevice2.Layout.HeaderLeds.SequenceEqual(new int[3] { 16, 15, 120 }) && list4.Count == 15 && EnableCount(list4) == 2)
		{
			if (list4[list4.Count - 3][1] == 64)
			{
				if ((list4[list4.Count - 3][2] & 0x80) != 0)
				{
					ok2 = ((list4[list4.Count - 3][3] == 100) ? 1 : 0);
					goto IL_03ab;
				}
			}
		}
		ok2 = 0;
		goto IL_03ab;
	}

	private void DarkCompatibility(RgbTest t)
	{
		List<(string, HidCandidate, string, byte[], string)> list = new List<(string, HidCandidate, string, byte[], string)>();
		foreach (ushort item in AsusAuraUsbIds.AllowedPids.Where((ushort p) => p != 6575))
		{
			list.Add(("pid-" + item.ToString("x4"), Cand(item, 65394, 161), "AULA3-AR32-0309", DarkConfig(), "controller_unverified"));
		}
		string[] array = new string[3] { "AULA3-AR32-0207", "AULA3-AR32-0310", "AULA3-6K75-0207" };
		foreach (string text in array)
		{
			list.Add(("fw-" + text, Cand(6575, 65394, 161), text, DarkConfig(), "firmware_unverified"));
		}
		list.Add(("fallback", Cand(6575, 65280, 1), "AULA3-AR32-0309", DarkConfig(), "descriptor_unverified"));
		list.Add(("interface", Cand(6575, 65394, 161, 0), "AULA3-AR32-0309", DarkConfig(), "descriptor_unverified"));
		list.Add(("input-caps", Cand(6575, 65394, 161, 2, 66), "AULA3-AR32-0309", DarkConfig(), "descriptor_unverified"));
		list.Add(("output-caps", Cand(6575, 65394, 161, 2, 65, 66), "AULA3-AR32-0309", DarkConfig(), "descriptor_unverified"));
		list.Add(("feature-caps", Cand(6575, 65394, 161) with
		{
			FeatureLen = 65
		}, "AULA3-AR32-0309", DarkConfig(), "descriptor_unverified"));
		byte[] array2 = DarkConfig();
		array2[10] ^= 1;
		list.Add(("table-byte", Cand(6575, 65394, 161), "AULA3-AR32-0309", array2, "table_unverified"));
		list.Add(("counts", Cand(6575, 65394, 161), "AULA3-AR32-0309", CfgReply(2, 2, 1), "table_unverified"));
		foreach (var item2 in list)
		{
			World w = Make(item2.Item2.Pid, FwReply(item2.Item3), item2.Item4, RgbPolicy.Animate, item2.Item2);
			AsusAuraUsbDevice asusAuraUsbDevice = Identify(w);
			List<byte[]> list2 = ((asusAuraUsbDevice == null) ? new List<byte[]>() : Apply(w, asusAuraUsbDevice, FrameOut(w, Solid(asusAuraUsbDevice, Red))));
			t.Check("dark/guard-" + item2.Item1, asusAuraUsbDevice != null && asusAuraUsbDevice.Layout.DarkProfile == null && asusAuraUsbDevice.FieldLine.Contains("dark_compatibility=" + item2.Item5) && list2.Count > 0 && EnableCount(list2) == 0);
		}
		AuraUsbParse auraUsbParse = AsusAuraUsbConfig.ParseReply(AuraUsbGen.B, DarkConfig(), "AULA3-AR32-0309", "ROG STRIX Z890-F GAMING WIFI");
		t.Check("dark/wrong-vid-and-overridden-table-refused", AsusAuraUsbDarkProfile.Select(Cand(6575, 65394, 161) with
		{
			Vid = 4660
		}, "AULA3-AR32-0309", auraUsbParse, out string reason) == null && AsusAuraUsbDarkProfile.Select(Cand(6575, 65394, 161), "AULA3-AR32-0309", auraUsbParse with
		{
			OverrideKey = "fixture"
		}, out reason) == null);
	}

	private static void DarkPolicy(RgbTest t, AuraUsbLayout verified)
	{
		AsusAuraUsbActivePolicy policy = new AsusAuraUsbActivePolicy(verified, 65);
		byte[] a = Bytes("EC 38 01 01", 65);
		byte[] array = Bytes("EC 38 00 01", 65);
		t.Check("dark/policy-exact-pair-config-class", policy.Allows(HidReportKind.Output, a, out HidRateClass rate, out string reason) && rate == HidRateClass.Config && policy.Allows(HidReportKind.Output, array, out HidRateClass rate2, out reason));
		List<byte[]> list = new List<byte[]>
		{
			Bytes("EC 38 01 00", 65),
			Bytes("EC 38 00 00", 65),
			Bytes("EC 38 02 01", 65),
			Bytes("EC 38 01 02", 65),
			Bytes("ED 38 01 01", 65),
			Bytes("EC 38 01 01", 64),
			Bytes("EC 38 01 01", 66)
		};
		for (int i = 4; i < 65; i++)
		{
			byte[] array2 = a.ToArray();
			array2[i] = 1;
			list.Add(array2);
		}
		t.Check("dark/policy-reject-disable-malformed-and-all-tail-bytes", list.All((byte[] p) => !policy.Allows(HidReportKind.Output, p, out HidRateClass _, out string _)));
		t.Check("dark/policy-no-feature-or-identity-bypass", !policy.Allows(HidReportKind.FeatureSet, a, out rate2, out reason) && !new AsusAuraUsbIdentityPolicy(65).Allows(HidReportKind.Output, a, out rate2, out reason));
		t.Check("dark/policy-capability-layout-and-caps-guard", new AuraUsbLayout[5]
		{
			verified with
			{
				DarkProfile = null
			},
			verified with
			{
				Gen = AuraUsbGen.A
			},
			verified with
			{
				Onboard = 3
			},
			verified with
			{
				Rgb12v = 2
			},
			verified with
			{
				ArgbHeaders = 2
			}
		}.All((AuraUsbLayout l) => !new AsusAuraUsbActivePolicy(l, 65).Allows(HidReportKind.Output, a, out HidRateClass _, out string _)) && !new AsusAuraUsbActivePolicy(verified, 66).Allows(HidReportKind.Output, Bytes("EC 38 01 01", 66), out rate2, out reason));
	}

	private void DarkLifecycle(RgbTest t)
	{
		World world = DarkWorld();
		AsusAuraUsbDevice asusAuraUsbDevice = Identify(world);
		List<byte[]> first = Apply(world, asusAuraUsbDevice, new RgbOutput
		{
			Kind = RgbOutputKind.Off,
			Revision = ++world.Rev
		});
		List<byte[]> second = Apply(world, asusAuraUsbDevice, FrameOut(world, Solid(asusAuraUsbDevice, Rgb8.Black)));
		List<byte[]> list = Apply(world, asusAuraUsbDevice, FrameOut(world, new Rgb8[1] { Red }));
		t.Check("dark/off-black-invalid-never-enable", EnableCount(first.Concat(second).Concat(list)) == 0 && list.Count == 0);
		t.Check("dark/initial-black-does-not-consume-first-lit-activation", EnableCount(Apply(world, asusAuraUsbDevice, FrameOut(world, Solid(asusAuraUsbDevice, Red)))) == 2);
		RgbReinitReason[] array = new RgbReinitReason[4]
		{
			RgbReinitReason.Resume,
			RgbReinitReason.ReOwn,
			RgbReinitReason.Takeover,
			RgbReinitReason.Reenumerated
		};
		for (int i = 0; i < array.Length; i++)
		{
			RgbReinitReason reason = array[i];
			int sendCount = world.B.SendCount;
			asusAuraUsbDevice.Reinit(reason);
			bool flag = world.B.SendCount == sendCount;
			List<byte[]> packets = Apply(world, asusAuraUsbDevice, FrameOut(world, Solid(asusAuraUsbDevice, Red)));
			List<byte[]> packets2 = Apply(world, asusAuraUsbDevice, FrameOut(world, Solid(asusAuraUsbDevice, Blue)));
			t.Check("dark/reinit-" + reason.ToString() + "-one-pair-no-reset-io", flag && EnableCount(packets) == 2 && EnableCount(packets2) == 0);
		}
		asusAuraUsbDevice.Reinit(RgbReinitReason.GameEdge);
		t.Check("dark/game-edge-cache-replay-no-extra-pair", EnableCount(Apply(world, asusAuraUsbDevice, FrameOut(world, Solid(asusAuraUsbDevice, Red)))) == 0);
		List<byte[]> packets3 = Apply(world, asusAuraUsbDevice, new RgbOutput
		{
			Kind = RgbOutputKind.Off,
			Revision = ++world.Rev
		});
		t.Check("dark/explicit-off-on-rearms-only-after-lit-frame", EnableCount(packets3) == 0 && EnableCount(Apply(world, asusAuraUsbDevice, FrameOut(world, Solid(asusAuraUsbDevice, Green)))) == 2);
		World w = DarkWorld();
		AsusAuraUsbDevice asusAuraUsbDevice2 = Identify(w);
		t.Check("dark/hardware-output-does-not-use-unproven-order", EnableCount(Apply(w, asusAuraUsbDevice2, HwOut(w, Enumerable.Repeat(Hw(HwMode.Rainbow, White), asusAuraUsbDevice2.Zones.Count).ToArray()))) == 0);
		RgbPolicy[] array2 = new RgbPolicy[2]
		{
			RgbPolicy.HoldGame,
			RgbPolicy.HoldNoLease
		};
		for (int i = 0; i < array2.Length; i++)
		{
			RgbPolicy policy = array2[i];
			World world2 = DarkWorld(policy);
			AsusAuraUsbDevice d = Identify(world2);
			List<byte[]> packets4 = Apply(world2, d, FrameOut(world2, Solid(d, Red)));
			world2.H.SetPolicy(RgbPolicy.Animate);
			List<byte[]> packets5 = Apply(world2, d, FrameOut(world2, Solid(d, Red)));
			t.Check("dark/" + policy.ToString() + "-burst-cannot-enable-but-owned-frame-can", EnableCount(packets4) == 0 && EnableCount(packets5) == 2);
		}
		World world3 = DarkWorld();
		AsusAuraUsbDevice asusAuraUsbDevice3 = Identify(world3);
		AsusAuraUsbDevice d2 = new AsusAuraUsbDevice(world3.P, asusAuraUsbDevice3.Layout, 65, asusAuraUsbDevice3.Name, asusAuraUsbDevice3.FieldLine, world3.C);
		t.Check("dark/missing-live-authority-fails-closed", EnableCount(Apply(world3, d2, FrameOut(world3, Solid(d2, Red)))) == 0);
		World world4 = DarkWorld();
		AsusAuraUsbDevice asusAuraUsbDevice4 = Identify(world4);
		int sendCount2 = world4.B.SendCount;
		asusAuraUsbDevice4.Close();
		asusAuraUsbDevice4.Apply(FrameOut(world4, Solid(asusAuraUsbDevice4, Red)));
		t.Check("dark/close-never-reopens-or-enables", world4.B.SendCount == sendCount2 && asusAuraUsbDevice4.TakeFrameOutcome() == RgbFrameOutcome.Failed);
	}

	private void DarkCancellation(RgbTest t)
	{
		string[] array = new string[2] { "frame", "pair" };
		foreach (string point in array)
		{
			bool[] array2 = new bool[2] { false, true };
			for (int j = 0; j < array2.Length; j++)
			{
				bool bounce = array2[j];
				World w = DarkWorld();
				AsusAuraUsbDevice asusAuraUsbDevice = Identify(w);
				bool hit = false;
				w.B.OnOutput = (byte[] p) =>
				{
					if (!hit && !((point == "pair") ? (p[1] != 56) : (p[1] != 64)))
					{
						hit = true;
						w.H.SetPolicy(RgbPolicy.HoldNoLease);
						if (bounce)
						{
							w.H.SetPolicy(RgbPolicy.Animate);
						}
					}
				};
				List<byte[]> packets = Apply(w, asusAuraUsbDevice, FrameOut(w, Solid(asusAuraUsbDevice, Red)));
				RgbFrameOutcome rgbFrameOutcome = asusAuraUsbDevice.TakeFrameOutcome();
				w.H.SetPolicy(RgbPolicy.Animate);
				w.B.OnOutput = null;
				List<byte[]> packets2 = Apply(w, asusAuraUsbDevice, FrameOut(w, Solid(asusAuraUsbDevice, Red)));
				t.Check("dark/authority-" + point + "-bounce-" + bounce, hit && EnableCount(packets) == ((point == "pair") ? 1 : 0) && rgbFrameOutcome == RgbFrameOutcome.Partial && EnableCount(packets2) == ((!(point == "pair")) ? 2 : 0));
			}
		}
		World world = DarkWorld();
		AsusAuraUsbDevice cd = Identify(world);
		world.B.OnOutput = (byte[] p) =>
		{
			if (p[1] == 56)
			{
				cd.Close();
			}
		};
		List<byte[]> packets3 = Apply(world, cd, FrameOut(world, Solid(cd, Red)));
		t.Check("dark/closed-between-pair-no-second-backend-write", EnableCount(packets3) == 1 && world.B.Disposed && cd.TakeFrameOutcome() == RgbFrameOutcome.Partial);
	}

	private void DarkFailures(RgbTest t)
	{
		string[] array = new string[3] { "frame", "first-enable", "second-enable" };
		foreach (string text in array)
		{
			bool[] array2 = new bool[2] { false, true };
			for (int j = 0; j < array2.Length; j++)
			{
				bool flag = array2[j];
				World w = DarkWorld();
				AsusAuraUsbDevice asusAuraUsbDevice = Identify(w);
				int offset;
				if (text == "frame")
				{
					offset = 6;
				}
				else
				{
					offset = ((text == "first-enable") ? 15 : 16);
				}
				int mark = w.B.OutputLog.Count;
				if (!flag)
				{
					w.B.FailAt.Add(w.B.CallCount + offset);
				}
				else
				{
					w.B.OnOutput = (byte[] _) =>
					{
						if (w.B.OutputLog.Count - mark == offset)
						{
							throw new IOException("fixture native completion unknown");
						}
					};
				}
				bool flag2 = false;
				try
				{
					Apply(w, asusAuraUsbDevice, FrameOut(w, Solid(asusAuraUsbDevice, Red)));
				}
				catch (IOException)
				{
					flag2 = true;
				}
				RgbFrameOutcome rgbFrameOutcome = asusAuraUsbDevice.TakeFrameOutcome();
				int num = EnableCount(w.B.OutputLog);
				w.B.OnOutput = null;
				List<byte[]> list = Apply(w, asusAuraUsbDevice, FrameOut(w, Solid(asusAuraUsbDevice, Blue)));
				t.Check("dark/failure-" + text + "-exception-" + flag, flag2 == flag && rgbFrameOutcome == RgbFrameOutcome.Partial && num == ((!(text == "frame")) ? ((text == "first-enable") ? (flag ? 1 : 0) : ((!flag) ? 1 : 2)) : 0) && ((!flag) ? (list.Count == 0 && w.P.Health == DeviceHealthState.Disabled) : (text == "frame" || EnableCount(list) == 0)));
				if (text != "frame")
				{
					t.Check("dark/incomplete-evidence-" + text + "-exception-" + flag, RgbSelftestRunner.Capture.Lines.Any((string s) => s.Contains("aura dark activation") && s.Contains("stage=incomplete")) && !RgbSelftestRunner.Capture.Lines.Any((string s) => s.Contains("aura dark activation") && s.Contains("stage=transport_complete")));
				}
			}
		}
	}

	private void DarkPendingIo(RgbTest t)
	{
		int[] array = new int[3] { -1, 1, 0 };
		for (int i = 0; i < array.Length; i++)
		{
			int num = array[i];
			World world = DarkWorld();
			using DarkCoreBackend darkCoreBackend = new DarkCoreBackend(world.B, num);
			world.P = new HidPort(darkCoreBackend, new AsusAuraUsbIdentityPolicy(65), world.H, world.C, "aura:19af:0");
			AsusAuraUsbDevice asusAuraUsbDevice = Identify(world);
			Apply(world, asusAuraUsbDevice, FrameOut(world, Solid(asusAuraUsbDevice, Red)));
			RgbFrameOutcome rgbFrameOutcome = asusAuraUsbDevice.TakeFrameOutcome();
			int callCount = world.B.CallCount;
			asusAuraUsbDevice.Reinit(RgbReinitReason.Resume);
			Apply(world, asusAuraUsbDevice, FrameOut(world, Solid(asusAuraUsbDevice, Blue)));
			if (num < 0)
			{
				t.Check("dark/native-core-positive-control-completes-both", !darkCoreBackend.Core.Stuck && darkCoreBackend.Io.Begins.Count == 4 && world.P.Health == DeviceHealthState.Active && rgbFrameOutcome == RgbFrameOutcome.CompletedChanged);
				continue;
			}
			asusAuraUsbDevice.Close();
			t.Check("dark/native-pending-selector-" + num + "-no-retry-or-reset", darkCoreBackend.Core.Stuck && darkCoreBackend.Io.Begins.Count == ((num == 1) ? 1 : 2) && darkCoreBackend.Io.Cancels == 1 && darkCoreBackend.Io.WaitArgs.SequenceEqual(new int[2] { 500, 1000 }) && darkCoreBackend.Io.ClosedFreeMemory == false && world.B.CallCount == callCount && world.P.Health == DeviceHealthState.Disabled && rgbFrameOutcome == RgbFrameOutcome.Partial);
		}
	}

	private World RefreshWorld(out AsusAuraUsbDevice d, string board = "TUF GAMING Z590-PLUS WIFI", string fw = "AULA3-AR32-0207", ushort pid = 6575)
	{
		byte[] array = new byte[65];
		array[0] = 236;
		array[1] = 48;
		Convert.FromHexString("1E9F02010000783C00010000783C0000000000000000000000000004060201F400000000000000000000000000000000000000000000000000000000").CopyTo(array, 4);
		World world = Make(pid, FwReply(fw), array);
		d = Identify(world, new RgbPlatformFacts(SimSmbios.Build("ASUSTeK COMPUTER INC.", board)));
		return world;
	}

	private void BoundedDirectRefresh(RgbTest t)
	{
		World w = RefreshWorld(out AsusAuraUsbDevice d, "TUF GAMING Z590-PLUS WIFI", "AULA3-AR32-0207", 6575);
		IRgbOutputRefreshSource rgbOutputRefreshSource = d;
		t.Check("direct-refresh/exact-profile-read-only-discovery", d.Layout.BoundedDirectRefresh && w.B.OutputLog.Count == 2 && rgbOutputRefreshSource.NextRefreshAtMs == long.MinValue && d.FieldLine.Contains("direct_refresh=bounded_30s_5s_6"));
		(string, string, ushort, string)[] array = new (string, string, ushort, string)[4]
		{
			("PRIME B560M-A", "AULA3-AR32-0207", 6575, "b560"),
			("TUF GAMING Z590-PLUS WIFI II", "AULA3-AR32-0207", 6575, "variant"),
			("TUF GAMING Z590-PLUS WIFI", "AULA3-AR32-0213", 6575, "firmware"),
			("TUF GAMING Z590-PLUS WIFI", "AULA3-AR32-0207", 6822, "pid")
		};
		for (int i = 0; i < array.Length; i++)
		{
			(string, string, ushort, string) tuple = array[i];
			string item = tuple.Item1;
			string item2 = tuple.Item2;
			ushort item3 = tuple.Item3;
			string item4 = tuple.Item4;
			World w2 = RefreshWorld(out AsusAuraUsbDevice d2, item, item2, item3);
			Apply(w2, d2, FrameOut(w2, Solid(d2, Red)));
			t.Check("direct-refresh/other-" + item4 + "-no-maintenance", !d2.Layout.BoundedDirectRefresh && ((IRgbOutputRefreshSource)d2).NextRefreshAtMs == long.MinValue);
		}
		long readyAt = w.C.NowMs + 12000;
		HashSet<byte> entered = new HashSet<byte>();
		List<byte[]> displayed = new List<byte[]>();
		w.B.OnOutput = (byte[] packet) =>
		{
			if (packet[1] == 53 && w.C.NowMs >= readyAt)
			{
				entered.Add(packet[2]);
			}
			if (packet[1] == 64 && entered.Count == 3)
			{
				displayed.Add(packet);
			}
		};
		RgbOutput o = new RgbOutput
		{
			Kind = RgbOutputKind.Frame,
			Frame = Solid(d, Red),
			Revision = ++w.Rev
		};
		List<byte[]> list = Apply(w, d, o);
		long nowMs = w.C.NowMs;
		t.Check("direct-refresh/accepted-is-not-physical-success-control", list.Count == 10 && displayed.Count == 0 && d.TakeFrameOutcome() == RgbFrameOutcome.CompletedChanged && rgbOutputRefreshSource.NextRefreshAtMs == nowMs + 5000);
		t.Eq("direct-refresh/static-cache-silent-before-deadline", 0, Apply(w, d, o, 4999).Count);
		List<byte[]> list2 = Apply(w, d, o, 1);
		t.Check("direct-refresh/unchanged-static-replays-mode-and-entire-frame", list2.Count == 10 && list2.Select(Convert.ToHexString).SequenceEqual(list.Select(Convert.ToHexString)) && displayed.Count == 0);
		RgbOutput o2 = new RgbOutput
		{
			Kind = RgbOutputKind.Frame,
			Frame = Solid(d, Blue),
			Revision = ++w.Rev
		};
		Apply(w, d, o2, 1000);
		Apply(w, d, o2, 4000);
		t.Check("direct-refresh/readiness-model-still-rejects-at-ten-seconds", displayed.Count == 0);
		List<byte[]> list3 = Apply(w, d, o2, 5000);
		t.Check("direct-refresh/ready-model-accepts-latest-colour-all-channels", list3.Count == 10 && displayed.Count == 7 && displayed.All((byte[] packet) => packet[5] == 0 && packet[6] == 0 && packet[7] == byte.MaxValue));
		for (int num = 0; num < 3; num++)
		{
			Apply(w, d, o2, 5000);
		}
		t.Check("direct-refresh/six-attempts-stop-at-thirty-seconds", rgbOutputRefreshSource.NextRefreshAtMs == long.MinValue && Enumerable.Count(w.B.OutputLog, (byte[] packet) => packet[1] == 53) == 21);
		t.Eq("direct-refresh/no-indefinite-static-keepalive", 0, Apply(w, d, o2, 60000).Count);
		d.Reinit(RgbReinitReason.GameEdge);
		Apply(w, d, o2);
		t.Check("direct-refresh/game-edge-does-not-extend-budget", rgbOutputRefreshSource.NextRefreshAtMs == long.MinValue);
		d.Reinit(RgbReinitReason.Resume);
		Apply(w, d, o2);
		t.Check("direct-refresh/real-resume-can-arm-new-bounded-window", rgbOutputRefreshSource.NextRefreshAtMs == w.C.NowMs + 5000);
		d.Close();
		t.Check("direct-refresh/close-removes-deadline", rgbOutputRefreshSource.NextRefreshAtMs == long.MinValue);
		World world = RefreshWorld(out AsusAuraUsbDevice d3, "TUF GAMING Z590-PLUS WIFI", "AULA3-AR32-0207", 6575);
		Apply(world, d3, FrameOut(world, Solid(d3, Red)));
		List<byte[]> list4 = Apply(world, d3, new RgbOutput
		{
			Kind = RgbOutputKind.Off,
			Revision = ++world.Rev
		});
		t.Check("direct-refresh/off-cancels-and-blacks-all-channels", list4.Count == 7 && ((IRgbOutputRefreshSource)d3).NextRefreshAtMs == long.MinValue && list4.All((byte[] packet) => packet[1] == 64 && packet.AsSpan(5).ToArray().All((byte b) => b == 0)));
		t.Eq("direct-refresh/repeated-off-stays-silent", 0, Apply(world, d3, new RgbOutput
		{
			Kind = RgbOutputKind.Off,
			Revision = ++world.Rev
		}, 6000).Count);
		World w3 = RefreshWorld(out AsusAuraUsbDevice d4, "TUF GAMING Z590-PLUS WIFI", "AULA3-AR32-0207", 6575);
		Apply(w3, d4, FrameOut(w3, Solid(d4, Red)));
		RgbOutput o3 = HwOut(w3, Enumerable.Repeat(Hw(HwMode.Rainbow, Red), d4.Zones.Count).ToArray());
		Apply(w3, d4, o3);
		t.Check("direct-refresh/native-animation-cancels-direct-refresh", ((IRgbOutputRefreshSource)d4).NextRefreshAtMs == long.MinValue);
		t.Eq("direct-refresh/native-animation-not-reset-by-deadline", 0, Apply(w3, d4, o3, 6000).Count);
		World world2 = RefreshWorld(out AsusAuraUsbDevice d5, "TUF GAMING Z590-PLUS WIFI", "AULA3-AR32-0207", 6575);
		world2.H.SetPolicy(RgbPolicy.HoldGame);
		Apply(world2, d5, FrameOut(world2, Solid(d5, Red)));
		t.Check("direct-refresh/hold-does-not-arm-deadline", ((IRgbOutputRefreshSource)d5).NextRefreshAtMs == long.MinValue);
		World w4 = RefreshWorld(out AsusAuraUsbDevice d6, "TUF GAMING Z590-PLUS WIFI", "AULA3-AR32-0207", 6575);
		RgbOutput o4 = FrameOut(w4, Solid(d6, Red));
		Apply(w4, d6, o4);
		t.Eq("direct-refresh/late-wake-does-not-spend-expired-budget", 0, Apply(w4, d6, o4, 30001).Count);
		t.Check("direct-refresh/late-wake-retires-deadline", ((IRgbOutputRefreshSource)d6).NextRefreshAtMs == long.MinValue);
		World world3 = RefreshWorld(out AsusAuraUsbDevice d7, "TUF GAMING Z590-PLUS WIFI", "AULA3-AR32-0207", 6575);
		RgbOutput o5 = FrameOut(world3, Solid(d7, Red));
		Apply(world3, d7, o5);
		world3.B.FailAt.Add(world3.B.CallCount + 5);
		List<byte[]> list5 = Apply(world3, d7, o5, 5000);
		t.Check("direct-refresh/partial-reassert-keeps-incomplete-outcome", list5.Count == 4 && d7.TakeFrameOutcome() == RgbFrameOutcome.Partial && ((IRgbOutputRefreshSource)d7).NextRefreshAtMs == long.MinValue);
		List<byte[]> list6 = Apply(world3, d7, o5, 5000);
		t.Check("direct-refresh/real-usb-fault-remains-disabled-without-retry", list6.Count == 0 && d7.Port.Health == DeviceHealthState.Disabled);
		World world4 = RefreshWorld(out AsusAuraUsbDevice d8, "TUF GAMING Z590-PLUS WIFI", "AULA3-AR32-0207", 6575);
		RgbOutput o6 = FrameOut(world4, Solid(d8, Red));
		Apply(world4, d8, o6);
		world4.B.OnOutput = (byte[] packet) =>
		{
			if (packet[1] == 64)
			{
				throw new InvalidOperationException("refresh fixture original");
			}
		};
		bool flag = false;
		try
		{
			Apply(world4, d8, o6, 5000);
		}
		catch (InvalidOperationException ex)
		{
			flag = ex.Message == "refresh fixture original";
		}
		t.Check("direct-refresh/throw-preserves-original-and-cancels-deadline", flag && d8.TakeFrameOutcome() == RgbFrameOutcome.Partial && ((IRgbOutputRefreshSource)d8).NextRefreshAtMs == long.MinValue);
		world4.B.OnOutput = null;
		d8.Reinit(RgbReinitReason.ReOwn);
		t.Eq("direct-refresh/throw-explicit-reown-replays-complete-frame", 10, Apply(world4, d8, o6, 5000).Count);
		bool flag2 = true;
		RgbOutputKind[] array2 = new RgbOutputKind[3]
		{
			RgbOutputKind.Frame,
			RgbOutputKind.Hw,
			(RgbOutputKind)99
		};
		foreach (RgbOutputKind kind in array2)
		{
			World world5 = RefreshWorld(out AsusAuraUsbDevice d9, "TUF GAMING Z590-PLUS WIFI", "AULA3-AR32-0207", 6575);
			Apply(world5, d9, FrameOut(world5, Solid(d9, Red)));
			Apply(world5, d9, new RgbOutput
			{
				Kind = kind,
				Frame = new Rgb8[1],
				Revision = ++world5.Rev
			}, 5000);
			flag2 &= ((IRgbOutputRefreshSource)d9).NextRefreshAtMs == long.MinValue && d9.TakeFrameOutcome() == RgbFrameOutcome.Failed;
		}
		t.Check("direct-refresh/invalid-outputs-retire-due-deadline-without-loop", flag2);
		t.Check("direct-refresh/only-existing-volatile-commands", _all.All((SimHidBackend b) => b.OutputLog.All((byte[] packet) =>
		{
			byte b2 = packet[1];
			bool flag3 = ((b2 == 56 || (uint)(b2 - 62) <= 1u || b2 == 82) ? true : false);
			return !flag3;
		})));
	}
}
