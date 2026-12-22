namespace ONYX.Rgb;

public static class SmbusAllowlist
{
	public static bool Allows(byte addr7, bool write, SmbusDimmGen gen)
	{
		switch (gen)
		{
		case SmbusDimmGen.Ddr4:
		{
			bool result;
			switch (addr7)
			{
			case 57:
			case 58:
			case 59:
			case 60:
			case 61:
			case 88:
			case 89:
			case 90:
			case 91:
			case 92:
			case 93:
			case 94:
			case 95:
			case 112:
			case 113:
			case 114:
			case 115:
			case 116:
			case 117:
			case 118:
			case 119:
				result = true;
				break;
			default:
				result = false;
				break;
			}
			return result;
		}
		case SmbusDimmGen.Ddr5:
			return (addr7 >= 112 && addr7 <= 118) || (addr7 == 119 && !write);
		case SmbusDimmGen.Ddr5Corsair:
		{
			bool result;
			switch (addr7)
			{
			case 24:
			case 25:
			case 26:
			case 27:
			case 112:
			case 113:
			case 114:
			case 115:
			case 116:
			case 117:
			case 118:
				result = true;
				break;
			default:
				result = false;
				break;
			}
			return result || (addr7 == 119 && !write);
		}
		case SmbusDimmGen.Ddr5Fury:
			return addr7 >= 96 && addr7 <= 99;
		case SmbusDimmGen.Ddr4Crucial:
		{
			bool result;
			switch (addr7)
			{
			case 32:
			case 33:
			case 34:
			case 35:
			case 57:
			case 58:
			case 59:
			case 60:
				result = true;
				break;
			default:
				result = false;
				break;
			}
			return result;
		}
		case SmbusDimmGen.Ddr4Aorus:
			return addr7 == 103;
		default:
			return false;
		}
	}
}
