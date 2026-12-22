using System;
using System.Collections.Generic;
using System.Linq;
using ONYX.NetworkHelper.Lighting.Drivers;
using ONYX.Rgb;
using ONYX.Rgb.Testing;

namespace ONYX.NetworkHelper.Lighting.Testing;

public sealed class KingstonFurySuite : IRgbSelftestSuite
{
	private sealed class World
	{
		public readonly RgbTrace Trace = new RgbTrace();

		public readonly FakeClock Clock = new FakeClock(1000000L);

		public readonly HoldGate Hold = new HoldGate();

		public readonly SimSmbusBackend Backend;

		public readonly FakeSmbusMutex Mutex;

		public readonly GuardedSmbus Bus;

		public readonly KingstonFuryFamily Family = new KingstonFuryFamily();

		public readonly SmbiosInfo Smbios;

		public readonly RgbDriverContext Context;

		public readonly SimSmbusDevice Controller;

		public readonly byte Address;

		public string Signature = "FURY";

		public byte Model;

		public byte Pwm;

		public byte? SecondPwm;

		public byte? SecondModel;

		public int PwmReads;

		public int EndCount;

		public bool Transaction;

		public bool RamAllowed = true;

		public bool ThrowPermission;

		public IEnumerable<(byte Addr, SmbusOp Op)> Writes => Backend.Log.Where(((byte Addr, SmbusOp Op) entry) => entry.Op.Write);

		public World(bool ddr5 = false, int slot = 0, byte? model = null, SmbiosInfo? smbios = null, SmbusDimmGen? generation = null)
		{
			Address = (byte)((ddr5 ? 96 : 88) + slot);
			Model = model ?? ((byte)(ddr5 ? 16 : 35));
			Smbios = smbios ?? Info(Module(ddr5 ? "KF560C36BBEA-16" : "KF432C16BBA/16", ddr5 ? 34 : 26));
			SmbusDimmGen gen = (SmbusDimmGen)(((int?)generation) ?? ((!ddr5) ? 1 : 4));
			Backend = new SimSmbusBackend(Trace, isPiix4: false, gen);
			Mutex = new FakeSmbusMutex(Trace);
			Hold.SetPolicy(RgbPolicy.Animate);
			Bus = new GuardedSmbus(Backend, Mutex, Hold, Clock, gen);
			Context = new RgbDriverContext
			{
				Clock = Clock,
				Host = RgbHostKind.Helper,
				Hold = Hold,
				RamDetectionAllowed = () =>
				{
					if (!ThrowPermission)
					{
						return RamAllowed;
					}
					throw new InvalidOperationException("fixture permission");
				}
			};
			Controller = Backend.AddDevice(Address);
			Controller.OnRead = (SmbusOp operation) =>
			{
				if (operation.Protocol == SmbusProtocol.ByteData && operation.Command == 221)
				{
					PwmReads++;
					return new byte[1] { (PwmReads > 1 && SecondPwm.HasValue) ? SecondPwm.Value : Pwm };
				}
				if (Transaction && operation.Protocol == SmbusProtocol.WordData)
				{
					int num;
					if (operation.Command == 6)
					{
						num = ((EndCount > 0 && SecondModel.HasValue) ? SecondModel.Value : Model);
					}
					else
					{
						byte command = operation.Command;
						num = ((command >= 1 && command <= 4) ? ((byte)Signature[operation.Command - 1]) : 0);
					}
					byte b = (byte)num;
					return new byte[2] { 165, b };
				}
				return (byte[]?)null;
			};
			Controller.OnWrite = (SmbusOp operation) =>
			{
				if (operation.Command == 8 && operation.Data[0] == 83)
				{
					Transaction = true;
				}
				else if (operation.Command == 8 && operation.Data[0] == 68)
				{
					Transaction = false;
					EndCount++;
				}
				else if (!Transaction)
				{
					return false;
				}
				byte[] data = operation.Data;
				if (data != null && data.Length == 1)
				{
					Controller.Regs[operation.Command] = operation.Data[0];
				}
				return true;
			};
		}

		public KingstonFuryDevice? Detect()
		{
			return Family.Detect(Bus, new RgbPlatformFacts(Smbios), Context).OfType<KingstonFuryDevice>().SingleOrDefault();
		}

		public bool Apply(KingstonFuryDevice device, RgbOutput output)
		{
			if (!device.Port.BeginBurst(output.Revision))
			{
				return false;
			}
			try
			{
				device.Apply(output);
			}
			finally
			{
				device.Port.EndBurst();
			}
			return true;
		}
	}

	public string Name => "kingston-fury";

	public int Order => 36;

	public RgbHostKind Host => RgbHostKind.Helper;

	public void Run(RgbTest t)
	{
		Gates(t);
		Identity(t);
		Policies(t);
		Frames(t);
		Failures(t);
		Recovery(t);
		LiveAdmission(t);
		LiveAdmissionResults(t);
	}

	private static SmbiosMemory Module(string part = "KF432C16BBA/16", int type = 26, string manufacturer = "Kingston", int form = 9)
	{
		return new SmbiosMemory("DIMM_A2", manufacturer, part, type, form);
	}

	private static SmbiosInfo Info(params SmbiosMemory[] memory)
	{
		return new SmbiosInfo("ASUSTeK COMPUTER INC.", "TEST", memory);
	}

	private static RgbOutput Frame(long revision, params Rgb8[] colours)
	{
		return new RgbOutput
		{
			Kind = RgbOutputKind.Frame,
			Revision = revision,
			Frame = colours
		};
	}

	private static void Gates(RgbTest t)
	{
		string[] array = new string[4] { "KF432C16BBA/16", "KF432C16BB1A/16", "KF436C17BWAK2/16", "KF432C16BB2AK4/32" };
		foreach (string text in array)
		{
			t.Check("gate/ddr4-" + text.Replace('/', '-'), KingstonFuryFamily.IsPopulationSupported(Info(Module(text))) && KingstonFuryFamily.SmbiosClass(Info(Module(text))) == "kingston_fury_ddr4");
		}
		array = new string[4] { "KF560C36BBEA-16", "KF560C36BBEAK2-32", "KF560C32RSAK2-32", "KF560C32RWA-16" };
		foreach (string text2 in array)
		{
			t.Check("gate/ddr5-" + text2, KingstonFuryFamily.Ddr5Gate(Info(Module(text2, 34))) && KingstonFuryFamily.SmbiosClass(Info(Module(text2, 34))) == "kingston_fury_ddr5");
		}
		(string, SmbiosInfo)[] array2 = new (string, SmbiosInfo)[16]
		{
			("non-rgb", Info(Module("KF432C16BB/16"))),
			("arbitrary-prefix", Info(Module("KF000RGB/16"))),
			("old-hyperx", Info(Module("HX432C16FB3A/16"))),
			("ddr4-renegade-different-controller", Info(Module("KF436C16RBA/16"))),
			("ddr5-special-edition", Info(Module("KF580C38RWAS2K2-48", 34))),
			("laptop", Info(Module("KF432C16BBA/16", 26, "Kingston", 12))),
			("unknown-form", Info(Module("KF432C16BBA/16", 26, "Kingston", 0))),
			("manufacturer-conflict", Info(Module("KF432C16BBA/16", 26, "Corsair"))),
			("manufacturer-missing", Info(Module("KF432C16BBA/16", 26, "Unknown"))),
			("wrong-generation", Info(Module("KF432C16BBA/16", 34))),
			("unknown-generation", Info(Module("KF432C16BBA/16", 0))),
			("mixed-generation", Info(Module(), Module("KF560C36BBEA-16", 34))),
			("mixed-vendor", Info(Module(), Module("CMH16GX4M2E3200C16", 26, "Corsair"))),
			("mixed-nonrgb", Info(Module(), Module("KF432C16BB/16"))),
			("too-many", Info(Enumerable.Repeat(Module(), 5).ToArray())),
			("empty", SmbiosInfo.Empty)
		};
		for (int i = 0; i < array2.Length; i++)
		{
			(string, SmbiosInfo) tuple = array2[i];
			string item = tuple.Item1;
			SmbiosInfo item2 = tuple.Item2;
			SmbiosInfo smbios = item2;
			World world = new World(ddr5: false, 0, null, smbios);
			t.Check("gate/" + item + "-zero-io", !KingstonFuryFamily.IsPopulationSupported(item2) && world.Detect() == null && world.Backend.CallCount == 0);
		}
		SmbusDimmGen? generation = SmbusDimmGen.Ddr5;
		World world2 = new World(ddr5: true, 0, null, null, generation);
		t.Check("gate/ordinary-ddr5-never-opens-pmic-window", world2.Detect() == null && world2.Backend.CallCount == 0);
	}

	private static void Identity(RgbTest t)
	{
		(bool, byte)[] array = new (bool, byte)[6]
		{
			(false, 33),
			(false, 35),
			(true, 16),
			(true, 17),
			(true, 18),
			(true, 21)
		};
		for (int i = 0; i < array.Length; i++)
		{
			(bool, byte) tuple = array[i];
			bool item = tuple.Item1;
			byte item2 = tuple.Item2;
			World w = new World(item, 2, item2);
			KingstonFuryDevice kingstonFuryDevice = w.Detect();
			t.Check("identity/model-" + item2.ToString("X2"), kingstonFuryDevice != null && kingstonFuryDevice.Slot == 2 && kingstonFuryDevice.LedCount == (item ? 12 : 10) && kingstonFuryDevice.Caps.HwModes == RgbHwModes.None && w.EndCount == 2);
			(byte, SmbusOp)[] array2 = w.Writes.ToArray();
			t.Check("identity/envelope-only-" + item2.ToString("X2"), array2.Length == 4 && array2.All(((byte Addr, SmbusOp Op) x) => x.Op.Command == 8) && w.Backend.Log.Where(((byte Addr, SmbusOp Op) x) => x.Addr == w.Address).Take(2).All(((byte Addr, SmbusOp Op) x) => !x.Op.Write && x.Op.Command == 221));
			t.Check("identity/word-high-byte-" + item2.ToString("X2"), Enumerable.Count(w.Backend.Log, ((byte Addr, SmbusOp Op) x) => !x.Op.Write && x.Op.Protocol == SmbusProtocol.WordData) == 10);
			int callCount = w.Backend.CallCount;
			t.Check("identity/no-second-reported-device-" + item2.ToString("X2"), w.Detect() == null && w.Backend.CallCount == callCount);
		}
		byte[] array3 = new byte[2] { 114, 120 };
		for (int i = 0; i < array3.Length; i++)
		{
			byte b = array3[i];
			World world = new World
			{
				Pwm = b
			};
			t.Check("identity/pwm-" + b.ToString("X2") + "-before-any-write", world.Detect() == null && !world.Writes.Any());
			World world2 = new World
			{
				SecondPwm = b
			};
			t.Check("identity/second-pwm-" + b.ToString("X2") + "-before-any-write", world2.Detect() == null && !world2.Writes.Any());
		}
		string[] array4 = new string[3] { "XXXX", "\u0006URY", "\aàÿÿ" };
		foreach (string text in array4)
		{
			World world3 = new World
			{
				Signature = text
			};
			t.Check("identity/signature-reject-" + ((int)text[0]).ToString("X2"), world3.Detect() == null && world3.Writes.All(((byte Addr, SmbusOp Op) x) => x.Op.Command == 8) && !world3.Bus.HasPermit(world3.Address));
		}
		array3 = new byte[7] { 0, 19, 20, 32, 33, 35, 255 };
		for (int i = 0; i < array3.Length; i++)
		{
			byte value = array3[i];
			World world4 = new World(ddr5: true, 0, value);
			t.Check("identity/ddr5-refused-model-" + value.ToString("X2"), world4.Detect() == null && world4.Writes.All(((byte Addr, SmbusOp Op) x) => x.Op.Command == 8));
		}
		World world5 = new World
		{
			SecondModel = (byte)33
		};
		t.Check("identity/unstable-model-refused", world5.Detect() == null && !world5.Bus.HasPermit(world5.Address));
		World world6 = new World
		{
			SecondPwm = (byte)1
		};
		t.Check("identity/unstable-pwm-zero-writes", world6.Detect() == null && !world6.Writes.Any());
		World world7 = new World();
		world7.Backend.Devices[(byte)(world7.Address + 1)] = world7.Controller;
		t.Check("identity/more-controllers-than-smbios-refused", world7.Family.Detect(world7.Bus, new RgbPlatformFacts(world7.Smbios), world7.Context).Count == 0 && world7.Family.LastAbort == "controller_population_mismatch" && world7.Writes.All(((byte Addr, SmbusOp Op) entry) => entry.Op.Command == 8) && !world7.Bus.HasPermit(world7.Address) && !world7.Bus.HasPermit((byte)(world7.Address + 1)));
		SmbiosInfo smbios = Info(Module(), Module());
		World world8 = new World(ddr5: false, 0, null, smbios);
		world8.Backend.Devices[(byte)(world8.Address + 2)] = world8.Controller;
		IReadOnlyList<IRgbDevice> readOnlyList = world8.Family.Detect(world8.Bus, new RgbPlatformFacts(world8.Smbios), world8.Context);
		t.Check("identity/two-modules-retain-address-slot-indices", readOnlyList.Count == 2 && (from zone in readOnlyList.SelectMany((IRgbDevice device) => device.Zones)
			select zone.Index).SequenceEqual(new int[2] { 0, 2 }));
		World world9 = new World();
		world9.Hold.SetPolicy(RgbPolicy.HoldGame);
		KingstonFuryDevice kingstonFuryDevice2 = world9.Detect();
		t.Check("identity/game-hold-only-identity-envelope", kingstonFuryDevice2 != null && world9.Writes.All(((byte Addr, SmbusOp Op) entry) => entry.Op.Command == 8));
		int callCount2 = world9.Backend.CallCount;
		kingstonFuryDevice2.Apply(Frame(1L, new Rgb8(1, 2, 3)));
		t.Check("identity/game-hold-colour-needs-burst", world9.Backend.CallCount == callCount2 && kingstonFuryDevice2.TakeFrameOutcome() == RgbFrameOutcome.Held);
	}

	private static void Policies(RgbTest t)
	{
		KingstonFuryIdentityPolicy kingstonFuryIdentityPolicy = new KingstonFuryIdentityPolicy();
		t.Check("policy/identity-no-mode-colour-or-save", !kingstonFuryIdentityPolicy.AllowsWrite(9, SmbusProtocol.ByteData, new byte[1] { 16 }) && !kingstonFuryIdentityPolicy.AllowsWrite(80, SmbusProtocol.ByteData, new byte[1] { 255 }) && !kingstonFuryIdentityPolicy.AllowsWrite(8, SmbusProtocol.ByteData, new byte[1] { 170 }));
		t.Check("policy/identity-word-only", kingstonFuryIdentityPolicy.AllowsBatch(new SmbusOp[1] { SmbusOp.ReadWordData(1) }) && !kingstonFuryIdentityPolicy.AllowsBatch(new SmbusOp[1] { SmbusOp.ReadByteData(1) }) && !kingstonFuryIdentityPolicy.AllowsRead(80));
		int[] array = new int[2] { 10, 12 };
		for (int i = 0; i < array.Length; i++)
		{
			int num = array[i];
			KingstonFuryActivePolicy active = new KingstonFuryActivePolicy(num);
			int[] first = (from reg in Enumerable.Range(0, 256)
				where active.AllowsWrite((byte)reg, SmbusProtocol.ByteData, new byte[1] { 171 })
				select reg).ToArray();
			t.Check("policy/colour-window-exact-" + num, first.SequenceEqual(Enumerable.Range(80, num * 3)));
			t.Check("policy/active-no-reads-blocks-save-" + num, Enumerable.Range(0, 256).All((int reg) => !active.AllowsRead((byte)reg)) && !active.AllowsWrite(8, SmbusProtocol.ByteData, new byte[1] { 170 }) && !active.AllowsWrite(80, SmbusProtocol.BlockData, new byte[3] { 1, 2, 3 }) && !active.AllowsWrite(9, SmbusProtocol.ByteData, new byte[1] { 17 }));
		}
	}

	private static void Frames(RgbTest t)
	{
		bool[] array = new bool[2] { false, true };
		foreach (bool ddr in array)
		{
			World w = new World(ddr);
			KingstonFuryDevice kingstonFuryDevice = w.Detect();
			Rgb8[] array2 = (from index in Enumerable.Range(0, kingstonFuryDevice.LedCount)
				select new Rgb8((byte)(index + 1), (byte)(index + 31), (byte)(index + 61))).ToArray();
			w.Backend.ResetCounters();
			w.Apply(kingstonFuryDevice, Frame(1L, array2));
			byte[] array3 = array2.Reverse().SelectMany((Rgb8 colour) => new byte[3] { colour.R, colour.G, colour.B }).ToArray();
			t.Check("frame/rgb-reverse-and-complete-" + kingstonFuryDevice.LedCount, w.Controller.Regs.AsSpan(80, array3.Length).SequenceEqual(array3) && kingstonFuryDevice.TakeFrameOutcome() == RgbFrameOutcome.CompletedChanged && !w.Transaction);
			t.Check("frame/direct-init-and-volatile-envelope-" + kingstonFuryDevice.LedCount, w.Controller.Regs[9] == 16 && w.Controller.Regs[11] == 0 && w.Controller.Regs[12] == 1 && w.Controller.Regs[32] == 80 && w.Writes.First().Op.Data[0] == 83 && w.Writes.Last().Op.Data[0] == 68);
			int callCount = w.Backend.CallCount;
			w.Apply(kingstonFuryDevice, Frame(2L, array2));
			t.Check("frame/unchanged-zero-traffic-" + kingstonFuryDevice.LedCount, w.Backend.CallCount == callCount && kingstonFuryDevice.TakeFrameOutcome() == RgbFrameOutcome.CompletedUnchanged);
			w.Clock.Advance(1000L);
			w.Apply(kingstonFuryDevice, new RgbOutput
			{
				Kind = RgbOutputKind.Off,
				Revision = 3L
			});
			t.Check("frame/off-full-black-" + kingstonFuryDevice.LedCount, w.Controller.Regs.AsSpan(80, array3.Length).ToArray().All((byte value) => value == 0) && kingstonFuryDevice.TakeFrameOutcome() == RgbFrameOutcome.CompletedChanged);
			int callCount2 = w.Backend.CallCount;
			kingstonFuryDevice.Reinit(RgbReinitReason.Resume);
			t.Eq("frame/reinit-no-io-" + kingstonFuryDevice.LedCount, callCount2, w.Backend.CallCount);
			w.Clock.Advance(1000L);
			w.Backend.ResetCounters();
			w.Apply(kingstonFuryDevice, Frame(4L, array2));
			t.Check("frame/resume-reasserts-direct-" + kingstonFuryDevice.LedCount, w.Writes.Any(((byte Addr, SmbusOp Op) x) => x.Op.Command == 9));
			kingstonFuryDevice.Close();
			callCount = w.Backend.CallCount;
			w.Apply(kingstonFuryDevice, new RgbOutput
			{
				Kind = RgbOutputKind.Off,
				Revision = 5L
			});
			t.Eq("frame/close-no-io-" + kingstonFuryDevice.LedCount, callCount, w.Backend.CallCount);
			t.Check("frame/no-spd-quick-or-other-address-" + kingstonFuryDevice.LedCount, w.Backend.Log.All(((byte Addr, SmbusOp Op) x) => x.Addr == w.Address && x.Op.Protocol == SmbusProtocol.ByteData && x.Op.Write));
		}
		byte[] array4 = KingstonFuryProtocol.Colours(new Rgb8[1]
		{
			new Rgb8(1, 2, 3)
		}, 10);
		t.Check("frame/short-input-pads-black-and-retains-mapping", array4.AsSpan(0, 27).ToArray().All((byte value) => value == 0) && array4.AsSpan(27, 3).SequenceEqual(new byte[3] { 1, 2, 3 }));
		World world = new World(ddr5: true);
		KingstonFuryDevice kingstonFuryDevice2 = world.Detect();
		for (int num = 0; num < 80; num++)
		{
			world.Clock.Advance(250L);
			world.Apply(kingstonFuryDevice2, Frame(num, Enumerable.Repeat(new Rgb8((byte)num, 0, 0), 12).ToArray()));
		}
		t.Check("frame/twenty-seconds-four-fps-no-governor-trip", kingstonFuryDevice2.Port.Health == DeviceHealthState.Active && kingstonFuryDevice2.TakeFrameOutcome() == RgbFrameOutcome.CompletedChanged);
	}

	private static void Failures(RgbTest t)
	{
		World world = new World();
		world.Backend.FailAt[5] = TxResult.Nack;
		t.Check("failure/identity-read-fails-without-colour", world.Detect() == null && world.Writes.All(((byte Addr, SmbusOp Op) entry) => entry.Op.Command == 8));
		int callCount = world.Backend.CallCount;
		world.Family.BeginBusSession();
		world.Detect();
		t.Eq("failure/session-latch-survives-new-bus", callCount, world.Backend.CallCount);
		World world2 = new World(ddr5: true);
		KingstonFuryDevice kingstonFuryDevice = world2.Detect();
		world2.Backend.ResetCounters();
		world2.Backend.FailAt[7] = TxResult.Nack;
		world2.Apply(kingstonFuryDevice, Frame(1L, Enumerable.Repeat(new Rgb8(1, 2, 3), 12).ToArray()));
		t.Check("failure/first-frame-stops-on-first-bad-colour", world2.Backend.CallCount == 7 && kingstonFuryDevice.Port.Health == DeviceHealthState.Active && kingstonFuryDevice.TakeFrameOutcome() == RgbFrameOutcome.Failed && kingstonFuryDevice.TakeFault() == null);
		world2.Apply(kingstonFuryDevice, Frame(2L, new Rgb8(4, 5, 6)));
		t.Eq("failure/transient-backoff-no-immediate-traffic", 7, world2.Backend.CallCount);
		world2.Clock.Advance(1000L);
		world2.Apply(kingstonFuryDevice, Frame(3L, Enumerable.Repeat(new Rgb8(4, 5, 6), 12).ToArray()));
		t.Check("failure/next-frame-reasserts-complete-state", kingstonFuryDevice.Port.Health == DeviceHealthState.Active && !world2.Transaction && kingstonFuryDevice.TakeFrameOutcome() == RgbFrameOutcome.CompletedChanged && world2.Controller.Regs[80] == 4);
		world2.Controller.OnWrite = (SmbusOp operation) => operation.Command < 80;
		for (int num = 0; num < 8; num++)
		{
			world2.Clock.Advance(6000L);
			world2.Apply(kingstonFuryDevice, Frame(10 + num, new Rgb8((byte)(num + 20), 0, 0)));
		}
		t.Check("failure/persistent-error-disables-and-reports-ddr5-fault", kingstonFuryDevice.Port.Health == DeviceHealthState.Disabled && kingstonFuryDevice.TakeFault() == "fury_ddr5_io");
		int callCount2 = world2.Backend.CallCount;
		world2.Clock.Advance(10000L);
		world2.Apply(kingstonFuryDevice, Frame(2L, new Rgb8(4, 5, 6)));
		t.Eq("failure/disabled-device-no-more-traffic", callCount2, world2.Backend.CallCount);
		World world3 = new World();
		world3.Mutex.Script.Enqueue(SmbusMutexWait.Timeout);
		t.Check("failure/mutex-aborts-without-latching-absence", world3.Detect() == null && world3.Family.LastAbort == "timeout" && world3.Backend.CallCount == 0);
		t.Check("failure/mutex-next-pass-can-identify", world3.Detect() != null);
	}

	private static void Recovery(RgbTest t)
	{
		bool[] array = new bool[2] { false, true };
		foreach (bool flag in array)
		{
			TxResult[] array2 = new TxResult[2]
			{
				TxResult.Nack,
				TxResult.Aborted
			};
			for (int j = 0; j < array2.Length; j++)
			{
				TxResult value = array2[j];
				string[] array3 = new string[3] { "begin", "colour", "end" };
				foreach (string text in array3)
				{
					World world = new World(flag);
					KingstonFuryDevice kingstonFuryDevice = world.Detect();
					Rgb8[] array4 = Enumerable.Repeat(new Rgb8(11, 22, 33), kingstonFuryDevice.LedCount).ToArray();
					Rgb8[] colours = Enumerable.Repeat(new Rgb8(44, 55, 66), kingstonFuryDevice.LedCount).ToArray();
					world.Apply(kingstonFuryDevice, Frame(1L, array4));
					world.Clock.Advance(1000L);
					world.Backend.ResetCounters();
					int num = ((text == "begin") ? 1 : ((text == "colour") ? 2 : (2 + kingstonFuryDevice.LedCount * 3)));
					world.Backend.FailAt[num] = value;
					world.Apply(kingstonFuryDevice, Frame(2L, colours));
					string text2 = (flag ? "ddr5-" : "ddr4-") + value.ToString().ToLowerInvariant() + "-" + text;
					RgbFrameOutcome rgbFrameOutcome = kingstonFuryDevice.TakeFrameOutcome();
					string row = "recovery/first-error-stops-" + text2;
					bool flag2 = world.Backend.CallCount == num;
					if (flag2)
					{
						bool flag3 = (uint)(rgbFrameOutcome - 1) <= 1u;
						flag2 = !flag3;
					}
					t.Check(row, flag2 && !world.Mutex.Held);
					world.Clock.Advance(1000L);
					world.Backend.ResetCounters();
					world.Apply(kingstonFuryDevice, Frame(3L, array4));
					byte[] array5 = array4.Reverse().SelectMany((Rgb8 c) => new byte[3] { c.R, c.G, c.B }).ToArray();
					t.Check("recovery/reverted-frame-reasserts-all-state-" + text2, kingstonFuryDevice.TakeFrameOutcome() == RgbFrameOutcome.CompletedChanged && !world.Transaction && world.Controller.Regs.AsSpan(80, array5.Length).SequenceEqual(array5) && world.Writes.Any(((byte Addr, SmbusOp Op) entry) => entry.Op.Command == 9));
				}
			}
		}
	}

	private static void LiveAdmissionResults(RgbTest t)
	{
		bool[] array = new bool[2] { false, true };
		foreach (bool flag in array)
		{
			bool[] array2 = new bool[2] { false, true };
			foreach (bool throwing in array2)
			{
				int[] array3 = new int[2] { 1, 2 };
				for (int k = 0; k < array3.Length; k++)
				{
					int boundary = array3[k];
					TxResult[] array4 = new TxResult[4]
					{
						TxResult.Nack,
						TxResult.BusError,
						TxResult.Timeout,
						TxResult.Aborted
					};
					for (int l = 0; l < array4.Length; l++)
					{
						TxResult value = array4[l];
						World world = new World(flag);
						world.Backend.FailAt[boundary] = value;
						world.Backend.OnXfer = (int call) =>
						{
							if (call == boundary)
							{
								world.RamAllowed = false;
								world.ThrowPermission = throwing;
							}
						};
						string text = (flag ? "ddr5/" : "ddr4/") + (throwing ? "throw/" : "deny/") + boundary + "/" + value;
						t.Check("live-results/probe/" + text + "/held-before-result", world.Detect() == null && world.Backend.CallCount == boundary && world.Family.LastAbort == "held" && !world.Bus.HasPermit(world.Address) && !world.Mutex.Held && !world.Writes.Any());
						world.Backend.OnXfer = null;
						world.ThrowPermission = false;
						world.RamAllowed = true;
						world.Clock.Advance(2000L);
						world.Backend.ResetCounters();
						world.Family.BeginBusSession();
						t.Check("live-results/probe/" + text + "/restoration-not-permanently-rejected", world.Detect() != null && world.EndCount == 2 && !world.Transaction && world.Bus.HasPermit(world.Address));
					}
				}
			}
		}
		array = new bool[2] { false, true };
		foreach (bool flag2 in array)
		{
			TxResult[] array4 = new TxResult[4]
			{
				TxResult.Nack,
				TxResult.BusError,
				TxResult.Timeout,
				TxResult.Aborted
			};
			for (int j = 0; j < array4.Length; j++)
			{
				TxResult txResult = array4[j];
				World world2 = new World(flag2);
				world2.Backend.FailAt[3] = txResult;
				world2.Backend.OnXfer = (int call) =>
				{
					if (call == 3)
					{
						world2.RamAllowed = false;
					}
				};
				string text2 = (flag2 ? "ddr5/" : "ddr4/") + txResult;
				t.Check("live-results/begin-error/" + text2 + "/held-does-not-claim-begin", world2.Detect() == null && world2.Family.LastAbort == "held" && world2.Backend.CallCount == 3 && !world2.Transaction && world2.EndCount == 0 && !world2.Bus.HasPermit(world2.Address) && !world2.Mutex.Held);
				world2.Backend.OnXfer = null;
				world2.RamAllowed = true;
				world2.Clock.Advance(2000L);
				world2.Backend.ResetCounters();
				world2.Family.BeginBusSession();
				GuardedSmbus guardedSmbus = new GuardedSmbus(world2.Backend, world2.Mutex, world2.Hold, world2.Clock, world2.Backend.Gen);
				IReadOnlyList<IRgbDevice> readOnlyList = world2.Family.Detect(guardedSmbus, new RgbPlatformFacts(world2.Smbios), world2.Context);
				t.Check("live-results/begin-error/" + text2 + "/preserves-only-real-native-fault", (txResult == TxResult.Aborted) ? (readOnlyList.Count == 1 && world2.EndCount == 2 && !world2.Transaction && guardedSmbus.HasPermit(world2.Address)) : (readOnlyList.Count == 0 && !world2.Backend.Log.Any(((byte Addr, SmbusOp Op) entry) => entry.Addr == world2.Address) && !guardedSmbus.HasPermit(world2.Address)));
			}
		}
		array = new bool[2] { false, true };
		foreach (bool flag3 in array)
		{
			string[] array5 = new string[6] { "first-pwm", "second-pwm", "unstable-pwm", "signature", "model", "unstable-model" };
			foreach (string text3 in array5)
			{
				World world3 = new World(flag3);
				int k;
				bool flag4;
				switch (text3)
				{
				case "first-pwm":
					k = 1;
					break;
				case "second-pwm":
				case "unstable-pwm":
					flag4 = true;
					goto IL_06f7;
				default:
					{
						flag4 = false;
						goto IL_06f7;
					}
					IL_06f7:
					if (flag4)
					{
						k = 2;
					}
					else
					{
						k = ((text3 == "unstable-model") ? 16 : 9);
					}
					break;
				}
				int boundary2 = k;
				switch (text3)
				{
				case "first-pwm":
					world3.Pwm = 114;
					break;
				case "second-pwm":
					world3.SecondPwm = (byte)120;
					break;
				case "unstable-pwm":
					world3.SecondPwm = (byte)1;
					break;
				case "signature":
					world3.Signature = "NOPE";
					break;
				case "model":
					world3.Model = byte.MaxValue;
					break;
				case "unstable-model":
					world3.SecondModel = (byte)(flag3 ? 17 : 33);
					break;
				}
				world3.Backend.OnXfer = (int call) =>
				{
					if (call == boundary2)
					{
						world3.RamAllowed = false;
					}
				};
				string text4 = (flag3 ? "ddr5/" : "ddr4/") + text3;
				t.Check("live-results/mismatch/" + text4 + "/held-with-completed-end-preserved", world3.Detect() == null && world3.Backend.CallCount == boundary2 && world3.Family.LastAbort == "held" && !world3.Bus.HasPermit(world3.Address) && !world3.Mutex.Held && !world3.Transaction && world3.EndCount == ((boundary2 == 16) ? 2 : ((boundary2 == 9) ? 1 : 0)));
				world3.Backend.OnXfer = null;
				world3.RamAllowed = true;
				world3.Pwm = 0;
				world3.SecondPwm = null;
				world3.PwmReads = 0;
				world3.Signature = "FURY";
				world3.Model = (byte)(flag3 ? 16 : 35);
				world3.SecondModel = null;
				world3.EndCount = 0;
				world3.Clock.Advance(2000L);
				world3.Backend.ResetCounters();
				world3.Family.BeginBusSession();
				t.Check("live-results/mismatch/" + text4 + "/restoration-revalidates", world3.Detect() != null && world3.EndCount == 2 && !world3.Transaction && world3.Bus.HasPermit(world3.Address));
			}
		}
		array = new bool[2] { false, true };
		foreach (bool flag5 in array)
		{
			int[] array3 = new int[6] { 4, 8, 9, 11, 15, 16 };
			for (int j = 0; j < array3.Length; j++)
			{
				int boundary3 = array3[j];
				TxResult[] array4 = new TxResult[3]
				{
					TxResult.Nack,
					TxResult.BusError,
					TxResult.Timeout
				};
				for (int k = 0; k < array4.Length; k++)
				{
					TxResult value2 = array4[k];
					World world4 = new World(flag5);
					world4.Backend.FailAt[boundary3] = value2;
					world4.Backend.OnXfer = (int call) =>
					{
						if (call == boundary3)
						{
							world4.RamAllowed = false;
						}
					};
					string text5 = (flag5 ? "ddr5/" : "ddr4/") + boundary3 + "/" + value2;
					t.Check("live-results/open-identity/" + text5 + "/incomplete-without-cleanup", world4.Detect() == null && world4.Family.LastAbort == "identity_incomplete" && world4.Transaction && world4.Backend.CallCount == boundary3 && world4.EndCount == ((boundary3 >= 11) ? 1 : 0) && !world4.Bus.HasPermit(world4.Address) && !world4.Mutex.Held && world4.Writes.All(((byte Addr, SmbusOp Op) entry) => entry.Op.Command == 8));
					world4.Backend.OnXfer = null;
					world4.RamAllowed = true;
					world4.Clock.Advance(2000L);
					world4.Backend.ResetCounters();
					world4.Family.BeginBusSession();
					GuardedSmbus guardedSmbus2 = new GuardedSmbus(world4.Backend, world4.Mutex, world4.Hold, world4.Clock, world4.Backend.Gen);
					t.Check("live-results/open-identity/" + text5 + "/reopen-remains-quarantined", world4.Family.Detect(guardedSmbus2, new RgbPlatformFacts(world4.Smbios), world4.Context).Count == 0 && world4.Family.LastAbort == "identity_incomplete" && world4.Transaction && !world4.Backend.Log.Any(((byte Addr, SmbusOp Op) entry) => entry.Addr == world4.Address) && !guardedSmbus2.HasPermit(world4.Address));
				}
			}
		}
	}

	private static void LiveAdmission(RgbTest t)
	{
		bool[] array = new bool[2] { false, true };
		foreach (bool flag in array)
		{
			World world = new World
			{
				RamAllowed = false,
				ThrowPermission = flag
			};
			string text = (flag ? "throw" : "initial");
			t.Check("live-admission/" + text + "-zero-io", world.Detect() == null && world.Backend.CallCount == 0 && world.Mutex.AcquireCalls == 0 && world.Family.LastAbort == "held");
			world.ThrowPermission = false;
			world.RamAllowed = true;
			t.Check("live-admission/" + text + "-restoration-rechecks-full-identity", world.Detect() != null && world.EndCount == 2 && !world.Transaction);
		}
		array = new bool[2] { false, true };
		foreach (bool flag2 in array)
		{
			int num = 1;
			while (num <= 16)
			{
				int at = num;
				World world2 = new World(flag2);
				world2.Backend.OnXfer = (int call) =>
				{
					if (call == at)
					{
						world2.RamAllowed = false;
					}
				};
				KingstonFuryDevice kingstonFuryDevice = world2.Detect();
				if (at >= 10)
				{
					if (at <= 15)
					{
						goto IL_01c1;
					}
				}
				else if (at >= 3 && at <= 8)
				{
					goto IL_01c1;
				}
				bool flag3 = false;
				goto IL_01c9;
				IL_01c9:
				bool flag4 = flag3;
				string text2 = (flag4 ? "identity_incomplete" : "held");
				string text3 = (flag2 ? "ddr5/" : "ddr4/") + at;
				t.Check("live-admission/" + text3 + "/stops-at-admitted-native-call", kingstonFuryDevice == null && world2.Backend.CallCount == at && world2.Family.LastAbort == text2 && !world2.Bus.HasPermit(world2.Address) && !world2.Mutex.Held);
				t.Check("live-admission/" + text3 + "/no-post-cancel-cleanup-or-colour", world2.Writes.All(((byte Addr, SmbusOp Op) entry) => entry.Op.Command == 8) && world2.EndCount == ((at >= 16) ? 2 : ((at >= 9) ? 1 : 0)) && world2.Transaction == flag4);
				world2.Backend.OnXfer = null;
				world2.RamAllowed = true;
				world2.Clock.Advance(2000L);
				world2.Backend.ResetCounters();
				KingstonFuryDevice kingstonFuryDevice2 = world2.Detect();
				t.Check("live-admission/" + text3 + "/restoration-respects-open-transaction", (!flag4) ? (kingstonFuryDevice2 != null && !world2.Transaction && Enumerable.Count(world2.Backend.Log, ((byte Addr, SmbusOp Op) entry) => entry.Addr == world2.Address && entry.Op.Write && entry.Op.Command == 8 && entry.Op.Data[0] == 83) == 2) : (kingstonFuryDevice2 == null && world2.Family.LastAbort == "identity_incomplete" && !world2.Backend.Log.Any(((byte Addr, SmbusOp Op) entry) => entry.Addr == world2.Address)));
				if (flag4)
				{
					world2.Family.BeginBusSession();
					world2.Backend.ResetCounters();
					GuardedSmbus guardedSmbus = new GuardedSmbus(world2.Backend, world2.Mutex, world2.Hold, world2.Clock, world2.Backend.Gen);
					IReadOnlyList<IRgbDevice> readOnlyList = world2.Family.Detect(guardedSmbus, new RgbPlatformFacts(world2.Smbios), world2.Context);
					t.Check("live-admission/" + text3 + "/reopen-does-not-replay-incomplete-identity", readOnlyList.Count == 0 && world2.Family.LastAbort == "identity_incomplete" && !world2.Backend.Log.Any(((byte Addr, SmbusOp Op) entry) => entry.Addr == world2.Address) && !guardedSmbus.HasPermit(world2.Address));
				}
				num++;
				continue;
				IL_01c1:
				flag3 = true;
				goto IL_01c9;
			}
		}
		World failedEnd = new World();
		failedEnd.Backend.FailAt[9] = TxResult.Timeout;
		failedEnd.Backend.OnXfer = (int call) =>
		{
			if (call == 9)
			{
				failedEnd.RamAllowed = false;
			}
		};
		t.Check("live-admission/end-error-never-claims-transaction-complete", failedEnd.Detect() == null && failedEnd.Family.LastAbort == "identity_incomplete" && failedEnd.Transaction && failedEnd.Backend.CallCount == 9 && failedEnd.EndCount == 0 && !failedEnd.Bus.HasPermit(failedEnd.Address));
		World world3 = new World();
		KingstonFuryDevice kingstonFuryDevice3 = world3.Detect();
		world3.Backend.ResetCounters();
		world3.RamAllowed = false;
		t.Check("live-admission/existing-controller-permit-survives-denied-rescan", world3.Detect() == null && world3.Backend.CallCount == 0 && world3.Bus.HasPermit(world3.Address) && kingstonFuryDevice3.Port.Health == DeviceHealthState.Identified);
		world3.RamAllowed = true;
		world3.Clock.Advance(2000L);
		world3.Apply(kingstonFuryDevice3, Frame(100L, new Rgb8(8, 9, 10)));
		t.Check("live-admission/existing-controller-remains-usable", kingstonFuryDevice3.TakeFrameOutcome() == RgbFrameOutcome.CompletedChanged && !world3.Transaction);
	}
}
