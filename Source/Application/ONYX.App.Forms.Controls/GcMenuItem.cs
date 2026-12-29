using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using ONYX.App.Forms.Theme;
using ONYX.App.Services;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Forms.Controls;

internal sealed class GcMenuItem : ToolStripMenuItem
{
	private static readonly Font HintFont = GcFonts.Latin(8.5f, GcWeight.Medium);

	private static readonly Font BadgeFont = GcFonts.Latin(8.5f, GcWeight.Bold);

	public GcMenuIcon Glyph { get; set; }

	public GcMenuTone Tone { get; set; }

	public string? Hint { get; set; }

	public bool? Switch { get; set; }

	public int Badge { get; set; }

	private static bool Rtl => !UiLang.IsEn;

	private string BadgeText
	{
		get
		{
			if (!UiLang.IsEn)
			{
				return string.Concat(from c in Badge.ToString(CultureInfo.InvariantCulture)
					select (char)(1776 + (c - 48)));
			}
			return Badge.ToString(CultureInfo.InvariantCulture);
		}
	}

	public GcMenuItem(string text)
		: base(text)
	{
		RightToLeft = UiLang.Rtl;
		Padding = Padding.Empty;
	}

	private int TrailWidth(float s)
	{
		if (HasDropDownItems)
		{
			return (int)(14f * s);
		}
		if (Switch.HasValue)
		{
			return (int)(30f * s);
		}
		if (Badge > 0)
		{
			return Math.Max((int)(20f * s), TextRenderer.MeasureText(BadgeText, BadgeFont).Width + (int)(8f * s));
		}
		if (!string.IsNullOrEmpty(Hint))
		{
			return TextRenderer.MeasureText(Hint, HintFont, Size.Empty, TextFormatFlags.NoPadding).Width;
		}
		return 0;
	}

	public override Size GetPreferredSize(Size constrainingSize)
	{
		float num = GcMenu.Scale(base.Owner);
		int width = TextRenderer.MeasureText(Text ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), Font, Size.Empty, TextFormatFlags.NoPrefix | TextFormatFlags.NoPadding).Width;
		int num2 = TrailWidth(num);
		return new Size(Math.Max((int)(10f * num) + ((Glyph != 0) ? ((int)(26f * num)) : 0) + width + ((num2 > 0) ? ((int)(20f * num) + num2) : 0) + (int)(10f * num), (int)((base.Owner is ContextMenuStrip) ? (258f * num) : (220f * num))), (int)Math.Round(34f * num));
	}

	protected override void OnPaint(PaintEventArgs e)
	{
		Graphics graphics = e.Graphics;
		GcDraw.HiQuality(graphics);
		GcMenu.Palette p = GcMenu.P;
		float num = GcMenu.Scale(base.Owner);
		int width = base.Width;
		int height = base.Height;
		bool flag = (Selected || (HasDropDownItems && base.DropDown.Visible)) && Enabled;
		Color? color = ((Tone != GcMenuTone.Warn) ? (flag ? new Color?(p.Hover) : null) : new Color?(flag ? p.WarnHover : p.WarnBg));
		if (color.HasValue)
		{
			Color valueOrDefault = color.GetValueOrDefault();
			float pad = GcMenu.MenuPad(base.Owner);
			using GraphicsPath path = GcDraw.RoundedRectF(new RectangleF(pad, 0.5f * num, (float)width - 2f * pad, (float)height - num), 6f * num);
			using SolidBrush brush = new SolidBrush(valueOrDefault);
			graphics.FillPath(brush, path);
		}
		Color color2 = ((!Enabled) ? p.TextLow : (Tone switch
		{
			GcMenuTone.Danger => p.Danger, 
			GcMenuTone.Warn => p.Warn, 
			_ => p.Text, 
		}));
		Color color3 = color2;
		Color foreColor = color3;
		if (!Enabled)
		{
			color3 = p.TextLow;
		}
		else
		{
			Color color4;
			switch (Tone)
			{
			case GcMenuTone.Danger:
			case GcMenuTone.Rec:
				color4 = p.Danger;
				break;
			case GcMenuTone.Warn:
				color4 = p.Warn;
				break;
			default:
				color4 = p.TextMid;
				break;
			}
			color3 = color4;
		}
		Color color5 = color3;
		float num2 = 10f * num;
		float num3 = 16f * num;
		float num4 = num2;
		float num5 = (float)width - num2;
		if (Glyph != 0)
		{
			float x = (Rtl ? (num5 - num3) : num4);
			GcMenu.DrawIcon(graphics, Glyph, new RectangleF(x, ((float)height - num3) / 2f, num3, num3), color5);
			if (Rtl)
			{
				num5 -= num3 + 10f * num;
			}
			else
			{
				num4 += num3 + 10f * num;
			}
		}
		int num6 = TrailWidth(num);
		if (num6 > 0)
		{
			float x2 = (Rtl ? num4 : (num5 - (float)num6));
			DrawTrail(graphics, new RectangleF(x2, 0f, num6, height), num, p);
			if (Rtl)
			{
				num4 += (float)num6 + 12f * num;
			}
			else
			{
				num5 -= (float)num6 + 12f * num;
			}
		}
		TextFormatFlags flags = TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding | (Rtl ? (TextFormatFlags.Right | TextFormatFlags.RightToLeft) : TextFormatFlags.Default);
		TextRenderer.DrawText(graphics, Text, Font, Rectangle.Round(new RectangleF(num4, 0f, Math.Max(0f, num5 - num4), height)), foreColor, flags);
	}

	private void DrawTrail(Graphics g, RectangleF r, float s, GcMenu.Palette P)
	{
		if (HasDropDownItems)
		{
			float num = 14f * s;
			GcMenu.DrawChevron(g, new RectangleF(r.X + (r.Width - num) / 2f, (r.Height - num) / 2f, num, num), P.TextLow, Rtl);
			return;
		}
		bool? @switch = Switch;
		if (@switch.HasValue)
		{
			bool valueOrDefault = @switch.GetValueOrDefault();
			RectangleF r2 = new RectangleF(r.X, (r.Height - 17f * s) / 2f, 30f * s, 17f * s);
			using (GraphicsPath path = GcDraw.PillF(r2))
			{
				using SolidBrush brush = new SolidBrush(valueOrDefault ? P.Violet : P.SwitchOff);
				g.FillPath(brush, path);
			}
			float num2 = 13f * s;
			bool flag = valueOrDefault;
			float x = ((Rtl ? (!flag) : flag) ? (r2.Right - 2f * s - num2) : (r2.X + 2f * s));
			using SolidBrush brush2 = new SolidBrush(Color.White);
			g.FillEllipse(brush2, x, r2.Y + 2f * s, num2, num2);
			return;
		}
		if (Badge > 0)
		{
			float num3 = 20f * s;
			float num4 = Math.Max(num3, (float)TextRenderer.MeasureText(BadgeText, BadgeFont).Width + 8f * s);
			RectangleF rectangleF = new RectangleF(Rtl ? r.X : (r.Right - num4), (r.Height - num3) / 2f, num4, num3);
			using (GraphicsPath path2 = GcDraw.PillF(rectangleF))
			{
				using SolidBrush brush3 = new SolidBrush(P.Violet);
				g.FillPath(brush3, path2);
			}
			TextRenderer.DrawText(g, BadgeText, BadgeFont, Rectangle.Round(rectangleF), Color.White, TextFormatFlags.HorizontalCenter | TextFormatFlags.SingleLine | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
		}
		else if (!string.IsNullOrEmpty(Hint))
		{
			Color foreColor = ((Tone == GcMenuTone.Rec) ? P.Danger : P.TextLow);
			TextRenderer.DrawText(g, Hint, HintFont, Rectangle.Round(r), foreColor, TextFormatFlags.SingleLine | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding | ((!Rtl) ? TextFormatFlags.Right : TextFormatFlags.Default));
		}
	}
}
