using System;
using System.Collections.Generic;

namespace ONYX.Rgb;

public sealed class SaveLimiter
{
	private readonly object _sync = new object();

	private readonly Dictionary<string, long> _last = new Dictionary<string, long>(StringComparer.Ordinal);

	public bool TryPass(string deviceId, long nowMs)
	{
		lock (_sync)
		{
			if (_last.TryGetValue(deviceId, out var value) && nowMs - value < 60000)
			{
				return false;
			}
			_last[deviceId] = nowMs;
			return true;
		}
	}
}
