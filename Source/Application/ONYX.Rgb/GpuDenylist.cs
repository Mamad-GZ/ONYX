namespace ONYX.Rgb;

public static class GpuDenylist
{
	public static bool Denies(byte addr7)
	{
		if (addr7 <= 127)
		{
			return Invariant1.IsCoreDenied(addr7);
		}
		return true;
	}
}
