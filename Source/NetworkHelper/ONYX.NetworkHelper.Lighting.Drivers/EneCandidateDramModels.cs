using System;
using System.Collections.Generic;
using System.Linq;
using ONYX.Rgb;

namespace ONYX.NetworkHelper.Lighting.Drivers;

internal static class EneCandidateDramModels
{
	internal sealed record Model(string Vendor, string Part, int Generation, string Display)
	{
		internal bool GeilFieldCohort => Vendor == "geil";

		internal string Class
		{
			get
			{
				if (!(Vendor == "ocpc"))
				{
					if (!GeilFieldCohort)
					{
						return "ene_candidate_ddr" + Generation;
					}
					return "geil_candidate_ddr5";
				}
				return "ocpc_x3_ddr4";
			}
		}
	}

	internal const string GeilPart = "CL40-40-40 D5-4800";

	internal const string GeilBoard = "PRIME H610M-A WIFI";

	private static readonly Model GeilFieldModel = new Model("geil", "CL40-40-40 D5-4800", 5, "GeIL");

	internal static readonly Model[] Models = new Model[13]
	{
		new Model("ocpc", "MMX3A2K16GD436C18", 4, "OCPC X3 RGB"),
		new Model("lexar", "LD4EU008G-H3866GWA", 4, "Lexar RGB"),
		new Model("lexar", "LD4EU008G-H4000GWA", 4, "Lexar RGB"),
		new Model("lexar", "LD5U16G60C30BG", 5, "Lexar RGB"),
		new Model("oloy", "D4U1632160B", 4, "OLOy RGB"),
		new Model("oloy", "D5U1652382B-K88", 5, "OLOy RGB"),
		new Model("addlink", "AG16B64C38X5U", 5, "Addlink RGB"),
		new Model("addlink", "AG16GB56C40X5U", 5, "Addlink RGB"),
		new Model("biwin", "B5DW100326030ER2G-CB001", 5, "Biwin RGB"),
		new Model("juhor", "JHE6400U3216JGRGB", 5, "JUHOR RGB"),
		new Model("juhor", "JHD3600U1816JGRGB", 4, "JUHOR RGB"),
		new Model("thermaltake", "RG34D516GX2-6400C36B", 5, "Thermaltake RGB"),
		new Model("thermaltake", "RG33D516GX2-6000C36B", 5, "Thermaltake RGB")
	};

	private static string Vendor(string? value)
	{
		string text = DramIdentity.Normalize(value);
		return text switch
		{
			"lexarcolimited" => "lexar", 
			"oloytechnology" => "oloy", 
			"biwinstorage" => "biwin", 
			"thermaltaketechnologycoltd" => "thermaltake", 
			_ => text, 
		};
	}

	internal static bool TryPopulation(SmbiosInfo? smbios, out Model model)
	{
		model = null;
		IReadOnlyList<SmbiosMemory> readOnlyList = smbios?.Memory;
		if (readOnlyList != null)
		{
			int count = readOnlyList.Count;
			if (count >= 1 && count <= 4)
			{
				if (readOnlyList.Count == 2 && DramIdentity.Normalize(smbios.BoardManufacturer) == "asustekcomputerinc" && string.Equals(smbios.BoardProduct?.Trim(), "PRIME H610M-A WIFI", StringComparison.OrdinalIgnoreCase) && readOnlyList.All((SmbiosMemory m) => DramIdentity.IsGeilManufacturer(m.Manufacturer) && m.MemoryType == 34 && m.FormFactor == 9 && string.Equals(m.PartNumber?.Trim(), "CL40-40-40 D5-4800", StringComparison.OrdinalIgnoreCase)))
				{
					model = GeilFieldModel;
					return true;
				}
				Model[] models = Models;
				foreach (Model row in models)
				{
					if (readOnlyList.All((SmbiosMemory m) => m.FormFactor == 9 && m.MemoryType == ((row.Generation == 4) ? 26 : 34) && Vendor(m.Manufacturer) == row.Vendor && string.Equals(m.PartNumber?.Trim(), row.Part, StringComparison.OrdinalIgnoreCase)))
					{
						model = row;
						return true;
					}
				}
				return false;
			}
		}
		return false;
	}
}
