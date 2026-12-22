using System;
using System.Text.Json.Serialization;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services.Lighting;

public sealed class TlLcdFraming
{
	[JsonPropertyName("fit")]
	public string Fit { get; set; } = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EZP();


	[JsonPropertyName("zoom")]
	public int Zoom { get; set; } = 100;


	[JsonPropertyName("panX")]
	public double PanX { get; set; }

	[JsonPropertyName("panY")]
	public double PanY { get; set; }

	[JsonPropertyName("rotate")]
	public int Rotate { get; set; }

	[JsonPropertyName("flipX")]
	public bool FlipX { get; set; }

	[JsonPropertyName("flipY")]
	public bool FlipY { get; set; }

	[JsonPropertyName("start")]
	public double Start { get; set; }

	[JsonPropertyName("end")]
	public double End { get; set; }

	[JsonPropertyName("fps")]
	public int Fps { get; set; } = 15;


	public static TlLcdFraming Clean(TlLcdFraming? f)
	{
		TlLcdFraming tlLcdFraming = new TlLcdFraming();
		tlLcdFraming.Fit = ((f?.Fit == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eyx()) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eyx() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EZP());
		tlLcdFraming.Zoom = Math.Clamp(f?.Zoom ?? 100, 25, 300);
		tlLcdFraming.PanX = Number(f?.PanX ?? 0.0, -1.0, 1.0);
		tlLcdFraming.PanY = Number(f?.PanY ?? 0.0, -1.0, 1.0);
		TlLcdFraming tlLcdFraming2 = tlLcdFraming;
		bool flag;
		switch (f?.Rotate)
		{
		case 90:
		case 180:
		case 270:
			flag = true;
			break;
		default:
			flag = false;
			break;
		}
		tlLcdFraming2.Rotate = (flag ? f.Rotate : 0);
		tlLcdFraming.FlipX = f?.FlipX ?? false;
		tlLcdFraming.FlipY = f?.FlipY ?? false;
		tlLcdFraming.Start = Number(f?.Start ?? 0.0, 0.0, 86400.0);
		tlLcdFraming.End = Number(f?.End ?? 0.0, 0.0, 86400.0);
		TlLcdFraming tlLcdFraming3 = tlLcdFraming;
		bool flag2;
		switch (f?.Fps)
		{
		case 10:
		case 15:
		case 20:
		case 24:
		case 30:
			flag2 = true;
			break;
		default:
			flag2 = false;
			break;
		}
		tlLcdFraming3.Fps = (flag2 ? f.Fps : 15);
		return tlLcdFraming;
	}

	internal static double Number(double n, double min, double max)
	{
		if (!double.IsFinite(n))
		{
			return min;
		}
		return Math.Clamp(n, min, max);
	}
}
