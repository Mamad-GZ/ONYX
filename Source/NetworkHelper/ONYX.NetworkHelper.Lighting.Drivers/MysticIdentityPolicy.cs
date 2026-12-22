using System;
using ONYX.Rgb;

namespace ONYX.NetworkHelper.Lighting.Drivers;

internal sealed class MysticIdentityPolicy : HidReportPolicy
{
	private readonly bool _any;

	private readonly bool _firmware;

	private readonly bool _get50;

	private readonly bool _mb800Firmware;

	public static MysticIdentityPolicy DenyAll { get; } = new MysticIdentityPolicy(any: false, firmwareQuery: false, get50: false);

	public override int MaxReportLength => 290;

	public MysticIdentityPolicy(bool any, bool firmwareQuery, bool get50, bool mb800FirmwareQuery = false)
	{
		_any = any;
		_firmware = any & firmwareQuery;
		_get50 = any & get50;
		_mb800Firmware = any & mb800FirmwareQuery;
	}

	public override bool Allows(HidReportKind kind, ReadOnlySpan<byte> report, out HidRateClass rate, out string reason)
	{
		rate = HidRateClass.Identity;
		reason = "";
		if (!_any)
		{
			reason = "no_route";
			return false;
		}
		switch (kind)
		{
		case HidReportKind.FeatureGet:
			if (MysticReports.IsZeroRequest(report, 82, 200) || (_get50 && MysticReports.IsZeroRequest(report, 80, 290)))
			{
				return true;
			}
			reason = "identity_get_shape";
			return false;
		case HidReportKind.Output:
			if ((_firmware && MysticReports.IsFirmwareQuery(report)) || (_mb800Firmware && report.Length > 1 && report[1] == 176 && MysticReports.IsFirmwareQuery(report)))
			{
				return true;
			}
			reason = "identity_output";
			return false;
		case HidReportKind.InputRead:
			if (_firmware || _mb800Firmware)
			{
				return true;
			}
			reason = "identity_read";
			return false;
		default:
			reason = "identity_no_set";
			return false;
		}
	}
}
