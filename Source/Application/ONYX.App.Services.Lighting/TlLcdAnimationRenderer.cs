using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services.Lighting;

public static class TlLcdAnimationRenderer
{
	private static readonly object Gate = new object();

	public static Dictionary<string, byte[]> AnimationFrame(TlLcdAnimation animation, TlLcdComposition composition, int frameIndex, int frameCount)
	{
		if (frameCount < 1 || frameCount > 18000)
		{
			throw new ArgumentOutOfRangeException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EYa());
		}
		TlLcdAnimation tlLcdAnimation = TlLcdAnimation.Clean(animation);
		TlLcdComposition tlLcdComposition = TlLcdComposition.Clean(composition, composition.Ids);
		if (tlLcdComposition.Ids.Count == 0)
		{
			throw new InvalidOperationException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EYB());
		}
		bool flag = tlLcdComposition.Mode == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EYb();
		bool flag2 = tlLcdComposition.Axis == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.QB();
		int width = ((flag && !flag2) ? (400 * tlLcdComposition.Ids.Count) : 400);
		int height = ((flag && flag2) ? (400 * tlLcdComposition.Ids.Count) : 400);
		double num = (double)((frameIndex % frameCount + frameCount) % frameCount) / (double)frameCount;
		if (tlLcdAnimation.Direction == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kD())
		{
			num = (1.0 - num) % 1.0;
		}
		lock (Gate)
		{
			using Bitmap image = new Bitmap(width, height, PixelFormat.Format24bppRgb);
			using (Graphics graphics = Graphics.FromImage(image))
			{
				graphics.Clear(ColorTranslator.FromHtml(tlLcdAnimation.BackgroundColor));
				graphics.SmoothingMode = SmoothingMode.AntiAlias;
				Color accent = ColorTranslator.FromHtml(tlLcdAnimation.Color);
				if (tlLcdAnimation.Style == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.HU())
				{
					DrawWave(graphics, width, height, num, accent, flag2);
				}
				else if (tlLcdAnimation.Style == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EYC())
				{
					DrawOrbit(graphics, width, height, num, accent);
				}
				else
				{
					DrawFlow(graphics, width, height, num, accent, flag2);
				}
			}
			Dictionary<string, byte[]> dictionary = new Dictionary<string, byte[]>(StringComparer.Ordinal);
			byte[] array = null;
			for (int i = 0; i < tlLcdComposition.Ids.Count; i++)
			{
				if (!flag && array != null)
				{
					dictionary[tlLcdComposition.Ids[i]] = (byte[])array.Clone();
					continue;
				}
				using Bitmap bitmap = new Bitmap(400, 400, PixelFormat.Format24bppRgb);
				using (Graphics graphics2 = Graphics.FromImage(bitmap))
				{
					int x = ((flag && !flag2) ? (i * 400) : 0);
					int y = ((flag && flag2) ? (i * 400) : 0);
					graphics2.DrawImage(image, new Rectangle(0, 0, 400, 400), new Rectangle(x, y, 400, 400), GraphicsUnit.Pixel);
				}
				byte[] array2 = TlLcdFrameRenderer.Encode(bitmap);
				dictionary[tlLcdComposition.Ids[i]] = array2;
				if (!flag)
				{
					array = array2;
				}
			}
			return dictionary;
		}
	}

	private static void DrawFlow(Graphics g, int width, int height, double phase, Color accent, bool vertical)
	{
		int num = (vertical ? height : width);
		int num2 = (vertical ? width : height);
		for (int i = 0; i < 7; i++)
		{
			float num3 = (float)(num2 * (i + 1)) / 8f;
			for (int num4 = 16; num4 >= 0; num4--)
			{
				float num5 = (float)(Wrap(phase + (double)i * 0.137 - (double)num4 * 0.007) * (double)(num + 180) - 90.0);
				float num6 = (float)Math.Sin(phase * Math.PI * 2.0 + (double)i * 0.7 + (double)num4 * 0.05) * 18f;
				float num7 = 4f + (float)(16 - num4) * 0.55f;
				using SolidBrush brush = new SolidBrush(Color.FromArgb(20 + (16 - num4) * 13, accent));
				if (vertical)
				{
					g.FillEllipse(brush, num3 + num6 - num7 / 2f, num5 - num7 / 2f, num7, num7);
				}
				else
				{
					g.FillEllipse(brush, num5 - num7 / 2f, num3 + num6 - num7 / 2f, num7, num7);
				}
			}
		}
		for (int j = 0; j < 3; j++)
		{
			float num8 = (float)(Wrap(phase + (double)j / 3.0) * (double)num);
			using Pen pen = new Pen(Color.FromArgb(200, accent), 3f);
			for (int k = 0; k < 5; k++)
			{
				int num9 = (k - 2) * 9;
				if (vertical)
				{
					g.DrawBezier(pen, num2 / 2, num8, num2 / 2 + num9 * 2, num8 + 20f, num2 / 2 + num9, num8 + 38f, num2 / 2, num8 + 52f);
				}
				else
				{
					g.DrawBezier(pen, num8, num2 / 2, num8 + 20f, num2 / 2 + num9 * 2, num8 + 38f, num2 / 2 + num9, num8 + 52f, num2 / 2);
				}
			}
		}
	}

	private static void DrawWave(Graphics g, int width, int height, double phase, Color accent, bool vertical)
	{
		int num = (vertical ? height : width);
		int num2 = (vertical ? width : height);
		for (int i = 0; i < 5; i++)
		{
			List<PointF> list = new List<PointF>();
			for (int j = -8; j <= num + 8; j += 6)
			{
				float num3 = (float)num2 / 2f + (float)Math.Sin((double)j / 145.0 - phase * Math.PI * 2.0 + (double)i * 0.4) * (float)num2 * 0.23f + (float)Math.Sin((double)j / 70.0 + phase * Math.PI * 2.0) * 16f + (float)((i - 2) * 13);
				list.Add(vertical ? new PointF(num3, j) : new PointF(j, num3));
			}
			using Pen pen = new Pen(Color.FromArgb(24, accent), 16 + i * 2)
			{
				LineJoin = LineJoin.Round
			};
			using Pen pen2 = new Pen(Color.FromArgb(100 + i * 30, accent), 2f + (float)i * 0.4f);
			g.DrawLines(pen, list.ToArray());
			g.DrawLines(pen2, list.ToArray());
		}
	}

	private static void DrawOrbit(Graphics g, int width, int height, double phase, Color accent)
	{
		float num = (float)width / 2f;
		float num2 = (float)height / 2f;
		float num3 = (float)width * 0.42f;
		float num4 = (float)height * 0.38f;
		using Pen pen = new Pen(Color.FromArgb(35, accent), 2f);
		g.DrawEllipse(pen, num - num3, num2 - num4, num3 * 2f, num4 * 2f);
		g.DrawEllipse(pen, num - num3 * 0.62f, num2 - num4 * 0.62f, num3 * 1.24f, num4 * 1.24f);
		for (int i = 0; i < 3; i++)
		{
			for (int num5 = 18; num5 >= 0; num5--)
			{
				double num6 = (phase + (double)i / 3.0 - (double)num5 * 0.004) * Math.PI * 2.0;
				float num7 = num + (float)Math.Cos(num6) * num3;
				float num8 = num2 + (float)Math.Sin(num6) * num4;
				float num9 = 5f + (float)(18 - num5) * 0.65f;
				using SolidBrush brush = new SolidBrush(Color.FromArgb(20 + (18 - num5) * 12, accent));
				g.FillEllipse(brush, num7 - num9 / 2f, num8 - num9 / 2f, num9, num9);
			}
		}
		using SolidBrush brush2 = new SolidBrush(Color.FromArgb(210, accent));
		g.FillEllipse(brush2, num - 7f, num2 - 7f, 14f, 14f);
	}

	private static double Wrap(double value)
	{
		return value - Math.Floor(value);
	}
}
