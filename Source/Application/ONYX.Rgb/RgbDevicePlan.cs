using System;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.Rgb;

public sealed class RgbDevicePlan
{
	public static readonly RgbDevicePlan Off = new RgbDevicePlan
	{
		Kind = RgbOutputKind.Off
	};

	public RgbOutputKind Kind { get; init; }

	public int Fps { get; init; }

	public RgbHwIntent[] Hw { get; init; } = Array.Empty<RgbHwIntent>();


	public bool Snapshot { get; init; }

	public int DutyPct { get; init; } = 100;


	public bool Premium { get; init; }

	public bool RefreshUnchanged { get; init; }

	public bool SuppressPremium { get; init; }

	public string Anim { get; init; } = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.HT();


	public bool Streaming
	{
		get
		{
			if (Kind == RgbOutputKind.Frame)
			{
				return Fps > 0;
			}
			return false;
		}
	}

	public string Code => Kind switch
	{
		RgbOutputKind.Off => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kd(), 
		RgbOutputKind.Hw => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lo(), 
		_ => (Fps > 0) ? (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lQ() + Fps) : (Snapshot ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lp() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lP()), 
	};
}
