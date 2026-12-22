using System.Threading;

namespace ONYX.NetworkHelper.Lighting.Transports;

internal sealed class RgbNativeIoState
{
	internal static readonly RgbNativeIoState Shared = new RgbNativeIoState();

	private int _unsettled;

	internal bool Unsettled => Volatile.Read(in _unsettled) != 0;

	internal void MarkUnsettled()
	{
		Interlocked.Exchange(ref _unsettled, 1);
	}
}
