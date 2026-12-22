using System;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.Rgb;

public readonly record struct GpuQuad(ushort Ven, ushort Dev, ushort SubVen, ushort SubDev)
{
	public override string ToString()
	{
		return Ven.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EH()) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CU() + Dev.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EH()) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CU() + SubVen.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EH()) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CU() + SubDev.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EH());
	}

	public static bool TryParse(string s, out GpuQuad q)
	{
		q = default(GpuQuad);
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
		return new GpuQuad((ushort)(deviceIdWord & 0xFFFFu), (ushort)(deviceIdWord >> 16), (ushort)(subSystemWord & 0xFFFFu), (ushort)(subSystemWord >> 16));
	}

	public static bool TryFromPnp(string pnp, out GpuQuad q)
	{
		q = default(GpuQuad);
		if (string.IsNullOrEmpty(pnp))
		{
			return false;
		}
		if (!TryAfter(pnp, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eh(), 4, out var value) || !TryAfter(pnp, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EI(), 4, out var value2) || !TryAfter(pnp, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ei(), 8, out var value3))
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
		value = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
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

	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EJ());
		builder.Append(Ven.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ej());
		builder.Append(Dev.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EK());
		builder.Append(SubVen.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ek());
		builder.Append(SubDev.ToString());
		return true;
	}
}
