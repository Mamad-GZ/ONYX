using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using ONYX.App.Forms.Theme;

namespace ONYX.App.Forms.Controls;

[DesignerCategory("Code")]
internal sealed class GcButton : Button
{
	private GcButtonVariant _variant;

	private GcButtonSize _size = GcButtonSize.Md;

	private int _cornerRadius = 4;

	private bool _pressed;

	private bool _hover;

	[DefaultValue(GcButtonVariant.Primary)]
	public GcButtonVariant Variant
	{
		get
		{
			return _variant;
		}
		set
		{
			_variant = value;
			Invalidate();
		}
	}

	[DefaultValue(GcButtonSize.Md)]
	public GcButtonSize SizeVariant
	{
		get
		{
			return _size;
		}
		set
		{
			_size = value;
			ApplyFont();
			Invalidate();
		}
	}

	[DefaultValue(4)]
	public int CornerRadius
	{
		get
		{
			return _cornerRadius;
		}
		set
		{
			_cornerRadius = value;
			Invalidate();
		}
	}

	public GcButton()
	{
		base.FlatStyle = FlatStyle.Flat;
		base.FlatAppearance.BorderSize = 0;
		SetStyle(ControlStyles.UserPaint | ControlStyles.ResizeRedraw | ControlStyles.SupportsTransparentBackColor | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, value: true);
		DoubleBuffered = true;
		BackColor = Color.Transparent;
		Cursor = Cursors.Hand;
		AutoSize = false;
		ApplyFont();
	}

	private void ApplyFont()
	{
		Font = ((_size == GcButtonSize.Sm) ? GcFonts.Persian(10.5f, GcWeight.Bold) : GcFonts.Persian(12f, GcWeight.Bold));
	}

	private (int h, int padX) Metrics()
	{
		if (_size != 0)
		{
			return (h: 48, padX: 26);
		}
		return (h: 40, padX: 18);
	}

	public override Size GetPreferredSize(Size proposed)
	{
		var (height, num) = Metrics();
		return new Size(TextRenderer.MeasureText(Text, Font, new Size(int.MaxValue, int.MaxValue), TextFormatFlags.SingleLine | TextFormatFlags.NoPadding).Width + num * 2, height);
	}

	protected override void OnMouseEnter(EventArgs e)
	{
		_hover = true;
		Invalidate();
		base.OnMouseEnter(e);
	}

	protected override void OnEnabledChanged(EventArgs e)
	{
		Invalidate();
		base.OnEnabledChanged(e);
	}

	protected override void OnTextChanged(EventArgs e)
	{
		Invalidate();
		base.OnTextChanged(e);
	}

	protected override void OnMouseLeave(EventArgs e)
	{
		_hover = false;
		_pressed = false;
		Invalidate();
		base.OnMouseLeave(e);
	}

	protected override void OnMouseDown(MouseEventArgs e)
	{
		_pressed = true;
		Invalidate();
		base.OnMouseDown(e);
	}

	protected override void OnMouseUp(MouseEventArgs e)
	{
		_pressed = false;
		Invalidate();
		base.OnMouseUp(e);
	}

	protected override void OnPaint(PaintEventArgs e)
	{
		Graphics graphics = e.Graphics;
		GcDraw.HiQuality(graphics);
		Control parent = base.Parent;
		Color color;
		if (parent != null)
		{
			Color backColor = parent.BackColor;
			if (backColor.A == byte.MaxValue)
			{
				color = backColor;
				goto IL_0038;
			}
		}
		color = GcColors.Base;
		goto IL_0038;
		IL_0038:
		using (SolidBrush brush = new SolidBrush(color))
		{
			graphics.FillRectangle(brush, base.ClientRectangle);
		}
		Rectangle rectangle = new Rectangle(0, 0, base.Width - 1, base.Height - 1);
		if (_pressed)
		{
			rectangle.Inflate(-1, -1);
		}
		var (color2, color3, foreColor, num) = Palette();
		if (!base.Enabled)
		{
			color2 = ((color2.A == 0) ? color2 : GcColors.Elevated);
			color3 = ((color3.A == 0) ? color3 : GcColors.HairlineStrong);
			foreColor = GcColors.TextLow;
		}
		using GraphicsPath path = GcDraw.RoundedRect(rectangle, _cornerRadius);
		if (color2.A > 0)
		{
			Color color4 = color2;
			if (_hover && !_pressed)
			{
				color4 = ControlPaint.Light(color2, 0.06f);
			}
			using SolidBrush brush2 = new SolidBrush(color4);
			graphics.FillPath(brush2, path);
		}
		if (num > 0 && color3.A > 0)
		{
			using Pen pen = new Pen(color3, num);
			Rectangle r = rectangle;
			r.Inflate(-(num - 1), -(num - 1));
			using GraphicsPath path2 = GcDraw.RoundedRect(r, _cornerRadius);
			graphics.DrawPath(pen, path2);
		}
		TextFormatFlags textFormatFlags = TextFormatFlags.EndEllipsis | TextFormatFlags.HorizontalCenter | TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine | TextFormatFlags.VerticalCenter;
		if (RightToLeft == RightToLeft.Yes)
		{
			textFormatFlags |= TextFormatFlags.RightToLeft;
		}
		TextRenderer.DrawText(graphics, Text, Font, rectangle, foreColor, textFormatFlags);
	}

	private (Color fill, Color border, Color text, int borderWidth) Palette()
	{
		return _variant switch
		{
			GcButtonVariant.Primary => (fill: GcColors.Violet, border: Color.Transparent, text: GcColors.Text, borderWidth: 0), 
			GcButtonVariant.Gold => (fill: GcColors.Gold, border: Color.Transparent, text: Color.Black, borderWidth: 0), 
			GcButtonVariant.Outline => (fill: Color.Transparent, border: GcColors.HairlineStrong, text: GcColors.Text, borderWidth: 1), 
			GcButtonVariant.Ghost => (fill: Color.Transparent, border: Color.Transparent, text: GcColors.Violet, borderWidth: 0), 
			GcButtonVariant.GhostGold => (fill: Color.Transparent, border: Color.Transparent, text: GcColors.Gold, borderWidth: 0), 
			GcButtonVariant.Danger => (fill: Color.Transparent, border: GcColors.Danger, text: GcColors.Danger, borderWidth: 1), 
			_ => (fill: GcColors.Violet, border: Color.Transparent, text: GcColors.Text, borderWidth: 0), 
		};
	}
}
