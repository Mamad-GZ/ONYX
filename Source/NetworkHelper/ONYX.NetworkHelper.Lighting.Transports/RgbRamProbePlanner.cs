using System;
using System.Collections.Generic;
using System.Linq;
using ONYX.NetworkHelper.Lighting.Drivers;
using ONYX.Rgb;

namespace ONYX.NetworkHelper.Lighting.Transports;

public static class RgbRamProbePlanner
{
	public const int Ddr4 = 26;

	public const int Ddr5Type = 34;

	public const int FormFactorDimm = 9;

	private static readonly byte[] CorsairFollow = new byte[1] { 68 };

	private static readonly byte[] EneFollow = BuildEneFollow();

	public static SmbusProbePlan Plan(SmbiosInfo smbios)
	{
		IReadOnlyList<SmbiosMemory> memory = smbios.Memory;
		bool flag = memory.Count > 0 && memory.All((SmbiosMemory m) => m.MemoryType == 34);
		bool flag2 = memory.Count > 0 && memory.All((SmbiosMemory m) => m.MemoryType == 26);
		bool flag3 = memory.Count > 0 && memory.All((SmbiosMemory m) => m.FormFactor == 9);
		bool flag4 = memory.Any(IsPatriot);
		bool flag5 = smbios.BoardManufacturer.Contains("gigabyte", StringComparison.OrdinalIgnoreCase);
		List<SmbusProbeTarget> list = new List<SmbusProbeTarget>();
		List<string> list2 = new List<string>();
		if (flag & flag3)
		{
			for (byte b = 24; b <= 27; b++)
			{
				list.Add(new SmbusProbeTarget(b, "corsair-ddr5", 67, CorsairFollow));
			}
		}
		else if (flag)
		{
			list2.Add("corsair-ddr5 window skipped: not every module reports DIMM form factor");
		}
		if (flag2)
		{
			for (byte b2 = 88; b2 <= 95; b2++)
			{
				list.Add(new SmbusProbeTarget(b2, "corsair-ddr4", 67, CorsairFollow));
			}
		}
		if (!flag && !flag2)
		{
			list2.Add("memory generation unknown or mixed: only the 0x70-0x77 window");
		}
		for (byte b3 = 112; b3 <= 119; b3++)
		{
			if ((b3 == 116) & flag5)
			{
				list2.Add("0x74 skipped: Gigabyte board");
			}
			else if ((b3 == 119) & flag4)
			{
				list2.Add("0x77 skipped: Patriot module present");
			}
			else
			{
				list.Add(new SmbusProbeTarget(b3, "ene", 160, EneFollow));
			}
		}
		if (flag2)
		{
			for (byte b4 = 57; b4 <= 61; b4++)
			{
				list.Add(new SmbusProbeTarget(b4, "ene", 160, EneFollow));
			}
		}
		return new SmbusProbePlan(flag, list, list2);
	}

	public static bool IsPatriot(SmbiosMemory m)
	{
		return PatriotDram.IsPatriotLooking(m);
	}

	private static byte[] BuildEneFollow()
	{
		List<byte> list = new List<byte>();
		for (int i = 161; i <= 175; i++)
		{
			list.Add((byte)i);
		}
		for (int j = 144; j <= 159; j++)
		{
			list.Add((byte)j);
		}
		return list.ToArray();
	}
}
