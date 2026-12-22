using System.Threading;

namespace ONYX.HydroShift2LcdLab;

public interface IServiceWaiter
{
	long ElapsedMilliseconds { get; }

	void Wait(int milliseconds, CancellationToken cancellationToken);
}
