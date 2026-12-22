using System;
using System.Collections.Generic;
using System.Linq;
using ONYX.Rgb;

namespace ONYX.NetworkHelper.Lighting.Drivers;

internal static class PatriotDram
{
	public const byte Address = 119;

	public const int Leds = 5;

	public const byte SteelFirst = 23;

	public const byte ViperFirst = 59;

	public static readonly byte[][] ViperEnter = new byte[3][]
	{
		new byte[4] { 255, 255, 255, 255 },
		new byte[4] { 1, 4, 0, 0 },
		new byte[4] { 3, 7, 0, 0 }
	};

	public static SmbusOp[] Frame(byte a, byte b, byte c, byte d)
	{
		return new SmbusOp[2]
		{
			SmbusOp.WriteByteData(a, b),
			SmbusOp.WriteByteData(c, d)
		};
	}

	public static SmbusOp[] Colour(byte reg, Rgb8 c)
	{
		return Frame(reg, c.R, c.G, c.B);
	}

	public static PatriotKind Gate(SmbiosInfo? smbios, out string reason)
	{
		IReadOnlyList<SmbiosMemory> readOnlyList = smbios?.Memory;
		if (readOnlyList == null || readOnlyList.Count == 0)
		{
			reason = "unknown";
			return PatriotKind.None;
		}
		if (!readOnlyList.Any(IsPatriotLooking))
		{
			reason = "no_patriot";
			return PatriotKind.None;
		}
		if (!readOnlyList.All((SmbiosMemory m) => m.MemoryType == 26))
		{
			reason = "not_ddr4";
			return PatriotKind.None;
		}
		List<string> source = readOnlyList.Select((SmbiosMemory m) => Trim(m.PartNumber)).ToList();
		PatriotKind kind;
		if (source.All((string p) => p.StartsWith("PVSR4", StringComparison.OrdinalIgnoreCase)))
		{
			kind = PatriotKind.Steel;
		}
		else
		{
			if (!source.All((string p) => p.StartsWith("PVR4", StringComparison.OrdinalIgnoreCase)))
			{
				reason = "mixed";
				return PatriotKind.None;
			}
			kind = PatriotKind.Viper;
		}
		if (!readOnlyList.All((SmbiosMemory m) => ManufacturerIsPatriot(m.Manufacturer) || (kind == PatriotKind.Steel && DramIdentity.IsUnknown(m.Manufacturer))))
		{
			reason = "manufacturer";
			return PatriotKind.None;
		}
		reason = "ok";
		return kind;
	}

	public static bool IsPatriotLooking(SmbiosMemory m)
	{
		if (!Trim(m.PartNumber).StartsWith("PV", StringComparison.OrdinalIgnoreCase))
		{
			return ManufacturerIsPatriot(m.Manufacturer);
		}
		return true;
	}

	public static bool IsRgbPart(string? part)
	{
		string text = Trim(part);
		if (!text.StartsWith("PVSR4", StringComparison.OrdinalIgnoreCase) && !text.StartsWith("PVR4", StringComparison.OrdinalIgnoreCase) && !text.StartsWith("PVVR5", StringComparison.OrdinalIgnoreCase) && !text.StartsWith("PVXR5", StringComparison.OrdinalIgnoreCase))
		{
			return text.StartsWith("PVER5", StringComparison.OrdinalIgnoreCase);
		}
		return true;
	}

	public static bool ManufacturerIsPatriot(string? raw)
	{
		if (string.IsNullOrWhiteSpace(raw))
		{
			return false;
		}
		string text = raw.Trim();
		if (text.Contains("patriot", StringComparison.OrdinalIgnoreCase))
		{
			return true;
		}
		if (text.StartsWith("0x", StringComparison.OrdinalIgnoreCase))
		{
			text = text.Substring(2);
		}
		if (string.Equals(text, "8502", StringComparison.OrdinalIgnoreCase) || string.Equals(text, "0502", StringComparison.OrdinalIgnoreCase))
		{
			return true;
		}
		if (!text.StartsWith("7F7F7F7F7F02", StringComparison.OrdinalIgnoreCase))
		{
			return false;
		}
		for (int i = 12; i < text.Length; i++)
		{
			if (text[i] != '0')
			{
				return false;
			}
		}
		return true;
	}

	public static string? SmbiosClass(SmbiosInfo? smbios)
	{
		IReadOnlyList<SmbiosMemory> readOnlyList = smbios?.Memory;
		if (readOnlyList == null || readOnlyList.Count == 0 || !readOnlyList.Any(IsPatriotLooking) || !readOnlyList.Any((SmbiosMemory m) => IsRgbPart(m.PartNumber)))
		{
			return null;
		}
		if (Gate(smbios, out string _) != PatriotKind.None)
		{
			return "patriot_ddr4";
		}
		if (!readOnlyList.All((SmbiosMemory m) => m.MemoryType == 34))
		{
			return "patriot_other";
		}
		return "patriot_ddr5";
	}

	private static string Trim(string? s)
	{
		return (s ?? "").Trim().Trim('\0').Trim();
	}
}
