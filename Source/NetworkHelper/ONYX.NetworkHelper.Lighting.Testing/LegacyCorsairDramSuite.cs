using System;
using System.Collections.Generic;
using System.Linq;
using ONYX.NetworkHelper.Lighting.Drivers;
using ONYX.Rgb;
using ONYX.Rgb.Testing;

namespace ONYX.NetworkHelper.Lighting.Testing;

public sealed class LegacyCorsairDramSuite : IRgbSelftestSuite
{
	private sealed class World
	{
		internal Func<bool>? RamAllowed;

		internal readonly FakeClock Clock = new FakeClock(1000000L);

		internal readonly SimSmbusBackend Backend;

		internal readonly GuardedSmbus Bus;

		internal readonly LegacyCorsairDramFamily Family = new LegacyCorsairDramFamily();

		internal readonly RgbPlatformFacts Facts;

		internal readonly RgbDriverContext Context;

		internal World(SmbiosInfo facts, SmbusDimmGen gen = SmbusDimmGen.Ddr4)
		{
			RgbTrace trace = new RgbTrace();
			HoldGate holdGate = new HoldGate();
			holdGate.SetPolicy(RgbPolicy.Animate);
			Backend = new SimSmbusBackend(trace, isPiix4: false, gen);
			Bus = new GuardedSmbus(Backend, new FakeSmbusMutex(trace), holdGate, Clock, gen);
			Context = new RgbDriverContext
			{
				Clock = Clock,
				Hold = holdGate,
				Host = RgbHostKind.Helper,
				RamDetectionAllowed = () => RamAllowed?.Invoke() ?? true
			};
			Facts = new RgbPlatformFacts(facts);
			RgbLog.ResetLatchesForTest();
		}

		internal SimSmbusDevice Add(byte address)
		{
			SimSmbusDevice simSmbusDevice = Backend.AddDevice(address);
			Array.Fill(simSmbusDevice.Regs, (byte)186);
			return simSmbusDevice;
		}

		internal IReadOnlyList<IRgbDevice> Detect()
		{
			return Family.Detect(Bus, Facts, Context);
		}
	}

	public string Name => "legacy-corsair-dram";

	public int Order => 37;

	public RgbHostKind Host => RgbHostKind.Helper;

	public void Run(RgbTest t)
	{
		LiveCancellation(t);
		SmbiosMemory smbiosMemory = new SmbiosMemory("DIMM_A2", "Corsair", "CMR16GX4M2C3200C16", 26, 9);
		t.Check("gate/original-cmr", LegacyCorsairDramFamily.IsPopulationSupported(Info(new SmbiosMemory[1] { smbiosMemory })));
		t.Check("gate/complete-sku-required", !LegacyCorsairDramFamily.IsRgbPart("CMR") && !LegacyCorsairDramFamily.IsRgbPart("CMR16GX5M2C3200C16") && !LegacyCorsairDramFamily.IsRgbPart("CMW16GX4M2C3200C16") && LegacyCorsairDramFamily.IsRgbPart("cmr16gx4m2c3200c16w"));
		SmbiosInfo[] array = new SmbiosInfo[6]
		{
			Info(new SmbiosMemory[1] { smbiosMemory with
			{
				MemoryType = 34
			} }),
			Info(new SmbiosMemory[1] { smbiosMemory with
			{
				FormFactor = 13
			} }),
			Info(new SmbiosMemory[1] { smbiosMemory with
			{
				FormFactor = 0
			} }),
			Info(new SmbiosMemory[1] { smbiosMemory with
			{
				Manufacturer = "G Skill Intl"
			} }),
			Info(new SmbiosMemory[2]
			{
				smbiosMemory,
				smbiosMemory with
				{
					PartNumber = "CMW16GX4M2C3200C16"
				}
			}),
			SmbiosInfo.Empty
		};
		for (int i = 0; i < array.Length; i++)
		{
			World world = new World(array[i]);
			t.Check("gate/rejected-zero-traffic-" + i, world.Detect().Count == 0 && world.Backend.CallCount == 0);
		}
		World world2 = new World(Info(new SmbiosMemory[2] { smbiosMemory, smbiosMemory }));
		world2.Add(88);
		world2.Add(89);
		IReadOnlyList<IRgbDevice> readOnlyList = world2.Detect();
		t.Check("identity/two-original-dimms", readOnlyList.Count == 2 && readOnlyList.All((IRgbDevice x) => x.Caps.ReadOnly && x.Zones.Single().LedCount == 1));
		t.Check("identity/repeated-signature-only", Enumerable.Count(world2.Backend.Log, ((byte Addr, SmbusOp Op) x) => x.Addr == 88) == 32 && Enumerable.Count(world2.Backend.Log, ((byte Addr, SmbusOp Op) x) => x.Addr == 89) == 32 && world2.Backend.Log.All(((byte Addr, SmbusOp Op) x) =>
		{
			if (!x.Op.Write)
			{
				byte b2;
				(b2, _) = x;
				if (b2 >= 88 && b2 <= 95 && x.Op.Protocol == SmbusProtocol.ByteData)
				{
					b2 = x.Op.Command;
					if (b2 >= 160)
					{
						return b2 <= 175;
					}
					return false;
				}
			}
			return false;
		}));
		int callCount = world2.Backend.CallCount;
		foreach (IRgbDevice item in readOnlyList)
		{
			item.Apply(new RgbOutput
			{
				Kind = RgbOutputKind.Frame,
				Frame = new Rgb8[1]
				{
					new Rgb8(byte.MaxValue, 0, 0)
				}
			});
			item.Apply(new RgbOutput
			{
				Kind = RgbOutputKind.Off
			});
			SmbusDeviceHandle smbusDeviceHandle = (SmbusDeviceHandle)item.Port;
			t.Check("readonly/reject-colour-" + item.Id, smbusDeviceHandle.Execute(new SmbusBatch(SmbusOp.WriteByteData(176, byte.MaxValue))) == TxResult.NotPermitted);
			t.Check("readonly/reject-mode-" + item.Id, smbusDeviceHandle.Execute(new SmbusBatch(SmbusOp.WriteByteData(166, 0))) == TxResult.NotPermitted);
		}
		t.Eq("readonly/zero-write-traffic", callCount, world2.Backend.CallCount);
		t.Check("readonly/visible-reason", readOnlyList.All((IRgbDevice x) => x.FieldLine.Contains("readonly:persistence_unverified", StringComparison.Ordinal)));
		world2.Detect();
		t.Check("rescan/no-reprobe-bound-dimms", Enumerable.Count(world2.Backend.Log, ((byte Addr, SmbusOp Op) x) => x.Addr == 88) == 32 && Enumerable.Count(world2.Backend.Log, ((byte Addr, SmbusOp Op) x) => x.Addr == 89) == 32);
		World world3 = new World(Info(new SmbiosMemory[1] { smbiosMemory }));
		world3.Add(88).Regs[175] = 0;
		t.Check("identity/last-signature-byte-required", world3.Detect().Count == 0 && world3.Backend.Log.All(((byte Addr, SmbusOp Op) x) => !x.Op.Write));
		callCount = Enumerable.Count(world3.Backend.Log, ((byte Addr, SmbusOp Op) x) => x.Addr == 88);
		world3.Family.BeginBusSession();
		world3.Detect();
		t.Eq("identity/rejected-latch-survives-reopen", callCount, Enumerable.Count(world3.Backend.Log, ((byte Addr, SmbusOp Op) x) => x.Addr == 88));
		World world4 = new World(Info(new SmbiosMemory[1] { smbiosMemory }));
		SimSmbusDevice simSmbusDevice = world4.Add(88);
		int reads = 0;
		simSmbusDevice.OnRead = (SmbusOp _) => new byte[1] { (byte)((++reads > 16) ? 187 : 186) };
		t.Check("identity/second-signature-required", world4.Detect().Count == 0);
		World world5 = new World(Info(new SmbiosMemory[1] { smbiosMemory }), SmbusDimmGen.Ddr5Corsair);
		t.Check("gate/no-ddr5-window", world5.Detect().Count == 0 && world5.Backend.CallCount == 0);
		World world6 = new World(Info(Enumerable.Repeat(smbiosMemory, 8).ToArray()));
		for (byte b = 88; b <= 95; b++)
		{
			world6.Add(b);
		}
		t.Check("identity/eight-dimms-bounded-rate", world6.Detect().Count == 8 && world6.Family.LastAbort == null && world6.Backend.CallCount == 256 && world6.Backend.Log.All(((byte Addr, SmbusOp Op) x) => !x.Op.Write));
		World world7 = new World(Info(new SmbiosMemory[1] { smbiosMemory }));
		world7.Add(88);
		world7.Backend.FailAt[20] = TxResult.Timeout;
		t.Check("identity/interrupted-second-signature-not-admitted", world7.Detect().Count == 0 && world7.Family.LastAbort == "timeout" && world7.Backend.CallCount == 20);
		world7.Clock.Advance(1100L);
		world7.Backend.ResetCounters();
		IReadOnlyList<IRgbDevice> readOnlyList2 = world7.Detect();
		t.Check("identity/transient-retry-repeats-both-complete-signatures", readOnlyList2.Count == 1 && Enumerable.Count(world7.Backend.Log, ((byte Addr, SmbusOp Op) x) => x.Addr == 88) == 32 && world7.Backend.Log.All(((byte Addr, SmbusOp Op) x) => !x.Op.Write));
		World world8 = new World(Info(new SmbiosMemory[2] { smbiosMemory, smbiosMemory }));
		world8.Add(88);
		world8.Add(89);
		world8.Backend.FailAt[40] = TxResult.Timeout;
		IReadOnlyList<IRgbDevice> readOnlyList3 = world8.Detect();
		t.Check("identity/later-timeout-preserves-completed-readonly-dimm", readOnlyList3.Count == 1 && readOnlyList3[0].Id == "ram:legacy-corsair:0" && world8.Family.LastAbort == "timeout");
		world8.Clock.Advance(1100L);
		world8.Backend.ResetCounters();
		IReadOnlyList<IRgbDevice> readOnlyList4 = world8.Detect();
		t.Check("identity/retry-does-not-duplicate-already-bound-dimm", readOnlyList4.Count == 1 && readOnlyList4[0].Id == "ram:legacy-corsair:1" && world8.Backend.Log.All(((byte Addr, SmbusOp Op) x) => x.Addr != 88 && !x.Op.Write));
		static SmbiosInfo Info(SmbiosMemory[] modules)
		{
			return new SmbiosInfo("ASUSTeK COMPUTER INC.", "PRIME Z390-A", modules);
		}
	}

	private static void LiveCancellation(RgbTest t)
	{
		SmbiosMemory smbiosMemory = new SmbiosMemory("DIMM_A2", "Corsair", "CMR16GX4M2C3200C16", 26, 9);
		SmbiosInfo facts = new SmbiosInfo("fixture", "fixture", new SmbiosMemory[1] { smbiosMemory });
		for (int at = 0; at <= 32; at++)
		{
			World world = new World(facts);
			world.Add(88);
			bool allowed = at != 0;
			world.RamAllowed = () => allowed;
			world.Backend.OnXfer = (int n) =>
			{
				if (n == at)
				{
					allowed = false;
				}
			};
			t.Check("live-cancel/boundary-" + at, world.Detect().Count == 0 && world.Family.LastAbort == "held" && world.Backend.CallCount == at && !world.Bus.HasPermit(88));
			allowed = true;
			world.Backend.OnXfer = null;
			world.Clock.Advance(2000L);
			world.Backend.ResetCounters();
			t.Check("live-cancel/revalidate-" + at, world.Detect().Count == 1 && Enumerable.Count(world.Backend.Log, ((byte Addr, SmbusOp Op) x) => x.Addr == 88) == 32 && world.Backend.Log.All(((byte Addr, SmbusOp Op) x) => !x.Op.Write));
		}
	}
}
