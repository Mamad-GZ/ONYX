using System.Collections.Generic;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services;

public sealed class DiagDay
{
	public string Date { get; set; } = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();


	public int Crashes { get; set; }

	public int OnMinutes { get; set; }

	public bool NoData { get; set; }

	public List<DiagItem> Items { get; set; } = new List<DiagItem>();

}
