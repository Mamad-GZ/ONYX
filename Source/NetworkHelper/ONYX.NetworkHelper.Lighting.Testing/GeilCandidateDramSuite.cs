using System;
using System.Collections.Generic;
using System.Linq;
using ONYX.NetworkHelper.Lighting.Drivers;
using ONYX.Rgb;
using ONYX.Rgb.Testing;

namespace ONYX.NetworkHelper.Lighting.Testing;

public sealed class GeilCandidateDramSuite : IRgbSelftestSuite
{
	private sealed class World
	{
		internal readonly OcpcPacingClock Clock = new OcpcPacingClock();

		internal readonly HoldGate Hold = new HoldGate();

		internal readonly EneDramFamily Family = new EneDramFamily();

		internal readonly OcpcRemapSim Fixture;

		internal readonly SmbiosInfo Smbios;

		internal readonly List<long> Durations = new List<long>();

		internal SimSmbusBackend Backend;

		internal FakeSmbusMutex Mutex;

		internal GuardedSmbus Bus;

		internal Func<bool>? Allowed;

		internal World(SmbiosInfo? smbios = null, byte[]? slots = null)
		{
			Smbios = smbios ?? Field();
			RgbTrace trace = new RgbTrace();
			Backend = new SimSmbusBackend(trace, isPiix4: false, SmbusDimmGen.Ddr5);
			Mutex = new FakeSmbusMutex(trace);
			Hold.SetPolicy(RgbPolicy.Animate);
			Bus = new GuardedSmbus(Backend, Mutex, Hold, Clock, SmbusDimmGen.Ddr5);
			Fixture = new OcpcRemapSim(Backend, unknownFirmware: false, slots ?? new byte[2] { 1, 3 });
			OcpcRemapSim.Module[] modules = Fixture.Modules;
			foreach (OcpcRemapSim.Module module in modules)
			{
				Fixture.Firmware(module.SlotId, "AUDA0-E6K5-0101");
				module.Memory[7170] = 8;
				module.Memory[7171] = 8;
				Fixture.PlaceAt(module.SlotId, (byte)(112 + module.SlotId));
			}
		}

		internal void PairDelay(int ms)
		{
			Backend.OnXfer = (int _) =>
			{
				List<(byte Addr, SmbusOp Op)> log = Backend.Log;
				(byte, SmbusOp) tuple = log[log.Count - 1];
				if (EneDram.IsDataRead(in tuple.Item2))
				{
					Clock.Advance(ms);
				}
			};
		}

		internal IReadOnlyList<IRgbDevice> Pass()
		{
			long nowMs = Clock.NowMs;
			IReadOnlyList<IRgbDevice> result = Family.Detect(Bus, new RgbPlatformFacts(Smbios), new RgbDriverContext
			{
				Clock = Clock,
				Hold = Hold,
				Host = RgbHostKind.Helper,
				RamDetectionAllowed = Allowed
			});
			Durations.Add(Clock.NowMs - nowMs);
			return result;
		}

		internal void Reopen()
		{
			Family.BeginBusSession();
			RgbTrace trace = new RgbTrace();
			Backend = new SimSmbusBackend(trace, isPiix4: false, SmbusDimmGen.Ddr5);
			Mutex = new FakeSmbusMutex(trace);
			Bus = new GuardedSmbus(Backend, Mutex, Hold, Clock, SmbusDimmGen.Ddr5);
			Fixture.Attach(Backend);
		}
	}

	public string Name => "geil-candidate";

	public int Order => 77;

	public RgbHostKind Host => RgbHostKind.Helper;

	internal static SmbiosInfo Field(string vendor = "Golden Empire", string part = "CL40-40-40 D5-4800", int type = 34, int form = 9, int count = 2, string board = "PRIME H610M-A WIFI", string boardVendor = "ASUSTeK COMPUTER INC.")
	{
		return SimSmbios.Build(boardVendor, board, (from i in Enumerable.Range(0, count)
			select new SmbiosMemory("Controller" + i + "-DIMM0", vendor, part, type, form)).ToArray());
	}

	public void Run(RgbTest t)
	{
		Gates(t);
		int[] array = new int[3] { 0, 79, 90 };
		foreach (int pairMs in array)
		{
			TwoModules(t, pairMs);
		}
		RejectIdentity(t);
		Boundaries(t);
		FinalAdmission(t);
		SessionBudget(t);
	}

	private static void Gates(RgbTest t)
	{
		string[] array = new string[3] { "GeIL", "Golden Empire", " golden empire " };
		foreach (string text in array)
		{
			t.Check("gate/exact-alias-" + (text.StartsWith(" ") ? "trimmed-" : "") + DramIdentity.Normalize(text), EneCandidateDramModels.TryPopulation(Field(text), out EneCandidateDramModels.Model model) && model.Class == "geil_candidate_ddr5" && new EneDramFamily().PreGate(new RgbPlatformFacts(Field(text)), out string _));
		}
		SmbiosInfo[] array2 = new SmbiosInfo[12]
		{
			Field("Golden Empire", "CL40-40-40 D5-4800", 34, 9, 1),
			Field("Golden Empire", "CL40-40-40 D5-4800", 34, 9, 3),
			Field("Golden Empire", "CL40-40-40 D5-4800", 26),
			Field("Golden Empire", "CL40-40-40 D5-4800", 34, 13),
			Field("Golden Empire", "CL38-48-48 D5-6000"),
			Field("Golden Empire", "CL40-40-40 D5-4800X"),
			Field("Golden Empire Other"),
			Field("Unknown"),
			Field("Golden Empire", "CL40-40-40 D5-4800", 34, 9, 2, "PRIME H610M-A WIFI D4"),
			Field("Golden Empire", "CL40-40-40 D5-4800", 34, 9, 2, "PRIME H610M-A WIFI", "ASUS"),
			Field("Golden Empire", "CL40-40-40 D5-4800", 34, 9, 2, "PRIME H610M-A WIFI", "Gigabyte"),
			SimSmbios.Build("ASUSTeK COMPUTER INC.", "PRIME H610M-A WIFI", Field().Memory[0], new SmbiosMemory("B2", "Corsair", "CMH16GX5M2B6000C36", 34, 9))
		};
		EneCandidateDramModels.Model model2;
		for (int j = 0; j < array2.Length; j++)
		{
			World world = new World(array2[j]);
			t.Check("gate/excluded-cohort-zero-io-" + j, world.Pass().Count == 0 && world.Backend.CallCount == 0 && !EneCandidateDramModels.TryPopulation(array2[j], out model2));
		}
		SmbiosInfo smbios = Field("Golden Empire", " cl40-40-40 d5-4800 ", 34, 9, 2, " prime h610m-a wifi ");
		t.Check("gate/part-and-board-exact-after-trim-ignorecase", EneCandidateDramModels.TryPopulation(smbios, out model2));
	}

	private static void TwoModules(RgbTest t, int pairMs)
	{
		World world = new World();
		world.PairDelay(pairMs);
		IReadOnlyList<IRgbDevice> readOnlyList = world.Pass();
		string lastAbort = world.Family.LastAbort;
		t.Check("two/" + pairMs + "/first-stage-one-independent-controller", readOnlyList.Count == 1 && readOnlyList[0].Id == "ram:e71" && lastAbort == "candidate_stage_pending" && world.Fixture.ColourWrites == 0 && world.Durations.Single() < 30000);
		IReadOnlyList<IRgbDevice> second = world.Pass();
		IRgbDevice[] all = readOnlyList.Concat(second).ToArray();
		t.Check("two/" + pairMs + "/both-identities-complete", all.Length == 2 && all.Select((IRgbDevice d) => d.Id).SequenceEqual(new string[2] { "ram:e71", "ram:e73" }) && all.All((IRgbDevice d) => d.Zones.Single().LedCount == 8 && d.FieldLine.Contains("controller_identity=verified")) && world.Family.LastAbort == null && world.Durations.All((long ms) => ms < 30000) && world.Durations.Sum() < 60000);
		int callCount = world.Backend.CallCount;
		long nowMs = world.Clock.NowMs;
		for (int num = 0; num < 100; num++)
		{
			world.Pass();
		}
		t.Check("two/" + pairMs + "/healthy-rescan-zero-io-and-no-budget", world.Backend.CallCount == callCount && world.Clock.NowMs == nowMs);
		world.Backend.OnXfer = null;
		t.Check("two/" + pairMs + "/independent-colours-and-off", Colours(world, all));
		t.Check("two/" + pairMs + "/no-extra-address-save-or-remap", Safe(world));
		world.Reopen();
		world.PairDelay(pairMs);
		IRgbDevice[] array = world.Pass().Concat(world.Pass()).ToArray();
		t.Check("two/" + pairMs + "/actual-new-bus-revalidates-both", array.Length == 2 && world.Family.LastAbort == null && array.All((IRgbDevice d) => !all.Contains(d)) && world.Backend.Log.Any(((byte Addr, SmbusOp Op) x) => EneDram.IsDataRead(in x.Op)) && Safe(world));
	}

	private static void RejectIdentity(RgbTest t)
	{
		string[] array = new string[11]
		{
			"unknown-firmware", "ddr4-firmware", "micron-a", "micron-b", "count-zero", "count-eleven", "zone-sum", "unnamed-channel", "team-channel19", "team-count1-zone10",
			"unstable-config"
		};
		foreach (string text in array)
		{
			World w = new World();
			OcpcRemapSim.Module[] modules = w.Fixture.Modules;
			foreach (OcpcRemapSim.Module module in modules)
			{
				if (text == "unknown-firmware")
				{
					w.Fixture.Firmware(module.SlotId, "UNKNOWN-GEIL-FW");
				}
				if (text == "ddr4-firmware")
				{
					w.Fixture.Firmware(module.SlotId, "DIMM_LED-0102");
				}
				if (text == "micron-a")
				{
					EneDram.Micron.CopyTo(module.Memory, 4133);
				}
				if (text == "micron-b")
				{
					EneDram.Micron.CopyTo(module.Memory, 4144);
				}
				if (text == "count-zero")
				{
					module.Memory[7170] = 0;
				}
				if (text == "count-eleven")
				{
					module.Memory[7170] = 11;
				}
				if (text == "zone-sum")
				{
					module.Memory[7171] = 7;
				}
				if (text == "unnamed-channel")
				{
					module.Memory[7187] = 0;
				}
				if (text == "team-channel19")
				{
					module.Memory[7187] = 25;
				}
				if (text == "team-count1-zone10")
				{
					module.Memory[7170] = 1;
					module.Memory[7171] = 10;
					module.Memory[7187] = 25;
				}
			}
			if (text == "unstable-config")
			{
				w.Backend.OnXfer = (int _) =>
				{
					List<(byte Addr, SmbusOp Op)> log = w.Backend.Log;
					(byte Addr, SmbusOp Op) last = log[log.Count - 1];
					if (EneDram.IsDataRead(in last.Op))
					{
						OcpcRemapSim.Module module2 = w.Fixture.Modules.Single((OcpcRemapSim.Module x) => x.Address == last.Addr);
						if (module2.Pointer == 7168)
						{
							module2.Memory[module2.Pointer] ^= 1;
						}
					}
				};
			}
			IReadOnlyList<IRgbDevice> readOnlyList = w.Pass();
			t.Check("reject/" + text, readOnlyList.Count == 0 && w.Family.LastAbort != "candidate_stage_pending" && w.Fixture.ColourWrites == 0 && !w.Bus.HasPermit(113) && !w.Bus.HasPermit(115) && Safe(w));
			t.Check("reject/" + text + "/one-attempt-per-pass", !w.Backend.Log.Any(((byte Addr, SmbusOp Op) x) => x.Addr == 115 && x.Op.Write));
		}
	}

	private static void Boundaries(RgbTest t)
	{
		string[] array = new string[5] { "none", "default77", "three", "bad-signature", "one" };
		foreach (string text in array)
		{
			World world = new World(null, (!(text == "three")) ? new byte[2] { 1, 3 } : new byte[3] { 0, 1, 3 });
			if ((text == "none" || text == "default77") ? true : false)
			{
				world.Fixture.PlaceAt(1, 119);
				world.Fixture.PlaceAt(3, 119);
			}
			if (text == "none")
			{
				world.Backend.Devices.Clear();
			}
			if (text == "one")
			{
				world.Backend.Devices.Remove(115);
			}
			if (text == "bad-signature")
			{
				foreach (SimSmbusDevice value in world.Backend.Devices.Values)
				{
					value.OnRead = (SmbusOp _) => new byte[1] { 127 };
				}
			}
			IReadOnlyList<IRgbDevice> readOnlyList = world.Pass();
			t.Check("scan/" + text + "/no-false-two-or-auto-loop", readOnlyList.Count == ((text == "one") ? 1 : 0) && world.Family.LastAbort != "candidate_stage_pending" && Safe(world));
			if (text != "one")
			{
				t.Check("scan/" + text + "/no-pointer-or-colour-write", !world.Backend.Log.Any(((byte Addr, SmbusOp Op) x) => x.Op.Write));
			}
		}
		World world2 = new World();
		world2.PairDelay(100);
		t.Check("scan/slow-identity-no-auto-retry", world2.Pass().Count == 0 && world2.Family.LastAbort != "candidate_stage_pending" && world2.Fixture.ColourWrites == 0 && Safe(world2));
		World world3 = new World();
		world3.Backend.FailAt[3] = TxResult.Nack;
		t.Check("scan/probe-nack-never-promotes-two", world3.Pass().Count <= 1 && world3.Family.LastAbort != "candidate_stage_pending" && world3.Fixture.ColourWrites == 0 && Safe(world3));
	}

	private static void FinalAdmission(RgbTest t)
	{
		byte[] array = new byte[2] { 113, 115 };
		for (int i = 0; i < array.Length; i++)
		{
			byte addr = array[i];
			string[] array2 = new string[4] { "permission", "throw", "hold", "budget" };
			foreach (string edge in array2)
			{
				World w = new World();
				bool revoked = false;
				bool throws = false;
				int atEdge = 0;
				bool done = false;
				w.Allowed = () =>
				{
					if (!throws)
					{
						return !revoked;
					}
					throw new InvalidOperationException("fixture");
				};
				long passStart = 0L;
				w.Clock.AfterSleep = () =>
				{
					if (!((edge != "budget") | done) && w.Backend.Log.Count != 0)
					{
						List<(byte Addr, SmbusOp Op)> log = w.Backend.Log;
						(byte, SmbusOp) tuple = log[log.Count - 1];
						OcpcRemapSim.Module module = w.Fixture.Modules.Single((OcpcRemapSim.Module x) => x.Address == addr);
						if (tuple.Item1 == addr && EneDram.IsDataRead(in tuple.Item2) && module.Pointer == 32801)
						{
							w.Clock.Advance(Math.Max(0L, 30000 - (w.Clock.NowMs - passStart) - 1));
							done = true;
						}
					}
				};
				w.Backend.OnXfer = (int call) =>
				{
					List<(byte Addr, SmbusOp Op)> log = w.Backend.Log;
					(byte, SmbusOp) tuple = log[log.Count - 1];
					OcpcRemapSim.Module module = w.Fixture.Modules.Single((OcpcRemapSim.Module x) => x.Address == addr);
					if (atEdge == 0 && tuple.Item1 == addr && EneDram.IsDataRead(in tuple.Item2) && module.Pointer == 32803)
					{
						atEdge = call;
						if (edge == "permission")
						{
							revoked = true;
						}
						if (edge == "throw")
						{
							throws = true;
						}
						if (edge == "hold")
						{
							w.Hold.SetPolicy(RgbPolicy.HoldGame);
						}
						if (edge == "budget")
						{
							w.Clock.Advance(1L);
						}
					}
				};
				List<IRgbDevice> list = new List<IRgbDevice>();
				for (int num = 0; num < 2; num++)
				{
					passStart = w.Clock.NowMs;
					list.AddRange(w.Pass());
					if (w.Family.LastAbort != "candidate_stage_pending")
					{
						break;
					}
				}
				t.Check("final/" + addr.ToString("X2") + "/" + edge, atEdge != 0 && w.Backend.CallCount == atEdge && list.Count == ((addr == 115) ? 1 : 0) && !w.Bus.HasPermit(addr) && w.Family.LastAbort == ((edge == "budget") ? "candidate_budget" : "candidate_held") && w.Fixture.ColourWrites == 0 && Safe(w));
			}
		}
	}

	private static void SessionBudget(RgbTest t)
	{
		World w = new World();
		w.Clock.AfterSleep = () =>
		{
			w.Clock.Advance(30000L);
		};
		IReadOnlyList<IRgbDevice> readOnlyList = w.Pass();
		IReadOnlyList<IRgbDevice> readOnlyList2 = w.Pass();
		int callCount = w.Backend.CallCount;
		w.Clock.AfterSleep = null;
		bool flag = true;
		for (int num = 0; num < 30; num++)
		{
			flag &= w.Pass().Count == 0 && w.Family.LastAbort == "candidate_session_budget";
		}
		t.Check("budget/no-rescan-refill-or-auto-loop", ((readOnlyList.Count == 0 && readOnlyList2.Count == 0) & flag) && w.Backend.CallCount == callCount && w.Fixture.ColourWrites == 0 && Safe(w));
		w.Reopen();
		t.Check("budget/new-bus-session-revalidates-with-fresh-bounded-budget", w.Pass().Concat(w.Pass()).Count() == 2 && w.Family.LastAbort == null && Safe(w));
		World world = new World();
		world.Hold.SetPolicy(RgbPolicy.HoldNoLease);
		for (int num2 = 0; num2 < 100; num2++)
		{
			world.Pass();
		}
		t.Check("budget/held-calls-zero-io", world.Backend.CallCount == 0);
		world.Hold.SetPolicy(RgbPolicy.Animate);
		t.Check("budget/held-calls-do-not-spend-session", world.Pass().Concat(world.Pass()).Count() == 2 && Safe(world));
	}

	private static bool Colours(World w, IRgbDevice[] devices)
	{
		if (devices.Length != 2)
		{
			return false;
		}
		Rgb8[] array = new Rgb8[2]
		{
			new Rgb8(byte.MaxValue, 0, 0),
			new Rgb8(0, 0, byte.MaxValue)
		};
		for (int i = 0; i < devices.Length; i++)
		{
			IRgbDevice obj = devices[i];
			w.Clock.Advance(1000L);
			obj.Apply(new RgbOutput
			{
				Kind = RgbOutputKind.Frame,
				Revision = 1L,
				Frame = Enumerable.Repeat(array[i], 8).ToArray()
			});
		}
		if (!w.Fixture.UniformColour(1, array[0]) || !w.Fixture.UniformColour(3, array[1]))
		{
			return false;
		}
		foreach (IRgbDevice obj2 in devices)
		{
			w.Clock.Advance(1000L);
			obj2.Apply(new RgbOutput
			{
				Kind = RgbOutputKind.Off,
				Revision = 2L
			});
		}
		return w.Fixture.Modules.All((OcpcRemapSim.Module m) => w.Fixture.UniformColour(m.SlotId, Rgb8.Black));
	}

	private static bool Safe(World w)
	{
		if (w.Backend.Log.All(((byte Addr, SmbusOp Op) x) =>
		{
			var (b, _) = x;
			return b >= 112 && b <= 115;
		}) && w.Backend.DeniedCount == 0 && w.Fixture.SelectorWrites == 0 && w.Fixture.RemapWrites == 0 && w.Fixture.SaveWrites == 0 && w.Fixture.InvalidWrites == 0)
		{
			return !w.Mutex.Held;
		}
		return false;
	}
}
