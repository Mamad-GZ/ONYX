using System;
using System.Collections.Generic;
using System.Linq;
using ONYX.NetworkHelper.Lighting.Drivers;
using ONYX.NetworkHelper.Lighting.Host;
using ONYX.NetworkHelper.Lighting.Transports;
using ONYX.Rgb;
using ONYX.Rgb.Testing;

namespace ONYX.NetworkHelper.Lighting.Testing;

public sealed class AsRockPolychromeUsbSuite : IRgbSelftestSuite
{
	private sealed class Fixture
	{
		public readonly FakeClock Clock = new FakeClock(1000000L);

		public readonly HoldGate Hold = new HoldGate();

		public readonly HidCandidate Candidate;

		public readonly SimHidBackend Backend;

		public readonly HidPort Port;

		public readonly AsRockPolychromeUsbFamily Family = new AsRockPolychromeUsbFamily();

		public readonly RgbDriverContext Context;

		public Fixture(int input = 65)
		{
			Fixture fixture = this;
			Candidate = Candidate(input);
			Backend = new SimHidBackend(new RgbTrace(), Candidate);
			Port = new HidPort(Backend, Family.IdentityPolicy(in Candidate), Hold, Clock, "asrock:01a2:0");
			Context = new RgbDriverContext
			{
				Clock = Clock,
				Hold = Hold,
				Host = RgbHostKind.Helper
			};
			Hold.SetPolicy(RgbPolicy.Animate);
			Backend.OnOutput = (byte[] p) =>
			{
				if (p[1] == 20)
				{
					byte[] data = p[3] switch
					{
						2 => Counts, 
						3 => new byte[1] { 4 }, 
						_ => new byte[1] { 141 }, 
					};
					fixture.Backend.InputQueue.Enqueue(Reply(20, p[3], data, input));
				}
				else if (p[1] == 16)
				{
					fixture.Backend.InputQueue.Enqueue(Reply(16, p[3], p[4..10], input));
				}
			};
		}

		public AsRockPolychromeUsbDevice? Identify(string maker = "ASRock")
		{
			return Family.Identify(Port, in Candidate, new RgbPlatformFacts(SimSmbios.Build(maker, "X870 Pro RS WiFi")), Context) as AsRockPolychromeUsbDevice;
		}

		public void Apply(AsRockPolychromeUsbDevice device, RgbOutput output)
		{
			Port.BeginBurst(output.Revision);
			device.Apply(output);
			Port.EndBurst();
			Clock.Advance(1100L);
		}
	}

	private static readonly byte[] Counts = new byte[8] { 1, 30, 80, 80, 30, 30, 30, 80 };

	public string Name => "asrock-polychrome-usb";

	public int Order => 37;

	public RgbHostKind Host => RgbHostKind.Helper;

	private static HidCandidate Candidate(int input = 65)
	{
		return new HidCandidate("\\\\?\\hid#vid_26ce&pid_01a2#fixture", 9934, 418, -1, 65280, 1, input, 65, 0, "{asrock-fixture}", "");
	}

	private static byte[] Reply(byte command, byte selector, byte[] data, int length = 65)
	{
		byte[] array = new byte[length];
		int num = ((length == 64) ? 1 : 2);
		array[num] = command;
		array[num + 2] = selector;
		data.CopyTo(array, num + 3);
		return array;
	}

	public void Run(RgbTest t)
	{
		AsRockPolychromeUsbFamily asRockPolychromeUsbFamily = new AsRockPolychromeUsbFamily();
		HidCandidate c = Candidate();
		t.Check("discovery/exact-device-admitted", HidPathParse.IsAllowedDevice(9934, 418) && !HidPathParse.IsAllowedVid(9934));
		t.Check("discovery/other-products-excluded", !HidPathParse.IsAllowedDevice(9934, 422) && !asRockPolychromeUsbFamily.MatchesIds(9934, ushort.MaxValue));
		int ok;
		if (asRockPolychromeUsbFamily.AcceptsCollection(in c))
		{
			HidCandidate c2 = c with
			{
				Interface = 0
			};
			ok = (asRockPolychromeUsbFamily.AcceptsCollection(in c2) ? 1 : 0);
		}
		else
		{
			ok = 0;
		}
		t.Check("collection/vendor-single-interface", (byte)ok != 0);
		int ok2;
		if (!asRockPolychromeUsbFamily.AcceptsCollection(c with
		{
			Interface = 1
		}))
		{
			HidCandidate c3 = c with
			{
				UsagePage = 1
			};
			if (!asRockPolychromeUsbFamily.AcceptsCollection(in c3))
			{
				ok2 = ((!asRockPolychromeUsbFamily.AcceptsCollection(c with
				{
					OutputLen = 64
				})) ? 1 : 0);
				goto IL_00f6;
			}
		}
		ok2 = 0;
		goto IL_00f6;
		IL_00f6:
		t.Check("collection/wrong-interface-page-caps-refused", (byte)ok2 != 0);
		t.Check("registry/registered", RgbFamilyRegistry.Hid.Any((IHidFamily f) => f is AsRockPolychromeUsbFamily));
		byte[] array = new byte[64];
		array[0] = 20;
		array[2] = 2;
		t.Check("reply/unsupported-prefix-refused", !AsRockPolychromeUsbProtocol.TryPayload(array, 20, 2, 8, out var offset));
		Fixture fixture = new Fixture();
		t.Check("identity/wrong-board-zero-io", fixture.Identify("ASUS") == null && fixture.Backend.CallCount == 0);
		int[] array2 = new int[2] { 64, 65 };
		for (offset = 0; offset < array2.Length; offset++)
		{
			int input = array2[offset];
			Fixture fixture2 = new Fixture(input);
			AsRockPolychromeUsbDevice asRockPolychromeUsbDevice = fixture2.Identify();
			t.Check("identity/valid-normalized-" + input, asRockPolychromeUsbDevice != null && fixture2.Port.Promoted && fixture2.Backend.OutputLog.Count == 6);
			if (asRockPolychromeUsbDevice == null)
			{
				continue;
			}
			t.Check("layout/one-rgb-three-argb-" + input, asRockPolychromeUsbDevice.Zones.Count == 4 && Enumerable.Count(asRockPolychromeUsbDevice.Zones, (RgbZone z) => z.Kind == RgbZoneKind.ArgbHeader) == 3 && asRockPolychromeUsbDevice.Zones[0].Kind == RgbZoneKind.Rgb12vHeader && asRockPolychromeUsbDevice.Zones.All((RgbZone z) => z.Group == RgbGroup.Argb && z.LedCount == 1 && z.MaxLeds == 0));
			t.Check("capabilities/honest-zone-mode-" + input, asRockPolychromeUsbDevice.Caps.Class == RgbClass.UsbZone && asRockPolychromeUsbDevice.Caps.PreferHwForFree && asRockPolychromeUsbDevice.FieldLine.Contains("per_led=0") && asRockPolychromeUsbDevice.FieldLine.Contains("config_writes=0"));
			fixture2.Backend.OutputLog.Clear();
			Rgb8[] frame = new Rgb8[4]
			{
				new Rgb8(18, 52, 86),
				new Rgb8(171, 205, 239),
				Rgb8.Black,
				new Rgb8(1, 2, 3)
			};
			RgbOutput output = new RgbOutput
			{
				Kind = RgbOutputKind.Frame,
				Frame = frame,
				Revision = 1L
			};
			fixture2.Apply(asRockPolychromeUsbDevice, output);
			t.Check("outcome/complete-and-consumed-" + input, asRockPolychromeUsbDevice.TakeFrameOutcome() == RgbFrameOutcome.CompletedChanged && asRockPolychromeUsbDevice.TakeFrameOutcome() == RgbFrameOutcome.Unknown);
			t.Eq("packets/physical-slots-" + input, "0,2,3,7", string.Join(",", fixture2.Backend.OutputLog.Select((byte[] p) => p[3])));
			t.Eq("packets/non-swapped-GRB-" + input, "0010000001341256E0FF", Convert.ToHexString(fixture2.Backend.OutputLog[0][..10]));
			t.Eq("packets/table-swapped-RGB-" + input, "0010000201ABCDEFE0FF", Convert.ToHexString(fixture2.Backend.OutputLog[1][..10]));
			fixture2.Apply(asRockPolychromeUsbDevice, output);
			t.Check("cache/identical-no-io-" + input, fixture2.Backend.OutputLog.Count == 4);
			t.Check("outcome/cache-is-unchanged-" + input, asRockPolychromeUsbDevice.TakeFrameOutcome() == RgbFrameOutcome.CompletedUnchanged);
			RgbOutput output2 = new RgbOutput
			{
				Kind = RgbOutputKind.Off,
				Revision = 2L
			};
			fixture2.Apply(asRockPolychromeUsbDevice, output2);
			t.Check("off/all-present-slots-" + input, fixture2.Backend.OutputLog.Skip(4).Count() == 4 && fixture2.Backend.OutputLog.Skip(4).All((byte[] p) => p[4] == 0 && p[5] == 0 && p[6] == 0 && p[7] == 0));
			asRockPolychromeUsbDevice.Reinit(RgbReinitReason.Resume);
			fixture2.Apply(asRockPolychromeUsbDevice, output2);
			t.Check("resume/cache-invalidated-" + input, fixture2.Backend.OutputLog.Count == 12);
			fixture2.Backend.OutputLog.Clear();
			fixture2.Apply(asRockPolychromeUsbDevice, new RgbOutput
			{
				Kind = RgbOutputKind.Hw,
				Revision = 3L,
				Hw = new RgbHwIntent[4]
				{
					new RgbHwIntent(HwMode.Static, new Rgb8(100, 50, 20), 0, 50),
					new RgbHwIntent(HwMode.Breath, new Rgb8(18, 52, 86), 100, 100),
					new RgbHwIntent(HwMode.Cycle, Rgb8.Black, 50, 100),
					new RgbHwIntent(HwMode.Rainbow, Rgb8.Black, 50, 100)
				}
			});
			t.Eq("native/independent-physical-slots-" + input, "0,2,3,7", string.Join(",", fixture2.Backend.OutputLog.Select((byte[] p) => p[3])));
			t.Eq("native/static-breath-cycle-rainbow-modes-" + input, "1,2,4,14", string.Join(",", fixture2.Backend.OutputLog.Select((byte[] p) => p[4])));
			t.Check("native/speed-and-static-brightness-" + input, fixture2.Backend.OutputLog[0][8] == byte.MaxValue && fixture2.Backend.OutputLog[1][8] == 0 && fixture2.Backend.OutputLog[2][8] == 128 && fixture2.Backend.OutputLog[0][5] == 25 && fixture2.Backend.OutputLog[0][6] == 50 && fixture2.Backend.OutputLog[0][7] == 10);
			fixture2.Backend.OutputLog.Clear();
			fixture2.Apply(asRockPolychromeUsbDevice, new RgbOutput
			{
				Kind = RgbOutputKind.Hw,
				Revision = 4L,
				Hw = Enumerable.Repeat(new RgbHwIntent(HwMode.Rainbow, new Rgb8(byte.MaxValue, byte.MaxValue, byte.MaxValue), 100, 0), 4).ToArray()
			});
			t.Check("native/zero-brightness-turns-every-header-off-" + input, fixture2.Backend.OutputLog.Count == 4 && fixture2.Backend.OutputLog.All((byte[] p) => p[4] == 0 && p[5] == 0 && p[6] == 0 && p[7] == 0));
			t.Check("safety/no-save-config-direct-" + input, fixture2.Backend.OutputLog.All((byte[] p) => p[1] == 16 && p[16] == 0 && p.AsSpan(10).ToArray().All((byte b2) => b2 == 0)));
		}
		Fixture malformed = new Fixture();
		malformed.Backend.OnOutput = (byte[] p) =>
		{
			malformed.Backend.InputQueue.Enqueue(new byte[65]);
		};
		t.Check("identity/malformed-no-promotion-or-colour", malformed.Identify() == null && !malformed.Port.Promoted && malformed.Backend.OutputLog.All((byte[] p) => p[1] == 20));
		Fixture changing = new Fixture();
		int reads = 0;
		changing.Backend.OnOutput = (byte[] p) =>
		{
			byte[] array5 = p[3] switch
			{
				2 => Counts.ToArray(), 
				3 => new byte[1] { 4 }, 
				_ => new byte[1] { 141 }, 
			};
			if (p[3] == 2 && ++reads == 2)
			{
				array5[2] = 81;
			}
			changing.Backend.InputQueue.Enqueue(Reply(20, p[3], array5));
		};
		t.Check("identity/changing-config-no-colour", changing.Identify() == null && !changing.Port.Promoted && changing.Backend.OutputLog.All((byte[] p) => p[1] == 20));
		t.Check("layout/invalid-length-count-presence", !AsRockPolychromeUsbFamily.TryLayout(new byte[7], 0, 1, out AsRockPolychromeUsbZone[] zones, out string reason) && !AsRockPolychromeUsbFamily.TryLayout(new byte[8], 0, 1, out zones, out reason) && !AsRockPolychromeUsbFamily.TryLayout(Counts, 0, 0, out zones, out reason));
		AsRockPolychromeUsbPolicy asRockPolychromeUsbPolicy = new AsRockPolychromeUsbPolicy(new byte[4] { 0, 2, 3, 7 });
		byte[] array3 = new byte[65];
		array3[1] = 18;
		t.Check("policy/save-denied", asRockPolychromeUsbPolicy.IsSaveShaped(HidReportKind.Output, array3) && !asRockPolychromeUsbPolicy.Allows(HidReportKind.Output, array3, out HidRateClass rate, out reason));
		byte[] array4 = AsRockPolychromeUsbProtocol.Colour(1, 1, 224, Rgb8.Black, rgSwap: false);
		t.Check("policy/unavailable-slot-denied", !asRockPolychromeUsbPolicy.Allows(HidReportKind.Output, array4, out rate, out reason));
		array4[3] = 2;
		array4[16] = 1;
		t.Check("policy/broadcast-denied", !asRockPolychromeUsbPolicy.Allows(HidReportKind.Output, array4, out rate, out reason));
		Fixture fixture3 = new Fixture();
		AsRockPolychromeUsbDevice asRockPolychromeUsbDevice2 = fixture3.Identify();
		fixture3.Backend.OutputLog.Clear();
		fixture3.Backend.OnOutput = null;
		RgbOutput output3 = new RgbOutput
		{
			Kind = RgbOutputKind.Frame,
			Frame = new Rgb8[4],
			Revision = 3L
		};
		long num = fixture3.Clock.NowMs + 1000;
		fixture3.Apply(asRockPolychromeUsbDevice2, output3);
		bool flag = asRockPolychromeUsbDevice2.TakeFrameDrop(out var retryAtMs);
		t.Check("failure/no-cache-after-missing-ack", ((fixture3.Backend.OutputLog.Count == 1) & flag) && retryAtMs == num, "sent=" + fixture3.Backend.OutputLog.Count + " drop=" + flag + " at=" + retryAtMs + " health=" + asRockPolychromeUsbDevice2.Health);
		fixture3.Apply(asRockPolychromeUsbDevice2, output3);
		fixture3.Apply(asRockPolychromeUsbDevice2, output3);
		bool flag2 = asRockPolychromeUsbDevice2.TakeFrameDrop(out var retryAtMs2);
		t.Check("failure/retries-bounded", asRockPolychromeUsbDevice2.Health == DeviceHealthState.Lost && !flag2, "sent=" + fixture3.Backend.OutputLog.Count + " drop=" + flag2 + " at=" + retryAtMs2 + " health=" + asRockPolychromeUsbDevice2.Health);
		Fixture multi = new Fixture();
		AsRockPolychromeUsbDevice asRockPolychromeUsbDevice3 = multi.Identify();
		multi.Backend.OutputLog.Clear();
		multi.Backend.OnOutput = (byte[] p) =>
		{
			if (p[3] == 0)
			{
				multi.Backend.InputQueue.Enqueue(Reply(16, 0, p[4..10]));
			}
		};
		for (byte b = 1; b <= 3; b++)
		{
			multi.Apply(asRockPolychromeUsbDevice3, new RgbOutput
			{
				Kind = RgbOutputKind.Frame,
				Frame = new Rgb8[4]
				{
					new Rgb8(b, 0, 0),
					new Rgb8(b, 1, 0),
					Rgb8.Black,
					Rgb8.Black
				},
				Revision = b
			});
		}
		t.Check("failure/second-zone-budget-survives-first-zone-success", asRockPolychromeUsbDevice3.Health == DeviceHealthState.Lost && Enumerable.Count(multi.Backend.OutputLog, (byte[] p) => p[3] == 0) == 3 && Enumerable.Count(multi.Backend.OutputLog, (byte[] p) => p[3] == 2) == 3 && !asRockPolychromeUsbDevice3.TakeFrameDrop(out var retryAtMs3));
		Fixture deferred = new Fixture();
		AsRockPolychromeUsbDevice asRockPolychromeUsbDevice4 = deferred.Identify();
		deferred.Backend.OutputLog.Clear();
		deferred.Backend.OnOutput = (byte[] _) =>
		{
			deferred.Port.EndBurst();
			deferred.Hold.SetPolicy(RgbPolicy.HoldGame);
		};
		bool flag3 = true;
		for (int num2 = 0; num2 < 3; num2++)
		{
			deferred.Hold.SetPolicy(RgbPolicy.Animate);
			long num3 = deferred.Clock.NowMs + 250;
			deferred.Apply(asRockPolychromeUsbDevice4, output3);
			flag3 &= asRockPolychromeUsbDevice4.TakeFrameDrop(out var retryAtMs4) && retryAtMs4 == num3;
		}
		t.Check("failure/held-read-does-not-lose-device", flag3 && asRockPolychromeUsbDevice4.Health == DeviceHealthState.Active && deferred.Backend.OutputLog.Count == 3);
		deferred.Hold.SetPolicy(RgbPolicy.Animate);
		deferred.Backend.OnOutput = (byte[] p) =>
		{
			deferred.Backend.InputQueue.Enqueue(Reply(16, p[3], p[4..10]));
		};
		deferred.Apply(asRockPolychromeUsbDevice4, output3);
		t.Check("failure/held-read-not-cached-and-recovers", asRockPolychromeUsbDevice4.Health == DeviceHealthState.Active && deferred.Backend.OutputLog.Count == 7 && !asRockPolychromeUsbDevice4.TakeFrameDrop(out retryAtMs3));
		Fixture limited = new Fixture();
		AsRockPolychromeUsbDevice asRockPolychromeUsbDevice5 = limited.Identify();
		limited.Backend.OutputLog.Clear();
		limited.Backend.OnOutput = (byte[] written) =>
		{
			for (int i = 1; i < 256; i++)
			{
				limited.Port.ReadMatching(new byte[65], (ReadOnlySpan<byte> _) => false, 0, 1, out var _);
			}
		};
		bool flag4 = true;
		for (int num4 = 0; num4 < 3; num4++)
		{
			long num5 = limited.Clock.NowMs + 250;
			limited.Apply(asRockPolychromeUsbDevice5, output3);
			flag4 &= asRockPolychromeUsbDevice5.TakeFrameDrop(out var retryAtMs5) && retryAtMs5 == num5;
		}
		t.Check("failure/rate-limited-read-does-not-lose-device", flag4 && asRockPolychromeUsbDevice5.Health == DeviceHealthState.Active && limited.Backend.OutputLog.Count == 3);
		limited.Backend.OnOutput = (byte[] p) =>
		{
			limited.Backend.InputQueue.Enqueue(Reply(16, p[3], p[4..10]));
		};
		limited.Apply(asRockPolychromeUsbDevice5, output3);
		t.Check("failure/rate-limited-read-not-cached-and-recovers", asRockPolychromeUsbDevice5.Health == DeviceHealthState.Active && limited.Backend.OutputLog.Count == 7 && !asRockPolychromeUsbDevice5.TakeFrameDrop(out retryAtMs3));
		HashSet<string> presentSources = new HashSet<string> { "C6" };
		HashSet<string> presentSources2 = new HashSet<string> { "C13" };
		t.Check("ownership/corsair-and-asrock-scoped", RgbConflictTable.Yields("corsair", RgbFamily.CorsairCommanderCore, presentSources) && RgbConflictTable.Yields("asrock", RgbFamily.AsRockPolychromeUsb, presentSources2) && !RgbConflictTable.Yields("asrock", RgbFamily.AsRockPolychromeUsb, presentSources));
		RgbDeviceCaps rgbDeviceCaps = new RgbDeviceCaps(RgbClass.UsbDirect, RgbHwModes.None, 10, HwSpeed: false, HwBrightness: false, PreferHwForFree: false, ReadOnly: false, 0, StreamKeepAlive: false, 5000);
		t.Check("maintenance/static-or-black-animate-positive", RgbEngine.MaintenanceInterval(rgbDeviceCaps, RgbPolicy.Animate) == 5000);
		t.Check("maintenance/no-hold-game-readonly", RgbEngine.MaintenanceInterval(rgbDeviceCaps, RgbPolicy.HoldGame) == 0 && RgbEngine.MaintenanceInterval(rgbDeviceCaps, RgbPolicy.HoldNoLease) == 0 && RgbEngine.MaintenanceInterval(rgbDeviceCaps with
		{
			ReadOnly = true
		}, RgbPolicy.Animate) == 0);
	}
}
