namespace ONYX.NetworkHelper.Lighting.Host;

internal enum RgbRuntimeStage
{
	None,
	Skipped,
	ApplyReturned,
	ReinitException,
	ApplyException,
	HostException,
	PortBeginException,
	PortEndException
}
