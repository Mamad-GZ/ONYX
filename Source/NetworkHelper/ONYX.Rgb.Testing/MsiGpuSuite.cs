using System;
using System.Collections.Generic;
using System.Linq;
using ONYX.Rgb.Drivers;

namespace ONYX.Rgb.Testing;

public sealed class MsiGpuSuite : IRgbSelftestSuite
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

		public readonly MsiGpuFamily Family = new MsiGpuFamily();

		public readonly RgbDriverContext Ctx;

		public readonly List<(long Ms, int Index, string Text)> Writes = new List<(long, int, string)>();

		public long Rev;

		public int WriteCalls => Enumerable.Count(Backend.Calls, ((GpuBusKey Key, byte Addr, GpuOpKind Kind, byte Reg, byte[] Data, int ReadLen) c) =>
		{
			GpuOpKind item = c.Kind;
			return (uint)(item - 4) <= 4u;
		});

		public World(GpuBusType type = GpuBusType.Nv)
		{
			Backend = new SimGpuI2cBackend(Trace, type);
			Hold.SetPolicy(RgbPolicy.Animate);
			Ctx = new RgbDriverContext
			{
				Clock = Clock,
				Host = ((type == GpuBusType.Amd) ? RgbHostKind.App : RgbHostKind.Helper),
				Hold = Hold
			};
			RgbLog.ResetLatchesForTest();
			RgbSelftestRunner.Capture.Clear();
			RgbSelftestRunner.Capture.Trace = Trace;
			MsiGpuFamily.ResetSessionForTest();
		}

		public GpuBusInfo Gpu(int index, string quad, bool chip = true, byte reg22 = 19)
		{
			GpuQuad.TryParse(quad, out var q);
			GpuBusInfo gpuBusInfo = Backend.AddBus(index, index + 1, q);
			if (chip)
			{
				Chip(gpuBusInfo, reg22);
			}
			return gpuBusInfo;
		}

		public void Chip(GpuBusInfo bus, byte reg22)
		{
			Backend.SetRegisters(bus.Key, 104)[34] = reg22;
			SimGpuResponder inner = Backend.Responders[(bus.Key, 104)];
			int idx = bus.Key.Index;
			Backend.Responders[(bus.Key, 104)] = delegate(in GpuOp op, Span<byte> into)
			{
				if (op.IsWrite)
				{
					Writes.Add((Clock.NowMs, idx, Render(in op)));
				}
				return inner(in op, into);
			};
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
			MsiGpuFacts msiGpuFacts = (MsiGpuFacts)found.Facts;
			string deviceId = ((bus.Key.Type == GpuBusType.Amd) ? "amd:" : "nv:") + found.Row.Quad.ToString().ToLowerInvariant() + ":" + bus.Key.Index + ":" + found.Row.Addr7.ToString("x2");
			found.Target = found.G.Bind(found.Ch, deviceId, msiGpuFacts.Caps, msiGpuFacts.Policy);
			found.Dev = Family.Bind(found.Target, found.Row, found.Facts, Ctx);
			return found;
		}

		public IRgbDevice Device(string quad, int index = 0)
		{
			return Discover(Gpu(index, quad, chip: true, 19)).Dev ?? throw new InvalidOperationException("test setup: " + quad + " not identified");
		}

		public List<IRgbDevice> DiscoverAll()
		{
			List<IRgbDevice> list = new List<IRgbDevice>();
			foreach (GpuBusInfo item in Backend.Enumerate())
			{
				Found found = Discover(item);
				if (found.Dev != null)
				{
					list.Add(found.Dev);
				}
			}
			return list;
		}

		public void Apply(IRgbDevice d, RgbOutput o)
		{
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

	private const string QV1 = "10DE:2206:1462:3892";

	private const string QV2 = "10DE:2684:1462:5103";

	private const string QGiga = "10DE:2C05:1458:4181";

	public string Name => "msi-gpu";

	public int Order => 42;

	public RgbHostKind Host => RgbHostKind.Helper;

	public void Run(RgbTest t)
	{
		MsiGpuFamily.ResetSessionForTest();
		try
		{
			Identification(t);
			Amd6800(t);
			AmdModels(t);
			SuprimWriteFailure(t);
			SuprimRgbOnly(t);
			TwoGpus(t);
			V1Vectors(t);
			V2Vectors(t);
			Spacing(t);
			Saves(t);
			Brightness(t);
			DenyLayer(t);
			IsolationAndHold(t);
			NeverSent(t);
		}
		finally
		{
			MsiGpuFamily.ResetSessionForTest();
		}
	}

	private static void Amd6800(RgbTest t)
	{
		World world = new World(GpuBusType.Amd);
		world.Gpu(0, "1002:73BF:1462:FFFF", chip: true, 19);
		Found found = world.Discover(world.Gpu(1, "1002:73BF:1462:3961", chip: true, 19));
		t.Check("amd6800/read-only-identity", found.Ok && found.Dev != null && world.WriteCalls == 0 && world.Backend.CallCount == 1 && world.Backend.Calls[0].Reg == 34);
		IRgbDevice dev = found.Dev;
		if (dev != null)
		{
			t.Check("amd6800/amd-class-bus-and-log", dev.Caps.Class == RgbClass.GpuAmd && dev.Caps.StreamMaxFps == 0 && dev.Bus == RgbBusKind.AdlI2c && dev.FieldLine.Contains("adl adapter 1 line 1") && !((MsiGpuFacts)found.Facts).V2);
			world.Apply(dev, world.Frame("#123456"));
			t.Eq("amd6800/static-wire-vector", "W 36=64 | W 22=13 | W 26=00 | W 30=12 | W 31=34 | W 32=56", world.W(0));
			t.Check("amd6800/only-matching-adapter-written", world.Writes.Count > 0 && world.Writes.All(((long Ms, int Index, string Text) x) => x.Index == 1) && world.Discover(world.Backend.Buses[0]).Dev == null);
			int writeCalls = world.WriteCalls;
			world.Apply(dev, world.Frame("#123456"));
			t.Check("amd6800/unchanged-no-writes", world.WriteCalls == writeCalls);
			t.Check("amd6800/unknown-and-v2-stay-disabled", !world.Family.Handles(found.Row with
			{
				Variant = "v2"
			}) && !GpuAllowlist.IsEnabled(found.Row.Quad with
			{
				SubDev = ushort.MaxValue
			}, GpuBusType.Amd, 104) && !world.Family.Handles(found.Row with
			{
				Quad = found.Row.Quad with
				{
					Ven = 4318
				}
			}));
			World world2 = new World(GpuBusType.Amd);
			GpuBusInfo bus = world2.Gpu(0, "1002:73BF:1462:3961", chip: false, 19);
			Found found2 = world2.Discover(bus);
			int callCount = world2.Backend.CallCount;
			Found found3 = world2.Discover(bus);
			t.Check("amd6800/nack-no-write-or-rescan-loop", !found2.Ok && found2.Facts is MsiGpuRejection { Reason: "msi_gpu_v1_read_nack" } && !found3.Ok && callCount == 1 && world2.Backend.CallCount == callCount && world2.WriteCalls == 0);
		}
	}

	private static void AmdModels(RgbTest t)
	{
		foreach (GpuAllowRow item in GpuAllowlist.Rows.Where((GpuAllowRow r) => r.Family == RgbFamily.MsiGpu && r.Bus == GpuBusType.Amd))
		{
			World world = new World(GpuBusType.Amd);
			Found found = world.Discover(world.Gpu(2, item.Quad.ToString(), chip: true, 19));
			bool flag = found.Ok && found.Dev != null && world.WriteCalls == 0;
			IRgbDevice dev = found.Dev;
			if (dev != null)
			{
				world.Apply(dev, world.Frame("#123456"));
				flag &= dev.Bus == RgbBusKind.AdlI2c && dev.Caps.Class == RgbClass.GpuAmd && dev.Caps.StreamMaxFps == 0 && world.W(0) == "W 36=64 | W 22=13 | W 26=00 | W 30=12 | W 31=34 | W 32=56" && world.Writes.All(((long Ms, int Index, string Text) x) => x.Index == 2) && MinGap(world.Writes) >= 5;
			}
			t.Check("amd-model/" + item.Quad, flag);
		}
	}

	private static void SuprimWriteFailure(RgbTest t)
	{
		World world = new World();
		GpuBusInfo bus = world.Gpu(0, "10DE:2206:1462:3897", chip: true, 19);
		Found found = world.Discover(bus);
		t.Check("suprim3080/identified", found.Ok && found.Dev != null && found.Target != null);
		if (found.Dev != null && found.Target != null)
		{
			world.Apply(found.Dev, world.Frame("#102030"));
			SimGpuResponder inner = world.Backend.Responders[(bus.Key, 104)];
			world.Backend.Responders[(bus.Key, 104)] = delegate(in GpuOp op, Span<byte> into)
			{
				return (op.Kind != GpuOpKind.WriteByteData || op.Reg != 49) ? inner(in op, into) : (-1);
			};
			world.Apply(found.Dev, world.Frame("#112233"));
			t.Check("suprim3080/write-error-register", RgbSelftestRunner.Capture.Lines.Any((string line) => line.Contains("status -1 WriteByteData 10DE:2206:1462:3897 0x68 reg=0x31 len=1 value=0x22")));
			t.Check("suprim3080/partial-frame-stops", world.Backend.Calls.Last().Reg == 49 && found.Target.Health == DeviceHealthState.Active);
			for (int num = 1; num < 8; num++)
			{
				world.Clock.Advance(5001L);
				world.Apply(found.Dev, world.Frame("#112233"));
			}
			t.Check("suprim3080/persistent-fault-disables", found.Target.Health == DeviceHealthState.Disabled);
			int callCount = world.Backend.CallCount;
			world.Clock.Advance(60000L);
			world.Apply(found.Dev, world.Frame("#445566"));
			t.Check("suprim3080/disabled-no-more-writes", world.Backend.CallCount == callCount);
		}
	}

	private static void SuprimRgbOnly(RgbTest t)
	{
		World world = new World();
		GpuBusInfo bus = world.Gpu(0, "10DE:2206:1462:3897", chip: true, 19);
		SimGpuResponder inner = world.Backend.Responders[(bus.Key, 104)];
		int startAttempts = 0;
		world.Backend.Responders[(bus.Key, 104)] = delegate(in GpuOp op, Span<byte> into)
		{
			if (op.Kind == GpuOpKind.WriteByteData && op.Reg == 38)
			{
				startAttempts++;
				return -1;
			}
			return inner(in op, into);
		};
		List<GpuOp> list = MsiGpuSeq.V1ColourFrame(C("#112233"));
		t.Check("suprim-rgb-only/legacy-start-nacks", world.Backend.Execute(bus.Key, 104, list[0], Span<byte>.Empty) == -1 && startAttempts == 1);
		Found found = world.Discover(bus);
		IRgbDevice rgbDevice = found.Dev ?? throw new InvalidOperationException("SUPRIM test device missing");
		int count = world.Writes.Count;
		world.Apply(rgbDevice, world.Frame("#102030"));
		t.Eq("suprim-rgb-only/static-full", "W 36=64 | W 22=13 | W 30=10 | W 31=20 | W 32=30", world.W(count));
		int count2 = world.Writes.Count;
		world.Apply(rgbDevice, world.Frame("#112233"));
		t.Eq("suprim-rgb-only/colour-change", "W 30=11 | W 31=22 | W 32=33", world.W(count2));
		count2 = world.Writes.Count;
		world.Apply(rgbDevice, world.Frame("#112233"));
		t.Eq("suprim-rgb-only/unchanged-no-writes", "", world.W(count2));
		count2 = world.Writes.Count;
		world.Apply(rgbDevice, world.Hw(HwMode.Breath, "#224466", 50, 60));
		t.Eq("suprim-rgb-only/breath-full", "W 36=3C | W 38=02 | W 22=04 | W 30=22 | W 31=44 | W 32=66", world.W(count2));
		count2 = world.Writes.Count;
		world.Apply(rgbDevice, world.Hw(HwMode.Breath, "#113355", 50, 60));
		t.Eq("suprim-rgb-only/breath-colour-change", "W 30=11 | W 31=33 | W 32=55", world.W(count2));
		count2 = world.Writes.Count;
		rgbDevice.Reinit(RgbReinitReason.Resume);
		world.Apply(rgbDevice, world.Frame("#112233"));
		t.Eq("suprim-rgb-only/resume-full", "W 36=64 | W 22=13 | W 30=11 | W 31=22 | W 32=33", world.W(count2));
		count2 = world.Writes.Count;
		world.Apply(rgbDevice, world.Off());
		t.Eq("suprim-rgb-only/off", "W 22=01", world.W(count2));
		t.Check("suprim-rgb-only/no-start-or-save", startAttempts == 1 && world.Writes.Skip(count).All(((long Ms, int Index, string Text) x) => !x.Text.StartsWith("W 26") && !x.Text.StartsWith("W 3F")) && rgbDevice.Port.Health == DeviceHealthState.Active);
		t.Check("suprim-rgb-only/spacing", MinGap(world.Writes.Skip(count)) >= 5);
		t.Check("suprim-rgb-only/field-marker", rgbDevice.FieldLine.Contains("colour=rgb-only"));
		world.Clock.Advance(1000L);
		int callCount = world.Backend.CallCount;
		t.Check("suprim-rgb-only/guard-refuses-start", found.Target.Execute(GpuOp.WriteByteData(38, 0)) == TxResult.NotPermitted && world.Backend.CallCount == callCount);
		string[] array = new string[5] { "10DE:2206:1462:3892", "10DE:2684:1462:5103", "10DE:2216:1462:3897", "10DE:2208:1462:3897", "10DE:220A:1462:3897" };
		foreach (string text in array)
		{
			World world2 = new World();
			Found found2 = world2.Discover(world2.Gpu(0, text, chip: true, 19));
			t.Check("suprim-rgb-only/scope-" + text, found2.Ok && ((MsiGpuFacts)found2.Facts).V1StartFlag);
		}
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
			GpuOpKind.WriteI2cBlock => "B " + reg.ToString("X2") + "=[" + RgbTest.ToHex(data) + "]", 
			_ => kind.ToString() + " " + reg.ToString("X2"), 
		};
	}

	private static string Ops(List<GpuOp> ops)
	{
		return string.Join(" | ", ops.Select((GpuOp o) => Render(in o)));
	}

	private static long MinGap(IEnumerable<(long Ms, int Index, string Text)> writes)
	{
		long num = long.MaxValue;
		foreach (IGrouping<int, (long, int, string)> item in from x in writes
			group x by x.Index)
		{
			List<(long, int, string)> list = item.ToList();
			for (int num2 = 1; num2 < list.Count; num2++)
			{
				num = Math.Min(num, list[num2].Item1 - list[num2 - 1].Item1);
			}
		}
		return num;
	}

	private static string ExpectedNack(string gen, string quad, int handle)
	{
		return "[RGB][msi-gpu] presence read failed (" + gen + " read NACK) on " + quad + " via nvapi handle " + handle + " port 1 addr 0x68; device disabled for this session";
	}

	private static void Identification(RgbTest t)
	{
		World world = new World();
		GpuBusInfo bus = world.Gpu(0, "10DE:2206:1462:3892", chip: true, 19);
		List<GpuAllowRow> list = GpuAllowlist.For(bus.Quad, GpuBusType.Nv).Where(world.Family.Handles).ToList();
		t.Check("tv1-row", list.Count == 1 && list[0].Variant == "v1" && list[0].Addr7 == 104, "rows=" + list.Count);
		Found found = world.Discover(bus);
		t.Check("tv1-identified", found.Ok && found.Dev != null && found.Facts is MsiGpuFacts { V2: false } msiGpuFacts && msiGpuFacts.Reg22 == 19);
		t.Eq("tv1-traffic", "R 22", world.Calls());
		t.Eq("tv1-no-writes", 0, world.WriteCalls);
		IRgbDevice dev = found.Dev;
		t.Check("tv1-caps", dev.Caps.Class == RgbClass.GpuNv && dev.Caps.StreamMaxFps == 2 && dev.Caps.HwModes == (RgbHwModes.Static | RgbHwModes.Breath | RgbHwModes.Cycle | RgbHwModes.Rainbow) && dev.Zones.Count == 1 && dev.Zones[0].Kind == RgbZoneKind.GpuZone && dev.Zones[0].LedCount == 1 && dev.Zones[0].Group == RgbGroup.Gpu, "caps=" + dev.Caps);
		t.Check("tv1-device-facts", dev.Family == RgbFamily.MsiGpu && dev.Bus == RgbBusKind.NvI2c && dev.Brand == "msi" && dev.Id == "nv:10de:2206:1462:3892:0:68" && dev.FieldLine.Contains("r22=13"), dev.Id + " / " + dev.FieldLine);
		t.Eq("tv1-v1-spacing", 5, found.Target.MinSpacingMs);
		World world2 = new World();
		Found found2 = world2.Discover(world2.Gpu(0, "10DE:2684:1462:5103", chip: true, 90));
		t.Check("tv2-identified", found2.Ok && found2.Row.Variant == "v2" && found2.Facts is MsiGpuFacts msiGpuFacts2 && msiGpuFacts2.V2);
		t.Eq("tv2-traffic", "R 22", world2.Calls());
		t.Check("tv2-caps", found2.Dev.Caps.StreamMaxFps == 0 && found2.Dev.Caps.Class == RgbClass.GpuNv, "caps=" + found2.Dev.Caps);
		t.Eq("tv2-v2-spacing", 20, found2.Target.MinSpacingMs);
		t.Check("tv2-value-not-interpreted", found2.Dev.FieldLine.Contains("ignored") && !found2.Dev.FieldLine.Contains("5A"), found2.Dev.FieldLine);
		World world3 = new World();
		GpuBusInfo bus2 = world3.Gpu(0, "10DE:2684:1462:5103", chip: false, 19);
		Found f = world3.Discover(bus2);
		string text = ExpectedNack("v2", "10DE:2684:1462:5103", 0);
		t.Check("tv2b-rejected", !f.Ok && f.Dev == null && f.Ch.State == DeviceHealthState.Rejected);
		t.Eq("tv2b-one-transaction", "R 22", world3.Calls());
		t.Eq("tv2b-no-writes", 0, world3.WriteCalls);
		t.Check("tv2b-reason", f.Facts is MsiGpuRejection msiGpuRejection && msiGpuRejection.Reason == "msi_gpu_v2_read_nack", "facts=" + f.Facts);
		t.Eq("tv2b-log-once", 1, RgbSelftestRunner.Capture.Count(text));
		t.Check("tv2b-log-exact", RgbSelftestRunner.Capture.Lines.Contains("rgb: " + text), string.Join(" || ", RgbSelftestRunner.Capture.Lines));
		bool flag = world3.Family.Identify(f.Ch, f.Row, world3.Ctx, out object _);
		t.Check("tv2b-no-retry-same-pass", !flag && world3.Backend.CallCount == 1 && RgbSelftestRunner.Capture.Count(text) == 1, "calls=" + world3.Backend.CallCount);
		GpuIdentityChannel gpuIdentityChannel = new GuardedGpuI2c(world3.Backend, bus2, world3.Hold, world3.Clock).ForCandidate(f.Row);
		bool flag2 = world3.Family.Identify(gpuIdentityChannel, f.Row, world3.Ctx, out object facts2);
		t.Check("tv2b-no-retry-rescan", !flag2 && world3.Backend.CallCount == 1 && RgbSelftestRunner.Capture.Count(text) == 1 && facts2 is MsiGpuRejection { Reason: "msi_gpu_v2_read_nack" } && gpuIdentityChannel.State == DeviceHealthState.Rejected, "calls=" + world3.Backend.CallCount);
		t.Throws<InvalidOperationException>("tv2b-bind-refused", () =>
		{
			f.G.Bind(f.Ch, "nv:x", MsiGpuFamily.CapsFor(v2: true), new MsiGpuWritePolicy(v2: true));
		});
		t.Check("tv2b-not-absent", world3.Family.Handles(f.Row) && GpuAllowlist.For(bus2.Quad, GpuBusType.Nv).Count > 0, "the card is listed, so the reason must not be absent/not_listed");
		World world4 = new World();
		GpuBusInfo bus3 = world4.Gpu(0, "10DE:1B06:1462:3603", chip: true, 19);
		Found found3 = world4.Discover(bus3);
		t.Check("tv3a-denied-zero-traffic", (object)found3.Row == null && world4.Backend.CallCount == 0, "calls=" + world4.Backend.CallCount);
		GpuAllowRow gpuAllowRow = new GpuAllowRow(bus3.Quad, GpuBusType.Nv, 104, RgbFamily.MsiGpu, "v1", "", 0, 0, "fake");
		t.Check("tv3a-denied-even-if-listed", !world4.Family.Handles(gpuAllowRow));
		ushort[] array = new ushort[4] { 49920, 13154, 13826, 13161 };
		for (int num = 0; num < array.Length; num++)
		{
			ushort subDev = array[num];
			GpuAllowRow row = gpuAllowRow with
			{
				Quad = new GpuQuad(4318, 7040, 5218, subDev)
			};
			t.Check("tv3a-denied-subsys-" + subDev.ToString("X4"), !world4.Family.Handles(row));
		}
		World w = new World();
		GpuBusInfo bus4 = w.Gpu(0, "10DE:2C05:1458:4181", chip: true, 19);
		IReadOnlyList<GpuAllowRow> readOnlyList = GpuAllowlist.For(bus4.Quad, GpuBusType.Nv);
		Found found4 = w.Discover(bus4);
		t.Check("tv3b-not-msi", readOnlyList.Count > 0 && readOnlyList.All((GpuAllowRow r) => !w.Family.Handles(r)) && (object)found4.Row == null && w.Backend.CallCount == 0, "rows=" + readOnlyList.Count);
		World world5 = new World(GpuBusType.Amd);
		GpuQuad.TryParse("10DE:2206:1462:3892", out var q);
		GpuBusInfo bus5 = world5.Backend.AddBus(0, 1, q);
		GpuAllowRow nvRow = GpuAllowlist.For(q, GpuBusType.Nv).First((GpuAllowRow r) => r.Family == RgbFamily.MsiGpu);
		GuardedGpuI2c g = new GuardedGpuI2c(world5.Backend, bus5, world5.Hold, world5.Clock);
		t.Throws<InvalidOperationException>("tv3c-row-bound-to-its-bus", () =>
		{
			g.ForCandidate(nvRow);
		});
		t.Check("tv3c-zero-traffic", GpuAllowlist.For(q, GpuBusType.Amd).Count == 0 && world5.Backend.CallCount == 0);
		GpuQuad.TryParse("1002:731F:1462:C811", out var q2);
		World world6 = new World(GpuBusType.Amd);
		GpuBusInfo bus6 = world6.Gpu(0, q2.ToString(), chip: true, 19);
		t.Check("tv3d-unknown-amd-no-traffic", world6.Discover(bus6).Dev == null && world6.Backend.CallCount == 0);
		GpuAllowRow fake = new GpuAllowRow(q2, GpuBusType.Amd, 104, RgbFamily.MsiGpu, "v1", "", 0, 0, "fake");
		GuardedGpuI2c guarded = new GuardedGpuI2c(world6.Backend, bus6, world6.Hold, world6.Clock);
		t.Throws<InvalidOperationException>("tv3d-forged-amd-row-refused", () =>
		{
			guarded.ForCandidate(fake);
		});
		World world7 = new World();
		Found found5 = world7.Discover(world7.Gpu(0, "10DE:2204:1462:3892", chip: true, 19));
		t.Check("tv3e-quad-rule", (object)found5.Row == null && world7.Backend.CallCount == 0);
		World world8 = new World();
		Found found6 = world8.Discover(world8.Gpu(0, "10DE:2206:1462:3892", chip: false, 19));
		string text2 = ExpectedNack("v1", "10DE:2206:1462:3892", 0);
		t.Check("tv3f-reason", !found6.Ok && found6.Facts is MsiGpuRejection msiGpuRejection3 && msiGpuRejection3.Reason == "msi_gpu_v1_read_nack");
		t.Check("tv3f-log-exact", RgbSelftestRunner.Capture.Count(text2) == 1 && RgbSelftestRunner.Capture.Lines.Contains("rgb: " + text2), string.Join(" || ", RgbSelftestRunner.Capture.Lines));
		t.Check("tv3f-no-writes", world8.Backend.CallCount == 1 && world8.WriteCalls == 0);
		World world9 = new World();
		world9.Hold.SetPolicy(RgbPolicy.HoldGame);
		Found found7 = world9.Discover(world9.Gpu(0, "10DE:2206:1462:3892", chip: true, 19));
		t.Check("identity-in-game", found7.Ok && world9.Backend.CallCount == 1);
	}

	private static void TwoGpus(RgbTest t)
	{
		World world = new World();
		world.Gpu(0, "10DE:2C05:1458:4181", chip: true, 19);
		world.Gpu(1, "10DE:2206:1462:3892", chip: true, 19);
		List<IRgbDevice> list = world.DiscoverAll();
		t.Check("tv3g-one-device-on-handle1", list.Count == 1 && list[0].Id == "nv:10de:2206:1462:3892:1:68", "devices=" + string.Join(",", list.Select((IRgbDevice d) => d.Id)));
		if (list.Count == 1)
		{
			world.Apply(list[0], world.Frame("#ff8000"));
		}
		t.Check("tv3g-traffic-handle1-only", world.Backend.CallCount > 1 && world.Backend.Calls.All(((GpuBusKey Key, byte Addr, GpuOpKind Kind, byte Reg, byte[] Data, int ReadLen) c) => c.Key.Index == 1), "calls=" + world.Backend.CallCount);
		t.Eq("tv3g-handle0-zero", 0, Enumerable.Count(world.Backend.Calls, ((GpuBusKey Key, byte Addr, GpuOpKind Kind, byte Reg, byte[] Data, int ReadLen) c) => c.Key.Index == 0));
		World world2 = new World();
		world2.Gpu(0, "10DE:2206:1462:3892", chip: true, 19);
		world2.Gpu(1, "10DE:2C05:1458:4181", chip: true, 19);
		List<IRgbDevice> list2 = world2.DiscoverAll();
		if (list2.Count == 1)
		{
			world2.Apply(list2[0], world2.Frame("#ff8000"));
		}
		t.Check("tv3g-swap", list2.Count == 1 && list2[0].Id == "nv:10de:2206:1462:3892:0:68" && world2.Backend.CallCount > 1 && world2.Backend.Calls.All(((GpuBusKey Key, byte Addr, GpuOpKind Kind, byte Reg, byte[] Data, int ReadLen) c) => c.Key.Index == 0), "devices=" + string.Join(",", list2.Select((IRgbDevice d) => d.Id)));
		World world3 = new World();
		world3.Gpu(0, "10DE:2206:1462:3892", chip: true, 19);
		world3.Gpu(1, "10DE:2206:1462:3892", chip: true, 19);
		List<IRgbDevice> list3 = world3.DiscoverAll();
		if (list3.Count == 2)
		{
			world3.Apply(list3[1], world3.Frame("#010203"));
		}
		t.Check("tv3g-identical-cards", list3.Count == 2 && list3[0].Id != list3[1].Id && world3.Writes.Count > 0 && world3.Writes.All(((long Ms, int Index, string Text) x) => x.Index == 1), "devices=" + list3.Count);
		World world4 = new World(GpuBusType.Amd);
		world4.Gpu(0, "1002:731F:1462:C810", chip: true, 19);
		world4.Gpu(1, "1002:73BF:1462:3951", chip: true, 19);
		List<IRgbDevice> list4 = world4.DiscoverAll();
		if (list4.Count == 2)
		{
			world4.Apply(list4[1], world4.Frame("#123456"));
		}
		t.Check("tv3g-adl-two-cards-isolated", list4.Count == 2 && world4.Writes.Count > 0 && world4.Writes.All(((long Ms, int Index, string Text) x) => x.Index == 1));
	}

	private static void V1Vectors(RgbTest t)
	{
		(HwMode, int, int, Rgb8) tuple = MsiGpuSeq.DecodeV1(8, 2, 100, new Rgb8(byte.MaxValue, 0, 0));
		t.Check("tv4-decode", tuple.Item1 == HwMode.Rainbow && tuple.Item2 == 50 && tuple.Item3 == 100 && tuple.Item4 == new Rgb8(byte.MaxValue, 0, 0), tuple.ToString());
		World world = new World();
		GpuBusInfo bus = world.Gpu(0, "10DE:2206:1462:3892", chip: true, 19);
		GpuIdentityChannel gpuIdentityChannel = new GuardedGpuI2c(world.Backend, bus, world.Hold, world.Clock).ForCandidate(GpuAllowlist.For(bus.Quad, GpuBusType.Nv).First(world.Family.Handles));
		Span<byte> readInto = stackalloc byte[1];
		TxResult txResult = gpuIdentityChannel.Execute(GpuOp.ReadByteData(56), readInto);
		t.Check("tv4-identity-refuses-state-reads", txResult == TxResult.NotPermitted && world.Backend.CallCount == 0, "r=" + txResult);
		World world2 = new World();
		IRgbDevice rgbDevice = world2.Device("10DE:2206:1462:3892");
		int count = world2.Writes.Count;
		world2.Apply(rgbDevice, world2.Frame("#0a141e"));
		t.Eq("tv7-static-full", "W 36=64 | W 22=13 | W 26=00 | W 30=0A | W 31=14 | W 32=1E", world2.W(count));
		count = world2.Writes.Count;
		int count2 = world2.Backend.Calls.Count;
		world2.Apply(rgbDevice, world2.Frame("#ff8000"));
		t.Eq("tv5-colour-frame", "W 26=00 | W 30=FF | W 31=80 | W 32=00", world2.W(count));
		(GpuBusKey, byte, GpuOpKind, byte, byte[], int) tuple2 = world2.Backend.Calls[count2 + 1];
		t.Check("tv5-op-shape", tuple2.Item2 == 104 && tuple2.Item3 == GpuOpKind.WriteByteData && tuple2.Item4 == 48 && tuple2.Item5.Length == 1 && tuple2.Item5[0] == byte.MaxValue, tuple2.Item3.ToString() + " " + tuple2.Item4.ToString("X2"));
		count = world2.Writes.Count;
		world2.Apply(rgbDevice, world2.Frame("#ff8000"));
		t.Eq("tv5-coalesce", "", world2.W(count));
		count = world2.Writes.Count;
		world2.Apply(rgbDevice, new RgbOutput
		{
			Kind = RgbOutputKind.Frame,
			Frame = new Rgb8[1] { C("#000080") },
			Streaming = true,
			Revision = ++world2.Rev
		});
		t.Eq("tv5-slow-stream-colour-only", "W 26=00 | W 30=00 | W 31=00 | W 32=80", world2.W(count));
		count = world2.Writes.Count;
		world2.Apply(rgbDevice, world2.Hw(HwMode.Breath, "#00a0ff", 50, 60));
		t.Eq("tv6-breath", "W 36=3C | W 38=02 | W 22=04 | W 26=00 | W 30=00 | W 31=A0 | W 32=FF", world2.W(count));
		count = world2.Writes.Count;
		world2.Apply(rgbDevice, world2.Hw(HwMode.Breath, "#112233", 50, 60));
		t.Eq("v1-breath-colour-only", "W 26=00 | W 30=11 | W 31=22 | W 32=33", world2.W(count));
		count = world2.Writes.Count;
		world2.Apply(rgbDevice, world2.Hw(HwMode.Rainbow, "#000000", 100, 100));
		t.Eq("v1-rainbow", "W 36=64 | W 38=01 | W 22=08", world2.W(count));
		count = world2.Writes.Count;
		world2.Apply(rgbDevice, world2.Hw(HwMode.Cycle, "#000000", 0, 100));
		t.Eq("v1-cycle-magic", "W 36=64 | W 38=04 | W 22=07", world2.W(count));
		count = world2.Writes.Count;
		world2.Apply(rgbDevice, world2.Off());
		t.Eq("tv8-off", "W 22=01", world2.W(count));
		count = world2.Writes.Count;
		world2.Apply(rgbDevice, world2.Frame("#ff8000"));
		t.Eq("v1-off-then-static-full", "W 36=64 | W 22=13 | W 26=00 | W 30=FF | W 31=80 | W 32=00", world2.W(count));
		count = world2.Writes.Count;
		rgbDevice.Reinit(RgbReinitReason.Resume);
		t.Eq("v1-reinit-sends-nothing", "", world2.W(count));
		world2.Apply(rgbDevice, world2.Frame("#ff8000"));
		t.Eq("v1-reinit-full-again", "W 36=64 | W 22=13 | W 26=00 | W 30=FF | W 31=80 | W 32=00", world2.W(count));
		t.Check("v1-min-gap-5ms", MinGap(world2.Writes) >= 5, "min gap " + MinGap(world2.Writes));
		World world3 = new World();
		IRgbDevice d = world3.Device("10DE:2206:1462:3892");
		int count3 = world3.Writes.Count;
		world3.Apply(d, world3.Hw(HwMode.Static, "#ff8000", 0, 50));
		t.Eq("v1-hw-static-software-bright", "W 36=64 | W 22=13 | W 26=00 | W 30=80 | W 31=40 | W 32=00", world3.W(count3));
	}

	private static void V2Vectors(RgbTest t)
	{
		World w = new World();
		IRgbDevice d = w.Device("10DE:2684:1462:5103");
		w.Apply(d, w.Frame("#00ff7f"));
		t.Eq("tv9-static-full", "W 2E=00 | W 22=1C | W 30=00 | W 31=FF | W 32=7F | W 36=64 | W 22=13", w.W(0));
		long[] values = w.Writes.Select(((long Ms, int Index, string Text) x) => x.Ms - w.Writes[0].Ms).ToArray();
		t.Eq("tv9-times", "0 20 40 60 80 100 120", string.Join(" ", values));
		t.Eq("tv9-builder", Ops(MsiGpuSeq.V2Set(19, 5, 0, null, C("#00ff7f"))), w.W(0));
		List<GpuOp> ops = MsiGpuSeq.V2Set(8, MsiGpuSeq.Level(80, v2: true), MsiGpuSeq.SpeedByte(100), 2, null);
		t.Eq("tv10-rainbow-left", "W 46=02 | W 2E=00 | W 22=1C | W 36=50 | W 38=01 | W 22=08", Ops(ops));
		World world = new World();
		IRgbDevice d2 = world.Device("10DE:2684:1462:5103");
		world.Apply(d2, world.Hw(HwMode.Rainbow, "#000000", 100, 80));
		t.Eq("tv10-device-rainbow-right", "W 46=00 | W 2E=00 | W 22=1C | W 36=50 | W 38=01 | W 22=08", world.W(0));
		List<GpuOp> list = MsiGpuSeq.V2Set(8, 5, 2, 1, null, C("#ff0000"), C("#00ff00"), C("#0000ff"));
		t.Eq("tv11-rainbow-custom", "W 46=01 | W 2E=00 | W 22=1C | B 27=[00 00 FF] | B 28=[00 FF 00] | B 29=[FF 00 00] | W 36=64 | W 38=02 | W 22=08", Ops(list));
		GpuOp gpuOp = list[3];
		t.Check("tv11-block-shape", gpuOp.Kind == GpuOpKind.WriteI2cBlock && gpuOp.Reg == 39 && gpuOp.Data.Length == 3, "no count byte, exactly 3 bytes");
		List<GpuOp> ops2 = MsiGpuSeq.V2Set(4, 5, 2, null, null, C("#ff0000"), C("#0000ff"));
		t.Eq("tv12-breath-two", "W 2E=00 | W 22=1C | B 27=[00 00 FF] | B 28=[FF 00 00] | W 36=64 | W 38=02 | W 22=04", Ops(ops2));
		World world2 = new World();
		IRgbDevice d3 = world2.Device("10DE:2684:1462:5103");
		world2.Apply(d3, world2.Hw(HwMode.Breath, "#ff0000", 50, 100));
		t.Eq("tv12-device-breath-same-colour", "W 2E=00 | W 22=1C | B 27=[00 00 FF] | B 28=[00 00 FF] | W 36=64 | W 38=02 | W 22=04", world2.W(0));
		List<GpuOp> ops3 = MsiGpuSeq.V2Set(19, MsiGpuSeq.Level(40, v2: true), 0, null, C("#00ff7f"));
		t.Eq("tv13-builder", "W 2E=00 | W 22=1C | W 30=00 | W 31=FF | W 32=7F | W 36=28 | W 22=13", Ops(ops3));
		World world3 = new World();
		IRgbDevice d4 = world3.Device("10DE:2684:1462:5103");
		world3.Apply(d4, world3.Frame("#00ff7f"));
		int count = world3.Writes.Count;
		world3.Apply(d4, world3.Hw(HwMode.Static, "#00ff7f", 0, 40));
		t.Eq("tv13-device-software-bright", "W 22=13 | W 30=00 | W 31=66 | W 32=33", world3.W(count));
		t.Eq("tv14-builder", "W 2E=00 | W 22=1C | W 22=01", Ops(MsiGpuSeq.V2Set(1, 0, 0, null, null)));
		World world4 = new World();
		IRgbDevice d5 = world4.Device("10DE:2684:1462:5103");
		world4.Apply(d5, world4.Frame("#00ff7f"));
		int count2 = world4.Writes.Count;
		world4.Apply(d5, world4.Off());
		t.Eq("tv14-device-off", "W 2E=00 | W 22=1C | W 22=01", world4.W(count2));
		count2 = world4.Writes.Count;
		world4.Apply(d5, world4.Off());
		t.Eq("tv14-off-coalesce", "", world4.W(count2));
		count2 = world4.Writes.Count;
		world4.Apply(d5, world4.Hw(HwMode.Cycle, "#000000", 50, 100));
		t.Eq("v2-cycle-magic", "W 2E=00 | W 22=1C | W 46=00 | W 36=64 | W 38=02 | W 22=07", world4.W(count2));
		count2 = world4.Writes.Count;
		world4.Apply(d5, world4.Frame("#123456"));
		t.Eq("v2-mode-change-full", "W 2E=00 | W 22=1C | W 30=12 | W 31=34 | W 32=56 | W 36=64 | W 22=13", world4.W(count2));
	}

	private static void Spacing(RgbTest t)
	{
		World world = new World();
		IRgbDevice rgbDevice = world.Device("10DE:2684:1462:5103");
		world.Apply(rgbDevice, world.Frame("#00ff7f"));
		long item = world.Writes[0].Ms;
		int count = world.Writes.Count;
		world.Apply(rgbDevice, world.Frame("#123456"));
		t.Eq("tv15-light-frame", "W 22=13 | W 30=12 | W 31=34 | W 32=56", world.W(count));
		long lightStart = world.Writes[count].Ms;
		t.Check("tv15-frame-slot-500ms", lightStart - item >= 500, "gap " + (lightStart - item));
		string actual = string.Join(" ", from x in world.Writes.Skip(count)
			select x.Ms - lightStart);
		t.Eq("tv15-times", "0 20 40 60", actual);
		int count2 = world.Writes.Count;
		world.Apply(rgbDevice, world.Frame("#654321"));
		t.Check("tv15-next-slot", world.Writes.Count == count2 + 4 && world.Writes[count2].Ms - lightStart >= 500, "gap " + ((world.Writes.Count > count2) ? (world.Writes[count2].Ms - lightStart) : (-1)));
		t.Check("tv15-no-gap-under-20", MinGap(world.Writes) >= 20, "min gap " + MinGap(world.Writes));
		List<(long, int, string)> writes = new List<(long, int, string)>
		{
			(0L, 0, "W 22=13"),
			(19L, 0, "W 30=00")
		};
		t.Check("tv15-gap-checker-positive-control", MinGap(writes) < 20);
		GpuI2cTarget gpuI2cTarget = (GpuI2cTarget)rgbDevice.Port;
		world.Clock.Advance(1000L);
		TxResult txResult = gpuI2cTarget.Execute(GpuOp.WriteByteData(48, 0));
		int callCount = world.Backend.CallCount;
		TxResult txResult2 = gpuI2cTarget.Execute(GpuOp.WriteByteData(49, 0));
		int callCount2 = world.Backend.CallCount;
		world.Clock.Advance(20L);
		TxResult txResult3 = gpuI2cTarget.Execute(GpuOp.WriteByteData(49, 0));
		t.Check("tv15-port-enforces-20ms", txResult == TxResult.Ok && txResult2 == TxResult.RateLimited && callCount2 == callCount && txResult3 == TxResult.Ok, txResult.ToString() + "/" + txResult2.ToString() + "/" + txResult3);
	}

	private static void Saves(RgbTest t)
	{
		(string, byte, string)[] array = new (string, byte, string)[2]
		{
			("10DE:2206:1462:3892", 1, "v1"),
			("10DE:2684:1462:5103", 0, "v2")
		};
		for (int i = 0; i < array.Length; i++)
		{
			(string, byte, string) tuple = array[i];
			string item = tuple.Item1;
			byte item2 = tuple.Item2;
			string item3 = tuple.Item3;
			World world = new World();
			GpuI2cTarget? target = world.Discover(world.Gpu(0, item, chip: true, 19)).Target;
			GpuOp op = GpuOp.WriteByteData(63, item2);
			int callCount = world.Backend.CallCount;
			TxResult txResult = target.Execute(in op);
			t.Check("tv16-" + item3 + "-ordinary-refused", txResult == TxResult.NotPermitted && world.Backend.CallCount == callCount, "r=" + txResult);
			t.Check(ok: target.SaveWrite(new UserSaveToken("nv:someone-else"), in op) == TxResult.NotPermitted && world.Backend.CallCount == callCount, row: "tv16-" + item3 + "-foreign-token-refused");
			UserSaveToken token = new UserSaveToken(target.DeviceId);
			TxResult txResult2 = target.SaveWrite(token, in op);
			t.Check("tv16-" + item3 + "-explicit-once", txResult2 == TxResult.Ok && world.Backend.CallCount == callCount + 1 && world.W(0) == "W 3F=" + item2.ToString("X2"), "r=" + txResult2.ToString() + " " + world.W(0));
			world.Clock.Advance(5000L);
			TxResult txResult3 = target.SaveWrite(token, in op);
			t.Check("tv16-" + item3 + "-second-within-60s-dropped", txResult3 == TxResult.RateLimited && world.Backend.CallCount == callCount + 1, "r=" + txResult3);
			world.Clock.Advance(61000L);
			TxResult txResult4 = target.SaveWrite(token, in op);
			t.Check("tv16-" + item3 + "-allowed-after-60s", txResult4 == TxResult.Ok, "r=" + txResult4);
			TxResult txResult5 = target.SaveWrite(token, GpuOp.WriteByteData(34, 19));
			t.Check("tv16-" + item3 + "-savewrite-only-saves", txResult5 == TxResult.NotPermitted, "r=" + txResult5);
		}
	}

	private static void Brightness(RgbTest t)
	{
		int[] source = new int[6] { 0, 10, 20, 50, 70, 100 };
		t.Eq("tv17-v1-table", "00 14 14 3C 50 64", string.Join(" ", source.Select((int p) => ((byte)(MsiGpuSeq.Level(p, v2: false) * 20)).ToString("X2"))));
		t.Eq("tv17-v2-table", "off 14 14 3C 50 64", string.Join(" ", source.Select((int p) =>
		{
			int num = MsiGpuSeq.Level(p, v2: true);
			return (num != 0) ? ((byte)(num * 20)).ToString("X2") : "off";
		})));
		t.Check("tv17-not-bankers", MsiGpuSeq.Level(10, v2: false) == 1 && MsiGpuSeq.Level(50, v2: false) == 3 && MsiGpuSeq.Level(30, v2: false) == 2 && MsiGpuSeq.Level(90, v2: false) == 5);
		t.Check("tv17-v2-low-clamps-to-1", MsiGpuSeq.Level(1, v2: true) == 1 && MsiGpuSeq.Level(5, v2: true) == 1);
		World world = new World();
		IRgbDevice d = world.Device("10DE:2684:1462:5103");
		world.Apply(d, world.Hw(HwMode.Rainbow, "#000000", 50, 0));
		t.Eq("tv17-v2-zero-is-off", "W 2E=00 | W 22=1C | W 22=01", world.W(0));
		World world2 = new World();
		IRgbDevice d2 = world2.Device("10DE:2206:1462:3892");
		world2.Apply(d2, world2.Hw(HwMode.Rainbow, "#000000", 50, 0));
		t.Eq("tv17-v1-zero-is-level0", "W 36=00 | W 38=02 | W 22=08", world2.W(0));
		t.Eq("speed-map", "04 04 02 02 01 01", string.Join(" ", new int[6] { 0, 33, 34, 66, 67, 100 }.Select((int s) => MsiGpuSeq.SpeedByte(s).ToString("X2"))));
	}

	private static void DenyLayer(RgbTest t)
	{
		t.Check("tv18-0x68-not-denied", !GpuDenylist.Denies(104));
		List<byte> list = new List<byte> { 54, 55 };
		for (int i = 80; i <= 87; i++)
		{
			list.Add((byte)i);
		}
		for (int j = 24; j <= 31; j++)
		{
			list.Add((byte)j);
		}
		t.Check("tv18-invariant1-addresses-denied", list.All(GpuDenylist.Denies));
		World world = new World();
		IRgbDevice d = world.Device("10DE:2206:1462:3892");
		world.Apply(d, world.Hw(HwMode.Rainbow, "#000000", 50, 100));
		t.Check("tv18-reg36-passes", world.Backend.Calls.Any(((GpuBusKey Key, byte Addr, GpuOpKind Kind, byte Reg, byte[] Data, int ReadLen) c) => c.Addr == 104 && c.Kind == GpuOpKind.WriteByteData && c.Reg == 54 && c.Data[0] == 100));
		int callCount = world.Backend.CallCount;
		int num = world.Backend.Execute(world.Backend.Buses[0].Key, 54, GpuOp.WriteByteData(54, 100), Span<byte>.Empty);
		t.Check("tv18-backend-denies-0x36", num != 0 && world.Backend.DeniedCount == 1 && world.Backend.CallCount == callCount, "status " + num);
		GuardedGpuI2c g = new GuardedGpuI2c(world.Backend, world.Backend.Buses[0], world.Hold, world.Clock);
		GpuAllowRow fake = new GpuAllowRow(world.Backend.Buses[0].Quad, GpuBusType.Nv, 54, RgbFamily.MsiGpu, "v1", "", 0, 0, "fake");
		t.Throws<InvalidOperationException>("tv18-guard-no-row-at-0x36", () =>
		{
			g.ForCandidate(fake);
		});
		t.Check("tv18-family-fixed-address", !new MsiGpuFamily().Handles(fake));
	}

	private static void IsolationAndHold(RgbTest t)
	{
		World world = new World();
		IRgbDevice rgbDevice = world.Device("10DE:2684:1462:5103");
		IRgbDevice rgbDevice2 = world.Device("10DE:2206:1462:3892", 1);
		int callCount = world.Backend.CallCount;
		world.Backend.StatusAt[callCount + 3] = -1;
		world.Apply(rgbDevice, world.Frame("#00ff7f"));
		t.Eq("inv4-sequence-cut", "W 2E=00 | W 22=1C | W 30=00", world.Calls(callCount));
		t.Check("inv4-transient-not-disabled", rgbDevice.Port.Health == DeviceHealthState.Active && RgbSelftestRunner.Capture.Count("disabled " + rgbDevice.Id) == 0);
		bool ok = false;
		for (int i = 2; i <= 8; i++)
		{
			world.Clock.Advance(5001L);
			world.Backend.StatusAt[world.Backend.CallCount + 1] = -1;
			world.Apply(rgbDevice, world.Frame("#00ff7f"));
			if (i == 7)
			{
				ok = rgbDevice.Port.Health == DeviceHealthState.Active;
			}
		}
		t.Check("inv4-alive-until-eighth", ok);
		t.Eq("inv4-disabled", DeviceHealthState.Disabled, rgbDevice.Port.Health);
		t.Eq("inv4-log-once", 1, RgbSelftestRunner.Capture.Count("disabled " + rgbDevice.Id));
		int callCount2 = world.Backend.CallCount;
		world.Apply(rgbDevice, world.Frame("#ff0000"));
		world.Apply(rgbDevice, world.Off());
		t.Check("inv4-no-retry", world.Backend.CallCount == callCount2 && RgbSelftestRunner.Capture.Count("disabled " + rgbDevice.Id) == 1, "calls " + (world.Backend.CallCount - callCount2));
		int count = world.Writes.Count;
		world.Apply(rgbDevice2, world.Frame("#ff0000"));
		t.Check("inv4-other-device-unaffected", world.Writes.Count == count + 6 && rgbDevice2.Port.Health == DeviceHealthState.Active, "writes " + (world.Writes.Count - count));
		World world2 = new World();
		IRgbDevice rgbDevice3 = world2.Device("10DE:2206:1462:3892");
		world2.Hold.SetPolicy(RgbPolicy.HoldGame);
		RgbOutput rgbOutput = world2.Frame("#00ff00");
		bool flag = rgbDevice3.Port.BeginBurst(rgbOutput.Revision);
		rgbDevice3.Apply(rgbOutput);
		rgbDevice3.Port.EndBurst();
		int count2 = world2.Writes.Count;
		t.Check("inv5-one-burst", flag && count2 == 6, "writes " + count2);
		t.Check("inv5-same-revision-no-second-burst", !rgbDevice3.Port.BeginBurst(rgbOutput.Revision));
		int callCount3 = world2.Backend.CallCount;
		rgbDevice3.Apply(world2.Frame("#0000ff"));
		t.Check("inv5-held-zero-traffic", world2.Backend.CallCount == callCount3 && rgbDevice3.Port.Health == DeviceHealthState.Active);
		RgbOutput o = world2.Frame("#0000ff");
		int count3 = world2.Writes.Count;
		world2.Apply(rgbDevice3, o);
		t.Eq("inv5-after-held-full-sequence", "W 36=64 | W 22=13 | W 26=00 | W 30=00 | W 31=00 | W 32=FF", world2.W(count3));
	}

	private static void NeverSent(RgbTest t)
	{
		string[] array = new string[2] { "10DE:2206:1462:3892", "10DE:2684:1462:5103" };
		foreach (string text in array)
		{
			bool flag = text == "10DE:2684:1462:5103";
			string text2 = (flag ? "v2" : "v1");
			World world = new World();
			IRgbDevice rgbDevice = world.Device(text);
			List<RgbOutput> list = new List<RgbOutput>
			{
				world.Off(),
				world.Frame("#ffffff"),
				world.Frame("#000000"),
				world.Off()
			};
			HwMode[] array2 = new HwMode[5]
			{
				HwMode.Static,
				HwMode.Breath,
				HwMode.Rainbow,
				HwMode.Cycle,
				HwMode.Off
			};
			foreach (HwMode m in array2)
			{
				int[] array3 = new int[8] { 0, 1, 10, 49, 50, 51, 99, 100 };
				foreach (int bright in array3)
				{
					int[] array4 = new int[3] { 0, 50, 100 };
					foreach (int speed in array4)
					{
						list.Add(world.Hw(m, "#7f3f1f", speed, bright));
					}
				}
			}
			foreach (RgbOutput item in list)
			{
				world.Apply(rgbDevice, item);
			}
			List<string> list2 = world.Writes.Select(((long Ms, int Index, string Text) x) => x.Text).ToList();
			t.Check("never-" + text2 + "-save", list2.All((string x) => !x.StartsWith("W 3F", StringComparison.Ordinal)) && list2.Count > 50, "writes " + list2.Count);
			t.Check("never-" + text2 + "-2d-or-speed0", list2.All((string x) => !x.StartsWith("W 2D", StringComparison.Ordinal) && x != "W 38=00"));
			IOrderedEnumerable<string> orderedEnumerable = from x in (from x in list2
					where x.StartsWith("W 22=", StringComparison.Ordinal)
					select x.Substring(5)).Distinct()
				orderby x
				select x;
			string[] array5 = ((!flag) ? new string[5] { "01", "04", "07", "08", "13" } : new string[6] { "01", "04", "07", "08", "13", "1C" });
			t.Check("never-" + text2 + "-unused-mode-ids", orderedEnumerable.All(array5.Contains), "modes " + string.Join(",", orderedEnumerable));
			if (flag)
			{
				t.Check("never-v2-v1-registers", list2.All((string x) => !x.StartsWith("W 26", StringComparison.Ordinal) && !x.StartsWith("W 27", StringComparison.Ordinal) && !x.StartsWith("W 28", StringComparison.Ordinal) && !x.StartsWith("W 29", StringComparison.Ordinal)));
				t.Check("never-v2-gap-under-20", MinGap(world.Writes) >= 20, "min gap " + MinGap(world.Writes));
			}
			else
			{
				t.Check("never-v1-v2-registers", list2.All((string x) => !x.StartsWith("W 2E", StringComparison.Ordinal) && !x.StartsWith("W 46", StringComparison.Ordinal) && !x.StartsWith("B ", StringComparison.Ordinal)));
			}
			t.Check("never-" + text2 + "-healthy", rgbDevice.Port.Health == DeviceHealthState.Active && RgbSelftestRunner.Capture.Count("msi-gpu " + rgbDevice.Id) == 0, string.Join(" || ", RgbSelftestRunner.Capture.Lines));
		}
	}
}
