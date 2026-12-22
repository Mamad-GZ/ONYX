using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using ONYX.App.Forms.Theme;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Forms.Controls;

[DesignerCategory("Code")]
internal sealed class TitleBarControl : GcControl
{
	private const int WM_NCLBUTTONDOWN = 161;

	private const int HTCAPTION = 2;

	private const int BarH = 46;

	private const int Dot = 13;

	private const int DotGap = 10;

	private const int PadX = 12;

	private const int IconSize = 22;

	private Image? _brandIcon;

	private string _title = AppInfo.DisplayName;

	private Rectangle _closeHit;

	private Rectangle _minHit;

	public Image? BrandIcon
	{
		get
		{
			return _brandIcon;
		}
		set
		{
			_brandIcon = value;
			Invalidate();
		}
	}

	public string TitleText
	{
		get
		{
			return _title;
		}
		set
		{
			_title = value ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
			Invalidate();
		}
	}

	private Form? HostForm => FindForm();

	[DllImport("user32.dll")]
	private static extern bool ReleaseCapture();

	[DllImport("user32.dll")]
	private static extern int SendMessage(nint hWnd, int msg, int wParam, int lParam);

	public TitleBarControl()
	{
		Dock = DockStyle.Top;
		base.Height = 46;
		Font = GcFonts.Latin(9.75f, GcWeight.Medium);
		RightToLeft = RightToLeft.No;
	}

	protected override void OnMouseDown(MouseEventArgs e)
	{
		base.OnMouseDown(e);
		if (e.Button != MouseButtons.Left)
		{
			return;
		}
		if (_closeHit.Contains(e.Location))
		{
			HostForm?.Close();
			return;
		}
		if (_minHit.Contains(e.Location))
		{
			Form hostForm = HostForm;
			if (hostForm != null)
			{
				SendMessage(hostForm.Handle, 274, 61472, 0);
			}
			return;
		}
		Form hostForm2 = HostForm;
		if (hostForm2 != null)
		{
			ReleaseCapture();
			SendMessage(hostForm2.Handle, 161, 2, 0);
		}
	}

	protected override void OnMouseMove(MouseEventArgs e)
	{
		base.OnMouseMove(e);
		Cursor = ((_closeHit.Contains(e.Location) || _minHit.Contains(e.Location)) ? Cursors.Hand : Cursors.Default);
	}

	protected override void OnPaint(PaintEventArgs e)
	{
		Graphics graphics = e.Graphics;
		GcDraw.HiQuality(graphics);
		using (SolidBrush brush = new SolidBrush(GcColors.Base))
		{
			graphics.FillRectangle(brush, base.ClientRectangle);
		}
		GcDraw.BottomHairline(graphics, base.ClientRectangle, GcColors.Hairline);
		Rectangle rectangle = new Rectangle(12, (base.Height - 22) / 2, 22, 22);
		if (_brandIcon != null)
		{
			using GraphicsPath path = GcDraw.RoundedRect(rectangle, 4);
			GraphicsState gstate = graphics.Save();
			graphics.SetClip(path, CombineMode.Replace);
			graphics.DrawImage(_brandIcon, rectangle);
			graphics.Restore(gstate);
		}
		else
		{
			using SolidBrush brush2 = new SolidBrush(GcColors.Violet);
			using GraphicsPath path2 = GcDraw.RoundedRect(rectangle, 4);
			graphics.FillPath(brush2, path2);
		}
		TextRenderer.DrawText(bounds: new Rectangle(rectangle.Right + 8, 0, base.Width - rectangle.Right - 8, base.Height), dc: graphics, text: _title, font: Font, foreColor: GcColors.TextMid, flags: TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine | TextFormatFlags.VerticalCenter);
		int y = (base.Height - 13) / 2;
		_minHit = new Rectangle(base.Width - 12 - 13, y, 13, 13);
		_closeHit = new Rectangle(_minHit.Left - 10 - 13, y, 13, 13);
		using (SolidBrush brush3 = new SolidBrush(GcColors.Danger))
		{
			graphics.FillEllipse(brush3, _closeHit);
		}
		using SolidBrush brush4 = new SolidBrush(GcColors.HairlineStrong);
		graphics.FillEllipse(brush4, _minHit);
	}
}
