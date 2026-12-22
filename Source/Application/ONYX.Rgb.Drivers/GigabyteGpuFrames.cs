using System;
using System.Collections.Generic;
using System.Linq;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.Rgb.Drivers;

public static class GigabyteGpuFrames
{
	public const string VariantFusion1 = "fusion1";

	public const string VariantFusion2 = "fusion2";

	public const string VariantBlackwell = "fusion2_blackwell";

	public const string LayoutFusion1 = "single";

	public const string LayoutFusion2 = "fusion2_5zone";

	public const string VariantFusion2Elite = "fusion2_elite";

	public const string LayoutFusion2Elite = "aorus_4060ti_elite";

	public const string ElitePci = "10DE:2803:1458:40F0";

	public const int EliteUiZones = 4;

	public const int Fusion2Len = 8;

	public const int BlackwellLen = 64;

	public const int ReplyLen = 4;

	public const int Fusion2Zones = 5;

	public const byte F1Static = 1;

	public const byte F1Breath = 2;

	public const byte F1ColourCycle = 16;

	public const byte F1Spectrum = 17;

	public const byte F2Static = 1;

	public const byte F2Breath = 2;

	public const byte F2ColourCycle = 3;

	public const byte BwOffOrDirect = 0;

	public const byte BwStatic = 1;

	public const byte BwBreath = 2;

	public const byte BwColourCycle = 5;

	public const byte BwWave = 6;

	public const byte BwColourShift = 8;

	public const byte BwDazzle = 10;

	public const byte BwClaws = 12;

	public const byte BwRegEffect = 18;

	public const byte BwRegDirect = 22;

	public const byte FusionMaxBright = 99;

	public const byte BwMaxBright = 10;

	public const byte F1StaticSpeed = 5;

	private static readonly BlackwellLayout[] Layouts = new BlackwellLayout[6]
	{
		new BlackwellLayout(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qW(), new string[1] { _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qw() }, new int[1], new int[1], HasWave: false, HasDazzle: false, HasClaws: false, 12, NoDirect: false),
		new BlackwellLayout(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qX(), new string[4]
		{
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qx(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qY(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qy(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qw()
		}, new int[6] { 0, 1, 2, 3, 4, 5 }, new int[6] { 0, 1, 2, 3, 3, 3 }, HasWave: true, HasDazzle: true, HasClaws: false, 12, NoDirect: false),
		new BlackwellLayout(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qZ(), new string[2]
		{
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qz(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.RA()
		}, new int[3] { 0, 1, 2 }, new int[3] { 0, 1, 1 }, HasWave: true, HasDazzle: true, HasClaws: false, 12, NoDirect: false),
		new BlackwellLayout(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ra(), new string[4]
		{
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.RB(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Rb(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.RC(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Rc()
		}, new int[4] { 1, 2, 3, 4 }, new int[4] { 0, 1, 2, 3 }, HasWave: true, HasDazzle: false, HasClaws: false, 12, NoDirect: false),
		new BlackwellLayout(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.RD(), new string[5]
		{
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qx(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qY(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Rd(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Rc(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.RC()
		}, new int[6] { 0, 1, 2, 3, 4, 5 }, new int[6] { 0, 1, 2, 3, 4, 4 }, HasWave: true, HasDazzle: true, HasClaws: true, 11, NoDirect: false),
		new BlackwellLayout(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.RE(), new string[5]
		{
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qx(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qY(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Rd(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.RA(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Rc()
		}, new int[6] { 0, 1, 2, 3, 4, 5 }, new int[6] { 0, 1, 2, 3, 4, 4 }, HasWave: true, HasDazzle: true, HasClaws: false, 11, NoDirect: true)
	};

	public static IReadOnlyList<BlackwellLayout> AllBlackwellLayouts => Layouts;

	public static BlackwellLayout? LayoutFor(string? id)
	{
		BlackwellLayout[] layouts = Layouts;
		foreach (BlackwellLayout blackwellLayout in layouts)
		{
			if (string.Equals(blackwellLayout.Id, id, StringComparison.Ordinal))
			{
				return blackwellLayout;
			}
		}
		return null;
	}

	public static bool TryVariant(GpuAllowRow row, out GigabyteGpuVariant v)
	{
		v = GigabyteGpuVariant.Fusion1;
		if ((object)row == null || row.Family != RgbFamily.GigabyteGpu)
		{
			return false;
		}
		string variant = row.Variant;
		if (!(variant == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EC()))
		{
			if (!(variant == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ec()))
			{
				if (!(variant == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ED()))
				{
					if (variant == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dy())
					{
						v = GigabyteGpuVariant.Fusion2Elite;
						if (row.Quad.ToString() == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dZ() && row.Bus == GpuBusType.Nv && row.Addr7 == 113 && row.Layout == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dz())
						{
							return row.WriteLen == 8;
						}
						return false;
					}
					return false;
				}
				v = GigabyteGpuVariant.Blackwell;
				if ((object)LayoutFor(row.Layout) != null)
				{
					return row.WriteLen == 64;
				}
				return false;
			}
			v = GigabyteGpuVariant.Fusion2;
			if (row.Layout == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qq())
			{
				return row.WriteLen == 8;
			}
			return false;
		}
		v = GigabyteGpuVariant.Fusion1;
		if (row.Layout == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qQ())
		{
			if (row.WriteLen != 4)
			{
				return row.WriteLen == 8;
			}
			return true;
		}
		return false;
	}

	public static byte[] FusionQuery(int writeLen)
	{
		if (writeLen != 4 && writeLen != 8)
		{
			throw new ArgumentOutOfRangeException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dv());
		}
		byte[] array = new byte[writeLen];
		array[0] = 171;
		return array;
	}

	public static byte[] BlackwellQuery()
	{
		byte[] array = new byte[64];
		array[0] = 16;
		array[1] = 1;
		return array;
	}

	public static bool FusionReplyOk(ReadOnlySpan<byte> r)
	{
		if (r.Length < 4 || r[0] != 171)
		{
			return false;
		}
		if (r[1] == 171 && r[2] == 171 && r[3] == 171)
		{
			return false;
		}
		byte b = r[1];
		if ((uint)(b - 16) <= 2u || b == 20)
		{
			return true;
		}
		return false;
	}

	public static bool BlackwellReplyOk(ReadOnlySpan<byte> r)
	{
		if (r.Length >= 4 && r[0] == 1 && (r[1] == 1 || r[1] == 2))
		{
			return r[2] == 1;
		}
		return false;
	}

	public static byte FusionBright(int pct)
	{
		return (byte)Math.Clamp(RgbMath.RoundHalfUp((double)(Math.Clamp(pct, 0, 100) * 99) / 100.0), 0, 99);
	}

	public static byte BlackwellBright(int pct)
	{
		return (byte)Math.Clamp(Math.Max(1, RgbMath.RoundHalfUp((double)Math.Clamp(pct, 0, 100) / 10.0)), 1, 10);
	}

	public static byte Fusion1Speed(int s)
	{
		return (byte)Math.Clamp(RgbMath.RoundHalfUp((double)(Math.Clamp(s, 0, 100) * 9) / 100.0), 0, 9);
	}

	public static byte Fusion2Speed(int s)
	{
		return (byte)Math.Clamp(RgbMath.RoundHalfUp((double)(Math.Clamp(s, 0, 100) * 5) / 100.0), 0, 5);
	}

	public static byte BlackwellSpeed(int s)
	{
		return (byte)Math.Clamp(1 + RgbMath.RoundHalfUp((double)(Math.Clamp(s, 0, 100) * 5) / 100.0), 1, 6);
	}

	public static byte[] Fusion1Mode(int writeLen, byte mode, byte speed, byte bright)
	{
		byte[] array = FusionFrame(writeLen);
		array[0] = 136;
		array[1] = mode;
		array[2] = speed;
		array[3] = bright;
		return array;
	}

	public static byte[] Fusion1Colour(int writeLen, Rgb8 c)
	{
		byte[] array = FusionFrame(writeLen);
		array[0] = 64;
		array[1] = c.R;
		array[2] = c.G;
		array[3] = c.B;
		return array;
	}

	private static byte[] FusionFrame(int writeLen)
	{
		if (writeLen != 4 && writeLen != 8)
		{
			throw new ArgumentOutOfRangeException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dv());
		}
		return new byte[writeLen];
	}

	public static byte[] Fusion2Mode(byte mode, byte speed, byte bright, byte flag, byte zone)
	{
		return new byte[8] { 136, mode, speed, bright, flag, zone, 0, 0 };
	}

	public static List<byte[]> Fusion2Sequence(byte mode, byte speed, byte bright, byte flag, IReadOnlyList<Rgb8> colours, bool withColour)
	{
		if (colours == null || colours.Count != 5)
		{
			throw new ArgumentException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qR(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qr());
		}
		List<byte[]> list = new List<byte[]>(withColour ? 10 : 5);
		for (int i = 0; i < 5; i++)
		{
			list.Add(Fusion2Mode(mode, speed, bright, flag, (byte)(i + 1)));
			if (withColour)
			{
				if (i <= 1)
				{
					Rgb8 rgb = colours[0];
					Rgb8 rgb2 = colours[1];
					list.Add(new byte[8] { 176, mode, rgb.R, rgb.G, rgb.B, rgb2.R, rgb2.G, rgb2.B });
				}
				else if (i == 2)
				{
					Rgb8 rgb3 = colours[2];
					list.Add(new byte[8] { 177, mode, rgb3.R, rgb3.G, rgb3.B, 0, 0, 0 });
				}
				else
				{
					Rgb8 rgb4 = colours[i];
					list.Add(new byte[8]
					{
						64,
						rgb4.R,
						rgb4.G,
						rgb4.B,
						(byte)(i + 1),
						0,
						0,
						0
					});
				}
			}
		}
		return list;
	}

	public static List<byte[]> EliteInit()
	{
		return (from z in Enumerable.Range(0, 8)
			select Fusion2Mode(1, 6, 99, 8, (byte)z)).ToList();
	}

	public static List<byte[]> EliteSequence(IReadOnlyList<Rgb8> colours)
	{
		if (colours == null || colours.Count != 4)
		{
			throw new ArgumentException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qS(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qr());
		}
		Rgb8 rgb = colours[0];
		Rgb8 rgb2 = colours[1];
		Rgb8 rgb3 = colours[2];
		Rgb8 rgb4 = colours[3];
		List<byte[]> list = new List<byte[]>();
		list.Add(Fusion2Mode(1, 6, 99, 8, 0));
		list.Add(new byte[8] { 176, 1, rgb.R, rgb.G, rgb.B, rgb2.R, rgb2.G, rgb2.B });
		list.Add(new byte[8] { 177, 1, rgb3.R, rgb3.G, rgb3.B, 0, 0, 0 });
		list.Add(new byte[8] { 178, 1, 0, 0, 0, 0, 0, 0 });
		list.Add(new byte[8] { 179, 1, 0, 0, 0, 0, 0, 0 });
		list.Add(new byte[8] { 188, 1, rgb4.R, rgb4.G, rgb4.B, 0, 0, 0 });
		list.Add(new byte[8] { 189, 1, 0, 0, 0, 0, 0, 0 });
		list.Add(new byte[8] { 190, 1, 0, 0, 0, 0, 0, 0 });
		list.Add(new byte[8] { 191, 1, 0, 0, 0, 0, 0, 0 });
		return list;
	}

	public static byte[] BlackwellFrame(byte reg, byte mode, byte speed, byte bright, Rgb8 zoneColour, int hwZone, IReadOnlyList<Rgb8>? extra = null, int extraOffset = 12)
	{
		if (reg != 18 && reg != 22)
		{
			throw new ArgumentOutOfRangeException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qs(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qT());
		}
		if (hwZone < 0 || hwZone > 7)
		{
			throw new ArgumentOutOfRangeException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qt());
		}
		if (extraOffset != 11 && extraOffset != 12)
		{
			throw new ArgumentOutOfRangeException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qU());
		}
		byte[] array = new byte[64];
		array[0] = reg;
		array[1] = 1;
		array[2] = mode;
		array[3] = speed;
		array[4] = bright;
		Rgb8 rgb = zoneColour;
		int num = 0;
		if (reg == 18 && (mode == 8 || mode == 10))
		{
			if (extra == null || extra.Count < 1 || extra.Count > 8)
			{
				throw new ArgumentException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qu(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qV());
			}
			num = extra.Count;
			rgb = extra[0];
		}
		else if (extra != null && extra.Count > 0)
		{
			throw new ArgumentException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qv(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qV());
		}
		array[5] = rgb.R;
		array[6] = rgb.G;
		array[7] = rgb.B;
		array[8] = 0;
		array[9] = (byte)hwZone;
		array[10] = (byte)num;
		for (int i = 0; i < num; i++)
		{
			Rgb8 rgb2 = extra[i];
			array[extraOffset + 3 * i] = rgb2.R;
			array[extraOffset + 3 * i + 1] = rgb2.G;
			array[extraOffset + 3 * i + 2] = rgb2.B;
		}
		return array;
	}

	public static byte[] BlackwellStatic(Rgb8 c, byte bright, int hwZone)
	{
		return BlackwellFrame(18, 1, 0, bright, c, hwZone);
	}

	public static byte[] BlackwellDirect(Rgb8 c, int hwZone)
	{
		return BlackwellFrame(22, 0, 0, 10, c, hwZone);
	}

	public static byte[] BlackwellOff(int hwZone)
	{
		return BlackwellFrame(18, 0, 0, 10, Rgb8.Black, hwZone);
	}
}
