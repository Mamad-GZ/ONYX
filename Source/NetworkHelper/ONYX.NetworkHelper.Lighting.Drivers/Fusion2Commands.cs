using System;

namespace ONYX.NetworkHelper.Lighting.Drivers;

public static class Fusion2Commands
{
	public static bool IsSaveShaped(ReadOnlySpan<byte> report)
	{
		bool flag = report.Length > 1;
		if (flag)
		{
			byte b = report[1];
			bool flag2 = ((b == 51 || b == 71 || b == 94) ? true : false);
			flag = flag2;
		}
		return flag;
	}

	public static bool IsGen2(byte cmd)
	{
		if (cmd >= 56)
		{
			return cmd <= 63;
		}
		return false;
	}

	internal static bool TailZero(ReadOnlySpan<byte> r, int from)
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
