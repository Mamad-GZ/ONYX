using System;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Drawing;
using System.Windows.Forms;
using ONYX.App.Forms.Theme;

namespace ONYX.App.Forms.Controls;

[DesignerCategory("Code")]
internal sealed class GcLabel : GcControl
{
	private string _text = string.Empty;

	private GcHAlign _hAlign;

	private bool _wrap;

	private bool _rtlReading = true;

	private bool _topAlign;

	public override string Text
	{
		get
		{
			return _text;
		}
		[param: AllowNull]
		set
		{
			_text = value ?? string.Empty;
			Invalidate();
		}
	}

	[DefaultValue(GcHAlign.Right)]
	public GcHAlign HAlign
	{
		get
		{
			return _hAlign;
		}
		set
		{
			_hAlign = value;
			Invalidate();
		}
	}

	[DefaultValue(false)]
	public bool Wrap
	{
		get
		{
			return _wrap;
		}
		set
		{
			_wrap = value;
			Invalidate();
		}
	}

	[DefaultValue(true)]
	public bool RtlReading
	{
		get
		{
			return _rtlReading;
		}
		set
		{
			_rtlReading = value;
			Invalidate();
		}
	}

	[DefaultValue(false)]
	public bool TopAlign
	{
		get
		{
			return _topAlign;
		}
		set
		{
			_topAlign = value;
			Invalidate();
		}
	}

	private TextFormatFlags Flags()
	{
		TextFormatFlags textFormatFlags = TextFormatFlags.NoPrefix;
		TextFormatFlags textFormatFlags2 = textFormatFlags;
		textFormatFlags = textFormatFlags2 | (_hAlign switch
		{
			GcHAlign.Center => TextFormatFlags.HorizontalCenter, 
			GcHAlign.Left => TextFormatFlags.Default, 
			_ => TextFormatFlags.Right, 
		});
		textFormatFlags |= ((!_topAlign) ? TextFormatFlags.VerticalCenter : TextFormatFlags.Default);
		textFormatFlags = ((!_wrap) ? (textFormatFlags | (TextFormatFlags.EndEllipsis | TextFormatFlags.SingleLine)) : (textFormatFlags | TextFormatFlags.WordBreak));
		if (_rtlReading)
		{
			textFormatFlags |= TextFormatFlags.RightToLeft;
		}
		return textFormatFlags;
	}

	public int MeasureHeight(int width)
	{
		return TextRenderer.MeasureText(_text, Font, new Size(Math.Max(1, width), int.MaxValue), Flags()).Height;
	}

	public int MeasureHeight(IDeviceContext dc, int width)
	{
		return TextRenderer.MeasureText(dc, _text, Font, new Size(Math.Max(1, width), int.MaxValue), Flags()).Height;
	}

	public int MeasureWidth()
	{
		return TextRenderer.MeasureText(_text, Font, new Size(int.MaxValue, int.MaxValue), TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine | TextFormatFlags.NoPadding).Width;
	}

	protected override void OnPaint(PaintEventArgs e)
	{
		GcDraw.HiQuality(e.Graphics);
		TextRenderer.DrawText(e.Graphics, _text, Font, base.ClientRectangle, ForeColor, Flags());
	}
}
