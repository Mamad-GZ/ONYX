using System;

namespace ONYX.HydroShift2LcdLab;

public sealed class LabTransportException : Exception
{
	public string Code { get; }

	public int NativeError { get; }

	public LabTransportException(string code, string message, int nativeError = 0)
		: base(message)
	{
		Code = code;
		NativeError = nativeError;
	}
}
