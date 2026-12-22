using System;
using System.Collections.Generic;

namespace ONYX.Rgb.Drivers;

public static class MsiGpuSeq
{
	public const byte ModeOff = 1;

	public const byte ModeStatic = 19;

	public const byte ModeBreath = 4;

	public const byte ModeCycle = 7;

	public const byte ModeRainbow = 8;

	public const byte ModeIdle = 28;

	public const byte SpeedSlow = 4;

	public const byte SpeedMedium = 2;

	public const byte SpeedFast = 1;

	public static bool IsSentMode(byte v, bool v2)
	{
		bool flag;
		switch (v)
		{
		case 1:
		case 4:
		case 7:
		case 8:
		case 19:
			flag = true;
			break;
		default:
			flag = false;
			break;
		}
		if (!flag)
		{
			if (v2)
			{
				return v == 28;
			}
			return false;
		}
		return true;
	}

	public static bool IsBrightReg(byte v, bool v2)
	{
		if (v % 20 == 0 && v <= 100)
		{
			if (v2)
			{
				return v >= 20;
			}
			return true;
		}
		return false;
	}

	public static int Level(int pct, bool v2)
	{
		int num = Math.Clamp(pct, 0, 100);
		int value = (num + 10) / 20;
		if (!v2)
		{
			return Math.Clamp(value, 0, 5);
		}
		if (num != 0)
		{
			return Math.Clamp(value, 1, 5);
		}
		return 0;
	}

	public static byte SpeedByte(int speed)
	{
		int num = Math.Clamp(speed, 0, 100);
		if (num > 33)
		{
			if (num > 66)
			{
				return 1;
			}
			return 2;
		}
		return 4;
	}

	public static List<GpuOp> V1Set(byte mode, int level, byte speed, Rgb8 colour, bool startFlag = true)
	{
		List<GpuOp> list = new List<GpuOp>();
		if (mode == 1)
		{
			list.Add(GpuOp.WriteByteData(34, 1));
			return list;
		}
		list.Add(GpuOp.WriteByteData(54, (byte)(Math.Clamp(level, 0, 5) * 20)));
		if (mode != 19)
		{
			list.Add(GpuOp.WriteByteData(56, speed));
		}
		list.Add(GpuOp.WriteByteData(34, mode));
		if ((mode == 4 || mode == 19) ? true : false)
		{
			list.AddRange(V1ColourFrame(colour, startFlag));
		}
		return list;
	}

	public static List<GpuOp> V1ColourFrame(Rgb8 c, bool startFlag = true)
	{
		List<GpuOp> list = new List<GpuOp>();
		if (startFlag)
		{
			list.Add(GpuOp.WriteByteData(38, 0));
		}
		list.Add(GpuOp.WriteByteData(48, c.R));
		list.Add(GpuOp.WriteByteData(49, c.G));
		list.Add(GpuOp.WriteByteData(50, c.B));
		return list;
	}

	public static List<GpuOp> V2Set(byte mode, int level, byte speed, byte? reg46, Rgb8? single, params Rgb8[] slots)
	{
		List<GpuOp> list = new List<GpuOp>();
		if (mode == 8 && reg46.HasValue)
		{
			list.Add(GpuOp.WriteByteData(70, reg46.Value));
		}
		list.Add(GpuOp.WriteByteData(46, 0));
		list.Add(GpuOp.WriteByteData(34, 28));
		switch (mode)
		{
		case 1:
			list.Add(GpuOp.WriteByteData(34, 1));
			return list;
		case 7:
			if (reg46.HasValue)
			{
				list.Add(GpuOp.WriteByteData(70, reg46.Value));
			}
			break;
		}
		if (single.HasValue)
		{
			list.Add(GpuOp.WriteByteData(48, single.Value.R));
			list.Add(GpuOp.WriteByteData(49, single.Value.G));
			list.Add(GpuOp.WriteByteData(50, single.Value.B));
		}
		for (int i = 0; i < slots.Length && i < 3; i++)
		{
			list.Add(GpuOp.WriteI2cBlock((byte)(39 + i), SlotBgr(slots[i])));
		}
		list.Add(GpuOp.WriteByteData(54, (byte)(Math.Clamp(level, 1, 5) * 20)));
		if (mode != 19)
		{
			list.Add(GpuOp.WriteByteData(56, speed));
		}
		list.Add(GpuOp.WriteByteData(34, mode));
		return list;
	}

	public static List<GpuOp> V2Light(Rgb8 c)
	{
		return new List<GpuOp>
		{
			GpuOp.WriteByteData(34, 19),
			GpuOp.WriteByteData(48, c.R),
			GpuOp.WriteByteData(49, c.G),
			GpuOp.WriteByteData(50, c.B)
		};
	}

	public static byte[] SlotBgr(Rgb8 c)
	{
		return new byte[3] { c.B, c.G, c.R };
	}

	public static (HwMode Mode, int SpeedPct, int BrightPct, Rgb8 Colour) DecodeV1(byte mode, byte speed, byte bright, Rgb8 slot1)
	{
		HwMode item = mode switch
		{
			1 => HwMode.Off, 
			19 => HwMode.Static, 
			4 => HwMode.Breath, 
			7 => HwMode.Cycle, 
			8 => HwMode.Rainbow, 
			_ => HwMode.Static, 
		};
		int item2 = speed switch
		{
			4 => 0, 
			2 => 50, 
			1 => 100, 
			_ => 50, 
		};
		int item3 = Math.Clamp(bright / 20, 0, 5) * 20;
		return (Mode: item, SpeedPct: item2, BrightPct: item3, Colour: slot1);
	}
}
