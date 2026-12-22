using System;
using System.Collections.Generic;
using ONYX.Rgb;

namespace ONYX.NetworkHelper.Lighting.Drivers;

public static class AsusAuraUsbPackets
{
	public const byte ReportId = 236;

	public const byte CmdFirmware = 130;

	public const byte CmdConfig = 176;

	public const byte CmdEffect = 53;

	public const byte CmdEffectColour = 54;

	public const byte CmdEffectArgb = 59;

	public const byte CmdDirect = 64;

	public const byte CmdCommit = 63;

	public const byte CmdHeaderGen = 82;

	public const byte CmdEnable = 56;

	public const byte ReplyFirmware = 2;

	public const byte ReplyConfig = 48;

	public const byte ModeOff = 0;

	public const byte ModeStatic = 1;

	public const byte ModeBreath = 2;

	public const byte ModeCycle = 4;

	public const byte ModeRainbow = 5;

	public const byte ModeDirect = byte.MaxValue;

	public const byte ApplyFlag = 128;

	public const int LedsPerPacket = 20;

	public const int MaxSlots = 16;

	public const bool HeaderGenCommandEnabled = false;

	public static byte[] Request(byte cmd, int len)
	{
		byte[] array = new byte[len];
		array[0] = 236;
		array[1] = cmd;
		return array;
	}

	internal static byte[] Enable(byte selector)
	{
		if (selector > 1)
		{
			throw new ArgumentOutOfRangeException("selector");
		}
		byte[] array = Request(56, 65);
		array[2] = selector;
		array[3] = 1;
		return array;
	}

	public static byte[] Effect(int effCh, byte mode, bool shutdown, int len)
	{
		byte[] array = Request(53, len);
		array[2] = (byte)effCh;
		array[4] = (shutdown ? ((byte)1) : ((byte)0));
		array[5] = mode;
		return array;
	}

	public static bool TryEffectColour(int firstSlot, ReadOnlySpan<Rgb8> colours, bool shutdown, int len, out byte[] packet)
	{
		packet = Array.Empty<byte>();
		int length = colours.Length;
		if (length < 1 || firstSlot < 0 || firstSlot + length > 16)
		{
			return false;
		}
		int num = (1 << length) - 1 << firstSlot;
		byte[] array = Request(54, len);
		array[2] = (byte)(num >> 8);
		array[3] = (byte)(num & 0xFF);
		array[4] = (shutdown ? ((byte)1) : ((byte)0));
		for (int i = 0; i < length; i++)
		{
			int num2 = 5 + 3 * (firstSlot + i);
			array[num2] = colours[i].R;
			array[num2 + 1] = colours[i].G;
			array[num2 + 2] = colours[i].B;
		}
		packet = array;
		return true;
	}

	public static byte[] EffectArgb(int ch, byte mode, Rgb8 colour, int len)
	{
		byte[] array = Request(59, len);
		array[2] = (byte)ch;
		array[4] = mode;
		array[5] = colour.R;
		array[6] = colour.G;
		array[7] = colour.B;
		return array;
	}

	public static List<byte[]> DirectChunks(int dirCh, ReadOnlySpan<Rgb8> leds, int len)
	{
		List<byte[]> list = new List<byte[]>((leds.Length + 20 - 1) / 20);
		for (int i = 0; i < leds.Length; i += 20)
		{
			int num = Math.Min(20, leds.Length - i);
			bool flag = i + num >= leds.Length;
			byte[] array = Request(64, len);
			array[2] = (byte)((flag ? 128 : 0) | dirCh);
			array[3] = (byte)i;
			array[4] = (byte)num;
			for (int j = 0; j < num; j++)
			{
				Rgb8 rgb = leds[i + j];
				array[5 + 3 * j] = rgb.R;
				array[6 + 3 * j] = rgb.G;
				array[7 + 3 * j] = rgb.B;
			}
			list.Add(array);
		}
		return list;
	}

	public static Rgb8 Scale(Rgb8 c, int brightPct)
	{
		int num = Math.Clamp(brightPct, 0, 100);
		return new Rgb8((byte)((c.R * num + 50) / 100), (byte)((c.G * num + 50) / 100), (byte)((c.B * num + 50) / 100));
	}

	public static byte ModeByte(HwMode m)
	{
		return m switch
		{
			HwMode.Static => (byte)1, 
			HwMode.Breath => (byte)2, 
			HwMode.Cycle => (byte)4, 
			HwMode.Rainbow => (byte)5, 
			_ => (byte)0, 
		};
	}

	public static bool IsPhase1Mode(byte m)
	{
		if ((uint)m <= 2u || (uint)(m - 4) <= 1u || m == byte.MaxValue)
		{
			return true;
		}
		return false;
	}

	internal static bool ZeroFrom(ReadOnlySpan<byte> r, int from)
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
}
