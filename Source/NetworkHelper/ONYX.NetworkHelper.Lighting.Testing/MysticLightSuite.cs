using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using ONYX.NetworkHelper.Lighting.Drivers;
using ONYX.NetworkHelper.Lighting.Host;
using ONYX.Rgb;
using ONYX.Rgb.Testing;

namespace ONYX.NetworkHelper.Lighting.Testing;

public sealed class MysticLightSuite : IRgbSelftestSuite
{
	private sealed class Rig
	{
		public readonly RgbTrace Trace = new RgbTrace();

		public readonly FakeClock Clock = new FakeClock(1000000L);

		public readonly HoldGate Hold = new HoldGate();

		public readonly SimHidBackend Sim;

		public readonly HidCandidate Cand;

		public readonly RgbDriverContext Ctx;

		public readonly string PortId;

		public HidPort Port;

		public byte[]? Reply52;

		public byte[]? Reply50;

		public byte[]? Reply51 = Bytes(727, 81);

		public MysticLightDevice? Dev;

		public Func<byte[], int>? SetFeatureDelay;

		public readonly Dictionary<string, string> Options = new Dictionary<string, string>(StringComparer.Ordinal);

		public readonly Dictionary<int, int> Counts = new Dictionary<int, int>();

		public Func<int, int>? CountOverride;

		private long _rev;

		public List<byte[]> Sets => Sim.FeatureSetLog;

		public Rig(HidCandidate c, string portId)
		{
			Cand = c;
			PortId = portId;
			Sim = new SimHidBackend(Trace, c);
			Sim.FeatureResponder = (byte[] req) => (req.Length != 0) ? ((req[0] != 82) ? ((req[0] != 80) ? ((req[0] != 81) ? null : Reply51) : Reply50) : Reply52) : null;
			Hold.SetPolicy(RgbPolicy.Animate);
			Ctx = new RgbDriverContext
			{
				Clock = Clock,
				Host = RgbHostKind.Helper,
				Hold = Hold,
				DevOpt = (string _, string key) => Options.GetValueOrDefault(key),
				ArgbLeds = (string _, int header) => CountOverride?.Invoke(header) ?? Counts.GetValueOrDefault(header)
			};
		}

		public MysticLightDevice? Identify(MysticLightFamily fam, SmbiosInfo? smbios = null)
		{
			Port = new HidPort(new TimedHid(this), fam.IdentityPolicy(in Cand), Hold, Clock, PortId);
			Dev = fam.Identify(Port, in Cand, new RgbPlatformFacts(smbios ?? SmbiosInfo.Empty), Ctx) as MysticLightDevice;
			return Dev;
		}

		public void Apply(RgbOutput o)
		{
			if (Dev == null)
			{
				return;
			}
			_rev++;
			if (!Dev.Port.BeginBurst(_rev))
			{
				return;
			}
			try
			{
				Dev.Apply(o);
			}
			finally
			{
				Dev.Port.EndBurst();
			}
		}
	}

	private sealed class TimedHid : IHidBackend, IDisposable
	{
		private readonly Rig _rig;

		public HidCandidate Info => _rig.Sim.Info;

		public TimedHid(Rig rig)
		{
			_rig = rig;
		}

		public bool Write(ReadOnlySpan<byte> report)
		{
			return _rig.Sim.Write(report);
		}

		public bool SetFeature(ReadOnlySpan<byte> report)
		{
			Func<byte[], int> setFeatureDelay = _rig.SetFeatureDelay;
			if (setFeatureDelay != null)
			{
				_rig.Clock.Advance(setFeatureDelay(report.ToArray()));
			}
			return _rig.Sim.SetFeature(report);
		}

		public int GetFeature(Span<byte> buffer)
		{
			return _rig.Sim.GetFeature(buffer);
		}

		public int Read(Span<byte> buffer, int timeoutMs)
		{
			return _rig.Sim.Read(buffer, timeoutMs);
		}

		public int GetInputReport(Span<byte> buffer)
		{
			return _rig.Sim.GetInputReport(buffer);
		}

		public void Dispose()
		{
			_rig.Sim.Dispose();
		}
	}

	private static readonly ushort[] Untested = new ushort[13]
	{
		16036, 17497, 31504, 31636, 31638, 31810, 31856, 31877, 31880, 31881,
		31894, 31897, 36957
	};

	private static readonly Rgb8 Red = new Rgb8(byte.MaxValue, 0, 0);

	private static readonly Rgb8 Green = new Rgb8(0, byte.MaxValue, 0);

	private static readonly Rgb8 Blue = new Rgb8(0, 0, byte.MaxValue);

	private static readonly Rgb8 White = new Rgb8(byte.MaxValue, byte.MaxValue, byte.MaxValue);

	private static readonly Rgb8 Yellow = new Rgb8(byte.MaxValue, byte.MaxValue, 0);

	private static readonly Rgb8 Teal = new Rgb8(0, 192, 192);

	private static readonly Rgb8 Purple = new Rgb8(128, 0, byte.MaxValue);

	private static readonly Rgb8 Orange = new Rgb8(byte.MaxValue, 128, 0);

	private static readonly Rgb8 Mid = new Rgb8(16, 32, 48);

	private readonly Dictionary<string, byte[]> _v = new Dictionary<string, byte[]>(StringComparer.Ordinal);

	private readonly List<Rig> _rigs = new List<Rig>();

	private readonly MysticLightFamily _fam = new MysticLightFamily();

	private RgbTest _t;

	private int _rigNo;

	public string Name => "mystic-light";

	public int Order => 32;

	public RgbHostKind Host => RgbHostKind.Helper;

	public void Run(RgbTest t)
	{
		_t = t;
		Group("vec", Vectors);
		Group("table", TableRows);
		Group("id", IdentityRows);
		Group("id761", Identity761Rows);
		Group("hw", HardwareRows);
		Group("stream", StreamRows);
		Group("zone", ZoneRows);
		Group("v761", Writes761Rows);
		Group("setonly761", SetOnly761Rows);
		Group("timing761", Timing761Rows);
		Group("headers761", Header761Rows);
		Group("native761", Native761Rows);
		Group("native-meteor761", NativeMeteor761Rows);
		Group("native-user-wave761", NativeUserWave761Rows);
		Group("save-refusal761", FirmwareSaveRefusal761Rows);
		Group("profile761", Profile761Rows);
		Group("firmware761", Firmware761Rows);
		Group("outcome761", Outcome761Rows);
		Group("neg", NegativeRows);
		Group("rate", RateRows);
		Group("fail", FailureRows);
		Group("save", SaveRows);
	}

	private void Vectors()
	{
		using Stream stream = RgbData.Open("rgb-mystic-vectors.json");
		_t.Check("vec/resource", stream != null, "rgb.data.rgb-mystic-vectors.json not embedded");
		if (stream == null)
		{
			return;
		}
		using JsonDocument jsonDocument = JsonDocument.Parse(stream);
		int num = 0;
		foreach (JsonElement item in jsonDocument.RootElement.GetProperty("vectors").EnumerateArray())
		{
			num++;
			string text = item.GetProperty("id").GetString() ?? "?";
			byte[] array = Convert.FromHexString((item.GetProperty("hex").GetString() ?? "").Replace(" ", ""));
			int @int = item.GetProperty("length").GetInt32();
			string text2 = Convert.ToHexString(SHA256.HashData(array)).ToLowerInvariant();
			string text3 = (item.GetProperty("sha256").GetString() ?? "").ToLowerInvariant();
			_t.Check("vec/" + text + "/len-sha256", array.Length == @int && text2 == text3, "len " + array.Length + " of " + @int + ", sha " + text2);
			_v[text] = array;
		}
		_t.Eq("vec/count", 28, num);
		Same("V1a/probe-request", "V1a", MysticLightStateBuilder.ProbeRequest(82, 200));
		Same("V2a/aprom-query", "V2a", MysticLightStateBuilder.FirmwareQuery(176));
		Same("V2c/ldrom-query", "V2c", MysticLightStateBuilder.FirmwareQuery(182));
		Same("V3a/enable-sync", "V3a", MysticLightStateBuilder.EnableSync185());
		Same("V11/config", "V11", MysticLightStateBuilder.Config761());
	}

	private void TableRows()
	{
		MysticBoardTable tb = MysticBoardTable.Shared;
		_t.Check("table/loaded", tb.Loaded);
		_t.Eq("table/count-185", 95, tb.Count185);
		_t.Eq("table/count-185-own-pid", 88, tb.Count185Own);
		_t.Eq("table/count-185-per-led", 83, tb.Count185PerLed);
		_t.Eq("table/count-162", 8, tb.Count162);
		_t.Eq("table/count-761-pids", 10, tb.Count761Pids);
		_t.Eq("table/count-761-dmi-names", 34, tb.Count761Names);
		RgbTest t = _t;
		MysticBoard185 mysticBoard = tb.Board185(32070);
		t.Check("table/7d46-hw-only", (object)mysticBoard != null && !mysticBoard.PerLed);
		_t.Check("table/zone-based-hw-only", new ushort[7] { 31635, 31796, 31797, 31798, 31799, 31876, 32296 }.All((ushort p) =>
		{
			MysticBoard185 mysticBoard7 = tb.Board185(p);
			return (object)mysticBoard7 != null && !mysticBoard7.PerLed;
		}));
		_t.Check("table/disabled-hw-only", new ushort[4] { 31833, 31862, 31875, 31878 }.All((ushort p) =>
		{
			MysticBoard185 mysticBoard7 = tb.Board185(p);
			return (object)mysticBoard7 != null && !mysticBoard7.PerLed;
		}));
		RgbTest t2 = _t;
		mysticBoard = tb.Board185(31889);
		t2.Check("table/7c91-per-led", (object)mysticBoard != null && mysticBoard.PerLed && mysticBoard.Onboard == 6 && mysticBoard.Jrgb == 2);
		_t.Check("table/untested-never-matched", Untested.All((ushort p) => !_fam.MatchesIds(5218, p) && (object)tb.Board185(p) == null && (object)tb.Board162(p) == null && !tb.Is761Pid(p)));
		_t.Check("table/tableless-never-matched", !_fam.MatchesIds(5218, 31510) && !_fam.MatchesIds(5218, 32004));
		RgbTest t3 = _t;
		int ok;
		if (!_fam.MatchesIds(5218, 32274) && (object)tb.Board185(32274) != null && (object)tb.Board185Own(32274) == null)
		{
			mysticBoard = tb.Board185(32296);
			ok = (((object)mysticBoard != null && !mysticBoard.OwnPid) ? 1 : 0);
		}
		else
		{
			ok = 0;
		}
		t3.Check("table/udev-only-via-serial-only", (byte)ok != 0);
		RgbTest t4 = _t;
		int ok2;
		if (tb.MixedMinPid == 32003)
		{
			mysticBoard = tb.Board185(32008);
			if ((object)mysticBoard != null && mysticBoard.Mixed)
			{
				mysticBoard = tb.Board185(31889);
				ok2 = (((object)mysticBoard != null && !mysticBoard.Mixed) ? 1 : 0);
				goto IL_030f;
			}
		}
		ok2 = 0;
		goto IL_030f;
		IL_030f:
		t4.Check("table/mixed-rule", (byte)ok2 != 0);
		RgbTest t5 = _t;
		MysticBoard162? mysticBoard2 = tb.Board162(31511);
		int ok3;
		if ((object)mysticBoard2 != null && mysticBoard2.Slot141 == MysticSlot141.OnboardLed10)
		{
			MysticBoard162? mysticBoard3 = tb.Board162(31568);
			if ((object)mysticBoard3 != null && mysticBoard3.Slot141 == MysticSlot141.Jrainbow2)
			{
				MysticBoard162? mysticBoard4 = tb.Board162(31621);
				ok3 = (((object)mysticBoard4 != null && mysticBoard4.Slot141 == MysticSlot141.Unused) ? 1 : 0);
				goto IL_0388;
			}
		}
		ok3 = 0;
		goto IL_0388;
		IL_0388:
		t5.Check("table/slot141", (byte)ok3 != 0);
		RgbTest t6 = _t;
		MysticBoard185? mysticBoard5 = tb.Board185(31830);
		int ok4;
		if ((object)mysticBoard5 != null && mysticBoard5.MinFirmware == 6)
		{
			MysticBoard185? mysticBoard6 = tb.Board185(31889);
			ok4 = (((object)mysticBoard6 != null && mysticBoard6.MinFirmware == 0) ? 1 : 0);
		}
		else
		{
			ok4 = 0;
		}
		t6.Check("table/min-firmware", (byte)ok4 != 0);
		_t.Check("table/761-feature-floor", tb.Min761FeatureLen >= 727);
		_t.Check("table/matches", _fam.MatchesIds(5218, 31889) && _fam.MatchesIds(5218, 31621) && _fam.MatchesIds(5218, 32306) && _fam.MatchesIds(3504, 118) && !_fam.MatchesIds(2821, 6575) && !_fam.MatchesIds(3504, 119));
		_t.Check("table/registry-finds-family", RgbFamilyRegistry.Hid.Any((IHidFamily f) => f is MysticLightFamily && f.Family == RgbFamily.MysticLight));
		_t.Check("table/parse-positive-control", MysticBoardTable.Parse(new MemoryStream(Encoding.UTF8.GetBytes("{\"schema\":1,\"vid\":\"0x1462\",\"mixedModeMinPid\":\"0x7D03\",\"untestedPids\":[],\"boards185\":[{\"pid\":\"0x7C91\",\"name\":\"X\",\"ownPid\":true,\"onboard\":6,\"pipe1\":0,\"pipe2\":0,\"jrgb\":2,\"zones\":[\"J_RGB_1\"],\"directMode\":\"PER_LED\",\"minFirmware\":0,\"mixed\":false}],\"boards162\":[],\"variant761\":{\"minFeatureLen\":727,\"dmiNames\":[],\"pids\":[]}}"))).Loaded);
		_t.Throws<Exception>("table/parse-unknown-zone", () =>
		{
			MysticBoardTable.Parse(new MemoryStream(Encoding.UTF8.GetBytes("{\"schema\":1,\"vid\":\"0x1462\",\"mixedModeMinPid\":\"0x7D03\",\"untestedPids\":[],\"boards185\":[{\"pid\":\"0x7C91\",\"name\":\"X\",\"ownPid\":true,\"onboard\":6,\"pipe1\":0,\"pipe2\":0,\"jrgb\":2,\"zones\":[\"J_RGB_1\"],\"directMode\":\"PER_LED\",\"minFirmware\":0,\"mixed\":false}],\"boards162\":[],\"variant761\":{\"minFeatureLen\":727,\"dmiNames\":[],\"pids\":[]}}".Replace("J_RGB_1", "J_LASER"))));
		});
		_t.Throws<Exception>("table/parse-untested-pid", () =>
		{
			MysticBoardTable.Parse(new MemoryStream(Encoding.UTF8.GetBytes("{\"schema\":1,\"vid\":\"0x1462\",\"mixedModeMinPid\":\"0x7D03\",\"untestedPids\":[],\"boards185\":[{\"pid\":\"0x7C91\",\"name\":\"X\",\"ownPid\":true,\"onboard\":6,\"pipe1\":0,\"pipe2\":0,\"jrgb\":2,\"zones\":[\"J_RGB_1\"],\"directMode\":\"PER_LED\",\"minFirmware\":0,\"mixed\":false}],\"boards162\":[],\"variant761\":{\"minFeatureLen\":727,\"dmiNames\":[],\"pids\":[]}}".Replace("\"untestedPids\":[]", "\"untestedPids\":[\"0x7C91\"]"))));
		});
		_t.Throws<Exception>("table/parse-mixed-mismatch", () =>
		{
			MysticBoardTable.Parse(new MemoryStream(Encoding.UTF8.GetBytes("{\"schema\":1,\"vid\":\"0x1462\",\"mixedModeMinPid\":\"0x7D03\",\"untestedPids\":[],\"boards185\":[{\"pid\":\"0x7C91\",\"name\":\"X\",\"ownPid\":true,\"onboard\":6,\"pipe1\":0,\"pipe2\":0,\"jrgb\":2,\"zones\":[\"J_RGB_1\"],\"directMode\":\"PER_LED\",\"minFirmware\":0,\"mixed\":false}],\"boards162\":[],\"variant761\":{\"minFeatureLen\":727,\"dmiNames\":[],\"pids\":[]}}".Replace("\"mixed\":false", "\"mixed\":true"))));
		});
	}

	private void IdentityRows()
	{
		var (rig, mysticLightDevice) = Id185(31889, V("V1b"));
		Same("id/185/probe-is-v1a", "V1a", At(rig.Sim.FeatureGetLog, 0));
		_t.Check("id/185/n-185", mysticLightDevice != null && mysticLightDevice.Variant == MysticVariant.V185 && mysticLightDevice.FieldLine.Contains("len=185") && Eqb(mysticLightDevice.Baseline, V("V1b")), mysticLightDevice?.FieldLine ?? "null");
		_t.Check("id/185/promoted-after-identity", mysticLightDevice != null && mysticLightDevice.HidPort.Promoted && mysticLightDevice.Id == "mystic:7c91" && mysticLightDevice.Name == "MSI MAG B550 TOMAHAWK");
		_t.Eq("id/185/no-write-during-detection", 0, rig.Sim.SendCount);
		_t.Eq("id/185/no-firmware-query-without-minimum", 0, rig.Sim.OutputLog.Count);
		var (rig2, mysticLightDevice2) = Id185(31889, V("V1b"), plusOne: true);
		_t.Check("id/185/n-plus-1", mysticLightDevice2 != null && mysticLightDevice2.FieldLine.Contains("len=186") && Eqb(mysticLightDevice2.Baseline, V("V1b")) && rig2.Sim.SendCount == 0, mysticLightDevice2?.FieldLine ?? "null");
		var (rig3, mysticLightDevice3) = Id185(31621, V("V10a"));
		_t.Check("id/162/n-162", mysticLightDevice3 != null && mysticLightDevice3.Variant == MysticVariant.V162 && mysticLightDevice3.FieldLine.Contains("len=162") && Eqb(mysticLightDevice3.Baseline, V("V10a")) && rig3.Sim.SendCount == 0);
		MysticLightDevice item = Id185(31621, V("V10a"), plusOne: true).Item2;
		_t.Check("id/162/n-plus-1", item?.FieldLine.Contains("len=163") ?? false);
		var (rig4, mysticLightDevice4) = Id185(31889, Bytes(112, 82));
		_t.Check("id/112-rejected", mysticLightDevice4 == null && rig4.Sim.SendCount == 0 && !rig4.Port.Promoted);
		MysticLightDevice item2 = Id185(31889, V("V10a")).Item2;
		_t.Check("id/162-length-on-185-pid-rejected", item2 == null);
		MysticLightDevice item3 = Id185(31621, V("V1b")).Item2;
		_t.Check("id/185-length-on-162-pid-rejected", item3 == null);
		var (rig5, mysticLightDevice5) = Id185(31889, null);
		_t.Check("id/probe-error-rejected", mysticLightDevice5 == null && rig5.Sim.SendCount == 0);
		MysticLightDevice item4 = Id185(31889, With(V("V1b"), 0, 83)).Item2;
		_t.Check("id/reply-id-mismatch-rejected", item4 == null);
		var (rig6, mysticLightDevice6) = Id185(31889, V("V1b"), plusOne: false, 64);
		_t.Check("id/feature-len-too-small-no-io", mysticLightDevice6 == null && rig6.Sim.CallCount == 0);
		MysticLightDevice item5 = Id185(31889, V("V1b"), plusOne: false, 200).Item2;
		RgbTest t = _t;
		int ok;
		if (item5 != null && item5.Caps.Class == RgbClass.UsbZone)
		{
			MysticActivePolicy policy = item5.Policy;
			ok = ((policy != null && !policy.PerLed) ? 1 : 0);
		}
		else
		{
			ok = 0;
		}
		t.Check("id/per-led-needs-725-caps", (byte)ok != 0);
		Rig rig7 = NewRig(CandCommon("7E12A0B1C2", is761: false, 725));
		rig7.Reply52 = V("V1b");
		MysticLightDevice mysticLightDevice7 = rig7.Identify(_fam);
		_t.Check("id/common/serial-pid", mysticLightDevice7 != null && mysticLightDevice7.Id == "mystic:7e12" && rig7.Sim.SendCount == 0, mysticLightDevice7?.Id ?? "null");
		bool flag = true;
		string[] array = new string[7] { "", "7C7", "7G12", " 7C9", "1234", "7C70ABCD", "7B16ABCD" };
		foreach (string serial in array)
		{
			Rig rig8 = NewRig(CandCommon(serial, is761: false, 725));
			rig8.Reply52 = V("V1b");
			flag &= rig8.Identify(_fam) == null && rig8.Sim.CallCount == 0;
		}
		_t.Check("id/common/bad-or-unknown-serial-no-io", flag);
		int num;
		if (_fam.AcceptsCollection(Cand1462(31889, 725)))
		{
			MysticLightFamily fam = _fam;
			HidCandidate c = Cand1462(31889, 725) with
			{
				UsagePage = 65280,
				Usage = 1
			};
			if (!fam.AcceptsCollection(in c))
			{
				MysticLightFamily fam2 = _fam;
				HidCandidate c2 = Cand1462(31889, 725) with
				{
					Interface = 2
				};
				if (fam2.AcceptsCollection(in c2))
				{
					MysticLightFamily fam3 = _fam;
					HidCandidate c3 = Cand1462(31889, 725) with
					{
						Interface = 0
					};
					if (fam3.AcceptsCollection(in c3) && !_fam.AcceptsCollection(CandCommon("7C91", is761: true, 725)) && _fam.AcceptsCollection(CandCommon("", is761: true, 761)))
					{
						num = ((!_fam.AcceptsCollection(Cand1462(31856, 725))) ? 1 : 0);
						goto IL_072f;
					}
				}
			}
		}
		num = 0;
		goto IL_072f;
		IL_0a6e:
		RgbTest t2;
		int ok2;
		t2.Check("caps/185-per-led", (byte)ok2 != 0);
		RgbTest t3 = _t;
		int ok3;
		if (mysticLightDevice3 != null)
		{
			RgbDeviceCaps caps = mysticLightDevice3.Caps;
			if ((object)caps != null && caps.Class == RgbClass.UsbZone)
			{
				ok3 = ((caps.StreamMaxFps == 0) ? 1 : 0);
				goto IL_0aab;
			}
		}
		ok3 = 0;
		goto IL_0aab;
		IL_0aab:
		t3.Check("caps/162-zone", (byte)ok3 != 0);
		RgbZone[] second = new RgbZone[5]
		{
			new RgbZone(RgbGroup.Mb, RgbZoneKind.MbStrip, 0, 6),
			new RgbZone(RgbGroup.Argb, RgbZoneKind.Rgb12vHeader, 0, 1),
			new RgbZone(RgbGroup.Argb, RgbZoneKind.Rgb12vHeader, 1, 1),
			new RgbZone(RgbGroup.Argb, RgbZoneKind.ArgbHeader, 0, 40),
			new RgbZone(RgbGroup.Argb, RgbZoneKind.ArgbHeader, 1, 40)
		};
		_t.Check("zones/7c91", mysticLightDevice?.Zones.SequenceEqual(second) ?? false, (mysticLightDevice == null) ? "null" : string.Join(",", mysticLightDevice.Zones));
		_t.Check("device/identity-facts", mysticLightDevice != null && mysticLightDevice.Family == RgbFamily.MysticLight && mysticLightDevice.Bus == RgbBusKind.Hid && mysticLightDevice.Brand == "msi");
		_t.Check("map/speed", new int[7] { 0, 24, 25, 50, 74, 75, 100 }.Select(MysticLightStateBuilder.SpeedByte).SequenceEqual(new int[7] { 0, 0, 1, 1, 1, 2, 2 }));
		_t.Check("map/bright", new int[7] { 0, 4, 5, 30, 35, 50, 100 }.Select(MysticLightStateBuilder.BrightByte).SequenceEqual(new int[7] { 0, 0, 1, 3, 4, 5, 10 }));
		return;
		IL_072f:
		bool ok4 = (byte)num != 0;
		_t.Check("id/collection-filter", ok4);
		var (rig9, mysticLightDevice8) = Id185(31830, V("V1b"), plusOne: false, 725, (Rig rig12) =>
		{
			rig12.Sim.InputQueue.Enqueue(V("V2b"));
		});
		Same("id/fw/query-is-v2a", "V2a", At(rig9.Sim.OutputLog, 0));
		_t.Check("id/fw/v2b-passes", mysticLightDevice8 != null && mysticLightDevice8.FieldLine.Contains("fw=6") && rig9.Sim.FeatureSetLog.Count == 0, mysticLightDevice8?.FieldLine ?? "null");
		var (rig10, mysticLightDevice9) = Id185(31830, V("V1b"), plusOne: false, 725, (Rig rig12) =>
		{
			rig12.Sim.InputQueue.Enqueue(With(V("V2b"), 2, 5));
		});
		_t.Check("id/fw/low-version-rejected", mysticLightDevice9 == null && rig10.Sim.FeatureSetLog.Count == 0);
		var (rig11, mysticLightDevice10) = Id185(31830, V("V1b"));
		_t.Check("id/fw/timeout-rejected", mysticLightDevice10 == null && rig11.Sim.FeatureSetLog.Count == 0 && rig11.Sim.OutputLog.Count == 1);
		MysticLightDevice item6 = Id185(31830, V("V1b"), plusOne: false, 725, (Rig rig12) =>
		{
			rig12.Sim.InputQueue.Enqueue(With(V("V2b"), 1, 182));
			rig12.Sim.InputQueue.Enqueue(V("V2b"));
		}).Item2;
		_t.Check("id/fw/foreign-reply-skipped", item6 != null);
		HidReportPolicy hidReportPolicy = new MysticIdentityPolicy(any: true, firmwareQuery: true, get50: false);
		RgbTest t4 = _t;
		int ok5;
		if (hidReportPolicy.Allows(HidReportKind.Output, V("V2c"), out HidRateClass rate, out string reason))
		{
			MysticActivePolicy mysticActivePolicy = mysticLightDevice8?.Policy;
			if (mysticActivePolicy != null)
			{
				ok5 = ((!mysticActivePolicy.Allows(HidReportKind.Output, V("V2c"), out rate, out reason)) ? 1 : 0);
				goto IL_097f;
			}
		}
		ok5 = 0;
		goto IL_097f;
		IL_097f:
		t4.Check("id/fw/v2c-identity-only", (byte)ok5 != 0);
		_t.Check("id/fw/query-allowed-only-where-listed", !_fam.IdentityPolicy(Cand1462(31889, 725)).Allows(HidReportKind.Output, V("V2a"), out rate, out reason) && _fam.IdentityPolicy(Cand1462(31830, 725)).Allows(HidReportKind.Output, V("V2a"), out rate, out reason));
		t2 = _t;
		if (mysticLightDevice != null)
		{
			RgbDeviceCaps caps = mysticLightDevice.Caps;
			if ((object)caps != null && caps.Class == RgbClass.UsbDirect && caps.StreamMaxFps == 30 && caps.HwSpeed && caps.HwBrightness && caps.PreferHwForFree)
			{
				ok2 = ((mysticLightDevice.Caps.HwModes == (RgbHwModes.Static | RgbHwModes.Breath | RgbHwModes.Cycle | RgbHwModes.Rainbow)) ? 1 : 0);
				goto IL_0a6e;
			}
		}
		ok2 = 0;
		goto IL_0a6e;
	}

	private void Identity761Rows()
	{
		var (rig, mysticLightDevice) = Id761(Cand1462(32306, 761), "MAG Z890 TOMAHAWK WIFI (MS-7E32)");
		_t.Check("id761/own-positive", mysticLightDevice != null && mysticLightDevice.Variant == MysticVariant.V761 && mysticLightDevice.Id == "mystic:7e32" && mysticLightDevice.Name == "MSI MAG Z890 TOMAHAWK WIFI (MS-7E32)" && rig.Sim.SendCount == 0 && rig.Port.Promoted, mysticLightDevice?.FieldLine ?? "null");
		_t.Hex("id761/get50-request", RgbTest.ToHex(MysticLightStateBuilder.ProbeRequest(80, 290)), At(rig.Sim.FeatureGetLog, 1));
		RgbTest t = _t;
		int ok;
		if (mysticLightDevice != null)
		{
			RgbDeviceCaps caps = mysticLightDevice.Caps;
			if ((object)caps != null && caps.Class == RgbClass.UsbDirect && caps.StreamMaxFps == 15 && !caps.PreferHwForFree && (mysticLightDevice.Caps.HwModes & RgbHwModes.UserWave) != 0 && mysticLightDevice.Zones.Count == 4)
			{
				ok = (mysticLightDevice.Zones.All((RgbZone z) => z.Kind == RgbZoneKind.ArgbHeader && z.LedCount == 240) ? 1 : 0);
				goto IL_015a;
			}
		}
		ok = 0;
		goto IL_015a;
		IL_050e:
		RgbTest t2;
		int ok2;
		MysticLightDevice mysticLightDevice2;
		t2.Check("id761/board-rows-kept", (byte)ok2 != 0, mysticLightDevice2?.FieldLine ?? "null");
		MysticLightDevice item = Id761(CandCommon("", is761: true, 761), "B850MPOWER (MS-7E83)", null, noReply52: false, noReply50: false, Bytes(100, 80)).Item2;
		_t.Check("id761/short-board-config-falls-back-v11", item?.FieldLine.Contains("board_rows=v11") ?? false, item?.FieldLine ?? "null");
		_t.Check("id761/short-board-config-no-invented-header-evidence", item?.FieldLine.Contains("raw50_headers=unavailable", StringComparison.Ordinal) ?? false);
		byte[] array = MysticLightStateBuilder.Config761();
		array[1] = 4;
		array[31] = 148;
		var (rig2, mysticLightDevice3) = Id761(CandCommon("HDR_EVIDENCE", is761: true, 761), "PRO B850-P WIFI (MS-7E56)", null, noReply52: false, noReply50: false, array);
		_t.Check("id761/header-evidence-original-not-rewritten-no-extra-io", mysticLightDevice3 != null && mysticLightDevice3.FieldLine.Contains("raw50_headers=" + Convert.ToHexString(array.AsSpan(1, 64)), StringComparison.Ordinal) && mysticLightDevice3.Policy761.Config[1] == 9 && rig2.Sim.CallCount == 1 && rig2.Sets.Count == 0);
		var (rig3, mysticLightDevice4) = Id761(CandCommon("", is761: true, 761), "MAG X870 TOMAHAWK WIFI (MS-7E51)", null, noReply52: false, noReply50: true);
		_t.Check("id761/common-get50-fail-rejected", mysticLightDevice4 == null && !rig3.Port.Promoted);
		var (rig4, mysticLightDevice5) = Id761(CandCommon("", is761: true, 725), "MAG X870 TOMAHAWK WIFI (MS-7E51)");
		_t.Check("id761/common-short-caps-no-io", mysticLightDevice5 == null && rig4.Sim.CallCount == 0);
		var (rig5, mysticLightDevice6) = Id761(CandCommon("", is761: true, 761), "MAG X870 TOMAHAWK WIFI (MS-7E99)");
		_t.Check("id761/unlisted-ms-still-dmi-rejected", mysticLightDevice6 == null && rig5.Sim.CallCount == 0);
		int num = 0;
		var (rig6, mysticLightDevice7) = Id761(CandCommon("", is761: true, 761), "MAG X870 TOMAHAWK WIFI");
		_t.Check("id761/dmi-mismatch-no-io", mysticLightDevice7 == null && rig6.Sim.CallCount == 0);
		num += rig6.Sim.SendCount;
		var (rig7, mysticLightDevice8) = Id761(CandCommon("", is761: true, 761), "mag x870 tomahawk wifi (ms-7e51)");
		_t.Check("id761/dmi-case-sensitive", mysticLightDevice8 == null && rig7.Sim.CallCount == 0);
		num += rig7.Sim.SendCount;
		var (rig8, mysticLightDevice9) = Id761(CandCommon("", is761: true, 725), "MAG X870 TOMAHAWK WIFI (MS-7E51)");
		_t.Check("id761/short-caps-no-io", mysticLightDevice9 == null && rig8.Sim.CallCount == 0);
		num += rig8.Sim.SendCount;
		var (rig9, mysticLightDevice10) = Id761(Cand1462(32306, 761), "MAG Z890 TOMAHAWK WIFI (MS-7E32)", V("V1b"));
		_t.Check("id761/probe-185-rejected", mysticLightDevice10 == null);
		num += rig9.Sim.SendCount;
		var (rig10, mysticLightDevice11) = Id761(Cand1462(32306, 761), "MAG Z890 TOMAHAWK WIFI (MS-7E32)", V("V10a"));
		_t.Check("id761/probe-162-rejected", mysticLightDevice11 == null);
		num += rig10.Sim.SendCount;
		var (rig11, mysticLightDevice12) = Id761(Cand1462(32306, 761), "MAG Z890 TOMAHAWK WIFI (MS-7E32)", null, noReply52: true);
		_t.Check("id761/probe-error-rejected", mysticLightDevice12 == null);
		num += rig11.Sim.SendCount;
		var (rig12, mysticLightDevice13) = Id761(Cand1462(32306, 761), "MAG Z890 TOMAHAWK WIFI (MS-7E32)", null, noReply52: false, noReply50: true);
		_t.Check("id761/get50-fail-rejected", mysticLightDevice13 == null && !rig12.Port.Promoted);
		num += rig12.Sim.SendCount;
		_t.Eq("id761/negatives-zero-writes", 0, num);
		_t.Check("id761/identity-policy-no-set", !_fam.IdentityPolicy(CandCommon("", is761: true, 761)).Allows(HidReportKind.FeatureSet, Bytes(761, 81), out HidRateClass rate, out string reason));
		return;
		IL_015a:
		t.Check("id761/caps", (byte)ok != 0);
		var (rig13, mysticLightDevice14) = Id761(CandCommon("", is761: true, 761), "MAG X870 TOMAHAWK WIFI (MS-7E51)");
		_t.Check("id761/common-positive", mysticLightDevice14 != null && mysticLightDevice14.Id == "mystic:7e51" && rig13.Sim.SendCount == 0, mysticLightDevice14?.Id ?? "null");
		_t.Check("id761/ms-number", MysticLightFamily.MsNumber("MSI X (MS-7E51)") == "7e51" && MysticLightFamily.MsNumber("MSI X") == null && MysticLightFamily.MsNumber("MSI X (MS-7E5") == null && MysticLightFamily.MsNumber("MSI X (MS-7E5Q)") == null);
		var (rig14, mysticLightDevice15) = Id761(CandCommon("", is761: true, 761), "MEG X870E GODLIKE (MS-7E48)");
		_t.Check("id761/godlike-own-driver-not-v11", mysticLightDevice15 == null && rig14.Port.Promoted && rig14.Sim.SendCount == 0 && rig14.Sim.FeatureSetLog.Count == 0 && MysticLightFamily.Extra761Ms.Count == 0);
		var (rig15, mysticLightDevice16) = Id761(CandCommon("", is761: true, 761), "MAG X870 TOMAHAWK WIFI (MS-7E51)", null, noReply52: true);
		_t.Check("id761/common-no-0x52-read", mysticLightDevice16 != null && mysticLightDevice16.Id == "mystic:7e51" && rig15.Sim.SendCount == 0 && rig15.Sim.FeatureGetLog.Count == 1 && rig15.Sim.FeatureGetLog[0][0] == 80, string.Join(" | ", rig15.Sim.FeatureGetLog.Select((byte[] x) => x[0].ToString("X2"))));
		byte[] array2 = MysticLightStateBuilder.Config761();
		byte[] array3 = new byte[16]
		{
			1, 255, 0, 128, 0, 0, 0, 0, 0, 0,
			0, 0, 0, 3, 149, 30
		};
		array3.CopyTo(array2, 177);
		array2[1] = 119;
		Rig rig16;
		(rig16, mysticLightDevice2) = Id761(CandCommon("", is761: true, 761), "MAG X870 TOMAHAWK WIFI (MS-7E51)", null, noReply52: false, noReply50: false, array2);
		if (mysticLightDevice2 != null)
		{
			rig16.Apply(new RgbOutput
			{
				Kind = RgbOutputKind.Frame,
				Frame = new Rgb8[mysticLightDevice2.Zones.Sum((RgbZone z) => z.LedCount)]
			});
		}
		byte[] array4 = rig16.Sets.FirstOrDefault((byte[] x) => x.Length != 0 && x[0] == 80);
		byte[] array5 = MysticLightStateBuilder.Config761();
		t2 = _t;
		if (array4 != null && array4.AsSpan(177, 16).SequenceEqual(array3) && array4.AsSpan(0, 65).SequenceEqual(array5.AsSpan(0, 65)) && array4.AsSpan(273).SequenceEqual(array5.AsSpan(273)) && mysticLightDevice2.FieldLine.Contains("board_rows=kept"))
		{
			Mystic761Policy policy = mysticLightDevice2.Policy761;
			if (policy != null)
			{
				ok2 = ((!policy.Allows(HidReportKind.FeatureSet, array5, out rate, out reason)) ? 1 : 0);
				goto IL_050e;
			}
		}
		ok2 = 0;
		goto IL_050e;
	}

	private void HardwareRows()
	{
		var (rig, d) = Id185(31889, V("V1b"));
		rig.Apply(HwAll(d, new RgbHwIntent(HwMode.Breath, Green, 50, 50)));
		_t.Eq("V6/one-get-two-sets", "2/2", rig.Sim.FeatureGetLog.Count + "/" + rig.Sim.FeatureSetLog.Count);
		Same("V6/step1-get-is-v1a", "V1a", At(rig.Sim.FeatureGetLog, 1));
		Same("V6a/replay", "V6a", At(rig.Sets, 0));
		Same("V6b/state", "V6b", At(rig.Sets, 1));
		IReadOnlyList<string> readOnlyList = rig.Trace.Only("hid ");
		RgbTest t = _t;
		int ok;
		if (readOnlyList.Count >= 3)
		{
			if (readOnlyList[readOnlyList.Count - 3] == "hid getf 52")
			{
				if (readOnlyList[readOnlyList.Count - 2].StartsWith("hid setf 52"))
				{
					ok = (readOnlyList[readOnlyList.Count - 1].StartsWith("hid setf 52") ? 1 : 0);
					goto IL_0163;
				}
			}
		}
		ok = 0;
		goto IL_0163;
		IL_0163:
		t.Check("V6/order-get-replay-state", (byte)ok != 0, string.Join(" | ", readOnlyList));
		Single185("V7/state", 31889, "V1b", (MysticLightDevice dd) => HwAll(dd, new RgbHwIntent(HwMode.Rainbow, Red, 100, 100)), "V1b", "V7");
		(Rig, MysticLightDevice?) tuple2 = Single185("V8/state", 31889, "V1b", (MysticLightDevice dd) => HwAll(dd, new RgbHwIntent(HwMode.Static, White, 0, 30)), "V1b", "V8");
		Rig item = tuple2.Item1;
		MysticLightDevice item2 = tuple2.Item2;
		int callCount = item.Sim.CallCount;
		item.Clock.Advance(1000L);
		item.Apply(HwAll(item2, new RgbHwIntent(HwMode.Static, White, 0, 30)));
		_t.Eq("hw/unchanged-no-traffic", callCount, item.Sim.CallCount);
		Single185("V9/off", 31889, "V1b", (MysticLightDevice _) => new RgbOutput
		{
			Kind = RgbOutputKind.Off
		}, "V1b", "V9");
		(string, ushort, string, RgbHwIntent)[] array = new (string, ushort, string, RgbHwIntent)[3]
		{
			("V10b/state", 31621, "V10b", new RgbHwIntent(HwMode.Static, Teal, 0, 100)),
			("V10c/state", 31511, "V10c", new RgbHwIntent(HwMode.Static, Teal, 0, 100)),
			("V10d/state", 31568, "V10d", new RgbHwIntent(HwMode.Rainbow, Teal, 50, 100))
		};
		for (int num = 0; num < array.Length; num++)
		{
			var (text, pid, vecId, i) = array[num];
			var (rig2, d2) = Id185(pid, V("V10a"));
			rig2.Apply(HwAll(d2, i));
			Same(text, vecId, At(rig2.Sets, 0));
			_t.Eq(text + "-single-set-no-get", "1/1", rig2.Sim.FeatureSetLog.Count + "/" + rig2.Sim.FeatureGetLog.Count);
		}
		Single185("V15/state", 31840, "V1b", (MysticLightDevice dd) => HwAll(dd, new RgbHwIntent(HwMode.Static, Purple, 0, 100)), "V1b", "V15");
		Single185("V16/per-device", 32008, "V1b", (MysticLightDevice _) => Hw(new RgbHwIntent(HwMode.Static, White, 0, 100), new RgbHwIntent(HwMode.Static, Green, 0, 100), new RgbHwIntent(HwMode.Static, Blue, 0, 100), new RgbHwIntent(HwMode.Static, Red, 0, 100), new RgbHwIntent(HwMode.Static, Yellow, 0, 100)), "V1b", "V16");
		Single185("V17b/state", 31890, "V17a", (MysticLightDevice dd) => HwAll(dd, new RgbHwIntent(HwMode.Static, Red, 0, 100)), "V17a", "V17b");
		Single185("V14b/state", 31890, "V3a", (MysticLightDevice dd) => HwAll(dd, new RgbHwIntent(HwMode.Rainbow, Red, 100, 100)), "V3a", "V14b");
		var (rig3, mysticLightDevice) = Id185(31890, V("V1b"));
		rig3.Apply(new RgbOutput
		{
			Kind = RgbOutputKind.Frame,
			Streaming = true,
			Frame = Fill((40, Mid))
		});
		Same("V14a/enter-is-v3a", "V3a", At(rig3.Sets, 0));
		_t.Check("V14a/frame-after-enter", At(rig3.Sets, 1).Length == 725 && rig3.Sets[1][0] == 83 && (mysticLightDevice?.InDirectMode ?? false));
		rig3.Reply52 = V("V3a");
		rig3.Apply(HwAll(mysticLightDevice, new RgbHwIntent(HwMode.Static, Blue, 0, 100)));
		Same("V14a/replay-of-enable-state", "V3a", At(rig3.Sets, 2));
		Same("V14a/state-from-baseline", "V14a", At(rig3.Sets, 3));
		RgbTest t2 = _t;
		int ok2;
		if (mysticLightDevice != null && !mysticLightDevice.InDirectMode)
		{
			MysticActivePolicy policy = mysticLightDevice.Policy;
			ok2 = ((policy != null && !policy.Direct) ? 1 : 0);
		}
		else
		{
			ok2 = 0;
		}
		t2.Check("V14a/left-direct", (byte)ok2 != 0);
	}

	private void StreamRows()
	{
		Rig item = Id185(31889, V("V1b")).Item1;
		Rgb8[] frame = Fill((6, Red), (1, Green), (1, Blue), (40, Mid), (40, White));
		item.Apply(new RgbOutput
		{
			Kind = RgbOutputKind.Frame,
			Streaming = true,
			Frame = frame
		});
		Same("V3a/enter-before-first-frame", "V3a", At(item.Sets, 0));
		Same("V4/frame", "V4", At(item.Sets, 1));
		item.Clock.Advance(40L);
		item.Apply(new RgbOutput
		{
			Kind = RgbOutputKind.Frame,
			Streaming = true,
			Frame = frame
		});
		_t.Eq("stream/identical-frame-skipped", 2, item.Sets.Count);
		item.Clock.Advance(40L);
		item.Apply(new RgbOutput
		{
			Kind = RgbOutputKind.Off
		});
		Same("V9b/off-in-direct", "V9b", At(item.Sets, 2));
		Rig item2 = Id185(31889, V("V1b")).Item1;
		for (int i = 0; i < 20; i++)
		{
			item2.Apply(new RgbOutput
			{
				Kind = RgbOutputKind.Frame,
				Streaming = true,
				Frame = Fill((88, new Rgb8((byte)(i * 10), 1, 2)))
			});
			item2.Clock.Advance(40L);
		}
		int num = Enumerable.Count(item2.Sets, (byte[] s) => s[0] == 82);
		int num2 = Enumerable.Count(item2.Sets, (byte[] s) => s[0] == 83);
		_t.Eq("stream/no-52-streaming", "1/20", num + "/" + num2);
		var (rig, mysticLightDevice) = Id185(31889, V("V1b"));
		rig.Apply(new RgbOutput
		{
			Kind = RgbOutputKind.Frame,
			Streaming = false,
			Frame = Fill((6, Red), (1, Green), (1, Blue), (40, White), (40, Yellow))
		});
		_t.Check("stream/one-shot-uniform-uses-hw", rig.Sets.Count == 2 && rig.Sets.All((byte[] s) => s[0] == 82) && rig.Sets[1][74] == 1 && rig.Sets[1][75] == byte.MaxValue && rig.Sets[1][76] == 0 && mysticLightDevice != null && !mysticLightDevice.InDirectMode);
		Rig item3 = Id185(31889, V("V1b")).Item1;
		item3.Apply(new RgbOutput
		{
			Kind = RgbOutputKind.Frame,
			Streaming = false,
			Frame = Fill((6, Red), (1, Green), (1, Blue), (20, White), (20, Red), (40, Yellow))
		});
		_t.Check("stream/one-shot-multicolour-uses-53", item3.Sets.Count == 2 && item3.Sets[0][0] == 82 && item3.Sets[1][0] == 83);
	}

	private void ZoneRows()
	{
		(string, ushort, string)[] array = new (string, ushort, string)[4]
		{
			("zone/7d46", 32070, "V1b"),
			("zone/7c84-zone-based", 31876, "V1b"),
			("zone/7c59-disabled", 31833, "V1b"),
			("zone/7b85-162", 31621, "V10a")
		};
		for (int i = 0; i < array.Length; i++)
		{
			var (text, pid, id) = array[i];
			var (rig, mysticLightDevice) = Id185(pid, V(id));
			if (mysticLightDevice == null)
			{
				_t.Check(text + "/identified", ok: false, "not identified");
				continue;
			}
			int item = mysticLightDevice.Zones.Sum((RgbZone z) => z.LedCount);
			rig.Apply(new RgbOutput
			{
				Kind = RgbOutputKind.Frame,
				Streaming = true,
				Frame = Fill((item, Red))
			});
			int sendCount = rig.Sim.SendCount;
			rig.Clock.Advance(500L);
			Rgb8[] array2 = Fill((item, Blue));
			array2[0] = Red;
			rig.Apply(new RgbOutput
			{
				Kind = RgbOutputKind.Frame,
				Streaming = false,
				Frame = array2
			});
			rig.Clock.Advance(500L);
			rig.Apply(new RgbOutput
			{
				Kind = RgbOutputKind.Off
			});
			_t.Check(text + "/never-53", sendCount == 0 && rig.Sets.Count > 0 && rig.Sets.All((byte[] s) => s[0] == 82) && mysticLightDevice.Caps.Class == RgbClass.UsbZone && mysticLightDevice.Caps.StreamMaxFps == 0, "stream sends " + sendCount + ", sets " + rig.Sets.Count);
			_t.Eq(text + "/policy-refuses-53", TxResult.NotPermitted, rig.Port.Send(HidReportKind.FeatureSet, V("V4")));
		}
	}

	private void SetOnly761Rows()
	{
		var (rig, mysticLightDevice) = Id761(CandCommon("7E56ACK", is761: true, 761), "B850 GAMING PLUS WIFI (MS-7E56)");
		if (mysticLightDevice == null)
		{
			_t.Check("response761/identified", ok: false);
			return;
		}
		int count = rig.Trace.Events.Count;
		RgbOutput o = new RgbOutput
		{
			Kind = RgbOutputKind.Frame,
			Streaming = true,
			Frame = Enumerable.Repeat(Red, 960).ToArray()
		};
		rig.Apply(o);
		string[] array = (from e in rig.Trace.Events.Skip(count)
			where e.StartsWith("hid setf") || e.StartsWith("hid getf")
			select e).ToArray();
		_t.Check("setonly761/config-then-four-writes-no-ack", array.Length == 5 && array[0].StartsWith("hid setf 50") && array.Skip(1).All((string e) => e.StartsWith("hid setf 51")));
		_t.Check("setonly761/no-frame-reads", !rig.Sim.FeatureGetLog.Any((byte[] b) => b[0] == 81));
		_t.Check("setonly761/7e56-fifteen-fps", mysticLightDevice.Caps.StreamMaxFps == 15 && mysticLightDevice.HidPort.Caps.StreamMaxFps == 15);
		rig.Clock.Advance(1000L);
		int callCount = rig.Sim.CallCount;
		rig.Apply(o);
		_t.Eq("setonly761/unchanged-no-io", callCount, rig.Sim.CallCount);
		RgbOutput o2 = new RgbOutput
		{
			Kind = RgbOutputKind.Frame,
			Streaming = true,
			Frame = Enumerable.Repeat(Blue, 960).ToArray()
		};
		rig.Apply(o2);
		int count2 = rig.Sets.Count;
		rig.Clock.Advance(100L);
		long nowMs = rig.Clock.NowMs;
		rig.Apply(o);
		_t.Check("setonly761/no-200ms-worker-sleep", rig.Sets.Count == count2 + 4 && rig.Clock.NowMs == nowMs);
		rig.Clock.Advance(150L);
		rig.Apply(o);
		_t.Check("setonly761/frame-after-quiet-window", rig.Sets.Count == count2 + 4);
		Mystic761Policy policy = mysticLightDevice.Policy761;
		_t.Check("setonly761/active-get-refused", !policy.Allows(HidReportKind.FeatureGet, MysticLightStateBuilder.ProbeRequest(81, 727), out HidRateClass rate, out string reason));
		_t.Check("setonly761/next-write-needs-no-ack", policy.Allows(HidReportKind.FeatureSet, rig.Sets.Last(), out rate, out reason));
		_t.Check("setonly761/short-get-refused", !policy.Allows(HidReportKind.FeatureGet, Bytes(290, 81), out rate, out reason));
		for (int num = 0; num < 4; num++)
		{
			(Rig, MysticLightDevice?) tuple2 = Id761(CandCommon("7E56ACKFAIL" + num, is761: true, 761), "B850 GAMING PLUS WIFI (MS-7E56)");
			Rig item = tuple2.Item1;
			MysticLightDevice item2 = tuple2.Item2;
			int callCount2 = item.Sim.CallCount;
			item.Sim.FailAt.Add(callCount2 + 2 + num);
			item.Apply(o);
			_t.Check("setonly761/write-failure-stops-header-" + num, item.Sim.CallCount == callCount2 + 2 + num && item2.Port.Health == DeviceHealthState.Disabled);
			item.Clock.Advance(1000L);
			item.Apply(o2);
			_t.Eq("setonly761/write-failure-no-more-io-" + num, callCount2 + 2 + num, item.Sim.CallCount);
		}
		var (rig2, mysticLightDevice2) = Id761(CandCommon("OTHER761", is761: true, 761), "MAG X870 TOMAHAWK WIFI (MS-7E51)");
		rig2.Apply(o);
		_t.Check("setonly761/other-model-retains-protocol", mysticLightDevice2.Caps.StreamMaxFps == 15 && !rig2.Sim.FeatureGetLog.Any((byte[] b) => b[0] == 81) && rig2.Sets.Count == 5);
	}

	private void Timing761Rows()
	{
		var (rig, mysticLightDevice) = Id761(CandCommon("TIMING761", is761: true, 761), "MAG X870 TOMAHAWK WIFI (MS-7E51)");
		if (mysticLightDevice == null)
		{
			_t.Check("timing761/identified", ok: false);
			return;
		}
		rig.SetFeatureDelay = (byte[] bytes) =>
		{
			int result = ((bytes[0] != 80) ? ((bytes[2] != 8) ? (90 + bytes[3]) : 93) : 11);
			return result;
		};
		string prefix = "mystic 761 timing device=" + mysticLightDevice.Id;
		int callCount = rig.Sim.CallCount;
		rig.Apply(new RgbOutput
		{
			Kind = RgbOutputKind.Frame,
			Streaming = true,
			Frame = new Rgb8[960]
		});
		string text = RgbSelftestRunner.Capture.Lines.Last((string l) => l.Contains(prefix, StringComparison.Ordinal));
		_t.Check("timing761/slow-reports-attributed-without-probes", rig.Sim.CallCount == callCount + 5 && text.Contains("apply_ms=377 apply_max_ms=377", StringComparison.Ordinal) && text.Contains("config50[len=290,n=1,ms=11,max_ms=11,last=Ok]", StringComparison.Ordinal) && text.Contains("feature_len=761", StringComparison.Ordinal) && text.Contains("Jaf[len=727,n=1,ms=93,max_ms=93,last=Ok]", StringComparison.Ordinal) && text.Contains("Jargb3[len=727,n=1,ms=92,max_ms=92,last=Ok]", StringComparison.Ordinal));
		_t.Check("timing761/four-header-io-ceiling-excludes-config", text.Contains("changed_completed=1 changed_headers=4 changed_stream_ms=366", StringComparison.Ordinal) && text.Contains("accepted_changed_fps_x1000=2652 io_ceiling_fps_x1000=2732 transport_bound=1", StringComparison.Ordinal) && text.Contains("connected_headers=unknown padded_len=761", StringComparison.Ordinal) && text.Length <= 1024);
		int num = RgbSelftestRunner.Capture.Count(prefix);
		int callCount2 = rig.Sim.CallCount;
		for (int num2 = 0; num2 < 50; num2++)
		{
			rig.Clock.Advance(100L);
			rig.Apply(new RgbOutput
			{
				Kind = RgbOutputKind.Frame,
				Streaming = true,
				Frame = new Rgb8[960]
			});
		}
		_t.Check("timing761/unchanged-frames-no-io-or-log-flood", rig.Sim.CallCount == callCount2 && RgbSelftestRunner.Capture.Count(prefix) == num);
		rig.Clock.Advance(60000L);
		Rgb8[] array = new Rgb8[960];
		array[0] = Red;
		rig.Apply(new RgbOutput
		{
			Kind = RgbOutputKind.Frame,
			Streaming = true,
			Frame = array
		});
		string text2 = RgbSelftestRunner.Capture.Lines.Last((string l) => l.Contains(prefix, StringComparison.Ordinal));
		_t.Check("timing761/window-only-changed-header", rig.Sim.CallCount == callCount2 + 1 && RgbSelftestRunner.Capture.Count(prefix) == num + 1 && text2.Contains("unchanged_headers=203", StringComparison.Ordinal) && text2.Contains("Jargb1[len=727,n=1,ms=90,max_ms=90,last=Ok]", StringComparison.Ordinal) && text2.Contains("Jaf[len=727,n=0,ms=0,max_ms=0,last=none]", StringComparison.Ordinal));
		_t.Check("timing761/one-genuinely-changed-header-higher-ceiling", text2.Contains("changed_completed=1 changed_headers=1 changed_stream_ms=90", StringComparison.Ordinal) && text2.Contains("io_ceiling_fps_x1000=11111 transport_bound=1", StringComparison.Ordinal) && rig.Sets.Last()[2] == 4 && rig.Sets.Last()[3] == 0);
		mysticLightDevice.Reinit(RgbReinitReason.Resume);
		rig.Clock.Advance(100L);
		rig.Sim.FailAt.Add(rig.Sim.CallCount + 1);
		rig.Apply(new RgbOutput
		{
			Kind = RgbOutputKind.Frame,
			Streaming = true,
			Frame = array
		});
		string text3 = RgbSelftestRunner.Capture.Lines.Last((string l) => l.Contains(prefix, StringComparison.Ordinal));
		_t.Check("timing761/failure-and-reinit-not-success", text3.Contains("completed=0", StringComparison.Ordinal) && text3.Contains("reinits=1 last_reinit=Resume", StringComparison.Ordinal) && text3.Contains("Jaf[len=727,n=1,ms=93,max_ms=93,last=BusError]", StringComparison.Ordinal) && text3.Contains("readback=not_sampled", StringComparison.Ordinal));
		_t.Check("timing761/failed-partial-frame-no-success-fps", text3.Contains("changed_completed=0 changed_headers=0 changed_stream_ms=0", StringComparison.Ordinal) && text3.Contains("io_ceiling_fps_x1000=unknown transport_bound=unknown", StringComparison.Ordinal));
		var (rig2, mysticLightDevice2) = Id761(CandCommon("TIMING_FAST", is761: true, 761), "MAG X870 TOMAHAWK WIFI (MS-7E51)");
		if (mysticLightDevice2 == null)
		{
			_t.Check("timing761/fast-identified", ok: false);
			return;
		}
		rig2.SetFeatureDelay = (byte[] _) => 10;
		string fastPrefix = "mystic 761 timing device=" + mysticLightDevice2.Id;
		Rgb8[] frame = Enumerable.Repeat(Red, 960).ToArray();
		rig2.Apply(new RgbOutput
		{
			Kind = RgbOutputKind.Frame,
			Streaming = true,
			Frame = frame
		});
		string text4 = RgbSelftestRunner.Capture.Lines.Last((string l) => l.Contains(fastPrefix, StringComparison.Ordinal));
		_t.Check("timing761/fast-transport-negative-control", text4.Contains("changed_completed=1 changed_headers=4 changed_stream_ms=40", StringComparison.Ordinal) && text4.Contains("io_ceiling_fps_x1000=25000 transport_bound=0", StringComparison.Ordinal));
		int callCount3 = rig2.Sim.CallCount;
		rig2.Clock.Advance(60000L);
		rig2.Apply(new RgbOutput
		{
			Kind = RgbOutputKind.Frame,
			Streaming = true,
			Frame = frame
		});
		string text5 = RgbSelftestRunner.Capture.Lines.Last((string l) => l.Contains(fastPrefix, StringComparison.Ordinal));
		_t.Check("timing761/unchanged-window-zero-accepted-unknown-io-ceiling", rig2.Sim.CallCount == callCount3 && text5.Contains("changed_completed=0 changed_headers=0 changed_stream_ms=0 accepted_changed_fps_x1000=0", StringComparison.Ordinal) && text5.Contains("io_ceiling_fps_x1000=unknown transport_bound=unknown", StringComparison.Ordinal));
	}

	private void Writes761Rows()
	{
		var (rig, d) = Id761(Cand1462(32306, 761), "MAG Z890 TOMAHAWK WIFI (MS-7E32)");
		if (d == null)
		{
			_t.Check("v761/identified", ok: false);
			return;
		}
		Rgb8[] array = new Rgb8[960];
		for (int i = 0; i < 30; i++)
		{
			array[240 + i] = Orange;
		}
		rig.Apply(new RgbOutput
		{
			Kind = RgbOutputKind.Frame,
			Streaming = true,
			Frame = array
		});
		Same("V11/config-first", "V11", At(rig.Sets, 0));
		string actual = string.Join(",", from s in rig.Sets.Skip(1)
			select (s.Length <= 3) ? "?" : (s[2].ToString("X2") + s[3].ToString("X2")));
		_t.Eq("v761/header-order-jaf-first", "0800,0400,0401,0402", actual);
		_t.Check("v761/accepted-frame-diagnostic", RgbSelftestRunner.Capture.Lines.Any((string l) => l.Contains("mystic 761 first frame accepted on " + d.Id + " config_done=1 protocol=set_only headers=Jaf,Jargb1,Jargb2,Jargb3", StringComparison.Ordinal)));
		Same("V12/jargb2", "V12", At(rig.Sets, 3));
		rig.Clock.Advance(100L);
		Rgb8[] array2 = (Rgb8[])array.Clone();
		array2[0] = Red;
		rig.Apply(new RgbOutput
		{
			Kind = RgbOutputKind.Frame,
			Streaming = true,
			Frame = array2
		});
		_t.Check("v761/changed-headers-only", rig.Sets.Count == 6 && rig.Sets[5][2] == 4 && rig.Sets[5][3] == 0, "sets " + rig.Sets.Count);
		RgbTest t = _t;
		Mystic761Policy policy = d.Policy761;
		t.Check("v761/config-once", policy != null && policy.ConfigDone && !policy.Allows(HidReportKind.FeatureSet, V("V11"), out HidRateClass rate, out string reason));
		rig.Clock.Advance(100L);
		rig.Apply(new RgbOutput
		{
			Kind = RgbOutputKind.Off
		});
		_t.Check("v761/off-black-changed-only", rig.Sets.Count == 8 && rig.Sets[6][2] == 4 && rig.Sets[6][3] == 0 && rig.Sets[7][3] == 1 && rig.Sets.Skip(6).All((byte[] s) => s.Skip(7).All((byte b) => b == 0)), "sets " + rig.Sets.Count);
		_t.Check("v761/never-50-twice-never-52", Enumerable.Count(rig.Sets, (byte[] s) => s[0] == 80) == 1 && rig.Sets.All((byte[] s) => s[0] != 82 && s[0] != 83));
		Mystic761Policy policy2 = d.Policy761;
		_t.Check("v761/policy-shapes", !policy2.Allows(HidReportKind.FeatureSet, With(V("V12"), 2, 6, 0), out rate, out reason) && !policy2.Allows(HidReportKind.FeatureSet, With(V("V12"), 6, default(byte)), out rate, out reason) && !policy2.Allows(HidReportKind.FeatureSet, With(V("V12"), 6, 241), out rate, out reason) && !policy2.Allows(HidReportKind.FeatureSet, With(V("V12"), 6, 1), out rate, out reason) && !policy2.Allows(HidReportKind.FeatureSet, Bytes(761, 81), out rate, out reason) && !policy2.Allows(HidReportKind.FeatureGet, Bytes(500, 81), out rate, out reason) && policy2.Allows(HidReportKind.FeatureSet, V("V12"), out rate, out reason));
	}

	private void Header761Rows()
	{
		var (rig, mysticLightDevice) = Id761(CandCommon("HEADER_LEGACY", is761: true, 761), "MAG X870 TOMAHAWK WIFI (MS-7E51)");
		if (mysticLightDevice == null)
		{
			_t.Check("headers761/legacy-identified", ok: false);
			return;
		}
		RgbTest t = _t;
		IRgbDeviceExtras rgbDeviceExtras = mysticLightDevice;
		t.Check("headers761/controls-and-legacy-default", rgbDeviceExtras != null && (object)((IRgbDeviceExtras)mysticLightDevice).Fans == null && rgbDeviceExtras.NamedZones.SequenceEqual(new string[4] { "jargb1", "jargb2", "jargb3", "jaf" }) && mysticLightDevice.Zones.All((RgbZone z) => z.LedCount == 240 && z.MaxLeds == 240));
		Rgb8[] array = (from i in Enumerable.Range(0, 960)
			select new Rgb8((byte)(i % 251), (byte)(i / 240 * 50), (byte)(i % 17))).ToArray();
		rig.Apply(new RgbOutput
		{
			Kind = RgbOutputKind.Frame,
			Streaming = true,
			Frame = array
		});
		bool flag = rig.Sets.Count == 5;
		for (int num = 0; num < 4; num++)
		{
			(byte, byte) tuple2 = MysticLightStateBuilder.Header761(num);
			byte h0 = tuple2.Item1;
			byte h1 = tuple2.Item2;
			byte[] array2 = rig.Sets.Single((byte[] s) => s[0] == 81 && s[2] == h0 && s[3] == h1);
			flag &= array2[6] == 240;
			for (int num2 = 0; num2 < 240; num2++)
			{
				Rgb8 rgb = array[num * 240 + num2];
				flag &= array2[7 + 3 * num2] == rgb.R && array2[8 + 3 * num2] == rgb.G && array2[9 + 3 * num2] == rgb.B;
			}
		}
		_t.Check("headers761/default-four-independent-chains-preserved", flag);
		var (rig2, od) = Id761(CandCommon("HEADER_ONE", is761: true, 761), "MAG X870 TOMAHAWK WIFI (MS-7E51)", null, noReply52: false, noReply50: false, null, (Rig r) =>
		{
			string[] array7 = new string[3] { "jargb2", "jargb3", "jaf" };
			foreach (string text4 in array7)
			{
				r.Options["z:" + text4] = "off";
			}
			r.SetFeatureDelay = (byte[] s) => (s[0] != 80) ? 93 : 0;
		});
		if (od == null)
		{
			_t.Check("headers761/one-identified", ok: false);
			return;
		}
		Rgb8[] frame = Enumerable.Repeat(Red, 960).ToArray();
		rig2.Apply(new RgbOutput
		{
			Kind = RgbOutputKind.Frame,
			Streaming = true,
			Frame = frame
		});
		_t.Check("headers761/disabled-clear-once-no-count-zero", rig2.Sets.Count == 5 && (from s in rig2.Sets.Skip(1)
			where s[2] != 4 || s[3] != 0
			select s).All((byte[] s) => s[6] == 240 && s.Skip(7).All((byte b) => b == 0)) && rig2.Sets.Where((byte[] s) => s[0] == 81).All((byte[] s) => s[6] != 0));
		string text = RgbSelftestRunner.Capture.Lines.Last((string l) => l.Contains("mystic 761 timing device=" + od.Id));
		_t.Check("headers761/explicit-topology-and-predicted-ceiling", text.Contains("enabled_headers=1 enabled_mask=1 configured_leds=240,240,240,240") && text.Contains("predicted_enabled_io_ceiling_fps_x1000=10752") && text.Contains("connected_headers=unknown"));
		rig2.Clock.Advance(60000L);
		int callCount = rig2.Sim.CallCount;
		long nowMs = rig2.Clock.NowMs;
		rig2.Apply(new RgbOutput
		{
			Kind = RgbOutputKind.Frame,
			Streaming = true,
			Frame = Enumerable.Repeat(Blue, 960).ToArray()
		});
		_t.Check("headers761/one-active-93ms-not-four-372ms", rig2.Sim.CallCount == callCount + 1 && rig2.Clock.NowMs - nowMs == 93 && rig2.Sets.Last()[2] == 4 && rig2.Sets.Last()[3] == 0);
		string text2 = RgbSelftestRunner.Capture.Lines.Last((string l) => l.Contains("mystic 761 timing device=" + od.Id));
		_t.Check("headers761/accepted-active-frame-ceiling", text2.Contains("changed_completed=1 changed_headers=1 changed_stream_ms=93") && text2.Contains("io_ceiling_fps_x1000=10752") && text2.Contains("disabled_skipped=3"));
		rig2.Options["z:jargb2"] = "on";
		rig2.Clock.Advance(1000L);
		callCount = rig2.Sim.CallCount;
		rig2.Apply(new RgbOutput
		{
			Kind = RgbOutputKind.Frame,
			Streaming = true,
			Frame = Enumerable.Repeat(Blue, 960).ToArray()
		});
		_t.Check("headers761/reenable-repopulates-independent-header", rig2.Sim.CallCount == callCount + 1 && rig2.Sets.Last()[2] == 4 && rig2.Sets.Last()[3] == 1 && rig2.Sets.Last().Skip(7).Where((byte _, int i) => i % 3 == 2)
			.All((byte b) => b == byte.MaxValue));
		rig2.Options["z:jargb1"] = "off";
		rig2.Clock.Advance(1000L);
		callCount = rig2.Sim.CallCount;
		rig2.Apply(new RgbOutput
		{
			Kind = RgbOutputKind.Frame,
			Streaming = true,
			Frame = frame
		});
		RgbTest t2 = _t;
		int ok;
		if (rig2.Sim.CallCount == callCount + 2)
		{
			List<byte[]> sets = rig2.Sets;
			if (sets[sets.Count - 2][3] == 0)
			{
				List<byte[]> sets2 = rig2.Sets;
				ok = (sets2[sets2.Count - 2].Skip(7).All((byte b) => b == 0) ? 1 : 0);
				goto IL_06f8;
			}
		}
		ok = 0;
		goto IL_06f8;
		IL_06f8:
		t2.Check("headers761/disable-clears-previous-color-before-skip", (byte)ok != 0);
		rig2.Clock.Advance(1000L);
		callCount = rig2.Sim.CallCount;
		rig2.Apply(new RgbOutput
		{
			Kind = RgbOutputKind.Off
		});
		_t.Check("headers761/off-clears-all-remaining-colors", rig2.Sim.CallCount == callCount + 1 && rig2.Sets.Last().Skip(7).All((byte b) => b == 0));
		var (rig3, mysticLightDevice2) = Id761(CandCommon("HEADER_PARTIAL", is761: true, 761), "MAG X870 TOMAHAWK WIFI (MS-7E51)", null, noReply52: false, noReply50: false, null, (Rig r) =>
		{
			r.Counts[0] = 24;
		});
		if (mysticLightDevice2 == null)
		{
			_t.Check("headers761/partial-identified", ok: false);
			return;
		}
		_t.Check("headers761/explicit-count-render-plan", mysticLightDevice2.Zones.Select((RgbZone z) => z.LedCount).SequenceEqual(new int[4] { 24, 240, 240, 240 }) && mysticLightDevice2.Zones.All((RgbZone z) => z.MaxLeds == 240));
		Rgb8[] array3 = (from i in Enumerable.Range(0, 744)
			select new Rgb8((byte)(i % 255), (byte)(i % 13), (byte)(i % 7))).ToArray();
		rig3.Apply(new RgbOutput
		{
			Kind = RgbOutputKind.Frame,
			Streaming = true,
			Frame = array3
		});
		byte[][] array4 = rig3.Sets.Where((byte[] s) => s[0] == 81 && s[2] == 4 && s[3] == 0).ToArray();
		_t.Check("headers761/first-short-frame-clears-full-unknown-tail", array4.Length == 2 && array4[0][6] == 240 && array4[0].Skip(7).All((byte b) => b == 0) && array4[1].Length == 727 && array4[1][6] == 24 && array4[1].Skip(79).All((byte b) => b == 0));
		bool flag2 = true;
		for (int num3 = 0; num3 < 24; num3++)
		{
			flag2 &= array4[1][7 + 3 * num3] == array3[num3].R && array4[1][8 + 3 * num3] == array3[num3].G && array4[1][9 + 3 * num3] == array3[num3].B;
		}
		_t.Check("headers761/short-frame-retains-index-order", flag2);
		rig3.Clock.Advance(1000L);
		callCount = rig3.Sim.CallCount;
		rig3.Apply(new RgbOutput
		{
			Kind = RgbOutputKind.Frame,
			Streaming = true,
			Frame = array3
		});
		_t.Eq("headers761/unchanged-short-frame-no-io", callCount, rig3.Sim.CallCount);
		mysticLightDevice2.Reinit(RgbReinitReason.Resume);
		rig3.Clock.Advance(1000L);
		callCount = rig3.Sets.Count;
		rig3.Apply(new RgbOutput
		{
			Kind = RgbOutputKind.Frame,
			Streaming = true,
			Frame = array3
		});
		byte[][] array5 = (from s in rig3.Sets.Skip(callCount)
			where s[2] == 4 && s[3] == 0
			select s).ToArray();
		_t.Check("headers761/resume-clears-before-short-frame", array5.Length == 2 && array5[0][6] == 240 && array5[0].Skip(7).All((byte b) => b == 0) && array5[1][6] == 24);
		rig3.Options["z:jargb1"] = "off";
		rig3.Clock.Advance(1000L);
		callCount = rig3.Sets.Count;
		rig3.Apply(new RgbOutput
		{
			Kind = RgbOutputKind.Frame,
			Streaming = true,
			Frame = array3
		});
		_t.Check("headers761/disable-short-chain-clears-full-tail", rig3.Sets.Count == callCount + 1 && rig3.Sets.Last()[6] == 240 && rig3.Sets.Last().Skip(7).All((byte b) => b == 0));
		rig3.Options["z:jargb1"] = "on";
		rig3.Clock.Advance(1000L);
		callCount = rig3.Sets.Count;
		rig3.Apply(new RgbOutput
		{
			Kind = RgbOutputKind.Frame,
			Streaming = true,
			Frame = array3
		});
		_t.Check("headers761/reenable-short-chain-needs-no-second-clear", rig3.Sets.Count == callCount + 1 && rig3.Sets.Last()[6] == 24);
		rig3.Clock.Advance(1000L);
		callCount = rig3.Sets.Count;
		rig3.Apply(new RgbOutput
		{
			Kind = RgbOutputKind.Off
		});
		_t.Check("headers761/off-clears-long-and-short-headers", rig3.Sets.Skip(callCount).Count() == 4 && rig3.Sets.Skip(callCount).All((byte[] s) => s[6] == 240 && s.Skip(7).All((byte b) => b == 0)));
		rig3.Hold.SetPolicy(RgbPolicy.HoldGame);
		callCount = rig3.Sim.CallCount;
		bool flag3 = rig3.Port.BeginBurst(9000L);
		if (flag3)
		{
			try
			{
				mysticLightDevice2.Apply(new RgbOutput
				{
					Kind = RgbOutputKind.Frame,
					Streaming = true,
					Frame = array3
				});
			}
			finally
			{
				rig3.Port.EndBurst();
			}
		}
		int callCount2 = rig3.Sim.CallCount;
		_t.Check("headers761/hold-one-complete-burst-then-silent", flag3 && callCount2 == callCount + 4 && !rig3.Port.BeginBurst(9000L) && rig3.Sim.CallCount == callCount2);
		rig3.Hold.SetPolicy(RgbPolicy.Animate);
		rig3.Counts[0] = 12;
		callCount = rig3.Sets.Count;
		MysticLightDevice mysticLightDevice3 = rig3.Identify(_fam, SimSmbios.Build("Micro-Star International Co., Ltd.", "MAG X870 TOMAHAWK WIFI (MS-7E51)"));
		_t.Check("headers761/count-reduction-rediscovery-does-not-write", mysticLightDevice3 != null && rig3.Sets.Count == callCount && mysticLightDevice3.Zones[0].LedCount == 12);
		rig3.Clock.Advance(1000L);
		rig3.Apply(new RgbOutput
		{
			Kind = RgbOutputKind.Frame,
			Streaming = true,
			Frame = Enumerable.Repeat(Green, 732).ToArray()
		});
		byte[][] array6 = (from s in rig3.Sets.Skip(callCount)
			where s[0] == 81 && s[2] == 4 && s[3] == 0
			select s).ToArray();
		_t.Check("headers761/count-reduction-clears-before-new-prefix", array6.Length == 2 && array6[0][6] == 240 && array6[0].Skip(7).All((byte b) => b == 0) && array6[1][6] == 12 && array6[1].Skip(43).All((byte b) => b == 0));
		_t.Throws<ArgumentOutOfRangeException>("headers761/builder-zero-count-refused", () =>
		{
			MysticLightStateBuilder.Frame761(0, Array.Empty<Rgb8>(), 0);
		});
		_t.Throws<ArgumentOutOfRangeException>("headers761/builder-over-count-refused", () =>
		{
			MysticLightStateBuilder.Frame761(0, Array.Empty<Rgb8>(), 241);
		});
		Mystic761Policy policy = mysticLightDevice2.Policy761;
		_t.Check("headers761/policy-variable-count-positive", policy.Allows(HidReportKind.FeatureSet, MysticLightStateBuilder.Frame761(0, new Rgb8[1] { Red }, 1), out HidRateClass rate, out string reason) && policy.Allows(HidReportKind.FeatureSet, MysticLightStateBuilder.Frame761(2, Array.Empty<Rgb8>(), 239), out rate, out reason));
		_t.Check("headers761/policy-nonzero-tail-refused", !policy.Allows(HidReportKind.FeatureSet, With(MysticLightStateBuilder.Frame761(0, new Rgb8[1] { Red }, 1), 10, 1), out rate, out reason));
		for (int num4 = 0; num4 < 2; num4++)
		{
			var (rig4, fd) = Id761(CandCommon("HEADER_FAIL" + num4, is761: true, 761), "MAG X870 TOMAHAWK WIFI (MS-7E51)", null, noReply52: false, noReply50: false, null, (Rig r) =>
			{
				r.Counts[0] = 24;
			});
			if (fd == null)
			{
				_t.Check("headers761/failure-identified-" + num4, ok: false);
				continue;
			}
			int expected = RgbSelftestRunner.Capture.Count("mystic 761 first frame accepted");
			callCount = rig4.Sim.CallCount;
			rig4.Sim.FailAt.Add(callCount + 3 + num4);
			rig4.Apply(new RgbOutput
			{
				Kind = RgbOutputKind.Frame,
				Streaming = true,
				Frame = array3
			});
			_t.Check("headers761/clear-or-short-failure-stops-burst-" + num4, rig4.Sim.CallCount == callCount + 3 + num4 && fd.Port.Health == DeviceHealthState.Disabled);
			_t.Eq("headers761/failed-frame-never-accepted-" + num4, expected, RgbSelftestRunner.Capture.Count("mystic 761 first frame accepted"));
			string text3 = RgbSelftestRunner.Capture.Lines.Last((string l) => l.Contains("mystic 761 timing device=" + fd.Id));
			_t.Check("headers761/failed-send-no-predicted-success-ceiling-" + num4, text3.Contains("predicted_enabled_io_ceiling_fps_x1000=unknown"));
			rig4.Clock.Advance(1000L);
			callCount = rig4.Sim.CallCount;
			rig4.Apply(new RgbOutput
			{
				Kind = RgbOutputKind.Frame,
				Streaming = true,
				Frame = array3
			});
			_t.Eq("headers761/failed-frame-no-retry-" + num4, callCount, rig4.Sim.CallCount);
		}
	}

	private void NegativeRows()
	{
		(Rig, MysticLightDevice?) tuple = Id185(31621, V("V10a"));
		var (rig, _) = tuple;
		tuple.Item2.Policy.Arm(MysticSetKind.State, V("V10a"));
		_t.Eq("N1/185-bytes-to-162", TxResult.NotPermitted, rig.Port.Send(HidReportKind.FeatureSet, V("V1b")));
		ushort[] array = new ushort[3] { 32070, 31876, 31833 };
		for (int i = 0; i < array.Length; i++)
		{
			ushort pid = array[i];
			Rig item = Id185(pid, V("V1b")).Item1;
			_t.Eq("N2/53-to-" + pid.ToString("x4"), TxResult.NotPermitted, item.Port.Send(HidReportKind.FeatureSet, V("V4")));
		}
		var (rig2, mysticLightDevice) = Id185(31889, V("V1b"));
		_t.Eq("N2/53-before-enable", TxResult.NotPermitted, rig2.Port.Send(HidReportKind.FeatureSet, V("V4")));
		byte[] array2 = new byte[8] { 1, 132, 0, 0, 0, 0, 0, 0 };
		byte[] array3 = With(MysticLightStateBuilder.FirmwareQuery(176), 1, 132);
		_t.Check("N3/gen2-refused", rig2.Port.Send(HidReportKind.Output, array2) == TxResult.NotPermitted && rig2.Port.Send(HidReportKind.Output, array3) == TxResult.NotPermitted && !_fam.IdentityPolicy(Cand1462(31830, 725)).Allows(HidReportKind.Output, array3, out HidRateClass rate, out string reason) && !_fam.IdentityPolicy(Cand1462(31830, 725)).Allows(HidReportKind.Output, array2, out rate, out reason));
		mysticLightDevice.Policy.Arm(MysticSetKind.State, V("V1b"));
		_t.Eq("N4/V13-save-refused", TxResult.SaveRefused, rig2.Port.Send(HidReportKind.FeatureSet, V("V13")));
		mysticLightDevice.Policy.Arm(MysticSetKind.Replay, V("V1b"));
		_t.Eq("N4/replay-save-refused", TxResult.SaveRefused, rig2.Port.Send(HidReportKind.FeatureSet, With(V("V1b"), 184, 1)));
		mysticLightDevice.Policy.Arm(MysticSetKind.State, V("V1b"));
		_t.Eq("N4/save-byte-2-refused", TxResult.NotPermitted, rig2.Port.Send(HidReportKind.FeatureSet, With(V("V8"), 184, 2)));
		mysticLightDevice.Policy.Arm(MysticSetKind.Enable, null);
		_t.Eq("N5/split-enable-refused", TxResult.NotPermitted, rig2.Port.Send(HidReportKind.FeatureSet, V("V3b")));
		mysticLightDevice.Policy.Arm(MysticSetKind.Enable, null);
		_t.Eq("N5/count-c9-refused", TxResult.NotPermitted, rig2.Port.Send(HidReportKind.FeatureSet, With(V("V3b"), 41, 201)));
		mysticLightDevice.Policy.NoteDirect(on: true);
		_t.Eq("N5/split-frame-refused", TxResult.NotPermitted, rig2.Port.Send(HidReportKind.FeatureSet, V("V5")));
		mysticLightDevice.Policy.NoteDirect(on: false);
		Rig rig3 = NewRig(Cand1462(31889, 725));
		HidPort hidPort = new HidPort(rig3.Sim, _fam.IdentityPolicy(in rig3.Cand), rig3.Hold, rig3.Clock, "mystic:idport");
		bool flag = hidPort.Send(HidReportKind.FeatureSet, Bytes(761, 81)) == TxResult.NotPermitted && hidPort.Send(HidReportKind.FeatureSet, Bytes(725, 83)) == TxResult.NotPermitted && hidPort.Send(HidReportKind.FeatureSet, V("V1b")) == TxResult.NotPermitted;
		_t.Check("N6/no-set-before-identity", flag && rig3.Sim.SendCount == 0 && rig3.Sim.CallCount == 0);
		mysticLightDevice.Policy.Arm(MysticSetKind.State, V("V1b"));
		TxResult txResult = rig2.Port.Send(HidReportKind.FeatureSet, With(V("V8"), 1, 9));
		mysticLightDevice.Policy.Arm(MysticSetKind.State, V("V1b"));
		TxResult txResult2 = rig2.Port.Send(HidReportKind.FeatureSet, With(V("V8"), 5, 44));
		_t.Eq("N7/hidden-effect-or-bright-11", "NotPermitted/NotPermitted", txResult.ToString() + "/" + txResult2);
		(Rig, MysticLightDevice?) tuple4 = Id185(31890, V("V17a"));
		var (rig4, _) = tuple4;
		tuple4.Item2.Policy.Arm(MysticSetKind.State, V("V17a"));
		_t.Eq("N8/master-not-rebuilt", TxResult.NotPermitted, rig4.Port.Send(HidReportKind.FeatureSet, With(V("V17b"), 74, 37, 255, 0, 0, 169, 255, 0, 0, 191, 0)));
		var (rig5, mysticLightDevice2) = Id185(31840, V("V1b"));
		mysticLightDevice2.Policy.Arm(MysticSetKind.State, V("V1b"));
		_t.Eq("N9/corsair-bit1-dropped", TxResult.NotPermitted, rig5.Port.Send(HidReportKind.FeatureSet, With(V("V15"), 61, 128)));
		mysticLightDevice2.Policy.Arm(MysticSetKind.State, V("V1b"));
		_t.Eq("N10/corsair-quantity-overwritten", TxResult.NotPermitted, rig5.Port.Send(HidReportKind.FeatureSet, With(V("V15"), 58, 128, 0, 255)));
		var (rig6, mysticLightDevice3) = Id185(31890, V("V1b"));
		mysticLightDevice3.Policy.Arm(MysticSetKind.State, V("V1b"));
		_t.Eq("N11/disable-in-modified-block", TxResult.NotPermitted, rig6.Port.Send(HidReportKind.FeatureSet, With(V("V14a"), 31, default(byte))));
		mysticLightDevice3.Policy.Arm(MysticSetKind.State, V("V1b"));
		_t.Eq("N5/state-count-c9-refused", TxResult.NotPermitted, rig6.Port.Send(HidReportKind.FeatureSet, With(V("V14a"), 41, 201)));
		_t.Eq("guard/unarmed-52-refused", TxResult.NotPermitted, rig6.Port.Send(HidReportKind.FeatureSet, V("V14a")));
		_t.Eq("neg/no-refused-report-reached-device", 0, rig.Sim.SendCount + rig2.Sim.SendCount + rig4.Sim.SendCount + rig5.Sim.SendCount + rig6.Sim.SendCount);
		(Rig, MysticLightDevice?) tuple8 = Id185(31889, V("V1b"));
		Rig item2 = tuple8.Item1;
		MysticLightDevice item3 = tuple8.Item2;
		List<TxResult> list = new List<TxResult>();
		for (int j = 0; j < 11; j++)
		{
			item3.Policy.Arm(MysticSetKind.State, V("V1b"));
			list.Add(item2.Port.Send(HidReportKind.FeatureSet, V("V8")));
		}
		_t.Check("N12/eleventh-set-in-one-second", list.Take(10).All((TxResult x) => x == TxResult.Ok) && list[10] == TxResult.RateLimited && item2.Sim.FeatureSetLog.Count == 10, string.Join(",", list));
	}

	private void RateRows()
	{
		(Rig, MysticLightDevice?) tuple = Id185(31889, V("V1b"));
		Rig item = tuple.Item1;
		MysticLightDevice item2 = tuple.Item2;
		long sleptMs = item.Clock.SleptMs;
		for (int i = 1; i <= 5; i++)
		{
			item.Apply(HwAll(item2, new RgbHwIntent(HwMode.Static, White, 0, i * 10)));
		}
		_t.Eq("rate/debounce-150ms-between-52-writes", "600/10", item.Clock.SleptMs - sleptMs + "/" + item.Sets.Count);
		item.Clock.Advance(1000L);
		long sleptMs2 = item.Clock.SleptMs;
		item.Apply(HwAll(item2, new RgbHwIntent(HwMode.Static, Red, 0, 100)));
		_t.Eq("rate/no-sleep-when-idle", sleptMs2, item.Clock.SleptMs);
		_t.Check("rate/config-cap-is-mystic", item2.Policy.ConfigMaxPerSecond == 10);
		(Rig, MysticLightDevice?) tuple2 = Id185(31889, V("V1b"));
		Rig item3 = tuple2.Item1;
		MysticLightDevice item4 = tuple2.Item2;
		List<long> list = new List<long>();
		List<long> list2 = new List<long>();
		for (int j = 1; j <= 8; j++)
		{
			int count = item3.Sets.Count;
			long sleptMs3 = item3.Clock.SleptMs;
			item3.Apply(HwAll(item4, new RgbHwIntent(HwMode.Static, White, 0, j * 10)));
			list2.Add(item3.Clock.SleptMs - sleptMs3);
			for (int k = count; k < item3.Sets.Count; k++)
			{
				list.Add(item3.Clock.NowMs);
			}
		}
		int num = 0;
		foreach (long t0 in list)
		{
			num = Math.Max(num, Enumerable.Count(list, (long x) => x >= t0 && x - t0 < 1000));
		}
		_t.Check("rate/n12-at-most-10-set52-per-second", list.Count == 16 && num <= 10, "sets " + list.Count + " max " + num);
		_t.Check("rate/n12-sixth-change-waits-for-window", list2[5] > 150, string.Join(",", list2));
		var (rig, mysticLightDevice) = Id185(31889, V("V1b"));
		rig.Hold.SetPolicy(RgbPolicy.HoldGame);
		mysticLightDevice.Apply(HwAll(mysticLightDevice, new RgbHwIntent(HwMode.Static, Red, 0, 100)));
		int count2 = rig.Sets.Count;
		rig.Hold.SetPolicy(RgbPolicy.Animate);
		rig.Apply(HwAll(mysticLightDevice, new RgbHwIntent(HwMode.Static, Red, 0, 100)));
		_t.Check("hold/held-not-fatal", count2 == 0 && !mysticLightDevice.Dead && rig.Sets.Count == 2, count2 + "/" + rig.Sets.Count);
	}

	private void FailureRows()
	{
		var (rig, mysticLightDevice) = Id185(31889, V("V1b"));
		rig.Sim.FailAt.Add(rig.Sim.CallCount + 2);
		rig.Apply(HwAll(mysticLightDevice, new RgbHwIntent(HwMode.Static, Red, 0, 100)));
		int callCount = rig.Sim.CallCount;
		rig.Clock.Advance(1000L);
		rig.Apply(HwAll(mysticLightDevice, new RgbHwIntent(HwMode.Static, Blue, 0, 100)));
		rig.Clock.Advance(1000L);
		rig.Apply(new RgbOutput
		{
			Kind = RgbOutputKind.Off
		});
		_t.Check("fail/io-disables-for-session", mysticLightDevice.HidPort.Health == DeviceHealthState.Disabled && rig.Sim.CallCount == callCount && rig.Sets.Count == 0, mysticLightDevice.HidPort.Health.ToString() + " calls " + callCount + "/" + rig.Sim.CallCount);
		_t.Eq("fail/logged-once", 1, RgbSelftestRunner.Capture.Count("disabled " + rig.PortId + ":"));
		(Rig, MysticLightDevice?) tuple2 = Id185(31889, V("V1b"));
		Rig item = tuple2.Item1;
		MysticLightDevice item2 = tuple2.Item2;
		item.Reply52 = V("V10a");
		item.Apply(HwAll(item2, new RgbHwIntent(HwMode.Static, Red, 0, 100)));
		int callCount2 = item.Sim.CallCount;
		item.Clock.Advance(1000L);
		item.Apply(HwAll(item2, new RgbHwIntent(HwMode.Static, Blue, 0, 100)));
		_t.Check("fail/step1-length-change-stops-device", item2.Dead && item.Sets.Count == 0 && item.Sim.CallCount == callCount2);
		(Rig, MysticLightDevice?) tuple3 = Id185(31889, V("V1b"));
		Rig item3 = tuple3.Item1;
		MysticLightDevice item4 = tuple3.Item2;
		item3.Reply52 = null;
		item3.Apply(HwAll(item4, new RgbHwIntent(HwMode.Static, Red, 0, 100)));
		_t.Check("fail/step1-get-error-disables", item4.HidPort.Health == DeviceHealthState.Disabled && item3.Sets.Count == 0);
		byte[] reply = With(V("V1b"), 84, 9);
		(Rig, MysticLightDevice?) tuple4 = Id185(31889, reply);
		Rig item5 = tuple4.Item1;
		MysticLightDevice item6 = tuple4.Item2;
		int callCount3 = item5.Sim.CallCount;
		item5.Apply(HwAll(item6, new RgbHwIntent(HwMode.Rainbow, Red, 50, 100)));
		_t.Check("fail/guard5-refusal-before-traffic", item5.Sim.CallCount == callCount3 && item6 != null && !item6.Dead);
		item5.Clock.Advance(1000L);
		item5.Apply(HwAll(item6, new RgbHwIntent(HwMode.Static, Red, 0, 100)));
		_t.Check("fail/static-still-works-after-refusal", item5.Sets.Count == 2);
		string[] stages = new string[5] { "config761", "frame761 header=Jaf", "frame761 header=Jargb1", "frame761 header=Jargb2", "frame761 header=Jargb3" };
		for (int step = 0; step < stages.Length; step++)
		{
			var (rig2, fd) = Id761(CandCommon("7E56TEST", is761: true, 761), "B850 GAMING PLUS WIFI (MS-7E56)");
			if (fd == null)
			{
				_t.Check("fail761/identified-" + step, ok: false);
				continue;
			}
			int callCount4 = rig2.Sim.CallCount;
			int expected = RgbSelftestRunner.Capture.Count("mystic 761 first frame accepted");
			int num = step + 1;
			rig2.Sim.FailAt.Add(callCount4 + num);
			RgbOutput o = new RgbOutput
			{
				Kind = RgbOutputKind.Frame,
				Streaming = true,
				Frame = Enumerable.Repeat(Red, 960).ToArray()
			};
			rig2.Apply(o);
			_t.Check("fail761/stops-at-step-" + step, rig2.Sim.CallCount == callCount4 + num && fd.HidPort.Health == DeviceHealthState.Disabled);
			_t.Check("fail761/stage-logged-" + step, RgbSelftestRunner.Capture.Lines.Any((string l) => l.Contains("on " + fd.Id + " stage=" + stages[step] + " result=BusError", StringComparison.Ordinal)));
			_t.Eq("fail761/no-false-success-" + step, expected, RgbSelftestRunner.Capture.Count("mystic 761 first frame accepted"));
			rig2.Clock.Advance(1000L);
			rig2.Apply(o);
			_t.Eq("fail761/no-retry-" + step, callCount4 + num, rig2.Sim.CallCount);
		}
	}

	private void SaveRows()
	{
		List<byte[]> list = (from s in _rigs.SelectMany((Rig x) => x.Sets)
			where s.Length != 0 && s[0] == 82
			select s).ToList();
		_t.Check("save/byte-never-1", list.Count > 20 && list.All((byte[] s) => s[^1] == 0), "0x52 sets " + list.Count);
		_t.Check("save/no-output-after-identity", _rigs.All((Rig x) => x.Sim.OutputLog.All((byte[] o) => MysticReports.IsFirmwareQuery(o))));
	}

	private void Native761Rows()
	{
		byte[] array = MysticLightStateBuilder.Config761();
		array[75] = 167;
		array[289] = 1;
		var (r, d) = Id761(CandCommon("", is761: true, 761), "B850 GAMING PLUS WIFI (MS-7E56)", null, noReply52: false, noReply50: false, array, (Rig x) =>
		{
			x.SetFeatureDelay = (byte[] p) => (p[0] != 80) ? 93 : 39;
		});
		if (d == null)
		{
			_t.Check("native761/identify", ok: false);
			return;
		}
		_t.Check("native761/scoped-layout-no-discovery-writes", d.Caps.PreferHwForFree && r.Sets.Count == 0 && Mystic761Hardware.Eligible("7e56", array, Mystic761Profile.ForName(d.Name)) && !Mystic761Hardware.Eligible("7e51", array, Mystic761Profile.ForName(d.Name)) && !Mystic761Hardware.Eligible("7e56", array.AsSpan(0, 100), Mystic761Profile.ForName(d.Name)));
		RgbTest t = _t;
		RgbDevicePlan rgbDevicePlan = Resolve("wave");
		int ok;
		if (rgbDevicePlan != null && rgbDevicePlan.Kind == RgbOutputKind.Hw && !rgbDevicePlan.Streaming)
		{
			RgbHwIntent[] hw = rgbDevicePlan.Hw;
			if (hw != null)
			{
				ok = ((hw.Length == 4) ? 1 : 0);
				goto IL_018b;
			}
		}
		ok = 0;
		goto IL_018b;
		IL_018b:
		t.Check("native761/resolver-wave-autonomous", (byte)ok != 0);
		RgbTest t2 = _t;
		rgbDevicePlan = Resolve("breath");
		t2.Check("native761/resolver-breath-autonomous", rgbDevicePlan != null && rgbDevicePlan.Kind == RgbOutputKind.Hw && !rgbDevicePlan.Streaming);
		_t.Check("native761/resolver-cycle-remains-stream", Resolve("cycle")?.Streaming ?? false);
		RgbTest t3 = _t;
		rgbDevicePlan = Resolve("wave", premium: true);
		t3.Check("native761/resolver-premium-remains-stream", rgbDevicePlan != null && rgbDevicePlan.Streaming && rgbDevicePlan.Premium);
		RgbHwIntent rgbHwIntent = new RgbHwIntent(HwMode.Rainbow, Red, 50, 100);
		RgbHwIntent rgbHwIntent2 = new RgbHwIntent(HwMode.Breath, Green, 90, 40);
		RgbHwIntent rgbHwIntent3 = new RgbHwIntent(HwMode.Static, Blue, 0, 100);
		RgbHwIntent rgbHwIntent4 = new RgbHwIntent(HwMode.Off, White, 0, 0);
		RgbOutput o = Hw(rgbHwIntent, rgbHwIntent2, rgbHwIntent3, rgbHwIntent4);
		long nowMs = r.Clock.NowMs;
		r.Apply(o);
		byte[] array2 = r.Sets.Single();
		_t.Check("native761/four-independent-headers-one-config", array2[0] == 80 && array2.Length == 290 && new byte[4]
		{
			array2[1],
			array2[17],
			array2[33],
			array2[49]
		}.SequenceEqual(new byte[4] { 1, 4, 2, 0 }) && r.Clock.NowMs - nowMs == 39 && r.Sets.All((byte[] p) => p[0] != 81));
		_t.Check("native761/vendor-row-fields", array2.AsSpan(1, 16).SequenceEqual(new byte[16]
		{
			1, 255, 0, 0, 0, 255, 0, 0, 0, 255,
			255, 255, 255, 3, 21, 240
		}) && array2[31] == 42 && array2[18] == 0 && array2[19] == byte.MaxValue);
		_t.Check("native761/preserve-unowned-and-never-save", array2.AsSpan(65, 224).SequenceEqual(array.AsSpan(65, 224)) && array2[289] == 0 && !d.Policy761.ConfigDone);
		for (int num = 0; num < 60; num++)
		{
			r.Clock.Advance(1000L);
			r.Apply(o);
		}
		_t.Check("native761/autonomous-no-animation-traffic", r.Sets.Count == 1);
		RgbOutput o2 = new RgbOutput
		{
			Kind = RgbOutputKind.Frame,
			Streaming = true,
			Frame = Fill((960, Red))
		};
		int count = r.Sets.Count;
		r.Apply(o2);
		_t.Check("native761/premium-still-four-independent-direct-frames", r.Sets.Count == count + 5 && r.Sets[count][0] == 80 && r.Sets.Skip(count + 1).All((byte[] p) => p[0] == 81) && d.Policy761.ConfigDone);
		r.Clock.Advance(1000L);
		r.Apply(o);
		count = r.Sets.Count;
		r.Clock.Advance(1000L);
		r.Apply(o2);
		_t.Check("native761/native-to-identical-old-frame-repopulates-all", r.Sets.Count == count + 5);
		r.Clock.Advance(1000L);
		r.Options["z:jargb2"] = "off";
		r.Apply(HwAll(d, rgbHwIntent));
		array2 = r.Sets.Last();
		_t.Check("native761/disabled-header-off-others-retained", array2[17] == 0 && array2[1] == 1 && array2[33] == 1 && array2[49] == 1);
		r.Clock.Advance(1000L);
		r.Apply(new RgbOutput
		{
			Kind = RgbOutputKind.Off
		});
		_t.Check("native761/off-stops-firmware-all-four", Enumerable.Range(0, 4).All((int h) => r.Sets.Last()[1 + 16 * h] == 0));
		Mystic761Policy policy = d.Policy761;
		byte[] array3 = Mystic761Hardware.Build(array, new RgbHwIntent[4] { rgbHwIntent, rgbHwIntent, rgbHwIntent, rgbHwIntent }, new int[4] { 240, 240, 240, 240 }, 15);
		policy.ArmHardware(array3);
		_t.Check("native761/armed-exact-packet-positive", policy.Allows(HidReportKind.FeatureSet, array3, out HidRateClass rate, out string reason));
		int[] array4 = new int[5] { 0, 65, 75, 274, 289 };
		for (int num2 = 0; num2 < array4.Length; num2++)
		{
			int num3 = array4[num2];
			byte[] array5 = (byte[])array3.Clone();
			array5[num3] ^= 1;
			policy.ArmHardware(array5);
			_t.Check("native761/reject-mutation-" + num3, !policy.Allows(HidReportKind.FeatureSet, array5, out rate, out reason));
		}
		policy.ArmHardware(null);
		_t.Check("native761/unarmed-native-rejected", !policy.Allows(HidReportKind.FeatureSet, array3, out rate, out reason));
		_t.Check("native761/unsupported-cycle-keeps-stream-path", !Mystic761Hardware.Supports(HwMode.Cycle) && (d.Caps.HwModes & RgbHwModes.Cycle) == 0);
		count = r.Sets.Count;
		r.Clock.Advance(1000L);
		r.Apply(HwAll(d, new RgbHwIntent(HwMode.Cycle, Red, 50, 100)));
		_t.Check("native761/unsupported-intent-no-write", r.Sets.Count == count);
		r.Options.Clear();
		d.Reinit(RgbReinitReason.Resume);
		r.Clock.Advance(1000L);
		r.Apply(HwAll(d, rgbHwIntent));
		_t.Check("native761/resume-resends-config", r.Sets.Count == count + 1);
		_t.Check("native761/brightness-and-speed-clamped", Mystic761Hardware.Bright(-1) == 0 && Mystic761Hardware.Bright(110) == 5 && Mystic761Hardware.Speed(-1) == 0 && Mystic761Hardware.Speed(101) == 2);
		byte[] shortPacket = Mystic761Hardware.Build(array, new RgbHwIntent[4] { rgbHwIntent, rgbHwIntent, rgbHwIntent, rgbHwIntent }, new int[4] { 12, 24, 60, 240 }, 15);
		_t.Check("native761/four-different-counts-preserved", Enumerable.Range(0, 4).Select((Func<int, int>)((int h) => shortPacket[16 + 16 * h])).SequenceEqual(new int[4] { 12, 24, 60, 240 }));
		var (rig, mysticLightDevice) = Id761(CandCommon("NATIVE_FAIL", is761: true, 761), "B850 GAMING PLUS WIFI (MS-7E56)");
		if (mysticLightDevice == null)
		{
			_t.Check("native761/failure-identify", ok: false);
			return;
		}
		rig.Sim.FailAt.Add(rig.Sim.CallCount + 1);
		rig.Apply(HwAll(mysticLightDevice, rgbHwIntent));
		int callCount = rig.Sim.CallCount;
		rig.Clock.Advance(1000L);
		rig.Apply(HwAll(mysticLightDevice, rgbHwIntent));
		_t.Check("native761/failure-disables-without-retry", mysticLightDevice.Port.Health == DeviceHealthState.Disabled && rig.Sim.CallCount == callCount && !mysticLightDevice.Policy761.ConfigDone);
		RgbDevicePlan? Resolve(string fx, bool premium = false)
		{
			RgbSceneDto rgbSceneDto = RgbScene.Default.ToDto();
			rgbSceneDto.On = true;
			rgbSceneDto.Looks["all"] = new RgbLookDto
			{
				Fx = fx,
				Color = "#ff0000",
				Bright = 100,
				Speed = 50
			};
			if (premium)
			{
				rgbSceneDto.Prem = new RgbPremDto
				{
					Active = "nebula",
					Bright = 100,
					Cfg = new Dictionary<string, RgbPremCfgDto>()
				};
			}
			if (!RgbSceneValidator.TryParse(rgbSceneDto, new DateTime(2026, 9, 26, 0, 0, 0, DateTimeKind.Utc), out RgbScene scene, out string reason2))
			{
				throw new InvalidOperationException(reason2);
			}
			return RgbResolver.Resolve(scene, d.Caps, d.Zones, RgbPolicy.Animate, premiumAllowed: true);
		}
	}

	private void NativeMeteor761Rows()
	{
		Mystic761Profile profile = Mystic761Profile.ProB850PWifi;
		byte[] baseline = MysticLightStateBuilder.Config761();
		baseline[75] = 167;
		baseline[287] = 212;
		baseline[289] = 1;
		var (r, mysticLightDevice) = Id761(CandCommon("NATIVE_METEOR_PRO", is761: true, 761), "PRO B850-P WIFI (MS-7E56)", null, noReply52: false, noReply50: false, baseline, (Rig x) =>
		{
			x.SetFeatureDelay = (byte[] p) => (p[0] != 80) ? 93 : 39;
		});
		if (mysticLightDevice == null)
		{
			_t.Check("native-meteor761/identify", ok: false);
			return;
		}
		_t.Check("native-meteor761/capability-exact-profile-and-static-routing", mysticLightDevice.Caps.PreferHwForStatic && (mysticLightDevice.Caps.HwModes & RgbHwModes.Meteor) != 0 && r.Sets.Count == 0);
		RgbSceneDto rgbSceneDto = RgbScene.Default.ToDto();
		rgbSceneDto.On = true;
		rgbSceneDto.Looks["all"] = new RgbLookDto
		{
			Fx = "static",
			Color = "#ff0000",
			Bright = 100,
			Speed = 50
		};
		rgbSceneDto.Looks["mb"] = new RgbLookDto
		{
			Fx = "static",
			Color = "#00ff00",
			Bright = 40,
			Speed = 0
		};
		RgbDevicePlan rgbDevicePlan = (RgbSceneValidator.TryParse(rgbSceneDto, new DateTime(2026, 10, 10, 0, 0, 0, DateTimeKind.Utc), out RgbScene scene, out string reason) ? RgbResolver.Resolve(scene, mysticLightDevice, RgbPolicy.Animate, premiumAllowed: true) : null);
		Rgb8 rgb = RgbFxMath.ToLed(RgbFxMath.Mix(in RgbEffects.OffBlack, RgbF.From(Green), 0.4));
		RgbTest t = _t;
		int ok;
		if (rgbDevicePlan != null && rgbDevicePlan.Kind == RgbOutputKind.Hw && rgbDevicePlan.Fps == 0)
		{
			RgbHwIntent[] hw = rgbDevicePlan.Hw;
			if (hw != null && hw.Length == 4 && rgbDevicePlan.Hw.Take(3).All((RgbHwIntent i) => i.Mode == HwMode.Static && i.Color == Red && i.Bright == 100))
			{
				RgbHwIntent rgbHwIntent = rgbDevicePlan.Hw[3];
				if (rgbHwIntent.Mode == HwMode.Static && rgbHwIntent.Bright == 100)
				{
					ok = ((rgbDevicePlan.Hw[3].Color == rgb) ? 1 : 0);
					goto IL_028c;
				}
			}
		}
		ok = 0;
		goto IL_028c;
		IL_028c:
		t.Check("native-meteor761/static-scene-one-native-plan-distinct-groups", (byte)ok != 0);
		if (rgbDevicePlan != null)
		{
			long nowMs = r.Clock.NowMs;
			r.Apply(Hw(rgbDevicePlan.Hw));
			_t.Check("native-meteor761/static-one-config-not-four-pixel-writes", r.Sets.Count == 1 && r.Sets[0][0] == 80 && r.Clock.NowMs - nowMs == 39 && new int[4] { 1, 17, 33, 145 }.All((int at) => r.Sets[0][at] == 2) && r.Sets[0][159] == 52 && r.Sets[0][146] == 0 && r.Sets[0][147] == rgb.G);
			RgbHwIntent meteor = new RgbHwIntent(HwMode.Meteor, Red, 80, 100);
			RgbHwIntent steady = new RgbHwIntent(HwMode.Static, Green, 0, 40);
			RgbOutput rgbOutput = Hw(meteor, meteor with
			{
				Color = Blue,
				Bright = 60
			}, meteor with
			{
				Color = White,
				Speed = 0
			}, steady);
			r.Clock.Advance(1000L);
			r.Apply(rgbOutput);
			byte[] packet = r.Sets.Last();
			_t.Check("native-meteor761/three-argb-meteor-real-rgb-steady", r.Sets.Count == 2 && packet.Length == 290 && packet[1] == 8 && packet[17] == 8 && packet[33] == 8 && packet[145] == 2 && packet[2] == byte.MaxValue && packet[19] == 0 && packet[20] == byte.MaxValue && packet[16] == 240 && packet[160] == 1);
			_t.Check("native-meteor761/user-color-speed-bright-no-global-bits", packet[14] == 0 && packet[15] == 54 && packet[30] == 0 && packet[31] == 46 && packet[47] == 52 && new int[4] { 15, 31, 47, 159 }.All((int at) => (packet[at] & 0xC0) == 0));
			string text = MysticLightDevice.NativeFields761(packet, rgbOutput.Hw, profile);
			_t.Check("native-meteor761/log-actual-modes-colours-and-nonpersistent-store", text.Contains("wire_modes=8,8,8,2") && text.Contains("wire_rgb=FF0000,0000FF,FFFFFF,00FF00") && text.Contains("requested_brightness_pct=100,60,100,40") && text.Contains("store=0"));
			_t.Check("native-meteor761/preserve-master-absent-jaf-unowned-never-store", packet.AsSpan(49, 96).SequenceEqual(baseline.AsSpan(49, 96)) && packet.AsSpan(161, 128).SequenceEqual(baseline.AsSpan(161, 128)) && packet[289] == 0);
			r.Clock.Advance(1000L);
			r.Apply(rgbOutput);
			_t.Check("native-meteor761/no-frame-traffic-when-native-unchanged", r.Sets.Count == 2 && mysticLightDevice.TakeFrameOutcome() == RgbFrameOutcome.CompletedUnchanged);
			Mystic761Policy policy = mysticLightDevice.Policy761;
			policy.ArmHardware(packet);
			_t.Check("native-meteor761/exact-native-policy-positive", policy.Allows(HidReportKind.FeatureSet, packet, out HidRateClass rate, out reason));
			int[] array = new int[8] { 14, 15, 49, 145, 160, 273, 287, 289 };
			for (int num = 0; num < array.Length; num++)
			{
				int num2 = array[num];
				byte[] array2 = (byte[])packet.Clone();
				byte[] array3 = array2;
				int num3 = num2;
				array3[num3] = num2 switch
				{
					14 => (byte)3, 
					15 => (byte)(array2[num2] | 0x80), 
					145 => (byte)8, 
					160 => (byte)2, 
					289 => (byte)1, 
					_ => (byte)(array2[num2] ^ 1), 
				};
				policy.ArmHardware(array2);
				_t.Check("native-meteor761/policy-rejects-mutation-" + num2, !policy.Allows(HidReportKind.FeatureSet, array2, out rate, out reason));
			}
			byte[] array4 = (byte[])packet.Clone();
			array4[15] ^= 32;
			policy.ArmHardware(array4);
			_t.Check("native-meteor761/rejects-unrequested-controller-palette", !policy.Allows(HidReportKind.FeatureSet, array4, out rate, out reason));
			policy.ArmHardware(null);
			_t.Throws<ArgumentException>("native-meteor761/no-meteor-on-twelve-volt-rgb", () =>
			{
				Mystic761Hardware.Build(baseline, new RgbHwIntent[4] { meteor, meteor, meteor, meteor }, new int[4] { 240, 240, 240, 1 }, 15, profile);
			});
			_t.Throws<ArgumentException>("native-meteor761/no-meteor-on-legacy-unknown-topology", () =>
			{
				Mystic761Hardware.Build(baseline, new RgbHwIntent[4] { meteor, meteor, meteor, steady }, new int[4] { 240, 240, 240, 240 }, 15);
			});
			(Rig, MysticLightDevice?) tuple2 = Id761(CandCommon("METEOR_LEGACY", is761: true, 761), "B850 GAMING PLUS WIFI (MS-7E56)");
			Rig item = tuple2.Item1;
			MysticLightDevice item2 = tuple2.Item2;
			int count = item.Sets.Count;
			item.Apply(Hw(meteor, meteor, meteor, steady));
			_t.Check("native-meteor761/legacy-never-advertises-or-writes-meteor", item2 != null && (item2.Caps.HwModes & RgbHwModes.Meteor) == 0 && item.Sets.Count == count);
			r.Options["z:jargb2"] = "off";
			r.Clock.Advance(1000L);
			r.Apply(rgbOutput);
			_t.Check("native-meteor761/disabled-header-stays-off", r.Sets.Last()[17] == 0 && r.Sets.Last()[1] == 8 && r.Sets.Last()[33] == 8 && r.Sets.Last()[145] == 2);
			r.Options.Clear();
			r.Clock.Advance(1000L);
			r.Apply(new RgbOutput
			{
				Kind = RgbOutputKind.Off
			});
			_t.Check("native-meteor761/off-stops-owned-effects-only", new int[4] { 1, 17, 33, 145 }.All((int at) => r.Sets.Last()[at] == 0) && r.Sets.Last().AsSpan(273, 16).SequenceEqual(baseline.AsSpan(273, 16)));
			RgbOutput o = new RgbOutput
			{
				Kind = RgbOutputKind.Frame,
				Streaming = true,
				Frame = Fill((240, Red), (240, Blue), (240, White), (1, Green))
			};
			count = r.Sets.Count;
			r.Apply(o);
			_t.Check("native-meteor761/return-to-direct-restores-all-physical-headers", r.Sets.Count == count + 5 && r.Sets[count][0] == 80 && r.Sets.Skip(count + 1).All((byte[] p) => p[0] == 81) && string.Join(",", from p in r.Sets.Skip(count + 1)
				select p[2].ToString("X2") + p[3].ToString("X2")) == "0200,0400,0401,0402");
			mysticLightDevice.Reinit(RgbReinitReason.Resume);
			count = r.Sets.Count;
			r.Clock.Advance(1000L);
			r.Apply(rgbOutput);
			_t.Check("native-meteor761/resume-reapplies-native-once", r.Sets.Count == count + 1 && r.Sets.Last()[1] == 8 && !mysticLightDevice.Policy761.ConfigDone);
		}
	}

	private void NativeUserWave761Rows()
	{
		Mystic761Profile profile = Mystic761Profile.ProB850PWifi;
		byte[] baseline = MysticLightStateBuilder.Config761();
		baseline[75] = 167;
		baseline[287] = 212;
		baseline[289] = 1;
		baseline[16] = 9;
		baseline[32] = 240;
		baseline[48] = 240;
		var (r, mysticLightDevice) = Id761(CandCommon("NATIVE_USER_WAVE_PRO", is761: true, 761), "PRO B850-P WIFI (MS-7E56)", null, noReply52: false, noReply50: false, baseline, (Rig x) =>
		{
			x.SetFeatureDelay = (byte[] p) => (p[0] != 80) ? 93 : 39;
		});
		if (mysticLightDevice == null)
		{
			_t.Check("native-user-wave761/identify", ok: false);
			return;
		}
		_t.Check("native-user-wave761/exact-native-capability-no-discovery-writes", (mysticLightDevice.Caps.HwModes & RgbHwModes.UserWave) != 0 && r.Sets.Count == 0);
		Rgb8[] colors = new Rgb8[4]
		{
			new Rgb8(18, 52, 86),
			new Rgb8(120, 154, 188),
			new Rgb8(222, 18, 52),
			new Rgb8(86, 120, 154)
		};
		RgbHwIntent rgbHwIntent = new RgbHwIntent(HwMode.Static, Blue, 0, 20);
		int[] array = new int[3] { 2, 3, 4 };
		for (int num = 0; num < array.Length; num++)
		{
			int n = array[num];
			RgbHwIntent rgbHwIntent2 = UserWave(n, n == 3);
			RgbOutput rgbOutput = Hw(rgbHwIntent2, rgbHwIntent2, rgbHwIntent2, rgbHwIntent);
			int count = r.Sets.Count;
			long nowMs = r.Clock.NowMs;
			r.Clock.Advance(1000L);
			nowMs = r.Clock.NowMs;
			r.Apply(rgbOutput);
			byte[] packet = r.Sets.Last();
			_t.Check("native-user-wave761/one-autonomous-config-" + n, r.Sets.Count == count + 1 && packet.Length == 290 && packet[0] == 80 && r.Clock.NowMs - nowMs == 39 && packet[1] == 1 && packet[17] == 1 && packet[33] == 1 && packet[145] == 2 && r.Sets.Skip(count).All((byte[] p) => p[0] != 81));
			byte[] expectedPalette = colors.Take(n).SelectMany((Rgb8 c) => new byte[3] { c.R, c.G, c.B }).Concat(Enumerable.Repeat((byte)0, (4 - n) * 3))
				.ToArray();
			_t.Check("native-user-wave761/raw-palette-count-order-" + n, new int[3] { 1, 17, 33 }.All((int at) => packet.AsSpan(at + 1, 12).SequenceEqual(expectedPalette) && packet[at + 13] == n - 1 && packet[at + 14] == ((n == 3) ? 109 : 45)) && packet[159] == 36 && packet[160] == 1);
			_t.Check("native-user-wave761/vendor-default-span30-not-direct-capacity-or-old-mode-" + n, new int[3] { 16, 32, 48 }.All((int at) => packet[at] == 30) && mysticLightDevice.Zones.Take(3).All((RgbZone z) => z.LedCount == 240) && MysticLightDevice.NativeFields761(packet, rgbOutput.Hw, profile).Contains("cycle_counts=30,30,30,1"));
			_t.Check("native-user-wave761/preserve-master-and-store-zero-" + n, packet.AsSpan(49, 96).SequenceEqual(baseline.AsSpan(49, 96)) && packet.AsSpan(161, 128).SequenceEqual(baseline.AsSpan(161, 128)) && packet[289] == 0 && new int[4] { 15, 31, 47, 159 }.All((int at) => (packet[at] & 0x80) == 0));
			string text = MysticLightDevice.NativeFields761(packet, rgbOutput.Hw, profile);
			_t.Check("native-user-wave761/diagnostics-full-palette-and-flags-" + n, text.Contains("wire_color_counts=" + n + "," + n + "," + n + ",1") && text.Contains("wire_usercolor=1,1,1,1") && text.Contains("wire_reverse=" + ((n == 3) ? "1,1,1,0" : "0,0,0,0")) && text.Contains("wire_palettes=" + Convert.ToHexString(expectedPalette)) && text.Contains("store=0"));
			for (int num2 = 0; num2 < 60; num2++)
			{
				r.Clock.Advance(1000L);
				r.Apply(rgbOutput);
			}
			_t.Check("native-user-wave761/no-animation-transfer-loop-" + n, r.Sets.Count == count + 1);
		}
		RgbHwIntent wave = UserWave(3, reverse: true);
		RgbOutput o = Hw(wave, wave, wave, rgbHwIntent);
		int count2 = r.Sets.Count;
		r.Counts[0] = 15;
		r.Counts[1] = 240;
		r.Counts[2] = 999;
		r.Clock.Advance(1000L);
		r.Apply(o);
		_t.Check("native-user-wave761/live-explicit-spans15-240-and-clamped", r.Sets.Count == count2 + 1 && new byte[4]
		{
			r.Sets.Last()[16],
			r.Sets.Last()[32],
			r.Sets.Last()[48],
			r.Sets.Last()[160]
		}.SequenceEqual(new byte[4] { 15, 240, 240, 1 }) && mysticLightDevice.Zones.Take(3).All((RgbZone z) => z.LedCount == 240));
		r.Clock.Advance(1000L);
		r.Apply(o);
		_t.Check("native-user-wave761/identical-explicit-spans-deduplicate", r.Sets.Count == count2 + 1);
		r.Counts[0] = 0;
		r.Counts[1] = -1;
		r.Counts.Remove(2);
		r.Clock.Advance(1000L);
		r.Apply(o);
		_t.Check("native-user-wave761/removed-zero-negative-spans-restore-default", r.Sets.Count == count2 + 2 && new int[3] { 16, 32, 48 }.All((int at) => r.Sets.Last()[at] == 30));
		r.CountOverride = (int _) =>
		{
			throw new InvalidOperationException("fixture chain callback unavailable");
		};
		r.Clock.Advance(1000L);
		r.Apply(o);
		_t.Check("native-user-wave761/throwing-span-callback-default-and-deduplicate", r.Sets.Count == count2 + 2 && new int[3] { 16, 32, 48 }.All((int at) => r.Sets.Last()[at] == 30));
		r.CountOverride = null;
		_t.Check("native-user-wave761/null-span-callback-vendor-default", MysticLightDevice.UserWaveCycle761(new RgbDriverContext(), mysticLightDevice.Id, 0) == 30);
		r.Clock.Advance(1000L);
		r.Apply(Hw(new RgbHwIntent(HwMode.Meteor, Red, 50, 60), new RgbHwIntent(HwMode.Rainbow, Red, 50, 60), new RgbHwIntent(HwMode.Static, Red, 0, 100), rgbHwIntent));
		_t.Check("native-user-wave761/other-native-modes-retain-direct-plan-counts", new int[3] { 16, 32, 48 }.All((int at) => r.Sets.Last()[at] == 240));
		r.Clock.Advance(1000L);
		r.Apply(o);
		byte[] array2 = r.Sets.Last();
		mysticLightDevice.Policy761.ArmHardware(array2);
		_t.Check("native-user-wave761/exact-armed-packet-accepted", mysticLightDevice.Policy761.Allows(HidReportKind.FeatureSet, array2, out HidRateClass rate, out string reason));
		(int, byte)[] array3 = new (int, byte)[10]
		{
			(14, 0),
			(14, 4),
			(15, 237),
			(15, 111),
			(15, 125),
			(15, 77),
			(11, 1),
			(289, 1),
			(75, 0),
			(145, 1)
		};
		for (int num = 0; num < array3.Length; num++)
		{
			(int, byte) tuple2 = array3[num];
			byte[] array4 = array2.ToArray();
			array4[tuple2.Item1] = tuple2.Item2;
			mysticLightDevice.Policy761.ArmHardware(array4);
			_t.Check("native-user-wave761/reject-shape-" + tuple2.Item1 + "-" + tuple2.Item2, !mysticLightDevice.Policy761.Allows(HidReportKind.FeatureSet, array4, out rate, out reason));
		}
		mysticLightDevice.Policy761.ArmHardware(null);
		_t.Check("native-user-wave761/unarmed-rejected", !mysticLightDevice.Policy761.Allows(HidReportKind.FeatureSet, array2, out rate, out reason));
		_t.Check("native-user-wave761/reject-other-profile-and-rgb-header", !Mystic761Hardware.Supports(HwMode.UserWave, Mystic761Profile.Legacy, 0) && !Mystic761Hardware.Supports(HwMode.UserWave, profile, 3));
		_t.Throws<ArgumentException>("native-user-wave761/no-user-wave-on-jrgb", () =>
		{
			Mystic761Hardware.Build(baseline, new RgbHwIntent[4] { wave, wave, wave, wave }, new int[4] { 12, 24, 60, 1 }, 15, profile);
		});
		int count3 = r.Sets.Count;
		RgbHwIntent[] array5 = new RgbHwIntent[5]
		{
			wave with
			{
				Wave = null
			},
			default,
			default,
			default,
			default
		};
		RgbWavePalette? wave2 = wave.Wave;
		RgbHwIntent rgbHwIntent3 = wave with
		{
			Wave = wave2.Value with
			{
				Count = 1
			}
		};
		array5[1] = rgbHwIntent3;
		wave2 = wave.Wave;
		rgbHwIntent3 = wave with
		{
			Wave = wave2.Value with
			{
				Count = 5
			}
		};
		array5[2] = rgbHwIntent3;
		array5[3] = wave with
		{
			Color = Green
		};
		array5[4] = rgbHwIntent with
		{
			Wave = wave.Wave
		};
		RgbHwIntent[] array6 = array5;
		foreach (RgbHwIntent rgbHwIntent4 in array6)
		{
			r.Clock.Advance(1000L);
			r.Apply(Hw(rgbHwIntent4, wave, wave, rgbHwIntent));
		}
		_t.Check("native-user-wave761/malformed-intents-no-write", r.Sets.Count == count3);
		var (rig, mysticLightDevice2) = Id761(CandCommon("NATIVE_USER_WAVE_LEGACY", is761: true, 761), "B850MPOWER (MS-7E83)", null, noReply52: false, noReply50: false, baseline);
		if (mysticLightDevice2 != null)
		{
			rig.Apply(o);
			_t.Check("native-user-wave761/legacy-profile-no-capability-or-write", (mysticLightDevice2.Caps.HwModes & RgbHwModes.UserWave) == 0 && rig.Sets.Count == 0);
		}
		r.Options["z:jargb2"] = "off";
		r.Clock.Advance(1000L);
		r.Apply(o);
		_t.Check("native-user-wave761/disabled-header-off-and-unused-palette-cleared", r.Sets.Last()[17] == 0 && r.Sets.Last().AsSpan(18, 12).IndexOfAnyExcept<byte>(0) < 0 && r.Sets.Last()[1] == 1 && r.Sets.Last()[33] == 1);
		r.Options.Clear();
		r.Clock.Advance(1000L);
		r.Apply(new RgbOutput
		{
			Kind = RgbOutputKind.Off
		});
		_t.Check("native-user-wave761/off-clears-owned-only", new int[4] { 1, 17, 33, 145 }.All((int at) => r.Sets.Last()[at] == 0) && r.Sets.Last().AsSpan(273, 16).SequenceEqual(baseline.AsSpan(273, 16)));
		RgbOutput o2 = new RgbOutput
		{
			Kind = RgbOutputKind.Frame,
			Streaming = true,
			Frame = Fill((240, Red), (240, Green), (240, Blue), (1, White))
		};
		r.Clock.Advance(1000L);
		r.Apply(o);
		int count4 = r.Sets.Count;
		r.Apply(o2);
		_t.Check("native-user-wave761/return-to-direct-restores-entry-and-pixels", r.Sets.Count == count4 + 5 && r.Sets[count4][0] == 80 && r.Sets.Skip(count4 + 1).All((byte[] p) => p[0] == 81) && (from p in r.Sets.Skip(count4 + 1)
			where p[2] == 4
			select p).All((byte[] p) => p[6] == 240));
		mysticLightDevice.Reinit(RgbReinitReason.Resume);
		int count5 = r.Sets.Count;
		r.Clock.Advance(1000L);
		r.Apply(o);
		_t.Check("native-user-wave761/resume-reapplies-once", r.Sets.Count == count5 + 1 && r.Sets.Last()[1] == 1);
		(int, int)[] array7 = new (int, int)[6]
		{
			(0, 0),
			(33, 0),
			(34, 1),
			(66, 1),
			(67, 2),
			(100, 2)
		};
		for (int num = 0; num < array7.Length; num++)
		{
			(int, int) tuple4 = array7[num];
			int item = tuple4.Item1;
			int item2 = tuple4.Item2;
			byte[] array8 = Mystic761Hardware.Build(baseline, new RgbHwIntent[4]
			{
				wave with
				{
					Speed = item
				},
				wave,
				wave,
				rgbHwIntent
			}, new int[4] { 12, 24, 60, 1 }, 15, profile);
			_t.Check("native-user-wave761/vendor-speed-level-" + item, (array8[15] & 3) == item2 && array8[16] == 12 && array8[32] == 24 && array8[48] == 60);
		}
		array = new int[6] { 0, 20, 40, 60, 80, 100 };
		for (int num = 0; num < array.Length; num++)
		{
			int num3 = array[num];
			byte[] array9 = Mystic761Hardware.Build(baseline, new RgbHwIntent[4]
			{
				wave with
				{
					Bright = num3
				},
				wave,
				wave,
				rgbHwIntent
			}, new int[4] { 12, 24, 60, 1 }, 15, profile);
			_t.Check("native-user-wave761/vendor-brightness-level-" + num3, ((array9[15] >> 2) & 7) == num3 / 20 && (uint)array9[1] == ((num3 != 0) ? 1u : 0u) && (num3 != 0 || array9.AsSpan(2, 12).IndexOfAnyExcept<byte>(0) < 0));
		}
		RgbHwIntent UserWave(int num4, bool reverse = false)
		{
			return new RgbHwIntent(HwMode.UserWave, colors[0], 50, 60)
			{
				Wave = new RgbWavePalette(num4, colors[0], colors[1], (num4 > 2) ? colors[2] : Rgb8.Black, (num4 > 3) ? colors[3] : Rgb8.Black, reverse)
			};
		}
	}

	private void FirmwareSaveRefusal761Rows()
	{
		byte[] array = MysticLightStateBuilder.Config761();
		array[75] = 167;
		array[287] = 212;
		array[289] = 1;
		var (r, mysticLightDevice) = Id761(CandCommon("SAVE_REFUSAL_PRO", is761: true, 761), "PRO B850-P WIFI (MS-7E56)", null, noReply52: false, noReply50: false, array);
		if (mysticLightDevice == null)
		{
			_t.Check("save-refusal761/identify", ok: false);
			return;
		}
		_t.Check("save-refusal761/discovery-read-only", r.Sets.Count == 0 && mysticLightDevice.Policy761.HardwareBaseline.AsSpan().SequenceEqual(array));
		Mystic761Policy policy = mysticLightDevice.Policy761;
		Rgb8[] array2 = new Rgb8[4] { Red, Green, Blue, White };
		RgbHwIntent rgbHwIntent = new RgbHwIntent(HwMode.UserWave, Red, 50, 60)
		{
			Wave = new RgbWavePalette(4, array2[0], array2[1], array2[2], array2[3], Reverse: false)
		};
		RgbHwIntent rgbHwIntent2 = new RgbHwIntent(HwMode.Static, Blue, 0, 20);
		RgbOutput o = Hw(rgbHwIntent, rgbHwIntent, rgbHwIntent, rgbHwIntent2);
		r.Apply(o);
		_t.Check("save-refusal761/native-wave-preserved-store-zero", r.Sets.Count == 1 && r.Sets[0][289] == 0 && new int[3] { 1, 17, 33 }.All((int at) => r.Sets[0][at] == 1 && r.Sets[0][at + 13] == 3));
		byte[] array3 = r.Sets[0].ToArray();
		array3[289] = 1;
		int count = r.Sets.Count;
		policy.ArmHardware(array3);
		_t.Check("save-refusal761/store-detected-and-armed-shape-rejected", policy.IsSaveShaped(HidReportKind.FeatureSet, array3) && !policy.Allows(HidReportKind.FeatureSet, array3, out HidRateClass _, out string _));
		_t.Eq("save-refusal761/ordinary-save-no-io", TxResult.NotPermitted, r.Port.Send(HidReportKind.FeatureSet, array3));
		r.Hold.SetPolicy(RgbPolicy.HoldGame);
		r.Port.BeginBurst(900L);
		_t.Eq("save-refusal761/hold-burst-save-no-io", TxResult.NotPermitted, r.Port.Send(HidReportKind.FeatureSet, array3));
		r.Port.EndBurst();
		r.Hold.SetPolicy(RgbPolicy.Animate);
		policy.ArmHardware(null);
		_t.Eq("save-refusal761/refused-save-no-backend-call", count, r.Sets.Count);
		for (int num = 0; num < 30; num++)
		{
			r.Clock.Advance(1000L);
			r.Apply(o);
		}
		_t.Eq("save-refusal761/native-wave-no-frame-write-loop", count, r.Sets.Count);
		RgbOutput o2 = new RgbOutput
		{
			Kind = RgbOutputKind.Frame,
			Streaming = true,
			Frame = Fill((240, Red), (240, Green), (240, Blue), (1, White))
		};
		r.Clock.Advance(1000L);
		r.Apply(o2);
		_t.Check("save-refusal761/volatile-direct-entry", r.Sets.Count == count + 5 && r.Sets[count][0] == 80 && r.Sets.Skip(count + 1).All((byte[] p) => p[0] == 81));
		r.Clock.Advance(1000L);
		int count2 = r.Sets.Count;
		r.Apply(new RgbOutput
		{
			Kind = RgbOutputKind.Off
		});
		_t.Check("save-refusal761/volatile-off-preserved", r.Sets.Count > count2);
		mysticLightDevice.Reinit(RgbReinitReason.Resume);
		r.Clock.Advance(1000L);
		int count3 = r.Sets.Count;
		r.Apply(o);
		_t.Check("save-refusal761/resume-reapplies-wave-without-save", r.Sets.Count == count3 + 1 && r.Sets.Last()[1] == 1 && r.Port.Health == DeviceHealthState.Active);
		_t.Check("save-refusal761/all-runtime-configs-store-zero", r.Sets.Where((byte[] p) => p[0] == 80).All((byte[] p) => p[289] == 0));
	}

	private void Profile761Rows()
	{
		Mystic761Profile profile = Mystic761Profile.ProB850PWifi;
		byte[] baseline = MysticLightStateBuilder.Config761();
		for (int i = 0; i < 16; i++)
		{
			baseline[49 + i] = (byte)(110 + i);
		}
		baseline[75] = 167;
		baseline[289] = 1;
		var (rig, mysticLightDevice) = Id761(CandCommon("PROFILE_PRO", is761: true, 761), "PRO B850-P WIFI (MS-7E56)", null, noReply52: false, noReply50: false, baseline);
		if (mysticLightDevice == null)
		{
			_t.Check("profile761/identified", ok: false);
			return;
		}
		RgbTest t = _t;
		int ok;
		if (mysticLightDevice.NamedZones.SequenceEqual(new string[4] { "jargb1", "jargb2", "jargb3", "jrgb1" }) && mysticLightDevice.Zones.Take(3).All((RgbZone z) => z.Kind == RgbZoneKind.ArgbHeader && z.LedCount == 240 && z.MaxLeds == 240))
		{
			RgbZone rgbZone = mysticLightDevice.Zones[3];
			if (rgbZone.Group == RgbGroup.Mb && rgbZone.Kind == RgbZoneKind.Rgb12vHeader && rgbZone.LedCount == 1 && rgbZone.MaxLeds == 0)
			{
				ok = (mysticLightDevice.FieldLine.Contains("profile=pro_b850_p_wifi physical_argb=3 physical_rgb12v=1 jaf=absent") ? 1 : 0);
				goto IL_015d;
			}
		}
		ok = 0;
		goto IL_015d;
		IL_0a9e:
		RgbTest t2;
		int ok2;
		t2.Check("profile761/legacy-status-map-remains-four-argb-slots", (byte)ok2 != 0);
		MysticLightDevice mysticLightDevice2;
		_t.Check("profile761/legacy-policy-does-not-accept-jrgb-selector", mysticLightDevice2 != null && !mysticLightDevice2.Policy761.Allows(HidReportKind.FeatureSet, MysticLightStateBuilder.Frame761(3, new Rgb8[1] { Red }, 240, profile), out HidRateClass rate, out string reason));
		var (rig2, mysticLightDevice3) = Id761(CandCommon("PROFILE_SHORT", is761: true, 761), "PRO B850-P WIFI (MS-7E56)", null, noReply52: false, noReply50: false, Bytes(100, 80));
		_t.Check("profile761/short-config-never-invents-physical-rows", mysticLightDevice3 == null && !rig2.Port.Promoted && rig2.Sim.SendCount == 0);
		RgbHwIntent wave;
		_t.Throws<ArgumentException>("profile761/native-rgb-count-not-argb-count", () =>
		{
			Mystic761Hardware.Build(baseline, Enumerable.Repeat(wave, 4).ToArray(), new int[4] { 240, 240, 240, 240 }, 15, profile);
		});
		return;
		IL_015d:
		t.Check("profile761/exact-three-argb-one-rgb-no-jaf", (byte)ok != 0);
		_t.Check("profile761/explicit-named-zone-groups-match-physical-types", mysticLightDevice.NamedZoneGroups.Count == 4 && mysticLightDevice.NamedZoneGroups["jrgb1"] == RgbGroup.Mb && mysticLightDevice.NamedZoneGroups["jargb1"] == RgbGroup.Argb && mysticLightDevice.NamedZoneGroups["jargb2"] == RgbGroup.Argb && mysticLightDevice.NamedZoneGroups["jargb3"] == RgbGroup.Argb);
		Dictionary<string, string> dictionary = RgbStatusBuilder.NamedZoneGroups(mysticLightDevice);
		_t.Check("profile761/status-map-uses-explicit-physical-zone-group", dictionary != null && dictionary.Count == 4 && dictionary["jrgb1"] == "mb" && dictionary["jargb3"] == "argb" && !dictionary.ContainsKey("jaf"));
		_t.Check("profile761/descriptor-and-unknown-firmware-evidence", mysticLightDevice.FieldLine.Contains("input_len=65 output_len=65 interface=-1 usage=FF00:0001") && mysticLightDevice.FieldLine.Contains("fw=-1 fw_extend=-1 fw_status=unsupported_caps") && rig.Sim.CallCount == 1 && rig.Sim.SendCount == 0);
		List<int> visited = new List<int>();
		IReadOnlyList<MysticZonePlan> source = MysticBoardTable.Plan761((int h) =>
		{
			visited.Add(h);
			return 7 + h;
		}, profile);
		_t.Check("profile761/count-provider-once-per-physical-argb", visited.SequenceEqual(new int[3] { 0, 1, 2 }) && source.Select((MysticZonePlan p) => p.FrameStart).SequenceEqual(new int[4] { 0, 7, 15, 24 }) && source.Select((MysticZonePlan p) => p.LedCount).SequenceEqual(new int[4] { 7, 8, 9, 1 }));
		byte[] config = mysticLightDevice.Policy761.Config;
		_t.Check("profile761/direct-config-jrgb-row-nine-retains-jaf", config[145] == 9 && config[158] == 0 && config[160] == 1 && config.AsSpan(49, 16).SequenceEqual(baseline.AsSpan(49, 16)) && config[75] == baseline[75] && config[289] == 0);
		Rgb8[] frame = Fill((240, Red), (240, Green), (240, Blue), (1, White));
		rig.Apply(new RgbOutput
		{
			Kind = RgbOutputKind.Frame,
			Frame = frame,
			Streaming = true
		});
		_t.Check("profile761/direct-physical-selectors-and-fixed-report-length", rig.Sets.Count == 5 && rig.Sets.Skip(1).All((byte[] p) => p.Length == 727 && p[0] == 81) && string.Join(",", from p in rig.Sets.Skip(1)
			select p[2].ToString("X2") + p[3].ToString("X2")) == "0200,0400,0401,0402" && rig.Sets[1][6] == 1 && rig.Sets[1].AsSpan(7, 3).SequenceEqual(new byte[3] { 255, 255, 255 }) && rig.Sets[1].Skip(10).All((byte b) => b == 0));
		int count = rig.Sets.Count;
		rig.Apply(new RgbOutput
		{
			Kind = RgbOutputKind.Frame,
			Frame = frame,
			Streaming = true
		});
		_t.Check("profile761/unchanged-physical-frame-silent", rig.Sets.Count == count && mysticLightDevice.TakeFrameOutcome() == RgbFrameOutcome.CompletedUnchanged);
		wave = new RgbHwIntent(HwMode.Rainbow, Red, 80, 100);
		rig.Clock.Advance(1000L);
		rig.Apply(HwAll(mysticLightDevice, wave));
		byte[] array = rig.Sets.Last();
		_t.Check("profile761/native-jrgb-row-nine-only-one-point", array[1] == 1 && array[17] == 1 && array[33] == 1 && array[145] == 1 && array[160] == 1 && array.AsSpan(49, 16).SequenceEqual(baseline.AsSpan(49, 16)) && array[75] == baseline[75] && array.AsSpan(273, 16).SequenceEqual(baseline.AsSpan(273, 16)) && array[289] == 0);
		_t.Check("profile761/native-fields-use-physical-row-nine", MysticLightDevice.NativeFields761(array, Enumerable.Repeat(wave, 4).ToArray(), profile).Contains("header_order=Jargb1,Jargb2,Jargb3,Jrgb1") && MysticLightDevice.NativeFields761(array, Enumerable.Repeat(wave, 4).ToArray(), profile).Contains("cycle_counts=240,240,240,1"));
		mysticLightDevice.Policy761.ArmHardware(array);
		_t.Check("profile761/native-policy-preserves-absent-jaf", mysticLightDevice.Policy761.Allows(HidReportKind.FeatureSet, array, out rate, out reason));
		byte[] array2 = (byte[])array.Clone();
		array2[49] ^= 1;
		mysticLightDevice.Policy761.ArmHardware(array2);
		_t.Check("profile761/native-policy-rejects-unowned-jaf-mutation", !mysticLightDevice.Policy761.Allows(HidReportKind.FeatureSet, array2, out rate, out reason));
		array2 = (byte[])array.Clone();
		array2[160] = 2;
		mysticLightDevice.Policy761.ArmHardware(array2);
		_t.Check("profile761/native-policy-rejects-multiple-rgb-points", !mysticLightDevice.Policy761.Allows(HidReportKind.FeatureSet, array2, out rate, out reason));
		mysticLightDevice.Policy761.ArmHardware(null);
		mysticLightDevice.Policy761.NoteConfigSent();
		_t.Check("profile761/direct-policy-rejects-jaf-and-multiple-rgb-points", !mysticLightDevice.Policy761.Allows(HidReportKind.FeatureSet, MysticLightStateBuilder.Frame761(3, new Rgb8[1] { Red }), out rate, out reason) && !mysticLightDevice.Policy761.Allows(HidReportKind.FeatureSet, With(MysticLightStateBuilder.Frame761(3, new Rgb8[1] { Red }, 240, profile), 6, 2), out rate, out reason) && mysticLightDevice.Policy761.Allows(HidReportKind.FeatureSet, MysticLightStateBuilder.Frame761(3, new Rgb8[1] { Red }, 240, profile), out rate, out reason));
		Rig rig3;
		(rig3, mysticLightDevice2) = Id761(CandCommon("PROFILE_EZ_UNKNOWN", is761: true, 761), "B850 GAMING PLUS WIFI (MS-7E56)");
		_t.Check("profile761/same-ms-number-not-enough-to-remove-ez", mysticLightDevice2 != null && mysticLightDevice2.NamedZones.Last() == "jaf" && mysticLightDevice2.Zones.Sum((RgbZone z) => z.LedCount) == 960 && mysticLightDevice2.FieldLine.Contains("profile=b850_gaming_plus_wifi physical_argb=3") && rig3.Sim.SendCount == 0);
		_t.Check("profile761/legacy-protocol-zone-groups-remain-argb", mysticLightDevice2 != null && mysticLightDevice2.NamedZoneGroups.Count == 4 && mysticLightDevice2.NamedZoneGroups.All((KeyValuePair<string, RgbGroup> kv) => kv.Value == RgbGroup.Argb) && !mysticLightDevice2.NamedZoneGroups.ContainsKey("jrgb1"));
		t2 = _t;
		if (mysticLightDevice2 != null)
		{
			Dictionary<string, string> dictionary2 = RgbStatusBuilder.NamedZoneGroups(mysticLightDevice2);
			if (dictionary2 != null && dictionary2.Count == 4)
			{
				ok2 = (dictionary2.Values.All((string g) => g == "argb") ? 1 : 0);
				goto IL_0a9e;
			}
		}
		ok2 = 0;
		goto IL_0a9e;
	}

	private void Firmware761Rows()
	{
		HidCandidate c = CandCommon("FW_MB800", is761: true, 761) with
		{
			InputLen = 64,
			OutputLen = 64
		};
		var (rig, mysticLightDevice) = Id761(c, "PRO B850-P WIFI (MS-7E56)", null, noReply52: false, noReply50: false, null, (Rig x) =>
		{
			x.Sim.InputQueue.Enqueue(new byte[4] { 1, 90, 99, 99 });
			x.Sim.OnOutput = (byte[] _) =>
			{
				x.Sim.InputQueue.Enqueue(new byte[4] { 1, 176, 8, 2 });
				x.Sim.InputQueue.Enqueue(new byte[4] { 1, 90, 204, 1 });
				x.Sim.InputQueue.Enqueue(new byte[4] { 1, 90, 6, 1 });
			};
		});
		_t.Check("firmware761/mb800-response-not-185-echo-or-stale", mysticLightDevice != null && mysticLightDevice.FieldLine.Contains("fw=6 fw_extend=1 fw_status=ok_mb800_5a") && rig.Sim.OutputLog.Count == 1 && Eqb(rig.Sim.OutputLog[0], MysticLightStateBuilder.FirmwareQuery(176)) && rig.Sets.Count == 0 && rig.Sim.FeatureGetLog.Count == 1);
		_t.Check("firmware761/parser-separate-and-conservative", MysticLightFamily.TryFirmware761(new byte[4] { 1, 90, 6, 0 }, out var major, out var extend) && major == 6 && extend == 0 && !MysticLightFamily.TryFirmware761(new byte[4] { 1, 176, 6, 1 }, out var extend2, out var major2) && !MysticLightFamily.TryFirmware761(new byte[4] { 1, 90, 0, 1 }, out major2, out extend2) && !MysticLightFamily.TryFirmware761(new byte[3] { 1, 90, 6 }, out extend2, out major2) && !MysticLightFamily.TryFirmware761(new byte[4] { 1, 90, 6, 204 }, out major2, out extend2));
		HidReportPolicy hidReportPolicy = _fam.IdentityPolicy(in c);
		_t.Check("firmware761/identity-allow-query-only-never-feature-set", hidReportPolicy.Allows(HidReportKind.Output, MysticLightStateBuilder.FirmwareQuery(176), out HidRateClass rate, out string reason) && !hidReportPolicy.Allows(HidReportKind.Output, MysticLightStateBuilder.FirmwareQuery(182), out rate, out reason) && !hidReportPolicy.Allows(HidReportKind.FeatureSet, MysticLightStateBuilder.Config761(), out rate, out reason));
		var (rig2, mysticLightDevice2) = Id761(c with
		{
			Serial = "FW_TIMEOUT"
		}, "PRO B850-P WIFI (MS-7E56)");
		_t.Check("firmware761/timeout-unknown-keeps-proven-control-path", mysticLightDevice2 != null && mysticLightDevice2.FieldLine.Contains("fw=-1 fw_extend=-1 fw_status=read_Timeout") && rig2.Port.Promoted && rig2.Sim.CallCount == 4 && rig2.Sim.OutputLog.Count == 1 && rig2.Sets.Count == 0);
		var (rig3, mysticLightDevice3) = Id761(c with
		{
			Serial = "FW_BOUNDED"
		}, "PRO B850-P WIFI (MS-7E56)", null, noReply52: false, noReply50: false, null, (Rig x) =>
		{
			x.Sim.OnOutput = (byte[] _) =>
			{
				for (int i = 0; i < 20; i++)
				{
					x.Sim.InputQueue.Enqueue(new byte[4] { 1, 176, 6, 1 });
				}
			};
		});
		_t.Check("firmware761/unmatched-input-count-bounded", mysticLightDevice3 != null && mysticLightDevice3.FieldLine.Contains("fw_status=read_Timeout") && rig3.Sim.CallCount == 11 && rig3.Sim.InputQueue.Count == 12);
		var (rig4, mysticLightDevice4) = Id761(c with
		{
			Serial = "FW_CAPS",
			InputLen = 65
		}, "PRO B850-P WIFI (MS-7E56)");
		var (rig5, mysticLightDevice5) = Id761(c with
		{
			Serial = "FW_OTHER"
		}, "B850 GAMING PLUS WIFI (MS-7E56)");
		_t.Check("firmware761/no-speculative-query-for-caps-or-sibling-model", mysticLightDevice4 != null && mysticLightDevice5 != null && rig4.Sim.CallCount == 1 && rig5.Sim.CallCount == 1 && rig4.Sim.SendCount == 0 && rig5.Sim.SendCount == 0 && mysticLightDevice4.FieldLine.Contains("fw_status=unsupported_caps") && mysticLightDevice5.FieldLine.Contains("fw_status=not_queried"));
		var (rig6, mysticLightDevice6) = Id761(c with
		{
			Serial = "FW_FAIL"
		}, "PRO B850-P WIFI (MS-7E56)", null, noReply52: false, noReply50: false, null, (Rig x) =>
		{
			x.Sim.FailAt.Add(3);
		});
		_t.Check("firmware761/failed-query-send-never-promoted-or-retried", mysticLightDevice6 == null && !rig6.Port.Promoted && rig6.Sim.CallCount == 3 && rig6.Sim.SendCount == 0);
	}

	private void Outcome761Rows()
	{
		var (rig, mysticLightDevice) = Id761(CandCommon("OUTCOME", is761: true, 761), "MAG X870 TOMAHAWK WIFI (MS-7E51)");
		if (mysticLightDevice == null)
		{
			_t.Check("outcome761/identified", ok: false);
			return;
		}
		RgbOutput o = new RgbOutput
		{
			Kind = RgbOutputKind.Frame,
			Frame = Fill((960, Red)),
			Streaming = true
		};
		rig.Apply(o);
		_t.Check("outcome761/completed-changed-only-with-accepted-writes", mysticLightDevice.TakeFrameOutcome() == RgbFrameOutcome.CompletedChanged && mysticLightDevice.TakeFrameOutcome() == RgbFrameOutcome.Unknown);
		rig.Apply(o);
		_t.Check("outcome761/shadow-no-op-is-completed-unchanged", mysticLightDevice.TakeFrameOutcome() == RgbFrameOutcome.CompletedUnchanged);
		rig.Apply(new RgbOutput
		{
			Kind = RgbOutputKind.Frame,
			Frame = new Rgb8[1]
		});
		_t.Check("outcome761/wrong-shape-not-success", mysticLightDevice.TakeFrameOutcome() == RgbFrameOutcome.Failed);
		for (int i = 1; i <= 5; i++)
		{
			var (rig2, mysticLightDevice2) = Id761(CandCommon("OUTCOME_FAIL" + i, is761: true, 761), "MAG X870 TOMAHAWK WIFI (MS-7E51)");
			if (mysticLightDevice2 == null)
			{
				_t.Check("outcome761/failure-identified-" + i, ok: false);
				continue;
			}
			rig2.Sim.FailAt.Add(rig2.Sim.CallCount + i);
			rig2.Apply(o);
			_t.Check("outcome761/failed-or-partial-not-completed-" + i, mysticLightDevice2.TakeFrameOutcome() == (RgbFrameOutcome)((i == 1) ? 6 : 3));
		}
		var (rig3, mysticLightDevice3) = Id761(CandCommon("OUTCOME_NATIVE", is761: true, 761), "PRO B850-P WIFI (MS-7E56)");
		if (mysticLightDevice3 == null)
		{
			_t.Check("outcome761/native-identified", ok: false);
			return;
		}
		RgbOutput o2 = HwAll(mysticLightDevice3, new RgbHwIntent(HwMode.Breath, Red, 50, 100));
		rig3.Apply(o2);
		_t.Check("outcome761/native-accepted-configuration-changed", mysticLightDevice3.TakeFrameOutcome() == RgbFrameOutcome.CompletedChanged);
		rig3.Apply(o2);
		_t.Check("outcome761/native-identical-configuration-unchanged", mysticLightDevice3.TakeFrameOutcome() == RgbFrameOutcome.CompletedUnchanged);
	}

	private Rig NewRig(HidCandidate c)
	{
		int num = ++_rigNo;
		Rig rig = new Rig(c, "mystic:t" + num);
		_rigs.Add(rig);
		return rig;
	}

	private (Rig, MysticLightDevice?) Id185(ushort pid, byte[]? reply, bool plusOne = false, int featureLen = 725, Action<Rig>? onOutput = null)
	{
		Rig r = NewRig(Cand1462(pid, featureLen));
		r.Reply52 = reply;
		r.Sim.FeatureCountPlusOne = plusOne;
		if (onOutput != null)
		{
			r.Sim.OnOutput = (byte[] _) =>
			{
				onOutput(r);
			};
		}
		return (r, r.Identify(_fam));
	}

	private (Rig, MysticLightDevice?) Id761(HidCandidate c, string product, byte[]? reply52 = null, bool noReply52 = false, bool noReply50 = false, byte[]? reply50 = null, Action<Rig>? configure = null)
	{
		Rig rig = NewRig(c);
		rig.Reply52 = (noReply52 ? null : (reply52 ?? Bytes(64, 82)));
		rig.Reply50 = (noReply50 ? null : (reply50 ?? MysticLightStateBuilder.Config761()));
		configure?.Invoke(rig);
		SmbiosInfo smbios = SimSmbios.Build("Micro-Star International Co., Ltd.", product);
		return (rig, rig.Identify(_fam, smbios));
	}

	private (Rig, MysticLightDevice?) Single185(string row, ushort pid, string baseId, Func<MysticLightDevice, RgbOutput> output, string replayId, string stateId)
	{
		var (rig, mysticLightDevice) = Id185(pid, V(baseId));
		if (mysticLightDevice == null)
		{
			_t.Check(row, ok: false, "not identified");
			return (rig, mysticLightDevice);
		}
		rig.Apply(output(mysticLightDevice));
		Same(row + "-replay", replayId, At(rig.Sets, 0));
		Same(row, stateId, At(rig.Sets, 1));
		return (rig, mysticLightDevice);
	}

	private static HidCandidate Cand1462(ushort pid, int featureLen)
	{
		return new HidCandidate("\\\\?\\hid#vid_1462&pid_" + pid.ToString("x4") + "#sim", 5218, pid, -1, 1, 0, 65, 65, featureLen, "{sim}", "");
	}

	private static HidCandidate CandCommon(string serial, bool is761, int featureLen)
	{
		return new HidCandidate("\\\\?\\hid#vid_0db0&pid_0076#sim", 3504, 118, -1, (ushort)((!is761) ? 1u : 65280u), is761 ? ((ushort)1) : ((ushort)0), 65, 65, featureLen, "{sim}", serial);
	}

	private static RgbOutput Hw(params RgbHwIntent[] intents)
	{
		return new RgbOutput
		{
			Kind = RgbOutputKind.Hw,
			Hw = intents
		};
	}

	private static RgbOutput HwAll(IRgbDevice? d, RgbHwIntent i)
	{
		return Hw(Enumerable.Repeat(i, d?.Zones.Count ?? 0).ToArray());
	}

	private static Rgb8[] Fill(params (int Count, Rgb8 Colour)[] parts)
	{
		List<Rgb8> list = new List<Rgb8>();
		for (int i = 0; i < parts.Length; i++)
		{
			(int Count, Rgb8 Colour) tuple = parts[i];
			int item = tuple.Count;
			Rgb8 item2 = tuple.Colour;
			for (int j = 0; j < item; j++)
			{
				list.Add(item2);
			}
		}
		return list.ToArray();
	}

	private static byte[] Bytes(int len, byte id)
	{
		byte[] array = new byte[len];
		array[0] = id;
		return array;
	}

	private byte[] V(string id)
	{
		if (!_v.TryGetValue(id, out byte[] value))
		{
			return Array.Empty<byte>();
		}
		return value;
	}

	private static byte[] At(List<byte[]> l, int i)
	{
		if (i < 0 || i >= l.Count)
		{
			return Array.Empty<byte>();
		}
		return l[i];
	}

	private static byte[] With(byte[] src, int at, params byte[] vals)
	{
		if (src.Length < at + vals.Length)
		{
			return src;
		}
		byte[] array = (byte[])src.Clone();
		vals.CopyTo(array, at);
		return array;
	}

	private static bool Eqb(byte[]? a, byte[] b)
	{
		return a?.AsSpan().SequenceEqual(b) ?? false;
	}

	private void Same(string row, string vecId, byte[] actual)
	{
		_t.Hex(row, RgbTest.ToHex(V(vecId)), actual);
	}

	private void Group(string name, Action a)
	{
		try
		{
			a();
		}
		catch (Exception ex)
		{
			_t.Check(name + "/exception", ok: false, ex.GetType().Name + ": " + ex.Message);
		}
	}
}
