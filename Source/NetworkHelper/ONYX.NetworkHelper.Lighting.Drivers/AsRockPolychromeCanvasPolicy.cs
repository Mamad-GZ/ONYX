using System;
using ONYX.Rgb;

namespace ONYX.NetworkHelper.Lighting.Drivers;

internal sealed class AsRockPolychromeCanvasPolicy : HidReportPolicy
{
	private readonly int _bytes;

	private int _remaining;

	public override int MaxReportLength => 65;

	internal AsRockPolychromeCanvasPolicy(int ledCount)
	{
		if ((ledCount < 1 || ledCount > 800) ? true : false)
		{
			throw new ArgumentOutOfRangeException("ledCount");
		}
		_bytes = (ledCount + 8) * 3;
	}

	public override bool IsSaveShaped(HidReportKind kind, ReadOnlySpan<byte> report)
	{
		if (kind == HidReportKind.Output && report.Length > 1)
		{
			return report[1] == 18;
		}
		return false;
	}

	public override bool Allows(HidReportKind kind, ReadOnlySpan<byte> r, out HidRateClass rate, out string reason)
	{
		rate = HidRateClass.Stream;
		reason = "asrock_canvas_shape";
		if (kind == HidReportKind.InputRead)
		{
			return r.IsEmpty;
		}
		bool flag = kind == HidReportKind.Output && r.Length == 65 && r[0] == 0 && r[2] == 0;
		if (flag)
		{
			bool flag2 = r[1] == 17 && r[3] < 8;
			if (!flag2)
			{
				bool flag3 = r[1] == 20;
				if (flag3)
				{
					byte b = r[3];
					bool flag4 = (uint)(b - 1) <= 2u;
					flag3 = flag4;
				}
				flag2 = flag3;
			}
			flag = flag2;
		}
		if (flag && AsRockPolychromeUsbProtocol.ZeroAfter(r, 4))
		{
			rate = HidRateClass.Identity;
			reason = "";
			return true;
		}
		if (kind != HidReportKind.Output || r.Length != 65 || r[0] != 0 || r[1] != 16 || r[2] != 0 || r[3] != byte.MaxValue || r[64] != 101)
		{
			return false;
		}
		bool flag5 = r[4] == 227;
		if (flag5 && (r[5] != 0 || r[6] != 0 || r[7] != byte.MaxValue || r[8] != 0))
		{
			return false;
		}
		if (!flag5 && (r[4] != 228 || _remaining <= 0))
		{
			return false;
		}
		int num = (flag5 ? _bytes : _remaining);
		int num2 = (flag5 ? 9 : 5);
		int num3 = Math.Min(flag5 ? 54 : 57, num);
		for (int i = num2 + num3; i < 64; i++)
		{
			if (r[i] != 0)
			{
				return false;
			}
		}
		_remaining = num - num3;
		reason = "";
		return true;
	}
}
