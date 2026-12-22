using ONYX.Rgb;

namespace ONYX.NetworkHelper.Lighting.Transports;

internal static class LcdDetectWin32
{
	public static string Detect()
	{
		if (HydroShift2Detection.Present())
		{
			return "hydroshift2";
		}
		bool flag = false;
		bool flag2 = false;
		bool flag3 = false;
		foreach (HidCandidate item in new WinHidEnumerator().Enumerate())
		{
			if (item.Vid == 2821 && item.UsagePage == 65394 && (object)RyujinModel.ByPid(item.Pid) != null)
			{
				return "ryujin";
			}
			if (item.Vid == 1046 && (object)LianLiModel.ByPid(item.Pid) != null)
			{
				flag = true;
			}
			if (item.Vid == 2821 && item.Pid == 6991)
			{
				flag3 = true;
			}
			if (item.Vid == 13875 && (object)DeepCoolModel.ByPid(item.Pid) != null)
			{
				flag2 = true;
			}
		}
		if (!flag3)
		{
			if (!flag)
			{
				if (!flag2)
				{
					return "none";
				}
				return "deepcool";
			}
			return "lianli";
		}
		return "lc3";
	}
}
