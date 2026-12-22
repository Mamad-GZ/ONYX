using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using ONYX.NetworkHelper.Lighting.Drivers;
using ONYX.NetworkHelper.Lighting.Transports;
using ONYX.Rgb;
using ONYX.Rgb.Testing;

namespace ONYX.NetworkHelper.Lighting.Testing;

public sealed class LianLiWirelessSuite : IRgbSelftestSuite
{
	private sealed class Rig
	{
		private sealed class Disp : IDisposable
		{
			private readonly Rig _r;

			public Disp(Rig r)
			{
				_r = r;
			}

			public void Dispose()
			{
				_r.TimersDisposed++;
			}
		}

		public readonly FakeClock C = new FakeClock(1000000L);

		public readonly HoldGate H = new HoldGate();

		public readonly LianLiSimDongle D = new LianLiSimDongle();

		public readonly List<Action> Timers = new List<Action>();

		public int TimersDisposed;

		public LianLiWirelessDevice Dev;

		public LianLiLink Link;

		public long Rev;

		public int Rgb => Enumerable.Count(D.Envelopes, (byte[] e) => e[1] == 32);

		public Rig()
		{
			H.SetPolicy(RgbPolicy.Animate);
			D.Add(76, 3, 33, 3);
			D.Add(12, 3, 29, 1);
			D.Add(169, 1, 28, 4);
		}

		public LianLiWirelessDevice Build(Func<bool>? access = null)
		{
			D.TryOpen(out IUsbPipe tx, out IUsbPipe rx, out string _);
			LianLiLink lianLiLink = (Link = new LianLiLink(tx, rx, C));
			lianLiLink.Connect(200);
			List<LianLiGroup> groups = (from g in lianLiLink.Discover()
				where g.Master.AsSpan().SequenceEqual(D.Master) && LianLiProtocol.GroupLeds(g) > 0
				select g).ToList();
			RgbDriverContext ctx = new RgbDriverContext
			{
				Clock = C,
				Host = RgbHostKind.Helper,
				Hold = H
			};
			Dev = new LianLiWirelessDevice(lianLiLink, groups, ctx, "lianli:72ab3c", (Action a) =>
			{
				Timers.Add(a);
				return new Disp(this);
			}, () => new DateTime(2026, 9, 29, 13, 45, 7), access);
			return Dev;
		}

		public void Apply(RgbOutput o)
		{
			if (!Dev.Port.BeginBurst(++Rev))
			{
				return;
			}
			try
			{
				Dev.Apply(o);
			}
			finally
			{
				Dev.Port.EndBurst();
			}
		}
	}

	private static readonly Rgb8 Red = new Rgb8(byte.MaxValue, 0, 0);

	public string Name => "lianli";

	public int Order => 38;

	public RgbHostKind Host => RgbHostKind.Helper;

	public void Run(RgbTest t)
	{
		Protocol(t);
		Guard(t);
		Device(t);
		Loops(t);
		Strimer(t);
		LimitsAndHeartbeat(t);
		LcdVideoMode(t);
	}

	private static byte[] B(string hex)
	{
		return (from h in hex.Split(' ', StringSplitOptions.RemoveEmptyEntries)
			select Convert.ToByte(h, 16)).ToArray();
	}

	private static void Protocol(RgbTest t)
	{
		byte[] code = B("03 00 00 00 e7 ff 80 00 1b 03 06 00");
		byte[] array = B("03 00 00 00 f7 00 ff 00 6e 18 03 00");
		byte[] d16 = Tinyuz.Decompress(code, 4096);
		t.Check("tinyuz/fixture-16led-orange", d16.Length == 48 && Enumerable.Range(0, 16).All((int i) => d16[i * 3] == byte.MaxValue && d16[i * 3 + 1] == 128 && d16[i * 3 + 2] == 0));
		byte[] array2 = Enumerable.Range(0, 40).SelectMany((int _) => new byte[3] { 0, 255, 0 }).ToArray();
		t.Check("tinyuz/compress-matches-reference-40", Tinyuz.Compress(array2).AsSpan().SequenceEqual(array));
		Random random = new Random(7);
		byte[] array3 = new byte[3000];
		random.NextBytes(array3);
		t.Check("tinyuz/roundtrip", new byte[3][]
		{
			array3,
			new byte[1] { 1 },
			array2
		}.All((byte[] s) => Tinyuz.Decompress(Tinyuz.Compress(s), 1048576).AsSpan().SequenceEqual(s)));
		t.Eq("proto/leds-per-fan", "40 26 44 24 26 52 9 0", string.Join(" ", new byte[8] { 20, 33, 36, 40, 51, 60, 63, 99 }.Select((byte x) => LianLiProtocol.LedsPerFan(x))));
		byte[] array4 = new byte[64];
		array4[0] = 17;
		array4[1] = 162;
		array4[2] = 194;
		array4[3] = 22;
		array4[4] = 114;
		array4[5] = 171;
		array4[6] = 60;
		array4[10] = 5;
		array4[12] = 16;
		t.Check("proto/connect-parse", LianLiProtocol.ParseConnect(array4, 64, out byte[] master, out int firmware) && master[0] == 162 && firmware == 16);
		array4[10] = 1;
		t.Check("proto/connect-status-1-refused", !LianLiProtocol.ParseConnect(array4, 64, out byte[] _, out int _));
		byte[] array5 = LianLiProtocol.Heartbeat(new byte[6] { 1, 2, 3, 4, 5, 6 }, first: false, new DateTime(2026, 9, 29, 13, 45, 7));
		t.Check("proto/heartbeat", array5[0] == 18 && array5[1] == 20 && array5.Skip(2).Take(6).All((byte b) => b == 0) && array5[8] == 1 && array5[46] == 7 && array5[47] == 234 && array5[52] == 7);
		List<byte[]> list = LianLiProtocol.SetRgbEnvelopes(new byte[6] { 9, 9, 9, 9, 9, 9 }, new byte[6] { 1, 2, 3, 4, 5, 6 }, 26, new byte[312], 4, 100);
		t.Check("proto/setrgb-header", list[0][1] == 32 && list[0][18] == 0 && list[0][19] == list.Count && list[0][26] == 4 && list[0][27] == 26 && ((list[0][32] << 8) | list[0][33]) == 160);
		byte[] array6 = LianLiProtocol.SetRgbEnvelopes(new byte[6], new byte[6], 40, array2, 1, 0)[0];
		t.Hex("proto/effect-identity-upstream-static-vector", "9A 9B 01 83", array6.AsSpan(14, 4));
		byte[] array7 = LianLiProtocol.SetRgbEnvelopes(new byte[6], new byte[6], 40, new byte[480], 4, 11, array)[0];
		t.Hex("proto/effect-identity-upstream-timing-vector", "32 CC 70 40", array7.AsSpan(14, 4));
		t.Hex("proto/fractional-rf-interval-preserved", "00 11 3C", array7.AsSpan(32, 3));
		byte[] array8 = LianLiProtocol.SetRgbEnvelopes(new byte[6], new byte[6], 26, new byte[312], 4, 50)[0];
		byte[] array9 = LianLiProtocol.SetRgbEnvelopes(new byte[6], new byte[6], 26, new byte[312], 4, 100)[0];
		byte[] array10 = LianLiProtocol.SetRgbEnvelopes(new byte[6], new byte[6], 13, new byte[312], 8, 50, Tinyuz.Compress(new byte[312]))[0];
		t.Check("proto/effect-identity-changes-with-timing", !array8.AsSpan(14, 4).SequenceEqual(array9.AsSpan(14, 4)));
		t.Check("proto/effect-identity-changes-with-frame-layout", !array8.AsSpan(14, 4).SequenceEqual(array10.AsSpan(14, 4)));
		t.Throws<ArgumentException>("proto/zero-animation-interval-refused", () =>
		{
			LianLiProtocol.SetRgbEnvelopes(new byte[6], new byte[6], 26, new byte[312], 4, 0);
		});
		t.Throws<ArgumentException>("proto/overflow-animation-interval-refused", () =>
		{
			LianLiProtocol.SetRgbEnvelopes(new byte[6], new byte[6], 26, new byte[312], 4, 40960);
		});
	}

	private static void Guard(RgbTest t)
	{
		LianLiGuard g = new LianLiGuard
		{
			Master = new byte[6] { 1, 2, 3, 4, 5, 6 }
		};
		g.KnownTargets.Add("090909090909");
		byte[] speed = LianLiProtocol.Envelope(16, new byte[6] { 9, 9, 9, 9, 9, 9 }, g.Master);
		byte[] save = LianLiProtocol.Envelope(21, new byte[6] { 9, 9, 9, 9, 9, 9 }, g.Master);
		byte[] other = LianLiProtocol.Envelope(32, new byte[6] { 8, 8, 8, 8, 8, 8 }, g.Master);
		byte[] spoof = LianLiProtocol.Envelope(32, new byte[6] { 9, 9, 9, 9, 9, 9 }, new byte[6] { 6, 5, 4, 3, 2, 1 });
		byte[] ok = LianLiProtocol.Envelope(32, new byte[6] { 9, 9, 9, 9, 9, 9 }, g.Master);
		byte[] hbAimed = LianLiProtocol.Envelope(20, new byte[6] { 9, 9, 9, 9, 9, 9 }, g.Master);
		t.Check("guard/refuses-speed-pairing-12-10", Refused(() =>
		{
			g.CheckEnvelope(speed, 1);
		}));
		t.Check("guard/refuses-save-12-15", Refused(() =>
		{
			g.CheckEnvelope(save, 1);
		}));
		t.Check("guard/refuses-unknown-target-and-spoofed-master", Refused(() =>
		{
			g.CheckEnvelope(other, 1);
		}) && Refused(() =>
		{
			g.CheckEnvelope(spoof, 1);
		}));
		t.Check("guard/refuses-broadcast-rgb-and-aimed-heartbeat", Refused(() =>
		{
			g.CheckEnvelope(ok, byte.MaxValue);
		}) && Refused(() =>
		{
			g.CheckEnvelope(hbAimed, byte.MaxValue);
		}));
		t.Check("guard/allows-rgb-to-known", !Refused(() =>
		{
			g.CheckEnvelope(ok, 1);
		}));
		byte[] junk = LianLiProtocol.ConnectRequest(8);
		junk[5] = 1;
		t.Check("guard/control-shapes", Refused(() =>
		{
			g.CheckControl(junk, toReceiver: false);
		}) && Refused(() =>
		{
			g.CheckControl(LianLiProtocol.ConnectRequest(8), toReceiver: true);
		}) && Refused(() =>
		{
			g.CheckControl(LianLiProtocol.DiscoveryRequest(1), toReceiver: false);
		}) && !Refused(() =>
		{
			g.CheckControl(LianLiProtocol.DiscoveryRequest(2), toReceiver: true);
		}));
		static bool Refused(Action a)
		{
			try
			{
				a();
				return false;
			}
			catch (InvalidOperationException)
			{
				return true;
			}
		}
	}

	private static void LcdVideoMode(RgbTest t)
	{
		byte[] start = LianLiProtocol.VideoStart();
		t.Check("video/start-golden-64", start.Length == 64 && start[0] == 17 && start[1] == 1 && start.Skip(2).All((byte b) => b == 0));
		byte[] last = LianLiProtocol.VideoPreparation(254, 39);
		t.Check("video/preparation-golden-boundary", last.Length == 64 && last.Take(4).SequenceEqual(B("10 FE 27 FF")) && last.Skip(4).All((byte b) => b == 0));
		t.Throws<ArgumentOutOfRangeException>("video/index-255-refused", () =>
		{
			LianLiProtocol.VideoPreparation(255, 8);
		});
		t.Throws<ArgumentOutOfRangeException>("video/channel-zero-refused", () =>
		{
			LianLiProtocol.VideoPreparation(0, 0);
		});
		LianLiGuard guard = new LianLiGuard
		{
			Master = new byte[6] { 1, 2, 3, 4, 5, 6 }
		};
		t.Throws<InvalidOperationException>("video/unowned-guard-refused", () =>
		{
			guard.CheckVideoPreparation(start, 3, 8, start: true);
		});
		guard.KnownTargets.Add("090909090909");
		guard.CheckVideoPreparation(start, 3, 8, start: true);
		guard.CheckVideoPreparation(LianLiProtocol.VideoPreparation(2, 8), 3, 8, start: false);
		t.Check("video/exact-owned-guard-accepted", ok: true);
		byte[] junk = LianLiProtocol.VideoPreparation(0, 8);
		junk[4] = 1;
		t.Throws<InvalidOperationException>("video/nonzero-payload-refused", () =>
		{
			guard.CheckVideoPreparation(junk, 3, 8, start: false);
		});
		t.Throws<InvalidOperationException>("video/outside-discovery-index-refused", () =>
		{
			guard.CheckVideoPreparation(last, 3, 39, start: false);
		});
		t.Throws<InvalidOperationException>("video/speed-pairing-not-preparation", () =>
		{
			guard.CheckVideoPreparation(LianLiProtocol.Envelope(16, new byte[6], guard.Master), 3, 8, start: false);
		});
		t.Throws<InvalidOperationException>("video/empty-inventory-refused", () =>
		{
			guard.CheckVideoPreparation(start, 0, 8, start: true);
		});
		Rig r = new Rig();
		LianLiWirelessDevice lianLiWirelessDevice = r.Build();
		int count = r.D.Envelopes.Count;
		List<long> times = new List<long>();
		r.D.BeforeVideoWrite = () =>
		{
			times.Add(r.C.NowMs);
		};
		t.Check("video/never-started-by-rgb-discovery", r.D.VideoStarts.Count == 0 && r.D.VideoFrames.Count == 0);
		t.Check("video/prepares-existing-owner", lianLiWirelessDevice.EnsureLcdVideoMode(() => true) == null && lianLiWirelessDevice.LcdVideoModeReady);
		t.Check("video/exact-discovered-group-count", r.D.VideoStarts.Count == 1 && r.D.VideoFrames.Count == 3 && ((IEnumerable<byte[]>)r.D.VideoFrames).Select((Func<byte[], int>)((byte[] f) => f[1])).SequenceEqual(new int[3] { 0, 1, 2 }) && r.D.VideoFrames.All((byte[] f) => f.Length == 64 && f[0] == 16 && f[2] == 8 && f[3] == byte.MaxValue && f.Skip(4).All((byte b) => b == 0)));
		t.Check("video/paced-start-and-groups", times.Count == 4 && times[1] - times[0] >= 2 && times[2] - times[1] >= 1 && times[3] - times[2] >= 1 && r.C.NowMs - times[3] >= 5);
		t.Check("video/no-rgb-replacement-or-new-handles", r.D.Envelopes.Count == count && r.D.Opens == 1 && r.D.Disposed == 0 && lianLiWirelessDevice.Uploads == 0);
		long nowMs = r.C.NowMs;
		t.Check("video/cached-no-io", lianLiWirelessDevice.EnsureLcdVideoMode(() => true) == null && times.Count == 4 && r.C.NowMs == nowMs);
		lianLiWirelessDevice.Reinit(RgbReinitReason.ReOwn);
		t.Check("video/reinit-invalidates", !lianLiWirelessDevice.LcdVideoModeReady && lianLiWirelessDevice.EnsureLcdVideoMode(() => true) == null && r.D.VideoStarts.Count == 2);
		lianLiWirelessDevice.Close();
		int count2 = times.Count;
		t.Check("video/closed-owner-no-io", lianLiWirelessDevice.EnsureLcdVideoMode(() => true) == "wireless_rf_unavailable" && !lianLiWirelessDevice.LcdVideoModeReady && times.Count == count2 && r.D.WritesAfterDispose == 0);
		bool owned = true;
		Rig denied = new Rig();
		LianLiWirelessDevice lianLiWirelessDevice2 = denied.Build(() => owned);
		owned = false;
		t.Check("video/foreign-owner-no-io", lianLiWirelessDevice2.EnsureLcdVideoMode(() => true) == "wireless_rf_unavailable" && denied.D.VideoStarts.Count == 0);
		owned = true;
		t.Check("video/cancelled-before-start-no-io", lianLiWirelessDevice2.EnsureLcdVideoMode(() => false) == "wireless_rf_busy" && denied.D.VideoStarts.Count == 0);
		bool requested = true;
		denied.D.BeforeVideoWrite = () =>
		{
			if (denied.D.VideoStarts.Count > 0)
			{
				requested = false;
			}
		};
		t.Check("video/cancel-between-groups", lianLiWirelessDevice2.EnsureLcdVideoMode(() => requested) == "wireless_rf_busy" && denied.D.VideoStarts.Count == 1 && denied.D.VideoFrames.Count == 1 && !lianLiWirelessDevice2.LcdVideoModeReady);
		denied.D.BeforeVideoWrite = null;
		t.Check("video/partial-preparation-retried-completely", lianLiWirelessDevice2.EnsureLcdVideoMode(() => true) == null && denied.D.VideoStarts.Count == 2 && denied.D.VideoFrames.Count == 4);
		lianLiWirelessDevice2.Close();
		Rig rig = new Rig();
		LianLiWirelessDevice lianLiWirelessDevice3 = rig.Build();
		rig.D.FailVideoWrite = true;
		t.Check("video/write-failure-not-cached", lianLiWirelessDevice3.EnsureLcdVideoMode(() => true) == "wireless_rf_io" && !lianLiWirelessDevice3.LcdVideoModeReady);
		lianLiWirelessDevice3.Close();
		Rig rig2 = new Rig();
		LianLiWirelessDevice concurrentDev = rig2.Build();
		Task<string>[] array = (from _ in Enumerable.Range(0, 8)
			select Task.Run(() => concurrentDev.EnsureLcdVideoMode(() => true))).ToArray();
		Task[] tasks = array;
		Task.WaitAll(tasks);
		t.Check("video/concurrent-callers-one-preparation", array.All((Task<string> j) => j.Result == null) && rig2.D.VideoStarts.Count == 1 && rig2.D.VideoFrames.Count == 3);
		concurrentDev.Close();
		Rig rig3 = new Rig();
		rig3.D.Add(241, 1, 99, 4);
		LianLiWirelessDevice lianLiWirelessDevice4 = rig3.Build();
		t.Check("video/unknown-rgb-layout-still-prepares-owned-record", lianLiWirelessDevice4.Zones.Count == 3 && lianLiWirelessDevice4.EnsureLcdVideoMode(() => true) == null && rig3.D.VideoFrames.Count == 4);
		lianLiWirelessDevice4.Close();
		Rig rig4 = new Rig();
		LianLiWirelessDevice lianLiWirelessDevice5 = rig4.Build();
		lianLiWirelessDevice5.EnsureLcdVideoMode(() => true);
		rig4.Apply(Hw(HwMode.Rainbow, Red));
		t.Check("video/effect-status-does-not-reset-video-cache", lianLiWirelessDevice5.LcdVideoModeReady && rig4.D.VideoStarts.Count == 1);
		rig4.D.Add(241, 1, 99, 4);
		rig4.Apply(Hw(HwMode.Cycle, Red));
		t.Check("video/new-discovery-identity-invalidates-cache", !lianLiWirelessDevice5.LcdVideoModeReady && lianLiWirelessDevice5.EnsureLcdVideoMode(() => true) == null && rig4.D.VideoStarts.Count == 2 && rig4.D.VideoFrames.Count == 7);
		lianLiWirelessDevice5.Close();
		Rig rig5 = new Rig();
		LianLiWirelessDevice lianLiWirelessDevice6 = rig5.Build();
		lianLiWirelessDevice6.EnsureLcdVideoMode(() => true);
		t.Check("video/new-connection-requires-fresh-discovery", rig5.Link.Connect(200) && !lianLiWirelessDevice6.LcdVideoModeReady && lianLiWirelessDevice6.EnsureLcdVideoMode(() => true) == "wireless_rf_unavailable" && rig5.D.VideoStarts.Count == 1);
		rig5.Link.Discover();
		t.Check("video/new-connection-prepares-after-discovery", lianLiWirelessDevice6.EnsureLcdVideoMode(() => true) == null && rig5.D.VideoStarts.Count == 2);
		lianLiWirelessDevice6.Close();
	}

	private static RgbOutput Hw(HwMode m, Rgb8 c, int speed = 50, int bright = 100)
	{
		return new RgbOutput
		{
			Kind = RgbOutputKind.Hw,
			Hw = Enumerable.Repeat(new RgbHwIntent(m, c, speed, bright), 3).ToArray()
		};
	}

	private static bool Drop(IRgbPortControl port, out long at)
	{
		at = long.MinValue;
		if (port is IRgbFrameDropSource rgbFrameDropSource)
		{
			return rgbFrameDropSource.TakeFrameDrop(out at);
		}
		return false;
	}

	private static RgbFrameOutcome Outcome(IRgbDevice device)
	{
		if (!(device is IRgbFrameOutcomeSource rgbFrameOutcomeSource))
		{
			return RgbFrameOutcome.Unknown;
		}
		return rgbFrameOutcomeSource.TakeFrameOutcome();
	}

	private static void Device(RgbTest t)
	{
		Rig rig = new Rig();
		LianLiWirelessDevice lianLiWirelessDevice = rig.Build();
		t.Check("dev/connected-channel-8-first", rig.D.TxControl.Count >= 1 && rig.D.TxControl[0][1] == 8 && lianLiWirelessDevice.FieldLine.Contains("ch=8"));
		t.Check("dev/three-groups-78-78-26", lianLiWirelessDevice.Zones.Count == 3 && string.Join(",", lianLiWirelessDevice.Zones.Select((RgbZone z) => z.LedCount)) == "78,78,26" && lianLiWirelessDevice.Zones.All((RgbZone z) => z.Group == RgbGroup.Argb && z.Kind == RgbZoneKind.ArgbHeader && z.MaxLeds == 0));
		int ok;
		if (lianLiWirelessDevice != null)
		{
			RgbFanInfo fans = ((IRgbDeviceExtras)lianLiWirelessDevice).Fans;
			if ((object)fans != null && fans.Brand == "lianli" && fans.Fans == 7 && fans.Groups == 3)
			{
				IReadOnlyList<string> namedZones = ((IRgbDeviceExtras)lianLiWirelessDevice).NamedZones;
				if (namedZones != null)
				{
					ok = ((namedZones.Count == 0) ? 1 : 0);
					goto IL_013a;
				}
			}
		}
		ok = 0;
		goto IL_013a;
		IL_013a:
		t.Check("dev/extras-7-fans-3-groups", (byte)ok != 0);
		RgbDeviceCaps caps = lianLiWirelessDevice.Caps;
		t.Check("dev/caps", (object)caps != null && caps.HwModes == (RgbHwModes.Static | RgbHwModes.Breath | RgbHwModes.Cycle | RgbHwModes.Rainbow) && caps.PreferHwForFree);
		t.Check("dev/heartbeat-at-start-and-timer", Enumerable.Count(rig.D.Envelopes, (byte[] e) => e[1] == 20) == 1 && rig.Timers.Count == 1);
		rig.Timers[0]();
		rig.Timers[0]();
		t.Check("dev/heartbeat-tick-broadcast", Enumerable.Count(rig.D.Envelopes, (byte[] e) => e[1] == 20) == 3 && rig.D.Envelopes.Where((byte[] e) => e[1] == 20).All((byte[] e) => e.Skip(2).Take(6).All((byte b) => b == 0)));
		rig.Apply(Hw(HwMode.Static, Red));
		t.Check("static/one-frame-per-group", rig.D.Groups.All((LianLiSimDongle.Group g) => g.Uploads == 1 && g.LastFrames == 1));
		t.Check("static/all-red", rig.D.Groups.All((LianLiSimDongle.Group g) =>
		{
			byte[] raw = g.LastRaw;
			return raw != null && Enumerable.Range(0, raw.Length / 3).All((int i) => raw[i * 3] == byte.MaxValue && raw[i * 3 + 1] == 0 && raw[i * 3 + 2] == 0);
		}));
		int rgb = rig.Rgb;
		rig.Apply(Hw(HwMode.Static, Red));
		t.Eq("static/same-no-traffic", rgb, rig.Rgb);
		t.Check("health/active", lianLiWirelessDevice.Health == DeviceHealthState.Active);
		rig.Apply(new RgbOutput
		{
			Kind = RgbOutputKind.Off
		});
		t.Check("off/all-black", rig.D.Groups.All((LianLiSimDongle.Group g) =>
		{
			byte[] lastRaw2 = g.LastRaw;
			return lastRaw2 != null && lastRaw2.All((byte b) => b == 0);
		}));
		Rgb8[] frame = (from i in Enumerable.Range(0, 182)
			select (i >= 78) ? new Rgb8(0, 0, (byte)(i % 200 + 1)) : Red).ToArray();
		rig.Apply(new RgbOutput
		{
			Kind = RgbOutputKind.Frame,
			Frame = frame
		});
		byte[] lastRaw = rig.D.Groups[1].LastRaw;
		t.Check("frame/per-led-in-zone-order", rig.D.Groups[0].LastRaw.Take(3).SequenceEqual(new byte[3] { 255, 0, 0 }) && lastRaw[2] == 79);
		lianLiWirelessDevice.Close();
		t.Check("close/timer-and-pipes", rig.TimersDisposed == 1 && rig.D.Disposed == 2);
		t.Check("sweep/only-14-and-20", rig.D.Envelopes.All((byte[] e) =>
		{
			byte b = e[1];
			return (b == 20 || b == 32) ? true : false;
		}));
	}

	private static void Strimer(RgbTest t)
	{
		Rig r = new Rig();
		LianLiSimDongle.Group[] source = r.D.Groups.ToArray();
		LianLiSimDongle.Group obj = r.D.Add(241, 1, 0, 3);
		obj.Type = 2;
		LianLiWirelessDevice device = r.Build();
		RgbStrimerSettings rgbStrimerSettings = new RgbStrimerSettings("wave", "right", 100, 100);
		int ok;
		if (device.HasStrimer)
		{
			(string, int, int) tuple = device.StrimerGeometry.Single();
			ok = ((tuple.Item2 == 6 && tuple.Item3 == 22) ? 1 : 0);
		}
		else
		{
			ok = 0;
		}
		t.Check("strimer/discovery-24-pin-geometry", (byte)ok != 0);
		Apply(rgbStrimerSettings);
		byte[] lastRaw = obj.LastRaw;
		t.Check("strimer/static-source-animates-cable-only", obj.LastFrames >= 4 && lastRaw != null && lastRaw.Length == 396 * obj.LastFrames && !lastRaw.AsSpan(0, 396).SequenceEqual(lastRaw.AsSpan(396, 396)) && source.All((LianLiSimDongle.Group fan) => fan.LastFrames == 1 && SolidRed(fan.LastRaw)));
		Apply(rgbStrimerSettings with
		{
			Direction = "left"
		});
		int ok2;
		if (lastRaw != null)
		{
			byte[] lastRaw2 = obj.LastRaw;
			if (lastRaw2 != null && !lastRaw2.SequenceEqual(lastRaw))
			{
				ok2 = (source.All((LianLiSimDongle.Group fan) => fan.LastFrames == 1 && SolidRed(fan.LastRaw)) ? 1 : 0);
				goto IL_019e;
			}
		}
		ok2 = 0;
		goto IL_019e;
		IL_0236:
		int ok3;
		t.Check("strimer/hold-replaces-loop-with-one-frame", (byte)ok3 != 0);
		device.Close();
		return;
		IL_019e:
		t.Check("strimer/direction-changes-cable-output", (byte)ok2 != 0);
		r.H.SetPolicy(RgbPolicy.HoldGame);
		Apply(rgbStrimerSettings);
		if (obj.LastFrames == 1)
		{
			byte[] lastRaw3 = obj.LastRaw;
			if (lastRaw3 != null && lastRaw3.Length == 396 && lastRaw3.Any((byte b) => b > 0))
			{
				ok3 = (source.All((LianLiSimDongle.Group fan) => fan.LastFrames == 1 && SolidRed(fan.LastRaw)) ? 1 : 0);
				goto IL_0236;
			}
		}
		ok3 = 0;
		goto IL_0236;
		void Apply(RgbStrimerSettings strimer)
		{
			r.Apply(new RgbOutput
			{
				Kind = RgbOutputKind.Hw,
				Hw = Enumerable.Repeat(new RgbHwIntent(HwMode.Static, Red, 50, 100), device.Zones.Count).ToArray(),
				Strimer = strimer
			});
		}
		static bool SolidRed(byte[]? bytes)
		{
			if (bytes != null && bytes.Length > 0)
			{
				return bytes.Select((byte b, int i) => b == ((i % 3 == 0) ? 255 : 0)).All((bool result) => result);
			}
			return false;
		}
	}

	private static void Loops(RgbTest t)
	{
		Rig rig = new Rig();
		rig.Build();
		rig.Apply(Hw(HwMode.Rainbow, Red, 100));
		LianLiSimDongle.Group obj = rig.D.Groups[0];
		t.Check("rainbow/loop-uploaded", rig.D.Groups.All((LianLiSimDongle.Group g) => g.Uploads == 1 && g.LastFrames >= 4) && obj.LastFrames <= 32, "frames " + string.Join(",", rig.D.Groups.Select((LianLiSimDongle.Group g) => g.LastFrames)));
		int num = (int)Math.Round(1.5 / (double)obj.LastFrames * 1000.0 * 1.6);
		t.Check("rainbow/interval-is-one-period", Math.Abs(obj.LastInterval - num) <= 2, "interval " + obj.LastInterval + " want " + num);
		t.Check("rainbow/loop-under-size-cap", rig.D.Groups.All((LianLiSimDongle.Group g) => g.LastCompressed <= 2400));
		t.Check("rainbow/discovery-echo-checked", rig.D.RxControl.Count >= 2);
		byte[] lastRaw = obj.LastRaw;
		int num2 = 78;
		t.Check("rainbow/frames-differ", !lastRaw.AsSpan(0, num2 * 3).SequenceEqual(lastRaw.AsSpan(num2 * 3, num2 * 3)));
		PremiumDef premiumDef = RgbCatalog.ById("lava");
		RgbPremIntent prem = new RgbPremIntent("lava", premiumDef.MotionFor(PremStyle.Default), premiumDef.PaletteHex.Select((string h) => RgbFxMath.H2R(h).ToRgb8()).ToArray(), 50, FxDir.U, PremStyle.Default, 90);
		int num3 = rig.D.Groups.Sum((LianLiSimDongle.Group g) => g.Uploads);
		rig.Apply(new RgbOutput
		{
			Kind = RgbOutputKind.Frame,
			Frame = new Rgb8[182],
			Streaming = true,
			Prem = prem
		});
		t.Check("prem/lava-loop-per-group", rig.D.Groups.Sum((LianLiSimDongle.Group g) => g.Uploads) == num3 + 3 && rig.D.Groups.All((LianLiSimDongle.Group g) => g.LastFrames > 1));
		byte[] lastFrame = obj.LastRaw.AsSpan((obj.LastFrames - 1) * num2 * 3, num2 * 3).ToArray();
		byte[] first = obj.LastRaw.AsSpan(0, num2 * 3).ToArray();
		int num4 = Enumerable.Range(0, lastFrame.Length).Max((int i) => Math.Abs(lastFrame[i] - first[i]));
		t.Check("prem/loop-seam-blended", num4 < 90, "seam " + num4);
		int num5 = Enumerable.Range(0, first.Length / 3).Count((int i) => first[i * 3] > first[i * 3 + 1] && first[i * 3] > first[i * 3 + 2]);
		t.Check("prem/lava-is-red-orange", (double)num5 > (double)num2 * 0.8, "red-dominant " + num5);
		num3 = rig.D.Groups.Sum((LianLiSimDongle.Group g) => g.Uploads);
		rig.Apply(new RgbOutput
		{
			Kind = RgbOutputKind.Frame,
			Frame = new Rgb8[182],
			Streaming = true,
			Prem = prem
		});
		t.Eq("prem/same-effect-no-traffic", num3, rig.D.Groups.Sum((LianLiSimDongle.Group g) => g.Uploads));
		Rig rig2 = new Rig();
		rig2.Build();
		rig2.D.RejectAbove = 0;
		PremiumDef premiumDef2 = RgbCatalog.ById("nebula");
		RgbPremIntent prem2 = new RgbPremIntent("nebula", premiumDef2.MotionFor(PremStyle.Default), premiumDef2.PaletteHex.Select((string h) => RgbFxMath.H2R(h).ToRgb8()).ToArray(), 50, FxDir.R, PremStyle.Default, 100);
		rig2.Apply(new RgbOutput
		{
			Kind = RgbOutputKind.Frame,
			Frame = new Rgb8[182],
			Streaming = true,
			Prem = prem2
		});
		t.Check("prem/not-echoed-retried-with-fewer-frames", rig2.D.Groups.All((LianLiSimDongle.Group g) => g.Uploads == 2) && rig2.D.Groups.All((LianLiSimDongle.Group g) => g.LastFrames <= 16), string.Join(",", rig2.D.Groups.Select((LianLiSimDongle.Group g) => g.Uploads + ":" + g.LastFrames)));
		int num6 = rig2.D.Groups.Sum((LianLiSimDongle.Group g) => g.Uploads);
		rig2.Apply(new RgbOutput
		{
			Kind = RgbOutputKind.Frame,
			Frame = new Rgb8[182],
			Streaming = true,
			Prem = prem2
		});
		t.Check("prem/unconfirmed-cooldown-prevents-upload-storm", rig2.D.Groups.Sum((LianLiSimDongle.Group g) => g.Uploads) == num6);
		rig2.C.Sleep(3000);
		rig2.D.RejectAbove = int.MaxValue;
		rig2.Apply(new RgbOutput
		{
			Kind = RgbOutputKind.Frame,
			Frame = new Rgb8[182],
			Streaming = true,
			Prem = prem2
		});
		t.Check("prem/unconfirmed-loop-not-cached-as-applied", rig2.D.Groups.All((LianLiSimDongle.Group g) => g.Uploads == 3));
		Rig rig3 = new Rig();
		rig3.Build();
		rig3.D.EchoDelayPolls = 3;
		rig3.Apply(Hw(HwMode.Rainbow, Red, 100));
		t.Check("rainbow/delayed-echo-preserves-full-frame-count", rig3.D.Groups.All((LianLiSimDongle.Group g) => g.Uploads == 1));
		t.Check("rainbow/confirmation-poll-keeps-clock-heartbeat", Enumerable.Count(rig3.D.Envelopes, (byte[] e) => e[1] == 20) >= 2);
		Rig rig4 = new Rig();
		rig4.Build();
		rig4.D.DeduplicateEffect = true;
		rig4.Apply(Hw(HwMode.Rainbow, Red, 100));
		int[] oldIntervals = rig4.D.Groups.Select((LianLiSimDongle.Group g) => g.AcceptedIntervalHundredths).ToArray();
		rig4.Apply(Hw(HwMode.Rainbow, Red));
		t.Check("rainbow/speed-edit-not-accepted-from-old-tag", rig4.D.Groups.All((LianLiSimDongle.Group g) => g.IgnoredSameEffect == 0) && rig4.D.Groups.Where((LianLiSimDongle.Group g, int i) => g.AcceptedIntervalHundredths != oldIntervals[i]).Count() == rig4.D.Groups.Count);
		Rig rig5 = new Rig();
		LianLiWirelessDevice lianLiWirelessDevice = rig5.Build();
		rig5.D.RejectAbove = 0;
		rig5.Apply(Hw(HwMode.Rainbow, Red));
		t.Check("rainbow/unconfirmed-free-loop-requests-owner-gated-retry", Drop(lianLiWirelessDevice.Port, out var at) && at == rig5.C.NowMs + 3000 && !Drop(lianLiWirelessDevice.Port, out var at2));
		t.Check("rainbow/unconfirmed-free-loop-outcome-deferred", Outcome(lianLiWirelessDevice) == RgbFrameOutcome.Deferred);
		rig5.C.Advance(3000L);
		rig5.D.RejectAbove = int.MaxValue;
		rig5.Apply(Hw(HwMode.Rainbow, Red));
		t.Check("rainbow/retry-confirms-and-clears-drop", !Drop(lianLiWirelessDevice.Port, out at2) && Outcome(lianLiWirelessDevice) == RgbFrameOutcome.CompletedChanged);
		int uploads = rig5.Dev.Uploads;
		rig5.Apply(Hw(HwMode.Rainbow, Red));
		t.Check("rainbow/confirmed-loop-outcome-unchanged", rig5.Dev.Uploads == uploads && Outcome(lianLiWirelessDevice) == RgbFrameOutcome.CompletedUnchanged);
		Rig rig6 = new Rig();
		LianLiWirelessDevice lianLiWirelessDevice2 = rig6.Build();
		rig6.H.SetPolicy(RgbPolicy.HoldGame);
		rig6.D.RejectAbove = 0;
		rig6.Apply(Hw(HwMode.Rainbow, Red));
		t.Check("rainbow/unconfirmed-hold-loop-does-not-schedule-retry", !Drop(lianLiWirelessDevice2.Port, out at2) && !lianLiWirelessDevice2.Port.BeginBurst(rig6.Rev) && Outcome(lianLiWirelessDevice2) == RgbFrameOutcome.Deferred);
		Rig rig7 = new Rig();
		LianLiWirelessDevice lianLiWirelessDevice3 = rig7.Build();
		rig7.D.RejectAbove = 0;
		rig7.Apply(Hw(HwMode.Rainbow, Red));
		rig7.D.RejectAbove = int.MaxValue;
		rig7.Apply(Hw(HwMode.Static, Red));
		int uploads2 = rig7.Dev.Uploads;
		rig7.C.Advance(3000L);
		rig7.Timers[0]();
		t.Check("rainbow/new-static-scene-clears-pending-retry", !Drop(lianLiWirelessDevice3.Port, out at2) && rig7.Dev.Uploads == uploads2);
		Rig rig8 = new Rig();
		rig8.Build();
		rig8.D.Groups[2].Reject = true;
		rig8.Apply(Hw(HwMode.Rainbow, Red));
		rig8.C.Advance(3000L);
		rig8.Apply(Hw(HwMode.Rainbow, Red));
		t.Check("rainbow/retry-does-not-restart-confirmed-groups", rig8.D.Groups[0].Uploads == 1 && rig8.D.Groups[1].Uploads == 1 && rig8.D.Groups[2].Uploads == 4);
		rig8.D.Groups[2].Reject = false;
		rig8.C.Advance(3000L);
		rig8.Apply(Hw(HwMode.Rainbow, Red));
		t.Check("rainbow/missing-group-recovery-commits-whole-loop", rig8.D.Groups[0].Uploads == 1 && rig8.D.Groups[1].Uploads == 1 && rig8.D.Groups[2].Uploads == 5 && !Drop(rig8.Dev.Port, out at2));
		Rig rig9 = new Rig();
		rig9.D.Groups.Clear();
		rig9.D.Add(17, 2, 33, 2, right: true);
		rig9.Build();
		Rgb8[] frame = (from i in Enumerable.Range(0, 52)
			select (i >= 26) ? new Rgb8(0, 0, byte.MaxValue) : Red).ToArray();
		rig9.Apply(new RgbOutput
		{
			Kind = RgbOutputKind.Frame,
			Frame = frame
		});
		byte[] lastRaw2 = rig9.D.Groups[0].LastRaw;
		t.Check("right-attach/fans-reversed", lastRaw2[2] == byte.MaxValue && lastRaw2[0] == 0 && lastRaw2[78] == byte.MaxValue && lastRaw2[80] == 0);
	}

	private static void LimitsAndHeartbeat(RgbTest t)
	{
		Rig r = new Rig();
		r.D.Groups.Clear();
		r.D.Add(17, 1, 27, 1);
		r.D.Add(34, 4, 59, 2);
		r.Build();
		byte[] raw = new byte[2496];
		new Random(41).NextBytes(raw);
		t.Check("budget/208-led-four-frame-fixture-exceeds-payload-budget", Tinyuz.Compress(raw).Length > 2400 && Tinyuz.Compress(raw).Length <= 12288);
		Func<int, int, double, Rgb8> colours = (int g, int i, double time) =>
		{
			int num = (Math.Clamp((int)Math.Floor(time / 0.8), 0, 3) * 208 + i) * 3;
			return new Rgb8(raw[num], raw[num + 1], raw[num + 2]);
		};
		MethodInfo upload = typeof(LianLiWirelessDevice).GetMethod("UploadLoop", BindingFlags.Instance | BindingFlags.NonPublic);
		Loop("oversized-scene", colours);
		t.Check("budget/preflight-rejects-minimum-loop-before-any-rgb", r.D.Groups[1].Uploads == 0 && r.Rgb == 0);
		t.Check("budget/rejection-is-explicit-without-bus-fault-or-retry", Outcome(r.Dev) == RgbFrameOutcome.Failed && !Drop(r.Dev.Port, out var at) && r.Dev.Health == DeviceHealthState.Identified);
		r.C.Advance(3000L);
		Loop("oversized-scene", colours);
		t.Check("budget/rejected-scene-never-cached-as-applied", r.Rgb == 0 && Outcome(r.Dev) == RgbFrameOutcome.Failed);
		Loop("small-scene", (int _, int _, double _) => Red);
		t.Check("budget/smaller-scene-remains-usable-without-reconnect", r.D.Groups.All((LianLiSimDongle.Group g) => g.Uploads == 1 && g.LastFrames == 32 && g.LastCompressed <= 2400) && Outcome(r.Dev) == RgbFrameOutcome.CompletedChanged);
		r.Dev.Close();
		Rig rig = new Rig();
		rig.Build();
		rig.D.EchoDelayPolls = 3;
		rig.D.FailHeartbeat = true;
		rig.Apply(Hw(HwMode.Rainbow, Red));
		t.Check("heartbeat/native-failure-latches-device-before-fallback", rig.D.HeartbeatFailures == 1 && rig.Dev.Health == DeviceHealthState.Disabled && rig.D.Groups.All((LianLiSimDongle.Group g) => g.Uploads == 1));
		t.Check("heartbeat/no-discovery-or-rgb-after-terminal-heartbeat", rig.D.WritesAfterHeartbeatFailure == 0 && !Drop(rig.Dev.Port, out at) && Outcome(rig.Dev) == RgbFrameOutcome.Failed);
		rig.Apply(Hw(HwMode.Rainbow, Red, 100));
		rig.Timers[0]();
		rig.Dev.TurnOffAndClose(() => true);
		t.Check("heartbeat/terminal-device-rejects-later-output", rig.D.WritesAfterHeartbeatFailure == 0);
		void Loop(string key, Func<int, int, double, Rgb8> func)
		{
			upload.Invoke(r.Dev, new object[6] { key, func, 3.2, false, false, false });
		}
	}
}
