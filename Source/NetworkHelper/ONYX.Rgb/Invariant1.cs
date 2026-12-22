namespace ONYX.Rgb;

public static class Invariant1
{
	public static bool IsCoreDenied(byte addr7)
	{
		if ((addr7 < 80 || addr7 > 87) && addr7 != 54 && addr7 != 55)
		{
			if (addr7 >= 24)
			{
				return addr7 <= 31;
			}
			return false;
		}
		return true;
	}
}
