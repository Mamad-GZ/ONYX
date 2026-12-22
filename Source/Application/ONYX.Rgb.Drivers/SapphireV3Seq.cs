using System;
using System.Collections.Generic;

namespace ONYX.Rgb.Drivers;

public static class SapphireV3Seq
{
	public const byte RegExternal = 15;

	public const byte RegMode = 16;

	public const byte RegRunwaySpeed = 17;

	public const byte RegCycleSpeed = 19;

	public const byte RegRainbowSpeed = 21;

	public const byte RegSerialSpeed = 22;

	public const byte RegR = 26;

	public const byte RegG = 27;

	public const byte RegB = 28;

	public const byte ModeRainbow = 0;

	public const byte ModeRunway = 1;

	public const byte ModeCycle = 2;

	public const byte ModeSerial = 3;

	public const byte ModeStatic = 6;

	public const byte ModeOff = 7;

	public static readonly byte[] StateRegs = new byte[10] { 0, 15, 16, 17, 19, 21, 22, 26, 27, 28 };

	public static bool WriteAllowed(byte reg, byte v)
	{
		switch (reg)
		{
		case 15:
			return v <= 1;
		case 16:
			return v <= 7;
		case 17:
			if (v >= 5)
			{
				return v <= 50;
			}
			return false;
		case 19:
			if (v >= 1)
			{
				return v <= 30;
			}
			return false;
		case 21:
			if (v >= 10)
			{
				return v <= 250;
			}
			return false;
		case 22:
			return v >= 5;
		case 26:
		case 27:
		case 28:
			return true;
		default:
			return false;
		}
	}

	public static byte SpeedRegOf(byte mode)
	{
		return mode switch
		{
			0 => 21, 
			1 => 17, 
			2 => 19, 
			3 => 22, 
			_ => 0, 
		};
	}

	public static byte ClampSpeed(byte reg, int v)
	{
		return reg switch
		{
			17 => (byte)Math.Clamp(v, 5, 50), 
			19 => (byte)Math.Clamp(v, 1, 30), 
			21 => (byte)Math.Clamp(v, 10, 250), 
			22 => (byte)Math.Clamp(v, 5, 255), 
			_ => 0, 
		};
	}

	public static byte RainbowSpeed(int pct)
	{
		int num = Math.Clamp(pct, 0, 100);
		return (byte)(10 + (240 * num + 50) / 100);
	}

	public static byte CycleSpeed(int pct)
	{
		int num = Math.Clamp(pct, 0, 100);
		return (byte)(30 - (29 * num + 50) / 100);
	}

	public static List<GpuOp> Full(byte mode, int speedValue, Rgb8 colour)
	{
		if (mode == 7)
		{
			return Off();
		}
		List<GpuOp> list = new List<GpuOp> { GpuOp.WriteByteData(15, 0) };
		byte b = SpeedRegOf(mode);
		if (b != 0)
		{
			list.Add(GpuOp.WriteByteData(b, ClampSpeed(b, speedValue)));
		}
		list.Add(GpuOp.WriteByteData(16, mode));
		if (mode == 6)
		{
			list.Add(GpuOp.WriteByteData(26, colour.R));
			list.Add(GpuOp.WriteByteData(27, colour.G));
			list.Add(GpuOp.WriteByteData(28, colour.B));
		}
		return list;
	}

	public static List<GpuOp> Off()
	{
		return new List<GpuOp>
		{
			GpuOp.WriteByteData(15, 0),
			GpuOp.WriteByteData(26, 0),
			GpuOp.WriteByteData(27, 0),
			GpuOp.WriteByteData(28, 0),
			GpuOp.WriteByteData(16, 7)
		};
	}

	public static List<GpuOp> HandBack()
	{
		return new List<GpuOp> { GpuOp.WriteByteData(15, 1) };
	}

	public static List<GpuOp> Restore(SapphireV3Snapshot s)
	{
		List<GpuOp> list = new List<GpuOp>();
		if (s.External == 1)
		{
			list.AddRange(HandBack());
			return list;
		}
		if (s.External != 0 || !WriteAllowed(16, s.Mode))
		{
			return list;
		}
		list.Add(GpuOp.WriteByteData(15, 0));
		byte b = SpeedRegOf(s.Mode);
		byte b2;
		byte v;
		switch (b)
		{
		case 21:
			b2 = s.Speed15;
			goto IL_0093;
		case 17:
			b2 = s.Speed11;
			goto IL_0093;
		case 19:
			b2 = s.Speed13;
			goto IL_0093;
		default:
			b2 = s.Speed16;
			goto IL_0093;
		case 0:
			break;
			IL_0093:
			v = b2;
			if (WriteAllowed(b, v))
			{
				list.Add(GpuOp.WriteByteData(b, v));
			}
			break;
		}
		list.Add(GpuOp.WriteByteData(16, s.Mode));
		if (s.Mode == 6)
		{
			list.Add(GpuOp.WriteByteData(26, s.R));
			list.Add(GpuOp.WriteByteData(27, s.G));
			list.Add(GpuOp.WriteByteData(28, s.B));
		}
		return list;
	}
}
