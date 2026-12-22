using System;
using ONYX.Rgb;

namespace ONYX.NetworkHelper.Lighting.Drivers;

internal sealed class MsiEz120ActivePolicy : HidReportPolicy
{
	public static readonly MsiEz120ActivePolicy Instance = new MsiEz120ActivePolicy();

	public override int MaxReportLength => 32;

	public override int ConfigMaxPerSecond => 4;

	public override bool IsSaveShaped(HidReportKind kind, ReadOnlySpan<byte> report)
	{
		if (report.Length >= 2 && report[0] == 9)
		{
			return report[1] == 8;
		}
		return false;
	}

	public override bool Allows(HidReportKind kind, ReadOnlySpan<byte> report, out HidRateClass rate, out string reason)
	{
		rate = HidRateClass.Config;
		if (kind != HidReportKind.FeatureSet || report.Length != 32 || report[0] != 9)
		{
			reason = "ez120: only 32-byte SET_FEATURE 9";
			return false;
		}
		if (MsiEz120Packets.IsColourRow(report) || MsiEz120Packets.IsFixedPacket(report))
		{
			reason = "";
			return true;
		}
		reason = "ez120: packet 09 " + report[1].ToString("X2");
		return false;
	}
}
