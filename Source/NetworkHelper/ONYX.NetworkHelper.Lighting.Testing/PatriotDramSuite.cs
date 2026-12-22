using System;
using System.Linq;
using ONYX.NetworkHelper.Lighting.Drivers;
using ONYX.Rgb;
using ONYX.Rgb.Testing;

namespace ONYX.NetworkHelper.Lighting.Testing;

public sealed class PatriotDramSuite : IRgbSelftestSuite
{
	private sealed class World
	{
		internal Func<bool>? RamAllowed;

		public readonly RgbTrace Trace = new RgbTrace();

		public readonly FakeClock Clock = new FakeClock(1000000L);

		public readonly HoldGate Hold = new HoldGate();

		public readonly SimSmbusBackend Backend;

		public readonly FakeSmbusMutex Mutex;

		public readonly GuardedSmbus Bus;

		public readonly PatriotDramFamily Family = new PatriotDramFamily();

		public readonly RgbDriverContext Ctx;

		public readonly RgbPlatformFacts Facts;

		public SimSmbusDevice? Controller;

		public int ReadsAt77;

		public World(SmbiosInfo smbios, bool present = true, SmbusDimmGen gen = SmbusDimmGen.Ddr4)
		{
			Backend = new SimSmbusBackend(Trace, isPiix4: false, gen);
			Mutex = new FakeSmbusMutex(Trace);
			Hold.SetPolicy(RgbPolicy.Animate);
			Bus = new GuardedSmbus(Backend, Mutex, Hold, Clock, gen);
			Ctx = new RgbDriverContext
			{
				Clock = Clock,
				Host = RgbHostKind.Helper,
				Hold = Hold,
				RamDetectionAllowed = () => RamAllowed?.Invoke() ?? true
			};
			Facts = new RgbPlatformFacts(smbios);
			if (present)
			{
				Controller = Backend.AddDevice(119);
				Controller.OnRead = (SmbusOp _) =>
				{
					ReadsAt77++;
					return new byte[1];
				};
				Controller.OnWrite = (SmbusOp _) => true;
			}
			RgbLog.ResetLatchesForTest();
			RgbSelftestRunner.Capture.Clear();
		}

		public PatriotDramDevice? Detect()
		{
			return Family.Detect(Bus, Facts, Ctx).OfType<PatriotDramDevice>().SingleOrDefault();
		}

		public string Wire()
		{
			return string.Join(" ", from l in Backend.Log
				where l.Addr == 119 && l.Op.Write
				select "W(" + l.Op.Command.ToString("X2") + "," + l.Op.Data[0].ToString("X2") + ")");
		}
	}

	private static readonly Rgb8[] Pv1 = new Rgb8[5]
	{
		new Rgb8(byte.MaxValue, 0, 0),
		new Rgb8(0, byte.MaxValue, 0),
		new Rgb8(0, 0, byte.MaxValue),
		new Rgb8(byte.MaxValue, byte.MaxValue, byte.MaxValue),
		new Rgb8(18, 52, 86)
	};

	public string Name => "patriot-dram";

	public int Order => 35;

	public RgbHostKind Host => RgbHostKind.Helper;

	public void Run(RgbTest t)
	{
		LiveCancellation(t);
		Gate(t);
		Frames(t);
		Presence(t);
		Refusals(t);
		Ownership(t);
		Binding(t);
	}

	private static SmbiosMemory M(string mfr, string part, int type = 26, string loc = "DIMM_A2")
	{
		return new SmbiosMemory(loc, mfr, part, type);
	}

	private static SmbiosInfo Info(params SmbiosMemory[] m)
	{
		return new SmbiosInfo("ASUSTeK COMPUTER INC.", "PRIME Z390-A", m);
	}

	private static SmbiosInfo Steel()
	{
		return Info(M("Unknown", "PVSR416G360C0   "), M("Unknown", "PVSR416G360C0   ", 26, "DIMM_B2"));
	}

	private static SmbiosInfo Viper()
	{
		return Info(M("Patriot", "PVR416G320C6    "), M("Patriot", "PVR416G320C6    ", 26, "DIMM_B2"));
	}

	private static RgbOutput Frame(long rev, params Rgb8[] c)
	{
		return new RgbOutput
		{
			Kind = RgbOutputKind.Frame,
			Frame = c,
			Revision = rev
		};
	}

	private static void Gate(RgbTest t)
	{
		(string, SmbiosInfo, string)[] array = new (string, SmbiosInfo, string)[15]
		{
			("pv8/steel-unknown-mfr", Steel(), "Steel/ok"),
			("pv8/steel-empty-mfr", Info(M("", "PVSR432G320C8K"), M("", "PVSR432G320C8K")), "Steel/ok"),
			("audit/steel-conflicting-vendor-refused", Info(M("G.Skill", "PVSR432G320C8K")), "None/manufacturer"),
			("pv8/viper-patriot", Viper(), "Viper/ok"),
			("pv8/viper-jep106-short", Info(M("8502", "PVR416G320C6"), M("0x0502", "PVR416G320C6")), "Viper/ok"),
			("pv8/viper-jep106-long", Info(M("7F7F7F7F7F020000", "PVR416G320C6"), M("7F7F7F7F7F020000", "PVR416G320C6")), "Viper/ok"),
			("pv8/viper-unknown-mfr-fails", Info(M("Unknown", "PVR416G320C6"), M("Unknown", "PVR416G320C6")), "None/manufacturer"),
			("pv8/mixed-families-fail", Info(M("Patriot", "PVR416G320C6"), M("Unknown", "PVSR416G360C0")), "None/mixed"),
			("pv8/steel-plus-gskill-fails", Info(M("Unknown", "PVSR416G360C0"), M("G.Skill", "F4-3600C16-8GTZR")), "None/mixed"),
			("pv8/steel-plus-non-rgb-patriot-fails", Info(M("Unknown", "PVSR416G360C0"), M("Patriot", "PVS416G360C8")), "None/mixed"),
			("pv8/steel-ddr4-plus-ddr5-fails", Info(M("Unknown", "PVSR416G360C0"), M("Unknown", "PVSR416G360C0", 34)), "None/not_ddr4"),
			("pv8/steel-plus-empty-part-fails", Info(M("Unknown", "PVSR416G360C0"), M("Unknown", "")), "None/mixed"),
			("pv8/ddr5-venom-disabled", Info(M("Patriot", "PVVR532G600C36", 34), M("Patriot", "PVVR532G600C36", 34)), "None/not_ddr4"),
			("pv8/kingston-not-patriot", Info(M("Kingston", "KF432C16BB/8"), M("Kingston", "KF432C16BB/8")), "None/no_patriot"),
			("pv8/no-modules", SmbiosInfo.Empty, "None/unknown")
		};
		for (int i = 0; i < array.Length; i++)
		{
			var (row, s, expected) = array[i];
			t.Eq(row, expected, G(s));
		}
		t.Eq("class/steel", "patriot_ddr4", PatriotDram.SmbiosClass(Steel()));
		t.Eq("audit/partial-patriot-visible", "patriot_other", PatriotDram.SmbiosClass(Info(M("Unknown", "PVSR432G320C8K"), M("Kingston", "KF432C16BB/8"))));
		World world = new World(Info(M("G.Skill", "PVSR432G320C8K")));
		t.Check("audit/conflicting-vendor-no-traffic", world.Detect() == null && world.Backend.CallCount == 0 && world.ReadsAt77 == 0);
		t.Eq("class/ddr5-venom", "patriot_ddr5", PatriotDram.SmbiosClass(Info(M("Patriot", "PVVR532G600C36", 34))));
		t.Check("class/non-rgb-patriot-no-row", PatriotDram.SmbiosClass(Info(M("Patriot", "PVS416G360C8"), M("Patriot", "PVS416G360C8"))) == null);
		t.Check("ramclass/patriot", RgbRamClass.Supported("patriot_ddr4") && !RgbRamClass.Supported("patriot_ddr5") && RgbRamClass.Display("patriot_ddr4") == "Patriot" && RgbRamClass.KnownBrand("patriot_other"));
		static string G(SmbiosInfo smbios)
		{
			string reason;
			return PatriotDram.Gate(smbios, out reason).ToString() + "/" + reason;
		}
	}

	private static void Frames(RgbTest t)
	{
		World world = new World(Steel());
		PatriotDramDevice patriotDramDevice = world.Detect();
		t.Check("steel/bound-no-traffic-in-detect", patriotDramDevice != null && patriotDramDevice.Sticks == 2 && patriotDramDevice.Name == "Patriot Viper Steel RGB" && patriotDramDevice.Id == "ram:p77" && world.Backend.CallCount == 0);
		patriotDramDevice.Apply(Frame(1L, Pv1));
		t.Eq("pv1/steel-five-colours", "W(17,FF) W(00,00) W(18,00) W(FF,00) W(19,00) W(00,FF) W(1A,FF) W(FF,FF) W(1B,12) W(34,56)", world.Wire());
		t.Eq("pv1/three-mutex-holds", 3, world.Mutex.AcquireCalls);
		int callCount = world.Backend.CallCount;
		patriotDramDevice.Apply(Frame(2L, Pv1));
		t.Eq("steel/same-frame-sends-nothing", callCount, world.Backend.CallCount);
		world.Backend.ResetCounters();
		world.Clock.Advance(1000L);
		patriotDramDevice.Apply(new RgbOutput
		{
			Kind = RgbOutputKind.Off,
			Revision = 3L
		});
		t.Eq("pv2/steel-off", "W(17,00) W(00,00) W(18,00) W(00,00) W(19,00) W(00,00) W(1A,00) W(00,00) W(1B,00) W(00,00)", world.Wire());
		World world2 = new World(Viper());
		PatriotDramDevice? patriotDramDevice2 = world2.Detect();
		patriotDramDevice2.Apply(Frame(1L, Pv1));
		t.Eq("pv4-pv5/viper-enter-then-colours", "W(FF,FF) W(FF,FF) W(01,04) W(00,00) W(03,07) W(00,00) W(3B,FF) W(00,00) W(3C,00) W(FF,00) W(3D,00) W(00,FF) W(3E,FF) W(FF,FF) W(3F,12) W(34,56)", world2.Wire());
		world2.Backend.ResetCounters();
		world2.Clock.Advance(1000L);
		patriotDramDevice2.Apply(new RgbOutput
		{
			Kind = RgbOutputKind.Off,
			Revision = 2L
		});
		t.Eq("pv6/viper-off", "W(FF,FF) W(FF,FF) W(01,04) W(00,00) W(03,07) W(00,00) W(3B,00) W(00,00) W(3C,00) W(00,00) W(3D,00) W(00,00) W(3E,00) W(00,00) W(3F,00) W(00,00)", world2.Wire());
		World world3 = new World(Steel());
		world3.Detect().Apply(Frame(1L, new Rgb8(54, 80, 55)));
		t.Check("pv13/command-bytes-are-not-addresses", world3.Wire().StartsWith("W(17,36) W(50,37)", StringComparison.Ordinal), world3.Wire());
		t.Check("pv13/control-address-36-denied", world3.Bus.Probe.ReadByteData(54, 0, out var value) == TxResult.Denied && world3.Bus.Probe.ReadByteData(80, 0, out value) == TxResult.Denied);
		t.Check("pv14/forbidden-trace", new World[3] { world, world2, world3 }.All((World x) => x.ReadsAt77 == 0 && x.Backend.Log.All(((byte Addr, SmbusOp Op) l) => l.Addr == 119 && l.Op.Write && l.Op.Protocol == SmbusProtocol.ByteData)));
	}

	private static void Presence(RgbTest t)
	{
		World world = new World(Steel(), present: false);
		PatriotDramDevice patriotDramDevice = world.Detect();
		patriotDramDevice.Apply(Frame(1L, Pv1));
		t.Check("pv9/absent-first-transaction-nack-only", world.Backend.CallCount == 1 && world.Wire() == "W(17,FF)" && ((SmbusDeviceHandle)patriotDramDevice.Port).Health == DeviceHealthState.Disabled, world.Wire());
		world.Clock.Advance(2000L);
		patriotDramDevice.Apply(Frame(2L, Pv1.Reverse().ToArray()));
		t.Eq("pv9/zero-further-transactions", 1, world.Backend.CallCount);
		t.Check("pv9/no-rebind-after-failure", world.Family.Detect(world.Bus, world.Facts, world.Ctx).Count == 0);
		World world2 = new World(Steel());
		PatriotDramDevice patriotDramDevice2 = world2.Detect();
		world2.Backend.FailAt[2] = TxResult.Nack;
		patriotDramDevice2.Apply(Frame(1L, Pv1));
		t.Check("pv11/half-frame-nack-disables-no-retry", world2.Backend.CallCount == 2 && ((SmbusDeviceHandle)patriotDramDevice2.Port).Health == DeviceHealthState.Disabled);
		world2.Clock.Advance(2000L);
		patriotDramDevice2.Apply(Frame(2L, Pv1.Reverse().ToArray()));
		t.Eq("pv11/zero-after", 2, world2.Backend.CallCount);
	}

	private static void Refusals(RgbTest t)
	{
		PatriotPolicy steel = new PatriotPolicy(PatriotKind.Steel);
		PatriotPolicy viper = new PatriotPolicy(PatriotKind.Viper);
		t.Check("pv7/viper-dark-mode-refused", !viper.AllowsBatch(F(3, 0, 0, 0)));
		t.Check("pv7/viper-raindrop-refused", !viper.AllowsBatch(F(3, 5, 100, 0)));
		t.Check("pv7/viper-aa-fa-refused", !viper.AllowsBatch(F(3, 170, 0, 0)) && !viper.AllowsBatch(F(3, 250, 0, 0)));
		t.Check("pv7/viper-old-direct-path-refused", !viper.AllowsBatch(F(48, byte.MaxValue, 0, 0)) && !viper.AllowsBatch(F(53, 1, 0, 0)));
		t.Check("pv7/viper-positive", viper.AllowsBatch(F(byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue)) && viper.AllowsBatch(F(3, 7, 0, 0)) && viper.AllowsBatch(F(63, 18, 52, 86)));
		t.Check("pv7/steel-exit-frame-refused", !steel.AllowsBatch(F(1, 1, 0, 0)) && !steel.AllowsBatch(F(byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue)) && !steel.AllowsBatch(F(3, 7, 0, 0)) && !steel.AllowsBatch(F(28, 0, 0, 0)));
		t.Check("pv7/steel-positive", steel.AllowsBatch(F(23, byte.MaxValue, 0, 0)) && steel.AllowsBatch(F(27, 18, 52, 86)));
		t.Check("policy/half-frame-refused", !steel.AllowsBatch(new SmbusOp[1] { SmbusOp.WriteByteData(23, byte.MaxValue) }));
		t.Check("policy/no-reads-ever", Enumerable.Range(0, 256).All((int r) => !steel.AllowsRead((byte)r) && !viper.AllowsRead((byte)r)));
		t.Check("policy/word-refused", !steel.AllowsWrite(23, SmbusProtocol.WordData, new byte[2]));
		World world = new World(Steel());
		SmbusDeviceHandle smbusDeviceHandle = (SmbusDeviceHandle)world.Detect().Port;
		TxResult txResult = smbusDeviceHandle.Execute(new SmbusBatch(F(1, 1, 0, 0)));
		TxResult txResult2 = smbusDeviceHandle.ReadByteData(23, out var _);
		t.Check("policy/through-handle-zero-traffic", txResult == TxResult.NotPermitted && txResult2 == TxResult.NotPermitted && world.Backend.CallCount == 0 && world.ReadsAt77 == 0, txResult.ToString() + " " + txResult2);
		static SmbusOp[] F(byte a, byte b, byte c, byte d)
		{
			return PatriotDram.Frame(a, b, c, d);
		}
	}

	private static void Ownership(RgbTest t)
	{
		SmbiosInfo smbios = Info(M("Unknown", "PVSR416G360C0"), M("G Skill Intl", "F4-3600C16-8GTZR"));
		t.Check("pv12c/mixed-nobody-owns-77", PatriotDram.Gate(smbios, out string reason) == PatriotKind.None && EneDramFamily.Gate(smbios, out reason, out EneBrand brand) == EneDramFamily.Path.None);
		SmbiosInfo smbios2 = Info(M("G Skill Intl", "PVSR416G360C0"), M("G Skill Intl", "F4-3600C16-8GTZR"));
		t.Check("pv12/ene-refuses-patriot-looking-part", EneDramFamily.Gate(smbios2, out string reason2, out brand) == EneDramFamily.Path.None && reason2 == "mixed");
		SmbiosInfo smbios3 = Info(M("G Skill Intl", "F4-3600C16-8GTZR"), M("G Skill Intl", "F4-3600C16-8GTZR"));
		World world = new World(smbios3);
		t.Check("pv12b/all-gskill-patriot-sends-nothing", world.Detect() == null && world.Backend.CallCount == 0 && EneDramFamily.Gate(smbios3, out reason, out brand) == EneDramFamily.Path.Ddr4);
	}

	private static void Binding(RgbTest t)
	{
		RgbDeviceCaps caps = new RgbDeviceCaps(RgbClass.SmbusRam, RgbHwModes.None, 4, HwSpeed: false, HwBrightness: false, PreferHwForFree: false);
		World w4 = new World(Steel());
		t.Check("bind/only-0x77", Throws(() =>
		{
			w4.Bus.BindWithoutProbe(112, new PatriotPolicy(PatriotKind.Steel), caps, "x");
		}));
		World w5 = new World(Steel(), present: true, SmbusDimmGen.Ddr5);
		t.Check("bind/only-ddr4-bus", Throws(() =>
		{
			w5.Bus.BindWithoutProbe(119, new PatriotPolicy(PatriotKind.Steel), caps, "x");
		}));
		t.Check("bind/policy-must-refuse-reads", Throws(() =>
		{
			w4.Bus.BindWithoutProbe(119, EneIdentityPolicy.Instance, caps, "x");
		}));
		t.Check("bind/normal-bind-still-needs-evidence", Throws(() =>
		{
			w4.Bus.Bind(119, new PatriotPolicy(PatriotKind.Steel), caps, "x");
		}));
		t.Check("bind/positive", !Throws(() =>
		{
			w4.Bus.BindWithoutProbe(119, new PatriotPolicy(PatriotKind.Steel), caps, "x");
		}));
		static bool Throws(Action a)
		{
			try
			{
				a();
				return false;
			}
			catch (InvalidOperationException)
			{
				return true;
			}
		}
	}

	private static void LiveCancellation(RgbTest t)
	{
		for (int deniedAt = 1; deniedAt <= 3; deniedAt++)
		{
			World world = new World(Viper());
			int calls = 0;
			world.RamAllowed = () => ++calls < deniedAt;
			t.Check("live-cancel/publication-boundary-" + deniedAt, world.Detect() == null && world.Family.LastAbort == "held" && !world.Bus.HasPermit(119) && world.Backend.CallCount == 0);
			world.RamAllowed = () => true;
			t.Check("live-cancel/restored-publication-" + deniedAt, world.Detect() != null && world.Backend.CallCount == 0);
		}
	}
}
