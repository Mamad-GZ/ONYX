using System;
using ONYX.Rgb;

namespace ONYX.NetworkHelper.Lighting.Drivers;

internal sealed class CorsairCommanderCorePolicy : HidReportPolicy
{
	private readonly bool _active;

	private readonly CorsairCommanderCoreProfile _profile;

	private byte _endpoint;

	private int _remaining;

	private bool _wrote;

	private readonly bool _ticket238;

	private byte[]? _originalPacket;

	public override int MaxReportLength => _profile.ReportLength;

	internal CorsairCommanderCorePolicy(bool active, CorsairCommanderCoreProfile? profile = null, bool ticket238 = false)
	{
		_active = active;
		_profile = profile ?? CorsairCommanderCoreProfile.Original;
		_ticket238 = (active & ticket238) && _profile == CorsairCommanderCoreProfile.Original;
	}

	internal void AuthorizeOriginal(byte[] original)
	{
		if (!_ticket238)
		{
			throw new InvalidOperationException("Original topology is limited to the verified 238 profile");
		}
		_originalPacket = CorsairCommanderCoreProtocol.Topology(original);
	}

	public override bool Allows(HidReportKind kind, ReadOnlySpan<byte> r, out HidRateClass rate, out string reason)
	{
		rate = (_active ? HidRateClass.Stream : HidRateClass.Identity);
		reason = "commander_core_rgb_only";
		switch (kind)
		{
		case HidReportKind.InputRead:
			return r.IsEmpty;
		case HidReportKind.Output:
			if (r.Length == MaxReportLength && r[0] == 0 && r[1] == 8)
			{
				if (r[2] == 2 && r[3] == 19 && CorsairCommanderCoreProtocol.TailZero(r, 4) && _endpoint == 0)
				{
					return true;
				}
				if ((_ticket238 || (!_active && _profile == CorsairCommanderCoreProfile.Original)) && r.SequenceEqual(CorsairCommanderCoreProtocol.ReadMode()) && _endpoint == 0)
				{
					return true;
				}
				bool flag = r[2] == 1 && r[3] == 3 && r[4] == 0;
				if (flag)
				{
					byte b = r[5];
					bool flag2 = (uint)(b - 1) <= 1u;
					flag = flag2;
				}
				if (flag && CorsairCommanderCoreProtocol.TailZero(r, 6) && _endpoint == 0)
				{
					return true;
				}
				flag = r[2] == 13 && r[3] == 0 && r[5] == 0 && CorsairCommanderCoreProtocol.TailZero(r, 6) && _endpoint == 0;
				if (flag)
				{
					bool flag2;
					if (_active)
					{
						byte b = r[4];
						bool flag3 = ((b == 30 || b == 34) ? true : false);
						bool flag4 = flag3;
						if (!flag4)
						{
							bool flag5 = _ticket238;
							if (flag5)
							{
								byte b2 = r[4];
								bool flag6 = ((b2 == 23 || b2 == 26 || b2 == 33) ? true : false);
								flag5 = flag6;
							}
							flag4 = flag5;
						}
						flag2 = flag4;
					}
					else
					{
						flag2 = r[4] == 32;
					}
					flag = flag2;
				}
				if (flag)
				{
					_endpoint = r[4];
					_remaining = 0;
					_wrote = false;
					return true;
				}
				if (r[2] == 5 && r[3] == 1 && CorsairCommanderCoreProtocol.TailZero(r, 4) && _endpoint != 0 && _remaining == 0)
				{
					_endpoint = 0;
					_wrote = false;
					return true;
				}
				if (!_active)
				{
					if (_endpoint == 32 && r[2] == 8 && r[3] == 0 && r[4] == 1)
					{
						return CorsairCommanderCoreProtocol.TailZero(r, 5);
					}
					return false;
				}
				flag = _ticket238;
				if (flag)
				{
					bool flag2;
					switch (_endpoint)
					{
					case 23:
					case 26:
					case 30:
					case 33:
						flag2 = true;
						break;
					default:
						flag2 = false;
						break;
					}
					flag = flag2;
				}
				if (flag && r.SequenceEqual(CorsairCommanderCoreProtocol.ReadLeds()))
				{
					return true;
				}
				if (r[2] == 6 && r[3] == 0 && _remaining == 0 && !_wrote)
				{
					if (_endpoint == 30 && (!_ticket238 || _originalPacket != null) && (r.SequenceEqual(_profile.Resize(CorsairCommanderCoreProtocol.Topology())) || (_originalPacket != null && r.SequenceEqual(_originalPacket))))
					{
						_wrote = true;
						return true;
					}
					if (_endpoint == 34 && r[4] == 189 && r[5] == 2 && r[6] == 0 && r[7] == 0 && r[8] == 18 && r[9] == 0)
					{
						_remaining = 699 - (MaxReportLength - 10);
						_wrote = true;
						return true;
					}
				}
				if (r[2] == 7 && r[3] == 0 && _endpoint == 34 && _remaining > 0)
				{
					int num = Math.Min(_remaining, MaxReportLength - 4);
					if (!CorsairCommanderCoreProtocol.TailZero(r, 4 + num))
					{
						return false;
					}
					_remaining -= num;
					return true;
				}
				return false;
			}
			goto default;
		default:
			return false;
		}
	}
}
