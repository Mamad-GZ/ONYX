using System;

namespace ONYX.Rgb;

public sealed class RgbHardwareGuardException : Exception
{
	public string Kind { get; }

	public RgbHardwareGuardException(string kind)
		: base("rgb hardware guard: real transport '" + kind + "' constructed while selftest is running")
	{
		Kind = kind;
	}
}
