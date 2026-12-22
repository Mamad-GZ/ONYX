using System;
using System.Linq;
using ONYX.Rgb;

namespace ONYX.NetworkHelper.Lighting.Drivers;

internal static class LianLiWiredProtocol
{
	internal const ushort Vid = 3314;

	internal const ushort Page = 65394;

	internal const ushort Usage = 161;

	internal const int ReportLength = 353;

	internal const int Channels = 4;

	internal const int DelayMs = 5;

	internal static bool KnownPid(ushort pid)
	{
		if (pid == 41216 || (uint)(pid - 41219) <= 2u)
		{
			return true;
		}
		return false;
	}

	internal static bool IsSl(ushort pid)
	{
		return pid == 41216;
	}

	internal static bool Collection(in HidCandidate c)
	{
		if (c.Vid == 3314 && KnownPid(c.Pid) && c.Interface == 1 && c.UsagePage == 65394 && c.Usage == 161)
		{
			return c.OutputLen == 353;
		}
		return false;
	}

	internal static bool Product(ushort pid, string text, out string version)
	{
		version = "";
		text = text.TrimEnd(' ');
		if (pid == 41216)
		{
			if (text != "LianLi-UNI FAN-SL-v1.8")
			{
				return false;
			}
			version = "v1.8";
			return true;
		}
		string[] source;
		bool flag;
		if (pid == 41220)
		{
			source = new string[2] { "LianLi-UNI FAN-AL V2-", "LianLi-UNI FAN-ALV2-" };
		}
		else
		{
			flag = ((pid == 41219 || pid == 41221) ? true : false);
			source = ((!flag) ? Array.Empty<string>() : new string[2] { "LianLi-UNI FAN-SL V2-", "LianLi-UNI FAN-SLV2-" });
		}
		string text2 = source.FirstOrDefault((string p) => text.StartsWith(p, StringComparison.Ordinal));
		if (text2 == null)
		{
			return false;
		}
		string text3 = text;
		int length = text2.Length;
		string text4 = text3.Substring(length, text3.Length - length);
		length = text4.Length;
		flag = ((length < 4 || length > 7) ? true : false);
		if (flag || text4[0] != 'v')
		{
			return false;
		}
		int num = text4.IndexOf('.');
		flag = ((num < 2 || num > 3) ? true : false);
		bool flag2 = flag;
		if (!flag2)
		{
			length = text4.Length - num;
			bool flag3 = ((length < 2 || length > 3) ? true : false);
			flag2 = flag3;
		}
		if (flag2)
		{
			return false;
		}
		for (int num2 = 1; num2 < text4.Length; num2++)
		{
			if (num2 != num)
			{
				char c = text4[num2];
				if (c < '0' || c > '9')
				{
					return false;
				}
			}
		}
		version = text4;
		return true;
	}

	internal static byte[] Start(int channel, int fans, bool sl)
	{
		bool flag = ((channel < 0 || channel >= 4) ? true : false);
		if (flag || fans < 1 || fans > (sl ? 4 : 6))
		{
			throw new ArgumentOutOfRangeException();
		}
		byte[] array = new byte[353];
		array[0] = 224;
		array[1] = 16;
		array[2] = (byte)(sl ? 50 : 96);
		array[3] = (byte)((channel << 4) | fans);
		return array;
	}

	internal static byte[] IndependentSl()
	{
		byte[] array = new byte[353];
		array[0] = 224;
		array[1] = 16;
		array[2] = 52;
		return array;
	}

	internal static byte[] Colours(int channel, ReadOnlySpan<Rgb8> colours, bool sl)
	{
		bool flag = ((channel < 0 || channel >= 4) ? true : false);
		if (flag || colours.Length < 1 || colours.Length > (sl ? 4 : 96))
		{
			throw new ArgumentOutOfRangeException();
		}
		byte[] array = new byte[353];
		array[0] = 224;
		array[1] = (byte)(48 + channel);
		int num = (sl ? (colours.Length * 16) : colours.Length);
		for (int i = 0; i < num; i++)
		{
			Rgb8 rgb = colours[sl ? (i / 16) : i];
			if (!sl)
			{
				int num2 = rgb.R + rgb.G + rgb.B;
				if (num2 > 460)
				{
					rgb = new Rgb8((byte)(rgb.R * 460 / num2), (byte)(rgb.G * 460 / num2), (byte)(rgb.B * 460 / num2));
				}
			}
			array[2 + i * 3] = rgb.R;
			array[3 + i * 3] = rgb.B;
			array[4 + i * 3] = rgb.G;
		}
		return array;
	}

	internal static byte[] Mode(int channel, HwMode mode, int speed, int brightness)
	{
		bool flag = ((channel < 0 || channel >= 4) ? true : false);
		bool flag2 = flag;
		if (!flag2)
		{
			bool flag3 = (((uint)mode <= 2u || mode == HwMode.Rainbow) ? true : false);
			flag2 = !flag3;
		}
		if (flag2)
		{
			throw new ArgumentOutOfRangeException();
		}
		byte[] array = new byte[5] { 2, 1, 0, 255, 254 };
		byte[] array2 = new byte[5] { 8, 3, 2, 1, 0 };
		byte[] array3 = new byte[353];
		array3[0] = 224;
		array3[1] = (byte)(16 + channel);
		array3[2] = mode switch
		{
			HwMode.Rainbow => (byte)5, 
			HwMode.Breath => (byte)2, 
			_ => (byte)1, 
		};
		array3[3] = array[(Math.Clamp(speed, 0, 100) + 12) / 25];
		array3[4] = 0;
		array3[5] = array2[(mode != HwMode.Off) ? ((Math.Clamp(brightness, 0, 100) + 12) / 25) : 0];
		return array3;
	}

	internal static bool ZeroAfter(ReadOnlySpan<byte> p, int at)
	{
		for (int i = at; i < p.Length; i++)
		{
			if (p[i] != 0)
			{
				return false;
			}
		}
		return true;
	}
}
