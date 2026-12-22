using System;

namespace ONYX.HydroShift2LcdLab;

internal sealed class H2SessionException : Exception
{
	public string Code { get; }

	public H2SessionException(string code, string message)
		: base(message)
	{
		Code = code;
	}
}
