using System;
using System.Globalization;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services;

internal static class UtcStamp
{
	public static string Format(DateTime utc)
	{
		return utc.ToUniversalTime().ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.djE(), DateTimeFormatInfo.InvariantInfo);
	}

	public static DateTime? Parse(string? iso)
	{
		if (!DateTime.TryParse(iso, CultureInfo.InvariantCulture, DateTimeStyles.AdjustToUniversal | DateTimeStyles.AssumeUniversal, out var result))
		{
			return null;
		}
		return result;
	}
}
