using System;
using System.Text;

namespace ONYX.NetworkHelper.Lighting.Transports;

internal sealed record S40GProfile(string Name, ushort Colors, int Leds, int Generation)
{
	internal static bool Match(ReadOnlySpan<byte> name, ReadOnlySpan<byte> config, out S40GProfile? profile, out string why)
	{
		profile = null;
		why = "identity_incomplete";
		if (name.Length != 16 || config.Length != 64 || name[15] != 0)
		{
			return false;
		}
		int num = name.IndexOf<byte>(0);
		if (num < 1)
		{
			return false;
		}
		ReadOnlySpan<byte> readOnlySpan = name.Slice(0, num);
		int i;
		for (i = 0; i < readOnlySpan.Length; i++)
		{
			byte b = readOnlySpan[i];
			if (b < 32 || b > 126)
			{
				return false;
			}
		}
		string text = Encoding.ASCII.GetString(name.Slice(0, num));
		switch (text)
		{
		case "LED-0116":
		case "AUMA0-E8K4-0101":
			i = 1;
			break;
		case "AUMA0-E6K5-0104":
		case "AUMA0-E6K5-0105":
		case "AUMA0-E6K5-0106":
			i = 2;
			break;
		default:
			i = 0;
			break;
		}
		int num2 = i;
		if (num2 == 0)
		{
			why = "storage_profile_unknown";
			return false;
		}
		byte b2 = config[2];
		if (b2 < 1 || b2 > ((num2 == 1) ? 5 : 10))
		{
			why = "led_count_invalid";
			return false;
		}
		int num3 = ((num2 == 1) ? 19 : 27);
		int num4 = 0;
		for (int j = 0; j < 8; j++)
		{
			byte b3 = config[3 + j];
			byte b4 = config[num3 + j];
			if (b3 == 0)
			{
				if (b4 != 0)
				{
					why = "empty_channel_inconsistent";
					return false;
				}
				continue;
			}
			bool flag = b3 > b2;
			if (!flag)
			{
				bool flag2;
				switch (b4)
				{
				case 130:
				case 131:
				case 132:
				case 133:
				case 134:
				case 135:
				case 136:
				case 139:
				case 145:
					flag2 = true;
					break;
				default:
					flag2 = false;
					break;
				}
				flag = !flag2;
			}
			if (flag)
			{
				why = "storage_channel_unknown";
				return false;
			}
			num4 += b3;
		}
		if (num4 != b2)
		{
			why = "channel_sum_invalid";
			return false;
		}
		profile = new S40GProfile(text, (ushort)((num2 == 1) ? 32768 : 33024), b2, num2);
		why = "profile_verified";
		return true;
	}
}
