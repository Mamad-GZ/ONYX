using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using ONYX.NetworkHelper.Lighting.Drivers;
using ONYX.Rgb;

namespace ONYX.NetworkHelper.Lighting.Host;

internal static class RgbStatusBuilder
{
	private static readonly RgbGroup[] GroupOrder = new RgbGroup[4]
	{
		RgbGroup.Mb,
		RgbGroup.Argb,
		RgbGroup.Ram,
		RgbGroup.Gpu
	};

	public static RgbStatusDto Build(RgbHost h)
	{
		long nowMs = h.Clock.NowMs;
		RgbPolicy rgbPolicy = h.ComputePolicy(nowMs);
		IReadOnlyList<RgbHostDevice> devices = h.Engine.Devices;
		RgbScene rgbScene = h.Engine.LifecycleStatusScene(h.Scene ?? RgbScene.Default);
		bool premiumAllowed = rgbScene.PremiumRenderable(h.Clock.UtcNow);
		int ramFps = ((rgbPolicy != RgbPolicy.Animate || h.SmbusLane.BoostFailed) ? 1 : 30);
		RgbDiscovery discovery = h.Discovery;
		RgbUsbRecoveryOutcome usbRecovery = h.UsbRecovery;
		RgbStatusDto rgbStatusDto = new RgbStatusDto
		{
			Proto = 1,
			Rev = h.Revision,
			EpochMs = h.Engine.EpochUnixMs,
			Policy = RgbWireNames.Policy(rgbPolicy),
			LeaseOk = h.LeaseFresh(nowMs),
			Configured = h.Configured,
			Lifecycle = h.Engine.Lifecycle,
			LifecycleDone = h.Engine.LifecycleDone,
			Block = (h.Blocker?.On ?? false),
			Scanned = discovery.Scanned,
			Scanning = discovery.Scanning,
			OffReason = h.OffReason,
			RecoveryAvailable = h.RecoveryAvailable,
			UsbRecoveryAvailable = h.UsbRecoveryAvailable,
			UsbRecoverySequence = usbRecovery.Sequence,
			UsbRecoveryState = usbRecovery.State,
			UsbRecoveryError = usbRecovery.Error,
			Transports = new RgbTransportsDto
			{
				Hid = (h.KillHid ? "off" : discovery.HidState),
				Smbus = SmbusState(h),
				Nvapi = (h.KillNv ? "unavailable" : discovery.CurrentNvState)
			},
			Ram = Ram(h, devices),
			Groups = new List<RgbGroupDto>(),
			Devices = new List<RgbDeviceDto>(devices.Count),
			ConflictSources = new List<string>(h.Tracker.PresentSources),
			Conflict = h.Tracker.Banner,
			LastClose = LastClose(h.LastClose)
		};
		RgbDevicePlan[] array = new RgbDevicePlan[devices.Count];
		for (int i = 0; i < devices.Count; i++)
		{
			try
			{
				array[i] = RgbResolver.Resolve(rgbScene, devices[i].Inner, rgbPolicy, premiumAllowed, ramFps);
			}
			catch
			{
				array[i] = null;
			}
		}
		RgbGroup[] groupOrder = GroupOrder;
		foreach (RgbGroup g in groupOrder)
		{
			RgbGroupDto rgbGroupDto = GroupRow(h, g, devices, array);
			if (rgbGroupDto != null)
			{
				rgbStatusDto.Groups.Add(rgbGroupDto);
			}
		}
		using (IEnumerator<RgbHostDevice> enumerator = devices.GetEnumerator())
		{
			RgbDeviceDto rgbDeviceDto;
			object zoneKeys;
			RgbHostDevice current;
			List<RgbDeviceDto>? devices2;
			string state;
			for (; enumerator.MoveNext(); rgbDeviceDto.ZoneKeys = (List<string>?)zoneKeys, rgbDeviceDto.ZoneGroups = NamedZoneGroups(current.Inner), rgbDeviceDto.NativeMeteor = !current.Inner.Caps.ReadOnly && (current.Inner.Caps.HwModes & RgbHwModes.Meteor) != 0, rgbDeviceDto.NativeWave = !current.Inner.Caps.ReadOnly && (current.Inner.Caps.HwModes & RgbHwModes.UserWave) != 0, devices2.Add(rgbDeviceDto), AddStrimerDevices(rgbStatusDto, current, state))
			{
				current = enumerator.Current;
				state = ((!h.DirectRouteAllowed(current.Family)) ? "readonly" : DeviceState(current));
				RgbDiagnosticJournal.Current?.State("identity_" + rgbStatusDto.Devices.Count, current.Inner.FieldLine);
				devices2 = rgbStatusDto.Devices;
				rgbDeviceDto = new RgbDeviceDto
				{
					Id = current.Id,
					Family = current.Family.ToString(),
					Brand = current.Brand,
					Name = current.Name,
					Groups = current.Groups.Select(RgbWireNames.Group).ToList(),
					State = state,
					Reason = ((!h.DirectRouteAllowed(current.Family)) ? "shared_asus_owner" : (current.OwnershipHold ?? (current.Yielded ? current.YieldSource : HealthReason(current)))),
					ArgbHeaders = ArgbHeaders(current)
				};
				object fans2;
				if (current.Inner is IRgbDeviceExtras rgbDeviceExtras)
				{
					RgbFanInfo fans = rgbDeviceExtras.Fans;
					if ((object)fans != null)
					{
						fans2 = new RgbFanDto
						{
							Brand = fans.Brand,
							Fans = fans.Fans,
							Groups = fans.Groups
						};
						goto IL_043c;
					}
				}
				fans2 = null;
				goto IL_043c;
				IL_043c:
				rgbDeviceDto.Fans = (RgbFanDto?)fans2;
				if (current.Inner is IRgbDeviceExtras rgbDeviceExtras2)
				{
					IReadOnlyList<string> namedZones = rgbDeviceExtras2.NamedZones;
					if (namedZones != null && namedZones.Count > 0)
					{
						zoneKeys = rgbDeviceExtras2.NamedZones.ToList();
						continue;
					}
				}
				zoneKeys = null;
			}
		}
		RgbDiagnosticState.Capture(rgbStatusDto);
		return rgbStatusDto;
	}

	private static void AddStrimerDevices(RgbStatusDto dto, RgbHostDevice d, string state)
	{
		if (d.Inner is LianLiWirelessDevice lianLiWirelessDevice)
		{
			{
				foreach (var (s, lanes, leds) in lianLiWirelessDevice.StrimerGeometry)
				{
					Add(Convert.ToHexString(SHA256.HashData(Convert.FromHexString(s)).AsSpan(0, 8)), "Lian Li Strimer Wireless", "wireless", lanes, leds);
				}
				return;
			}
		}
		if (d.Inner is LianLiStrimerWiredDevice lianLiStrimerWiredDevice)
		{
			Add("atx", lianLiStrimerWiredDevice.Name + " · 24-pin", "wired", 6, 20);
			int gpuLanes = lianLiStrimerWiredDevice.GpuLanes;
			if (gpuLanes > 0)
			{
				Add("gpu", lianLiStrimerWiredDevice.Name + " · GPU", "wired", gpuLanes, 27);
			}
		}
		void Add(string key, string name, string kind, int lanes2, int ledsPerLane)
		{
			RgbStatusDto rgbStatusDto = dto;
			(rgbStatusDto.StrimerDevices ?? (rgbStatusDto.StrimerDevices = new List<RgbStrimerDeviceDto>())).Add(new RgbStrimerDeviceDto
			{
				Id = d.Id + "#" + key,
				Name = name,
				Kind = kind,
				State = state,
				Lanes = lanes2,
				LedsPerLane = ledsPerLane
			});
		}
	}

	internal static Dictionary<string, string>? NamedZoneGroups(IRgbDevice device)
	{
		if (!(device is IRgbDeviceExtras rgbDeviceExtras) || rgbDeviceExtras.NamedZones.Count == 0 || rgbDeviceExtras.NamedZoneGroups.Count == 0)
		{
			return null;
		}
		Dictionary<string, string> dictionary = null;
		foreach (string namedZone in rgbDeviceExtras.NamedZones)
		{
			if (rgbDeviceExtras.NamedZoneGroups.TryGetValue(namedZone, out var group) && device.Zones.Any((RgbZone z) => z.Group == group))
			{
				(dictionary ?? (dictionary = new Dictionary<string, string>(StringComparer.Ordinal)))[namedZone] = RgbWireNames.Group(group);
			}
		}
		return dictionary;
	}

	private static List<RgbArgbHeaderDto>? ArgbHeaders(RgbHostDevice d)
	{
		List<RgbArgbHeaderDto> list = null;
		foreach (RgbZone zone in d.Zones)
		{
			if (zone.Kind == RgbZoneKind.ArgbHeader && zone.MaxLeds > 0)
			{
				(list ?? (list = new List<RgbArgbHeaderDto>())).Add(new RgbArgbHeaderDto
				{
					H = zone.Index,
					Leds = zone.LedCount,
					Max = zone.MaxLeds,
					SegmentsSupported = RgbTopology.SupportsSegments(d.Inner, zone)
				});
			}
		}
		return list;
	}

	private static RgbLastCloseDto? LastClose(RgbCloseOutcome? c)
	{
		if ((object)c != null)
		{
			return new RgbLastCloseDto
			{
				Seq = c.Seq,
				Id = c.Id,
				Done = c.Done,
				Error = c.Error,
				Result = c.Result
			};
		}
		return null;
	}

	private static string SmbusState(RgbHost h)
	{
		if (h.KillSmbus)
		{
			return "off";
		}
		if (!h.Consent)
		{
			return "no_consent";
		}
		if (!h.RamRouteReady)
		{
			return "pending";
		}
		if (h.UseAura)
		{
			return "aura_sdk_app";
		}
		if (GeilAuraDramCohort.Matches(h.Smbios))
		{
			return "unsupported";
		}
		string ramPregate = h.RamPregate;
		if (!(ramPregate == "no_rgb_ram"))
		{
			if (ramPregate == "unsupported")
			{
				return "unsupported";
			}
			return h.Discovery.SmbusOpenState ?? "pending";
		}
		return "no_rgb_ram";
	}

	private static RgbRamDto Ram(RgbHost h, IReadOnlyList<RgbHostDevice> devices)
	{
		List<int> list = new List<int>();
		foreach (RgbHostDevice device in devices)
		{
			foreach (RgbZone zone in device.Zones)
			{
				if (zone.Kind == RgbZoneKind.RamStick && !list.Contains(zone.Index))
				{
					list.Add(zone.Index);
				}
			}
		}
		list.Sort();
		return new RgbRamDto
		{
			AuraScope = h.AuraScope,
			Route = h.RamRoute,
			RouteReady = h.RamRouteReady,
			RouteIssue = h.RamRouteIssue,
			AuraAvailable = RgbRamRoute.Available(h.Smbios),
			Consent = h.Consent,
			Tripped = h.RamTripped,
			Smbios = h.RamSmbiosClass,
			Sticks = devices.Where((RgbHostDevice d) =>
			{
				RgbFamily family = d.Family;
				return (family == RgbFamily.CorsairDram || (uint)(family - 9) <= 1u || (uint)(family - 18) <= 3u) ? true : false;
			}).Sum((RgbHostDevice d) => (!(d.Inner is PatriotDramDevice patriotDramDevice)) ? ((!(d.Inner is AorusDramDevice aorusDramDevice)) ? 1 : aorusDramDevice.Sticks) : patriotDramDevice.Sticks),
			Slots = list
		};
	}

	private static RgbGroupDto? GroupRow(RgbHost h, RgbGroup g, IReadOnlyList<RgbHostDevice> devices, RgbDevicePlan?[] plans)
	{
		List<int> list = new List<int>();
		int num = 0;
		int num2 = 0;
		bool flag3;
		for (int i = 0; i < devices.Count; i++)
		{
			bool flag = false;
			bool flag2 = devices[i].Inner is IRgbDeviceExtras rgbDeviceExtras && (object)rgbDeviceExtras.Fans != null;
			foreach (RgbZone zone in devices[i].Zones)
			{
				if (zone.Group == g)
				{
					flag = true;
					num += Math.Max(0, zone.LedCount);
					RgbZoneKind kind = zone.Kind;
					flag3 = (uint)(kind - 1) <= 1u;
					if (flag3 && !flag2)
					{
						num2++;
					}
				}
			}
			if (flag)
			{
				list.Add(i);
			}
		}
		if (list.Count == 0)
		{
			if (g != RgbGroup.Ram)
			{
				return null;
			}
			return RamPlaceholder(h);
		}
		int num3 = int.MaxValue;
		int num4 = int.MaxValue;
		int num5 = 0;
		int num6 = 0;
		int num7 = 0;
		int num8 = 0;
		foreach (int item3 in list)
		{
			RgbHostDevice rgbHostDevice = devices[item3];
			if (!h.DirectRouteAllowed(rgbHostDevice.Family))
			{
				num8++;
				continue;
			}
			(string Anim, int Fps) tuple = Anim(plans[item3]);
			string item = tuple.Anim;
			int item2 = tuple.Fps;
			int num9 = AnimRank(item);
			if (num9 < num3)
			{
				num3 = num9;
				num4 = item2;
			}
			else if (num9 == num3)
			{
				num4 = Math.Min(num4, item2);
			}
			switch (DeviceState(rgbHostDevice))
			{
			case "yielded":
				num6++;
				break;
			case "disabled":
			case "lost":
				num7++;
				break;
			case "readonly":
				num8++;
				break;
			default:
				num5++;
				break;
			}
		}
		string text = num3 switch
		{
			3 => "full", 
			2 => "slow", 
			1 => "hw", 
			_ => "static", 
		};
		string state;
		if (num5 > 0)
		{
			state = "ok";
		}
		else if (num6 > 0)
		{
			state = "yield";
		}
		else
		{
			state = ((num8 > 0) ? "readonly" : "error");
		}
		RgbGroupDto rgbGroupDto = new RgbGroupDto();
		rgbGroupDto.Id = RgbWireNames.Group(g);
		rgbGroupDto.Name = GroupName(h, g, devices[list[0]]);
		int count = ((g != RgbGroup.Argb) ? list.Count : num2);
		rgbGroupDto.Count = count;
		RgbGroupDto rgbGroupDto2 = rgbGroupDto;
		rgbGroupDto2.Kind = g switch
		{
			RgbGroup.Mb => "board", 
			RgbGroup.Argb => "headers", 
			RgbGroup.Ram => "modules", 
			_ => "card", 
		};
		rgbGroupDto.Anim = text;
		RgbGroupDto rgbGroupDto3 = rgbGroupDto;
		flag3 = ((text == "full" || text == "slow") ? true : false);
		rgbGroupDto3.Fps = ((flag3 && num4 != int.MaxValue) ? num4 : 0);
		rgbGroupDto.Leds = ((num > 1) ? "multi" : "single");
		rgbGroupDto.State = state;
		return rgbGroupDto;
	}

	private static RgbGroupDto? RamPlaceholder(RgbHost h)
	{
		string ramSmbiosClass = h.RamSmbiosClass;
		bool flag = RgbRamClass.Supported(ramSmbiosClass);
		string text = null;
		if ((RgbRamClass.KnownBrand(ramSmbiosClass) && !flag) || ramSmbiosClass == "unidentified")
		{
			text = "unsupported";
		}
		else if (flag && h.Consent && h.Discovery.Scanning && !h.KillSmbus)
		{
			text = "scanning";
		}
		else if (flag && h.Consent && !h.KillSmbus && h.Discovery.SmbusPassComplete && h.Discovery.SmbusOpenState == "ok")
		{
			text = "unsupported";
		}
		if (text == null)
		{
			return null;
		}
		return new RgbGroupDto
		{
			Id = RgbWireNames.Group(RgbGroup.Ram),
			Name = RgbRamClass.Display(ramSmbiosClass),
			Count = h.Smbios.Memory.Count,
			Kind = "modules",
			Anim = "static",
			Fps = 0,
			Leds = "multi",
			State = text
		};
	}

	private static (string Anim, int Fps) Anim(RgbDevicePlan? p)
	{
		if (p == null)
		{
			return (Anim: "static", Fps: 0);
		}
		switch (p.Kind)
		{
		case RgbOutputKind.Hw:
			return (Anim: "hw", Fps: 0);
		case RgbOutputKind.Frame:
			if (p.Streaming)
			{
				return (Anim: (p.Anim == "slow") ? "slow" : "full", Fps: p.Fps);
			}
			break;
		}
		return (Anim: "static", Fps: 0);
	}

	private static int AnimRank(string a)
	{
		return a switch
		{
			"full" => 3, 
			"slow" => 2, 
			"hw" => 1, 
			_ => 0, 
		};
	}

	private static string GroupName(RgbHost h, RgbGroup g, RgbHostDevice first)
	{
		if ((uint)g <= 1u)
		{
			string text = Printable(h.Smbios.BoardProduct, 64);
			if (text.Length <= 0)
			{
				return first.Name;
			}
			return text;
		}
		return first.Name;
	}

	private static string DeviceState(RgbHostDevice d)
	{
		if (d.Yielded || d.OwnershipHold != null)
		{
			return "yielded";
		}
		if (d.Lane.Lane.IsFaulted(d.Id))
		{
			return "disabled";
		}
		switch (d.Inner.Port.Health)
		{
		case DeviceHealthState.Rejected:
		case DeviceHealthState.Disabled:
			return "disabled";
		case DeviceHealthState.Lost:
			return "lost";
		default:
			if (!d.Caps.ReadOnly)
			{
				return "owned";
			}
			return "readonly";
		}
	}

	private static string? HealthReason(RgbHostDevice d)
	{
		DeviceHealthState health = d.Inner.Port.Health;
		if ((uint)(health - 3) <= 2u)
		{
			return health.ToString().ToLowerInvariant();
		}
		if (d.Inner is CorsairDramDevice { Reason: not null } corsairDramDevice)
		{
			return corsairDramDevice.Reason;
		}
		return null;
	}

	private static string Printable(string? s, int max)
	{
		if (string.IsNullOrEmpty(s))
		{
			return "";
		}
		StringBuilder stringBuilder = new StringBuilder(Math.Min(s.Length, max));
		foreach (char c in s)
		{
			if (stringBuilder.Length >= max)
			{
				break;
			}
			stringBuilder.Append((c >= ' ' && c <= '~') ? c : '?');
		}
		return stringBuilder.ToString().Trim();
	}
}
