using System;

namespace ONYX.Rgb;

public interface IHidFeatureTimingBackend
{
	bool SetFeatureWithTiming(ReadOnlySpan<byte> report, out HidFeatureBackendTiming timing);
}
