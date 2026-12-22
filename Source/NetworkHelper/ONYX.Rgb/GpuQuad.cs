using System;
using System.Globalization;

namespace ONYX.Rgb;

public readonly record struct GpuQuad(ushort Ven, ushort Dev, ushort SubVen, ushort SubDev)
{
	public override string ToString()
	{
		return Ven.ToString("X4") + ":" + Dev.ToString("X4") + ":" + SubVen.ToString("X4") + ":" + SubDev.ToString("X4");
	}

	public static bool TryParse(string s, out GpuQuad q)
	{
		q = default;
		if (s == null || s.Length != 19)
		{
			return false;
		}
		string[] array = s.Split(':');
		if (array.Length != 4)
		{
			return false;
		}
		ushort[] array2 = new ushort[4];
		for (int i = 0; i < 4; i++)
		{
			if (!TryHex4(array[i], out array2[i]))
			{
				return false;
			}
		}
		q = new GpuQuad(array2[0], array2[1], array2[2], array2[3]);
		return true;
	}

	public static GpuQuad FromNv(uint deviceIdWord, uint subSystemWord)
	{
		return new GpuQuad((ushort)(deviceIdWord & 0xFFFF), (ushort)(deviceIdWord >> 16), (ushort)(subSystemWord & 0xFFFF), (ushort)(subSystemWord >> 16));
	}

	public static bool TryFromPnp(string pnp, out GpuQuad q)
	{
		q = default;
		if (string.IsNullOrEmpty(pnp))
		{
			return false;
		}
		if (!TryAfter(pnp, "VEN_", 4, out string value) || !TryAfter(pnp, "DEV_", 4, out string value2) || !TryAfter(pnp, "SUBSYS_", 8, out string value3))
		{
			return false;
		}
		if (!TryHex4(value, out var v) || !TryHex4(value2, out var v2) || !TryHex4(value3.Substring(0, 4), out var v3) || !TryHex4(value3.Substring(4, 4), out var v4))
		{
			return false;
		}
		q = new GpuQuad(v, v2, v4, v3);
		return true;
	}

	private static bool TryAfter(string s, string marker, int len, out string value)
	{
		value = "";
		int num = s.IndexOf(marker, StringComparison.OrdinalIgnoreCase);
		if (num < 0 || num + marker.Length + len > s.Length)
		{
			return false;
		}
		value = s.Substring(num + marker.Length, len);
		return true;
	}

	private static bool TryHex4(string s, out ushort v)
	{
		v = 0;
		if (s.Length != 4)
		{
			return false;
		}
		for (int i = 0; i < s.Length; i++)
		{
			if (!Uri.IsHexDigit(s[i]))
			{
				return false;
			}
		}
		return ushort.TryParse(s, NumberStyles.AllowHexSpecifier, CultureInfo.InvariantCulture, out v);
	}
}
