using System;
using System.Collections.Generic;

namespace ONYX.App.Engine;

/// <summary>
/// Adaptive early-stop decision for the fan scan's fixed-speed soak phases.
/// It only ever shortens a phase that has already settled: a minimum number of
/// samples, a flat recent window and a near-zero slope are all required.
/// </summary>
internal static class FanScanSampling
{
	internal const int MinSamples = 20;

	internal const int Window = 15;

	internal const double MaxRangeC = 0.5;

	internal const double MaxSlopeCPerSec = 0.03;

	internal static bool Settled(IReadOnlyList<double> samples)
	{
		return Settled(samples, MinSamples, Window, MaxRangeC, MaxSlopeCPerSec);
	}

	internal static bool Settled(IReadOnlyList<double> samples, int minSamples, int window, double maxRangeC, double maxSlopeCPerSec)
	{
		if (samples == null || samples.Count < Math.Max(minSamples, 3))
		{
			return false;
		}
		int count = Math.Min(window, samples.Count);
		int offset = samples.Count - count;
		double min = double.MaxValue;
		double max = double.MinValue;
		double sumX = 0.0;
		double sumY = 0.0;
		double sumXY = 0.0;
		double sumXX = 0.0;
		for (int i = 0; i < count; i++)
		{
			double y = samples[offset + i];
			if (!double.IsFinite(y))
			{
				return false;
			}
			min = Math.Min(min, y);
			max = Math.Max(max, y);
			sumX += i;
			sumY += y;
			sumXY += (double)i * y;
			sumXX += (double)i * i;
		}
		if (max - min > maxRangeC)
		{
			return false;
		}
		double denom = (double)count * sumXX - sumX * sumX;
		if (Math.Abs(denom) < 1e-9)
		{
			return false;
		}
		double slope = ((double)count * sumXY - sumX * sumY) / denom;
		return Math.Abs(slope) <= maxSlopeCPerSec;
	}
}
