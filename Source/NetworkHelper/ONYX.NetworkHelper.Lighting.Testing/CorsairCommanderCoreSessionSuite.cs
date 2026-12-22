using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using ONYX.NetworkHelper.Lighting.Drivers;
using ONYX.NetworkHelper.Lighting.Host;
using ONYX.NetworkHelper.Lighting.Transports;
using ONYX.Rgb;
using ONYX.Rgb.Testing;

namespace ONYX.NetworkHelper.Lighting.Testing;

public sealed class CorsairCommanderCoreSessionSuite : IRgbSelftestSuite
{
	private sealed class FixtureStore : IRgbStateStore
	{
		private RgbStoredState _state = new RgbStoredState(null, Configured: false, RamConsent: false);

		public bool Persistent => true;

		public RgbStoredState Load()
		{
			return _state;
		}

		public void SaveDebounced(RgbStoredState state)
		{
			_state = state;
		}

		public void Flush()
		{
		}
	}

	private sealed class FixtureConflicts : IRgbConflictSource
	{
		internal readonly HashSet<string> Processes = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

		internal bool Complete = true;

		public RgbConflictSnapshot Snapshot()
		{
			return new RgbConflictSnapshot(new HashSet<string>(Processes, StringComparer.OrdinalIgnoreCase), new HashSet<string>(), OpenRgbPort: false, Complete);
		}
	}

	internal sealed class MemoryJournal : ICorsairCoreJournal
	{
		internal CorsairCoreReceipt? Record;

		internal int Saves;

		internal int FailAt = -1;

		internal bool Alive;

		internal bool Pending => Record?.Pending ?? false;

		public CorsairCoreReceipt? Load(string key)
		{
			Record?.Validate(key);
			return Record;
		}

		public void Save(string key, CorsairCoreReceipt record)
		{
			if (++Saves == FailAt)
			{
				throw new IOException("fixture_disk_full");
			}
			record.Validate(key);
			Record = record with
			{
				Original = record.Original?.ToArray()
			};
		}

		public bool OtherOwnerAlive(CorsairCoreReceipt receipt)
		{
			return Alive;
		}
	}

	private sealed class FixtureCipher : ICorsairCoreCipher
	{
		public byte[] Protect(byte[] bytes)
		{
			return new byte[1] { 238 }.Concat(bytes).ToArray();
		}

		public byte[] Unprotect(byte[] bytes)
		{
			if (bytes.Length <= 1 || bytes[0] != 238)
			{
				throw new InvalidDataException("fixture_corrupt_cipher");
			}
			return bytes[1..];
		}
	}

	private sealed class FixtureGuard : ICorsairCommanderCoreGuard, IDisposable
	{
		internal bool Held;

		public bool TryEnter()
		{
			Held = true;
			return true;
		}

		public void Exit()
		{
			Held = false;
		}

		public void Dispose()
		{
			Held = false;
		}
	}

	private sealed class World
	{
		internal readonly FakeClock Clock = new FakeClock(1000000L);

		internal readonly HoldGate Hold = new HoldGate();

		internal readonly MemoryJournal Journal = new MemoryJournal();

		internal readonly HidCandidate Candidate;

		internal readonly CorsairCommanderCoreFamily Family;

		internal readonly RgbDriverContext Context;

		internal FixtureGuard Guard = new FixtureGuard();

		internal SimHidBackend Hid;

		internal HidPort Port;

		internal byte[] Topology = Original.ToArray();

		internal byte[] LastFrame = Array.Empty<byte>();

		internal int Mode = 1;

		internal int Firmware = 11;

		internal int PumpLeds = 29;

		internal int Samples;

		internal int Frames;

		internal int ModeReads;

		internal int TopologyWrites;

		internal int TopologyReads;

		internal bool OwnerClear = true;

		internal bool ValidFrames = true;

		internal bool SafetyOrdering = true;

		internal string Fault = "";

		private byte _endpoint;

		private readonly List<byte> _rgb = new List<byte>();

		private Rgb8[] _expected = Array.Empty<Rgb8>();

		internal World(int input = 97, RgbHost? host = null)
		{
			if (host != null)
			{
				Clock = (FakeClock)host.Clock;
				Hold = host.Hold;
				_expected = Enumerable.Repeat(new Rgb8(1, 3, 7), 45).ToArray();
			}
			Hold.SetPolicy(RgbPolicy.Animate);
			Candidate = new HidCandidate("fixture-core-238", 6940, 3100, 0, 65346, 1, input, 97, 0, "fixture", "");
			Family = new CorsairCommanderCoreFamily(() => Guard = new FixtureGuard(), () => Journal, Clock.Sleep);
			Context = host?.Ctx ?? new RgbDriverContext
			{
				Clock = Clock,
				Hold = Hold,
				Host = RgbHostKind.Helper,
				CorsairOwnershipAllowed = (string _, bool _) => OwnerClear
			};
			Reopen();
		}

		internal void Reopen()
		{
			Port?.Close();
			_endpoint = 0;
			Hid = new SimHidBackend(new RgbTrace(), Candidate);
			Hid.OnOutput = Respond;
			Port = new HidPort(Hid, Family.IdentityPolicy(in Candidate), Hold, Clock, "commander-core:0c1c:238");
		}

		internal CorsairCommanderCoreDevice? Identify()
		{
			return Family.Identify(Port, in Candidate, new RgbPlatformFacts(SmbiosInfo.Empty), Context) as CorsairCommanderCoreDevice;
		}

		internal void Apply(CorsairCommanderCoreDevice device, RgbOutput output)
		{
			_expected = ((output.Kind == RgbOutputKind.Off) ? new Rgb8[45] : output.Frame);
			if (!device.BeginBurst(output))
			{
				return;
			}
			try
			{
				device.Apply(output);
			}
			finally
			{
				device.EndBurst();
			}
		}

		private void Respond(byte[] c)
		{
			if (!Guard.Held)
			{
				throw new InvalidOperationException("fixture_unlocked_io");
			}
			if ((Fault == "rgb-timeout" && c[2] == 7) || (Fault == "identity-read-timeout" && c[2] == 8 && _endpoint == 32))
			{
				return;
			}
			byte[] array = new byte[Candidate.InputLen];
			int num = ((Candidate.InputLen == 97) ? 1 : 0);
			array[num + 1] = c[2];
			int num2 = num + 3;
			if (c[2] == 1)
			{
				if (c[5] == 2)
				{
					SafetyOrdering &= Journal.Pending;
				}
				if (!(Fault == "restore-mode-ignored") || c[5] != 1)
				{
					Mode = c[5];
				}
			}
			if (c[2] == 2)
			{
				if (c[3] == 3)
				{
					array[num2] = (byte)((Fault == "mode") ? 1 : ((byte)Mode));
					ModeReads++;
				}
				else
				{
					array[num2] = 2;
					array[num2 + 1] = (byte)Firmware;
					array[num2 + 2] = 221;
				}
			}
			if (c[2] == 13)
			{
				_endpoint = c[4];
				if (Mode != 2)
				{
					array[num + 2] = 3;
				}
			}
			if (c[2] == 8)
			{
				if (_endpoint == 32)
				{
					array[num2] = 15;
					array[num2 + 2] = 7;
					for (int i = 0; i < 7; i++)
					{
						array[num2 + 3 + i * 4] = (byte)((i < 3) ? 2u : 3u);
						array[num2 + 5 + i * 4] = (byte)((i == 0) ? ((uint)PumpLeds) : ((i < 3) ? 8u : 0u));
					}
				}
				if (_endpoint == 30)
				{
					array[num2] = 13;
					Topology.CopyTo(array, num2 + 2);
					TopologyReads++;
					if (Fault == "snapshot-unstable" && TopologyReads == 2)
					{
						array[num2 + 6] = 4;
					}
					if (Fault == "bad-topology")
					{
						array[num2 + 2] = 8;
					}
				}
				if (_endpoint == 26)
				{
					array[num2] = 9;
					new byte[8] { 7, 7, 7, 7, 1, 1, 1, 1 }.CopyTo(array, num2 + 2);
					if (Fault == "missing")
					{
						array[num2 + 3] = 1;
					}
				}
				if (_endpoint == 23)
				{
					array[num2] = 6;
					array[num2 + 2] = 7;
					int[] array2 = new int[7]
					{
						(Fault == "low-pump") ? 400 : ((Fault == "pump-drop" || (Fault == "initial-drift" && Samples >= 1)) ? 2100 : 2920),
						(Fault == "low-fan1") ? 100 : ((Fault == "fan1-drop") ? 900 : 1680),
						(Fault == "low-fan2") ? 100 : ((Fault == "fan2-drop") ? 900 : 1600),
						0,
						0,
						0,
						0
					};
					for (int j = 0; j < 7; j++)
					{
						BitConverter.GetBytes((ushort)array2[j]).CopyTo(array, num2 + 3 + j * 2);
					}
				}
				if (_endpoint == 33)
				{
					array[num2] = 16;
					array[num2 + 2] = 2;
					BitConverter.GetBytes((ushort)((Fault == "hot") ? 460u : ((Fault == "temp-rise") ? 360u : 330u))).CopyTo(array, num2 + 4);
					Samples++;
				}
			}
			if (c[2] == 6 && _endpoint == 30)
			{
				byte[] array3 = c.AsSpan(10, 15).ToArray();
				TopologyWrites++;
				bool safetyOrdering = SafetyOrdering;
				CorsairCoreReceipt? record = Journal.Record;
				SafetyOrdering = safetyOrdering & ((object)record != null && record.TopologyPending && Journal.Record.Original.SequenceEqual(Original));
				if (array3.SequenceEqual(TestTopology()))
				{
					SafetyOrdering &= Samples >= 3;
				}
				if ((!(Fault == "test-not-applied") || !array3.SequenceEqual(TestTopology())) && (!(Fault == "restore-write-ignored") || !array3.SequenceEqual(Original)))
				{
					Topology = array3;
				}
			}
			if (c[2] == 6 && _endpoint == 34)
			{
				_rgb.Clear();
				_rgb.AddRange(c.Skip(10));
			}
			if (c[2] == 7)
			{
				_rgb.AddRange(c.Skip(4));
				if (Fault == "foreign-owner")
				{
					OwnerClear = false;
				}
			}
			if (c[2] == 5)
			{
				if (_endpoint == 34)
				{
					LastFrame = _rgb.Take(699).ToArray();
					Frames++;
					byte[] array4 = new byte[699];
					for (int k = 0; k < 45; k++)
					{
						int num3 = ((k < 29) ? k : ((k < 37) ? (29 + k - 29) : (63 + k - 37))) * 3;
						array4[num3] = _expected[k].R;
						array4[num3 + 1] = _expected[k].G;
						array4[num3 + 2] = _expected[k].B;
					}
					ValidFrames &= LastFrame.SequenceEqual(array4);
				}
				_endpoint = 0;
			}
			Hid.InputQueue.Enqueue(array);
		}
	}

	private static readonly byte[] Original = Convert.FromHexString("070108010501050000000000000000");

	public string Name => "corsair-238-session";

	public int Order => 46;

	public RgbHostKind Host => RgbHostKind.Helper;

	public void Run(RgbTest t)
	{
		Continuous(t);
		Lifecycle(t);
		ProductHost(t);
		Faults(t);
		Recovery(t);
		Journal(t);
		Policy(t);
	}

	private static void Continuous(RgbTest t)
	{
		int[] array = new int[2] { 96, 97 };
		for (int i = 0; i < array.Length; i++)
		{
			int input = array[i];
			int num = RgbSelftestRunner.Capture.Count("commander_core cooling id=");
			World world = new World(input);
			CorsairCommanderCoreDevice corsairCommanderCoreDevice = world.Identify();
			t.Check("identity/guarded-" + input, corsairCommanderCoreDevice != null && corsairCommanderCoreDevice.Caps.KeepAliveMs == 1000 && !world.Journal.Pending && world.Mode == 1 && world.Hid.OutputLog.Count == 10 && world.TopologyWrites == 0);
			if (corsairCommanderCoreDevice == null)
			{
				continue;
			}
			for (int j = 0; j < 18000; j++)
			{
				world.Clock.Advance(34L);
				world.Apply(corsairCommanderCoreDevice, Frame((byte)(j % 255)));
			}
			string row = "continuous/ten-minutes-30fps-" + input;
			int ok;
			if (corsairCommanderCoreDevice.Health == DeviceHealthState.Active && world.Frames == 18000 && world.ValidFrames && world.Samples >= 600 && world.ModeReads >= 600 && world.Journal.Pending && world.TopologyWrites == 1)
			{
				int num2 = RgbSelftestRunner.Capture.Count("commander_core cooling id=") - num;
				ok = ((num2 >= 20 && num2 <= 22) ? 1 : 0);
			}
			else
			{
				ok = 0;
			}
			t.Check(row, (byte)ok != 0, "frames=" + world.Frames + " samples=" + world.Samples + " health=" + corsairCommanderCoreDevice.Health.ToString() + " sensor_logs=" + (RgbSelftestRunner.Capture.Count("commander_core cooling id=") - num));
			int frames = world.Frames;
			int samples = world.Samples;
			for (int k = 0; k < 300; k++)
			{
				world.Clock.Advance(1000L);
				world.Apply(corsairCommanderCoreDevice, Frame(149));
			}
			t.Check("continuous/five-minutes-static-keeps-rgb-and-sensors-" + input, world.Frames == frames + 300 && world.Samples == samples + 300 && world.ValidFrames && world.TopologyWrites == 1);
			for (int l = 0; l < 60; l++)
			{
				world.Clock.Advance(1000L);
				world.Apply(corsairCommanderCoreDevice, new RgbOutput
				{
					Kind = RgbOutputKind.Off,
					Revision = 2L
				});
			}
			t.Check("continuous/off-remains-monitored-" + input, world.LastFrame.All((byte b) => b == 0) && world.Mode == 2 && world.Samples == samples + 360);
			t.Check("continuous/snapshot-before-every-config-write-" + input, world.SafetyOrdering && world.Hid.OutputLog.All((byte[] p) => p.Length == 97) && world.Hid.OutputLog.Where((byte[] p) => p[2] == 13).All((byte[] p) =>
			{
				switch (p[4])
				{
				case 23:
				case 26:
				case 30:
				case 32:
				case 33:
				case 34:
					return true;
				default:
					return false;
				}
			}));
			t.Check("restore/exact-original-and-hardware-" + input, corsairCommanderCoreDevice.RestoreOwnedState() && world.Topology.SequenceEqual(Original) && world.Mode == 1 && !world.Journal.Pending && world.TopologyWrites == 2);
			int callCount = world.Hid.CallCount;
			corsairCommanderCoreDevice.Close();
			corsairCommanderCoreDevice.Close();
			t.Check("restore/close-zero-io-" + input, world.Hid.CallCount == callCount && world.Hid.Disposed && !world.Guard.Held);
		}
	}

	private static void Lifecycle(RgbTest t)
	{
		RgbPolicy[] array = new RgbPolicy[2]
		{
			RgbPolicy.HoldGame,
			RgbPolicy.HoldNoLease
		};
		for (int i = 0; i < array.Length; i++)
		{
			RgbPolicy policy = array[i];
			World world = new World();
			CorsairCommanderCoreDevice corsairCommanderCoreDevice = world.Identify();
			world.Apply(corsairCommanderCoreDevice, Frame(1));
			world.Hold.SetPolicy(policy);
			world.Clock.Advance(1000L);
			world.Apply(corsairCommanderCoreDevice, Frame(2));
			t.Check("hold/restore-" + policy, !world.Journal.Pending && world.Topology.SequenceEqual(Original) && world.Mode == 1);
			int callCount = world.Hid.CallCount;
			world.Apply(corsairCommanderCoreDevice, Frame(2));
			t.Check("hold/does-not-invent-revision-" + policy, callCount == world.Hid.CallCount && !corsairCommanderCoreDevice.BeginBurst(1L));
			t.Check("hold/cleared-restoration-idempotent-" + policy, corsairCommanderCoreDevice.RestoreOwnedState() && callCount == world.Hid.CallCount);
			world.Hold.SetPolicy(RgbPolicy.Animate);
			world.Clock.Advance(1000L);
			corsairCommanderCoreDevice.Reinit(RgbReinitReason.GameEdge);
			world.Apply(corsairCommanderCoreDevice, Frame(3));
			t.Check("hold/resume-new-snapshot-" + policy, world.Journal.Pending && world.Mode == 2 && world.Samples == 6 && world.SafetyOrdering);
			RgbHostLane rgbHostLane = new RgbHostLane("fixture", world.Clock, world.Hold, threaded: false);
			RgbHostDevice rgbHostDevice = new RgbHostDevice(corsairCommanderCoreDevice, rgbHostLane, world.Clock);
			t.Check("host/restore-before-close-" + policy, rgbHostDevice.RestoreBeforeClose() && !world.Journal.Pending && world.Mode == 1);
			int callCount2 = world.Hid.CallCount;
			rgbHostDevice.Close();
			t.Check("host/close-zero-io-" + policy, world.Hid.CallCount == callCount2);
			rgbHostLane.Dispose();
		}
		string[] array2 = new string[3] { "yielded", "removed", "unknown" };
		foreach (string text in array2)
		{
			World world2 = new World();
			CorsairCommanderCoreDevice corsairCommanderCoreDevice2 = world2.Identify();
			world2.Apply(corsairCommanderCoreDevice2, Frame(1));
			RgbHostLane rgbHostLane2 = new RgbHostLane("fixture", world2.Clock, world2.Hold, threaded: false);
			RgbHostDevice rgbHostDevice2 = new RgbHostDevice(corsairCommanderCoreDevice2, rgbHostLane2, world2.Clock)
			{
				Yielded = (text == "yielded"),
				Removed = (text == "removed"),
				OwnershipHold = ((text == "unknown") ? "ownership_unknown" : null)
			};
			int callCount3 = world2.Hid.CallCount;
			t.Check("host/no-restore-with-" + text, !rgbHostDevice2.RestoreBeforeClose() && callCount3 == world2.Hid.CallCount && world2.Journal.Pending);
			rgbHostDevice2.Close();
			rgbHostLane2.Dispose();
		}
		World world3 = new World();
		CorsairCommanderCoreDevice corsairCommanderCoreDevice3 = world3.Identify();
		world3.Apply(corsairCommanderCoreDevice3, Frame(1));
		int callCount4 = world3.Hid.CallCount;
		corsairCommanderCoreDevice3.Reinit(RgbReinitReason.ReOwn);
		t.Check("reown/reinit-zero-io", callCount4 == world3.Hid.CallCount && world3.Journal.Pending);
		world3.Clock.Advance(1000L);
		world3.Apply(corsairCommanderCoreDevice3, Frame(2));
		t.Check("reown/restores-before-reacquiring", corsairCommanderCoreDevice3.TakeFrameOutcome() == RgbFrameOutcome.Deferred && world3.Mode == 1 && !world3.Journal.Pending);
		world3.Clock.Advance(1000L);
		world3.Apply(corsairCommanderCoreDevice3, Frame(2));
		t.Check("reown/fresh-acquisition", world3.Mode == 2 && world3.Journal.Pending && world3.Samples == 6 && world3.SafetyOrdering);
		corsairCommanderCoreDevice3.RestoreOwnedState();
		corsairCommanderCoreDevice3.Close();
	}

	private static void ProductHost(RgbTest t)
	{
		string[] array = new string[6] { "normal", "icue", "unknown", "native-unsettled", "sleep-on", "sleep-off" };
		foreach (string text in array)
		{
			FakeClock fakeClock = new FakeClock(1000000L);
			FixtureConflicts fixtureConflicts = new FixtureConflicts();
			RgbNativeIoState rgbNativeIoState = new RgbNativeIoState();
			RgbHost rgbHost = RgbHost.CreateForTest(new RgbHostDeps
			{
				Clock = fakeClock,
				Store = new FixtureStore(),
				Conflicts = fixtureConflicts,
				NativeIoState = rgbNativeIoState,
				Smbios = () => SmbiosInfo.Empty,
				Every = (Action _) => (IDisposable?)null
			});
			World world = new World(97, rgbHost);
			CorsairCommanderCoreDevice corsairCommanderCoreDevice = world.Identify();
			RgbHostDevice dev = new RgbHostDevice(corsairCommanderCoreDevice, rgbHost.HidLane, fakeClock, null, world.Port, world.Candidate.Path);
			rgbHost.Engine.EnqueueRegister(dev, null, null);
			rgbHost.Engine.StepForTest();
			rgbHost.Status(new RgbLeaseDto
			{
				Game = false,
				GpuBusy = false
			});
			RgbSceneDto dto = new RgbSceneDto
			{
				On = true,
				SleepOff = (text != "sleep-off"),
				Looks = new Dictionary<string, RgbLookDto> { ["all"] = new RgbLookDto
				{
					Fx = "static",
					Color = "#112233",
					Bright = 100,
					Speed = 50
				} }
			};
			rgbHost.Apply(dto, out RgbStatusDto _, out string _);
			rgbHost.PumpForTest();
			t.Check("product-host/acquired-" + text, world.Journal.Pending && world.Mode == 2 && world.Frames > 0 && world.ValidFrames, "pending=" + world.Journal.Pending + " mode=" + world.Mode + " frames=" + world.Frames + " valid=" + world.ValidFrames + " health=" + corsairCommanderCoreDevice.Health.ToString() + " rgb=" + Convert.ToHexString(world.LastFrame.Take(12).ToArray()));
			if (text == "normal")
			{
				int frames = world.Frames;
				int samples = world.Samples;
				for (int num = 0; num < 120; num++)
				{
					fakeClock.Advance(1000L);
					rgbHost.Status(new RgbLeaseDto
					{
						Game = false
					});
					rgbHost.PumpForTest();
				}
				t.Check("product-host/static-cadence-two-minutes", world.Frames >= frames + 119 && world.Samples >= samples + 119 && world.ValidFrames && world.TopologyWrites == 1);
			}
			if (text.StartsWith("sleep", StringComparison.Ordinal))
			{
				fakeClock.Advance(1000L);
				rgbHost.Engine.Suspend();
				t.Check("product-host/suspend-restores-" + text, rgbHost.Engine.Suspended && !world.Journal.Pending && world.Mode == 1 && world.Topology.SequenceEqual(Original));
				fakeClock.Advance(1000L);
				rgbHost.Engine.EnqueueResume();
				rgbHost.PumpForTest();
				fakeClock.Advance(3000L);
				rgbHost.Status(new RgbLeaseDto
				{
					Game = false
				});
				rgbHost.PumpForTest();
				t.Check("product-host/resume-clears-release-request-" + text, !rgbHost.Engine.Suspended && world.Journal.Pending && world.Mode == 2 && corsairCommanderCoreDevice.Health == DeviceHealthState.Active, "pending=" + world.Journal.Pending + " mode=" + world.Mode + " frames=" + world.Frames + " health=" + corsairCommanderCoreDevice.Health);
			}
			if (text == "icue")
			{
				fixtureConflicts.Processes.Add("iCUE");
			}
			if (text == "unknown")
			{
				fixtureConflicts.Complete = false;
			}
			if (text == "native-unsettled")
			{
				rgbNativeIoState.MarkUnsettled();
			}
			int callCount = world.Hid.CallCount;
			rgbHost.Stop();
			bool flag;
			switch (text)
			{
			case "icue":
			case "unknown":
			case "native-unsettled":
				flag = true;
				break;
			default:
				flag = false;
				break;
			}
			if (flag)
			{
				t.Check("product-host/stop-no-io-" + text, world.Hid.CallCount == callCount && world.Journal.Pending && world.Hid.Disposed == (text != "native-unsettled"));
			}
			else
			{
				t.Check("product-host/stop-restores-" + text, !world.Journal.Pending && world.Mode == 1 && world.Topology.SequenceEqual(Original) && world.Hid.Disposed);
			}
			int callCount2 = world.Hid.CallCount;
			rgbHost.Stop();
			t.Check("product-host/stop-idempotent-" + text, callCount2 == world.Hid.CallCount);
		}
	}

	private static void Faults(RgbTest t)
	{
		string[] array = new string[6] { "missing", "low-pump", "low-fan1", "low-fan2", "hot", "initial-drift" };
		foreach (string text in array)
		{
			World world = new World();
			CorsairCommanderCoreDevice corsairCommanderCoreDevice = world.Identify();
			world.Fault = text;
			world.Apply(corsairCommanderCoreDevice, Frame(1));
			t.Check("admission/reject-before-rgb-" + text, world.Frames == 0 && world.TopologyWrites == 0 && world.Mode == 1 && !world.Journal.Pending && corsairCommanderCoreDevice.Health == DeviceHealthState.Disabled);
			corsairCommanderCoreDevice.Close();
		}
		World world2 = new World();
		world2.Fault = "identity-read-timeout";
		t.Check("identity/uncertain-read-never-guesses-close", world2.Identify() == null && world2.Journal.Pending && world2.Hid.OutputLog.Count == 4 && world2.Mode == 2);
		array = new string[11]
		{
			"missing", "low-pump", "low-fan1", "low-fan2", "hot", "pump-drop", "fan1-drop", "fan2-drop", "temp-rise", "mode",
			"stale"
		};
		foreach (string text2 in array)
		{
			World world3 = new World();
			CorsairCommanderCoreDevice corsairCommanderCoreDevice2 = world3.Identify();
			world3.Apply(corsairCommanderCoreDevice2, Frame(1));
			int frames = world3.Frames;
			world3.Fault = text2;
			world3.Clock.Advance((text2 == "stale") ? 5001 : 1000);
			world3.Apply(corsairCommanderCoreDevice2, Frame(2));
			t.Check("guard/" + text2, corsairCommanderCoreDevice2.Health == DeviceHealthState.Disabled && world3.Frames == frames && world3.Mode == 1 && !world3.Journal.Pending && world3.Topology.SequenceEqual(Original));
			int callCount = world3.Hid.CallCount;
			corsairCommanderCoreDevice2.Reinit(RgbReinitReason.Resume);
			world3.Apply(corsairCommanderCoreDevice2, Frame(3));
			corsairCommanderCoreDevice2.Close();
			t.Check("guard/latched-" + text2, world3.Hid.CallCount == callCount);
		}
		array = new string[3] { "intent", "snapshot", "topology-intent" };
		foreach (string text3 in array)
		{
			World world4 = new World();
			CorsairCommanderCoreDevice corsairCommanderCoreDevice3 = world4.Identify();
			world4.Journal.FailAt = world4.Journal.Saves + ((text3 == "intent") ? 1 : ((text3 == "snapshot") ? 2 : 3));
			world4.Apply(corsairCommanderCoreDevice3, Frame(1));
			t.Check("journal/failure-before-" + text3, corsairCommanderCoreDevice3.Health == DeviceHealthState.Disabled && world4.TopologyWrites == 0 && world4.Frames == 0 && world4.Mode == 1 && !world4.Journal.Pending);
			corsairCommanderCoreDevice3.Close();
		}
		array = new string[3] { "snapshot-unstable", "bad-topology", "test-not-applied" };
		foreach (string text4 in array)
		{
			World world5 = new World();
			CorsairCommanderCoreDevice corsairCommanderCoreDevice4 = world5.Identify();
			world5.Fault = text4;
			world5.Apply(corsairCommanderCoreDevice4, Frame(1));
			t.Check("acquire/reject-" + text4, corsairCommanderCoreDevice4.Health == DeviceHealthState.Disabled && world5.Frames == 0 && world5.Mode == 1 && !world5.Journal.Pending);
			corsairCommanderCoreDevice4.Close();
		}
		array = new string[5] { "rgb-timeout", "foreign-owner", "restore-write-ignored", "restore-mode-ignored", "clear-save-failure" };
		foreach (string text5 in array)
		{
			World world6 = new World();
			CorsairCommanderCoreDevice corsairCommanderCoreDevice5 = world6.Identify();
			world6.Apply(corsairCommanderCoreDevice5, Frame(1));
			world6.Clock.Advance(1000L);
			world6.Fault = text5;
			if (text5 == "clear-save-failure")
			{
				world6.Journal.FailAt = world6.Journal.Saves + 1;
			}
			if ((text5 == "rgb-timeout" || text5 == "foreign-owner") ? true : false)
			{
				world6.Apply(corsairCommanderCoreDevice5, Frame(2));
			}
			int callCount2 = world6.Hid.CallCount;
			bool flag = corsairCommanderCoreDevice5.RestoreOwnedState();
			string row = "pending/" + text5;
			bool flag2 = !flag && world6.Journal.Pending;
			if (flag2)
			{
				bool flag3 = ((text5 == "rgb-timeout" || text5 == "foreign-owner") ? true : false);
				flag2 = !flag3 || callCount2 == world6.Hid.CallCount;
			}
			t.Check(row, flag2);
			if (text5 == "restore-write-ignored")
			{
				t.Check("pending/topology-mismatch-still-exits-software-mode", world6.Mode == 1 && world6.Journal.Pending);
			}
			int callCount3 = world6.Hid.CallCount;
			corsairCommanderCoreDevice5.Close();
			t.Check("pending/close-zero-io-" + text5, callCount3 == world6.Hid.CallCount && world6.Journal.Pending);
		}
		World world7 = new World();
		CorsairCommanderCoreDevice corsairCommanderCoreDevice6 = world7.Identify();
		world7.Apply(corsairCommanderCoreDevice6, Frame(1));
		world7.Topology[4] = 4;
		int topologyWrites = world7.TopologyWrites;
		t.Check("restore/foreign-configuration-preserved", !corsairCommanderCoreDevice6.RestoreOwnedState() && world7.TopologyWrites == topologyWrites && world7.Journal.Pending && world7.Topology[4] == 4 && world7.Mode == 1);
		corsairCommanderCoreDevice6.Close();
	}

	private static void Recovery(RgbTest t)
	{
		World world = new World();
		world.Journal.Record = Receipt(CorsairCoreReceipt.Key(world.Candidate.Path));
		world.Topology = TestTopology();
		t.Check("recovery/first-pass-waits-before-wake", world.Identify() == null && world.Family.LastIdentifyRetryable && world.Hid.OutputLog.Count == 1 && world.Journal.Pending);
		world.Clock.Advance(34999L);
		world.Reopen();
		t.Check("recovery/still-waits-before-35s", world.Identify() == null && world.Hid.OutputLog.Count == 1);
		world.Clock.Advance(1L);
		world.Reopen();
		CorsairCommanderCoreDevice corsairCommanderCoreDevice = world.Identify();
		t.Check("recovery/exact-identity-after-watchdog", corsairCommanderCoreDevice != null && world.Journal.Pending);
		if (corsairCommanderCoreDevice != null)
		{
			world.Apply(corsairCommanderCoreDevice, Frame(1));
			t.Check("recovery/separate-restore-burst", world.Mode == 1 && !world.Journal.Pending && world.Topology.SequenceEqual(Original) && world.Frames == 0 && corsairCommanderCoreDevice.TakeFrameOutcome() == RgbFrameOutcome.Deferred);
			world.Clock.Advance(1000L);
			world.Apply(corsairCommanderCoreDevice, Frame(1));
			t.Check("recovery/fresh-baseline-after-restoration", world.Frames == 1 && world.Journal.Pending && world.Samples == 3 && world.SafetyOrdering);
			corsairCommanderCoreDevice.RestoreOwnedState();
			corsairCommanderCoreDevice.Close();
		}
		string[] array = new string[4] { "alive", "firmware", "leds", "changed-topology" };
		foreach (string text in array)
		{
			World world2 = new World();
			world2.Journal.Record = Receipt(CorsairCoreReceipt.Key(world2.Candidate.Path));
			world2.Topology = TestTopology();
			world2.Journal.Alive = text == "alive";
			if (text == "firmware")
			{
				world2.Firmware = 12;
			}
			if (text == "leds")
			{
				world2.PumpLeds = 24;
			}
			world2.Identify();
			world2.Clock.Advance(35000L);
			world2.Reopen();
			CorsairCommanderCoreDevice corsairCommanderCoreDevice2 = world2.Identify();
			if (text == "changed-topology")
			{
				world2.Topology[4] = 4;
				if (corsairCommanderCoreDevice2 != null)
				{
					world2.Apply(corsairCommanderCoreDevice2, Frame(1));
				}
			}
			t.Check("recovery/refuse-" + text, world2.Journal.Pending && world2.TopologyWrites == 0 && world2.Frames == 0 && ((!(text == "changed-topology")) ? (corsairCommanderCoreDevice2 == null) : (corsairCommanderCoreDevice2 != null && corsairCommanderCoreDevice2.Health == DeviceHealthState.Disabled)));
			corsairCommanderCoreDevice2?.Close();
		}
	}

	private static void Journal(RgbTest t)
	{
		string key = CorsairCoreReceipt.Key("fixture-core-238");
		MemFileOps memFileOps = new MemFileOps();
		FixtureCipher fixtureCipher = new FixtureCipher();
		CorsairCoreJournal store = new CorsairCoreJournal(memFileOps, fixtureCipher);
		CorsairCoreReceipt receipt = Receipt(key);
		PropertyInfo[] properties = typeof(CorsairCoreReceipt).GetProperties();
		t.Check("storage/schema-keys-pinned-for-obfuscation", properties.Count((PropertyInfo p) => p.IsDefined(typeof(JsonPropertyNameAttribute), inherit: false)) == 9 && properties.Count((PropertyInfo p) => p.IsDefined(typeof(JsonIgnoreAttribute), inherit: false)) == 1);
		store.Save(key, receipt);
		CorsairCoreReceipt? corsairCoreReceipt = store.Load(key);
		t.Check("storage/authenticated-roundtrip", (object)corsairCoreReceipt != null && corsairCoreReceipt.Original?.SequenceEqual(Original) == true && memFileOps.Writes == 1);
		string text = memFileOps.Files.Keys.Single();
		string text2 = memFileOps.Files[text];
		memFileOps.Put(text, Convert.ToBase64String(new byte[2] { 0, 1 }));
		t.Throws<InvalidDataException>("storage/corrupt-ciphertext-refused", () =>
		{
			store.Load(key);
		});
		string[] array = new string[5] { "duplicate", "unknown", "wrong-key", "invalid-topology", "pending-without-original" };
		foreach (string text3 in array)
		{
			string text4 = JsonSerializer.Serialize(text3 switch
			{
				"pending-without-original" => receipt with
				{
					Original = null
				}, 
				"invalid-topology" => receipt with
				{
					Original = new byte[15]
				}, 
				"wrong-key" => receipt with
				{
					DeviceKey = new string('a', 64)
				}, 
				_ => receipt, 
			});
			if (text3 == "duplicate")
			{
				string text5 = text4;
				text4 = text5.Substring(0, text5.Length - 1) + ",\"Version\":1}";
			}
			if (text3 == "unknown")
			{
				string text5 = text4;
				text4 = text5.Substring(0, text5.Length - 1) + ",\"Injected\":true}";
			}
			memFileOps.Put(text, Convert.ToBase64String(fixtureCipher.Protect(Encoding.UTF8.GetBytes(text4))));
			t.Throws<InvalidDataException>("storage/reject-" + text3, () =>
			{
				store.Load(key);
			});
		}
		memFileOps.Put(text, text2);
		memFileOps.FailWrites = true;
		t.Throws<IOException>("storage/write-failure-not-cleared", () =>
		{
			store.Save(key, receipt with
			{
				ModePending = false,
				TopologyPending = false
			});
		});
		t.Check("storage/previous-receipt-retained", store.Load(key)?.Pending ?? false);
		CorsairCoreJournal insecure = new CorsairCoreJournal(new MemFileOps
		{
			SecureOk = false
		}, fixtureCipher);
		t.Throws<IOException>("storage/unsecured-directory-refused", () =>
		{
			insecure.Load(key);
		});
	}

	private static void Policy(RgbTest t)
	{
		CorsairCommanderCorePolicy policy = new CorsairCommanderCorePolicy(active: true, null, ticket238: true);
		t.Check("policy/read-topology-before-authorization", Allows(CorsairCommanderCoreProtocol.Open(30)) && Allows(CorsairCommanderCoreProtocol.ReadLeds()));
		t.Check("policy/no-write-before-snapshot", !Allows(CorsairCommanderCoreProtocol.Topology()) && !Allows(CorsairCommanderCoreProtocol.Topology(Original)));
		Allows(CorsairCommanderCoreProtocol.CloseEndpoint());
		policy.AuthorizeOriginal(Original);
		t.Check("policy/exact-original-only", Allows(CorsairCommanderCoreProtocol.Open(30)) && !Allows(CorsairCommanderCoreProtocol.Topology(Original.Select((byte b, int i) => (byte)((i != 4) ? b : 4)).ToArray())) && Allows(CorsairCommanderCoreProtocol.Topology(Original)));
		Allows(CorsairCommanderCoreProtocol.CloseEndpoint());
		byte[] array = new byte[5] { 24, 25, 27, 29, 35 };
		for (int num = 0; num < array.Length; num++)
		{
			byte endpoint = array[num];
			t.Check("policy/no-cooling-write-endpoint-" + endpoint, !Allows(CorsairCommanderCoreProtocol.Open(endpoint)));
		}
		bool Allows(byte[] p)
		{
			HidRateClass rate;
			string reason;
			return policy.Allows(HidReportKind.Output, p, out rate, out reason);
		}
	}

	private static CorsairCoreReceipt Receipt(string key)
	{
		return new CorsairCoreReceipt(1, key, "2.11.221", new string('c', 32), 999999, 1L, Original.ToArray(), ModePending: true, TopologyPending: true);
	}

	private static byte[] TestTopology()
	{
		return Convert.FromHexString("070108010601060106010601060106");
	}

	private static RgbOutput Frame(byte n)
	{
		return new RgbOutput
		{
			Kind = RgbOutputKind.Frame,
			Revision = 1L,
			Frame = (from i in Enumerable.Range(0, 45)
				select new Rgb8(n, (byte)(i + 1), (byte)(45 - i))).ToArray()
		};
	}
}
