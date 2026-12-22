using System;
using System.Text;

namespace ONYX.Rgb;

internal static class RgbStorageEvidence
{
	internal static bool IsS40G(string? model)
	{
		if (string.IsNullOrWhiteSpace(model) || model.Length > 128)
		{
			return false;
		}
		return string.Equals(string.Join(" ", model.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries)), "XPG SPECTRIX S40G", StringComparison.OrdinalIgnoreCase);
	}

	internal static string? Describe(string? model, string? firmware, string? bus, string source)
	{
		if (!IsS40G(model))
		{
			return null;
		}
		return "diagnostic storage_candidate model=XPG_SPECTRIX_S40G firmware=" + Token(firmware) + " interface=" + Token(bus) + " source=" + Token(source) + " result=" + (string.IsNullOrWhiteSpace(firmware) ? "firmware_missing" : "os_identity") + " protocol=not_probed control_supported=false";
	}

	private static string Token(string? value)
	{
		if (string.IsNullOrWhiteSpace(value))
		{
			return "unavailable";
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
