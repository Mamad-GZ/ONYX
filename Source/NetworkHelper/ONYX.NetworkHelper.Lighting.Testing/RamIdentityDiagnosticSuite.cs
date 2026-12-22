using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ONYX.NetworkHelper.Lighting.Drivers;
using ONYX.NetworkHelper.Lighting.Host;
using ONYX.Rgb;
using ONYX.Rgb.Testing;

namespace ONYX.NetworkHelper.Lighting.Testing;

public sealed class RamIdentityDiagnosticSuite : IRgbSelftestSuite
{
	private sealed class IdentityWorld
	{
		public readonly FakeClock Clock = new FakeClock(1000000L);

		public readonly SimSmbusBackend Backend;

		public readonly FakeSmbusMutex Mutex;

		public readonly GuardedSmbus Bus;

		public readonly List<string> Lines = new List<string>();

		public Func<bool> Allowed = () => true;

		public IdentityWorld()
		{
			RgbTrace trace = new RgbTrace();
			HoldGate holdGate = new HoldGate();
			holdGate.SetPolicy(RgbPolicy.Animate);
			Backend = new SimSmbusBackend(trace, isPiix4: true, SmbusDimmGen.Ddr5)
			{
				Port = 2
			};
			Mutex = new FakeSmbusMutex(trace);
			Bus = new GuardedSmbus(Backend, Mutex, holdGate, Clock, SmbusDimmGen.Ddr5);
		}

		public byte[] Add(byte address, string mode = "stable")
		{
			byte[] mem = new byte[65536];
			byte[] bytes = Encoding.ASCII.GetBytes((mode == "unknown") ? "NEW-FW-123" : "AUDA0-E6K5-0101");
			Array.Copy(bytes, 0, mem, 4096, bytes.Length);
			for (int i = 0; i < 64; i++)
			{
				mem[7168 + i] = (byte)(i + 1);
			}
			string text = mode;
			if ((text == "micron_a" || text == "micron_b") ? true : false)
			{
				Array.Copy(EneDram.Micron, 0, mem, (mode == "micron_a") ? 4133 : 4144, 6);
			}
			int ptr = 0;
			Dictionary<int, int> reads = new Dictionary<int, int>();
			SimSmbusDevice simSmbusDevice = Backend.AddDevice(address);
			simSmbusDevice.OnWrite = (SmbusOp op) =>
			{
				ptr = EneDram.PointerOf(in op);
				return ptr >= 0;
			};
			simSmbusDevice.OnRead = (SmbusOp op) =>
			{
				byte command = op.Command;
				if (command >= 160 && command <= 175)
				{
					return new byte[1] { (byte)(op.Command - 160) };
				}
				if (EneDram.IsDataRead(in op))
				{
					reads.TryGetValue(ptr, out var value);
					reads[ptr] = value + 1;
					byte b = mem[ptr];
					if (value == 1 && ((mode == "unstable_name" && ptr == 4096) || (mode == "unstable_config" && ptr == 7168)))
					{
						b ^= 1;
					}
					return new byte[1] { b };
				}
				return (byte[]?)null;
			};
			return mem;
		}

		public string Run(SmbiosInfo? smbios = null)
		{
			return RgbRamIdentityDiagnostic.Run(Bus, smbios ?? Kingmax(), Clock, Allowed, Lines.Add);
		}
	}

	public string Name => "ram-identity-diagnostic";

	public int Order => 69;

	public RgbHostKind Host => RgbHostKind.Helper;

	internal static SmbiosInfo Kingmax(params SmbiosMemory[] extra)
	{
		return SimSmbios.Build("Gigabyte Technology Co., Ltd.", "B850M FORCE", new SmbiosMemory[1]
		{
			new SmbiosMemory("DIMM 1", "Kingmax Semiconductor", "HZH2MH4-S28", 34, 9)
		}.Concat(extra).ToArray());
	}

	public void Run(RgbTest t)
	{
		SmbiosMemory[] array = new SmbiosMemory[5]
		{
			new SmbiosMemory("A2", "Kingston", "HZH2MH4-S28", 34, 9),
			new SmbiosMemory("A2", "KINGMAX", "unknown", 34, 9),
			new SmbiosMemory("A2", "KINGMAX", "HZH2MH4-S28", 26, 9),
			new SmbiosMemory("A2", "KINGMAX", "HZH2MH4-S28", 34, 13),
			new SmbiosMemory("A2", "Patriot", "PVV", 34, 9)
		};
		foreach (SmbiosMemory smbiosMemory in array)
		{
			t.Check("gate/reject/" + smbiosMemory.Manufacturer + "/" + smbiosMemory.PartNumber + "/" + smbiosMemory.MemoryType + "/" + smbiosMemory.FormFactor, !RgbRamIdentityDiagnostic.Candidate(Kingmax(smbiosMemory)));
		}
		t.Check("gate/empty-rejected", !RgbRamIdentityDiagnostic.Candidate(SmbiosInfo.Empty));
		RgbTrace trace = new RgbTrace();
		SimSmbusBackend simSmbusBackend = new SimSmbusBackend(trace, isPiix4: false, SmbusDimmGen.Ddr5);
		GuardedSmbus bus = new GuardedSmbus(simSmbusBackend, new FakeSmbusMutex(trace), new HoldGate(), new FakeClock(1000000L), SmbusDimmGen.Ddr5);
		t.Check("gate/runner-rechecks-identity", RgbRamIdentityDiagnostic.Run(bus, SmbiosInfo.Empty, new FakeClock(1000000L), () => true) == "ineligible reads=0 writes=0" && simSmbusBackend.CallCount == 0);
		string[] array2 = new string[9] { "signature", "mismatch", "absent", "nack-mid", "timeout", "slow", "budget", "held", "mutex" };
		foreach (string mode in array2)
		{
			RgbTrace trace2 = new RgbTrace();
			FakeClock clock = new FakeClock(1000000L);
			HoldGate holdGate = new HoldGate();
			holdGate.SetPolicy(RgbPolicy.Animate);
			SimSmbusBackend be = new SimSmbusBackend(trace2, isPiix4: false, SmbusDimmGen.Ddr5);
			FakeSmbusMutex fakeSmbusMutex = new FakeSmbusMutex(trace2);
			GuardedSmbus bus2 = new GuardedSmbus(be, fakeSmbusMutex, holdGate, clock, SmbusDimmGen.Ddr5);
			if (mode != "absent")
			{
				SimSmbusDevice simSmbusDevice = be.AddDevice(112);
				for (int num = 0; num < 16; num++)
				{
					simSmbusDevice.Regs[160 + num] = (byte)num;
				}
				if (mode == "mismatch")
				{
					simSmbusDevice.Regs[160] = 51;
				}
			}
			if (mode == "nack-mid")
			{
				be.FailAt[4] = TxResult.Nack;
			}
			if (mode == "timeout")
			{
				be.FailAt[1] = TxResult.Timeout;
			}
			if (mode == "slow")
			{
				be.OnXfer = (int _) =>
				{
					clock.Advance(100L);
				};
			}
			if (mode == "mutex")
			{
				fakeSmbusMutex.Script.Enqueue(SmbusMutexWait.Timeout);
			}
			if (mode == "budget")
			{
				for (byte b = 113; b <= 119; b++)
				{
					SimSmbusDevice simSmbusDevice2 = be.AddDevice(b);
					for (int num2 = 0; num2 < 16; num2++)
					{
						simSmbusDevice2.Regs[160 + num2] = (byte)num2;
					}
				}
			}
			string text = RgbRamIdentityDiagnostic.Run(bus2, Kingmax(), clock, () =>
			{
				if (mode == "budget" && be.CallCount >= 16)
				{
					clock.Advance(15000L);
				}
				return mode != "held" || be.CallCount < 2;
			});
			t.Check(mode + "/read-only-window", AllowedTraffic(be));
			t.Check(mode + "/bounded-released", be.CallCount <= 1600 && !fakeSmbusMutex.Held && fakeSmbusMutex.AcquireCalls - fakeSmbusMutex.ReleaseCalls <= 1);
			string text2;
			switch (mode)
			{
			case "signature":
				text2 = "70=ene-signature";
				break;
			case "mismatch":
				text2 = "70=A0:33";
				break;
			case "absent":
				text2 = "70=nak@A0";
				break;
			case "nack-mid":
				text2 = "70=nak@A3";
				break;
			case "timeout":
			case "mutex":
				text2 = "result=stopped";
				break;
			case "slow":
				text2 = "result=slow";
				break;
			case "budget":
				text2 = "result=budget";
				break;
			default:
				text2 = "result=held";
				break;
			}
			string value = text2;
			t.Check(mode + "/result", text.Contains(value), text);
			bool flag;
			switch (mode)
			{
			case "timeout":
			case "slow":
			case "mutex":
				flag = true;
				break;
			default:
				flag = false;
				break;
			}
			if (flag)
			{
				t.Check(mode + "/no-next-read", be.CallCount <= 1);
			}
		}
		Identity(t);
		PairTiming(t);
		ExactModels(t);
		ConfigInterpretation(t);
		Policy(t);
	}

	private static bool AllowedTraffic(SimSmbusBackend be)
	{
		return be.Log.All(((byte Addr, SmbusOp Op) x) =>
		{
			byte b;
			(b, _) = x;
			if (b >= 112 && b <= 119 && x.Addr != 116)
			{
				if (!x.Op.Write)
				{
					if (x.Op.Protocol == SmbusProtocol.ByteData)
					{
						b = x.Op.Command;
						if (b < 160 || b > 175)
						{
							return x.Op.Command == 129;
						}
						return true;
					}
					return false;
				}
				if (x.Addr != 119)
				{
					return EneDram.InDiagnosticReadSet(EneDram.PointerOf(in x.Op));
				}
				return false;
			}
			return false;
		});
	}

	private static void Identity(RgbTest t)
	{
		string[] array = new string[6] { "stable", "unknown", "unstable_name", "unstable_config", "micron_a", "micron_b" };
		foreach (string mode in array)
		{
			IdentityWorld identityWorld = new IdentityWorld();
			byte[] array2 = identityWorld.Add(113, mode);
			string text = identityWorld.Run();
			t.Check("identity/" + mode + "/guarded-data-read-only", AllowedTraffic(identityWorld.Backend) && identityWorld.Backend.Port == 2 && !identityWorld.Mutex.Held && identityWorld.Mutex.AcquireCalls == identityWorld.Mutex.ReleaseCalls && !identityWorld.Bus.HasPermit(113) && text.Contains("data_writes=0 promoted=false"), text);
			string text2 = mode;
			if ((text2 == "stable" || text2 == "unknown") ? true : false)
			{
				string cfg = Convert.ToHexString(array2.AsSpan(7168, 64));
				t.Check("identity/" + mode + "/full-repeated-evidence", identityWorld.Lines.Count == 4 && identityWorld.Lines.Any((string l) => l.Contains("name=" + ((mode == "stable") ? "AUDA0-E6K5-0101" : "NEW-FW-123"))) && identityWorld.Lines.Any((string l) => l.Contains("range=1C00-1C3F") && l.Contains("first=" + cfg + " second=" + cfg)) && Enumerable.Count(identityWorld.Lines, (string l) => l.Contains("micron_marker=false")) == 2 && identityWorld.Lines.All((string l) => l.Contains("consistent=true")) && identityWorld.Backend.CallCount == 390 && text.Contains("identity_pairs_completed=184"), text);
			}
			else if (mode.StartsWith("unstable", StringComparison.Ordinal))
			{
				t.Check("identity/" + mode + "/mismatch-not-hidden", text.Contains("result=unstable") && identityWorld.Lines.Last().Contains("consistent=false") && identityWorld.Lines.Last().Contains("second="));
			}
			else
			{
				t.Check("identity/" + mode + "/excluded-before-config", text.Contains("result=micron_excluded") && identityWorld.Lines.Last().Contains("micron_marker=true") && !identityWorld.Lines.Any((string l) => l.Contains("field=config")));
			}
			t.Check("identity/" + mode + "/journal-sized-lines", identityWorld.Lines.All((string l) => l.Length < 1024 && !l.Contains('\n')));
		}
		array = new string[5] { "fault", "mutex", "held", "budget", "slow" };
		foreach (string mode2 in array)
		{
			IdentityWorld w = new IdentityWorld();
			w.Add(112);
			if (mode2 == "fault")
			{
				w.Backend.FailAt[17] = TxResult.Timeout;
			}
			if (mode2 == "mutex")
			{
				w.Backend.OnXfer = (int n) =>
				{
					if (n == 16)
					{
						w.Mutex.Script.Enqueue(SmbusMutexWait.Timeout);
					}
				};
			}
			if (mode2 == "slow")
			{
				w.Backend.OnXfer = (int n) =>
				{
					if (n == 17)
					{
						w.Clock.Advance(100L);
					}
				};
			}
			string text2 = mode2;
			if ((text2 == "held" || text2 == "budget") ? true : false)
			{
				w.Allowed = () =>
				{
					if (w.Backend.CallCount < 20)
					{
						return true;
					}
					if (mode2 == "budget")
					{
						w.Clock.Advance(15000L);
					}
					return mode2 != "held";
				};
			}
			string text3 = w.Run();
			t.Check("identity-stop/" + mode2 + "/no-next-transaction", w.Backend.CallCount <= 20 && !w.Bus.HasPermit(112) && !w.Mutex.Held && AllowedTraffic(w.Backend) && w.Lines.Count == 1 && !text3.Contains("result=complete"), text3);
			t.Check("identity-stop/" + mode2 + "/partial-evidence-honest", w.Lines.Single().Contains("consistent=false") && w.Lines.Single().Contains("bytes_second=0") && text3.Contains("pointer_writes_requested=") && text3.Contains("identity_pairs_completed="));
		}
		IdentityWorld identityWorld2 = new IdentityWorld();
		identityWorld2.Add(119);
		string text4 = identityWorld2.Run();
		t.Check("identity/default-address-never-pointer-written", identityWorld2.Backend.Log.All(((byte Addr, SmbusOp Op) x) => !x.Op.Write) && text4.Contains("77=ene-signature") && identityWorld2.Lines.Single().Contains("default_address_identity_deferred"));
		IdentityWorld identityWorld3 = new IdentityWorld();
		byte[] array3 = new byte[6] { 112, 113, 114, 115, 117, 118 };
		foreach (byte address in array3)
		{
			identityWorld3.Add(address);
		}
		long nowMs = identityWorld3.Clock.NowMs;
		string text5 = identityWorld3.Run();
		t.Check("identity/address-pair-budget", text5.Contains("result=address_cap") && identityWorld3.Lines.Count == 16 && Enumerable.Count(identityWorld3.Backend.Log, ((byte Addr, SmbusOp Op) x) => x.Op.Write) == 736 && identityWorld3.Backend.Log.Where(((byte Addr, SmbusOp Op) x) => x.Op.Write).All(((byte Addr, SmbusOp Op) x) => x.Addr <= 115) && identityWorld3.Clock.NowMs - nowMs < 15000, text5);
	}

	private static void PairTiming(RgbTest t)
	{
		IdentityWorld paced = new IdentityWorld();
		paced.Add(113);
		long nowMs = paced.Clock.NowMs;
		paced.Backend.OnXfer = (int _) =>
		{
			paced.Clock.Advance(30L);
		};
		string text = paced.Run();
		t.Check("pair-timing/successful-controller-completes-repeated-identity", text.Contains("result=complete") && text.Contains("identity_pairs_completed=184") && text.Contains("pair_ms_max=60") && paced.Lines.Count == 4 && paced.Lines.All((string l) => l.Contains("consistent=true")), text);
		t.Check("pair-timing/short-mutex-scopes-same-bounded-traffic", paced.Backend.CallCount == 390 && paced.Mutex.AcquireCalls == 206 && paced.Mutex.AcquireCalls == paced.Mutex.ReleaseCalls && !paced.Mutex.Held && !paced.Bus.HasPermit(113) && AllowedTraffic(paced.Backend) && paced.Clock.NowMs - nowMs < 15000, text);
		IdentityWorld slow = new IdentityWorld();
		slow.Add(113);
		slow.Backend.OnXfer = (int n) =>
		{
			if ((uint)(n - 18) <= 1u)
			{
				slow.Clock.Advance(50L);
			}
		};
		string text2 = slow.Run();
		t.Check("pair-timing/single-slow-pair-stops-before-next-pointer", slow.Backend.CallCount == 19 && text2.Contains("result=slow") && text2.Contains("identity_pairs_completed=1") && text2.Contains("last_pair_reg=1000 last_pair_ms=100 last_pair_tx=Ok") && slow.Lines.Single().Contains("bytes_first=1 bytes_second=0") && !slow.Bus.HasPermit(113) && !slow.Mutex.Held, text2);
		string[] array = new string[3] { "held", "budget", "fault" };
		foreach (string mode in array)
		{
			IdentityWorld w = new IdentityWorld();
			w.Add(113);
			if (mode == "fault")
			{
				w.Backend.FailAt[20] = TxResult.Nack;
			}
			else
			{
				w.Allowed = () =>
				{
					if (w.Backend.CallCount < 19)
					{
						return true;
					}
					if (mode == "budget")
					{
						w.Clock.Advance(15000L);
					}
					return mode != "held";
				};
			}
			string text3 = w.Run();
			string text4 = ((mode == "fault") ? "io_Nack" : mode);
			t.Check("pair-timing/recheck-each-pair/" + mode, text3.Contains("result=" + text4) && w.Backend.CallCount == ((mode == "fault") ? 20 : 19) && text3.Contains("identity_pairs_completed=1") && !w.Bus.HasPermit(113) && !w.Mutex.Held && AllowedTraffic(w.Backend), text3);
		}
		IdentityWorld bounded = new IdentityWorld();
		bounded.Add(113);
		long nowMs2 = bounded.Clock.NowMs;
		bounded.Backend.OnXfer = (int _) =>
		{
			bounded.Clock.Advance(40L);
		};
		string text5 = bounded.Run();
		t.Check("pair-timing/slow-success-keeps-session-budget-and-partial-evidence", text5.Contains("result=budget") && bounded.Clock.NowMs - nowMs2 <= 15105 && bounded.Lines.Last().Contains("field=config") && bounded.Lines.Last().Contains("consistent=false") && bounded.Backend.CallCount < 390 && !bounded.Bus.HasPermit(113) && !bounded.Mutex.Held, text5);
	}

	private static void ExactModels(RgbTest t)
	{
		SmbiosInfo smbiosInfo = SimSmbios.Build("ASUSTeK", "PRIME", new SmbiosMemory("A2", "A-DATA", "AX5U5200C3816G-DCLAR", 34, 9));
		IdentityWorld identityWorld = new IdentityWorld();
		identityWorld.Add(113);
		t.Check("adata/exact-sku-identity-only", RgbRamIdentityDiagnostic.Classify(smbiosInfo) == "adata_lancer_ddr5" && identityWorld.Run(smbiosInfo).Contains("model=AX5U5200C3816G-DCLAR result=complete") && RgbRamClass.DiagnosticOnly("adata_lancer_ddr5") && !RgbRamClass.Supported("adata_lancer_ddr5") && RgbRamClass.Display("adata_lancer_ddr5") == "ADATA XPG");
		SmbiosMemory[] array = new SmbiosMemory[6]
		{
			new SmbiosMemory("A2", "ADATA", "AX5U5200C3816G-DCLA", 34, 9),
			new SmbiosMemory("A2", "ADATA", "AX5U5200C3816G-DCLARBK", 34, 9),
			new SmbiosMemory("A2", "ADATA", "AX5U5200C3816G-DCLAR", 26, 9),
			new SmbiosMemory("A2", "ADATA", "AX5U5200C3816G-DCLAR", 34, 13),
			new SmbiosMemory("A2", "Fake ADATA", "AX5U5200C3816G-DCLAR", 34, 9),
			new SmbiosMemory("A2", "KLEVV", "CRAS X", 26, 9)
		};
		foreach (SmbiosMemory smbiosMemory in array)
		{
			t.Check("exact-model/reject/" + smbiosMemory.Manufacturer + "/" + smbiosMemory.PartNumber + "/" + smbiosMemory.MemoryType + "/" + smbiosMemory.FormFactor, !RgbRamIdentityDiagnostic.Candidate(SimSmbios.Build("ASUS", "PRIME", smbiosMemory)));
		}
		t.Check("exact-model/mixed-families-rejected", !RgbRamIdentityDiagnostic.Candidate(Kingmax(smbiosInfo.Memory[0])));
		t.Check("exact-model/five-dimms-rejected", !RgbRamIdentityDiagnostic.Candidate(Kingmax(Enumerable.Repeat(Kingmax().Memory[0], 4).ToArray())));
	}

	private static void ConfigInterpretation(RgbTest t)
	{
		(string, string, int, int, bool)[] array = new (string, string, int, int, bool)[5]
		{
			("standard-gen2", "AUDA0-E6K5-0101", 8, 5, true),
			("gen1-0103-on-ddr5", "DIMM_LED-0103", 5, 5, false),
			("unknown-controller", "NEW-FW-123", 8, 5, false),
			("led-count-255", "AUDA0-E6K5-0101", 255, 5, false),
			("unnamed-channel", "AUDA0-E6K5-0101", 8, 0, false)
		};
		for (int i = 0; i < array.Length; i++)
		{
			(string, string, int, int, bool) tuple = array[i];
			string item = tuple.Item1;
			string item2 = tuple.Item2;
			int item3 = tuple.Item3;
			int item4 = tuple.Item4;
			bool item5 = tuple.Item5;
			IdentityWorld identityWorld = new IdentityWorld();
			byte[] array2 = identityWorld.Add(113);
			Array.Clear(array2, 4096, 16);
			Encoding.ASCII.GetBytes(item2).CopyTo(array2, 4096);
			Array.Clear(array2, 7168, 64);
			array2[7170] = (byte)item3;
			array2[7171] = (byte)item3;
			array2[7187] = (byte)item4;
			string text = identityWorld.Run();
			t.Check("interpret-config/" + item + "-exact-evidence-only", text.Contains("support=diagnostic_only modules=1") && identityWorld.Lines.Single((string l) => l.Contains("field=config")).Contains("standard_ddr5_config_valid=" + (item5 ? "true" : "false")) && identityWorld.Lines.Single((string l) => l.Contains("field=config")).Contains("reported_leds=" + item3) && identityWorld.Lines.Single((string l) => l.Contains("field=config")).Contains("control_supported=false") && !identityWorld.Bus.HasPermit(113) && AllowedTraffic(identityWorld.Backend) && identityWorld.Backend.CallCount == 390);
		}
	}

	private static void Policy(RgbTest t)
	{
		IdentityWorld identityWorld = new IdentityWorld();
		identityWorld.Add(112);
		identityWorld.Bus.Probe.ReadByteData(112, 160, out var value);
		identityWorld.Bus.Probe.ReadByteData(112, 161, out value);
		SmbusDeviceHandle smbusDeviceHandle = identityWorld.Bus.Bind(112, EneIdentityPolicy.Diagnostic, new RgbDeviceCaps(RgbClass.SmbusRam, RgbHwModes.None, 0, HwSpeed: false, HwBrightness: false, PreferHwForFree: false, ReadOnly: true), "diagnostic-policy");
		ushort[] array = new ushort[4] { 4111, 4138, 4149, 7231 };
		for (int i = 0; i < array.Length; i++)
		{
			ushort r = array[i];
			t.Check("policy/identity-boundary/" + r.ToString("X4"), smbusDeviceHandle.Execute(EneDram.ReadRegs(r), new byte[1]) == TxResult.Ok);
		}
		int callCount = identityWorld.Backend.CallCount;
		array = new ushort[10] { 4112, 4139, 4150, 7232, 32800, 32768, 33024, 33016, 33017, 32928 };
		for (int i = 0; i < array.Length; i++)
		{
			ushort r2 = array[i];
			t.Check("policy/refuse-foreign-or-control/" + r2.ToString("X4"), smbusDeviceHandle.Execute(EneDram.ReadRegs(r2), new byte[1]) == TxResult.NotPermitted && identityWorld.Backend.CallCount == callCount);
		}
		t.Check("policy/refuse-data-write-and-unpaired-pointer", smbusDeviceHandle.Execute(new SmbusBatch(EneDram.Pointer(4096), SmbusOp.WriteByteData(1, 170))) == TxResult.NotPermitted && smbusDeviceHandle.Execute(new SmbusBatch(EneDram.Pointer(4096))) == TxResult.NotPermitted && !smbusDeviceHandle.Promoted && identityWorld.Backend.CallCount == callCount);
	}
}
