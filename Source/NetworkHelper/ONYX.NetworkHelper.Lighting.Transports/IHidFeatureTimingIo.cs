namespace ONYX.NetworkHelper.Lighting.Transports;

internal interface IHidFeatureTimingIo
{
	bool SetFeatureWithTiming(nint buffer, int length, out int win32Error, out long nativeUs, out bool nativeCalled);
}
