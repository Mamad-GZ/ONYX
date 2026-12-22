using System.Text.Json.Serialization;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services.Lighting;

public sealed class TlLcdAnimation
{
	[JsonPropertyName("style")]
	public string Style { get; set; } = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.IM();


	[JsonPropertyName("color")]
	public string Color { get; set; } = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EZR();


	[JsonPropertyName("backgroundColor")]
	public string BackgroundColor { get; set; } = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EZr();


	[JsonPropertyName("speed")]
	public double Speed { get; set; } = 1.0;


	[JsonPropertyName("direction")]
	public string Direction { get; set; } = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EZS();


	public static TlLcdAnimation Clean(TlLcdAnimation? a)
	{
		TlLcdAnimation tlLcdAnimation = new TlLcdAnimation();
		string text = a?.Style;
		tlLcdAnimation.Style = ((text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.HU() || ((text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EYC()) ? true : false)) ? a.Style : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.IM());
		tlLcdAnimation.Color = TlLcdSettings.Clean(new TlLcdSettings
		{
			Color = (a?.Color ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EZR())
		}).Color;
		tlLcdAnimation.BackgroundColor = TlLcdSettings.Clean(new TlLcdSettings
		{
			Color = (a?.BackgroundColor ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EZr())
		}).Color;
		tlLcdAnimation.Speed = TlLcdFraming.Number(a?.Speed ?? 1.0, 0.25, 4.0);
		tlLcdAnimation.Direction = ((a?.Direction == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kD()) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kD() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EZS());
		return tlLcdAnimation;
	}
}
