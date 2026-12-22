using System;
using System.Collections.Generic;
using System.Linq;
using ONYX.App.Services;

namespace ONYX.App.Engine;

internal static class NoiseRules
{
	internal static double C4(int n)
	{
		if (n > 2)
		{
			return n switch
			{
				3 => 0.8862, 
				4 => 0.9213, 
				5 => 0.94, 
				_ => 1.0 - 1.0 / (4.0 * (double)n), 
			};
		}
		return 0.7979;
	}

	internal static (double Mean, double Sd, double Min, double Max) Stat(IReadOnlyList<double> v)
	{
		if (v.Count == 0)
		{
			return (Mean: 0.0, Sd: 0.0, Min: 0.0, Max: 0.0);
		}
		double mean = v.Average();
		double item = ((v.Count > 1) ? Math.Sqrt(v.Sum((double x) => (x - mean) * (x - mean)) / (double)(v.Count - 1)) : 0.0);
		return (Mean: mean, Sd: item, Min: v.Min(), Max: v.Max());
	}

	internal static GpuTuneService.NoiseFloor Fresh(IReadOnlyList<BenchObserved> benches, bool pinned, EngineTuning.NoiseT tune)
	{
		List<double> list = new List<double>();
		List<double> list2 = new List<double>();
		List<double> list3 = new List<double>();
		List<double> list4 = new List<double>();
		List<double> list5 = new List<double>();
		List<double> list6 = new List<double>();
		List<double> list7 = new List<double>();
		foreach (BenchObserved bench in benches)
		{
			if (!bench.Died)
			{
				list.Add(bench.Score);
				float? watt = bench.Watt;
				if (watt.HasValue)
				{
					float valueOrDefault = watt.GetValueOrDefault();
					list2.Add(valueOrDefault);
				}
				watt = bench.EdgeC;
				if (watt.HasValue)
				{
					float valueOrDefault2 = watt.GetValueOrDefault();
					list3.Add(valueOrDefault2);
				}
				watt = bench.Mv;
				if (watt.HasValue)
				{
					float valueOrDefault3 = watt.GetValueOrDefault();
					list4.Add(valueOrDefault3);
				}
				watt = bench.MvStep;
				if (watt.HasValue)
				{
					float valueOrDefault4 = watt.GetValueOrDefault();
					list5.Add(valueOrDefault4);
				}
				watt = bench.EdgeStep;
				if (watt.HasValue)
				{
					float valueOrDefault5 = watt.GetValueOrDefault();
					list6.Add(valueOrDefault5);
				}
				watt = bench.WStep;
				if (watt.HasValue)
				{
					float valueOrDefault6 = watt.GetValueOrDefault();
					list7.Add(valueOrDefault6);
				}
			}
		}
		int count = list.Count;
		double num = C4(count);
		(double Mean, double Sd, double Min, double Max) tuple = Stat(list);
		double item = tuple.Mean;
		double item2 = tuple.Sd;
		double item3 = Stat(list2).Sd;
		double item4 = Stat(list3).Sd;
		double item5 = Stat(list4).Sd;
		return new GpuTuneService.NoiseFloor((item > 0.0) ? (item2 / num / item * 100.0) : 0.0, item3 / num, item4 / num, item5 / num, (list5.Count > 0) ? list5.Min() : 5.0, (list6.Count > 0) ? list6.Min() : 1.0, (list7.Count > 0) ? list7.Min() : 1.0, count >= 2, pinned, count, tune);
	}

	internal static GpuTuneService.NoiseFloor Winner(GpuTuneService.NoiseFloor fresh, GpuTuneService.NoiseFloor stored)
	{
		if (stored.Measured && fresh.Rank < stored.Rank)
		{
			return stored;
		}
		return fresh;
	}
}
