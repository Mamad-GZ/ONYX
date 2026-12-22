using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Drawing.Text;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using ONYX.App.Forms.Theme;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services.Lighting;

public static class LcdFrameRenderer
{
	private sealed record Look(Color Bg, Color Glow, Color Track, Color Text, Color Muted)
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GQj());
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
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GQK());
			builder.Append(Bg.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GQk());
			builder.Append(Glow.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GQL());
			builder.Append(Track.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eoW());
			builder.Append(Text.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GQl());
			builder.Append(Muted.ToString());
			return true;
		}
	}

	public const int Side = 480;

	public const float SafeR = 228f;

	private static readonly object Gate = new object();

	private static readonly Color Violet = Color.FromArgb(111, 75, 255);

	private static readonly Color Cyan = Color.FromArgb(111, 208, 255);

	private static readonly Color Gold = Color.FromArgb(254, 200, 41);

	private static readonly Color Red = Color.FromArgb(255, 77, 94);

	private static readonly Look Dark = new Look(Color.FromArgb(7, 8, 12), Color.FromArgb(46, 103, 52, 255), Color.FromArgb(30, 34, 48), Color.FromArgb(245, 246, 250), Color.FromArgb(140, 146, 166));

	private static readonly Look Light = new Look(Color.FromArgb(244, 245, 248), Color.FromArgb(34, 103, 52, 255), Color.FromArgb(218, 222, 232), Color.FromArgb(16, 18, 28), Color.FromArgb(104, 110, 130));

	public static byte[] Render(IReadOnlyList<RgbLcdSysCatalog.Shown> items, int theme)
	{
		lock (Gate)
		{
			using Bitmap bitmap = new Bitmap(480, 480, PixelFormat.Format24bppRgb);
			using (Graphics g = Graphics.FromImage(bitmap))
			{
				Draw(g, items, (theme == 0) ? Light : Dark);
			}
			return Jpeg(bitmap);
		}
	}

	public static byte[] Blank()
	{
		lock (Gate)
		{
			using Bitmap bitmap = new Bitmap(480, 480, PixelFormat.Format24bppRgb);
			using (Graphics graphics = Graphics.FromImage(bitmap))
			{
				graphics.Clear(Color.Black);
			}
			return Jpeg(bitmap);
		}
	}

	private static byte[] Jpeg(Bitmap bmp)
	{
		ImageCodecInfo encoder = ImageCodecInfo.GetImageEncoders().First((ImageCodecInfo c) => c.FormatID == ImageFormat.Jpeg.Guid);
		long[] array = new long[3] { 88L, 75L, 60L };
		foreach (long value in array)
		{
			using MemoryStream memoryStream = new MemoryStream();
			using EncoderParameters encoderParameters = new EncoderParameters(1);
			encoderParameters.Param[0] = new EncoderParameter(System.Drawing.Imaging.Encoder.Quality, value);
			bmp.Save(memoryStream, encoder, encoderParameters);
			if (memoryStream.Length <= 153600)
			{
				return memoryStream.ToArray();
			}
		}
		throw new InvalidOperationException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EWd());
	}

	private static void Draw(Graphics g, IReadOnlyList<RgbLcdSysCatalog.Shown> items, Look k)
	{
		g.SmoothingMode = SmoothingMode.AntiAlias;
		g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
		g.Clear(k.Bg);
		using (GraphicsPath graphicsPath = new GraphicsPath())
		{
			graphicsPath.AddEllipse(40f, 40f, 400f, 400f);
			PathGradientBrush pathGradientBrush = new PathGradientBrush(graphicsPath);
			pathGradientBrush.CenterColor = k.Glow;
			pathGradientBrush.SurroundColors = new Color[1] { Color.FromArgb(0, k.Glow) };
			using PathGradientBrush brush = pathGradientBrush;
			g.FillEllipse(brush, 40f, 40f, 400f, 400f);
		}
		switch (items.Count)
		{
		case 1:
			Ring(g, k, items[0], 240f, 240f, 168f, 22f, 1f);
			break;
		case 2:
			Bar(g, k, items[0], 240f, 150f);
			Bar(g, k, items[1], 240f, 322f);
			break;
		case 3:
			Ring(g, k, items[0], 240f, 146f, 92f, 14f, 0.62f);
			Ring(g, k, items[1], 150f, 330f, 74f, 12f, 0.5f);
			Ring(g, k, items[2], 330f, 330f, 74f, 12f, 0.5f);
			break;
		default:
			Ring(g, k, items[0], 152f, 152f, 76f, 12f, 0.5f);
			Ring(g, k, items[1], 328f, 152f, 76f, 12f, 0.5f);
			Ring(g, k, items[2], 152f, 328f, 76f, 12f, 0.5f);
			Ring(g, k, items[3], 328f, 328f, 76f, 12f, 0.5f);
			break;
		case 0:
			break;
		}
	}

	private static Color Tone(RgbLcdSysCatalog.Shown s)
	{
		if (!(s.Unit != _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dFl()))
		{
			float? num = s.Num;
			if (num.HasValue)
			{
				float valueOrDefault = num.GetValueOrDefault();
				if (!(valueOrDefault < 60f))
				{
					if (!(valueOrDefault < 80f))
					{
						return Red;
					}
					return Gold;
				}
				return Cyan;
			}
		}
		return Violet;
	}

	private static Font F(float px, GcWeight w)
	{
		return GcFonts.Latin(px * 0.75f, w);
	}

	private static void Center(Graphics g, string text, Font f, Color col, float x, float y)
	{
		using SolidBrush brush = new SolidBrush(col);
		SizeF sizeF = g.MeasureString(text, f, PointF.Empty, StringFormat.GenericTypographic);
		g.DrawString(text, f, brush, x - sizeF.Width / 2f, y - sizeF.Height / 2f, StringFormat.GenericTypographic);
	}

	private static void Ring(Graphics g, Look k, RgbLcdSysCatalog.Shown s, float cx, float cy, float r, float stroke, float scale)
	{
		RectangleF rect = new RectangleF(cx - r, cy - r, 2f * r, 2f * r);
		using (Pen pen = new Pen(k.Track, stroke)
		{
			StartCap = LineCap.Round,
			EndCap = LineCap.Round
		})
		{
			g.DrawArc(pen, rect, 135f, 270f);
		}
		float? frac = s.Frac;
		if (frac.HasValue)
		{
			float valueOrDefault = frac.GetValueOrDefault();
			if (valueOrDefault > 0.004f)
			{
				using Pen pen2 = new Pen(Tone(s), stroke)
				{
					StartCap = LineCap.Round,
					EndCap = LineCap.Round
				};
				g.DrawArc(pen2, rect, 135f, 270f * Math.Min(1f, valueOrDefault));
			}
		}
		using Font f2 = F(92f * scale, GcWeight.DemiBold);
		using Font f3 = F(Math.Max(26f * scale, 17f), GcWeight.Medium);
		using Font f = F(Math.Max(24f * scale, 17f), GcWeight.Bold);
		Center(g, s.Label, f, k.Muted, cx, cy - r * 0.42f);
		Center(g, s.Text, f2, k.Text, cx, cy + r * 0.04f);
		Center(g, s.Unit, f3, k.Muted, cx, cy + r * 0.46f);
	}

	private static void Bar(Graphics g, Look k, RgbLcdSysCatalog.Shown s, float cx, float cy)
	{
		using Font f = F(22f, GcWeight.Bold);
		using Font font = F(74f, GcWeight.DemiBold);
		using Font font2 = F(26f, GcWeight.Medium);
		Center(g, s.Label, f, k.Muted, cx, cy - 62f);
		SizeF sizeF = g.MeasureString(s.Text, font, PointF.Empty, StringFormat.GenericTypographic);
		SizeF sizeF2 = g.MeasureString(s.Unit, font2, PointF.Empty, StringFormat.GenericTypographic);
		float num = cx - (sizeF.Width + 8f + sizeF2.Width) / 2f;
		using (SolidBrush brush = new SolidBrush(k.Text))
		{
			g.DrawString(s.Text, font, brush, num, cy - sizeF.Height / 2f - 6f, StringFormat.GenericTypographic);
		}
		using (SolidBrush brush2 = new SolidBrush(k.Muted))
		{
			g.DrawString(s.Unit, font2, brush2, num + sizeF.Width + 8f, cy + sizeF.Height / 2f - sizeF2.Height - 14f, StringFormat.GenericTypographic);
		}
		float num2 = cy + 52f;
		using (Pen pen = new Pen(k.Track, 10f)
		{
			StartCap = LineCap.Round,
			EndCap = LineCap.Round
		})
		{
			g.DrawLine(pen, cx - 150f, num2, cx + 150f, num2);
		}
		float? frac = s.Frac;
		if (!frac.HasValue)
		{
			return;
		}
		float valueOrDefault = frac.GetValueOrDefault();
		if (!(valueOrDefault > 0.004f))
		{
			return;
		}
		using Pen pen2 = new Pen(Tone(s), 10f)
		{
			StartCap = LineCap.Round,
			EndCap = LineCap.Round
		};
		g.DrawLine(pen2, cx - 150f, num2, cx - 150f + 300f * Math.Min(1f, valueOrDefault), num2);
	}

	internal static string Num(float? v, int decimals)
	{
		if (v.HasValue)
		{
			float valueOrDefault = v.GetValueOrDefault();
			if (!float.IsNaN(valueOrDefault) && !float.IsInfinity(valueOrDefault))
			{
				return valueOrDefault.ToString((decimals == 0) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs() : (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EWE() + new string('0', decimals)), CultureInfo.InvariantCulture);
			}
		}
		return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Nf();
	}
}
