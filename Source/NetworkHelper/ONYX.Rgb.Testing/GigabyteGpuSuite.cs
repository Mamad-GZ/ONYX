using System;
using System.Collections.Generic;
using System.Linq;
using ONYX.Rgb.Drivers;

namespace ONYX.Rgb.Testing;

public sealed class GigabyteGpuSuite : IRgbSelftestSuite
{
	private sealed class World
	{
		public readonly RgbTrace Trace = new RgbTrace();

		public readonly FakeClock Clock = new FakeClock(1000000L);

		public readonly HoldGate Hold = new HoldGate();

		public readonly SimGpuI2cBackend Backend;

		public readonly GuardedGpuI2c G;

		public readonly GpuBusInfo Info;

		public readonly RgbDriverContext Ctx;

		public readonly GigabyteGpuFamily Family = new GigabyteGpuFamily();

		public readonly List<long> WriteTimes = new List<long>();

		public GpuI2cTarget? Target;

		public World(List<SimGpuI2cBackend> all, string quad, GpuBusType type, int busNo)
		{
			GpuQuad.TryParse(quad, out var q);
			Backend = new SimGpuI2cBackend(Trace, type);
			all.Add(Backend);
			Info = Backend.AddBus(0, busNo, q);
			Hold.SetPolicy(RgbPolicy.Animate);
			G = new GuardedGpuI2c(Backend, Info, Hold, Clock);
			Ctx = new RgbDriverContext
			{
				Clock = Clock,
				Host = RgbHostKind.Helper,
				Hold = Hold
			};
			RgbLog.ResetLatchesForTest();
			RgbSelftestRunner.Capture.Clear();
		}

		public void Reply(byte addr, params byte[] reply)
		{
			Backend.SetRawReply(Info.Key, addr, reply);
			SimGpuResponder inner = Backend.Responders[(Info.Key, addr)];
			FakeClock clock = Clock;
			List<long> times = WriteTimes;
			Backend.Responders[(Info.Key, addr)] = delegate(in GpuOp op, Span<byte> into)
			{
				if (op.Kind == GpuOpKind.RawWrite)
				{
					times.Add(clock.NowMs);
				}
				return inner(in op, into);
			};
		}

		public string DevId(byte addr)
		{
			if (Info.Key.Type != GpuBusType.Nv)
			{
				return "amd:" + Info.Quad.ToString().ToLowerInvariant() + ":" + Info.Key.BusNumber;
			}
			return "nv:" + Info.Quad.ToString().ToLowerInvariant() + ":" + Info.Key.Index + ":" + addr.ToString("x2");
		}

		public GigabyteGpuDevice? Discover(out GpuAllowRow? hit)
		{
			hit = null;
			foreach (GpuAllowRow item in GpuAllowlist.For(Info.Quad, Info.Key.Type))
			{
				if (Family.Handles(item))
				{
					GpuIdentityChannel ch = G.ForCandidate(item);
					if (Family.Identify(ch, item, Ctx, out object facts))
					{
						Target = G.Bind(ch, DevId(item.Addr7), ((GigabyteGpuFacts)facts).Caps);
						hit = item;
						return (GigabyteGpuDevice)Family.Bind(Target, item, facts, Ctx);
					}
				}
			}
			return null;
		}

		public GpuAllowRow Row(byte addr)
		{
			return GpuAllowlist.For(Info.Quad, Info.Key.Type).First((GpuAllowRow r) => r.Addr7 == addr);
		}

		public List<byte[]> WritesFrom(int callIndex)
		{
			return (from c in Backend.Calls.Skip(callIndex)
				where c.Kind == GpuOpKind.RawWrite
				select c.Data).ToList();
		}
	}

	private readonly List<SimGpuI2cBackend> _backends = new List<SimGpuI2cBackend>();

	private static readonly Rgb8 Red = new Rgb8(byte.MaxValue, 0, 0);

	private static readonly Rgb8 Green = new Rgb8(0, byte.MaxValue, 0);

	private static readonly Rgb8 Blue = new Rgb8(0, 0, byte.MaxValue);

	private static readonly Rgb8 White = new Rgb8(byte.MaxValue, byte.MaxValue, byte.MaxValue);

	private static readonly Rgb8 Orange = new Rgb8(byte.MaxValue, 128, 0);

	private static readonly Rgb8 Cyan = new Rgb8(0, byte.MaxValue, byte.MaxValue);

	private static readonly Rgb8 Magenta = new Rgb8(byte.MaxValue, 0, byte.MaxValue);

	public string Name => "gigabyte-gpu";

	public int Order => 41;

	public RgbHostKind Host => RgbHostKind.Helper;

	public void Run(RgbTest t)
	{
		OwnerCard(t);
		OwnerCardNegatives(t);
		Fusion2(t);
		Fusion1(t);
		DenyList(t);
		NvapiSequences(t);
		AdlSequences(t);
		Candidates(t);
		Isolation(t);
		HoldAndBind(t);
		Layouts(t);
		FramesAndMaps(t);
		AllowlistFacts(t);
		Elite4060Ti(t);
		NoSaveEver(t);
		SyncedEffects(t);
		DirectRefresh(t);
		DirectAlias(t);
	}

	private void DirectAlias(RgbTest t)
	{
		World world = NewWorld("10DE:2C05:1458:4181");
		world.Reply(117, 1, 1, 1, 0);
		GigabyteGpuDevice gigabyteGpuDevice = world.Discover(out GpuAllowRow hit);
		int callCount = world.Backend.CallCount;
		gigabyteGpuDevice.Apply(OutFrame(1L, true, Red, Green, Blue, White));
		List<byte[]> list = world.WritesFrom(callCount);
		t.Check("alias/owner-no-intraframe-color-pulses", list.Count == 6 && list.All((byte[] f) => f[0] == 22 && f[5] == 128 && f[6] == 128 && f[7] == 128));
		t.Check("alias/known-addresses-and-zone-sequence-retained", list.Select((byte[] f) => f[9]).SequenceEqual(new byte[6] { 0, 1, 2, 3, 4, 5 }));
		callCount = world.Backend.CallCount;
		gigabyteGpuDevice.Apply(OutFrame(2L, true, Orange, Orange, Orange, Orange));
		t.Check("alias/uniform-color-keeps-exact-brightness", world.WritesFrom(callCount).All((byte[] f) => f[5] == byte.MaxValue && f[6] == 128 && f[7] == 0));
		callCount = world.Backend.CallCount;
		gigabyteGpuDevice.Apply(OutFrame(3L, false, Red, Green, Blue, White));
		List<byte[]> list2 = world.WritesFrom(callCount);
		t.Check("alias/static-zone-mapping-unchanged", list2.Count == 6 && list2[0][5] == byte.MaxValue && list2[0][6] == 0 && list2[1][5] == 0 && list2[1][6] == byte.MaxValue && list2[2][7] == byte.MaxValue && list2.All((byte[] f) => f[0] == 18));
		World world2 = NewWorld("10DE:2C02:1458:418A");
		world2.Reply(117, 1, 1, 1, 0);
		GigabyteGpuDevice gigabyteGpuDevice2 = world2.Discover(out hit);
		callCount = world2.Backend.CallCount;
		gigabyteGpuDevice2.Apply(OutFrame(1L, true, Red, Green, Blue, White));
		List<byte[]> list3 = world2.WritesFrom(callCount);
		t.Check("alias/other-layout-retains-spatial-colors", list3.Count == 4 && list3[0][5] == byte.MaxValue && list3[0][6] == 0 && list3[1][5] == 0 && list3[1][6] == byte.MaxValue);
		string[] array = new string[3] { "lava", "onyx", "poison" };
		foreach (string text in array)
		{
			RgbSceneDto rgbSceneDto = RgbScene.Default.ToDto();
			rgbSceneDto.Smooth = true;
			rgbSceneDto.Prem = new RgbPremDto
			{
				Active = text,
				Bright = 92,
				Cfg = new Dictionary<string, RgbPremCfgDto> { [text] = new RgbPremCfgDto
				{
					Speed = 0,
					Dir = ((text == "poison") ? "l" : "u")
				} }
			};
			if (!RgbSceneValidator.TryParse(rgbSceneDto, world.Clock.UtcNow, out RgbScene scene, out string reason))
			{
				throw new InvalidOperationException("alias test scene: " + reason);
			}
			RgbDevicePlan plan = RgbResolver.Resolve(scene, gigabyteGpuDevice, RgbPolicy.Animate, premiumAllowed: true);
			RgbLedPoint[] array2 = RgbLedMap.Map(gigabyteGpuDevice);
			Rgb8[] scratch = new Rgb8[array2.Length];
			bool flag = true;
			bool flag2 = false;
			for (int num2 = 0; num2 < 30; num2++)
			{
				RgbOutput rgbOutput = RgbRenderer.Compose(plan, scene, array2, (double)num2 / 6.0, premiumAllowed: true, scratch, null, 4L);
				flag2 |= rgbOutput.Frame.Distinct().Count() > 1;
				callCount = world.Backend.CallCount;
				gigabyteGpuDevice.Apply(rgbOutput);
				List<byte[]> list4 = world.WritesFrom(callCount);
				flag &= list4.Count == 6 && list4.Select((byte[] f) => (f[5], f[6], f[7])).Distinct().Count() == 1;
			}
			t.Check("alias/real-effect-no-spatial-multiplex/" + text, flag & flag2);
		}
	}

	private void DirectRefresh(RgbTest t)
	{
		World world = NewWorld("10DE:2C05:1458:4181");
		world.Reply(117, 1, 1, 1, 0);
		GigabyteGpuDevice gigabyteGpuDevice = world.Discover(out GpuAllowRow _);
		RgbSceneValidator.TryParse(new RgbSceneDto
		{
			Smooth = true,
			Looks = new Dictionary<string, RgbLookDto> { ["all"] = new RgbLookDto
			{
				Fx = "music",
				Color = "#ff8000",
				Bright = 100,
				Speed = 50
			} }
		}, world.Clock.UtcNow, out RgbScene scene, out string _);
		RgbAudioFeed.Current = RgbAudio.Silent;
		RgbDevicePlan rgbDevicePlan = RgbResolver.Resolve(scene, gigabyteGpuDevice, RgbPolicy.Animate, premiumAllowed: false);
		RgbLedPoint[] array = RgbLedMap.Map(gigabyteGpuDevice);
		Rgb8[] scratch = new Rgb8[array.Length];
		RgbOutput rgbOutput = RgbRenderer.Compose(rgbDevicePlan, scene, array, 1.0, premiumAllowed: false, scratch, null, 1L);
		gigabyteGpuDevice.Apply(rgbOutput);
		RgbOutput rgbOutput2 = RgbRenderer.Compose(rgbDevicePlan, scene, array, 1.0, premiumAllowed: false, scratch, rgbOutput, 1L);
		t.Check("refresh/identical-animation-republished", rgbOutput.Frame.SequenceEqual(rgbOutput2.Frame) && rgbOutput != rgbOutput2 && rgbDevicePlan.RefreshUnchanged && rgbDevicePlan.Fps == 6);
		world.Clock.Advance(167L);
		int callCount = world.Backend.CallCount;
		gigabyteGpuDevice.Apply(rgbOutput2);
		List<byte[]> list = world.WritesFrom(callCount);
		t.Check("refresh/identical-direct-reaches-all-zones", list.Count == 6 && list.All((byte[] f) => f[0] == 22 && f[2] == 0) && list.Select((byte[] f) => f[9]).SequenceEqual(from i in Enumerable.Range(0, 6)
			select (byte)i));
		RgbOutput output = OutFrame(2L, false, Orange, Orange, Orange, Orange);
		gigabyteGpuDevice.Apply(output);
		callCount = world.Backend.CallCount;
		gigabyteGpuDevice.Apply(output);
		t.Check("refresh/static-still-deduplicated", world.Backend.CallCount == callCount);
		RgbPolicy[] array2 = new RgbPolicy[2]
		{
			RgbPolicy.HoldGame,
			RgbPolicy.HoldNoLease
		};
		for (int num = 0; num < array2.Length; num++)
		{
			RgbPolicy policy = array2[num];
			RgbDevicePlan rgbDevicePlan2 = RgbResolver.Resolve(scene, gigabyteGpuDevice, policy, premiumAllowed: false);
			t.Check("refresh/held-does-not-refresh/" + policy, !rgbDevicePlan2.Streaming && !rgbDevicePlan2.RefreshUnchanged);
		}
		GpuAllowRow gpuAllowRow = world.Row(117);
		GpuQuad.TryParse("10DE:2B85:1458:4180", out var q);
		RgbDeviceCaps rgbDeviceCaps = GigabyteGpuFamily.CapsFor(gpuAllowRow with
		{
			Quad = q
		});
		t.Check("refresh/other-blackwell-keeps-conservative-rate", rgbDeviceCaps.StreamMaxFps == 2 && rgbDeviceCaps.StreamKeepAlive);
		RgbDeviceCaps rgbDeviceCaps2 = GigabyteGpuFamily.CapsFor(NewWorld("10DE:2B8C:1458:41CA").Row(117));
		t.Check("refresh/no-direct-has-no-keepalive", rgbDeviceCaps2.StreamMaxFps == 0 && !rgbDeviceCaps2.StreamKeepAlive);
	}

	private void SyncedEffects(RgbTest t)
	{
		string[] array = new string[4] { "cycle", "breath", "wave", "music" };
		foreach (string text in array)
		{
			World world = NewWorld("10DE:2C05:1458:4181");
			world.Reply(117, 1, 1, 1, 0);
			GigabyteGpuDevice gigabyteGpuDevice = world.Discover(out GpuAllowRow _);
			RgbSceneValidator.TryParse(new RgbSceneDto
			{
				Smooth = true,
				Looks = new Dictionary<string, RgbLookDto> { ["all"] = new RgbLookDto
				{
					Fx = text,
					Color = "#ffffff",
					Bright = 100,
					Speed = 50
				} }
			}, world.Clock.UtcNow, out RgbScene scene, out string _);
			RgbDevicePlan rgbDevicePlan = RgbResolver.Resolve(scene, gigabyteGpuDevice, RgbPolicy.Animate, premiumAllowed: false);
			RgbLedPoint[] array2 = RgbLedMap.Map(gigabyteGpuDevice);
			Rgb8[] scratch = new Rgb8[array2.Length];
			int callCount = world.Backend.CallCount;
			RgbAudioFeed.Current = new RgbAudio(1.0, 1.0, 1.0, 1.0, 1.0);
			RgbOutput output = RgbRenderer.Compose(rgbDevicePlan, scene, array2, 1.5, premiumAllowed: false, scratch, null, 1L);
			gigabyteGpuDevice.Apply(output);
			List<byte[]> list = world.WritesFrom(callCount);
			t.Check("sync/5070ti-renderer-to-wire/" + text, rgbDevicePlan.Streaming && list.Count == 6 && list.All((byte[] f) => f[0] == 22 && f[2] == 0) && list.All((byte[] f) => f[5] == (output.Frame.Sum((Rgb8 c) => c.R) + 2) / 4 && f[6] == (output.Frame.Sum((Rgb8 c) => c.G) + 2) / 4 && f[7] == (output.Frame.Sum((Rgb8 c) => c.B) + 2) / 4) && world.WriteTimes.Last() - world.WriteTimes[world.WriteTimes.Count - 6] == 100);
			byte[] array3 = list.Last();
			TxResult txResult = world.Target.Execute(GpuOp.RawWrite(array3));
			world.Clock.Advance(20L);
			TxResult txResult2 = world.Target.Execute(GpuOp.RawWrite(array3));
			t.Check("sync/direct-core-spacing-enforced/" + text, txResult == TxResult.RateLimited && txResult2 == TxResult.Ok);
			RgbAudioFeed.Current = RgbAudio.Silent;
		}
	}

	private World NewWorld(string quad, GpuBusType type = GpuBusType.Nv, int busNo = 1)
	{
		return new World(_backends, quad, type, busNo);
	}

	private static RgbOutput OutFrame(long rev, bool streaming, params Rgb8[] leds)
	{
		return new RgbOutput
		{
			Kind = RgbOutputKind.Frame,
			Frame = leds,
			Streaming = streaming,
			Revision = rev
		};
	}

	private static RgbOutput OutHw(long rev, params RgbHwIntent[] hw)
	{
		return new RgbOutput
		{
			Kind = RgbOutputKind.Hw,
			Hw = hw,
			Revision = rev
		};
	}

	private static RgbOutput OutOff(long rev)
	{
		return new RgbOutput
		{
			Kind = RgbOutputKind.Off,
			Revision = rev
		};
	}

	private static RgbHwIntent[] Same(int n, RgbHwIntent h)
	{
		return Enumerable.Repeat(h, n).ToArray();
	}

	private static string Pad(string head, int len)
	{
		List<string> list = head.Split(' ', StringSplitOptions.RemoveEmptyEntries).ToList();
		while (list.Count < len)
		{
			list.Add("00");
		}
		return string.Join(" ", list);
	}

	private static string[] Six(string head, string tail = "00")
	{
		return (from z in Enumerable.Range(0, 6)
			select Pad(head + " " + z.ToString("X2") + " " + tail, 64)).ToArray();
	}

	private static void Frames(RgbTest t, string row, IReadOnlyList<byte[]> actual, params string[] expected)
	{
		t.Eq(row + "/count", expected.Length, actual.Count);
		for (int i = 0; i < expected.Length; i++)
		{
			t.Hex(row + "/" + i, expected[i], (i < actual.Count) ? actual[i] : Array.Empty<byte>());
		}
	}

	private static uint Crc32(ReadOnlySpan<byte> d)
	{
		uint num = uint.MaxValue;
		ReadOnlySpan<byte> readOnlySpan = d;
		for (int i = 0; i < readOnlySpan.Length; i++)
		{
			byte b = readOnlySpan[i];
			num ^= b;
			for (int j = 0; j < 8; j++)
			{
				num = (((num & 1) != 0) ? ((num >> 1) ^ 0xEDB88320u) : (num >> 1));
			}
		}
		return ~num;
	}

	private static bool SpacedExactly(IReadOnlyList<long> times, int from, long gap)
	{
		for (int i = from + 1; i < times.Count; i++)
		{
			if (times[i] - times[i - 1] != gap)
			{
				return false;
			}
		}
		return times.Count - from >= 2;
	}

	private void OwnerCard(RgbTest t)
	{
		World world = NewWorld("10DE:2C05:1458:4181");
		world.Reply(117, 1, 1, 1, 0);
		GigabyteGpuDevice gigabyteGpuDevice = world.Discover(out GpuAllowRow hit);
		t.Check("v1/identified-at-75", gigabyteGpuDevice != null && (object)hit != null && hit.Addr7 == 117 && gigabyteGpuDevice.Variant == GigabyteGpuVariant.Blackwell && gigabyteGpuDevice.Layout?.Id == "gaming");
		if (gigabyteGpuDevice != null && world.Target != null)
		{
			t.Eq("v1/two-calls", 2, world.Backend.CallCount);
			(GpuBusKey, byte, GpuOpKind, byte, byte[], int) tuple = world.Backend.Calls[0];
			t.Check("v1/query-raw-64-at-75", tuple.Item3 == GpuOpKind.RawWrite && tuple.Item2 == 117 && tuple.Item4 == 0 && tuple.Item5.Length == 64);
			t.Hex("v1/query-bytes", Pad("10 01", 64), tuple.Item5);
			t.Check("v1/query-crc32-bb51fdf7", Crc32(tuple.Item5) == 3142712823u, Crc32(tuple.Item5).ToString("x8"));
			(GpuBusKey, byte, GpuOpKind, byte, byte[], int) tuple2 = world.Backend.Calls[1];
			t.Check("v1/read-raw-4", tuple2.Item3 == GpuOpKind.RawRead && tuple2.Item6 == 4 && tuple2.Item2 == 117);
			t.Check("v1/field-line", gigabyteGpuDevice.FieldLine.Contains("10DE:2C05:1458:4181", StringComparison.Ordinal) && gigabyteGpuDevice.FieldLine.Contains("reply 01 01 01 00", StringComparison.Ordinal), gigabyteGpuDevice.FieldLine);
			t.Check("v1/device-facts", gigabyteGpuDevice.Id == "nv:10de:2c05:1458:4181:0:75" && gigabyteGpuDevice.Brand == "gigabyte" && gigabyteGpuDevice.Bus == RgbBusKind.NvI2c && gigabyteGpuDevice.Family == RgbFamily.GigabyteGpu && gigabyteGpuDevice.Name == "Gigabyte GeForce RTX 5070 Ti Gaming OC", gigabyteGpuDevice.Id + "|" + gigabyteGpuDevice.Name);
			t.Check("v1/caps-nv-slow-stream", gigabyteGpuDevice.Caps.Class == RgbClass.GpuNv && gigabyteGpuDevice.Caps.StreamMaxFps == 6 && gigabyteGpuDevice.Caps.HwModes == (RgbHwModes.Static | RgbHwModes.Breath | RgbHwModes.Cycle | RgbHwModes.Rainbow) && gigabyteGpuDevice.Caps.HwSpeed && gigabyteGpuDevice.Caps.HwBrightness && gigabyteGpuDevice.Caps.PreferHwForFree && !gigabyteGpuDevice.Caps.ReadOnly);
			t.Check("v1/zones-gaming-4", gigabyteGpuDevice.Zones.Count == 4 && gigabyteGpuDevice.Zones.All((RgbZone z) => z.Group == RgbGroup.Gpu && z.Kind == RgbZoneKind.GpuZone && z.LedCount == 1) && gigabyteGpuDevice.Zones.Select((RgbZone z) => z.Index).SequenceEqual(new int[4] { 0, 1, 2, 3 }));
			t.Eq("v1/min-spacing-120", 120, world.Target.MinSpacingMs);
			t.Check("v1/port-is-target", gigabyteGpuDevice.Port == world.Target && gigabyteGpuDevice.Port.Health == DeviceHealthState.Identified);
			int callCount = world.Backend.CallCount;
			long sleptMs = world.Clock.SleptMs;
			world.WriteTimes.Clear();
			gigabyteGpuDevice.Apply(OutFrame(1L, false, Red, Red, Red, Red));
			List<byte[]> list = world.WritesFrom(callCount);
			Frames(t, "v2", list, Six("12 01 01 00 0A FF 00 00 00"));
			t.Check("v2/crc32-zone0-7828c950", list.Count > 0 && Crc32(list[0]) == 2015938896);
			t.Check("spacing/v2-exactly-120ms", SpacedExactly(world.WriteTimes, 0, 120L) && world.WriteTimes.Count == 6, string.Join(",", world.WriteTimes));
			t.Eq("spacing/v2-slept-600ms", 600L, world.Clock.SleptMs - sleptMs);
			t.Check("v2/port-active", gigabyteGpuDevice.Port.Health == DeviceHealthState.Active);
			callCount = world.Backend.CallCount;
			gigabyteGpuDevice.Apply(OutHw(2L, new RgbHwIntent(HwMode.Static, Green, 45, 50), new RgbHwIntent(HwMode.Static, Blue, 45, 50), new RgbHwIntent(HwMode.Static, White, 45, 50), new RgbHwIntent(HwMode.Static, Orange, 45, 50)));
			Frames(t, "v3", world.WritesFrom(callCount), Pad("12 01 01 00 05 00 FF 00 00 00 00", 64), Pad("12 01 01 00 05 00 00 FF 00 01 00", 64), Pad("12 01 01 00 05 FF FF FF 00 02 00", 64), Pad("12 01 01 00 05 FF 80 00 00 03 00", 64), Pad("12 01 01 00 05 FF 80 00 00 04 00", 64), Pad("12 01 01 00 05 FF 80 00 00 05 00", 64));
			callCount = world.Backend.CallCount;
			gigabyteGpuDevice.Apply(OutHw(3L, Same(4, new RgbHwIntent(HwMode.Breath, Cyan, 40, 40))));
			Frames(t, "v4", world.WritesFrom(callCount), Six("12 01 02 03 0A 00 FF FF 00"));
			callCount = world.Backend.CallCount;
			gigabyteGpuDevice.Apply(OutHw(4L, Same(4, new RgbHwIntent(HwMode.Cycle, Red, 100, 70))));
			Frames(t, "v5", world.WritesFrom(callCount), Six("12 01 05 06 07 FF 00 00 00"));
			callCount = world.Backend.CallCount;
			int count = world.WriteTimes.Count;
			gigabyteGpuDevice.Apply(OutFrame(5L, true, Magenta, Magenta, Magenta, Magenta));
			Frames(t, "v6", world.WritesFrom(callCount), Six("16 01 00 00 0A FF 00 FF 00"));
			t.Check("sync/direct-spacing-without-mode-delay", SpacedExactly(world.WriteTimes, count, 20L) && world.WriteTimes[count] - world.WriteTimes[count - 1] >= 120);
			callCount = world.Backend.CallCount;
			gigabyteGpuDevice.Apply(OutFrame(6L, false, Magenta, Magenta, Magenta, Magenta));
			Frames(t, "v6/after-stop-static", world.WritesFrom(callCount), Six("12 01 01 00 0A FF 00 FF 00"));
			t.Check("sync/static-spacing-restored", SpacedExactly(world.WriteTimes, count + 5, 120L));
			callCount = world.Backend.CallCount;
			gigabyteGpuDevice.Apply(OutFrame(7L, false, Magenta, Magenta, Magenta, Red));
			Frames(t, "shadow/only-changed-zones", world.WritesFrom(callCount), Pad("12 01 01 00 0A FF 00 00 00 03 00", 64), Pad("12 01 01 00 0A FF 00 00 00 04 00", 64), Pad("12 01 01 00 0A FF 00 00 00 05 00", 64));
			callCount = world.Backend.CallCount;
			gigabyteGpuDevice.Apply(OutOff(8L));
			Frames(t, "v7", world.WritesFrom(callCount), Six("12 01 00 00 0A 00 00 00 00"));
			callCount = world.Backend.CallCount;
			gigabyteGpuDevice.Apply(OutOff(9L));
			t.Eq("shadow/unchanged-not-resent", callCount, world.Backend.CallCount);
			gigabyteGpuDevice.Apply(OutHw(10L, Same(4, new RgbHwIntent(HwMode.Static, Red, 50, 0))));
			t.Eq("hw/bright-0-is-off-no-traffic", callCount, world.Backend.CallCount);
			gigabyteGpuDevice.Reinit(RgbReinitReason.Resume);
			gigabyteGpuDevice.Apply(OutOff(11L));
			t.Eq("reinit/clears-shadow-full-resend", callCount + 6, world.Backend.CallCount);
			byte[] array = new byte[64];
			array[0] = 19;
			array[1] = 1;
			callCount = world.Backend.CallCount;
			t.Check("v8/save-crc32-f17f8d09", Crc32(array) == 4051668233u);
			t.Check("v8/save-refused-zero-calls", world.Target.Execute(GpuOp.RawWrite(array)) == TxResult.SaveRefused && world.Backend.CallCount == callCount);
			t.Throws<ArgumentOutOfRangeException>("v8/register-13-not-buildable", () =>
			{
				GigabyteGpuFrames.BlackwellFrame(19, 1, 0, 10, Red, 0);
			});
			t.Check("v8/device-still-usable", world.Target.Health == DeviceHealthState.Active);
			t.Check("v8/no-refused-log-from-driver", RgbSelftestRunner.Capture.Count("frame refused") == 0);
			gigabyteGpuDevice.Close();
			callCount = world.Backend.CallCount;
			gigabyteGpuDevice.Apply(OutFrame(12L, false, Blue, Blue, Blue, Blue));
			t.Eq("close/sends-nothing", callCount, world.Backend.CallCount);
		}
	}

	private void OwnerCardNegatives(RgbTest t)
	{
		World world = NewWorld("10DE:2C05:1458:4181");
		world.Reply(117, default(byte), default(byte), default(byte), default(byte));
		t.Check("v1-neg/zeros-absent", world.Discover(out GpuAllowRow hit) == null && world.Backend.CallCount == 2 && world.WritesFrom(0).Count == 1, "calls " + world.Backend.CallCount);
		World world2 = NewWorld("10DE:2C05:1458:4181");
		world2.Reply(117, 1, 3, 1, 0);
		t.Check("v1-neg/byte1-03-absent", world2.Discover(out hit) == null && world2.Backend.CallCount == 2);
		World world3 = NewWorld("10DE:2C05:1458:4181");
		world3.Reply(117, 1, 1, 2, 0);
		t.Check("v1-neg/byte2-not-01-absent", world3.Discover(out hit) == null && world3.Backend.CallCount == 2);
		World world4 = NewWorld("10DE:2C05:1458:4181");
		world4.Reply(117, 1, 1, 1, 0);
		world4.Backend.StatusNext[(world4.Info.Key, 117)] = new Queue<int>(new int[1] { -1 });
		t.Check("v1-neg/query-write-fails-no-read", world4.Discover(out hit) == null && world4.Backend.CallCount == 1 && world4.Backend.Calls[0].Kind == GpuOpKind.RawWrite);
		t.Eq("v1-neg/one-reject-line", 1, RgbSelftestRunner.Capture.Count("reject nv:10de:2c05:1458:4181:75"));
		World world5 = NewWorld("10DE:2C05:1458:4181");
		world5.Reply(117, 1, 1, 1, 0);
		world5.Backend.StatusNext[(world5.Info.Key, 117)] = new Queue<int>(new int[2] { 0, -1 });
		t.Check("v1-neg/read-fails-absent", world5.Discover(out hit) == null && world5.Backend.CallCount == 2);
		World e = NewWorld("10DE:2C05:1458:4181");
		GpuIdentityChannel ch = e.G.ForCandidate(e.Row(117));
		e.Reply(117, default(byte), default(byte), default(byte), default(byte));
		bool flag = e.Family.Identify(ch, e.Row(117), e.Ctx, out object facts);
		t.Check("v1-neg/after-absent-no-retry", !flag && facts == null && ch.State == DeviceHealthState.Rejected && !e.Family.Identify(ch, e.Row(117), e.Ctx, out object _) && e.Backend.CallCount == 2);
		t.Check("v1-neg/rejected-cannot-bind", ThrowsInvalid(() =>
		{
			e.G.Bind(ch, "x", GigabyteGpuFamily.CapsFor(e.Row(117)));
		}));
	}

	private static bool ThrowsInvalid(Action a)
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

	private void Fusion2(RgbTest t)
	{
		World world = NewWorld("10DE:2786:1458:40C6");
		world.Reply(113, 171, 16, 82, 7);
		GigabyteGpuDevice gigabyteGpuDevice = world.Discover(out GpuAllowRow hit);
		t.Check("v9/pass-at-71", gigabyteGpuDevice != null && hit?.Addr7 == 113 && gigabyteGpuDevice.Variant == GigabyteGpuVariant.Fusion2);
		if (gigabyteGpuDevice != null && world.Target != null)
		{
			Frames(t, "v9/query", world.WritesFrom(0), "AB 00 00 00 00 00 00 00");
			t.Check("v9/read-4", world.Backend.CallCount == 2 && world.Backend.Calls[1].Kind == GpuOpKind.RawRead && world.Backend.Calls[1].ReadLen == 4);
			(string, byte[])[] array = new (string, byte[])[3]
			{
				("v9/echo-abababab-rejected", new byte[4] { 171, 171, 171, 171 }),
				("v9/zeros-rejected", new byte[4]),
				("v9/ab-00-rejected-onyx-rule", new byte[4] { 171, 0, 0, 0 })
			};
			for (int i = 0; i < array.Length; i++)
			{
				(string, byte[]) tuple = array[i];
				string item = tuple.Item1;
				byte[] item2 = tuple.Item2;
				World world2 = NewWorld("10DE:2786:1458:40C6");
				world2.Reply(113, item2);
				t.Check(item, world2.Discover(out GpuAllowRow _) == null && world2.Backend.CallCount == 2 && world2.WritesFrom(0).Count == 1);
			}
			t.Check("fusion2/caps-zones-spacing", gigabyteGpuDevice.Caps.StreamMaxFps == 2 && gigabyteGpuDevice.Caps.Class == RgbClass.GpuNv && gigabyteGpuDevice.Zones.Count == 1 && world.Target.MinSpacingMs == 0);
			int callCount = world.Backend.CallCount;
			gigabyteGpuDevice.Apply(OutFrame(1L, false, Red));
			Frames(t, "v10", world.WritesFrom(callCount), "88 01 00 63 00 01 00 00", "B0 01 FF 00 00 FF 00 00", "88 01 00 63 00 02 00 00", "B0 01 FF 00 00 FF 00 00", "88 01 00 63 00 03 00 00", "B1 01 FF 00 00 00 00 00", "88 01 00 63 00 04 00 00", "40 FF 00 00 04 00 00 00", "88 01 00 63 00 05 00 00", "40 FF 00 00 05 00 00 00");
			t.Check("v10/no-sleep", world.Clock.SleptMs == 0);
			callCount = world.Backend.CallCount;
			gigabyteGpuDevice.Apply(OutHw(2L, new RgbHwIntent(HwMode.Breath, Blue, 40, 30)));
			Frames(t, "v11", world.WritesFrom(callCount), "88 02 02 63 00 01 00 00", "B0 02 00 00 FF 00 00 FF", "88 02 02 63 00 02 00 00", "B0 02 00 00 FF 00 00 FF", "88 02 02 63 00 03 00 00", "B1 02 00 00 FF 00 00 00", "88 02 02 63 00 04 00 00", "40 00 00 FF 04 00 00 00", "88 02 02 63 00 05 00 00", "40 00 00 FF 05 00 00 00");
			callCount = world.Backend.CallCount;
			gigabyteGpuDevice.Apply(OutHw(3L, new RgbHwIntent(HwMode.Breath, Blue, 40, 30)));
			t.Eq("fusion2/unchanged-sequence-not-resent", callCount, world.Backend.CallCount);
			callCount = world.Backend.CallCount;
			gigabyteGpuDevice.Apply(OutHw(4L, new RgbHwIntent(HwMode.Cycle, Blue, 100, 100)));
			Frames(t, "fusion2/cycle-mode-frames-only", world.WritesFrom(callCount), "88 03 05 63 00 01 00 00", "88 03 05 63 00 02 00 00", "88 03 05 63 00 03 00 00", "88 03 05 63 00 04 00 00", "88 03 05 63 00 05 00 00");
			callCount = world.Backend.CallCount;
			gigabyteGpuDevice.Apply(OutOff(5L));
			Frames(t, "fusion2/off-static-black", world.WritesFrom(callCount), "88 01 00 63 00 01 00 00", "B0 01 00 00 00 00 00 00", "88 01 00 63 00 02 00 00", "B0 01 00 00 00 00 00 00", "88 01 00 63 00 03 00 00", "B1 01 00 00 00 00 00 00", "88 01 00 63 00 04 00 00", "40 00 00 00 04 00 00 00", "88 01 00 63 00 05 00 00", "40 00 00 00 05 00 00 00");
			callCount = world.Backend.CallCount;
			t.Check("v12/save-refused-zero-calls", world.Target.Execute(GpuOp.RawWrite(new byte[8] { 170, 0, 0, 0, 0, 0, 0, 0 })) == TxResult.SaveRefused && world.Backend.CallCount == callCount);
			t.Check("v12/colour-frame-positive-control", world.Target.Execute(GpuOp.RawWrite(new byte[8] { 64, 0, 0, 0, 4, 0, 0, 0 })) == TxResult.Ok && world.Backend.CallCount == callCount + 1);
		}
	}

	private void Fusion1(RgbTest t)
	{
		World world = NewWorld("10DE:2503:1458:4072");
		world.Reply(99, 171, 18, 0, 0);
		GigabyteGpuDevice gigabyteGpuDevice = world.Discover(out GpuAllowRow hit);
		t.Check("v13/pass-at-63", gigabyteGpuDevice != null && hit?.Addr7 == 99 && hit.WriteLen == 4 && gigabyteGpuDevice.Variant == GigabyteGpuVariant.Fusion1);
		if (gigabyteGpuDevice != null && world.Target != null)
		{
			Frames(t, "v13/query", world.WritesFrom(0), "AB 00 00 00");
			t.Eq("v13/two-calls", 2, world.Backend.CallCount);
			World world2 = NewWorld("10DE:2503:1458:4072");
			world2.Reply(99, 171, 19, 0, 0);
			GigabyteGpuDevice gigabyteGpuDevice2 = world2.Discover(out GpuAllowRow _);
			t.Check("v13/ab-13-rejected-then-next-candidate", gigabyteGpuDevice2 == null && world2.Backend.CallCount == 3 && world2.Backend.Calls[2].Addr == 50 && world2.Backend.Calls[2].Kind == GpuOpKind.RawWrite && RgbTest.ToHex(world2.Backend.Calls[2].Data) == "AB 00 00 00 00 00 00 00", "calls " + world2.Backend.CallCount);
			int callCount = world.Backend.CallCount;
			gigabyteGpuDevice.Apply(OutHw(1L, new RgbHwIntent(HwMode.Static, Green, 50, 50)));
			Frames(t, "v13/static-green-50", world.WritesFrom(callCount), "88 01 05 32", "40 00 FF 00");
			callCount = world.Backend.CallCount;
			gigabyteGpuDevice.Apply(OutHw(2L, new RgbHwIntent(HwMode.Static, Blue, 50, 50)));
			Frames(t, "fusion1/colour-only-one-frame", world.WritesFrom(callCount), "40 00 00 FF");
			callCount = world.Backend.CallCount;
			gigabyteGpuDevice.Apply(OutHw(3L, new RgbHwIntent(HwMode.Rainbow, Blue, 100, 100)));
			Frames(t, "v13/spectrum-9-max", world.WritesFrom(callCount), "88 11 09 63");
			callCount = world.Backend.CallCount;
			gigabyteGpuDevice.Apply(OutOff(4L));
			Frames(t, "v13/off", world.WritesFrom(callCount), "88 01 05 63", "40 00 00 00");
			callCount = world.Backend.CallCount;
			t.Check("v13/save-refused-zero-calls", world.Target.Execute(GpuOp.RawWrite(new byte[4] { 170, 0, 0, 0 })) == TxResult.SaveRefused && world.Backend.CallCount == callCount);
			t.Check("v13/wrong-length-frame-refused", world.Target.Execute(GpuOp.RawWrite(new byte[8] { 64, 0, 0, 0, 0, 0, 0, 0 })) == TxResult.ShapeRefused && world.Backend.CallCount == callCount);
			t.Check("fusion1/caps", gigabyteGpuDevice.Caps.StreamMaxFps == 2 && gigabyteGpuDevice.Zones.Count == 1 && world.Target.MinSpacingMs == 0);
			World world3 = NewWorld("10DE:2484:1458:404C");
			world3.Reply(98, 171, 17, 82, 3);
			GigabyteGpuDevice gigabyteGpuDevice3 = world3.Discover(out GpuAllowRow hit3);
			t.Check("v14/pass-at-62-len-8", gigabyteGpuDevice3 != null && hit3?.Addr7 == 98 && hit3.WriteLen == 8);
			if (gigabyteGpuDevice3 != null && world3.Target != null)
			{
				Frames(t, "v14/query", world3.WritesFrom(0), "AB 00 00 00 00 00 00 00");
				callCount = world3.Backend.CallCount;
				gigabyteGpuDevice3.Apply(OutFrame(1L, false, White));
				Frames(t, "v14/static-white", world3.WritesFrom(callCount), "88 01 05 63 00 00 00 00", "40 FF FF FF 00 00 00 00");
				callCount = world3.Backend.CallCount;
				t.Check("v14/save-refused-zero-calls", world3.Target.Execute(GpuOp.RawWrite(new byte[8] { 170, 0, 0, 0, 0, 0, 0, 0 })) == TxResult.SaveRefused && world3.Backend.CallCount == callCount);
			}
		}
	}

	private void DenyList(RgbTest t)
	{
		GpuQuad.TryParse("10DE:1F82:1458:3FE4", out var q1650);
		GpuQuad.TryParse("10DE:1E87:1458:37B3", out var q2080);
		t.Check("v15/1650-55-absent-and-disabled", GpuAllowlist.For(q1650, GpuBusType.Nv).Count == 0 && GpuAllowlist.Disabled.Any(((GpuQuad Quad, GpuBusType Bus, byte Addr7, string Reason) d) => d.Quad == q1650 && d.Addr7 == 85 && d.Reason.Contains("invariant1", StringComparison.Ordinal)));
		t.Check("v15/2080-50-absent-and-disabled", GpuAllowlist.For(q2080, GpuBusType.Nv).Count == 0 && GpuAllowlist.Disabled.Any(((GpuQuad Quad, GpuBusType Bus, byte Addr7, string Reason) d) => d.Quad == q2080 && d.Addr7 == 80 && d.Reason.Contains("invariant1", StringComparison.Ordinal)));
		World w = NewWorld("10DE:1F82:1458:3FE4");
		GpuAllowRow fake = new GpuAllowRow(q1650, GpuBusType.Nv, 85, RgbFamily.GigabyteGpu, "fusion1", "single", 4, 0, "fake 1650");
		t.Check("v15/family-would-handle-shape", w.Family.Handles(fake));
		t.Check("v15/for-candidate-refused", ThrowsInvalid(() =>
		{
			w.G.ForCandidate(fake);
		}) && w.Backend.CallCount == 0);
		GpuIdentityChannel ch = new GpuIdentityChannel(w.G, new GpuEndpoint(fake, GpuShapeTable.For(fake.Family, fake.Variant), new DeviceHealth("fake55", new BusHealth()), "fake55", identity: true));
		bool flag = w.Family.Identify(ch, fake, w.Ctx, out object facts);
		t.Check("v15/identify-denied-before-backend", !flag && facts == null && w.Backend.CallCount == 0 && w.Backend.DeniedCount == 0);
		int num = w.Backend.Execute(w.Info.Key, 85, GpuOp.RawWrite(GigabyteGpuFrames.FusionQuery(4)), Span<byte>.Empty);
		t.Check("v15/backend-recheck-denies", num != 0 && w.Backend.DeniedCount == 1 && w.Backend.CallCount == 0);
		int num2 = w.Backend.Execute(w.Info.Key, 71, GpuOp.RawWrite(GigabyteGpuFrames.FusionQuery(4)), Span<byte>.Empty);
		t.Check("v15/backend-positive-control-47", w.Backend.CallCount == 1 && w.Backend.DeniedCount == 1 && num2 == -1);
		t.Check("v15/no-gigabyte-row-in-invariant1-set", GpuAllowlist.Rows.Where((GpuAllowRow x) => x.Family == RgbFamily.GigabyteGpu).All((GpuAllowRow x) => !Invariant1.IsCoreDenied(x.Addr7)));
	}

	private void NvapiSequences(RgbTest t)
	{
		World world = NewWorld("10DE:2786:1458:40C6");
		world.Reply(113, 171, 16, 82, 7);
		world.Discover(out GpuAllowRow hit);
		List<(GpuBusKey, byte, GpuOpKind, byte, byte[], int)> calls = world.Backend.Calls;
		t.Check("nvapi-v7/raw-write-8-then-raw-read-4", calls.Count == 2 && calls[0].Item3 == GpuOpKind.RawWrite && calls[0].Item4 == 0 && calls[0].Item5.Length == 8 && calls[1].Item3 == GpuOpKind.RawRead && calls[1].Item4 == 0 && calls[1].Item6 == 4 && calls.All(((GpuBusKey Key, byte Addr, GpuOpKind Kind, byte Reg, byte[] Data, int ReadLen) x) => x.Addr == 113));
		World world2 = NewWorld("10DE:2C05:1458:4181");
		world2.Reply(117, 1, 1, 1, 0);
		world2.Discover(out hit);
		List<(GpuBusKey, byte, GpuOpKind, byte, byte[], int)> calls2 = world2.Backend.Calls;
		t.Check("nvapi-v8/raw-write-64-then-raw-read-4", calls2.Count == 2 && calls2[0].Item3 == GpuOpKind.RawWrite && calls2[0].Item5.Length == 64 && calls2[1].Item3 == GpuOpKind.RawRead && calls2[1].Item6 == 4 && calls2.All(((GpuBusKey Key, byte Addr, GpuOpKind Kind, byte Reg, byte[] Data, int ReadLen) x) => x.Addr == 117));
		World world3 = NewWorld("10DE:1B06:1458:374C");
		world3.Reply(71, 171, 16, 51, 68);
		GpuIdentityChannel gpuIdentityChannel = world3.G.ForCandidate(world3.Row(71));
		t.Check("nvapi-v9/framing-b-refused", gpuIdentityChannel.Execute(GpuOp.RawWrite(new byte[1] { 171 })) == TxResult.ShapeRefused && world3.Backend.CallCount == 0);
		t.Check("writelen/8-on-4-row-refused", gpuIdentityChannel.ExecutePair(GpuOp.RawWrite(GigabyteGpuFrames.FusionQuery(8)), GpuOp.RawRead(4), new byte[4]) == TxResult.ShapeRefused && world3.Backend.CallCount == 0);
		t.Check("writelen/blackwell-query-on-fusion-refused", gpuIdentityChannel.ExecutePair(GpuOp.RawWrite(GigabyteGpuFrames.BlackwellQuery()), GpuOp.RawRead(4), new byte[4]) == TxResult.ShapeRefused && world3.Backend.CallCount == 0);
		bool flag = world3.Family.Identify(gpuIdentityChannel, world3.Row(71), world3.Ctx, out object _);
		List<(GpuBusKey, byte, GpuOpKind, byte, byte[], int)> calls3 = world3.Backend.Calls;
		t.Check("nvapi-v9/framing-a-one-write-one-read", flag && calls3.Count == 2 && calls3[0].Item3 == GpuOpKind.RawWrite && RgbTest.ToHex(calls3[0].Item5) == "AB 00 00 00" && calls3[1].Item3 == GpuOpKind.RawRead && calls3[1].Item6 == 4);
		World world4 = NewWorld("10DE:2484:1458:404C");
		GpuIdentityChannel gpuIdentityChannel2 = world4.G.ForCandidate(world4.Row(98));
		t.Check("writelen/4-on-8-row-refused", gpuIdentityChannel2.ExecutePair(GpuOp.RawWrite(GigabyteGpuFrames.FusionQuery(4)), GpuOp.RawRead(4), new byte[4]) == TxResult.ShapeRefused && world4.Backend.CallCount == 0);
	}

	private void AdlSequences(RgbTest t)
	{
		World world = NewWorld("1002:7550:1458:2424", GpuBusType.Amd, 3);
		world.Reply(117, 1, 2, 1, 0);
		world.Reply(115, 171, 17, 82, 3);
		GigabyteGpuDevice gigabyteGpuDevice = world.Discover(out GpuAllowRow hit);
		t.Check("gv7/pass-at-75-two-calls-73-untouched", gigabyteGpuDevice != null && hit?.Addr7 == 117 && world.Backend.CallCount == 2 && world.Backend.CallsTo(115) == 0);
		t.Check("gv7/query-64-read-4", world.Backend.Calls.Count == 2 && world.Backend.Calls[0].Data.Length == 64 && RgbTest.ToHex(world.Backend.Calls[0].Data.AsSpan(0, 2)) == "10 01" && world.Backend.Calls[1].ReadLen == 4);
		if (gigabyteGpuDevice != null)
		{
			t.Check("gv7/amd-caps-no-stream", gigabyteGpuDevice.Caps.Class == RgbClass.GpuAmd && gigabyteGpuDevice.Caps.StreamMaxFps == 0 && gigabyteGpuDevice.Bus == RgbBusKind.AdlI2c && gigabyteGpuDevice.Id == "amd:1002:7550:1458:2424:3");
			int callCount = world.Backend.CallCount;
			gigabyteGpuDevice.Apply(OutFrame(1L, true, Red, Red, Red, Red));
			List<byte[]> list = world.WritesFrom(callCount);
			t.Check("gv7/amd-stream-frame-becomes-static-12", list.Count == 6 && list.All((byte[] x) => x[0] == 18 && x[2] == 1));
		}
		(string, byte[])[] array = new (string, byte[])[2]
		{
			("gv7/echo-fails", new byte[4] { 171, 171, 171, 171 }),
			("gv7/zeros-fail", new byte[4])
		};
		GpuAllowRow hit2;
		for (int num = 0; num < array.Length; num++)
		{
			(string, byte[]) tuple = array[num];
			string item = tuple.Item1;
			byte[] item2 = tuple.Item2;
			World world2 = NewWorld("1002:7550:1458:2424", GpuBusType.Amd, 3);
			world2.Reply(117, item2);
			GigabyteGpuDevice gigabyteGpuDevice2 = world2.Discover(out hit2);
			t.Check(item, gigabyteGpuDevice2 == null && world2.Backend.CallsTo(117) == 2 && world2.Backend.CallsTo(115) == 1);
		}
		World world3 = NewWorld("1002:7550:1458:2424", GpuBusType.Amd, 3);
		world3.Reply(117, 1, 2, 1, 0);
		world3.Reply(115, 171, 17, 82, 3);
		world3.Backend.StatusNext[(world3.Info.Key, 117)] = new Queue<int>(new int[1] { -1 });
		GigabyteGpuDevice gigabyteGpuDevice3 = world3.Discover(out GpuAllowRow hit3);
		t.Check("gv7/write-fail-one-call-no-read", world3.Backend.CallsTo(117) == 1 && world3.Backend.Calls[0].Kind == GpuOpKind.RawWrite);
		t.Check("gv7/next-call-is-73-query", world3.Backend.Calls.Count >= 2 && world3.Backend.Calls[1].Addr == 115 && RgbTest.ToHex(world3.Backend.Calls[1].Data) == "AB 00 00 00 00 00 00 00");
		t.Check("gv7/falls-through-to-fusion2", gigabyteGpuDevice3 != null && hit3?.Addr7 == 115 && gigabyteGpuDevice3.Variant == GigabyteGpuVariant.Fusion2 && world3.Backend.CallCount == 3);
		World world4 = NewWorld("1002:744C:1458:240E", GpuBusType.Amd, 5);
		world4.Reply(98, 171, 17, 82, 3);
		GigabyteGpuDevice gigabyteGpuDevice4 = world4.Discover(out hit2);
		t.Check("gv8/pass", gigabyteGpuDevice4 != null && world4.Backend.CallCount == 2 && RgbTest.ToHex(world4.Backend.Calls[0].Data) == "AB 00 00 00 00 00 00 00" && world4.Backend.Calls[1].ReadLen == 4);
		World world5 = NewWorld("1002:744C:1458:240E", GpuBusType.Amd, 5);
		world5.Reply(98, 171, 171, 171, 171);
		t.Check("gv8/echo-rejected", world5.Discover(out hit2) == null && world5.Backend.CallCount == 2);
		World world6 = NewWorld("1002:744C:1458:240E", GpuBusType.Amd, 5);
		world6.Reply(98, 171, 17, 82, 3);
		world6.Backend.StatusNext[(world6.Info.Key, 98)] = new Queue<int>(new int[1] { -1 });
		t.Check("gv8/write-fail-one-call-no-read", world6.Discover(out hit2) == null && world6.Backend.CallCount == 1 && world6.Backend.Calls[0].Kind == GpuOpKind.RawWrite);
	}

	private void Candidates(RgbTest t)
	{
		GpuQuad.TryParse("10DE:2C02:1458:4176", out var q);
		IReadOnlyList<GpuAllowRow> readOnlyList = GpuAllowlist.For(q, GpuBusType.Nv);
		t.Check("candidates/5080-order-75-then-71", readOnlyList.Count == 2 && readOnlyList[0].Addr7 == 117 && readOnlyList[1].Addr7 == 113);
		World world = NewWorld("10DE:2C02:1458:4176");
		world.Reply(113, 171, 16, 82, 7);
		GigabyteGpuDevice gigabyteGpuDevice = world.Discover(out GpuAllowRow hit);
		List<(GpuBusKey, byte, GpuOpKind, byte, byte[], int)> calls = world.Backend.Calls;
		t.Check("candidates/75-nack-then-71", gigabyteGpuDevice != null && hit?.Addr7 == 113 && calls.Count == 3 && calls[0].Item2 == 117 && calls[0].Item5.Length == 64 && calls[1].Item2 == 113 && calls[1].Item5.Length == 8 && calls[2].Item3 == GpuOpKind.RawRead);
		World world2 = NewWorld("10DE:2C02:1458:4176");
		world2.Reply(117, 1, 1, 1, 0);
		world2.Reply(113, 171, 16, 82, 7);
		t.Check("candidates/stop-at-first-pass", world2.Discover(out GpuAllowRow hit2) != null && hit2?.Addr7 == 117 && world2.Backend.CallsTo(113) == 0);
		World world3 = NewWorld("10DE:2C02:1458:4176");
		world3.Reply(117, default(byte), default(byte), default(byte), default(byte));
		world3.Reply(113, 171, 16, 82, 7);
		t.Check("candidates/mismatch-then-next-one-attempt-each", world3.Discover(out GpuAllowRow hit3) != null && hit3?.Addr7 == 113 && world3.Backend.CallsTo(117) == 2 && world3.Backend.CallsTo(113) == 2);
		World world4 = NewWorld("10DE:2C02:1458:4176");
		t.Check("candidates/none-answers-two-writes-total", world4.Discover(out GpuAllowRow _) == null && world4.Backend.CallCount == 2 && world4.Backend.Calls.All(((GpuBusKey Key, byte Addr, GpuOpKind Kind, byte Reg, byte[] Data, int ReadLen) x) => x.Kind == GpuOpKind.RawWrite));
	}

	private void Isolation(RgbTest t)
	{
		World world = NewWorld("10DE:2C05:1458:4181");
		world.Reply(117, 1, 1, 1, 0);
		GigabyteGpuDevice gigabyteGpuDevice = world.Discover(out GpuAllowRow _);
		if (gigabyteGpuDevice == null)
		{
			t.Check("inv4/setup", ok: false);
			return;
		}
		world.Backend.StatusNext[(world.Info.Key, 117)] = new Queue<int>(new int[1] { -5 });
		int callCount = world.Backend.CallCount;
		gigabyteGpuDevice.Apply(OutFrame(1L, false, Red, Red, Red, Red));
		t.Check("inv4/first-failure-disables", world.Backend.CallCount == callCount + 1 && gigabyteGpuDevice.Port.Health == DeviceHealthState.Disabled);
		t.Eq("inv4/one-disable-line", 1, RgbSelftestRunner.Capture.Count("disabled nv:10de:2c05:1458:4181:0:75"));
		gigabyteGpuDevice.Apply(OutFrame(2L, false, Blue, Blue, Blue, Blue));
		gigabyteGpuDevice.Apply(OutOff(3L));
		t.Check("inv4/no-retry-no-traffic", world.Backend.CallCount == callCount + 1 && RgbSelftestRunner.Capture.Count("disabled nv:10de:2c05:1458:4181:0:75") == 1);
		t.Check("inv4/driver-silent", RgbSelftestRunner.Capture.Count("frame refused") == 0);
	}

	private void HoldAndBind(RgbTest t)
	{
		World world = NewWorld("10DE:2C05:1458:4181");
		world.Reply(117, 1, 1, 1, 0);
		GigabyteGpuDevice gigabyteGpuDevice = world.Discover(out GpuAllowRow hit);
		if (gigabyteGpuDevice == null)
		{
			t.Check("inv5/setup", ok: false);
			return;
		}
		world.Hold.SetPolicy(RgbPolicy.HoldGame);
		int callCount = world.Backend.CallCount;
		gigabyteGpuDevice.Apply(OutFrame(1L, false, Red, Red, Red, Red));
		t.Check("inv5/game-no-burst-held-zero-calls", world.Backend.CallCount == callCount && RgbSelftestRunner.Capture.Count("frame refused") == 0);
		bool flag = gigabyteGpuDevice.Port.BeginBurst(7L);
		gigabyteGpuDevice.Apply(OutFrame(7L, false, Red, Red, Red, Red));
		gigabyteGpuDevice.Port.EndBurst();
		t.Check("inv5/game-one-burst-full-static-set", flag && world.Backend.CallCount == callCount + 6 && world.WritesFrom(callCount).All((byte[] x) => x[0] == 18 && x[2] == 1));
		t.Check("inv5/second-burst-same-rev-held", !gigabyteGpuDevice.Port.BeginBurst(7L));
		callCount = world.Backend.CallCount;
		gigabyteGpuDevice.Apply(OutFrame(8L, false, Blue, Blue, Blue, Blue));
		t.Eq("inv5/after-burst-held", callCount, world.Backend.CallCount);
		World world2 = NewWorld("10DE:2C05:1458:4181");
		world2.Reply(117, 1, 1, 1, 0);
		world2.Hold.SetPolicy(RgbPolicy.HoldGame);
		t.Check("inv5/identity-in-game", world2.Discover(out hit) != null && world2.Backend.CallCount > 0);
		World world3 = NewWorld("10DE:2B8C:1458:41CA");
		world3.Reply(117, 1, 1, 1, 16);
		GigabyteGpuDevice gigabyteGpuDevice2 = world3.Discover(out hit);
		t.Check("nodirect/5090d-ice-stream-0", gigabyteGpuDevice2 != null && gigabyteGpuDevice2.Caps.StreamMaxFps == 0 && gigabyteGpuDevice2.Zones.Count == 5 && (gigabyteGpuDevice2.Layout?.NoDirect ?? false));
		if (gigabyteGpuDevice2 != null)
		{
			int callCount2 = world3.Backend.CallCount;
			gigabyteGpuDevice2.Apply(OutFrame(1L, true, Red, Red, Red, Red, Red));
			List<byte[]> list = world3.WritesFrom(callCount2);
			t.Check("nodirect/stream-frame-becomes-static-12", list.Count == 6 && list.All((byte[] x) => x[0] == 18 && x[2] == 1));
		}
		World b = NewWorld("10DE:2C05:1458:4181");
		b.Reply(117, 1, 1, 1, 0);
		GpuAllowRow row = b.Row(117);
		GpuIdentityChannel gpuIdentityChannel = b.G.ForCandidate(row);
		gpuIdentityChannel.ExecutePair(GpuOp.RawWrite(GigabyteGpuFrames.BlackwellQuery()), GpuOp.RawRead(4), new byte[4]);
		GpuI2cTarget tgt = b.G.Bind(gpuIdentityChannel, "nv:manual", GigabyteGpuFamily.CapsFor(row));
		t.Check("inv2/bind-without-facts-throws", ThrowsInvalid(() =>
		{
			b.Family.Bind(tgt, row, null, b.Ctx);
		}) && ThrowsInvalid(() =>
		{
			b.Family.Bind(tgt, row, new object(), b.Ctx);
		}));
		World world4 = new World(_backends, "10DE:2786:1458:40C6", GpuBusType.Nv, 1);
		world4.Reply(113, 171, 16, 82, 7);
		GpuIdentityChannel ch = world4.G.ForCandidate(world4.Row(113));
		world4.Family.Identify(ch, world4.Row(113), world4.Ctx, out object ofacts);
		t.Check("inv2/bind-with-other-variant-facts-throws", ofacts != null && ThrowsInvalid(() =>
		{
			b.Family.Bind(tgt, row, ofacts, b.Ctx);
		}));
		t.Check("inv2/identify-foreign-row-no-traffic", !b.Family.Identify(b.G.ForCandidate(row), world4.Row(113), b.Ctx, out object _) && b.Backend.CallCount == 2);
	}

	private void Layouts(RgbTest t)
	{
		World world = NewWorld("10DE:2C05:1458:417F");
		world.Reply(117, 1, 1, 1, 0);
		GigabyteGpuDevice gigabyteGpuDevice = world.Discover(out GpuAllowRow hit);
		t.Check("layout/single-zone-row", gigabyteGpuDevice?.Layout?.Id == "single_zone" && gigabyteGpuDevice.Zones.Count == 1);
		if (gigabyteGpuDevice != null)
		{
			int callCount = world.Backend.CallCount;
			gigabyteGpuDevice.Apply(OutFrame(1L, false, Red));
			Frames(t, "layout/single-zone-one-frame", world.WritesFrom(callCount), Pad("12 01 01 00 0A FF 00 00 00 00 00", 64));
			callCount = world.Backend.CallCount;
			gigabyteGpuDevice.Apply(OutHw(2L, new RgbHwIntent(HwMode.Rainbow, Red, 40, 100)));
			Frames(t, "layout/single-zone-rainbow-is-colour-cycle", world.WritesFrom(callCount), Pad("12 01 05 03 0A FF 00 00 00 00 00", 64));
		}
		World world2 = NewWorld("10DE:2C02:1458:418A");
		world2.Reply(117, 1, 1, 1, 0);
		GigabyteGpuDevice gigabyteGpuDevice2 = world2.Discover(out hit);
		if (gigabyteGpuDevice2 != null)
		{
			int callCount2 = world2.Backend.CallCount;
			gigabyteGpuDevice2.Apply(OutFrame(1L, false, Red, Green, Blue, White));
			Frames(t, "layout/aorus-waterforce-hw-1-4", world2.WritesFrom(callCount2), Pad("12 01 01 00 0A FF 00 00 00 01 00", 64), Pad("12 01 01 00 0A 00 FF 00 00 02 00", 64), Pad("12 01 01 00 0A 00 00 FF 00 03 00", 64), Pad("12 01 01 00 0A FF FF FF 00 04 00", 64));
		}
		else
		{
			t.Check("layout/aorus-waterforce-setup", ok: false);
		}
		World world3 = NewWorld("10DE:2B85:1458:4172");
		world3.Reply(117, 1, 1, 1, 0);
		GigabyteGpuDevice gigabyteGpuDevice3 = world3.Discover(out hit);
		if (gigabyteGpuDevice3 != null)
		{
			int callCount3 = world3.Backend.CallCount;
			gigabyteGpuDevice3.Apply(OutFrame(1L, false, Red, Blue));
			Frames(t, "layout/waterforce-hw2-gets-backplate", world3.WritesFrom(callCount3), Pad("12 01 01 00 0A FF 00 00 00 00 00", 64), Pad("12 01 01 00 0A 00 00 FF 00 01 00", 64), Pad("12 01 01 00 0A 00 00 FF 00 02 00", 64));
		}
		else
		{
			t.Check("layout/waterforce-setup", ok: false);
		}
		World world4 = NewWorld("10DE:2C05:1458:4181");
		world4.Reply(117, 1, 1, 1, 0);
		GigabyteGpuDevice gigabyteGpuDevice4 = world4.Discover(out hit);
		if (gigabyteGpuDevice4 != null)
		{
			int callCount4 = world4.Backend.CallCount;
			gigabyteGpuDevice4.Apply(OutHw(1L, Same(4, new RgbHwIntent(HwMode.Rainbow, Red, 40, 100))));
			Frames(t, "layout/gaming-rainbow-is-wave", world4.WritesFrom(callCount4), Six("12 01 06 03 0A FF 00 00 00"));
			callCount4 = world4.Backend.CallCount;
			gigabyteGpuDevice4.Apply(OutFrame(2L, false, Red, Red));
			t.Check("apply/wrong-frame-size-ignored", world4.Backend.CallCount == callCount4 && RgbSelftestRunner.Capture.Count("frame size") == 1);
			gigabyteGpuDevice4.Apply(OutHw(3L, new RgbHwIntent(HwMode.Static, Red, 0, 100)));
			t.Check("apply/wrong-hw-count-ignored", world4.Backend.CallCount == callCount4 && RgbSelftestRunner.Capture.Count("hw intents") == 1);
		}
		BlackwellLayout blackwellLayout = GigabyteGpuFrames.LayoutFor("gaming");
		int ok;
		if ((object)blackwellLayout != null && blackwellLayout.HwZones.SequenceEqual(new int[6] { 0, 1, 2, 3, 4, 5 }) && blackwellLayout.HwToUi.SequenceEqual(new int[6] { 0, 1, 2, 3, 3, 3 }))
		{
			BlackwellLayout blackwellLayout2 = GigabyteGpuFrames.LayoutFor("aorus_waterforce");
			if ((object)blackwellLayout2 != null && blackwellLayout2.HwZones.SequenceEqual(new int[4] { 1, 2, 3, 4 }) && !blackwellLayout2.HasDazzle)
			{
				BlackwellLayout blackwellLayout3 = GigabyteGpuFrames.LayoutFor("aorus_master_5080");
				if ((object)blackwellLayout3 != null && blackwellLayout3.HasClaws && blackwellLayout3.ExtraOffset == 11 && blackwellLayout3.HwToUi[5] == 4)
				{
					BlackwellLayout blackwellLayout4 = GigabyteGpuFrames.LayoutFor("aorus_master_5090d_v2_ice");
					if ((object)blackwellLayout4 != null && blackwellLayout4.NoDirect && blackwellLayout4.ExtraOffset == 11 && !blackwellLayout4.HasClaws)
					{
						BlackwellLayout blackwellLayout5 = GigabyteGpuFrames.LayoutFor("single_zone");
						if ((object)blackwellLayout5 != null && !blackwellLayout5.HasWave && !blackwellLayout5.HasDazzle)
						{
							BlackwellLayout blackwellLayout6 = GigabyteGpuFrames.LayoutFor("waterforce");
							if ((object)blackwellLayout6 != null && blackwellLayout6.HwToUi.SequenceEqual(new int[3] { 0, 1, 1 }))
							{
								ok = ((Enumerable.Count(GigabyteGpuFrames.AllBlackwellLayouts, (BlackwellLayout l) => l.NoDirect) == 1) ? 1 : 0);
								goto IL_05d7;
							}
						}
					}
				}
			}
		}
		ok = 0;
		goto IL_05d7;
		IL_05d7:
		t.Check("layout/table-matches-spec", (byte)ok != 0);
	}

	private void FramesAndMaps(RgbTest t)
	{
		byte[] array = GigabyteGpuFrames.BlackwellFrame(18, 8, 3, 10, Blue, 2, new Rgb8[3] { Red, Green, Blue });
		t.Hex("nn/colour-shift-3-first-colour-offset-12", Pad("12 01 08 03 0A FF 00 00 00 02 03 00 FF 00 00 00 FF 00 00 00 FF", 64), array);
		byte[] array2 = GigabyteGpuFrames.BlackwellFrame(18, 10, 3, 10, Blue, 0, new Rgb8[1] { Green }, 11);
		t.Hex("nn/dazzle-1-offset-11", Pad("12 01 0A 03 0A 00 FF 00 00 00 01 00 FF 00", 64), array2);
		byte[] array3 = GigabyteGpuFrames.BlackwellFrame(18, 12, 3, 10, Red, 1);
		t.Hex("nn/claws-nn-0", Pad("12 01 0C 03 0A FF 00 00 00 01 00", 64), array3);
		t.Throws<ArgumentException>("nn/nine-colours-refused", () =>
		{
			GigabyteGpuFrames.BlackwellFrame(18, 8, 3, 10, Red, 0, Enumerable.Repeat(Red, 9).ToArray());
		});
		t.Throws<ArgumentException>("nn/zero-colours-refused", () =>
		{
			GigabyteGpuFrames.BlackwellFrame(18, 8, 3, 10, Red, 0, Array.Empty<Rgb8>());
		});
		t.Throws<ArgumentException>("nn/static-with-extras-refused", () =>
		{
			GigabyteGpuFrames.BlackwellFrame(18, 1, 0, 10, Red, 0, new Rgb8[1] { Blue });
		});
		t.Throws<ArgumentOutOfRangeException>("frames/fusion-len-6-refused", () =>
		{
			GigabyteGpuFrames.FusionQuery(6);
		});
		t.Throws<ArgumentException>("frames/fusion2-needs-5-colours", () =>
		{
			GigabyteGpuFrames.Fusion2Sequence(1, 0, 99, 0, new Rgb8[1] { Red }, withColour: true);
		});
		t.Check("reply/fusion-rule", GigabyteGpuFrames.FusionReplyOk(new byte[4] { 171, 20, 0, 0 }) && !GigabyteGpuFrames.FusionReplyOk(new byte[4] { 171, 171, 171, 171 }) && !GigabyteGpuFrames.FusionReplyOk(new byte[4] { 171, 19, 0, 0 }) && !GigabyteGpuFrames.FusionReplyOk(new byte[4] { 172, 16, 0, 0 }) && !GigabyteGpuFrames.FusionReplyOk(new byte[3] { 171, 16, 0 }));
		t.Check("reply/blackwell-rule", GigabyteGpuFrames.BlackwellReplyOk(new byte[4] { 1, 2, 1, 255 }) && GigabyteGpuFrames.BlackwellReplyOk(new byte[4] { 1, 1, 1, 16 }) && !GigabyteGpuFrames.BlackwellReplyOk(new byte[4] { 1, 3, 1, 0 }) && !GigabyteGpuFrames.BlackwellReplyOk(new byte[4] { 0, 1, 1, 0 }) && !GigabyteGpuFrames.BlackwellReplyOk(new byte[3] { 1, 1, 1 }));
		t.Check("map/blackwell-bright", GigabyteGpuFrames.BlackwellBright(0) == 1 && GigabyteGpuFrames.BlackwellBright(4) == 1 && GigabyteGpuFrames.BlackwellBright(50) == 5 && GigabyteGpuFrames.BlackwellBright(55) == 6 && GigabyteGpuFrames.BlackwellBright(100) == 10 && GigabyteGpuFrames.BlackwellBright(250) == 10);
		t.Check("map/blackwell-speed", GigabyteGpuFrames.BlackwellSpeed(0) == 1 && GigabyteGpuFrames.BlackwellSpeed(40) == 3 && GigabyteGpuFrames.BlackwellSpeed(50) == 4 && GigabyteGpuFrames.BlackwellSpeed(100) == 6 && GigabyteGpuFrames.BlackwellSpeed(-5) == 1);
		t.Check("map/fusion-bright", GigabyteGpuFrames.FusionBright(0) == 0 && GigabyteGpuFrames.FusionBright(50) == 50 && GigabyteGpuFrames.FusionBright(100) == 99);
		t.Check("map/fusion-speed", GigabyteGpuFrames.Fusion1Speed(100) == 9 && GigabyteGpuFrames.Fusion1Speed(50) == 5 && GigabyteGpuFrames.Fusion2Speed(40) == 2 && GigabyteGpuFrames.Fusion2Speed(100) == 5);
	}

	private void AllowlistFacts(RgbTest t)
	{
		GigabyteGpuFamily fam = new GigabyteGpuFamily();
		List<GpuAllowRow> list = GpuAllowlist.Rows.Where((GpuAllowRow r) => r.Family == RgbFamily.GigabyteGpu).ToList();
		GpuQuad.TryParse("10DE:2C05:1458:4181", out var q);
		IReadOnlyList<GpuAllowRow> readOnlyList = GpuAllowlist.For(q, GpuBusType.Nv);
		t.Check("allowlist/owner-row-enabled-and-handled", readOnlyList.Count == 1 && readOnlyList[0].Addr7 == 117 && readOnlyList[0].Variant == "fusion2_blackwell" && readOnlyList[0].Layout == "gaming" && readOnlyList[0].WriteLen == 64 && fam.Handles(readOnlyList[0]));
		t.Check("allowlist/every-gigabyte-row-handled", list.Count > 100 && list.All(fam.Handles), string.Join(",", (from r in list
			where !fam.Handles(r)
			select r.Quad.ToString() + "@" + r.Addr7.ToString("X2")).Take(5)));
		t.Check("allowlist/no-fusion2-signalrgb", !list.Any((GpuAllowRow r) => r.Layout == "fusion2_signalrgb"));
		t.Check("allowlist/no-xtreme-e6", !list.Any((GpuAllowRow r) => r.Variant == "xtreme_e6"));
		t.Check("allowlist/no-50-55-or-08", !list.Any((GpuAllowRow r) => (r.Addr7 >= 80 && r.Addr7 <= 87) || r.Addr7 == 8));
		GpuQuad.TryParse("10DE:2489:1458:405A", out var q2);
		t.Check("allowlist/405a-32-absent-62-present", !GpuAllowlist.IsEnabled(q2, GpuBusType.Nv, 50) && GpuAllowlist.IsEnabled(q2, GpuBusType.Nv, 98));
		GpuQuad.TryParse("10DE:2206:1458:4037", out var q3);
		GpuAllowRow row = new GpuAllowRow(q3, GpuBusType.Nv, 101, RgbFamily.GigabyteGpu, "fusion2", "fusion2_signalrgb", 8, 0, "x");
		GpuAllowRow row2 = new GpuAllowRow(q3, GpuBusType.Nv, 101, RgbFamily.GigabyteGpu, "xtreme_e6", "", 32, 0, "x");
		GpuAllowRow row3 = new GpuAllowRow(q3, GpuBusType.Nv, 71, RgbFamily.GigabyteGpu, "fusion1", "single", 6, 0, "x");
		GpuAllowRow row4 = new GpuAllowRow(q3, GpuBusType.Nv, 117, RgbFamily.GigabyteGpu, "fusion2_blackwell", "mystery", 64, 0, "x");
		GpuAllowRow row5 = new GpuAllowRow(q3, GpuBusType.Nv, 103, RgbFamily.AsusEneGpu, "ene", "", 0, 0, "x");
		GpuAllowRow row6 = new GpuAllowRow(q3, GpuBusType.Nv, 113, RgbFamily.GigabyteGpu, "fusion2", "fusion2_5zone", 8, 0, "x");
		t.Check("handles/refuses-out-of-scope", !fam.Handles(row) && !fam.Handles(row2) && !fam.Handles(row3) && !fam.Handles(row4) && !fam.Handles(row5));
		t.Check("handles/positive-control", fam.Handles(row6));
		t.Check("caps/unhandled-row-readonly", GigabyteGpuFamily.CapsFor(row).ReadOnly && GigabyteGpuFamily.CapsFor(row).HwModes == RgbHwModes.None);
		t.Check("registry/family-discovered", Enumerable.Count(RgbFamilyRegistry.Gpu, (IGpuFamily f) => f is GigabyteGpuFamily) == 1 && RgbFamilyRegistry.Gpu.First((IGpuFamily f) => f is GigabyteGpuFamily).Family == RgbFamily.GigabyteGpu);
	}

	private void Elite4060Ti(RgbTest t)
	{
		World world = NewWorld("10DE:2803:1458:40F0");
		world.Reply(113, 171, 16, 82, 7);
		GigabyteGpuDevice gigabyteGpuDevice = world.Discover(out GpuAllowRow hit);
		t.Check("elite/exact-row-and-protocol", gigabyteGpuDevice != null && (object)hit != null && hit.Addr7 == 113 && hit.WriteLen == 8 && hit.Layout == "aorus_4060ti_elite" && gigabyteGpuDevice.Variant == GigabyteGpuVariant.Fusion2Elite && world.Backend.CallCount == 2);
		if (gigabyteGpuDevice == null || (object)hit == null || world.Target == null)
		{
			return;
		}
		Frames(t, "elite/identity-only-before-apply", world.WritesFrom(0), "AB 00 00 00 00 00 00 00");
		t.Check("elite/truthful-caps", gigabyteGpuDevice.Zones.Count == 4 && gigabyteGpuDevice.Zones.All((RgbZone z) => z.LedCount == 1) && gigabyteGpuDevice.Caps.HwModes == RgbHwModes.Static && !gigabyteGpuDevice.Caps.HwSpeed && gigabyteGpuDevice.Caps.HwBrightness && gigabyteGpuDevice.Caps.StreamMaxFps == 2 && !gigabyteGpuDevice.Caps.StreamKeepAlive);
		string[] array = new string[9] { "88 01 06 63 08 00 00 00", "B0 01 FF 00 00 00 FF 00", "B1 01 00 00 FF 00 00 00", "B2 01 00 00 00 00 00 00", "B3 01 00 00 00 00 00 00", "BC 01 FF 80 00 00 00 00", "BD 01 00 00 00 00 00 00", "BE 01 00 00 00 00 00 00", "BF 01 00 00 00 00 00 00" };
		int callCount = world.Backend.CallCount;
		gigabyteGpuDevice.Apply(OutFrame(1L, false, Red, Green, Blue, Orange));
		IEnumerable<string> first = from z in Enumerable.Range(0, 8)
			select "88 01 06 63 08 " + z.ToString("X2") + " 00 00";
		Frames(t, "elite/source-init-and-bank-vector", world.WritesFrom(callCount), first.Concat(array).ToArray());
		EliteInitFailureBoundaries(t, first.Concat(array).ToArray());
		t.Check("elite/only-selected-address-and-length", world.Backend.Calls.All(((GpuBusKey Key, byte Addr, GpuOpKind Kind, byte Reg, byte[] Data, int ReadLen) x) => x.Addr == 113) && world.WritesFrom(callCount).All((byte[] x) => x.Length == 8));
		callCount = world.Backend.CallCount;
		gigabyteGpuDevice.Apply(OutFrame(2L, false, Red, Green, Blue, Orange));
		t.Eq("elite/unchanged-whole-frame-suppressed", callCount, world.Backend.CallCount);
		gigabyteGpuDevice.Apply(OutFrame(3L, true, Blue, Green, Red, Orange));
		t.Check("elite/streaming-remains-volatile-static-banks", world.WritesFrom(callCount).Count == 9 && world.WritesFrom(callCount)[1].SequenceEqual(new byte[8] { 176, 1, 0, 0, 255, 0, 255, 0 }));
		callCount = world.Backend.CallCount;
		gigabyteGpuDevice.Apply(OutHw(4L, Same(4, new RgbHwIntent(HwMode.Static, Orange, 100, 50))));
		List<byte[]> list = world.WritesFrom(callCount);
		t.Check("elite/brightness-scaled-once", list.Count == 9 && list[0].SequenceEqual(new byte[8] { 136, 1, 6, 99, 8, 0, 0, 0 }) && list[1].SequenceEqual(new byte[8] { 176, 1, 128, 64, 0, 128, 64, 0 }));
		callCount = world.Backend.CallCount;
		HwMode[] array2 = new HwMode[3]
		{
			HwMode.Breath,
			HwMode.Cycle,
			HwMode.Rainbow
		};
		foreach (HwMode mode in array2)
		{
			gigabyteGpuDevice.Apply(OutHw(5L, Same(4, new RgbHwIntent(mode, Red, 50, 100))));
		}
		gigabyteGpuDevice.Apply(OutFrame(6L, false, Red));
		t.Eq("elite/unsupported-native-and-wrong-frame-no-traffic", callCount, world.Backend.CallCount);
		gigabyteGpuDevice.Apply(OutOff(7L));
		t.Check("elite/off-is-static-black-no-save", world.WritesFrom(callCount).Count == 9 && world.WritesFrom(callCount).Skip(1).All((byte[] f) => f.Skip(2).All((byte b2) => b2 == 0)));
		callCount = world.Backend.CallCount;
		gigabyteGpuDevice.Reinit(RgbReinitReason.Resume);
		t.Eq("elite/reinit-itself-no-traffic", callCount, world.Backend.CallCount);
		gigabyteGpuDevice.Apply(OutFrame(8L, false, Red, Green, Blue, Orange));
		Frames(t, "elite/resume-replays-init-and-full-banks", world.WritesFrom(callCount), first.Concat(array).ToArray());
		byte[] array3 = new byte[4] { 16, 17, 18, 20 };
		GpuAllowRow hit2;
		for (int num = 0; num < array3.Length; num++)
		{
			byte b = array3[num];
			World world2 = NewWorld("10DE:2803:1458:40F0");
			world2.Reply(113, 171, b, 0, 0);
			t.Check("elite/known-return-class/" + b.ToString("X2"), world2.Discover(out hit2) != null && world2.Backend.CallCount == 2);
		}
		(string, byte[])[] array4 = new (string, byte[])[5]
		{
			("unknown-class", new byte[4] { 171, 19, 82, 7 }),
			("unknown-new-class", new byte[4] { 171, 21, 0, 0 }),
			("wrong-signature", new byte[4] { 172, 16, 0, 0 }),
			("lcd-zero", new byte[4]),
			("ddc-echo", new byte[4] { 171, 171, 171, 171 })
		};
		for (int num = 0; num < array4.Length; num++)
		{
			(string, byte[]) tuple = array4[num];
			string item = tuple.Item1;
			byte[] item2 = tuple.Item2;
			World world3 = NewWorld("10DE:2803:1458:40F0");
			world3.Reply(113, item2);
			t.Check("elite/identity-rejected/" + item, world3.Discover(out hit2) == null && world3.Backend.CallCount == 2 && world3.WritesFrom(0).Single()[0] == 171);
		}
		World world4 = NewWorld("10DE:2803:1458:40F0");
		t.Check("elite/nack-only-one-query-no-scan", world4.Discover(out hit2) == null && world4.Backend.CallCount == 1 && world4.Backend.Calls[0].Addr == 113);
		string[] array5 = new string[3] { "10DE:2803:1458:40F1", "10DE:2803:1043:40F0", "10DE:2804:1458:40F0" };
		foreach (string text in array5)
		{
			World world5 = NewWorld(text);
			world5.Reply(113, 171, 16, 0, 0);
			t.Check("elite/other-quad-never-probed/" + text, world5.Discover(out hit2) == null && world5.Backend.CallCount == 0);
		}
		GpuFamilyShapes gpuFamilyShapes = GpuShapeTable.For(hit.Family, hit.Variant);
		GpuAllowRow[] array6 = new GpuAllowRow[5]
		{
			hit with
			{
				Addr7 = 112
			},
			hit with
			{
				WriteLen = 4
			},
			hit with
			{
				Layout = "fusion2_5zone"
			},
			hit with
			{
				Bus = GpuBusType.Amd
			},
			hit with
			{
				Quad = world.Row(113).Quad with
				{
					SubDev = 16632
				}
			}
		};
		foreach (GpuAllowRow gpuAllowRow in array6)
		{
			t.Check("elite/profile-mismatch/" + gpuAllowRow.Addr7 + "/" + gpuAllowRow.WriteLen + "/" + gpuAllowRow.Layout + "/" + gpuAllowRow.Bus.ToString() + "/" + gpuAllowRow.Quad, !world.Family.Handles(gpuAllowRow) && !gpuFamilyShapes.AllowsShape(GpuOp.RawWrite(GigabyteGpuFrames.FusionQuery(8)), gpuAllowRow));
		}
		World world6 = NewWorld("10DE:2803:1458:40F0");
		world6.Reply(113, 171, 16, 0, 0);
		GpuIdentityChannel gpuIdentityChannel = world6.G.ForCandidate(world6.Row(113));
		t.Check("elite/pre-identity-bank-refused", gpuIdentityChannel.Execute(GpuOp.RawWrite(GigabyteGpuFrames.EliteSequence(new Rgb8[4] { Red, Green, Blue, Orange })[1])) == TxResult.NotPermitted && world6.Backend.CallCount == 0);
		t.Throws<ArgumentException>("elite/builder-wrong-logical-count", () =>
		{
			GigabyteGpuFrames.EliteSequence(new Rgb8[1] { Red });
		});
		callCount = world.Backend.CallCount;
		byte[][] array7 = new byte[12][]
		{
			new byte[8] { 180, 1, 255, 0, 0, 0, 0, 0 },
			new byte[8] { 177, 1, 0, 0, 0, 255, 0, 0 },
			new byte[8] { 188, 1, 0, 0, 0, 1, 0, 0 },
			new byte[8] { 189, 1, 1, 0, 0, 0, 0, 0 },
			new byte[8] { 176, 2, 255, 0, 0, 0, 0, 0 },
			new byte[8] { 136, 2, 6, 99, 8, 0, 0, 0 },
			new byte[8] { 136, 1, 6, 99, 8, 8, 0, 0 },
			new byte[8] { 136, 1, 6, 99, 8, 0, 0, 1 },
			new byte[8] { 64, 255, 0, 0, 4, 0, 0, 0 },
			new byte[8] { 170, 0, 0, 0, 0, 0, 0, 0 },
			new byte[4] { 176, 1, 0, 0 },
			new byte[8] { 171, 1, 0, 0, 0, 0, 0, 0 }
		};
		foreach (byte[] array8 in array7)
		{
			t.Check("elite/restricted-packet/" + GigabyteGpuDevice.Hex(array8), world.Target.Execute(GpuOp.RawWrite(array8)) == TxResult.ShapeRefused && world.Backend.CallCount == callCount);
		}
		t.Check("elite/bank-positive-control-reaches-backend", world.Target.Execute(GpuOp.RawWrite(new byte[8] { 176, 1, 0, 0, 0, 0, 0, 0 })) == TxResult.Ok && world.Backend.CallCount == callCount + 1);
		world.Clock.Advance(1000L);
		world.Hold.SetPolicy(RgbPolicy.HoldGame);
		callCount = world.Backend.CallCount;
		gigabyteGpuDevice.Apply(OutFrame(9L, false, Blue, Blue, Blue, Blue));
		t.Eq("elite/hold-blocks-all-packets", callCount, world.Backend.CallCount);
		bool flag = gigabyteGpuDevice.Port.BeginBurst(9L);
		gigabyteGpuDevice.Apply(OutFrame(9L, false, Blue, Blue, Blue, Blue));
		gigabyteGpuDevice.Port.EndBurst();
		t.Check("elite/hold-positive-burst-full-update", flag && world.Backend.CallCount == callCount + 9);
		world.Hold.SetPolicy(RgbPolicy.Animate);
		world.Clock.Advance(1000L);
		world.Backend.StatusNext[(world.Info.Key, 113)] = new Queue<int>(new int[3] { 0, 0, -5 });
		callCount = world.Backend.CallCount;
		gigabyteGpuDevice.Apply(OutFrame(10L, false, Red, Green, Blue, Orange));
		t.Check("elite/partial-failure-keeps-active", world.Backend.CallCount == callCount + 3 && gigabyteGpuDevice.Port.Health == DeviceHealthState.Active);
		world.Clock.Advance(1000L);
		callCount = world.Backend.CallCount;
		gigabyteGpuDevice.Apply(OutFrame(11L, false, Red, Green, Blue, Orange));
		Frames(t, "elite/partial-frame-retry-full-vector", world.WritesFrom(callCount), array);
		array5 = new string[2] { "10DE:2803:1458:40F8", "10DE:2803:1458:4113" };
		foreach (string text2 in array5)
		{
			World world7 = NewWorld(text2);
			world7.Reply(113, 171, 16, 0, 0);
			GigabyteGpuDevice gigabyteGpuDevice2 = world7.Discover(out GpuAllowRow hit3);
			callCount = world7.Backend.CallCount;
			gigabyteGpuDevice2.Apply(OutFrame(1L, false, Red));
			t.Check("elite/neighbour-legacy-protocol-unchanged/" + text2, gigabyteGpuDevice2.Variant == GigabyteGpuVariant.Fusion1 && hit3.WriteLen == 4 && world7.WritesFrom(callCount).Count == 2 && world7.WritesFrom(callCount).All((byte[] f) => f.Length == 4));
		}
		array5 = new string[4] { "cycle", "breath", "wave", "music" };
		foreach (string text3 in array5)
		{
			World world8 = NewWorld("10DE:2803:1458:40F0");
			world8.Reply(113, 171, 17, 0, 0);
			GigabyteGpuDevice gigabyteGpuDevice3 = world8.Discover(out hit2);
			RgbSceneValidator.TryParse(new RgbSceneDto
			{
				Smooth = true,
				Looks = new Dictionary<string, RgbLookDto> { ["all"] = new RgbLookDto
				{
					Fx = text3,
					Color = "#ff8000",
					Bright = 50,
					Speed = 50
				} }
			}, world8.Clock.UtcNow, out RgbScene scene, out string _);
			RgbDevicePlan rgbDevicePlan = RgbResolver.Resolve(scene, gigabyteGpuDevice3, RgbPolicy.Animate, premiumAllowed: false);
			RgbLedPoint[] array9 = RgbLedMap.Map(gigabyteGpuDevice3);
			Rgb8[] scratch = new Rgb8[array9.Length];
			RgbAudioFeed.Current = new RgbAudio(1.0, 1.0, 1.0, 1.0, 1.0);
			RgbOutput rgbOutput = RgbRenderer.Compose(rgbDevicePlan, scene, array9, 1.5, premiumAllowed: false, scratch, null, 1L);
			callCount = world8.Backend.CallCount;
			gigabyteGpuDevice3.Apply(rgbOutput);
			List<byte[]> list2 = world8.WritesFrom(callCount);
			List<byte[]> second = GigabyteGpuFrames.EliteInit().Concat(GigabyteGpuFrames.EliteSequence(rgbOutput.Frame)).ToList();
			t.Check("elite/real-renderer-volatile-output/" + text3, rgbDevicePlan.Streaming && rgbDevicePlan.Fps == 2 && rgbOutput.Frame.Length == 4 && list2.Count == 17 && list2.Zip(second).All(((byte[] First, byte[] Second) p) => p.First.SequenceEqual(p.Second)));
			RgbDevicePlan rgbDevicePlan2 = RgbResolver.Resolve(scene, gigabyteGpuDevice3, RgbPolicy.HoldGame, premiumAllowed: false);
			t.Check("elite/real-resolver-held-fallback/" + text3, !rgbDevicePlan2.Streaming && !rgbDevicePlan2.RefreshUnchanged);
			RgbAudioFeed.Current = RgbAudio.Silent;
		}
	}

	private void EliteInitFailureBoundaries(RgbTest t, string[] fullInitAndUpdate)
	{
		RgbOutput rgbOutput = OutFrame(1L, false, Red, Green, Blue, Orange);
		World world = NewWorld("10DE:2803:1458:40F0");
		world.Reply(113, 171, 16, 0, 0);
		GigabyteGpuDevice gigabyteGpuDevice = world.Discover(out GpuAllowRow hit);
		t.Check("elite/init-first-failure/starts-identified", gigabyteGpuDevice.Port.Health == DeviceHealthState.Identified);
		world.Backend.StatusNext[(world.Info.Key, 113)] = new Queue<int>(new int[1] { -5 });
		int callCount = world.Backend.CallCount;
		gigabyteGpuDevice.Apply(rgbOutput);
		t.Check("elite/init-first-failure/disables-with-no-accepted-prefix", gigabyteGpuDevice.Port.Health == DeviceHealthState.Disabled && world.Backend.CallCount == callCount + 1);
		Frames(t, "elite/init-first-failure/only-first-mode-attempted", world.WritesFrom(callCount), "88 01 06 63 08 00 00 00");
		world.Clock.Advance(5001L);
		callCount = world.Backend.CallCount;
		gigabyteGpuDevice.Apply(rgbOutput);
		gigabyteGpuDevice.Reinit(RgbReinitReason.Resume);
		world.Hold.SetPolicy(RgbPolicy.HoldGame);
		gigabyteGpuDevice.Port.BeginBurst(2L);
		gigabyteGpuDevice.Apply(OutFrame(2L, false, Blue, Blue, Blue, Blue));
		gigabyteGpuDevice.Port.EndBurst();
		world.Hold.SetPolicy(RgbPolicy.Animate);
		gigabyteGpuDevice.Apply(OutOff(3L));
		t.Check("elite/init-first-failure/no-retry-or-policy-revival", gigabyteGpuDevice.Port.Health == DeviceHealthState.Disabled && world.Backend.CallCount == callCount);
		World world2 = NewWorld("10DE:2803:1458:40F0");
		world2.Reply(113, 171, 17, 0, 0);
		GigabyteGpuDevice gigabyteGpuDevice2 = world2.Discover(out hit);
		world2.Backend.StatusNext[(world2.Info.Key, 113)] = new Queue<int>(new int[2] { 0, -5 });
		callCount = world2.Backend.CallCount;
		gigabyteGpuDevice2.Apply(rgbOutput);
		t.Check("elite/init-prefix-failure/remains-active", gigabyteGpuDevice2.Port.Health == DeviceHealthState.Active && world2.Backend.CallCount == callCount + 2);
		Frames(t, "elite/init-prefix-failure/stops-at-failed-second-mode", world2.WritesFrom(callCount), "88 01 06 63 08 00 00 00", "88 01 06 63 08 01 00 00");
		IRgbFrameDropSource target = world2.Target;
		t.Check("elite/init-prefix-failure/retry-deadline-reported", target.TakeFrameDrop(out var retryAtMs) && retryAtMs == world2.Clock.NowMs + 200 && !target.TakeFrameDrop(out var _));
		callCount = world2.Backend.CallCount;
		gigabyteGpuDevice2.Apply(rgbOutput);
		world2.Clock.Advance(199L);
		gigabyteGpuDevice2.Apply(rgbOutput);
		t.Check("elite/init-prefix-failure/backoff-no-wire-traffic", world2.Backend.CallCount == callCount && gigabyteGpuDevice2.Port.Health == DeviceHealthState.Active);
		world2.Clock.Advance(1L);
		world2.Hold.SetPolicy(RgbPolicy.HoldGame);
		gigabyteGpuDevice2.Apply(rgbOutput);
		t.Eq("elite/init-prefix-failure/hold-still-blocks-due-retry", callCount, world2.Backend.CallCount);
		bool flag = gigabyteGpuDevice2.Port.BeginBurst(rgbOutput.Revision);
		gigabyteGpuDevice2.Apply(rgbOutput);
		gigabyteGpuDevice2.Port.EndBurst();
		t.Check("elite/init-prefix-failure/one-due-burst-permits-full-retry", flag && gigabyteGpuDevice2.Port.Health == DeviceHealthState.Active);
		Frames(t, "elite/init-prefix-failure/no-cache-full-init-and-banks-replayed", world2.WritesFrom(callCount), fullInitAndUpdate);
		world2.Hold.SetPolicy(RgbPolicy.Animate);
		callCount = world2.Backend.CallCount;
		gigabyteGpuDevice2.Apply(rgbOutput);
		t.Eq("elite/init-prefix-failure/cache-only-after-complete-retry", callCount, world2.Backend.CallCount);
		gigabyteGpuDevice2.Apply(OutFrame(2L, false, Blue, Green, Red, Orange));
		t.Check("elite/init-prefix-failure/next-change-no-extra-init", world2.WritesFrom(callCount).Count == 9 && world2.WritesFrom(callCount)[0].SequenceEqual(new byte[8] { 136, 1, 6, 99, 8, 0, 0, 0 }));
	}

	private void NoSaveEver(RgbTest t)
	{
		List<byte[]> list = (from c in _backends.SelectMany((SimGpuI2cBackend b) => b.Calls)
			where c.Kind == GpuOpKind.RawWrite
			select c.Data).ToList();
		t.Check("inv6/no-save-frame-ever-sent", list.All((byte[] d) => d.Length == 0 || (d[0] != 170 && (d.Length != 64 || d[0] != 19 || d[1] != 1))));
		t.Check("inv6/positive-control-many-writes", list.Count > 100, "writes " + list.Count);
		t.Check("inv1/no-call-to-denied-address", _backends.All((SimGpuI2cBackend b) => b.Calls.All(((GpuBusKey Key, byte Addr, GpuOpKind Kind, byte Reg, byte[] Data, int ReadLen) c) => !GpuDenylist.Denies(c.Addr))));
	}
}
