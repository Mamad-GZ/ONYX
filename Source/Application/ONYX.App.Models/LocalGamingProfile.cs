using System.Collections.Generic;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Models;

public sealed class LocalGamingProfile
{
	public long Id { get; set; }

	public string Name { get; set; } = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();


	public List<string> BlockedKeys { get; set; } = new List<string>();


	public List<string> Games { get; set; } = new List<string>();


	public bool MsAutoBlock { get; set; }

	public string EnforcementScope { get; set; } = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DxV();


	public List<string> NetBlockCards { get; set; } = new List<string>();


	public bool IsDefault { get; set; }
}
