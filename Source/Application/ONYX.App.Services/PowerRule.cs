using System;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services;

public sealed class PowerRule
{
	public string Id { get; set; } = Guid.NewGuid().ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Co()).Substring(0, 8);


	public string Kind { get; set; } = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Efh();


	public int Op { get; set; }

	public double Threshold { get; set; } = 1.0;


	public int HoldSec { get; set; } = 300;


	public bool ExRecording { get; set; } = true;


	public bool ExDownload { get; set; } = true;


	public bool ExGame { get; set; }

	public bool Enabled { get; set; } = true;


	public string FiredAtUtc { get; set; } = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();

}
