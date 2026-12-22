using System;
using ONYX.Rgb;

namespace ONYX.NetworkHelper.Lighting.Drivers;

internal sealed class MsiEz120IdentityPolicy : HidReportPolicy
{
	public static readonly MsiEz120IdentityPolicy Instance = new MsiEz120IdentityPolicy();

	public override int MaxReportLength => 65;

	public override bool Allows(HidReportKind kind, ReadOnlySpan<byte> report, out HidRateClass rate, out string reason)
	{
		rate = HidRateClass.Identity;
		if (kind == HidReportKind.InputGet && report.Length >= 2 && report[0] == 9 && MsiEz120Packets.TailZero(report, 1))
		{
			reason = "";
			return true;
		}
		reason = "ez120 identity: only GET input 9";
		return false;
	}
}
