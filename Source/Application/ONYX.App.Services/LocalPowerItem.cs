using System;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services;

public sealed class LocalPowerItem
{
	public string Id { get; set; } = NewId();


	public int Op { get; set; }

	public string Target { get; set; } = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.caF();


	public DateTime DueUtc { get; set; }

	public bool Immediate { get; set; }

	public static string NewId()
	{
		return Guid.NewGuid().ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Co()).Substring(0, 8);
	}
}
