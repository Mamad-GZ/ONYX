using System;

namespace ONYX.HydroShift2LcdLab;

public sealed class ServiceControlException : Exception
{
	public string Code { get; }

	public int NativeError { get; }

	public ServiceControlException(string code, int nativeError = 0)
		: base(code)
	{
		Code = code;
		NativeError = nativeError;
	}
}
