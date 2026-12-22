using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ONYX.NetworkHelper.Lighting.Drivers;
using ONYX.Rgb;
using ONYX.Rgb.Testing;

namespace ONYX.NetworkHelper.Lighting.Testing;

public sealed class CrucialDramSuite : IRgbSelftestSuite
{
	private sealed class World
	{
		internal Func<bool>? RamAllowed;

		internal readonly RgbTrace Trace = new RgbTrace();

		internal readonly FakeClock Clock = new FakeClock(1000000L);

		internal readonly HoldGate Hold = new HoldGate();

		internal readonly SimSmbusBackend Backend;

		internal readonly FakeSmbusMutex Mutex;

		internal readonly GuardedSmbus Bus;

		internal readonly CrucialDramFamily Family = new CrucialDramFamily();

		internal readonly RgbPlatformFacts Facts;

		internal readonly RgbDriverContext Context;

		internal readonly Dictionary<byte, Dictionary<int, byte>> RegisterMaps = new Dictionary<byte, Dictionary<int, byte>>();

		internal World(SmbiosInfo? info = null, SmbusDimmGen gen = SmbusDimmGen.Ddr4Crucial)
		{
			Backend = new SimSmbusBackend(Trace, isPiix4: false, gen);
			Mutex = new FakeSmbusMutex(Trace);
			Hold.SetPolicy(RgbPolicy.Animate);
			Bus = new GuardedSmbus(Backend, Mutex, Hold, Clock, gen);
			Facts = new RgbPlatformFacts(info ?? Info(Module()));
			Context = new RgbDriverContext
			{
				Host = RgbHostKind.Helper,
				Clock = Clock,
				Hold = Hold,
				RamDetectionAllowed = () => RamAllowed?.Invoke() ?? true
			};
			RgbLog.ResetLatchesForTest();
			RgbSelftestRunner.Capture.Clear();
		}

		internal void Add(byte address = 57, string micron = "Micron", bool secondLocation = false, bool validSignature = true)
		{
			Dictionary<int, byte> registers = new Dictionary<int, byte>();
			RegisterMaps.Add(address, registers);
			byte[] bytes = Encoding.ASCII.GetBytes(micron);
			for (int i = 0; i < bytes.Length; i++)
			{
				registers[(secondLocation ? 4144 : 4133) + i] = bytes[i];
			}
			for (int j = 0; j < 8; j++)
			{
				registers[4096 + j] = (byte)(48 + j);
			}
			int pointer = 0;
			SimSmbusDevice simSmbusDevice = Backend.AddDevice(address);
			simSmbusDevice.OnRead = (SmbusOp op) =>
			{
				byte command = op.Command;
				if (command >= 160 && command <= 175)
				{
					return new byte[1] { (byte)(validSignature ? ((byte)(op.Command - 160)) : 186) };
				}
				byte value;
				return (op.Command == 129) ? new byte[1] { (byte)(registers.TryGetValue(pointer, out value) ? value : 0) } : null;
			};
			simSmbusDevice.OnWrite = (SmbusOp op) =>
			{
				if (!Mutex.Held)
				{
					return false;
				}
				if (op.Command == 0 && op.Protocol == SmbusProtocol.WordData)
				{
					byte[] data = op.Data;
					if (data != null && data.Length == 2)
					{
						pointer = (data[0] << 8) | data[1];
						return true;
					}
				}
				byte command = op.Command;
				if ((command == 1 || command == 3) ? true : false)
				{
					byte[] data2 = op.Data;
					if (data2 != null)
					{
						for (int k = 0; k < data2.Length; k++)
						{
							registers[pointer + k] = data2[k];
						}
						return true;
					}
				}
				return false;
			};
		}

		internal CrucialDramDevice[] Detect()
		{
			return Family.Detect(Bus, Facts, Context).OfType<CrucialDramDevice>().ToArray();
		}
	}

	private static readonly Rgb8[] Palette = (from i in Enumerable.Range(1, 8)
		select new Rgb8((byte)i, (byte)(i + 16), (byte)(i + 32))).ToArray();

	public string Name => "crucial-dram";

	public int Order => 36;

	public RgbHostKind Host => RgbHostKind.Helper;

	public void Run(RgbTest t)
	{
		LiveCancellation(t);
		Gates(t);
		Identity(t);
		Colours(t);
		Refusals(t);
		Lifecycle(t);
	}

	private static SmbiosMemory Module(string part = "BL8G32C16U4BL", string manufacturer = "Crucial", int type = 26, int form = 9)
	{
		return new SmbiosMemory("DIMM_A2", manufacturer, part, type, form);
	}

	private static SmbiosInfo Info(params SmbiosMemory[] modules)
	{
		return new SmbiosInfo("Fixture", "Fixture", modules);
	}

	private static RgbOutput Frame(long revision = 1L, Rgb8[]? colors = null)
	{
		return new RgbOutput
		{
			Kind = RgbOutputKind.Frame,
			Frame = (colors ?? Palette),
			Revision = revision
		};
	}

	private static void Gates(RgbTest t)
	{
		t.Check("gate/official-rgb-single-and-kit", CrucialDram.IsPopulationSupported(Info(Module())) && CrucialDram.IsPopulationSupported(Info(Module("BL2K16G36C16U4WL", "Micron Technology"))) && CrucialDram.IsPopulationSupported(Info(Module("BL8G32C16U4BL.M8FE1", "Unknown"))));
		(string, SmbiosInfo)[] array = new (string, SmbiosInfo)[10]
		{
			("non-rgb", Info(Module("BL8G32C16U4B"))),
			("arbitrary-rgb-suffix", Info(Module("BL8G32C16U4BLBAD"))),
			("wrong-generation", Info(Module("BL8G32C16U4BL", "Crucial", 34))),
			("sodimm", Info(Module("BL8G32C16U4BL", "Crucial", 26, 13))),
			("unknown-form", Info(Module("BL8G32C16U4BL", "Crucial", 26, 0))),
			("conflicting-vendor", Info(Module("BL8G32C16U4BL", "Kingston"))),
			("mixed-protocol", Info(Module(), Module("HX432C16PB3A/16", "Kingston"))),
			("mixed-nonrgb", Info(Module(), Module("BL8G32C16U4B"))),
			("five-modules", Info(Enumerable.Repeat(Module(), 5).ToArray())),
			("empty", SmbiosInfo.Empty)
		};
		for (int i = 0; i < array.Length; i++)
		{
			(string, SmbiosInfo) tuple = array[i];
			World world = new World(tuple.Item2);
			world.Add(57);
			t.Check("gate/" + tuple.Item1 + "-zero-io", !world.Family.PreGate(world.Facts, out string _) && world.Detect().Length == 0 && world.Backend.CallCount == 0);
		}
		t.Eq("class/eligible", "crucial_ballistix_ddr4", CrucialDram.SmbiosClass(Info(Module())));
		t.Eq("class/conflict", "crucial_other", CrucialDram.SmbiosClass(Info(Module(), Module("other"))));
		World world2 = new World(null, SmbusDimmGen.Ddr4);
		world2.Add(57);
		t.Check("gate/typed-window-required", world2.Detect().Length == 0 && world2.Backend.CallCount == 0);
	}

	private static void Identity(RgbTest t)
	{
		byte[] addresses = CrucialDram.Addresses;
		for (int i = 0; i < addresses.Length; i++)
		{
			byte address = addresses[i];
			World world = new World();
			world.Add(address);
			CrucialDramDevice[] array = world.Detect();
			t.Check("identity/mapped-" + address.ToString("x2"), array.Length == 1 && array[0].Id == CrucialDram.Id(address) && array[0].Zones.Single().LedCount == 8 && world.Backend.Log.Where(((byte Addr, SmbusOp Op) l) => l.Op.Write).All(((byte Addr, SmbusOp Op) l) => l.Op.Command == 0 && l.Op.Protocol == SmbusProtocol.WordData) && world.Backend.Log.All(((byte Addr, SmbusOp Op) l) => CrucialDram.Addresses.Contains(l.Addr)));
		}
		World world2 = new World();
		world2.Add(57, "Micron", secondLocation: true);
		t.Check("identity/micron-second-documented-location", world2.Detect().Length == 1);
		World world3 = new World();
		world3.Add(57, "DIMM_LED");
		t.Check("identity/non-micron-never-promoted", world3.Detect().Length == 0 && world3.Backend.Log.Where(((byte Addr, SmbusOp Op) l) => l.Op.Write).All(((byte Addr, SmbusOp Op) l) => l.Op.Command == 0));
		t.Check("identity/non-micron-releases-permit", !world3.Bus.HasPermit(57));
		World world4 = new World();
		world4.Add(57, "Micron", secondLocation: false, validSignature: false);
		t.Check("identity/mismatch-no-pointer-write", world4.Detect().Length == 0 && world4.Backend.Log.All(((byte Addr, SmbusOp Op) l) => !l.Op.Write));
		World world5 = new World();
		world5.Add(39);
		t.Check("identity/default-shared-address-never-touched", world5.Detect().Length == 0 && world5.Backend.Log.All(((byte Addr, SmbusOp Op) l) => l.Addr != 39) && RgbSelftestRunner.Capture.Count("default 0x27 remap disabled") == 1);
		World world6 = new World(Info(Module(), Module()));
		world6.Add(57);
		world6.Add(58);
		t.Eq("identity/two-modules-separate-devices", 2, world6.Detect().Length);
	}

	private static void Colours(RgbTest t)
	{
		World world = new World();
		world.Add(57);
		CrucialDramDevice crucialDramDevice = world.Detect().Single();
		world.Backend.ResetCounters();
		world.Mutex.ResetCounters();
		crucialDramDevice.Apply(Frame(1L));
		Dictionary<int, byte> map = world.RegisterMaps[57];
		t.Check("colour/direct-mode-exact", map[33295] == 207 && map[33518] == 0 && map[33519] == 16 && map[33520] == 132);
		t.Check("colour/eight-zone-reverse-rgb-channel-map", Enumerable.Range(0, 8).All((int i) => map[33536 + i] == Palette[7 - i].R && map[33600 + i] == Palette[7 - i].G && map[33664 + i] == Palette[7 - i].B));
		t.Check("colour/blocks-atomic-pointer-plus-eight", Enumerable.Count(world.Backend.Log, ((byte Addr, SmbusOp Op) l) =>
		{
			if (l.Op.Protocol == SmbusProtocol.BlockData && l.Op.Command == 3)
			{
				byte[]? data = l.Op.Data;
				if (data == null)
				{
					return false;
				}
				return data.Length == 8;
			}
			return false;
		}) == 3 && world.Mutex.AcquireCalls == 5 && !world.Mutex.Held);
		t.Eq("colour/outcome-completed", RgbFrameOutcome.CompletedChanged, crucialDramDevice.TakeFrameOutcome());
		int callCount = world.Backend.CallCount;
		crucialDramDevice.Apply(Frame(2L));
		t.Check("colour/unchanged-silent", world.Backend.CallCount == callCount && crucialDramDevice.TakeFrameOutcome() == RgbFrameOutcome.CompletedUnchanged);
		world.Clock.Advance(1000L);
		crucialDramDevice.Apply(new RgbOutput
		{
			Kind = RgbOutputKind.Off,
			Revision = 3L
		});
		t.Check("colour/off-clears-every-channel", new int[3] { 33536, 33600, 33664 }.All((int b) => Enumerable.Range(0, 8).All((int i) => map[b + i] == 0)));
		world.Clock.Advance(1000L);
		crucialDramDevice.Apply(Frame(4L, new Rgb8[1]
		{
			new Rgb8(9, 8, 7)
		}));
		t.Check("colour/short-frame-clears-tail", map[33543] == 9 && map[33607] == 8 && map[33671] == 7 && Enumerable.Range(0, 7).All((int i) => map[33536 + i] == 0 && map[33600 + i] == 0 && map[33664 + i] == 0));
		callCount = world.Backend.CallCount;
		crucialDramDevice.Apply(new RgbOutput
		{
			Kind = RgbOutputKind.Hw,
			Revision = 5L
		});
		t.Eq("colour/unsupported-hw-zero-io", callCount, world.Backend.CallCount);
	}

	private static void Refusals(RgbTest t)
	{
		CrucialDramPolicy direct = CrucialDramPolicy.Direct;
		(ushort, byte)[] array = new (ushort, byte)[5]
		{
			(33520, 240),
			(33518, 1),
			(33519, 114),
			(32928, 170),
			(33295, 31)
		};
		for (int i = 0; i < array.Length; i++)
		{
			(ushort, byte) tuple = array[i];
			t.Check("policy/refuse-" + tuple.Item1.ToString("x4") + "-" + tuple.Item2.ToString("x2"), !direct.AllowsBatch(new SmbusOp[2]
			{
				CrucialDram.Pointer(tuple.Item1),
				SmbusOp.WriteByteData(1, tuple.Item2)
			}));
		}
		t.Check("policy/identity-refuses-mode-and-colour", !CrucialDramPolicy.Identity.AllowsBatch(CrucialDram.Mode.Ops) && !CrucialDramPolicy.Identity.AllowsBatch(new SmbusOp[2]
		{
			CrucialDram.Pointer(33536),
			SmbusOp.WriteBlockData(3, new byte[8])
		}));
		t.Check("policy/no-unpaired-or-crossed-pointer", !direct.AllowsBatch(new SmbusOp[1] { SmbusOp.WriteByteData(1, 207) }) && !direct.AllowsBatch(new SmbusOp[2]
		{
			CrucialDram.Pointer(4096),
			SmbusOp.WriteByteData(1, 207)
		}));
		t.Check("policy/no-spill-or-long-colour-block", !direct.AllowsBatch(new SmbusOp[2]
		{
			CrucialDram.Pointer(33537),
			SmbusOp.WriteBlockData(3, new byte[8])
		}) && !direct.AllowsBatch(new SmbusOp[2]
		{
			CrucialDram.Pointer(33536),
			SmbusOp.WriteBlockData(3, new byte[9])
		}));
		World world = new World();
		world.Add(57);
		CrucialDramDevice crucialDramDevice = world.Detect().Single();
		world.Backend.ResetCounters();
		TxResult txResult = ((SmbusDeviceHandle)crucialDramDevice.Port).Execute(new SmbusBatch(CrucialDram.Pointer(33520), SmbusOp.WriteByteData(1, 240)));
		t.Check("policy/remap-refused-before-backend", txResult == TxResult.NotPermitted && world.Backend.CallCount == 0);
	}

	private static void Lifecycle(RgbTest t)
	{
		World world = new World();
		world.Add(57);
		CrucialDramDevice crucialDramDevice = world.Detect().Single();
		int callCount = world.Backend.CallCount;
		t.Check("lifecycle/no-duplicate-bind", world.Detect().Length == 0 && world.Backend.CallCount == callCount);
		world.Backend.ResetCounters();
		world.Backend.FailAt[2] = TxResult.Nack;
		crucialDramDevice.Apply(Frame(1L));
		t.Check("lifecycle/first-write-failure-stops-frame", world.Backend.CallCount == 2 && crucialDramDevice.Port.Health == DeviceHealthState.Disabled);
		callCount = world.Backend.CallCount;
		world.Clock.Advance(2000L);
		crucialDramDevice.Apply(Frame(2L));
		world.Family.BeginBusSession();
		t.Check("lifecycle/failed-address-latched", world.Detect().Length == 0 && world.Backend.Log.Skip(callCount).All(((byte Addr, SmbusOp Op) l) => l.Addr != 57));
		World world2 = new World();
		world2.Add(57);
		CrucialDramDevice crucialDramDevice2 = world2.Detect().Single();
		world2.Backend.ResetCounters();
		world2.Backend.FailAt[12] = TxResult.Nack;
		crucialDramDevice2.Apply(Frame(1L));
		t.Check("lifecycle/partial-colour-not-completed", world2.Backend.CallCount == 12 && crucialDramDevice2.TakeFrameOutcome() == RgbFrameOutcome.Failed);
		World world3 = new World();
		world3.Add(57);
		CrucialDramDevice crucialDramDevice3 = world3.Detect().Single();
		crucialDramDevice3.Apply(Frame(1L));
		world3.Clock.Advance(1000L);
		world3.Backend.ResetCounters();
		world3.Backend.FailAt[4] = TxResult.Nack;
		Rgb8[] colors = Enumerable.Repeat(new Rgb8(101, 102, 103), 8).ToArray();
		crucialDramDevice3.Apply(Frame(2L, colors));
		Dictionary<int, byte> recoveryMap = world3.RegisterMaps[57];
		t.Check("lifecycle/changed-red-plane-before-green-failure", world3.Backend.CallCount == 4 && Enumerable.Range(0, 8).All((int i) => recoveryMap[33536 + i] == 101 && recoveryMap[33600 + i] == Palette[7 - i].G) && crucialDramDevice3.TakeFrameOutcome() == RgbFrameOutcome.Failed);
		world3.Clock.Advance(1000L);
		world3.Backend.ResetCounters();
		crucialDramDevice3.Apply(Frame(3L));
		t.Check("lifecycle/revert-after-partial-rewrites-old-completed-frame", world3.Backend.CallCount == 14 && crucialDramDevice3.TakeFrameOutcome() == RgbFrameOutcome.CompletedChanged && Enumerable.Range(0, 8).All((int i) => recoveryMap[33536 + i] == Palette[7 - i].R && recoveryMap[33600 + i] == Palette[7 - i].G && recoveryMap[33664 + i] == Palette[7 - i].B));
		World world4 = new World();
		world4.Add(57);
		CrucialDramDevice crucialDramDevice4 = world4.Detect().Single();
		world4.Backend.ResetCounters();
		world4.Backend.FailAt[3] = TxResult.Aborted;
		crucialDramDevice4.Apply(Frame(1L));
		t.Check("lifecycle/mode-abort-stops-before-colour", world4.Backend.CallCount == 3 && crucialDramDevice4.TakeFrameOutcome() == RgbFrameOutcome.Deferred && !world4.Mutex.Held);
		world4.Clock.Advance(1000L);
		world4.Backend.ResetCounters();
		crucialDramDevice4.Apply(Frame(2L));
		t.Check("lifecycle/mode-abort-retry-reasserts-all-state", world4.Backend.CallCount == 14 && crucialDramDevice4.TakeFrameOutcome() == RgbFrameOutcome.CompletedChanged);
		World world5 = new World();
		world5.Add(57);
		CrucialDramDevice crucialDramDevice5 = world5.Detect().Single();
		world5.Hold.SetPolicy(RgbPolicy.HoldGame);
		world5.Backend.ResetCounters();
		crucialDramDevice5.Apply(Frame(1L));
		t.Check("lifecycle/held-first-batch-has-held-outcome-zero-io", world5.Backend.CallCount == 0 && crucialDramDevice5.TakeFrameOutcome() == RgbFrameOutcome.Held);
		World world6 = new World();
		world6.Add(57);
		CrucialDramDevice crucialDramDevice6 = world6.Detect().Single();
		crucialDramDevice6.Apply(Frame(1L));
		world6.Clock.Advance(1000L);
		world6.Backend.ResetCounters();
		crucialDramDevice6.Reinit(RgbReinitReason.Resume);
		crucialDramDevice6.Apply(Frame(2L));
		t.Check("lifecycle/resume-reenters-direct", Enumerable.Count(world6.Backend.Log, ((byte Addr, SmbusOp Op) l) => l.Op.Protocol == SmbusProtocol.ByteData && l.Op.Write && l.Op.Command == 1) == 4);
		callCount = world6.Backend.CallCount;
		crucialDramDevice6.Close();
		world6.Clock.Advance(1000L);
		crucialDramDevice6.Apply(Frame(3L));
		t.Eq("lifecycle/closed-zero-io", callCount, world6.Backend.CallCount);
		World world7 = new World();
		world7.Add(57);
		world7.Mutex.Script.Enqueue(SmbusMutexWait.Timeout);
		t.Check("lifecycle/busy-discovery-not-absence", world7.Detect().Length == 0 && world7.Family.LastAbort != null);
		world7.Clock.Advance(1000L);
		t.Eq("lifecycle/retry-after-busy", 1, world7.Detect().Length);
	}

	private static void LiveCancellation(RgbTest t)
	{
		for (int at = 0; at <= 80; at++)
		{
			World world = new World();
			world.Add(57);
			bool allowed = at != 0;
			world.RamAllowed = () => allowed;
			world.Backend.OnXfer = (int n) =>
			{
				if (n == at)
				{
					allowed = false;
				}
			};
			int num = ((at <= 16) ? at : (16 + (at - 16 + 3) / 4 * 4));
			t.Check("live-cancel/boundary-" + at, world.Detect().Length == 0 && world.Family.LastAbort == "held" && world.Backend.CallCount == num && !world.Bus.HasPermit(57) && !world.Mutex.Held);
			allowed = true;
			world.Backend.OnXfer = null;
			world.Clock.Advance(2000L);
			world.Backend.ResetCounters();
			t.Check("live-cancel/revalidate-revoked-handle-" + at, world.Detect().Length == 1 && Enumerable.Count(world.Backend.Log, ((byte Addr, SmbusOp Op) x) => x.Addr == 57) == 80);
		}
		World world2 = new World(Info(Module(), Module()));
		world2.Add(57);
		world2.Add(58);
		bool live = true;
		world2.RamAllowed = () => live;
		world2.Backend.OnXfer = (int n) =>
		{
			if (n == 97)
			{
				live = false;
			}
		};
		IReadOnlyList<IRgbDevice> readOnlyList = world2.Family.Detect(world2.Bus, world2.Facts, world2.Context);
		t.Check("live-cancel/preserve-completed-first-module", readOnlyList.Count == 1 && readOnlyList[0].Id == "ram:crucial39" && world2.Bus.HasPermit(57) && !world2.Bus.HasPermit(58) && world2.Family.LastAbort == "held");
		live = true;
		world2.Backend.OnXfer = null;
		world2.Clock.Advance(2000L);
		world2.Backend.ResetCounters();
		IReadOnlyList<IRgbDevice> readOnlyList2 = world2.Family.Detect(world2.Bus, world2.Facts, world2.Context);
		t.Check("live-cancel/retry-only-uncompleted-module", readOnlyList2.Count == 1 && readOnlyList2[0].Id == "ram:crucial3a" && world2.Backend.Log.All(((byte Addr, SmbusOp Op) x) => x.Addr == 58));
		World world3 = new World();
		world3.Add(57);
		world3.Backend.FailAt[20] = TxResult.Aborted;
		t.Check("live-cancel/prior-incomplete-has-temporary-permit", world3.Detect().Length == 0 && world3.Bus.HasPermit(57));
		world3.Backend.ResetCounters();
		live = true;
		world3.RamAllowed = () => live;
		world3.Backend.OnXfer = (int n) =>
		{
			if (n == 1)
			{
				live = false;
			}
		};
		t.Check("live-cancel/reused-handle-revokes-temporary-permit", world3.Detect().Length == 0 && world3.Family.LastAbort == "held" && !world3.Bus.HasPermit(57));
		live = true;
		world3.Backend.OnXfer = null;
		world3.Clock.Advance(2000L);
		world3.Backend.ResetCounters();
		t.Check("live-cancel/reused-handle-revalidates-signature", world3.Detect().Length == 1 && world3.Backend.CallCount == 80);
		World world4 = new World();
		world4.Add(57);
		live = true;
		world4.RamAllowed = () => live;
		world4.Backend.FailAt[1] = TxResult.Nack;
		world4.Backend.OnXfer = (int _) =>
		{
			live = false;
		};
		t.Check("live-cancel/nack-with-revocation-is-held", world4.Detect().Length == 0 && world4.Family.LastAbort == "held");
	}
}
