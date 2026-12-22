namespace ONYX.Rgb;

public static class SmbusAllowlist
{
	public static bool Allows(byte addr7, bool write, SmbusDimmGen gen)
	{
		switch (gen)
		{
		case SmbusDimmGen.Ddr4:
			if ((uint)(addr7 - 57) <= 4u || (uint)(addr7 - 88) <= 7u || (uint)(addr7 - 112) <= 7u)
			{
				return true;
			}
			return false;
		case SmbusDimmGen.Ddr5:
			if (addr7 < 112 || addr7 > 118)
			{
				if (addr7 == 119)
				{
					return !write;
				}
				return false;
			}
			return true;
		case SmbusDimmGen.Ddr5Corsair:
			if (((uint)(addr7 - 24) > 3u && (uint)(addr7 - 112) > 6u) || 1 == 0)
			{
				if (addr7 == 119)
				{
					return !write;
				}
				return false;
			}
			return true;
		case SmbusDimmGen.Ddr5Fury:
			if (addr7 >= 96)
			{
				return addr7 <= 99;
			}
			return false;
		case SmbusDimmGen.Ddr4Crucial:
			if ((uint)(addr7 - 32) <= 3u || (uint)(addr7 - 57) <= 3u)
			{
				return true;
			}
			return false;
		case SmbusDimmGen.Ddr4Aorus:
			return addr7 == 103;
		default:
			return false;
		}
	}
}
