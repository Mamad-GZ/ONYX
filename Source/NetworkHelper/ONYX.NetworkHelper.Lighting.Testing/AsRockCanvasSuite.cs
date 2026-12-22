using System;
using System.Collections.Generic;
using System.Linq;
using ONYX.NetworkHelper.Lighting.Drivers;
using ONYX.Rgb;
using ONYX.Rgb.Testing;

namespace ONYX.NetworkHelper.Lighting.Testing;

public sealed class AsRockCanvasSuite : IRgbSelftestSuite
{
	private sealed class World
	{
		internal readonly FakeClock Clock = new FakeClock(1000000L);

		internal readonly HoldGate Hold = new HoldGate();

		internal readonly SimHidBackend Backend;

		internal readonly HidPort Port;

		private readonly HidCandidate _candidate;

		private readonly AsRockPolychromeUsbFamily _family = new AsRockPolychromeUsbFamily();

		internal byte Mode = 15;

		internal byte Swap;

		internal bool UnstableMode;

		internal bool CanvasAck = true;

		private int _modeReads;

		private static readonly byte[] Counts = new byte[8] { 1, 30, 4, 3, 30, 30, 30, 2 };

		internal World(int input)
		{
			World world = this;
			_candidate = new HidCandidate("fixture-asrock-canvas", 9934, 418, 0, 65280, 1, input, 65, 0, "", "");
			Hold.SetPolicy(RgbPolicy.Animate);
			Backend = new SimHidBackend(new RgbTrace(), _candidate);
			Port = new HidPort(Backend, _family.IdentityPolicy(in _candidate), Hold, Clock, "asrock-canvas:fixture");
			Backend.OnOutput = (byte[] p) =>
			{
				if (p[1] != 16 || world.CanvasAck)
				{
					byte[] array = new byte[input];
					int num = ((input == 65) ? 1 : 0);
					array[num + 1] = p[1];
					array[num + 3] = p[3];
					if (p[1] == 20)
					{
						((p[3] == 2) ? Counts : new byte[1] { (byte)((p[3] == 3) ? world.Swap : 141) }).CopyTo(array, num + 4);
					}
					else if (p[1] == 17)
					{
						array[num + 4] = (byte)((world.UnstableMode && ++world._modeReads == 2) ? 1 : world.Mode);
					}
					else
					{
						array[num + 4] = p[4];
					}
					world.Backend.InputQueue.Enqueue(array);
				}
			};
		}

		internal IRgbDevice? Identify()
		{
			return _family.Identify(Port, in _candidate, new RgbPlatformFacts(SimSmbios.Build("ASRock", "canvas-fixture")), new RgbDriverContext
			{
				Clock = Clock,
				Hold = Hold,
				Host = RgbHostKind.Helper
			});
		}

		internal void Apply(IRgbDevice d, RgbOutput output)
		{
			if (!d.Port.BeginBurst(output))
			{
				return;
			}
			try
			{
				d.Apply(output);
			}
			finally
			{
				d.Port.EndBurst();
			}
		}
	}

	public string Name => "asrock-canvas";

	public int Order => 38;

	public RgbHostKind Host => RgbHostKind.Helper;

	public void Run(RgbTest t)
	{
		int[] array = new int[2] { 64, 65 };
		long at;
		for (int i = 0; i < array.Length; i++)
		{
			int input = array[i];
			World world = new World(input);
			AsRockPolychromeCanvasDevice asRockPolychromeCanvasDevice = world.Identify() as AsRockPolychromeCanvasDevice;
			t.Check("identity/current-direct-twice-" + input, asRockPolychromeCanvasDevice != null && world.Port.Promoted && world.Backend.OutputLog.Count == 14 && world.Backend.OutputLog.All((byte[] p) =>
			{
				byte b2 = p[1];
				return (b2 == 17 || b2 == 20) ? true : false;
			}));
			if (asRockPolychromeCanvasDevice != null)
			{
				Rgb8[] frame = (from num3 in Enumerable.Range(1, 10)
					select new Rgb8((byte)num3, 161, 178)).ToArray();
				RgbOutput output = new RgbOutput
				{
					Kind = RgbOutputKind.Frame,
					Frame = frame,
					Revision = 1L
				};
				world.Backend.OutputLog.Clear();
				world.Apply(asRockPolychromeCanvasDevice, output);
				byte[] array2 = world.Backend.OutputLog.Single();
				t.Check("wire/fixed-header-grb-and-tail-" + input, Convert.ToHexString(array2.AsSpan(0, 12)) == "001000FFE30000FF00A101B2" && array2[36] == 161 && array2[37] == 10 && array2[38] == 178 && array2.AsSpan(39, 25).ToArray().All((byte b2) => b2 == 0) && array2[64] == 101);
				t.Check("outcome/complete-then-consumed-" + input, asRockPolychromeCanvasDevice.TakeFrameOutcome() == RgbFrameOutcome.CompletedChanged && asRockPolychromeCanvasDevice.TakeFrameOutcome() == RgbFrameOutcome.Unknown);
				int callCount = world.Backend.CallCount;
				world.Apply(asRockPolychromeCanvasDevice, output);
				t.Check("cache/unchanged-no-io-" + input, world.Backend.CallCount == callCount && asRockPolychromeCanvasDevice.TakeFrameOutcome() == RgbFrameOutcome.CompletedUnchanged);
				asRockPolychromeCanvasDevice.Reinit(RgbReinitReason.Resume);
				world.Mode = 1;
				world.Backend.OutputLog.Clear();
				world.Apply(asRockPolychromeCanvasDevice, output);
				t.Check("resume/changed-mode-never-colour-" + input, world.Backend.OutputLog.All((byte[] p) =>
				{
					byte b2 = p[1];
					return (b2 == 17 || b2 == 20) ? true : false;
				}) && asRockPolychromeCanvasDevice.TakeFrameOutcome() == RgbFrameOutcome.Failed);
				world.Mode = 227;
				world.Clock.Advance(1100L);
				world.Backend.OutputLog.Clear();
				world.Apply(asRockPolychromeCanvasDevice, output);
				string row = "resume/recheck-before-canvas-" + input;
				int ok;
				if (world.Backend.OutputLog.Count == 15 && world.Backend.OutputLog.Take(14).All((byte[] p) =>
				{
					byte b2 = p[1];
					return (b2 == 17 || b2 == 20) ? true : false;
				}))
				{
					List<byte[]> outputLog = world.Backend.OutputLog;
					ok = ((outputLog[outputLog.Count - 1][4] == 227) ? 1 : 0);
				}
				else
				{
					ok = 0;
				}
				t.Check(row, (byte)ok != 0);
				world.Clock.Advance(1100L);
				world.Backend.OutputLog.Clear();
				world.Apply(asRockPolychromeCanvasDevice, new RgbOutput
				{
					Kind = RgbOutputKind.Off,
					Revision = 2L
				});
				t.Check("off/black-without-native-config-save-" + input, world.Backend.OutputLog.Single().AsSpan(9, 54).ToArray()
					.All((byte b2) => b2 == 0));
				asRockPolychromeCanvasDevice.Close();
				RecheckDeferrals(t, input, limited: false);
				RecheckDeferrals(t, input, limited: true);
				World world2 = new World(input);
				AsRockPolychromeCanvasDevice asRockPolychromeCanvasDevice2 = (AsRockPolychromeCanvasDevice)world2.Identify();
				asRockPolychromeCanvasDevice2.Reinit(RgbReinitReason.Resume);
				world2.Backend.OnOutput = (byte[] _) =>
				{
				};
				world2.Backend.OutputLog.Clear();
				for (int num = 0; num < 3; num++)
				{
					world2.Apply(asRockPolychromeCanvasDevice2, output);
					world2.Clock.Advance(1100L);
				}
				t.Check("resume/real-query-timeouts-still-lose-device-" + input, asRockPolychromeCanvasDevice2.Health == DeviceHealthState.Lost && !asRockPolychromeCanvasDevice2.TakeFrameDrop(out at) && world2.Backend.OutputLog.All((byte[] p) => p[1] == 20));
			}
		}
		byte[] array3 = new byte[5] { 0, 1, 14, 226, 255 };
		for (int i = 0; i < array3.Length; i++)
		{
			byte mode = array3[i];
			World world3 = new World(65)
			{
				Mode = mode
			};
			t.Check("fallback/unknown-or-native-mode-" + mode.ToString("X2"), world3.Identify() is AsRockPolychromeUsbDevice && world3.Backend.OutputLog.All((byte[] p) =>
			{
				byte b2 = p[1];
				return (b2 == 17 || b2 == 20) ? true : false;
			}));
		}
		World world4 = new World(65)
		{
			Swap = 4
		};
		t.Check("fallback/rg-swap-never-reconfigured", world4.Identify() is AsRockPolychromeUsbDevice && world4.Backend.OutputLog.All((byte[] p) => p[1] == 20));
		World world5 = new World(65)
		{
			UnstableMode = true
		};
		t.Check("fallback/mode-changed-between-reads", world5.Identify() is AsRockPolychromeUsbDevice);
		byte[][] array4 = AsRockPolychromeCanvas.Packets(new AsRockPolychromeUsbZone[1]
		{
			new AsRockPolychromeUsbZone(2, 40, RgSwap: false)
		}, Enumerable.Repeat(new Rgb8(1, 2, 3), 40).ToArray());
		t.Check("chunks/initial-54-next-57-exact-boundary", array4.Length == 3 && array4[0][4] == 227 && array4[1][4] == 228 && array4[2][4] == 228 && array4[2].AsSpan(5, 9).ToArray().SequenceEqual(new byte[9] { 2, 1, 3, 2, 1, 3, 2, 1, 3 }) && array4[2].AsSpan(14, 50).ToArray().All((byte b2) => b2 == 0));
		AsRockPolychromeCanvasPolicy policy = new AsRockPolychromeCanvasPolicy(40);
		t.Check("policy/continuation-without-first-denied", !Allow(policy, array4[1]));
		t.Check("policy/bounded-complete-sequence", array4.All((byte[] p) => Allow(policy, p)) && !Allow(policy, array4[1]));
		array3 = new byte[3] { 18, 21, 164 };
		for (int i = 0; i < array3.Length; i++)
		{
			byte b = array3[i];
			byte[] array5 = new byte[65];
			array5[1] = b;
			t.Check("policy/no-save-config-init-" + b.ToString("X2"), !Allow(policy, array5));
		}
		byte[] array6 = array4[^1].ToArray();
		array6[63] = 1;
		policy = new AsRockPolychromeCanvasPolicy(40);
		Allow(policy, array4[0]);
		Allow(policy, array4[1]);
		t.Check("policy/nonzero-final-padding-denied", !Allow(policy, array6) && Allow(policy, array4[^1]));
		World world6 = new World(65);
		AsRockPolychromeCanvasDevice asRockPolychromeCanvasDevice3 = (AsRockPolychromeCanvasDevice)world6.Identify();
		world6.CanvasAck = false;
		for (int num2 = 0; num2 < 3; num2++)
		{
			world6.Apply(asRockPolychromeCanvasDevice3, new RgbOutput
			{
				Kind = RgbOutputKind.Frame,
				Frame = new Rgb8[10],
				Revision = 1L
			});
			world6.Clock.Advance(1100L);
		}
		t.Check("failure/no-ack-no-cache-bounded", asRockPolychromeCanvasDevice3.Health == DeviceHealthState.Lost && !asRockPolychromeCanvasDevice3.TakeFrameDrop(out at));
	}

	private static void RecheckDeferrals(RgbTest t, int input, bool limited)
	{
		World w = new World(input);
		AsRockPolychromeCanvasDevice asRockPolychromeCanvasDevice = (AsRockPolychromeCanvasDevice)w.Identify();
		RgbOutput output = new RgbOutput
		{
			Kind = RgbOutputKind.Frame,
			Frame = Enumerable.Repeat(new Rgb8(1, 2, 3), 10).ToArray(),
			Revision = 1L
		};
		w.Apply(asRockPolychromeCanvasDevice, output);
		asRockPolychromeCanvasDevice.TakeFrameOutcome();
		asRockPolychromeCanvasDevice.Reinit(RgbReinitReason.Resume);
		Action<byte[]> onOutput = w.Backend.OnOutput;
		w.Backend.OutputLog.Clear();
		w.Backend.OnOutput = (byte[] written) =>
		{
			if (limited)
			{
				for (int i = 0; i < 256; i++)
				{
					w.Port.ReadMatching(new byte[input], (ReadOnlySpan<byte> _) => false, 0, 1, out var _);
				}
			}
			else
			{
				w.Port.EndBurst();
				w.Hold.SetPolicy(RgbPolicy.HoldGame);
			}
		};
		bool flag = true;
		bool flag2 = true;
		for (int num = 0; num < 3; num++)
		{
			w.Hold.SetPolicy(RgbPolicy.Animate);
			w.Clock.Advance(300L);
			w.Apply(asRockPolychromeCanvasDevice, output);
			flag &= asRockPolychromeCanvasDevice.TakeFrameDrop(out var at) && at == w.Clock.NowMs + 250;
			flag2 &= asRockPolychromeCanvasDevice.TakeFrameOutcome() == (RgbFrameOutcome)(limited ? 4 : 5);
		}
		string text = (limited ? "rate-limited" : "held");
		t.Check("resume/" + text + "-repeated-recheck-keeps-active-" + input, (flag & flag2) && asRockPolychromeCanvasDevice.Health == DeviceHealthState.Active && w.Backend.OutputLog.Count == 3 && w.Backend.OutputLog.All((byte[] p) => p[1] == 20));
		w.Backend.OnOutput = onOutput;
		w.Hold.SetPolicy(RgbPolicy.Animate);
		w.Clock.Advance(300L);
		w.Backend.OutputLog.Clear();
		w.Apply(asRockPolychromeCanvasDevice, output);
		string row = "resume/" + text + "-rechecks-all-before-colour-and-recovers-" + input;
		int ok;
		if (asRockPolychromeCanvasDevice.Health == DeviceHealthState.Active && w.Backend.OutputLog.Count == 15 && w.Backend.OutputLog.Take(14).All((byte[] p) =>
		{
			byte b = p[1];
			return (b == 17 || b == 20) ? true : false;
		}))
		{
			List<byte[]> outputLog = w.Backend.OutputLog;
			if (outputLog[outputLog.Count - 1][4] == 227 && asRockPolychromeCanvasDevice.TakeFrameOutcome() == RgbFrameOutcome.CompletedChanged)
			{
				ok = ((!asRockPolychromeCanvasDevice.TakeFrameDrop(out var _)) ? 1 : 0);
				goto IL_030a;
			}
		}
		ok = 0;
		goto IL_030a;
		IL_030a:
		t.Check(row, (byte)ok != 0);
		int callCount = w.Backend.CallCount;
		w.Apply(asRockPolychromeCanvasDevice, output);
		t.Check("resume/" + text + "-shadow-only-after-complete-" + input, callCount == w.Backend.CallCount && asRockPolychromeCanvasDevice.TakeFrameOutcome() == RgbFrameOutcome.CompletedUnchanged);
		asRockPolychromeCanvasDevice.Close();
	}

	private static bool Allow(HidReportPolicy p, byte[] packet)
	{
		HidRateClass rate;
		string reason;
		return p.Allows(HidReportKind.Output, packet, out rate, out reason);
	}
}
