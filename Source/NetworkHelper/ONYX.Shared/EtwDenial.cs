using System;

namespace ONYX.Shared;

internal static class EtwDenial
{
	internal const string Token = "etw_denied";

	private static readonly string[] Phrases = new string[6] { "etw_denied", "denied", "access", "administrative", "performance log users", "elevat" };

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
