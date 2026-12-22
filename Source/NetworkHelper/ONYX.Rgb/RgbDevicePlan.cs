using System;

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

	public string Anim { get; init; } = "static";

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
		RgbOutputKind.Off => "off", 
		RgbOutputKind.Hw => "hw", 
		_ => (Fps > 0) ? ("f" + Fps) : (Snapshot ? "snap" : "s0"), 
	};
}
