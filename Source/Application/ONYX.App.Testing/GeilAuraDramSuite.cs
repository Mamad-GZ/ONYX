using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using ONYX.App.Models;
using ONYX.App.Services;
using ONYX.App.Services.Lighting;
using ONYX.App.Services.Lighting.AuraDram;
using ONYX.Rgb;
using ONYX.Rgb.Testing;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Testing;

public sealed class GeilAuraDramSuite : IRgbSelftestSuite
{
	private sealed class HubWorld : IDisposable
	{
		internal readonly World Native = new World();

		internal readonly AgentSettings Settings = new AgentSettings();

		internal readonly Link Link = new Link();

		internal readonly RgbCoordinator Hub;

		internal HubWorld(bool sdkFixture = true)
		{
			Settings.Rgb.Configured = true;
			Settings.Rgb.RamConsent = true;
			Settings.Rgb.Scene = Scene(Native.Clock, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.HU()).ToDto();
			Link.Status.EpochMs = new DateTimeOffset(Native.Clock.UtcNow).ToUnixTimeMilliseconds() - Native.Clock.NowMs;
			Hub = new RgbCoordinator(new RgbCoordinator.Options
			{
				Settings = () => Settings,
				Save = delegate
				{
				},
				Link = Link,
				Clock = Native.Clock,
				Manual = true,
				Aura = (sdkFixture ? Native.Host : null),
				WindowCloser = () => new NoWindows()
			});
		}

		internal void Start()
		{
			Hub.Start();
			Hub.Step();
			Native.Host.Step();
		}

		internal void Run(int ms)
		{
			Native.Clock.Advance(ms);
			Hub.Step();
			Native.Host.Step();
		}

		public void Dispose()
		{
			Hub.Dispose();
		}
	}

	private sealed class NoWindows : IRgbWindowCloser
	{
		public int RequestClose(IReadOnlyList<string> names)
		{
			return 0;
		}

		public bool AnyAlive(IReadOnlyList<string> names)
		{
			return false;
		}
	}

	private sealed class Link : IRgbHelperLink
	{
		internal readonly RgbStatusDto Status = new RgbStatusDto
		{
			Configured = true,
			Scanned = true,
			LeaseOk = true,
			Policy = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ky(),
			Ram = new RgbRamDto
			{
				AuraScope = 0,
				Consent = true,
				Smbios = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fkL(),
				Sticks = 2,
				Route = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.KA(),
				RouteReady = true,
				AuraAvailable = true
			},
			Transports = new RgbTransportsDto
			{
				Smbus = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gqs()
			}
		};

		internal bool Reached = true;

		internal bool Old;

		internal readonly List<int> Lifecycle = new List<int>();

		internal int RouteCalls;

		internal Action? OnRoute;

		internal bool LoseRouteReply;

		internal string? RouteError;

		private Task<NetworkHelperClient.RgbReply> Reply()
		{
			return Task.FromResult(new NetworkHelperClient.RgbReply(Reached, Ok: true, Old, null, Status, null));
		}

		public Task<NetworkHelperClient.RgbReply> StatusAsync(RgbLeaseDto? lease)
		{
			return Reply();
		}

		public Task<NetworkHelperClient.RgbReply> ApplyAsync(RgbSceneDto scene)
		{
			return Reply();
		}

		public Task<NetworkHelperClient.RgbReply> RescanAsync()
		{
			return Reply();
		}

		public Task<NetworkHelperClient.RgbReply> RamRouteAsync(bool aura)
		{
			RouteCalls++;
			OnRoute?.Invoke();
			if (RouteError != null)
			{
				return Task.FromResult(new NetworkHelperClient.RgbReply(Reached: true, Ok: false, OldHelper: false, RouteError, Status, null));
			}
			if (LoseRouteReply)
			{
				return Task.FromResult(new NetworkHelperClient.RgbReply(Reached: false, Ok: false, OldHelper: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eHy(), null, null));
			}
			Status.Ram.Route = (aura ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.KA() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.jz());
			Status.Ram.RouteReady = false;
			return Reply();
		}

		public Task<NetworkHelperClient.RgbReply> RamConsentAsync(bool on)
		{
			return Reply();
		}

		public Task<NetworkHelperClient.RgbReply> ConflictCloseAsync(int id)
		{
			return Reply();
		}

		public Task<NetworkHelperClient.RgbReply> LifecycleAsync(int value, RgbLeaseDto? lease, TimeSpan? budget = null)
		{
			Lifecycle.Add(value);
			return Reply();
		}
	}

	private sealed class World : IDisposable
	{
		internal readonly FakeClock Clock = new FakeClock(1000000L);

		internal readonly Session Session;

		internal readonly AuraDramHost Host;

		internal int Probes;

		internal int Opens;

		internal AuraDramEnvironmentState Environment = new AuraDramEnvironmentState(null, null, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());

		internal World()
		{
			Session = new Session(Clock);
			Host = new AuraDramHost(new AuraDramHost.Options
			{
				Clock = Clock,
				Manual = true,
				Probe = delegate
				{
					Probes++;
					return Environment;
				},
				Session = delegate
				{
					Opens++;
					return Session;
				}
			});
		}

		internal void Set(RgbScene scene, bool eligible = true, long leaseUntil = long.MaxValue)
		{
			Host.SetInputs(scene, eligible, paused: false, new DateTimeOffset(Clock.UtcNow).ToUnixTimeMilliseconds() - Clock.NowMs, configured: true, leaseUntil);
		}

		internal void Run(int ms)
		{
			Clock.Advance(ms);
			Host.Step();
		}

		public void Dispose()
		{
			Host.Dispose();
		}
	}

	private sealed record Sent(long Sequence, long At, Rgb8[][] Colours)
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gIL());
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ci());
			if (PrintMembers(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool PrintMembers(StringBuilder builder)
		{
			RuntimeHelpers.EnsureSufficientExecutionStack();
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gIl());
			builder.Append(Sequence.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gIM());
			builder.Append(At.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gIm());
			builder.Append(Colours);
			return true;
		}
	}

	private sealed class Session : IAuraDramSession
	{
		[CompilerGenerated]
		private FakeClock _003Cclock_003EP;

		internal AuraDramInfo[] Topology;

		internal readonly List<Sent> Frames;

		internal int Closes;

		internal int Revokes;

		internal bool Release;

		internal bool FailWrite;

		public Session(FakeClock clock)
		{
			_003Cclock_003EP = clock;
			Topology = new AuraDramInfo[2]
			{
				new AuraDramInfo(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fKU(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fKu(), 8),
				new AuraDramInfo(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fKV(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fKv(), 8)
			};
			Frames = new List<Sent>();
			Release = true;

		}

		public AuraDramInfo[] Open()
		{
			return Topology;
		}

		public void Write(Rgb8[][] frames, long sequence)
		{
			if (FailWrite)
			{
				throw new IOException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gIN());
			}
			Frames.Add(new Sent(sequence, _003Cclock_003EP.NowMs, frames.Select((Rgb8[] f) => f.ToArray()).ToArray()));
		}

		public void Revoke()
		{
			Revokes++;
		}

		public AuraDramClose Close()
		{
			Closes++;
			return new AuraDramClose(Ended: true, Release, !Release, Release ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fkx());
		}
	}

	private sealed class Api : IAuraApi, IDisposable
	{
		internal readonly Device[] Modules;

		internal string Mode = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();

		internal bool ReverseEnumeration;

		internal bool FailAcquire;

		internal bool FailApply;

		internal bool FailRelease;

		internal uint[]? Types;

		internal bool EmptyBoard;

		internal int FirstApplyWrites = -1;

		internal int Writes;

		internal int Applies;

		internal int Releases;

		internal int Disposals;

		internal Action? OnWrite;

		internal Api(int count = 2, int leds = 8)
		{
			Api api = this;
			Modules = (from i in Enumerable.Range(0, count)
				select new Device(api, i, leds)).ToArray();
		}

		public void Acquire()
		{
			if (FailAcquire)
			{
				throw new IOException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gIn());
			}
		}

		public IReadOnlyList<IAuraDevice> EnumerateDram()
		{
			string mode = Mode;
			if (!(mode == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fcl()))
			{
				if (!(mode == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fpJ()))
				{
					if (!(mode == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fko()))
					{
						if (mode == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fkP())
						{
							return new Device[2]
							{
								Modules[0],
								Modules[0]
							};
						}
						if (!ReverseEnumeration)
						{
							return Modules;
						}
						return Enumerable.Reverse(Modules).ToArray();
					}
					return new Device[3]
					{
						Modules[0],
						Modules[1],
						Modules[0]
					};
				}
				return new Device[1] { Modules[0] };
			}
			return Array.Empty<IAuraDevice>();
		}

		public void Release()
		{
			Releases++;
			if (FailRelease)
			{
				throw new IOException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fkx());
			}
		}

		public void Dispose()
		{
			Disposals++;
		}
	}

	private sealed class Device : IAuraDevice
	{
		private readonly Api _api;

		private readonly int _index;

		internal long IdentityValue;

		internal readonly Pixel[] Pixels;

		public long Identity => IdentityValue;

		public string Name
		{
			get
			{
				if (!(_api.Mode == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fkQ()))
				{
					if (!(_api.Mode == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fLI()))
					{
						return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gIO() + _index;
					}
					return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gIo();
				}
				return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
			}
		}

		public uint Type
		{
			get
			{
				uint[] types = _api.Types;
				if (types == null)
				{
					if (!(_api.Mode == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fkR()))
					{
						return 458752u;
					}
					return 65536u;
				}
				return types[_index];
			}
		}

		public uint Width
		{
			get
			{
				if (!(_api.Mode == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gIP()))
				{
					return 8u;
				}
				return 9u;
			}
		}

		public uint Height => 1u;

		public IReadOnlyList<IAuraLight> Lights
		{
			get
			{
				if (!_api.EmptyBoard || Type != 65536)
				{
					if (!(_api.Mode == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fkq()))
					{
						if (!(_api.Mode == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gIp()))
						{
							if (!(_api.Mode == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fkp()))
							{
								return Pixels;
							}
							return _api.Modules[0].Pixels;
						}
						return Pixels.Take(7).ToArray();
					}
					return Array.Empty<IAuraLight>();
				}
				return Array.Empty<IAuraLight>();
			}
		}

		internal Device(Api api, int index, int leds)
		{
			_api = api;
			_index = index;
			IdentityValue = 100 + index;
			Pixels = (from i in Enumerable.Range(0, leds)
				select new Pixel(api, index * 1000 + i + 1000)).ToArray();
		}

		public void Apply()
		{
			if (_api.FirstApplyWrites < 0)
			{
				_api.FirstApplyWrites = _api.Writes;
			}
			if (_api.FailApply)
			{
				throw new IOException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gIQ());
			}
			_api.Applies++;
		}
	}

	private sealed class Pixel : IAuraLight
	{
		[CompilerGenerated]
		private Api _003Capi_003EP;

		[CompilerGenerated]
		private long _003Cidentity_003EP;

		private readonly byte[] _rgb;

		public long Identity => _003Cidentity_003EP;

		internal Rgb8 Colour => new Rgb8(_rgb[0], _rgb[1], _rgb[2]);

		public Pixel(Api api, long identity)
		{
			_003Capi_003EP = api;
			_003Cidentity_003EP = identity;
			_rgb = new byte[3];

		}

		public void SetChannel(int channel, byte value)
		{
			_rgb[channel] = value;
			_003Capi_003EP.Writes++;
			_003Capi_003EP.OnWrite?.Invoke();
		}
	}

	public string Name => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fKe();

	public int Order => 81;

	public RgbHostKind Host => RgbHostKind.App;

	public void Run(RgbTest t)
	{
		Withdrawn(t);
		Cohort(t);
		Native(t);
		Motion(t);
		Ownership(t);
		Power(t);
		Coordinator(t);
		RouteSwitch(t);
		ServiceIdentity(t);
		UnifiedAsus(t);
	}

	private static void Withdrawn(RgbTest t)
	{
		using HubWorld hubWorld = new HubWorld(sdkFixture: false);
		hubWorld.Settings.Rgb.Scene.SystemPower = true;
		hubWorld.Start();
		hubWorld.Hub.SetRamRoute(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.KA());
		hubWorld.Run(34);
		RgbWebStateDto rgbWebStateDto = hubWorld.Hub.BuildWebState();
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fKF(), hubWorld.Native.Probes == 0 && hubWorld.Native.Opens == 0 && hubWorld.Link.RouteCalls == 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		string row = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fKf();
		RgbWebRamDto ram = rgbWebStateDto.Ram;
		t.Check(row, ram != null && ram.Route == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.jz() && !ram.AuraAvailable && !ram.RouteBusy && ram.RouteIssue == null, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fKG(), hubWorld.Link.Lifecycle.Contains(1), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
	}

	private static void ServiceIdentity(RgbTest t)
	{
		string[] roots = new string[2]
		{
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aiP(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aio()
		};
		string row = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fKg();
		(string, string) tuple = Proof(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fKH(), 123L, 0, null);
		t.Check(row, tuple.Item1 == null && tuple.Item2 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fKh(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		string row2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fKI();
		tuple = Proof(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), 0L, 5, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fKi());
		int num = ((tuple.Item1 == null && tuple.Item2.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fKJ())) ? 1 : 0);
		t.Check(row2, (byte)num != 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fKj(), Proof(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), 0L, 5, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fKH()).Error == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EzM(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		string[] array = new string[8]
		{
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fKK(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fKk(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fKL(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fKl(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fKM(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fKm(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fKN()
		};
		for (int i = 0; i < array.Length; i++)
		{
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fKn() + i, Proof(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), 0L, 5, array[i]).Error == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EzM(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		}
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fKO(), Proof(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fKo(), 123L, 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fKH()).Error == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EzL(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fKP(), Proof(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fKo(), 0L, 5, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fKi()).Error == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fKp(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fKQ(), Proof(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fKH(), 0L, 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fKH()).Error == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EzL(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fKq(), Proof(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), 0L, 87, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fKH()).Error == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fKR(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fKr(), Proof(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fKH(), 123L, 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fKH(), 43u).Error == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ezk(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fKS(), Proof(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fKH(), 123L, 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fKH(), 42u, 1u).Error == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ezk(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		using (HubWorld hubWorld = new HubWorld())
		{
			hubWorld.Link.Status.Ram.Route = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.jz();
			hubWorld.Link.Status.Devices = new List<RgbDeviceDto>
			{
				new RgbDeviceDto
				{
					Family = RgbFamily.AuraUsb.ToString(),
					Id = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fKs(),
					Groups = new List<string>
					{
						_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JH(),
						_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Jh()
					}
				}
			};
			hubWorld.Start();
			hubWorld.Hub.SetRamRoute(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.KA());
			hubWorld.Run(0);
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fKT(), hubWorld.Link.RouteCalls == 1 && hubWorld.Native.Opens == 0 && hubWorld.Hub.BuildWebState().Ram.RouteBusy, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			hubWorld.Link.Status.Ram.RouteReady = true;
			hubWorld.Link.Status.Ram.AuraScope = 3;
			hubWorld.Native.Session.Topology = Combined();
			hubWorld.Run(1500);
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fKt(), hubWorld.Native.Opens == 1 && hubWorld.Native.Session.Frames.Count > 0 && hubWorld.Hub.BuildWebState().Devices.Where(delegate(RgbWebDeviceDto d)
			{
				string id = d.Id;
				return (id == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JI() || id == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Jh() || id == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ji()) ? true : false;
			}).All((RgbWebDeviceDto d) => d.State == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		}
		(string? Error, string Identity) Proof(string image, long created, int error, string? config, uint after = 42u, uint state = 4u)
		{
			return AuraDramEnvironment.ServiceIdentity(42u, state, after, image, created, error, config, roots);
		}
	}

	private static AuraDramInfo[] Combined()
	{
		return new AuraDramInfo[4]
		{
			new AuraDramInfo(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fKU(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fKu(), 8),
			new AuraDramInfo(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fKV(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fKv(), 8),
			new AuraDramInfo(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fKW(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fKw(), 15, 69632u),
			new AuraDramInfo(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fKX(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FwZ(), 4, 131072u)
		};
	}

	private static void UnifiedAsus(RgbTest t)
	{
		using (World world = new World())
		{
			world.Session.Topology = Combined();
			world.Host.SetInputs(Scene(world.Clock, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.HU()), eligible: true, paused: false, 0L, configured: true, long.MaxValue, 3, 2);
			world.Run(0);
			Rgb8[][] first = world.Session.Frames.Last().Colours;
			world.Run(100);
			Rgb8[][] next = world.Session.Frames.Last().Colours;
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fKx(), first.Length == 4 && first.Select((Rgb8[] f) => f.Length).SequenceEqual(new int[4] { 8, 8, 15, 4 }) && Enumerable.Range(0, 4).All((int i) => !first[i].SequenceEqual(next[i])), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			RgbWebStateDto rgbWebStateDto = new RgbWebStateDto
			{
				On = true,
				Conflict = new RgbWebConflictDto
				{
					Id = 1,
					Name = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.hE(),
					CanClose = true
				},
				Ram = new RgbWebRamDto
				{
					Route = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.KA(),
					AuraAvailable = true,
					Name = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.jL()
				}
			};
			world.Host.Decorate(rgbWebStateDto);
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fKY(), rgbWebStateDto.Devices.Count == 3 && rgbWebStateDto.Devices.All((RgbWebDeviceDto d) => d.State == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT()) && rgbWebStateDto.Devices.Single((RgbWebDeviceDto d) => d.Id == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JI()).Count == 2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fKy(), rgbWebStateDto.Conflict == null, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			RgbSceneDto rgbSceneDto = Scene(world.Clock, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.HU()).ToDto();
			Dictionary<string, bool> obj = new Dictionary<string, bool>
			{
				[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JI()] = false,
				[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Jh()] = true
			};
			string reason = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ji();
			obj[reason] = false;
			rgbSceneDto.DevOn = obj;
			RgbSceneValidator.TryParse(rgbSceneDto, world.Clock.UtcNow, out var scene, out reason);
			world.Host.SetInputs(scene, eligible: true, paused: false, 0L, configured: true, long.MaxValue, 3, 2);
			world.Run(100);
			Rgb8[][] colours = world.Session.Frames.Last().Colours;
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fKZ(), colours[0].All((Rgb8 c) => c == default(Rgb8)) && colours[1].All((Rgb8 c) => c == default(Rgb8)) && colours[2].Any((Rgb8 c) => c != default(Rgb8)) && colours[3].All((Rgb8 c) => c == default(Rgb8)), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		}
		string[] array = new string[3]
		{
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fKz(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fkA(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fka()
		};
		foreach (string mode in array)
		{
			using World world2 = new World();
			world2.Session.Topology = Combined().Where(delegate(AuraDramInfo d, int i)
			{
				if (mode == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fKz())
				{
					return d.Type != 131072;
				}
				return (mode == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fkA()) ? (d.Type != 69632) : (i != 1);
			}).ToArray();
			world2.Host.SetInputs(Scene(world2.Clock, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.HU()), eligible: true, paused: false, 0L, configured: true, long.MaxValue, 3, 2);
			world2.Run(0);
			RgbWebStateDto rgbWebStateDto2 = new RgbWebStateDto
			{
				Ram = new RgbWebRamDto
				{
					Route = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.KA(),
					AuraAvailable = true
				}
			};
			world2.Host.Decorate(rgbWebStateDto2);
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fkB() + mode + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fkb(), world2.Session.Frames.Count == 0 && world2.Session.Closes == 1 && rgbWebStateDto2.Devices.Any((RgbWebDeviceDto d) => d.Issue != null && d.State == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.My()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		}
		using (World world3 = new World())
		{
			world3.Set(Scene(world3.Clock, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.HU()));
			world3.Run(0);
			int count = world3.Session.Frames.Count;
			world3.Host.SetInputs(Scene(world3.Clock, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.HU()), eligible: true, paused: false, 0L, configured: true, long.MaxValue, 2, 2);
			world3.Run(100);
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fkC(), world3.Session.Frames.Count == count && world3.Session.Closes == 1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		}
		using (HubWorld hubWorld = new HubWorld())
		{
			hubWorld.Link.Status.Ram.AuraScope = null;
			hubWorld.Start();
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fkc(), hubWorld.Native.Opens == 0 && hubWorld.Hub.BuildWebState().Ram.RouteIssue == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EzO(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		}
		Api api = new Api(5);
		api.Types = new uint[5] { 458752u, 458752u, 65536u, 69632u, 131072u };
		api.EmptyBoard = true;
		AuraDramNativeSession session = new AuraDramNativeSession(() => api, () => true, delegate
		{
		});
		AuraDramInfo[] array2 = session.Open();
		Rgb8[][] frames = array2.Select((AuraDramInfo d) => Enumerable.Repeat(new Rgb8(11, 29, 71), d.Leds).ToArray()).ToArray();
		session.Write(frames, 1L);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fkD(), array2.Length == 4 && array2.Select((AuraDramInfo d) => d.Type).SequenceEqual(new uint[4] { 458752u, 458752u, 69632u, 131072u }), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fkd(), api.FirstApplyWrites == 96 && api.Applies == 4, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		api.Modules[4].IdentityValue++;
		int writes = api.Writes;
		t.Throws<InvalidDataException>(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fkE(), delegate
		{
			session.Write(frames, 2L);
		});
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fke(), api.Writes == writes, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		session.Close();
		bool ok = false;
		try
		{
			AuraSdkImage.Resolve(new string[2]
			{
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fkF(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fkf()
			});
		}
		catch (FileNotFoundException)
		{
			ok = true;
		}
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fkG(), ok, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		using World world4 = new World();
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fkg(), RgbCoordinator.SelectAuraTestHost(manual: false, world4.Host) == null, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fkH(), RgbCoordinator.SelectAuraTestHost(manual: true, null) == null, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fkh(), RgbCoordinator.SelectAuraTestHost(manual: true, world4.Host) == world4.Host, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
	}

	private static RgbScene Scene(FakeClock clock, string fx = "wave", string? premium = null)
	{
		RgbSceneDto rgbSceneDto = RgbScene.Default.ToDto();
		rgbSceneDto.On = true;
		rgbSceneDto.PowerFx = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kw();
		rgbSceneDto.SystemPower = false;
		rgbSceneDto.Looks[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.KE()] = new RgbLookDto
		{
			Fx = fx,
			Color = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fkI(),
			Bright = 85,
			Speed = 60
		};
		rgbSceneDto.Prem = new RgbPremDto
		{
			Active = premium,
			Bright = 70
		};
		if (!RgbSceneValidator.TryParse(rgbSceneDto, clock.UtcNow, out var scene, out var reason))
		{
			throw new InvalidOperationException(reason);
		}
		return scene;
	}

	private static SmbiosInfo Inventory(string vendor = "Golden Empire", string part = "CL40-40-40 D5-4800", int count = 2, string board = "PRIME H610M-A WIFI")
	{
		return new SmbiosInfo(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FBk(), board, Enumerable.Range(0, count).Select(delegate(int i)
		{
			string text = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gIS();
			int num = i;
			return new SmbiosMemory(text + num, vendor, part, 34, 9);
		}).ToArray());
	}

	private static void Cohort(RgbTest t)
	{
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fki(), GeilAuraDramCohort.Matches(Inventory(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fkJ(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.etf(), 2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fg())) && GeilAuraDramCohort.Matches(Inventory(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.jL(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.etf(), 2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fg())), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fkj(), !GeilAuraDramCohort.Matches(Inventory(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fkJ(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.etf(), 1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fg())) && !GeilAuraDramCohort.Matches(Inventory(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fkJ(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.etf(), 3, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fg())) && !GeilAuraDramCohort.Matches(Inventory(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fkJ(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fkK(), 2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fg())) && !GeilAuraDramCohort.Matches(Inventory(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fkJ(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.etf(), 2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fbg())) && !GeilAuraDramCohort.Matches(Inventory(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.IH(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.etf(), 2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fg())), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fkk(), !RgbRamClass.Supported(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fkL()) && RgbRamClass.Display(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fkL()) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.jL(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
	}

	private static Rgb8[][] Pair(Rgb8 a, Rgb8 b)
	{
		return new Rgb8[2][]
		{
			Enumerable.Repeat(a, 8).ToArray(),
			Enumerable.Repeat(b, 8).ToArray()
		};
	}

	private static void Native(RgbTest t)
	{
		Api api = new Api();
		bool live = true;
		AuraDramNativeSession session = new AuraDramNativeSession(() => api, () => live, delegate
		{
		});
		AuraDramInfo[] source = session.Open();
		Rgb8[][] pair = Pair(new Rgb8(byte.MaxValue, 0, 0), new Rgb8(0, 0, byte.MaxValue));
		session.Write(pair, 1L);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fkl(), source.Select((AuraDramInfo d) => d.Id).SequenceEqual(new string[2]
		{
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fKU(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fKV()
		}) && source.All((AuraDramInfo d) => d.Leds == 8), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fkM(), api.Modules[0].Pixels.All((Pixel p) => p.Colour == new Rgb8(byte.MaxValue, 0, 0)) && api.Modules[1].Pixels.All((Pixel p) => p.Colour == new Rgb8(0, 0, byte.MaxValue)), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		int writes = api.Writes;
		int applies = api.Applies;
		session.Write(pair, 2L);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fkm(), api.Writes == writes && api.Applies == applies, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		session.Write(Pair(new Rgb8(0, 0, byte.MaxValue), new Rgb8(byte.MaxValue, 0, 0)), 3L);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fkN(), api.Modules[0].Pixels.All((Pixel p) => p.Colour == new Rgb8(0, 0, byte.MaxValue)) && api.Modules[1].Pixels.All((Pixel p) => p.Colour == new Rgb8(byte.MaxValue, 0, 0)), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		Rgb8[] array = (from i in Enumerable.Range(0, 8)
			select new Rgb8((byte)(i * 23), (byte)(255 - i * 17), (byte)(i * 9))).ToArray();
		session.Write(new Rgb8[2][]
		{
			array,
			Enumerable.Reverse(array).ToArray()
		}, 4L);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fkn(), api.Modules[0].Pixels.Select((Pixel p) => p.Colour).SequenceEqual(array) && api.Modules[1].Pixels.Select((Pixel p) => p.Colour).SequenceEqual(Enumerable.Reverse(array)), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		live = false;
		Exception ex = session.Close();
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fkO(), ex == null && session.Released && api.Releases == 1 && api.Disposals == 1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		string[] array2 = new string[7]
		{
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fcl(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fko(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fkP(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fkp(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fkQ(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fkq(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fkR()
		};
		foreach (string text in array2)
		{
			api = new Api();
			api.Mode = text;
			session = new AuraDramNativeSession(() => api, () => true, delegate
			{
			});
			bool flag = false;
			try
			{
				session.Open();
			}
			catch (InvalidDataException)
			{
				flag = true;
			}
			session.Close();
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fkr() + text + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fkS(), flag && api.Writes == 0 && api.Releases == 1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		}
		api = new Api
		{
			ReverseEnumeration = true
		};
		session = new AuraDramNativeSession(() => api, () => true, delegate
		{
		});
		session.Open();
		session.Write(pair, 1L);
		session.Close();
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fks(), api.Modules[0].Pixels.All((Pixel p) => p.Colour.R == byte.MaxValue) && api.Modules[1].Pixels.All((Pixel p) => p.Colour.B == byte.MaxValue), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		api = new Api();
		live = true;
		session = new AuraDramNativeSession(() => api, () => live, delegate
		{
		});
		session.Open();
		api.OnWrite = delegate
		{
			live = false;
		};
		t.Throws<OperationCanceledException>(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fkT(), delegate
		{
			session.Write(pair, 1L);
		});
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fkt(), api.Writes == 1 && api.Applies == 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		session.Close();
		api = new Api();
		session = new AuraDramNativeSession(() => api, () => true, delegate
		{
		});
		session.Open();
		api.Modules[1].IdentityValue++;
		t.Throws<InvalidDataException>(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fkU(), delegate
		{
			session.Write(pair, 1L);
		});
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fku(), api.Writes == 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		session.Close();
		api = new Api
		{
			FailAcquire = true
		};
		session = new AuraDramNativeSession(() => api, () => true, delegate
		{
		});
		t.Throws<IOException>(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fkV(), delegate
		{
			session.Open();
		});
		session.Close();
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fkv(), api.Releases == 1 && api.Disposals == 1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		api = new Api
		{
			FailApply = true,
			FailRelease = true
		};
		session = new AuraDramNativeSession(() => api, () => true, delegate
		{
		});
		session.Open();
		t.Throws<IOException>(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fkW(), delegate
		{
			session.Write(pair, 1L);
		});
		t.Throws<InvalidDataException>(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fkw(), delegate
		{
			session.Write(pair, 2L);
		});
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fkX(), session.Close()?.Message == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fkx() && !session.Released && api.Disposals == 1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		api = new Api();
		session = new AuraDramNativeSession(() => api, () => true, delegate
		{
		});
		session.Open();
		t.Throws<InvalidDataException>(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fkY(), delegate
		{
			session.Write(new Rgb8[2][]
			{
				new Rgb8[1],
				new Rgb8[8]
			}, 1L);
		});
		session.Close();
		api = new Api();
		session = new AuraDramNativeSession(() => api, () => true, delegate(string stage)
		{
			if (stage == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eaH())
			{
				throw new IOException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gIq());
			}
		});
		session.Open();
		session.Close();
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fky(), api.Releases == 1 && api.Disposals == 1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
	}

	private static void RouteSwitch(RgbTest t)
	{
		string[] array = new string[2]
		{
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ja(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.jB()
		};
		foreach (string text in array)
		{
			using HubWorld hubWorld = new HubWorld();
			hubWorld.Link.Status.Ram.Smbios = text;
			hubWorld.Start();
			RgbWebStateDto rgbWebStateDto = hubWorld.Hub.BuildWebState();
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fkZ() + text + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fkz(), hubWorld.Native.Opens == 0 && rgbWebStateDto.Ram.NeedsConsent && !rgbWebStateDto.Ram.Consent, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			hubWorld.Hub.SetRamConsent(on: true);
			hubWorld.Run(0);
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fkZ() + text + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fLA(), hubWorld.Native.Opens == 1 && hubWorld.Native.Session.Frames.Count > 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			RgbSettings rgbSettings = JsonSerializer.Deserialize<RgbSettings>(JsonSerializer.Serialize(hubWorld.Settings.Rgb));
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fkZ() + text + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fLa(), rgbSettings.AuraLightingConsent && rgbSettings.RamConsent, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			hubWorld.Hub.SetRamConsent(on: false);
			hubWorld.Run(0);
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fkZ() + text + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fLB(), !hubWorld.Settings.Rgb.AuraLightingConsent && hubWorld.Native.Session.Closes > 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		}
		using (HubWorld hubWorld2 = new HubWorld())
		{
			hubWorld2.Link.Status.Ram.Smbios = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ja();
			hubWorld2.Start();
			hubWorld2.Hub.SetRamConsent(on: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.jz());
			hubWorld2.Run(0);
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fLb(), !hubWorld2.Settings.Rgb.AuraLightingConsent && hubWorld2.Native.Opens == 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		}
		array = new string[3]
		{
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fLC(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fLc(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fLD()
		};
		foreach (string text2 in array)
		{
			using HubWorld hubWorld3 = new HubWorld();
			hubWorld3.Settings.Rgb.Scene.SystemPower = true;
			if (text2 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fLC())
			{
				hubWorld3.Settings.Rgb.RamConsent = false;
				hubWorld3.Link.Status.Ram.Consent = false;
			}
			if (text2 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fLc())
			{
				hubWorld3.Link.Status.Ram.Smbios = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ja();
			}
			if (text2 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fLD())
			{
				hubWorld3.Link.Status.Ram.Tripped = true;
			}
			hubWorld3.Start();
			hubWorld3.Run(34);
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fkZ() + text2 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fLd(), hubWorld3.Native.Opens == 0 && hubWorld3.Link.Lifecycle.Contains(1), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		}
		string alias = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.hQ();
		bool aliasQueried = false;
		AuraDramEnvironmentState auraDramEnvironmentState = AuraDramEnvironment.ProbeOwnerServices(delegate(string name)
		{
			if (name == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gIs())
			{
				aliasQueried = true;
				return (State: 4u, Error: 0);
			}
			return (State: 0u, Error: 1060);
		}, (string name) => (name == alias) ? (Key: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gIs(), Error: 0) : (Key: null, Error: 1060), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fLE(), aliasQueried && (object)auraDramEnvironmentState != null && auraDramEnvironmentState.Error == null && auraDramEnvironmentState.Owner == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.hO(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fLe(), (object)AuraDramEnvironment.ProbeOwnerServices((string _) => (State: 0u, Error: 1060), (string _) => ((string? Key, int Error))(Key: null, Error: 1060), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()) == null, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		bool stoppedAliasQueried = false;
		AuraDramEnvironmentState auraDramEnvironmentState2 = AuraDramEnvironment.ProbeOwnerServices(delegate(string name)
		{
			if (name == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gIT())
			{
				stoppedAliasQueried = true;
				return (State: 1u, Error: 0);
			}
			return (State: 0u, Error: 1060);
		}, (string name) => (name == alias) ? (Key: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gIT(), Error: 0) : (Key: null, Error: 1060), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fLF(), stoppedAliasQueried && (object)auraDramEnvironmentState2 == null, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		string row = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fLf();
		AuraDramEnvironmentState auraDramEnvironmentState3 = AuraDramEnvironment.ProbeOwnerServices((string _) => (State: 0u, Error: 1060), (string _) => ((string? Key, int Error))(Key: null, Error: 5), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(row, (object)auraDramEnvironmentState3 != null && auraDramEnvironmentState3.Error == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ezj(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		string row2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fLG();
		auraDramEnvironmentState3 = AuraDramEnvironment.ProbeOwnerServices((string _) => (State: 0u, Error: 5), (string _) => ((string? Key, int Error))(Key: null, Error: 1060), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(row2, (object)auraDramEnvironmentState3 != null && auraDramEnvironmentState3.Error == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ezj(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fLg(), AuraDramEnvironment.RamOwners().Any((RgbConflictSourceDef s) => s.Id == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.hn()) && AuraDramEnvironment.RamOwners().All(delegate(RgbConflictSourceDef s)
		{
			string id2 = s.Id;
			return (!(id2 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.hd()) && !(id2 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.hD())) || 1 == 0;
		}), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		(int, int)[] array2 = new(int, int)[3]
		{
			(0, 8),
			(17, 8),
			(1, 301)
		};
		for (int j = 0; j < array2.Length; j++)
		{
			(int, int) tuple = array2[j];
			Api api = new Api(tuple.Item1, tuple.Item2);
			AuraDramNativeSession auraDramNativeSession = new AuraDramNativeSession(() => api, () => true, delegate
			{
			});
			bool flag = false;
			try
			{
				auraDramNativeSession.Open();
			}
			catch (InvalidDataException)
			{
				flag = true;
			}
			auraDramNativeSession.Close();
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fLH() + tuple.Item1 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bw() + tuple.Item2, flag && api.Writes == 0 && api.Releases == 1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		}
		using (World world = new World())
		{
			world.Session.Topology = Enumerable.Range(0, 4).Select(delegate(int num2)
			{
				string text3 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gIR();
				int num5 = num2;
				string id = text3 + num5;
				string text4 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gIr();
				num5 = num2;
				return new AuraDramInfo(id, text4 + num5, 8 + num2 * 2);
			}).ToArray();
			world.Set(Scene(world.Clock, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.HU()));
			world.Run(0);
			world.Run(34);
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fLh(), world.Session.Frames.Count == 2 && world.Session.Frames.All((Sent f) => f.Colours.Select((Rgb8[] c) => c.Length).SequenceEqual(new int[4] { 8, 10, 12, 14 })), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		}
		int[] array3 = new int[3] { 1, 4, 8 };
		for (int k = 0; k < array3.Length; k++)
		{
			int num3 = array3[k];
			Api api2 = new Api(num3, 12)
			{
				Mode = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fLI()
			};
			AuraDramNativeSession auraDramNativeSession2 = new AuraDramNativeSession(() => api2, () => true, delegate
			{
			});
			AuraDramInfo[] array4 = auraDramNativeSession2.Open();
			Rgb8[][] frames = array4.Select((AuraDramInfo d, int num2) => Enumerable.Repeat(new Rgb8((byte)(30 + num2), 50, 70), d.Leds).ToArray()).ToArray();
			auraDramNativeSession2.Write(frames, 1L);
			auraDramNativeSession2.Close();
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fLi() + num3 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fLJ(), array4.Length == num3 && array4.All((AuraDramInfo d) => d.Leds == 12) && api2.Applies == num3 && api2.Writes == num3 * 12 * 3, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		}
		HubWorld w = new HubWorld();
		try
		{
			w.Link.Status.Ram.Route = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.jz();
			w.Start();
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fLj(), w.Native.Opens == 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			w.Hub.SetRamRoute(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.KA());
			w.Run(0);
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fLK(), w.Link.RouteCalls == 1 && w.Native.Opens == 0 && w.Hub.BuildWebState().Ram.RouteBusy, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			w.Link.Status.Ram.RouteReady = true;
			w.Run(1500);
			w.Run(0);
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fLk(), w.Native.Opens == 1 && !w.Hub.BuildWebState().Ram.RouteBusy, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			bool closedBeforeRpc = false;
			w.Link.OnRoute = delegate
			{
				closedBeforeRpc = w.Native.Session.Closes > 0;
			};
			w.Hub.SetRamRoute(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.jz());
			w.Run(0);
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fLL(), closedBeforeRpc && w.Link.RouteCalls == 2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		}
		finally
		{
			if (w != null)
			{
				((IDisposable)w).Dispose();
			}
		}
		using (HubWorld hubWorld4 = new HubWorld())
		{
			hubWorld4.Link.Status.Ram.Route = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.jz();
			hubWorld4.Start();
			hubWorld4.Link.RouteError = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fLl();
			hubWorld4.Hub.SetRamRoute(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.KA());
			hubWorld4.Run(0);
			string row3 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fLM();
			int num4;
			RgbWebRamDto ram;
			if (hubWorld4.Native.Opens == 0)
			{
				ram = hubWorld4.Hub.BuildWebState().Ram;
				num4 = ((ram != null && ram.Route == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.jz() && !ram.RouteBusy && ram.RouteIssue == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ext()) ? 1 : 0);
			}
			else
			{
				num4 = 0;
			}
			t.Check(row3, (byte)num4 != 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			hubWorld4.Link.RouteError = null;
			hubWorld4.Hub.SetRamRoute(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.jz());
			hubWorld4.Run(0);
			hubWorld4.Link.Status.Ram.RouteReady = true;
			hubWorld4.Run(1500);
			string row4 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fLm();
			ram = hubWorld4.Hub.BuildWebState().Ram;
			t.Check(row4, ram != null && ram.Route == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.jz() && !ram.RouteBusy && ram.RouteIssue == null, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		}
		using (HubWorld hubWorld5 = new HubWorld())
		{
			hubWorld5.Start();
			hubWorld5.Link.LoseRouteReply = true;
			hubWorld5.Hub.SetRamRoute(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.jz());
			hubWorld5.Run(0);
			int count = hubWorld5.Native.Session.Frames.Count;
			hubWorld5.Run(60000);
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fLN(), hubWorld5.Native.Session.Closes == 1 && hubWorld5.Native.Opens == 1 && hubWorld5.Native.Session.Frames.Count == count && hubWorld5.Hub.BuildWebState().Ram.RouteIssue == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fLn(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		}
		using HubWorld hubWorld6 = new HubWorld();
		hubWorld6.Start();
		hubWorld6.Native.Session.Release = false;
		hubWorld6.Hub.SetRamRoute(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.jz());
		hubWorld6.Run(0);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fLO(), hubWorld6.Link.RouteCalls == 0 && hubWorld6.Hub.BuildWebState().Ram.RouteIssue == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fLo(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
	}

	private static void Motion(RgbTest t)
	{
		string[] array = new string[5]
		{
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.HT(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ht(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.HU(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Hu(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.HV()
		};
		foreach (string text in array)
		{
			using World world = new World();
			RgbScene scene = Scene(world.Clock, text);
			world.Host.SetAudio(default(RgbAudio));
			world.Set(scene);
			world.Run(0);
			int count = world.Session.Frames.Count;
			List<string> list = world.Session.Frames.Select((Sent f) => string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), f.Colours.SelectMany((Rgb8[] c) => c).Select(delegate(Rgb8 c)
			{
				Rgb8 rgb2 = c;
				return rgb2.ToHex();
			}))).ToList();
			for (int j = 0; j < 90; j++)
			{
				world.Clock.Advance(34L);
				world.Host.SetAudio(default(RgbAudio));
				world.Host.Step();
			}
			list.AddRange(world.Session.Frames.Select((Sent f) => string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), f.Colours.SelectMany((Rgb8[] c) => c).Select(delegate(Rgb8 c)
			{
				Rgb8 rgb = c;
				return rgb.ToHex();
			}))));
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fLP() + text + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fLp(), world.Session.Frames.Count >= count && world.Session.Frames.All((Sent f) => f.Colours.Length == 2 && f.Colours.All((Rgb8[] c) => c.Length == 8)), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fLP() + text + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fLQ(), world.Session.Frames.Select((Sent f) => f.Sequence).SequenceEqual(Enumerable.Range(1, world.Session.Frames.Count).Select((Func<int, long>)((int num7) => num7))), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			if (text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.HU() || text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Hu() || ((text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ht()) ? true : false))
			{
				t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fLP() + text + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fLq(), list.Distinct().Count() > 2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			}
			if (text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.HT())
			{
				t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fLR(), world.Session.Frames.Count == 1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			}
		}
		foreach (PremiumDef item in RgbCatalog.Premium)
		{
			using World world2 = new World();
			world2.Set(Scene(world2.Clock, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.HU(), item.Id), eligible: true);
			world2.Run(0);
			for (int k = 0; k < 10; k++)
			{
				world2.Run(100);
			}
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fLr() + item.Id + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fLS(), world2.Session.Frames.Count > 1 && world2.Session.Frames.All((Sent f) => f.Colours.All((Rgb8[] c) => c.Length == 8)), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		}
		using (World world3 = new World())
		{
			world3.Set(Scene(world3.Clock, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.HV()));
			world3.Host.SetAudio(new RgbAudio(0.0, 0.0, 0.0, 0.0, 0.0));
			world3.Run(0);
			int num8 = world3.Session.Frames.Last().Colours.SelectMany((Rgb8[] c) => c).Sum((Rgb8 c) => c.R + c.G + c.B);
			world3.Host.SetAudio(new RgbAudio(1.0, 1.0, 1.0, 1.0, 1.0));
			world3.Run(34);
			int num9 = world3.Session.Frames.Last().Colours.SelectMany((Rgb8[] c) => c).Sum((Rgb8 c) => c.R + c.G + c.B);
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fLs(), num9 > num8 && world3.Session.Frames.Last().Colours.All((Rgb8[] f) => f.Any((Rgb8 c) => c != Rgb8.Black)), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		}
		using (World world4 = new World())
		{
			world4.Set(Scene(world4.Clock, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.HU()));
			world4.Run(0);
			for (int l = 0; l < 1000; l++)
			{
				world4.Run(1);
			}
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fLT(), world4.Session.Frames.Count <= 31 && world4.Session.Frames.Zip(world4.Session.Frames.Skip(1)).All(((Sent First, Sent Second) p) => p.Second.At - p.First.At >= 34), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			world4.Clock.Advance(60000L);
			world4.Host.Step();
			int count2 = world4.Session.Frames.Count;
			world4.Host.Step();
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fLt(), world4.Session.Frames.Count == count2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		}
		using World world5 = new World();
		world5.Set(Scene(world5.Clock, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.HU()));
		world5.Run(0);
		world5.Clock.UtcNow = world5.Clock.UtcNow.AddYears(1);
		world5.Run(34);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fLU(), world5.Session.Frames.Count == 2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		RgbScene rgbScene = Scene(world5.Clock, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.HT());
		for (int m = 0; m < 20; m++)
		{
			world5.Set(rgbScene.WithRev(m));
		}
		world5.Run(34);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fLu(), world5.Session.Frames.Count == 3, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
	}

	private static void Ownership(RgbTest t)
	{
		using (World world = new World())
		{
			world.Set(Scene(world.Clock, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.HU()), eligible: false);
			world.Run(0);
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fLV(), world.Probes == 0 && world.Opens == 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			world.Set(Scene(world.Clock, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.HU()));
			world.Run(0);
			world.Set(Scene(world.Clock, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.HU()), eligible: false);
			world.Run(0);
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fLv(), world.Session.Revokes > 0 && world.Session.Closes == 1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		}
		string[] array = new string[2]
		{
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ezf(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EzH()
		};
		foreach (string text in array)
		{
			using World world2 = new World();
			world2.Environment = new AuraDramEnvironmentState(text, null, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			world2.Set(Scene(world2.Clock, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.HU()));
			for (int j = 0; j < 100; j++)
			{
				world2.Run(1);
			}
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fLW() + text + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fLw(), world2.Opens == 0 && world2.Probes == 1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		}
		using (World world3 = new World())
		{
			world3.Set(Scene(world3.Clock, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.HU()));
			world3.Run(0);
			world3.Environment = new AuraDramEnvironmentState(null, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.daT(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			world3.Run(1000);
			int count = world3.Session.Frames.Count;
			world3.Run(1000);
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fLX(), world3.Session.Closes == 1 && world3.Session.Frames.Count == count, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		}
		using (World world4 = new World())
		{
			world4.Set(Scene(world4.Clock, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.HU()), eligible: true, world4.Clock.NowMs + 20);
			world4.Run(0);
			int count2 = world4.Session.Frames.Count;
			world4.Run(21);
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fLx(), world4.Session.Closes == 1 && world4.Session.Frames.Count == count2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		}
		using (World world5 = new World())
		{
			world5.Set(Scene(world5.Clock, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.HU()));
			world5.Session.FailWrite = true;
			world5.Run(0);
			int count3 = world5.Session.Frames.Count;
			world5.Run(60000);
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fLY(), world5.Opens == 1 && world5.Session.Closes == 1 && world5.Session.Frames.Count == count3, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		}
		using (World world6 = new World())
		{
			world6.Set(Scene(world6.Clock, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.HU()));
			world6.Run(0);
			world6.Session.Release = false;
			world6.Set(Scene(world6.Clock, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.HU()), eligible: false);
			world6.Run(0);
			world6.Set(Scene(world6.Clock, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.HU()));
			world6.Host.Rescan();
			world6.Run(60000);
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fLy(), world6.Host.HasUnconfirmedRelease && world6.Opens == 1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		}
		using (World world7 = new World())
		{
			world7.Environment = new AuraDramEnvironmentState(null, null, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BQn(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fLZ());
			world7.Set(Scene(world7.Clock, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.HU()));
			world7.Run(0);
			world7.Environment = new AuraDramEnvironmentState(null, null, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BQn(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fLz());
			world7.Run(1000);
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.flA(), world7.Opens == 2 && world7.Session.Closes == 1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			for (int k = 0; k < 5; k++)
			{
				world7.Host.OnResume();
				world7.Run(0);
				world7.Run(3001);
			}
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fla(), world7.Opens == 7 && world7.Session.Closes == 6 && !world7.Host.HasUnconfirmedRelease, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		}
		using World world8 = new World();
		world8.Set(Scene(world8.Clock, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.HU()));
		world8.Run(0);
		world8.Session.Release = false;
		world8.Clock.Advance(30001L);
		world8.Host.Rescan();
		world8.Run(0);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.flB(), world8.Host.HasUnconfirmedRelease && world8.Opens == 1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
	}

	private static void Power(RgbTest t)
	{
		World w = new World();
		try
		{
			bool readyWake = false;
			w.Host.Changed += delegate
			{
				readyWake |= w.Host.Scanned;
			};
			w.Host.WaitForSystemStartup();
			w.Set(Scene(w.Clock, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.HU()));
			w.Run(0);
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.flb(), w.Opens == 1 && w.Host.Scanned && w.Session.Frames.Count == 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.flC(), readyWake, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			w.Host.CompleteSystemStartup();
			w.Run(0);
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.flc(), w.Session.Frames.Count == 1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			w.Host.BeginSystemShutdown(DateTime.UtcNow.AddSeconds(1.0));
			w.Run(34);
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.flD(), w.Session.Frames.Last().Colours.SelectMany((Rgb8[] c) => c).All((Rgb8 c) => c == Rgb8.Black) && w.Session.Closes == 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			w.Host.CancelSystemShutdown();
			w.Run(34);
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fld(), w.Session.Frames.Last().Colours.SelectMany((Rgb8[] c) => c).Any((Rgb8 c) => c != Rgb8.Black), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			w.Host.OnResume();
			w.Run(0);
			int opens = w.Opens;
			w.Run(ResumeWait());
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.flE(), w.Session.Closes > 0 && w.Opens > opens, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			foreach (RgbPowerFx item in from k in Enum.GetValues<RgbPowerFx>()
				where k != RgbPowerFx.None
				select k)
			{
				using World world = new World();
				RgbSceneDto rgbSceneDto = Scene(world.Clock, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.HT()).ToDto();
				rgbSceneDto.PowerFx = RgbWireNames.Power(item);
				if (!RgbSceneValidator.TryParse(rgbSceneDto, world.Clock.UtcNow, out var scene, out var reason))
				{
					throw new InvalidDataException(reason);
				}
				world.Set(scene);
				world.Run(0);
				int num = (int)Math.Ceiling(RgbPower.Dur(item, on: true) * 1000.0) + 100;
				for (int i = 0; i < num; i += 50)
				{
					world.Run(50);
				}
				t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fle() + item.ToString() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.flF(), world.Session.Frames.Last().Colours.All((Rgb8[] f) => f.Any((Rgb8 c) => c != Rgb8.Black)), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
				world.Host.BeginSystemShutdown(DateTime.UtcNow.AddSeconds(1.0));
				num = (int)Math.Ceiling(RgbPower.Dur(item, on: false) * 1000.0) + 100;
				for (int j = 0; j < num; j += 50)
				{
					world.Run(50);
				}
				t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fle() + item.ToString() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.flf(), world.Session.Frames.Last().Colours.SelectMany((Rgb8[] f) => f).All((Rgb8 c) => c == Rgb8.Black), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			}
		}
		finally
		{
			if (w != null)
			{
				((IDisposable)w).Dispose();
			}
		}
		static int ResumeWait()
		{
			return 3001;
		}
	}

	private static void Coordinator(RgbTest t)
	{
		string[] array = new string[10]
		{
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.flG(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.flg(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.flH(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dfp(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BIv(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.flh(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.flI(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fli(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fLD(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bdU()
		};
		foreach (string text in array)
		{
			using HubWorld hubWorld = new HubWorld();
			if (text != null)
			{
				switch (text.Length)
				{
				case 4:
					switch (text[0])
					{
					case 'd':
						if (text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dfp())
						{
							hubWorld.Link.Reached = false;
						}
						break;
					case 'k':
						if (text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bdU())
						{
							hubWorld.Link.Status.OffReason = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.flJ();
						}
						break;
					}
					break;
				case 9:
					if (text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.flG())
					{
						hubWorld.Link.Status.Ram.AuraAvailable = false;
					}
					break;
				case 13:
					if (text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.flg())
					{
						hubWorld.Link.Status.Transports.Smbus = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT();
					}
					break;
				case 10:
					if (text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.flH())
					{
						hubWorld.Link.Old = true;
					}
					break;
				case 5:
					if (text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BIv())
					{
						hubWorld.Link.Status.LeaseOk = false;
					}
					break;
				case 19:
					if (text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.flh())
					{
						hubWorld.Link.Status.Configured = false;
					}
					break;
				case 11:
					if (text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.flI())
					{
						hubWorld.Settings.Rgb.RamConsent = false;
					}
					break;
				case 14:
					if (text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fli())
					{
						hubWorld.Link.Status.Ram.Consent = false;
					}
					break;
				case 7:
					if (text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fLD())
					{
						hubWorld.Link.Status.Ram.Tripped = true;
					}
					break;
				}
			}
			hubWorld.Start();
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.flj() + text + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.flK(), hubWorld.Native.Opens == 0 && hubWorld.Native.Probes == 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		}
		using (HubWorld hubWorld2 = new HubWorld())
		{
			hubWorld2.Link.Status.Conflict = new RgbConflictDto
			{
				Name = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.hE(),
				CloseId = 1
			};
			hubWorld2.Start();
			RgbWebDeviceDto rgbWebDeviceDto = hubWorld2.Hub.BuildWebState().Devices.Single((RgbWebDeviceDto d) => d.Id == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JI());
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.flk(), hubWorld2.Native.Session.Frames.Count == 1 && rgbWebDeviceDto.State == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT() && rgbWebDeviceDto.Count == 2 && rgbWebDeviceDto.Fps == 30, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.flL(), !hubWorld2.Hub.CloseConflict(1) && hubWorld2.Hub.BuildWebState().Conflict == null, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			hubWorld2.Hub.Commit(Scene(hubWorld2.Native.Clock, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.HT()).WithRev(10L), 10L);
			hubWorld2.Run(34);
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fll(), hubWorld2.Native.Session.Frames.Count == 2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			hubWorld2.Hub.SetRamConsent(on: false);
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.flM(), hubWorld2.Native.Session.Revokes > 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			hubWorld2.Native.Host.Step();
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.flm(), hubWorld2.Native.Session.Closes == 1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		}
		using (HubWorld hubWorld3 = new HubWorld())
		{
			hubWorld3.Start();
			hubWorld3.Link.Reached = false;
			hubWorld3.Run(5000);
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.flN(), hubWorld3.Native.Session.Closes == 1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		}
		using (HubWorld hubWorld4 = new HubWorld())
		{
			hubWorld4.Start();
			for (int j = 0; j < 8; j++)
			{
				hubWorld4.Run(5000);
			}
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fln(), hubWorld4.Native.Opens == 1 && hubWorld4.Native.Session.Closes == 0 && hubWorld4.Native.Session.Frames.Count > 8, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		}
		using (HubWorld hubWorld5 = new HubWorld())
		{
			hubWorld5.Start();
			hubWorld5.Hub.SetPauseInGame(on: true);
			hubWorld5.Hub.OnGameSessionChanged(inGame: true);
			hubWorld5.Run(34);
			int count = hubWorld5.Native.Session.Frames.Count;
			hubWorld5.Run(1000);
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.flO(), hubWorld5.Native.Session.Frames.Count == count, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			hubWorld5.Hub.OnGameSessionChanged(inGame: false);
			hubWorld5.Run(34);
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.flo(), hubWorld5.Native.Session.Frames.Count > count, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		}
		using (HubWorld hubWorld6 = new HubWorld())
		{
			RgbSceneDto rgbSceneDto = Scene(hubWorld6.Native.Clock, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.HU()).ToDto();
			rgbSceneDto.SystemPower = true;
			RgbSceneValidator.TryParse(rgbSceneDto, hubWorld6.Native.Clock.UtcNow, out var scene, out var _);
			hubWorld6.Settings.Rgb.Scene = scene.ToDto();
			hubWorld6.Start();
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.flP(), hubWorld6.Native.Session.Frames.Count == 0 && hubWorld6.Native.Host.Scanned, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			hubWorld6.Run(50);
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.flp(), hubWorld6.Link.Lifecycle.Contains(1) && hubWorld6.Native.Session.Frames.Count == 1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		}
		using HubWorld hubWorld7 = new HubWorld();
		hubWorld7.Native.Session.FailWrite = true;
		hubWorld7.Start();
		hubWorld7.Native.Session.FailWrite = false;
		hubWorld7.Run(30001);
		hubWorld7.Hub.RequestRescan();
		hubWorld7.Run(50);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.flQ(), hubWorld7.Native.Opens == 2 && hubWorld7.Native.Session.Frames.Count == 1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
	}
}
