namespace ONYX.Rgb;

public static class SmbusProbeHardDeny
{
	private static readonly bool[] Denied = BuildDenied();

	public static bool Denies(byte addr7)
	{
		if (addr7 < Denied.Length)
		{
			return Denied[addr7];
		}
		return true;
	}

	private static bool[] BuildDenied()
	{
		bool[] array = new bool[128];
		for (int i = 0; i <= 23; i++)
		{
			array[i] = true;
		}
		for (int j = 28; j <= 31; j++)
		{
			array[j] = true;
		}
		for (int k = 48; k <= 55; k++)
		{
			array[k] = true;
		}
		for (int l = 64; l <= 87; l++)
		{
			array[l] = true;
		}
		for (int m = 96; m <= 103; m++)
		{
			array[m] = true;
		}
		for (int n = 120; n <= 127; n++)
		{
			array[n] = true;
		}
		return array;
	}
}
