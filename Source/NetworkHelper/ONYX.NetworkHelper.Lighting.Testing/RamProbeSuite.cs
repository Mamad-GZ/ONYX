using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using ONYX.NetworkHelper.Lighting.Host;
using ONYX.NetworkHelper.Lighting.Transports;
using ONYX.Rgb;
using ONYX.Rgb.Testing;

namespace ONYX.NetworkHelper.Lighting.Testing;

public sealed class RamProbeSuite : IRgbSelftestSuite
{
	public string Name => "ramprobe";

	public int Order => 24;

	public RgbHostKind Host => RgbHostKind.Helper;

	public void Run(RgbTest t)
	{
		HardDeny(t);
		Planner(t);
		Backend(t);
		Runner(t);
	}

	private static SmbiosMemory D5(string mfr = "V-Color", string part = "TMXFCL2480838KS-DK", int ff = 9)
	{
		return new SmbiosMemory("DIMM_A2", mfr, part, 34, ff);
	}

	private static SmbiosMemory D4(string mfr = "G Skill Intl", string part = "F4-3600C16-8GTZR")
	{
		return new SmbiosMemory("DIMM_A2", mfr, part, 26, 9);
	}

	private static SmbiosInfo Info(string board, params SmbiosMemory[] m)
	{
		return new SmbiosInfo(board, "X", m);
	}

	private static SmbusProbePlan Owner()
	{
		return RgbRamProbePlanner.Plan(Info("ASUSTeK COMPUTER INC.", D5(), D5()));
	}

	private static string Addrs(SmbusProbePlan p)
	{
		return string.Join(",", p.Targets.Select((SmbusProbeTarget x) => x.Addr.ToString("X2")));
	}

	private static byte[]? Image(SimPawnIoDevice sim, string name)
	{
		if (!(name == "SmbusI801.bin"))
		{
			if (!(name == "SmbusPIIX4.bin"))
			{
				return null;
			}
			return sim.Piix4Image;
		}
		return sim.I801Image;
	}

	private static Dictionary<string, string> Pins(SimPawnIoDevice sim)
	{
		return new Dictionary<string, string>
		{
			["SmbusI801.bin"] = Convert.ToHexString(SHA256.HashData(sim.I801Image)).ToLowerInvariant(),
			["SmbusPIIX4.bin"] = Convert.ToHexString(SHA256.HashData(sim.Piix4Image)).ToLowerInvariant()
		};
	}

	private static (SimPawnIoDevice Sim, PawnIoSmbusBackend Be) Probe(SmbusProbePlan plan)
	{
		SimPawnIoDevice sim = new SimPawnIoDevice
		{
			ProbeRules = true
		};
		PawnIoSmbusBackend item = PawnIoSmbusBackend.CreateReadOnlyProbe(sim, (string n) => Image(sim, n), plan, Pins(sim));
		return (Sim: sim, Be: item);
	}

	private static void HardDeny(RgbTest t)
	{
		byte[] source = new byte[22]
		{
			0, 7, 8, 16, 23, 28, 31, 48, 55, 64,
			71, 72, 79, 80, 87, 96, 103, 120, 126, 127,
			128, 255
		};
		t.Check("hard/denied-set", source.All(SmbusProbeHardDeny.Denies), string.Join(",", from a in source
			where !SmbusProbeHardDeny.Denies(a)
			select a.ToString("X2")));
		byte[] source2 = new byte[9] { 24, 27, 57, 61, 88, 95, 104, 112, 119 };
		t.Check("hard/open-set", source2.All((byte a) => !SmbusProbeHardDeny.Denies(a)));
		List<byte> list = (from a in Enumerable.Range(0, 128)
			select (byte)a into a
			where Invariant1.IsCoreDenied(a) && (a < 24 || a > 27) && !SmbusProbeHardDeny.Denies(a)
			select a).ToList();
		t.Check("hard/covers-invariant1-except-corsair-window", list.Count == 0, string.Join(",", list.Select((byte a) => a.ToString("X2"))));
	}

	private static void Planner(RgbTest t)
	{
		SmbusProbePlan smbusProbePlan = Owner();
		t.Eq("plan/owner-ddr5-addresses", "18,19,1A,1B,70,71,72,73,74,75,76,77", Addrs(smbusProbePlan));
		t.Check("plan/owner-ddr5-flag-no-notes", smbusProbePlan.Ddr5 && smbusProbePlan.Notes.Count == 0);
		SmbusProbePlan smbusProbePlan2 = RgbRamProbePlanner.Plan(Info("ASUSTeK", D5("V-Color", "TMXFCL2480838KS-DK", 13), D5("V-Color", "TMXFCL2480838KS-DK", 13)));
		t.Check("plan/ddr5-sodimm-no-corsair-window", Addrs(smbusProbePlan2) == "70,71,72,73,74,75,76,77" && smbusProbePlan2.Notes.Any((string n) => n.Contains("corsair-ddr5 window skipped", StringComparison.Ordinal)), Addrs(smbusProbePlan2));
		SmbusProbePlan smbusProbePlan3 = RgbRamProbePlanner.Plan(Info("Gigabyte Technology Co., Ltd.", D4(), D4()));
		t.Eq("plan/ddr4-gigabyte", "58,59,5A,5B,5C,5D,5E,5F,70,71,72,73,75,76,77,39,3A,3B,3C,3D", Addrs(smbusProbePlan3));
		t.Check("plan/ddr4-not-ddr5", !smbusProbePlan3.Ddr5);
		SmbusProbePlan smbusProbePlan4 = RgbRamProbePlanner.Plan(Info("Micro-Star International Co., Ltd.", D4("Patriot", "PVS416G320C6K"), D4()));
		t.Check("plan/patriot-no-77", !smbusProbePlan4.Targets.Any((SmbusProbeTarget x) => x.Addr == 119) && smbusProbePlan4.Targets.Any((SmbusProbeTarget x) => x.Addr == 118) && smbusProbePlan4.Notes.Any((string n) => n.Contains("Patriot", StringComparison.Ordinal)), Addrs(smbusProbePlan4));
		SmbusProbePlan smbusProbePlan5 = RgbRamProbePlanner.Plan(Info("ASUSTeK", D4("", "PVSR416G360C0K")));
		t.Check("plan/patriot-by-part-number", !smbusProbePlan5.Targets.Any((SmbusProbeTarget x) => x.Addr == 119), Addrs(smbusProbePlan5));
		SmbiosMemory[] array = new SmbiosMemory[3]
		{
			D4("8502", "Unknown"),
			D4("0x0502", "Unknown"),
			D4("Unknown", " PVSR416G360C0K ")
		};
		foreach (SmbiosMemory smbiosMemory in array)
		{
			SmbusProbePlan smbusProbePlan6 = RgbRamProbePlanner.Plan(Info("ASUSTeK", smbiosMemory));
			t.Check("audit/patriot-evidence-shared/" + smbiosMemory.Manufacturer, !smbusProbePlan6.Targets.Any((SmbusProbeTarget x) => x.Addr == 119) && smbusProbePlan6.Targets.Any((SmbusProbeTarget x) => x.Addr == 118));
		}
		SmbusProbePlan smbusProbePlan7 = RgbRamProbePlanner.Plan(Info("ASUSTeK", D4(), D5()));
		t.Check("plan/mixed-only-ene", Addrs(smbusProbePlan7) == "70,71,72,73,74,75,76,77" && !smbusProbePlan7.Ddr5, Addrs(smbusProbePlan7));
		SmbusProbePlan smbusProbePlan8 = RgbRamProbePlanner.Plan(Info("ASUSTeK"));
		t.Check("plan/empty-smbios-only-ene", Addrs(smbusProbePlan8) == "70,71,72,73,74,75,76,77" && !smbusProbePlan8.Ddr5, Addrs(smbusProbePlan8));
		SmbusProbePlan[] source = new SmbusProbePlan[7] { smbusProbePlan, smbusProbePlan2, smbusProbePlan3, smbusProbePlan4, smbusProbePlan5, smbusProbePlan7, smbusProbePlan8 };
		t.Check("plan/never-hard-denied", source.All((SmbusProbePlan p) => p.Targets.All((SmbusProbeTarget x) => !SmbusProbeHardDeny.Denies(x.Addr))));
		t.Check("plan/18-1f-only-on-ddr5", source.All((SmbusProbePlan p) => p.Ddr5 || p.Targets.All((SmbusProbeTarget x) =>
		{
			byte addr = x.Addr;
			return addr < 24 || addr > 31;
		})));
		t.Check("plan/corsair-regs-only-43-44", source.All((SmbusProbePlan p) => p.Targets.Where((SmbusProbeTarget x) => x.Window.StartsWith("corsair", StringComparison.Ordinal)).All((SmbusProbeTarget x) => p.Allows(x.Addr, 67) && p.Allows(x.Addr, 68) && !p.Allows(x.Addr, 64) && !p.Allows(x.Addr, 66) && !p.Allows(x.Addr, 48))));
		t.Check("plan/ene-regs-only-90-af", source.All((SmbusProbePlan p) => p.Targets.Where((SmbusProbeTarget x) => x.Window == "ene").All((SmbusProbeTarget x) => Enumerable.Range(0, 256).All((int r) => p.Allows(x.Addr, (byte)r) == (r >= 144 && r <= 175)))));
		t.Check("plan/ctor-refuses-60", Throws(() =>
		{
			new SmbusProbePlan(ddr5: true, new SmbusProbeTarget[1]
			{
				new SmbusProbeTarget(96, "x", 0, Array.Empty<byte>())
			}, Array.Empty<string>());
		}));
		t.Check("plan/ctor-refuses-7e", Throws(() =>
		{
			new SmbusProbePlan(ddr5: true, new SmbusProbeTarget[1]
			{
				new SmbusProbeTarget(126, "x", 0, Array.Empty<byte>())
			}, Array.Empty<string>());
		}));
		t.Check("plan/ctor-refuses-18-without-ddr5", Throws(() =>
		{
			new SmbusProbePlan(ddr5: false, new SmbusProbeTarget[1]
			{
				new SmbusProbeTarget(24, "x", 67, Array.Empty<byte>())
			}, Array.Empty<string>());
		}));
		t.Check("plan/ctor-refuses-duplicate", Throws(() =>
		{
			new SmbusProbePlan(ddr5: true, new SmbusProbeTarget[2]
			{
				new SmbusProbeTarget(112, "ene", 160, Array.Empty<byte>()),
				new SmbusProbeTarget(112, "ene", 161, Array.Empty<byte>())
			}, Array.Empty<string>());
		}));
	}

	private static bool Throws(Action a)
	{
		try
		{
			a();
			return false;
		}
		catch (ArgumentException)
		{
			return true;
		}
	}

	private static void Backend(RgbTest t)
	{
		(SimPawnIoDevice, PawnIoSmbusBackend) tuple = Probe(Owner());
		SimPawnIoDevice item = tuple.Item1;
		PawnIoSmbusBackend be = tuple.Item2;
		SimPawnSmbusDevice simPawnSmbusDevice = item.AddDevice(112);
		simPawnSmbusDevice.Regs[160] = 0;
		SimPawnSmbusDevice simPawnSmbusDevice2 = item.AddDevice(24);
		simPawnSmbusDevice2.Regs[67] = 27;
		t.Check("backend/probe-opens", be.Open().Status == SmbusOpenStatus.Ok && be.IsReadOnlyProbe);
		int execCount = item.ExecCount;
		byte[] one = new byte[1];
		TxResult[] array = new TxResult[4]
		{
			be.Xfer(112, SmbusOp.WriteByteData(160, 1), one, out var readLen),
			be.Xfer(24, SmbusOp.WriteByteData(67, 1), one, out readLen),
			be.Xfer(24, SmbusOp.WriteWordData(33, 257), one, out readLen),
			be.Xfer(112, SmbusOp.WriteBlockData(160, new byte[2] { 1, 2 }), one, out readLen)
		};
		t.Check("backend/write-denied-zero-calls", array.All((TxResult r) => r == TxResult.Denied) && item.ExecCount == execCount && simPawnSmbusDevice.Writes.Count == 0 && simPawnSmbusDevice2.Writes.Count == 0, string.Join(",", array));
		byte[] array2 = new byte[2];
		t.Check("backend/word-read-denied", be.Xfer(112, SmbusOp.ReadWordData(160), array2, out readLen) == TxResult.Denied && item.ExecCount == execCount);
		TxResult[] array3 = new TxResult[3]
		{
			be.Xfer(24, SmbusOp.ReadByteData(64), one, out readLen),
			be.Xfer(24, SmbusOp.ReadByteData(66), one, out readLen),
			be.Xfer(112, SmbusOp.ReadByteData(0), one, out readLen)
		};
		t.Check("backend/reg-outside-plan-denied", array3.All((TxResult r) => r == TxResult.Denied) && item.ExecCount == execCount, string.Join(",", array3));
		List<TxResult> list = new byte[9] { 28, 57, 80, 88, 96, 72, 54, 126, 16 }.Select((byte a) => be.Xfer(a, SmbusOp.ReadByteData(67), one, out var _)).ToList();
		t.Check("backend/addr-outside-plan-denied", list.All((TxResult r) => r == TxResult.Denied) && item.ExecCount == execCount, string.Join(",", list));
		TxResult txResult = be.Xfer(112, SmbusOp.ReadByteData(160), one, out var readLen2);
		TxResult txResult2 = be.Xfer(24, SmbusOp.ReadByteData(67), one, out var readLen3);
		byte b = one[0];
		TxResult txResult3 = be.Xfer(25, SmbusOp.ReadByteData(67), one, out readLen);
		t.Check("backend/plan-read-reaches-device", txResult == TxResult.Ok && readLen2 == 1 && txResult2 == TxResult.Ok && readLen3 == 1 && b == 27 && txResult3 == TxResult.Nack && simPawnSmbusDevice.Reads == 1 && simPawnSmbusDevice2.Reads == 1, txResult.ToString() + " " + txResult2.ToString() + " " + txResult3);
		t.Eq("backend/sim-denied-never-reached", 0, item.DeniedReached);
		SimPawnIoDevice nsim = new SimPawnIoDevice
		{
			Gen = SmbusDimmGen.Unknown
		};
		nsim.AddDevice(112).Regs[160] = 0;
		nsim.AddDevice(24).Regs[67] = 27;
		PawnIoSmbusBackend pawnIoSmbusBackend = new PawnIoSmbusBackend(nsim, (string n) => Image(nsim, n), Pins(nsim), SmbusDimmGen.Unknown);
		pawnIoSmbusBackend.Open();
		int execCount2 = nsim.ExecCount;
		t.Check("backend/positive-control-normal-denies", !pawnIoSmbusBackend.IsReadOnlyProbe && pawnIoSmbusBackend.Xfer(112, SmbusOp.ReadByteData(160), one, out readLen) == TxResult.Denied && pawnIoSmbusBackend.Xfer(24, SmbusOp.ReadByteData(67), one, out readLen) == TxResult.Denied && nsim.ExecCount == execCount2);
		var (simPawnIoDevice, pawnIoSmbusBackend2) = Probe(RgbRamProbePlanner.Plan(Info("ASUSTeK", D4(), D4())));
		simPawnIoDevice.AddDevice(88).Regs[67] = 27;
		simPawnIoDevice.AddDevice(24).Regs[67] = 27;
		pawnIoSmbusBackend2.Open();
		TxResult txResult4 = pawnIoSmbusBackend2.Xfer(88, SmbusOp.ReadByteData(67), one, out readLen);
		TxResult txResult5 = pawnIoSmbusBackend2.Xfer(24, SmbusOp.ReadByteData(67), one, out readLen);
		t.Check("backend/ddr4-plan-58-yes-18-no", txResult4 == TxResult.Ok && txResult5 == TxResult.Denied, txResult4.ToString() + " " + txResult5);
	}

	private static void Runner(RgbTest t)
	{
		var (simPawnIoDevice, pawnIoSmbusBackend) = Probe(Owner());
		pawnIoSmbusBackend.Open();
		FakeSmbusMutex fakeSmbusMutex = new FakeSmbusMutex(new RgbTrace());
		List<int> list = new List<int>();
		List<string> list2 = RgbRamProbeRunner.Run(pawnIoSmbusBackend, fakeSmbusMutex, Owner(), list.Add, out var transactions);
		t.Check("runner/owner-nothing-present", list2.Count == 12 && list2.All((string l) => l.EndsWith(" absent", StringComparison.Ordinal)) && transactions == 12, string.Join(" | ", list2));
		t.Check("runner/one-tx-per-mutex-hold", fakeSmbusMutex.AcquireCalls == 12 && fakeSmbusMutex.ReleaseCalls == 12 && !fakeSmbusMutex.Held);
		t.Check("runner/10ms-between-addresses", list.Count == 11 && list.All((int s) => s == 10));
		t.Eq("runner/owner-sim-denied-never-reached", 0, simPawnIoDevice.DeniedReached);
		(SimPawnIoDevice Sim, PawnIoSmbusBackend Be) tuple2 = Probe(Owner());
		SimPawnIoDevice item = tuple2.Sim;
		PawnIoSmbusBackend item2 = tuple2.Be;
		SimPawnSmbusDevice simPawnSmbusDevice = item.AddDevice(113);
		for (int num = 0; num < 16; num++)
		{
			simPawnSmbusDevice.Regs[160 + num] = (byte)num;
		}
		for (int num2 = 0; num2 < 16; num2++)
		{
			simPawnSmbusDevice.Regs[144 + num2] = 85;
		}
		SimPawnSmbusDevice simPawnSmbusDevice2 = item.AddDevice(114);
		for (int num3 = 0; num3 < 16; num3++)
		{
			simPawnSmbusDevice2.Regs[144 + num3] = (byte)(16 + num3);
		}
		simPawnSmbusDevice2.Regs[160] = 32;
		SimPawnSmbusDevice simPawnSmbusDevice3 = item.AddDevice(25);
		simPawnSmbusDevice3.Regs[67] = 27;
		simPawnSmbusDevice3.Regs[68] = 4;
		SimPawnSmbusDevice simPawnSmbusDevice4 = item.AddDevice(26);
		simPawnSmbusDevice4.Regs[67] = 127;
		item2.Open();
		FakeSmbusMutex mutex = new FakeSmbusMutex(new RgbTrace());
		List<string> source = RgbRamProbeRunner.Run(item2, mutex, Owner(), (int _) =>
		{
		}, out var transactions2);
		string text = source.Single((string l) => l.StartsWith("ene 0x71 ", StringComparison.Ordinal));
		t.Check("runner/ene-std-at-71", text.EndsWith("verdict=ene-std", StringComparison.Ordinal) && simPawnSmbusDevice.Reads == 32 && text.Contains("A0-AF=00 01 02 03 04 05 06 07 08 09 0A 0B 0C 0D 0E 0F", StringComparison.Ordinal), text);
		string text2 = source.Single((string l) => l.StartsWith("ene 0x72 ", StringComparison.Ordinal));
		t.Check("runner/ene-xtreem-at-72", text2.EndsWith("verdict=ene-xtreem", StringComparison.Ordinal) && simPawnSmbusDevice2.Reads == 32, text2);
		t.Eq("runner/corsair-at-19", "corsair-ddr5 0x19 43=1B 44=04 verdict=corsair-signature", source.Single((string l) => l.StartsWith("corsair-ddr5 0x19", StringComparison.Ordinal)));
		t.Eq("runner/other-at-1a", "corsair-ddr5 0x1A 43=7F 44=00 verdict=other", source.Single((string l) => l.StartsWith("corsair-ddr5 0x1A", StringComparison.Ordinal)));
		t.Check("runner/tx-count", transactions2 == 76 && simPawnSmbusDevice3.Reads == 2 && simPawnSmbusDevice4.Reads == 2, transactions2.ToString());
		t.Check("runner/zero-writes", simPawnSmbusDevice.Writes.Count + simPawnSmbusDevice2.Writes.Count + simPawnSmbusDevice3.Writes.Count + simPawnSmbusDevice4.Writes.Count == 0 && item.DeniedReached == 0);
		PawnIoSmbusBackend item3 = Probe(Owner()).Be;
		item3.Open();
		FakeSmbusMutex fakeSmbusMutex2 = new FakeSmbusMutex(new RgbTrace());
		fakeSmbusMutex2.Script.Enqueue(SmbusMutexWait.Timeout);
		List<string> list3 = RgbRamProbeRunner.Run(item3, fakeSmbusMutex2, Owner(), (int _) =>
		{
		}, out var transactions3);
		t.Check("runner/mutex-timeout-no-tx", list3[0] == "corsair-ddr5 0x18 busy (smbus mutex timeout)" && transactions3 == 11 && fakeSmbusMutex2.ReleaseCalls == 11, list3[0] + " tx=" + transactions3);
	}
}
