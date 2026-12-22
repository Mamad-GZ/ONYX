internal static class _003CPrivateImplementationDetails_003E
{
	public static uint ComputeStringHash(string value)
	{
		if (value == null)
		{
			return 2166136261u;
		}
		uint num = 2166136261u;
		foreach (char c in value)
		{
			num = (num ^ c) * 16777619;
		}
		return num;
	}
}
