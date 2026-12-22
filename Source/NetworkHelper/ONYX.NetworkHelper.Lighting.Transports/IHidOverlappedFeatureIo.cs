namespace ONYX.NetworkHelper.Lighting.Transports;

internal interface IHidOverlappedFeatureIo
{
	int LastWin32Error { get; }

	bool LastNativeCalled { get; }
}
