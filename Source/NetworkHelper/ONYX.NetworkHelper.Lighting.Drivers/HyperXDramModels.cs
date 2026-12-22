using System;
using System.Collections.Generic;
using System.Linq;
using ONYX.Rgb;

namespace ONYX.NetworkHelper.Lighting.Drivers;

internal static class HyperXDramModels
{
	internal const string PendingReason = "identity_and_slot_evidence_needed";

	private static readonly HashSet<string> RgbParts = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "HX432C16PB3A/8", "HX432C16PB3A/16", "HX432C16FB3A/16", "HX432C16FB3A/32", "HX432C16FB3AK2/16", "HX432C16FB3AK2/32" };

	internal static bool IsRgbPart(string? part)
	{
		return RgbParts.Contains((part ?? "").Trim().Trim('\0').Trim());
	}

	internal static bool IsManufacturer(string? name)
	{
		switch (DramIdentity.Normalize(name))
		{
		case "kingston":
		case "kingstontechnology":
		case "kingstontechnologycompanyinc":
		case "hyperx":
		case "0198":
		case "9801":
			return true;
		default:
			return false;
		}
	}

	internal static bool IsCandidate(SmbiosMemory module)
	{
		if (IsRgbPart(module.PartNumber) && module.MemoryType == 26 && module.FormFactor == 9)
		{
			if (!IsManufacturer(module.Manufacturer))
			{
				return DramIdentity.IsUnknown(module.Manufacturer);
			}
			return true;
		}
		return false;
	}

	internal static string? SmbiosClass(SmbiosInfo? info)
	{
		if ((object)info == null || !info.Memory.Any((SmbiosMemory m) => IsRgbPart(m.PartNumber)))
		{
			return null;
		}
		IReadOnlyList<SmbiosMemory> memory = info.Memory;
		if (memory != null)
		{
			int count = memory.Count;
			if (count >= 1 && count <= 4 && memory.All(IsCandidate))
			{
				return "hyperx_legacy_ddr4";
			}
		}
		return "hyperx_other";
	}
}
