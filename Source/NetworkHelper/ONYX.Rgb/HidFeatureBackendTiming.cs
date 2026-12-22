namespace ONYX.Rgb;

public readonly record struct HidFeatureBackendTiming(long LockWaitUs, long PreparationUs, long NativeUs, long TotalUs, bool? NativeCalled, int? Win32Error, string IoMode = "unknown", string Completion = "unknown")
{
	public static readonly HidFeatureBackendTiming Unknown = new HidFeatureBackendTiming(-1L, -1L, -1L, -1L, null, null);

	public static readonly HidFeatureBackendTiming NotCalled = new HidFeatureBackendTiming(-1L, -1L, -1L, -1L, false, null);
}
