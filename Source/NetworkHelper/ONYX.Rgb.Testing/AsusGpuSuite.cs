using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ONYX.Rgb.Drivers;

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

		public int Writes => Enumerable.Count(Backend.Calls, ((GpuBusKey Key, byte Addr, GpuOpKind Kind, byte Reg, byte[] Data, int ReadLen) c) =>
		{
			GpuOpKind item = c.Kind;
			return (uint)(item - 4) <= 4u;
		});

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
			if (Info.Key.Type != GpuBusType.Nv)
			{
				return "amd:" + Info.Quad.ToString().ToLowerInvariant() + ":" + Info.Key.BusNumber;
			}
			return "nv:" + Info.Quad.ToString().ToLowerInvariant() + ":0:" + addr.ToString("x2");
		}

		public string CandidateId(byte addr)
		{
			return ((Info.Key.Type == GpuBusType.Nv) ? "nv:" : "amd:") + Info.Quad.ToString().ToLowerInvariant() + ":" + addr.ToString("x2");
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
				byte[] bytes2 = Encoding.ASCII.GetBytes("Micron");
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

	public string Name => "asus-gpu";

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
			GpuOpKind.ReadByte => "RB", 
			GpuOpKind.ReadByteData => "RBD " + c.Reg.ToString("X2"), 
			GpuOpKind.WriteByteData => "WBD " + c.Reg.ToString("X2") + " " + RgbTest.ToHex(c.Data), 
			GpuOpKind.WriteWordData => "WWD " + c.Reg.ToString("X2") + " " + RgbTest.ToHex(c.Data), 
			GpuOpKind.WriteSmbusBlock => "WBK " + c.Reg.ToString("X2") + " " + c.Data.Length.ToString("X2") + " " + RgbTest.ToHex(c.Data), 
			_ => c.Kind.ToString() + " " + c.Reg.ToString("X2"), 
		};
	}

	private static string P(int reg)
	{
		return "WWD 00 " + (reg >> 8).ToString("X2") + " " + (reg & 0xFF).ToString("X2");
	}

	private static string B(int v)
	{
		return "WBD 01 " + v.ToString("X2");
	}

	private static string K(params byte[] d)
	{
		return "WBK 03 " + d.Length.ToString("X2") + " " + RgbTest.ToHex(d);
	}

	private static string L(int reg, int v)
	{
		return "WBD " + reg.ToString("X2") + " " + v.ToString("X2");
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
		t.Check(row, expected.SequenceEqual(actual), "expected [" + string.Join(" | ", expected) + "] got [" + string.Join(" | ", actual) + "]");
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
				list.Add("RBD 81");
			}
		}
		for (int k = 0; k < 64; k++)
		{
			list.Add(P(7168 + k));
			list.Add("RBD 81");
		}
		return list;
	}

	private static List<string> EneStageAOps(bool fallback)
	{
		List<string> list = new List<string> { "RB" };
		if (fallback)
		{
			list.Add("RBD 00");
		}
		for (int i = 0; i < 16; i++)
		{
			list.Add("RBD " + (160 + i).ToString("X2"));
		}
		return list;
	}

	private static (World W, SimEne Sim, AsusEneGpuDevice Dev) EneReady(string quad = "10DE:2684:1043:889C", GpuBusType type = GpuBusType.Nv, int leds = 22)
	{
		World world = new World(quad, type);
		SimEne item = new SimEne(world, leds);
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
		t.Check("family/registry-has-aura", RgbFamilyRegistry.Gpu.Any((IGpuFamily f) => f is AsusAuraGpuFamily));
		t.Check("family/registry-has-ene", RgbFamilyRegistry.Gpu.Any((IGpuFamily f) => f is AsusEneGpuFamily));
		GpuAllowRow row = GpuAllowlist.For(new World("10DE:1B06:1043:85E4").Info.Quad, GpuBusType.Nv).Single();
		t.Check("family/aura-handles-legacy-row", Aura.Handles(row) && !Ene.Handles(row));
		GpuAllowRow row2 = GpuAllowlist.For(new World("10DE:2684:1043:889C").Info.Quad, GpuBusType.Nv).Single();
		t.Check("family/ene-handles-ene-row", Ene.Handles(row2) && !Aura.Handles(row2));
		World world = new World("10DE:2489:1043:87C6");
		IReadOnlyList<GpuAllowRow> readOnlyList = GpuAllowlist.For(world.Info.Quad, GpuBusType.Nv);
		t.Check("family/2489-outlier-legacy-only", readOnlyList.Count == 1 && readOnlyList[0].Addr7 == 42 && Aura.Handles(readOnlyList[0]) && !Ene.Handles(readOnlyList[0]));
		byte[] array = world.Backend.SetRegisters(world.Info.Key, 42);
		IRgbDevice rgbDevice = world.Discover(Aura);
		t.Check("family/2489-wrong-protocol-rejected-no-0x67", rgbDevice == null && world.Backend.CallsTo(103) == 0 && world.Writes == 0 && world.Calls == 1 && array[32] == 0);
	}

	private static void LegacyVectors(RgbTest t)
	{
		var (world, asusAuraGpuDevice) = LegacyReady("10DE:1B06:1043:85E4", 41);
		SeqEq(t, "v1/legacy-identity-two-reads", Seq("RBD 20", "RBD 21"), world.OpsFrom(0));
		t.Check("v1/legacy-identity-no-writes", world.Writes == 0 && asusAuraGpuDevice.Port.Health == DeviceHealthState.Identified);
		t.Check("v1/legacy-reads-at-0x29", world.Backend.Calls.All(((GpuBusKey Key, byte Addr, GpuOpKind Kind, byte Reg, byte[] Data, int ReadLen) c) => c.Addr == 41 && c.ReadLen == 1));
		t.Check("v1/legacy-device-shape", asusAuraGpuDevice.Family == RgbFamily.AsusAuraGpu && asusAuraGpuDevice.Bus == RgbBusKind.NvI2c && asusAuraGpuDevice.Brand == "asus" && asusAuraGpuDevice.Zones.Count == 1 && asusAuraGpuDevice.Zones[0].LedCount == 1 && asusAuraGpuDevice.Zones[0].Kind == RgbZoneKind.GpuZone && asusAuraGpuDevice.Id == world.Id(41) && asusAuraGpuDevice.FieldLine.Contains("15 89", StringComparison.Ordinal));
		int calls = world.Calls;
		asusAuraGpuDevice.Apply(Hw(HwMode.Breath, new Rgb8(byte.MaxValue, 128, 0), 50, 50, 1L));
		SeqEq(t, "v3/legacy-breath-orange-50pct", Seq(L(7, 2), L(4, 128), L(5, 64), L(6, 0)), world.OpsFrom(calls));
		asusAuraGpuDevice.Reinit(RgbReinitReason.Resume);
		calls = world.Calls;
		asusAuraGpuDevice.Apply(OffOut);
		SeqEq(t, "v4/legacy-off", Seq(L(4, 0), L(5, 0), L(6, 0), L(7, 1)), world.OpsFrom(calls));
		calls = world.Calls;
		asusAuraGpuDevice.Apply(OffOut);
		t.Eq("v4/legacy-off-again-zero-calls", 0, world.Calls - calls);
		calls = world.Calls;
		asusAuraGpuDevice.Apply(Hw(HwMode.Rainbow, new Rgb8(1, 2, 3), 80, 100, 1L));
		SeqEq(t, "legacy/rainbow-mode-4-no-colour", Seq(L(7, 4)), world.OpsFrom(calls));
		calls = world.Calls;
		asusAuraGpuDevice.Apply(Hw(HwMode.Cycle, new Rgb8(1, 2, 3), 10, 100, 1L));
		t.Eq("legacy/cycle-same-mode-4-zero-calls", 0, world.Calls - calls);
		var (world2, asusAuraGpuDevice2) = LegacyReady("10DE:1E07:1043:866A", 42);
		t.Check("nvapi-v2/aura-identity-0x2a", world2.Backend.Calls.Count == 2 && IsRbd(world2.Backend.Calls[0], 42, 32) && IsRbd(world2.Backend.Calls[1], 42, 33));
		calls = world2.Calls;
		asusAuraGpuDevice2.Apply(Frame(false, new Rgb8(18, 52, 86)));
		SeqEq(t, "v2/legacy-static-12-34-56", Seq(L(7, 1), L(4, 18), L(5, 52), L(6, 86)), world2.OpsFrom(calls));
		calls = world2.Calls;
		asusAuraGpuDevice2.Apply(Frame(false, new Rgb8(18, 52, 86)));
		t.Eq("v2/legacy-unchanged-zero-calls", 0, world2.Calls - calls);
		calls = world2.Calls;
		asusAuraGpuDevice2.Apply(Hw(HwMode.Static, new Rgb8(18, 52, 153), 50, 100, 1L));
		SeqEq(t, "legacy/static-only-changed-channel", Seq(L(6, 153)), world2.OpsFrom(calls));
		t.Check("legacy/never-0e", !world.Backend.Calls.Concat(world2.Backend.Calls).Any(((GpuBusKey Key, byte Addr, GpuOpKind Kind, byte Reg, byte[] Data, int ReadLen) c) => c.Kind == GpuOpKind.WriteByteData && c.Reg == 14));
		t.Check("legacy/no-reads-after-bind", world.Backend.Calls.Skip(2).All(((GpuBusKey Key, byte Addr, GpuOpKind Kind, byte Reg, byte[] Data, int ReadLen) c) => c.Kind == GpuOpKind.WriteByteData) && world2.Backend.Calls.Skip(2).All(((GpuBusKey Key, byte Addr, GpuOpKind Kind, byte Reg, byte[] Data, int ReadLen) c) => c.Kind == GpuOpKind.WriteByteData));
	}

	private static void LegacyNegatives(RgbTest t)
	{
		World world = new World("10DE:1B06:1043:85E4");
		world.Legacy(41)[32] = 20;
		t.Check("legacy/wrong-magic-hi-rejected", world.Discover(Aura) == null && world.Channel.State == DeviceHealthState.Rejected && world.Calls == 1 && world.Writes == 0);
		t.Eq("legacy/wrong-magic-one-log-line", 1, RgbSelftestRunner.Capture.Count("reject " + world.CandidateId(41)));
		t.Check("legacy/rejected-no-further-traffic", world.Channel.Execute(GpuOp.ReadByteData(33), new byte[1]) == TxResult.DeviceDisabled && world.Calls == 1);
		World world2 = new World("10DE:1B06:1043:85E4");
		world2.Legacy(41)[33] = 136;
		t.Check("legacy/wrong-magic-lo-rejected", world2.Discover(Aura) == null && world2.Calls == 2 && world2.Writes == 0 && world2.Channel.State == DeviceHealthState.Rejected);
		World world3 = new World("10DE:1B06:1043:85E4");
		world3.Legacy(41);
		world3.Backend.StatusNext[(world3.Info.Key, 41)] = new Queue<int>(new int[1] { -1 });
		t.Check("legacy/failed-read-is-not-a-value", world3.Discover(Aura) == null && world3.Calls == 1 && world3.Writes == 0 && world3.Channel.State == DeviceHealthState.Rejected);
		World item = LegacyReady("10DE:1B06:1043:85E4", 41).W;
		GpuI2cTarget target = item.Target;
		int calls = item.Calls;
		t.Check("v12/legacy-0c-refused", target.Execute(GpuOp.WriteByteData(12, 1)) != TxResult.Ok && item.Calls == calls);
		t.Check("v12/legacy-mode-0-refused", target.Execute(GpuOp.WriteByteData(7, 0)) != TxResult.Ok && item.Calls == calls);
		t.Check("v12/legacy-mode-3-refused", target.Execute(GpuOp.WriteByteData(7, 3)) != TxResult.Ok && item.Calls == calls);
		t.Check("v12/legacy-0e-normal-path-refused", target.Execute(GpuOp.WriteByteData(14, 1)) != TxResult.Ok && item.Calls == calls);
		t.Check("v12/legacy-other-reg-refused", target.Execute(GpuOp.WriteByteData(8, 1)) != TxResult.Ok && item.Calls == calls);
		t.Check("v12/legacy-mode-4-positive-control", target.Execute(GpuOp.WriteByteData(7, 4)) == TxResult.Ok && item.Calls == calls + 1);
		World world4 = new World("10DE:1B06:1043:85E4");
		world4.Legacy(41);
		IRgbDevice rgbDevice = world4.Discover(Aura, passPolicy: false);
		int calls2 = world4.Calls;
		rgbDevice.Apply(Hw(HwMode.Static, new Rgb8(9, 9, 9), 0, 100, 1L));
		t.Check("bind/legacy-without-policy-fails-closed", rgbDevice.Port.Health == DeviceHealthState.Disabled && world4.Calls == calls2 && world4.Writes == 0);
	}

	private static void EneStageA(RgbTest t)
	{
		World item = EneReady().W;
		SeqEq(t, "nvapi-v3/ene-stage-a-17-reads", EneStageAOps(fallback: false), item.OpsFrom(0).Take(17).ToList());
		t.Check("nvapi-v3/ene-stage-a-no-writes", item.Backend.Calls.Take(17).All(((GpuBusKey Key, byte Addr, GpuOpKind Kind, byte Reg, byte[] Data, int ReadLen) c) =>
		{
			GpuOpKind item2 = c.Kind;
			return (uint)item2 <= 1u;
		}));
		World world = new World("10DE:2684:1043:889C");
		new SimEne(world);
		world.Backend.StatusNext[(world.Info.Key, 103)] = new Queue<int>(new int[1] { -1 });
		AsusEneGpuDevice asusEneGpuDevice = (AsusEneGpuDevice)world.Discover(Ene);
		SeqEq(t, "nvapi-v3/ene-fallback-18-reads", EneStageAOps(fallback: true), world.OpsFrom(0).Take(18).ToList());
		t.Check("nvapi-v3/ene-fallback-then-accepted", asusEneGpuDevice != null && asusEneGpuDevice.LedCount == 22 && asusEneGpuDevice.Port.Health == DeviceHealthState.Active);
		World world2 = new World("10DE:2684:1043:889C");
		new SimEne(world2);
		world2.Backend.StatusNext[(world2.Info.Key, 103)] = new Queue<int>(new int[2] { -1, -1 });
		t.Check("ene/presence-and-fallback-fail-rejected", world2.Discover(Ene) == null && world2.Calls == 2 && world2.Writes == 0 && world2.Channel.State == DeviceHealthState.Rejected);
		World world3 = new World("10DE:2684:1043:889C");
		new SimEne(world3).Ramp[3] = 7;
		t.Check("v5/ene-signature-mismatch-rejected-before-pointer", world3.Discover(Ene) == null && world3.Calls == 5 && world3.Writes == 0 && world3.Channel.State == DeviceHealthState.Rejected);
		t.Eq("v5/ene-signature-mismatch-one-log-line", 1, RgbSelftestRunner.Capture.Count("reject " + world3.CandidateId(103)));
		World world4 = new World("10DE:2684:1043:889C");
		new SimEne(world4);
		world4.Backend.StatusAt[9] = -1;
		t.Check("ene/signature-read-failure-rejected", world4.Discover(Ene) == null && world4.Calls == 9 && world4.Writes == 0);
	}

	private static void EneStageB(RgbTest t)
	{
		var (world, _, asusEneGpuDevice) = EneReady();
		SeqEq(t, "v5/ene-stage-b-96-pairs", EneStageBOps(), world.OpsFrom(17));
		t.Eq("v5/ene-detection-total-calls", 209, world.Calls);
		t.Check("v5/ene-accepted-n22", asusEneGpuDevice.LedCount == 22 && asusEneGpuDevice.Version == "AUMA0-E6K5-0107" && asusEneGpuDevice.Zones.Count == 22 && asusEneGpuDevice.Zones.All((RgbZone z) => z.Kind == RgbZoneKind.GpuZone && z.LedCount == 1 && z.Group == RgbGroup.Gpu) && !asusEneGpuDevice.Caps.ReadOnly);
		t.Check("v5/ene-detection-writes-only-pointer", world.Backend.Calls.Where(((GpuBusKey Key, byte Addr, GpuOpKind Kind, byte Reg, byte[] Data, int ReadLen) c) => c.Kind != GpuOpKind.ReadByte && c.Kind != GpuOpKind.ReadByteData).All(((GpuBusKey Key, byte Addr, GpuOpKind Kind, byte Reg, byte[] Data, int ReadLen) c) => c.Kind == GpuOpKind.WriteWordData && c.Reg == 0));
		GpuOp gpuOp = AsusEneGpuDevice.Pointer(4096);
		ReadOnlyMemory<byte> data = gpuOp.Data;
		byte b = data.Span[0];
		data = gpuOp.Data;
		int num = b | (data.Span[1] << 8);
		data = gpuOp.Data;
		t.Check("v5/pointer-1000-word-0x0010", RgbTest.ToHex(data.Span) == "10 00" && num == 16);
		t.Check("v5/field-line", asusEneGpuDevice.FieldLine.Contains("AUMA0-E6K5-0107", StringComparison.Ordinal) && asusEneGpuDevice.FieldLine.Contains("leds 22", StringComparison.Ordinal) && asusEneGpuDevice.FieldLine.Contains(world.Info.Quad.ToString(), StringComparison.Ordinal));
		t.Eq("v5/active-after-stage-b-pointers", DeviceHealthState.Active, asusEneGpuDevice.Port.Health);
		World world2 = new World("10DE:2684:1043:889C");
		new SimEne(world2, 22, "AUMA0-E6K5-0107", micron: true);
		AsusEneGpuDevice asusEneGpuDevice2 = (AsusEneGpuDevice)world2.Discover(Ene);
		t.Check("v5/ene-micron-disabled", asusEneGpuDevice2.Port.Health == DeviceHealthState.Disabled && asusEneGpuDevice2.LedCount == 0 && asusEneGpuDevice2.Caps.ReadOnly && world2.Calls == 49 && !world2.OpsFrom(0).Contains(P(4096)));
		t.Eq("v5/ene-micron-one-log-line", 1, RgbSelftestRunner.Capture.Count("disabled " + world2.Id(103)));
		int calls = world2.Calls;
		asusEneGpuDevice2.Apply(OffOut);
		asusEneGpuDevice2.Apply(Solid(streaming: true, 22, new Rgb8(1, 2, 3)));
		t.Check("v5/ene-micron-no-writes-ever", world2.Calls == calls && world2.Backend.Calls.All(((GpuBusKey Key, byte Addr, GpuOpKind Kind, byte Reg, byte[] Data, int ReadLen) c) =>
		{
			GpuOpKind item = c.Kind;
			return (uint)item <= 1u || (c.Kind == GpuOpKind.WriteWordData && c.Reg == 0);
		}));
		World world3 = new World("10DE:2684:1043:889C");
		new SimEne(world3, 22, "AUMA0-E6K5-0104");
		AsusEneGpuDevice asusEneGpuDevice3 = (AsusEneGpuDevice)world3.Discover(Ene);
		t.Check("ene/unknown-version-disabled-table-unread", asusEneGpuDevice3.Port.Health == DeviceHealthState.Disabled && world3.Calls == 81 && !world3.OpsFrom(0).Contains(P(7168)));
		t.Check("ene/unknown-version-logged-with-pci", RgbSelftestRunner.Capture.Count("'AUMA0-E6K5-0104' " + world3.Info.Quad) == 1);
		int[] array = new int[2] { 0, 31 };
		for (int num2 = 0; num2 < array.Length; num2++)
		{
			int leds = array[num2];
			World world4 = new World("10DE:2684:1043:889C");
			new SimEne(world4, leds);
			AsusEneGpuDevice asusEneGpuDevice4 = (AsusEneGpuDevice)world4.Discover(Ene);
			t.Check("ene/led-count-" + leds + "-disabled", asusEneGpuDevice4.Port.Health == DeviceHealthState.Disabled && asusEneGpuDevice4.Zones.Count == 0 && world4.Calls == 209 && world4.Writes == 96);
		}
		World world5 = new World("10DE:2684:1043:889C");
		new SimEne(world5);
		world5.Backend.StatusAt[29] = -1;
		AsusEneGpuDevice asusEneGpuDevice5 = (AsusEneGpuDevice)world5.Discover(Ene);
		t.Check("v12b/ene-stage-b-read-failure-disabled", asusEneGpuDevice5.Port.Health == DeviceHealthState.Disabled && world5.Calls == 29);
		asusEneGpuDevice5.Apply(OffOut);
		t.Eq("v12b/ene-stage-b-read-failure-no-traffic", 29, world5.Calls);
		World world6 = new World("10DE:2684:1043:889C");
		new SimEne(world6);
		AsusEneGpuDevice asusEneGpuDevice6 = (AsusEneGpuDevice)world6.Discover(Ene, passPolicy: false);
		t.Check("bind/ene-without-policy-fails-closed", asusEneGpuDevice6.Port.Health == DeviceHealthState.Disabled && world6.Calls == 17 && world6.Writes == 0);
		World g = new World("10DE:2684:1043:889C");
		new SimEne(g).OnCall = (int n) =>
		{
			if (n == 37)
			{
				g.Hold.SetPolicy(RgbPolicy.HoldGame);
			}
		};
		AsusEneGpuDevice asusEneGpuDevice7 = (AsusEneGpuDevice)g.Discover(Ene);
		t.Check("ene/stage-b-continues-when-game-starts", asusEneGpuDevice7.Port.Health != DeviceHealthState.Disabled && g.Calls > 37);
		World world7 = new World("10DE:2684:1043:889C", GpuBusType.Nv, RgbPolicy.HoldNoLease);
		new SimEne(world7);
		AsusEneGpuDevice asusEneGpuDevice8 = (AsusEneGpuDevice)world7.Discover(Ene);
		t.Check("hold/boot-pass-stage-b-completes", asusEneGpuDevice8.LedCount == 22 && asusEneGpuDevice8.Port.Health == DeviceHealthState.Active);
		world7.Clock.Advance(1000L);
		int calls2 = world7.Calls;
		asusEneGpuDevice8.Apply(OffOut);
		t.Eq("hold/boot-pass-no-burst-zero-calls", 0, world7.Calls - calls2);
		t.Check("hold/boot-pass-lane-burst-still-available", asusEneGpuDevice8.Port.BeginBurst(1L));
		asusEneGpuDevice8.Apply(OffOut);
		asusEneGpuDevice8.Port.EndBurst();
		SeqEq(t, "hold/boot-pass-first-burst-writes-off", ModeSeq(0, 0, 0), world7.OpsFrom(calls2));
	}

	private static void EneOutputs(RgbTest t)
	{
		(World W, SimEne Sim, AsusEneGpuDevice Dev) tuple = EneReady("10DE:2684:1043:889C", GpuBusType.Nv, 2);
		World item = tuple.W;
		SimEne item2 = tuple.Sim;
		AsusEneGpuDevice item3 = tuple.Dev;
		int calls = item.Calls;
		item3.Apply(Frame(true, new Rgb8(byte.MaxValue, 128, 0), new Rgb8(16, 32, 48)));
		SeqEq(t, "v6-v7/ene-enter-direct-and-frame", Seq(P(32800), B(1), P(32928), B(1), P(33024), K(255, 0, 128), P(33027), K(16, 48, 32)), item.OpsFrom(calls));
		t.Check("v7/ene-bytes-landed-rbg", RgbTest.ToHex(item2.Mem.AsSpan(33024, 6)) == "FF 00 80 10 30 20" && item2.Mem[32800] == 1);
		t.Eq("v7/ene-active-after-first-write", DeviceHealthState.Active, item3.Port.Health);
		calls = item.Calls;
		item3.Apply(Frame(true, new Rgb8(byte.MaxValue, 128, 0), new Rgb8(16, 32, 48)));
		t.Eq("v7/ene-identical-frame-zero-calls", 0, item.Calls - calls);
		calls = item.Calls;
		item3.Apply(Frame(true, new Rgb8(byte.MaxValue, 0, 0), new Rgb8(16, 32, 48)));
		SeqEq(t, "nvapi-v5/ene-only-changed-led", Seq(P(33024), K(255, 0, 0)), item.OpsFrom(calls));
		List<(GpuBusKey Key, byte Addr, GpuOpKind Kind, byte Reg, byte[] Data, int ReadLen)> calls2 = item.Backend.Calls;
		(GpuBusKey, byte, GpuOpKind, byte, byte[], int) tuple2 = calls2[calls2.Count - 1];
		t.Check("nvapi-v5/ene-block-op-shape", tuple2.Item3 == GpuOpKind.WriteSmbusBlock && tuple2.Item4 == 3 && RgbTest.ToHex(tuple2.Item5) == "FF 00 00");
		(GpuBusKey, byte, GpuOpKind, byte, byte[], int) tuple3 = item.Backend.Calls.First(((GpuBusKey Key, byte Addr, GpuOpKind Kind, byte Reg, byte[] Data, int ReadLen) c) => c.Kind == GpuOpKind.WriteWordData && RgbTest.ToHex(c.Data) == "80 20");
		t.Check("nvapi-v4/ene-pointer-8020", tuple3.Item4 == 0 && tuple3.Item5.Length == 2);
		calls = item.Calls;
		item3.Apply(Hw(HwMode.Rainbow, Rgb8.Black, 100, 100, 1L, 2));
		SeqEq(t, "ene/direct-to-rainbow-full-sequence-no-colours", ModeSeq(5, 0, 0), item.OpsFrom(calls));
		(World W, SimEne Sim, AsusEneGpuDevice Dev) tuple4 = EneReady();
		World item4 = tuple4.W;
		AsusEneGpuDevice item5 = tuple4.Dev;
		calls = item4.Calls;
		item5.WriteModeSequence(5, 2, 1);
		SeqEq(t, "v8/ene-mode-rainbow-normal-reverse", ModeSeq(5, 2, 1), item4.OpsFrom(calls));
		(World W, SimEne Sim, AsusEneGpuDevice Dev) tuple5 = EneReady("10DE:2684:1043:889C", GpuBusType.Nv, 1);
		World item6 = tuple5.W;
		SimEne item7 = tuple5.Sim;
		AsusEneGpuDevice item8 = tuple5.Dev;
		calls = item6.Calls;
		item8.Apply(Hw(HwMode.Static, new Rgb8(200, 100, 50), 50, 50, 1L));
		List<string> list = ModeSeq(1, 0, 0);
		list.AddRange(Seq(P(33120), K(100, 25, 50), P(32928), B(1)));
		SeqEq(t, "v9/ene-static-c86432-at-0x80", list, item6.OpsFrom(calls));
		t.Check("v9/ene-effect-bytes-landed", RgbTest.ToHex(item7.Mem.AsSpan(33120, 3)) == "64 19 32" && item7.Mem[32801] == 1 && item7.Mem[32928] == 1);
		calls = item6.Calls;
		item8.Apply(Hw(HwMode.Static, new Rgb8(200, 100, 50), 50, 50, 1L));
		t.Eq("v9/ene-same-static-zero-calls", 0, item6.Calls - calls);
		calls = item6.Calls;
		item8.Apply(Frame(false, new Rgb8(100, 50, 25)));
		t.Eq("ene/one-shot-frame-equal-to-hw-static-zero-calls", 0, item6.Calls - calls);
		(World W, SimEne Sim, AsusEneGpuDevice Dev) tuple6 = EneReady();
		World item9 = tuple6.W;
		AsusEneGpuDevice item10 = tuple6.Dev;
		calls = item9.Calls;
		item10.Apply(OffOut);
		SeqEq(t, "v10/ene-off", ModeSeq(0, 0, 0), item9.OpsFrom(calls));
		calls = item9.Calls;
		item10.Apply(OffOut);
		t.Eq("v10/ene-off-again-zero-calls", 0, item9.Calls - calls);
		item10.Reinit(RgbReinitReason.Resume);
		calls = item9.Calls;
		item10.Apply(OffOut);
		SeqEq(t, "ene/reinit-clears-shadow", ModeSeq(0, 0, 0), item9.OpsFrom(calls));
		item9.Clock.Advance(1000L);
		calls = item9.Calls;
		item10.Apply(Hw(HwMode.Breath, new Rgb8(16, 32, 48), 50, 100, 1L, 22));
		List<string> actual = item9.OpsFrom(calls);
		List<string> list2 = ModeSeq(2, 2, 0);
		for (int num = 0; num < 22; num++)
		{
			list2.Add(P(33120 + 3 * num));
			list2.Add(K(16, 48, 32));
		}
		list2.Add(P(32928));
		list2.Add(B(1));
		SeqEq(t, "ene/breath-mode-2-speed-normal-22-colours", list2, actual);
		item9.Clock.Advance(1000L);
		calls = item9.Calls;
		item10.Apply(Hw(HwMode.Cycle, new Rgb8(16, 32, 48), 0, 100, 1L, 22));
		SeqEq(t, "ene/cycle-mode-4-slowest", ModeSeq(4, 4, 0), item9.OpsFrom(calls));
		calls = item9.Calls;
		item10.Apply(Hw(HwMode.Breath, new Rgb8(16, 32, 48), 50, 100, 1L, 22));
		t.Check("ene/breath-again-colours-kept", item9.OpsFrom(calls).SequenceEqual(ModeSeq(2, 2, 0)));
		(World W, SimEne Sim, AsusEneGpuDevice Dev) tuple7 = EneReady("10DE:2684:1043:889C", GpuBusType.Nv, 2);
		World item11 = tuple7.W;
		SimEne item12 = tuple7.Sim;
		AsusEneGpuDevice item13 = tuple7.Dev;
		RgbOutput output = new RgbOutput
		{
			Kind = RgbOutputKind.Hw,
			Hw = new RgbHwIntent[2]
			{
				new RgbHwIntent(HwMode.Static, new Rgb8(byte.MaxValue, byte.MaxValue, byte.MaxValue), 0, 100),
				new RgbHwIntent(HwMode.Off, Rgb8.Black, 0, 0)
			}
		};
		item13.Apply(output);
		t.Check("ene/unlit-zone-black", RgbTest.ToHex(item12.Mem.AsSpan(33120, 6)) == "FF FF FF 00 00 00");
		calls = item11.Calls;
		item13.Apply(Frame(true, new Rgb8(1, 1, 1)));
		t.Check("ene/frame-length-mismatch-ignored", item11.Calls == calls && RgbSelftestRunner.Capture.Count("frame of 1 leds") == 1);
		List<(GpuBusKey, byte, GpuOpKind, byte, byte[], int)> list3 = item.Backend.Calls.Concat(item4.Backend.Calls).Concat(item6.Backend.Calls).Concat(item9.Backend.Calls)
			.Concat(item11.Backend.Calls)
			.ToList();
		bool flag = false;
		for (int num2 = 0; num2 + 1 < list3.Count; num2++)
		{
			if (list3[num2].Item3 == GpuOpKind.WriteWordData && list3[num2].Item4 == 0)
			{
				int num3 = (list3[num2].Item5[0] << 8) | list3[num2].Item5[1];
				(GpuBusKey, byte, GpuOpKind, byte, byte[], int) tuple8 = list3[num2 + 1];
				if (num3 == 32928 && tuple8.Item3 == GpuOpKind.WriteByteData && tuple8.Item5[0] == 170)
				{
					flag = true;
				}
				if ((uint)(num3 - 33016) <= 1u)
				{
					flag = true;
				}
				if (tuple8.Item3 == GpuOpKind.WriteSmbusBlock && num3 <= 32928 && 32928 < num3 + tuple8.Item5.Length)
				{
					flag = true;
				}
			}
		}
		t.Check("v11/ene-driver-never-saves-or-remaps", !flag);
		t.Check("ene/every-data-op-has-its-own-pointer", EveryDataOpPaired(list3));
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
		(World W, SimEne Sim, AsusEneGpuDevice Dev) tuple = EneReady();
		World item = tuple.W;
		AsusEneGpuDevice item2 = tuple.Dev;
		GpuI2cTarget tg = item.Target;
		int ledCount = item2.LedCount;
		int calls = item.Calls;
		byte[] array = new byte[3] { 1, 2, 3 };
		t.Check("v12/ene-80f9-refused", Pair(33017, GpuOp.WriteByteData(1, 16)) != TxResult.Ok && item.Calls == calls);
		t.Check("v12/ene-80f8-refused", Pair(33016, GpuOp.WriteByteData(1, 0)) != TxResult.Ok && item.Calls == calls);
		t.Check("v12/ene-block-3n-plus-3-refused", Pair(33024, GpuOp.WriteSmbusBlock(3, new byte[3 * ledCount + 3])) != TxResult.Ok && item.Calls == calls);
		t.Check("v12/ene-block-one-led-past-n-refused", Pair(33024 + 3 * ledCount, GpuOp.WriteSmbusBlock(3, array)) != TxResult.Ok && item.Calls == calls);
		t.Check("v12/ene-effect-one-led-past-n-refused", Pair(33120 + 3 * ledCount, GpuOp.WriteSmbusBlock(3, array)) != TxResult.Ok && item.Calls == calls);
		byte[] array2 = new byte[8] { 14, 3, 7, 9, 11, 12, 13, 6 };
		for (int i = 0; i < array2.Length; i++)
		{
			byte v = array2[i];
			t.Check("v12/ene-mode-" + v.ToString("x2") + "-refused", Pair(32801, GpuOp.WriteByteData(1, v)) != TxResult.Ok && item.Calls == calls);
		}
		t.Check("v12/ene-block-4-refused", Pair(33024, GpuOp.WriteSmbusBlock(3, new byte[4])) != TxResult.Ok && item.Calls == calls);
		t.Check("v12/ene-block-unaligned-refused", Pair(33025, GpuOp.WriteSmbusBlock(3, array)) != TxResult.Ok && item.Calls == calls);
		t.Check("v12/ene-bare-data-op-refused", tg.Execute(GpuOp.WriteByteData(1, 1)) != TxResult.Ok && tg.Execute(GpuOp.ReadByteData(129), new byte[1]) != TxResult.Ok && item.Calls == calls);
		t.Check("v12/ene-second-data-op-without-pointer-refused", tg.ExecutePair(GpuOp.WriteByteData(1, 1), GpuOp.WriteByteData(1, 1)) != TxResult.Ok && item.Calls == calls);
		t.Check("v12/ene-bare-pointer-refused", tg.Execute(AsusEneGpuDevice.Pointer(32800)) != TxResult.Ok && item.Calls == calls);
		t.Check("v12/ene-cmd-02-refused", Pair(32800, GpuOp.WriteByteData(2, 0)) != TxResult.Ok && Pair(32800, GpuOp.WriteWordData(2, 1280)) != TxResult.Ok && item.Calls == calls);
		t.Check("v12/ene-8024-802f-refused", Pair(32804, GpuOp.WriteByteData(1, 0)) != TxResult.Ok && Pair(32815, GpuOp.WriteByteData(1, 1)) != TxResult.Ok && item.Calls == calls);
		t.Check("v12/ene-read-outside-read-set-refused", Pair(33024, GpuOp.ReadByteData(129)) != TxResult.Ok && item.Calls == calls);
		t.Check("v12/ene-speed-5-refused", Pair(32802, GpuOp.WriteByteData(1, 5)) != TxResult.Ok && item.Calls == calls);
		t.Check("v11/ene-save-pair-refused", Pair(32928, GpuOp.WriteByteData(1, 170)) != TxResult.Ok && item.Calls == calls);
		t.Check("v11/ene-block-spanning-80a0-refused", Pair(32926, GpuOp.WriteSmbusBlock(3, array)) != TxResult.Ok && item.Calls == calls);
		t.Check("v11/ene-savewrite-refused", tg.SaveWrite(new UserSaveToken(tg.DeviceId), GpuOp.WriteByteData(1, 170)) != TxResult.Ok && item.Calls == calls);
		t.Check("v12/ene-mode-5-positive-control", Pair(32801, GpuOp.WriteByteData(1, 5)) == TxResult.Ok && item.Calls == calls + 2);
		t.Check("v12/ene-last-led-positive-control", Pair(33024 + 3 * (ledCount - 1), GpuOp.WriteSmbusBlock(3, array)) == TxResult.Ok && item.Calls == calls + 4);
		t.Check("v12/ene-apply-positive-control", Pair(32928, GpuOp.WriteByteData(1, 1)) == TxResult.Ok && item.Calls == calls + 6);
		t.Check("v12/ene-read-8021-positive-control", Pair(32801, GpuOp.ReadByteData(129)) == TxResult.Ok && item.Calls == calls + 8);
		World world = new World("10DE:1B06:1043:85E4");
		byte[] array3 = new byte[18]
		{
			80, 81, 82, 83, 84, 85, 86, 87, 54, 55,
			24, 25, 26, 27, 28, 29, 30, 31
		};
		bool flag = true;
		array2 = array3;
		foreach (byte addr in array2)
		{
			(RgbFamily, string)[] array4 = new (RgbFamily, string)[2]
			{
				(RgbFamily.AsusAuraGpu, "aura_legacy"),
				(RgbFamily.AsusEneGpu, "ene")
			};
			for (int j = 0; j < array4.Length; j++)
			{
				(RgbFamily, string) tuple2 = array4[j];
				RgbFamily item3 = tuple2.Item1;
				string item4 = tuple2.Item2;
				GpuAllowRow row = new GpuAllowRow(world.Info.Quad, GpuBusType.Nv, addr, item3, item4, "", 0, 0, "fake");
				GpuEndpoint ep = new GpuEndpoint(row, GpuShapeTable.For(item3, item4), new DeviceHealth("fake", new BusHealth()), "fake", identity: true);
				flag &= world.G.Run(ep, GpuOp.ReadByteData(32), pair: false, default, new byte[1], save: false) == TxResult.Denied;
				GpuEndpoint ep2 = new GpuEndpoint(row, GpuShapeTable.For(item3, item4), new DeviceHealth("fake", new BusHealth()), "fake", identity: false);
				flag &= world.G.Run(ep2, GpuOp.WriteByteData(4, 1), pair: false, default, Span<byte>.Empty, save: false) == TxResult.Denied;
			}
		}
		t.Check("v12/shared-deny-before-backend", flag && world.Calls == 0);
		TxResult Pair(int reg, GpuOp data)
		{
			return tg.ExecutePair(AsusEneGpuDevice.Pointer(reg), in data, new byte[1]);
		}
	}

	private static void FailureIsolation(RgbTest t)
	{
		(World, SimEne, AsusEneGpuDevice) tuple = EneReady("10DE:2684:1043:889C", GpuBusType.Nv, 2);
		World item = tuple.Item1;
		AsusEneGpuDevice dev = tuple.Item3;
		int num = item.FailNext(6);
		dev.Apply(Frame(true, new Rgb8(byte.MaxValue, 128, 0), new Rgb8(16, 32, 48)));
		int ok;
		if (dev.Port.Health == DeviceHealthState.Active && item.Calls == num)
		{
			List<(GpuBusKey Key, byte Addr, GpuOpKind Kind, byte Reg, byte[] Data, int ReadLen)> calls = item.Backend.Calls;
			if (calls[calls.Count - 1].Kind == GpuOpKind.WriteSmbusBlock)
			{
				ok = ((RgbSelftestRunner.Capture.Count("disabled " + item.Id(103)) == 0) ? 1 : 0);
				goto IL_00d5;
			}
		}
		ok = 0;
		goto IL_00d5;
		IL_00d5:
		t.Check("v12b/ene-block-failure-cut-not-disabled", (byte)ok != 0);
		dev.Apply(Frame(true, new Rgb8(1, 2, 3), new Rgb8(4, 5, 6)));
		t.Check("v12b/ene-block-failure-backoff-no-traffic", item.Calls == num);
		(bool Alive, int Last) tuple2 = Sustain(item, dev, 2, (int i) =>
		{
			dev.Apply(Frame(true, new Rgb8((byte)i, 128, 0), new Rgb8(16, 32, 48)));
		});
		bool item2 = tuple2.Alive;
		int item3 = tuple2.Last;
		int ok2;
		if (item2 && dev.Port.Health == DeviceHealthState.Disabled && item.Calls == item3)
		{
			List<(GpuBusKey Key, byte Addr, GpuOpKind Kind, byte Reg, byte[] Data, int ReadLen)> calls2 = item.Backend.Calls;
			ok2 = ((calls2[calls2.Count - 1].Kind == GpuOpKind.WriteSmbusBlock) ? 1 : 0);
		}
		else
		{
			ok2 = 0;
		}
		t.Check("v12b/ene-block-failure-disabled", (byte)ok2 != 0);
		t.Eq("v12b/ene-block-failure-one-log-line", 1, RgbSelftestRunner.Capture.Count("disabled " + item.Id(103)));
		dev.Apply(Frame(true, new Rgb8(1, 2, 3), new Rgb8(4, 5, 6)));
		dev.Apply(Hw(HwMode.Rainbow, Rgb8.Black, 50, 100, 1L, 2));
		dev.Apply(OffOut);
		dev.Reinit(RgbReinitReason.Resume);
		dev.Apply(OffOut);
		t.Check("v12b/ene-block-failure-zero-further-traffic", item.Calls == item3 && item.Backend.CallsTo(103) == item3 && !item.Backend.Calls.Any(((GpuBusKey Key, byte Addr, GpuOpKind Kind, byte Reg, byte[] Data, int ReadLen) c) => c.Kind == GpuOpKind.WriteByteData && c.Reg == 1 && c.Data[0] == byte.MaxValue));
		t.Eq("v12b/ene-block-failure-still-one-log-line", 1, RgbSelftestRunner.Capture.Count("disabled " + item.Id(103)));
		tuple = EneReady("10DE:2684:1043:889C", GpuBusType.Nv, 2);
		World item4 = tuple.Item1;
		AsusEneGpuDevice pd = tuple.Item3;
		int num2 = item4.FailNext(1);
		pd.Apply(OffOut);
		pd.Apply(Hw(HwMode.Static, new Rgb8(1, 2, 3), 0, 100, 1L, 2));
		t.Check("v12b/ene-pointer-failure-not-disabled-no-traffic", pd.Port.Health == DeviceHealthState.Active && item4.Calls == num2);
		var (flag, num3) = Sustain(item4, pd, 1, (int _) =>
		{
			pd.Apply(OffOut);
		});
		pd.Apply(Hw(HwMode.Static, new Rgb8(1, 2, 3), 0, 100, 1L, 2));
		t.Check("v12b/ene-pointer-failure-disabled-no-traffic", flag && pd.Port.Health == DeviceHealthState.Disabled && item4.Calls == num3);
		(World, AsusAuraGpuDevice) tuple4 = LegacyReady("10DE:1E07:1043:866A", 42);
		World item5 = tuple4.Item1;
		AsusAuraGpuDevice ld = tuple4.Item2;
		int num4 = item5.FailNext(2);
		ld.Apply(Frame(false, new Rgb8(18, 52, 86)));
		int ok3;
		if (ld.Port.Health == DeviceHealthState.Active && item5.Calls == num4)
		{
			List<(GpuBusKey Key, byte Addr, GpuOpKind Kind, byte Reg, byte[] Data, int ReadLen)> calls3 = item5.Backend.Calls;
			ok3 = ((calls3[calls3.Count - 1].Reg == 4) ? 1 : 0);
		}
		else
		{
			ok3 = 0;
		}
		t.Check("v12b/legacy-colour-failure-not-disabled", (byte)ok3 != 0);
		(bool Alive, int Last) tuple5 = Sustain(item5, ld, 1, (int _) =>
		{
			ld.Apply(Frame(false, new Rgb8(18, 52, 86)));
		});
		bool item6 = tuple5.Alive;
		int item7 = tuple5.Last;
		int ok4;
		if (item6 && ld.Port.Health == DeviceHealthState.Disabled && item5.Calls == item7)
		{
			List<(GpuBusKey Key, byte Addr, GpuOpKind Kind, byte Reg, byte[] Data, int ReadLen)> calls4 = item5.Backend.Calls;
			ok4 = ((calls4[calls4.Count - 1].Reg == 4) ? 1 : 0);
		}
		else
		{
			ok4 = 0;
		}
		t.Check("v12b/legacy-colour-failure-disabled", (byte)ok4 != 0);
		ld.Apply(OffOut);
		ld.Apply(Hw(HwMode.Rainbow, Rgb8.Black, 0, 100, 1L));
		ld.Reinit(RgbReinitReason.GameEdge);
		ld.Apply(Hw(HwMode.Static, new Rgb8(1, 1, 1), 0, 100, 1L));
		t.Check("v12b/legacy-no-mode-or-0e-resend", item5.Calls == item7 && Enumerable.Count(item5.Backend.Calls, ((GpuBusKey Key, byte Addr, GpuOpKind Kind, byte Reg, byte[] Data, int ReadLen) c) => c.Reg == 7) == 1 && !item5.Backend.Calls.Any(((GpuBusKey Key, byte Addr, GpuOpKind Kind, byte Reg, byte[] Data, int ReadLen) c) => c.Reg == 14));
		var (world, _, asusEneGpuDevice) = EneReady("10DE:2684:1043:889C", GpuBusType.Nv, 2);
		asusEneGpuDevice.Apply(OffOut);
		t.Check("v12b/other-gpu-unaffected", asusEneGpuDevice.Port.Health == DeviceHealthState.Active && world.Calls == 221);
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
		var (world, _, asusEneGpuDevice) = EneReady();
		world.Hold.SetPolicy(RgbPolicy.HoldGame);
		int calls = world.Calls;
		RgbOutput output = Hw(HwMode.Rainbow, Rgb8.Black, 50, 100, 9L, 22);
		asusEneGpuDevice.Apply(output);
		t.Eq("hold/game-no-burst-zero-calls", 0, world.Calls - calls);
		t.Check("hold/game-one-burst", asusEneGpuDevice.Port.BeginBurst(9L));
		asusEneGpuDevice.Apply(output);
		asusEneGpuDevice.Port.EndBurst();
		SeqEq(t, "hold/game-burst-writes-hw-mode-once", ModeSeq(5, 2, 0), world.OpsFrom(calls));
		t.Check("hold/game-second-burst-same-rev-refused", !asusEneGpuDevice.Port.BeginBurst(9L));
		calls = world.Calls;
		asusEneGpuDevice.Apply(output);
		t.Eq("hold/game-after-burst-zero-calls", 0, world.Calls - calls);
		t.Check("hold/game-new-rev-burst", asusEneGpuDevice.Port.BeginBurst(10L));
		asusEneGpuDevice.Apply(Hw(HwMode.Rainbow, Rgb8.Black, 50, 100, 10L, 22));
		asusEneGpuDevice.Port.EndBurst();
		t.Eq("hold/game-new-rev-same-output-zero-calls", 0, world.Calls - calls);
		t.Check("hold/game-rescan-allowed", world.G.ForCandidate(world.Row(Ene)).Execute(GpuOp.ReadByte(), new byte[1]) != TxResult.Held);
		var (world2, asusAuraGpuDevice) = LegacyReady("10DE:1B06:1043:85E4", 41);
		world2.Hold.SetPolicy(RgbPolicy.HoldGame);
		int calls2 = world2.Calls;
		asusAuraGpuDevice.Apply(Hw(HwMode.Static, new Rgb8(32, 64, 96), 0, 100, 3L));
		t.Eq("hold/legacy-no-burst-zero-calls", 0, world2.Calls - calls2);
		asusAuraGpuDevice.Port.BeginBurst(3L);
		asusAuraGpuDevice.Apply(Hw(HwMode.Static, new Rgb8(32, 64, 96), 0, 100, 3L));
		asusAuraGpuDevice.Port.EndBurst();
		SeqEq(t, "hold/legacy-burst-static-once", Seq(L(7, 1), L(4, 32), L(5, 64), L(6, 96)), world2.OpsFrom(calls2));
	}

	private static void AdlVectors(RgbTest t)
	{
		var (world, asusAuraGpuDevice) = LegacyReady("1002:731F:1043:04E2", 42, GpuBusType.Amd);
		t.Check("gv-1/aura-amd-magic-hi", IsRbd(world.Backend.Calls[0], 42, 32) && world.Backend.Calls[0].Key.Type == GpuBusType.Amd);
		t.Check("gv-2/aura-amd-magic-lo-pass", world.Backend.Calls.Count == 2 && IsRbd(world.Backend.Calls[1], 42, 33) && asusAuraGpuDevice.Port.Health == DeviceHealthState.Identified);
		t.Check("gv-2/aura-amd-class", asusAuraGpuDevice.Caps.Class == RgbClass.GpuAmd && asusAuraGpuDevice.Caps.StreamMaxFps == 0 && asusAuraGpuDevice.Bus == RgbBusKind.AdlI2c);
		World world2 = new World("1002:731F:1043:04E2", GpuBusType.Amd);
		byte[] array = world2.Backend.SetRegisters(world2.Info.Key, 42);
		array[32] = byte.MaxValue;
		array[33] = byte.MaxValue;
		t.Check("gv-2/aura-amd-ff-ff-fails-no-further-calls", world2.Discover(Aura) == null && world2.Calls == 1 && world2.Writes == 0 && world2.Channel.Execute(GpuOp.ReadByteData(33), new byte[1]) == TxResult.DeviceDisabled && world2.Calls == 1);
		World item = LegacyReady("1002:67DF:1043:0517", 41, GpuBusType.Amd).W;
		t.Check("v5b/legacy-identity-over-adl-op", IsRbd(item.Backend.Calls[0], 41, 32) && IsRbd(item.Backend.Calls[1], 41, 33) && item.Backend.Calls[0].Key.Type == GpuBusType.Amd && item.Writes == 0);
		var (world3, _, asusEneGpuDevice) = EneReady("1002:744C:1043:0506", GpuBusType.Amd, 1);
		SeqEq(t, "gv-3/ene-amd-presence-and-ramp", EneStageAOps(fallback: false), world3.OpsFrom(0).Take(17).ToList());
		t.Check("gv-3/ene-amd-ready", asusEneGpuDevice.LedCount == 1 && asusEneGpuDevice.Caps.Class == RgbClass.GpuAmd && asusEneGpuDevice.Caps.StreamMaxFps == 0 && asusEneGpuDevice.Bus == RgbBusKind.AdlI2c);
		World world4 = new World("1002:744C:1043:0506", GpuBusType.Amd);
		new SimEne(world4).Ramp[0] = 1;
		t.Check("gv-3/ene-amd-first-mismatch-stops", world4.Discover(Ene) == null && world4.Calls == 2 && world4.Writes == 0);
		int calls = world3.Calls;
		asusEneGpuDevice.Apply(Frame(true, new Rgb8(byte.MaxValue, 128, 0)));
		List<string> list = world3.OpsFrom(calls);
		t.Check("gv-4/ene-amd-pointer-then-rbg-block", list.Count == 6 && list[4] == P(33024) && list[5] == K(255, 0, 128));
		(World W, SimEne Sim, AsusEneGpuDevice Dev) tuple3 = EneReady("1002:744C:1043:0506", GpuBusType.Amd, 1);
		World item2 = tuple3.W;
		AsusEneGpuDevice item3 = tuple3.Dev;
		calls = item2.Calls;
		item3.WriteModeRegisters(1, 2, 0);
		SeqEq(t, "gv-5/ene-amd-mode-setter-8-calls", Seq(P(32801), B(1), P(32802), B(2), P(32803), B(0), P(32928), B(1)), item2.OpsFrom(calls));
		calls = item2.Calls;
		item3.WriteModeRegisters(0, 2, 0);
		List<string> list2 = item2.OpsFrom(calls);
		t.Check("gv-5/ene-amd-off-variant", list2.Count == 8 && list2[1] == B(0));
	}

	private static void CapsAndMath(RgbTest t)
	{
		GpuAllowRow row = new World("10DE:2684:1043:889C").Row(Ene);
		t.Check("caps/ene-nv-20-leds-streams", AsusEneGpuDevice.CapsFor(row, 20).StreamMaxFps == 2);
		t.Check("caps/ene-nv-21-leds-hw-only", AsusEneGpuDevice.CapsFor(row, 21).StreamMaxFps == 0 && AsusEneGpuDevice.CapsFor(row, 30).StreamMaxFps == 0);
		World world = new World("1002:744C:1043:0506", GpuBusType.Amd);
		t.Check("caps/ene-amd-never-streams", AsusEneGpuDevice.CapsFor(world.Row(Ene), 1).StreamMaxFps == 0 && AsusEneGpuDevice.CapsFor(world.Row(Ene), 1).Class == RgbClass.GpuAmd);
		RgbHwModes rgbHwModes = RgbHwModes.Static | RgbHwModes.Breath | RgbHwModes.Cycle | RgbHwModes.Rainbow;
		RgbDeviceCaps rgbDeviceCaps = AsusEneGpuDevice.CapsFor(row, 22);
		t.Check("caps/ene-hw-modes", rgbDeviceCaps.HwModes == rgbHwModes && rgbDeviceCaps.HwSpeed && !rgbDeviceCaps.HwBrightness && rgbDeviceCaps.PreferHwForFree && rgbDeviceCaps.Class == RgbClass.GpuNv);
		RgbDeviceCaps rgbDeviceCaps2 = AsusAuraGpuDevice.CapsFor(new World("10DE:1B06:1043:85E4").Row(Aura));
		t.Check("caps/legacy-static-and-hw-only", rgbDeviceCaps2.StreamMaxFps == 0 && rgbDeviceCaps2.HwModes == rgbHwModes && !rgbDeviceCaps2.HwSpeed && rgbDeviceCaps2.Class == RgbClass.GpuNv);
		t.Check("math/speed-map", AsusEneGpuDevice.SpeedByte(0) == 4 && AsusEneGpuDevice.SpeedByte(12) == 4 && AsusEneGpuDevice.SpeedByte(13) == 3 && AsusEneGpuDevice.SpeedByte(50) == 2 && AsusEneGpuDevice.SpeedByte(100) == 0);
		t.Check("math/bright-v3", AsusGpu.Scale(new Rgb8(byte.MaxValue, 128, 0), 50) == new Rgb8(128, 64, 0));
		t.Check("math/bright-v9", AsusGpu.Scale(new Rgb8(200, 100, 50), 50) == new Rgb8(100, 50, 25));
		t.Check("math/bright-100-identity-0-black", AsusGpu.Scale(new Rgb8(18, 52, 86), 100) == new Rgb8(18, 52, 86) && AsusGpu.Scale(new Rgb8(byte.MaxValue, byte.MaxValue, byte.MaxValue), 0) == Rgb8.Black);
		t.Check("math/pointer-byte-order", RgbTest.ToHex(AsusEneGpuDevice.Pointer(32800).Data.Span) == "80 20" && RgbTest.ToHex(AsusEneGpuDevice.Pointer(32928).Data.Span) == "80 A0");
	}

	private static void Pacing(RgbTest t)
	{
		(World W, SimEne Sim, AsusEneGpuDevice Dev) tuple = EneReady();
		SimEne item = tuple.Sim;
		AsusEneGpuDevice item2 = tuple.Dev;
		t.Check("pacer/detection-window-under-gate", MaxWindow(item.Stamps) <= 100 && item2.LedCount == 22, "max window " + MaxWindow(item.Stamps));
		(World W, SimEne Sim, AsusEneGpuDevice Dev) tuple2 = EneReady("10DE:2684:1043:889C", GpuBusType.Nv, 30);
		SimEne item3 = tuple2.Sim;
		AsusEneGpuDevice item4 = tuple2.Dev;
		item4.Apply(Solid(streaming: false, 30, new Rgb8(17, 34, 51)));
		item4.Apply(Solid(streaming: false, 30, new Rgb8(68, 85, 102)));
		bool flag = true;
		for (int i = 0; i < 30; i++)
		{
			flag &= item3.Mem[33120 + 3 * i] == 68 && item3.Mem[33121 + 3 * i] == 102 && item3.Mem[33122 + 3 * i] == 85;
		}
		t.Check("pacer/back-to-back-full-rewrites-complete", flag && item4.Port.Health == DeviceHealthState.Active && MaxWindow(item3.Stamps) <= 100, "max window " + MaxWindow(item3.Stamps));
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
