using System;
using System.Collections.Generic;
using System.Linq;
using ONYX.Rgb.Drivers;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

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
			if (Info.Key.Type != 0)
			{
				return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EQ() + Info.Quad.ToString().ToLowerInvariant() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CU() + Info.Key.BusNumber;
			}
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eq() + Info.Quad.ToString().ToLowerInvariant() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CU() + Info.Key.Index + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CU() + addr.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ER());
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

	public string Name => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FiP();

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
		World world = NewWorld(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aPx());
		world.Reply(117, 1, 1, 1, 0);
		GpuAllowRow hit;
		GigabyteGpuDevice gigabyteGpuDevice = world.Discover(out hit);
		int callCount = world.Backend.CallCount;
		gigabyteGpuDevice.Apply(OutFrame(1L, true, Red, Green, Blue, White));
		List<byte[]> list = world.WritesFrom(callCount);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fip(), list.Count == 6 && list.All((byte[] f) => f[0] == 22 && f[5] == 128 && f[6] == 128 && f[7] == 128), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FiQ(), list.Select((byte[] f) => f[9]).SequenceEqual(new byte[6] { 0, 1, 2, 3, 4, 5 }), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		callCount = world.Backend.CallCount;
		gigabyteGpuDevice.Apply(OutFrame(2L, true, Orange, Orange, Orange, Orange));
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fiq(), world.WritesFrom(callCount).All((byte[] f) => f[5] == byte.MaxValue && f[6] == 128 && f[7] == 0), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		callCount = world.Backend.CallCount;
		gigabyteGpuDevice.Apply(OutFrame(3L, false, Red, Green, Blue, White));
		List<byte[]> list2 = world.WritesFrom(callCount);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FiR(), list2.Count == 6 && list2[0][5] == byte.MaxValue && list2[0][6] == 0 && list2[1][5] == 0 && list2[1][6] == byte.MaxValue && list2[2][7] == byte.MaxValue && list2.All((byte[] f) => f[0] == 18), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		World world2 = NewWorld(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fir());
		world2.Reply(117, 1, 1, 1, 0);
		GigabyteGpuDevice gigabyteGpuDevice2 = world2.Discover(out hit);
		callCount = world2.Backend.CallCount;
		gigabyteGpuDevice2.Apply(OutFrame(1L, true, Red, Green, Blue, White));
		List<byte[]> list3 = world2.WritesFrom(callCount);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FiS(), list3.Count == 4 && list3[0][5] == byte.MaxValue && list3[0][6] == 0 && list3[1][5] == 0 && list3[1][6] == byte.MaxValue, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		string[] array = new string[3]
		{
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gp(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GB(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fu()
		};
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
					Dir = ((text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fu()) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kS() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kT())
				} }
			};
			if (!RgbSceneValidator.TryParse(rgbSceneDto, world.Clock.UtcNow, out var scene, out var reason))
			{
				throw new InvalidOperationException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fis() + reason);
			}
			RgbDevicePlan plan = RgbResolver.Resolve(scene, gigabyteGpuDevice, RgbPolicy.Animate, premiumAllowed: true);
			RgbLedPoint[] array2 = RgbLedMap.Map(gigabyteGpuDevice);
			Rgb8[] scratch = new Rgb8[array2.Length];
			bool flag = true;
			bool flag2 = false;
			for (int j = 0; j < 30; j++)
			{
				RgbOutput rgbOutput = RgbRenderer.Compose(plan, scene, array2, (double)j / 6.0, premiumAllowed: true, scratch, null, 4L);
				flag2 |= rgbOutput.Frame.Distinct().Count() > 1;
				callCount = world.Backend.CallCount;
				gigabyteGpuDevice.Apply(rgbOutput);
				List<byte[]> list4 = world.WritesFrom(callCount);
				flag &= list4.Count == 6 && list4.Select((byte[] f) => (f[5], f[6], f[7])).Distinct().Count() == 1;
			}
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FiT() + text, flag && flag2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		}
	}

	private void DirectRefresh(RgbTest t)
	{
		World world = NewWorld(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aPx());
		world.Reply(117, 1, 1, 1, 0);
		GpuAllowRow hit;
		GigabyteGpuDevice gigabyteGpuDevice = world.Discover(out hit);
		RgbSceneValidator.TryParse(new RgbSceneDto
		{
			Smooth = true,
			Looks = new Dictionary<string, RgbLookDto> { [_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.KE()] = new RgbLookDto
			{
				Fx = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.HV(),
				Color = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fit(),
				Bright = 100,
				Speed = 50
			} }
		}, world.Clock.UtcNow, out var scene, out var _);
		RgbAudioFeed.Current = RgbAudio.Silent;
		RgbDevicePlan rgbDevicePlan = RgbResolver.Resolve(scene, gigabyteGpuDevice, RgbPolicy.Animate, premiumAllowed: false);
		RgbLedPoint[] array = RgbLedMap.Map(gigabyteGpuDevice);
		Rgb8[] scratch = new Rgb8[array.Length];
		RgbOutput rgbOutput = RgbRenderer.Compose(rgbDevicePlan, scene, array, 1.0, premiumAllowed: false, scratch, null, 1L);
		gigabyteGpuDevice.Apply(rgbOutput);
		RgbOutput rgbOutput2 = RgbRenderer.Compose(rgbDevicePlan, scene, array, 1.0, premiumAllowed: false, scratch, rgbOutput, 1L);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FiU(), rgbOutput.Frame.SequenceEqual(rgbOutput2.Frame) && rgbOutput != rgbOutput2 && rgbDevicePlan.RefreshUnchanged && rgbDevicePlan.Fps == 6, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		world.Clock.Advance(167L);
		int callCount = world.Backend.CallCount;
		gigabyteGpuDevice.Apply(rgbOutput2);
		List<byte[]> list = world.WritesFrom(callCount);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fiu(), list.Count == 6 && list.All((byte[] f) => f[0] == 22 && f[2] == 0) && list.Select((byte[] f) => f[9]).SequenceEqual(from i in Enumerable.Range(0, 6)
			select (byte)i), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		RgbOutput output = OutFrame(2L, false, Orange, Orange, Orange, Orange);
		gigabyteGpuDevice.Apply(output);
		callCount = world.Backend.CallCount;
		gigabyteGpuDevice.Apply(output);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FiV(), world.Backend.CallCount == callCount, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		RgbPolicy[] array2 = new RgbPolicy[2]
		{
			RgbPolicy.HoldGame,
			RgbPolicy.HoldNoLease
		};
		for (int j = 0; j < array2.Length; j++)
		{
			RgbPolicy policy = array2[j];
			RgbDevicePlan rgbDevicePlan2 = RgbResolver.Resolve(scene, gigabyteGpuDevice, policy, premiumAllowed: false);
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fiv() + policy, !rgbDevicePlan2.Streaming && !rgbDevicePlan2.RefreshUnchanged, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		}
		GpuAllowRow gpuAllowRow = world.Row(117);
		GpuQuad.TryParse(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FiW(), out var q);
		RgbDeviceCaps rgbDeviceCaps = GigabyteGpuFamily.CapsFor(gpuAllowRow with
		{
			Quad = q
		});
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fiw(), rgbDeviceCaps.StreamMaxFps == 2 && rgbDeviceCaps.StreamKeepAlive, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		RgbDeviceCaps rgbDeviceCaps2 = GigabyteGpuFamily.CapsFor(NewWorld(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FiX()).Row(117));
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fix(), rgbDeviceCaps2.StreamMaxFps == 0 && !rgbDeviceCaps2.StreamKeepAlive, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
	}

	private void SyncedEffects(RgbTest t)
	{
		string[] array = new string[4]
		{
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Hu(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ht(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.HU(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.HV()
		};
		foreach (string text in array)
		{
			World world = NewWorld(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aPx());
			world.Reply(117, 1, 1, 1, 0);
			GpuAllowRow hit;
			GigabyteGpuDevice gigabyteGpuDevice = world.Discover(out hit);
			RgbSceneValidator.TryParse(new RgbSceneDto
			{
				Smooth = true,
				Looks = new Dictionary<string, RgbLookDto> { [_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.KE()] = new RgbLookDto
				{
					Fx = text,
					Color = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.HG(),
					Bright = 100,
					Speed = 50
				} }
			}, world.Clock.UtcNow, out var scene, out var _);
			RgbDevicePlan rgbDevicePlan = RgbResolver.Resolve(scene, gigabyteGpuDevice, RgbPolicy.Animate, premiumAllowed: false);
			RgbLedPoint[] array2 = RgbLedMap.Map(gigabyteGpuDevice);
			Rgb8[] scratch = new Rgb8[array2.Length];
			int callCount = world.Backend.CallCount;
			RgbAudioFeed.Current = new RgbAudio(1.0, 1.0, 1.0, 1.0, 1.0);
			RgbOutput output = RgbRenderer.Compose(rgbDevicePlan, scene, array2, 1.5, premiumAllowed: false, scratch, null, 1L);
			gigabyteGpuDevice.Apply(output);
			List<byte[]> list = world.WritesFrom(callCount);
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FiY() + text, rgbDevicePlan.Streaming && list.Count == 6 && list.All((byte[] f) => f[0] == 22 && f[2] == 0) && list.All((byte[] f) => f[5] == (output.Frame.Sum((Rgb8 c) => c.R) + 2) / 4 && f[6] == (output.Frame.Sum((Rgb8 c) => c.G) + 2) / 4 && f[7] == (output.Frame.Sum((Rgb8 c) => c.B) + 2) / 4) && world.WriteTimes.Last() - world.WriteTimes[world.WriteTimes.Count - 6] == 100, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			byte[] array3 = list.Last();
			GpuI2cTarget? target = world.Target;
			GpuOp op = GpuOp.RawWrite(array3);
			TxResult txResult = target.Execute(in op);
			world.Clock.Advance(20L);
			GpuI2cTarget? target2 = world.Target;
			op = GpuOp.RawWrite(array3);
			TxResult txResult2 = target2.Execute(in op);
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fiy() + text, txResult == TxResult.RateLimited && txResult2 == TxResult.Ok, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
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
			list.Add(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dwG());
		}
		return string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET(), list);
	}

	private static string[] Six(string head, string tail = "00")
	{
		return Enumerable.Range(0, 6).Select(delegate(int z)
		{
			string[] obj = new string[5]
			{
				head,
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET(),
				null,
				null,
				null
			};
			int num = z;
			obj[2] = num.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dt());
			obj[3] = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET();
			obj[4] = tail;
			return Pad(string.Concat(obj), 64);
		}).ToArray();
	}

	private static void Frames(RgbTest t, string row, IReadOnlyList<byte[]> actual, params string[] expected)
	{
		t.Eq(row + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FiZ(), expected.Length, actual.Count);
		for (int i = 0; i < expected.Length; i++)
		{
			t.Hex(row + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL() + i, expected[i], (i < actual.Count) ? actual[i] : Array.Empty<byte>());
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
				num = (((num & (true ? 1u : 0u)) != 0) ? ((num >> 1) ^ 0xEDB88320u) : (num >> 1));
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
		World world = NewWorld(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aPx());
		world.Reply(117, 1, 1, 1, 0);
		GpuAllowRow hit;
		GigabyteGpuDevice gigabyteGpuDevice = world.Discover(out hit);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fiz(), gigabyteGpuDevice != null && (object)hit != null && hit.Addr7 == 117 && gigabyteGpuDevice.Variant == GigabyteGpuVariant.Blackwell && gigabyteGpuDevice.Layout?.Id == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qX(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		if (gigabyteGpuDevice != null && world.Target != null)
		{
			t.Eq(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FJA(), 2, world.Backend.CallCount);
			(GpuBusKey, byte, GpuOpKind, byte, byte[], int) tuple = world.Backend.Calls[0];
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FJa(), tuple.Item3 == GpuOpKind.RawWrite && tuple.Item2 == 117 && tuple.Item4 == 0 && tuple.Item5.Length == 64, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			t.Hex(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FJB(), Pad(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FJb(), 64), tuple.Item5);
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FJC(), Crc32(tuple.Item5) == 3142712823u, Crc32(tuple.Item5).ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BVu()));
			(GpuBusKey, byte, GpuOpKind, byte, byte[], int) tuple2 = world.Backend.Calls[1];
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FJc(), tuple2.Item3 == GpuOpKind.RawRead && tuple2.Item6 == 4 && tuple2.Item2 == 117, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FJD(), gigabyteGpuDevice.FieldLine.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aPx(), StringComparison.Ordinal) && gigabyteGpuDevice.FieldLine.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FJd(), StringComparison.Ordinal), gigabyteGpuDevice.FieldLine);
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FJE(), gigabyteGpuDevice.Id == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fdo() && gigabyteGpuDevice.Brand == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.jI() && gigabyteGpuDevice.Bus == RgbBusKind.NvI2c && gigabyteGpuDevice.Family == RgbFamily.GigabyteGpu && gigabyteGpuDevice.Name == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FJe(), gigabyteGpuDevice.Id + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kc() + gigabyteGpuDevice.Name);
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FJF(), gigabyteGpuDevice.Caps.Class == RgbClass.GpuNv && gigabyteGpuDevice.Caps.StreamMaxFps == 6 && gigabyteGpuDevice.Caps.HwModes == (RgbHwModes.Static | RgbHwModes.Breath | RgbHwModes.Cycle | RgbHwModes.Rainbow) && gigabyteGpuDevice.Caps.HwSpeed && gigabyteGpuDevice.Caps.HwBrightness && gigabyteGpuDevice.Caps.PreferHwForFree && !gigabyteGpuDevice.Caps.ReadOnly, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FJf(), gigabyteGpuDevice.Zones.Count == 4 && gigabyteGpuDevice.Zones.All((RgbZone z) => z.Group == RgbGroup.Gpu && z.Kind == RgbZoneKind.GpuZone && z.LedCount == 1) && gigabyteGpuDevice.Zones.Select((RgbZone z) => z.Index).SequenceEqual(new int[4] { 0, 1, 2, 3 }), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			t.Eq(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FJG(), 120, world.Target.MinSpacingMs);
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FJg(), gigabyteGpuDevice.Port == world.Target && gigabyteGpuDevice.Port.Health == DeviceHealthState.Identified, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			int callCount = world.Backend.CallCount;
			long sleptMs = world.Clock.SleptMs;
			world.WriteTimes.Clear();
			gigabyteGpuDevice.Apply(OutFrame(1L, false, Red, Red, Red, Red));
			List<byte[]> list = world.WritesFrom(callCount);
			Frames(t, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eb(), list, Six(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FJH(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dwG()));
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FJh(), list.Count > 0 && Crc32(list[0]) == 2015938896, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FJI(), SpacedExactly(world.WriteTimes, 0, 120L) && world.WriteTimes.Count == 6, string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG(), world.WriteTimes));
			t.Eq(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FJi(), 600L, world.Clock.SleptMs - sleptMs);
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FJJ(), gigabyteGpuDevice.Port.Health == DeviceHealthState.Active, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			callCount = world.Backend.CallCount;
			gigabyteGpuDevice.Apply(OutHw(2L, new RgbHwIntent(HwMode.Static, Green, 45, 50), new RgbHwIntent(HwMode.Static, Blue, 45, 50), new RgbHwIntent(HwMode.Static, White, 45, 50), new RgbHwIntent(HwMode.Static, Orange, 45, 50)));
			Frames(t, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ed(), world.WritesFrom(callCount), Pad(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FJj(), 64), Pad(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FJK(), 64), Pad(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FJk(), 64), Pad(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FJL(), 64), Pad(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FJl(), 64), Pad(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FJM(), 64));
			callCount = world.Backend.CallCount;
			gigabyteGpuDevice.Apply(OutHw(3L, Same(4, new RgbHwIntent(HwMode.Breath, Cyan, 40, 40))));
			Frames(t, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FJm(), world.WritesFrom(callCount), Six(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FJN(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dwG()));
			callCount = world.Backend.CallCount;
			gigabyteGpuDevice.Apply(OutHw(4L, Same(4, new RgbHwIntent(HwMode.Cycle, Red, 100, 70))));
			Frames(t, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FJn(), world.WritesFrom(callCount), Six(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FJO(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dwG()));
			callCount = world.Backend.CallCount;
			int count = world.WriteTimes.Count;
			gigabyteGpuDevice.Apply(OutFrame(5L, true, Magenta, Magenta, Magenta, Magenta));
			Frames(t, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FJo(), world.WritesFrom(callCount), Six(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FJP(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dwG()));
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FJp(), SpacedExactly(world.WriteTimes, count, 20L) && world.WriteTimes[count] - world.WriteTimes[count - 1] >= 120, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			callCount = world.Backend.CallCount;
			gigabyteGpuDevice.Apply(OutFrame(6L, false, Magenta, Magenta, Magenta, Magenta));
			Frames(t, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FJQ(), world.WritesFrom(callCount), Six(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FJq(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dwG()));
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FJR(), SpacedExactly(world.WriteTimes, count + 5, 120L), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			callCount = world.Backend.CallCount;
			gigabyteGpuDevice.Apply(OutFrame(7L, false, Magenta, Magenta, Magenta, Red));
			Frames(t, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FJr(), world.WritesFrom(callCount), Pad(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FJS(), 64), Pad(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FJs(), 64), Pad(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FJT(), 64));
			callCount = world.Backend.CallCount;
			gigabyteGpuDevice.Apply(OutOff(8L));
			Frames(t, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FJt(), world.WritesFrom(callCount), Six(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FJU(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dwG()));
			callCount = world.Backend.CallCount;
			gigabyteGpuDevice.Apply(OutOff(9L));
			t.Eq(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FJu(), callCount, world.Backend.CallCount);
			gigabyteGpuDevice.Apply(OutHw(10L, Same(4, new RgbHwIntent(HwMode.Static, Red, 50, 0))));
			t.Eq(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FJV(), callCount, world.Backend.CallCount);
			gigabyteGpuDevice.Reinit(RgbReinitReason.Resume);
			gigabyteGpuDevice.Apply(OutOff(11L));
			t.Eq(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FJv(), callCount + 6, world.Backend.CallCount);
			byte[] array = new byte[64];
			array[0] = 19;
			array[1] = 1;
			callCount = world.Backend.CallCount;
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FJW(), Crc32(array) == 4051668233u, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			string row = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FJw();
			GpuI2cTarget? target = world.Target;
			GpuOp op = GpuOp.RawWrite(array);
			t.Check(row, target.Execute(in op) == TxResult.SaveRefused && world.Backend.CallCount == callCount, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			t.Throws<ArgumentOutOfRangeException>(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FJX(), delegate
			{
				GigabyteGpuFrames.BlackwellFrame(19, 1, 0, 10, Red, 0);
			});
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FJx(), world.Target.Health == DeviceHealthState.Active, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FJY(), RgbSelftestRunner.Capture.Count(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FJy()) == 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			gigabyteGpuDevice.Close();
			callCount = world.Backend.CallCount;
			gigabyteGpuDevice.Apply(OutFrame(12L, false, Blue, Blue, Blue, Blue));
			t.Eq(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FJZ(), callCount, world.Backend.CallCount);
		}
	}

	private void OwnerCardNegatives(RgbTest t)
	{
		World world = NewWorld(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aPx());
		world.Reply(117, default(byte), default(byte), default(byte), default(byte));
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FJz(), world.Discover(out GpuAllowRow hit) == null && world.Backend.CallCount == 2 && world.WritesFrom(0).Count == 1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eVE() + world.Backend.CallCount);
		World world2 = NewWorld(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aPx());
		world2.Reply(117, 1, 3, 1, 0);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FjA(), world2.Discover(out hit) == null && world2.Backend.CallCount == 2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		World world3 = NewWorld(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aPx());
		world3.Reply(117, 1, 1, 2, 0);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fja(), world3.Discover(out hit) == null && world3.Backend.CallCount == 2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		World world4 = NewWorld(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aPx());
		world4.Reply(117, 1, 1, 1, 0);
		world4.Backend.StatusNext[(world4.Info.Key, 117)] = new Queue<int>(new int[1] { -1 });
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FjB(), world4.Discover(out hit) == null && world4.Backend.CallCount == 1 && world4.Backend.Calls[0].Kind == GpuOpKind.RawWrite, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Eq(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fjb(), 1, RgbSelftestRunner.Capture.Count(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FjC()));
		World world5 = NewWorld(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aPx());
		world5.Reply(117, 1, 1, 1, 0);
		world5.Backend.StatusNext[(world5.Info.Key, 117)] = new Queue<int>(new int[2] { 0, -1 });
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fjc(), world5.Discover(out hit) == null && world5.Backend.CallCount == 2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		World e = NewWorld(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aPx());
		GpuIdentityChannel ch = e.G.ForCandidate(e.Row(117));
		e.Reply(117, default(byte), default(byte), default(byte), default(byte));
		object facts;
		bool flag = e.Family.Identify(ch, e.Row(117), e.Ctx, out facts);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FjD(), !flag && facts == null && ch.State == DeviceHealthState.Rejected && !e.Family.Identify(ch, e.Row(117), e.Ctx, out object _) && e.Backend.CallCount == 2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fjd(), ThrowsInvalid(delegate
		{
			e.G.Bind(ch, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ua(), GigabyteGpuFamily.CapsFor(e.Row(117)));
		}), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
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
		World world = NewWorld(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ezG());
		world.Reply(113, 171, 16, 82, 7);
		GpuAllowRow hit;
		GigabyteGpuDevice gigabyteGpuDevice = world.Discover(out hit);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FjE(), gigabyteGpuDevice != null && ((int?)hit?.Addr7).GetValueOrDefault() == 113 && gigabyteGpuDevice.Variant == GigabyteGpuVariant.Fusion2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		if (gigabyteGpuDevice != null && world.Target != null)
		{
			Frames(t, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fje(), world.WritesFrom(0), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eVi());
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FjF(), world.Backend.CallCount == 2 && world.Backend.Calls[1].Kind == GpuOpKind.RawRead && world.Backend.Calls[1].ReadLen == 4, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			(string, byte[])[] array = new(string, byte[])[3]
			{
				(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fjf(), new byte[4] { 171, 171, 171, 171 }),
				(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FjG(), new byte[4]),
				(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fjg(), new byte[4] { 171, 0, 0, 0 })
			};
			for (int i = 0; i < array.Length; i++)
			{
				(string, byte[]) tuple = array[i];
				string item = tuple.Item1;
				byte[] item2 = tuple.Item2;
				World world2 = NewWorld(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ezG());
				world2.Reply(113, item2);
				t.Check(item, world2.Discover(out GpuAllowRow _) == null && world2.Backend.CallCount == 2 && world2.WritesFrom(0).Count == 1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			}
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FjH(), gigabyteGpuDevice.Caps.StreamMaxFps == 2 && gigabyteGpuDevice.Caps.Class == RgbClass.GpuNv && gigabyteGpuDevice.Zones.Count == 1 && world.Target.MinSpacingMs == 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			int callCount = world.Backend.CallCount;
			gigabyteGpuDevice.Apply(OutFrame(1L, false, Red));
			Frames(t, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fjh(), world.WritesFrom(callCount), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FjI(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fji(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FjJ(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fji(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fjj(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FjK(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fjk(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FjL(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fjl(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FjM());
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fjm(), world.Clock.SleptMs == 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			callCount = world.Backend.CallCount;
			gigabyteGpuDevice.Apply(OutHw(2L, new RgbHwIntent(HwMode.Breath, Blue, 40, 30)));
			Frames(t, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FjN(), world.WritesFrom(callCount), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fjn(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FjO(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fjo(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FjO(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FjP(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fjp(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FjQ(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fjq(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FjR(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fjr());
			callCount = world.Backend.CallCount;
			gigabyteGpuDevice.Apply(OutHw(3L, new RgbHwIntent(HwMode.Breath, Blue, 40, 30)));
			t.Eq(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FjS(), callCount, world.Backend.CallCount);
			callCount = world.Backend.CallCount;
			gigabyteGpuDevice.Apply(OutHw(4L, new RgbHwIntent(HwMode.Cycle, Blue, 100, 100)));
			Frames(t, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fjs(), world.WritesFrom(callCount), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FjT(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fjt(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FjU(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fju(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FjV());
			callCount = world.Backend.CallCount;
			gigabyteGpuDevice.Apply(OutOff(5L));
			Frames(t, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fjv(), world.WritesFrom(callCount), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FjI(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FjW(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FjJ(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FjW(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fjj(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fjw(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fjk(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FjX(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fjl(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fjx());
			callCount = world.Backend.CallCount;
			string row = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FjY();
			GpuI2cTarget? target = world.Target;
			GpuOp op = GpuOp.RawWrite(new byte[8] { 170, 0, 0, 0, 0, 0, 0, 0 });
			t.Check(row, target.Execute(in op) == TxResult.SaveRefused && world.Backend.CallCount == callCount, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			string row2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fjy();
			GpuI2cTarget? target2 = world.Target;
			op = GpuOp.RawWrite(new byte[8] { 64, 0, 0, 0, 4, 0, 0, 0 });
			t.Check(row2, target2.Execute(in op) == TxResult.Ok && world.Backend.CallCount == callCount + 1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		}
	}

	private void Fusion1(RgbTest t)
	{
		World world = NewWorld(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FjZ());
		world.Reply(99, 171, 18, 0, 0);
		GpuAllowRow hit;
		GigabyteGpuDevice gigabyteGpuDevice = world.Discover(out hit);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fjz(), gigabyteGpuDevice != null && ((int?)hit?.Addr7).GetValueOrDefault() == 99 && hit.WriteLen == 4 && gigabyteGpuDevice.Variant == GigabyteGpuVariant.Fusion1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		if (gigabyteGpuDevice != null && world.Target != null)
		{
			Frames(t, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FKA(), world.WritesFrom(0), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FKa());
			t.Eq(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FKB(), 2, world.Backend.CallCount);
			World world2 = NewWorld(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FjZ());
			world2.Reply(99, 171, 19, 0, 0);
			GpuAllowRow hit2;
			GigabyteGpuDevice gigabyteGpuDevice2 = world2.Discover(out hit2);
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FKb(), gigabyteGpuDevice2 == null && world2.Backend.CallCount == 3 && world2.Backend.Calls[2].Addr == 50 && world2.Backend.Calls[2].Kind == GpuOpKind.RawWrite && RgbTest.ToHex(world2.Backend.Calls[2].Data) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eVi(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eVE() + world2.Backend.CallCount);
			int callCount = world.Backend.CallCount;
			gigabyteGpuDevice.Apply(OutHw(1L, new RgbHwIntent(HwMode.Static, Green, 50, 50)));
			Frames(t, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FKC(), world.WritesFrom(callCount), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FKc(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FKD());
			callCount = world.Backend.CallCount;
			gigabyteGpuDevice.Apply(OutHw(2L, new RgbHwIntent(HwMode.Static, Blue, 50, 50)));
			Frames(t, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FKd(), world.WritesFrom(callCount), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FKE());
			callCount = world.Backend.CallCount;
			gigabyteGpuDevice.Apply(OutHw(3L, new RgbHwIntent(HwMode.Rainbow, Blue, 100, 100)));
			Frames(t, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FKe(), world.WritesFrom(callCount), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FKF());
			callCount = world.Backend.CallCount;
			gigabyteGpuDevice.Apply(OutOff(4L));
			Frames(t, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FKf(), world.WritesFrom(callCount), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FKG(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FKg());
			callCount = world.Backend.CallCount;
			string row = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FKH();
			GpuI2cTarget? target = world.Target;
			GpuOp op = GpuOp.RawWrite(new byte[4] { 170, 0, 0, 0 });
			t.Check(row, target.Execute(in op) == TxResult.SaveRefused && world.Backend.CallCount == callCount, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			string row2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FKh();
			GpuI2cTarget? target2 = world.Target;
			op = GpuOp.RawWrite(new byte[8] { 64, 0, 0, 0, 0, 0, 0, 0 });
			t.Check(row2, target2.Execute(in op) == TxResult.ShapeRefused && world.Backend.CallCount == callCount, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FKI(), gigabyteGpuDevice.Caps.StreamMaxFps == 2 && gigabyteGpuDevice.Zones.Count == 1 && world.Target.MinSpacingMs == 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			World world3 = NewWorld(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FKi());
			world3.Reply(98, 171, 17, 82, 3);
			GpuAllowRow hit3;
			GigabyteGpuDevice gigabyteGpuDevice3 = world3.Discover(out hit3);
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FKJ(), gigabyteGpuDevice3 != null && ((int?)hit3?.Addr7).GetValueOrDefault() == 98 && hit3.WriteLen == 8, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			if (gigabyteGpuDevice3 != null && world3.Target != null)
			{
				Frames(t, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FKj(), world3.WritesFrom(0), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eVi());
				callCount = world3.Backend.CallCount;
				gigabyteGpuDevice3.Apply(OutFrame(1L, false, White));
				Frames(t, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FKK(), world3.WritesFrom(callCount), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FKk(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FKL());
				callCount = world3.Backend.CallCount;
				string row3 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FKl();
				GpuI2cTarget? target3 = world3.Target;
				op = GpuOp.RawWrite(new byte[8] { 170, 0, 0, 0, 0, 0, 0, 0 });
				t.Check(row3, target3.Execute(in op) == TxResult.SaveRefused && world3.Backend.CallCount == callCount, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			}
		}
	}

	private void DenyList(RgbTest t)
	{
		GpuQuad.TryParse(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FKM(), out var q1650);
		GpuQuad.TryParse(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FKm(), out var q1651);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FKN(), GpuAllowlist.For(q1650, GpuBusType.Nv).Count == 0 && GpuAllowlist.Disabled.Any(((GpuQuad Quad, GpuBusType Bus, byte Addr7, string Reason) d) => d.Quad == q1650 && d.Addr7 == 85 && d.Reason.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gGy(), StringComparison.Ordinal)), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FKn(), GpuAllowlist.For(q1651, GpuBusType.Nv).Count == 0 && GpuAllowlist.Disabled.Any(((GpuQuad Quad, GpuBusType Bus, byte Addr7, string Reason) d) => d.Quad == q1651 && d.Addr7 == 80 && d.Reason.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gGy(), StringComparison.Ordinal)), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		World w = NewWorld(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FKM());
		GpuAllowRow fake = new GpuAllowRow(q1650, GpuBusType.Nv, 85, RgbFamily.GigabyteGpu, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EC(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qQ(), 4, 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FKO());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FKo(), w.Family.Handles(fake), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FKP(), ThrowsInvalid(delegate
		{
			w.G.ForCandidate(fake);
		}) && w.Backend.CallCount == 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		GpuIdentityChannel ch = new GpuIdentityChannel(w.G, new GpuEndpoint(fake, GpuShapeTable.For(fake.Family, fake.Variant), new DeviceHealth(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FKp(), new BusHealth()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FKp(), identity: true));
		object facts;
		bool flag = w.Family.Identify(ch, fake, w.Ctx, out facts);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FKQ(), !flag && facts == null && w.Backend.CallCount == 0 && w.Backend.DeniedCount == 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		SimGpuI2cBackend backend = w.Backend;
		GpuBusKey key = w.Info.Key;
		GpuOp op = GpuOp.RawWrite(GigabyteGpuFrames.FusionQuery(4));
		int num = backend.Execute(key, 85, in op, Span<byte>.Empty);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FKq(), num != 0 && w.Backend.DeniedCount == 1 && w.Backend.CallCount == 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		SimGpuI2cBackend backend2 = w.Backend;
		GpuBusKey key2 = w.Info.Key;
		op = GpuOp.RawWrite(GigabyteGpuFrames.FusionQuery(4));
		int num2 = backend2.Execute(key2, 71, in op, Span<byte>.Empty);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FKR(), w.Backend.CallCount == 1 && w.Backend.DeniedCount == 1 && num2 == -1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FKr(), GpuAllowlist.Rows.Where((GpuAllowRow x) => x.Family == RgbFamily.GigabyteGpu).All((GpuAllowRow x) => !Invariant1.IsCoreDenied(x.Addr7)), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
	}

	private void NvapiSequences(RgbTest t)
	{
		World world = NewWorld(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ezG());
		world.Reply(113, 171, 16, 82, 7);
		world.Discover(out GpuAllowRow hit);
		List<(GpuBusKey, byte, GpuOpKind, byte, byte[], int)> calls = world.Backend.Calls;
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FKS(), calls.Count == 2 && calls[0].Item3 == GpuOpKind.RawWrite && calls[0].Item4 == 0 && calls[0].Item5.Length == 8 && calls[1].Item3 == GpuOpKind.RawRead && calls[1].Item4 == 0 && calls[1].Item6 == 4 && calls.All<(GpuBusKey, byte, GpuOpKind, byte, byte[], int)>(((GpuBusKey Key, byte Addr, GpuOpKind Kind, byte Reg, byte[] Data, int ReadLen) x) => x.Addr == 113), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		World world2 = NewWorld(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aPx());
		world2.Reply(117, 1, 1, 1, 0);
		world2.Discover(out hit);
		List<(GpuBusKey, byte, GpuOpKind, byte, byte[], int)> calls2 = world2.Backend.Calls;
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FKs(), calls2.Count == 2 && calls2[0].Item3 == GpuOpKind.RawWrite && calls2[0].Item5.Length == 64 && calls2[1].Item3 == GpuOpKind.RawRead && calls2[1].Item6 == 4 && calls2.All<(GpuBusKey, byte, GpuOpKind, byte, byte[], int)>(((GpuBusKey Key, byte Addr, GpuOpKind Kind, byte Reg, byte[] Data, int ReadLen) x) => x.Addr == 117), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		World world3 = NewWorld(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ezV());
		world3.Reply(71, 171, 16, 51, 68);
		GpuIdentityChannel gpuIdentityChannel = world3.G.ForCandidate(world3.Row(71));
		string row = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FKT();
		GpuOp op = GpuOp.RawWrite(new byte[1] { 171 });
		t.Check(row, gpuIdentityChannel.Execute(in op) == TxResult.ShapeRefused && world3.Backend.CallCount == 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		string row2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FKt();
		op = GpuOp.RawWrite(GigabyteGpuFrames.FusionQuery(8));
		GpuOp second = GpuOp.RawRead(4);
		t.Check(row2, gpuIdentityChannel.ExecutePair(in op, in second, new byte[4]) == TxResult.ShapeRefused && world3.Backend.CallCount == 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		string row3 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FKU();
		op = GpuOp.RawWrite(GigabyteGpuFrames.BlackwellQuery());
		second = GpuOp.RawRead(4);
		t.Check(row3, gpuIdentityChannel.ExecutePair(in op, in second, new byte[4]) == TxResult.ShapeRefused && world3.Backend.CallCount == 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		object facts;
		bool flag = world3.Family.Identify(gpuIdentityChannel, world3.Row(71), world3.Ctx, out facts);
		List<(GpuBusKey, byte, GpuOpKind, byte, byte[], int)> calls3 = world3.Backend.Calls;
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FKu(), flag && calls3.Count == 2 && calls3[0].Item3 == GpuOpKind.RawWrite && RgbTest.ToHex(calls3[0].Item5) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FKa() && calls3[1].Item3 == GpuOpKind.RawRead && calls3[1].Item6 == 4, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		World world4 = NewWorld(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FKi());
		GpuIdentityChannel gpuIdentityChannel2 = world4.G.ForCandidate(world4.Row(98));
		string row4 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FKV();
		op = GpuOp.RawWrite(GigabyteGpuFrames.FusionQuery(4));
		second = GpuOp.RawRead(4);
		t.Check(row4, gpuIdentityChannel2.ExecutePair(in op, in second, new byte[4]) == TxResult.ShapeRefused && world4.Backend.CallCount == 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
	}

	private void AdlSequences(RgbTest t)
	{
		World world = NewWorld(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eux(), GpuBusType.Amd, 3);
		world.Reply(117, 1, 2, 1, 0);
		world.Reply(115, 171, 17, 82, 3);
		GpuAllowRow hit;
		GigabyteGpuDevice gigabyteGpuDevice = world.Discover(out hit);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FKv(), gigabyteGpuDevice != null && ((int?)hit?.Addr7).GetValueOrDefault() == 117 && world.Backend.CallCount == 2 && world.Backend.CallsTo(115) == 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FKW(), world.Backend.Calls.Count == 2 && world.Backend.Calls[0].Data.Length == 64 && RgbTest.ToHex(world.Backend.Calls[0].Data.AsSpan(0, 2)) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FJb() && world.Backend.Calls[1].ReadLen == 4, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		if (gigabyteGpuDevice != null)
		{
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FKw(), gigabyteGpuDevice.Caps.Class == RgbClass.GpuAmd && gigabyteGpuDevice.Caps.StreamMaxFps == 0 && gigabyteGpuDevice.Bus == RgbBusKind.AdlI2c && gigabyteGpuDevice.Id == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FKX(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			int callCount = world.Backend.CallCount;
			gigabyteGpuDevice.Apply(OutFrame(1L, true, Red, Red, Red, Red));
			List<byte[]> list = world.WritesFrom(callCount);
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FKx(), list.Count == 6 && list.All((byte[] x) => x[0] == 18 && x[2] == 1), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		}
		(string, byte[])[] array = new(string, byte[])[2]
		{
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FKY(), new byte[4] { 171, 171, 171, 171 }),
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FKy(), new byte[4])
		};
		GpuAllowRow hit2;
		for (int i = 0; i < array.Length; i++)
		{
			(string, byte[]) tuple = array[i];
			string item = tuple.Item1;
			byte[] item2 = tuple.Item2;
			World world2 = NewWorld(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eux(), GpuBusType.Amd, 3);
			world2.Reply(117, item2);
			GigabyteGpuDevice gigabyteGpuDevice2 = world2.Discover(out hit2);
			t.Check(item, gigabyteGpuDevice2 == null && world2.Backend.CallsTo(117) == 2 && world2.Backend.CallsTo(115) == 1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		}
		World world3 = NewWorld(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eux(), GpuBusType.Amd, 3);
		world3.Reply(117, 1, 2, 1, 0);
		world3.Reply(115, 171, 17, 82, 3);
		world3.Backend.StatusNext[(world3.Info.Key, 117)] = new Queue<int>(new int[1] { -1 });
		GpuAllowRow hit3;
		GigabyteGpuDevice gigabyteGpuDevice3 = world3.Discover(out hit3);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FKZ(), world3.Backend.CallsTo(117) == 1 && world3.Backend.Calls[0].Kind == GpuOpKind.RawWrite, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FKz(), world3.Backend.Calls.Count >= 2 && world3.Backend.Calls[1].Addr == 115 && RgbTest.ToHex(world3.Backend.Calls[1].Data) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eVi(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FkA(), gigabyteGpuDevice3 != null && ((int?)hit3?.Addr7).GetValueOrDefault() == 115 && gigabyteGpuDevice3.Variant == GigabyteGpuVariant.Fusion2 && world3.Backend.CallCount == 3, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		World world4 = NewWorld(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eVg(), GpuBusType.Amd, 5);
		world4.Reply(98, 171, 17, 82, 3);
		GigabyteGpuDevice gigabyteGpuDevice4 = world4.Discover(out hit2);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eVj(), gigabyteGpuDevice4 != null && world4.Backend.CallCount == 2 && RgbTest.ToHex(world4.Backend.Calls[0].Data) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eVi() && world4.Backend.Calls[1].ReadLen == 4, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		World world5 = NewWorld(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eVg(), GpuBusType.Amd, 5);
		world5.Reply(98, 171, 171, 171, 171);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eVK(), world5.Discover(out hit2) == null && world5.Backend.CallCount == 2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		World world6 = NewWorld(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eVg(), GpuBusType.Amd, 5);
		world6.Reply(98, 171, 17, 82, 3);
		world6.Backend.StatusNext[(world6.Info.Key, 98)] = new Queue<int>(new int[1] { -1 });
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fka(), world6.Discover(out hit2) == null && world6.Backend.CallCount == 1 && world6.Backend.Calls[0].Kind == GpuOpKind.RawWrite, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
	}

	private void Candidates(RgbTest t)
	{
		GpuQuad.TryParse(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FAe(), out var q);
		IReadOnlyList<GpuAllowRow> readOnlyList = GpuAllowlist.For(q, GpuBusType.Nv);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FkB(), readOnlyList.Count == 2 && readOnlyList[0].Addr7 == 117 && readOnlyList[1].Addr7 == 113, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		World world = NewWorld(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FAe());
		world.Reply(113, 171, 16, 82, 7);
		GpuAllowRow hit;
		GigabyteGpuDevice gigabyteGpuDevice = world.Discover(out hit);
		List<(GpuBusKey, byte, GpuOpKind, byte, byte[], int)> calls = world.Backend.Calls;
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fkb(), gigabyteGpuDevice != null && ((int?)hit?.Addr7).GetValueOrDefault() == 113 && calls.Count == 3 && calls[0].Item2 == 117 && calls[0].Item5.Length == 64 && calls[1].Item2 == 113 && calls[1].Item5.Length == 8 && calls[2].Item3 == GpuOpKind.RawRead, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		World world2 = NewWorld(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FAe());
		world2.Reply(117, 1, 1, 1, 0);
		world2.Reply(113, 171, 16, 82, 7);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FkC(), world2.Discover(out GpuAllowRow hit2) != null && ((int?)hit2?.Addr7).GetValueOrDefault() == 117 && world2.Backend.CallsTo(113) == 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		World world3 = NewWorld(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FAe());
		world3.Reply(117, default(byte), default(byte), default(byte), default(byte));
		world3.Reply(113, 171, 16, 82, 7);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fkc(), world3.Discover(out GpuAllowRow hit3) != null && ((int?)hit3?.Addr7).GetValueOrDefault() == 113 && world3.Backend.CallsTo(117) == 2 && world3.Backend.CallsTo(113) == 2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		World world4 = NewWorld(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FAe());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FkD(), world4.Discover(out GpuAllowRow _) == null && world4.Backend.CallCount == 2 && world4.Backend.Calls.All(((GpuBusKey Key, byte Addr, GpuOpKind Kind, byte Reg, byte[] Data, int ReadLen) x) => x.Kind == GpuOpKind.RawWrite), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
	}

	private void Isolation(RgbTest t)
	{
		World world = NewWorld(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aPx());
		world.Reply(117, 1, 1, 1, 0);
		GpuAllowRow hit;
		GigabyteGpuDevice gigabyteGpuDevice = world.Discover(out hit);
		if (gigabyteGpuDevice == null)
		{
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fkd(), ok: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			return;
		}
		world.Backend.StatusNext[(world.Info.Key, 117)] = new Queue<int>(new int[1] { -5 });
		int callCount = world.Backend.CallCount;
		gigabyteGpuDevice.Apply(OutFrame(1L, false, Red, Red, Red, Red));
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FkE(), world.Backend.CallCount == callCount + 1 && gigabyteGpuDevice.Port.Health == DeviceHealthState.Disabled, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Eq(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fke(), 1, RgbSelftestRunner.Capture.Count(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FkF()));
		gigabyteGpuDevice.Apply(OutFrame(2L, false, Blue, Blue, Blue, Blue));
		gigabyteGpuDevice.Apply(OutOff(3L));
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fkf(), world.Backend.CallCount == callCount + 1 && RgbSelftestRunner.Capture.Count(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FkF()) == 1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FkG(), RgbSelftestRunner.Capture.Count(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FJy()) == 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
	}

	private void HoldAndBind(RgbTest t)
	{
		World world = NewWorld(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aPx());
		world.Reply(117, 1, 1, 1, 0);
		GpuAllowRow hit;
		GigabyteGpuDevice gigabyteGpuDevice = world.Discover(out hit);
		if (gigabyteGpuDevice == null)
		{
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fkg(), ok: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			return;
		}
		world.Hold.SetPolicy(RgbPolicy.HoldGame);
		int callCount = world.Backend.CallCount;
		gigabyteGpuDevice.Apply(OutFrame(1L, false, Red, Red, Red, Red));
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FkH(), world.Backend.CallCount == callCount && RgbSelftestRunner.Capture.Count(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FJy()) == 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		bool flag = gigabyteGpuDevice.Port.BeginBurst(7L);
		gigabyteGpuDevice.Apply(OutFrame(7L, false, Red, Red, Red, Red));
		gigabyteGpuDevice.Port.EndBurst();
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fkh(), flag && world.Backend.CallCount == callCount + 6 && world.WritesFrom(callCount).All((byte[] x) => x[0] == 18 && x[2] == 1), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FkI(), !gigabyteGpuDevice.Port.BeginBurst(7L), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		callCount = world.Backend.CallCount;
		gigabyteGpuDevice.Apply(OutFrame(8L, false, Blue, Blue, Blue, Blue));
		t.Eq(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fki(), callCount, world.Backend.CallCount);
		World world2 = NewWorld(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aPx());
		world2.Reply(117, 1, 1, 1, 0);
		world2.Hold.SetPolicy(RgbPolicy.HoldGame);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FkJ(), world2.Discover(out hit) != null && world2.Backend.CallCount > 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		World world3 = NewWorld(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FiX());
		world3.Reply(117, 1, 1, 1, 16);
		GigabyteGpuDevice gigabyteGpuDevice2 = world3.Discover(out hit);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fkj(), gigabyteGpuDevice2 != null && gigabyteGpuDevice2.Caps.StreamMaxFps == 0 && gigabyteGpuDevice2.Zones.Count == 5 && (gigabyteGpuDevice2.Layout?.NoDirect ?? false), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		if (gigabyteGpuDevice2 != null)
		{
			int callCount2 = world3.Backend.CallCount;
			gigabyteGpuDevice2.Apply(OutFrame(1L, true, Red, Red, Red, Red, Red));
			List<byte[]> list = world3.WritesFrom(callCount2);
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FkK(), list.Count == 6 && list.All((byte[] x) => x[0] == 18 && x[2] == 1), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		}
		World b = NewWorld(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aPx());
		b.Reply(117, 1, 1, 1, 0);
		GpuAllowRow row = b.Row(117);
		GpuIdentityChannel gpuIdentityChannel = b.G.ForCandidate(row);
		GpuOp first = GpuOp.RawWrite(GigabyteGpuFrames.BlackwellQuery());
		GpuOp second = GpuOp.RawRead(4);
		gpuIdentityChannel.ExecutePair(in first, in second, new byte[4]);
		GpuI2cTarget tgt = b.G.Bind(gpuIdentityChannel, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fkk(), GigabyteGpuFamily.CapsFor(row));
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FkL(), ThrowsInvalid(delegate
		{
			b.Family.Bind(tgt, row, null, b.Ctx);
		}) && ThrowsInvalid(delegate
		{
			b.Family.Bind(tgt, row, new object(), b.Ctx);
		}), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		World world4 = new World(_backends, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ezG(), GpuBusType.Nv, 1);
		world4.Reply(113, 171, 16, 82, 7);
		GpuIdentityChannel ch = world4.G.ForCandidate(world4.Row(113));
		world4.Family.Identify(ch, world4.Row(113), world4.Ctx, out object ofacts);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fkl(), ofacts != null && ThrowsInvalid(delegate
		{
			b.Family.Bind(tgt, row, ofacts, b.Ctx);
		}), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FkM(), !b.Family.Identify(b.G.ForCandidate(row), world4.Row(113), b.Ctx, out object _) && b.Backend.CallCount == 2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
	}

	private void Layouts(RgbTest t)
	{
		World world = NewWorld(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fkm());
		world.Reply(117, 1, 1, 1, 0);
		GpuAllowRow hit;
		GigabyteGpuDevice gigabyteGpuDevice = world.Discover(out hit);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FkN(), gigabyteGpuDevice?.Layout?.Id == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qW() && gigabyteGpuDevice.Zones.Count == 1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		if (gigabyteGpuDevice != null)
		{
			int callCount = world.Backend.CallCount;
			gigabyteGpuDevice.Apply(OutFrame(1L, false, Red));
			Frames(t, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fkn(), world.WritesFrom(callCount), Pad(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FkO(), 64));
			callCount = world.Backend.CallCount;
			gigabyteGpuDevice.Apply(OutHw(2L, new RgbHwIntent(HwMode.Rainbow, Red, 40, 100)));
			Frames(t, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fko(), world.WritesFrom(callCount), Pad(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FkP(), 64));
		}
		World world2 = NewWorld(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fir());
		world2.Reply(117, 1, 1, 1, 0);
		GigabyteGpuDevice gigabyteGpuDevice2 = world2.Discover(out hit);
		if (gigabyteGpuDevice2 != null)
		{
			int callCount2 = world2.Backend.CallCount;
			gigabyteGpuDevice2.Apply(OutFrame(1L, false, Red, Green, Blue, White));
			Frames(t, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fkp(), world2.WritesFrom(callCount2), Pad(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FkQ(), 64), Pad(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fkq(), 64), Pad(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FkR(), 64), Pad(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fkr(), 64));
		}
		else
		{
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FkS(), ok: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		}
		World world3 = NewWorld(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fks());
		world3.Reply(117, 1, 1, 1, 0);
		GigabyteGpuDevice gigabyteGpuDevice3 = world3.Discover(out hit);
		if (gigabyteGpuDevice3 != null)
		{
			int callCount3 = world3.Backend.CallCount;
			gigabyteGpuDevice3.Apply(OutFrame(1L, false, Red, Blue));
			Frames(t, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FkT(), world3.WritesFrom(callCount3), Pad(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FkO(), 64), Pad(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fkt(), 64), Pad(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FkU(), 64));
		}
		else
		{
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fku(), ok: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		}
		World world4 = NewWorld(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aPx());
		world4.Reply(117, 1, 1, 1, 0);
		GigabyteGpuDevice gigabyteGpuDevice4 = world4.Discover(out hit);
		if (gigabyteGpuDevice4 != null)
		{
			int callCount4 = world4.Backend.CallCount;
			gigabyteGpuDevice4.Apply(OutHw(1L, Same(4, new RgbHwIntent(HwMode.Rainbow, Red, 40, 100))));
			Frames(t, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FkV(), world4.WritesFrom(callCount4), Six(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fkv(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dwG()));
			callCount4 = world4.Backend.CallCount;
			gigabyteGpuDevice4.Apply(OutFrame(2L, false, Red, Red));
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FkW(), world4.Backend.CallCount == callCount4 && RgbSelftestRunner.Capture.Count(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fkw()) == 1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			gigabyteGpuDevice4.Apply(OutHw(3L, new RgbHwIntent(HwMode.Static, Red, 0, 100)));
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FkX(), world4.Backend.CallCount == callCount4 && RgbSelftestRunner.Capture.Count(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fkx()) == 1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		}
		string row = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FkY();
		BlackwellLayout blackwellLayout = GigabyteGpuFrames.LayoutFor(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qX());
		int num;
		if ((object)blackwellLayout != null && blackwellLayout.HwZones.SequenceEqual(new int[6] { 0, 1, 2, 3, 4, 5 }) && blackwellLayout.HwToUi.SequenceEqual(new int[6] { 0, 1, 2, 3, 3, 3 }))
		{
			BlackwellLayout blackwellLayout2 = GigabyteGpuFrames.LayoutFor(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ra());
			if ((object)blackwellLayout2 != null && blackwellLayout2.HwZones.SequenceEqual(new int[4] { 1, 2, 3, 4 }) && !blackwellLayout2.HasDazzle)
			{
				BlackwellLayout blackwellLayout3 = GigabyteGpuFrames.LayoutFor(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.RD());
				if ((object)blackwellLayout3 != null && blackwellLayout3.HasClaws && blackwellLayout3.ExtraOffset == 11 && blackwellLayout3.HwToUi[5] == 4)
				{
					BlackwellLayout blackwellLayout4 = GigabyteGpuFrames.LayoutFor(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.RE());
					if ((object)blackwellLayout4 != null && blackwellLayout4.NoDirect && blackwellLayout4.ExtraOffset == 11 && !blackwellLayout4.HasClaws)
					{
						BlackwellLayout blackwellLayout5 = GigabyteGpuFrames.LayoutFor(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qW());
						if ((object)blackwellLayout5 != null && !blackwellLayout5.HasWave && !blackwellLayout5.HasDazzle)
						{
							BlackwellLayout blackwellLayout6 = GigabyteGpuFrames.LayoutFor(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qZ());
							if ((object)blackwellLayout6 != null && blackwellLayout6.HwToUi.SequenceEqual(new int[3] { 0, 1, 1 }))
							{
								num = ((GigabyteGpuFrames.AllBlackwellLayouts.Count((BlackwellLayout l) => l.NoDirect) == 1) ? 1 : 0);
								goto IL_05df;
							}
						}
					}
				}
			}
		}
		num = 0;
		goto IL_05df;
		IL_05df:
		t.Check(row, (byte)num != 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
	}

	private void FramesAndMaps(RgbTest t)
	{
		byte[] array = GigabyteGpuFrames.BlackwellFrame(18, 8, 3, 10, Blue, 2, new Rgb8[3] { Red, Green, Blue });
		t.Hex(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fky(), Pad(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FkZ(), 64), array);
		byte[] array2 = GigabyteGpuFrames.BlackwellFrame(18, 10, 3, 10, Blue, 0, new Rgb8[1] { Green }, 11);
		t.Hex(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fkz(), Pad(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FLA(), 64), array2);
		byte[] array3 = GigabyteGpuFrames.BlackwellFrame(18, 12, 3, 10, Red, 1);
		t.Hex(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FLa(), Pad(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FLB(), 64), array3);
		t.Throws<ArgumentException>(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FLb(), delegate
		{
			GigabyteGpuFrames.BlackwellFrame(18, 8, 3, 10, Red, 0, Enumerable.Repeat(Red, 9).ToArray());
		});
		t.Throws<ArgumentException>(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FLC(), delegate
		{
			GigabyteGpuFrames.BlackwellFrame(18, 8, 3, 10, Red, 0, Array.Empty<Rgb8>());
		});
		t.Throws<ArgumentException>(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FLc(), delegate
		{
			GigabyteGpuFrames.BlackwellFrame(18, 1, 0, 10, Red, 0, new Rgb8[1] { Blue });
		});
		t.Throws<ArgumentOutOfRangeException>(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FLD(), delegate
		{
			GigabyteGpuFrames.FusionQuery(6);
		});
		t.Throws<ArgumentException>(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FLd(), delegate
		{
			GigabyteGpuFrames.Fusion2Sequence(1, 0, 99, 0, new Rgb8[1] { Red }, withColour: true);
		});
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FLE(), GigabyteGpuFrames.FusionReplyOk(new byte[4] { 171, 20, 0, 0 }) && !GigabyteGpuFrames.FusionReplyOk(new byte[4] { 171, 171, 171, 171 }) && !GigabyteGpuFrames.FusionReplyOk(new byte[4] { 171, 19, 0, 0 }) && !GigabyteGpuFrames.FusionReplyOk(new byte[4] { 172, 16, 0, 0 }) && !GigabyteGpuFrames.FusionReplyOk(new byte[3] { 171, 16, 0 }), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FLe(), GigabyteGpuFrames.BlackwellReplyOk(new byte[4] { 1, 2, 1, 255 }) && GigabyteGpuFrames.BlackwellReplyOk(new byte[4] { 1, 1, 1, 16 }) && !GigabyteGpuFrames.BlackwellReplyOk(new byte[4] { 1, 3, 1, 0 }) && !GigabyteGpuFrames.BlackwellReplyOk(new byte[4] { 0, 1, 1, 0 }) && !GigabyteGpuFrames.BlackwellReplyOk(new byte[3] { 1, 1, 1 }), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FLF(), GigabyteGpuFrames.BlackwellBright(0) == 1 && GigabyteGpuFrames.BlackwellBright(4) == 1 && GigabyteGpuFrames.BlackwellBright(50) == 5 && GigabyteGpuFrames.BlackwellBright(55) == 6 && GigabyteGpuFrames.BlackwellBright(100) == 10 && GigabyteGpuFrames.BlackwellBright(250) == 10, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FLf(), GigabyteGpuFrames.BlackwellSpeed(0) == 1 && GigabyteGpuFrames.BlackwellSpeed(40) == 3 && GigabyteGpuFrames.BlackwellSpeed(50) == 4 && GigabyteGpuFrames.BlackwellSpeed(100) == 6 && GigabyteGpuFrames.BlackwellSpeed(-5) == 1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FLG(), GigabyteGpuFrames.FusionBright(0) == 0 && GigabyteGpuFrames.FusionBright(50) == 50 && GigabyteGpuFrames.FusionBright(100) == 99, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FLg(), GigabyteGpuFrames.Fusion1Speed(100) == 9 && GigabyteGpuFrames.Fusion1Speed(50) == 5 && GigabyteGpuFrames.Fusion2Speed(40) == 2 && GigabyteGpuFrames.Fusion2Speed(100) == 5, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
	}

	private void AllowlistFacts(RgbTest t)
	{
		GigabyteGpuFamily fam = new GigabyteGpuFamily();
		List<GpuAllowRow> list = GpuAllowlist.Rows.Where((GpuAllowRow r) => r.Family == RgbFamily.GigabyteGpu).ToList();
		GpuQuad.TryParse(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aPx(), out var q);
		IReadOnlyList<GpuAllowRow> readOnlyList = GpuAllowlist.For(q, GpuBusType.Nv);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FLH(), readOnlyList.Count == 1 && readOnlyList[0].Addr7 == 117 && readOnlyList[0].Variant == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ED() && readOnlyList[0].Layout == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qX() && readOnlyList[0].WriteLen == 64 && fam.Handles(readOnlyList[0]), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FLh(), list.Count > 100 && list.All(fam.Handles), string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG(), (from r in list
			where !fam.Handles(r)
			select r.Quad.ToString() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BZn() + r.Addr7.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dt())).Take(5)));
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FBc(), !list.Any((GpuAllowRow r) => r.Layout == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FLj()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FBe(), !list.Any((GpuAllowRow r) => r.Variant == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FLK()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FLI(), !list.Any((GpuAllowRow r) => (r.Addr7 >= 80 && r.Addr7 <= 87) || r.Addr7 == 8), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		GpuQuad.TryParse(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ezJ(), out var q2);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FLi(), !GpuAllowlist.IsEnabled(q2, GpuBusType.Nv, 50) && GpuAllowlist.IsEnabled(q2, GpuBusType.Nv, 98), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		GpuQuad.TryParse(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FLJ(), out var q3);
		GpuAllowRow row = new GpuAllowRow(q3, GpuBusType.Nv, 101, RgbFamily.GigabyteGpu, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ec(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FLj(), 8, 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ua());
		GpuAllowRow row2 = new GpuAllowRow(q3, GpuBusType.Nv, 101, RgbFamily.GigabyteGpu, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FLK(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), 32, 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ua());
		GpuAllowRow row3 = new GpuAllowRow(q3, GpuBusType.Nv, 71, RgbFamily.GigabyteGpu, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EC(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qQ(), 6, 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ua());
		GpuAllowRow row4 = new GpuAllowRow(q3, GpuBusType.Nv, 117, RgbFamily.GigabyteGpu, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ED(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FLk(), 64, 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ua());
		GpuAllowRow row5 = new GpuAllowRow(q3, GpuBusType.Nv, 103, RgbFamily.AsusEneGpu, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ea(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), 0, 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ua());
		GpuAllowRow row6 = new GpuAllowRow(q3, GpuBusType.Nv, 113, RgbFamily.GigabyteGpu, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ec(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qq(), 8, 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ua());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FLL(), !fam.Handles(row) && !fam.Handles(row2) && !fam.Handles(row3) && !fam.Handles(row4) && !fam.Handles(row5), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FLl(), fam.Handles(row6), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FLM(), GigabyteGpuFamily.CapsFor(row).ReadOnly && GigabyteGpuFamily.CapsFor(row).HwModes == RgbHwModes.None, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FLm(), RgbFamilyRegistry.Gpu.Count((IGpuFamily f) => f is GigabyteGpuFamily) == 1 && RgbFamilyRegistry.Gpu.First((IGpuFamily f) => f is GigabyteGpuFamily).Family == RgbFamily.GigabyteGpu, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
	}

	private void Elite4060Ti(RgbTest t)
	{
		World world = NewWorld(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dZ());
		world.Reply(113, 171, 16, 82, 7);
		GpuAllowRow hit;
		GigabyteGpuDevice gigabyteGpuDevice = world.Discover(out hit);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FLN(), gigabyteGpuDevice != null && (object)hit != null && hit.Addr7 == 113 && hit.WriteLen == 8 && hit.Layout == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dz() && gigabyteGpuDevice.Variant == GigabyteGpuVariant.Fusion2Elite && world.Backend.CallCount == 2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		if (gigabyteGpuDevice == null || (object)hit == null || world.Target == null)
		{
			return;
		}
		Frames(t, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FLn(), world.WritesFrom(0), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eVi());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FLO(), gigabyteGpuDevice.Zones.Count == 4 && gigabyteGpuDevice.Zones.All((RgbZone z) => z.LedCount == 1) && gigabyteGpuDevice.Caps.HwModes == RgbHwModes.Static && !gigabyteGpuDevice.Caps.HwSpeed && gigabyteGpuDevice.Caps.HwBrightness && gigabyteGpuDevice.Caps.StreamMaxFps == 2 && !gigabyteGpuDevice.Caps.StreamKeepAlive, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		string[] array = new string[9]
		{
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FLo(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FLP(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FLp(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FLQ(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FLq(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FLR(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FLr(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FLS(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FLs()
		};
		int callCount = world.Backend.CallCount;
		gigabyteGpuDevice.Apply(OutFrame(1L, false, Red, Green, Blue, Orange));
		IEnumerable<string> first = Enumerable.Range(0, 8).Select(delegate(int z)
		{
			string text4 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gGx();
			int num = z;
			return text4 + num.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dt()) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gGY();
		});
		Frames(t, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FLT(), world.WritesFrom(callCount), first.Concat(array).ToArray());
		EliteInitFailureBoundaries(t, first.Concat(array).ToArray());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FLt(), world.Backend.Calls.All(((GpuBusKey Key, byte Addr, GpuOpKind Kind, byte Reg, byte[] Data, int ReadLen) x) => x.Addr == 113) && world.WritesFrom(callCount).All((byte[] x) => x.Length == 8), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		callCount = world.Backend.CallCount;
		gigabyteGpuDevice.Apply(OutFrame(2L, false, Red, Green, Blue, Orange));
		t.Eq(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FLU(), callCount, world.Backend.CallCount);
		gigabyteGpuDevice.Apply(OutFrame(3L, true, Blue, Green, Red, Orange));
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FLu(), world.WritesFrom(callCount).Count == 9 && world.WritesFrom(callCount)[1].SequenceEqual(new byte[8] { 176, 1, 0, 0, 255, 0, 255, 0 }), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		callCount = world.Backend.CallCount;
		gigabyteGpuDevice.Apply(OutHw(4L, Same(4, new RgbHwIntent(HwMode.Static, Orange, 100, 50))));
		List<byte[]> list = world.WritesFrom(callCount);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FLV(), list.Count == 9 && list[0].SequenceEqual(new byte[8] { 136, 1, 6, 99, 8, 0, 0, 0 }) && list[1].SequenceEqual(new byte[8] { 176, 1, 128, 64, 0, 128, 64, 0 }), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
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
		t.Eq(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FLv(), callCount, world.Backend.CallCount);
		gigabyteGpuDevice.Apply(OutOff(7L));
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FLW(), world.WritesFrom(callCount).Count == 9 && world.WritesFrom(callCount).Skip(1).All((byte[] f) => f.Skip(2).All((byte b2) => b2 == 0)), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		callCount = world.Backend.CallCount;
		gigabyteGpuDevice.Reinit(RgbReinitReason.Resume);
		t.Eq(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FLw(), callCount, world.Backend.CallCount);
		gigabyteGpuDevice.Apply(OutFrame(8L, false, Red, Green, Blue, Orange));
		Frames(t, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FLX(), world.WritesFrom(callCount), first.Concat(array).ToArray());
		byte[] array3 = new byte[4] { 16, 17, 18, 20 };
		GpuAllowRow hit2;
		for (int j = 0; j < array3.Length; j++)
		{
			byte b3 = array3[j];
			World world2 = NewWorld(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dZ());
			world2.Reply(113, 171, b3, 0, 0);
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FLx() + b3.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dt()), world2.Discover(out hit2) != null && world2.Backend.CallCount == 2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		}
		(string, byte[])[] array4 = new(string, byte[])[5]
		{
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FLY(), new byte[4] { 171, 19, 82, 7 }),
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FLy(), new byte[4] { 171, 21, 0, 0 }),
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FLZ(), new byte[4] { 172, 16, 0, 0 }),
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FLz(), new byte[4]),
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FlA(), new byte[4] { 171, 171, 171, 171 })
		};
		for (int k = 0; k < array4.Length; k++)
		{
			(string, byte[]) tuple = array4[k];
			string item = tuple.Item1;
			byte[] item2 = tuple.Item2;
			World world3 = NewWorld(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dZ());
			world3.Reply(113, item2);
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fla() + item, world3.Discover(out hit2) == null && world3.Backend.CallCount == 2 && world3.WritesFrom(0).Single()[0] == 171, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		}
		World world4 = NewWorld(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dZ());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FlB(), world4.Discover(out hit2) == null && world4.Backend.CallCount == 1 && world4.Backend.Calls[0].Addr == 113, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		string[] array5 = new string[3]
		{
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Flb(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FlC(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Flc()
		};
		foreach (string text in array5)
		{
			World world5 = NewWorld(text);
			world5.Reply(113, 171, 16, 0, 0);
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FlD() + text, world5.Discover(out hit2) == null && world5.Backend.CallCount == 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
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
				Layout = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qq()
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
		GpuOp op;
		foreach (GpuAllowRow gpuAllowRow in array6)
		{
			string row = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fld() + gpuAllowRow.Addr7 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL() + gpuAllowRow.WriteLen + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL() + gpuAllowRow.Layout + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL() + gpuAllowRow.Bus.ToString() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL() + gpuAllowRow.Quad;
			int ok;
			if (!world.Family.Handles(gpuAllowRow))
			{
				op = GpuOp.RawWrite(GigabyteGpuFrames.FusionQuery(8));
				ok = ((!gpuFamilyShapes.AllowsShape(in op, gpuAllowRow)) ? 1 : 0);
			}
			else
			{
				ok = 0;
			}
			t.Check(row, (byte)ok != 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		}
		World world6 = NewWorld(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dZ());
		world6.Reply(113, 171, 16, 0, 0);
		GpuIdentityChannel gpuIdentityChannel = world6.G.ForCandidate(world6.Row(113));
		string row2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FlE();
		op = GpuOp.RawWrite(GigabyteGpuFrames.EliteSequence(new Rgb8[4] { Red, Green, Blue, Orange })[1]);
		t.Check(row2, gpuIdentityChannel.Execute(in op) == TxResult.NotPermitted && world6.Backend.CallCount == 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Throws<ArgumentException>(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fle(), delegate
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
			string row3 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FlF() + GigabyteGpuDevice.Hex(array8);
			GpuI2cTarget? target = world.Target;
			op = GpuOp.RawWrite(array8);
			t.Check(row3, target.Execute(in op) == TxResult.ShapeRefused && world.Backend.CallCount == callCount, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		}
		string row4 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Flf();
		GpuI2cTarget? target2 = world.Target;
		op = GpuOp.RawWrite(new byte[8] { 176, 1, 0, 0, 0, 0, 0, 0 });
		t.Check(row4, target2.Execute(in op) == TxResult.Ok && world.Backend.CallCount == callCount + 1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		world.Clock.Advance(1000L);
		world.Hold.SetPolicy(RgbPolicy.HoldGame);
		callCount = world.Backend.CallCount;
		gigabyteGpuDevice.Apply(OutFrame(9L, false, Blue, Blue, Blue, Blue));
		t.Eq(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FlG(), callCount, world.Backend.CallCount);
		bool flag = gigabyteGpuDevice.Port.BeginBurst(9L);
		gigabyteGpuDevice.Apply(OutFrame(9L, false, Blue, Blue, Blue, Blue));
		gigabyteGpuDevice.Port.EndBurst();
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Flg(), flag && world.Backend.CallCount == callCount + 9, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		world.Hold.SetPolicy(RgbPolicy.Animate);
		world.Clock.Advance(1000L);
		world.Backend.StatusNext[(world.Info.Key, 113)] = new Queue<int>(new int[3] { 0, 0, -5 });
		callCount = world.Backend.CallCount;
		gigabyteGpuDevice.Apply(OutFrame(10L, false, Red, Green, Blue, Orange));
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FlH(), world.Backend.CallCount == callCount + 3 && gigabyteGpuDevice.Port.Health == DeviceHealthState.Active, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		world.Clock.Advance(1000L);
		callCount = world.Backend.CallCount;
		gigabyteGpuDevice.Apply(OutFrame(11L, false, Red, Green, Blue, Orange));
		Frames(t, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Flh(), world.WritesFrom(callCount), array);
		array5 = new string[2]
		{
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FlI(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fli()
		};
		foreach (string text2 in array5)
		{
			World world7 = NewWorld(text2);
			world7.Reply(113, 171, 16, 0, 0);
			GpuAllowRow hit3;
			GigabyteGpuDevice gigabyteGpuDevice2 = world7.Discover(out hit3);
			callCount = world7.Backend.CallCount;
			gigabyteGpuDevice2.Apply(OutFrame(1L, false, Red));
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FlJ() + text2, gigabyteGpuDevice2.Variant == GigabyteGpuVariant.Fusion1 && hit3.WriteLen == 4 && world7.WritesFrom(callCount).Count == 2 && world7.WritesFrom(callCount).All((byte[] f) => f.Length == 4), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		}
		array5 = new string[4]
		{
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Hu(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ht(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.HU(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.HV()
		};
		foreach (string text3 in array5)
		{
			World world8 = NewWorld(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dZ());
			world8.Reply(113, 171, 17, 0, 0);
			GigabyteGpuDevice gigabyteGpuDevice3 = world8.Discover(out hit2);
			RgbSceneValidator.TryParse(new RgbSceneDto
			{
				Smooth = true,
				Looks = new Dictionary<string, RgbLookDto> { [_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.KE()] = new RgbLookDto
				{
					Fx = text3,
					Color = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fit(),
					Bright = 50,
					Speed = 50
				} }
			}, world8.Clock.UtcNow, out var scene, out var _);
			RgbDevicePlan rgbDevicePlan = RgbResolver.Resolve(scene, gigabyteGpuDevice3, RgbPolicy.Animate, premiumAllowed: false);
			RgbLedPoint[] array9 = RgbLedMap.Map(gigabyteGpuDevice3);
			Rgb8[] scratch = new Rgb8[array9.Length];
			RgbAudioFeed.Current = new RgbAudio(1.0, 1.0, 1.0, 1.0, 1.0);
			RgbOutput rgbOutput = RgbRenderer.Compose(rgbDevicePlan, scene, array9, 1.5, premiumAllowed: false, scratch, null, 1L);
			callCount = world8.Backend.CallCount;
			gigabyteGpuDevice3.Apply(rgbOutput);
			List<byte[]> list2 = world8.WritesFrom(callCount);
			List<byte[]> second = GigabyteGpuFrames.EliteInit().Concat(GigabyteGpuFrames.EliteSequence(rgbOutput.Frame)).ToList();
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Flj() + text3, rgbDevicePlan.Streaming && rgbDevicePlan.Fps == 2 && rgbOutput.Frame.Length == 4 && list2.Count == 17 && list2.Zip(second).All(((byte[] First, byte[] Second) p) => p.First.SequenceEqual(p.Second)), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			RgbDevicePlan rgbDevicePlan2 = RgbResolver.Resolve(scene, gigabyteGpuDevice3, RgbPolicy.HoldGame, premiumAllowed: false);
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FlK() + text3, !rgbDevicePlan2.Streaming && !rgbDevicePlan2.RefreshUnchanged, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			RgbAudioFeed.Current = RgbAudio.Silent;
		}
	}

	private void EliteInitFailureBoundaries(RgbTest t, string[] fullInitAndUpdate)
	{
		RgbOutput rgbOutput = OutFrame(1L, false, Red, Green, Blue, Orange);
		World world = NewWorld(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dZ());
		world.Reply(113, 171, 16, 0, 0);
		GpuAllowRow hit;
		GigabyteGpuDevice gigabyteGpuDevice = world.Discover(out hit);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Flk(), gigabyteGpuDevice.Port.Health == DeviceHealthState.Identified, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		world.Backend.StatusNext[(world.Info.Key, 113)] = new Queue<int>(new int[1] { -5 });
		int callCount = world.Backend.CallCount;
		gigabyteGpuDevice.Apply(rgbOutput);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FlL(), gigabyteGpuDevice.Port.Health == DeviceHealthState.Disabled && world.Backend.CallCount == callCount + 1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		Frames(t, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fll(), world.WritesFrom(callCount), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FLo());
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
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FlM(), gigabyteGpuDevice.Port.Health == DeviceHealthState.Disabled && world.Backend.CallCount == callCount, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		World world2 = NewWorld(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dZ());
		world2.Reply(113, 171, 17, 0, 0);
		GigabyteGpuDevice gigabyteGpuDevice2 = world2.Discover(out hit);
		world2.Backend.StatusNext[(world2.Info.Key, 113)] = new Queue<int>(new int[2] { 0, -5 });
		callCount = world2.Backend.CallCount;
		gigabyteGpuDevice2.Apply(rgbOutput);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Flm(), gigabyteGpuDevice2.Port.Health == DeviceHealthState.Active && world2.Backend.CallCount == callCount + 2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		Frames(t, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FlN(), world2.WritesFrom(callCount), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FLo(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fln());
		IRgbFrameDropSource target = world2.Target;
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FlO(), target.TakeFrameDrop(out var retryAtMs) && retryAtMs == world2.Clock.NowMs + 200 && !target.TakeFrameDrop(out var _), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		callCount = world2.Backend.CallCount;
		gigabyteGpuDevice2.Apply(rgbOutput);
		world2.Clock.Advance(199L);
		gigabyteGpuDevice2.Apply(rgbOutput);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Flo(), world2.Backend.CallCount == callCount && gigabyteGpuDevice2.Port.Health == DeviceHealthState.Active, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		world2.Clock.Advance(1L);
		world2.Hold.SetPolicy(RgbPolicy.HoldGame);
		gigabyteGpuDevice2.Apply(rgbOutput);
		t.Eq(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FlP(), callCount, world2.Backend.CallCount);
		bool flag = gigabyteGpuDevice2.Port.BeginBurst(rgbOutput.Revision);
		gigabyteGpuDevice2.Apply(rgbOutput);
		gigabyteGpuDevice2.Port.EndBurst();
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Flp(), flag && gigabyteGpuDevice2.Port.Health == DeviceHealthState.Active, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		Frames(t, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FlQ(), world2.WritesFrom(callCount), fullInitAndUpdate);
		world2.Hold.SetPolicy(RgbPolicy.Animate);
		callCount = world2.Backend.CallCount;
		gigabyteGpuDevice2.Apply(rgbOutput);
		t.Eq(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Flq(), callCount, world2.Backend.CallCount);
		gigabyteGpuDevice2.Apply(OutFrame(2L, false, Blue, Green, Red, Orange));
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FlR(), world2.WritesFrom(callCount).Count == 9 && world2.WritesFrom(callCount)[0].SequenceEqual(new byte[8] { 136, 1, 6, 99, 8, 0, 0, 0 }), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
	}

	private void NoSaveEver(RgbTest t)
	{
		List<byte[]> list = (from c in _backends.SelectMany((SimGpuI2cBackend b) => b.Calls)
			where c.Kind == GpuOpKind.RawWrite
			select c.Data).ToList();
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Flr(), list.All((byte[] d) => d.Length == 0 || (d[0] != 170 && (d.Length != 64 || d[0] != 19 || d[1] != 1))), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FlS(), list.Count > 100, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fls() + list.Count);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FlT(), _backends.All((SimGpuI2cBackend b) => b.Calls.All(((GpuBusKey Key, byte Addr, GpuOpKind Kind, byte Reg, byte[] Data, int ReadLen) c) => !GpuDenylist.Denies(c.Addr))), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
	}
}
