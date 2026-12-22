using System;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Models;

public sealed class WakeSchedule
{
	public string Id { get; set; } = Guid.NewGuid().ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Co()).Substring(0, 8);


	public string Title { get; set; } = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();


	public string Time { get; set; } = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eaz();


	public int Days { get; set; }

	public bool Enabled { get; set; } = true;

}
