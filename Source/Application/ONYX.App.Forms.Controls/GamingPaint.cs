using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using ONYX.App.Forms.Theme;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Forms.Controls;

internal static class GamingPaint
{
	public const int SwW = 44;

	public const int SwH = 25;

	public static void DrawSwitch(Graphics g, Rectangle r, bool on, bool enabled = true, Color? onColor = null)
	{
		Color color = onColor ?? GcColors.Violet;
		Color color2 = (on ? color : GcColors.Elevated);
		Color color3 = (on ? color : GcColors.HairlineStrong);
		if (!enabled)
		{
			color2 = GcColors.Elevated;
			color3 = GcColors.Hairline;
		}
		using (GraphicsPath path = GcDraw.Pill(r))
		{
			using SolidBrush brush = new SolidBrush(color2);
			g.FillPath(brush, path);
			using Pen pen = new Pen(color3, 1f);
			g.DrawPath(pen, path);
		}
		int num = 19;
		int num2 = r.Y + (r.Height - num) / 2;
		int x = (on ? (r.X + 3) : (r.Right - 3 - num));
		Rectangle r2 = new Rectangle(x, num2, num, num);
		using (GraphicsPath path2 = GcDraw.RoundedRect(new Rectangle(x, num2 + 1, num, num), num / 2))
		{
			using SolidBrush brush2 = new SolidBrush(Color.FromArgb(70, 0, 0, 0));
			g.FillPath(brush2, path2);
		}
		using GraphicsPath path3 = GcDraw.RoundedRect(r2, num / 2);
		using SolidBrush brush3 = new SolidBrush(enabled ? Color.White : GcColors.TextLow);
		g.FillPath(brush3, path3);
	}

	public static void DrawGlyphIcon(Graphics g, Rectangle r, string glyph, bool on, int radius = 9)
	{
		using (GraphicsPath path = GcDraw.RoundedRect(r, radius))
		{
			using SolidBrush brush = new SolidBrush(on ? GcColors.VioletDim : GcColors.Elevated);
			g.FillPath(brush, path);
		}
		TextRenderer.DrawText(g, glyph, GcFonts.Latin(12.75f), r, on ? GcColors.Violet : GcColors.TextLow, TextFormatFlags.HorizontalCenter | TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine | TextFormatFlags.VerticalCenter);
	}

	public static void DrawInfoDot(Graphics g, Rectangle r, bool hover)
	{
		using (GraphicsPath graphicsPath = new GraphicsPath())
		{
			graphicsPath.AddEllipse(r);
			using Pen pen = new Pen(hover ? GcColors.Violet : GcColors.HairlineStrong, 1f);
			g.DrawPath(pen, graphicsPath);
		}
		TextRenderer.DrawText(g, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.baO(), GcFonts.Latin(9f), r, hover ? GcColors.Violet : GcColors.TextLow, TextFormatFlags.HorizontalCenter | TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine | TextFormatFlags.VerticalCenter);
	}

	public static void DrawBadge(Graphics g, Rectangle r, string text, Color fg, Color bg, Color border)
	{
		using (GraphicsPath path = GcDraw.Pill(r))
		{
			using SolidBrush brush = new SolidBrush(bg);
			g.FillPath(brush, path);
			using Pen pen = new Pen(border, 1f);
			g.DrawPath(pen, path);
		}
		TextRenderer.DrawText(g, text, GcFonts.Persian(9f, GcWeight.Bold), r, fg, TextFormatFlags.HorizontalCenter | TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine | TextFormatFlags.VerticalCenter);
	}
}
