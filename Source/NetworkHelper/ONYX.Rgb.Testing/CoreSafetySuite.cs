using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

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
			SmbusDeviceHandle smbusDeviceHandle = Bus.Bind(addr, pol, RamCaps, "ram:" + addr.ToString("x2"));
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
			return new GpuEndpoint(row, GpuShapeTable.For(row.Family, row.Variant), new DeviceHealth("fake", new BusHealth()), "fake", identity);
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
			reason = "";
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
					reason = "not_ec";
					return false;
				}
				if (!_active)
				{
					byte b = report[1];
					if ((b == 130 || b == 176) ? true : false)
					{
						return true;
					}
					reason = "identity_only";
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
					reason = "unknown_cmd";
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

	public string Name => "core-safety";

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
		return new SmbiosMemory("DIMM_A1", "x", "x", type);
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
		t.Check("inv1/core-set-exact", flag);
		t.Check("smbus-allowlist/per-generation-exact", flag2);
		t.Check("smbus-allowlist/ddr5-rcd-58-5f-closed", !SmbusAllowlist.Allows(88, write: false, SmbusDimmGen.Ddr5) && !SmbusAllowlist.Allows(95, write: true, SmbusDimmGen.Ddr5));
		t.Check("smbus-allowlist/ddr5-77-read-only", SmbusAllowlist.Allows(119, write: false, SmbusDimmGen.Ddr5) && !SmbusAllowlist.Allows(119, write: true, SmbusDimmGen.Ddr5));
		t.Check("smbus-allowlist/out-of-range-gen-closed", !SmbusAllowlist.Allows(112, write: false, (SmbusDimmGen)7));
		bool flag7 = true;
		for (int j = 0; j <= 127; j++)
		{
			byte addr2 = (byte)j;
			bool flag8 = j >= 24 && j <= 27;
			flag7 &= SmbusCorsairDdr5Window.Opens(addr2, SmbusDimmGen.Ddr5Corsair) == flag8 && !SmbusCorsairDdr5Window.Opens(addr2, SmbusDimmGen.Ddr5) && !SmbusCorsairDdr5Window.Opens(addr2, SmbusDimmGen.Ddr4) && !SmbusCorsairDdr5Window.Opens(addr2, SmbusDimmGen.Unknown) && SmbusAllowlist.Allows(addr2, write: true, SmbusDimmGen.Ddr5Corsair) == (flag8 || SmbusAllowlist.Allows(addr2, write: true, SmbusDimmGen.Ddr5)) && SmbusAllowlist.Allows(addr2, write: false, SmbusDimmGen.Ddr5Corsair) == (flag8 || SmbusAllowlist.Allows(addr2, write: false, SmbusDimmGen.Ddr5)) && SmbusDenylist.Denies(addr2, write: false, SmbusProtocol.ByteData, SmbusDimmGen.Ddr5Corsair) == (SmbusDenylist.Denies(addr2, write: false, SmbusProtocol.ByteData) && !flag8);
		}
		t.Check("corsair-ddr5-window/exact", flag7);
		t.Check("corsair-ddr5-window/protocols-still-denied", SmbusDenylist.Denies(25, write: true, SmbusProtocol.Quick, SmbusDimmGen.Ddr5Corsair) && SmbusDenylist.Denies(25, write: false, SmbusProtocol.I2cBlockData, SmbusDimmGen.Ddr5Corsair) && !SmbusDenylist.Denies(25, write: true, SmbusProtocol.BlockData, SmbusDimmGen.Ddr5Corsair));
		t.Check("corsair-ddr5-window/ddr4-tsod-closed", SmbusDenylist.Denies(25, write: false, SmbusProtocol.ByteData, SmbusDimmGen.Ddr4) && !SmbusAllowlist.Allows(25, write: false, SmbusDimmGen.Ddr4) && SmbusDenylist.Denies(28, write: false, SmbusProtocol.ByteData, SmbusDimmGen.Ddr5Corsair));
		t.Check("smbus-dimm/from-smbios", SmbusDimm.FromSmbios(new SmbiosInfo("b", "p", new SmbiosMemory[2]
		{
			Mem(26),
			Mem(26)
		})) == SmbusDimmGen.Ddr4 && SmbusDimm.FromSmbios(new SmbiosInfo("b", "p", new SmbiosMemory[2]
		{
			Mem(34),
			Mem(34)
		})) == SmbusDimmGen.Ddr5 && SmbusDimm.FromSmbios(new SmbiosInfo("b", "p", new SmbiosMemory[2]
		{
			Mem(26),
			Mem(34)
		})) == SmbusDimmGen.Unknown && SmbusDimm.FromSmbios(new SmbiosInfo("b", "p", new SmbiosMemory[1] { Mem(0) })) == SmbusDimmGen.Unknown && SmbusDimm.FromSmbios(SmbiosInfo.Empty) == SmbusDimmGen.Unknown && SmbusDimm.FromSmbios(null) == SmbusDimmGen.Unknown);
		bool flag9 = true;
		for (int k = 0; k <= 127; k++)
		{
			byte addr3 = (byte)k;
			bool flag10 = (k >= 80 && k <= 87) || (k >= 48 && k <= 55) || (k >= 64 && k <= 79) || (k >= 24 && k <= 31) || k <= 7 || (k >= 96 && k <= 103) || k >= 120;
			flag9 &= SmbusDenylist.Denies(addr3, write: false, SmbusProtocol.ByteData) == flag10 && SmbusDenylist.Denies(addr3, write: true, SmbusProtocol.ByteData) == flag10;
		}
		t.Check("smbus-denylist/address-table-both-directions", flag9);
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
		t.Check("smbus-denylist/protocols-0-1-4-6-7-8", flag11);
		t.Check("smbus-denylist/unknown-protocol", SmbusDenylist.Denies(88, write: false, (SmbusProtocol)9));
		t.Check("smbus-denylist/beyond-7-bit", SmbusDenylist.Denies(128, write: false, SmbusProtocol.ByteData) && SmbusDenylist.Denies(208, write: true, SmbusProtocol.ByteData));
	}

	private static void SmbusGenerationAndFrames(RgbTest t)
	{
		SmbusWorld smbusWorld = new SmbusWorld(piix4: false, RgbPolicy.Animate, SmbusDimmGen.Ddr5);
		smbusWorld.Backend.AddDevice(88).Regs[67] = 26;
		smbusWorld.Backend.AddDevice(113).Regs[160] = 0;
		smbusWorld.Backend.AddDevice(119).Regs[160] = 0;
		t.Check("gen/ddr5-read-58-denied-zero-calls", smbusWorld.Raw(88, SmbusOp.ReadByteData(67)) == TxResult.Denied && smbusWorld.Backend.CallCount == 0 && smbusWorld.Mutex.AcquireCalls == 0);
		t.Eq("gen/ddr5-read-71-ok", TxResult.Ok, smbusWorld.Raw(113, SmbusOp.ReadByteData(160)));
		t.Eq("gen/ddr5-read-77-ok", TxResult.Ok, smbusWorld.Raw(119, SmbusOp.ReadByteData(160)));
		smbusWorld.Bus.BeginDetectionPass();
		smbusWorld.Bus.Probe.ReadByteData(119, 160, out var value);
		smbusWorld.Bus.Probe.ReadByteData(119, 160, out value);
		bool ok = false;
		try
		{
			smbusWorld.Bus.Bind(119, new TestSmbusPolicy(), RamCaps, "ram:77");
		}
		catch (InvalidOperationException)
		{
			ok = true;
		}
		t.Check("gen/ddr5-77-not-bindable", ok);
		t.Check("gen/ddr5-backend-denies-write-77", smbusWorld.Backend.Xfer(119, SmbusOp.WriteByteData(1, 0), Span<byte>.Empty, out var _) == TxResult.Denied);
		SmbusWorld smbusWorld2 = new SmbusWorld(piix4: false, RgbPolicy.Animate, SmbusDimmGen.Unknown);
		smbusWorld2.Backend.AddDevice(88).Regs[67] = 26;
		t.Check("gen/unknown-nothing-reaches-wire", smbusWorld2.Raw(88, SmbusOp.ReadByteData(67)) == TxResult.Denied && smbusWorld2.Raw(112, SmbusOp.ReadByteData(160)) == TxResult.Denied && smbusWorld2.Backend.CallCount == 0);
		SmbusWorld smbusWorld3 = new SmbusWorld();
		smbusWorld3.Backend.AddDevice(88).Regs[67] = 26;
		t.Eq("gen/ddr4-read-58-positive", TxResult.Ok, smbusWorld3.Raw(88, SmbusOp.ReadByteData(67)));
		SmbusWorld smbusWorld4 = new SmbusWorld();
		SmbusDeviceHandle smbusDeviceHandle = smbusWorld4.BindAt(88, new RefuseBatchPolicy());
		t.Check("batch-policy/refused-zero-calls", smbusDeviceHandle.Execute(new SmbusBatch(SmbusOp.WriteByteData(16, 1))) == TxResult.NotPermitted && smbusWorld4.Backend.CallCount == 0 && smbusWorld4.Mutex.AcquireCalls == 0);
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
		t.Check("frame/four-3-batch-frames-pass", num == 12 && smbusWorld5.Backend.CallCount == 12, "passed " + num + " calls " + smbusWorld5.Backend.CallCount);
		t.Check("frame/fifth-frame-dropped-at-first-batch", txResult == TxResult.RateLimited && smbusWorld5.Backend.CallCount == 12, txResult.ToString());
		SmbusWorld smbusWorld6 = new SmbusWorld();
		SmbusDeviceHandle hn = smbusWorld6.BindAt(88, new TestSmbusPolicy());
		List<TxResult> list = (from _ in Enumerable.Range(0, 6)
			select hn.Execute(write)).ToList();
		t.Check("frame/without-frame-each-batch-counts", list.Take(4).All((TxResult r) => r == TxResult.Ok) && list.Skip(4).All((TxResult r) => r == TxResult.RateLimited), string.Join(",", list));
	}

	private static void SmbusV11(RgbTest t)
	{
		(string, byte, SmbusOp, bool, bool, TxResult)[] array = new (string, byte, SmbusOp, bool, bool, TxResult)[16]
		{
			("write-50", 80, SmbusOp.WriteByteData(0, byte.MaxValue), false, true, TxResult.Denied),
			("read-36", 54, SmbusOp.ReadByteData(0), false, true, TxResult.Denied),
			("read-31", 49, SmbusOp.ReadByteData(0), false, true, TxResult.Denied),
			("readword-35", 53, SmbusOp.ReadWordData(0), false, true, TxResult.Denied),
			("read-40-pmic1", 64, SmbusOp.ReadByteData(0), false, true, TxResult.Denied),
			("read-66-pmic2", 102, SmbusOp.ReadByteData(0), false, true, TxResult.Denied),
			("read-7e-hub-special", 126, SmbusOp.ReadByteData(0), false, true, TxResult.Denied),
			("read-20-not-allowlisted", 32, SmbusOp.ReadByteData(0), false, false, TxResult.Denied),
			("read-71-ene-allowed", 113, SmbusOp.ReadByteData(67), true, false, TxResult.Ok),
			("read-4a-pmic", 74, SmbusOp.ReadByteData(0), false, true, TxResult.Denied),
			("writeword-1a", 26, SmbusOp.WriteWordData(1, 0), false, true, TxResult.Denied),
			("quick-58", 88, new SmbusOp(Write: true, SmbusProtocol.Quick, 0, null, 0), true, true, TxResult.Denied),
			("quick-read-58", 88, new SmbusOp(Write: false, SmbusProtocol.Quick, 0, null, 0), true, true, TxResult.Denied),
			("write-59-no-permit", 89, SmbusOp.WriteByteData(16, 1), true, false, TxResult.NotPermitted),
			("read-1a-43-now-denied", 26, SmbusOp.ReadByteData(67), false, true, TxResult.Denied),
			("read-58-43-allowed", 88, SmbusOp.ReadByteData(67), true, false, TxResult.Ok)
		};
		for (int i = 0; i < array.Length; i++)
		{
			(string, byte, SmbusOp, bool, bool, TxResult) tuple = array[i];
			t.Eq("v11/" + tuple.Item1 + "/allowlist-alone", tuple.Item4, SmbusAllowlist.Allows(tuple.Item2, tuple.Item3.Write, SmbusDimmGen.Ddr4));
			t.Eq("v11/" + tuple.Item1 + "/denylist-alone", tuple.Item5, SmbusDenylist.Denies(tuple.Item2, tuple.Item3.Write, tuple.Item3.Protocol));
			SmbusWorld smbusWorld = new SmbusWorld();
			smbusWorld.Backend.AddDevice(tuple.Item2).Regs[67] = 26;
			TxResult txResult = smbusWorld.Raw(tuple.Item2, tuple.Item3);
			int num = ((tuple.Item6 == TxResult.Ok) ? 1 : 0);
			t.Check("v11/" + tuple.Item1 + "/full-gate", txResult == tuple.Item6 && smbusWorld.Backend.CallCount == num && smbusWorld.Mutex.AcquireCalls == num, "result " + txResult.ToString() + " calls " + smbusWorld.Backend.CallCount + " mutex " + smbusWorld.Mutex.AcquireCalls);
		}
	}

	private static void SmbusV12AndGv5(RgbTest t)
	{
		SmbusWorld smbusWorld = new SmbusWorld();
		smbusWorld.Backend.AddDevice(88).Regs[67] = 28;
		FakeTimerScope fakeTimerScope = new FakeTimerScope(smbusWorld.Trace);
		fakeTimerScope.Want(on: true);
		TxResult txResult = smbusWorld.Bus.Probe.ReadByteData(88, 67, out var value);
		fakeTimerScope.Want(on: false);
		t.Check("v12/trace-i801", string.Join(",", smbusWorld.Trace.Events) == "timer+,mutex+,xfer 58 r 43 p2,mutex-,timer-", smbusWorld.Trace.ToString());
		t.Check("gv5a/value-and-counts", txResult == TxResult.Ok && value == 28 && smbusWorld.Mutex.AcquireCalls == 1 && smbusWorld.Mutex.ReleaseCalls == 1 && smbusWorld.Backend.CallCount == 1 && smbusWorld.Mutex.LastTimeoutMs == 250);
		t.Check("gv5a/no-log-inside-hold", !smbusWorld.Trace.LogInsideHold());
		SmbusWorld smbusWorld2 = new SmbusWorld(piix4: true);
		smbusWorld2.Backend.AddDevice(88).Regs[67] = 28;
		smbusWorld2.Bus.Probe.ReadByteData(88, 67, out var value2);
		t.Check("gv5b/piix4-port0-no-select", string.Join(",", smbusWorld2.Trace.Events) == "mutex+,port?0,xfer 58 r 43 p2,mutex-", smbusWorld2.Trace.ToString());
		SmbusWorld smbusWorld3 = new SmbusWorld(piix4: true);
		smbusWorld3.Backend.AddDevice(88).Regs[67] = 28;
		smbusWorld3.Backend.Port = 2;
		smbusWorld3.Bus.Probe.ReadByteData(88, 67, out value2);
		t.Check("gv5c/piix4-port2-select-and-restore", string.Join(",", smbusWorld3.Trace.Events) == "mutex+,port?2,port=0,xfer 58 r 43 p2,port=2,mutex-", smbusWorld3.Trace.ToString());
		t.Eq("gv5c/port-left-as-found", 2, smbusWorld3.Backend.Port);
		SmbusWorld smbusWorld4 = new SmbusWorld(piix4: true);
		SmbusDeviceHandle smbusDeviceHandle = smbusWorld4.BindAt(88, new TestSmbusPolicy());
		smbusWorld4.Backend.Port = 2;
		SmbusBatch batch = new SmbusBatch(SmbusOp.WriteBlockData(49, new byte[18]), SmbusOp.WriteBlockData(50, new byte[18]));
		TxResult txResult2 = smbusDeviceHandle.Execute(batch);
		t.Check("gv5d/corsair-frame-one-hold", txResult2 == TxResult.Ok && string.Join(",", smbusWorld4.Trace.Events) == "mutex+,port?2,port=0,xfer 58 w 31 p5,xfer 58 w 32 p5,port=2,mutex-", txResult2.ToString() + " " + smbusWorld4.Trace);
		t.Eq("gv5d/activated-by-write", DeviceHealthState.Active, smbusDeviceHandle.Health);
	}

	private static void SmbusGv6(RgbTest t)
	{
		SmbusWorld smbusWorld = new SmbusWorld();
		SmbusDeviceHandle smbusDeviceHandle = smbusWorld.BindAt(88, new TestSmbusPolicy());
		smbusWorld.Mutex.Script.Enqueue(SmbusMutexWait.Timeout);
		TxResult txResult = smbusDeviceHandle.ReadByteData(16, out var value);
		t.Check("gv6a/timeout-skips-frame", txResult == TxResult.Timeout && smbusWorld.Backend.CallCount == 0 && smbusDeviceHandle.Health != DeviceHealthState.Disabled && smbusWorld.Bus.ConsecutiveMutexTimeouts == 1, txResult.ToString() + " " + smbusDeviceHandle.Health);
		for (int i = 0; i < 19; i++)
		{
			smbusWorld.Mutex.Script.Enqueue(SmbusMutexWait.Timeout);
		}
		for (int j = 0; j < 19; j++)
		{
			smbusDeviceHandle.ReadByteData(16, out value);
		}
		t.Check("gv6a/twenty-timeouts-pause", smbusWorld.Bus.Paused && smbusWorld.Bus.ConsecutiveMutexTimeouts == 20 && RgbSelftestRunner.Capture.Count("pausing 60s") == 1);
		int acquireCalls = smbusWorld.Mutex.AcquireCalls;
		TxResult txResult2 = smbusDeviceHandle.ReadByteData(16, out value);
		t.Check("gv6a/paused-no-mutex-request", txResult2 == TxResult.Timeout && smbusWorld.Mutex.AcquireCalls == acquireCalls && smbusWorld.Backend.CallCount == 0);
		smbusWorld.Clock.Advance(60001L);
		TxResult txResult3 = smbusDeviceHandle.ReadByteData(16, out value);
		t.Check("gv6a/resumes-after-60s", txResult3 == TxResult.Ok && smbusWorld.Backend.CallCount == 1 && smbusWorld.Bus.ConsecutiveMutexTimeouts == 0 && smbusDeviceHandle.Health != DeviceHealthState.Disabled, txResult3.ToString());
		SmbusWorld a2 = new SmbusWorld();
		a2.Backend.AddDevice(88);
		a2.Bus.BeginDetectionPass();
		a2.Mutex.Script.Enqueue(SmbusMutexWait.Timeout);
		TxResult txResult4 = a2.Bus.Probe.ReadByteData(88, 67, out value);
		a2.Bus.Probe.ReadByteData(88, 67, out value);
		t.Check("gv6a2/detection-timeout-no-evidence", txResult4 == TxResult.Timeout);
		t.Throws<InvalidOperationException>("gv6a2/one-read-is-not-evidence", () =>
		{
			a2.Bus.Bind(88, new TestSmbusPolicy(), RamCaps, "ram:58");
		});
		SmbusWorld smbusWorld2 = new SmbusWorld();
		smbusWorld2.Backend.AddDevice(88).Regs[67] = 28;
		smbusWorld2.Mutex.Script.Enqueue(SmbusMutexWait.Abandoned);
		TxResult txResult5 = smbusWorld2.Bus.Probe.ReadByteData(88, 67, out var value2);
		IReadOnlyList<string> events = smbusWorld2.Trace.Events;
		int num = events.ToList().LastIndexOf("mutex-");
		int num2 = events.ToList().FindIndex((string e) => e.Contains("abandoned", StringComparison.Ordinal));
		t.Check("gv6b/abandoned-proceeds-logs-after-release", txResult5 == TxResult.Ok && value2 == 28 && smbusWorld2.Mutex.ReleaseCalls == 1 && RgbSelftestRunner.Capture.Count("abandoned") == 1 && num2 > num && !smbusWorld2.Trace.LogInsideHold(), smbusWorld2.Trace.ToString());
		SmbusWorld smbusWorld3 = new SmbusWorld();
		smbusWorld3.Backend.AddDevice(88);
		smbusWorld3.Mutex.Script.Enqueue(SmbusMutexWait.Unavailable);
		TxResult txResult6 = smbusWorld3.Bus.Probe.ReadByteData(88, 67, out value);
		t.Check("gv6d/unavailable-fails-closed", txResult6 == TxResult.TransportClosed && smbusWorld3.Bus.Closed && smbusWorld3.Backend.CallCount == 0);
		TxResult txResult7 = smbusWorld3.Bus.Probe.ReadByteData(88, 67, out value);
		t.Check("gv6d/stays-closed", txResult7 == TxResult.TransportClosed && smbusWorld3.Backend.CallCount == 0 && smbusWorld3.Mutex.AcquireCalls == 1);
	}

	private static void SmbusGv7(RgbTest t)
	{
		byte[] array = new byte[3] { 80, 83, 87 };
		for (int i = 0; i < array.Length; i++)
		{
			byte addr = array[i];
			SmbusWorld smbusWorld = new SmbusWorld();
			TxResult txResult = smbusWorld.Raw(addr, SmbusOp.WriteByteData(0, 0));
			t.Check("gv7/write-" + addr.ToString("x2") + "-denied", txResult == TxResult.Denied && smbusWorld.Mutex.AcquireCalls == 0 && smbusWorld.Backend.CallCount == 0);
		}
		array = new byte[2] { 54, 80 };
		byte value;
		for (int i = 0; i < array.Length; i++)
		{
			byte addr2 = array[i];
			SmbusWorld smbusWorld2 = new SmbusWorld();
			TxResult txResult2 = smbusWorld2.Bus.Probe.ReadByteData(addr2, 0, out value);
			t.Check("gv7/read-" + addr2.ToString("x2") + "-denied", txResult2 == TxResult.Denied && smbusWorld2.Mutex.AcquireCalls == 0);
		}
		array = new byte[2] { 54, 55 };
		for (int i = 0; i < array.Length; i++)
		{
			byte addr3 = array[i];
			SmbusWorld smbusWorld3 = new SmbusWorld();
			TxResult txResult3 = smbusWorld3.Raw(addr3, new SmbusOp(Write: true, SmbusProtocol.Quick, 0, null, 0));
			t.Check("gv7/quick-" + addr3.ToString("x2") + "-denied", txResult3 == TxResult.Denied && smbusWorld3.Backend.CallCount == 0);
		}
		bool flag = true;
		for (int j = 24; j <= 31; j++)
		{
			SmbusWorld smbusWorld4 = new SmbusWorld();
			flag &= smbusWorld4.Raw((byte)j, SmbusOp.WriteWordData(0, 0)) == TxResult.Denied && smbusWorld4.Raw((byte)j, SmbusOp.WriteBlockData(0, new byte[1] { 1 })) == TxResult.Denied && smbusWorld4.Backend.CallCount == 0;
		}
		t.Check("gv7/write-word-block-18-1f-denied", flag);
		SmbusWorld smbusWorld5 = new SmbusWorld();
		smbusWorld5.Backend.AddDevice(26);
		t.Check("gv7/read-1a-43-denied-override-17", smbusWorld5.Bus.Probe.ReadByteData(26, 67, out value) == TxResult.Denied && smbusWorld5.Backend.CallCount == 0);
		SmbusWorld smbusWorld6 = new SmbusWorld();
		t.Check("gv7/quick-write-and-read-58-denied", smbusWorld6.Raw(88, new SmbusOp(Write: true, SmbusProtocol.Quick, 0, null, 0)) == TxResult.Denied && smbusWorld6.Raw(88, new SmbusOp(Write: false, SmbusProtocol.Quick, 0, null, 0)) == TxResult.Denied && smbusWorld6.Backend.CallCount == 0);
		SmbusWorld smbusWorld7 = new SmbusWorld();
		t.Check("gv7/proc-call-58-denied", smbusWorld7.Raw(88, new SmbusOp(Write: true, SmbusProtocol.ProcCall, 0, new byte[2], 2)) == TxResult.Denied);
		array = new byte[3] { 49, 52, 74 };
		for (int i = 0; i < array.Length; i++)
		{
			byte addr4 = array[i];
			SmbusWorld smbusWorld8 = new SmbusWorld();
			t.Check("gv7/addition-write-" + addr4.ToString("x2") + "-denied", smbusWorld8.Raw(addr4, SmbusOp.WriteByteData(0, 0)) == TxResult.Denied);
		}
		t.Check("gv7/block-write-58-31-count32-passes-layer", SmbusAllowlist.Allows(88, write: true, SmbusDimmGen.Ddr4) && !SmbusDenylist.Denies(88, write: true, SmbusProtocol.BlockData));
		SmbusDeviceHandle smbusDeviceHandle = new SmbusWorld().BindAt(88, new TestSmbusPolicy());
		t.Eq("gv7/block-write-58-31-count32-positive", TxResult.Ok, smbusDeviceHandle.Execute(new SmbusBatch(SmbusOp.WriteBlockData(49, new byte[32]))));
		t.Eq("gv7/block-write-33-refused-shape", TxResult.ShapeRefused, smbusDeviceHandle.Execute(new SmbusBatch(SmbusOp.WriteBlockData(49, new byte[33]))));
	}

	private static void SmbusBatchAndFailures(RgbTest t)
	{
		SmbusOp op = SmbusOp.WriteByteData(16, 1);
		t.Throws<ArgumentException>("batch/fifth-op-argument-exception", () =>
		{
			new SmbusBatch(op, op, op, op, op);
		});
		t.Throws<ArgumentException>("batch/zero-ops-argument-exception", () =>
		{
			new SmbusBatch();
		});
		t.Eq("batch/four-ops-accepted", 4, new SmbusBatch(op, op, op, op).Ops.Count);
		SmbusWorld smbusWorld = new SmbusWorld();
		t.Eq("batch/fifth-op-programming-error-at-core", TxResult.ProgrammingError, smbusWorld.Bus.Run(88, new SmbusOp[5] { op, op, op, op, op }, Span<byte>.Empty, null));
		t.Eq("batch/fifth-op-nothing-issued", 0, smbusWorld.Backend.CallCount);
		SmbusWorld a = new SmbusWorld();
		SmbusDeviceHandle smbusDeviceHandle = a.BindAt(88, new TestSmbusPolicy());
		a.Backend.OnXfer = (int i) =>
		{
			if (i == 2)
			{
				a.Clock.Advance(160L);
			}
		};
		TxResult txResult = smbusDeviceHandle.Execute(new SmbusBatch(SmbusOp.WriteByteData(16, 1), SmbusOp.WriteByteData(17, 2), SmbusOp.WriteByteData(18, 3), SmbusOp.WriteByteData(19, 4)));
		t.Check("abort/160ms-remaining-aborted", txResult == TxResult.Aborted && a.Backend.CallCount == 2, txResult.ToString() + " calls " + a.Backend.CallCount);
		t.Check("abort/device-not-disabled", smbusDeviceHandle.Health != DeviceHealthState.Disabled && a.Bus.HasPermit(88));
		t.Check("abort/mutex-released", a.Mutex.AcquireCalls == 1 && a.Mutex.ReleaseCalls == 1);
		a.Backend.OnXfer = null;
		SmbusWorld ctl = new SmbusWorld();
		SmbusDeviceHandle smbusDeviceHandle2 = ctl.BindAt(88, new TestSmbusPolicy());
		ctl.Backend.OnXfer = (int i) =>
		{
			ctl.Clock.Advance(100L);
		};
		t.Check("abort/positive-control-under-150ms", smbusDeviceHandle2.Execute(new SmbusBatch(SmbusOp.WriteByteData(16, 1), SmbusOp.WriteByteData(17, 2))) == TxResult.Ok && ctl.Backend.CallCount == 2);
		SmbusWorld smbusWorld2 = new SmbusWorld();
		SmbusDeviceHandle smbusDeviceHandle3 = smbusWorld2.BindAt(88, new TestSmbusPolicy());
		smbusWorld2.Backend.FailAt[1] = TxResult.Busy;
		TxResult txResult2 = smbusDeviceHandle3.ReadByteData(16, out var value);
		t.Check("busy/single-retry-succeeds", txResult2 == TxResult.Ok && smbusWorld2.Backend.CallCount == 2 && smbusDeviceHandle3.Health != DeviceHealthState.Disabled);
		SmbusWorld smbusWorld3 = new SmbusWorld();
		SmbusDeviceHandle smbusDeviceHandle4 = smbusWorld3.BindAt(88, new TestSmbusPolicy());
		smbusWorld3.Backend.FailAt[1] = TxResult.Busy;
		smbusWorld3.Backend.FailAt[2] = TxResult.Busy;
		TxResult txResult3 = smbusDeviceHandle4.ReadByteData(16, out value);
		t.Check("busy/no-second-retry-then-disabled", txResult3 == TxResult.Busy && smbusWorld3.Backend.CallCount == 2 && smbusDeviceHandle4.Health == DeviceHealthState.Disabled);
		SmbusWorld smbusWorld4 = new SmbusWorld();
		SmbusDeviceHandle smbusDeviceHandle5 = smbusWorld4.BindAt(88, new TestSmbusPolicy());
		smbusWorld4.Backend.FailAt[1] = TxResult.Timeout;
		TxResult txResult4 = smbusDeviceHandle5.Execute(new SmbusBatch(SmbusOp.WriteByteData(16, 1), SmbusOp.WriteByteData(17, 2)));
		t.Check("disable/io-timeout-disables", txResult4 == TxResult.Timeout && smbusDeviceHandle5.Health == DeviceHealthState.Disabled && smbusWorld4.Backend.CallCount == 1);
		t.Check("disable/permit-removed", !smbusWorld4.Bus.HasPermit(88));
		t.Check("disable/one-log-line", RgbSelftestRunner.Capture.Count("disabled ram:58") == 1);
		t.Check("disable/mutex-released", smbusWorld4.Mutex.AcquireCalls == smbusWorld4.Mutex.ReleaseCalls);
		t.Check("disable/log-after-release", !smbusWorld4.Trace.LogInsideHold());
		TxResult txResult5 = smbusDeviceHandle5.Execute(new SmbusBatch(SmbusOp.WriteByteData(16, 1)));
		TxResult txResult6 = smbusDeviceHandle5.ReadByteData(16, out value);
		t.Check("disable/no-further-traffic", txResult5 == TxResult.NotPermitted && txResult6 == TxResult.DeviceDisabled && smbusWorld4.Backend.CallCount == 1 && RgbSelftestRunner.Capture.Count("disabled ram:58") == 1);
		SmbusWorld smbusWorld5 = new SmbusWorld();
		SmbusDeviceHandle smbusDeviceHandle6 = smbusWorld5.BindAt(88, new TestSmbusPolicy());
		TxResult txResult7 = smbusDeviceHandle6.Execute(new SmbusBatch(SmbusOp.WriteByteData(16, 1)));
		smbusWorld5.Clock.Advance(1000L);
		smbusWorld5.Backend.FailAt[smbusWorld5.Backend.CallCount + 1] = TxResult.BusError;
		TxResult txResult8 = smbusDeviceHandle6.Execute(new SmbusBatch(SmbusOp.WriteByteData(16, 2), SmbusOp.WriteByteData(17, 3)));
		int callCount = smbusWorld5.Backend.CallCount;
		bool flag = smbusDeviceHandle6.TakeFrameDrop(out var retryAtMs);
		t.Check("transient/first-error-frame-dropped-not-disabled", ((txResult7 == TxResult.Ok && txResult8 == TxResult.BusError && callCount == 2 && smbusDeviceHandle6.Health == DeviceHealthState.Active && smbusWorld5.Bus.HasPermit(88)) & flag) && retryAtMs == smbusWorld5.Clock.NowMs + 200, "calls " + callCount + " health " + smbusDeviceHandle6.Health.ToString() + " drop " + flag);
		smbusWorld5.Clock.Advance(100L);
		int callCount2 = smbusWorld5.Backend.CallCount;
		TxResult txResult9 = smbusDeviceHandle6.Execute(new SmbusBatch(SmbusOp.WriteByteData(16, 2)));
		bool flag2 = smbusDeviceHandle6.TakeFrameDrop(out var retryAtMs2);
		t.Check("transient/backoff-no-traffic-and-resend-at-end", ((txResult9 == TxResult.RateLimited && smbusWorld5.Backend.CallCount == callCount2) & flag2) && retryAtMs2 == retryAtMs && smbusDeviceHandle6.Health == DeviceHealthState.Active);
		smbusWorld5.Clock.Advance(1000L);
		TxResult txResult10 = smbusDeviceHandle6.Execute(new SmbusBatch(SmbusOp.WriteByteData(16, 2)));
		bool flag3 = false;
		TxResult txResult11 = TxResult.Ok;
		for (int num = 2; num <= 8; num++)
		{
			smbusWorld5.Clock.Advance(5001L);
			smbusWorld5.Backend.FailAt[smbusWorld5.Backend.CallCount + 1] = ((num % 2 == 0) ? TxResult.Nack : TxResult.Timeout);
			txResult11 = smbusDeviceHandle6.Execute(new SmbusBatch(SmbusOp.WriteByteData(16, (byte)num)));
			if (num == 7)
			{
				flag3 = smbusDeviceHandle6.Health == DeviceHealthState.Active;
			}
		}
		t.Check("transient/eighth-in-60s-disables", ((txResult10 == TxResult.Ok) & flag3) && txResult11 != TxResult.Ok && smbusDeviceHandle6.Health == DeviceHealthState.Disabled && !smbusWorld5.Bus.HasPermit(88) && RgbSelftestRunner.Capture.Count("disabled ram:58") == 1);
		SmbusWorld smbusWorld6 = new SmbusWorld();
		SmbusDeviceHandle smbusDeviceHandle7 = smbusWorld6.BindAt(88, new TestSmbusPolicy());
		smbusDeviceHandle7.Execute(new SmbusBatch(SmbusOp.WriteByteData(16, 1)));
		for (int num2 = 0; num2 < 5; num2++)
		{
			smbusWorld6.Clock.Advance(61000L);
			smbusWorld6.Backend.FailAt[smbusWorld6.Backend.CallCount + 1] = TxResult.BusError;
			smbusDeviceHandle7.Execute(new SmbusBatch(SmbusOp.WriteByteData(16, (byte)num2)));
		}
		t.Check("transient/spaced-errors-never-disable", smbusDeviceHandle7.Health == DeviceHealthState.Active);
		SmbusWorld smbusWorld7 = new SmbusWorld();
		SmbusDeviceHandle[] array = new SmbusDeviceHandle[3]
		{
			smbusWorld7.BindAt(88, new TestSmbusPolicy()),
			smbusWorld7.BindAt(89, new TestSmbusPolicy()),
			smbusWorld7.BindAt(90, new TestSmbusPolicy())
		};
		bool flag4 = false;
		for (int num3 = 0; num3 < 3; num3++)
		{
			smbusWorld7.Backend.FailAt[smbusWorld7.Backend.CallCount + 1] = TxResult.BusError;
			array[num3].ReadByteData(16, out value);
			if (num3 == 1)
			{
				flag4 = smbusWorld7.Bus.Closed;
			}
		}
		t.Check("bus/three-disables-close", smbusWorld7.Bus.Closed && !flag4 && smbusWorld7.Bus.Health.Disabled == 3);
		smbusWorld7.Backend.AddDevice(91);
		int callCount3 = smbusWorld7.Backend.CallCount;
		t.Check("bus/closed-no-traffic", smbusWorld7.Bus.Probe.ReadByteData(91, 67, out value) == TxResult.TransportClosed && smbusWorld7.Backend.CallCount == callCount3);
		SmbusWorld smbusWorld8 = new SmbusWorld();
		SmbusDeviceHandle smbusDeviceHandle8 = smbusWorld8.BindAt(88, new TestSmbusPolicy());
		smbusWorld8.Backend.FailAt[1] = TxResult.ProgrammingError;
		TxResult txResult12 = smbusDeviceHandle8.ReadByteData(16, out value);
		t.Check("bus/programming-error-closes-transport", txResult12 == TxResult.ProgrammingError && smbusWorld8.Bus.Closed);
		SmbusWorld smbusWorld9 = new SmbusWorld();
		SmbusDeviceHandle smbusDeviceHandle9 = smbusWorld9.BindAt(88, new TestSmbusPolicy());
		t.Check("policy/save-shaped-refused", smbusDeviceHandle9.Execute(new SmbusBatch(SmbusOp.WriteByteData(130, 1))) == TxResult.SaveRefused && smbusWorld9.Backend.CallCount == 0 && smbusWorld9.Mutex.AcquireCalls == 0);
		t.Check("policy/register-refused", smbusDeviceHandle9.Execute(new SmbusBatch(SmbusOp.WriteByteData(254, 1))) == TxResult.NotPermitted && smbusWorld9.Backend.CallCount == 0);
		t.Check("policy/positive-control", smbusDeviceHandle9.Execute(new SmbusBatch(SmbusOp.WriteByteData(129, 1))) == TxResult.Ok && smbusWorld9.Backend.CallCount == 1);
		t.Check("policy/refusal-is-not-failure", smbusDeviceHandle9.Health == DeviceHealthState.Active);
	}

	private static void SmbusBindAndHold(RgbTest t)
	{
		SmbusWorld w = new SmbusWorld();
		w.Backend.AddDevice(88);
		w.Bus.BeginDetectionPass();
		t.Throws<InvalidOperationException>("bind/without-evidence-throws", () =>
		{
			w.Bus.Bind(88, new TestSmbusPolicy(), RamCaps, "ram:58");
		});
		w.Bus.Probe.ReadByteData(88, 67, out var value);
		t.Throws<InvalidOperationException>("bind/one-read-throws", () =>
		{
			w.Bus.Bind(88, new TestSmbusPolicy(), RamCaps, "ram:58");
		});
		w.Bus.Probe.ReadByteData(88, 68, out value);
		w.Bus.BeginDetectionPass();
		t.Throws<InvalidOperationException>("bind/evidence-cleared-by-new-pass", () =>
		{
			w.Bus.Bind(88, new TestSmbusPolicy(), RamCaps, "ram:58");
		});
		w.Bus.Probe.ReadByteData(88, 67, out value);
		w.Bus.Probe.ReadByteData(88, 68, out value);
		SmbusDeviceHandle h = null;
		try
		{
			h = w.Bus.Bind(88, new TestSmbusPolicy(), RamCaps, "ram:58");
		}
		catch
		{
		}
		t.Check("bind/two-reads-positive-control", h != null && w.Bus.HasPermit(88));
		t.Throws<InvalidOperationException>("bind/denied-address-throws", () =>
		{
			w.Bus.Bind(80, new TestSmbusPolicy(), RamCaps, "x");
		});
		TxResult txResult = w.Bus.Probe.ReadByteData(90, 67, out value);
		TxResult txResult2 = w.Bus.Probe.ReadByteData(90, 67, out value);
		t.Check("bind/empty-address-nacks", txResult == TxResult.Nack && txResult2 == TxResult.Nack);
		t.Throws<InvalidOperationException>("bind/nack-is-not-evidence", () =>
		{
			w.Bus.Bind(90, new TestSmbusPolicy(), RamCaps, "x");
		});
		if (h != null)
		{
			h.Promote(new TestSmbusPolicy());
			t.Throws<InvalidOperationException>("promote/twice-throws", () =>
			{
				h.Promote(new TestSmbusPolicy());
			});
		}
		SmbusWorld smbusWorld = new SmbusWorld(piix4: false, RgbPolicy.HoldGame);
		smbusWorld.Backend.AddDevice(88);
		t.Check("hold/probe-allowed-in-game", smbusWorld.Bus.Probe.ReadByteData(88, 67, out value) != TxResult.Held && smbusWorld.Mutex.AcquireCalls > 0);
		SmbusWorld smbusWorld2 = new SmbusWorld(piix4: false, RgbPolicy.HoldNoLease);
		SmbusDeviceHandle smbusDeviceHandle = smbusWorld2.BindAt(88, new TestSmbusPolicy());
		SmbusBatch batch = new SmbusBatch(SmbusOp.WriteByteData(16, 1));
		t.Check("hold/promoted-without-burst-held", smbusDeviceHandle.Execute(batch) == TxResult.Held && smbusWorld2.Backend.CallCount == 0);
		t.Check("hold/first-burst-granted", smbusDeviceHandle.BeginBurst(1L) && smbusDeviceHandle.Execute(batch) == TxResult.Ok && smbusWorld2.Backend.CallCount == 1);
		smbusDeviceHandle.EndBurst();
		t.Check("hold/same-revision-no-second-burst", !smbusDeviceHandle.BeginBurst(1L) && smbusDeviceHandle.Execute(batch) == TxResult.Held && smbusWorld2.Backend.CallCount == 1);
		smbusDeviceHandle.EndBurst();
		smbusWorld2.Clock.Advance(1000L);
		t.Check("hold/new-revision-new-burst", smbusDeviceHandle.BeginBurst(2L) && smbusDeviceHandle.Execute(batch) == TxResult.Ok);
		smbusDeviceHandle.EndBurst();
		t.Check("hold/after-end-burst-held", smbusDeviceHandle.Execute(batch) == TxResult.Held);
		SmbusWorld smbusWorld3 = new SmbusWorld();
		SmbusDeviceHandle smbusDeviceHandle2 = smbusWorld3.BindAt(88, new TestSmbusPolicy());
		bool flag = true;
		for (int num = 0; num < 4; num++)
		{
			flag &= smbusDeviceHandle2.Execute(batch) == TxResult.Ok;
		}
		TxResult txResult3 = smbusDeviceHandle2.Execute(batch);
		t.Check("frame/animate-cap-per-second", flag && txResult3 == TxResult.RateLimited && smbusWorld3.Backend.CallCount == 4 && smbusDeviceHandle2.Health == DeviceHealthState.Active && smbusDeviceHandle2.FramesDropped == 1);
		smbusWorld3.Clock.Advance(1000L);
		t.Check("frame/animate-window-slides", smbusDeviceHandle2.Execute(batch) == TxResult.Ok && smbusWorld3.Backend.CallCount == 5);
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
		t.Check("frame/hold-one-per-second", ((flag2 && txResult4 == TxResult.RateLimited) & flag3) && smbusWorld4.Backend.CallCount == 2 && smbusDeviceHandle3.Health == DeviceHealthState.Active);
		SmbusWorld smbusWorld5 = new SmbusWorld();
		SmbusDeviceHandle smbusDeviceHandle4 = smbusWorld5.BindAt(88, new TestSmbusPolicy());
		for (int num2 = 0; num2 < 4; num2++)
		{
			smbusDeviceHandle4.Execute(batch);
		}
		smbusWorld5.Hold.SetPolicy(RgbPolicy.HoldGame);
		bool flag4 = smbusDeviceHandle4.BeginBurst(9L) && smbusDeviceHandle4.Execute(batch) == TxResult.Ok;
		smbusDeviceHandle4.EndBurst();
		t.Check("frame/hold-epoch-entry-not-dropped", flag4 && smbusWorld5.Backend.CallCount == 5);
		SmbusWorld smbusWorld6 = new SmbusWorld();
		SmbusDeviceHandle smbusDeviceHandle5 = smbusWorld6.BindAt(88, new TestSmbusPolicy());
		for (int num3 = 0; num3 < 100; num3++)
		{
			smbusDeviceHandle5.Execute(batch);
		}
		t.Check("frame/runaway-capped-no-trip", smbusWorld6.Backend.CallCount == 4 && smbusDeviceHandle5.Health != DeviceHealthState.Disabled);
	}

	private static void GpuDenyAndAllowlist(RgbTest t)
	{
		t.Check("gv7-gpu/28-passes-7bit", !GpuDenylist.Denies(40));
		t.Check("gv7-gpu/32-48-pass", !GpuDenylist.Denies(50) && !GpuDenylist.Denies(72));
		t.Check("gv7-gpu/50-36-1a-55-denied", GpuDenylist.Denies(80) && GpuDenylist.Denies(54) && GpuDenylist.Denies(26) && GpuDenylist.Denies(85));
		t.Check("gv7-gpu/beyond-7bit-denied", GpuDenylist.Denies(208) && GpuDenylist.Denies(128));
		GpuWorld gpuWorld = new GpuWorld("10DE:1E87:1458:37B2");
		GpuQuad.TryParse("10DE:1E87:1458:37B2", out var q);
		GpuAllowRow row = new GpuAllowRow(q, GpuBusType.Nv, 80, RgbFamily.GigabyteGpu, "fusion2", "fusion2_5zone", 8, 0, "fake");
		TxResult txResult = gpuWorld.G.Run(gpuWorld.FakeEndpoint(row, identity: false), GpuOp.RawWrite(Frame(8, 64)), pair: false, default, Span<byte>.Empty, save: false);
		t.Check("v10/deny-50-zero-calls", txResult == TxResult.Denied && gpuWorld.Backend.CallCount == 0 && gpuWorld.Backend.DeniedCount == 0, txResult.ToString());
		t.Check("v10/deny-50-not-in-allowlist", !GpuAllowlist.IsEnabled(q, GpuBusType.Nv, 80));
		GpuWorld o = new GpuWorld("10DE:2C05:1458:4181");
		GpuAllowRow fake67 = new GpuAllowRow(o.Info.Quad, GpuBusType.Nv, 103, RgbFamily.AsusEneGpu, "ene", "", 0, 0, "fake");
		t.Throws<InvalidOperationException>("v10/67-on-owner-card-for-candidate-throws", () =>
		{
			o.G.ForCandidate(fake67);
		});
		TxResult txResult2 = o.G.Run(o.FakeEndpoint(fake67, identity: true), GpuOp.ReadByte(), pair: false, default, new byte[1], save: false);
		t.Check("v10/67-on-owner-card-refused", txResult2 == TxResult.NotPermitted && o.Backend.CallCount == 0, txResult2.ToString());
		GpuWorld other = new GpuWorld("10DE:2786:1458:40C6");
		t.Throws<InvalidOperationException>("v10/row-of-other-gpu-throws", () =>
		{
			other.G.ForCandidate(o.Row(117));
		});
		t.Check("v10/quick-not-expressible", !Enum.GetNames<GpuOpKind>().Any((string n) => n.Contains("Quick", StringComparison.Ordinal)));
		GpuIdentityChannel gpuIdentityChannel = o.G.ForCandidate(o.Row(117));
		t.Check("v10/raw-write-65-refused", gpuIdentityChannel.Execute(GpuOp.RawWrite(new byte[65])) == TxResult.ShapeRefused && o.Backend.CallCount == 0);
		t.Check("v10/read-33-refused", gpuIdentityChannel.Execute(GpuOp.RawRead(33), new byte[33]) == TxResult.ShapeRefused && o.Backend.CallCount == 0);
		t.Check("v10/multi-family-405a-32-disabled", GpuQuad.TryParse("10DE:2489:1458:405A", out var q405a) && !GpuAllowlist.IsEnabled(q405a, GpuBusType.Nv, 50) && GpuAllowlist.Disabled.Any(((GpuQuad Quad, GpuBusType Bus, byte Addr7, string Reason) d) => d.Quad == q405a && d.Addr7 == 50));
		t.Check("v10/multi-family-405a-62-enabled", GpuAllowlist.IsEnabled(q405a, GpuBusType.Nv, 98));
		t.Check("v10/reserved-08-disabled", GpuQuad.TryParse("10DE:1E81:1458:4004", out var q8) && !GpuAllowlist.IsEnabled(q8, GpuBusType.Nv, 8) && GpuAllowlist.Disabled.Any(((GpuQuad Quad, GpuBusType Bus, byte Addr7, string Reason) d) => d.Quad == q8 && d.Addr7 == 8));
	}

	private static GpuI2cTarget BindBlackwell(GpuWorld w)
	{
		w.Backend.SetRawReply(w.Info.Key, 117, new byte[4] { 1, 1, 1, 0 });
		GpuIdentityChannel gpuIdentityChannel = w.G.ForCandidate(w.Row(117));
		byte[] array = new byte[4];
		gpuIdentityChannel.ExecutePair(GpuOp.RawWrite(Frame(64, 16, 1)), GpuOp.RawRead(4), array);
		return w.G.Bind(gpuIdentityChannel, "nv:" + w.Info.Quad.ToString().ToLowerInvariant() + ":0:75", GpuCaps);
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
				gpuIdentityChannel.Execute(GpuOp.ReadByte(), array2);
			}
			else
			{
				gpuIdentityChannel.Execute(GpuOp.ReadByteData(b), array2);
			}
		}
		return w.G.Bind(gpuIdentityChannel, "dev:" + addr.ToString("x2"), GpuCaps);
	}

	private static GpuI2cTarget BindGigabyteFrame(GpuWorld w, byte addr, int len)
	{
		w.Backend.SetRawReply(w.Info.Key, addr, new byte[4] { 171, 16, 82, 7 });
		GpuIdentityChannel gpuIdentityChannel = w.G.ForCandidate(w.Row(addr));
		gpuIdentityChannel.ExecutePair(GpuOp.RawWrite(Frame(len, 171)), GpuOp.RawRead(4), new byte[4]);
		return w.G.Bind(gpuIdentityChannel, "gb:" + addr.ToString("x2"), GpuCaps);
	}

	private static void GpuSaves(RgbTest t)
	{
		GpuWorld gpuWorld = new GpuWorld("10DE:2C05:1458:4181");
		GpuI2cTarget gpuI2cTarget = BindBlackwell(gpuWorld);
		t.Eq("v8/owner-identity-then-bind", DeviceHealthState.Identified, gpuI2cTarget.Health);
		int callCount = gpuWorld.Backend.CallCount;
		GpuOp op = GpuOp.RawWrite(Frame(64, 19, 1));
		t.Check("v10/save-ordinary-path-refused", gpuI2cTarget.Execute(in op) == TxResult.SaveRefused && gpuWorld.Backend.CallCount == callCount);
		UserSaveToken token = new UserSaveToken(gpuI2cTarget.DeviceId);
		t.Check("v10/savewrite-passes-once", gpuI2cTarget.SaveWrite(token, in op) == TxResult.Ok && gpuWorld.Backend.CallCount == callCount + 1);
		gpuWorld.Clock.Advance(5000L);
		t.Check("v10/savewrite-refused-at-5s", gpuI2cTarget.SaveWrite(token, in op) == TxResult.RateLimited && gpuWorld.Backend.CallCount == callCount + 1);
		gpuWorld.Clock.Advance(56001L);
		t.Check("v10/savewrite-allowed-at-61s", gpuI2cTarget.SaveWrite(token, in op) == TxResult.Ok && gpuWorld.Backend.CallCount == callCount + 2);
		t.Check("v10/savewrite-wrong-device-token", gpuI2cTarget.SaveWrite(new UserSaveToken("other"), in op) == TxResult.NotPermitted);
		t.Check("v10/owner-colour-frame-positive-control", gpuI2cTarget.Execute(GpuOp.RawWrite(Frame(64, 18, 1))) == TxResult.Ok);
		GpuWorld gpuWorld2 = new GpuWorld("10DE:2684:1462:5102");
		GpuI2cTarget gpuI2cTarget2 = BindRegisterFamily(gpuWorld2, 104, 34);
		int callCount2 = gpuWorld2.Backend.CallCount;
		t.Check("v10/msi-v2-3f-refused", gpuI2cTarget2.Execute(GpuOp.WriteByteData(63, 0)) == TxResult.SaveRefused && gpuWorld2.Backend.CallCount == callCount2);
		t.Check("v10/savewrite-non-save-refused", gpuI2cTarget2.SaveWrite(new UserSaveToken(gpuI2cTarget2.DeviceId), GpuOp.WriteByteData(34, 19)) == TxResult.NotPermitted);
		t.Check("v10/msi-v2-mode-positive-control", gpuI2cTarget2.Execute(GpuOp.WriteByteData(34, 19)) == TxResult.Ok);
		GpuI2cTarget gpuI2cTarget3 = BindRegisterFamily(new GpuWorld("10DE:1B81:1462:3306"), 104, 34);
		t.Check("v10/msi-v1-3f-refused", gpuI2cTarget3.Execute(GpuOp.WriteByteData(63, 1)) == TxResult.SaveRefused);
		GpuI2cTarget gpuI2cTarget4 = BindRegisterFamily(new GpuWorld("10DE:1B06:1043:85E4"), 41, 32, 33);
		t.Check("v10/aura-0e-refused", gpuI2cTarget4.Execute(GpuOp.WriteByteData(14, 1)) == TxResult.SaveRefused);
		t.Check("v10/aura-colour-positive-control", gpuI2cTarget4.Execute(GpuOp.WriteByteData(4, byte.MaxValue)) == TxResult.Ok);
		GpuI2cTarget gpuI2cTarget5 = BindGigabyteFrame(new GpuWorld("10DE:2786:1458:40C6"), 113, 8);
		t.Check("v10/fusion2-aa-refused", gpuI2cTarget5.Execute(GpuOp.RawWrite(Frame(8, 170))) == TxResult.SaveRefused);
		t.Check("v10/fusion2-colour-positive-control", gpuI2cTarget5.Execute(GpuOp.RawWrite(Frame(8, 64))) == TxResult.Ok);
		GpuI2cTarget gpuI2cTarget6 = BindGigabyteFrame(new GpuWorld("10DE:1B06:1458:374C"), 71, 4);
		t.Check("v10/fusion1-aa-refused", gpuI2cTarget6.Execute(GpuOp.RawWrite(Frame(4, 170))) == TxResult.SaveRefused);
		GpuWorld gpuWorld3 = new GpuWorld("10DE:2203:1043:8870");
		GpuI2cTarget gpuI2cTarget7 = BindRegisterFamily(gpuWorld3, 103, 255, 160, 161, 162, 163, 164, 165, 166, 167, 168, 169, 170, 171, 172, 173, 174, 175);
		int callCount3 = gpuWorld3.Backend.CallCount;
		t.Check("v10/ene-save-pair-refused-zero-calls", gpuI2cTarget7.ExecutePair(GpuOp.WriteWordData(0, 41088), GpuOp.WriteByteData(1, 170)) == TxResult.SaveRefused && gpuWorld3.Backend.CallCount == callCount3);
		t.Check("v10/ene-apply-pair-allowed-two-calls", gpuI2cTarget7.ExecutePair(GpuOp.WriteWordData(0, 41088), GpuOp.WriteByteData(1, 1)) == TxResult.Ok && gpuWorld3.Backend.CallCount == callCount3 + 2);
		t.Check("v10/ene-block-spanning-80a0-refused", gpuI2cTarget7.ExecutePair(GpuOp.WriteWordData(0, 40576), GpuOp.WriteSmbusBlock(3, new byte[3] { 1, 2, 3 })) == TxResult.SaveRefused);
		t.Check("v10/ene-block-before-80a0-positive-control", gpuI2cTarget7.ExecutePair(GpuOp.WriteWordData(0, 129), GpuOp.WriteSmbusBlock(3, new byte[3] { 1, 2, 3 })) == TxResult.Ok);
		t.Check("ene/80f9-address-register-hard-denied", gpuI2cTarget7.ExecutePair(GpuOp.WriteWordData(0, 63872), GpuOp.WriteByteData(1, 16)) == TxResult.NotPermitted);
	}

	private static void GpuShapes(RgbTest t)
	{
		GpuWorld gpuWorld = new GpuWorld("10DE:2684:1462:5102");
		GpuI2cTarget gpuI2cTarget = BindRegisterFamily(gpuWorld, 104, 34);
		t.Check("v10/shape-raw64-on-msi-v2-refused", gpuI2cTarget.Execute(GpuOp.RawWrite(new byte[64])) == TxResult.ShapeRefused);
		t.Check("v12/msi-v2-colour-block-3", gpuI2cTarget.Execute(GpuOp.WriteI2cBlock(39, new byte[3] { 0, 128, 255 })) == TxResult.Ok);
		t.Check("v12/msi-v2-colour-block-4-refused", gpuI2cTarget.Execute(GpuOp.WriteI2cBlock(39, new byte[4])) == TxResult.ShapeRefused);
		List<(GpuBusKey Key, byte Addr, GpuOpKind Kind, byte Reg, byte[] Data, int ReadLen)> calls = gpuWorld.Backend.Calls;
		(GpuBusKey, byte, GpuOpKind, byte, byte[], int) tuple = calls[calls.Count - 1];
		t.Check("v12/msi-v2-bytes-bgr", tuple.Item3 == GpuOpKind.WriteI2cBlock && tuple.Item4 == 39 && RgbTest.ToHex(tuple.Item5) == "00 80 FF");
		GpuI2cTarget gpuI2cTarget2 = BindBlackwell(new GpuWorld("10DE:2C05:1458:4181"));
		t.Check("v10/shape-register-write-on-blackwell-refused", gpuI2cTarget2.Execute(GpuOp.WriteByteData(18, 1)) == TxResult.ShapeRefused);
		GpuI2cTarget gpuI2cTarget3 = BindGigabyteFrame(new GpuWorld("10DE:2786:1458:40C6"), 113, 8);
		t.Check("v10/shape-fusion2-raw4-refused", gpuI2cTarget3.Execute(GpuOp.RawWrite(Frame(4, 64))) == TxResult.ShapeRefused);
		GpuWorld gpuWorld2 = new GpuWorld("10DE:1B06:1458:374C");
		gpuWorld2.Backend.SetRawReply(gpuWorld2.Info.Key, 71, new byte[4] { 171, 16, 0, 0 });
		GpuIdentityChannel gpuIdentityChannel = gpuWorld2.G.ForCandidate(gpuWorld2.Row(71));
		t.Check("v9/framing-b-bytewise-refused", gpuIdentityChannel.Execute(GpuOp.RawWrite(new byte[1] { 171 })) == TxResult.ShapeRefused && gpuWorld2.Backend.CallCount == 0);
		t.Check("v9/framing-a-accepted", gpuIdentityChannel.ExecutePair(GpuOp.RawWrite(Frame(4, 171)), GpuOp.RawRead(4), new byte[4]) == TxResult.Ok && gpuWorld2.Backend.CallCount == 2);
		t.Check("identity/gigabyte-non-query-frame-refused", gpuIdentityChannel.Execute(GpuOp.RawWrite(Frame(4, 64))) == TxResult.NotPermitted);
		GpuI2cTarget gpuI2cTarget4 = BindRegisterFamily(new GpuWorld("10DE:2203:1043:8870"), 103, 255, 160, 161, 162, 163, 164, 165, 166, 167, 168, 169, 170, 171, 172, 173, 174, 175);
		t.Check("v10/ene-block-count4-refused", gpuI2cTarget4.ExecutePair(GpuOp.WriteWordData(0, 129), GpuOp.WriteSmbusBlock(3, new byte[4])) == TxResult.ShapeRefused);
	}

	private static void GpuIsolationAndEne(RgbTest t)
	{
		GpuWorld w = new GpuWorld("10DE:2C02:1458:4176");
		w.Backend.SetRawReply(w.Info.Key, 113, new byte[4] { 171, 16, 82, 7 });
		GpuIdentityChannel x = w.G.ForCandidate(w.Row(117));
		w.Backend.StatusNext[(w.Info.Key, 117)] = new Queue<int>(new int[1] { -1 });
		TxResult txResult = x.ExecutePair(GpuOp.RawWrite(Frame(64, 16, 1)), GpuOp.RawRead(4), new byte[4]);
		int num = w.Backend.CallsTo(117);
		TxResult txResult2 = x.Execute(GpuOp.RawRead(4), new byte[4]);
		t.Check("v11/unknown-failure-rejected", txResult == TxResult.BusError && x.State == DeviceHealthState.Rejected && num == 1 && txResult2 == TxResult.DeviceDisabled && w.Backend.CallsTo(117) == 1);
		t.Eq("v11/unknown-failure-one-log-line", 1, RgbSelftestRunner.Capture.Count("reject nv:10de:2c02:1458:4176:75"));
		t.Throws<InvalidOperationException>("v11/rejected-cannot-bind", () =>
		{
			w.G.Bind(x, "x", GpuCaps);
		});
		GpuIdentityChannel y = w.G.ForCandidate(w.Row(113));
		TxResult txResult3 = y.ExecutePair(GpuOp.RawWrite(Frame(8, 171)), GpuOp.RawRead(4), new byte[4]);
		t.Check("v11/other-candidate-continues", txResult3 == TxResult.Ok && y.HasEvidence);
		GpuI2cTarget gpuI2cTarget = w.G.Bind(y, "nv:y", GpuCaps);
		w.Backend.StatusNext[(w.Info.Key, 113)] = new Queue<int>(new int[1] { -5 });
		int num2 = w.Backend.CallsTo(113);
		TxResult txResult4 = gpuI2cTarget.Execute(GpuOp.RawWrite(Frame(8, 64)));
		t.Check("v11/active-failure-disabled", txResult4 == TxResult.BusError && gpuI2cTarget.Health == DeviceHealthState.Disabled && w.Backend.CallsTo(113) == num2 + 1);
		t.Check("v11/no-retry-after-disable", gpuI2cTarget.Execute(GpuOp.RawWrite(Frame(8, 64))) == TxResult.DeviceDisabled && w.Backend.CallsTo(113) == num2 + 1 && RgbSelftestRunner.Capture.Count("disabled nv:y") == 1);
		t.Throws<InvalidOperationException>("bind/channel-consumed", () =>
		{
			w.G.Bind(y, "again", GpuCaps);
		});
		GpuWorld gpuWorld = new GpuWorld("10DE:2C02:1458:4176");
		gpuWorld.Backend.SetRawReply(gpuWorld.Info.Key, 113, new byte[4] { 171, 16, 82, 7 });
		GpuIdentityChannel gpuIdentityChannel = gpuWorld.G.ForCandidate(gpuWorld.Row(113));
		gpuIdentityChannel.ExecutePair(GpuOp.RawWrite(Frame(8, 171)), GpuOp.RawRead(4), new byte[4]);
		GpuI2cTarget gpuI2cTarget2 = gpuWorld.G.Bind(gpuIdentityChannel, "nv:t", GpuCaps);
		int num3 = RgbSelftestRunner.Capture.Count("gpu i2c: transient ");
		TxResult txResult5 = gpuI2cTarget2.Execute(GpuOp.RawWrite(Frame(8, 64)));
		gpuWorld.Clock.Advance(1000L);
		gpuWorld.Backend.StatusNext[(gpuWorld.Info.Key, 113)] = new Queue<int>(new int[1] { -5 });
		TxResult txResult6 = gpuI2cTarget2.Execute(GpuOp.RawWrite(Frame(8, 65)));
		bool flag = ((IRgbFrameDropSource)gpuI2cTarget2).TakeFrameDrop(out long retryAtMs);
		t.Check("gpu-transient/first-error-dropped-not-disabled", ((txResult5 == TxResult.Ok && txResult6 == TxResult.BusError && gpuI2cTarget2.Health == DeviceHealthState.Active) & flag) && retryAtMs == gpuWorld.Clock.NowMs + 200, "health " + gpuI2cTarget2.Health);
		gpuWorld.Clock.Advance(100L);
		int num4 = gpuWorld.Backend.CallsTo(113);
		TxResult txResult7 = gpuI2cTarget2.Execute(GpuOp.RawWrite(Frame(8, 66)));
		t.Check("gpu-transient/backoff-no-traffic", txResult7 == TxResult.RateLimited && gpuWorld.Backend.CallsTo(113) == num4 && ((IRgbFrameDropSource)gpuI2cTarget2).TakeFrameDrop(out long retryAtMs2) && retryAtMs2 == retryAtMs);
		bool flag2 = false;
		for (int num5 = 2; num5 <= 8; num5++)
		{
			gpuWorld.Clock.Advance(5001L);
			gpuWorld.Backend.StatusNext[(gpuWorld.Info.Key, 113)] = new Queue<int>(new int[1] { -5 });
			gpuI2cTarget2.Execute(GpuOp.RawWrite(Frame(8, (byte)(64 + num5))));
			if (num5 == 7)
			{
				flag2 = gpuI2cTarget2.Health == DeviceHealthState.Active;
			}
		}
		t.Check("gpu-transient/eighth-in-60s-disables", flag2 && gpuI2cTarget2.Health == DeviceHealthState.Disabled && RgbSelftestRunner.Capture.Count("disabled nv:t") == 1);
		t.Eq("gpu-transient/error-burst-one-detail", num3 + 1, RgbSelftestRunner.Capture.Count("gpu i2c: transient "));
		GpuWorld gpuWorld2 = new GpuWorld("10DE:2203:1043:8870");
		byte[] array = gpuWorld2.Backend.SetRegisters(gpuWorld2.Info.Key, 103);
		for (int num6 = 0; num6 < 16; num6++)
		{
			array[160 + num6] = (byte)num6;
		}
		GpuIdentityChannel gpuIdentityChannel2 = gpuWorld2.G.ForCandidate(gpuWorld2.Row(103));
		byte[] array2 = new byte[1];
		bool flag3 = gpuIdentityChannel2.Execute(GpuOp.ReadByte(), array2) == TxResult.Ok;
		for (int num7 = 0; num7 < 16; num7++)
		{
			flag3 &= gpuIdentityChannel2.Execute(GpuOp.ReadByteData((byte)(160 + num7)), array2) == TxResult.Ok && array2[0] == num7;
		}
		t.Check("v3/ene-stage-a-17-calls-no-writes", flag3 && gpuWorld2.Backend.CallCount == 17 && gpuWorld2.Backend.Calls.All(((GpuBusKey Key, byte Addr, GpuOpKind Kind, byte Reg, byte[] Data, int ReadLen) c) =>
		{
			GpuOpKind item = c.Kind;
			return (uint)item <= 1u;
		}));
		t.Check("v10/ene-pointer-in-unknown-refused", gpuIdentityChannel2.Execute(GpuOp.WriteWordData(0, 8320)) == TxResult.NotPermitted && gpuIdentityChannel2.ExecutePair(GpuOp.WriteWordData(0, 8320), GpuOp.ReadByteData(129), array2) == TxResult.NotPermitted && gpuWorld2.Backend.CallCount == 17);
		t.Check("ene/fallback-not-armed-refused", gpuIdentityChannel2.Execute(GpuOp.ReadByteData(0), array2) == TxResult.NotPermitted);
		GpuI2cTarget gpuI2cTarget3 = gpuWorld2.G.Bind(gpuIdentityChannel2, "nv:ene", GpuCaps);
		int callCount = gpuWorld2.Backend.CallCount;
		t.Check("ene/bare-data-op-refused", gpuI2cTarget3.Execute(GpuOp.WriteByteData(1, 1)) == TxResult.NotPermitted && gpuI2cTarget3.Execute(GpuOp.ReadByteData(129), array2) == TxResult.NotPermitted && gpuWorld2.Backend.CallCount == callCount);
		t.Check("ene/bare-pointer-refused", gpuI2cTarget3.Execute(GpuOp.WriteWordData(0, 8320)) == TxResult.NotPermitted);
		t.Check("ene/pair-accepted", gpuI2cTarget3.ExecutePair(GpuOp.WriteWordData(0, 8320), GpuOp.ReadByteData(129), array2) == TxResult.Ok && gpuWorld2.Backend.CallCount == callCount + 2);
		List<(GpuBusKey Key, byte Addr, GpuOpKind Kind, byte Reg, byte[] Data, int ReadLen)> calls = gpuWorld2.Backend.Calls;
		(GpuBusKey, byte, GpuOpKind, byte, byte[], int) tuple = calls[calls.Count - 2];
		t.Check("v4/ene-pointer-bytes-80-20", tuple.Item3 == GpuOpKind.WriteWordData && tuple.Item4 == 0 && RgbTest.ToHex(tuple.Item5) == "80 20");
		GpuWorld gpuWorld3 = new GpuWorld("10DE:2203:1043:8870");
		byte[] array3 = gpuWorld3.Backend.SetRegisters(gpuWorld3.Info.Key, 103);
		for (int num8 = 0; num8 < 16; num8++)
		{
			array3[160 + num8] = (byte)num8;
		}
		gpuWorld3.Backend.StatusNext[(gpuWorld3.Info.Key, 103)] = new Queue<int>(new int[1] { -1 });
		GpuIdentityChannel gpuIdentityChannel3 = gpuWorld3.G.ForCandidate(gpuWorld3.Row(103));
		TxResult txResult8 = gpuIdentityChannel3.Execute(GpuOp.ReadByte(), array2);
		TxResult txResult9 = gpuIdentityChannel3.Execute(GpuOp.ReadByteData(0), array2);
		bool flag4 = true;
		for (int num9 = 0; num9 < 16; num9++)
		{
			flag4 &= gpuIdentityChannel3.Execute(GpuOp.ReadByteData((byte)(160 + num9)), array2) == TxResult.Ok;
		}
		t.Check("v3/ene-fallback-18-calls", ((txResult8 == TxResult.BusError && txResult9 == TxResult.Ok) & flag4) && gpuWorld3.Backend.CallCount == 18 && gpuIdentityChannel3.State == DeviceHealthState.Unknown && gpuIdentityChannel3.HasEvidence);
		t.Check("ene/fallback-only-once", gpuIdentityChannel3.Execute(GpuOp.ReadByteData(0), array2) == TxResult.NotPermitted && gpuIdentityChannel3.Execute(GpuOp.ReadByte(), array2) == TxResult.NotPermitted);
		GpuWorld gpuWorld4 = new GpuWorld("10DE:2203:1043:8870");
		gpuWorld4.Backend.StatusNext[(gpuWorld4.Info.Key, 103)] = new Queue<int>(new int[2] { -1, -1 });
		GpuIdentityChannel gpuIdentityChannel4 = gpuWorld4.G.ForCandidate(gpuWorld4.Row(103));
		gpuIdentityChannel4.Execute(GpuOp.ReadByte(), array2);
		gpuIdentityChannel4.Execute(GpuOp.ReadByteData(0), array2);
		t.Check("v3/ene-both-presence-fail-rejected", gpuIdentityChannel4.State == DeviceHealthState.Rejected && gpuWorld4.Backend.CallCount == 2 && gpuIdentityChannel4.Execute(GpuOp.ReadByteData(160), array2) == TxResult.DeviceDisabled && gpuWorld4.Backend.CallCount == 2);
		GpuWorld nb = new GpuWorld("10DE:2C05:1458:4181");
		GpuIdentityChannel nch = nb.G.ForCandidate(nb.Row(117));
		t.Throws<InvalidOperationException>("bind/gpu-without-evidence-throws", () =>
		{
			nb.G.Bind(nch, "x", GpuCaps);
		});
	}

	private static void GpuHoldAndSpacing(RgbTest t)
	{
		GpuWorld gpuWorld = new GpuWorld("10DE:2C05:1458:4181");
		GpuI2cTarget gpuI2cTarget = BindBlackwell(gpuWorld);
		gpuI2cTarget.MinSpacingMs = 120;
		GpuOp op = GpuOp.RawWrite(Frame(64, 18, 1));
		int callCount = gpuWorld.Backend.CallCount;
		t.Check("spacing/blackwell-first-write", gpuI2cTarget.Execute(in op) == TxResult.Ok && gpuWorld.Backend.CallCount == callCount + 1);
		gpuWorld.Clock.Advance(119L);
		t.Check("spacing/blackwell-119ms-dropped", gpuI2cTarget.Execute(in op) == TxResult.RateLimited && gpuWorld.Backend.CallCount == callCount + 1);
		gpuWorld.Clock.Advance(1L);
		t.Check("spacing/blackwell-120ms-passes", gpuI2cTarget.Execute(in op) == TxResult.Ok && gpuWorld.Backend.CallCount == callCount + 2);
		t.Check("spacing/reads-not-spaced", gpuI2cTarget.Execute(GpuOp.RawRead(4), new byte[4]) == TxResult.Ok);
		gpuWorld.Hold.SetPolicy(RgbPolicy.HoldGame);
		int callCount2 = gpuWorld.Backend.CallCount;
		gpuWorld.Clock.Advance(500L);
		t.Check("gpu-hold/no-burst-held", gpuI2cTarget.Execute(in op) == TxResult.Held && gpuWorld.Backend.CallCount == callCount2);
		t.Check("gpu-hold/one-burst", gpuI2cTarget.BeginBurst(7L) && gpuI2cTarget.Execute(in op) == TxResult.Ok);
		gpuI2cTarget.EndBurst();
		t.Check("gpu-hold/second-burst-same-rev-held", !gpuI2cTarget.BeginBurst(7L));
		GpuWorld gpuWorld2 = new GpuWorld("10DE:2786:1458:40C6");
		gpuWorld2.Hold.SetPolicy(RgbPolicy.HoldGame);
		GpuIdentityChannel gpuIdentityChannel = gpuWorld2.G.ForCandidate(gpuWorld2.Row(113));
		t.Check("gpu-hold/identity-allowed-in-game", gpuIdentityChannel.ExecutePair(GpuOp.RawWrite(Frame(8, 171)), GpuOp.RawRead(4), new byte[4]) != TxResult.Held && gpuWorld2.Backend.CallCount > 0);
		GpuI2cTarget gpuI2cTarget2 = BindGigabyteFrame(new GpuWorld("10DE:2786:1458:40C6"), 113, 8);
		int num = 0;
		for (int i = 0; i < 120; i++)
		{
			if (gpuI2cTarget2.Execute(GpuOp.RawRead(4), new byte[4]) == TxResult.Ok)
			{
				num++;
			}
		}
		t.Check("gpu-rate/100-calls-per-second", num == 98, "passed " + num);
	}

	private static (SimHidBackend B, HidPort P, HoldGate H, FakeClock C, RgbTrace T) HidWorld(RgbPolicy policy = RgbPolicy.Animate)
	{
		RgbTrace rgbTrace = new RgbTrace();
		FakeClock fakeClock = new FakeClock(1000000L);
		HoldGate holdGate = new HoldGate();
		holdGate.SetPolicy(policy);
		HidCandidate info = new HidCandidate("\\\\?\\hid#vid_0b05&pid_19af&mi_02#sim", 2821, 6575, 2, 65394, 161, 65, 65, 65, "{c}", "S1");
		SimHidBackend simHidBackend = new SimHidBackend(rgbTrace, info);
		HidPort item = new HidPort(simHidBackend, new TestHidPolicy(active: false), holdGate, fakeClock, "aura:19af:0");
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
		t.Check("hid/identity-policy-refuses-stream-zero-sends", p.Send(HidReportKind.Output, Rep(64)) == TxResult.NotPermitted && simHidBackend.SendCount == 0);
		t.Throws<InvalidOperationException>("hid/promote-without-evidence-throws", () =>
		{
			p.Promote(new TestHidPolicy(active: true), UsbCaps);
		});
		t.Check("hid/send-alone-is-not-exchange", p.Send(HidReportKind.Output, Rep(130)) == TxResult.Ok && p.IdentityExchanges == 0);
		t.Throws<InvalidOperationException>("hid/promote-after-send-only-throws", () =>
		{
			p.Promote(new TestHidPolicy(active: true), UsbCaps);
		});
		p.Send(HidReportKind.Output, Rep(176));
		simHidBackend.InputQueue.Enqueue(Frame(65, 236, 2, 65, 85, 76, 65));
		simHidBackend.InputQueue.Enqueue(Frame(65, 236, 48, 0, 0, 30));
		byte[] array = new byte[65];
		TxResult txResult = p.ReadMatching(array, (ReadOnlySpan<byte> r) => r.Length > 1 && r[0] == 236 && r[1] == 48, 500, 4, out var count);
		t.Check("gv4/foreign-reply-discarded-ec30-accepted", txResult == TxResult.Ok && count == 65 && array[1] == 48 && array[4] == 30 && simHidBackend.InputQueue.Count == 0);
		TxResult txResult2 = p.ReadMatching(array, (ReadOnlySpan<byte> r) => r[1] == 48, 500, 4, out var count2);
		t.Check("gv4/no-reply-timeout-not-failure", txResult2 == TxResult.Timeout && p.Health == DeviceHealthState.Unknown);
		p.Promote(new TestHidPolicy(active: true), UsbCaps);
		t.Check("hid/promote-after-exchange", p.Promoted && p.Health == DeviceHealthState.Identified);
		t.Throws<InvalidOperationException>("hid/promote-twice-throws", () =>
		{
			p.Promote(new TestHidPolicy(active: true), UsbCaps);
		});
		t.Check("hid/active-policy-frozen-identity-now-refused", p.Send(HidReportKind.Output, Rep(130)) == TxResult.NotPermitted);
		int sendCount = simHidBackend.SendCount;
		t.Check("hid/save-shaped-refused-zero-sends", p.Send(HidReportKind.Output, Rep(63)) == TxResult.SaveRefused && simHidBackend.SendCount == sendCount);
		t.Check("hid/over-caps-length-refused", p.Send(HidReportKind.Output, Frame(66, 236, 64)) == TxResult.ShapeRefused && simHidBackend.SendCount == sendCount);
		t.Check("hid/stream-positive-control", p.Send(HidReportKind.Output, Rep(64)) == TxResult.Ok && p.Health == DeviceHealthState.Active);
		var (b, hidPort, _, fakeClock, _) = HidWorld();
		Identify(b, hidPort);
		hidPort.Promote(new TestHidPolicy(active: true), UsbCaps);
		int num = 0;
		for (int num2 = 0; num2 < 31; num2++)
		{
			if (hidPort.Send(HidReportKind.Output, Rep(64)) == TxResult.Ok)
			{
				num++;
			}
		}
		t.Check("hid-rate/stream-30-per-second", num == 30 && hidPort.Send(HidReportKind.Output, Rep(64)) == TxResult.RateLimited, "ok " + num);
		int num3 = 0;
		for (int num4 = 0; num4 < 11; num4++)
		{
			if (hidPort.Send(HidReportKind.Output, Rep(53)) == TxResult.Ok)
			{
				num3++;
			}
		}
		t.Eq("hid-rate/config-10-per-second", 10, num3);
		fakeClock.Advance(1000L);
		t.Check("hid-rate/recovers-after-1s", hidPort.Send(HidReportKind.Output, Rep(64)) == TxResult.Ok);
		fakeClock.Advance(1000L);
		bool flag = hidPort.BeginBurst(1L);
		int num5 = 0;
		for (int num6 = 0; num6 < 40; num6++)
		{
			if (hidPort.Send(HidReportKind.Output, Rep(64)) == TxResult.Ok)
			{
				num5++;
			}
		}
		hidPort.EndBurst();
		t.Check("hid-rate/one-frame-many-packets", flag && num5 == 40, "sent " + num5);
		var (simHidBackend2, hidPort2, holdGate, _, _) = HidWorld(RgbPolicy.HoldNoLease);
		Identify(simHidBackend2, hidPort2);
		hidPort2.Promote(new TestHidPolicy(active: true), UsbCaps);
		int sendCount2 = simHidBackend2.SendCount;
		t.Check("hid-hold/no-burst-held", hidPort2.Send(HidReportKind.Output, Rep(64)) == TxResult.Held && simHidBackend2.SendCount == sendCount2);
		t.Check("hid-hold/burst-once", hidPort2.BeginBurst(5L) && hidPort2.Send(HidReportKind.Output, Rep(64)) == TxResult.Ok);
		hidPort2.EndBurst();
		t.Check("hid-hold/same-rev-refused", !hidPort2.BeginBurst(5L) && hidPort2.Send(HidReportKind.Output, Rep(64)) == TxResult.Held);
		holdGate.SetPolicy(RgbPolicy.HoldGame);
		t.Check("hid-hold/epoch-change-new-burst", hidPort2.BeginBurst(5L));
		hidPort2.EndBurst();
		var (simHidBackend3, hidPort3, _, _, _) = HidWorld(RgbPolicy.HoldGame);
		t.Check("hid-hold/identity-allowed-in-game", hidPort3.Send(HidReportKind.Output, Rep(130)) != TxResult.Held && simHidBackend3.SendCount == 1);
		var (simHidBackend4, hidPort4, _, _, _) = HidWorld();
		Identify(simHidBackend4, hidPort4);
		hidPort4.Promote(new TestHidPolicy(active: true), UsbCaps);
		simHidBackend4.FailAll = true;
		t.Check("hid-fail/write-failure-disables", hidPort4.Send(HidReportKind.Output, Rep(64)) == TxResult.BusError && hidPort4.Health == DeviceHealthState.Disabled);
		simHidBackend4.FailAll = false;
		t.Check("hid-fail/disabled-no-sends", hidPort4.Send(HidReportKind.Output, Rep(64)) == TxResult.DeviceDisabled);
		var (simHidBackend5, hidPort5, _, _, _) = HidWorld();
		Identify(simHidBackend5, hidPort5);
		hidPort5.Promote(new TestHidPolicy(active: true), UsbCaps);
		hidPort5.LostWindow = true;
		simHidBackend5.FailAll = true;
		hidPort5.Send(HidReportKind.Output, Rep(64));
		t.Eq("hid-fail/lost-window-marks-lost", DeviceHealthState.Lost, hidPort5.Health);
		(SimHidBackend B, HidPort P, HoldGate H, FakeClock C, RgbTrace T) tuple7 = HidWorld();
		SimHidBackend item = tuple7.B;
		HidPort item2 = tuple7.P;
		item.FeatureResponder = (byte[] req) => Frame(64, 82, 1);
		item.FeatureCountPlusOne = true;
		byte[] array2 = new byte[64];
		array2[0] = 82;
		TxResult feature = item2.GetFeature(array2, out var count3);
		t.Check("hid-feature/n-plus-one-reported", feature == TxResult.Ok && count3 == 65 && item2.IdentityExchanges == 1);
		byte[] array3 = new byte[64];
		array3[0] = 80;
		t.Check("hid-feature/request-checked-by-policy", item2.GetFeature(array3, out count2) == TxResult.NotPermitted && item.FeatureGetLog.Count == 1);
	}

	private static void Units(RgbTest t)
	{
		HoldGate holdGate = new HoldGate();
		t.Eq("holdgate/default-hold-no-lease", RgbPolicy.HoldNoLease, holdGate.Policy);
		long epoch = holdGate.Epoch;
		holdGate.SetPolicy(RgbPolicy.HoldNoLease);
		t.Eq("holdgate/same-policy-no-epoch", epoch, holdGate.Epoch);
		holdGate.SetPolicy(RgbPolicy.Animate);
		t.Eq("holdgate/change-bumps-epoch", epoch + 1, holdGate.Epoch);
		t.Check("holdgate/animate-always-burst", holdGate.TryBeginBurst("d", 1L) && holdGate.TryBeginBurst("d", 1L));
		t.Check("holdgate/detection-allowed-animate-and-nolease", holdGate.DetectionAllowed);
		holdGate.SetPolicy(RgbPolicy.HoldGame);
		t.Check("holdgate/detection-allowed-in-game", holdGate.DetectionAllowed);
		t.Check("holdgate/hold-once-per-device-rev-epoch", holdGate.TryBeginBurst("d", 1L) && !holdGate.TryBeginBurst("d", 1L) && holdGate.TryBeginBurst("e", 1L) && holdGate.TryBeginBurst("d", 2L));
		holdGate.SetPolicy(RgbPolicy.HoldNoLease);
		t.Check("holdgate/new-epoch-new-burst", holdGate.TryBeginBurst("d", 2L));
		RateGate rateGate = new RateGate(100, 0);
		t.Check("rategate/min-interval", rateGate.TryPass(0L) && !rateGate.TryPass(50L) && rateGate.TryPass(100L));
		RateGate rateGate2 = new RateGate(0, 3);
		t.Check("rategate/per-second-drops-never-queues", rateGate2.TryPass(0L) && rateGate2.TryPass(1L) && rateGate2.TryPass(2L) && !rateGate2.TryPass(3L) && rateGate2.Dropped == 1 && rateGate2.TryPass(1000L));
		RateGate rateGate3 = new RateGate(0, 1);
		for (int i = 0; i < 20; i++)
		{
			rateGate3.TryPass(i);
		}
		bool flag = !rateGate3.Tripped;
		rateGate3.TryPass(20L);
		t.Check("rategate/governor-trip-over-2x-budget", flag && rateGate3.Tripped);
		RateGate rateGate4 = new RateGate(0, 1);
		for (int j = 0; j < 20; j++)
		{
			rateGate4.TryPass(j * 1000);
		}
		t.Check("rategate/no-trip-at-budget", !rateGate4.Tripped);
		BusHealth busHealth = new BusHealth();
		RgbLog.ResetLatchesForTest();
		RgbSelftestRunner.Capture.Clear();
		DeviceHealth deviceHealth = new DeviceHealth("unit:1", busHealth);
		deviceHealth.Fail(TxResult.Nack, "x");
		t.Check("health/unknown-failure-rejected", deviceHealth.State == DeviceHealthState.Rejected && busHealth.Disabled == 0);
		DeviceHealth deviceHealth2 = new DeviceHealth("unit:2", busHealth);
		deviceHealth2.Identified();
		deviceHealth2.Activated();
		deviceHealth2.Fail(TxResult.BusError, "x");
		deviceHealth2.Fail(TxResult.BusError, "y");
		t.Check("health/active-failure-disabled-once", deviceHealth2.State == DeviceHealthState.Disabled && busHealth.Disabled == 1 && RgbSelftestRunner.Capture.Count("disabled unit:2") == 1);
		DeviceHealth deviceHealth3 = new DeviceHealth("unit:3", busHealth);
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
		t.Eq("health/revive-max-3", 3, num);
		DeviceHealth deviceHealth4 = new DeviceHealth("unit:4", busHealth);
		deviceHealth4.Identified();
		t.Check("health/disabled-cannot-revive", !deviceHealth4.TryRevive());
		BusHealth busHealth2 = new BusHealth();
		for (int l = 0; l < 3; l++)
		{
			DeviceHealth deviceHealth5 = new DeviceHealth("u" + l, busHealth2);
			deviceHealth5.Identified();
			deviceHealth5.Fail(TxResult.Timeout, "");
		}
		t.Check("bushealth/closes-after-3", busHealth2.Closed && busHealth2.Disabled == 3);
		SaveLimiter saveLimiter = new SaveLimiter();
		t.Check("savelimiter/one-per-60s", saveLimiter.TryPass("a", 0L) && !saveLimiter.TryPass("a", 59999L) && saveLimiter.TryPass("b", 1L) && saveLimiter.TryPass("a", 60000L));
	}

	private static void AllowlistFacts(RgbTest t)
	{
		IReadOnlyList<GpuAllowRow> rows = GpuAllowlist.Rows;
		t.Check("allowlist/resource-loaded", rows.Count > 500, "rows " + rows.Count);
		GpuQuad.TryParse("10DE:2C05:1458:4181", out var q);
		IReadOnlyList<GpuAllowRow> readOnlyList = GpuAllowlist.For(q, GpuBusType.Nv);
		t.Check("allowlist/owner-row-enabled", readOnlyList.Count == 1 && readOnlyList[0].Addr7 == 117 && readOnlyList[0].Family == RgbFamily.GigabyteGpu && readOnlyList[0].Variant == "fusion2_blackwell" && readOnlyList[0].Layout == "gaming" && readOnlyList[0].WriteLen == 64);
		t.Check("allowlist/no-enabled-row-in-invariant1-set", rows.All((GpuAllowRow r) => !Invariant1.IsCoreDenied(r.Addr7)));
		t.Check("allowlist/no-sapphire-v1-0x55", !rows.Any((GpuAllowRow r) => r.Family == RgbFamily.SapphireGpu && (r.Addr7 == 85 || r.Variant != "v3")) && GpuAllowlist.Disabled.Any(((GpuQuad Quad, GpuBusType Bus, byte Addr7, string Reason) d) => d.Addr7 == 85 && d.Reason.Contains("sapphire_v1", StringComparison.Ordinal)));
		t.Check("allowlist/sapphire-v3-amd-0x28-only", rows.Where((GpuAllowRow r) => r.Family == RgbFamily.SapphireGpu).All((GpuAllowRow r) => r.Bus == GpuBusType.Amd && r.Addr7 == 40) && rows.Any((GpuAllowRow r) => r.Family == RgbFamily.SapphireGpu));
		t.Check("allowlist/no-fusion2-signalrgb", !rows.Any((GpuAllowRow r) => r.Layout == "fusion2_signalrgb") && GpuAllowlist.Disabled.Any(((GpuQuad Quad, GpuBusType Bus, byte Addr7, string Reason) d) => d.Reason.Contains("layout_fusion2_signalrgb", StringComparison.Ordinal)));
		t.Check("allowlist/fusion2-5zone-only", rows.Where((GpuAllowRow r) => r.Variant == "fusion2").All((GpuAllowRow r) => r.Layout == "fusion2_5zone"));
		GpuAllowRow[] array = rows.Where((GpuAllowRow r) => r.Family == RgbFamily.MsiGpu && r.Bus == GpuBusType.Amd).ToArray();
		t.Check("allowlist/msi-amd-v1-reviewed-models", array.Length == 15 && array.All((GpuAllowRow r) => r.Variant == "v1" && r.Addr7 == 104 && r.Quad.Ven == 4098 && r.Quad.SubVen == 5218) && !GpuAllowlist.Disabled.Any(((GpuQuad Quad, GpuBusType Bus, byte Addr7, string Reason) d) => d.Reason.Contains("msi_on_amd", StringComparison.Ordinal)));
		t.Check("allowlist/every-row-has-exactly-one-driver", rows.All((GpuAllowRow r) => Enumerable.Count(RgbFamilyRegistry.Gpu, (IGpuFamily f) => f.Handles(r)) == 1));
		t.Check("allowlist/no-xtreme-e6", !rows.Any((GpuAllowRow r) => r.Variant == "xtreme_e6") && GpuAllowlist.Disabled.Any(((GpuQuad Quad, GpuBusType Bus, byte Addr7, string Reason) d) => d.Reason.Contains("xtreme_e6", StringComparison.Ordinal)));
		t.Check("allowlist/no-address-08", !rows.Any((GpuAllowRow r) => r.Addr7 == 8));
		t.Check("allowlist/every-row-has-shapes", rows.All((GpuAllowRow r) => GpuShapeTable.For(r.Family, r.Variant).Known));
		t.Check("allowlist/gigabyte-writelen-legal", rows.Where((GpuAllowRow r) => r.Family == RgbFamily.GigabyteGpu).All((GpuAllowRow r) => (r.Variant == "fusion1" && (r.WriteLen == 4 || r.WriteLen == 8)) || (r.Variant == "fusion2" && r.WriteLen == 8) || (r.Variant == "fusion2_blackwell" && r.WriteLen == 64) || (r.Variant == "fusion2_elite" && r.Quad.ToString() == "10DE:2803:1458:40F0" && r.Bus == GpuBusType.Nv && r.Addr7 == 113 && r.Layout == "aorus_4060ti_elite" && r.WriteLen == 8)));
		GpuQuad.TryParse("1002:7550:1458:2424", out var q2);
		IReadOnlyList<GpuAllowRow> readOnlyList2 = GpuAllowlist.For(q2, GpuBusType.Amd);
		t.Check("allowlist/blackwell-0x75-before-fusion2-0x73", readOnlyList2.Count == 2 && readOnlyList2[0].Addr7 == 117 && readOnlyList2[1].Addr7 == 115);
		GpuQuad q3 = GpuQuad.FromNv(738529502u, 1098978392u);
		t.Check("allowlist/quad-v1-split", q3.ToString() == "10DE:2C05:1458:4181");
		t.Check("allowlist/quad-pnp-subsys-order", GpuQuad.TryFromPnp("PCI\\VEN_1002&DEV_744C&SUBSYS_05061043&REV_C8", out var q4) && q4.ToString() == "1002:744C:1043:0506");
		t.Check("allowlist/quad-pnp-missing-marker", !GpuQuad.TryFromPnp("PCI\\VEN_1002&DEV_744C&REV_C8", out q3) && !GpuQuad.TryFromPnp("PCI\\VEN_1002&DEV_744C&SUBSYS_0506104G", out q3));
		t.Check("allowlist/quad-parse-strict", GpuQuad.TryParse("10DE:2C05:1458:4181", out var q5) && q5 == q && !GpuQuad.TryParse("10DE:2C05:1458", out q3) && !GpuQuad.TryParse("10DE:2C05:1458:418G", out q3));
	}

	private static void Smbios(RgbTest t)
	{
		byte[] array = SimSmbios.BuildRaw("ASUSTeK COMPUTER INC.", "ROG STRIX Z890-F GAMING WIFI", (new SmbiosMemory("DIMM_A1", "x", "x", 2), true), (new SmbiosMemory("DIMM_A2", "Corsair", "CMH32GX4M2E3200C16", 26), false), (new SmbiosMemory("DIMM_B2", "Corsair", "CMH32GX4M2E3200C16", 26), false));
		SmbiosInfo smbiosInfo = SmbiosParser.Parse(array);
		t.Check("smbios/board-strings-trimmed", smbiosInfo.BoardManufacturer == "ASUSTeK COMPUTER INC." && smbiosInfo.BoardProduct == "ROG STRIX Z890-F GAMING WIFI", smbiosInfo.BoardManufacturer + "|" + smbiosInfo.BoardProduct);
		t.Check("smbios/populated-only-in-order", smbiosInfo.Memory.Count == 2 && smbiosInfo.Memory[0].Locator == "DIMM_A2" && smbiosInfo.Memory[1].Locator == "DIMM_B2");
		t.Check("smbios/memory-fields", smbiosInfo.Memory[0].Manufacturer == "Corsair" && smbiosInfo.Memory[0].PartNumber == "CMH32GX4M2E3200C16" && smbiosInfo.Memory[0].MemoryType == 26);
		t.Check("smbios/table-without-header", SmbiosParser.Parse(array.AsSpan(8)).Memory.Count == 2);
		t.Check("smbios/garbage-safe", SmbiosParser.Parse(new byte[3] { 1, 2, 3 }).Memory.Count == 0 && SmbiosParser.Parse(new byte[6] { 17, 64, 0, 0, 0, 0 }).Memory.Count == 0);
		SmbiosInfo smbiosInfo2 = SimSmbios.Build("Gigabyte", "Z790", new SmbiosMemory("A1", "Corsair", "CM", 34));
		t.Check("smbios/sim-build", smbiosInfo2.Memory.Count == 1 && smbiosInfo2.Memory[0].MemoryType == 34);
		SmbiosMetadata(t);
		t.Check("registry/families-table-all-enabled", Enum.GetValues<RgbFamily>().All(RgbFamilyRegistry.Enabled));
		t.Check("registry/discovery-runs", RgbFamilyRegistry.Hid.Count >= 0 && RgbFamilyRegistry.Smbus.Count >= 0 && RgbFamilyRegistry.Gpu.Count >= 0);
		t.Check("data/resource-name-guard", RgbData.Open("../x.json") == null && RgbData.Open("rgb-gpu-allowlist.json") != null);
	}

	private static void SmbiosMetadata(RgbTest t)
	{
		byte[] array = new byte[18]
		{
			0, 18, 0, 0, 1, 2, 0, 0, 3, 0,
			0, 0, 0, 0, 0, 0, 0, 0
		};
		byte[] array2 = new byte[8] { 2, 8, 2, 0, 1, 2, 3, 4 };
		byte[] array3 = Record(array, new string[4] { "  AMI  ", "  F12d  ", "  10/15/2026  ", "PRIVATE_BIOS_SERIAL" });
		byte[] array4 = Record(array2, new string[4] { "Gigabyte", "B660 GAMING X DDR4", "  1.2  ", "PRIVATE_BOARD_SERIAL" });
		byte[] array5 = Table(new byte[2][] { array3, array4 });
		SmbiosInfo smbiosInfo = SmbiosParser.Parse(array5);
		t.Check("smbios/metadata/type0-and-board-revision-exact-offsets", smbiosInfo.BiosVendor == "AMI" && smbiosInfo.BiosVersion == "F12d" && smbiosInfo.BiosReleaseDate == "10/15/2026" && smbiosInfo.BoardRevision == "1.2" && smbiosInfo.BoardManufacturer == "Gigabyte" && smbiosInfo.BoardProduct == "B660 GAMING X DDR4");
		SmbiosInfo smbiosInfo2 = SmbiosParser.Parse(new byte[4] { 0, 3, 4, 0 }.Concat(BitConverter.GetBytes((uint)array5.Length)).Concat(array5).ToArray());
		t.Check("smbios/metadata/raw-rsmb-header-same-metadata", smbiosInfo2.BiosVendor == smbiosInfo.BiosVendor && smbiosInfo2.BiosVersion == smbiosInfo.BiosVersion && smbiosInfo2.BiosReleaseDate == smbiosInfo.BiosReleaseDate && smbiosInfo2.BoardRevision == smbiosInfo.BoardRevision);
		t.Check("smbios/metadata/serial-fields-never-retained", !smbiosInfo.ToString().Contains("PRIVATE_", StringComparison.Ordinal));
		SmbiosInfo smbiosInfo3 = new SmbiosInfo("vendor", "board", Array.Empty<SmbiosMemory>());
		t.Check("smbios/metadata/old-constructor-and-missing-records-empty", smbiosInfo3.BiosVendor.Length == 0 && smbiosInfo3.BiosVersion.Length == 0 && smbiosInfo3.BiosReleaseDate.Length == 0 && smbiosInfo3.BoardRevision.Length == 0 && SmbiosParser.Parse(Table(new byte[1][] { array4 })).BiosVendor.Length == 0 && SmbiosParser.Parse(Table(new byte[1][] { array3 })).BoardRevision.Length == 0);
		byte[] array6 = Record(new byte[6] { 0, 6, 1, 0, 1, 2 }, new string[2] { "AMI", "F12" });
		byte[] array7 = Record(new byte[6] { 2, 6, 2, 0, 1, 2 }, new string[2] { "Vendor", "Board" });
		SmbiosInfo smbiosInfo4 = SmbiosParser.Parse(Table(new byte[2][] { array6, array7 }));
		t.Check("smbios/metadata/short-records-preserve-only-present-fields", smbiosInfo4.BiosVendor == "AMI" && smbiosInfo4.BiosVersion == "F12" && smbiosInfo4.BiosReleaseDate.Length == 0 && smbiosInfo4.BoardProduct == "Board" && smbiosInfo4.BoardRevision.Length == 0);
		t.Check("smbios/metadata/truncated-records-safe-empty", SmbiosParser.Parse(new byte[6] { 0, 18, 0, 0, 1, 2 }).BiosVendor.Length == 0 && SmbiosParser.Parse(new byte[8] { 0, 6, 0, 0, 1, 2, 65, 0 }).BiosVersion.Length == 0);
		byte[] array8 = array.ToArray();
		array8[4] = byte.MaxValue;
		array8[5] = 0;
		array8[8] = 254;
		byte[] array9 = array2.ToArray();
		array9[6] = 253;
		SmbiosInfo smbiosInfo5 = SmbiosParser.Parse(Table(new byte[2][]
		{
			Record(array8, new string[1] { "ignored" }),
			Record(array9, new string[2] { "vendor", "board" })
		}));
		t.Check("smbios/metadata/zero-and-out-of-range-string-indices-empty", smbiosInfo5.BiosVendor.Length == 0 && smbiosInfo5.BiosVersion.Length == 0 && smbiosInfo5.BiosReleaseDate.Length == 0 && smbiosInfo5.BoardRevision.Length == 0);
		string text = "INJECT\r\n\u202e" + new string('x', 5000);
		SmbiosInfo smbiosInfo6 = SmbiosParser.Parse(Table(new byte[2][]
		{
			Record(array, new string[3] { text, text, text }),
			Record(array2, new string[4] { "vendor", "board", text, "PRIVATE_BOARD_SERIAL" })
		}));
		string[] source = new string[4] { smbiosInfo6.BiosVendor, smbiosInfo6.BiosVersion, smbiosInfo6.BiosReleaseDate, smbiosInfo6.BoardRevision };
		t.Check("smbios/metadata/firmware-strings-printable-and-bounded", source.All((string v) => v.Length == 96 && v.All((char c) => c >= ' ' && c <= '~') && v.StartsWith("INJECT___", StringComparison.Ordinal)));
		SmbiosInfo smbiosInfo7 = SmbiosParser.Parse(Table(new byte[4][]
		{
			array3,
			array4,
			Record(array, new string[3] { "OTHER", "OTHER", "OTHER" }),
			Record(array2, new string[4] { "OTHER", "OTHER", "OTHER", "PRIVATE_OTHER" })
		}));
		t.Check("smbios/metadata/first-identity-record-wins", smbiosInfo7.BiosVersion == "F12d" && smbiosInfo7.BoardRevision == "1.2" && smbiosInfo7.BoardProduct == "B660 GAMING X DDR4");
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
