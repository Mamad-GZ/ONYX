using System;

namespace ONYX.NetworkHelper.Lighting.Drivers;

internal static class MysticReports
{
	public static readonly byte[] EnableSync = MysticLightStateBuilder.EnableSync185();

	public static readonly byte[] Config761 = MysticLightStateBuilder.Config761();

	public static bool IsZeroRequest(ReadOnlySpan<byte> r, byte id, int len)
	{
		if (r.Length != len || r[0] != id)
		{
			return false;
		}
		for (int i = 1; i < r.Length; i++)
		{
			if (r[i] != 0)
			{
				return false;
			}
		}
		return true;
	}

	public static bool IsFirmwareQuery(ReadOnlySpan<byte> r)
	{
		if (r.Length != 64 || r[0] != 1 || (r[1] != 176 && r[1] != 182))
		{
			return false;
		}
		for (int i = 2; i < r.Length; i++)
		{
			if (r[i] != 204)
			{
				return false;
			}
		}
		return true;
	}

	public static bool IsSyncFrameHeader(ReadOnlySpan<byte> r)
	{
		if (r.Length >= 5 && r[0] == 83 && r[1] == 37 && r[2] == 6 && r[3] == 0)
		{
			return r[4] == 0;
		}
		return false;
	}

	public static bool Is761FrameHeader(ReadOnlySpan<byte> r)
	{
		bool flag = r.Length != 727 || r[0] != 81 || r[1] != 9 || r[4] != 0 || r[5] != 0;
		byte b;
		if (!flag)
		{
			b = r[6];
			bool flag2 = ((b < 1 || b > 240) ? true : false);
			flag = flag2;
		}
		if (flag)
		{
			return false;
		}
		for (int i = 7 + 3 * r[6]; i < r.Length; i++)
		{
			if (r[i] != 0)
			{
				return false;
			}
		}
		b = r[2];
		byte b2 = r[3];
		if (b == 2)
		{
			goto IL_00b5;
		}
		if (b != 4)
		{
			if (b == 8)
			{
				goto IL_00b5;
			}
		}
		else if ((uint)b2 <= 2u)
		{
			goto IL_00c1;
		}
		goto IL_00c5;
		IL_00c1:
		return true;
		IL_00c5:
		return false;
		IL_00b5:
		if (b2 == 0)
		{
			goto IL_00c1;
		}
		goto IL_00c5;
	}
}
