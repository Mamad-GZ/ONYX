using System;
using System.Collections.Generic;
using System.Linq;
using ONYX.NetworkHelper.Lighting.Drivers;
using ONYX.NetworkHelper.Lighting.Host;
using ONYX.Rgb;
using ONYX.Rgb.Testing;

namespace ONYX.NetworkHelper.Lighting.Testing;

public sealed class CorsairDramSuite : IRgbSelftestSuite
{
	private sealed class TraceClock : IRgbClock
	{
		private readonly FakeClock _c;

		private readonly RgbTrace _t;

		public long NowMs => _c.NowMs;

		public DateTime UtcNow => _c.UtcNow;

		public TraceClock(FakeClock c, RgbTrace t)
		{
			_c = c;
			_t = t;
		}

		public void Sleep(int ms)
		{
			_t.Add("sleep " + ms);
			_c.Sleep(ms);
		}
	}

	private sealed class Stick
	{
		public SimSmbusDevice Dev { get; }

		public byte[] Info { get; }

		public int Index { get; set; }

		public Queue<byte> CrcScript { get; } = new Queue<byte>();

		public Stick(SimSmbusDevice dev, byte[] info)
		{
			Dev = dev;
			Info = info;
		}
	}

	private sealed class World
	{
		internal Func<bool>? RamAllowed;

		public readonly RgbTrace Trace = new RgbTrace();

		public readonly FakeClock Fake = new FakeClock(1000000L);

		public readonly TraceClock Clock;

		public readonly HoldGate Hold = new HoldGate();

		public readonly SimSmbusBackend Backend;

		public readonly FakeSmbusMutex Mutex;

		public readonly GuardedSmbus Bus;

		public readonly CorsairDramFamily Family = new CorsairDramFamily();

		public readonly RgbDriverContext Ctx;

		public RgbPlatformFacts Facts;

		public Action<int>? Extra;

		public int OutOfWindow;

		public byte WindowLo = 88;

		public byte WindowHi = 95;

		public int DeniedTotal;

		public bool ExpectDenied;

		private readonly Dictionary<byte, Stick> _sticks = new Dictionary<byte, Stick>();

		public World(CorsairDramSuite owner, RgbPlatformFacts? facts = null, SmbusDimmGen gen = SmbusDimmGen.Ddr4)
		{
			Clock = new TraceClock(Fake, Trace);
			Backend = new SimSmbusBackend(Trace, isPiix4: false, gen);
			if (gen == SmbusDimmGen.Ddr5Corsair)
			{
				WindowLo = 24;
				WindowHi = 27;
			}
			Mutex = new FakeSmbusMutex(Trace);
			Hold.SetPolicy(RgbPolicy.Animate);
			Bus = new GuardedSmbus(Backend, Mutex, Hold, Clock, Backend.Gen);
			Ctx = new RgbDriverContext
			{
				Clock = Clock,
				Host = RgbHostKind.Helper,
				Hold = Hold,
				RamDetectionAllowed = () => RamAllowed?.Invoke() ?? true
			};
			Facts = facts ?? Ddr4Corsair();
			Backend.OnXfer = OnXfer;
			RgbLog.ResetLatchesForTest();
			RgbSelftestRunner.Capture.Clear();
			RgbSelftestRunner.Capture.Trace = Trace;
			owner._worlds.Add(this);
		}

		public Stick AddStick(byte addr, byte fam, byte ver, byte[] info, byte? crcOverride = null)
		{
			SimSmbusDevice simSmbusDevice = Backend.AddDevice(addr);
			simSmbusDevice.Regs[67] = fam;
			simSmbusDevice.Regs[68] = ver;
			simSmbusDevice.Regs[66] = crcOverride ?? CorsairDramCrc8.Compute(info);
			Stick stick = new Stick(simSmbusDevice, info);
			_sticks[addr] = stick;
			return stick;
		}

		private void OnXfer(int index)
		{
			List<(byte Addr, SmbusOp Op)> log = Backend.Log;
			var (b, smbusOp) = log[log.Count - 1];
			if (b < WindowLo || b > WindowHi)
			{
				OutOfWindow++;
			}
			if (_sticks.TryGetValue(b, out Stick value))
			{
				if (smbusOp.Write && smbusOp.Command == 33)
				{
					value.Index = 0;
				}
				else if (!smbusOp.Write && smbusOp.Command == 64)
				{
					value.Dev.Regs[64] = value.Info[value.Index % value.Info.Length];
					value.Index++;
				}
				else if (!smbusOp.Write && smbusOp.Command == 66 && value.CrcScript.Count > 0)
				{
					value.Dev.Regs[66] = value.CrcScript.Dequeue();
				}
			}
			Extra?.Invoke(index);
		}

		public IReadOnlyList<IRgbDevice> Detect()
		{
			return Family.Detect(Bus, Facts, Ctx);
		}

		public List<(byte Addr, SmbusOp Op)> To(byte addr)
		{
			return Backend.Log.Where(((byte Addr, SmbusOp Op) l) => l.Addr == addr).ToList();
		}

		public string Ops(byte addr)
		{
			return string.Join(" ", from l in To(addr)
				select (l.Op.Write ? "w" : "r") + l.Op.Command.ToString("X2"));
		}

		public string Wire()
		{
			return string.Join(" | ", Trace.Events.Where((string e) => e.StartsWith("mutex", StringComparison.Ordinal) || e.StartsWith("xfer", StringComparison.Ordinal)));
		}

		public void Reset()
		{
			DeniedTotal += Backend.DeniedCount;
			Backend.ResetCounters();
			Mutex.ResetCounters();
			Trace.Clear();
			RgbSelftestRunner.Capture.Clear();
		}

		public bool SleepInsideHold()
		{
			bool flag = false;
			foreach (string @event in Trace.Events)
			{
				if (@event == "mutex+")
				{
					flag = true;
				}
				else if (@event == "mutex-")
				{
					flag = false;
				}
				else if (flag && @event.StartsWith("sleep", StringComparison.Ordinal))
				{
					return true;
				}
			}
			return false;
		}
	}

	private readonly List<World> _worlds = new List<World>();

	private const string V3InfoHex = "1C 1B 00 06 00 00 00 00 05 02 2C 01 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 04 00 00 00";

	private const string V4Block31 = "0C 10 20 30 10 20 30 10 20 30 10 20 30 10 20 30 10 20 30 10 20 30 10 20 30 10 20 30 10 20 30 00";

	private const string V4Block32 = "00 00 00 00 00 65";

	private const string V5Frame = "0A FF 00 00 FF 00 00 FF 00 00 FF 00 00 FF 00 00 FF 00 00 FF 00 00 FF 00 00 FF 00 00 FF 00 00 6C";

	private const string V6RevBlock31 = "0C DC 23 40 C8 37 40 B4 4B 40 A0 5F 40 8C 73 40 78 87 40 64 9B 40 50 AF 40 3C C3 40 28 D7 40 14";

	private const string V6RevBlock32 = "EB 40 00 FF 40 50";

	private const string V6PlainBlock31 = "0C 00 FF 40 14 EB 40 28 D7 40 3C C3 40 50 AF 40 64 9B 40 78 87 40 8C 73 40 A0 5F 40 B4 4B 40 C8";

	private const string V6PlainBlock32 = "37 40 DC 23 40 47";

	private const string V7Frame = "06 00 00 FF 00 00 FF 00 00 FF 00 00 FF 00 00 FF 00 00 FF 9A 00 00 00 00 00 00 00 00 00 00 00 00";

	private const string V8White50 = "0A 80 80 80 80 80 80 80 80 80 80 80 80 80 80 80 80 80 80 80 80 80 80 80 80 80 80 80 80 80 80 F9";

	private const string V8Off10 = "0A 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 BB";

	private const string V8Off12Block31 = "0C 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00";

	private const string V8Off12Block32 = "00 00 00 00 00 56";

	private const string V9Words = "(90,0A,FF) (A0,00,FF) (AF,00,00) (AF,00,00) (A0,FF,00) (A0,FF,00) (A0,00,FF) (A0,00,FF) (AF,00,00) (AF,00,00) (A0,FF,00) (A0,FF,00) (A0,00,6C)";

	private static readonly byte[] V3Info = H("1C 1B 00 06 00 00 00 00 05 02 2C 01 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 04 00 00 00");

	private static readonly Rgb8 Red = new Rgb8(byte.MaxValue, 0, 0);

	private static readonly Rgb8 Blue = new Rgb8(0, 0, byte.MaxValue);

	public string Name => "corsair-dram";

	public int Order => 33;

	public RgbHostKind Host => RgbHostKind.Helper;

	public void Run(RgbTest t)
	{
		LiveCancellation(t);
		Crc(t);
		Frames(t);
		Models(t);
		Policies(t);
		SmbiosGate(t);
		UnknownManufacturerField(t);
		IdentityAudit(t);
		ZeroTraffic(t);
		IdentityScan(t);
		Invariant1Rows(t);
		InfoRead(t);
		EnableCombos(t);
		PidEdges(t);
		Apply(t);
		FailureIsolation(t);
		HoldAndRate(t);
		DropAndRecover(t);
		Registry(t);
		Ddr5(t);
		AddressWindow(t);
	}

	private static byte[] Hex(string s)
	{
		return Convert.FromHexString(s.Replace(" ", ""));
	}

	private void UnknownManufacturerField(RgbTest t)
	{
		RgbPlatformFacts rgbPlatformFacts = Mem(Mod5("DIMMB2", "CMH16GX5M1B5600Z40", "Unknown"));
		t.Check("field-unknown/exact-sku-ddr5-gate", new CorsairDramFamily().PreGate(rgbPlatformFacts, out string reason) && reason == "ok" && CorsairDramFamily.Ddr5Gate(rgbPlatformFacts.Smbios));
		t.Eq("field-unknown/host-class-for-consent", "corsair_ddr5", RgbHost.ClassifyRam(rgbPlatformFacts.Smbios));
		t.Check("field-unknown/empty-and-normalized", new string[2] { "", " unknown " }.All((string mfr) => CorsairDramFamily.IsCorsairModule(Mod5("B2", " cmh16gx5m1b5600z40 ", mfr), logUnmatched: false)));
		(string, RgbPlatformFacts)[] array = new (string, RgbPlatformFacts)[9]
		{
			("other-vendor", Mem(Mod5("B2", "CMH16GX5M1B5600Z40", "Kingston"))),
			("unknown-family", Mem(Mod5("B2", "CMQ32GX5M2B5600Z40", "Unknown"))),
			("sku-suffix", Mem(Mod5("B2", "CMH16GX5M1B5600Z40X", "Unknown"))),
			("non-rgb", Mem(Mod5("B2", "CMK16GX5M1B5600Z40", "Unknown"))),
			("ddr4", Mem(Mod("B2", "Unknown", "CMH16GX5M1B5600Z40", 26))),
			("unknown-type", Mem(Mod("B2", "Unknown", "CMH16GX5M1B5600Z40", 0))),
			("sodimm", Mem(Mod5("B2", "CMH16GX5M1B5600Z40", "Unknown", 13))),
			("missing-form", Mem(Mod5("B2", "CMH16GX5M1B5600Z40", "Unknown", 0))),
			("mixed-generation", Mem(Mod5("B2", "CMH16GX5M1B5600Z40", "Unknown"), Mod("A2", "Other", "DDR4", 26)))
		};
		for (int num = 0; num < array.Length; num++)
		{
			(string, RgbPlatformFacts) tuple = array[num];
			string item = tuple.Item1;
			RgbPlatformFacts item2 = tuple.Item2;
			World world = new World(this, item2, SmbusDimmGen.Ddr5Corsair);
			world.AddStick(27, 27, 4, Info(1793, 4, 6940));
			t.Check("field-unknown/" + item + "-zero-traffic", world.Detect().Count == 0 && world.Backend.CallCount == 0);
		}
		World world2 = new World(this, rgbPlatformFacts, SmbusDimmGen.Ddr5Corsair);
		world2.AddStick(27, 27, 4, Info(1793, 4, 6940));
		CorsairDramDevice corsairDramDevice = world2.Detect().OfType<CorsairDramDevice>().SingleOrDefault();
		int ok;
		if (corsairDramDevice != null && corsairDramDevice.Reason == null && corsairDramDevice.LedCount == 10)
		{
			RgbDeviceCaps caps = corsairDramDevice.Caps;
			if ((object)caps != null)
			{
				ok = ((!caps.ReadOnly) ? 1 : 0);
				goto IL_03d4;
			}
		}
		ok = 0;
		goto IL_03d4;
		IL_03d4:
		t.Check("field-unknown/valid-controller-driven", (byte)ok != 0);
		corsairDramDevice?.Apply(new RgbOutput
		{
			Kind = RgbOutputKind.Frame,
			Frame = Fill(10, Red),
			Revision = 1L
		});
		t.Check("field-unknown/colour-after-identity-only", world2.To(27).Any(((byte Addr, SmbusOp Op) x) => x.Op.Write && x.Op.Command == 49) && world2.Backend.Log.All(((byte Addr, SmbusOp Op) x) =>
		{
			var (b, _) = x;
			return b >= 24 && b <= 27;
		}));
		string[] array2 = new string[4] { "signature", "vid", "crc", "pid" };
		foreach (string text in array2)
		{
			World world3 = new World(this, rgbPlatformFacts, SmbusDimmGen.Ddr5Corsair);
			byte[] array3 = Info((ushort)((text == "pid") ? ushort.MaxValue : 1793), 4, (ushort)((text == "vid") ? 4660 : 6940));
			world3.AddStick(27, (byte)((text == "signature") ? byte.MaxValue : 27), 4, array3, (text == "crc") ? new byte?((byte)(CorsairDramCrc8.Compute(array3) ^ 0xFF)) : ((byte?)null));
			foreach (IRgbDevice item3 in world3.Detect())
			{
				item3.Apply(new RgbOutput
				{
					Kind = RgbOutputKind.Frame,
					Frame = Fill(10, Red),
					Revision = 1L
				});
			}
			t.Check("field-unknown/invalid-" + text + "-no-colour", !world3.Backend.Log.Any(((byte Addr, SmbusOp Op) x) =>
			{
				bool flag = x.Op.Write;
				if (flag)
				{
					byte command = x.Op.Command;
					bool flag2 = (uint)(command - 49) <= 1u;
					flag = flag2;
				}
				return flag;
			}));
		}
	}

	private void IdentityAudit(RgbTest t)
	{
		(string, int)[] array = new (string, int)[9]
		{
			("CMH32GX5M2B5600Z40", 34),
			("CMP32GX5M2X7200C34", 34),
			("CMT32GX5M2X6200C36", 34),
			("CMH32GX5M2B5600C36WK", 34),
			("CMW16GX4M2D3600C18", 26),
			("CMH32GX4M2D3600C18", 26),
			("CMN32GX4M2Z3600C18", 26),
			("CMG16GX4M2E3200C16", 26),
			("CMT32GX4M2C3200C16", 26)
		};
		string[] source = new string[10] { "", " Unknown ", "Undefined", "N/A", "None", "Not Available", "0000", "FFFF", "To Be Filled By O.E.M.", "Not Specified" };
		(string, int)[] array2 = array;
		for (int i = 0; i < array2.Length; i++)
		{
			(string, int) tuple = array2[i];
			string part = tuple.Item1;
			int type = tuple.Item2;
			bool ok = source.All((string mfr) =>
			{
				RgbPlatformFacts rgbPlatformFacts2 = Mem(new SmbiosMemory("B2", mfr, " " + part.ToLowerInvariant() + " ", type, 9));
				string reason;
				return new CorsairDramFamily().PreGate(rgbPlatformFacts2, out reason) && CorsairDramFamily.SmbiosClass(rgbPlatformFacts2.Smbios) == ((type == 34) ? "corsair_ddr5" : "corsair_ddr4");
			});
			t.Check("audit/placeholder-matrix/" + part, ok);
		}
		(string, int, string, int)[] array3 = new (string, int, string, int)[12]
		{
			("CMH32GX5M2B5600Z40", 26, "Corsair", 9),
			("CMW16GX4M2D3600C18", 34, "Corsair", 9),
			("CMH32GX5M2B5600Z40", 34, "Kingston", 9),
			("CMH32GX5M2B5600Z40", 34, "Unknown", 13),
			("CMH32GX5M2B5600Z40", 34, "Unknown", 0),
			("CMP32GX4M2B3200C16", 26, "Unknown", 9),
			("CMW32GX5M2B6000C30", 34, "Unknown", 9),
			("CMH32GX5", 34, "Unknown", 9),
			("CMH32GX5M2B5600Z40-X", 34, "Unknown", 9),
			("CMK32GX5M2B5600C36", 34, "N/A", 9),
			("CMD32GX4M2B3200C16", 26, "Unknown", 9),
			("CMU32GX4M2B3200C16", 26, "Unknown", 9)
		};
		for (int i = 0; i < array3.Length; i++)
		{
			(string, int, string, int) tuple2 = array3[i];
			string item = tuple2.Item1;
			int item2 = tuple2.Item2;
			string item3 = tuple2.Item3;
			int item4 = tuple2.Item4;
			RgbPlatformFacts rgbPlatformFacts = Mem(new SmbiosMemory("B2", item3, item, item2, item4));
			World world = new World(this, rgbPlatformFacts, (item2 != 34) ? SmbusDimmGen.Ddr4 : SmbusDimmGen.Ddr5Corsair);
			t.Check("audit/reject/" + item + "/" + item2 + "/" + item3 + "/" + item4, world.Detect().Count == 0 && world.Backend.CallCount == 0 && !RgbRamClass.Supported(CorsairDramFamily.SmbiosClass(rgbPlatformFacts.Smbios)));
		}
		SmbiosInfo smbiosInfo = SmbiosParser.Parse(SimSmbios.BuildRaw("MSI", "PRO B650M-P", (Mod5("DIMMB2", "CMH16GX5M1B5600Z40", "Unknown"), false), (Mod5("DIMMA1", "Empty", "Unknown"), true)));
		t.Check("audit/raw-field-to-consent", smbiosInfo.Memory.Count == 1 && RgbHost.ClassifyRam(smbiosInfo) == "corsair_ddr5");
	}

	private void Ddr5(RgbTest t)
	{
		t.Check("ddr5/gate-desktop-rgb", CorsairDramFamily.Ddr5Gate(Ddr5Corsair().Smbios) && new CorsairDramFamily().PreGate(Ddr5Corsair(), out string reason) && reason == "ok");
		(string, RgbPlatformFacts)[] array = new (string, RgbPlatformFacts)[5]
		{
			("g8/sodimm", Mem(Mod5("A", "CMSX16GX5M1A4800C40", "Corsair", 13))),
			("g8/cmk-non-rgb", Mem(Mod5("A", "CMK32GX5M2B5600C36"))),
			("g8/kingston-only", Mem(Mod5("A", "KF560C36-16", "Kingston"))),
			("g8/ddr5-plus-type-0", Mem(Mod5("A", "CMH32GX5M2B6000C30"), Mod("B", "Corsair", "CMH32GX5M2B6000C30", 0))),
			("g8/ddr5-plus-ddr4", Mem(Mod5("A", "CMH32GX5M2B6000C30"), Mod("B", "Corsair", "CMW16GX4M2D3600C18", 26)))
		};
		for (int i = 0; i < array.Length; i++)
		{
			(string, RgbPlatformFacts) tuple = array[i];
			string item = tuple.Item1;
			RgbPlatformFacts item2 = tuple.Item2;
			World world = new World(this, item2, SmbusDimmGen.Ddr5Corsair);
			world.AddStick(25, 27, 4, Info(1793, 4, 6940));
			t.Check(item + "-zero-transactions", world.Detect().Count == 0 && world.Backend.CallCount == 0 && !CorsairDramFamily.Ddr5Gate(item2.Smbios), "calls " + world.Backend.CallCount);
		}
		World world2 = new World(this);
		world2.AddStick(25, 27, 4, Info(1793, 4, 6940));
		world2.Detect();
		t.Check("g8/ddr4-never-touches-19", world2.Backend.Log.All(((byte Addr, SmbusOp Op) l) =>
		{
			var (b, _) = l;
			return b >= 88 && b <= 95;
		}) && world2.To(25).Count == 0);
		World world3 = new World(this, Ddr5Corsair(), SmbusDimmGen.Ddr5);
		world3.AddStick(25, 27, 4, Info(1793, 4, 6940));
		t.Check("ddr5/bus-without-corsair-window-zero", world3.Detect().Count == 0 && world3.Backend.CallCount == 0);
		World world4 = new World(this, Ddr5Corsair(), SmbusDimmGen.Ddr5Corsair);
		world4.AddStick(25, 27, 4, Info(1793, 4, 6940));
		world4.AddStick(27, 27, 4, Info(1793, 4, 6940));
		List<CorsairDramDevice> source = world4.Detect().OfType<CorsairDramDevice>().ToList();
		string text = "r43 r44 w61 w21 " + string.Join(" ", Enumerable.Repeat("r40", 32)) + " r42";
		t.Check("g1/two-sticks-19-1b", string.Join(",", source.Select((CorsairDramDevice d) => d.Id)) == "ram:1,ram:3" && source.All((CorsairDramDevice d) => d.Reason == null && d.LedCount == 10), string.Join(",", source.Select((CorsairDramDevice d) => d.Id + ":" + d.Reason)));
		t.Check("g1/exact-ops", world4.Ops(24) == "r43" && world4.Ops(25) == text && world4.Ops(26) == "r43" && world4.Ops(27) == text, world4.Ops(25));
		t.Check("g1/only-18-1b", world4.Backend.Log.All(((byte Addr, SmbusOp Op) l) =>
		{
			var (b, _) = l;
			return b >= 24 && b <= 27;
		}) && world4.Backend.DeniedCount == 0);
		byte[] array2 = Hex("1C 1B 01 07 08 00 06 00 02 01 09 00 1E 90 02 03 68 00 A6 AF 93 88 AD 61 C2 1B 00 F5 04 00 00 00");
		t.Eq("g2/real-dump-crc", (byte)3, CorsairDramCrc8.Compute(array2));
		byte[] array3 = Hex("1C 1B 01 07 08 00 06 00 02 01 09 00 40 20 03 07 68 00 A6 AF ED D2 AD 61 C0 1B 00 F5 04 00 00 00");
		t.Eq("g2/twin-crc", (byte)32, CorsairDramCrc8.Compute(array3));
		CorsairDramInfo corsairDramInfo = CorsairDramInfo.Parse(array2);
		t.Check("g2/decode", corsairDramInfo.Vid == 6940 && corsairDramInfo.Pid == 1793 && corsairDramInfo.Firmware == "1.2.9" && corsairDramInfo.Protocol == 4);
		World world5 = new World(this, Ddr5Corsair(), SmbusDimmGen.Ddr5Corsair);
		world5.AddStick(25, 27, 4, array2);
		CorsairDramDevice corsairDramDevice = world5.Detect().OfType<CorsairDramDevice>().SingleOrDefault();
		t.Check("g2/driven", corsairDramDevice != null && corsairDramDevice.Reason == null && corsairDramDevice.LedCount == 10);
		World world6 = new World(this, Ddr5Corsair(), SmbusDimmGen.Ddr5Corsair);
		world6.AddStick(25, 27, 4, array2, (byte)4);
		t.Check("g2/crc-mismatch-not-driven", world6.Detect().Count == 0 && !world6.To(25).Any(((byte Addr, SmbusOp Op) l) =>
		{
			bool flag2 = l.Op.Write;
			if (flag2)
			{
				byte command = l.Op.Command;
				bool flag3 = (uint)(command - 49) <= 1u;
				flag2 = flag3;
			}
			return flag2;
		}));
		World world7 = new World(this, Ddr5Corsair(), SmbusDimmGen.Ddr5Corsair);
		world7.AddStick(25, 27, 1, Info(2305, 4, 6940));
		corsairDramDevice = world7.Detect().OfType<CorsairDramDevice>().SingleOrDefault();
		t.Check("g5/reg44-01-driven-on-ddr5", corsairDramDevice != null && corsairDramDevice.Reason == null);
		World world8 = new World(this, Ddr5Corsair(), SmbusDimmGen.Ddr5Corsair);
		world8.AddStick(24, 28, 4, Info(1793, 4, 6940));
		world8.Detect();
		t.Eq("g6/fam-1c-stops-before-44", "r43", world8.Ops(24));
		World world9 = new World(this, Ddr5Corsair(), SmbusDimmGen.Ddr5Corsair);
		world9.AddStick(24, 27, 3, Info(1793, 4, 6940));
		world9.Detect();
		t.Eq("g6/reg44-03-no-writes", "r43 r44", world9.Ops(24));
		World world10 = new World(this, Ddr5Corsair(), SmbusDimmGen.Ddr5Corsair);
		world10.AddStick(24, 27, 4, Info(257, 4, 6940));
		CorsairDramDevice corsairDramDevice2 = world10.Detect().OfType<CorsairDramDevice>().SingleOrDefault();
		t.Check("g6/ddr4-pid-on-ddr5-not-driven", corsairDramDevice2 != null && corsairDramDevice2.Reason == "ddr4_pid" && corsairDramDevice2.Caps.ReadOnly, corsairDramDevice2?.Reason ?? "none");
		bool flag = true;
		for (int num = 0; num <= 255; num++)
		{
			World world11 = new World(this, Ddr5Corsair(), SmbusDimmGen.Ddr5Corsair);
			Array.Fill(world11.Backend.AddDevice(26).Regs, (byte)num);
			world11.Detect();
			flag &= !world11.To(26).Any(((byte Addr, SmbusOp Op) l) => l.Op.Write);
		}
		t.Check("g7/constant-responder-never-written", flag);
		World g9 = new World(this, Ddr5Corsair(), SmbusDimmGen.Ddr5Corsair)
		{
			ExpectDenied = true
		};
		byte[] buf = new byte[32];
		byte[] source2 = new byte[15]
		{
			28, 31, 88, 95, 72, 79, 80, 87, 16, 23,
			48, 55, 126, 64, 102
		};
		t.Check("g9/closed-addresses-denied", source2.All((byte a) => g9.Bus.Probe.ReadByteData(a, 67, out var _) == TxResult.Denied) && source2.All((byte a) => g9.Backend.Xfer(a, SmbusOp.ReadByteData(67), buf, out var _) == TxResult.Denied));
		t.Check("g9/quick-to-19-denied", g9.Bus.Run(25, new SmbusOp[1]
		{
			new SmbusOp(Write: true, SmbusProtocol.Quick, 0, null, 0)
		}, buf, null) == TxResult.Denied);
		t.Check("g9/write-without-bind-not-permitted", g9.Bus.Run(25, new SmbusOp[1] { SmbusOp.WriteByteData(97, 0) }, buf, null) == TxResult.NotPermitted);
		World world12 = new World(this, Ddr5Corsair(), SmbusDimmGen.Ddr5Corsair);
		world12.AddStick(25, 27, 4, Info(1793, 4, 6940));
		SmbusDeviceHandle smbusDeviceHandle = (SmbusDeviceHandle)world12.Detect().OfType<CorsairDramDevice>().Single()
			.Port;
		world12.Reset();
		TxResult[] array4 = new TxResult[5]
		{
			smbusDeviceHandle.Execute(new SmbusBatch(SmbusOp.WriteByteData(130, 1))),
			smbusDeviceHandle.Execute(new SmbusBatch(SmbusOp.WriteByteData(35, 0))),
			smbusDeviceHandle.Execute(new SmbusBatch(SmbusOp.WriteByteData(97, 1))),
			smbusDeviceHandle.Execute(new SmbusBatch(SmbusOp.WriteWordData(144, 0))),
			smbusDeviceHandle.Execute(new SmbusBatch(SmbusOp.WriteBlockData(49, new byte[31])))
		};
		t.Check("g9/promoted-refusals-zero-traffic", array4.All((TxResult x) => (uint)(x - 6) <= 2u) && world12.Backend.CallCount == 0, string.Join(",", array4));
		World world13 = new World(this, Ddr5Corsair(), SmbusDimmGen.Ddr5Corsair);
		world13.AddStick(25, 27, 4, Info(1793, 4, 6940));
		world13.Detect().OfType<CorsairDramDevice>().Single()
			.Apply(new RgbOutput
			{
				Kind = RgbOutputKind.Frame,
				Frame = Fill(10, new Rgb8(byte.MaxValue, 0, 0)),
				Revision = 1L
			});
		t.Eq("f1/vengeance-31", string.Concat("0C", string.Concat(Enumerable.Repeat("FF0000", 10)), "00"), Convert.ToHexString(Wire(world13, 25, 49)));
		t.Eq("f1/vengeance-32", "00000000008D", Convert.ToHexString(Wire(world13, 25, 50)));
		World world14 = new World(this, Ddr5Corsair(), SmbusDimmGen.Ddr5Corsair);
		world14.AddStick(25, 27, 4, Info(1536, 4, 6940));
		world14.Detect().OfType<CorsairDramDevice>().Single()
			.Apply(new RgbOutput
			{
				Kind = RgbOutputKind.Frame,
				Frame = (from num2 in Enumerable.Range(0, 12)
					select new Rgb8((byte)num2, (byte)(16 * num2), byte.MaxValue)).ToArray(),
				Revision = 1L
			});
		t.Eq("f2/platinum-reversed-31", "0C0BB0FF0AA0FF0990FF0880FF0770FF0660FF0550FF0440FF0330FF0220FF01", Convert.ToHexString(Wire(world14, 25, 49)));
		t.Eq("f2/platinum-reversed-32", "10FF0000FF4E", Convert.ToHexString(Wire(world14, 25, 50)));
		World world15 = new World(this, Ddr5Corsair(), SmbusDimmGen.Ddr5Corsair);
		world15.AddStick(27, 27, 4, Info(1793, 4, 6940));
		world15.Detect().OfType<CorsairDramDevice>().Single()
			.Apply(new RgbOutput
			{
				Kind = RgbOutputKind.Off,
				Revision = 1L
			});
		t.Eq("f6/off-31", "0C" + new string('0', 62), Convert.ToHexString(Wire(world15, 27, 49)));
		t.Eq("f6/off-32", "000000000056", Convert.ToHexString(Wire(world15, 27, 50)));
		World world16 = new World(this, Ddr5Corsair(), SmbusDimmGen.Ddr5Corsair);
		world16.AddStick(25, 27, 4, Info(1793, 4, 6940));
		world16.AddStick(27, 27, 4, Info(1793, 4, 6940));
		List<CorsairDramDevice> list = world16.Detect().OfType<CorsairDramDevice>().ToList();
		world16.Backend.FailAt[world16.Backend.CallCount + 1] = TxResult.Nack;
		list[0].Apply(new RgbOutput
		{
			Kind = RgbOutputKind.Frame,
			Frame = Fill(10, new Rgb8(0, byte.MaxValue, 0)),
			Revision = 2L
		});
		t.Check("f8/nak-disables-device-no-persistent-trip", ((SmbusDeviceHandle)list[0].Port).Health == DeviceHealthState.Disabled && list[0].TakeFault() == null);
		world16.Backend.FailAt[world16.Backend.CallCount + 1] = TxResult.BusError;
		list[1].Apply(new RgbOutput
		{
			Kind = RgbOutputKind.Frame,
			Frame = Fill(10, new Rgb8(0, byte.MaxValue, 0)),
			Revision = 2L
		});
		string text2 = list[1].TakeFault();
		t.Check("f8/bus-error-trips-once", text2 != null && text2.StartsWith("io_", StringComparison.Ordinal) && list[1].TakeFault() == null, text2 ?? "none");
		World world17 = new World(this);
		world17.AddStick(88, 27, 4, Info(256, 4, 6940));
		CorsairDramDevice corsairDramDevice3 = world17.Detect().OfType<CorsairDramDevice>().Single();
		world17.Backend.FailAt[world17.Backend.CallCount + 1] = TxResult.BusError;
		corsairDramDevice3.Apply(new RgbOutput
		{
			Kind = RgbOutputKind.Frame,
			Frame = Fill(10, new Rgb8(0, byte.MaxValue, 0)),
			Revision = 2L
		});
		t.Check("f8/ddr4-bus-error-no-persistent-trip", corsairDramDevice3.TakeFault() == null);
		static byte[] Wire(World w, byte addr, byte cmd)
		{
			return (from l in w.To(addr)
				where l.Op.Write && l.Op.Command == cmd
				select l.Op.Data).LastOrDefault() ?? Array.Empty<byte>();
		}
	}

	private static byte[] H(string hex)
	{
		return (from x in hex.Split(' ', StringSplitOptions.RemoveEmptyEntries)
			select Convert.ToByte(x, 16)).ToArray();
	}

	private static byte[] Info(ushort pid, byte proto28 = 4, ushort vid = 6940)
	{
		byte[] array = (byte[])V3Info.Clone();
		array[0] = (byte)(vid & 0xFF);
		array[1] = (byte)(vid >> 8);
		array[2] = (byte)(pid & 0xFF);
		array[3] = (byte)(pid >> 8);
		array[28] = proto28;
		return array;
	}

	private static SmbiosMemory Mod(string loc, string mfr, string part, int type)
	{
		return new SmbiosMemory(loc, mfr, part, type);
	}

	private static SmbiosMemory Mod5(string loc, string part, string mfr = "Corsair", int ff = 9)
	{
		return new SmbiosMemory(loc, mfr, part, 34, ff);
	}

	private static RgbPlatformFacts Ddr5Corsair()
	{
		return Mem(Mod5("DIMM_A2", "CMH32GX5M2B6000C30"), Mod5("DIMM_B2", "CMH32GX5M2B6000C30"));
	}

	private static RgbPlatformFacts Mem(params SmbiosMemory[] m)
	{
		return new RgbPlatformFacts(SimSmbios.Build("ASUSTeK COMPUTER INC.", "PRIME Z390-A", m));
	}

	private static RgbPlatformFacts Ddr4Corsair()
	{
		return Mem(Mod("DIMM_A2", "Corsair", "CMW16GX4M2D3600C18", 26), Mod("DIMM_B2", "Corsair", "CMW16GX4M2D3600C18", 26));
	}

	private static Rgb8[] Fill(int n, Rgb8 c)
	{
		return Enumerable.Repeat(c, n).ToArray();
	}

	private static RgbOutput FrameOut(Rgb8[] cols, long rev = 1L)
	{
		return new RgbOutput
		{
			Kind = RgbOutputKind.Frame,
			Frame = cols,
			Streaming = true,
			Revision = rev
		};
	}

	private static RgbOutput OffOut(long rev = 1L)
	{
		return new RgbOutput
		{
			Kind = RgbOutputKind.Off,
			Revision = rev
		};
	}

	private static Rgb8[] V6Colours()
	{
		return (from i in Enumerable.Range(0, 12)
			select new Rgb8((byte)(20 * i), (byte)(255 - 20 * i), 64)).ToArray();
	}

	private CorsairDramDevice DriveOne(ushort pid, out World w, byte ver = 4, byte proto = 4, RgbPlatformFacts? facts = null)
	{
		w = new World(this, facts);
		w.AddStick(88, 27, ver, Info(pid, proto, 6940));
		IReadOnlyList<IRgbDevice> readOnlyList = w.Detect();
		w.Reset();
		if (readOnlyList.Count != 1)
		{
			throw new InvalidOperationException("stick not detected: " + w.Family.LastAbort);
		}
		return (CorsairDramDevice)readOnlyList[0];
	}

	private static int CountW61(World w, byte addr)
	{
		return Enumerable.Count(w.To(addr), ((byte Addr, SmbusOp Op) l) => l.Op.Write && l.Op.Command == 97);
	}

	private static void Crc(RgbTest t)
	{
		t.Eq("crc/check-value-f4", (byte)244, CorsairDramCrc8.Compute("123456789"u8));
		t.Eq("crc/v3-info-76", (byte)118, CorsairDramCrc8.Compute(V3Info));
		byte[] array = H("0C 10 20 30 10 20 30 10 20 30 10 20 30 10 20 30 10 20 30 10 20 30 10 20 30 10 20 30 10 20 30 00 00 00 00 00 00 65");
		t.Eq("crc/v4-37-bytes-65", (byte)101, CorsairDramCrc8.Compute(array.AsSpan(0, 37)));
		t.Eq("crc/info-pid-0100-bb", (byte)187, CorsairDramCrc8.Compute(Info(256, 4, 6940)));
		t.Eq("crc/info-pid-0200-ca", (byte)202, CorsairDramCrc8.Compute(Info(512, 4, 6940)));
		t.Eq("crc/empty-is-zero", (byte)0, CorsairDramCrc8.Compute(ReadOnlySpan<byte>.Empty));
	}

	private static void Frames(RgbTest t)
	{
		byte[] array = CorsairDramFrames.Build(12, reverse: false, Fill(10, new Rgb8(16, 32, 48)));
		t.Eq("frames/v4-length-38", 38, array.Length);
		t.Hex("frames/v4-block31", "0C 10 20 30 10 20 30 10 20 30 10 20 30 10 20 30 10 20 30 10 20 30 10 20 30 10 20 30 10 20 30 00", array.AsSpan(0, 32));
		t.Hex("frames/v4-block32", "00 00 00 00 00 65", array.AsSpan(32));
		t.Hex("frames/v5-10-red", "0A FF 00 00 FF 00 00 FF 00 00 FF 00 00 FF 00 00 FF 00 00 FF 00 00 FF 00 00 FF 00 00 FF 00 00 6C", CorsairDramFrames.Build(10, reverse: false, Fill(10, Red)));
		byte[] array2 = CorsairDramFrames.Build(12, reverse: true, V6Colours());
		t.Hex("frames/v6-reversed-block31", "0C DC 23 40 C8 37 40 B4 4B 40 A0 5F 40 8C 73 40 78 87 40 64 9B 40 50 AF 40 3C C3 40 28 D7 40 14", array2.AsSpan(0, 32));
		t.Hex("frames/v6-reversed-block32", "EB 40 00 FF 40 50", array2.AsSpan(32));
		byte[] array3 = CorsairDramFrames.Build(12, reverse: false, V6Colours());
		t.Hex("frames/v6-plain-block31", "0C 00 FF 40 14 EB 40 28 D7 40 3C C3 40 50 AF 40 64 9B 40 78 87 40 8C 73 40 A0 5F 40 B4 4B 40 C8", array3.AsSpan(0, 32));
		t.Hex("frames/v6-plain-block32", "37 40 DC 23 40 47", array3.AsSpan(32));
		t.Hex("frames/v7-6-blue-zero-padded", "06 00 00 FF 00 00 FF 00 00 FF 00 00 FF 00 00 FF 00 00 FF 9A 00 00 00 00 00 00 00 00 00 00 00 00", CorsairDramFrames.Build(6, reverse: false, Fill(6, Blue)));
		Rgb8 c = new Rgb8(byte.MaxValue, byte.MaxValue, byte.MaxValue).ScalePct(50);
		t.Eq("frames/v8-white-50pct-is-80", (byte)128, c.R);
		t.Hex("frames/v8-white-50pct", "0A 80 80 80 80 80 80 80 80 80 80 80 80 80 80 80 80 80 80 80 80 80 80 80 80 80 80 80 80 80 80 F9", CorsairDramFrames.Build(10, reverse: false, Fill(10, c)));
		t.Hex("frames/v8-off-10", "0A 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 BB", CorsairDramFrames.Build(10, reverse: false, ReadOnlySpan<Rgb8>.Empty));
		byte[] array4 = CorsairDramFrames.Build(12, reverse: false, ReadOnlySpan<Rgb8>.Empty);
		t.Hex("frames/v8-off-12-block31", "0C 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00", array4.AsSpan(0, 32));
		t.Hex("frames/v8-off-12-block32", "00 00 00 00 00 56", array4.AsSpan(32));
		IReadOnlyList<(byte, byte, byte)> source = CorsairDramFrames.WordFallback(CorsairDramFrames.Build(10, reverse: false, Fill(10, Red)));
		t.Eq("frames/v9-word-fallback-13", "(90,0A,FF) (A0,00,FF) (AF,00,00) (AF,00,00) (A0,FF,00) (A0,FF,00) (A0,00,FF) (A0,00,FF) (AF,00,00) (AF,00,00) (A0,FF,00) (A0,FF,00) (A0,00,6C)", string.Join(" ", source.Select(((byte Reg, byte Lo, byte Hi) w) => "(" + w.Reg.ToString("X2") + "," + w.Lo.ToString("X2") + "," + w.Hi.ToString("X2") + ")")));
		t.Eq("frames/v9-38-byte-frame-16-words", 16, CorsairDramFrames.WordFallback(array4).Count);
		SmbusBatch smbusBatch = CorsairDramFrames.ToBatch(CorsairDramFrames.Build(10, reverse: false, Fill(10, Red)));
		t.Check("frames/batch-10-led-one-block", smbusBatch.Ops.Count == 1 && smbusBatch.Ops[0].Write && smbusBatch.Ops[0].Protocol == SmbusProtocol.BlockData && smbusBatch.Ops[0].Command == 49 && smbusBatch.Ops[0].Data.Length == 32);
		SmbusBatch smbusBatch2 = CorsairDramFrames.ToBatch(array2);
		t.Check("frames/batch-12-led-two-blocks", smbusBatch2.Ops.Count == 2 && smbusBatch2.Ops[0].Command == 49 && smbusBatch2.Ops[0].Data.Length == 32 && smbusBatch2.Ops[1].Command == 50 && smbusBatch2.Ops[1].Data.Length == 6 && smbusBatch2.Ops.All((SmbusOp o) => o.Write && o.Protocol == SmbusProtocol.BlockData));
		SmbusBatch smbusBatch3 = CorsairDramFrames.ToBatch(CorsairDramFrames.Build(6, reverse: false, Fill(6, Blue)));
		t.Check("frames/batch-6-led-one-32-byte-block", smbusBatch3.Ops.Count == 1 && smbusBatch3.Ops[0].Data.Length == 32);
		t.Throws<ArgumentOutOfRangeException>("frames/leds-13-throws", () =>
		{
			CorsairDramFrames.Build(13, reverse: false, ReadOnlySpan<Rgb8>.Empty);
		});
		t.Throws<ArgumentOutOfRangeException>("frames/leds-0-throws", () =>
		{
			CorsairDramFrames.Build(0, reverse: false, ReadOnlySpan<Rgb8>.Empty);
		});
		t.Throws<ArgumentException>("frames/batch-short-frame-throws", () =>
		{
			CorsairDramFrames.ToBatch(new byte[20]);
		});
		byte[] array5 = CorsairDramFrames.Build(6, reverse: false, Fill(10, Blue));
		t.Check("frames/extra-colours-ignored", array5.AsSpan().SequenceEqual(CorsairDramFrames.Build(6, reverse: false, Fill(6, Blue)).AsSpan()));
	}

	private static void Models(RgbTest t)
	{
		t.Eq("models/pid-count-26", 26, CorsairDramModels.PidCount);
		t.Eq("models/model-count-9", 9, CorsairDramModels.ModelCount);
		t.Check("models/v17-pid-0000-unknown", (object)CorsairDramModels.ByPid(0) == null);
		t.Check("models/v17-pid-ffff-unknown", (object)CorsairDramModels.ByPid(ushort.MaxValue) == null);
		CorsairDramModel corsairDramModel = CorsairDramModels.ByPid(2321);
		t.Check("models/v17-pid-0911-vengeance-ddr5-10", (object)corsairDramModel == CorsairDramModels.VengeanceDdr5 && corsairDramModel.Leds == 10 && !corsairDramModel.Reverse);
		CorsairDramModel corsairDramModel2 = CorsairDramModels.ByPid(512);
		t.Check("models/pid-0200-dominator-ddr4-12-reversed", (object)corsairDramModel2 != null && corsairDramModel2.Leds == 12 && corsairDramModel2.Reverse && corsairDramModel2.Name.Contains("Dominator Platinum"));
		CorsairDramModel corsairDramModel3 = CorsairDramModels.ByPid(1024);
		t.Check("models/pid-0400-rs-ddr4-6", (object)corsairDramModel3 != null && corsairDramModel3.Leds == 6 && !corsairDramModel3.Reverse);
		corsairDramModel3 = CorsairDramModels.ByPid(257);
		t.Check("models/pid-0101-vengeance-pro-10", (object)corsairDramModel3 != null && corsairDramModel3.Leds == 10 && !corsairDramModel3.Reverse);
		corsairDramModel3 = CorsairDramModels.ByPid(2065);
		t.Check("models/pid-0811-titanium-reversed", (object)corsairDramModel3 != null && corsairDramModel3.Leds == 12 && corsairDramModel3.Reverse);
		t.Check("models/pid-0500-not-in-table", (object)CorsairDramModels.ByPid(1280) == null);
		corsairDramModel3 = CorsairDramModels.ByPartPrefix("CMT");
		t.Check("models/prefix-cmt-12-reversed", (object)corsairDramModel3 != null && corsairDramModel3.Leds == 12 && corsairDramModel3.Reverse);
		corsairDramModel3 = CorsairDramModels.ByPartPrefix("CMH");
		t.Check("models/prefix-cmh-10", (object)corsairDramModel3 != null && corsairDramModel3.Leds == 10);
		corsairDramModel3 = CorsairDramModels.ByPartPrefix("CMN");
		t.Check("models/prefix-cmn-10", (object)corsairDramModel3 != null && corsairDramModel3.Leds == 10);
		corsairDramModel3 = CorsairDramModels.ByPartPrefix("cmg");
		t.Check("models/prefix-cmg-6-case-insensitive", (object)corsairDramModel3 != null && corsairDramModel3.Leds == 6);
		t.Check("models/prefix-cmw-and-short-unknown", (object)CorsairDramModels.ByPartPrefix("CMW") == null && (object)CorsairDramModels.ByPartPrefix("CM") == null && (object)CorsairDramModels.ByPartPrefix(null) == null);
		CorsairDramInfo corsairDramInfo = CorsairDramInfo.Parse(V3Info);
		t.Eq("v3/decode-vid", (ushort)6940, corsairDramInfo.Vid);
		t.Eq("v3/decode-pid", (ushort)1536, corsairDramInfo.Pid);
		t.Eq("v3/decode-firmware", "2.5.300", corsairDramInfo.Firmware);
		t.Eq("v3/decode-protocol", (byte)4, corsairDramInfo.Protocol);
		t.Check("v3/decode-model-dominator-ddr5-12-reversed", (object)CorsairDramModels.ByPid(corsairDramInfo.Pid) == CorsairDramModels.DominatorPlatinumDdr5 && CorsairDramModels.DominatorPlatinumDdr5.Leds == 12 && CorsairDramModels.DominatorPlatinumDdr5.Reverse);
		t.Throws<ArgumentException>("v3/parse-wrong-length-throws", () =>
		{
			CorsairDramInfo.Parse(new byte[31]);
		});
	}

	private static void Policies(RgbTest t)
	{
		SmbusRegisterPolicy instance = CorsairDramInfoPolicy.Instance;
		byte[] array = new byte[1];
		byte[] array2 = new byte[1] { 1 };
		bool flag = false;
		bool flag2 = false;
		for (int i = 0; i < 256; i++)
		{
			byte b = (byte)i;
			if (b != 97 && b != 33 && (instance.AllowsWrite(b, SmbusProtocol.ByteData, array) || instance.AllowsWrite(b, SmbusProtocol.ByteData, array2)))
			{
				flag = true;
			}
			if (instance.AllowsWrite(b, SmbusProtocol.BlockData, new byte[32]) || instance.AllowsWrite(b, SmbusProtocol.WordData, new byte[2]))
			{
				flag = true;
			}
			bool flag3 = ((b == 64 || (uint)(b - 66) <= 2u) ? true : false);
			if (!flag3 && instance.AllowsRead(b))
			{
				flag2 = true;
			}
		}
		t.Check("policy/info-writes-61-21-zero-only", instance.AllowsWrite(97, SmbusProtocol.ByteData, array) && instance.AllowsWrite(33, SmbusProtocol.ByteData, array) && !instance.AllowsWrite(97, SmbusProtocol.ByteData, array2) && !instance.AllowsWrite(33, SmbusProtocol.ByteData, array2) && !flag);
		t.Check("policy/info-reads-40-42-43-44-only", instance.AllowsRead(64) && instance.AllowsRead(66) && instance.AllowsRead(67) && instance.AllowsRead(68) && !flag2);
		SmbusRegisterPolicy instance2 = CorsairDramDirectPolicy.Instance;
		bool flag4 = false;
		bool flag5 = false;
		for (int j = 0; j < 256; j++)
		{
			byte b2 = (byte)j;
			if (instance2.AllowsRead(b2))
			{
				flag5 = true;
			}
			if (instance2.AllowsWrite(b2, SmbusProtocol.ByteData, array) || instance2.AllowsWrite(b2, SmbusProtocol.WordData, new byte[2]))
			{
				flag4 = true;
			}
			if (b2 != 49 && b2 != 50 && instance2.AllowsWrite(b2, SmbusProtocol.BlockData, new byte[32]))
			{
				flag4 = true;
			}
		}
		t.Check("policy/direct-blocks-31-32-exact-length-only", instance2.AllowsWrite(49, SmbusProtocol.BlockData, new byte[32]) && instance2.AllowsWrite(50, SmbusProtocol.BlockData, new byte[6]) && !instance2.AllowsWrite(49, SmbusProtocol.BlockData, new byte[20]) && !instance2.AllowsWrite(50, SmbusProtocol.BlockData, new byte[7]) && !instance2.AllowsWrite(50, SmbusProtocol.BlockData, new byte[32]) && !flag4);
		t.Check("policy/direct-no-reads", !flag5);
		bool flag6 = true;
		for (int k = 144; k <= 175; k++)
		{
			flag6 &= !instance2.AllowsWrite((byte)k, SmbusProtocol.WordData, new byte[2] { 10, 255 });
		}
		t.Check("policy/direct-refuses-word-fallback-90-af", flag6);
		t.Check("policy/direct-refuses-bootloader-staging-commit", !instance2.AllowsWrite(35, SmbusProtocol.ByteData, array) && !instance2.AllowsWrite(38, SmbusProtocol.ByteData, array) && !instance2.AllowsWrite(11, SmbusProtocol.ByteData, array) && !instance2.AllowsWrite(32, SmbusProtocol.ByteData, array) && !instance2.AllowsWrite(130, SmbusProtocol.ByteData, array2) && !instance.AllowsWrite(130, SmbusProtocol.ByteData, array2));
		t.Check("policy/commit-82-save-shaped-both", instance.IsSaveShaped(130, array2) && instance2.IsSaveShaped(130, array2) && !instance2.IsSaveShaped(49, new byte[32]));
	}

	private void SmbiosGate(RgbTest t)
	{
		CorsairDramFamily corsairDramFamily = new CorsairDramFamily();
		(string, string, string, bool)[] array = new (string, string, string, bool)[12]
		{
			("v16/corsair-name-pass", "Corsair", "CMH32GX5M2B6000C30   ", true),
			("v16/upper-padded-pass", "CORSAIR ", "  CMT32GX5M2X6200C36", true),
			("v16/jep-029e-pass", "029E", "CMW16GX4M2D3600C18  ", true),
			("v16/jep-0x029e-pass", "0x029E", "CMG16GX4M2E3200C16", true),
			("v16/jep-7f7f9e-zeros-pass", "7F7F9E0000000000", "CMP32GX5M2B6000C30", true),
			("v16/021d-fail", "021D", "CMH32GX5M2B6000C30", false),
			("v16/9e02-fail", "9E02", "CMH32GX5M2B6000C30", false),
			("v16/part-not-cm-fail", "Corsair", "F5-6000J3038F16G   ", false),
			("v16/kingston-fail", "Kingston", "KF560C36-16", false),
			("v16/7f7f9e-nonzero-tail-fail", "7F7F9E0001", "CMW16GX4M2D3600C18", false),
			("v16/empty-mfr-fail", "", "CMW16GX4M2D3600C18", false),
			("v16/0x021d-fail", "0x021D", "CMW16GX4M2D3600C18", false)
		};
		for (int i = 0; i < array.Length; i++)
		{
			(string, string, string, bool) tuple = array[i];
			SmbiosMemory smbiosMemory = ((tuple.Item4 && tuple.Item3.Contains("GX5", StringComparison.Ordinal)) ? Mod5("DIMM_A2", tuple.Item3, tuple.Item2) : Mod("DIMM_A2", tuple.Item2, tuple.Item3, 26));
			bool flag = corsairDramFamily.PreGate(Mem(smbiosMemory), out string reason);
			t.Check(tuple.Item1, flag == tuple.Item4 && reason == (tuple.Item4 ? "ok" : "no_corsair"), "pass=" + flag + " reason=" + reason);
		}
		World world = new World(this);
		corsairDramFamily.PreGate(Mem(Mod("DIMM_A2", "021D", "CMH32GX5M2B6000C30", 26)), out string reason2);
		corsairDramFamily.PreGate(Mem(Mod("DIMM_A2", "021D", "CMH32GX5M2B6000C30", 26)), out reason2);
		corsairDramFamily.PreGate(Mem(Mod("DIMM_A2", "9E02", "CMH32GX5M2B6000C30", 26)), out reason2);
		corsairDramFamily.PreGate(Mem(Mod("DIMM_A2", "Kingston", "KF560C36-16", 26)), out reason2);
		t.Check("v16/021d-raw-logged-once", RgbSelftestRunner.Capture.Count("\"021D\"") == 1);
		t.Check("v16/9e02-raw-logged", RgbSelftestRunner.Capture.Count("\"9E02\"") == 1);
		t.Check("v16/non-cm-part-not-logged", RgbSelftestRunner.Capture.Count("Kingston") == 0);
		world.AddStick(88, 27, 4, Info(256, 4, 6940));
		world.Facts = Mem(Mod("DIMM_A2", "021D", "CMH32GX5M2B6000C30", 26));
		IReadOnlyList<IRgbDevice> readOnlyList = world.Detect();
		t.Check("v16/fail-zero-transactions", readOnlyList.Count == 0 && world.Backend.CallCount == 0 && world.Mutex.AcquireCalls == 0, "devs=" + readOnlyList.Count + " calls=" + world.Backend.CallCount);
		world.Facts = Mem(Mod("DIMM_A2", "Corsair", "CMH32GX4M2D3600C18", 26));
		IReadOnlyList<IRgbDevice> readOnlyList2 = world.Detect();
		t.Check("v16/pass-positive-control", readOnlyList2.Count == 1 && world.Backend.CallCount > 0);
		SmbiosInfo smbiosInfo = SmbiosParser.Parse(SimSmbios.BuildRaw("ASUSTeK COMPUTER INC.", "PRIME Z390-A", (Mod("DIMM_A2", "CORSAIR ", "  CMT32GX4M2C3200C16", 26), false), (Mod("DIMM_B1", "Unknown", "Empty", 0), true)));
		t.Check("v16/raw-rsmb-parsed-pass", smbiosInfo.Memory.Count == 1 && corsairDramFamily.PreGate(new RgbPlatformFacts(smbiosInfo), out string reason3) && reason3 == "ok", "modules=" + smbiosInfo.Memory.Count);
		t.Eq("smbios-class/none", "none", CorsairDramFamily.SmbiosClass(Mem(Mod("A", "Kingston", "KF3200", 26)).Smbios));
		t.Eq("smbios-class/ddr4", "corsair_ddr4", CorsairDramFamily.SmbiosClass(Ddr4Corsair().Smbios));
		t.Eq("smbios-class/ddr5-desktop-rgb", "corsair_ddr5", CorsairDramFamily.SmbiosClass(Mem(Mod5("A", "CMH32GX5M2B6000C30")).Smbios));
		t.Eq("smbios-class/ddr5-no-form-factor-other", "corsair_ddr5_other", CorsairDramFamily.SmbiosClass(Mem(Mod("A", "Corsair", "CMH32GX5", 34)).Smbios));
		t.Eq("smbios-class/ddr5-cmk-other", "corsair_ddr5_other", CorsairDramFamily.SmbiosClass(Mem(Mod5("A", "CMK32GX5M2B5600C36")).Smbios));
		t.Eq("smbios-class/mixed", "corsair_mixed", CorsairDramFamily.SmbiosClass(Mem(Mod("A", "Corsair", "CMW16GX4", 26), Mod("B", "Corsair", "CMH32GX5", 34)).Smbios));
		t.Eq("smbios-class/type-0-unknown", "unknown", CorsairDramFamily.SmbiosClass(Mem(Mod("A", "Corsair", "CMW16GX4", 0)).Smbios));
		t.Eq("smbios-class/empty-unknown", "unknown", CorsairDramFamily.SmbiosClass(SmbiosInfo.Empty));
	}

	private void ZeroTraffic(RgbTest t)
	{
		(string, RgbPlatformFacts, string)[] array = new (string, RgbPlatformFacts, string)[7]
		{
			("v14/ddr5-without-desktop-form-factor-zero", Mem(Mod("A2", "Corsair", "CMH32GX5M2B6000C30", 34), Mod("B2", "Corsair", "CMH32GX5M2B6000C30", 34)), "ddr5_not_rgb"),
			("v14/mixed-zero-transactions", Mem(Mod("A2", "Corsair", "CMW16GX4M2D3600C18", 26), Mod("B2", "Corsair", "CMH32GX5M2B6000C30", 34)), "not_ddr4"),
			("v14/type-0-unknown-zero-transactions", Mem(Mod("A2", "Corsair", "CMW16GX4M2D3600C18", 0)), "unknown"),
			("v14/type-2-unknown-zero-transactions", Mem(Mod("A2", "Corsair", "CMW16GX4M2D3600C18", 2)), "unknown"),
			("v14/no-smbios-zero-transactions", new RgbPlatformFacts(SmbiosInfo.Empty), "unknown"),
			("v14/corsair-ddr4-plus-other-ddr5-zero", Mem(Mod("A2", "Corsair", "CMW16GX4M2D3600C18", 26), Mod("B2", "Kingston", "KF560C36-16", 34)), "not_ddr4"),
			("v14/non-corsair-ddr4-zero-transactions", Mem(Mod("A2", "Kingston", "KF3200C16D4", 26), Mod("B2", "G.Skill", "F4-3600C16-8GTZR", 26)), "no_corsair")
		};
		for (int i = 0; i < array.Length; i++)
		{
			(string, RgbPlatformFacts, string) tuple = array[i];
			World world = new World(this, tuple.Item2);
			world.AddStick(88, 27, 4, Info(256, 4, 6940));
			bool flag = world.Family.PreGate(tuple.Item2, out string reason);
			IReadOnlyList<IRgbDevice> readOnlyList = world.Detect();
			t.Check(tuple.Item1, !flag && reason == tuple.Item3 && readOnlyList.Count == 0 && world.Backend.CallCount == 0 && world.Backend.DeniedCount == 0 && world.Mutex.AcquireCalls == 0, "gate=" + flag + " reason=" + reason + " devs=" + readOnlyList.Count + " calls=" + world.Backend.CallCount);
		}
		World world2 = new World(this);
		world2.AddStick(88, 27, 4, Info(256, 4, 6940));
		IReadOnlyList<IRgbDevice> readOnlyList2 = world2.Detect();
		string text = "r43 r44 w61 w21 " + string.Join(" ", Enumerable.Repeat("r40", 32)) + " r42";
		t.Check("v14/ddr4-positive-control-i1-i4", readOnlyList2.Count == 1 && world2.Ops(88) == text, world2.Ops(88));
		t.Check("v14/ddr4-with-non-corsair-ddr4-module-passes", world2.Family.PreGate(Mem(Mod("A2", "Corsair", "CMW16GX4M2D3600C18", 26), Mod("B2", "Kingston", "KF3200C16D4", 26)), out string reason2) && reason2 == "ok");
	}

	private void IdentityScan(RgbTest t)
	{
		World world = new World(this);
		world.AddStick(88, 27, 4, Info(512, 4, 6940));
		IReadOnlyList<IRgbDevice> readOnlyList = world.Detect();
		t.Check("v1/found-at-58", readOnlyList.Count == 1 && readOnlyList[0].Id == "ram:0" && readOnlyList[0].Zones[0].Index == 0, "devs=" + readOnlyList.Count);
		bool flag = true;
		for (int i = 89; i <= 95; i++)
		{
			flag &= world.Ops((byte)i) == "r43";
		}
		t.Check("v1/other-addresses-one-d1-read-each", flag);
		IReadOnlyList<string> readOnlyList2 = world.Trace.Only("sleep");
		t.Check("v1/sleep-10ms-between-7-candidates", readOnlyList2.Count == 7 && readOnlyList2.All((string s) => s == "sleep 10") && world.Fake.SleptMs == 70, "sleeps=" + readOnlyList2.Count + " slept=" + world.Fake.SleptMs);
		t.Check("v1/no-sleep-inside-mutex", !world.SleepInsideHold());
		t.Check("v1/no-log-inside-mutex", !world.Trace.LogInsideHold());
		t.Check("v1/detection-byte-data-only-until-bind", world.Backend.Log.All(((byte Addr, SmbusOp Op) l) => l.Op.Protocol == SmbusProtocol.ByteData) && world.Backend.Log.Where(((byte Addr, SmbusOp Op) l) => l.Op.Write).All(((byte Addr, SmbusOp Op) l) => l.Addr == 88));
		List<string> list = RgbSelftestRunner.Capture.Lines.Where((string l) => l.Contains("corsair: scan", StringComparison.Ordinal)).ToList();
		t.Check("v1/scan-line-once-with-d1-d2", list.Count == 1 && list[0].Contains("58=1B/04") && list[0].Contains("59=nak"), string.Join(" / ", list));
		t.Check("v1/field-line-facts", readOnlyList.Count == 1 && readOnlyList[0].FieldLine.Contains("reg43=0x1B") && readOnlyList[0].FieldLine.Contains("reg44=0x04") && readOnlyList[0].FieldLine.Contains("pid=0x0200") && readOnlyList[0].FieldLine.Contains("info28=4") && readOnlyList[0].FieldLine.Contains("state=driven"), (readOnlyList.Count == 1) ? readOnlyList[0].FieldLine : "");
		World world2 = new World(this);
		Stick stick = world2.AddStick(88, 27, 5, Info(256, 4, 6940));
		IReadOnlyList<IRgbDevice> readOnlyList3 = world2.Detect();
		t.Check("v2a/protocol-05-rejected-no-write", readOnlyList3.Count == 0 && world2.Ops(88) == "r43 r44" && stick.Dev.Writes.Count == 0, world2.Ops(88));
		World world3 = new World(this);
		Stick stick2 = world3.AddStick(88, 31, 4, Info(256, 4, 6940));
		IReadOnlyList<IRgbDevice> readOnlyList4 = world3.Detect();
		t.Check("v2b/family-1f-rejected-44-not-read", readOnlyList4.Count == 0 && world3.Ops(88) == "r43" && stick2.Dev.Writes.Count == 0, world3.Ops(88));
		byte[] array = new byte[4] { 0, 186, 255, 29 };
		for (int num = 0; num < array.Length; num++)
		{
			byte fam = array[num];
			World world4 = new World(this);
			Stick stick3 = world4.AddStick(88, fam, 4, Info(256, 4, 6940));
			IReadOnlyList<IRgbDevice> readOnlyList5 = world4.Detect();
			t.Check("v2c/43-" + fam.ToString("x2") + "-rejected", readOnlyList5.Count == 0 && world4.Ops(88) == "r43" && stick3.Dev.Writes.Count == 0, world4.Ops(88));
		}
		World world5 = new World(this);
		SimSmbusDevice simSmbusDevice = world5.Backend.AddDevice(26);
		simSmbusDevice.Regs[67] = 27;
		simSmbusDevice.Regs[68] = 4;
		world5.Backend.AddDevice(80).Regs[67] = 27;
		world5.Detect();
		t.Check("v2d/device-at-1a-and-50-zero-transactions", world5.To(26).Count == 0 && world5.To(80).Count == 0 && world5.Backend.DeniedCount == 0 && simSmbusDevice.Reads == 0 && simSmbusDevice.Writes.Count == 0);
		t.Check("v2d/scan-only-58-5f", (from x in world5.Backend.Log.Select(((byte Addr, SmbusOp Op) l) => l.Addr).Distinct()
			orderby x
			select x).SequenceEqual(from x in Enumerable.Range(88, 8)
			select (byte)x));
	}

	private void Invariant1Rows(RgbTest t)
	{
		byte[] array = (from x in Enumerable.Range(80, 8).Concat(new int[2] { 54, 55 }).Concat(Enumerable.Range(24, 8))
			select (byte)x).ToArray();
		t.Check("inv1/core-set-denied-both-directions", array.All((byte a) => Invariant1.IsCoreDenied(a) && SmbusDenylist.Denies(a, write: true, SmbusProtocol.ByteData) && SmbusDenylist.Denies(a, write: false, SmbusProtocol.ByteData) && SmbusDenylist.Denies(a, write: true, SmbusProtocol.BlockData) && !SmbusAllowlist.Allows(a, write: true, SmbusDimmGen.Ddr4) && !SmbusAllowlist.Allows(a, write: false, SmbusDimmGen.Ddr4)));
		World w = new World(this)
		{
			ExpectDenied = true
		};
		byte[] buf = new byte[32];
		bool flag = array.All((byte a) => w.Bus.Run(a, new SmbusOp[1] { SmbusOp.WriteByteData(0, 0) }, buf, null) == TxResult.Denied && w.Bus.Run(a, new SmbusOp[1] { SmbusOp.WriteBlockData(49, new byte[32]) }, buf, null) == TxResult.Denied);
		bool flag2 = array.All((byte a) => w.Bus.Probe.ReadByteData(a, 67, out var _) == TxResult.Denied);
		t.Check("inv1/guarded-write-and-read-denied-zero-on-wire", (flag & flag2) && w.Backend.CallCount == 0 && w.Backend.DeniedCount == 0 && w.Mutex.AcquireCalls == 0);
		bool flag3 = array.All((byte a) => w.Backend.Xfer(a, SmbusOp.WriteByteData(0, 0), Span<byte>.Empty, out var _) == TxResult.Denied);
		t.Check("inv1/backend-recheck-denies-writes", flag3 && w.Backend.CallCount == 0 && w.Backend.DeniedCount == array.Length);
		t.Throws<InvalidOperationException>("inv1/bind-denied-address-throws", () =>
		{
			w.Bus.Bind(80, CorsairDramInfoPolicy.Instance, new RgbDeviceCaps(RgbClass.SmbusRam, RgbHwModes.None, 4, HwSpeed: false, HwBrightness: false, PreferHwForFree: false), "x");
		});
		TxResult txResult = w.Bus.Run(88, new SmbusOp[1]
		{
			new SmbusOp(Write: true, SmbusProtocol.Quick, 0, null, 0)
		}, buf, null);
		TxResult txResult2 = w.Bus.Run(88, new SmbusOp[1] { SmbusOp.WriteByteData(97, 0) }, buf, null);
		t.Check("inv1/no-probe-by-writing", txResult == TxResult.Denied && txResult2 == TxResult.NotPermitted && w.Backend.CallCount == 0, "quick=" + txResult.ToString() + " early=" + txResult2);
		w.Bus.BeginDetectionPass();
		t.Throws<InvalidOperationException>("inv2/bind-without-probe-evidence-throws", () =>
		{
			w.Bus.Bind(88, CorsairDramInfoPolicy.Instance, new RgbDeviceCaps(RgbClass.SmbusRam, RgbHwModes.None, 4, HwSpeed: false, HwBrightness: false, PreferHwForFree: false), "ram:0");
		});
	}

	private void InfoRead(RgbTest t)
	{
		World world = new World(this);
		Stick stick = world.AddStick(88, 27, 4, (byte[])V3Info.Clone());
		IReadOnlyList<IRgbDevice> readOnlyList = world.Detect();
		string text = "r43 r44 w61 w21 " + string.Join(" ", Enumerable.Repeat("r40", 32)) + " r42";
		t.Check("v3/sequence-exact", world.Ops(88) == text, world.Ops(88));
		t.Check("v3/writes-only-61-21-zero", stick.Dev.Writes.Count == 2 && stick.Dev.Writes[0].Cmd == 97 && stick.Dev.Writes[1].Cmd == 33 && stick.Dev.Writes.All(((byte Cmd, SmbusProtocol Protocol, byte[] Data) x) => x.Protocol == SmbusProtocol.ByteData && x.Data.Length == 1 && x.Data[0] == 0));
		CorsairDramDevice corsairDramDevice = ((readOnlyList.Count == 1) ? ((CorsairDramDevice)readOnlyList[0]) : null);
		t.Check("v3/decoded-dominator-ddr5-12-reversed-driven", corsairDramDevice != null && corsairDramDevice.LedCount == 12 && corsairDramDevice.Reverse && !corsairDramDevice.Caps.ReadOnly && corsairDramDevice.Name == CorsairDramModels.DominatorPlatinumDdr5.Name && corsairDramDevice.Info.Firmware == "2.5.300");
		t.Check("v3/one-mutex-hold-per-batch", world.Mutex.AcquireCalls == 19 && world.Mutex.ReleaseCalls == 19 && !world.Mutex.Held, "acq=" + world.Mutex.AcquireCalls);
		World world2 = new World(this);
		Stick stick2 = world2.AddStick(88, 27, 4, Info(256, 4, 6940), (byte)119);
		world2.AddStick(89, 27, 4, Info(256, 4, 6940));
		IReadOnlyList<IRgbDevice> readOnlyList2 = world2.Detect();
		t.Check("v3/crc-mismatch-retry-once-then-give-up", readOnlyList2.Count == 1 && readOnlyList2[0].Id == "ram:1" && CountW61(world2, 88) == 2 && stick2.Dev.Writes.All(((byte Cmd, SmbusProtocol Protocol, byte[] Data) x) =>
		{
			var (b2, _, _) = x;
			return (b2 == 33 || b2 == 97) ? true : false;
		}) && stick2.Dev.Writes.Count == 4 && world2.Fake.SleptMs == 80, "devs=" + readOnlyList2.Count + " w61=" + CountW61(world2, 88) + " slept=" + world2.Fake.SleptMs);
		t.Check("v3/crc-mismatch-logged-once", RgbSelftestRunner.Capture.Count("crc mismatch") == 1 && RgbSelftestRunner.Capture.Count("retried on the next pass (1/3)") == 1);
		world2.Reset();
		world2.Fake.Advance(20000L);
		IReadOnlyList<IRgbDevice> readOnlyList3 = world2.Detect();
		t.Check("v3/crc-second-pass-retries", world2.To(88).Count > 0 && world2.To(89).Count == 0 && readOnlyList3.Count == 0, world2.Ops(88));
		world2.Reset();
		world2.Fake.Advance(20000L);
		world2.Detect();
		t.Check("v3/crc-third-pass-gives-up", RgbSelftestRunner.Capture.Count("after 3 passes, not driven this session") == 1);
		world2.Reset();
		world2.Fake.Advance(20000L);
		IReadOnlyList<IRgbDevice> readOnlyList4 = world2.Detect();
		t.Check("v3/crc-give-up-latched-for-session", world2.To(88).Count == 0 && world2.To(89).Count == 0 && readOnlyList4.Count == 0, world2.Ops(88));
		World world3 = new World(this);
		Stick stick3 = world3.AddStick(88, 27, 4, Info(256, 4, 6940), (byte)119);
		world3.Detect();
		stick3.Dev.Regs[66] = CorsairDramCrc8.Compute(Info(256, 4, 6940));
		world3.Reset();
		world3.Fake.Advance(20000L);
		IReadOnlyList<IRgbDevice> readOnlyList5 = world3.Detect();
		t.Check("v3/crc-transient-recovers-next-pass", readOnlyList5.Count == 1 && readOnlyList5[0].Id == "ram:0", "devs=" + readOnlyList5.Count);
		World world4 = new World(this);
		Stick stick4 = world4.AddStick(88, 27, 4, Info(256, 4, 6940));
		stick4.CrcScript.Enqueue(119);
		stick4.CrcScript.Enqueue(187);
		IReadOnlyList<IRgbDevice> readOnlyList6 = world4.Detect();
		t.Check("v3/crc-bad-then-good-accepted", readOnlyList6.Count == 1 && CountW61(world4, 88) == 2 && !readOnlyList6[0].Caps.ReadOnly);
		World world5 = new World(this);
		Stick stick5 = world5.AddStick(88, 27, 4, Info(256, 4, 4660));
		IReadOnlyList<IRgbDevice> readOnlyList7 = world5.Detect();
		t.Check("v3/vid-mismatch-not-driven", readOnlyList7.Count == 0 && stick5.Dev.Writes.Count == 2 && RgbSelftestRunner.Capture.Count("is not corsair") == 1);
		World world6 = new World(this);
		world6.AddStick(88, 27, 4, Info(256, 4, 6940));
		world6.AddStick(89, 27, 4, Info(256, 4, 6940));
		world6.Backend.FailAt[3] = TxResult.BusError;
		IReadOnlyList<IRgbDevice> readOnlyList8 = world6.Detect();
		t.Check("v3/io-failure-disables-no-retry", world6.To(88).Count == 3 && RgbSelftestRunner.Capture.Count("disabled ram:0") == 1, world6.Ops(88));
		t.Check("v3/io-failure-other-stick-found", readOnlyList8.Count == 1 && readOnlyList8[0].Id == "ram:1");
		t.Check("v3/io-failure-log-outside-hold", !world6.Trace.LogInsideHold());
		world6.Reset();
		world6.Fake.Advance(20000L);
		IReadOnlyList<IRgbDevice> readOnlyList9 = world6.Detect();
		t.Check("v3/io-failure-latched-next-pass", world6.To(88).Count == 0 && world6.To(89).Count == 0 && readOnlyList9.Count == 0);
		World world7 = new World(this);
		world7.AddStick(88, 27, 4, Info(256, 4, 6940));
		world7.Mutex.Script.Enqueue(SmbusMutexWait.Acquired);
		world7.Mutex.Script.Enqueue(SmbusMutexWait.Timeout);
		IReadOnlyList<IRgbDevice> readOnlyList10 = world7.Detect();
		t.Check("v3/mutex-timeout-aborts-pass", readOnlyList10.Count == 0 && world7.Family.LastAbort == "mutex" && world7.Backend.CallCount == 1 && RgbSelftestRunner.Capture.Count("detection aborted (mutex)") == 1, "abort=" + world7.Family.LastAbort + " calls=" + world7.Backend.CallCount);
		world7.Fake.Advance(1000L);
		IReadOnlyList<IRgbDevice> readOnlyList11 = world7.Detect();
		t.Check("v3/mutex-timeout-nothing-latched", readOnlyList11.Count == 1 && world7.Family.LastAbort == null);
		World world8 = new World(this);
		world8.AddStick(88, 27, 4, Info(256, 4, 6940));
		world8.Mutex.Script.Enqueue(SmbusMutexWait.Acquired);
		world8.Mutex.Script.Enqueue(SmbusMutexWait.Acquired);
		world8.Mutex.Script.Enqueue(SmbusMutexWait.Acquired);
		world8.Mutex.Script.Enqueue(SmbusMutexWait.Timeout);
		IReadOnlyList<IRgbDevice> readOnlyList12 = world8.Detect();
		t.Check("v3/mutex-timeout-in-info-aborts", readOnlyList12.Count == 0 && world8.Family.LastAbort == "mutex" && RgbSelftestRunner.Capture.Count("disabled") == 0);
		world8.Fake.Advance(1000L);
		t.Check("v3/mutex-timeout-in-info-then-found", world8.Detect().Count == 1);
		World ab = new World(this);
		ab.AddStick(88, 27, 4, Info(256, 4, 6940));
		ab.Extra = (int idx) =>
		{
			if (idx == 5)
			{
				ab.Fake.Advance(200L);
			}
		};
		IReadOnlyList<IRgbDevice> readOnlyList13 = ab.Detect();
		t.Check("v3/batch-abort-counts-as-attempt", readOnlyList13.Count == 1 && CountW61(ab, 88) == 2 && readOnlyList13[0].Port.Health != DeviceHealthState.Disabled, "devs=" + readOnlyList13.Count + " w61=" + CountW61(ab, 88));
		World world9 = new World(this);
		world9.AddStick(88, 27, 4, Info(256, 4, 6940));
		world9.Hold.SetPolicy(RgbPolicy.HoldGame);
		IReadOnlyList<IRgbDevice> readOnlyList14 = world9.Detect();
		t.Check("v3/detects-in-game", readOnlyList14.Count == 1 && world9.Backend.CallCount > 0);
		World world10 = new World(this);
		for (byte b = 88; b <= 91; b++)
		{
			world10.AddStick(b, 28, 4, Info(256, 4, 6940));
		}
		IReadOnlyList<IRgbDevice> readOnlyList15 = world10.Detect();
		t.Check("detect/four-sticks-slots-0-3", readOnlyList15.Count == 4 && readOnlyList15.Select((IRgbDevice x) => x.Id).SequenceEqual(new string[4] { "ram:0", "ram:1", "ram:2", "ram:3" }) && readOnlyList15.Select((IRgbDevice x) => x.Zones[0].Index).SequenceEqual(new int[4] { 0, 1, 2, 3 }));
	}

	private void EnableCombos(RgbTest t)
	{
		(string, byte, byte, bool, string)[] array = new (string, byte, byte, bool, string)[5]
		{
			("v15/44-04-info28-4-driven", 4, 4, true, null),
			("v15/44-04-info28-5-driven", 4, 5, true, null),
			("v15/44-04-info28-3-readonly", 4, 3, false, "protocol"),
			("v15/44-03-info28-4-readonly-fw-update", 3, 4, false, "fw_update"),
			("v15/44-01-info28-4-readonly", 1, 4, false, "protocol")
		};
		for (int i = 0; i < array.Length; i++)
		{
			(string, byte, byte, bool, string) tuple = array[i];
			World world = new World(this);
			Stick stick = world.AddStick(88, 27, tuple.Item2, Info(256, tuple.Item3, 6940));
			IReadOnlyList<IRgbDevice> readOnlyList = world.Detect();
			CorsairDramDevice corsairDramDevice = ((readOnlyList.Count == 1) ? ((CorsairDramDevice)readOnlyList[0]) : null);
			if (corsairDramDevice == null)
			{
				t.Check(tuple.Item1, ok: false, "not detected");
				continue;
			}
			corsairDramDevice.Apply(FrameOut(Fill(10, Red), 1L));
			int num = stick.Dev.Writes.Count - 2;
			var (row, _, _, _, _) = tuple;
			int ok;
			if (corsairDramDevice.Caps.ReadOnly == !tuple.Item4 && corsairDramDevice.Reason == tuple.Item5 && num == (tuple.Item4 ? 1 : 0))
			{
				if (tuple.Item4)
				{
					List<(byte Cmd, SmbusProtocol Protocol, byte[] Data)> writes = stick.Dev.Writes;
					ok = ((writes[writes.Count - 1].Cmd == 49) ? 1 : 0);
				}
				else
				{
					ok = 1;
				}
			}
			else
			{
				ok = 0;
			}
			t.Check(row, (byte)ok != 0, "readonly=" + corsairDramDevice.Caps.ReadOnly + " reason=" + corsairDramDevice.Reason + " writesAfterI4=" + num);
			if (tuple.Item2 == 4 && tuple.Item3 == 3)
			{
				t.Check("v15/readonly-logged-once-with-both-values", RgbSelftestRunner.Capture.Count("not driven (protocol) reg44=04 info28=3") == 1);
				world.Reset();
				TxResult txResult = ((SmbusDeviceHandle)corsairDramDevice.Port).Execute(CorsairDramFrames.ToBatch(CorsairDramFrames.Build(10, reverse: false, Fill(10, Red))));
				t.Check("v15/readonly-port-refuses-frame", txResult == TxResult.NotPermitted && world.Backend.CallCount == 0, "r=" + txResult);
			}
		}
	}

	private void PidEdges(RgbTest t)
	{
		ushort[] array = new ushort[2] { 0, 65535 };
		for (int i = 0; i < array.Length; i++)
		{
			ushort pid = array[i];
			World world = new World(this);
			Stick stick = world.AddStick(88, 27, 4, Info(pid, 4, 6940));
			IReadOnlyList<IRgbDevice> readOnlyList = world.Detect();
			CorsairDramDevice corsairDramDevice = ((readOnlyList.Count == 1) ? ((CorsairDramDevice)readOnlyList[0]) : null);
			corsairDramDevice?.Apply(FrameOut(Fill(10, Red), 1L));
			t.Check("v17/pid-" + pid.ToString("x4") + "-readonly-unknown-model", corsairDramDevice != null && corsairDramDevice.Caps.ReadOnly && corsairDramDevice.Reason == "unknown_model" && corsairDramDevice.Name == CorsairDramModels.Unknown.Name && stick.Dev.Writes.Count == 2, (corsairDramDevice == null) ? "not detected" : ("reason=" + corsairDramDevice.Reason + " writes=" + stick.Dev.Writes.Count));
		}
		CorsairDramDevice corsairDramDevice2 = DriveOne(2321, out World w, 4, 4);
		t.Check("v17/pid-0911-driven-vengeance-ddr5-10", !corsairDramDevice2.Caps.ReadOnly && corsairDramDevice2.LedCount == 10 && corsairDramDevice2.Name == CorsairDramModels.VengeanceDdr5.Name);
		RgbPlatformFacts facts = Mem(Mod("A2", "Corsair", "CMG16GX4M2E3200C16", 26), Mod("B2", "Corsair", "CMG16GX4M2E3200C16", 26));
		CorsairDramDevice corsairDramDevice3 = DriveOne(1911, out w, 4, 4, facts);
		t.Check("v17/unknown-pid-single-known-prefix-fallback", !corsairDramDevice3.Caps.ReadOnly && corsairDramDevice3.LedCount == 6 && corsairDramDevice3.FieldLine.Contains("from=prefix"), corsairDramDevice3.FieldLine);
		World world2 = new World(this, Mem(Mod("A2", "Corsair", "CMG16GX4M2E3200C16", 26), Mod("B2", "Corsair", "CMH16GX4M2E3200C16", 26)));
		world2.AddStick(88, 27, 4, Info(1911, 4, 6940));
		IReadOnlyList<IRgbDevice> readOnlyList2 = world2.Detect();
		t.Check("v17/unknown-pid-mixed-prefix-readonly", readOnlyList2.Count == 1 && readOnlyList2[0].Caps.ReadOnly && ((CorsairDramDevice)readOnlyList2[0]).Reason == "unknown_model");
		World world3 = new World(this, facts);
		world3.AddStick(88, 27, 4, Info(256, 4, 6940));
		IReadOnlyList<IRgbDevice> readOnlyList3 = world3.Detect();
		t.Check("v17/prefix-disagrees-trust-pid-and-log", readOnlyList3.Count == 1 && ((CorsairDramDevice)readOnlyList3[0]).LedCount == 10 && RgbSelftestRunner.Capture.Count("trusting pid") == 1);
	}

	private void Apply(RgbTest t)
	{
		CorsairDramDevice corsairDramDevice = DriveOne(256, out World w, 4, 4);
		SimSmbusDevice simSmbusDevice = w.Backend.Devices[88];
		RgbDeviceCaps caps = corsairDramDevice.Caps;
		t.Check("apply/caps-zone-identity", (object)caps != null && caps.Class == RgbClass.SmbusRam && caps.HwModes == RgbHwModes.None && !caps.HwSpeed && !caps.HwBrightness && !caps.PreferHwForFree && !caps.ReadOnly && corsairDramDevice.Caps.StreamMaxFps == 30 && corsairDramDevice.Zones.Count == 1 && corsairDramDevice.Zones[0] == new RgbZone(RgbGroup.Ram, RgbZoneKind.RamStick, 0, 10) && corsairDramDevice.Id == "ram:0" && corsairDramDevice.Brand == "corsair" && corsairDramDevice.Family == RgbFamily.CorsairDram && corsairDramDevice.Bus == RgbBusKind.Smbus && corsairDramDevice.Name.Length <= 64);
		corsairDramDevice.Apply(FrameOut(Fill(10, Red), 1L));
		List<(byte Cmd, SmbusProtocol Protocol, byte[] Data)> writes = simSmbusDevice.Writes;
		t.Hex("apply/v5-block31-on-wire", "0A FF 00 00 FF 00 00 FF 00 00 FF 00 00 FF 00 00 FF 00 00 FF 00 00 FF 00 00 FF 00 00 FF 00 00 6C", writes[writes.Count - 1].Data);
		t.Eq("apply/v5-one-hold-one-block", "mutex+ | xfer 58 w 31 p5 | mutex-", w.Wire());
		w.Reset();
		corsairDramDevice.Apply(FrameOut(Fill(10, Red), 1L));
		t.Check("apply/identical-frame-skipped", w.Backend.CallCount == 0 && w.Mutex.AcquireCalls == 0);
		corsairDramDevice.Apply(OffOut(1L));
		List<(byte Cmd, SmbusProtocol Protocol, byte[] Data)> writes2 = simSmbusDevice.Writes;
		t.Hex("apply/v8-off-black-frame", "0A 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 BB", writes2[writes2.Count - 1].Data);
		w.Reset();
		corsairDramDevice.Reinit(RgbReinitReason.Resume);
		corsairDramDevice.Apply(OffOut(1L));
		t.Check("apply/reinit-clears-shadow", w.Backend.CallCount == 1);
		w.Reset();
		corsairDramDevice.Apply(FrameOut(Fill(3, Red), 1L));
		List<(byte Cmd, SmbusProtocol Protocol, byte[] Data)> writes3 = simSmbusDevice.Writes;
		byte[] item = writes3[writes3.Count - 1].Data;
		bool flag = item.Length == 32 && item[0] == 10;
		for (int i = 0; i < 3; i++)
		{
			flag &= item[1 + 3 * i] == byte.MaxValue && item[2 + 3 * i] == 0 && item[3 + 3 * i] == 0;
		}
		for (int j = 10; j <= 30; j++)
		{
			flag &= item[j] == 0;
		}
		flag &= item[31] == CorsairDramCrc8.Compute(item.AsSpan(0, 31));
		t.Check("apply/short-frame-padded-black", flag, RgbTest.ToHex(item));
		w.Reset();
		corsairDramDevice.Apply(new RgbOutput
		{
			Kind = RgbOutputKind.Hw,
			Hw = new RgbHwIntent[1]
			{
				new RgbHwIntent(HwMode.Breath, Red, 50, 100)
			},
			Revision = 2L
		});
		t.Check("apply/hw-output-ignored", w.Backend.CallCount == 0);
		SmbusDeviceHandle smbusDeviceHandle = (SmbusDeviceHandle)corsairDramDevice.Port;
		TxResult txResult = smbusDeviceHandle.Execute(new SmbusBatch(SmbusOp.WriteByteData(130, 1)));
		TxResult txResult2 = smbusDeviceHandle.Execute(new SmbusBatch(SmbusOp.WriteByteData(35, 0)));
		TxResult txResult3 = smbusDeviceHandle.Execute(new SmbusBatch(SmbusOp.WriteByteData(32, 16)));
		TxResult txResult4 = smbusDeviceHandle.Execute(new SmbusBatch(SmbusOp.WriteByteData(11, 0)));
		TxResult txResult5 = smbusDeviceHandle.Execute(new SmbusBatch(SmbusOp.WriteWordData(144, 65290)));
		TxResult txResult6 = smbusDeviceHandle.ReadByteData(67, out var _);
		TxResult txResult7 = smbusDeviceHandle.Execute(new SmbusBatch(SmbusOp.WriteBlockData(49, new byte[20])));
		t.Check("apply/port-refuses-everything-but-frame-blocks", txResult == TxResult.SaveRefused && txResult2 == TxResult.NotPermitted && txResult3 == TxResult.NotPermitted && txResult4 == TxResult.NotPermitted && txResult5 == TxResult.NotPermitted && txResult6 == TxResult.NotPermitted && txResult7 == TxResult.NotPermitted && w.Backend.CallCount == 0 && w.Mutex.AcquireCalls == 0 && !w.Bus.Closed, "82=" + txResult.ToString() + " 23=" + txResult2.ToString() + " 20=" + txResult3.ToString() + " 0b=" + txResult4.ToString() + " 90=" + txResult5.ToString() + " r43=" + txResult6.ToString() + " short=" + txResult7);
		corsairDramDevice.Close();
		w.Reset();
		corsairDramDevice.Apply(FrameOut(Fill(10, Blue), 1L));
		t.Check("apply/after-close-silent", w.Backend.CallCount == 0);
		CorsairDramDevice corsairDramDevice2 = DriveOne(512, out World w2, 4, 4);
		SimSmbusDevice simSmbusDevice2 = w2.Backend.Devices[88];
		corsairDramDevice2.Apply(FrameOut(V6Colours(), 1L));
		t.Check("apply/v6-dominator-two-writes", simSmbusDevice2.Writes.Count == 4 && simSmbusDevice2.Writes[2].Cmd == 49 && simSmbusDevice2.Writes[3].Cmd == 50);
		List<(byte Cmd, SmbusProtocol Protocol, byte[] Data)> writes4 = simSmbusDevice2.Writes;
		t.Hex("apply/v6-reversed-block31-on-wire", "0C DC 23 40 C8 37 40 B4 4B 40 A0 5F 40 8C 73 40 78 87 40 64 9B 40 50 AF 40 3C C3 40 28 D7 40 14", writes4[writes4.Count - 2].Data);
		List<(byte Cmd, SmbusProtocol Protocol, byte[] Data)> writes5 = simSmbusDevice2.Writes;
		t.Hex("apply/v6-reversed-block32-on-wire", "EB 40 00 FF 40 50", writes5[writes5.Count - 1].Data);
		t.Eq("apply/v6-one-hold-two-blocks", "mutex+ | xfer 58 w 31 p5 | xfer 58 w 32 p5 | mutex-", w2.Wire());
		w2.Reset();
		corsairDramDevice2.Apply(OffOut(1L));
		List<(byte Cmd, SmbusProtocol Protocol, byte[] Data)> writes6 = simSmbusDevice2.Writes;
		t.Hex("apply/v8-off-12-block31-on-wire", "0C 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00", writes6[writes6.Count - 2].Data);
		List<(byte Cmd, SmbusProtocol Protocol, byte[] Data)> writes7 = simSmbusDevice2.Writes;
		t.Hex("apply/v8-off-12-block32-on-wire", "00 00 00 00 00 56", writes7[writes7.Count - 1].Data);
		DriveOne(1024, out World w3, 4, 4).Apply(FrameOut(Fill(6, Blue), 1L));
		List<(byte Cmd, SmbusProtocol Protocol, byte[] Data)> writes8 = w3.Backend.Devices[88].Writes;
		t.Hex("apply/v7-6-led-padded-on-wire", "06 00 00 FF 00 00 FF 00 00 FF 00 00 FF 00 00 FF 00 00 FF 9A 00 00 00 00 00 00 00 00 00 00 00 00", writes8[writes8.Count - 1].Data);
		t.Check("apply/v7-single-block", w3.Backend.CallCount == 1);
		CorsairDramDevice corsairDramDevice3 = DriveOne(513, out World w4, 4, 4);
		IEnumerable<Rgb8> source = Fill(10, new Rgb8(16, 32, 48)).Concat(Fill(2, Rgb8.Black));
		corsairDramDevice3.Apply(FrameOut(source.Reverse().ToArray(), 1L));
		List<(byte Cmd, SmbusProtocol Protocol, byte[] Data)> writes9 = w4.Backend.Devices[88].Writes;
		t.Hex("apply/v4-via-reversed-model-block31", "0C 10 20 30 10 20 30 10 20 30 10 20 30 10 20 30 10 20 30 10 20 30 10 20 30 10 20 30 10 20 30 00", writes9[writes9.Count - 2].Data);
		List<(byte Cmd, SmbusProtocol Protocol, byte[] Data)> writes10 = w4.Backend.Devices[88].Writes;
		t.Hex("apply/v4-via-reversed-model-block32", "00 00 00 00 00 65", writes10[writes10.Count - 1].Data);
	}

	private void FailureIsolation(RgbTest t)
	{
		World world = new World(this);
		world.AddStick(88, 27, 4, Info(256, 4, 6940));
		world.AddStick(89, 27, 4, Info(256, 4, 6940));
		IReadOnlyList<IRgbDevice> readOnlyList = world.Detect();
		if (readOnlyList.Count != 2)
		{
			t.Check("v13/setup", ok: false, "devs=" + readOnlyList.Count);
			return;
		}
		CorsairDramDevice corsairDramDevice = (CorsairDramDevice)readOnlyList[0];
		CorsairDramDevice corsairDramDevice2 = (CorsairDramDevice)readOnlyList[1];
		world.Reset();
		corsairDramDevice.Apply(FrameOut(Fill(10, Red), 1L));
		corsairDramDevice2.Apply(FrameOut(Fill(10, Red), 1L));
		bool flag = false;
		for (int i = 0; i < 8; i++)
		{
			world.Fake.Advance(5001L);
			world.Backend.FailAt[world.Backend.CallCount + 1] = TxResult.BusError;
			corsairDramDevice.Apply(FrameOut(Fill(10, new Rgb8(0, 0, (byte)(200 + i))), 1L));
			if (i == 6)
			{
				flag = corsairDramDevice.Port.Health != DeviceHealthState.Disabled;
			}
		}
		t.Check("v13/block-write-failure-disables", flag && corsairDramDevice.Port.Health == DeviceHealthState.Disabled);
		t.Check("v13/one-log-line", RgbSelftestRunner.Capture.Count("disabled ram:0") == 1);
		t.Check("v13/log-after-release", !world.Trace.LogInsideHold());
		int count = world.To(88).Count;
		for (int j = 0; j < 5; j++)
		{
			world.Fake.Advance(300L);
			corsairDramDevice.Apply(FrameOut(Fill(10, new Rgb8((byte)j, 1, 2)), 1L));
		}
		corsairDramDevice.Reinit(RgbReinitReason.Resume);
		corsairDramDevice.Apply(OffOut(1L));
		t.Check("v13/zero-further-transactions", world.To(88).Count == count, "before=" + count + " after=" + world.To(88).Count);
		t.Check("v13/no-fallback-word-writes", world.Backend.Log.All(((byte Addr, SmbusOp Op) l) => l.Op.Protocol != SmbusProtocol.WordData));
		world.Fake.Advance(300L);
		int count2 = world.To(89).Count;
		corsairDramDevice2.Apply(FrameOut(Fill(10, Blue), 1L));
		t.Check("v13/other-stick-unaffected", world.To(89).Count == count2 + 1 && corsairDramDevice2.Port.Health == DeviceHealthState.Active);
		t.Check("v13/log-once-after-more-applies", RgbSelftestRunner.Capture.Count("disabled ram:0") == 1);
		world.Reset();
		world.Fake.Advance(20000L);
		IReadOnlyList<IRgbDevice> readOnlyList2 = world.Detect();
		t.Check("v13/rescan-keeps-disable-latch", world.To(88).Count == 0 && world.To(89).Count == 0 && readOnlyList2.Count == 0);
		world.Fake.Advance(300L);
		int count3 = world.To(89).Count;
		corsairDramDevice2.Apply(FrameOut(Fill(10, Red), 1L));
		t.Check("v13/rescan-live-device-still-writes", world.To(89).Count == count3 + 1 && corsairDramDevice2.Port.Health == DeviceHealthState.Active);
	}

	private void HoldAndRate(RgbTest t)
	{
		CorsairDramDevice corsairDramDevice = DriveOne(256, out World w, 4, 4);
		w.Hold.SetPolicy(RgbPolicy.HoldGame);
		corsairDramDevice.Apply(FrameOut(Fill(10, Red), 7L));
		t.Check("hold/game-apply-outside-burst-held", w.Backend.CallCount == 0 && w.Mutex.AcquireCalls == 0);
		bool flag = corsairDramDevice.Port.BeginBurst(7L);
		corsairDramDevice.Apply(FrameOut(Fill(10, Red), 7L));
		corsairDramDevice.Port.EndBurst();
		t.Check("hold/game-one-burst-one-frame", flag && w.Backend.CallCount == 1);
		t.Check("hold/game-second-burst-same-revision-refused", !corsairDramDevice.Port.BeginBurst(7L));
		corsairDramDevice.Port.EndBurst();
		w.Fake.Advance(1000L);
		corsairDramDevice.Apply(FrameOut(Fill(10, Blue), 7L));
		t.Check("hold/game-no-streaming-after-burst", w.Backend.CallCount == 1);
		t.Check("rate/ram-caps-at-ram-max-fps", corsairDramDevice.Caps.StreamMaxFps == 30 && corsairDramDevice.Caps.HwModes == RgbHwModes.None);
		CorsairDramDevice corsairDramDevice2 = DriveOne(256, out World w2, 4, 4);
		for (int i = 0; i < 100; i++)
		{
			corsairDramDevice2.Apply(FrameOut(Fill(10, new Rgb8((byte)i, 0, 0)), 1L));
		}
		t.Check("rate/runaway-frames-dropped-not-queued", w2.Backend.CallCount >= 1 && w2.Backend.CallCount <= 30 && corsairDramDevice2.Port.Health == DeviceHealthState.Active, "calls=" + w2.Backend.CallCount);
	}

	private void DropAndRecover(RgbTest t)
	{
		CorsairDramDevice corsairDramDevice = DriveOne(256, out World w, 4, 4);
		SmbusDeviceHandle smbusDeviceHandle = (SmbusDeviceHandle)corsairDramDevice.Port;
		SimSmbusDevice simSmbusDevice = w.Backend.Devices[88];
		long nowMs = w.Fake.NowMs;
		for (int i = 0; i < 30; i++)
		{
			corsairDramDevice.Apply(FrameOut(Fill(10, new Rgb8((byte)(i + 1), 0, 0)), 1L));
			w.Fake.Advance(30L);
		}
		int callCount = w.Backend.CallCount;
		bool flag = !smbusDeviceHandle.TakeFrameDrop(out var retryAtMs);
		corsairDramDevice.Apply(FrameOut(Fill(10, Blue), 1L));
		bool flag2 = smbusDeviceHandle.TakeFrameDrop(out var retryAtMs2);
		bool flag3 = !smbusDeviceHandle.TakeFrameDrop(out retryAtMs);
		bool ok = ((((callCount == 30) & flag) && w.Backend.CallCount == callCount) & flag2 & flag3) && retryAtMs2 == nowMs + 1000 && smbusDeviceHandle.FramesDropped == 1 && smbusDeviceHandle.Health == DeviceHealthState.Active;
		string[] array = new string[8]
		{
			"calls=",
			w.Backend.CallCount.ToString(),
			" dropped=",
			flag2.ToString(),
			" retryAt=",
			null,
			null,
			null
		};
		retryAtMs = retryAtMs2 - nowMs;
		array[5] = retryAtMs.ToString();
		array[6] = " frames=";
		array[7] = smbusDeviceHandle.FramesDropped.ToString();
		t.Check("drop/animate-fifth-signalled-once-with-window-time", ok, string.Concat(array));
		w.Fake.Advance(nowMs + 999 - w.Fake.NowMs);
		corsairDramDevice.Apply(FrameOut(Fill(10, Blue), 1L));
		bool flag4 = w.Backend.CallCount == callCount && smbusDeviceHandle.TakeFrameDrop(out var retryAtMs3) && retryAtMs3 == nowMs + 1000;
		w.Fake.Advance(1L);
		corsairDramDevice.Apply(FrameOut(Fill(10, Blue), 1L));
		int ok2;
		if (flag4 && w.Backend.CallCount == callCount + 1)
		{
			List<(byte Cmd, SmbusProtocol Protocol, byte[] Data)> writes = simSmbusDevice.Writes;
			if (writes[writes.Count - 1].Data[3] == byte.MaxValue)
			{
				List<(byte Cmd, SmbusProtocol Protocol, byte[] Data)> writes2 = simSmbusDevice.Writes;
				if (writes2[writes2.Count - 1].Data[1] == 0)
				{
					ok2 = ((!smbusDeviceHandle.TakeFrameDrop(out retryAtMs)) ? 1 : 0);
					goto IL_0277;
				}
			}
		}
		ok2 = 0;
		goto IL_0277;
		IL_0277:
		t.Check("drop/same-frame-goes-at-window-time-not-before", (byte)ok2 != 0, "early=" + flag4 + " calls=" + w.Backend.CallCount);
		w.Fake.Advance(10L);
		int framesDropped = smbusDeviceHandle.FramesDropped;
		corsairDramDevice.Apply(FrameOut(Fill(10, Red), 1L));
		bool flag5 = smbusDeviceHandle.FramesDropped == framesDropped + 1 && w.Backend.CallCount == callCount + 1;
		w.Fake.Advance(1000L);
		corsairDramDevice.Apply(FrameOut(Fill(10, new Rgb8(9, 9, 9)), 1L));
		t.Check("drop/later-ok-frame-clears-pending", flag5 && w.Backend.CallCount == callCount + 2 && !smbusDeviceHandle.TakeFrameDrop(out retryAtMs), "dropped=" + flag5 + " calls=" + w.Backend.CallCount + " frames=" + smbusDeviceHandle.FramesDropped);
		CorsairDramDevice corsairDramDevice2 = DriveOne(256, out World w2, 4, 4);
		SmbusDeviceHandle smbusDeviceHandle2 = (SmbusDeviceHandle)corsairDramDevice2.Port;
		SimSmbusDevice simSmbusDevice2 = w2.Backend.Devices[88];
		w2.Hold.SetPolicy(RgbPolicy.HoldGame);
		long nowMs2 = w2.Fake.NowMs;
		bool flag6 = smbusDeviceHandle2.BeginBurst(10L);
		corsairDramDevice2.Apply(FrameOut(Fill(10, Red), 10L));
		smbusDeviceHandle2.EndBurst();
		w2.Fake.Advance(300L);
		bool flag7 = smbusDeviceHandle2.BeginBurst(11L);
		corsairDramDevice2.Apply(FrameOut(Fill(10, Blue), 11L));
		smbusDeviceHandle2.EndBurst();
		bool flag8 = smbusDeviceHandle2.TakeFrameDrop(out var retryAtMs4);
		bool flag9 = smbusDeviceHandle2.BeginBurst(11L);
		corsairDramDevice2.Apply(FrameOut(Fill(10, Blue), 11L));
		smbusDeviceHandle2.EndBurst();
		bool flag10 = w2.Backend.CallCount == 1;
		w2.Fake.Advance(retryAtMs4 - w2.Fake.NowMs);
		bool flag11 = smbusDeviceHandle2.BeginBurst(11L);
		corsairDramDevice2.Apply(FrameOut(Fill(10, Blue), 11L));
		smbusDeviceHandle2.EndBurst();
		int num;
		if (w2.Backend.CallCount == 2)
		{
			List<(byte Cmd, SmbusProtocol Protocol, byte[] Data)> writes3 = simSmbusDevice2.Writes;
			if (writes3[writes3.Count - 1].Data[3] == byte.MaxValue)
			{
				List<(byte Cmd, SmbusProtocol Protocol, byte[] Data)> writes4 = simSmbusDevice2.Writes;
				num = ((writes4[writes4.Count - 1].Data[1] == 0) ? 1 : 0);
				goto IL_0543;
			}
		}
		num = 0;
		goto IL_0543;
		IL_0543:
		bool flag12 = (byte)num != 0;
		bool flag13 = !smbusDeviceHandle2.BeginBurst(11L);
		smbusDeviceHandle2.EndBurst();
		t.Check("drop/hold-refund-burst-until-frame-reaches-wire", ((flag6 & flag7 & flag8) && retryAtMs4 == nowMs2 + 1000) & flag9 & flag10 & flag11 & flag12 & flag13, "b1=" + flag6 + " b2=" + flag7 + " drop=" + flag8 + " at=" + (retryAtMs4 - nowMs2) + " r1=" + flag9 + " one=" + flag10 + " r2=" + flag11 + " blue=" + flag12 + " third=" + !flag13);
		SmbusDeviceHandle smbusDeviceHandle3 = (SmbusDeviceHandle)DriveOne(256, out World w3, 4, 4).Port;
		w3.Hold.SetPolicy(RgbPolicy.HoldGame);
		SmbusBatch batch = CorsairDramFrames.ToBatch(CorsairDramFrames.Build(10, reverse: false, Fill(10, Red)));
		SmbusBatch batch2 = CorsairDramFrames.ToBatch(CorsairDramFrames.Build(10, reverse: false, Fill(10, Blue)));
		bool flag14 = smbusDeviceHandle3.BeginBurst(1L) && smbusDeviceHandle3.Execute(batch) == TxResult.Ok;
		smbusDeviceHandle3.EndBurst();
		w3.Fake.Advance(10L);
		int num2 = 0;
		int num3 = 0;
		for (int j = 0; j < 300; j++)
		{
			if (smbusDeviceHandle3.BeginBurst(2L))
			{
				num2++;
				if (smbusDeviceHandle3.Execute(batch2) == TxResult.Ok)
				{
					num3++;
				}
			}
			smbusDeviceHandle3.EndBurst();
		}
		t.Check("drop/buggy-driver-refund-loop-never-bypasses-cap", flag14 && num3 == 0 && w3.Backend.CallCount == 1 && num2 >= 2 && num2 < 300 && smbusDeviceHandle3.Health != DeviceHealthState.Disabled, "first=" + flag14 + " ok=" + num3 + " calls=" + w3.Backend.CallCount + " opened=" + num2 + " health=" + smbusDeviceHandle3.Health);
	}

	private static void Registry(RgbTest t)
	{
		List<ISmbusFamily> list = RgbFamilyRegistry.Smbus.Where((ISmbusFamily f) => f is CorsairDramFamily).ToList();
		t.Check("registry/corsair-family-found-once", list.Count == 1 && list[0].Family == RgbFamily.CorsairDram);
		t.Eq("registry/brand-wire-name", "corsair", RgbWireNames.BrandOf(RgbFamily.CorsairDram));
	}

	private void AddressWindow(RgbTest t)
	{
		int num = 0;
		int num2 = 0;
		foreach (World world in _worlds)
		{
			num += world.OutOfWindow;
			if (!world.ExpectDenied)
			{
				num2 += world.DeniedTotal + world.Backend.DeniedCount;
			}
		}
		t.Check("addr/only-path-window-in-every-scenario", num == 0 && num2 == 0 && _worlds.Count > 20, "outside=" + num + " denied=" + num2 + " worlds=" + _worlds.Count);
		t.Check("addr/no-mutex-left-held", _worlds.All((World w) => !w.Mutex.Held));
	}

	private void LiveCancellation(RgbTest t)
	{
		for (int at = 0; at <= 44; at++)
		{
			World world = new World(this);
			world.AddStick(88, 28, 4, V3Info);
			bool allowed = at != 0;
			world.RamAllowed = () => allowed;
			world.Extra = (int n) =>
			{
				if (n == at)
				{
					allowed = false;
				}
			};
			int num;
			if (at <= 2)
			{
				num = at;
			}
			else if (at <= 4)
			{
				num = 4;
			}
			else
			{
				num = ((at <= 36) ? (4 + (at - 4 + 3) / 4 * 4) : at);
			}
			t.Check("live-cancel/boundary-" + at, world.Detect().Count == 0 && world.Family.LastAbort == "held" && world.Backend.CallCount == num && !world.Bus.HasPermit(88) && !world.Mutex.Held);
			allowed = true;
			world.Extra = null;
			world.Clock.Sleep(2000);
			world.Backend.ResetCounters();
			t.Check("live-cancel/full-identity-retry-" + at, world.Detect().Count == 1 && world.Family.LastAbort == null && world.To(88).Count == 37 && world.Bus.HasPermit(88));
		}
		World world2 = new World(this);
		world2.AddStick(88, 28, 4, V3Info);
		bool live = true;
		world2.RamAllowed = () => live;
		for (int num2 = 0; num2 < 4; num2++)
		{
			live = true;
			world2.Backend.ResetCounters();
			world2.Clock.Sleep(2000);
			world2.Extra = (int n) =>
			{
				if (n == 37)
				{
					live = false;
				}
			};
			t.Check("live-cancel/last-read-not-crc-strike-" + num2, world2.Detect().Count == 0 && world2.Family.LastAbort == "held");
		}
		live = true;
		world2.Extra = null;
		world2.Clock.Sleep(2000);
		world2.Backend.ResetCounters();
		t.Check("live-cancel/repeated-cancellation-never-latches-rejected", world2.Detect().Count == 1);
	}
}
