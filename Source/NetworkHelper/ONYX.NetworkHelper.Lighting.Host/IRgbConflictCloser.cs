using ONYX.Rgb;

namespace ONYX.NetworkHelper.Lighting.Host;

public interface IRgbConflictCloser
{
	RgbCloseResultDto Close(int closeId);
}
