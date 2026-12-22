using System;

namespace ONYX.Rgb;

public abstract class HidReportPolicy
{
	public abstract int MaxReportLength { get; }

	public virtual int ConfigMaxPerSecond => 10;

	public abstract bool Allows(HidReportKind kind, ReadOnlySpan<byte> report, out HidRateClass rate, out string reason);

	public virtual bool IsSaveShaped(HidReportKind kind, ReadOnlySpan<byte> report)
	{
		return false;
	}
}
