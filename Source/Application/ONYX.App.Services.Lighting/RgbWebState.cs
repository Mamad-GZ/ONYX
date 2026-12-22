using System;
using System.Collections.Generic;
using System.Linq;
using ONYX.Rgb;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services.Lighting;

public static class RgbWebState
{
	private static readonly RgbGroup[] Order = new RgbGroup[4]
	{
		RgbGroup.Mb,
		RgbGroup.Argb,
		RgbGroup.Ram,
		RgbGroup.Gpu
	};

	public static RgbWebStateDto Build(RgbWebInputs i)
	{
		RgbScene scene = i.Scene;
		RgbAmdDeviceView[] array = i.Amd.Where((RgbAmdDeviceView d) => d.Family == RgbFamily.SapphireGpu).ToArray();
		string sapphireSource3 = i.SapphireSource;
		string sapphireSource2;
		if (sapphireSource3 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dfg() || ((sapphireSource3 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EWN()) ? true : false))
		{
			sapphireSource2 = i.SapphireSource;
		}
		else
		{
			sapphireSource2 = ((array.FirstOrDefault()?.ControlSource == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EWN()) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EWN() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dfg());
		}
		bool flag = i.Helper == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT();
		RgbStatusDto rgbStatusDto = (flag ? i.Status : null);
		RgbWebStateDto rgbWebStateDto = new RgbWebStateDto
		{
			Helper = i.Helper,
			Rev = i.WebRev,
			EpochMs = (rgbStatusDto?.EpochMs ?? 0),
			On = scene.On,
			SleepOff = scene.SleepOff,
			Smooth = scene.Smooth,
			PowerFx = RgbWireNames.Power(scene.PowerFx),
			SystemPower = scene.SystemPower,
			OffOnExit = i.OffOnExit,
			Lifecycle = (rgbStatusDto?.Lifecycle ?? (scene.SystemPower ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.km() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dQ())),
			LifecycleDone = (rgbStatusDto?.LifecycleDone ?? false),
			Block = i.ConflictBlock,
			BlockOld = i.BlockUnsupported,
			PauseGame = i.PauseInGame,
			SapphireAvailable = (array.Length != 0),
			SapphireSource = sapphireSource2,
			SapphireSourceStatus = ((array.Length == 0) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kw() : (array.Any((RgbAmdDeviceView d) => d.State == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dQ()) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.My() : (array.Any((RgbAmdDeviceView d) => d.State == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ewq()) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ewq() : (array.All((RgbAmdDeviceView d) => d.ControlSource == sapphireSource2 && d.SourceStatus == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dsy()) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dsy() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.nY())))),
			InGame = i.InGame,
			OffReason = rgbStatusDto?.OffReason,
			RecoveryAvailable = (flag && (rgbStatusDto?.RecoveryAvailable ?? false)),
			UsbRecoveryAvailable = (flag && (rgbStatusDto?.UsbRecoveryAvailable ?? false)),
			UsbRecoveryState = rgbStatusDto?.UsbRecoveryState,
			UsbRecoveryError = rgbStatusDto?.UsbRecoveryError,
			StrimerDevices = rgbStatusDto?.StrimerDevices,
			LastSub = ((i.LastSub == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kx()) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kx() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ExK())
		};
		RgbSceneDto rgbSceneDto = scene.ToDto();
		rgbWebStateDto.Looks = rgbSceneDto.Looks ?? new Dictionary<string, RgbLookDto>(StringComparer.Ordinal);
		rgbWebStateDto.Prem = rgbSceneDto.Prem ?? new RgbPremDto
		{
			Bright = scene.PremBright
		};
		RgbGroup[] order = Order;
		foreach (RgbGroup rgbGroup in order)
		{
			rgbWebStateDto.DevOn[RgbWireNames.Group(rgbGroup)] = !scene.DevOn.TryGetValue(rgbGroup, out var value) || value;
		}
		order = Order;
		foreach (RgbGroup rgbGroup2 in order)
		{
			RgbWebDeviceDto rgbWebDeviceDto = rgbGroup2 switch
			{
				RgbGroup.Gpu => GpuRow(rgbStatusDto, i.Amd, scene), 
				RgbGroup.Ram => HelperRow(rgbStatusDto, rgbGroup2, scene) ?? RamTransportRow(rgbStatusDto, i.RamConsent, scene, i.InGame), 
				_ => HelperRow(rgbStatusDto, rgbGroup2, scene), 
			};
			if (rgbWebDeviceDto != null)
			{
				rgbWebStateDto.Devices.Add(rgbWebDeviceDto);
			}
		}
		foreach (KeyValuePair<string, int> argbLed in scene.ArgbLeds)
		{
			rgbWebStateDto.ArgbLeds[argbLed.Key] = argbLed.Value;
		}
		foreach (KeyValuePair<string, IReadOnlyList<RgbArgbSegment>> argbSegment in scene.ArgbSegments)
		{
			rgbWebStateDto.ArgbSegments[argbSegment.Key] = argbSegment.Value.Select((RgbArgbSegment s) => s.ToDto()).ToList();
		}
		foreach (KeyValuePair<string, string> item in scene.DevOpt)
		{
			rgbWebStateDto.DevOpt[item.Key] = item.Value;
		}
		foreach (RgbCustomFx item2 in scene.Mine)
		{
			rgbWebStateDto.Mine.Add(item2.ToDto());
		}
		List<RgbDeviceDto> list = rgbStatusDto?.Devices;
		if (list != null)
		{
			foreach (RgbDeviceDto item3 in list.Where((RgbDeviceDto d) => !string.IsNullOrEmpty(d.Id)).OrderBy<RgbDeviceDto, string>((RgbDeviceDto d) => d.Id, StringComparer.Ordinal))
			{
				RgbFanDto fans = item3.Fans;
				if (fans != null)
				{
					rgbWebStateDto.Fans.Add(new RgbWebFanDto
					{
						Key = item3.Id,
						Brand = (fans.Brand ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()),
						Name = (item3.Name ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()),
						Count = fans.Fans,
						Groups = fans.Groups
					});
				}
				List<string> groups = item3.Groups;
				string text = ((groups != null && groups.Count > 0) ? groups[0] : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JH());
				foreach (string item4 in item3.ZoneKeys ?? new List<string>())
				{
					string group = text;
					Dictionary<string, string> zoneGroups = item3.ZoneGroups;
					if (zoneGroups != null && zoneGroups.TryGetValue(item4, out var value2) && RgbWireNames.TryGroup(value2, out var _))
					{
						List<string> groups2 = item3.Groups;
						if (groups2 != null && groups2.Contains(value2))
						{
							group = value2;
						}
					}
					rgbWebStateDto.DevZones.Add(new RgbWebZoneDto
					{
						Dev = item3.Id,
						Group = group,
						Key = item4
					});
				}
			}
		}
		List<RgbDeviceDto> list2 = rgbStatusDto?.Devices;
		if (list2 != null)
		{
			foreach (RgbDeviceDto item5 in list2.Where(delegate(RgbDeviceDto d)
			{
				List<RgbArgbHeaderDto> argbHeaders = d.ArgbHeaders;
				return argbHeaders != null && argbHeaders.Count > 0 && !string.IsNullOrEmpty(d.Id);
			}).OrderBy<RgbDeviceDto, string>((RgbDeviceDto d) => d.Id, StringComparer.Ordinal))
			{
				if (item5.NativeMeteor && item5.Family == RgbFamily.MysticLight.ToString())
				{
					List<string> groups3 = item5.Groups;
					if (groups3 != null && groups3.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Jh()))
					{
						rgbWebStateDto.NativeMeteorDevices.Add(new RgbWebNativeMeteorDto
						{
							Key = item5.Id,
							Name = (item5.Name ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dXq())
						});
					}
				}
				if (item5.NativeWave && item5.Family == RgbFamily.MysticLight.ToString())
				{
					List<string> groups4 = item5.Groups;
					if (groups4 != null && groups4.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Jh()))
					{
						rgbWebStateDto.NativeWaveDevices.Add(new RgbWebNativeMeteorDto
						{
							Key = item5.Id,
							Name = (item5.Name ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dXq())
						});
					}
				}
				foreach (RgbArgbHeaderDto item6 in item5.ArgbHeaders.OrderBy((RgbArgbHeaderDto h) => h.H))
				{
					rgbWebStateDto.ArgbHeaders.Add(new RgbWebArgbHeaderDto
					{
						Key = RgbScene.ArgbKey(item5.Id, item6.H),
						Leds = item6.Leds,
						Max = item6.Max,
						SegmentsSupported = item6.SegmentsSupported
					});
				}
			}
		}
		RgbWebDeviceDto rgbWebDeviceDto2 = rgbWebStateDto.Devices.FirstOrDefault((RgbWebDeviceDto d) => d.Id == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ji());
		RgbWebZonesDto zones = rgbWebStateDto.Zones;
		string gpu = ((rgbWebDeviceDto2 != null) ? ((rgbWebDeviceDto2.State == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Nu()) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Nu() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT()) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kw());
		zones.Gpu = gpu;
		List<int> list3 = rgbStatusDto?.Ram?.Slots;
		if (list3 != null)
		{
			rgbWebStateDto.Zones.RamSlots = list3.ToList();
		}
		RgbWebRamDto rgbWebRamDto = new RgbWebRamDto
		{
			Route = (rgbStatusDto?.Ram?.Route ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.jz()),
			AuraAvailable = (rgbStatusDto != null && (rgbStatusDto.Ram?.AuraAvailable).GetValueOrDefault())
		};
		RgbRamDto rgbRamDto = rgbStatusDto?.Ram;
		rgbWebRamDto.RouteBusy = rgbRamDto != null && rgbRamDto.AuraAvailable && !rgbRamDto.RouteReady;
		rgbWebRamDto.RouteIssue = rgbStatusDto?.Ram?.RouteIssue;
		rgbWebRamDto.Consent = i.RamConsent;
		rgbWebRamDto.Smbios = rgbStatusDto?.Ram?.Smbios ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kw();
		rgbWebStateDto.Ram = rgbWebRamDto;
		rgbWebStateDto.Ram.NeedsConsent = !rgbWebStateDto.Ram.Consent && (RgbRamClass.Supported(rgbWebStateDto.Ram.Smbios) || RgbRamClass.DiagnosticOnly(rgbWebStateDto.Ram.Smbios) || rgbWebStateDto.Ram.AuraAvailable);
		rgbWebStateDto.Ram.Name = RgbRamClass.Display(rgbWebStateDto.Ram.Smbios);
		rgbWebStateDto.Ram.Tripped = rgbStatusDto != null && (rgbStatusDto.Ram?.Tripped).GetValueOrDefault();
		rgbWebStateDto.Conflict = ConflictOf(rgbStatusDto, i.Amd);
		RgbWebConflictDto conflict = rgbWebStateDto.Conflict;
		if (conflict != null)
		{
			conflict.CameBack = conflict.Id > 0 && conflict.Id == i.CameBackCloseId;
		}
		rgbWebStateDto.Scanning = (rgbStatusDto != null && rgbStatusDto.Scanning) || i.AmdScanning || (i.FirstContactPending && flag);
		rgbWebStateDto.Scanned = ((!flag) ? i.AmdScanned : (rgbStatusDto?.Scanned ?? false));
		return rgbWebStateDto;
	}

	private static RgbWebDeviceDto? HelperRow(RgbStatusDto? st, RgbGroup g, RgbScene scene)
	{
		string id = RgbWireNames.Group(g);
		RgbGroupDto rgbGroupDto = st?.Groups?.FirstOrDefault((RgbGroupDto x) => string.Equals(x.Id, id, StringComparison.Ordinal));
		if (rgbGroupDto == null)
		{
			return null;
		}
		bool value;
		RgbWebDeviceDto obj = new RgbWebDeviceDto
		{
			Id = id,
			Name = (rgbGroupDto.Name ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()),
			Count = rgbGroupDto.Count,
			Kind = (rgbGroupDto.Kind ?? KindOf(g)),
			On = (!scene.DevOn.TryGetValue(g, out value) || value),
			State = (rgbGroupDto.State ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT()),
			Anim = (rgbGroupDto.Anim ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.HT()),
			Leds = (rgbGroupDto.Leds ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Exk()),
			Fps = rgbGroupDto.Fps
		};
		object issue;
		if (st != null)
		{
			List<RgbDeviceDto>? devices = st.Devices;
			if (devices != null && devices.Any((RgbDeviceDto d) => d.Reason == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ext() && (d.Groups?.Contains(id) ?? false)))
			{
				issue = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ext();
				goto IL_0114;
			}
		}
		issue = null;
		goto IL_0114;
		IL_0114:
		obj.Issue = (string?)issue;
		return obj;
	}

	private static RgbWebDeviceDto? RamTransportRow(RgbStatusDto? st, bool consent, RgbScene scene, bool inGame = false)
	{
		RgbRamDto rgbRamDto = st?.Ram;
		if (rgbRamDto == null)
		{
			return null;
		}
		bool flag = rgbRamDto.Smbios == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ExU() || (RgbRamClass.KnownBrand(rgbRamDto.Smbios) && !RgbRamClass.Supported(rgbRamDto.Smbios));
		if (!flag && (!consent || !RgbRamClass.Supported(rgbRamDto.Smbios)) && !rgbRamDto.AuraAvailable)
		{
			return null;
		}
		string text;
		if (st.OffReason != null)
		{
			text = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aKJ();
			goto IL_01b3;
		}
		string text2;
		if (flag)
		{
			text2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Nu();
			goto IL_0236;
		}
		string text3 = st.Transports?.Smbus;
		string text4;
		if (text3 != null)
		{
			switch (text3.Length)
			{
			case 11:
			{
				char c = text3[2];
				if (c != 'a')
				{
					if (c != 's' || !(text3 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Nu()))
					{
						break;
					}
				}
				else if (!(text3 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.km()))
				{
					break;
				}
				goto IL_0190;
			}
			case 3:
				if (!(text3 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kd()))
				{
					break;
				}
				goto IL_0190;
			case 5:
				if (!(text3 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.My()))
				{
					break;
				}
				text4 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.My();
				goto IL_023d;
			case 10:
				if (!(text3 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Exu()))
				{
					break;
				}
				goto IL_0184;
			case 7:
				if (!(text3 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.nY()))
				{
					break;
				}
				goto IL_0184;
			case 2:
				{
					if (!(text3 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT()) || !inGame)
					{
						break;
					}
					text4 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.pP();
					goto IL_023d;
				}
				IL_0184:
				text4 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.pP();
				goto IL_023d;
				IL_0190:
				text4 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Nu();
				goto IL_023d;
			}
		}
		text4 = (rgbRamDto.AuraAvailable ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Nu() : null);
		goto IL_023d;
		IL_01b3:
		string text5 = text;
		if (text5 == null)
		{
			return null;
		}
		bool value;
		return new RgbWebDeviceDto
		{
			Id = RgbWireNames.Group(RgbGroup.Ram),
			Name = RgbRamClass.Display(rgbRamDto.Smbios),
			Count = rgbRamDto.Sticks,
			Kind = KindOf(RgbGroup.Ram),
			On = (!scene.DevOn.TryGetValue(RgbGroup.Ram, out value) || value),
			State = text5,
			Anim = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.HT(),
			Leds = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Exk(),
			Fps = 0
		};
		IL_0236:
		text = text2;
		goto IL_01b3;
		IL_023d:
		text2 = text4;
		goto IL_0236;
	}

	private static RgbWebDeviceDto? NvDeniedRow(RgbStatusDto? st, RgbScene scene)
	{
		if (st?.Transports?.Nvapi != _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ExV())
		{
			return null;
		}
		bool value;
		return new RgbWebDeviceDto
		{
			Id = RgbWireNames.Group(RgbGroup.Gpu),
			Name = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(),
			Count = 1,
			Kind = KindOf(RgbGroup.Gpu),
			On = (!scene.DevOn.TryGetValue(RgbGroup.Gpu, out value) || value),
			State = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Nu(),
			Anim = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.HT(),
			Leds = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qQ(),
			Fps = 0
		};
	}

	private static RgbWebDeviceDto? GpuRow(RgbStatusDto? st, IReadOnlyList<RgbAmdDeviceView> amd, RgbScene scene)
	{
		RgbWebDeviceDto rgbWebDeviceDto = HelperRow(st, RgbGroup.Gpu, scene);
		bool flag = rgbWebDeviceDto != null;
		if (flag)
		{
			string text = st?.Transports?.Nvapi;
			flag = ((text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Exv() || text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ExW() || text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Exw()) ? true : false);
		}
		if (flag)
		{
			rgbWebDeviceDto.State = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.My();
			rgbWebDeviceDto.Issue = st.Transports.Nvapi;
		}
		if (amd.Count == 0)
		{
			return rgbWebDeviceDto ?? NvDeniedRow(st, scene);
		}
		string text2 = BestState(amd.Select((RgbAmdDeviceView a) => AmdGroupState(a.State)));
		string anim = ((!amd.Any((RgbAmdDeviceView a) => a.Anim == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lR())) ? (amd.Any((RgbAmdDeviceView a) => a.Anim == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lo()) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lo() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.HT()) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lR());
		bool value;
		if (rgbWebDeviceDto == null)
		{
			return new RgbWebDeviceDto
			{
				Id = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ji(),
				Name = amd[0].Name,
				Count = amd.Count,
				Kind = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ExX(),
				On = (!scene.DevOn.TryGetValue(RgbGroup.Gpu, out value) || value),
				State = text2,
				Anim = anim,
				Leds = (amd.Any((RgbAmdDeviceView a) => a.MultiLed) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Exk() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qQ()),
				Fps = amd.Max((RgbAmdDeviceView a) => a.Fps),
				Issue = amd.FirstOrDefault((RgbAmdDeviceView a) => a.Issue != null)?.Issue
			};
		}
		rgbWebDeviceDto.Count += amd.Count;
		rgbWebDeviceDto.State = BestState(new string[2] { rgbWebDeviceDto.State, text2 });
		if (amd.Any((RgbAmdDeviceView a) => a.MultiLed))
		{
			rgbWebDeviceDto.Leds = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Exk();
		}
		return rgbWebDeviceDto;
	}

	private static string AmdGroupState(string s)
	{
		if (!(s == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EwR()))
		{
			if (!(s == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ewq()))
			{
				if (s == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EwQ())
				{
					return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EwQ();
				}
				return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.My();
			}
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Exx();
		}
		return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT();
	}

	private static string BestState(IEnumerable<string> states)
	{
		string[] array = new string[6]
		{
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.pP(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Exx(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EwQ(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.My(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Nu()
		};
		int num = array.Length;
		foreach (string state in states)
		{
			int num2 = Array.IndexOf(array, state);
			if (num2 >= 0 && num2 < num)
			{
				num = num2;
			}
		}
		if (num >= array.Length)
		{
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.My();
		}
		return array[num];
	}

	private static RgbWebConflictDto? ConflictOf(RgbStatusDto? st, IReadOnlyList<RgbAmdDeviceView> amd)
	{
		RgbConflictDto rgbConflictDto = st?.Conflict;
		if (rgbConflictDto != null && !string.IsNullOrEmpty(rgbConflictDto.Name))
		{
			return new RgbWebConflictDto
			{
				Name = rgbConflictDto.Name,
				Id = rgbConflictDto.CloseId,
				CanClose = (rgbConflictDto.CloseId > 0 && RgbConflictTable.IsValidCloseId(rgbConflictDto.CloseId))
			};
		}
		RgbAmdDeviceView y = amd.FirstOrDefault((RgbAmdDeviceView a) => a.State == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ewq() && a.YieldSource != null);
		if ((object)y == null)
		{
			return null;
		}
		int num = RgbConflictTable.Sources.FirstOrDefault((RgbConflictSourceDef s) => s.BannerName == y.YieldSource)?.CloseId ?? 0;
		return new RgbWebConflictDto
		{
			Name = y.YieldSource,
			Id = num,
			CanClose = (num > 0 && RgbConflictTable.IsValidCloseId(num))
		};
	}

	private static string KindOf(RgbGroup g)
	{
		return g switch
		{
			RgbGroup.Mb => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EDy(), 
			RgbGroup.Argb => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ExY(), 
			RgbGroup.Ram => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Exy(), 
			_ => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ExX(), 
		};
	}
}
