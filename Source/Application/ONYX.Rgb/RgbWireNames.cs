using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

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
			RgbGroup.Mb => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JH(), 
			RgbGroup.Argb => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Jh(), 
			RgbGroup.Ram => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JI(), 
			_ => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ji(), 
		};
	}

	public static bool TryGroup(string? s, out RgbGroup g)
	{
		if (!(s == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JH()))
		{
			if (!(s == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Jh()))
			{
				if (!(s == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JI()))
				{
					if (s == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ji())
					{
						g = RgbGroup.Gpu;
						return true;
					}
					g = RgbGroup.Mb;
					return false;
				}
				g = RgbGroup.Ram;
				return true;
			}
			g = RgbGroup.Argb;
			return true;
		}
		g = RgbGroup.Mb;
		return true;
	}

	public static string Fx(FreeFx fx)
	{
		return fx switch
		{
			FreeFx.Static => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.HT(), 
			FreeFx.Breath => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ht(), 
			FreeFx.Wave => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.HU(), 
			FreeFx.Cycle => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Hu(), 
			FreeFx.Music => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.HV(), 
			FreeFx.Fill => "fill", 
			FreeFx.SoftWave => "softwave", 
			FreeFx.Comet => "comet", 
			FreeFx.Twinkle => "twinkle", 
			FreeFx.Heartbeat => "heartbeat", 
			_ => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Hu(), 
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
			FxDir.L => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kS(), 
			FxDir.R => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ks(), 
			FxDir.U => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kT(), 
			FxDir.D => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kt(), 
			_ => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), 
		};
	}

	public static string Style(PremStyle s)
	{
		return s switch
		{
			PremStyle.Grad => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kU(), 
			PremStyle.Star => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ku(), 
			_ => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), 
		};
	}

	public static bool TryStyle(string? s, out PremStyle st)
	{
		if (s != null && (s == null || s.Length != 0))
		{
			if (!(s == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ku()))
			{
				if (s == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kU())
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
			RgbPowerFx.Sweep => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kV(), 
			RgbPowerFx.Bloom => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.HP(), 
			RgbPowerFx.Ignite => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kv(), 
			RgbPowerFx.Dark => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.HE(), 
			RgbPowerFx.Fade => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kW(), 
			_ => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kw(), 
		};
	}

	public static bool TryPower(string? s, out RgbPowerFx p)
	{
		if (!(s == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kw()))
		{
			if (!(s == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kV()))
			{
				if (!(s == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.HP()))
				{
					if (!(s == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kv()))
					{
						if (!(s == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.HE()))
						{
							if (s == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kW())
							{
								p = RgbPowerFx.Fade;
								return true;
							}
							p = RgbPowerFx.Ignite;
							return false;
						}
						p = RgbPowerFx.Dark;
						return true;
					}
					p = RgbPowerFx.Ignite;
					return true;
				}
				p = RgbPowerFx.Bloom;
				return true;
			}
			p = RgbPowerFx.Sweep;
			return true;
		}
		p = RgbPowerFx.None;
		return true;
	}

	public static string Band(RgbBand b)
	{
		return b switch
		{
			RgbBand.Bass => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kX(), 
			RgbBand.Mid => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kx(), 
			RgbBand.Treble => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kY(), 
			_ => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.KE(), 
		};
	}

	public static bool TryBand(string? s, out RgbBand b)
	{
		if (!(s == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.KE()))
		{
			if (!(s == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kX()))
			{
				if (!(s == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kx()))
				{
					if (s == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kY())
					{
						b = RgbBand.Treble;
						return true;
					}
					b = RgbBand.All;
					return false;
				}
				b = RgbBand.Mid;
				return true;
			}
			b = RgbBand.Bass;
			return true;
		}
		b = RgbBand.All;
		return true;
	}

	public static bool TryDir(string? s, out FxDir d)
	{
		if (s == null || s.Length != 0)
		{
			if (!(s == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kS()))
			{
				if (!(s == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ks()))
				{
					if (!(s == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kT()))
					{
						if (s == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kt())
						{
							d = FxDir.D;
							return true;
						}
						d = FxDir.None;
						return false;
					}
					d = FxDir.U;
					return true;
				}
				d = FxDir.R;
				return true;
			}
			d = FxDir.L;
			return true;
		}
		d = FxDir.None;
		return true;
	}

	public static string Policy(RgbPolicy p)
	{
		return p switch
		{
			RgbPolicy.Animate => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ky(), 
			RgbPolicy.HoldGame => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kZ(), 
			_ => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kz(), 
		};
	}

	public static string BrandOf(RgbFamily f)
	{
		switch (f)
		{
		case RgbFamily.AuraUsb:
		case RgbFamily.AsusAuraGpu:
		case RgbFamily.AsusEneGpu:
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.LA();
		case RgbFamily.Fusion2Usb:
		case RgbFamily.GigabyteGpu:
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.jI();
		case RgbFamily.MysticLight:
		case RgbFamily.MsiGpu:
		case RgbFamily.MsiEz120:
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.La();
		case RgbFamily.CorsairDram:
		case RgbFamily.CorsairCommanderCore:
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.jb();
		case RgbFamily.AsRockPolychromeUsb:
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.LB();
		case RgbFamily.EneDram:
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ea();
		case RgbFamily.PatriotDram:
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.jC();
		case RgbFamily.LianLiWireless:
		case RgbFamily.LianLiWired:
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Lb();
		case RgbFamily.ZotacGpu:
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.LC();
		case RgbFamily.S40G:
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Lc();
		case RgbFamily.KingstonFuryDram:
		case RgbFamily.CrucialDram:
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ea();
		case RgbFamily.AorusDram:
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.jI();
		case RgbFamily.LegacyCorsairDram:
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.jb();
		default:
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.LD();
		}
	}
}
