using System;
using ONYX.Rgb;

namespace ONYX.NetworkHelper.Lighting.Drivers;

public static class AsRockPolychromeUsbProtocol
{
	public const ushort Vid = 9934;

	public const ushort Pid = 418;

	public const int ReportLength = 65;

	public const int ReplyTimeoutMs = 350;

	public const int MaxReplies = 8;

	public const byte ReadHeader = 20;

	public const byte SetZone = 16;

	public const byte Save = 18;

	public static byte[] Query(byte selector)
	{
		byte[] array = new byte[65];
		array[1] = 20;
		array[3] = selector;
		return array;
	}

	public static byte[] QueryZone(byte slot)
	{
		byte[] array = new byte[65];
		array[1] = 17;
		array[3] = slot;
		return array;
	}

	public static byte[] Colour(byte slot, byte mode, byte speed, Rgb8 c, bool rgSwap)
	{
		byte[] array = new byte[65];
		array[1] = 16;
		array[3] = slot;
		array[4] = mode;
		array[5] = (rgSwap ? c.R : c.G);
		array[6] = (rgSwap ? c.G : c.R);
		array[7] = c.B;
		array[8] = speed;
		array[9] = byte.MaxValue;
		return array;
	}

	public static bool TryPayload(ReadOnlySpan<byte> r, byte command, byte selector, int dataLength, out int offset)
	{
		offset = -1;
		if (r.Length == 64 && r[0] == 0 && r[1] == command && r[2] == 0 && r[3] == selector)
		{
			offset = 4;
		}
		else if (r.Length == 65 && r[0] == 0 && r[1] == 0 && r[2] == command && r[3] == 0 && r[4] == selector)
		{
			offset = 5;
		}
		if (offset >= 0)
		{
			return offset + dataLength <= r.Length;
		}
		return false;
	}

	public static bool ZeroAfter(ReadOnlySpan<byte> r, int offset)
	{
		for (int i = offset; i < r.Length; i++)
		{
			if (r[i] != 0)
			{
				return false;
			}
		}
		return true;
	}

	public static byte Mode(HwMode mode)
	{
		return mode switch
		{
			HwMode.Static => (byte)1, 
			HwMode.Breath => (byte)2, 
			HwMode.Cycle => (byte)4, 
			HwMode.Rainbow => (byte)14, 
			_ => (byte)0, 
		};
	}

	public static byte Speed(int speed)
	{
		return (byte)(255 - Math.Clamp(speed, 0, 100) * 255 / 100);
	}
}
