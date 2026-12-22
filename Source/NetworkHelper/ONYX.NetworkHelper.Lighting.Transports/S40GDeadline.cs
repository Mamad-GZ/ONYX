using System;

namespace ONYX.NetworkHelper.Lighting.Transports;

internal static class S40GDeadline
{
	internal static S40GCompletion Complete(bool immediate, Func<int, bool> wait, Action cancel, RgbNativeIoState? nativeState = null)
	{
		if (immediate || wait(1500))
		{
			return S40GCompletion.Complete;
		}
		cancel();
		if (wait(100))
		{
			return S40GCompletion.Cancelled;
		}
		nativeState?.MarkUnsettled();
		return S40GCompletion.CancelPending;
	}
}
