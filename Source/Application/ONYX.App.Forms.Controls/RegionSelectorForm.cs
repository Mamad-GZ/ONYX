using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Forms.Controls;

public sealed class RegionSelectorForm : Form
{
	public enum Outcome
	{
		Cancel,
		SelectOnly,
		Record
	}

	private enum Mode
	{
		None,
		Create,
		Move,
		Resize
	}

	private static readonly Color Violet = Color.FromArgb(103, 52, 255);

	private static readonly Color Danger = Color.FromArgb(232, 53, 44);

	private static readonly Color PanelBg = Color.FromArgb(10, 10, 14);

	private readonly Bitmap _shot;

	private Rectangle _rect = Rectangle.Empty;

	private double _aspect;

	private Point _cur;

	private Point _dragStart;

	private Mode _mode;

	private int _handle;

	private Rectangle _rectStart;

	private Panel? _bar;

	private readonly bool _selectionOnly;

	private readonly bool _english;

	public Outcome Result { get; private set; }

	public Rectangle Selection { get; private set; }

	public RegionSelectorForm(Rectangle? initial = null, Rectangle? captureBounds = null, bool selectionOnly = false, bool english = false)
	{
		_selectionOnly = selectionOnly;
		_english = english;
		Rectangle bounds = captureBounds ?? Screen.PrimaryScreen?.Bounds ?? new Rectangle(0, 0, 1920, 1080);
		base.FormBorderStyle = FormBorderStyle.None;
		base.StartPosition = FormStartPosition.Manual;
		base.Bounds = bounds;
		base.TopMost = true;
		base.ShowInTaskbar = false;
		DoubleBuffered = true;
		Cursor = Cursors.Cross;
		base.KeyPreview = true;
		_shot = new Bitmap(bounds.Width, bounds.Height);
		using (Graphics graphics = Graphics.FromImage(_shot))
		{
			try
			{
				graphics.CopyFromScreen(bounds.Location, Point.Empty, bounds.Size);
			}
			catch
			{
				graphics.Clear(Color.Black);
			}
		}
		if (initial.HasValue)
		{
			Rectangle valueOrDefault = initial.GetValueOrDefault();
			if (valueOrDefault.Width > 0 && valueOrDefault.Height > 0)
			{
				_rect = Rectangle.Intersect(new Rectangle(valueOrDefault.X - bounds.X, valueOrDefault.Y - bounds.Y, valueOrDefault.Width, valueOrDefault.Height), new Rectangle(Point.Empty, bounds.Size));
			}
		}
		BuildBar();
	}

	private void BuildBar()
	{
		_bar = new Panel
		{
			BackColor = PanelBg,
			Size = new Size(500, 54),
			Visible = false
		};
		Font font = new Font(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eyf(), 10f, FontStyle.Bold);
		int num = 12;
		Button button = MakeBtn(_english ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eNS() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eNr(), PanelBg, Color.FromArgb(200, 200, 206), new Point(num, 10), new Size(66, 34), border: true);
		button.Click += delegate
		{
			Finish(Outcome.Cancel);
		};
		RoundCtl(button, 8);
		num += 76;
		string text = ((!_selectionOnly) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eOZ() : (_english ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.epB() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eNq()));
		Button button2 = MakeBtn(text, Violet, Color.White, new Point(num, 10), new Size(132, 34));
		button2.TextAlign = ContentAlignment.MiddleRight;
		button2.Padding = new Padding(0, 0, 14, 0);
		button2.Paint += delegate(object? _, PaintEventArgs pe)
		{
			if (_selectionOnly)
			{
				return;
			}
			pe.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
			using SolidBrush brush = new SolidBrush(Color.FromArgb(218, 255, 255, 255));
			using SolidBrush brush2 = new SolidBrush(Danger);
			pe.Graphics.FillEllipse(brush, 13, 10, 14, 14);
			pe.Graphics.FillEllipse(brush2, 16, 13, 8, 8);
		};
		if (_selectionOnly)
		{
			button2.TextAlign = ContentAlignment.MiddleCenter;
			button2.Padding = Padding.Empty;
		}
		button2.Click += delegate
		{
			Finish(_selectionOnly ? Outcome.SelectOnly : Outcome.Record);
		};
		RoundCtl(button2, 8);
		num += 142;
		Panel value = new Panel
		{
			BackColor = Color.FromArgb(70, 70, 78),
			Location = new Point(num, 15),
			Size = new Size(1, 24)
		};
		_bar.Controls.Add(button);
		_bar.Controls.Add(button2);
		_bar.Controls.Add(value);
		num += 12;
		(string, double)[] array = new(string, double)[3]
		{
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.epb(), 0.5625),
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.epC(), 1.7777777777777777),
			(_english ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.epD() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.epc(), 0.0)
		};
		for (int i = 0; i < array.Length; i++)
		{
			(string, double) tuple = array[i];
			string item = tuple.Item1;
			double item2 = tuple.Item2;
			Button chip = new Button
			{
				Text = item,
				Font = font,
				FlatStyle = FlatStyle.Flat,
				Location = new Point(num, 10),
				Size = new Size(64, 34),
				ForeColor = Color.FromArgb(176, 176, 184),
				BackColor = PanelBg,
				Tag = item2,
				TabStop = false,
				TextAlign = ContentAlignment.MiddleCenter
			};
			chip.FlatAppearance.BorderColor = Color.FromArgb(70, 70, 78);
			chip.Click += delegate
			{
				_aspect = (double)chip.Tag;
				SyncChips();
				ApplyAspect();
				Invalidate();
			};
			RoundCtl(chip, 8);
			_bar.Controls.Add(chip);
			num += 72;
		}
		_bar.Width = num + 12 - 8;
		using (GraphicsPath path = RoundedPath(new Rectangle(0, 0, _bar.Width, 54), 13))
		{
			_bar.Region = new Region(path);
		}
		_bar.Paint += delegate(object? _, PaintEventArgs pe)
		{
			pe.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
			using Pen pen = new Pen(Color.FromArgb(70, 70, 78));
			using GraphicsPath path2 = RoundedPath(new Rectangle(0, 0, _bar.Width - 1, 53), 13);
			pe.Graphics.DrawPath(pen, path2);
		};
		base.Controls.Add(_bar);
		SyncChips();
	}

	private static void RoundCtl(Control c, int rad)
	{
		using GraphicsPath path = RoundedPath(new Rectangle(0, 0, c.Width, c.Height), rad);
		c.Region = new Region(path);
	}

	protected override void OnShown(EventArgs e)
	{
		base.OnShown(e);
		PlaceBar();
		Invalidate();
	}

	private Button MakeBtn(string text, Color bg, Color fg, Point loc, Size size, bool border = false)
	{
		Button button = new Button();
		button.Text = text;
		button.Font = new Font(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eyf(), 9f, FontStyle.Bold);
		button.FlatStyle = FlatStyle.Flat;
		button.BackColor = bg;
		button.ForeColor = fg;
		button.Location = loc;
		button.Size = size;
		button.RightToLeft = RightToLeft.Yes;
		button.FlatAppearance.BorderSize = (border ? 1 : 0);
		button.FlatAppearance.BorderColor = Color.FromArgb(41, 41, 41);
		return button;
	}

	private void SyncChips()
	{
		if (_bar == null)
		{
			return;
		}
		foreach (Control control in _bar.Controls)
		{
			if (control.Tag is double num)
			{
				bool flag = Math.Abs(num - _aspect) < 0.001;
				control.BackColor = (flag ? Violet : PanelBg);
				control.ForeColor = (flag ? Color.White : Color.FromArgb(164, 164, 170));
			}
		}
	}

	private void ApplyAspect()
	{
		if (!(_aspect <= 0.0) && !_rect.IsEmpty)
		{
			_rect.Height = Math.Max(2, (int)Math.Round((double)_rect.Width / _aspect));
			ClampRect();
		}
	}

	private void PlaceBar()
	{
		if (_bar == null)
		{
			return;
		}
		_bar.Visible = !_rect.IsEmpty && _mode == Mode.None;
		if (_bar.Visible)
		{
			int x = Math.Clamp(_rect.X + (_rect.Width - _bar.Width) / 2, 8, base.ClientSize.Width - _bar.Width - 8);
			int num = _rect.Bottom + 12;
			if (num + _bar.Height > base.ClientSize.Height - 8)
			{
				num = Math.Max(8, _rect.Top - _bar.Height - 12);
			}
			_bar.Location = new Point(x, num);
		}
	}

	private static GraphicsPath RoundedPath(Rectangle r, int rad)
	{
		GraphicsPath graphicsPath = new GraphicsPath();
		graphicsPath.AddArc(r.X, r.Y, rad * 2, rad * 2, 180f, 90f);
		graphicsPath.AddArc(r.Right - rad * 2, r.Y, rad * 2, rad * 2, 270f, 90f);
		graphicsPath.AddArc(r.Right - rad * 2, r.Bottom - rad * 2, rad * 2, rad * 2, 0f, 90f);
		graphicsPath.AddArc(r.X, r.Bottom - rad * 2, rad * 2, rad * 2, 90f, 90f);
		graphicsPath.CloseFigure();
		return graphicsPath;
	}

	private Rectangle[] Handles()
	{
		Rectangle rect = _rect;
		int x = rect.X + rect.Width / 2 - 4;
		int y = rect.Y + rect.Height / 2 - 4;
		return new Rectangle[8]
		{
			new Rectangle(rect.X - 4, rect.Y - 4, 8, 8),
			new Rectangle(x, rect.Y - 4, 8, 8),
			new Rectangle(rect.Right - 4, rect.Y - 4, 8, 8),
			new Rectangle(rect.X - 4, y, 8, 8),
			new Rectangle(rect.Right - 4, y, 8, 8),
			new Rectangle(rect.X - 4, rect.Bottom - 4, 8, 8),
			new Rectangle(x, rect.Bottom - 4, 8, 8),
			new Rectangle(rect.Right - 4, rect.Bottom - 4, 8, 8)
		};
	}

	protected override void OnPaint(PaintEventArgs e)
	{
		Graphics graphics = e.Graphics;
		graphics.DrawImageUnscaled(_shot, 0, 0);
		using (SolidBrush brush = new SolidBrush(Color.FromArgb(115, 0, 0, 0)))
		{
			if (_rect.IsEmpty)
			{
				graphics.FillRectangle(brush, base.ClientRectangle);
			}
			else
			{
				graphics.FillRectangle(brush, 0, 0, base.ClientSize.Width, _rect.Top);
				graphics.FillRectangle(brush, 0, _rect.Bottom, base.ClientSize.Width, base.ClientSize.Height - _rect.Bottom);
				graphics.FillRectangle(brush, 0, _rect.Top, _rect.Left, _rect.Height);
				graphics.FillRectangle(brush, _rect.Right, _rect.Top, base.ClientSize.Width - _rect.Right, _rect.Height);
			}
		}
		if (!_rect.IsEmpty)
		{
			using Pen pen = new Pen(Violet, 2f);
			graphics.DrawRectangle(pen, _rect);
			using SolidBrush brush2 = new SolidBrush(Color.White);
			using Pen pen2 = new Pen(Violet);
			Rectangle[] array = Handles();
			foreach (Rectangle rect in array)
			{
				graphics.FillRectangle(brush2, rect);
				graphics.DrawRectangle(pen2, rect);
			}
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(3, 2);
			defaultInterpolatedStringHandler.AppendFormatted(_rect.Width);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.epd());
			defaultInterpolatedStringHandler.AppendFormatted(_rect.Height);
			DrawChip(graphics, defaultInterpolatedStringHandler.ToStringAndClear(), new Point(_rect.X + 10, _rect.Y + 10));
		}
		string text = ((!_selectionOnly) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.epE() : (_english ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.epF() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.epe()));
		using (Font font = new Font(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eyf(), 9f, FontStyle.Bold))
		{
			int num = (int)graphics.MeasureString(text, font).Width + 16;
			DrawChip(graphics, text, new Point(base.ClientSize.Width - num - 18, 16), rtl: true);
		}
		DrawMagnifier(graphics);
	}

	private static void DrawChip(Graphics g, string text, Point at, bool rtl = false)
	{
		using Font font = new Font(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eyf(), 9f, FontStyle.Bold);
		SizeF sizeF = g.MeasureString(text, font);
		Rectangle r = new Rectangle(at.X, at.Y, (int)sizeF.Width + 16, (int)sizeF.Height + 8);
		using SolidBrush brush = new SolidBrush(Color.FromArgb(205, 8, 8, 10));
		using Pen pen = new Pen(Color.FromArgb(41, 41, 41));
		using GraphicsPath path = RoundedPath(r, 7);
		g.FillPath(brush, path);
		g.DrawPath(pen, path);
		using SolidBrush brush2 = new SolidBrush(Color.White);
		StringFormat stringFormat = new StringFormat();
		if (rtl)
		{
			stringFormat.FormatFlags |= StringFormatFlags.DirectionRightToLeft;
		}
		g.DrawString(text, font, brush2, new RectangleF(r.X + 8, r.Y + 4, sizeF.Width, sizeF.Height), stringFormat);
	}

	private void DrawMagnifier(Graphics g)
	{
		Mode mode = _mode;
		if (mode == Mode.Create || mode == Mode.Resize)
		{
			int num = _cur.X + 24;
			int num2 = _cur.Y + 24;
			if (num + 110 > base.ClientSize.Width)
			{
				num = _cur.X - 110 - 24;
			}
			if (num2 + 110 + 24 > base.ClientSize.Height)
			{
				num2 = _cur.Y - 110 - 48;
			}
			Rectangle rectangle = new Rectangle(num, num2, 110, 110);
			Rectangle srcRect = new Rectangle(Math.Clamp(_cur.X - 6, 0, _shot.Width - 13), Math.Clamp(_cur.Y - 6, 0, _shot.Height - 13), 13, 13);
			g.InterpolationMode = InterpolationMode.NearestNeighbor;
			g.PixelOffsetMode = PixelOffsetMode.Half;
			g.DrawImage(_shot, rectangle, srcRect, GraphicsUnit.Pixel);
			g.InterpolationMode = InterpolationMode.Default;
			using (Pen pen = new Pen(Color.FromArgb(41, 41, 41)))
			{
				g.DrawRectangle(pen, rectangle);
			}
			using (Pen pen2 = new Pen(Violet))
			{
				g.DrawLine(pen2, rectangle.X + 55, rectangle.Y, rectangle.X + 55, rectangle.Bottom);
				g.DrawLine(pen2, rectangle.X, rectangle.Y + 55, rectangle.Right, rectangle.Y + 55);
			}
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(3, 2);
			defaultInterpolatedStringHandler.AppendFormatted(_cur.X);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eKL());
			defaultInterpolatedStringHandler.AppendFormatted(_cur.Y);
			DrawChip(g, defaultInterpolatedStringHandler.ToStringAndClear(), new Point(rectangle.X, rectangle.Bottom + 4));
		}
	}

	protected override void OnMouseDown(MouseEventArgs e)
	{
		_cur = e.Location;
		if (!_rect.IsEmpty)
		{
			Rectangle[] array = Handles();
			for (int i = 0; i < array.Length; i++)
			{
				if (array[i].Contains(e.Location))
				{
					_mode = Mode.Resize;
					_handle = i;
					_rectStart = _rect;
					_dragStart = e.Location;
					PlaceBar();
					return;
				}
			}
			if (_rect.Contains(e.Location))
			{
				_mode = Mode.Move;
				_rectStart = _rect;
				_dragStart = e.Location;
				PlaceBar();
				return;
			}
		}
		_mode = Mode.Create;
		_dragStart = e.Location;
		_rect = new Rectangle(e.Location, Size.Empty);
		PlaceBar();
		Invalidate();
	}

	protected override void OnMouseMove(MouseEventArgs e)
	{
		_cur = e.Location;
		switch (_mode)
		{
		case Mode.Create:
		{
			int x = Math.Min(_dragStart.X, e.X);
			int num3 = Math.Min(_dragStart.Y, e.Y);
			int num4 = Math.Abs(e.X - _dragStart.X);
			int num5 = Math.Abs(e.Y - _dragStart.Y);
			if (_aspect > 0.0)
			{
				num5 = Math.Max(2, (int)Math.Round((double)num4 / _aspect));
			}
			_rect = new Rectangle(x, (_dragStart.Y <= e.Y || _aspect > 0.0) ? num3 : Math.Min(_dragStart.Y, _dragStart.Y - num5), num4, num5);
			if (_aspect > 0.0 && e.Y < _dragStart.Y)
			{
				_rect.Y = _dragStart.Y - num5;
			}
			ClampRect();
			break;
		}
		case Mode.Move:
		{
			Rectangle rectStart2 = _rectStart;
			rectStart2.X = _rectStart.X + e.X - _dragStart.X;
			rectStart2.Y = _rectStart.Y + e.Y - _dragStart.Y;
			_rect = rectStart2;
			ClampRect();
			break;
		}
		case Mode.Resize:
		{
			int num = e.X - _dragStart.X;
			int num2 = e.Y - _dragStart.Y;
			Rectangle rectStart = _rectStart;
			int handle = _handle;
			if (handle == 0 || handle == 3 || handle == 5)
			{
				rectStart.X += num;
				rectStart.Width -= num;
			}
			handle = _handle;
			if (handle == 2 || handle == 4 || handle == 7)
			{
				rectStart.Width += num;
			}
			handle = _handle;
			if ((uint)handle <= 2u)
			{
				rectStart.Y += num2;
				rectStart.Height -= num2;
			}
			handle = _handle;
			if ((uint)(handle - 5) <= 2u)
			{
				rectStart.Height += num2;
			}
			if (rectStart.Width < 2)
			{
				rectStart.X = Math.Min(rectStart.X, rectStart.Right);
				rectStart.Width = 2;
			}
			if (rectStart.Height < 2)
			{
				rectStart.Y = Math.Min(rectStart.Y, rectStart.Bottom);
				rectStart.Height = 2;
			}
			_rect = rectStart;
			if (_aspect > 0.0)
			{
				ApplyAspect();
			}
			ClampRect();
			break;
		}
		default:
		{
			Cursor cursor = ((_rect.IsEmpty || !Handles().Any((Rectangle h) => h.Contains(e.Location))) ? ((!_rect.IsEmpty && _rect.Contains(e.Location)) ? Cursors.SizeAll : Cursors.Cross) : Cursors.SizeAll);
			Cursor = cursor;
			return;
		}
		}
		Invalidate();
	}

	protected override void OnMouseUp(MouseEventArgs e)
	{
		if (_mode == Mode.Create && (_rect.Width < 8 || _rect.Height < 8))
		{
			_rect = Rectangle.Empty;
		}
		_mode = Mode.None;
		PlaceBar();
		Invalidate();
	}

	protected override void OnKeyDown(KeyEventArgs e)
	{
		int num = ((!e.Shift) ? 1 : 10);
		switch (e.KeyCode)
		{
		default:
			return;
		case Keys.Escape:
			Finish(Outcome.Cancel);
			return;
		case Keys.Return:
			Finish(_selectionOnly ? Outcome.SelectOnly : Outcome.Record);
			return;
		case Keys.Left:
			_rect.X -= num;
			break;
		case Keys.Right:
			_rect.X += num;
			break;
		case Keys.Up:
			_rect.Y -= num;
			break;
		case Keys.Down:
			_rect.Y += num;
			break;
		}
		ClampRect();
		PlaceBar();
		Invalidate();
	}

	private void ClampRect()
	{
		_rect.X = Math.Clamp(_rect.X, 0, Math.Max(0, base.ClientSize.Width - _rect.Width));
		_rect.Y = Math.Clamp(_rect.Y, 0, Math.Max(0, base.ClientSize.Height - _rect.Height));
		_rect.Width = Math.Min(_rect.Width, base.ClientSize.Width - _rect.X);
		_rect.Height = Math.Min(_rect.Height, base.ClientSize.Height - _rect.Y);
	}

	private void Finish(Outcome o)
	{
		if (o != 0)
		{
			if (_rect.Width < 8 || _rect.Height < 8)
			{
				return;
			}
			Rectangle bounds = base.Bounds;
			Selection = new Rectangle(bounds.X + _rect.X, bounds.Y + _rect.Y, _rect.Width & -2, _rect.Height & -2);
		}
		Result = o;
		base.DialogResult = ((o != 0) ? DialogResult.OK : DialogResult.Cancel);
		Close();
	}

	protected override void Dispose(bool disposing)
	{
		if (disposing)
		{
			_shot.Dispose();
		}
		base.Dispose(disposing);
	}
}
