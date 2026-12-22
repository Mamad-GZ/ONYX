using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ONYX.Rgb.Drivers;

namespace ONYX.Rgb.Testing;

public sealed class ZotacGpuSuite : IRgbSelftestSuite
{
	private sealed class SimV2
	{
		public string Version = "N612E-1011";

		public readonly Dictionary<(int Idle, int Zone), byte[]> State = new Dictionary<(int, int), byte[]>();

		public readonly List<byte[]> Commands = new List<byte[]>();

		private byte[]? _next;

		public static byte[] StateBytes(int idle, int zone, byte mode, string hex, byte speed, byte bright, byte sync = 1, byte on = 1)
		{
			byte[] array = new byte[32];
			Rgb8 rgb = C(hex);
			array[0] = on;
			array[4] = (byte)idle;
			array[5] = (byte)zone;
			array[6] = mode;
			array[7] = rgb.R;
			array[8] = rgb.G;
			array[9] = rgb.B;
			array[10] = speed;
			array[11] = bright;
			array[14] = sync;
			return array;
		}

		public int Respond(in GpuOp op, Span<byte> into)
		{
			if (op.Kind == GpuOpKind.RawWrite)
			{
				byte[] array = op.Data.ToArray();
				if (array.Length == 8 && array[1] == 241)
				{
					_next = new byte[32];
					Encoding.ASCII.GetBytes(Version).CopyTo(_next, 0);
				}
				else if (array.Length == 8 && array[1] == 240)
				{
					_next = (State.TryGetValue((array[5], array[6]), out byte[] value) ? value : new byte[32]);
				}
				else if (array.Length == 21)
				{
					Commands.Add(array);
					if (array[15] == 1)
					{
						State[(array[5], array[6])] = array[1..];
					}
				}
				return 0;
			}
			if (op.Kind == GpuOpKind.RawRead)
			{
				byte[] array2 = _next ?? new byte[32];
				_next = null;
				for (int i = 0; i < op.ReadLen; i++)
				{
					into[i] = (byte)((i < array2.Length) ? array2[i] : 0);
				}
				return 0;
			}
			return -1;
		}
	}

	private sealed class World
	{
		public readonly RgbTrace Trace = new RgbTrace();

		public readonly FakeClock Clock = new FakeClock(1000000L);

		public readonly HoldGate Hold = new HoldGate();

		public readonly SimGpuI2cBackend Backend;

		public readonly ZotacGpuFamily Family = new ZotacGpuFamily();

		public readonly RgbDriverContext Ctx;

		public readonly List<(long Ms, string Text)> Writes = new List<(long, string)>();

		public long Rev;

		public World()
		{
			Backend = new SimGpuI2cBackend(Trace);
			Hold.SetPolicy(RgbPolicy.Animate);
			Ctx = new RgbDriverContext
			{
				Clock = Clock,
				Host = RgbHostKind.Helper,
				Hold = Hold
			};
			RgbLog.ResetLatchesForTest();
			RgbSelftestRunner.Capture.Clear();
			RgbSelftestRunner.Capture.Trace = Trace;
			ZotacGpuFamily.ResetSessionForTest();
		}

		public GpuBusInfo Gpu(string quad, byte addr, SimGpuResponder? responder, int index = 0)
		{
			GpuQuad.TryParse(quad, out var q);
			GpuBusInfo result = Backend.AddBus(index, index + 1, q);
			if (responder != null)
			{
				Backend.Responders[(result.Key, addr)] = delegate(in GpuOp op, Span<byte> into)
				{
					if (op.IsWrite)
					{
						Writes.Add((Clock.NowMs, Render(in op)));
					}
					return responder(in op, into);
				};
			}
			return result;
		}

		public (IRgbDevice? Dev, object? Facts, GpuIdentityChannel? Ch) Discover(GpuBusInfo bus)
		{
			GuardedGpuI2c guardedGpuI2c = new GuardedGpuI2c(Backend, bus, Hold, Clock);
			GpuAllowRow gpuAllowRow = GpuAllowlist.For(bus.Quad, bus.Key.Type).FirstOrDefault(Family.Handles);
			if ((object)gpuAllowRow == null)
			{
				return (Dev: null, Facts: null, Ch: null);
			}
			GpuIdentityChannel gpuIdentityChannel = guardedGpuI2c.ForCandidate(gpuAllowRow);
			if (!Family.Identify(gpuIdentityChannel, gpuAllowRow, Ctx, out object facts))
			{
				return (Dev: null, Facts: facts, Ch: gpuIdentityChannel);
			}
			ZotacGpuFacts zotacGpuFacts = (ZotacGpuFacts)facts;
			string deviceId = "nv:" + gpuAllowRow.Quad.ToString().ToLowerInvariant() + ":" + bus.Key.Index + ":" + gpuAllowRow.Addr7.ToString("x2");
			GpuI2cTarget target = guardedGpuI2c.Bind(gpuIdentityChannel, deviceId, zotacGpuFacts.Caps, zotacGpuFacts.Policy);
			return (Dev: Family.Bind(target, gpuAllowRow, facts, Ctx), Facts: facts, Ch: gpuIdentityChannel);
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
			return string.Join(" | ", Backend.Calls.Skip(from).Select(((GpuBusKey Key, byte Addr, GpuOpKind Kind, byte Reg, byte[] Data, int ReadLen) c) =>
			{
				string text = c.Kind.ToString();
				string text2;
				if (c.Kind == GpuOpKind.RawWrite)
				{
					text2 = "[" + RgbTest.ToHex(c.Data) + "]";
				}
				else
				{
					GpuOpKind item = c.Kind;
					bool flag = ((item == GpuOpKind.ReadByteData || item == GpuOpKind.ReadI2cBlock) ? true : false);
					text2 = (flag ? (" " + c.Reg.ToString("X2")) : "");
				}
				return text + text2;
			}));
		}
	}

	private const string V2Quad = "10DE:2206:19DA:1612";

	private const string TuringQuad = "10DE:1E87:19DA:3500";

	private const string R50Quad = "10DE:2C02:19DA:1762";

	private const string R50Z2Quad = "10DE:2B85:19DA:1761";

	public string Name => "zotac-gpu";

	public int Order => 44;

	public RgbHostKind Host => RgbHostKind.Helper;

	public void Run(RgbTest t)
	{
		(string, Action<RgbTest>)[] array = new (string, Action<RgbTest>)[8]
		{
			("allowlist", Allowlist),
			("shapes", Shapes),
			("v2", V2),
			("v2-unknown", V2Unknown),
			("turing", Turing),
			("rtx50", Rtx50),
			("4a", FourA),
			("never", NeverSent)
		};
		for (int i = 0; i < array.Length; i++)
		{
			var (text, action) = array[i];
			try
			{
				action(t);
			}
			catch (Exception ex)
			{
				t.Check(text + "/threw", ok: false, ex.GetType().Name + " " + ex.StackTrace?.Replace(Environment.NewLine, " | "));
			}
		}
	}

	private static Rgb8 C(string hex)
	{
		Rgb8.TryParseHex(hex, out var c);
		return c;
	}

	private static string Render(in GpuOp op)
	{
		ReadOnlyMemory<byte> data;
		switch (op.Kind)
		{
		case GpuOpKind.RawWrite:
			data = op.Data;
			return "[" + RgbTest.ToHex(data.ToArray()) + "]";
		case GpuOpKind.WriteByteData:
		{
			string text2 = op.Reg.ToString("X2");
			data = op.Data;
			return text2 + "=" + data.Span[0].ToString("X2");
		}
		case GpuOpKind.WriteI2cBlock:
		{
			string text = op.Reg.ToString("X2");
			data = op.Data;
			return text + "=[" + RgbTest.ToHex(data.ToArray()) + "]";
		}
		default:
			return op.Kind.ToString();
		}
	}

	private static long MinGap(List<(long Ms, string Text)> w, int from = 0)
	{
		long num = long.MaxValue;
		for (int i = from + 1; i < w.Count; i++)
		{
			num = Math.Min(num, w[i].Ms - w[i - 1].Ms);
		}
		return num;
	}

	private static void Allowlist(RgbTest t)
	{
		List<GpuAllowRow> list = GpuAllowlist.Rows.Where((GpuAllowRow r) => r.Family == RgbFamily.ZotacGpu).ToList();
		ZotacGpuFamily zotacGpuFamily = new ZotacGpuFamily();
		t.Check("allowlist/25-rows-four-generations", list.Count == 25 && Enumerable.Count(list, (GpuAllowRow r) => r.Variant == "turing") == 4 && Enumerable.Count(list, (GpuAllowRow r) => r.Variant == "v2") == 17 && Enumerable.Count(list, (GpuAllowRow r) => r.Variant == "rtx50") == 3 && Enumerable.Count(list, (GpuAllowRow r) => r.Variant == "4a") == 1, list.Count.ToString());
		t.Check("allowlist/nvidia-19da-addresses", list.All((GpuAllowRow r) => r.Bus == GpuBusType.Nv && r.Quad.Ven == 4318 && r.Quad.SubVen == 6618 && r.Addr7 == ((r.Variant == "rtx50") ? 75 : ((r.Variant == "4a") ? 74 : 73))) && list.All(zotacGpuFamily.Handles) && (from r in list
			where r.Variant == "rtx50"
			select r.Layout into x
			orderby x
			select x).SequenceEqual(new string[3] { "z2", "z2", "z3" }));
		GpuAllowRow gpuAllowRow = list.First((GpuAllowRow r) => r.Variant == "v2");
		t.Check("allowlist/handles-refuses-shifted-rows", !zotacGpuFamily.Handles(gpuAllowRow with
		{
			Addr7 = 75
		}) && !zotacGpuFamily.Handles(gpuAllowRow with
		{
			Variant = "v3"
		}) && !zotacGpuFamily.Handles(gpuAllowRow with
		{
			Bus = GpuBusType.Amd
		}) && !zotacGpuFamily.Handles(gpuAllowRow with
		{
			Quad = gpuAllowRow.Quad with
			{
				SubVen = 5218
			}
		}) && !zotacGpuFamily.Handles(gpuAllowRow with
		{
			Layout = "z3"
		}) && !zotacGpuFamily.Handles(gpuAllowRow with
		{
			Family = RgbFamily.MsiGpu
		}));
		RgbDeviceCaps rgbDeviceCaps = ZotacGpuFamily.CapsFor("v2");
		t.Check("allowlist/caps-no-stream-slow-changes", rgbDeviceCaps.StreamMaxFps == 0 && rgbDeviceCaps.MinChangeMs == 3000 && rgbDeviceCaps.HwModes == (RgbHwModes.Static | RgbHwModes.Breath | RgbHwModes.Cycle) && !ZotacGpuFamily.CapsFor("turing").HwBrightness && RgbWireNames.BrandOf(RgbFamily.ZotacGpu) == "zotac");
	}

	private static void Shapes(RgbTest t)
	{
		GpuAllowRow row = GpuAllowlist.Rows.First((GpuAllowRow r) => r.Family == RgbFamily.ZotacGpu && r.Variant == "v2");
		GpuFamilyShapes gpuFamilyShapes = GpuShapeTable.For(RgbFamily.ZotacGpu, "v2");
		GpuOp op = ZotacGpuSeq.V2Command(0, 2, 1, new ZotacLook(0, C("#ff0000"), 100, 0));
		t.Check("shapes/v2-identity-only-reads-and-queries", gpuFamilyShapes.Known && gpuFamilyShapes.IdentityAllows(ZotacGpuSeq.RawRead(), row) && gpuFamilyShapes.IdentityAllows(ZotacGpuSeq.V2VersionQuery(), row) && gpuFamilyShapes.IdentityAllows(ZotacGpuSeq.V2StateQuery(3), row) && !gpuFamilyShapes.IdentityAllows(in op, row) && gpuFamilyShapes.AllowsShape(in op, row) && !gpuFamilyShapes.IsSave(in op) && !gpuFamilyShapes.AllowsShape(GpuOp.RawWrite(new byte[3] { 160, 1, 2 }), row) && !gpuFamilyShapes.AllowsShape(GpuOp.RawRead(4), row) && !gpuFamilyShapes.AllowsShape(GpuOp.WriteByteData(32, 1), row));
		GpuAllowRow row2 = GpuAllowlist.Rows.First((GpuAllowRow r) => r.Family == RgbFamily.ZotacGpu && r.Variant == "rtx50");
		GpuFamilyShapes gpuFamilyShapes2 = GpuShapeTable.For(RgbFamily.ZotacGpu, "rtx50");
		t.Check("shapes/rtx50", gpuFamilyShapes2.IdentityAllows(GpuOp.ReadByteData(16), row2) && gpuFamilyShapes2.IdentityAllows(GpuOp.ReadI2cBlock(240, 32), row2) && !gpuFamilyShapes2.IdentityAllows(GpuOp.WriteByteData(34, 1), row2) && gpuFamilyShapes2.AllowsShape(GpuOp.WriteByteData(47, 0), row2) && gpuFamilyShapes2.AllowsShape(GpuOp.WriteByteData(23, 1), row2) && !gpuFamilyShapes2.AllowsShape(GpuOp.WriteByteData(17, 1), row2) && !gpuFamilyShapes2.AllowsShape(GpuOp.WriteByteData(48, 1), row2));
		GpuAllowRow row3 = GpuAllowlist.Rows.First((GpuAllowRow r) => r.Family == RgbFamily.ZotacGpu && r.Variant == "turing");
		GpuFamilyShapes gpuFamilyShapes3 = GpuShapeTable.For(RgbFamily.ZotacGpu, "turing");
		t.Check("shapes/turing", gpuFamilyShapes3.IdentityAllows(ZotacGpuSeq.RawRead(), row3) && !gpuFamilyShapes3.IdentityAllows(ZotacGpuSeq.TuringEnable(), row3) && gpuFamilyShapes3.AllowsShape(ZotacGpuSeq.TuringEnable(), row3) && !gpuFamilyShapes3.AllowsShape(in op, row3) && !GpuShapeTable.For(RgbFamily.ZotacGpu, "v3").Known);
	}

	private static void V2(RgbTest t)
	{
		World world = new World();
		SimV2 simV = new SimV2();
		simV.State[(0, 2)] = SimV2.StateBytes(0, 2, 0, "#ff0000", 0, 100, 1, 1);
		GpuBusInfo bus = world.Gpu("10DE:2206:19DA:1612", 73, simV.Respond);
		var (rgbDevice, obj, _) = world.Discover(bus);
		t.Check("v2/identify-reads-version-and-state", rgbDevice != null && obj is ZotacGpuFacts { Variant: "v2", Version: "N612E-1011", Zones: 2, External: false } && world.Writes.Count == 2 && world.Calls() == "RawRead | RawWrite[A0 F1 00 00 00 00 00 00] | RawRead | RawWrite[A0 F0 00 00 00 00 02 00] | RawRead" && simV.Commands.Count == 0, world.Calls());
		ZotacGpuDevice zotacGpuDevice = (ZotacGpuDevice)rgbDevice;
		t.Check("v2/seeded-from-card", zotacGpuDevice.ShadowValid && zotacGpuDevice.Shadow == new ZotacLook(0, C("#ff0000"), 100, 0) && zotacGpuDevice.Brand == "zotac" && zotacGpuDevice.Caps.StreamMaxFps == 0, zotacGpuDevice.FieldLine);
		int count = world.Writes.Count;
		world.Apply(rgbDevice, world.Frame("#ff0000"));
		t.Check("v2/boot-same-look-no-write", world.Writes.Count == count && simV.Commands.Count == 0);
		world.Apply(rgbDevice, world.Frame("#00ff80"));
		t.Check("v2/set-exact-bytes", world.W(count) == "[A0 01 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00] | [A0 01 00 00 00 00 02 00 00 FF 80 00 64 00 00 01 00 00 00 00 00] | [A0 01 00 00 00 01 02 00 00 FF 80 00 64 00 00 01 00 00 00 00 00]" && MinGap(world.Writes, count) >= 20, world.W(count));
		int count2 = world.Writes.Count;
		world.Apply(rgbDevice, world.Frame("#00ff80"));
		t.Check("v2/unchanged-no-write", world.Writes.Count == count2);
		world.Apply(rgbDevice, world.Hw(HwMode.Breath, "#0040ff", 70, 60));
		List<byte[]> commands = simV.Commands;
		byte[] array = commands[commands.Count - 1];
		world.Apply(rgbDevice, world.Hw(HwMode.Cycle, "#123456", 30, 80));
		List<byte[]> commands2 = simV.Commands;
		byte[] array2 = commands2[commands2.Count - 1];
		world.Apply(rgbDevice, world.Off());
		List<byte[]> commands3 = simV.Commands;
		byte[] array3 = commands3[commands3.Count - 1];
		world.Apply(rgbDevice, world.Hw(HwMode.Static, "#ffffff", 0, 50));
		List<byte[]> commands4 = simV.Commands;
		byte[] array4 = commands4[commands4.Count - 1];
		t.Check("v2/modes", array[7] == 1 && array[8] == 0 && array[9] == 64 && array[10] == byte.MaxValue && array[11] == 70 && array[12] == 60 && array2[7] == 2 && array2[8] == 0 && array2[9] == 0 && array2[10] == 0 && array2[11] == 30 && array2[12] == 80 && array3[7] == 0 && array3[8] == 0 && array3[9] == 0 && array3[10] == 0 && array3[12] == 0 && array4[7] == 0 && array4[8] == 128 && array4[12] == 100, RgbTest.ToHex(array) + " / " + RgbTest.ToHex(array3));
		rgbDevice.Reinit(RgbReinitReason.Resume);
		int count3 = simV.Commands.Count;
		world.Apply(rgbDevice, world.Hw(HwMode.Static, "#ffffff", 0, 50));
		t.Check("v2/reinit-resends", simV.Commands.Count == count3 + 3);
		World world2 = new World();
		SimV2 simV2 = new SimV2();
		simV2.State[(0, 2)] = SimV2.StateBytes(0, 2, 0, "#ff0000", 0, 100, 0, 1);
		bool hasValue = ZotacGpuSeq.ParseV2State(simV2.State[(0, 2)], 2).HasValue;
		ZotacGpuDevice zotacGpuDevice2 = (ZotacGpuDevice)world2.Discover(world2.Gpu("10DE:2206:19DA:1612", 73, simV2.Respond)).Dev;
		bool shadowValid = zotacGpuDevice2.ShadowValid;
		world2.Apply(zotacGpuDevice2, world2.Frame("#ff0000"));
		t.Check("v2/foreign-state-not-trusted", !hasValue && !shadowValid && simV2.Commands.Count == 3, hasValue + " " + shadowValid + " " + simV2.Commands.Count);
		World world3 = new World();
		SimV2 simV3 = new SimV2
		{
			Version = "N618A-1015"
		};
		IRgbDevice item = world3.Discover(world3.Gpu("10DE:2204:19DA:1619", 73, simV3.Respond)).Dev;
		world3.Apply(item, world3.Frame("#010203"));
		t.Check("v2/external-strip-sync-zone", simV3.Commands.Count == 3 && simV3.Commands[1][6] == 5 && simV3.Commands[2][6] == 5 && simV3.Commands[2][5] == 1);
	}

	private static void V2Unknown(RgbTest t)
	{
		World world = new World();
		SimV2 simV = new SimV2
		{
			Version = "N999X-0001"
		};
		GpuBusInfo bus = world.Gpu("10DE:2206:19DA:1612", 73, simV.Respond);
		var (rgbDevice, obj, gpuIdentityChannel) = world.Discover(bus);
		t.Check("v2-unknown/refused-with-version-in-log", rgbDevice == null && obj is ZotacGpuRejection { Reason: "zotac_v2_unknown_version" } zotacGpuRejection && zotacGpuRejection.LogLine.Contains("N999X-0001") && simV.Commands.Count == 0 && gpuIdentityChannel.Endpoint.Health.State == DeviceHealthState.Rejected);
		int callCount = world.Backend.CallCount;
		var (rgbDevice2, obj2, _) = world.Discover(bus);
		t.Check("v2-unknown/no-traffic-on-rescan", rgbDevice2 == null && obj2 is ZotacGpuRejection && world.Backend.CallCount == callCount);
		World world2 = new World();
		GpuBusInfo bus2 = world2.Gpu("10DE:2206:19DA:1612", 73, null);
		var (rgbDevice3, obj3, _) = world2.Discover(bus2);
		t.Check("v2-unknown/nack-reason", rgbDevice3 == null && obj3 is ZotacGpuRejection { Reason: "zotac_gpu_v2_read_nack" } && world2.Writes.Count == 0);
		World world3 = new World();
		GpuBusInfo bus3 = world3.Gpu("10DE:2206:1462:1612", 73, new SimV2().Respond);
		IRgbDevice item = world3.Discover(bus3).Dev;
		t.Check("v2-unknown/other-brand-untouched", item == null && world3.Backend.CallCount == 0);
	}

	private static void Turing(RgbTest t)
	{
		World world = new World();
		int reads = 0;
		GpuBusInfo bus = world.Gpu("10DE:1E87:19DA:3500", 73, delegate(in GpuOp op, Span<byte> into)
		{
			if (op.Kind == GpuOpKind.RawRead)
			{
				reads++;
				into[0] = 0;
				return 0;
			}
			return (op.Kind != GpuOpKind.RawWrite) ? (-1) : 0;
		});
		var (rgbDevice, obj, _) = world.Discover(bus);
		t.Check("turing/identify-read-only", rgbDevice != null && obj is ZotacGpuFacts { Variant: "turing" } && world.Writes.Count == 0 && reads == 1);
		world.Apply(rgbDevice, world.Frame("#ff8000"));
		int num = reads;
		t.Check("turing/first-set-enables-then-reads-back", world.W(0) == "[A0 F1 01 00 00 00 00 00] | [A0 00 00 FF 80 00 00 00]" && num == 2, world.W(0));
		int count = world.Writes.Count;
		world.Apply(rgbDevice, world.Hw(HwMode.Breath, "#00ff00", 100, 50));
		world.Apply(rgbDevice, world.Hw(HwMode.Cycle, "#000000", 0, 100));
		t.Check("turing/modes-speed-no-enable-again", world.W(count) == "[A0 00 03 00 80 00 00 00] | [A0 00 04 00 00 00 00 09]" && reads == num + 2 && ZotacGpuSeq.TuringSpeed(100) == 0 && ZotacGpuSeq.TuringSpeed(0) == 9 && ZotacGpuSeq.TuringSpeed(50) == 4, world.W(count));
	}

	private static void FourA(RgbTest t)
	{
		World world = new World();
		byte[] reply = new byte[32];
		Encoding.ASCII.GetBytes("N764E-1001").CopyTo(reply, 0);
		new byte[9] { 1, 0, 255, 0, 0, 45, 10, 8, 0 }.CopyTo(reply, 10);
		bool failWrite = false;
		GpuBusInfo bus = world.Gpu("10DE:2F04:19DA:1764", 74, delegate(in GpuOp op, Span<byte> into)
		{
			if (op.Kind == GpuOpKind.ReadI2cBlock)
			{
				reply.CopyTo(into);
				return 0;
			}
			return (op.Kind != GpuOpKind.WriteI2cBlock || failWrite) ? (-1) : 0;
		});
		var (rgbDevice, obj, _) = world.Discover(bus);
		t.Check("4a/exact-identity-read-only", rgbDevice != null && obj is ZotacGpuFacts { Variant: "4a", Version: "N764E-1001", Zones: 1 } && world.Calls() == "ReadI2cBlock 5A" && world.Writes.Count == 0);
		if (rgbDevice is ZotacGpuDevice zotacGpuDevice)
		{
			world.Apply(rgbDevice, world.Frame("#ff0000"));
			t.Check("4a/seed-avoids-boot-save", zotacGpuDevice.ShadowValid && world.Writes.Count == 0);
			world.Apply(rgbDevice, world.Frame("#123456"));
			t.Eq("4a/static-wire-vector", "5A=[00 01 00 12 34 56 2D 0A 08 00]", world.W(0));
			world.Apply(rgbDevice, world.Frame("#123456"));
			t.Check("4a/unchanged-not-saved-again", world.Writes.Count == 1);
			world.Apply(rgbDevice, world.Hw(HwMode.Breath, "#ff8040", 50, 50));
			t.Eq("4a/breath-speed-brightness-vector", "5A=[00 01 01 80 40 20 7F 0A 08 00]", world.W(1));
			world.Apply(rgbDevice, world.Hw(HwMode.Cycle, "#ffffff", 100, 100));
			t.Eq("4a/cycle-vector", "5A=[00 01 02 00 00 00 00 0A 08 00]", world.W(2));
			world.Apply(rgbDevice, world.Off());
			t.Eq("4a/off-is-static-black", "5A=[00 01 00 00 00 00 2D 0A 08 00]", world.W(3));
			t.Check("4a/no-stream-spacing-and-cooldown", rgbDevice.Caps.StreamMaxFps == 0 && rgbDevice.Caps.MinChangeMs >= 3000 && !rgbDevice.Caps.HwBrightness && MinGap(world.Writes) >= 200);
			failWrite = true;
			world.Apply(rgbDevice, world.Frame("#abcdef"));
			t.Check("4a/failed-write-invalidates-shadow", !zotacGpuDevice.ShadowValid);
			GpuAllowRow gpuAllowRow = GpuAllowlist.Rows.Single((GpuAllowRow r) => r.Variant == "4a" && r.Family == RgbFamily.ZotacGpu);
			GpuFamilyShapes gpuFamilyShapes = GpuShapeTable.For(RgbFamily.ZotacGpu, "4a");
			ZotacGpuWritePolicy zotacGpuWritePolicy = new ZotacGpuWritePolicy("4a");
			byte[] array = new byte[10] { 0, 1, 0, 18, 52, 86, 45, 10, 8, 0 };
			t.Check("4a/identity-disallows-write", gpuFamilyShapes.IdentityAllows(GpuOp.ReadI2cBlock(90, 32), gpuAllowRow) && !gpuFamilyShapes.IdentityAllows(GpuOp.WriteI2cBlock(90, array), gpuAllowRow) && !gpuFamilyShapes.AllowsShape(GpuOp.ReadI2cBlock(91, 32), gpuAllowRow) && !gpuFamilyShapes.AllowsShape(GpuOp.ReadI2cBlock(90, 31), gpuAllowRow));
			bool flag = true;
			(int, int)[] array2 = new (int, int)[7]
			{
				(0, 1),
				(1, 0),
				(2, 3),
				(6, 255),
				(7, 0),
				(8, 0),
				(9, 1)
			};
			for (int num = 0; num < array2.Length; num++)
			{
				(int, int) tuple2 = array2[num];
				int item = tuple2.Item1;
				int item2 = tuple2.Item2;
				byte[] array3 = (byte[])array.Clone();
				array3[item] = (byte)item2;
				flag &= !zotacGpuWritePolicy.Allows(GpuOp.WriteI2cBlock(90, array3));
			}
			t.Check("4a/policy-rejects-reset-off-unknown-fields", (zotacGpuWritePolicy.Allows(GpuOp.WriteI2cBlock(90, array)) & flag) && !zotacGpuWritePolicy.Allows(GpuOp.WriteI2cBlock(91, array)) && !zotacGpuWritePolicy.Allows(GpuOp.RawWrite(array)));
			t.Check("4a/other-pci-or-address-rejected", !world.Family.Handles(gpuAllowRow with
			{
				Quad = gpuAllowRow.Quad with
				{
					SubDev = 5989
				}
			}) && !world.Family.Handles(gpuAllowRow with
			{
				Addr7 = 75
			}));
			World world2 = new World();
			reply[4] = 88;
			(IRgbDevice, object, GpuIdentityChannel) tuple3 = world2.Discover(world2.Gpu("10DE:2F04:19DA:1764", 74, delegate(in GpuOp op, Span<byte> into)
			{
				reply.CopyTo(into);
				return 0;
			}));
			t.Check("4a/unknown-version-no-write", tuple3.Item1 == null && tuple3.Item2 is ZotacGpuRejection { Reason: "zotac_4a_unknown_version" } && world2.Writes.Count == 0);
			reply[10] = 0;
			t.Check("4a/foreign-state-not-seeded", !ZotacGpuSeq.State4A(reply).HasValue && !ZotacGpuSeq.State4A(reply.AsSpan(0, 18)).HasValue);
		}
	}

	private static void Rtx50(RgbTest t)
	{
		World w = new World();
		byte[] array = new byte[256];
		Encoding.ASCII.GetBytes("N762E-1011").CopyTo(array, 240);
		GpuBusInfo bus = w.Gpu("10DE:2C02:19DA:1762", 75, null);
		w.Backend.SetRegisters(bus.Key, 75, array);
		SimGpuResponder inner = w.Backend.Responders[(bus.Key, 75)];
		w.Backend.Responders[(bus.Key, 75)] = delegate(in GpuOp op, Span<byte> into)
		{
			if (op.IsWrite)
			{
				w.Writes.Add((w.Clock.NowMs, Render(in op)));
			}
			return inner(in op, into);
		};
		var (rgbDevice, obj, _) = w.Discover(bus);
		t.Check("rtx50/identify", rgbDevice != null && obj is ZotacGpuFacts { Variant: "rtx50", Zones: 3, Version: "N762E-1011" } && w.Writes.Count == 0 && w.Calls() == "ReadByteData 10 | ReadI2cBlock F0", w.Calls());
		w.Apply(rgbDevice, w.Hw(HwMode.Breath, "#102030", 40, 90));
		string text = string.Join(" | ", from x in w.Writes.Take(17)
			select x.Text);
		t.Check("rtx50/three-zones-exact", w.Writes.Count == 51 && text == "20=00 | 21=00 | 22=02 | 23=10 | 24=20 | 25=30 | 26=00 | 27=00 | 28=00 | 29=5A | 2A=28 | 2B=00 | 2C=00 | 2D=00 | 2E=00 | 2F=00 | 17=01" && w.Writes[17].Text == "20=00" && w.Writes[18].Text == "21=01" && w.Writes[35].Text == "21=02" && w.Writes[50].Text == "17=01" && MinGap(w.Writes) >= 3, text);
		World world = new World();
		GpuBusInfo bus2 = world.Gpu("10DE:2B85:19DA:1761", 75, null);
		world.Backend.SetRegisters(bus2.Key, 75);
		IRgbDevice item = world.Discover(bus2).Dev;
		int callCount = world.Backend.CallCount;
		world.Apply(item, world.Off());
		t.Check("rtx50/two-zones-off-is-static-black", world.Backend.CallCount - callCount == 34 && array.Length == 256 && world.Backend.Calls.Skip(callCount).Count(((GpuBusKey Key, byte Addr, GpuOpKind Kind, byte Reg, byte[] Data, int ReadLen) x) => x.Reg == 34 && x.Data[0] == 1) == 2 && world.Backend.Calls.Skip(callCount).Count(((GpuBusKey Key, byte Addr, GpuOpKind Kind, byte Reg, byte[] Data, int ReadLen) x) => x.Reg == 41 && x.Data[0] == 0) == 2);
	}

	private static void NeverSent(RgbTest t)
	{
		List<string> list = new List<string>();
		(string, string, byte)[] array = new (string, string, byte)[3]
		{
			("v2", "10DE:2206:19DA:1612", 73),
			("turing", "10DE:1E87:19DA:3500", 73),
			("rtx50", "10DE:2B85:19DA:1761", 75)
		};
		for (int i = 0; i < array.Length; i++)
		{
			(string, string, byte) tuple = array[i];
			string item = tuple.Item1;
			string item2 = tuple.Item2;
			byte item3 = tuple.Item3;
			World world = new World();
			GpuBusInfo bus = world.Gpu(item2, item3, null);
			if (item == "rtx50")
			{
				world.Backend.SetRegisters(bus.Key, item3);
			}
			else if (item == "v2")
			{
				world.Backend.Responders[(bus.Key, item3)] = new SimV2().Respond;
			}
			else
			{
				world.Backend.SetRawReply(bus.Key, item3, new byte[32]);
			}
			IRgbDevice item4 = world.Discover(bus).Dev;
			if (item4 == null)
			{
				list.Add(item + ":no-device");
				continue;
			}
			ZotacGpuWritePolicy zotacGpuWritePolicy = new ZotacGpuWritePolicy(item);
			HwMode[] array2 = new HwMode[5]
			{
				HwMode.Off,
				HwMode.Static,
				HwMode.Breath,
				HwMode.Cycle,
				HwMode.Rainbow
			};
			foreach (HwMode m in array2)
			{
				int[] array3 = new int[4] { 0, 1, 50, 100 };
				foreach (int bright in array3)
				{
					int[] array4 = new int[3] { 0, 50, 100 };
					foreach (int speed in array4)
					{
						world.Apply(item4, world.Hw(m, "#abcdef", speed, bright));
						world.Clock.Advance(10L);
					}
				}
			}
			foreach (var item6 in world.Backend.Calls.Where(((GpuBusKey Key, byte Addr, GpuOpKind Kind, byte Reg, byte[] Data, int ReadLen) c) =>
			{
				GpuOpKind item5 = c.Kind;
				return (item5 == GpuOpKind.WriteByteData || item5 == GpuOpKind.RawWrite) ? true : false;
			}))
			{
				GpuOp op = ((item6.Kind == GpuOpKind.RawWrite) ? GpuOp.RawWrite(item6.Data) : GpuOp.WriteByteData(item6.Reg, item6.Data[0]));
				if (!zotacGpuWritePolicy.Allows(in op))
				{
					list.Add(item + ":" + Render(in op));
				}
				if (item == "v2" && item6.Data.Length == 21 && (item6.Data[1] != 1 || item6.Data[2] != 0))
				{
					list.Add("v2 reset/off " + RgbTest.ToHex(item6.Data));
				}
				if (item == "rtx50" && item6.Reg == 17)
				{
					list.Add("rtx50 reload");
				}
			}
		}
		t.Check("never/reset-off-reload-unknown-mode", list.Count == 0, string.Join(", ", list.Take(5)));
		ZotacGpuWritePolicy zotacGpuWritePolicy2 = new ZotacGpuWritePolicy("v2");
		byte[] array5 = ZotacGpuSeq.V2Command(0, 2, 1, new ZotacLook(0, Rgb8.Black, 0, 0)).Data.ToArray();
		array5[2] = 1;
		byte[] array6 = ZotacGpuSeq.V2Command(0, 2, 1, new ZotacLook(0, Rgb8.Black, 0, 0)).Data.ToArray();
		array6[1] = 0;
		byte[] array7 = ZotacGpuSeq.V2Command(0, 2, 1, new ZotacLook(8, Rgb8.Black, 0, 0)).Data.ToArray();
		t.Check("never/policy-refuses", !zotacGpuWritePolicy2.Allows(GpuOp.RawWrite(array5)) && !zotacGpuWritePolicy2.Allows(GpuOp.RawWrite(array6)) && !zotacGpuWritePolicy2.Allows(GpuOp.RawWrite(array7)) && !new ZotacGpuWritePolicy("rtx50").Allows(GpuOp.WriteByteData(17, 1)) && !new ZotacGpuWritePolicy("rtx50").Allows(GpuOp.WriteByteData(34, 8)) && !new ZotacGpuWritePolicy("turing").Allows(GpuOp.RawWrite(new byte[8] { 160, 241, 0, 0, 0, 0, 0, 0 })) && !new ZotacGpuWritePolicy("v3").Allows(ZotacGpuSeq.RawRead()));
	}
}
