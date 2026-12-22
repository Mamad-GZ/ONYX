using System;
using System.Linq;
using System.Text.Json.Serialization;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services.Lighting;

public sealed class TlLcdSettings
{
	[JsonPropertyName("mode")]
	public string Mode { get; set; } = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EYg();


	[JsonPropertyName("brightness")]
	public int Brightness { get; set; } = 100;


	[JsonPropertyName("rotation")]
	public int Rotation { get; set; }

	[JsonPropertyName("zoom")]
	public int Zoom { get; set; } = 100;


	[JsonPropertyName("metric")]
	public string Metric { get; set; } = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.St();


	[JsonPropertyName("theme")]
	public string Theme { get; set; } = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eye();


	[JsonPropertyName("color")]
	public string Color { get; set; } = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EZR();


	[JsonPropertyName("textColor")]
	public string TextColor { get; set; } = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.HG();


	[JsonPropertyName("fontSize")]
	public int FontSize { get; set; } = 64;


	[JsonPropertyName("textX")]
	public double TextX { get; set; } = 50.0;


	[JsonPropertyName("textY")]
	public double TextY { get; set; } = 50.0;


	[JsonPropertyName("backgroundDim")]
	public int BackgroundDim { get; set; }

	[JsonPropertyName("temperatureUnit")]
	public string TemperatureUnit { get; set; } = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bar();


	public static TlLcdSettings Clean(TlLcdSettings? value)
	{
		TlLcdSettings value2 = value;
		TlLcdSettings tlLcdSettings = new TlLcdSettings();
		string text = value2?.Mode;
		tlLcdSettings.Mode = ((text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dvu() || ((text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.nP()) ? true : false)) ? value2.Mode : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EYg());
		tlLcdSettings.Brightness = Math.Clamp(value2?.Brightness ?? 100, 0, 100);
		TlLcdSettings tlLcdSettings2 = tlLcdSettings;
		bool flag;
		switch (value2?.Rotation)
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
		tlLcdSettings2.Rotation = (flag ? value2.Rotation : 0);
		tlLcdSettings.Zoom = Math.Clamp(value2?.Zoom ?? 100, 25, 300);
		tlLcdSettings.Metric = ((value2?.Metric == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EYF() || RgbLcdSysCatalog.Frames.Any((RgbLcdSysCatalog.FrameSpec f) => f.Key == value2?.Metric)) ? value2.Metric : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.St());
		string text2 = value2?.Theme;
		tlLcdSettings.Theme = ((text2 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EyE() || text2 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eyd() || ((text2 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EyD()) ? true : false)) ? value2.Theme : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eye());
		tlLcdSettings.Color = (ValidColor(value2?.Color) ? value2.Color.ToLowerInvariant() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EZR());
		tlLcdSettings.TextColor = (ValidColor(value2?.TextColor) ? value2.TextColor.ToLowerInvariant() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.HG());
		tlLcdSettings.FontSize = Math.Clamp(value2?.FontSize ?? 64, 18, 100);
		tlLcdSettings.TextX = (double.IsFinite(value2?.TextX ?? 50.0) ? Math.Clamp(value2?.TextX ?? 50.0, 0.0, 100.0) : 50.0);
		tlLcdSettings.TextY = (double.IsFinite(value2?.TextY ?? 50.0) ? Math.Clamp(value2?.TextY ?? 50.0, 0.0, 100.0) : 50.0);
		tlLcdSettings.BackgroundDim = Math.Clamp(value2?.BackgroundDim ?? 0, 0, 100);
		tlLcdSettings.TemperatureUnit = ((value2?.TemperatureUnit == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lQ()) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lQ() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bar());
		return tlLcdSettings;
	}

	private static bool ValidColor(string? color)
	{
		if (color != null && color.Length == 7 && color[0] == '#')
		{
			return color.AsSpan(1).IndexOfAnyExcept(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EZs()) < 0;
		}
		return false;
	}
}
