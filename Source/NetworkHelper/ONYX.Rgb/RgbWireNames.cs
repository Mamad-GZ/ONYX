namespace ONYX.Rgb;

public static class RgbWireNames
{
	public const string All = "all";

	public const string BrandAsus = "asus";

	public const string BrandGigabyte = "gigabyte";

	public const string BrandMsi = "msi";

	public const string BrandCorsair = "corsair";

	public const string BrandSapphire = "sapphire";

	public const string BrandEne = "ene";

	public const string BrandPatriot = "patriot";

	public const string BrandLianLi = "lianli";

	public const string BrandZotac = "zotac";

	public const string BrandAsRock = "asrock";

	public const string BrandXpg = "xpg";

	public static string Group(RgbGroup g)
	{
		return g switch
		{
			RgbGroup.Mb => "mb", 
			RgbGroup.Argb => "argb", 
			RgbGroup.Ram => "ram", 
			_ => "gpu", 
		};
	}

	public static bool TryGroup(string? s, out RgbGroup g)
	{
		switch (s)
		{
		case "mb":
			g = RgbGroup.Mb;
			return true;
		case "argb":
			g = RgbGroup.Argb;
			return true;
		case "ram":
			g = RgbGroup.Ram;
			return true;
		case "gpu":
			g = RgbGroup.Gpu;
			return true;
		default:
			g = RgbGroup.Mb;
			return false;
		}
	}

	public static string Fx(FreeFx fx)
	{
		return fx switch
		{
			FreeFx.Static => "static", 
			FreeFx.Breath => "breath", 
			FreeFx.Wave => "wave", 
			FreeFx.Cycle => "cycle", 
			FreeFx.Music => "music", 
			FreeFx.Fill => "fill", 
			FreeFx.SoftWave => "softwave", 
			FreeFx.Comet => "comet", 
			FreeFx.Twinkle => "twinkle", 
			FreeFx.Heartbeat => "heartbeat", 
			_ => "cycle", 
		};
	}

	public static bool TryFx(string? s, out FreeFx fx)
	{
		switch (s)
		{
		case "static":
			fx = FreeFx.Static;
			return true;
		case "breath":
			fx = FreeFx.Breath;
			return true;
		case "wave":
			fx = FreeFx.Wave;
			return true;
		case "cycle":
			fx = FreeFx.Cycle;
			return true;
		case "music":
			fx = FreeFx.Music;
			return true;
		case "fill":
			fx = FreeFx.Fill;
			return true;
		case "softwave":
			fx = FreeFx.SoftWave;
			return true;
		case "comet":
			fx = FreeFx.Comet;
			return true;
		case "twinkle":
			fx = FreeFx.Twinkle;
			return true;
		case "heartbeat":
			fx = FreeFx.Heartbeat;
			return true;
		default:
			fx = FreeFx.Static;
			return false;
		}
	}

	public static string Dir(FxDir d)
	{
		return d switch
		{
			FxDir.L => "l", 
			FxDir.R => "r", 
			FxDir.U => "u", 
			FxDir.D => "d", 
			_ => "", 
		};
	}

	public static string Style(PremStyle s)
	{
		return s switch
		{
			PremStyle.Grad => "grad", 
			PremStyle.Star => "star", 
			_ => "", 
		};
	}

	public static bool TryStyle(string? s, out PremStyle st)
	{
		if (s != null && (s == null || s.Length != 0))
		{
			if (!(s == "star"))
			{
				if (s == "grad")
				{
					st = PremStyle.Grad;
					return true;
				}
				st = PremStyle.Default;
				return false;
			}
			st = PremStyle.Star;
			return true;
		}
		st = PremStyle.Default;
		return true;
	}

	public static string Power(RgbPowerFx p)
	{
		return p switch
		{
			RgbPowerFx.Sweep => "sweep", 
			RgbPowerFx.Bloom => "bloom", 
			RgbPowerFx.Ignite => "ignite", 
			RgbPowerFx.Dark => "dark", 
			RgbPowerFx.Fade => "fade", 
			_ => "none", 
		};
	}

	public static bool TryPower(string? s, out RgbPowerFx p)
	{
		switch (s)
		{
		case "none":
			p = RgbPowerFx.None;
			return true;
		case "sweep":
			p = RgbPowerFx.Sweep;
			return true;
		case "bloom":
			p = RgbPowerFx.Bloom;
			return true;
		case "ignite":
			p = RgbPowerFx.Ignite;
			return true;
		case "dark":
			p = RgbPowerFx.Dark;
			return true;
		case "fade":
			p = RgbPowerFx.Fade;
			return true;
		default:
			p = RgbPowerFx.Ignite;
			return false;
		}
	}

	public static string Band(RgbBand b)
	{
		return b switch
		{
			RgbBand.Bass => "bass", 
			RgbBand.Mid => "mid", 
			RgbBand.Treble => "treble", 
			_ => "all", 
		};
	}

	public static bool TryBand(string? s, out RgbBand b)
	{
		switch (s)
		{
		case "all":
			b = RgbBand.All;
			return true;
		case "bass":
			b = RgbBand.Bass;
			return true;
		case "mid":
			b = RgbBand.Mid;
			return true;
		case "treble":
			b = RgbBand.Treble;
			return true;
		default:
			b = RgbBand.All;
			return false;
		}
	}

	public static bool TryDir(string? s, out FxDir d)
	{
		if (s == null || s.Length != 0)
		{
			switch (s)
			{
			case "l":
				d = FxDir.L;
				return true;
			case "r":
				d = FxDir.R;
				return true;
			case "u":
				d = FxDir.U;
				return true;
			case "d":
				d = FxDir.D;
				return true;
			default:
				d = FxDir.None;
				return false;
			}
		}
		d = FxDir.None;
		return true;
	}

	public static string Policy(RgbPolicy p)
	{
		return p switch
		{
			RgbPolicy.Animate => "animate", 
			RgbPolicy.HoldGame => "hold_game", 
			_ => "hold", 
		};
	}

	public static string BrandOf(RgbFamily f)
	{
		switch (f)
		{
		case RgbFamily.AuraUsb:
		case RgbFamily.AsusAuraGpu:
		case RgbFamily.AsusEneGpu:
			return "asus";
		case RgbFamily.Fusion2Usb:
		case RgbFamily.GigabyteGpu:
			return "gigabyte";
		case RgbFamily.MysticLight:
		case RgbFamily.MsiGpu:
		case RgbFamily.MsiEz120:
			return "msi";
		case RgbFamily.CorsairDram:
		case RgbFamily.CorsairCommanderCore:
			return "corsair";
		case RgbFamily.AsRockPolychromeUsb:
			return "asrock";
		case RgbFamily.EneDram:
			return "ene";
		case RgbFamily.PatriotDram:
			return "patriot";
		case RgbFamily.LianLiWireless:
		case RgbFamily.LianLiWired:
			return "lianli";
		case RgbFamily.ZotacGpu:
			return "zotac";
		case RgbFamily.S40G:
			return "xpg";
		case RgbFamily.KingstonFuryDram:
		case RgbFamily.CrucialDram:
			return "ene";
		case RgbFamily.AorusDram:
			return "gigabyte";
		case RgbFamily.LegacyCorsairDram:
			return "corsair";
		default:
			return "sapphire";
		}
	}
}
