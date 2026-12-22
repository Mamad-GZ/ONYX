namespace ONYX.App.Services;

internal static class NvmlQuery
{
	private const int NvmlSuccess = 0;

	public static double? PowerLimitW()
	{
		NvmlSample current = NvmlHostClient.Current;
		if ((object)current == null || current.LimitRc != 0)
		{
			return null;
		}
		double num = (double)current.LimitMw / 1000.0;
		if (!(num > 5.0) || !(num < 2000.0))
		{
			return null;
		}
		return num;
	}

	public static double? PowerDefaultLimitW()
	{
		NvmlSample current = NvmlHostClient.Current;
		if ((object)current != null && current.DefaultRc == 0)
		{
			double num = (double)current.DefaultMw / 1000.0;
			if (num > 5.0 && num < 2000.0)
			{
				return num;
			}
		}
		return PowerLimitW();
	}

	public static double? PowerDrawW()
	{
		NvmlSample current = NvmlHostClient.Current;
		if ((object)current == null || current.UsageRc != 0)
		{
			return null;
		}
		double num = (double)current.UsageMw / 1000.0;
		if (!(num > 0.0) || !(num < 2000.0))
		{
			return null;
		}
		return num;
	}

	public static int? UtilPct()
	{
		NvmlSample current = NvmlHostClient.Current;
		if ((object)current == null || current.UtilRc != 0 || current.UtilPct > 100)
		{
			return null;
		}
		return (int)current.UtilPct;
	}
}
