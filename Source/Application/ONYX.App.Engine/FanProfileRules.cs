using System;
using System.Collections.Generic;
using System.Linq;

namespace ONYX.App.Engine;

/// <summary>
/// Naming rules for fan profiles and per-fan presets. The two concepts are
/// deliberately separate:
///  - main profile selector: Silent, Standard, Advanced
///  - individual fan-card presets: silent, balanced, cool (+ custom)
/// A user profile must never be reclassified as a built-in just because it
/// happens to share a name.
/// </summary>
internal static class FanProfileRules
{
	internal static readonly string[] BuiltinNames = { "Silent", "Balanced", "Cool" };
	internal static readonly string[] PresetNames = { "silent", "balanced", "cool" };

	/// <summary>
	/// Maps the pre-rename built-in profile references to their new names.
	/// Only exact legacy names are touched; "Custom Standard" and user
	/// profiles keep their names.
	/// </summary>
	internal static string MigrateLegacyProfileName(string? name)
	{
		string n = name ?? string.Empty;
		if (n.Equals("Standard", StringComparison.OrdinalIgnoreCase))
		{
			return "Balanced";
		}
		if (n.Equals("Advanced", StringComparison.OrdinalIgnoreCase))
		{
			return "Cool";
		}
		return n;
	}

	internal static bool IsBuiltinName(string? name)
	{
		return BuiltinNames.Any(b => b.Equals(name, StringComparison.OrdinalIgnoreCase));
	}

	internal static bool IsPresetName(string? name)
	{
		return PresetNames.Any(p => p.Equals(name, StringComparison.OrdinalIgnoreCase));
	}

	internal static string NormalizePreset(string? preset)
	{
		string p = (preset ?? string.Empty).Trim().ToLowerInvariant();
		if (p == "performance")
		{
			return "cool"; // legacy saved label
		}
		return IsPresetName(p) ? p : "custom";
	}

	/// <summary>
	/// Returns a free custom-profile name. Reserved built-in names are always
	/// prefixed, and an existing name gets a numeric suffix, so normalization
	/// can never drop or overwrite a user profile.
	/// </summary>
	internal static string UniqueCustomName(string? desired, IEnumerable<string>? taken)
	{
		string baseName = (desired ?? string.Empty).Trim();
		if (baseName.Length == 0)
		{
			baseName = "Custom";
		}
		if (IsBuiltinName(baseName))
		{
			baseName = "Custom " + baseName;
		}
		HashSet<string> used = new HashSet<string>(taken ?? Array.Empty<string>(), StringComparer.OrdinalIgnoreCase);
		if (!used.Contains(baseName))
		{
			return baseName;
		}
		for (int i = 2; i < 1000; i++)
		{
			string candidate = baseName + " " + i;
			if (!used.Contains(candidate))
			{
				return candidate;
			}
		}
		return baseName + " " + Guid.NewGuid().ToString("N").Substring(0, 6);
	}
}
