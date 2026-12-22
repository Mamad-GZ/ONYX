using System;

namespace ONYX.NetworkHelper.Lighting.Drivers;

internal static class MysticGuard5
{
	public static bool CheckState185(MysticBoard185 b, ReadOnlySpan<byte> baseline, ReadOnlySpan<byte> r, out string reason)
	{
		if (r.Length != 185 || baseline.Length != 185 || r[0] != 82)
		{
			reason = "state_shape";
			return false;
		}
		if (!Plain185(baseline, r, 1, out reason))
		{
			return false;
		}
		if (!Plain185(baseline, r, 11, out reason))
		{
			return false;
		}
		if (!Plain185(baseline, r, 21, out reason))
		{
			return false;
		}
		if (!Argb185(baseline, r, 31, 200, rainbow3: false, out reason))
		{
			return false;
		}
		if (!Argb185(baseline, r, 42, 240, rainbow3: false, out reason))
		{
			return false;
		}
		if (b.Lists(MysticZone.Jcorsair))
		{
			if (!Corsair185(baseline, r, 53, out reason))
			{
				return false;
			}
		}
		else if (!Argb185(baseline, r, 53, 240, b.Lists(MysticZone.Jrainbow3), out reason))
		{
			return false;
		}
		if (!Plain185(baseline, r, 64, out reason))
		{
			return false;
		}
		if (!Master(r, 74, 5, is185: true, out reason))
		{
			return false;
		}
		for (int i = 1; i <= 9; i++)
		{
			if (!Plain185(baseline, r, 74 + 10 * i, out reason))
			{
				return false;
			}
		}
		if (!Plain185(baseline, r, 174, out reason))
		{
			return false;
		}
		reason = "";
		return true;
	}

	public static bool CheckState162(MysticBoard162 b, ReadOnlySpan<byte> baseline, ReadOnlySpan<byte> r, out string reason)
	{
		if (r.Length != 162 || baseline.Length != 162 || r[0] != 82)
		{
			reason = "state_shape";
			return false;
		}
		int[] array = new int[5] { 1, 11, 21, 31, 151 };
		foreach (int off in array)
		{
			if (!Header162(baseline, r, off, out reason))
			{
				return false;
			}
		}
		if (!Master(r, 41, 4, is185: false, out reason))
		{
			return false;
		}
		for (int j = 0; j < 9; j++)
		{
			if (!Onboard162(baseline, r, 51 + 10 * j, out reason))
			{
				return false;
			}
		}
		if (!((b.Slot141 == MysticSlot141.Jrainbow2) ? Header162(baseline, r, 141, out reason) : Onboard162(baseline, r, 141, out reason)))
		{
			return false;
		}
		reason = "";
		return true;
	}

	private static bool Same(ReadOnlySpan<byte> baseline, ReadOnlySpan<byte> r, int off, int size)
	{
		return r.Slice(off, size).SequenceEqual(baseline.Slice(off, size));
	}

	private static bool Common(ReadOnlySpan<byte> r, int off, bool is185, out string reason)
	{
		byte e = r[off];
		if (!(is185 ? MysticEffects.Exposed185(e) : MysticEffects.Exposed162(e)))
		{
			reason = "effect_" + e.ToString("x2") + "@" + off;
			return false;
		}
		byte b = r[off + 4];
		if ((b & 3) > 2 || ((b >> 2) & 0x1F) > 10)
		{
			reason = "speed_bright@" + off;
			return false;
		}
		reason = "";
		return true;
	}

	private static bool Plain185(ReadOnlySpan<byte> baseline, ReadOnlySpan<byte> r, int off, out string reason)
	{
		if (Same(baseline, r, off, 10))
		{
			reason = "";
			return true;
		}
		if (!Common(r, off, is185: true, out reason))
		{
			return false;
		}
		if (((r[off + 8] ^ baseline[off + 8]) & 0x7F) != 0 || (r[off + 9] != 0 && r[off + 9] != baseline[off + 9]))
		{
			reason = "flags@" + off;
			return false;
		}
		return true;
	}

	private static bool Argb185(ReadOnlySpan<byte> baseline, ReadOnlySpan<byte> r, int off, int cap, bool rainbow3, out string reason)
	{
		if (Same(baseline, r, off, 11))
		{
			reason = "";
			return true;
		}
		if (!Common(r, off, is185: true, out reason))
		{
			return false;
		}
		byte b = r[off + 9];
		bool flag = (rainbow3 ? (b == 4) : (b == 0 || b == baseline[off + 9]));
		if (((r[off + 8] ^ baseline[off + 8]) & 0x7F) != 0 || !flag)
		{
			reason = "flags@" + off;
			return false;
		}
		if (r[off + 10] != baseline[off + 10] || r[off + 10] > cap)
		{
			reason = "count@" + off;
			return false;
		}
		return true;
	}

	private static bool Corsair185(ReadOnlySpan<byte> baseline, ReadOnlySpan<byte> r, int off, out string reason)
	{
		if (Same(baseline, r, off, 11))
		{
			reason = "";
			return true;
		}
		if (!Common(r, off, is185: true, out reason))
		{
			return false;
		}
		if (!r.Slice(off + 5, 3).SequenceEqual(baseline.Slice(off + 5, 3)) || r[off + 9] != baseline[off + 9] || r[off + 10] != baseline[off + 10] || ((r[off + 8] ^ baseline[off + 8]) & 0x7F) != 0)
		{
			reason = "corsair@" + off;
			return false;
		}
		return true;
	}

	private static bool Master(ReadOnlySpan<byte> r, int m, int followAbove, bool is185, out string reason)
	{
		if (!Common(r, m, is185, out reason))
		{
			return false;
		}
		bool flag = r[m] > followAbove;
		int num = (is185 ? (1 | (flag ? 48 : 0)) : (flag ? 1 : 0));
		if ((r[m + 4] & 0x80) != 0 != flag || (r[m + 8] & 0x7F) != num || r[m + 9] != 0)
		{
			reason = "master";
			return false;
		}
		return true;
	}

	private static bool Header162(ReadOnlySpan<byte> baseline, ReadOnlySpan<byte> r, int off, out string reason)
	{
		if (Same(baseline, r, off, 10))
		{
			reason = "";
			return true;
		}
		if (!Common(r, off, is185: false, out reason))
		{
			return false;
		}
		bool flag = r[off] > 4;
		if ((r[off + 4] & 0x80) != 0 != flag || (r[off + 8] & 1) != 0 != flag || ((r[off + 8] ^ baseline[off + 8]) & 0x7E) != 0 || (r[off + 9] != 0 && r[off + 9] != baseline[off + 9]))
		{
			reason = "flags@" + off;
			return false;
		}
		return true;
	}

	private static bool Onboard162(ReadOnlySpan<byte> baseline, ReadOnlySpan<byte> r, int off, out string reason)
	{
		if (Same(baseline, r, off, 10))
		{
			reason = "";
			return true;
		}
		if (!Common(r, off, is185: false, out reason))
		{
			return false;
		}
		if (((r[off + 8] ^ baseline[off + 8]) & 0x7F) != 0 || (r[off + 9] != 0 && r[off + 9] != baseline[off + 9]))
		{
			reason = "flags@" + off;
			return false;
		}
		return true;
	}
}
