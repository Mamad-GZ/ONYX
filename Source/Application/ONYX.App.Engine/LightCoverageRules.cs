using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Engine;

internal static class LightCoverageRules
{
	internal const int SettleMs = 2000;

	internal const int MinimumWindows = 8;

	internal const int SamplesPerWindow = 2;

	internal const double RequiredWindowShare = 0.8;

	internal static bool ValidSample(double clock, double mv, double load)
	{
		if (double.IsFinite(clock) && clock > 100.0 && double.IsFinite(mv) && mv >= 500.0 && double.IsFinite(load) && load > 0.0)
		{
			return load <= 100.0;
		}
		return false;
	}

	internal static bool EnoughWindows(int qualified, int expected)
	{
		if (expected >= 8 && qualified >= 8)
		{
			return (double)qualified >= Math.Ceiling((double)expected * 0.8);
		}
		return false;
	}

	internal static bool InTargetRegion(double clock, double heavyUpper, double heavyStep, double absoluteCeiling, double ceilingTolerance)
	{
		if (double.IsFinite(clock) && clock > 100.0)
		{
			if (!double.IsFinite(heavyUpper) || !(heavyUpper > 100.0) || !double.IsFinite(heavyStep) || !(heavyStep >= 0.0) || !(clock > heavyUpper + heavyStep))
			{
				if (double.IsFinite(absoluteCeiling) && absoluteCeiling > 100.0 && double.IsFinite(ceilingTolerance) && ceilingTolerance >= 0.0 && ceilingTolerance < absoluteCeiling)
				{
					return clock >= absoluteCeiling - ceilingTolerance;
				}
				return false;
			}
			return true;
		}
		return false;
	}

	private static bool Valid(LightCoverageEvidence? e, int seconds)
	{
		LightWorkTrace lightWorkTrace = e?.Trace;
		if ((object)lightWorkTrace == null || e.Samples == null || e.Samples.Length > 4096)
		{
			return false;
		}
		bool flag = lightWorkTrace.Version == 1;
		if (flag)
		{
			string workload = lightWorkTrace.Workload;
			flag = ((workload == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.btK() || workload == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.deG()) ? true : false);
		}
		if (flag && !string.IsNullOrWhiteSpace(lightWorkTrace.Adapter) && lightWorkTrace.AdapterLuid != 0L && lightWorkTrace.VendorId != 0 && lightWorkTrace.DeviceId != 0 && !string.IsNullOrWhiteSpace(e.TargetAdapter) && lightWorkTrace.StartedTick > 0 && lightWorkTrace.EndedTick > lightWorkTrace.StartedTick && double.IsFinite(lightWorkTrace.Seconds) && Math.Abs(lightWorkTrace.Seconds - (double)seconds) <= 0.01 && lightWorkTrace.EndedTick - lightWorkTrace.StartedTick >= (long)seconds * 1000L - 250)
		{
			return lightWorkTrace.EndedTick - lightWorkTrace.StartedTick <= (long)seconds * 1000L + 10000;
		}
		return false;
	}

	private static List<LightCoverageSample> Samples(LightCoverageEvidence e, int seconds)
	{
		long start = e.Trace.StartedTick + 2000;
		long end = Math.Min(e.Trace.EndedTick, e.Trace.StartedTick + (long)seconds * 1000L);
		return e.Samples.Where((LightCoverageSample s) => s.ReadStartTick >= start && s.ReadEndTick >= s.ReadStartTick && s.ReadEndTick <= end && s.ReadEndTick - s.ReadStartTick <= 500 && ValidSample(((double?)s.Mhz).GetValueOrDefault(double.NaN), ((double?)s.Mv).GetValueOrDefault(double.NaN), ((double?)s.LoadPct).GetValueOrDefault(double.NaN))).ToList();
	}

	private static int Windows(LightCoverageEvidence e, IEnumerable<LightCoverageSample> samples, double floor)
	{
		return (from s in samples
			where (double?)s.Mhz >= floor
			group s by (s.ReadStartTick - e.Trace.StartedTick - 2000) / 1000).Count((IGrouping<long, LightCoverageSample> g) => g.Select((LightCoverageSample s) => s.ReadStartTick).Distinct().Count() >= 2);
	}

	internal static bool Covered(LightCoverageEvidence? reference, LightCoverageEvidence? candidate, double heavyClock, int seconds, out string why, double? absoluteCeilingMhz = null, double ceilingToleranceMhz = 0.0, double? heavyClockStep = null)
	{
		bool candidateClockShortfall;
		return Covered(reference, candidate, heavyClock, seconds, out why, out candidateClockShortfall, absoluteCeilingMhz, ceilingToleranceMhz, heavyClockStep);
	}

	internal static bool Covered(LightCoverageEvidence? reference, LightCoverageEvidence? candidate, double heavyClock, int seconds, out string why, out bool candidateClockShortfall, double? absoluteCeilingMhz, double ceilingToleranceMhz, double? heavyClockStep)
	{
		candidateClockShortfall = false;
		why = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eRr();
		if (!Valid(reference, seconds) || !Valid(candidate, seconds))
		{
			return false;
		}
		if (reference.Trace.AdapterLuid != candidate.Trace.AdapterLuid || reference.Trace.VendorId != candidate.Trace.VendorId || reference.Trace.DeviceId != candidate.Trace.DeviceId || reference.Trace.SubSystemId != candidate.Trace.SubSystemId || reference.Trace.Adapter != candidate.Trace.Adapter || reference.TargetAdapter != candidate.TargetAdapter || reference.Trace.Workload != candidate.Trace.Workload || candidate.Trace.StartedTick <= reference.Trace.EndedTick)
		{
			why = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eRS();
			return false;
		}
		int num = seconds - 2;
		if (!TryCoverageTarget(reference, heavyClock, seconds, out var target, out why, absoluteCeilingMhz, ceilingToleranceMhz, heavyClockStep))
		{
			return false;
		}
		List<LightCoverageSample> samples = Samples(candidate, seconds);
		int num2 = Windows(candidate, samples, target);
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(80, 3);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eRs());
		defaultInterpolatedStringHandler.AppendFormatted(num2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
		defaultInterpolatedStringHandler.AppendFormatted(num);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eRT());
		defaultInterpolatedStringHandler.AppendFormatted(target, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dGy());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eRt());
		why = defaultInterpolatedStringHandler.ToStringAndClear();
		if (EnoughWindows(num2, num))
		{
			return true;
		}
		candidateClockShortfall = EnoughWindows(Windows(candidate, samples, 0.0), num);
		return false;
	}

	internal static bool TryCoverageTarget(LightCoverageEvidence? reference, double heavyClock, int seconds, out double target, out string why, double? absoluteCeilingMhz = null, double ceilingToleranceMhz = 0.0, double? heavyClockStep = null)
	{
		if (TryReferenceTarget(reference, heavyClock, seconds, out target, out why, absoluteCeilingMhz, ceilingToleranceMhz, heavyClockStep))
		{
			double num = Math.BitIncrement(heavyClock + heavyClockStep.GetValueOrDefault(double.NaN));
			double valueOrDefault = absoluteCeilingMhz.GetValueOrDefault(double.NaN);
			double num2 = valueOrDefault - ceilingToleranceMhz;
			target = Math.Min(InTargetRegion(num, heavyClock, heavyClockStep.GetValueOrDefault(double.NaN), double.NaN, 0.0) ? num : double.PositiveInfinity, InTargetRegion(num2, double.NaN, double.NaN, valueOrDefault, ceilingToleranceMhz) ? num2 : double.PositiveInfinity);
			why = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eRU();
			return double.IsFinite(target);
		}
		if (!Valid(reference, seconds) || !EnoughWindows(Windows(reference, Samples(reference, seconds), 0.0), seconds - 2))
		{
			return false;
		}
		if (absoluteCeilingMhz.HasValue)
		{
			double valueOrDefault2 = absoluteCeilingMhz.GetValueOrDefault();
			double num3 = valueOrDefault2 - ceilingToleranceMhz;
			if (!InTargetRegion(num3, double.NaN, double.NaN, valueOrDefault2, ceilingToleranceMhz))
			{
				return false;
			}
			target = num3;
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(70, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eRu());
			defaultInterpolatedStringHandler.AppendFormatted(target, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aeb());
			why = defaultInterpolatedStringHandler.ToStringAndClear();
			return true;
		}
		if (double.IsFinite(heavyClock) && !(heavyClock <= 100.0) && heavyClockStep.HasValue)
		{
			double valueOrDefault3 = heavyClockStep.GetValueOrDefault();
			if (double.IsFinite(valueOrDefault3) && !(valueOrDefault3 < 0.0))
			{
				double num4 = heavyClock + valueOrDefault3;
				target = Math.BitIncrement(num4);
				if (!double.IsFinite(target))
				{
					return false;
				}
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(78, 1);
				defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eRV());
				defaultInterpolatedStringHandler2.AppendFormatted(num4, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dGy());
				defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eRv());
				why = defaultInterpolatedStringHandler2.ToStringAndClear();
				return true;
			}
		}
		return false;
	}

	internal static bool TryReferenceTarget(LightCoverageEvidence? reference, double heavyClock, int seconds, out double target, out string why, double? absoluteCeilingMhz = null, double ceilingToleranceMhz = 0.0, double? heavyClockStep = null)
	{
		target = 0.0;
		why = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eRW();
		if (!Valid(reference, seconds))
		{
			return false;
		}
		List<LightCoverageSample> list = (from s in Samples(reference, seconds)
			where InTargetRegion(((double?)s.Mhz).GetValueOrDefault(double.NaN), heavyClock, heavyClockStep.GetValueOrDefault(double.NaN), absoluteCeilingMhz.GetValueOrDefault(double.NaN), ceilingToleranceMhz)
			select s).ToList();
		double[] array = (from x in ((IEnumerable<LightCoverageSample>)list).Select((Func<LightCoverageSample, double>)((LightCoverageSample s) => s.Mhz.Value))
			orderby x
			select x).ToArray();
		if (array.Length == 0 || !EnoughWindows(Windows(reference, list, 0.0), seconds - 2))
		{
			why = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eRw();
			return false;
		}
		target = array[(array.Length - 1) / 4];
		return true;
	}
}
