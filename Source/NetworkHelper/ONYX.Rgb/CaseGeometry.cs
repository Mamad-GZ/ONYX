using System;
using System.Collections.Generic;

namespace ONYX.Rgb;

public static class CaseGeometry
{
	public const double ViewWidth = 400.0;

	public const double ViewHeight = 430.0;

	public static readonly double[] FanY;

	private static readonly double[] RamX0;

	public static IReadOnlyList<RgbCasePoint> Preview { get; }

	public static IReadOnlyList<RgbCasePoint> GpuBar { get; }

	public static RgbFxPoint GpuCenter { get; }

	public static IReadOnlyList<RgbFxPoint> Card { get; }

	public static IReadOnlyList<RgbFxPoint> IoStrip { get; }

	public static IReadOnlyList<RgbFxPoint> Chipset { get; }

	public static IReadOnlyList<RgbFxPoint> CoolerRing { get; }

	public static IReadOnlyList<IReadOnlyList<RgbFxPoint>> Fans { get; }

	public static IReadOnlyList<double> RamRowY { get; }

	public static RgbFxPoint Rgb12v { get; }

	static CaseGeometry()
	{
		FanY = new double[3] { 76.0, 170.0, 264.0 };
		RamX0 = new double[4] { 203.0, 215.0, 227.0, 239.0 };
		GpuCenter = new RgbFxPoint(152.0, 192.5, 0, 0.5);
		Rgb12v = new RgbFxPoint(330.0, 170.0, 0);
		List<RgbCasePoint> leds = new List<RgbCasePoint>(79);
		for (int i = 0; i < 6; i++)
		{
			AddR(RgbGroup.Mb, 71.6, 42 + i * 17, 3.4, 13.0);
		}
		for (int j = 0; j < 3; j++)
		{
			AddR(RgbGroup.Mb, 190.0 + (double)j * 14.5, 257.0, 11.5, 3.4);
		}
		for (int k = 0; k < 12; k++)
		{
			AddA(RgbGroup.Argb, 150.0, 112.0, 28.0, (double)(-90 + k * 30) + 3.5, (double)(-90 + k * 30) + 26.5);
		}
		double[] array = new double[2] { 215.0, 239.0 };
		foreach (double num in array)
		{
			for (int m = 0; m < 10; m++)
			{
				AddR(RgbGroup.Ram, num + 1.5, 64.0 + (double)m * 10.6, 6.0, 8.6);
			}
		}
		array = FanY;
		foreach (double cy in array)
		{
			for (int n = 0; n < 8; n++)
			{
				AddA(RgbGroup.Argb, 330.0, cy, 36.0, -90 + n * 45 + 4, -90 + n * 45 + 41);
			}
		}
		int count = leds.Count;
		for (int num2 = 0; num2 < 14; num2++)
		{
			AddR(RgbGroup.Gpu, 45.0 + (double)(num2 * 203) / 13.0, 191.0, 11.0, 3.0);
		}
		int num3 = 0;
		int num4 = 0;
		int num5 = 0;
		int num6 = 0;
		int num7 = 0;
		for (int num8 = 0; num8 < leds.Count; num8++)
		{
			RgbCasePoint rgbCasePoint = leds[num8];
			double u = rgbCasePoint.Group switch
			{
				RgbGroup.Mb => (double)num3++ / 9.0, 
				RgbGroup.Ram => (double)(num5++ % 10) / 10.0, 
				RgbGroup.Gpu => (double)num7++ / 14.0, 
				_ => (num8 < 21) ? ((double)num4++ / 12.0) : ((double)num6++ / 24.0), 
			};
			leds[num8] = rgbCasePoint with
			{
				U = u
			};
		}
		Preview = leds.GetRange(0, count).AsReadOnly();
		GpuBar = leds.GetRange(count, leds.Count - count).AsReadOnly();
		IoStrip = Slice(leds, 0, 6);
		Chipset = Slice(leds, 6, 3);
		CoolerRing = Slice(leds, 9, 12);
		Fans = new IReadOnlyList<RgbFxPoint>[3]
		{
			Slice(leds, 41, 8),
			Slice(leds, 49, 8),
			Slice(leds, 57, 8)
		};
		double[] array2 = new double[10];
		for (int num9 = 0; num9 < 10; num9++)
		{
			array2[num9] = 64.0 + (double)num9 * 10.6 + 4.3;
		}
		RamRowY = array2;
		List<RgbFxPoint> list = new List<RgbFxPoint>(36);
		for (int num10 = 0; num10 < 3; num10++)
		{
			for (int num11 = 0; num11 < 12; num11++)
			{
				list.Add(new RgbFxPoint(28.0 + (double)num11 * 31.3, 70 + num10 * 135, num10 * 12 + num11, (double)num11 / 12.0));
			}
		}
		Card = list.AsReadOnly();
		void AddA(RgbGroup g, double cx, double num13, double r, double a0, double a1)
		{
			double num12 = (a0 + a1) / 2.0 * Math.PI / 180.0;
			leds.Add(new RgbCasePoint(cx + r * Math.Cos(num12), num13 + r * Math.Sin(num12), leds.Count, g));
		}
		void AddR(RgbGroup g, double x, double y, double w, double h)
		{
			leds.Add(new RgbCasePoint(x + w / 2.0, y + h / 2.0, leds.Count, g));
		}
	}

	public static double RamSlotX(int slot)
	{
		return RamX0[(slot % 4 + 4) % 4] + 1.5 + 3.0;
	}

	private static IReadOnlyList<RgbFxPoint> Slice(List<RgbCasePoint> src, int from, int n)
	{
		RgbFxPoint[] array = new RgbFxPoint[n];
		for (int i = 0; i < n; i++)
		{
			array[i] = src[from + i].Fx;
		}
		return array;
	}
}
