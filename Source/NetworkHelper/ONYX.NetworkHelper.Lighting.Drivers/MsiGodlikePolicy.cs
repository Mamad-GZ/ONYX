using System;
using ONYX.Rgb;

namespace ONYX.NetworkHelper.Lighting.Drivers;

internal sealed class MsiGodlikePolicy : HidReportPolicy
{
	private readonly byte[] _base;

	public override int MaxReportLength => 290;

	public override int ConfigMaxPerSecond => 4;

	public MsiGodlikePolicy(byte[] baseCfg)
	{
		_base = (byte[])baseCfg.Clone();
	}

	public override bool IsSaveShaped(HidReportKind kind, ReadOnlySpan<byte> r)
	{
		if (kind == HidReportKind.FeatureSet && r.Length > 289 && r[0] == 80)
		{
			return r[289] != 0;
		}
		return false;
	}

	public override bool Allows(HidReportKind kind, ReadOnlySpan<byte> r, out HidRateClass rate, out string reason)
	{
		rate = HidRateClass.Config;
		reason = "";
		switch (kind)
		{
		case HidReportKind.Output:
			if (r.SequenceEqual(MsiGodlikePackets.Handshake))
			{
				return true;
			}
			reason = "output_not_handshake";
			return false;
		case HidReportKind.FeatureSet:
			if (r.Length >= 1)
			{
				if (r[0] == 80)
				{
					if (r.Length != 290 || r[289] != 0)
					{
						reason = "config_shape";
						return false;
					}
					for (int i = 1; i < 289; i++)
					{
						if (r[i] != _base[i] && Array.IndexOf(MsiGodlikePackets.AllowedRows, MsiGodlikePackets.RowOf(i)) < 0)
						{
							reason = "config_row_" + MsiGodlikePackets.RowOf(i);
							return false;
						}
					}
					return true;
				}
				if (r[0] == 81)
				{
					rate = HidRateClass.Stream;
					if (r.Length < 7 || r[1] != 9 || r[2] != 4 || r[3] != 0 || r[4] != 0 || r[5] != 0 || r[6] > 60 || r.Length != 7 + 3 * r[6])
					{
						reason = "frame_shape";
						return false;
					}
					return true;
				}
				reason = "report_not_allowed";
				return false;
			}
			goto default;
		default:
			reason = "report_not_allowed";
			return false;
		}
	}
}
