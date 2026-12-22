using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using ONYX.Rgb.Drivers;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.Rgb.Testing;

public sealed class AdlSuite : IRgbSelftestSuite
{
	private sealed class World
	{
		public readonly RgbTrace Trace = new RgbTrace();

		public readonly FakeClock Clock = new FakeClock(1000000L);

		public readonly SimAdlApi Api;

		public readonly AdlI2cBackend Backend;

		public IReadOnlyList<GpuBusInfo> Buses => Backend.Enumerate();

		public World(params (int Index, int Bus, string Pnp)[] adapters)
		{
			Api = new SimAdlApi(Trace);
			for (int i = 0; i < adapters.Length; i++)
			{
				(int, int, string) tuple = adapters[i];
				Api.Adapters.Add(new SimAdlApi.Adapter(tuple.Item1, tuple.Item2, tuple.Item3));
			}
			Backend = new AdlI2cBackend(Api, Clock);
			RgbLog.ResetLatchesForTest();
			RgbSelftestRunner.Capture.Clear();
			RgbSelftestRunner.Capture.Trace = Trace;
		}

		public GpuBusKey Key0()
		{
			IReadOnlyList<GpuBusInfo> readOnlyList = Backend.Enumerate();
			if (readOnlyList.Count <= 0)
			{
				return new GpuBusKey(GpuBusType.Amd, -1, -1);
			}
			return readOnlyList[0].Key;
		}

		public int Do(GpuBusKey key, byte addr7, GpuOp op, byte[]? into = null)
		{
			return Backend.Execute(key, addr7, in op, into ?? Array.Empty<byte>());
		}

		public string Rec(int i)
		{
			if (i >= Api.Calls.Count)
			{
				return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gfQ() + i + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.QV();
			}
			return Api.Calls[i].Record.ToString();
		}

		public string Hexes(int from, int count)
		{
			return string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qg(), from c in Api.Calls.Skip(@from).Take(count)
				select c.Hex);
		}
	}

	private const string PnpAura5700 = "PCI\\VEN_1002&DEV_731F&SUBSYS_04E21043&REV_C1";

	private const string PnpAura580 = "PCI\\VEN_1002&DEV_67DF&SUBSYS_05171043&REV_E7";

	private const string PnpEne7900 = "PCI\\VEN_1002&DEV_744C&SUBSYS_05061043&REV_C8";

	private const string PnpSapphire9070 = "PCI\\VEN_1002&DEV_7550&SUBSYS_E4891DA2&REV_C0";

	private const string PnpGb9070Dual = "PCI\\VEN_1002&DEV_7550&SUBSYS_24241458&REV_C0";

	private const string PnpGb7900 = "PCI\\VEN_1002&DEV_744C&SUBSYS_240E1458&REV_C8";

	private const string PnpApu = "PCI\\VEN_1002&DEV_164E&SUBSYS_88771043&REV_C1";

	private const string PnpSapphire7900 = "PCI\\VEN_1002&DEV_744C&SUBSYS_E4711DA2&REV_C8";

	private const string PnpSapphire6700 = "PCI\\VEN_1002&DEV_73DF&SUBSYS_E4451DA2&REV_C1";

	public string Name => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eUs();

	public int Order => 22;

	public RgbHostKind Host => RgbHostKind.Helper;

	public void Run(RgbTest t)
	{
		Layout(t);
		AsusV5b(t);
		MsiV1(t);
		Gv1Gv2(t);
		Gv3(t);
		Gv4Gv5(t);
		Gv6(t);
		Gv7(t);
		Gv8(t);
		Gv9(t);
		Gv10(t);
		Gv11(t);
		Gv12(t);
		SapphireLookups(t);
		SapphireGv16(t);
		EnvErrors(t);
		CreateAndLifecycle(t);
		Buffers(t);
		Slow(t);
		Stack(t);
	}

	private static void MsiV1(RgbTest t)
	{
		World world = new World((0, 1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BhL()), (7, 3, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eUT()));
		GpuBusInfo bus = world.Buses.Single((GpuBusInfo b) => b.Key.Index == 7);
		world.Api.SetRegisters(7, 208)[34] = 19;
		HoldGate holdGate = new HoldGate();
		holdGate.SetPolicy(RgbPolicy.Animate);
		GuardedGpuI2c guardedGpuI2c = new GuardedGpuI2c(world.Backend, bus, holdGate, world.Clock);
		GpuAllowRow row = GpuAllowlist.For(bus.Quad, GpuBusType.Amd).Single();
		MsiGpuFamily msiGpuFamily = new MsiGpuFamily();
		MsiGpuFamily.ResetSessionForTest();
		GpuIdentityChannel ch = guardedGpuI2c.ForCandidate(row);
		RgbDriverContext ctx = new RgbDriverContext
		{
			Host = RgbHostKind.App,
			Hold = holdGate,
			Clock = world.Clock
		};
		object facts;
		bool flag = msiGpuFamily.Identify(ch, row, ctx, out facts);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eUt(), flag && world.Api.Calls.Count == 1 && world.Api.Calls[0].AdapterIndex == 7 && world.Rec(0) == R(208, 34, 1, 1), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		if (!(facts is MsiGpuFacts msiGpuFacts))
		{
			return;
		}
		GpuI2cTarget gpuI2cTarget = guardedGpuI2c.Bind(ch, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eUU(), msiGpuFacts.Caps, msiGpuFacts.Policy);
		IRgbDevice rgbDevice = msiGpuFamily.Bind(gpuI2cTarget, row, msiGpuFacts, ctx);
		if (gpuI2cTarget.BeginBurst(1L))
		{
			try
			{
				rgbDevice.Apply(new RgbOutput
				{
					Kind = RgbOutputKind.Frame,
					Revision = 1L,
					Frame = new Rgb8[1]
					{
						new Rgb8(18, 52, 86)
					}
				});
			}
			finally
			{
				gpuI2cTarget.EndBurst();
			}
		}
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eUu(), world.Api.Calls.Count == 7 && world.Api.Calls.All((SimAdlCall c) => c.AdapterIndex == 7) && world.Api.Calls.Skip(1).All((SimAdlCall c) => c.Record.ToString() == R(208, 0, 2, 2)) && world.Hexes(1, 6) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eUV(), world.Hexes(1, 6));
		world.Backend.Dispose();
		MsiGpuFamily.ResetSessionForTest();
	}

	private static string R(int addr, int off, int act, int len)
	{
		return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eUv() + addr.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dt()) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DU() + off.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dt()) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Du() + act + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eUW() + len;
	}

	private static GpuOp Ptr(ushort reg)
	{
		return GpuOp.WriteWordData(0, (ushort)(((reg & 0xFF) << 8) | (reg >> 8)));
	}

	private static byte[] Frame(int len, params byte[] head)
	{
		byte[] array = new byte[len];
		head.CopyTo(array, 0);
		return array;
	}

	private static GpuQuad Q(string s)
	{
		GpuQuad.TryParse(s, out var q);
		return q;
	}

	private static string Zeros(int n)
	{
		return string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET(), Enumerable.Repeat(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dwG(), n));
	}

	private static bool BlackwellPass(byte[] r)
	{
		if (r[0] == 1 && (r[1] == 1 || r[1] == 2))
		{
			return r[2] == 1;
		}
		return false;
	}

	private static bool Fusion2Pass(byte[] r)
	{
		if (r[0] == 171)
		{
			if (r[1] == 171 && r[2] == 171)
			{
				return r[3] != 171;
			}
			return true;
		}
		return false;
	}

	private static byte DetectGigabyte(World w, GpuBusInfo bus)
	{
		foreach (GpuAllowRow item in GpuAllowlist.For(bus.Quad, GpuBusType.Amd))
		{
			bool flag = item.Variant == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ED();
			byte[] array = (flag ? Frame(64, 16, 1) : Frame(item.WriteLen, 171));
			if (w.Do(bus.Key, item.Addr7, GpuOp.RawWrite(array)) != 0)
			{
				if (w.Backend.TransportOff)
				{
					return 0;
				}
				continue;
			}
			byte[] array2 = new byte[4];
			if (w.Do(bus.Key, item.Addr7, GpuOp.RawRead(4), array2) != 0)
			{
				if (w.Backend.TransportOff)
				{
					return 0;
				}
			}
			else if (flag ? BlackwellPass(array2) : Fusion2Pass(array2))
			{
				return item.Addr7;
			}
		}
		return 0;
	}

	private static void Layout(RgbTest t)
	{
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eUw(), Marshal.SizeOf<AdlI2cRecord>() == 40 && Unsafe.SizeOf<AdlI2cRecord>() == 40, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eUX() + Marshal.SizeOf<AdlI2cRecord>() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eUx() + Unsafe.SizeOf<AdlI2cRecord>() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eUY() + Environment.Is64BitProcess);
		List<string> list = (from o in new(string Name, int Rc)[8]
			{
				(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dqh(), 0),
				(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eUy(), 4),
				(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eUZ(), 8),
				(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eUz(), 12),
				(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EaY(), 16),
				(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dqA(), 20),
				(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.euA(), 24),
				(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ekq(), 32)
			}
			where (int)Marshal.OffsetOf<AdlI2cRecord>(o.Item1) != o.Item2
			select o.Item1 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BZn() + (IntPtr)Marshal.OffsetOf<AdlI2cRecord>(o.Item1)).ToList();
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eua(), list.Count == 0, string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG(), list));
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.euB(), ok: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eub(), ok: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		AdlI2cRecord adlI2cRecord = default(AdlI2cRecord);
		adlI2cRecord.Size = 286397204;
		adlI2cRecord.Line = 555885348;
		adlI2cRecord.Address = 825373492;
		adlI2cRecord.Offset = 1094861636;
		adlI2cRecord.Action = 1364349780;
		adlI2cRecord.Speed = 1633837924;
		adlI2cRecord.DataSize = 1903326068;
		adlI2cRecord.Data = unchecked((nint)72623859790382856L);
		AdlI2cRecord reference = adlI2cRecord;
		byte[] array = MemoryMarshal.AsBytes(MemoryMarshal.CreateReadOnlySpan(ref reference, 1)).ToArray();
		byte[] array2 = AdlLayout.ToImage(in reference, 72623859790382856L);
		bool ok = array.Length == 40 && array.AsSpan(0, 28).SequenceEqual(array2.AsSpan(0, 28)) && array.AsSpan(32, 8).SequenceEqual(array2.AsSpan(32, 8));
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.euC(), ok, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.euc() + RgbTest.ToHex(array) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.euD() + RgbTest.ToHex(array2) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cY());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eud(), ok: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
	}

	private static void AsusV5b(RgbTest t)
	{
		byte[] array = new byte[64];
		GpuOp op = GpuOp.ReadByteData(32);
		AdlI2cRecord rec;
		bool flag = AdlLayout.TryBuild(41, in op, array, out rec) == AdlRefusal.None;
		byte[] array2 = AdlLayout.ToImage(in rec, 0L);
		t.Hex(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.euE(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eue(), flag ? array2 : Array.Empty<byte>());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.euF(), array2[16] == 1 && array2[16] != 3 && array2[16] != 2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.euf() + array2[16]);
		op = GpuOp.ReadByteData(33);
		AdlLayout.TryBuild(41, in op, array, out var rec2);
		t.Eq(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.euG(), R(82, 33, 1, 1), rec2.ToString());
		World world = new World((0, 3, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eug()));
		GpuBusKey key = world.Key0();
		byte[] array3 = world.Api.SetRegisters(0, 82);
		array3[32] = 21;
		array3[33] = 137;
		byte[] array4 = new byte[1];
		byte[] array5 = new byte[1];
		int num = world.Do(key, 41, GpuOp.ReadByteData(32), array4);
		int num2 = world.Do(key, 41, GpuOp.ReadByteData(33), array5);
		string row = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.euH();
		string expectedHex = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.euh();
		byte[] array6;
		if (world.Api.Calls.Count <= 0)
		{
			array6 = Array.Empty<byte>();
		}
		else
		{
			AdlI2cRecord r = world.Api.Calls[0].Record;
			array6 = AdlLayout.ToImage(in r, 0L);
		}
		t.Hex(row, expectedHex, array6);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.euI(), num == 0 && num2 == 0 && array4[0] == 21 && array5[0] == 137 && world.Api.Calls.Count == 2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eui() + num + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL() + num2 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BAB() + array4[0].ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dt()) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET() + array5[0].ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dt()));
		op = GpuOp.WriteByteData(7, 1);
		AdlLayout.TryBuild(41, in op, array, out var rec3);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.euJ(), rec3.ToString() == R(82, 0, 2, 2) && array[0] == 7 && array[1] == 1, rec3.ToString());
	}

	private static void Gv1Gv2(RgbTest t)
	{
		World world = new World((0, 3, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.euj()));
		GpuBusKey key = world.Key0();
		byte[] array = world.Api.SetRegisters(0, 84);
		array[32] = 21;
		array[33] = 137;
		byte[] array2 = new byte[1];
		byte[] array3 = new byte[1];
		int num = world.Do(key, 42, GpuOp.ReadByteData(32), array2);
		int num2 = world.Do(key, 42, GpuOp.ReadByteData(33), array3);
		t.Eq(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.euK(), R(84, 32, 1, 1), world.Rec(0));
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.euk(), num == 0 && array2[0] == 21, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eui() + num + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BAB() + array2[0].ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dt()));
		t.Eq(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.euL(), R(84, 33, 1, 1), world.Rec(1));
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eul(), num2 == 0 && ((array2[0] << 8) | array3[0]) == 5513 && world.Api.Calls.Count == 2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		World world2 = new World((0, 3, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.euj()));
		GpuBusKey key2 = world2.Key0();
		Array.Fill(world2.Api.SetRegisters(0, 84), byte.MaxValue);
		byte[] array4 = new byte[1];
		byte[] array5 = new byte[1];
		world2.Do(key2, 42, GpuOp.ReadByteData(32), array4);
		world2.Do(key2, 42, GpuOp.ReadByteData(33), array5);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.euM(), ((array4[0] << 8) | array5[0]) != 5513 && world2.Api.Calls.Count == 2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
	}

	private static (bool Pass, World W) EneIdentity(byte? badAt)
	{
		World world = new World((0, 3, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eum()));
		GpuBusKey key = world.Key0();
		byte[] array = world.Api.SetRegisters(0, 206);
		for (int i = 0; i < 16; i++)
		{
			array[160 + i] = (byte)i;
		}
		if (badAt.HasValue)
		{
			array[badAt.Value] = 7;
		}
		byte[] array2 = new byte[1];
		if (world.Do(key, 103, GpuOp.ReadByte(), array2) != 0)
		{
			return (Pass: false, W: world);
		}
		for (int j = 0; j < 16; j++)
		{
			if (world.Do(key, 103, GpuOp.ReadByteData((byte)(160 + j)), array2) != 0 || array2[0] != j)
			{
				return (Pass: false, W: world);
			}
		}
		return (Pass: true, W: world);
	}

	private static void Gv3(RgbTest t)
	{
		var (ok, w) = EneIdentity(null);
		t.Eq(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.euN(), R(206, 0, 1, 1), w.Rec(0));
		bool flag = Enumerable.Range(0, 16).All((int i) => w.Rec(1 + i) == R(206, 160 + i, 1, 1));
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eun(), flag && w.Api.Calls.Count == 17, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.euO() + w.Api.Calls.Count);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.euo(), ok, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		var (flag2, world) = EneIdentity(163);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.euP(), !flag2 && world.Api.Calls.Count == 5, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.euO() + world.Api.Calls.Count);
	}

	private static void Gv4Gv5(RgbTest t)
	{
		World world = new World((0, 3, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eum()));
		GpuBusKey key = world.Key0();
		world.Api.SetRegisters(0, 206);
		int num = world.Do(key, 103, Ptr(32768));
		int num2 = world.Do(key, 103, GpuOp.WriteSmbusBlock(3, new byte[3] { 255, 0, 128 }));
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eup(), num == 0 && world.Rec(0) == R(206, 0, 2, 3) && world.Api.Calls[0].Hex == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.euQ(), world.Rec(0) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CzO() + world.Hexes(0, 1) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cY());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.euq(), num2 == 0 && world.Rec(1) == R(206, 0, 2, 5) && world.Api.Calls[1].Hex == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.euR(), world.Rec(1) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CzO() + world.Hexes(1, 1) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cY());
		World i = new World((0, 3, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eum()));
		GpuBusKey mk = i.Key0();
		i.Api.SetRegisters(0, 206);
		bool flag = new GpuOp[8]
		{
			Ptr(32801),
			GpuOp.WriteByteData(1, 1),
			Ptr(32802),
			GpuOp.WriteByteData(1, 2),
			Ptr(32803),
			GpuOp.WriteByteData(1, 0),
			Ptr(32928),
			GpuOp.WriteByteData(1, 1)
		}.All((GpuOp op) => i.Do(mk, 103, op) == 0);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eur(), flag && i.Api.Calls.Count == 8 && i.Api.Calls.All((SimAdlCall c) => c.Record.Action == 2 && c.Record.Offset == 0 && c.Record.Address == 206), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.euO() + i.Api.Calls.Count);
		t.Eq(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.euS(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eus(), i.Hexes(0, 8));
		t.Eq<string>(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.euT(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eut(), string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG(), i.Api.Calls.Select((SimAdlCall c) => c.Record.DataSize)));
	}

	private static void Gv6(RgbTest t)
	{
		World w = new World((0, 3, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.euU()));
		GpuBusKey key = w.Key0();
		w.Api.SetRegisters(0, 80);
		byte[] into = new byte[1];
		int num = w.Do(key, 40, GpuOp.ReadByteData(0), into);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.euu(), num == 0 && w.Rec(0) == R(80, 0, 1, 1), w.Rec(0));
		byte[] array = new byte[64];
		GpuOp op2 = GpuOp.ReadByte();
		AdlLayout.TryBuild(40, in op2, array, out var rec);
		t.Eq(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.euV(), R(80, 0, 1, 1), rec.ToString());
		bool flag = new GpuOp[5]
		{
			GpuOp.WriteByteData(15, 0),
			GpuOp.WriteByteData(16, 6),
			GpuOp.WriteByteData(26, byte.MaxValue),
			GpuOp.WriteByteData(27, 0),
			GpuOp.WriteByteData(28, 0)
		}.All((GpuOp op) => w.Do(key, 40, op) == 0);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.euv(), flag && w.Hexes(1, 5) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.euW() && w.Api.Calls.Skip(1).Take(5).All((SimAdlCall c) => c.Record.ToString() == R(80, 0, 2, 2)), w.Hexes(1, 5));
		bool flag2 = new GpuOp[5]
		{
			GpuOp.WriteByteData(15, 0),
			GpuOp.WriteByteData(26, 0),
			GpuOp.WriteByteData(27, 0),
			GpuOp.WriteByteData(28, 0),
			GpuOp.WriteByteData(16, 7)
		}.All((GpuOp op) => w.Do(key, 40, op) == 0);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.euw(), flag2 && w.Hexes(6, 5) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.euX(), w.Hexes(6, 5));
	}

	private static void Gv7(RgbTest t)
	{
		IReadOnlyList<GpuAllowRow> readOnlyList = GpuAllowlist.For(Q(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eux()), GpuBusType.Amd);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.euY(), readOnlyList.Count == 2 && readOnlyList[0].Addr7 == 117 && readOnlyList[0].Variant == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ED() && readOnlyList[1].Addr7 == 115 && readOnlyList[1].Variant == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ec() && readOnlyList[1].WriteLen == 8, string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG(), readOnlyList.Select((GpuAllowRow r) => r.Addr7.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dt()) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CU() + r.Variant)));
		World world = new World((0, 3, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.euy()));
		GpuBusInfo bus = world.Buses[0];
		world.Api.RawReplies[(0, 234)] = new byte[4] { 1, 2, 1, 0 };
		world.Api.RawReplies[(0, 230)] = new byte[4] { 171, 17, 82, 3 };
		byte b = DetectGigabyte(world, bus);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.euZ(), world.Rec(0) == R(234, 0, 2, 64) && world.Api.Calls[0].Hex == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.euz() + Zeros(62), world.Rec(0));
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eVA(), world.Rec(1) == R(234, 0, 1, 4) && world.Api.Calls[1].Hex == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eVa(), world.Rec(1));
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eVB(), b == 117 && world.Api.Calls.Count == 2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eVb() + b + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cut() + world.Api.Calls.Count);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eVC(), !BlackwellPass(new byte[4] { 171, 171, 171, 171 }), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eVc(), !BlackwellPass(new byte[4]), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		World world2 = new World((0, 3, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.euy()));
		GpuBusInfo bus2 = world2.Buses[0];
		world2.Api.RawReplies[(0, 234)] = new byte[4] { 1, 2, 1, 0 };
		world2.Api.RawReplies[(0, 230)] = new byte[4] { 171, 17, 82, 3 };
		world2.Api.StatusAt[1] = -1;
		byte b2 = DetectGigabyte(world2, bus2);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eVD(), world2.Api.Calls.Count >= 2 && world2.Rec(0) == R(234, 0, 2, 64) && world2.Api.Calls[0].Rc == -1 && world2.Rec(1) == R(230, 0, 2, 8) && world2.Api.Calls[1].Hex == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eVd() + Zeros(7) && b2 == 115 && !world2.Backend.TransportOff, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eVE() + string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ask(), world2.Api.Calls.Select((SimAdlCall c) => c.Record.ToString())));
		World world3 = new World((0, 3, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.euy()));
		GpuBusInfo bus3 = world3.Buses[0];
		world3.Api.RawReplies[(0, 234)] = new byte[4] { 1, 2, 1, 0 };
		world3.Api.RawReplies[(0, 230)] = new byte[4] { 171, 17, 82, 3 };
		world3.Api.StatusAt[1] = -23;
		byte b3 = DetectGigabyte(world3, bus3);
		int num = world3.Do(bus3.Key, 115, GpuOp.RawWrite(Frame(8, 171)));
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eVe(), b3 == 0 && world3.Api.Calls.Count == 1 && world3.Backend.TransportOff && world3.Backend.OffReason == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eVF() && num == -920003, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.euO() + world3.Api.Calls.Count + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DU() + world3.Backend.OffReason + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CHh() + num);
		t.Eq(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eVf(), 1, RgbSelftestRunner.Capture.Count(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eVG()));
	}

	private static void Gv8(RgbTest t)
	{
		IReadOnlyList<GpuAllowRow> readOnlyList = GpuAllowlist.For(Q(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eVg()), GpuBusType.Amd);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eVH(), readOnlyList.Count == 1 && readOnlyList[0].Addr7 == 98 && readOnlyList[0].WriteLen == 8, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		World world = new World((0, 3, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eVh()));
		GpuBusInfo bus = world.Buses[0];
		world.Api.RawReplies[(0, 196)] = new byte[4] { 171, 17, 82, 3 };
		byte b = DetectGigabyte(world, bus);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eVI(), world.Rec(0) == R(196, 0, 2, 8) && world.Api.Calls[0].Hex == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eVi(), world.Rec(0));
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eVJ(), world.Rec(1) == R(196, 0, 1, 4), world.Rec(1));
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eVj(), b == 98 && world.Api.Calls.Count == 2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		World world2 = new World((0, 3, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eVh()));
		GpuBusInfo bus2 = world2.Buses[0];
		world2.Api.RawReplies[(0, 196)] = new byte[4] { 171, 171, 171, 171 };
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eVK(), DetectGigabyte(world2, bus2) == 0 && world2.Api.Calls.Count == 2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		World world3 = new World((0, 3, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eVh()));
		GpuBusInfo bus3 = world3.Buses[0];
		world3.Api.RawReplies[(0, 196)] = new byte[4] { 171, 17, 82, 3 };
		world3.Api.StatusAt[1] = -1;
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eVk(), DetectGigabyte(world3, bus3) == 0 && world3.Api.Calls.Count == 1 && !world3.Backend.TransportOff, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.euO() + world3.Api.Calls.Count);
	}

	private static void Gv9(RgbTest t)
	{
		World world = new World((0, 3, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.euU()));
		GpuBusKey key = world.Key0();
		world.Api.SetRegisters(0, 80);
		world.Api.SetRegisters(0, 82);
		world.Api.SetRegisters(0, 84);
		byte[] into = new byte[1];
		int num = world.Do(key, 40, GpuOp.ReadByteData(16), into);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eVL(), num == 0 && world.Rec(0) == R(80, 16, 1, 1), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DNK() + num + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET() + world.Rec(0));
		int num2 = world.Do(key, 41, GpuOp.ReadByteData(16), into);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eVl(), num2 == 0 && world.Api.Calls.Count == 2 && world.Api.Calls[1].Record.Address == 82, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		int num3 = world.Do(key, 42, GpuOp.ReadByteData(16), into);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eVM(), num3 == 0 && world.Api.Calls.Count == 3 && world.Api.Calls[2].Record.Address == 84, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
	}

	private static void Gv10(RgbTest t)
	{
		World w = new World((0, 3, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.euU()));
		GpuBusKey key = w.Key0();
		List<byte> list = (from a in Enumerable.Range(24, 8).Concat(new int[2] { 54, 55 }).Concat(Enumerable.Range(80, 8))
			select (byte)a).ToList();
		List<string> list2 = new List<string>();
		foreach (byte item in list)
		{
			GpuOp[] array = Ops();
			for (int i = 0; i < array.Length; i++)
			{
				GpuOp op3 = array[i];
				int num = w.Do(key, item, op3, new byte[1]);
				if (num != -920001)
				{
					list2.Add(item.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dt()) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL() + op3.Kind.ToString() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cz() + num);
				}
			}
		}
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eVm(), list2.Count == 0 && list.Count == 18, string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG(), list2));
		t.Eq(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eVN(), 0, w.Api.Calls.Count);
		bool flag = new byte[3] { 128, 168, 255 }.All((byte a) => w.Do(key, a, GpuOp.ReadByteData(0), new byte[1]) == -920001);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eVn(), flag && w.Api.Calls.Count == 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		byte[] array2 = new byte[64];
		string row = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eVO();
		GpuOp op4 = GpuOp.ReadByteData(0);
		int ok;
		if (AdlLayout.TryBuild(80, in op4, array2, out var rec) == AdlRefusal.Denied)
		{
			GpuOp op5 = GpuOp.RawWrite(new byte[1] { 1 });
			ok = ((AdlLayout.TryBuild(28, in op5, array2, out rec) == AdlRefusal.Denied) ? 1 : 0);
		}
		else
		{
			ok = 0;
		}
		t.Check(row, (byte)ok != 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		w.Api.SetRegisters(0, 80);
		w.Api.SetRegisters(0, 206);
		List<int> list3 = new byte[2] { 40, 103 }.SelectMany((byte a) => from op2 in Ops()
			select w.Do(key, a, op2, new byte[1])).ToList();
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eVo(), list3.All((int rc) => rc == 0) && w.Api.Calls.Count == 8 && w.Api.Calls.Count((SimAdlCall c) => c.Record.Address == 80) == 4 && w.Api.Calls.Count((SimAdlCall c) => c.Record.Address == 206) == 4, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eVP() + string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG(), list3) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cut() + w.Api.Calls.Count);
		t.Eq(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eVp(), 1, RgbSelftestRunner.Capture.Count(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eVQ()));
		static GpuOp[] Ops()
		{
			return new GpuOp[4]
			{
				GpuOp.ReadByteData(0),
				GpuOp.WriteByteData(0, 0),
				GpuOp.RawWrite(new byte[1]),
				GpuOp.RawRead(1)
			};
		}
	}

	private static void Gv11(RgbTest t)
	{
		World world = new World((0, 3, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.euy()));
		GpuBusKey key = world.Key0();
		world.Api.RawReplies[(0, 234)] = new byte[4] { 1, 2, 1, 0 };
		byte[] into = new byte[5];
		List<string> list = (from c in new(string Name, int Rc)[10]
			{
				(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eVq(), world.Do(key, 117, GpuOp.RawWrite(new byte[65]))),
				(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eVR(), world.Do(key, 117, GpuOp.RawWrite(Array.Empty<byte>()))),
				(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eVr(), world.Do(key, 117, GpuOp.RawRead(0), @into)),
				(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eVS(), world.Do(key, 117, GpuOp.RawRead(5), @into)),
				(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eVs(), world.Do(key, 117, GpuOp.ReadI2cBlock(0, 5), @into)),
				(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eVT(), world.Do(key, 117, GpuOp.WriteSmbusBlock(3, new byte[33]))),
				(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eVt(), world.Do(key, 117, GpuOp.WriteI2cBlock(3, new byte[33]))),
				(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eVU(), world.Do(key, 120, GpuOp.ReadByteData(0), @into)),
				(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eVu(), world.Do(key, 7, GpuOp.ReadByteData(0), @into)),
				(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eVV(), world.Do(key, 117, GpuOp.RawRead(4), new byte[3]))
			}
			where c.Rc != -920002
			select c.Name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cz() + c.Rc).ToList();
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eVv(), list.Count == 0, string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG(), list));
		t.Eq(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eVW(), 0, world.Api.Calls.Count);
		byte[] array = new byte[4];
		int num = world.Do(key, 117, GpuOp.RawRead(4), array);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eVw(), num == 0 && world.Api.Calls.Count == 1 && world.Rec(0) == R(234, 0, 1, 4) && RgbTest.ToHex(array) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eVa(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		int num2 = world.Do(key, 117, GpuOp.RawWrite(Frame(64, 16, 1)));
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eVX(), num2 == 0 && world.Api.Calls.Count == 2 && world.Rec(1) == R(234, 0, 2, 64), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		int num3 = world.Do(key, 117, GpuOp.WriteSmbusBlock(3, new byte[32]));
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eVx(), num3 == 0 && world.Api.Calls.Count == 3 && world.Api.Calls[2].Record.DataSize == 34, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		List<string> list2 = (from s in typeof(AdlI2cBackend).GetMethods(BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public).Concat(new MethodInfo[1] { typeof(AdlLayout).GetMethod(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eVY()) }).SelectMany((MethodInfo m) => from p in m.GetParameters()
				select m.Name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aeo() + p.Name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh())
			where s.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ciR(), StringComparison.OrdinalIgnoreCase) || s.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kp(), StringComparison.OrdinalIgnoreCase) || s.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BGY(), StringComparison.OrdinalIgnoreCase)
			select s).ToList();
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eVy(), list2.Count == 0, string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG(), list2));
		List<string> values = (from m in typeof(AdlI2cBackend).GetMethods(BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Public)
			where !m.IsSpecialName
			select m.Name).OrderBy<string, string>((string s) => s, StringComparer.Ordinal).ToList();
		t.Eq<string>(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eVZ(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eVz(), string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG(), values));
		byte[] array2 = new byte[64];
		GpuOp op = GpuOp.ReadByteData(16);
		AdlLayout.TryBuild(40, in op, array2, out var rec);
		op = GpuOp.WriteByteData(16, 6);
		AdlLayout.TryBuild(40, in op, array2, out var rec2);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.evA(), AdlLayout.IsWellFormed(in rec, 1) && AdlLayout.IsWellFormed(in rec2, 2), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		(string Name, AdlI2cRecord Rec, int Len)[] array3 = new(string, AdlI2cRecord, int)[13];
		string item = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eva();
		AdlI2cRecord item2 = rec;
		item2.Line = 2;
		array3[0] = (item, item2, 1);
		string item3 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.evB();
		item2 = rec;
		item2.Speed = 400;
		array3[1] = (item3, item2, 1);
		string item4 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.evb();
		item2 = rec;
		item2.Action = 3;
		array3[2] = (item4, item2, 1);
		string item5 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.evC();
		item2 = rec;
		item2.Action = 4;
		array3[3] = (item5, item2, 1);
		string item6 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.evc();
		item2 = rec;
		item2.Size = 32;
		array3[4] = (item6, item2, 1);
		string item7 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.evD();
		item2 = rec;
		item2.Address = 160;
		array3[5] = (item7, item2, 1);
		string item8 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.evd();
		item2 = rec;
		item2.Address = 81;
		array3[6] = (item8, item2, 1);
		string item9 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.evE();
		item2 = rec;
		item2.Address = 416;
		array3[7] = (item9, item2, 1);
		string item10 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eve();
		item2 = rec;
		item2.Data = 1;
		array3[8] = (item10, item2, 1);
		string item11 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.evF();
		item2 = rec;
		item2.DataSize = 5;
		array3[9] = (item11, item2, 5);
		string item12 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.evf();
		item2 = rec;
		item2.DataSize = 2;
		array3[10] = (item12, item2, 1);
		string item13 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.evG();
		item2 = rec2;
		item2.DataSize = 65;
		array3[11] = (item13, item2, 65);
		string item14 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.evg();
		item2 = rec2;
		item2.Offset = 16;
		array3[12] = (item14, item2, 2);
		List<string> list3 = new List<string>();
		foreach ((string Name, AdlI2cRecord Rec, int Len) x in array3)
		{
			if (AdlLayout.IsWellFormed(in x.Rec, x.Len))
			{
				list3.Add(x.Name);
			}
		}
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.evH(), list3.Count == 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.evh() + string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG(), list3));
	}

	private static void Gv12(RgbTest t)
	{
		World world = new World((0, 3, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eum()), (1, 3, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eum()), (2, 13, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BhL()));
		IReadOnlyList<GpuBusInfo> buses = world.Buses;
		t.Eq(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.evI(), 2, buses.Count);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.evi(), buses.Count == 2 && buses[0].Key == new GpuBusKey(GpuBusType.Amd, 0, 3) && buses[0].Quad.ToString() == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.evJ(), (buses.Count > 0) ? buses[0].ToString() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.evj(), buses.Count == 2 && buses[1].Key == new GpuBusKey(GpuBusType.Amd, 2, 13) && buses[1].Quad.ToString() == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.evK(), (buses.Count > 1) ? buses[1].ToString() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		if (buses.Count == 2)
		{
			IReadOnlyList<GpuAllowRow> readOnlyList = GpuAllowlist.For(buses[0].Quad, GpuBusType.Amd);
			IReadOnlyList<GpuAllowRow> readOnlyList2 = GpuAllowlist.For(buses[1].Quad, GpuBusType.Amd);
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.evk(), readOnlyList.Count == 1 && readOnlyList[0].Addr7 == 103 && readOnlyList[0].Family == RgbFamily.AsusEneGpu && readOnlyList2.Count == 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		}
		else
		{
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.evk(), ok: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.evL());
		}
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.evl(), world.Api.Calls.Count == 0 && world.Api.CreateCalls.Count == 1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		World world2 = new World((0, 3, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eum()), (3, 20, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.evM()));
		IReadOnlyList<GpuBusInfo> buses2 = world2.Buses;
		int num = world2.Do(new GpuBusKey(GpuBusType.Amd, 3, 20), 103, GpuOp.ReadByte(), new byte[1]);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.evm(), buses2.Count == 1 && num == -920004 && world2.Api.Calls.Count == 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.evN() + buses2.Count + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.evn() + num);
		int num2 = world2.Do(new GpuBusKey(GpuBusType.Amd, 0, 99), 103, GpuOp.ReadByte(), new byte[1]);
		int num3 = world2.Do(new GpuBusKey(GpuBusType.Nv, 0, 3), 103, GpuOp.ReadByte(), new byte[1]);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.evO(), num2 == -920004 && num3 == -920004 && world2.Api.Calls.Count == 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		IReadOnlyList<GpuBusInfo> buses3 = new World
		{
			Api = 
			{
				Adapters = 
				{
					new SimAdlApi.Adapter(0, 1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.evo(), 4318),
					new SimAdlApi.Adapter(1, 2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.evo()),
					new SimAdlApi.Adapter(2, 4, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eum(), 1002, 0),
					new SimAdlApi.Adapter(3, 5, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.euU())
				}
			}
		}.Buses;
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.evP(), buses3.Count == 1 && buses3[0].Key.Index == 3 && buses3[0].Key.BusNumber == 5, string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG(), buses3.Select((GpuBusInfo x) => x.Key.Index)));
		World world3 = new World((0, 3, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eum()), (1, 3, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eum()), (2, 13, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BhL()));
		world3.Api.Stride = 1572;
		IReadOnlyList<GpuBusInfo> buses4 = world3.Buses;
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.evp(), buses4.Count == 2 && buses4[0].Key.Index == 0 && buses4[1].Key.Index == 2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		World world4 = new World((0, 3, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eum()));
		world4.Api.SizeFieldOverride = 1572;
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.evQ(), world4.Buses.Count == 0 && RgbSelftestRunner.Capture.Count(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.evq()) == 1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		IReadOnlyList<GpuBusInfo> buses5 = new World((0, 7, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eum()), (1, 7, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.evR()), (2, 9, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.evr())).Buses;
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.evS(), buses5.Count == 1 && buses5[0].Key.BusNumber == 9, string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG(), buses5.Select((GpuBusInfo x) => x.Key.BusNumber)));
		string refusal;
		IReadOnlyList<AdlAdapterRecord> readOnlyList3 = AdlLayout.ParseAdapters(SimAdlApi.BuildRaw(new SimAdlApi.Adapter[1]
		{
			new SimAdlApi.Adapter(5, 42, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BhL())
		}, 1580), 1580, out refusal);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.evs(), refusal == null && readOnlyList3.Count == 1 && readOnlyList3[0].AdapterIndex == 5 && readOnlyList3[0].BusNumber == 42 && readOnlyList3[0].VendorId == 1002 && readOnlyList3[0].Pnp == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BhL(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		AdlLayout.ParseAdapters(new byte[1581], 1580, out string refusal2);
		AdlLayout.ParseAdapters(new byte[1600], 1600, out string refusal3);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.evT(), refusal2 != null && refusal3 != null, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
	}

	private static void SapphireLookups(RgbTest t)
	{
		GpuQuad v1;
		bool flag = GpuQuad.TryFromPnp(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.evt(), out v1);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.evU(), flag && v1.ToString() == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.evu(), v1.ToString());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.evV(), GpuAllowlist.For(v1, GpuBusType.Amd).Count == 0 && GpuAllowlist.Disabled.Any(((GpuQuad Quad, GpuBusType Bus, byte Addr7, string Reason) d) => d.Quad == v1 && d.Bus == GpuBusType.Amd && d.Addr7 == 85), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		GpuQuad q;
		bool flag2 = GpuQuad.TryFromPnp(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.evR(), out q);
		IReadOnlyList<GpuAllowRow> readOnlyList = GpuAllowlist.For(q, GpuBusType.Amd);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.evv(), flag2 && q.ToString() == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.evW() && readOnlyList.Count == 1 && readOnlyList[0].Addr7 == 40 && readOnlyList[0].Family == RgbFamily.SapphireGpu && readOnlyList[0].Variant == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ed(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		World world = new World((0, 1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.evw()), (1, 2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.evX()), (2, 3, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.evx()), (4, 6, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.evY()));
		world.Api.Adapters.Add(new SimAdlApi.Adapter(3, 5, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.evy(), 4318));
		IReadOnlyList<GpuBusInfo> buses = world.Buses;
		bool flag3 = buses.Any((GpuBusInfo b) => GpuAllowlist.For(b.Quad, GpuBusType.Amd).Count > 0);
		foreach (GpuBusInfo item in buses)
		{
			foreach (GpuAllowRow item2 in GpuAllowlist.For(item.Quad, GpuBusType.Amd))
			{
				world.Do(item.Key, item2.Addr7, GpuOp.ReadByteData(0), new byte[1]);
			}
		}
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.evZ(), buses.Count == 3 && !flag3, string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG(), buses.Select((GpuBusInfo b) => b.Quad.ToString())));
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.evz(), buses.All((GpuBusInfo b) => b.Key.Index != 3 && b.Key.Index != 4), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Eq(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eWA(), 0, world.Api.Calls.Count);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eWa(), GpuAllowlist.For(Q(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eWB()), GpuBusType.Amd).Count == 0 && !GpuQuad.TryFromPnp(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.evY(), out var _), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
	}

	private static void SapphireGv16(RgbTest t)
	{
		World world = new World((0, 3, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.evR()), (1, 5, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.evr()), (2, 3, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.evR()));
		IReadOnlyList<GpuBusInfo> buses = world.Buses;
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eWb(), buses.Count == 2 && buses[0].Key == new GpuBusKey(GpuBusType.Amd, 0, 3) && buses[0].Quad.ToString() == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.evW() && buses[1].Key == new GpuBusKey(GpuBusType.Amd, 1, 5) && buses[1].Quad.ToString() == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eWC(), string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BCK(), buses.Select((GpuBusInfo b) => b.Key.ToString() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET() + b.Quad)));
		world.Api.SetRegisters(0, 80);
		world.Api.SetRegisters(1, 80);
		foreach (GpuBusInfo item in buses)
		{
			foreach (GpuAllowRow item2 in GpuAllowlist.For(item.Quad, GpuBusType.Amd))
			{
				world.Do(item.Key, item2.Addr7, GpuOp.ReadByteData(0), new byte[1]);
			}
		}
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eWc(), world.Api.Calls.Count == 2 && world.Api.Calls[0].AdapterIndex == 0 && world.Api.Calls[1].AdapterIndex == 1 && world.Api.Calls.All((SimAdlCall c) => c.Record.ToString() == R(80, 0, 1, 1)), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.euO() + world.Api.Calls.Count);
		IReadOnlyList<GpuBusInfo> buses2 = new World((2, 3, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.evR()), (1, 5, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.evr()), (0, 3, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.evR())).Buses;
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eWD(), buses2.Count == 2 && buses2.Any((GpuBusInfo b) => b.Key.BusNumber == 3 && b.Key.Index == 0) && buses2.Any((GpuBusInfo b) => b.Key.BusNumber == 5 && b.Key.Index == 1), string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BCK(), buses2.Select((GpuBusInfo b) => b.Key)));
	}

	private static void EnvErrors(RgbTest t)
	{
		int[] array = new int[2] { -8, -23 };
		for (int i = 0; i < array.Length; i++)
		{
			int num = array[i];
			World world = new World((0, 3, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.euU()));
			GpuBusKey key = world.Key0();
			world.Api.SetRegisters(0, 80);
			world.Api.StatusAt[1] = num;
			int num2 = world.Do(key, 40, GpuOp.ReadByteData(0), new byte[1]);
			int num3 = world.Do(key, 40, GpuOp.ReadByteData(0), new byte[1]);
			IReadOnlyList<GpuBusInfo> buses = world.Buses;
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eWd() + num + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eWE(), num2 == num && world.Backend.TransportOff && world.Backend.OffReason == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eTq() + num && num3 == -920003 && world.Api.Calls.Count == 1 && buses.Count == 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eWe() + num2 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eWF() + num3 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cut() + world.Api.Calls.Count + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DU() + world.Backend.OffReason);
		}
		World world2 = new World((0, 3, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.euU()));
		GpuBusKey key2 = world2.Key0();
		world2.Api.SetRegisters(0, 80);
		world2.Api.StatusAt[1] = -1;
		int num4 = world2.Do(key2, 40, GpuOp.ReadByteData(0), new byte[1]);
		int num5 = world2.Do(key2, 40, GpuOp.ReadByteData(0), new byte[1]);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eWf(), num4 == -1 && num5 == 0 && !world2.Backend.TransportOff && world2.Api.Calls.Count == 2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		World world3 = new World((0, 3, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.euU()));
		GpuBusKey key3 = world3.Key0();
		world3.Api.SetRegisters(0, 80);
		world3.Api.StatusAt[2] = -8;
		world3.Do(key3, 40, GpuOp.ReadByteData(0), new byte[1]);
		int num6 = world3.Do(key3, 40, GpuOp.ReadByteData(0), new byte[1]);
		int num7 = world3.Do(key3, 40, GpuOp.ReadByteData(0), new byte[1]);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eWG(), num6 == -8 && num7 == 0 && !world3.Backend.TransportOff && world3.Api.Calls.Count == 3, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		World world4 = new World((0, 3, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.euU()), (1, 5, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.evr()));
		IReadOnlyList<GpuBusInfo> buses2 = world4.Buses;
		world4.Api.SetRegisters(0, 80);
		world4.Api.SetRegisters(1, 80);
		world4.Api.StatusAt[2] = -23;
		int num8 = world4.Do(buses2[0].Key, 40, GpuOp.ReadByteData(0), new byte[1]);
		int num9 = world4.Do(buses2[1].Key, 40, GpuOp.ReadByteData(0), new byte[1]);
		int num10 = world4.Do(buses2[0].Key, 40, GpuOp.ReadByteData(0), new byte[1]);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eWg(), num8 == 0 && num9 == -23 && num10 == -920003 && world4.Backend.TransportOff && world4.Api.Calls.Count == 2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Eq(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eWH(), 1, RgbSelftestRunner.Capture.Count(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eVG()));
	}

	private static void CreateAndLifecycle(RgbTest t)
	{
		World world = new World((0, 3, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.euU()));
		world.Buses.ToList();
		world.Buses.ToList();
		world.Backend.Open();
		string row = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eWh();
		int num;
		if (world.Api.CreateCalls.Count == 1)
		{
			(int, int) tuple = world.Api.CreateCalls[0];
			num = ((tuple.Item1 == 1 && tuple.Item2 == 1) ? 1 : 0);
		}
		else
		{
			num = 0;
		}
		t.Check(row, (byte)num != 0, string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG(), world.Api.CreateCalls));
		(string, Exception, int, string)[] array = new(string, Exception, int, string)[4]
		{
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eWI(), new EntryPointNotFoundException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eWi()), 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eTu()),
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eWJ(), new DllNotFoundException(), 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eTV()),
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eWj(), new PlatformNotSupportedException(), 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eTW()),
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eWK(), null, -1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eWk())
		};
		for (int i = 0; i < array.Length; i++)
		{
			(string, Exception, int, string) tuple2 = array[i];
			World world2 = new World((0, 3, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.euU()));
			world2.Api.CreateThrows = tuple2.Item2;
			world2.Api.CreateRc = tuple2.Item3;
			world2.Api.SetRegisters(0, 80);
			IReadOnlyList<GpuBusInfo> buses = world2.Buses;
			int num2 = world2.Do(new GpuBusKey(GpuBusType.Amd, 0, 3), 40, GpuOp.ReadByteData(0), new byte[1]);
			bool flag = world2.Backend.Open();
			world2.Backend.Dispose();
			t.Check(tuple2.Item1, buses.Count == 0 && world2.Backend.TransportOff && world2.Backend.OffReason == tuple2.Item4 && num2 == -920003 && world2.Api.Calls.Count == 0 && world2.Api.AdapterCountCalls == 0 && !flag && world2.Api.CreateCalls.Count == 1 && world2.Api.DestroyCalls == 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.evN() + buses.Count + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DU() + world2.Backend.OffReason + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.evn() + num2 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eWL() + world2.Api.CreateCalls.Count + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eWl() + world2.Api.DestroyCalls);
		}
		World world3 = new World((0, 3, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.euU()));
		GpuBusKey key = world3.Key0();
		world3.Api.SetRegisters(0, 80);
		int num3 = world3.Do(key, 40, GpuOp.ReadByteData(0), new byte[1]);
		world3.Backend.Dispose();
		world3.Backend.Dispose();
		int num4 = world3.Do(key, 40, GpuOp.ReadByteData(0), new byte[1]);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eWM(), num3 == 0 && world3.Api.DestroyCalls == 1 && num4 == -920003 && world3.Api.Calls.Count == 1 && world3.Buses.Count == 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		World world4 = new World((0, 3, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.euU()));
		GpuBusKey key2 = world4.Key0();
		world4.Api.I2cThrows = new EntryPointNotFoundException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eWm());
		int num5 = world4.Do(key2, 40, GpuOp.ReadByteData(0), new byte[1]);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eWN(), num5 == -920003 && world4.Backend.TransportOff && world4.Backend.OffReason == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eTu(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		World world5 = new World((0, 3, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.euU()));
		world5.Api.AdapterCountRc = -1;
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eWn(), world5.Buses.Count == 0 && !world5.Backend.TransportOff && world5.Api.AdapterInfoCalls == 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
	}

	private static void Buffers(RgbTest t)
	{
		World world = new World((0, 3, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.euy()));
		GpuBusKey key = world.Key0();
		world.Api.RawReplies[(0, 234)] = new byte[1] { 1 };
		byte[] array = Frame(64, 16, 1);
		GpuOp op = GpuOp.RawWrite(array);
		world.Api.MutateBuffer = delegate(Span<byte> s)
		{
			s.Fill(238);
		};
		world.Do(key, 117, op);
		world.Api.MutateBuffer = null;
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eWO(), array[0] == 16 && array[2] == 0 && op.Data.Span[0] == 16 && world.Api.Calls[0].In[0] == 16, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		world.Do(key, 117, GpuOp.RawWrite(Enumerable.Repeat((byte)90, 64).ToArray()));
		byte[] array2 = new byte[4];
		world.Do(key, 117, GpuOp.RawRead(4), array2);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eWo(), world.Api.Calls[2].In.All((byte b) => b == 0) && RgbTest.ToHex(array2) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eWP(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DEp() + RgbTest.ToHex(world.Api.Calls[2].In));
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eWp(), world.Api.Calls.All((SimAdlCall c) => c.BufferLength == c.Record.DataSize), string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG(), world.Api.Calls.Select((SimAdlCall c) => c.BufferLength + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL() + c.Record.DataSize)));
		World world2 = new World((0, 3, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.euU()));
		GpuBusKey key2 = world2.Key0();
		world2.Api.StatusAt[1] = -1;
		byte[] array3 = new byte[1] { 119 };
		world2.Do(key2, 40, GpuOp.ReadByteData(0), array3);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eWQ(), array3[0] == 119 && world2.Api.Calls.Count == 1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
	}

	private static void Slow(RgbTest t)
	{
		World w = new World((0, 3, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.euU()));
		GpuBusKey key = w.Key0();
		w.Api.SetRegisters(0, 80);
		w.Api.OnCall = delegate
		{
			w.Clock.Advance(60L);
		};
		int num = w.Do(key, 40, GpuOp.ReadByteData(0), new byte[1]);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eWq(), num == -920005 && w.Api.Calls.Count == 1 && !w.Backend.TransportOff, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Eq(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eWR(), 1, RgbSelftestRunner.Capture.Count(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eWr()));
		World s = new World((0, 3, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.euU()));
		GpuBusKey sk = s.Key0();
		s.Api.SetRegisters(0, 80);
		s.Api.OnCall = delegate
		{
			s.Clock.Advance(25L);
		};
		List<int> list = (from _ in Enumerable.Range(0, 3)
			select s.Do(sk, 40, GpuOp.ReadByteData(0), new byte[1])).ToList();
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eWS(), list[0] == 0 && list[1] == 0 && list[2] == -920005, string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG(), list));
		World q = new World((0, 3, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.euU()));
		GpuBusKey qk = q.Key0();
		q.Api.SetRegisters(0, 80);
		int[] steps = new int[5] { 25, 25, 5, 25, 25 };
		q.Api.OnCall = delegate(int i)
		{
			q.Clock.Advance(steps[(i - 1) % steps.Length]);
		};
		List<int> list2 = steps.Select((int _) => q.Do(qk, 40, GpuOp.ReadByteData(0), new byte[1])).ToList();
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eWs(), list2.All((int x) => x == 0), string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG(), list2));
	}

	private static void Stack(RgbTest t)
	{
		World world = new World((0, 3, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.euj()));
		GpuBusInfo bus = world.Buses[0];
		byte[] array = world.Api.SetRegisters(0, 84);
		array[32] = 21;
		array[33] = 137;
		GuardedGpuI2c guardedGpuI2c = new GuardedGpuI2c(world.Backend, bus, new HoldGate(), world.Clock);
		GpuAllowRow row = GpuAllowlist.For(bus.Quad, GpuBusType.Amd)[0];
		GpuIdentityChannel gpuIdentityChannel = guardedGpuI2c.ForCandidate(row);
		byte[] array2 = new byte[1];
		GpuOp op = GpuOp.ReadByteData(32);
		TxResult txResult = gpuIdentityChannel.Execute(in op, array2);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eWT(), txResult == TxResult.Ok && array2[0] == 21 && gpuIdentityChannel.HasEvidence && world.Api.Calls.Count == 1 && world.Rec(0) == R(84, 32, 1, 1), txResult.ToString() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET() + world.Rec(0));
		World world2 = new World((0, 3, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.euy()));
		GpuBusInfo bus2 = world2.Buses[0];
		world2.Api.RawReplies[(0, 234)] = new byte[4] { 1, 2, 1, 0 };
		GpuIdentityChannel gpuIdentityChannel2 = new GuardedGpuI2c(world2.Backend, bus2, new HoldGate(), world2.Clock).ForCandidate(GpuAllowlist.For(bus2.Quad, GpuBusType.Amd)[0]);
		byte[] array3 = new byte[4];
		op = GpuOp.RawWrite(Frame(64, 16, 1));
		GpuOp second = GpuOp.RawRead(4);
		TxResult txResult2 = gpuIdentityChannel2.ExecutePair(in op, in second, array3);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eWt(), txResult2 == TxResult.Ok && RgbTest.ToHex(array3) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eVa() && world2.Api.Calls.Count == 2, txResult2.ToString());
		World world3 = new World((0, 3, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.euy()));
		GpuBusInfo bus3 = world3.Buses[0];
		world3.Api.RawReplies[(0, 234)] = new byte[4] { 1, 2, 1, 0 };
		world3.Api.StatusAt[1] = -23;
		GpuIdentityChannel gpuIdentityChannel3 = new GuardedGpuI2c(world3.Backend, bus3, new HoldGate(), world3.Clock).ForCandidate(GpuAllowlist.For(bus3.Quad, GpuBusType.Amd)[0]);
		op = GpuOp.RawWrite(Frame(64, 16, 1));
		second = GpuOp.RawRead(4);
		TxResult txResult3 = gpuIdentityChannel3.ExecutePair(in op, in second, new byte[4]);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eWU(), txResult3 == TxResult.BusError && world3.Api.Calls.Count == 1 && gpuIdentityChannel3.State == DeviceHealthState.Rejected && world3.Backend.TransportOff, txResult3.ToString() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET() + gpuIdentityChannel3.State);
	}
}
