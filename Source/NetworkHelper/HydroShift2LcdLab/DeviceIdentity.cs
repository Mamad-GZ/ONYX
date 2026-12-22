using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;

namespace ONYX.HydroShift2LcdLab;

public static class DeviceIdentity
{
	private static readonly Regex UsbIdentity = new Regex("^USB\\\\VID_([0-9A-F]{4})&PID_([0-9A-F]{4})(?=&|\\\\|$)", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

	private static readonly Regex Mi = new Regex("&MI_([0-9A-F]{2})(?=&|\\\\|$)", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

	public static bool TryParse(string identity, out ushort vendor, out ushort product, out int? interfaceNumber)
	{
		vendor = (product = 0);
		interfaceNumber = null;
		if (string.IsNullOrEmpty(identity))
		{
			return false;
		}
		Match match = UsbIdentity.Match(identity);
		if (!match.Success)
		{
			return false;
		}
		vendor = Convert.ToUInt16(match.Groups[1].Value, 16);
		product = Convert.ToUInt16(match.Groups[2].Value, 16);
		string[] array = identity.Split('\\');
		if ((array.Length != 2 && array.Length != 3) || (array.Length == 3 && array[2].Length == 0))
		{
			return false;
		}
		string text = array[1];
		string[] source = text.Split('&');
		HashSet<string> hashSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		foreach (string item in source.Skip(2))
		{
			if (!Regex.IsMatch(item, "^(REV_[0-9A-F]{4}|MI_[0-9A-F]{2})$", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant) || !hashSet.Add(item.Substring(0, item.IndexOf('_'))))
			{
				return false;
			}
		}
		Match match2 = Mi.Match(text);
		if (match2.Success)
		{
			interfaceNumber = Convert.ToInt32(match2.Groups[1].Value, 16);
		}
		return true;
	}

	public static bool IsSupportedLcd(ushort vendor, ushort product)
	{
		if (vendor == 7358)
		{
			return product == 40993;
		}
		return false;
	}

	public static bool IsDiagnosticDesktop(ushort vendor, ushort product)
	{
		if (vendor == 6790)
		{
			return product == 44320;
		}
		return false;
	}

	public static bool IsExactInterfacePath(string path, string instance, Guid registeredGuid)
	{
		if (path == null || instance == null || !path.StartsWith("\\\\?\\", StringComparison.Ordinal))
		{
			return false;
		}
		string[] array = path.Substring(4).Split('#');
		string[] array2 = instance.Split('\\');
		if (array.Length == 4 && array2.Length == 3 && string.Equals(array[0], array2[0], StringComparison.OrdinalIgnoreCase) && string.Equals(array[1], array2[1], StringComparison.OrdinalIgnoreCase) && string.Equals(array[2], array2[2], StringComparison.OrdinalIgnoreCase) && Guid.TryParse(array[3], out var result))
		{
			return result == registeredGuid;
		}
		return false;
	}

	public static string Fingerprint(string value)
	{
		using SHA256 sHA = SHA256.Create();
		return string.Concat(from x in sHA.ComputeHash(Encoding.UTF8.GetBytes(value.ToUpperInvariant())).Take(12)
			select x.ToString("x2"));
	}

	public static bool IsConflictingWriter(string name)
	{
		string text = new string((name ?? "").Where(char.IsLetterOrDigit).ToArray()).ToLowerInvariant();
		if (!text.Contains("lconnect") && !text.Contains("lianli") && !text.Contains("onyx") && !text.Contains("openrgb") && !text.Contains("signalrgb") && !IsFanControlExecutable(name))
		{
			return text.Contains("hydroshift2lcdlab");
		}
		return true;
	}

	public static bool IsRelevantInventoryName(string name)
	{
		if (!IsConflictingWriter(name))
		{
			return IsKnownMotherboardCoolingService(name);
		}
		return true;
	}

	public static bool IsKnownMotherboardCoolingService(string name)
	{
		if (!(new string((name ?? "").Where(char.IsLetterOrDigit).ToArray()).ToLowerInvariant() == "asusfancontrolservice"))
		{
			return string.Equals(ExecutableBasename(name), "AsusFanControlService.exe", StringComparison.OrdinalIgnoreCase);
		}
		return true;
	}

	internal static bool IsFanControlExecutable(string name)
	{
		string text = (name ?? "").Trim();
		if (string.Equals(text, "FanControl", StringComparison.OrdinalIgnoreCase) || string.Equals(text, "FanControl.exe", StringComparison.OrdinalIgnoreCase))
		{
			return true;
		}
		return string.Equals(ExecutableBasename(text), "FanControl.exe", StringComparison.OrdinalIgnoreCase);
	}

	private static string ExecutableBasename(string name)
	{
		Match match = Regex.Match((name ?? "").Trim(), "^(?:\"(?<image>[^\"]+)\"|(?<image>.*?\\.exe))(?=\\s|$)", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
		if (!match.Success)
		{
			return "";
		}
		string value = match.Groups["image"].Value;
		return value.Substring(Math.Max(value.LastIndexOf('\\'), value.LastIndexOf('/')) + 1);
	}
}
