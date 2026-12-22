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
		foreach (double num14 in array)
		{
			for (int m = 0; m < 10; m++)
			{
				AddR(RgbGroup.Ram, num14 + 1.5, 64.0 + (double)m * 10.6, 6.0, 8.6);
			}
		}
		array = FanY;
		foreach (double num15 in array)
		{
			for (int n = 0; n < 8; n++)
			{
				AddA(RgbGroup.Argb, 330.0, num15, 36.0, -90 + n * 45 + 4, -90 + n * 45 + 41);
			}
		}
		int count = leds.Count;
		for (int num16 = 0; num16 < 14; num16++)
		{
			AddR(RgbGroup.Gpu, 45.0 + (double)(num16 * 203) / 13.0, 191.0, 11.0, 3.0);
		}
		int num17 = 0;
		int num18 = 0;
		int num19 = 0;
		int num20 = 0;
		int num21 = 0;
		for (int num22 = 0; num22 < leds.Count; num22++)
		{
			RgbCasePoint rgbCasePoint = leds[num22];
			double u = rgbCasePoint.Group switch
			{
				RgbGroup.Mb => (double)num17++ / 9.0, 
				RgbGroup.Ram => (double)(num19++ % 10) / 10.0, 
				RgbGroup.Gpu => (double)num21++ / 14.0, 
				_ => (num22 < 21) ? ((double)num18++ / 12.0) : ((double)num20++ / 24.0), 
			};
			leds[num22] = rgbCasePoint with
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
		for (int num23 = 0; num23 < 10; num23++)
		{
			array2[num23] = 64.0 + (double)num23 * 10.6 + 4.3;
		}
		RamRowY = array2;
		List<RgbFxPoint> list = new List<RgbFxPoint>(36);
		for (int num24 = 0; num24 < 3; num24++)
		{
			for (int num25 = 0; num25 < 12; num25++)
			{
				list.Add(new RgbFxPoint(28.0 + (double)num25 * 31.3, 70 + num24 * 135, num24 * 12 + num25, (double)num25 / 12.0));
			}
		}
		Card = list.AsReadOnly();
		void AddA(RgbGroup g, double cx, double num13, double r, double a0, double a1)
		{
			double num26 = (a0 + a1) / 2.0 * Math.PI / 180.0;
			leds.Add(new RgbCasePoint(cx + r * Math.Cos(num26), num13 + r * Math.Sin(num26), leds.Count, g));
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
