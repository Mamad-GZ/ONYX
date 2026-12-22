using System;
using System.Collections.Generic;
using System.Linq;
using ONYX.Rgb.Drivers;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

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

		public int WriteCalls => Backend.Calls.Count(((GpuBusKey Key, byte Addr, GpuOpKind Kind, byte Reg, byte[] Data, int ReadLen) c) => c.Kind == GpuOpKind.WriteByteData);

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
			string deviceId = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EQ() + found.Row.Quad.ToString().ToLowerInvariant() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CU() + bus.Key.BusNumber;
			found.Target = found.G.Bind(found.Ch, deviceId, sapphireGpuFacts.Caps, sapphireGpuFacts.Policy);
			found.Dev = Family.Bind(found.Target, found.Row, found.Facts, Ctx);
			return found;
		}

		public IRgbDevice Device(string quad = "1002:744C:1DA2:E471", int index = 0, int busNo = 3)
		{
			return Discover(Gpu(index, busNo, quad)).Dev ?? throw new InvalidOperationException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ggE() + quad + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EWV());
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

	private const string QXtx = "1002:744C:1DA2:E471";

	private const string Q6700 = "1002:73DF:1DA2:E445";

	private static readonly string[] V1Quads = new string[5]
	{
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FUM(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.evu(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FUm(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FUN(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FUn()
	};

	private const string StaticRed = "W 0F=00 | W 10=06 | W 1A=FF | W 1B=00 | W 1C=00";

	private const string OffSeq = "W 0F=00 | W 1A=00 | W 1B=00 | W 1C=00 | W 10=07";

	public string Name => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FsF();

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
		GpuBusInfo bus = world.Gpu(0, 3, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.evW(), chip: false);
		world.Chip(bus)[15] = 1;
		IRgbDevice dev = world.Discover(bus).Dev;
		int callCount = world.Backend.CallCount;
		world.Apply(dev, world.Frame(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fsf()));
		string prefix = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FsG() + dev.Id;
		string text = RgbSelftestRunner.Capture.Lines.Last((string l) => l.Contains(prefix, StringComparison.Ordinal));
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fsg(), world.Backend.CallCount == callCount + 5 && world.Backend.Calls.Skip(callCount).All(((GpuBusKey Key, byte Addr, GpuOpKind Kind, byte Reg, byte[] Data, int ReadLen) c) => c.Kind == GpuOpKind.WriteByteData) && text.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FsH(), StringComparison.Ordinal) && text.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fsh(), StringComparison.Ordinal) && text.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FsI(), StringComparison.Ordinal), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		callCount = world.Backend.CallCount;
		for (int i = 0; i < 20; i++)
		{
			world.Apply(dev, world.Frame(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fsf()));
		}
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fsi(), world.Backend.CallCount == callCount && RgbSelftestRunner.Capture.Count(prefix) == 1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		world.Clock.Advance(60000L);
		dev.Reinit(RgbReinitReason.Resume);
		world.Apply(dev, world.Hw(HwMode.Rainbow, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Zx(), 50, 100));
		string text2 = RgbSelftestRunner.Capture.Lines.Last((string l) => l.Contains(prefix, StringComparison.Ordinal));
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FsJ(), world.Backend.CallCount == callCount + 3 && text2.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fsj(), StringComparison.Ordinal) && text2.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FsK(), StringComparison.Ordinal), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		callCount = world.Backend.CallCount;
		world.Backend.StatusAt[callCount + 1] = -1;
		world.Apply(dev, world.Off());
		string text3 = RgbSelftestRunner.Capture.Lines.Last((string l) => l.Contains(prefix, StringComparison.Ordinal));
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fsk(), world.Backend.CallCount == callCount + 1 && text3.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FsL(), StringComparison.Ordinal) && text3.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FsI(), StringComparison.Ordinal), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
	}

	private static void ExplicitSource(RgbTest t)
	{
		World world = new World();
		SapphireGpuDevice sapphireGpuDevice = (SapphireGpuDevice)world.Device(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.evW());
		int callCount = world.Backend.CallCount;
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fsl(), sapphireGpuDevice.ControlSource == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dfg() && sapphireGpuDevice.SetControlSource(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EWN()) && !sapphireGpuDevice.SourceApplied && world.Backend.CallCount == callCount, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		world.Apply(sapphireGpuDevice, world.Frame(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fbw()));
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FsM(), world.Calls(callCount) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fsm() && sapphireGpuDevice.SourceApplied && sapphireGpuDevice.ControlSource == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EWN() && !sapphireGpuDevice.ExternalRefreshDue, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		callCount = world.Backend.CallCount;
		for (int i = 0; i < 10; i++)
		{
			world.Apply(sapphireGpuDevice, world.Off());
			world.Apply(sapphireGpuDevice, world.Hw(HwMode.Rainbow, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FEg(), 90, 100));
		}
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FsN(), world.Backend.CallCount == callCount, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		bool flag = false;
		try
		{
			sapphireGpuDevice.SetControlSource(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fsn());
		}
		catch (ArgumentException)
		{
			flag = true;
		}
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FsO(), flag && sapphireGpuDevice.ControlSource == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EWN() && world.Backend.CallCount == callCount, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		world.Clock.Advance(60000L);
		world.Apply(sapphireGpuDevice, world.Off());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fso(), world.Calls(callCount) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fsm(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		callCount = world.Backend.CallCount;
		sapphireGpuDevice.Reinit(RgbReinitReason.Resume);
		world.Apply(sapphireGpuDevice, world.Frame(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FeW()));
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FsP(), world.Calls(callCount) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fsm() && sapphireGpuDevice.SourceApplied, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		callCount = world.Backend.CallCount;
		sapphireGpuDevice.SetControlSource(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dfg());
		world.Apply(sapphireGpuDevice, world.Frame(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fbw()));
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fsp(), world.Calls(callCount) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FsQ() && sapphireGpuDevice.SourceApplied, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		World world2 = new World();
		SapphireGpuDevice sapphireGpuDevice2 = (SapphireGpuDevice)world2.Device(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.evW());
		sapphireGpuDevice2.SetControlSource(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EWN());
		callCount = world2.Backend.CallCount;
		world2.Backend.StatusAt[callCount + 1] = -1;
		world2.Apply(sapphireGpuDevice2, world2.Off());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fsq(), world2.Backend.CallCount == callCount + 1 && !sapphireGpuDevice2.SourceApplied && world2.Backend.Calls.Skip(callCount).All(((GpuBusKey Key, byte Addr, GpuOpKind Kind, byte Reg, byte[] Data, int ReadLen) c) => c.Reg == 15 && c.Data.SequenceEqual(new byte[1] { 1 })) && RgbSelftestRunner.Capture.Lines.Any((string l) => l.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ggP()) && l.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ggp())), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
	}

	private static void PreserveDetectedSource(RgbTest t)
	{
		World world = new World();
		GpuBusInfo bus = world.Gpu(0, 3, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FsR());
		world.Backend.Responders.Remove((bus.Key, 40));
		world.Chip(bus)[15] = 1;
		SapphireGpuDevice sapphireGpuDevice = (SapphireGpuDevice)world.Discover(bus).Dev;
		int callCount = world.Backend.CallCount;
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fsr(), sapphireGpuDevice.ResolveControlSource(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EWl()) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EWN() && sapphireGpuDevice.SetControlSource(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EWl()) && sapphireGpuDevice.ControlSource == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EWN() && sapphireGpuDevice.ControlIntent == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EWl() && !sapphireGpuDevice.SourceApplied && world.Backend.CallCount == callCount, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		world.Apply(sapphireGpuDevice, world.Frame(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fbw()));
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FsS(), world.Calls(callCount) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fsm() && sapphireGpuDevice.SourceApplied && RgbSelftestRunner.Capture.Lines.Any((string l) => l.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ggQ(), StringComparison.Ordinal)) && RgbSelftestRunner.Capture.Lines.Any((string l) => l.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ggq(), StringComparison.Ordinal)), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		callCount = world.Backend.CallCount;
		world.Apply(sapphireGpuDevice, world.Hw(HwMode.Rainbow, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FEg(), 90, 100));
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fss(), world.Backend.CallCount == callCount, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		world.Clock.Advance(60000L);
		world.Apply(sapphireGpuDevice, world.Off());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FsT(), world.Calls(callCount) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fsm() && sapphireGpuDevice.ControlIntent == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EWl(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		callCount = world.Backend.CallCount;
		sapphireGpuDevice.Reinit(RgbReinitReason.Resume);
		world.Apply(sapphireGpuDevice, world.Frame(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FeW()));
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fst(), world.Calls(callCount) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fsm() && sapphireGpuDevice.SourceApplied, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		callCount = world.Backend.CallCount;
		sapphireGpuDevice.SetControlSource(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dfg());
		world.Apply(sapphireGpuDevice, world.Frame(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fbw()));
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FsU(), world.Calls(callCount) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FsQ() && sapphireGpuDevice.ControlSource == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dfg() && sapphireGpuDevice.ControlIntent == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dfg() && sapphireGpuDevice.SourceApplied, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		World world2 = new World();
		SapphireGpuDevice sapphireGpuDevice2 = (SapphireGpuDevice)world2.Device(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.evW());
		callCount = world2.Backend.CallCount;
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fsu(), sapphireGpuDevice2.ResolveControlSource(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EWl()) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dfg() && !sapphireGpuDevice2.SetControlSource(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EWl()) && sapphireGpuDevice2.ControlIntent == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EWl() && world2.Backend.CallCount == callCount, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		world2.Apply(sapphireGpuDevice2, world2.Frame(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fbw()));
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FsV(), world2.Calls(callCount) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FsQ() && sapphireGpuDevice2.SourceApplied, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		callCount = world2.Backend.CallCount;
		sapphireGpuDevice2.SetControlSource(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EWN());
		world2.Apply(sapphireGpuDevice2, world2.Frame(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fbw()));
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fsv(), world2.Calls(callCount) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fsm() && sapphireGpuDevice2.ControlSource == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EWN() && sapphireGpuDevice2.ControlIntent == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EWN() && sapphireGpuDevice2.SourceApplied, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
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
			_ => kind.ToString() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET() + reg.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dt()), 
		};
	}

	private static string Ops(List<GpuOp> ops)
	{
		return string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qg(), ops.Select((GpuOp o) => Render(in o)));
	}

	private static string Line(string what, string quad, int adapter, int bus)
	{
		return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FsW() + what + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DRw() + quad + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fsw() + adapter + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EWs() + bus + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FsX();
	}

	private static void Gv6Detection(RgbTest t)
	{
		World world = new World();
		Found found = world.Discover(world.Gpu(0, 3, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.evW()));
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fsx(), found.Ok && found.Dev != null && found.Row.Addr7 == 40 && found.Row.Variant == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ed(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Eq(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FsY(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fsy(), world.Calls());
		t.Eq(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FsZ(), 0, world.WriteCalls);
		SapphireGpuFacts sapphireGpuFacts = found.Facts as SapphireGpuFacts;
		SapphireV3Snapshot sapphireV3Snapshot = sapphireGpuFacts?.Snapshot;
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fsz(), (object)sapphireV3Snapshot != null && sapphireV3Snapshot.Mode == 6 && sapphireV3Snapshot.External == 0 && sapphireV3Snapshot.Speed15 == 100 && sapphireV3Snapshot.Speed11 == 20 && sapphireV3Snapshot.Speed13 == 10 && sapphireV3Snapshot.Speed16 == 64 && sapphireV3Snapshot.R == 0 && sapphireV3Snapshot.G == 0 && sapphireV3Snapshot.B == byte.MaxValue && !sapphireGpuFacts.External, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FTA() + sapphireV3Snapshot);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FTa(), (object)sapphireV3Snapshot != null && new Rgb8(sapphireV3Snapshot.R, sapphireV3Snapshot.G, sapphireV3Snapshot.B) == new Rgb8(0, 0, byte.MaxValue), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		IRgbDevice dev = found.Dev;
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FTB(), dev.Caps.Class == RgbClass.GpuAmd && dev.Caps.StreamMaxFps == 0 && dev.Caps.HwModes == (RgbHwModes.Static | RgbHwModes.Cycle | RgbHwModes.Rainbow) && !dev.Caps.HwBrightness && dev.Zones.Count == 1 && dev.Zones[0].Kind == RgbZoneKind.GpuZone && dev.Zones[0].LedCount == 1 && dev.Bus == RgbBusKind.AdlI2c && dev.Brand == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.LD() && dev.Family == RgbFamily.SapphireGpu, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FPy() + dev.Caps);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FTb(), dev.Id == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FTC() && dev.FieldLine.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FTc()) && dev.FieldLine.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FTD()), dev.Id + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ask() + dev.FieldLine);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FTd(), dev is SapphireGpuDevice sapphireGpuDevice && !sapphireGpuDevice.ShadowValid, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		World world2 = new World();
		GpuBusInfo bus = world2.Gpu(0, 3, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.evW());
		world2.Backend.Responders.Remove((bus.Key, 40));
		world2.Chip(bus)[15] = 1;
		Found found2 = world2.Discover(bus);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FTE(), found2.Ok && found2.Facts is SapphireGpuFacts { External: not false } && world2.WriteCalls == 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		World world3 = new World();
		GpuBusInfo bus2 = world3.Gpu(0, 3, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.evW(), chip: false);
		Found f = world3.Discover(bus2);
		string line = Line(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FTe(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.evW(), 0, 3);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FTF(), !f.Ok && f.Dev == null && f.Facts is SapphireGpuRejection sapphireGpuRejection && sapphireGpuRejection.Reason == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EWt() && f.Ch.State == DeviceHealthState.Rejected, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fpg() + f.Facts);
		t.Eq(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FTf(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FTG(), world3.Calls());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FTg(), RgbSelftestRunner.Capture.Lines.Count((string l) => l == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Jv() + line) == 1, string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BKs(), RgbSelftestRunner.Capture.Lines));
		GpuIdentityChannel ch = new GuardedGpuI2c(world3.Backend, bus2, world3.Hold, world3.Clock).ForCandidate(f.Row);
		object facts;
		bool flag = world3.Family.Identify(ch, f.Row, world3.Ctx, out facts);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FTH(), !flag && world3.Backend.CallCount == 1 && RgbSelftestRunner.Capture.Count(line) == 1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Throws<InvalidOperationException>(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FTh(), delegate
		{
			f.G.Bind(f.Ch, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ggS(), SapphireGpuFamily.Caps, SapphireV3WritePolicy.Instance);
		});
		World world4 = new World();
		GpuBusInfo bus3 = world4.Gpu(0, 3, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.evW());
		world4.Backend.StatusAt[5] = -1;
		Found found3 = world4.Discover(bus3);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FTI(), !found3.Ok && found3.Facts is SapphireGpuRejection sapphireGpuRejection2 && sapphireGpuRejection2.Reason == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EWU() && world4.Backend.CallCount == 5 && world4.WriteCalls == 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.euO() + world4.Backend.CallCount);
		t.Eq(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FTi(), 1, RgbSelftestRunner.Capture.Count(Line(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FTJ(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.evW(), 0, 3)));
		(string, byte, byte)[] array = new(string, byte, byte)[3]
		{
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FTj(), 16, byte.MaxValue),
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FTK(), 15, 2),
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FTk(), 16, 8)
		};
		for (int i = 0; i < array.Length; i++)
		{
			(string, byte, byte) tuple = array[i];
			string item = tuple.Item1;
			byte item2 = tuple.Item2;
			byte item3 = tuple.Item3;
			World world5 = new World();
			GpuBusInfo bus4 = world5.Gpu(0, 3, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.evW());
			world5.Backend.Responders.Remove((bus4.Key, 40));
			world5.Chip(bus4)[item2] = item3;
			Found found4 = world5.Discover(bus4);
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FTL() + item, !found4.Ok && found4.Facts is SapphireGpuRejection sapphireGpuRejection3 && sapphireGpuRejection3.Reason == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FTl() && world5.Backend.CallCount == 10 && world5.WriteCalls == 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		}
		World world6 = new World();
		GpuBusInfo bus5 = world6.Gpu(0, 3, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.evW(), chip: false);
		Array.Fill(world6.Backend.SetRegisters(bus5.Key, 40), byte.MaxValue);
		Found found5 = world6.Discover(bus5);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FTM(), !found5.Ok && world6.WriteCalls == 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		World world7 = new World();
		world7.Hold.SetPolicy(RgbPolicy.HoldGame);
		Found found6 = world7.Discover(world7.Gpu(0, 3, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.evW()));
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FTm(), found6.Ok && world7.Backend.CallCount == 10, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
	}

	private static void Gv7To12(RgbTest t)
	{
		World world = new World();
		IRgbDevice d = world.Device(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.evW());
		int count = world.Backend.Calls.Count;
		world.Apply(d, world.Frame(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fbw()));
		t.Eq(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FTN(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FsQ(), world.W(0));
		(GpuBusKey, byte, GpuOpKind, byte, byte[], int) tuple = world.Backend.Calls[count + 1];
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FTn(), tuple.Item2 == 40 && tuple.Item3 == GpuOpKind.WriteByteData && tuple.Item4 == 16 && tuple.Item5.Length == 1 && tuple.Item5[0] == 6, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		World world2 = new World();
		IRgbDevice d2 = world2.Device(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.evW());
		world2.Apply(d2, world2.Hw(HwMode.Rainbow, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FCe(), 50, 100));
		t.Eq(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FTO(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FTo(), world2.W(0));
		t.Eq<string>(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FTP(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FTp(), SapphireV3Seq.RainbowSpeed(0).ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dt()) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET() + SapphireV3Seq.RainbowSpeed(100).ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dt()));
		World world3 = new World();
		IRgbDevice d3 = world3.Device(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.evW());
		world3.Apply(d3, world3.Hw(HwMode.Cycle, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FCe(), 100, 100));
		t.Eq(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FTQ(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FTq(), world3.W(0));
		int count2 = world3.Writes.Count;
		world3.Apply(d3, world3.Hw(HwMode.Cycle, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FCe(), 0, 100));
		t.Eq(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FTR(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FTr(), world3.W(count2));
		count2 = world3.Writes.Count;
		world3.Apply(d3, world3.Hw(HwMode.Cycle, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FCe(), 0, 100));
		t.Eq(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FTS(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), world3.W(count2));
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FTs(), SapphireV3Seq.ClampSpeed(19, 0) == 1 && SapphireV3Seq.ClampSpeed(19, 31) == 30, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Eq(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FTT(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FTq(), Ops(SapphireV3Seq.Full(2, 0, Rgb8.Black)));
		World world4 = new World();
		SapphireGpuDevice sapphireGpuDevice = (SapphireGpuDevice)world4.Device(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.evW());
		world4.Apply(sapphireGpuDevice, world4.Frame(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fbw()));
		int count3 = world4.Writes.Count;
		world4.Apply(sapphireGpuDevice, world4.Off());
		t.Eq(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FTt(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FTU(), world4.W(count3));
		(byte, byte, byte, Rgb8) shadowForTest = sapphireGpuDevice.ShadowForTest;
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FTu(), sapphireGpuDevice.ShadowValid && shadowForTest.Item1 == 0 && shadowForTest.Item2 == 7 && shadowForTest.Item4 == Rgb8.Black, shadowForTest.ToString());
		count3 = world4.Writes.Count;
		world4.Apply(sapphireGpuDevice, world4.Off());
		t.Eq(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FTV(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), world4.W(count3));
		t.Eq(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FTv(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FTU(), Ops(SapphireV3Seq.Off()));
		t.Eq(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FTW(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fsm(), Ops(SapphireV3Seq.HandBack()));
		World world5 = new World();
		IRgbDevice d4 = world5.Device(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.evW());
		world5.Apply(d4, world5.Hw(HwMode.Static, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fit(), 0, 50));
		t.Eq(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FTw(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FTX(), world5.W(0));
		int count4 = world5.Writes.Count;
		world5.Apply(d4, world5.Hw(HwMode.Static, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fit(), 0, 0));
		t.Eq(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FTx(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FTY(), world5.W(count4));
		count4 = world5.Writes.Count;
		world5.Apply(d4, world5.Hw(HwMode.Static, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fit(), 0, 100));
		t.Eq(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FTy(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FTZ(), world5.W(count4));
		count4 = world5.Writes.Count;
		world5.Apply(d4, world5.Hw(HwMode.Breath, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fit(), 50, 100));
		t.Eq(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FTz(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), world5.W(count4));
	}

	private static void Gv13WriteSet(RgbTest t)
	{
		SapphireV3WritePolicy p = SapphireV3WritePolicy.Instance;
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FtA(), !A(18, 1) && !A(41, 1) && !A(62, 1) && !A(20, 0) && !A(0, 0) && !A(85, 0), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fta(), A(16, 0) && A(16, 7) && !A(16, 8) && !A(16, byte.MaxValue), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FtB(), A(15, 0) && A(15, 1) && !A(15, 2), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ftb(), !A(17, 4) && A(17, 5) && A(17, 50) && !A(17, 51), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FtC(), !A(19, 0) && A(19, 1) && A(19, 30) && !A(19, 31), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ftc(), !A(21, 9) && A(21, 10) && A(21, 250) && !A(21, 251), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FtD(), !A(22, 4) && A(22, 5) && A(22, byte.MaxValue), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ftd(), A(26, 0) && A(27, 128) && A(28, byte.MaxValue), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		string row = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FtE();
		SapphireV3WritePolicy sapphireV3WritePolicy = p;
		GpuOp op = GpuOp.WriteWordData(16, 6);
		int ok;
		if (!sapphireV3WritePolicy.Allows(in op))
		{
			SapphireV3WritePolicy sapphireV3WritePolicy2 = p;
			GpuOp op2 = GpuOp.WriteI2cBlock(26, new byte[3] { 1, 2, 3 });
			if (!sapphireV3WritePolicy2.Allows(in op2))
			{
				SapphireV3WritePolicy sapphireV3WritePolicy3 = p;
				GpuOp op3 = GpuOp.ReadByteData(16);
				if (sapphireV3WritePolicy3.Allows(in op3))
				{
					SapphireV3WritePolicy sapphireV3WritePolicy4 = p;
					GpuOp op4 = GpuOp.ReadByteData(62);
					ok = ((!sapphireV3WritePolicy4.Allows(in op4)) ? 1 : 0);
					goto IL_029e;
				}
			}
		}
		ok = 0;
		goto IL_029e;
		IL_029e:
		t.Check(row, (byte)ok != 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		World world = new World();
		Found found = world.Discover(world.Gpu(0, 3, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.evW()));
		GpuI2cTarget target = found.Target;
		int callCount = world.Backend.CallCount;
		op = GpuOp.WriteByteData(62, 16);
		TxResult txResult = target.Execute(in op);
		op = GpuOp.WriteByteData(16, byte.MaxValue);
		TxResult txResult2 = target.Execute(in op);
		op = GpuOp.WriteByteData(18, 1);
		TxResult txResult3 = target.Execute(in op);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fte(), txResult == TxResult.NotPermitted && txResult2 == TxResult.NotPermitted && txResult3 == TxResult.NotPermitted && world.Backend.CallCount == callCount, txResult.ToString() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL() + txResult2.ToString() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL() + txResult3);
		op = GpuOp.WriteByteData(16, 6);
		TxResult txResult4 = target.Execute(in op);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FtF(), txResult4 == TxResult.Ok && world.Backend.CallCount == callCount + 1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fpy() + txResult4);
		GpuQuad.TryParse(V1Quads[1], out var q);
		GpuAllowRow v1Row = new GpuAllowRow(q, GpuBusType.Amd, 85, RgbFamily.SapphireGpu, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EB(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), 0, 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eci());
		GpuAllowRow row2 = new GpuAllowRow(q, GpuBusType.Amd, 85, RgbFamily.SapphireGpu, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ed(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), 0, 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eci());
		GpuAllowRow row3 = found.Row with
		{
			Variant = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EB()
		};
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ftf(), !world.Family.Handles(v1Row) && !world.Family.Handles(row2) && !world.Family.Handles(row3) && world.Family.Handles(found.Row), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		World world2 = new World();
		GpuBusInfo bus = world2.Gpu(0, 7, V1Quads[1]);
		GuardedGpuI2c g = new GuardedGpuI2c(world2.Backend, bus, world2.Hold, world2.Clock);
		t.Throws<InvalidOperationException>(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FtG(), delegate
		{
			g.ForCandidate(v1Row);
		});
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ftg(), world2.Backend.CallCount == 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		bool A(byte reg, byte v)
		{
			SapphireV3WritePolicy sapphireV3WritePolicy5 = p;
			GpuOp op5 = GpuOp.WriteByteData(reg, v);
			return sapphireV3WritePolicy5.Allows(in op5);
		}
	}

	private static void Gv14Isolation(RgbTest t)
	{
		World world = new World();
		IRgbDevice rgbDevice = world.Device(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.evW());
		IRgbDevice rgbDevice2 = world.Device(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eWC(), 1, 5);
		int callCount = world.Backend.CallCount;
		world.Backend.StatusAt[callCount + 4] = -1;
		world.Apply(rgbDevice, world.Frame(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fbw()));
		t.Eq(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FtH(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fth(), world.Calls(callCount));
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FtI(), rgbDevice.Port.Health == DeviceHealthState.Active && RgbSelftestRunner.Capture.Count(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.QR() + rgbDevice.Id) == 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		bool ok = false;
		for (int i = 2; i <= 8; i++)
		{
			world.Clock.Advance(5001L);
			world.Backend.StatusAt[world.Backend.CallCount + 1] = -1;
			world.Apply(rgbDevice, world.Frame(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fbw()));
			if (i == 7)
			{
				ok = rgbDevice.Port.Health == DeviceHealthState.Active;
			}
		}
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fti(), ok, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Eq(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FtJ(), DeviceHealthState.Disabled, rgbDevice.Port.Health);
		t.Eq(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ftj(), 1, RgbSelftestRunner.Capture.Count(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.QR() + rgbDevice.Id));
		int callCount2 = world.Backend.CallCount;
		world.Apply(rgbDevice, world.Frame(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FEg()));
		world.Apply(rgbDevice, world.Off());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FtK(), world.Backend.CallCount == callCount2 && RgbSelftestRunner.Capture.Count(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.QR() + rgbDevice.Id) == 1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		int count = world.Writes.Count;
		world.Apply(rgbDevice2, world.Frame(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fbw()));
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ftk(), world.W(count) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FsQ() && rgbDevice2.Port.Health == DeviceHealthState.Active && world.Writes.Skip(count).All(((int Bus, string Text) x) => x.Bus == 5), world.W(count));
	}

	private static void Gv15Deny(RgbTest t)
	{
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FtL(), !GpuDenylist.Denies(40), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ftl(), GpuDenylist.Denies(80), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FtM(), GpuDenylist.Denies(85) && GpuDenylist.Denies(84) && GpuDenylist.Denies(86), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		World world = new World();
		Found found = world.Discover(world.Gpu(0, 3, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.evW()));
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ftm(), found.Ok && world.Backend.DeniedCount == 0 && world.Backend.CallsTo(40) == 10, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		SimGpuI2cBackend backend = world.Backend;
		GpuBusKey key = world.Backend.Buses[0].Key;
		GpuOp op = GpuOp.ReadByteData(0);
		int num = backend.Execute(key, 85, in op, new byte[1]);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FtN(), num != 0 && world.Backend.DeniedCount == 1 && world.Backend.CallsTo(85) == 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
	}

	private static void Gv16Dedupe(RgbTest t)
	{
		GpuQuad q;
		string[] value = new string[3]
		{
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.evR(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.evr(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.evR()
		}.Select((string s) => GpuQuad.TryFromPnp(s, out q) ? q.ToString() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZQ()).ToArray();
		t.Eq<string>(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ftn(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FtO(), string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET(), value));
		World world = new World();
		List<IRgbDevice> list = new List<IRgbDevice>
		{
			world.Device(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.evW()),
			world.Device(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eWC(), 1, 5)
		};
		int actual = world.Backend.Calls.Count(((GpuBusKey Key, byte Addr, GpuOpKind Kind, byte Reg, byte[] Data, int ReadLen) c) => c.Kind == GpuOpKind.ReadByteData && c.Reg == 0);
		t.Eq(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fto(), 2, actual);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FtP(), list[0].Id == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FTC() && list[1].Id == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ftp(), list[0].Id + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET() + list[1].Id);
		world.Apply(list[0], world.Frame(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fbw()));
		world.Apply(list[1], world.Frame(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FEg()));
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FtQ(), world.Writes.Count(((int Bus, string Text) x) => x.Bus == 3) == 5 && world.Writes.Count(((int Bus, string Text) x) => x.Bus == 5) == 5, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		World world2 = new World();
		GpuBusInfo bus = world2.Gpu(0, 3, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.evW(), chip: false);
		Found found = world2.Discover(bus);
		GpuBusInfo bus2 = world2.Gpu(2, 3, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.evW());
		int callCount = world2.Backend.CallCount;
		Found found2 = world2.Discover(bus2);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ftq(), !found.Ok && !found2.Ok && world2.Backend.CallCount == callCount && callCount == 1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.euO() + world2.Backend.CallCount);
		Found found3 = world2.Discover(world2.Gpu(1, 5, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eWC()));
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FtR(), found3.Ok, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
	}

	private static void Gv18OffThenStatic(RgbTest t)
	{
		World world = new World();
		IRgbDevice d = world.Device(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.evW());
		world.Apply(d, world.Frame(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fbw()));
		int count = world.Writes.Count;
		world.Apply(d, world.Off());
		t.Eq(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ftr(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FTU(), world.W(count));
		count = world.Writes.Count;
		world.Apply(d, world.Frame(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fbw()));
		t.Eq(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FtS(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FsQ(), world.W(count));
	}

	private static void Gv19Shadow(RgbTest t)
	{
		World world = new World();
		IRgbDevice rgbDevice = world.Device(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.evW());
		world.Apply(rgbDevice, world.Frame(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FEg()));
		t.Eq(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fts(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FtT(), world.W(0));
		int count = world.Writes.Count;
		world.Apply(rgbDevice, world.Frame(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FEg()));
		t.Eq(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ftt(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), world.W(count));
		count = world.Writes.Count;
		world.Apply(rgbDevice, world.Frame(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FtU()));
		t.Eq(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ftu(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FtV(), world.W(count));
		count = world.Writes.Count;
		rgbDevice.Reinit(RgbReinitReason.Resume);
		t.Eq(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ftv(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), world.W(count));
		world.Apply(rgbDevice, world.Frame(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FtU()));
		t.Eq(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FtW(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ftw(), world.W(count));
		count = world.Writes.Count;
		world.Apply(rgbDevice, world.Frame(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FtU()));
		t.Eq(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FtX(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), world.W(count));
		world.Hold.SetPolicy(RgbPolicy.HoldGame);
		rgbDevice.Reinit(RgbReinitReason.GameEdge);
		RgbOutput o = world.Frame(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FtU());
		count = world.Writes.Count;
		world.Apply(rgbDevice, o);
		t.Eq(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ftx(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ftw(), world.W(count));
		int callCount = world.Backend.CallCount;
		world.Apply(rgbDevice, o);
		rgbDevice.Apply(world.Frame(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fbw()));
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FtY(), world.Backend.CallCount == callCount && rgbDevice.Port.Health == DeviceHealthState.Active, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eVE() + (world.Backend.CallCount - callCount));
		world.Hold.SetPolicy(RgbPolicy.Animate);
		rgbDevice.Reinit(RgbReinitReason.GameEdge);
		count = world.Writes.Count;
		world.Apply(rgbDevice, world.Frame(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FtU()));
		t.Eq(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fty(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ftw(), world.W(count));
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
			world.Apply(rgbDevice, world.Frame(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FtU()));
			t.Eq(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FtZ() + reason.ToString().ToLowerInvariant(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ftw(), world.W(count));
		}
		World world2 = new World();
		IRgbDevice rgbDevice2 = world2.Device(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.evW());
		world2.Apply(rgbDevice2, world2.Frame(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fbw()));
		int count2 = world2.Writes.Count;
		world2.Apply(rgbDevice2, world2.Off());
		t.Eq(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ftz(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FTU(), world2.W(count2));
		rgbDevice2.Reinit(RgbReinitReason.Resume);
		count2 = world2.Writes.Count;
		world2.Apply(rgbDevice2, world2.Frame(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fbw()));
		t.Eq(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FUA(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FsQ(), world2.W(count2));
		World world3 = new World();
		IRgbDevice d = world3.Device(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.evW());
		world3.Apply(d, world3.Frame(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fbw()));
		world3.Apply(d, world3.Hw(HwMode.Rainbow, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FCe(), 50, 100));
		int count3 = world3.Writes.Count;
		world3.Apply(d, world3.Frame(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fbw()));
		t.Eq(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FUa(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FsQ(), world3.W(count3));
	}

	private static void Gv20Restore(RgbTest t)
	{
		t.Eq(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FUB(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fsm(), Ops(SapphireV3Seq.Restore(S(1, 6, 20, 10, 100, 64, 170, 0, 0))));
		t.Eq(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FUb(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FUC(), Ops(SapphireV3Seq.Restore(S(0, 0, 20, 10, 100, 64, 0, 0, 0))));
		t.Eq(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FUc(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FUD(), Ops(SapphireV3Seq.Restore(S(0, 6, 20, 10, 100, 64, 18, 52, 86))));
		t.Eq(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FUd(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FUE(), Ops(SapphireV3Seq.Restore(S(0, 2, 20, 0, 100, 64, 0, 0, 0))));
		t.Eq(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FUe(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), Ops(SapphireV3Seq.Restore(S(0, 9, 20, 10, 100, 64, 0, 0, 0))));
		t.Eq(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FUF(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), Ops(SapphireV3Seq.Restore(S(2, 6, 20, 10, 100, 64, 0, 0, 0))));
		t.Eq<string>(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FUf(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FUG(), Ops(SapphireV3Seq.Restore(S(0, 1, 20, 10, 100, 64, 0, 0, 0))) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ask() + Ops(SapphireV3Seq.Restore(S(0, 3, 20, 10, 100, 64, 0, 0, 0))));
		bool flag = true;
		for (int i = 0; i <= 2; i++)
		{
			for (int j = 0; j <= 10; j++)
			{
				byte[] array = new byte[10] { 0, 1, 5, 30, 31, 50, 51, 250, 251, 255 };
				foreach (byte b3 in array)
				{
					List<GpuOp> source = SapphireV3Seq.Restore(S((byte)i, (byte)j, b3, b3, b3, b3, b3, b3, b3));
					flag &= source.All((GpuOp o) => SapphireV3WritePolicy.Instance.Allows(in o));
				}
			}
		}
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FUg(), flag, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		World world = new World();
		IRgbDevice rgbDevice = world.Device(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.evW());
		world.Apply(rgbDevice, world.Frame(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fbw()));
		rgbDevice.Reinit(RgbReinitReason.ReOwn);
		int count = world.Writes.Count;
		world.Apply(rgbDevice, world.Frame(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fbw()));
		t.Eq(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FUH(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FsQ(), world.W(count));
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FUh(), rgbDevice is SapphireGpuDevice sapphireGpuDevice && sapphireGpuDevice.Snapshot.Mode == 6 && sapphireGpuDevice.Snapshot.B == byte.MaxValue, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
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
			GpuAllowRow row = new GpuAllowRow(q, GpuBusType.Amd, 85, RgbFamily.SapphireGpu, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EB(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), 0, 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eci());
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FUI() + text.Replace(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CU(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()).ToLowerInvariant(), GpuAllowlist.For(q, GpuBusType.Amd).Count == 0 && flag && !fam.Handles(row), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		}
		World world = new World();
		GpuBusInfo bus = world.Gpu(0, 9, V1Quads[1], chip: false);
		world.Backend.SetRegisters(bus.Key, 85);
		Found found = world.Discover(bus);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FUi(), (object)found.Row == null && world.Backend.CallCount == 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		int actual = GpuAllowlist.Rows.Count((GpuAllowRow r) => r.Family == RgbFamily.SapphireGpu && fam.Handles(r));
		t.Eq(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FUJ(), 28, actual);
	}

	private static void NeverSent(RgbTest t)
	{
		World world = new World();
		IRgbDevice rgbDevice = world.Device(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.evW());
		List<RgbOutput> list = new List<RgbOutput>
		{
			world.Off(),
			world.Frame(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.HG()),
			world.Off(),
			world.Frame(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FCe())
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
					list.Add(world.Hw(m, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FRb(), speed, bright));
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
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FUj(), flag && list2.Count > 100, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fls() + list2.Count);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FUK(), list2.All((string x) => x != _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fsm() && !x.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ggR(), StringComparison.Ordinal) && !x.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ggr(), StringComparison.Ordinal) && !x.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ggi(), StringComparison.Ordinal)), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FUk(), world.Backend.Calls.Skip(10).All(((GpuBusKey Key, byte Addr, GpuOpKind Kind, byte Reg, byte[] Data, int ReadLen) c) => c.Kind == GpuOpKind.WriteByteData), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FUL(), rgbDevice.Port.Health == DeviceHealthState.Active && RgbSelftestRunner.Capture.Count(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FUl() + rgbDevice.Id) == 0, string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BKs(), RgbSelftestRunner.Capture.Lines));
	}
}
