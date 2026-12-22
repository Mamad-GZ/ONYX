using System;
using ONYX.Rgb;

namespace ONYX.NetworkHelper.Lighting.Host;

public sealed class RgbKillSwitch : IRgbKillSwitch
{
	public const string MarkerOff = "rgb_off";

	public const string MarkerNoSmbus = "rgb_no_smbus";

	public const string MarkerNoNvapi = "rgb_no_nvapi";

	public const string MarkerNoHid = "rgb_no_hid";

	private readonly IRgbFileOps _files;

	public bool AllOff => Has("rgb_off");

	public bool NoSmbus
	{
		get
		{
			if (!AllOff)
			{
				return Has("rgb_no_smbus");
			}
			return true;
		}
	}

	public bool NoNvapi
	{
		get
		{
			if (!AllOff)
			{
				return Has("rgb_no_nvapi");
			}
			return true;
		}
	}

	public bool NoHid
	{
		get
		{
			if (!AllOff)
			{
				return Has("rgb_no_hid");
			}
			return true;
		}
	}

	public RgbKillSwitch(IRgbFileOps files)
	{
		_files = files ?? throw new ArgumentNullException("files");
	}

	private bool Has(string marker)
	{
		bool flag;
		try
		{
			flag = _files.Exists(marker);
		}
		catch
		{
			return false;
		}
		if (flag)
		{
			RgbLog.Once("kill-switch:" + marker, "kill switch marker present: " + marker);
		}
		return flag;
	}
}
