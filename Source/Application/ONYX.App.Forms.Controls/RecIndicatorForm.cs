using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Forms.Controls;

public sealed class RecIndicatorForm : Form
{
	private static readonly nint HWND_TOPMOST = new IntPtr(-1);

	private const uint SWP_NOSIZE = 1u;

	private const uint SWP_NOMOVE = 2u;

	private const uint SWP_NOACTIVATE = 16u;

	internal const int QunsD3dFullscreen = 3;

	private const uint WDA_EXCLUDEFROMCAPTURE = 17u;

	private const int WS_EX_TOPMOST = 8;

	private const int WS_EX_TOOLWINDOW = 128;

	private const int WS_EX_NOACTIVATE = 134217728;

	private readonly Action _onStop;

	private string _timer = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CiP();

	private bool _pulse;

	private readonly Timer _blink = new Timer
	{
		Interval = 600
	};

	private Point _dragOff;

	private bool _dragging;

	private static readonly Color BgCol = Color.FromArgb(10, 10, 14);

	private static readonly Color Border = Color.FromArgb(41, 41, 41);

	private static readonly Color Danger = Color.FromArgb(232, 53, 44);

	private Rectangle StopRect => new Rectangle(base.Width - 34, (base.Height - 24) / 2, 24, 24);

	protected override CreateParams CreateParams
	{
		get
		{
			CreateParams createParams = base.CreateParams;
			createParams.ExStyle |= 134217864;
			return createParams;
		}
	}

	protected override bool ShowWithoutActivation => true;

	[DllImport("user32.dll")]
	private static extern bool SetWindowDisplayAffinity(nint hWnd, uint affinity);

	[DllImport("user32.dll")]
	private static extern bool SetWindowPos(nint hWnd, nint after, int x, int y, int cx, int cy, uint flags);

	[DllImport("shell32.dll")]
	private static extern int SHQueryUserNotificationState(out int state);

	public RecIndicatorForm(Action onStop)
	{
		_onStop = onStop;
		base.FormBorderStyle = FormBorderStyle.None;
		base.ShowInTaskbar = false;
		base.StartPosition = FormStartPosition.Manual;
		BackColor = BgCol;
		DoubleBuffered = true;
		base.Size = new Size(168, 40);
		Rectangle rectangle = Screen.PrimaryScreen?.Bounds ?? new Rectangle(0, 0, 1920, 1080);
		base.Location = new Point(rectangle.X + (rectangle.Width - base.Width) / 2, rectangle.Y + 14);
		_blink.Tick += delegate
		{
			_pulse = !_pulse;
			Invalidate();
		};
	}

	public void ShowPassive()
	{
		Show();
		try
		{
			SetWindowPos(base.Handle, HWND_TOPMOST, 0, 0, 0, 0, 19u);
		}
		catch
		{
		}
	}

	internal static bool PillAllowed(int qunsState)
	{
		return qunsState != 3;
	}

	internal static int QueryNotificationState()
	{
		try
		{
			int state;
			return (SHQueryUserNotificationState(out state) == 0) ? state : (-1);
		}
		catch
		{
			return -1;
		}
	}

	protected override void OnHandleCreated(EventArgs e)
	{
		base.OnHandleCreated(e);
		try
		{
			SetWindowDisplayAffinity(base.Handle, 17u);
		}
		catch
		{
		}
		using GraphicsPath path = Capsule(new Rectangle(0, 0, base.Width, base.Height));
		base.Region = new Region(path);
		_blink.Start();
	}

	private static GraphicsPath Capsule(Rectangle r)
	{
		GraphicsPath graphicsPath = new GraphicsPath();
		int height = r.Height;
		graphicsPath.AddArc(r.X, r.Y, height, height, 90f, 180f);
		graphicsPath.AddArc(r.Right - height, r.Y, height, height, 270f, 180f);
		graphicsPath.CloseFigure();
		return graphicsPath;
	}

	public void SetTimer(string t)
	{
		if (!(_timer == t))
		{
			_timer = t;
			Invalidate();
		}
	}

	protected override void OnPaint(PaintEventArgs e)
	{
		Graphics graphics = e.Graphics;
		graphics.SmoothingMode = SmoothingMode.AntiAlias;
		using (Pen pen = new Pen(Border))
		{
			using GraphicsPath path = Capsule(new Rectangle(0, 0, base.Width - 1, base.Height - 1));
			graphics.DrawPath(pen, path);
		}
		using (SolidBrush brush = new SolidBrush(Color.FromArgb(_pulse ? 120 : 255, Danger)))
		{
			graphics.FillEllipse(brush, 16, (base.Height - 10) / 2, 10, 10);
		}
		using (Font font = new Font(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eyf(), 10.5f, FontStyle.Bold))
		{
			using SolidBrush brush2 = new SolidBrush(Color.White);
			SizeF sizeF = graphics.MeasureString(_timer, font);
			graphics.DrawString(_timer, font, brush2, 34f, ((float)base.Height - sizeF.Height) / 2f);
		}
		using (Pen pen2 = new Pen(Border))
		{
			graphics.DrawLine(pen2, base.Width - 42, 12, base.Width - 42, base.Height - 12);
		}
		Rectangle stopRect = StopRect;
		using (SolidBrush brush3 = new SolidBrush(Color.FromArgb(56, Danger)))
		{
			graphics.FillEllipse(brush3, stopRect);
		}
		using SolidBrush brush4 = new SolidBrush(Danger);
		graphics.FillRectangle(brush4, stopRect.X + 8, stopRect.Y + 8, 8, 8);
	}

	protected override void OnMouseDown(MouseEventArgs e)
	{
		if (StopRect.Contains(e.Location))
		{
			try
			{
				_onStop();
				return;
			}
			catch
			{
				return;
			}
		}
		_dragging = true;
		_dragOff = e.Location;
	}

	protected override void OnMouseMove(MouseEventArgs e)
	{
		Cursor = (StopRect.Contains(e.Location) ? Cursors.Hand : Cursors.SizeAll);
		if (_dragging)
		{
			base.Location = new Point(base.Location.X + e.X - _dragOff.X, base.Location.Y + e.Y - _dragOff.Y);
		}
	}

	protected override void OnMouseUp(MouseEventArgs e)
	{
		_dragging = false;
	}

	protected override void Dispose(bool disposing)
	{
		if (disposing)
		{
			_blink.Dispose();
		}
		base.Dispose(disposing);
	}
}
