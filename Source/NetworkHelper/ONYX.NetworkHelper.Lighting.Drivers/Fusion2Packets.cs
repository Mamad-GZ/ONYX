using System;
using System.Collections.Generic;
using ONYX.Rgb;

namespace ONYX.NetworkHelper.Lighting.Drivers;

public static class Fusion2Packets
{
	public const byte ReportId = 204;

	public const int Length = 64;

	public const int LedsPerDirect = 19;

	public const byte CmdApply = 40;

	public const byte CmdBeat = 49;

	public const byte CmdHeaderMode = 50;

	public const byte CmdCalWrite = 51;

	public const byte CmdLedCounts = 52;

	public const byte CmdPersist = 71;

	public const byte CmdLampArray = 72;

	public const byte CmdSave = 94;

	public const byte CmdConfig = 96;

	public const byte CmdCal2 = 97;

	public const byte FxNone = 0;

	public const byte FxStatic = 1;

	public const byte FxBreath = 2;

	public const byte FxFlash = 3;

	public const byte FxCycle = 4;

	public const byte FxWave = 6;

	public static byte SlotByte(int index)
	{
		if (index >= 0)
		{
			if (index > 7)
			{
				return (byte)(144 + index - 8);
			}
			return (byte)(32 + index);
		}
		return 32;
	}

	public static int SlotIndex(byte cmd)
	{
		if (cmd < 32 || cmd > 39)
		{
			if (cmd < 144 || cmd > 146)
			{
				return -1;
			}
			return cmd - 144 + 8;
		}
		return cmd - 32;
	}

	public static byte[] Command(byte cmd, params byte[] payload)
	{
		byte[] array = new byte[64];
		array[0] = 204;
		array[1] = cmd;
		payload.AsSpan(0, Math.Min(payload.Length, 62)).CopyTo(array.AsSpan(2));
		return array;
	}

	public static byte[] Fit(byte[] packet, int reportLen)
	{
		if (reportLen <= packet.Length)
		{
			return packet;
		}
		byte[] array = new byte[reportLen];
		packet.CopyTo(array, 0);
		return array;
	}

	public static byte[] Identity60()
	{
		return Command(96, default(byte), default(byte));
	}

	public static byte[] Identity61()
	{
		return Command(97, default(byte), default(byte));
	}

	public static byte[] LampArrayOff()
	{
		return Command(72, default(byte));
	}

	public static byte[] LampArrayOn()
	{
		return Command(72, 1);
	}

	public static byte[] ClearSlot(int index)
	{
		return Command(SlotByte(index), default(byte), default(byte));
	}

	public static byte[] Apply(uint mask)
	{
		return Command(40, (byte)mask, (byte)(mask >> 8), (byte)(mask >> 16), (byte)(mask >> 24));
	}

	public static byte[] BeatOff()
	{
		return Command(49, default(byte));
	}

	public static byte[] HeaderMode(byte mask)
	{
		return Command(50, mask);
	}

	public static byte[] LedCounts(byte b2, byte b3, byte b4)
	{
		return Command(52, b2, b3, b4);
	}

	public static byte[] LedCounts(IReadOnlyList<int> nibbles)
	{
		return LedCounts((byte)(((nibbles[1] & 0xF) << 4) | (nibbles[0] & 0xF)), (byte)(((nibbles[3] & 0xF) << 4) | (nibbles[2] & 0xF)), (byte)(((nibbles[5] & 0xF) << 4) | (nibbles[4] & 0xF)));
	}

	public static int CountEnum(int leds)
	{
		if (leds > 32)
		{
			if (leds > 64)
			{
				if (leds > 256)
				{
					if (leds > 512)
					{
						return 4;
					}
					return 3;
				}
				return 2;
			}
			return 1;
		}
		return 0;
	}

	public static int DecodeCountNibble(int nibble)
	{
		if (nibble <= 4)
		{
			return nibble;
		}
		return 4;
	}

	public static byte[] Effect(int index, uint zoneMask, byte type, byte maxBright, byte minBright, Rgb8 c0, ushort p0, ushort p1, ushort p2, ushort p3, byte param0, byte param1, byte param2 = 0, byte param3 = 0)
	{
		return new byte[64]
		{
			204,
			SlotByte(index),
			(byte)zoneMask,
			(byte)(zoneMask >> 8),
			(byte)(zoneMask >> 16),
			(byte)(zoneMask >> 24),
			0,
			0,
			0,
			0,
			0,
			type,
			maxBright,
			minBright,
			c0.B,
			c0.G,
			c0.R,
			0,
			0,
			0,
			0,
			0,
			(byte)p0,
			(byte)(p0 >> 8),
			(byte)p1,
			(byte)(p1 >> 8),
			(byte)p2,
			(byte)(p2 >> 8),
			(byte)p3,
			(byte)(p3 >> 8),
			param0,
			param1,
			param2,
			param3,
			0,
			0,
			0,
			0,
			0,
			0,
			0,
			0,
			0,
			0,
			0,
			0,
			0,
			0,
			0,
			0,
			0,
			0,
			0,
			0,
			0,
			0,
			0,
			0,
			0,
			0,
			0,
			0,
			0,
			0
		};
	}

	public static byte[] Static(int index, uint zoneMask, Rgb8 c, byte bright)
	{
		return Effect(index, zoneMask, 1, bright, 0, c, 0, 0, 0, 0, 0, 0, 0, 0);
	}

	public static byte[] Breathing(int index, uint zoneMask, Rgb8 c, int speedIdx, byte bright)
	{
		ushort num = (ushort)BreathP0(speedIdx);
		return Effect(index, zoneMask, 2, bright, 0, c, num, num, 200, 0, 0, 0, 0, 0);
	}

	public static byte[] ColorCycle(int index, uint zoneMask, int speedIdx, byte bright)
	{
		int num = CycleP0(speedIdx);
		return Effect(index, zoneMask, 4, bright, 0, Rgb8.Black, (ushort)num, (ushort)(num - 200), 0, 0, 7, 0, 0, 0);
	}

	public static byte[] Wave(int index, uint zoneMask, int speedIdx)
	{
		return Effect(index, zoneMask, 6, byte.MaxValue, 0, Rgb8.Black, (ushort)WaveP0(speedIdx), 0, 0, 0, 7, 1, 0, 0);
	}

	public static byte[] Direct(byte channelId, int firstLed, ReadOnlySpan<Rgb8> leds, Fusion2ColorOrder order)
	{
		if (leds.Length < 1 || leds.Length > 19)
		{
			throw new ArgumentOutOfRangeException("leds");
		}
		byte[] array = new byte[64];
		array[0] = 204;
		array[1] = channelId;
		int num = firstLed * 3;
		array[2] = (byte)num;
		array[3] = (byte)(num >> 8);
		array[4] = (byte)(leds.Length * 3);
		for (int i = 0; i < leds.Length; i++)
		{
			order.Place(leds[i], array.AsSpan(5 + i * 3, 3));
		}
		return array;
	}

	public static int SpeedIndex(int pct)
	{
		int num = Math.Clamp(pct, 0, 100);
		return Math.Clamp(RgbMath.RoundHalfUp(9.0 - (double)(9 * num) / 100.0), 0, 9);
	}

	public static int BreathP0(int s)
	{
		if (s > 6)
		{
			return 1000 + 200 * (s - 6);
		}
		return 400 + 100 * s;
	}

	public static int CycleP0(int s)
	{
		return 100 * s + 300 + ((s > 8) ? (1300 * (s - 8)) : 0);
	}

	public static int WaveP0(int s)
	{
		return ((s + 1) * (s + 1) + (s + 1) + 10) * 5 / 2;
	}

	public static byte Gen2ScanCommand(int ch)
	{
		return ch switch
		{
			0 => (byte)60, 
			1 => (byte)61, 
			2 => (byte)56, 
			_ => (byte)57, 
		};
	}

	public static byte Gen2InfoCommand(int ch)
	{
		return ch switch
		{
			0 => (byte)62, 
			1 => (byte)63, 
			2 => (byte)58, 
			_ => (byte)59, 
		};
	}

	public static byte[] Gen2Scan(int ch)
	{
		return Command(Gen2ScanCommand(ch), default(byte), default(byte));
	}

	public static byte[] Gen2Info(int ch)
	{
		return Command(Gen2InfoCommand(ch), default(byte), default(byte));
	}

	public static bool TryParseGen2Info(ReadOnlySpan<byte> reply, out int[] counts, out int total)
	{
		counts = Array.Empty<int>();
		total = 0;
		if (reply.Length < 4 || reply[0] != 204)
		{
			return false;
		}
		int num = Math.Min((int)reply[1], 15);
		if (2 + num * 2 > reply.Length)
		{
			return false;
		}
		counts = new int[num];
		for (int i = 0; i < num; i++)
		{
			counts[i] = reply[2 + i * 2] | (reply[3 + i * 2] << 8);
			total += counts[i];
		}
		return true;
	}
}
