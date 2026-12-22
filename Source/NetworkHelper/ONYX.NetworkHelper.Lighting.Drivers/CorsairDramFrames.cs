using System;
using System.Collections.Generic;
using ONYX.Rgb;

namespace ONYX.NetworkHelper.Lighting.Drivers;

public static class CorsairDramFrames
{
	public const byte RegFirstBlock = 49;

	public const byte RegSecondBlock = 50;

	public const int BlockLen = 32;

	public const int MaxLeds = 12;

	public static int FrameLen(int leds)
	{
		return 3 * leds + 2;
	}

	public static byte[] Build(int leds, bool reverse, ReadOnlySpan<Rgb8> logical)
	{
		if (leds < 1 || leds > 12)
		{
			throw new ArgumentOutOfRangeException("leds", "Corsair frame holds 1.." + 12 + " LEDs");
		}
		int num = FrameLen(leds);
		byte[] array = new byte[Math.Max(num, 32)];
		array[0] = (byte)leds;
		for (int i = 0; i < leds; i++)
		{
			int num2 = (reverse ? (leds - 1 - i) : i);
			Rgb8 rgb = ((num2 < logical.Length) ? logical[num2] : Rgb8.Black);
			array[1 + 3 * i] = rgb.R;
			array[2 + 3 * i] = rgb.G;
			array[3 + 3 * i] = rgb.B;
		}
		array[num - 1] = CorsairDramCrc8.Compute(array.AsSpan(0, num - 1));
		return array;
	}

	public static SmbusBatch ToBatch(byte[] frame)
	{
		if (frame == null || frame.Length < 32 || frame.Length > FrameLen(12))
		{
			throw new ArgumentException("Corsair frame must be 32.." + FrameLen(12) + " bytes", "frame");
		}
		byte[] data = frame.AsSpan(0, 32).ToArray();
		if (frame.Length == 32)
		{
			return new SmbusBatch(SmbusOp.WriteBlockData(49, data));
		}
		byte[] data2 = frame.AsSpan(32).ToArray();
		return new SmbusBatch(SmbusOp.WriteBlockData(49, data), SmbusOp.WriteBlockData(50, data2));
	}

	public static IReadOnlyList<(byte Reg, byte Lo, byte Hi)> WordFallback(ReadOnlySpan<byte> frame)
	{
		List<(byte, byte, byte)> list = new List<(byte, byte, byte)>();
		for (int i = 0; i < frame.Length; i += 5)
		{
			byte b = (byte)((i == 0) ? 144 : 160);
			int num = Math.Min(5, frame.Length - i);
			byte item = frame[i];
			byte item2 = (byte)((num > 1) ? frame[i + 1] : 0);
			if (num > 2)
			{
				byte b2 = frame[i + 2];
				list.Add(((byte)(b | (b2 & 0xF)), item, item2));
				list.Add(((byte)(0xA0 | (b2 >> 4)), (byte)((num > 3) ? frame[i + 3] : 0), (byte)((num > 4) ? frame[i + 4] : 0)));
			}
			else
			{
				list.Add((b, item, item2));
			}
		}
		return list;
	}
}
