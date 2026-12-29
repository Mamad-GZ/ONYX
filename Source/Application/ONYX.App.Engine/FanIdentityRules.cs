using System;
using System.Collections.Generic;
using System.Linq;

namespace ONYX.App.Engine;

/// <summary>
/// Pure presentation and identity rules for fan rows. Hardware type tokens
/// ("SuperIO", "GpuNvidia", ...) are controller metadata, never part of a fan
/// title. A stable key lets calibration, renames and hidden state survive a
/// restart even if enumeration order changes.
/// </summary>
internal static class FanIdentityRules
{
	private static readonly string[] TypePrefixes =
	{
		"SuperIO", "Motherboard", "GpuNvidia", "GpuAmd", "GpuIntel",
		"EmbeddedController", "LpcIO", "Hardware", "Controller"
	};

	internal static string VendorToken(string vendorOrGroup)
	{
		string text = (vendorOrGroup ?? string.Empty).ToUpperInvariant();
		if (text.Contains("NVIDIA"))
		{
			return "nvidia";
		}
		if (text.Contains("AMD"))
		{
			return "amd";
		}
		if (text.Contains("INTEL"))
		{
			return "intel";
		}
		return "";
	}

	internal static string VendorLabel(string hardwareType)
	{
		string t = (hardwareType ?? string.Empty).ToUpperInvariant();
		if (t.Contains("NVIDIA"))
		{
			return "NVIDIA";
		}
		if (t.Contains("AMD"))
		{
			return "AMD";
		}
		if (t.Contains("INTEL"))
		{
			return "Intel";
		}
		if (t.Contains("MOTHERBOARD") || t.Contains("SUPERIO") || t.Contains("LPC"))
		{
			return "Motherboard";
		}
		return "";
	}

	/// <summary>
	/// Removes hardware-type prefixes and normalizes vendor tokens so a
	/// controller reads "Nuvoton NCT6798D" or "NVIDIA GeForce RTX 4090"
	/// instead of "SuperIO Nuvoton NCT6798D" / "GpuNvidia NVIDIA ...".
	/// </summary>
	internal static string CleanHardwareName(string hardwareType, string hardwareName)
	{
		string name = (hardwareName ?? string.Empty).Trim();
		string type = (hardwareType ?? string.Empty).Trim();
		List<string> prefixes = new List<string> { type };
		prefixes.AddRange(TypePrefixes);
		bool changed = true;
		while (changed && name.Length > 0)
		{
			changed = false;
			foreach (string prefix in prefixes)
			{
				if (prefix.Length > 0 && name.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
				{
					name = name.Substring(prefix.Length).Trim(' ', '-', ':', '|', '_');
					changed = true;
				}
			}
		}
		name = name.Replace("GpuNvidia", "NVIDIA", StringComparison.OrdinalIgnoreCase)
			.Replace("GpuAmd", "AMD", StringComparison.OrdinalIgnoreCase)
			.Replace("GpuIntel", "Intel", StringComparison.OrdinalIgnoreCase);
		name = string.Join(' ', name.Split(' ', StringSplitOptions.RemoveEmptyEntries));
		return name.Length > 0 ? name : VendorLabel(hardwareType);
	}

	/// <summary>Secondary header label shown on the card (for example "CPU Fan").</summary>
	internal static string DisplayGroup(string hardwareType, string sensorName)
	{
		string name = (sensorName ?? string.Empty).Trim();
		foreach (string prefix in TypePrefixes)
		{
			if (name.StartsWith(prefix + " ", StringComparison.OrdinalIgnoreCase))
			{
				name = name.Substring(prefix.Length).Trim();
			}
		}
		return name.Length > 0 ? name : VendorLabel(hardwareType);
	}

	/// <summary>Human GPU fan title with readable spacing and no duplicated model.</summary>
	internal static string GpuTitle(string gpuModel, string sensorName, int ordinal)
	{
		string model = CleanHardwareName("GpuNvidia", gpuModel);
		string sensor = (sensorName ?? string.Empty).Trim();
		if (sensor.Length == 0 || sensor.Equals(model, StringComparison.OrdinalIgnoreCase))
		{
			sensor = "Fan " + Math.Max(1, ordinal);
		}
		return model.Length > 0 ? model + " \u00B7 " + sensor : sensor;
    }

	/// <summary>
	/// Stable per-channel identity used for calibration, renames and hidden
	/// state. It deliberately excludes the runtime "lhm:fN" ordinal.
	/// </summary>
	internal static string StableKey(string controller, string group, int index, bool gpu)
	{
		string kind = gpu ? "gpu" : "mb";
		string c = (controller ?? string.Empty).Trim().ToLowerInvariant();
		string g = (group ?? string.Empty).Trim().ToLowerInvariant();
		return kind + "|" + c + "|" + g + "|" + index;
	}
}
