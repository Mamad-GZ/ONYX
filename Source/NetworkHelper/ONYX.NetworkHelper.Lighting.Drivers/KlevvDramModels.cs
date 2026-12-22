using System;
using System.Collections.Generic;
using System.Linq;
using ONYX.Rgb;

namespace ONYX.NetworkHelper.Lighting.Drivers;

internal static class KlevvDramModels
{
	internal const string CrasXPart = "KD48GU880-32A160X";

	private static readonly HashSet<string> CrasVParts = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
	{
		"KD5AGU880-60A300G", "KD5AGU880-60A300J", "KD5AGU880-60B280G", "KD5AGU880-60B280J", "KD5AGU880-64A320G", "KD5AGU880-64A320J", "KD5AGU880-64B300G", "KD5AGU880-64B300J", "KD5AGUA80-60A300G", "KD5AGUA80-60A300J",
		"KD5AGUA80-60B260G", "KD5AGUA80-60B260J", "KD5AGUA80-60B280G", "KD5AGUA80-60B280J", "KD5AGUA80-64A320G", "KD5AGUA80-64A320J", "KD5AGUA80-64B300G", "KD5AGUA80-64B300J", "KD5AGUA80-72B340G", "KD5AGUA80-72B340J",
		"KD5AGUA80-76B360G", "KD5AGUA80-76B360J", "KD5AGUA80-80D380G", "KD5AGUA80-80D380J", "KD5BGUA80-60A300G", "KD5BGUA80-60A300J", "KD5BGUA80-64A320G", "KD5BGUA80-64A320J", "KD5CGUB80-60A320G", "KD5CGUB80-60A320J",
		"KD5CGUB80-64A340G", "KD5CGUB80-64A340J", "KD5KGUD80-60A300G", "KD5KGUD80-60A300J", "KD5KGUD80-60B280G", "KD5KGUD80-60B280J", "KD5KGUD80-64A320G", "KD5KGUD80-64A320J", "KD5KGUD80-72B340G", "KD5KGUD80-72B340J",
		"KD5KGUD80-76B360G", "KD5KGUD80-76B360J", "KD5KGUD80-80D380G", "KD5KGUD80-80D380J", "KD5KGUD80-82D380G", "KD5KGUD80-82D380J", "KD5KGUD80-84D400G", "KD5KGUD80-84D400J"
	};

	internal static bool IsCrasV(string? part)
	{
		return CrasVParts.Contains(part?.Trim() ?? "");
	}

	internal static bool IsCrasX(string? part)
	{
		return string.Equals(part?.Trim(), "KD48GU880-32A160X", StringComparison.OrdinalIgnoreCase);
	}

	internal static bool IsVendor(string? manufacturer)
	{
		switch (DramIdentity.Normalize(manufacturer))
		{
		case "klevv":
		case "essencore":
		case "essencorelimited":
		case "essencoreltd":
			return true;
		default:
			return false;
		}
	}

	internal static bool Recognized(SmbiosMemory? m)
	{
		if ((object)m != null)
		{
			if (!IsVendor(m.Manufacturer))
			{
				if (DramIdentity.IsUnknown(m.Manufacturer))
				{
					if (!IsCrasV(m.PartNumber))
					{
						return IsCrasX(m.PartNumber);
					}
					return true;
				}
				return false;
			}
			return true;
		}
		return false;
	}

	internal static bool Candidate(SmbiosMemory m)
	{
		if (Recognized(m) && IsCrasV(m.PartNumber) && m.MemoryType == 34)
		{
			return m.FormFactor == 9;
		}
		return false;
	}

	internal static bool CrasXCandidate(SmbiosMemory? m)
	{
		if ((object)m != null && Recognized(m) && IsCrasX(m.PartNumber) && m.MemoryType == 26)
		{
			return m.FormFactor == 9;
		}
		return false;
	}

	private static bool CorsairRgbDdr4Companion(SmbiosMemory m)
	{
		if (m.MemoryType == 26 && m.FormFactor == 9 && CorsairDramFamily.IsCorsairModule(m, logUnmatched: false) && !DramIdentity.CorsairGenerationConflicts(m))
		{
			return DramIdentity.CorsairRgbFallback(m with
			{
				Manufacturer = "Unknown"
			});
		}
		return false;
	}

	internal static bool IsCrasXPopulation(SmbiosInfo? s)
	{
		IReadOnlyList<SmbiosMemory> readOnlyList = s?.Memory;
		if (readOnlyList != null)
		{
			int count = readOnlyList.Count;
			if (count >= 1 && count <= 4 && readOnlyList.Any(CrasXCandidate) && !readOnlyList.Any(PatriotDram.IsPatriotLooking))
			{
				return readOnlyList.All((SmbiosMemory m) => CrasXCandidate(m) || CorsairRgbDdr4Companion(m));
			}
		}
		return false;
	}

	internal static int CrasXModuleCount(SmbiosInfo? s)
	{
		if (!IsCrasXPopulation(s))
		{
			return 0;
		}
		return Enumerable.Count(s.Memory, CrasXCandidate);
	}
}
