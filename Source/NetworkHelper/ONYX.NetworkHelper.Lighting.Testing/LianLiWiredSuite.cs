using System;
using System.Collections.Generic;
using System.Linq;
using ONYX.NetworkHelper.Lighting.Drivers;
using ONYX.NetworkHelper.Lighting.Transports;
using ONYX.Rgb;
using ONYX.Rgb.Testing;

namespace ONYX.NetworkHelper.Lighting.Testing;

public sealed class LianLiWiredSuite : IRgbSelftestSuite
{
	private sealed class MetadataSim : IHidBackend, IDisposable, IHidIdentityMetadataBackend
	{
		public readonly SimHidBackend Sim;

		public readonly string Product;

		public int MetadataCalls;

		public HidCandidate Info => Sim.Info;

		public MetadataSim(HidCandidate candidate, string product)
		{
			Sim = new SimHidBackend(new RgbTrace(), candidate);
			Product = product;
		}

		public bool TryGetProductString(out string product)
		{
			MetadataCalls++;
			product = Product;
			return !Sim.Disposed;
		}

		public bool Write(ReadOnlySpan<byte> report)
		{
			return Sim.Write(report);
		}

		public bool SetFeature(ReadOnlySpan<byte> report)
		{
			return Sim.SetFeature(report);
		}

		public int GetFeature(Span<byte> buffer)
		{
			return Sim.GetFeature(buffer);
		}

		public int Read(Span<byte> buffer, int timeoutMs)
		{
			return Sim.Read(buffer, timeoutMs);
		}

		public void Dispose()
		{
			Sim.Dispose();
		}
	}

	private sealed class World
	{
		public readonly MetadataSim Backend;

		public readonly HidPort Port;

		public readonly FakeClock Clock = new FakeClock(1000000L);

		public readonly HoldGate Hold = new HoldGate();

		public readonly Dictionary<string, string> Options = new Dictionary<string, string>();

		public long Revision;

		public readonly LianLiWiredDevice? Device;

		public World(HidCandidate c, string product, LianLiWiredFamily family, bool metadata = true, int count = 0)
		{
			World world = this;
			Hold.SetPolicy(RgbPolicy.Animate);
			Backend = new MetadataSim(c, product);
			IHidBackend backend;
			if (!metadata)
			{
				IHidBackend sim = Backend.Sim;
				backend = sim;
			}
			else
			{
				IHidBackend sim = Backend;
				backend = sim;
			}
			Port = new HidPort(backend, family.IdentityPolicy(in c), Hold, Clock, "lianli_wired:" + c.Pid.ToString("x4") + ":sim");
			Device = family.Identify(Port, in c, new RgbPlatformFacts(SmbiosInfo.Empty), new RgbDriverContext
			{
				Clock = Clock,
				Hold = Hold,
				ArgbLeds = (string _, int _) => count,
				DevOpt = (string _, string key) => world.Options.GetValueOrDefault(key)
			}) as LianLiWiredDevice;
		}

		public void Apply(RgbOutput output)
		{
			if (Device == null || !Port.BeginBurst(++Revision))
			{
				return;
			}
			try
			{
				Device.Apply(output);
			}
			finally
			{
				Port.EndBurst();
			}
		}
	}

	public string Name => "lianli-wired";

	public int Order => 59;

	public RgbHostKind Host => RgbHostKind.Helper;

	public void Run(RgbTest t)
	{
		LianLiWiredFamily lianLiWiredFamily = new LianLiWiredFamily();
		Strimer(t, lianLiWiredFamily);
		HidCandidate c = Candidate(41219);
		RgbConflictSourceDef src = RgbConflictTable.ById("C11");
		t.Check("coexistence/lconnect-covers-wired-and-wireless-only", RgbConflictTable.Covers(src, "lianli", RgbFamily.LianLiWired) && RgbConflictTable.Covers(src, "lianli", RgbFamily.LianLiWireless) && !RgbConflictTable.Covers(src, "asus", RgbFamily.AuraUsb) && !RgbConflictTable.Covers(src, "corsair", RgbFamily.CorsairDram));
		t.Check("census/known-models-diagnostics-never-widen-control", RgbHidDiagnosticCensus.Family(3314, 41216) == "lianli_sl_v1" && RgbHidDiagnosticCensus.Family(3314, 41219) == "lianli_sl_v2" && RgbHidDiagnosticCensus.Family(3314, 41220) == "lianli_al_v2" && RgbHidDiagnosticCensus.Family(3314, 41221) == "lianli_sl_v2" && RgbHidDiagnosticCensus.Family(3314, 41218) == "");
		int ok;
		if (lianLiWiredFamily.MatchesIds(3314, 41216) && lianLiWiredFamily.MatchesIds(3314, 41219) && lianLiWiredFamily.MatchesIds(3314, 41220) && lianLiWiredFamily.MatchesIds(3314, 41221) && !lianLiWiredFamily.MatchesIds(3314, 41217) && !lianLiWiredFamily.MatchesIds(3314, 41218) && !lianLiWiredFamily.MatchesIds(3314, 30544) && !lianLiWiredFamily.MatchesIds(1046, 41219) && lianLiWiredFamily.AcceptsCollection(in c))
		{
			HidCandidate c2 = c with
			{
				Interface = 0
			};
			if (!lianLiWiredFamily.AcceptsCollection(in c2))
			{
				HidCandidate c3 = c with
				{
					UsagePage = 65280
				};
				if (!lianLiWiredFamily.AcceptsCollection(in c3))
				{
					HidCandidate c4 = c with
					{
						Usage = 17
					};
					if (!lianLiWiredFamily.AcceptsCollection(in c4))
					{
						ok = ((!lianLiWiredFamily.AcceptsCollection(c with
						{
							OutputLen = 352
						})) ? 1 : 0);
						goto IL_0222;
					}
				}
			}
		}
		ok = 0;
		goto IL_0222;
		IL_08b7:
		int ok2;
		t.Check("v2/port-off-clears-once-no-count-zero", (byte)ok2 != 0);
		World world;
		Rgb8[] array;
		world.Apply(new RgbOutput
		{
			Kind = RgbOutputKind.Frame,
			Frame = array,
			Streaming = true
		});
		List<byte[]> sent;
		t.Check("v2/disabled-shadow-does-not-flood", sent.Count == 18);
		world.Options.Clear();
		RgbOutput output = new RgbOutput
		{
			Kind = RgbOutputKind.Hw,
			Hw = Enumerable.Repeat(new RgbHwIntent(HwMode.Rainbow, Rgb8.Black, 100, 100), 4).ToArray()
		};
		world.Apply(output);
		t.Check("v2/autonomous-rainbow-one-sequence-then-silent", sent.Count == 30 && Enumerable.Range(0, 4).All((int h) => sent[18 + h * 3 + 2][2] == 5 && sent[18 + h * 3 + 2][3] == 254) && world.Device.TakeFrameOutcome() == RgbFrameOutcome.CompletedChanged);
		world.Apply(output);
		t.Check("v2/autonomous-no-animation-traffic", sent.Count == 30 && world.Device.TakeFrameOutcome() == RgbFrameOutcome.CompletedUnchanged);
		LianLiWiredPolicy lianLiWiredPolicy = new LianLiWiredPolicy(in c, active: true);
		byte[] array2 = (byte[])sent[0].Clone();
		array2[1] = 32;
		byte[] array3 = (byte[])sent[0].Clone();
		array3[2] = 112;
		byte[] array4 = (byte[])sent[0].Clone();
		array4[3] = 0;
		byte[] array5 = (byte[])sent[1].Clone();
		byte b;
		array5[4] = (b = byte.MaxValue);
		array5[2] = (array5[3] = b);
		t.Check("policy/no-pwm-flash-gen2-or-unidentified-report", !lianLiWiredPolicy.Allows(HidReportKind.Output, array2, out HidRateClass rate, out string reason) && !lianLiWiredPolicy.Allows(HidReportKind.Output, array3, out rate, out reason) && !lianLiWiredPolicy.Allows(HidReportKind.Output, array4, out rate, out reason) && !lianLiWiredPolicy.Allows(HidReportKind.Output, array5, out rate, out reason) && !lianLiWiredPolicy.Allows(HidReportKind.FeatureSet, sent[1], out rate, out reason) && !lianLiWiredFamily.IdentityPolicy(in c).Allows(HidReportKind.Output, sent[1], out rate, out reason));
		Rgb8[] array6;
		for (int num = 1; num <= 3; num++)
		{
			World world2 = new World(c, "LianLi-UNI FAN-SL V2-v0.7", lianLiWiredFamily);
			world2.Backend.Sim.FailAt.Add(num);
			world2.Apply(new RgbOutput
			{
				Kind = RgbOutputKind.Frame,
				Frame = array6,
				Streaming = true
			});
			t.Check("failure/stops-at-packet-no-full-frame-success-" + num, world2.Backend.Sim.CallCount == num && world2.Device.Port.Health == DeviceHealthState.Disabled && world2.Device.TakeFrameOutcome() == (RgbFrameOutcome)((num == 1) ? 6 : 3));
			world2.Apply(new RgbOutput
			{
				Kind = RgbOutputKind.Frame,
				Frame = array6,
				Streaming = true
			});
			t.Check("failure/no-disabled-handle-retry-" + num, world2.Backend.Sim.CallCount == num);
		}
		World world3 = new World(c, "LianLi-UNI FAN-SL V2-v0.7", lianLiWiredFamily, metadata: true, 17);
		world3.Apply(new RgbOutput
		{
			Kind = RgbOutputKind.Frame,
			Frame = Enumerable.Repeat(new Rgb8(1, 2, 3), 68).ToArray()
		});
		t.Check("v2/partial-fan-zero-padded-and-ceiling-count", world3.Backend.Sim.OutputLog[0][3] == 2 && world3.Backend.Sim.OutputLog[1].Skip(53).All((byte b2) => b2 == 0));
		World world4 = new World(Candidate(41216), "LianLi-UNI FAN-SL-v1.8", lianLiWiredFamily);
		t.Check("sl/exact-v18-uniform-fan-points", world4.Device != null && world4.Device.Zones.Sum((RgbZone z) => z.LedCount) == 16 && world4.Device.FieldLine.Contains("frame_semantics=fan_uniform"));
		if (world4.Device != null)
		{
			Rgb8[] frame = (from i in Enumerable.Range(0, 16)
				select new Rgb8((byte)(i + 1), 20, 30)).ToArray();
			world4.Apply(new RgbOutput
			{
				Kind = RgbOutputKind.Frame,
				Frame = frame,
				Streaming = true
			});
			List<byte[]> output2 = world4.Backend.Sim.OutputLog;
			t.Check("sl/activate-all-unmerge-then-colour-mode", output2.Count == 13 && output2.Take(4).All((byte[] p) => p[2] == 50) && output2[4][2] == 52 && output2[5][1] == 48 && output2[6][1] == 16 && output2[6][2] == 1);
			t.Check("sl/sixteen-leds-of-each-fan-uniform", Enumerable.Range(0, 16).All((int i) => output2[5][2 + i * 3] == 1) && Enumerable.Range(16, 16).All((int i) => output2[5][2 + i * 3] == 2) && output2[5].Skip(194).All((byte b2) => b2 == 0));
			world4.Device.Reinit(RgbReinitReason.Resume);
			t.Check("sl/reinit-does-not-write", output2.Count == 13);
			world4.Apply(new RgbOutput
			{
				Kind = RgbOutputKind.Frame,
				Frame = frame
			});
			t.Check("sl/reinit-repopulates-required-initialization", output2.Count == 26);
		}
		world.Hold.SetPolicy(RgbPolicy.HoldGame);
		long revision = ++world.Revision;
		t.Check("hold/one-complete-burst-then-refused", world.Port.BeginBurst(revision));
		world.Device.Apply(new RgbOutput
		{
			Kind = RgbOutputKind.Off
		});
		world.Port.EndBurst();
		int count = sent.Count;
		t.Check("hold/repeated-revision-silent", !world.Port.BeginBurst(revision) && sent.Count == count);
		world.Device.Close();
		world.Device.Apply(new RgbOutput
		{
			Kind = RgbOutputKind.Frame,
			Frame = array6
		});
		t.Check("closed/no-write-or-metadata-read", sent.Count == count && world.Backend.MetadataCalls == 1);
		t.Check("sweep/output-only-no-fan-speed-or-feature", sent.All((byte[] p) =>
		{
			bool flag = p[0] == 224;
			if (flag)
			{
				bool flag2;
				switch (p[1])
				{
				case 16:
				case 17:
				case 18:
				case 19:
				case 48:
				case 49:
				case 50:
				case 51:
					flag2 = true;
					break;
				default:
					flag2 = false;
					break;
				}
				flag = flag2;
			}
			return flag;
		}) && world.Backend.Sim.FeatureSetLog.Count == 0 && world.Backend.Sim.FeatureGetLog.Count == 0 && world.Backend.Sim.InputGetLog.Count == 0);
		return;
		IL_07ed:
		int ok3;
		t.Check("v2/one-port-changed-with-white-current-limiter", (byte)ok3 != 0);
		world.Options["z:ch2"] = "off";
		world.Apply(new RgbOutput
		{
			Kind = RgbOutputKind.Frame,
			Frame = array,
			Streaming = true
		});
		if (sent.Count == 18)
		{
			List<byte[]> list = sent;
			if (list[list.Count - 3][3] == 22)
			{
				List<byte[]> list2 = sent;
				if (list2[list2.Count - 2].Skip(2).All((byte b2) => b2 == 0))
				{
					List<byte[]> list3 = sent;
					ok2 = ((list3[list3.Count - 1][5] == 8) ? 1 : 0);
					goto IL_08b7;
				}
			}
		}
		ok2 = 0;
		goto IL_08b7;
		IL_0222:
		t.Check("identity/closed-pid-table-and-exact-collection", (byte)ok != 0);
		world = new World(c, "LianLi-UNI FAN-SL V2-v0.7", lianLiWiredFamily);
		t.Check("identity/same-open-handle-product-only-no-probe-writes", world.Device != null && world.Port.Promoted && world.Backend.MetadataCalls == 1 && world.Backend.Sim.CallCount == 0 && world.Backend.Sim.FeatureSetLog.Count == 0 && world.Device.FieldLine.Contains("firmware=v0.7") && world.Device.FieldLine.Contains("connected_fans=unknown") && world.Device.FieldLine.Contains("completion_evidence=host_write configured_points=96,96,96,96 count_unit=led") && world.Device.FieldLine.Contains("protocol=set_only ack=none identity_reports_sent=0"));
		if (world.Device == null)
		{
			return;
		}
		t.Check("identity/v2-four-ports-and-known-capacity-not-physical-inventory", world.Device.Zones.Count == 4 && world.Device.Zones.All((RgbZone z) => z.LedCount == 96 && z.MaxLeds == 96) && world.Device.Family == RgbFamily.LianLiWired);
		World world5 = new World(Candidate(41216), "LianLi-UNI FAN-SL-v1.7", lianLiWiredFamily);
		World world6 = new World(c, "Other keyboard-v0.7", lianLiWiredFamily);
		World world7 = new World(c, "LianLi-UNI FAN-SL V2-v0.7", lianLiWiredFamily, metadata: false);
		World world8 = new World(c with
		{
			Interface = 2
		}, "LianLi-UNI FAN-SL V2-v0.7", lianLiWiredFamily);
		t.Check("identity/unknown-model-version-capability-never-promoted-or-written", world5.Device == null && world6.Device == null && world7.Device == null && world8.Device == null && !world5.Port.Promoted && !world6.Port.Promoted && world7.Backend.Sim.CallCount == 0 && world8.Backend.MetadataCalls == 0 && new World[4] { world5, world6, world7, world8 }.All((World w) => w.Backend.Sim.SendCount == 0));
		t.Check("identity/exact-v2-model-by-pid-no-cross-variant", LianLiWiredProtocol.Product(41220, "LianLi-UNI FAN-AL V2-v0.4", out string version) && version == "v0.4" && !LianLiWiredProtocol.Product(41219, "LianLi-UNI FAN-AL V2-v0.4", out reason) && !LianLiWiredProtocol.Product(41220, "LianLi-UNI FAN-AL V2-vNaN", out reason) && !LianLiWiredProtocol.Product(41221, "LianLi-UNI FAN-SL V2-v0.5-unknown", out reason));
		array6 = (from i in Enumerable.Range(0, 384)
			select new Rgb8((byte)(i % 41 + 10), 20, 30)).ToArray();
		long nowMs = world.Clock.NowMs;
		world.Apply(new RgbOutput
		{
			Kind = RgbOutputKind.Frame,
			Frame = array6,
			Streaming = true
		});
		sent = world.Backend.Sim.OutputLog;
		t.Check("v2/start-colour-commit-four-independent-ports", sent.Count == 12 && sent.All((byte[] p) => p.Length == 353 && p[0] == 224) && Enumerable.Range(0, 4).All((int h) => sent[h * 3][1] == 16 && sent[h * 3][2] == 96 && sent[h * 3][3] == ((h << 4) | 6) && sent[h * 3 + 1][1] == 48 + h && sent[h * 3 + 2][1] == 16 + h && sent[h * 3 + 2][2] == 1) && world.Clock.NowMs - nowMs == 60 && world.Device.TakeFrameOutcome() == RgbFrameOutcome.CompletedChanged, "writes=" + sent.Count + " elapsed=" + (world.Clock.NowMs - nowMs));
		t.Check("v2/independent-literal-rbg-and-zero-tail", sent[1].AsSpan(2, 3).SequenceEqual(new byte[3] { 10, 30, 20 }) && sent[1].AsSpan(5, 3).SequenceEqual(new byte[3] { 11, 30, 20 }) && sent[1].Skip(290).All((byte b2) => b2 == 0));
		world.Apply(new RgbOutput
		{
			Kind = RgbOutputKind.Frame,
			Frame = array6,
			Streaming = true
		});
		t.Check("v2/shadow-identical-frame-no-false-change", sent.Count == 12 && world.Device.TakeFrameOutcome() == RgbFrameOutcome.CompletedUnchanged);
		array = (Rgb8[])array6.Clone();
		array[100] = new Rgb8(byte.MaxValue, byte.MaxValue, byte.MaxValue);
		world.Apply(new RgbOutput
		{
			Kind = RgbOutputKind.Frame,
			Frame = array,
			Streaming = true
		});
		if (sent.Count == 15)
		{
			List<byte[]> list4 = sent;
			if (list4[list4.Count - 2][1] == 49)
			{
				List<byte[]> list5 = sent;
				if (list5[list5.Count - 2].AsSpan(14, 3).SequenceEqual(new byte[3] { 153, 153, 153 }))
				{
					ok3 = ((array[100] == new Rgb8(byte.MaxValue, byte.MaxValue, byte.MaxValue)) ? 1 : 0);
					goto IL_07ed;
				}
			}
		}
		ok3 = 0;
		goto IL_07ed;
	}

	private static void Strimer(RgbTest t, LianLiWiredFamily family)
	{
		HidCandidate c = Candidate(41472) with
		{
			OutputLen = 255,
			FeatureLen = 7
		};
		MetadataSim metadataSim = new MetadataSim(c, "LianLi-Strimer Plus-1.3");
		HoldGate holdGate = new HoldGate();
		holdGate.SetPolicy(RgbPolicy.Animate);
		FakeClock clock = new FakeClock(1000000L);
		HidPort port = new HidPort(metadataSim, family.IdentityPolicy(in c), holdGate, clock, "strimer-wired:a200:sim");
		string gpu = "0";
		IRgbDevice device = family.Identify(port, in c, new RgbPlatformFacts(SmbiosInfo.Empty), new RgbDriverContext
		{
			Clock = clock,
			Hold = holdGate,
			DevOpt = (string id, string key) => (!(id == "strimer") || !(key == "gpu")) ? null : gpu
		});
		int ok;
		if (device is LianLiStrimerWiredDevice && device.Caps.StreamMaxFps == 10 && device.Zones.Sum((RgbZone z) => z.LedCount) == 282 && port.Promoted)
		{
			HidCandidate c2 = c with
			{
				FeatureLen = 0
			};
			if (!family.AcceptsCollection(in c2) && metadataSim.MetadataCalls == 1)
			{
				ok = ((metadataSim.Sim.SendCount == 0) ? 1 : 0);
				goto IL_0164;
			}
		}
		ok = 0;
		goto IL_0164;
		IL_038f:
		int ok2;
		t.Check("strimer/failed-lane-never-latches-partial-frame", (byte)ok2 != 0);
		device.Close();
		return;
		IL_0164:
		t.Check("strimer/same-handle-identity-exact-and-no-probe", (byte)ok != 0);
		if (!(device is LianLiStrimerWiredDevice lianLiStrimerWiredDevice))
		{
			return;
		}
		Rgb8[] frame = Enumerable.Repeat(new Rgb8(1, 2, 3), 282).ToArray();
		long revision = 0L;
		Apply();
		List<byte[]> outputLog = metadataSim.Sim.OutputLog;
		t.Check("strimer/default-atx-only-rbg-wire-and-latch", outputLog.Count == 13 && outputLog[0].AsSpan(0, 5).SequenceEqual(new byte[5] { 224, 48, 1, 3, 2 }) && outputLog[1].AsSpan(0, 5).SequenceEqual(new byte[5] { 224, 16, 1, 0, 1 }) && outputLog[12].AsSpan(0, 4).SequenceEqual(new byte[4] { 224, 44, 0, 63 }));
		gpu = "4";
		Apply();
		t.Check("strimer/dual-gpu-latch-excludes-inactive-lanes", outputLog.Count == 34 && outputLog[31][1] == 57 && outputLog[33].AsSpan(0, 4).SequenceEqual(new byte[4] { 224, 44, 3, 255 }));
		Apply();
		t.Check("strimer/unchanged-frame-no-writes", outputLog.Count == 34);
		byte[] array = LianLiStrimerWiredProtocol.Direct(0);
		array[2] = 37;
		LianLiStrimerWiredPolicy lianLiStrimerWiredPolicy = new LianLiStrimerWiredPolicy(c, active: true);
		t.Check("strimer/unknown-mode-and-feature-report-refused", !lianLiStrimerWiredPolicy.Allows(HidReportKind.Output, array, out HidRateClass rate, out string reason) && !lianLiStrimerWiredPolicy.Allows(HidReportKind.FeatureSet, LianLiStrimerWiredProtocol.Latch(6), out rate, out reason));
		frame[0] = new Rgb8(9, 8, 7);
		metadataSim.Sim.FailAt.Add(metadataSim.Sim.CallCount + 2);
		Apply();
		if (outputLog.Count == 35)
		{
			if (outputLog[outputLog.Count - 1][1] == 48 && device.Port.Health == DeviceHealthState.Disabled)
			{
				ok2 = ((lianLiStrimerWiredDevice.TakeFrameOutcome() == RgbFrameOutcome.Partial) ? 1 : 0);
				goto IL_038f;
			}
		}
		ok2 = 0;
		goto IL_038f;
		void Apply()
		{
			clock.Sleep(1000);
			if (!port.BeginBurst(++revision))
			{
				return;
			}
			try
			{
				device.Apply(new RgbOutput
				{
					Kind = RgbOutputKind.Frame,
					Frame = frame,
					Streaming = true
				});
			}
			finally
			{
				port.EndBurst();
			}
		}
	}

	private static HidCandidate Candidate(ushort pid)
	{
		return new HidCandidate("selftest-only", 3314, pid, 1, 65394, 161, 65, 353, 0, "sim", "sim");
	}
}
