using System;
using System.Collections.Generic;
using ONYX.Rgb;

namespace ONYX.NetworkHelper.Lighting.Drivers;

internal static class MsiEz120Packets
{
	public const ushort Vid = 3504;

	public const ushort Pid = 7966;

	public const ushort UsagePage = 65394;

	public const ushort Usage = 161;

	public const int Interface = 1;

	public const int FeatureLen = 32;

	public const int MaxInputLen = 65;

	public const byte ReportId = 9;

	public const byte StatusOk = 241;

	public const byte OpSave = 8;

	public const byte Full = 10;

	public const byte ModeStatic = 1;

	public const byte ModeCycle = 3;

	public const byte ModeRainbow = 4;

	public const byte ModeFlow = 6;

	public const byte ModeMeteor = 11;

	public static readonly byte[] Speeds = new byte[5] { 0, 1, 2, 4, 6 };

	public const int MaskAll = 511;

	public const int MaskCore = 73;

	public const int MaskLines = 438;

	public const int Fans = 3;

	public const int Parts = 3;

	private static readonly byte[] ColourTail = new byte[10] { 0, 255, 0, 0, 0, 255, 255, 255, 255, 15 };

	public static readonly Rgb8 EffectColour = new Rgb8(byte.MaxValue, 0, 0);

	public static readonly Rgb8 LavaRed = new Rgb8(byte.MaxValue, 40, 0);

	public static readonly Rgb8 LavaYellow = new Rgb8(byte.MaxValue, 192, 0);

	public static byte Tail7(byte mode)
	{
		if (mode != 6)
		{
			return 2;
		}
		return 4;
	}

	public static byte[] Begin()
	{
		return Pad(9, 1, 0, 97);
	}

	public static byte[] SelectFF()
	{
		return Pad(9, 3, 255);
	}

	public static byte[] FFRow(byte speed, byte bright, byte tail7 = 2)
	{
		return Pad(9, 1, 255, 1, speed, 1, bright, tail7);
	}

	public static byte[] FFRowStatic()
	{
		return FFRow(0, 10, 2);
	}

	public static byte[] Channels(int mask = 511)
	{
		mask &= 0x1FF;
		byte[] array = new byte[32];
		array[0] = 9;
		array[1] = 9;
		for (int i = 0; i < 4; i++)
		{
			array[3 + i * 3] = (byte)(mask >> 8);
			array[4 + i * 3] = (byte)mask;
		}
		return array;
	}

	public static byte[] Colour(Rgb8 c)
	{
		return Pad(9, 3, 254, c.R, c.G, c.B, 0, 255, 0, 0, 0, 255, 255, 255, 255, 15);
	}

	public static byte[] Apply(byte mode, byte speed, byte bright)
	{
		return Pad(9, 1, 254, mode, speed, 1, bright, Tail7(mode), 15);
	}

	public static byte[] Colour4(Rgb8 a, Rgb8 b, Rgb8 c, Rgb8 d)
	{
		return Pad(9, 3, 254, a.R, a.G, a.B, b.R, b.G, b.B, c.R, c.G, c.B, d.R, d.G, d.B, 15);
	}

	public static byte[] ApplyStatic()
	{
		return Apply(1, 0, 10);
	}

	public static byte[] ApplyRainbow()
	{
		return Apply(4, 0, 10);
	}

	public static byte[] End()
	{
		return Pad(9, 1, 0, 99);
	}

	public static byte[][] StaticSequence(Rgb8 c, int mask = 511)
	{
		return new byte[7][]
		{
			Begin(),
			SelectFF(),
			FFRowStatic(),
			Channels(mask),
			Colour(c),
			ApplyStatic(),
			End()
		};
	}

	public static byte[][] RainbowSequence()
	{
		return HwSequence(4, 0, 10);
	}

	public static byte[][] HwSequence(byte mode, byte speed, byte bright, int mask = 511)
	{
		return HwSequence(mode, speed, bright, mask, Colour(EffectColour));
	}

	public static byte[][] HwSequence(byte mode, byte speed, byte bright, int mask, byte[] colourRow)
	{
		return new byte[7][]
		{
			Begin(),
			SelectFF(),
			FFRow(speed, bright, Tail7(mode)),
			Channels(mask),
			colourRow,
			Apply(mode, speed, bright),
			End()
		};
	}

	public static byte SpeedByte(int speed)
	{
		return Speeds[Math.Clamp(speed, 0, 100) * Speeds.Length / 101];
	}

	public static byte BrightByte(int bright)
	{
		return (byte)Math.Clamp((int)Math.Round((double)Math.Clamp(bright, 0, 100) / 10.0, MidpointRounding.AwayFromZero), 1, 10);
	}

	public static bool IsColourRow(ReadOnlySpan<byte> r)
	{
		if (r.Length == 32 && r[0] == 9 && r[1] == 3 && r[2] == 254 && r[15] == 15)
		{
			return TailZero(r, 16);
		}
		return false;
	}

	public static bool IsFixedPacket(ReadOnlySpan<byte> r)
	{
		if (r.Length != 32 || r[0] != 9)
		{
			return false;
		}
		if (r.SequenceEqual(Begin()) || r.SequenceEqual(SelectFF()) || r.SequenceEqual(End()))
		{
			return true;
		}
		if (r[1] == 1 && r[2] == byte.MaxValue)
		{
			bool flag = r[3] == 1 && Array.IndexOf(Speeds, r[4]) >= 0 && r[5] == 1 && r[6] >= 1 && r[6] <= 10;
			if (flag)
			{
				byte b = r[7];
				bool flag2 = ((b == 2 || b == 4) ? true : false);
				flag = flag2;
			}
			if (flag)
			{
				return TailZero(r, 8);
			}
			return false;
		}
		if (r[1] == 1 && r[2] == 254)
		{
			bool flag;
			switch (r[3])
			{
			case 1:
			case 3:
			case 4:
			case 6:
			case 11:
				flag = true;
				break;
			default:
				flag = false;
				break;
			}
			if (flag && Array.IndexOf(Speeds, r[4]) >= 0 && r[5] == 1 && r[6] >= 1 && r[6] <= 10 && r[7] == Tail7(r[3]) && r[8] == 15)
			{
				return TailZero(r, 9);
			}
			return false;
		}
		if (r[1] == 9)
		{
			if (r[3] > 1 || !TailZero(r, 14))
			{
				return false;
			}
			int num = (r[3] << 8) | r[4];
			for (int i = 0; i < 4; i++)
			{
				if (r[2 + i * 3] != 0 || ((r[3 + i * 3] << 8) | r[4 + i * 3]) != num)
				{
					return false;
				}
			}
			return true;
		}
		return false;
	}

	public static (Rgb8 Colour, int Mask) Project(ReadOnlySpan<Rgb8> frame, int allow = 511)
	{
		allow &= 0x1FF;
		Span<Rgb8> span = stackalloc Rgb8[9];
		for (int i = 0; i < 3; i++)
		{
			ReadOnlySpan<Rgb8> s = frame.Slice(i * 8, 8);
			Rgb8 rgb = Avg(s.Slice(0, 4));
			Rgb8 rgb2 = Avg(s.Slice(4, 4));
			span[i * 3] = ((allow == 73) ? Avg(s) : new Rgb8(Math.Min(rgb.R, rgb2.R), Math.Min(rgb.G, rgb2.G), Math.Min(rgb.B, rgb2.B)));
			span[i * 3 + 1] = rgb;
			span[i * 3 + 2] = rgb2;
		}
		int num = -1;
		for (int j = 0; j < span.Length; j++)
		{
			if (((allow >> j) & 1) != 0 && (num < 0 || Peak(span[j]) > Peak(span[num])))
			{
				num = j;
			}
		}
		if (num < 0 || Peak(span[num]) < 8)
		{
			return (Colour: Rgb8.Black, Mask: (allow == 0) ? 511 : allow);
		}
		Rgb8 rgb3 = span[num];
		int num2 = 0;
		for (int k = 0; k < span.Length; k++)
		{
			if (((allow >> k) & 1) != 0 && Dist(span[k], rgb3) < Dist(span[k], Rgb8.Black))
			{
				num2 |= 1 << k;
			}
		}
		return (Colour: rgb3, Mask: num2);
	}

	public static int SegMask(string? seg)
	{
		if (!(seg == "core"))
		{
			if (seg == "lines")
			{
				return 438;
			}
			return 511;
		}
		return 73;
	}

	public static Rgb8[] Palette4(IReadOnlyList<Rgb8> p)
	{
		if (p.Count != 0)
		{
			Rgb8 rgb = p[0];
			Rgb8 rgb2 = p[0];
			foreach (Rgb8 item in p)
			{
				if (Luma(item) < Luma(rgb))
				{
					rgb = item;
				}
				if (Luma(item) > Luma(rgb2))
				{
					rgb2 = item;
				}
			}
			return new Rgb8[4] { rgb, rgb, rgb2, rgb };
		}
		return new Rgb8[4] { EffectColour, EffectColour, EffectColour, EffectColour };
	}

	private static int Luma(Rgb8 c)
	{
		return 299 * c.R + 587 * c.G + 114 * c.B;
	}

	public static Rgb8[] HubPalette(string id, IReadOnlyList<Rgb8> p)
	{
		if (!(id == "lava"))
		{
			return Palette4(p);
		}
		return new Rgb8[4] { LavaRed, LavaRed, LavaYellow, LavaRed };
	}

	private static int Peak(Rgb8 c)
	{
		return Math.Max(c.R, Math.Max(c.G, c.B));
	}

	private static int Dist(Rgb8 a, Rgb8 b)
	{
		int num = a.R - b.R;
		int num2 = a.G - b.G;
		int num3 = a.B - b.B;
		return num * num + num2 * num2 + num3 * num3;
	}

	private static Rgb8 Avg(ReadOnlySpan<Rgb8> s)
	{
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		ReadOnlySpan<Rgb8> readOnlySpan = s;
		for (int i = 0; i < readOnlySpan.Length; i++)
		{
			Rgb8 rgb = readOnlySpan[i];
			num += rgb.R;
			num2 += rgb.G;
			num3 += rgb.B;
		}
		int num4 = Math.Max(1, s.Length);
		return new Rgb8((byte)((num + num4 / 2) / num4), (byte)((num2 + num4 / 2) / num4), (byte)((num3 + num4 / 2) / num4));
	}

	public static byte[] StatusRequest(int inputLen)
	{
		byte[] array = new byte[Math.Clamp(inputLen, 2, 65)];
		array[0] = 9;
		return array;
	}

	public static bool TailZero(ReadOnlySpan<byte> r, int from)
	{
		for (int i = from; i < r.Length; i++)
		{
			if (r[i] != 0)
			{
				return false;
			}
		}
		return true;
	}

	private static byte[] Pad(params byte[] head)
	{
		byte[] array = new byte[32];
		head.CopyTo(array, 0);
		return array;
	}
}
