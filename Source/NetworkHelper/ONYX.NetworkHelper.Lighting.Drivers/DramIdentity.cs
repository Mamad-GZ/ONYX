using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using ONYX.Rgb;

namespace ONYX.NetworkHelper.Lighting.Drivers;

internal static class DramIdentity
{
	internal const string KingmaxArchonPart = "HZH2MH4-S28";

	internal const string KingmaxArchonClass = "kingmax_archon_ddr5";

	private static readonly Regex CorsairSku = new Regex("\\ACM(?<line>[HTWNGP])[1-9][0-9]{0,2}GX(?<gen>[45])M[1248][A-Z][1-9][0-9]{3,4}[CZ][1-9][0-9]{0,2}W?K?\\z", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant | RegexOptions.NonBacktracking);

	internal static string Normalize(string? value)
	{
		return new string((value ?? "").Where(char.IsLetterOrDigit).Select(char.ToLowerInvariant).ToArray());
	}

	internal static bool IsKingmaxManufacturer(string? value)
	{
		switch (Normalize(value))
		{
		case "kingmax":
		case "kingmaxsemiconductor":
		case "kingmaxsemiconductorinc":
			return true;
		default:
			return false;
		}
	}

	internal static bool IsGeilManufacturer(string? value)
	{
		string text = Normalize(value);
		if (text == "geil" || text == "goldenempire")
		{
			return true;
		}
		return false;
	}

	internal static bool KingmaxArchonCandidate(SmbiosMemory? m)
	{
		if ((object)m != null && IsKingmaxManufacturer(m.Manufacturer) && string.Equals(m.PartNumber?.Trim(), "HZH2MH4-S28", StringComparison.OrdinalIgnoreCase) && m.MemoryType == 34)
		{
			return m.FormFactor == 9;
		}
		return false;
	}

	internal static bool KingmaxArchonPopulation(SmbiosInfo? smbios)
	{
		IReadOnlyList<SmbiosMemory> readOnlyList = smbios?.Memory;
		if (readOnlyList != null)
		{
			int count = readOnlyList.Count;
			if (count >= 1 && count <= 4)
			{
				return readOnlyList.All(KingmaxArchonCandidate);
			}
		}
		return false;
	}

	internal static bool IsUnknown(string? value)
	{
		string text = Normalize(value);
		bool flag = text.Length == 0;
		if (!flag)
		{
			bool flag2;
			switch (text)
			{
			case "notavailable":
			case "notspecified":
			case "unknown":
			case "undefined":
			case "na":
			case "none":
			case "tobefilledbyoem":
			case "defaultstring":
				flag2 = true;
				break;
			default:
				flag2 = false;
				break;
			}
			flag = flag2;
		}
		if (!flag && !text.All((char c) => c == '0'))
		{
			return text.All((char c) => c == 'f');
		}
		return true;
	}

	internal static bool CorsairRgbFallback(SmbiosMemory m)
	{
		if (!IsUnknown(m.Manufacturer) || m.FormFactor != 9)
		{
			return false;
		}
		string text = m.PartNumber?.Trim() ?? "";
		if (text.Length > 48)
		{
			return false;
		}
		Match match = CorsairSku.Match(text);
		if (!match.Success)
		{
			return false;
		}
		bool flag = match.Groups["gen"].Value == "5";
		string text2 = match.Groups["line"].Value.ToUpperInvariant();
		bool flag2 = m.MemoryType == (flag ? 34 : 26);
		if (flag2)
		{
			bool flag4;
			if (flag)
			{
				bool flag3;
				switch (text2)
				{
				case "H":
				case "T":
				case "P":
					flag3 = true;
					break;
				default:
					flag3 = false;
					break;
				}
				flag4 = flag3;
			}
			else
			{
				bool flag3;
				switch (text2)
				{
				case "H":
				case "T":
				case "W":
				case "N":
				case "G":
					flag3 = true;
					break;
				default:
					flag3 = false;
					break;
				}
				flag4 = flag3;
			}
			flag2 = flag4;
		}
		return flag2;
	}

	internal static bool CorsairGenerationConflicts(SmbiosMemory m)
	{
		string text = m.PartNumber?.Trim() ?? "";
		if (!text.StartsWith("CM", StringComparison.OrdinalIgnoreCase))
		{
			return false;
		}
		if (!text.Contains("GX4", StringComparison.OrdinalIgnoreCase) || m.MemoryType == 26)
		{
			if (text.Contains("GX5", StringComparison.OrdinalIgnoreCase))
			{
				return m.MemoryType != 34;
			}
			return false;
		}
		return true;
	}
}
