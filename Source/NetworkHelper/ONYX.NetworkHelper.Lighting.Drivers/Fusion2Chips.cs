namespace ONYX.NetworkHelper.Lighting.Drivers;

public static class Fusion2Chips
{
	public const ushort Vid = 1165;

	public const ushort PidIt8297 = 33431;

	public const ushort PidIt5702 = 22274;

	public const ushort PidIt5711 = 22289;

	public const ushort PidIt82950 = 35152;

	public static bool TryFromPid(ushort pid, out Fusion2Chip chip)
	{
		switch (pid)
		{
		case 33431:
			chip = Fusion2Chip.It8297;
			return true;
		case 22274:
			chip = Fusion2Chip.It5702;
			return true;
		case 22289:
			chip = Fusion2Chip.It5711;
			return true;
		case 35152:
			chip = Fusion2Chip.It82950;
			return true;
		default:
			chip = Fusion2Chip.It5702;
			return false;
		}
	}
}
