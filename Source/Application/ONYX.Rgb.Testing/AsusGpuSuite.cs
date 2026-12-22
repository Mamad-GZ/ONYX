using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ONYX.Rgb.Drivers;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.Rgb.Testing;

public sealed class AsusGpuSuite : IRgbSelftestSuite
{
	private sealed class World
	{
		public readonly RgbTrace Trace = new RgbTrace();

		public readonly FakeClock Clock = new FakeClock(1000000L);

		public readonly HoldGate Hold = new HoldGate();

		public readonly SimGpuI2cBackend Backend;

		public readonly GuardedGpuI2c G;

		public readonly GpuBusInfo Info;

		public readonly RgbDriverContext Ctx;

		public GpuIdentityChannel? Channel;

		public GpuI2cTarget? Target;

		public int Calls => Backend.CallCount;

		public int Writes => Backend.Calls.Count(((GpuBusKey Key, byte Addr, GpuOpKind Kind, byte Reg, byte[] Data, int ReadLen) c) => (uint)(c.Kind - 4) <= 4u);

		public World(string quad, GpuBusType type = GpuBusType.Nv, RgbPolicy policy = RgbPolicy.Animate)
		{
			GpuQuad.TryParse(quad, out var q);
			Backend = new SimGpuI2cBackend(Trace, type);
			Info = Backend.AddBus(0, 1, q);
			Hold.SetPolicy(policy);
			G = new GuardedGpuI2c(Backend, Info, Hold, Clock);
			Ctx = new RgbDriverContext
			{
				Clock = Clock,
				Host = ((type == GpuBusType.Amd) ? RgbHostKind.App : RgbHostKind.Helper),
				Hold = Hold
			};
			RgbLog.ResetLatchesForTest();
			RgbSelftestRunner.Capture.Clear();
		}

		public GpuAllowRow Row(IGpuFamily fam)
		{
			return GpuAllowlist.For(Info.Quad, Info.Key.Type).First(fam.Handles);
		}

		public string Id(byte addr)
		{
			if (Info.Key.Type != 0)
			{
				return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EQ() + Info.Quad.ToString().ToLowerInvariant() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CU() + Info.Key.BusNumber;
			}
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eq() + Info.Quad.ToString().ToLowerInvariant() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gfq() + addr.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ER());
		}

		public string CandidateId(byte addr)
		{
			return ((Info.Key.Type == GpuBusType.Nv) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eq() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EQ()) + Info.Quad.ToString().ToLowerInvariant() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CU() + addr.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ER());
		}

		public IRgbDevice? Discover(IGpuFamily fam, bool passPolicy = true)
		{
			GpuAllowRow gpuAllowRow = Row(fam);
			Channel = G.ForCandidate(gpuAllowRow);
			if (!fam.Identify(Channel, gpuAllowRow, Ctx, out object facts))
			{
				return null;
			}
			AsusGpuBindFacts asusGpuBindFacts = (AsusGpuBindFacts)facts;
			Target = G.Bind(Channel, Id(gpuAllowRow.Addr7), asusGpuBindFacts.Caps, passPolicy ? asusGpuBindFacts.Policy : null);
			return fam.Bind(Target, gpuAllowRow, facts, Ctx);
		}

		public byte[] Legacy(byte addr)
		{
			byte[] array = Backend.SetRegisters(Info.Key, addr);
			array[32] = 21;
			array[33] = 137;
			return array;
		}

		public List<string> OpsFrom(int from)
		{
			return Backend.Calls.Skip(from).Select(Render).ToList();
		}

		public int FailNext(int k)
		{
			int num = Backend.CallCount + k;
			Backend.StatusAt[num] = -1;
			return num;
		}
	}

	private sealed class SimEne
	{
		public readonly byte[] Mem = new byte[65536];

		public readonly List<long> Stamps = new List<long>();

		public readonly byte[] Ramp = new byte[16];

		public int Ptr;

		public int Seen;

		public Action<int>? OnCall;

		private readonly World _w;

		public SimEne(World w, int leds = 22, string version = "AUMA0-E6K5-0107", bool micron = false)
		{
			_w = w;
			for (int i = 0; i < 16; i++)
			{
				Ramp[i] = (byte)i;
			}
			byte[] bytes = Encoding.ASCII.GetBytes(version);
			Array.Copy(bytes, 0, Mem, 4096, Math.Min(bytes.Length, 15));
			if (micron)
			{
				byte[] bytes2 = Encoding.ASCII.GetBytes(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gfR());
				Array.Copy(bytes2, 0, Mem, 4144, bytes2.Length);
			}
			Mem[7171] = (byte)leds;
			Mem[7195] = 130;
			w.Backend.Responders[(w.Info.Key, 103)] = Respond;
		}

		private int Respond(in GpuOp op, Span<byte> into)
		{
			Seen++;
			Stamps.Add(_w.Clock.NowMs);
			OnCall?.Invoke(Seen);
			ReadOnlySpan<byte> span = op.Data.Span;
			switch (op.Kind)
			{
			case GpuOpKind.ReadByte:
				into[0] = 0;
				return 0;
			case GpuOpKind.ReadByteData:
				if (op.Reg == 129)
				{
					into[0] = Mem[Ptr];
					Ptr = (Ptr + 1) & 0xFFFF;
					return 0;
				}
				if (op.Reg >= 160 && op.Reg <= 175)
				{
					into[0] = Ramp[op.Reg - 160];
					return 0;
				}
				if (op.Reg == 0)
				{
					into[0] = 0;
					return 0;
				}
				break;
			case GpuOpKind.WriteWordData:
				if (op.Reg == 0)
				{
					Ptr = (span[0] << 8) | span[1];
					return 0;
				}
				break;
			case GpuOpKind.WriteByteData:
				if (op.Reg == 1)
				{
					Mem[Ptr] = span[0];
					Ptr = (Ptr + 1) & 0xFFFF;
					return 0;
				}
				break;
			case GpuOpKind.WriteSmbusBlock:
				if (op.Reg == 3)
				{
					ReadOnlySpan<byte> readOnlySpan = span;
					for (int i = 0; i < readOnlySpan.Length; i++)
					{
						byte b = readOnlySpan[i];
						Mem[Ptr] = b;
						Ptr = (Ptr + 1) & 0xFFFF;
					}
					return 0;
				}
				break;
			}
			return -1;
		}
	}

	private const string NvLegacy29 = "10DE:1B06:1043:85E4";

	private const string NvLegacy2A = "10DE:1E07:1043:866A";

	private const string NvOutlier2489 = "10DE:2489:1043:87C6";

	private const string NvEne = "10DE:2684:1043:889C";

	private const string AmdLegacy2A = "1002:731F:1043:04E2";

	private const string AmdLegacy29 = "1002:67DF:1043:0517";

	private const string AmdEne = "1002:744C:1043:0506";

	private static readonly AsusAuraGpuFamily Aura = new AsusAuraGpuFamily();

	private static readonly AsusEneGpuFamily Ene = new AsusEneGpuFamily();

	private static readonly RgbOutput OffOut = new RgbOutput
	{
		Kind = RgbOutputKind.Off,
		Revision = 1L
	};

	public string Name => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eWu();

	public int Order => 40;

	public RgbHostKind Host => RgbHostKind.Helper;

	public void Run(RgbTest t)
	{
		Families(t);
		LegacyVectors(t);
		LegacyNegatives(t);
		EneStageA(t);
		EneStageB(t);
		EneOutputs(t);
		EneRefusals(t);
		FailureIsolation(t);
		HoldMapping(t);
		AdlVectors(t);
		CapsAndMath(t);
		Pacing(t);
	}

	private static string Render((GpuBusKey Key, byte Addr, GpuOpKind Kind, byte Reg, byte[] Data, int ReadLen) c)
	{
		return c.Kind switch
		{
			GpuOpKind.ReadByte => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eWV(), 
			GpuOpKind.ReadByteData => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eWv() + c.Reg.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dt()), 
			GpuOpKind.WriteByteData => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eWW() + c.Reg.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dt()) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET() + RgbTest.ToHex(c.Data), 
			GpuOpKind.WriteWordData => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eWw() + c.Reg.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dt()) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET() + RgbTest.ToHex(c.Data), 
			GpuOpKind.WriteSmbusBlock => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eWX() + c.Reg.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dt()) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET() + c.Data.Length.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dt()) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET() + RgbTest.ToHex(c.Data), 
			_ => c.Kind.ToString() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET() + c.Reg.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dt()), 
		};
	}

	private static string P(int reg)
	{
		return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eWx() + (reg >> 8).ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dt()) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET() + (reg & 0xFF).ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dt());
	}

	private static string B(int v)
	{
		return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eWY() + v.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dt());
	}

	private static string K(params byte[] d)
	{
		return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eWy() + d.Length.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dt()) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET() + RgbTest.ToHex(d);
	}

	private static string L(int reg, int v)
	{
		return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eWW() + reg.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dt()) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET() + v.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dt());
	}

	private static List<string> Seq(params string[] s)
	{
		return s.ToList();
	}

	private static List<string> ModeSeq(int mode, int speed, int dir)
	{
		return Seq(P(32801), B(mode), P(32802), B(speed), P(32803), B(dir), P(32928), B(1), P(32800), B(0), P(32928), B(1));
	}

	private static void SeqEq(RgbTest t, string row, List<string> expected, List<string> actual)
	{
		t.Check(row, expected.SequenceEqual(actual), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eWZ() + string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qg(), expected) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Qw() + string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qg(), actual) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cY());
	}

	private static RgbOutput Hw(HwMode mode, Rgb8 c, int speed, int bright, long rev = 1L, int zones = 1)
	{
		RgbHwIntent[] array = new RgbHwIntent[zones];
		for (int i = 0; i < zones; i++)
		{
			array[i] = new RgbHwIntent(mode, c, speed, bright);
		}
		return new RgbOutput
		{
			Kind = RgbOutputKind.Hw,
			Hw = array,
			Revision = rev
		};
	}

	private static RgbOutput Frame(bool streaming, params Rgb8[] leds)
	{
		return new RgbOutput
		{
			Kind = RgbOutputKind.Frame,
			Frame = leds,
			Streaming = streaming,
			Revision = 1L
		};
	}

	private static RgbOutput Solid(bool streaming, int n, Rgb8 c)
	{
		Rgb8[] array = new Rgb8[n];
		Array.Fill(array, c);
		return Frame(streaming, array);
	}

	private static List<string> EneStageBOps()
	{
		List<string> list = new List<string>();
		int[] array = new int[2] { 4144, 4096 };
		foreach (int num in array)
		{
			for (int j = 0; j < 16; j++)
			{
				list.Add(P(num + j));
				list.Add(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eWz());
			}
		}
		for (int k = 0; k < 64; k++)
		{
			list.Add(P(7168 + k));
			list.Add(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eWz());
		}
		return list;
	}

	private static List<string> EneStageAOps(bool fallback)
	{
		List<string> list = new List<string> { _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eWV() };
		if (fallback)
		{
			list.Add(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ewA());
		}
		for (int i = 0; i < 16; i++)
		{
			list.Add(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eWv() + (160 + i).ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dt()));
		}
		return list;
	}

	private static (World W, SimEne Sim, AsusEneGpuDevice Dev) EneReady(string quad = "10DE:2684:1043:889C", GpuBusType type = GpuBusType.Nv, int leds = 22)
	{
		World world = new World(quad, type);
		SimEne item = new SimEne(world, leds, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ewa());
		AsusEneGpuDevice item2 = (AsusEneGpuDevice)world.Discover(Ene);
		world.Clock.Advance(1000L);
		return (W: world, Sim: item, Dev: item2);
	}

	private static (World W, AsusAuraGpuDevice Dev) LegacyReady(string quad, byte addr, GpuBusType type = GpuBusType.Nv)
	{
		World world = new World(quad, type);
		world.Legacy(addr);
		AsusAuraGpuDevice item = (AsusAuraGpuDevice)world.Discover(Aura);
		return (W: world, Dev: item);
	}

	private static void Families(RgbTest t)
	{
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ewB(), RgbFamilyRegistry.Gpu.Any((IGpuFamily f) => f is AsusAuraGpuFamily), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ewb(), RgbFamilyRegistry.Gpu.Any((IGpuFamily f) => f is AsusEneGpuFamily), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		GpuAllowRow row = GpuAllowlist.For(new World(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ewC()).Info.Quad, GpuBusType.Nv).Single();
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ewc(), Aura.Handles(row) && !Ene.Handles(row), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		GpuAllowRow row2 = GpuAllowlist.For(new World(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ewD()).Info.Quad, GpuBusType.Nv).Single();
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ewd(), Ene.Handles(row2) && !Aura.Handles(row2), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		World world = new World(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ewE());
		IReadOnlyList<GpuAllowRow> readOnlyList = GpuAllowlist.For(world.Info.Quad, GpuBusType.Nv);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ewe(), readOnlyList.Count == 1 && readOnlyList[0].Addr7 == 42 && Aura.Handles(readOnlyList[0]) && !Ene.Handles(readOnlyList[0]), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		byte[] array = world.Backend.SetRegisters(world.Info.Key, 42);
		IRgbDevice rgbDevice = world.Discover(Aura);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ewF(), rgbDevice == null && world.Backend.CallsTo(103) == 0 && world.Writes == 0 && world.Calls == 1 && array[32] == 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
	}

	private static void LegacyVectors(RgbTest t)
	{
		var (world, asusAuraGpuDevice) = LegacyReady(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ewC(), 41);
		SeqEq(t, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ewf(), Seq(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ewG(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ewg()), world.OpsFrom(0));
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ewH(), world.Writes == 0 && asusAuraGpuDevice.Port.Health == DeviceHealthState.Identified, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ewh(), world.Backend.Calls.All(((GpuBusKey Key, byte Addr, GpuOpKind Kind, byte Reg, byte[] Data, int ReadLen) c) => c.Addr == 41 && c.ReadLen == 1), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ewI(), asusAuraGpuDevice.Family == RgbFamily.AsusAuraGpu && asusAuraGpuDevice.Bus == RgbBusKind.NvI2c && asusAuraGpuDevice.Brand == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.LA() && asusAuraGpuDevice.Zones.Count == 1 && asusAuraGpuDevice.Zones[0].LedCount == 1 && asusAuraGpuDevice.Zones[0].Kind == RgbZoneKind.GpuZone && asusAuraGpuDevice.Id == world.Id(41) && asusAuraGpuDevice.FieldLine.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ewi(), StringComparison.Ordinal), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		int calls = world.Calls;
		asusAuraGpuDevice.Apply(Hw(HwMode.Breath, new Rgb8(byte.MaxValue, 128, 0), 50, 50, 1L));
		SeqEq(t, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ewJ(), Seq(L(7, 2), L(4, 128), L(5, 64), L(6, 0)), world.OpsFrom(calls));
		asusAuraGpuDevice.Reinit(RgbReinitReason.Resume);
		calls = world.Calls;
		asusAuraGpuDevice.Apply(OffOut);
		SeqEq(t, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ewj(), Seq(L(4, 0), L(5, 0), L(6, 0), L(7, 1)), world.OpsFrom(calls));
		calls = world.Calls;
		asusAuraGpuDevice.Apply(OffOut);
		t.Eq(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ewK(), 0, world.Calls - calls);
		calls = world.Calls;
		asusAuraGpuDevice.Apply(Hw(HwMode.Rainbow, new Rgb8(1, 2, 3), 80, 100, 1L));
		SeqEq(t, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ewk(), Seq(L(7, 4)), world.OpsFrom(calls));
		calls = world.Calls;
		asusAuraGpuDevice.Apply(Hw(HwMode.Cycle, new Rgb8(1, 2, 3), 10, 100, 1L));
		t.Eq(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ewL(), 0, world.Calls - calls);
		var (world2, asusAuraGpuDevice2) = LegacyReady(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ewl(), 42);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ewM(), world2.Backend.Calls.Count == 2 && IsRbd(world2.Backend.Calls[0], 42, 32) && IsRbd(world2.Backend.Calls[1], 42, 33), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		calls = world2.Calls;
		asusAuraGpuDevice2.Apply(Frame(false, new Rgb8(18, 52, 86)));
		SeqEq(t, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ewm(), Seq(L(7, 1), L(4, 18), L(5, 52), L(6, 86)), world2.OpsFrom(calls));
		calls = world2.Calls;
		asusAuraGpuDevice2.Apply(Frame(false, new Rgb8(18, 52, 86)));
		t.Eq(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ewN(), 0, world2.Calls - calls);
		calls = world2.Calls;
		asusAuraGpuDevice2.Apply(Hw(HwMode.Static, new Rgb8(18, 52, 153), 50, 100, 1L));
		SeqEq(t, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ewn(), Seq(L(6, 153)), world2.OpsFrom(calls));
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ewO(), !world.Backend.Calls.Concat(world2.Backend.Calls).Any(((GpuBusKey Key, byte Addr, GpuOpKind Kind, byte Reg, byte[] Data, int ReadLen) c) => c.Kind == GpuOpKind.WriteByteData && c.Reg == 14), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ewo(), world.Backend.Calls.Skip(2).All(((GpuBusKey Key, byte Addr, GpuOpKind Kind, byte Reg, byte[] Data, int ReadLen) c) => c.Kind == GpuOpKind.WriteByteData) && world2.Backend.Calls.Skip(2).All(((GpuBusKey Key, byte Addr, GpuOpKind Kind, byte Reg, byte[] Data, int ReadLen) c) => c.Kind == GpuOpKind.WriteByteData), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
	}

	private static void LegacyNegatives(RgbTest t)
	{
		World world = new World(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ewC());
		world.Legacy(41)[32] = 20;
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ewP(), world.Discover(Aura) == null && world.Channel.State == DeviceHealthState.Rejected && world.Calls == 1 && world.Writes == 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Eq(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ewp(), 1, RgbSelftestRunner.Capture.Count(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.QQ() + world.CandidateId(41)));
		string row = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ewQ();
		GpuIdentityChannel? channel = world.Channel;
		GpuOp op = GpuOp.ReadByteData(33);
		t.Check(row, channel.Execute(in op, new byte[1]) == TxResult.DeviceDisabled && world.Calls == 1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		World world2 = new World(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ewC());
		world2.Legacy(41)[33] = 136;
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ewq(), world2.Discover(Aura) == null && world2.Calls == 2 && world2.Writes == 0 && world2.Channel.State == DeviceHealthState.Rejected, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		World world3 = new World(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ewC());
		world3.Legacy(41);
		world3.Backend.StatusNext[(world3.Info.Key, 41)] = new Queue<int>(new int[1] { -1 });
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ewR(), world3.Discover(Aura) == null && world3.Calls == 1 && world3.Writes == 0 && world3.Channel.State == DeviceHealthState.Rejected, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		World item = LegacyReady(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ewC(), 41).W;
		GpuI2cTarget target = item.Target;
		int calls = item.Calls;
		string row2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ewr();
		op = GpuOp.WriteByteData(12, 1);
		t.Check(row2, target.Execute(in op) != 0 && item.Calls == calls, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		string row3 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ewS();
		op = GpuOp.WriteByteData(7, 0);
		t.Check(row3, target.Execute(in op) != 0 && item.Calls == calls, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		string row4 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ews();
		op = GpuOp.WriteByteData(7, 3);
		t.Check(row4, target.Execute(in op) != 0 && item.Calls == calls, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		string row5 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ewT();
		op = GpuOp.WriteByteData(14, 1);
		t.Check(row5, target.Execute(in op) != 0 && item.Calls == calls, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		string row6 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ewt();
		op = GpuOp.WriteByteData(8, 1);
		t.Check(row6, target.Execute(in op) != 0 && item.Calls == calls, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		string row7 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ewU();
		op = GpuOp.WriteByteData(7, 4);
		t.Check(row7, target.Execute(in op) == TxResult.Ok && item.Calls == calls + 1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		World world4 = new World(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ewC());
		world4.Legacy(41);
		IRgbDevice rgbDevice = world4.Discover(Aura, passPolicy: false);
		int calls2 = world4.Calls;
		rgbDevice.Apply(Hw(HwMode.Static, new Rgb8(9, 9, 9), 0, 100, 1L));
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ewu(), rgbDevice.Port.Health == DeviceHealthState.Disabled && world4.Calls == calls2 && world4.Writes == 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
	}

	private static void EneStageA(RgbTest t)
	{
		World item = EneReady(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ewD()).W;
		SeqEq(t, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ewV(), EneStageAOps(fallback: false), item.OpsFrom(0).Take(17).ToList());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ewv(), item.Backend.Calls.Take(17).All(((GpuBusKey Key, byte Addr, GpuOpKind Kind, byte Reg, byte[] Data, int ReadLen) c) => (uint)c.Kind <= 1u), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		World world = new World(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ewD());
		new SimEne(world, 22, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ewa());
		world.Backend.StatusNext[(world.Info.Key, 103)] = new Queue<int>(new int[1] { -1 });
		AsusEneGpuDevice asusEneGpuDevice = (AsusEneGpuDevice)world.Discover(Ene);
		SeqEq(t, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ewW(), EneStageAOps(fallback: true), world.OpsFrom(0).Take(18).ToList());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eww(), asusEneGpuDevice != null && asusEneGpuDevice.LedCount == 22 && asusEneGpuDevice.Port.Health == DeviceHealthState.Active, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		World world2 = new World(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ewD());
		new SimEne(world2, 22, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ewa());
		world2.Backend.StatusNext[(world2.Info.Key, 103)] = new Queue<int>(new int[2] { -1, -1 });
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ewX(), world2.Discover(Ene) == null && world2.Calls == 2 && world2.Writes == 0 && world2.Channel.State == DeviceHealthState.Rejected, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		World world3 = new World(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ewD());
		new SimEne(world3, 22, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ewa()).Ramp[3] = 7;
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ewx(), world3.Discover(Ene) == null && world3.Calls == 5 && world3.Writes == 0 && world3.Channel.State == DeviceHealthState.Rejected, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Eq(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ewY(), 1, RgbSelftestRunner.Capture.Count(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.QQ() + world3.CandidateId(103)));
		World world4 = new World(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ewD());
		new SimEne(world4, 22, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ewa());
		world4.Backend.StatusAt[9] = -1;
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ewy(), world4.Discover(Ene) == null && world4.Calls == 9 && world4.Writes == 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
	}

	private static void EneStageB(RgbTest t)
	{
		var (world, _, asusEneGpuDevice) = EneReady(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ewD());
		SeqEq(t, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ewZ(), EneStageBOps(), world.OpsFrom(17));
		t.Eq(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ewz(), 209, world.Calls);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eXA(), asusEneGpuDevice.LedCount == 22 && asusEneGpuDevice.Version == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ewa() && asusEneGpuDevice.Zones.Count == 22 && asusEneGpuDevice.Zones.All((RgbZone z) => z.Kind == RgbZoneKind.GpuZone && z.LedCount == 1 && z.Group == RgbGroup.Gpu) && !asusEneGpuDevice.Caps.ReadOnly, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eXa(), world.Backend.Calls.Where(((GpuBusKey Key, byte Addr, GpuOpKind Kind, byte Reg, byte[] Data, int ReadLen) c) => c.Kind != 0 && c.Kind != GpuOpKind.ReadByteData).All(((GpuBusKey Key, byte Addr, GpuOpKind Kind, byte Reg, byte[] Data, int ReadLen) c) => c.Kind == GpuOpKind.WriteWordData && c.Reg == 0), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		GpuOp gpuOp = AsusEneGpuDevice.Pointer(4096);
		ReadOnlyMemory<byte> data = gpuOp.Data;
		byte num = data.Span[0];
		data = gpuOp.Data;
		int num2 = num | (data.Span[1] << 8);
		string row = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eXB();
		data = gpuOp.Data;
		t.Check(row, RgbTest.ToHex(data.Span) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eXb() && num2 == 16, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eXC(), asusEneGpuDevice.FieldLine.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ewa(), StringComparison.Ordinal) && asusEneGpuDevice.FieldLine.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eXc(), StringComparison.Ordinal) && asusEneGpuDevice.FieldLine.Contains(world.Info.Quad.ToString(), StringComparison.Ordinal), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Eq(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eXD(), DeviceHealthState.Active, asusEneGpuDevice.Port.Health);
		World world2 = new World(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ewD());
		new SimEne(world2, 22, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ewa(), micron: true);
		AsusEneGpuDevice asusEneGpuDevice2 = (AsusEneGpuDevice)world2.Discover(Ene);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eXd(), asusEneGpuDevice2.Port.Health == DeviceHealthState.Disabled && asusEneGpuDevice2.LedCount == 0 && asusEneGpuDevice2.Caps.ReadOnly && world2.Calls == 49 && !world2.OpsFrom(0).Contains(P(4096)), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Eq(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eXE(), 1, RgbSelftestRunner.Capture.Count(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.QR() + world2.Id(103)));
		int calls = world2.Calls;
		asusEneGpuDevice2.Apply(OffOut);
		asusEneGpuDevice2.Apply(Solid(streaming: true, 22, new Rgb8(1, 2, 3)));
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eXe(), world2.Calls == calls && world2.Backend.Calls.All(((GpuBusKey Key, byte Addr, GpuOpKind Kind, byte Reg, byte[] Data, int ReadLen) c) => (uint)c.Kind <= 1u || (c.Kind == GpuOpKind.WriteWordData && c.Reg == 0)), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		World world3 = new World(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ewD());
		new SimEne(world3, 22, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eXF());
		AsusEneGpuDevice asusEneGpuDevice3 = (AsusEneGpuDevice)world3.Discover(Ene);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eXf(), asusEneGpuDevice3.Port.Health == DeviceHealthState.Disabled && world3.Calls == 81 && !world3.OpsFrom(0).Contains(P(7168)), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eXG(), RgbSelftestRunner.Capture.Count(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eXg() + world3.Info.Quad) == 1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		int[] array = new int[2] { 0, 31 };
		for (int i = 0; i < array.Length; i++)
		{
			int leds = array[i];
			World world4 = new World(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ewD());
			new SimEne(world4, leds, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ewa());
			AsusEneGpuDevice asusEneGpuDevice4 = (AsusEneGpuDevice)world4.Discover(Ene);
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eXH() + leds + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eXh(), asusEneGpuDevice4.Port.Health == DeviceHealthState.Disabled && asusEneGpuDevice4.Zones.Count == 0 && world4.Calls == 209 && world4.Writes == 96, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		}
		World world5 = new World(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ewD());
		new SimEne(world5, 22, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ewa());
		world5.Backend.StatusAt[29] = -1;
		AsusEneGpuDevice asusEneGpuDevice5 = (AsusEneGpuDevice)world5.Discover(Ene);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eXI(), asusEneGpuDevice5.Port.Health == DeviceHealthState.Disabled && world5.Calls == 29, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		asusEneGpuDevice5.Apply(OffOut);
		t.Eq(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eXi(), 29, world5.Calls);
		World world6 = new World(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ewD());
		new SimEne(world6, 22, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ewa());
		AsusEneGpuDevice asusEneGpuDevice6 = (AsusEneGpuDevice)world6.Discover(Ene, passPolicy: false);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eXJ(), asusEneGpuDevice6.Port.Health == DeviceHealthState.Disabled && world6.Calls == 17 && world6.Writes == 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		World g = new World(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ewD());
		new SimEne(g, 22, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ewa()).OnCall = delegate(int n)
		{
			if (n == 37)
			{
				g.Hold.SetPolicy(RgbPolicy.HoldGame);
			}
		};
		AsusEneGpuDevice asusEneGpuDevice7 = (AsusEneGpuDevice)g.Discover(Ene);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eXj(), asusEneGpuDevice7.Port.Health != DeviceHealthState.Disabled && g.Calls > 37, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		World world7 = new World(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ewD(), GpuBusType.Nv, RgbPolicy.HoldNoLease);
		new SimEne(world7, 22, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ewa());
		AsusEneGpuDevice asusEneGpuDevice8 = (AsusEneGpuDevice)world7.Discover(Ene);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eXK(), asusEneGpuDevice8.LedCount == 22 && asusEneGpuDevice8.Port.Health == DeviceHealthState.Active, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		world7.Clock.Advance(1000L);
		int calls2 = world7.Calls;
		asusEneGpuDevice8.Apply(OffOut);
		t.Eq(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eXk(), 0, world7.Calls - calls2);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eXL(), asusEneGpuDevice8.Port.BeginBurst(1L), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		asusEneGpuDevice8.Apply(OffOut);
		asusEneGpuDevice8.Port.EndBurst();
		SeqEq(t, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eXl(), ModeSeq(0, 0, 0), world7.OpsFrom(calls2));
	}

	private static void EneOutputs(RgbTest t)
	{
		(World W, SimEne Sim, AsusEneGpuDevice Dev) tuple = EneReady(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ewD(), GpuBusType.Nv, 2);
		World item = tuple.W;
		SimEne item2 = tuple.Sim;
		AsusEneGpuDevice item3 = tuple.Dev;
		int calls = item.Calls;
		item3.Apply(Frame(true, new Rgb8(byte.MaxValue, 128, 0), new Rgb8(16, 32, 48)));
		SeqEq(t, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eXM(), Seq(P(32800), B(1), P(32928), B(1), P(33024), K(255, 0, 128), P(33027), K(16, 48, 32)), item.OpsFrom(calls));
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eXm(), RgbTest.ToHex(item2.Mem.AsSpan(33024, 6)) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eXN() && item2.Mem[32800] == 1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Eq(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eXn(), DeviceHealthState.Active, item3.Port.Health);
		calls = item.Calls;
		item3.Apply(Frame(true, new Rgb8(byte.MaxValue, 128, 0), new Rgb8(16, 32, 48)));
		t.Eq(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eXO(), 0, item.Calls - calls);
		calls = item.Calls;
		item3.Apply(Frame(true, new Rgb8(byte.MaxValue, 0, 0), new Rgb8(16, 32, 48)));
		SeqEq(t, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eXo(), Seq(P(33024), K(255, 0, 0)), item.OpsFrom(calls));
		List<(GpuBusKey Key, byte Addr, GpuOpKind Kind, byte Reg, byte[] Data, int ReadLen)> calls2 = item.Backend.Calls;
		(GpuBusKey, byte, GpuOpKind, byte, byte[], int) tuple2 = calls2[calls2.Count - 1];
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eXP(), tuple2.Item3 == GpuOpKind.WriteSmbusBlock && tuple2.Item4 == 3 && RgbTest.ToHex(tuple2.Item5) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eXp(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		(GpuBusKey, byte, GpuOpKind, byte, byte[], int) tuple3 = item.Backend.Calls.First(((GpuBusKey Key, byte Addr, GpuOpKind Kind, byte Reg, byte[] Data, int ReadLen) c) => c.Kind == GpuOpKind.WriteWordData && RgbTest.ToHex(c.Data) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eYi());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eXQ(), tuple3.Item4 == 0 && tuple3.Item5.Length == 2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		calls = item.Calls;
		item3.Apply(Hw(HwMode.Rainbow, Rgb8.Black, 100, 100, 1L, 2));
		SeqEq(t, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eXq(), ModeSeq(5, 0, 0), item.OpsFrom(calls));
		(World W, SimEne Sim, AsusEneGpuDevice Dev) tuple4 = EneReady(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ewD());
		World item4 = tuple4.W;
		AsusEneGpuDevice item5 = tuple4.Dev;
		calls = item4.Calls;
		item5.WriteModeSequence(5, 2, 1);
		SeqEq(t, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eXR(), ModeSeq(5, 2, 1), item4.OpsFrom(calls));
		(World W, SimEne Sim, AsusEneGpuDevice Dev) tuple5 = EneReady(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ewD(), GpuBusType.Nv, 1);
		World item6 = tuple5.W;
		SimEne item7 = tuple5.Sim;
		AsusEneGpuDevice item8 = tuple5.Dev;
		calls = item6.Calls;
		item8.Apply(Hw(HwMode.Static, new Rgb8(200, 100, 50), 50, 50, 1L));
		List<string> list = ModeSeq(1, 0, 0);
		list.AddRange(Seq(P(33120), K(100, 25, 50), P(32928), B(1)));
		SeqEq(t, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eXr(), list, item6.OpsFrom(calls));
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eXS(), RgbTest.ToHex(item7.Mem.AsSpan(33120, 3)) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eXs() && item7.Mem[32801] == 1 && item7.Mem[32928] == 1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		calls = item6.Calls;
		item8.Apply(Hw(HwMode.Static, new Rgb8(200, 100, 50), 50, 50, 1L));
		t.Eq(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eXT(), 0, item6.Calls - calls);
		calls = item6.Calls;
		item8.Apply(Frame(false, new Rgb8(100, 50, 25)));
		t.Eq(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eXt(), 0, item6.Calls - calls);
		(World W, SimEne Sim, AsusEneGpuDevice Dev) tuple6 = EneReady(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ewD());
		World item9 = tuple6.W;
		AsusEneGpuDevice item10 = tuple6.Dev;
		calls = item9.Calls;
		item10.Apply(OffOut);
		SeqEq(t, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eXU(), ModeSeq(0, 0, 0), item9.OpsFrom(calls));
		calls = item9.Calls;
		item10.Apply(OffOut);
		t.Eq(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eXu(), 0, item9.Calls - calls);
		item10.Reinit(RgbReinitReason.Resume);
		calls = item9.Calls;
		item10.Apply(OffOut);
		SeqEq(t, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eXV(), ModeSeq(0, 0, 0), item9.OpsFrom(calls));
		item9.Clock.Advance(1000L);
		calls = item9.Calls;
		item10.Apply(Hw(HwMode.Breath, new Rgb8(16, 32, 48), 50, 100, 1L, 22));
		List<string> actual = item9.OpsFrom(calls);
		List<string> list2 = ModeSeq(2, 2, 0);
		for (int i = 0; i < 22; i++)
		{
			list2.Add(P(33120 + 3 * i));
			list2.Add(K(16, 48, 32));
		}
		list2.Add(P(32928));
		list2.Add(B(1));
		SeqEq(t, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eXv(), list2, actual);
		item9.Clock.Advance(1000L);
		calls = item9.Calls;
		item10.Apply(Hw(HwMode.Cycle, new Rgb8(16, 32, 48), 0, 100, 1L, 22));
		SeqEq(t, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eXW(), ModeSeq(4, 4, 0), item9.OpsFrom(calls));
		calls = item9.Calls;
		item10.Apply(Hw(HwMode.Breath, new Rgb8(16, 32, 48), 50, 100, 1L, 22));
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eXw(), item9.OpsFrom(calls).SequenceEqual(ModeSeq(2, 2, 0)), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		(World W, SimEne Sim, AsusEneGpuDevice Dev) tuple7 = EneReady(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ewD(), GpuBusType.Nv, 2);
		World item11 = tuple7.W;
		SimEne item12 = tuple7.Sim;
		AsusEneGpuDevice item13 = tuple7.Dev;
		RgbOutput rgbOutput = new RgbOutput()
		{
			Kind = RgbOutputKind.Hw,
			Hw = new RgbHwIntent[2]
		{
			new RgbHwIntent(HwMode.Static, new Rgb8(byte.MaxValue, byte.MaxValue, byte.MaxValue), 0, 100),
			new RgbHwIntent(HwMode.Off, Rgb8.Black, 0, 0)
		}
		};
		RgbOutput output = rgbOutput;
		item13.Apply(output);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eXX(), RgbTest.ToHex(item12.Mem.AsSpan(33120, 6)) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eXx(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		calls = item11.Calls;
		item13.Apply(Frame(true, new Rgb8(1, 1, 1)));
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eXY(), item11.Calls == calls && RgbSelftestRunner.Capture.Count(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eXy()) == 1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		List<(GpuBusKey, byte, GpuOpKind, byte, byte[], int)> list3 = item.Backend.Calls.Concat(item4.Backend.Calls).Concat(item6.Backend.Calls).Concat(item9.Backend.Calls)
			.Concat(item11.Backend.Calls)
			.ToList();
		bool flag = false;
		for (int j = 0; j + 1 < list3.Count; j++)
		{
			if (list3[j].Item3 == GpuOpKind.WriteWordData && list3[j].Item4 == 0)
			{
				int num = (list3[j].Item5[0] << 8) | list3[j].Item5[1];
				(GpuBusKey, byte, GpuOpKind, byte, byte[], int) tuple8 = list3[j + 1];
				if (num == 32928 && tuple8.Item3 == GpuOpKind.WriteByteData && tuple8.Item5[0] == 170)
				{
					flag = true;
				}
				if ((uint)(num - 33016) <= 1u)
				{
					flag = true;
				}
				if (tuple8.Item3 == GpuOpKind.WriteSmbusBlock && num <= 32928 && 32928 < num + tuple8.Item5.Length)
				{
					flag = true;
				}
			}
		}
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eXZ(), !flag, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eXz(), EveryDataOpPaired(list3), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
	}

	private static bool IsRbd((GpuBusKey Key, byte Addr, GpuOpKind Kind, byte Reg, byte[] Data, int ReadLen) c, byte addr, byte reg)
	{
		if (c.Addr == addr && c.Kind == GpuOpKind.ReadByteData && c.Reg == reg)
		{
			return c.ReadLen == 1;
		}
		return false;
	}

	private static bool EveryDataOpPaired(List<(GpuBusKey Key, byte Addr, GpuOpKind Kind, byte Reg, byte[] Data, int ReadLen)> calls)
	{
		for (int i = 0; i < calls.Count; i++)
		{
			(GpuBusKey, byte, GpuOpKind, byte, byte[], int) tuple = calls[i];
			if ((tuple.Item3 == GpuOpKind.ReadByteData && tuple.Item4 == 129) || (tuple.Item3 == GpuOpKind.WriteByteData && tuple.Item4 == 1) || (tuple.Item3 == GpuOpKind.WriteSmbusBlock && tuple.Item4 == 3))
			{
				if (i == 0 || calls[i - 1].Kind != GpuOpKind.WriteWordData || calls[i - 1].Reg != 0)
				{
					return false;
				}
				if (i >= 2 && calls[i - 2].Kind == GpuOpKind.WriteWordData && calls[i - 2].Reg == 0)
				{
					return false;
				}
			}
		}
		return true;
	}

	private static void EneRefusals(RgbTest t)
	{
		(World W, SimEne Sim, AsusEneGpuDevice Dev) tuple = EneReady(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ewD());
		World item = tuple.W;
		AsusEneGpuDevice item2 = tuple.Dev;
		GpuI2cTarget tg = item.Target;
		int ledCount = item2.LedCount;
		int calls = item.Calls;
		byte[] array = new byte[3] { 1, 2, 3 };
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.exA(), Pair(33017, GpuOp.WriteByteData(1, 16)) != 0 && item.Calls == calls, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.exa(), Pair(33016, GpuOp.WriteByteData(1, 0)) != 0 && item.Calls == calls, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.exB(), Pair(33024, GpuOp.WriteSmbusBlock(3, new byte[3 * ledCount + 3])) != 0 && item.Calls == calls, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.exb(), Pair(33024 + 3 * ledCount, GpuOp.WriteSmbusBlock(3, array)) != 0 && item.Calls == calls, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.exC(), Pair(33120 + 3 * ledCount, GpuOp.WriteSmbusBlock(3, array)) != 0 && item.Calls == calls, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		byte[] array2 = new byte[8] { 14, 3, 7, 9, 11, 12, 13, 6 };
		for (int i = 0; i < array2.Length; i++)
		{
			byte v = array2[i];
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.exc() + v.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ER()) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.exD(), Pair(32801, GpuOp.WriteByteData(1, v)) != 0 && item.Calls == calls, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		}
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.exd(), Pair(33024, GpuOp.WriteSmbusBlock(3, new byte[4])) != 0 && item.Calls == calls, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.exE(), Pair(33025, GpuOp.WriteSmbusBlock(3, array)) != 0 && item.Calls == calls, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		string row = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.exe();
		GpuI2cTarget gpuI2cTarget = tg;
		GpuOp op = GpuOp.WriteByteData(1, 1);
		int ok;
		GpuOp op2;
		if (gpuI2cTarget.Execute(in op) != 0)
		{
			GpuI2cTarget gpuI2cTarget2 = tg;
			op2 = GpuOp.ReadByteData(129);
			if (gpuI2cTarget2.Execute(in op2, new byte[1]) != 0)
			{
				ok = ((item.Calls == calls) ? 1 : 0);
				goto IL_029f;
			}
		}
		ok = 0;
		goto IL_029f;
		IL_029f:
		t.Check(row, (byte)ok != 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		string row2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.exF();
		GpuI2cTarget gpuI2cTarget3 = tg;
		op = GpuOp.WriteByteData(1, 1);
		op2 = GpuOp.WriteByteData(1, 1);
		t.Check(row2, gpuI2cTarget3.ExecutePair(in op, in op2) != 0 && item.Calls == calls, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		string row3 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.exf();
		GpuI2cTarget gpuI2cTarget4 = tg;
		op = AsusEneGpuDevice.Pointer(32800);
		t.Check(row3, gpuI2cTarget4.Execute(in op) != 0 && item.Calls == calls, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.exG(), Pair(32800, GpuOp.WriteByteData(2, 0)) != 0 && Pair(32800, GpuOp.WriteWordData(2, 1280)) != 0 && item.Calls == calls, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.exg(), Pair(32804, GpuOp.WriteByteData(1, 0)) != 0 && Pair(32815, GpuOp.WriteByteData(1, 1)) != 0 && item.Calls == calls, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.exH(), Pair(33024, GpuOp.ReadByteData(129)) != 0 && item.Calls == calls, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.exh(), Pair(32802, GpuOp.WriteByteData(1, 5)) != 0 && item.Calls == calls, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.exI(), Pair(32928, GpuOp.WriteByteData(1, 170)) != 0 && item.Calls == calls, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.exi(), Pair(32926, GpuOp.WriteSmbusBlock(3, array)) != 0 && item.Calls == calls, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		string row4 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.exJ();
		GpuI2cTarget gpuI2cTarget5 = tg;
		UserSaveToken token = new UserSaveToken(tg.DeviceId);
		op = GpuOp.WriteByteData(1, 170);
		t.Check(row4, gpuI2cTarget5.SaveWrite(token, in op) != 0 && item.Calls == calls, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.exj(), Pair(32801, GpuOp.WriteByteData(1, 5)) == TxResult.Ok && item.Calls == calls + 2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.exK(), Pair(33024 + 3 * (ledCount - 1), GpuOp.WriteSmbusBlock(3, array)) == TxResult.Ok && item.Calls == calls + 4, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.exk(), Pair(32928, GpuOp.WriteByteData(1, 1)) == TxResult.Ok && item.Calls == calls + 6, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.exL(), Pair(32801, GpuOp.ReadByteData(129)) == TxResult.Ok && item.Calls == calls + 8, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		World world = new World(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ewC());
		byte[] obj = new byte[18]
		{
			80, 81, 82, 83, 84, 85, 86, 87, 54, 55,
			24, 25, 26, 27, 28, 29, 30, 31
		};
		bool flag = true;
		array2 = obj;
		byte[] array3 = array2;
		foreach (byte addr in array3)
		{
			(RgbFamily, string)[] array4 = new(RgbFamily, string)[2]
			{
				(RgbFamily.AsusAuraGpu, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EA()),
				(RgbFamily.AsusEneGpu, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ea())
			};
			for (int k = 0; k < array4.Length; k++)
			{
				(RgbFamily, string) tuple2 = array4[k];
				RgbFamily item3 = tuple2.Item1;
				string item4 = tuple2.Item2;
				GpuAllowRow row5 = new GpuAllowRow(world.Info.Quad, GpuBusType.Nv, addr, item3, item4, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), 0, 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eci());
				GpuEndpoint ep = new GpuEndpoint(row5, GpuShapeTable.For(item3, item4), new DeviceHealth(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eci(), new BusHealth()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eci(), identity: true);
				flag &= world.G.Run(ep, GpuOp.ReadByteData(32), pair: false, default(GpuOp), new byte[1], save: false) == TxResult.Denied;
				GpuEndpoint ep2 = new GpuEndpoint(row5, GpuShapeTable.For(item3, item4), new DeviceHealth(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eci(), new BusHealth()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eci(), identity: false);
				flag &= world.G.Run(ep2, GpuOp.WriteByteData(4, 1), pair: false, default(GpuOp), Span<byte>.Empty, save: false) == TxResult.Denied;
			}
		}
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.exl(), flag && world.Calls == 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		TxResult Pair(int reg, GpuOp data)
		{
			GpuI2cTarget gpuI2cTarget6 = tg;
			GpuOp first = AsusEneGpuDevice.Pointer(reg);
			return gpuI2cTarget6.ExecutePair(in first, in data, new byte[1]);
		}
	}

	private static void FailureIsolation(RgbTest t)
	{
		(World, SimEne, AsusEneGpuDevice) tuple = EneReady(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ewD(), GpuBusType.Nv, 2);
		World item = tuple.Item1;
		AsusEneGpuDevice dev = tuple.Item3;
		int num = item.FailNext(6);
		dev.Apply(Frame(true, new Rgb8(byte.MaxValue, 128, 0), new Rgb8(16, 32, 48)));
		string row = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.exM();
		int num2;
		if (dev.Port.Health == DeviceHealthState.Active && item.Calls == num)
		{
			List<(GpuBusKey Key, byte Addr, GpuOpKind Kind, byte Reg, byte[] Data, int ReadLen)> calls = item.Backend.Calls;
			if (calls[calls.Count - 1].Kind == GpuOpKind.WriteSmbusBlock)
			{
				num2 = ((RgbSelftestRunner.Capture.Count(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.QR() + item.Id(103)) == 0) ? 1 : 0);
				goto IL_00d7;
			}
		}
		num2 = 0;
		goto IL_00d7;
		IL_00d7:
		t.Check(row, (byte)num2 != 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		dev.Apply(Frame(true, new Rgb8(1, 2, 3), new Rgb8(4, 5, 6)));
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.exm(), item.Calls == num, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		(bool Alive, int Last) tuple2 = Sustain(item, dev, 2, delegate(int i)
		{
			dev.Apply(Frame(true, new Rgb8((byte)i, 128, 0), new Rgb8(16, 32, 48)));
		});
		bool item2 = tuple2.Alive;
		int item3 = tuple2.Last;
		string row2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.exN();
		int num3;
		if (item2 && dev.Port.Health == DeviceHealthState.Disabled && item.Calls == item3)
		{
			List<(GpuBusKey Key, byte Addr, GpuOpKind Kind, byte Reg, byte[] Data, int ReadLen)> calls2 = item.Backend.Calls;
			num3 = ((calls2[calls2.Count - 1].Kind == GpuOpKind.WriteSmbusBlock) ? 1 : 0);
		}
		else
		{
			num3 = 0;
		}
		t.Check(row2, (byte)num3 != 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Eq(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.exn(), 1, RgbSelftestRunner.Capture.Count(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.QR() + item.Id(103)));
		dev.Apply(Frame(true, new Rgb8(1, 2, 3), new Rgb8(4, 5, 6)));
		dev.Apply(Hw(HwMode.Rainbow, Rgb8.Black, 50, 100, 1L, 2));
		dev.Apply(OffOut);
		dev.Reinit(RgbReinitReason.Resume);
		dev.Apply(OffOut);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.exO(), item.Calls == item3 && item.Backend.CallsTo(103) == item3 && !item.Backend.Calls.Any(((GpuBusKey Key, byte Addr, GpuOpKind Kind, byte Reg, byte[] Data, int ReadLen) c) => c.Kind == GpuOpKind.WriteByteData && c.Reg == 1 && c.Data[0] == byte.MaxValue), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Eq(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.exo(), 1, RgbSelftestRunner.Capture.Count(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.QR() + item.Id(103)));
		tuple = EneReady(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ewD(), GpuBusType.Nv, 2);
		World item4 = tuple.Item1;
		AsusEneGpuDevice pd = tuple.Item3;
		int num4 = item4.FailNext(1);
		pd.Apply(OffOut);
		pd.Apply(Hw(HwMode.Static, new Rgb8(1, 2, 3), 0, 100, 1L, 2));
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.exP(), pd.Port.Health == DeviceHealthState.Active && item4.Calls == num4, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		var (flag, num5) = Sustain(item4, pd, 1, delegate
		{
			pd.Apply(OffOut);
		});
		pd.Apply(Hw(HwMode.Static, new Rgb8(1, 2, 3), 0, 100, 1L, 2));
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.exp(), flag && pd.Port.Health == DeviceHealthState.Disabled && item4.Calls == num5, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		(World, AsusAuraGpuDevice) tuple4 = LegacyReady(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ewl(), 42);
		World item5 = tuple4.Item1;
		AsusAuraGpuDevice ld = tuple4.Item2;
		int num6 = item5.FailNext(2);
		ld.Apply(Frame(false, new Rgb8(18, 52, 86)));
		string row3 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.exQ();
		int num7;
		if (ld.Port.Health == DeviceHealthState.Active && item5.Calls == num6)
		{
			List<(GpuBusKey Key, byte Addr, GpuOpKind Kind, byte Reg, byte[] Data, int ReadLen)> calls3 = item5.Backend.Calls;
			num7 = ((calls3[calls3.Count - 1].Reg == 4) ? 1 : 0);
		}
		else
		{
			num7 = 0;
		}
		t.Check(row3, (byte)num7 != 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		(bool Alive, int Last) tuple5 = Sustain(item5, ld, 1, delegate
		{
			ld.Apply(Frame(false, new Rgb8(18, 52, 86)));
		});
		bool item6 = tuple5.Alive;
		int item7 = tuple5.Last;
		string row4 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.exq();
		int num8;
		if (item6 && ld.Port.Health == DeviceHealthState.Disabled && item5.Calls == item7)
		{
			List<(GpuBusKey Key, byte Addr, GpuOpKind Kind, byte Reg, byte[] Data, int ReadLen)> calls4 = item5.Backend.Calls;
			num8 = ((calls4[calls4.Count - 1].Reg == 4) ? 1 : 0);
		}
		else
		{
			num8 = 0;
		}
		t.Check(row4, (byte)num8 != 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		ld.Apply(OffOut);
		ld.Apply(Hw(HwMode.Rainbow, Rgb8.Black, 0, 100, 1L));
		ld.Reinit(RgbReinitReason.GameEdge);
		ld.Apply(Hw(HwMode.Static, new Rgb8(1, 1, 1), 0, 100, 1L));
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.exR(), item5.Calls == item7 && item5.Backend.Calls.Count(((GpuBusKey Key, byte Addr, GpuOpKind Kind, byte Reg, byte[] Data, int ReadLen) c) => c.Reg == 7) == 1 && !item5.Backend.Calls.Any(((GpuBusKey Key, byte Addr, GpuOpKind Kind, byte Reg, byte[] Data, int ReadLen) c) => c.Reg == 14), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		var (world, _, asusEneGpuDevice) = EneReady(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ewD(), GpuBusType.Nv, 2);
		asusEneGpuDevice.Apply(OffOut);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.exr(), asusEneGpuDevice.Port.Health == DeviceHealthState.Active && world.Calls == 221, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
	}

	private static (bool Alive, int Last) Sustain(World w, IRgbDevice dev, int k, Action<int> apply)
	{
		bool item = false;
		int item2 = w.Calls;
		for (int i = 2; i <= 8; i++)
		{
			w.Clock.Advance(5001L);
			item2 = w.FailNext(k);
			apply(i);
			if (i == 7)
			{
				item = dev.Port.Health == DeviceHealthState.Active;
			}
		}
		return (Alive: item, Last: item2);
	}

	private static void HoldMapping(RgbTest t)
	{
		var (world, _, asusEneGpuDevice) = EneReady(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ewD());
		world.Hold.SetPolicy(RgbPolicy.HoldGame);
		int calls = world.Calls;
		RgbOutput output = Hw(HwMode.Rainbow, Rgb8.Black, 50, 100, 9L, 22);
		asusEneGpuDevice.Apply(output);
		t.Eq(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.exS(), 0, world.Calls - calls);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.exs(), asusEneGpuDevice.Port.BeginBurst(9L), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		asusEneGpuDevice.Apply(output);
		asusEneGpuDevice.Port.EndBurst();
		SeqEq(t, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.exT(), ModeSeq(5, 2, 0), world.OpsFrom(calls));
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ext(), !asusEneGpuDevice.Port.BeginBurst(9L), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		calls = world.Calls;
		asusEneGpuDevice.Apply(output);
		t.Eq(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.exU(), 0, world.Calls - calls);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.exu(), asusEneGpuDevice.Port.BeginBurst(10L), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		asusEneGpuDevice.Apply(Hw(HwMode.Rainbow, Rgb8.Black, 50, 100, 10L, 22));
		asusEneGpuDevice.Port.EndBurst();
		t.Eq(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.exV(), 0, world.Calls - calls);
		string row = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.exv();
		GpuIdentityChannel gpuIdentityChannel = world.G.ForCandidate(world.Row(Ene));
		GpuOp op = GpuOp.ReadByte();
		t.Check(row, gpuIdentityChannel.Execute(in op, new byte[1]) != TxResult.Held, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		var (world2, asusAuraGpuDevice) = LegacyReady(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ewC(), 41);
		world2.Hold.SetPolicy(RgbPolicy.HoldGame);
		int calls2 = world2.Calls;
		asusAuraGpuDevice.Apply(Hw(HwMode.Static, new Rgb8(32, 64, 96), 0, 100, 3L));
		t.Eq(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.exW(), 0, world2.Calls - calls2);
		asusAuraGpuDevice.Port.BeginBurst(3L);
		asusAuraGpuDevice.Apply(Hw(HwMode.Static, new Rgb8(32, 64, 96), 0, 100, 3L));
		asusAuraGpuDevice.Port.EndBurst();
		SeqEq(t, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.exw(), Seq(L(7, 1), L(4, 32), L(5, 64), L(6, 96)), world2.OpsFrom(calls2));
	}

	private static void AdlVectors(RgbTest t)
	{
		var (world, asusAuraGpuDevice) = LegacyReady(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.exX(), 42, GpuBusType.Amd);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.exx(), IsRbd(world.Backend.Calls[0], 42, 32) && world.Backend.Calls[0].Key.Type == GpuBusType.Amd, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.exY(), world.Backend.Calls.Count == 2 && IsRbd(world.Backend.Calls[1], 42, 33) && asusAuraGpuDevice.Port.Health == DeviceHealthState.Identified, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.exy(), asusAuraGpuDevice.Caps.Class == RgbClass.GpuAmd && asusAuraGpuDevice.Caps.StreamMaxFps == 0 && asusAuraGpuDevice.Bus == RgbBusKind.AdlI2c, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		World world2 = new World(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.exX(), GpuBusType.Amd);
		byte[] array = world2.Backend.SetRegisters(world2.Info.Key, 42);
		array[32] = byte.MaxValue;
		array[33] = byte.MaxValue;
		string row = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.exZ();
		int ok;
		if (world2.Discover(Aura) == null && world2.Calls == 1 && world2.Writes == 0)
		{
			GpuIdentityChannel? channel = world2.Channel;
			GpuOp op = GpuOp.ReadByteData(33);
			if (channel.Execute(in op, new byte[1]) == TxResult.DeviceDisabled)
			{
				ok = ((world2.Calls == 1) ? 1 : 0);
				goto IL_017f;
			}
		}
		ok = 0;
		goto IL_017f;
		IL_017f:
		t.Check(row, (byte)ok != 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		World item = LegacyReady(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.exz(), 41, GpuBusType.Amd).W;
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eYA(), IsRbd(item.Backend.Calls[0], 41, 32) && IsRbd(item.Backend.Calls[1], 41, 33) && item.Backend.Calls[0].Key.Type == GpuBusType.Amd && item.Writes == 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		var (world3, _, asusEneGpuDevice) = EneReady(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.evJ(), GpuBusType.Amd, 1);
		SeqEq(t, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eYa(), EneStageAOps(fallback: false), world3.OpsFrom(0).Take(17).ToList());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eYB(), asusEneGpuDevice.LedCount == 1 && asusEneGpuDevice.Caps.Class == RgbClass.GpuAmd && asusEneGpuDevice.Caps.StreamMaxFps == 0 && asusEneGpuDevice.Bus == RgbBusKind.AdlI2c, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		World world4 = new World(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.evJ(), GpuBusType.Amd);
		new SimEne(world4, 22, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ewa()).Ramp[0] = 1;
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eYb(), world4.Discover(Ene) == null && world4.Calls == 2 && world4.Writes == 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		int calls = world3.Calls;
		asusEneGpuDevice.Apply(Frame(true, new Rgb8(byte.MaxValue, 128, 0)));
		List<string> list = world3.OpsFrom(calls);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eYC(), list.Count == 6 && list[4] == P(33024) && list[5] == K(255, 0, 128), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		(World W, SimEne Sim, AsusEneGpuDevice Dev) tuple3 = EneReady(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.evJ(), GpuBusType.Amd, 1);
		World item2 = tuple3.W;
		AsusEneGpuDevice item3 = tuple3.Dev;
		calls = item2.Calls;
		item3.WriteModeRegisters(1, 2, 0);
		SeqEq(t, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eYc(), Seq(P(32801), B(1), P(32802), B(2), P(32803), B(0), P(32928), B(1)), item2.OpsFrom(calls));
		calls = item2.Calls;
		item3.WriteModeRegisters(0, 2, 0);
		List<string> list2 = item2.OpsFrom(calls);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eYD(), list2.Count == 8 && list2[1] == B(0), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
	}

	private static void CapsAndMath(RgbTest t)
	{
		GpuAllowRow row = new World(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ewD()).Row(Ene);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eYd(), AsusEneGpuDevice.CapsFor(row, 20).StreamMaxFps == 2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eYE(), AsusEneGpuDevice.CapsFor(row, 21).StreamMaxFps == 0 && AsusEneGpuDevice.CapsFor(row, 30).StreamMaxFps == 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		World world = new World(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.evJ(), GpuBusType.Amd);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eYe(), AsusEneGpuDevice.CapsFor(world.Row(Ene), 1).StreamMaxFps == 0 && AsusEneGpuDevice.CapsFor(world.Row(Ene), 1).Class == RgbClass.GpuAmd, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		RgbHwModes rgbHwModes = RgbHwModes.Static | RgbHwModes.Breath | RgbHwModes.Cycle | RgbHwModes.Rainbow;
		RgbDeviceCaps rgbDeviceCaps = AsusEneGpuDevice.CapsFor(row, 22);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eYF(), rgbDeviceCaps.HwModes == rgbHwModes && rgbDeviceCaps.HwSpeed && !rgbDeviceCaps.HwBrightness && rgbDeviceCaps.PreferHwForFree && rgbDeviceCaps.Class == RgbClass.GpuNv, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		RgbDeviceCaps rgbDeviceCaps2 = AsusAuraGpuDevice.CapsFor(new World(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ewC()).Row(Aura));
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eYf(), rgbDeviceCaps2.StreamMaxFps == 0 && rgbDeviceCaps2.HwModes == rgbHwModes && !rgbDeviceCaps2.HwSpeed && rgbDeviceCaps2.Class == RgbClass.GpuNv, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eYG(), AsusEneGpuDevice.SpeedByte(0) == 4 && AsusEneGpuDevice.SpeedByte(12) == 4 && AsusEneGpuDevice.SpeedByte(13) == 3 && AsusEneGpuDevice.SpeedByte(50) == 2 && AsusEneGpuDevice.SpeedByte(100) == 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eYg(), AsusGpu.Scale(new Rgb8(byte.MaxValue, 128, 0), 50) == new Rgb8(128, 64, 0), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eYH(), AsusGpu.Scale(new Rgb8(200, 100, 50), 50) == new Rgb8(100, 50, 25), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eYh(), AsusGpu.Scale(new Rgb8(18, 52, 86), 100) == new Rgb8(18, 52, 86) && AsusGpu.Scale(new Rgb8(byte.MaxValue, byte.MaxValue, byte.MaxValue), 0) == Rgb8.Black, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eYI(), RgbTest.ToHex(AsusEneGpuDevice.Pointer(32800).Data.Span) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eYi() && RgbTest.ToHex(AsusEneGpuDevice.Pointer(32928).Data.Span) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eYJ(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
	}

	private static void Pacing(RgbTest t)
	{
		(World W, SimEne Sim, AsusEneGpuDevice Dev) tuple = EneReady(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ewD());
		SimEne item = tuple.Sim;
		AsusEneGpuDevice item2 = tuple.Dev;
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eYj(), MaxWindow(item.Stamps) <= 100 && item2.LedCount == 22, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eYK() + MaxWindow(item.Stamps));
		(World W, SimEne Sim, AsusEneGpuDevice Dev) tuple2 = EneReady(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ewD(), GpuBusType.Nv, 30);
		SimEne item3 = tuple2.Sim;
		AsusEneGpuDevice item4 = tuple2.Dev;
		item4.Apply(Solid(streaming: false, 30, new Rgb8(17, 34, 51)));
		item4.Apply(Solid(streaming: false, 30, new Rgb8(68, 85, 102)));
		bool flag = true;
		for (int i = 0; i < 30; i++)
		{
			flag &= item3.Mem[33120 + 3 * i] == 68 && item3.Mem[33121 + 3 * i] == 102 && item3.Mem[33122 + 3 * i] == 85;
		}
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eYk(), flag && item4.Port.Health == DeviceHealthState.Active && MaxWindow(item3.Stamps) <= 100, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eYK() + MaxWindow(item3.Stamps));
	}

	private static int MaxWindow(List<long> stamps)
	{
		int num = 0;
		int i = 0;
		for (int j = 0; j < stamps.Count; j++)
		{
			for (; stamps[j] - stamps[i] >= 1000; i++)
			{
			}
			num = Math.Max(num, j - i + 1);
		}
		return num;
	}
}
