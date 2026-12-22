using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Drawing.Text;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services;

internal sealed class RtssCapture : IHudSink, IDisposable
{
	internal const int Pad = 2;

	private readonly int _z;

	private readonly int _sub;

	private readonly bool _shadow;

	private readonly Dictionary<(string, int), Font> _fonts = new Dictionary<(string, int), Font>();

	private Bitmap? _mBmp;

	private Graphics? _mPath;

	private Graphics? _mGdi;

	public readonly List<(RtssGlyph G, Color C, int X, int Y)> Glyphs = new List<(RtssGlyph, Color, int, int)>();

	public readonly List<(RtssPiece K, Color C, int X, int Y, int W, int H, int SX, int SY, int SW, int SH)> Pieces = new List<(RtssPiece, Color, int, int, int, int, int, int, int, int)>();

	public readonly List<(RtssStrip K, Color C, int X, int Y, int WU, int HU, int Ang)> Strips = new List<(RtssStrip, Color, int, int, int, int, int)>();

	public readonly List<(RtssDot K, Color C, int X, int Y)> Dots = new List<(RtssDot, Color, int, int)>();

	public readonly List<(PointF[] Pts, float Bottom, Color C)> Areas = new List<(PointF[], float, Color)>();

	public readonly List<(string K, Color C, int X, int Y, int W, int H)> Meters = new List<(string, Color, int, int, int, int)>();

	public readonly List<(string K, Color C, int X, int Y, int W, int H)> Top = new List<(string, Color, int, int, int, int)>();

	internal const string TopBlock = "#block";

	private readonly Dictionary<string, Bitmap> _decos = new Dictionary<string, Bitmap>();

	private static readonly Dictionary<string, float?[]> GdiCache = new Dictionary<string, float?[]>();

	public int Sub => _sub;

	internal static int SubOf(int zoom)
	{
		return 2;
	}

	public Bitmap? DecoFor(string key)
	{
		return _decos.GetValueOrDefault(key);
	}

	public RtssCapture(int zoom, bool shadow, int sub = 0)
	{
		_z = Math.Max(1, zoom);
		_sub = ((sub > 0) ? sub : SubOf(_z));
		_shadow = shadow;
	}

	public Font? FontFor(string family, int style)
	{
		return _fonts.GetValueOrDefault((family, style));
	}

	public bool Takes(string text)
	{
		foreach (char c in text)
		{
			if (c >= 'יִ')
			{
				if (c > '\ufeff')
				{
					goto IL_002e;
				}
			}
			else if (c < '\u0590' || c > '\u08ff')
			{
				goto IL_002e;
			}
			bool flag = true;
			goto IL_0030;
			IL_002e:
			flag = false;
			goto IL_0030;
			IL_0030:
			if (flag)
			{
				return false;
			}
		}
		return true;
	}

	public void Text(string t, Font f, Color c, RectangleF r, StringAlignment h, StringAlignment v, bool gdi, Graphics g)
	{
		if (t.Length == 0)
		{
			return;
		}
		float num;
		float num2;
		float num3;
		using (Matrix matrix = g.Transform)
		{
			float[] elements = matrix.Elements;
			num = elements[0];
			num2 = elements[4];
			num3 = elements[5];
		}
		(string, int) tuple = (f.FontFamily.Name, (int)f.Style);
		if (!_fonts.ContainsKey(tuple))
		{
			_fonts[tuple] = (Font)f.Clone();
		}
		Graphics graphics = Measurer(gdi, g);
		using StringFormat stringFormat = new StringFormat(StringFormat.GenericTypographic)
		{
			FormatFlags = (StringFormatFlags.NoWrap | StringFormatFlags.NoClip),
			Alignment = h,
			LineAlignment = v
		};
		int num4 = Math.Min(t.Length, 32);
		CharacterRange[] array = new CharacterRange[num4];
		for (int i = 0; i < num4; i++)
		{
			array[i] = new CharacterRange(i, 1);
		}
		stringFormat.SetMeasurableCharacterRanges(array);
		Region[] array2 = graphics.MeasureCharacterRanges(t, f, r, stringFormat);
		float num5 = f.SizeInPoints * g.DpiY / 72f;
		int emQ = (int)Math.Round(num5 * num * 64f);
		int shadowQ = (_shadow ? ((int)Math.Round(OverlayWindow.ShadowOffsetPx(num5) * num * 64f)) : 0);
		PointF?[] array3 = (gdi ? null : PathOrigins(t, f, num5, r, stringFormat));
		float?[] array4 = (gdi ? GdiDrawnX(t, f, r, stringFormat, g, num, num2, num3, array2, graphics, num4, tuple, emQ) : null);
		for (int j = 0; j < num4; j++)
		{
			using Region region = array2[j];
			char c2 = t[j];
			if (!char.IsWhiteSpace(c2))
			{
				PointF? pointF = ((array3 != null) ? array3[j] : null);
				float devPx;
				float devPx2;
				if (pointF.HasValue)
				{
					PointF valueOrDefault = pointF.GetValueOrDefault();
					devPx = valueOrDefault.X * num + num2;
					devPx2 = valueOrDefault.Y * num + num3;
				}
				else
				{
					RectangleF bounds = region.GetBounds(graphics);
					devPx = ((array4 != null) ? array4[j] : null) ?? (bounds.X * num + num2);
					devPx2 = ((v == StringAlignment.Near) ? (r.Y * num + num3) : (bounds.Y * num + num3));
				}
				var (item, px) = Split(devPx, _sub);
				var (item2, py) = Split(devPx2, 64);
				Glyphs.Add((new RtssGlyph(tuple.Item1, tuple.Item2, emQ, gdi, shadowQ, c2, px, py), c, item, item2));
			}
		}
	}

	private static float?[] GdiDrawnX(string t, Font f, RectangleF r, StringFormat sf, Graphics like, float s, float tx, float ty, Region[] regs, Graphics mg, int n, (string, int) fontKey, int emQ)
	{
		string key = FormattableString.Invariant(FormattableStringFactory.Create(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Glv(), t, fontKey.Item1, fontKey.Item2, emQ, s, tx, ty, r.X, r.Y, r.Width, r.Height, sf.Alignment, sf.LineAlignment));
		if (GdiCache.TryGetValue(key, out var value))
		{
			return value;
		}
		float?[] array = new float?[n];
		RectangleF[] bounds = new RectangleF[n];
		for (int i = 0; i < n; i++)
		{
			bounds[i] = regs[i].GetBounds(mg);
		}
		int[] array2 = (from index in Enumerable.Range(0, n)
			where !char.IsWhiteSpace(t[index])
			select index).ToArray();
		if (array2.Length == 0)
		{
			return array;
		}
		float num13 = f.SizeInPoints * like.DpiY / 72f * s;
		int num14 = (int)Math.Floor(array2.Min((int num12) => bounds[num12].X) * s + tx);
		int num15 = (int)Math.Ceiling(array2.Max((int num12) => bounds[num12].Right) * s + tx);
		int ox = num14 - (int)num13 - 4;
		int oy = (int)Math.Floor(r.Y * s + ty) - 2;
		int num16 = num15 - ox + (int)(2f * num13) + 8;
		int h = (int)Math.Ceiling(num13 * 2.2f) + 4;
		StringFormat clean = new StringFormat(StringFormat.GenericTypographic)
		{
			FormatFlags = (StringFormatFlags.NoWrap | StringFormatFlags.NoClip),
			Alignment = sf.Alignment,
			LineAlignment = sf.LineAlignment
		};
		try
		{
			SolidBrush white = new SolidBrush(Color.White);
			try
			{
				using Bitmap a = Probe(num16, h, like.DpiX, delegate(Graphics gr)
				{
					gr.TranslateTransform(tx - (float)ox, ty - (float)oy);
					gr.ScaleTransform(s, s);
					gr.DrawString(t, f, white, r, clean);
				});
				using Font font = new Font(f.FontFamily, num13, f.Style, GraphicsUnit.Pixel);
				float y = ((sf.LineAlignment == StringAlignment.Near) ? (r.Y * s + ty) : (bounds[array2[0]].Y * s + ty)) - (float)oy;
				using Bitmap bitmap = Probe(num16, h, like.DpiX, delegate
				{
				});
				using Graphics graphics = Graphics.FromImage(bitmap);
				graphics.SmoothingMode = SmoothingMode.AntiAlias;
				graphics.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
				int[] array3 = array2;
				foreach (int num17 in array3)
				{
					int num18 = (int)Math.Round(bounds[num17].X * s + tx) - ox;
					int x = Math.Max(0, num18 - 4);
					int x2 = Math.Min(num16, num18 + (int)Math.Ceiling(bounds[num17].Width * s) + 4);
					long num19 = long.MaxValue;
					int num20 = num18;
					for (int k = -2; k <= 2; k++)
					{
						graphics.Clear(Color.Transparent);
						graphics.DrawString(t[num17].ToString(), font, white, new PointF(num18 + k, y), StringFormat.GenericTypographic);
						graphics.Flush();
						long num21 = AlphaSad(a, bitmap, x, x2);
						if (num21 < num19)
						{
							num19 = num21;
							num20 = num18 + k;
						}
					}
					array[num17] = num20 + ox;
				}
				if (GdiCache.Count >= 512)
				{
					GdiCache.Clear();
				}
				GdiCache[key] = array;
				return array;
			}
			finally
			{
				if (white != null)
				{
					((IDisposable)white).Dispose();
				}
			}
		}
		finally
		{
			if (clean != null)
			{
				((IDisposable)clean).Dispose();
			}
		}
	}

	private static Bitmap Probe(int w, int h, float dpi, Action<Graphics> draw)
	{
		Bitmap bitmap = new Bitmap(Math.Max(1, w), Math.Max(1, h), PixelFormat.Format32bppPArgb);
		bitmap.SetResolution(dpi, dpi);
		using Graphics graphics = Graphics.FromImage(bitmap);
		graphics.Clear(Color.Transparent);
		graphics.SmoothingMode = SmoothingMode.AntiAlias;
		graphics.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
		draw(graphics);
		return bitmap;
	}

	private static long AlphaSad(Bitmap a, Bitmap b, int x0, int x1)
	{
		Rectangle rect = new Rectangle(0, 0, a.Width, a.Height);
		BitmapData bitmapData = a.LockBits(rect, ImageLockMode.ReadOnly, PixelFormat.Format32bppArgb);
		BitmapData bitmapData2 = b.LockBits(rect, ImageLockMode.ReadOnly, PixelFormat.Format32bppArgb);
		try
		{
			byte[] array = new byte[bitmapData.Stride * a.Height];
			byte[] array2 = new byte[bitmapData2.Stride * a.Height];
			Marshal.Copy(bitmapData.Scan0, array, 0, array.Length);
			Marshal.Copy(bitmapData2.Scan0, array2, 0, array2.Length);
			long num = 0L;
			for (int i = 0; i < a.Height; i++)
			{
				for (int j = x0; j < x1; j++)
				{
					num += Math.Abs(array[i * bitmapData.Stride + j * 4 + 3] - array2[i * bitmapData2.Stride + j * 4 + 3]);
				}
			}
			return num;
		}
		finally
		{
			a.UnlockBits(bitmapData);
			b.UnlockBits(bitmapData2);
		}
	}

	private static PointF?[]? PathOrigins(string t, Font f, float em, RectangleF r, StringFormat sf)
	{
		using GraphicsPath graphicsPath = new GraphicsPath();
		graphicsPath.AddString(t, f.FontFamily, (int)f.Style, em, r, sf);
		if (graphicsPath.PointCount == 0)
		{
			return null;
		}
		PointF[] pathPoints = graphicsPath.PathPoints;
		byte[] pathTypes = graphicsPath.PathTypes;
		List<int> list = new List<int>();
		for (int i = 0; i < pathTypes.Length; i++)
		{
			if ((pathTypes[i] & 7) == 0)
			{
				list.Add(i);
			}
		}
		list.Add(pathTypes.Length);
		PointF?[] array = new PointF?[t.Length];
		int num = 0;
		for (int j = 0; j < t.Length; j++)
		{
			if (char.IsWhiteSpace(t[j]))
			{
				continue;
			}
			using GraphicsPath graphicsPath2 = new GraphicsPath();
			graphicsPath2.AddString(t[j].ToString(), f.FontFamily, (int)f.Style, em, PointF.Empty, StringFormat.GenericTypographic);
			if (graphicsPath2.PointCount == 0)
			{
				continue;
			}
			PointF[] pathPoints2 = graphicsPath2.PathPoints;
			byte[] pathTypes2 = graphicsPath2.PathTypes;
			int num2 = 0;
			byte[] array2 = pathTypes2;
			for (int k = 0; k < array2.Length; k++)
			{
				if ((array2[k] & 7) == 0)
				{
					num2++;
				}
			}
			if (num + num2 >= list.Count)
			{
				return null;
			}
			PointF pointF = pathPoints[list[num]];
			PointF pointF2 = pathPoints[list[num + num2] - 1];
			PointF value = new PointF(pointF.X - pathPoints2[0].X, pointF.Y - pathPoints2[0].Y);
			if (list[num + num2] - list[num] != pathPoints2.Length || Math.Abs(pointF2.X - pathPoints2[^1].X - value.X) > 0.01f || Math.Abs(pointF2.Y - pathPoints2[^1].Y - value.Y) > 0.01f)
			{
				return null;
			}
			array[j] = value;
			num += num2;
		}
		return (num == list.Count - 1) ? array : null;
	}

	public void Rect(RectangleF r, Color c, Graphics g, float radius = 0f, bool upward = false, bool squareBottom = false)
	{
		float num;
		using (Matrix matrix = g.Transform)
		{
			num = matrix.Elements[0];
		}
		RectangleF rectangleF = Map(g, g.VisibleClipBounds);
		foreach (var item in RtssShapes.Pieces(canvas: new Size((int)Math.Round(rectangleF.Right), (int)Math.Round(rectangleF.Bottom)), r: Map(g, r), rad: radius * num, upward: upward, squareBottom: squareBottom, z: _z))
		{
			Pieces.Add((item.K, c, item.X, item.Y, item.W, item.H, item.SX, item.SY, item.Rest.Item1, item.Rest.Item2));
		}
	}

	public void Meter(RectangleF track, float fillWidth, int step, Color c, Graphics g)
	{
		RectangleF rectangleF = Map(g, track);
		float num;
		using (Matrix matrix = g.Transform)
		{
			num = matrix.Elements[0];
		}
		int num2 = RtssShapes.FloorZ(rectangleF.Left, _z);
		int num3 = RtssShapes.FloorZ(rectangleF.Top, _z);
		int num4 = RtssShapes.CeilZ(rectangleF.Right, _z) - num2;
		int num5 = RtssShapes.CeilZ(rectangleF.Bottom, _z) - num3;
		if (num4 <= 0 || num5 <= 0)
		{
			return;
		}
		Bitmap bitmap = new Bitmap(num4, num5, PixelFormat.Format32bppPArgb);
		bitmap.SetResolution(g.DpiX, g.DpiY);
		using (Graphics graphics = Graphics.FromImage(bitmap))
		{
			graphics.Clear(Color.Transparent);
			graphics.SmoothingMode = g.SmoothingMode;
			using Matrix matrix2 = g.Transform;
			matrix2.Translate(-num2, -num3, MatrixOrder.Append);
			graphics.Transform = matrix2;
			HudEdition.FillMeter(graphics, track, Color.White, step);
		}
		string text = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bu() + RtssAtlas.HashOf(bitmap);
		if (_decos.ContainsKey(text))
		{
			bitmap.Dispose();
		}
		else
		{
			_decos[text] = bitmap;
		}
		int num6 = Math.Clamp(RtssShapes.CeilZ(rectangleF.Left + fillWidth * num, _z) - num2, 0, num4);
		if (num6 > 0)
		{
			Meters.Add((text, c, num2, num3, num6, num5));
		}
	}

	public void Line(PointF[] pts, float width, Color c, Graphics g)
	{
		float scale;
		PointF[] array = MapPts(g, pts, out scale);
		foreach (var item in RtssShapes.Strips(array, width * scale, _z))
		{
			Strips.Add((item.K, c, item.X, item.Y, item.WU, item.HU, item.Ang));
		}
		PointF[] array2 = array;
		for (int i = 0; i < array2.Length; i++)
		{
			(RtssDot, int, int) tuple = RtssShapes.Dot(array2[i], width * scale, _z);
			Dots.Add((tuple.Item1, c, tuple.Item2, tuple.Item3));
		}
	}

	public void Area(PointF[] pts, float bottomY, Color c, Graphics g)
	{
		float scale;
		PointF[] item = MapPts(g, pts, out scale);
		float item2;
		using (Matrix matrix = g.Transform)
		{
			item2 = bottomY * matrix.Elements[3] + matrix.Elements[5];
		}
		Areas.Add((item, item2, c));
	}

	public void Frame(float extent, Color tint, Graphics g, Action<Graphics> draw, Color? center = null)
	{
		float num;
		using (Matrix matrix = g.Transform)
		{
			num = matrix.Elements[0];
		}
		RectangleF rectangleF = Map(g, g.VisibleClipBounds);
		int num2 = RtssShapes.CeilZ(MathF.Round(rectangleF.Right), _z);
		int num3 = RtssShapes.CeilZ(MathF.Round(rectangleF.Bottom), _z);
		int num4 = RtssShapes.CeilZ(MathF.Ceiling(extent * num), _z);
		int num5 = Math.Max(num4, RtssShapes.FloorZ(num3 - num4, _z));
		int num6 = Math.Max(num4, RtssShapes.FloorZ(num2 - num4, _z));
		DecoDev(new Rectangle(0, 0, num2, Math.Min(num4, num3)), tint, g, draw);
		if (num5 < num3)
		{
			DecoDev(new Rectangle(0, num5, num2, num3 - num5), tint, g, draw);
		}
		if (num5 <= num4)
		{
			return;
		}
		DecoDev(new Rectangle(0, num4, Math.Min(num4, num2), num5 - num4), tint, g, draw);
		if (num6 < num2)
		{
			DecoDev(new Rectangle(num6, num4, num2 - num6, num5 - num4), tint, g, draw);
		}
		if (center.HasValue)
		{
			Color valueOrDefault = center.GetValueOrDefault();
			if (num6 > num4)
			{
				Top.Add((_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EjN(), valueOrDefault, num4, num4, num6 - num4, num5 - num4));
			}
		}
	}

	public void Deco(RectangleF region, Color tint, Graphics g, Action<Graphics> draw)
	{
		RectangleF rectangleF = Map(g, region);
		RectangleF rectangleF2 = Map(g, g.VisibleClipBounds);
		int left = Math.Max(0, RtssShapes.FloorZ(rectangleF.X, _z));
		int top = Math.Max(0, RtssShapes.FloorZ(rectangleF.Y, _z));
		int right = Math.Min(RtssShapes.CeilZ(rectangleF.Right, _z), RtssShapes.CeilZ(MathF.Round(rectangleF2.Right), _z));
		int bottom = Math.Min(RtssShapes.CeilZ(rectangleF.Bottom, _z), RtssShapes.CeilZ(MathF.Round(rectangleF2.Bottom), _z));
		DecoDev(Rectangle.FromLTRB(left, top, right, bottom), tint, g, draw);
	}

	private void DecoDev(Rectangle dev, Color tint, Graphics g, Action<Graphics> draw)
	{
		if (dev.Width <= 0 || dev.Height <= 0)
		{
			return;
		}
		int num = Math.Max(_z, 512 / _z * _z);
		for (int i = dev.Top; i < dev.Bottom; i += num)
		{
			for (int j = dev.Left; j < dev.Right; j += num)
			{
				int num2 = Math.Min(num, dev.Right - j);
				int num3 = Math.Min(num, dev.Bottom - i);
				Bitmap bitmap = new Bitmap(num2, num3, PixelFormat.Format32bppPArgb);
				bitmap.SetResolution(g.DpiX, g.DpiY);
				using (Graphics graphics = Graphics.FromImage(bitmap))
				{
					graphics.Clear(Color.Transparent);
					graphics.SmoothingMode = g.SmoothingMode;
					graphics.PixelOffsetMode = g.PixelOffsetMode;
					graphics.CompositingQuality = g.CompositingQuality;
					graphics.InterpolationMode = g.InterpolationMode;
					graphics.TextRenderingHint = g.TextRenderingHint;
					using Matrix matrix = g.Transform;
					matrix.Translate(-j, -i, MatrixOrder.Append);
					graphics.Transform = matrix;
					draw(graphics);
				}
				string text = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kt() + RtssAtlas.HashOf(bitmap);
				if (_decos.ContainsKey(text))
				{
					bitmap.Dispose();
				}
				else
				{
					_decos[text] = bitmap;
				}
				Top.Add((text, tint, j, i, num2, num3));
			}
		}
	}

	internal (int Cell, int Phase) Split(float devPx, int res)
	{
		int num = (int)Math.Round((devPx - 2f) * (float)res);
		int num2 = _z * res;
		int num3 = (int)Math.Floor((double)num / (double)num2) * num2;
		return (Cell: num3 / res, Phase: num - num3);
	}

	private static RectangleF Map(Graphics g, RectangleF r)
	{
		using Matrix matrix = g.Transform;
		PointF[] array = new PointF[2]
		{
			r.Location,
			new PointF(r.Right, r.Bottom)
		};
		matrix.TransformPoints(array);
		return RectangleF.FromLTRB(array[0].X, array[0].Y, array[1].X, array[1].Y);
	}

	private static PointF[] MapPts(Graphics g, PointF[] pts, out float scale)
	{
		using Matrix matrix = g.Transform;
		scale = matrix.Elements[0];
		PointF[] array = (PointF[])pts.Clone();
		matrix.TransformPoints(array);
		return array;
	}

	private Graphics Measurer(bool gdi, Graphics like)
	{
		if (_mBmp == null)
		{
			_mBmp = NewProbe(like);
		}
		Graphics graphics = ((!gdi) ? (_mPath ?? (_mPath = NewMeasurer(_mBmp, TextRenderingHint.AntiAlias))) : (_mGdi ?? (_mGdi = NewMeasurer(_mBmp, TextRenderingHint.AntiAliasGridFit))));
		using Matrix transform = like.Transform;
		graphics.Transform = transform;
		return graphics;
	}

	private static Graphics NewMeasurer(Bitmap b, TextRenderingHint hint)
	{
		Graphics graphics = Graphics.FromImage(b);
		graphics.TextRenderingHint = hint;
		return graphics;
	}

	private static Bitmap NewProbe(Graphics like)
	{
		Bitmap bitmap = new Bitmap(4, 4, PixelFormat.Format32bppPArgb);
		bitmap.SetResolution(like.DpiX, like.DpiY);
		return bitmap;
	}

	public void Dispose()
	{
		_mGdi?.Dispose();
		_mPath?.Dispose();
		_mBmp?.Dispose();
		foreach (Font value in _fonts.Values)
		{
			value.Dispose();
		}
		_fonts.Clear();
		foreach (Bitmap value2 in _decos.Values)
		{
			value2.Dispose();
		}
		_decos.Clear();
	}
}
