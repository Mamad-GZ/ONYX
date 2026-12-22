using System;
using System.Collections.Generic;
using System.Linq;

namespace ONYX.NetworkHelper;

internal sealed class PingTunnelStartGuard
{
	internal sealed class Attempt(string owner)
	{
		internal readonly string Owner = owner;

		internal bool Cancelled;
	}

	internal const long RetentionMs = 180000L;

	private readonly Func<long> _clock;

	private readonly int _retiredCapacity;

	private readonly int _pendingCapacity;

	private readonly Dictionary<string, long> _retired = new Dictionary<string, long>(StringComparer.OrdinalIgnoreCase);

	private readonly HashSet<Attempt> _pending = new HashSet<Attempt>();

	private long _blockedUntil;

	internal int RetiredCount => _retired.Count;

	internal int PendingCount => _pending.Count;

	internal PingTunnelStartGuard(Func<long>? clock = null, int retiredCapacity = 256, int pendingCapacity = 16)
	{
		if (retiredCapacity < 1 || pendingCapacity < 1)
		{
			throw new ArgumentOutOfRangeException();
		}
		_clock = clock ?? ((Func<long>)(() => Environment.TickCount64));
		_retiredCapacity = retiredCapacity;
		_pendingCapacity = pendingCapacity;
	}

	private void Prune(long now)
	{
		string[] array = (from x in _retired
			where x.Value <= now
			select x.Key).ToArray();
		foreach (string key in array)
		{
			_retired.Remove(key);
		}
	}

	internal Attempt? Begin(string owner)
	{
		long num = _clock();
		Prune(num);
		if (num < _blockedUntil || _retired.ContainsKey(owner) || _pending.Count >= _pendingCapacity)
		{
			return null;
		}
		Attempt attempt = new Attempt(owner);
		_pending.Add(attempt);
		return attempt;
	}

	internal void Stop(string owner)
	{
		foreach (Attempt item in _pending)
		{
			if (string.Equals(item.Owner, owner, StringComparison.OrdinalIgnoreCase))
			{
				item.Cancelled = true;
			}
		}
		long num = _clock();
		Prune(num);
		if (_retired.ContainsKey(owner) || _retired.Count < _retiredCapacity)
		{
			_retired[owner] = num + 180000;
		}
		else
		{
			_blockedUntil = Math.Max(_blockedUntil, num + 180000);
		}
	}

	internal bool Current(Attempt attempt)
	{
		if (_pending.Contains(attempt))
		{
			return !attempt.Cancelled;
		}
		return false;
	}

	internal void End(Attempt attempt)
	{
		_pending.Remove(attempt);
	}
}
