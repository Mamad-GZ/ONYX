using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using ONYX.App.Forms.Theme;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Forms.Controls;

[DesignerCategory("Code")]
internal sealed class StatusPill : GcControl
{
	private GcTone _tone;

	private string _label = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DdS();

	private bool _pulse;

	private Timer? _pulseTimer;

	private float _pulsePhase;

	private const int PadV = 7;

	private const int PadRight = 14;

	private const int PadLeft = 12;

	private const int Gap = 8;

	private const int Dot = 8;

	[DefaultValue(GcTone.Success)]
	public GcTone Tone
	{
		get
		{
			return _tone;
		}
		set
		{
			_tone = value;
			RecalcSize();
			Invalidate();
		}
	}

	public string Label
	{
		get
		{
			return _label;
		}
		set
		{
			_label = value ?? string.Empty;
			RecalcSize();
			Invalidate();
		}
	}

	[DefaultValue(false)]
	public bool Pulse
	{
		get
		{
			return _pulse;
		}
		set
		{
			if (_pulse == value)
			{
				return;
			}
			_pulse = value;
			if (_pulse)
			{
				if (_pulseTimer == null)
				{
					_pulseTimer = new Timer
					{
						Interval = 50
					};
				}
				_pulseTimer.Tick += OnPulseTick;
				_pulseTimer.Start();
			}
			else
			{
				if (_pulseTimer != null)
				{
					_pulseTimer.Stop();
					_pulseTimer.Tick -= OnPulseTick;
				}
				Invalidate();
			}
		}
	}

	private bool HasDot => _tone != GcTone.Neutral;

	public StatusPill()
	{
		base.Height = 34;
		Font = GcFonts.Persian(9.75f, GcWeight.Bold);
		RightToLeft = RightToLeft.Yes;
	}

	private void OnPulseTick(object? s, EventArgs e)
	{
		_pulsePhase += 0.08f;
		if (_pulsePhase > (float)Math.PI * 2f)
		{
			_pulsePhase -= (float)Math.PI * 2f;
		}
		Invalidate();
	}

	protected override void OnTextChanged(EventArgs e)
	{
		base.OnTextChanged(e);
	}

	public void SetStatus(GcTone tone, string label)
	{
		_tone = tone;
		_label = label ?? string.Empty;
		RecalcSize();
		Invalidate();
	}

	protected override void OnFontChanged(EventArgs e)
	{
		base.OnFontChanged(e);
		RecalcSize();
	}

	private void RecalcSize()
	{
		int width = TextRenderer.MeasureText(_label, Font, new Size(int.MaxValue, int.MaxValue), TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine).Width;
		int width2 = 26 + width + 6 + (HasDot ? 16 : 0);
		base.Width = width2;
	}

	private (Color bg, Color fg, Color border) Palette()
	{
		return _tone switch
		{
			GcTone.Success => (bg: GcColors.SuccessDim, fg: GcColors.Success, border: GcColors.Success), 
			GcTone.Warning => (bg: GcColors.WarningDim, fg: GcColors.Warning, border: GcColors.Warning), 
			GcTone.Danger => (bg: GcColors.DangerDim, fg: GcColors.Danger, border: GcColors.Danger), 
			_ => (bg: GcColors.NeutralPill, fg: GcColors.TextMid, border: GcColors.HairlineStrong), 
		};
	}

	protected override void OnPaint(PaintEventArgs e)
	{
		Graphics graphics = e.Graphics;
		GcDraw.HiQuality(graphics);
		var (color, color2, color3) = Palette();
		using GraphicsPath path = GcDraw.PillF(new RectangleF(0.75f, 0.75f, (float)base.Width - 1.5f, (float)base.Height - 1.5f));
		using (SolidBrush brush = new SolidBrush(color))
		{
			graphics.FillPath(brush, path);
		}
		using (Pen pen = new Pen(color3, 1.25f))
		{
			graphics.DrawPath(pen, path);
		}
		int num = base.Height / 2;
		int num2 = base.Width - 14;
		int num3 = num2;
		if (HasDot)
		{
			Color color4 = color2;
			if (_pulse && _tone == GcTone.Success)
			{
				float num4 = (MathF.Sin(_pulsePhase) + 1f) / 2f;
				color4 = Color.FromArgb((int)(140f + 115f * num4), color2);
			}
			int num5 = num2 - 8;
			int y = num - 4;
			using SolidBrush brush2 = new SolidBrush(color4);
			graphics.FillEllipse(brush2, num5, y, 8, 8);
			num3 = num5 - 8;
		}
		Rectangle bounds = new Rectangle(12, 0, Math.Max(0, num3 - 12), base.Height);
		TextFormatFlags flags = TextFormatFlags.NoPrefix | TextFormatFlags.Right | TextFormatFlags.RightToLeft | TextFormatFlags.SingleLine | TextFormatFlags.VerticalCenter;
		TextRenderer.DrawText(graphics, _label, Font, bounds, color2, flags);
	}

	protected override void Dispose(bool disposing)
	{
		if (disposing && _pulseTimer != null)
		{
			_pulseTimer.Stop();
			_pulseTimer.Dispose();
		}
		base.Dispose(disposing);
	}
}
