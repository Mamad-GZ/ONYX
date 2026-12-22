using System;

namespace ONYX.Rgb;

public readonly record struct Rgb8(byte R, byte G, byte B)
{
	public static Rgb8 Black { get; } = new Rgb8(0, 0, 0);

	public static bool TryParseHex(string? s, out Rgb8 c)
	{
		c = Black;
		if (s == null || s.Length != 7 || s[0] != '#')
		{
			return false;
		}
		int num = Hex2(s[1], s[2]);
		int num2 = Hex2(s[3], s[4]);
		int num3 = Hex2(s[5], s[6]);
		if (num < 0 || num2 < 0 || num3 < 0)
		{
			return false;
		}
		c = new Rgb8((byte)num, (byte)num2, (byte)num3);
		return true;
	}

	public string ToHex()
	{
		return "#" + R.ToString("x2") + G.ToString("x2") + B.ToString("x2");
	}

	public Rgb8 ScalePct(int pct)
	{
		int num = Math.Clamp(pct, 0, 100);
		return new Rgb8(RgbMath.ClampByte((double)(R * num) / 100.0), RgbMath.ClampByte((double)(G * num) / 100.0), RgbMath.ClampByte((double)(B * num) / 100.0));
	}

	private static int Hex2(char hi, char lo)
	{
		int num = HexVal(hi);
		int num2 = HexVal(lo);
		if (num >= 0 && num2 >= 0)
		{
			return (num << 4) | num2;
		}
		return -1;
	}

	private static int HexVal(char ch)
	{
		switch (ch)
		{
		case '0':
		case '1':
		case '2':
		case '3':
		case '4':
		case '5':
		case '6':
		case '7':
		case '8':
		case '9':
			return ch - 48;
		case 'a':
		case 'b':
		case 'c':
		case 'd':
		case 'e':
		case 'f':
			return ch - 97 + 10;
		case 'A':
		case 'B':
		case 'C':
		case 'D':
		case 'E':
		case 'F':
			return ch - 65 + 10;
		default:
			return -1;
		}
	}
}
