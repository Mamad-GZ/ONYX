using System;
using System.Collections.Generic;
using System.Linq;

namespace ONYX.NetworkHelper.Lighting.Drivers;

public static class LianLiProtocol
{
	public const int FrameLen = 64;

	public const int EnvLen = 240;

	public const int ChunkLen = 60;

	public const int RecordLen = 42;

	public const int HeaderLen = 4;

	public const int PageLen = 512;

	public const int MaxPages = 26;

	public const byte SendRf = 16;

	public const byte GetMac = 17;

	public const byte Select = 18;

	public const byte ClockSync = 20;

	public const byte SetRgb = 32;

	public const byte Broadcast = byte.MaxValue;

	public const byte Marker = 28;

	public const int RgbChunk = 220;

	public const int RgbDataOffset = 20;

	public const int MaxCompressed = 12288;

	public static byte[] ConnectRequest(byte channel)
	{
		byte[] array = new byte[64];
		array[0] = 17;
		array[1] = channel;
		return array;
	}

	public static IEnumerable<(byte Ch, int Attempts)> ChannelScan()
	{
		yield return (Ch: 8, Attempts: 3);
		for (byte c = 2; c <= 38; c += 2)
		{
			if (c != 8)
			{
				yield return (Ch: c, Attempts: 1);
			}
		}
		for (byte c = 1; c <= 39; c += 2)
		{
			yield return (Ch: c, Attempts: 1);
		}
	}

	public static bool ParseConnect(byte[] r, int n, out byte[] master, out int firmware)
	{
		master = Array.Empty<byte>();
		firmware = 0;
		if (n < 13 || r[0] != 17)
		{
			return false;
		}
		byte[] array = r.AsSpan(1, 6).ToArray();
		if (array.All((byte b) => b == 0))
		{
			return false;
		}
		if ((uint)((r[7] << 24) | (r[8] << 16) | (r[9] << 8) | r[10]) <= 1u)
		{
			return false;
		}
		master = array;
		firmware = (r[11] << 8) | r[12];
		return true;
	}

	public static byte[] DiscoveryRequest(int pages)
	{
		byte[] array = new byte[64];
		array[0] = 16;
		array[1] = (byte)Math.Clamp(pages, 1, 26);
		return array;
	}

	public static byte[] VideoStart()
	{
		return ConnectRequest(1);
	}

	public static byte[] VideoPreparation(int index, byte channel)
	{
		bool flag = ((index < 0 || index > 254) ? true : false);
		bool flag2 = flag;
		if (!flag2)
		{
			bool flag3 = ((channel < 1 || channel > 39) ? true : false);
			flag2 = flag3;
		}
		if (flag2)
		{
			throw new ArgumentOutOfRangeException();
		}
		byte[] array = new byte[64];
		array[0] = 16;
		array[1] = (byte)index;
		array[2] = channel;
		array[3] = byte.MaxValue;
		return array;
	}

	public static int PagesFor(int devices)
	{
		return Math.Max(1, (devices + 9) / 10);
	}

	public static List<LianLiGroup> ParseDiscovery(byte[] reply, int n, int pages)
	{
		List<LianLiGroup> list = new List<LianLiGroup>();
		if (n < 4 || reply[0] != 16)
		{
			return list;
		}
		int num = Math.Min(reply[1], Math.Max(1, pages) * 10);
		for (int i = 0; i < num; i++)
		{
			int num2 = 4 + i * 42;
			if (num2 + 42 > n)
			{
				break;
			}
			if (reply[num2 + 41] == 28 && reply[num2 + 18] != byte.MaxValue)
			{
				LianLiGroup lianLiGroup = new LianLiGroup();
				Array.Copy(reply, num2, lianLiGroup.Mac, 0, 6);
				if (!lianLiGroup.Mac.All((byte b) => b == 0))
				{
					Array.Copy(reply, num2 + 6, lianLiGroup.Master, 0, 6);
					lianLiGroup.Channel = reply[num2 + 12];
					lianLiGroup.RxType = reply[num2 + 13];
					lianLiGroup.Type = reply[num2 + 18];
					lianLiGroup.FanCountRaw = reply[num2 + 19];
					Array.Copy(reply, num2 + 20, lianLiGroup.EffectIndex, 0, 4);
					Array.Copy(reply, num2 + 24, lianLiGroup.FanTypes, 0, 4);
					list.Add(lianLiGroup);
				}
			}
		}
		return list;
	}

	public static int LedsPerFan(byte t)
	{
		if (t >= 20 && t <= 26)
		{
			return 40;
		}
		if (t >= 27 && t <= 35)
		{
			return 26;
		}
		if (t >= 36 && t <= 39)
		{
			return 44;
		}
		if (t >= 40 && t <= 42)
		{
			return 24;
		}
		if (t >= 43 && t <= 50)
		{
			return 44;
		}
		if (t >= 51 && t <= 58)
		{
			return 26;
		}
		if (t >= 59 && t <= 62)
		{
			return 52;
		}
		switch (t)
		{
		case 63:
			return 9;
		case 126:
		case 127:
			return 24;
		default:
			return 0;
		}
	}

	public static int GroupLeds(LianLiGroup d)
	{
		int num;
		switch (d.Type)
		{
		case 0:
			num = d.FanCount * LedsPerFan(d.FanTypes[0]);
			break;
		case 10:
		case 11:
			num = 24 + 24 * d.FanCount;
			break;
		case 1:
			num = 116;
			break;
		case 2:
			num = 132;
			break;
		case 3:
			num = 174;
			break;
		case 4:
			num = 88;
			break;
		case 65:
			num = 96;
			break;
		case 66:
		case 88:
			num = 88;
			break;
		default:
			num = 0;
			break;
		}
		int num2 = num;
		if (num2 <= 255)
		{
			return num2;
		}
		return 0;
	}

	public static int LedsPerFanOf(LianLiGroup d)
	{
		if (d.Type != 0)
		{
			return 0;
		}
		return LedsPerFan(d.FanTypes[0]);
	}

	public static byte[] Envelope(byte sub, byte[] target, byte[] master)
	{
		byte[] array = new byte[240];
		array[0] = 18;
		array[1] = sub;
		Array.Copy(target, 0, array, 2, 6);
		Array.Copy(master, 0, array, 8, 6);
		return array;
	}

	public static byte[][] RfFrames(byte[] env, byte channel, byte rxType)
	{
		byte[][] array = new byte[4][];
		for (int i = 0; i < 4; i++)
		{
			byte[] array2 = new byte[64];
			array2[0] = 16;
			array2[1] = (byte)i;
			array2[2] = channel;
			array2[3] = rxType;
			Array.Copy(env, i * 60, array2, 4, 60);
			array[i] = array2;
		}
		return array;
	}

	public static byte[] Heartbeat(byte[] master, bool first, DateTime now)
	{
		byte[] array = new byte[220];
		array[32] = (byte)(now.Year >> 8);
		array[33] = (byte)now.Year;
		array[34] = (byte)now.Month;
		array[35] = (byte)now.Day;
		array[36] = (byte)now.Hour;
		array[37] = (byte)now.Minute;
		array[38] = (byte)now.Second;
		byte[] array2 = Envelope(20, new byte[6], master);
		if (first)
		{
			for (int i = 14; i < 64; i++)
			{
				array2[i] = 20;
			}
			Array.Copy(array, 50, array2, 64, 170);
		}
		else
		{
			Array.Copy(array, 0, array2, 14, 220);
		}
		return array2;
	}

	public static byte[] Fnv(byte[] data)
	{
		uint num = 2166136261u;
		foreach (byte b in data)
		{
			num ^= b;
			num *= 16777619;
		}
		if (num == 0)
		{
			num = 1u;
		}
		return new byte[4]
		{
			(byte)(num >> 24),
			(byte)(num >> 16),
			(byte)(num >> 8),
			(byte)num
		};
	}

	public static List<byte[]> SetRgbEnvelopes(byte[] target, byte[] master, int ledCount, byte[] raw, int frames, int intervalMs, byte[]? compressed = null)
	{
		if (ledCount < 1 || ledCount > 255)
		{
			throw new ArgumentException("led count " + ledCount);
		}
		if (frames < 1 || frames > 4096 || raw.Length != ledCount * 3 * frames)
		{
			throw new ArgumentException("raw length");
		}
		if (compressed == null)
		{
			compressed = Tinyuz.Compress(raw);
		}
		if (compressed.Length > 12288)
		{
			throw new ArgumentException("compressed " + compressed.Length);
		}
		if (frames > 1 && (intervalMs < 1 || intervalMs > 40959))
		{
			throw new ArgumentException("interval");
		}
		int num = ((frames == 1) ? 500000 : (intervalMs * 160));
		int num2 = num / 100;
		byte b = (byte)(num % 100);
		byte[] array = new byte[compressed.Length + 11];
		Array.Copy(compressed, array, compressed.Length);
		int num3 = compressed.Length;
		array[num3] = (byte)(num2 >> 8);
		array[num3 + 1] = (byte)num2;
		array[num3 + 2] = b;
		array[num3 + 3] = (byte)(frames >> 8);
		array[num3 + 4] = (byte)frames;
		array[num3 + 5] = (byte)ledCount;
		byte[] sourceArray = Fnv(array);
		int num4 = (compressed.Length + 220 - 1) / 220;
		byte b2 = (byte)Math.Min(255, num4 + 1);
		List<byte[]> list = new List<byte[]>();
		byte[] array2 = Envelope(32, target, master);
		Array.Copy(sourceArray, 0, array2, 14, 4);
		array2[18] = 0;
		array2[19] = b2;
		int num5 = compressed.Length;
		array2[20] = (byte)(num5 >> 24);
		array2[21] = (byte)(num5 >> 16);
		array2[22] = (byte)(num5 >> 8);
		array2[23] = (byte)num5;
		array2[25] = (byte)(frames >> 8);
		array2[26] = (byte)frames;
		array2[27] = (byte)ledCount;
		array2[32] = (byte)(num2 >> 8);
		array2[33] = (byte)num2;
		array2[34] = b;
		list.Add(array2);
		for (int i = 0; i < num4; i++)
		{
			byte[] array3 = Envelope(32, target, master);
			Array.Copy(sourceArray, 0, array3, 14, 4);
			array3[18] = (byte)(i + 1);
			array3[19] = b2;
			int length = Math.Min(220, num5 - i * 220);
			Array.Copy(compressed, i * 220, array3, 20, length);
			list.Add(array3);
		}
		return list;
	}

	public static byte[] ReverseFans(byte[] raw, int ledsPerFan, int fanCount)
	{
		int num = ledsPerFan * 3;
		if (num == 0 || fanCount <= 1)
		{
			return raw;
		}
		List<byte> list = new List<byte>(raw.Length);
		for (int num2 = fanCount - 1; num2 >= 0; num2--)
		{
			int num3 = num2 * num;
			int num4 = Math.Min(num3 + num, raw.Length);
			for (int i = num3; i < num4; i++)
			{
				list.Add(raw[i]);
			}
		}
		for (int j = Math.Min(fanCount * num, raw.Length); j < raw.Length; j++)
		{
			list.Add(raw[j]);
		}
		return list.ToArray();
	}
}
