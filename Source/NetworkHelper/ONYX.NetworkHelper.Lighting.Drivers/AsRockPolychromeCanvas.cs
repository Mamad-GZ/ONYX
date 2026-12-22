using System;
using System.Collections.Generic;
using System.Linq;
using ONYX.Rgb;

namespace ONYX.NetworkHelper.Lighting.Drivers;

internal static class AsRockPolychromeCanvas
{
	internal static byte[][] Packets(AsRockPolychromeUsbZone[] layout, ReadOnlySpan<Rgb8> colours)
	{
		int num = layout.Sum((AsRockPolychromeUsbZone z) => z.DeviceLedCount);
		bool flag = ((num < 1 || num > 800) ? true : false);
		if (flag || colours.Length != num || layout.Any((AsRockPolychromeUsbZone z) => z.RgSwap))
		{
			throw new ArgumentException("ASRock canvas identity/frame mismatch");
		}
		byte[] array = new byte[(num + 8) * 3];
		for (int num2 = 0; num2 < colours.Length; num2++)
		{
			array[num2 * 3] = colours[num2].G;
			array[num2 * 3 + 1] = colours[num2].R;
			array[num2 * 3 + 2] = colours[num2].B;
		}
		List<byte[]> list = new List<byte[]>();
		int num3 = 0;
		while (num3 < array.Length)
		{
			bool flag2 = num3 == 0;
			int start = (flag2 ? 9 : 5);
			int val = (flag2 ? 54 : 57);
			byte[] array2 = new byte[65];
			array2[1] = 16;
			array2[3] = byte.MaxValue;
			array2[4] = (byte)(flag2 ? 227 : 228);
			array2[64] = 101;
			if (flag2)
			{
				array2[7] = byte.MaxValue;
			}
			int num4 = Math.Min(val, array.Length - num3);
			array.AsSpan(num3, num4).CopyTo(array2.AsSpan(start));
			num3 += num4;
			list.Add(array2);
		}
		return list.ToArray();
	}
}
