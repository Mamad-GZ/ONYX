using System;
using ONYX.Rgb;

namespace ONYX.NetworkHelper.Lighting.Drivers;

public readonly record struct Fusion2ColorOrder(Fusion2CalKind Kind, int PosR, int PosG, int PosB)
{
	public static Fusion2ColorOrder Grb { get; } = new Fusion2ColorOrder(Fusion2CalKind.Valid, 1, 0, 2);

	public string Name
	{
		get
		{
			if (Kind == Fusion2CalKind.Off)
			{
				return "OFF";
			}
			if (Kind == Fusion2CalKind.Invalid)
			{
				return "INVALID";
			}
			char[] array = new char[3];
			array[PosR] = 'R';
			array[PosG] = 'G';
			array[PosB] = 'B';
			return new string(array);
		}
	}

	public static Fusion2ColorOrder Decode(uint word)
	{
		if (word == 0)
		{
			return new Fusion2ColorOrder(Fusion2CalKind.Off, 0, 0, 0);
		}
		int num = (int)(word & 0xFF);
		int num2 = (int)((word >> 8) & 0xFF);
		int num3 = (int)((word >> 16) & 0xFF);
		if (word >> 24 != 0 || num > 2 || num2 > 2 || num3 > 2 || num == num2 || num == num3 || num2 == num3)
		{
			return new Fusion2ColorOrder(Fusion2CalKind.Invalid, 0, 0, 0);
		}
		return new Fusion2ColorOrder(Fusion2CalKind.Valid, num3, num2, num);
	}

	public Fusion2ColorOrder Effective()
	{
		if (Kind != Fusion2CalKind.Valid)
		{
			return Grb;
		}
		return this;
	}

	public void Place(Rgb8 c, Span<byte> dst3)
	{
		Fusion2ColorOrder fusion2ColorOrder = Effective();
		dst3[fusion2ColorOrder.PosR] = c.R;
		dst3[fusion2ColorOrder.PosG] = c.G;
		dst3[fusion2ColorOrder.PosB] = c.B;
	}
}
