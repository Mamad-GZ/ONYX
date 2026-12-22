using System.IO;

namespace ONYX.Rgb;

public static class RgbData
{
	public static Stream? Open(string fileName)
	{
		if (string.IsNullOrEmpty(fileName) || fileName.Length > 96)
		{
			return null;
		}
		foreach (char c in fileName)
		{
			bool flag = char.IsAsciiLetterOrDigit(c);
			if (!flag)
			{
				bool flag2 = ((c == '-' || c == '.' || c == '_') ? true : false);
				flag = flag2;
			}
			if (!flag)
			{
				return null;
			}
		}
		return typeof(RgbData).Assembly.GetManifestResourceStream("rgb.data." + fileName);
	}
}
