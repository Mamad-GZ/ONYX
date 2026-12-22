using System;
using System.Collections.Generic;
using System.Linq;
using ONYX.NetworkHelper.Lighting.Drivers;
using ONYX.NetworkHelper.Lighting.Host;
using ONYX.NetworkHelper.Lighting.Transports;
using ONYX.Rgb;
using ONYX.Rgb.Testing;

namespace ONYX.NetworkHelper.Lighting.Testing;

public sealed class S40GControlSuite : IRgbSelftestSuite
{
	public string Name => "s40g-control";

	public int Order => 74;

	public RgbHostKind Host => RgbHostKind.Helper;

	public void Run(RgbTest t)
	{
		Protocol(t);
		NativeAdmission(t);
		Discovery(t);
		Device(t);
	}

	private static void Protocol(RgbTest t)
	{
		string[] array = new string[5] { "LED-0116", "AUMA0-E8K4-0101", "AUMA0-E6K5-0104", "AUMA0-E6K5-0105", "AUMA0-E6K5-0106" };
		string why;
		foreach (string text in array)
		{
			bool flag = ((text == "LED-0116" || text == "AUMA0-E8K4-0101") ? true : false);
			int num = (flag ? 1 : 2);
			t.Check("profiles/storage-only/" + text, S40GProfile.Match(S40GControlFixtureSource.NameBytes(text), S40GControlFixtureSource.Config((num == 1) ? 5 : 10, num), out S40GProfile profile, out why) && (object)profile != null && profile.Generation == num && profile.Colors == ((num == 1) ? 32768 : 33024));
		}
		array = new string[4] { "AUDA0-E6K5-0101", "AUDA0-E6K5-0104", "AUMA0-E6K5-9999", "" };
		S40GProfile profile2;
		foreach (string text2 in array)
		{
			t.Check("profiles/refuse-unknown-or-dram/" + ((text2.Length == 0) ? "empty" : text2), !S40GProfile.Match(S40GControlFixtureSource.NameBytes(text2), S40GControlFixtureSource.Config(), out profile2, out why));
		}
		int[] array2 = new int[3] { 0, 11, 255 };
		for (int i = 0; i < array2.Length; i++)
		{
			int count = array2[i];
			t.Check("profiles/gen2-count-bounds/" + count, !S40GProfile.Match(S40GControlFixtureSource.NameBytes(), S40GControlFixtureSource.Config(count), out profile2, out why));
		}
		byte[] array3 = S40GControlFixtureSource.Config();
		array3[3] = 9;
		t.Check("profiles/count-must-equal-channel-sum", !S40GProfile.Match(S40GControlFixtureSource.NameBytes(), array3, out profile2, out why));
		byte[] array4 = S40GControlFixtureSource.Config();
		array4[27] = byte.MaxValue;
		t.Check("profiles/channel-must-be-known", !S40GProfile.Match(S40GControlFixtureSource.NameBytes(), array4, out profile2, out why));
		S40GProfile profile3 = S40GControlFixtureSource.Profile();
		S40GRequest s40GRequest = S40GControlProtocol.Control(32800);
		t.Check("protocol/direct-single-write-vector", s40GRequest.Ioctl == 3003328 && s40GRequest.InputLength == 216 && s40GRequest.Buffer[80] == 251 && S40GIdentityProtocol.U32(s40GRequest.Buffer, 128) == 545259726 && S40GIdentityProtocol.U32(s40GRequest.Buffer, 132) == 17825793 && S40GIdentityProtocol.U32(s40GRequest.Buffer, 32) == 1 && S40GIdentityProtocol.U32(s40GRequest.Buffer, 48) == 208 && s40GRequest.Buffer[208] == 1);
		byte[] array5 = (from n in Enumerable.Range(0, 24)
			select (byte)n).ToArray();
		S40GRequest s40GRequest2 = S40GControlProtocol.Colors(profile3, 0, array5);
		t.Check("protocol/block-actual-command80-data208-layout", s40GRequest2.InputLength == 232 && S40GIdentityProtocol.U32(s40GRequest2.Buffer, 128) == 8454350 && S40GIdentityProtocol.U32(s40GRequest2.Buffer, 132) == 51380248 && s40GRequest2.Buffer.AsSpan(208, 24).SequenceEqual(array5));
		S40GRequest s40GRequest3 = S40GControlProtocol.Colors(profile3, 24, array5.AsSpan(0, 6));
		t.Check("protocol/ten-led-tail-vector", S40GIdentityProtocol.U32(s40GRequest3.Buffer, 128) == 411107534 && S40GIdentityProtocol.U32(s40GRequest3.Buffer, 132) == 51380230 && s40GRequest3.Buffer.Length == 216);
		(int, int, string)[] array6 = new (int, int, string)[7]
		{
			(208, 170, "save"),
			(80, 250, "opcode"),
			(128, 207, "target"),
			(52, 208, "data-from"),
			(40, 9, "timeout"),
			(81, 1, "reserved-command"),
			(209, 1, "padding")
		};
		for (int i = 0; i < array6.Length; i++)
		{
			(int, int, string) tuple = array6[i];
			int item = tuple.Item1;
			int item2 = tuple.Item2;
			string item3 = tuple.Item3;
			byte[] array7 = s40GRequest.Buffer.ToArray();
			array7[item] = (byte)item2;
			t.Check("protocol/refuse/" + item3, !S40GControlProtocol.Allowed(profile3, s40GRequest with
			{
				Buffer = array7
			}));
		}
		S40GRequest s40GRequest4 = S40GControlProtocol.Control(32928);
		s40GRequest4.Buffer[208] = 170;
		t.Check("protocol/no-persistent-save", !S40GControlProtocol.Allowed(profile3, s40GRequest4));
		byte[] array8 = s40GRequest.Buffer.ToArray();
		S40GIdentityProtocol.Put(array8, 128, 4185915598u);
		t.Check("protocol/no-firmware-or-storage-register", !S40GControlProtocol.Allowed(profile3, s40GRequest with
		{
			Buffer = array8
		}));
		t.Check("protocol/no-other-ioctl", !S40GControlProtocol.Allowed(profile3, s40GRequest with
		{
			Ioctl = 0u
		}));
		(int, int)[] array9 = new (int, int)[4]
		{
			(1, 3),
			(0, 25),
			(24, 9),
			(30, 3)
		};
		for (int i = 0; i < array9.Length; i++)
		{
			(int, int) tuple2 = array9[i];
			bool ok = false;
			try
			{
				S40GControlProtocol.Colors(profile3, tuple2.Item1, new byte[tuple2.Item2]);
			}
			catch (ArgumentOutOfRangeException)
			{
				ok = true;
			}
			t.Check("protocol/bounded-color-slice/" + tuple2.Item1 + "/" + tuple2.Item2, ok);
		}
	}

	private static void NativeAdmission(RgbTest t)
	{
		S40GControlFixtureSource.Io io = new S40GControlFixtureSource.Io(new FakeClock(1000000L));
		S40GControlAdmission s40GControlAdmission = new S40GControlAdmission();
		S40GRequest request = S40GControlProtocol.Control(32800);
		t.Check("native/write-cannot-precede-os-identity", !s40GControlAdmission.Permit(request));
		S40GRequest request2 = S40GIdentityProtocol.Descriptor();
		s40GControlAdmission.Observe(request2, io.Execute(request2));
		t.Check("native/write-cannot-precede-fa-fb-effects", !s40GControlAdmission.Permit(request));
		S40GRequest request3 = S40GIdentityProtocol.Effects();
		s40GControlAdmission.Observe(request3, io.Execute(request3));
		t.Check("native/forged-caller-profile-cannot-authorize-write", !s40GControlAdmission.Permit(S40GControlProtocol.Colors(S40GControlFixtureSource.Profile(), 0, new byte[3])));
		for (int i = 0; i < 2; i++)
		{
			(int, int)[] array = new (int, int)[2]
			{
				(4096, 16),
				(7168, 64)
			};
			for (int j = 0; j < array.Length; j++)
			{
				(int, int) tuple = array[j];
				for (int k = 0; k < tuple.Item2; k++)
				{
					S40GRequest request4 = S40GIdentityProtocol.Read((ushort)(tuple.Item1 + k));
					s40GControlAdmission.Observe(request4, io.Execute(request4));
					if (i == 0 && tuple.Item1 == 7168 && k == 63)
					{
						t.Check("native/one-capture-never-authorizes-write", !s40GControlAdmission.Permit(request));
					}
				}
			}
		}
		t.Check("native/actual-two-stable-captures-admit-whitelisted-rgb", s40GControlAdmission.Permit(request));
		t.Check("native/identity-read-budget-spent-before-rgb", !s40GControlAdmission.Permit(S40GIdentityProtocol.Read(4096)));
		S40GRequest s40GRequest = S40GControlProtocol.Control(32928);
		s40GRequest.Buffer[208] = 170;
		t.Check("native/save-refused-even-after-positive-admission", !s40GControlAdmission.Permit(s40GRequest));
		string[] array2 = new string[10] { "model", "bus", "firmware", "fa_zero", "fb_zero", "fb_storage_effect", "fb_restrictive", "unstable", "unknown", "invalid_count" };
		foreach (string text in array2)
		{
			S40GControlFixtureSource s40GControlFixtureSource = new S40GControlFixtureSource(new FakeClock(1000000L))
			{
				Mode = text,
				UseAdmission = true
			};
			List<S40GDevice> list = new List<S40GDevice>();
			List<string> list2 = new List<string>();
			S40GControlDiscovery.Run(s40GControlFixtureSource, () => true, () => true, s40GControlFixtureSource.Clock, Animate(), list.Add, list2.Add);
			t.Check("native/fail-closed/" + text, list.Count == 0 && s40GControlFixtureSource.Ios.Single().Writes == 0 && s40GControlFixtureSource.Ios.Single().DisposeCount == 1);
		}
		S40GReply s40GReply = io.Execute(request);
		s40GReply.Buffer[156] = 2;
		t.Check("native/write-error-latches-admission", !s40GControlAdmission.Observe(request, s40GReply) && !s40GControlAdmission.Permit(request));
	}

	private static void Discovery(RgbTest t)
	{
		FakeClock clock = new FakeClock(1000000L);
		S40GControlFixtureSource s40GControlFixtureSource = new S40GControlFixtureSource(clock)
		{
			UseAdmission = true
		};
		List<S40GDevice> list = new List<S40GDevice>();
		List<string> list2 = new List<string>();
		string text = S40GControlDiscovery.Run(s40GControlFixtureSource, () => true, () => true, clock, Animate(), list.Add, list2.Add);
		t.Check("discovery/same-live-handle-retained-after-160-reads", list.Count == 1 && s40GControlFixtureSource.Ios.Single().Reads == 160 && s40GControlFixtureSource.Ios.Single().DisposeCount == 0 && s40GControlFixtureSource.Ios.Single().Writes == 0 && text.Contains("registered=1"));
		t.Check("discovery/diagnostic-retains-firmware-two-name-and-config-captures", list2.Any((string l) => l.Contains("firmware=VB411D4B")) && Enumerable.Count(list2, (string l) => l.Contains("bytes_first=") && l.Contains("consistent=true")) == 2 && list2.All((string l) => !l.Contains("private-device")));
		list.Single().Close();
		list.Single().Close();
		t.Check("discovery/transferred-handle-closes-once", s40GControlFixtureSource.Ios.Single().DisposeCount == 1);
		S40GControlFixtureSource s40GControlFixtureSource2 = new S40GControlFixtureSource(new FakeClock(1000000L))
		{
			Mode = "unknown",
			UseAdmission = true
		};
		list2.Clear();
		S40GControlDiscovery.Run(s40GControlFixtureSource2, () => true, () => true, s40GControlFixtureSource2.Clock, Animate(), (S40GDevice _) =>
		{
			throw new Exception();
		}, list2.Add);
		t.Check("discovery/unknown-profile-still-logs-full-evidence-zero-writes", s40GControlFixtureSource2.Ios.Single().Reads == 160 && s40GControlFixtureSource2.Ios.Single().Writes == 0 && list2.Any((string l) => l.Contains("storage_profile_unknown")) && Enumerable.Count(list2, (string l) => l.Contains("bytes_first=")) == 2);
		S40GControlFixtureSource s40GControlFixtureSource3 = new S40GControlFixtureSource(new FakeClock(1000000L))
		{
			CandidatesCount = 8
		};
		List<S40GDevice> list3 = new List<S40GDevice>();
		S40GControlDiscovery.Run(s40GControlFixtureSource3, () => true, () => true, s40GControlFixtureSource3.Clock, Animate(), list3.Add, (string _) =>
		{
		});
		t.Check("discovery/two-candidate-bound", s40GControlFixtureSource3.Ios.Count == 2 && list3.Count == 2);
		foreach (S40GDevice item in list3)
		{
			item.Close();
		}
		S40GControlFixtureSource s40GControlFixtureSource4 = new S40GControlFixtureSource(new FakeClock(1000000L))
		{
			Mode = "budget"
		};
		S40GControlDiscovery.Run(s40GControlFixtureSource4, () => true, () => true, s40GControlFixtureSource4.Clock, Animate(), (S40GDevice _) =>
		{
			throw new Exception();
		}, (string _) =>
		{
		});
		t.Check("discovery/device-budget-stops-next-io", s40GControlFixtureSource4.Ios.Single().Reads == 3 && s40GControlFixtureSource4.Ios.Single().Writes == 0 && s40GControlFixtureSource4.Ios.Single().DisposeCount == 1);
		S40GControlFixtureSource s40GControlFixtureSource5 = new S40GControlFixtureSource(new FakeClock(1000000L));
		S40GControlDiscovery.Run(s40GControlFixtureSource5, () => false, () => true, s40GControlFixtureSource5.Clock, Animate(), (S40GDevice _) =>
		{
			throw new Exception();
		}, (string _) =>
		{
		});
		t.Check("discovery/owner-held-performs-no-enumeration-open-or-io", s40GControlFixtureSource5.Censuses == 0 && s40GControlFixtureSource5.Ios.Count == 0);
	}

	private static void Device(RgbTest t)
	{
		S40GControlFixtureSource.Io io = new S40GControlFixtureSource.Io(new FakeClock(1000000L));
		bool clear = true;
		HoldGate holdGate = Animate();
		S40GProfile profile = S40GControlFixtureSource.Profile();
		S40GDevice s40GDevice = new S40GDevice("fixture", "VB411D4B", profile, io, holdGate, () => clear);
		RgbOutput output = new RgbOutput
		{
			Kind = RgbOutputKind.Frame,
			Revision = 1L,
			Frame = Enumerable.Repeat(new Rgb8(1, 2, 3), 10).ToArray()
		};
		s40GDevice.Port.BeginBurst(1L);
		s40GDevice.Apply(output);
		s40GDevice.Port.EndBurst();
		t.Check("device/direct-entry-two-controls-plus-two-color-chunks", io.Writes == 4 && s40GDevice.TakeFrameOutcome() == RgbFrameOutcome.CompletedChanged);
		t.Check("device/rbg-wire-order-and-no-save", io.Calls.Where((S40GRequest r) => r.Buffer.Length > 80 && r.Buffer[80] == 251).Skip(2).All((S40GRequest r) => r.Buffer.AsSpan(208, 3).SequenceEqual(new byte[3] { 1, 3, 2 })) && io.Calls.All((S40GRequest r) => r.Buffer.Length <= 208 || r.Buffer[208] != 170));
		s40GDevice.Port.BeginBurst(2L);
		s40GDevice.Apply(output);
		s40GDevice.Port.EndBurst();
		t.Check("device/unchanged-completion-is-not-new-transfer", io.Writes == 4 && s40GDevice.TakeFrameOutcome() == RgbFrameOutcome.CompletedUnchanged);
		t.Check("device/outcome-consumed-once", s40GDevice.TakeFrameOutcome() == RgbFrameOutcome.Unknown);
		clear = false;
		t.Check("device/fresh-owner-hold-no-io", !s40GDevice.Port.BeginBurst(3L) && io.Writes == 4);
		clear = true;
		holdGate.SetPolicy(RgbPolicy.HoldGame);
		t.Check("device/hold-one-burst-per-revision", s40GDevice.Port.BeginBurst(4L));
		s40GDevice.Port.EndBurst();
		t.Check("device/hold-repeat-is-refused", !s40GDevice.Port.BeginBurst(4L));
		s40GDevice.Reinit(RgbReinitReason.Resume);
		t.Check("device/resume-reinit-does-not-write", io.Writes == 4);
		s40GDevice.Port.BeginBurst(5L);
		s40GDevice.Apply(output);
		s40GDevice.Port.EndBurst();
		t.Check("device/resume-entry-and-full-color-replay", io.Writes == 8 && s40GDevice.TakeFrameOutcome() == RgbFrameOutcome.CompletedChanged);
		s40GDevice.Close();
		s40GDevice.Close();
		t.Check("device/close-no-write-once", io.Writes == 8 && io.DisposeCount == 1);
		S40GControlFixtureSource.Io io2 = new S40GControlFixtureSource.Io(new FakeClock(1000000L))
		{
			FailWriteAt = 4
		};
		S40GDevice s40GDevice2 = new S40GDevice("partial", "VB411D4B", profile, io2, Animate(), () => true);
		s40GDevice2.Port.BeginBurst(1L);
		s40GDevice2.Apply(output);
		s40GDevice2.Port.EndBurst();
		t.Check("device/second-chunk-failure-reports-partial-not-completed", s40GDevice2.TakeFrameOutcome() == RgbFrameOutcome.Partial && s40GDevice2.Port.Health == DeviceHealthState.Disabled && io2.Writes == 4);
		s40GDevice2.Reinit(RgbReinitReason.Resume);
		t.Check("device/terminal-failure-not-reset-by-resume-no-blind-retry", !s40GDevice2.Port.BeginBurst(2L) && io2.Writes == 4);
		s40GDevice2.Close();
		S40GControlFixtureSource.Io io3 = new S40GControlFixtureSource.Io(new FakeClock(1000000L));
		int checks = 0;
		S40GDevice s40GDevice3 = new S40GDevice("owner-return", "VB411D4B", profile, io3, Animate(), () => ++checks < 4);
		s40GDevice3.Port.BeginBurst(1L);
		s40GDevice3.Apply(output);
		s40GDevice3.Port.EndBurst();
		t.Check("device/owner-return-stops-before-color-write", io3.Writes == 2 && s40GDevice3.TakeFrameOutcome() == RgbFrameOutcome.Partial);
		s40GDevice3.Close();
		t.Check("device/storage-class-and-linear-zone-no-argb-editor", s40GDevice.Bus == RgbBusKind.Storage && s40GDevice.Caps.Class == RgbClass.StorageDirect && s40GDevice.Zones.Single().Kind == RgbZoneKind.StorageStrip && s40GDevice.Caps.StreamMaxFps == 4 && s40GDevice.Caps.MinChangeMs == 250);
		foreach (RgbConflictSourceDef source in RgbConflictTable.Sources)
		{
			t.Check("ownership/compiled-source/" + source.Id, RgbConflictTable.Covers(source, "xpg", RgbFamily.S40G) == (source.Id != "C10"));
		}
		RgbSceneValidator.TryParse(new RgbSceneDto
		{
			V = 1,
			On = true,
			Looks = new Dictionary<string, RgbLookDto> { ["all"] = new RgbLookDto
			{
				Fx = "wave",
				Color = "#112233",
				Bright = 100,
				Speed = 50
			} }
		}, DateTime.UtcNow, out RgbScene scene, out string _);
		RgbDevicePlan rgbDevicePlan = RgbResolver.Resolve(scene, s40GDevice, RgbPolicy.Animate, premiumAllowed: false);
		t.Check("resolver/storage-conservative-animation-four-fps", rgbDevicePlan.Streaming && rgbDevicePlan.Fps == 4 && rgbDevicePlan.Anim == "slow");
		RgbPolicy[] array = new RgbPolicy[2]
		{
			RgbPolicy.HoldGame,
			RgbPolicy.HoldNoLease
		};
		for (int num = 0; num < array.Length; num++)
		{
			RgbPolicy policy = array[num];
			string row = "resolver/storage-hold-snapshot/" + policy;
			RgbDevicePlan rgbDevicePlan2 = RgbResolver.Resolve(scene, s40GDevice, policy, premiumAllowed: false);
			t.Check(row, rgbDevicePlan2 != null && !rgbDevicePlan2.Streaming && rgbDevicePlan2.Snapshot);
		}
	}

	private static HoldGate Animate()
	{
		HoldGate holdGate = new HoldGate();
		holdGate.SetPolicy(RgbPolicy.Animate);
		return holdGate;
	}
}
