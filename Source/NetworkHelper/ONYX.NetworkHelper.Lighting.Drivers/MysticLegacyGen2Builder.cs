using System;
using System.Collections.Generic;
using System.Linq;
using ONYX.Rgb;

namespace ONYX.NetworkHelper.Lighting.Drivers;

internal static class MysticLegacyGen2Builder
{
	internal const int ConfigLength = 185;

	internal const int FrameLength = 725;

	internal const int MaxHeaderLeds = 200;

	internal static int[] CheckedCounts(MysticLegacyGen2Profile profile, IReadOnlyList<int> counts)
	{
		int onboard = profile.Onboard;
		if ((onboard != 0 && onboard != 6) || 1 == 0)
		{
			throw new ArgumentOutOfRangeException("profile");
		}
		if (counts.Count != 3 || counts.Any((int n) => (n < 1 || n > 200) ? true : false))
		{
			throw new ArgumentOutOfRangeException("counts");
		}
		return counts.ToArray();
	}

	internal static bool Packed(MysticLegacyGen2Profile profile, IReadOnlyList<int> counts)
	{
		return profile.DirectOnboard + 1 + counts.Sum() < 235;
	}

	internal static byte[] Config(MysticLegacyGen2Profile profile, IReadOnlyList<int> counts)
	{
		int[] array = CheckedCounts(profile, counts);
		bool flag = Packed(profile, array);
		byte[] array2 = new byte[185];
		array2[0] = 82;
		Block(array2, 1, flag ? ((byte)1) : ((byte)0), 8, 128);
		Block(array2, 11, flag ? ((byte)1) : ((byte)0), 42, 128);
		Block(array2, 21, flag ? ((byte)1) : ((byte)0), 42, 128);
		Block(array2, 31, (byte)((!flag) ? 37 : 0), (byte)(flag ? 40 : 41), 128);
		Block(array2, 42, (byte)((!flag) ? 37 : 0), (byte)(flag ? 40 : 41), 128);
		Block(array2, 53, (byte)(flag ? 1 : 37), (byte)(flag ? 40 : 41), 130);
		array2[41] = (byte)array[0];
		array2[52] = (byte)array[1];
		array2[63] = (byte)array[2];
		Block(array2, 64, 1, 40, 128);
		Block(array2, 74, 37, 169, (byte)(flag ? 159 : 177));
		for (int i = 84; i <= 164; i += 10)
		{
			Block(array2, i, 1, 40, 128);
		}
		Block(array2, 174, 1, 42, 128);
		return array2;
	}

	private static void Block(byte[] r, int at, byte effect, byte options, byte sync)
	{
		r[at] = effect;
		r[at + 4] = options;
		r[at + 8] = sync;
	}

	internal static IReadOnlyList<MysticLegacyGen2Report> Reports(MysticLegacyGen2Profile profile, IReadOnlyList<int> counts, ReadOnlySpan<Rgb8> frame, bool black, IReadOnlyList<bool> enabled)
	{
		int[] array = CheckedCounts(profile, counts);
		int num = profile.DirectOnboard + 1 + array.Sum();
		if ((!black && frame.Length != num) || enabled.Count != 4)
		{
			throw new ArgumentException("legacy185 Gen2 frame shape");
		}
		if (Packed(profile, array))
		{
			byte[] array2 = Frame(6, 0);
			int at = 5;
			Copy(array2, ref at, frame, 0, profile.DirectOnboard, black);
			Copy(array2, ref at, frame, profile.DirectOnboard, 1, black || !enabled[3]);
			int num2 = profile.DirectOnboard + 1;
			for (int i = 0; i < 3; i++)
			{
				Copy(array2, ref at, frame, num2, array[i], black || !enabled[i]);
				num2 += array[i];
			}
			return new MysticLegacyGen2Report[1]
			{
				new MysticLegacyGen2Report(0, array2)
			};
		}
		List<MysticLegacyGen2Report> list = new List<MysticLegacyGen2Report>(4);
		int num3 = profile.DirectOnboard + 1;
		for (int j = 0; j < 3; j++)
		{
			byte[] array3 = Frame(4, (byte)j);
			int at2 = 5;
			Copy(array3, ref at2, frame, num3, array[j], black || !enabled[j]);
			list.Add(new MysticLegacyGen2Report(j, array3));
			num3 += array[j];
		}
		byte[] array4 = Frame(6, 0);
		int at3 = 5;
		Copy(array4, ref at3, frame, 0, profile.DirectOnboard, black);
		Copy(array4, ref at3, frame, profile.DirectOnboard, 1, black || !enabled[3]);
		list.Add(new MysticLegacyGen2Report(3, array4));
		return list;
	}

	private static byte[] Frame(byte mode, byte selector)
	{
		byte[] array = new byte[725];
		array[0] = 83;
		array[1] = 37;
		array[2] = mode;
		array[3] = selector;
		return array;
	}

	private static void Copy(byte[] to, ref int at, ReadOnlySpan<Rgb8> from, int start, int count, bool black)
	{
		for (int i = 0; i < count; i++)
		{
			Rgb8 rgb = (black ? Rgb8.Black : from[start + i]);
			to[at++] = rgb.R;
			to[at++] = rgb.G;
			to[at++] = rgb.B;
		}
	}
}
