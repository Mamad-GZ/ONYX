using System;

namespace ONYX.NetworkHelper.Lighting.Host;

public interface IRgbDebounceTimer : IDisposable
{
	void Arm(int delayMs, Action callback);

	void Cancel();
}
