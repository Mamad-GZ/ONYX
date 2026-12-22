using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Win32;
using ONYX.App.Models;
using ONYX.App.Services;
using ONYX.App.Services.Lighting;
using ONYX.Rgb;
using ONYX.Rgb.Drivers;
using ONYX.Rgb.Testing;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Testing;

public sealed class RgbAppSuite : IRgbSelftestSuite
{
	private sealed class FakeLink : IRgbHelperLink
	{
		public readonly List<string> Calls = new List<string>();

		public readonly List<RgbLeaseDto?> Leases = new List<RgbLeaseDto>();

		public readonly List<RgbSceneDto> Applies = new List<RgbSceneDto>();

		public readonly List<int> Closes = new List<int>();

		public Func<string, NetworkHelperClient.RgbReply>? Reply;

		public Func<string, Task<NetworkHelperClient.RgbReply>>? AsyncReply;

		public static NetworkHelperClient.RgbReply Ok(bool scanned = true, bool configured = true, List<string>? sources = null)
		{
			return new NetworkHelperClient.RgbReply(Reached: true, Ok: true, OldHelper: false, null, new RgbStatusDto
			{
				Scanned = scanned,
				Configured = configured,
				Policy = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ky(),
				ConflictSources = sources
			}, null);
		}

		private Task<NetworkHelperClient.RgbReply> R(string op)
		{
			return AsyncReply?.Invoke(op) ?? Task.FromResult(Reply?.Invoke(op) ?? Ok());
		}

		public Task<NetworkHelperClient.RgbReply> StatusAsync(RgbLeaseDto? lease)
		{
			Calls.Add(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.iy());
			Leases.Add(lease);
			return R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.iy());
		}

		public Task<NetworkHelperClient.RgbReply> ApplyAsync(RgbSceneDto scene)
		{
			Calls.Add(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.azU());
			Applies.Add(scene);
			return R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.azU());
		}

		public Task<NetworkHelperClient.RgbReply> RescanAsync()
		{
			Calls.Add(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.pB());
			return R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.pB());
		}

		public Task<NetworkHelperClient.RgbReply> RecoverAsync()
		{
			Calls.Add(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DOY());
			return R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DOY());
		}

		public Task<NetworkHelperClient.RgbReply> UsbRecoverAsync()
		{
			Calls.Add(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fHx());
			return R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fHx());
		}

		public Task<NetworkHelperClient.RgbReply> RamConsentAsync(bool on)
		{
			Calls.Add(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gfr() + (on ? 1 : 0));
			return R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JI());
		}

		public Task<NetworkHelperClient.RgbReply> ConflictCloseAsync(int closeId)
		{
			Calls.Add(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fbh() + closeId);
			Closes.Add(closeId);
			return R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eal());
		}

		public Task<NetworkHelperClient.RgbReply> LifecycleAsync(int value, RgbLeaseDto? lease, TimeSpan? budget = null)
		{
			Calls.Add(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ghX() + value);
			Leases.Add(lease);
			return R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ghX() + value);
		}

		public Task<NetworkHelperClient.RgbReply> ConflictBlockAsync(bool on)
		{
			Calls.Add(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ghx() + (on ? 1 : 0));
			return R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DEA());
		}
	}

	private sealed class NoWindows : IRgbWindowCloser
	{
		public int RequestClose(IReadOnlyList<string> imageNames)
		{
			return 0;
		}

		public bool AnyAlive(IReadOnlyList<string> imageNames)
		{
			return false;
		}
	}

	private sealed class World
	{
		public readonly FakeClock Clock = new FakeClock(1000000L);

		public readonly FakeLink Link = new FakeLink();

		public readonly AgentSettings Settings = new AgentSettings();

		public int Saves;


		public bool Busy;

		public readonly RgbCoordinator Hub;

		public World(RgbAmdHost? amd = null)
		{
			Hub = new RgbCoordinator(new RgbCoordinator.Options
			{
				Settings = () => Settings,
				Save = delegate
				{
					Saves++;
				},
				Link = Link,
				GpuBusy = () => Busy,
				Amd = amd,
				WindowCloser = () => new NoWindows(),
				Clock = Clock,
				Manual = true
			});
		}
	}

	private sealed class FanSim
	{
		public bool LoopActive;

		public bool InFlight;

		public long EndMs = -4611686018427387904L;

		private long _loopStartMs;

		private long _periodMs;

		private long _cmdMs;

		public void Loop(long startMs, long periodMs, long cmdMs)
		{
			LoopActive = true;
			_loopStartMs = startMs;
			_periodMs = periodMs;
			_cmdMs = cmdMs;
		}

		public void Begin()
		{
			LoopActive = true;
			InFlight = true;
		}

		public void End(long now)
		{
			InFlight = false;
			EndMs = now;
		}

		public bool Active(long now)
		{
			bool flag = InFlight;
			long num = EndMs;
			if (_periodMs > 0 && now >= _loopStartMs)
			{
				long num2 = (now - _loopStartMs) % _periodMs;
				if (num2 < _cmdMs)
				{
					flag = true;
				}
				long num3 = ((num2 >= _cmdMs) ? (now - num2 + _cmdMs) : (now - num2 - _periodMs + _cmdMs));
				if (num3 > _loopStartMs)
				{
					num = Math.Max(num, num3);
				}
			}
			return GpuFanCurveService.FanCommandWithin(flag ? 1 : 0, num, now, 500);
		}
	}

	private sealed class FanWatch : IGpuI2cBackend, IDisposable
	{
		private readonly SimGpuI2cBackend _sim;

		private readonly Func<bool> _fanActive;

		public int DuringFan;

		public GpuBusType Type => _sim.Type;

		public FanWatch(SimGpuI2cBackend sim, Func<bool> fanActive)
		{
			_sim = sim;
			_fanActive = fanActive;
		}

		public IReadOnlyList<GpuBusInfo> Enumerate()
		{
			return _sim.Enumerate();
		}

		public int Execute(GpuBusKey key, byte addr7, in GpuOp op, Span<byte> readInto)
		{
			if (_fanActive())
			{
				DuringFan++;
			}
			return _sim.Execute(key, addr7, in op, readInto);
		}

		public void Dispose()
		{
			_sim.Dispose();
		}

		int IGpuI2cBackend.Execute(GpuBusKey key, byte addr7, in GpuOp op, Span<byte> readInto)
		{
			return Execute(key, addr7, in op, readInto);
		}
	}

	private sealed class AmdWorld
	{
		public readonly FakeClock Clock = new FakeClock(1000000L);

		public readonly RgbTrace Trace = new RgbTrace();

		public readonly SimGpuI2cBackend Sim;

		public readonly FanSim Fan = new FanSim();

		public readonly GpuBusKey Key;

		public readonly RgbAmdHost Host;

		public readonly byte[]? SapphireRegisters;

		public bool Busy;

		public bool Eligible = true;

		public int Factory;

		private readonly List<FanWatch> _watches = new List<FanWatch>();

		public int Writes => Sim.Calls.Count(((GpuBusKey Key, byte Addr, GpuOpKind Kind, byte Reg, byte[] Data, int ReadLen) c) => c.Kind == GpuOpKind.RawWrite);

		public byte[] LastWrite => Sim.Calls.LastOrDefault(((GpuBusKey Key, byte Addr, GpuOpKind Kind, byte Reg, byte[] Data, int ReadLen) c) => c.Kind == GpuOpKind.RawWrite).Data ?? Array.Empty<byte>();

		public int CallsDuringFan => _watches.Sum((FanWatch x) => x.DuringFan);

		public AmdWorld(bool sapphire = false, string? msiQuad = null)
		{
			Sim = new SimGpuI2cBackend(Trace, GpuBusType.Amd);
			GpuQuad.TryParse(msiQuad ?? (sapphire ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FsR() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eux()), out var q);
			GpuBusInfo gpuBusInfo = Sim.AddBus(0, 3, q);
			Key = gpuBusInfo.Key;
			if (msiQuad != null)
			{
				MsiGpuFamily.ResetSessionForTest();
				Sim.SetRegisters(gpuBusInfo.Key, 104)[34] = 19;
			}
			Sim.SetRawReply(gpuBusInfo.Key, 117, new byte[4] { 1, 2, 1, 0 });
			if (sapphire)
			{
				SapphireGpuFamily.ResetSessionForTest();
				(SapphireRegisters = Sim.SetRegisters(gpuBusInfo.Key, 40))[16] = 6;
			}
			Host = new RgbAmdHost(new RgbAmdHost.Options
			{
				BackendFactory = delegate
				{
					Factory++;
					FanWatch fanWatch = new FanWatch(Sim, () => Fan.Active(Clock.NowMs));
					_watches.Add(fanWatch);
					return fanWatch;
				},
				Eligible = () => Eligible,
				GpuBusy = () => Busy,
				FanCommandActive = () => Fan.Active(Clock.NowMs),
				Clock = Clock,
				Inline = true
			});
		}

		public void Run(long ms, int stepMs = 50)
		{
			for (long num = 0L; num < ms; num += stepMs)
			{
				Clock.Advance(stepMs);
				Host.Pulse();
			}
		}
	}

	private sealed class FakeWindows : IRgbWindowCloser
	{
		public int Found;

		public int AliveFor;

		public readonly List<string> Asked = new List<string>();

		public bool Flashing;

		public int RequestClose(IReadOnlyList<string> imageNames)
		{
			Asked.AddRange(imageNames);
			return Found;
		}

		public bool AnyAlive(IReadOnlyList<string> imageNames)
		{
			if (AliveFor <= 0)
			{
				return false;
			}
			AliveFor--;
			return true;
		}

		public bool AnyRunningAnySession(IReadOnlyList<string> imageNames)
		{
			if (Flashing)
			{
				return imageNames.Count > 0;
			}
			return false;
		}
	}

	private static readonly DateTime Now = new DateTime(2026, 9, 26, 0, 0, 0, DateTimeKind.Utc);

	private const string FreeRed = "{\"fx\":\"static\",\"color\":\"#ff0000\",\"bright\":80,\"speed\":40}";

	private static readonly RgbAmdDeviceView AmdOwned = new RgbAmdDeviceView(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FKX(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fEB(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.jI(), RgbFamily.GigabyteGpu, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EwR(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lo(), MultiLed: true, null);

	public string Name => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fcC();

	public int Order => 80;

	public RgbHostKind Host => RgbHostKind.App;

	private static long Unix(DateTime d)
	{
		return new DateTimeOffset(d).ToUnixTimeSeconds();
	}

	public void Run(RgbTest t)
	{
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fcc(), RgbCoordinator.Shared == null, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		Gate(t);
		Parse(t);
		Carry(t);
		Merge(t);
		Amd(t);
		AmdMsi(t);
		AmdCycle(t);
		AmdFan(t);
		AmdDiagnostics(t);
		AmdRecovery(t);
		SapphireSource(t);
		Coordinator(t);
		BreakerRecovery(t);
		UsbRecovery(t);
		SystemPower(t);
		Closer(t);
		Music(t);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fcD(), RgbCoordinator.Shared == null, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
	}

	private static RgbAudio Feed(RgbMusicAnalyzer an, double freq, double amp, int ms, Func<int, bool>? gate = null)
	{
		float[] array = new float[480];
		int num = 0;
		for (int i = 0; i < ms / 10; i++)
		{
			bool flag = gate?.Invoke(i * 10) ?? true;
			int num2 = 0;
			while (num2 < array.Length)
			{
				array[num2] = (flag ? ((float)(amp * Math.Sin(Math.PI * 2.0 * freq * (double)num / 48000.0))) : 0f);
				num2++;
				num++;
			}
			an.Push(array, 48000);
		}
		return an.Current;
	}

	private static void Music(RgbTest t)
	{
		RgbAudio rgbAudio = Feed(new RgbMusicAnalyzer(), 60.0, 0.5, 2000);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fcd(), rgbAudio.Bass > 0.6 && rgbAudio.Treble < 0.25 && rgbAudio.Level > 0.6, rgbAudio.ToString());
		RgbAudio rgbAudio2 = Feed(new RgbMusicAnalyzer(), 5000.0, 0.5, 2000);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fcE(), rgbAudio2.Treble > 0.6 && rgbAudio2.Bass < 0.25, rgbAudio2.ToString());
		RgbMusicAnalyzer an = new RgbMusicAnalyzer();
		Feed(an, 60.0, 0.5, 1500);
		RgbAudio rgbAudio3 = Feed(an, 60.0, 0.0, 1500);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fce(), rgbAudio3.Level < 0.05 && rgbAudio3.Bass < 0.05 && rgbAudio3.Beat < 0.05, rgbAudio3.ToString());
		RgbAudio rgbAudio4 = Feed(new RgbMusicAnalyzer(), 60.0, 0.01, 2000);
		RgbAudio rgbAudio5 = Feed(new RgbMusicAnalyzer(), 60.0, 0.0005, 2000);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fcF(), rgbAudio4.Bass > 0.6 && rgbAudio5.Level == 0.0 && rgbAudio5.Bass == 0.0, rgbAudio4.ToString() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ask() + rgbAudio5);
		RgbMusicAnalyzer kick = new RgbMusicAnalyzer();
		int beats = 0;
		double prev = 0.0;
		Feed(kick, 55.0, 0.6, 3000, delegate(int ms)
		{
			double beat2 = kick.Current.Beat;
			if (beat2 > 0.99 && prev <= 0.99)
			{
				beats++;
			}
			prev = beat2;
			return ms % 500 < 120;
		});
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fcf(), beats >= 4 && beats <= 6, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fcG() + beats);
		RgbMusicAnalyzer steady = new RgbMusicAnalyzer();
		int sb = 0;
		double sp = 0.0;
		Feed(steady, 55.0, 0.6, 3000, delegate
		{
			double beat = steady.Current.Beat;
			if (beat > 0.99 && sp <= 0.99)
			{
				sb++;
			}
			sp = beat;
			return true;
		});
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fcg(), sb <= 1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fcG() + sb);
		byte[] array = new byte[44];
		Span<byte> b = array;
		long tickMs = 1000L;
		RgbAudio a = new RgbAudio(0.25, 0.5, 0.75, 1.0, 0.125);
		RgbAudioShm.Write(b, 2u, tickMs, in a);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fcH(), RgbAudioShm.TryParse(array, 1100L, out var a2) && a2 == new RgbAudio(0.25, 0.5, 0.75, 1.0, 0.125), a2.ToString());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fch(), !RgbAudioShm.TryParse(array, 1401L, out var a3) && a3 == RgbAudio.Silent, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		Span<byte> b2 = array;
		long tickMs2 = 1000L;
		RgbAudio a4 = new RgbAudio(1.0, 1.0, 1.0, 1.0, 1.0);
		RgbAudioShm.Write(b2, 3u, tickMs2, in a4);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fcI(), !RgbAudioShm.TryParse(array, 1000L, out a4), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		Span<byte> b3 = array;
		long tickMs3 = 1000L;
		a4 = new RgbAudio(double.NaN, 7.0, -3.0, 0.5, 0.0);
		RgbAudioShm.Write(b3, 4u, tickMs3, in a4);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fci(), RgbAudioShm.TryParse(array, 1000L, out var a5) && a5 == new RgbAudio(0.0, 1.0, 0.0, 0.5, 0.0), a5.ToString());
		array[0] ^= byte.MaxValue;
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fcJ(), !RgbAudioShm.TryParse(array, 1000L, out a4), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		RgbScene s = S(delegate(RgbSceneDto d)
		{
			d.Looks[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.KE()] = new RgbLookDto
			{
				Fx = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.HV(),
				Color = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FbL(),
				Bright = 90,
				Speed = 50
			};
		});
		RgbScene s2 = S(delegate(RgbSceneDto d)
		{
			d.Looks[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.KE()] = new RgbLookDto
			{
				Fx = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.HV(),
				Color = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FbL(),
				Bright = 90,
				Speed = 50
			};
			d.On = false;
		});
		RgbScene s3 = S(delegate(RgbSceneDto d)
		{
			d.Looks[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JI()] = new RgbLookDto
			{
				Fx = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.HV(),
				Color = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FbL(),
				Bright = 90,
				Speed = 50
			};
			d.DevOn = new Dictionary<string, bool> { [_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JI()] = false };
		});
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fcj(), RgbCoordinator.UsesMusic(s) && !RgbCoordinator.UsesMusic(s2) && !RgbCoordinator.UsesMusic(s3) && !RgbCoordinator.UsesMusic(RgbScene.Default), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		RgbScene s4 = S(delegate(RgbSceneDto d)
		{
			d.Mine = new List<RgbMineDto>
			{
				new RgbMineDto
				{
					Id = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FcC(),
					Name = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gGq(),
					Motion = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.HV(),
					Pal = new List<string>
					{
						_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FEg(),
						_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fbw()
					}
				}
			};
			d.Prem = new RgbPremDto
			{
				Active = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FcC(),
				Bright = 90,
				Cfg = new Dictionary<string, RgbPremCfgDto>()
			};
		});
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fcK(), RgbCoordinator.UsesMusic(s4), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		static RgbScene S(Action<RgbSceneDto> edit)
		{
			RgbSceneDto rgbSceneDto = RgbScene.Default.ToDto();
			edit(rgbSceneDto);
			RgbSceneValidator.TryParse(rgbSceneDto, Now, out var scene, out var _);
			return scene;
		}
	}

	private static RgbSettings PremiumSettings()
	{
		return new RgbSettings
		{
			Configured = true,
			Scene = new RgbSceneDto
			{
				Looks = new Dictionary<string, RgbLookDto> { [_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.KE()] = new RgbLookDto
				{
					Fx = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ht(),
					Color = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gS(),
					Bright = 70,
					Speed = 40
				} },
				Prem = new RgbPremDto
				{
					Active = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gp(),
					Bright = 80,
					Cfg = new Dictionary<string, RgbPremCfgDto> { [_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gp()] = new RgbPremCfgDto
					{
						Speed = 70,
						Dir = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kT()
					} }
				}
			}
		};
	}

	private void SystemPower(RgbTest t)
	{
		World world = new World();
		world.Hub.Start();
		world.Hub.Step();
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fct(), !world.Hub.Scene.SystemPower && !world.Link.Calls.Any((string x) => x.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ghX())), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		world.Hub.Dispose();
		World world2 = new World();
		Configure(world2);
		RgbSceneDto scene = world2.Settings.Rgb.Scene;
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fcU(), RgbSceneBuilder.SceneOf(world2.Settings.Rgb).SystemPower && RgbSceneBuilder.ForHelper(world2.Settings.Rgb, Now).SystemPower && RgbSceneBuilder.ForSettings(world2.Hub.Scene.WithOn(on: false)).SystemPower && world2.Hub.Scene.On && scene.On, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		world2.Hub.Start();
		world2.Hub.Step();
		int num = world2.Link.Calls.IndexOf(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fcu());
		string row = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fcV();
		int num2;
		if (num > world2.Link.Calls.IndexOf(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.azU()) && num > world2.Link.Calls.IndexOf(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.iy()))
		{
			RgbLeaseDto rgbLeaseDto = world2.Link.Leases.Last();
			num2 = ((rgbLeaseDto != null && !rgbLeaseDto.Game) ? 1 : 0);
		}
		else
		{
			num2 = 0;
		}
		t.Check(row, (byte)num2 != 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		world2.Hub.Step();
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fcv(), world2.Link.Calls.Count((string x) => x == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fcu()) == 1 && world2.Link.Calls.All(RuntimeTraffic), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		int polls = 0;
		world2.Link.Reply = delegate(string op)
		{
			if (op == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fhf())
			{
				return Lifecycle(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fDe());
			}
			return (op == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.iy()) ? Lifecycle((Interlocked.Increment(ref polls) >= 2) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kd() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fDe(), polls >= 2) : FakeLink.Ok();
		};
		Task task = world2.Hub.BeginSystemShutdown(TimeSpan.FromSeconds(1.0));
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fcW(), !task.IsCompleted && task.Wait(1500) && polls == 2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		int count = world2.Link.Applies.Count;
		world2.Hub.OnResume();
		world2.Hub.Commit(world2.Hub.Scene, 25L);
		world2.Hub.Step();
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fcw(), scene.On && world2.Hub.Scene.On && world2.Settings.Rgb.Scene.On && world2.Link.Applies.Count == count && world2.Link.Calls.All(RuntimeTraffic), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fcX(), world2.Link.Calls.Count((string x) => x == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fcu()) == 1 && !world2.Link.Calls.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fcx()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fcY(), !RgbCoordinator.ShouldBeginSystemShutdown(SessionEndReasons.Logoff) && RgbCoordinator.ShouldBeginSystemShutdown(SessionEndReasons.SystemShutdown), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		int cancels = 0;
		RgbCoordinator.HandleSessionEndMessage(17, 0, delegate
		{
			cancels++;
		});
		RgbCoordinator.HandleSessionEndMessage(22, 1, delegate
		{
			cancels++;
		});
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fcy(), cancels == 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		RgbCoordinator.HandleSessionEndMessage(22, 0, world2.Hub.CancelSystemShutdown);
		world2.Hub.Step();
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fcZ(), world2.Link.Calls.Count((string x) => x == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fcx()) == 1 && world2.Hub.Scene.On, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		world2.Hub.Dispose();
		World world3 = new World();
		Configure(world3);
		string resumedState = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.anE();
		world3.Link.Reply = delegate(string op)
		{
			if (op == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fcu())
			{
				resumedState = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.anE();
			}
			return Lifecycle(resumedState);
		};
		world3.Hub.Start();
		world3.Hub.Step();
		string text = JsonSerializer.Serialize(world3.Settings.Rgb.Scene);
		world3.Link.Calls.Clear();
		world3.Hub.OnResume();
		world3.Hub.Step();
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fcz(), world3.Link.Calls.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.iy()) && !world3.Link.Calls.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fcu()) && world3.Hub.BuildWebState().Lifecycle == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.anE(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		resumedState = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fDA();
		world3.Clock.Advance(5000L);
		world3.Hub.Step();
		world3.Clock.Advance(50L);
		world3.Hub.Step();
		int num3 = world3.Link.Calls.IndexOf(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fcu());
		string row2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fDa();
		int num4;
		if (num3 >= 0 && world3.Link.Calls.IndexOf(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.azU()) >= 0 && num3 > world3.Link.Calls.IndexOf(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.azU()) && num3 > world3.Link.Calls.IndexOf(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.iy()))
		{
			RgbLeaseDto rgbLeaseDto2 = world3.Link.Leases.Last();
			num4 = ((rgbLeaseDto2 != null && !rgbLeaseDto2.Game) ? 1 : 0);
		}
		else
		{
			num4 = 0;
		}
		t.Check(row2, (byte)num4 != 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		world3.Hub.Step();
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fDB(), world3.Link.Calls.Count((string x) => x == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fcu()) == 1 && world3.Hub.BuildWebState().Lifecycle == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.anE() && JsonSerializer.Serialize(world3.Settings.Rgb.Scene) == text && world3.Link.Calls.All(RuntimeTraffic), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		world3.Hub.Dispose();
		World world4 = new World();
		Configure(world4);
		string hybridState = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fDA();
		world4.Link.Reply = delegate(string op)
		{
			if (op == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fcu())
			{
				hybridState = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.anE();
			}
			return Lifecycle(hybridState);
		};
		world4.Hub.Start();
		world4.Hub.Step();
		world4.Hub.Step();
		int num5 = world4.Link.Calls.IndexOf(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fcu());
		string row3 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fDb();
		int num6;
		if (num5 > world4.Link.Calls.IndexOf(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.azU()) && num5 > world4.Link.Calls.IndexOf(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.iy()))
		{
			RgbLeaseDto rgbLeaseDto3 = world4.Link.Leases.Last();
			if (rgbLeaseDto3 != null && !rgbLeaseDto3.Game && world4.Link.Calls.Count((string x) => x == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fcu()) == 1)
			{
				num6 = ((world4.Hub.BuildWebState().Lifecycle == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.anE()) ? 1 : 0);
				goto IL_08a3;
			}
		}
		num6 = 0;
		goto IL_08a3;
		IL_08a3:
		t.Check(row3, (byte)num6 != 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		world4.Hub.Dispose();
		World world5 = new World();
		Configure(world5);
		world5.Link.Reply = (string _) => Lifecycle(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.anE());
		world5.Hub.Start();
		world5.Hub.Step();
		world5.Link.Calls.Clear();
		world5.Hub.OnResume();
		world5.Hub.Step();
		world5.Clock.Advance(5000L);
		world5.Hub.Step();
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fDC(), world5.Link.Calls.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.iy()) && !world5.Link.Calls.Any((string x) => x.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ghX())) && world5.Hub.Scene.On, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		world5.Hub.Dispose();
		World world6 = new World();
		Configure(world6);
		int readyAttempts = 0;
		string acceptedReadyState = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fDA();
		world6.Link.Reply = delegate(string op)
		{
			if (op != _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fcu())
			{
				return Lifecycle(acceptedReadyState);
			}
			acceptedReadyState = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.anE();
			return (++readyAttempts == 1) ? new NetworkHelperClient.RgbReply(Reached: false, Ok: false, OldHelper: false, null, null, null) : Lifecycle(acceptedReadyState);
		};
		world6.Hub.Start();
		world6.Hub.Step();
		world6.Clock.Advance(4999L);
		world6.Hub.Step();
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fDc(), readyAttempts == 1 && acceptedReadyState == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.anE(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		world6.Clock.Advance(1L);
		world6.Hub.Step();
		world6.Hub.Step();
		string row4 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fDD();
		int num7;
		if (readyAttempts == 2)
		{
			RgbLeaseDto rgbLeaseDto4 = world6.Link.Leases.Last();
			if (rgbLeaseDto4 != null && !rgbLeaseDto4.Game && world6.Hub.BuildWebState().Lifecycle == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.anE() && world6.Settings.Rgb.Scene.On)
			{
				num7 = (world6.Link.Calls.All(RuntimeTraffic) ? 1 : 0);
				goto IL_0b3b;
			}
		}
		num7 = 0;
		goto IL_0b3b;
		IL_0b3b:
		t.Check(row4, (byte)num7 != 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		world6.Hub.Dispose();
		World world7 = new World();
		Configure(world7);
		world7.Hub.Start();
		world7.Hub.Step();
		TaskCompletionSource<NetworkHelperClient.RgbReply> unanswered = new TaskCompletionSource<NetworkHelperClient.RgbReply>(TaskCreationOptions.RunContinuationsAsynchronously);
		world7.Link.AsyncReply = (string op) => (op == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fhf()) ? unanswered.Task : Task.FromResult(FakeLink.Ok());
		Stopwatch stopwatch = Stopwatch.StartNew();
		Task task2 = world7.Hub.BeginSystemShutdown(TimeSpan.FromMilliseconds(80.0));
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fDd(), task2.Wait(1500) && stopwatch.ElapsedMilliseconds < 1000 && world7.Link.Calls.Count((string x) => x == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fhf()) == 1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		world7.Hub.Dispose();
		World world8 = new World();
		Configure(world8);
		world8.Hub.Start();
		world8.Hub.Step();
		TaskCompletionSource<NetworkHelperClient.RgbReply> delayed = new TaskCompletionSource<NetworkHelperClient.RgbReply>(TaskCreationOptions.RunContinuationsAsynchronously);
		world8.Link.AsyncReply = (string op) => (op == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fhf()) ? delayed.Task : Task.FromResult(FakeLink.Ok());
		Task task3 = world8.Hub.BeginSystemShutdown(TimeSpan.FromSeconds(1.0));
		world8.Hub.CancelSystemShutdown();
		world8.Hub.Step();
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fDE(), !world8.Link.Calls.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fcx()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		delayed.SetResult(Lifecycle(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fDe()));
		task3.Wait(1000);
		world8.Hub.Step();
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fDF(), world8.Link.Calls.Count((string x) => x == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fcx()) == 1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		world8.Hub.Dispose();
		World late = new World();
		Configure(late);
		late.Hub.Start();
		late.Hub.Step();
		TaskCompletionSource<NetworkHelperClient.RgbReply> afterBudget = new TaskCompletionSource<NetworkHelperClient.RgbReply>(TaskCreationOptions.RunContinuationsAsynchronously);
		late.Link.AsyncReply = (string op) => (op == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fhf()) ? afterBudget.Task : Task.FromResult(FakeLink.Ok());
		late.Hub.BeginSystemShutdown(TimeSpan.FromMilliseconds(50.0)).Wait(1000);
		late.Hub.CancelSystemShutdown();
		ManualResetEventSlim stepping = new ManualResetEventSlim();
		TaskCompletionSource polling;
		TaskCompletionSource<NetworkHelperClient.RgbReply> pendingPoll;
		try
		{
			Task task4 = Task.Run(delegate
			{
				stepping.Set();
				late.Hub.Step();
			});
			stepping.Wait(1000);
			Thread.Sleep(20);
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fDf(), !task4.IsCompleted && !late.Link.Calls.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fcx()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			afterBudget.SetResult(Lifecycle(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fDe()));
			task4.Wait(1000);
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fDG(), late.Link.Calls.Count((string x) => x == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fcx()) == 1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			late.Hub.Dispose();
			World world9 = new World();
			Configure(world9);
			world9.Hub.Start();
			world9.Hub.Step();
			polling = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
			pendingPoll = new TaskCompletionSource<NetworkHelperClient.RgbReply>(TaskCreationOptions.RunContinuationsAsynchronously);
			world9.Link.AsyncReply = delegate(string op)
			{
				if (op == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fhf())
				{
					return Task.FromResult(Lifecycle(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fDe()));
				}
				return (op == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.iy()) ? Poll() : Task.FromResult(FakeLink.Ok());
			};
			Task task5 = world9.Hub.BeginSystemShutdown(TimeSpan.FromSeconds(2.0));
			polling.Task.Wait(1000);
			Stopwatch stopwatch2 = Stopwatch.StartNew();
			world9.Hub.CancelSystemShutdown();
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fDg(), task5.Wait(500) && stopwatch2.ElapsedMilliseconds < 500, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			world9.Link.AsyncReply = (string _) => Task.FromResult(FakeLink.Ok());
			world9.Hub.Step();
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fDH(), world9.Link.Calls.Count((string x) => x == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fcx()) == 1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			world9.Hub.Dispose();
			World world10 = new World();
			Configure(world10);
			world10.Settings.Rgb.Scene.PowerFx = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kW();
			world10.Link.Reply = (string _) => Lifecycle(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.anE());
			world10.Hub.Start();
			world10.Hub.Step();
			RgbWebStateDto rgbWebStateDto = world10.Hub.BuildWebState();
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fDh(), rgbWebStateDto.SystemPower && rgbWebStateDto.PowerFx == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kW() && rgbWebStateDto.Lifecycle == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.anE(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			world10.Link.Reply = (string _) => Lifecycle(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kd(), done: true);
			world10.Hub.BeginSystemShutdown(TimeSpan.FromSeconds(1.0)).Wait(1500);
			RgbWebStateDto rgbWebStateDto2 = world10.Hub.BuildWebState();
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fDI(), rgbWebStateDto2.SystemPower && rgbWebStateDto2.Lifecycle == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kd() && rgbWebStateDto2.LifecycleDone && world10.Settings.Rgb.Scene.On && world10.Link.Calls.All(RuntimeTraffic), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			world10.Hub.Dispose();
			AmdWorld amdWorld = new AmdWorld();
			amdWorld.Host.SetInputs(Static(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fbw()), inGame: false, (IReadOnlyCollection<string>?)(object)Array.Empty<string>(), 0L, actualGame: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EWl());
			amdWorld.Host.WaitForSystemStartup();
			amdWorld.Host.Detect();
			int callCount = amdWorld.Sim.CallCount;
			amdWorld.Host.RequestWrite(RgbAmdWriteReason.AppStart);
			amdWorld.Host.Pulse();
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fDi(), amdWorld.Host.Scanned && amdWorld.Sim.CallCount == callCount, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			amdWorld.Host.CompleteSystemStartup();
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fDJ(), amdWorld.Sim.CallCount > callCount && amdWorld.Host.Views.All((RgbAmdDeviceView v) => v.Anim != _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lq()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			amdWorld.Host.BeginSystemShutdown(DateTime.UtcNow.AddSeconds(1.0)).Wait(1000);
			callCount = amdWorld.Sim.CallCount;
			amdWorld.Host.SetInputs(Static(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FEg()), inGame: false, (IReadOnlyCollection<string>?)(object)Array.Empty<string>(), 0L, actualGame: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EWl());
			amdWorld.Host.RequestWrite(RgbAmdWriteReason.UserChange);
			amdWorld.Host.OnResume();
			amdWorld.Clock.Advance(10000L);
			amdWorld.Host.Pulse();
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fDj(), amdWorld.Sim.CallCount == callCount, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			amdWorld.Host.CancelSystemShutdown();
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fDK(), amdWorld.Sim.CallCount > callCount, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			amdWorld.Host.BeginSystemShutdown(DateTime.UtcNow.AddSeconds(1.0)).Wait(1000);
			callCount = amdWorld.Sim.CallCount;
			amdWorld.Host.Dispose();
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fDk(), amdWorld.Sim.CallCount == callCount, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			AmdWorld amdWorld2 = new AmdWorld();
			amdWorld2.Host.SetInputs(Static(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fbw()), inGame: false, (IReadOnlyCollection<string>?)(object)Array.Empty<string>(), 0L, actualGame: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EWl());
			amdWorld2.Host.Detect();
			amdWorld2.Host.RequestWrite(RgbAmdWriteReason.AppStart);
			amdWorld2.Fan.Begin();
			callCount = amdWorld2.Sim.CallCount;
			amdWorld2.Host.BeginSystemShutdown(DateTime.UtcNow.AddSeconds(1.0)).Wait(1000);
			amdWorld2.Fan.End(amdWorld2.Clock.NowMs);
			amdWorld2.Clock.Advance(60001L);
			amdWorld2.Host.Pulse();
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fDL(), amdWorld2.Sim.CallCount == callCount && amdWorld2.CallsDuringFan == 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			amdWorld2.Host.Dispose();
			AmdWorld amdWorld3 = new AmdWorld
			{
				Busy = true
			};
			World world11 = new World(amdWorld3.Host);
			long nowMs = world11.Clock.NowMs;
			Configure(world11);
			world11.Hub.Start();
			world11.Hub.Step();
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fDl(), world11.Link.Calls.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fcu()) && !amdWorld3.Host.Scanned && amdWorld3.Writes == 0 && world11.Clock.NowMs - nowMs < 1000, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			world11.Clock.Advance(5000L);
			world11.Hub.Step();
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fDM(), !amdWorld3.Host.Scanned && amdWorld3.Writes == 0 && world11.Link.Calls.Count((string x) => x == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fcu()) == 1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			amdWorld3.Busy = false;
			world11.Hub.Step();
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fDm(), amdWorld3.Host.Scanned && amdWorld3.Writes > 0 && world11.Link.Calls.Count((string x) => x == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fcu()) == 1 && amdWorld3.Host.Views.All((RgbAmdDeviceView v) => v.Anim != _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lq()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			world11.Hub.Dispose();
			AmdWorld amdWorld4 = new AmdWorld
			{
				Busy = true
			};
			World world12 = new World(amdWorld4.Host);
			Configure(world12);
			world12.Hub.Start();
			world12.Hub.Step();
			RgbSceneDto rgbSceneDto = world12.Hub.Scene.ToDto();
			rgbSceneDto.SystemPower = false;
			RgbSceneValidator.TryParse(rgbSceneDto, Now, out var scene2, out var reason);
			world12.Hub.Commit(scene2, 50L);
			amdWorld4.Busy = false;
			world12.Clock.Advance(50L);
			world12.Hub.Step();
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fDN(), amdWorld4.Host.Scanned && amdWorld4.Writes > 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			world12.Hub.Dispose();
			AmdWorld amdWorld5 = new AmdWorld
			{
				Busy = true
			};
			World world13 = new World(amdWorld5.Host);
			Configure(world13);
			world13.Link.Reply = (string _) => new NetworkHelperClient.RgbReply(Reached: false, Ok: false, OldHelper: false, null, null, null);
			world13.Hub.Start();
			world13.Hub.Step();
			RgbSceneDto rgbSceneDto2 = world13.Hub.Scene.ToDto();
			rgbSceneDto2.SystemPower = false;
			RgbSceneValidator.TryParse(rgbSceneDto2, Now, out var scene3, out reason);
			world13.Hub.Commit(scene3, 51L);
			amdWorld5.Busy = false;
			world13.Clock.Advance(50L);
			world13.Hub.Step();
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fDn(), world13.Hub.BuildWebState().Helper == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dfp() && amdWorld5.Host.Scanned && amdWorld5.Writes > 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			world13.Hub.Dispose();
		}
		finally
		{
			if (stepping != null)
			{
				((IDisposable)stepping).Dispose();
			}
		}
		static void Configure(World w)
		{
			RgbSceneDto rgbSceneDto3 = RgbScene.Default.ToDto();
			rgbSceneDto3.SystemPower = true;
			w.Settings.Rgb.Configured = true;
			w.Settings.Rgb.Scene = rgbSceneDto3;
		}
		static NetworkHelperClient.RgbReply Lifecycle(string state, bool done = false)
		{
			return new NetworkHelperClient.RgbReply(Reached: true, Ok: true, OldHelper: false, null, new RgbStatusDto
			{
				Configured = true,
				Scanned = true,
				Policy = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ky(),
				Lifecycle = state,
				LifecycleDone = done
			}, null);
		}
		Task<NetworkHelperClient.RgbReply> Poll()
		{
			polling.TrySetResult();
			return pendingPoll.Task;
		}
		static bool RuntimeTraffic(string op)
		{
			bool flag;
			if (op != null)
			{
				switch (op.Length)
				{
				case 6:
				{
					char c3 = op[0];
					if (c3 != 'r')
					{
						if (c3 != 's' || !(op == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.iy()))
						{
							break;
						}
					}
					else if (!(op == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.pB()))
					{
						break;
					}
					goto IL_014e;
				}
				case 5:
				{
					char c2 = op[4];
					if (c2 != '0')
					{
						if (c2 != '1')
						{
							if (c2 != 'y' || !(op == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.azU()))
							{
								break;
							}
						}
						else if (!(op == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fgq()))
						{
							break;
						}
					}
					else if (!(op == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fgr()))
					{
						break;
					}
					goto IL_014e;
				}
				case 7:
				{
					char c = op[6];
					if (c != '0')
					{
						if (c != '1' || !(op == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fgs()))
						{
							break;
						}
					}
					else if (!(op == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fgt()))
					{
						break;
					}
					goto IL_014e;
				}
				case 11:
					{
						switch (op[10])
						{
						case '1':
							break;
						case '3':
							goto IL_0132;
						case '2':
							goto IL_0141;
						default:
							goto end_IL_0010;
						}
						if (!(op == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fcu()))
						{
							break;
						}
						goto IL_014e;
					}
					IL_0141:
					if (!(op == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fhf()))
					{
						break;
					}
					goto IL_014e;
					IL_0132:
					if (!(op == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fcx()))
					{
						break;
					}
					goto IL_014e;
					IL_014e:
					flag = true;
					goto IL_0154;
					end_IL_0010:
					break;
				}
			}
			flag = false;
			goto IL_0154;
			IL_0154:
			if (!flag)
			{
				return op.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fbh(), StringComparison.Ordinal);
			}
			return true;
		}
	}

	private static JsonElement Web(long rev, string looksAll, string? premActive, int premSpeed = 50, int premBright = 90, string dir = "u")
	{
		string text = ((premActive == null) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ke() : (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vk() + premActive + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vk()));
		string text2 = ((premActive == null) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bah() : (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fDO() + premActive + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fDo() + premSpeed + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fDP() + dir + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fDp()));
		using JsonDocument jsonDocument = JsonDocument.Parse(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fDQ() + rev + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fDq() + looksAll + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fDR() + text + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fDr() + premBright + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fDS() + text2 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FWJ());
		return jsonDocument.RootElement.Clone();
	}

	private static void BreakerRecovery(RgbTest t)
	{
		World world = BlockedWorld();
		string text = JsonSerializer.Serialize(world.Settings.Rgb);
		RgbWebStateDto rgbWebStateDto = world.Hub.BuildWebState();
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fDs(), rgbWebStateDto.RecoveryAvailable && rgbWebStateDto.OffReason == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fDT() && rgbWebStateDto.Devices.Single((RgbWebDeviceDto d) => d.Id == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JI()).State == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aKJ() && !world.Link.Calls.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.pB()) && !world.Link.Calls.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DOY()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		world.Hub.RequestRecovery();
		world.Hub.RequestRecovery();
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fDt(), world.Hub.BuildWebState().RecoveryIssue == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.nY() && !world.Link.Calls.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DOY()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		world.Link.Reply = (string op) => (op == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DOY()) ? Reply(new RgbStatusDto
		{
			Configured = true,
			Scanning = true
		}) : Reply(Blocked());
		world.Hub.Step();
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fDU(), world.Link.Calls.Count((string x) => x == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DOY()) == 1 && world.Hub.BuildWebState().OffReason == null && world.Hub.BuildWebState().RecoveryIssue == null, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fDu(), text == JsonSerializer.Serialize(world.Settings.Rgb), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		world.Hub.Dispose();
		World world2 = BlockedWorld();
		world2.Link.Reply = (string op) => (op == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DOY()) ? new NetworkHelperClient.RgbReply(Reached: false, Ok: false, OldHelper: false, null, null, null) : Reply(Blocked());
		world2.Hub.RequestRecovery();
		world2.Hub.Step();
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fDV(), world2.Hub.BuildWebState().RecoveryIssue == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fDv(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		for (int i = 0; i < 20; i++)
		{
			world2.Clock.Advance(5000L);
			world2.Hub.Step();
		}
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fDW(), world2.Link.Calls.Count((string x) => x == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DOY()) == 1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		world2.Link.Reply = (string _) => Reply(new RgbStatusDto
		{
			Configured = true,
			Scanned = true
		});
		world2.Clock.Advance(5000L);
		world2.Hub.Step();
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fDw(), world2.Hub.BuildWebState().Helper == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT() && world2.Hub.BuildWebState().OffReason == null && world2.Hub.BuildWebState().RecoveryIssue == null && world2.Link.Calls.Count((string x) => x == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DOY()) == 1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		world2.Hub.Dispose();
		World world3 = BlockedWorld();
		bool spent = false;
		world3.Link.Reply = delegate(string op)
		{
			if (op == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DOY())
			{
				spent = true;
				return new NetworkHelperClient.RgbReply(Reached: true, Ok: false, OldHelper: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fDx(), Blocked(available: false), null);
			}
			return Reply(Blocked(!spent));
		};
		world3.Hub.RequestRecovery();
		world3.Hub.Step();
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fDX(), world3.Hub.BuildWebState().RecoveryIssue == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fDx() && !world3.Hub.BuildWebState().RecoveryAvailable && world3.Link.Calls.Count((string x) => x == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DOY()) == 1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		world3.Hub.RequestRecovery();
		world3.Hub.Step();
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fDY(), world3.Link.Calls.Count((string x) => x == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DOY()) == 1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		world3.Hub.Dispose();
		World world4 = BlockedWorld();
		bool acknowledged = false;
		world4.Link.Reply = delegate(string op)
		{
			if (op == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DOY())
			{
				acknowledged = true;
			}
			return Reply(acknowledged ? new RgbStatusDto
			{
				Configured = true,
				Scanned = false,
				Scanning = false
			} : Blocked());
		};
		world4.Hub.RequestRecovery();
		world4.Hub.Step();
		for (int j = 0; j < 25; j++)
		{
			world4.Clock.Advance(1000L);
			world4.Hub.Step();
		}
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fDy(), world4.Link.Calls.Count((string x) => x == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DOY()) == 1 && !world4.Link.Calls.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.pB()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		world4.Hub.Dispose();
		World world5 = BlockedWorld();
		world5.Hub.RequestRecovery();
		world5.Link.Reply = (string _) => new NetworkHelperClient.RgbReply(Reached: false, Ok: false, OldHelper: false, null, null, null);
		world5.Clock.Advance(5000L);
		world5.Hub.Step();
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fDZ(), world5.Hub.BuildWebState().RecoveryIssue == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fDv() && !world5.Link.Calls.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DOY()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		world5.Link.Reply = (string _) => Reply(Blocked());
		for (int k = 0; k < 20; k++)
		{
			world5.Clock.Advance(5000L);
			world5.Hub.Step();
		}
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fDz(), !world5.Link.Calls.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DOY()) && world5.Hub.BuildWebState().RecoveryIssue != _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.nY(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		world5.Hub.RequestRecovery();
		world5.Hub.Step();
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fdA(), world5.Link.Calls.Count((string x) => x == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DOY()) == 1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		world5.Hub.Dispose();
		World world6 = BlockedWorld();
		world6.Hub.RequestRecovery();
		world6.Link.Reply = (string _) => Reply(Blocked(available: false));
		world6.Clock.Advance(5000L);
		world6.Hub.Step();
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fda(), !world6.Link.Calls.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DOY()) && world6.Hub.BuildWebState().RecoveryIssue == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fdB(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		world6.Hub.Dispose();
		World world7 = BlockedWorld();
		RgbSceneDto rgbSceneDto = world7.Hub.Scene.ToDto();
		rgbSceneDto.SystemPower = true;
		RgbSceneValidator.TryParse(rgbSceneDto, world7.Clock.UtcNow, out var scene, out var _);
		world7.Hub.Commit(scene, 2L);
		world7.Hub.RequestRecovery();
		world7.Hub.BeginSystemShutdown(TimeSpan.FromMilliseconds(100.0)).GetAwaiter().GetResult();
		world7.Hub.Step();
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fdb(), !world7.Link.Calls.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DOY()) && world7.Hub.BuildWebState().RecoveryIssue != _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.nY(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		world7.Hub.Dispose();
		using (JsonDocument jsonDocument = JsonDocument.Parse(JsonSerializer.Serialize(rgbWebStateDto)))
		{
			string row = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fdC();
			JsonElement value = jsonDocument.RootElement.GetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fdc());
			t.Check(row, value.GetBoolean() && jsonDocument.RootElement.TryGetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fdD(), out value), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		}
		static RgbStatusDto Blocked(bool available = true)
		{
			return new RgbStatusDto
			{
				Configured = true,
				OffReason = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fDT(),
				RecoveryAvailable = available,
				Policy = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ky(),
				Transports = new RgbTransportsDto
				{
					Hid = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT(),
					Smbus = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.nY()
				},
				Ram = new RgbRamDto
				{
					Consent = true,
					Smbios = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.jP(),
					Sticks = 0
				}
			};
		}
		static World BlockedWorld()
		{
			World world8 = new World();
			world8.Settings.Rgb.Configured = true;
			world8.Settings.Rgb.Scene = Static(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bDa()).ToDto();
			world8.Settings.Rgb.RamConsent = true;
			world8.Link.Reply = (string _) => Reply(Blocked());
			world8.Hub.Start();
			world8.Hub.OnTabShown(visible: true);
			world8.Hub.Step();
			return world8;
		}
		static NetworkHelperClient.RgbReply Reply(RgbStatusDto state)
		{
			return new NetworkHelperClient.RgbReply(Reached: true, Ok: true, OldHelper: false, null, state, null);
		}
	}

	private void Gate(RgbTest t)
	{
		World w = new World();
		int denies = 0;
		RgbWebStateDto atDeny = null;
		RgbEditOutcome rgbEditOutcome = RgbEditFlow.Apply(w.Hub, Web(5L, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fdd(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gp(), 50, 90, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kT()), out var reason);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fdE(), rgbEditOutcome == RgbEditOutcome.Denied && reason == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EYA() && denies == 1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		string row = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fde();
		RgbWebStateDto rgbWebStateDto = atDeny;
		t.Check(row, rgbWebStateDto != null && rgbWebStateDto.Rev == 5, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fdF(), atDeny?.Prem.Active == null && atDeny?.Looks[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.KE()].Color == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FbL(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fdf(), w.Hub.Scene.PremActive == null && !w.Settings.Rgb.Configured && w.Settings.Rgb.Scene == null, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		int allowCalls = 0;
		rgbEditOutcome = RgbEditFlow.Apply(w.Hub, Web(6L, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fdd(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gp(), 50, 90, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kT()), out var reason2);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fdG(), rgbEditOutcome == RgbEditOutcome.Committed && allowCalls == 1 && w.Hub.Scene.PremActive == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gp() && w.Settings.Rgb.Configured && w.Hub.WebRev == 6, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		int num = denies;
		rgbEditOutcome = RgbEditFlow.Apply(w.Hub, Web(7L, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fdd(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gp(), 50, 90, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kT()), out reason2);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fdg(), rgbEditOutcome == RgbEditOutcome.Committed && denies == num, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		rgbEditOutcome = RgbEditFlow.Apply(w.Hub, Web(8L, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fdH(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gp(), 50, 90, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kT()), out reason2);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fdh(), rgbEditOutcome == RgbEditOutcome.Committed && denies == num, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		rgbEditOutcome = RgbEditFlow.Apply(w.Hub, Web(9L, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fdd(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gp(), 90, 90, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kT()), out reason2);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fdI(), rgbEditOutcome == RgbEditOutcome.Denied && denies == num + 1 && w.Hub.Scene.CfgFor(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gp()).Speed == 50, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		rgbEditOutcome = RgbEditFlow.Apply(w.Hub, Web(10L, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fdd(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gp(), 50, 40, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kT()), out reason2);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fdi(), rgbEditOutcome == RgbEditOutcome.Denied && denies == num + 2 && w.Hub.Scene.PremBright == 90, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		rgbEditOutcome = RgbEditFlow.Apply(w.Hub, Web(11L, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fdd(), null, 50, 90, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kT()), out reason2);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fdJ(), rgbEditOutcome == RgbEditOutcome.Committed && denies == num + 2 && w.Hub.Scene.PremActive == null, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		rgbEditOutcome = RgbEditFlow.Apply(w.Hub, Web(12L, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fdj(), null, 50, 90, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kT()), out reason2);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fdK(), rgbEditOutcome == RgbEditOutcome.Committed && denies == num + 2 && w.Hub.Scene.Looks[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.KE()].Fx == FreeFx.Wave, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		rgbEditOutcome = RgbEditFlow.Apply(w.Hub, Web(13L, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fdd(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gh(), 50, 90, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ks()), out reason2);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fdk(), rgbEditOutcome == RgbEditOutcome.Denied && denies == num + 3 && w.Hub.WebRev == 13, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		bool Allow(string action)
		{
			allowCalls++;
			return true;
		}
		bool Deny(string action)
		{
			denies++;
			atDeny = w.Hub.BuildWebState();
			return false;
		}
	}

	private void Parse(RgbTest t)
	{
		World world = new World();
		int called = 0;
		RgbEditOutcome rgbEditOutcome = RgbEditFlow.Apply(world.Hub, Web(20L, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fdL(), null, 50, 90, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kT()), out var reason);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fdl(), rgbEditOutcome == RgbEditOutcome.Rejected && reason == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.KN() && called == 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fdM(), world.Settings.Rgb.Scene == null && !world.Settings.Rgb.Configured, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fdm(), world.Hub.WebRev == 20 && world.Hub.BuildWebState().Rev == 20, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		RgbEditFlow.Apply(world.Hub, Web(21L, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fdL(), null, 50, 90, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kT()), out var _);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fdN(), RgbSelftestRunner.Capture.Count(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fdn()) == 1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		using (JsonDocument jsonDocument = JsonDocument.Parse(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fdO()))
		{
			rgbEditOutcome = RgbEditFlow.Apply(world.Hub, jsonDocument.RootElement.Clone(), out reason);
		}
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fdo(), rgbEditOutcome == RgbEditOutcome.Rejected && reason == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.KH(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		using (JsonDocument jsonDocument2 = JsonDocument.Parse(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fdP()))
		{
			rgbEditOutcome = RgbEditFlow.Apply(world.Hub, jsonDocument2.RootElement.Clone(), out reason);
		}
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fdp(), rgbEditOutcome == RgbEditOutcome.Rejected && reason == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ke(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		string text = new string('x', 8192);
		using (JsonDocument jsonDocument3 = JsonDocument.Parse(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fdQ() + text + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fDp()))
		{
			rgbEditOutcome = RgbEditFlow.Apply(world.Hub, jsonDocument3.RootElement.Clone(), out reason);
		}
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fdq(), rgbEditOutcome == RgbEditOutcome.Rejected && reason == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.KM(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		rgbEditOutcome = RgbEditFlow.Apply(world.Hub, Web(24L, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fdR(), null, 50, 90, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kT()), out reason);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fdr(), rgbEditOutcome == RgbEditOutcome.Rejected && reason == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kf() && world.Settings.Rgb.Scene == null, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fdS(), world.Link.Calls.Count == 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		bool Req(string a)
		{
			called++;
			return true;
		}
	}

	private void Carry(RgbTest t)
	{
		AgentSettings agentSettings = new AgentSettings();
		string rgbAtLock = AgentSettingsService.RgbFingerprint(agentSettings.Rgb);
		agentSettings.Rgb.Scene = RgbSceneBuilder.ForSettings(RgbSceneBuilder.SceneOf(PremiumSettings()));
		agentSettings.Rgb.Configured = true;
		AgentSettings agentSettings2 = new AgentSettings
		{
			Rgb = new RgbSettings
			{
				Configured = false,
				RamConsent = true
			}
		};
		bool flag = AgentSettingsService.CarryRgbState(agentSettings, agentSettings2, rgbAtLock);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fds(), flag && agentSettings2.Rgb == agentSettings.Rgb && agentSettings2.Rgb.Configured && agentSettings2.Rgb.Scene?.Prem?.Active == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gp(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		AgentSettings agentSettings3 = new AgentSettings();
		string rgbAtLock2 = AgentSettingsService.RgbFingerprint(agentSettings3.Rgb);
		AgentSettings agentSettings4 = new AgentSettings
		{
			Rgb = new RgbSettings
			{
				Configured = true,
				RamConsent = true
			}
		};
		RgbSettings rgb = agentSettings4.Rgb;
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fdT(), !AgentSettingsService.CarryRgbState(agentSettings3, agentSettings4, rgbAtLock2) && agentSettings4.Rgb == rgb && agentSettings4.Rgb.Configured, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		AgentSettings agentSettings5 = new AgentSettings
		{
			Rgb = new RgbSettings
			{
				Configured = true
			}
		};
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fdt(), !AgentSettingsService.CarryRgbState(agentSettings, agentSettings5, null) && agentSettings5.Rgb.Configured && agentSettings5.Rgb.Scene == null, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		string text = AgentSettingsService.RgbFingerprint(new RgbSettings());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fdU(), text.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fdu()) && text.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fdV()) && text.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fdv()) && text.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fdW()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		AgentSettings agentSettings6 = new AgentSettings();
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fdw(), !agentSettings6.Rgb.Configured && !agentSettings6.Rgb.RamConsent && agentSettings6.Rgb.Scene == null, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		AgentSettings agentSettings7 = new AgentSettings
		{
			Rgb = null
		};
		RgbSettings rgbSettings = RgbCoordinator.RgbOf(agentSettings7);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fdX(), rgbSettings != null && agentSettings7.Rgb == rgbSettings, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		using JsonDocument jsonDocument = JsonDocument.Parse(JsonSerializer.Serialize(new AgentSettings()));
		string row = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fdx();
		JsonElement value = jsonDocument.RootElement;
		t.Check(row, value.TryGetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DMW(), out var value2) && value2.TryGetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fdY(), out value), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
	}

	private static RgbStatusDto HelperStatus(bool withGpu = false, RgbConflictDto? conflict = null)
	{
		RgbStatusDto rgbStatusDto = new RgbStatusDto();
		rgbStatusDto.EpochMs = 1790000000000L;
		rgbStatusDto.Scanned = true;
		rgbStatusDto.Configured = true;
		rgbStatusDto.Groups = new List<RgbGroupDto>
		{
			new RgbGroupDto
			{
				Id = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Jh(),
				Name = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fdy(),
				Count = 3,
				Kind = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ExY(),
				Anim = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lq(),
				Fps = 30,
				Leds = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Exk(),
				State = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT()
			},
			new RgbGroupDto
			{
				Id = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JH(),
				Name = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fdZ(),
				Count = 1,
				Kind = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EDy(),
				Anim = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lq(),
				Fps = 30,
				Leds = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Exk(),
				State = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT()
			}
		}.Concat((!withGpu) ? ((IEnumerable<RgbGroupDto>)Array.Empty<RgbGroupDto>()) : ((IEnumerable<RgbGroupDto>)new RgbGroupDto[1]
		{
			new RgbGroupDto
			{
				Id = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ji(),
				Name = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aOj(),
				Count = 1,
				Kind = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ExX(),
				Anim = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lR(),
				Fps = 2,
				Leds = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Exk(),
				State = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Exx()
			}
		})).ToList();
		rgbStatusDto.Ram = new RgbRamDto
		{
			Consent = false,
			Smbios = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.jP(),
			Sticks = 2,
			Slots = new List<int> { 1, 3 }
		};
		rgbStatusDto.Conflict = conflict;
		return rgbStatusDto;
	}

	private static RgbWebInputs Inputs(RgbScene scene, string helper, RgbStatusDto? st, params RgbAmdDeviceView[] amd)
	{
		return new RgbWebInputs(scene, 3L, helper, st, amd, AmdScanning: false, AmdScanned: true, InGame: false, RamConsent: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ExK(), FirstContactPending: false, 0, ConflictBlock: false, BlockUnsupported: false, PauseInGame: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EWl());
	}

	private void Merge(RgbTest t)
	{
		RgbSceneValidator.TryParse(new RgbSceneDto
		{
			Looks = new Dictionary<string, RgbLookDto> { [_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.KE()] = new RgbLookDto
			{
				Fx = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.HT(),
				Color = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FIC(),
				Bright = 90,
				Speed = 10
			} },
			DevOn = new Dictionary<string, bool> { [_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ji()] = false }
		}, Now, out var scene, out var reason);
		RgbWebStateDto rgbWebStateDto = RgbWebState.Build(Inputs(scene, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT(), HelperStatus(), AmdOwned));
		t.Eq<string>(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fdz(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fEA(), string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG(), rgbWebStateDto.Devices.Select((RgbWebDeviceDto d) => d.Id)));
		RgbWebDeviceDto rgbWebDeviceDto = rgbWebStateDto.Devices.Last();
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fEa(), rgbWebDeviceDto.Kind == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ExX() && rgbWebDeviceDto.Count == 1 && rgbWebDeviceDto.State == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT() && rgbWebDeviceDto.Anim == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lo() && rgbWebDeviceDto.Leds == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Exk() && rgbWebDeviceDto.Fps == 0 && rgbWebDeviceDto.Name == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fEB(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fEb(), !rgbWebDeviceDto.On && rgbWebStateDto.Devices[0].On && rgbWebStateDto.DevOn.Count == 4 && !rgbWebStateDto.DevOn[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ji()] && rgbWebStateDto.DevOn[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JI()], _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fEC(), rgbWebStateDto.Zones.Gpu == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT() && string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG(), rgbWebStateDto.Zones.RamSlots) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fEc(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fED(), rgbWebStateDto.Ram.NeedsConsent && rgbWebStateDto.Ram.Smbios == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.jP() && !rgbWebStateDto.Ram.Consent, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fEd(), rgbWebStateDto.Rev == 3 && rgbWebStateDto.EpochMs == 1790000000000L && rgbWebStateDto.Looks[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.KE()].Color == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FIC() && rgbWebStateDto.Prem.Active == null && rgbWebStateDto.Helper == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT() && rgbWebStateDto.Scanned && rgbWebStateDto.Conflict == null, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		RgbSceneDto rgbSceneDto = scene.ToDto();
		rgbSceneDto.DevOpt = new Dictionary<string, string>
		{
			[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fEE()] = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kd(),
			[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fEe()] = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kd()
		};
		rgbSceneDto.ArgbLeds = new Dictionary<string, int>
		{
			[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fEF()] = 144,
			[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fEf()] = 16
		};
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fEG(), RgbSceneValidator.TryParse(rgbSceneDto, Now, out var scene2, out reason), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		RgbStatusDto rgbStatusDto = HelperStatus();
		rgbStatusDto.Devices = new List<RgbDeviceDto>
		{
			new RgbDeviceDto
			{
				Id = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FDA(),
				Groups = new List<string> { _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Jh() },
				ZoneKeys = new List<string>
				{
					_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fEg(),
					_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FHR(),
					_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fEH(),
					_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fEh()
				},
				ArgbHeaders = (from h in Enumerable.Range(0, 4)
					select new RgbArgbHeaderDto
					{
						H = h,
						Leds = ((h == 0) ? 144 : 240),
						Max = 240
					}).ToList()
			}
		};
		RgbWebStateDto rgbWebStateDto2 = RgbWebState.Build(Inputs(scene2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT(), rgbStatusDto));
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fEI(), rgbWebStateDto2.DevZones.Count == 4 && rgbWebStateDto2.DevZones.All((RgbWebZoneDto z) => z.Dev == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FDA() && z.Group == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Jh()) && rgbWebStateDto2.ArgbHeaders.Count == 4 && rgbWebStateDto2.ArgbHeaders[0].Leds == 144 && rgbWebStateDto2.ArgbHeaders.All((RgbWebArgbHeaderDto h) => h.Max == 240), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fEi(), rgbWebStateDto2.DevOpt[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fEE()] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kd() && rgbWebStateDto2.DevOpt[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fEe()] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kd() && rgbWebStateDto2.ArgbLeds[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fEF()] == 144 && scene2.ToDto().DevOpt[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fEE()] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kd(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		RgbStatusDto rgbStatusDto2 = HelperStatus();
		rgbStatusDto2.Devices = new List<RgbDeviceDto>
		{
			new RgbDeviceDto
			{
				Id = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FDA(),
				Groups = new List<string>
				{
					_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Jh(),
					_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JH()
				},
				ZoneKeys = new List<string>
				{
					_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fEg(),
					_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FHR(),
					_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fEH(),
					_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fEJ()
				},
				ZoneGroups = new Dictionary<string, string>
				{
					[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fEg()] = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Jh(),
					[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FHR()] = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Jh(),
					[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fEH()] = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Jh(),
					[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fEJ()] = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JH()
				},
				ArgbHeaders = (from h in Enumerable.Range(0, 3)
					select new RgbArgbHeaderDto
					{
						H = h,
						Leds = 240,
						Max = 240
					}).ToList()
			}
		};
		string text = JsonSerializer.Serialize(rgbStatusDto2);
		RgbStatusDto rgbStatusDto3 = JsonSerializer.Deserialize<RgbStatusDto>(text);
		RgbWebStateDto rgbWebStateDto3 = RgbWebState.Build(Inputs(scene2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT(), rgbStatusDto3));
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fEj(), text.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fEK()) && rgbWebStateDto3.DevZones.Single((RgbWebZoneDto z) => z.Key == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fEJ()).Group == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JH() && rgbWebStateDto3.DevZones.Where((RgbWebZoneDto z) => z.Key.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ghY(), StringComparison.Ordinal)).All((RgbWebZoneDto z) => z.Group == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Jh()) && rgbWebStateDto3.ArgbHeaders.Count == 3, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		rgbStatusDto2.Devices[0].Family = RgbFamily.MysticLight.ToString();
		rgbStatusDto2.Devices[0].NativeMeteor = true;
		RgbSceneDto rgbSceneDto2 = scene2.ToDto();
		rgbSceneDto2.DevOpt[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fEk()] = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.KV();
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fEL(), RgbSceneValidator.TryParse(rgbSceneDto2, Now, out var scene3, out reason), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		RgbSceneDto rgbSceneDto3 = RgbSceneBuilder.ForSettings(scene3);
		RgbSceneDto rgbSceneDto4 = RgbSceneBuilder.ForHelper(new RgbSettings
		{
			Scene = rgbSceneDto3
		}, Now);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fEl(), rgbSceneDto3.DevOpt[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fEk()] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.KV() && rgbSceneDto4.DevOpt[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fEk()] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.KV() && rgbSceneDto4.DevOpt[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fEe()] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kd(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		string text2 = JsonSerializer.Serialize(rgbStatusDto2);
		RgbStatusDto rgbStatusDto4 = JsonSerializer.Deserialize<RgbStatusDto>(text2);
		RgbWebStateDto rgbWebStateDto4 = RgbWebState.Build(Inputs(scene3, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT(), rgbStatusDto4));
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fEM(), text2.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fEm()) && rgbWebStateDto4.NativeMeteorDevices.Count == 1 && rgbWebStateDto4.NativeMeteorDevices[0].Key == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FDA() && rgbWebStateDto4.DevOpt[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fEk()] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.KV(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		rgbStatusDto4.Devices[0].NativeMeteor = false;
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fEN(), !JsonSerializer.Serialize(rgbStatusDto4).Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fEn()) && RgbWebState.Build(Inputs(scene3, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT(), rgbStatusDto4)).NativeMeteorDevices.Count == 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		rgbStatusDto4.Devices[0].NativeMeteor = true;
		rgbStatusDto4.Devices[0].Family = RgbFamily.AuraUsb.ToString();
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fEO(), RgbWebState.Build(Inputs(scene3, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT(), rgbStatusDto4)).NativeMeteorDevices.Count == 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		rgbStatusDto2.Devices[0].NativeWave = true;
		string text3 = JsonSerializer.Serialize(rgbStatusDto2);
		RgbStatusDto rgbStatusDto5 = JsonSerializer.Deserialize<RgbStatusDto>(text3);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fEo(), text3.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fEP()) && RgbWebState.Build(Inputs(scene2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT(), rgbStatusDto5)).NativeWaveDevices.Single().Key == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FDA(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fEp(), RgbWebState.Build(Inputs(scene2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.vL(), rgbStatusDto5)).NativeWaveDevices.Count == 0 && RgbWebState.Build(Inputs(scene2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dfp(), rgbStatusDto5)).NativeWaveDevices.Count == 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		rgbStatusDto5.Devices[0].NativeWave = false;
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fEQ(), !JsonSerializer.Serialize(rgbStatusDto5).Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fEq()) && RgbWebState.Build(Inputs(scene2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT(), rgbStatusDto5)).NativeWaveDevices.Count == 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		rgbStatusDto5.Devices[0].NativeWave = true;
		rgbStatusDto5.Devices[0].Family = RgbFamily.AuraUsb.ToString();
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fER(), RgbWebState.Build(Inputs(scene2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT(), rgbStatusDto5)).NativeWaveDevices.Count == 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		rgbSceneDto2.DevOpt[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fEk()] = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eKB();
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fEr(), !RgbSceneValidator.TryParse(rgbSceneDto2, Now, out var _, out var reason2) && reason2 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.KL(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		rgbStatusDto3.Devices[0].ZoneGroups = new Dictionary<string, string>
		{
			[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fEJ()] = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ji(),
			[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fEg()] = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fES()
		};
		RgbWebStateDto rgbWebStateDto5 = RgbWebState.Build(Inputs(scene2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT(), rgbStatusDto3));
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fEs(), rgbWebStateDto5.DevZones.All((RgbWebZoneDto z) => z.Group == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Jh()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		rgbStatusDto3.Devices[0].ZoneGroups = null;
		RgbWebStateDto rgbWebStateDto6 = RgbWebState.Build(Inputs(scene2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT(), rgbStatusDto3));
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fET(), rgbWebStateDto6.DevZones.All((RgbWebZoneDto z) => z.Group == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Jh()) && !JsonSerializer.Serialize(rgbStatusDto3).Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fEK()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		RgbWebStateDto rgbWebStateDto7 = RgbWebState.Build(Inputs(scene, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.vL(), HelperStatus(), AmdOwned));
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fEt(), rgbWebStateDto7.Helper == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.vL() && rgbWebStateDto7.Devices.Count == 1 && rgbWebStateDto7.Devices[0].Id == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ji() && rgbWebStateDto7.EpochMs == 0L && !rgbWebStateDto7.Ram.NeedsConsent, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		RgbWebStateDto rgbWebStateDto8 = RgbWebState.Build(Inputs(scene, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dfp(), HelperStatus()));
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fEU(), rgbWebStateDto8.Devices.Count == 0 && rgbWebStateDto8.Zones.Gpu == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kw(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		RgbWebDeviceDto rgbWebDeviceDto2 = RgbWebState.Build(Inputs(scene, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT(), HelperStatus(withGpu: true), AmdOwned)).Devices.Single((RgbWebDeviceDto d) => d.Id == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ji());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fEu(), rgbWebDeviceDto2.Count == 2 && rgbWebDeviceDto2.State == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT() && rgbWebDeviceDto2.Anim == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lR() && rgbWebDeviceDto2.Fps == 2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		RgbWebStateDto rgbWebStateDto9 = RgbWebState.Build(Inputs(scene, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT(), HelperStatus(withGpu: false, new RgbConflictDto
		{
			Src = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.hT(),
			Name = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ht(),
			CloseId = 8
		})));
		string row = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fEV();
		RgbWebConflictDto conflict = rgbWebStateDto9.Conflict;
		t.Check(row, conflict != null && conflict.Name == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ht() && conflict.Id == 8 && conflict.CanClose, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		string row2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fEv();
		conflict = rgbWebStateDto9.Conflict;
		t.Check(row2, conflict != null && !conflict.CameBack, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		RgbScene scene5 = scene;
		string helper = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT();
		RgbConflictDto conflict2 = new RgbConflictDto
		{
			Src = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.hT(),
			Name = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ht(),
			CloseId = 8
		};
		RgbWebStateDto rgbWebStateDto10 = RgbWebState.Build(Inputs(scene5, helper, HelperStatus(withGpu: false, conflict2))with
		{
			CameBackCloseId = 8
		});
		string row3 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fEW();
		conflict = rgbWebStateDto10.Conflict;
		t.Check(row3, conflict != null && conflict.CameBack && conflict.Id == 8, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		RgbWebStateDto rgbWebStateDto11 = RgbWebState.Build(Inputs(scene, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT(), HelperStatus(withGpu: false, new RgbConflictDto
		{
			Src = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.hn(),
			Name = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.hO(),
			CloseId = 6
		})));
		string row4 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fEw();
		conflict = rgbWebStateDto11.Conflict;
		t.Check(row4, conflict != null && conflict.Name == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.hO() && conflict.Id == 6 && conflict.CanClose, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		RgbWebStateDto rgbWebStateDto12 = RgbWebState.Build(Inputs(scene, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT(), HelperStatus(withGpu: false, new RgbConflictDto
		{
			Src = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.hU(),
			Name = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.hu(),
			CloseId = 0
		})));
		string row5 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fEX();
		conflict = rgbWebStateDto12.Conflict;
		t.Check(row5, conflict != null && conflict.Name == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.hu() && conflict.Id == 0 && !conflict.CanClose, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		RgbWebStateDto rgbWebStateDto13 = RgbWebState.Build(Inputs(scene, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT(), HelperStatus(withGpu: false, new RgbConflictDto
		{
			Src = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.hU(),
			Name = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.hu(),
			CloseId = 9
		})));
		string row6 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fEx();
		conflict = rgbWebStateDto13.Conflict;
		t.Check(row6, conflict != null && !conflict.CanClose, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		RgbAmdDeviceView rgbAmdDeviceView = AmdOwned with
		{
			State = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ewq(),
			YieldSource = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.hf()
		};
		RgbWebStateDto rgbWebStateDto14 = RgbWebState.Build(Inputs(scene, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT(), HelperStatus(), rgbAmdDeviceView));
		string row7 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fEY();
		conflict = rgbWebStateDto14.Conflict;
		t.Check(row7, conflict != null && conflict.Name == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.hf() && conflict.Id == 2 && conflict.CanClose && rgbWebStateDto14.Devices.Last().State == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Exx(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fEy(), RamState(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.km()) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Nu() && RamState(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kd()) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Nu(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fEZ(), RamState(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.My()) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.My(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fEz(), RamState(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Exu()) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.pP() && RamState(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.nY()) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.pP(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.feA(), RamState(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT()) == null, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fea(), RamState(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT(), consent: true, inGame: true) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.pP() && RamState(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT(), consent: false, inGame: true) == null, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.feB(), RamState(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.km(), consent: false) == null, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		RgbStatusDto rgbStatusDto6 = RamSt(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.nY());
		rgbStatusDto6.Ram.Smbios = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ju();
		RgbWebStateDto rgbWebStateDto15 = RgbWebState.Build(Inputs(scene, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT(), rgbStatusDto6)with
		{
			RamConsent = false
		});
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.feb(), rgbWebStateDto15.Ram.NeedsConsent && rgbWebStateDto15.Ram.Name == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.jk(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		RgbWebStateDto rgbWebStateDto16 = RgbWebState.Build(Inputs(scene, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT(), rgbStatusDto6)with
		{
			RamConsent = true
		});
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.feC(), rgbWebStateDto16.Devices.Any((RgbWebDeviceDto d) => d.Id == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JI() && d.State == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.pP() && d.Name == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.jk()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		RgbStatusDto rgbStatusDto7 = RamSt(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.nY());
		rgbStatusDto7.Ram.Smbios = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.jU();
		RgbWebStateDto rgbWebStateDto17 = RgbWebState.Build(Inputs(scene, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT(), rgbStatusDto7)with
		{
			RamConsent = false
		});
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fec(), rgbWebStateDto17.Ram.NeedsConsent && rgbWebStateDto17.Ram.Name == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.jk() && rgbWebStateDto17.Devices.All((RgbWebDeviceDto d) => d.Id != _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JI()) && RgbRamClass.Supported(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.jU()) && !RgbRamClass.DiagnosticOnly(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.jU()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		RgbWebStateDto rgbWebStateDto18 = RgbWebState.Build(Inputs(scene, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT(), rgbStatusDto7)with
		{
			RamConsent = true
		});
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.feD(), !rgbWebStateDto18.Ram.NeedsConsent && rgbWebStateDto18.Devices.Any((RgbWebDeviceDto d) => d.Id == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JI() && d.State == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.pP() && d.Name == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.jk() && d.Fps == 0), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		string[] array = new string[2]
		{
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.km(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.My()
		};
		foreach (string text4 in array)
		{
			rgbStatusDto7.Transports.Smbus = text4;
			RgbWebStateDto rgbWebStateDto19 = RgbWebState.Build(Inputs(scene, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT(), rgbStatusDto7)with
			{
				RamConsent = true
			});
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fed() + text4, rgbWebStateDto19.Devices.Single((RgbWebDeviceDto d) => d.Id == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JI()).State == ((text4 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.km()) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Nu() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.My()) && rgbWebStateDto19.Devices.Single((RgbWebDeviceDto d) => d.Id == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JI()).Fps == 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		}
		rgbStatusDto7.Groups.Add(new RgbGroupDto
		{
			Id = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JI(),
			Name = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.feE(),
			Count = 2,
			Kind = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fee(),
			State = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT(),
			Anim = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lq(),
			Fps = 25,
			Leds = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Exk()
		});
		rgbStatusDto7.Transports.Smbus = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT();
		RgbWebStateDto rgbWebStateDto20 = RgbWebState.Build(Inputs(scene, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT(), rgbStatusDto7)with
		{
			RamConsent = true
		});
		string row8 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.feF();
		RgbWebDeviceDto rgbWebDeviceDto3 = rgbWebStateDto20.Devices.Single((RgbWebDeviceDto d) => d.Id == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JI());
		t.Check(row8, rgbWebDeviceDto3 != null && rgbWebDeviceDto3.Name == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.feE() && rgbWebDeviceDto3.Count == 2 && rgbWebDeviceDto3.State == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT() && rgbWebDeviceDto3.Fps == 25, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		RgbStatusDto rgbStatusDto8 = RamSt(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT());
		rgbStatusDto8.Ram.Sticks = 4;
		rgbStatusDto8.Ram.Slots = new List<int> { 0, 1, 2, 3 };
		rgbStatusDto8.Groups.Add(new RgbGroupDto
		{
			Id = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JI(),
			Name = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.IH(),
			Count = 2,
			Kind = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fee(),
			State = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT(),
			Anim = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lq(),
			Fps = 25,
			Leds = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Exk()
		});
		RgbWebStateDto rgbWebStateDto21 = RgbWebState.Build(Inputs(scene, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT(), rgbStatusDto8)with
		{
			RamConsent = true
		});
		string row9 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fef();
		int num;
		if (rgbWebStateDto21.Ram.Smbios == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.jP())
		{
			rgbWebDeviceDto3 = rgbWebStateDto21.Devices.Single((RgbWebDeviceDto d) => d.Id == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JI());
			num = ((rgbWebDeviceDto3 != null && rgbWebDeviceDto3.Name == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.IH() && rgbWebDeviceDto3.Count == 2 && rgbWebDeviceDto3.State == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT()) ? 1 : 0);
		}
		else
		{
			num = 0;
		}
		t.Check(row9, (byte)num != 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		rgbStatusDto8.Groups.Single((RgbGroupDto d) => d.Id == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JI()).Name = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.feG();
		rgbStatusDto8.Groups.Single((RgbGroupDto d) => d.Id == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JI()).Count = 4;
		RgbWebStateDto rgbWebStateDto22 = RgbWebState.Build(Inputs(scene, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT(), rgbStatusDto8)with
		{
			RamConsent = true
		});
		string row10 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.feg();
		int num2;
		if (rgbWebStateDto22.Ram.Smbios == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.jP())
		{
			rgbWebDeviceDto3 = rgbWebStateDto22.Devices.Single((RgbWebDeviceDto d) => d.Id == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JI());
			num2 = ((rgbWebDeviceDto3 != null && rgbWebDeviceDto3.Name == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.feG() && rgbWebDeviceDto3.Count == 4 && rgbWebDeviceDto3.State == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT()) ? 1 : 0);
		}
		else
		{
			num2 = 0;
		}
		t.Check(row10, (byte)num2 != 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		rgbStatusDto6.Ram.Smbios = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.feH();
		RgbWebStateDto rgbWebStateDto23 = RgbWebState.Build(Inputs(scene, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT(), rgbStatusDto6)with
		{
			RamConsent = false
		});
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.feh(), !rgbWebStateDto23.Ram.NeedsConsent && rgbWebStateDto23.Ram.Name == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.jk(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		RgbStatusDto rgbStatusDto9 = RamSt(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.nY());
		RgbStatusDto rgbStatusDto10 = RamSt(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.nY());
		rgbStatusDto10.Ram.Smbios = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.jX();
		RgbWebStateDto rgbWebStateDto24 = RgbWebState.Build(Inputs(scene, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT(), rgbStatusDto10)with
		{
			RamConsent = false
		});
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.feI(), rgbWebStateDto24.Ram.NeedsConsent && rgbWebStateDto24.Ram.Name == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.jL() && rgbWebStateDto24.Devices.All((RgbWebDeviceDto d) => d.Id != _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JI()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		RgbWebStateDto rgbWebStateDto25 = RgbWebState.Build(Inputs(scene, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT(), rgbStatusDto10)with
		{
			RamConsent = true
		});
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fei(), rgbWebStateDto25.Devices.Any((RgbWebDeviceDto d) => d.Id == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JI() && d.Name == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.jL() && d.State == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.pP() && d.Fps == 0), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		rgbStatusDto10.Transports.Smbus = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT();
		rgbStatusDto10.Groups.Add(new RgbGroupDto
		{
			Id = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JI(),
			Name = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.jL(),
			Count = 1,
			Kind = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fee(),
			State = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT(),
			Anim = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lq(),
			Fps = 25,
			Leds = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Exk()
		});
		RgbWebStateDto rgbWebStateDto26 = RgbWebState.Build(Inputs(scene, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT(), rgbStatusDto10)with
		{
			RamConsent = true
		});
		string row11 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.feJ();
		rgbWebDeviceDto3 = rgbWebStateDto26.Devices.Single((RgbWebDeviceDto d) => d.Id == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JI());
		t.Check(row11, rgbWebDeviceDto3 != null && rgbWebDeviceDto3.Count == 1 && rgbWebDeviceDto3.State == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		rgbStatusDto10.Ram.Smbios = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fej();
		rgbStatusDto10.Groups.Clear();
		RgbWebStateDto rgbWebStateDto27 = RgbWebState.Build(Inputs(scene, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT(), rgbStatusDto10)with
		{
			RamConsent = false
		});
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.feK(), !rgbWebStateDto27.Ram.NeedsConsent && rgbWebStateDto27.Devices.Any((RgbWebDeviceDto d) => d.Id == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JI() && d.State == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Nu() && d.Fps == 0), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		rgbStatusDto9.Ram.Smbios = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.jV();
		bool[] array2 = new bool[2] { false, true };
		for (int j = 0; j < array2.Length; j++)
		{
			bool flag = array2[j];
			RgbWebStateDto rgbWebStateDto28 = RgbWebState.Build(Inputs(scene, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT(), rgbStatusDto9)with
			{
				RamConsent = flag
			});
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fek() + flag, rgbWebStateDto28.Ram.NeedsConsent == !flag && rgbWebStateDto28.Ram.Name == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.jl() && RgbRamClass.Supported(rgbWebStateDto28.Ram.Smbios) && !RgbRamClass.DiagnosticOnly(rgbWebStateDto28.Ram.Smbios) && (flag ? rgbWebStateDto28.Devices.Any((RgbWebDeviceDto d) => d.Id == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JI() && d.State == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.pP() && d.Fps == 0) : rgbWebStateDto28.Devices.All((RgbWebDeviceDto d) => d.Id != _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JI())), string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG(), rgbWebStateDto28.Devices.Select((RgbWebDeviceDto d) => d.Id + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CU() + d.State + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CU() + d.Fps)));
		}
		array = new string[6]
		{
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ExU(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.feL(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fel(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.feH(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.feM(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fem()
		};
		foreach (string text5 in array)
		{
			array2 = new bool[2] { false, true };
			for (int l = 0; l < array2.Length; l++)
			{
				bool ramConsent = array2[l];
				RgbStatusDto rgbStatusDto11 = RamSt(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Exu());
				rgbStatusDto11.Ram.Smbios = text5;
				RgbWebStateDto rgbWebStateDto29 = RgbWebState.Build(Inputs(scene, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT(), rgbStatusDto11)with
				{
					RamConsent = ramConsent
				});
				t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.feN() + text5 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL() + ramConsent, rgbWebStateDto29.Devices.Any((RgbWebDeviceDto d) => d.Id == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JI() && d.State == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Nu() && d.Fps == 0) && !rgbWebStateDto29.Ram.NeedsConsent && rgbWebStateDto29.Ram.Smbios == text5, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			}
		}
		RgbWebStateDto rgbWebStateDto30 = RgbWebState.Build(Inputs(scene, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT(), NvSt()));
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fen(), rgbWebStateDto30.Devices.Any((RgbWebDeviceDto d) => d.Id == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ji() && d.State == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Nu()) && rgbWebStateDto30.Zones.Gpu == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Nu(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		RgbWebStateDto rgbWebStateDto31 = RgbWebState.Build(Inputs(scene, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT(), NvSt(), AmdOwned));
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.feO(), rgbWebStateDto31.Devices.Single((RgbWebDeviceDto d) => d.Id == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ji()).State == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT() && rgbWebStateDto31.Zones.Gpu == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		RgbStatusDto rgbStatusDto12 = HelperStatus();
		rgbStatusDto12.Transports = new RgbTransportsDto
		{
			Hid = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT(),
			Smbus = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.feo(),
			Nvapi = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.km()
		};
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.feP(), RgbWebState.Build(Inputs(scene, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT(), rgbStatusDto12)).Devices.All((RgbWebDeviceDto d) => d.Id != _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ji()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		array = new string[3]
		{
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Exv(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ExW(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Exw()
		};
		foreach (string text6 in array)
		{
			RgbStatusDto rgbStatusDto13 = HelperStatus(withGpu: true);
			rgbStatusDto13.Transports = new RgbTransportsDto
			{
				Nvapi = text6
			};
			RgbWebStateDto rgbWebStateDto32 = RgbWebState.Build(Inputs(scene, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT(), rgbStatusDto13));
			RgbWebDeviceDto rgbWebDeviceDto4 = rgbWebStateDto32.Devices.Single((RgbWebDeviceDto d) => d.Id == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ji());
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fep() + text6, rgbWebDeviceDto4.State == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.My() && rgbWebDeviceDto4.Issue == text6 && rgbWebStateDto32.Devices.Where((RgbWebDeviceDto d) => d.Id != _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ji()).All((RgbWebDeviceDto d) => d.Issue == null) && JsonSerializer.Serialize(rgbWebDeviceDto4).Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.feQ() + text6 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vk()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fep() + text6 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.feq(), RgbWebState.Build(Inputs(scene, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT(), rgbStatusDto13, AmdOwned)).Devices.Single((RgbWebDeviceDto d) => d.Id == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ji()).State == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		}
		using (JsonDocument jsonDocument = JsonDocument.Parse(JsonSerializer.Serialize(rgbWebStateDto)))
		{
			JsonElement root = jsonDocument.RootElement;
			string[] source = new string[15]
			{
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CEY(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Km(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.feR(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kv(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fer(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.KX(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kx(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.feS(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fes(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.feT(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JI(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.pP(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fet(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.feU(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.feu()
			};
			string row12 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.feV();
			int num3;
			if (source.All((string k) => root.TryGetProperty(k, out var _)) && root.GetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fes()).TryGetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fev(), out var value) && root.GetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JI()).TryGetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.feW(), out value))
			{
				value = root.GetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.feT());
				if (value.ValueKind == JsonValueKind.Null)
				{
					num3 = (root.GetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.feS())[0].TryGetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.few(), out value) ? 1 : 0);
					goto IL_2470;
				}
			}
			num3 = 0;
			goto IL_2470;
			IL_2470:
			t.Check(row12, (byte)num3 != 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		}
		static RgbStatusDto NvSt()
		{
			RgbStatusDto rgbStatusDto14 = HelperStatus();
			rgbStatusDto14.Transports = new RgbTransportsDto
			{
				Hid = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT(),
				Smbus = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.feo(),
				Nvapi = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ExV()
			};
			return rgbStatusDto14;
		}
		static RgbStatusDto RamSt(string smbus)
		{
			RgbStatusDto rgbStatusDto15 = HelperStatus();
			rgbStatusDto15.Transports = new RgbTransportsDto
			{
				Hid = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT(),
				Smbus = smbus,
				Nvapi = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kw()
			};
			return rgbStatusDto15;
		}
		string? RamState(string smbus, bool consent = true, bool inGame = false)
		{
			return RgbWebState.Build(Inputs(scene, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT(), RamSt(smbus))with
			{
				RamConsent = consent,
				InGame = inGame
			}).Devices.FirstOrDefault((RgbWebDeviceDto d) => d.Id == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JI())?.State;
		}
	}

	private static RgbScene Static(string color)
	{
		RgbSceneValidator.TryParse(new RgbSceneDto
		{
			Looks = new Dictionary<string, RgbLookDto> { [_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.KE()] = new RgbLookDto
			{
				Fx = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.HT(),
				Color = color,
				Bright = 100,
				Speed = 50
			} }
		}, Now, out var scene, out var _);
		return scene;
	}

	private void Amd(RgbTest t)
	{
		string[] conflictSources = Array.Empty<string>();
		AmdWorld amdWorld = new AmdWorld();
		amdWorld.Host.SetInputs(Static(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fbw()), inGame: false, (IReadOnlyCollection<string>?)(object)conflictSources, 0L, actualGame: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EWl());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.feX(), amdWorld.Sim.CallCount == 0 && amdWorld.Factory == 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		amdWorld.Host.RequestWrite(RgbAmdWriteReason.UserChange);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fex(), amdWorld.Sim.CallCount == 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		amdWorld.Host.Detect();
		IReadOnlyList<RgbAmdDeviceView> views = amdWorld.Host.Views;
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.feY(), views.Count == 1 && views[0].Id == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FKX() && views[0].State == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EwR() && views[0].Brand == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.jI() && amdWorld.Host.Scanned && !amdWorld.Host.Scanning, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fey() + views.Count + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cut() + amdWorld.Sim.CallCount);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.feZ(), amdWorld.Writes > 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cXT() + amdWorld.Writes);
		int callCount = amdWorld.Sim.CallCount;
		amdWorld.Host.Detect();
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fez(), amdWorld.Sim.CallCount == callCount && amdWorld.Factory == 1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		amdWorld.Host.RequestWrite(RgbAmdWriteReason.UserChange);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fFA(), amdWorld.Sim.CallCount == callCount, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		amdWorld.Busy = true;
		amdWorld.Host.SetInputs(Static(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FEg()), inGame: false, (IReadOnlyCollection<string>?)(object)conflictSources, 0L, actualGame: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EWl());
		amdWorld.Host.RequestWrite(RgbAmdWriteReason.UserChange);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fFa(), amdWorld.Sim.CallCount == callCount, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		amdWorld.Busy = false;
		amdWorld.Host.Pulse();
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fFB(), amdWorld.Sim.CallCount > callCount, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		callCount = amdWorld.Sim.CallCount;
		amdWorld.Host.SetInputs(Static(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FeW()), inGame: false, (IReadOnlyCollection<string>?)(object)new string[1] { _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.hF() }, 0L, actualGame: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EWl());
		RgbAmdDeviceView rgbAmdDeviceView = amdWorld.Host.Views[0];
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fFb(), rgbAmdDeviceView.State == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ewq() && rgbAmdDeviceView.YieldSource == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.hf(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		amdWorld.Host.RequestWrite(RgbAmdWriteReason.UserChange);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fFC(), amdWorld.Sim.CallCount == callCount, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		amdWorld.Host.SetInputs(Static(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FeW()), inGame: false, (IReadOnlyCollection<string>?)(object)new string[1] { _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.hd() }, 0L, actualGame: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EWl());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fFc(), amdWorld.Host.Views[0].State == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EwR(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fFD(), amdWorld.Sim.CallCount == callCount, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		amdWorld.Clock.Advance(3000L);
		amdWorld.Host.Pulse();
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fFd(), amdWorld.Sim.CallCount > callCount, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		callCount = amdWorld.Sim.CallCount;
		amdWorld.Host.SetInputs(Static(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FeW()), inGame: false, (IReadOnlyCollection<string>?)(object)new string[1] { _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.hT() }, 0L, actualGame: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EWl());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fFE(), amdWorld.Host.Views[0].State == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ewq() && amdWorld.Sim.CallCount == callCount, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		amdWorld.Host.SetInputs(Static(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FeW()), inGame: false, (IReadOnlyCollection<string>?)(object)new string[1] { _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.hD() }, 0L, actualGame: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EWl());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fFe(), amdWorld.Host.Views[0].State == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EwR(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		callCount = amdWorld.Sim.CallCount;
		amdWorld.Host.SetInputs(Static(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.HG()), inGame: true, (IReadOnlyCollection<string>?)(object)conflictSources, 0L, actualGame: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EWl());
		amdWorld.Host.RequestWrite(RgbAmdWriteReason.AppStart);
		amdWorld.Host.RequestWrite(RgbAmdWriteReason.Permission);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fFF(), amdWorld.Sim.CallCount == callCount, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		amdWorld.Host.RequestWrite(RgbAmdWriteReason.UserChange);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fFf(), amdWorld.Sim.CallCount > callCount, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		callCount = amdWorld.Sim.CallCount;
		amdWorld.Host.RequestWrite(RgbAmdWriteReason.UserChange);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fFG(), amdWorld.Sim.CallCount == callCount, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		RgbWebStateDto rgbWebStateDto = RgbWebState.Build(Inputs(Static(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.HG()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.vL(), null, amdWorld.Host.Views.ToArray()));
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fFg(), rgbWebStateDto.Devices.Count == 1 && rgbWebStateDto.Devices[0].Id == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ji() && rgbWebStateDto.Zones.Gpu == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		amdWorld.Host.Dispose();
		AmdWorld amdWorld2 = new AmdWorld
		{
			Eligible = false
		};
		amdWorld2.Host.Detect();
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fFH(), amdWorld2.Factory == 0 && amdWorld2.Host.Scanned && amdWorld2.Host.Views.Count == 0 && amdWorld2.Sim.CallCount == 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		amdWorld2.Host.Dispose();
		AmdWorld amdWorld3 = new AmdWorld();
		amdWorld3.Host.SetInputs(Static(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fbw()), inGame: true, (IReadOnlyCollection<string>?)(object)conflictSources, 0L, actualGame: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EWl());
		amdWorld3.Host.Detect();
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fFh(), amdWorld3.Factory == 0 && amdWorld3.Sim.CallCount == 0 && !amdWorld3.Host.Detected, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		amdWorld3.Host.SetInputs(Static(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fbw()), inGame: false, (IReadOnlyCollection<string>?)(object)conflictSources, 0L, actualGame: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EWl());
		amdWorld3.Host.Pulse();
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fFI(), amdWorld3.Factory == 1 && amdWorld3.Host.Views.Count == 1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		amdWorld3.Host.Dispose();
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fFi(), !RgbAmdHost.BindParts(new object(), out RgbDeviceCaps caps, out GpuRegisterPolicy policy) && !RgbAmdHost.BindParts(null, out caps, out policy), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
	}

	private void AmdMsi(RgbTest t)
	{
		foreach (GpuAllowRow item in GpuAllowlist.Rows.Where((GpuAllowRow r) => r.Family == RgbFamily.MsiGpu && r.Bus == GpuBusType.Amd))
		{
			AmdWorld amdWorld = new AmdWorld(sapphire: false, item.Quad.ToString());
			try
			{
				amdWorld.Host.SetInputs(Static(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bDa()), inGame: false, (IReadOnlyCollection<string>?)(object)Array.Empty<string>(), 0L, actualGame: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EWl());
				amdWorld.Host.Detect();
				amdWorld.Host.RequestWrite(RgbAmdWriteReason.UserChange);
				int num = amdWorld.Sim.Calls.Count(((GpuBusKey Key, byte Addr, GpuOpKind Kind, byte Reg, byte[] Data, int ReadLen) c) => c.Kind == GpuOpKind.WriteByteData);
				RgbWebStateDto rgbWebStateDto = RgbWebState.Build(Inputs(Static(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bDa()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.vL(), null, amdWorld.Host.Views.ToArray()));
				bool flag = amdWorld.Host.Views.Count == 1 && amdWorld.Host.Views[0].State == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EwR() && amdWorld.Host.Views[0].Brand == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.La() && num == 6 && rgbWebStateDto.Devices.Count == 1 && rgbWebStateDto.Zones.Gpu == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT();
				int callCount = amdWorld.Sim.CallCount;
				amdWorld.Host.SetInputs(Static(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fbw()), inGame: false, (IReadOnlyCollection<string>?)(object)new string[1] { _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.hj() }, 0L, actualGame: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EWl());
				amdWorld.Host.RequestWrite(RgbAmdWriteReason.UserChange);
				bool flag2 = amdWorld.Host.Views.Count == 1 && amdWorld.Host.Views[0].State == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ewq() && amdWorld.Host.Views[0].YieldSource == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.hK() && amdWorld.Sim.CallCount == callCount;
				t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fFJ() + item.Quad, flag && flag2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			}
			finally
			{
				amdWorld.Host.Dispose();
			}
		}
		MsiGpuFamily.ResetSessionForTest();
	}

	private void AmdCycle(RgbTest t)
	{
		RgbSceneValidator.TryParse(new RgbSceneDto
		{
			Smooth = false,
			Looks = new Dictionary<string, RgbLookDto> { [_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.KE()] = new RgbLookDto
			{
				Fx = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Hu(),
				Color = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.HG(),
				Bright = 100,
				Speed = 50
			} }
		}, Now, out var scene, out var reason);
		AmdWorld w = new AmdWorld(sapphire: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fos());
		long epoch = new DateTimeOffset(w.Clock.UtcNow).ToUnixTimeMilliseconds() - 7000;
		string[] conflictSources = Array.Empty<string>();
		w.Host.SetInputs(scene, inGame: false, (IReadOnlyCollection<string>?)(object)conflictSources, 0L, actualGame: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EWl());
		w.Host.Detect();
		w.Host.RequestWrite(RgbAmdWriteReason.UserChange);
		int callCount = w.Sim.CallCount;
		w.Run(1000L);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fFj(), w.Sim.CallCount == callCount && w.Host.Views.Single().Anim == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lo(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.euO() + w.Sim.CallCount + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL() + callCount + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fFK() + string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG(), w.Host.Views.Select((RgbAmdDeviceView v) => v.Anim)));
		_ = w.Clock.NowMs;
		List<long> stamps = new List<long>();
		SimGpuResponder inner = w.Sim.Responders[(w.Key, 104)];
		w.Sim.Responders[(w.Key, 104)] = delegate(in GpuOp op, Span<byte> into)
		{
			if (op.IsWrite && op.Reg == 38)
			{
				stamps.Add(w.Clock.NowMs);
			}
			return inner(in op, into);
		};
		w.Host.SetInputs(scene, inGame: false, (IReadOnlyCollection<string>?)(object)conflictSources, epoch, actualGame: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EWl());
		w.Host.RequestWrite(RgbAmdWriteReason.UserChange);
		long startUtc = new DateTimeOffset(w.Clock.UtcNow).ToUnixTimeMilliseconds();
		long startMono = w.Clock.NowMs;
		w.Run(2000L, 25);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fFk(), stamps.Count >= 5 && stamps.Zip(stamps.Skip(1), (long a, long b) => b - a).All((long dt) => dt >= 250) && w.Sim.Calls.Skip(callCount).Count(((GpuBusKey Key, byte Addr, GpuOpKind Kind, byte Reg, byte[] Data, int ReadLen) c) => c.Reg == 34 && c.Kind == GpuOpKind.WriteByteData) == 1 && w.Sim.Calls.Skip(callCount).All(((GpuBusKey Key, byte Addr, GpuOpKind Kind, byte Reg, byte[] Data, int ReadLen) c) => c.Reg != 63), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fFL(), MatchesClock(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		RgbWebDeviceDto rgbWebDeviceDto = RgbWebState.Build(Inputs(scene, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.vL(), null, w.Host.Views.ToArray())).Devices.Single();
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fFl(), rgbWebDeviceDto.Anim == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lR() && rgbWebDeviceDto.Fps == 4, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		w.Busy = true;
		callCount = w.Sim.CallCount;
		w.Run(2000L);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fFM(), w.Sim.CallCount == callCount, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		w.Busy = false;
		w.Run(1000L);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fFm(), MatchesClock(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		w.Host.SetInputs(scene, inGame: false, (IReadOnlyCollection<string>?)(object)conflictSources, epoch, actualGame: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EWl());
		callCount = w.Sim.CallCount;
		w.Run(2000L);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fFN(), w.Sim.CallCount == callCount, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		w.Host.SetInputs(scene, inGame: false, (IReadOnlyCollection<string>?)(object)new string[1] { _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.hj() }, epoch, actualGame: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EWl());
		callCount = w.Sim.CallCount;
		w.Run(2000L);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fFn(), w.Sim.CallCount == callCount, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		w.Host.SetInputs(scene, inGame: false, (IReadOnlyCollection<string>?)(object)conflictSources, epoch, actualGame: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EWl());
		w.Fan.Begin();
		callCount = w.Sim.CallCount;
		w.Run(12000L);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fFO(), w.Sim.CallCount == callCount, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		w.Fan.InFlight = false;
		w.Fan.LoopActive = false;
		w.Run(1000L);
		w.Clock.UtcNow = w.Clock.UtcNow.AddHours(1.0);
		w.Run(1000L);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fFo(), MatchesClock(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		w.Host.OnResume();
		callCount = w.Sim.CallCount;
		w.Run(2000L);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fFP(), w.Sim.CallCount == callCount, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		w.Run(2000L);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fFp(), MatchesClock(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		w.Host.SetInputs(Static(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FPA()), inGame: false, (IReadOnlyCollection<string>?)(object)conflictSources, epoch, actualGame: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EWl());
		w.Host.RequestWrite(RgbAmdWriteReason.UserChange);
		callCount = w.Sim.CallCount;
		w.Run(1000L);
		Rgb8[] array = new Rgb8[1];
		RgbRenderer.Render(Static(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FPA()), new RgbLedPoint[1]
		{
			new RgbLedPoint(RgbGroup.Gpu, 0.0, 0.0, 0)
		}, 0.0, premiumAllowed: false, array, snapshot: false);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fFQ(), Colour().SequenceEqual(new byte[3]
		{
			array[0].R,
			array[0].G,
			array[0].B
		}) && w.Sim.CallCount == callCount, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		RgbSceneDto rgbSceneDto = scene.ToDto();
		rgbSceneDto.On = false;
		RgbSceneValidator.TryParse(rgbSceneDto, Now, out var scene2, out reason);
		w.Host.SetInputs(scene2, inGame: false, (IReadOnlyCollection<string>?)(object)conflictSources, epoch, actualGame: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EWl());
		w.Host.RequestWrite(RgbAmdWriteReason.UserChange);
		callCount = w.Sim.CallCount;
		w.Run(1000L);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fFq(), w.Sim.CallCount == callCount && w.Sim.Calls.Last(((GpuBusKey Key, byte Addr, GpuOpKind Kind, byte Reg, byte[] Data, int ReadLen) c) => c.Reg == 34).Data[0] == 1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		w.Host.SetInputs(scene, inGame: false, (IReadOnlyCollection<string>?)(object)conflictSources, epoch, actualGame: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EWl());
		w.Host.RequestWrite(RgbAmdWriteReason.UserChange);
		w.Run(1000L);
		callCount = w.Sim.CallCount;
		w.Sim.Responders[(w.Key, 104)] = delegate(in GpuOp op, Span<byte> into)
		{
			w.Clock.Advance(60L);
			return inner(in op, into);
		};
		w.Run(1000L);
		int callCount2 = w.Sim.CallCount;
		w.Run(70000L);
		w.Host.Rescan();
		w.Host.RequestWrite(RgbAmdWriteReason.UserChange);
		w.Run(5000L);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fFR(), callCount2 == callCount + 1 && w.Sim.CallCount == callCount2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		rgbWebDeviceDto = RgbWebState.Build(Inputs(scene, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.vL(), null, w.Host.Views.ToArray())).Devices.Single();
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fFr(), rgbWebDeviceDto.State == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.My() && rgbWebDeviceDto.Issue == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ewr(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		w.Host.Dispose();
		AmdWorld amdWorld = new AmdWorld();
		amdWorld.Host.SetInputs(scene, inGame: false, (IReadOnlyCollection<string>?)(object)conflictSources, epoch, actualGame: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EWl());
		amdWorld.Host.Detect();
		amdWorld.Host.RequestWrite(RgbAmdWriteReason.UserChange);
		callCount = amdWorld.Sim.CallCount;
		amdWorld.Run(3000L);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fFS(), amdWorld.Sim.CallCount == callCount && amdWorld.Host.Views.Single().Anim == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lo(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		amdWorld.Host.Dispose();
		AmdWorld amdWorld2 = new AmdWorld(sapphire: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fos());
		amdWorld2.Host.SetInputs(scene, inGame: false, (IReadOnlyCollection<string>?)(object)conflictSources, epoch, actualGame: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EWl());
		amdWorld2.Host.Detect();
		callCount = amdWorld2.Sim.CallCount;
		amdWorld2.Sim.StatusAt[callCount + 1] = -1;
		amdWorld2.Host.RequestWrite(RgbAmdWriteReason.UserChange);
		amdWorld2.Run(10000L);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fFs(), amdWorld2.Sim.CallCount == callCount + 1 && amdWorld2.Host.Views.Single().Issue == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ewr(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		amdWorld2.Host.OnResume();
		amdWorld2.Run(5000L);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fFT(), amdWorld2.Sim.CallCount == callCount + 1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		amdWorld2.Host.Dispose();
		AmdWorld mid = new AmdWorld(sapphire: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fos());
		mid.Host.SetInputs(scene, inGame: false, (IReadOnlyCollection<string>?)(object)conflictSources, epoch, actualGame: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EWl());
		mid.Host.Detect();
		SimGpuResponder response = mid.Sim.Responders[(mid.Key, 104)];
		mid.Sim.Responders[(mid.Key, 104)] = delegate(in GpuOp op, Span<byte> into)
		{
			int result = response(in op, into);
			mid.Fan.Begin();
			return result;
		};
		callCount = mid.Sim.CallCount;
		mid.Host.RequestWrite(RgbAmdWriteReason.UserChange);
		mid.Run(5000L);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fFt(), mid.Sim.CallCount == callCount + 1 && mid.CallsDuringFan == 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		mid.Sim.Responders[(mid.Key, 104)] = response;
		mid.Fan.InFlight = false;
		mid.Fan.LoopActive = false;
		mid.Run(2000L);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fFU(), (from c in mid.Sim.Calls.Skip(callCount + 1)
			where c.Kind == GpuOpKind.WriteByteData
			select c.Reg).Take(6).SequenceEqual(new byte[6] { 54, 34, 38, 48, 49, 50 }) && mid.Host.Views.Single().Issue == null, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		mid.Host.Dispose();
		foreach (GpuAllowRow item in GpuAllowlist.Rows.Where((GpuAllowRow r) => r.Family == RgbFamily.MsiGpu && r.Bus == GpuBusType.Amd))
		{
			AmdWorld amdWorld3 = new AmdWorld(sapphire: false, item.Quad.ToString());
			amdWorld3.Host.SetInputs(scene, inGame: false, (IReadOnlyCollection<string>?)(object)conflictSources, epoch, actualGame: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EWl());
			amdWorld3.Host.Detect();
			amdWorld3.Host.RequestWrite(RgbAmdWriteReason.UserChange);
			int callCount3 = amdWorld3.Sim.CallCount;
			amdWorld3.Run(1500L);
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fFu() + item.Quad, amdWorld3.Sim.CallCount > callCount3 && amdWorld3.Host.Views.Single().Fps == 4 && amdWorld3.Host.Views.Single().Issue == null && amdWorld3.Sim.Calls.All(((GpuBusKey Key, byte Addr, GpuOpKind Kind, byte Reg, byte[] Data, int ReadLen) c) => c.Reg != 63), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			amdWorld3.Host.Dispose();
		}
		AmdWorld effects = new AmdWorld(sapphire: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fos());
		effects.Host.Detect();
		string[] array2 = new string[4]
		{
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ht(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.HU(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Hu(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.HV()
		};
		foreach (string text in array2)
		{
			RgbSceneDto rgbSceneDto2 = scene.ToDto();
			rgbSceneDto2.Looks[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.KE()].Fx = text;
			RgbSceneValidator.TryParse(rgbSceneDto2, Now, out var scene3, out reason);
			effects.Host.SetInputs(scene3, inGame: false, (IReadOnlyCollection<string>?)(object)conflictSources, epoch, actualGame: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EWl());
			effects.Host.SetAudio(new RgbAudio(1.0, 1.0, 1.0, 1.0, 1.0));
			effects.Host.RequestWrite(RgbAmdWriteReason.UserChange);
			effects.Run(300L);
			int callCount4 = effects.Sim.CallCount;
			effects.Run(1500L);
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fFV() + text, effects.Sim.CallCount > callCount4 && effects.Host.Views.Single().Anim == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lR(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		}
		RgbSceneDto rgbSceneDto3 = Static(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bDa()).ToDto();
		RgbSceneDto rgbSceneDto4 = scene.ToDto();
		rgbSceneDto4.Looks[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.KE()].Fx = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.HV();
		RgbSceneValidator.TryParse(rgbSceneDto4, Now, out var scene4, out reason);
		effects.Host.SetInputs(scene4, inGame: false, (IReadOnlyCollection<string>?)(object)conflictSources, epoch, actualGame: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EWl());
		effects.Host.SetAudio(new RgbAudio(1.0, 1.0, 1.0, 1.0, 1.0));
		effects.Run(300L);
		byte[] first = LastRgb();
		effects.Run(900L);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fFv(), !first.SequenceEqual(LastRgb()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		rgbSceneDto3.Prem = new RgbPremDto
		{
			Active = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GB(),
			Bright = 100
		};
		RgbSceneValidator.TryParse(rgbSceneDto3, Now, out var scene5, out reason);
		effects.Host.SetInputs(scene5, inGame: false, (IReadOnlyCollection<string>?)(object)conflictSources, epoch, actualGame: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EWl());
		effects.Host.RequestWrite(RgbAmdWriteReason.UserChange);
		effects.Run(1500L);
		callCount = effects.Sim.CallCount;
		effects.Run(1500L);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fFW(), effects.Sim.CallCount > callCount && effects.Host.Views.Single().Anim == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lR(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		effects.Host.SetInputs(scene5, inGame: false, (IReadOnlyCollection<string>?)(object)conflictSources, epoch, actualGame: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EWl());
		effects.Host.RequestWrite(RgbAmdWriteReason.Permission);
		effects.Run(1000L);
		callCount = effects.Sim.CallCount;
		effects.Run(1500L);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fFw(), effects.Sim.CallCount == callCount && effects.Host.Views.Single().Anim == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.HT(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		effects.Host.Dispose();
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fFX(), AmdCycleSync.NextDue(1000L, 1060L) == 1310, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fFx(), AmdCycleSync.NextDue(1000L, 1100L) == 1500, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fFY(), AmdCycleSync.WaitMs(1060L, 1250L) == 190, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fFy(), AmdCycleSync.WaitMs(1314L, AmdCycleSync.NextDue(1000L, 1064L)) == 6, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fFZ(), AmdCycleSync.WaitMs(1400L, 1250L) == 1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		AmdWorld amdWorld4 = new AmdWorld(sapphire: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fFz());
		amdWorld4.Host.Detect();
		array2 = new string[2]
		{
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Hu(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ht()
		};
		foreach (string text2 in array2)
		{
			RgbSceneDto rgbSceneDto5 = scene.ToDto();
			rgbSceneDto5.Looks[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ji()] = new RgbLookDto
			{
				Fx = text2,
				Color = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.HG(),
				Bright = 100,
				Speed = 50
			};
			RgbSceneValidator.TryParse(rgbSceneDto5, Now, out var scene6, out reason);
			amdWorld4.Host.SetInputs(scene6, inGame: false, (IReadOnlyCollection<string>?)(object)conflictSources, epoch, actualGame: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EWl());
			amdWorld4.Host.RequestWrite(RgbAmdWriteReason.UserChange);
			callCount = amdWorld4.Sim.CallCount;
			amdWorld4.Run(3000L);
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ffA() + text2, amdWorld4.Sim.CallCount == callCount && amdWorld4.Host.Views.Single().Anim == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lo() && amdWorld4.Sim.Calls.Last(((GpuBusKey Key, byte Addr, GpuOpKind Kind, byte Reg, byte[] Data, int ReadLen) c) => c.Reg == 34).Data[0] == ((text2 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Hu()) ? 7 : 4), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ffa() + text2, amdWorld4.Sim.Calls.All(((GpuBusKey Key, byte Addr, GpuOpKind Kind, byte Reg, byte[] Data, int ReadLen) c) => c.Reg != 63), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ffB() + text2, AmdCycleSync.SceneEligible(scene5, premium: true), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		}
		amdWorld4.Host.SetInputs(scene, inGame: false, (IReadOnlyCollection<string>?)(object)conflictSources, epoch, actualGame: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EWl());
		amdWorld4.Host.RequestWrite(RgbAmdWriteReason.UserChange);
		callCount = amdWorld4.Sim.CallCount;
		amdWorld4.Run(1500L);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ffb(), amdWorld4.Sim.CallCount > callCount && amdWorld4.Host.Views.Single().Fps == 4, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		amdWorld4.Host.Dispose();
		byte[] Colour()
		{
			return new byte[3] { 48, 49, 50 }.Select((byte r) => w.Sim.Calls.Last(((GpuBusKey Key, byte Addr, GpuOpKind Kind, byte Reg, byte[] Data, int ReadLen) c) => c.Reg == r).Data[0]).ToArray();
		}
		byte[] LastRgb()
		{
			return new byte[3] { 48, 49, 50 }.Select((byte r) => effects.Sim.Calls.Last(((GpuBusKey Key, byte Addr, GpuOpKind Kind, byte Reg, byte[] Data, int ReadLen) c) => c.Reg == r).Data[0]).ToArray();
		}
		bool MatchesClock()
		{
			Rgb8[] array3 = new Rgb8[1];
			double t2 = (double)(startUtc - epoch + stamps.Last() - startMono) / 1000.0;
			RgbRenderer.Render(scene, new RgbLedPoint[1]
			{
				new RgbLedPoint(RgbGroup.Gpu, 0.0, 0.0, 0)
			}, t2, premiumAllowed: false, array3, snapshot: false);
			return Colour().SequenceEqual(new byte[3]
			{
				array3[0].R,
				array3[0].G,
				array3[0].B
			});
		}
	}

	private static void AmdDiagnostics(RgbTest t)
	{
		AmdWorld amdWorld = new AmdWorld(sapphire: true);
		try
		{
			string prefix = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ffC();
			int num = RgbSelftestRunner.Capture.Count(prefix);
			amdWorld.Host.SetInputs(Static(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bDa()), inGame: false, (IReadOnlyCollection<string>?)(object)Array.Empty<string>(), 0L, actualGame: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EWl());
			amdWorld.Host.Detect();
			int callCount = amdWorld.Sim.CallCount;
			amdWorld.Busy = true;
			for (int i = 0; i < 100; i++)
			{
				amdWorld.Host.RequestWrite(RgbAmdWriteReason.AppStart);
			}
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ffc(), amdWorld.Sim.CallCount == callCount && RgbSelftestRunner.Capture.Count(prefix) == num + 1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			amdWorld.Clock.Advance(1234L);
			amdWorld.Busy = false;
			amdWorld.Host.Pulse();
			string text = RgbSelftestRunner.Capture.Lines.Last((string l) => l.Contains(prefix, StringComparison.Ordinal));
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ffD(), amdWorld.Sim.CallCount == callCount + 5 && text.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ffd(), StringComparison.Ordinal) && text.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ffE(), StringComparison.Ordinal) && text.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ffe(), StringComparison.Ordinal) && text.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ffF(), StringComparison.Ordinal), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			callCount = amdWorld.Sim.CallCount;
			for (int j = 0; j < 20; j++)
			{
				amdWorld.Clock.Advance(1000L);
				amdWorld.Busy = true;
				amdWorld.Host.RequestWrite(RgbAmdWriteReason.AppStart);
				amdWorld.Busy = false;
				amdWorld.Host.Pulse();
			}
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fff(), amdWorld.Sim.CallCount == callCount && RgbSelftestRunner.Capture.Count(prefix) == num + 2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			amdWorld.Clock.Advance(60000L);
			amdWorld.Busy = true;
			amdWorld.Host.RequestWrite(RgbAmdWriteReason.UserChange);
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ffG(), RgbSelftestRunner.Capture.Count(prefix) == num + 3 && RgbSelftestRunner.Capture.Lines.Last((string l) => l.Contains(prefix, StringComparison.Ordinal)).Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ffg(), StringComparison.Ordinal), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		}
		finally
		{
			amdWorld.Host.Dispose();
		}
	}

	private void AmdRecovery(RgbTest t)
	{
		int count = RgbSelftestRunner.Capture.Lines.Count;
		string[] conflictSources = Array.Empty<string>();
		AmdWorld amdWorld = new AmdWorld(sapphire: true);
		amdWorld.Sim.StatusAt[1] = -1;
		amdWorld.Host.SetInputs(Static(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fbw()), inGame: false, (IReadOnlyCollection<string>?)(object)conflictSources, 0L, actualGame: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EWl());
		amdWorld.Host.RequestWrite(RgbAmdWriteReason.AppStart);
		amdWorld.Host.Detect();
		RgbWebDeviceDto rgbWebDeviceDto = RgbWebState.Build(Inputs(Static(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fbw()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT(), null, amdWorld.Host.Views.ToArray())).Devices.Single((RgbWebDeviceDto d) => d.Id == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ji());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ffH(), rgbWebDeviceDto.State == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.My() && rgbWebDeviceDto.Count == 1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ffh(), amdWorld.Sim.Calls.All(((GpuBusKey Key, byte Addr, GpuOpKind Kind, byte Reg, byte[] Data, int ReadLen) c) => c.Kind == GpuOpKind.ReadByteData), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		amdWorld.Busy = true;
		amdWorld.Run(4000L);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ffI(), amdWorld.Factory == 1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		amdWorld.Busy = false;
		amdWorld.Host.SetInputs(Static(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fbw()), inGame: true, (IReadOnlyCollection<string>?)(object)conflictSources, 0L, actualGame: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EWl());
		amdWorld.Run(4000L);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ffi(), amdWorld.Factory == 1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		amdWorld.Host.SetInputs(Static(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fbw()), inGame: false, (IReadOnlyCollection<string>?)(object)new string[1] { _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.hT() }, 0L, actualGame: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EWl());
		amdWorld.Run(4000L);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ffJ(), amdWorld.Factory == 1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		amdWorld.Host.SetInputs(Static(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fbw()), inGame: false, (IReadOnlyCollection<string>?)(object)conflictSources, 0L, actualGame: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EWl());
		amdWorld.Fan.Begin();
		amdWorld.Run(4000L);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ffj(), amdWorld.Factory == 1 && amdWorld.CallsDuringFan == 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		amdWorld.Fan.End(amdWorld.Clock.NowMs);
		amdWorld.Run(1000L);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ffK(), amdWorld.Factory == 2 && amdWorld.Host.Views[0].State == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EwR() && amdWorld.Sim.Calls.Any(((GpuBusKey Key, byte Addr, GpuOpKind Kind, byte Reg, byte[] Data, int ReadLen) c) => c.Kind == GpuOpKind.WriteByteData && c.Reg == 26 && c.Data[0] == byte.MaxValue), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		string[] recoveryLogs = RgbSelftestRunner.Capture.Lines.Skip(count).ToArray();
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ffk(), new string[4]
		{
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EwH(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ewg(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EwI(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ewh()
		}.All((string reason) => recoveryLogs.Count((string l) => l.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ghz() + reason, StringComparison.Ordinal)) == 1) && recoveryLogs.Any((string l) => l.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ghy(), StringComparison.Ordinal)) && recoveryLogs.Any((string l) => l.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ghZ(), StringComparison.Ordinal)), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		int callCount = amdWorld.Sim.CallCount;
		amdWorld.Host.Rescan();
		amdWorld.Run(5000L);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ffL(), amdWorld.Sim.CallCount == callCount && amdWorld.Factory == 2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		amdWorld.Host.Dispose();
		AmdWorld amdWorld2 = new AmdWorld(sapphire: true);
		amdWorld2.Sim.Responders[(amdWorld2.Key, 40)] = delegate
		{
			return -1;
		};
		amdWorld2.Host.Detect();
		amdWorld2.Run(5000L);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ffl(), amdWorld2.Factory == 2 && amdWorld2.Sim.CallCount == 2 && amdWorld2.Host.Views[0].State == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dQ(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		amdWorld2.Host.Rescan();
		amdWorld2.Run(10000L);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ffM(), amdWorld2.Factory == 2 && amdWorld2.Sim.CallCount == 2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		amdWorld2.Run(RecoveryWait());
		amdWorld2.Host.Rescan();
		amdWorld2.Run(4000L);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ffm(), amdWorld2.Factory == 3 && amdWorld2.Sim.CallCount == 3, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		amdWorld2.Run(RecoveryWait());
		amdWorld2.Host.Rescan();
		amdWorld2.Run(4000L);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ffN(), amdWorld2.Factory == 4 && amdWorld2.Sim.CallCount == 4, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		amdWorld2.Run(RecoveryWait());
		amdWorld2.Host.Rescan();
		amdWorld2.Run(4000L);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ffn(), amdWorld2.Factory == 4 && amdWorld2.Sim.CallCount == 4, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		amdWorld2.Host.Dispose();
		AmdWorld amdWorld3 = new AmdWorld(sapphire: true);
		amdWorld3.Sim.SetRegisters(amdWorld3.Key, 40)[16] = byte.MaxValue;
		amdWorld3.Host.Detect();
		amdWorld3.Run(5000L);
		amdWorld3.Host.Rescan();
		amdWorld3.Run(5000L);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ffO(), amdWorld3.Factory == 1 && amdWorld3.Sim.Calls.All(((GpuBusKey Key, byte Addr, GpuOpKind Kind, byte Reg, byte[] Data, int ReadLen) x) => x.Kind == GpuOpKind.ReadByteData), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		amdWorld3.Host.Dispose();
		static int RecoveryWait()
		{
			return 61000;
		}
	}

	private static void SapphireSource(RgbTest t)
	{
		RgbSettings rgbSettings = JsonSerializer.Deserialize<RgbSettings>(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ffo());
		RgbSettings rgbSettings2 = JsonSerializer.Deserialize<RgbSettings>(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ffP());
		string text = JsonSerializer.Serialize(rgbSettings2);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ffp(), rgbSettings.SapphireIntent == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EWl() && text.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ffQ()) && JsonSerializer.Deserialize<RgbSettings>(text).SapphireSource == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EWN(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		RgbSettings rgbSettings3 = JsonSerializer.Deserialize<RgbSettings>(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ffq());
		RgbSettings rgbSettings4 = JsonSerializer.Deserialize<RgbSettings>(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ffR());
		RgbSettings rgbSettings5 = JsonSerializer.Deserialize<RgbSettings>(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ffr());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ffS(), rgbSettings3.SapphireIntent == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EWl(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ffs(), rgbSettings4.SapphireIntent == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dfg() && JsonSerializer.Deserialize<RgbSettings>(JsonSerializer.Serialize(rgbSettings4)).SapphireIntent == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dfg(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ffT(), rgbSettings2.SapphireIntent == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EWN() && rgbSettings5.SapphireIntent == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EWl(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		World world = new World();
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fft(), !world.Hub.SetSapphireSource(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uh()) && !world.Hub.SetSapphireSource(null) && !world.Settings.Rgb.Configured, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		world.Hub.SetSapphireSource(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EWN());
		world.Clock.Advance(1001L);
		world.Hub.Step();
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ffU(), world.Settings.Rgb.Configured && world.Saves == 1 && world.Settings.Rgb.SapphireSourceSelected && world.Hub.BuildWebState().SapphireSource == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EWN(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		world.Hub.SetSapphireSource(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dfg());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ffu(), world.Settings.Rgb.SapphireIntent == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dfg() && world.Hub.BuildWebState().SapphireSource == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dfg(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		world.Hub.Dispose();
		string[] conflictSources = Array.Empty<string>();
		RgbScene scene = Static(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fbw());
		AmdWorld amdWorld = new AmdWorld(sapphire: true);
		amdWorld.SapphireRegisters[15] = 1;
		amdWorld.Host.SetInputs(scene, inGame: false, (IReadOnlyCollection<string>?)(object)conflictSources, 0L, actualGame: false, rgbSettings3.SapphireIntent);
		amdWorld.Host.Detect();
		int callCount = amdWorld.Sim.CallCount;
		string helper = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT();
		RgbStatusDto st = HelperStatus();
		RgbAmdDeviceView[] amd = new RgbAmdDeviceView[1] { amdWorld.Host.Views[0] };
		RgbWebStateDto rgbWebStateDto = RgbWebState.Build(Inputs(scene, helper, st, amd)with
		{
			SapphireSource = rgbSettings3.SapphireIntent
		});
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ffV(), rgbWebStateDto.SapphireSource == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EWN() && rgbWebStateDto.SapphireSourceStatus == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.nY() && amdWorld.Sim.CallCount == callCount, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		amdWorld.Host.RequestWrite(RgbAmdWriteReason.AppStart);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ffv(), amdWorld.Sim.CallCount == callCount + 1 && amdWorld.Sim.Calls.Last().Reg == 15 && amdWorld.Sim.Calls.Last().Data.SequenceEqual(new byte[1] { 1 }), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		string helper2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT();
		RgbStatusDto st2 = HelperStatus();
		RgbAmdDeviceView[] amd2 = new RgbAmdDeviceView[1] { amdWorld.Host.Views[0] };
		rgbWebStateDto = RgbWebState.Build(Inputs(scene, helper2, st2, amd2)with
		{
			SapphireSource = rgbSettings3.SapphireIntent
		});
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ffW(), rgbWebStateDto.SapphireSource == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EWN() && rgbWebStateDto.SapphireSourceStatus == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dsy(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		callCount = amdWorld.Sim.CallCount;
		amdWorld.SapphireRegisters[15] = 0;
		amdWorld.Run(61000L, 1000);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ffw(), amdWorld.SapphireRegisters[15] == 1 && amdWorld.Sim.CallCount == callCount + 1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		callCount = amdWorld.Sim.CallCount;
		amdWorld.Host.OnResume();
		amdWorld.Run(3500L, 250);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ffX(), amdWorld.Sim.CallCount == callCount + 1 && amdWorld.Sim.Calls.Last().Reg == 15 && amdWorld.Sim.Calls.Last().Data.SequenceEqual(new byte[1] { 1 }), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		amdWorld.Host.SetInputs(scene, inGame: false, (IReadOnlyCollection<string>?)(object)conflictSources, 0L, actualGame: false, rgbSettings4.SapphireIntent);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ffx(), amdWorld.Host.Views[0].ControlSource == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dfg() && amdWorld.Host.Views[0].SourceStatus == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dsy() && amdWorld.SapphireRegisters[15] == 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		amdWorld.Host.Dispose();
		AmdWorld amdWorld2 = new AmdWorld(sapphire: true);
		amdWorld2.SapphireRegisters[15] = 1;
		amdWorld2.Host.SetInputs(scene, inGame: false, (IReadOnlyCollection<string>?)(object)conflictSources, 0L, actualGame: false, rgbSettings3.SapphireIntent);
		amdWorld2.Host.Detect();
		callCount = amdWorld2.Sim.CallCount;
		amdWorld2.Fan.Begin();
		amdWorld2.Host.RequestWrite(RgbAmdWriteReason.AppStart);
		amdWorld2.Run(15000L, 250);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ffY(), amdWorld2.Sim.CallCount == callCount && amdWorld2.CallsDuringFan == 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		amdWorld2.Fan.End(amdWorld2.Clock.NowMs);
		amdWorld2.Run(1000L, 250);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ffy(), amdWorld2.Sim.CallCount == callCount + 1 && amdWorld2.Sim.Calls.Last().Reg == 15 && amdWorld2.Sim.Calls.Last().Data.SequenceEqual(new byte[1] { 1 }), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		amdWorld2.Host.Dispose();
		AmdWorld amdWorld3 = new AmdWorld(sapphire: true);
		amdWorld3.Host.SetInputs(scene, inGame: false, (IReadOnlyCollection<string>?)(object)conflictSources, 0L, actualGame: false, rgbSettings.SapphireIntent);
		amdWorld3.Host.Detect();
		callCount = amdWorld3.Sim.CallCount;
		amdWorld3.Host.RequestWrite(RgbAmdWriteReason.AppStart);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ffZ(), amdWorld3.Sim.CallCount == callCount + 5 && amdWorld3.Host.Views[0].ControlSource == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dfg() && amdWorld3.SapphireRegisters[15] == 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		amdWorld3.Host.Dispose();
		AmdWorld amdWorld4 = new AmdWorld(sapphire: true);
		amdWorld4.Host.SetInputs(scene, inGame: false, (IReadOnlyCollection<string>?)(object)conflictSources, 0L, actualGame: false, rgbSettings2.SapphireSource);
		amdWorld4.Host.Detect();
		int callCount2 = amdWorld4.Sim.CallCount;
		amdWorld4.Host.Pulse();
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ffz(), amdWorld4.Sim.CallCount == callCount2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		amdWorld4.Host.RequestWrite(RgbAmdWriteReason.AppStart);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fGA(), amdWorld4.Sim.CallCount == callCount2 + 1 && amdWorld4.Sim.Calls.Last().Reg == 15 && amdWorld4.Sim.Calls.Last().Data.SequenceEqual(new byte[1] { 1 }) && amdWorld4.Host.Views[0].ControlSource == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EWN() && amdWorld4.Host.Views[0].SourceStatus == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dsy(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		callCount2 = amdWorld4.Sim.CallCount;
		amdWorld4.Clock.Advance(59000L);
		amdWorld4.Host.Pulse();
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fGa(), amdWorld4.Sim.CallCount == callCount2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		amdWorld4.SapphireRegisters[15] = 0;
		amdWorld4.Clock.Advance(1000L);
		amdWorld4.Host.Pulse();
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fGB(), amdWorld4.Sim.CallCount == callCount2 + 1 && amdWorld4.SapphireRegisters[15] == 1 && amdWorld4.Sim.Calls.Last().Kind == GpuOpKind.WriteByteData && amdWorld4.Sim.Calls.Last().Reg == 15, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		callCount2 = amdWorld4.Sim.CallCount;
		amdWorld4.Busy = true;
		amdWorld4.Clock.Advance(61000L);
		amdWorld4.Host.Pulse();
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fGb(), amdWorld4.Sim.CallCount == callCount2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		amdWorld4.Busy = false;
		amdWorld4.Host.SetInputs(scene, inGame: false, (IReadOnlyCollection<string>?)(object)conflictSources, 0L, actualGame: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EWN());
		amdWorld4.Host.Pulse();
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fGC(), amdWorld4.Sim.CallCount == callCount2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		amdWorld4.Host.SetInputs(scene, inGame: false, (IReadOnlyCollection<string>?)(object)new string[1] { _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.hT() }, 0L, actualGame: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EWN());
		amdWorld4.Host.Pulse();
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fGc(), amdWorld4.Sim.CallCount == callCount2 && amdWorld4.Host.Views[0].SourceStatus == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ewq(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		amdWorld4.Host.SetInputs(scene, inGame: false, (IReadOnlyCollection<string>?)(object)conflictSources, 0L, actualGame: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EWN());
		amdWorld4.Fan.Begin();
		amdWorld4.Run(15000L, 250);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fGD(), amdWorld4.Sim.CallCount == callCount2 && amdWorld4.CallsDuringFan == 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		amdWorld4.Fan.End(amdWorld4.Clock.NowMs);
		amdWorld4.Run(1000L, 250);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fGd(), amdWorld4.Sim.CallCount == callCount2 + 1 && amdWorld4.Host.Views[0].SourceStatus == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dsy(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		callCount2 = amdWorld4.Sim.CallCount;
		amdWorld4.Host.OnResume();
		amdWorld4.Run(3500L, 250);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fGE(), amdWorld4.Sim.CallCount == callCount2 + 1 && amdWorld4.Sim.Calls.Last().Reg == 15, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		callCount2 = amdWorld4.Sim.CallCount;
		amdWorld4.Host.SetInputs(scene, inGame: false, (IReadOnlyCollection<string>?)(object)conflictSources, 0L, actualGame: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dfg());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fGe(), amdWorld4.Sim.CallCount == callCount2 + 5 && (from c in amdWorld4.Sim.Calls.Skip(callCount2)
			select c.Reg).SequenceEqual(new byte[5] { 15, 16, 26, 27, 28 }) && amdWorld4.Host.Views[0].ControlSource == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dfg() && amdWorld4.Host.Views[0].SourceStatus == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dsy(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		callCount2 = amdWorld4.Sim.CallCount;
		amdWorld4.Run(61000L, 1000);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fGF(), amdWorld4.Sim.CallCount == callCount2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		amdWorld4.Host.Dispose();
		AmdWorld amdWorld5 = new AmdWorld(sapphire: true);
		amdWorld5.Host.SetInputs(scene, inGame: false, (IReadOnlyCollection<string>?)(object)conflictSources, 0L, actualGame: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EWN());
		amdWorld5.Host.Detect();
		callCount2 = amdWorld5.Sim.CallCount;
		amdWorld5.Sim.StatusAt[callCount2 + 1] = -1;
		amdWorld5.Host.RequestWrite(RgbAmdWriteReason.AppStart);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fGf(), amdWorld5.Host.Views[0].SourceStatus == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.My(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		amdWorld5.Run(4000L, 250);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fGG(), amdWorld5.Factory == 2 && amdWorld5.Host.Views[0].SourceStatus == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dsy() && (from c in amdWorld5.Sim.Calls.Skip(callCount2)
			where c.Kind == GpuOpKind.WriteByteData
			select c).All(((GpuBusKey Key, byte Addr, GpuOpKind Kind, byte Reg, byte[] Data, int ReadLen) c) => c.Reg == 15 && c.Data.SequenceEqual(new byte[1] { 1 })), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		amdWorld5.Host.Dispose();
		AmdWorld amdWorld6 = new AmdWorld();
		amdWorld6.Host.SetInputs(scene, inGame: false, (IReadOnlyCollection<string>?)(object)conflictSources, 0L, actualGame: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EWN());
		amdWorld6.Host.Detect();
		amdWorld6.Host.RequestWrite(RgbAmdWriteReason.AppStart);
		callCount2 = amdWorld6.Sim.CallCount;
		amdWorld6.Run(61000L, 1000);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fGg(), amdWorld6.Host.Views.All((RgbAmdDeviceView v) => v.ControlSource == null) && amdWorld6.Sim.CallCount == callCount2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		amdWorld6.Host.Dispose();
	}

	private static RgbScene PremStatic(string color)
	{
		return RgbSceneBuilder.SceneOf(new RgbSettings
		{
			Scene = new RgbSceneDto
			{
				Looks = new Dictionary<string, RgbLookDto> { [_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.KE()] = new RgbLookDto
				{
					Fx = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.HT(),
					Color = color,
					Bright = 100,
					Speed = 50
				} },
				Prem = new RgbPremDto
				{
					Active = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gp(),
					Bright = 80,
					Cfg = new Dictionary<string, RgbPremCfgDto> { [_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gp()] = new RgbPremCfgDto
					{
						Speed = 70,
						Dir = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kT()
					} }
				}
			}
		});
	}

	private void AmdFan(RgbTest t)
	{
		string[] conflictSources = Array.Empty<string>();
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fGH(), GpuFanCurveService.FanCommandWithin(1, -4611686018427387904L, 1000L, 500), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fGh(), GpuFanCurveService.FanCommandWithin(0, 1000L, 1499L, 500) && !GpuFanCurveService.FanCommandWithin(0, 1000L, 1500L, 500), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fGI(), !GpuFanCurveService.FanCommandWithin(0, -4611686018427387904L, 5L, 500), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		AmdWorld amdWorld = new AmdWorld();
		amdWorld.Host.SetInputs(Static(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fbw()), inGame: false, (IReadOnlyCollection<string>?)(object)conflictSources, 0L, actualGame: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EWl());
		amdWorld.Host.Detect();
		amdWorld.Host.RequestWrite(RgbAmdWriteReason.UserChange);
		long nowMs = amdWorld.Clock.NowMs;
		amdWorld.Fan.Loop(nowMs + 3000 - 100, 3000L, 60L);
		int publishes = amdWorld.Host.Publishes;
		int writes = amdWorld.Writes;
		amdWorld.Host.OnResume();
		amdWorld.Run(2950L);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fGi(), amdWorld.Host.Publishes == publishes && amdWorld.Writes == writes, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		amdWorld.Run(450L);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fGJ(), amdWorld.Host.Publishes == publishes && amdWorld.Writes == writes, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		amdWorld.Run(1600L);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fGj(), amdWorld.Fan.LoopActive && amdWorld.Host.Publishes == publishes + 1 && amdWorld.Writes > writes, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fGK() + (amdWorld.Host.Publishes - publishes) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BJY() + (amdWorld.Writes - writes));
		amdWorld.Run(10000L);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fGk(), amdWorld.Host.Publishes == publishes + 1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fGL(), amdWorld.CallsDuringFan == 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.euO() + amdWorld.CallsDuringFan);
		amdWorld.Host.Dispose();
		AmdWorld amdWorld2 = new AmdWorld();
		RgbScene rgbScene = PremStatic(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FIC());
		amdWorld2.Host.SetInputs(rgbScene, inGame: false, (IReadOnlyCollection<string>?)(object)conflictSources, 0L, actualGame: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EWl());
		amdWorld2.Host.Detect();
		amdWorld2.Host.RequestWrite(RgbAmdWriteReason.UserChange);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fGl(), rgbScene.PremActive == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gp() && amdWorld2.Writes > 0 && !ContainsLed(amdWorld2.LastWrite, 31, 224, 168), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cWW() + Convert.ToHexString(amdWorld2.LastWrite));
		amdWorld2.Fan.Loop(amdWorld2.Clock.NowMs, 3000L, 60L);
		int publishes2 = amdWorld2.Host.Publishes;
		amdWorld2.Host.SetInputs(rgbScene, inGame: false, (IReadOnlyCollection<string>?)(object)conflictSources, 0L, actualGame: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EWl());
		amdWorld2.Host.RequestWrite(RgbAmdWriteReason.Permission);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fGM(), amdWorld2.Host.Publishes == publishes2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		amdWorld2.Run(2000L);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fGm(), amdWorld2.Host.Publishes == publishes2 + 1 && ContainsLed(amdWorld2.LastWrite, 31, 224, 168), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fGK() + (amdWorld2.Host.Publishes - publishes2) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eT() + Convert.ToHexString(amdWorld2.LastWrite));
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fGN(), amdWorld2.CallsDuringFan == 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.euO() + amdWorld2.CallsDuringFan);
		amdWorld2.Host.Dispose();
		AmdWorld amdWorld3 = new AmdWorld();
		amdWorld3.Host.SetInputs(Static(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fbw()), inGame: false, (IReadOnlyCollection<string>?)(object)conflictSources, 0L, actualGame: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EWl());
		amdWorld3.Host.Detect();
		amdWorld3.Host.RequestWrite(RgbAmdWriteReason.UserChange);
		amdWorld3.Fan.Begin();
		int publishes3 = amdWorld3.Host.Publishes;
		int writes2 = amdWorld3.Writes;
		amdWorld3.Host.SetInputs(Static(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FEg()), inGame: false, (IReadOnlyCollection<string>?)(object)conflictSources, 0L, actualGame: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EWl());
		amdWorld3.Host.RequestWrite(RgbAmdWriteReason.AppStart);
		amdWorld3.Run(1000L);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fGn(), amdWorld3.Host.Publishes == publishes3 && amdWorld3.Writes == writes2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		amdWorld3.Fan.End(amdWorld3.Clock.NowMs);
		amdWorld3.Run(450L);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fGO(), amdWorld3.Host.Publishes == publishes3 && amdWorld3.Writes == writes2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		amdWorld3.Run(300L);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fGo(), amdWorld3.Host.Publishes == publishes3 + 1 && ContainsRgb(amdWorld3.LastWrite, 0, byte.MaxValue, 0), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fGK() + (amdWorld3.Host.Publishes - publishes3) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eT() + Convert.ToHexString(amdWorld3.LastWrite));
		amdWorld3.Run(5000L);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fGP(), amdWorld3.Host.Publishes == publishes3 + 1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		amdWorld3.Fan.Begin();
		publishes3 = amdWorld3.Host.Publishes;
		amdWorld3.Host.SetInputs(Static(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FeW()), inGame: false, (IReadOnlyCollection<string>?)(object)conflictSources, 0L, actualGame: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EWl());
		amdWorld3.Host.RequestWrite(RgbAmdWriteReason.UserChange);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fGp(), amdWorld3.Host.Publishes == publishes3, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		amdWorld3.Clock.Advance(80L);
		amdWorld3.Fan.End(amdWorld3.Clock.NowMs);
		amdWorld3.Run(750L);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fGQ(), amdWorld3.Host.Publishes == publishes3 + 1 && ContainsRgb(amdWorld3.LastWrite, 0, 0, byte.MaxValue), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fGK() + (amdWorld3.Host.Publishes - publishes3));
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fGq(), amdWorld3.CallsDuringFan == 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.euO() + amdWorld3.CallsDuringFan);
		amdWorld3.Host.Dispose();
		AmdWorld amdWorld4 = new AmdWorld();
		amdWorld4.Host.SetInputs(Static(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fbw()), inGame: false, (IReadOnlyCollection<string>?)(object)conflictSources, 0L, actualGame: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EWl());
		amdWorld4.Fan.Begin();
		amdWorld4.Host.Detect();
		amdWorld4.Host.RequestWrite(RgbAmdWriteReason.AppStart);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fGR(), amdWorld4.Factory == 0 && amdWorld4.Sim.CallCount == 0 && !amdWorld4.Host.Detected, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		amdWorld4.Fan.End(amdWorld4.Clock.NowMs);
		amdWorld4.Run(750L);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fGr(), amdWorld4.Factory == 1 && amdWorld4.Host.Views.Count == 1 && amdWorld4.Host.Publishes == 1 && amdWorld4.CallsDuringFan == 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.arH() + amdWorld4.Factory + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fGS() + amdWorld4.Host.Publishes + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cut() + amdWorld4.CallsDuringFan);
		amdWorld4.Host.Dispose();
		AmdWorld amdWorld5 = new AmdWorld();
		amdWorld5.Host.SetInputs(Static(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fbw()), inGame: false, (IReadOnlyCollection<string>?)(object)conflictSources, 0L, actualGame: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EWl());
		amdWorld5.Host.Detect();
		amdWorld5.Host.RequestWrite(RgbAmdWriteReason.UserChange);
		amdWorld5.Fan.Begin();
		int publishes4 = amdWorld5.Host.Publishes;
		amdWorld5.Host.SetInputs(Static(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FeW()), inGame: false, (IReadOnlyCollection<string>?)(object)conflictSources, 0L, actualGame: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EWl());
		amdWorld5.Host.RequestWrite(RgbAmdWriteReason.Permission);
		amdWorld5.Run(9900L);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fGs(), amdWorld5.Host.Publishes == publishes4, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		amdWorld5.Run(400L);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fGT(), amdWorld5.Host.Publishes == publishes4 + 1 && ContainsRgb(amdWorld5.LastWrite, 0, 0, byte.MaxValue) && RgbSelftestRunner.Capture.Count(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fGt()) == 1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fGK() + (amdWorld5.Host.Publishes - publishes4));
		amdWorld5.Run(5000L);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fGU(), amdWorld5.Host.Publishes == publishes4 + 1 && RgbSelftestRunner.Capture.Count(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fGt()) == 1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		amdWorld5.Host.Dispose();
		AmdWorld amdWorld6 = new AmdWorld();
		amdWorld6.Host.SetInputs(Static(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fbw()), inGame: false, (IReadOnlyCollection<string>?)(object)conflictSources, 0L, actualGame: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EWl());
		amdWorld6.Host.Detect();
		amdWorld6.Host.RequestWrite(RgbAmdWriteReason.UserChange);
		amdWorld6.Fan.Begin();
		int publishes5 = amdWorld6.Host.Publishes;
		amdWorld6.Host.SetInputs(Static(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FEg()), inGame: false, (IReadOnlyCollection<string>?)(object)conflictSources, 0L, actualGame: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EWl());
		amdWorld6.Host.RequestWrite(RgbAmdWriteReason.Permission);
		amdWorld6.Run(200L);
		amdWorld6.Busy = true;
		amdWorld6.Run(10500L);
		amdWorld6.Busy = false;
		amdWorld6.Run(300L);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fGu(), amdWorld6.Host.Publishes == publishes5 && amdWorld6.CallsDuringFan == 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fGK() + (amdWorld6.Host.Publishes - publishes5) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cut() + amdWorld6.CallsDuringFan);
		amdWorld6.Fan.End(amdWorld6.Clock.NowMs);
		amdWorld6.Run(1000L);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fGV(), amdWorld6.Host.Publishes == publishes5 + 1 && ContainsRgb(amdWorld6.LastWrite, 0, byte.MaxValue, 0) && amdWorld6.CallsDuringFan == 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fGK() + (amdWorld6.Host.Publishes - publishes5) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cut() + amdWorld6.CallsDuringFan);
		amdWorld6.Host.Dispose();
		AmdWorld amdWorld7 = new AmdWorld();
		amdWorld7.Host.SetInputs(Static(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fbw()), inGame: false, (IReadOnlyCollection<string>?)(object)conflictSources, 0L, actualGame: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EWl());
		amdWorld7.Host.Detect();
		amdWorld7.Host.RequestWrite(RgbAmdWriteReason.UserChange);
		amdWorld7.Fan.Loop(amdWorld7.Clock.NowMs + 3000 - 100, 3000L, 60L);
		amdWorld7.Sim.StatusNext[(amdWorld7.Key, 117)] = new Queue<int>(new int[1] { -1 });
		amdWorld7.Host.OnResume();
		amdWorld7.Run(4500L);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fGv(), amdWorld7.Factory == 2 && amdWorld7.Host.Views.Count == 1 && amdWorld7.Host.Views[0].State == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EwR() && RgbSelftestRunner.Capture.Count(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fGW()) == 1 && amdWorld7.CallsDuringFan == 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.arH() + amdWorld7.Factory + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fGw() + string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG(), amdWorld7.Host.Views.Select((RgbAmdDeviceView v) => v.State)) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cut() + amdWorld7.CallsDuringFan);
		amdWorld7.Host.Dispose();
		AmdWorld amdWorld8 = new AmdWorld();
		int num = RgbSelftestRunner.Capture.Count(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fGW());
		amdWorld8.Host.SetInputs(Static(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fbw()), inGame: false, (IReadOnlyCollection<string>?)(object)conflictSources, 0L, actualGame: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EWl());
		amdWorld8.Host.Detect();
		amdWorld8.Host.RequestWrite(RgbAmdWriteReason.UserChange);
		amdWorld8.Host.SetInputs(Static(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FEg()), inGame: false, (IReadOnlyCollection<string>?)(object)conflictSources, 0L, actualGame: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EWl());
		amdWorld8.Sim.StatusNext[(amdWorld8.Key, 117)] = new Queue<int>(new int[1] { -1 });
		int callCount = amdWorld8.Sim.CallCount;
		amdWorld8.Host.RequestWrite(RgbAmdWriteReason.UserChange);
		bool flag = amdWorld8.Sim.CallCount == callCount + 1 && amdWorld8.Host.Views[0].State == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EwR();
		amdWorld8.Run(150L);
		bool flag2 = amdWorld8.Sim.CallCount == callCount + 1;
		amdWorld8.Run(200L);
		bool flag3 = amdWorld8.Sim.CallCount > callCount + 1 && ContainsRgb(amdWorld8.LastWrite, 0, byte.MaxValue, 0);
		int callCount2 = amdWorld8.Sim.CallCount;
		amdWorld8.Run(6000L);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fGX(), flag && flag2 && flag3 && amdWorld8.Sim.CallCount == callCount2 && amdWorld8.Host.Views[0].State == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EwR() && amdWorld8.Factory == 1 && RgbSelftestRunner.Capture.Count(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fGW()) == num, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fGx() + flag + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fGY() + flag2 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fGy() + flag3 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cut() + (amdWorld8.Sim.CallCount - callCount) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fGZ() + (amdWorld8.Sim.CallCount - callCount2) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fGz() + amdWorld8.Factory + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JF() + amdWorld8.Host.Views[0].State);
		amdWorld8.Host.Dispose();
		AmdWorld amdWorld9 = new AmdWorld();
		amdWorld9.Host.SetInputs(Static(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fbw()), inGame: false, (IReadOnlyCollection<string>?)(object)conflictSources, 0L, actualGame: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EWl());
		amdWorld9.Host.Detect();
		amdWorld9.Host.RequestWrite(RgbAmdWriteReason.UserChange);
		amdWorld9.Host.SetInputs(Static(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FeW()), inGame: false, (IReadOnlyCollection<string>?)(object)conflictSources, 0L, actualGame: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EWl());
		amdWorld9.Sim.StatusNext[(amdWorld9.Key, 117)] = new Queue<int>(Enumerable.Repeat(-1, 8));
		int callCount3 = amdWorld9.Sim.CallCount;
		amdWorld9.Host.RequestWrite(RgbAmdWriteReason.UserChange);
		amdWorld9.Run(17000L, 100);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fgA(), amdWorld9.Sim.CallCount == callCount3 + 8 && amdWorld9.Host.Views[0].State == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dQ() && amdWorld9.Factory == 1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.euO() + (amdWorld9.Sim.CallCount - callCount3) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JF() + amdWorld9.Host.Views[0].State);
		amdWorld9.Run(4000L);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fga(), amdWorld9.Factory == 2 && amdWorld9.Host.Views[0].State == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EwR(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		amdWorld9.Host.Dispose();
		AmdWorld amdWorld10 = new AmdWorld();
		World world = new World(amdWorld10.Host);
		amdWorld10.Host.Detect();
		amdWorld10.Fan.Loop(amdWorld10.Clock.NowMs - 1000, 10000L, 60L);
		world.Hub.Start();
		world.Hub.Commit(Static(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fbw()), 1L);
		world.Hub.Step();
		int writes3 = amdWorld10.Writes;
		amdWorld10.Clock.Advance(40L);
		world.Clock.Advance(40L);
		world.Hub.Commit(Static(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FEg()), 2L);
		amdWorld10.Clock.Advance(40L);
		world.Clock.Advance(40L);
		world.Hub.Commit(Static(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bDa()), 3L);
		world.Hub.Step();
		int writes4 = amdWorld10.Writes;
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fgB(), amdWorld10.Fan.LoopActive && writes3 > 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fgb() + writes3);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fgC(), writes4 == writes3, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fgb() + writes3 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fgc() + writes4);
		world.Clock.Advance(250L);
		amdWorld10.Clock.Advance(250L);
		world.Hub.Step();
		int writes5 = amdWorld10.Writes;
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fgD(), writes5 > writes4 && ContainsLed(amdWorld10.LastWrite, 18, 52, 86), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fgd() + writes5 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eT() + Convert.ToHexString(amdWorld10.LastWrite));
		amdWorld10.Fan.Begin();
		int publishes6 = amdWorld10.Host.Publishes;
		world.Clock.Advance(250L);
		amdWorld10.Clock.Advance(250L);
		world.Hub.Commit(Static(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fwm()), 4L);
		world.Hub.Step();
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fgE(), amdWorld10.Writes == writes5 && amdWorld10.Host.Publishes == publishes6, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		amdWorld10.Fan.End(amdWorld10.Clock.NowMs);
		for (int i = 0; i < 12; i++)
		{
			world.Clock.Advance(50L);
			amdWorld10.Clock.Advance(50L);
			world.Hub.Step();
		}
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fge(), amdWorld10.Host.Publishes == publishes6 + 1 && ContainsLed(amdWorld10.LastWrite, 171, 205, 239), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fGK() + (amdWorld10.Host.Publishes - publishes6) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eT() + Convert.ToHexString(amdWorld10.LastWrite));
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fgF(), amdWorld10.CallsDuringFan == 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.euO() + amdWorld10.CallsDuringFan);
		world.Hub.Dispose();
	}

	private void Coordinator(RgbTest t)
	{
		World world = new World();
		world.Hub.Start();
		world.Hub.Step();
		world.Clock.Advance(30000L);
		world.Hub.Step();
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fgf(), world.Link.Calls.Count == 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		world.Link.Reply = (string op) => (op == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.iy()) ? FakeLink.Ok(scanned: false, configured: false) : FakeLink.Ok();
		world.Hub.OnTabShown(visible: true);
		world.Hub.Step();
		string row = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fgG();
		int num;
		RgbLeaseDto rgbLeaseDto;
		if (string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG(), world.Link.Calls) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fgg())
		{
			rgbLeaseDto = world.Link.Leases[0];
			num = ((rgbLeaseDto != null && !rgbLeaseDto.Game) ? 1 : 0);
		}
		else
		{
			num = 0;
		}
		t.Check(row, (byte)num != 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		world.Link.Reply = null;
		world.Clock.Advance(5000L);
		world.Hub.Step();
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fgH(), world.Link.Calls.Count((string c) => c == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.pB()) == 1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		world.Link.Calls.Clear();
		world.Hub.Commit(Static(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fbw()), 1L);
		world.Hub.Step();
		RgbSceneDto rgbSceneDto = world.Link.Applies.LastOrDefault();
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fgh(), world.Link.Calls.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.azU()) && rgbSceneDto != null && rgbSceneDto.Rev >= 1 && rgbSceneDto.PremUntilUnix == 0L && rgbSceneDto.Looks?[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.KE()].Color == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fbw() && world.Settings.Rgb.Configured, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fgI(), world.Saves == 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		world.Clock.Advance(1000L);
		world.Hub.Step();
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fgi(), world.Saves == 1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		int count = world.Link.Applies.Count;
		world.Hub.Commit(Static(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FEg()), 2L);
		world.Hub.Step();
		world.Hub.Commit(Static(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FeW()), 3L);
		world.Clock.Advance(10L);
		world.Hub.Step();
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fgJ(), world.Link.Applies.Count == count + 1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		world.Clock.Advance(50L);
		world.Hub.Step();
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fgj(), world.Link.Applies.Count == count + 2 && world.Link.Applies.Last().Looks?[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.KE()].Color == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FeW(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		RgbEditFlow.Apply(world.Hub, Web(4L, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fdd(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gp(), 50, 90, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kT()), out var _);
		world.Clock.Advance(50L);
		world.Hub.Step();
		RgbSceneDto rgbSceneDto2 = world.Link.Applies.Last();
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fgK(), rgbSceneDto2.Prem?.Active == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gp() && rgbSceneDto2.PremUntilUnix == Unix(Now.AddDays(7.0)) + (long)(world.Clock.UtcNow - Now).TotalSeconds, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fcL() + rgbSceneDto2.PremUntilUnix);
		world.Link.Calls.Clear();
		world.Settings.Rgb.PauseInGame = true;
		world.Hub.OnGameSessionChanged(inGame: true);
		world.Hub.Step();
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fgk(), world.Link.Calls.Count == 1 && (world.Link.Leases.Last()?.Game ?? false), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		world.Hub.OnOnyxChanged();
		for (int i = 0; i < 6; i++)
		{
			world.Clock.Advance(5000L);
			world.Hub.Step();
		}
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fgL(), world.Link.Calls.Count == 7 && world.Link.Calls.All((string c) => c == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.iy()) && world.Link.Leases.Skip(world.Link.Leases.Count - 7).All((RgbLeaseDto l) => l?.Game ?? false), string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG(), world.Link.Calls));
		world.Hub.OnGameSessionChanged(inGame: false);
		world.Hub.Step();
		RgbSceneDto rgbSceneDto3 = world.Link.Applies.Last();
		string row2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fgl();
		rgbLeaseDto = world.Link.Leases.Last();
		t.Check(row2, rgbLeaseDto != null && !rgbLeaseDto.Game && world.Link.Calls.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.azU()) && rgbSceneDto3.Prem?.Active == null && rgbSceneDto3.PremUntilUnix == 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fgM(), world.Settings.Rgb.Scene?.Prem?.Active == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gp(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		int count2 = world.Link.Calls.Count;
		world.Clock.Advance(5000L);
		world.Hub.Step();
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fgm(), world.Link.Calls.Count == count2 + 1 && world.Link.Calls.Last() == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.iy(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		world.Busy = true;
		world.Clock.Advance(5000L);
		world.Hub.Step();
		string row3 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fgN();
		rgbLeaseDto = world.Link.Leases.Last();
		t.Check(row3, rgbLeaseDto != null && rgbLeaseDto.GpuBusy && !rgbLeaseDto.Game, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		world.Busy = false;
		World world2 = new World();
		world2.Settings.Rgb.Configured = true;
		world2.Link.Reply = (string _) => new NetworkHelperClient.RgbReply(Reached: true, Ok: false, OldHelper: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.akA(), null, null);
		world2.Hub.Start();
		world2.Hub.Step();
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fgn(), world2.Hub.BuildWebState().Helper == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.vL(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		int count3 = world2.Link.Applies.Count;
		world2.Hub.Commit(Static(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fwm()), 1L);
		world2.Clock.Advance(100L);
		world2.Hub.Step();
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fgO(), world2.Link.Applies.Count == count3, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		world2.Link.Reply = null;
		world2.Clock.Advance(60000L);
		world2.Hub.Step();
		world2.Clock.Advance(50L);
		world2.Hub.Step();
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fgo(), world2.Hub.BuildWebState().Helper == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT() && world2.Link.Applies.Count == count3 + 1 && world2.Link.Applies.Last().Looks?[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.KE()].Color == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fwm(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		World world3 = new World();
		world3.Settings.Rgb.Configured = true;
		world3.Link.Reply = (string _) => new NetworkHelperClient.RgbReply(Reached: false, Ok: false, OldHelper: false, null, null, null);
		world3.Hub.Start();
		world3.Hub.Step();
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fgP(), world3.Hub.BuildWebState().Helper == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dfp(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		world3.Link.Reply = null;
		world3.Clock.Advance(15000L);
		world3.Hub.Step();
		world3.Clock.Advance(50L);
		world3.Hub.Step();
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fgp(), world3.Hub.BuildWebState().Helper == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT() && world3.Link.Applies.Count((RgbSceneDto x) => x.Looks?[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.KE()].Color == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FbL()) >= 2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		World world4 = new World();
		world4.Hub.SetRamConsent(on: true);
		world4.Hub.Step();
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fgQ(), world4.Link.Calls.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fgq()) && world4.Settings.Rgb.RamConsent, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		world4.Hub.SetRamConsent(on: false);
		world4.Hub.Step();
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fgR(), world4.Link.Calls.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fgr()) && !world4.Settings.Rgb.RamConsent, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		World world5 = new World();
		world5.Hub.Step();
		world5.Hub.SetConflictBlock(on: true);
		world5.Hub.Step();
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fgS(), world5.Link.Calls.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fgs()) && world5.Settings.Rgb.ConflictBlock && world5.Hub.BuildWebState().Block, string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG(), world5.Link.Calls));
		world5.Hub.SetConflictBlock(on: false);
		world5.Hub.Step();
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fgT(), world5.Link.Calls.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fgt()) && !world5.Settings.Rgb.ConflictBlock && !world5.Hub.BuildWebState().Block, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		World world6 = new World();
		world6.Link.Reply = (string op) => (op == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DEA()) ? new NetworkHelperClient.RgbReply(Reached: true, Ok: false, OldHelper: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.akA(), null, null) : FakeLink.Ok();
		world6.Hub.Step();
		world6.Hub.SetConflictBlock(on: true);
		world6.Hub.Step();
		world6.Clock.Advance(10000L);
		world6.Hub.Step();
		RgbWebStateDto rgbWebStateDto = world6.Hub.BuildWebState();
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fgU(), rgbWebStateDto.Helper == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT() && rgbWebStateDto.BlockOld && rgbWebStateDto.Block && world6.Link.Calls.Count((string c) => c == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fgs()) == 1, rgbWebStateDto.Helper + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET() + string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG(), world6.Link.Calls));
		World world7 = new World();
		world7.Settings.Rgb.ConflictBlock = true;
		world7.Settings.Rgb.Configured = true;
		world7.Hub.Start();
		for (int j = 0; j < 4; j++)
		{
			world7.Hub.Step();
			world7.Clock.Advance(1000L);
		}
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fgu(), world7.Link.Calls.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fgs()), string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG(), world7.Link.Calls));
		World lg = new World();
		lg.Settings.Rgb.Configured = true;
		lg.Settings.Rgb.PauseInGame = true;
		List<long> leaseAt = new List<long>();
		lg.Link.Reply = delegate(string op)
		{
			if (op == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.iy())
			{
				leaseAt.Add(lg.Clock.NowMs);
			}
			return FakeLink.Ok();
		};
		lg.Hub.Start();
		lg.Hub.Step();
		lg.Clock.Advance(1L);
		lg.Hub.OnGameSessionChanged(inGame: true);
		long gameStart = lg.Clock.NowMs;
		lg.Hub.Step();
		for (int k = 0; k < 20; k++)
		{
			lg.Clock.Advance(1000L);
			lg.Hub.Step();
		}
		List<long> list = leaseAt.Where((long x) => x >= gameStart).ToList();
		long num2 = list.Zip(list.Skip(1), (long x, long y) => y - x).DefaultIfEmpty(long.MaxValue).Max();
		long nowMs = lg.Clock.NowMs;
		long num3 = ((list.Count > 0) ? list[list.Count - 1] : 0);
		long num4 = nowMs - num3;
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fgV(), list.Count >= 4 && num2 <= 5000 && num4 <= 5000 && lg.Link.Leases.Skip(lg.Link.Leases.Count - list.Count).All((RgbLeaseDto l) => l?.Game ?? false) && !lg.Link.Calls.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.pB()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fgv() + list.Count + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fgW() + num2);
		World world8 = new World();
		world8.Settings.Rgb.Configured = true;
		world8.Hub.Start();
		world8.Hub.Step();
		world8.Clock.Advance(1L);
		world8.Hub.OnGameSessionChanged(inGame: true);
		world8.Hub.Step();
		for (int m = 0; m < 4; m++)
		{
			world8.Clock.Advance(5000L);
			world8.Hub.Step();
		}
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fgw(), !world8.Settings.Rgb.PauseInGame && world8.Link.Leases.Count >= 3 && world8.Link.Leases.All((RgbLeaseDto l) => l != null && !l.Game) && !world8.Hub.BuildWebState().InGame, string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG(), world8.Link.Leases.Select((RgbLeaseDto l) => l.Game)));
		int count4 = world8.Link.Leases.Count;
		world8.Hub.SetPauseInGame(on: true);
		world8.Hub.Step();
		string row4 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fgX();
		int num5;
		if (world8.Settings.Rgb.PauseInGame && world8.Link.Leases.Count == count4 + 1)
		{
			rgbLeaseDto = world8.Link.Leases.Last();
			if (rgbLeaseDto != null && rgbLeaseDto.Game)
			{
				RgbWebStateDto rgbWebStateDto2 = world8.Hub.BuildWebState();
				num5 = ((rgbWebStateDto2 != null && rgbWebStateDto2.InGame && rgbWebStateDto2.PauseGame) ? 1 : 0);
				goto IL_1290;
			}
		}
		num5 = 0;
		goto IL_1290;
		IL_1290:
		t.Check(row4, (byte)num5 != 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		world8.Hub.SetPauseInGame(on: false);
		world8.Hub.Step();
		string row5 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fgx();
		rgbLeaseDto = world8.Link.Leases.Last();
		t.Check(row5, rgbLeaseDto != null && !rgbLeaseDto.Game && !world8.Hub.BuildWebState().PauseGame, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		World world9 = new World();
		world9.Hub.Start();
		world9.Hub.Step();
		world9.Hub.OnGameSessionChanged(inGame: true);
		world9.Hub.Step();
		world9.Clock.Advance(15000L);
		world9.Hub.Step();
		world9.Hub.OnGameSessionChanged(inGame: false);
		world9.Hub.Step();
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fgY(), world9.Link.Calls.Count == 0, string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG(), world9.Link.Calls));
		World world10 = new World();
		world10.Settings.Rgb.Configured = true;
		world10.Link.Reply = (string op) => new NetworkHelperClient.RgbReply(Reached: true, Ok: false, OldHelper: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GqS(), null, null);
		world10.Hub.Start();
		world10.Hub.Step();
		int count5 = world10.Link.Calls.Count;
		for (int n = 0; n < 2; n++)
		{
			world10.Clock.Advance(5000L);
			world10.Hub.Step();
		}
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fgy(), world10.Hub.BuildWebState().Helper == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dfp() && world10.Link.Calls.Count == count5, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.euO() + string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG(), world10.Link.Calls));
		world10.Link.Reply = null;
		world10.Clock.Advance(15000L);
		world10.Hub.Step();
		world10.Clock.Advance(50L);
		world10.Hub.Step();
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fgZ(), world10.Hub.BuildWebState().Helper == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT() && world10.Link.Applies.Count >= 1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		World world11 = new World();
		world11.Settings.Rgb.Configured = true;
		world11.Settings.Rgb.RamConsent = true;
		RgbStatusDto st0 = HelperStatus();
		world11.Link.Reply = (string op) => (op == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JI()) ? new NetworkHelperClient.RgbReply(Reached: true, Ok: false, OldHelper: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gIA(), null, null) : new NetworkHelperClient.RgbReply(Reached: true, Ok: true, OldHelper: false, null, st0, null);
		world11.Hub.Start();
		world11.Hub.Step();
		world11.Hub.Step();
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fgz(), world11.Link.Calls.Count((string c) => c == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fgq()) == 1, string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG(), world11.Link.Calls));
		for (int num6 = 0; num6 < 12; num6++)
		{
			world11.Clock.Advance(5000L);
			world11.Hub.Step();
		}
		int num7 = world11.Link.Calls.Count((string c) => c == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fgq());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fHA(), num7 >= 2 && num7 <= 4, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fHa() + num7);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fHB(), !world11.Link.Calls.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fgr()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		World world12 = new World();
		world12.Settings.Rgb.Configured = true;
		world12.Settings.Rgb.RamConsent = true;
		world12.Link.Reply = (string _) => ReplyWith(KingmaxStatus());
		world12.Hub.Start();
		world12.Hub.Step();
		world12.Hub.Step();
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fHb(), !world12.Settings.Rgb.RamConsent && !world12.Link.Calls.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fgq()) && world12.Hub.BuildWebState().Ram.NeedsConsent, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		world12.Clock.Advance(1000L);
		world12.Hub.Step();
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fHC(), world12.Saves > 0 && !world12.Settings.Rgb.RamConsent, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		bool[] array = new bool[2] { false, true };
		for (int num8 = 0; num8 < array.Length; num8++)
		{
			bool flag = array[num8];
			World world13 = new World();
			world13.Settings.Rgb.Configured = true;
			world13.Settings.Rgb.RamConsent = true;
			world13.Link.Reply = (string _) => ReplyWith(HelperStatus());
			world13.Hub.Start();
			world13.Hub.Step();
			if (flag)
			{
				world13.Link.Reply = (string _) => new NetworkHelperClient.RgbReply(Reached: false, Ok: false, OldHelper: false, null, null, null);
				world13.Hub.Step();
			}
			world13.Link.Reply = (string _) => ReplyWith(KingmaxStatus());
			for (int num9 = 0; num9 < 3; num9++)
			{
				world13.Clock.Advance(300000L);
				world13.Hub.Step();
			}
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fHc() + flag, !world13.Settings.Rgb.RamConsent && !world13.Link.Calls.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fgq()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		}
		world12.Hub.SetRamConsent(on: true);
		int attempts = 0;
		world12.Link.Reply = delegate(string op)
		{
			if (!(op == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JI()))
			{
				return ReplyWith(KingmaxStatus(attempts >= 2));
			}
			return (++attempts == 1) ? new NetworkHelperClient.RgbReply(Reached: false, Ok: false, OldHelper: false, null, null, null) : ReplyWith(KingmaxStatus(on: true));
		};
		world12.Hub.Step();
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fHD(), world12.Settings.Rgb.RamConsent && attempts == 1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		world12.Clock.Advance(120000L);
		world12.Hub.Step();
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fHd(), attempts == 2 && world12.Settings.Rgb.RamConsent, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		world12.Link.Reply = (string _) => ReplyWith(KingmaxStatus(on: true));
		world12.Hub.Step();
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fHE(), world12.Hub.BuildWebState().Ram.Consent, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		World world14 = new World();
		world14.Settings.Rgb.Configured = true;
		world14.Settings.Rgb.RamConsent = true;
		world14.Link.Reply = (string _) => ReplyWith(KingmaxStatus(on: true));
		world14.Hub.Start();
		world14.Hub.Step();
		world14.Hub.Step();
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fHe(), world14.Settings.Rgb.RamConsent && !world14.Link.Calls.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fgq()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		World world15 = new World();
		world15.Settings.Rgb.Configured = true;
		world15.Settings.Rgb.RamConsent = true;
		RgbStatusDto stT = HelperStatus();
		stT.Ram.Tripped = true;
		world15.Link.Reply = (string op) => new NetworkHelperClient.RgbReply(Reached: true, Ok: true, OldHelper: false, null, stT, null);
		world15.Hub.Start();
		for (int num10 = 0; num10 < 4; num10++)
		{
			world15.Hub.Step();
			world15.Clock.Advance(5000L);
		}
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fHF(), !world15.Link.Calls.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fgq()) && !world15.Settings.Rgb.RamConsent, string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG(), world15.Link.Calls));
		RgbStatusDto stOn = HelperStatus();
		stOn.Ram.Consent = true;
		world15.Link.Reply = (string op) => new NetworkHelperClient.RgbReply(Reached: true, Ok: true, OldHelper: false, null, stOn, null);
		world15.Hub.SetRamConsent(on: true);
		world15.Hub.Step();
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fHf(), world15.Link.Calls.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fgq()) && world15.Settings.Rgb.RamConsent, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		AmdWorld amdWorld = new AmdWorld();
		World world16 = new World(amdWorld.Host);
		amdWorld.Host.Detect();
		world16.Hub.Start();
		world16.Hub.Commit(Static(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fbw()), 1L);
		world16.Hub.Step();
		int writes = amdWorld.Writes;
		amdWorld.Clock.Advance(40L);
		world16.Clock.Advance(40L);
		world16.Hub.Commit(Static(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FEg()), 2L);
		amdWorld.Clock.Advance(40L);
		world16.Clock.Advance(40L);
		world16.Hub.Commit(Static(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bDa()), 3L);
		world16.Hub.Step();
		int writes2 = amdWorld.Writes;
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fHG(), writes > 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fgb() + writes);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fHg(), writes2 == writes, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fgb() + writes + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fgc() + writes2);
		world16.Clock.Advance(250L);
		amdWorld.Clock.Advance(250L);
		world16.Hub.Step();
		int writes3 = amdWorld.Writes;
		byte[] array2 = amdWorld.Sim.Calls.LastOrDefault(((GpuBusKey Key, byte Addr, GpuOpKind Kind, byte Reg, byte[] Data, int ReadLen) c) => c.Kind == GpuOpKind.RawWrite).Data ?? Array.Empty<byte>();
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fHH(), writes3 > writes2 && ContainsLed(array2, 18, 52, 86), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fgd() + writes3 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eT() + Convert.ToHexString(array2));
		world16.Clock.Advance(250L);
		amdWorld.Clock.Advance(250L);
		world16.Hub.Step();
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fHh(), amdWorld.Writes == writes3, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		world16.Hub.Dispose();
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fHI(), RgbCoordinator.Shared == null, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		static RgbStatusDto KingmaxStatus(bool on = false)
		{
			RgbStatusDto rgbStatusDto = HelperStatus();
			rgbStatusDto.Ram.Smbios = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.jV();
			rgbStatusDto.Ram.Consent = on;
			return rgbStatusDto;
		}
		static NetworkHelperClient.RgbReply ReplyWith(RgbStatusDto status)
		{
			return new NetworkHelperClient.RgbReply(Reached: true, Ok: true, OldHelper: false, null, status, null);
		}
	}

	private static bool ContainsLed(byte[] data, byte r, byte g, byte b)
	{
		Rgb8 rgb = RgbFxMath.ToLed(new Rgb8(r, g, b));
		return ContainsRgb(data, rgb.R, rgb.G, rgb.B);
	}

	private static bool ContainsRgb(byte[] data, byte r, byte g, byte b)
	{
		for (int i = 0; i + 2 < data.Length; i++)
		{
			if (data[i] == r && data[i + 1] == g && data[i + 2] == b)
			{
				return true;
			}
		}
		return false;
	}

	private static (List<int> Delays, List<int> Helper, int Rescans, string Outcome, List<(int, bool)> Results) RunClose(int id, FakeWindows win, bool cameBack = false)
	{
		List<int> delays = new List<int>();
		List<int> helper = new List<int>();
		List<(int, bool)> results = new List<(int, bool)>();
		int rescans = 0;
		string result = new RgbConflictCloser(() => win, delegate(int cid)
		{
			helper.Add(cid);
			return Task.FromResult(new NetworkHelperClient.RgbReply(Reached: true, Ok: true, OldHelper: false, null, null, new RgbCloseResultDto
			{
				Found = new List<string> { _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ua() },
				CameBack = cameBack
			}));
		}, delegate
		{
			rescans++;
		}, delegate(int ms)
		{
			delays.Add(ms);
			return Task.CompletedTask;
		}, delegate(int cid, bool back)
		{
			results.Add((cid, back));
		}).RunAsync(RgbConflictTable.Close(id)).GetAwaiter().GetResult();
		return (Delays: delays, Helper: helper, Rescans: rescans, Outcome: result, Results: results);
	}

	private void Closer(RgbTest t)
	{
		RgbConflictCloser rgbConflictCloser = new RgbConflictCloser(() => new FakeWindows(), (int _) => Task.FromResult(FakeLink.Ok()), delegate
		{
		});
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fHi(), !rgbConflictCloser.Start(4) && !rgbConflictCloser.Start(7) && !rgbConflictCloser.Start(9) && !rgbConflictCloser.Start(0) && !rgbConflictCloser.Start(-1) && !rgbConflictCloser.Start(10), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fHJ(), string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG(), RgbConflictTable.CloseIds) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fHj(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		(List<int>, List<int>, int, string, List<(int, bool)>) tuple = RunClose(11, new FakeWindows
		{
			Found = 1,
			AliveFor = 0
		});
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fHK(), tuple.Item2.SequenceEqual(new int[1] { 11 }), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fHk() + string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG(), tuple.Item2));
		(List<int>, List<int>, int, string, List<(int, bool)>) tuple2 = RunClose(6, new FakeWindows
		{
			Found = 1,
			AliveFor = 0
		});
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fHL(), tuple2.Item2.SequenceEqual(new int[1] { 6 }), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fHk() + string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG(), tuple2.Item2));
		(List<int>, List<int>, int, string, List<(int, bool)>) tuple3 = RunClose(3, new FakeWindows
		{
			Found = 1,
			AliveFor = 0
		});
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fHl(), tuple3.Item2.Count == 0 && tuple3.Item4.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fHM()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		(List<int>, List<int>, int, string, List<(int, bool)>) tuple4 = RunClose(3, new FakeWindows
		{
			Found = 0
		});
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fHm(), tuple4.Item2.SequenceEqual(new int[1] { 3 }), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		FakeWindows fakeWindows = new FakeWindows
		{
			Found = 1,
			Flashing = true
		};
		(List<int>, List<int>, int, string, List<(int, bool)>) tuple5 = RunClose(6, fakeWindows);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fHN(), tuple5.Item2.Count == 0 && fakeWindows.Asked.Count == 0 && tuple5.Item4.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fHn()) && tuple5.Item3 == 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BwG() + tuple5.Item4);
		(List<int>, List<int>, int, string, List<(int, bool)>) tuple6 = RunClose(1, new FakeWindows
		{
			Found = 1,
			AliveFor = 0,
			Flashing = true
		});
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fHO(), tuple6.Item2.SequenceEqual(new int[1] { 1 }), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		(List<int>, List<int>, int, string, List<(int, bool)>) tuple7 = RunClose(2, new FakeWindows
		{
			Found = 1,
			AliveFor = 2
		});
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fHo(), tuple7.Item2.Count == 0 && tuple7.Item4.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fHM()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		(List<int>, List<int>, int, string, List<(int, bool)>) tuple8 = RunClose(8, new FakeWindows
		{
			Found = 1,
			AliveFor = 2
		});
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fHP(), tuple8.Item2.SequenceEqual(new int[1] { 8 }), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fHp(), tuple7.Item3 == 2 && tuple7.Item1.Skip(tuple7.Item1.Count - 2).SequenceEqual(new int[2] { 3000, 7000 }), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		(List<int>, List<int>, int, string, List<(int, bool)>) tuple9 = RunClose(8, new FakeWindows
		{
			Found = 1,
			AliveFor = 1000
		});
		int num = tuple9.Item1.Take(tuple9.Item1.Count - 2).Sum();
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fHQ(), tuple9.Item2.SequenceEqual(new int[1] { 8 }) && num == 5000, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		(List<int>, List<int>, int, string, List<(int, bool)>) tuple10 = RunClose(1, new FakeWindows
		{
			Found = 1,
			AliveFor = 0
		});
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fHq(), tuple10.Item2.SequenceEqual(new int[1] { 1 }), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		FakeWindows fakeWindows2 = new FakeWindows
		{
			Found = 0
		};
		(List<int>, List<int>, int, string, List<(int, bool)>) tuple11 = RunClose(2, fakeWindows2);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fHR(), tuple11.Item2.SequenceEqual(new int[1] { 2 }) && fakeWindows2.Asked.SequenceEqual(new string[1] { _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.hG() }), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fHr(), tuple10.Item5.SequenceEqual(new(int, bool)[1] { (1, false) }) && tuple7.Item5.Count == 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		(List<int>, List<int>, int, string, List<(int, bool)>) tuple12 = RunClose(8, new FakeWindows
		{
			Found = 0
		}, cameBack: true);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fHS(), tuple12.Item5.SequenceEqual(new(int, bool)[1] { (8, true) }) && tuple12.Item4.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fHs()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		FakeWindows fakeWindows3 = new FakeWindows
		{
			Found = 1
		};
		RunClose(5, fakeWindows3);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fHT(), !fakeWindows3.Asked.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FFb()) && !fakeWindows3.Asked.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.hN()) && fakeWindows3.Asked.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.hk()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		(int, string, List<(int, bool)>) tuple13 = RunPending(1, new RgbLastCloseDto[4]
		{
			null,
			new RgbLastCloseDto
			{
				Seq = 4L,
				Id = 1,
				Done = false
			},
			new RgbLastCloseDto
			{
				Seq = 4L,
				Id = 1,
				Done = false
			},
			new RgbLastCloseDto
			{
				Seq = 4L,
				Id = 1,
				Done = true,
				Result = new RgbCloseResultDto
				{
					Stopped = new List<string> { _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.he() },
					CameBack = true
				}
			}
		});
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fHt(), tuple13.Item1 == 4 && tuple13.Item3.SequenceEqual(new(int, bool)[1] { (1, true) }) && tuple13.Item2.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fHU()) && tuple13.Item2.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fHs()), tuple13.Item2);
		(int, string, List<(int, bool)>) tuple14 = RunPending(1, new RgbLastCloseDto[1]
		{
			new RgbLastCloseDto
			{
				Seq = 2L,
				Id = 1,
				Done = true,
				Error = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fHu()
			}
		});
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fHV(), tuple14.Item3.Count == 0 && tuple14.Item2.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fHu()), tuple14.Item2);
		(int, string, List<(int, bool)>) tuple15 = RunPending(1, new RgbLastCloseDto[2]
		{
			new RgbLastCloseDto
			{
				Seq = 2L,
				Id = 1
			},
			new RgbLastCloseDto
			{
				Seq = 3L,
				Id = 1,
				Done = true
			}
		});
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fHv(), tuple15.Item3.Count == 0 && tuple15.Item2.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.doQ()), tuple15.Item2);
		(int, string, List<(int, bool)>) tuple16 = RunPending(1, new RgbLastCloseDto[1]
		{
			new RgbLastCloseDto
			{
				Seq = 2L,
				Id = 1
			}
		});
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fHW(), tuple16.Item3.Count == 0 && tuple16.Item1 == 35 && tuple16.Item2.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BPh()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fHw() + tuple16.Item1);
	}

	private static (int Polls, string Outcome, List<(int, bool)> Results) RunPending(int id, RgbLastCloseDto?[] script)
	{
		int polls = 0;
		List<(int, bool)> results = new List<(int, bool)>();
		string result = new RgbConflictCloser(() => new FakeWindows
		{
			Found = 1,
			AliveFor = 1000
		}, (int _) => Task.FromResult(new NetworkHelperClient.RgbReply(Reached: true, Ok: true, OldHelper: false, null, null, null)), delegate
		{
		}, (int _) => Task.CompletedTask, delegate(int cid, bool back)
		{
			results.Add((cid, back));
		}, delegate
		{
			RgbLastCloseDto lastClose = script[Math.Min(polls, script.Length - 1)];
			polls++;
			return Task.FromResult(new NetworkHelperClient.RgbReply(Reached: true, Ok: true, OldHelper: false, null, new RgbStatusDto
			{
				LastClose = lastClose
			}, null));
		}).RunAsync(RgbConflictTable.Close(id)).GetAwaiter().GetResult();
		return (Polls: polls, Outcome: result, Results: results);
	}

	private static void UsbRecovery(RgbTest t)
	{
		World world = Ready();
		string text = JsonSerializer.Serialize(world.Settings.Rgb);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fHX(), world.Hub.BuildWebState().UsbRecoveryAvailable && !world.Link.Calls.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fHx()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		world.Hub.RequestUsbRecovery();
		world.Hub.RequestUsbRecovery();
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fHY(), world.Hub.BuildWebState().UsbRecoveryState == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fHy() && !world.Hub.BuildWebState().UsbRecoveryAvailable, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		world.Link.Reply = (string op) => Reply((op == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fHx()) ? State(1L, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fHy(), 100L) : State(0L, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ny(), 100L));
		world.Hub.Step();
		t.Eq(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fHZ(), 1, world.Link.Calls.Count((string x) => x == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fHx()));
		world.Link.Reply = (string _) => Reply(State(1L, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fhA(), 100L));
		world.Clock.Advance(5000L);
		world.Hub.Step();
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fHz(), world.Hub.BuildWebState().UsbRecoveryState == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fhA() && world.Hub.BuildWebState().UsbRecoveryError == null && text == JsonSerializer.Serialize(world.Settings.Rgb), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		world.Hub.Dispose();
		World world2 = Ready();
		world2.Hub.RequestUsbRecovery();
		world2.Link.Reply = (string op) => (op == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fHx()) ? new NetworkHelperClient.RgbReply(Reached: false, Ok: false, OldHelper: false, null, null, null) : Reply(State(0L, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ny(), 100L));
		world2.Hub.Step();
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fha(), world2.Hub.BuildWebState().UsbRecoveryError == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fDv(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		world2.Link.Reply = (string _) => Reply(State(1L, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fhA(), 100L));
		for (int i = 0; i < 4; i++)
		{
			world2.Clock.Advance(5000L);
			world2.Hub.Step();
		}
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fhB(), world2.Hub.BuildWebState().UsbRecoveryState == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fhA() && world2.Hub.BuildWebState().UsbRecoveryError == null && world2.Link.Calls.Count((string x) => x == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fHx()) == 1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		world2.Hub.Dispose();
		World world3 = Ready();
		world3.Hub.RequestUsbRecovery();
		world3.Link.Reply = (string _) => Reply(State(1L, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gqj(), 100L));
		world3.Hub.Step();
		world3.Link.Reply = (string _) => Reply(State(0L, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ny(), 200L));
		world3.Clock.Advance(5000L);
		world3.Hub.Step();
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fhb(), world3.Hub.BuildWebState().UsbRecoveryError == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fhC() && world3.Hub.BuildWebState().UsbRecoveryAvailable && world3.Link.Calls.Count((string x) => x == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fHx()) == 1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		world3.Hub.RequestRescan();
		world3.Clock.Advance(11000L);
		world3.Hub.Step();
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fhc(), world3.Link.Calls.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.pB()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		world3.Hub.Dispose();
		World world4 = Ready();
		world4.Link.Reply = (string _) => Reply(new RgbStatusDto
		{
			Configured = true,
			Scanned = true
		});
		world4.Clock.Advance(5000L);
		world4.Hub.Step();
		world4.Hub.RequestUsbRecovery();
		world4.Hub.Step();
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fhD(), !world4.Link.Calls.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fHx()) && !world4.Hub.BuildWebState().UsbRecoveryAvailable, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		world4.Hub.Dispose();
		RgbStatusDto rgbStatusDto = State(7L, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.nA(), 100L);
		rgbStatusDto.UsbRecoveryError = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fhd();
		string text2 = JsonSerializer.Serialize(rgbStatusDto);
		RgbStatusDto rgbStatusDto2 = JsonSerializer.Deserialize<RgbStatusDto>(text2);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fhE(), text2.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fhe()) && text2.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fhF()) && rgbStatusDto2.UsbRecoverySequence == 7 && rgbStatusDto2.UsbRecoveryError == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fhd(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		static World Ready()
		{
			World world5 = new World();
			world5.Settings.Rgb.Configured = true;
			world5.Settings.Rgb.Scene = Static(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bDa()).ToDto();
			world5.Link.Reply = (string _) => Reply(State(0L, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ny(), 100L));
			world5.Hub.Start();
			world5.Hub.OnTabShown(visible: true);
			world5.Hub.Step();
			return world5;
		}
		static NetworkHelperClient.RgbReply Reply(RgbStatusDto state)
		{
			return new NetworkHelperClient.RgbReply(Reached: true, Ok: true, OldHelper: false, null, state, null);
		}
		static RgbStatusDto State(long seq = 0L, string stage = "idle", long epoch = 100L)
		{
			return new RgbStatusDto
			{
				Configured = true,
				Scanned = true,
				Policy = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ky(),
				EpochMs = epoch,
				UsbRecoveryAvailable = (stage == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ny()),
				UsbRecoverySequence = seq,
				UsbRecoveryState = stage
			};
		}
	}
}
