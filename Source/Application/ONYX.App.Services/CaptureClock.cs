using System;
using System.Globalization;
using System.Text.RegularExpressions;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services;

internal static class CaptureClock
{
	internal const string Tap = ",setpts@onyx_capture_clock='PTS+0*if(eq(N,0),print(-RTCTIME,24),0)'";

	private static readonly Regex Sample = new Regex(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DSQ(), RegexOptions.CultureInvariant);

	internal static DateTime? Read(string line)
	{
		Match match = Sample.Match(line);
		if (!match.Success || !long.TryParse(match.Groups[1].Value, NumberStyles.None, CultureInfo.InvariantCulture, out var result))
		{
			return null;
		}
		try
		{
			DateTime value = DateTime.UnixEpoch.AddTicks(checked(result * 10));
			int year = value.Year;
			return (year >= 2020 && year <= 2100) ? new DateTime?(value) : null;
		}
		catch (ArgumentOutOfRangeException)
		{
			return null;
		}
		catch (OverflowException)
		{
			return null;
		}
	}
}
