using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.Rgb.Testing;

public sealed class CoreSafetySuite : IRgbSelftestSuite
{
	private sealed class SmbusWorld
	{
		public readonly RgbTrace Trace = new RgbTrace();

		public readonly FakeClock Clock = new FakeClock(1000000L);

		public readonly HoldGate Hold = new HoldGate();

		public readonly SimSmbusBackend Backend;

		public readonly FakeSmbusMutex Mutex;

		public readonly GuardedSmbus Bus;

		public SmbusWorld(bool piix4 = false, RgbPolicy policy = RgbPolicy.Animate, SmbusDimmGen gen = SmbusDimmGen.Ddr4)
		{
			Backend = new SimSmbusBackend(Trace, piix4, gen);
			Mutex = new FakeSmbusMutex(Trace);
			Hold.SetPolicy(policy);
			Bus = new GuardedSmbus(Backend, Mutex, Hold, Clock, Backend.Gen);
			RgbLog.ResetLatchesForTest();
			RgbSelftestRunner.Capture.Clear();
			RgbSelftestRunner.Capture.Trace = Trace;
		}

		public SmbusDeviceHandle BindAt(byte addr, SmbusRegisterPolicy pol, bool promote = true)
		{
			if (!Backend.Devices.ContainsKey(addr))
			{
				Backend.AddDevice(addr).Regs[67] = 28;
			}
			Bus.BeginDetectionPass();
			Bus.Probe.ReadByteData(addr, 67, out var value);
			Bus.Probe.ReadByteData(addr, 68, out value);
			SmbusDeviceHandle smbusDeviceHandle = Bus.Bind(addr, pol, RamCaps, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gfr() + addr.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ER()));
			if (promote)
			{
				smbusDeviceHandle.Promote(pol);
			}
			Backend.ResetCounters();
			Mutex.ResetCounters();
			Trace.Clear();
			RgbSelftestRunner.Capture.Clear();
			return smbusDeviceHandle;
		}

		public TxResult Raw(byte addr, SmbusOp op, SmbusDeviceHandle? dev = null)
		{
			byte[] array = new byte[32];
			return Bus.Run(addr, new SmbusOp[1] { op }, array, dev);
		}
	}

	private sealed class TestSmbusPolicy : SmbusRegisterPolicy
	{
		public override bool AllowsRead(byte reg)
		{
			return reg != 254;
		}

		public override bool AllowsWrite(byte reg, SmbusProtocol p, ReadOnlySpan<byte> data)
		{
			return reg != 254;
		}

		public override bool IsSaveShaped(byte reg, ReadOnlySpan<byte> data)
		{
			return reg == 130;
		}
	}

	private sealed class RefuseBatchPolicy : SmbusRegisterPolicy
	{
		public override bool AllowsRead(byte reg)
		{
			return true;
		}

		public override bool AllowsWrite(byte reg, SmbusProtocol p, ReadOnlySpan<byte> data)
		{
			return true;
		}

		public override bool AllowsBatch(IReadOnlyList<SmbusOp> ops)
		{
			return false;
		}
	}

	private sealed class GpuWorld
	{
		public readonly RgbTrace Trace = new RgbTrace();

		public readonly FakeClock Clock = new FakeClock(1000000L);

		public readonly HoldGate Hold = new HoldGate();

		public readonly SimGpuI2cBackend Backend;

		public readonly GuardedGpuI2c G;

		public readonly GpuBusInfo Info;

		public GpuWorld(string quad, GpuBusType type = GpuBusType.Nv)
		{
			GpuQuad.TryParse(quad, out var q);
			Backend = new SimGpuI2cBackend(Trace, type);
			Info = Backend.AddBus(0, 1, q);
			Hold.SetPolicy(RgbPolicy.Animate);
			G = new GuardedGpuI2c(Backend, Info, Hold, Clock);
			RgbLog.ResetLatchesForTest();
			RgbSelftestRunner.Capture.Clear();
		}

		public GpuAllowRow Row(byte addr)
		{
			return GpuAllowlist.For(Info.Quad, Info.Key.Type).First((GpuAllowRow r) => r.Addr7 == addr);
		}

		public GpuEndpoint FakeEndpoint(GpuAllowRow row, bool identity)
		{
			return new GpuEndpoint(row, GpuShapeTable.For(row.Family, row.Variant), new DeviceHealth(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eci(), new BusHealth()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eci(), identity);
		}
	}

	private sealed class TestHidPolicy : HidReportPolicy
	{
		private readonly bool _active;

		public override int MaxReportLength => 65;

		public override int ConfigMaxPerSecond => 10;

		public TestHidPolicy(bool active)
		{
			_active = active;
		}

		public override bool Allows(HidReportKind kind, ReadOnlySpan<byte> report, out HidRateClass rate, out string reason)
		{
			rate = HidRateClass.Identity;
			reason = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
			switch (kind)
			{
			case HidReportKind.InputRead:
				return true;
			case HidReportKind.FeatureGet:
				if (report.Length > 0)
				{
					return report[0] == 82;
				}
				return false;
			default:
				if (report.Length < 2 || report[0] != 236)
				{
					reason = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gfS();
					return false;
				}
				if (!_active)
				{
					byte b = report[1];
					if (b == 130 || b == 176)
					{
						return true;
					}
					reason = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gfs();
					return false;
				}
				switch (report[1])
				{
				case 64:
					rate = HidRateClass.Stream;
					return true;
				case 53:
					rate = HidRateClass.Config;
					return true;
				case 63:
					rate = HidRateClass.Config;
					return true;
				default:
					reason = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gfT();
					return false;
				}
			}
		}

		public override bool IsSaveShaped(HidReportKind kind, ReadOnlySpan<byte> report)
		{
			if (report.Length > 1)
			{
				return report[1] == 63;
			}
			return false;
		}
	}

	private static readonly RgbDeviceCaps RamCaps = new RgbDeviceCaps(RgbClass.SmbusRam, RgbHwModes.None, 4, HwSpeed: false, HwBrightness: false, PreferHwForFree: false);

	private static readonly RgbDeviceCaps GpuCaps = new RgbDeviceCaps(RgbClass.GpuNv, RgbHwModes.Static, 0, HwSpeed: true, HwBrightness: true, PreferHwForFree: true);

	private static readonly RgbDeviceCaps UsbCaps = new RgbDeviceCaps(RgbClass.UsbDirect, RgbHwModes.Static, 30, HwSpeed: false, HwBrightness: false, PreferHwForFree: false);

	public string Name => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eYL();

	public int Order => 10;

	public RgbHostKind Host => RgbHostKind.Helper;

	public void Run(RgbTest t)
	{
		AddressLists(t);
		SmbusV11(t);
		SmbusV12AndGv5(t);
		SmbusGv6(t);
		SmbusGv7(t);
		SmbusBatchAndFailures(t);
		SmbusBindAndHold(t);
		SmbusGenerationAndFrames(t);
		GpuDenyAndAllowlist(t);
		GpuSaves(t);
		GpuShapes(t);
		GpuIsolationAndEne(t);
		GpuHoldAndSpacing(t);
		Hid(t);
		Units(t);
		AllowlistFacts(t);
		Smbios(t);
	}

	private static SmbiosMemory Mem(int type)
	{
		return new SmbiosMemory(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eYl(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ua(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ua(), type);
	}

	private static byte[] Frame(int len, params byte[] head)
	{
		byte[] array = new byte[len];
		head.CopyTo(array, 0);
		return array;
	}

	private static void AddressLists(RgbTest t)
	{
		bool flag = true;
		bool flag2 = true;
		for (int i = 0; i <= 127; i++)
		{
			byte addr = (byte)i;
			bool flag3 = (i >= 80 && i <= 87) || i == 54 || i == 55 || (i >= 24 && i <= 31);
			flag &= Invariant1.IsCoreDenied(addr) == flag3;
			bool flag4 = (i >= 88 && i <= 95) || (i >= 112 && i <= 119) || (i >= 57 && i <= 61);
			bool flag5 = i >= 112 && i <= 119;
			bool flag6 = i >= 112 && i <= 118;
			flag2 &= SmbusAllowlist.Allows(addr, write: false, SmbusDimmGen.Ddr4) == flag4 && SmbusAllowlist.Allows(addr, write: true, SmbusDimmGen.Ddr4) == flag4 && SmbusAllowlist.Allows(addr, write: false, SmbusDimmGen.Ddr5) == flag5 && SmbusAllowlist.Allows(addr, write: true, SmbusDimmGen.Ddr5) == flag6 && !SmbusAllowlist.Allows(addr, write: false, SmbusDimmGen.Unknown) && !SmbusAllowlist.Allows(addr, write: true, SmbusDimmGen.Unknown);
		}
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eYM(), flag, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eYm(), flag2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eYN(), !SmbusAllowlist.Allows(88, write: false, SmbusDimmGen.Ddr5) && !SmbusAllowlist.Allows(95, write: true, SmbusDimmGen.Ddr5), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eYn(), SmbusAllowlist.Allows(119, write: false, SmbusDimmGen.Ddr5) && !SmbusAllowlist.Allows(119, write: true, SmbusDimmGen.Ddr5), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eYO(), !SmbusAllowlist.Allows(112, write: false, (SmbusDimmGen)7), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		bool flag7 = true;
		for (int j = 0; j <= 127; j++)
		{
			byte addr2 = (byte)j;
			bool flag8 = j >= 24 && j <= 27;
			flag7 &= SmbusCorsairDdr5Window.Opens(addr2, SmbusDimmGen.Ddr5Corsair) == flag8 && !SmbusCorsairDdr5Window.Opens(addr2, SmbusDimmGen.Ddr5) && !SmbusCorsairDdr5Window.Opens(addr2, SmbusDimmGen.Ddr4) && !SmbusCorsairDdr5Window.Opens(addr2, SmbusDimmGen.Unknown) && SmbusAllowlist.Allows(addr2, write: true, SmbusDimmGen.Ddr5Corsair) == (flag8 || SmbusAllowlist.Allows(addr2, write: true, SmbusDimmGen.Ddr5)) && SmbusAllowlist.Allows(addr2, write: false, SmbusDimmGen.Ddr5Corsair) == (flag8 || SmbusAllowlist.Allows(addr2, write: false, SmbusDimmGen.Ddr5)) && SmbusDenylist.Denies(addr2, write: false, SmbusProtocol.ByteData, SmbusDimmGen.Ddr5Corsair) == (SmbusDenylist.Denies(addr2, write: false, SmbusProtocol.ByteData) && !flag8);
		}
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eYo(), flag7, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eYP(), SmbusDenylist.Denies(25, write: true, SmbusProtocol.Quick, SmbusDimmGen.Ddr5Corsair) && SmbusDenylist.Denies(25, write: false, SmbusProtocol.I2cBlockData, SmbusDimmGen.Ddr5Corsair) && !SmbusDenylist.Denies(25, write: true, SmbusProtocol.BlockData, SmbusDimmGen.Ddr5Corsair), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eYp(), SmbusDenylist.Denies(25, write: false, SmbusProtocol.ByteData, SmbusDimmGen.Ddr4) && !SmbusAllowlist.Allows(25, write: false, SmbusDimmGen.Ddr4) && SmbusDenylist.Denies(28, write: false, SmbusProtocol.ByteData, SmbusDimmGen.Ddr5Corsair), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eYQ(), SmbusDimm.FromSmbios(new SmbiosInfo(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aJw(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DKI(), new SmbiosMemory[2]
		{
			Mem(26),
			Mem(26)
		})) == SmbusDimmGen.Ddr4 && SmbusDimm.FromSmbios(new SmbiosInfo(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aJw(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DKI(), new SmbiosMemory[2]
		{
			Mem(34),
			Mem(34)
		})) == SmbusDimmGen.Ddr5 && SmbusDimm.FromSmbios(new SmbiosInfo(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aJw(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DKI(), new SmbiosMemory[2]
		{
			Mem(26),
			Mem(34)
		})) == SmbusDimmGen.Unknown && SmbusDimm.FromSmbios(new SmbiosInfo(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aJw(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DKI(), new SmbiosMemory[1] { Mem(0) })) == SmbusDimmGen.Unknown && SmbusDimm.FromSmbios(SmbiosInfo.Empty) == SmbusDimmGen.Unknown && SmbusDimm.FromSmbios(null) == SmbusDimmGen.Unknown, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		bool flag9 = true;
		for (int k = 0; k <= 127; k++)
		{
			byte addr3 = (byte)k;
			bool flag10 = (k >= 80 && k <= 87) || (k >= 48 && k <= 55) || (k >= 64 && k <= 79) || (k >= 24 && k <= 31) || k <= 7 || (k >= 96 && k <= 103) || k >= 120;
			flag9 &= SmbusDenylist.Denies(addr3, write: false, SmbusProtocol.ByteData) == flag10 && SmbusDenylist.Denies(addr3, write: true, SmbusProtocol.ByteData) == flag10;
		}
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eYq(), flag9, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		bool flag11 = true;
		SmbusProtocol[] values = Enum.GetValues<SmbusProtocol>();
		foreach (SmbusProtocol smbusProtocol in values)
		{
			bool flag12;
			switch (smbusProtocol)
			{
			case SmbusProtocol.Quick:
			case SmbusProtocol.Byte:
			case SmbusProtocol.ProcCall:
			case SmbusProtocol.I2cBlockBroken:
			case SmbusProtocol.BlockProcCall:
			case SmbusProtocol.I2cBlockData:
				flag12 = true;
				break;
			default:
				flag12 = false;
				break;
			}
			bool flag13 = flag12;
			flag11 &= SmbusDenylist.Denies(88, write: false, smbusProtocol) == flag13 && SmbusDenylist.Denies(88, write: true, smbusProtocol) == flag13;
		}
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eYR(), flag11, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eYr(), SmbusDenylist.Denies(88, write: false, (SmbusProtocol)9), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eYS(), SmbusDenylist.Denies(128, write: false, SmbusProtocol.ByteData) && SmbusDenylist.Denies(208, write: true, SmbusProtocol.ByteData), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
	}

	private static void SmbusGenerationAndFrames(RgbTest t)
	{
		SmbusWorld smbusWorld = new SmbusWorld(piix4: false, RgbPolicy.Animate, SmbusDimmGen.Ddr5);
		smbusWorld.Backend.AddDevice(88).Regs[67] = 26;
		smbusWorld.Backend.AddDevice(113).Regs[160] = 0;
		smbusWorld.Backend.AddDevice(119).Regs[160] = 0;
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eYs(), smbusWorld.Raw(88, SmbusOp.ReadByteData(67)) == TxResult.Denied && smbusWorld.Backend.CallCount == 0 && smbusWorld.Mutex.AcquireCalls == 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Eq(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eYT(), TxResult.Ok, smbusWorld.Raw(113, SmbusOp.ReadByteData(160)));
		t.Eq(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eYt(), TxResult.Ok, smbusWorld.Raw(119, SmbusOp.ReadByteData(160)));
		smbusWorld.Bus.BeginDetectionPass();
		smbusWorld.Bus.Probe.ReadByteData(119, 160, out var value);
		smbusWorld.Bus.Probe.ReadByteData(119, 160, out value);
		bool ok = false;
		try
		{
			smbusWorld.Bus.Bind(119, new TestSmbusPolicy(), RamCaps, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eYU());
		}
		catch (InvalidOperationException)
		{
			ok = true;
		}
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eYu(), ok, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		string row = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eYV();
		SimSmbusBackend backend = smbusWorld.Backend;
		SmbusOp op = SmbusOp.WriteByteData(1, 0);
		t.Check(row, backend.Xfer(119, in op, Span<byte>.Empty, out var _) == TxResult.Denied, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		SmbusWorld smbusWorld2 = new SmbusWorld(piix4: false, RgbPolicy.Animate, SmbusDimmGen.Unknown);
		smbusWorld2.Backend.AddDevice(88).Regs[67] = 26;
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eYv(), smbusWorld2.Raw(88, SmbusOp.ReadByteData(67)) == TxResult.Denied && smbusWorld2.Raw(112, SmbusOp.ReadByteData(160)) == TxResult.Denied && smbusWorld2.Backend.CallCount == 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		SmbusWorld smbusWorld3 = new SmbusWorld();
		smbusWorld3.Backend.AddDevice(88).Regs[67] = 26;
		t.Eq(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eYW(), TxResult.Ok, smbusWorld3.Raw(88, SmbusOp.ReadByteData(67)));
		SmbusWorld smbusWorld4 = new SmbusWorld();
		SmbusDeviceHandle smbusDeviceHandle = smbusWorld4.BindAt(88, new RefuseBatchPolicy());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eYw(), smbusDeviceHandle.Execute(new SmbusBatch(SmbusOp.WriteByteData(16, 1))) == TxResult.NotPermitted && smbusWorld4.Backend.CallCount == 0 && smbusWorld4.Mutex.AcquireCalls == 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		SmbusWorld smbusWorld5 = new SmbusWorld();
		SmbusDeviceHandle smbusDeviceHandle2 = smbusWorld5.BindAt(88, new TestSmbusPolicy());
		SmbusBatch write = new SmbusBatch(SmbusOp.WriteByteData(16, 1));
		int num = 0;
		for (int i = 0; i < 4; i++)
		{
			smbusDeviceHandle2.BeginFrame();
			for (int j = 0; j < 3; j++)
			{
				if (smbusDeviceHandle2.Execute(write) == TxResult.Ok)
				{
					num++;
				}
			}
			smbusDeviceHandle2.EndFrame();
		}
		smbusDeviceHandle2.BeginFrame();
		TxResult txResult = smbusDeviceHandle2.Execute(write);
		smbusDeviceHandle2.EndFrame();
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eYX(), num == 12 && smbusWorld5.Backend.CallCount == 12, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eYx() + num + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eYY() + smbusWorld5.Backend.CallCount);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eYy(), txResult == TxResult.RateLimited && smbusWorld5.Backend.CallCount == 12, txResult.ToString());
		SmbusWorld smbusWorld6 = new SmbusWorld();
		SmbusDeviceHandle hn = smbusWorld6.BindAt(88, new TestSmbusPolicy());
		List<TxResult> list = (from _ in Enumerable.Range(0, 6)
			select hn.Execute(write)).ToList();
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eYZ(), list.Take(4).All((TxResult r) => r == TxResult.Ok) && list.Skip(4).All((TxResult r) => r == TxResult.RateLimited), string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG(), list));
	}

	private static void SmbusV11(RgbTest t)
	{
		(string, byte, SmbusOp, bool, bool, TxResult)[] array = new(string, byte, SmbusOp, bool, bool, TxResult)[16]
		{
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eYz(), 80, SmbusOp.WriteByteData(0, byte.MaxValue), false, true, TxResult.Denied),
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eyA(), 54, SmbusOp.ReadByteData(0), false, true, TxResult.Denied),
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eya(), 49, SmbusOp.ReadByteData(0), false, true, TxResult.Denied),
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eyB(), 53, SmbusOp.ReadWordData(0), false, true, TxResult.Denied),
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eyb(), 64, SmbusOp.ReadByteData(0), false, true, TxResult.Denied),
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eyC(), 102, SmbusOp.ReadByteData(0), false, true, TxResult.Denied),
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eyc(), 126, SmbusOp.ReadByteData(0), false, true, TxResult.Denied),
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eyD(), 32, SmbusOp.ReadByteData(0), false, false, TxResult.Denied),
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eyd(), 113, SmbusOp.ReadByteData(67), true, false, TxResult.Ok),
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eyE(), 74, SmbusOp.ReadByteData(0), false, true, TxResult.Denied),
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eye(), 26, SmbusOp.WriteWordData(1, 0), false, true, TxResult.Denied),
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eyF(), 88, new SmbusOp(Write: true, SmbusProtocol.Quick, 0, null, 0), true, true, TxResult.Denied),
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eyf(), 88, new SmbusOp(Write: false, SmbusProtocol.Quick, 0, null, 0), true, true, TxResult.Denied),
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eyG(), 89, SmbusOp.WriteByteData(16, 1), true, false, TxResult.NotPermitted),
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eyg(), 26, SmbusOp.ReadByteData(67), false, true, TxResult.Denied),
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eyH(), 88, SmbusOp.ReadByteData(67), true, false, TxResult.Ok)
		};
		for (int i = 0; i < array.Length; i++)
		{
			(string, byte, SmbusOp, bool, bool, TxResult) tuple = array[i];
			t.Eq(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eyh() + tuple.Item1 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eyI(), tuple.Item4, SmbusAllowlist.Allows(tuple.Item2, tuple.Item3.Write, SmbusDimmGen.Ddr4));
			t.Eq(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eyh() + tuple.Item1 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eyi(), tuple.Item5, SmbusDenylist.Denies(tuple.Item2, tuple.Item3.Write, tuple.Item3.Protocol));
			SmbusWorld smbusWorld = new SmbusWorld();
			smbusWorld.Backend.AddDevice(tuple.Item2).Regs[67] = 26;
			TxResult txResult = smbusWorld.Raw(tuple.Item2, tuple.Item3);
			int num = ((tuple.Item6 == TxResult.Ok) ? 1 : 0);
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eyh() + tuple.Item1 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eyJ(), txResult == tuple.Item6 && smbusWorld.Backend.CallCount == num && smbusWorld.Mutex.AcquireCalls == num, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eyj() + txResult.ToString() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eYY() + smbusWorld.Backend.CallCount + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eyK() + smbusWorld.Mutex.AcquireCalls);
		}
	}

	private static void SmbusV12AndGv5(RgbTest t)
	{
		SmbusWorld smbusWorld = new SmbusWorld();
		smbusWorld.Backend.AddDevice(88).Regs[67] = 28;
		FakeTimerScope fakeTimerScope = new FakeTimerScope(smbusWorld.Trace);
		fakeTimerScope.Want(on: true);
		byte value;
		TxResult txResult = smbusWorld.Bus.Probe.ReadByteData(88, 67, out value);
		fakeTimerScope.Want(on: false);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eyk(), string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG(), smbusWorld.Trace.Events) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eyL(), smbusWorld.Trace.ToString());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eyl(), txResult == TxResult.Ok && value == 28 && smbusWorld.Mutex.AcquireCalls == 1 && smbusWorld.Mutex.ReleaseCalls == 1 && smbusWorld.Backend.CallCount == 1 && smbusWorld.Mutex.LastTimeoutMs == 250, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eyM(), !smbusWorld.Trace.LogInsideHold(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		SmbusWorld smbusWorld2 = new SmbusWorld(piix4: true);
		smbusWorld2.Backend.AddDevice(88).Regs[67] = 28;
		smbusWorld2.Bus.Probe.ReadByteData(88, 67, out var value2);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eym(), string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG(), smbusWorld2.Trace.Events) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eyN(), smbusWorld2.Trace.ToString());
		SmbusWorld smbusWorld3 = new SmbusWorld(piix4: true);
		smbusWorld3.Backend.AddDevice(88).Regs[67] = 28;
		smbusWorld3.Backend.Port = 2;
		smbusWorld3.Bus.Probe.ReadByteData(88, 67, out value2);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eyn(), string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG(), smbusWorld3.Trace.Events) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eyO(), smbusWorld3.Trace.ToString());
		t.Eq(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eyo(), 2, smbusWorld3.Backend.Port);
		SmbusWorld smbusWorld4 = new SmbusWorld(piix4: true);
		SmbusDeviceHandle smbusDeviceHandle = smbusWorld4.BindAt(88, new TestSmbusPolicy());
		smbusWorld4.Backend.Port = 2;
		SmbusBatch batch = new SmbusBatch(SmbusOp.WriteBlockData(49, new byte[18]), SmbusOp.WriteBlockData(50, new byte[18]));
		TxResult txResult2 = smbusDeviceHandle.Execute(batch);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eyP(), txResult2 == TxResult.Ok && string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG(), smbusWorld4.Trace.Events) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eyp(), txResult2.ToString() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET() + smbusWorld4.Trace);
		t.Eq(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eyQ(), DeviceHealthState.Active, smbusDeviceHandle.Health);
	}

	private static void SmbusGv6(RgbTest t)
	{
		SmbusWorld smbusWorld = new SmbusWorld();
		SmbusDeviceHandle smbusDeviceHandle = smbusWorld.BindAt(88, new TestSmbusPolicy());
		smbusWorld.Mutex.Script.Enqueue(SmbusMutexWait.Timeout);
		byte value;
		TxResult txResult = smbusDeviceHandle.ReadByteData(16, out value);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eyq(), txResult == TxResult.Timeout && smbusWorld.Backend.CallCount == 0 && smbusDeviceHandle.Health != DeviceHealthState.Disabled && smbusWorld.Bus.ConsecutiveMutexTimeouts == 1, txResult.ToString() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET() + smbusDeviceHandle.Health);
		for (int i = 0; i < 19; i++)
		{
			smbusWorld.Mutex.Script.Enqueue(SmbusMutexWait.Timeout);
		}
		for (int j = 0; j < 19; j++)
		{
			smbusDeviceHandle.ReadByteData(16, out value);
		}
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eyR(), smbusWorld.Bus.Paused && smbusWorld.Bus.ConsecutiveMutexTimeouts == 20 && RgbSelftestRunner.Capture.Count(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eyr()) == 1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		int acquireCalls = smbusWorld.Mutex.AcquireCalls;
		TxResult txResult2 = smbusDeviceHandle.ReadByteData(16, out value);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eyS(), txResult2 == TxResult.Timeout && smbusWorld.Mutex.AcquireCalls == acquireCalls && smbusWorld.Backend.CallCount == 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		smbusWorld.Clock.Advance(60001L);
		TxResult txResult3 = smbusDeviceHandle.ReadByteData(16, out value);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eys(), txResult3 == TxResult.Ok && smbusWorld.Backend.CallCount == 1 && smbusWorld.Bus.ConsecutiveMutexTimeouts == 0 && smbusDeviceHandle.Health != DeviceHealthState.Disabled, txResult3.ToString());
		SmbusWorld a2 = new SmbusWorld();
		a2.Backend.AddDevice(88);
		a2.Bus.BeginDetectionPass();
		a2.Mutex.Script.Enqueue(SmbusMutexWait.Timeout);
		TxResult txResult4 = a2.Bus.Probe.ReadByteData(88, 67, out value);
		a2.Bus.Probe.ReadByteData(88, 67, out value);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eyT(), txResult4 == TxResult.Timeout, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Throws<InvalidOperationException>(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eyt(), delegate
		{
			a2.Bus.Bind(88, new TestSmbusPolicy(), RamCaps, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eZT());
		});
		SmbusWorld smbusWorld2 = new SmbusWorld();
		smbusWorld2.Backend.AddDevice(88).Regs[67] = 28;
		smbusWorld2.Mutex.Script.Enqueue(SmbusMutexWait.Abandoned);
		byte value2;
		TxResult txResult5 = smbusWorld2.Bus.Probe.ReadByteData(88, 67, out value2);
		IReadOnlyList<string> events = smbusWorld2.Trace.Events;
		int num = events.ToList().LastIndexOf(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qf());
		int num2 = events.ToList().FindIndex((string e) => e.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eyu(), StringComparison.Ordinal));
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eyU(), txResult5 == TxResult.Ok && value2 == 28 && smbusWorld2.Mutex.ReleaseCalls == 1 && RgbSelftestRunner.Capture.Count(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eyu()) == 1 && num2 > num && !smbusWorld2.Trace.LogInsideHold(), smbusWorld2.Trace.ToString());
		SmbusWorld smbusWorld3 = new SmbusWorld();
		smbusWorld3.Backend.AddDevice(88);
		smbusWorld3.Mutex.Script.Enqueue(SmbusMutexWait.Unavailable);
		TxResult txResult6 = smbusWorld3.Bus.Probe.ReadByteData(88, 67, out value);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eyV(), txResult6 == TxResult.TransportClosed && smbusWorld3.Bus.Closed && smbusWorld3.Backend.CallCount == 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		TxResult txResult7 = smbusWorld3.Bus.Probe.ReadByteData(88, 67, out value);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eyv(), txResult7 == TxResult.TransportClosed && smbusWorld3.Backend.CallCount == 0 && smbusWorld3.Mutex.AcquireCalls == 1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
	}

	private static void SmbusGv7(RgbTest t)
	{
		byte[] array = new byte[3] { 80, 83, 87 };
		for (int i = 0; i < array.Length; i++)
		{
			byte addr = array[i];
			SmbusWorld smbusWorld = new SmbusWorld();
			TxResult txResult = smbusWorld.Raw(addr, SmbusOp.WriteByteData(0, 0));
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eyW() + addr.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ER()) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eyw(), txResult == TxResult.Denied && smbusWorld.Mutex.AcquireCalls == 0 && smbusWorld.Backend.CallCount == 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		}
		array = new byte[2] { 54, 80 };
		byte value;
		for (int j = 0; j < array.Length; j++)
		{
			byte addr2 = array[j];
			SmbusWorld smbusWorld2 = new SmbusWorld();
			TxResult txResult2 = smbusWorld2.Bus.Probe.ReadByteData(addr2, 0, out value);
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eyX() + addr2.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ER()) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eyw(), txResult2 == TxResult.Denied && smbusWorld2.Mutex.AcquireCalls == 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		}
		array = new byte[2] { 54, 55 };
		for (int k = 0; k < array.Length; k++)
		{
			byte addr3 = array[k];
			SmbusWorld smbusWorld3 = new SmbusWorld();
			TxResult txResult3 = smbusWorld3.Raw(addr3, new SmbusOp(Write: true, SmbusProtocol.Quick, 0, null, 0));
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eyx() + addr3.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ER()) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eyw(), txResult3 == TxResult.Denied && smbusWorld3.Backend.CallCount == 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		}
		bool flag = true;
		for (int l = 24; l <= 31; l++)
		{
			SmbusWorld smbusWorld4 = new SmbusWorld();
			flag &= smbusWorld4.Raw((byte)l, SmbusOp.WriteWordData(0, 0)) == TxResult.Denied && smbusWorld4.Raw((byte)l, SmbusOp.WriteBlockData(0, new byte[1] { 1 })) == TxResult.Denied && smbusWorld4.Backend.CallCount == 0;
		}
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eyY(), flag, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		SmbusWorld smbusWorld5 = new SmbusWorld();
		smbusWorld5.Backend.AddDevice(26);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eyy(), smbusWorld5.Bus.Probe.ReadByteData(26, 67, out value) == TxResult.Denied && smbusWorld5.Backend.CallCount == 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		SmbusWorld smbusWorld6 = new SmbusWorld();
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eyZ(), smbusWorld6.Raw(88, new SmbusOp(Write: true, SmbusProtocol.Quick, 0, null, 0)) == TxResult.Denied && smbusWorld6.Raw(88, new SmbusOp(Write: false, SmbusProtocol.Quick, 0, null, 0)) == TxResult.Denied && smbusWorld6.Backend.CallCount == 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		SmbusWorld smbusWorld7 = new SmbusWorld();
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eyz(), smbusWorld7.Raw(88, new SmbusOp(Write: true, SmbusProtocol.ProcCall, 0, new byte[2], 2)) == TxResult.Denied, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		array = new byte[3] { 49, 52, 74 };
		for (int m = 0; m < array.Length; m++)
		{
			byte addr4 = array[m];
			SmbusWorld smbusWorld8 = new SmbusWorld();
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eZA() + addr4.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ER()) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eyw(), smbusWorld8.Raw(addr4, SmbusOp.WriteByteData(0, 0)) == TxResult.Denied, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		}
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eZa(), SmbusAllowlist.Allows(88, write: true, SmbusDimmGen.Ddr4) && !SmbusDenylist.Denies(88, write: true, SmbusProtocol.BlockData), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		SmbusDeviceHandle smbusDeviceHandle = new SmbusWorld().BindAt(88, new TestSmbusPolicy());
		t.Eq(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eZB(), TxResult.Ok, smbusDeviceHandle.Execute(new SmbusBatch(SmbusOp.WriteBlockData(49, new byte[32]))));
		t.Eq(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eZb(), TxResult.ShapeRefused, smbusDeviceHandle.Execute(new SmbusBatch(SmbusOp.WriteBlockData(49, new byte[33]))));
	}

	private static void SmbusBatchAndFailures(RgbTest t)
	{
		SmbusOp op = SmbusOp.WriteByteData(16, 1);
		t.Throws<ArgumentException>(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eZC(), delegate
		{
			new SmbusBatch(op, op, op, op, op);
		});
		t.Throws<ArgumentException>(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eZc(), delegate
		{
			new SmbusBatch();
		});
		t.Eq(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eZD(), 4, new SmbusBatch(op, op, op, op).Ops.Count);
		SmbusWorld smbusWorld = new SmbusWorld();
		t.Eq(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eZd(), TxResult.ProgrammingError, smbusWorld.Bus.Run(88, new SmbusOp[5] { op, op, op, op, op }, Span<byte>.Empty, null));
		t.Eq(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eZE(), 0, smbusWorld.Backend.CallCount);
		SmbusWorld a = new SmbusWorld();
		SmbusDeviceHandle smbusDeviceHandle = a.BindAt(88, new TestSmbusPolicy());
		a.Backend.OnXfer = delegate(int i)
		{
			if (i == 2)
			{
				a.Clock.Advance(160L);
			}
		};
		TxResult txResult = smbusDeviceHandle.Execute(new SmbusBatch(SmbusOp.WriteByteData(16, 1), SmbusOp.WriteByteData(17, 2), SmbusOp.WriteByteData(18, 3), SmbusOp.WriteByteData(19, 4)));
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eZe(), txResult == TxResult.Aborted && a.Backend.CallCount == 2, txResult.ToString() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eYY() + a.Backend.CallCount);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eZF(), smbusDeviceHandle.Health != DeviceHealthState.Disabled && a.Bus.HasPermit(88), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eZf(), a.Mutex.AcquireCalls == 1 && a.Mutex.ReleaseCalls == 1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		a.Backend.OnXfer = null;
		SmbusWorld ctl = new SmbusWorld();
		SmbusDeviceHandle smbusDeviceHandle2 = ctl.BindAt(88, new TestSmbusPolicy());
		ctl.Backend.OnXfer = delegate
		{
			ctl.Clock.Advance(100L);
		};
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eZG(), smbusDeviceHandle2.Execute(new SmbusBatch(SmbusOp.WriteByteData(16, 1), SmbusOp.WriteByteData(17, 2))) == TxResult.Ok && ctl.Backend.CallCount == 2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		SmbusWorld smbusWorld2 = new SmbusWorld();
		SmbusDeviceHandle smbusDeviceHandle3 = smbusWorld2.BindAt(88, new TestSmbusPolicy());
		smbusWorld2.Backend.FailAt[1] = TxResult.Busy;
		byte value;
		TxResult txResult2 = smbusDeviceHandle3.ReadByteData(16, out value);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eZg(), txResult2 == TxResult.Ok && smbusWorld2.Backend.CallCount == 2 && smbusDeviceHandle3.Health != DeviceHealthState.Disabled, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		SmbusWorld smbusWorld3 = new SmbusWorld();
		SmbusDeviceHandle smbusDeviceHandle4 = smbusWorld3.BindAt(88, new TestSmbusPolicy());
		smbusWorld3.Backend.FailAt[1] = TxResult.Busy;
		smbusWorld3.Backend.FailAt[2] = TxResult.Busy;
		TxResult txResult3 = smbusDeviceHandle4.ReadByteData(16, out value);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eZH(), txResult3 == TxResult.Busy && smbusWorld3.Backend.CallCount == 2 && smbusDeviceHandle4.Health == DeviceHealthState.Disabled, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		SmbusWorld smbusWorld4 = new SmbusWorld();
		SmbusDeviceHandle smbusDeviceHandle5 = smbusWorld4.BindAt(88, new TestSmbusPolicy());
		smbusWorld4.Backend.FailAt[1] = TxResult.Timeout;
		TxResult txResult4 = smbusDeviceHandle5.Execute(new SmbusBatch(SmbusOp.WriteByteData(16, 1), SmbusOp.WriteByteData(17, 2)));
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eZh(), txResult4 == TxResult.Timeout && smbusDeviceHandle5.Health == DeviceHealthState.Disabled && smbusWorld4.Backend.CallCount == 1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eZI(), !smbusWorld4.Bus.HasPermit(88), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eZi(), RgbSelftestRunner.Capture.Count(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eZJ()) == 1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eZj(), smbusWorld4.Mutex.AcquireCalls == smbusWorld4.Mutex.ReleaseCalls, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eZK(), !smbusWorld4.Trace.LogInsideHold(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		TxResult txResult5 = smbusDeviceHandle5.Execute(new SmbusBatch(SmbusOp.WriteByteData(16, 1)));
		TxResult txResult6 = smbusDeviceHandle5.ReadByteData(16, out value);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eZk(), txResult5 == TxResult.NotPermitted && txResult6 == TxResult.DeviceDisabled && smbusWorld4.Backend.CallCount == 1 && RgbSelftestRunner.Capture.Count(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eZJ()) == 1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		SmbusWorld smbusWorld5 = new SmbusWorld();
		SmbusDeviceHandle smbusDeviceHandle6 = smbusWorld5.BindAt(88, new TestSmbusPolicy());
		TxResult txResult7 = smbusDeviceHandle6.Execute(new SmbusBatch(SmbusOp.WriteByteData(16, 1)));
		smbusWorld5.Clock.Advance(1000L);
		smbusWorld5.Backend.FailAt[smbusWorld5.Backend.CallCount + 1] = TxResult.BusError;
		TxResult txResult8 = smbusDeviceHandle6.Execute(new SmbusBatch(SmbusOp.WriteByteData(16, 2), SmbusOp.WriteByteData(17, 3)));
		int callCount = smbusWorld5.Backend.CallCount;
		long retryAtMs;
		bool flag = smbusDeviceHandle6.TakeFrameDrop(out retryAtMs);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eZL(), txResult7 == TxResult.Ok && txResult8 == TxResult.BusError && callCount == 2 && smbusDeviceHandle6.Health == DeviceHealthState.Active && smbusWorld5.Bus.HasPermit(88) && flag && retryAtMs == smbusWorld5.Clock.NowMs + 200, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eVE() + callCount + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eZl() + smbusDeviceHandle6.Health.ToString() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eZM() + flag);
		smbusWorld5.Clock.Advance(100L);
		int callCount2 = smbusWorld5.Backend.CallCount;
		TxResult txResult9 = smbusDeviceHandle6.Execute(new SmbusBatch(SmbusOp.WriteByteData(16, 2)));
		long retryAtMs2;
		bool flag2 = smbusDeviceHandle6.TakeFrameDrop(out retryAtMs2);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eZm(), txResult9 == TxResult.RateLimited && smbusWorld5.Backend.CallCount == callCount2 && flag2 && retryAtMs2 == retryAtMs && smbusDeviceHandle6.Health == DeviceHealthState.Active, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		smbusWorld5.Clock.Advance(1000L);
		TxResult txResult10 = smbusDeviceHandle6.Execute(new SmbusBatch(SmbusOp.WriteByteData(16, 2)));
		bool flag3 = false;
		TxResult txResult11 = TxResult.Ok;
		for (int j = 2; j <= 8; j++)
		{
			smbusWorld5.Clock.Advance(5001L);
			smbusWorld5.Backend.FailAt[smbusWorld5.Backend.CallCount + 1] = ((j % 2 == 0) ? TxResult.Nack : TxResult.Timeout);
			txResult11 = smbusDeviceHandle6.Execute(new SmbusBatch(SmbusOp.WriteByteData(16, (byte)j)));
			if (j == 7)
			{
				flag3 = smbusDeviceHandle6.Health == DeviceHealthState.Active;
			}
		}
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eZN(), txResult10 == TxResult.Ok && flag3 && txResult11 != 0 && smbusDeviceHandle6.Health == DeviceHealthState.Disabled && !smbusWorld5.Bus.HasPermit(88) && RgbSelftestRunner.Capture.Count(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eZJ()) == 1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		SmbusWorld smbusWorld6 = new SmbusWorld();
		SmbusDeviceHandle smbusDeviceHandle7 = smbusWorld6.BindAt(88, new TestSmbusPolicy());
		smbusDeviceHandle7.Execute(new SmbusBatch(SmbusOp.WriteByteData(16, 1)));
		for (int k = 0; k < 5; k++)
		{
			smbusWorld6.Clock.Advance(61000L);
			smbusWorld6.Backend.FailAt[smbusWorld6.Backend.CallCount + 1] = TxResult.BusError;
			smbusDeviceHandle7.Execute(new SmbusBatch(SmbusOp.WriteByteData(16, (byte)k)));
		}
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eZn(), smbusDeviceHandle7.Health == DeviceHealthState.Active, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		SmbusWorld smbusWorld7 = new SmbusWorld();
		SmbusDeviceHandle[] array = new SmbusDeviceHandle[3]
		{
			smbusWorld7.BindAt(88, new TestSmbusPolicy()),
			smbusWorld7.BindAt(89, new TestSmbusPolicy()),
			smbusWorld7.BindAt(90, new TestSmbusPolicy())
		};
		bool flag4 = false;
		for (int l = 0; l < 3; l++)
		{
			smbusWorld7.Backend.FailAt[smbusWorld7.Backend.CallCount + 1] = TxResult.BusError;
			array[l].ReadByteData(16, out value);
			if (l == 1)
			{
				flag4 = smbusWorld7.Bus.Closed;
			}
		}
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eZO(), smbusWorld7.Bus.Closed && !flag4 && smbusWorld7.Bus.Health.Disabled == 3, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		smbusWorld7.Backend.AddDevice(91);
		int callCount3 = smbusWorld7.Backend.CallCount;
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eZo(), smbusWorld7.Bus.Probe.ReadByteData(91, 67, out value) == TxResult.TransportClosed && smbusWorld7.Backend.CallCount == callCount3, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		SmbusWorld smbusWorld8 = new SmbusWorld();
		SmbusDeviceHandle smbusDeviceHandle8 = smbusWorld8.BindAt(88, new TestSmbusPolicy());
		smbusWorld8.Backend.FailAt[1] = TxResult.ProgrammingError;
		TxResult txResult12 = smbusDeviceHandle8.ReadByteData(16, out value);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eZP(), txResult12 == TxResult.ProgrammingError && smbusWorld8.Bus.Closed, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		SmbusWorld smbusWorld9 = new SmbusWorld();
		SmbusDeviceHandle smbusDeviceHandle9 = smbusWorld9.BindAt(88, new TestSmbusPolicy());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eZp(), smbusDeviceHandle9.Execute(new SmbusBatch(SmbusOp.WriteByteData(130, 1))) == TxResult.SaveRefused && smbusWorld9.Backend.CallCount == 0 && smbusWorld9.Mutex.AcquireCalls == 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eZQ(), smbusDeviceHandle9.Execute(new SmbusBatch(SmbusOp.WriteByteData(254, 1))) == TxResult.NotPermitted && smbusWorld9.Backend.CallCount == 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eZq(), smbusDeviceHandle9.Execute(new SmbusBatch(SmbusOp.WriteByteData(129, 1))) == TxResult.Ok && smbusWorld9.Backend.CallCount == 1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eZR(), smbusDeviceHandle9.Health == DeviceHealthState.Active, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
	}

	private static void SmbusBindAndHold(RgbTest t)
	{
		SmbusWorld w = new SmbusWorld();
		w.Backend.AddDevice(88);
		w.Bus.BeginDetectionPass();
		t.Throws<InvalidOperationException>(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eZr(), delegate
		{
			w.Bus.Bind(88, new TestSmbusPolicy(), RamCaps, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eZT());
		});
		w.Bus.Probe.ReadByteData(88, 67, out var value);
		t.Throws<InvalidOperationException>(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eZS(), delegate
		{
			w.Bus.Bind(88, new TestSmbusPolicy(), RamCaps, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eZT());
		});
		w.Bus.Probe.ReadByteData(88, 68, out value);
		w.Bus.BeginDetectionPass();
		t.Throws<InvalidOperationException>(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eZs(), delegate
		{
			w.Bus.Bind(88, new TestSmbusPolicy(), RamCaps, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eZT());
		});
		w.Bus.Probe.ReadByteData(88, 67, out value);
		w.Bus.Probe.ReadByteData(88, 68, out value);
		SmbusDeviceHandle h = null;
		try
		{
			h = w.Bus.Bind(88, new TestSmbusPolicy(), RamCaps, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eZT());
		}
		catch
		{
		}
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eZt(), h != null && w.Bus.HasPermit(88), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Throws<InvalidOperationException>(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eZU(), delegate
		{
			w.Bus.Bind(80, new TestSmbusPolicy(), RamCaps, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ua());
		});
		TxResult txResult = w.Bus.Probe.ReadByteData(90, 67, out value);
		TxResult txResult2 = w.Bus.Probe.ReadByteData(90, 67, out value);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eZu(), txResult == TxResult.Nack && txResult2 == TxResult.Nack, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Throws<InvalidOperationException>(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eZV(), delegate
		{
			w.Bus.Bind(90, new TestSmbusPolicy(), RamCaps, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ua());
		});
		if (h != null)
		{
			h.Promote(new TestSmbusPolicy());
			t.Throws<InvalidOperationException>(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eZv(), delegate
			{
				h.Promote(new TestSmbusPolicy());
			});
		}
		SmbusWorld smbusWorld = new SmbusWorld(piix4: false, RgbPolicy.HoldGame);
		smbusWorld.Backend.AddDevice(88);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eZW(), smbusWorld.Bus.Probe.ReadByteData(88, 67, out value) != TxResult.Held && smbusWorld.Mutex.AcquireCalls > 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		SmbusWorld smbusWorld2 = new SmbusWorld(piix4: false, RgbPolicy.HoldNoLease);
		SmbusDeviceHandle smbusDeviceHandle = smbusWorld2.BindAt(88, new TestSmbusPolicy());
		SmbusBatch batch = new SmbusBatch(SmbusOp.WriteByteData(16, 1));
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eZw(), smbusDeviceHandle.Execute(batch) == TxResult.Held && smbusWorld2.Backend.CallCount == 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eZX(), smbusDeviceHandle.BeginBurst(1L) && smbusDeviceHandle.Execute(batch) == TxResult.Ok && smbusWorld2.Backend.CallCount == 1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		smbusDeviceHandle.EndBurst();
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eZx(), !smbusDeviceHandle.BeginBurst(1L) && smbusDeviceHandle.Execute(batch) == TxResult.Held && smbusWorld2.Backend.CallCount == 1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		smbusDeviceHandle.EndBurst();
		smbusWorld2.Clock.Advance(1000L);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eZY(), smbusDeviceHandle.BeginBurst(2L) && smbusDeviceHandle.Execute(batch) == TxResult.Ok, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		smbusDeviceHandle.EndBurst();
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eZy(), smbusDeviceHandle.Execute(batch) == TxResult.Held, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		SmbusWorld smbusWorld3 = new SmbusWorld();
		SmbusDeviceHandle smbusDeviceHandle2 = smbusWorld3.BindAt(88, new TestSmbusPolicy());
		bool flag = true;
		for (int i = 0; i < 4; i++)
		{
			flag &= smbusDeviceHandle2.Execute(batch) == TxResult.Ok;
		}
		TxResult txResult3 = smbusDeviceHandle2.Execute(batch);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eZZ(), flag && txResult3 == TxResult.RateLimited && smbusWorld3.Backend.CallCount == 4 && smbusDeviceHandle2.Health == DeviceHealthState.Active && smbusDeviceHandle2.FramesDropped == 1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		smbusWorld3.Clock.Advance(1000L);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eZz(), smbusDeviceHandle2.Execute(batch) == TxResult.Ok && smbusWorld3.Backend.CallCount == 5, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		SmbusWorld smbusWorld4 = new SmbusWorld(piix4: false, RgbPolicy.HoldNoLease);
		SmbusDeviceHandle smbusDeviceHandle3 = smbusWorld4.BindAt(88, new TestSmbusPolicy());
		bool flag2 = smbusDeviceHandle3.BeginBurst(1L) && smbusDeviceHandle3.Execute(batch) == TxResult.Ok;
		smbusDeviceHandle3.EndBurst();
		smbusWorld4.Clock.Advance(500L);
		TxResult txResult4 = (smbusDeviceHandle3.BeginBurst(2L) ? smbusDeviceHandle3.Execute(batch) : TxResult.Held);
		smbusDeviceHandle3.EndBurst();
		smbusWorld4.Clock.Advance(500L);
		bool flag3 = smbusDeviceHandle3.BeginBurst(3L) && smbusDeviceHandle3.Execute(batch) == TxResult.Ok;
		smbusDeviceHandle3.EndBurst();
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ezA(), flag2 && txResult4 == TxResult.RateLimited && flag3 && smbusWorld4.Backend.CallCount == 2 && smbusDeviceHandle3.Health == DeviceHealthState.Active, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		SmbusWorld smbusWorld5 = new SmbusWorld();
		SmbusDeviceHandle smbusDeviceHandle4 = smbusWorld5.BindAt(88, new TestSmbusPolicy());
		for (int j = 0; j < 4; j++)
		{
			smbusDeviceHandle4.Execute(batch);
		}
		smbusWorld5.Hold.SetPolicy(RgbPolicy.HoldGame);
		bool flag4 = smbusDeviceHandle4.BeginBurst(9L) && smbusDeviceHandle4.Execute(batch) == TxResult.Ok;
		smbusDeviceHandle4.EndBurst();
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eza(), flag4 && smbusWorld5.Backend.CallCount == 5, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		SmbusWorld smbusWorld6 = new SmbusWorld();
		SmbusDeviceHandle smbusDeviceHandle5 = smbusWorld6.BindAt(88, new TestSmbusPolicy());
		for (int k = 0; k < 100; k++)
		{
			smbusDeviceHandle5.Execute(batch);
		}
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ezB(), smbusWorld6.Backend.CallCount == 4 && smbusDeviceHandle5.Health != DeviceHealthState.Disabled, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
	}

	private static void GpuDenyAndAllowlist(RgbTest t)
	{
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ezb(), !GpuDenylist.Denies(40), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ezC(), !GpuDenylist.Denies(50) && !GpuDenylist.Denies(72), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ezc(), GpuDenylist.Denies(80) && GpuDenylist.Denies(54) && GpuDenylist.Denies(26) && GpuDenylist.Denies(85), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ezD(), GpuDenylist.Denies(208) && GpuDenylist.Denies(128), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		GpuWorld gpuWorld = new GpuWorld(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ezd());
		GpuQuad.TryParse(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ezd(), out var q9);
		GpuAllowRow row = new GpuAllowRow(q9, GpuBusType.Nv, 80, RgbFamily.GigabyteGpu, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ec(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qq(), 8, 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eci());
		TxResult txResult = gpuWorld.G.Run(gpuWorld.FakeEndpoint(row, identity: false), GpuOp.RawWrite(Frame(8, 64)), pair: false, default(GpuOp), Span<byte>.Empty, save: false);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ezE(), txResult == TxResult.Denied && gpuWorld.Backend.CallCount == 0 && gpuWorld.Backend.DeniedCount == 0, txResult.ToString());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eze(), !GpuAllowlist.IsEnabled(q9, GpuBusType.Nv, 80), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		GpuWorld o = new GpuWorld(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aPx());
		GpuAllowRow fake67 = new GpuAllowRow(o.Info.Quad, GpuBusType.Nv, 103, RgbFamily.AsusEneGpu, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ea(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), 0, 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eci());
		t.Throws<InvalidOperationException>(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ezF(), delegate
		{
			o.G.ForCandidate(fake67);
		});
		TxResult txResult2 = o.G.Run(o.FakeEndpoint(fake67, identity: true), GpuOp.ReadByte(), pair: false, default(GpuOp), new byte[1], save: false);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ezf(), txResult2 == TxResult.NotPermitted && o.Backend.CallCount == 0, txResult2.ToString());
		GpuWorld other = new GpuWorld(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ezG());
		t.Throws<InvalidOperationException>(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ezg(), delegate
		{
			other.G.ForCandidate(o.Row(117));
		});
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ezH(), !Enum.GetNames<GpuOpKind>().Any((string n) => n.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gft(), StringComparison.Ordinal)), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		GpuIdentityChannel gpuIdentityChannel = o.G.ForCandidate(o.Row(117));
		string row2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ezh();
		GpuOp op = GpuOp.RawWrite(new byte[65]);
		t.Check(row2, gpuIdentityChannel.Execute(in op) == TxResult.ShapeRefused && o.Backend.CallCount == 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		string row3 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ezI();
		op = GpuOp.RawRead(33);
		t.Check(row3, gpuIdentityChannel.Execute(in op, new byte[33]) == TxResult.ShapeRefused && o.Backend.CallCount == 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ezi(), GpuQuad.TryParse(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ezJ(), out var q405a) && !GpuAllowlist.IsEnabled(q405a, GpuBusType.Nv, 50) && GpuAllowlist.Disabled.Any(((GpuQuad Quad, GpuBusType Bus, byte Addr7, string Reason) d) => d.Quad == q405a && d.Addr7 == 50), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ezj(), GpuAllowlist.IsEnabled(q405a, GpuBusType.Nv, 98), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ezK(), GpuQuad.TryParse(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ezk(), out var q8) && !GpuAllowlist.IsEnabled(q8, GpuBusType.Nv, 8) && GpuAllowlist.Disabled.Any(((GpuQuad Quad, GpuBusType Bus, byte Addr7, string Reason) d) => d.Quad == q8 && d.Addr7 == 8), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
	}

	private static GpuI2cTarget BindBlackwell(GpuWorld w)
	{
		w.Backend.SetRawReply(w.Info.Key, 117, new byte[4] { 1, 1, 1, 0 });
		GpuIdentityChannel gpuIdentityChannel = w.G.ForCandidate(w.Row(117));
		byte[] array = new byte[4];
		GpuOp first = GpuOp.RawWrite(Frame(64, 16, 1));
		GpuOp second = GpuOp.RawRead(4);
		gpuIdentityChannel.ExecutePair(in first, in second, array);
		return w.G.Bind(gpuIdentityChannel, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eq() + w.Info.Quad.ToString().ToLowerInvariant() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ezL(), GpuCaps);
	}

	private static GpuI2cTarget BindRegisterFamily(GpuWorld w, byte addr, params byte[] identityRegs)
	{
		byte[] array = w.Backend.SetRegisters(w.Info.Key, addr);
		array[32] = 21;
		array[33] = 137;
		for (int i = 0; i < 16; i++)
		{
			array[160 + i] = (byte)i;
		}
		GpuIdentityChannel gpuIdentityChannel = w.G.ForCandidate(w.Row(addr));
		byte[] array2 = new byte[1];
		foreach (byte b in identityRegs)
		{
			if (b == byte.MaxValue)
			{
				GpuOp op = GpuOp.ReadByte();
				gpuIdentityChannel.Execute(in op, array2);
			}
			else
			{
				GpuOp op = GpuOp.ReadByteData(b);
				gpuIdentityChannel.Execute(in op, array2);
			}
		}
		return w.G.Bind(gpuIdentityChannel, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ezl() + addr.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ER()), GpuCaps);
	}

	private static GpuI2cTarget BindGigabyteFrame(GpuWorld w, byte addr, int len)
	{
		w.Backend.SetRawReply(w.Info.Key, addr, new byte[4] { 171, 16, 82, 7 });
		GpuIdentityChannel gpuIdentityChannel = w.G.ForCandidate(w.Row(addr));
		GpuOp first = GpuOp.RawWrite(Frame(len, 171));
		GpuOp second = GpuOp.RawRead(4);
		gpuIdentityChannel.ExecutePair(in first, in second, new byte[4]);
		return w.G.Bind(gpuIdentityChannel, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ezM() + addr.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ER()), GpuCaps);
	}

	private static void GpuSaves(RgbTest t)
	{
		GpuWorld gpuWorld = new GpuWorld(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aPx());
		GpuI2cTarget gpuI2cTarget = BindBlackwell(gpuWorld);
		t.Eq(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ezm(), DeviceHealthState.Identified, gpuI2cTarget.Health);
		int callCount = gpuWorld.Backend.CallCount;
		GpuOp op = GpuOp.RawWrite(Frame(64, 19, 1));
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ezN(), gpuI2cTarget.Execute(in op) == TxResult.SaveRefused && gpuWorld.Backend.CallCount == callCount, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		UserSaveToken token = new UserSaveToken(gpuI2cTarget.DeviceId);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ezn(), gpuI2cTarget.SaveWrite(token, in op) == TxResult.Ok && gpuWorld.Backend.CallCount == callCount + 1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		gpuWorld.Clock.Advance(5000L);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ezO(), gpuI2cTarget.SaveWrite(token, in op) == TxResult.RateLimited && gpuWorld.Backend.CallCount == callCount + 1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		gpuWorld.Clock.Advance(56001L);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ezo(), gpuI2cTarget.SaveWrite(token, in op) == TxResult.Ok && gpuWorld.Backend.CallCount == callCount + 2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ezP(), gpuI2cTarget.SaveWrite(new UserSaveToken(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cO()), in op) == TxResult.NotPermitted, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		string row = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ezp();
		GpuOp op2 = GpuOp.RawWrite(Frame(64, 18, 1));
		t.Check(row, gpuI2cTarget.Execute(in op2) == TxResult.Ok, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		GpuWorld gpuWorld2 = new GpuWorld(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ezQ());
		GpuI2cTarget gpuI2cTarget2 = BindRegisterFamily(gpuWorld2, 104, 34);
		int callCount2 = gpuWorld2.Backend.CallCount;
		string row2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ezq();
		op2 = GpuOp.WriteByteData(63, 0);
		t.Check(row2, gpuI2cTarget2.Execute(in op2) == TxResult.SaveRefused && gpuWorld2.Backend.CallCount == callCount2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		string row3 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ezR();
		UserSaveToken token2 = new UserSaveToken(gpuI2cTarget2.DeviceId);
		op2 = GpuOp.WriteByteData(34, 19);
		t.Check(row3, gpuI2cTarget2.SaveWrite(token2, in op2) == TxResult.NotPermitted, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		string row4 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ezr();
		op2 = GpuOp.WriteByteData(34, 19);
		t.Check(row4, gpuI2cTarget2.Execute(in op2) == TxResult.Ok, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		GpuI2cTarget gpuI2cTarget3 = BindRegisterFamily(new GpuWorld(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ezS()), 104, 34);
		string row5 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ezs();
		op2 = GpuOp.WriteByteData(63, 1);
		t.Check(row5, gpuI2cTarget3.Execute(in op2) == TxResult.SaveRefused, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		GpuI2cTarget gpuI2cTarget4 = BindRegisterFamily(new GpuWorld(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ewC()), 41, 32, 33);
		string row6 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ezT();
		op2 = GpuOp.WriteByteData(14, 1);
		t.Check(row6, gpuI2cTarget4.Execute(in op2) == TxResult.SaveRefused, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		string row7 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ezt();
		op2 = GpuOp.WriteByteData(4, byte.MaxValue);
		t.Check(row7, gpuI2cTarget4.Execute(in op2) == TxResult.Ok, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		GpuI2cTarget gpuI2cTarget5 = BindGigabyteFrame(new GpuWorld(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ezG()), 113, 8);
		string row8 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ezU();
		op2 = GpuOp.RawWrite(Frame(8, 170));
		t.Check(row8, gpuI2cTarget5.Execute(in op2) == TxResult.SaveRefused, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		string row9 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ezu();
		op2 = GpuOp.RawWrite(Frame(8, 64));
		t.Check(row9, gpuI2cTarget5.Execute(in op2) == TxResult.Ok, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		GpuI2cTarget gpuI2cTarget6 = BindGigabyteFrame(new GpuWorld(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ezV()), 71, 4);
		string row10 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ezv();
		op2 = GpuOp.RawWrite(Frame(4, 170));
		t.Check(row10, gpuI2cTarget6.Execute(in op2) == TxResult.SaveRefused, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		GpuWorld gpuWorld3 = new GpuWorld(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ezW());
		GpuI2cTarget gpuI2cTarget7 = BindRegisterFamily(gpuWorld3, 103, 255, 160, 161, 162, 163, 164, 165, 166, 167, 168, 169, 170, 171, 172, 173, 174, 175);
		int callCount3 = gpuWorld3.Backend.CallCount;
		string row11 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ezw();
		op2 = GpuOp.WriteWordData(0, 41088);
		GpuOp second = GpuOp.WriteByteData(1, 170);
		t.Check(row11, gpuI2cTarget7.ExecutePair(in op2, in second) == TxResult.SaveRefused && gpuWorld3.Backend.CallCount == callCount3, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		string row12 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ezX();
		op2 = GpuOp.WriteWordData(0, 41088);
		second = GpuOp.WriteByteData(1, 1);
		t.Check(row12, gpuI2cTarget7.ExecutePair(in op2, in second) == TxResult.Ok && gpuWorld3.Backend.CallCount == callCount3 + 2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		string row13 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ezx();
		op2 = GpuOp.WriteWordData(0, 40576);
		second = GpuOp.WriteSmbusBlock(3, new byte[3] { 1, 2, 3 });
		t.Check(row13, gpuI2cTarget7.ExecutePair(in op2, in second) == TxResult.SaveRefused, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		string row14 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ezY();
		op2 = GpuOp.WriteWordData(0, 129);
		second = GpuOp.WriteSmbusBlock(3, new byte[3] { 1, 2, 3 });
		t.Check(row14, gpuI2cTarget7.ExecutePair(in op2, in second) == TxResult.Ok, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		string row15 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ezy();
		op2 = GpuOp.WriteWordData(0, 63872);
		second = GpuOp.WriteByteData(1, 16);
		t.Check(row15, gpuI2cTarget7.ExecutePair(in op2, in second) == TxResult.NotPermitted, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
	}

	private static void GpuShapes(RgbTest t)
	{
		GpuWorld gpuWorld = new GpuWorld(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ezQ());
		GpuI2cTarget gpuI2cTarget = BindRegisterFamily(gpuWorld, 104, 34);
		string row = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ezZ();
		GpuOp op = GpuOp.RawWrite(new byte[64]);
		t.Check(row, gpuI2cTarget.Execute(in op) == TxResult.ShapeRefused, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		string row2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ezz();
		op = GpuOp.WriteI2cBlock(39, new byte[3] { 0, 128, 255 });
		t.Check(row2, gpuI2cTarget.Execute(in op) == TxResult.Ok, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		string row3 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FAA();
		op = GpuOp.WriteI2cBlock(39, new byte[4]);
		t.Check(row3, gpuI2cTarget.Execute(in op) == TxResult.ShapeRefused, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		List<(GpuBusKey Key, byte Addr, GpuOpKind Kind, byte Reg, byte[] Data, int ReadLen)> calls = gpuWorld.Backend.Calls;
		(GpuBusKey, byte, GpuOpKind, byte, byte[], int) tuple = calls[calls.Count - 1];
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FAa(), tuple.Item3 == GpuOpKind.WriteI2cBlock && tuple.Item4 == 39 && RgbTest.ToHex(tuple.Item5) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FAB(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		GpuI2cTarget gpuI2cTarget2 = BindBlackwell(new GpuWorld(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aPx()));
		string row4 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FAb();
		op = GpuOp.WriteByteData(18, 1);
		t.Check(row4, gpuI2cTarget2.Execute(in op) == TxResult.ShapeRefused, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		GpuI2cTarget gpuI2cTarget3 = BindGigabyteFrame(new GpuWorld(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ezG()), 113, 8);
		string row5 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FAC();
		op = GpuOp.RawWrite(Frame(4, 64));
		t.Check(row5, gpuI2cTarget3.Execute(in op) == TxResult.ShapeRefused, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		GpuWorld gpuWorld2 = new GpuWorld(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ezV());
		gpuWorld2.Backend.SetRawReply(gpuWorld2.Info.Key, 71, new byte[4] { 171, 16, 0, 0 });
		GpuIdentityChannel gpuIdentityChannel = gpuWorld2.G.ForCandidate(gpuWorld2.Row(71));
		string row6 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FAc();
		op = GpuOp.RawWrite(new byte[1] { 171 });
		t.Check(row6, gpuIdentityChannel.Execute(in op) == TxResult.ShapeRefused && gpuWorld2.Backend.CallCount == 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		string row7 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FAD();
		op = GpuOp.RawWrite(Frame(4, 171));
		GpuOp second = GpuOp.RawRead(4);
		t.Check(row7, gpuIdentityChannel.ExecutePair(in op, in second, new byte[4]) == TxResult.Ok && gpuWorld2.Backend.CallCount == 2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		string row8 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FAd();
		op = GpuOp.RawWrite(Frame(4, 64));
		t.Check(row8, gpuIdentityChannel.Execute(in op) == TxResult.NotPermitted, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		GpuI2cTarget gpuI2cTarget4 = BindRegisterFamily(new GpuWorld(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ezW()), 103, 255, 160, 161, 162, 163, 164, 165, 166, 167, 168, 169, 170, 171, 172, 173, 174, 175);
		string row9 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FAE();
		op = GpuOp.WriteWordData(0, 129);
		second = GpuOp.WriteSmbusBlock(3, new byte[4]);
		t.Check(row9, gpuI2cTarget4.ExecutePair(in op, in second) == TxResult.ShapeRefused, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
	}

	private static void GpuIsolationAndEne(RgbTest t)
	{
		GpuWorld w = new GpuWorld(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FAe());
		w.Backend.SetRawReply(w.Info.Key, 113, new byte[4] { 171, 16, 82, 7 });
		GpuIdentityChannel x = w.G.ForCandidate(w.Row(117));
		w.Backend.StatusNext[(w.Info.Key, 117)] = new Queue<int>(new int[1] { -1 });
		GpuIdentityChannel gpuIdentityChannel = x;
		GpuOp first = GpuOp.RawWrite(Frame(64, 16, 1));
		GpuOp second = GpuOp.RawRead(4);
		TxResult txResult = gpuIdentityChannel.ExecutePair(in first, in second, new byte[4]);
		int num = w.Backend.CallsTo(117);
		GpuIdentityChannel gpuIdentityChannel2 = x;
		first = GpuOp.RawRead(4);
		TxResult txResult2 = gpuIdentityChannel2.Execute(in first, new byte[4]);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FAF(), txResult == TxResult.BusError && x.State == DeviceHealthState.Rejected && num == 1 && txResult2 == TxResult.DeviceDisabled && w.Backend.CallsTo(117) == 1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Eq(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FAf(), 1, RgbSelftestRunner.Capture.Count(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FAG()));
		t.Throws<InvalidOperationException>(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FAg(), delegate
		{
			w.G.Bind(x, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ua(), GpuCaps);
		});
		GpuIdentityChannel y = w.G.ForCandidate(w.Row(113));
		GpuIdentityChannel gpuIdentityChannel3 = y;
		first = GpuOp.RawWrite(Frame(8, 171));
		second = GpuOp.RawRead(4);
		TxResult txResult3 = gpuIdentityChannel3.ExecutePair(in first, in second, new byte[4]);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FAH(), txResult3 == TxResult.Ok && y.HasEvidence, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		GpuI2cTarget gpuI2cTarget = w.G.Bind(y, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FAh(), GpuCaps);
		w.Backend.StatusNext[(w.Info.Key, 113)] = new Queue<int>(new int[1] { -5 });
		int num2 = w.Backend.CallsTo(113);
		first = GpuOp.RawWrite(Frame(8, 64));
		TxResult txResult4 = gpuI2cTarget.Execute(in first);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FAI(), txResult4 == TxResult.BusError && gpuI2cTarget.Health == DeviceHealthState.Disabled && w.Backend.CallsTo(113) == num2 + 1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		string row = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FAi();
		first = GpuOp.RawWrite(Frame(8, 64));
		t.Check(row, gpuI2cTarget.Execute(in first) == TxResult.DeviceDisabled && w.Backend.CallsTo(113) == num2 + 1 && RgbSelftestRunner.Capture.Count(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FAJ()) == 1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Throws<InvalidOperationException>(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FAj(), delegate
		{
			w.G.Bind(y, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BFm(), GpuCaps);
		});
		GpuWorld gpuWorld = new GpuWorld(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FAe());
		gpuWorld.Backend.SetRawReply(gpuWorld.Info.Key, 113, new byte[4] { 171, 16, 82, 7 });
		GpuIdentityChannel gpuIdentityChannel4 = gpuWorld.G.ForCandidate(gpuWorld.Row(113));
		first = GpuOp.RawWrite(Frame(8, 171));
		second = GpuOp.RawRead(4);
		gpuIdentityChannel4.ExecutePair(in first, in second, new byte[4]);
		GpuI2cTarget gpuI2cTarget2 = gpuWorld.G.Bind(gpuIdentityChannel4, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FAK(), GpuCaps);
		int num3 = RgbSelftestRunner.Capture.Count(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eu());
		first = GpuOp.RawWrite(Frame(8, 64));
		TxResult txResult5 = gpuI2cTarget2.Execute(in first);
		gpuWorld.Clock.Advance(1000L);
		gpuWorld.Backend.StatusNext[(gpuWorld.Info.Key, 113)] = new Queue<int>(new int[1] { -5 });
		first = GpuOp.RawWrite(Frame(8, 65));
		TxResult txResult6 = gpuI2cTarget2.Execute(in first);
		long retryAtMs;
		bool flag = ((IRgbFrameDropSource)gpuI2cTarget2).TakeFrameDrop(out retryAtMs);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FAk(), txResult5 == TxResult.Ok && txResult6 == TxResult.BusError && gpuI2cTarget2.Health == DeviceHealthState.Active && flag && retryAtMs == gpuWorld.Clock.NowMs + 200, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FAL() + gpuI2cTarget2.Health);
		gpuWorld.Clock.Advance(100L);
		int num4 = gpuWorld.Backend.CallsTo(113);
		first = GpuOp.RawWrite(Frame(8, 66));
		TxResult txResult7 = gpuI2cTarget2.Execute(in first);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FAl(), txResult7 == TxResult.RateLimited && gpuWorld.Backend.CallsTo(113) == num4 && ((IRgbFrameDropSource)gpuI2cTarget2).TakeFrameDrop(out long retryAtMs2) && retryAtMs2 == retryAtMs, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		bool flag2 = false;
		for (int i = 2; i <= 8; i++)
		{
			gpuWorld.Clock.Advance(5001L);
			gpuWorld.Backend.StatusNext[(gpuWorld.Info.Key, 113)] = new Queue<int>(new int[1] { -5 });
			first = GpuOp.RawWrite(Frame(8, (byte)(64 + i)));
			gpuI2cTarget2.Execute(in first);
			if (i == 7)
			{
				flag2 = gpuI2cTarget2.Health == DeviceHealthState.Active;
			}
		}
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FAM(), flag2 && gpuI2cTarget2.Health == DeviceHealthState.Disabled && RgbSelftestRunner.Capture.Count(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FAm()) == 1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Eq(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FAN(), num3 + 1, RgbSelftestRunner.Capture.Count(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eu()));
		GpuWorld gpuWorld2 = new GpuWorld(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ezW());
		byte[] array = gpuWorld2.Backend.SetRegisters(gpuWorld2.Info.Key, 103);
		for (int j = 0; j < 16; j++)
		{
			array[160 + j] = (byte)j;
		}
		GpuIdentityChannel gpuIdentityChannel5 = gpuWorld2.G.ForCandidate(gpuWorld2.Row(103));
		byte[] array2 = new byte[1];
		first = GpuOp.ReadByte();
		bool flag3 = gpuIdentityChannel5.Execute(in first, array2) == TxResult.Ok;
		for (int k = 0; k < 16; k++)
		{
			bool num5 = flag3;
			first = GpuOp.ReadByteData((byte)(160 + k));
			flag3 = num5 & (gpuIdentityChannel5.Execute(in first, array2) == TxResult.Ok && array2[0] == k);
		}
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FAn(), flag3 && gpuWorld2.Backend.CallCount == 17 && gpuWorld2.Backend.Calls.All(((GpuBusKey Key, byte Addr, GpuOpKind Kind, byte Reg, byte[] Data, int ReadLen) c) => (uint)c.Kind <= 1u), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		string row2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FAO();
		first = GpuOp.WriteWordData(0, 8320);
		int ok;
		if (gpuIdentityChannel5.Execute(in first) == TxResult.NotPermitted)
		{
			second = GpuOp.WriteWordData(0, 8320);
			GpuOp second2 = GpuOp.ReadByteData(129);
			if (gpuIdentityChannel5.ExecutePair(in second, in second2, array2) == TxResult.NotPermitted)
			{
				ok = ((gpuWorld2.Backend.CallCount == 17) ? 1 : 0);
				goto IL_0860;
			}
		}
		ok = 0;
		goto IL_0860;
		IL_0915:
		object row3;
		int ok2;
		t.Check((string)row3, (byte)ok2 != 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		string row4 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FAQ();
		first = GpuOp.WriteWordData(0, 8320);
		GpuI2cTarget gpuI2cTarget3;
		t.Check(row4, gpuI2cTarget3.Execute(in first) == TxResult.NotPermitted, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		string row5 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FAq();
		first = GpuOp.WriteWordData(0, 8320);
		second = GpuOp.ReadByteData(129);
		int callCount;
		t.Check(row5, gpuI2cTarget3.ExecutePair(in first, in second, array2) == TxResult.Ok && gpuWorld2.Backend.CallCount == callCount + 2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		List<(GpuBusKey Key, byte Addr, GpuOpKind Kind, byte Reg, byte[] Data, int ReadLen)> calls = gpuWorld2.Backend.Calls;
		(GpuBusKey, byte, GpuOpKind, byte, byte[], int) tuple = calls[calls.Count - 2];
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FAR(), tuple.Item3 == GpuOpKind.WriteWordData && tuple.Item4 == 0 && RgbTest.ToHex(tuple.Item5) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eYi(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		GpuWorld gpuWorld3 = new GpuWorld(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ezW());
		byte[] array3 = gpuWorld3.Backend.SetRegisters(gpuWorld3.Info.Key, 103);
		for (int l = 0; l < 16; l++)
		{
			array3[160 + l] = (byte)l;
		}
		gpuWorld3.Backend.StatusNext[(gpuWorld3.Info.Key, 103)] = new Queue<int>(new int[1] { -1 });
		GpuIdentityChannel gpuIdentityChannel6 = gpuWorld3.G.ForCandidate(gpuWorld3.Row(103));
		first = GpuOp.ReadByte();
		TxResult txResult8 = gpuIdentityChannel6.Execute(in first, array2);
		first = GpuOp.ReadByteData(0);
		TxResult txResult9 = gpuIdentityChannel6.Execute(in first, array2);
		bool flag4 = true;
		for (int m = 0; m < 16; m++)
		{
			bool num6 = flag4;
			first = GpuOp.ReadByteData((byte)(160 + m));
			flag4 = num6 & (gpuIdentityChannel6.Execute(in first, array2) == TxResult.Ok);
		}
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FAr(), txResult8 == TxResult.BusError && txResult9 == TxResult.Ok && flag4 && gpuWorld3.Backend.CallCount == 18 && gpuIdentityChannel6.State == DeviceHealthState.Unknown && gpuIdentityChannel6.HasEvidence, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		string row6 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FAS();
		first = GpuOp.ReadByteData(0);
		int ok3;
		if (gpuIdentityChannel6.Execute(in first, array2) == TxResult.NotPermitted)
		{
			second = GpuOp.ReadByte();
			ok3 = ((gpuIdentityChannel6.Execute(in second, array2) == TxResult.NotPermitted) ? 1 : 0);
		}
		else
		{
			ok3 = 0;
		}
		t.Check(row6, (byte)ok3 != 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		GpuWorld gpuWorld4 = new GpuWorld(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ezW());
		gpuWorld4.Backend.StatusNext[(gpuWorld4.Info.Key, 103)] = new Queue<int>(new int[2] { -1, -1 });
		GpuIdentityChannel gpuIdentityChannel7 = gpuWorld4.G.ForCandidate(gpuWorld4.Row(103));
		first = GpuOp.ReadByte();
		gpuIdentityChannel7.Execute(in first, array2);
		first = GpuOp.ReadByteData(0);
		gpuIdentityChannel7.Execute(in first, array2);
		string row7 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FAs();
		int ok4;
		if (gpuIdentityChannel7.State == DeviceHealthState.Rejected && gpuWorld4.Backend.CallCount == 2)
		{
			first = GpuOp.ReadByteData(160);
			if (gpuIdentityChannel7.Execute(in first, array2) == TxResult.DeviceDisabled)
			{
				ok4 = ((gpuWorld4.Backend.CallCount == 2) ? 1 : 0);
				goto IL_0c6c;
			}
		}
		ok4 = 0;
		goto IL_0c6c;
		IL_0c6c:
		t.Check(row7, (byte)ok4 != 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		GpuWorld nb = new GpuWorld(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aPx());
		GpuIdentityChannel nch = nb.G.ForCandidate(nb.Row(117));
		t.Throws<InvalidOperationException>(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FAT(), delegate
		{
			nb.G.Bind(nch, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ua(), GpuCaps);
		});
		return;
		IL_0860:
		t.Check(row2, (byte)ok != 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		string row8 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FAo();
		first = GpuOp.ReadByteData(0);
		t.Check(row8, gpuIdentityChannel5.Execute(in first, array2) == TxResult.NotPermitted, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		gpuI2cTarget3 = gpuWorld2.G.Bind(gpuIdentityChannel5, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FAP(), GpuCaps);
		callCount = gpuWorld2.Backend.CallCount;
		row3 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FAp();
		first = GpuOp.WriteByteData(1, 1);
		if (gpuI2cTarget3.Execute(in first) == TxResult.NotPermitted)
		{
			second = GpuOp.ReadByteData(129);
			if (gpuI2cTarget3.Execute(in second, array2) == TxResult.NotPermitted)
			{
				ok2 = ((gpuWorld2.Backend.CallCount == callCount) ? 1 : 0);
				goto IL_0915;
			}
		}
		ok2 = 0;
		goto IL_0915;
	}

	private static void GpuHoldAndSpacing(RgbTest t)
	{
		GpuWorld gpuWorld = new GpuWorld(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aPx());
		GpuI2cTarget gpuI2cTarget = BindBlackwell(gpuWorld);
		gpuI2cTarget.MinSpacingMs = 120;
		GpuOp op = GpuOp.RawWrite(Frame(64, 18, 1));
		int callCount = gpuWorld.Backend.CallCount;
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FAt(), gpuI2cTarget.Execute(in op) == TxResult.Ok && gpuWorld.Backend.CallCount == callCount + 1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		gpuWorld.Clock.Advance(119L);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FAU(), gpuI2cTarget.Execute(in op) == TxResult.RateLimited && gpuWorld.Backend.CallCount == callCount + 1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		gpuWorld.Clock.Advance(1L);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FAu(), gpuI2cTarget.Execute(in op) == TxResult.Ok && gpuWorld.Backend.CallCount == callCount + 2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		string row = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FAV();
		GpuOp op2 = GpuOp.RawRead(4);
		t.Check(row, gpuI2cTarget.Execute(in op2, new byte[4]) == TxResult.Ok, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		gpuWorld.Hold.SetPolicy(RgbPolicy.HoldGame);
		int callCount2 = gpuWorld.Backend.CallCount;
		gpuWorld.Clock.Advance(500L);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FAv(), gpuI2cTarget.Execute(in op) == TxResult.Held && gpuWorld.Backend.CallCount == callCount2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FAW(), gpuI2cTarget.BeginBurst(7L) && gpuI2cTarget.Execute(in op) == TxResult.Ok, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		gpuI2cTarget.EndBurst();
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FAw(), !gpuI2cTarget.BeginBurst(7L), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		GpuWorld gpuWorld2 = new GpuWorld(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ezG());
		gpuWorld2.Hold.SetPolicy(RgbPolicy.HoldGame);
		GpuIdentityChannel gpuIdentityChannel = gpuWorld2.G.ForCandidate(gpuWorld2.Row(113));
		string row2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FAX();
		op2 = GpuOp.RawWrite(Frame(8, 171));
		GpuOp second = GpuOp.RawRead(4);
		t.Check(row2, gpuIdentityChannel.ExecutePair(in op2, in second, new byte[4]) != TxResult.Held && gpuWorld2.Backend.CallCount > 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		GpuI2cTarget gpuI2cTarget2 = BindGigabyteFrame(new GpuWorld(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ezG()), 113, 8);
		int num = 0;
		for (int i = 0; i < 120; i++)
		{
			op2 = GpuOp.RawRead(4);
			if (gpuI2cTarget2.Execute(in op2, new byte[4]) == TxResult.Ok)
			{
				num++;
			}
		}
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FAx(), num == 98, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eYx() + num);
	}

	private static (SimHidBackend B, HidPort P, HoldGate H, FakeClock C, RgbTrace T) HidWorld(RgbPolicy policy = RgbPolicy.Animate)
	{
		RgbTrace rgbTrace = new RgbTrace();
		FakeClock fakeClock = new FakeClock(1000000L);
		HoldGate holdGate = new HoldGate();
		holdGate.SetPolicy(policy);
		HidCandidate info = new HidCandidate(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FAY(), 2821, 6575, 2, 65394, 161, 65, 65, 65, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FAy(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FAZ());
		SimHidBackend simHidBackend = new SimHidBackend(rgbTrace, info);
		HidPort item = new HidPort(simHidBackend, new TestHidPolicy(active: false), holdGate, fakeClock, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FAz());
		RgbLog.ResetLatchesForTest();
		RgbSelftestRunner.Capture.Clear();
		return (B: simHidBackend, P: item, H: holdGate, C: fakeClock, T: rgbTrace);
	}

	private static byte[] Rep(byte cmd)
	{
		return Frame(65, 236, cmd);
	}

	private static void Identify(SimHidBackend b, HidPort p)
	{
		p.Send(HidReportKind.Output, Rep(130));
		b.InputQueue.Enqueue(Frame(65, 236, 2, 65));
		p.ReadMatching(new byte[65], (ReadOnlySpan<byte> r) => r.Length > 1 && r[0] == 236 && r[1] == 2, 500, 4, out var _);
	}

	private static void Hid(RgbTest t)
	{
		var (simHidBackend, p, _, _, _) = HidWorld();
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FaA(), p.Send(HidReportKind.Output, Rep(64)) == TxResult.NotPermitted && simHidBackend.SendCount == 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Throws<InvalidOperationException>(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Faa(), delegate
		{
			p.Promote(new TestHidPolicy(active: true), UsbCaps);
		});
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FaB(), p.Send(HidReportKind.Output, Rep(130)) == TxResult.Ok && p.IdentityExchanges == 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Throws<InvalidOperationException>(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fab(), delegate
		{
			p.Promote(new TestHidPolicy(active: true), UsbCaps);
		});
		p.Send(HidReportKind.Output, Rep(176));
		simHidBackend.InputQueue.Enqueue(Frame(65, 236, 2, 65, 85, 76, 65));
		simHidBackend.InputQueue.Enqueue(Frame(65, 236, 48, 0, 0, 30));
		byte[] array = new byte[65];
		int count;
		TxResult txResult = p.ReadMatching(array, (ReadOnlySpan<byte> r) => r.Length > 1 && r[0] == 236 && r[1] == 48, 500, 4, out count);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FaC(), txResult == TxResult.Ok && count == 65 && array[1] == 48 && array[4] == 30 && simHidBackend.InputQueue.Count == 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		int count2;
		TxResult txResult2 = p.ReadMatching(array, (ReadOnlySpan<byte> r) => r[1] == 48, 500, 4, out count2);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fac(), txResult2 == TxResult.Timeout && p.Health == DeviceHealthState.Unknown, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		p.Promote(new TestHidPolicy(active: true), UsbCaps);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FaD(), p.Promoted && p.Health == DeviceHealthState.Identified, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Throws<InvalidOperationException>(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fad(), delegate
		{
			p.Promote(new TestHidPolicy(active: true), UsbCaps);
		});
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FaE(), p.Send(HidReportKind.Output, Rep(130)) == TxResult.NotPermitted, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		int sendCount = simHidBackend.SendCount;
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fae(), p.Send(HidReportKind.Output, Rep(63)) == TxResult.SaveRefused && simHidBackend.SendCount == sendCount, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FaF(), p.Send(HidReportKind.Output, Frame(66, 236, 64)) == TxResult.ShapeRefused && simHidBackend.SendCount == sendCount, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Faf(), p.Send(HidReportKind.Output, Rep(64)) == TxResult.Ok && p.Health == DeviceHealthState.Active, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		var (b, hidPort, _, fakeClock, _) = HidWorld();
		Identify(b, hidPort);
		hidPort.Promote(new TestHidPolicy(active: true), UsbCaps);
		int num = 0;
		for (int i = 0; i < 31; i++)
		{
			if (hidPort.Send(HidReportKind.Output, Rep(64)) == TxResult.Ok)
			{
				num++;
			}
		}
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FaG(), num == 30 && hidPort.Send(HidReportKind.Output, Rep(64)) == TxResult.RateLimited, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fag() + num);
		int num2 = 0;
		for (int j = 0; j < 11; j++)
		{
			if (hidPort.Send(HidReportKind.Output, Rep(53)) == TxResult.Ok)
			{
				num2++;
			}
		}
		t.Eq(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FaH(), 10, num2);
		fakeClock.Advance(1000L);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fah(), hidPort.Send(HidReportKind.Output, Rep(64)) == TxResult.Ok, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		fakeClock.Advance(1000L);
		bool flag = hidPort.BeginBurst(1L);
		int num3 = 0;
		for (int k = 0; k < 40; k++)
		{
			if (hidPort.Send(HidReportKind.Output, Rep(64)) == TxResult.Ok)
			{
				num3++;
			}
		}
		hidPort.EndBurst();
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FaI(), flag && num3 == 40, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fai() + num3);
		var (simHidBackend2, hidPort2, holdGate, _, _) = HidWorld(RgbPolicy.HoldNoLease);
		Identify(simHidBackend2, hidPort2);
		hidPort2.Promote(new TestHidPolicy(active: true), UsbCaps);
		int sendCount2 = simHidBackend2.SendCount;
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FaJ(), hidPort2.Send(HidReportKind.Output, Rep(64)) == TxResult.Held && simHidBackend2.SendCount == sendCount2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Faj(), hidPort2.BeginBurst(5L) && hidPort2.Send(HidReportKind.Output, Rep(64)) == TxResult.Ok, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		hidPort2.EndBurst();
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FaK(), !hidPort2.BeginBurst(5L) && hidPort2.Send(HidReportKind.Output, Rep(64)) == TxResult.Held, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		holdGate.SetPolicy(RgbPolicy.HoldGame);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fak(), hidPort2.BeginBurst(5L), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		hidPort2.EndBurst();
		var (simHidBackend3, hidPort3, _, _, _) = HidWorld(RgbPolicy.HoldGame);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FaL(), hidPort3.Send(HidReportKind.Output, Rep(130)) != TxResult.Held && simHidBackend3.SendCount == 1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		var (simHidBackend4, hidPort4, _, _, _) = HidWorld();
		Identify(simHidBackend4, hidPort4);
		hidPort4.Promote(new TestHidPolicy(active: true), UsbCaps);
		simHidBackend4.FailAll = true;
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fal(), hidPort4.Send(HidReportKind.Output, Rep(64)) == TxResult.BusError && hidPort4.Health == DeviceHealthState.Disabled, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		simHidBackend4.FailAll = false;
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FaM(), hidPort4.Send(HidReportKind.Output, Rep(64)) == TxResult.DeviceDisabled, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		var (simHidBackend5, hidPort5, _, _, _) = HidWorld();
		Identify(simHidBackend5, hidPort5);
		hidPort5.Promote(new TestHidPolicy(active: true), UsbCaps);
		hidPort5.LostWindow = true;
		simHidBackend5.FailAll = true;
		hidPort5.Send(HidReportKind.Output, Rep(64));
		t.Eq(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fam(), DeviceHealthState.Lost, hidPort5.Health);
		(SimHidBackend B, HidPort P, HoldGate H, FakeClock C, RgbTrace T) tuple7 = HidWorld();
		SimHidBackend item = tuple7.B;
		HidPort item2 = tuple7.P;
		item.FeatureResponder = (byte[] req) => Frame(64, 82, 1);
		item.FeatureCountPlusOne = true;
		byte[] array2 = new byte[64];
		array2[0] = 82;
		int count3;
		TxResult feature = item2.GetFeature(array2, out count3);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FaN(), feature == TxResult.Ok && count3 == 65 && item2.IdentityExchanges == 1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		byte[] array3 = new byte[64];
		array3[0] = 80;
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fan(), item2.GetFeature(array3, out count2) == TxResult.NotPermitted && item.FeatureGetLog.Count == 1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
	}

	private static void Units(RgbTest t)
	{
		HoldGate holdGate = new HoldGate();
		t.Eq(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FaO(), RgbPolicy.HoldNoLease, holdGate.Policy);
		long epoch = holdGate.Epoch;
		holdGate.SetPolicy(RgbPolicy.HoldNoLease);
		t.Eq(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fao(), epoch, holdGate.Epoch);
		holdGate.SetPolicy(RgbPolicy.Animate);
		t.Eq(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FaP(), epoch + 1, holdGate.Epoch);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fap(), holdGate.TryBeginBurst(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kt(), 1L) && holdGate.TryBeginBurst(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kt(), 1L), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FaQ(), holdGate.DetectionAllowed, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		holdGate.SetPolicy(RgbPolicy.HoldGame);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Faq(), holdGate.DetectionAllowed, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FaR(), holdGate.TryBeginBurst(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kt(), 1L) && !holdGate.TryBeginBurst(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kt(), 1L) && holdGate.TryBeginBurst(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.baD(), 1L) && holdGate.TryBeginBurst(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kt(), 2L), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		holdGate.SetPolicy(RgbPolicy.HoldNoLease);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Far(), holdGate.TryBeginBurst(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kt(), 2L), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		RateGate rateGate = new RateGate(100, 0);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FaS(), rateGate.TryPass(0L) && !rateGate.TryPass(50L) && rateGate.TryPass(100L), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		RateGate rateGate2 = new RateGate(0, 3);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fas(), rateGate2.TryPass(0L) && rateGate2.TryPass(1L) && rateGate2.TryPass(2L) && !rateGate2.TryPass(3L) && rateGate2.Dropped == 1 && rateGate2.TryPass(1000L), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		RateGate rateGate3 = new RateGate(0, 1);
		for (int i = 0; i < 20; i++)
		{
			rateGate3.TryPass(i);
		}
		bool flag = !rateGate3.Tripped;
		rateGate3.TryPass(20L);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FaT(), flag && rateGate3.Tripped, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		RateGate rateGate4 = new RateGate(0, 1);
		for (int j = 0; j < 20; j++)
		{
			rateGate4.TryPass(j * 1000);
		}
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fat(), !rateGate4.Tripped, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		BusHealth busHealth = new BusHealth();
		RgbLog.ResetLatchesForTest();
		RgbSelftestRunner.Capture.Clear();
		DeviceHealth deviceHealth = new DeviceHealth(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FaU(), busHealth);
		deviceHealth.Fail(TxResult.Nack, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ua());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fau(), deviceHealth.State == DeviceHealthState.Rejected && busHealth.Disabled == 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		DeviceHealth deviceHealth2 = new DeviceHealth(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FaV(), busHealth);
		deviceHealth2.Identified();
		deviceHealth2.Activated();
		deviceHealth2.Fail(TxResult.BusError, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ua());
		deviceHealth2.Fail(TxResult.BusError, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.byL());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fav(), deviceHealth2.State == DeviceHealthState.Disabled && busHealth.Disabled == 1 && RgbSelftestRunner.Capture.Count(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FaW()) == 1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		DeviceHealth deviceHealth3 = new DeviceHealth(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Faw(), busHealth);
		deviceHealth3.Identified();
		deviceHealth3.Lose();
		int num = 0;
		for (int k = 0; k < 5; k++)
		{
			if (deviceHealth3.TryRevive())
			{
				num++;
			}
			deviceHealth3.Identified();
			deviceHealth3.Lose();
		}
		t.Eq(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FaX(), 3, num);
		DeviceHealth deviceHealth4 = new DeviceHealth(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fax(), busHealth);
		deviceHealth4.Identified();
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FaY(), !deviceHealth4.TryRevive(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		BusHealth busHealth2 = new BusHealth();
		for (int l = 0; l < 3; l++)
		{
			DeviceHealth deviceHealth5 = new DeviceHealth(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kT() + l, busHealth2);
			deviceHealth5.Identified();
			deviceHealth5.Fail(TxResult.Timeout, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		}
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fay(), busHealth2.Closed && busHealth2.Disabled == 3, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		SaveLimiter saveLimiter = new SaveLimiter();
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FaZ(), saveLimiter.TryPass(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aJv(), 0L) && !saveLimiter.TryPass(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aJv(), 59999L) && saveLimiter.TryPass(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aJw(), 1L) && saveLimiter.TryPass(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aJv(), 60000L), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
	}

	private static void AllowlistFacts(RgbTest t)
	{
		IReadOnlyList<GpuAllowRow> rows = GpuAllowlist.Rows;
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Faz(), rows.Count > 500, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FBA() + rows.Count);
		GpuQuad.TryParse(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aPx(), out var q);
		IReadOnlyList<GpuAllowRow> readOnlyList = GpuAllowlist.For(q, GpuBusType.Nv);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FBa(), readOnlyList.Count == 1 && readOnlyList[0].Addr7 == 117 && readOnlyList[0].Family == RgbFamily.GigabyteGpu && readOnlyList[0].Variant == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ED() && readOnlyList[0].Layout == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qX() && readOnlyList[0].WriteLen == 64, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FBB(), rows.All((GpuAllowRow r) => !Invariant1.IsCoreDenied(r.Addr7)), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FBb(), !rows.Any((GpuAllowRow r) => r.Family == RgbFamily.SapphireGpu && (r.Addr7 == 85 || r.Variant != _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ed())) && GpuAllowlist.Disabled.Any(((GpuQuad Quad, GpuBusType Bus, byte Addr7, string Reason) d) => d.Addr7 == 85 && d.Reason.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gfU(), StringComparison.Ordinal)), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FBC(), rows.Where((GpuAllowRow r) => r.Family == RgbFamily.SapphireGpu).All((GpuAllowRow r) => r.Bus == GpuBusType.Amd && r.Addr7 == 40) && rows.Any((GpuAllowRow r) => r.Family == RgbFamily.SapphireGpu), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FBc(), !rows.Any((GpuAllowRow r) => r.Layout == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FLj()) && GpuAllowlist.Disabled.Any(((GpuQuad Quad, GpuBusType Bus, byte Addr7, string Reason) d) => d.Reason.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gfu(), StringComparison.Ordinal)), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FBD(), rows.Where((GpuAllowRow r) => r.Variant == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ec()).All((GpuAllowRow r) => r.Layout == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qq()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		GpuAllowRow[] array = rows.Where((GpuAllowRow r) => r.Family == RgbFamily.MsiGpu && r.Bus == GpuBusType.Amd).ToArray();
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FBd(), array.Length == 15 && array.All((GpuAllowRow r) => r.Variant == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EB() && r.Addr7 == 104 && r.Quad.Ven == 4098 && r.Quad.SubVen == 5218) && !GpuAllowlist.Disabled.Any(((GpuQuad Quad, GpuBusType Bus, byte Addr7, string Reason) d) => d.Reason.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gfV(), StringComparison.Ordinal)), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FBE(), rows.All((GpuAllowRow r) => RgbFamilyRegistry.Gpu.Count((IGpuFamily f) => f.Handles(r)) == 1), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FBe(), !rows.Any((GpuAllowRow r) => r.Variant == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FLK()) && GpuAllowlist.Disabled.Any(((GpuQuad Quad, GpuBusType Bus, byte Addr7, string Reason) d) => d.Reason.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FLK(), StringComparison.Ordinal)), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FBF(), !rows.Any((GpuAllowRow r) => r.Addr7 == 8), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FBf(), rows.All((GpuAllowRow r) => GpuShapeTable.For(r.Family, r.Variant).Known), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FBG(), rows.Where((GpuAllowRow r) => r.Family == RgbFamily.GigabyteGpu).All((GpuAllowRow r) => (r.Variant == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EC() && (r.WriteLen == 4 || r.WriteLen == 8)) || (r.Variant == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ec() && r.WriteLen == 8) || (r.Variant == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ED() && r.WriteLen == 64) || (r.Variant == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dy() && r.Quad.ToString() == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dZ() && r.Bus == GpuBusType.Nv && r.Addr7 == 113 && r.Layout == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dz() && r.WriteLen == 8)), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		GpuQuad.TryParse(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eux(), out var q2);
		IReadOnlyList<GpuAllowRow> readOnlyList2 = GpuAllowlist.For(q2, GpuBusType.Amd);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FBg(), readOnlyList2.Count == 2 && readOnlyList2[0].Addr7 == 117 && readOnlyList2[1].Addr7 == 115, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		string row = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FBH();
		GpuQuad q3 = GpuQuad.FromNv(738529502u, 1098978392u);
		t.Check(row, q3.ToString() == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aPx(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FBh(), GpuQuad.TryFromPnp(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eum(), out var q4) && q4.ToString() == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.evJ(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FBI(), !GpuQuad.TryFromPnp(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.evM(), out q3) && !GpuQuad.TryFromPnp(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FBi(), out q3), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FBJ(), GpuQuad.TryParse(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aPx(), out var q5) && q5 == q && !GpuQuad.TryParse(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FBj(), out q3) && !GpuQuad.TryParse(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FBK(), out q3), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
	}

	private static void Smbios(RgbTest t)
	{
		byte[] array = SimSmbios.BuildRaw(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FBk(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FBL(), (new SmbiosMemory(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eYl(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ua(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ua(), 2), true), (new SmbiosMemory(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FBl(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.IH(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FBM(), 26), false), (new SmbiosMemory(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FBm(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.IH(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FBM(), 26), false));
		SmbiosInfo smbiosInfo = SmbiosParser.Parse(array);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FBN(), smbiosInfo.BoardManufacturer == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FBk() && smbiosInfo.BoardProduct == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FBL(), smbiosInfo.BoardManufacturer + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kc() + smbiosInfo.BoardProduct);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FBn(), smbiosInfo.Memory.Count == 2 && smbiosInfo.Memory[0].Locator == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FBl() && smbiosInfo.Memory[1].Locator == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FBm(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FBO(), smbiosInfo.Memory[0].Manufacturer == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.IH() && smbiosInfo.Memory[0].PartNumber == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FBM() && smbiosInfo.Memory[0].MemoryType == 26, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FBo(), SmbiosParser.Parse(array.AsSpan(8)).Memory.Count == 2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FBP(), SmbiosParser.Parse(new byte[3] { 1, 2, 3 }).Memory.Count == 0 && SmbiosParser.Parse(new byte[6] { 17, 64, 0, 0, 0, 0 }).Memory.Count == 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		SmbiosInfo smbiosInfo2 = SimSmbios.Build(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FBp(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FBQ(), new SmbiosMemory(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FBq(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.IH(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FBR(), 34));
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FBr(), smbiosInfo2.Memory.Count == 1 && smbiosInfo2.Memory[0].MemoryType == 34, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		SmbiosMetadata(t);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FBS(), Enum.GetValues<RgbFamily>().All(RgbFamilyRegistry.Enabled), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FBs(), RgbFamilyRegistry.Hid.Count >= 0 && RgbFamilyRegistry.Smbus.Count >= 0 && RgbFamilyRegistry.Gpu.Count >= 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FBT(), RgbData.Open(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FBt()) == null && RgbData.Open(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dk()) != null, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
	}

	private static void SmbiosMetadata(RgbTest t)
	{
		byte[] array = new byte[18]
		{
			0, 18, 0, 0, 1, 2, 0, 0, 3, 0,
			0, 0, 0, 0, 0, 0, 0, 0
		};
		byte[] array2 = new byte[8] { 2, 8, 2, 0, 1, 2, 3, 4 };
		byte[] array3 = Record(array, new string[4]
		{
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FBU(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FBu(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FBV(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FBv()
		});
		byte[] array4 = Record(array2, new string[4]
		{
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FBp(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FBW(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FBw(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FBX()
		});
		byte[] array5 = Table(new byte[2][] { array3, array4 });
		SmbiosInfo smbiosInfo = SmbiosParser.Parse(array5);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FBx(), smbiosInfo.BiosVendor == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FBY() && smbiosInfo.BiosVersion == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FBy() && smbiosInfo.BiosReleaseDate == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FBZ() && smbiosInfo.BoardRevision == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FBz() && smbiosInfo.BoardManufacturer == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FBp() && smbiosInfo.BoardProduct == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FBW(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		SmbiosInfo smbiosInfo2 = SmbiosParser.Parse(new byte[4] { 0, 3, 4, 0 }.Concat(BitConverter.GetBytes((uint)array5.Length)).Concat(array5).ToArray());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FbA(), smbiosInfo2.BiosVendor == smbiosInfo.BiosVendor && smbiosInfo2.BiosVersion == smbiosInfo.BiosVersion && smbiosInfo2.BiosReleaseDate == smbiosInfo.BiosReleaseDate && smbiosInfo2.BoardRevision == smbiosInfo.BoardRevision, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fba(), !smbiosInfo.ToString().Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FbB(), StringComparison.Ordinal), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		SmbiosInfo smbiosInfo3 = new SmbiosInfo(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eJS(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EDy(), Array.Empty<SmbiosMemory>());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fbb(), smbiosInfo3.BiosVendor.Length == 0 && smbiosInfo3.BiosVersion.Length == 0 && smbiosInfo3.BiosReleaseDate.Length == 0 && smbiosInfo3.BoardRevision.Length == 0 && SmbiosParser.Parse(Table(new byte[1][] { array4 })).BiosVendor.Length == 0 && SmbiosParser.Parse(Table(new byte[1][] { array3 })).BoardRevision.Length == 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		byte[] array6 = Record(new byte[6] { 0, 6, 1, 0, 1, 2 }, new string[2]
		{
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FBY(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FbC()
		});
		byte[] array7 = Record(new byte[6] { 2, 6, 2, 0, 1, 2 }, new string[2]
		{
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fbc(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FbD()
		});
		SmbiosInfo smbiosInfo4 = SmbiosParser.Parse(Table(new byte[2][] { array6, array7 }));
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fbd(), smbiosInfo4.BiosVendor == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FBY() && smbiosInfo4.BiosVersion == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FbC() && smbiosInfo4.BiosReleaseDate.Length == 0 && smbiosInfo4.BoardProduct == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FbD() && smbiosInfo4.BoardRevision.Length == 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FbE(), SmbiosParser.Parse(new byte[6] { 0, 18, 0, 0, 1, 2 }).BiosVendor.Length == 0 && SmbiosParser.Parse(new byte[8] { 0, 6, 0, 0, 1, 2, 65, 0 }).BiosVersion.Length == 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		byte[] array8 = array.ToArray();
		array8[4] = byte.MaxValue;
		array8[5] = 0;
		array8[8] = 254;
		byte[] array9 = array2.ToArray();
		array9[6] = 253;
		SmbiosInfo smbiosInfo5 = SmbiosParser.Parse(Table(new byte[2][]
		{
			Record(array8, new string[1] { _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fbe() }),
			Record(array9, new string[2]
			{
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eJS(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EDy()
			})
		}));
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FbF(), smbiosInfo5.BiosVendor.Length == 0 && smbiosInfo5.BiosVersion.Length == 0 && smbiosInfo5.BiosReleaseDate.Length == 0 && smbiosInfo5.BoardRevision.Length == 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		string text = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fbf() + new string('x', 5000);
		SmbiosInfo smbiosInfo6 = SmbiosParser.Parse(Table(new byte[2][]
		{
			Record(array, new string[3] { text, text, text }),
			Record(array2, new string[4]
			{
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eJS(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EDy(),
				text,
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FBX()
			})
		}));
		string[] source = new string[4] { smbiosInfo6.BiosVendor, smbiosInfo6.BiosVersion, smbiosInfo6.BiosReleaseDate, smbiosInfo6.BoardRevision };
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FbG(), source.All((string v) => v.Length == 96 && v.All((char c) => c >= ' ' && c <= '~') && v.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gfv(), StringComparison.Ordinal)), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		SmbiosInfo smbiosInfo7 = SmbiosParser.Parse(Table(new byte[4][]
		{
			array3,
			array4,
			Record(array, new string[3]
			{
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fbg(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fbg(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fbg()
			}),
			Record(array2, new string[4]
			{
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fbg(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fbg(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fbg(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FbH()
			})
		}));
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fbh(), smbiosInfo7.BiosVersion == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FBy() && smbiosInfo7.BoardRevision == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FBz() && smbiosInfo7.BoardProduct == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FBW(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		static byte[] Record(byte[] formatted, string[] strings)
		{
			List<byte> list = new List<byte>(formatted);
			foreach (string s in strings)
			{
				list.AddRange(Encoding.UTF8.GetBytes(s));
				list.Add(0);
			}
			if (strings.Length == 0)
			{
				list.Add(0);
			}
			list.Add(0);
			return list.ToArray();
		}
		static byte[] Table(byte[][] records)
		{
			return records.SelectMany((byte[] r) => r).Concat(new byte[6] { 127, 4, 255, 0, 0, 0 }).ToArray();
		}
	}
}
