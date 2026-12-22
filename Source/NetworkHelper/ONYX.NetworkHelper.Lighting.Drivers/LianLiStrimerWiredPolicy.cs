using System;
using ONYX.Rgb;

namespace ONYX.NetworkHelper.Lighting.Drivers;

internal sealed class LianLiStrimerWiredPolicy(HidCandidate identity, bool active = false) : HidReportPolicy, IHidIdentityMetadataPolicy
{
	public override int MaxReportLength => 255;

	public bool AcceptsProductString(in HidCandidate candidate, string product)
	{
		if (!active && candidate == identity && LianLiStrimerWiredProtocol.Collection(in candidate))
		{
			return LianLiStrimerWiredProtocol.Product(product);
		}
		return false;
	}

	public override bool Allows(HidReportKind kind, ReadOnlySpan<byte> p, out HidRateClass rate, out string reason)
	{
		rate = (active ? HidRateClass.Stream : HidRateClass.Identity);
		reason = "strimer_wired_shape";
		if (!LianLiStrimerWiredProtocol.Collection(in identity))
		{
			return false;
		}
		if (!active)
		{
			if (kind != HidReportKind.InputRead || !p.IsEmpty)
			{
				return false;
			}
		}
		else
		{
			if (kind != HidReportKind.Output || p.Length != MaxReportLength || p[0] != 224)
			{
				return false;
			}
			int lane = p[1] & 0xF;
			byte b = p[1];
			if (b >= 48 && b <= 59)
			{
				if (!LianLiWiredProtocol.ZeroAfter(p, 2 + 3 * LianLiStrimerWiredProtocol.Leds(lane)))
				{
					return false;
				}
			}
			else
			{
				b = p[1];
				if (b >= 16 && b <= 27)
				{
					if (p[2] != 1 || p[3] != 0 || p[4] != 1 || !LianLiWiredProtocol.ZeroAfter(p, 5))
					{
						return false;
					}
				}
				else
				{
					if (p[1] != 44)
					{
						return false;
					}
					int num = (p[2] << 8) | p[3];
					bool flag = ((num == 63 || num == 1023 || num == 4095) ? true : false);
					if (!flag || !LianLiWiredProtocol.ZeroAfter(p, 4))
					{
						return false;
					}
				}
			}
		}
		reason = "";
		return true;
	}

	bool IHidIdentityMetadataPolicy.AcceptsProductString(in HidCandidate candidate, string product)
	{
		return AcceptsProductString(in candidate, product);
	}
}
