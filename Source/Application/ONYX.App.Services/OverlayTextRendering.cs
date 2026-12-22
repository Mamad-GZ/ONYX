using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;

namespace ONYX.App.Services;

internal static class OverlayTextRendering
{
	internal static TextRenderingHint Hint
	{
		get
		{
			if (!UiLang.IsEn)
			{
				return TextRenderingHint.AntiAliasGridFit;
			}
			return TextRenderingHint.AntiAlias;
		}
	}

	internal static void Configure(Graphics graphics)
	{
		graphics.SmoothingMode = SmoothingMode.AntiAlias;
		graphics.TextRenderingHint = Hint;
	}
}
