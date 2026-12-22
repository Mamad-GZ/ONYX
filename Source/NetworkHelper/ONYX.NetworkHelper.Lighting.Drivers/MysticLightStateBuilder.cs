using System;
using System.Collections.Generic;
using System.Linq;
using ONYX.Rgb;

namespace ONYX.NetworkHelper.Lighting.Drivers;

internal static class MysticLightStateBuilder
{
	public const byte Report52 = 82;

	public const byte Report53 = 83;

	public const byte Report50 = 80;

	public const byte Report51 = 81;

	public const byte ReportCmd = 1;

	public const int Len185 = 185;

	public const int Len162 = 162;

	public const int Len53 = 725;

	public const int Len50 = 290;

	public const int Len51 = 727;

	public const int LenCmd = 64;

	public const int ProbeLen = 200;

	public const int Master185 = 74;

	public const int Master162 = 41;

	public const int Save185 = 184;

	public const int Save162 = 161;

	public const byte EffectStatic = 1;

	public const byte EffectBreath = 2;

	public const byte EffectColorShift = 22;

	public const byte EffectRainbowWave = 26;

	public const byte EffectPerLed = 37;

	public const byte OpAprom = 176;

	public const byte OpLdrom = 182;

	public const int PerLedSlots = 240;

	public const int SyncSlotsRainbow1 = 40;

	public const int SyncSlotsRainbow2 = 40;

	public const int SyncSlotsSlot53 = 120;

	public const int Slots761 = 240;

	public const int FollowAbove185 = 5;

	public const int FollowAbove162 = 4;

	public static readonly MysticZoneSetting Off = new MysticZoneSetting(1, Rgb8.Black, 0, 0, Custom: true);

	public static MysticZoneSetting FromIntent(in RgbHwIntent i)
	{
		int speed = SpeedByte(i.Speed);
		int bright = BrightByte(i.Bright);
		return i.Mode switch
		{
			HwMode.Static => new MysticZoneSetting(1, i.Color, 0, bright, Custom: true), 
			HwMode.Breath => new MysticZoneSetting(2, i.Color, speed, bright, Custom: true), 
			HwMode.Cycle => new MysticZoneSetting(22, Rgb8.Black, speed, bright, Custom: false), 
			HwMode.Rainbow => new MysticZoneSetting(26, Rgb8.Black, speed, bright, Custom: false), 
			_ => Off, 
		};
	}

	public static MysticZoneSetting StaticOf(Rgb8 c)
	{
		return new MysticZoneSetting(1, c, 0, 10, Custom: true);
	}

	public static int SpeedByte(int pct)
	{
		return Math.Clamp(RgbMath.RoundHalfUp((double)Math.Clamp(pct, 0, 100) / 50.0), 0, 2);
	}

	public static int BrightByte(int pct)
	{
		return Math.Clamp(RgbMath.RoundHalfUp((double)Math.Clamp(pct, 0, 100) / 10.0), 0, 10);
	}

	public static MysticZone MasterSource(IReadOnlyList<MysticZone> zones)
	{
		if (zones.Contains(MysticZone.Onboard))
		{
			return MysticZone.Onboard;
		}
		MysticZone[] array = new MysticZone[4]
		{
			MysticZone.Jrgb1,
			MysticZone.Jrgb2,
			MysticZone.Pipe1,
			MysticZone.Pipe2
		};
		foreach (MysticZone mysticZone in array)
		{
			if (zones.Contains(mysticZone))
			{
				return mysticZone;
			}
		}
		return zones[0];
	}

	public static byte[] Build185(MysticBoard185 b, ReadOnlySpan<byte> baseline, IReadOnlyList<MysticZoneSetting?> settings)
	{
		if (baseline.Length != 185 || baseline[0] != 82)
		{
			throw new ArgumentException("baseline is not a 185-byte 0x52 report", "baseline");
		}
		byte[] array = baseline.ToArray();
		array[184] = 0;
		foreach (MysticZone zone in b.Zones)
		{
			MysticZoneSetting st = Need(settings, zone);
			switch (zone)
			{
			case MysticZone.Jrgb1:
				Ordinary(array, baseline, 1, st, 0);
				break;
			case MysticZone.Pipe1:
				Ordinary(array, baseline, 11, st, 0);
				break;
			case MysticZone.Pipe2:
				Ordinary(array, baseline, 21, st, 0);
				break;
			case MysticZone.Jrainbow1:
				Ordinary(array, baseline, 31, st, 0);
				break;
			case MysticZone.Jrainbow2:
				Ordinary(array, baseline, 42, st, 0);
				break;
			case MysticZone.Jrainbow3:
				Ordinary(array, baseline, 53, st, 4);
				break;
			case MysticZone.Jcorsair:
				Corsair(array, baseline, 53, st);
				break;
			case MysticZone.Jrgb2:
				if (b.Mixed)
				{
					Ordinary(array, baseline, 134, st, 0);
				}
				Ordinary(array, baseline, 174, st, 0);
				break;
			case MysticZone.Onboard:
			{
				for (int i = 1; i <= b.Onboard; i++)
				{
					int off = ((b.Mixed && i == 6) ? 64 : (74 + 10 * i));
					if (st.Effect <= 5)
					{
						Ordinary(array, baseline, off, st, 0);
					}
					else
					{
						ColourOnly(array, off, st);
					}
				}
				break;
			}
			default:
				throw new ArgumentException("zone " + zone.ToString() + " is not a 185 zone");
			}
		}
		Master(array, 74, Need(settings, MasterSource(b.Zones)), 5, is185: true);
		return array;
	}

	public static byte[] Build162(MysticBoard162 b, ReadOnlySpan<byte> baseline, IReadOnlyList<MysticZoneSetting?> settings)
	{
		if (baseline.Length != 162 || baseline[0] != 82)
		{
			throw new ArgumentException("baseline is not a 162-byte 0x52 report", "baseline");
		}
		byte[] array = baseline.ToArray();
		array[161] = 0;
		foreach (MysticZone zone in b.Zones)
		{
			MysticZoneSetting st = Need(settings, zone);
			switch (zone)
			{
			case MysticZone.Jrgb1:
				Header162(array, baseline, 1, st);
				break;
			case MysticZone.Jrainbow1:
				Header162(array, baseline, 11, st);
				break;
			case MysticZone.Jcorsair:
				Header162(array, baseline, 21, st);
				break;
			case MysticZone.Jrgb2:
				Header162(array, baseline, 151, st);
				break;
			case MysticZone.Jrainbow2:
				if (b.Slot141 != MysticSlot141.Jrainbow2)
				{
					throw new ArgumentException("JRAINBOW2 listed without slot 141");
				}
				Header162(array, baseline, 141, st);
				break;
			case MysticZone.Onboard:
			{
				for (int i = 0; i < b.Onboard; i++)
				{
					int num = 51 + 10 * i;
					if (st.Effect <= 4)
					{
						Rgb8 wireColor = st.WireColor;
						array[num] = st.Effect;
						PutColour(array, num, wireColor);
						array[num + 4] = (byte)((st.Bright << 2) | st.Speed);
						array[num + 8] = (byte)((baseline[num + 8] & 0x7F) | (st.Custom ? 128 : 0));
						array[num + 9] = 0;
					}
					else
					{
						ColourOnly(array, num, st);
					}
				}
				break;
			}
			default:
				throw new ArgumentException("zone " + zone.ToString() + " is not a 162 zone");
			}
		}
		Master(array, 41, Need(settings, MasterSource(b.Zones)), 4, is185: false);
		return array;
	}

	public static byte[] EnableSync185()
	{
		byte[] array = new byte[185];
		array[0] = 82;
		EnableBlock(array, 1, 8, 128);
		EnableBlock(array, 11, 42, 128);
		EnableBlock(array, 21, 42, 128);
		EnableBlock(array, 31, 41, 128);
		array[41] = 40;
		EnableBlock(array, 42, 41, 128);
		array[52] = 40;
		EnableBlock(array, 53, 41, 130);
		array[63] = 120;
		EnableBlock(array, 64, 40, 128);
		EnableBlock(array, 74, 169, 191);
		array[74] = 37;
		for (int i = 1; i <= 9; i++)
		{
			EnableBlock(array, 74 + 10 * i, 40, 128);
		}
		EnableBlock(array, 174, 42, 128);
		array[184] = 0;
		return array;
	}

	public static byte[] Frame185(MysticBoard185 b, IReadOnlyList<MysticZonePlan> plan, ReadOnlySpan<Rgb8> frame)
	{
		byte[] array = new byte[725];
		array[0] = 83;
		array[1] = 37;
		array[2] = 6;
		int onboard = b.Onboard;
		int pipe = b.Pipe1;
		int pipe2 = b.Pipe2;
		int jrgb = b.Jrgb;
		int num = onboard + pipe + pipe2 + jrgb;
		foreach (MysticZonePlan item2 in plan)
		{
			(int, int) tuple;
			switch (item2.Zone)
			{
			case MysticZone.Onboard:
				tuple = (0, onboard);
				break;
			case MysticZone.Pipe1:
				tuple = (onboard, pipe);
				break;
			case MysticZone.Pipe2:
				tuple = (onboard + pipe, pipe2);
				break;
			case MysticZone.Jrgb1:
				tuple = (onboard + pipe + pipe2, (jrgb >= 1) ? 1 : 0);
				break;
			case MysticZone.Jrgb2:
				tuple = (onboard + pipe + pipe2 + 1, (jrgb >= 2) ? 1 : 0);
				break;
			case MysticZone.Jrainbow1:
				tuple = (num, 40);
				break;
			case MysticZone.Jrainbow2:
				tuple = (num + 40, 40);
				break;
			case MysticZone.Jrainbow3:
			case MysticZone.Jcorsair:
				tuple = (num + 40 + 40, 120);
				break;
			default:
				tuple = (0, 0);
				break;
			}
			(int, int) tuple2 = tuple;
			int item = tuple2.Item1;
			int num2 = Math.Min(tuple2.Item2, item2.LedCount);
			for (int i = 0; i < num2; i++)
			{
				int num3 = item + i;
				int num4 = item2.FrameStart + i;
				if (num3 >= 240 || num4 >= frame.Length)
				{
					break;
				}
				Rgb8 rgb = frame[num4];
				array[5 + 3 * num3] = rgb.R;
				array[6 + 3 * num3] = rgb.G;
				array[7 + 3 * num3] = rgb.B;
			}
		}
		return array;
	}

	public static byte[] Config761()
	{
		return Config761(default);
	}

	public static byte[] Config761(ReadOnlySpan<byte> board, Mystic761Profile? profile = null)
	{
		byte[] array = new byte[290];
		array[0] = 80;
		byte[] array2 = new byte[16]
		{
			9, 255, 0, 0, 0, 255, 0, 0, 0, 255,
			255, 255, 255, 3, 21, 120
		};
		for (int i = 0; i < 4; i++)
		{
			array2.CopyTo(array, 1 + 16 * i);
		}
		for (int j = 4; j < 17; j++)
		{
			array[1 + 16 * j + 15] = 30;
		}
		new byte[16]
		{
			9, 255, 0, 0, 0, 255, 0, 0, 0, 255,
			255, 255, 255, 3, 149, 30
		}.CopyTo(array, 273);
		array[289] = 0;
		if (board.Length >= 290 && board[0] == 80)
		{
			board.Slice(65, 208).CopyTo(array.AsSpan(65, 208));
		}
		if ((object)profile != null && profile.HasJrgb && board.Length >= 290 && board[0] == 80)
		{
			board.Slice(49, 16).CopyTo(array.AsSpan(49, 16));
			array2.CopyTo(array, 145);
			array[158] = 0;
			array[160] = 1;
		}
		if ((object)profile != null && !profile.ProB850P && (object)profile.WaveProfile != null && board.Length == 290 && board[0] == 80)
		{
			byte[] array3 = board.ToArray();
			for (int k = 0; k < 4; k++)
			{
				array.AsSpan(1 + profile.Row(k) * 16, 16).CopyTo(array3.AsSpan(1 + profile.Row(k) * 16, 16));
			}
			array3[289] = 0;
			return array3;
		}
		return array;
	}

	public static (byte H0, byte H1) Header761(int zoneIndex, Mystic761Profile? profile = null)
	{
		return zoneIndex switch
		{
			0 => (H0: (byte)4, H1: (byte)0), 
			1 => (H0: (byte)4, H1: (byte)1), 
			2 => (H0: (byte)4, H1: (byte)2), 
			3 => (H0: (byte)(((object)profile != null && profile.HasJrgb) ? 2 : 8), H1: (byte)0), 
			_ => throw new ArgumentOutOfRangeException("zoneIndex"), 
		};
	}

	public static byte[] Frame761(int zoneIndex, ReadOnlySpan<Rgb8> leds, int count = 240, Mystic761Profile? profile = null)
	{
		if ((count < 1 || count > 240) ? true : false)
		{
			throw new ArgumentOutOfRangeException("count");
		}
		if ((object)profile != null && profile.HasJrgb && zoneIndex == 3)
		{
			count = 1;
		}
		(byte H0, byte H1) tuple = Header761(zoneIndex, profile);
		byte item = tuple.H0;
		byte item2 = tuple.H1;
		byte[] array = new byte[727];
		array[0] = 81;
		array[1] = 9;
		array[2] = item;
		array[3] = item2;
		array[6] = (byte)count;
		int num = Math.Min(leds.Length, count);
		for (int i = 0; i < num; i++)
		{
			array[7 + 3 * i] = leds[i].R;
			array[8 + 3 * i] = leds[i].G;
			array[9 + 3 * i] = leds[i].B;
		}
		return array;
	}

	public static byte[] FirmwareQuery(byte opcode)
	{
		byte[] array = new byte[64];
		array[0] = 1;
		array[1] = opcode;
		for (int i = 2; i < 64; i++)
		{
			array[i] = 204;
		}
		return array;
	}

	public static byte[] ProbeRequest(byte reportId, int len)
	{
		byte[] array = new byte[len];
		array[0] = reportId;
		return array;
	}

	private static MysticZoneSetting Need(IReadOnlyList<MysticZoneSetting?> s, MysticZone z)
	{
		int num = (int)z;
		if (num < s.Count)
		{
			MysticZoneSetting? mysticZoneSetting = s[num];
			if (mysticZoneSetting.HasValue)
			{
				return mysticZoneSetting.GetValueOrDefault();
			}
		}
		throw new ArgumentException("no setting for listed zone " + z);
	}

	private static void Ordinary(byte[] o, ReadOnlySpan<byte> baseline, int off, MysticZoneSetting st, byte byte9)
	{
		o[off] = st.Effect;
		PutColour(o, off, st.WireColor);
		o[off + 4] = (byte)((st.Bright << 2) | st.Speed);
		o[off + 8] = (byte)((baseline[off + 8] & 0x7F) | (st.Custom ? 128 : 0));
		o[off + 9] = byte9;
	}

	private static void Corsair(byte[] o, ReadOnlySpan<byte> baseline, int off, MysticZoneSetting st)
	{
		Rgb8 wireColor = st.WireColor;
		o[off] = st.Effect;
		o[off + 1] = wireColor.R;
		o[off + 2] = wireColor.G;
		o[off + 3] = wireColor.B;
		o[off + 4] = (byte)((st.Bright << 2) | st.Speed);
		o[off + 8] = (byte)((baseline[off + 8] & 0x7F) | (st.Custom ? 128 : 0));
	}

	private static void Header162(byte[] o, ReadOnlySpan<byte> baseline, int off, MysticZoneSetting st)
	{
		bool flag = st.Effect > 4;
		o[off] = st.Effect;
		PutColour(o, off, st.WireColor);
		o[off + 4] = (byte)((st.Bright << 2) | st.Speed | (flag ? 128 : 0));
		o[off + 8] = (byte)((uint)((baseline[off + 8] & 0x7E) | (st.Custom ? 128 : 0)) | (flag ? 1u : 0u));
		o[off + 9] = 0;
	}

	private static void Master(byte[] o, int m, MysticZoneSetting st, int followAbove, bool is185)
	{
		bool flag = st.Effect > followAbove;
		o[m] = st.Effect;
		PutColour(o, m, st.WireColor);
		o[m + 4] = (byte)((st.Bright << 2) | st.Speed | (flag ? 128 : 0));
		o[m + 8] = (is185 ? ((byte)(1 | (st.Custom ? 128 : 0) | (flag ? 48 : 0))) : ((byte)((uint)(st.Custom ? 128 : 0) | (flag ? 1u : 0u))));
		o[m + 9] = 0;
	}

	private static void ColourOnly(byte[] o, int off, MysticZoneSetting st)
	{
		PutColour(o, off, st.WireColor);
	}

	private static void PutColour(byte[] o, int off, Rgb8 c)
	{
		o[off + 1] = c.R;
		o[off + 2] = c.G;
		o[off + 3] = c.B;
		o[off + 5] = c.R;
		o[off + 6] = c.G;
		o[off + 7] = c.B;
	}

	private static void EnableBlock(byte[] s, int off, byte b4, byte b8)
	{
		s[off] = 1;
		s[off + 4] = b4;
		s[off + 8] = b8;
	}
}
