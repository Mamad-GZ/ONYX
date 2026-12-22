using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;

namespace ONYX.App.Forms.Theme;

internal static class GcDraw
{
	public static GraphicsPath RoundedRect(Rectangle r, int radius)
	{
		GraphicsPath graphicsPath = new GraphicsPath();
		if (radius <= 0)
		{
			graphicsPath.AddRectangle(r);
			graphicsPath.CloseFigure();
			return graphicsPath;
		}
		int num = Math.Min(radius * 2, Math.Min(r.Width, r.Height));
		if (num <= 0)
		{
			graphicsPath.AddRectangle(r);
			graphicsPath.CloseFigure();
			return graphicsPath;
		}
		graphicsPath.AddArc(r.X, r.Y, num, num, 180f, 90f);
		graphicsPath.AddArc(r.Right - num, r.Y, num, num, 270f, 90f);
		graphicsPath.AddArc(r.Right - num, r.Bottom - num, num, num, 0f, 90f);
		graphicsPath.AddArc(r.X, r.Bottom - num, num, num, 90f, 90f);
		graphicsPath.CloseFigure();
		return graphicsPath;
	}

	public static GraphicsPath Pill(Rectangle r)
	{
		return RoundedRect(r, r.Height / 2);
	}

	public static GraphicsPath RoundedRectF(RectangleF r, float radius)
	{
		GraphicsPath graphicsPath = new GraphicsPath();
		if (radius <= 0f)
		{
			graphicsPath.AddRectangle(r);
			graphicsPath.CloseFigure();
			return graphicsPath;
		}
		float num = Math.Min(radius * 2f, Math.Min(r.Width, r.Height));
		if (num <= 0f)
		{
			graphicsPath.AddRectangle(r);
			graphicsPath.CloseFigure();
			return graphicsPath;
		}
		graphicsPath.AddArc(r.X, r.Y, num, num, 180f, 90f);
		graphicsPath.AddArc(r.Right - num, r.Y, num, num, 270f, 90f);
		graphicsPath.AddArc(r.Right - num, r.Bottom - num, num, num, 0f, 90f);
		graphicsPath.AddArc(r.X, r.Bottom - num, num, num, 90f, 90f);
		graphicsPath.CloseFigure();
		return graphicsPath;
	}

	public static GraphicsPath PillF(RectangleF r)
	{
		return RoundedRectF(r, r.Height / 2f);
	}

	public static void Check(Graphics g, RectangleF box, Color color, float size = 0.56f, float weight = 0.17f, float progress = 1f)
	{
		if (progress <= 0f)
		{
			return;
		}
		float num = size * Math.Min(box.Width, box.Height);
		if (num <= 0f)
		{
			return;
		}
		float num2 = Math.Clamp(weight * num, 1.2f, num * 0.5f);
		float num3 = num - num2;
		float num4 = box.X + box.Width / 2f;
		float num5 = box.Y + box.Height / 2f;
		PointF[] array = new PointF[3]
		{
			new PointF(num4 + -0.5f * num3, num5 + 0.01999998f * num3),
			new PointF(num4 + -0.13999999f * num3, num5 + 0.38f * num3),
			new PointF(num4 + 0.5f * num3, num5 + -0.38f * num3)
		};
		if (progress < 1f)
		{
			array = PartialPath(array, progress);
		}
		SmoothingMode smoothingMode = g.SmoothingMode;
		g.SmoothingMode = SmoothingMode.AntiAlias;
		using (Pen pen = new Pen(color, num2)
		{
			StartCap = LineCap.Round,
			EndCap = LineCap.Round,
			LineJoin = LineJoin.Round
		})
		{
			if (array.Length >= 2)
			{
				g.DrawLines(pen, array);
			}
			else
			{
				using SolidBrush brush = new SolidBrush(color);
				g.FillEllipse(brush, array[0].X - num2 / 2f, array[0].Y - num2 / 2f, num2, num2);
			}
		}
		g.SmoothingMode = smoothingMode;
	}

	private static PointF[] PartialPath(PointF[] p, float t)
	{
		float[] array = new float[p.Length - 1];
		float num = 0f;
		for (int i = 0; i < array.Length; i++)
		{
			float num2 = p[i + 1].X - p[i].X;
			float num3 = p[i + 1].Y - p[i].Y;
			array[i] = MathF.Sqrt(num2 * num2 + num3 * num3);
			num += array[i];
		}
		float num4 = num * t;
		List<PointF> list = new List<PointF> { p[0] };
		for (int j = 0; j < array.Length; j++)
		{
			if (num4 >= array[j])
			{
				list.Add(p[j + 1]);
				num4 -= array[j];
				continue;
			}
			float num5 = ((array[j] <= 0f) ? 0f : (num4 / array[j]));
			list.Add(new PointF(p[j].X + (p[j + 1].X - p[j].X) * num5, p[j].Y + (p[j + 1].Y - p[j].Y) * num5));
			break;
		}
		return list.ToArray();
	}

	public static void Spark(Graphics g, RectangleF box, Color color, float size = 0.86f)
	{
		float num = size * Math.Min(box.Width, box.Height) / 2f;
		if (num <= 0f)
		{
			return;
		}
		float num2 = box.X + box.Width / 2f;
		float num3 = box.Y + box.Height / 2f;
		PointF[] array = new PointF[4]
		{
			new PointF(num2, num3 - num),
			new PointF(num2 + num, num3),
			new PointF(num2, num3 + num),
			new PointF(num2 - num, num3)
		};
		PointF pointF4 = new PointF(num2, num3);
		using (GraphicsPath graphicsPath = new GraphicsPath())
		{
			for (int i = 0; i < 4; i++)
			{
				PointF pointF5 = array[i];
				PointF pointF6 = array[(i + 1) % 4];
				graphicsPath.AddBezier(pointF5, Lerp(pointF5, pointF4, 0.74f), Lerp(pointF6, pointF4, 0.74f), pointF6);
			}
			graphicsPath.CloseFigure();
			SmoothingMode smoothingMode = g.SmoothingMode;
			g.SmoothingMode = SmoothingMode.AntiAlias;
			using (SolidBrush brush = new SolidBrush(color))
			{
				g.FillPath(brush, graphicsPath);
			}
			g.SmoothingMode = smoothingMode;
		}
		static PointF Lerp(PointF a, PointF pointF3, float t)
		{
			return new PointF(a.X + (pointF3.X - a.X) * t, a.Y + (pointF3.Y - a.Y) * t);
		}
	}

	public static void Diamond(Graphics g, RectangleF box, Color color, float size = 0.72f, float aspect = 0.8f)
	{
		float num = size * Math.Min(box.Width, box.Height) / 2f;
		if (!(num <= 0f))
		{
			float num2 = num * aspect;
			float num3 = box.X + box.Width / 2f;
			float num4 = box.Y + box.Height / 2f;
			PointF[] points = new PointF[4]
			{
				new PointF(num3, num4 - num),
				new PointF(num3 + num2, num4),
				new PointF(num3, num4 + num),
				new PointF(num3 - num2, num4)
			};
			SmoothingMode smoothingMode = g.SmoothingMode;
			g.SmoothingMode = SmoothingMode.AntiAlias;
			using (SolidBrush brush = new SolidBrush(color))
			{
				g.FillPolygon(brush, points);
			}
			g.SmoothingMode = smoothingMode;
		}
	}

	public static void Refresh(Graphics g, RectangleF box, Color color, float size = 0.82f, float weight = 0.15f)
	{
		float num = size * Math.Min(box.Width, box.Height);
		if (num <= 0f)
		{
			return;
		}
		float num2 = Math.Max(1.2f, weight * num);
		float num3 = num2 * 1.25f;
		float num4 = (num - Math.Max(num2, num3 * 2f)) / 2f;
		if (!(num4 <= 0f))
		{
			float num5 = box.X + box.Width / 2f;
			float num6 = box.Y + box.Height / 2f;
			float x = 10.210176f;
			SmoothingMode smoothingMode = g.SmoothingMode;
			g.SmoothingMode = SmoothingMode.AntiAlias;
			using (Pen pen = new Pen(color, num2)
			{
				StartCap = LineCap.Round,
				EndCap = LineCap.Round
			})
			{
				g.DrawArc(pen, num5 - num4, num6 - num4, 2f * num4, 2f * num4, 300f, 285f);
			}
			float num7 = MathF.Cos(x);
			float num8 = MathF.Sin(x);
			float num9 = 0f - num8;
			float num10 = num7;
			PointF pointF = new PointF(num5 + num7 * num4 + num9 * num3 * 1.5f, num6 + num8 * num4 + num10 * num3 * 1.5f);
			using (SolidBrush brush = new SolidBrush(color))
			{
				g.FillPolygon(brush, new PointF[3]
				{
					pointF,
					new PointF(num5 + num7 * (num4 + num3), num6 + num8 * (num4 + num3)),
					new PointF(num5 + num7 * (num4 - num3), num6 + num8 * (num4 - num3))
				});
			}
			g.SmoothingMode = smoothingMode;
		}
	}

	public static void HiQuality(Graphics g)
	{
		g.SmoothingMode = SmoothingMode.AntiAlias;
		g.PixelOffsetMode = PixelOffsetMode.HighQuality;
		g.InterpolationMode = InterpolationMode.HighQualityBicubic;
		g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
	}

	public static void BottomHairline(Graphics g, Rectangle r, Color color)
	{
		using Pen pen = new Pen(color, 1f);
		int num = r.Bottom - 1;
		g.DrawLine(pen, r.Left, num, r.Right, num);
	}
}
