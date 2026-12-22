using System.Collections.Generic;
using System.Linq;

namespace ONYX.Rgb;

public static class SmbusDimm
{
	public const int TypeDdr4 = 26;

	public const int TypeDdr5 = 34;

	public static SmbusDimmGen FromSmbios(SmbiosInfo? smbios)
	{
		IReadOnlyList<SmbiosMemory> readOnlyList = smbios?.Memory;
		if (readOnlyList == null || readOnlyList.Count == 0)
		{
			return SmbusDimmGen.Unknown;
		}
		if (readOnlyList.All((SmbiosMemory m) => m.MemoryType == 26))
		{
			return SmbusDimmGen.Ddr4;
		}
		if (readOnlyList.All((SmbiosMemory m) => m.MemoryType == 34))
		{
			return SmbusDimmGen.Ddr5;
		}
		return SmbusDimmGen.Unknown;
	}

	public static bool IsDdr5(SmbusDimmGen g)
	{
		if ((uint)(g - 2) <= 2u)
		{
			return true;
		}
		return false;
	}
}
