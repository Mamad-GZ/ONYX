using System;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services;

public sealed class WakeEvent
{
	public DateTime WhenLocal { get; set; }

	public string TimeText { get; set; } = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();


	public string RelWhen { get; set; } = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();


	public string Source { get; set; } = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();


	public bool Wanted { get; set; }

	public bool Unknown { get; set; }

	public bool Ours { get; set; }

	public bool TimeExact { get; set; } = true;


	public string Kind { get; set; } = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bys();


	internal DateTime WhenUtc { get; set; }

	internal string By { get; set; } = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();


	internal DateTime? SleepUtc { get; set; }

	internal int PowerState { get; set; }

	internal string Cause { get; set; } = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();


	internal string CauseShort { get; set; } = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();


	internal DateTime BootUtc { get; set; }
}
