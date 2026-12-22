namespace ONYX.Rgb;

public static class SmbusCorsairDdr5Window
{
	public static bool Opens(byte addr7, SmbusDimmGen gen)
	{
		if (gen == SmbusDimmGen.Ddr5Corsair && addr7 >= 24)
		{
			return addr7 <= 27;
		}
		return false;
	}
}
