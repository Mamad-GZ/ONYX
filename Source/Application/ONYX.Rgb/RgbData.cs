using System.IO;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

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
				flag = ((c == '-' || c == '.' || c == '_') ? true : false);
			}
			if (!flag)
			{
				return null;
			}
		}
		return typeof(RgbData).Assembly.GetManifestResourceStream(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.IO() + fileName);
	}
}
