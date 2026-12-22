using System;
using System.Collections.Generic;
using System.Linq;
using ONYX.NetworkHelper.Lighting.Drivers;
using ONYX.Rgb;
using ONYX.Rgb.Testing;

namespace ONYX.NetworkHelper.Lighting.Testing;

public sealed class CorsairCommanderCoreSuite : IRgbSelftestSuite
{
	private sealed class CaptureSink : IRgbLogSink
	{
		internal readonly List<string> Lines = new List<string>();

		public void Line(string text)
		{
			Lines.Add(text);
		}
	}

	private sealed class FakeGuard : ICorsairCommanderCoreGuard, IDisposable
	{
		public bool Available = true;

		public bool Held;

		public bool Disposed;

		public bool TryEnter()
		{
			if (Disposed || !Available)
			{
				return false;
			}
			if (Held)
			{
				throw new InvalidOperationException("nested guard");
			}
			Held = true;
			return true;
		}

		public void Exit()
		{
			Held = false;
		}

		public void Dispose()
		{
			Exit();
			Disposed = true;
		}
	}

	private sealed class World
	{
		internal readonly FakeClock Clock = new FakeClock(1000000L);

		internal readonly HoldGate Hold = new HoldGate();

		internal readonly FakeGuard Guard = new FakeGuard();

		internal readonly HidCandidate Candidate;

		internal readonly SimHidBackend Hid;

		internal readonly HidPort Port;

		internal readonly CorsairCommanderCoreFamily Family;

		internal readonly RgbDriverContext Context;

		internal string Failure = "";

		internal int GuardCreations;

		internal int LedReads;

		internal int CommandDelayMs;

		internal int TopologyRejectedAsleep;

		internal int WakeBeforeTopology;

		internal bool Sleeping = true;

		internal int Pump = 29;

		internal World(int input, ushort pid = 3100, int output = 97, int pump = 29)
		{
			Hold.SetPolicy(RgbPolicy.Animate);
			Pump = pump;
			Candidate = new HidCandidate("fixture-core", 6940, pid, 0, 65346, 1, input, output, 0, "fixture", "");
			Hid = new SimHidBackend(new RgbTrace(), Candidate);
			Family = new CorsairCommanderCoreFamily(() =>
			{
				GuardCreations++;
				return Guard;
			}, () => new CorsairCommanderCoreSessionSuite.MemoryJournal(), Clock.Sleep);
			Port = new HidPort(Hid, Family.IdentityPolicy(in Candidate), Hold, Clock, "commander-core:0c1c:0");
			Context = new RgbDriverContext
			{
				Clock = Clock,
				Hold = Hold,
				Host = RgbHostKind.Helper
			};
			Hid.OnOutput = Respond;
		}

		internal CorsairCommanderCoreDevice? Identify()
		{
			if (Failure == "noise")
			{
				for (int i = 0; i < 4; i++)
				{
					Hid.InputQueue.Enqueue(new byte[Candidate.InputLen]);
				}
			}
			return Family.Identify(Port, in Candidate, new RgbPlatformFacts(SmbiosInfo.Empty), Context) as CorsairCommanderCoreDevice;
		}

		internal void Apply(CorsairCommanderCoreDevice d, RgbOutput output)
		{
			if (!d.BeginBurst(output.Revision))
			{
				return;
			}
			try
			{
				d.Apply(output);
			}
			finally
			{
				d.EndBurst();
			}
		}

		private void Respond(byte[] command)
		{
			if (!Guard.Held)
			{
				throw new InvalidOperationException("Protocol exchange without shared guard");
			}
			Clock.Advance(CommandDelayMs);
			bool flag = Failure == "timeout" || (Failure == "ledtimeout" && command[2] == 8) || (Failure == "opentimeout" && command[2] == 13);
			if (!flag)
			{
				string failure = Failure;
				bool flag2 = ((failure == "closetimeout" || failure == "badtype-close-timeout") ? true : false);
				flag = flag2 && command[2] == 5;
			}
			if (flag || (Failure == "releasetimeout" && command[2] == 1 && command[5] == 1))
			{
				return;
			}
			byte[] array = new byte[Candidate.InputLen];
			int num = ((Candidate.InputLen == Candidate.OutputLen) ? 1 : 0);
			array[num + 1] = ((Failure == "wrongcommand") ? byte.MaxValue : command[2]);
			array[num + 2] = ((Failure == "error") ? ((byte)1) : ((byte)0));
			if (command[2] == 1)
			{
				if (Failure == "apply-wake" && command[5] == 2)
				{
					array[num + 2] = 3;
				}
				else
				{
					Sleeping = command[5] == 1;
				}
			}
			if (command[2] == 13 && command[4] == 30)
			{
				if (Sleeping)
				{
					array[num + 2] = 3;
					TopologyRejectedAsleep++;
				}
				else
				{
					WakeBeforeTopology++;
				}
			}
			int num2 = num + 3;
			if (command[2] == 2)
			{
				array[num2] = (byte)((Failure == "v1") ? 1 : ((Failure == "v3") ? 3 : ((Failure == "allff") ? byte.MaxValue : 2)));
				array[num2 + 1] = 10;
				array[num2 + 2] = 219;
			}
			if (command[2] == 8)
			{
				LedReads++;
				byte[] array2 = array;
				int num3 = num2;
				string failure = Failure;
				flag = ((failure == "badtype" || failure == "badtype-close-timeout") ? true : false);
				array2[num3] = (byte)(flag ? 16 : 15);
				array[num2 + 2] = (byte)((Failure == "channels") ? 8 : 7);
				for (int i = 0; i < 7; i++)
				{
					int num4 = ((i == 0) ? Pump : ((i <= 2) ? 8 : 0));
					if (Failure == "pump" && i == 0)
					{
						num4 = 23;
					}
					if (Failure == "count" && i == 1)
					{
						num4 = 35;
					}
					if (Failure == "unstable" && i == 1 && LedReads == 2)
					{
						num4 = 12;
					}
					array[num2 + 3 + i * 4] = (byte)((Failure == "mode") ? 1 : ((num4 == 0) ? 3 : 2));
					array[num2 + 5 + i * 4] = (byte)num4;
				}
			}
			Hid.InputQueue.Enqueue((Failure == "truncated") ? array.Take(6).ToArray() : array);
		}
	}

	public string Name => "corsair-commander-core";

	public int Order => 45;

	public RgbHostKind Host => RgbHostKind.Helper;

	public void Run(RgbTest t)
	{
		CollectionGates(t);
		Profiles(t);
		int[] array = new int[2] { 96, 97 };
		for (int i = 0; i < array.Length; i++)
		{
			int input = array[i];
			World world = new World(input, 3100);
			CorsairCommanderCoreDevice corsairCommanderCoreDevice = world.Identify();
			t.Check("identity/report-" + input, corsairCommanderCoreDevice != null && world.Port.Promoted && world.Hid.OutputLog.Count == 9 && corsairCommanderCoreDevice.Zones.Select((RgbZone z) => z.LedCount).SequenceEqual(new int[3] { 29, 8, 8 }) && !world.Guard.Held);
			t.Check("identity/no-rgb-or-cooling-" + input, world.Hid.OutputLog.All((byte[] p) =>
			{
				byte b = p[2];
				bool flag = (uint)(b - 6) <= 1u;
				return !flag;
			}) && world.Hid.OutputLog.Where((byte[] p) => p[2] == 13).All((byte[] p) => p[4] == 32));
			corsairCommanderCoreDevice?.Close();
		}
		string[] array2 = new string[14]
		{
			"v1", "v3", "allff", "badtype", "channels", "pump", "count", "mode", "unstable", "error",
			"wrongcommand", "truncated", "timeout", "noise"
		};
		foreach (string text in array2)
		{
			World world2 = new World(97, 3100)
			{
				Failure = text
			};
			CorsairCommanderCoreDevice corsairCommanderCoreDevice2 = world2.Identify();
			t.Check("reject/" + text, corsairCommanderCoreDevice2 == null && !world2.Port.Promoted && world2.Guard.Disposed && !world2.Guard.Held && world2.Hid.OutputLog.All((byte[] p) =>
			{
				byte b = p[2];
				bool flag = (uint)(b - 6) <= 1u;
				return !flag;
			}) && world2.Hid.CallCount <= 35);
		}
		World world3 = new World(97, 3100);
		world3.Guard.Available = false;
		t.Check("identity/mutex-busy-no-io-retryable", world3.Identify() == null && world3.Family.LastIdentifyRetryable && world3.Hid.CallCount == 0 && world3.Guard.Disposed);
		Cleanup(t);
		Policy(t);
		Frame(t);
		Lifecycle(t);
	}

	private static void Profiles(RgbTest t)
	{
		ushort[] array = new ushort[6] { 3100, 3122, 3101, 3132, 3133, 3134 };
		int[] array2;
		int i;
		for (i = 0; i < array.Length; i++)
		{
			ushort num = array[i];
			array2 = new int[2] { 24, 29 };
			for (int j = 0; j < array2.Length; j++)
			{
				int num2 = array2[j];
				int length = ((num == 3122) ? 65 : 97);
				World world = new World(length, num, length, num2);
				CorsairCommanderCoreDevice corsairCommanderCoreDevice = world.Identify();
				t.Check("profile/identity-" + num.ToString("X4") + "-" + num2, corsairCommanderCoreDevice != null && world.Port.Promoted && corsairCommanderCoreDevice.Zones.Sum((RgbZone z) => z.LedCount) == num2 + 16 && world.Hid.OutputLog.All((byte[] p) => p.Length == length));
				if (corsairCommanderCoreDevice != null)
				{
					Rgb8[] frame = (from num4 in Enumerable.Range(0, num2 + 16)
						select new Rgb8((byte)(num4 + 1), 2, 3)).ToArray();
					world.Apply(corsairCommanderCoreDevice, new RgbOutput
					{
						Kind = RgbOutputKind.Frame,
						Revision = 1L,
						Frame = frame
					});
					byte[][] array3 = world.Hid.OutputLog.Skip(14).ToArray();
					byte[] array4 = ((array3.Length >= 2) ? array3[1].Skip(10).Concat(array3.Skip(2).SkipLast(1).SelectMany((byte[] p) => p.Skip(4))).Take(699)
						.ToArray() : Array.Empty<byte>());
					t.Check("profile/wire-" + num.ToString("X4") + "-" + num2, array4.Length == 699 && array4[0] == 1 && array4[num2 * 3] == num2 + 1 && array4[(num2 + 34) * 3] == num2 + 9 && array4.Skip((num2 + 204) * 3).All((byte b) => b == 0) && corsairCommanderCoreDevice.TakeFrameOutcome() == RgbFrameOutcome.CompletedChanged && corsairCommanderCoreDevice.TakeFrameOutcome() == RgbFrameOutcome.Unknown);
					corsairCommanderCoreDevice.Close();
				}
			}
		}
		array2 = new int[4] { 64, 97, 385, 1025 };
		for (i = 0; i < array2.Length; i++)
		{
			int num3 = array2[i];
			World world2 = new World(num3, 3122, num3);
			t.Check("profile/no-guessed-v3-size-" + num3, world2.Identify() == null && world2.Hid.CallCount == 0);
		}
		CorsairCommanderCoreProfile.For(3122);
		byte[] array5 = new byte[65];
		array5[1] = 0;
		array5[2] = 2;
		t.Check("profile/reply-no-cross-size", CorsairCommanderCoreProtocol.TryReply(array5, 2, out i, out var status, 65) && !CorsairCommanderCoreProtocol.TryReply(array5, 2, out i, out status));
	}

	private static void Cleanup(RgbTest t)
	{
		string[] array = new string[3] { "badtype", "ledtimeout", "unstable" };
		string row;
		int ok;
		for (int i = 0; i < array.Length; t.Check(row, (byte)ok != 0), i++)
		{
			string text = array[i];
			World world = new World(97, 3100)
			{
				Failure = text
			};
			row = "cleanup/known-endpoint-" + text;
			if (world.Identify() == null)
			{
				List<byte[]> outputLog = world.Hid.OutputLog;
				if (outputLog[outputLog.Count - 2][2] == 5)
				{
					List<byte[]> outputLog2 = world.Hid.OutputLog;
					if (outputLog2[outputLog2.Count - 1].SequenceEqual(CorsairCommanderCoreProtocol.Mode(software: false)) && !world.Guard.Held && world.Guard.Disposed)
					{
						ok = ((world.Hid.OutputLog.Count <= 9) ? 1 : 0);
						continue;
					}
				}
			}
			ok = 0;
		}
		array = new string[3] { "opentimeout", "closetimeout", "releasetimeout" };
		foreach (string text2 in array)
		{
			World world2 = new World(97, 3100)
			{
				Failure = text2
			};
			CorsairCommanderCoreDevice corsairCommanderCoreDevice = world2.Identify();
			List<byte[]> outputLog3 = world2.Hid.OutputLog;
			byte[] array2 = outputLog3[outputLog3.Count - 1];
			t.Check("cleanup/no-uncertain-retry-" + text2, corsairCommanderCoreDevice == null && world2.Guard.Disposed && !world2.Guard.Held && array2[2] == ((text2 == "opentimeout") ? 13 : ((!(text2 == "closetimeout")) ? 1 : 5)) && world2.Hid.OutputLog.Count == ((text2 == "opentimeout") ? 3 : ((text2 == "closetimeout") ? 5 : 9)));
		}
		World world3 = new World(97, 3100)
		{
			Failure = "badtype-close-timeout"
		};
		int ok2;
		if (world3.Identify() == null && world3.Hid.OutputLog.Count == 5)
		{
			List<byte[]> outputLog4 = world3.Hid.OutputLog;
			if (outputLog4[outputLog4.Count - 1][2] == 5 && world3.Guard.Disposed)
			{
				ok2 = ((!world3.Guard.Held) ? 1 : 0);
				goto IL_0273;
			}
		}
		ok2 = 0;
		goto IL_0273;
		IL_0273:
		t.Check("cleanup/no-release-after-failed-cleanup-close", (byte)ok2 != 0);
	}

	private static void CollectionGates(RgbTest t)
	{
		World original = new World(97, 3100);
		HidCandidate c = original.Candidate;
		t.Check("collection/exact-core", original.Family.AcceptsCollection(in c));
		bool flag = new HidCandidate[11]
		{
			c with
			{
				Vid = 6941
			},
			c with
			{
				Pid = 3114
			},
			c with
			{
				Pid = 3122
			},
			c with
			{
				Pid = 3102
			},
			c with
			{
				Interface = 1
			},
			c with
			{
				Interface = -1
			},
			c with
			{
				UsagePage = 65347
			},
			c with
			{
				Usage = 2
			},
			c with
			{
				OutputLen = 1025
			},
			c with
			{
				OutputLen = 65
			},
			c with
			{
				InputLen = 95
			}
		}.All((HidCandidate bad) => !original.Family.AcceptsCollection(in bad) && original.Family.Identify(original.Port, in bad, new RgbPlatformFacts(SmbiosInfo.Empty), original.Context) == null);
		t.Check("collection/others-never-open-guard-or-report", flag && original.GuardCreations == 0 && original.Hid.CallCount == 0);
	}

	private static bool Allow(CorsairCommanderCorePolicy p, byte[] report)
	{
		HidRateClass rate;
		string reason;
		return p.Allows(HidReportKind.Output, report, out rate, out reason);
	}

	private static void Policy(RgbTest t)
	{
		CorsairCommanderCorePolicy p = new CorsairCommanderCorePolicy(active: false);
		t.Check("policy/identity-only", Allow(p, CorsairCommanderCoreProtocol.Firmware()) && !Allow(p, CorsairCommanderCoreProtocol.Open(34)) && !Allow(p, CorsairCommanderCoreProtocol.Topology()));
		byte[] array = new byte[8] { 23, 26, 33, 96, 97, 98, 0, 255 };
		for (int i = 0; i < array.Length; i++)
		{
			byte endpoint = array[i];
			t.Check("policy/no-cooling-or-arbitrary-" + endpoint.ToString("X2"), !Allow(new CorsairCommanderCorePolicy(active: true), CorsairCommanderCoreProtocol.Open(endpoint)));
		}
		CorsairCommanderCorePolicy p2 = new CorsairCommanderCorePolicy(active: true);
		t.Check("policy/continuation-needs-rgb-start", !Allow(p2, CorsairCommanderCoreProtocol.Command(7, 0, 1, 2, 3)));
		t.Check("policy/topology-exact", Allow(p2, CorsairCommanderCoreProtocol.Open(30)) && Allow(p2, CorsairCommanderCoreProtocol.Topology()) && Allow(p2, CorsairCommanderCoreProtocol.CloseEndpoint()));
		byte[] array2 = CorsairCommanderCoreProtocol.Topology();
		array2[12] = 9;
		t.Check("policy/topology-other-pump-rejected", Allow(p2, CorsairCommanderCoreProtocol.Open(30)) && !Allow(p2, array2));
		t.Check("policy/no-feature-or-persistent-property", !p2.Allows(HidReportKind.FeatureSet, CorsairCommanderCoreProtocol.Firmware(), out HidRateClass _, out string _) && !Allow(new CorsairCommanderCorePolicy(active: true), CorsairCommanderCoreProtocol.Command(1, 4, 255, 3)));
		p2 = new CorsairCommanderCorePolicy(active: true);
		byte[][] array3 = CorsairCommanderCoreProtocol.FramePackets(new int[7] { 29, 8, 8, 0, 0, 0, 0 }, new Rgb8[45]);
		t.Check("policy/full-rgb-sequence-positive", array3.All((byte[] x) => Allow(p2, x)));
		p2 = new CorsairCommanderCorePolicy(active: true);
		Allow(p2, array3[0]);
		Allow(p2, array3[1]);
		t.Check("policy/no-close-partial-frame", !Allow(p2, CorsairCommanderCoreProtocol.CloseEndpoint()));
		foreach (byte[] item in array3.Skip(2).SkipLast(2))
		{
			Allow(p2, item);
		}
		byte[] array4 = array3[^2].ToArray();
		array4[^1] = 1;
		t.Check("policy/last-packet-padding-zero", !Allow(p2, array4) && Allow(p2, array3[^2]) && Allow(p2, array3[^1]));
	}

	private static void Frame(RgbTest t)
	{
		int[] array = new int[7] { 29, 8, 0, 12, 0, 0, 34 };
		Rgb8[] array2 = (from i in Enumerable.Range(0, array.Sum())
			select new Rgb8((byte)(i + 1), 2, 3)).ToArray();
		byte[][] array3 = CorsairCommanderCoreProtocol.FramePackets(array, array2);
		byte[] array4 = array3[1].Skip(10).Concat(array3.Skip(2).SkipLast(1).SelectMany((byte[] p) => p.Skip(4))).Take(699)
			.ToArray();
		t.Check("frame/fixed-size-bounded-chunks", array3.Length == 10 && array3.All((byte[] p) => p.Length == 97) && array3[1][4] == 189 && array3[1][5] == 2 && array4.Length == 699);
		t.Check("frame/pump-fan-wire-stride", array4[0] == 1 && array4[87] == 30 && array4[291] == 38 && array4[597] == 50);
		t.Check("frame/disconnected-and-padding-black", array4.Skip(111).Take(180).All((byte x) => x == 0));
	}

	private static void Lifecycle(RgbTest t)
	{
		World world = new World(97, 3100);
		CorsairCommanderCoreDevice corsairCommanderCoreDevice = world.Identify();
		RgbOutput output = new RgbOutput
		{
			Kind = RgbOutputKind.Frame,
			Revision = 1L,
			Frame = Enumerable.Repeat(new Rgb8(1, 2, 3), 45).ToArray()
		};
		world.Apply(corsairCommanderCoreDevice, output);
		t.Check("apply/rgb-topology-then-data", world.Hid.OutputLog.Count == 24 && corsairCommanderCoreDevice.Health == DeviceHealthState.Active && world.Hid.OutputLog[9].SequenceEqual(CorsairCommanderCoreProtocol.Mode(software: true)) && world.Hid.OutputLog[10][4] == 30 && world.Hid.OutputLog[14][4] == 34);
		t.Check("apply/wake-before-open-and-after-topology", world.Hid.OutputLog.Count > 13 && world.Hid.OutputLog[13].SequenceEqual(CorsairCommanderCoreProtocol.Mode(software: true)) && world.TopologyRejectedAsleep == 0 && world.WakeBeforeTopology == 1);
		int callCount = world.Hid.CallCount;
		world.Apply(corsairCommanderCoreDevice, output);
		t.Eq("apply/unchanged-no-traffic-before-keepalive", callCount, world.Hid.CallCount);
		world.Clock.Advance(5000L);
		int count = world.Hid.OutputLog.Count;
		world.Apply(corsairCommanderCoreDevice, output);
		int ok;
		if (world.Hid.OutputLog.Count == count + 11 && world.Hid.OutputLog[count][2] == 2 && world.Hid.OutputLog[count + 1][4] == 34)
		{
			List<byte[]> outputLog = world.Hid.OutputLog;
			ok = ((outputLog[outputLog.Count - 1][2] == 5) ? 1 : 0);
		}
		else
		{
			ok = 0;
		}
		t.Check("keepalive/firmware-and-cached-rgb-watchdog", (byte)ok != 0);
		callCount = world.Hid.CallCount;
		corsairCommanderCoreDevice.Reinit(RgbReinitReason.ReOwn);
		t.Eq("reinit/no-io", callCount, world.Hid.CallCount);
		world.Clock.Advance(100L);
		world.Apply(corsairCommanderCoreDevice, output);
		t.Eq("reinit/full-rgb-reacquisition", count + 11 + 15, world.Hid.OutputLog.Count);
		RgbOutput output2 = new RgbOutput
		{
			Kind = RgbOutputKind.Off,
			Revision = 2L
		};
		world.Clock.Advance(100L);
		count = world.Hid.OutputLog.Count;
		world.Apply(corsairCommanderCoreDevice, output2);
		t.Check("off/black-frame-no-sleep-or-cooling", world.Hid.OutputLog.Count == count + 10 && (from p in world.Hid.OutputLog.Skip(count)
			where p[2] == 7
			select p).All((byte[] p) => p.Skip(4).All((byte b) => b == 0)));
		world.Clock.Advance(5000L);
		count = world.Hid.OutputLog.Count;
		world.Apply(corsairCommanderCoreDevice, output2);
		int ok2;
		if (world.Hid.OutputLog.Count == count + 11 && world.Hid.OutputLog[count][2] == 2)
		{
			List<byte[]> outputLog2 = world.Hid.OutputLog;
			if (outputLog2[outputLog2.Count - 1][2] == 5)
			{
				ok2 = ((from p in world.Hid.OutputLog.Skip(count)
					where p[2] == 7
					select p).All((byte[] p) => p.Skip(4).All((byte b) => b == 0)) ? 1 : 0);
				goto IL_03f6;
			}
		}
		ok2 = 0;
		goto IL_03f6;
		IL_03f6:
		t.Check("off/black-maintenance-recommits-black", (byte)ok2 != 0);
		callCount = world.Hid.CallCount;
		corsairCommanderCoreDevice.Close();
		corsairCommanderCoreDevice.Close();
		world.Apply(corsairCommanderCoreDevice, output);
		t.Check("close/no-io-no-background-thread", world.Hid.CallCount == callCount && world.Guard.Disposed && world.Hid.Disposed);
		World world2 = new World(97, 3100);
		CorsairCommanderCoreDevice corsairCommanderCoreDevice2 = world2.Identify();
		world2.Failure = "error";
		world2.Apply(corsairCommanderCoreDevice2, output);
		callCount = world2.Hid.CallCount;
		corsairCommanderCoreDevice2.Reinit(RgbReinitReason.Takeover);
		world2.Clock.Advance(6000L);
		world2.Apply(corsairCommanderCoreDevice2, output);
		t.Check("failure/response-error-latched", corsairCommanderCoreDevice2.Health == DeviceHealthState.Disabled && world2.Hid.CallCount == callCount && !world2.Guard.Held);
		corsairCommanderCoreDevice2.Close();
		World world3 = new World(97, 3100);
		CorsairCommanderCoreDevice corsairCommanderCoreDevice3 = world3.Identify();
		world3.Failure = "apply-wake";
		int count2 = world3.Hid.OutputLog.Count;
		world3.Apply(corsairCommanderCoreDevice3, output);
		int ok3;
		if (corsairCommanderCoreDevice3.Health == DeviceHealthState.Disabled && world3.Hid.OutputLog.Count == count2 + 1)
		{
			List<byte[]> outputLog3 = world3.Hid.OutputLog;
			ok3 = (outputLog3[outputLog3.Count - 1].SequenceEqual(CorsairCommanderCoreProtocol.Mode(software: true)) ? 1 : 0);
		}
		else
		{
			ok3 = 0;
		}
		t.Check("apply/rejected-wake-never-opens-or-writes", (byte)ok3 != 0);
		callCount = world3.Hid.CallCount;
		corsairCommanderCoreDevice3.Reinit(RgbReinitReason.ReOwn);
		world3.Apply(corsairCommanderCoreDevice3, output);
		t.Check("apply/rejected-wake-remains-session-latched", world3.Hid.CallCount == callCount && !world3.Guard.Held);
		corsairCommanderCoreDevice3.Close();
		World world4 = new World(97, 3100);
		CorsairCommanderCoreDevice corsairCommanderCoreDevice4 = world4.Identify();
		world4.Guard.Available = false;
		callCount = world4.Hid.CallCount;
		world4.Apply(corsairCommanderCoreDevice4, output);
		t.Check("mutex/no-io-bounded-retry", callCount == world4.Hid.CallCount && corsairCommanderCoreDevice4.TakeFrameDrop(out var retryAtMs) && retryAtMs == world4.Clock.NowMs + 500);
		for (int num = 0; num < 7; num++)
		{
			world4.Clock.Advance(500L);
			world4.Apply(corsairCommanderCoreDevice4, output);
		}
		t.Check("mutex/wait-limit-latched", corsairCommanderCoreDevice4.Health == DeviceHealthState.Disabled && world4.Hid.CallCount == callCount);
		corsairCommanderCoreDevice4.Close();
		World world5 = new World(97, 3100);
		CorsairCommanderCoreDevice corsairCommanderCoreDevice5 = world5.Identify();
		world5.CommandDelayMs = 10;
		long nowMs = world5.Clock.NowMs;
		CaptureSink captureSink = new CaptureSink();
		IRgbLogSink sink = RgbLog.Sink;
		try
		{
			RgbLog.Sink = captureSink;
			world5.Apply(corsairCommanderCoreDevice5, output);
			t.Check("timing/actual-frame-and-transactions", captureSink.Lines.Any((string line) => line.Contains("operation=frame completed=True elapsed_ms=150") && line.Contains("transactions=15 transaction_ms=150 max_transaction_ms=10")));
			long nowMs2 = world5.Clock.NowMs;
			world5.Clock.Advance(nowMs + 5000 - world5.Clock.NowMs);
			callCount = world5.Hid.CallCount;
			world5.Apply(corsairCommanderCoreDevice5, output);
			t.Check("keepalive/completion-deadline-no-early-query", world5.Hid.CallCount == callCount && corsairCommanderCoreDevice5.TakeFrameDrop(out var retryAtMs2) && retryAtMs2 == nowMs2 + 5000);
			world5.Clock.Advance(nowMs2 + 5000 - world5.Clock.NowMs);
			count = world5.Hid.OutputLog.Count;
			world5.Apply(corsairCommanderCoreDevice5, output);
			t.Check("keepalive/completion-deadline-recommit", world5.Hid.OutputLog.Count == count + 11 && world5.Hid.OutputLog[count][2] == 2 && !corsairCommanderCoreDevice5.TakeFrameDrop(out var _));
			t.Eq("timing/bounded-summary", 1, Enumerable.Count(captureSink.Lines, (string line) => line.Contains("commander_core timing")));
		}
		finally
		{
			RgbLog.Sink = sink;
			corsairCommanderCoreDevice5.Close();
		}
	}
}
