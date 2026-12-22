using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Models;

public sealed class ProfileHwConfig
{
	public bool Ram { get; set; }

	public bool Win { get; set; }

	public bool Pcie { get; set; }

	public bool Tdp { get; set; }

	public string GpuMode { get; set; } = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();


	public bool GpuSuite { get; set; }

	public string MemProfile { get; set; } = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();


	public string FanProfile { get; set; } = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();


	public bool CcdLock { get; set; } = true;


	public bool CpuPriority { get; set; } = true;


	public bool CpuThrottle { get; set; } = true;


	public bool GameDvr { get; set; } = true;


	public bool GameMode { get; set; } = true;


	public bool MmProfile { get; set; } = true;


	public bool PowerPlan { get; set; } = true;


	public string HwScope { get; set; } = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DxV();

}
