using System;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.Rgb;

internal static class RgbStorageEvidence
{
	internal static bool IsS40G(string? model)
	{
		if (string.IsNullOrWhiteSpace(model) || model.Length > 128)
		{
			return false;
		}
		return string.Equals(string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET(), model.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries)), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ki(), StringComparison.OrdinalIgnoreCase);
	}

	internal static string? Describe(string? model, string? firmware, string? bus, string source)
	{
		if (!IsS40G(model))
		{
			return null;
		}
		return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kJ() + Token(firmware) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kj() + Token(bus) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kK() + Token(source) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kk() + (string.IsNullOrWhiteSpace(firmware) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kl() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kL()) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kM();
	}

	private static string Token(string? value)
	{
		if (string.IsNullOrWhiteSpace(value))
		{
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.km();
		}
		StringBuilder stringBuilder = new StringBuilder(80);
		string text = value.Trim();
		foreach (char c in text)
		{
			if (stringBuilder.Length == 80)
			{
				break;
			}
			StringBuilder stringBuilder2 = stringBuilder;
			bool flag;
			switch (c)
			{
			case '-':
			case '.':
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
			case 'A':
			case 'B':
			case 'C':
			case 'D':
			case 'E':
			case 'F':
			case 'G':
			case 'H':
			case 'I':
			case 'J':
			case 'K':
			case 'L':
			case 'M':
			case 'N':
			case 'O':
			case 'P':
			case 'Q':
			case 'R':
			case 'S':
			case 'T':
			case 'U':
			case 'V':
			case 'W':
			case 'X':
			case 'Y':
			case 'Z':
			case 'a':
			case 'b':
			case 'c':
			case 'd':
			case 'e':
			case 'f':
			case 'g':
			case 'h':
			case 'i':
			case 'j':
			case 'k':
			case 'l':
			case 'm':
			case 'n':
			case 'o':
			case 'p':
			case 'q':
			case 'r':
			case 's':
			case 't':
			case 'u':
			case 'v':
			case 'w':
			case 'x':
			case 'y':
			case 'z':
				flag = true;
				break;
			default:
				flag = false;
				break;
			}
			stringBuilder2.Append(flag ? c : '_');
		}
		return stringBuilder.ToString();
	}
}
