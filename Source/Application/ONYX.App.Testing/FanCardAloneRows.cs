using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using ONYX.App.Engine;
using ONYX.App.Models;
using ONYX.App.Services;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Testing;

internal static class FanCardAloneRows
{
	private sealed record Plant(double LowPct, double LowT, double HighPct, double HighT, double BasePct, double BaseT, double K, double IdleC = 35.0, double ZeroBelowC = 50.0, double Scale = 1.0, double AmbientC = 0.0, double Bend = 0.0)
	{
		public double Slope => (HighT - LowT) / (HighPct - LowPct);

		public double Base(double duty)
		{
			double num = Math.Max(duty, 20.0);
			if (Bend <= 0.0)
			{
				return LowT + Slope * (num - LowPct);
			}
			double num2 = Math.Pow(LowPct, 0.0 - Bend);
			double num3 = Math.Pow(HighPct, 0.0 - Bend);
			double num4 = (LowT - HighT) / (num2 - num3);
			return HighT - num4 * num3 + num4 * Math.Pow(num, 0.0 - Bend);
		}

		public double Teq(double duty)
		{
			return IdleC + AmbientC + (Base(duty) - IdleC) * Scale;
		}

		public double Own(double t)
		{
			if (!(t < ZeroBelowC))
			{
				return Math.Clamp(BasePct + K * (t - BaseT), 30.0, 100.0);
			}
			return 0.0;
		}

		public (double T, double D) CardAlone()
		{
			double num = IdleC;
			double num2 = 110.0;
			for (int i = 0; i < 80; i++)
			{
				double num3 = (num + num2) / 2.0;
				if (num3 - Teq(Own(num3)) > 0.0)
				{
					num2 = num3;
				}
				else
				{
					num = num3;
				}
			}
			double num4 = (num + num2) / 2.0;
			return (T: num4, D: Own(num4));
		}

		public double LineAt(double pct)
		{
			return LowT + Slope * (pct - LowPct);
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fAz());
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ci());
			if (PrintMembers(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool PrintMembers(StringBuilder builder)
		{
			RuntimeHelpers.EnsureSufficientExecutionStack();
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.faA());
			builder.Append(LowPct.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.faa());
			builder.Append(LowT.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.faB());
			builder.Append(HighPct.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fab());
			builder.Append(HighT.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.faC());
			builder.Append(BasePct.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fac());
			builder.Append(BaseT.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Lp());
			builder.Append(K.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.faD());
			builder.Append(IdleC.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fad());
			builder.Append(ZeroBelowC.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.faE());
			builder.Append(Scale.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fae());
			builder.Append(AmbientC.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.faF());
			builder.Append(Bend.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.faf());
			builder.Append(Slope.ToString());
			return true;
		}
	}

	private sealed class Run
	{
		public double TakeoverAt = -1.0;

		public double OwnAtTakeover;

		public double FirstCmd = -1.0;

		public double MinCmdAfter = 999.0;

		public double MaxStepDown;

		public double MaxStepUp;

		public double Peak;

		public double TailT;

		public double TailFan;

		public int TailReversals;

		public int OverOwnBelowStart;

		public string FirstNote = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();

		public int LastCmd = -1;
	}

	private static string F(double v)
	{
		return v.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ui(), CultureInfo.InvariantCulture);
	}

	private static Plant Ticket19(double k = 2.05)
	{
		return new Plant(40.0, 79.0, 90.0, 62.6, 63.0, 61.0, k);
	}

	private static Plant Quiet3080(double k = 1.0)
	{
		return new Plant(30.0, 68.5, 90.0, 56.1, 33.0, 63.0, k, 42.0);
	}

	private static Plant Quiet3210(double k = 1.0)
	{
		return new Plant(30.0, 65.7, 90.0, 51.0, 30.0, 56.0, k, 38.0);
	}

	private static Plant Dev3083(double k = 1.0)
	{
		return new Plant(30.0, 71.7, 90.0, 54.6, 46.0, 59.8, k, 43.0);
	}

	private static Plant Dev268(double k = 2.0)
	{
		return new Plant(30.0, 80.7, 90.0, 67.5, 51.0, 71.6, k, 44.5);
	}

	private static Plant Dev2884(double k = 2.0)
	{
		return new Plant(30.0, 81.8, 90.0, 63.9, 52.0, 69.7, k, 47.5);
	}

	private static Plant Dev2951(double k = 2.0)
	{
		return new Plant(30.0, 73.0, 90.0, 56.9, 30.0, 63.0, k, 42.4);
	}

	private static Plant Dev2972(double k = 1.0)
	{
		return new Plant(30.0, 69.6, 90.0, 55.0, 37.0, 62.8, k, 44.9);
	}

	private static Plant Dev3042(double k = 1.0)
	{
		return new Plant(30.0, 66.3, 90.0, 56.5, 30.0, 61.5, k, 36.0);
	}

	private static Plant Dev2948(double k = 2.0)
	{
		return new Plant(30.0, 83.7, 90.0, 67.5, 46.0, 73.0, k, 41.0);
	}

	private static Plant Dev2874(double k = 2.0)
	{
		return new Plant(30.0, 80.3, 90.0, 65.6, 29.0, 61.1, k, 39.8);
	}

	private static Plant Dev115(double k = 2.0)
	{
		return new Plant(30.0, 63.7, 90.0, 51.4, 77.0, 51.0, k, 45.0);
	}

	private static Plant Loud(double k = 3.0)
	{
		return new Plant(40.0, 82.0, 90.0, 66.0, 75.0, 65.0, k);
	}

	private static GpuFanCurveService.ScanAnchors Old(Plant p)
	{
		return new GpuFanCurveService.ScanAnchors(p.IdleC, p.IdleC, Math.Round(p.LineAt(p.BasePct), 1), Math.Round(p.Slope, 4));
	}

	private static GpuFanCurveService.ScanAnchors Measured(Plant p)
	{
		var (value, value2) = p.CardAlone();
		return new GpuFanCurveService.ScanAnchors(p.IdleC, p.IdleC, Math.Round(value, 1), Math.Round(p.Slope, 4), Math.Round(value2, 1));
	}

	private static Run Closed(string profile, GpuFanCurveService.ScanAnchors a, int floor, Plant p, bool modern, double durSec = 1500.0, bool zeroLive = false, Func<double, double>? scaleAt = null, GpuFanCurveService.FanZones? zones = null)
	{
		GpuFanCurveService.FanProfileSpec spec = GpuFanCurveService.Spec(profile);
		GpuFanCurveService.FanZones fanZones = zones ?? GpuFanCurveService.BuildZones(spec, a);
		return Drive(new GpuFanCurveService.FanLoopState(spec, fanZones, floor), fanZones, p, modern, 0.0, durSec, zeroLive, scaleAt, p.IdleC + p.AmbientC, -1);
	}

	private static Run Drive(GpuFanCurveService.FanLoopState st, GpuFanCurveService.FanZones z, Plant p, bool modern, double from, double to, bool zeroLive, Func<double, double>? scaleAt, double temp0, int cmd0, List<double>? tempOut = null)
	{
		double[] array = new double[6] { 0.0, 0.4, -0.3, 0.2, -0.4, 0.1 };
		Queue<double> queue = new Queue<double>();
		for (int i = 0; i < 32; i++)
		{
			queue.Enqueue((cmd0 >= 0) ? cmd0 : 0);
		}
		double num = temp0;
		int num2 = cmd0;
		int num3 = (int)Math.Round(8.0);
		Run run = new Run();
		List<(double, double)> list = new List<(double, double)>();
		int num4 = 0;
		int num5 = 0;
		for (int j = 0; from + (double)j * 0.25 < to; j++)
		{
			double num6 = from + (double)j * 0.25;
			Plant plant = ((scaleAt == null) ? p : p with
			{
				Scale = scaleAt(num6)
			});
			if (j % num3 == 0)
			{
				double tempC = Math.Round(num + array[num4++ % array.Length]);
				double num7 = plant.Own(num);
				double? rpm = ((num2 < 0) ? (modern ? new double?((num7 > 0.0) ? 1100 : 0) : null) : new double?(1200.0));
				double? livePct = (modern ? new double?((num2 >= 0) ? ((double)num2) : (zeroLive ? 0.0 : num7)) : null);
				int num8 = num2;
				GpuFanCurveService.FanTick fanTick = st.Tick(num6, tempC, rpm, livePct);
				if (fanTick.Action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZU())
				{
					num2 = fanTick.Pct;
				}
				else if (fanTick.Action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uh())
				{
					num2 = -1;
				}
				if (num8 < 0 && num2 >= 0 && run.TakeoverAt < 0.0)
				{
					run.TakeoverAt = num6;
					run.OwnAtTakeover = num7;
					run.FirstCmd = num2;
					run.FirstNote = fanTick.Note;
				}
				if (run.TakeoverAt >= 0.0 && num6 > run.TakeoverAt && num6 <= run.TakeoverAt + 120.0 && num2 >= 0)
				{
					run.MinCmdAfter = Math.Min(run.MinCmdAfter, num2);
					if (num8 >= 0 && num2 < num8)
					{
						run.MaxStepDown = Math.Max(run.MaxStepDown, num8 - num2);
					}
				}
				if (num8 >= 0 && num2 > num8)
				{
					run.MaxStepUp = Math.Max(run.MaxStepUp, num2 - num8);
				}
				run.Peak = Math.Max(run.Peak, num);
				if (num6 >= to - 600.0 && num2 >= 0 && num8 >= 0 && num2 != num8)
				{
					int num9 = Math.Sign(num2 - num8);
					if (num5 != 0 && num9 != num5)
					{
						run.TailReversals++;
					}
					num5 = num9;
				}
				if (z.FanStop && num2 >= 0 && num < z.StartC && (double)num2 > Math.Max(num7, 30.0) + 6.0)
				{
					run.OverOwnBelowStart++;
				}
				if (num6 >= to - 300.0)
				{
					list.Add((num, (num2 >= 0) ? ((double)num2) : num7));
				}
				tempOut?.Add(num);
			}
			queue.Enqueue((num2 >= 0) ? ((double)num2) : plant.Own(num));
			double duty = queue.Dequeue();
			num += (plant.Teq(duty) - num) * 0.25 / 40.0;
		}
		if (run.TakeoverAt < 0.0)
		{
			run.MinCmdAfter = -1.0;
		}
		run.TailT = ((list.Count > 0) ? list.Average<(double, double)>(((double T, double Fan) x) => x.T) : num);
		run.TailFan = ((list.Count > 0) ? list.Average<(double, double)>(((double T, double Fan) x) => x.Fan) : ((double)num2));
		run.LastCmd = num2;
		tempOut?.Add(num);
		return run;
	}

	private static FanScanRules.CardAlone? Estimate(Plant p, double tau, double ownLagSec, bool released = true)
	{
		List<(long, double, double?)> list = new List<(long, double, double?)>();
		double num = p.Teq(90.0) + 1.4;
		double num2 = 90.0;
		bool settled = false;
		for (long num3 = 0L; num3 <= 60000; num3 += 250)
		{
			double num4 = (released ? p.Own(num) : 90.0);
			num2 += (num4 - num2) * Math.Min(1.0, 0.25 / Math.Max(ownLagSec, 0.25));
			num += (p.Teq(num2) - num) * 0.25 / tau;
			if (num3 % 500 == 0L)
			{
				list.Add((num3, Math.Round(num), Math.Round(num2)));
				if (FanScanRules.CardAloneSettled(list, num3, 1.0))
				{
					settled = true;
					break;
				}
			}
		}
		return FanScanRules.CardAloneFromTrace(list, released, settled, amd: false, (int)p.LowPct, p.LowPct, (int)p.HighPct, p.HighPct, p.LowT, p.Slope, p.LineAt(100.0), p.LineAt(p.BasePct), p.IdleC);
	}

	private static AgentSettings S(double caT, double caP, bool trusted = true, double slope = -0.327, double load = 71.5, bool settled = true)
	{
		return new AgentSettings
		{
			FanIdleTempC = 35.0,
			FanIdleMaxTempC = 35.0,
			FanLoadTempC = load,
			FanDefaultPctAtLoad = 63.0,
			FanCoolSlopeCPerPct = slope,
			FanSlopeTrusted = trusted,
			FanCardAloneTempC = caT,
			FanCardAlonePct = caP,
			FanCardAloneSettled = settled
		};
	}

	public static void Rows(Action<string, bool, string> R)
	{
		Console.WriteLine();
		Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bGh());
		Plant plant9 = Ticket19();
		(double T, double D) tuple71 = plant9.CardAlone();
		double item52 = tuple71.T;
		double item53 = tuple71.D;
		GpuFanCurveService.ScanAnchors a89 = Measured(plant9);
		GpuFanCurveService.ScanAnchors a90 = Old(plant9);
		Run run = Closed(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHU(), a89, 40, plant9, modern: true);
		Run run2 = Closed(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHU(), a90, 40, plant9, modern: false);
		string arg = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bGI();
		bool arg2 = Math.Abs(run.TailT - item52) <= 1.5 && Math.Abs(run.TailFan - item53) <= 8.0 && run2.TailT >= item52 + 5.0;
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(49, 6);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bGi());
		defaultInterpolatedStringHandler.AppendFormatted(F(item52));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bGJ());
		defaultInterpolatedStringHandler.AppendFormatted(F(item53));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bGj());
		defaultInterpolatedStringHandler.AppendFormatted(F(run.TailT));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bGJ());
		defaultInterpolatedStringHandler.AppendFormatted(F(run.TailFan));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bGK());
		defaultInterpolatedStringHandler.AppendFormatted(F(run2.TailT));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bGJ());
		defaultInterpolatedStringHandler.AppendFormatted(F(run2.TailFan));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BUR());
		R(arg, arg2, defaultInterpolatedStringHandler.ToStringAndClear());
		string arg3 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bGk();
		bool arg4 = run.TakeoverAt >= 0.0 && run.MinCmdAfter >= run.OwnAtTakeover - 5.0 && run2.MinCmdAfter <= run2.OwnAtTakeover - 15.0;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(85, 7);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bGL());
		defaultInterpolatedStringHandler.AppendFormatted(F(run.OwnAtTakeover));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bGl());
		defaultInterpolatedStringHandler.AppendFormatted(F(run.MinCmdAfter));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bGM());
		defaultInterpolatedStringHandler.AppendFormatted(F(run.FirstCmd));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bGm());
		defaultInterpolatedStringHandler.AppendFormatted(run.FirstNote);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.TK());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bGN());
		defaultInterpolatedStringHandler.AppendFormatted(F(run2.OwnAtTakeover));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bGn());
		defaultInterpolatedStringHandler.AppendFormatted(F(run2.MinCmdAfter));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bGM());
		defaultInterpolatedStringHandler.AppendFormatted(F(run2.FirstCmd));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZA());
		R(arg3, arg4, defaultInterpolatedStringHandler.ToStringAndClear());
		double num117 = 0.0;
		double num118 = 0.0;
		List<string> list = new List<string>();
		double[] array = new double[4] { 0.5, 1.0, 2.0, 3.0 };
		foreach (double num119 in array)
		{
			(double, double)[] array2 = new(double, double)[4]
			{
				(1.0, 0.0),
				(0.7, 0.0),
				(1.15, 0.0),
				(1.0, 5.0)
			};
			for (int j = 0; j < array2.Length; j++)
			{
				(double, double) tuple72 = array2[j];
				double item54 = tuple72.Item1;
				double item55 = tuple72.Item2;
				Plant plant10 = Ticket19(num119);
				Plant plant11 = plant10 with
				{
					Scale = item54,
					AmbientC = item55
				};
				double item56 = plant11.CardAlone().T;
				Run run3 = Closed(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHU(), Measured(plant10), 40, plant11, modern: true);
				Run run4 = Closed(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHU(), Old(plant10), 40, plant11, modern: false);
				num117 = Math.Max(num117, run3.TailT - item56);
				num118 = Math.Max(num118, run4.TailT - item56);
				if (item54 == 1.0 && item55 == 0.0)
				{
					defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(14, 4);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bGO());
					defaultInterpolatedStringHandler.AppendFormatted(F(num119));
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cz());
					defaultInterpolatedStringHandler.AppendFormatted(F(item56));
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BMS());
					defaultInterpolatedStringHandler.AppendFormatted(F(run3.TailT));
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bGo());
					defaultInterpolatedStringHandler.AppendFormatted(F(run4.TailT));
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
					list.Add(defaultInterpolatedStringHandler.ToStringAndClear());
				}
			}
		}
		string arg5 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bGP();
		bool arg6 = num117 <= 2.5 && num118 >= 3.0;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(84, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bGp());
		defaultInterpolatedStringHandler.AppendFormatted(F(num117));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bGQ());
		defaultInterpolatedStringHandler.AppendFormatted(F(num118));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bGq());
		R(arg5, arg6, defaultInterpolatedStringHandler.ToStringAndClear() + string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oW(), list));
		List<string> list2 = new List<string>();
		int num120 = 0;
		List<string> list3 = new List<string>();
		double num121 = 0.0;
		double num122 = double.MinValue;
		int num123 = 0;
		int num124 = 0;
		(string, Plant)[] obj = new(string, Plant)[10]
		{
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bGR(), Ticket19()),
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bGr(), Ticket19(1.0)),
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bGS(), Quiet3080()),
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bGs(), Quiet3210()),
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bGT(), Dev3083()),
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bGt(), Dev268()),
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bGU(), Dev2884()),
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bGu(), Dev2948()with
			{
				Scale = 1.15
			}),
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bGV(), Dev2874()with
			{
				Scale = 1.15
			}),
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bGv(), Ticket19()with
			{
				Scale = 1.15
			})
		};
		int num125 = 0;
		(string, Plant)[] array3 = obj;
		int[] array5;
		for (int k = 0; k < array3.Length; k++)
		{
			(string, Plant) tuple73 = array3[k];
			string item57 = tuple73.Item1;
			Plant item58 = tuple73.Item2;
			string[] array4 = new string[2]
			{
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHU(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHt()
			};
			foreach (string text26 in array4)
			{
				array5 = new int[3] { 30, 40, 45 };
				foreach (int num126 in array5)
				{
					bool[] array6 = new bool[2] { false, true };
					foreach (bool flag in array6)
					{
						GpuFanCurveService.FanProfileSpec fanProfileSpec = GpuFanCurveService.Spec(text26);
						Run run5 = Closed(text26, Old(item58), num126, item58, modern: true, 1500.0, flag);
						Run run6 = Closed(text26, Old(item58), num126, item58, modern: false);
						if (run6.TakeoverAt < 0.0)
						{
							continue;
						}
						num120++;
						double item59 = item58.CardAlone().T;
						double num127 = run5.TailT - run6.TailT;
						num121 += num127;
						num122 = Math.Max(num122, num127);
						if (flag)
						{
							num124++;
							if (run5.TailT == run6.TailT && run5.MinCmdAfter == run6.MinCmdAfter && run5.FirstCmd == run6.FirstCmd)
							{
								num123++;
							}
						}
						if (run5.MinCmdAfter < run6.MinCmdAfter)
						{
							num125++;
						}
						if (run5.MinCmdAfter < run6.MinCmdAfter - (double)fanProfileSpec.StepPct || run5.Peak > run6.Peak + 0.5 || run5.TailT > Math.Max(run6.TailT, item59) + fanProfileSpec.HystUpC)
						{
							defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(35, 10);
							defaultInterpolatedStringHandler.AppendFormatted(item57);
							defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
							defaultInterpolatedStringHandler.AppendFormatted(text26);
							defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bGW());
							defaultInterpolatedStringHandler.AppendFormatted(num126);
							defaultInterpolatedStringHandler.AppendFormatted(flag ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bGw() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
							defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bGX());
							defaultInterpolatedStringHandler.AppendFormatted(F(run5.MinCmdAfter));
							defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BVB());
							defaultInterpolatedStringHandler.AppendFormatted(F(run6.MinCmdAfter));
							defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bGx());
							defaultInterpolatedStringHandler.AppendFormatted(F(run5.TailT));
							defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BVB());
							defaultInterpolatedStringHandler.AppendFormatted(F(run6.TailT));
							defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bGY());
							defaultInterpolatedStringHandler.AppendFormatted(F(run5.Peak));
							defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BVB());
							defaultInterpolatedStringHandler.AppendFormatted(F(run6.Peak));
							list2.Add(defaultInterpolatedStringHandler.ToStringAndClear());
						}
						if (num126 == 40 && !flag && text26 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHU())
						{
							defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(13, 5);
							defaultInterpolatedStringHandler.AppendFormatted(item57);
							defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bGy());
							defaultInterpolatedStringHandler.AppendFormatted(F(run5.MinCmdAfter));
							defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
							defaultInterpolatedStringHandler.AppendFormatted(F(run6.MinCmdAfter));
							defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bGZ());
							defaultInterpolatedStringHandler.AppendFormatted(F(run5.TailT));
							defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
							defaultInterpolatedStringHandler.AppendFormatted(F(run6.TailT));
							list3.Add(defaultInterpolatedStringHandler.ToStringAndClear());
						}
					}
				}
			}
		}
		string arg7 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bGz();
		bool arg8 = list2.Count == 0 && num120 > 60 && num121 / (double)num120 <= 0.3 && num123 == num124;
		string[] array7 = new string[5]
		{
			(list2.Count == 0) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX() : (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ahd() + string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.asa(), list2.Take(4)) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.asa()),
			null,
			null,
			null,
			null
		};
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(65, 1);
		defaultInterpolatedStringHandler.AppendFormatted(num120);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bgA());
		array7[1] = defaultInterpolatedStringHandler.ToStringAndClear();
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(92, 3);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bga());
		defaultInterpolatedStringHandler.AppendFormatted(F(num121 / (double)num120));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bgB());
		defaultInterpolatedStringHandler.AppendFormatted(F(num122));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bgb());
		defaultInterpolatedStringHandler.AppendFormatted(num125);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bgC());
		array7[2] = defaultInterpolatedStringHandler.ToStringAndClear();
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(34, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bgc());
		defaultInterpolatedStringHandler.AppendFormatted(num123);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
		defaultInterpolatedStringHandler.AppendFormatted(num124);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.asa());
		array7[3] = defaultInterpolatedStringHandler.ToStringAndClear();
		array7[4] = string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.asa(), list3);
		R(arg7, arg8, string.Concat(array7));
		Run run7 = Closed(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHt(), a89, 40, plant9, modern: true);
		Run run8 = Closed(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHt(), a90, 40, plant9, modern: false);
		string arg9 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bgD();
		bool arg10 = run7.TakeoverAt >= 0.0 && run7.TailFan <= item53 - 10.0 && run7.TailT <= item52 + 7.5 && (run8.TakeoverAt < 0.0 || run8.TailT >= item52 + 8.0);
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(56, 4);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bgd());
		defaultInterpolatedStringHandler.AppendFormatted(F(run7.TailT));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bGJ());
		defaultInterpolatedStringHandler.AppendFormatted(F(run7.TailFan));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bgE());
		defaultInterpolatedStringHandler.AppendFormatted(F(item52));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bGJ());
		defaultInterpolatedStringHandler.AppendFormatted(F(item53));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bge());
		R(arg9, arg10, defaultInterpolatedStringHandler.ToStringAndClear() + ((run8.TakeoverAt < 0.0) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bgF() : (F(run8.TailT) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bGJ() + F(run8.TailFan) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BUR())));
		Run run9 = Closed(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHt(), a89, 40, plant9, modern: false);
		string arg11 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bgf();
		bool arg12 = run7.FirstCmd >= run7.OwnAtTakeover - 5.0 && run7.MaxStepDown <= 10.0 && run9.FirstCmd <= run9.OwnAtTakeover - 5.0;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(84, 5);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bgG());
		defaultInterpolatedStringHandler.AppendFormatted(F(run7.FirstCmd));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bgg());
		defaultInterpolatedStringHandler.AppendFormatted(F(run7.OwnAtTakeover));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bgH());
		defaultInterpolatedStringHandler.AppendFormatted(F(run7.MaxStepDown));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.asa());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bgh());
		defaultInterpolatedStringHandler.AppendFormatted(F(run9.FirstCmd));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bgg());
		defaultInterpolatedStringHandler.AppendFormatted(F(run9.OwnAtTakeover));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZA());
		R(arg11, arg12, defaultInterpolatedStringHandler.ToStringAndClear());
		Run run10 = Closed(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHu(), a89, 40, plant9, modern: true);
		Run run11 = Closed(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHu(), a90, 40, plant9, modern: false);
		string arg13 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bgI();
		bool arg14 = run10.TailT <= item52 - 2.5 && run11.TailT >= item52 - 1.0;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(44, 6);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bgd());
		defaultInterpolatedStringHandler.AppendFormatted(F(run10.TailT));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bGJ());
		defaultInterpolatedStringHandler.AppendFormatted(F(run10.TailFan));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bgE());
		defaultInterpolatedStringHandler.AppendFormatted(F(item52));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bGJ());
		defaultInterpolatedStringHandler.AppendFormatted(F(item53));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bGK());
		defaultInterpolatedStringHandler.AppendFormatted(F(run11.TailT));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bGJ());
		defaultInterpolatedStringHandler.AppendFormatted(F(run11.TailFan));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BUR());
		R(arg13, arg14, defaultInterpolatedStringHandler.ToStringAndClear());
		GpuFanCurveService.FanZones z = GpuFanCurveService.BuildZones(GpuFanCurveService.Spec(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHU()), a90);
		GpuFanCurveService.FanTick fanTick = Go(1200.0, 72.0);
		GpuFanCurveService.FanTick fanTick2 = Go(1200.0, 71.0);
		GpuFanCurveService.FanTick fanTick3 = Go(0.0, 0.0);
		GpuFanCurveService.FanTick fanTick4 = Go(1200.0, null);
		GpuFanCurveService.FanTick fanTick5 = Go(1200.0, 0.0);
		GpuFanCurveService.FanTick fanTick6 = Go(1200.0, 33.0);
		GpuFanCurveService.FanTick fanTick7 = Go(0.0, 72.0);
		string arg15 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bgi();
		bool arg16 = fanTick.Note == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bgJ() && fanTick.Pct == 75 && fanTick2.Pct == 75 && fanTick3.Note == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bgj() && fanTick4.Note == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bgj() && fanTick5.Note == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bgj() && fanTick6.Note == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bgj() && fanTick6.Pct == 60 && fanTick7.Note == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bgj();
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(288, 13);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bgK());
		defaultInterpolatedStringHandler.AppendFormatted(EvalAt(z, z.StartC + 2.0));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bgk());
		defaultInterpolatedStringHandler.AppendFormatted(fanTick.Pct);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
		defaultInterpolatedStringHandler.AppendFormatted(fanTick2.Pct);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bgL());
		defaultInterpolatedStringHandler.AppendFormatted(fanTick.Note);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bgl());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bgM());
		defaultInterpolatedStringHandler.AppendFormatted(fanTick6.Pct);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bgL());
		defaultInterpolatedStringHandler.AppendFormatted(fanTick6.Note);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bgm());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bgN());
		defaultInterpolatedStringHandler.AppendFormatted(fanTick3.Pct);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bgL());
		defaultInterpolatedStringHandler.AppendFormatted(fanTick3.Note);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bgn());
		defaultInterpolatedStringHandler.AppendFormatted(fanTick4.Pct);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bgL());
		defaultInterpolatedStringHandler.AppendFormatted(fanTick4.Note);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bgO());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bgo());
		defaultInterpolatedStringHandler.AppendFormatted(fanTick5.Pct);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bgL());
		defaultInterpolatedStringHandler.AppendFormatted(fanTick5.Note);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bgP());
		defaultInterpolatedStringHandler.AppendFormatted(fanTick7.Note);
		R(arg15, arg16, defaultInterpolatedStringHandler.ToStringAndClear());
		GpuFanCurveService.ScanAnchors a91 = Old(Quiet3080());
		GpuFanCurveService.FanZones zc = GpuFanCurveService.BuildZones(GpuFanCurveService.Spec(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHu()), a91);
		List<string> list4 = new List<string>();
		List<string> list5 = new List<string>();
		array = new double[3] { 45.0, 50.0, 55.0 };
		foreach (double t3 in array)
		{
			double[] array8 = new double[3] { 32.0, 38.0, 44.0 };
			foreach (double num128 in array8)
			{
				int num129 = First(1100.0, num128);
				int num130 = First(null, null);
				if (num129 != num130)
				{
					defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(12, 4);
					defaultInterpolatedStringHandler.AppendFormatted(F(t3));
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bgp());
					defaultInterpolatedStringHandler.AppendFormatted(F(num128));
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cz());
					defaultInterpolatedStringHandler.AppendFormatted(num129);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BVB());
					defaultInterpolatedStringHandler.AppendFormatted(num130);
					list4.Add(defaultInterpolatedStringHandler.ToStringAndClear());
				}
				if (num128 == 38.0)
				{
					defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(5, 2);
					defaultInterpolatedStringHandler.AppendFormatted(F(t3));
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bgQ());
					defaultInterpolatedStringHandler.AppendFormatted(num129);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BUR());
					list5.Add(defaultInterpolatedStringHandler.ToStringAndClear());
				}
			}
			int First(double? rpm, double? live)
			{
				GpuFanCurveService.FanLoopState fanLoopState2 = new GpuFanCurveService.FanLoopState(GpuFanCurveService.Spec(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHu()), zc, 40);
				int result2 = -1;
				for (int num252 = 0; num252 < 300; num252++)
				{
					GpuFanCurveService.FanTick fanTick11 = fanLoopState2.Tick((double)num252 * 2.0, t3, rpm, live);
					if (fanTick11.Action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZU())
					{
						result2 = fanTick11.Pct;
					}
				}
				return result2;
			}
		}
		GpuFanCurveService.FanTick fanTick8 = Go(1200.0, 72.0);
		R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bgq(), list4.Count == 0 && fanTick8.Note == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bgJ(), ((list4.Count == 0) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX() : (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ahd() + string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.asa(), list4) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.asa())) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bgR() + string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oW(), list5) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bgr() + fanTick8.Pct + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZA());
		GpuFanCurveService.FanTick fanTick9 = Go(0.0, 0.0, 75);
		GpuFanCurveService.FanLoopState fanLoopState = new GpuFanCurveService.FanLoopState(GpuFanCurveService.Spec(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHU()), z, 75);
		GpuFanCurveService.FanTick fanTick10 = default(GpuFanCurveService.FanTick);
		for (int n = 0; n < 40; n++)
		{
			if (!(fanTick10.Note != _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bgS()))
			{
				break;
			}
			fanTick10 = fanLoopState.Tick((double)n * 2.0, 72.0, (n < 3) ? 1200 : 0, 80.0);
		}
		string arg17 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bgs();
		bool arg18 = fanTick9.Note == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bgj() && fanTick9.Pct >= 85 && fanTick10.Note == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bgS() && fanTick10.Pct >= 85;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(75, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bgT());
		defaultInterpolatedStringHandler.AppendFormatted(fanTick9.Pct);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bgt());
		defaultInterpolatedStringHandler.AppendFormatted(fanTick10.Pct);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bgU());
		R(arg17, arg18, defaultInterpolatedStringHandler.ToStringAndClear());
		int num131 = 0;
		int num132 = 0;
		int num133 = 0;
		int num134 = 0;
		int num135 = 0;
		int num136 = 0;
		int num137 = 0;
		int num138 = 0;
		int num139 = 0;
		int num140 = 0;
		int num141 = 0;
		int num142 = 0;
		int num143 = 0;
		int num144 = 0;
		int num145 = 0;
		int num146 = 0;
		int num147 = 0;
		string text27 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		int num148 = 0;
		int num149 = 0;
		string text28 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		string text29 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		string text30 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		string text31 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		string text32 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		string text33 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		string text34 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		string text35 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		array = new double[2] { 35.0, 45.0 };
		GpuFanCurveService.FanZones value18;
		foreach (double num150 in array)
		{
			double load;
			for (load = 50.0; load <= 80.0; load++)
			{
				double[] array8 = new double[4] { -0.1, -0.2, -0.33, -0.5 };
				foreach (double num151 in array8)
				{
					double def;
					for (def = 30.0; def <= 95.0; def += 5.0)
					{
						if (load < num150 + 6.0)
						{
							continue;
						}
						GpuFanCurveService.ScanAnchors scanAnchors = new GpuFanCurveService.ScanAnchors(num150, num150 + 2.0, load, num151, def);
						Dictionary<string, GpuFanCurveService.FanZones> dictionary = new Dictionary<string, GpuFanCurveService.FanZones>();
						string[] array4 = new string[3]
						{
							_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHt(),
							_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHU(),
							_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHu()
						};
						foreach (string text36 in array4)
						{
							GpuFanCurveService.FanProfileSpec spec = GpuFanCurveService.Spec(text36);
							GpuFanCurveService.FanZones zm = GpuFanCurveService.BuildZones(spec, scanAnchors);
							GpuFanCurveService.FanZones z3 = GpuFanCurveService.BuildZones(spec, scanAnchors with
							{
								DefPct = 0.0
							});
							dictionary[text36] = zm;
							num131++;
							for (int num152 = 1; num152 < zm.Points.Length; num152++)
							{
								if (zm.Points[num152].t <= zm.Points[num152 - 1].t || zm.Points[num152].p < 0.0 || zm.Points[num152].p > 100.0 || (zm.Points[num152 - 1].p > 0.0 && zm.Points[num152].p < zm.Points[num152 - 1].p))
								{
									num132++;
									if (text28.Length == 0)
									{
										defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(18, 4);
										defaultInterpolatedStringHandler.AppendFormatted(text36);
										defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ahN());
										defaultInterpolatedStringHandler.AppendFormatted(load);
										defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bgu());
										defaultInterpolatedStringHandler.AppendFormatted(def);
										defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bgV());
										defaultInterpolatedStringHandler.AppendFormatted(num151);
										text28 = defaultInterpolatedStringHandler.ToStringAndClear();
									}
									break;
								}
							}
							(double, double) tuple74 = zm.Points[^1];
							if (tuple74.Item1 != 85.0 || tuple74.Item2 != 100.0)
							{
								num132++;
							}
							if (load > 79.5 || load < 58.0)
							{
								num144++;
								if (!zm.Points.SequenceEqual(z3.Points) || zm.StartC != z3.StartC)
								{
									num143++;
								}
								continue;
							}
							if (text36 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHu())
							{
								for (double num153 = Math.Max(z3.StartC, zm.StartC); num153 <= 85.0; num153 += 0.5)
								{
									if (GpuFanCurveService.EvalCurve(zm.Points, num153) < GpuFanCurveService.EvalCurve(z3.Points, num153) - 1)
									{
										num133++;
										if (text30.Length == 0)
										{
											defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(23, 5);
											defaultInterpolatedStringHandler.AppendFormatted(text36);
											defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ahN());
											defaultInterpolatedStringHandler.AppendFormatted(load);
											defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bgu());
											defaultInterpolatedStringHandler.AppendFormatted(def);
											defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bgV());
											defaultInterpolatedStringHandler.AppendFormatted(num151);
											defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bgv());
											defaultInterpolatedStringHandler.AppendFormatted(num153);
											defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bgW());
											text30 = defaultInterpolatedStringHandler.ToStringAndClear();
										}
										break;
									}
								}
							}
							(double tempC, int fanPct) tuple75 = GpuFanCurveService.PredictOn(zm, scanAnchors, def);
							double item60 = tuple75.tempC;
							int item61 = tuple75.fanPct;
							double num154 = Math.Max(zm.HoldEndC + 1.0, scanAnchors.LoadC + (double)((!(text36 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHt())) ? 1 : 7));
							if (item60 > num154 && item60 < 84.0)
							{
								num134++;
								if (text29.Length == 0)
								{
									defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(39, 7);
									defaultInterpolatedStringHandler.AppendFormatted(text36);
									defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ahm());
									defaultInterpolatedStringHandler.AppendFormatted(num150);
									defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ahN());
									defaultInterpolatedStringHandler.AppendFormatted(load);
									defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bgu());
									defaultInterpolatedStringHandler.AppendFormatted(def);
									defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bgV());
									defaultInterpolatedStringHandler.AppendFormatted(num151);
									defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vx());
									defaultInterpolatedStringHandler.AppendFormatted(item60);
									defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bgw());
									defaultInterpolatedStringHandler.AppendFormatted(zm.HoldEndC, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ui());
									defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
									text29 = defaultInterpolatedStringHandler.ToStringAndClear();
								}
							}
							double wantT;
							double extraT;
							if (text36 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHU() && load >= 50.5 && zm.FanStop)
							{
								(double tempC, int fanPct) tuple76 = GpuFanCurveService.PredictOn(z3, scanAnchors, def);
								double item62 = tuple76.tempC;
								int item63 = tuple76.fanPct;
								wantT = Math.Max(Math.Max(load, 50.0), scanAnchors.IdleMaxC + 7.0);
								extraT = Math.Max(0.0, def - (double)spec.CalmCapPct) * Math.Abs(num151);
								if (Off(item60, item61))
								{
									num139++;
									if (text34.Length == 0)
									{
										defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(23, 5);
										defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bgX());
										defaultInterpolatedStringHandler.AppendFormatted(load);
										defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bgu());
										defaultInterpolatedStringHandler.AppendFormatted(def);
										defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bgV());
										defaultInterpolatedStringHandler.AppendFormatted(num151);
										defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vx());
										defaultInterpolatedStringHandler.AppendFormatted(item60);
										defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bGJ());
										defaultInterpolatedStringHandler.AppendFormatted(item61);
										defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BUR());
										text34 = defaultInterpolatedStringHandler.ToStringAndClear();
									}
								}
								if (Off(item62, item63))
								{
									num140++;
								}
							}
							int num155 = Array.FindIndex(zm.Points, ((double t, double p) q) => Math.Abs(q.t - zm.HoldEndC) < 1E-09);
							if (num155 >= 0 && num155 + 1 < zm.Points.Length && zm.Points[num155].p < 99.5)
							{
								(double t, double p) tuple77 = zm.Points[num155];
								double item64 = tuple77.t;
								double item65 = tuple77.p;
								(double t, double p) tuple78 = zm.Points[num155 + 1];
								double item66 = tuple78.t;
								double item67 = tuple78.p;
								double num156 = (double)(spec.PmaxPct - spec.PholdPct) / Math.Max(zm.RecoverEndC - zm.HoldEndC, 0.1);
								double num157 = (item67 - item65) / Math.Max(item66 - item64, 0.1);
								double num158 = item65 - (double)spec.PholdPct;
								double num159 = (Math.Min(100.0, (double)spec.PmaxPct + num158) - item65) / Math.Max(zm.RecoverEndC - zm.HoldEndC, 0.1);
								if (num157 < num156 - 0.01)
								{
									num136++;
									if (text32.Length == 0)
									{
										defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(27, 6);
										defaultInterpolatedStringHandler.AppendFormatted(text36);
										defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ahN());
										defaultInterpolatedStringHandler.AppendFormatted(load);
										defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bgu());
										defaultInterpolatedStringHandler.AppendFormatted(def);
										defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bgV());
										defaultInterpolatedStringHandler.AppendFormatted(num151);
										defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bgx());
										defaultInterpolatedStringHandler.AppendFormatted(num157, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.vb());
										defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bgY());
										defaultInterpolatedStringHandler.AppendFormatted(num156, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.vb());
										text32 = defaultInterpolatedStringHandler.ToStringAndClear();
									}
								}
								if (zm.Measured && num159 < num156 - 0.01)
								{
									num137++;
								}
							}
							if (text36 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHu() && zm.Measured)
							{
								double item68 = zm.Points.First(((double t, double p) q) => Math.Abs(q.t - zm.HoldEndC) < 1E-09).p;
								double num160 = Math.Max(def + 10.0, spec.PholdPct) + 0.5;
								if (item68 > num160)
								{
									num141++;
									if (text35.Length == 0)
									{
										defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(19, 4);
										defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bgX());
										defaultInterpolatedStringHandler.AppendFormatted(load);
										defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bgu());
										defaultInterpolatedStringHandler.AppendFormatted(def);
										defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bgV());
										defaultInterpolatedStringHandler.AppendFormatted(num151);
										defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cz());
										defaultInterpolatedStringHandler.AppendFormatted(item68, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ui());
										text35 = defaultInterpolatedStringHandler.ToStringAndClear();
									}
								}
								double num161 = (double)spec.PminPct + (double)(spec.PholdPct - spec.PminPct) * (zm.HoldEndC - 2.0 - zm.StartC) / Math.Max(zm.HoldEndC - zm.StartC, 0.1);
								double val = def + (zm.HoldEndC - 2.0 - load) / num151;
								if (Math.Min(val, def + 10.0) + ((double)spec.PholdPct - num161) > num160 && Math.Min(val, def + 10.0) > num161)
								{
									num142++;
								}
							}
							if (text36 != _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHu())
							{
								if (z3.FanStop && !zm.FanStop)
								{
									num145++;
									if (text27.Length == 0)
									{
										defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(17, 4);
										defaultInterpolatedStringHandler.AppendFormatted(text36);
										defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ahm());
										defaultInterpolatedStringHandler.AppendFormatted(num150);
										defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ahN());
										defaultInterpolatedStringHandler.AppendFormatted(load);
										defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bgu());
										defaultInterpolatedStringHandler.AppendFormatted(def);
										text27 = defaultInterpolatedStringHandler.ToStringAndClear();
									}
								}
								if (zm.Measured && zm.FanStop && zm.StopC < scanAnchors.IdleMaxC + 1.0 - 1E-09)
								{
									num146++;
								}
								if (text36 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHt() && zm.Measured && zm.FanStop && zm.StartC < scanAnchors.IdleMaxC + 9.0 - 1E-09)
								{
									num148++;
								}
								if (text36 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHU() && zm.Measured && zm.FanStop && zm.StartC < scanAnchors.IdleMaxC + 9.0 - 1E-09)
								{
									num149++;
								}
								if (zm.Measured && zm.FanStop && zm.StartC - 8.0 < scanAnchors.IdleMaxC + 1.0)
								{
									num147++;
								}
							}
							if (!(text36 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHu()))
							{
								continue;
							}
							for (double num162 = scanAnchors.IdleC; num162 < zm.StartC - 4.01; num162 += 0.5)
							{
								if (GpuFanCurveService.EvalCurve(zm.Points, num162) > GpuFanCurveService.EvalCurve(z3.Points, num162) + 1)
								{
									num138++;
									if (text33.Length == 0)
									{
										defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(22, 4);
										defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bgX());
										defaultInterpolatedStringHandler.AppendFormatted(load);
										defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bgu());
										defaultInterpolatedStringHandler.AppendFormatted(def);
										defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bgV());
										defaultInterpolatedStringHandler.AppendFormatted(num151);
										defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bgv());
										defaultInterpolatedStringHandler.AppendFormatted(num162);
										defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bgW());
										text33 = defaultInterpolatedStringHandler.ToStringAndClear();
									}
									break;
								}
							}
							bool Off(double num116, int f)
							{
								if (!(num116 < Math.Max(load, 50.0) - 1.0) && !(num116 > wantT + extraT + 1.0))
								{
									return (double)f > Math.Max(def, spec.PminPct) + 4.0;
								}
								return true;
							}
						}
						if (load > 79.5 || load < 58.0)
						{
							continue;
						}
						value18 = dictionary[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHU()];
						for (double num163 = value18.StartC; num163 <= 85.0; num163 += 0.5)
						{
							int num164 = GpuFanCurveService.EvalCurve(dictionary[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHt()].Points, num163);
							value18 = dictionary[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHU()];
							if (num164 > GpuFanCurveService.EvalCurve(value18.Points, num163) + 1)
							{
								num135++;
								if (text31.Length == 0)
								{
									defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(22, 4);
									defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bgX());
									defaultInterpolatedStringHandler.AppendFormatted(load);
									defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bgu());
									defaultInterpolatedStringHandler.AppendFormatted(def);
									defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bgV());
									defaultInterpolatedStringHandler.AppendFormatted(num151);
									defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bgv());
									defaultInterpolatedStringHandler.AppendFormatted(num163);
									defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bgW());
									text31 = defaultInterpolatedStringHandler.ToStringAndClear();
								}
								break;
							}
						}
					}
				}
			}
		}
		string arg19 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bgy();
		bool arg20 = num132 == 0 && num133 == 0 && num131 > 5000;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(60, 5);
		defaultInterpolatedStringHandler.AppendFormatted(num131);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bgZ());
		defaultInterpolatedStringHandler.AppendFormatted(num132);
		defaultInterpolatedStringHandler.AppendFormatted((text28.Length > 0) ? (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bgz() + text28 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh()) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bHA());
		defaultInterpolatedStringHandler.AppendFormatted(num133);
		defaultInterpolatedStringHandler.AppendFormatted((text30.Length > 0) ? (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bgz() + text30 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh()) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		R(arg19, arg20, defaultInterpolatedStringHandler.ToStringAndClear());
		string arg21 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bHa();
		bool arg22 = num139 == 0 && num140 > 0;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(129, 3);
		defaultInterpolatedStringHandler.AppendFormatted(num139);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bHB());
		defaultInterpolatedStringHandler.AppendFormatted((text34.Length > 0) ? (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bgz() + text34 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh()) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bHb());
		defaultInterpolatedStringHandler.AppendFormatted(num140);
		R(arg21, arg22, defaultInterpolatedStringHandler.ToStringAndClear());
		GpuFanCurveService.FanZones fanZones = GpuFanCurveService.BuildZones(GpuFanCurveService.Spec(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHt()), new GpuFanCurveService.ScanAnchors(44.1, 45.0, 58.1, -0.2672, 78.0));
		GpuFanCurveService.FanZones fanZones2 = GpuFanCurveService.BuildZones(GpuFanCurveService.Spec(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHt()), new GpuFanCurveService.ScanAnchors(33.0, 33.5, 58.9, -0.1, 32.5));
		GpuFanCurveService.FanZones fanZones3 = GpuFanCurveService.BuildZones(GpuFanCurveService.Spec(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHU()), new GpuFanCurveService.ScanAnchors(44.1, 45.0, 58.1, -0.2672, 78.0));
		GpuFanCurveService.FanZones fanZones4 = GpuFanCurveService.BuildZones(GpuFanCurveService.Spec(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHt()), Measured(Ticket19()));
		GpuFanCurveService.FanZones fanZones5 = GpuFanCurveService.BuildZones(GpuFanCurveService.Spec(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHU()), Measured(Ticket19()));
		double num165 = Math.Max(Measured(Ticket19()).IdleMaxC + 9.0, 60.0);
		string arg23 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bHC();
		bool arg24 = num148 == 0 && num149 > 0 && fanZones.Measured && fanZones.StartC >= 56.099999999000005 && fanZones2.Measured && fanZones2.StartC >= 56.899999999 && fanZones3.StartC < 56.1 && fanZones4.Measured && fanZones4.StartC >= num165 - 1E-09 && fanZones4.StartC < Measured(Ticket19()).LoadC - 2.0 - 1.0;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(279, 9);
		defaultInterpolatedStringHandler.AppendFormatted(num148);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bHc());
		defaultInterpolatedStringHandler.AppendFormatted(F(fanZones.StartC));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bHD());
		defaultInterpolatedStringHandler.AppendFormatted(F(fanZones2.StartC));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.asa());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bHd());
		defaultInterpolatedStringHandler.AppendFormatted(num149);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bHE());
		defaultInterpolatedStringHandler.AppendFormatted(F(fanZones3.StartC));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.asa());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bHe());
		defaultInterpolatedStringHandler.AppendFormatted(F(Measured(Ticket19()).LoadC));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bHF());
		defaultInterpolatedStringHandler.AppendFormatted(F(fanZones4.StartC));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bHf());
		defaultInterpolatedStringHandler.AppendFormatted(F(Measured(Ticket19()).LoadC - 2.0));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bHG());
		defaultInterpolatedStringHandler.AppendFormatted(F(fanZones5.StartC));
		R(arg23, arg24, defaultInterpolatedStringHandler.ToStringAndClear());
		string arg25 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bHg();
		bool arg26 = num145 == 0 && num146 == 0 && num147 > 0;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(210, 4);
		defaultInterpolatedStringHandler.AppendFormatted(num145);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bHH());
		defaultInterpolatedStringHandler.AppendFormatted((text27.Length > 0) ? (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bgz() + text27 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh()) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.asa());
		defaultInterpolatedStringHandler.AppendFormatted(num146);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bHh());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bHI());
		defaultInterpolatedStringHandler.AppendFormatted(num147);
		R(arg25, arg26, defaultInterpolatedStringHandler.ToStringAndClear());
		string arg27 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bHi();
		bool arg28 = num134 == 0;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(74, 3);
		defaultInterpolatedStringHandler.AppendFormatted(num134);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aez());
		defaultInterpolatedStringHandler.AppendFormatted(num131);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bHJ());
		defaultInterpolatedStringHandler.AppendFormatted((text29.Length > 0) ? (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bgz() + text29 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh()) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		R(arg27, arg28, defaultInterpolatedStringHandler.ToStringAndClear());
		string arg29 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bHj();
		bool arg30 = num135 == 0;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(49, 2);
		defaultInterpolatedStringHandler.AppendFormatted(num135);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bHK());
		defaultInterpolatedStringHandler.AppendFormatted((text31.Length > 0) ? (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bgz() + text31 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh()) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		R(arg29, arg30, defaultInterpolatedStringHandler.ToStringAndClear());
		string arg31 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bHk();
		bool arg32 = num136 == 0 && num137 > 0;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(94, 3);
		defaultInterpolatedStringHandler.AppendFormatted(num136);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bHL());
		defaultInterpolatedStringHandler.AppendFormatted((text32.Length > 0) ? (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bgz() + text32 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh()) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bHl());
		defaultInterpolatedStringHandler.AppendFormatted(num137);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bHM());
		R(arg31, arg32, defaultInterpolatedStringHandler.ToStringAndClear());
		string arg33 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bHm();
		bool arg34 = num141 == 0 && num142 > 0;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(97, 3);
		defaultInterpolatedStringHandler.AppendFormatted(num141);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bHN());
		defaultInterpolatedStringHandler.AppendFormatted((text35.Length > 0) ? (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bgz() + text35 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh()) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bHn());
		defaultInterpolatedStringHandler.AppendFormatted(num142);
		R(arg33, arg34, defaultInterpolatedStringHandler.ToStringAndClear());
		string arg35 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bHO();
		bool arg36 = num143 == 0 && num144 > 1000;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(99, 4);
		defaultInterpolatedStringHandler.AppendFormatted(num143);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aez());
		defaultInterpolatedStringHandler.AppendFormatted(num144);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bHo());
		defaultInterpolatedStringHandler.AppendFormatted(F(79.5));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bHP());
		defaultInterpolatedStringHandler.AppendFormatted(F(58.0));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bHp());
		R(arg35, arg36, defaultInterpolatedStringHandler.ToStringAndClear());
		string arg37 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bHQ();
		bool arg38 = num138 == 0;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(64, 2);
		defaultInterpolatedStringHandler.AppendFormatted(num138);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bHq());
		defaultInterpolatedStringHandler.AppendFormatted((text33.Length > 0) ? (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bgz() + text33 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh()) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		R(arg37, arg38, defaultInterpolatedStringHandler.ToStringAndClear());
		List<string> list6 = new List<string>();
		List<string> list7 = new List<string>();
		int num166 = 0;
		int num167 = 0;
		array3 = new(string, Plant)[3]
		{
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bHR(), Loud(2.0)),
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bHr(), Loud()),
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bHS(), new Plant(57.0, 87.7, 100.0, 74.4, 80.0, 70.0, 3.0))
		};
		for (int num168 = 0; num168 < array3.Length; num168++)
		{
			(string, Plant) tuple79 = array3[num168];
			string item69 = tuple79.Item1;
			Plant item70 = tuple79.Item2;
			array5 = new int[2] { 30, 40 };
			foreach (int num169 in array5)
			{
				array = new double[4] { 0.6, 0.64, 0.7, 0.8 };
				foreach (double part in array)
				{
					GpuFanCurveService.ScanAnchors scanAnchors2 = Measured(item70);
					GpuFanCurveService.ScanAnchors a92 = ((scanAnchors2.LoadC > 74.4) ? scanAnchors2 with
					{
						LoadC = 74.4
					} : scanAnchors2);
					Run run12 = Closed(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHU(), a92, num169, item70, modern: true, 1800.0, zeroLive: false, Sc);
					GpuFanCurveService.FanZones fanZones6 = GpuFanCurveService.BuildZones(GpuFanCurveService.Spec(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHU()), a92);
					double num170 = 30.0 + 15.0 * (fanZones6.HoldEndC - 2.0 - fanZones6.StartC) / (fanZones6.HoldEndC - fanZones6.StartC);
					double num171 = Math.Max(0.0, a92.DefPct - num170);
					value18 = fanZones6 with
					{
						Points = new(double, double)[6]
						{
							(fanZones6.StartC - 0.1, 0.0),
							(fanZones6.StartC, 30.0),
							(fanZones6.StartC + 0.01, Math.Min(100.0, 30.0 + num171)),
							(fanZones6.HoldEndC, Math.Min(100.0, 45.0 + num171)),
							(fanZones6.RecoverEndC, Math.Min(100.0, 85.0 + num171)),
							(85.0, 100.0)
						}
					};
					GpuFanCurveService.FanZones value19 = value18;
					Run run13 = Closed(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHU(), a92, num169, item70, modern: true, 1800.0, zeroLive: false, Sc, value19);
					num167++;
					if (run13.TailReversals >= 6)
					{
						num166++;
					}
					if (run12.TailReversals > 3 || run12.MaxStepUp > 20.0)
					{
						defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(26, 5);
						defaultInterpolatedStringHandler.AppendFormatted(item69);
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bGW());
						defaultInterpolatedStringHandler.AppendFormatted(num169);
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bHs());
						defaultInterpolatedStringHandler.AppendFormatted(F(part));
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bHT());
						defaultInterpolatedStringHandler.AppendFormatted(run12.TailReversals);
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bHt());
						defaultInterpolatedStringHandler.AppendFormatted(F(run12.MaxStepUp));
						list7.Add(defaultInterpolatedStringHandler.ToStringAndClear());
					}
					if (num169 == 30 && part == 0.64)
					{
						defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(23, 5);
						defaultInterpolatedStringHandler.AppendFormatted(item69);
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bHU());
						defaultInterpolatedStringHandler.AppendFormatted(F(run12.TailT));
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bGJ());
						defaultInterpolatedStringHandler.AppendFormatted(F(run12.TailFan));
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bHu());
						defaultInterpolatedStringHandler.AppendFormatted(run12.TailReversals);
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bHV());
						defaultInterpolatedStringHandler.AppendFormatted(run13.TailReversals);
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
						list6.Add(defaultInterpolatedStringHandler.ToStringAndClear());
					}
					double Sc(double num116)
					{
						if (!(num116 < 400.0))
						{
							return part;
						}
						return 1.0;
					}
				}
			}
		}
		string arg39 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bHv();
		bool arg40 = list7.Count == 0 && num166 > 0;
		string text37 = ((list7.Count == 0) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX() : (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ahd() + string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.asa(), list7.Take(3)) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.asa()));
		string text38 = string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.asa(), list6);
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(94, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bHW());
		defaultInterpolatedStringHandler.AppendFormatted(num166);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aez());
		defaultInterpolatedStringHandler.AppendFormatted(num167);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bHw());
		R(arg39, arg40, text37 + text38 + defaultInterpolatedStringHandler.ToStringAndClear());
		Plant p = new Plant(40.0, 70.0, 90.0, 55.0, 70.0, 58.0, 2.0, 50.0);
		Run run14 = Closed(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHU(), Measured(p), 30, p, modern: true, 2100.0, zeroLive: false, Sc2);
		Run run15 = Closed(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHU(), Old(p), 30, p, modern: false, 2100.0, zeroLive: false, Sc2);
		GpuFanCurveService.FanZones fanZones7 = GpuFanCurveService.BuildZones(GpuFanCurveService.Spec(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHU()), Measured(p));
		string arg41 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bHX();
		bool arg42 = fanZones7.Measured && run14.LastCmd == -1 && run15.LastCmd >= 30;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(94, 4);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bGi());
		defaultInterpolatedStringHandler.AppendFormatted(F(Measured(p).LoadC));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bGJ());
		defaultInterpolatedStringHandler.AppendFormatted(F(Measured(p).DefPct));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bHx());
		defaultInterpolatedStringHandler.AppendFormatted(F(fanZones7.StartC));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bHY());
		defaultInterpolatedStringHandler.AppendFormatted(F(fanZones7.StopC));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bHy());
		string text39 = defaultInterpolatedStringHandler.ToStringAndClear();
		string text40;
		if (run14.LastCmd != -1)
		{
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(9, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bHZ());
			defaultInterpolatedStringHandler.AppendFormatted(run14.LastCmd);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BUR());
			text40 = defaultInterpolatedStringHandler.ToStringAndClear();
		}
		else
		{
			text40 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bHz();
		}
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(31, 1);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bhA());
		defaultInterpolatedStringHandler.AppendFormatted(run15.LastCmd);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BUR());
		R(arg41, arg42, text39 + text40 + defaultInterpolatedStringHandler.ToStringAndClear());
		List<string> list8 = new List<string>();
		List<string> list9 = new List<string>();
		(string, Plant)[] array9 = new(string, Plant)[3]
		{
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bGR(), Ticket19()),
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bGT(), Dev3083()),
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bGU(), Dev2884())
		};
		for (int num172 = 0; num172 < array9.Length; num172++)
		{
			(string, Plant) tuple80 = array9[num172];
			string item71 = tuple80.Item1;
			Plant pk = tuple80.Item2;
			string[] array4 = new string[2]
			{
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHt(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHU()
			};
			foreach (string to in array4)
			{
				GpuFanCurveService.ScanAnchors am = Measured(pk);
				Run run16 = Closed(to, am, 40, pk, modern: true, 1800.0);
				var (run17, value20) = Switch();
				if (Math.Abs(run17.TailFan - run16.TailFan) > 5.5 || Math.Abs(run17.TailT - run16.TailT) > 1.2)
				{
					defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(19, 6);
					defaultInterpolatedStringHandler.AppendFormatted(item71);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BMS());
					defaultInterpolatedStringHandler.AppendFormatted(to);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cz());
					defaultInterpolatedStringHandler.AppendFormatted(F(run17.TailT));
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bGJ());
					defaultInterpolatedStringHandler.AppendFormatted(F(run17.TailFan));
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bha());
					defaultInterpolatedStringHandler.AppendFormatted(F(run16.TailT));
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bGJ());
					defaultInterpolatedStringHandler.AppendFormatted(F(run16.TailFan));
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BUR());
					list9.Add(defaultInterpolatedStringHandler.ToStringAndClear());
				}
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(20, 5);
				defaultInterpolatedStringHandler.AppendFormatted(item71);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bhB());
				defaultInterpolatedStringHandler.AppendFormatted(value20);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bhb());
				defaultInterpolatedStringHandler.AppendFormatted(to);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
				defaultInterpolatedStringHandler.AppendFormatted(F(run17.TailFan));
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bhC());
				defaultInterpolatedStringHandler.AppendFormatted(F(run16.TailFan));
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZA());
				list8.Add(defaultInterpolatedStringHandler.ToStringAndClear());
				(Run Tail, int Cmd) Switch()
				{
					GpuFanCurveService.FanZones fanZones11 = GpuFanCurveService.BuildZones(GpuFanCurveService.Spec(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHu()), am);
					GpuFanCurveService.FanLoopState st = new GpuFanCurveService.FanLoopState(GpuFanCurveService.Spec(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHu()), fanZones11, 40);
					List<double> list18 = new List<double>();
					Run run38 = Drive(st, fanZones11, pk, modern: true, 0.0, 900.0, zeroLive: false, null, pk.IdleC, -1, list18);
					GpuFanCurveService.FanZones fanZones12 = GpuFanCurveService.BuildZones(GpuFanCurveService.Spec(to), am);
					return (Tail: Drive(new GpuFanCurveService.FanLoopState(GpuFanCurveService.Spec(to), fanZones12, 40), fanZones12, pk, modern: true, 900.0, 1800.0, zeroLive: false, null, list18[list18.Count - 1], run38.LastCmd), Cmd: run38.LastCmd);
				}
			}
		}
		R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bhc(), list9.Count == 0, ((list9.Count == 0) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX() : (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ahd() + string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.asa(), list9) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.asa())) + string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.asa(), list8));
		(double tempC, int fanPct) tuple82 = GpuFanCurveService.PredictOn(GpuFanCurveService.BuildZones(GpuFanCurveService.Spec(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHU()), a89), a89, a89.DefPct);
		double item72 = tuple82.tempC;
		int item73 = tuple82.fanPct;
		(double tempC, int fanPct) tuple83 = GpuFanCurveService.PredictOn(GpuFanCurveService.BuildZones(GpuFanCurveService.Spec(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHU()), a90), a90, plant9.BasePct);
		double item74 = tuple83.tempC;
		int item75 = tuple83.fanPct;
		string arg43 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bhD();
		bool arg44 = Math.Abs(item72 - item52) <= 1.0 && Math.Abs((double)item73 - item53) <= 4.0 && item74 >= item52 + 5.0;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(93, 6);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bhd());
		defaultInterpolatedStringHandler.AppendFormatted(F(item72));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bGJ());
		defaultInterpolatedStringHandler.AppendFormatted(item73);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bhE());
		defaultInterpolatedStringHandler.AppendFormatted(F(item52));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bGJ());
		defaultInterpolatedStringHandler.AppendFormatted(F(item53));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bhe());
		defaultInterpolatedStringHandler.AppendFormatted(F(item74));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bGJ());
		defaultInterpolatedStringHandler.AppendFormatted(item75);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bhF());
		R(arg43, arg44, defaultInterpolatedStringHandler.ToStringAndClear());
		AgentSettings agentSettings = S(67.3, 75.8);
		(double tempC, int fanPct) tuple84 = GpuFanCurveService.PredictFor(agentSettings, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHU(), 40);
		double item76 = tuple84.tempC;
		int item77 = tuple84.fanPct;
		GpuFanCurveService.ScanAnchors a93 = GpuFanCurveService.AnchorsFrom(agentSettings);
		double item78 = GpuFanCurveService.PredictOn(GpuFanCurveService.FloorZones(GpuFanCurveService.BuildZones(GpuFanCurveService.Spec(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHU()), a93), 40), a93, agentSettings.FanDefaultPctAtLoad).tempC;
		string arg45 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bhf();
		bool arg46 = item76 == 67.0 && Math.Abs(item77 - 76) <= 1 && item78 != 67.0 && GpuFanCurveService.LoadForDisplayOf(agentSettings) == 67.3 && GpuFanCurveService.LoadForDisplayOf(S(0.0, 0.0)) == 71.5;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(119, 5);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bhG());
		defaultInterpolatedStringHandler.AppendFormatted(F(item76));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bGJ());
		defaultInterpolatedStringHandler.AppendFormatted(item77);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bhg());
		defaultInterpolatedStringHandler.AppendFormatted(F(GpuFanCurveService.LoadForDisplayOf(agentSettings)));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bhH());
		defaultInterpolatedStringHandler.AppendFormatted(F(item78));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bhh());
		defaultInterpolatedStringHandler.AppendFormatted(F(GpuFanCurveService.LoadForDisplayOf(S(0.0, 0.0))));
		R(arg45, arg46, defaultInterpolatedStringHandler.ToStringAndClear());
		GpuFanCurveService.ScanAnchors a88 = new GpuFanCurveService.ScanAnchors(55.4, 56.0, 76.7, -0.25);
		GpuFanCurveService.FanZones z2 = GpuFanCurveService.BuildZones(GpuFanCurveService.Spec(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHt()), a88);
		(double tempC, int fanPct) tuple85 = GpuFanCurveService.PredictOn(z2, a88, 69.0);
		double item79 = tuple85.tempC;
		int item80 = tuple85.fanPct;
		double num173 = a88.LoadC;
		int num174 = 69;
		for (int num175 = 0; num175 < 16; num175++)
		{
			num174 = GpuFanCurveService.EvalCurve(z2.Points, num173);
			num173 = (num173 + Math.Clamp(a88.LoadC + a88.SlopeCPerPct * (double)(num174 - 69), a88.IdleC, 90.0)) / 2.0;
		}
		bool flag2 = G(item79 - 0.6) <= 0.0 && G(item79 + 0.6) >= 0.0;
		string arg47 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bhI();
		bool arg48 = flag2 && (Math.Abs(num173 - item79) >= 2.0 || Math.Abs(num174 - item80) >= 10);
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(92, 5);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bgd());
		defaultInterpolatedStringHandler.AppendFormatted(F(item79));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bGJ());
		defaultInterpolatedStringHandler.AppendFormatted(item80);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bhi());
		defaultInterpolatedStringHandler.AppendFormatted(flag2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bhJ());
		defaultInterpolatedStringHandler.AppendFormatted(F(Math.Round(num173)));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bGJ());
		defaultInterpolatedStringHandler.AppendFormatted(num174);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BUR());
		R(arg47, arg48, defaultInterpolatedStringHandler.ToStringAndClear());
		GpuFanCurveService.ScanAnchors a94 = new GpuFanCurveService.ScanAnchors(45.0, 52.0, 54.0, -0.3, 60.0);
		GpuFanCurveService.FanZones z4 = GpuFanCurveService.BuildZones(GpuFanCurveService.Spec(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHt()), a94);
		(double tempC, int fanPct) tuple86 = GpuFanCurveService.PredictOn(z4, a94, 60.0);
		double item81 = tuple86.tempC;
		int item82 = tuple86.fanPct;
		GpuFanCurveService.ScanAnchors a95 = new GpuFanCurveService.ScanAnchors(40.0, 50.0, 47.0, -0.3, 60.0);
		GpuFanCurveService.FanZones z5 = GpuFanCurveService.BuildZones(GpuFanCurveService.Spec(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHt()), a95);
		(double tempC, int fanPct) tuple87 = GpuFanCurveService.PredictOn(z5, a95, 60.0);
		double item83 = tuple87.tempC;
		int item84 = tuple87.fanPct;
		(double, int)[] source = new double[3] { 58.8, 58.9, 59.0 }.Select(delegate(double loadC)
		{
			GpuFanCurveService.ScanAnchors a103 = new GpuFanCurveService.ScanAnchors(40.0, 44.0, loadC, -0.19);
			return GpuFanCurveService.PredictOn(GpuFanCurveService.BuildZones(GpuFanCurveService.Spec(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHt()), a103), a103, 52.0);
		}).ToArray();
		string arg49 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bhj();
		bool arg50 = z4.StopC < a94.LoadC && z4.StartC > a94.LoadC && item81 > a94.LoadC && item82 < 60 && z5.FanStop && a95.LoadC <= z5.StopC && item83 == 47.0 && item84 == 60 && source.Max(((double tempC, int fanPct) x) => x.tempC) - source.Min(((double tempC, int fanPct) x) => x.tempC) <= 1.0 && source.Max(((double tempC, int fanPct) x) => x.fanPct) - source.Min(((double tempC, int fanPct) x) => x.fanPct) <= 3;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(168, 7);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bhK());
		defaultInterpolatedStringHandler.AppendFormatted(F(z4.StopC));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bhk());
		defaultInterpolatedStringHandler.AppendFormatted(F(z4.StartC));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bhL());
		defaultInterpolatedStringHandler.AppendFormatted(F(item81));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bGJ());
		defaultInterpolatedStringHandler.AppendFormatted(item82);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bhl());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bhM());
		defaultInterpolatedStringHandler.AppendFormatted(F(z5.StopC));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bhm());
		defaultInterpolatedStringHandler.AppendFormatted(F(item83));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bGJ());
		defaultInterpolatedStringHandler.AppendFormatted(item84);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bhN());
		R(arg49, arg50, defaultInterpolatedStringHandler.ToStringAndClear() + string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET(), source.Select(delegate((double tempC, int fanPct) x)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler12 = new DefaultInterpolatedStringHandler(1, 2);
			defaultInterpolatedStringHandler12.AppendFormatted(F(x.tempC));
			defaultInterpolatedStringHandler12.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
			defaultInterpolatedStringHandler12.AppendFormatted(x.fanPct);
			return defaultInterpolatedStringHandler12.ToStringAndClear();
		})));
		List<string> list10 = new List<string>();
		double num176 = 0.0;
		double num177 = 0.0;
		double num178 = 0.0;
		int num179 = 0;
		int num180 = 0;
		int num181 = 0;
		string text41 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		array9 = new(string, Plant)[9]
		{
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bGR(), Ticket19()),
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bGr(), Ticket19(1.0)),
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bhn(), Ticket19(3.0)),
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bGS(), Quiet3080()),
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bhO(), Quiet3080(2.0)),
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bGs(), Quiet3210()),
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bGT(), Dev3083()),
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bGt(), Dev268()),
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bho(), Dev2884(3.0))
		};
		for (int num182 = 0; num182 < array9.Length; num182++)
		{
			(string, Plant) tuple88 = array9[num182];
			string item85 = tuple88.Item1;
			Plant item86 = tuple88.Item2;
			array = new double[3] { 30.0, 60.0, 80.0 };
			foreach (double num183 in array)
			{
				double[] array8 = new double[3] { 2.0, 10.0, 21.0 };
				foreach (double num184 in array8)
				{
					(double T, double D) tuple89 = item86.CardAlone();
					double item87 = tuple89.T;
					double item88 = tuple89.D;
					FanScanRules.CardAlone? cardAlone = Estimate(item86, num183, num184);
					if (cardAlone.HasValue)
					{
						FanScanRules.CardAlone valueOrDefault = cardAlone.GetValueOrDefault();
						num181++;
						double num185 = item86.LineAt(item86.BasePct);
						if (valueOrDefault.TempC <= Math.Max(num185, item87) + 1.0 && valueOrDefault.TempC >= Math.Min(num185, item87) - 1.5)
						{
							num180++;
						}
						else if (text41.Length == 0)
						{
							defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(24, 6);
							defaultInterpolatedStringHandler.AppendFormatted(item85);
							defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bhP());
							defaultInterpolatedStringHandler.AppendFormatted(F(num183));
							defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bhp());
							defaultInterpolatedStringHandler.AppendFormatted(F(num184));
							defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cz());
							defaultInterpolatedStringHandler.AppendFormatted(F(valueOrDefault.TempC));
							defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bhQ());
							defaultInterpolatedStringHandler.AppendFormatted(F(item87));
							defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bhq());
							defaultInterpolatedStringHandler.AppendFormatted(F(num185));
							text41 = defaultInterpolatedStringHandler.ToStringAndClear();
						}
						if (!(num183 > 60.0))
						{
							GpuFanCurveService.ScanAnchors a96 = new GpuFanCurveService.ScanAnchors(item86.IdleC, item86.IdleC, valueOrDefault.TempC, Math.Round(item86.Slope, 4), valueOrDefault.FanPin, valueOrDefault.Settled);
							Run run18 = Closed(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHU(), a96, 0, item86, modern: true);
							Run run19 = Closed(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHU(), Old(item86), 0, item86, modern: false);
							num176 = Math.Max(num176, Math.Abs(run18.TailT - item87));
							num177 = Math.Max(num177, Math.Abs(run18.TailFan - item88));
							num178 = Math.Max(num178, run19.TailT - item87);
							if (num183 == 30.0 && num184 == 10.0)
							{
								defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(25, 5);
								defaultInterpolatedStringHandler.AppendFormatted(item85);
								defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bhR());
								defaultInterpolatedStringHandler.AppendFormatted(F(item87));
								defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bGJ());
								defaultInterpolatedStringHandler.AppendFormatted(F(item88));
								defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bhr());
								defaultInterpolatedStringHandler.AppendFormatted(F(run18.TailT));
								defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bGJ());
								defaultInterpolatedStringHandler.AppendFormatted(F(run18.TailFan));
								defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BUR());
								list10.Add(defaultInterpolatedStringHandler.ToStringAndClear());
							}
						}
					}
					else
					{
						num179++;
					}
				}
			}
		}
		string arg51 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bhS();
		bool arg52 = num179 == 0 && num176 <= 2.5 && num177 <= 12.0;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(101, 4);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bhs());
		defaultInterpolatedStringHandler.AppendFormatted(F(num176));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bhT());
		defaultInterpolatedStringHandler.AppendFormatted(F(num177));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bht());
		defaultInterpolatedStringHandler.AppendFormatted(num179);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.TK());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bhU());
		defaultInterpolatedStringHandler.AppendFormatted(F(num178));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bGq());
		R(arg51, arg52, defaultInterpolatedStringHandler.ToStringAndClear() + string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oW(), list10));
		List<string> list11 = new List<string>();
		int num186 = 0;
		int num187 = 0;
		array9 = new(string, Plant)[9]
		{
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bhu(), Dev2951()),
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bhV(), Dev2951(1.0)),
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bhv(), Dev2972()),
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bhW(), Dev3042()),
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bhw(), Dev3042(2.0)),
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bGS(), Quiet3080()),
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bhO(), Quiet3080(2.0)),
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bGs(), Quiet3210()),
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bhX(), Quiet3210(2.0))
		};
		FanScanRules.CardAlone? cardAlone2;
		for (int num188 = 0; num188 < array9.Length; num188++)
		{
			(string, Plant) tuple90 = array9[num188];
			string item89 = tuple90.Item1;
			Plant item90 = tuple90.Item2;
			array = new double[2] { 30.0, 60.0 };
			foreach (double num189 in array)
			{
				double[] array8 = new double[3] { 2.0, 10.0, 21.0 };
				foreach (double num190 in array8)
				{
					cardAlone2 = Estimate(item90, num189, num190);
					if (!cardAlone2.HasValue)
					{
						continue;
					}
					FanScanRules.CardAlone valueOrDefault2 = cardAlone2.GetValueOrDefault();
					if (!valueOrDefault2.Settled)
					{
						num187++;
						double item91 = item90.CardAlone().T;
						Run run20 = Closed(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHU(), Old(item90), 0, item90, modern: false);
						Run run21 = Closed(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHU(), new GpuFanCurveService.ScanAnchors(item90.IdleC, item90.IdleC, valueOrDefault2.TempC, Math.Round(item90.Slope, 4), valueOrDefault2.FanPin, DefSettled: false), 0, item90, modern: true);
						Run run22 = Closed(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHU(), new GpuFanCurveService.ScanAnchors(item90.IdleC, item90.IdleC, valueOrDefault2.TempC, Math.Round(item90.Slope, 4), valueOrDefault2.FanPin), 0, item90, modern: true);
						if (run21.TailT > Math.Max(run20.TailT, item91) + 0.5)
						{
							defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(27, 6);
							defaultInterpolatedStringHandler.AppendFormatted(item89);
							defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bhP());
							defaultInterpolatedStringHandler.AppendFormatted(F(num189));
							defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bhp());
							defaultInterpolatedStringHandler.AppendFormatted(F(num190));
							defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cz());
							defaultInterpolatedStringHandler.AppendFormatted(F(run21.TailT));
							defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bhx());
							defaultInterpolatedStringHandler.AppendFormatted(F(run20.TailT));
							defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bhY());
							defaultInterpolatedStringHandler.AppendFormatted(F(item91));
							list11.Add(defaultInterpolatedStringHandler.ToStringAndClear());
						}
						if (run22.TailT > Math.Max(run20.TailT, item91) + 0.5)
						{
							num186++;
						}
					}
				}
			}
		}
		string arg53 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bhy();
		bool arg54 = list11.Count == 0 && num187 > 20 && num186 > 0;
		string text42 = ((list11.Count == 0) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX() : (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ahd() + string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.asa(), list11.Take(3)) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.asa()));
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(68, 1);
		defaultInterpolatedStringHandler.AppendFormatted(num187);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bhZ());
		string text43 = defaultInterpolatedStringHandler.ToStringAndClear();
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(97, 1);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bhz());
		defaultInterpolatedStringHandler.AppendFormatted(num186);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bIA());
		R(arg53, arg54, text42 + text43 + defaultInterpolatedStringHandler.ToStringAndClear());
		string arg55 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bIa();
		bool arg56 = num180 == num181 && num181 > 60;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(19, 3);
		defaultInterpolatedStringHandler.AppendFormatted(num180);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aez());
		defaultInterpolatedStringHandler.AppendFormatted(num181);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bIB());
		defaultInterpolatedStringHandler.AppendFormatted((text41.Length > 0) ? (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bIb() + text41) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		R(arg55, arg56, defaultInterpolatedStringHandler.ToStringAndClear());
		Plant plant12 = Ticket19();
		FanScanRules.CardAlone? cardAlone3 = Estimate(plant12, 40.0, 10.0);
		FanScanRules.CardAlone? cardAlone4 = Estimate(plant12, 40.0, 10.0, released: false);
		FanScanRules.CardAlone? cardAlone5 = FanScanRules.CardAloneFromTrace(Flat(20000, 67.0, 76.0), released: true, settled: false, amd: false, 40, 40.0, 90, 90.0, 79.0, plant12.Slope, 59.4, 71.5, 35.0);
		FanScanRules.CardAlone? cardAlone6 = FanScanRules.CardAloneFromTrace(Flat(40000, 67.0, 90.0), released: true, settled: true, amd: true, 40, 55.0, 90, null, 79.0, plant12.Slope, 59.4, 71.5, 35.0);
		FanScanRules.CardAlone? cardAlone7 = FanScanRules.CardAloneFromTrace(Flat(40000, 67.0, 90.0), released: true, settled: true, amd: true, 40, 55.0, 90, 60.0, 79.0, plant12.Slope, 59.4, 71.5, 35.0);
		FanScanRules.CardAlone? cardAlone8 = FanScanRules.CardAloneFromTrace(Flat(40000, 67.0, 90.0), released: true, settled: true, amd: true, 40, 55.0, 90, 105.0, 79.0, plant12.Slope, 59.4, 71.5, 35.0);
		FanScanRules.CardAlone? cardAlone9 = FanScanRules.CardAloneFromTrace(Flat(40000, 50.0, 60.0), released: true, settled: true, amd: false, 30, 30.0, 90, 90.0, 63.7, -0.2, 49.4, 54.0, 45.0);
		FanScanRules.CardAlone? cardAlone10 = FanScanRules.CardAloneFromTrace(Flat(40000, 64.0, 70.0), released: true, settled: false, amd: false, 40, 40.0, 90, 90.0, 79.0, plant12.Slope, 59.4, 71.5, 35.0);
		(FanScanRules.CardAlone?, string) tuple91 = FanScanRules.CardAloneEval(Ramp(40000, 64.0, 80.0, 66.0), released: true, settled: false, amd: false, 40, 40.0, 90, 90.0, 79.0, plant12.Slope, 59.4, 71.5, 35.0);
		FanScanRules.CardAlone? cardAlone11 = FanScanRules.CardAloneFromTrace(Ramp(40000, 64.0, 66.0, 80.0), released: true, settled: false, amd: false, 40, 40.0, 90, 90.0, 79.0, plant12.Slope, 59.4, 71.5, 35.0);
		(FanScanRules.CardAlone?, string) tuple92 = FanScanRules.CardAloneEval(Flat(40000, 67.0, 76.0), released: true, settled: true, amd: false, 40, 40.0, 90, 90.0, 79.0, 0.05, 59.4, 71.5, 35.0);
		(FanScanRules.CardAlone?, string) tuple93 = FanScanRules.CardAloneEval(Flat(40000, 80.0, 76.0), released: true, settled: true, amd: false, 40, 40.0, 90, 90.0, 79.0, plant12.Slope, 59.4, 71.5, 35.0);
		(FanScanRules.CardAlone?, string) tuple94 = FanScanRules.CardAloneEval(Flat(40000, 58.0, 88.0), released: true, settled: true, amd: false, 40, 40.0, 90, 90.0, 79.0, plant12.Slope, 59.4, 71.5, 35.0);
		string arg57 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bIC();
		int num191;
		if (cardAlone3.HasValue && !cardAlone4.HasValue && !cardAlone5.HasValue && !cardAlone6.HasValue && !cardAlone7.HasValue && cardAlone8.HasValue && cardAlone8.GetValueOrDefault().FanPin == 75.0 && !cardAlone9.HasValue && cardAlone10.HasValue && Math.Abs(cardAlone10.GetValueOrDefault().TempC - Math.Round(plant12.LineAt(70.0), 1)) < 0.05)
		{
			(cardAlone2, _) = tuple91;
			if (!cardAlone2.HasValue && tuple91.Item2.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bIc()) && cardAlone11.HasValue)
			{
				(cardAlone2, _) = tuple92;
				if (!cardAlone2.HasValue && tuple92.Item2.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bID()))
				{
					(cardAlone2, _) = tuple93;
					if (!cardAlone2.HasValue && tuple93.Item2.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bId()))
					{
						cardAlone2 = tuple94.Item1;
						num191 = ((!cardAlone2.HasValue) ? 1 : 0);
						goto IL_d10e;
					}
				}
			}
		}
		num191 = 0;
		goto IL_d10e;
		IL_ac6d:
		string value21;
		defaultInterpolatedStringHandler.AppendFormatted(value21);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bIl());
		R(arg57, (byte)num191 != 0, defaultInterpolatedStringHandler.ToStringAndClear());
		double sl = -0.3460317460317461;
		(FanScanRules.CardAlone?, string) tuple98 = Eval(63.0, settled: true);
		(FanScanRules.CardAlone?, string) tuple99 = Eval(Math.Round(Line(83.2), 1) - 1.0, settled: true);
		(FanScanRules.CardAlone?, string) tuple100 = Eval(63.0, settled: false);
		(FanScanRules.CardAlone?, string) tuple101 = Eval(Math.Round(Line(83.2), 1) - 2.5, settled: true);
		(FanScanRules.CardAlone?, string) tuple102 = FanScanRules.CardAloneEval(Flat2(30000, 72.0, 60.0), released: true, settled: true, amd: false, 37, 37.0, 100, 100.0, 82.9, sl, 61.1, Line(70.0), 39.0);
		Plant plant13 = new Plant(37.0, 82.9, 100.0, 61.1, 70.0, 64.0, 2.5, 39.0);
		var (num192, num193) = plant13.CardAlone();
		(cardAlone2, _) = tuple98;
		GpuFanCurveService.ScanAnchors scanAnchors3;
		if (cardAlone2.HasValue)
		{
			FanScanRules.CardAlone valueOrDefault3 = cardAlone2.GetValueOrDefault();
			scanAnchors3 = new GpuFanCurveService.ScanAnchors(39.0, 39.0, valueOrDefault3.TempC, Math.Round(sl, 4), valueOrDefault3.FanPin, valueOrDefault3.Settled);
		}
		else
		{
			scanAnchors3 = new GpuFanCurveService.ScanAnchors(39.0, 39.0, 0.0, 0.0);
		}
		GpuFanCurveService.ScanAnchors a97 = scanAnchors3;
		GpuFanCurveService.ScanAnchors a98 = new GpuFanCurveService.ScanAnchors(39.0, 39.0, 63.0, Math.Round(sl, 4), 83.2);
		Run run23 = Closed(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHU(), a97, 37, plant13, modern: true);
		Run run24 = Closed(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHU(), a98, 37, plant13, modern: true);
		Run run25 = Closed(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHt(), a97, 37, plant13, modern: true);
		string arg58 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bIM();
		(cardAlone2, _) = tuple98;
		int num194;
		if (cardAlone2.HasValue)
		{
			FanScanRules.CardAlone valueOrDefault4 = cardAlone2.GetValueOrDefault();
			if (!valueOrDefault4.Settled && Math.Abs(valueOrDefault4.TempC - Math.Round(Line(83.2), 1)) < 0.05 && valueOrDefault4.FanPin == 83.2 && tuple98.Item2.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bIm()))
			{
				(cardAlone2, _) = tuple99;
				if (cardAlone2.HasValue)
				{
					FanScanRules.CardAlone valueOrDefault5 = cardAlone2.GetValueOrDefault();
					if (valueOrDefault5.Settled && Math.Abs(valueOrDefault5.TempC - (Math.Round(Line(83.2), 1) - 1.0)) < 0.05)
					{
						(cardAlone2, _) = tuple100;
						if (cardAlone2.HasValue)
						{
							FanScanRules.CardAlone valueOrDefault6 = cardAlone2.GetValueOrDefault();
							if (!valueOrDefault6.Settled && valueOrDefault6.TempC == tuple98.Item1?.TempC)
							{
								(cardAlone2, _) = tuple101;
								if (cardAlone2.HasValue)
								{
									FanScanRules.CardAlone valueOrDefault7 = cardAlone2.GetValueOrDefault();
									if (!valueOrDefault7.Settled && Math.Abs(valueOrDefault7.TempC - Math.Round(Line(83.2), 1)) < 0.05)
									{
										(cardAlone2, _) = tuple102;
										if (!cardAlone2.HasValue && tuple102.Item2.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bIN()) && Math.Abs(run23.TailT - num192) <= 2.0 && run23.TailFan <= num193 + 6.0)
										{
											num194 = ((run24.TailFan >= run23.TailFan + 5.0) ? 1 : 0);
											goto IL_651f;
										}
									}
								}
							}
						}
					}
				}
			}
		}
		num194 = 0;
		goto IL_651f;
		IL_b289:
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(81, 6);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bKf());
		int?[] array10;
		defaultInterpolatedStringHandler.AppendFormatted(array10[0]);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bKG());
		defaultInterpolatedStringHandler.AppendFormatted(array10[1]);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bKg());
		defaultInterpolatedStringHandler.AppendFormatted(array10[2]);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bKH());
		int? num195 = array10[3];
		defaultInterpolatedStringHandler.AppendFormatted((!num195.HasValue) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kw() : array10[3].ToString());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oW());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bKh());
		defaultInterpolatedStringHandler.AppendFormatted(array10[4]);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bKI());
		num195 = array10[5];
		defaultInterpolatedStringHandler.AppendFormatted((!num195.HasValue) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kw() : array10[5].ToString());
		string arg59;
		int num196;
		R(arg59, (byte)num196 != 0, defaultInterpolatedStringHandler.ToStringAndClear());
		return;
		IL_d10e:
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(426, 14);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bIE());
		defaultInterpolatedStringHandler.AppendFormatted(cardAlone3?.TempC);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
		defaultInterpolatedStringHandler.AppendFormatted(cardAlone3?.FanPin);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bIe());
		defaultInterpolatedStringHandler.AppendFormatted((!cardAlone4.HasValue) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ke() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bIF());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.asa());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bIf());
		defaultInterpolatedStringHandler.AppendFormatted((!cardAlone5.HasValue) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ke() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bIF());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bIG());
		defaultInterpolatedStringHandler.AppendFormatted((!cardAlone6.HasValue) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ke() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bIF());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bIg());
		defaultInterpolatedStringHandler.AppendFormatted((!cardAlone7.HasValue) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ke() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bIF());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oW());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bIH());
		defaultInterpolatedStringHandler.AppendFormatted(cardAlone8?.FanPin);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bIh());
		defaultInterpolatedStringHandler.AppendFormatted((!cardAlone9.HasValue) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ke() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bIF());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.asa());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bII());
		defaultInterpolatedStringHandler.AppendFormatted(cardAlone10?.TempC);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bIi());
		(cardAlone2, _) = tuple91;
		defaultInterpolatedStringHandler.AppendFormatted((!cardAlone2.HasValue) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ke() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bIF());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bIJ());
		defaultInterpolatedStringHandler.AppendFormatted(tuple91.Item2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bIj());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bIK());
		defaultInterpolatedStringHandler.AppendFormatted(cardAlone11?.TempC);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bIk());
		(cardAlone2, _) = tuple92;
		defaultInterpolatedStringHandler.AppendFormatted((!cardAlone2.HasValue) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ke() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bIF());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.asa());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bIL());
		(cardAlone2, _) = tuple93;
		if (!cardAlone2.HasValue)
		{
			(cardAlone2, _) = tuple94;
			if (!cardAlone2.HasValue)
			{
				value21 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ke();
				goto IL_ac6d;
			}
		}
		value21 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bIF();
		goto IL_ac6d;
		IL_651f:
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(309, 14);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bIn());
		(cardAlone2, _) = tuple98;
		string value22;
		if (cardAlone2.HasValue)
		{
			FanScanRules.CardAlone valueOrDefault8 = cardAlone2.GetValueOrDefault();
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(12, 3);
			defaultInterpolatedStringHandler2.AppendFormatted(F(valueOrDefault8.TempC));
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bGJ());
			defaultInterpolatedStringHandler2.AppendFormatted(F(valueOrDefault8.FanPin));
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bIo());
			defaultInterpolatedStringHandler2.AppendFormatted(valueOrDefault8.Settled);
			value22 = defaultInterpolatedStringHandler2.ToStringAndClear();
		}
		else
		{
			value22 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bIO();
		}
		defaultInterpolatedStringHandler.AppendFormatted(value22);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bIP());
		defaultInterpolatedStringHandler.AppendFormatted(F(Line(83.2)));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bIp());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bIQ());
		(cardAlone2, _) = tuple99;
		string value23;
		if (cardAlone2.HasValue)
		{
			FanScanRules.CardAlone valueOrDefault9 = cardAlone2.GetValueOrDefault();
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler3 = new DefaultInterpolatedStringHandler(10, 2);
			defaultInterpolatedStringHandler3.AppendFormatted(F(valueOrDefault9.TempC));
			defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bIq());
			defaultInterpolatedStringHandler3.AppendFormatted(valueOrDefault9.Settled);
			value23 = defaultInterpolatedStringHandler3.ToStringAndClear();
		}
		else
		{
			value23 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bIO();
		}
		defaultInterpolatedStringHandler.AppendFormatted(value23);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.rS());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bIR());
		(cardAlone2, _) = tuple100;
		defaultInterpolatedStringHandler.AppendFormatted((!cardAlone2.HasValue) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bIO() : F(cardAlone2.GetValueOrDefault().TempC));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bIr());
		(cardAlone2, _) = tuple101;
		string value24;
		if (cardAlone2.HasValue)
		{
			FanScanRules.CardAlone valueOrDefault10 = cardAlone2.GetValueOrDefault();
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler4 = new DefaultInterpolatedStringHandler(10, 2);
			defaultInterpolatedStringHandler4.AppendFormatted(F(valueOrDefault10.TempC));
			defaultInterpolatedStringHandler4.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bIq());
			defaultInterpolatedStringHandler4.AppendFormatted(valueOrDefault10.Settled);
			value24 = defaultInterpolatedStringHandler4.ToStringAndClear();
		}
		else
		{
			value24 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bIO();
		}
		defaultInterpolatedStringHandler.AppendFormatted(value24);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bIS());
		(cardAlone2, _) = tuple102;
		defaultInterpolatedStringHandler.AppendFormatted((!cardAlone2.HasValue) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bIs() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bIF());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bIT());
		defaultInterpolatedStringHandler.AppendFormatted(F(num192));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bGJ());
		defaultInterpolatedStringHandler.AppendFormatted(F(num193));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bIt());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bIU());
		defaultInterpolatedStringHandler.AppendFormatted(F(run23.TailT));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bGJ());
		defaultInterpolatedStringHandler.AppendFormatted(F(run23.TailFan));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bIu());
		defaultInterpolatedStringHandler.AppendFormatted(F(run25.TailT));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bGJ());
		defaultInterpolatedStringHandler.AppendFormatted(F(run25.TailFan));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bIV());
		defaultInterpolatedStringHandler.AppendFormatted(F(run24.TailT));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bGJ());
		defaultInterpolatedStringHandler.AppendFormatted(F(run24.TailFan));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BUR());
		R(arg58, (byte)num194 != 0, defaultInterpolatedStringHandler.ToStringAndClear());
		List<GpuFanCurveService.ScanRecorder.Sample> list12 = new List<GpuFanCurveService.ScanRecorder.Sample>();
		for (long num197 = 0L; num197 <= 80000; num197 += 600)
		{
			if (num197 < 40000 || num197 >= 43000)
			{
				list12.Add(new GpuFanCurveService.ScanRecorder.Sample(num197, 60.0 + (double)num197 / 4000.0, 75.0 + (double)num197 / 4000.0, 1650.0 + (double)num197 / 100.0, 37.0, 1650.0 + (double)num197 / 100.0, 162.0));
			}
		}
		string text44 = GpuFanCurveService.ScanRecorder.FormatPhase(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bIv(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bIW(), 37, list12, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bIw());
		string[] array11 = Field(text44, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aYa()).Split(',');
		Regex regex = new Regex(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bIX());
		bool flag3 = !regex.IsMatch(text44);
		bool flag4 = regex.IsMatch(text44.Replace(',', '_'));
		GpuFanCurveService.ScanRecorder scanRecorder = new GpuFanCurveService.ScanRecorder();
		for (int num198 = 0; num198 < 20; num198++)
		{
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bGO());
			defaultInterpolatedStringHandler.AppendFormatted(num198);
			scanRecorder.Set(defaultInterpolatedStringHandler.ToStringAndClear(), new string('x', 300));
		}
		string text45 = scanRecorder.DiagJson();
		Dictionary<string, string> dictionary2 = JsonSerializer.Deserialize<Dictionary<string, string>>(text45);
		int byteCount = Encoding.UTF8.GetByteCount(JsonSerializer.Serialize(Enumerable.Range(0, 16).ToDictionary(delegate(int value17)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler11 = new DefaultInterpolatedStringHandler(1, 1);
			defaultInterpolatedStringHandler11.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bGO());
			defaultInterpolatedStringHandler11.AppendFormatted(value17);
			return defaultInterpolatedStringHandler11.ToStringAndClear();
		}, (int _) => new string('x', 190))));
		string arg60 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bIx();
		bool arg61 = Field(text44, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bIY()) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bIy() && array11.Length == 80 && array11[0] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bIZ() && array11[41] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX() && array11[79] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bIz() && Field(text44, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.biA()) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bia() && text44.EndsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.biB(), StringComparison.Ordinal) && flag3 && flag4 && dictionary2.Count <= 16 && dictionary2.Values.All((string v) => v.Length <= 190) && Encoding.UTF8.GetByteCount(text45) <= 2048 && byteCount > 2048;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(227, 11);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bib());
		defaultInterpolatedStringHandler.AppendFormatted(Field(text44, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bIY()));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.biC());
		defaultInterpolatedStringHandler.AppendFormatted(array11.ElementAtOrDefault(0));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bic());
		defaultInterpolatedStringHandler.AppendFormatted(array11.ElementAtOrDefault(41));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.biD());
		defaultInterpolatedStringHandler.AppendFormatted(array11.ElementAtOrDefault(79));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bid());
		defaultInterpolatedStringHandler.AppendFormatted(array11.Length);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.TK());
		defaultInterpolatedStringHandler.AppendFormatted(text44.Length);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.biE());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bie());
		defaultInterpolatedStringHandler.AppendFormatted(flag3);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.biF());
		defaultInterpolatedStringHandler.AppendFormatted(flag4);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bif());
		defaultInterpolatedStringHandler.AppendFormatted(dictionary2.Count);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.biG());
		defaultInterpolatedStringHandler.AppendFormatted(Encoding.UTF8.GetByteCount(text45));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.big());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.biH());
		defaultInterpolatedStringHandler.AppendFormatted(byteCount);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.vH());
		R(arg60, arg61, defaultInterpolatedStringHandler.ToStringAndClear());
		bool flag5 = FanScanRules.CardAloneSettled(Tr(Exp, 25000), 25000L, 1.0);
		bool flag6 = FanScanRules.CardAloneSettled(Tr(Exp, 85000), 85000L, 1.0);
		bool flag7 = FanScanRules.CardAloneSettled(Tr((double num116) => (T: 67.0, F: 60.0 + ((num116 > 60.0) ? ((num116 - 60.0) * 0.5) : 0.0)), 85000), 85000L, 1.0);
		List<(long, double, double?)> samples = Tr((double _) => (T: 73.0, F: 100.0), 29500);
		List<(long, double, double?)> list13 = Tr((double _) => (T: 73.0, F: 100.0), 30000);
		bool flag8 = FanScanRules.CardAloneSettled(samples, 29500L, 1.0);
		bool flag9 = FanScanRules.CardAloneSettled(list13, 30000L, 1.0);
		FanScanRules.CardAlone? cardAlone12 = FanScanRules.CardAloneFromTrace(list13, released: true, flag9, amd: false, 40, 40.0, 90, 90.0, 90.0, -0.33, 70.0, 75.0, 35.0);
		string arg62 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bih();
		bool arg63 = !flag5 && flag6 && !flag7 && !flag8 && flag9 && (cardAlone12?.Settled ?? false);
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(165, 6);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.biI());
		defaultInterpolatedStringHandler.AppendFormatted(flag5);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bii());
		defaultInterpolatedStringHandler.AppendFormatted(flag6);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.biJ());
		defaultInterpolatedStringHandler.AppendFormatted(flag7);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.asa());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bij());
		defaultInterpolatedStringHandler.AppendFormatted(flag8);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.biK());
		defaultInterpolatedStringHandler.AppendFormatted(flag9);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bhm());
		string value25;
		if (cardAlone12.HasValue)
		{
			FanScanRules.CardAlone valueOrDefault11 = cardAlone12.GetValueOrDefault();
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler5 = new DefaultInterpolatedStringHandler(1, 2);
			defaultInterpolatedStringHandler5.AppendFormatted(valueOrDefault11.TempC);
			defaultInterpolatedStringHandler5.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
			defaultInterpolatedStringHandler5.AppendFormatted(valueOrDefault11.FanPin);
			value25 = defaultInterpolatedStringHandler5.ToStringAndClear();
		}
		else
		{
			value25 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bIO();
		}
		defaultInterpolatedStringHandler.AppendFormatted(value25);
		R(arg62, arg63, defaultInterpolatedStringHandler.ToStringAndClear());
		double num199 = FanScanRules.PinFromSensor(70.0, 30, 30.0, 90, 90.0);
		double num200 = FanScanRules.PinFromSensor(85.0, 30, 45.0, 90, 105.0);
		double num201 = FanScanRules.PinFromSensor(85.0, 30, null, 90, 105.0);
		double num202 = FanScanRules.PinFromSensor(85.0, 30, 95.0, 90, 100.0);
		string arg64 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bik();
		bool arg65 = Math.Abs(num199 - 70.0) < 0.01 && Math.Abs(num200 - 70.0) < 0.01 && Math.Abs(num201 - 85.0) < 0.01 && Math.Abs(num202 - 85.0) < 0.01;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(112, 4);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.biL());
		defaultInterpolatedStringHandler.AppendFormatted(F(num199));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bil());
		defaultInterpolatedStringHandler.AppendFormatted(F(num200));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.biM());
		defaultInterpolatedStringHandler.AppendFormatted(F(num201));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bim());
		defaultInterpolatedStringHandler.AppendFormatted(F(num202));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.biN());
		R(arg64, arg65, defaultInterpolatedStringHandler.ToStringAndClear());
		double num203 = FanScanRules.FanPerPin(67, 2650.0, 100, 3300.0);
		bool flag10 = FanScanRules.CardAloneSettled(Rpm((int num116) => 2811 + num116 % 3 * 9), 30000L, num203);
		bool flag11 = FanScanRules.CardAloneSettled(Rpm((int num116) => 2811 + num116 % 3 * 9), 30000L, 1.0);
		bool flag12 = FanScanRules.CardAloneSettled(Rpm((int num116) => (num116 / 10 % 2 == 0) ? 84.0 : 95.5), 30000L, 1.0);
		bool flag13 = FanScanRules.PinMapUsable(67, 2650.0, 100, 3300.0) && !FanScanRules.PinMapUsable(67, 2800.0, 100, 3000.0);
		double? num204 = GpuFanCurveService.LivePin(3250.0, amd: true, GpuFanCurveService.EncodePinMap(67, 2650.0, 100, 3300.0));
		(FanScanRules.CardAlone?, string) tuple119 = FanScanRules.CardAloneEval(Tail(2900.0, 2860.0), released: true, settled: false, amd: true, 67, 2650.0, 100, 3300.0, 72.0, -0.2, 65.4, 73.0, 35.0);
		(FanScanRules.CardAlone?, string) tuple120 = FanScanRules.CardAloneEval(Tail(2900.0, 2800.0), released: true, settled: false, amd: true, 67, 2650.0, 100, 3300.0, 72.0, -0.2, 65.4, 73.0, 35.0);
		(FanScanRules.CardAlone?, string) tuple121 = FanScanRules.CardAloneEval(Tail(2400.0, 2310.0), released: true, settled: false, amd: true, 30, 1420.0, 90, 3560.0, 80.0, -0.2, 66.0, 76.0, 35.0);
		(FanScanRules.CardAlone?, string) tuple122 = FanScanRules.CardAloneEval(Tail(2400.0, 2280.0), released: true, settled: false, amd: true, 30, 1420.0, 90, 3560.0, 80.0, -0.2, 66.0, 76.0, 35.0);
		bool flag14 = 90.0 >= FanScanRules.FanTol(2310.0, 3.0);
		List<(long, double)> list14 = new List<(long, double)>();
		for (int num205 = 0; num205 <= 25000; num205 += 1000)
		{
			list14.Add((num205, 60.0 + (double)num205 / 1000.0));
		}
		list14[list14.Count - 1] = (25000L, 99.0);
		double? num206 = GpuFanCurveService.TailMedian(list14, 10000L);
		string arg66 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bin();
		(cardAlone2, _) = tuple121;
		int num207;
		if (cardAlone2.HasValue)
		{
			cardAlone2 = tuple122.Item1;
			num207 = ((!cardAlone2.HasValue) ? 1 : 0);
		}
		else
		{
			num207 = 0;
		}
		int num208 = ((((uint)num207 & (flag14 ? 1u : 0u)) != 0 && num206.HasValue && Math.Abs(num206.GetValueOrDefault() - 80.0) < 0.01) ? 1 : 0);
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(192, 4);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.biO());
		(cardAlone2, _) = tuple121;
		defaultInterpolatedStringHandler.AppendFormatted((!cardAlone2.HasValue) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bIO() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bio());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.biP());
		(cardAlone2, _) = tuple122;
		defaultInterpolatedStringHandler.AppendFormatted((!cardAlone2.HasValue) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ke() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bip());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.asa());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.biQ());
		defaultInterpolatedStringHandler.AppendFormatted(flag14);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.biq());
		defaultInterpolatedStringHandler.AppendFormatted(F(num206.GetValueOrDefault(-1.0)));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.biR());
		R(arg66, (byte)num208 != 0, defaultInterpolatedStringHandler.ToStringAndClear());
		string arg67 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bir();
		int num209;
		if (flag10 && !flag11 && !flag12 && flag13 && num204.HasValue && Math.Abs(num204.GetValueOrDefault() - 97.46153846153845) < 0.01)
		{
			(cardAlone2, _) = tuple119;
			if (cardAlone2.HasValue)
			{
				(cardAlone2, _) = tuple120;
				if (!cardAlone2.HasValue && tuple120.Item2.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bIc()))
				{
					num209 = ((Math.Abs(FanScanRules.FanPerPin(30, 30.0, 90, 90.0) - 1.0) < 1E-09) ? 1 : 0);
					goto IL_7837;
				}
			}
		}
		num209 = 0;
		goto IL_7837;
		IL_7bd8:
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(273, 12);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bJO());
		FanKnee.Set? knee;
		defaultInterpolatedStringHandler.AppendFormatted((!knee.HasValue) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ke() : P(knee.GetValueOrDefault().Silent));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bJo());
		defaultInterpolatedStringHandler.AppendFormatted((!knee.HasValue) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ke() : P(knee.GetValueOrDefault().Balanced));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bJP());
		defaultInterpolatedStringHandler.AppendFormatted((!knee.HasValue) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ke() : P(knee.GetValueOrDefault().Cool));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.asa());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bJp());
		FanKnee.Curve? curve;
		defaultInterpolatedStringHandler.AppendFormatted((!curve.HasValue) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ke() : F(curve.GetValueOrDefault().T(68.0)));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bJQ());
		double num210;
		defaultInterpolatedStringHandler.AppendFormatted(F(num210));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bJq());
		FanKnee.Curve curve2;
		defaultInterpolatedStringHandler.AppendFormatted(F(curve2.T(68.0)));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bIp());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bJR());
		FanKnee.Set? set;
		string value26;
		if (set.HasValue)
		{
			FanKnee.Set valueOrDefault12 = set.GetValueOrDefault();
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler6 = new DefaultInterpolatedStringHandler(12, 4);
			defaultInterpolatedStringHandler6.AppendFormatted(P(valueOrDefault12.Silent));
			defaultInterpolatedStringHandler6.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.asa());
			defaultInterpolatedStringHandler6.AppendFormatted(P(valueOrDefault12.Balanced));
			defaultInterpolatedStringHandler6.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.asa());
			defaultInterpolatedStringHandler6.AppendFormatted(P(valueOrDefault12.Cool));
			defaultInterpolatedStringHandler6.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bJr());
			defaultInterpolatedStringHandler6.AppendFormatted(valueOrDefault12.Flat);
			value26 = defaultInterpolatedStringHandler6.ToStringAndClear();
		}
		else
		{
			value26 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ke();
		}
		defaultInterpolatedStringHandler.AppendFormatted(value26);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.asa());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bJS());
		FanKnee.Set? set2;
		string value27;
		if (set2.HasValue)
		{
			FanKnee.Set valueOrDefault13 = set2.GetValueOrDefault();
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler7 = new DefaultInterpolatedStringHandler(12, 4);
			defaultInterpolatedStringHandler7.AppendFormatted(P(valueOrDefault13.Silent));
			defaultInterpolatedStringHandler7.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.asa());
			defaultInterpolatedStringHandler7.AppendFormatted(P(valueOrDefault13.Balanced));
			defaultInterpolatedStringHandler7.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.asa());
			defaultInterpolatedStringHandler7.AppendFormatted(P(valueOrDefault13.Cool));
			defaultInterpolatedStringHandler7.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bJr());
			defaultInterpolatedStringHandler7.AppendFormatted(valueOrDefault13.Flat);
			value27 = defaultInterpolatedStringHandler7.ToStringAndClear();
		}
		else
		{
			value27 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ke();
		}
		defaultInterpolatedStringHandler.AppendFormatted(value27);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bJs());
		FanKnee.Set? set3;
		defaultInterpolatedStringHandler.AppendFormatted((!set3.HasValue) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ke() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bJT());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.asa());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bJt());
		FanKnee.Set? set4;
		defaultInterpolatedStringHandler.AppendFormatted((!set4.HasValue) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ke() : F(set4.GetValueOrDefault().Silent.Pct));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bJU());
		FanKnee.Set? set5;
		string value28;
		if (set5.HasValue)
		{
			FanKnee.Set valueOrDefault14 = set5.GetValueOrDefault();
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler8 = new DefaultInterpolatedStringHandler(6, 3);
			defaultInterpolatedStringHandler8.AppendFormatted(P(valueOrDefault14.Silent));
			defaultInterpolatedStringHandler8.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.asa());
			defaultInterpolatedStringHandler8.AppendFormatted(P(valueOrDefault14.Balanced));
			defaultInterpolatedStringHandler8.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.asa());
			defaultInterpolatedStringHandler8.AppendFormatted(P(valueOrDefault14.Cool));
			value28 = defaultInterpolatedStringHandler8.ToStringAndClear();
		}
		else
		{
			value28 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ke();
		}
		defaultInterpolatedStringHandler.AppendFormatted(value28);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.asa());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bJu());
		FanKnee.Set? set6;
		string value29;
		if (set6.HasValue)
		{
			FanKnee.Set valueOrDefault15 = set6.GetValueOrDefault();
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler9 = new DefaultInterpolatedStringHandler(6, 3);
			defaultInterpolatedStringHandler9.AppendFormatted(P(valueOrDefault15.Silent));
			defaultInterpolatedStringHandler9.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.asa());
			defaultInterpolatedStringHandler9.AppendFormatted(P(valueOrDefault15.Balanced));
			defaultInterpolatedStringHandler9.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.asa());
			defaultInterpolatedStringHandler9.AppendFormatted(P(valueOrDefault15.Cool));
			value29 = defaultInterpolatedStringHandler9.ToStringAndClear();
		}
		else
		{
			value29 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ke();
		}
		defaultInterpolatedStringHandler.AppendFormatted(value29);
		string arg68;
		int num211;
		R(arg68, (byte)num211 != 0, defaultInterpolatedStringHandler.ToStringAndClear());
		Plant plant14 = new Plant(37.0, 82.9, 100.0, 61.1, 70.0, 64.0, 2.5, 39.0, 50.0, 1.0, 0.0, 0.6);
		double slopeCPerPct = Math.Round(plant14.Slope, 4);
		GpuFanCurveService.ScanAnchors a99 = new GpuFanCurveService.ScanAnchors(39.0, 39.0, 66.9, slopeCPerPct, 83.2, DefSettled: false, knee);
		GpuFanCurveService.ScanAnchors a100 = new GpuFanCurveService.ScanAnchors(39.0, 39.0, 63.0, slopeCPerPct, 83.2);
		Run run26 = Closed(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHU(), a99, 37, plant14, modern: true);
		Run run27 = Closed(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHt(), a99, 37, plant14, modern: true);
		Run run28 = Closed(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHu(), a99, 37, plant14, modern: true);
		Run run29 = Closed(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHU(), a100, 37, plant14, modern: true);
		Run run30 = Closed(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHt(), a100, 37, plant14, modern: true);
		FanKnee.Set value30 = knee.Value;
		string arg69 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bJV();
		bool arg70 = Math.Abs(run26.TailT - value30.Balanced.TempC) <= 1.5 && Math.Abs(run26.TailFan - value30.Balanced.Pct) <= 6.0 && Math.Abs(run27.TailT - value30.Silent.TempC) <= 1.5 && run27.TailFan <= run26.TailFan && run28.TailFan >= run26.TailFan + 10.0 && run29.TailFan >= run26.TailFan + 8.0 && run26.TailFan - run27.TailFan < run29.TailFan - run30.TailFan;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(175, 14);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bJv());
		defaultInterpolatedStringHandler.AppendFormatted(F(run26.TailT));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bGJ());
		defaultInterpolatedStringHandler.AppendFormatted(F(run26.TailFan));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bJW());
		defaultInterpolatedStringHandler.AppendFormatted(P(value30.Balanced));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bJw());
		defaultInterpolatedStringHandler.AppendFormatted(F(run27.TailT));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bGJ());
		defaultInterpolatedStringHandler.AppendFormatted(F(run27.TailFan));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bJW());
		defaultInterpolatedStringHandler.AppendFormatted(P(value30.Silent));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.TK());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bJX());
		defaultInterpolatedStringHandler.AppendFormatted(F(run28.TailT));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bGJ());
		defaultInterpolatedStringHandler.AppendFormatted(F(run28.TailFan));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bJx());
		defaultInterpolatedStringHandler.AppendFormatted(F(run29.TailT));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bGJ());
		defaultInterpolatedStringHandler.AppendFormatted(F(run29.TailFan));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bGm());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bJY());
		defaultInterpolatedStringHandler.AppendFormatted(F(run30.TailT));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bGJ());
		defaultInterpolatedStringHandler.AppendFormatted(F(run30.TailFan));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bJy());
		defaultInterpolatedStringHandler.AppendFormatted(F(run29.TailFan - run30.TailFan));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vx());
		defaultInterpolatedStringHandler.AppendFormatted(F(run26.TailFan - run27.TailFan));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bJZ());
		R(arg69, arg70, defaultInterpolatedStringHandler.ToStringAndClear());
		int num212 = 0;
		int num213 = 0;
		int num214 = 0;
		int num215 = 0;
		int num216 = 0;
		int num217 = 0;
		string text46 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		array5 = new int[4] { 30, 37, 45, 55 };
		FanKnee.Set? set7;
		foreach (int num218 in array5)
		{
			int[] array12 = new int[2] { 90, 100 };
			foreach (int num219 in array12)
			{
				array = new double[4] { 70.0, 76.0, 82.0, 86.0 };
				foreach (double num220 in array)
				{
					double[] array8 = new double[3] { 8.0, 14.0, 20.0 };
					foreach (double num222 in array8)
					{
						double[] array13 = new double[2] { 35.0, 45.0 };
						foreach (double num224 in array13)
						{
							double num225 = num220 - num222;
							if (num225 < num224 + 6.0)
							{
								continue;
							}
							set7 = FanKnee.Profiles(new List<(double, double)>
							{
								(num218, num220),
								(num219, num225)
							}, num218, 0.0);
							if (!set7.HasValue)
							{
								continue;
							}
							FanKnee.Set valueOrDefault16 = set7.GetValueOrDefault();
							GpuFanCurveService.ScanAnchors an = new GpuFanCurveService.ScanAnchors(num224, num224, (num220 + num225) / 2.0, Math.Round((num225 - num220) / (double)(num219 - num218), 4), 0.0, DefSettled: true, valueOrDefault16);
							Dictionary<string, GpuFanCurveService.FanZones> dictionary3 = new string[3]
							{
								_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHt(),
								_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHU(),
								_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHu()
							}.ToDictionary((string result) => result, (string profile) => GpuFanCurveService.BuildZones(GpuFanCurveService.Spec(profile), an));
							foreach (KeyValuePair<string, GpuFanCurveService.FanZones> item102 in dictionary3)
							{
								item102.Deconstruct(out var key, out value18);
								string value31 = key;
								GpuFanCurveService.FanZones fanZones8 = value18;
								num212++;
								for (int num226 = 1; num226 < fanZones8.Points.Length; num226++)
								{
									if (fanZones8.Points[num226].t <= fanZones8.Points[num226 - 1].t || fanZones8.Points[num226].p < 0.0 || fanZones8.Points[num226].p > 100.0)
									{
										num213++;
										if (text46.Length == 0)
										{
											defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(10, 6);
											defaultInterpolatedStringHandler.AppendFormatted(value31);
											defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
											defaultInterpolatedStringHandler.AppendFormatted(num218);
											defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
											defaultInterpolatedStringHandler.AppendFormatted(num219);
											defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
											defaultInterpolatedStringHandler.AppendFormatted(num220);
											defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
											defaultInterpolatedStringHandler.AppendFormatted(num225);
											defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bJz());
											defaultInterpolatedStringHandler.AppendFormatted(num224);
											text46 = defaultInterpolatedStringHandler.ToStringAndClear();
										}
										break;
									}
								}
							}
							for (double num227 = 40.0; num227 <= 85.0; num227 += 0.5)
							{
								if (EvalAt(dictionary3[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHt()], num227) <= EvalAt(dictionary3[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHU()], num227) + 1 && EvalAt(dictionary3[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHU()], num227) <= EvalAt(dictionary3[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHu()], num227) + 1)
								{
									continue;
								}
								num214++;
								if (text46.Length != 0)
								{
									break;
								}
								defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(40, 9);
								defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bjA());
								defaultInterpolatedStringHandler.AppendFormatted(num227);
								defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bja());
								defaultInterpolatedStringHandler.AppendFormatted(num218);
								defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
								defaultInterpolatedStringHandler.AppendFormatted(num219);
								defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
								defaultInterpolatedStringHandler.AppendFormatted(num220);
								defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
								defaultInterpolatedStringHandler.AppendFormatted(num225);
								defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bJz());
								defaultInterpolatedStringHandler.AppendFormatted(num224);
								defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bjB());
								defaultInterpolatedStringHandler.AppendFormatted(P(valueOrDefault16.Silent));
								defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bjb());
								defaultInterpolatedStringHandler.AppendFormatted(P(valueOrDefault16.Balanced));
								defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bjC());
								defaultInterpolatedStringHandler.AppendFormatted(P(valueOrDefault16.Cool));
								defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.asa());
								text46 = defaultInterpolatedStringHandler.ToStringAndClear() + string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qg(), dictionary3.Select(delegate(KeyValuePair<string, GpuFanCurveService.FanZones> kv)
								{
									char reference = kv.Key[0];
									ReadOnlySpan<char> readOnlySpan = new ReadOnlySpan<char>(ref reference);
									char reference2 = ':';
									return string.Concat(readOnlySpan, new ReadOnlySpan<char>(ref reference2), string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG(), kv.Value.Points.Select(((double t, double p) pp) => F(pp.t) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cz() + F(pp.p))));
								}));
								break;
							}
							(double, int) tuple128 = GpuFanCurveService.PredictOn(dictionary3[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHU()], an, 0.0);
							double num228 = Math.Max(Math.Max(Math.Clamp(valueOrDefault16.Balanced.TempC, 50.0, 79.0), num224 + 7.0), valueOrDefault16.Curve.T(100.0));
							bool flag15 = ((!(valueOrDefault16.Balanced.TempC > 79.0)) ? (Math.Abs(tuple128.Item1 - num228) > 2.5) : (tuple128.Item1 < num228 - 2.5 || tuple128.Item1 > 83.5));
							if (!valueOrDefault16.Flat && flag15)
							{
								num215++;
								if (text46.Length == 0)
								{
									defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(22, 7);
									defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bjc());
									defaultInterpolatedStringHandler.AppendFormatted(tuple128.Item1);
									defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BVB());
									defaultInterpolatedStringHandler.AppendFormatted(F(num228));
									defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
									defaultInterpolatedStringHandler.AppendFormatted(num218);
									defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
									defaultInterpolatedStringHandler.AppendFormatted(num219);
									defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
									defaultInterpolatedStringHandler.AppendFormatted(num220);
									defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
									defaultInterpolatedStringHandler.AppendFormatted(num225);
									defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bJz());
									defaultInterpolatedStringHandler.AppendFormatted(num224);
									text46 = defaultInterpolatedStringHandler.ToStringAndClear();
								}
							}
							(double, int) tuple129 = GpuFanCurveService.PredictOn(dictionary3[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHt()], an, 0.0);
							(double, int) tuple130 = GpuFanCurveService.PredictOn(dictionary3[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHu()], an, 0.0);
							bool flag16 = valueOrDefault16.Silent.TempC > 82.0;
							if (flag16 && valueOrDefault16.Silent.Pct < valueOrDefault16.Balanced.Pct - 3.0)
							{
								num217++;
							}
							if ((!valueOrDefault16.Flat && !flag16 && valueOrDefault16.Silent.Pct < valueOrDefault16.Balanced.Pct - 3.0 && tuple129.Item2 >= tuple128.Item2) || tuple128.Item2 > tuple130.Item2 + 1)
							{
								num216++;
								if (text46.Length == 0)
								{
									defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(36, 11);
									defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bjD());
									defaultInterpolatedStringHandler.AppendFormatted(tuple129.Item2);
									defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bjd());
									defaultInterpolatedStringHandler.AppendFormatted(tuple128.Item2);
									defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bjE());
									defaultInterpolatedStringHandler.AppendFormatted(tuple130.Item2);
									defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bje());
									defaultInterpolatedStringHandler.AppendFormatted(P(valueOrDefault16.Silent));
									defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bjb());
									defaultInterpolatedStringHandler.AppendFormatted(P(valueOrDefault16.Balanced));
									defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bjC());
									defaultInterpolatedStringHandler.AppendFormatted(P(valueOrDefault16.Cool));
									defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BRD());
									defaultInterpolatedStringHandler.AppendFormatted(num218);
									defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
									defaultInterpolatedStringHandler.AppendFormatted(num219);
									defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
									defaultInterpolatedStringHandler.AppendFormatted(num220);
									defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
									defaultInterpolatedStringHandler.AppendFormatted(num225);
									defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bJz());
									defaultInterpolatedStringHandler.AppendFormatted(num224);
									text46 = defaultInterpolatedStringHandler.ToStringAndClear();
								}
							}
						}
					}
				}
			}
		}
		string arg71 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bjF();
		bool arg72 = num212 > 300 && num213 == 0 && num214 == 0 && num215 == 0 && num216 == 0;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(294, 7);
		defaultInterpolatedStringHandler.AppendFormatted(num212);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bjf());
		defaultInterpolatedStringHandler.AppendFormatted(num212 / 3);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bjG());
		defaultInterpolatedStringHandler.AppendFormatted(num213);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bjg());
		defaultInterpolatedStringHandler.AppendFormatted(num214);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bjH());
		defaultInterpolatedStringHandler.AppendFormatted(num215);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.asa());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bjh());
		defaultInterpolatedStringHandler.AppendFormatted(num216);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bjI());
		defaultInterpolatedStringHandler.AppendFormatted(num217);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
		R(arg71, arg72, defaultInterpolatedStringHandler.ToStringAndClear() + ((text46.Length > 0) ? (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bgz() + text46 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh()) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()));
		AgentSettings agentSettings2 = KS(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bji(), 39.0, 66.9, 83.2, -0.3452, 71.5, trusted: true, 37);
		GpuFanCurveService.ScanAnchors scanAnchors4 = A(agentSettings2);
		GpuFanCurveService.ScanAnchors scanAnchors5 = A(KS(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), 39.0, 66.9, 83.2, -0.3452, 71.5, trusted: true, 37));
		GpuFanCurveService.ScanAnchors scanAnchors6 = A(KS(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bji(), 39.0, 66.9, 83.2, -0.3452, 71.5, trusted: false, 37));
		(double, int) tuple131 = GpuFanCurveService.PredictFor(agentSettings2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHU(), 37);
		string arg73 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bjJ();
		set7 = scanAnchors4.Knee;
		bool arg74 = set7.HasValue && set7.GetValueOrDefault().OwnC == 66.9 && !scanAnchors5.Knee.HasValue && !scanAnchors6.Knee.HasValue && Math.Abs(tuple131.Item1 - 69.2) <= 1.5 && Math.Abs(tuple131.Item2 - 64) <= 6;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(97, 5);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bjj());
		set7 = scanAnchors4.Knee;
		string value32;
		if (set7.HasValue)
		{
			FanKnee.Set valueOrDefault17 = set7.GetValueOrDefault();
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler10 = new DefaultInterpolatedStringHandler(9, 3);
			defaultInterpolatedStringHandler10.AppendFormatted(F(valueOrDefault17.Balanced.Pct));
			defaultInterpolatedStringHandler10.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bjK());
			defaultInterpolatedStringHandler10.AppendFormatted(F(valueOrDefault17.Balanced.TempC));
			defaultInterpolatedStringHandler10.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bjk());
			defaultInterpolatedStringHandler10.AppendFormatted(F(valueOrDefault17.OwnC));
			defaultInterpolatedStringHandler10.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bgW());
			value32 = defaultInterpolatedStringHandler10.ToStringAndClear();
		}
		else
		{
			value32 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bIO();
		}
		defaultInterpolatedStringHandler.AppendFormatted(value32);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bjL());
		defaultInterpolatedStringHandler.AppendFormatted(F(tuple131.Item1));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bGJ());
		defaultInterpolatedStringHandler.AppendFormatted(tuple131.Item2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bjl());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bjM());
		defaultInterpolatedStringHandler.AppendFormatted((!scanAnchors5.Knee.HasValue) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bjN() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bjm());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bjn());
		defaultInterpolatedStringHandler.AppendFormatted((!scanAnchors6.Knee.HasValue) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bjN() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bjm());
		R(arg73, arg74, defaultInterpolatedStringHandler.ToStringAndClear());
		Plant plant15 = Dev115()with
		{
			Bend = 0.6
		};
		(double T, double D) tuple132 = plant15.CardAlone();
		double item92 = tuple132.T;
		double item93 = tuple132.D;
		AgentSettings agentSettings3 = KS(Ps(plant15), 45.0, Math.Round(item92, 1), Math.Round(item93, 1), Math.Round(plant15.Slope, 4), 54.1);
		Run run31 = Closed(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHU(), A(agentSettings3), 30, plant15, modern: true);
		Run run32 = Closed(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHU(), A(KS(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), 45.0, Math.Round(item92, 1), Math.Round(item93, 1), Math.Round(plant15.Slope, 4), 54.1)), 30, plant15, modern: true);
		string arg75 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bjO();
		bool arg76 = A(agentSettings3).Knee.HasValue && run31.TakeoverAt >= 0.0 && run31.TailFan <= item93 - 10.0;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(108, 8);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bGi());
		defaultInterpolatedStringHandler.AppendFormatted(F(item92));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bGJ());
		defaultInterpolatedStringHandler.AppendFormatted(F(item93));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bjo());
		set7 = A(agentSettings3).Knee;
		string value33;
		if (set7.HasValue)
		{
			FanKnee.Set valueOrDefault18 = set7.GetValueOrDefault();
			value33 = F(valueOrDefault18.Balanced.Pct) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bjK() + F(valueOrDefault18.Balanced.TempC) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bgW();
		}
		else
		{
			value33 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ke();
		}
		defaultInterpolatedStringHandler.AppendFormatted(value33);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bhm());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bjP());
		defaultInterpolatedStringHandler.AppendFormatted(F(run31.TakeoverAt));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bjp());
		defaultInterpolatedStringHandler.AppendFormatted(F(run31.TailT));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bGJ());
		defaultInterpolatedStringHandler.AppendFormatted(F(run31.TailFan));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bjQ());
		defaultInterpolatedStringHandler.AppendFormatted(F(run32.TailT));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bGJ());
		defaultInterpolatedStringHandler.AppendFormatted(F(run32.TailFan));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZA());
		R(arg75, arg76, defaultInterpolatedStringHandler.ToStringAndClear());
		GpuFanCurveService.FanZones fanZones9 = GpuFanCurveService.BuildZones(GpuFanCurveService.Spec(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHt()), A(agentSettings3));
		GpuFanCurveService.FanZones fanZones10 = GpuFanCurveService.BuildZones(GpuFanCurveService.Spec(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHU()), A(agentSettings3));
		string arg77 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bjq();
		bool arg78 = fanZones9.Measured && fanZones9.FanStop && fanZones9.StartC >= agentSettings3.FanIdleMaxTempC + 9.0 - 1E-09 && fanZones9.StartC <= Math.Max(agentSettings3.FanCardAloneTempC - 2.0, agentSettings3.FanIdleMaxTempC + 9.0) + 1E-09 && fanZones10.Measured && fanZones10.StartC <= agentSettings3.FanCardAloneTempC - 2.0 + 1E-09 && fanZones10.StartC < agentSettings3.FanIdleMaxTempC + 9.0;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(155, 6);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bjR());
		defaultInterpolatedStringHandler.AppendFormatted(F(agentSettings3.FanIdleMaxTempC));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bjr());
		defaultInterpolatedStringHandler.AppendFormatted(F(agentSettings3.FanCardAloneTempC));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bjS());
		defaultInterpolatedStringHandler.AppendFormatted(F(fanZones9.StartC));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bjs());
		defaultInterpolatedStringHandler.AppendFormatted(F(fanZones9.StopC));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bjT());
		defaultInterpolatedStringHandler.AppendFormatted(F(agentSettings3.FanIdleMaxTempC + 9.0));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.TK());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bjt());
		defaultInterpolatedStringHandler.AppendFormatted(F(fanZones10.StartC));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bjU());
		R(arg77, arg78, defaultInterpolatedStringHandler.ToStringAndClear());
		List<string> list15 = new List<string>();
		List<string> list16 = new List<string>();
		array9 = new(string, Plant)[4]
		{
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bju(), new Plant(30.0, 82.9, 90.0, 74.2, 54.0, 66.7, 2.0, 36.3, 50.0, 1.0, 0.0, 0.6)),
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bjV(), new Plant(57.0, 87.7, 100.0, 74.4, 80.0, 70.0, 2.0, 34.0, 50.0, 1.0, 0.0, 0.6)),
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bjv(), new Plant(30.0, 86.0, 90.0, 72.2, 62.0, 70.0, 2.0, 54.0, 50.0, 1.0, 0.0, 0.6)),
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bjW(), new Plant(44.0, 71.4, 100.0, 63.4, 84.0, 65.6, 2.0, 51.0, 50.0, 1.0, 0.0, 0.6))
		};
		for (int num229 = 0; num229 < array9.Length; num229++)
		{
			(string, Plant) tuple133 = array9[num229];
			string item94 = tuple133.Item1;
			Plant item95 = tuple133.Item2;
			(double T, double D) tuple134 = item95.CardAlone();
			double item96 = tuple134.T;
			double item97 = tuple134.D;
			GpuFanCurveService.ScanAnchors a101 = A(KS(Ps(item95), item95.IdleC, Math.Round(item96, 1), Math.Round(item97, 1), Math.Round(item95.Slope, 4), Math.Round(item96, 1)));
			set7 = a101.Knee;
			if (set7.HasValue)
			{
				FanKnee.Set valueOrDefault19 = set7.GetValueOrDefault();
				int floor = (int)item95.LowPct;
				Run run33 = Closed(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHt(), a101, floor, item95, modern: true);
				Run run34 = Closed(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHU(), a101, floor, item95, modern: true);
				Run run35 = Closed(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHu(), a101, floor, item95, modern: true);
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(48, 9);
				defaultInterpolatedStringHandler.AppendFormatted(item94);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bjX());
				defaultInterpolatedStringHandler.AppendFormatted(F(item96));
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bGJ());
				defaultInterpolatedStringHandler.AppendFormatted(F(item97));
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bjx());
				defaultInterpolatedStringHandler.AppendFormatted(F(run33.TailT));
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bGJ());
				defaultInterpolatedStringHandler.AppendFormatted(F(run33.TailFan));
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bjY());
				defaultInterpolatedStringHandler.AppendFormatted(F(run34.TailT));
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bGJ());
				defaultInterpolatedStringHandler.AppendFormatted(F(run34.TailFan));
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bjy());
				defaultInterpolatedStringHandler.AppendFormatted(F(run35.TailT));
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bGJ());
				defaultInterpolatedStringHandler.AppendFormatted(F(run35.TailFan));
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BUR());
				list16.Add(defaultInterpolatedStringHandler.ToStringAndClear());
				bool flag17 = run33.TailT >= 81.0 && run34.TailT >= 81.0;
				if (valueOrDefault19.Silent.Pct < valueOrDefault19.Balanced.Pct - 3.0 && run33.TailFan >= run34.TailFan && !flag17)
				{
					defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(31, 3);
					defaultInterpolatedStringHandler.AppendFormatted(item94);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bjZ());
					defaultInterpolatedStringHandler.AppendFormatted(F(run33.TailFan));
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bjz());
					defaultInterpolatedStringHandler.AppendFormatted(F(run34.TailFan));
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BUR());
					list15.Add(defaultInterpolatedStringHandler.ToStringAndClear());
				}
				if (run33.TailFan > run34.TailFan + 1.0)
				{
					defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(33, 3);
					defaultInterpolatedStringHandler.AppendFormatted(item94);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bjZ());
					defaultInterpolatedStringHandler.AppendFormatted(F(run33.TailFan));
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bKA());
					defaultInterpolatedStringHandler.AppendFormatted(F(run34.TailFan));
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BUR());
					list15.Add(defaultInterpolatedStringHandler.ToStringAndClear());
				}
				if (run33.TailFan > item97 + 2.0)
				{
					defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(39, 3);
					defaultInterpolatedStringHandler.AppendFormatted(item94);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bjZ());
					defaultInterpolatedStringHandler.AppendFormatted(F(run33.TailFan));
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bKa());
					defaultInterpolatedStringHandler.AppendFormatted(F(item97));
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BUR());
					list15.Add(defaultInterpolatedStringHandler.ToStringAndClear());
				}
				if (item96 >= 58.0 && run35.TailT > item96 + 0.5)
				{
					defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(37, 3);
					defaultInterpolatedStringHandler.AppendFormatted(item94);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bKB());
					defaultInterpolatedStringHandler.AppendFormatted(F(run35.TailT));
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bKb());
					defaultInterpolatedStringHandler.AppendFormatted(F(item96));
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bgW());
					list15.Add(defaultInterpolatedStringHandler.ToStringAndClear());
				}
				if (run33.TailT > 85.0 || run34.TailT > 85.0)
				{
					list15.Add(item94 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bKC());
				}
				(string, Plant)[] array14 = new(string, Plant)[3]
				{
					(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bKc(), item95),
					(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bKD(), item95 with
					{
						Scale = 1.1
					}),
					(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bKd(), item95 with
					{
						AmbientC = 4.0
					})
				};
				for (int num230 = 0; num230 < array14.Length; num230++)
				{
					(string, Plant) tuple135 = array14[num230];
					string item98 = tuple135.Item1;
					Plant item99 = tuple135.Item2;
					Run run36 = Closed(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHU(), a101, floor, item99, modern: true);
					Run run37 = Closed(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHu(), a101, floor, item99, modern: true);
					if (run37.TailT > run36.TailT + 0.3 || run37.TailFan < run36.TailFan - 1.0)
					{
						defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(47, 6);
						defaultInterpolatedStringHandler.AppendFormatted(item94);
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
						defaultInterpolatedStringHandler.AppendFormatted(item98);
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bKB());
						defaultInterpolatedStringHandler.AppendFormatted(F(run37.TailT));
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bGJ());
						defaultInterpolatedStringHandler.AppendFormatted(F(run37.TailFan));
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bKE());
						defaultInterpolatedStringHandler.AppendFormatted(F(run36.TailT));
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bGJ());
						defaultInterpolatedStringHandler.AppendFormatted(F(run36.TailFan));
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BUR());
						list15.Add(defaultInterpolatedStringHandler.ToStringAndClear());
					}
				}
			}
			else
			{
				list15.Add(item94 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bjw());
			}
		}
		R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bKe(), list15.Count == 0 && list16.Count == 4, ((list15.Count > 0) ? (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ahd() + string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.asa(), list15) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BKs()) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()) + string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BKs(), list16));
		array10 = new(int, int)[6]
		{
			(37, 100),
			(45, 100),
			(60, 90),
			(61, 90),
			(30, 90),
			(72, 100)
		}.Select(((int, int) tuple70) => FanScanRules.MidProbe(tuple70.Item1, tuple70.Item2)).ToArray();
		arg59 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bKF();
		if (array10[0].GetValueOrDefault() == 69 && array10[1].GetValueOrDefault() == 73 && array10[2].GetValueOrDefault() == 75)
		{
			num195 = array10[3];
			if (!num195.HasValue && array10[4].GetValueOrDefault() == 60)
			{
				num195 = array10[5];
				num196 = ((!num195.HasValue) ? 1 : 0);
				goto IL_b289;
			}
		}
		num196 = 0;
		goto IL_b289;
		IL_c620:
		string arg79;
		int num231;
		R(arg79, (byte)num231 != 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bJM());
		AgentSettings s5;
		R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bJm(), GpuFanCurveService.RecFor(s5) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHt() && GpuFanCurveService.RecFor(S(71.0, 100.0, trusted: true, -0.1, 74.3)) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHU() && GpuFanCurveService.RecFor(S(0.0, 0.0, trusted: true, -0.327, 60.0)) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHt() && GpuFanCurveService.RecFor(S(58.0, 60.0, trusted: true, -0.327, 67.0)) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHt() && GpuFanCurveService.RecFor(S(0.0, 0.0, trusted: true, -0.327, 69.96), 69.96) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHt() && GpuFanCurveService.RecFor(S(81.0, 60.0, trusted: true, -0.327, 84.0)) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHu() && GpuFanCurveService.RecFor(S(81.0, 60.0, trusted: true, -0.327, 74.0)) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHU() && GpuFanCurveService.RecFor(S(71.0, 100.0, trusted: true, -0.055, 74.3)) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHU() && GpuFanCurveService.RecFor(S(58.0, 60.0, trusted: true, -0.055, 62.0)) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHt() && GpuFanCurveService.RecFor(Dev115Settings()) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHt(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bJN());
		knee = FanKnee.Profiles(new List<(double, double)>
		{
			(37.0, 82.9),
			(100.0, 61.1)
		}, 37.0, 83.2);
		curve2 = new FanKnee.Curve(34.4, 423.3);
		curve = FanKnee.Fit(new List<(double, double)>
		{
			(37.0, curve2.T(37.0)),
			(68.0, curve2.T(68.0)),
			(100.0, curve2.T(100.0))
		});
		num210 = 72.17301587301588;
		set = FanKnee.Profiles(new List<(double, double)>
		{
			(67.0, 74.3),
			(100.0, 71.0)
		}, 0.0, 100.0);
		set3 = FanKnee.Profiles(new List<(double, double)>
		{
			(40.0, 70.0),
			(100.0, 73.0)
		}, 0.0, 60.0);
		set4 = FanKnee.Profiles(new List<(double, double)>
		{
			(37.0, 82.9),
			(100.0, 61.1)
		}, 50.0, 83.2);
		set5 = FanKnee.Profiles(new List<(double, double)>
		{
			(57.0, 86.0),
			(100.0, 76.0)
		}, 0.0, 90.0);
		set6 = FanKnee.Profiles(new List<(double, double)>
		{
			(60.0, 80.0),
			(100.0, 77.0)
		}, 0.0, 90.0);
		set2 = FanKnee.Profiles(new List<(double, double)>
		{
			(30.0, 70.0),
			(100.0, 68.0)
		}, 0.0, 60.0);
		arg68 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bJn();
		if (knee.HasValue)
		{
			FanKnee.Set valueOrDefault20 = knee.GetValueOrDefault();
			if (Near(valueOrDefault20.Silent, 55.8, 72.3) && Near(valueOrDefault20.Balanced, 64.3, 69.2) && valueOrDefault20.Cool.Pct >= 99.5 && !valueOrDefault20.Flat && curve.HasValue && Math.Abs(curve.GetValueOrDefault().T(68.0) - curve2.T(68.0)) < 0.05 && Math.Abs(num210 - curve2.T(68.0)) > 2.0 && set.HasValue)
			{
				FanKnee.Set valueOrDefault21 = set.GetValueOrDefault();
				if (valueOrDefault21.Silent.Pct == 67.0 && valueOrDefault21.Balanced.Pct == 67.0 && valueOrDefault21.Cool.Pct == 100.0 && !set3.HasValue && set4.HasValue)
				{
					FanKnee.Set valueOrDefault22 = set4.GetValueOrDefault();
					if (valueOrDefault22.Silent.Pct >= 50.0 && valueOrDefault22.Balanced.Pct >= 50.0 && set5.HasValue)
					{
						FanKnee.Set valueOrDefault23 = set5.GetValueOrDefault();
						if (valueOrDefault23.Silent.Pct <= 72.05 && valueOrDefault23.Balanced.Pct <= 85.05 && valueOrDefault23.Silent.Pct <= valueOrDefault23.Balanced.Pct && valueOrDefault23.Balanced.Pct <= valueOrDefault23.Cool.Pct && set6.HasValue)
						{
							FanKnee.Set valueOrDefault24 = set6.GetValueOrDefault();
							if (valueOrDefault24.Silent.Pct == 60.0 && valueOrDefault24.Balanced.Pct == 60.0 && valueOrDefault24.Cool.Pct == 90.0 && set2.HasValue)
							{
								FanKnee.Set valueOrDefault25 = set2.GetValueOrDefault();
								if (valueOrDefault25.Flat && valueOrDefault25.Silent.Pct == 30.0 && valueOrDefault25.Balanced.Pct == 30.0)
								{
									num211 = ((valueOrDefault25.Cool.Pct == 60.0) ? 1 : 0);
									goto IL_7bd8;
								}
							}
						}
					}
				}
			}
		}
		num211 = 0;
		goto IL_7bd8;
		IL_7837:
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(296, 8);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.biS());
		defaultInterpolatedStringHandler.AppendFormatted(F(num203));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bis());
		defaultInterpolatedStringHandler.AppendFormatted(flag10);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.biT());
		defaultInterpolatedStringHandler.AppendFormatted(flag11);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oW());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bit());
		defaultInterpolatedStringHandler.AppendFormatted(flag12);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.biU());
		(cardAlone2, _) = tuple119;
		defaultInterpolatedStringHandler.AppendFormatted((!cardAlone2.HasValue) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bIO() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bio());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.biu());
		(cardAlone2, _) = tuple120;
		defaultInterpolatedStringHandler.AppendFormatted((!cardAlone2.HasValue) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ke() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bip());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.asa());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.biV());
		defaultInterpolatedStringHandler.AppendFormatted(flag13);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.biv());
		defaultInterpolatedStringHandler.AppendFormatted(F(num204.GetValueOrDefault(-1.0)));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.biW());
		R(arg67, (byte)num209 != 0, defaultInterpolatedStringHandler.ToStringAndClear());
		string text47 = GpuFanCurveService.EncodePinMap(30, 45.5, 90, 105.0);
		int num232;
		if (GpuFanCurveService.TryDecodePinMap(text47, out (int, double, int, double) m2))
		{
			(int, double, int, double) tuple138 = m2;
			num232 = ((tuple138.Item1 == 30 && tuple138.Item2 == 45.5 && tuple138.Item3 == 90 && tuple138.Item4 == 105.0) ? 1 : 0);
		}
		else
		{
			num232 = 0;
		}
		bool flag18 = (byte)num232 != 0;
		double? num233 = GpuFanCurveService.LivePin(85.0, amd: true, text47);
		double? num234 = GpuFanCurveService.LivePin(85.0, amd: false, text47);
		double? num235 = GpuFanCurveService.LivePin(85.0, amd: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		double? num236 = GpuFanCurveService.LivePin(85.0, amd: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		double? num237 = GpuFanCurveService.LivePin(85.0, amd: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.biw());
		string arg80 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.biX();
		int num238 = ((flag18 && text47 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bix() && num233.HasValue && Math.Abs(num233.GetValueOrDefault() - 69.83) < 0.01 && num234.HasValue && Math.Abs(num234.GetValueOrDefault() - 69.83) < 0.01 && !num235.HasValue && num236.GetValueOrDefault() == 85.0 && !num237.HasValue && !GpuFanCurveService.LivePin(null, amd: false, text47).HasValue) ? 1 : 0);
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(131, 7);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.biY());
		defaultInterpolatedStringHandler.AppendFormatted(text47);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.biy());
		defaultInterpolatedStringHandler.AppendFormatted(flag18);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.biZ());
		defaultInterpolatedStringHandler.AppendFormatted(F(num233.GetValueOrDefault(-1.0)));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.biz());
		defaultInterpolatedStringHandler.AppendFormatted(F(num234.GetValueOrDefault(-1.0)));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bJA());
		defaultInterpolatedStringHandler.AppendFormatted((!num235.HasValue) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ke() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oj());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oW());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bJa());
		defaultInterpolatedStringHandler.AppendFormatted(F(num236.GetValueOrDefault(-1.0)));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bJB());
		defaultInterpolatedStringHandler.AppendFormatted((!num237.HasValue) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ke() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oj());
		R(arg80, (byte)num238 != 0, defaultInterpolatedStringHandler.ToStringAndClear());
		GpuFanCurveService.ScanAnchors scanAnchors7 = GpuFanCurveService.AnchorsFrom(S(0.0, 0.0));
		GpuFanCurveService.ScanAnchors scanAnchors8 = GpuFanCurveService.AnchorsFrom(S(67.3, 75.8));
		GpuFanCurveService.ScanAnchors scanAnchors9 = GpuFanCurveService.AnchorsFrom(S(67.3, 75.8, trusted: false));
		GpuFanCurveService.ScanAnchors scanAnchors10 = GpuFanCurveService.AnchorsFrom(S(38.0, 70.0));
		GpuFanCurveService.ScanAnchors scanAnchors11 = GpuFanCurveService.AnchorsFrom(S(81.0, 60.0, trusted: true, -0.327, 84.0));
		GpuFanCurveService.ScanAnchors scanAnchors12 = GpuFanCurveService.AnchorsFrom(S(79.5, 60.0, trusted: true, -0.327, 84.0));
		GpuFanCurveService.ScanAnchors scanAnchors13 = GpuFanCurveService.AnchorsFrom(S(71.0, 100.0, trusted: true, -0.055, 74.3));
		GpuFanCurveService.ScanAnchors scanAnchors14 = GpuFanCurveService.AnchorsFrom(S(71.0, 100.0, trusted: true, -0.1, 74.3));
		GpuFanCurveService.ScanAnchors scanAnchors15 = GpuFanCurveService.AnchorsFrom(S(67.3, 75.8, trusted: true, -0.0786));
		GpuFanCurveService.ScanAnchors scanAnchors16 = GpuFanCurveService.AnchorsFrom(S(71.0, 80.0, trusted: true, -0.055, 74.3));
		GpuFanCurveService.ScanAnchors scanAnchors17 = GpuFanCurveService.AnchorsFrom(S(53.2, 81.0, trusted: true, -0.327, 54.1));
		GpuFanCurveService.ScanAnchors scanAnchors18 = GpuFanCurveService.AnchorsFrom(S(58.0, 60.0, trusted: true, -0.327, 62.0));
		string arg81 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bJb();
		bool arg82 = scanAnchors7.DefPct == 0.0 && scanAnchors7.LoadC == 71.5 && scanAnchors8.DefPct == 75.8 && scanAnchors8.LoadC == 67.3 && scanAnchors9.DefPct == 0.0 && scanAnchors10.DefPct == 0.0 && scanAnchors10.LoadC == 71.5 && scanAnchors11.DefPct == 0.0 && scanAnchors11.LoadC == 84.0 && scanAnchors12.DefPct == 60.0 && scanAnchors13.DefPct == 0.0 && scanAnchors13.LoadC == 74.3 && scanAnchors14.DefPct == 100.0 && scanAnchors15.DefPct == 75.8 && scanAnchors16.DefPct == 80.0 && scanAnchors17.DefPct == 0.0 && scanAnchors17.LoadC == 54.1 && scanAnchors18.DefPct == 60.0;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(348, 18);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bJC());
		defaultInterpolatedStringHandler.AppendFormatted(F(scanAnchors7.LoadC));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bJc());
		defaultInterpolatedStringHandler.AppendFormatted(F(scanAnchors7.DefPct));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bJD());
		defaultInterpolatedStringHandler.AppendFormatted(F(scanAnchors8.LoadC));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
		defaultInterpolatedStringHandler.AppendFormatted(F(scanAnchors8.DefPct));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.asa());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bJd());
		defaultInterpolatedStringHandler.AppendFormatted(F(scanAnchors9.DefPct));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bJE());
		defaultInterpolatedStringHandler.AppendFormatted(F(scanAnchors10.LoadC));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.asa());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bJe());
		defaultInterpolatedStringHandler.AppendFormatted(F(scanAnchors11.LoadC));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
		defaultInterpolatedStringHandler.AppendFormatted(F(scanAnchors11.DefPct));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bJF());
		defaultInterpolatedStringHandler.AppendFormatted(F(scanAnchors12.DefPct));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bJf());
		defaultInterpolatedStringHandler.AppendFormatted(F(scanAnchors13.LoadC));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
		defaultInterpolatedStringHandler.AppendFormatted(F(scanAnchors13.DefPct));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oW());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bJG());
		defaultInterpolatedStringHandler.AppendFormatted(F(scanAnchors14.DefPct));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bJg());
		defaultInterpolatedStringHandler.AppendFormatted(F(scanAnchors16.DefPct));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bJH());
		defaultInterpolatedStringHandler.AppendFormatted(F(scanAnchors15.LoadC));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
		defaultInterpolatedStringHandler.AppendFormatted(F(scanAnchors15.DefPct));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bJh());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bJI());
		defaultInterpolatedStringHandler.AppendFormatted(F(scanAnchors17.LoadC));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
		defaultInterpolatedStringHandler.AppendFormatted(F(scanAnchors17.DefPct));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bJi());
		defaultInterpolatedStringHandler.AppendFormatted(F(scanAnchors18.DefPct));
		R(arg81, arg82, defaultInterpolatedStringHandler.ToStringAndClear());
		int num239 = 0;
		int num240 = 0;
		int num241 = 0;
		int num242 = 0;
		int num243 = 0;
		string text48 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		string text49 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		array = new double[2] { 35.0, 45.0 };
		foreach (double num244 in array)
		{
			for (double num245 = 58.0; num245 <= 74.0; num245 += 1.0)
			{
				double[] array8 = new double[3] { -0.1, -0.2, -0.33 };
				foreach (double num246 in array8)
				{
					double def2;
					for (def2 = 30.0; def2 <= 90.0; def2 += 10.0)
					{
						if (num245 < num244 + 6.0)
						{
							continue;
						}
						GpuFanCurveService.ScanAnchors am2 = new GpuFanCurveService.ScanAnchors(num244, num244 + 2.0, num245, num246, def2);
						num239++;
						string text50 = FanScanRules.Recommend(slopeTrusted: true, num245);
						(double T, int P) tuple139 = Pred(text50);
						double item100 = tuple139.T;
						int item101 = tuple139.P;
						double num247 = Math.Max(Math.Max(num245, 50.0), num244 + 2.0 + 7.0) + ((text50 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHt()) ? 7.0 : 1.5) + ((text50 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHU()) ? (Math.Max(0.0, def2 - 85.0) * Math.Abs(num246)) : 0.0);
						if (item100 > num247)
						{
							num240++;
							if (text48.Length == 0)
							{
								defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(21, 5);
								defaultInterpolatedStringHandler.AppendFormatted(text50);
								defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ahN());
								defaultInterpolatedStringHandler.AppendFormatted(num245);
								defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bgu());
								defaultInterpolatedStringHandler.AppendFormatted(def2);
								defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bgV());
								defaultInterpolatedStringHandler.AppendFormatted(num246);
								defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vx());
								defaultInterpolatedStringHandler.AppendFormatted(item100);
								text48 = defaultInterpolatedStringHandler.ToStringAndClear();
							}
						}
						if ((double)item101 > Math.Max(def2, 30.0) + 4.0)
						{
							num241++;
							if (text49.Length == 0)
							{
								defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(24, 6);
								defaultInterpolatedStringHandler.AppendFormatted(text50);
								defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ahN());
								defaultInterpolatedStringHandler.AppendFormatted(num245);
								defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bgu());
								defaultInterpolatedStringHandler.AppendFormatted(def2);
								defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bgV());
								defaultInterpolatedStringHandler.AppendFormatted(num246);
								defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vx());
								defaultInterpolatedStringHandler.AppendFormatted(item100);
								defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bGJ());
								defaultInterpolatedStringHandler.AppendFormatted(item101);
								defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BUR());
								text49 = defaultInterpolatedStringHandler.ToStringAndClear();
							}
						}
						if ((double)Pred(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHu()).P > Math.Max(def2, 30.0) + 4.0)
						{
							num242++;
						}
						if (num245 < 65.0 && def2 >= 70.0 && Pred(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHU()).P >= Pred(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHt()).P + 15)
						{
							num243++;
						}
						(double T, int P) Pred(string prof)
						{
							return GpuFanCurveService.PredictOn(GpuFanCurveService.BuildZones(GpuFanCurveService.Spec(prof), am2), am2, def2);
						}
					}
				}
			}
		}
		s5 = S(67.3, 75.8);
		string arg83 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bJJ();
		bool arg84 = num240 == 0 && num241 == 0 && num242 > 0 && num243 > 0 && FanScanRules.Recommend(slopeTrusted: true, 83.0) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHu() && FanScanRules.Recommend(slopeTrusted: true, 69.9) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHt() && FanScanRules.Recommend(slopeTrusted: true, 70.0) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHU() && FanScanRules.Recommend(slopeTrusted: true, 82.9) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHU();
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(225, 7);
		defaultInterpolatedStringHandler.AppendFormatted(num239);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bJj());
		defaultInterpolatedStringHandler.AppendFormatted(num240);
		defaultInterpolatedStringHandler.AppendFormatted((text48.Length > 0) ? (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bgz() + text48 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh()) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bJK());
		defaultInterpolatedStringHandler.AppendFormatted(num241);
		defaultInterpolatedStringHandler.AppendFormatted((text49.Length > 0) ? (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bgz() + text49 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh()) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.asa());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bJk());
		defaultInterpolatedStringHandler.AppendFormatted(num242);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bJL());
		defaultInterpolatedStringHandler.AppendFormatted(num243);
		R(arg83, arg84, defaultInterpolatedStringHandler.ToStringAndClear());
		arg79 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bJl();
		if (FanScanRules.IsHotJunction(106.0) && FanScanRules.IsHotJunction(100.0) && !FanScanRules.IsHotJunction(99.9) && !FanScanRules.IsHotJunction(null))
		{
			AgentSettings s6 = S(0.0, 0.0, trusted: false, -0.03, 66.4);
			bool hotJunction = FanScanRules.IsHotJunction(104.6);
			if (GpuFanCurveService.RecFor(s6, null, hotJunction) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHu() && GpuFanCurveService.RecFor(S(0.0, 0.0, trusted: false, -0.03, 76.6), 84.0) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHu() && GpuFanCurveService.RecFor(S(0.0, 0.0, trusted: false, -0.03, 76.6), 79.0) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHU() && FanScanRules.Recommend(slopeTrusted: false, 71.0) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHU() && FanScanRules.Recommend(slopeTrusted: false, 60.0) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHU() && FanScanRules.Recommend(slopeTrusted: false, 71.0, hotJunction: true) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHu() && FanScanRules.Recommend(slopeTrusted: false, 83.0) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHu() && GpuFanCurveService.RecFor(S(0.0, 0.0, trusted: false, -0.03, 74.3)) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHU())
			{
				num231 = ((GpuFanCurveService.RecFor(S(0.0, 0.0, trusted: false, -0.03, 77.55), null, hotJunction: true) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHu()) ? 1 : 0);
				goto IL_c620;
			}
		}
		num231 = 0;
		goto IL_c620;
		static GpuFanCurveService.ScanAnchors A(AgentSettings s4)
		{
			return GpuFanCurveService.AnchorsFrom(s4);
		}
		(FanScanRules.CardAlone? Value, string Why) Eval(double t2, bool settled)
		{
			return FanScanRules.CardAloneEval(Flat2(30000, t2, 83.2), released: true, settled, amd: false, 37, 37.0, 100, 100.0, 82.9, sl, 61.1, Line(70.0), 39.0);
		}
		static (double, double) Exp(double num116)
		{
			return (67.0 - 6.0 * Math.Exp((0.0 - num116) / 40.0), 75.0 - 12.0 * Math.Exp((0.0 - num116) / 40.0));
		}
		static string Field(string text24, string text25)
		{
			int num249 = text24.IndexOf(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kc() + text25 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cz(), StringComparison.Ordinal);
			if (num249 < 0)
			{
				return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oj();
			}
			num249 += text25.Length + 2;
			int num250 = text24.IndexOf('|', num249);
			int num251;
			if (num250 >= 0)
			{
				num251 = num249;
				return text24.Substring(num251, num250 - num251);
			}
			num251 = num249;
			return text24.Substring(num251, text24.Length - num251);
		}
		static List<(long, double, double?)> Flat(int ms, double item51, double f)
		{
			return (from num116 in Enumerable.Range(0, ms / 500 + 1)
				select ((long, double t, double?))((long)num116 * 500L, t: item51, f)).ToList();
		}
		static List<(long, double, double?)> Flat2(int ms, double item51, double f)
		{
			return (from num116 in Enumerable.Range(0, ms / 500 + 1)
				select ((long, double t, double?))((long)num116 * 500L, t: item51, f)).ToList();
		}
		double G(double num116)
		{
			return num116 - (a88.LoadC + a88.SlopeCPerPct * (double)(GpuFanCurveService.EvalCurve(z2.Points, num116) - 69));
		}
		GpuFanCurveService.FanTick Go(double? rpm, double? live, int learnedMinDuty = 40, GpuFanCurveService.FanZones? zz = null)
		{
			GpuFanCurveService.FanZones valueOrDefault26 = zz.GetValueOrDefault(z);
			GpuFanCurveService.FanLoopState fanLoopState3 = new GpuFanCurveService.FanLoopState(GpuFanCurveService.Spec(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHU()), valueOrDefault26, learnedMinDuty);
			fanLoopState3.Tick(0.0, valueOrDefault26.StartC - 10.0, rpm, live);
			for (int num253 = 1; num253 < 30; num253++)
			{
				GpuFanCurveService.FanTick result3 = fanLoopState3.Tick((double)num253 * 2.0, Math.Round(valueOrDefault26.StartC + 2.0), rpm, live);
				if (result3.Action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZU())
				{
					return result3;
				}
			}
			return default(GpuFanCurveService.FanTick);
		}
		static AgentSettings KS(string probes, double idle, double caT, double caP, double slope, double fanLoadTempC, bool trusted = true, int fanScanMinSpinPct = 0)
		{
			return new AgentSettings
			{
				FanIdleTempC = idle,
				FanIdleMaxTempC = idle,
				FanLoadTempC = fanLoadTempC,
				FanDefaultPctAtLoad = ((caP > 0.0) ? caP : 60.0),
				FanCoolSlopeCPerPct = slope,
				FanSlopeTrusted = trusted,
				FanCardAloneTempC = caT,
				FanCardAlonePct = caP,
				FanCardAloneSettled = true,
				FanProbePoints = probes,
				FanScanMinSpinPct = fanScanMinSpinPct,
				FanScanDone = true
			};
		}
		double Line(double f)
		{
			return 82.9 + sl * (f - 37.0);
		}
		static bool Near(FanKnee.Point point, double pct, double num116)
		{
			if (Math.Abs(point.Pct - pct) <= 1.5)
			{
				return Math.Abs(point.TempC - num116) <= 0.6;
			}
			return false;
		}
		static string P(FanKnee.Point point)
		{
			return F(point.Pct) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bjK() + F(point.TempC) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bgW();
		}
		static string Ps(Plant plant8)
		{
			return FanKnee.EncodeProbes(new(double, double)[2]
			{
				(plant8.LowPct, plant8.LowT),
				(plant8.HighPct, plant8.HighT)
			});
		}
		static List<(long, double, double?)> Ramp(int ms, double item51, double f0, double f1)
		{
			return (from num116 in Enumerable.Range(0, ms / 500 + 1)
				select ((long, double t, double?))((long)num116 * 500L, t: item51, f0 + (f1 - f0) * (double)num116 * 500.0 / (double)ms)).ToList();
		}
		static List<(long, double, double?)> Rpm(Func<int, double> f)
		{
			return (from num116 in Enumerable.Range(0, 61)
				select ((long, double, double?))((long)num116 * 500L, 67.0, f(num116))).ToList();
		}
		static double Sc2(double num116)
		{
			if (!(num116 < 900.0))
			{
				return 0.0;
			}
			return 1.0;
		}
		static List<(long, double, double?)> Tail(double prev, double last)
		{
			return (from num116 in Enumerable.Range(0, 81)
				select ((long, double, double?))((long)num116 * 500L, 67.0, (num116 < 60) ? prev : last)).ToList();
		}
		static List<(long, double, double?)> Tr(Func<double, (double T, double F)> f, int ms)
		{
			List<(long, double, double?)> list17 = new List<(long, double, double?)>();
			for (int num248 = 0; num248 <= ms; num248 += 500)
			{
				var (a102, value34) = f((double)num248 / 1000.0);
				list17.Add((num248, Math.Round(a102), value34));
			}
			return list17;
		}
	}

	private static int EvalAt(GpuFanCurveService.FanZones z, double t)
	{
		return GpuFanCurveService.EvalCurve(z.Points, t);
	}

	private static AgentSettings Dev115Settings()
	{
		Plant plant = Dev115();
		GpuFanCurveService.ScanAnchors scanAnchors = Measured(plant);
		return new AgentSettings
		{
			FanIdleTempC = 45.0,
			FanIdleMaxTempC = 45.0,
			FanLoadTempC = 54.1,
			FanDefaultPctAtLoad = 77.0,
			FanCoolSlopeCPerPct = Math.Round(plant.Slope, 4),
			FanSlopeTrusted = true,
			FanCardAloneTempC = scanAnchors.LoadC,
			FanCardAlonePct = scanAnchors.DefPct,
			FanCardAloneSettled = true
		};
	}
}
