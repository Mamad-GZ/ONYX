using System;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.Shared;

internal static class EtwDenial
{
	internal const string Token = "etw_denied";

	private static readonly string[] Phrases = new string[6]
	{
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cA(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ca(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cB(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cb(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cC(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cc()
	};

	internal static bool Matches(string? evidence)
	{
		if (string.IsNullOrEmpty(evidence))
		{
			return false;
		}
		string text = evidence.ToLowerInvariant();
		string[] phrases = Phrases;
		foreach (string value in phrases)
		{
			if (text.Contains(value, StringComparison.Ordinal))
			{
				return true;
			}
		}
		return false;
	}
}
