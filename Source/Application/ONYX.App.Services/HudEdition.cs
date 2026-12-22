using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text;
using ONYX.App.Forms.Theme;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services;

internal sealed record HudEdition(string Id, string Name, Color Accent, string LogoFile, int MeterStep, string? WordmarkFile = null)
{
	internal bool FullColor { get; init; }

	private bool Branded
	{
		get
		{
			string id = Id;
			if (id == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BHo() || id == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BHP() || id == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.La())
			{
				return true;
			}
			return false;
		}
	}

	internal const int HeaderHeight = 25;

	internal const int StripInset = 33;

	private static readonly Dictionary<string, Bitmap> WhiteLogos = new Dictionary<string, Bitmap>(StringComparer.Ordinal);

	private static readonly Dictionary<(Bitmap Source, int Width, int Height), Bitmap> MsiPrefiltered = new Dictionary<(Bitmap, int, int), Bitmap>();

	private static void DrawOnyxLogo(Graphics g, RectangleF bounds, Color color)
	{
		GraphicsState gstate = g.Save();
		try
		{
			g.TranslateTransform(bounds.Left, bounds.Top);
			g.ScaleTransform(bounds.Width / 24f, bounds.Height / 24f);
			g.SmoothingMode = SmoothingMode.AntiAlias;
			SolidBrush brush = new SolidBrush(color);
			try
			{
				Feather(4f, 10f, 9f, -16f);
				Feather(10f, 5f, 14f, 0f);
				Feather(16f, 10f, 9f, 16f);
			}
			finally
			{
				if (brush != null)
				{
					((IDisposable)brush).Dispose();
				}
			}
			void Feather(float x, float y, float height, float angle)
			{
				using GraphicsPath graphicsPath = GcDraw.RoundedRectF(new RectangleF(-2f, 0f - height, 4f, height), 2f);
				using Matrix matrix = new Matrix();
				matrix.Translate(x + 2f, y + height);
				matrix.Rotate(angle);
				graphicsPath.Transform(matrix);
				g.FillPath(brush, graphicsPath);
			}
		}
		finally
		{
			g.Restore(gstate);
		}
	}

	private static Bitmap PrefilterMsiLogo(Graphics g, Bitmap source, RectangleF bounds)
	{
		PointF[] array = new PointF[3]
		{
			new PointF(bounds.Left, bounds.Top),
			new PointF(bounds.Right, bounds.Top),
			new PointF(bounds.Left, bounds.Bottom)
		};
		g.TransformPoints(CoordinateSpace.Device, CoordinateSpace.World, array);
		int num = Math.Max(1, (int)Math.Ceiling(2f * Distance(array[0], array[1])));
		int num2 = Math.Max(1, (int)Math.Ceiling(2f * Distance(array[0], array[2])));
		if (num >= source.Width || num2 >= source.Height)
		{
			return source;
		}
		(Bitmap, int, int) key = (source, num, num2);
		if (MsiPrefiltered.TryGetValue(key, out var value))
		{
			return value;
		}
		if (MsiPrefiltered.Count >= 64)
		{
			foreach (Bitmap value2 in MsiPrefiltered.Values)
			{
				value2.Dispose();
			}
			MsiPrefiltered.Clear();
		}
		Bitmap bitmap = new Bitmap(num, num2, PixelFormat.Format32bppPArgb);
		using (Graphics graphics = Graphics.FromImage(bitmap))
		{
			using ImageAttributes imageAttributes = new ImageAttributes();
			graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
			graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;
			imageAttributes.SetWrapMode(WrapMode.TileFlipXY);
			graphics.DrawImage(source, new Rectangle(0, 0, num, num2), 0, 0, source.Width, source.Height, GraphicsUnit.Pixel, imageAttributes);
		}
		MsiPrefiltered.Add(key, bitmap);
		return bitmap;
		static float Distance(PointF a, PointF b)
		{
			return MathF.Sqrt((a.X - b.X) * (a.X - b.X) + (a.Y - b.Y) * (a.Y - b.Y));
		}
	}

	internal static Bitmap Logo(string file, bool fullColor = false)
	{
		//Discarded unreachable code: IL_005a
		lock (WhiteLogos)
		{
			string key = (fullColor ? (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dwg() + file) : file);
			if (WhiteLogos.TryGetValue(key, out var value))
			{
				return value;
			}
			using Stream stream = typeof(HudEdition).Assembly.GetManifestResourceStream(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dwH() + file) ?? throw new InvalidOperationException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dwh() + file);
			using Image image = Image.FromStream(stream);
			if (fullColor)
			{
				Bitmap bitmap = new Bitmap(image.Width, image.Height, PixelFormat.Format32bppPArgb);
				using Graphics graphics = Graphics.FromImage(bitmap);
				graphics.DrawImage(image, new Rectangle(0, 0, bitmap.Width, bitmap.Height));
				WhiteLogos.Add(key, bitmap);
				return bitmap;
			}
			Bitmap bitmap2 = new Bitmap(image.Width, image.Height, PixelFormat.Format32bppPArgb);
			using (Graphics graphics2 = Graphics.FromImage(bitmap2))
			{
				using ImageAttributes imageAttributes = new ImageAttributes();
				imageAttributes.SetColorMatrix(new ColorMatrix(new float[5][]
				{
					new float[5],
					new float[5],
					new float[5],
					new float[5] { 0f, 0f, 0f, 1f, 0f },
					new float[5] { 1f, 1f, 1f, 0f, 1f }
				}));
				graphics2.DrawImage(image, new Rectangle(0, 0, bitmap2.Width, bitmap2.Height), 0, 0, image.Width, image.Height, GraphicsUnit.Pixel, imageAttributes);
			}
			WhiteLogos.Add(file, bitmap2);
			return bitmap2;
		}
	}

	internal static GraphicsPath Frame(RectangleF r)
	{
		GraphicsPath graphicsPath = new GraphicsPath();
		graphicsPath.AddPolygon(new PointF[6]
		{
			new PointF(r.Left, r.Top),
			new PointF(r.Right - 9.5f, r.Top),
			new PointF(r.Right, r.Top + 9.5f),
			new PointF(r.Right, r.Bottom),
			new PointF(r.Left + 9.5f, r.Bottom),
			new PointF(r.Left, r.Bottom - 9.5f)
		});
		return graphicsPath;
	}

	internal void DrawBackground(Graphics g, HudPreset palette, int w, int h, int padH, int alpha, Action<string, RectangleF>? part = null)
	{
		part?.Invoke(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bDs(), new RectangleF(0f, 0f, w, h));
		part?.Invoke(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oC(), new RectangleF(0f, 0f, w, 3f));
		part?.Invoke(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oC(), new RectangleF(0f, h - 3, w, 3f));
		part?.Invoke(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oC(), new RectangleF(0f, 0f, 3f, h));
		part?.Invoke(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oC(), new RectangleF(w - 3, 0f, 3f, h));
		float num = (Branded ? 1f : 0.5f);
		using GraphicsPath path = Frame(new RectangleF(num, num, (float)w - 2f * num, (float)h - 2f * num));
		using SolidBrush brush = new SolidBrush(Color.FromArgb(alpha, palette.Bg));
		using Pen pen = new Pen(Color.FromArgb(alpha, palette.FrameInk.Value), Branded ? 1.5f : 1f);
		g.FillPath(brush, path);
		g.DrawPath(pen, path);
		using Pen pen2 = new Pen(Color.FromArgb(alpha, Accent), Branded ? 2f : 1.5f)
		{
			LineJoin = LineJoin.Miter
		};
		int num2 = Math.Min(42, w - 26);
		part?.Invoke(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dwI(), new RectangleF(padH, 0f, num2 + (Branded ? 5 : 4), 5f));
		part?.Invoke(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dwI(), new RectangleF(0f, h - 13, 23f, 13f));
		part?.Invoke(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dwI(), new RectangleF(w - 23, 0f, 23f, 13f));
		if (Branded)
		{
			int num3 = padH + num2 + ((Id == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BHP()) ? 3 : 0);
			int num4 = padH + num2 + ((Id == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BHo()) ? 4 : 0);
			g.DrawLines(pen2, new PointF[3]
			{
				new PointF(padH, num),
				new PointF(num3, num),
				new PointF(num4, num + 3f)
			});
		}
		else
		{
			g.DrawLine(pen2, padH, 0.5f, padH + num2, 0.5f);
			g.DrawLine(pen2, padH + num2, 0.5f, padH + num2 + 4, 3.5f);
		}
		using Pen pen3 = new Pen(Color.FromArgb(Branded ? alpha : ((int)Math.Round((double)alpha * 0.65)), Accent), Branded ? 2f : 1f)
		{
			LineJoin = LineJoin.Miter
		};
		float num5 = num + 9.5f;
		g.DrawLines(pen3, new PointF[4]
		{
			new PointF(num, h - 13),
			new PointF(num, (float)h - num5),
			new PointF(num5, (float)h - num),
			new PointF(23f, (float)h - num)
		});
		g.DrawLines(pen3, new PointF[4]
		{
			new PointF(w - 23, num),
			new PointF((float)w - num5, num),
			new PointF((float)w - num, num5),
			new PointF((float)w - num, 13f)
		});
	}

	internal void DrawForeground(Graphics g, HudPreset palette, int w, int h, int layout, int padH, Action<string, RectangleF>? part = null)
	{
		Action<string, RectangleF> part2 = part;
		using (SolidBrush solidBrush = new SolidBrush(palette.RuleInk ?? Color.FromArgb(36, Color.White)))
		{
			if (layout == 2)
			{
				int num = 22;
				if (FullColor)
				{
					AuthenticImageAt(LogoFile, (float)(33 - num) / 2f, (float)(h - num) / 2f, num, num);
				}
				else
				{
					ImageAt(LogoFile, (float)(33 - num) / 2f, (float)(h - num) / 2f, num, num);
				}
				part2?.Invoke(FullColor ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oC() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bDr(), new RectangleF(30f, 5f, 4f, Math.Max(1, h - 10)));
				using SolidBrush brush = new SolidBrush(palette.LogoDividerInk ?? solidBrush.Color);
				g.FillRectangle(brush, Branded ? 31.75f : 32f, 5f, Branded ? 1.5f : 1f, Math.Max(1, h - 10));
				return;
			}
			if (FullColor)
			{
				AuthenticImageAt(WordmarkFile ?? LogoFile, padH, 3.5f, 77.1f, 18f);
				part2?.Invoke(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oC(), new RectangleF(padH, 22f, w - 2 * padH, 4f));
				g.FillRectangle(solidBrush, padH, 24, w - 2 * padH, 1);
				int num2 = w - padH - 20;
				part2?.Invoke(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dwI(), new RectangleF(num2 - 1, 10f, 22f, 5f));
				using SolidBrush brush2 = new SolidBrush(Accent);
				g.FillRectangle(brush2, num2, 12, 8, 1);
				g.FillRectangle(brush2, num2 + 12, 12, 8, 1);
				return;
			}
			int num3 = ((Id == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BHo()) ? 23 : ((!(Id == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fa())) ? ((Id == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.La()) ? 19 : 17) : 22));
			ImageAt(LogoFile, padH, (float)(25 - num3) / 2f, num3, num3);
			if (WordmarkFile != null)
			{
				ImageAt(WordmarkFile, padH + 25, 7.25f, 35f, 10.5f);
			}
			else
			{
				using Font font = GcFonts.Latin(7.5f, GcWeight.Bold);
				using StringFormat format = new StringFormat(StringFormat.GenericTypographic)
				{
					FormatFlags = (StringFormatFlags.NoWrap | StringFormatFlags.NoClip)
				};
				float num4 = font.GetHeight(g) * (float)font.FontFamily.GetCellAscent(font.Style) / (float)font.FontFamily.GetLineSpacing(font.Style);
				using GraphicsPath graphicsPath = new GraphicsPath();
				graphicsPath.AddString(Name, font.FontFamily, (int)font.Style, 10f, new PointF(padH + num3 + 6, 16.5f - num4), format);
				using SolidBrush brush3 = new SolidBrush(palette.LogoInk ?? HudPalette.For(palette.Id).Value);
				g.FillPath(brush3, graphicsPath);
				part2?.Invoke(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bDh(), graphicsPath.GetBounds());
			}
			part2?.Invoke(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oC(), new RectangleF(padH, 22f, w - 2 * padH, 4f));
			g.FillRectangle(solidBrush, padH, Branded ? 23.75f : 24f, w - 2 * padH, Branded ? 1.5f : 1f);
			int num5 = w - padH - 19;
			part2?.Invoke(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dwI(), new RectangleF(num5 - 2, 8f, 24f, 10f));
			using Pen pen = new Pen(Accent, (Branded || Id == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fa()) ? 2f : 1.4f)
			{
				LineJoin = LineJoin.Miter
			};
			if (Id == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BHP())
			{
				for (int i = 0; i < 3; i++)
				{
					g.DrawLine(pen, num5 + 7 * i, 15, num5 + 7 * i + 4, 10);
				}
				return;
			}
			string id = Id;
			if (id == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BHo() || ((id == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fa()) ? true : false))
			{
				g.DrawLines(pen, new PointF[3]
				{
					new PointF(num5, 11f),
					new PointF(num5 + 14, 11f),
					new PointF(num5 + 18, 15f)
				});
			}
			else
			{
				g.DrawLine(pen, num5, 12.5f, num5 + 19, 12.5f);
				g.DrawLine(pen, num5, 10.5f, num5, 14.5f);
				g.DrawLine(pen, num5 + 19, 10.5f, num5 + 19, 14.5f);
			}
		}
		void AuthenticImageAt(string file, float x, float y, float width, float height)
		{
			Bitmap bitmap = Logo(file, fullColor: true);
			float num6 = Math.Min(width / (float)bitmap.Width, height / (float)bitmap.Height);
			RectangleF bounds2 = new RectangleF(x + (width - (float)bitmap.Width * num6) / 2f, y + (height - (float)bitmap.Height * num6) / 2f, (float)bitmap.Width * num6, (float)bitmap.Height * num6);
			PaintLogo(bitmap, bounds2);
		}
		void ImageAt(string file, float x, float y, float width, float height)
		{
			part2?.Invoke(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bDh(), new RectangleF(x, y, width, height));
			Color color = palette.LogoInk ?? Color.White;
			if (color.ToArgb() != Color.White.ToArgb())
			{
				using (ImageAttributes imageAttributes = new ImageAttributes())
				{
					imageAttributes.SetColorMatrix(new ColorMatrix(new float[5][]
					{
						new float[5],
						new float[5],
						new float[5],
						new float[5] { 0f, 0f, 0f, 1f, 0f },
						new float[5]
						{
							(float)(int)color.R / 255f,
							(float)(int)color.G / 255f,
							(float)(int)color.B / 255f,
							0f,
							1f
						}
					}));
					Bitmap logo2 = Logo(file);
					PaintLogo(logo2, new RectangleF(x, y, width, height), imageAttributes);
					return;
				}
			}
			PaintLogo(Logo(file), new RectangleF(x, y, width, height));
		}
		void PaintLogo(Bitmap logo, RectangleF bounds, ImageAttributes? attributes = null)
		{
			ImageAttributes attributes2 = attributes;
			GraphicsState gstate = g.Save();
			try
			{
				g.InterpolationMode = ((Id == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.La()) ? InterpolationMode.Bicubic : InterpolationMode.HighQualityBicubic);
				g.PixelOffsetMode = PixelOffsetMode.HighQuality;
				if (Id == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.La())
				{
					lock (WhiteLogos)
					{
						Draw(PrefilterMsiLogo(g, logo, bounds));
						return;
					}
				}
				Draw(logo);
			}
			finally
			{
				g.Restore(gstate);
			}
			void Draw(Bitmap image)
			{
				g.DrawImage(image, new PointF[3]
				{
					new PointF(bounds.Left, bounds.Top),
					new PointF(bounds.Right, bounds.Top),
					new PointF(bounds.Left, bounds.Bottom)
				}, new RectangleF(0f, 0f, image.Width, image.Height), GraphicsUnit.Pixel, attributes2);
			}
		}
	}

	internal static void FillMeter(Graphics g, RectangleF r, Color color, float step)
	{
		GraphicsState gstate = g.Save();
		try
		{
			using GraphicsPath path = GcDraw.RoundedRectF(r, 1.5f);
			g.SetClip(path, CombineMode.Intersect);
			using SolidBrush brush = new SolidBrush(color);
			for (float num = r.Left; num < r.Right; num += step)
			{
				if (step == 6f)
				{
					g.FillRectangle(brush, num, r.Top, 4f, r.Height);
					continue;
				}
				g.FillPolygon(brush, new PointF[4]
				{
					new PointF(num + 2f, r.Top),
					new PointF(num + step, r.Top),
					new PointF(num + step - 2f, r.Bottom),
					new PointF(num, r.Bottom)
				});
			}
		}
		finally
		{
			g.Restore(gstate);
		}
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dwi());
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
		RuntimeHelpers.EnsureSufficientExecutionStack();
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fQ());
		builder.Append((object?)Id);
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cK());
		builder.Append((object?)Name);
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dwJ());
		builder.Append(Accent.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dwj());
		builder.Append((object?)LogoFile);
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dwK());
		builder.Append(MeterStep.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dwk());
		builder.Append((object?)WordmarkFile);
		return true;
	}

	[CompilerGenerated]
	private HudEdition(HudEdition original)
	{
		Id = original.Id;
		Name = original.Name;
		Accent = original.Accent;
		LogoFile = original.LogoFile;
		MeterStep = original.MeterStep;
		WordmarkFile = original.WordmarkFile;
		FullColor = original.FullColor;
	}
}
