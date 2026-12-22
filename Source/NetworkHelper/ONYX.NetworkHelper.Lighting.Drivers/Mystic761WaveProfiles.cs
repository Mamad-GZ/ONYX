using System;
using System.Collections.Generic;
using System.Linq;

namespace ONYX.NetworkHelper.Lighting.Drivers;

internal static class Mystic761WaveProfiles
{
	private const string SpecRoot = "https://www.msi.com/Motherboard/";

	private static readonly IReadOnlyDictionary<string, Mystic761WaveProfile> ByName = All.ToDictionary((Mystic761WaveProfile p) => p.DmiName, StringComparer.Ordinal);

	internal static IReadOnlyList<Mystic761WaveProfile> All { get; } = Array.AsReadOnly(new Mystic761WaveProfile[18]
	{
		Profile("PRO B850-P WIFI", "7e56", "pro_b850_p_wifi", Mystic761FourthHeader.Jrgb1, null, "PRO-B850-P-WIFI", "https://download.msi.com/archive/mnu_exe/mb/PROB850-PWIFI_English.pdf"),
		Profile("B850 GAMING PLUS WIFI", "7e56", "b850_gaming_plus_wifi", Mystic761FourthHeader.Jaf, "JAF_1", "B850-GAMING-PLUS-WIFI"),
		Profile("B850 GAMING PLUS WIFI PZ", "7e75", "b850_gaming_plus_wifi_pz", Mystic761FourthHeader.Jaf, "JAF_1", "B850-GAMING-PLUS-WIFI-PZ"),
		Profile("MAG B850 TOMAHAWK MAX WIFI", "7e62", "mag_b850_tomahawk_max_wifi", Mystic761FourthHeader.Jaf, "JAF_2", "MAG-B850-TOMAHAWK-MAX-WIFI"),
		Profile("MPG B850 EDGE TI WIFI", "7e62", "mpg_b850_edge_ti_wifi", Mystic761FourthHeader.Jaf, "JAF_2", "MPG-B850-EDGE-TI-WIFI"),
		Profile("MAG B850M MORTAR WIFI", "7e61", "mag_b850m_mortar_wifi", Mystic761FourthHeader.Jaf, "JAF_1", "MAG-B850M-MORTAR-WIFI"),
		Profile("B850M GAMING PLUS WIFI", "7e66", "b850m_gaming_plus_wifi", Mystic761FourthHeader.Jaf, "JAF_1", "B850M-GAMING-PLUS-WIFI"),
		Profile("PRO B850M-A WIFI", "7e66", "pro_b850m_a_wifi", Mystic761FourthHeader.Jrgb1, null, "PRO-B850M-A-WIFI", "https://download-2.msi.com/archive/mnu_exe/mb/PROB850M-AWIFI_PROB850M-A_English.pdf"),
		Profile("MAG X870 TOMAHAWK WIFI", "7e51", "mag_x870_tomahawk_wifi", Mystic761FourthHeader.Jaf, "JAF_2", "MAG-X870-TOMAHAWK-WIFI"),
		Profile("X870 GAMING PLUS WIFI", "7e47", "x870_gaming_plus_wifi", Mystic761FourthHeader.Jaf, "JAF_1", "X870-GAMING-PLUS-WIFI"),
		Profile("PRO X870-P WIFI", "7e47", "pro_x870_p_wifi", Mystic761FourthHeader.Jaf, "JAF_1", "PRO-X870-P-WIFI"),
		Profile("MPG X870E CARBON WIFI", "7e49", "mpg_x870e_carbon_wifi", Mystic761FourthHeader.Jaf, "JAF_2", "MPG-X870E-CARBON-WIFI"),
		Profile("MPG X870E EDGE TI WIFI", "7e59", "mpg_x870e_edge_ti_wifi", Mystic761FourthHeader.Jaf, "JAF_2", "MPG-X870E-EDGE-TI-WIFI"),
		Profile("MAG X870E TOMAHAWK WIFI", "7e59", "mag_x870e_tomahawk_wifi", Mystic761FourthHeader.Jaf, "JAF_2", "MAG-X870E-TOMAHAWK-WIFI"),
		Profile("MAG Z890 TOMAHAWK WIFI", "7e32", "mag_z890_tomahawk_wifi", Mystic761FourthHeader.Jaf, "JAF_2", "MAG-Z890-TOMAHAWK-WIFI"),
		Profile("Z890 GAMING PLUS WIFI", "7e34", "z890_gaming_plus_wifi", Mystic761FourthHeader.Jaf, "JAF_1", "Z890-GAMING-PLUS-WIFI", "https://download.msi.com/archive/mnu_exe/mb/Z890GAMINGPLUSWIFI_English.pdf"),
		Profile("PRO Z890-P WIFI", "7e34", "pro_z890_p_wifi", Mystic761FourthHeader.Jaf, "JAF_1", "PRO-Z890-P-WIFI"),
		Profile("MEG Z890 UNIFY-X", "7e20", "meg_z890_unify_x", Mystic761FourthHeader.Jaf, "JAF_2", "MEG-Z890-UNIFY-X")
	});

	internal static Mystic761WaveProfile? FindExact(string? dmiName)
	{
		if (dmiName == null || !ByName.TryGetValue(dmiName, out Mystic761WaveProfile value))
		{
			return null;
		}
		return value;
	}

	private static Mystic761WaveProfile Profile(string model, string ms, string key, Mystic761FourthHeader fourth, string? jafName, string product, string? manual = null)
	{
		return new Mystic761WaveProfile("MSI " + model + " (MS-" + ms.ToUpperInvariant() + ")", ms, key, 3, fourth, jafName, "https://www.msi.com/Motherboard/" + product + "/Specification", manual);
	}
}
