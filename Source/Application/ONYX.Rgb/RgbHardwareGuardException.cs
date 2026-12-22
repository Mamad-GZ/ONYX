using System;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.Rgb;

public sealed class RgbHardwareGuardException : Exception
{
	public string Kind { get; }

	public RgbHardwareGuardException(string kind)
		: base(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Qr() + kind + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.QS())
	{
		Kind = kind;
	}
}
