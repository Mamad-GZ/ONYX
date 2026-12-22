using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Forms;
using ONYX.App.Forms.Theme;
using ONYX.App.Models;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services;

public sealed class OverlayWindow : Form, IHudPlacementSink
{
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

	internal readonly record struct HudPlacement(bool CustomMode, bool CustomSet, int X, int Y)
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gJK());
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ci());
			if (PrintMembers(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool PrintMembers(StringBuilder builder)
		{
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gJk());
			builder.Append(CustomMode.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gJL());
			builder.Append(CustomSet.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.li());
			builder.Append(X.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.LP());
			builder.Append(Y.ToString());
			return true;
		}
	}

	private sealed class MetricItem
	{
		public string Label = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();

		public string Unit = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();

		public string Fmt = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs();

		public float Max = 100f;

		public Func<float?> Get = () => (float?)null;

		public string? MeasureAs;

		public float? Alarm;

		public string? FmtBig;
	}

	private sealed class GroupInfo
	{
		public string Name = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();

		public Color Color;

		public List<MetricItem> Items = new List<MetricItem>();
	}

	private sealed class RtssRow
	{
		public string Name = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();

		public Color Color;

		public List<(string val, string unit, string meas, bool hot)> Cols = new List<(string, string, string, bool)>();
	}

	private sealed class RtssLayout
	{
		public List<RtssRow> Rows = new List<RtssRow>();

		public float[] ValW = Array.Empty<float>();

		public float[] UnitW = Array.Empty<float>();

		public int RowH;

		public int Width;

		public int Height;

		public int NameW;
	}

	private sealed class Ink : IDisposable
	{
		public readonly Graphics G;

		public readonly StringFormat Sf = new StringFormat(StringFormat.GenericTypographic)
		{
			FormatFlags = (StringFormatFlags.NoWrap | StringFormatFlags.NoClip)
		};

		private readonly SolidBrush? _shadow;

		public IHudSink? Sink;

		public Action<Graphics, string, RectangleF>? OnPart;

		private string _role = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dwy();

		private readonly Dictionary<Font, float> _digitW = new Dictionary<Font, float>();

		private readonly Dictionary<Font, Font> _slash = new Dictionary<Font, Font>();

		public Ink(Graphics g, bool shadow)
		{
			G = g;
			if (shadow)
			{
				_shadow = new SolidBrush(ShadowColor);
			}
		}

		public Ink Part(string role)
		{
			_role = role;
			return this;
		}

		private float Off(Font f)
		{
			return ShadowOffset(EmPx(f));
		}

		private Color Tone(int inkAlpha)
		{
			if (inkAlpha < 255)
			{
				return Color.FromArgb(ShadowColor.A * inkAlpha / 255, ShadowColor);
			}
			return ShadowColor;
		}

		private void DrawShadow(GraphicsPath path, float d, float stroke, int inkAlpha)
		{
			if (_shadow == null)
			{
				return;
			}
			Color color = Tone(inkAlpha);
			GraphicsState gstate = G.Save();
			G.TranslateTransform(d, d);
			using (SolidBrush brush = new SolidBrush(color))
			{
				G.FillPath(brush, path);
			}
			if (stroke > 0f)
			{
				using Pen pen = new Pen(color, stroke)
				{
					LineJoin = LineJoin.Round
				};
				G.DrawPath(pen, path);
			}
			G.Restore(gstate);
		}

		public float MeasW(string t, Font f)
		{
			return G.MeasureString(t, f, PointF.Empty, Sf).Width;
		}

		public float DigitW(Font f)
		{
			if (_digitW.TryGetValue(f, out var value))
			{
				return value;
			}
			for (char c = '0'; c <= '9'; c = (char)(c + 1))
			{
				value = Math.Max(value, MeasW(c.ToString(), f));
			}
			_digitW[f] = value;
			return value;
		}

		public float TabW(string t, Font f)
		{
			float num = DigitW(f);
			float num2 = 0f;
			for (int i = 0; i < t.Length; i++)
			{
				char c = t[i];
				num2 += (char.IsDigit(c) ? num : MeasW(c.ToString(), f));
			}
			return num2;
		}

		public void FatBase(string t, Font f, Color c, float x, float wdt, float baselineY)
		{
			StrFat(t, f, c, new RectangleF(x, baselineY - Ascent(f), wdt, f.GetHeight(G) * 1.4f), StringAlignment.Near, StringAlignment.Near, 0f);
		}

		private Font SlashFont(Font f)
		{
			if (_slash.TryGetValue(f, out var value))
			{
				return value;
			}
			value = new Font(f.FontFamily, f.SizeInPoints * 0.78f, f.Style);
			_slash[f] = value;
			return value;
		}

		public float UnitW(string t, Font f)
		{
			float num = 0f;
			for (int i = 0; i < t.Length; i++)
			{
				char c = t[i];
				num += MeasW(c.ToString(), (c == '/') ? SlashFont(f) : f);
			}
			return num;
		}

		public void UnitFat(string t, Font f, Color c, float x, float baselineY, bool trueBaseline)
		{
			for (int i = 0; i < t.Length; i++)
			{
				char c2 = t[i];
				Font f2 = ((c2 == '/') ? SlashFont(f) : f);
				string t2 = c2.ToString();
				float num = MeasW(t2, f2);
				if (trueBaseline)
				{
					FatBase(t2, f2, c, x, num + 3f, baselineY);
				}
				else
				{
					StrFatBase(t2, f2, c, x, num + 3f, baselineY);
				}
				x += num;
			}
		}

		public void TabFatBase(string t, Font f, Color c, float x, float baselineY)
		{
			float num = DigitW(f);
			for (int i = 0; i < t.Length; i++)
			{
				char c2 = t[i];
				string t2 = c2.ToString();
				float num2 = MeasW(t2, f);
				float num3 = (char.IsDigit(c2) ? num : num2);
				if (!char.IsWhiteSpace(c2))
				{
					FatBase(t2, f, c, x + (num3 - num2) / 2f, num2 + 3f, baselineY);
				}
				x += num3;
			}
		}

		public float Ascent(Font f)
		{
			return f.GetHeight(G) * (float)f.FontFamily.GetCellAscent(f.Style) / (float)f.FontFamily.GetLineSpacing(f.Style);
		}

		public float Descent(Font f)
		{
			return f.GetHeight(G) * (float)f.FontFamily.GetCellDescent(f.Style) / (float)f.FontFamily.GetLineSpacing(f.Style);
		}

		public float EmPx(Font f)
		{
			return f.SizeInPoints * G.DpiY / 72f;
		}

		public void Shadow(string t, Font f, RectangleF r, StringFormat fmt, int inkAlpha = 255)
		{
			if (_shadow == null || t.Length == 0)
			{
				return;
			}
			float num = Off(f);
			RectangleF layoutRectangle = new RectangleF(r.X + num, r.Y + num, r.Width, r.Height);
			if (inkAlpha >= 255)
			{
				G.DrawString(t, f, _shadow, layoutRectangle, fmt);
				return;
			}
			using SolidBrush brush = new SolidBrush(Tone(inkAlpha));
			G.DrawString(t, f, brush, layoutRectangle, fmt);
		}

		public void Str(string t, Font f, Color c, RectangleF r, StringAlignment h, StringAlignment v)
		{
			Sf.Alignment = h;
			Sf.LineAlignment = v;
			if (OnPart != null)
			{
				float num = Math.Min(r.Width, MeasW(t, f));
				float x = h switch
				{
					StringAlignment.Center => r.X + (r.Width - num) / 2f, 
					StringAlignment.Far => r.Right - num, 
					_ => r.X, 
				};
				OnPart(G, _role, new RectangleF(x, r.Y, num, Math.Min(r.Height, f.GetHeight(G))));
			}
			IHudSink sink = Sink;
			if (sink != null && sink.Takes(t))
			{
				sink.Text(t, f, c, r, h, v, gdi: true, G);
				return;
			}
			Shadow(t, f, r, Sf, c.A);
			using SolidBrush brush = new SolidBrush(c);
			G.DrawString(t, f, brush, r, Sf);
		}

		public void StrBase(string t, Font f, Color c, float x, float wdt, float baselineY, StringAlignment h)
		{
			Str(t, f, c, new RectangleF(x, baselineY - Ascent(f), wdt, f.GetHeight(G) * 1.4f), h, StringAlignment.Near);
		}

		public void StrFat(string t, Font f, Color c, RectangleF r, StringAlignment h, StringAlignment v, float stroke)
		{
			Sf.Alignment = h;
			Sf.LineAlignment = v;
			IHudSink sink = Sink;
			if (sink != null && sink.Takes(t))
			{
				sink.Text(t, f, c, r, h, v, gdi: false, G);
				return;
			}
			using GraphicsPath graphicsPath = new GraphicsPath();
			graphicsPath.AddString(t, f.FontFamily, (int)f.Style, f.SizeInPoints * G.DpiY / 72f, r, Sf);
			OnPart?.Invoke(G, _role, graphicsPath.GetBounds());
			DrawShadow(graphicsPath, Off(f), stroke, c.A);
			using SolidBrush brush = new SolidBrush(c);
			G.FillPath(brush, graphicsPath);
			if (stroke > 0f)
			{
				using (Pen pen = new Pen(c, stroke)
				{
					LineJoin = LineJoin.Round
				})
				{
					G.DrawPath(pen, graphicsPath);
					return;
				}
			}
		}

		public void StrFatBase(string t, Font f, Color c, float x, float wdt, float baselineY)
		{
			float num = f.GetHeight(G) * 1.4f;
			StrFat(t, f, c, new RectangleF(x, baselineY + Descent(f) - num, wdt, num), StringAlignment.Near, StringAlignment.Far, 0f);
		}

		public void Dispose()
		{
			Sf.Dispose();
			_shadow?.Dispose();
			foreach (Font value in _slash.Values)
			{
				value.Dispose();
			}
		}
	}

	internal static float RenderDpi = 96f;

	private static bool _dpiLogged;

	private const uint GW_HWNDPREV = 3u;

	private const int SW_SHOWNOACTIVATE = 4;

	private static readonly nint HWND_TOPMOST = new IntPtr(-1);

	private const uint SWP_NOSIZE = 1u;

	private const uint SWP_NOMOVE = 2u;

	private const uint SWP_NOACTIVATE = 16u;

	private const int ULW_ALPHA = 2;

	private const byte AC_SRC_OVER = 0;

	private const byte AC_SRC_ALPHA = 1;

	private int _bgAlpha = 200;

	private int _bgPct = 78;

	private int _fgAlpha = 255;

	private HudPreset _pal = HudPalette.Default;

	private List<(string Role, RectangleF Bounds)>? _colorParts;

	private bool _showClock;

	private bool _showSession;

	private bool _showNames = true;

	private bool _tempAlarm;

	private bool _textShadow = true;

	private List<List<string>>? _cols;

	private List<string>? _rowOrder;

	private DateTime? _sessionStartUtc;

	private DateTime? _testNow;

	private TimeSpan? _testSession;

	private FpsMonitorService.LiveSample? _live;

	private float? _gpuTemp;

	private float? _cpuTemp;

	private float? _gpuClock;

	private float? _gpuLoad;

	private float? _gpuFan;

	private float? _vram;

	private float? _cpuLoad;

	private float? _gpuMemClock;

	private float? _gpuHotspot;

	private float? _gpuFanRpm;

	private float? _gpuVramTemp;

	private float? _gpuPower;

	private float? _cpuPower;

	private float? _cpuClock;

	private float? _ram;

	private float? _gpuVolt;

	private float? _netDown;

	private float? _netUp;

	private float? _ramTotal;

	private Rectangle _lastWorkArea;

	private bool _showFps = true;

	private bool _showFrameTime = true;

	private bool _showLow1 = true;

	private bool _showGpu = true;

	private bool _showCpu;

	private bool _showSpark = true;

	private bool _showGpuClock;

	private bool _showGpuLoad;

	private bool _showGpuFan;

	private bool _showVram;

	private bool _showCpuLoad;

	private bool _showGpuMemClock;

	private bool _showGpuHotspot;

	private bool _showGpuFanRpm;

	private bool _showVramTemp;

	private bool _showGpuPower;

	private bool _showCpuPower;

	private bool _showCpuClock;

	private bool _showRam;

	private bool _showGpuVolt;

	private bool _showNetDown;

	private bool _showNetUp;

	private bool _graphLine;

	private int _layoutStyle;

	private float _uiScale = 1f;

	private bool _uiScaleForced;

	private long _uiScaleAt;

	private const long UiScaleCacheMs = 2000L;

	private IHudSink? _rtssSink;

	private const int GWL_EXSTYLE = -20;

	private const int WS_EX_TRANSPARENT = 32;

	private const int WM_NCLBUTTONDOWN = 161;

	private const int HTCAPTION = 2;

	private const int WM_ENTERSIZEMOVE = 561;

	private const int WM_EXITSIZEMOVE = 562;

	private const int WM_MOVE = 3;

	private bool _inSizeMove;

	private bool _customMode;

	private bool _interactive;

	private int _customX = -1;

	private int _customY = -1;

	private bool _customSet;

	private float _hudScale = 1f;

	private int _baseW;

	private int _baseH;

	private const int ResizeHandleR = 9;

	internal const int EditCountdownMax = 5;

	private bool _resizing;

	private bool _moveHover;

	private int _dragCorner = -1;

	private int _corner = 1;

	private int _size = 1;

	private const float TopLineGap = 4f;

	private const string ClockSample = "00:00:00";

	private const string SessionSample = "0:00:00";

	internal const int SparkSlots = 24;

	internal const float SparkGap = 2f;

	internal const float SparkMinBarW = 3f;

	internal const float SparkMinInnerW = 118f;

	private const float StatRowGap = 2f;

	private const int SparkH = 34;

	private static readonly float[] SparkBrackets = new float[12]
	{
		30f, 60f, 90f, 120f, 144f, 165f, 180f, 240f, 300f, 360f,
		480f, 600f
	};

	private float _sparkCeil;

	private int _sparkAnchorHz = -1;

	private int _refreshHz;

	private long _refreshHzAt;

	private const long RefreshCacheMs = 5000L;

	private int? _previewRefreshHz;

	private float? _previewVramTotalGb;

	private long _drawnClockKey = long.MinValue;

	internal static readonly float[] NetBrackets = new float[6] { 20f, 50f, 100f, 200f, 500f, 1000f };

	private float _netCeilDown;

	private float _netCeilUp;

	internal const float AlarmGpuTempC = 85f;

	internal const float AlarmGpuHotspotC = 100f;

	internal const float AlarmVramTempC = 95f;

	internal const float AlarmCpuTempC = 90f;

	internal const int ShadowBelowPct = 35;

	private static readonly Color ShadowColor = Color.FromArgb(150, 0, 0, 0);

	private const float ShadowEm = 0.085f;

	private const float ShadowMinPx = 1f;

	private const float ShadowMaxPx = 3f;

	private const float CapRatio = 0.7f;

	private const float IconDrop = 0.16f;

	private const float CountdownR = 13f;

	private float EffScale => _hudScale * _uiScale;

	internal float RtssScale => EffScale;

	internal int RtssFgAlpha => _fgAlpha;

	internal bool RtssShadowOn => TextShadowOn;

	internal bool InSizeMove => _inSizeMove;

	internal bool Resizing => _resizing;

	public int EditCountdown { get; set; }

	public bool EditActive { get; set; }

	private bool Editable => EditActive;

	internal long? TestPulseMs { get; set; }

	protected override CreateParams CreateParams
	{
		get
		{
			CreateParams createParams = base.CreateParams;
			createParams.ExStyle |= 134742184;
			return createParams;
		}
	}

	protected override bool ShowWithoutActivation => true;

	private bool TopLineOn
	{
		get
		{
			if (!_showClock)
			{
				return _showSession;
			}
			return true;
		}
	}

	private int HudW => _size switch
	{
		0 => 300, 
		1 => 344, 
		_ => 398, 
	};

	private int PadH => _size switch
	{
		0 => 11, 
		1 => 13, 
		_ => 15, 
	};

	private int PadV => _size switch
	{
		0 => 8, 
		1 => 9, 
		_ => 11, 
	};

	private float FpsFontPt => _size switch
	{
		0 => 25.5f, 
		1 => 31.5f, 
		_ => 39f, 
	};

	private float LabFontPt => _size switch
	{
		0 => 6.375f, 
		1 => 7.125f, 
		_ => 8.25f, 
	};

	private float ValFontPt => _size switch
	{
		0 => 7.125f, 
		1 => 8.25f, 
		_ => 9.375f, 
	};

	private int FpsBlockH => _size switch
	{
		0 => 34, 
		1 => 42, 
		_ => 52, 
	};

	private bool HeaderHasContent
	{
		get
		{
			if (!_showFps && !_showFrameTime && !_showLow1)
			{
				if (_showSpark)
				{
					string text = _live?.Note;
					if (text != null)
					{
						return text.Length > 0;
					}
					return false;
				}
				return false;
			}
			return true;
		}
	}

	private int StatRows => (_showFrameTime ? 1 : 0) + (_showLow1 ? 1 : 0);

	private int RowH => _size switch
	{
		0 => 20, 
		1 => 23, 
		_ => 27, 
	};

	private int StatRowW => _size switch
	{
		0 => 78, 
		1 => 92, 
		_ => 108, 
	};

	private int ColGap => _size switch
	{
		0 => 10, 
		1 => 12, 
		_ => 14, 
	};

	private int BlkMinW => _size switch
	{
		0 => 110, 
		1 => 126, 
		_ => 144, 
	};

	private float CardValPt => _size switch
	{
		0 => 9.375f, 
		1 => 10.875f, 
		_ => 12.75f, 
	};

	private float CardLabPt => _size switch
	{
		0 => 7.125f, 
		1 => 7.875f, 
		_ => 9.375f, 
	};

	private float CardSubPt => _size switch
	{
		0 => 6.75f, 
		1 => 7.5f, 
		_ => 9f, 
	};

	private float RtssNamePt => _size switch
	{
		0 => 8.25f, 
		1 => 9f, 
		_ => 10.5f, 
	};

	private float RtssValPt => _size switch
	{
		0 => 9.375f, 
		1 => 10.875f, 
		_ => 12.75f, 
	};

	private float RtssUnitPt => _size switch
	{
		0 => 6.75f, 
		1 => 7.5f, 
		_ => 9f, 
	};

	private int RtssGap => _size switch
	{
		0 => 5, 
		1 => 6, 
		_ => 8, 
	};

	private HudPlacement Placement => new HudPlacement(_customMode, _customSet, _customX, _customY);

	internal bool ClockStale
	{
		get
		{
			if (TopLineOn)
			{
				return ClockKey() != _drawnClockKey;
			}
			return false;
		}
	}

	private int GroupGap
	{
		get
		{
			if (!_showNames)
			{
				return 9;
			}
			return 5;
		}
	}

	private bool TextShadowOn
	{
		get
		{
			if (_textShadow)
			{
				return _bgPct < 35;
			}
			return false;
		}
	}

	internal static Color ShadowInk => ShadowColor;

	private static StringFormatFlags NoteFormatFlags
	{
		get
		{
			if (!UiLang.IsEn)
			{
				return StringFormatFlags.DirectionRightToLeft | StringFormatFlags.NoWrap;
			}
			return StringFormatFlags.NoWrap;
		}
	}

	public event Action<int, int>? PositionDragged;

	public event Action? LiveMoved;

	public event Action<float>? ScaleDragged;

	public event Action? Touched;

	private static Bitmap NewCanvas(int w, int h, PixelFormat fmt)
	{
		Bitmap bitmap = new Bitmap(Math.Max(1, w), Math.Max(1, h), fmt);
		bitmap.SetResolution(RenderDpi, RenderDpi);
		return bitmap;
	}

	internal static void LogCanvasDpiOnce()
	{
		if (_dpiLogged)
		{
			return;
		}
		_dpiLogged = true;
		try
		{
			using Bitmap bitmap = new Bitmap(1, 1);
			float verticalResolution = bitmap.VerticalResolution;
			float num = ((RenderDpi > 0f) ? (verticalResolution / RenderDpi) : 0f);
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(68, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GJm());
			defaultInterpolatedStringHandler.AppendFormatted(RenderDpi, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GJN());
			defaultInterpolatedStringHandler.AppendFormatted(verticalResolution, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
			string text = defaultInterpolatedStringHandler.ToStringAndClear();
			string text2;
			if (!(num > 1.01f))
			{
				text2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GJn();
			}
			else
			{
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(113, 1);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GJO());
				defaultInterpolatedStringHandler.AppendFormatted(num, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.akE());
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GJo());
				text2 = defaultInterpolatedStringHandler.ToStringAndClear();
			}
			LogService.Info(text + text2);
		}
		catch
		{
		}
	}

	[DllImport("user32.dll")]
	private static extern bool ShowWindow(nint hWnd, int nCmdShow);

	[DllImport("user32.dll")]
	private static extern nint GetForegroundWindow();

	[DllImport("user32.dll")]
	private static extern bool SetWindowPos(nint hWnd, nint hWndInsertAfter, int x, int y, int cx, int cy, uint flags);

	[DllImport("user32.dll")]
	private static extern nint GetWindow(nint hWnd, uint uCmd);

	[DllImport("user32.dll")]
	private static extern bool IsWindowVisible(nint hWnd);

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

	[DllImport("user32.dll")]
	private static extern bool UpdateLayeredWindow(nint hwnd, nint hdcDst, ref POINT pptDst, ref SIZE psize, nint hdcSrc, ref POINT pptSrc, int crKey, ref BLENDFUNCTION pblend, int dwFlags);

	private void ColorPart(Graphics g, string role, RectangleF bounds)
	{
		if (_colorParts == null || bounds.Width <= 0f || bounds.Height <= 0f)
		{
			return;
		}
		PointF[] array = new PointF[2]
		{
			new PointF(bounds.Left, bounds.Top),
			new PointF(bounds.Right, bounds.Bottom)
		};
		using Matrix matrix = g.Transform;
		matrix.TransformPoints(array);
		_colorParts.Add((role, RectangleF.FromLTRB(array[0].X, array[0].Y, array[1].X, array[1].Y)));
	}

	internal void ApplyColorPalette(HudPreset palette)
	{
		_pal = palette;
		(int w, int h) tuple = ComputeNaturalSize();
		int item = tuple.w;
		int item2 = tuple.h;
		_baseW = item;
		_baseH = item2;
		base.Size = new Size((int)Math.Round((float)item * EffScale), (int)Math.Round((float)item2 * EffScale));
	}

	internal static object RenderStaticColorPreview(AgentSettings saved, string preset, IReadOnlyDictionary<string, string>? draft, string scenario = "gaming", int? previewLayout = null)
	{
		using OverlayWindow overlayWindow = new OverlayWindow();
		overlayWindow.SetTestDpiScale(1f);
		overlayWindow._previewRefreshHz = 144;
		overlayWindow._previewVramTotalGb = 16f;
		scenario = HudColorPreview.NormalizeScenario(scenario);
		bool flag = ((scenario == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qX() || scenario == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aKJ()) ? true : false);
		overlayWindow.SetTestClock(HudColorPreview.Clock, flag ? new TimeSpan?(TimeSpan.FromMinutes(18.0) + TimeSpan.FromSeconds(42.0)) : null);
		string text = ((!(scenario == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aKI())) ? ((scenario == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aKJ()) ? FpsMonitorService.NoteFor(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bPu(), haveFps: false, 0L) : null) : FpsMonitorService.NoteFor(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bPU(), haveFps: false, 0L));
		double num = ((scenario == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BzR()) ? 60.0 : 144.0);
		FpsMonitorService.LiveSample live = new FpsMonitorService.LiveSample((text == null) ? new double?(num) : null, (text == null) ? new double?(1000.0 / num) : null, (text == null) ? new double?(num - 12.0) : null, (text != null) ? Array.Empty<float>() : new float[6]
		{
			(float)num - 8f,
			(float)num - 4f,
			(float)num,
			(float)num - 6f,
			(float)num - 3f,
			(float)num
		}, text == null, text);
		overlayWindow.UpdateData(live, 61f, 54f, 2610f, 78f, 46f, 8120f, 31f, 2518f, 184f, 84f, 5350f, 18.2f, 74f, 1420f, 68f, 32f, 0.912f, 24.6f, 1.2f);
		overlayWindow.ApplyPrefs(HudColorPreview.Settings(saved, preset, previewLayout));
		HudPreset hudPreset = HudPalette.ForEdition(preset, saved.UiTheme);
		overlayWindow.ApplyColorPalette(HudPalette.WithColors(hudPreset, HudColorPreview.Colors(saved, preset, draft)));
		return overlayWindow.RenderColorPreview(hudPreset.Id, 4f, scenario);
	}

	internal object RenderColorPreview(string preset, float rasterScale = 1f, string? scenario = null)
	{
		rasterScale = (float.IsFinite(rasterScale) ? Math.Clamp(rasterScale, 1f, 4f) : 1f);
		_colorParts = new List<(string, RectangleF)>();
		try
		{
			using Bitmap bitmap = RenderScaled(rasterScale);
			using MemoryStream memoryStream = new MemoryStream();
			bitmap.Save(memoryStream, ImageFormat.Png);
			RectangleF area = new RectangleF(0f, 0f, bitmap.Width, bitmap.Height);
			var parts = _colorParts.Select(((string Role, RectangleF Bounds) p) => (Role: p.Role, Bounds: RectangleF.Intersect(area, p.Bounds))).Where(delegate((string Role, RectangleF Bounds) p)
			{
				(string, RectangleF) tuple2 = p;
				if (tuple2.Item2.Width > 0f)
				{
					tuple2 = p;
					return tuple2.Item2.Height > 0f;
				}
				return false;
			}).Select(delegate((string Role, RectangleF Bounds) p)
			{
				string item = p.Role;
				(string, RectangleF) tuple = p;
				float x = tuple.Item2.X / rasterScale;
				tuple = p;
				float y = tuple.Item2.Y / rasterScale;
				tuple = p;
				float width = tuple.Item2.Width / rasterScale;
				tuple = p;
				return new
				{
					role = item,
					x = x,
					y = y,
					width = width,
					height = tuple.Item2.Height / rasterScale
				};
			})
				.ToArray();
			return new
			{
				preset = preset,
				scenario = scenario,
				layout = _layoutStyle,
				image = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bDq() + Convert.ToBase64String(memoryStream.ToArray()),
				width = base.Width,
				height = base.Height,
				parts = parts
			};
		}
		finally
		{
			_colorParts = null;
		}
	}

	internal Bitmap RenderRtss(IHudSink sink)
	{
		_rtssSink = sink;
		try
		{
			return RenderScaled();
		}
		finally
		{
			_rtssSink = null;
		}
	}

	public void SetTestDpiScale(float s)
	{
		_uiScale = Math.Max(0.5f, s);
		_uiScaleForced = true;
	}

	[DllImport("user32.dll")]
	private static extern uint GetDpiForWindow(nint hWnd);

	private bool SyncUiScale()
	{
		if (_uiScaleForced)
		{
			return false;
		}
		long tickCount = Environment.TickCount64;
		if (_uiScaleAt > 0 && tickCount - _uiScaleAt < 2000)
		{
			return false;
		}
		_uiScaleAt = tickCount;
		float num = 1f;
		try
		{
			if (base.IsHandleCreated && !base.IsDisposed)
			{
				uint dpiForWindow = GetDpiForWindow(base.Handle);
				if (dpiForWindow != 0)
				{
					num = Math.Clamp((float)dpiForWindow / 96f, 1f, 3f);
				}
			}
		}
		catch
		{
			num = 1f;
		}
		if (Math.Abs(num - _uiScale) < 0.001f)
		{
			return false;
		}
		_uiScale = num;
		return true;
	}

	[DllImport("user32.dll")]
	private static extern int GetWindowLong(nint hWnd, int nIndex);

	[DllImport("user32.dll")]
	private static extern int SetWindowLong(nint hWnd, int nIndex, int dwNewLong);

	[DllImport("user32.dll")]
	private static extern bool ReleaseCapture();

	[DllImport("user32.dll")]
	private static extern nint SendMessage(nint hWnd, int msg, int wParam, int lParam);

	private int ActiveCorner()
	{
		return ActiveCornerFor(_dragCorner, WorkAreaOrPrimary(), base.Bounds);
	}

	internal static int ActiveCornerFor(int latched, Rectangle wa, Rectangle hud)
	{
		if (latched < 0)
		{
			return HandleCornerFor(wa, hud);
		}
		return latched;
	}

	private int HandleCorner()
	{
		return HandleCornerFor(WorkAreaOrPrimary(), base.Bounds);
	}

	private Rectangle WorkAreaOrPrimary()
	{
		if (_lastWorkArea.Width <= 0)
		{
			return Screen.PrimaryScreen?.WorkingArea ?? new Rectangle(0, 0, 1920, 1080);
		}
		return _lastWorkArea;
	}

	internal static int HandleCornerFor(Rectangle wa, Rectangle hud)
	{
		bool flag = hud.Left + hud.Width / 2 < wa.Left + wa.Width / 2;
		if (hud.Top + hud.Height / 2 >= wa.Top + wa.Height / 2)
		{
			return flag ? 1 : 0;
		}
		if (!flag)
		{
			return 2;
		}
		return 3;
	}

	internal static PointF ResizeAnchor(int corner, float w, float h)
	{
		return new PointF((corner == 1 || corner == 3) ? 0f : w, ((uint)(corner - 2) <= 1u) ? 0f : h);
	}

	internal static float ResizeScaleFor(float dx, float dy, int baseW, int baseH, float uiScale)
	{
		float num = (float)Math.Sqrt((double)baseW * (double)baseW + (double)baseH * (double)baseH);
		if (num < 1f || uiScale < 0.01f)
		{
			return -1f;
		}
		return Math.Clamp((float)Math.Sqrt(dx * dx + dy * dy) / num / uiScale, 0.6f, 2f);
	}

	internal static Rectangle ResizeBounds(int corner, int anchorX, int anchorY, int nw, int nh)
	{
		return new Rectangle((corner == 1 || corner == 3) ? anchorX : (anchorX - nw), ((uint)(corner - 2) <= 1u) ? anchorY : (anchorY - nh), nw, nh);
	}

	private static PointF HandleCenter(int corner, float w, float h, float r)
	{
		return corner switch
		{
			0 => new PointF(r + 1f, r + 1f), 
			1 => new PointF(w - r - 1f, r + 1f), 
			2 => new PointF(r + 1f, h - r - 1f), 
			_ => new PointF(w - r - 1f, h - r - 1f), 
		};
	}

	private bool OverResizeHandle(int mx, int my)
	{
		if (!Editable || _baseW <= 0 || _baseH <= 0)
		{
			return false;
		}
		float effScale = EffScale;
		PointF pointF = HandleCenter(ActiveCorner(), (float)_baseW * effScale, (float)_baseH * effScale, 9f * effScale);
		float num = (float)mx - pointF.X;
		float num2 = (float)my - pointF.Y;
		float num3 = 13f * effScale;
		return num * num + num2 * num2 <= num3 * num3;
	}

	internal void SetTestInteractive(bool on)
	{
		_interactive = on;
	}

	internal void SetTestInSizeMove(bool on)
	{
		_inSizeMove = on;
	}

	internal void SetTestResizing(bool on)
	{
		_resizing = on;
	}

	internal void SetTestHover(bool on)
	{
		_moveHover = on;
	}

	public void SetInteractive(bool on)
	{
		if (base.IsHandleCreated && _interactive != on)
		{
			_interactive = on;
			int windowLong = GetWindowLong(base.Handle, -20);
			windowLong = (on ? (windowLong & -33) : (windowLong | 0x20));
			SetWindowLong(base.Handle, -20, windowLong);
			Present();
		}
	}

	protected override void OnMouseDown(MouseEventArgs e)
	{
		base.OnMouseDown(e);
		if (_interactive && e.Button == MouseButtons.Left)
		{
			try
			{
				this.Touched?.Invoke();
			}
			catch
			{
			}
			if (OverResizeHandle(e.X, e.Y))
			{
				_dragCorner = HandleCorner();
				_resizing = true;
				base.Capture = true;
			}
			else
			{
				ReleaseCapture();
				SendMessage(base.Handle, 161, 2, 0);
			}
		}
	}

	protected override void OnMouseMove(MouseEventArgs e)
	{
		base.OnMouseMove(e);
		if (!_interactive)
		{
			return;
		}
		try
		{
			this.Touched?.Invoke();
		}
		catch
		{
		}
		if (_resizing)
		{
			int num = ActiveCorner();
			PointF a = ResizeAnchor(num, base.Width, base.Height);
			float num2 = ResizeScaleFor((float)e.X - a.X, (float)e.Y - a.Y, _baseW, _baseH, _uiScale);
			if (!(num2 < 0f) && Math.Abs(num2 - _hudScale) > 0.002f)
			{
				ResizeStep(num2, num, a);
			}
			return;
		}
		Cursor cursor;
		if (OverResizeHandle(e.X, e.Y))
		{
			int num3 = ActiveCorner();
			cursor = ((num3 == 0 || num3 == 3) ? Cursors.SizeNWSE : Cursors.SizeNESW);
		}
		else
		{
			cursor = Cursors.SizeAll;
		}
		Cursor = cursor;
		if (Editable && !_moveHover)
		{
			_moveHover = true;
			Present();
		}
	}

	internal void ResizeStep(float ns, int hc, PointF a)
	{
		int anchorX = base.Left + (int)a.X;
		int anchorY = base.Top + (int)a.Y;
		_hudScale = ns;
		int nw = (int)Math.Round((float)_baseW * EffScale);
		int nh = (int)Math.Round((float)_baseH * EffScale);
		base.Bounds = ResizeBounds(hc, anchorX, anchorY, nw, nh);
		Present();
		try
		{
			this.LiveMoved?.Invoke();
		}
		catch
		{
		}
	}

	protected override void OnMouseUp(MouseEventArgs e)
	{
		base.OnMouseUp(e);
		if (!_resizing)
		{
			return;
		}
		_resizing = false;
		_dragCorner = -1;
		base.Capture = false;
		_customX = base.Left;
		_customY = base.Top;
		_customSet = true;
		try
		{
			this.ScaleDragged?.Invoke(_hudScale);
			this.PositionDragged?.Invoke(base.Left, base.Top);
		}
		catch
		{
		}
	}

	protected override void OnMouseLeave(EventArgs e)
	{
		base.OnMouseLeave(e);
		if (!_resizing)
		{
			Cursor = Cursors.Default;
		}
		if (_moveHover)
		{
			_moveHover = false;
			Present();
		}
	}

	protected override void WndProc(ref Message m)
	{
		base.WndProc(ref m);
		if (m.Msg == 561)
		{
			_inSizeMove = true;
			return;
		}
		if (m.Msg == 3 && _inSizeMove)
		{
			try
			{
				this.LiveMoved?.Invoke();
				return;
			}
			catch
			{
				return;
			}
		}
		if (m.Msg != 562)
		{
			return;
		}
		_inSizeMove = false;
		if (!_interactive)
		{
			return;
		}
		_customX = base.Left;
		_customY = base.Top;
		_customSet = true;
		try
		{
			this.PositionDragged?.Invoke(base.Left, base.Top);
		}
		catch
		{
		}
	}

	public OverlayWindow()
	{
		base.FormBorderStyle = FormBorderStyle.None;
		base.ShowInTaskbar = false;
		base.StartPosition = FormStartPosition.Manual;
		base.TopMost = true;
		BackColor = Color.FromArgb(10, 10, 13);
		DoubleBuffered = true;
	}

	public void ShowNoActivate()
	{
		ShowWindow(base.Handle, 4);
		Present();
	}

	public void ApplyPrefs(AgentSettings s)
	{
		_corner = Math.Clamp(s.OverlayCorner, 0, 5);
		_size = Math.Clamp(s.OverlaySize, 0, 2);
		_showFrameTime = s.OverlayShowFrameTime;
		_showLow1 = s.OverlayShowLow1;
		_showGpu = s.OverlayShowGpuTemp;
		_showCpu = s.OverlayShowCpuTemp;
		_showSpark = s.OverlayShowSparkline;
		_showGpuClock = s.OverlayShowGpuClock;
		_showGpuLoad = s.OverlayShowGpuLoad;
		_showGpuFan = s.OverlayShowGpuFan;
		_showVram = s.OverlayShowVram;
		_showCpuLoad = s.OverlayShowCpuLoad;
		_showGpuMemClock = s.OverlayShowGpuMemClock;
		_showGpuHotspot = s.OverlayShowGpuHotspot;
		_showGpuFanRpm = s.OverlayShowGpuFanRpm;
		_showVramTemp = s.OverlayShowVramTemp;
		_showGpuPower = s.OverlayShowGpuPower;
		_showGpuVolt = s.OverlayShowGpuVolt;
		_showCpuPower = s.OverlayShowCpuPower;
		_showCpuClock = s.OverlayShowCpuClock;
		_showRam = s.OverlayShowRam;
		_showNetDown = s.OverlayShowNetDown;
		_showNetUp = s.OverlayShowNetUp;
		_showFps = s.OverlayShowFps;
		_graphLine = s.OverlayGraphLine;
		_layoutStyle = Math.Clamp(s.OverlayLayoutStyle, 0, 2);
		_customMode = s.OverlayCustomMode;
		_customX = s.OverlayCustomX;
		_customY = s.OverlayCustomY;
		_customSet = s.OverlayCustomSet;
		_pal = HudPalette.Resolve(s);
		_showClock = s.OverlayShowClock;
		_showSession = s.OverlayShowSession;
		_showNames = s.OverlayShowGroupNames;
		_tempAlarm = s.OverlayTempAlarm;
		_textShadow = s.OverlayTextShadow;
		_cols = s.OverlayColumns?.ConvertAll((List<string> c) => (c == null) ? new List<string>() : new List<string>(c));
		_rowOrder = ((s.OverlayRowOrder == null) ? null : new List<string>(s.OverlayRowOrder));
		_sparkCeil = 0f;
		_sparkAnchorHz = -1;
		_refreshHzAt = 0L;
		_bgPct = Math.Clamp(s.OverlayOpacity, 0, 100);
		_bgAlpha = (int)Math.Round((double)_bgPct / 100.0 * 255.0);
		_fgAlpha = (int)Math.Round((double)Math.Clamp(s.OverlayContentOpacity, 0, 100) / 100.0 * 255.0);
		(int w, int h) tuple = ComputeNaturalSize();
		int item = tuple.w;
		int item2 = tuple.h;
		_baseW = item;
		_baseH = item2;
		_hudScale = (_customMode ? ((float)Math.Clamp(s.OverlayHudScale, 0.6, 2.0)) : 1f);
		_uiScaleAt = 0L;
		SyncUiScale();
		base.Size = new Size((int)Math.Round((float)item * EffScale), (int)Math.Round((float)item2 * EffScale));
		PositionAtCorner();
		Present();
	}

	private (int w, int h) ComputeNaturalSize()
	{
		var (num, num2) = ComputeBodyNaturalSize();
		if ((object)_pal.Edition != null)
		{
			if (_layoutStyle != 2)
			{
				return (w: num, h: num2 + 25);
			}
			return (w: num + 33, h: num2);
		}
		return (w: num, h: num2);
	}

	private (int w, int h) ComputeBodyNaturalSize()
	{
		using Bitmap image = NewCanvas(1, 1, PixelFormat.Format32bppPArgb);
		using Graphics graphics = Graphics.FromImage(image);
		graphics.TextRenderingHint = OverlayTextRendering.Hint;
		if (_layoutStyle == 2)
		{
			using (Ink ink = new Ink(graphics, shadow: false))
			{
				return WalkStrip(ink, draw: false);
			}
		}
		if (_layoutStyle == 1)
		{
			RtssLayout rtssLayout = ComputeRtss(graphics);
			return (w: rtssLayout.Width, h: rtssLayout.Height);
		}
		float num = (float)PadV + TopLineH(graphics) + HeaderH(graphics);
		if (_showSpark)
		{
			num += 42f;
		}
		int num2 = 0;
		foreach (List<GroupInfo> item in BuildColumns())
		{
			num2 = Math.Max(num2, ColHeight(item));
		}
		if (num2 > 0)
		{
			num += (float)(9 + num2);
		}
		num += (float)PadV;
		return (w: MeasureCards(graphics).total, h: (int)Math.Ceiling(num));
	}

	private float TopLineH(Graphics g)
	{
		if (!TopLineOn)
		{
			return 0f;
		}
		using Font font = GcFonts.Latin(ValFontPt, GcWeight.DemiBold);
		return (float)Math.Ceiling(font.GetHeight(g)) + 4f;
	}

	private float TopLineMinW(Graphics g, StringFormat sf)
	{
		if (!TopLineOn)
		{
			return 0f;
		}
		using Font font = GcFonts.Latin(ValFontPt, GcWeight.DemiBold);
		float num = 2f * (float)PadH + 20f;
		if (_showClock)
		{
			num += g.MeasureString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CiP(), font, PointF.Empty, sf).Width;
		}
		if (_showSession)
		{
			num += font.SizeInPoints * g.DpiY / 72f + 3f + g.MeasureString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GJP(), font, PointF.Empty, sf).Width;
		}
		return num;
	}

	private void GrowToFitContent()
	{
		if (_baseW > 0 && _baseH > 0 && !_inSizeMove && !_resizing)
		{
			bool num = SyncUiScale();
			var (num2, num3) = ComputeNaturalSize();
			if (num || num2 > _baseW || num3 > _baseH)
			{
				_baseW = Math.Max(_baseW, num2);
				_baseH = Math.Max(_baseH, num3);
				base.Size = new Size((int)Math.Round((float)_baseW * EffScale), (int)Math.Round((float)_baseH * EffScale));
				PositionAtCorner();
			}
		}
	}

	internal static float SparkBarW(float innerW)
	{
		return (innerW - 46f) / 24f;
	}

	internal static float CardMinWidthFor(int blkMinW, int padH, bool showSpark)
	{
		return Math.Max((float)blkMinW + 2f * (float)padH, showSpark ? ((float)padH + 118f + (float)padH) : 0f);
	}

	private float HeaderMinInnerW(float fpsBlockW)
	{
		float num = (_showFps ? fpsBlockW : 0f);
		float num2 = ((_showFrameTime || _showLow1) ? ((float)StatRowW) : 0f);
		if (!(num > 0f) || !(num2 > 0f))
		{
			return num + num2;
		}
		return num + 12f + num2;
	}

	private float HeaderH(Graphics g)
	{
		if (!HeaderHasContent)
		{
			return 0f;
		}
		if (!_showFps)
		{
			string text = _live?.Note;
			if (text == null || text.Length <= 0)
			{
				using (Font font = GcFonts.Latin(ValFontPt, GcWeight.ExtraBold))
				{
					int lineSpacing = font.FontFamily.GetLineSpacing(font.Style);
					float asc = font.GetHeight(g) * (float)font.FontFamily.GetCellAscent(font.Style) / (float)lineSpacing;
					float desc = font.GetHeight(g) * (float)font.FontFamily.GetCellDescent(font.Style) / (float)lineSpacing;
					return HeaderHFor(bigBlock: false, StatRows, asc, desc, FpsBlockH);
				}
			}
		}
		return HeaderHFor(bigBlock: true, StatRows, 0f, 0f, FpsBlockH);
	}

	internal static float HeaderHFor(bool bigBlock, int statRows, float asc, float desc, float fpsBlockH)
	{
		if (!bigBlock)
		{
			if (statRows > 0)
			{
				return (float)statRows * (asc + desc) + (float)(statRows - 1) * 2f;
			}
			return 0f;
		}
		return fpsBlockH;
	}

	internal static float StatRowBaseline(int rowFromBottom, float headerBottom, float asc, float desc)
	{
		return headerBottom - desc - (float)rowFromBottom * (asc + desc + 2f);
	}

	private int RefreshHz()
	{
		int? previewRefreshHz = _previewRefreshHz;
		if (previewRefreshHz.HasValue)
		{
			return previewRefreshHz.GetValueOrDefault();
		}
		long tickCount = Environment.TickCount64;
		if (_refreshHzAt > 0 && tickCount - _refreshHzAt < 5000)
		{
			return _refreshHz;
		}
		_refreshHzAt = tickCount;
		try
		{
			_refreshHz = MonitorEnum.RefreshOf((Screen.FromRectangle(new Rectangle(base.Location, base.Size)) ?? Screen.PrimaryScreen)?.DeviceName);
		}
		catch
		{
			_refreshHz = 0;
		}
		return _refreshHz;
	}

	private static float SparkBracket(float want)
	{
		float[] sparkBrackets = SparkBrackets;
		foreach (float num in sparkBrackets)
		{
			if (num >= want)
			{
				return num;
			}
		}
		return SparkBrackets[^1];
	}

	private static float SparkBracketBelow(float ceil)
	{
		float result = 0f;
		float[] sparkBrackets = SparkBrackets;
		foreach (float num in sparkBrackets)
		{
			if (num >= ceil)
			{
				break;
			}
			result = num;
		}
		return result;
	}

	private float SparkCeiling(ReadOnlySpan<float> vals)
	{
		return SparkCeilingFor(vals, RefreshHz(), ref _sparkCeil, ref _sparkAnchorHz);
	}

	internal static float SparkCeilingFor(ReadOnlySpan<float> vals, int hz, ref float ceil, ref int anchorHz)
	{
		float num = 0f;
		ReadOnlySpan<float> readOnlySpan = vals;
		for (int i = 0; i < readOnlySpan.Length; i++)
		{
			float num2 = readOnlySpan[i];
			if (num2 > num)
			{
				num = num2;
			}
		}
		float num3 = SparkBracket(((hz > 0) ? ((float)hz) : num) * 1.25f);
		if (hz != anchorHz || ceil <= 0f)
		{
			anchorHz = hz;
			ceil = num3;
		}
		int num4 = 0;
		readOnlySpan = vals;
		for (int j = 0; j < readOnlySpan.Length; j++)
		{
			if (readOnlySpan[j] > ceil)
			{
				num4++;
			}
		}
		if (num4 >= Math.Max(3, vals.Length / 2))
		{
			float num5 = SparkBracket(num * 1.02f);
			if (num5 > ceil)
			{
				ceil = num5;
			}
			return ceil;
		}
		float num6 = SparkBracketBelow(ceil);
		if (num6 >= num3 && vals.Length >= 24)
		{
			bool flag = true;
			readOnlySpan = vals;
			for (int k = 0; k < readOnlySpan.Length; k++)
			{
				if (readOnlySpan[k] >= num6)
				{
					flag = false;
					break;
				}
			}
			if (flag)
			{
				ceil = num6;
			}
		}
		return ceil;
	}

	internal static Color SparkColorFor(float fps, float baseRef)
	{
		return SparkColorFor(fps, baseRef, HudPalette.Default);
	}

	internal static Color SparkColorFor(float fps, float baseRef, HudPreset p)
	{
		if (!(fps >= baseRef * 0.95f))
		{
			if (!(fps >= baseRef * 0.6f))
			{
				return p.SparkLow;
			}
			return p.SparkMid;
		}
		return p.SparkGood;
	}

	private Rectangle TargetWorkArea()
	{
		try
		{
			return PickWorkArea(_customMode, new Point(_customX, _customY), base.Size, (Point p) => Screen.FromPoint(p).WorkingArea, delegate
			{
				nint foregroundWindow = GetForegroundWindow();
				return (foregroundWindow != IntPtr.Zero && foregroundWindow != base.Handle) ? Screen.FromHandle(foregroundWindow).WorkingArea : (Screen.PrimaryScreen?.WorkingArea ?? new Rectangle(0, 0, 1280, 720));
			}, _customSet);
		}
		catch
		{
		}
		return Screen.PrimaryScreen?.WorkingArea ?? new Rectangle(0, 0, 1280, 720);
	}

	internal static Rectangle PickWorkArea(bool customMode, Point custom, Size hud, Func<Point, Rectangle> screenAt, Func<Rectangle> foregroundArea, bool customSet = false)
	{
		if (!customMode || !AgentSettings.OverlayCustomPlacedFor(customSet, custom.X, custom.Y))
		{
			return foregroundArea();
		}
		return screenAt(new Point(custom.X + Math.Max(0, hud.Width) / 2, custom.Y + Math.Max(0, hud.Height) / 2));
	}

	internal static HudPlacement PlacementAfterDrag(HudPlacement before, int x, int y, bool scaleOnly)
	{
		if (!scaleOnly)
		{
			return new HudPlacement(CustomMode: true, CustomSet: true, x, y);
		}
		return before with
		{
			CustomMode = true
		};
	}

	private void Adopt(HudPlacement p)
	{
		_customMode = p.CustomMode;
		_customSet = p.CustomSet;
		_customX = p.X;
		_customY = p.Y;
	}

	public void AdoptCustomPosition(int x, int y)
	{
		Adopt(PlacementAfterDrag(Placement, x, y, scaleOnly: false));
		_lastWorkArea = TargetWorkArea();
	}

	public void AdoptCustomMode()
	{
		Adopt(PlacementAfterDrag(Placement, _customX, _customY, scaleOnly: true));
	}

	internal static Point PlacementPointFor(HudPlacement p, int corner, Rectangle wa, Size hud)
	{
		if (p.CustomMode && AgentSettings.OverlayCustomPlacedFor(p.CustomSet, p.X, p.Y))
		{
			return new Point(Math.Clamp(p.X, wa.Left, Math.Max(wa.Left, wa.Right - hud.Width)), Math.Clamp(p.Y, wa.Top, Math.Max(wa.Top, wa.Bottom - hud.Height)));
		}
		return new Point((corner == 4 || corner == 5) ? (wa.Left + (wa.Width - hud.Width) / 2) : ((corner == 0 || corner == 2) ? (wa.Right - hud.Width - 16) : (wa.Left + 16)), (corner == 4 || (uint)corner <= 1u) ? (wa.Top + 16) : (wa.Bottom - hud.Height - 16));
	}

	private void PositionAtCorner()
	{
		base.Location = PlacementPointFor(wa: _lastWorkArea = TargetWorkArea(), p: Placement, corner: _corner, hud: base.Size);
	}

	public void AssertTopMostAndFollowGame()
	{
		if (base.IsHandleCreated && !base.IsDisposed && !_inSizeMove)
		{
			if (TargetWorkArea() != _lastWorkArea)
			{
				PositionAtCorner();
			}
			if (!IsWindowVisible(base.Handle) || GetWindow(base.Handle, 3u) != IntPtr.Zero)
			{
				SetWindowPos(base.Handle, HWND_TOPMOST, 0, 0, 0, 0, 83u);
			}
		}
	}

	public void UpdateData(FpsMonitorService.LiveSample live, float? gpuTemp, float? cpuTemp, float? gpuClock = null, float? gpuLoad = null, float? gpuFan = null, float? vram = null, float? cpuLoad = null, float? gpuMemClock = null, float? gpuPower = null, float? cpuPower = null, float? cpuClock = null, float? ram = null, float? gpuHotspot = null, float? gpuFanRpm = null, float? gpuVramTemp = null, float? ramTotalGb = null, float? gpuVolt = null, float? netDownMbps = null, float? netUpMbps = null)
	{
		_live = live;
		_gpuTemp = gpuTemp;
		_cpuTemp = cpuTemp;
		_gpuClock = gpuClock;
		_gpuLoad = gpuLoad;
		_gpuFan = gpuFan;
		_vram = vram;
		_cpuLoad = cpuLoad;
		_gpuMemClock = gpuMemClock;
		_gpuPower = gpuPower;
		_cpuPower = cpuPower;
		_cpuClock = cpuClock;
		_ram = ram;
		_gpuHotspot = gpuHotspot;
		_gpuFanRpm = gpuFanRpm;
		_gpuVramTemp = gpuVramTemp;
		_ramTotal = ramTotalGb;
		_gpuVolt = gpuVolt;
		_netDown = netDownMbps;
		_netUp = netUpMbps;
		Present();
	}

	public void SetSession(DateTime? startedUtc)
	{
		_sessionStartUtc = startedUtc;
	}

	internal void SetTestClock(DateTime now, TimeSpan? session)
	{
		_testNow = now;
		_testSession = session;
	}

	private DateTime ClockNow()
	{
		return _testNow ?? DateTime.Now;
	}

	private TimeSpan? SessionElapsed()
	{
		DateTime? testNow = _testNow;
		if (!testNow.HasValue)
		{
			testNow = _sessionStartUtc;
			if (testNow.HasValue)
			{
				DateTime valueOrDefault = testNow.GetValueOrDefault();
				return DateTime.UtcNow - valueOrDefault;
			}
			return null;
		}
		return _testSession;
	}

	private long ClockKey()
	{
		long num = 0L;
		if (_showClock)
		{
			num = ClockNow().Ticks / 10000000;
		}
		if (_showSession)
		{
			TimeSpan? timeSpan = SessionElapsed();
			if (timeSpan.HasValue)
			{
				num = num * 100003 + (long)Math.Max(0.0, timeSpan.GetValueOrDefault().TotalSeconds);
			}
		}
		return num;
	}

	internal void Present()
	{
		if (!base.IsHandleCreated || base.IsDisposed || base.Width < 1 || base.Height < 1 || _inSizeMove)
		{
			return;
		}
		GrowToFitContent();
		if (base.Width < 1 || base.Height < 1)
		{
			return;
		}
		Bitmap bitmap = RenderScaled();
		nint dC = GetDC(IntPtr.Zero);
		nint num = CreateCompatibleDC(dC);
		nint num2 = CreatePremultipliedDib(bitmap, num);
		if (num2 == IntPtr.Zero)
		{
			DeleteDC(num);
			ReleaseDC(IntPtr.Zero, dC);
			bitmap.Dispose();
			return;
		}
		nint hObject = SelectObject(num, num2);
		try
		{
			SIZE psize = new SIZE(base.Width, base.Height);
			POINT pptSrc = new POINT(0, 0);
			POINT pptDst = new POINT(base.Left, base.Top);
			BLENDFUNCTION bLENDFUNCTION = default(BLENDFUNCTION);
			bLENDFUNCTION.BlendOp = 0;
			bLENDFUNCTION.BlendFlags = 0;
			bLENDFUNCTION.SourceConstantAlpha = byte.MaxValue;
			bLENDFUNCTION.AlphaFormat = 1;
			BLENDFUNCTION pblend = bLENDFUNCTION;
			UpdateLayeredWindow(base.Handle, dC, ref pptDst, ref psize, num, ref pptSrc, 0, ref pblend, 2);
		}
		finally
		{
			SelectObject(num, hObject);
			DeleteObject(num2);
			DeleteDC(num);
			ReleaseDC(IntPtr.Zero, dC);
			bitmap.Dispose();
		}
	}

	public Bitmap RenderForTest()
	{
		return RenderScaled();
	}

	private Bitmap RenderScaled(float rasterScale = 1f)
	{
		int num = (int)Math.Ceiling((float)base.Width * rasterScale);
		int num2 = (int)Math.Ceiling((float)base.Height * rasterScale);
		float num3 = EffScale * rasterScale;
		Bitmap bitmap = NewCanvas(num, num2, PixelFormat.Format32bppPArgb);
		bool flag = Math.Abs(num3 - 1f) > 0.001f;
		long drawnClockKey = (TopLineOn ? ClockKey() : 0);
		using (Graphics graphics = Graphics.FromImage(bitmap))
		{
			PrepareHudGraphics(graphics);
			graphics.Clear(Color.Transparent);
			if (flag)
			{
				graphics.ScaleTransform(num3, num3);
			}
			PaintBackground(graphics);
			if (_fgAlpha >= 255)
			{
				PaintContent(graphics);
			}
			else if (_fgAlpha > 0)
			{
				using Bitmap image = NewCanvas(num, num2, PixelFormat.Format32bppPArgb);
				using (Graphics graphics2 = Graphics.FromImage(image))
				{
					PrepareHudGraphics(graphics2);
					graphics2.Clear(Color.Transparent);
					if (flag)
					{
						graphics2.ScaleTransform(num3, num3);
					}
					PaintContent(graphics2);
				}
				GraphicsState gstate = graphics.Save();
				graphics.ResetTransform();
				graphics.InterpolationMode = InterpolationMode.NearestNeighbor;
				graphics.PixelOffsetMode = PixelOffsetMode.Half;
				using ImageAttributes imageAttributes = new ImageAttributes();
				imageAttributes.SetColorMatrix(new ColorMatrix
				{
					Matrix33 = (float)_fgAlpha / 255f
				});
				graphics.DrawImage(image, new Rectangle(0, 0, num, num2), 0, 0, num, num2, GraphicsUnit.Pixel, imageAttributes);
				graphics.Restore(gstate);
			}
			DrawResizeHandle(graphics, _baseW, _baseH);
		}
		_drawnClockKey = drawnClockKey;
		return bitmap;
	}

	private static void PrepareHudGraphics(Graphics g)
	{
		OverlayTextRendering.Configure(g);
	}

	public Bitmap RenderPreview(bool showMoveHover = false)
	{
		_moveHover = showMoveHover && _customMode;
		using Bitmap bitmap = RenderScaled();
		Bitmap bitmap2 = NewCanvas(bitmap.Width + 52, bitmap.Height + 52, PixelFormat.Format32bppPArgb);
		using (Graphics graphics = Graphics.FromImage(bitmap2))
		{
			graphics.Clear(Color.FromArgb(255, 22, 22, 26));
			graphics.DrawImage(bitmap, 26, 26);
		}
		return bitmap2;
	}

	private static string StripSlot(MetricItem it)
	{
		CultureInfo invariantCulture = CultureInfo.InvariantCulture;
		return string.Concat(((it.FmtBig != null) ? 99.9f.ToString(it.Fmt, invariantCulture) : (it.MeasureAs ?? ((it.Max > 0f) ? it.Max : 99f).ToString(it.Fmt, invariantCulture))).Select((char ch) => char.IsDigit(ch) ? '8' : ch));
	}

	private static MetricItem MI(string label, string unit, float max, string fmt, Func<float?> get, string? measureAs = null, float? alarm = null, string? fmtBig = null)
	{
		return new MetricItem
		{
			Label = label,
			Unit = unit,
			Max = max,
			Fmt = fmt,
			Get = get,
			MeasureAs = measureAs,
			Alarm = alarm,
			FmtBig = fmtBig
		};
	}

	internal static float NetCeiling(float mbps, ref float cur)
	{
		float num = NetBrackets[^1];
		float[] netBrackets = NetBrackets;
		foreach (float num2 in netBrackets)
		{
			if (num2 >= mbps)
			{
				num = num2;
				break;
			}
		}
		if (cur <= 0f || num > cur)
		{
			cur = num;
		}
		else if (num < cur && mbps <= num * 0.97f)
		{
			cur = num;
		}
		return cur;
	}

	private List<GroupInfo> BuildGroups()
	{
		List<MetricItem> list = new List<MetricItem>();
		if (_showGpu)
		{
			list.Add(MI(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GJp(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bgW(), 100f, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs(), () => _gpuTemp, null, 85f));
		}
		if (_showGpuLoad)
		{
			list.Add(MI(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.duo(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BUR(), 100f, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs(), () => _gpuLoad));
		}
		if (_showGpuClock)
		{
			list.Add(MI(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cMh(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aeb(), 3000f, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs(), () => _gpuClock));
		}
		if (_showGpuPower)
		{
			list.Add(MI(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dum(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZC(), 450f, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs(), () => _gpuPower));
		}
		if (_showGpuVolt)
		{
			list.Add(MI(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GJQ(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.duP(), 1.2f, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BpL(), () => _gpuVolt));
		}
		if (_showGpuHotspot)
		{
			list.Add(MI(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GJq(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bgW(), 120f, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs(), () => _gpuHotspot, null, 100f));
		}
		if (_showGpuFan)
		{
			list.Add(MI(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dVH(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BUR(), 100f, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs(), () => _gpuFan));
		}
		if (_showGpuFanRpm)
		{
			list.Add(MI(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GJR(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EXV(), 3000f, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs(), () => _gpuFanRpm));
		}
		if (_showGpuMemClock)
		{
			list.Add(MI(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GJr(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aeb(), 12000f, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs(), () => _gpuMemClock));
		}
		if (_showVramTemp)
		{
			list.Add(MI(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GJS(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bgW(), 110f, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs(), () => _gpuVramTemp, null, 95f));
		}
		if (_showVram)
		{
			list.Add(MI(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bDF(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dqT(), _previewVramTotalGb ?? GpuInfo.PrimaryVramGb.GetValueOrDefault(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uo(), () => _vram / 1024f));
		}
		List<MetricItem> list2 = new List<MetricItem>();
		if (_showCpu)
		{
			list2.Add(MI(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GJp(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bgW(), 100f, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs(), () => _cpuTemp, null, 90f));
		}
		if (_showCpuLoad)
		{
			list2.Add(MI(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.duo(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BUR(), 100f, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs(), () => _cpuLoad));
		}
		if (_showCpuPower)
		{
			list2.Add(MI(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dum(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZC(), 250f, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs(), () => _cpuPower));
		}
		if (_showCpuClock)
		{
			list2.Add(MI(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GJs(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EXR(), 6f, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.akE(), () => _cpuClock / 1000f));
		}
		List<MetricItem> list3 = new List<MetricItem>();
		if (_showRam)
		{
			list3.Add(MI(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GJT(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dqT(), _ramTotal.GetValueOrDefault(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uo(), () => _ram));
		}
		List<MetricItem> list4 = new List<MetricItem>();
		if (_showNetDown)
		{
			list4.Add(MI(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GJt(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GJU(), NetCeiling(_netDown.GetValueOrDefault(), ref _netCeilDown), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uo(), () => _netDown, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GJu(), null, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs()));
		}
		if (_showNetUp)
		{
			list4.Add(MI(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GJV(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GJU(), NetCeiling(_netUp.GetValueOrDefault(), ref _netCeilUp), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uo(), () => _netUp, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GJu(), null, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs()));
		}
		List<GroupInfo> list5 = new List<GroupInfo>();
		if (list.Count > 0)
		{
			list5.Add(new GroupInfo
			{
				Name = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bDe(),
				Color = _pal.Gpu,
				Items = list
			});
		}
		if (list2.Count > 0)
		{
			list5.Add(new GroupInfo
			{
				Name = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bDf(),
				Color = _pal.Cpu,
				Items = list2
			});
		}
		if (list3.Count > 0)
		{
			list5.Add(new GroupInfo
			{
				Name = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CII(),
				Color = _pal.Mem,
				Items = list3
			});
		}
		if (list4.Count > 0)
		{
			list5.Add(new GroupInfo
			{
				Name = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CIi(),
				Color = _pal.Net,
				Items = list4
			});
		}
		return list5;
	}

	private static List<(string Id, int Items)> ActiveOf(List<GroupInfo> groups)
	{
		return groups.ConvertAll((GroupInfo g) => (Name: g.Name, Count: g.Items.Count));
	}

	internal List<(string Id, int Items)> GroupsForTest()
	{
		return ActiveOf(BuildGroups());
	}

	private List<List<GroupInfo>> BuildColumns()
	{
		List<GroupInfo> groups = BuildGroups();
		List<List<GroupInfo>> list = new List<List<GroupInfo>>();
		foreach (List<string> item in HudArrange.Columns(ActiveOf(groups), _cols))
		{
			if (item.Count == 0)
			{
				continue;
			}
			list.Add(item.ConvertAll((string id) => groups.Find((GroupInfo g) => g.Name == id)));
		}
		return list;
	}

	private List<GroupInfo> OrderedGroups()
	{
		List<GroupInfo> groups = BuildGroups();
		return HudArrange.RowOrder(ActiveOf(groups), _rowOrder).ConvertAll((string id) => groups.Find((GroupInfo g) => g.Name == id));
	}

	private int GroupBlockH(GroupInfo g)
	{
		if (!_showNames)
		{
			return RowH * g.Items.Count + 5 * (g.Items.Count - 1);
		}
		return RowH * (1 + g.Items.Count) + 5 * g.Items.Count;
	}

	private int ColHeight(List<GroupInfo> col)
	{
		if (col.Count == 0)
		{
			return 0;
		}
		int num = GroupGap * (col.Count - 1);
		foreach (GroupInfo item in col)
		{
			num += GroupBlockH(item);
		}
		return num;
	}

	private (List<List<GroupInfo>> cols, float[] widths, int total) MeasureCards(Graphics g)
	{
		List<List<GroupInfo>> list = BuildColumns();
		StringFormat sf = new StringFormat(StringFormat.GenericTypographic)
		{
			FormatFlags = (StringFormatFlags.NoWrap | StringFormatFlags.NoClip)
		};
		Font nameF;
		Font labelF;
		Font valF;
		Font unitF;
		Font unitSlashF;
		try
		{
			nameF = GcFonts.Latin(CardSubPt, GcWeight.Bold);
			try
			{
				labelF = GcFonts.Latin(CardLabPt, GcWeight.Medium);
				try
				{
					valF = GcFonts.Latin(CardValPt, GcWeight.DemiBold);
					try
					{
						unitF = GcFonts.Latin(CardSubPt, GcWeight.DemiBold);
						try
						{
							unitSlashF = GcFonts.Latin(CardSubPt * 0.78f, GcWeight.DemiBold);
							try
							{
								float[] array = new float[list.Count];
								float num = PadH;
								for (int i = 0; i < list.Count; i++)
								{
									array[i] = ColW(list[i]);
									if (i > 0)
									{
										num += 16f;
									}
									num += array[i];
								}
								num += (float)PadH;
								int val = (int)Math.Ceiling(num);
								if (list.Count <= 2)
								{
									val = Math.Min(val, HudW);
								}
								using Font font2 = GcFonts.Latin(FpsFontPt, GcWeight.ExtraBold);
								using Font font3 = GcFonts.Latin(LabFontPt, GcWeight.Bold);
								double? num2 = _live?.Fps;
								string text = ((!num2.HasValue) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BGr() : ((int)Math.Round(num2.GetValueOrDefault())).ToString());
								string text2 = text;
								if (text2.Length < 3)
								{
									text2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GJv();
								}
								int val2 = (int)Math.Ceiling((float)PadH + HeaderMinInnerW(MW(text2, font2) + 5f + MW(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GJW(), font3)) + (float)PadH);
								int val3 = (int)Math.Ceiling(CardMinWidthFor(BlkMinW, PadH, _showSpark));
								int val4 = (int)Math.Ceiling(TopLineMinW(g, sf));
								return (cols: list, widths: array, total: Math.Max(Math.Max(Math.Max(val, val2), val3), val4));
							}
							finally
							{
								if (unitSlashF != null)
								{
									((IDisposable)unitSlashF).Dispose();
								}
							}
						}
						finally
						{
							if (unitF != null)
							{
								((IDisposable)unitF).Dispose();
							}
						}
					}
					finally
					{
						if (valF != null)
						{
							((IDisposable)valF).Dispose();
						}
					}
				}
				finally
				{
					if (labelF != null)
					{
						((IDisposable)labelF).Dispose();
					}
				}
			}
			finally
			{
				if (nameF != null)
				{
					((IDisposable)nameF).Dispose();
				}
			}
		}
		finally
		{
			if (sf != null)
			{
				((IDisposable)sf).Dispose();
			}
		}
		float ColW(List<GroupInfo> col)
		{
			if (col.Count == 0)
			{
				return 0f;
			}
			float num4 = BlkMinW;
			foreach (GroupInfo item in col)
			{
				if (_showNames)
				{
					num4 = Math.Max(num4, MW(item.Name, nameF));
				}
				foreach (MetricItem item2 in item.Items)
				{
					float? num5 = item2.Get();
					string t2 = item2.MeasureAs ?? (num5.HasValue ? num5.GetValueOrDefault().ToString(item2.Fmt, CultureInfo.InvariantCulture) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BGr());
					num4 = Math.Max(num4, MW(item2.Label, labelF) + 8f + MW(t2, valF) + 2f + UW(item2.Unit, unitF));
				}
			}
			return num4;
		}
		float MW(string t, Font font)
		{
			if (t.Length != 0)
			{
				return g.MeasureString(t, font, PointF.Empty, sf).Width;
			}
			return 0f;
		}
		float UW(string t, Font font)
		{
			float num3 = 0f;
			for (int j = 0; j < t.Length; j++)
			{
				char c = t[j];
				num3 += MW(c.ToString(), (c == '/') ? unitSlashF : font);
			}
			return num3;
		}
	}

	private List<RtssRow> BuildRtssRows()
	{
		List<RtssRow> rows = new List<RtssRow>();
		foreach (GroupInfo item in OrderedGroups())
		{
			if (item.Name == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bDe())
			{
				Add(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bDe(), item.Color, item.Items.Where((MetricItem it) => !it.Label.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bDF())));
				Add(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bDF(), item.Color, item.Items.Where((MetricItem it) => it.Label.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bDF())));
			}
			else
			{
				Add(item.Name, item.Color, item.Items);
			}
		}
		return rows;
		void Add(string name, Color c, IEnumerable<MetricItem> items)
		{
			List<(string, string, string, bool)> list = new List<(string, string, string, bool)>();
			foreach (MetricItem item2 in items)
			{
				float? value = item2.Get();
				string text = (value.HasValue ? value.GetValueOrDefault().ToString(item2.Fmt, CultureInfo.InvariantCulture) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BGr());
				list.Add((text, item2.Unit, item2.MeasureAs ?? text, HudArrange.IsHot(value, item2.Alarm, _tempAlarm)));
			}
			if (list.Count > 0)
			{
				rows.Add(new RtssRow
				{
					Name = name,
					Color = c,
					Cols = list
				});
			}
		}
	}

	private RtssLayout ComputeRtss(Graphics g)
	{
		List<RtssRow> list = BuildRtssRows();
		StringFormat sf = new StringFormat(StringFormat.GenericTypographic)
		{
			FormatFlags = (StringFormatFlags.NoWrap | StringFormatFlags.NoClip)
		};
		Font unitSlashF;
		try
		{
			using Font font5 = GcFonts.Latin(RtssNamePt, GcWeight.Bold);
			using Font font3 = GcFonts.Latin(RtssValPt, GcWeight.DemiBold);
			using Font font4 = GcFonts.Latin(RtssUnitPt, GcWeight.DemiBold);
			unitSlashF = GcFonts.Latin(RtssUnitPt * 0.78f, GcWeight.DemiBold);
			try
			{
				using Font font7 = GcFonts.Latin(LabFontPt, GcWeight.Bold);
				using Font font6 = GcFonts.Latin(FpsFontPt, GcWeight.Bold);
				int num = 0;
				foreach (RtssRow item in list)
				{
					num = Math.Max(num, item.Cols.Count);
				}
				float[] array = new float[num];
				float[] array2 = new float[num];
				foreach (RtssRow item2 in list)
				{
					for (int i = 0; i < item2.Cols.Count; i++)
					{
						array[i] = Math.Max(array[i], MW(item2.Cols[i].meas, font3));
						array2[i] = Math.Max(array2[i], UW(item2.Cols[i].unit, font4));
					}
				}
				float num2 = 0f;
				foreach (RtssRow item3 in list)
				{
					num2 = Math.Max(num2, MW(item3.Name, font5));
				}
				int num3 = (_showNames ? ((int)Math.Ceiling(Math.Max(44f, 8f + num2 + 8f))) : 8);
				int num4 = RtssGap + 5;
				float num5 = PadH + num3;
				for (int j = 0; j < num; j++)
				{
					num5 += (float)num4 + array[j] + 2f + array2[j];
				}
				num5 += (float)PadH;
				double? num6 = _live?.Fps;
				string text = ((!num6.HasValue) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BGr() : ((int)Math.Round(num6.GetValueOrDefault())).ToString());
				string text2 = text;
				if (text2.Length < 3)
				{
					text2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GJv();
				}
				float val = (float)PadH + HeaderMinInnerW(MW(text2, font6) + 5f + MW(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GJW(), font7)) + (float)PadH;
				float val2 = CardMinWidthFor(BlkMinW, PadH, _showSpark);
				int num7 = (int)Math.Ceiling(font3.GetHeight(g));
				int num8 = ((list.Count > 0) ? (list.Count * num7 + (list.Count - 1) * 5) : 0);
				float num9 = (float)PadV + TopLineH(g) + HeaderH(g);
				if (_showSpark)
				{
					num9 += 42f;
				}
				if (num8 > 0)
				{
					num9 += (float)(18 + num8);
				}
				num9 += (float)PadV;
				return new RtssLayout
				{
					Rows = list,
					ValW = array,
					UnitW = array2,
					RowH = num7,
					Width = (int)Math.Ceiling(Math.Max(Math.Max(Math.Max(num5, val), val2), TopLineMinW(g, sf))),
					Height = (int)Math.Ceiling(num9),
					NameW = num3
				};
			}
			finally
			{
				if (unitSlashF != null)
				{
					((IDisposable)unitSlashF).Dispose();
				}
			}
		}
		finally
		{
			if (sf != null)
			{
				((IDisposable)sf).Dispose();
			}
		}
		float MW(string t, Font font2)
		{
			if (t.Length != 0)
			{
				return g.MeasureString(t, font2, PointF.Empty, sf).Width;
			}
			return 0f;
		}
		float UW(string t, Font font2)
		{
			float num10 = 0f;
			for (int k = 0; k < t.Length; k++)
			{
				char c = t[k];
				num10 += MW(c.ToString(), (c == '/') ? unitSlashF : font2);
			}
			return num10;
		}
	}

	private static float ShadowOffset(float emPx)
	{
		return Math.Clamp((float)Math.Round(emPx * 0.085f), 1f, 3f);
	}

	internal static float ShadowOffsetPx(float emPx)
	{
		return ShadowOffset(emPx);
	}

	private void PaintBackground(Graphics g)
	{
		int baseW = _baseW;
		int baseH = _baseH;
		HudEdition edition = _pal.Edition;
		if ((object)edition != null)
		{
			edition.DrawBackground(g, _pal, baseW, baseH, PadH, _bgAlpha, (_colorParts == null) ? null : ((Action<string, RectangleF>)delegate(string role, RectangleF bounds)
			{
				ColorPart(g, role, bounds);
			}));
			return;
		}
		int bgAlpha = _bgAlpha;
		int alpha = (int)Math.Round(0.16 * (double)bgAlpha);
		using (GraphicsPath path = GcDraw.RoundedRectF(new RectangleF(0f, 0f, baseW, baseH), 8f))
		{
			using SolidBrush brush = new SolidBrush(Color.FromArgb(bgAlpha, _pal.Bg));
			g.FillPath(brush, path);
		}
		using GraphicsPath path2 = GcDraw.RoundedRectF(new RectangleF(0.5f, 0.5f, (float)baseW - 1f, (float)baseH - 1f), 8f);
		using Pen pen = new Pen(Color.FromArgb(alpha, 255, 255, 255), 1f);
		g.DrawPath(pen, path2);
	}

	private void PaintContent(Graphics g)
	{
		HudEdition edition = _pal.Edition;
		if ((object)edition == null)
		{
			PaintBodyContent(g);
			return;
		}
		edition.DrawForeground(g, _pal, _baseW, _baseH, _layoutStyle, PadH, (_colorParts == null) ? null : ((Action<string, RectangleF>)delegate(string role, RectangleF bounds)
		{
			ColorPart(g, role, bounds);
		}));
		GraphicsState gstate = g.Save();
		try
		{
			g.TranslateTransform((_layoutStyle == 2) ? 33 : 0, (_layoutStyle != 2) ? 25 : 0);
			PaintBodyContent(g);
		}
		finally
		{
			g.Restore(gstate);
		}
	}

	private void PaintBodyContent(Graphics g)
	{
		Ink ink = new Ink(g, TextShadowOn)
		{
			Sink = _rtssSink,
			OnPart = ((_colorParts == null) ? null : new Action<Graphics, string, RectangleF>(ColorPart))
		};
		try
		{
			if (_layoutStyle == 2)
			{
				WalkStrip(ink, draw: true);
				return;
			}
			int baseW = _baseW;
			FpsMonitorService.LiveSample live = _live;
			double? num = live?.Fps;
			Color? fpsInk = _pal.FpsInk;
			Color color;
			if (fpsInk.HasValue)
			{
				color = fpsInk.GetValueOrDefault();
			}
			else
			{
				Color color2;
				if (num.HasValue)
				{
					double valueOrDefault = num.GetValueOrDefault();
					color2 = ((!(valueOrDefault >= 100.0)) ? ((!(valueOrDefault >= 60.0)) ? HudPalette.FpsLow : HudPalette.FpsMid) : _pal.FpsGood);
				}
				else
				{
					color2 = GcColors.TextLow;
				}
				color = color2;
			}
			Color c = color;
			using Font f = GcFonts.Latin(LabFontPt, GcWeight.Bold);
			int num2 = baseW - 2 * PadH;
			float num3 = TopLineH(g);
			if (num3 > 0f)
			{
				DrawTopLine(ink, baseW);
			}
			float num4 = (float)PadV + num3;
			float num5 = HeaderH(g);
			using Font font = GcFonts.Latin(FpsFontPt, GcWeight.ExtraBold);
			string text = ((!num.HasValue) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BGr() : ((int)Math.Round(num.GetValueOrDefault())).ToString());
			string t = text;
			float num6 = (_showFps ? ink.MeasW(t, font) : 0f);
			float headerBottom = num4 + num5;
			int lineSpacing = font.FontFamily.GetLineSpacing(font.Style);
			float num7 = font.GetHeight(g) * (float)font.FontFamily.GetCellAscent(font.Style) / (float)lineSpacing;
			float num8 = font.GetHeight(g) * (float)font.FontFamily.GetCellDescent(font.Style) / (float)lineSpacing;
			float num9 = num4 + (num5 - (num7 + num8)) / 2f + num7;
			if (_showFps)
			{
				ink.Part(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.SN()).StrBase(t, font, c, PadH, num6 + 6f, num9, StringAlignment.Near);
				string text2 = live?.Note;
				if (text2 == null || text2.Length <= 0)
				{
					ink.Part(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dwy()).StrBase(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GJW(), f, _pal.Dim, (float)PadH + num6 + 5f, 60f, num9, StringAlignment.Near);
				}
			}
			using Font font2 = GcFonts.Latin(ValFontPt, GcWeight.ExtraBold);
			int lineSpacing2 = font2.FontFamily.GetLineSpacing(font2.Style);
			float asc = font2.GetHeight(g) * (float)font2.FontFamily.GetCellAscent(font2.Style) / (float)lineSpacing2;
			float desc = font2.GetHeight(g) * (float)font2.FontFamily.GetCellDescent(font2.Style) / (float)lineSpacing2;
			int num10 = baseW - PadH - StatRowW;
			if (HeaderHasContent)
			{
				string text3 = live?.Note;
				if (text3 != null && text3.Length > 0)
				{
					float num11 = (float)PadH + (_showFps ? (num6 + 14f) : 0f);
					float num12 = (float)(baseW - PadH) - num11;
					if (num12 > 60f)
					{
						using StringFormat stringFormat = new StringFormat(NoteFormatFlags)
						{
							Trimming = StringTrimming.EllipsisCharacter,
							Alignment = StringAlignment.Near,
							LineAlignment = StringAlignment.Near
						};
						string[] array = UiLang.TLines(text3).Split('\n', 2);
						string text4 = array[0];
						string text5 = ((array.Length > 1) ? array[1] : null);
						float num13 = 10.5f;
						Font font3 = GcFonts.Persian(num13, GcWeight.Bold);
						Font font4 = null;
						try
						{
							while (num13 > 8f)
							{
								float width = g.MeasureString(text4, font3, PointF.Empty, stringFormat).Width;
								float val = 0f;
								if (text5 != null)
								{
									using Font font5 = GcFonts.Persian(num13 - 1.5f, GcWeight.Medium);
									val = g.MeasureString(text5, font5, PointF.Empty, stringFormat).Width;
								}
								if (Math.Max(width, val) <= num12)
								{
									break;
								}
								font3.Dispose();
								num13 -= 0.5f;
								font3 = GcFonts.Persian(num13, GcWeight.Bold);
							}
							using SolidBrush brush = new SolidBrush(_pal.StatusInk ?? GcColors.Warning);
							ColorPart(g, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.iy(), new RectangleF(num11, num4, num12, num5));
							if (text5 == null)
							{
								RectangleF rectangleF = new RectangleF(num11, num9 - ink.Ascent(font3), num12, font3.GetHeight(g) * 1.4f);
								ink.Shadow(text4, font3, rectangleF, stringFormat);
								g.DrawString(text4, font3, brush, rectangleF, stringFormat);
							}
							else
							{
								font4 = GcFonts.Persian(Math.Max(7f, num13 - 1.5f), GcWeight.Medium);
								float height = font3.GetHeight(g);
								float height2 = font4.GetHeight(g);
								float num14 = num4 + (num5 - (height + height2)) / 2f;
								RectangleF rectangleF2 = new RectangleF(num11, num14, num12, height * 1.3f);
								ink.Shadow(text4, font3, rectangleF2, stringFormat);
								g.DrawString(text4, font3, brush, rectangleF2, stringFormat);
								using SolidBrush brush2 = new SolidBrush(Color.FromArgb(150, _pal.StatusInk ?? GcColors.Text));
								RectangleF rectangleF3 = new RectangleF(num11, num14 + height, num12, height2 * 1.3f);
								ink.Shadow(text5, font4, rectangleF3, stringFormat, 150);
								g.DrawString(text5, font4, brush2, rectangleF3, stringFormat);
							}
						}
						finally
						{
							font3.Dispose();
							font4?.Dispose();
						}
					}
				}
				else
				{
					int rowFromBottom = 0;
					if (_showFrameTime)
					{
						double? num15 = live?.FrameMs;
						string t2 = ((!num15.HasValue) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BGr() : (num15.GetValueOrDefault().ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uo(), CultureInfo.InvariantCulture) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uM()));
						ink.Part(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dwY()).StrBase(t2, font2, _pal.Value, num10, StatRowW, StatRowBaseline(rowFromBottom++, headerBottom, asc, desc), StringAlignment.Far);
					}
					if (_showLow1)
					{
						Ink ink2 = ink.Part(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dwY());
						double? num16 = live?.Low1Fps;
						ink2.StrBase((!num16.HasValue) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BGr() : num16.GetValueOrDefault().ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs(), CultureInfo.InvariantCulture), font2, _pal.Value, num10, StatRowW, StatRowBaseline(rowFromBottom, headerBottom, asc, desc), StringAlignment.Far);
					}
				}
			}
			float num17 = num4 + num5;
			if (_showSpark)
			{
				num17 += 8f;
				ColorPart(g, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bDD(), new RectangleF(PadH, num17, num2, 34f));
				float[] array2 = live?.Sparkline ?? Array.Empty<float>();
				if (array2.Length == 0)
				{
					string text6 = live?.Note;
					if (text6 != null && text6.Length > 0)
					{
						using (Font font6 = GcFonts.Persian(7.5f, GcWeight.Medium))
						{
							using SolidBrush brush3 = new SolidBrush(Color.FromArgb(80, _pal.StatusInk ?? GcColors.Text));
							using StringFormat stringFormat2 = new StringFormat(NoteFormatFlags)
							{
								Alignment = StringAlignment.Center,
								LineAlignment = StringAlignment.Center
							};
							RectangleF rectangleF4 = new RectangleF(PadH, num17, baseW - PadH * 2, 34f);
							ColorPart(g, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.iy(), rectangleF4);
							string text7 = UiLang.T(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GJw());
							ink.Shadow(text7, font6, rectangleF4, stringFormat2, 80);
							g.DrawString(text7, font6, brush3, rectangleF4, stringFormat2);
						}
						goto IL_0963;
					}
				}
				if (array2.Length != 0)
				{
					DrawSpark(g, array2, PadH, num17, num2, 34f, mini: false);
				}
				goto IL_0963;
			}
			goto IL_096d;
			IL_0963:
			num17 += 34f;
			goto IL_096d;
			IL_096d:
			if (_layoutStyle == 1)
			{
				RtssLayout rtssLayout = ComputeRtss(g);
				if (rtssLayout.Rows.Count <= 0)
				{
					return;
				}
				num17 += 9f;
				ColorPart(g, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oC(), new RectangleF(PadH, num17 - 2f, baseW - PadH * 2, 4f));
				using (Pen pen = new Pen(_pal.RuleInk ?? Color.FromArgb(36, 255, 255, 255), 1f))
				{
					g.DrawLine(pen, PadH, num17, baseW - PadH, num17);
				}
				num17 += 9f;
				using Font f3 = GcFonts.Latin(RtssNamePt, GcWeight.Bold);
				using Font f2 = GcFonts.Latin(RtssValPt, GcWeight.DemiBold);
				using Font f4 = GcFonts.Latin(RtssUnitPt, GcWeight.DemiBold);
				int num18 = RtssGap + 5;
				int num19 = rtssLayout.ValW.Length;
				float[] array3 = new float[num19];
				float[] array4 = new float[num19];
				float num20 = PadH + rtssLayout.NameW;
				for (int i = 0; i < num19; i++)
				{
					array3[i] = num20 + (float)num18 + rtssLayout.ValW[i];
					array4[i] = array3[i] + 2f;
					num20 = array4[i] + rtssLayout.UnitW[i];
				}
				foreach (RtssRow row in rtssLayout.Rows)
				{
					string text8 = ((row.Name == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bDF()) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ji() : row.Name.ToLowerInvariant());
					ColorPart(g, text8, new RectangleF(PadH, num17, 4f, rtssLayout.RowH));
					using (SolidBrush brush4 = new SolidBrush(row.Color))
					{
						g.FillRectangle(brush4, PadH, num17 + 1f, 2f, rtssLayout.RowH - 2);
					}
					float baselineY = num17 + ((float)rtssLayout.RowH - (ink.Ascent(f2) + ink.Descent(f2))) / 2f + ink.Ascent(f2);
					if (_showNames)
					{
						ink.Part(text8).StrFatBase(row.Name, f3, row.Color, PadH + 8, rtssLayout.NameW - 8, baselineY);
					}
					for (int j = 0; j < row.Cols.Count; j++)
					{
						var (t3, text9, _, flag) = row.Cols[j];
						ink.Part(text8 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GJX()).StrFatBase(t3, f2, flag ? HudPalette.Alarm : _pal.GroupValue(row.Name), array3[j] - ink.MeasW(t3, f2), rtssLayout.ValW[j] + 2f, baselineY);
						if (text9.Length > 0)
						{
							ink.Part(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dwy()).UnitFat(text9, f4, flag ? HudPalette.Alarm : (_pal.UnitInk ?? row.Color), array4[j], baselineY, trueBaseline: false);
						}
					}
					num17 += (float)(rtssLayout.RowH + 5);
				}
				return;
			}
			var (list, array5, _) = MeasureCards(g);
			if (list.Count <= 0)
			{
				return;
			}
			ColorPart(g, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oC(), new RectangleF(PadH, num17 - 2f, baseW - 2 * PadH, 4f));
			using (Pen pen2 = new Pen(_pal.RuleInk ?? Color.FromArgb(36, 255, 255, 255), 1f))
			{
				g.DrawLine(pen2, PadH, num17, baseW - PadH, num17);
			}
			float top = num17 + 9f;
			Font nameFont = GcFonts.Latin(CardSubPt, GcWeight.Bold);
			Font itemLabelFont;
			Font itemValFont;
			Font unitFont;
			Color trackBg;
			try
			{
				itemLabelFont = GcFonts.Latin(CardLabPt, GcWeight.Medium);
				try
				{
					itemValFont = GcFonts.Latin(CardValPt, GcWeight.DemiBold);
					try
					{
						unitFont = GcFonts.Latin(CardSubPt, GcWeight.DemiBold);
						try
						{
							trackBg = _pal.TrackInk ?? Color.FromArgb(33, 255, 255, 255);
							float num21 = PadH;
							for (int k = 0; k < list.Count; k++)
							{
								DrawColumn(list[k], num21, array5[k]);
								num21 = num21 + array5[k] + 16f;
							}
						}
						finally
						{
							if (unitFont != null)
							{
								((IDisposable)unitFont).Dispose();
							}
						}
					}
					finally
					{
						if (itemValFont != null)
						{
							((IDisposable)itemValFont).Dispose();
						}
					}
				}
				finally
				{
					if (itemLabelFont != null)
					{
						((IDisposable)itemLabelFont).Dispose();
					}
				}
			}
			finally
			{
				if (nameFont != null)
				{
					((IDisposable)nameFont).Dispose();
				}
			}
			void DrawColumn(List<GroupInfo> col, float cx, float cw)
			{
				float num22 = top;
				for (int l = 0; l < col.Count; l++)
				{
					GroupInfo groupInfo = col[l];
					string text10 = groupInfo.Name.ToLowerInvariant();
					if (l > 0)
					{
						num22 += (float)GroupGap;
					}
					if (_showNames)
					{
						ink.Part(text10).StrFatBase(groupInfo.Name, nameFont, groupInfo.Color, cx, cw, num22 + (float)RowH - 4f);
						ColorPart(g, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oC(), new RectangleF(cx, num22 + (float)RowH - 2f, cw, 4f));
						IHudSink rtssSink = _rtssSink;
						if (rtssSink != null)
						{
							rtssSink.Rect(new RectangleF(cx, num22 + (float)RowH - 0.5f, cw, 1f), _pal.RuleInk.GetValueOrDefault(trackBg), g);
						}
						else
						{
							using Pen pen3 = new Pen(_pal.RuleInk.GetValueOrDefault(trackBg), 1f);
							g.DrawLine(pen3, cx, num22 + (float)RowH, cx + cw, num22 + (float)RowH);
						}
						num22 += (float)RowH;
					}
					for (int m = 0; m < groupInfo.Items.Count; num22 += (float)RowH, m++)
					{
						MetricItem metricItem = groupInfo.Items[m];
						if (_showNames || m > 0)
						{
							num22 += 5f;
						}
						float? value = metricItem.Get();
						bool flag2 = HudArrange.IsHot(value, metricItem.Alarm, _tempAlarm);
						string t4 = ((!value.HasValue) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BGr() : value.GetValueOrDefault().ToString(metricItem.Fmt, CultureInfo.InvariantCulture));
						int num23;
						if (value.HasValue)
						{
							float valueOrDefault2 = value.GetValueOrDefault();
							if (metricItem.Max > 0f)
							{
								num23 = Math.Clamp((int)Math.Round(valueOrDefault2 / metricItem.Max * 100f), 4, 100);
								goto IL_021f;
							}
						}
						num23 = 0;
						goto IL_021f;
						IL_021f:
						int num24 = num23;
						float num25 = num22 + (float)RowH - 3f;
						float baselineY2 = num25 - 1f - ink.Descent(itemLabelFont);
						ink.Part(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dwy()).StrFatBase(metricItem.Label, itemLabelFont, _pal.Label, cx, cw, baselineY2);
						float num26 = ink.MeasW(t4, itemValFont);
						float num27 = ((metricItem.Unit.Length > 0) ? ink.UnitW(metricItem.Unit, unitFont) : 0f);
						float num28 = cx + cw - num26 - 2f - num27;
						ink.Part(text10 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GJX()).StrFatBase(t4, itemValFont, flag2 ? HudPalette.Alarm : _pal.GroupValue(groupInfo.Name), num28, num26 + 2f, baselineY2);
						if (metricItem.Unit.Length > 0)
						{
							ink.Part(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dwy()).UnitFat(metricItem.Unit, unitFont, flag2 ? HudPalette.Alarm : (_pal.UnitInk ?? groupInfo.Color), num28 + num26 + 2f, baselineY2, trueBaseline: false);
						}
						IHudSink rtssSink2 = _rtssSink;
						if (rtssSink2 != null)
						{
							rtssSink2.Rect(new RectangleF(cx, num25, cw, 3f), trackBg, g, 1.5f);
						}
						else
						{
							using SolidBrush brush5 = new SolidBrush(trackBg);
							using GraphicsPath path = GcDraw.RoundedRectF(new RectangleF(cx, num25, cw, 3f), 1.5f);
							g.FillPath(brush5, path);
						}
						float num29 = cw * (float)num24 / 100f;
						ColorPart(g, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dwZ(), new RectangleF(cx, num25 - 1f, cw, 5f));
						if (num29 > 1f)
						{
							ColorPart(g, text10, new RectangleF(cx, num25 - 1f, num29, 5f));
						}
						if (num29 > 1f && !flag2)
						{
							HudEdition edition = _pal.Edition;
							if ((object)edition != null && edition.MeterStep > 0)
							{
								IHudSink rtssSink3 = _rtssSink;
								if (rtssSink3 != null)
								{
									rtssSink3.Meter(new RectangleF(cx, num25, cw, 3f), num29, edition.MeterStep, groupInfo.Color, g);
								}
								else
								{
									HudEdition.FillMeter(g, new RectangleF(cx, num25, num29, 3f), groupInfo.Color, edition.MeterStep);
								}
								continue;
							}
						}
						if (num29 > 1f)
						{
							IHudSink rtssSink4 = _rtssSink;
							if (rtssSink4 != null)
							{
								rtssSink4.Rect(new RectangleF(cx, num25, num29, 3f), flag2 ? HudPalette.Alarm : groupInfo.Color, g, 1.5f);
								continue;
							}
						}
						if (num29 > 1f)
						{
							using SolidBrush brush6 = new SolidBrush(flag2 ? HudPalette.Alarm : groupInfo.Color);
							using GraphicsPath path2 = GcDraw.RoundedRectF(new RectangleF(cx, num25, num29, 3f), 1.5f);
							g.FillPath(brush6, path2);
						}
					}
				}
			}
		}
		finally
		{
			if (ink != null)
			{
				((IDisposable)ink).Dispose();
			}
		}
	}

	private void DrawSpark(Graphics g, float[] all, float x0, float y0, float w, float h, bool mini)
	{
		ColorPart(g, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bDD(), new RectangleF(x0, y0, w, h));
		float num = (mini ? 1f : 2f);
		float[] array = ((all.Length > 24) ? all[^24..] : all);
		int num2 = 24 - array.Length;
		float ceil = SparkCeiling(array);
		int num3 = RefreshHz();
		float colRef = ((num3 > 0) ? ((float)num3) : ceil);
		float lo = 0f;
		float hiSpan = ceil;
		if (mini && array.Length != 0)
		{
			lo = array[0];
			float num4 = array[0];
			float[] array2 = array;
			foreach (float num5 in array2)
			{
				if (num5 < lo)
				{
					lo = num5;
				}
				if (num5 > num4)
				{
					num4 = num5;
				}
			}
			float num6 = Math.Max(num4 * 0.1f, 1f);
			if (num4 - lo < num6)
			{
				lo = num4 - num6;
			}
			hiSpan = num4 - lo;
		}
		if (_graphLine && array.Length > 1)
		{
			int num7 = array.Length;
			float num8 = w / 23f;
			Color color = SparkCol(array[num7 - 1]);
			PointF[] array3 = new PointF[num7];
			for (int j = 0; j < num7; j++)
			{
				array3[j] = new PointF(x0 + (float)(num2 + j) * num8, y0 + (100f - Norm(array[j])) / 100f * h);
			}
			PointF[] array4 = new PointF[num7 + 2];
			array4[0] = new PointF(array3[0].X, y0 + h);
			Array.Copy(array3, 0, array4, 1, num7);
			array4[num7 + 1] = new PointF(array3[num7 - 1].X, y0 + h);
			IHudSink rtssSink = _rtssSink;
			if (rtssSink != null)
			{
				rtssSink.Area(array3, y0 + h, Color.FromArgb(36, color), g);
				rtssSink.Line(array3, mini ? 1.5f : 2f, color, g);
				return;
			}
			using (SolidBrush brush = new SolidBrush(Color.FromArgb(36, color)))
			{
				g.FillPolygon(brush, array4);
			}
			using Pen pen = new Pen(color, mini ? 1.5f : 2f)
			{
				LineJoin = LineJoin.Round,
				StartCap = LineCap.Round,
				EndCap = LineCap.Round
			};
			g.DrawLines(pen, array3);
			return;
		}
		float num9 = (mini ? ((w - num * 23f) / 24f) : SparkBarW(w));
		float radius = (mini ? Math.Min(2f, num9 / 2f) : 2f);
		float num10 = (mini ? 0.5f : 1f);
		for (int k = 0; k < array.Length; k++)
		{
			if (!(num9 >= num10))
			{
				break;
			}
			float num11 = Math.Max(Norm(array[k]) / 100f * h, 2.5f);
			float x = x0 + (float)(num2 + k) * (num9 + num);
			Color color2 = SparkCol(array[k]);
			RectangleF r = new RectangleF(x, y0 + h - num11, num9, num11);
			IHudSink rtssSink2 = _rtssSink;
			if (rtssSink2 != null)
			{
				if (k == array.Length - 1)
				{
					rtssSink2.Rect(new RectangleF(r.X - 2f, r.Y - 2f, r.Width + 4f, r.Height + 4f), Color.FromArgb(70, color2), g, 3f, upward: true);
				}
				rtssSink2.Rect(r, color2, g, radius, upward: true, num11 > 2f);
				continue;
			}
			if (k == array.Length - 1)
			{
				using SolidBrush brush2 = new SolidBrush(Color.FromArgb(70, color2));
				using GraphicsPath path = GcDraw.RoundedRectF(new RectangleF(r.X - 2f, r.Y - 2f, r.Width + 4f, r.Height + 4f), 3f);
				g.FillPath(brush2, path);
			}
			using SolidBrush brush3 = new SolidBrush(color2);
			using GraphicsPath path2 = GcDraw.RoundedRectF(r, radius);
			g.FillPath(brush3, path2);
			if (num11 > 2f)
			{
				g.FillRectangle(brush3, r.X, r.Bottom - 2f, r.Width, 2f);
			}
		}
		float Norm(float v)
		{
			if (!mini)
			{
				return Math.Clamp(v / ceil * 100f, 2f, 100f);
			}
			return Math.Clamp(6f + 94f * (v - lo) / Math.Max(hiSpan, 0.001f), 2f, 100f);
		}
		Color SparkCol(float v)
		{
			return SparkColorFor(v, colRef, _pal);
		}
	}

	private void DrawTopLine(Ink ink, int W)
	{
		using Font font = GcFonts.Latin(ValFontPt, GcWeight.DemiBold);
		float num = (float)Math.Ceiling(font.GetHeight(ink.G));
		float num2 = ink.Ascent(font);
		float num3 = (float)PadV + (num - (num2 + ink.Descent(font))) / 2f + num2;
		if (_showClock)
		{
			string t = HudArrange.ClockText(ClockNow());
			ink.Part(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dwY()).StrFatBase(t, font, _pal.Value, PadH, ink.MeasW(t, font) + 3f, num3);
		}
		if (_showSession)
		{
			string t2 = HudArrange.SessionText(SessionElapsed());
			float num4 = ink.MeasW(t2, font);
			float x = (float)(W - PadH) - num4;
			float num5 = ink.EmPx(font);
			ink.Part(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dwY()).StrFatBase(t2, font, _pal.SessionInk ?? _pal.Dim, x, num4 + 3f, num3);
			float num6 = Math.Max(num4, ink.MeasW(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GJP(), font));
			float x2 = (float)(W - PadH) - num6 - num5 - 3f;
			ColorPart(ink.G, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dwY(), new RectangleF(x2, num3 - num5 * 0.84f, num5, num5));
			DrawStopwatch(ink.G, x2, num3 - num5 * 0.84f, num5, _pal.SessionInk ?? _pal.Dim, TextShadowOn);
		}
	}

	private static void DrawStopwatch(Graphics g, float x, float y, float size, Color c, bool shadow)
	{
		float i = size / 24f;
		if (shadow)
		{
			float num = ShadowOffset(size);
			GraphicsState gstate = g.Save();
			g.TranslateTransform(num, num);
			using (Pen pen4 = new Pen(ShadowColor, 2.6f * i)
			{
				StartCap = LineCap.Round,
				EndCap = LineCap.Round,
				LineJoin = LineJoin.Round
			})
			{
				Shape(pen4);
			}
			g.Restore(gstate);
		}
		using (Pen pen5 = new Pen(c, 2.6f * i)
		{
			StartCap = LineCap.Round,
			EndCap = LineCap.Round,
			LineJoin = LineJoin.Round
		})
		{
			Shape(pen5);
		}
		void Shape(Pen pen3)
		{
			g.DrawEllipse(pen3, x + 3.9f * i, y + 5.5f * i, 16.2f * i, 16.2f * i);
			g.DrawLines(pen3, new PointF[3]
			{
				new PointF(x + 12f * i, y + 9.4f * i),
				new PointF(x + 12f * i, y + 13.8f * i),
				new PointF(x + 14.8f * i, y + 15.6f * i)
			});
			g.DrawLine(pen3, x + 9.3f * i, y + 2.6f * i, x + 14.7f * i, y + 2.6f * i);
		}
	}

	private (int w, int h) WalkStrip(Ink ink, bool draw)
	{
		Graphics g = ink.G;
		Font unitF;
		float capTop;
		float below;
		float baseY;
		float x;
		using (Font font = GcFonts.Latin(RtssValPt, GcWeight.DemiBold))
		{
			unitF = GcFonts.Latin(RtssUnitPt, GcWeight.DemiBold);
			try
			{
				using Font f3 = GcFonts.Latin(RtssNamePt, GcWeight.Bold);
				using Font f2 = GcFonts.Latin(LabFontPt, GcWeight.Bold);
				using Font font2 = GcFonts.Latin(RtssValPt + 3.75f, GcWeight.ExtraBold);
				CultureInfo invariantCulture = CultureInfo.InvariantCulture;
				int num = PadV - 2;
				int num2 = (int)Math.Ceiling(font.GetHeight(g));
				int num3 = 2 * num + num2;
				float num4 = ink.EmPx(font);
				capTop = 0.7f * ink.EmPx(_showFps ? font2 : font);
				below = 0.16f * num4;
				baseY = ((float)num3 + capTop - below) / 2f;
				FpsMonitorService.LiveSample live = _live;
				x = PadH;
				int num5 = 0;
				if (_showFps)
				{
					double? num6 = live?.Fps;
					Color? fpsInk = _pal.FpsInk;
					Color color;
					if (fpsInk.HasValue)
					{
						color = fpsInk.GetValueOrDefault();
					}
					else
					{
						Color color2;
						if (num6.HasValue)
						{
							double valueOrDefault = num6.GetValueOrDefault();
							color2 = ((!(valueOrDefault >= 100.0)) ? ((!(valueOrDefault >= 60.0)) ? HudPalette.FpsLow : HudPalette.FpsMid) : _pal.FpsGood);
						}
						else
						{
							color2 = GcColors.TextLow;
						}
						color = color2;
					}
					Color c3 = color;
					string text5 = ((!num6.HasValue) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BGr() : ((int)Math.Round(num6.GetValueOrDefault())).ToString(invariantCulture));
					Num(text5, font2, c3, draw, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GJv(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.SN());
					x += 3f;
					Label(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GJW(), f2, _pal.Dim, draw, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dwy());
					num5++;
				}
				if (_showSpark)
				{
					float num7 = (float)Math.Round(num4 * 4f);
					if (num5 > 0)
					{
						x += 7f;
					}
					float[] array = live?.Sparkline ?? Array.Empty<float>();
					float num8 = (float)num2 * 0.1f;
					if (draw)
					{
						ColorPart(g, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bDD(), new RectangleF(x, (float)num + num8, num7, (float)num2 - 2f * num8));
						if (array.Length != 0)
						{
							DrawSpark(g, array, x, (float)num + num8, num7, (float)num2 - 2f * num8, mini: true);
						}
					}
					x += num7;
					num5++;
				}
				if (_showLow1 || _showFrameTime)
				{
					if (num5 > 0)
					{
						Divider();
					}
					string text6 = live?.Note;
					string text7 = ((text6 != null && text6.Length > 0) ? text6 : null);
					bool flag3 = draw && text7 == null;
					float num9 = x;
					if (_showLow1)
					{
						double? num10 = live?.Low1Fps;
						Num((!num10.HasValue) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BGr() : num10.GetValueOrDefault().ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs(), invariantCulture), font, _pal.Value, flag3, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GJv(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dwY());
						x += 3f;
						Label(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GJx(), unitF, _pal.Dim, flag3, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dwy());
					}
					if (_showLow1 && _showFrameTime)
					{
						x += 6f;
					}
					if (_showFrameTime)
					{
						double? num11 = live?.FrameMs;
						Num((!num11.HasValue) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BGr() : num11.GetValueOrDefault().ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uo(), invariantCulture), font, _pal.Value, flag3, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GJY(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dwY());
						x += 3f;
						Label(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fw(), unitF, _pal.Dim, flag3, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dwy());
					}
					if (draw && text7 != null)
					{
						DrawStripNote(ink, text7, num9, x - num9, num, num2);
					}
					num5++;
				}
				foreach (GroupInfo item in OrderedGroups())
				{
					if (num5 > 0)
					{
						Divider();
					}
					if (_showNames)
					{
						Label(item.Name, f3, item.Color, draw, item.Name.ToLowerInvariant());
						x += 5f;
					}
					for (int i = 0; i < item.Items.Count; i++)
					{
						MetricItem metricItem = item.Items[i];
						if (i > 0)
						{
							x += 6f;
						}
						float? value = metricItem.Get();
						bool flag4 = HudArrange.IsHot(value, metricItem.Alarm, _tempAlarm);
						object obj;
						if (value.HasValue)
						{
							float valueOrDefault2 = value.GetValueOrDefault();
							string fmtBig = metricItem.FmtBig;
							obj = ((fmtBig != null && Math.Abs(valueOrDefault2) >= 100f) ? valueOrDefault2.ToString(fmtBig, invariantCulture) : valueOrDefault2.ToString(metricItem.Fmt, invariantCulture));
						}
						else
						{
							obj = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BGr();
						}
						string text8 = (string)obj;
						Num(text8, font, flag4 ? HudPalette.Alarm : _pal.GroupValue(item.Name), draw, StripSlot(metricItem), item.Name.ToLowerInvariant() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GJX());
						x += 3f;
						Unit(metricItem.Unit, flag4 ? HudPalette.Alarm : (_pal.UnitInk ?? item.Color), draw);
					}
					num5++;
				}
				TimeSpan? elapsed = (_showSession ? SessionElapsed() : null);
				if (TopLineOn)
				{
					if (num5 > 0)
					{
						Divider();
					}
					if (_showClock)
					{
						Num(HudArrange.ClockText(ClockNow()), font, _pal.Value, draw, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CiP(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dwY());
					}
					if (_showClock && _showSession)
					{
						x += 6f;
					}
					if (_showSession)
					{
						if (draw)
						{
							ColorPart(g, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dwY(), new RectangleF(x, baseY - num4 * 0.84f, num4, num4));
							DrawStopwatch(g, x, baseY - num4 * 0.84f, num4, _pal.SessionInk ?? _pal.Dim, TextShadowOn);
						}
						x += num4 + 3f;
						string text9 = HudArrange.SessionText(elapsed);
						Num(text9, font, _pal.SessionInk ?? _pal.Dim, draw, (!elapsed.HasValue) ? text9 : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GJP(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dwY());
					}
					num5++;
				}
				return (w: (int)Math.Ceiling((num5 > 0) ? (x + (float)PadH) : ((float)BlkMinW + 2f * (float)PadH)), h: num3);
			}
			finally
			{
				if (unitF != null)
				{
					((IDisposable)unitF).Dispose();
				}
			}
		}
		void Divider()
		{
			x += 7f;
			if (draw)
			{
				ColorPart(g, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oC(), new RectangleF(x - 1f, baseY - capTop + 2f, 3f, capTop + below - 4f));
				using SolidBrush brush = new SolidBrush(_pal.RuleInk ?? Color.FromArgb(46, 255, 255, 255));
				g.FillRectangle(brush, x, baseY - capTop + 2f, 1f, capTop + below - 4f);
			}
			x += 8f;
		}
		void Label(string text4, Font f, Color c2, bool flag2, string role = "labels")
		{
			if (text4.Length != 0)
			{
				float num12 = ink.MeasW(text4, f);
				if (flag2)
				{
					ink.Part(role).FatBase(text4, f, c2, x, num12 + 3f, baseY);
				}
				x += num12;
			}
		}
		void Num(string text4, Font f, Color c2, bool flag2, string slot, string role = "ink")
		{
			float num13 = ((text4.Length == 0) ? 0f : ink.TabW(text4, f));
			float num14 = Math.Max(num13, ink.TabW(slot, f));
			if (flag2 && text4.Length > 0)
			{
				ink.Part(role).TabFatBase(text4, f, c2, x + num14 - num13, baseY);
			}
			x += num14;
		}
		void Unit(string t3, Color c2, bool flag2)
		{
			if (flag2)
			{
				ink.Part(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dwy()).UnitFat(t3, unitF, c2, x, baseY, trueBaseline: true);
			}
			x += ink.UnitW(t3, unitF);
		}
	}

	private void DrawStripNote(Ink ink, string note, float x, float w, float top, float h)
	{
		if (w < 12f)
		{
			return;
		}
		string text = UiLang.T(note.Split('\n', 2)[0]);
		using StringFormat stringFormat = new StringFormat(NoteFormatFlags)
		{
			Trimming = StringTrimming.EllipsisCharacter,
			Alignment = StringAlignment.Near,
			LineAlignment = StringAlignment.Center
		};
		float num = 9f;
		Font font = GcFonts.Persian(num, GcWeight.Bold);
		try
		{
			while (num > 7f && ink.G.MeasureString(text, font, PointF.Empty, stringFormat).Width > w)
			{
				font.Dispose();
				num -= 0.5f;
				font = GcFonts.Persian(num, GcWeight.Bold);
			}
			RectangleF rectangleF = new RectangleF(x, top, w, h);
			ink.Shadow(text, font, rectangleF, stringFormat);
			ColorPart(ink.G, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.iy(), rectangleF);
			using SolidBrush brush = new SolidBrush(_pal.StatusInk ?? GcColors.Warning);
			ink.G.DrawString(text, font, brush, rectangleF, stringFormat);
		}
		finally
		{
			font.Dispose();
		}
	}

	private double PulsePhase()
	{
		return (Math.Sin((double)(TestPulseMs ?? Environment.TickCount64) / 320.0) + 1.0) / 2.0;
	}

	private void DrawEditDecoRtss(IHudSink sk, Graphics g, int w, int h)
	{
		RectangleF full = new RectangleF(0f, 0f, w, h);
		RectangleF inner = new RectangleF(1.5f, 1.5f, (float)w - 3f, (float)h - 3f);
		RectangleF region = new RectangleF((float)w / 2f - 17f, (float)h / 2f - 17f, 34f, 34f);
		bool flag = EditActive && EditCountdown > 0;
		if (EditActive)
		{
			double num = PulsePhase();
			Color color = Color.FromArgb((int)(28.0 * num) + 10, 103, 52, 255);
			sk.Frame(9f, color, g, Fill, color);
			sk.Frame(11f, Color.FromArgb((int)(120.0 + 110.0 * num), 124, 92, 255), g, Ring(2f));
			if (!_moveHover && !flag)
			{
				sk.Deco(region, Color.White, g, delegate(Graphics dg)
				{
					DrawMoveIcon(dg, (float)w / 2f, (float)h / 2f);
				});
			}
		}
		if (_moveHover)
		{
			Color color2 = Color.FromArgb(71, 36, 74, 150);
			sk.Frame(9f, color2, g, Fill, color2);
			sk.Frame(11f, Color.FromArgb(230, 150, 185, 255), g, Ring(1.5f));
			if (!flag)
			{
				sk.Deco(region, Color.White, g, delegate(Graphics dg)
				{
					DrawMoveIcon(dg, (float)w / 2f, (float)h / 2f);
				});
			}
		}
		if (EditActive)
		{
			RectangleF region2 = CountdownBox((float)w / 2f, (float)h / 2f);
			for (int j = 1; j <= 5; j++)
			{
				int i = j;
				sk.Deco(region2, (i == EditCountdown) ? Color.White : Color.Transparent, g, delegate(Graphics dg)
				{
					DrawCountdown(dg, (float)w / 2f, (float)h / 2f, i);
				});
			}
		}
		int corner = ActiveCorner();
		PointF c = HandleCenter(corner, w, h, 9f);
		sk.Deco(new RectangleF(c.X - 9f - 4f, c.Y - 9f - 4f, 26f, 26f), Color.White, g, delegate(Graphics dg)
		{
			DrawHandle(dg, corner, c);
		});
		void Fill(Graphics dg)
		{
			using SolidBrush brush = new SolidBrush(Color.White);
			using GraphicsPath path2 = GcDraw.RoundedRectF(full, 8f);
			dg.FillPath(brush, path2);
		}
		Action<Graphics> Ring(float width)
		{
			return delegate(Graphics dg)
			{
				using Pen pen = new Pen(Color.White, width);
				using GraphicsPath path = GcDraw.RoundedRectF(inner, 7f);
				dg.DrawPath(pen, path);
			};
		}
	}

	private void DrawResizeHandle(Graphics g, int w, int h)
	{
		if (!Editable || !_interactive)
		{
			return;
		}
		IHudSink rtssSink = _rtssSink;
		if (rtssSink != null)
		{
			DrawEditDecoRtss(rtssSink, g, w, h);
			return;
		}
		if (EditActive)
		{
			double num = PulsePhase();
			int alpha = (int)(120.0 + 110.0 * num);
			using (SolidBrush brush = new SolidBrush(Color.FromArgb((int)(28.0 * num) + 10, 103, 52, 255)))
			{
				using GraphicsPath path = GcDraw.RoundedRectF(new RectangleF(0f, 0f, w, h), 8f);
				g.FillPath(brush, path);
			}
			using (Pen pen = new Pen(Color.FromArgb(alpha, 124, 92, 255), 2f))
			{
				using GraphicsPath path2 = GcDraw.RoundedRectF(new RectangleF(1.5f, 1.5f, (float)w - 3f, (float)h - 3f), 7f);
				g.DrawPath(pen, path2);
			}
			if (!_moveHover && EditCountdown <= 0)
			{
				DrawMoveIcon(g, (float)w / 2f, (float)h / 2f);
			}
		}
		if (_moveHover)
		{
			using (SolidBrush brush2 = new SolidBrush(Color.FromArgb(71, 36, 74, 150)))
			{
				using GraphicsPath path3 = GcDraw.RoundedRectF(new RectangleF(0f, 0f, w, h), 8f);
				g.FillPath(brush2, path3);
			}
			using (Pen pen2 = new Pen(Color.FromArgb(230, 150, 185, 255), 1.5f))
			{
				using GraphicsPath path4 = GcDraw.RoundedRectF(new RectangleF(1.5f, 1.5f, (float)w - 3f, (float)h - 3f), 7f);
				g.DrawPath(pen2, path4);
			}
			if (!EditActive || EditCountdown <= 0)
			{
				DrawMoveIcon(g, (float)w / 2f, (float)h / 2f);
			}
		}
		if (EditActive && EditCountdown > 0)
		{
			DrawCountdown(g, (float)w / 2f, (float)h / 2f, EditCountdown);
		}
		int corner = ActiveCorner();
		DrawHandle(g, corner, HandleCenter(corner, w, h, 9f));
	}

	private static void DrawHandle(Graphics g, int corner, PointF c)
	{
		RectangleF rect = new RectangleF(c.X - 9f, c.Y - 9f, 18f, 18f);
		using (SolidBrush brush = new SolidBrush(Color.FromArgb(120, 0, 0, 0)))
		{
			g.FillEllipse(brush, rect.X - 1.5f, rect.Y - 0.5f, rect.Width + 3f, rect.Height + 3f);
		}
		using (SolidBrush brush2 = new SolidBrush(Color.FromArgb(242, 124, 92, 255)))
		{
			g.FillEllipse(brush2, rect);
		}
		using (Pen pen = new Pen(Color.FromArgb(242, 255, 255, 255), 1.5f))
		{
			g.DrawEllipse(pen, rect);
		}
		GraphicsState gstate = g.Save();
		g.TranslateTransform(c.X, c.Y);
		g.RotateTransform(corner switch
		{
			0 => 180f, 
			1 => 270f, 
			2 => 90f, 
			_ => 0f, 
		});
		using (Pen pen2 = new Pen(Color.FromArgb(250, 255, 255, 255), 1.6f)
		{
			StartCap = LineCap.Round,
			EndCap = LineCap.Round,
			LineJoin = LineJoin.Round
		})
		{
			g.DrawLine(pen2, -2.6f, -2.6f, 2.6f, 2.6f);
			g.DrawLine(pen2, 2.6f, -0.5f, 2.6f, 2.6f);
			g.DrawLine(pen2, -0.5f, 2.6f, 2.6f, 2.6f);
		}
		g.Restore(gstate);
	}

	private static RectangleF CountdownBox(float cx, float cy)
	{
		return new RectangleF(cx - 13f - 2f, cy - 13f - 2f, 30f, 30f);
	}

	private static void DrawCountdown(Graphics g, float cx, float cy, int n)
	{
		RectangleF rectangleF = new RectangleF(cx - 13f, cy - 13f, 26f, 26f);
		using (SolidBrush brush = new SolidBrush(Color.FromArgb(245, 18, 14, 32)))
		{
			g.FillEllipse(brush, rectangleF);
		}
		using (Pen pen = new Pen(Color.FromArgb(242, 124, 92, 255), 2f))
		{
			g.DrawEllipse(pen, rectangleF.X + 1f, rectangleF.Y + 1f, rectangleF.Width - 2f, rectangleF.Height - 2f);
		}
		using Font font = GcFonts.Latin(11f, GcWeight.Bold);
		using SolidBrush brush2 = new SolidBrush(Color.White);
		using StringFormat format = new StringFormat(StringFormat.GenericTypographic)
		{
			Alignment = StringAlignment.Center,
			LineAlignment = StringAlignment.Center
		};
		g.DrawString(n.ToString(CultureInfo.InvariantCulture), font, brush2, rectangleF, format);
	}

	private static void DrawMoveIcon(Graphics g, float cx, float cy)
	{
		using (Pen pen = new Pen(Color.FromArgb(240, 234, 240, 255), 2.4f)
		{
			StartCap = LineCap.Round,
			EndCap = LineCap.Round,
			LineJoin = LineJoin.Round
		})
		{
			g.DrawLine(pen, P(12f, 3f), P(12f, 21f));
			g.DrawLine(pen, P(3f, 12f), P(21f, 12f));
			g.DrawLine(pen, P(12f, 3f), P(9f, 6f));
			g.DrawLine(pen, P(12f, 3f), P(15f, 6f));
			g.DrawLine(pen, P(12f, 21f), P(9f, 18f));
			g.DrawLine(pen, P(12f, 21f), P(15f, 18f));
			g.DrawLine(pen, P(3f, 12f), P(6f, 9f));
			g.DrawLine(pen, P(3f, 12f), P(6f, 15f));
			g.DrawLine(pen, P(21f, 12f), P(18f, 9f));
			g.DrawLine(pen, P(21f, 12f), P(18f, 15f));
		}
		PointF P(float x, float y)
		{
			return new PointF(cx + (x - 12f) * 1.2f, cy + (y - 12f) * 1.2f);
		}
	}
}
