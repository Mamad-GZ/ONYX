using System;
using ONYX.Rgb;

namespace ONYX.NetworkHelper.Lighting.Drivers;

public sealed class AsusAuraUsbActivePolicy : HidReportPolicy
{
	private readonly AuraUsbLayout _layout;

	private readonly int _outLen;

	public override int MaxReportLength => Math.Clamp(_outLen, 1, 1024);

	public AsusAuraUsbActivePolicy(AuraUsbLayout layout, int outputLen)
	{
		_layout = layout;
		_outLen = outputLen;
	}

	public override bool Allows(HidReportKind kind, ReadOnlySpan<byte> report, out HidRateClass rate, out string reason)
	{
		rate = HidRateClass.Config;
		reason = "";
		if (kind != HidReportKind.Output)
		{
			reason = "aura_active_kind";
			return false;
		}
		if (report.Length != _outLen || report.Length < 65 || report[0] != 236)
		{
			reason = "aura_shape";
			return false;
		}
		bool flag;
		switch (report[1])
		{
		case 64:
			flag = DirectOk(report);
			break;
		case 53:
			flag = _layout.Gen == AuraUsbGen.B && EffectOk(report);
			break;
		case 54:
			flag = _layout.Gen == AuraUsbGen.B && EffectColourOk(report);
			break;
		case 59:
			flag = _layout.Gen == AuraUsbGen.A && EffectArgbOk(report);
			break;
		case 56:
		{
			AsusAuraUsbDarkProfile? darkProfile = _layout.DarkProfile;
			flag = darkProfile != null && darkProfile.Allows(_layout, _outLen) && report[2] <= 1 && report[3] == 1 && AsusAuraUsbPackets.ZeroFrom(report, 4);
			break;
		}
		case 63:
			flag = _layout.Gen == AuraUsbGen.B && report[2] == 85 && AsusAuraUsbPackets.ZeroFrom(report, 3);
			break;
		default:
			flag = false;
			break;
		}
		if (!flag)
		{
			reason = "aura_cmd_" + report[1].ToString("x2");
			return false;
		}
		if (report[1] == 64)
		{
			rate = HidRateClass.Stream;
		}
		return true;
	}

	public override bool IsSaveShaped(HidReportKind kind, ReadOnlySpan<byte> report)
	{
		return SaveShape(report);
	}

	internal static bool SaveShape(ReadOnlySpan<byte> r)
	{
		if (r.Length < 2 || r[0] != 236)
		{
			return false;
		}
		if (r[1] == 63)
		{
			return true;
		}
		bool flag = r.Length > 4;
		if (flag)
		{
			byte b = r[1];
			bool flag2 = (uint)(b - 53) <= 1u;
			flag = flag2;
		}
		if (flag)
		{
			return r[4] != 0;
		}
		return false;
	}

	private bool DirectOk(ReadOnlySpan<byte> r)
	{
		int dirCh = r[2] & 0x7F;
		int num = r[3];
		int num2 = r[4];
		int num3 = _layout.DirectChannelLength(dirCh);
		if (num3 < 0 || num2 < 1 || num2 > 20 || num + num2 > num3)
		{
			return false;
		}
		return AsusAuraUsbPackets.ZeroFrom(r, 5 + 3 * num2);
	}

	private bool EffectOk(ReadOnlySpan<byte> r)
	{
		if (r[2] < _layout.EntryChannelCount && r[3] == 0 && r[4] <= 1 && (r[4] == 0 || r[2] == 0) && AsusAuraUsbPackets.IsPhase1Mode(r[5]))
		{
			return AsusAuraUsbPackets.ZeroFrom(r, 6);
		}
		return false;
	}

	private bool EffectColourOk(ReadOnlySpan<byte> r)
	{
		int num = (r[2] << 8) | r[3];
		int num2 = Math.Min(_layout.SlotCount, 16);
		if (num == 0 || num2 == 0 || num >> num2 != 0 || r[4] > 1)
		{
			return false;
		}
		for (int i = 0; i < 16; i++)
		{
			if ((num & (1 << i)) == 0)
			{
				int num3 = 5 + 3 * i;
				if (r[num3] != 0 || r[num3 + 1] != 0 || r[num3 + 2] != 0)
				{
					return false;
				}
			}
		}
		return AsusAuraUsbPackets.ZeroFrom(r, 53);
	}

	private bool EffectArgbOk(ReadOnlySpan<byte> r)
	{
		if (r[2] < _layout.ArgbHeaders && r[3] == 0 && AsusAuraUsbPackets.IsPhase1Mode(r[4]))
		{
			return AsusAuraUsbPackets.ZeroFrom(r, 8);
		}
		return false;
	}
}
