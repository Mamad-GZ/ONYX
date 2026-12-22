using System;
using System.Collections.Generic;
using ONYX.Rgb;

namespace ONYX.NetworkHelper.Lighting.Host;

internal sealed class HidRecoveryBudget
{
	internal const int MaxAttempts = 2;

	internal const int CooldownMs = 30000;

	private readonly Dictionary<string, (int Attempts, long LastMs)> _attempts = new Dictionary<string, (int, long)>(StringComparer.OrdinalIgnoreCase);

	internal static bool SameCollection(in HidCandidate old, in HidCandidate candidate)
	{
		if (string.Equals(old.Path, candidate.Path, StringComparison.OrdinalIgnoreCase) && string.Equals(old.ContainerId, candidate.ContainerId, StringComparison.OrdinalIgnoreCase) && old.Vid == candidate.Vid && old.Pid == candidate.Pid && old.Interface == candidate.Interface && old.UsagePage == candidate.UsagePage && old.Usage == candidate.Usage && old.InputLen == candidate.InputLen && old.OutputLen == candidate.OutputLen)
		{
			return old.FeatureLen == candidate.FeatureLen;
		}
		return false;
	}

	internal static bool Recoverable(RgbFamily family, bool promoted, DeviceHealthState health, TxResult? failure)
	{
		if ((family == RgbFamily.AuraUsb) & promoted)
		{
			return health switch
			{
				DeviceHealthState.Disabled => failure == TxResult.BusError, 
				DeviceHealthState.Lost => true, 
				_ => false, 
			};
		}
		return false;
	}

	internal bool TryBegin(in HidCandidate previous, in HidCandidate current, long nowMs, out int attempt, out string refused)
	{
		attempt = 0;
		if (!SameCollection(in previous, in current))
		{
			refused = "collection_changed";
			return false;
		}
		_attempts.TryGetValue(current.Path, out (int, long) value);
		if (value.Item1 >= 2)
		{
			refused = "session_limit";
			return false;
		}
		if (value.Item1 > 0 && nowMs - value.Item2 < 30000)
		{
			refused = "cooldown";
			return false;
		}
		attempt = value.Item1 + 1;
		_attempts[current.Path] = (attempt, nowMs);
		refused = "";
		return true;
	}
}
