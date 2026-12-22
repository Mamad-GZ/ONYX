using System.Text;

namespace ONYX.App;

public static class PersianDigits
{
	public static string ToLatin(string? input)
	{
		if (string.IsNullOrEmpty(input))
		{
			return string.Empty;
		}
		StringBuilder stringBuilder = new StringBuilder(input.Length);
		foreach (char c in input)
		{
			if (c >= '۰' && c <= '۹')
			{
				stringBuilder.Append((char)(48 + (c - 1776)));
			}
			else if (c >= '٠' && c <= '٩')
			{
				stringBuilder.Append((char)(48 + (c - 1632)));
			}
			else
			{
				stringBuilder.Append(c);
			}
		}
		return stringBuilder.ToString();
	}

	public static string ToPersian(string? input)
	{
		if (string.IsNullOrEmpty(input))
		{
			return string.Empty;
		}
		StringBuilder stringBuilder = new StringBuilder(input.Length);
		foreach (char c in input)
		{
			stringBuilder.Append((c >= '0' && c <= '9') ? ((char)(1776 + (c - 48))) : c);
		}
		return stringBuilder.ToString();
	}

	public static string DigitsOnly(string? input)
	{
		string text = ToLatin(input);
		StringBuilder stringBuilder = new StringBuilder(text.Length);
		string text2 = text;
		foreach (char c in text2)
		{
			if (c >= '0' && c <= '9')
			{
				stringBuilder.Append(c);
			}
		}
		return stringBuilder.ToString();
	}
}
