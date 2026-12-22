using System;
using System.Collections.Generic;
using System.Linq;
using ONYX.Rgb.Drivers;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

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

		public int WriteCalls => Backend.Calls.Count(((GpuBusKey Key, byte Addr, GpuOpKind Kind, byte Reg, byte[] Data, int ReadLen) c) => (uint)(c.Kind - 4) <= 4u);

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
			string deviceId = ((bus.Key.Type == GpuBusType.Amd) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EQ() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eq()) + found.Row.Quad.ToString().ToLowerInvariant() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CU() + bus.Key.Index + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CU() + found.Row.Addr7.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ER());
			found.Target = found.G.Bind(found.Ch, deviceId, msiGpuFacts.Caps, msiGpuFacts.Policy);
			found.Dev = Family.Bind(found.Target, found.Row, found.Facts, Ctx);
			return found;
		}

		public IRgbDevice Device(string quad, int index = 0)
		{
			return Discover(Gpu(index, quad, chip: true, 19)).Dev ?? throw new InvalidOperationException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ggE() + quad + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EWV());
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
			RgbOutput rgbOutput = new RgbOutput()
			{
				Kind = RgbOutputKind.Frame,
				Frame = new Rgb8[1] { C(hex) },
				Revision = ++Rev
			};
			return rgbOutput;
		}

		public RgbOutput Hw(HwMode m, string hex, int speed, int bright)
		{
			RgbOutput rgbOutput = new RgbOutput()
			{
				Kind = RgbOutputKind.Hw,
				Hw = new RgbHwIntent[1]
			{
				new RgbHwIntent(m, C(hex), speed, bright)
			},
				Revision = ++Rev
			};
			return rgbOutput;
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
			return string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qg(), from x in Writes.Skip(@from)
				select x.Text);
		}

		public string Calls(int from = 0)
		{
			return string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qg(), from c in Backend.Calls.Skip(@from)
				select RenderCall(c.Kind, c.Reg, c.Data));
		}
	}

	private const string QV1 = "10DE:2206:1462:3892";

	private const string QV2 = "10DE:2684:1462:5103";

	private const string QGiga = "10DE:2C05:1458:4181";

	public string Name => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.For();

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
		world.Gpu(0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FoS(), chip: true, 19);
		Found found = world.Discover(world.Gpu(1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fos(), chip: true, 19));
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FoT(), found.Ok && found.Dev != null && world.WriteCalls == 0 && world.Backend.CallCount == 1 && world.Backend.Calls[0].Reg == 34, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		IRgbDevice dev = found.Dev;
		if (dev != null)
		{
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fot(), dev.Caps.Class == RgbClass.GpuAmd && dev.Caps.StreamMaxFps == 0 && dev.Bus == RgbBusKind.AdlI2c && dev.FieldLine.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FoU()) && !((MsiGpuFacts)found.Facts).V2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			world.Apply(dev, world.Frame(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bDa()));
			t.Eq(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fou(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FoV(), world.W(0));
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fov(), world.Writes.Count > 0 && world.Writes.All(((long Ms, int Index, string Text) x) => x.Index == 1) && world.Discover(world.Backend.Buses[0]).Dev == null, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			int writeCalls = world.WriteCalls;
			world.Apply(dev, world.Frame(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bDa()));
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FoW(), world.WriteCalls == writeCalls, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fow(), !world.Family.Handles(found.Row with
			{
				Variant = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eb()
			}) && !GpuAllowlist.IsEnabled(found.Row.Quad with
			{
				SubDev = ushort.MaxValue
			}, GpuBusType.Amd, 104) && !world.Family.Handles(found.Row with
			{
				Quad = found.Row.Quad with
				{
					Ven = 4318
				}
			}), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			World world2 = new World(GpuBusType.Amd);
			GpuBusInfo bus = world2.Gpu(0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fos(), chip: false, 19);
			Found found2 = world2.Discover(bus);
			int callCount = world2.Backend.CallCount;
			Found found3 = world2.Discover(bus);
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FoX(), !found2.Ok && found2.Facts is MsiGpuRejection msiGpuRejection && msiGpuRejection.Reason == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fox() && !found3.Ok && callCount == 1 && world2.Backend.CallCount == callCount && world2.WriteCalls == 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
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
				world.Apply(dev, world.Frame(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bDa()));
				flag &= dev.Bus == RgbBusKind.AdlI2c && dev.Caps.Class == RgbClass.GpuAmd && dev.Caps.StreamMaxFps == 0 && world.W(0) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FoV() && world.Writes.All(((long Ms, int Index, string Text) x) => x.Index == 2) && MinGap(world.Writes) >= 5;
			}
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FoY() + item.Quad, flag, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		}
	}

	private static void SuprimWriteFailure(RgbTest t)
	{
		World world = new World();
		GpuBusInfo bus = world.Gpu(0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Foy(), chip: true, 19);
		Found found = world.Discover(bus);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FoZ(), found.Ok && found.Dev != null && found.Target != null, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		if (found.Dev != null && found.Target != null)
		{
			world.Apply(found.Dev, world.Frame(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Foz()));
			SimGpuResponder inner = world.Backend.Responders[(bus.Key, 104)];
			world.Backend.Responders[(bus.Key, 104)] = delegate(in GpuOp op, Span<byte> into)
			{
				return (op.Kind == GpuOpKind.WriteByteData && op.Reg == 49) ? (-1) : inner(in op, into);
			};
			world.Apply(found.Dev, world.Frame(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FPA()));
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FPa(), RgbSelftestRunner.Capture.Lines.Any((string line) => line.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gge())), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FPB(), world.Backend.Calls.Last().Reg == 49 && found.Target.Health == DeviceHealthState.Active, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			for (int i = 1; i < 8; i++)
			{
				world.Clock.Advance(5001L);
				world.Apply(found.Dev, world.Frame(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FPA()));
			}
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FPb(), found.Target.Health == DeviceHealthState.Disabled, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			int callCount = world.Backend.CallCount;
			world.Clock.Advance(60000L);
			world.Apply(found.Dev, world.Frame(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FPC()));
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FPc(), world.Backend.CallCount == callCount, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		}
	}

	private static void SuprimRgbOnly(RgbTest t)
	{
		World world = new World();
		GpuBusInfo bus = world.Gpu(0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Foy(), chip: true, 19);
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
		List<GpuOp> list = MsiGpuSeq.V1ColourFrame(C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FPA()));
		string row = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FPD();
		SimGpuI2cBackend backend = world.Backend;
		GpuBusKey key = bus.Key;
		GpuOp op2 = list[0];
		t.Check(row, backend.Execute(key, 104, in op2, Span<byte>.Empty) == -1 && startAttempts == 1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		Found found = world.Discover(bus);
		IRgbDevice rgbDevice = found.Dev ?? throw new InvalidOperationException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FPd());
		int count = world.Writes.Count;
		world.Apply(rgbDevice, world.Frame(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Foz()));
		t.Eq(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FPE(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FPe(), world.W(count));
		int count2 = world.Writes.Count;
		world.Apply(rgbDevice, world.Frame(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FPA()));
		t.Eq(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FPF(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FPf(), world.W(count2));
		count2 = world.Writes.Count;
		world.Apply(rgbDevice, world.Frame(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FPA()));
		t.Eq(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FPG(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), world.W(count2));
		count2 = world.Writes.Count;
		world.Apply(rgbDevice, world.Hw(HwMode.Breath, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FPg(), 50, 60));
		t.Eq(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FPH(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FPh(), world.W(count2));
		count2 = world.Writes.Count;
		world.Apply(rgbDevice, world.Hw(HwMode.Breath, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FPI(), 50, 60));
		t.Eq(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FPi(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FPJ(), world.W(count2));
		count2 = world.Writes.Count;
		rgbDevice.Reinit(RgbReinitReason.Resume);
		world.Apply(rgbDevice, world.Frame(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FPA()));
		t.Eq(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FPj(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FPK(), world.W(count2));
		count2 = world.Writes.Count;
		world.Apply(rgbDevice, world.Off());
		t.Eq(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FPk(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FPL(), world.W(count2));
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FPl(), startAttempts == 1 && world.Writes.Skip(count).All(((long Ms, int Index, string Text) x) => !x.Text.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ggF()) && !x.Text.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ggf())) && rgbDevice.Port.Health == DeviceHealthState.Active, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FPM(), MinGap(world.Writes.Skip(count)) >= 5, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FPm(), rgbDevice.FieldLine.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FPN()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		world.Clock.Advance(1000L);
		int callCount = world.Backend.CallCount;
		string row2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FPn();
		GpuI2cTarget? target = found.Target;
		op2 = GpuOp.WriteByteData(38, 0);
		t.Check(row2, target.Execute(in op2) == TxResult.NotPermitted && world.Backend.CallCount == callCount, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		string[] array = new string[5]
		{
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FPO(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FPo(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FPP(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FPp(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FPQ()
		};
		foreach (string text in array)
		{
			World world2 = new World();
			Found found2 = world2.Discover(world2.Gpu(0, text, chip: true, 19));
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FPq() + text, found2.Ok && ((MsiGpuFacts)found2.Facts).V1StartFlag, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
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
			GpuOpKind.ReadByteData => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FPR() + reg.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dt()), 
			GpuOpKind.WriteByteData => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FPr() + reg.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dt()) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cz() + ((data.Length != 0) ? data[0].ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dt()) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FPS()), 
			GpuOpKind.WriteI2cBlock => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FPs() + reg.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dt()) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FPT() + RgbTest.ToHex(data) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cY(), 
			_ => kind.ToString() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET() + reg.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dt()), 
		};
	}

	private static string Ops(List<GpuOp> ops)
	{
		return string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qg(), ops.Select((GpuOp o) => Render(in o)));
	}

	private static long MinGap(IEnumerable<(long Ms, int Index, string Text)> writes)
	{
		long num = long.MaxValue;
		foreach (IGrouping<int, (long, int, string)> item in from x in writes
			group x by x.Index)
		{
			List<(long, int, string)> list = item.ToList();
			for (int i = 1; i < list.Count; i++)
			{
				num = Math.Min(num, list[i].Item1 - list[i - 1].Item1);
			}
		}
		return num;
	}

	private static string ExpectedNack(string gen, string quad, int handle)
	{
		return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FPt() + gen + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FPU() + quad + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FPu() + handle + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FPV();
	}

	private static void Identification(RgbTest t)
	{
		World world = new World();
		GpuBusInfo bus = world.Gpu(0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FPO(), chip: true, 19);
		List<GpuAllowRow> list = GpuAllowlist.For(bus.Quad, GpuBusType.Nv).Where(world.Family.Handles).ToList();
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FPv(), list.Count == 1 && list[0].Variant == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EB() && list[0].Addr7 == 104, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CXr() + list.Count);
		Found found = world.Discover(bus);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FPW(), found.Ok && found.Dev != null && found.Facts is MsiGpuFacts { V2: false } msiGpuFacts && msiGpuFacts.Reg22 == 19, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Eq(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FPw(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FPX(), world.Calls());
		t.Eq(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FPx(), 0, world.WriteCalls);
		IRgbDevice dev = found.Dev;
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FPY(), dev.Caps.Class == RgbClass.GpuNv && dev.Caps.StreamMaxFps == 2 && dev.Caps.HwModes == (RgbHwModes.Static | RgbHwModes.Breath | RgbHwModes.Cycle | RgbHwModes.Rainbow) && dev.Zones.Count == 1 && dev.Zones[0].Kind == RgbZoneKind.GpuZone && dev.Zones[0].LedCount == 1 && dev.Zones[0].Group == RgbGroup.Gpu, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FPy() + dev.Caps);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FPZ(), dev.Family == RgbFamily.MsiGpu && dev.Bus == RgbBusKind.NvI2c && dev.Brand == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.La() && dev.Id == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FPz() && dev.FieldLine.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FpA()), dev.Id + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ask() + dev.FieldLine);
		t.Eq(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fpa(), 5, found.Target.MinSpacingMs);
		World world2 = new World();
		Found found2 = world2.Discover(world2.Gpu(0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FPo(), chip: true, 90));
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FpB(), found2.Ok && found2.Row.Variant == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eb() && found2.Facts is MsiGpuFacts msiGpuFacts2 && msiGpuFacts2.V2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Eq(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fpb(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FPX(), world2.Calls());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FpC(), found2.Dev.Caps.StreamMaxFps == 0 && found2.Dev.Caps.Class == RgbClass.GpuNv, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FPy() + found2.Dev.Caps);
		t.Eq(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fpc(), 20, found2.Target.MinSpacingMs);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FpD(), found2.Dev.FieldLine.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fbe()) && !found2.Dev.FieldLine.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fpd()), found2.Dev.FieldLine);
		World world3 = new World();
		GpuBusInfo bus2 = world3.Gpu(0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FPo(), chip: false, 19);
		Found f = world3.Discover(bus2);
		string text = ExpectedNack(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eb(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FPo(), 0);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FpE(), !f.Ok && f.Dev == null && f.Ch.State == DeviceHealthState.Rejected, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Eq(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fpe(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FPX(), world3.Calls());
		t.Eq(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FpF(), 0, world3.WriteCalls);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fpf(), f.Facts is MsiGpuRejection msiGpuRejection && msiGpuRejection.Reason == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FpG(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fpg() + f.Facts);
		t.Eq(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FpH(), 1, RgbSelftestRunner.Capture.Count(text));
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fph(), RgbSelftestRunner.Capture.Lines.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Jv() + text), string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BKs(), RgbSelftestRunner.Capture.Lines));
		object facts;
		bool flag = world3.Family.Identify(f.Ch, f.Row, world3.Ctx, out facts);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FpI(), !flag && world3.Backend.CallCount == 1 && RgbSelftestRunner.Capture.Count(text) == 1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.euO() + world3.Backend.CallCount);
		GpuIdentityChannel gpuIdentityChannel = new GuardedGpuI2c(world3.Backend, bus2, world3.Hold, world3.Clock).ForCandidate(f.Row);
		object facts2;
		bool flag2 = world3.Family.Identify(gpuIdentityChannel, f.Row, world3.Ctx, out facts2);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fpi(), !flag2 && world3.Backend.CallCount == 1 && RgbSelftestRunner.Capture.Count(text) == 1 && facts2 is MsiGpuRejection msiGpuRejection2 && msiGpuRejection2.Reason == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FpG() && gpuIdentityChannel.State == DeviceHealthState.Rejected, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.euO() + world3.Backend.CallCount);
		t.Throws<InvalidOperationException>(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FpJ(), delegate
		{
			f.G.Bind(f.Ch, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ggK(), MsiGpuFamily.CapsFor(v2: true), new MsiGpuWritePolicy(v2: true));
		});
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fpj(), world3.Family.Handles(f.Row) && GpuAllowlist.For(bus2.Quad, GpuBusType.Nv).Count > 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FpK());
		World world4 = new World();
		GpuBusInfo bus3 = world4.Gpu(0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fpk(), chip: true, 19);
		Found found3 = world4.Discover(bus3);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FpL(), (object)found3.Row == null && world4.Backend.CallCount == 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.euO() + world4.Backend.CallCount);
		GpuAllowRow gpuAllowRow = new GpuAllowRow(bus3.Quad, GpuBusType.Nv, 104, RgbFamily.MsiGpu, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EB(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), 0, 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eci());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fpl(), !world4.Family.Handles(gpuAllowRow), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		ushort[] array = new ushort[4] { 49920, 13154, 13826, 13161 };
		for (int i = 0; i < array.Length; i++)
		{
			ushort subDev = array[i];
			GpuAllowRow row = gpuAllowRow with
			{
				Quad = new GpuQuad(4318, 7040, 5218, subDev)
			};
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FpM() + subDev.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EH()), !world4.Family.Handles(row), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		}
		World w = new World();
		GpuBusInfo bus4 = w.Gpu(0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aPx(), chip: true, 19);
		IReadOnlyList<GpuAllowRow> readOnlyList = GpuAllowlist.For(bus4.Quad, GpuBusType.Nv);
		Found found4 = w.Discover(bus4);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fpm(), readOnlyList.Count > 0 && readOnlyList.All((GpuAllowRow r) => !w.Family.Handles(r)) && (object)found4.Row == null && w.Backend.CallCount == 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CXr() + readOnlyList.Count);
		World world5 = new World(GpuBusType.Amd);
		GpuQuad.TryParse(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FPO(), out var q);
		GpuBusInfo bus5 = world5.Backend.AddBus(0, 1, q);
		GpuAllowRow nvRow = GpuAllowlist.For(q, GpuBusType.Nv).First((GpuAllowRow r) => r.Family == RgbFamily.MsiGpu);
		GuardedGpuI2c g = new GuardedGpuI2c(world5.Backend, bus5, world5.Hold, world5.Clock);
		t.Throws<InvalidOperationException>(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FpN(), delegate
		{
			g.ForCandidate(nvRow);
		});
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fpn(), GpuAllowlist.For(q, GpuBusType.Amd).Count == 0 && world5.Backend.CallCount == 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		GpuQuad.TryParse(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FpO(), out var q2);
		World world6 = new World(GpuBusType.Amd);
		GpuBusInfo bus6 = world6.Gpu(0, q2.ToString(), chip: true, 19);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fpo(), world6.Discover(bus6).Dev == null && world6.Backend.CallCount == 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		GpuAllowRow fake = new GpuAllowRow(q2, GpuBusType.Amd, 104, RgbFamily.MsiGpu, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EB(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), 0, 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eci());
		GuardedGpuI2c guarded = new GuardedGpuI2c(world6.Backend, bus6, world6.Hold, world6.Clock);
		t.Throws<InvalidOperationException>(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FpP(), delegate
		{
			guarded.ForCandidate(fake);
		});
		World world7 = new World();
		Found found5 = world7.Discover(world7.Gpu(0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fpp(), chip: true, 19));
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FpQ(), (object)found5.Row == null && world7.Backend.CallCount == 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		World world8 = new World();
		Found found6 = world8.Discover(world8.Gpu(0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FPO(), chip: false, 19));
		string text2 = ExpectedNack(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EB(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FPO(), 0);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fpq(), !found6.Ok && found6.Facts is MsiGpuRejection msiGpuRejection3 && msiGpuRejection3.Reason == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fox(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FpR(), RgbSelftestRunner.Capture.Count(text2) == 1 && RgbSelftestRunner.Capture.Lines.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Jv() + text2), string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BKs(), RgbSelftestRunner.Capture.Lines));
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fpr(), world8.Backend.CallCount == 1 && world8.WriteCalls == 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		World world9 = new World();
		world9.Hold.SetPolicy(RgbPolicy.HoldGame);
		Found found7 = world9.Discover(world9.Gpu(0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FPO(), chip: true, 19));
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FpS(), found7.Ok && world9.Backend.CallCount == 1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
	}

	private static void TwoGpus(RgbTest t)
	{
		World world = new World();
		world.Gpu(0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aPx(), chip: true, 19);
		world.Gpu(1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FPO(), chip: true, 19);
		List<IRgbDevice> list = world.DiscoverAll();
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fps(), list.Count == 1 && list[0].Id == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FpT(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fpt() + string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG(), list.Select((IRgbDevice d) => d.Id)));
		if (list.Count == 1)
		{
			world.Apply(list[0], world.Frame(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fit()));
		}
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FpU(), world.Backend.CallCount > 1 && world.Backend.Calls.All(((GpuBusKey Key, byte Addr, GpuOpKind Kind, byte Reg, byte[] Data, int ReadLen) c) => c.Key.Index == 1), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.euO() + world.Backend.CallCount);
		t.Eq(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fpu(), 0, world.Backend.Calls.Count(((GpuBusKey Key, byte Addr, GpuOpKind Kind, byte Reg, byte[] Data, int ReadLen) c) => c.Key.Index == 0));
		World world2 = new World();
		world2.Gpu(0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FPO(), chip: true, 19);
		world2.Gpu(1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aPx(), chip: true, 19);
		List<IRgbDevice> list2 = world2.DiscoverAll();
		if (list2.Count == 1)
		{
			world2.Apply(list2[0], world2.Frame(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fit()));
		}
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FpV(), list2.Count == 1 && list2[0].Id == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FPz() && world2.Backend.CallCount > 1 && world2.Backend.Calls.All(((GpuBusKey Key, byte Addr, GpuOpKind Kind, byte Reg, byte[] Data, int ReadLen) c) => c.Key.Index == 0), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fpt() + string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG(), list2.Select((IRgbDevice d) => d.Id)));
		World world3 = new World();
		world3.Gpu(0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FPO(), chip: true, 19);
		world3.Gpu(1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FPO(), chip: true, 19);
		List<IRgbDevice> list3 = world3.DiscoverAll();
		if (list3.Count == 2)
		{
			world3.Apply(list3[1], world3.Frame(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FEI()));
		}
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fpv(), list3.Count == 2 && list3[0].Id != list3[1].Id && world3.Writes.Count > 0 && world3.Writes.All(((long Ms, int Index, string Text) x) => x.Index == 1), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fpt() + list3.Count);
		World world4 = new World(GpuBusType.Amd);
		world4.Gpu(0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FpW(), chip: true, 19);
		world4.Gpu(1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fpw(), chip: true, 19);
		List<IRgbDevice> list4 = world4.DiscoverAll();
		if (list4.Count == 2)
		{
			world4.Apply(list4[1], world4.Frame(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bDa()));
		}
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FpX(), list4.Count == 2 && world4.Writes.Count > 0 && world4.Writes.All(((long Ms, int Index, string Text) x) => x.Index == 1), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
	}

	private static void V1Vectors(RgbTest t)
	{
		(HwMode, int, int, Rgb8) tuple = MsiGpuSeq.DecodeV1(8, 2, 100, new Rgb8(byte.MaxValue, 0, 0));
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fpx(), tuple.Item1 == HwMode.Rainbow && tuple.Item2 == 50 && tuple.Item3 == 100 && tuple.Item4 == new Rgb8(byte.MaxValue, 0, 0), tuple.ToString());
		World world = new World();
		GpuBusInfo bus = world.Gpu(0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FPO(), chip: true, 19);
		GpuIdentityChannel gpuIdentityChannel = new GuardedGpuI2c(world.Backend, bus, world.Hold, world.Clock).ForCandidate(GpuAllowlist.For(bus.Quad, GpuBusType.Nv).First(world.Family.Handles));
		Span<byte> readInto = stackalloc byte[1];
		GpuOp op = GpuOp.ReadByteData(56);
		TxResult txResult = gpuIdentityChannel.Execute(in op, readInto);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FpY(), txResult == TxResult.NotPermitted && world.Backend.CallCount == 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fpy() + txResult);
		World world2 = new World();
		IRgbDevice rgbDevice = world2.Device(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FPO());
		int count = world2.Writes.Count;
		world2.Apply(rgbDevice, world2.Frame(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FpZ()));
		t.Eq(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fpz(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FQA(), world2.W(count));
		count = world2.Writes.Count;
		int count2 = world2.Backend.Calls.Count;
		world2.Apply(rgbDevice, world2.Frame(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fit()));
		t.Eq(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FQa(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FQB(), world2.W(count));
		(GpuBusKey, byte, GpuOpKind, byte, byte[], int) tuple2 = world2.Backend.Calls[count2 + 1];
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FQb(), tuple2.Item2 == 104 && tuple2.Item3 == GpuOpKind.WriteByteData && tuple2.Item4 == 48 && tuple2.Item5.Length == 1 && tuple2.Item5[0] == byte.MaxValue, tuple2.Item3.ToString() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET() + tuple2.Item4.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dt()));
		count = world2.Writes.Count;
		world2.Apply(rgbDevice, world2.Frame(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fit()));
		t.Eq(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FQC(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), world2.W(count));
		count = world2.Writes.Count;
		world2.Apply(rgbDevice, new RgbOutput
		{
			Kind = RgbOutputKind.Frame,
			Frame = new Rgb8[1] { C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FQc()) },
			Streaming = true,
			Revision = ++world2.Rev
		});
		t.Eq(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FQD(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FQd(), world2.W(count));
		count = world2.Writes.Count;
		world2.Apply(rgbDevice, world2.Hw(HwMode.Breath, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FQE(), 50, 60));
		t.Eq(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FQe(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FQF(), world2.W(count));
		count = world2.Writes.Count;
		world2.Apply(rgbDevice, world2.Hw(HwMode.Breath, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FPA(), 50, 60));
		t.Eq(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FQf(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FQG(), world2.W(count));
		count = world2.Writes.Count;
		world2.Apply(rgbDevice, world2.Hw(HwMode.Rainbow, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FCe(), 100, 100));
		t.Eq(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FQg(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FQH(), world2.W(count));
		count = world2.Writes.Count;
		world2.Apply(rgbDevice, world2.Hw(HwMode.Cycle, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FCe(), 0, 100));
		t.Eq(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FQh(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FQI(), world2.W(count));
		count = world2.Writes.Count;
		world2.Apply(rgbDevice, world2.Off());
		t.Eq(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FQi(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FPL(), world2.W(count));
		count = world2.Writes.Count;
		world2.Apply(rgbDevice, world2.Frame(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fit()));
		t.Eq(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FQJ(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FQj(), world2.W(count));
		count = world2.Writes.Count;
		rgbDevice.Reinit(RgbReinitReason.Resume);
		t.Eq(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FQK(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), world2.W(count));
		world2.Apply(rgbDevice, world2.Frame(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fit()));
		t.Eq(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FQk(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FQj(), world2.W(count));
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FQL(), MinGap(world2.Writes) >= 5, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FQl() + MinGap(world2.Writes));
		World world3 = new World();
		IRgbDevice d = world3.Device(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FPO());
		int count3 = world3.Writes.Count;
		world3.Apply(d, world3.Hw(HwMode.Static, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fit(), 0, 50));
		t.Eq(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FQM(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FQm(), world3.W(count3));
	}

	private static void V2Vectors(RgbTest t)
	{
		World w = new World();
		IRgbDevice d = w.Device(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FPo());
		w.Apply(d, w.Frame(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FQN()));
		t.Eq(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FQn(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FQO(), w.W(0));
		long[] values = w.Writes.Select(((long Ms, int Index, string Text) x) => x.Ms - w.Writes[0].Ms).ToArray();
		t.Eq<string>(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FQo(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FQP(), string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET(), values));
		t.Eq(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FQp(), Ops(MsiGpuSeq.V2Set(19, 5, 0, null, C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FQN()))), w.W(0));
		List<GpuOp> ops = MsiGpuSeq.V2Set(8, MsiGpuSeq.Level(80, v2: true), MsiGpuSeq.SpeedByte(100), (byte)2, null);
		t.Eq(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FQQ(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FQq(), Ops(ops));
		World world = new World();
		IRgbDevice d2 = world.Device(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FPo());
		world.Apply(d2, world.Hw(HwMode.Rainbow, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FCe(), 100, 80));
		t.Eq(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FQR(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FQr(), world.W(0));
		List<GpuOp> list = MsiGpuSeq.V2Set(8, 5, 2, (byte)1, null, C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fbw()), C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FEg()), C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FeW()));
		t.Eq(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FQS(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FQs(), Ops(list));
		GpuOp gpuOp = list[3];
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FQT(), gpuOp.Kind == GpuOpKind.WriteI2cBlock && gpuOp.Reg == 39 && gpuOp.Data.Length == 3, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FQt());
		List<GpuOp> ops2 = MsiGpuSeq.V2Set(4, 5, 2, null, null, C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fbw()), C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FeW()));
		t.Eq(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FQU(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FQu(), Ops(ops2));
		World world2 = new World();
		IRgbDevice d3 = world2.Device(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FPo());
		world2.Apply(d3, world2.Hw(HwMode.Breath, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fbw(), 50, 100));
		t.Eq(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FQV(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FQv(), world2.W(0));
		List<GpuOp> ops3 = MsiGpuSeq.V2Set(19, MsiGpuSeq.Level(40, v2: true), 0, null, C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FQN()));
		t.Eq(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FQW(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FQw(), Ops(ops3));
		World world3 = new World();
		IRgbDevice d4 = world3.Device(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FPo());
		world3.Apply(d4, world3.Frame(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FQN()));
		int count = world3.Writes.Count;
		world3.Apply(d4, world3.Hw(HwMode.Static, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FQN(), 0, 40));
		t.Eq(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FQX(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FQx(), world3.W(count));
		t.Eq(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FQY(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FQy(), Ops(MsiGpuSeq.V2Set(1, 0, 0, null, null)));
		World world4 = new World();
		IRgbDevice d5 = world4.Device(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FPo());
		world4.Apply(d5, world4.Frame(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FQN()));
		int count2 = world4.Writes.Count;
		world4.Apply(d5, world4.Off());
		t.Eq(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FQZ(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FQy(), world4.W(count2));
		count2 = world4.Writes.Count;
		world4.Apply(d5, world4.Off());
		t.Eq(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FQz(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), world4.W(count2));
		count2 = world4.Writes.Count;
		world4.Apply(d5, world4.Hw(HwMode.Cycle, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FCe(), 50, 100));
		t.Eq(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FqA(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fqa(), world4.W(count2));
		count2 = world4.Writes.Count;
		world4.Apply(d5, world4.Frame(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bDa()));
		t.Eq(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FqB(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fqb(), world4.W(count2));
	}

	private static void Spacing(RgbTest t)
	{
		World world = new World();
		IRgbDevice rgbDevice = world.Device(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FPo());
		world.Apply(rgbDevice, world.Frame(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FQN()));
		long item = world.Writes[0].Ms;
		int count = world.Writes.Count;
		world.Apply(rgbDevice, world.Frame(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bDa()));
		t.Eq(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FqC(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fqc(), world.W(count));
		long lightStart = world.Writes[count].Ms;
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FqD(), lightStart - item >= 500, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BOA() + (lightStart - item));
		string actual = string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET(), from x in world.Writes.Skip(count)
			select x.Ms - lightStart);
		t.Eq(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fqd(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FqE(), actual);
		int count2 = world.Writes.Count;
		world.Apply(rgbDevice, world.Frame(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fqe()));
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FqF(), world.Writes.Count == count2 + 4 && world.Writes[count2].Ms - lightStart >= 500, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BOA() + ((world.Writes.Count > count2) ? (world.Writes[count2].Ms - lightStart) : (-1)));
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fqf(), MinGap(world.Writes) >= 20, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FQl() + MinGap(world.Writes));
		List<(long, int, string)> writes = new List<(long, int, string)>
		{
			(0L, 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FqG()),
			(19L, 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fqg())
		};
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FqH(), MinGap(writes) < 20, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		GpuI2cTarget obj = (GpuI2cTarget)rgbDevice.Port;
		world.Clock.Advance(1000L);
		GpuOp op = GpuOp.WriteByteData(48, 0);
		TxResult txResult = obj.Execute(in op);
		int callCount = world.Backend.CallCount;
		op = GpuOp.WriteByteData(49, 0);
		TxResult txResult2 = obj.Execute(in op);
		int callCount2 = world.Backend.CallCount;
		world.Clock.Advance(20L);
		op = GpuOp.WriteByteData(49, 0);
		TxResult txResult3 = obj.Execute(in op);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fqh(), txResult == TxResult.Ok && txResult2 == TxResult.RateLimited && callCount2 == callCount && txResult3 == TxResult.Ok, txResult.ToString() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL() + txResult2.ToString() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL() + txResult3);
	}

	private static void Saves(RgbTest t)
	{
		(string, byte, string)[] array = new(string, byte, string)[2]
		{
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FPO(), 1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EB()),
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FPo(), 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eb())
		};
		for (int i = 0; i < array.Length; i++)
		{
			(string, byte, string) tuple = array[i];
			string item = tuple.Item1;
			byte item2 = tuple.Item2;
			string item3 = tuple.Item3;
			World world = new World();
			GpuI2cTarget target = world.Discover(world.Gpu(0, item, chip: true, 19)).Target;
			GpuOp op = GpuOp.WriteByteData(63, item2);
			int callCount = world.Backend.CallCount;
			TxResult txResult = target.Execute(in op);
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FqI() + item3 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fqi(), txResult == TxResult.NotPermitted && world.Backend.CallCount == callCount, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fpy() + txResult);
			t.Check(ok: target.SaveWrite(new UserSaveToken(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FqJ()), in op) == TxResult.NotPermitted && world.Backend.CallCount == callCount, row: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FqI() + item3 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fqj(), detail: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			UserSaveToken token = new UserSaveToken(target.DeviceId);
			TxResult txResult2 = target.SaveWrite(token, in op);
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FqI() + item3 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FqK(), txResult2 == TxResult.Ok && world.Backend.CallCount == callCount + 1 && world.W(0) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fqk() + item2.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dt()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fpy() + txResult2.ToString() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET() + world.W(0));
			world.Clock.Advance(5000L);
			TxResult txResult3 = target.SaveWrite(token, in op);
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FqI() + item3 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FqL(), txResult3 == TxResult.RateLimited && world.Backend.CallCount == callCount + 1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fpy() + txResult3);
			world.Clock.Advance(61000L);
			TxResult txResult4 = target.SaveWrite(token, in op);
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FqI() + item3 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fql(), txResult4 == TxResult.Ok, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fpy() + txResult4);
			GpuOp op2 = GpuOp.WriteByteData(34, 19);
			TxResult txResult5 = target.SaveWrite(token, in op2);
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FqI() + item3 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FqM(), txResult5 == TxResult.NotPermitted, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fpy() + txResult5);
		}
	}

	private static void Brightness(RgbTest t)
	{
		int[] source = new int[6] { 0, 10, 20, 50, 70, 100 };
		t.Eq<string>(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fqm(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FqN(), string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET(), source.Select((int p) => ((byte)(MsiGpuSeq.Level(p, v2: false) * 20)).ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dt()))));
		t.Eq<string>(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fqn(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FqO(), string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET(), source.Select(delegate(int p)
		{
			int num = MsiGpuSeq.Level(p, v2: true);
			return (num == 0) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kd() : ((byte)(num * 20)).ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dt());
		})));
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fqo(), MsiGpuSeq.Level(10, v2: false) == 1 && MsiGpuSeq.Level(50, v2: false) == 3 && MsiGpuSeq.Level(30, v2: false) == 2 && MsiGpuSeq.Level(90, v2: false) == 5, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FqP(), MsiGpuSeq.Level(1, v2: true) == 1 && MsiGpuSeq.Level(5, v2: true) == 1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		World world = new World();
		IRgbDevice d = world.Device(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FPo());
		world.Apply(d, world.Hw(HwMode.Rainbow, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FCe(), 50, 0));
		t.Eq(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fqp(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FQy(), world.W(0));
		World world2 = new World();
		IRgbDevice d2 = world2.Device(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FPO());
		world2.Apply(d2, world2.Hw(HwMode.Rainbow, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FCe(), 50, 0));
		t.Eq(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FqQ(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fqq(), world2.W(0));
		t.Eq<string>(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FqR(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fqr(), string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET(), new int[6] { 0, 33, 34, 66, 67, 100 }.Select((int s) => MsiGpuSeq.SpeedByte(s).ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dt()))));
	}

	private static void DenyLayer(RgbTest t)
	{
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FqS(), !GpuDenylist.Denies(104), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		List<byte> list = new List<byte> { 54, 55 };
		for (int i = 80; i <= 87; i++)
		{
			list.Add((byte)i);
		}
		for (int j = 24; j <= 31; j++)
		{
			list.Add((byte)j);
		}
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fqs(), list.All(GpuDenylist.Denies), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		World world = new World();
		IRgbDevice d = world.Device(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FPO());
		world.Apply(d, world.Hw(HwMode.Rainbow, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FCe(), 50, 100));
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FqT(), world.Backend.Calls.Any(((GpuBusKey Key, byte Addr, GpuOpKind Kind, byte Reg, byte[] Data, int ReadLen) c) => c.Addr == 104 && c.Kind == GpuOpKind.WriteByteData && c.Reg == 54 && c.Data[0] == 100), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		int callCount = world.Backend.CallCount;
		SimGpuI2cBackend backend = world.Backend;
		GpuBusKey key = world.Backend.Buses[0].Key;
		GpuOp op = GpuOp.WriteByteData(54, 100);
		int num = backend.Execute(key, 54, in op, Span<byte>.Empty);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fqt(), num != 0 && world.Backend.DeniedCount == 1 && world.Backend.CallCount == callCount, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Es() + num);
		GuardedGpuI2c g = new GuardedGpuI2c(world.Backend, world.Backend.Buses[0], world.Hold, world.Clock);
		GpuAllowRow fake = new GpuAllowRow(world.Backend.Buses[0].Quad, GpuBusType.Nv, 54, RgbFamily.MsiGpu, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EB(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), 0, 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eci());
		t.Throws<InvalidOperationException>(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FqU(), delegate
		{
			g.ForCandidate(fake);
		});
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fqu(), !new MsiGpuFamily().Handles(fake), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
	}

	private static void IsolationAndHold(RgbTest t)
	{
		World world = new World();
		IRgbDevice rgbDevice = world.Device(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FPo());
		IRgbDevice rgbDevice2 = world.Device(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FPO(), 1);
		int callCount = world.Backend.CallCount;
		world.Backend.StatusAt[callCount + 3] = -1;
		world.Apply(rgbDevice, world.Frame(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FQN()));
		t.Eq(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FqV(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fqv(), world.Calls(callCount));
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FqW(), rgbDevice.Port.Health == DeviceHealthState.Active && RgbSelftestRunner.Capture.Count(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.QR() + rgbDevice.Id) == 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		bool ok = false;
		for (int i = 2; i <= 8; i++)
		{
			world.Clock.Advance(5001L);
			world.Backend.StatusAt[world.Backend.CallCount + 1] = -1;
			world.Apply(rgbDevice, world.Frame(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FQN()));
			if (i == 7)
			{
				ok = rgbDevice.Port.Health == DeviceHealthState.Active;
			}
		}
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fqw(), ok, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Eq(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FqX(), DeviceHealthState.Disabled, rgbDevice.Port.Health);
		t.Eq(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fqx(), 1, RgbSelftestRunner.Capture.Count(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.QR() + rgbDevice.Id));
		int callCount2 = world.Backend.CallCount;
		world.Apply(rgbDevice, world.Frame(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fbw()));
		world.Apply(rgbDevice, world.Off());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FqY(), world.Backend.CallCount == callCount2 && RgbSelftestRunner.Capture.Count(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.QR() + rgbDevice.Id) == 1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eVE() + (world.Backend.CallCount - callCount2));
		int count = world.Writes.Count;
		world.Apply(rgbDevice2, world.Frame(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fbw()));
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fqy(), world.Writes.Count == count + 6 && rgbDevice2.Port.Health == DeviceHealthState.Active, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fls() + (world.Writes.Count - count));
		World world2 = new World();
		IRgbDevice rgbDevice3 = world2.Device(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FPO());
		world2.Hold.SetPolicy(RgbPolicy.HoldGame);
		RgbOutput rgbOutput = world2.Frame(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FEg());
		bool flag = rgbDevice3.Port.BeginBurst(rgbOutput.Revision);
		rgbDevice3.Apply(rgbOutput);
		rgbDevice3.Port.EndBurst();
		int count2 = world2.Writes.Count;
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FqZ(), flag && count2 == 6, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fls() + count2);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fqz(), !rgbDevice3.Port.BeginBurst(rgbOutput.Revision), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		int callCount3 = world2.Backend.CallCount;
		rgbDevice3.Apply(world2.Frame(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FeW()));
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FRA(), world2.Backend.CallCount == callCount3 && rgbDevice3.Port.Health == DeviceHealthState.Active, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		RgbOutput o = world2.Frame(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FeW());
		int count3 = world2.Writes.Count;
		world2.Apply(rgbDevice3, o);
		t.Eq(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FRa(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FRB(), world2.W(count3));
	}

	private static void NeverSent(RgbTest t)
	{
		string[] array = new string[2]
		{
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FPO(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FPo()
		};
		foreach (string text in array)
		{
			bool flag = text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FPo();
			string text2 = (flag ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eb() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EB());
			World world = new World();
			IRgbDevice rgbDevice = world.Device(text);
			List<RgbOutput> list = new List<RgbOutput>
			{
				world.Off(),
				world.Frame(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.HG()),
				world.Frame(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FCe()),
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
						list.Add(world.Hw(m, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FRb(), speed, bright));
					}
				}
			}
			foreach (RgbOutput item in list)
			{
				world.Apply(rgbDevice, item);
			}
			List<string> list2 = world.Writes.Select(((long Ms, int Index, string Text) x) => x.Text).ToList();
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FRC() + text2 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FRc(), list2.All((string x) => !x.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ggf(), StringComparison.Ordinal)) && list2.Count > 50, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fls() + list2.Count);
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FRC() + text2 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FRD(), list2.All((string x) => !x.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ggG(), StringComparison.Ordinal) && x != _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ggg()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			IOrderedEnumerable<string> orderedEnumerable = from x in (from x in list2
					where x.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ggH(), StringComparison.Ordinal)
					select x.Substring(5)).Distinct()
				orderby x
				select x;
			string[] @object = (flag ? new string[6]
			{
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FRd(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FRE(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FRe(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FRF(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FRf(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FRG()
			} : new string[5]
			{
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FRd(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FRE(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FRe(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FRF(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FRf()
			});
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FRC() + text2 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FRg(), orderedEnumerable.All(((IEnumerable<string>)@object).Contains<string>), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FRH() + string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG(), orderedEnumerable));
			if (flag)
			{
				t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FRh(), list2.All((string x) => !x.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ggF(), StringComparison.Ordinal) && !x.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ggh(), StringComparison.Ordinal) && !x.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ggI(), StringComparison.Ordinal) && !x.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ggi(), StringComparison.Ordinal)), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
				t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FRI(), MinGap(world.Writes) >= 20, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FQl() + MinGap(world.Writes));
			}
			else
			{
				t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FRi(), list2.All((string x) => !x.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ggJ(), StringComparison.Ordinal) && !x.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ggj(), StringComparison.Ordinal) && !x.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FPs(), StringComparison.Ordinal)), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			}
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FRC() + text2 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FRJ(), rgbDevice.Port.Health == DeviceHealthState.Active && RgbSelftestRunner.Capture.Count(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FRj() + rgbDevice.Id) == 0, string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BKs(), RgbSelftestRunner.Capture.Lines));
		}
	}
}
