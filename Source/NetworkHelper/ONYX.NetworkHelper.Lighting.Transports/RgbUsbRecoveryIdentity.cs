using System;
using ONYX.Rgb;

namespace ONYX.NetworkHelper.Lighting.Transports;

internal static class RgbUsbRecoveryIdentity
{
	internal static bool Allowed(HidCandidate c)
	{
		if (c.Vid == 2821 && c.Pid == 6575 && c.Interface == 2 && c.UsagePage == 65394 && c.Usage == 161 && c.InputLen == 65 && c.OutputLen == 65 && c.FeatureLen == 0 && Guid.TryParse(c.ContainerId, out var result) && result != Guid.Empty && HidPathParse.TryParse(c.Path, out var ids) && ids.Vid == c.Vid && ids.Pid == c.Pid)
		{
			return ids.Interface == c.Interface;
		}
		return false;
	}

	internal static bool SamePhysical(HidCandidate a, HidCandidate b)
	{
		if (Allowed(a) && Allowed(b) && Guid.Parse(a.ContainerId) == Guid.Parse(b.ContainerId))
		{
			if (!string.IsNullOrEmpty(a.Serial))
			{
				return string.Equals(a.Serial, b.Serial, StringComparison.Ordinal);
			}
			return true;
		}
		return false;
	}
}
