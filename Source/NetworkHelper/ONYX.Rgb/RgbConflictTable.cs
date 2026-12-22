using System;
using System.Collections.Generic;
using System.Linq;

namespace ONYX.Rgb;

public static class RgbConflictTable
{
	private static readonly RgbFamily[] AsusFamilies = new RgbFamily[9]
	{
		RgbFamily.AuraUsb,
		RgbFamily.AsusAuraGpu,
		RgbFamily.AsusEneGpu,
		RgbFamily.EneDram,
		RgbFamily.PatriotDram,
		RgbFamily.KingstonFuryDram,
		RgbFamily.CrucialDram,
		RgbFamily.AorusDram,
		RgbFamily.LegacyCorsairDram
	};

	private static readonly RgbFamily[] GigabyteFamilies = new RgbFamily[8]
	{
		RgbFamily.Fusion2Usb,
		RgbFamily.GigabyteGpu,
		RgbFamily.EneDram,
		RgbFamily.PatriotDram,
		RgbFamily.KingstonFuryDram,
		RgbFamily.CrucialDram,
		RgbFamily.AorusDram,
		RgbFamily.LegacyCorsairDram
	};

	private static readonly RgbFamily[] MsiFamilies = new RgbFamily[9]
	{
		RgbFamily.MysticLight,
		RgbFamily.MsiGpu,
		RgbFamily.EneDram,
		RgbFamily.PatriotDram,
		RgbFamily.KingstonFuryDram,
		RgbFamily.CrucialDram,
		RgbFamily.AorusDram,
		RgbFamily.LegacyCorsairDram,
		RgbFamily.MsiEz120
	};

	private static readonly RgbConflictSourceDef[] Rows = new RgbConflictSourceDef[14]
	{
		new RgbConflictSourceDef("C1", "Armoury Crate", new string[1] { "LightingService" }, new string[1] { "LightingService" }, AsusFamilies, OpenRgbPort: false, 1),
		new RgbConflictSourceDef("C2", "RGB Fusion", new string[1] { "RGBFusion" }, Array.Empty<string>(), GigabyteFamilies, OpenRgbPort: false, 2),
		new RgbConflictSourceDef("C3", "Gigabyte Control Center", new string[1] { "GCC" }, Array.Empty<string>(), GigabyteFamilies, OpenRgbPort: false, 3),
		new RgbConflictSourceDef("C4", "AORUS Engine", new string[1] { "AorusEngine" }, Array.Empty<string>(), new RgbFamily[1] { RgbFamily.GigabyteGpu }, OpenRgbPort: false, 0),
		new RgbConflictSourceDef("C5", "MSI Center", new string[6] { "LedKeeper", "LEDKeeper2", "LightKeeperService", "LightKeeperService2", "Mystic_Light_Service", "Dragon Center" }, new string[4] { "LedKeeper", "LightKeeperService", "LightKeeperService2", "Mystic_Light_Service" }, MsiFamilies, OpenRgbPort: false, 5),
		new RgbConflictSourceDef("C6", "iCUE", new string[2] { "iCUE", "iCUEDevicePluginHost" }, new string[5] { "CorsairService", "iCUEDevicePluginHost", "CorsairDeviceControlService", "Corsair Device Control Service", "CorsairLLAService" }, new RgbFamily[3]
		{
			RgbFamily.CorsairDram,
			RgbFamily.CorsairCommanderCore,
			RgbFamily.LegacyCorsairDram
		}, OpenRgbPort: false, 6),
		new RgbConflictSourceDef("C7", "SignalRGB", new string[2] { "SignalRgb", "SignalRgbLauncher" }, Array.Empty<string>(), Array.Empty<RgbFamily>(), OpenRgbPort: false, 0),
		new RgbConflictSourceDef("C8", "OpenRGB", new string[1] { "OpenRGB" }, new string[1] { "OpenRGB" }, Array.Empty<RgbFamily>(), OpenRgbPort: true, 8),
		new RgbConflictSourceDef("C9", "TriXX", new string[1] { "TriXX" }, Array.Empty<string>(), new RgbFamily[1] { RgbFamily.SapphireGpu }, OpenRgbPort: false, 0),
		new RgbConflictSourceDef("C10", "Dynamic Lighting", Array.Empty<string>(), Array.Empty<string>(), Array.Empty<RgbFamily>(), OpenRgbPort: false, 0),
		new RgbConflictSourceDef("C11", "L-Connect", new string[3] { "L-Connect 3", "L-Connect-Service", "L-Connect" }, new string[3] { "LConnectService", "L-Connect-Service", "L-Connect Service" }, new RgbFamily[2]
		{
			RgbFamily.LianLiWireless,
			RgbFamily.LianLiWired
		}, OpenRgbPort: false, 11),
		new RgbConflictSourceDef("C12", "ZOTAC FireStorm", new string[1] { "FireStorm" }, Array.Empty<string>(), new RgbFamily[1] { RgbFamily.ZotacGpu }, OpenRgbPort: false, 0),
		new RgbConflictSourceDef("C13", "ASRock Polychrome", new string[2] { "AsrPolychromeRGB", "PolychromeRGB" }, Array.Empty<string>(), new RgbFamily[1] { RgbFamily.AsRockPolychromeUsb }, OpenRgbPort: false, 0),
		new RgbConflictSourceDef("C14", "Kingston FURY CTRL", Array.Empty<string>(), new string[1] { "FuryControllerService" }, new RgbFamily[1] { RgbFamily.KingstonFuryDram }, OpenRgbPort: false, 0)
	};

	private static readonly RgbCloseDef[] CloseRows = new RgbCloseDef[7]
	{
		new RgbCloseDef(1, "C1", new string[1] { "LightingService" }, new string[1] { "LightingService" }),
		new RgbCloseDef(2, "C2", Array.Empty<string>(), new string[1] { "RGBFusion" }),
		new RgbCloseDef(3, "C3", Array.Empty<string>(), new string[1] { "GCC" }, null, "GIGABYTE", new string[4] { "FlashBios", "amdvbflash", "amdvbflashWin", "amdvbflashV3" }, ClientsFirst: true),
		new RgbCloseDef(5, "C5", new string[4] { "LedKeeper", "LightKeeperService", "LightKeeperService2", "Mystic_Light_Service" }, new string[5] { "LedKeeper", "LEDKeeper2", "LightKeeperService", "LightKeeperService2", "Mystic_Light_Service" }, null, null, null, ClientsFirst: true),
		new RgbCloseDef(6, "C6", new string[5] { "iCUEDevicePluginHost", "CorsairService", "CorsairDeviceControlService", "Corsair Device Control Service", "CorsairLLAService" }, new string[2] { "iCUE", "iCUEDevicePluginHost" }, new string[4] { "iCUEDevicePluginHost", "Corsair.Service", "CorsairDeviceControlService", "CueLLAccessService" }, "Corsair", new string[7] { "BragiFwUpd", "CorsairFWUpd", "CorsairFwUpdMc", "CorsairAudioFWUpd", "CorsairCmaFwUpd", "XmcBootloader", "efm8load" }, ClientsFirst: true),
		new RgbCloseDef(8, "C8", new string[1] { "OpenRGB" }, new string[1] { "OpenRGB" }),
		new RgbCloseDef(11, "C11", new string[3] { "LConnectService", "L-Connect-Service", "L-Connect Service" }, new string[2] { "L-Connect 3", "L-Connect-Service" }, new string[1] { "L-Connect-Service" }, null, null, ClientsFirst: true)
	};

	public static IReadOnlyList<RgbConflictSourceDef> Sources { get; } = Array.AsReadOnly(Rows);

	public static IReadOnlyList<RgbCloseDef> CloseTable { get; } = Array.AsReadOnly(CloseRows);

	public static IReadOnlyList<int> CloseIds { get; } = Array.AsReadOnly(new int[7] { 1, 2, 3, 5, 6, 8, 11 });

	public static RgbConflictSourceDef? ById(string id)
	{
		RgbConflictSourceDef[] rows = Rows;
		foreach (RgbConflictSourceDef rgbConflictSourceDef in rows)
		{
			if (string.Equals(rgbConflictSourceDef.Id, id, StringComparison.Ordinal))
			{
				return rgbConflictSourceDef;
			}
		}
		return null;
	}

	public static bool IsValidCloseId(int id)
	{
		return (object)Close(id) != null;
	}

	public static RgbCloseDef? Close(int id)
	{
		RgbCloseDef[] closeRows = CloseRows;
		foreach (RgbCloseDef rgbCloseDef in closeRows)
		{
			if (rgbCloseDef.Id == id)
			{
				return rgbCloseDef;
			}
		}
		return null;
	}

	public static bool Covers(RgbConflictSourceDef src, string brand, RgbFamily family)
	{
		if (src.Id == "C10")
		{
			return false;
		}
		if (family == RgbFamily.S40G)
		{
			return true;
		}
		if (src.Families.Count == 0)
		{
			return true;
		}
		if (string.Equals(RgbWireNames.BrandOf(family), brand, StringComparison.Ordinal))
		{
			return src.Families.Contains(family);
		}
		return false;
	}

	public static bool Yields(string brand, RgbFamily family, IReadOnlySet<string> presentSources)
	{
		return (object)YieldSource(brand, family, presentSources) != null;
	}

	public static RgbConflictSourceDef? YieldSource(string brand, RgbFamily family, IReadOnlySet<string> presentSources)
	{
		foreach (string item in BannerOrder())
		{
			if (presentSources.Contains(item))
			{
				RgbConflictSourceDef rgbConflictSourceDef = ById(item);
				if ((object)rgbConflictSourceDef != null && Covers(rgbConflictSourceDef, brand, family))
				{
					return rgbConflictSourceDef;
				}
			}
		}
		return null;
	}

	public static IEnumerable<string> BannerOrder()
	{
		yield return "C8";
		yield return "C7";
		RgbConflictSourceDef[] rows = Rows;
		foreach (RgbConflictSourceDef rgbConflictSourceDef in rows)
		{
			bool flag;
			switch (rgbConflictSourceDef.Id)
			{
			case "C7":
			case "C8":
			case "C10":
				flag = true;
				break;
			default:
				flag = false;
				break;
			}
			if (!flag)
			{
				yield return rgbConflictSourceDef.Id;
			}
		}
	}

	public static IReadOnlyList<string> PresentFrom(IReadOnlySet<string> processes, IReadOnlySet<string> runningServices, bool openRgbPort)
	{
		List<string> list = new List<string>();
		RgbConflictSourceDef[] rows = Rows;
		foreach (RgbConflictSourceDef rgbConflictSourceDef in rows)
		{
			if (rgbConflictSourceDef.Id == "C10")
			{
				continue;
			}
			bool flag = rgbConflictSourceDef.OpenRgbPort & openRgbPort;
			foreach (string process in rgbConflictSourceDef.Processes)
			{
				flag |= ContainsCi(processes, process);
			}
			foreach (string service in rgbConflictSourceDef.Services)
			{
				flag |= ContainsCi(runningServices, service);
			}
			if (flag)
			{
				list.Add(rgbConflictSourceDef.Id);
			}
		}
		return list;
	}

	private static bool ContainsCi(IReadOnlySet<string> set, string name)
	{
		if (set.Contains(name))
		{
			return true;
		}
		foreach (string item in set)
		{
			if (string.Equals(item, name, StringComparison.OrdinalIgnoreCase))
			{
				return true;
			}
		}
		return false;
	}
}
