using System;
using System.Collections.Generic;
using System.Linq;
using ONYX.Rgb.Drivers;

namespace ONYX.Rgb.Testing;

public sealed class SapphireGpuSuite : IRgbSelftestSuite
{
	private sealed class Found
	{
		public GuardedGpuI2c G;

		public GpuAllowRow? Row;

		public GpuIdentityChannel? Ch;

		public object? Facts;

		public bool Ok;

		public IRgbDevice? Dev;

		public GpuI2cTarget? Target;
	}

	private sealed class World
	{
		public readonly RgbTrace Trace = new RgbTrace();

		public readonly FakeClock Clock = new FakeClock(1000000L);

		public readonly HoldGate Hold = new HoldGate();

		public readonly SimGpuI2cBackend Backend;

		public readonly SapphireGpuFamily Family = new SapphireGpuFamily();

		public readonly RgbDriverContext Ctx;

		public readonly List<(int Bus, string Text)> Writes = new List<(int, string)>();

		public long Rev;

		public int WriteCalls => Enumerable.Count(Backend.Calls, ((GpuBusKey Key, byte Addr, GpuOpKind Kind, byte Reg, byte[] Data, int ReadLen) c) => c.Kind == GpuOpKind.WriteByteData);

		public World()
		{
			Backend = new SimGpuI2cBackend(Trace, GpuBusType.Amd);
			Hold.SetPolicy(RgbPolicy.Animate);
			Ctx = new RgbDriverContext
			{
				Clock = Clock,
				Host = RgbHostKind.App,
				Hold = Hold
			};
			RgbLog.ResetLatchesForTest();
			RgbSelftestRunner.Capture.Clear();
			RgbSelftestRunner.Capture.Trace = Trace;
			SapphireGpuFamily.ResetSessionForTest();
		}

		public GpuBusInfo Gpu(int index, int busNo, string quad, bool chip = true)
		{
			GpuQuad.TryParse(quad, out var q);
			GpuBusInfo gpuBusInfo = Backend.AddBus(index, busNo, q);
			if (chip)
			{
				Chip(gpuBusInfo);
			}
			return gpuBusInfo;
		}

		public byte[] Chip(GpuBusInfo bus)
		{
			byte[] array = Backend.SetRegisters(bus.Key, 40);
			array[21] = 100;
			array[17] = 20;
			array[19] = 10;
			array[22] = 64;
			array[26] = 0;
			array[27] = 0;
			array[28] = byte.MaxValue;
			array[15] = 0;
			array[16] = 6;
			SimGpuResponder inner = Backend.Responders[(bus.Key, 40)];
			int no = bus.Key.BusNumber;
			Backend.Responders[(bus.Key, 40)] = delegate(in GpuOp op, Span<byte> into)
			{
				if (op.IsWrite)
				{
					Writes.Add((no, Render(in op)));
				}
				return inner(in op, into);
			};
			return array;
		}

		public Found Discover(GpuBusInfo bus)
		{
			Found found = new Found
			{
				G = new GuardedGpuI2c(Backend, bus, Hold, Clock)
			};
			found.Row = GpuAllowlist.For(bus.Quad, bus.Key.Type).FirstOrDefault(Family.Handles);
			if ((object)found.Row == null)
			{
				return found;
			}
			found.Ch = found.G.ForCandidate(found.Row);
			found.Ok = Family.Identify(found.Ch, found.Row, Ctx, out found.Facts);
			if (!found.Ok)
			{
				return found;
			}
			SapphireGpuFacts sapphireGpuFacts = (SapphireGpuFacts)found.Facts;
			string deviceId = "amd:" + found.Row.Quad.ToString().ToLowerInvariant() + ":" + bus.Key.BusNumber;
			found.Target = found.G.Bind(found.Ch, deviceId, sapphireGpuFacts.Caps, sapphireGpuFacts.Policy);
			found.Dev = Family.Bind(found.Target, found.Row, found.Facts, Ctx);
			return found;
		}

		public IRgbDevice Device(string quad = "1002:744C:1DA2:E471", int index = 0, int busNo = 3)
		{
			return Discover(Gpu(index, busNo, quad)).Dev ?? throw new InvalidOperationException("test setup: " + quad + " not identified");
		}

		public void Apply(IRgbDevice d, RgbOutput o)
		{
			Clock.Advance(1000L);
			if (!d.Port.BeginBurst(o.Revision))
			{
				return;
			}
			try
			{
				d.Apply(o);
			}
			finally
			{
				d.Port.EndBurst();
			}
		}

		public RgbOutput Frame(string hex)
		{
			return new RgbOutput
			{
				Kind = RgbOutputKind.Frame,
				Frame = new Rgb8[1] { C(hex) },
				Revision = ++Rev
			};
		}

		public RgbOutput Hw(HwMode m, string hex, int speed, int bright)
		{
			return new RgbOutput
			{
				Kind = RgbOutputKind.Hw,
				Hw = new RgbHwIntent[1]
				{
					new RgbHwIntent(m, C(hex), speed, bright)
				},
				Revision = ++Rev
			};
		}

		public RgbOutput Off()
		{
			return new RgbOutput
			{
				Kind = RgbOutputKind.Off,
				Revision = ++Rev
			};
		}

		public string W(int from)
		{
			return string.Join(" | ", from x in Writes.Skip(@from)
				select x.Text);
		}

		public string Calls(int from = 0)
		{
			return string.Join(" | ", from c in Backend.Calls.Skip(@from)
				select RenderCall(c.Kind, c.Reg, c.Data));
		}
	}

	private const string QXtx = "1002:744C:1DA2:E471";

	private const string Q6700 = "1002:73DF:1DA2:E445";

	private static readonly string[] V1Quads = new string[5] { "1002:67DF:174B:E347", "1002:67DF:1DA2:E366", "1002:67DF:1DA2:E399", "1002:6FDF:1DA2:E366", "1002:687F:1DA2:E37F" };

	private const string StaticRed = "W 0F=00 | W 10=06 | W 1A=FF | W 1B=00 | W 1C=00";

	private const string OffSeq = "W 0F=00 | W 1A=00 | W 1B=00 | W 1C=00 | W 10=07";

	public string Name => "sapphire-gpu";

	public int Order => 43;

	public RgbHostKind Host => RgbHostKind.Helper;

	public void Run(RgbTest t)
	{
		SapphireGpuFamily.ResetSessionForTest();
		try
		{
			Gv6Detection(t);
			Gv7To12(t);
			Gv13WriteSet(t);
			Gv14Isolation(t);
			Gv15Deny(t);
			Gv16Dedupe(t);
			Gv18OffThenStatic(t);
			Gv19Shadow(t);
			Gv20Restore(t);
			TransitionDiagnostics(t);
			ExplicitSource(t);
			PreserveDetectedSource(t);
			V1Facts(t);
			NeverSent(t);
		}
		finally
		{
			SapphireGpuFamily.ResetSessionForTest();
		}
	}

	private static void TransitionDiagnostics(RgbTest t)
	{
		World world = new World();
		GpuBusInfo bus = world.Gpu(0, 3, "1002:744C:1DA2:E471", chip: false);
		world.Chip(bus)[15] = 1;
		IRgbDevice dev = world.Discover(bus).Dev;
		int callCount = world.Backend.CallCount;
		world.Apply(dev, world.Frame("123456"));
		string prefix = "sapphire-gpu transition device=" + dev.Id;
		string text = RgbSelftestRunner.Capture.Lines.Last((string l) => l.Contains(prefix, StringComparison.Ordinal));
		t.Check("diagnostic/external-to-native-intent-no-extra-reads", world.Backend.CallCount == callCount + 5 && world.Backend.Calls.Skip(callCount).All(((GpuBusKey Key, byte Addr, GpuOpKind Kind, byte Reg, byte[] Data, int ReadLen) c) => c.Kind == GpuOpKind.WriteByteData) && text.Contains("source=native detected_external=01 intended_external=00 intended_mode=06", StringComparison.Ordinal) && text.Contains("last_sequence=transport_accepted", StringComparison.Ordinal) && text.Contains("readback=not_sampled", StringComparison.Ordinal));
		callCount = world.Backend.CallCount;
		for (int num = 0; num < 20; num++)
		{
			world.Apply(dev, world.Frame("123456"));
		}
		t.Check("diagnostic/unchanged-no-io-or-log-flood", world.Backend.CallCount == callCount && RgbSelftestRunner.Capture.Count(prefix) == 1);
		world.Clock.Advance(60000L);
		dev.Reinit(RgbReinitReason.Resume);
		world.Apply(dev, world.Hw(HwMode.Rainbow, "000000", 50, 100));
		string text2 = RgbSelftestRunner.Capture.Lines.Last((string l) => l.Contains(prefix, StringComparison.Ordinal));
		t.Check("diagnostic/resume-reason-preserved", world.Backend.CallCount == callCount + 3 && text2.Contains("reinits=1 last_reinit=Resume", StringComparison.Ordinal) && text2.Contains("intended_mode=00", StringComparison.Ordinal));
		callCount = world.Backend.CallCount;
		world.Backend.StatusAt[callCount + 1] = -1;
		world.Apply(dev, world.Off());
		string text3 = RgbSelftestRunner.Capture.Lines.Last((string l) => l.Contains(prefix, StringComparison.Ordinal));
		t.Check("diagnostic/partial-write-not-reported-as-success", world.Backend.CallCount == callCount + 1 && text3.Contains("completed=0 last_sequence=incomplete last_reg=0F last_result=BusError", StringComparison.Ordinal) && text3.Contains("readback=not_sampled", StringComparison.Ordinal));
	}

	private static void ExplicitSource(RgbTest t)
	{
		World world = new World();
		SapphireGpuDevice sapphireGpuDevice = (SapphireGpuDevice)world.Device();
		int callCount = world.Backend.CallCount;
		t.Check("source/explicit-selection-is-no-io", sapphireGpuDevice.ControlSource == "native" && sapphireGpuDevice.SetControlSource("external") && !sapphireGpuDevice.SourceApplied && world.Backend.CallCount == callCount);
		world.Apply(sapphireGpuDevice, world.Frame("#ff0000"));
		t.Check("source/external-only-documentary-selector", world.Calls(callCount) == "W 0F=01" && sapphireGpuDevice.SourceApplied && sapphireGpuDevice.ControlSource == "external" && !sapphireGpuDevice.ExternalRefreshDue);
		callCount = world.Backend.CallCount;
		for (int i = 0; i < 10; i++)
		{
			world.Apply(sapphireGpuDevice, world.Off());
			world.Apply(sapphireGpuDevice, world.Hw(HwMode.Rainbow, "#00ff00", 90, 100));
		}
		t.Check("source/external-ignores-native-color-mode-and-off", world.Backend.CallCount == callCount);
		bool flag = false;
		try
		{
			sapphireGpuDevice.SetControlSource("snapshot");
		}
		catch (ArgumentException)
		{
			flag = true;
		}
		t.Check("source/invalid-choice-preserves-selection", flag && sapphireGpuDevice.ControlSource == "external" && world.Backend.CallCount == callCount);
		world.Clock.Advance(60000L);
		world.Apply(sapphireGpuDevice, world.Off());
		t.Check("source/bounded-refresh-one-selector-no-read", world.Calls(callCount) == "W 0F=01");
		callCount = world.Backend.CallCount;
		sapphireGpuDevice.Reinit(RgbReinitReason.Resume);
		world.Apply(sapphireGpuDevice, world.Frame("#0000ff"));
		t.Check("source/resume-preserves-choice-and-reasserts", world.Calls(callCount) == "W 0F=01" && sapphireGpuDevice.SourceApplied);
		callCount = world.Backend.CallCount;
		sapphireGpuDevice.SetControlSource("native");
		world.Apply(sapphireGpuDevice, world.Frame("#ff0000"));
		t.Check("source/native-return-replays-full-sequence", world.Calls(callCount) == "W 0F=00 | W 10=06 | W 1A=FF | W 1B=00 | W 1C=00" && sapphireGpuDevice.SourceApplied);
		World world2 = new World();
		SapphireGpuDevice sapphireGpuDevice2 = (SapphireGpuDevice)world2.Device();
		sapphireGpuDevice2.SetControlSource("external");
		callCount = world2.Backend.CallCount;
		world2.Backend.StatusAt[callCount + 1] = -1;
		world2.Apply(sapphireGpuDevice2, world2.Off());
		t.Check("source/failure-not-cached-or-fallback-native", world2.Backend.CallCount == callCount + 1 && !sapphireGpuDevice2.SourceApplied && world2.Backend.Calls.Skip(callCount).All(((GpuBusKey Key, byte Addr, GpuOpKind Kind, byte Reg, byte[] Data, int ReadLen) c) => c.Reg == 15 && c.Data.SequenceEqual(new byte[1] { 1 })) && RgbSelftestRunner.Capture.Lines.Any((string l) => l.Contains("source=external") && l.Contains("last_sequence=incomplete")));
	}

	private static void PreserveDetectedSource(RgbTest t)
	{
		World world = new World();
		GpuBusInfo bus = world.Gpu(0, 3, "1002:7550:1DA2:E489");
		world.Backend.Responders.Remove((bus.Key, 40));
		world.Chip(bus)[15] = 1;
		SapphireGpuDevice sapphireGpuDevice = (SapphireGpuDevice)world.Discover(bus).Dev;
		int callCount = world.Backend.CallCount;
		t.Check("source/preserve-resolves-detected-external-without-io", sapphireGpuDevice.ResolveControlSource("preserve") == "external" && sapphireGpuDevice.SetControlSource("preserve") && sapphireGpuDevice.ControlSource == "external" && sapphireGpuDevice.ControlIntent == "preserve" && !sapphireGpuDevice.SourceApplied && world.Backend.CallCount == callCount);
		world.Apply(sapphireGpuDevice, world.Frame("#ff0000"));
		t.Check("source/preserve-boot-never-overrides-external", world.Calls(callCount) == "W 0F=01" && sapphireGpuDevice.SourceApplied && RgbSelftestRunner.Capture.Lines.Any((string l) => l.Contains("reason=preserve_detected_source", StringComparison.Ordinal)) && RgbSelftestRunner.Capture.Lines.Any((string l) => l.Contains("intent=preserve", StringComparison.Ordinal)));
		callCount = world.Backend.CallCount;
		world.Apply(sapphireGpuDevice, world.Hw(HwMode.Rainbow, "#00ff00", 90, 100));
		t.Check("source/preserve-render-changes-do-not-touch-native-registers", world.Backend.CallCount == callCount);
		world.Clock.Advance(60000L);
		world.Apply(sapphireGpuDevice, world.Off());
		t.Check("source/preserve-external-refresh-stays-selector-only", world.Calls(callCount) == "W 0F=01" && sapphireGpuDevice.ControlIntent == "preserve");
		callCount = world.Backend.CallCount;
		sapphireGpuDevice.Reinit(RgbReinitReason.Resume);
		world.Apply(sapphireGpuDevice, world.Frame("#0000ff"));
		t.Check("source/preserve-resume-keeps-detected-source", world.Calls(callCount) == "W 0F=01" && sapphireGpuDevice.SourceApplied);
		callCount = world.Backend.CallCount;
		sapphireGpuDevice.SetControlSource("native");
		world.Apply(sapphireGpuDevice, world.Frame("#ff0000"));
		t.Check("source/explicit-native-overrides-detected-external", world.Calls(callCount) == "W 0F=00 | W 10=06 | W 1A=FF | W 1B=00 | W 1C=00" && sapphireGpuDevice.ControlSource == "native" && sapphireGpuDevice.ControlIntent == "native" && sapphireGpuDevice.SourceApplied);
		World world2 = new World();
		SapphireGpuDevice sapphireGpuDevice2 = (SapphireGpuDevice)world2.Device();
		callCount = world2.Backend.CallCount;
		t.Check("source/preserve-resolves-detected-native-without-io", sapphireGpuDevice2.ResolveControlSource("preserve") == "native" && !sapphireGpuDevice2.SetControlSource("preserve") && sapphireGpuDevice2.ControlIntent == "preserve" && world2.Backend.CallCount == callCount);
		world2.Apply(sapphireGpuDevice2, world2.Frame("#ff0000"));
		t.Check("source/preserve-native-keeps-normal-rgb-sequence", world2.Calls(callCount) == "W 0F=00 | W 10=06 | W 1A=FF | W 1B=00 | W 1C=00" && sapphireGpuDevice2.SourceApplied);
		callCount = world2.Backend.CallCount;
		sapphireGpuDevice2.SetControlSource("external");
		world2.Apply(sapphireGpuDevice2, world2.Frame("#ff0000"));
		t.Check("source/explicit-external-overrides-detected-native", world2.Calls(callCount) == "W 0F=01" && sapphireGpuDevice2.ControlSource == "external" && sapphireGpuDevice2.ControlIntent == "external" && sapphireGpuDevice2.SourceApplied);
	}

	private static Rgb8 C(string hex)
	{
		Rgb8.TryParseHex(hex, out var c);
		return c;
	}

	private static string Render(in GpuOp op)
	{
		return RenderCall(op.Kind, op.Reg, op.Data.ToArray());
	}

	private static string RenderCall(GpuOpKind kind, byte reg, byte[] data)
	{
		return kind switch
		{
			GpuOpKind.ReadByteData => "R " + reg.ToString("X2"), 
			GpuOpKind.WriteByteData => "W " + reg.ToString("X2") + "=" + ((data.Length != 0) ? data[0].ToString("X2") : "??"), 
			_ => kind.ToString() + " " + reg.ToString("X2"), 
		};
	}

	private static string Ops(List<GpuOp> ops)
	{
		return string.Join(" | ", ops.Select((GpuOp o) => Render(in o)));
	}

	private static string Line(string what, string quad, int adapter, int bus)
	{
		return "[RGB][sapphire-gpu] " + what + " on " + quad + " via adl adapter " + adapter + " bus " + bus + " line 1 addr 0x28; device disabled for this session";
	}

	private static void Gv6Detection(RgbTest t)
	{
		World world = new World();
		Found found = world.Discover(world.Gpu(0, 3, "1002:744C:1DA2:E471"));
		t.Check("gv6-identified", found.Ok && found.Dev != null && found.Row.Addr7 == 40 && found.Row.Variant == "v3");
		t.Eq("gv6-reads", "R 00 | R 0F | R 10 | R 11 | R 13 | R 15 | R 16 | R 1A | R 1B | R 1C", world.Calls());
		t.Eq("gv6-no-writes", 0, world.WriteCalls);
		SapphireGpuFacts sapphireGpuFacts = found.Facts as SapphireGpuFacts;
		SapphireV3Snapshot sapphireV3Snapshot = sapphireGpuFacts?.Snapshot;
		t.Check("gv6-snapshot", (object)sapphireV3Snapshot != null && sapphireV3Snapshot.Mode == 6 && sapphireV3Snapshot.External == 0 && sapphireV3Snapshot.Speed15 == 100 && sapphireV3Snapshot.Speed11 == 20 && sapphireV3Snapshot.Speed13 == 10 && sapphireV3Snapshot.Speed16 == 64 && sapphireV3Snapshot.R == 0 && sapphireV3Snapshot.G == 0 && sapphireV3Snapshot.B == byte.MaxValue && !sapphireGpuFacts.External, "snapshot=" + sapphireV3Snapshot);
		t.Check("gv6-interpretation-blue", (object)sapphireV3Snapshot != null && new Rgb8(sapphireV3Snapshot.R, sapphireV3Snapshot.G, sapphireV3Snapshot.B) == new Rgb8(0, 0, byte.MaxValue));
		IRgbDevice dev = found.Dev;
		t.Check("gv6-caps", dev.Caps.Class == RgbClass.GpuAmd && dev.Caps.StreamMaxFps == 0 && dev.Caps.HwModes == (RgbHwModes.Static | RgbHwModes.Cycle | RgbHwModes.Rainbow) && !dev.Caps.HwBrightness && dev.Zones.Count == 1 && dev.Zones[0].Kind == RgbZoneKind.GpuZone && dev.Zones[0].LedCount == 1 && dev.Bus == RgbBusKind.AdlI2c && dev.Brand == "sapphire" && dev.Family == RgbFamily.SapphireGpu, "caps=" + dev.Caps);
		t.Check("gv6-id-and-fieldline", dev.Id == "amd:1002:744c:1da2:e471:3" && dev.FieldLine.Contains("0F=00 10=06") && dev.FieldLine.Contains("1C=FF"), dev.Id + " / " + dev.FieldLine);
		t.Check("gv6-detection-does-not-seed-shadow", dev is SapphireGpuDevice sapphireGpuDevice && !sapphireGpuDevice.ShadowValid);
		World world2 = new World();
		GpuBusInfo bus = world2.Gpu(0, 3, "1002:744C:1DA2:E471");
		world2.Backend.Responders.Remove((bus.Key, 40));
		world2.Chip(bus)[15] = 1;
		Found found2 = world2.Discover(bus);
		t.Check("gv6-external-state-kept", found2.Ok && found2.Facts is SapphireGpuFacts { External: not false } && world2.WriteCalls == 0);
		World world3 = new World();
		GpuBusInfo bus2 = world3.Gpu(0, 3, "1002:744C:1DA2:E471", chip: false);
		Found f = world3.Discover(bus2);
		string line = Line("presence read failed (transport error)", "1002:744C:1DA2:E471", 0, 3);
		t.Check("gv6-presence-nack", !f.Ok && f.Dev == null && f.Facts is SapphireGpuRejection { Reason: "sapphire_v3_presence_read_failed" } && f.Ch.State == DeviceHealthState.Rejected, "facts=" + f.Facts);
		t.Eq("gv6-presence-nack-one-call", "R 00", world3.Calls());
		t.Check("gv6-presence-nack-log", Enumerable.Count(RgbSelftestRunner.Capture.Lines, (string l) => l == "rgb: " + line) == 1, string.Join(" || ", RgbSelftestRunner.Capture.Lines));
		GpuIdentityChannel ch = new GuardedGpuI2c(world3.Backend, bus2, world3.Hold, world3.Clock).ForCandidate(f.Row);
		bool flag = world3.Family.Identify(ch, f.Row, world3.Ctx, out object _);
		t.Check("gv6-no-retry-rescan", !flag && world3.Backend.CallCount == 1 && RgbSelftestRunner.Capture.Count(line) == 1);
		t.Throws<InvalidOperationException>("gv6-bind-refused", () =>
		{
			f.G.Bind(f.Ch, "amd:x", SapphireGpuFamily.Caps, SapphireV3WritePolicy.Instance);
		});
		World world4 = new World();
		GpuBusInfo bus3 = world4.Gpu(0, 3, "1002:744C:1DA2:E471");
		world4.Backend.StatusAt[5] = -1;
		Found found3 = world4.Discover(bus3);
		t.Check("gv6-state-read-failed", !found3.Ok && found3.Facts is SapphireGpuRejection { Reason: "sapphire_v3_state_read_failed" } && world4.Backend.CallCount == 5 && world4.WriteCalls == 0, "calls=" + world4.Backend.CallCount);
		t.Eq("gv6-state-read-log", 1, RgbSelftestRunner.Capture.Count(Line("state read 0x13 failed (transport error)", "1002:744C:1DA2:E471", 0, 3)));
		(string, byte, byte)[] array = new (string, byte, byte)[3]
		{
			("mode-ff", 16, byte.MaxValue),
			("ext-02", 15, 2),
			("mode-08", 16, 8)
		};
		for (int num = 0; num < array.Length; num++)
		{
			(string, byte, byte) tuple = array[num];
			string item = tuple.Item1;
			byte item2 = tuple.Item2;
			byte item3 = tuple.Item3;
			World world5 = new World();
			GpuBusInfo bus4 = world5.Gpu(0, 3, "1002:744C:1DA2:E471");
			world5.Backend.Responders.Remove((bus4.Key, 40));
			world5.Chip(bus4)[item2] = item3;
			Found found4 = world5.Discover(bus4);
			t.Check("gv6-implausible-" + item, !found4.Ok && found4.Facts is SapphireGpuRejection { Reason: "sapphire_v3_implausible" } && world5.Backend.CallCount == 10 && world5.WriteCalls == 0);
		}
		World world6 = new World();
		GpuBusInfo bus5 = world6.Gpu(0, 3, "1002:744C:1DA2:E471", chip: false);
		Array.Fill(world6.Backend.SetRegisters(bus5.Key, 40), byte.MaxValue);
		Found found5 = world6.Discover(bus5);
		t.Check("gv6-all-ff-rejected", !found5.Ok && world6.WriteCalls == 0);
		World world7 = new World();
		world7.Hold.SetPolicy(RgbPolicy.HoldGame);
		Found found6 = world7.Discover(world7.Gpu(0, 3, "1002:744C:1DA2:E471"));
		t.Check("gv6-identity-in-game", found6.Ok && world7.Backend.CallCount == 10);
	}

	private static void Gv7To12(RgbTest t)
	{
		World world = new World();
		IRgbDevice d = world.Device();
		int count = world.Backend.Calls.Count;
		world.Apply(d, world.Frame("#ff0000"));
		t.Eq("gv7-static-red", "W 0F=00 | W 10=06 | W 1A=FF | W 1B=00 | W 1C=00", world.W(0));
		(GpuBusKey, byte, GpuOpKind, byte, byte[], int) tuple = world.Backend.Calls[count + 1];
		t.Check("gv7-mode-write-shape", tuple.Item2 == 40 && tuple.Item3 == GpuOpKind.WriteByteData && tuple.Item4 == 16 && tuple.Item5.Length == 1 && tuple.Item5[0] == 6);
		World world2 = new World();
		IRgbDevice d2 = world2.Device();
		world2.Apply(d2, world2.Hw(HwMode.Rainbow, "#000000", 50, 100));
		t.Eq("gv8-rainbow-mid", "W 0F=00 | W 15=82 | W 10=00", world2.W(0));
		t.Eq("gv8-speed-ends", "0A FA", SapphireV3Seq.RainbowSpeed(0).ToString("X2") + " " + SapphireV3Seq.RainbowSpeed(100).ToString("X2"));
		World world3 = new World();
		IRgbDevice d3 = world3.Device();
		world3.Apply(d3, world3.Hw(HwMode.Cycle, "#000000", 100, 100));
		t.Eq("gv9-cycle-fastest", "W 0F=00 | W 13=01 | W 10=02", world3.W(0));
		int count2 = world3.Writes.Count;
		world3.Apply(d3, world3.Hw(HwMode.Cycle, "#000000", 0, 100));
		t.Eq("gv9-cycle-slowest", "W 0F=00 | W 13=1E | W 10=02", world3.W(count2));
		count2 = world3.Writes.Count;
		world3.Apply(d3, world3.Hw(HwMode.Cycle, "#000000", 0, 100));
		t.Eq("gv9-same-speed-nothing", "", world3.W(count2));
		t.Check("gv9-clamp", SapphireV3Seq.ClampSpeed(19, 0) == 1 && SapphireV3Seq.ClampSpeed(19, 31) == 30);
		t.Eq("gv9-builder-never-zero", "W 0F=00 | W 13=01 | W 10=02", Ops(SapphireV3Seq.Full(2, 0, Rgb8.Black)));
		World world4 = new World();
		SapphireGpuDevice sapphireGpuDevice = (SapphireGpuDevice)world4.Device();
		world4.Apply(sapphireGpuDevice, world4.Frame("#ff0000"));
		int count3 = world4.Writes.Count;
		world4.Apply(sapphireGpuDevice, world4.Off());
		t.Eq("gv10-off", "W 0F=00 | W 1A=00 | W 1B=00 | W 1C=00 | W 10=07", world4.W(count3));
		(byte, byte, byte, Rgb8) shadowForTest = sapphireGpuDevice.ShadowForTest;
		t.Check("gv10-shadow-records-off", sapphireGpuDevice.ShadowValid && shadowForTest.Item1 == 0 && shadowForTest.Item2 == 7 && shadowForTest.Item4 == Rgb8.Black, shadowForTest.ToString());
		count3 = world4.Writes.Count;
		world4.Apply(sapphireGpuDevice, world4.Off());
		t.Eq("gv10-off-again-nothing", "", world4.W(count3));
		t.Eq("gv10-builder", "W 0F=00 | W 1A=00 | W 1B=00 | W 1C=00 | W 10=07", Ops(SapphireV3Seq.Off()));
		t.Eq("gv11-hand-back", "W 0F=01", Ops(SapphireV3Seq.HandBack()));
		World world5 = new World();
		IRgbDevice d4 = world5.Device();
		world5.Apply(d4, world5.Hw(HwMode.Static, "#ff8000", 0, 50));
		t.Eq("gv12-50pct", "W 0F=00 | W 10=06 | W 1A=80 | W 1B=40 | W 1C=00", world5.W(0));
		int count4 = world5.Writes.Count;
		world5.Apply(d4, world5.Hw(HwMode.Static, "#ff8000", 0, 0));
		t.Eq("gv12-0pct-still-static", "W 1A=00 | W 1B=00", world5.W(count4));
		count4 = world5.Writes.Count;
		world5.Apply(d4, world5.Hw(HwMode.Static, "#ff8000", 0, 100));
		t.Eq("gv12-100pct-unchanged", "W 1A=FF | W 1B=80", world5.W(count4));
		count4 = world5.Writes.Count;
		world5.Apply(d4, world5.Hw(HwMode.Breath, "#ff8000", 50, 100));
		t.Eq("breath-falls-back-to-static", "", world5.W(count4));
	}

	private static void Gv13WriteSet(RgbTest t)
	{
		SapphireV3WritePolicy p = SapphireV3WritePolicy.Instance;
		t.Check("gv13-unknown-regs", !A(18, 1) && !A(41, 1) && !A(62, 1) && !A(20, 0) && !A(0, 0) && !A(85, 0));
		t.Check("gv13-mode", A(16, 0) && A(16, 7) && !A(16, 8) && !A(16, byte.MaxValue));
		t.Check("gv13-external", A(15, 0) && A(15, 1) && !A(15, 2));
		t.Check("gv13-runway-5-50", !A(17, 4) && A(17, 5) && A(17, 50) && !A(17, 51));
		t.Check("gv13-cycle-1-30", !A(19, 0) && A(19, 1) && A(19, 30) && !A(19, 31));
		t.Check("gv13-rainbow-10-250", !A(21, 9) && A(21, 10) && A(21, 250) && !A(21, 251));
		t.Check("gv13-serial-5-255", !A(22, 4) && A(22, 5) && A(22, byte.MaxValue));
		t.Check("gv13-colour-any", A(26, 0) && A(27, 128) && A(28, byte.MaxValue));
		t.Check("gv13-no-other-kinds", !p.Allows(GpuOp.WriteWordData(16, 6)) && !p.Allows(GpuOp.WriteI2cBlock(26, new byte[3] { 1, 2, 3 })) && p.Allows(GpuOp.ReadByteData(16)) && !p.Allows(GpuOp.ReadByteData(62)));
		World world = new World();
		Found found = world.Discover(world.Gpu(0, 3, "1002:744C:1DA2:E471"));
		GpuI2cTarget target = found.Target;
		int callCount = world.Backend.CallCount;
		TxResult txResult = target.Execute(GpuOp.WriteByteData(62, 16));
		TxResult txResult2 = target.Execute(GpuOp.WriteByteData(16, byte.MaxValue));
		TxResult txResult3 = target.Execute(GpuOp.WriteByteData(18, 1));
		t.Check("gv13-port-refuses", txResult == TxResult.NotPermitted && txResult2 == TxResult.NotPermitted && txResult3 == TxResult.NotPermitted && world.Backend.CallCount == callCount, txResult.ToString() + "/" + txResult2.ToString() + "/" + txResult3);
		TxResult txResult4 = target.Execute(GpuOp.WriteByteData(16, 6));
		t.Check("gv13-port-positive", txResult4 == TxResult.Ok && world.Backend.CallCount == callCount + 1, "r=" + txResult4);
		GpuQuad.TryParse(V1Quads[1], out var q);
		GpuAllowRow v1Row = new GpuAllowRow(q, GpuBusType.Amd, 85, RgbFamily.SapphireGpu, "v1", "", 0, 0, "fake");
		GpuAllowRow row = new GpuAllowRow(q, GpuBusType.Amd, 85, RgbFamily.SapphireGpu, "v3", "", 0, 0, "fake");
		GpuAllowRow row2 = found.Row with
		{
			Variant = "v1"
		};
		t.Check("gv13-address-family", !world.Family.Handles(v1Row) && !world.Family.Handles(row) && !world.Family.Handles(row2) && world.Family.Handles(found.Row));
		World world2 = new World();
		GpuBusInfo bus = world2.Gpu(0, 7, V1Quads[1]);
		GuardedGpuI2c g = new GuardedGpuI2c(world2.Backend, bus, world2.Hold, world2.Clock);
		t.Throws<InvalidOperationException>("gv13-address-guard-0x55", () =>
		{
			g.ForCandidate(v1Row);
		});
		t.Check("gv13-address-zero-traffic", world2.Backend.CallCount == 0);
		bool A(byte reg, byte v)
		{
			return p.Allows(GpuOp.WriteByteData(reg, v));
		}
	}

	private static void Gv14Isolation(RgbTest t)
	{
		World world = new World();
		IRgbDevice rgbDevice = world.Device();
		IRgbDevice rgbDevice2 = world.Device("1002:73DF:1DA2:E445", 1, 5);
		int callCount = world.Backend.CallCount;
		world.Backend.StatusAt[callCount + 4] = -1;
		world.Apply(rgbDevice, world.Frame("#ff0000"));
		t.Eq("gv14-sequence-cut", "W 0F=00 | W 10=06 | W 1A=FF | W 1B=00", world.Calls(callCount));
		t.Check("gv14-transient-not-disabled", rgbDevice.Port.Health == DeviceHealthState.Active && RgbSelftestRunner.Capture.Count("disabled " + rgbDevice.Id) == 0);
		bool ok = false;
		for (int i = 2; i <= 8; i++)
		{
			world.Clock.Advance(5001L);
			world.Backend.StatusAt[world.Backend.CallCount + 1] = -1;
			world.Apply(rgbDevice, world.Frame("#ff0000"));
			if (i == 7)
			{
				ok = rgbDevice.Port.Health == DeviceHealthState.Active;
			}
		}
		t.Check("gv14-alive-until-eighth", ok);
		t.Eq("gv14-disabled", DeviceHealthState.Disabled, rgbDevice.Port.Health);
		t.Eq("gv14-log-once", 1, RgbSelftestRunner.Capture.Count("disabled " + rgbDevice.Id));
		int callCount2 = world.Backend.CallCount;
		world.Apply(rgbDevice, world.Frame("#00ff00"));
		world.Apply(rgbDevice, world.Off());
		t.Check("gv14-no-retry", world.Backend.CallCount == callCount2 && RgbSelftestRunner.Capture.Count("disabled " + rgbDevice.Id) == 1);
		int count = world.Writes.Count;
		world.Apply(rgbDevice2, world.Frame("#ff0000"));
		t.Check("gv14-other-device-unaffected", world.W(count) == "W 0F=00 | W 10=06 | W 1A=FF | W 1B=00 | W 1C=00" && rgbDevice2.Port.Health == DeviceHealthState.Active && world.Writes.Skip(count).All(((int Bus, string Text) x) => x.Bus == 5), world.W(count));
	}

	private static void Gv15Deny(RgbTest t)
	{
		t.Check("gv15-0x28-allowed", !GpuDenylist.Denies(40));
		t.Check("gv15-shifted-form-would-deny", GpuDenylist.Denies(80));
		t.Check("gv15-0x55-denied", GpuDenylist.Denies(85) && GpuDenylist.Denies(84) && GpuDenylist.Denies(86));
		World world = new World();
		Found found = world.Discover(world.Gpu(0, 3, "1002:744C:1DA2:E471"));
		t.Check("gv15-v3-reaches-backend", found.Ok && world.Backend.DeniedCount == 0 && world.Backend.CallsTo(40) == 10);
		int num = world.Backend.Execute(world.Backend.Buses[0].Key, 85, GpuOp.ReadByteData(0), new byte[1]);
		t.Check("gv15-backend-denies-0x55", num != 0 && world.Backend.DeniedCount == 1 && world.Backend.CallsTo(85) == 0);
	}

	private static void Gv16Dedupe(RgbTest t)
	{
		string[] value = new string[3] { "PCI\\VEN_1002&DEV_744C&SUBSYS_E4711DA2&REV_C8", "PCI\\VEN_1002&DEV_73DF&SUBSYS_E4451DA2&REV_C1", "PCI\\VEN_1002&DEV_744C&SUBSYS_E4711DA2&REV_C8" }.Select((string s) => (!GpuQuad.TryFromPnp(s, out var q)) ? "fail" : q.ToString()).ToArray();
		t.Eq("gv16-input-parse", "1002:744C:1DA2:E471 1002:73DF:1DA2:E445 1002:744C:1DA2:E471", string.Join(" ", value));
		World world = new World();
		List<IRgbDevice> list = new List<IRgbDevice>
		{
			world.Device(),
			world.Device("1002:73DF:1DA2:E445", 1, 5)
		};
		int actual = Enumerable.Count(world.Backend.Calls, ((GpuBusKey Key, byte Addr, GpuOpKind Kind, byte Reg, byte[] Data, int ReadLen) c) => c.Kind == GpuOpKind.ReadByteData && c.Reg == 0);
		t.Eq("gv16-two-presence-reads", 2, actual);
		t.Check("gv16-keyed-by-bus", list[0].Id == "amd:1002:744c:1da2:e471:3" && list[1].Id == "amd:1002:73df:1da2:e445:5", list[0].Id + " " + list[1].Id);
		world.Apply(list[0], world.Frame("#ff0000"));
		world.Apply(list[1], world.Frame("#00ff00"));
		t.Check("gv16-separate-traffic", Enumerable.Count(world.Writes, ((int Bus, string Text) x) => x.Bus == 3) == 5 && Enumerable.Count(world.Writes, ((int Bus, string Text) x) => x.Bus == 5) == 5);
		World world2 = new World();
		GpuBusInfo bus = world2.Gpu(0, 3, "1002:744C:1DA2:E471", chip: false);
		Found found = world2.Discover(bus);
		GpuBusInfo bus2 = world2.Gpu(2, 3, "1002:744C:1DA2:E471");
		int callCount = world2.Backend.CallCount;
		Found found2 = world2.Discover(bus2);
		t.Check("gv16-failure-keyed-by-bus", !found.Ok && !found2.Ok && world2.Backend.CallCount == callCount && callCount == 1, "calls=" + world2.Backend.CallCount);
		Found found3 = world2.Discover(world2.Gpu(1, 5, "1002:73DF:1DA2:E445"));
		t.Check("gv16-other-bus-positive", found3.Ok);
	}

	private static void Gv18OffThenStatic(RgbTest t)
	{
		World world = new World();
		IRgbDevice d = world.Device();
		world.Apply(d, world.Frame("#ff0000"));
		int count = world.Writes.Count;
		world.Apply(d, world.Off());
		t.Eq("gv18-off", "W 0F=00 | W 1A=00 | W 1B=00 | W 1C=00 | W 10=07", world.W(count));
		count = world.Writes.Count;
		world.Apply(d, world.Frame("#ff0000"));
		t.Eq("gv18-static-after-off-full", "W 0F=00 | W 10=06 | W 1A=FF | W 1B=00 | W 1C=00", world.W(count));
	}

	private static void Gv19Shadow(RgbTest t)
	{
		World world = new World();
		IRgbDevice rgbDevice = world.Device();
		world.Apply(rgbDevice, world.Frame("#00ff00"));
		t.Eq("gv19-1-first-apply", "W 0F=00 | W 10=06 | W 1A=00 | W 1B=FF | W 1C=00", world.W(0));
		int count = world.Writes.Count;
		world.Apply(rgbDevice, world.Frame("#00ff00"));
		t.Eq("gv19-2-same-frame", "", world.W(count));
		count = world.Writes.Count;
		world.Apply(rgbDevice, world.Frame("#00ff80"));
		t.Eq("gv19-3-colour-change", "W 1C=80", world.W(count));
		count = world.Writes.Count;
		rgbDevice.Reinit(RgbReinitReason.Resume);
		t.Eq("gv19-reinit-sends-nothing", "", world.W(count));
		world.Apply(rgbDevice, world.Frame("#00ff80"));
		t.Eq("gv19-4-resume-full", "W 0F=00 | W 10=06 | W 1A=00 | W 1B=FF | W 1C=80", world.W(count));
		count = world.Writes.Count;
		world.Apply(rgbDevice, world.Frame("#00ff80"));
		t.Eq("gv19-5-same-frame", "", world.W(count));
		world.Hold.SetPolicy(RgbPolicy.HoldGame);
		rgbDevice.Reinit(RgbReinitReason.GameEdge);
		RgbOutput o = world.Frame("#00ff80");
		count = world.Writes.Count;
		world.Apply(rgbDevice, o);
		t.Eq("gv19-6-game-start-full", "W 0F=00 | W 10=06 | W 1A=00 | W 1B=FF | W 1C=80", world.W(count));
		int callCount = world.Backend.CallCount;
		world.Apply(rgbDevice, o);
		rgbDevice.Apply(world.Frame("#ff0000"));
		t.Check("gv19-6-silent-in-game", world.Backend.CallCount == callCount && rgbDevice.Port.Health == DeviceHealthState.Active, "calls " + (world.Backend.CallCount - callCount));
		world.Hold.SetPolicy(RgbPolicy.Animate);
		rgbDevice.Reinit(RgbReinitReason.GameEdge);
		count = world.Writes.Count;
		world.Apply(rgbDevice, world.Frame("#00ff80"));
		t.Eq("gv19-6-game-end-full", "W 0F=00 | W 10=06 | W 1A=00 | W 1B=FF | W 1C=80", world.W(count));
		RgbReinitReason[] array = new RgbReinitReason[3]
		{
			RgbReinitReason.ReOwn,
			RgbReinitReason.Takeover,
			RgbReinitReason.Reenumerated
		};
		for (int i = 0; i < array.Length; i++)
		{
			RgbReinitReason reason = array[i];
			count = world.Writes.Count;
			rgbDevice.Reinit(reason);
			world.Apply(rgbDevice, world.Frame("#00ff80"));
			t.Eq("gv19-reinit-" + reason.ToString().ToLowerInvariant(), "W 0F=00 | W 10=06 | W 1A=00 | W 1B=FF | W 1C=80", world.W(count));
		}
		World world2 = new World();
		IRgbDevice rgbDevice2 = world2.Device();
		world2.Apply(rgbDevice2, world2.Frame("#ff0000"));
		int count2 = world2.Writes.Count;
		world2.Apply(rgbDevice2, world2.Off());
		t.Eq("gv19-sleep-off", "W 0F=00 | W 1A=00 | W 1B=00 | W 1C=00 | W 10=07", world2.W(count2));
		rgbDevice2.Reinit(RgbReinitReason.Resume);
		count2 = world2.Writes.Count;
		world2.Apply(rgbDevice2, world2.Frame("#ff0000"));
		t.Eq("gv19-wake-static-full", "W 0F=00 | W 10=06 | W 1A=FF | W 1B=00 | W 1C=00", world2.W(count2));
		World world3 = new World();
		IRgbDevice d = world3.Device();
		world3.Apply(d, world3.Frame("#ff0000"));
		world3.Apply(d, world3.Hw(HwMode.Rainbow, "#000000", 50, 100));
		int count3 = world3.Writes.Count;
		world3.Apply(d, world3.Frame("#ff0000"));
		t.Eq("rule3-mode-change-full", "W 0F=00 | W 10=06 | W 1A=FF | W 1B=00 | W 1C=00", world3.W(count3));
	}

	private static void Gv20Restore(RgbTest t)
	{
		t.Eq("gv20-external", "W 0F=01", Ops(SapphireV3Seq.Restore(S(1, 6, 20, 10, 100, 64, 170, 0, 0))));
		t.Eq("gv20-rainbow", "W 0F=00 | W 15=64 | W 10=00", Ops(SapphireV3Seq.Restore(S(0, 0, 20, 10, 100, 64, 0, 0, 0))));
		t.Eq("gv20-static-raw-copy", "W 0F=00 | W 10=06 | W 1A=12 | W 1B=34 | W 1C=56", Ops(SapphireV3Seq.Restore(S(0, 6, 20, 10, 100, 64, 18, 52, 86))));
		t.Eq("gv20-bad-speed-skipped", "W 0F=00 | W 10=02", Ops(SapphireV3Seq.Restore(S(0, 2, 20, 0, 100, 64, 0, 0, 0))));
		t.Eq("gv20-bad-mode-nothing", "", Ops(SapphireV3Seq.Restore(S(0, 9, 20, 10, 100, 64, 0, 0, 0))));
		t.Eq("gv20-bad-external-nothing", "", Ops(SapphireV3Seq.Restore(S(2, 6, 20, 10, 100, 64, 0, 0, 0))));
		t.Eq("gv20-runway-serial", "W 0F=00 | W 11=14 | W 10=01 / W 0F=00 | W 16=40 | W 10=03", Ops(SapphireV3Seq.Restore(S(0, 1, 20, 10, 100, 64, 0, 0, 0))) + " / " + Ops(SapphireV3Seq.Restore(S(0, 3, 20, 10, 100, 64, 0, 0, 0))));
		bool flag = true;
		for (int i = 0; i <= 2; i++)
		{
			for (int j = 0; j <= 10; j++)
			{
				byte[] array = new byte[10] { 0, 1, 5, 30, 31, 50, 51, 250, 251, 255 };
				foreach (byte b in array)
				{
					List<GpuOp> source = SapphireV3Seq.Restore(S((byte)i, (byte)j, b, b, b, b, b, b, b));
					flag &= source.All((GpuOp o) => SapphireV3WritePolicy.Instance.Allows(in o));
				}
			}
		}
		t.Check("gv20-every-write-validated", flag);
		World world = new World();
		IRgbDevice rgbDevice = world.Device();
		world.Apply(rgbDevice, world.Frame("#ff0000"));
		rgbDevice.Reinit(RgbReinitReason.ReOwn);
		int count = world.Writes.Count;
		world.Apply(rgbDevice, world.Frame("#ff0000"));
		t.Eq("gv20-next-apply-full", "W 0F=00 | W 10=06 | W 1A=FF | W 1B=00 | W 1C=00", world.W(count));
		t.Check("gv20-device-snapshot-kept", rgbDevice is SapphireGpuDevice sapphireGpuDevice && sapphireGpuDevice.Snapshot.Mode == 6 && sapphireGpuDevice.Snapshot.B == byte.MaxValue);
		static SapphireV3Snapshot S(byte ext, byte mode, byte s11 = 20, byte s13 = 10, byte s15 = 100, byte s16 = 64, byte r = 0, byte g = 0, byte b2 = 0)
		{
			return new SapphireV3Snapshot(ext, mode, s11, s13, s15, s16, r, g, b2);
		}
	}

	private static void V1Facts(RgbTest t)
	{
		SapphireGpuFamily fam = new SapphireGpuFamily();
		string[] v1Quads = V1Quads;
		foreach (string text in v1Quads)
		{
			GpuQuad.TryParse(text, out var q);
			bool flag = GpuAllowlist.Disabled.Any(((GpuQuad Quad, GpuBusType Bus, byte Addr7, string Reason) d) => d.Quad == q && d.Bus == GpuBusType.Amd && d.Addr7 == 85);
			GpuAllowRow row = new GpuAllowRow(q, GpuBusType.Amd, 85, RgbFamily.SapphireGpu, "v1", "", 0, 0, "fake");
			t.Check("v1-row-disabled-" + text.Replace(":", "").ToLowerInvariant(), ((GpuAllowlist.For(q, GpuBusType.Amd).Count == 0) & flag) && !fam.Handles(row));
		}
		World world = new World();
		GpuBusInfo bus = world.Gpu(0, 9, V1Quads[1], chip: false);
		world.Backend.SetRegisters(bus.Key, 85);
		Found found = world.Discover(bus);
		t.Check("v1-zero-traffic", (object)found.Row == null && world.Backend.CallCount == 0);
		int actual = Enumerable.Count(GpuAllowlist.Rows, (GpuAllowRow r) => r.Family == RgbFamily.SapphireGpu && fam.Handles(r));
		t.Eq("v3-rows-enabled", 28, actual);
	}

	private static void NeverSent(RgbTest t)
	{
		World world = new World();
		IRgbDevice rgbDevice = world.Device();
		List<RgbOutput> list = new List<RgbOutput>
		{
			world.Off(),
			world.Frame("#ffffff"),
			world.Off(),
			world.Frame("#000000")
		};
		HwMode[] array = new HwMode[5]
		{
			HwMode.Static,
			HwMode.Breath,
			HwMode.Rainbow,
			HwMode.Cycle,
			HwMode.Off
		};
		foreach (HwMode m in array)
		{
			int[] array2 = new int[5] { 0, 1, 50, 99, 100 };
			foreach (int bright in array2)
			{
				int[] array3 = new int[6] { 0, 1, 49, 50, 99, 100 };
				foreach (int speed in array3)
				{
					list.Add(world.Hw(m, "#7f3f1f", speed, bright));
				}
			}
		}
		foreach (RgbOutput item in list)
		{
			world.Apply(rgbDevice, item);
			rgbDevice.Reinit(RgbReinitReason.Resume);
		}
		List<string> list2 = world.Writes.Select(((int Bus, string Text) x) => x.Text).ToList();
		bool flag = world.Backend.Calls.Where(((GpuBusKey Key, byte Addr, GpuOpKind Kind, byte Reg, byte[] Data, int ReadLen) c) => c.Kind == GpuOpKind.WriteByteData).All(((GpuBusKey Key, byte Addr, GpuOpKind Kind, byte Reg, byte[] Data, int ReadLen) c) => SapphireV3Seq.WriteAllowed(c.Reg, c.Data[0]));
		t.Check("never-outside-write-set", flag && list2.Count > 100, "writes " + list2.Count);
		t.Check("never-hand-back-or-3e", list2.All((string x) => x != "W 0F=01" && !x.StartsWith("W 3E", StringComparison.Ordinal) && !x.StartsWith("W 12", StringComparison.Ordinal) && !x.StartsWith("W 29", StringComparison.Ordinal)));
		t.Check("never-reads-after-bind", world.Backend.Calls.Skip(10).All(((GpuBusKey Key, byte Addr, GpuOpKind Kind, byte Reg, byte[] Data, int ReadLen) c) => c.Kind == GpuOpKind.WriteByteData));
		t.Check("never-healthy", rgbDevice.Port.Health == DeviceHealthState.Active && RgbSelftestRunner.Capture.Count("sapphire-gpu " + rgbDevice.Id) == 0, string.Join(" || ", RgbSelftestRunner.Capture.Lines));
	}
}
