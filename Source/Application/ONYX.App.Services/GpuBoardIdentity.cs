using System;
using System.Linq;
using System.Text.RegularExpressions;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services;

internal static class GpuBoardIdentity
{
	private static string Normalize(string? value)
	{
		return Regex.Replace((value ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()).Trim(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bwd(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET()).ToUpperInvariant();
	}

	internal static string Key(string? pci, string? chip)
	{
		string text = Normalize(pci);
		string text2 = Normalize(chip);
		if (!Regex.IsMatch(text, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.deJ()) || text2.Length <= 0)
		{
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		}
		return text + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kc() + text2;
	}

	internal static bool Accepts(string? board, string? chip)
	{
		string text = Normalize(chip);
		if (string.IsNullOrWhiteSpace(board) || board.Length > 120 || board.Any(char.IsControl) || text.Length == 0)
		{
			return false;
		}
		return Regex.IsMatch(Normalize(board), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dej() + Regex.Escape(text) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.deK());
	}

	internal static string? Display(string? board, string? storedKey, string? pci, string? chip, string? fallback)
	{
		string text = Key(pci, chip);
		if (text.Length <= 0 || !string.Equals(text, storedKey, StringComparison.Ordinal) || !Accepts(board, chip))
		{
			return fallback;
		}
		return board.Trim();
	}
}
