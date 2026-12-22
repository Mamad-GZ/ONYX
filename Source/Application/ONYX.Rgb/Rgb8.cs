using System;
using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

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
		return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fH() + R.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ER()) + G.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ER()) + B.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ER());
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

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fh());
		stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ci());
		if (PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fI());
		builder.Append(R.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fi());
		builder.Append(G.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fJ());
		builder.Append(B.ToString());
		return true;
	}
}
