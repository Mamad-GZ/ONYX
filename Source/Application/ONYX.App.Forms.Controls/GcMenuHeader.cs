using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using ONYX.App.Forms.Theme;
using ONYX.App.Services;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Forms.Controls;

internal sealed class GcMenuHeader : ToolStripMenuItem
{
	private readonly Icon? _icon;

	private readonly Bitmap? _appIconBitmap;

	private static readonly Font TitleFont = GcFonts.Persian(10.5f, GcWeight.ExtraBold);

	private static readonly Font StatusFont = GcFonts.Persian(8.8f, GcWeight.DemiBold);

	public string Status { get; }

	public GcMenuTone StatusTone { get; }

	private static bool Rtl => !UiLang.IsEn;

	public GcMenuHeader(string title, string status, GcMenuTone statusTone, Icon? appIcon)
		: base(title)
	{
		Status = status;
		StatusTone = statusTone;
		_icon = appIcon;
		_appIconBitmap = ((appIcon != null) ? AppIconProvider.LoadBitmap() : null);
		RightToLeft = UiLang.Rtl;
		Padding = Padding.Empty;
	}

	public override Size GetPreferredSize(Size constrainingSize)
	{
		float num = GcMenu.Scale(base.Owner);
		int width = TextRenderer.MeasureText(Text ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), TitleFont, Size.Empty, TextFormatFlags.NoPadding).Width;
		int val = TextRenderer.MeasureText(Status, StatusFont, Size.Empty, TextFormatFlags.NoPadding).Width + (int)(13f * num);
		return new Size(Math.Max((int)(9f * num + 30f * num + 10f * num) + Math.Max(width, val) + (int)(10f * num + 14f * num + 9f * num), (int)(258f * num)), (int)Math.Round(50f * num));
	}

	protected override void OnPaint(PaintEventArgs e)
	{
		Graphics graphics = e.Graphics;
		GcDraw.HiQuality(graphics);
		GcMenu.Palette p = GcMenu.P;
		float num = GcMenu.Scale(base.Owner);
		int width = base.Width;
		int height = base.Height;
		if (Selected)
		{
			float pad = GcMenu.MenuPad(base.Owner);
			using GraphicsPath path = GcDraw.RoundedRectF(new RectangleF(pad, 0.5f * num, (float)width - 2f * pad, (float)height - num), 7f * num);
			using SolidBrush brush = new SolidBrush(p.Hover);
			graphics.FillPath(brush, path);
		}
		float num2 = 9f * num;
		float num3 = 30f * num;
		float num4 = (Rtl ? ((float)width - num2 - num3) : num2);
		RectangleF iconRect = new RectangleF(num4, ((float)height - num3) / 2f, num3, num3);
		if (_appIconBitmap != null)
		{
			graphics.DrawImage(_appIconBitmap, Rectangle.Round(iconRect));
		}
		else if (_icon != null)
		{
			try
			{
				using Icon icon = new Icon(_icon, new Size((int)num3, (int)num3));
				graphics.DrawIcon(icon, Rectangle.Round(iconRect));
			}
			catch
			{
			}
		}
		float num5 = 14f * num;
		float num6 = (Rtl ? num2 : ((float)width - num2 - num5));
		GcMenu.DrawChevron(graphics, new RectangleF(num6, ((float)height - num5) / 2f, num5, num5), p.TextLow, Rtl);
		float num7 = (Rtl ? (num6 + num5 + 10f * num) : (num4 + num3 + 10f * num));
		float num8 = (Rtl ? (num4 - 10f * num) : (num6 - 10f * num));
		TextFormatFlags flags = TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine | TextFormatFlags.NoPadding | (Rtl ? (TextFormatFlags.Right | TextFormatFlags.RightToLeft) : TextFormatFlags.Default);
		int height2 = TextRenderer.MeasureText(Text ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), TitleFont, Size.Empty, TextFormatFlags.NoPadding).Height;
		int height3 = TextRenderer.MeasureText(Status, StatusFont, Size.Empty, TextFormatFlags.NoPadding).Height;
		float num9 = ((float)(height - height2 - height3) - 2f * num) / 2f;
		TextRenderer.DrawText(graphics, Text, TitleFont, Rectangle.Round(new RectangleF(num7, num9, num8 - num7, height2)), p.Text, flags);
		float num10 = 7f * num;
		float num11 = num9 + (float)height2 + 2f * num;
		float x = (Rtl ? (num8 - num10) : num7);
		using (SolidBrush brush2 = new SolidBrush(StatusTone switch
		{
			GcMenuTone.Success => p.Success, 
			GcMenuTone.Warn => p.Warn, 
			_ => p.Danger, 
		}))
		{
			graphics.FillEllipse(brush2, x, num11 + ((float)height3 - num10) / 2f, num10, num10);
		}
		float num12 = (Rtl ? num7 : (num7 + num10 + 6f * num));
		float num13 = (Rtl ? (num8 - num10 - 6f * num) : num8);
		TextRenderer.DrawText(graphics, Status, StatusFont, Rectangle.Round(new RectangleF(num12, num11, num13 - num12, height3)), p.TextMid, flags);
	}
}
