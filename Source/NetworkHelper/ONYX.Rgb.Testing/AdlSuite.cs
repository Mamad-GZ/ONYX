using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using ONYX.Rgb.Drivers;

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
				return "<no call " + i + ">";
			}
			return Api.Calls[i].Record.ToString();
		}

		public string Hexes(int from, int count)
		{
			return string.Join(" | ", from c in Api.Calls.Skip(@from).Take(count)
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

	public string Name => "adl";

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
		World world = new World((0, 1, "PCI\\VEN_1002&DEV_164E&SUBSYS_88771043&REV_C1"), (7, 3, "PCI\\VEN_1002&DEV_73BF&SUBSYS_39611462&REV_C1"));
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
		bool flag = msiGpuFamily.Identify(ch, row, ctx, out object facts);
		t.Check("msi-v1/read-only-presence-on-matched-adapter", flag && world.Api.Calls.Count == 1 && world.Api.Calls[0].AdapterIndex == 7 && world.Rec(0) == R(208, 34, 1, 1));
		if (!(facts is MsiGpuFacts msiGpuFacts))
		{
			return;
		}
		GpuI2cTarget gpuI2cTarget = guardedGpuI2c.Bind(ch, "amd:msi-test", msiGpuFacts.Caps, msiGpuFacts.Policy);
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
		t.Check("msi-v1/adl-wire-vector-no-other-adapter", world.Api.Calls.Count == 7 && world.Api.Calls.All((SimAdlCall c) => c.AdapterIndex == 7) && world.Api.Calls.Skip(1).All((SimAdlCall c) => c.Record.ToString() == R(208, 0, 2, 2)) && world.Hexes(1, 6) == "36 64 | 22 13 | 26 00 | 30 12 | 31 34 | 32 56", world.Hexes(1, 6));
		world.Backend.Dispose();
		MsiGpuFamily.ResetSessionForTest();
	}

	private static string R(int addr, int off, int act, int len)
	{
		return "size=40 line=1 addr=" + addr.ToString("X2") + " off=" + off.ToString("X2") + " act=" + act + " speed=100 len=" + len;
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
		return string.Join(" ", Enumerable.Repeat("00", n));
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
			bool flag = item.Variant == "fusion2_blackwell";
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
		t.Check("layout/struct-size-40", Marshal.SizeOf<AdlI2cRecord>() == 40 && Unsafe.SizeOf<AdlI2cRecord>() == 40, "marshal=" + Marshal.SizeOf<AdlI2cRecord>() + " unsafe=" + Unsafe.SizeOf<AdlI2cRecord>() + " x64=" + Environment.Is64BitProcess);
		List<string> list = (from o in new (string, int)[8]
			{
				("Size", 0),
				("Line", 4),
				("Address", 8),
				("Offset", 12),
				("Action", 16),
				("Speed", 20),
				("DataSize", 24),
				("Data", 32)
			}
			where (int)Marshal.OffsetOf<AdlI2cRecord>(o.Item1) != o.Item2
			select o.Item1 + "@" + (IntPtr)Marshal.OffsetOf<AdlI2cRecord>(o.Item1)).ToList();
		t.Check("layout/field-offsets-0-4-8-12-16-20-24-32", list.Count == 0, string.Join(",", list));
		t.Check("layout/constants", ok: true);
		t.Check("layout/create-args-connected-and-locked", ok: true);
		AdlI2cRecord reference = new AdlI2cRecord
		{
			Size = 286397204,
			Line = 555885348,
			Address = 825373492,
			Offset = 1094861636,
			Action = 1364349780,
			Speed = 1633837924,
			DataSize = 1903326068,
			Data = unchecked((nint)72623859790382856L)
		};
		byte[] array = MemoryMarshal.AsBytes(MemoryMarshal.CreateReadOnlySpan(in reference, 1)).ToArray();
		byte[] array2 = AdlLayout.ToImage(in reference, 72623859790382856L);
		bool ok = array.Length == 40 && array.AsSpan(0, 28).SequenceEqual(array2.AsSpan(0, 28)) && array.AsSpan(32, 8).SequenceEqual(array2.AsSpan(32, 8));
		t.Check("layout/image-matches-memory", ok, "mem [" + RgbTest.ToHex(array) + "] img [" + RgbTest.ToHex(array2) + "]");
		t.Check("layout/adapterinfo-offsets", ok: true);
	}

	private static void AsusV5b(RgbTest t)
	{
		byte[] array = new byte[64];
		bool flag = AdlLayout.TryBuild(41, GpuOp.ReadByteData(32), array, out var rec) == AdlRefusal.None;
		byte[] array2 = AdlLayout.ToImage(in rec, 0L);
		t.Hex("asus-v5b/read-0x20-image", "28 00 00 00  01 00 00 00  52 00 00 00  20 00 00 00  01 00 00 00  64 00 00 00  01 00 00 00  00 00 00 00  00 00 00 00 00 00 00 00", flag ? array2 : Array.Empty<byte>());
		t.Check("asus-v5b/offset16-is-plain-read", array2[16] == 1 && array2[16] != 3 && array2[16] != 2, "offset16=" + array2[16]);
		AdlLayout.TryBuild(41, GpuOp.ReadByteData(33), array, out var rec2);
		t.Eq("asus-v5b/second-read-offset-0x21", R(82, 33, 1, 1), rec2.ToString());
		World world = new World((0, 3, "PCI\\VEN_1002&DEV_67DF&SUBSYS_05171043&REV_E7"));
		GpuBusKey key = world.Key0();
		byte[] array3 = world.Api.SetRegisters(0, 82);
		array3[32] = 21;
		array3[33] = 137;
		byte[] array4 = new byte[1];
		byte[] array5 = new byte[1];
		int num = world.Do(key, 41, GpuOp.ReadByteData(32), array4);
		int num2 = world.Do(key, 41, GpuOp.ReadByteData(33), array5);
		t.Hex("asus-v5b/backend-image", "28 00 00 00 01 00 00 00 52 00 00 00 20 00 00 00 01 00 00 00 64 00 00 00 01 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00", (world.Api.Calls.Count > 0) ? AdlLayout.ToImage(world.Api.Calls[0].Record, 0L) : Array.Empty<byte>());
		t.Check("asus-v5b/backend-replies-15-89", num == 0 && num2 == 0 && array4[0] == 21 && array5[0] == 137 && world.Api.Calls.Count == 2, "rc " + num + "/" + num2 + " got " + array4[0].ToString("X2") + " " + array5[0].ToString("X2"));
		AdlLayout.TryBuild(41, GpuOp.WriteByteData(7, 1), array, out var rec3);
		t.Check("asus-v5b/write-contrast", rec3.ToString() == R(82, 0, 2, 2) && array[0] == 7 && array[1] == 1, rec3.ToString());
	}

	private static void Gv1Gv2(RgbTest t)
	{
		World world = new World((0, 3, "PCI\\VEN_1002&DEV_731F&SUBSYS_04E21043&REV_C1"));
		GpuBusKey key = world.Key0();
		byte[] array = world.Api.SetRegisters(0, 84);
		array[32] = 21;
		array[33] = 137;
		byte[] array2 = new byte[1];
		byte[] array3 = new byte[1];
		int num = world.Do(key, 42, GpuOp.ReadByteData(32), array2);
		int num2 = world.Do(key, 42, GpuOp.ReadByteData(33), array3);
		t.Eq("gv1/record", R(84, 32, 1, 1), world.Rec(0));
		t.Check("gv1/resp-15", num == 0 && array2[0] == 21, "rc " + num + " got " + array2[0].ToString("X2"));
		t.Eq("gv2/record", R(84, 33, 1, 1), world.Rec(1));
		t.Check("gv2/verdict-1589", num2 == 0 && ((array2[0] << 8) | array3[0]) == 5513 && world.Api.Calls.Count == 2);
		World world2 = new World((0, 3, "PCI\\VEN_1002&DEV_731F&SUBSYS_04E21043&REV_C1"));
		GpuBusKey key2 = world2.Key0();
		Array.Fill(world2.Api.SetRegisters(0, 84), byte.MaxValue);
		byte[] array4 = new byte[1];
		byte[] array5 = new byte[1];
		world2.Do(key2, 42, GpuOp.ReadByteData(32), array4);
		world2.Do(key2, 42, GpuOp.ReadByteData(33), array5);
		t.Check("gv2/negative-ff-fails-two-calls", ((array4[0] << 8) | array5[0]) != 5513 && world2.Api.Calls.Count == 2);
	}

	private static (bool Pass, World W) EneIdentity(byte? badAt)
	{
		World world = new World((0, 3, "PCI\\VEN_1002&DEV_744C&SUBSYS_05061043&REV_C8"));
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
		t.Eq("gv3/presence-record", R(206, 0, 1, 1), w.Rec(0));
		bool flag = Enumerable.Range(0, 16).All((int i) => w.Rec(1 + i) == R(206, 160 + i, 1, 1));
		t.Check("gv3/ramp-16-records-a0-af", flag && w.Api.Calls.Count == 17, "calls=" + w.Api.Calls.Count);
		t.Check("gv3/ramp-pass", ok);
		var (flag2, world) = EneIdentity((byte)163);
		t.Check("gv3/negative-a3-stops-at-first-mismatch", !flag2 && world.Api.Calls.Count == 5, "calls=" + world.Api.Calls.Count);
	}

	private static void Gv4Gv5(RgbTest t)
	{
		World world = new World((0, 3, "PCI\\VEN_1002&DEV_744C&SUBSYS_05061043&REV_C8"));
		GpuBusKey key = world.Key0();
		world.Api.SetRegisters(0, 206);
		int num = world.Do(key, 103, Ptr(32768));
		int num2 = world.Do(key, 103, GpuOp.WriteSmbusBlock(3, new byte[3] { 255, 0, 128 }));
		t.Check("gv4/pointer-8000", num == 0 && world.Rec(0) == R(206, 0, 2, 3) && world.Api.Calls[0].Hex == "00 80 00", world.Rec(0) + " [" + world.Hexes(0, 1) + "]");
		t.Check("gv4/block-03-rbg-with-count", num2 == 0 && world.Rec(1) == R(206, 0, 2, 5) && world.Api.Calls[1].Hex == "03 03 FF 00 80", world.Rec(1) + " [" + world.Hexes(1, 1) + "]");
		World m = new World((0, 3, "PCI\\VEN_1002&DEV_744C&SUBSYS_05061043&REV_C8"));
		GpuBusKey mk = m.Key0();
		m.Api.SetRegisters(0, 206);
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
		}.All((GpuOp op) => m.Do(mk, 103, op) == 0);
		t.Check("gv5/eight-calls-all-write-offset0", flag && m.Api.Calls.Count == 8 && m.Api.Calls.All((SimAdlCall c) => c.Record.Action == 2 && c.Record.Offset == 0 && c.Record.Address == 206), "calls=" + m.Api.Calls.Count);
		t.Eq("gv5/buffers-in-order", "00 80 21 | 01 01 | 00 80 22 | 01 02 | 00 80 23 | 01 00 | 00 80 A0 | 01 01", m.Hexes(0, 8));
		t.Eq("gv5/sizes", "3,2,3,2,3,2,3,2", string.Join(",", m.Api.Calls.Select((SimAdlCall c) => c.Record.DataSize)));
	}

	private static void Gv6(RgbTest t)
	{
		World w = new World((0, 3, "PCI\\VEN_1002&DEV_7550&SUBSYS_E4891DA2&REV_C0"));
		GpuBusKey key = w.Key0();
		w.Api.SetRegisters(0, 80);
		byte[] array = new byte[1];
		int num = w.Do(key, 40, GpuOp.ReadByteData(0), array);
		t.Check("gv6/presence-record-50", num == 0 && w.Rec(0) == R(80, 0, 1, 1), w.Rec(0));
		byte[] array2 = new byte[64];
		AdlLayout.TryBuild(40, GpuOp.ReadByte(), array2, out var rec);
		t.Eq("gv6/readbyte-same-record-as-offset0", R(80, 0, 1, 1), rec.ToString());
		bool flag = new GpuOp[5]
		{
			GpuOp.WriteByteData(15, 0),
			GpuOp.WriteByteData(16, 6),
			GpuOp.WriteByteData(26, byte.MaxValue),
			GpuOp.WriteByteData(27, 0),
			GpuOp.WriteByteData(28, 0)
		}.All((GpuOp op) => w.Do(key, 40, op) == 0);
		t.Check("gv6/static-red", flag && w.Hexes(1, 5) == "0F 00 | 10 06 | 1A FF | 1B 00 | 1C 00" && w.Api.Calls.Skip(1).Take(5).All((SimAdlCall c) => c.Record.ToString() == R(80, 0, 2, 2)), w.Hexes(1, 5));
		bool flag2 = new GpuOp[5]
		{
			GpuOp.WriteByteData(15, 0),
			GpuOp.WriteByteData(26, 0),
			GpuOp.WriteByteData(27, 0),
			GpuOp.WriteByteData(28, 0),
			GpuOp.WriteByteData(16, 7)
		}.All((GpuOp op) => w.Do(key, 40, op) == 0);
		t.Check("gv6/off", flag2 && w.Hexes(6, 5) == "0F 00 | 1A 00 | 1B 00 | 1C 00 | 10 07", w.Hexes(6, 5));
	}

	private static void Gv7(RgbTest t)
	{
		IReadOnlyList<GpuAllowRow> readOnlyList = GpuAllowlist.For(Q("1002:7550:1458:2424"), GpuBusType.Amd);
		t.Check("gv7/candidates-75-then-73", readOnlyList.Count == 2 && readOnlyList[0].Addr7 == 117 && readOnlyList[0].Variant == "fusion2_blackwell" && readOnlyList[1].Addr7 == 115 && readOnlyList[1].Variant == "fusion2" && readOnlyList[1].WriteLen == 8, string.Join(",", readOnlyList.Select((GpuAllowRow r) => r.Addr7.ToString("X2") + ":" + r.Variant)));
		World world = new World((0, 3, "PCI\\VEN_1002&DEV_7550&SUBSYS_24241458&REV_C0"));
		GpuBusInfo bus = world.Buses[0];
		world.Api.RawReplies[(0, 234)] = new byte[4] { 1, 2, 1, 0 };
		world.Api.RawReplies[(0, 230)] = new byte[4] { 171, 17, 82, 3 };
		byte b = DetectGigabyte(world, bus);
		t.Check("gv7/query-record", world.Rec(0) == R(234, 0, 2, 64) && world.Api.Calls[0].Hex == "10 01 " + Zeros(62), world.Rec(0));
		t.Check("gv7/read-record", world.Rec(1) == R(234, 0, 1, 4) && world.Api.Calls[1].Hex == "01 02 01 00", world.Rec(1));
		t.Check("gv7/pass-stops-at-75-two-calls", b == 117 && world.Api.Calls.Count == 2, "passed=" + b + " calls=" + world.Api.Calls.Count);
		t.Check("gv7/verdict-ab-fails", !BlackwellPass(new byte[4] { 171, 171, 171, 171 }));
		t.Check("gv7/verdict-00-fails", !BlackwellPass(new byte[4]));
		World world2 = new World((0, 3, "PCI\\VEN_1002&DEV_7550&SUBSYS_24241458&REV_C0"));
		GpuBusInfo bus2 = world2.Buses[0];
		world2.Api.RawReplies[(0, 234)] = new byte[4] { 1, 2, 1, 0 };
		world2.Api.RawReplies[(0, 230)] = new byte[4] { 171, 17, 82, 3 };
		world2.Api.StatusAt[1] = -1;
		byte b2 = DetectGigabyte(world2, bus2);
		t.Check("gv7/query-fail-no-read-then-73", world2.Api.Calls.Count >= 2 && world2.Rec(0) == R(234, 0, 2, 64) && world2.Api.Calls[0].Rc == -1 && world2.Rec(1) == R(230, 0, 2, 8) && world2.Api.Calls[1].Hex == "AB " + Zeros(7) && b2 == 115 && !world2.Backend.TransportOff, "calls " + string.Join(" / ", world2.Api.Calls.Select((SimAdlCall c) => c.Record.ToString())));
		World world3 = new World((0, 3, "PCI\\VEN_1002&DEV_7550&SUBSYS_24241458&REV_C0"));
		GpuBusInfo bus3 = world3.Buses[0];
		world3.Api.RawReplies[(0, 234)] = new byte[4] { 1, 2, 1, 0 };
		world3.Api.RawReplies[(0, 230)] = new byte[4] { 171, 17, 82, 3 };
		world3.Api.StatusAt[1] = -23;
		byte b3 = DetectGigabyte(world3, bus3);
		int num = world3.Do(bus3.Key, 115, GpuOp.RawWrite(Frame(8, 171)));
		t.Check("gv7/env-23-stops-detection", b3 == 0 && world3.Api.Calls.Count == 1 && world3.Backend.TransportOff && world3.Backend.OffReason == "env_-23" && num == -920003, "calls=" + world3.Api.Calls.Count + " off=" + world3.Backend.OffReason + " after=" + num);
		t.Eq("gv7/env-23-logged-once", 1, RgbSelftestRunner.Capture.Count("AMD transport off"));
	}

	private static void Gv8(RgbTest t)
	{
		IReadOnlyList<GpuAllowRow> readOnlyList = GpuAllowlist.For(Q("1002:744C:1458:240E"), GpuBusType.Amd);
		t.Check("gv8/candidate-62", readOnlyList.Count == 1 && readOnlyList[0].Addr7 == 98 && readOnlyList[0].WriteLen == 8);
		World world = new World((0, 3, "PCI\\VEN_1002&DEV_744C&SUBSYS_240E1458&REV_C8"));
		GpuBusInfo bus = world.Buses[0];
		world.Api.RawReplies[(0, 196)] = new byte[4] { 171, 17, 82, 3 };
		byte b = DetectGigabyte(world, bus);
		t.Check("gv8/query-record", world.Rec(0) == R(196, 0, 2, 8) && world.Api.Calls[0].Hex == "AB 00 00 00 00 00 00 00", world.Rec(0));
		t.Check("gv8/read-record", world.Rec(1) == R(196, 0, 1, 4), world.Rec(1));
		t.Check("gv8/pass", b == 98 && world.Api.Calls.Count == 2);
		World world2 = new World((0, 3, "PCI\\VEN_1002&DEV_744C&SUBSYS_240E1458&REV_C8"));
		GpuBusInfo bus2 = world2.Buses[0];
		world2.Api.RawReplies[(0, 196)] = new byte[4] { 171, 171, 171, 171 };
		t.Check("gv8/echo-rejected", DetectGigabyte(world2, bus2) == 0 && world2.Api.Calls.Count == 2);
		World world3 = new World((0, 3, "PCI\\VEN_1002&DEV_744C&SUBSYS_240E1458&REV_C8"));
		GpuBusInfo bus3 = world3.Buses[0];
		world3.Api.RawReplies[(0, 196)] = new byte[4] { 171, 17, 82, 3 };
		world3.Api.StatusAt[1] = -1;
		t.Check("gv8/query-fail-one-call-no-read", DetectGigabyte(world3, bus3) == 0 && world3.Api.Calls.Count == 1 && !world3.Backend.TransportOff, "calls=" + world3.Api.Calls.Count);
	}

	private static void Gv9(RgbTest t)
	{
		World world = new World((0, 3, "PCI\\VEN_1002&DEV_7550&SUBSYS_E4891DA2&REV_C0"));
		GpuBusKey key = world.Key0();
		world.Api.SetRegisters(0, 80);
		world.Api.SetRegisters(0, 82);
		world.Api.SetRegisters(0, 84);
		byte[] array = new byte[1];
		int num = world.Do(key, 40, GpuOp.ReadByteData(16), array);
		t.Check("gv9/28-reaches-50-not-refused", num == 0 && world.Rec(0) == R(80, 16, 1, 1), "rc=" + num + " " + world.Rec(0));
		int num2 = world.Do(key, 41, GpuOp.ReadByteData(16), array);
		t.Check("gv9/29-reaches-52", num2 == 0 && world.Api.Calls.Count == 2 && world.Api.Calls[1].Record.Address == 82);
		int num3 = world.Do(key, 42, GpuOp.ReadByteData(16), array);
		t.Check("gv9/2a-reaches-54", num3 == 0 && world.Api.Calls.Count == 3 && world.Api.Calls[2].Record.Address == 84);
	}

	private static void Gv10(RgbTest t)
	{
		World w = new World((0, 3, "PCI\\VEN_1002&DEV_7550&SUBSYS_E4891DA2&REV_C0"));
		GpuBusKey key = w.Key0();
		List<byte> list = (from a in Enumerable.Range(24, 8).Concat(new int[2] { 54, 55 }).Concat(Enumerable.Range(80, 8))
			select (byte)a).ToList();
		List<string> list2 = new List<string>();
		foreach (byte item in list)
		{
			GpuOp[] array = Ops();
			for (int num = 0; num < array.Length; num++)
			{
				GpuOp op = array[num];
				int num2 = w.Do(key, item, op, new byte[1]);
				if (num2 != -920001)
				{
					list2.Add(item.ToString("X2") + "/" + op.Kind.ToString() + "=" + num2);
				}
			}
		}
		t.Check("gv10/all-denied-4-ops", list2.Count == 0 && list.Count == 18, string.Join(",", list2));
		t.Eq("gv10/zero-adl-calls", 0, w.Api.Calls.Count);
		bool flag = new byte[3] { 128, 168, 255 }.All((byte a) => w.Do(key, a, GpuOp.ReadByteData(0), new byte[1]) == -920001);
		t.Check("gv10/beyond-7bit-denied", flag && w.Api.Calls.Count == 0);
		byte[] array2 = new byte[64];
		t.Check("gv10/layout-denies-too", AdlLayout.TryBuild(80, GpuOp.ReadByteData(0), array2, out var rec) == AdlRefusal.Denied && AdlLayout.TryBuild(28, GpuOp.RawWrite(new byte[1] { 1 }), array2, out rec) == AdlRefusal.Denied);
		w.Api.SetRegisters(0, 80);
		w.Api.SetRegisters(0, 206);
		List<int> list3 = new byte[2] { 40, 103 }.SelectMany((byte a) => from op2 in Ops()
			select w.Do(key, a, op2, new byte[1])).ToList();
		t.Check("gv10/positive-28-67-recorded", list3.All((int rc) => rc == 0) && w.Api.Calls.Count == 8 && Enumerable.Count(w.Api.Calls, (SimAdlCall c) => c.Record.Address == 80) == 4 && Enumerable.Count(w.Api.Calls, (SimAdlCall c) => c.Record.Address == 206) == 4, "rcs=" + string.Join(",", list3) + " calls=" + w.Api.Calls.Count);
		t.Eq("gv10/deny-logged-once-per-address", 1, RgbSelftestRunner.Capture.Count("address 0x50 refused"));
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
		World world = new World((0, 3, "PCI\\VEN_1002&DEV_7550&SUBSYS_24241458&REV_C0"));
		GpuBusKey key = world.Key0();
		world.Api.RawReplies[(0, 234)] = new byte[4] { 1, 2, 1, 0 };
		byte[] array = new byte[5];
		List<string> list = new (string, int)[10]
		{
			("raw-write-65", world.Do(key, 117, GpuOp.RawWrite(new byte[65]))),
			("raw-write-0", world.Do(key, 117, GpuOp.RawWrite(Array.Empty<byte>()))),
			("raw-read-0", world.Do(key, 117, GpuOp.RawRead(0), array)),
			("raw-read-5", world.Do(key, 117, GpuOp.RawRead(5), array)),
			("block-read-5", world.Do(key, 117, GpuOp.ReadI2cBlock(0, 5), array)),
			("smbus-block-33", world.Do(key, 117, GpuOp.WriteSmbusBlock(3, new byte[33]))),
			("i2c-block-33", world.Do(key, 117, GpuOp.WriteI2cBlock(3, new byte[33]))),
			("addr-78", world.Do(key, 120, GpuOp.ReadByteData(0), array)),
			("addr-07", world.Do(key, 7, GpuOp.ReadByteData(0), array)),
			("short-read-buffer", world.Do(key, 117, GpuOp.RawRead(4), new byte[3]))
		}.Where(((string Name, int Rc) c) => c.Rc != -920002).Select(((string Name, int Rc) c) => c.Name + "=" + c.Rc).ToList();
		t.Check("gv11/all-refused", list.Count == 0, string.Join(",", list));
		t.Eq("gv11/zero-adl-calls", 0, world.Api.Calls.Count);
		byte[] array2 = new byte[4];
		int num = world.Do(key, 117, GpuOp.RawRead(4), array2);
		t.Check("gv11/raw-read-4-recorded", num == 0 && world.Api.Calls.Count == 1 && world.Rec(0) == R(234, 0, 1, 4) && RgbTest.ToHex(array2) == "01 02 01 00");
		int num2 = world.Do(key, 117, GpuOp.RawWrite(Frame(64, 16, 1)));
		t.Check("gv11/raw-write-64-recorded", num2 == 0 && world.Api.Calls.Count == 2 && world.Rec(1) == R(234, 0, 2, 64));
		int num3 = world.Do(key, 117, GpuOp.WriteSmbusBlock(3, new byte[32]));
		t.Check("gv11/smbus-block-32-recorded", num3 == 0 && world.Api.Calls.Count == 3 && world.Api.Calls[2].Record.DataSize == 34);
		List<string> list2 = (from s in typeof(AdlI2cBackend).GetMethods(BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public).Concat(new MethodInfo[1] { typeof(AdlLayout).GetMethod("TryBuild") }).SelectMany((MethodInfo m) => from p in m.GetParameters()
				select m.Name + "(" + p.Name + ")")
			where s.Contains("line", StringComparison.OrdinalIgnoreCase) || s.Contains("speed", StringComparison.OrdinalIgnoreCase) || s.Contains("action", StringComparison.OrdinalIgnoreCase)
			select s).ToList();
		t.Check("gv11/no-line-speed-action-parameter", list2.Count == 0, string.Join(",", list2));
		List<string> values = (from m in typeof(AdlI2cBackend).GetMethods(BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Public)
			where !m.IsSpecialName
			select m.Name).OrderBy((string s) => s, StringComparer.Ordinal).ToList();
		t.Eq("gv11/backend-surface-closed", "Dispose,Enumerate,Execute,Open", string.Join(",", values));
		byte[] array3 = new byte[64];
		AdlLayout.TryBuild(40, GpuOp.ReadByteData(16), array3, out var rec);
		AdlLayout.TryBuild(40, GpuOp.WriteByteData(16, 6), array3, out var rec2);
		t.Check("gv11/wellformed-accepts-built", AdlLayout.IsWellFormed(in rec, 1) && AdlLayout.IsWellFormed(in rec2, 2));
		(string, AdlI2cRecord, int)[] array4 = new (string, AdlI2cRecord, int)[13];
		AdlI2cRecord item = rec;
		item.Line = 2;
		array4[0] = ("line-2", item, 1);
		item = rec;
		item.Speed = 400;
		array4[1] = ("speed-400", item, 1);
		item = rec;
		item.Action = 3;
		array4[2] = ("action-3", item, 1);
		item = rec;
		item.Action = 4;
		array4[3] = ("action-4", item, 1);
		item = rec;
		item.Size = 32;
		array4[4] = ("size-32", item, 1);
		item = rec;
		item.Address = 160;
		array4[5] = ("addr-a0-spd", item, 1);
		item = rec;
		item.Address = 81;
		array4[6] = ("addr-odd", item, 1);
		item = rec;
		item.Address = 416;
		array4[7] = ("addr-over-8bit", item, 1);
		item = rec;
		item.Data = 1;
		array4[8] = ("pcdata-set", item, 1);
		item = rec;
		item.DataSize = 5;
		array4[9] = ("read-5", item, 5);
		item = rec;
		item.DataSize = 2;
		array4[10] = ("len-over-buffer", item, 1);
		item = rec2;
		item.DataSize = 65;
		array4[11] = ("write-65", item, 65);
		item = rec2;
		item.Offset = 16;
		array4[12] = ("write-offset", item, 2);
		List<string> list3 = array4.Where(((string Name, AdlI2cRecord Rec, int Len) x) => AdlLayout.IsWellFormed(in x.Rec, x.Len)).Select(((string Name, AdlI2cRecord Rec, int Len) x) => x.Name).ToList();
		t.Check("gv11/wellformed-rejects-tampered", list3.Count == 0, "accepted: " + string.Join(",", list3));
	}

	private static void Gv12(RgbTest t)
	{
		World world = new World((0, 3, "PCI\\VEN_1002&DEV_744C&SUBSYS_05061043&REV_C8"), (1, 3, "PCI\\VEN_1002&DEV_744C&SUBSYS_05061043&REV_C8"), (2, 13, "PCI\\VEN_1002&DEV_164E&SUBSYS_88771043&REV_C1"));
		IReadOnlyList<GpuBusInfo> buses = world.Buses;
		t.Eq("gv12/two-physical-gpus", 2, buses.Count);
		t.Check("gv12/first-index0-bus3-ene", buses.Count == 2 && buses[0].Key == new GpuBusKey(GpuBusType.Amd, 0, 3) && buses[0].Quad.ToString() == "1002:744C:1043:0506", (buses.Count > 0) ? buses[0].ToString() : "");
		t.Check("gv12/second-index2-bus13-apu", buses.Count == 2 && buses[1].Key == new GpuBusKey(GpuBusType.Amd, 2, 13) && buses[1].Quad.ToString() == "1002:164E:1043:8877", (buses.Count > 1) ? buses[1].ToString() : "");
		if (buses.Count == 2)
		{
			IReadOnlyList<GpuAllowRow> readOnlyList = GpuAllowlist.For(buses[0].Quad, GpuBusType.Amd);
			IReadOnlyList<GpuAllowRow> readOnlyList2 = GpuAllowlist.For(buses[1].Quad, GpuBusType.Amd);
			t.Check("gv12/only-first-in-allowlist", readOnlyList.Count == 1 && readOnlyList[0].Addr7 == 103 && readOnlyList[0].Family == RgbFamily.AsusEneGpu && readOnlyList2.Count == 0);
		}
		else
		{
			t.Check("gv12/only-first-in-allowlist", ok: false, "enumeration failed");
		}
		t.Check("gv12/enumeration-no-i2c", world.Api.Calls.Count == 0 && world.Api.CreateCalls.Count == 1);
		World world2 = new World((0, 3, "PCI\\VEN_1002&DEV_744C&SUBSYS_05061043&REV_C8"), (3, 20, "PCI\\VEN_1002&DEV_744C&REV_C8"));
		IReadOnlyList<GpuBusInfo> buses2 = world2.Buses;
		int num = world2.Do(new GpuBusKey(GpuBusType.Amd, 3, 20), 103, GpuOp.ReadByte(), new byte[1]);
		t.Check("gv12/malformed-pnp-no-key-no-traffic", buses2.Count == 1 && num == -920004 && world2.Api.Calls.Count == 0, "buses=" + buses2.Count + " rc=" + num);
		int num2 = world2.Do(new GpuBusKey(GpuBusType.Amd, 0, 99), 103, GpuOp.ReadByte(), new byte[1]);
		int num3 = world2.Do(new GpuBusKey(GpuBusType.Nv, 0, 3), 103, GpuOp.ReadByte(), new byte[1]);
		t.Check("gv12/key-not-from-enumeration-refused", num2 == -920004 && num3 == -920004 && world2.Api.Calls.Count == 0);
		IReadOnlyList<GpuBusInfo> buses3 = new World
		{
			Api = 
			{
				Adapters = 
				{
					new SimAdlApi.Adapter(0, 1, "PCI\\VEN_10DE&DEV_2C05&SUBSYS_41811458&REV_A1", 4318),
					new SimAdlApi.Adapter(1, 2, "PCI\\VEN_10DE&DEV_2C05&SUBSYS_41811458&REV_A1"),
					new SimAdlApi.Adapter(2, 4, "PCI\\VEN_1002&DEV_744C&SUBSYS_05061043&REV_C8", 1002, 0),
					new SimAdlApi.Adapter(3, 5, "PCI\\VEN_1002&DEV_7550&SUBSYS_E4891DA2&REV_C0")
				}
			}
		}.Buses;
		t.Check("gv12/vendor-and-exist-filter", buses3.Count == 1 && buses3[0].Key.Index == 3 && buses3[0].Key.BusNumber == 5, string.Join(",", buses3.Select((GpuBusInfo x) => x.Key.Index)));
		World world3 = new World((0, 3, "PCI\\VEN_1002&DEV_744C&SUBSYS_05061043&REV_C8"), (1, 3, "PCI\\VEN_1002&DEV_744C&SUBSYS_05061043&REV_C8"), (2, 13, "PCI\\VEN_1002&DEV_164E&SUBSYS_88771043&REV_C1"));
		world3.Api.Stride = 1572;
		IReadOnlyList<GpuBusInfo> buses4 = world3.Buses;
		t.Check("gv12/legacy-adapterinfo-1572-same-result", buses4.Count == 2 && buses4[0].Key.Index == 0 && buses4[1].Key.Index == 2);
		World world4 = new World((0, 3, "PCI\\VEN_1002&DEV_744C&SUBSYS_05061043&REV_C8"));
		world4.Api.SizeFieldOverride = 1572;
		t.Check("gv12/isize-mismatch-refused", world4.Buses.Count == 0 && RgbSelftestRunner.Capture.Count("iSize") == 1);
		IReadOnlyList<GpuBusInfo> buses5 = new World((0, 7, "PCI\\VEN_1002&DEV_744C&SUBSYS_05061043&REV_C8"), (1, 7, "PCI\\VEN_1002&DEV_744C&SUBSYS_E4711DA2&REV_C8"), (2, 9, "PCI\\VEN_1002&DEV_73DF&SUBSYS_E4451DA2&REV_C1")).Buses;
		t.Check("gv12/ambiguous-bus-dropped", buses5.Count == 1 && buses5[0].Key.BusNumber == 9, string.Join(",", buses5.Select((GpuBusInfo x) => x.Key.BusNumber)));
		IReadOnlyList<AdlAdapterRecord> readOnlyList3 = AdlLayout.ParseAdapters(SimAdlApi.BuildRaw(new SimAdlApi.Adapter[1]
		{
			new SimAdlApi.Adapter(5, 42, "PCI\\VEN_1002&DEV_164E&SUBSYS_88771043&REV_C1")
		}, 1580), 1580, out string refusal);
		t.Check("gv12/parse-reads-own-fields", refusal == null && readOnlyList3.Count == 1 && readOnlyList3[0].AdapterIndex == 5 && readOnlyList3[0].BusNumber == 42 && readOnlyList3[0].VendorId == 1002 && readOnlyList3[0].Pnp == "PCI\\VEN_1002&DEV_164E&SUBSYS_88771043&REV_C1");
		AdlLayout.ParseAdapters(new byte[1581], 1580, out string refusal2);
		AdlLayout.ParseAdapters(new byte[1600], 1600, out string refusal3);
		t.Check("gv12/parse-refuses-bad-shape", refusal2 != null && refusal3 != null);
	}

	private static void SapphireLookups(RgbTest t)
	{
		bool flag = GpuQuad.TryFromPnp("PCI\\VEN_1002&DEV_67DF&SUBSYS_E3661DA2&REV_E7", out var v1);
		t.Check("sapphire-gv1/parse-v1-subdev-first", flag && v1.ToString() == "1002:67DF:1DA2:E366", v1.ToString());
		t.Check("sapphire-gv1/v1-disabled-in-phase1", GpuAllowlist.For(v1, GpuBusType.Amd).Count == 0 && GpuAllowlist.Disabled.Any(((GpuQuad Quad, GpuBusType Bus, byte Addr7, string Reason) d) => d.Quad == v1 && d.Bus == GpuBusType.Amd && d.Addr7 == 85));
		bool flag2 = GpuQuad.TryFromPnp("PCI\\VEN_1002&DEV_744C&SUBSYS_E4711DA2&REV_C8", out var q);
		IReadOnlyList<GpuAllowRow> readOnlyList = GpuAllowlist.For(q, GpuBusType.Amd);
		t.Check("sapphire-gv1/v3-at-28", flag2 && q.ToString() == "1002:744C:1DA2:E471" && readOnlyList.Count == 1 && readOnlyList[0].Addr7 == 40 && readOnlyList[0].Family == RgbFamily.SapphireGpu && readOnlyList[0].Variant == "v3");
		World world = new World((0, 1, "PCI\\VEN_1002&DEV_73DF&SUBSYS_E4481DA2&REV_C1"), (1, 2, "PCI\\VEN_1002&DEV_67DF&SUBSYS_E3671DA2&REV_E7"), (2, 3, "PCI\\VEN_1002&DEV_67DF&SUBSYS_E366174B&REV_E7"), (4, 6, "PCI\\VEN_1002&DEV_67DF&REV_E7"));
		world.Api.Adapters.Add(new SimAdlApi.Adapter(3, 5, "PCI\\VEN_10DE&DEV_2C05&SUBSYS_E4891DA2&REV_A1", 4318));
		IReadOnlyList<GpuBusInfo> buses = world.Buses;
		bool flag3 = buses.Any((GpuBusInfo b) => GpuAllowlist.For(b.Quad, GpuBusType.Amd).Count > 0);
		foreach (GpuBusInfo item in buses)
		{
			foreach (GpuAllowRow item2 in GpuAllowlist.For(item.Quad, GpuBusType.Amd))
			{
				world.Do(item.Key, item2.Addr7, GpuOp.ReadByteData(0), new byte[1]);
			}
		}
		t.Check("sapphire-gv2/three-amd-keys-no-entry", buses.Count == 3 && !flag3, string.Join(",", buses.Select((GpuBusInfo b) => b.Quad.ToString())));
		t.Check("sapphire-gv2/nvidia-and-no-subsys-dropped", buses.All((GpuBusInfo b) => b.Key.Index != 3 && b.Key.Index != 4));
		t.Eq("sapphire-gv2/zero-transactions", 0, world.Api.Calls.Count);
		t.Check("sapphire-gv2/nvidia-quad-has-no-amd-row", GpuAllowlist.For(Q("10DE:2C05:1DA2:E489"), GpuBusType.Amd).Count == 0 && !GpuQuad.TryFromPnp("PCI\\VEN_1002&DEV_67DF&REV_E7", out var _));
	}

	private static void SapphireGv16(RgbTest t)
	{
		World world = new World((0, 3, "PCI\\VEN_1002&DEV_744C&SUBSYS_E4711DA2&REV_C8"), (1, 5, "PCI\\VEN_1002&DEV_73DF&SUBSYS_E4451DA2&REV_C1"), (2, 3, "PCI\\VEN_1002&DEV_744C&SUBSYS_E4711DA2&REV_C8"));
		IReadOnlyList<GpuBusInfo> buses = world.Buses;
		t.Check("sapphire-gv16/two-candidates", buses.Count == 2 && buses[0].Key == new GpuBusKey(GpuBusType.Amd, 0, 3) && buses[0].Quad.ToString() == "1002:744C:1DA2:E471" && buses[1].Key == new GpuBusKey(GpuBusType.Amd, 1, 5) && buses[1].Quad.ToString() == "1002:73DF:1DA2:E445", string.Join(" ; ", buses.Select((GpuBusInfo b) => b.Key.ToString() + " " + b.Quad)));
		world.Api.SetRegisters(0, 80);
		world.Api.SetRegisters(1, 80);
		foreach (GpuBusInfo item in buses)
		{
			foreach (GpuAllowRow item2 in GpuAllowlist.For(item.Quad, GpuBusType.Amd))
			{
				world.Do(item.Key, item2.Addr7, GpuOp.ReadByteData(0), new byte[1]);
			}
		}
		t.Check("sapphire-gv16/presence-once-per-card", world.Api.Calls.Count == 2 && world.Api.Calls[0].AdapterIndex == 0 && world.Api.Calls[1].AdapterIndex == 1 && world.Api.Calls.All((SimAdlCall c) => c.Record.ToString() == R(80, 0, 1, 1)), "calls=" + world.Api.Calls.Count);
		IReadOnlyList<GpuBusInfo> buses2 = new World((2, 3, "PCI\\VEN_1002&DEV_744C&SUBSYS_E4711DA2&REV_C8"), (1, 5, "PCI\\VEN_1002&DEV_73DF&SUBSYS_E4451DA2&REV_C1"), (0, 3, "PCI\\VEN_1002&DEV_744C&SUBSYS_E4711DA2&REV_C8")).Buses;
		t.Check("sapphire-gv16/lowest-index-wins-any-order", buses2.Count == 2 && buses2.Any((GpuBusInfo b) => b.Key.BusNumber == 3 && b.Key.Index == 0) && buses2.Any((GpuBusInfo b) => b.Key.BusNumber == 5 && b.Key.Index == 1), string.Join(" ; ", buses2.Select((GpuBusInfo b) => b.Key)));
	}

	private static void EnvErrors(RgbTest t)
	{
		int[] array = new int[2] { -8, -23 };
		for (int i = 0; i < array.Length; i++)
		{
			int num = array[i];
			World world = new World((0, 3, "PCI\\VEN_1002&DEV_7550&SUBSYS_E4891DA2&REV_C0"));
			GpuBusKey key = world.Key0();
			world.Api.SetRegisters(0, 80);
			world.Api.StatusAt[1] = num;
			int num2 = world.Do(key, 40, GpuOp.ReadByteData(0), new byte[1]);
			int num3 = world.Do(key, 40, GpuOp.ReadByteData(0), new byte[1]);
			IReadOnlyList<GpuBusInfo> buses = world.Buses;
			t.Check("env/" + num + "-first-call-turns-transport-off", num2 == num && world.Backend.TransportOff && world.Backend.OffReason == "env_" + num && num3 == -920003 && world.Api.Calls.Count == 1 && buses.Count == 0, "rc1=" + num2 + " rc2=" + num3 + " calls=" + world.Api.Calls.Count + " off=" + world.Backend.OffReason);
		}
		World world2 = new World((0, 3, "PCI\\VEN_1002&DEV_7550&SUBSYS_E4891DA2&REV_C0"));
		GpuBusKey key2 = world2.Key0();
		world2.Api.SetRegisters(0, 80);
		world2.Api.StatusAt[1] = -1;
		int num4 = world2.Do(key2, 40, GpuOp.ReadByteData(0), new byte[1]);
		int num5 = world2.Do(key2, 40, GpuOp.ReadByteData(0), new byte[1]);
		t.Check("env/minus1-first-call-is-device-not-environment", num4 == -1 && num5 == 0 && !world2.Backend.TransportOff && world2.Api.Calls.Count == 2);
		World world3 = new World((0, 3, "PCI\\VEN_1002&DEV_7550&SUBSYS_E4891DA2&REV_C0"));
		GpuBusKey key3 = world3.Key0();
		world3.Api.SetRegisters(0, 80);
		world3.Api.StatusAt[2] = -8;
		world3.Do(key3, 40, GpuOp.ReadByteData(0), new byte[1]);
		int num6 = world3.Do(key3, 40, GpuOp.ReadByteData(0), new byte[1]);
		int num7 = world3.Do(key3, 40, GpuOp.ReadByteData(0), new byte[1]);
		t.Check("env/minus8-later-call-is-device-failure", num6 == -8 && num7 == 0 && !world3.Backend.TransportOff && world3.Api.Calls.Count == 3);
		World world4 = new World((0, 3, "PCI\\VEN_1002&DEV_7550&SUBSYS_E4891DA2&REV_C0"), (1, 5, "PCI\\VEN_1002&DEV_73DF&SUBSYS_E4451DA2&REV_C1"));
		IReadOnlyList<GpuBusInfo> buses2 = world4.Buses;
		world4.Api.SetRegisters(0, 80);
		world4.Api.SetRegisters(1, 80);
		world4.Api.StatusAt[2] = -23;
		int num8 = world4.Do(buses2[0].Key, 40, GpuOp.ReadByteData(0), new byte[1]);
		int num9 = world4.Do(buses2[1].Key, 40, GpuOp.ReadByteData(0), new byte[1]);
		int num10 = world4.Do(buses2[0].Key, 40, GpuOp.ReadByteData(0), new byte[1]);
		t.Check("env/first-call-per-adapter", num8 == 0 && num9 == -23 && num10 == -920003 && world4.Backend.TransportOff && world4.Api.Calls.Count == 2);
		t.Eq("env/off-logged-once", 1, RgbSelftestRunner.Capture.Count("AMD transport off"));
	}

	private static void CreateAndLifecycle(RgbTest t)
	{
		World world = new World((0, 3, "PCI\\VEN_1002&DEV_7550&SUBSYS_E4891DA2&REV_C0"));
		world.Buses.ToList();
		world.Buses.ToList();
		world.Backend.Open();
		int ok;
		if (world.Api.CreateCalls.Count == 1)
		{
			(int, int) tuple = world.Api.CreateCalls[0];
			ok = ((tuple.Item1 == 1 && tuple.Item2 == 1) ? 1 : 0);
		}
		else
		{
			ok = 0;
		}
		t.Check("gv13/create-once-with-1-1", (byte)ok != 0, string.Join(",", world.Api.CreateCalls));
		(string, Exception, int, string)[] array = new (string, Exception, int, string)[4]
		{
			("gv13/entry-point-missing-off", new EntryPointNotFoundException("ADL2_Main_ControlX2_Create"), 0, "entry_point_missing"),
			("gv13/no-driver-off", new DllNotFoundException(), 0, "no_driver"),
			("gv13/not-64bit-off", new PlatformNotSupportedException(), 0, "not_64bit"),
			("gv13/create-rc-off", null, -1, "create_rc_-1")
		};
		for (int i = 0; i < array.Length; i++)
		{
			(string, Exception, int, string) tuple2 = array[i];
			World world2 = new World((0, 3, "PCI\\VEN_1002&DEV_7550&SUBSYS_E4891DA2&REV_C0"));
			world2.Api.CreateThrows = tuple2.Item2;
			world2.Api.CreateRc = tuple2.Item3;
			world2.Api.SetRegisters(0, 80);
			IReadOnlyList<GpuBusInfo> buses = world2.Buses;
			int num = world2.Do(new GpuBusKey(GpuBusType.Amd, 0, 3), 40, GpuOp.ReadByteData(0), new byte[1]);
			bool flag = world2.Backend.Open();
			world2.Backend.Dispose();
			t.Check(tuple2.Item1, buses.Count == 0 && world2.Backend.TransportOff && world2.Backend.OffReason == tuple2.Item4 && num == -920003 && world2.Api.Calls.Count == 0 && world2.Api.AdapterCountCalls == 0 && !flag && world2.Api.CreateCalls.Count == 1 && world2.Api.DestroyCalls == 0, "buses=" + buses.Count + " off=" + world2.Backend.OffReason + " rc=" + num + " creates=" + world2.Api.CreateCalls.Count + " destroys=" + world2.Api.DestroyCalls);
		}
		World world3 = new World((0, 3, "PCI\\VEN_1002&DEV_7550&SUBSYS_E4891DA2&REV_C0"));
		GpuBusKey key = world3.Key0();
		world3.Api.SetRegisters(0, 80);
		int num2 = world3.Do(key, 40, GpuOp.ReadByteData(0), new byte[1]);
		world3.Backend.Dispose();
		world3.Backend.Dispose();
		int num3 = world3.Do(key, 40, GpuOp.ReadByteData(0), new byte[1]);
		t.Check("lifecycle/destroy-once-then-silent", num2 == 0 && world3.Api.DestroyCalls == 1 && num3 == -920003 && world3.Api.Calls.Count == 1 && world3.Buses.Count == 0);
		World world4 = new World((0, 3, "PCI\\VEN_1002&DEV_7550&SUBSYS_E4891DA2&REV_C0"));
		GpuBusKey key2 = world4.Key0();
		world4.Api.I2cThrows = new EntryPointNotFoundException("ADL2_Display_WriteAndReadI2C");
		int num4 = world4.Do(key2, 40, GpuOp.ReadByteData(0), new byte[1]);
		t.Check("lifecycle/i2c-export-missing-off", num4 == -920003 && world4.Backend.TransportOff && world4.Backend.OffReason == "entry_point_missing");
		World world5 = new World((0, 3, "PCI\\VEN_1002&DEV_7550&SUBSYS_E4891DA2&REV_C0"));
		world5.Api.AdapterCountRc = -1;
		t.Check("lifecycle/count-fails-no-gpu-not-off", world5.Buses.Count == 0 && !world5.Backend.TransportOff && world5.Api.AdapterInfoCalls == 0);
	}

	private static void Buffers(RgbTest t)
	{
		World world = new World((0, 3, "PCI\\VEN_1002&DEV_7550&SUBSYS_24241458&REV_C0"));
		GpuBusKey key = world.Key0();
		world.Api.RawReplies[(0, 234)] = new byte[1] { 1 };
		byte[] array = Frame(64, 16, 1);
		GpuOp op = GpuOp.RawWrite(array);
		world.Api.MutateBuffer = (Span<byte> s) =>
		{
			s.Fill(238);
		};
		world.Do(key, 117, op);
		world.Api.MutateBuffer = null;
		t.Check("buffer/caller-data-never-handed-to-driver", array[0] == 16 && array[2] == 0 && op.Data.Span[0] == 16 && world.Api.Calls[0].In[0] == 16);
		world.Do(key, 117, GpuOp.RawWrite(Enumerable.Repeat((byte)90, 64).ToArray()));
		byte[] array2 = new byte[4];
		world.Do(key, 117, GpuOp.RawRead(4), array2);
		t.Check("buffer/read-starts-zeroed-no-residue", world.Api.Calls[2].In.All((byte b) => b == 0) && RgbTest.ToHex(array2) == "01 00 00 00", "in=" + RgbTest.ToHex(world.Api.Calls[2].In));
		t.Check("buffer/length-is-exactly-datasize", world.Api.Calls.All((SimAdlCall c) => c.BufferLength == c.Record.DataSize), string.Join(",", world.Api.Calls.Select((SimAdlCall c) => c.BufferLength + "/" + c.Record.DataSize)));
		World world2 = new World((0, 3, "PCI\\VEN_1002&DEV_7550&SUBSYS_E4891DA2&REV_C0"));
		GpuBusKey key2 = world2.Key0();
		world2.Api.StatusAt[1] = -1;
		byte[] array3 = new byte[1] { 119 };
		world2.Do(key2, 40, GpuOp.ReadByteData(0), array3);
		t.Check("buffer/failed-read-does-not-copy", array3[0] == 119 && world2.Api.Calls.Count == 1);
	}

	private static void Slow(RgbTest t)
	{
		World w = new World((0, 3, "PCI\\VEN_1002&DEV_7550&SUBSYS_E4891DA2&REV_C0"));
		GpuBusKey key = w.Key0();
		w.Api.SetRegisters(0, 80);
		w.Api.OnCall = (int _) =>
		{
			w.Clock.Advance(60L);
		};
		int num = w.Do(key, 40, GpuOp.ReadByteData(0), new byte[1]);
		t.Check("slow/single-call-over-50ms-fails", num == -920005 && w.Api.Calls.Count == 1 && !w.Backend.TransportOff);
		t.Eq("slow/logged-once", 1, RgbSelftestRunner.Capture.Count("treated as a device failure"));
		World s = new World((0, 3, "PCI\\VEN_1002&DEV_7550&SUBSYS_E4891DA2&REV_C0"));
		GpuBusKey sk = s.Key0();
		s.Api.SetRegisters(0, 80);
		s.Api.OnCall = (int _) =>
		{
			s.Clock.Advance(25L);
		};
		List<int> list = (from _ in Enumerable.Range(0, 3)
			select s.Do(sk, 40, GpuOp.ReadByteData(0), new byte[1])).ToList();
		t.Check("slow/three-over-20ms-fail-on-third", list[0] == 0 && list[1] == 0 && list[2] == -920005, string.Join(",", list));
		World q = new World((0, 3, "PCI\\VEN_1002&DEV_7550&SUBSYS_E4891DA2&REV_C0"));
		GpuBusKey qk = q.Key0();
		q.Api.SetRegisters(0, 80);
		int[] steps = new int[5] { 25, 25, 5, 25, 25 };
		q.Api.OnCall = (int i) =>
		{
			q.Clock.Advance(steps[(i - 1) % steps.Length]);
		};
		List<int> list2 = steps.Select((int _) => q.Do(qk, 40, GpuOp.ReadByteData(0), new byte[1])).ToList();
		t.Check("slow/fast-call-resets-streak", list2.All((int x) => x == 0), string.Join(",", list2));
	}

	private static void Stack(RgbTest t)
	{
		World world = new World((0, 3, "PCI\\VEN_1002&DEV_731F&SUBSYS_04E21043&REV_C1"));
		GpuBusInfo bus = world.Buses[0];
		byte[] array = world.Api.SetRegisters(0, 84);
		array[32] = 21;
		array[33] = 137;
		GuardedGpuI2c guardedGpuI2c = new GuardedGpuI2c(world.Backend, bus, new HoldGate(), world.Clock);
		GpuAllowRow row = GpuAllowlist.For(bus.Quad, GpuBusType.Amd)[0];
		GpuIdentityChannel gpuIdentityChannel = guardedGpuI2c.ForCandidate(row);
		byte[] array2 = new byte[1];
		TxResult txResult = gpuIdentityChannel.Execute(GpuOp.ReadByteData(32), array2);
		t.Check("stack/guarded-identity-over-adl", txResult == TxResult.Ok && array2[0] == 21 && gpuIdentityChannel.HasEvidence && world.Api.Calls.Count == 1 && world.Rec(0) == R(84, 32, 1, 1), txResult.ToString() + " " + world.Rec(0));
		World world2 = new World((0, 3, "PCI\\VEN_1002&DEV_7550&SUBSYS_24241458&REV_C0"));
		GpuBusInfo bus2 = world2.Buses[0];
		world2.Api.RawReplies[(0, 234)] = new byte[4] { 1, 2, 1, 0 };
		GpuIdentityChannel gpuIdentityChannel2 = new GuardedGpuI2c(world2.Backend, bus2, new HoldGate(), world2.Clock).ForCandidate(GpuAllowlist.For(bus2.Quad, GpuBusType.Amd)[0]);
		byte[] array3 = new byte[4];
		TxResult txResult2 = gpuIdentityChannel2.ExecutePair(GpuOp.RawWrite(Frame(64, 16, 1)), GpuOp.RawRead(4), array3);
		t.Check("stack/blackwell-pair-pass", txResult2 == TxResult.Ok && RgbTest.ToHex(array3) == "01 02 01 00" && world2.Api.Calls.Count == 2, txResult2.ToString());
		World world3 = new World((0, 3, "PCI\\VEN_1002&DEV_7550&SUBSYS_24241458&REV_C0"));
		GpuBusInfo bus3 = world3.Buses[0];
		world3.Api.RawReplies[(0, 234)] = new byte[4] { 1, 2, 1, 0 };
		world3.Api.StatusAt[1] = -23;
		GpuIdentityChannel gpuIdentityChannel3 = new GuardedGpuI2c(world3.Backend, bus3, new HoldGate(), world3.Clock).ForCandidate(GpuAllowlist.For(bus3.Quad, GpuBusType.Amd)[0]);
		TxResult txResult3 = gpuIdentityChannel3.ExecutePair(GpuOp.RawWrite(Frame(64, 16, 1)), GpuOp.RawRead(4), new byte[4]);
		t.Check("stack/blackwell-query-env-fail-one-call-rejected", txResult3 == TxResult.BusError && world3.Api.Calls.Count == 1 && gpuIdentityChannel3.State == DeviceHealthState.Rejected && world3.Backend.TransportOff, txResult3.ToString() + " " + gpuIdentityChannel3.State);
	}
}
