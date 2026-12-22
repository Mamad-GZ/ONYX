using System;
using System.Linq;

namespace ONYX.Rgb;

public static class GeilAuraDramCohort
{
	public const string Class = "geil_aura_sdk_ddr5";

	public const string Transport = "aura_sdk_app";

	public static bool Matches(SmbiosInfo? info)
	{
		if ((object)info != null && Normalize(info.BoardManufacturer) == "asustekcomputerinc" && string.Equals(info.BoardProduct?.Trim(), "PRIME H610M-A WIFI", StringComparison.OrdinalIgnoreCase) && info.Memory.Count == 2)
		{
			return info.Memory.All((SmbiosMemory m) =>
			{
				bool flag = m.MemoryType == 34 && m.FormFactor == 9;
				if (flag)
				{
					string text = Normalize(m.Manufacturer);
					bool flag2 = ((text == "geil" || text == "goldenempire") ? true : false);
					flag = flag2;
				}
				return flag && string.Equals(m.PartNumber?.Trim(), "CL40-40-40 D5-4800", StringComparison.OrdinalIgnoreCase);
			});
		}
		return false;
	}

	private static string Normalize(string? value)
	{
		return new string((value ?? "").Where(char.IsLetterOrDigit).Select(char.ToLowerInvariant).ToArray());
	}
}
