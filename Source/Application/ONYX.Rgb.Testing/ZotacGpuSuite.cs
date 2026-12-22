using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ONYX.Rgb.Drivers;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.Rgb.Testing;

public sealed class ZotacGpuSuite : IRgbSelftestSuite
{
	private sealed class SimV2
	{
		public string Version = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.RN();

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
					_next = (State.TryGetValue((array[5], array[6]), out var value) ? value : new byte[32]);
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
			SimGpuResponder responder2 = responder;
			GpuQuad.TryParse(quad, out var q);
			GpuBusInfo result = Backend.AddBus(index, index + 1, q);
			if (responder2 != null)
			{
				Backend.Responders[(result.Key, addr)] = delegate(in GpuOp op, Span<byte> into)
				{
					if (op.IsWrite)
					{
						Writes.Add((Clock.NowMs, Render(in op)));
					}
					return responder2(in op, into);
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
			string deviceId = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eq() + gpuAllowRow.Quad.ToString().ToLowerInvariant() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CU() + bus.Key.Index + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CU() + gpuAllowRow.Addr7.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ER());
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
			return string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qg(), Backend.Calls.Skip(from).Select(delegate((GpuBusKey Key, byte Addr, GpuOpKind Kind, byte Reg, byte[] Data, int ReadLen) c)
			{
				string text = c.Kind.ToString();
				string text2;
				if (c.Kind == GpuOpKind.RawWrite)
				{
					text2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cx() + RgbTest.ToHex(c.Data) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cY();
				}
				else
				{
					GpuOpKind item = c.Kind;
					text2 = ((item == GpuOpKind.ReadByteData || item == GpuOpKind.ReadI2cBlock) ? (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET() + c.Reg.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dt())) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
				}
				return text + text2;
			}));
		}
	}

	private const string V2Quad = "10DE:2206:19DA:1612";

	private const string TuringQuad = "10DE:1E87:19DA:3500";

	private const string R50Quad = "10DE:2C02:19DA:1762";

	private const string R50Z2Quad = "10DE:2B85:19DA:1761";

	public string Name => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FWK();

	public int Order => 44;

	public RgbHostKind Host => RgbHostKind.Helper;

	public void Run(RgbTest t)
	{
		(string, Action<RgbTest>)[] array = new(string, Action<RgbTest>)[8]
		{
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FWk(), Allowlist),
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FWL(), Shapes),
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eb(), V2),
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FWl(), V2Unknown),
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EE(), Turing),
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ee(), Rtx50),
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EF(), FourA),
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aDS(), NeverSent)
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
				t.Check(text + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FFt(), ok: false, ex.GetType().Name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET() + ex.StackTrace?.Replace(Environment.NewLine, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qg()));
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
		{
			string text5 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cx();
			data = op.Data;
			return text5 + RgbTest.ToHex(data.ToArray()) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cY();
		}
		case GpuOpKind.WriteByteData:
		{
			string text3 = op.Reg.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dt());
			string text4 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cz();
			data = op.Data;
			return text3 + text4 + data.Span[0].ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dt());
		}
		case GpuOpKind.WriteI2cBlock:
		{
			string text = op.Reg.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dt());
			string text2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FPT();
			data = op.Data;
			return text + text2 + RgbTest.ToHex(data.ToArray()) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cY();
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
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FWM(), list.Count == 25 && list.Count((GpuAllowRow r) => r.Variant == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EE()) == 4 && list.Count((GpuAllowRow r) => r.Variant == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eb()) == 17 && list.Count((GpuAllowRow r) => r.Variant == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ee()) == 3 && list.Count((GpuAllowRow r) => r.Variant == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EF()) == 1, list.Count.ToString());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FWm(), list.All((GpuAllowRow r) => r.Bus == GpuBusType.Nv && r.Quad.Ven == 4318 && r.Quad.SubVen == 6618 && r.Addr7 == ((r.Variant == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ee()) ? 75 : ((r.Variant == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EF()) ? 74 : 73))) && list.All(zotacGpuFamily.Handles) && (from r in list
			where r.Variant == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ee()
			select r.Layout into x
			orderby x
			select x).SequenceEqual(new string[3]
		{
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FWN(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FWN(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FWn()
		}), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		GpuAllowRow gpuAllowRow = list.First((GpuAllowRow r) => r.Variant == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eb());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FWO(), !zotacGpuFamily.Handles(gpuAllowRow with
		{
			Addr7 = 75
		}) && !zotacGpuFamily.Handles(gpuAllowRow with
		{
			Variant = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ed()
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
			Layout = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FWn()
		}) && !zotacGpuFamily.Handles(gpuAllowRow with
		{
			Family = RgbFamily.MsiGpu
		}), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		RgbDeviceCaps rgbDeviceCaps = ZotacGpuFamily.CapsFor(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eb());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FWo(), rgbDeviceCaps.StreamMaxFps == 0 && rgbDeviceCaps.MinChangeMs == 3000 && rgbDeviceCaps.HwModes == (RgbHwModes.Static | RgbHwModes.Breath | RgbHwModes.Cycle) && !ZotacGpuFamily.CapsFor(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EE()).HwBrightness && RgbWireNames.BrandOf(RgbFamily.ZotacGpu) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.LC(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
	}

	private static void Shapes(RgbTest t)
	{
		GpuAllowRow row = GpuAllowlist.Rows.First((GpuAllowRow r) => r.Family == RgbFamily.ZotacGpu && r.Variant == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eb());
		GpuFamilyShapes gpuFamilyShapes = GpuShapeTable.For(RgbFamily.ZotacGpu, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eb());
		GpuOp op = ZotacGpuSeq.V2Command(0, 2, 1, new ZotacLook(0, C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fbw()), 100, 0));
		string row2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FWP();
		int ok;
		GpuOp op2;
		if (gpuFamilyShapes.Known)
		{
			op2 = ZotacGpuSeq.RawRead();
			if (gpuFamilyShapes.IdentityAllows(in op2, row))
			{
				GpuOp op3 = ZotacGpuSeq.V2VersionQuery();
				if (gpuFamilyShapes.IdentityAllows(in op3, row))
				{
					GpuOp op4 = ZotacGpuSeq.V2StateQuery(3);
					if (gpuFamilyShapes.IdentityAllows(in op4, row) && !gpuFamilyShapes.IdentityAllows(in op, row) && gpuFamilyShapes.AllowsShape(in op, row) && !gpuFamilyShapes.IsSave(in op))
					{
						GpuOp op5 = GpuOp.RawWrite(new byte[3] { 160, 1, 2 });
						if (!gpuFamilyShapes.AllowsShape(in op5, row))
						{
							GpuOp op6 = GpuOp.RawRead(4);
							if (!gpuFamilyShapes.AllowsShape(in op6, row))
							{
								GpuOp op7 = GpuOp.WriteByteData(32, 1);
								ok = ((!gpuFamilyShapes.AllowsShape(in op7, row)) ? 1 : 0);
								goto IL_0115;
							}
						}
					}
				}
			}
		}
		ok = 0;
		goto IL_0115;
		IL_0115:
		t.Check(row2, (byte)ok != 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		GpuAllowRow row3 = GpuAllowlist.Rows.First((GpuAllowRow r) => r.Family == RgbFamily.ZotacGpu && r.Variant == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ee());
		GpuFamilyShapes gpuFamilyShapes2 = GpuShapeTable.For(RgbFamily.ZotacGpu, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ee());
		string row4 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FWp();
		op2 = GpuOp.ReadByteData(16);
		int ok2;
		if (gpuFamilyShapes2.IdentityAllows(in op2, row3))
		{
			GpuOp op3 = GpuOp.ReadI2cBlock(240, 32);
			if (gpuFamilyShapes2.IdentityAllows(in op3, row3))
			{
				GpuOp op4 = GpuOp.WriteByteData(34, 1);
				if (!gpuFamilyShapes2.IdentityAllows(in op4, row3))
				{
					GpuOp op5 = GpuOp.WriteByteData(47, 0);
					if (gpuFamilyShapes2.AllowsShape(in op5, row3))
					{
						GpuOp op6 = GpuOp.WriteByteData(23, 1);
						if (gpuFamilyShapes2.AllowsShape(in op6, row3))
						{
							GpuOp op7 = GpuOp.WriteByteData(17, 1);
							if (!gpuFamilyShapes2.AllowsShape(in op7, row3))
							{
								GpuOp op8 = GpuOp.WriteByteData(48, 1);
								ok2 = ((!gpuFamilyShapes2.AllowsShape(in op8, row3)) ? 1 : 0);
								goto IL_0201;
							}
						}
					}
				}
			}
		}
		ok2 = 0;
		goto IL_0201;
		IL_02aa:
		object row5;
		int ok3;
		t.Check((string)row5, (byte)ok3 != 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		return;
		IL_0201:
		t.Check(row4, (byte)ok2 != 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		GpuAllowRow row6 = GpuAllowlist.Rows.First((GpuAllowRow r) => r.Family == RgbFamily.ZotacGpu && r.Variant == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EE());
		GpuFamilyShapes gpuFamilyShapes3 = GpuShapeTable.For(RgbFamily.ZotacGpu, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EE());
		row5 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FWQ();
		op2 = ZotacGpuSeq.RawRead();
		if (gpuFamilyShapes3.IdentityAllows(in op2, row6))
		{
			GpuOp op3 = ZotacGpuSeq.TuringEnable();
			if (!gpuFamilyShapes3.IdentityAllows(in op3, row6))
			{
				GpuOp op4 = ZotacGpuSeq.TuringEnable();
				if (gpuFamilyShapes3.AllowsShape(in op4, row6) && !gpuFamilyShapes3.AllowsShape(in op, row6))
				{
					ok3 = ((!GpuShapeTable.For(RgbFamily.ZotacGpu, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ed()).Known) ? 1 : 0);
					goto IL_02aa;
				}
			}
		}
		ok3 = 0;
		goto IL_02aa;
	}

	private static void V2(RgbTest t)
	{
		World world = new World();
		SimV2 simV = new SimV2();
		simV.State[(0, 2)] = SimV2.StateBytes(0, 2, 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fbw(), 0, 100, 1, 1);
		GpuBusInfo bus = world.Gpu(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FWq(), 73, simV.Respond);
		var (rgbDevice, obj, _) = world.Discover(bus);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FWR(), rgbDevice != null && obj is ZotacGpuFacts zotacGpuFacts && zotacGpuFacts.Variant == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eb() && zotacGpuFacts.Version == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.RN() && zotacGpuFacts.Zones == 2 && !zotacGpuFacts.External && world.Writes.Count == 2 && world.Calls() == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FWr() && simV.Commands.Count == 0, world.Calls());
		ZotacGpuDevice zotacGpuDevice = (ZotacGpuDevice)rgbDevice;
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FWS(), zotacGpuDevice.ShadowValid && zotacGpuDevice.Shadow == new ZotacLook(0, C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fbw()), 100, 0) && zotacGpuDevice.Brand == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.LC() && zotacGpuDevice.Caps.StreamMaxFps == 0, zotacGpuDevice.FieldLine);
		int count = world.Writes.Count;
		world.Apply(rgbDevice, world.Frame(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fbw()));
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FWs(), world.Writes.Count == count && simV.Commands.Count == 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		world.Apply(rgbDevice, world.Frame(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FtU()));
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FWT(), world.W(count) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FWt() && MinGap(world.Writes, count) >= 20, world.W(count));
		int count2 = world.Writes.Count;
		world.Apply(rgbDevice, world.Frame(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FtU()));
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FWU(), world.Writes.Count == count2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		world.Apply(rgbDevice, world.Hw(HwMode.Breath, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FWu(), 70, 60));
		List<byte[]> commands = simV.Commands;
		byte[] array = commands[commands.Count - 1];
		world.Apply(rgbDevice, world.Hw(HwMode.Cycle, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bDa(), 30, 80));
		List<byte[]> commands2 = simV.Commands;
		byte[] array2 = commands2[commands2.Count - 1];
		world.Apply(rgbDevice, world.Off());
		List<byte[]> commands3 = simV.Commands;
		byte[] array3 = commands3[commands3.Count - 1];
		world.Apply(rgbDevice, world.Hw(HwMode.Static, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.HG(), 0, 50));
		List<byte[]> commands4 = simV.Commands;
		byte[] array4 = commands4[commands4.Count - 1];
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FWV(), array[7] == 1 && array[8] == 0 && array[9] == 64 && array[10] == byte.MaxValue && array[11] == 70 && array[12] == 60 && array2[7] == 2 && array2[8] == 0 && array2[9] == 0 && array2[10] == 0 && array2[11] == 30 && array2[12] == 80 && array3[7] == 0 && array3[8] == 0 && array3[9] == 0 && array3[10] == 0 && array3[12] == 0 && array4[7] == 0 && array4[8] == 128 && array4[12] == 100, RgbTest.ToHex(array) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ask() + RgbTest.ToHex(array3));
		rgbDevice.Reinit(RgbReinitReason.Resume);
		int count3 = simV.Commands.Count;
		world.Apply(rgbDevice, world.Hw(HwMode.Static, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.HG(), 0, 50));
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FWv(), simV.Commands.Count == count3 + 3, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		World world2 = new World();
		SimV2 simV2 = new SimV2();
		simV2.State[(0, 2)] = SimV2.StateBytes(0, 2, 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fbw(), 0, 100, 0, 1);
		bool hasValue = ZotacGpuSeq.ParseV2State(simV2.State[(0, 2)], 2).HasValue;
		ZotacGpuDevice zotacGpuDevice2 = (ZotacGpuDevice)world2.Discover(world2.Gpu(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FWq(), 73, simV2.Respond)).Dev;
		bool shadowValid = zotacGpuDevice2.ShadowValid;
		world2.Apply(zotacGpuDevice2, world2.Frame(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fbw()));
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FWW(), !hasValue && !shadowValid && simV2.Commands.Count == 3, hasValue + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET() + shadowValid + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET() + simV2.Commands.Count);
		World world3 = new World();
		SimV2 simV3 = new SimV2
		{
			Version = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.RP()
		};
		IRgbDevice item = world3.Discover(world3.Gpu(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FWw(), 73, simV3.Respond)).Dev;
		world3.Apply(item, world3.Frame(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FEI()));
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FWX(), simV3.Commands.Count == 3 && simV3.Commands[1][6] == 5 && simV3.Commands[2][6] == 5 && simV3.Commands[2][5] == 1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
	}

	private static void V2Unknown(RgbTest t)
	{
		World world = new World();
		SimV2 simV = new SimV2
		{
			Version = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FWx()
		};
		GpuBusInfo bus = world.Gpu(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FWq(), 73, simV.Respond);
		var (rgbDevice, obj, gpuIdentityChannel) = world.Discover(bus);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FWY(), rgbDevice == null && obj is ZotacGpuRejection zotacGpuRejection && zotacGpuRejection.Reason == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FWy() && zotacGpuRejection.LogLine.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FWx()) && simV.Commands.Count == 0 && gpuIdentityChannel.Endpoint.Health.State == DeviceHealthState.Rejected, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		int callCount = world.Backend.CallCount;
		var (rgbDevice2, obj2, _) = world.Discover(bus);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FWZ(), rgbDevice2 == null && obj2 is ZotacGpuRejection && world.Backend.CallCount == callCount, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		World world2 = new World();
		GpuBusInfo bus2 = world2.Gpu(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FWq(), 73, null);
		var (rgbDevice3, obj3, _) = world2.Discover(bus2);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FWz(), rgbDevice3 == null && obj3 is ZotacGpuRejection zotacGpuRejection2 && zotacGpuRejection2.Reason == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FwA() && world2.Writes.Count == 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		World world3 = new World();
		GpuBusInfo bus3 = world3.Gpu(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fwa(), 73, new SimV2().Respond);
		IRgbDevice item = world3.Discover(bus3).Dev;
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FwB(), item == null && world3.Backend.CallCount == 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
	}

	private static void Turing(RgbTest t)
	{
		World world = new World();
		int reads = 0;
		GpuBusInfo bus = world.Gpu(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fwb(), 73, delegate(in GpuOp op, Span<byte> into)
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
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FwC(), rgbDevice != null && obj is ZotacGpuFacts zotacGpuFacts && zotacGpuFacts.Variant == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EE() && world.Writes.Count == 0 && reads == 1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		world.Apply(rgbDevice, world.Frame(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fit()));
		int num = reads;
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fwc(), world.W(0) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FwD() && num == 2, world.W(0));
		int count = world.Writes.Count;
		world.Apply(rgbDevice, world.Hw(HwMode.Breath, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FEg(), 100, 50));
		world.Apply(rgbDevice, world.Hw(HwMode.Cycle, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FCe(), 0, 100));
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fwd(), world.W(count) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FwE() && reads == num + 2 && ZotacGpuSeq.TuringSpeed(100) == 0 && ZotacGpuSeq.TuringSpeed(0) == 9 && ZotacGpuSeq.TuringSpeed(50) == 4, world.W(count));
	}

	private static void FourA(RgbTest t)
	{
		World world = new World();
		byte[] reply = new byte[32];
		Encoding.ASCII.GetBytes(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fwe()).CopyTo(reply, 0);
		new byte[9] { 1, 0, 255, 0, 0, 45, 10, 8, 0 }.CopyTo(reply, 10);
		bool failWrite = false;
		GpuBusInfo bus = world.Gpu(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FwF(), 74, delegate(in GpuOp op, Span<byte> into)
		{
			if (op.Kind == GpuOpKind.ReadI2cBlock)
			{
				reply.CopyTo(into);
				return 0;
			}
			return (op.Kind != GpuOpKind.WriteI2cBlock || failWrite) ? (-1) : 0;
		});
		var (rgbDevice, obj, _) = world.Discover(bus);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fwf(), rgbDevice != null && obj is ZotacGpuFacts zotacGpuFacts && zotacGpuFacts.Variant == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EF() && zotacGpuFacts.Version == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fwe() && zotacGpuFacts.Zones == 1 && world.Calls() == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FwG() && world.Writes.Count == 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		if (!(rgbDevice is ZotacGpuDevice zotacGpuDevice))
		{
			return;
		}
		world.Apply(rgbDevice, world.Frame(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fbw()));
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fwg(), zotacGpuDevice.ShadowValid && world.Writes.Count == 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		world.Apply(rgbDevice, world.Frame(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bDa()));
		t.Eq(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FwH(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fwh(), world.W(0));
		world.Apply(rgbDevice, world.Frame(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bDa()));
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FwI(), world.Writes.Count == 1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		world.Apply(rgbDevice, world.Hw(HwMode.Breath, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fwi(), 50, 50));
		t.Eq(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FwJ(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fwj(), world.W(1));
		world.Apply(rgbDevice, world.Hw(HwMode.Cycle, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.HG(), 100, 100));
		t.Eq(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FwK(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fwk(), world.W(2));
		world.Apply(rgbDevice, world.Off());
		t.Eq(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FwL(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fwl(), world.W(3));
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FwM(), rgbDevice.Caps.StreamMaxFps == 0 && rgbDevice.Caps.MinChangeMs >= 3000 && !rgbDevice.Caps.HwBrightness && MinGap(world.Writes) >= 200, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		failWrite = true;
		world.Apply(rgbDevice, world.Frame(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fwm()));
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FwN(), !zotacGpuDevice.ShadowValid, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		GpuAllowRow gpuAllowRow = GpuAllowlist.Rows.Single((GpuAllowRow r) => r.Variant == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EF() && r.Family == RgbFamily.ZotacGpu);
		GpuFamilyShapes gpuFamilyShapes = GpuShapeTable.For(RgbFamily.ZotacGpu, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EF());
		ZotacGpuWritePolicy zotacGpuWritePolicy = new ZotacGpuWritePolicy(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EF());
		byte[] array = new byte[10] { 0, 1, 0, 18, 52, 86, 45, 10, 8, 0 };
		string row = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fwn();
		GpuOp op2 = GpuOp.ReadI2cBlock(90, 32);
		int ok;
		if (gpuFamilyShapes.IdentityAllows(in op2, gpuAllowRow))
		{
			GpuOp op3 = GpuOp.WriteI2cBlock(90, array);
			if (!gpuFamilyShapes.IdentityAllows(in op3, gpuAllowRow))
			{
				GpuOp op4 = GpuOp.ReadI2cBlock(91, 32);
				if (!gpuFamilyShapes.AllowsShape(in op4, gpuAllowRow))
				{
					GpuOp op5 = GpuOp.ReadI2cBlock(90, 31);
					ok = ((!gpuFamilyShapes.AllowsShape(in op5, gpuAllowRow)) ? 1 : 0);
					goto IL_0373;
				}
			}
		}
		ok = 0;
		goto IL_0373;
		IL_04ad:
		object row2;
		int ok2;
		t.Check((string)row2, (byte)ok2 != 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fwo(), !world.Family.Handles(gpuAllowRow with
		{
			Quad = gpuAllowRow.Quad with
			{
				SubDev = 5989
			}
		}) && !world.Family.Handles(gpuAllowRow with
		{
			Addr7 = 75
		}), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		World world2 = new World();
		reply[4] = 88;
		(IRgbDevice, object, GpuIdentityChannel) tuple2 = world2.Discover(world2.Gpu(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FwF(), 74, delegate(in GpuOp op, Span<byte> into)
		{
			reply.CopyTo(into);
			return 0;
		}));
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FwP(), tuple2.Item1 == null && tuple2.Item2 is ZotacGpuRejection zotacGpuRejection && zotacGpuRejection.Reason == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fwp() && world2.Writes.Count == 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		reply[10] = 0;
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FwQ(), !ZotacGpuSeq.State4A(reply).HasValue && !ZotacGpuSeq.State4A(reply.AsSpan(0, 18)).HasValue, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		return;
		IL_0373:
		t.Check(row, (byte)ok != 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		bool flag = true;
		(int, int)[] array2 = new(int, int)[7]
		{
			(0, 1),
			(1, 0),
			(2, 3),
			(6, 255),
			(7, 0),
			(8, 0),
			(9, 1)
		};
		for (int i = 0; i < array2.Length; i++)
		{
			(int, int) tuple3 = array2[i];
			int item = tuple3.Item1;
			int item2 = tuple3.Item2;
			byte[] array3 = (byte[])array.Clone();
			array3[item] = (byte)item2;
			bool num = flag;
			op2 = GpuOp.WriteI2cBlock(90, array3);
			flag = num & !zotacGpuWritePolicy.Allows(in op2);
		}
		row2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FwO();
		op2 = GpuOp.WriteI2cBlock(90, array);
		if (zotacGpuWritePolicy.Allows(in op2) && flag)
		{
			GpuOp op3 = GpuOp.WriteI2cBlock(91, array);
			if (!zotacGpuWritePolicy.Allows(in op3))
			{
				GpuOp op4 = GpuOp.RawWrite(array);
				ok2 = ((!zotacGpuWritePolicy.Allows(in op4)) ? 1 : 0);
				goto IL_04ad;
			}
		}
		ok2 = 0;
		goto IL_04ad;
	}

	private static void Rtx50(RgbTest t)
	{
		World w = new World();
		byte[] array = new byte[256];
		Encoding.ASCII.GetBytes(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fwq()).CopyTo(array, 240);
		GpuBusInfo bus = w.Gpu(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FwR(), 75, null);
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
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fwr(), rgbDevice != null && obj is ZotacGpuFacts zotacGpuFacts && zotacGpuFacts.Variant == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ee() && zotacGpuFacts.Zones == 3 && zotacGpuFacts.Version == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fwq() && w.Writes.Count == 0 && w.Calls() == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FwS(), w.Calls());
		w.Apply(rgbDevice, w.Hw(HwMode.Breath, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Foz(), 40, 90));
		string text = string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qg(), from x in w.Writes.Take(17)
			select x.Text);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fws(), w.Writes.Count == 51 && text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FwT() && w.Writes[17].Text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fwt() && w.Writes[18].Text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FwU() && w.Writes[35].Text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fwu() && w.Writes[50].Text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FwV() && MinGap(w.Writes) >= 3, text);
		World world = new World();
		GpuBusInfo bus2 = world.Gpu(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fwv(), 75, null);
		world.Backend.SetRegisters(bus2.Key, 75);
		IRgbDevice item = world.Discover(bus2).Dev;
		int callCount = world.Backend.CallCount;
		world.Apply(item, world.Off());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FwW(), world.Backend.CallCount - callCount == 34 && array.Length == 256 && world.Backend.Calls.Skip(callCount).Count(((GpuBusKey Key, byte Addr, GpuOpKind Kind, byte Reg, byte[] Data, int ReadLen) x) => x.Reg == 34 && x.Data[0] == 1) == 2 && world.Backend.Calls.Skip(callCount).Count(((GpuBusKey Key, byte Addr, GpuOpKind Kind, byte Reg, byte[] Data, int ReadLen) x) => x.Reg == 41 && x.Data[0] == 0) == 2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
	}

	private static void NeverSent(RgbTest t)
	{
		List<string> list = new List<string>();
		(string, string, byte)[] array = new(string, string, byte)[3]
		{
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eb(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FWq(), 73),
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EE(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fwb(), 73),
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ee(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fwv(), 75)
		};
		for (int i = 0; i < array.Length; i++)
		{
			(string, string, byte) tuple = array[i];
			string item = tuple.Item1;
			string item2 = tuple.Item2;
			byte item3 = tuple.Item3;
			World world = new World();
			GpuBusInfo bus = world.Gpu(item2, item3, null);
			if (item == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ee())
			{
				world.Backend.SetRegisters(bus.Key, item3);
			}
			else if (item == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eb())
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
				list.Add(item + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fww());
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
						world.Apply(item4, world.Hw(m, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fwm(), speed, bright));
						world.Clock.Advance(10L);
					}
				}
			}
			foreach (var item6 in world.Backend.Calls.Where(delegate((GpuBusKey Key, byte Addr, GpuOpKind Kind, byte Reg, byte[] Data, int ReadLen) c)
			{
				GpuOpKind item5 = c.Kind;
				return (item5 == GpuOpKind.WriteByteData || item5 == GpuOpKind.RawWrite) ? true : false;
			}))
			{
				GpuOp op = ((item6.Kind == GpuOpKind.RawWrite) ? GpuOp.RawWrite(item6.Data) : GpuOp.WriteByteData(item6.Reg, item6.Data[0]));
				if (!zotacGpuWritePolicy.Allows(in op))
				{
					list.Add(item + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CU() + Render(in op));
				}
				if (item == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eb() && item6.Data.Length == 21 && (item6.Data[1] != 1 || item6.Data[2] != 0))
				{
					list.Add(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FwX() + RgbTest.ToHex(item6.Data));
				}
				if (item == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ee() && item6.Reg == 17)
				{
					list.Add(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fwx());
				}
			}
		}
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FwY(), list.Count == 0, string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oW(), list.Take(5)));
		ZotacGpuWritePolicy zotacGpuWritePolicy2 = new ZotacGpuWritePolicy(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eb());
		byte[] array5 = ZotacGpuSeq.V2Command(0, 2, 1, new ZotacLook(0, Rgb8.Black, 0, 0)).Data.ToArray();
		array5[2] = 1;
		byte[] array6 = ZotacGpuSeq.V2Command(0, 2, 1, new ZotacLook(0, Rgb8.Black, 0, 0)).Data.ToArray();
		array6[1] = 0;
		byte[] array7 = ZotacGpuSeq.V2Command(0, 2, 1, new ZotacLook(8, Rgb8.Black, 0, 0)).Data.ToArray();
		string row = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fwy();
		GpuOp op2 = GpuOp.RawWrite(array5);
		int ok;
		if (!zotacGpuWritePolicy2.Allows(in op2))
		{
			GpuOp op3 = GpuOp.RawWrite(array6);
			if (!zotacGpuWritePolicy2.Allows(in op3))
			{
				GpuOp op4 = GpuOp.RawWrite(array7);
				if (!zotacGpuWritePolicy2.Allows(in op4))
				{
					ZotacGpuWritePolicy zotacGpuWritePolicy3 = new ZotacGpuWritePolicy(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ee());
					GpuOp op5 = GpuOp.WriteByteData(17, 1);
					if (!zotacGpuWritePolicy3.Allows(in op5))
					{
						ZotacGpuWritePolicy zotacGpuWritePolicy4 = new ZotacGpuWritePolicy(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ee());
						GpuOp op6 = GpuOp.WriteByteData(34, 8);
						if (!zotacGpuWritePolicy4.Allows(in op6))
						{
							ZotacGpuWritePolicy zotacGpuWritePolicy5 = new ZotacGpuWritePolicy(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EE());
							GpuOp op7 = GpuOp.RawWrite(new byte[8] { 160, 241, 0, 0, 0, 0, 0, 0 });
							if (!zotacGpuWritePolicy5.Allows(in op7))
							{
								ZotacGpuWritePolicy zotacGpuWritePolicy6 = new ZotacGpuWritePolicy(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ed());
								GpuOp op8 = ZotacGpuSeq.RawRead();
								ok = ((!zotacGpuWritePolicy6.Allows(in op8)) ? 1 : 0);
								goto IL_04d2;
							}
						}
					}
				}
			}
		}
		ok = 0;
		goto IL_04d2;
		IL_04d2:
		t.Check(row, (byte)ok != 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
	}
}
