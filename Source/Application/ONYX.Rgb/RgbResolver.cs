using System;
using System.Collections.Generic;
using System.Linq;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.Rgb;

public static class RgbResolver
{
	public static RgbDevicePlan? Resolve(RgbScene scene, IRgbDevice dev, RgbPolicy policy, bool premiumAllowed, int ramFps = 4)
	{
		bool flag = RgbTopology.AppliesTo(scene, dev);
		string legacy = scene.Opt(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lK(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kq());
		RgbStrimerSettings rgbStrimerSettings = RgbStrimerSettings.From(scene);
		if (rgbStrimerSettings.Animated && policy == RgbPolicy.Animate && dev is IRgbWirelessStrimer { HasStrimer: not false })
		{
			return Resolve(scene, dev.Caps with
			{
				PreferHwForStatic = true
			}, dev.Zones, policy, premiumAllowed, ramFps);
		}
		if ((rgbStrimerSettings.Animated || rgbStrimerSettings.Brightness != 100) && (dev.Id.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lj(), StringComparison.Ordinal) || dev.Zones.Any((RgbZone zone) => RgbLedMap.IsLegacyStrimer(dev, zone, legacy))))
		{
			RgbDeviceCaps caps = dev.Caps with
			{
				PreferHwForFree = false,
				HwModes = RgbHwModes.None
			};
			if (IsUserWave(scene, premiumAllowed))
			{
				return ResolveUserWave(scene, caps, dev.Zones, policy, ramFps);
			}
			return Resolve(scene, caps, dev.Zones, policy, premiumAllowed, ramFps, rgbStrimerSettings.Animated);
		}
		if (IsUserWave(scene, premiumAllowed))
		{
			return ResolveUserWave(scene, (dev.Family == RgbFamily.MysticLight) ? dev.Caps : dev.Caps with
			{
				HwModes = (dev.Caps.HwModes & ~RgbHwModes.UserWave)
			}, dev.Zones, policy, ramFps, flag);
		}
		RgbDevicePlan rgbDevicePlan = (flag ? null : ExplicitNativePlan(scene, dev, premiumAllowed));
		if (rgbDevicePlan != null)
		{
			return rgbDevicePlan;
		}
		return Resolve(scene, flag ? dev.Caps with
		{
			PreferHwForFree = false,
			HwModes = RgbHwModes.None
		} : dev.Caps, dev.Zones, policy, premiumAllowed, ramFps);
	}

	private static bool IsUserWave(RgbScene scene, bool allowed)
	{
		if (allowed)
		{
			return scene.MineBy(scene.PremActive)?.Def.Motion == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Il();
		}
		return false;
	}

	private static RgbDevicePlan? ResolveUserWave(RgbScene scene, RgbDeviceCaps caps, IReadOnlyList<RgbZone> zones, RgbPolicy policy, int ramFps, bool layout = false)
	{
		if (caps.ReadOnly)
		{
			return null;
		}
		if ((caps.HwModes & RgbHwModes.UserWave) == 0 || (object)scene.Power != null)
		{
			return BaseLook();
		}
		RgbCustomFx rgbCustomFx = scene.MineBy(scene.PremActive);
		bool flag = false;
		foreach (RgbZone zone in zones)
		{
			if (scene.GroupOn(zone.Group))
			{
				if (zone.Group == RgbGroup.Argb && zone.Kind == RgbZoneKind.ArgbHeader && rgbCustomFx.On(zone.Group))
				{
					flag = true;
				}
				else if ((caps.HwModes & ModeFlag(scene.LookFor(zone.Group))) == 0)
				{
					return BaseLook();
				}
			}
		}
		if (!flag)
		{
			return BaseLook();
		}
		Rgb8[] array = rgbCustomFx.Hex.Select(delegate(string h)
		{
			Rgb8.TryParseHex(h, out var c);
			return c;
		}).ToArray();
		RgbPremCfg rgbPremCfg = scene.CfgFor(rgbCustomFx.Id);
		RgbWavePalette value = new RgbWavePalette(array.Length, array[0], array[1], (array.Length > 2) ? array[2] : Rgb8.Black, (array.Length > 3) ? array[3] : Rgb8.Black, rgbPremCfg.Dir == FxDir.L);
		RgbHwIntent[] array2 = new RgbHwIntent[zones.Count];
		for (int i = 0; i < zones.Count; i++)
		{
			RgbZone rgbZone = zones[i];
			if (!scene.GroupOn(rgbZone.Group))
			{
				array2[i] = new RgbHwIntent(HwMode.Off, Rgb8.Black, 0, 0);
			}
			else if (rgbZone.Group == RgbGroup.Argb && rgbZone.Kind == RgbZoneKind.ArgbHeader && rgbCustomFx.On(rgbZone.Group))
			{
				array2[i] = new RgbHwIntent(HwMode.UserWave, value.C0, rgbPremCfg.Speed, scene.PremBright)
				{
					Wave = value
				};
			}
			else
			{
				RgbLook rgbLook = scene.LookFor(rgbZone.Group);
				array2[i] = ((rgbLook.Fx == FreeFx.Static) ? StaticHwIntent(rgbLook) : new RgbHwIntent(HwModeFor(rgbLook.Fx), RgbFxMath.ToLed(rgbLook.Color), rgbLook.Speed, rgbLook.Bright));
			}
		}
		return new RgbDevicePlan
		{
			Kind = RgbOutputKind.Hw,
			Hw = array2,
			Anim = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lo()
		};
		RgbDevicePlan? BaseLook()
		{
			RgbDevicePlan rgbDevicePlan = Resolve(scene, layout ? caps with
			{
				PreferHwForFree = false,
				HwModes = RgbHwModes.None
			} : caps, zones, policy, premiumAllowed: false, ramFps);
			if (rgbDevicePlan != null)
			{
				return new RgbDevicePlan
				{
					Kind = rgbDevicePlan.Kind,
					Fps = rgbDevicePlan.Fps,
					Hw = rgbDevicePlan.Hw,
					Snapshot = rgbDevicePlan.Snapshot,
					DutyPct = rgbDevicePlan.DutyPct,
					Premium = false,
					RefreshUnchanged = rgbDevicePlan.RefreshUnchanged,
					Anim = rgbDevicePlan.Anim,
					SuppressPremium = true
				};
			}
			return null;
		}
	}

	private static RgbDevicePlan? ExplicitNativePlan(RgbScene scene, IRgbDevice dev, bool premiumAllowed)
	{
		if (dev.Family != RgbFamily.MysticLight || dev.Caps.ReadOnly || (dev.Caps.HwModes & RgbHwModes.Meteor) == 0 || scene.Opt(dev.Id, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ku()) != _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.KV() || (object)scene.Power != null)
		{
			return null;
		}
		bool flag = false;
		bool flag2 = premiumAllowed && (object)scene.PremDef(scene.PremActive) != null;
		foreach (RgbZone zone in dev.Zones)
		{
			if (scene.GroupOn(zone.Group))
			{
				if (flag2 && scene.PremOn(zone.Group))
				{
					return null;
				}
				if (zone.Group == RgbGroup.Argb && zone.Kind == RgbZoneKind.ArgbHeader)
				{
					flag = true;
				}
				else if ((dev.Caps.HwModes & ModeFlag(scene.LookFor(zone.Group))) == 0)
				{
					return null;
				}
			}
		}
		if (!flag)
		{
			return null;
		}
		RgbHwIntent[] array = new RgbHwIntent[dev.Zones.Count];
		for (int i = 0; i < dev.Zones.Count; i++)
		{
			RgbZone rgbZone = dev.Zones[i];
			if (!scene.GroupOn(rgbZone.Group))
			{
				array[i] = new RgbHwIntent(HwMode.Off, Rgb8.Black, 0, 0);
				continue;
			}
			RgbLook rgbLook = scene.LookFor(rgbZone.Group);
			HwMode hwMode = ((rgbZone.Group == RgbGroup.Argb && rgbZone.Kind == RgbZoneKind.ArgbHeader) ? HwMode.Meteor : HwModeFor(rgbLook.Fx));
			array[i] = ((hwMode == HwMode.Static) ? StaticHwIntent(rgbLook) : new RgbHwIntent(hwMode, RgbFxMath.ToLed(rgbLook.Color), rgbLook.Speed, rgbLook.Bright));
		}
		return new RgbDevicePlan
		{
			Kind = RgbOutputKind.Hw,
			Hw = array,
			Anim = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lo()
		};
	}

	public static RgbDevicePlan? Resolve(RgbScene scene, RgbDeviceCaps caps, IReadOnlyList<RgbZone> zones, RgbPolicy policy, bool premiumAllowed, int ramFps = 4, bool forceAnimation = false)
	{
		if (IsUserWave(scene, premiumAllowed))
		{
			return ResolveUserWave(scene, caps, zones, policy, ramFps);
		}
		if (caps.ReadOnly)
		{
			return null;
		}
		bool flag = false;
		foreach (RgbZone zone in zones)
		{
			if (scene.GroupOn(zone.Group))
			{
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			return RgbDevicePlan.Off;
		}
		bool flag2 = false;
		if (premiumAllowed && (object)scene.PremDef(scene.PremActive) != null)
		{
			foreach (RgbZone zone2 in zones)
			{
				if (scene.GroupOn(zone2.Group) && scene.PremOn(zone2.Group))
				{
					flag2 = true;
					break;
				}
			}
		}
		bool flag3 = forceAnimation;
		bool flag4 = true;
		foreach (RgbZone zone3 in zones)
		{
			if (!scene.GroupOn(zone3.Group))
			{
				continue;
			}
			if (flag2 && scene.PremOn(zone3.Group))
			{
				flag3 = true;
				flag4 = false;
				continue;
			}
			RgbLook rgbLook = scene.LookFor(zone3.Group);
			if (rgbLook.Fx != 0)
			{
				flag3 = true;
			}
			if ((caps.HwModes & ModeFlag(rgbLook)) == 0)
			{
				flag4 = false;
			}
		}
		if ((object)scene.Power != null)
		{
			flag3 = true;
			flag4 = false;
		}
		if (!flag3)
		{
			if (caps.PreferHwForStatic && flag4)
			{
				return HwPlan(scene, zones, preserveStaticPixels: true);
			}
			return Static(flag2, snapshot: false);
		}
		bool flag5 = policy != RgbPolicy.Animate;
		switch (caps.Class)
		{
		case RgbClass.UsbDirect:
		{
			if (!flag5)
			{
				if (caps.PreferHwForFree && flag4)
				{
					return HwPlan(scene, zones);
				}
				int num = Math.Min(caps.StreamMaxFps, 30);
				if (num > 0)
				{
					return Stream(num, (num <= 4) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lR() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lq(), flag2);
				}
				if (!flag4)
				{
					return Static(flag2, snapshot: true);
				}
				return HwPlan(scene, zones);
			}
			if (flag4)
			{
				return HwPlan(scene, zones);
			}
			int num2 = ((policy == RgbPolicy.HoldGame) ? Math.Min(Math.Min(caps.StreamMaxFps, 30), 0) : 0);
			if (num2 <= 0)
			{
				return Static(flag2, snapshot: true);
			}
			return Stream(num2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lq(), flag2);
		}
		case RgbClass.StorageDirect:
			if (!flag5 && caps.StreamMaxFps > 0)
			{
				return Stream(Math.Min(caps.StreamMaxFps, 4), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lR(), flag2);
			}
			return Static(flag2, snapshot: true);
		case RgbClass.UsbZone:
			if (!flag4)
			{
				return Static(flag2, snapshot: true);
			}
			return HwPlan(scene, zones);
		case RgbClass.SmbusRam:
		{
			if (flag5)
			{
				return Static(flag2, snapshot: true);
			}
			int num3 = Math.Clamp(ramFps, 0, 30);
			if (caps.StreamMaxFps > 0)
			{
				num3 = Math.Min(num3, caps.StreamMaxFps);
			}
			if (num3 <= 0)
			{
				return Static(flag2, snapshot: true);
			}
			return new RgbDevicePlan
			{
				Kind = RgbOutputKind.Frame,
				Fps = num3,
				DutyPct = 25,
				Premium = flag2,
				Anim = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lR()
			};
		}
		case RgbClass.GpuNv:
		{
			if (caps.StreamMaxFps <= 0)
			{
				break;
			}
			if (flag5)
			{
				if (!flag4)
				{
					return Static(flag2, snapshot: true);
				}
				return HwPlan(scene, zones);
			}
			int val = (caps.StreamKeepAlive ? 6 : 2);
			return Stream(Math.Min(caps.StreamMaxFps, val), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lR(), flag2, caps.StreamKeepAlive);
		}
		}
		if (!flag4)
		{
			return Static(flag2, snapshot: true);
		}
		return HwPlan(scene, zones);
	}

	public static HwMode HwModeFor(FreeFx fx)
	{
		return fx switch
		{
			FreeFx.Breath => HwMode.Breath, 
			FreeFx.Cycle => HwMode.Cycle, 
			FreeFx.Wave => HwMode.Rainbow, 
			_ => HwMode.Static, 
		};
	}

	private static RgbHwModes ModeFlag(RgbLook look)
	{
		if (look.UsesRainbow)
		{
			return RgbHwModes.None;
		}
		return ModeFlag(look.Fx);
	}

	private static RgbHwModes ModeFlag(FreeFx fx)
	{
		return fx switch
		{
			FreeFx.Breath => RgbHwModes.Breath, 
			FreeFx.Cycle => RgbHwModes.Cycle, 
			FreeFx.Wave => RgbHwModes.Rainbow, 
			FreeFx.Music => RgbHwModes.None, 
			FreeFx.Fill => RgbHwModes.None, 
			FreeFx.SoftWave => RgbHwModes.None, 
			FreeFx.Comet => RgbHwModes.None, 
			FreeFx.Twinkle => RgbHwModes.None, 
			FreeFx.Heartbeat => RgbHwModes.None, 
			_ => RgbHwModes.Static, 
		};
	}

	private static RgbDevicePlan Static(bool premium, bool snapshot)
	{
		return new RgbDevicePlan
		{
			Kind = RgbOutputKind.Frame,
			Fps = 0,
			Snapshot = snapshot,
			Premium = premium,
			Anim = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.HT()
		};
	}

	private static RgbDevicePlan Stream(int fps, string anim, bool premium, bool refreshUnchanged = false)
	{
		return new RgbDevicePlan
		{
			Kind = RgbOutputKind.Frame,
			Fps = fps,
			Premium = premium,
			Anim = anim,
			RefreshUnchanged = refreshUnchanged
		};
	}

	private static RgbDevicePlan HwPlan(RgbScene scene, IReadOnlyList<RgbZone> zones, bool preserveStaticPixels = false)
	{
		RgbHwIntent[] array = new RgbHwIntent[zones.Count];
		for (int i = 0; i < zones.Count; i++)
		{
			RgbZone rgbZone = zones[i];
			if (!scene.GroupOn(rgbZone.Group))
			{
				array[i] = new RgbHwIntent(HwMode.Off, Rgb8.Black, 0, 0);
				continue;
			}
			RgbLook rgbLook = scene.LookFor(rgbZone.Group);
			array[i] = ((preserveStaticPixels && rgbLook.Fx == FreeFx.Static) ? StaticHwIntent(rgbLook) : new RgbHwIntent(HwModeFor(rgbLook.Fx), RgbFxMath.ToLed(rgbLook.Color), rgbLook.Speed, rgbLook.Bright));
		}
		return new RgbDevicePlan
		{
			Kind = RgbOutputKind.Hw,
			Hw = array,
			Anim = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lo()
		};
	}

	private static RgbHwIntent StaticHwIntent(RgbLook look)
	{
		RgbF b = RgbF.From(look.Color);
		RgbF c = RgbFxMath.Mix(in RgbEffects.OffBlack, in b, (double)look.Bright / 100.0);
		return new RgbHwIntent(HwMode.Static, RgbFxMath.ToLed(in c), look.Speed, (look.Bright != 0) ? 100 : 0);
	}
}
