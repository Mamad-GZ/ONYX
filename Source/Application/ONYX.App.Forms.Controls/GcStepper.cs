using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using ONYX.App.Forms.Theme;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Forms.Controls;

[DesignerCategory("Code")]
internal sealed class GcStepper : GcControl
{
	private const int BtnW = 34;

	private int _value;

	private int _min;

	private int _max = 100;

	private int _step = 1;

	private string _unit = string.Empty;

	private int _hover;

	private Timer? _repeat;

	private int _repeatDir;

	[DefaultValue(0)]
	public int Minimum
	{
		get
		{
			return _min;
		}
		set
		{
			_min = value;
			SetValueSilently(_value);
		}
	}

	[DefaultValue(100)]
	public int Maximum
	{
		get
		{
			return _max;
		}
		set
		{
			_max = value;
			SetValueSilently(_value);
		}
	}

	[DefaultValue(1)]
	public int Step
	{
		get
		{
			return _step;
		}
		set
		{
			_step = Math.Max(1, value);
		}
	}

	public string Unit
	{
		get
		{
			return _unit;
		}
		set
		{
			_unit = value ?? string.Empty;
			Invalidate();
		}
	}

	public int Value
	{
		get
		{
			return _value;
		}
		set
		{
			int num = Math.Clamp(value, _min, _max);
			if (num != _value)
			{
				_value = num;
				Invalidate();
				this.ValueChanged?.Invoke(this, EventArgs.Empty);
			}
		}
	}

	private Rectangle MinusRect => new Rectangle(0, 0, 34, base.Height);

	private Rectangle PlusRect => new Rectangle(base.Width - 34, 0, 34, base.Height);

	public event EventHandler? ValueChanged;

	public GcStepper()
	{
		base.Width = 132;
		base.Height = 34;
		Font = GcFonts.Latin(11f, GcWeight.DemiBold);
		Cursor = Cursors.Hand;
	}

	public void SetValueSilently(int value)
	{
		_value = Math.Clamp(value, _min, _max);
		Invalidate();
	}

	protected override void OnMouseDown(MouseEventArgs e)
	{
		base.OnMouseDown(e);
		if (e.Button != MouseButtons.Left)
		{
			return;
		}
		int num = (MinusRect.Contains(e.Location) ? (-1) : (PlusRect.Contains(e.Location) ? 1 : 0));
		if (num != 0)
		{
			Value += num * _step;
			_repeatDir = num;
			if (_repeat == null)
			{
				_repeat = new Timer();
			}
			_repeat.Interval = 350;
			_repeat.Tick -= OnRepeatTick;
			_repeat.Tick += OnRepeatTick;
			_repeat.Start();
		}
	}

	private void OnRepeatTick(object? s, EventArgs e)
	{
		_repeat.Interval = 70;
		Value += _repeatDir * _step;
	}

	protected override void OnMouseUp(MouseEventArgs e)
	{
		base.OnMouseUp(e);
		_repeat?.Stop();
	}

	protected override void OnMouseLeave(EventArgs e2)
	{
		base.OnMouseLeave(e2);
		_repeat?.Stop();
		if (_hover != 0)
		{
			_hover = 0;
			Invalidate();
		}
	}

	protected override void Dispose(bool disposing)
	{
		if (disposing)
		{
			_repeat?.Stop();
			_repeat?.Dispose();
		}
		base.Dispose(disposing);
	}

	protected override void OnMouseMove(MouseEventArgs e)
	{
		base.OnMouseMove(e);
		int num = (MinusRect.Contains(e.Location) ? (-1) : (PlusRect.Contains(e.Location) ? 1 : 0));
		if (num != _hover)
		{
			_hover = num;
			Invalidate();
		}
	}

	protected override void OnPaint(PaintEventArgs e)
	{
		Graphics graphics = e.Graphics;
		GcDraw.HiQuality(graphics);
		using (GraphicsPath path = GcDraw.RoundedRectF(new RectangleF(0.5f, 0.5f, (float)base.Width - 1f, (float)base.Height - 1f), 4f))
		{
			using SolidBrush brush = new SolidBrush(GcColors.Elevated);
			graphics.FillPath(brush, path);
			using Pen pen = new Pen(GcColors.HairlineStrong, 1f);
			graphics.DrawPath(pen, path);
		}
		DrawBtn(graphics, MinusRect, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ega(), _hover == -1);
		DrawBtn(graphics, PlusRect, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.rJ(), _hover == 1);
		using (Pen pen2 = new Pen(GcColors.Hairline, 1f))
		{
			graphics.DrawLine(pen2, 34, 4, 34, base.Height - 4);
			graphics.DrawLine(pen2, base.Width - 34, 4, base.Width - 34, base.Height - 4);
		}
		TextRenderer.DrawText(bounds: new Rectangle(34, 0, base.Width - 68, base.Height), dc: graphics, text: _value + _unit, font: Font, foreColor: GcColors.Text, flags: TextFormatFlags.HorizontalCenter | TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine | TextFormatFlags.VerticalCenter);
	}

	private void DrawBtn(Graphics g, Rectangle r, string glyph, bool hover)
	{
		if (hover)
		{
			using SolidBrush brush = new SolidBrush(GcColors.BlendOnBase(GcColors.Violet, 0.25));
			g.FillRectangle(brush, r);
		}
		TextRenderer.DrawText(g, glyph, GcFonts.Latin(13f, GcWeight.Bold), r, hover ? GcColors.Text : GcColors.TextMid, TextFormatFlags.HorizontalCenter | TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine | TextFormatFlags.VerticalCenter);
	}
}
