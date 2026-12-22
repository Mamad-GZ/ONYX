using ONYX.Rgb;

namespace ONYX.NetworkHelper.Lighting.Host;

public interface IRgbServiceStartControl
{
	(string Key, int Start)? Query(string nameOrDisplay);

	bool ImageAllowed(string key, RgbCloseDef def);

	bool SetStart(string key, int start);

	bool Start(string key);
}
