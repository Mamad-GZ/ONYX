using System;
using System.Collections.Generic;
using System.Linq;
using ONYX.Rgb;

namespace ONYX.NetworkHelper.Lighting.Drivers;

public sealed class AsRockPolychromeUsbPolicy : HidReportPolicy
{
	private readonly IReadOnlySet<byte>? _slots;

	public override int MaxReportLength => 65;

	public AsRockPolychromeUsbPolicy(IEnumerable<byte>? slots = null)
	{
		_slots = slots?.ToHashSet();
	}

	public override bool IsSaveShaped(HidReportKind kind, ReadOnlySpan<byte> r)
	{
		if (kind == HidReportKind.Output && r.Length > 1)
		{
			return r[1] == 18;
		}
		return false;
	}

	public override bool Allows(HidReportKind kind, ReadOnlySpan<byte> r, out HidRateClass rate, out string reason)
	{
		rate = ((_slots != null) ? HidRateClass.Stream : HidRateClass.Identity);
		reason = "asrock_usb_shape";
		switch (kind)
		{
		case HidReportKind.InputRead:
			reason = "";
			return true;
		case HidReportKind.Output:
			if (r.Length == MaxReportLength && r[0] == 0 && r[2] == 0)
			{
				if (_slots == null)
				{
					bool flag = r[1] == 20;
					if (flag)
					{
						byte b = r[3];
						bool flag2 = (uint)(b - 1) <= 2u;
						flag = flag2;
					}
					if ((!flag && (r[1] != 17 || r[3] >= 8)) || !AsRockPolychromeUsbProtocol.ZeroAfter(r, 4))
					{
						return false;
					}
				}
				else
				{
					bool flag = r[1] != 16 || !_slots.Contains(r[3]);
					if (!flag)
					{
						byte b = r[4];
						bool flag2 = (((uint)b <= 2u || b == 4 || b == 14) ? true : false);
						flag = !flag2;
					}
					if (flag || r[9] != byte.MaxValue || !AsRockPolychromeUsbProtocol.ZeroAfter(r, 10))
					{
						return false;
					}
				}
				reason = "";
				return true;
			}
			goto default;
		default:
			return false;
		}
	}
}
