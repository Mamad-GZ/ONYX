using System;
using ONYX.Rgb;

namespace ONYX.NetworkHelper.Lighting.Drivers;

internal static class MsiGodlikePackets
{
	public const string MsNumber = "7e48";

	public const byte Report50 = 80;

	public const byte Report51 = 81;

	public const int Len50 = 290;

	public const int Save50 = 289;

	public const int RowLen = 16;

	public const int MaxLeds = 60;

	public const int Head51 = 7;

	public const int RowAio = 0;

	public const int RowIo = 4;

	public const int RowPch = 5;

	public const int RowM2 = 6;

	public const int RowMaster = 17;

	public static readonly int[] AllowedRows = new int[5] { 0, 4, 5, 6, 17 };

	public const byte FxStatic = 2;

	public const byte FxRainbow = 1;

	public const byte SyncBit = 128;

	public const byte RainbowNormal = 3;

	public const byte RainbowSlow = 0;

	public static readonly byte[] Handshake = new byte[9] { 1, 191, 0, 0, 0, 0, 1, 1, 1 };

	public static readonly (string Key, int Row)[] BoardZones = new (string, int)[3]
	{
		("io", 4),
		("pch", 5),
		("m2", 6)
	};

	public static int RowOf(int byteIndex)
	{
		return (byteIndex - 1) / 16;
	}

	public static byte[]? BaseOf(ReadOnlySpan<byte> get50)
	{
		if (get50.Length < 290 || get50[0] != 80)
		{
			return null;
		}
		byte[] array = get50.Slice(0, 290).ToArray();
		array[289] = 0;
		return array;
	}

	private static void Static(byte[] c, int row, Rgb8 col)
	{
		int num = 1 + 16 * row;
		c[num] = 2;
		c[num + 1] = col.R;
		c[num + 2] = col.G;
		c[num + 3] = col.B;
		c[num + 13] = 0;
		c[num + 14] = (byte)(c[num + 14] & -129);
	}

	public static byte[] Zones(byte[] baseCfg, Rgb8? aio, Rgb8 io, Rgb8 pch, Rgb8 m2)
	{
		byte[] array = (byte[])baseCfg.Clone();
		array[289] = 0;
		if (aio.HasValue)
		{
			Rgb8 valueOrDefault = aio.GetValueOrDefault();
			Static(array, 0, valueOrDefault);
		}
		Static(array, 4, io);
		Static(array, 5, pch);
		Static(array, 6, m2);
		return array;
	}

	public static byte[] Rainbow(byte[] baseCfg, byte speed13, bool aio, bool io, bool pch, bool m2)
	{
		byte[] array = (byte[])baseCfg.Clone();
		array[289] = 0;
		(int, bool)[] array2 = new (int, bool)[4]
		{
			(0, aio),
			(4, io),
			(5, pch),
			(6, m2)
		};
		for (int i = 0; i < array2.Length; i++)
		{
			(int, bool) tuple = array2[i];
			var (num, _) = tuple;
			if (tuple.Item2)
			{
				array[1 + 16 * num + 14] |= 128;
			}
			else
			{
				Static(array, num, Rgb8.Black);
			}
		}
		int num2 = 273;
		array[num2] = 1;
		array[num2 + 1] = byte.MaxValue;
		array[num2 + 2] = 0;
		array[num2 + 3] = 0;
		array[num2 + 13] = speed13;
		array[num2 + 14] = 149;
		return array;
	}

	public static byte[] Frame51(ReadOnlySpan<Rgb8> leds)
	{
		int num = Math.Min(leds.Length, 60);
		byte[] array = new byte[7 + 3 * num];
		array[0] = 81;
		array[1] = 9;
		array[2] = 4;
		array[6] = (byte)num;
		for (int i = 0; i < num; i++)
		{
			array[7 + 3 * i] = leds[i].R;
			array[7 + 3 * i + 1] = leds[i].G;
			array[7 + 3 * i + 2] = leds[i].B;
		}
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
}
