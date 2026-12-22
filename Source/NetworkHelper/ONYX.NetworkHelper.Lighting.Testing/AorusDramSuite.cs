using System;
using System.Linq;
using ONYX.NetworkHelper.Lighting.Drivers;
using ONYX.Rgb;
using ONYX.Rgb.Testing;

namespace ONYX.NetworkHelper.Lighting.Testing;

public sealed class AorusDramSuite : IRgbSelftestSuite
{
	private sealed class World
	{
		internal Func<bool>? RamAllowed;

		internal readonly FakeClock Clock = new FakeClock(1000000L);

		internal readonly HoldGate Hold = new HoldGate();

		internal readonly SimSmbusBackend Backend;

		internal readonly GuardedSmbus Bus;

		internal readonly AorusDramFamily Family = new AorusDramFamily();

		internal readonly RgbPlatformFacts Facts;

		internal readonly RgbDriverContext Context;

		internal readonly SimSmbusDevice Controller;

		internal World(SmbiosInfo? info = null, SmbusDimmGen generation = SmbusDimmGen.Ddr4Aorus)
		{
			RgbTrace trace = new RgbTrace();
			Backend = new SimSmbusBackend(trace, isPiix4: false, generation);
			Hold.SetPolicy(RgbPolicy.Animate);
			Bus = new GuardedSmbus(Backend, new FakeSmbusMutex(trace), Hold, Clock, generation);
			Facts = new RgbPlatformFacts(info ?? Info(M(), M()));
			Context = new RgbDriverContext
			{
				Clock = Clock,
				Hold = Hold,
				Host = RgbHostKind.Helper,
				RamDetectionAllowed = () => RamAllowed?.Invoke() ?? true
			};
			Controller = Backend.AddDevice(103);
			Controller.Regs[237] = 130;
			Controller.Regs[238] = 50;
			Controller.Regs[235] = 0;
			Controller.Regs[236] = 8;
			RgbLog.ResetLatchesForTest();
		}

		internal AorusDramDevice? Detect()
		{
			return Family.Detect(Bus, Facts, Context).OfType<AorusDramDevice>().SingleOrDefault();
		}

		internal byte[][] Blocks()
		{
			return (from x in Backend.Log
				where x.Op.Write && x.Op.Command == 32
				select x.Op.Data).ToArray();
		}
	}

	private static readonly Rgb8[] Gradient = new Rgb8[6]
	{
		new Rgb8(16, 32, 48),
		new Rgb8(64, 80, 96),
		new Rgb8(112, 128, 144),
		new Rgb8(160, 176, 192),
		new Rgb8(208, 224, 240),
		new Rgb8(18, 52, 86)
	};

	private const int LedCount = 6;

	public string Name => "aorus-dram";

	public int Order => 36;

	public RgbHostKind Host => RgbHostKind.Helper;

	public void Run(RgbTest t)
	{
		LiveCancellation(t);
		Gates(t);
		Identity(t);
		Colours(t);
		Failures(t);
		SustainedFrames(t);
		Policies(t);
	}

	private static SmbiosMemory M(string part = "GP-ARS16G32", string manufacturer = "GIGABYTE", int type = 26, int form = 9)
	{
		return new SmbiosMemory("DIMM_A2", manufacturer, part, type, form);
	}

	private static SmbiosInfo Info(params SmbiosMemory[] modules)
	{
		return new SmbiosInfo("GIGABYTE", "Z390 AORUS PRO", modules);
	}

	private static RgbOutput Frame(params Rgb8[] colours)
	{
		return new RgbOutput
		{
			Kind = RgbOutputKind.Frame,
			Frame = colours,
			Revision = 1L
		};
	}

	private static void Gates(RgbTest t)
	{
		string[] array = new string[4] { "GP-AR32C16S8K2HU416R", "GP-AR32C16S8K2HU416RD", "GP-ARS16G32", "GP-ARS16G32D" };
		foreach (string text in array)
		{
			t.Check("gate/exact-" + text, AorusDramFamily.IsPopulationSupported(Info(M(text))));
		}
		(string, SmbiosInfo)[] array2 = new (string, SmbiosInfo)[10]
		{
			("empty", SmbiosInfo.Empty),
			("unknown-part", Info(M("AORUS RGB"))),
			("ddr5", Info(M("ARS32G60D5R", "GIGABYTE", 34))),
			("wrong-generation", Info(M("GP-ARS16G32", "GIGABYTE", 34))),
			("sodimm", Info(M("GP-ARS16G32", "GIGABYTE", 26, 13))),
			("unknown-form", Info(M("GP-ARS16G32", "GIGABYTE", 26, 0))),
			("conflicting-vendor", Info(M("GP-ARS16G32", "Corsair"))),
			("unknown-vendor", Info(M("GP-ARS16G32", "Unknown"))),
			("mixed", Info(M(), M("F4-3200C16-8GTZR", "G Skill Intl"))),
			("five-dimms", Info(Enumerable.Repeat(M(), 5).ToArray()))
		};
		for (int i = 0; i < array2.Length; i++)
		{
			(string, SmbiosInfo) tuple = array2[i];
			World world = new World(tuple.Item2);
			t.Check("gate/zero-traffic-" + tuple.Item1, world.Detect() == null && world.Backend.CallCount == 0);
		}
		SmbusDimmGen[] array3 = new SmbusDimmGen[4]
		{
			SmbusDimmGen.Ddr4,
			SmbusDimmGen.Ddr5,
			SmbusDimmGen.Ddr5Corsair,
			SmbusDimmGen.Unknown
		};
		for (int i = 0; i < array3.Length; i++)
		{
			SmbusDimmGen generation = array3[i];
			World world2 = new World(null, generation);
			t.Check("gate/scoped-bus-" + generation, world2.Detect() == null && world2.Backend.CallCount == 0);
		}
	}

	private static void Identity(RgbTest t)
	{
		World world = new World();
		AorusDramDevice aorusDramDevice = world.Detect();
		t.Check("identity/exact-repeated-words", aorusDramDevice != null && world.Backend.Log.Count == 7 && Enumerable.Count(world.Backend.Log, ((byte Addr, SmbusOp Op) x) => x.Op.Write) == 1 && world.Backend.Log.Single(((byte Addr, SmbusOp Op) x) => x.Op.Write).Op.Command == 225);
		t.Check("identity/no-quick-no-colour", world.Backend.Log.All(((byte Addr, SmbusOp Op) x) => x.Addr == 103 && x.Op.Protocol != SmbusProtocol.Quick) && world.Blocks().Length == 0);
		t.Check("identity/shared-six-led-zone", aorusDramDevice != null && aorusDramDevice.Sticks == 2 && aorusDramDevice.Zones.Count == 1 && aorusDramDevice.Zones[0].LedCount == 6 && aorusDramDevice.Caps.StreamMaxFps == 4 && aorusDramDevice.FieldLine.Contains("pulse_emulation", StringComparison.Ordinal));
		int callCount = world.Backend.CallCount;
		t.Check("identity/rescan-preserves-live-handle", world.Detect() == null && world.Backend.CallCount == callCount);
		World world2 = new World();
		world2.Controller.Regs[236] = 9;
		t.Check("identity/wrong-second-word-rejected", world2.Detect() == null && world2.Blocks().Length == 0);
		t.Check("identity/rejected-controller-revokes-unpromoted-permit", !world2.Bus.HasPermit(103));
		SmbusDeviceHandle smbusDeviceHandle = world2.Bus.Bind(103, AorusDramIdentityPolicy.Instance, AorusDramDevice.DeviceCaps, "identity-only");
		t.Check("identity/no-colour-permit-before-promotion", smbusDeviceHandle.Execute(AorusDramDevice.Packet(1, 2, Gradient[0], full: true)) == TxResult.NotPermitted && world2.Blocks().Length == 0);
		callCount = world2.Backend.CallCount;
		world2.Family.BeginBusSession();
		t.Check("identity/rejection-survives-bus-session", world2.Detect() == null && world2.Backend.CallCount == callCount);
		World unstable = new World();
		int wordReads = 0;
		unstable.Controller.OnRead = (SmbusOp op) =>
		{
			byte[] result = ((op.Protocol == SmbusProtocol.WordData && op.Command == 237) ? ((++wordReads == 1) ? new byte[2] { 130, 50 } : new byte[2] { 131, 50 }) : (from i in Enumerable.Range(op.Command, op.ReadLen)
				select unstable.Controller.Regs[i]).ToArray());
			return result;
		};
		t.Check("identity/changing-signature-rejected", unstable.Detect() == null && unstable.Blocks().Length == 0);
		RgbSelftestRunner.Capture.Clear();
		World preselector = new World();
		preselector.Controller.OnRead = (SmbusOp op) => (op.Protocol != SmbusProtocol.ByteData) ? (from i in Enumerable.Range(op.Command, op.ReadLen)
			select preselector.Controller.Regs[i]).ToArray() : null;
		t.Check("identity/preselector-nack-deferred-without-selector", preselector.Detect() == null && preselector.Family.LastAbort == "preselector_probe_nack" && preselector.Backend.CallCount == 1 && preselector.Backend.Log.All(((byte Addr, SmbusOp Op) x) => !x.Op.Write));
		t.Check("identity/preselector-nack-diagnostic-states-real-boundary", RgbSelftestRunner.Capture.Lines.Any((string line) => line.Contains("stage=preselector-byte-probe", StringComparison.Ordinal) && line.Contains("reg=0xED result=Nack selector_sent=false colour_writes=0", StringComparison.Ordinal)));
	}

	private static void Colours(RgbTest t)
	{
		World world = new World();
		AorusDramDevice aorusDramDevice = world.Detect();
		world.Backend.ResetCounters();
		aorusDramDevice.Apply(Frame(Gradient));
		byte[][] array = world.Blocks();
		t.Check("frame/first-full-then-five-short", array.Length == 6 && array[0].Length == 32 && array.Skip(1).All((byte[] x) => x.Length == 15));
		t.Check("frame/six-independent-masks-bgr", array.Select((byte[] x) => x[0]).SequenceEqual(new byte[6] { 1, 2, 4, 8, 16, 32 }) && array.Select((byte[] b, int i) => b[12] == Gradient[i].B && b[13] == Gradient[i].G && b[14] == Gradient[i].R).All((bool x) => x));
		t.Check("frame/apply-each-led", world.Backend.Log.Count == 12 && world.Backend.Log.Where(((byte Addr, SmbusOp Op) _, int i) => i % 2 == 1).All(((byte Addr, SmbusOp Op) x) => x.Op.Command == 40 && x.Op.Data[0] == 15));
		t.Eq("frame/whole-output-completed", RgbFrameOutcome.CompletedChanged, aorusDramDevice.TakeFrameOutcome());
		int callCount = world.Backend.CallCount;
		aorusDramDevice.Apply(Frame(Gradient));
		t.Check("frame/unchanged-zero-traffic", callCount == world.Backend.CallCount && aorusDramDevice.TakeFrameOutcome() == RgbFrameOutcome.CompletedUnchanged);
		world.Clock.Advance(1100L);
		world.Backend.ResetCounters();
		Rgb8[] array2 = (Rgb8[])Gradient.Clone();
		array2[3] = new Rgb8(170, 187, 204);
		aorusDramDevice.Apply(Frame(array2));
		byte[][] array3 = world.Blocks();
		t.Check("frame/one-led-delta", array3 != null && array3.Length == 1 && array3[0].Length == 15 && array3[0][0] == 8);
		world.Clock.Advance(1100L);
		world.Backend.ResetCounters();
		aorusDramDevice.Reinit(RgbReinitReason.Resume);
		aorusDramDevice.Apply(Frame(array2));
		t.Check("frame/resume-reinitializes-full-parameters", world.Blocks().Length == 6 && world.Blocks()[0].Length == 32);
		world.Clock.Advance(1100L);
		world.Backend.ResetCounters();
		aorusDramDevice.Apply(new RgbOutput
		{
			Kind = RgbOutputKind.Off
		});
		byte[][] array4 = world.Blocks();
		t.Check("off/all-six-one-volatile-command", array4 != null && array4.Length == 1 && array4[0][0] == 63 && array4[0][9] == 0 && world.Backend.CallCount == 2 && array4[0][12] == 0 && array4[0][13] == 0 && array4[0][14] == 0);
		callCount = world.Backend.CallCount;
		aorusDramDevice.Apply(new RgbOutput
		{
			Kind = RgbOutputKind.Off
		});
		t.Eq("off/unchanged-zero-traffic", callCount, world.Backend.CallCount);
		world.Clock.Advance(1100L);
		world.Backend.ResetCounters();
		aorusDramDevice.Apply(new RgbOutput
		{
			Kind = RgbOutputKind.Hw,
			Hw = new RgbHwIntent[1]
			{
				new RgbHwIntent(HwMode.Static, new Rgb8(1, 2, 3), 50, 100)
			}
		});
		byte[][] array5 = world.Blocks();
		t.Check("static/native-all-leds", array5 != null && array5.Length == 1 && array5[0][0] == 63 && array5[0][9] == 1 && array5[0][12] == 3 && array5[0][13] == 2 && array5[0][14] == 1);
		world.Clock.Advance(1100L);
		world.Backend.ResetCounters();
		aorusDramDevice.Apply(Frame(Gradient));
		t.Check("static/to-per-led-restores-full-parameters", world.Blocks().Length == 6 && world.Blocks()[0].Length == 32);
		world.Clock.Advance(1100L);
		world.Backend.ResetCounters();
		aorusDramDevice.Apply(Frame(new Rgb8(1, 2, 3)));
		t.Check("frame/short-input-clears-tail", world.Blocks().Length == 6 && world.Blocks().Skip(1).All((byte[] x) => x[12] == 0 && x[13] == 0 && x[14] == 0));
		world.Backend.ResetCounters();
		aorusDramDevice.Apply(new RgbOutput
		{
			Kind = RgbOutputKind.Hw,
			Hw = new RgbHwIntent[1]
			{
				new RgbHwIntent(HwMode.Rainbow, new Rgb8(1, 2, 3), 50, 100)
			}
		});
		t.Check("native/unsupported-mode-zero-traffic", world.Backend.CallCount == 0);
	}

	private static void Failures(RgbTest t)
	{
		World world = new World();
		AorusDramDevice aorusDramDevice = world.Detect();
		world.Backend.ResetCounters();
		world.Backend.FailAt[3] = TxResult.Nack;
		aorusDramDevice.Apply(Frame(Gradient));
		t.Check("failure/partial-never-reported-complete", world.Backend.CallCount == 3 && aorusDramDevice.TakeFrameOutcome() == RgbFrameOutcome.Partial);
		t.Check("failure/partial-does-not-advance-shadow", ((SmbusDeviceHandle)aorusDramDevice.Port).Health == DeviceHealthState.Active);
		world.Clock.Advance(6000L);
		world.Backend.ResetCounters();
		aorusDramDevice.Apply(Frame(Gradient));
		t.Check("failure/recovery-full-frame", world.Blocks().Length == 6 && world.Blocks()[0].Length == 32 && aorusDramDevice.TakeFrameOutcome() == RgbFrameOutcome.CompletedChanged);
		int callCount = world.Backend.CallCount;
		aorusDramDevice.Close();
		aorusDramDevice.Apply(Frame(Gradient.Reverse().ToArray()));
		t.Eq("close/no-writes", callCount, world.Backend.CallCount);
		World world2 = new World();
		AorusDramDevice aorusDramDevice2 = world2.Detect();
		world2.Backend.ResetCounters();
		world2.Hold.SetPolicy(RgbPolicy.HoldGame);
		aorusDramDevice2.Apply(Frame(Gradient));
		t.Check("hold/no-burst-zero-traffic", world2.Backend.CallCount == 0 && aorusDramDevice2.TakeFrameOutcome() == RgbFrameOutcome.Held);
		World world3 = new World();
		world3.Backend.FailAt[3] = TxResult.Nack;
		t.Check("identity/selector-failure-no-colour", world3.Detect() == null && world3.Blocks().Length == 0);
	}

	private static void SustainedFrames(RgbTest t)
	{
		World world = new World();
		AorusDramDevice aorusDramDevice = world.Detect();
		world.Backend.ResetCounters();
		bool flag = true;
		int frame;
		for (frame = 0; frame < 120; frame++)
		{
			Rgb8[] colours = Gradient.Select((Rgb8 c) => new Rgb8((byte)(c.R ^ frame), (byte)(c.G ^ frame), (byte)(c.B ^ frame))).ToArray();
			aorusDramDevice.Apply(Frame(colours));
			flag &= aorusDramDevice.TakeFrameOutcome() == RgbFrameOutcome.CompletedChanged;
			world.Clock.Advance(250L);
		}
		t.Check("governor/thirty-seconds-all-six-leds-at-declared-cap", flag && world.Backend.CallCount == 1440 && ((SmbusDeviceHandle)aorusDramDevice.Port).Health == DeviceHealthState.Active);
		world.Hold.SetPolicy(RgbPolicy.HoldGame);
		world.Backend.ResetCounters();
		SmbusDeviceHandle smbusDeviceHandle = (SmbusDeviceHandle)aorusDramDevice.Port;
		bool flag2 = smbusDeviceHandle.BeginBurst(20L);
		try
		{
			aorusDramDevice.Apply(Frame(Gradient));
		}
		finally
		{
			smbusDeviceHandle.EndBurst();
		}
		t.Check("hold/one-burst-keeps-complete-six-led-output", flag2 && world.Backend.CallCount == 12 && aorusDramDevice.TakeFrameOutcome() == RgbFrameOutcome.CompletedChanged);
		t.Check("hold/same-revision-does-not-open-second-burst", !smbusDeviceHandle.BeginBurst(20L));
		smbusDeviceHandle.EndBurst();
		World world2 = new World();
		AorusDramDevice aorusDramDevice2 = world2.Detect();
		aorusDramDevice2.Apply(Frame(Gradient));
		world2.Clock.Advance(1100L);
		world2.Backend.ResetCounters();
		world2.Backend.FailAt[2] = TxResult.Nack;
		Rgb8[] colours2 = Gradient.Reverse().ToArray();
		aorusDramDevice2.Apply(Frame(colours2));
		t.Check("failure/apply-command-failure-does-not-report-complete", world2.Backend.CallCount == 2 && aorusDramDevice2.TakeFrameOutcome() == RgbFrameOutcome.Failed && ((SmbusDeviceHandle)aorusDramDevice2.Port).Health == DeviceHealthState.Active);
		world2.Clock.Advance(6000L);
		world2.Backend.ResetCounters();
		aorusDramDevice2.Apply(Frame(colours2));
		t.Check("failure/apply-command-recovery-reinitializes-all-leds", world2.Blocks().Length == 6 && world2.Blocks()[0].Length == 32 && world2.Backend.CallCount == 12 && aorusDramDevice2.TakeFrameOutcome() == RgbFrameOutcome.CompletedChanged);
	}

	private static void Policies(RgbTest t)
	{
		AorusDramColourPolicy policy = AorusDramColourPolicy.Instance;
		t.Check("identity-policy/exact-selector-only", AorusDramIdentityPolicy.Instance.AllowsWrite(225, SmbusProtocol.ByteData, new byte[1] { 1 }) && !AorusDramIdentityPolicy.Instance.AllowsWrite(225, SmbusProtocol.ByteData, new byte[1] { 0 }) && !AorusDramIdentityPolicy.Instance.AllowsWrite(225, SmbusProtocol.ByteData, new byte[1] { 2 }) && !AorusDramIdentityPolicy.Instance.AllowsWrite(32, SmbusProtocol.BlockData, new byte[32]));
		t.Check("policy/positive-full-and-short", policy.AllowsWrite(32, SmbusProtocol.BlockData, AorusDramDevice.Packet(1, 2, Gradient[0], full: true).Ops[0].Data) && policy.AllowsWrite(32, SmbusProtocol.BlockData, AorusDramDevice.Packet(2, 2, Gradient[1], full: false).Ops[0].Data));
		t.Check("policy/no-other-register-writes", Enumerable.Range(0, 256).Where((int reg) =>
		{
			bool flag = ((reg == 32 || reg == 40) ? true : false);
			return !flag;
		}).All((int reg) => !policy.AllowsWrite((byte)reg, SmbusProtocol.ByteData, new byte[1] { 1 })));
		byte[] data = AorusDramDevice.Packet(1, 2, Gradient[0], full: true).Ops[0].Data;
		data[22] = 3;
		t.Check("policy/unknown-timing-byte-refused", !policy.AllowsWrite(32, SmbusProtocol.BlockData, data));
		t.Check("policy/no-read-or-word", !policy.AllowsRead(32) && !policy.AllowsWrite(40, SmbusProtocol.WordData, new byte[2] { 15, 0 }));
		t.Check("policy/half-update-refused", !policy.AllowsBatch(new SmbusOp[1] { SmbusOp.WriteByteData(40, 15) }));
	}

	private static void LiveCancellation(RgbTest t)
	{
		for (int at = 0; at <= 7; at++)
		{
			World world = new World();
			bool allowed = at != 0;
			world.RamAllowed = () => allowed;
			world.Backend.OnXfer = (int n) =>
			{
				if (n == at)
				{
					allowed = false;
				}
			};
			int num;
			if (at <= 2)
			{
				num = at;
			}
			else
			{
				num = ((at <= 5) ? 5 : 7);
			}
			t.Check("live-cancel/boundary-" + at, world.Detect() == null && world.Family.LastAbort == "held" && world.Backend.CallCount == num && !world.Bus.HasPermit(103));
			allowed = true;
			world.Backend.OnXfer = null;
			world.Clock.Advance(2000L);
			world.Backend.ResetCounters();
			t.Check("live-cancel/revalidate-" + at, world.Detect() != null && world.Backend.CallCount == 7);
		}
		World world2 = new World
		{
			RamAllowed = () =>
			{
				throw new InvalidOperationException("fixture");
			}
		};
		t.Check("live-cancel/callback-failure", world2.Detect() == null && world2.Backend.CallCount == 0 && world2.Family.LastAbort == "held");
		World world3 = new World();
		world3.Backend.FailAt[5] = TxResult.Aborted;
		t.Check("live-cancel/prior-incomplete-has-temporary-permit", world3.Detect() == null && world3.Bus.HasPermit(103));
		world3.Backend.ResetCounters();
		bool live = true;
		world3.RamAllowed = () => live;
		world3.Backend.OnXfer = (int n) =>
		{
			if (n == 3)
			{
				live = false;
			}
		};
		t.Check("live-cancel/reused-address-revokes-temporary-permit", world3.Detect() == null && world3.Family.LastAbort == "held" && !world3.Bus.HasPermit(103));
		live = true;
		world3.Backend.OnXfer = null;
		world3.Clock.Advance(2000L);
		world3.Backend.ResetCounters();
		t.Check("live-cancel/reused-address-revalidates", world3.Detect() != null);
		World world4 = new World();
		world4.Controller.Regs[236] = 9;
		live = true;
		world4.RamAllowed = () => live;
		world4.Backend.OnXfer = (int n) =>
		{
			if (n == 7)
			{
				live = false;
			}
		};
		t.Check("live-cancel/mismatch-with-revocation-is-incomplete", world4.Detect() == null && world4.Family.LastAbort == "held");
		live = true;
		world4.Backend.OnXfer = null;
		world4.Controller.Regs[236] = 8;
		world4.Clock.Advance(2000L);
		t.Check("live-cancel/mismatch-with-revocation-does-not-latch-rejection", world4.Detect() != null);
		World world5 = new World();
		live = true;
		world5.RamAllowed = () => live;
		world5.Backend.FailAt[1] = TxResult.Nack;
		world5.Backend.OnXfer = (int _) =>
		{
			live = false;
		};
		t.Check("live-cancel/nack-with-revocation-is-held", world5.Detect() == null && world5.Family.LastAbort == "held");
	}
}
