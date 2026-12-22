using ONYX.App.Models;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services;

internal static class UiThemes
{
	internal static bool IsEdition(string? value)
	{
		if (value == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BHo() || value == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BHP() || value == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.La())
		{
			return true;
		}
		return false;
	}

	internal static string Normalize(string? value)
	{
		if (!(value == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.SI()) && !(value == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BHo()) && !(value == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BHP()) && !(value == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.La()) && 0 == 0)
		{
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.HE();
		}
		return value;
	}

	internal static void Select(AgentSettings settings, string? value)
	{
		string text = Normalize(value);
		if (IsEdition(settings.OverlayPreset))
		{
			settings.OverlayPreset = (IsEdition(text) ? text : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ajU());
		}
		else if (settings.OverlayPreset == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fa() && IsEdition(text))
		{
			settings.OverlayPreset = text;
		}
		settings.UiTheme = text;
	}

	internal static bool Sanitize(AgentSettings settings)
	{
		string text = Normalize(settings.UiTheme);
		string id = HudPalette.ForEdition(settings.OverlayPreset, text).Id;
		bool flag = settings.UiTheme != text || settings.OverlayPreset != id;
		settings.UiTheme = text;
		settings.OverlayPreset = id;
		return HudPalette.SanitizeColors(settings) || flag;
	}
}
