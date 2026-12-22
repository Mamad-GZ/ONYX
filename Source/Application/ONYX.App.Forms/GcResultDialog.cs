using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using ONYX.App.Forms.Controls;
using ONYX.App.Forms.Theme;
using ONYX.App.Services;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Forms;

internal sealed class GcResultDialog : Form
{
	private const int W = 460;

	private const int Pad = 24;

	private const int RowH = 40;

	private ResultReport _r;

	private readonly TitleBarControl _titleBar;

	private readonly GcButton _ok;

	private static bool En => UiLang.IsEn;

	private static TextFormatFlags Rtl
	{
		get
		{
			if (!En)
			{
				return TextFormatFlags.RightToLeft;
			}
			return TextFormatFlags.Default;
		}
	}

	private static TextFormatFlags Start
	{
		get
		{
			if (!En)
			{
				return TextFormatFlags.Right;
			}
			return TextFormatFlags.Default;
		}
	}

	private GcResultDialog(ResultReport r)
	{
		_r = Localize(r);
		Text = AppInfo.DisplayName;
		base.FormBorderStyle = FormBorderStyle.None;
		base.StartPosition = FormStartPosition.CenterScreen;
		RightToLeft = UiLang.Rtl;
		RightToLeftLayout = false;
		base.AutoScaleMode = AutoScaleMode.None;
		BackColor = GcColors.Surface;
		base.ShowInTaskbar = false;
		base.TopMost = true;
		DoubleBuffered = true;
		_titleBar = new TitleBarControl
		{
			BrandIcon = GcAssets.BrandMark,
			TitleText = AppInfo.DisplayName
		};
		_ok = new GcButton
		{
			Variant = GcButtonVariant.Primary,
			SizeVariant = GcButtonSize.Md,
			CornerRadius = 11,
			Text = UiLang.T(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dey()),
			DialogResult = DialogResult.OK
		};
		base.Controls.Add(_ok);
		base.Controls.Add(_titleBar);
		base.AcceptButton = _ok;
		base.CancelButton = _ok;
		try
		{
			base.Icon = AppIconProvider.Load();
		}
		catch
		{
		}
	}

	private (Color fg, Color bg, Color border) ToneColors()
	{
		return _r.Tone switch
		{
			GcTone.Success => (fg: GcColors.Success, bg: GcColors.SuccessDim, border: GcColors.Success), 
			GcTone.Warning => (fg: GcColors.Warning, bg: GcColors.WarningDim, border: GcColors.Warning), 
			GcTone.Danger => (fg: GcColors.Danger, bg: GcColors.DangerDim, border: GcColors.Danger), 
			_ => (fg: GcColors.TextMid, bg: GcColors.Elevated, border: GcColors.Hairline), 
		};
	}

	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		Relayout();
	}

	private void Relayout()
	{
		int num = _titleBar.Height + 24;
		num += 30;
		if (_r.HasBanner)
		{
			num += 62;
		}
		num += _r.Rows.Count * 40;
		num += 16;
		_ok.SetBounds(24, num, 412, 46);
		num = _ok.Bottom + 24;
		base.ClientSize = new Size(460, num);
		_titleBar.SetBounds(0, 0, 460, _titleBar.Height);
		CenterToScreen();
	}

	private void UpdateReport(ResultReport r)
	{
		_r = Localize(r);
		Relayout();
		Invalidate();
	}

	private static ResultReport Localize(ResultReport r)
	{
		if (!UiLang.IsEn)
		{
			return r;
		}
		return new ResultReport
		{
			Badge = UiLang.T(r.Badge),
			Title = UiLang.T(r.Title),
			Tone = r.Tone,
			HasBanner = r.HasBanner,
			BannerAtBottom = r.BannerAtBottom,
			BannerLine1 = UiLang.T(r.BannerLine1),
			BannerLine2 = UiLang.T(r.BannerLine2),
			Rows = r.Rows.Select((ResultRow x) => new ResultRow
			{
				Label = UiLang.T(x.Label),
				Value = UiLang.T(x.Value),
				Ok = x.Ok,
				Mono = x.Mono
			}).ToList()
		};
	}

	protected override void OnPaint(PaintEventArgs e)
	{
		base.OnPaint(e);
		Graphics graphics = e.Graphics;
		GcDraw.HiQuality(graphics);
		(Color fg, Color bg, Color border) tuple = ToneColors();
		Color item = tuple.fg;
		Color item2 = tuple.bg;
		Color item3 = tuple.border;
		int num = _titleBar.Height + 24;
		TextRenderer.DrawText(graphics, _r.Title, GcFonts.Persian(11.25f, GcWeight.ExtraBold), new Rectangle(24, num, 412, 26), GcColors.Text, Start | TextFormatFlags.Default | TextFormatFlags.SingleLine | TextFormatFlags.NoPrefix);
		if (_r.Badge.Length > 0)
		{
			int num2 = TextRenderer.MeasureText(graphics, _r.Badge, GcFonts.Persian(9f, GcWeight.Bold)).Width + 34;
			Rectangle r = new Rectangle(En ? (436 - num2) : 24, num, num2, 24);
			GamingPaint.DrawBadge(graphics, r, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ebA() + _r.Badge, item, item2, item3);
		}
		num += 30;
		if (_r.HasBanner && !_r.BannerAtBottom)
		{
			DrawBanner(graphics, ref num);
		}
		foreach (ResultRow row in _r.Rows)
		{
			DrawRow(graphics, row, ref num);
		}
		if (_r.HasBanner && _r.BannerAtBottom)
		{
			num += 2;
			DrawBanner(graphics, ref num);
		}
	}

	private void DrawBanner(Graphics g, ref int y)
	{
		(Color fg, Color bg, Color border) tuple = ToneColors();
		Color item = tuple.fg;
		Color item2 = tuple.bg;
		Color item3 = tuple.border;
		Rectangle r = new Rectangle(24, y, 412, 54);
		using (GraphicsPath path = GcDraw.RoundedRect(r, 12))
		{
			using (SolidBrush brush = new SolidBrush(item2))
			{
				g.FillPath(brush, path);
			}
			using Pen pen = new Pen(Color.FromArgb(90, item3), 1f);
			g.DrawPath(pen, path);
		}
		Rectangle rectangle = new Rectangle(En ? (r.X + 14) : (r.Right - 14 - 34), r.Y + 10, 34, 34);
		using (GraphicsPath path2 = GcDraw.RoundedRect(rectangle, 17))
		{
			using SolidBrush brush2 = new SolidBrush(item);
			g.FillPath(brush2, path2);
		}
		string text = ((_r.Tone == GcTone.Success) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ebb() : ((_r.Tone == GcTone.Warning) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ebB() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eba()));
		TextRenderer.DrawText(g, text, GcFonts.Latin(13f, GcWeight.Bold), rectangle, Color.FromArgb(4, 18, 14), TextFormatFlags.HorizontalCenter | TextFormatFlags.NoPrefix | TextFormatFlags.VerticalCenter);
		int num = rectangle.X - 12;
		Rectangle bounds = (En ? new Rectangle(rectangle.Right + 12, r.Y + 9, r.Right - 14 - rectangle.Right - 12, 20) : new Rectangle(r.X + 14, r.Y + 9, num - r.X - 14, 20));
		Rectangle bounds2 = new Rectangle(bounds.X, r.Y + 30, bounds.Width, 18);
		TextRenderer.DrawText(g, _r.BannerLine1, GcFonts.Persian(10.5f, GcWeight.Bold), bounds, GcColors.Text, Start | TextFormatFlags.Default | TextFormatFlags.SingleLine | TextFormatFlags.NoPrefix | Rtl | TextFormatFlags.EndEllipsis);
		TextRenderer.DrawText(g, _r.BannerLine2, GcFonts.Caption, bounds2, GcColors.TextMid, Start | TextFormatFlags.Default | TextFormatFlags.SingleLine | TextFormatFlags.NoPrefix | Rtl | TextFormatFlags.EndEllipsis);
		y += 62;
	}

	private void DrawRow(Graphics g, ResultRow row, ref int y)
	{
		Rectangle bounds = new Rectangle(24, y, 412, 40);
		TextRenderer.DrawText(g, row.Label, GcFonts.Caption, bounds, GcColors.TextLow, TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine | TextFormatFlags.VerticalCenter | Rtl);
		_ = bounds.Right;
		bool? ok = row.Ok;
		if (ok.HasValue)
		{
			ToneColors();
			Color color = (row.Ok.GetValueOrDefault() ? GcColors.Success : GcColors.Danger);
			Color color2 = (row.Ok.GetValueOrDefault() ? GcColors.SuccessDim : GcColors.DangerDim);
			int width = TextRenderer.MeasureText(g, row.Value, GcFonts.Persian(10f, GcWeight.DemiBold)).Width;
			TextRenderer.DrawText(g, row.Value, GcFonts.Persian(10f, GcWeight.DemiBold), new Rectangle(bounds.Right - width - 2, y, width + 4, 40), GcColors.Text, TextFormatFlags.NoPrefix | TextFormatFlags.Right | TextFormatFlags.SingleLine | TextFormatFlags.VerticalCenter | Rtl);
			Rectangle rectangle = new Rectangle(bounds.Right - width - 8 - 18, y + 11, 18, 18);
			using (GraphicsPath path = GcDraw.RoundedRect(rectangle, 9))
			{
				using SolidBrush brush = new SolidBrush(color2);
				g.FillPath(brush, path);
			}
			using (Pen pen = new Pen(color, 1f))
			{
				using GraphicsPath path2 = GcDraw.RoundedRect(rectangle, 9);
				g.DrawPath(pen, path2);
			}
			TextRenderer.DrawText(g, row.Ok.GetValueOrDefault() ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ebb() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eba(), GcFonts.Latin(8f, GcWeight.Bold), rectangle, color, TextFormatFlags.HorizontalCenter | TextFormatFlags.NoPrefix | TextFormatFlags.VerticalCenter);
		}
		else if (row.Mono)
		{
			Font font = GcFonts.Latin(8.5f);
			int num = Math.Min(bounds.Width - 90, TextRenderer.MeasureText(g, row.Value, font).Width + 16);
			Rectangle rectangle2 = new Rectangle(bounds.Right - num, y + 8, num, 24);
			using (GraphicsPath path3 = GcDraw.RoundedRect(rectangle2, 6))
			{
				using SolidBrush brush2 = new SolidBrush(GcColors.Elevated);
				g.FillPath(brush2, path3);
				using Pen pen2 = new Pen(GcColors.Hairline, 1f);
				g.DrawPath(pen2, path3);
			}
			TextRenderer.DrawText(g, row.Value, font, rectangle2, GcColors.Text, TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine | TextFormatFlags.VerticalCenter);
		}
		else
		{
			TextRenderer.DrawText(g, row.Value, GcFonts.Persian(10f, GcWeight.DemiBold), bounds, GcColors.Text, TextFormatFlags.NoPrefix | TextFormatFlags.Right | TextFormatFlags.SingleLine | TextFormatFlags.VerticalCenter | Rtl | TextFormatFlags.EndEllipsis);
		}
		using (Pen pen3 = new Pen(GcColors.Hairline, 1f))
		{
			g.DrawLine(pen3, bounds.X, bounds.Bottom - 1, bounds.Right, bounds.Bottom - 1);
		}
		y += 40;
	}

	protected override void OnPaintBackground(PaintEventArgs e)
	{
		base.OnPaintBackground(e);
		using Pen pen = new Pen(GcColors.HairlineStrong, 1f);
		e.Graphics.DrawRectangle(pen, 0, 0, base.Width - 1, base.Height - 1);
	}

	public static void Show(ResultReport report)
	{
		using GcResultDialog gcResultDialog = new GcResultDialog(report);
		gcResultDialog.ShowDialog();
	}

	public static void ShowAsync(ResultReport loading, Task<ResultReport> pending)
	{
		GcResultDialog dlg = new GcResultDialog(loading);
		try
		{
			_ = dlg.Handle;
			pending.ContinueWith(delegate(Task<ResultReport> t)
			{
				if (!t.IsCompletedSuccessfully)
				{
					return;
				}
				try
				{
					dlg.BeginInvoke(delegate
					{
						dlg.UpdateReport(t.Result);
					});
				}
				catch
				{
				}
			}, TaskScheduler.Default);
			dlg.ShowDialog();
		}
		finally
		{
			if (dlg != null)
			{
				((IDisposable)dlg).Dispose();
			}
		}
	}
}
