using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.Rgb;

public static class RgbEffects
{
	private enum Motion
	{
		Drip,
		Soft,
		Embers,
		Flow,
		Aurora,
		Fire,
		Ripple,
		Stars,
		Sparkle,
		Chase,
		Beat,
		Spin,
		Sakura,
		Water,
		Dark,
		Snow,
		Vortex,
		Bloom,
		PoisonG,
		LavaS,
		OnyxG,
		NebulaG,
		IceG,
		SpinG,
		SakuraG,
		LagoonS,
		DarkmatterS,
		BlizzardG,
		BloomS,
		CandyS,
		CandyG,
		CyberS,
		CyberG,
		VaporS,
		VaporG,
		AuroraS,
		AuroraG,
		OceanS,
		OceanG,
		SunsetS,
		SunsetG,
		IsfahanS,
		IsfahanG,
		ChaseS,
		ChaseG,
		SirenS,
		SirenG,
		BeatS,
		StormS,
		StormG,
		MaelstromS,
		MaelstromG,
		DuotoneS,
		DuotoneG,
		Music,
		Unknown
	}

	private sealed record Compiled(RgbF[] Palette, Motion Star, Motion Grad, PremStyle DefaultStyle)
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ett());
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ci());
			if (PrintMembers(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool PrintMembers(StringBuilder builder)
		{
			RuntimeHelpers.EnsureSufficientExecutionStack();
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.etU());
			builder.Append(Palette);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.etu());
			builder.Append(Star.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.etV());
			builder.Append(Grad.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ft());
			builder.Append(DefaultStyle.ToString());
			return true;
		}
	}

	public static readonly RgbF OffBlack = new RgbF(0.0, 0.0, 0.0);

	public static readonly RgbF OffPlastic = new RgbF(34.0, 34.0, 42.0);

	private static readonly Dictionary<string, Compiled> Cache = Build();

	private static readonly ConditionalWeakTable<PremiumDef, Compiled> Custom = new ConditionalWeakTable<PremiumDef, Compiled>();

	private static readonly ConditionalWeakTable<PremiumDef, Compiled>.CreateValueCallback CompileCb = Compile;

	private const double CaseCx = 200.0;

	private const double CaseCy = 215.0;

	private static Compiled Compile(PremiumDef def)
	{
		RgbF[] array = new RgbF[def.PaletteHex.Length];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = RgbFxMath.H2R(def.PaletteHex[i]);
		}
		Motion star = MotionOf(def.Motion);
		string gradMotion = def.GradMotion;
		return new Compiled(array, star, (gradMotion != null) ? MotionOf(gradMotion) : Motion.Unknown, def.DefaultStyle);
	}

	private static Dictionary<string, Compiled> Build()
	{
		Dictionary<string, Compiled> dictionary = new Dictionary<string, Compiled>(StringComparer.Ordinal);
		foreach (PremiumDef item in RgbCatalog.Premium)
		{
			dictionary[item.Id] = Compile(item);
		}
		return dictionary;
	}

	internal static bool Knows(string m)
	{
		return MotionOf(m) != Motion.Unknown;
	}

	private static Motion MotionOf(string m)
	{
		if (m != null)
		{
			switch (m.Length)
			{
			case 4:
				switch (m[1])
				{
				case 'r':
					if (m == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fv())
					{
						return Motion.Drip;
					}
					break;
				case 'o':
					if (m == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Im())
					{
						return Motion.Soft;
					}
					break;
				case 'l':
					if (m == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.IM())
					{
						return Motion.Flow;
					}
					break;
				case 'i':
					if (m == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GT())
					{
						return Motion.Fire;
					}
					break;
				case 'e':
					if (m == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gq())
					{
						return Motion.Beat;
					}
					break;
				case 'p':
					if (m == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gT())
					{
						return Motion.Spin;
					}
					break;
				case 'a':
					if (m == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.HE())
					{
						return Motion.Dark;
					}
					break;
				case 'n':
					if (m == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Hf())
					{
						return Motion.Snow;
					}
					break;
				}
				break;
			case 6:
				switch (m[0])
				{
				case 'e':
					if (m == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GC())
					{
						return Motion.Embers;
					}
					break;
				case 'a':
					if (m == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gl())
					{
						return Motion.Aurora;
					}
					break;
				case 'r':
					if (m == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.IN())
					{
						return Motion.Ripple;
					}
					break;
				case 's':
					if (!(m == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gV()))
					{
						if (m == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gu())
						{
							return Motion.SpinG;
						}
						break;
					}
					return Motion.Sakura;
				case 'v':
					if (m == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.In())
					{
						return Motion.Vortex;
					}
					break;
				case 'l':
					if (m == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gq())
					{
						return Motion.LavaS;
					}
					break;
				case 'b':
					if (m == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gr())
					{
						return Motion.BeatS;
					}
					break;
				}
				break;
			case 5:
				switch (m[0])
				{
				case 's':
					if (m == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GY())
					{
						return Motion.Stars;
					}
					break;
				case 'c':
					if (m == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gL())
					{
						return Motion.Chase;
					}
					break;
				case 'w':
					if (m == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.HB())
					{
						return Motion.Water;
					}
					break;
				case 'b':
					if (m == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.HP())
					{
						return Motion.Bloom;
					}
					break;
				case 'i':
					if (m == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gd())
					{
						return Motion.IceG;
					}
					break;
				case 'm':
					if (m == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.HV())
					{
						return Motion.Music;
					}
					break;
				}
				break;
			case 7:
				switch (m[1])
				{
				case 'p':
					if (m == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gb())
					{
						return Motion.Sparkle;
					}
					break;
				case 'l':
					if (m == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.HQ())
					{
						return Motion.BloomS;
					}
					break;
				case 'a':
					if (!(m == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fZ()))
					{
						if (!(m == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ga()))
						{
							if (!(m == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GJ()))
							{
								if (m == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GL())
								{
									return Motion.VaporG;
								}
								break;
							}
							return Motion.VaporS;
						}
						return Motion.CandyG;
					}
					return Motion.CandyS;
				case 'y':
					if (!(m == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gf()))
					{
						if (m == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gh())
						{
							return Motion.CyberG;
						}
						break;
					}
					return Motion.CyberS;
				case 'c':
					if (!(m == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gu()))
					{
						if (m == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gw())
						{
							return Motion.OceanG;
						}
						break;
					}
					return Motion.OceanS;
				case 'h':
					if (!(m == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gM()))
					{
						if (m == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gN())
						{
							return Motion.ChaseG;
						}
						break;
					}
					return Motion.ChaseS;
				case 'i':
					if (!(m == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.go()))
					{
						if (m == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gQ())
						{
							return Motion.SirenG;
						}
						break;
					}
					return Motion.SirenS;
				case 't':
					if (!(m == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.HJ()))
					{
						if (m == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.HL())
						{
							return Motion.StormG;
						}
						break;
					}
					return Motion.StormS;
				}
				break;
			case 8:
				switch (m[2])
				{
				case 'i':
					if (m == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fx())
					{
						return Motion.PoisonG;
					}
					break;
				case 'b':
					if (m == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gA())
					{
						return Motion.NebulaG;
					}
					break;
				case 'k':
					if (m == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gx())
					{
						return Motion.SakuraG;
					}
					break;
				case 'g':
					if (m == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gZ())
					{
						return Motion.LagoonS;
					}
					break;
				case 'r':
					if (!(m == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gm()))
					{
						if (m == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GP())
						{
							return Motion.AuroraG;
						}
						break;
					}
					return Motion.AuroraS;
				case 'n':
					if (!(m == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gF()))
					{
						if (m == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gH())
						{
							return Motion.SunsetG;
						}
						break;
					}
					return Motion.SunsetS;
				}
				break;
			case 9:
				switch (m[0])
				{
				case 'p':
					if (m == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GE())
					{
						return Motion.OnyxG;
					}
					break;
				case 'i':
					if (!(m == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gi()))
					{
						if (m == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gk())
						{
							return Motion.IsfahanG;
						}
						break;
					}
					return Motion.IsfahanS;
				case 'd':
					if (!(m == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.HS()))
					{
						if (m == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Hs())
						{
							return Motion.DuotoneG;
						}
						break;
					}
					return Motion.DuotoneS;
				}
				break;
			case 11:
				switch (m[10])
				{
				case 's':
					if (m == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Hm())
					{
						return Motion.MaelstromS;
					}
					break;
				case 'g':
					if (m == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ho())
					{
						return Motion.MaelstromG;
					}
					break;
				}
				break;
			case 12:
				if (m == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Hc())
				{
					return Motion.DarkmatterS;
				}
				break;
			case 10:
				if (m == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Hh())
				{
					return Motion.BlizzardG;
				}
				break;
			}
		}
		return Motion.Unknown;
	}

	public static double PremiumSpeed(int speed)
	{
		return 0.35 + 1.3 * (double)speed / 100.0;
	}

	public static RgbF[] PaletteOf(string premId)
	{
		if (!Cache.TryGetValue(premId, out var value))
		{
			return Array.Empty<RgbF>();
		}
		return (RgbF[])value.Palette.Clone();
	}

	private static readonly RgbF[] SevenColors = new RgbF[7]
	{
		new RgbF(255.0, 0.0, 0.0),
		new RgbF(255.0, 128.0, 0.0),
		new RgbF(255.0, 255.0, 0.0),
		new RgbF(0.0, 255.0, 0.0),
		new RgbF(0.0, 255.0, 255.0),
		new RgbF(0.0, 0.0, 255.0),
		new RgbF(170.0, 0.0, 255.0)
	};

	public static RgbF Free(RgbLook look, in RgbFxPoint l, double t, in RgbF off)
	{
		return FreeCore(look, in l, t, in off, breathFull: false, in RgbAudio.Silent);
	}

	public static RgbF Free(RgbLook look, in RgbFxPoint l, double t, in RgbF off, in RgbAudio au)
	{
		return FreeCore(look, in l, t, in off, breathFull: false, in au);
	}

	public static RgbF FreeSnapshot(RgbLook look, in RgbFxPoint l, double t, in RgbF off)
	{
		return FreeCore(look, in l, t, in off, breathFull: true, in RgbAudio.Silent);
	}

	private static RgbF FreeCore(RgbLook look, in RgbFxPoint l, double t, in RgbF off, bool breathFull, in RgbAudio au)
	{
		double num = (double)look.Speed / 100.0;
		RgbF b;
		if (look.Fx == FreeFx.Wave)
		{
			b = RgbFxMath.Hsv(t * (40.0 + 200.0 * num) + l.U * 360.0, 1.0, 1.0);
		}
		else if (look.Fx == FreeFx.Cycle)
		{
			b = RgbFxMath.Hsv(t * (20.0 + 110.0 * num), 1.0, 1.0);
		}
		else if (look.Fx == FreeFx.Music)
		{
			double num2 = 0.6 + 1.4 * num;
			double num3 = Math.Max(RgbFxMath.Smooth(Clamp01((Clamp01(au.Level * num2) * 1.1 - l.U) / 0.15)), Clamp01(au.Beat * num2 * 0.8) * 0.55);
			RgbF b2 = FreeColour(look, in l, t / 8.0);
			b = ((num3 <= 0.0) ? off : RgbFxMath.Mix(in off, in b2, 0.1 + 0.9 * num3));
		}
		else if (look.Fx == FreeFx.Breath)
		{
			b = FreeColour(look, in l, t / (6.2 - 4.6 * num));
			if (!breathFull)
			{
				double num4 = 0.5 - 0.5 * Math.Cos(Math.PI * 2.0 * t / (6.2 - 4.6 * num));
				b = RgbFxMath.Mix(in off, in b, 0.12 + 0.88 * num4);
			}
		}
		else if (look.Fx == FreeFx.Static)
		{
			b = RgbF.From(look.Color);
		}
		else
		{
			double num5 = RgbFxMath.Frac(t / (6.0 - 3.6 * num));
			b = RgbFxMath.Mix(in off, FreeColour(look, in l, num5), FreePatternLevel(look.Fx, in l, num5));
		}
		return RgbFxMath.Mix(in off, in b, (double)look.Bright / 100.0);
	}

	private static bool RainbowOn(RgbLook look)
	{
		if (!look.Rainbow)
		{
			return false;
		}
		switch (look.Fx)
		{
		case FreeFx.Breath:
		case FreeFx.Music:
		case FreeFx.Fill:
		case FreeFx.SoftWave:
		case FreeFx.Comet:
		case FreeFx.Twinkle:
		case FreeFx.Heartbeat:
			return true;
		default:
			return false;
		}
	}

	private static RgbF FreeColour(RgbLook look, in RgbFxPoint l, double u)
	{
		if (!RainbowOn(look))
		{
			return RgbF.From(look.Color);
		}
		return RgbFxMath.PalAt(SevenColors, l.U + u, wrap: true);
	}

	private static double FreePatternLevel(FreeFx fx, in RgbFxPoint l, double u)
	{
		double num = Clamp01(l.U);
		switch (fx)
		{
		case FreeFx.Fill:
		{
			double num2 = ((u < 0.5) ? (u * 2.0) : ((u < 0.65) ? 1.0 : ((1.0 - u) / 0.35)));
			return 0.18 + 0.82 * RgbFxMath.Smooth(Clamp01((num2 * 1.24 - 0.12 - num) / 0.12));
		}
		case FreeFx.SoftWave:
			return 0.38 + 0.62 * (0.5 + 0.5 * Math.Cos(Math.PI * 2.0 * (num - u)));
		case FreeFx.Comet:
		{
			double num3 = RgbFxMath.Frac(u - num + 0.04);
			return 0.11 + 0.89 * RgbFxMath.Smooth(Clamp01(num3 / 0.04)) * (1.0 - RgbFxMath.Smooth(Clamp01(num3 / 0.42)));
		}
		case FreeFx.Twinkle:
		{
			double num4 = 0.5 + 0.5 * Math.Cos(Math.PI * 2.0 * (u + RgbFxMath.Frac((double)(l.K + 1) * 0.61803398875)));
			return 0.24 + 0.76 * Math.Pow(num4, 6.0);
		}
		case FreeFx.Heartbeat:
		{
			double num5 = RgbFxMath.Frac(u - num);
			double num6 = 1.0 - RgbFxMath.Smooth(Clamp01(Math.Abs(num5 - 0.19) / 0.13));
			double num7 = 1.0 - RgbFxMath.Smooth(Clamp01(Math.Abs(num5 - 0.39) / 0.13));
			return 0.24 + 0.76 * Math.Max(num6, 0.66 * num7);
		}
		default:
			return 1.0;
		}
	}

	public static RgbF Premium(PremiumDef def, RgbPremCfg cfg, in RgbFxPoint l, double t, in RgbF off)
	{
		return Premium(def, cfg.Speed, cfg.Dir, cfg.Style, in l, t, in off);
	}

	public static RgbF Premium(string premId, int speed, FxDir dir, in RgbFxPoint l, double t, in RgbF off)
	{
		return Premium(premId, speed, dir, PremStyle.Default, in l, t, in off);
	}

	public static RgbF Premium(string premId, int speed, FxDir dir, PremStyle style, in RgbFxPoint l, double t, in RgbF off)
	{
		if (!Cache.TryGetValue(premId, out var value))
		{
			return off;
		}
		Compiled c = value;
		RgbAudio au = default(RgbAudio);
		return Run(c, speed, dir, style, in l, t, in off, in au);
	}

	public static RgbF Premium(PremiumDef def, int speed, FxDir dir, PremStyle style, in RgbFxPoint l, double t, in RgbF off)
	{
		return Premium(def, speed, dir, style, in l, t, in off, in RgbAudio.Silent, RgbBand.All);
	}

	public static RgbF Premium(PremiumDef def, int speed, FxDir dir, PremStyle style, in RgbFxPoint l, double t, in RgbF off, in RgbAudio au, RgbBand band)
	{
		if (RgbCustom.IsId(def.Id))
		{
			return Run(Custom.GetValue(def, CompileCb), speed, dir, style, in l, t, in off, in au, band);
		}
		if (!Cache.TryGetValue(def.Id, out var value))
		{
			return off;
		}
		return Run(value, speed, dir, style, in l, t, in off, in au, band);
	}

	private static RgbF Run(Compiled c, int speed, FxDir dir, PremStyle style, in RgbFxPoint l, double t, in RgbF off, in RgbAudio au = default(RgbAudio), RgbBand band = RgbBand.All)
	{
		Motion motion = ((((style == PremStyle.Default) ? c.DefaultStyle : style) == PremStyle.Grad && c.Grad != Motion.Unknown) ? c.Grad : c.Star);
		if (motion == Motion.Music)
		{
			double sp = PremiumSpeed(speed);
			double num = 0.6 + 1.4 * SOf(sp);
			double num2 = Math.Max(RgbFxMath.Smooth(Clamp01((Clamp01(au.Band(band) * num) * 1.1 - l.U) / 0.15)), Clamp01(au.Beat * num * 0.8) * 0.55);
			RgbF b = RgbFxMath.PalAt(c.Palette, l.U, wrap: false);
			return RgbFxMath.Mix(in off, in b, 0.1 + 0.9 * num2);
		}
		return Run(motion, in l, t, c.Palette, PremiumSpeed(speed), RgbFxMath.Dir(dir), in off);
	}

	private static double SOf(double sp)
	{
		return Clamp01((sp - 0.35) / 1.3);
	}

	private static double AngOf(in RgbFxPoint l)
	{
		if (!HubOf(in l, out var x, out var y))
		{
			return l.U;
		}
		return Math.Atan2(l.Y - y, l.X - x) / (Math.PI * 2.0);
	}

	private static RgbF Run(Motion m, in RgbFxPoint l, double t, RgbF[] P, double sp, RgbFxDir D, in RgbF OFF)
	{
		double y2;
		switch (m)
		{
		case Motion.Drip:
		{
			RgbFxAxes ax2 = RgbFxMath.Axes(in l, D);
			double num54 = RgbFxMath.Streak(in ax2, t, 0.45 * sp, 22.0, 55.0, 0.0);
			double num55 = 0.5 + 0.5 * Math.Sin(ax2.A * 0.014 - t * 0.7 * sp + ax2.C * 0.005);
			RgbF a = RgbFxMath.Mix(in P[0], in P[1], num55 * 0.6);
			RgbF b2 = RgbFxMath.Mix(in OFF, in a, 0.74);
			RgbF a2 = RgbFxMath.Mix(in P[1], in RgbFxMath.White, 0.22);
			return RgbFxMath.Mix(in b2, in a2, Math.Min(1.0, num54 * 1.1));
		}
		case Motion.Soft:
		{
			RgbFxAxes rgbFxAxes26 = RgbFxMath.Axes(in l, D);
			return RgbFxMath.Mix(in P[0], in P[1], RgbFxMath.Smooth(0.5 + 0.5 * Math.Sin(rgbFxAxes26.A * 0.012 - t * 0.9 * sp + rgbFxAxes26.C * 0.004)));
		}
		case Motion.Embers:
		{
			RgbFxAxes ax3 = RgbFxMath.Axes(in l, D);
			double num59 = RgbFxMath.Streak(in ax3, t, 0.42 * sp, 20.0, 60.0, 9.0);
			double num60 = Math.Max(0.0, 1.0 - ax3.A / 250.0);
			RgbF a = RgbFxMath.Mix(in OFF, in P[0], 0.75);
			RgbF b2 = RgbFxMath.Mix(in a, in P[1], num60 * 0.55 * (0.8 + 0.2 * Math.Sin(t * 3.0 * sp + ax3.C * 0.05)));
			RgbF a2 = RgbFxMath.Mix(in P[1], in P[2], Math.Min(1.0, num59));
			return RgbFxMath.Mix(in b2, in a2, Math.Min(1.0, num59 * 1.2));
		}
		case Motion.Flow:
		{
			RgbFxAxes rgbFxAxes15 = RgbFxMath.Axes(in l, D);
			return RgbFxMath.PalAt(P, (rgbFxAxes15.A * 0.8 + rgbFxAxes15.C * 0.25) / 380.0 - t * 0.12 * sp, wrap: true);
		}
		case Motion.Aurora:
		{
			RgbFxAxes rgbFxAxes20 = RgbFxMath.Axes(in l, D);
			double num81 = 0.5 * Math.Sin(rgbFxAxes20.A * 0.013 - t * 0.6 * sp) + 0.5 * Math.Sin(l.Y * 0.017 - t * 0.43 * sp + 1.3);
			double num82 = 0.55 + 0.45 * Math.Sin(rgbFxAxes20.A * 0.02 - t * 0.9 * sp + l.Y * 0.006);
			RgbF a = RgbFxMath.PalAt(P, 0.5 + 0.5 * num81, wrap: false);
			return RgbFxMath.Mix(in OFF, in a, 0.45 + 0.55 * num82);
		}
		case Motion.Fire:
		{
			RgbFxAxes rgbFxAxes11 = RgbFxMath.Axes(in l, D);
			double num53 = 0.5 + 0.25 * Math.Sin(rgbFxAxes11.C * 0.07 + t * 5.1 * sp) + 0.25 * Math.Sin(rgbFxAxes11.A * 0.09 - t * 3.7 * sp + rgbFxAxes11.C * 0.03);
			double u = Math.Max(0.0, Math.Min(1.0, num53 * 0.75 + (1.0 - rgbFxAxes11.A / rgbFxAxes11.Len) * 0.35));
			RgbF a = RgbFxMath.PalAt(P, u, wrap: false);
			return RgbFxMath.Mix(in OFF, in a, 0.55 + 0.45 * num53);
		}
		case Motion.Ripple:
		{
			RgbFxAxes rgbFxAxes12 = RgbFxMath.Axes(in l, D);
			return RgbFxMath.PalAt(P, 0.5 + 0.5 * Math.Sin(rgbFxAxes12.A * 0.045 + 0.35 * Math.Sin(rgbFxAxes12.C * 0.018) - t * 2.1 * sp), wrap: false);
		}
		case Motion.Stars:
		{
			RgbFxAxes rgbFxAxes25 = RgbFxMath.Axes(in l, D);
			RgbF b11 = RgbFxMath.PalAt(P, (rgbFxAxes25.A + rgbFxAxes25.C * 0.4) / 560.0 - t * 0.06 * sp, wrap: true);
			double num108 = t * 2.2 * sp + RgbFxMath.Hash(l.K) * 5.0;
			if (RgbFxMath.Hash((double)l.K * 3.7 + Math.Floor(num108) * 1.9) < 0.1)
			{
				return RgbFxMath.Mix(in b11, in RgbFxMath.White, Math.Sin(Math.PI * RgbFxMath.Frac(num108)));
			}
			return RgbFxMath.Mix(in OFF, in b11, 0.75);
		}
		case Motion.Sparkle:
		{
			RgbF a = RgbFxMath.Mix(in P[1], in P[2], 0.5 + 0.5 * Math.Sin(l.Y * 0.012 + t * 0.4 * sp));
			RgbF b2 = RgbFxMath.Mix(in OFF, in a, 0.7);
			return RgbFxMath.Mix(in b2, in P[0], RgbFxMath.Twinkle(l.K, t, 1.4 * sp, 0.14, 0.0));
		}
		case Motion.Chase:
		{
			RgbFxAxes rgbFxAxes19 = RgbFxMath.Axes(in l, D);
			double num80 = Math.Exp((0.0 - RgbFxMath.Frac(t * 0.32 * sp + 0.35 - rgbFxAxes19.A / rgbFxAxes19.Len)) / 0.28);
			RgbF a = RgbFxMath.Mix(in P[1], in P[0], num80);
			return RgbFxMath.Mix(in OFF, in a, Math.Min(1.0, num80 * 1.15));
		}
		case Motion.Beat:
		{
			double num83 = RgbFxMath.Frac(t * (50.0 + 80.0 * SOf(sp)) / 60.0 + 0.16);
			double num84 = Math.Min(1.0, Math.Exp(0.0 - Math.Pow((num83 - 0.08) / 0.045, 2.0)) + 0.75 * Math.Exp(0.0 - Math.Pow((num83 - 0.27) / 0.045, 2.0)));
			RgbF a = RgbFxMath.Mix(in P[1], in P[0], num84);
			return RgbFxMath.Mix(in OFF, in a, 0.22 + 0.78 * num84);
		}
		case Motion.Spin:
		{
			double num38 = ((D.X >= 0) ? 1 : (-1));
			double x3;
			double y;
			double num39 = (HubOf(in l, out x3, out y) ? (Math.Atan2(l.Y - y, l.X - x3) / (Math.PI * 2.0)) : l.U);
			double num40 = Math.Exp((0.0 - RgbFxMath.Frac(num38 * (t * 0.45 * sp) - num39)) / 0.3);
			RgbF a = RgbFxMath.Mix(in P[1], in P[0], num40);
			return RgbFxMath.Mix(in OFF, in a, 0.12 + 0.88 * num40);
		}
		case Motion.Sakura:
		{
			RgbFxAxes rgbFxAxes10 = RgbFxMath.Axes(in l, D);
			double num35 = 12.0 * Math.Sin(t * 0.8 * sp + rgbFxAxes10.A * 0.02);
			double num36 = Math.Floor((rgbFxAxes10.C + num35) / 20.0);
			double num37 = -30.0 + RgbFxMath.Frac(t * 0.16 * sp + RgbFxMath.Hash(num36 * 1.7)) * (rgbFxAxes10.Len + 60.0) - rgbFxAxes10.A;
			double val = Math.Exp((0.0 - num37 * num37) / 420.0);
			RgbF a = RgbFxMath.Mix(in OFF, in P[0], 0.55);
			RgbF b2 = RgbFxMath.Mix(in P[1], in P[2], RgbFxMath.Hash(num36 * 3.1));
			return RgbFxMath.Mix(in a, in b2, Math.Min(1.0, val));
		}
		case Motion.Water:
		{
			double value = Math.Sin(l.X * 0.035 + t * 0.9 * sp) + Math.Sin(l.Y * 0.041 - t * 0.7 * sp + 1.7) + Math.Sin((l.X + l.Y) * 0.027 + t * 0.5 * sp);
			double num61 = Math.Pow(Clamp01(1.0 - Math.Abs(value) * 0.9), 3.0);
			RgbF a = RgbFxMath.Mix(in OFF, in P[0], 0.85);
			RgbF b2 = RgbFxMath.Mix(in P[1], in P[2], num61);
			return RgbFxMath.Mix(in a, in b2, Math.Min(1.0, 0.3 + num61));
		}
		case Motion.Dark:
		{
			RgbFxAxes rgbFxAxes27 = RgbFxMath.Axes(in l, D);
			RgbF a6 = RgbFxMath.PalAt(new RgbF[2]
			{
				P[0],
				P[1]
			}, 0.5 + 0.5 * Math.Sin(rgbFxAxes27.A * 0.02 + rgbFxAxes27.C * 0.013 - t * 0.5 * sp), wrap: false);
			double num117 = RgbFxMath.Smooth(Clamp01((Math.Sin(rgbFxAxes27.A * 0.018 - t * 1.1 * sp + 0.6 * Math.Sin(rgbFxAxes27.C * 0.02)) - 0.35) / 0.65));
			return RgbFxMath.Mix(in a6, in OFF, num117 * 0.92);
		}
		case Motion.Snow:
		{
			RgbFxAxes ax5 = RgbFxMath.Axes(in l, D);
			double val4 = RgbFxMath.Streak(in ax5, t, 0.45 * sp, 12.0, 22.0, 4.0);
			double num116 = 0.5 + 0.5 * Math.Sin(ax5.A * 0.01 + l.Y * 0.008 - t * 0.4 * sp);
			RgbF a = RgbFxMath.Mix(in P[2], in P[1], num116 * 0.6);
			RgbF b2 = RgbFxMath.Mix(in OFF, in a, 0.75);
			return RgbFxMath.Mix(in b2, in P[0], Math.Min(1.0, val4) * 0.85);
		}
		case Motion.Vortex:
		{
			double num109 = ((D.X >= 0) ? 1 : (-1));
			double num110 = l.X - 200.0;
			double num111 = l.Y - 215.0;
			double num112 = Math.Atan2(num111, num110) / (Math.PI * 2.0);
			double num113 = Math.Sqrt(num110 * num110 + num111 * num111);
			double num114 = RgbFxMath.Frac(2.0 * num112 + num113 / 150.0 - num109 * t * 0.2 * sp);
			double num115 = 0.5 + 0.5 * Math.Cos(Math.PI * 2.0 * num114);
			RgbF a = RgbFxMath.Mix(in OFF, in P[1], 0.6);
			RgbF b2 = RgbFxMath.PalAt(P, num114, wrap: true);
			return RgbFxMath.Mix(in a, in b2, 0.35 + 0.65 * num115);
		}
		case Motion.Bloom:
		{
			double num96 = l.X - 200.0;
			double num97 = l.Y - 215.0;
			double num98 = Math.Sqrt(num96 * num96 + num97 * num97) / 130.0 - t * 0.28 * sp;
			int num99 = P.Length;
			int num100 = (int)((Math.Floor(0.0 - num98) % (double)num99 + (double)num99) % (double)num99);
			double val2 = Math.Exp((0.0 - RgbFxMath.Frac(0.0 - num98)) / 0.2);
			RgbF a = RgbFxMath.Mix(in OFF, in P[(num100 + 1) % num99], 0.22);
			return RgbFxMath.Mix(in a, in P[num100], Math.Min(1.0, val2));
		}
		case Motion.PoisonG:
		{
			RgbFxAxes rgbFxAxes24 = RgbFxMath.Axes(in l, D);
			double num94 = 0.5 + 0.5 * Math.Sin(rgbFxAxes24.A * 0.014 - t * 0.7 * sp + rgbFxAxes24.C * 0.005);
			double num95 = RgbFxMath.Smooth(Clamp01((Math.Sin(rgbFxAxes24.A * 0.021 - t * 0.8 * sp + 0.9 * Math.Sin(rgbFxAxes24.C * 0.017 + t * 0.25 * sp)) - 0.15) / 0.85));
			RgbF a = RgbFxMath.Mix(in P[0], in P[1], num94 * 0.6);
			RgbF b2 = RgbFxMath.Mix(in OFF, in a, 0.7);
			RgbF a2 = RgbFxMath.Mix(in P[1], in RgbFxMath.White, 0.15);
			return RgbFxMath.Mix(in b2, in a2, num95 * 0.85);
		}
		case Motion.LavaS:
		{
			RgbFxAxes ax4 = RgbFxMath.Axes(in l, D);
			double val3 = RgbFxMath.Streak(in ax4, t, 0.45 * sp, 16.0, 30.0, 3.0);
			RgbF a = Run(Motion.Fire, in l, t, P, sp, D, in OFF);
			RgbF b2 = RgbFxMath.Mix(in OFF, in a, 0.8);
			RgbF a2 = RgbFxMath.Mix(in P[2], in RgbFxMath.White, 0.35);
			return RgbFxMath.Mix(in b2, in a2, Math.Min(1.0, val3) * 0.9);
		}
		case Motion.OnyxG:
		{
			RgbFxAxes rgbFxAxes23 = RgbFxMath.Axes(in l, D);
			double num91 = Math.Max(0.0, 1.0 - rgbFxAxes23.A / 260.0);
			RgbF a = RgbFxMath.Mix(in OFF, in P[0], 0.7);
			RgbF a5 = RgbFxMath.Mix(in a, in P[1], num91 * 0.6 * (0.8 + 0.2 * Math.Sin(t * 2.0 * sp + rgbFxAxes23.C * 0.04)));
			double num92 = 0.5 + 0.5 * Math.Sin(rgbFxAxes23.A * 0.03 - t * 1.1 * sp + 0.6 * Math.Sin(rgbFxAxes23.C * 0.02));
			a = RgbFxMath.PalAt(new RgbF[2]
			{
				P[1],
				P[2]
			}, num92, wrap: false);
			return RgbFxMath.Mix(in a5, in a, Clamp01(Math.Pow(num92, 3.0) * (0.65 + 0.65 * num91)));
		}
		case Motion.NebulaG:
		{
			RgbFxAxes rgbFxAxes22 = RgbFxMath.Axes(in l, D);
			RgbF b9 = RgbFxMath.PalAt(P, (rgbFxAxes22.A + rgbFxAxes22.C * 0.4) / 560.0 - t * 0.06 * sp, wrap: true);
			double x7 = 0.5 + 0.25 * Math.Sin(l.X * 0.021 + t * 0.5 * sp) + 0.25 * Math.Sin(l.Y * 0.018 - t * 0.4 * sp + l.X * 0.01);
			return RgbFxMath.Mix(in OFF, in b9, 0.3 + 0.7 * RgbFxMath.Smooth(x7));
		}
		case Motion.IceG:
		{
			RgbF b10 = RgbFxMath.Mix(in P[1], in P[2], 0.5 + 0.5 * Math.Sin(l.Y * 0.012 + t * 0.4 * sp));
			double num93 = Math.Pow(Clamp01(Math.Sin((l.X * 0.7 + l.Y) * 0.02 - t * 0.8 * sp)), 4.0);
			RgbF a = RgbFxMath.Mix(in OFF, in b10, 0.72);
			return RgbFxMath.Mix(in a, in P[0], num93 * 0.8);
		}
		case Motion.SpinG:
		{
			double num75 = ((D.X >= 0) ? 1 : (-1));
			return RgbFxMath.PalAt(new RgbF[2]
			{
				P[0],
				P[1]
			}, num75 * t * 0.45 * sp - AngOf(in l), wrap: true);
		}
		case Motion.SakuraG:
		{
			RgbFxAxes rgbFxAxes18 = RgbFxMath.Axes(in l, D);
			double num74 = 14.0 * Math.Sin(t * 0.6 * sp + rgbFxAxes18.A * 0.015);
			double t2 = 0.5 + 0.5 * Math.Sin((rgbFxAxes18.C + num74) * 0.03 + rgbFxAxes18.A * 0.012 - t * 0.5 * sp);
			double x5 = 0.5 + 0.5 * Math.Sin(rgbFxAxes18.A * 0.02 - t * 0.35 * sp);
			RgbF a = RgbFxMath.Mix(in OFF, in P[0], 0.6);
			RgbF b2 = RgbFxMath.Mix(in P[1], in P[2], t2);
			return RgbFxMath.Mix(in a, in b2, 0.3 + 0.65 * RgbFxMath.Smooth(x5));
		}
		case Motion.LagoonS:
		{
			RgbF a = Run(Motion.Water, in l, t, P, sp, D, in OFF);
			return RgbFxMath.Mix(in a, in RgbFxMath.White, RgbFxMath.Twinkle(l.K, t, 1.1 * sp, 0.08, 5.0) * 0.75);
		}
		case Motion.DarkmatterS:
		{
			RgbFxAxes rgbFxAxes17 = RgbFxMath.Axes(in l, D);
			RgbF a4 = RgbFxMath.PalAt(new RgbF[2]
			{
				P[0],
				P[1]
			}, 0.5 + 0.5 * Math.Sin(rgbFxAxes17.A * 0.02 + rgbFxAxes17.C * 0.013 - t * 0.5 * sp), wrap: false);
			double num73 = RgbFxMath.Smooth(Clamp01((Math.Sin(rgbFxAxes17.A * 0.018 - t * 1.1 * sp + 0.6 * Math.Sin(rgbFxAxes17.C * 0.02)) - 0.35) / 0.65));
			RgbF a = RgbFxMath.Mix(in a4, in OFF, num73 * 0.92);
			RgbF b2 = RgbFxMath.Mix(in P[1], in RgbFxMath.White, 0.5);
			return RgbFxMath.Mix(in a, in b2, RgbFxMath.Twinkle(l.K, t, 0.9 * sp, 0.22, 11.0) * num73 * 0.85);
		}
		case Motion.BlizzardG:
		{
			RgbFxAxes rgbFxAxes16 = RgbFxMath.Axes(in l, D);
			double num71 = 0.5 + 0.5 * Math.Sin(rgbFxAxes16.A * 0.01 + l.Y * 0.008 - t * 0.4 * sp);
			double num72 = RgbFxMath.Smooth(Clamp01((Math.Sin(rgbFxAxes16.A * 0.018 - t * 0.9 * sp + 0.7 * Math.Sin(rgbFxAxes16.C * 0.02 + t * 0.2 * sp)) - 0.3) / 0.7));
			RgbF a = RgbFxMath.Mix(in P[2], in P[1], num71 * 0.6);
			RgbF b2 = RgbFxMath.Mix(in OFF, in a, 0.75);
			return RgbFxMath.Mix(in b2, in P[0], num72 * 0.7);
		}
		case Motion.BloomS:
		{
			RgbF a = Run(Motion.Bloom, in l, t, P, sp, D, in OFF);
			return RgbFxMath.Mix(in a, in RgbFxMath.White, RgbFxMath.Twinkle(l.K, t, 0.8 * sp, 0.12, 13.0) * 0.7);
		}
		case Motion.CandyG:
		{
			RgbFxAxes rgbFxAxes13 = RgbFxMath.Axes(in l, D);
			double num56 = Math.Sin(rgbFxAxes13.A * 0.016 - t * 0.7 * sp + 0.8 * Math.Sin(rgbFxAxes13.C * 0.02));
			double num57 = Math.Sin(rgbFxAxes13.C * 0.022 + t * 0.5 * sp + rgbFxAxes13.A * 0.006);
			RgbF a = RgbFxMath.Mix(in P[0], in P[1], RgbFxMath.Smooth(0.5 + 0.5 * num56));
			RgbF b2 = RgbFxMath.Mix(in a, in RgbFxMath.White, 0.18 * Clamp01(num56 * num57));
			return RgbFxMath.Mix(in OFF, in b2, 0.45 + 0.55 * RgbFxMath.Smooth(0.5 + 0.5 * num57));
		}
		case Motion.CandyS:
		{
			RgbFxAxes rgbFxAxes14 = RgbFxMath.Axes(in l, D);
			double num58 = Math.Sin(rgbFxAxes14.A * 0.016 - t * 0.45 * sp + 0.8 * Math.Sin(rgbFxAxes14.C * 0.02));
			RgbF a = RgbFxMath.Mix(in P[0], in P[1], RgbFxMath.Smooth(0.5 + 0.5 * num58));
			RgbF b2 = RgbFxMath.Mix(in OFF, in a, 0.55);
			RgbF a2 = RgbFxMath.Mix(in P[0], in P[1], RgbFxMath.Hash((double)l.K * 2.9));
			RgbF b8 = RgbFxMath.Mix(in a2, in RgbFxMath.White, 0.55);
			return RgbFxMath.Mix(in b2, in b8, RgbFxMath.Twinkle(l.K, t, 0.9 * sp, 0.13, 17.0));
		}
		case Motion.CyberS:
		{
			RgbFxAxes ax = RgbFxMath.Axes(in l, D);
			double num41 = RgbFxMath.Streak(in ax, t, 0.35 * sp, 14.0, 26.0, 21.0);
			double num42 = Math.Floor(ax.C / 14.0);
			RgbF a = RgbFxMath.Mix(in OFF, in P[0], 0.4 + 0.1 * Math.Sin(ax.A * 0.05 - t * 1.2 * sp));
			RgbF b2 = ((RgbFxMath.Hash(num42 * 4.1) < 0.5) ? P[1] : P[2]);
			RgbF result = RgbFxMath.Mix(in a, in b2, Math.Min(1.0, num41 * 1.2));
			double num43 = t * 0.4 * sp;
			double num44 = Math.Floor(num43);
			double num45 = RgbFxMath.Frac(num43);
			if (RgbFxMath.Hash(num44 * 3.3) < 0.35 && num45 < 0.12 && Math.Abs(ax.A - RgbFxMath.Hash(num44 * 1.7) * ax.Len) < 38.0 && Math.Floor(num45 * 60.0) % 2.0 == 0.0)
			{
				return P[2];
			}
			return result;
		}
		case Motion.CyberG:
		{
			RgbFxAxes rgbFxAxes8 = RgbFxMath.Axes(in l, D);
			RgbF b7 = RgbFxMath.PalAt(new RgbF[3]
			{
				P[0],
				P[2],
				P[1]
			}, rgbFxAxes8.A / rgbFxAxes8.Len * 0.9 + rgbFxAxes8.C * 0.0008 - t * 0.08 * sp, wrap: true);
			double num27 = rgbFxAxes8.A / rgbFxAxes8.Len - RgbFxMath.Frac(t * 0.25 * sp);
			num27 -= Math.Floor(num27 + 0.5);
			RgbF a = RgbFxMath.Mix(in OFF, in b7, 0.55);
			RgbF b2 = RgbFxMath.Mix(in b7, in RgbFxMath.White, 0.35);
			return RgbFxMath.Mix(in a, in b2, Math.Exp((0.0 - num27 * num27) / 0.002));
		}
		case Motion.VaporG:
		{
			RgbFxAxes rgbFxAxes7 = RgbFxMath.Axes(in l, D);
			RgbF b6 = RgbFxMath.PalAt(P, (rgbFxAxes7.A * 0.8 + rgbFxAxes7.C * 0.25) / 380.0 - t * 0.1 * sp, wrap: true);
			RgbF a = RgbFxMath.Mix(in OFF, in b6, 0.4);
			return RgbFxMath.Mix(in a, in b6, 0.25 + 0.75 * Math.Exp((0.0 - RgbFxMath.Frac(rgbFxAxes7.A / 42.0 - t * 0.35 * sp)) / 0.12));
		}
		case Motion.VaporS:
		{
			RgbFxAxes rgbFxAxes9 = RgbFxMath.Axes(in l, D);
			RgbF a = RgbFxMath.PalAt(P, (rgbFxAxes9.A * 0.8 + rgbFxAxes9.C * 0.25) / 380.0 - t * 0.1 * sp, wrap: true);
			RgbF b2 = RgbFxMath.Mix(in OFF, in a, 0.5);
			RgbF a2 = RgbFxMath.Mix(in P[(int)Math.Floor(RgbFxMath.Hash((double)l.K * 3.7) * 3.0)], in RgbFxMath.White, 0.4);
			return RgbFxMath.Mix(in b2, in a2, RgbFxMath.Twinkle(l.K, t, 1.0 * sp, 0.13, 23.0));
		}
		case Motion.AuroraG:
		{
			RgbFxAxes rgbFxAxes5 = RgbFxMath.Axes(in l, D);
			double num18 = Math.Sin(rgbFxAxes5.A * 0.017 - t * 0.4 * sp + 2.0 * Math.Sin(rgbFxAxes5.A * 0.006 + t * 0.15 * sp));
			double num19 = Math.Pow(0.5 + 0.5 * Math.Sin(rgbFxAxes5.A * 0.09 + num18 * 2.2 - t * 0.3 * sp), 2.0);
			RgbF a = RgbFxMath.PalAt(P, Clamp01(0.05 + 0.85 * l.Y / 430.0 + 0.2 * num18), wrap: false);
			return RgbFxMath.Mix(in OFF, in a, 0.2 + 0.8 * (0.5 + 0.5 * num18) * (0.4 + 0.6 * num19));
		}
		case Motion.AuroraS:
		{
			RgbFxAxes rgbFxAxes4 = RgbFxMath.Axes(in l, D);
			double num15 = Math.Sin(rgbFxAxes4.A * 0.017 - t * 0.4 * sp + 2.0 * Math.Sin(rgbFxAxes4.A * 0.006 + t * 0.15 * sp));
			double num16 = Math.Pow(0.5 + 0.5 * Math.Sin(rgbFxAxes4.A * 0.09 + num15 * 2.2 - t * 0.3 * sp), 2.0);
			double num17 = (0.5 + 0.5 * num15) * (0.35 + 0.65 * num16);
			RgbF a = RgbFxMath.PalAt(P, Clamp01(0.05 + 0.85 * l.Y / 430.0 + 0.2 * num15), wrap: false);
			RgbF b2 = RgbFxMath.Mix(in OFF, in a, 0.15 + 0.75 * num17);
			return RgbFxMath.Mix(in b2, in RgbFxMath.White, RgbFxMath.Twinkle(l.K, t, 0.8 * sp, 0.12, 29.0) * (1.0 - num17) * 0.8);
		}
		case Motion.OceanG:
		{
			RgbFxAxes rgbFxAxes6 = RgbFxMath.Axes(in l, D);
			double x2 = 0.5 + 0.5 * Math.Sin(rgbFxAxes6.A * 0.03 + 0.5 * Math.Sin(rgbFxAxes6.C * 0.02 + t * 0.2 * sp) - t * 1.2 * sp);
			RgbF a = RgbFxMath.Mix(in OFF, in P[0], 0.75);
			RgbF b2 = RgbFxMath.Mix(in P[1], in P[2], Math.Pow(x2, 6.0));
			return RgbFxMath.Mix(in a, in b2, 0.25 + 0.75 * Math.Pow(x2, 1.5));
		}
		case Motion.OceanS:
		{
			RgbFxAxes rgbFxAxes2 = RgbFxMath.Axes(in l, D);
			double x = 0.5 + 0.5 * Math.Sin(rgbFxAxes2.A * 0.03 + 0.5 * Math.Sin(rgbFxAxes2.C * 0.02 + t * 0.2 * sp) - t * 1.2 * sp);
			double num8 = Math.Pow(x, 6.0);
			RgbF a = RgbFxMath.Mix(in OFF, in P[0], 0.75);
			RgbF b2 = RgbFxMath.Mix(in P[1], in P[2], num8);
			RgbF a2 = RgbFxMath.Mix(in a, in b2, 0.2 + 0.7 * Math.Pow(x, 1.5));
			return RgbFxMath.Mix(in a2, in RgbFxMath.White, RgbFxMath.Twinkle(l.K, t, 1.6 * sp, 0.4, 31.0) * num8 * 0.9);
		}
		case Motion.SunsetG:
		{
			RgbFxAxes rgbFxAxes = RgbFxMath.Axes(in l, D);
			double num5 = rgbFxAxes.A / rgbFxAxes.Len + 0.08 * Math.Sin(t * 0.4 * sp + rgbFxAxes.C * 0.012);
			RgbF b3 = RgbFxMath.PalAt(P, num5, wrap: false);
			double num6 = Math.Exp((0.0 - Math.Pow(num5 - 0.14 - 0.08 * Math.Sin(t * 0.5 * sp), 2.0)) / 0.01);
			double num7 = 0.85 + 0.15 * Math.Sin(rgbFxAxes.A * 0.05 - t * 1.0 * sp + rgbFxAxes.C * 0.02);
			RgbF a = RgbFxMath.Mix(in OFF, in b3, (0.3 + 0.7 * (1.0 - num5 * 0.75)) * num7);
			RgbF b2 = RgbFxMath.Mix(in P[0], in RgbFxMath.White, 0.3);
			return RgbFxMath.Mix(in a, in b2, num6 * 0.6);
		}
		case Motion.SunsetS:
		{
			RgbFxAxes rgbFxAxes3 = RgbFxMath.Axes(in l, D);
			double num9 = rgbFxAxes3.A / rgbFxAxes3.Len + 0.08 * Math.Sin(t * 0.4 * sp + rgbFxAxes3.C * 0.012);
			RgbF b4 = RgbFxMath.PalAt(P, num9, wrap: false);
			double num10 = Math.Exp((0.0 - Math.Pow(num9 - 0.14 - 0.08 * Math.Sin(t * 0.5 * sp), 2.0)) / 0.01);
			double num11 = 0.85 + 0.15 * Math.Sin(rgbFxAxes3.A * 0.05 - t * 1.0 * sp + rgbFxAxes3.C * 0.02);
			RgbF a = RgbFxMath.Mix(in OFF, in b4, (0.25 + 0.75 * (1.0 - num9 * 0.8)) * num11);
			RgbF b2 = RgbFxMath.Mix(in P[0], in RgbFxMath.White, 0.3);
			RgbF a2 = RgbFxMath.Mix(in a, in b2, num10 * 0.6);
			return RgbFxMath.Mix(in a2, in RgbFxMath.White, RgbFxMath.Twinkle(l.K, t, 0.7 * sp, 0.2, 37.0) * RgbFxMath.Smooth(Clamp01((num9 - 0.55) / 0.35)) * 0.85);
		}
		case Motion.IsfahanG:
		{
			double num101 = ((D.X >= 0) ? 1 : (-1));
			double num102 = l.X - 200.0;
			double num103 = l.Y - 215.0;
			double num104 = Math.Sqrt(num102 * num102 + num103 * num103);
			double num105 = Math.Atan2(num103, num102);
			double num106 = num104 / 70.0 + 0.25 * Math.Cos(8.0 * (num105 - num101 * t * 0.05 * sp)) - t * 0.12 * sp;
			double num107 = RgbFxMath.Frac(num106);
			RgbF a = (((Math.Floor(num106) % 2.0 + 2.0) % 2.0 != 0.0) ? P[0] : P[1]);
			RgbF b2 = RgbFxMath.Mix(in OFF, in a, 0.85);
			return RgbFxMath.Mix(in b2, in P[2], Math.Exp((0.0 - Math.Min(num107, 1.0 - num107)) / 0.07) * 0.85);
		}
		case Motion.IsfahanS:
		{
			double num86 = ((D.X >= 0) ? 1 : (-1));
			double num87 = l.X - 200.0;
			double num88 = l.Y - 215.0;
			double num89 = Math.Sqrt(num87 * num87 + num88 * num88);
			double num90 = Math.Atan2(num88, num87);
			double d = num89 / 70.0 + 0.25 * Math.Cos(8.0 * (num90 - num86 * t * 0.05 * sp)) - t * 0.12 * sp;
			RgbF a = (((Math.Floor(d) % 2.0 + 2.0) % 2.0 != 0.0) ? P[0] : P[1]);
			RgbF b2 = RgbFxMath.Mix(in OFF, in a, 0.7);
			RgbF a2 = RgbFxMath.Mix(in P[2], in RgbFxMath.White, 0.3);
			return RgbFxMath.Mix(in b2, in a2, RgbFxMath.Twinkle(l.K, t, 0.9 * sp, 0.16, 41.0));
		}
		case Motion.ChaseS:
		{
			RgbFxAxes ax4 = RgbFxMath.Axes(in l, D);
			double num85 = Math.Min(1.0, RgbFxMath.Streak(in ax4, t, 0.35 * sp, 26.0, 70.0, 43.0));
			RgbF a = RgbFxMath.Mix(in OFF, in P[1], 0.12);
			RgbF b2 = RgbFxMath.Mix(in P[1], in P[0], num85);
			return RgbFxMath.Mix(in a, in b2, Math.Min(1.0, num85 * 1.15));
		}
		case Motion.ChaseG:
		{
			RgbFxAxes rgbFxAxes21 = RgbFxMath.Axes(in l, D);
			double t3 = Math.Pow(0.5 + 0.5 * Math.Cos(Math.PI * 2.0 * RgbFxMath.Frac(t * 0.2 * sp - rgbFxAxes21.A / rgbFxAxes21.Len)), 2.5);
			RgbF a = RgbFxMath.Mix(in OFF, in P[1], 0.22);
			RgbF b2 = RgbFxMath.Mix(in P[1], in P[0], t3);
			return RgbFxMath.Mix(in a, in b2, t3);
		}
		case Motion.SirenS:
		{
			double x6;
			double num76 = (HubOf(in l, out x6, out y2) ? AngOf(in l) : RgbFxMath.Frac(l.X / 400.0 + l.Y / 1430.0));
			double num77 = t * 0.3 * sp;
			double num78 = RgbFxMath.Frac(num76 - num77);
			double num79 = RgbFxMath.Frac(num76 - num77 - 0.5);
			num78 = Math.Min(num78, 1.0 - num78);
			num79 = Math.Min(num79, 1.0 - num79);
			RgbF a = RgbFxMath.Mix(in P[0], in P[1], 0.5);
			RgbF b2 = RgbFxMath.Mix(in OFF, in a, 0.06);
			RgbF a2 = RgbFxMath.Mix(in b2, in P[0], Math.Exp((0.0 - num78 * num78) / 0.006));
			return RgbFxMath.Mix(in a2, in P[1], Math.Exp((0.0 - num79 * num79) / 0.006));
		}
		case Motion.SirenG:
		{
			double x4;
			int num69 = ((l.X > (HubOf(in l, out x4, out y2) ? x4 : 150.0)) ? 1 : 0);
			double num70 = 0.5 + 0.5 * Math.Sin(t * 0.9 * sp * Math.PI);
			RgbF a = RgbFxMath.Mix(in OFF, in P[num69], 0.08);
			return RgbFxMath.Mix(in a, in P[num69], RgbFxMath.Smooth((num69 == 1) ? num70 : (1.0 - num70)));
		}
		case Motion.BeatS:
		{
			double num64 = l.X - 200.0;
			double num65 = l.Y - 215.0;
			double num66 = Math.Sqrt(num64 * num64 + num65 * num65) / 260.0;
			double num67 = RgbFxMath.Frac(t * (50.0 + 80.0 * SOf(sp)) / 60.0 + 0.16 - num66 * 0.35);
			double num68 = Math.Min(1.0, Math.Exp(0.0 - Math.Pow((num67 - 0.08) / 0.045, 2.0)) + 0.75 * Math.Exp(0.0 - Math.Pow((num67 - 0.27) / 0.045, 2.0)));
			RgbF a = RgbFxMath.Mix(in OFF, in P[1], 0.15);
			RgbF b2 = RgbFxMath.Mix(in P[1], in P[0], num68);
			return RgbFxMath.Mix(in a, in b2, 0.15 + 0.85 * num68);
		}
		case Motion.StormG:
		{
			double num62 = 0.5 + 0.25 * Math.Sin(l.X * 0.013 + t * 0.55 * sp) + 0.25 * Math.Sin(l.Y * 0.017 - t * 0.45 * sp + l.X * 0.006);
			double num63 = 0.5 + 0.5 * Math.Sin(t * 0.5 * sp + l.X * 0.004);
			RgbF a = RgbFxMath.PalAt(new RgbF[3]
			{
				P[0],
				P[1],
				P[2]
			}, num62, wrap: false);
			return RgbFxMath.Mix(in OFF, in a, 0.2 + 0.7 * RgbFxMath.Smooth(num62) * (0.7 + 0.3 * num63));
		}
		case Motion.StormS:
		{
			double num46 = 0.5 + 0.25 * Math.Sin(l.X * 0.013 + t * 0.55 * sp) + 0.25 * Math.Sin(l.Y * 0.017 - t * 0.45 * sp + l.X * 0.006);
			RgbF a = RgbFxMath.PalAt(new RgbF[3]
			{
				P[0],
				P[1],
				P[2]
			}, num46, wrap: false);
			RgbF a3 = RgbFxMath.Mix(in OFF, in a, 0.15 + 0.55 * RgbFxMath.Smooth(num46));
			double num47 = t * 0.45 * sp;
			double num48 = Math.Floor(num47);
			double num49 = RgbFxMath.Frac(num47);
			if (RgbFxMath.Hash(num48 * 5.1) < 0.5 && num49 < 0.25)
			{
				double num50 = 60.0 + RgbFxMath.Hash(num48 * 2.3) * 280.0 + 18.0 * Math.Sin(l.Y * 0.08 + num48 * 3.0);
				double num51 = (l.X - num50) * (l.X - num50);
				double num52 = ((num49 < 0.05 || (num49 > 0.09 && num49 < 0.15)) ? 1.0 : 0.3);
				a = RgbFxMath.Mix(in P[3], in RgbFxMath.White, 0.5);
				a3 = RgbFxMath.Mix(in a3, in a, Clamp01(num52 * (Math.Exp((0.0 - num51) / 200.0) + 0.3 * Math.Exp((0.0 - num51) / 4000.0))));
			}
			return a3;
		}
		case Motion.MaelstromG:
		{
			double num28 = ((D.X >= 0) ? 1 : (-1));
			double num29 = l.X - 200.0;
			double num30 = l.Y - 215.0;
			double num31 = Math.Atan2(num30, num29) / (Math.PI * 2.0);
			double num32 = Math.Sqrt(num29 * num29 + num30 * num30);
			double num33 = RgbFxMath.Frac(2.0 * num31 + num32 / 150.0 - num28 * t * 0.2 * sp);
			double num34 = Math.Pow(0.5 + 0.5 * Math.Cos(Math.PI * 2.0 * num33), 3.0);
			RgbF a = RgbFxMath.Mix(in OFF, in P[1], 0.35);
			RgbF b2 = RgbFxMath.PalAt(P, num33, wrap: true);
			return RgbFxMath.Mix(in a, in b2, 0.15 + 0.85 * num34);
		}
		case Motion.MaelstromS:
		{
			double num20 = ((D.X >= 0) ? 1 : (-1));
			double num21 = l.X - 200.0;
			double num22 = l.Y - 215.0;
			double num23 = Math.Atan2(num22, num21) / (Math.PI * 2.0);
			double num24 = Math.Sqrt(num21 * num21 + num22 * num22);
			double num25 = RgbFxMath.Frac(2.0 * num23 + num24 / 150.0 - num20 * t * 0.2 * sp);
			double num26 = Math.Pow(0.5 + 0.5 * Math.Cos(Math.PI * 2.0 * num25), 3.0);
			RgbF a = RgbFxMath.Mix(in OFF, in P[1], 0.3);
			RgbF b2 = RgbFxMath.PalAt(P, num25, wrap: true);
			RgbF a2 = RgbFxMath.Mix(in a, in b2, 0.1 + 0.7 * num26);
			return RgbFxMath.Mix(in a2, in RgbFxMath.White, RgbFxMath.Twinkle(l.K, t, 1.2 * sp, 0.25, 53.0) * num26 * 0.85);
		}
		case Motion.DuotoneG:
		{
			double num12 = (double)((D.X >= 0) ? 1 : (-1)) * t * 0.18 * sp;
			double num13 = ((l.X - 200.0) * Math.Cos(num12) + (l.Y - 215.0) * Math.Sin(num12)) / 240.0;
			double num14 = RgbFxMath.Smooth(Clamp01(0.5 + num13 + 0.12 * Math.Sin(t * 0.4 * sp)));
			RgbF b5 = RgbFxMath.Mix(in P[0], in P[1], num14);
			RgbF a = RgbFxMath.Mix(in OFF, in b5, 1.0 - 0.45 * Clamp01(Math.Abs(num13) * 1.6));
			RgbF b2 = RgbFxMath.Mix(in b5, in RgbFxMath.White, 0.5);
			return RgbFxMath.Mix(in a, in b2, Math.Exp(0.0 - Math.Pow((num14 - 0.5) / 0.12, 2.0)) * 0.7);
		}
		case Motion.DuotoneS:
		{
			double num = (double)((D.X >= 0) ? 1 : (-1)) * t * 0.18 * sp;
			double num2 = ((l.X - 200.0) * Math.Cos(num) + (l.Y - 215.0) * Math.Sin(num)) / 240.0;
			double num3 = RgbFxMath.Smooth(Clamp01(0.5 + num2 + 0.12 * Math.Sin(t * 0.4 * sp)));
			RgbF b = RgbFxMath.Mix(in P[0], in P[1], num3);
			double num4 = Math.Exp(0.0 - Math.Pow((num3 - 0.5) / 0.14, 2.0));
			RgbF a = RgbFxMath.Mix(in OFF, in b, 0.5);
			RgbF b2 = RgbFxMath.Mix(in b, in RgbFxMath.White, 0.45);
			return RgbFxMath.Mix(in a, in b2, RgbFxMath.Twinkle(l.K, t, 1.4 * sp, 0.45, 59.0) * num4);
		}
		default:
			return OFF;
		}
	}

	private static double Clamp01(double v)
	{
		if (!(v < 0.0))
		{
			if (!(v > 1.0))
			{
				return v;
			}
			return 1.0;
		}
		return 0.0;
	}

	private static bool HubOf(in RgbFxPoint l, out double x, out double y)
	{
		if (l.X > 286.0 && l.X < 374.0)
		{
			x = 330.0;
			y = ((l.Y < 123.0) ? 76 : ((l.Y < 217.0) ? 170 : 264));
			return true;
		}
		if ((l.X - 150.0) * (l.X - 150.0) + (l.Y - 112.0) * (l.Y - 112.0) < 2025.0)
		{
			x = 150.0;
			y = 112.0;
			return true;
		}
		x = (y = 0.0);
		return false;
	}
}
