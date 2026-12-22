using System;
using ONYX.Rgb;

namespace ONYX.NetworkHelper.Lighting.Drivers;

public sealed class GigabyteFusion2UsbIdentityPolicy : HidReportPolicy
{
	private readonly bool _allowCal2;

	private readonly int _len;

	public override int MaxReportLength => _len;

	public GigabyteFusion2UsbIdentityPolicy(bool allowCal2, int reportLen)
	{
		_allowCal2 = allowCal2;
		_len = Math.Clamp(reportLen, 64, 1024);
	}

	public override bool Allows(HidReportKind kind, ReadOnlySpan<byte> report, out HidRateClass rate, out string reason)
	{
		rate = HidRateClass.Identity;
		if (report.Length != _len || report[0] != 204)
		{
			reason = "fusion2 identity: shape";
			return false;
		}
		switch (kind)
		{
		case HidReportKind.FeatureGet:
			if (!Fusion2Commands.TailZero(report, 1))
			{
				reason = "fusion2 identity: get request not clean";
				return false;
			}
			reason = "";
			return true;
		default:
			reason = "fusion2 identity: only feature reports";
			return false;
		case HidReportKind.FeatureSet:
		{
			byte b = report[1];
			if (b != 96 && (b != 97 || !_allowCal2))
			{
				reason = "fusion2 identity: command 0x" + b.ToString("X2");
				return false;
			}
			if (!Fusion2Commands.TailZero(report, 2))
			{
				reason = "fusion2 identity: payload";
				return false;
			}
			reason = "";
			return true;
		}
		}
	}

	public override bool IsSaveShaped(HidReportKind kind, ReadOnlySpan<byte> report)
	{
		return Fusion2Commands.IsSaveShaped(report);
	}
}
