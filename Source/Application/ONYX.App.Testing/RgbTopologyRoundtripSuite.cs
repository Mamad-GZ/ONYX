using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Threading.Tasks;
using ONYX.App.Models;
using ONYX.App.Services;
using ONYX.App.Services.Lighting;
using ONYX.Rgb;
using ONYX.Rgb.Testing;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Testing;

public sealed class RgbTopologyRoundtripSuite : IRgbSelftestSuite
{
	private sealed class Link : IRgbHelperLink
	{
		public readonly List<string> Calls = new List<string>();

		public readonly List<RgbSceneDto> Applies = new List<RgbSceneDto>();

		private Task<NetworkHelperClient.RgbReply> Reply(string op)
		{
			Calls.Add(op);
			return Task.FromResult(new NetworkHelperClient.RgbReply(Reached: true, Ok: true, OldHelper: false, null, new RgbStatusDto
			{
				Configured = true,
				Scanned = true,
				Policy = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ky()
			}, null));
		}

		public Task<NetworkHelperClient.RgbReply> ApplyAsync(RgbSceneDto scene)
		{
			Applies.Add(scene);
			return Reply(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.azU());
		}

		public Task<NetworkHelperClient.RgbReply> StatusAsync(RgbLeaseDto? lease)
		{
			return Reply(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.iy());
		}

		public Task<NetworkHelperClient.RgbReply> RescanAsync()
		{
			return Reply(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.pB());
		}

		public Task<NetworkHelperClient.RgbReply> RamConsentAsync(bool on)
		{
			return Reply(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JI());
		}

		public Task<NetworkHelperClient.RgbReply> ConflictCloseAsync(int closeId)
		{
			return Reply(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eal());
		}

		public Task<NetworkHelperClient.RgbReply> ConflictBlockAsync(bool on)
		{
			return Reply(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DEA());
		}
	}

	private sealed class NoWindows : IRgbWindowCloser
	{
		public int RequestClose(IReadOnlyList<string> images)
		{
			return 0;
		}

		public bool AnyAlive(IReadOnlyList<string> images)
		{
			return false;
		}
	}

	private const string Id = "msi:1462:7610:fixture";

	private const string Key = "msi:1462:7610:fixture#0";

	private static readonly DateTime Now = new DateTime(2026, 10, 8, 0, 0, 0, DateTimeKind.Utc);

	public string Name => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fos();

	public int Order => 81;

	public RgbHostKind Host => RgbHostKind.App;

	public void Run(RgbTest t)
	{
		Builder(t);
		EditAndPersist(t);
		StatusToWeb(t);
		Carry(t);
	}

	private static RgbSceneDto Dto(bool explicitLength = false)
	{
		RgbSceneDto rgbSceneDto = RgbScene.Default.ToDto();
		rgbSceneDto.ArgbSegments = new Dictionary<string, List<RgbArgbSegmentDto>> { [_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.foT()] = new List<RgbArgbSegmentDto>
		{
			new RgbArgbSegmentDto
			{
				Offset = 0,
				Count = 30,
				Order = 1
			},
			new RgbArgbSegmentDto
			{
				Offset = 60,
				Count = 30,
				Order = 0,
				Reverse = true
			}
		} };
		if (explicitLength)
		{
			rgbSceneDto.ArgbLeds = new Dictionary<string, int> { [_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.foT()] = 120 };
		}
		rgbSceneDto.DevOpt = new Dictionary<string, string>
		{
			[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fot()] = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kd(),
			[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.foU()] = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kd()
		};
		return rgbSceneDto;
	}

	private static RgbScene Parse(RgbSceneDto dto)
	{
		if (!RgbSceneValidator.TryParse(dto, Now, out var scene, out var reason))
		{
			throw new InvalidOperationException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fou() + reason);
		}
		return scene;
	}

	private static bool Layout(RgbScene scene)
	{
		if (scene.ArgbSegments.TryGetValue(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.foT(), out var value) && value.Count == 2)
		{
			RgbArgbSegment rgbArgbSegment = value[0];
			if ((object)rgbArgbSegment != null && rgbArgbSegment.Offset == 0 && rgbArgbSegment.Count == 30 && rgbArgbSegment.Order == 1 && !rgbArgbSegment.Reverse)
			{
				rgbArgbSegment = value[1];
				if ((object)rgbArgbSegment != null && rgbArgbSegment.Offset == 60 && rgbArgbSegment.Count == 30 && rgbArgbSegment.Order == 0)
				{
					return rgbArgbSegment.Reverse;
				}
				return false;
			}
		}
		return false;
	}

	private static JsonElement Web(RgbSceneDto dto, long rev)
	{
		JsonObject jsonObject = JsonSerializer.SerializeToNode(dto).AsObject();
		jsonObject.Remove(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BsJ());
		jsonObject.Remove(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Km());
		jsonObject.Remove(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.foV());
		using JsonDocument jsonDocument = JsonDocument.Parse(new JsonObject
		{
			[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Km()] = rev,
			[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.iR()] = jsonObject
		}.ToJsonString());
		return jsonDocument.RootElement.Clone();
	}

	private static void Builder(RgbTest t)
	{
		RgbScene rgbScene = Parse(Dto());
		string text = JsonSerializer.Serialize(new AgentSettings
		{
			Rgb = new RgbSettings
			{
				Configured = true,
				Scene = RgbSceneBuilder.ForSettings(rgbScene.WithRev(22L).WithPremUntil(88L))
			}
		});
		AgentSettings agentSettings = JsonSerializer.Deserialize<AgentSettings>(text);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fov(), Layout(RgbSceneBuilder.SceneOf(agentSettings.Rgb)) && !RgbSceneBuilder.SceneOf(agentSettings.Rgb).ZoneOn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.foW(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fEJ()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fow(), agentSettings.Rgb.Scene.ArgbLeds == null && agentSettings.Rgb.Scene.Rev == 0L && agentSettings.Rgb.Scene.PremUntilUnix == 0L && text.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fvk()) && text.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FvL()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		(string, bool, DateTime?, bool)[] array = new(string, bool, DateTime?, bool)[4]
		{
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bew(), false, null, false),
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.foX(), true, Now.AddDays(1.0), false),
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dlm(), true, null, true),
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ept(), true, Now.AddDays(-10.0), false)
		};
		for (int i = 0; i < array.Length; i++)
		{
			(string, bool, DateTime?, bool) tuple = array[i];
			string item = tuple.Item1;
			bool item2 = tuple.Item2;
			DateTime? item3 = tuple.Item3;
			bool item4 = tuple.Item4;
			RgbSceneDto rgbSceneDto = JsonSerializer.Deserialize<RgbSceneDto>(JsonSerializer.Serialize(RgbSceneBuilder.ForHelper(agentSettings.Rgb, Now)));
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fox() + item + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.foY(), Layout(Parse(rgbSceneDto)) && rgbSceneDto.ArgbLeds == null && rgbSceneDto.DevOpt[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fot()] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kd(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		}
		RgbSceneDto rgbSceneDto2 = RgbSceneBuilder.ForHelper(new RgbSettings(), Now);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.foy(), rgbSceneDto2.ArgbSegments == null && rgbSceneDto2.ArgbLeds == null, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		RgbScene rgbScene2 = RgbSceneBuilder.SceneOf(new RgbSettings
		{
			Scene = Dto(explicitLength: true)
		});
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.foZ(), Layout(rgbScene2) && rgbScene2.ArgbLeds[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.foT()] == 120, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
	}

	private static void EditAndPersist(RgbTest t)
	{
		AgentSettings state = new AgentSettings();
		Link link = new Link();
		FakeClock fakeClock = new FakeClock(1000000L);
		List<string> saved = new List<string>();
		RgbCoordinator rgbCoordinator = new RgbCoordinator(new RgbCoordinator.Options
		{
			Settings = () => state,
			Save = delegate
			{
				saved.Add(JsonSerializer.Serialize(state));
			},
			Link = link,
			Clock = fakeClock,
			WindowCloser = () => new NoWindows(),
			Manual = true
		});
		RgbEditOutcome rgbEditOutcome = RgbEditFlow.Apply(rgbCoordinator, Web(Dto(), 10L), out var reason);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.foz(), rgbEditOutcome == RgbEditOutcome.Committed && state.Rgb.Configured && rgbCoordinator.WebRev == 10 && Layout(rgbCoordinator.Scene), reason);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fPA(), state.Rgb.Scene.ArgbSegments[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.foT()].Count == 2 && state.Rgb.Scene.ArgbLeds == null && state.Rgb.Scene.Rev == 0L && state.Rgb.Scene.PremUntilUnix == 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		rgbCoordinator.Start();
		rgbCoordinator.Step();
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fPa(), link.Applies.Count == 1 && Layout(Parse(link.Applies[0])) && link.Applies[0].ArgbLeds == null, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		fakeClock.Advance(999L);
		rgbCoordinator.Step();
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fPB(), saved.Count == 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		fakeClock.Advance(1L);
		rgbCoordinator.Step();
		AgentSettings agentSettings = ((saved.Count == 1) ? JsonSerializer.Deserialize<AgentSettings>(saved[0]) : null);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fPb(), agentSettings != null && Layout(RgbSceneBuilder.SceneOf(agentSettings.Rgb)) && agentSettings.Rgb.Scene.ArgbLeds == null, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		RgbWebStateDto rgbWebStateDto = rgbCoordinator.BuildWebState();
		string text = JsonSerializer.Serialize(rgbWebStateDto);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fPC(), rgbWebStateDto.ArgbSegments[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.foT()][1].Reverse && rgbWebStateDto.ArgbSegments[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.foT()][0].Order == 1 && text.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fPc()) && !text.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fvk()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		rgbWebStateDto.ArgbSegments[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.foT()][0].Offset = 5;
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fPD(), Layout(rgbCoordinator.Scene), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		string text2 = JsonSerializer.Serialize(state.Rgb);
		RgbSceneDto rgbSceneDto = Dto();
		rgbSceneDto.ArgbSegments[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.foT()][1].Offset = 20;
		rgbEditOutcome = RgbEditFlow.Apply(rgbCoordinator, Web(rgbSceneDto, 11L), out reason);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fPd(), rgbEditOutcome == RgbEditOutcome.Rejected && reason == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kk() && text2 == JsonSerializer.Serialize(state.Rgb) && rgbCoordinator.WebRev == 11, reason);
		RgbSceneDto rgbSceneDto2 = Dto(explicitLength: true);
		rgbSceneDto2.ArgbLeds[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.foT()] = 80;
		rgbEditOutcome = RgbEditFlow.Apply(rgbCoordinator, Web(rgbSceneDto2, 12L), out reason);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fPE(), rgbEditOutcome == RgbEditOutcome.Rejected && text2 == JsonSerializer.Serialize(state.Rgb), reason);
		RgbSceneDto rgbSceneDto3 = Dto();
		rgbSceneDto3.ArgbSegments = null;
		rgbEditOutcome = RgbEditFlow.Apply(rgbCoordinator, Web(rgbSceneDto3, 13L), out var _);
		fakeClock.Advance(50L);
		rgbCoordinator.Step();
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fPe(), rgbEditOutcome == RgbEditOutcome.Committed && rgbCoordinator.Scene.ArgbSegments.Count == 0 && !link.Calls.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.pB()) && link.Applies.Last().ArgbSegments == null, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
	}

	private static RgbWebInputs Inputs(RgbScene scene, RgbStatusDto status, string helper = "ok")
	{
		return new RgbWebInputs(scene, 21L, helper, status, Array.Empty<RgbAmdDeviceView>(), AmdScanning: false, AmdScanned: false, InGame: false, RamConsent: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ExK(), FirstContactPending: false, 0, ConflictBlock: false, BlockUnsupported: false, PauseInGame: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EWl());
	}

	private static void StatusToWeb(RgbTest t)
	{
		RgbStatusDto status = new RgbStatusDto
		{
			Configured = true,
			Scanned = true,
			Groups = new List<RgbGroupDto>
			{
				new RgbGroupDto
				{
					Id = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JH(),
					Name = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fPF(),
					Count = 1,
					Kind = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EDy(),
					State = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT()
				},
				new RgbGroupDto
				{
					Id = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Jh(),
					Name = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fdy(),
					Count = 3,
					Kind = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ExY(),
					State = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT()
				}
			},
			Devices = new List<RgbDeviceDto>
			{
				new RgbDeviceDto
				{
					Id = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.foW(),
					Family = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fPf(),
					Name = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fPF(),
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
							Max = 240,
							SegmentsSupported = true
						}).ToList()
				}
			}
		};
		RgbWebStateDto rgbWebStateDto = RgbWebState.Build(Inputs(Parse(Dto()), status, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT()));
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fPG(), rgbWebStateDto.ArgbHeaders.Count == 3 && rgbWebStateDto.ArgbHeaders.All((RgbWebArgbHeaderDto h) => h.SegmentsSupported && h.Leds == 240 && h.Max == 240), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fPg(), rgbWebStateDto.DevZones.Single((RgbWebZoneDto z) => z.Key == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fEJ()).Group == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JH() && rgbWebStateDto.DevZones.Where((RgbWebZoneDto z) => z.Key.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ghY(), StringComparison.Ordinal)).All((RgbWebZoneDto z) => z.Group == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Jh()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fPH(), rgbWebStateDto.DevOpt[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fot()] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kd() && !rgbWebStateDto.ArgbHeaders.Any((RgbWebArgbHeaderDto h) => h.Key == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gIW()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		RgbWebStateDto rgbWebStateDto2 = RgbWebState.Build(Inputs(Parse(Dto()), status, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.vL()));
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fPh(), rgbWebStateDto2.ArgbHeaders.Count == 0 && rgbWebStateDto2.DevZones.Count == 0 && rgbWebStateDto2.ArgbSegments.ContainsKey(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.foT()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		RgbStatusDto status2 = new RgbStatusDto
		{
			Devices = new List<RgbDeviceDto>
			{
				new RgbDeviceDto
				{
					Id = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FvH(),
					Groups = new List<string> { _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Jh() },
					ArgbHeaders = new List<RgbArgbHeaderDto>
					{
						new RgbArgbHeaderDto
						{
							H = 0,
							Leds = 4,
							Max = 4
						}
					},
					ZoneKeys = new List<string>
					{
						_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fvh(),
						_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fPI(),
						_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fPi(),
						_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FvI()
					}
				},
				new RgbDeviceDto
				{
					Id = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fvx(),
					Groups = new List<string> { _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Jh() },
					ArgbHeaders = new List<RgbArgbHeaderDto>
					{
						new RgbArgbHeaderDto
						{
							H = 0,
							Leds = 96,
							Max = 96,
							SegmentsSupported = true
						}
					}
				}
			}
		};
		RgbWebStateDto rgbWebStateDto3 = RgbWebState.Build(Inputs(RgbScene.Default, status2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT()));
		string row = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fPJ();
		int num;
		if (rgbWebStateDto3.ArgbHeaders.Count == 2)
		{
			RgbWebArgbHeaderDto rgbWebArgbHeaderDto = rgbWebStateDto3.ArgbHeaders[0];
			if (rgbWebArgbHeaderDto != null && rgbWebArgbHeaderDto.Leds == 4 && rgbWebArgbHeaderDto.Max == 4 && !rgbWebArgbHeaderDto.SegmentsSupported)
			{
				rgbWebArgbHeaderDto = rgbWebStateDto3.ArgbHeaders[1];
				if (rgbWebArgbHeaderDto != null && rgbWebArgbHeaderDto.Leds == 96 && rgbWebArgbHeaderDto.Max == 96 && rgbWebArgbHeaderDto.SegmentsSupported && rgbWebStateDto3.DevZones.Count == 4)
				{
					num = (rgbWebStateDto3.DevZones.All((RgbWebZoneDto z) => z.Group == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Jh()) ? 1 : 0);
					goto IL_054e;
				}
			}
		}
		num = 0;
		goto IL_054e;
		IL_054e:
		t.Check(row, (byte)num != 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
	}

	private static void Carry(RgbTest t)
	{
		AgentSettings agentSettings = new AgentSettings();
		string text = AgentSettingsService.RgbFingerprint(agentSettings.Rgb);
		AgentSettings agentSettings2 = new AgentSettings
		{
			Rgb = new RgbSettings
			{
				Configured = true,
				Scene = Dto(explicitLength: true)
			}
		};
		string text2 = AgentSettingsService.RgbFingerprint(agentSettings2.Rgb);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fPj(), !AgentSettingsService.CarryRgbState(agentSettings, agentSettings2, text) && text2 == AgentSettingsService.RgbFingerprint(agentSettings2.Rgb), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		agentSettings.Rgb = new RgbSettings
		{
			Configured = true,
			Scene = Dto()
		};
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fPK(), text != AgentSettingsService.RgbFingerprint(agentSettings.Rgb), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fPk(), AgentSettingsService.CarryRgbState(agentSettings, agentSettings2, text) && agentSettings2.Rgb == agentSettings.Rgb && Layout(RgbSceneBuilder.SceneOf(agentSettings2.Rgb)) && agentSettings2.Rgb.Scene.ArgbLeds == null, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fPL(), !AgentSettingsService.CarryRgbState(agentSettings, new AgentSettings(), null), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
	}
}
