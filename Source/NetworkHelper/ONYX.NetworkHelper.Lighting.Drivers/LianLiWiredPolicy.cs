using System;
using ONYX.Rgb;

namespace ONYX.NetworkHelper.Lighting.Drivers;

internal sealed class LianLiWiredPolicy : HidReportPolicy, IHidIdentityMetadataPolicy
{
	private readonly HidCandidate _identity;

	private readonly bool _active;

	private readonly bool _sl;

	public override int MaxReportLength => 353;

	internal LianLiWiredPolicy(in HidCandidate identity, bool active = false)
	{
		_identity = identity;
		_active = active;
		_sl = LianLiWiredProtocol.IsSl(identity.Pid);
	}

	public bool AcceptsProductString(in HidCandidate c, string product)
	{
		string version;
		if (!_active && c == _identity && LianLiWiredProtocol.Collection(in c))
		{
			return LianLiWiredProtocol.Product(c.Pid, product, out version);
		}
		return false;
	}

	public override bool Allows(HidReportKind kind, ReadOnlySpan<byte> p, out HidRateClass rate, out string reason)
	{
		rate = (_active ? HidRateClass.Stream : HidRateClass.Identity);
		reason = "lianli_wired_shape";
		if (!LianLiWiredProtocol.Collection(in _identity))
		{
			return false;
		}
		if (!_active)
		{
			if (kind != HidReportKind.InputRead)
			{
				return false;
			}
			reason = "";
			return true;
		}
		if (kind != HidReportKind.Output || p.Length != MaxReportLength || p[0] != 224)
		{
			return false;
		}
		if (p[1] == 16 && p[2] == (_sl ? 50 : 96))
		{
			if (p[3] >> 4 > 3 || (p[3] & 0xF) < 1 || (p[3] & 0xF) > (_sl ? 4 : 6) || !LianLiWiredProtocol.ZeroAfter(p, 4))
			{
				return false;
			}
		}
		else if (_sl && p[1] == 16 && p[2] == 52)
		{
			if (!LianLiWiredProtocol.ZeroAfter(p, 3))
			{
				return false;
			}
		}
		else
		{
			byte b = p[1];
			if (b >= 48 && b <= 51)
			{
				if (!LianLiWiredProtocol.ZeroAfter(p, 2 + (_sl ? 64 : 96) * 3))
				{
					return false;
				}
				if (!_sl)
				{
					for (int i = 2; i < 290; i += 3)
					{
						if (p[i] + p[i + 1] + p[i + 2] > 460)
						{
							return false;
						}
					}
				}
			}
			else
			{
				b = p[1];
				if (b < 16 || b > 19)
				{
					return false;
				}
				b = p[2];
				bool flag = (((uint)(b - 1) <= 1u || b == 5) ? true : false);
				bool flag2 = !flag;
				if (!flag2)
				{
					byte b2 = p[3];
					bool flag3 = (((uint)b2 <= 2u || (uint)(b2 - 254) <= 1u) ? true : false);
					flag2 = !flag3;
				}
				bool flag4 = flag2 || p[4] != 0;
				if (!flag4)
				{
					byte b2 = p[5];
					bool flag3 = (((uint)b2 <= 3u || b2 == 8) ? true : false);
					flag4 = !flag3;
				}
				if (flag4 || !LianLiWiredProtocol.ZeroAfter(p, 6))
				{
					return false;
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
