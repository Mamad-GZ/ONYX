using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Drawing.Text;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using ONYX.App.Forms.Theme;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services;

public sealed class SaveToastWindow : Form
{
	public enum ToastState
	{
		Saving,
		Done,
		Failed
	}

	private struct BITMAPINFOHEADER
	{
		public int Size;

		public int Width;

		public int Height;

		public short Planes;

		public short BitCount;

		public int Compression;

		public int SizeImage;

		public int XPelsPerMeter;

		public int YPelsPerMeter;

		public int ClrUsed;

		public int ClrImportant;
	}

	private struct POINT
	{
		public int X;

		public int Y;

		public POINT(int x, int y)
		{
			X = x;
			Y = y;
		}
	}

	private struct SIZE
	{
		public int Cx;

		public int Cy;

		public SIZE(int cx, int cy)
		{
			Cx = cx;
			Cy = cy;
		}
	}

	private struct BLENDFUNCTION
	{
		public byte BlendOp;

		public byte BlendFlags;

		public byte SourceConstantAlpha;

		public byte AlphaFormat;
	}

	private const int CardW = 340;

	private const int CardH = 78;

	private static readonly Color Bg = Color.FromArgb(242, 13, 11, 19);

	private static readonly Color Gold = Color.FromArgb(254, 219, 41);

	private static readonly Color GoldDim = Color.FromArgb(255, 198, 89);

	private static readonly Color Success = Color.FromArgb(31, 191, 156);

	private static readonly Color Danger = Color.FromArgb(255, 92, 92);

	private static readonly Color TextHi = Color.FromArgb(240, 255, 255, 255);

	private static readonly Color TextLow = Color.FromArgb(255, 169, 165, 181);

	private static readonly Color TrackBg = Color.FromArgb(120, 0, 0, 0);

	private readonly Timer _life = new Timer
	{
		Interval = 30
	};

	private ToastState _state;

	private double _pct;

	private string _text = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();

	private float _scale = 1f;

	private byte _alpha = byte.MaxValue;

	private int _holdMs;

	private const int StuckGuardMs = 6000;

	private bool _fading;

	private bool _plain;

	internal static bool TestForcePlain;

	private const int ExcludeFromCaptureBuild = 19041;

	private Size _regionFor;

	private const int WS_EX_LAYERED = 524288;

	private const int WS_EX_TRANSPARENT = 32;

	private const int WS_EX_NOACTIVATE = 134217728;

	private const int WS_EX_TOOLWINDOW = 128;

	private const int WS_EX_TOPMOST = 8;

	private const uint WDA_EXCLUDEFROMCAPTURE = 17u;

	private const uint WDA_NONE = 0u;

	private const uint LWA_ALPHA = 2u;

	private const int SW_SHOWNOACTIVATE = 4;

	private const int ULW_ALPHA = 2;

	private const byte AC_SRC_OVER = 0;

	private const byte AC_SRC_ALPHA = 1;

	private static readonly nint HWND_TOPMOST = new IntPtr(-1);

	private const uint SWP_NOSIZE = 1u;

	private const uint SWP_NOMOVE = 2u;

	private const uint SWP_NOACTIVATE = 16u;

	public bool HiddenFromCapture { get; private set; }

	protected override bool ShowWithoutActivation => true;

	protected override CreateParams CreateParams
	{
		get
		{
			CreateParams createParams = base.CreateParams;
			createParams.ExStyle |= 134742184;
			return createParams;
		}
	}

	public SaveToastWindow()
	{
		base.FormBorderStyle = FormBorderStyle.None;
		base.ShowInTaskbar = false;
		base.StartPosition = FormStartPosition.Manual;
		base.TopMost = true;
		base.Size = new Size(340, 78);
		_life.Tick += OnTick;
	}

	protected override void OnHandleCreated(EventArgs e)
	{
		base.OnHandleCreated(e);
		if (!TestForcePlain && SetWindowDisplayAffinity(base.Handle, 17u))
		{
			HiddenFromCapture = true;
			return;
		}
		int value = ((!TestForcePlain) ? Marshal.GetLastWin32Error() : 0);
		int build = Environment.OSVersion.Version.Build;
		string value2;
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler;
		if (build < 19041)
		{
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(78, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ELN());
			defaultInterpolatedStringHandler.AppendFormatted(build);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bgY());
			defaultInterpolatedStringHandler.AppendFormatted(19041);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ELn());
			value2 = defaultInterpolatedStringHandler.ToStringAndClear();
		}
		else if (!SetLayeredWindowAttributes(base.Handle, 0u, byte.MaxValue, 2u))
		{
			value2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ELO() + Marshal.GetLastWin32Error();
		}
		else
		{
			_plain = true;
			SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, value: true);
			if (SetWindowDisplayAffinity(base.Handle, 17u))
			{
				HiddenFromCapture = true;
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(69, 2);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ELo());
				defaultInterpolatedStringHandler.AppendFormatted(value);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ELP());
				defaultInterpolatedStringHandler.AppendFormatted(build);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CaH());
				LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ELp());
				return;
			}
			value2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ELQ() + Marshal.GetLastWin32Error();
		}
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(66, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ELq());
		defaultInterpolatedStringHandler.AppendFormatted(value);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ELR());
		defaultInterpolatedStringHandler.AppendFormatted(value2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CaH());
		LogService.Warn(defaultInterpolatedStringHandler.ToStringAndClear() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ELr());
	}

	internal bool SetCaptureHidden(bool on)
	{
		if (!base.IsHandleCreated)
		{
			return false;
		}
		bool num = SetWindowDisplayAffinity(base.Handle, on ? 17u : 0u);
		if (num)
		{
			HiddenFromCapture = on;
		}
		return num;
	}

	public void Show(Rectangle monitor, ToastState state, double pct, string text, float scale = 1f)
	{
		_state = state;
		_pct = Math.Clamp(pct, 0.0, 1.0);
		_text = text ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		_scale = Math.Clamp(scale, 0.75f, 2.5f);
		_holdMs = 0;
		_fading = false;
		_alpha = byte.MaxValue;
		if (state != 0)
		{
			_holdMs = 6000;
		}
		int num = (int)Math.Round(340f * _scale);
		int height = (int)Math.Round(78f * _scale);
		int x = monitor.Left + (monitor.Width - num) / 2;
		int y = monitor.Top + (int)Math.Round(46f * _scale);
		if (base.Bounds != new Rectangle(x, y, num, height))
		{
			base.Bounds = new Rectangle(x, y, num, height);
		}
		if (!base.Visible)
		{
			ShowNoActivate();
		}
		Present();
		if (!_life.Enabled)
		{
			_life.Start();
		}
	}

	public void DismissAfter(int ms)
	{
		_holdMs = Math.Max(0, ms);
		_fading = false;
	}

	public void HideNow()
	{
		_life.Stop();
		_holdMs = 0;
		_fading = false;
		_alpha = byte.MaxValue;
		if (base.Visible)
		{
			Hide();
		}
	}

	private void OnTick(object? sender, EventArgs e)
	{
		if (_holdMs > 0)
		{
			_holdMs -= _life.Interval;
			if (_holdMs <= 0)
			{
				_fading = true;
			}
		}
		else if (_fading)
		{
			int num = _alpha - 26;
			if (num <= 0)
			{
				HideNow();
				return;
			}
			_alpha = (byte)num;
			Present();
		}
	}

	public static Bitmap Draw(ToastState state, double pct, string text, float scale)
	{
		int num = (int)Math.Round(340f * scale);
		int num2 = (int)Math.Round(78f * scale);
		Color color = state switch
		{
			ToastState.Done => Success, 
			ToastState.Failed => Danger, 
			_ => Gold, 
		};
		Bitmap bitmap = new Bitmap(num, num2, PixelFormat.Format32bppPArgb);
		using Graphics graphics = Graphics.FromImage(bitmap);
		graphics.SmoothingMode = SmoothingMode.AntiAlias;
		graphics.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
		graphics.Clear(Color.Transparent);
		float num3 = 15f * scale;
		float rad = 15f * scale;
		using (GraphicsPath path = Rounded(new RectangleF(1f, 1f, num - 2, num2 - 2), rad))
		{
			using SolidBrush brush = new SolidBrush(Bg);
			graphics.FillPath(brush, path);
			using Pen pen = new Pen(Color.FromArgb((state == ToastState.Saving) ? 130 : 165, color), 1.4f * scale);
			graphics.DrawPath(pen, path);
		}
		float num4 = 32f * scale;
		float x = (float)num - num3 - num4;
		float y = ((float)num2 - 18f * scale - num4) / 2f;
		RectangleF rect = new RectangleF(x, y, num4, num4);
		using (SolidBrush brush2 = new SolidBrush(Color.FromArgb(38, color)))
		{
			graphics.FillEllipse(brush2, rect);
		}
		using (Pen pen2 = new Pen(color, 2.2f * scale)
		{
			StartCap = LineCap.Round,
			EndCap = LineCap.Round,
			LineJoin = LineJoin.Round
		})
		{
			float num5 = rect.X + rect.Width / 2f;
			float num6 = rect.Y + rect.Height / 2f;
			float num7 = 6.5f * scale;
			switch (state)
			{
			case ToastState.Done:
				graphics.DrawLines(pen2, new PointF[3]
				{
					new PointF(num5 - num7, num6),
					new PointF(num5 - num7 * 0.25f, num6 + num7 * 0.7f),
					new PointF(num5 + num7, num6 - num7 * 0.75f)
				});
				break;
			case ToastState.Failed:
				graphics.DrawLine(pen2, num5 - num7 * 0.8f, num6 - num7 * 0.8f, num5 + num7 * 0.8f, num6 + num7 * 0.8f);
				graphics.DrawLine(pen2, num5 + num7 * 0.8f, num6 - num7 * 0.8f, num5 - num7 * 0.8f, num6 + num7 * 0.8f);
				break;
			default:
				graphics.DrawLine(pen2, num5, num6 - num7, num5, num6 + num7 * 0.85f);
				graphics.DrawLines(pen2, new PointF[3]
				{
					new PointF(num5 - num7 * 0.7f, num6 + num7 * 0.15f),
					new PointF(num5, num6 + num7 * 0.85f),
					new PointF(num5 + num7 * 0.7f, num6 + num7 * 0.15f)
				});
				break;
			}
		}
		using StringFormat stringFormat2 = new StringFormat(StringFormatFlags.NoWrap)
		{
			FormatFlags = StringFormatFlags.DirectionRightToLeft,
			Trimming = StringTrimming.EllipsisCharacter,
			LineAlignment = StringAlignment.Center
		};
		using StringFormat format = new StringFormat(StringFormatFlags.NoWrap)
		{
			LineAlignment = StringAlignment.Center
		};
		using StringFormat stringFormat = new StringFormat(StringFormatFlags.NoWrap)
		{
			Trimming = StringTrimming.EllipsisCharacter,
			LineAlignment = StringAlignment.Center
		};
		float height = (float)num2 - 18f * scale;
		using Font font2 = GcFonts.Persian(10.5f * scale, GcWeight.Bold);
		using Font font = GcFonts.Persian(13.5f * scale, GcWeight.Bold);
		using SolidBrush solidBrush2 = new SolidBrush(TextHi);
		using (new SolidBrush(TextLow))
		{
			using SolidBrush solidBrush = new SolidBrush(color);
			float num8 = 0f;
			if (state == ToastState.Saving)
			{
				string text2 = ((int)Math.Round(pct * 100.0)).ToString(CultureInfo.InvariantCulture);
				string text3 = (UiLang.IsEn ? (text2 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BUR()) : (PersianDigits.ToPersian(text2) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aaD()));
				num8 = graphics.MeasureString(text3, font, int.MaxValue, format).Width;
				graphics.DrawString(text3, font, solidBrush, new RectangleF(num3, 0f, num8 + 2f, height), format);
			}
			RectangleF layoutRectangle = new RectangleF(num3 + num8 + 8f * scale, 0f, (float)num - num3 * 2f - num4 - 10f * scale - num8 - 8f * scale, height);
			graphics.DrawString(UiLang.T(text), font2, (state == ToastState.Saving) ? solidBrush2 : solidBrush, layoutRectangle, UiLang.IsEn ? stringFormat : stringFormat2);
			float num9 = 5f * scale;
			float y2 = (float)num2 - num3 * 0.55f - num9;
			float x2 = num3;
			float num10 = (float)num - num3 * 2f;
			using (GraphicsPath path2 = Rounded(new RectangleF(x2, y2, num10, num9), num9 / 2f))
			{
				using SolidBrush brush3 = new SolidBrush(TrackBg);
				graphics.FillPath(brush3, path2);
			}
			float num11 = (float)(state switch
			{
				ToastState.Failed => 0.0, 
				ToastState.Done => 1.0, 
				_ => Math.Clamp(pct, 0.0, 1.0), 
			} * (double)num10);
			if (num11 > num9)
			{
				using GraphicsPath path3 = Rounded(new RectangleF(x2, y2, num11, num9), num9 / 2f);
				using LinearGradientBrush brush4 = new LinearGradientBrush(new RectangleF(x2, y2, Math.Max(num11, 1f), num9), (state == ToastState.Saving) ? GoldDim : color, color, LinearGradientMode.Horizontal);
				graphics.FillPath(brush4, path3);
			}
			return bitmap;
		}
	}

	private static GraphicsPath Rounded(RectangleF r, float rad)
	{
		GraphicsPath graphicsPath = new GraphicsPath();
		float num = rad * 2f;
		if (num <= 0f || num > Math.Min(r.Width, r.Height))
		{
			num = Math.Min(r.Width, r.Height);
		}
		graphicsPath.AddArc(r.X, r.Y, num, num, 180f, 90f);
		graphicsPath.AddArc(r.Right - num, r.Y, num, num, 270f, 90f);
		graphicsPath.AddArc(r.Right - num, r.Bottom - num, num, num, 0f, 90f);
		graphicsPath.AddArc(r.X, r.Bottom - num, num, num, 90f, 90f);
		graphicsPath.CloseFigure();
		return graphicsPath;
	}

	private void Present()
	{
		if (!base.IsHandleCreated || base.Width <= 0 || base.Height <= 0)
		{
			return;
		}
		if (_plain)
		{
			PresentPlain();
			return;
		}
		using Bitmap bitmap = Draw(_state, _pct, _text, _scale);
		nint dC = GetDC(IntPtr.Zero);
		nint num = CreateCompatibleDC(dC);
		nint num2 = IntPtr.Zero;
		nint num3 = IntPtr.Zero;
		try
		{
			num2 = CreatePremultipliedDib(bitmap, num);
			if (num2 != IntPtr.Zero)
			{
				num3 = SelectObject(num, num2);
				POINT pptSrc = new POINT(0, 0);
				POINT pptDst = new POINT(base.Left, base.Top);
				SIZE psize = new SIZE(bitmap.Width, bitmap.Height);
				BLENDFUNCTION bLENDFUNCTION = default(BLENDFUNCTION);
				bLENDFUNCTION.BlendOp = 0;
				bLENDFUNCTION.BlendFlags = 0;
				bLENDFUNCTION.SourceConstantAlpha = _alpha;
				bLENDFUNCTION.AlphaFormat = 1;
				BLENDFUNCTION pblend = bLENDFUNCTION;
				UpdateLayeredWindow(base.Handle, dC, ref pptDst, ref psize, num, ref pptSrc, 0, ref pblend, 2);
			}
		}
		finally
		{
			if (num3 != IntPtr.Zero)
			{
				SelectObject(num, num3);
			}
			if (num2 != IntPtr.Zero)
			{
				DeleteObject(num2);
			}
			DeleteDC(num);
			ReleaseDC(IntPtr.Zero, dC);
		}
	}

	private void PresentPlain()
	{
		if (_regionFor != base.Size)
		{
			_regionFor = base.Size;
			using GraphicsPath path = Rounded(new RectangleF(0f, 0f, base.Width, base.Height), 15f * _scale + 1f);
			base.Region = new Region(path);
		}
		SetLayeredWindowAttributes(base.Handle, 0u, (byte)(_alpha * Bg.A / 255), 2u);
		Invalidate();
		Update();
	}

	protected override void OnPaint(PaintEventArgs e)
	{
		if (!_plain)
		{
			base.OnPaint(e);
			return;
		}
		using Bitmap image = Draw(_state, _pct, _text, _scale);
		e.Graphics.Clear(Color.FromArgb(255, Bg));
		e.Graphics.DrawImageUnscaled(image, 0, 0);
	}

	protected override void OnPaintBackground(PaintEventArgs e)
	{
		if (!_plain)
		{
			base.OnPaintBackground(e);
		}
	}

	private void ShowNoActivate()
	{
		ShowWindow(base.Handle, 4);
		SetWindowPos(base.Handle, HWND_TOPMOST, 0, 0, 0, 0, 19u);
	}

	protected override void Dispose(bool disposing)
	{
		if (disposing)
		{
			_life.Dispose();
		}
		base.Dispose(disposing);
	}

	private static nint CreatePremultipliedDib(Bitmap bmp, nint memDc)
	{
		BITMAPINFOHEADER bITMAPINFOHEADER = default(BITMAPINFOHEADER);
		bITMAPINFOHEADER.Size = Marshal.SizeOf<BITMAPINFOHEADER>();
		bITMAPINFOHEADER.Width = bmp.Width;
		bITMAPINFOHEADER.Height = -bmp.Height;
		bITMAPINFOHEADER.Planes = 1;
		bITMAPINFOHEADER.BitCount = 32;
		BITMAPINFOHEADER bmi = bITMAPINFOHEADER;
		nint bits;
		nint num = CreateDIBSection(memDc, ref bmi, 0u, out bits, IntPtr.Zero, 0u);
		if (num == IntPtr.Zero)
		{
			return IntPtr.Zero;
		}
		BitmapData bitmapData = bmp.LockBits(new Rectangle(0, 0, bmp.Width, bmp.Height), ImageLockMode.ReadOnly, PixelFormat.Format32bppPArgb);
		try
		{
			int num2 = bmp.Width * 4;
			byte[] array = new byte[num2];
			for (int i = 0; i < bmp.Height; i++)
			{
				Marshal.Copy(bitmapData.Scan0 + i * bitmapData.Stride, array, 0, num2);
				Marshal.Copy(array, 0, bits + i * num2, num2);
			}
			return num;
		}
		finally
		{
			bmp.UnlockBits(bitmapData);
		}
	}

	[DllImport("user32.dll", SetLastError = true)]
	private static extern bool SetWindowDisplayAffinity(nint hWnd, uint dwAffinity);

	[DllImport("user32.dll", SetLastError = true)]
	private static extern bool SetLayeredWindowAttributes(nint hwnd, uint crKey, byte bAlpha, uint dwFlags);

	[DllImport("user32.dll")]
	private static extern bool ShowWindow(nint hWnd, int nCmdShow);

	[DllImport("user32.dll")]
	private static extern bool SetWindowPos(nint hWnd, nint after, int x, int y, int cx, int cy, uint flags);

	[DllImport("user32.dll")]
	private static extern nint GetDC(nint hWnd);

	[DllImport("user32.dll")]
	private static extern int ReleaseDC(nint hWnd, nint hDC);

	[DllImport("gdi32.dll")]
	private static extern nint CreateCompatibleDC(nint hDC);

	[DllImport("gdi32.dll")]
	private static extern bool DeleteDC(nint hDC);

	[DllImport("gdi32.dll")]
	private static extern nint SelectObject(nint hDC, nint hObject);

	[DllImport("gdi32.dll")]
	private static extern bool DeleteObject(nint hObject);

	[DllImport("gdi32.dll")]
	private static extern nint CreateDIBSection(nint hdc, ref BITMAPINFOHEADER bmi, uint usage, out nint bits, nint hSection, uint offset);

	[DllImport("user32.dll")]
	private static extern bool UpdateLayeredWindow(nint hwnd, nint hdcDst, ref POINT pptDst, ref SIZE psize, nint hdcSrc, ref POINT pptSrc, int crKey, ref BLENDFUNCTION pblend, int dwFlags);
}
