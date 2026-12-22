using System;
using System.Linq;

namespace ONYX.NetworkHelper.Lighting.Drivers;

public static class CorsairDramModels
{
	public const ushort Vid = 6940;

	public static readonly CorsairDramModel VengeanceProDdr4 = new CorsairDramModel("Corsair Vengeance RGB Pro DDR4", 10, Reverse: false);

	public static readonly CorsairDramModel DominatorPlatinumDdr4 = new CorsairDramModel("Corsair Dominator Platinum RGB DDR4", 12, Reverse: true);

	public static readonly CorsairDramModel VengeanceProSlDdr4 = new CorsairDramModel("Corsair Vengeance RGB Pro SL DDR4", 10, Reverse: false);

	public static readonly CorsairDramModel VengeanceRsDdr4 = new CorsairDramModel("Corsair Vengeance RGB RS DDR4", 6, Reverse: false);

	public static readonly CorsairDramModel DominatorPlatinumDdr5 = new CorsairDramModel("Corsair Dominator Platinum RGB DDR5", 12, Reverse: true);

	public static readonly CorsairDramModel VengeanceDdr5 = new CorsairDramModel("Corsair Vengeance RGB DDR5", 10, Reverse: false);

	public static readonly CorsairDramModel DominatorTitaniumDdr5 = new CorsairDramModel("Corsair Dominator Titanium RGB DDR5", 12, Reverse: true);

	public static readonly CorsairDramModel VengeanceShugoDdr5 = new CorsairDramModel("Corsair Vengeance Shugo Series DDR5", 10, Reverse: false);

	public static readonly CorsairDramModel VengeanceRsDdr5 = new CorsairDramModel("Corsair Vengeance RGB RS DDR5", 6, Reverse: false);

	public static readonly CorsairDramModel Unknown = new CorsairDramModel("Corsair RGB DIMM", 10, Reverse: false);

	private static readonly (ushort Pid, CorsairDramModel Model)[] PidTable = new (ushort, CorsairDramModel)[26]
	{
		(256, VengeanceProDdr4),
		(257, VengeanceProDdr4),
		(512, DominatorPlatinumDdr4),
		(513, DominatorPlatinumDdr4),
		(768, VengeanceProSlDdr4),
		(769, VengeanceProSlDdr4),
		(1024, VengeanceRsDdr4),
		(1025, VengeanceRsDdr4),
		(1536, DominatorPlatinumDdr5),
		(1537, DominatorPlatinumDdr5),
		(1792, VengeanceDdr5),
		(1793, VengeanceDdr5),
		(2304, VengeanceDdr5),
		(2305, VengeanceDdr5),
		(2320, VengeanceDdr5),
		(2321, VengeanceDdr5),
		(2048, DominatorTitaniumDdr5),
		(2049, DominatorTitaniumDdr5),
		(2064, DominatorTitaniumDdr5),
		(2065, DominatorTitaniumDdr5),
		(2560, VengeanceShugoDdr5),
		(2561, VengeanceShugoDdr5),
		(2576, VengeanceShugoDdr5),
		(2577, VengeanceShugoDdr5),
		(2816, VengeanceRsDdr5),
		(2817, VengeanceRsDdr5)
	};

	private static readonly (string Prefix, CorsairDramModel Model)[] PrefixTable = new (string, CorsairDramModel)[4]
	{
		("CMT", new CorsairDramModel("Corsair Dominator Platinum RGB", 12, Reverse: true)),
		("CMH", new CorsairDramModel("Corsair Vengeance RGB Pro SL", 10, Reverse: false)),
		("CMN", new CorsairDramModel("Corsair Vengeance RGB RT", 10, Reverse: false)),
		("CMG", new CorsairDramModel("Corsair Vengeance RGB RS", 6, Reverse: false))
	};

	public static int PidCount => PidTable.Length;

	public static int ModelCount => PidTable.Select(((ushort Pid, CorsairDramModel Model) p) => p.Model).Distinct().Count();

	public static CorsairDramModel? ByPid(ushort pid)
	{
		if (pid == 0 || pid == ushort.MaxValue)
		{
			return null;
		}
		(ushort, CorsairDramModel)[] pidTable = PidTable;
		for (int i = 0; i < pidTable.Length; i++)
		{
			var (num, result) = pidTable[i];
			if (num == pid)
			{
				return result;
			}
		}
		return null;
	}

	public static CorsairDramModel? ByPartPrefix(string? prefix3)
	{
		if (prefix3 == null || prefix3.Length != 3)
		{
			return null;
		}
		(string, CorsairDramModel)[] prefixTable = PrefixTable;
		for (int i = 0; i < prefixTable.Length; i++)
		{
			var (a, result) = prefixTable[i];
			if (string.Equals(a, prefix3, StringComparison.OrdinalIgnoreCase))
			{
				return result;
			}
		}
		return null;
	}
}
