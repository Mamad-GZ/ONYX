using System;
using ONYX.Rgb;

namespace ONYX.NetworkHelper.Lighting.Drivers;

internal static class LianLiStrimerWiredProtocol
{
	internal const ushort Pid = 41472;

	internal const int ReportLength = 255;

	internal const int AtxLanes = 6;

	internal const int MaxLanes = 12;

	internal const int AtxLeds = 20;

	internal const int GpuLeds = 27;

	internal const int FrameLength = 282;

	internal static bool Collection(in HidCandidate c)
	{
		if (c.Vid == 3314 && c.Pid == 41472 && c.Interface == 1 && c.UsagePage == 65394 && c.Usage == 161 && c.InputLen == 65 && c.OutputLen == 255)
		{
			return c.FeatureLen == 7;
		}
		return false;
	}

	internal static bool Product(string text)
	{
		string text2 = text.TrimEnd(' ');
		if (text2 == "LianLi-Strimer Plus-1.3" || text2 == "LianLi-Strimer Plus-1.4")
		{
			return true;
		}
		return false;
	}

	internal static int Leds(int lane)
	{
		if (lane >= 6)
		{
			return 27;
		}
		return 20;
	}

	internal static int GpuLanes(string? value)
	{
		if (!(value == "4"))
		{
			if (value == "6")
			{
				return 6;
			}
			return 0;
		}
		return 4;
	}

	internal static byte[] Colours(int lane, ReadOnlySpan<Rgb8> colours)
	{
		if ((uint)lane >= 12u || colours.Length != Leds(lane))
		{
			throw new ArgumentException("Incorrect Strimer lane or LED count.");
		}
		byte[] array = new byte[255];
		array[0] = 224;
		array[1] = (byte)(0x30 | lane);
		for (int i = 0; i < colours.Length; i++)
		{
			Rgb8 rgb = colours[i];
			array[2 + i * 3] = rgb.R;
			array[3 + i * 3] = rgb.B;
			array[4 + i * 3] = rgb.G;
		}
		return array;
	}

	internal static byte[] Direct(int lane)
	{
		if ((uint)lane >= 12u)
		{
			throw new ArgumentOutOfRangeException("lane");
		}
		byte[] array = new byte[255];
		array[0] = 224;
		array[1] = (byte)(0x10 | lane);
		array[2] = 1;
		array[4] = 1;
		return array;
	}

	internal static byte[] Latch(int laneCount)
	{
		if ((laneCount != 6 && laneCount != 10 && laneCount != 12) || 1 == 0)
		{
			throw new ArgumentOutOfRangeException("laneCount");
		}
		int num = (1 << laneCount) - 1;
		byte[] array = new byte[255];
		array[0] = 224;
		array[1] = 44;
		array[2] = (byte)(num >> 8);
		array[3] = (byte)(num & 0xFF);
		return array;
	}
}
