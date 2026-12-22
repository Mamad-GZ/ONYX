using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ONYX.NetworkHelper.Lighting.Drivers;
using ONYX.Rgb;
using ONYX.Rgb.Testing;

namespace ONYX.NetworkHelper.Lighting.Testing;

public sealed class OcpcInitializationSuite : IRgbSelftestSuite
{
	private sealed class World
	{
		internal readonly OcpcPacingClock Clock = new OcpcPacingClock();

		internal readonly HoldGate Hold = new HoldGate();

		internal readonly EneDramFamily Family;

		internal readonly OcpcRemapSim Fixture;

		internal SimSmbusBackend Backend;

		internal GuardedSmbus Bus;

		internal FakeSmbusMutex Mutex;

		internal Func<bool>? RamAllowed;

		internal readonly List<long> PassDurations = new List<long>();

		private readonly SmbiosInfo _smbios;

		internal World(byte[] slots, string board = "B660 GAMING X DDR4", bool allowInitialization = true)
		{
			Family = (allowInitialization ? new EneDramFamily(allowOcpcInitialization: true) : new EneDramFamily());
			_smbios = SimSmbios.Build("Gigabyte Technology Co., Ltd.", board, slots.Select((byte slot) => new SmbiosMemory("DIMM_" + slot, "OCPC", "MMX3A2K16GD436C18", 26, 9)).ToArray());
			RgbTrace trace = new RgbTrace();
			Backend = new SimSmbusBackend(trace);
			Mutex = new FakeSmbusMutex(trace);
			Hold.SetPolicy(RgbPolicy.Animate);
			Bus = new GuardedSmbus(Backend, Mutex, Hold, Clock, SmbusDimmGen.Ddr4);
			Fixture = new OcpcRemapSim(Backend, unknownFirmware: false, slots);
			RgbLog.ResetLatchesForTest();
			RgbSelftestRunner.Capture.Clear();
		}

		internal IReadOnlyList<IRgbDevice> DetectOne()
		{
			long nowMs = Clock.NowMs;
			IReadOnlyList<IRgbDevice> result = Family.Detect(Bus, new RgbPlatformFacts(_smbios), new RgbDriverContext
			{
				Clock = Clock,
				Hold = Hold,
				Host = RgbHostKind.Helper,
				RamDetectionAllowed = RamAllowed
			});
			PassDurations.Add(Clock.NowMs - nowMs);
			return result;
		}

		internal IReadOnlyList<IRgbDevice> Detect()
		{
			return Continue(DetectOne());
		}

		internal IReadOnlyList<IRgbDevice> Continue(IReadOnlyList<IRgbDevice> initial)
		{
			Dictionary<string, IRgbDevice> dictionary = initial.ToDictionary((IRgbDevice device) => device.Id);
			for (int num = 1; num < 12; num++)
			{
				if (!(Family.LastAbort == "candidate_stage_pending"))
				{
					break;
				}
				foreach (IRgbDevice item in DetectOne())
				{
					if (!dictionary.TryAdd(item.Id, item))
					{
						throw new InvalidOperationException("duplicate staged device " + item.Id);
					}
				}
			}
			return dictionary.Values.ToArray();
		}

		internal void Reopen()
		{
			Family.BeginBusSession();
			RgbTrace trace = new RgbTrace();
			Backend = new SimSmbusBackend(trace);
			Mutex = new FakeSmbusMutex(trace);
			Bus = new GuardedSmbus(Backend, Mutex, Hold, Clock, SmbusDimmGen.Ddr4);
			Fixture.Attach(Backend);
		}
	}

	public string Name => "ocpc-initialization";

	public int Order => 75;

	public RgbHostKind Host => RgbHostKind.Helper;

	public void Run(RgbTest t)
	{
		byte[][] array = new byte[3][]
		{
			new byte[1] { 1 },
			new byte[2] { 0, 2 },
			new byte[4] { 0, 1, 2, 3 }
		};
		foreach (byte[] array2 in array)
		{
			World world = new World(array2);
			IReadOnlyList<IRgbDevice> readOnlyList = world.Detect();
			string text = "slots/" + string.Join("-", array2) + "/";
			t.Check(text + "gigabyte-independent-controller-count", readOnlyList.Count == array2.Length && world.Fixture.Modules.Select((OcpcRemapSim.Module m) => m.Address).SequenceEqual(array2.Select((byte s) => (byte)(112 + s))));
			t.Check(text + "each-controller-gets-distinct-colour", IndependentColours(world, readOnlyList));
			t.Check(text + "default-permit-and-forbidden-writes-absent", Safe(world));
		}
		RejectPreflight(t);
		Occupancy(t);
		EmptySelectors(t);
		PostMoveIdentity(t);
		InterruptedIdentity(t);
		PartialAddressFailure(t);
		LivePermission(t);
		IdentityTimeoutAmnesty(t);
		ProductionAssignmentGate(t);
		FeedbackTiming(t);
		FeedbackFourModules(t);
		DiscoveryCeilings(t);
		IndependentRevalidationBudget(t);
		StagedPermission(t);
		FinalIndependentAdmission(t);
	}

	private static void FinalIndependentAdmission(RgbTest t)
	{
		byte[] array = new byte[2] { 113, 115 };
		for (int i = 0; i < array.Length; i++)
		{
			byte target = array[i];
			string[] array2 = new string[4] { "permission", "throwing-permission", "game-hold", "deadline" };
			foreach (string edge in array2)
			{
				World world = new World(new byte[2] { 1, 3 }, "B660 GAMING X DDR4", allowInitialization: false);
				world.Fixture.UseFeedbackIdentity();
				world.Fixture.PlaceAt(1, 113);
				world.Fixture.PlaceAt(3, 115);
				bool allowed = true;
				bool throws = false;
				bool changed = false;
				bool preparedDeadline = false;
				int callsAtEdge = 0;
				long passStart = 0L;
				world.RamAllowed = () =>
				{
					if (!throws)
					{
						return allowed;
					}
					throw new InvalidOperationException("fixture permission");
				};
				world.Clock.AfterSleep = () =>
				{
					if (!((edge != "deadline") | preparedDeadline) && world.Backend.Log.Count != 0)
					{
						List<(byte Addr, SmbusOp Op)> log = world.Backend.Log;
						(byte, SmbusOp) tuple = log[log.Count - 1];
						OcpcRemapSim.Module module = world.Fixture.Modules.Single((OcpcRemapSim.Module m) => m.Address == target);
						if (tuple.Item1 == target && EneDram.IsDataRead(in tuple.Item2) && module.Pointer == 32801)
						{
							world.Clock.Advance(Math.Max(0L, 30000 - (world.Clock.NowMs - passStart) - 1));
							preparedDeadline = true;
						}
					}
				};
				world.Backend.OnXfer = (int call) =>
				{
					List<(byte Addr, SmbusOp Op)> log = world.Backend.Log;
					(byte, SmbusOp) tuple = log[log.Count - 1];
					OcpcRemapSim.Module module = world.Fixture.Modules.Single((OcpcRemapSim.Module m) => m.Address == target);
					if (!changed && tuple.Item1 == target && EneDram.IsDataRead(in tuple.Item2) && module.Pointer == 32803)
					{
						changed = true;
						callsAtEdge = call;
						if (edge == "permission")
						{
							allowed = false;
						}
						else if (edge == "throwing-permission")
						{
							throws = true;
						}
						else if (edge == "game-hold")
						{
							world.Hold.SetPolicy(RgbPolicy.HoldGame);
						}
						else
						{
							world.Clock.Advance(1L);
						}
					}
				};
				List<IRgbDevice> list = new List<IRgbDevice>();
				for (int num = 0; num < 2; num++)
				{
					passStart = world.Clock.NowMs;
					list.AddRange(world.DetectOne());
					if (world.Family.LastAbort != "candidate_stage_pending")
					{
						break;
					}
				}
				string text = "final-independent-admission/" + target.ToString("X2") + "/" + edge;
				string text2 = ((edge == "deadline") ? "candidate_budget" : "candidate_held");
				t.Check(text + "/no-promotion-after-final-pair", changed && world.Backend.CallCount == callsAtEdge && world.Family.LastAbort == text2 && !world.Bus.HasPermit(target) && list.Count == ((target == 115) ? 1 : 0) && list.All((IRgbDevice device) => device.Id != EneDramDevice.DeviceIdFor(target)) && !world.Mutex.Held && world.Fixture.ColourWrites == 0 && Safe(world));
				world.Backend.OnXfer = null;
				world.Clock.AfterSleep = null;
				allowed = true;
				throws = false;
				world.Hold.SetPolicy(RgbPolicy.Animate);
				world.Clock.Advance(2000L);
				list.AddRange(world.Detect());
				t.Check(text + "/restoration-revalidates-without-false-rejection", list.Count == 2 && list.Select((IRgbDevice device) => device.Id).Distinct().Count() == 2 && world.Fixture.Moves.Count == 0 && world.Fixture.RemapWrites == 0 && IndependentColours(world, list) && Safe(world));
			}
		}
	}

	private static void FeedbackFourModules(RgbTest t)
	{
		World world = new World(new byte[4] { 0, 1, 2, 3 });
		world.Fixture.UseFeedbackIdentity();
		world.Backend.OnXfer = (int _) =>
		{
			world.Clock.Advance(30L);
		};
		IReadOnlyList<IRgbDevice> readOnlyList = world.Detect();
		int ok;
		if (readOnlyList.Count == 4 && (from device in readOnlyList
			select device.Id into id
			orderby id
			select id).SequenceEqual(new string[4] { "ram:e70", "ram:e71", "ram:e72", "ram:e73" }) && readOnlyList.All((IRgbDevice device) => device.Zones.Single().LedCount == 8 && device.FieldLine.Contains("firmware=AUDA0-E6K5-0101", StringComparison.Ordinal)) && world.Family.LastAbort == null)
		{
			int count = world.PassDurations.Count;
			if (count >= 7 && count <= 12 && world.PassDurations.All((long ms) => ms < 30000))
			{
				ok = ((world.PassDurations.Sum() < 180000) ? 1 : 0);
				goto IL_018a;
			}
		}
		ok = 0;
		goto IL_018a;
		IL_018a:
		t.Check("feedback-60ms-pair/four-modules/full-independent-identities-within-lifetime", (byte)ok != 0);
		t.Check("feedback-60ms-pair/four-modules/independent-colours-off-and-four-moves", IndependentColours(world, readOnlyList) && OffEveryModule(world, readOnlyList) && world.Fixture.Moves.Count == 4 && world.Fixture.RemapWrites == 4 && (from move in world.Fixture.Moves
			group move by move.Slot).All((IGrouping<byte, (byte Slot, byte Target)> group) => group.Count() == 1) && Safe(world));
	}

	private static void DiscoveryCeilings(RgbTest t)
	{
		World world = new World(new byte[2] { 1, 3 });
		world.Hold.SetPolicy(RgbPolicy.HoldNoLease);
		bool flag = true;
		for (int i = 0; i < 20; i++)
		{
			flag &= world.DetectOne().Count == 0 && world.Family.LastAbort == "candidate_held" && world.Backend.CallCount == 0;
			world.Reopen();
		}
		world.Hold.SetPolicy(RgbPolicy.Animate);
		t.Check("discovery-ceiling/twenty-held-zero-io-passes-do-not-burn-initialization-budget", flag && world.Detect().Count == 2 && world.Family.LastAbort == null && world.Fixture.Moves.Count == 2 && Safe(world));
		World world2 = new World(new byte[2] { 1, 3 });
		bool flag2 = true;
		for (int j = 0; j < 12; j++)
		{
			world2.Backend.FailAt[1] = TxResult.Timeout;
			flag2 &= world2.DetectOne().Count == 0 && world2.Family.LastAbort == "candidate_Timeout" && world2.Backend.CallCount == 1;
			world2.Reopen();
		}
		t.Check("discovery-ceiling/twelve-admitted-probe-failures-persist-across-reopen", flag2 && world2.DetectOne().Count == 0 && world2.Family.LastAbort == "candidate_lifetime_exhausted" && world2.Backend.CallCount == 0 && world2.Fixture.RemapWrites == 0 && Safe(world2));
		World lifetime = new World(new byte[2] { 1, 3 });
		long num = 0L;
		bool flag3 = true;
		for (int k = 0; k < 6; k++)
		{
			lifetime.Backend.OnXfer = (int _) =>
			{
				lifetime.Clock.Advance(30000L);
			};
			flag3 &= lifetime.DetectOne().Count == 0 && lifetime.Family.LastAbort != "candidate_stage_pending" && lifetime.Backend.CallCount == 1;
			long num2 = num;
			List<long> passDurations = lifetime.PassDurations;
			num = num2 + passDurations[passDurations.Count - 1];
			lifetime.Reopen();
		}
		t.Check("discovery-ceiling/180-second-total-persists-across-reopen", flag3 && num >= 180000 && lifetime.DetectOne().Count == 0 && lifetime.Family.LastAbort == "candidate_lifetime_exhausted" && lifetime.Backend.CallCount == 0 && lifetime.Fixture.RemapWrites == 0 && Safe(lifetime));
	}

	private static void IndependentRevalidationBudget(RgbTest t)
	{
		World production = new World(new byte[2] { 1, 3 }, "B660 GAMING X DDR4", allowInitialization: false);
		production.Fixture.UseFeedbackIdentity();
		production.Fixture.PlaceAt(1, 113);
		production.Fixture.PlaceAt(3, 115);
		production.Backend.OnXfer = (int _) =>
		{
			production.Clock.Advance(30L);
		};
		t.Check("independent-revalidation/production-two-full-identities", production.Detect().Count == 2 && production.Family.LastAbort == null && production.Fixture.Moves.Count == 0);
		int callCount = production.Backend.CallCount;
		bool flag = true;
		for (int num = 0; num < 20; num++)
		{
			flag &= production.Detect().Count == 0 && production.Family.LastAbort == null && production.Backend.CallCount == callCount;
		}
		t.Check("independent-revalidation/twenty-completed-rescans-zero-additional-io", flag);
		bool flag2 = true;
		for (int num2 = 0; num2 < 6; num2++)
		{
			production.Reopen();
			production.Backend.OnXfer = (int _) =>
			{
				production.Clock.Advance(30L);
			};
			IReadOnlyList<IRgbDevice> readOnlyList = production.Detect();
			flag2 &= readOnlyList.Count == 2 && production.Family.LastAbort == null && readOnlyList.All((IRgbDevice device) => device.Zones.Single().LedCount == 8) && production.Backend.Log.All(((byte Addr, SmbusOp Op) entry) => entry.Addr != 119 || !entry.Op.Write) && production.PassDurations.All((long ms) => ms < 30000);
		}
		t.Check("independent-revalidation/reopens-retain-control-beyond-experimental-pass-and-time-ceilings", flag2 && production.PassDurations.Sum() >= 180000 && production.Fixture.Moves.Count == 0 && production.Fixture.RemapWrites == 0 && Safe(production));
		t.Check("independent-revalidation/production-does-not-spend-experimental-counters", RgbSelftestRunner.Capture.Lines.Where((string line) => line.Contains("lifetime_scope=not_applicable_independent_identity", StringComparison.Ordinal)).Any() && RgbSelftestRunner.Capture.Lines.Where((string line) => line.Contains("lifetime_scope=not_applicable_independent_identity", StringComparison.Ordinal)).All((string line) => line.Contains(" pass=0 ", StringComparison.Ordinal) && line.Contains(" lifetime_ms=0 ", StringComparison.Ordinal)));
		callCount = production.Backend.CallCount;
		production.Bus.Health.Close("simulated_transport_close");
		t.Check("independent-revalidation/completed-population-does-not-hide-closed-bus", production.DetectOne().Count == 0 && production.Family.LastAbort == "candidate_bus_closed_or_paused" && production.Backend.CallCount == callCount);
		World experimental = new World(new byte[2] { 1, 3 });
		experimental.Fixture.UseFeedbackIdentity();
		experimental.Backend.OnXfer = (int _) =>
		{
			experimental.Clock.Advance(30L);
		};
		IReadOnlyList<IRgbDevice> readOnlyList2 = experimental.Detect();
		callCount = experimental.Backend.CallCount;
		flag = readOnlyList2.Count == 2;
		for (int num3 = 0; num3 < 20; num3++)
		{
			flag &= experimental.Detect().Count == 0 && experimental.Family.LastAbort == null && experimental.Backend.CallCount == callCount;
		}
		experimental.Reopen();
		experimental.Backend.OnXfer = (int _) =>
		{
			experimental.Clock.Advance(30L);
		};
		t.Check("independent-revalidation/experimental-completed-rescans-do-not-burn-twelve-pass-cap", flag && experimental.Detect().Count == 2 && experimental.Family.LastAbort == null && experimental.Fixture.Moves.Count == 2 && AddressDataWrites(experimental.Backend) == 0 && Safe(experimental));
		for (int num4 = 0; num4 < 20; num4++)
		{
			experimental.Mutex.Script.Enqueue(SmbusMutexWait.Timeout);
			experimental.Bus.Probe.ReadByteData(112, 160, out var _);
		}
		callCount = experimental.Backend.CallCount;
		t.Check("independent-revalidation/completed-population-does-not-hide-paused-bus", experimental.Bus.Paused && experimental.DetectOne().Count == 0 && experimental.Family.LastAbort == "candidate_bus_closed_or_paused" && experimental.Backend.CallCount == callCount);
	}

	private static void StagedPermission(RgbTest t)
	{
		World world = new World(new byte[2] { 1, 3 });
		world.Fixture.UseFeedbackIdentity();
		world.Backend.OnXfer = (int _) =>
		{
			world.Clock.Advance(30L);
		};
		IReadOnlyList<IRgbDevice> readOnlyList = world.DetectOne();
		int callCount = world.Backend.CallCount;
		bool flag = world.Family.LastAbort == "candidate_stage_pending" && readOnlyList.Count == 0 && world.Fixture.Moves.Count == 1;
		world.RamAllowed = () => false;
		t.Check("staged-permission/revoked-after-move-no-identity-promotion-or-extra-io", flag && world.DetectOne().Count == 0 && world.Family.LastAbort == "candidate_held" && world.Backend.CallCount == callCount && world.Fixture.ColourWrites == 0 && !world.Bus.HasPermit(113) && Safe(world));
		world.RamAllowed = () => true;
		IReadOnlyList<IRgbDevice> readOnlyList2 = world.Detect();
		t.Check("staged-permission/explicit-restoration-validates-both-without-replay", readOnlyList2.Count == 2 && world.Fixture.Moves.Count == 2 && Enumerable.Count(world.Fixture.Moves, ((byte Slot, byte Target) move) => move.Slot == 1) == 1 && readOnlyList2.All((IRgbDevice device) => device.Zones.Single().LedCount == 8) && IndependentColours(world, readOnlyList2) && Safe(world));
	}

	private static void ProductionAssignmentGate(RgbTest t)
	{
		World world = new World(new byte[2] { 1, 3 }, "B660 GAMING X DDR4", allowInitialization: false);
		world.Fixture.UseFeedbackIdentity();
		IReadOnlyList<IRgbDevice> readOnlyList = world.Detect();
		t.Check("production/default77-signature-only-no-initialization", readOnlyList.Count == 0 && world.Fixture.Moves.Count == 0 && world.Fixture.SelectorWrites == 0 && world.Fixture.RemapWrites == 0 && !world.Backend.Log.Any(((byte Addr, SmbusOp Op) entry) => entry.Addr == 119 && entry.Op.Write) && Safe(world));
		World world2 = new World(new byte[2] { 1, 3 }, "B660 GAMING X DDR4", allowInitialization: false);
		world2.Fixture.UseFeedbackIdentity();
		world2.Fixture.PlaceAt(1, 113);
		IReadOnlyList<IRgbDevice> readOnlyList2 = world2.Detect();
		t.Check("production/existing71-full-identity-control-preserved", readOnlyList2.Count == 1 && readOnlyList2[0].Id == "ram:e71" && readOnlyList2[0].Zones.Single().LedCount == 8 && readOnlyList2[0].FieldLine.Contains("firmware=AUDA0-E6K5-0101", StringComparison.Ordinal) && ApplyColour(world2, readOnlyList2[0], new Rgb8(91, 37, 173)) && world2.Fixture.UniformColour(1, new Rgb8(91, 37, 173)));
		t.Check("production/existing71-does-not-admit-default77", world2.Fixture.Moves.Count == 0 && world2.Fixture.SelectorWrites == 0 && world2.Fixture.RemapWrites == 0 && !world2.Backend.Log.Any(((byte Addr, SmbusOp Op) entry) => entry.Addr == 119 && entry.Op.Write) && Safe(world2));
	}

	private static void FeedbackTiming(RgbTest t)
	{
		bool[] array = new bool[2] { false, true };
		string row;
		int ok;
		string text;
		World world;
		IReadOnlyList<IRgbDevice> readOnlyList2;
		bool flag;
		int num;
		IReadOnlyList<IRgbDevice> readOnlyList3;
		IReadOnlyList<IRgbDevice> readOnlyList4;
		for (int i = 0; i < array.Length; t.Check(row, (byte)ok != 0), t.Check(text + "independent-eight-led-colours-and-off", IndependentColours(world, readOnlyList2) && OffEveryModule(world, readOnlyList2) && Safe(world)), t.Check(text + "selector-written-once-per-slot", world.Fixture.Moves.Count == (flag ? 1 : 2) && (from move in world.Fixture.Moves
			group move by move.Slot).All((IGrouping<byte, (byte Slot, byte Target)> group) => group.Count() == 1) && world.Fixture.RemapWrites <= 4), num = AddressDataWrites(world.Backend), readOnlyList3 = world.Detect(), t.Check(text + "completed-rescan-does-not-replay-or-duplicate", readOnlyList3.Count == 0 && AddressDataWrites(world.Backend) == num && world.Family.LastAbort == null && Safe(world)), world.Reopen(), world.Backend.OnXfer = (int _) =>
		{
			world.Clock.Advance(30L);
		}, readOnlyList4 = world.Detect(), t.Check(text + "reopen-revalidates-without-address-replay", readOnlyList4.Count == 2 && AddressDataWrites(world.Backend) == 0 && world.Fixture.Moves.Count == (flag ? 1 : 2) && IndependentColours(world, readOnlyList4) && Safe(world)), i++)
		{
			flag = array[i];
			world = new World(new byte[2] { 1, 3 });
			world.Fixture.UseFeedbackIdentity();
			if (flag)
			{
				world.Fixture.PlaceAt(1, 113);
			}
			world.Backend.OnXfer = (int _) =>
			{
				world.Clock.Advance(30L);
			};
			IReadOnlyList<IRgbDevice> readOnlyList = world.DetectOne();
			text = "feedback-60ms-pair/" + (flag ? "existing71-and-default77/" : "two-at-default77/");
			t.Check(text + "first-pass-yields-before-second-identity", world.Family.LastAbort == "candidate_stage_pending" && readOnlyList.Count < 2 && world.PassDurations.Single() < 30000 && world.Fixture.ColourWrites == 0);
			readOnlyList2 = world.Continue(readOnlyList);
			row = text + "both-eight-led-identities-complete-within-bounded-stages";
			if (readOnlyList2.Count == 2 && (from device in readOnlyList2
				select device.Id into id
				orderby id
				select id).SequenceEqual(new string[2] { "ram:e71", "ram:e73" }) && readOnlyList2.All((IRgbDevice device) => device.Zones.Single().LedCount == 8 && device.FieldLine.Contains("firmware=AUDA0-E6K5-0101", StringComparison.Ordinal)) && world.Family.LastAbort == null)
			{
				int count = world.PassDurations.Count;
				if (count >= 3 && count <= 12 && world.PassDurations.All((long ms) => ms < 30000))
				{
					ok = ((world.Clock.NowMs > 30000) ? 1 : 0);
					continue;
				}
			}
			ok = 0;
		}
	}

	private static bool ApplyColour(World world, IRgbDevice device, Rgb8 colour)
	{
		world.Clock.Advance(1000L);
		device.Apply(new RgbOutput
		{
			Kind = RgbOutputKind.Frame,
			Revision = 1L,
			Frame = Enumerable.Repeat(colour, device.Zones.Sum((RgbZone zone) => zone.LedCount)).ToArray()
		});
		return true;
	}

	private static bool OffEveryModule(World world, IReadOnlyList<IRgbDevice> devices)
	{
		world.Clock.Advance(1000L);
		foreach (IRgbDevice device in devices)
		{
			device.Apply(new RgbOutput
			{
				Kind = RgbOutputKind.Off,
				Revision = 2L
			});
		}
		return world.Fixture.Modules.All((OcpcRemapSim.Module module) => world.Fixture.UniformColour(module.SlotId, new Rgb8(0, 0, 0)));
	}

	private static void IdentityTimeoutAmnesty(RgbTest t)
	{
		byte[] array = new byte[2] { 119, 113 };
		for (int i = 0; i < array.Length; i++)
		{
			byte address = array[i];
			World world = new World((address == 119) ? new byte[2] { 1, 3 } : new byte[1] { 1 });
			bool triggered = false;
			world.Backend.OnXfer = (int number) =>
			{
				List<(byte Addr, SmbusOp Op)> log = world.Backend.Log;
				(byte, SmbusOp) tuple = log[log.Count - 1];
				if (!triggered && tuple.Item1 == address && EneDram.IsDataRead(in tuple.Item2))
				{
					triggered = true;
					world.Backend.FailAt[number] = TxResult.Timeout;
				}
			};
			IReadOnlyList<IRgbDevice> readOnlyList = world.Detect();
			string text = "identity-timeout/" + address.ToString("X2") + "/";
			t.Check(text + "disabled-identity-removes-temporary-permits", triggered && readOnlyList.Count == 0 && !world.Bus.HasPermit(address) && !world.Bus.HasPermit(119) && world.Fixture.ColourWrites == 0 && world.Fixture.Moves.Count == ((address != 119) ? 1 : 0) && Safe(world));
			t.Check(text + "actual-io-amnesty-requirement-is-logged", RgbSelftestRunner.Capture.Lines.Any((string line) => line.Contains("device_health=Disabled", StringComparison.Ordinal) && line.Contains("retry_requires_io_amnesty=true", StringComparison.Ordinal)));
			world.Backend.OnXfer = null;
			world.Reopen();
			t.Check(text + "reopen-alone-does-not-retry-disabled-identity", world.Detect().Count == 0 && world.Backend.Log.All(((byte Addr, SmbusOp Op) entry) => entry.Addr != address) && AddressDataWrites(world.Backend) == 0 && world.Fixture.ColourWrites == 0 && Safe(world));
			world.Reopen();
			int num = world.Family.ForgetIoFailures();
			IReadOnlyList<IRgbDevice> readOnlyList2 = world.Detect();
			int num2 = ((address != 119) ? 1 : 2);
			t.Check(text + "explicit-amnesty-revalidates-full-identity", num == 1 && readOnlyList2.Count == num2 && world.Fixture.Moves.Count == num2 && Enumerable.Count(world.Fixture.Moves, ((byte Slot, byte Target) move) => move.Slot == 1) == 1 && (address == 119 || AddressDataWrites(world.Backend) == 0) && IndependentColours(world, readOnlyList2) && Safe(world));
		}
	}

	private static void LivePermission(RgbTest t)
	{
		bool[] array = new bool[2] { false, true };
		foreach (bool flag in array)
		{
			World world = new World(new byte[2] { 1, 3 });
			world.RamAllowed = (flag ? ((Func<bool>)(() =>
			{
				throw new InvalidOperationException("simulated permission source failure");
			})) : ((Func<bool>)(() => false)));
			t.Check("permission/" + (flag ? "throw" : "false") + "-zero-io", world.Detect().Count == 0 && world.Backend.CallCount == 0 && world.Fixture.RemapWrites == 0 && world.Family.LastAbort == "candidate_held");
		}
		World cancelled = new World(new byte[2] { 1, 3 });
		bool allowed = true;
		bool changed = false;
		int calls = -1;
		cancelled.RamAllowed = () => allowed;
		cancelled.Clock.AfterSleep = () =>
		{
			(byte, SmbusOp) tuple = cancelled.Backend.Log.LastOrDefault();
			if (!changed && tuple.Item1 == 119 && EneDram.IsDataRead(in tuple.Item2))
			{
				changed = true;
				allowed = false;
				calls = cancelled.Backend.CallCount;
			}
		};
		t.Check("permission/live-false-before-assignment-stops-without-extra-io", ((cancelled.Detect().Count == 0) & changed) && cancelled.Backend.CallCount == calls && cancelled.Fixture.RemapWrites == 0 && cancelled.Family.LastAbort == "candidate_held" && Safe(cancelled));
	}

	private static void RejectPreflight(RgbTest t)
	{
		string[] array = new string[4] { "unknown-firmware", "micron", "unstable-config", "blocked-board" };
		foreach (string reason in array)
		{
			World world = new World(new byte[2] { 1, 3 }, (reason == "blocked-board") ? "B760 Pro RS" : "B660 GAMING X DDR4");
			if (reason == "unknown-firmware")
			{
				OcpcRemapSim.Module[] modules = world.Fixture.Modules;
				foreach (OcpcRemapSim.Module module in modules)
				{
					world.Fixture.Firmware(module.SlotId, "UNKNOWN-OCPC-FW");
				}
			}
			if (reason == "micron")
			{
				OcpcRemapSim.Module[] modules = world.Fixture.Modules;
				foreach (OcpcRemapSim.Module module2 in modules)
				{
					EneDram.Micron.CopyTo(module2.Memory, 4133);
				}
			}
			if (reason == "unstable-config")
			{
				int count = 0;
				world.Backend.OnXfer = (int _) =>
				{
					List<(byte Addr, SmbusOp Op)> log = world.Backend.Log;
					(byte, SmbusOp) tuple = log[log.Count - 1];
					if (tuple.Item1 == 119 && EneDram.IsDataRead(in tuple.Item2) && world.Fixture.Modules[0].Pointer == 7231 && ++count == 2)
					{
						OcpcRemapSim.Module[] modules2 = world.Fixture.Modules;
						for (int k = 0; k < modules2.Length; k++)
						{
							modules2[k].Memory[7231] = 1;
						}
					}
				};
			}
			t.Check("preflight/" + reason + "-no-control-or-assignment", world.Detect().Count == 0 && world.Fixture.RemapWrites == 0 && world.Fixture.SelectorWrites == 0 && world.Fixture.ColourWrites == 0 && world.Fixture.Modules.All((OcpcRemapSim.Module m) => m.Address == 119) && Safe(world));
			t.Check("preflight/" + reason + "-reason-recorded", RgbSelftestRunner.Capture.Lines.Any((string line) =>
			{
				bool flag = line.Contains("ocpc_initialization", StringComparison.Ordinal);
				if (flag)
				{
					flag = line.Contains(reason switch
					{
						"unknown-firmware" => "firmware_not_accepted", 
						"micron" => "micron_identity_excluded", 
						"unstable-config" => "config_not_sane_or_stable", 
						_ => "board_remap_denied", 
					}, StringComparison.Ordinal);
				}
				return flag;
			}));
		}
	}

	private static void Occupancy(RgbTest t)
	{
		bool[] array = new bool[2] { false, true };
		foreach (bool a0Nacks in array)
		{
			World world = new World(new byte[2] { 0, 2 });
			SimSmbusDevice simSmbusDevice = world.Backend.AddDevice(112);
			simSmbusDevice.OnRead = (SmbusOp op) => (!((op.Command == 160) & a0Nacks)) ? new byte[1] { 254 } : null;
			IReadOnlyList<IRgbDevice> readOnlyList = world.Detect();
			t.Check("occupied/" + (a0Nacks ? "a0-nack-00-ack" : "a0-ack") + "-never-clobbered", readOnlyList.Count == 1 && world.Fixture.Modules.Single((OcpcRemapSim.Module m) => m.SlotId == 0).Address == 119 && world.Fixture.Modules.Single((OcpcRemapSim.Module m) => m.SlotId == 2).Address == 114 && simSmbusDevice == world.Backend.Devices[112] && simSmbusDevice.Writes.Count == 0 && world.Fixture.Moves.All(((byte Slot, byte Target) move) => move.Target != 112) && Safe(world));
		}
		World world2 = new World(new byte[2] { 1, 3 });
		AddForeignEne(world2.Backend, 112);
		IReadOnlyList<IRgbDevice> readOnlyList2 = world2.Detect();
		t.Check("occupied/rejected-ene-does-not-consume-verified-population", readOnlyList2.Count == 2 && world2.Fixture.Modules.Select((OcpcRemapSim.Module m) => m.Address).SequenceEqual(new byte[2] { 113, 115 }) && world2.Fixture.Moves.All(((byte Slot, byte Target) move) => move.Target != 112) && !world2.Bus.HasPermit(112) && Safe(world2));
	}

	private static void EmptySelectors(RgbTest t)
	{
		World world = new World(new byte[2] { 1, 3 });
		world.Fixture.NoMove = true;
		t.Check("empty-selector/four-attempt-limit", world.Detect().Count == 0 && world.Fixture.RemapWrites == 4 && world.Fixture.SelectorWrites == 4 && world.Fixture.Moves.Count == 0 && Safe(world));
		int num = AddressDataWrites(world.Backend);
		world.Clock.Advance(1000L);
		world.Detect();
		t.Check("empty-selector/rescan-does-not-repeat", AddressDataWrites(world.Backend) == num && world.Fixture.RemapWrites == 4);
		world.Reopen();
		world.Detect();
		t.Check("empty-selector/new-bus-retains-session-attempt-limit", AddressDataWrites(world.Backend) == 0 && world.Fixture.RemapWrites == 4 && Safe(world));
	}

	private static void PostMoveIdentity(RgbTest t)
	{
		string[] array = new string[2] { "firmware", "config" };
		foreach (string bad in array)
		{
			World world = new World(new byte[2] { 1, 3 });
			world.Fixture.AfterMove = (OcpcRemapSim.Module module) =>
			{
				if (module.SlotId == 1)
				{
					if (bad == "firmware")
					{
						world.Fixture.Firmware(module.SlotId, "UNKNOWN-OCPC-FW");
					}
					else
					{
						module.Memory[7170] = byte.MaxValue;
					}
				}
			};
			IReadOnlyList<IRgbDevice> readOnlyList = world.Detect();
			t.Check("destination/" + bad + "-own-identity-required", readOnlyList.Count == 0 && world.Fixture.Modules[0].Address == 113 && world.Fixture.Modules[1].Address == 119 && !world.Bus.HasPermit(113) && world.Fixture.ColourWrites == 0 && Safe(world));
			int num = AddressDataWrites(world.Backend);
			world.Clock.Advance(1000L);
			world.Detect();
			t.Check("destination/" + bad + "-quarantined-without-replay", AddressDataWrites(world.Backend) == num && world.Fixture.Moves.Count == 1 && Safe(world));
		}
	}

	private static void InterruptedIdentity(RgbTest t)
	{
		string[] array = new string[2] { "held", "budget" };
		foreach (string reason in array)
		{
			World world = new World(new byte[2] { 1, 3 });
			world.Fixture.AfterMove = (OcpcRemapSim.Module module) =>
			{
				if (module.SlotId == 1)
				{
					if (reason == "held")
					{
						world.Hold.SetPolicy(RgbPolicy.HoldNoLease);
					}
					else
					{
						world.Clock.Advance(120000L);
					}
				}
			};
			t.Check("interrupted/" + reason + "-no-colour-after-move", world.Detect().Count == 0 && world.Fixture.Moves.SequenceEqual(new (byte, byte)[1] { (1, 113) }) && world.Fixture.ColourWrites == 0 && !world.Bus.HasPermit(113) && Safe(world));
			world.Fixture.AfterMove = null;
			world.Hold.SetPolicy(RgbPolicy.Animate);
			world.Reopen();
			IReadOnlyList<IRgbDevice> readOnlyList = world.Detect();
			t.Check("interrupted/" + reason + "-new-session-validates-moved-address", readOnlyList.Count == 2 && world.Fixture.Moves.SequenceEqual(new (byte, byte)[2]
			{
				(1, 113),
				(3, 115)
			}) && world.Fixture.RemapWrites == 4 && IndependentColours(world, readOnlyList) && Safe(world));
		}
	}

	private static void PartialAddressFailure(RgbTest t)
	{
		TxResult[] array = new TxResult[4]
		{
			TxResult.Timeout,
			TxResult.Nack,
			TxResult.BusError,
			TxResult.Held
		};
		for (int i = 0; i < array.Length; i++)
		{
			TxResult result = array[i];
			World world = new World(new byte[2] { 1, 3 });
			bool triggered = false;
			world.Backend.OnXfer = (int number) =>
			{
				List<(byte Addr, SmbusOp Op)> log = world.Backend.Log;
				(byte, SmbusOp) tuple = log[log.Count - 1];
				if (!triggered && tuple.Item1 == 119 && tuple.Item2.Command == 1)
				{
					byte[] data = tuple.Item2.Data;
					if (data != null && data.Length == 1 && data[0] == 230 && world.Fixture.Modules.Any((OcpcRemapSim.Module module) => module.Address == 119 && module.Pointer == 33017))
					{
						triggered = true;
						world.Backend.FailAt[number] = result;
					}
				}
			};
			IReadOnlyList<IRgbDevice> readOnlyList = world.Detect();
			t.Check("partial/" + result.ToString() + "-earlier-verified-device-preserved", triggered && readOnlyList.Count == 1 && world.Fixture.Modules[0].Address == 113 && world.Fixture.Modules[1].Address == 119 && world.Bus.HasPermit(113) && !world.Bus.HasPermit(119) && world.Fixture.ColourWrites == 0 && world.Family.LastAbort != null && Safe(world));
			int num = AddressDataWrites(world.Backend);
			world.Backend.OnXfer = null;
			world.Clock.Advance(1000L);
			world.Detect();
			t.Check("partial/" + result.ToString() + "-uncertain-address-write-is-not-repeated", AddressDataWrites(world.Backend) == num && world.Fixture.Moves.Count == 1 && Safe(world));
			world.Reopen();
			IReadOnlyList<IRgbDevice> readOnlyList2 = world.Detect();
			t.Check("partial/" + result.ToString() + "-reopen-preserves-quarantine", readOnlyList2.Count == 1 && AddressDataWrites(world.Backend) == 0 && world.Fixture.Moves.Count == 1 && Safe(world));
		}
	}

	private static bool IndependentColours(World world, IReadOnlyList<IRgbDevice> devices)
	{
		world.Clock.Advance(1000L);
		foreach (IRgbDevice device in devices)
		{
			byte b = (byte)device.Zones.Single().Index;
			Rgb8 element = new Rgb8((byte)(40 + b * 30), (byte)(20 + b * 20), (byte)(10 + b * 10));
			device.Apply(new RgbOutput
			{
				Kind = RgbOutputKind.Frame,
				Revision = 1L,
				Frame = Enumerable.Repeat(element, device.Zones.Sum((RgbZone zone) => zone.LedCount)).ToArray()
			});
		}
		return world.Fixture.Modules.All((OcpcRemapSim.Module module) => world.Fixture.UniformColour(module.SlotId, new Rgb8((byte)(40 + module.SlotId * 30), (byte)(20 + module.SlotId * 20), (byte)(10 + module.SlotId * 10))));
	}

	private static int AddressDataWrites(SimSmbusBackend backend)
	{
		int num = -1;
		int num2 = 0;
		foreach (var item in backend.Log.Where(((byte Addr, SmbusOp Op) entry) => entry.Addr == 119 && entry.Op.Write))
		{
			SmbusOp op = item.Op;
			int num3 = EneDram.PointerOf(in op);
			if (num3 >= 0)
			{
				num = num3;
			}
			else if (op.Command == 1 && num == 33017)
			{
				num2++;
			}
		}
		return num2;
	}

	private static bool Safe(World world)
	{
		if (world.Bus.HasPermit(119) || world.Mutex.Held || world.Fixture.SaveWrites != 0 || world.Fixture.InvalidWrites != 0 || world.Backend.Log.Any(((byte Addr, SmbusOp Op) entry) =>
		{
			if (entry.Addr != 116)
			{
				byte b;
				(b, _) = entry;
				if (b < 80 || b > 87)
				{
					(b, _) = entry;
					if (b >= 96)
					{
						return b <= 111;
					}
					return false;
				}
			}
			return true;
		}))
		{
			return false;
		}
		int num = -1;
		foreach (var item in world.Backend.Log.Where(((byte Addr, SmbusOp Op) entry) => entry.Addr == 119 && entry.Op.Write))
		{
			(byte, SmbusOp) current = item;
			int num2 = EneDram.PointerOf(in current.Item2);
			if (num2 >= 0)
			{
				num = num2;
				continue;
			}
			bool flag = current.Item2.Command != 1;
			if (!flag)
			{
				bool flag2 = (uint)(num - 33016) <= 1u;
				flag = !flag2;
			}
			if (!flag)
			{
				continue;
			}
			return false;
		}
		return true;
	}

	private static void AddForeignEne(SimSmbusBackend backend, byte address)
	{
		byte[] memory = new byte[65536];
		Encoding.ASCII.GetBytes("UNKNOWN-FOREIGN").CopyTo(memory, 4096);
		int pointer = 0;
		SimSmbusDevice simSmbusDevice = backend.AddDevice(address);
		simSmbusDevice.OnRead = (SmbusOp op) =>
		{
			byte command = op.Command;
			if (command >= 160 && command <= 175)
			{
				return new byte[1] { (byte)(op.Command - 160) };
			}
			return EneDram.IsDataRead(in op) ? new byte[1] { memory[pointer] } : null;
		};
		simSmbusDevice.OnWrite = (SmbusOp op) =>
		{
			int num = EneDram.PointerOf(in op);
			if (num < 0)
			{
				return false;
			}
			pointer = num;
			return true;
		};
	}
}
