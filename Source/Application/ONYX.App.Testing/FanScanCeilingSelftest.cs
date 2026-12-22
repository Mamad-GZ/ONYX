using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using ONYX.App.Engine;
using ONYX.App.Services;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Testing;

internal static class FanScanCeilingSelftest
{
	private const int Ceil = 86;

	internal static void Rows(Action<string, bool, string> S)
	{
		string arg = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.blP();
		(int, int)? tuple = Up(30, 0, first: true);
		bool hasValue = tuple.HasValue;
		int num29;
		if (hasValue)
		{
			if (hasValue)
			{
				(int, int) valueOrDefault = tuple.GetValueOrDefault();
				if (valueOrDefault.Item1 != 65 || valueOrDefault.Item2 != 100)
				{
					goto IL_14fe;
				}
			}
			tuple = Up(65, 1, first: false);
			hasValue = tuple.HasValue;
			if (hasValue)
			{
				if (hasValue)
				{
					(int, int) valueOrDefault2 = tuple.GetValueOrDefault();
					if (valueOrDefault2.Item1 != 75 || valueOrDefault2.Item2 != 100)
					{
						goto IL_14fe;
					}
				}
				tuple = Up(75, 2, first: false);
				hasValue = tuple.HasValue;
				if (hasValue)
				{
					if (hasValue)
					{
						(int, int) valueOrDefault3 = tuple.GetValueOrDefault();
						if (valueOrDefault3.Item1 != 85 || valueOrDefault3.Item2 != 100)
						{
							goto IL_14fe;
						}
					}
					if (!Up(85, 3, first: false).HasValue && !Up(85, 2, first: false).HasValue)
					{
						(int, int)? tuple2 = FanScanRules.StallStepUp(30, 90, 44.0, 0);
						hasValue = tuple2.HasValue;
						if (!hasValue)
						{
							num29 = 0;
						}
						else if (!hasValue)
						{
							num29 = 1;
						}
						else
						{
							(int, int) valueOrDefault4 = tuple2.GetValueOrDefault();
							num29 = ((valueOrDefault4.Item1 == 40 && valueOrDefault4.Item2 == 90) ? 1 : 0);
						}
						goto IL_1997;
					}
				}
			}
		}
		goto IL_14fe;
		IL_14fe:
		num29 = 0;
		goto IL_1997;
		IL_1071:
		string arg2;
		int num30;
		S(arg2, (byte)num30 != 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.blU());
		S(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.blu(), FanScanRules.CutOf(86.0, 90.0, 86, 110).GetValueOrDefault() == FanScanRules.ProbeEnd.Edge && FanScanRules.CutOf(86.0, null, 86, 110).GetValueOrDefault() == FanScanRules.ProbeEnd.Edge && FanScanRules.CutOf(85.9, 110.0, 86, 110).GetValueOrDefault() == FanScanRules.ProbeEnd.Hotspot && !FanScanRules.CutOf(85.9, 109.9, 86, 110).HasValue && !FanScanRules.CutOf(91.9, 100.0, 92, 110).HasValue && FanScanRules.IsBound(FanScanRules.ProbeEnd.Edge) && FanScanRules.IsBound(FanScanRules.ProbeEnd.Hotspot) && !FanScanRules.IsBound(FanScanRules.ProbeEnd.Blind) && !FanScanRules.IsBound(FanScanRules.ProbeEnd.Clean), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.blV());
		double[] array14 = new double[11]
		{
			83.0, 83.5, 84.0, 84.0, 84.5, 85.0, 85.0, 85.5, 86.0, 86.0,
			86.5
		};
		double[] array15 = new double[6] { 83.5, 86.6, 85.0, 84.0, 83.0, 82.0 };
		S(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.blv(), ConfirmAt(array14) == 18 && ConfirmAt(array15) == -1 && ConfirmAt(new double[4] { 86.0, 85.9, 86.0, 85.9 }) == -1 && ConfirmAt(array15, eachSampleFresh: true) == 3, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.blW());
		S(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.blw(), ConfirmAt(new double[2] { 84.0, 86.4 }, eachSampleFresh: false, 8) == 14 && !FanScanRules.CutConfirmed(1, 2999L) && FanScanRules.CutConfirmed(1, 3000L) && FanScanRules.CutConfirmed(2, 0L), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.blX());
		S(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.blx(), FanScanRules.CensoredFloor(86.8, 30.0, 30, 86) == 86.8 && FanScanRules.CensoredFloor(85.8, 30.0, 30, 86) == 86.0 && FanScanRules.CensoredFloor(85.8, 30.0, null, 86) == 85.8 && FanScanRules.CensoredFloor(80.5, 46.0, 30, 86) == 80.5 && FanScanRules.CensoredFloor(82.5, 53.0, 53, 86) == 86.0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.blY());
		(int, int, bool) tuple3 = FanScanRules.SpinEvidence(new(int, bool, bool)[2]
		{
			(30, false, true),
			(65, false, true)
		});
		(int, int, bool) tuple4 = FanScanRules.SpinEvidence(new(int, bool, bool)[3]
		{
			(30, true, false),
			(40, false, true),
			(70, false, true)
		});
		(int, int, bool) tuple5 = FanScanRules.SpinEvidence(new(int, bool, bool)[3]
		{
			(30, true, false),
			(40, true, false),
			(50, false, true)
		});
		string arg3 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bly();
		(int, int, bool) tuple6 = tuple3;
		int num31;
		if (tuple6.Item1 == 30 && tuple6.Item2 == 0 && tuple6.Item3 && Nx(0, tuple3) == 0 && Nx(40, tuple3) == 0)
		{
			tuple6 = tuple4;
			if (tuple6.Item1 == 40 && tuple6.Item2 == 1 && tuple6.Item3 && Nx(0, tuple4) == 40)
			{
				tuple6 = tuple5;
				if (tuple6.Item1 == 50 && tuple6.Item2 == 2 && tuple6.Item3 && Nx(0, tuple5) == 50 && GpuFanCurveService.NextScanMinSpin(0, 70, 1, finalLowSpun: true) == 70)
				{
					tuple6 = FanScanRules.SpinEvidence(Array.Empty<(int, bool, bool)>());
					num31 = ((tuple6.Item1 == 0 && tuple6.Item2 == 0 && !tuple6.Item3) ? 1 : 0);
					goto IL_09e2;
				}
			}
		}
		num31 = 0;
		goto IL_09e2;
		IL_20a2:
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(103, 1);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bMV());
		FanKnee.Set? set;
		defaultInterpolatedStringHandler.AppendFormatted(set?.Cool.Pct ?? 0.0);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bMv());
		string arg4;
		int num32;
		S(arg4, (byte)num32 != 0, defaultInterpolatedStringHandler.ToStringAndClear() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bMW());
		(int ProbeMs, int SettleCapMs) probeTimingMs = GpuFanCurveService.ProbeTimingMs;
		int item = probeTimingMs.ProbeMs;
		int item2 = probeTimingMs.SettleCapMs;
		(int AutoMs, double KickSec, int KickPct) probeRetryTiming = GpuFanCurveService.ProbeRetryTiming;
		int item3 = probeRetryTiming.AutoMs;
		double item4 = probeRetryTiming.KickSec;
		double worstCallSec = NetworkHelperClient.WorstCallSec;
		double num33 = (double)item / 1000.0;
		double num34 = (double)item2 / 1000.0;
		double num35 = 3.0;
		double num36 = GpuFanCurveService.RampAndPowerSecForTest + (double)item3 / 1000.0;
		double num37 = FanScanRules.WorstScanSeconds(GpuFanCurveService.RampAndPowerSecForTest, item3, item, item2, item4, worstCallSec);
		double num38 = num36 + (num35 + 1.0) * num33 + (num35 - 1.0) * (item4 + num34) + num34 + 2.0 * (num34 + num33) + 60.0 + (1.0 + 2.0 * num35 + 1.0 + 1.0 + 1.0) * worstCallSec;
		double num39 = num36 + num35 * num33 + (num35 - 1.0) * (item4 + num34) + 3.0 * (num34 + num33) + 60.0 + (1.0 + 2.0 * (num35 - 1.0) + 1.0 + 1.0 + 1.0 + 1.0) * worstCallSec;
		double num40 = num38 + 3.0 * (num34 + num33 + 2.0 * worstCallSec);
		string arg5 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bMw();
		bool arg6 = num38 <= num37 + 1E-09 && num39 <= num37 + 1E-09 && num37 <= (double)GpuFanCurveService.BurnSecondsForTest && num40 > (double)GpuFanCurveService.BurnSecondsForTest;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(251, 5);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bMX());
		defaultInterpolatedStringHandler.AppendFormatted(num38, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ui());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bMx());
		defaultInterpolatedStringHandler.AppendFormatted(num39, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ui());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bMY());
		defaultInterpolatedStringHandler.AppendFormatted(num37, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ui());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bMy());
		defaultInterpolatedStringHandler.AppendFormatted(GpuFanCurveService.BurnSecondsForTest);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BSO());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bMZ());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bMz());
		defaultInterpolatedStringHandler.AppendFormatted(num40, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ui());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bmA());
		S(arg5, arg6, defaultInterpolatedStringHandler.ToStringAndClear());
		long num41 = (long)item2 + 1000L;
		string arg7 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bma();
		bool arg8 = num41 < 45000 && 2L * (long)item2 + 1000 >= 45000;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(56, 3);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bmB());
		defaultInterpolatedStringHandler.AppendFormatted(item2 / 1000);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bmb());
		defaultInterpolatedStringHandler.AppendFormatted((double)num41 / 1000.0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ui());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHO());
		defaultInterpolatedStringHandler.AppendFormatted(45);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BSO());
		S(arg7, arg8, defaultInterpolatedStringHandler.ToStringAndClear() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bmC());
		S(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bmc(), !((FanScanRules.AbortKind[])Enum.GetValues(typeof(FanScanRules.AbortKind))).Any((FanScanRules.AbortKind k) => H(k).Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.faU(), StringComparison.Ordinal)) && H(FanScanRules.AbortKind.HotEvenAtHighFan).Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ahg(), StringComparison.Ordinal) && H(FanScanRules.AbortKind.HotEvenAtHighFan) != H(FanScanRules.AbortKind.CardTooHot) && H(FanScanRules.AbortKind.HotspotAtLimit).Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bmD(), StringComparison.Ordinal) && !H(FanScanRules.AbortKind.HotspotAtLimit).Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bmd(), StringComparison.Ordinal) && H(FanScanRules.AbortKind.SensorDropped).Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bmE(), StringComparison.Ordinal) && H(FanScanRules.AbortKind.SensorDropped) != H(FanScanRules.AbortKind.SensorUnreadable) && !H(FanScanRules.AbortKind.NoSteadyTemp).Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bme(), StringComparison.Ordinal), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bmF());
		return;
		IL_06ee:
		string arg9;
		int num42;
		S(arg9, (byte)num42 != 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bMj());
		double[] array16 = Enumerable.Repeat(109.0, 32).ToArray();
		double[] array17 = PerSec((int t) => Math.Round((t < 15) ? 86.0 : (86.0 - 7.299999999999997 * (1.0 - Math.Exp((double)(-(t - 15)) / 79.0)))));
		double[] array18 = Enumerable.Repeat(86.0, 32).ToArray();
		double[] array19 = Enumerable.Repeat(108.0, 29).Concat(new double[3] { 111.0, 111.0, 111.0 }).ToArray();
		double[] array20 = Enumerable.Repeat(110.0, 24).Concat(new double[8] { 111.0, 111.0, 111.0, 111.0, 111.0, 109.0, 109.0, 109.0 }).ToArray();
		double[] array21 = (from i in Enumerable.Range(0, 29)
			select (i % 2 == 0) ? 86.0 : 85.0).Concat(new double[3] { 84.0, 85.0, 85.0 }).ToArray();
		double[] array22 = Enumerable.Repeat(86.0, 28).Concat(Enumerable.Repeat(85.0, 4)).ToArray();
		double[] array23 = Enumerable.Repeat(86.0, 27).Concat(Enumerable.Repeat(85.0, 5)).ToArray();
		S(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bMK(), FanScanRules.SettleVerdict(new FanScanRules.SettleSample[3]
		{
			Nil(500L),
			Nil(1000L),
			Nil(1500L)
		}, 1500L, 30000, 86, 110, junctionCut: false, 3).GetValueOrDefault() == FanScanRules.SettleEnd.Blind && !FanScanRules.SettleVerdict(new FanScanRules.SettleSample[2]
		{
			Nil(500L),
			Nil(1000L)
		}, 1000L, 30000, 86, 110, junctionCut: false, 3).HasValue, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bMk());
		string arg10 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bML();
		double[] array24 = array16;
		(FanScanRules.SettleEnd?, long) tuple7 = Run(Field(array18, null, array24));
		int num43;
		if (tuple7.Item1.GetValueOrDefault() == FanScanRules.SettleEnd.Stuck && tuple7.Item2 == 30000)
		{
			array24 = array16;
			tuple7 = Run(Field(array18, null, array24), junctionCut: true);
			if (tuple7.Item1.GetValueOrDefault() == FanScanRules.SettleEnd.HotspotStuck && tuple7.Item2 == 30000)
			{
				array24 = array16;
				tuple7 = Run(Field(array17, null, array24));
				num43 = ((tuple7.Item1.GetValueOrDefault() == FanScanRules.SettleEnd.Falling && tuple7.Item2 == 30000) ? 1 : 0);
				goto IL_0164;
			}
		}
		num43 = 0;
		goto IL_0164;
		IL_0540:
		string arg11;
		int num44;
		S(arg11, (byte)num44 != 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bMh());
		double[] jit = new double[10] { 2.5, -2.0, 1.0, -1.5, 3.0, -2.5, 0.5, -1.0, 2.0, -3.0 };
		double[] array25 = PerSec((int t) => Math.Round(61.5 + 11.5 * Math.Exp((double)(-t) / 42.0)));
		double[] array26 = array25.Select((double e, int i) => e + 36.0 + jit[i % jit.Length]).ToArray();
		string arg12 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bMI();
		array24 = array26;
		tuple7 = Run(Field(array25, null, array24), junctionCut: true);
		int num45;
		if (tuple7.Item1 == FanScanRules.SettleEnd.Cool && tuple7.Item2 == 6500)
		{
			double[] array27 = Enumerable.Repeat(70.0, 32).ToArray();
			array24 = (from i in Enumerable.Range(0, 32)
				select 109.0 + ((i % 2 == 1) ? 0.8 : (-0.6))).ToArray();
			tuple7 = Run(Field(array27, null, array24), junctionCut: true);
			if (tuple7.Item1.GetValueOrDefault() == FanScanRules.SettleEnd.HotspotStuck && tuple7.Item2 == 30000)
			{
				tuple7 = Run(Field(PerSec((int t) => Math.Round(86.0 - 0.1 * (double)t)), 110.5));
				num45 = ((tuple7.Item1.GetValueOrDefault() == FanScanRules.SettleEnd.HotspotStuck && tuple7.Item2 == 30000) ? 1 : 0);
				goto IL_1de7;
			}
		}
		num45 = 0;
		goto IL_1de7;
		IL_209a:
		num30 = 0;
		goto IL_1071;
		IL_1506:
		string arg13;
		int num46;
		S(arg13, (byte)num46 != 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bMR());
		int num47 = 0;
		int num48 = 0;
		int num49 = 0;
		array24 = new double[6] { 35.0, 45.0, 55.0, 65.0, 75.0, 85.0 };
		double[] array28 = array24;
		foreach (double fLo in array28)
		{
			double[] array29 = new double[5] { 20.0, 60.0, 120.0, 250.0, 500.0 };
			foreach (double b2 in array29)
			{
				double[] array30 = new double[4] { 62.0, 72.0, 80.0, 86.0 };
				foreach (double tLo in array30)
				{
					int[] array31 = new int[4] { 0, 1, 2, 3 };
					foreach (int num51 in array31)
					{
						double num52 = (fLo + 100.0) / 2.0;
						(double, double)[] array32 = new(double, double)[3]
						{
							(fLo, T(fLo)),
							(num52, T(num52)),
							(100.0, T(100.0))
						};
						double num53 = num51 switch
						{
							0 => 0.0, 
							1 => fLo, 
							2 => num52, 
							_ => 100.0, 
						};
						num49++;
						FanKnee.Curve? curve = FanKnee.Fit(array32);
						if (!curve.HasValue)
						{
							continue;
						}
						FanKnee.Curve valueOrDefault5 = curve.GetValueOrDefault();
						FanKnee.Set? set2 = FanKnee.Profiles(array32, 0.0, num53);
						if (!set2.HasValue)
						{
							continue;
						}
						FanKnee.Set valueOrDefault6 = set2.GetValueOrDefault();
						if (!(valueOrDefault5.T(fLo) - valueOrDefault5.T(100.0) >= 4.0) && !valueOrDefault6.Flat)
						{
							num47++;
							double value = Math.Max((num53 > 0.0) ? Math.Max(num53, fLo) : FanKnee.KneeFan(valueOrDefault5, fLo, 1.5, weighted: false), fLo);
							if (valueOrDefault6.Silent.Pct < fLo - 0.05 || valueOrDefault6.Balanced.Pct < fLo - 0.05 || valueOrDefault6.Cool.Pct < Math.Round(value, 1) - 0.05)
							{
								num48++;
							}
						}
					}
					double T(double f)
					{
						return tLo + b2 * (Math.Pow(f, -0.6) - Math.Pow(fLo, -0.6));
					}
				}
			}
		}
		string arg14 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bMr();
		bool arg15 = num48 == 0 && num47 > 100;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(265, 3);
		defaultInterpolatedStringHandler.AppendFormatted(num49);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bMS());
		defaultInterpolatedStringHandler.AppendFormatted(num47);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bMs());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bMT());
		defaultInterpolatedStringHandler.AppendFormatted(num48);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bMt());
		S(arg14, arg15, defaultInterpolatedStringHandler.ToStringAndClear() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bMU());
		set = FanKnee.Profiles(new(double, double)[3]
		{
			(40.0, 50.0),
			(70.0, 47.5),
			(100.0, 46.5)
		}, 0.0, 80.0);
		arg4 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bMu();
		if (set.HasValue)
		{
			FanKnee.Set valueOrDefault7 = set.GetValueOrDefault();
			if (!valueOrDefault7.Flat && valueOrDefault7.Silent.Pct == 40.0 && valueOrDefault7.Cool.Pct < 80.0)
			{
				num32 = ((valueOrDefault7.Cool.Pct >= 40.0) ? 1 : 0);
				goto IL_20a2;
			}
		}
		num32 = 0;
		goto IL_20a2;
		IL_1de7:
		S(arg12, (byte)num45 != 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bMi());
		double[] array33 = PerSec((int t) => Math.Round((t < 15) ? 86.0 : (86.0 - 7.299999999999997 * (1.0 - Math.Exp((double)(-(t - 15)) / 79.0)))));
		double[] array34 = new double[32]
		{
			85.0, 85.0, 85.0, 84.0, 85.0, 85.0, 86.0, 85.0, 85.0, 85.0,
			85.0, 84.0, 85.0, 85.0, 86.0, 85.0, 85.0, 85.0, 85.0, 84.0,
			85.0, 85.0, 86.0, 85.0, 85.0, 85.0, 85.0, 84.0, 85.0, 85.0,
			86.0, 85.0
		};
		double[] array35 = new double[1] { 87.0 }.Concat(from i in Enumerable.Range(1, 31)
			select (i % 3 == 0) ? 85.0 : 86.0).ToArray();
		double[] array36 = new double[4] { 86.0, 85.0, 85.0, 84.0 }.Concat(Enumerable.Repeat(85.0, 25)).Concat(new double[3] { 86.0, 86.0, 86.0 }).ToArray();
		double[] array37 = PerSec((int t) => Math.Round((t < 15) ? 86.3 : (83.0 + 3.3 * Math.Exp((double)(-(t - 15)) / 65.0))));
		double[] array38 = new double[10] { 86.0, 86.0, 86.0, 85.0, 85.0, 85.0, 84.0, 84.0, 84.0, 83.0 };
		arg9 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bMJ();
		tuple7 = Run(Field(array33));
		if (tuple7.Item1.GetValueOrDefault() == FanScanRules.SettleEnd.Falling && tuple7.Item2 == 30000)
		{
			tuple7 = Run(Field(array38));
			if (tuple7.Item1 == FanScanRules.SettleEnd.Cool && tuple7.Item2 == 7500)
			{
				tuple7 = Run(Field(array34));
				if (tuple7.Item1.GetValueOrDefault() == FanScanRules.SettleEnd.Stuck && tuple7.Item2 == 30000)
				{
					tuple7 = Run(Field(array35));
					if (tuple7.Item1.GetValueOrDefault() == FanScanRules.SettleEnd.Stuck && tuple7.Item2 == 30000)
					{
						tuple7 = Run(Field(array36));
						if (tuple7.Item1.GetValueOrDefault() == FanScanRules.SettleEnd.Stuck && tuple7.Item2 == 30000)
						{
							tuple7 = Run(Field(array37));
							if (tuple7.Item1.GetValueOrDefault() == FanScanRules.SettleEnd.Stuck && tuple7.Item2 == 30000)
							{
								num42 = ((!FanScanRules.EdgeFalling(new List<FanScanRules.SettleSample>(), 86)) ? 1 : 0);
								goto IL_06ee;
							}
						}
					}
				}
			}
		}
		num42 = 0;
		goto IL_06ee;
		IL_09e2:
		S(arg3, (byte)num31 != 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.blZ());
		S(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.blz(), FanScanRules.MidProbe(65, 100, 16).GetValueOrDefault() == 83 && FanScanRules.MidProbe(77, 100, 16).GetValueOrDefault() == 89 && FanScanRules.MidProbe(82, 100, 16).GetValueOrDefault() == 91 && FanScanRules.MidProbe(84, 100, 16).GetValueOrDefault() == 92 && !FanScanRules.MidProbe(85, 100, 16).HasValue && !FanScanRules.MidProbe(77, 100).HasValue && FanScanRules.MidProbe(30, 90).GetValueOrDefault() == 60 && FanScanRules.MidProbe(47, 100).GetValueOrDefault() == 74, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bMA());
		string arg16 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bMa();
		FanScanRules.SettleEnd? item5 = Run(Field(new double[1] { 86.0 })).End;
		S(arg16, !item5.HasValue, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bMB());
		int num54 = 0;
		int num55 = 0;
		for (int b = 55; b <= 91; b++)
		{
			int pat;
			for (pat = 0; pat < 4; pat++)
			{
				bool[] array39 = new bool[2] { false, true };
				foreach (bool junctionCut2 in array39)
				{
					double?[] array40 = new double?[4] { null, 100.0, 108.5, 112.0 };
					foreach (double? num56 in array40)
					{
						num55++;
						var (settleEnd, num57) = Run(Field((from i in Enumerable.Range(0, 32)
							select (double)(b + ((pat == 1) ? (i % 3 - 1) : ((pat == 2 && i % 5 == 0) ? 1 : 0))) + ((pat == 3) ? (0.3 * (double)i) : 0.0)).ToArray(), num56), junctionCut2);
						if (!settleEnd.HasValue || num57 > 30000)
						{
							num54++;
						}
					}
				}
			}
		}
		string arg17 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bMb();
		bool arg18 = num54 == 0 && num55 > 1000;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(196, 3);
		defaultInterpolatedStringHandler.AppendFormatted(num55);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bMC());
		defaultInterpolatedStringHandler.AppendFormatted(30);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bMc());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bMD());
		defaultInterpolatedStringHandler.AppendFormatted(num54);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bMd());
		S(arg17, arg18, defaultInterpolatedStringHandler.ToStringAndClear());
		string arg19 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bME();
		tuple7 = Run(Field(new double[2] { 70.0, 70.0 }));
		S(arg19, tuple7.Item1 == FanScanRules.SettleEnd.Cool && tuple7.Item2 == 1500, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bMe());
		string arg20 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bMF();
		int num58;
		if (Run(Field(new double[2] { 84.0, 84.0 })).End == FanScanRules.SettleEnd.Cool)
		{
			item5 = Run(Field(Enumerable.Repeat(84.1, 4).ToArray())).End;
			num58 = ((!item5.HasValue) ? 1 : 0);
		}
		else
		{
			num58 = 0;
		}
		S(arg20, (byte)num58 != 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bMf());
		string arg21 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bMG();
		item5 = Run(Field(new double[4] { 86.0, 84.0, 86.0, 86.0 })).End;
		S(arg21, !item5.HasValue && FanScanRules.SettleVerdict((from x in Field(new double[2] { 86.0, 84.0 })
			select x with
			{
				Fresh = true
			}).ToList(), 2000L, 30000, 86, 110, junctionCut: false, 3) == FanScanRules.SettleEnd.Cool, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bMg());
		arg11 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bMH();
		double[] array41 = new double[3] { 85.0, 84.0, 84.0 };
		array24 = new double[3] { 110.0, 109.0, 109.0 };
		tuple7 = Run(Field(array41, null, array24));
		if (tuple7.Item1 == FanScanRules.SettleEnd.Cool && tuple7.Item2 == 2500)
		{
			double[] array42 = new double[4] { 85.0, 84.0, 84.0, 84.0 };
			array24 = new double[4] { 110.0, 109.0, 109.0, 109.0 };
			item5 = Run(Field(array42, null, array24), junctionCut: true).End;
			if (!item5.HasValue)
			{
				double[] array43 = new double[3] { 80.0, 79.0, 79.0 };
				array24 = new double[3] { 110.0, 107.0, 107.0 };
				tuple7 = Run(Field(array43, null, array24), junctionCut: true);
				num44 = ((tuple7.Item1 == FanScanRules.SettleEnd.Cool && tuple7.Item2 == 2500) ? 1 : 0);
				goto IL_0540;
			}
		}
		num44 = 0;
		goto IL_0540;
		IL_1997:
		S(arg, (byte)num29 != 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.blp());
		string arg22 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.blQ();
		tuple = Up(40, 0, first: true);
		hasValue = tuple.HasValue;
		int num59;
		if (hasValue)
		{
			if (hasValue)
			{
				(int, int) valueOrDefault8 = tuple.GetValueOrDefault();
				if (valueOrDefault8.Item1 != 70 || valueOrDefault8.Item2 != 100)
				{
					goto IL_015c;
				}
			}
			tuple = Up(47, 0, first: true);
			hasValue = tuple.HasValue;
			if (hasValue)
			{
				if (hasValue)
				{
					(int, int) valueOrDefault9 = tuple.GetValueOrDefault();
					if (valueOrDefault9.Item1 != 74 || valueOrDefault9.Item2 != 100)
					{
						goto IL_015c;
					}
				}
				tuple = Up(53, 0, first: true);
				hasValue = tuple.HasValue;
				if (hasValue)
				{
					if (hasValue)
					{
						(int, int) valueOrDefault10 = tuple.GetValueOrDefault();
						if (valueOrDefault10.Item1 != 77 || valueOrDefault10.Item2 != 100)
						{
							goto IL_015c;
						}
					}
					tuple = Up(64, 0, first: true);
					hasValue = tuple.HasValue;
					if (hasValue)
					{
						if (hasValue)
						{
							(int, int) valueOrDefault11 = tuple.GetValueOrDefault();
							if (valueOrDefault11.Item1 != 82 || valueOrDefault11.Item2 != 100)
							{
								goto IL_015c;
							}
						}
						tuple = Up(65, 0, first: true);
						hasValue = tuple.HasValue;
						if (hasValue)
						{
							if (hasValue)
							{
								(int, int) valueOrDefault12 = tuple.GetValueOrDefault();
								if (valueOrDefault12.Item1 != 83 || valueOrDefault12.Item2 != 100)
								{
									goto IL_015c;
								}
							}
							tuple = Up(74, 0, first: true);
							hasValue = tuple.HasValue;
							if (hasValue)
							{
								if (hasValue)
								{
									(int, int) valueOrDefault13 = tuple.GetValueOrDefault();
									if (valueOrDefault13.Item1 != 87 || valueOrDefault13.Item2 != 100)
									{
										goto IL_015c;
									}
								}
								num59 = ((!Up(81, 0, first: true).HasValue) ? 1 : 0);
								goto IL_1b47;
							}
						}
					}
				}
			}
		}
		goto IL_015c;
		IL_0164:
		S(arg10, (byte)num43 != 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bMl());
		string arg23 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bMM();
		array24 = array19;
		tuple7 = Run(Field(array18, null, array24));
		int num60;
		if (tuple7.Item1.GetValueOrDefault() == FanScanRules.SettleEnd.Stuck && tuple7.Item2 == 30000)
		{
			array24 = array20;
			tuple7 = Run(Field(array18, null, array24));
			num60 = ((tuple7.Item1.GetValueOrDefault() == FanScanRules.SettleEnd.HotspotStuck && tuple7.Item2 == 30000) ? 1 : 0);
		}
		else
		{
			num60 = 0;
		}
		S(arg23, (byte)num60 != 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bMm());
		string arg24 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bMN();
		tuple7 = Run(Field(array21));
		S(arg24, tuple7.Item1.GetValueOrDefault() == FanScanRules.SettleEnd.Falling && tuple7.Item2 == 30000, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bMn());
		string arg25 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bMO();
		tuple7 = Run(Field(array22));
		int num61;
		if (tuple7.Item1.GetValueOrDefault() == FanScanRules.SettleEnd.Stuck && tuple7.Item2 == 30000)
		{
			tuple7 = Run(Field(array23));
			num61 = ((tuple7.Item1.GetValueOrDefault() == FanScanRules.SettleEnd.Falling && tuple7.Item2 == 30000) ? 1 : 0);
		}
		else
		{
			num61 = 0;
		}
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(195, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bMo());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bMP());
		defaultInterpolatedStringHandler.AppendFormatted(20);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bMp());
		defaultInterpolatedStringHandler.AppendFormatted(45.0);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bMQ());
		S(arg25, (byte)num61 != 0, defaultInterpolatedStringHandler.ToStringAndClear());
		arg13 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bMq();
		if (FanKnee.FlatSpanFor(30.0) == 4.0 && FanKnee.FlatSpanFor(20.0) == 4.0 && Math.Abs(FanKnee.FlatSpanFor(77.0) - 0.641) < 0.005)
		{
			FanKnee.Set? set3 = P(new(double, double)[3]
			{
				(75.0, 82.0),
				(88.0, 80.3),
				(100.0, 79.0)
			});
			if (set3.HasValue && !set3.GetValueOrDefault().Flat)
			{
				set3 = P(new(double, double)[3]
				{
					(30.0, 70.0),
					(60.0, 69.0),
					(90.0, 68.5)
				});
				if (set3.HasValue && set3.GetValueOrDefault().Flat)
				{
					num46 = ((P(new(double, double)[2]
					{
						(70.0, 75.0),
						(100.0, 74.6)
					})?.Flat ?? false) ? 1 : 0);
					goto IL_1506;
				}
			}
		}
		num46 = 0;
		goto IL_1506;
		IL_015c:
		num59 = 0;
		goto IL_1b47;
		IL_1b47:
		S(arg22, (byte)num59 != 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.blq());
		int num62 = 0;
		int num63 = 0;
		(int, int) tuple9 = default((int, int));
		for (int num64 = 1; num64 <= 99; num64++)
		{
			for (int num65 = 0; num65 <= 4; num65++)
			{
				bool[] array39 = new bool[2] { true, false };
				foreach (bool flag in array39)
				{
					num63++;
					(int, int)? tuple10 = Up(num64, num65, flag);
					if (num65 >= 3 && tuple10.HasValue)
					{
						num62++;
					}
					if (tuple10.HasValue)
					{
						(int, int) valueOrDefault14 = tuple10.GetValueOrDefault();
						if (valueOrDefault14.Item1 <= num64 || valueOrDefault14.Item1 > 90 || valueOrDefault14.Item2 != 100)
						{
							num62++;
						}
					}
					int num66;
					if (tuple10.HasValue)
					{
						tuple9 = tuple10.GetValueOrDefault();
						num66 = 1;
					}
					else
					{
						num66 = 0;
					}
					if (((uint)num66 & (flag ? 1u : 0u)) != 0 && tuple9.Item1 != (int)Math.Round((double)(num64 + 100) / 2.0, MidpointRounding.AwayFromZero))
					{
						num62++;
					}
				}
			}
		}
		string arg26 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.blR();
		bool arg27 = num62 == 0 && num63 > 900;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(145, 4);
		defaultInterpolatedStringHandler.AppendFormatted(num63);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.blr());
		defaultInterpolatedStringHandler.AppendFormatted(90);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.blS());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bls());
		defaultInterpolatedStringHandler.AppendFormatted(3);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.blT());
		defaultInterpolatedStringHandler.AppendFormatted(num62);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHI());
		S(arg26, arg27, defaultInterpolatedStringHandler.ToStringAndClear());
		arg2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.blt();
		tuple = Up(40, 2, first: true);
		hasValue = tuple.HasValue;
		if (hasValue)
		{
			if (hasValue)
			{
				(int, int) valueOrDefault15 = tuple.GetValueOrDefault();
				if (valueOrDefault15.Item1 != 70 || valueOrDefault15.Item2 != 100)
				{
					goto IL_209a;
				}
			}
			if (!Up(40, 3, first: true).HasValue && !FanScanRules.StallStepUp(40, 90, 67.0, 3).HasValue)
			{
				(int, int)? tuple11 = FanScanRules.StallStepUp(40, 90, 67.0, 2);
				hasValue = tuple11.HasValue;
				if (!hasValue)
				{
					num30 = 0;
				}
				else if (!hasValue)
				{
					num30 = 1;
				}
				else
				{
					(int, int) valueOrDefault16 = tuple11.GetValueOrDefault();
					num30 = ((valueOrDefault16.Item1 == 50 && valueOrDefault16.Item2 == 90) ? 1 : 0);
				}
				goto IL_1071;
			}
		}
		goto IL_209a;
		static int ConfirmAt(double[] array12, bool eachSampleFresh = false, int repeats = 2)
		{
			int run = 0;
			long? num69 = null;
			int num70 = 0;
			foreach (double edgeC in array12)
			{
				int num72 = 0;
				while (num72 < repeats)
				{
					long num73 = (long)(num70 + 1) * 500L;
					if (FanScanRules.CutOf(edgeC, null, 86, 110).HasValue)
					{
						long valueOrDefault17 = num69.GetValueOrDefault();
						if (!num69.HasValue)
						{
							valueOrDefault17 = num73;
							num69 = valueOrDefault17;
						}
						run = FanScanRules.ConfirmRun(run, over: true, eachSampleFresh || num72 == 0);
						if (FanScanRules.CutConfirmed(run, num73 - num69.Value))
						{
							return num70;
						}
					}
					else
					{
						run = 0;
						num69 = null;
					}
					num72++;
					num70++;
				}
			}
			return -1;
		}
		static List<FanScanRules.SettleSample> Field(double[] array12, double? num28 = null, double[]? array13 = null)
		{
			List<FanScanRules.SettleSample> list2 = new List<FanScanRules.SettleSample>();
			for (int num67 = 0; num67 < array12.Length; num67++)
			{
				for (int num68 = 0; num68 < 2; num68++)
				{
					list2.Add(new FanScanRules.SettleSample((long)(num67 * 2 + num68 + 1) * 500L, array12[num67], (array13 != null) ? new double?(array13[num67]) : num28, num68 == 0));
				}
			}
			return list2;
		}
		static string H(FanScanRules.AbortKind k)
		{
			return FanScanRules.UserHeadline(k);
		}
		static FanScanRules.SettleSample Nil(long at)
		{
			return new FanScanRules.SettleSample(at, null, null, Fresh: true);
		}
		static int Nx(int prev, (int Low, int Ups, bool Spun) e)
		{
			return GpuFanCurveService.NextScanMinSpin(prev, e.Low, e.Ups, e.Spun);
		}
		static FanKnee.Set? P((double, double)[] pts)
		{
			return FanKnee.Profiles(pts, 0.0, 0.0);
		}
		static double[] PerSec(Func<int, double> f)
		{
			return Enumerable.Range(0, 32).Select(f).ToArray();
		}
		static (FanScanRules.SettleEnd? End, long AtMs) Run(List<FanScanRules.SettleSample> all, bool junctionCut = false)
		{
			List<FanScanRules.SettleSample> list = new List<FanScanRules.SettleSample>();
			foreach (FanScanRules.SettleSample item7 in all)
			{
				list.Add(item7);
				FanScanRules.SettleEnd? settleEnd2 = FanScanRules.SettleVerdict(list, item7.AtMs, 30000, 86, 110, junctionCut, 3);
				if (settleEnd2.HasValue)
				{
					return (End: settleEnd2.GetValueOrDefault(), AtMs: item7.AtMs);
				}
			}
			long item6 = ((all.Count > 0) ? all[all.Count - 1].AtMs : 0);
			return (End: null, AtMs: item6);
		}
		static (int, int)? Up(int lo, int n, bool first)
		{
			return FanScanRules.CeilingStepUp(lo, n, first);
		}
	}
}
