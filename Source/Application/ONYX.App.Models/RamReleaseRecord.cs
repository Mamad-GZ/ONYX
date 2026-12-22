using System;
using System.Collections.Generic;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Models;

public sealed class RamReleaseRecord
{
	public DateTime WhenUtc { get; set; }

	public string Game { get; set; } = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();


	public bool Manual { get; set; }

	public long TotalBytes { get; set; }

	public long BeforeBytes { get; set; }

	public long AfterBytes { get; set; }

	public bool Purged { get; set; }

	public List<string> Apps { get; set; } = new List<string>();

}
