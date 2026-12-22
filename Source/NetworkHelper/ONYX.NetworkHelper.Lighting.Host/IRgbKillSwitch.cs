namespace ONYX.NetworkHelper.Lighting.Host;

public interface IRgbKillSwitch
{
	bool AllOff { get; }

	bool NoSmbus { get; }

	bool NoNvapi { get; }

	bool NoHid { get; }
}
