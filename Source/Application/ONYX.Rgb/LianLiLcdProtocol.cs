using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.Rgb;

public static class LianLiLcdProtocol
{
	public const ushort Vid = 1046;

	public const int Side = 480;

	public const int MaxFps = 24;

	public const int MinFrameMs = 42;

	public const int MaxFrameMs = 10000;

	public const int ALen = 64;

	public const int AHead = 6;

	public const int BLen = 1024;

	public const int BHead = 11;

	public const int BPayload = 1013;

	public const byte IdA = 1;

	public const byte IdB = 2;

	public const byte CmdHandshake = 129;

	public const byte CmdFirmware = 134;

	public const byte CmdControl = 12;

	public const byte CmdJpeg = 14;

	public const byte CmdAvailable = 23;

	public const byte ModeApp = 1;

	public const int MaxJpegBytes = 153600;

	public const int MaxPackFrames = 300;

	public const int MaxPackBytes = 25165824;

	private static readonly byte[] PackMagic = new byte[4] { 80, 71, 70, 49 };

	public static byte[] A(byte cmd)
	{
		byte[] array = new byte[64];
		array[0] = 1;
		array[1] = cmd;
		return array;
	}

	public static byte[] B(byte cmd, int total, int index, ReadOnlySpan<byte> payload)
	{
		byte[] array = new byte[1024];
		int num = Math.Min(payload.Length, 1013);
		array[0] = 2;
		array[1] = cmd;
		array[2] = (byte)(total >> 24);
		array[3] = (byte)(total >> 16);
		array[4] = (byte)(total >> 8);
		array[5] = (byte)total;
		array[6] = (byte)(index >> 16);
		array[7] = (byte)(index >> 8);
		array[8] = (byte)index;
		array[9] = (byte)(num >> 8);
		array[10] = (byte)num;
		payload.Slice(0, num).CopyTo(array.AsSpan(11));
		return array;
	}

	public static byte[] Handshake()
	{
		return A(129);
	}

	public static byte[] Firmware()
	{
		return A(134);
	}

	public static byte[] Control(int bright)
	{
		return B(12, 8, 0, new byte[8]
		{
			1,
			(byte)Math.Clamp(bright, 0, 100),
			0,
			0,
			0,
			0,
			0,
			24
		});
	}

	public static byte[] Available()
	{
		return B(23, 0, 0, default(ReadOnlySpan<byte>));
	}

	public static List<byte[]> Frame(byte[] jpeg)
	{
		List<byte[]> list = new List<byte[]>((jpeg.Length + 1013 - 1) / 1013);
		int num = 0;
		int num2 = 0;
		while (num < jpeg.Length)
		{
			list.Add(B(14, jpeg.Length, num2, jpeg.AsSpan(num, Math.Min(1013, jpeg.Length - num))));
			num += 1013;
			num2++;
		}
		return list;
	}

	private static int Be32(byte[] r, int at)
	{
		return (r[at] << 24) | (r[at + 1] << 16) | (r[at + 2] << 8) | r[at + 3];
	}

	private static bool Zero(byte[] r, int from, int to)
	{
		for (int i = from; i < to; i++)
		{
			if (r[i] != 0)
			{
				return false;
			}
		}
		return true;
	}

	public static bool Allowed(byte[]? r)
	{
		if (r == null)
		{
			return false;
		}
		if (r.Length == 64 && r[0] == 1)
		{
			byte b = r[1];
			if (b == 129 || b == 134)
			{
				return Zero(r, 2, 64);
			}
			return false;
		}
		if (r.Length != 1024 || r[0] != 2)
		{
			return false;
		}
		int num = Be32(r, 2);
		int num2 = (r[6] << 16) | (r[7] << 8) | r[8];
		int num3 = (r[9] << 8) | r[10];
		switch (r[1])
		{
		case 12:
			if (num == 8 && num2 == 0 && num3 == 8 && r[11] == 1 && r[12] <= 100 && r[13] == 0 && Zero(r, 14, 18))
			{
				byte b2 = r[18];
				if (b2 >= 1 && b2 <= 24)
				{
					return Zero(r, 19, 1024);
				}
			}
			return false;
		case 23:
			if (num == 0 && num2 == 0 && num3 == 0)
			{
				return Zero(r, 11, 1024);
			}
			return false;
		case 14:
			if (num > 0 && num <= 153600 && num3 > 0 && num3 <= 1013 && (long)num2 * 1013L + num3 <= num && (num3 == 1013 || (long)num2 * 1013L + num3 == num))
			{
				return Zero(r, 11 + num3, 1024);
			}
			return false;
		default:
			return false;
		}
	}

	public static string? Text(byte[]? r, byte cmd)
	{
		if (r == null || r.Length <= 6 || r[0] != 1 || r[1] != cmd)
		{
			return null;
		}
		int count = Math.Min(r[5], r.Length - 6);
		return Encoding.ASCII.GetString(r, 6, count).TrimEnd('\0').Trim();
	}

	public static LianLiHandshake? ParseHandshake(byte[]? r)
	{
		if (r == null || r.Length < 10 || r[0] != 1 || r[1] != 129 || r[5] < 4 || r.Length < 6 + r[5])
		{
			return null;
		}
		byte num = r[5];
		bool tempValid = num >= 5 && r[10] != 0;
		float coolantC = ((num >= 7) ? ((float)(int)r[11] + (float)(r[12] % 10) / 10f) : 0f);
		return new LianLiHandshake((r[6] << 8) | r[7], (r[8] << 8) | r[9], tempValid, coolantC);
	}

	public static bool? ParseAvailable(byte[]? r)
	{
		if (r == null || r.Length <= 11 || r[1] != 23)
		{
			return null;
		}
		return ((r[9] << 8) | r[10]) == 1 && r[11] == 0;
	}

	public static bool ValidateJpeg(byte[]? f, out string reason)
	{
		reason = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		if (f == null || f.Length < 32 || f.Length > 153600)
		{
			reason = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ml();
			return false;
		}
		if (f[^2] != byte.MaxValue || f[^1] != 217 || !RyujinLcdProtocol.JpegDims(f, out var w, out var h))
		{
			reason = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mL();
			return false;
		}
		if (w != 480 || h != 480)
		{
			reason = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mw();
			return false;
		}
		return true;
	}

	public static bool ParsePack(byte[]? p, out List<byte[]> frames, out List<int> delays, out string reason)
	{
		frames = new List<byte[]>();
		delays = new List<int>();
		reason = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		if (p == null || p.Length < 44 || p.Length > 25165824)
		{
			reason = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ml();
			return false;
		}
		if (!p.AsSpan(0, 4).SequenceEqual(PackMagic))
		{
			reason = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mL();
			return false;
		}
		int num = p[4] | (p[5] << 8);
		if (num < 1 || num > 300)
		{
			reason = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mx();
			return false;
		}
		int num2 = 6;
		for (int i = 0; i < num; i++)
		{
			if (num2 + 6 > p.Length)
			{
				reason = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mL();
				return false;
			}
			int value = p[num2] | (p[num2 + 1] << 8);
			int num3 = p[num2 + 2] | (p[num2 + 3] << 8) | (p[num2 + 4] << 16) | (p[num2 + 5] << 24);
			num2 += 6;
			if (num3 <= 0 || num3 > 153600 || num2 + num3 > p.Length)
			{
				reason = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mL();
				return false;
			}
			byte[] array = p.AsSpan(num2, num3).ToArray();
			if (!ValidateJpeg(array, out reason))
			{
				return false;
			}
			frames.Add(array);
			delays.Add(Math.Clamp(value, 42, 10000));
			num2 += num3;
		}
		if (num2 != p.Length)
		{
			reason = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mL();
			return false;
		}
		return true;
	}

	public static byte[] Pack(IReadOnlyList<byte[]> frames, IReadOnlyList<int> delays)
	{
		using MemoryStream memoryStream = new MemoryStream();
		memoryStream.Write(PackMagic);
		memoryStream.WriteByte((byte)frames.Count);
		memoryStream.WriteByte((byte)(frames.Count >> 8));
		for (int i = 0; i < frames.Count; i++)
		{
			int num = Math.Clamp(delays[i], 0, 65535);
			int num2 = frames[i].Length;
			memoryStream.Write(new byte[6]
			{
				(byte)num,
				(byte)(num >> 8),
				(byte)num2,
				(byte)(num2 >> 8),
				(byte)(num2 >> 16),
				(byte)(num2 >> 24)
			});
			memoryStream.Write(frames[i]);
		}
		return memoryStream.ToArray();
	}
}
