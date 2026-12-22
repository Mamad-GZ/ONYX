using System;
using System.Collections.Generic;

namespace ONYX.App.Engine;

internal readonly record struct GpuStabilitySample(double? TempC, double? CoreMhz, double? MemMhz, double? PowerW)
{
	public bool Complete => TempC.HasValue && CoreMhz.HasValue && MemMhz.HasValue && PowerW.HasValue;

	public override string ToString()
	{
		return "temp=" + Fmt(TempC) + "C clk=" + Fmt(CoreMhz) + "MHz mem=" + Fmt(MemMhz) + "MHz pwr=" + Fmt(PowerW) + "W";
	}

	private static string Fmt(double? v)
	{
		return v.HasValue ? v.GetValueOrDefault().ToString("0.#", System.Globalization.CultureInfo.InvariantCulture) : "-";
	}
}

/// <summary>
/// Decides whether the GPU readings have been steady long enough to start a
/// scan. Short-lived fluctuations are normal at idle, so the rule requires a
/// continuous window of complete samples with bounded ranges on temperature,
/// core clock, memory clock and power.
/// </summary>
internal static class GpuStability
{
	internal const int RequiredStableMs = 8000;

	internal const int MinSamples = 6;

	internal const double MaxTempRangeC = 1.0;

	internal const double MaxClockRangeFrac = 0.05;

	internal const double MaxMemRangeFrac = 0.03;

	internal const double PowerRangeFloorW = 10.0;

	internal const double PowerRangeFrac = 0.2;

	internal static bool IsStable(IReadOnlyList<(long AtMs, GpuStabilitySample Sample)> samples, out string why)
	{
		return IsStable(samples, RequiredStableMs, MinSamples, MaxTempRangeC, MaxClockRangeFrac, MaxMemRangeFrac, PowerRangeFloorW, PowerRangeFrac, out why);
	}

	internal static bool IsStable(IReadOnlyList<(long AtMs, GpuStabilitySample Sample)> samples, int requiredMs, int minSamples, double maxTempRangeC, double maxClockRangeFrac, double maxMemRangeFrac, double powerFloorW, double powerFrac, out string why)
	{
		why = string.Empty;
		if (samples == null || samples.Count == 0)
		{
			why = "no samples yet";
			return false;
		}
		long lastAt = samples[samples.Count - 1].AtMs;
		long fromMs = lastAt - requiredMs;
		int first = -1;
		for (int i = 0; i < samples.Count; i++)
		{
			if (samples[i].AtMs >= fromMs)
			{
				first = i;
				break;
			}
		}
		if (first < 0 || samples.Count - first < minSamples)
		{
			why = "not enough samples in the window";
			return false;
		}
		if (samples[first].AtMs > fromMs + 1000)
		{
			why = "window shorter than " + requiredMs + "ms";
			return false;
		}
		double tMin = double.MaxValue, tMax = double.MinValue;
		double cMin = double.MaxValue, cMax = double.MinValue;
		double mMin = double.MaxValue, mMax = double.MinValue;
		double pMin = double.MaxValue, pMax = double.MinValue;
		for (int j = first; j < samples.Count; j++)
		{
			GpuStabilitySample s = samples[j].Sample;
			if (!s.Complete)
			{
				why = "incomplete sample (" + s.ToString() + ")";
				return false;
			}
			double t = s.TempC.GetValueOrDefault();
			double c = s.CoreMhz.GetValueOrDefault();
			double m = s.MemMhz.GetValueOrDefault();
			double p = s.PowerW.GetValueOrDefault();
			tMin = Math.Min(tMin, t); tMax = Math.Max(tMax, t);
			cMin = Math.Min(cMin, c); cMax = Math.Max(cMax, c);
			mMin = Math.Min(mMin, m); mMax = Math.Max(mMax, m);
			pMin = Math.Min(pMin, p); pMax = Math.Max(pMax, p);
		}
		if (tMax - tMin > maxTempRangeC)
		{
			why = "temperature moved " + (tMax - tMin).ToString("0.0") + "C";
			return false;
		}
		if (RangeFrac(cMin, cMax) > maxClockRangeFrac)
		{
			why = "core clock moved " + (cMax - cMin).ToString("0") + "MHz";
			return false;
		}
		if (RangeFrac(mMin, mMax) > maxMemRangeFrac)
		{
			why = "memory clock moved " + (mMax - mMin).ToString("0") + "MHz";
			return false;
		}
		double pMean = (pMin + pMax) / 2.0;
		if (pMax - pMin > Math.Max(powerFloorW, pMean * powerFrac))
		{
			why = "power moved " + (pMax - pMin).ToString("0.0") + "W";
			return false;
		}
		why = "steady: temp " + tMin.ToString("0.0") + "-" + tMax.ToString("0.0") + "C, clk " + cMin.ToString("0") + "-" + cMax.ToString("0") + "MHz, mem " + mMin.ToString("0") + "-" + mMax.ToString("0") + "MHz, power " + pMin.ToString("0") + "-" + pMax.ToString("0") + "W";
		return true;
	}

	private static double RangeFrac(double min, double max)
	{
		double mean = (min + max) / 2.0;
		if (mean <= 0.0)
		{
			return double.MaxValue;
		}
		return (max - min) / mean;
	}
}
