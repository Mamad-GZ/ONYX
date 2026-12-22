using System;
using System.Collections.Generic;

namespace ONYX.Rgb;

public sealed class HoldGate
{
	private readonly object _sync = new object();

	private readonly Dictionary<string, (long Rev, long Epoch)> _bursts = new Dictionary<string, (long, long)>(StringComparer.Ordinal);

	private RgbPolicy _policy = RgbPolicy.HoldNoLease;

	private long _epoch;

	public RgbPolicy Policy
	{
		get
		{
			lock (_sync)
			{
				return _policy;
			}
		}
	}

	public long Epoch
	{
		get
		{
			lock (_sync)
			{
				return _epoch;
			}
		}
	}

	public bool DetectionAllowed => true;

	public void SetPolicy(RgbPolicy p)
	{
		lock (_sync)
		{
			if (_policy != p)
			{
				_policy = p;
				_epoch++;
			}
		}
	}

	public bool TryBeginBurst(string deviceId, long revision)
	{
		lock (_sync)
		{
			if (_policy == RgbPolicy.Animate)
			{
				return true;
			}
			if (_bursts.TryGetValue(deviceId, out (long, long) value) && value.Item1 == revision && value.Item2 == _epoch)
			{
				return false;
			}
			_bursts[deviceId] = (revision, _epoch);
			return true;
		}
	}
}
