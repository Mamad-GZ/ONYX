using System;
using System.Collections.Generic;

namespace ONYX.Rgb;

public static class RgbCatalog
{
	private static readonly PremiumDef[] Defs = new PremiumDef[24]
	{
		new PremiumDef("poison", "Poison", "drip", new string[2] { "#2bff1c", "#e4ff00" }, "lrud", FxDir.D, Fresh: false, "poison_g"),
		new PremiumDef("candy", "Cotton Candy", "candy_s", new string[2] { "#ff6fd8", "#6fd6ff" }, "lrud", FxDir.R, Fresh: false, "candy_g", PremStyle.Grad),
		new PremiumDef("onyx", "ONYX", "embers", new string[3] { "#6734ff", "#ff7a1a", "#ffd23f" }, "lrud", FxDir.U, Fresh: false, "onyx_g"),
		new PremiumDef("cyber", "Cyberpunk", "cyber_s", new string[3] { "#fcee0a", "#00f0ff", "#ff2a6d" }, "lrud", FxDir.R, Fresh: false, "cyber_g"),
		new PremiumDef("vapor", "Vaporwave", "vapor_s", new string[3] { "#ff71ce", "#b967ff", "#01cdfe" }, "lrud", FxDir.R, Fresh: false, "vapor_g", PremStyle.Grad),
		new PremiumDef("aurora", "Aurora", "aurora_s", new string[3] { "#3dffa2", "#00d4c8", "#8a5cff" }, "lr", FxDir.R, Fresh: false, "aurora_g", PremStyle.Grad),
		new PremiumDef("lava", "Lava", "lava_s", new string[3] { "#ff1e00", "#ff6a00", "#ffb000" }, "ud", FxDir.U, Fresh: false, "fire", PremStyle.Grad),
		new PremiumDef("ocean", "Ocean", "ocean_s", new string[3] { "#0038ff", "#00b4ff", "#3dffe0" }, "lrud", FxDir.R, Fresh: false, "ocean_g", PremStyle.Grad),
		new PremiumDef("nebula", "Nebula", "stars", new string[3] { "#7b2cff", "#ff3cac", "#2b86ff" }, "lrud", FxDir.R, Fresh: false, "nebula_g"),
		new PremiumDef("ice", "Ice", "sparkle", new string[3] { "#f2feff", "#7fd8ff", "#2f7bff" }, "", FxDir.None, Fresh: false, "ice_g"),
		new PremiumDef("sunset", "Sunset", "sunset_s", new string[3] { "#ffb347", "#ff5e62", "#6a3cff" }, "lrud", FxDir.D, Fresh: false, "sunset_g", PremStyle.Grad),
		new PremiumDef("isfahan", "Isfahan", "isfahan_s", new string[3] { "#18d2c3", "#1f4fff", "#ffc933" }, "lr", FxDir.R, Fresh: false, "isfahan_g", PremStyle.Grad),
		new PremiumDef("chase", "Chase", "chase_s", new string[2] { "#ffd23f", "#ff5a00" }, "lrud", FxDir.D, Fresh: false, "chase_g"),
		new PremiumDef("siren", "Siren", "siren_s", new string[2] { "#ff1e3c", "#2b6bff" }, "", FxDir.None, Fresh: false, "siren_g"),
		new PremiumDef("beat", "Heartbeat", "beat_s", new string[2] { "#ff2e63", "#7a0a2a" }, "", FxDir.None, Fresh: false, "beat", PremStyle.Grad),
		new PremiumDef("spin", "Spin", "spin", new string[2] { "#00e5ff", "#6a3cff" }, "lr", FxDir.R, Fresh: false, "spin_g"),
		new PremiumDef("sakura", "Sakura", "sakura", new string[3] { "#3a0f22", "#ff8fab", "#ffd1dc" }, "ud", FxDir.D, Fresh: false, "sakura_g"),
		new PremiumDef("lagoon", "Lagoon", "lagoon_s", new string[3] { "#0a3d62", "#1fb5d3", "#c8fbff" }, "", FxDir.None, Fresh: false, "water", PremStyle.Grad),
		new PremiumDef("darkmatter", "Dark Matter", "darkmatter_s", new string[2] { "#6a0dad", "#ff4fb0" }, "lrud", FxDir.R, Fresh: false, "dark", PremStyle.Grad),
		new PremiumDef("blizzard", "Blizzard", "snow", new string[3] { "#ffffff", "#9fd3ff", "#1d4f8f" }, "lrud", FxDir.D, Fresh: false, "blizzard_g"),
		new PremiumDef("storm", "Neon Storm", "storm_s", new string[4] { "#00e5ff", "#ff2e97", "#7b2ff7", "#e6f7ff" }, "", FxDir.None, Fresh: false, "storm_g"),
		new PremiumDef("maelstrom", "Maelstrom", "maelstrom_s", new string[3] { "#00b4d8", "#023e8a", "#90e0ef" }, "lr", FxDir.R, Fresh: false, "maelstrom_g", PremStyle.Grad),
		new PremiumDef("bloom", "Galaxy Bloom", "bloom_s", new string[3] { "#7b2ff7", "#ff4fb0", "#3a86ff" }, "", FxDir.None, Fresh: false, "bloom", PremStyle.Grad),
		new PremiumDef("duotone", "Duotone", "duotone_s", new string[2] { "#ff2e97", "#00e5ff" }, "lr", FxDir.R, Fresh: false, "duotone_g", PremStyle.Grad)
	};

	private static readonly string[] Free = new string[10] { "static", "breath", "wave", "cycle", "music", "fill", "softwave", "comet", "twinkle", "heartbeat" };

	public static IReadOnlyList<PremiumDef> Premium { get; } = Array.AsReadOnly(Defs);

	public static IReadOnlySet<string> GainedDirs { get; } = new HashSet<string>(StringComparer.Ordinal) { "cyber" };

	public static IReadOnlySet<string> RamOwnMotions { get; } = new HashSet<string>(StringComparer.Ordinal)
	{
		"drip", "embers", "stars", "sparkle", "fire", "sakura", "water", "dark", "snow", "storm_s",
		"storm_g", "lava_s", "lagoon_s", "darkmatter_s", "bloom_s", "candy_s", "cyber_s", "vapor_s", "aurora_s", "ocean_s",
		"sunset_s", "isfahan_s", "chase_s", "maelstrom_s", "duotone_s"
	};

	public static IReadOnlyList<string> FreeFxIds { get; } = Array.AsReadOnly(Free);

	public static PremiumDef? ById(string id)
	{
		PremiumDef[] defs = Defs;
		foreach (PremiumDef premiumDef in defs)
		{
			if (string.Equals(premiumDef.Id, id, StringComparison.Ordinal))
			{
				return premiumDef;
			}
		}
		return null;
	}

	public static bool IsPremiumId(string? id)
	{
		if (id != null)
		{
			return (object)ById(id) != null;
		}
		return false;
	}

	public static bool DirAllowed(string premId, FxDir d)
	{
		PremiumDef premiumDef = ById(premId);
		if ((object)premiumDef != null)
		{
			return DirAllowed(premiumDef, d);
		}
		return false;
	}

	public static bool DirAllowed(PremiumDef def, FxDir d)
	{
		if (d == FxDir.None)
		{
			return def.Dirs.Length == 0;
		}
		string text = RgbWireNames.Dir(d);
		if (text.Length == 1)
		{
			return def.Dirs.Contains(text[0]);
		}
		return false;
	}
}
