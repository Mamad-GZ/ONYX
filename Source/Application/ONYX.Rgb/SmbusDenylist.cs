namespace ONYX.Rgb;

public static class SmbusDenylist
{
	private static readonly bool[] DeniedAddr = BuildAddr();

	private static readonly bool[] DeniedProto = new bool[9] { true, true, false, false, true, false, true, true, true };

	public static bool Denies(byte addr7, bool write, SmbusProtocol p, SmbusDimmGen gen = SmbusDimmGen.Unknown)
	{
		bool flag = (gen == SmbusDimmGen.Ddr5Fury && addr7 >= 96 && addr7 <= 99) || (gen == SmbusDimmGen.Ddr4Aorus && addr7 == 103);
		if (addr7 >= DeniedAddr.Length || (DeniedAddr[addr7] && !SmbusCorsairDdr5Window.Opens(addr7, gen) && !flag))
		{
			return true;
		}
		if (p >= SmbusProtocol.Quick && (int)p < DeniedProto.Length)
		{
			return DeniedProto[(int)p];
		}
		return true;
	}

	private static bool[] BuildAddr()
	{
		bool[] array = new bool[128];
		for (int i = 80; i <= 87; i++)
		{
			array[i] = true;
		}
		for (int j = 48; j <= 55; j++)
		{
			array[j] = true;
		}
		for (int k = 72; k <= 79; k++)
		{
			array[k] = true;
		}
		for (int l = 24; l <= 31; l++)
		{
			array[l] = true;
		}
		for (int m = 0; m <= 7; m++)
		{
			array[m] = true;
		}
		for (int n = 64; n <= 71; n++)
		{
			array[n] = true;
		}
		for (int num = 96; num <= 103; num++)
		{
			array[num] = true;
		}
		for (int num2 = 120; num2 <= 127; num2++)
		{
			array[num2] = true;
		}
		return array;
	}
}
