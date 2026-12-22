using System;
using System.Linq;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.Rgb;

public static class GeilAuraDramCohort
{
	public const string Class = "geil_aura_sdk_ddr5";

	public const string Transport = "aura_sdk_app";

	public static bool Matches(SmbiosInfo? info)
	{
		if ((object)info != null && Normalize(info.BoardManufacturer) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fG() && string.Equals(info.BoardProduct?.Trim(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fg(), StringComparison.OrdinalIgnoreCase) && info.Memory.Count == 2)
		{
			return info.Memory.All(delegate(SmbiosMemory m)
			{
				bool flag = m.MemoryType == 34 && m.FormFactor == 9;
				if (flag)
				{
					string text = Normalize(m.Manufacturer);
					flag = ((text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.jg() || text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.etF()) ? true : false);
				}
				return flag && string.Equals(m.PartNumber?.Trim(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.etf(), StringComparison.OrdinalIgnoreCase);
			});
		}
		return false;
	}

	private static string Normalize(string? value)
	{
		return new string((value ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()).Where(char.IsLetterOrDigit).Select(char.ToLowerInvariant).ToArray());
	}
}
