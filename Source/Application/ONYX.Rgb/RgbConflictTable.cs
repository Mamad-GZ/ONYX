using System;
using System.Collections.Generic;
using System.Linq;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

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
		new RgbConflictSourceDef(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.hd(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.hE(), new string[1] { _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.he() }, new string[1] { _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.he() }, AsusFamilies, OpenRgbPort: false, 1),
		new RgbConflictSourceDef(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.hF(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.hf(), new string[1] { _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.hG() }, Array.Empty<string>(), GigabyteFamilies, OpenRgbPort: false, 2),
		new RgbConflictSourceDef(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.hg(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.hH(), new string[1] { _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.hh() }, Array.Empty<string>(), GigabyteFamilies, OpenRgbPort: false, 3),
		new RgbConflictSourceDef(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.hI(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.hi(), new string[1] { _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.hJ() }, Array.Empty<string>(), new RgbFamily[1] { RgbFamily.GigabyteGpu }, OpenRgbPort: false, 0),
		new RgbConflictSourceDef(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.hj(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.hK(), new string[6]
		{
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.hk(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.hL(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.hl(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.hM(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.hm(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.hN()
		}, new string[4]
		{
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.hk(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.hl(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.hM(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.hm()
		}, MsiFamilies, OpenRgbPort: false, 5),
		new RgbConflictSourceDef(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.hn(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.hO(), new string[2]
		{
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.hO(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ho()
		}, new string[5]
		{
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.hP(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ho(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.hp(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.hQ(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.hq()
		}, new RgbFamily[3]
		{
			RgbFamily.CorsairDram,
			RgbFamily.CorsairCommanderCore,
			RgbFamily.LegacyCorsairDram
		}, OpenRgbPort: false, 6),
		new RgbConflictSourceDef(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.hR(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.hr(), new string[2]
		{
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.hS(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.hs()
		}, Array.Empty<string>(), Array.Empty<RgbFamily>(), OpenRgbPort: false, 0),
		new RgbConflictSourceDef(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.hT(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ht(), new string[1] { _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ht() }, new string[1] { _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ht() }, Array.Empty<RgbFamily>(), OpenRgbPort: true, 8),
		new RgbConflictSourceDef(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.hU(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.hu(), new string[1] { _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.hu() }, Array.Empty<string>(), new RgbFamily[1] { RgbFamily.SapphireGpu }, OpenRgbPort: false, 0),
		new RgbConflictSourceDef(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.hD(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.hV(), Array.Empty<string>(), Array.Empty<string>(), Array.Empty<RgbFamily>(), OpenRgbPort: false, 0),
		new RgbConflictSourceDef(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.hv(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.hW(), new string[3]
		{
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.hw(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.hX(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.hW()
		}, new string[3]
		{
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.hx(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.hX(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.hY()
		}, new RgbFamily[2]
		{
			RgbFamily.LianLiWireless,
			RgbFamily.LianLiWired
		}, OpenRgbPort: false, 11),
		new RgbConflictSourceDef(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.hy(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.hZ(), new string[1] { _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.hz() }, Array.Empty<string>(), new RgbFamily[1] { RgbFamily.ZotacGpu }, OpenRgbPort: false, 0),
		new RgbConflictSourceDef(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.IA(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ia(), new string[2]
		{
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.IB(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ib()
		}, Array.Empty<string>(), new RgbFamily[1] { RgbFamily.AsRockPolychromeUsb }, OpenRgbPort: false, 0),
		new RgbConflictSourceDef(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.IC(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ic(), Array.Empty<string>(), new string[1] { _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ID() }, new RgbFamily[1] { RgbFamily.KingstonFuryDram }, OpenRgbPort: false, 0)
	};

	private static readonly RgbCloseDef[] CloseRows = new RgbCloseDef[7]
	{
		new RgbCloseDef(1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.hd(), new string[1] { _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.he() }, new string[1] { _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.he() }),
		new RgbCloseDef(2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.hF(), Array.Empty<string>(), new string[1] { _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.hG() }),
		new RgbCloseDef(3, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.hg(), Array.Empty<string>(), new string[1] { _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.hh() }, null, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Id(), new string[4]
		{
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.IE(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ie(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.IF(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.If()
		}, ClientsFirst: true),
		new RgbCloseDef(5, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.hj(), new string[4]
		{
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.hk(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.hl(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.hM(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.hm()
		}, new string[5]
		{
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.hk(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.hL(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.hl(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.hM(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.hm()
		}, null, null, null, ClientsFirst: true),
		new RgbCloseDef(6, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.hn(), new string[5]
		{
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ho(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.hP(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.hp(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.hQ(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.hq()
		}, new string[2]
		{
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.hO(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ho()
		}, new string[4]
		{
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ho(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.IG(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.hp(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ig()
		}, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.IH(), new string[7]
		{
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ih(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.II(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ii(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.IJ(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ij(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.IK(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ik()
		}, ClientsFirst: true),
		new RgbCloseDef(8, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.hT(), new string[1] { _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ht() }, new string[1] { _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ht() }),
		new RgbCloseDef(11, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.hv(), new string[3]
		{
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.hx(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.hX(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.hY()
		}, new string[2]
		{
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.hw(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.hX()
		}, new string[1] { _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.hX() }, null, null, ClientsFirst: true)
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
		if (src.Id == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.hD())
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
		yield return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.hT();
		yield return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.hR();
		RgbConflictSourceDef[] rows = Rows;
		RgbConflictSourceDef[] array = rows;
		foreach (RgbConflictSourceDef rgbConflictSourceDef in array)
		{
			string id = rgbConflictSourceDef.Id;
			if (!(id == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.hR()) && !(id == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.hT()) && !(id == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.hD()))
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
			if (rgbConflictSourceDef.Id == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.hD())
			{
				continue;
			}
			bool flag = rgbConflictSourceDef.OpenRgbPort && openRgbPort;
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
