using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Drawing.Text;
using System.Globalization;
using System.IO;
using System.Linq;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services.Lighting;

public static class TlLcdFrameRenderer
{
	public const int Side = 400;

	public const int MaxJpegBytes = 65535;

	private static readonly object Gate = new object();

	private static readonly ImageCodecInfo Codec = ImageCodecInfo.GetImageEncoders().First((ImageCodecInfo c) => c.FormatID == ImageFormat.Jpeg.Guid);

	private static PrivateFontCollection? _captionFonts;

	private static FontFamily? _captionFamily;

	private static bool _captionFontLoaded;

	public static TlLcdSensorPreview Describe(LcdSensors sensors, TlLcdSettings settings, float? rpm = null)
	{
		TlLcdSettings cfg = TlLcdSettings.Clean(settings);
		RgbLcdSysCatalog.FrameSpec frameSpec = ((cfg.Metric == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EYF()) ? null : RgbLcdSysCatalog.Frames.First((RgbLcdSysCatalog.FrameSpec f) => f.Key == cfg.Metric));
		float? num = ((cfg.Metric == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EYF()) ? rpm : frameSpec.Num(sensors));
		if (num.HasValue)
		{
			float valueOrDefault = num.GetValueOrDefault();
			if (!float.IsFinite(valueOrDefault) || valueOrDefault < 0f)
			{
				num = null;
			}
		}
		string fallback = frameSpec?.Label ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eyb();
		string text = frameSpec?.Unit ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EXV();
		float num2 = ((!num.HasValue) ? 0f : Math.Clamp(num.GetValueOrDefault() / (frameSpec?.Max ?? 3000f), 0f, 1f));
		float fraction = num2;
		if (text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dFl() && cfg.TemperatureUnit == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lQ())
		{
			num = num * 1.8f + 32f;
			text = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EyC();
			if (num.HasValue && !float.IsFinite(num.GetValueOrDefault()))
			{
				num = null;
				fraction = 0f;
			}
		}
		string text3;
		if (num.HasValue)
		{
			float valueOrDefault2 = num.GetValueOrDefault();
			string text2 = ((!(Math.Abs(valueOrDefault2) > 999999f)) ? (((object)frameSpec != null && frameSpec.Decimals > 0) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.akE() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs()) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eyc());
			text3 = valueOrDefault2.ToString(text2, CultureInfo.InvariantCulture);
		}
		else
		{
			text3 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Nf();
		}
		string value = text3;
		(string, string) tuple = SensorLabels(cfg.Metric, fallback);
		return new TlLcdSensorPreview
		{
			Metric = cfg.Metric,
			Label = tuple.Item1,
			Caption = tuple.Item2,
			Value = value,
			Unit = text,
			Fraction = fraction
		};
	}

	public static byte[] Render(LcdSensors sensors, TlLcdSettings settings, float? rpm = null)
	{
		return RenderComposite(sensors, settings, null, rpm);
	}

	private static void DrawLegacySensor(Graphics g, TlLcdSettings cfg, TlLcdSensorPreview sample)
	{
		string label = sample.Label;
		string value = sample.Value;
		string unit = sample.Unit;
		float fraction = sample.Fraction;
		Color color = ColorTranslator.FromHtml(cfg.Color);
		Color color2 = ColorTranslator.FromHtml(cfg.TextColor);
		using Pen pen = new Pen(Color.FromArgb(42, color), 2f);
		g.DrawEllipse(pen, 12, 12, 376, 376);
		if (cfg.Theme == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EyD())
		{
			Text(g, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dXP(), 15f, Color.FromArgb(170, color2), 56f);
			Text(g, label, 20f, color2, 143f);
			using Pen pen2 = new Pen(Color.FromArgb(44, 38, 59), 14f)
			{
				StartCap = LineCap.Round,
				EndCap = LineCap.Round
			};
			using Pen pen3 = new Pen(color, 14f)
			{
				StartCap = LineCap.Round,
				EndCap = LineCap.Round
			};
			g.DrawArc(pen2, 52, 80, 296, 296, 180, 180);
			if (fraction > 0f)
			{
				g.DrawArc(pen3, 52f, 80f, 296f, 296f, 180f, fraction * 180f);
			}
			for (int i = 0; i <= 10; i++)
			{
				double angle = Math.PI + (double)i * Math.PI / 10.0;
				using Pen pen4 = new Pen(Color.FromArgb(100, color2), (i % 5 != 0) ? 1 : 3);
				g.DrawLine(pen4, Point(200f, 228f, 125f, angle), Point(200f, 228f, 134f, angle));
			}
			if (sample.Value != _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Nf())
			{
				using Pen pen5 = new Pen(color, 4f)
				{
					EndCap = LineCap.Round
				};
				g.DrawLine(pen5, new PointF(200f, 228f), Point(200f, 228f, 105f, Math.PI + (double)fraction * Math.PI));
			}
			using SolidBrush brush = new SolidBrush(color2);
			g.FillEllipse(brush, 194, 222, 12, 12);
			Text(g, value, 62f, color2, 286f, bold: true);
			Text(g, unit, 22f, Color.FromArgb(210, color2), 332f);
			return;
		}
		if (cfg.Theme == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eyd())
		{
			using Pen pen6 = new Pen(Color.FromArgb(44, 38, 59), 14f)
			{
				StartCap = LineCap.Round,
				EndCap = LineCap.Round
			};
			using Pen pen7 = new Pen(color, 14f)
			{
				StartCap = LineCap.Round,
				EndCap = LineCap.Round
			};
			g.DrawArc(pen6, 41, 41, 318, 318, 135, 270);
			if (fraction > 0f)
			{
				g.DrawArc(pen7, 41f, 41f, 318f, 318f, 135f, fraction * 270f);
			}
		}
		Text(g, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dXP(), 17f, Color.FromArgb(170, color2), 78f);
		Text(g, label, 20f, Color.FromArgb(220, color2), 120f);
		Text(g, value, 76f, color2, 200f, bold: true);
		Text(g, unit, 24f, Color.FromArgb(220, color2), 253f);
		if (cfg.Theme == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EyE())
		{
			using Pen pen8 = new Pen(Color.FromArgb(44, 38, 59), 12f)
			{
				StartCap = LineCap.Round,
				EndCap = LineCap.Round
			};
			g.DrawLine(pen8, 100, 296, 300, 296);
			if (fraction > 0f)
			{
				using Pen pen9 = new Pen(color, 12f)
				{
					StartCap = LineCap.Round,
					EndCap = LineCap.Round
				};
				g.DrawLine(pen9, 100f, 296f, 100f + fraction * 200f, 296f);
			}
		}
		else if (cfg.Theme == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eye())
		{
			using SolidBrush brush2 = new SolidBrush(color);
			g.FillRectangle(brush2, 176, 286, 48, 4);
		}
		Text(g, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EyF(), 10f, Color.FromArgb(145, color2), (cfg.Theme == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EyE()) ? 328 : 311);
	}

	public static byte[] RenderComposite(LcdSensors sensors, TlLcdSettings settings, byte[]? background, float? rpm = null)
	{
		TlLcdSettings tlLcdSettings = TlLcdSettings.Clean(settings);
		TlLcdSensorPreview sample = Describe(sensors, tlLcdSettings, rpm);
		lock (Gate)
		{
			using Bitmap bitmap = new Bitmap(400, 400, PixelFormat.Format24bppRgb);
			using (Graphics graphics = Graphics.FromImage(bitmap))
			{
				graphics.Clear(Color.Black);
				graphics.SmoothingMode = SmoothingMode.AntiAlias;
				graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
				graphics.TextRenderingHint = TextRenderingHint.AntiAlias;
				if (background != null && background.Length != 0)
				{
					using MemoryStream stream = new MemoryStream(background, writable: false);
					using Image image = Image.FromStream(stream, useEmbeddedColorManagement: false, validateImageData: true);
					if (image.Width != 400 || image.Height != 400)
					{
						throw new InvalidOperationException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mw());
					}
					graphics.DrawImage(image, 0, 0, 400, 400);
				}
				if (tlLcdSettings.BackgroundDim > 0)
				{
					using SolidBrush brush = new SolidBrush(Color.FromArgb((int)Math.Round((double)tlLcdSettings.BackgroundDim * 2.55), Color.Black));
					graphics.FillRectangle(brush, 0, 0, 400, 400);
				}
				string theme = tlLcdSettings.Theme;
				if (theme == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eyd() || ((theme == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EyD()) ? true : false))
				{
					DrawLegacySensor(graphics, tlLcdSettings, sample);
				}
				else
				{
					DrawSystemText(graphics, tlLcdSettings, sample);
				}
			}
			return Encode(bitmap);
		}
	}

	private static void DrawSystemText(Graphics g, TlLcdSettings cfg, TlLcdSensorPreview sample)
	{
		Color color = ColorTranslator.FromHtml(cfg.TextColor);
		using Font font = new Font(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eyf(), 100f, FontStyle.Bold, GraphicsUnit.Pixel);
		using Font font2 = new Font(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eyf(), 36f, FontStyle.Regular, GraphicsUnit.Pixel);
		using Font font3 = new Font(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eyf(), 19.2f, FontStyle.Bold, GraphicsUnit.Pixel);
		using StringFormat stringFormat = (StringFormat)StringFormat.GenericTypographic.Clone();
		stringFormat.FormatFlags |= StringFormatFlags.MeasureTrailingSpaces;
		float width = g.MeasureString(sample.Value, font, PointF.Empty, stringFormat).Width;
		float width2 = g.MeasureString(sample.Unit, font2, PointF.Empty, stringFormat).Width;
		float num = SpacedWidth(g, sample.Label, font3, 0.8f);
		float num2 = width + 4.8f + width2;
		float num3 = Math.Max(num, num2);
		float num4 = font3.Size * 1.25f;
		bool flag = cfg.Theme == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EyE();
		float num5 = num4 + 5.6f + 110f + (flag ? 22f : 0f);
		float num6 = (float)(396.0 / Math.Sqrt(num3 * num3 + num5 * num5) * (double)cfg.FontSize / 100.0);
		float halfWidth = num3 * num6 / 2f;
		float halfHeight = num5 * num6 / 2f;
		float dx = (float)(cfg.TextX * 4.0 - 200.0);
		float dy = (float)(cfg.TextY * 4.0 - 200.0);
		float num7 = 0f;
		float num8 = 1f;
		if (!Fits(1f))
		{
			for (int i = 0; i < 14; i++)
			{
				float num9 = (num7 + num8) / 2f;
				if (Fits(num9))
				{
					num7 = num9;
				}
				else
				{
					num8 = num9;
				}
			}
			dx *= num7;
			dy *= num7;
		}
		GraphicsState gstate = g.Save();
		g.TranslateTransform(200f + dx - halfWidth, 200f + dy - halfHeight);
		g.ScaleTransform(num6, num6);
		SpacedTextAt(g, sample.Label, font3, color, (num3 - num) / 2f, 0f, 0.8f);
		float num10 = num4 + 5.6f;
		float num11 = (num3 - num2) / 2f;
		using (SolidBrush brush = new SolidBrush(color))
		{
			g.DrawString(sample.Value, font, brush, new PointF(num11, num10), stringFormat);
			g.DrawString(sample.Unit, font2, brush, new PointF(num11 + width + 4.8f, num10 + Ascent(font) - Ascent(font2)), stringFormat);
			if (flag)
			{
				num10 += 121.6f;
				using SolidBrush brush2 = new SolidBrush(Color.FromArgb(46, color));
				g.FillRectangle(brush2, 0f, num10, num3, 10.4f);
				if (sample.Fraction > 0f)
				{
					g.FillRectangle(brush, 0f, num10, num3 * sample.Fraction, 10.4f);
				}
			}
			g.Restore(gstate);
		}
		bool Fits(float fraction)
		{
			return MathF.Sqrt(MathF.Pow(MathF.Abs(dx) * fraction + halfWidth, 2f) + MathF.Pow(MathF.Abs(dy) * fraction + halfHeight, 2f)) <= 198f;
		}
	}

	public static byte[] Solid(string color)
	{
		string textColor = TlLcdSettings.Clean(new TlLcdSettings
		{
			TextColor = color
		}).TextColor;
		lock (Gate)
		{
			using Bitmap bitmap = new Bitmap(400, 400, PixelFormat.Format24bppRgb);
			using (Graphics graphics = Graphics.FromImage(bitmap))
			{
				graphics.Clear(ColorTranslator.FromHtml(textColor));
			}
			return Encode(bitmap);
		}
	}

	public static byte[] Number(int number)
	{
		if (number < 1 || number > 9999)
		{
			throw new ArgumentOutOfRangeException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eye());
		}
		lock (Gate)
		{
			using Bitmap bitmap = new Bitmap(400, 400, PixelFormat.Format24bppRgb);
			using (Graphics graphics = Graphics.FromImage(bitmap))
			{
				graphics.Clear(Color.FromArgb(9, 8, 16));
				graphics.SmoothingMode = SmoothingMode.AntiAlias;
				graphics.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
				using Pen pen = new Pen(Color.FromArgb(184, 155, 255), 7f);
				graphics.DrawEllipse(pen, 18, 18, 364, 364);
				Text(graphics, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EyG(), 18f, Color.FromArgb(184, 155, 255), 90f);
				Text(graphics, number.ToString(CultureInfo.InvariantCulture), 150f, Color.White, 207f, bold: true);
				Text(graphics, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eyg(), 18f, Color.FromArgb(205, 200, 220), 310f);
			}
			return Encode(bitmap);
		}
	}

	private static PointF Point(float x, float y, float radius, double angle)
	{
		return new PointF(x + radius * (float)Math.Cos(angle), y + radius * (float)Math.Sin(angle));
	}

	private static void ApprovedSensor(Graphics g, TlLcdSettings settings, TlLcdSensorPreview sample, Color accent, Color foreground)
	{
		g.Clear(Color.FromArgb(8, 7, 13));
		g.TextRenderingHint = TextRenderingHint.AntiAlias;
		string value = sample.Value;
		string unit = sample.Unit;
		float fraction = sample.Fraction;
		using Font font3 = new Font(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eyf(), 10.4f, FontStyle.Regular, GraphicsUnit.Pixel);
		using Font font4 = new Font(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eyf(), 11.2f, FontStyle.Regular, GraphicsUnit.Pixel);
		using Font font5 = CaptionFont(15.2f);
		using Font font6 = new Font(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eyf(), 7.6f, FontStyle.Regular, GraphicsUnit.Pixel);
		float num = 108f;
		Font font;
		Font font2;
		float spacing;
		float spacing2;
		float num3;
		float num4;
		float num5;
		while (true)
		{
			float num2 = num / 108f;
			font = new Font(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EyH(), num, FontStyle.Regular, GraphicsUnit.Pixel);
			font2 = new Font(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EyH(), 32f * num2, FontStyle.Regular, GraphicsUnit.Pixel);
			spacing = -4.8f * num2;
			spacing2 = -0.8f * num2;
			num3 = 6.4f * num2;
			num4 = SpacedWidth(g, value, font, spacing);
			num5 = SpacedWidth(g, unit, font2, spacing2);
			if (num4 + num3 + num5 <= 332f || num <= 40f)
			{
				break;
			}
			font.Dispose();
			font2.Dispose();
			num -= 2f;
		}
		using (font)
		{
			using (font2)
			{
				bool flag = settings.Theme == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EyE();
				float height = font3.GetHeight(g);
				float height2 = font4.GetHeight(g);
				float num6 = num * 1.1f;
				float height3 = font5.GetHeight(g);
				float height4 = font6.GetHeight(g);
				float num7 = (flag ? 16f : 24f);
				float num8 = (flag ? 11.2f : 0f);
				float num9 = height + num7 + height2 + num6 + 8f + height3 + (flag ? (16f + num8) : 0f) + 28f + height4;
				float num10 = (400f - num9) / 2f;
				SpacedText(g, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dXP(), font3, Role(119, 113, 127, foreground), num10, 2.4f);
				num10 += height + num7;
				SpacedText(g, sample.Label, font4, Role(185, 178, 195, foreground), num10, 0.8f);
				num10 += height2;
				float num11 = num10 + (num6 - font.GetHeight(g)) / 2f + Ascent(font);
				float num12 = (400f - num4 - num3 - num5) / 2f;
				SpacedTextAt(g, value, font, accent, num12, num11 - Ascent(font), spacing);
				SpacedTextAt(g, unit, font2, accent, num12 + num4 + num3, num11 - Ascent(font2), spacing2);
				num10 += num6 + 8f;
				using (SolidBrush brush = new SolidBrush(Role(193, 186, 203, foreground)))
				{
					using StringFormat stringFormat = (StringFormat)StringFormat.GenericTypographic.Clone();
					stringFormat.Alignment = StringAlignment.Center;
					stringFormat.FormatFlags |= StringFormatFlags.DirectionRightToLeft;
					g.DrawString(sample.Caption, font5, brush, new RectangleF(24f, num10, 352f, height3 + 2f), stringFormat);
				}
				num10 += height3;
				if (flag)
				{
					num10 += 16f;
					using SolidBrush brush2 = new SolidBrush(Color.FromArgb(44, 38, 59));
					using SolidBrush brush3 = new SolidBrush(accent);
					g.FillRectangle(brush2, 110f, num10, 180f, num8);
					if (fraction > 0f)
					{
						g.FillRectangle(brush3, 110f, num10, 180f * fraction, num8);
					}
					num10 += num8;
				}
				SpacedText(g, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EyF(), font6, Role(107, 100, 121, foreground), num10 + 28f, 2.2f);
			}
		}
	}

	private static (string Latin, string Persian) SensorLabels(string metric, string fallback)
	{
		if (metric != null)
		{
			switch (metric.Length)
			{
			case 8:
				switch (metric[0])
				{
				case 'c':
					if (!(metric == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.St()))
					{
						if (metric == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EXh())
						{
							return (Latin: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eyj(), Persian: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EyK());
						}
						break;
					}
					return (Latin: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eyh(), Persian: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EyI());
				case 'g':
					if (!(metric == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.SU()))
					{
						if (metric == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EXl())
						{
							return (Latin: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eyk(), Persian: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EyL());
						}
						break;
					}
					return (Latin: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eyi(), Persian: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EyJ());
				}
				break;
			case 9:
				switch (metric[0])
				{
				case 'c':
					if (!(metric == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EXi()))
					{
						if (metric == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EXj())
						{
							return (Latin: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EXr(), Persian: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eym());
						}
						break;
					}
					return (Latin: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EXq(), Persian: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eyl());
				case 'g':
					if (!(metric == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EXm()))
					{
						if (metric == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EXn())
						{
							return (Latin: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EXU(), Persian: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EyN());
						}
						break;
					}
					return (Latin: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EXt(), Persian: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EyM());
				}
				break;
			case 11:
				if (metric == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Su())
				{
					return (Latin: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EXs(), Persian: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eyn());
				}
				break;
			case 7:
				if (metric == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EXO())
				{
					return (Latin: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EyO(), Persian: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eyo());
				}
				break;
			case 10:
				if (metric == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EYF())
				{
					return (Latin: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eyb(), Persian: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EyP());
				}
				break;
			case 3:
				if (metric == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JI())
				{
					return (Latin: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eyp(), Persian: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EyQ());
				}
				break;
			}
		}
		return (Latin: fallback, Persian: fallback);
	}

	private static Color Role(int r, int g, int b, Color foreground)
	{
		return Color.FromArgb(r * foreground.R / 255, g * foreground.G / 255, b * foreground.B / 255);
	}

	private static Font CaptionFont(float size)
	{
		if (!_captionFontLoaded)
		{
			_captionFontLoaded = true;
			string text = Path.Combine(AppContext.BaseDirectory, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ERM(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.azW(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eyq(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bsp());
			if (File.Exists(text))
			{
				PrivateFontCollection privateFontCollection = new PrivateFontCollection();
				try
				{
					privateFontCollection.AddFontFile(text);
					_captionFamily = privateFontCollection.Families.FirstOrDefault();
					_captionFonts = privateFontCollection;
				}
				catch (Exception ex) when (((ex is IOException || ex is UnauthorizedAccessException || ex is ArgumentException) ? 1 : 0) != 0)
				{
					privateFontCollection.Dispose();
				}
			}
		}
		return new Font(_captionFamily ?? FontFamily.GenericSansSerif, size, FontStyle.Regular, GraphicsUnit.Pixel);
	}

	private static float Ascent(Font font)
	{
		return font.Size * (float)font.FontFamily.GetCellAscent(font.Style) / (float)font.FontFamily.GetEmHeight(font.Style);
	}

	private static float SpacedWidth(Graphics g, string text, Font font, float spacing)
	{
		using StringFormat stringFormat = (StringFormat)StringFormat.GenericTypographic.Clone();
		stringFormat.FormatFlags |= StringFormatFlags.MeasureTrailingSpaces;
		float num = 0f;
		for (int i = 0; i < text.Length; i++)
		{
			num += g.MeasureString(text[i].ToString(), font, PointF.Empty, stringFormat).Width + spacing;
		}
		return Math.Max(0f, num);
	}

	private static void SpacedText(Graphics g, string text, Font font, Color color, float y, float spacing)
	{
		SpacedTextAt(g, text, font, color, (400f - SpacedWidth(g, text, font, spacing)) / 2f, y, spacing);
	}

	private static void SpacedTextAt(Graphics g, string text, Font font, Color color, float x, float y, float spacing)
	{
		using SolidBrush brush = new SolidBrush(color);
		using StringFormat stringFormat = (StringFormat)StringFormat.GenericTypographic.Clone();
		stringFormat.FormatFlags |= StringFormatFlags.MeasureTrailingSpaces;
		for (int i = 0; i < text.Length; i++)
		{
			string text2 = text[i].ToString();
			g.DrawString(text2, font, brush, new PointF(x, y), stringFormat);
			x += g.MeasureString(text2, font, PointF.Empty, stringFormat).Width + spacing;
		}
	}

	public static byte[] Blank()
	{
		lock (Gate)
		{
			using Bitmap bitmap = new Bitmap(400, 400, PixelFormat.Format24bppRgb);
			using (Graphics graphics = Graphics.FromImage(bitmap))
			{
				graphics.Clear(Color.Black);
			}
			return Encode(bitmap);
		}
	}

	private static void Text(Graphics g, string text, float size, Color color, float y, bool bold = false)
	{
		while (size > 16f)
		{
			using Font font = new Font(FontFamily.GenericSansSerif, size, bold ? FontStyle.Bold : FontStyle.Regular, GraphicsUnit.Pixel);
			if (g.MeasureString(text, font).Width <= 326f)
			{
				break;
			}
			size -= 2f;
			continue;
		}
		using Font font2 = new Font(FontFamily.GenericSansSerif, size, bold ? FontStyle.Bold : FontStyle.Regular, GraphicsUnit.Pixel);
		using SolidBrush brush = new SolidBrush(color);
		using StringFormat format = new StringFormat
		{
			Alignment = StringAlignment.Center,
			LineAlignment = StringAlignment.Center
		};
		g.DrawString(text, font2, brush, new RectangleF(36f, y - size, 328f, size * 2f), format);
	}

	internal static byte[] Encode(Bitmap bmp)
	{
		lock (Gate)
		{
			long[] array = new long[4] { 90L, 75L, 60L, 45L };
			foreach (long value in array)
			{
				using MemoryStream memoryStream = new MemoryStream();
				using EncoderParameters encoderParameters = new EncoderParameters(1);
				encoderParameters.Param[0] = new EncoderParameter(Encoder.Quality, value);
				bmp.Save(memoryStream, Codec, encoderParameters);
				if (memoryStream.Length <= 65535)
				{
					return memoryStream.ToArray();
				}
			}
			throw new InvalidOperationException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EyR());
		}
	}
}
