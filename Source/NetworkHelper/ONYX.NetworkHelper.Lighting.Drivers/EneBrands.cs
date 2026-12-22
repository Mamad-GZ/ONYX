using System;
using ONYX.Rgb;

namespace ONYX.NetworkHelper.Lighting.Drivers;

internal static class EneBrands
{
	public static EneBrand Of(SmbiosMemory? m)
	{
		if (DramIdentity.KingmaxArchonCandidate(m))
		{
			return EneBrand.Kingmax;
		}
		if (string.Equals(m?.PartNumber?.Trim(), "HZH2MH4-S28", StringComparison.OrdinalIgnoreCase))
		{
			return EneBrand.None;
		}
		if (KlevvDramModels.Recognized(m))
		{
			return EneBrand.Klevv;
		}
		if (KlevvDramModels.IsCrasV(m?.PartNumber) || KlevvDramModels.IsCrasX(m?.PartNumber))
		{
			return EneBrand.None;
		}
		string text = m?.Manufacturer;
		if (string.IsNullOrWhiteSpace(text))
		{
			if (!PartLooksGSkill(m?.PartNumber))
			{
				return EneBrand.None;
			}
			return EneBrand.GSkill;
		}
		string text2 = DramIdentity.Normalize(text);
		if (text2.Contains("gskill", StringComparison.Ordinal))
		{
			return EneBrand.GSkill;
		}
		if (text2.Contains("teamgroup", StringComparison.Ordinal))
		{
			return EneBrand.TeamGroup;
		}
		if (text2.Contains("vcolor", StringComparison.Ordinal))
		{
			return EneBrand.VColor;
		}
		string text3 = text.Trim();
		if (text3.StartsWith("0x", StringComparison.OrdinalIgnoreCase))
		{
			text3 = text3.Substring(2);
		}
		if (Jep106(text3, "04CD", "7F7F7F7FCD"))
		{
			return EneBrand.GSkill;
		}
		if (Jep106(text3, "04EF", "7F7F7F7FEF"))
		{
			return EneBrand.TeamGroup;
		}
		if (!IsUnknownVendor(text2) || !PartLooksGSkill(m.PartNumber))
		{
			return EneBrand.None;
		}
		return EneBrand.GSkill;
	}

	internal static bool PartLooksGSkill(string? part)
	{
		string text = part?.Trim() ?? "";
		if (text.Length < 7 || (text[0] != 'F' && text[0] != 'f') || (text[1] != '4' && text[1] != '5') || text[2] != '-')
		{
			return false;
		}
		for (int i = 3; i < 7; i++)
		{
			char c = text[i];
			if ((c < '0' || c > '9') ? true : false)
			{
				return false;
			}
		}
		return true;
	}

	internal static bool IsUnknownVendor(string norm)
	{
		return DramIdentity.IsUnknown(norm);
	}

	private static bool Jep106(string s, string shortForm, string longForm)
	{
		if (string.Equals(s, shortForm, StringComparison.OrdinalIgnoreCase))
		{
			return true;
		}
		if (!s.StartsWith(longForm, StringComparison.OrdinalIgnoreCase))
		{
			return false;
		}
		for (int i = longForm.Length; i < s.Length; i++)
		{
			if (s[i] != '0')
			{
				return false;
			}
		}
		return true;
	}

	public static string Display(EneBrand b)
	{
		return b switch
		{
			EneBrand.GSkill => "G.Skill", 
			EneBrand.TeamGroup => "TeamGroup", 
			EneBrand.VColor => "V-Color", 
			EneBrand.Klevv => "KLEVV", 
			EneBrand.Kingmax => "KINGMAX", 
			_ => "", 
		};
	}

	public static string Wire(EneBrand b)
	{
		return b switch
		{
			EneBrand.GSkill => "gskill", 
			EneBrand.TeamGroup => "teamgroup", 
			EneBrand.VColor => "vcolor", 
			EneBrand.Klevv => "klevv", 
			EneBrand.Kingmax => "kingmax", 
			_ => "", 
		};
	}
}
