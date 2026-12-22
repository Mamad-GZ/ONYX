using System;
using ONYX.Rgb;

namespace ONYX.NetworkHelper.Lighting.Drivers;

public sealed class AsusAuraUsbIdentityPolicy : HidReportPolicy
{
	private readonly int _outLen;

	public override int MaxReportLength => Math.Clamp(_outLen, 1, 1024);

	public AsusAuraUsbIdentityPolicy(int outputLen)
	{
		_outLen = outputLen;
	}

	public override bool Allows(HidReportKind kind, ReadOnlySpan<byte> report, out HidRateClass rate, out string reason)
	{
		rate = HidRateClass.Identity;
		reason = "";
		switch (kind)
		{
		case HidReportKind.InputRead:
			return true;
		default:
			reason = "aura_identity_kind";
			return false;
		case HidReportKind.Output:
		{
			bool flag = _outLen < 65 || report.Length != _outLen || report[0] != 236;
			if (!flag)
			{
				byte b = report[1];
				bool flag2 = ((b == 130 || b == 176) ? true : false);
				flag = !flag2;
			}
			if (flag || !AsusAuraUsbPackets.ZeroFrom(report, 2))
			{
				reason = "aura_identity_only";
				return false;
			}
			return true;
		}
		}
	}

	public override bool IsSaveShaped(HidReportKind kind, ReadOnlySpan<byte> report)
	{
		return AsusAuraUsbActivePolicy.SaveShape(report);
	}
}
