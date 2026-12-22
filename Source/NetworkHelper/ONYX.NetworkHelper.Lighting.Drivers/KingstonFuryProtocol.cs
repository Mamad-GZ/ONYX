using System;
using ONYX.Rgb;

namespace ONYX.NetworkHelper.Lighting.Drivers;

internal static class KingstonFuryProtocol
{
	public const byte Ddr4Base = 88;

	public const byte Ddr5Base = 96;

	public const byte PwmIdentity = 221;

	public const byte Apply = 8;

	public const byte Begin = 83;

	public const byte End = 68;

	public const byte Model = 6;

	public const byte Mode = 9;

	public const byte Index = 11;

	public const byte Direction = 12;

	public const byte Brightness = 32;

	public const byte ColourBase = 80;

	public const int Ddr4Leds = 10;

	public const int Ddr5Leds = 12;

	public const int SettleMs = 10;

	public const int Slots = 4;

	public const int FrameAuxiliaryCallsPerSecond = 20;

	public static bool ModelAccepted(byte model, bool ddr5)
	{
		if (ddr5)
		{
			return ((uint)(model - 16) <= 2u || model == 21) ? true : false;
		}
		return (model == 33 || model == 35) ? true : false;
	}

	public static string ModelName(byte model)
	{
		return model switch
		{
			16 => "Kingston FURY Beast RGB DDR5", 
			17 => "Kingston FURY Renegade RGB DDR5", 
			18 => "Kingston FURY Beast White RGB DDR5", 
			21 => "Kingston FURY Beast RGB DDR5", 
			33 => "Kingston FURY Beast White RGB DDR4", 
			_ => "Kingston FURY Beast RGB DDR4", 
		};
	}

	public static byte[] Colours(ReadOnlySpan<Rgb8> logical, int leds)
	{
		if ((leds != 10 && leds != 12) || 1 == 0)
		{
			throw new ArgumentOutOfRangeException("leds");
		}
		byte[] array = new byte[leds * 3];
		for (int i = 0; i < leds; i++)
		{
			int num = leds - 1 - i;
			Rgb8 rgb = ((num < logical.Length) ? logical[num] : default(Rgb8));
			array[i * 3] = rgb.R;
			array[i * 3 + 1] = rgb.G;
			array[i * 3 + 2] = rgb.B;
		}
		return array;
	}
}
