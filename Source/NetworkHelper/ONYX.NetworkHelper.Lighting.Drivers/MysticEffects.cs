namespace ONYX.NetworkHelper.Lighting.Drivers;

internal static class MysticEffects
{
	private static readonly bool[] Exposed185Table = Table(1, 2, 3, 4, 5, 7, 15, 16, 17, 18, 19, 20, 21, 22, 23, 24, 26, 27, 29, 35, 36, 38);

	private static readonly bool[] Exposed162Table = Table(1, 2, 3, 4, 5, 7, 8, 15, 16, 17, 18, 19, 20, 21, 22, 23, 24, 26, 27, 29, 30);

	public static bool Exposed185(byte e)
	{
		return Exposed185Table[e];
	}

	public static bool Exposed162(byte e)
	{
		return Exposed162Table[e];
	}

	private static bool[] Table(params int[] ids)
	{
		bool[] array = new bool[256];
		foreach (int num in ids)
		{
			array[num] = true;
		}
		return array;
	}
}
