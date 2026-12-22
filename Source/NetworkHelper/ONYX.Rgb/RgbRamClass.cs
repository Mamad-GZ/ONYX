using System;

namespace ONYX.Rgb;

public static class RgbRamClass
{
	public const string None = "none";

	public const string Unknown = "unknown";

	public const string Unidentified = "unidentified";

	private static readonly string[] SupportedSet = new string[21]
	{
		"corsair_ddr4", "corsair_ddr5", "gskill_ddr4", "teamgroup_ddr4", "ene_ddr4", "gskill_ddr5", "teamgroup_ddr5", "vcolor_ddr5", "ene_ddr5", "patriot_ddr4",
		"klevv_ddr4", "klevv_ddr5", "kingmax_archon_ddr5", "ocpc_x3_ddr4", "ene_candidate_ddr4", "ene_candidate_ddr5", "geil_candidate_ddr5", "kingston_fury_ddr4", "kingston_fury_ddr5", "crucial_ballistix_ddr4",
		"gigabyte_aorus_ddr4"
	};

	private static readonly string[] Brands = new string[15]
	{
		"corsair", "gskill", "teamgroup", "vcolor", "ene", "patriot", "klevv", "geil", "kingmax", "adata",
		"ocpc", "kingston", "crucial", "gigabyte", "hyperx"
	};

	public static bool Supported(string? cls)
	{
		if (cls != null)
		{
			return Array.IndexOf(SupportedSet, cls) >= 0;
		}
		return false;
	}

	public static bool DiagnosticOnly(string? cls)
	{
		if (cls == "adata_lancer_ddr5" || cls == "corsair_legacy_ddr4")
		{
			return true;
		}
		return false;
	}

	public static bool KnownBrand(string? cls)
	{
		return Brand(cls) != null;
	}

	public static string Display(string? cls)
	{
		return Brand(cls) switch
		{
			"corsair" => "Corsair", 
			"gskill" => "G.Skill", 
			"teamgroup" => "TeamGroup", 
			"vcolor" => "V-Color", 
			"patriot" => "Patriot", 
			"klevv" => "KLEVV", 
			"geil" => "GeIL", 
			"kingmax" => "KINGMAX", 
			"adata" => "ADATA XPG", 
			"ocpc" => "OCPC", 
			"kingston" => "Kingston FURY", 
			"crucial" => "Crucial", 
			"gigabyte" => "AORUS", 
			"hyperx" => "HyperX", 
			_ => "", 
		};
	}

	private static string? Brand(string? cls)
	{
		if (cls == null)
		{
			return null;
		}
		int num = cls.IndexOf('_');
		if (num <= 0)
		{
			return null;
		}
		string text = cls.Substring(0, num);
		if (Array.IndexOf(Brands, text) < 0)
		{
			return null;
		}
		return text;
	}
}
