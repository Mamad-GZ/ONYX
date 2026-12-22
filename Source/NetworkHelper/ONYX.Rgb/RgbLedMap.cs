using System;
using System.Collections.Generic;
using System.Linq;

namespace ONYX.Rgb;

public static class RgbLedMap
{
	public static int K(RgbGroup group, int deviceOrdinal, int zoneOrdinal, int led)
	{
		return (int)group * 100000 + Math.Abs(deviceOrdinal) % 10 * 10000 + Math.Abs(zoneOrdinal) % 10 * 1000 + Math.Abs(led) % 1000;
	}

	public static RgbFxPoint RamShared(in RgbLedPoint p)
	{
		return new RgbFxPoint(CaseGeometry.RamSlotX(0), p.Y, K(RgbGroup.Ram, 0, 0, p.K % 1000), p.U);
	}

	public static int LedCount(IReadOnlyList<RgbZone> zones)
	{
		int num = 0;
		foreach (RgbZone zone in zones)
		{
			num += Math.Max(0, zone.LedCount);
		}
		return num;
	}

	public static RgbLedPoint[] Map(IRgbDevice device, int deviceOrdinal = 0)
	{
		return Map(device.Zones, deviceOrdinal);
	}

	internal static bool IsLegacyStrimer(IRgbDevice device, RgbZone zone, string? header)
	{
		if (header != null && RgbTopology.SupportsSegments(device, zone))
		{
			return RgbScene.ArgbKey(device.Id, zone.Index) == header;
		}
		return false;
	}

	public static RgbLedPoint[] Map(IRgbDevice device, RgbScene scene, int deviceOrdinal = 0)
	{
		RgbLedPoint[] array = Map(device.Zones, deviceOrdinal);
		bool flag = RgbTopology.AppliesTo(scene, device);
		bool flag2 = device.Id.StartsWith("strimer-wired:", StringComparison.Ordinal);
		string text = scene.Opt("strimer", "legacy");
		if (!flag && !flag2 && text == null)
		{
			return array;
		}
		int num = 0;
		foreach (RgbZone zone in device.Zones)
		{
			int num2 = Math.Max(0, zone.LedCount);
			if (flag && zone.Kind == RgbZoneKind.ArgbHeader && zone.MaxLeds > 0 && scene.ArgbSegments.TryGetValue(RgbScene.ArgbKey(device.Id, zone.Index), out IReadOnlyList<RgbArgbSegment> value))
			{
				if (!RgbTopology.Fits(value, num2))
				{
					RgbLog.Once("rgb:layout-length:" + device.Id + ":" + zone.Index, "rgb layout ignored device=" + device.Id + " header=" + zone.Index + " actual_leds=" + num2 + " reason=layout_out_of_bounds");
				}
				else
				{
					RgbLedPoint[] array2 = array.AsSpan(num, num2).ToArray();
					for (int i = 0; i < num2; i++)
					{
						array[num + i] = array2[i] with
						{
							Enabled = false
						};
					}
					int num3 = value.Sum((RgbArgbSegment s) => s.Count);
					int num4 = 0;
					foreach (RgbArgbSegment item in value.OrderBy((RgbArgbSegment s) => s.Order))
					{
						for (int num5 = 0; num5 < item.Count; num5++)
						{
							int num6 = num4 + (item.Reverse ? (item.Count - 1 - num5) : num5);
							int num7 = item.Offset + num5;
							RgbLedPoint rgbLedPoint = array2[Spread(num6, num3, num2)];
							array[num + num7] = array2[num7] with
							{
								X = rgbLedPoint.X,
								Y = rgbLedPoint.Y,
								U = (double)num6 / (double)num3,
								Enabled = true
							};
						}
						num4 += item.Count;
					}
				}
			}
			if (flag2 || IsLegacyStrimer(device, zone, text))
			{
				for (int num8 = 0; num8 < num2; num8++)
				{
					int num9 = (flag2 ? (zone.Index % 6) : num8);
					double num10 = (flag2 ? (((double)num8 + 0.5) / (double)num2) : 0.5);
					int num11;
					if (flag2)
					{
						num11 = ((zone.Index >= 6 && scene.Opt("strimer", "gpu") == "4") ? 4 : 6);
					}
					else
					{
						num11 = num2;
					}
					array[num + num8] = array[num + num8] with
					{
						StrimerRow = num9,
						U = num10,
						X = num10 * 400.0,
						Y = ((double)num9 + 0.5) * 430.0 / (double)num11
					};
				}
			}
			num += num2;
		}
		return array;
	}

	public static RgbLedPoint[] Map(IReadOnlyList<RgbZone> zones, int deviceOrdinal = 0)
	{
		RgbLedPoint[] array = new RgbLedPoint[LedCount(zones)];
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		foreach (RgbZone zone in zones)
		{
			if (zone.Kind == RgbZoneKind.MbStrip)
			{
				num += Math.Max(0, zone.LedCount);
			}
			if (zone.Kind == RgbZoneKind.GpuZone)
			{
				num2 += Math.Max(0, zone.LedCount);
				num3++;
			}
		}
		RgbFxPoint[] array2 = MbPoints();
		IReadOnlyList<RgbCasePoint> gpuBar = CaseGeometry.GpuBar;
		int num4 = 0;
		int num5 = 0;
		int num6 = 0;
		for (int i = 0; i < zones.Count; i++)
		{
			RgbZone rgbZone = zones[i];
			int num7 = Math.Max(0, rgbZone.LedCount);
			for (int j = 0; j < num7; j++)
			{
				double u = ((num7 > 0) ? ((double)j / (double)num7) : 0.0);
				double? freeWaveU = null;
				double x;
				double y;
				switch (rgbZone.Kind)
				{
				case RgbZoneKind.MbStrip:
				{
					if (rgbZone.Group == RgbGroup.Mb)
					{
						double? freeWaveStepDegrees = rgbZone.FreeWaveStepDegrees;
						if (freeWaveStepDegrees.HasValue)
						{
							double valueOrDefault = freeWaveStepDegrees.GetValueOrDefault();
							if (double.IsFinite(valueOrDefault) && valueOrDefault > 0.0 && valueOrDefault <= 360.0)
							{
								freeWaveU = (double)num5 * valueOrDefault / 360.0;
							}
						}
					}
					u = ((num > 0) ? ((double)num5 / (double)num) : 0.0);
					RgbFxPoint rgbFxPoint2 = array2[Spread(num5++, num, array2.Length)];
					x = rgbFxPoint2.X;
					y = rgbFxPoint2.Y;
					break;
				}
				case RgbZoneKind.Rgb12vHeader:
					x = CaseGeometry.Rgb12v.X;
					y = CaseGeometry.Rgb12v.Y;
					u = 0.0;
					break;
				case RgbZoneKind.StorageStrip:
					x = ((num7 <= 1) ? 150.0 : (110.0 + (double)(80 * j) / (double)(num7 - 1)));
					y = 224.0;
					break;
				case RgbZoneKind.ArgbHeader:
				{
					RgbFxPoint rgbFxPoint = ((rgbZone.Index > 0) ? CaseGeometry.Fans[j / 8 % 3][j % 8] : CaseGeometry.CoolerRing[j % 12]);
					x = rgbFxPoint.X;
					y = rgbFxPoint.Y;
					break;
				}
				case RgbZoneKind.RamStick:
					x = CaseGeometry.RamSlotX(rgbZone.Index);
					y = CaseGeometry.RamRowY[Spread(j, num7, CaseGeometry.RamRowY.Count)];
					break;
				default:
					if (num3 <= 1)
					{
						x = CaseGeometry.GpuCenter.X;
						y = CaseGeometry.GpuCenter.Y;
						u = CaseGeometry.GpuCenter.U;
					}
					else
					{
						u = ((num2 > 0) ? ((double)num6 / (double)num2) : 0.0);
						RgbCasePoint rgbCasePoint = gpuBar[Spread(num6++, num2, gpuBar.Count)];
						x = rgbCasePoint.X;
						y = rgbCasePoint.Y;
					}
					break;
				}
				array[num4++] = new RgbLedPoint(rgbZone.Group, x, y, K(rgbZone.Group, deviceOrdinal, i, j), u)
				{
					FreeWaveU = freeWaveU,
					PreserveFreeWaveHue = (rgbZone.PreserveFreeWaveHue && rgbZone.Group == RgbGroup.Mb && rgbZone.Kind == RgbZoneKind.MbStrip)
				};
			}
		}
		return array;
	}

	public static int Spread(int i, int n, int p)
	{
		if (p <= 1)
		{
			return 0;
		}
		if (n <= 1)
		{
			return (p - 1) / 2;
		}
		return Math.Clamp(RgbMath.RoundHalfUp((double)(i * (p - 1)) / (double)(n - 1)), 0, p - 1);
	}

	private static RgbFxPoint[] MbPoints()
	{
		RgbFxPoint[] array = new RgbFxPoint[CaseGeometry.IoStrip.Count + CaseGeometry.Chipset.Count];
		int num = 0;
		foreach (RgbFxPoint item in CaseGeometry.IoStrip)
		{
			array[num++] = item;
		}
		foreach (RgbFxPoint item2 in CaseGeometry.Chipset)
		{
			array[num++] = item2;
		}
		return array;
	}
}
