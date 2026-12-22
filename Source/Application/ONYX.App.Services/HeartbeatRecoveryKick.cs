using System;

namespace ONYX.App.Services;

internal sealed class HeartbeatRecoveryKick
{
	public string? Pending { get; private set; }

	public void Request(string reason)
	{
		Pending = reason;
	}

	public void Cancel()
	{
		Pending = null;
	}

	public int DelayMs(DateTime now, DateTime lastAttempt, bool busy)
	{
		if (Pending == null)
		{
			return -1;
		}
		return (int)Math.Max(Math.Clamp(30000.0 - (now - lastAttempt).TotalMilliseconds, 0.0, 30000.0), busy ? 1000 : 0);
	}

	public string? Take(DateTime now, DateTime lastAttempt, bool busy)
	{
		if (DelayMs(now, lastAttempt, busy) != 0)
		{
			return null;
		}
		string? pending = Pending;
		Cancel();
		return pending;
	}
}
