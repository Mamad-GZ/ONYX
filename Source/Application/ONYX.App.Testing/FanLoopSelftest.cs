using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using ONYX.App.Services;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Testing;

internal static class FanLoopSelftest
{
	private readonly record struct Step(double T, double Reading, string Action, int Pct, string Note, double Ema, int Cmd, int PrevCmd)
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FyU());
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
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.faG());
			builder.Append(T.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fag());
			builder.Append(Reading.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.faH());
			builder.Append((object?)Action);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fah());
			builder.Append(Pct.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eTD());
			builder.Append((object?)Note);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.faI());
			builder.Append(Ema.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fai());
			builder.Append(Cmd.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.faJ());
			builder.Append(PrevCmd.ToString());
			return true;
		}
	}

	private sealed class Trace
	{
		public readonly List<Step> Steps = new List<Step>();

		public int Changes;

		public int Transitions;

		public readonly List<double> StallKickTimes = new List<double>();

		public double LearnedAt = -1.0;

		public GpuFanCurveService.FanZones Zones;
	}

	private readonly record struct ClimbShape(int FirstSafetyIdx, double FirstSafetyReading, int LastBefore, double LastReadingBefore, int CurveAtLastReading, int Increases, int Decreases)
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.faj());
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
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.faK());
			builder.Append(FirstSafetyIdx.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fak());
			builder.Append(FirstSafetyReading.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.faL());
			builder.Append(LastBefore.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fal());
			builder.Append(LastReadingBefore.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.faM());
			builder.Append(CurveAtLastReading.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fam());
			builder.Append(Increases.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.faN());
			builder.Append(Decreases.ToString());
			return true;
		}
	}

	private readonly record struct Heat(int WarmSafety, int SteadySafety, int TailMin, int TailMax, int TailChanges, double TailMean)
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fan());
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
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.faO());
			builder.Append(WarmSafety.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fao());
			builder.Append(SteadySafety.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.faP());
			builder.Append(TailMin.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fap());
			builder.Append(TailMax.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.faQ());
			builder.Append(TailChanges.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.faq());
			builder.Append(TailMean.ToString());
			return true;
		}
	}

	private static int _fail;

	private static bool _trace;

	private static readonly GpuFanCurveService.FanLoopRules Live = default(GpuFanCurveService.FanLoopRules);

	private static readonly GpuFanCurveService.FanLoopRules Old = GpuFanCurveService.FanLoopRules.Before;

	private static readonly GpuFanCurveService.FanLoopRules PreReview = GpuFanCurveService.FanLoopRules.PreReview;

	private static readonly GpuFanCurveService.ScanAnchors Tonight = new GpuFanCurveService.ScanAnchors(40.2, 42.0, 70.5, -0.1645);

	private const double D = 5.0;

	private const double SpikeShift = 2.0;

	private static readonly GpuFanCurveService.ScanAnchors SimDefault = new GpuFanCurveService.ScanAnchors(40.0, 44.0, 71.0, -0.18);

	private const double FieldTickSec = 2.0;

	private const double ClimbStartSec = 360.0;

	private const double SteadyFromSec = 300.0;

	private static void R(string name, bool ok, string detail)
	{
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(3, 3);
		defaultInterpolatedStringHandler.AppendFormatted<string>(ok ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vy() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.VY(), -4);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qk());
		defaultInterpolatedStringHandler.AppendFormatted<string>(name, -56);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
		defaultInterpolatedStringHandler.AppendFormatted(detail);
		Console.WriteLine(defaultInterpolatedStringHandler.ToStringAndClear());
		if (!ok)
		{
			_fail++;
		}
	}

	private static string F(double v)
	{
		return v.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.vb(), CultureInfo.InvariantCulture);
	}

	private static Trace Drive(string profile, GpuFanCurveService.ScanAnchors a, int learned, GpuFanCurveService.FanLoopRules rules, IReadOnlyList<double> readings, double tickSec, Func<double, int, double?>? rpm = null)
	{
		GpuFanCurveService.FanProfileSpec spec = GpuFanCurveService.Spec(profile);
		GpuFanCurveService.FanZones zones = GpuFanCurveService.BuildZones(spec, a);
		GpuFanCurveService.FanLoopState fanLoopState = new GpuFanCurveService.FanLoopState(spec, zones, learned, rules);
		Trace trace = new Trace
		{
			Zones = zones
		};
		int num = -1;
		bool flag = !zones.FanStop;
		for (int i = 0; i < readings.Count; i++)
		{
			double num2 = (double)i * tickSec;
			GpuFanCurveService.FanTick fanTick = fanLoopState.Tick(rpm: (rpm == null) ? ((num >= 0) ? new double?(1200.0) : null) : rpm(num2, num), now: num2, tempC: readings[i]);
			int prevCmd = num;
			if (fanTick.Action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZU())
			{
				if (fanTick.Pct != num)
				{
					trace.Changes++;
				}
				num = fanTick.Pct;
			}
			else if (fanTick.Action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uh())
			{
				num = -1;
			}
			bool flag2 = fanTick.Zone > 0 && fanTick.Action != _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uh();
			if (flag2 != flag)
			{
				trace.Transitions++;
				flag = flag2;
			}
			if (fanTick.Note == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bgS())
			{
				trace.StallKickTimes.Add(num2);
			}
			if (trace.LearnedAt < 0.0 && fanLoopState.StalledRepeatedly)
			{
				trace.LearnedAt = num2;
			}
			trace.Steps.Add(new Step(num2, readings[i], fanTick.Action, fanTick.Pct, fanTick.Note, fanTick.Ema, num, prevCmd));
		}
		return trace;
	}

	private static Trace Closed(string profile, GpuFanCurveService.ScanAnchors a, int learned, GpuFanCurveService.FanLoopRules rules, double tAt80, double slope, double durSec, double[] jitter, double t0 = 55.0)
	{
		GpuFanCurveService.FanProfileSpec spec = GpuFanCurveService.Spec(profile);
		GpuFanCurveService.FanZones zones = GpuFanCurveService.BuildZones(spec, a);
		GpuFanCurveService.FanLoopState fanLoopState = new GpuFanCurveService.FanLoopState(spec, zones, learned, rules);
		Trace trace = new Trace
		{
			Zones = zones
		};
		Queue<double> queue = new Queue<double>();
		for (int i = 0; i < 24; i++)
		{
			queue.Enqueue(DriverAuto(t0));
		}
		double num9 = t0;
		int num10 = -1;
		int num11 = (int)Math.Round(8.0);
		int num12 = 0;
		for (int j = 0; (double)j * 0.25 < durSec; j++)
		{
			double num13 = (double)j * 0.25;
			if (j % num11 == 0)
			{
				double num14 = Math.Round(num9 + jitter[num12 % jitter.Length]);
				GpuFanCurveService.FanTick fanTick = fanLoopState.Tick(num13, num14, (num10 >= 0) ? new double?(1200.0) : null);
				int prevCmd = num10;
				if (fanTick.Action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZU())
				{
					if (fanTick.Pct != num10)
					{
						trace.Changes++;
					}
					num10 = fanTick.Pct;
				}
				else if (fanTick.Action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uh())
				{
					num10 = -1;
				}
				trace.Steps.Add(new Step(num13, num14, fanTick.Action, fanTick.Pct, fanTick.Note, fanTick.Ema, num10, prevCmd));
				num12++;
			}
			queue.Enqueue((num10 >= 0) ? ((double)num10) : DriverAuto(num9));
			double num15 = queue.Dequeue();
			num9 += (tAt80 + slope * (num15 - 80.0) - num9) * 0.25 / 40.0;
		}
		return trace;
		static double DriverAuto(double num8)
		{
			return Math.Clamp(30.0 + (num8 - 50.0) * 50.0 / 21.0, 30.0, 100.0);
		}
	}

	private static void Dump(string label, Trace tr)
	{
		if (!_trace)
		{
			return;
		}
		Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bKi() + label);
		foreach (Step step in tr.Steps)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(24, 7);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bKJ());
			defaultInterpolatedStringHandler.AppendFormatted(step.T, 7, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uo());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bKj());
			defaultInterpolatedStringHandler.AppendFormatted(step.Reading, 5, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ui());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bKK());
			defaultInterpolatedStringHandler.AppendFormatted(step.Ema, 6, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.akE());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
			defaultInterpolatedStringHandler.AppendFormatted<string>(step.Action, -5);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
			defaultInterpolatedStringHandler.AppendFormatted(step.Pct, 3);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bKk());
			defaultInterpolatedStringHandler.AppendFormatted(step.Cmd, 3);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
			defaultInterpolatedStringHandler.AppendFormatted(step.Note);
			Console.WriteLine(defaultInterpolatedStringHandler.ToStringAndClear());
		}
	}

	private static List<double> Climb(double baseC, double cPerSec, double tickSec)
	{
		List<double> list = new List<double>();
		int num = 0;
		while (true)
		{
			double num2 = (double)num * tickSec;
			double num3 = ((!(num2 < 60.0)) ? ((num2 < 360.0) ? baseC : (baseC + cPerSec * (num2 - 360.0))) : (50.0 + (baseC - 50.0) * num2 / 60.0));
			if (num3 > 89.0)
			{
				break;
			}
			list.Add(Math.Round(num3));
			num++;
		}
		return list;
	}

	private static List<double> SimScenario(string name)
	{
		List<double> list = new List<double>();
		if (name != null)
		{
			switch (name.Length)
			{
			case 5:
				switch (name[1])
				{
				case 'o':
					if (name == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bKL())
					{
						int[] array = new int[12]
						{
							0, 1, -1, 0, 1, 0, -1, 1, 0, -1,
							0, 1
						};
						for (int num4 = 0; num4 < 80; num4++)
						{
							list.Add(65 + array[num4 % array.Length]);
						}
					}
					break;
				case 'p':
					if (name == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bKl())
					{
						for (int num = 0; num < 10; num++)
						{
							list.Add(65.0);
						}
						for (int num2 = 0; num2 < 6; num2++)
						{
							list.Add(88.0);
						}
						for (int num3 = 0; num3 < 20; num3++)
						{
							list.Add(70.0);
						}
					}
					break;
				case 't':
					if (name == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZx())
					{
						for (int n = 0; n < 40; n++)
						{
							list.Add(70.0);
						}
					}
					break;
				}
				break;
			case 6:
				if (name == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bKM())
				{
					for (int num8 = 0; num8 < 10; num8++)
					{
						list.Add(60.0);
					}
					for (int num9 = 0; num9 < 70; num9++)
					{
						list.Add(78.0);
					}
				}
				break;
			case 8:
				if (name == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bKm())
				{
					for (int num5 = 0; num5 < 10; num5++)
					{
						list.Add(78.0);
					}
					for (int num6 = 0; num6 < 70; num6++)
					{
						list.Add(60.0);
					}
				}
				break;
			case 7:
				if (name == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bKN())
				{
					for (int num7 = 0; num7 < 90; num7++)
					{
						list.Add((num7 % 2 == 0) ? 59 : 61);
					}
				}
				break;
			case 4:
				if (name == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.TO())
				{
					for (int i = 0; i < 8; i++)
					{
						list.Add(42.0);
					}
					for (int j = 0; j < 12; j++)
					{
						list.Add(42.0 + (double)j * 2.4);
					}
					for (int k = 0; k < 40; k++)
					{
						list.Add(70.0 + Math.Sin((double)k / 3.0) * 2.5);
					}
					for (int l = 0; l < 30; l++)
					{
						list.Add(Math.Max(43.0, 71.0 - (double)l * 1.1));
					}
					for (int m = 0; m < 30; m++)
					{
						list.Add(43.0);
					}
				}
				break;
			}
		}
		return list;
	}

	private static ClimbShape ShapeOf(Trace tr, string profile)
	{
		int idx = tr.Steps.FindIndex((Step s) => s.Note == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fyi());
		Step step = ((idx > 0) ? tr.Steps[idx - 1] : default(Step));
		int num = 0;
		int num2 = 0;
		foreach (Step item in tr.Steps.Where((Step s) => s.T >= 360.0 && (idx < 0 || s.T < tr.Steps[idx].T)))
		{
			if (!(item.Action != _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZU()) && !(item.Note != _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.azc()) && item.PrevCmd >= 0)
			{
				if (item.Pct > item.PrevCmd)
				{
					num++;
				}
				else if (item.Pct < item.PrevCmd)
				{
					num2++;
				}
			}
		}
		return new ClimbShape(idx, (idx >= 0) ? tr.Steps[idx].Reading : double.NaN, step.Cmd, step.Reading, GpuFanCurveService.EvalCurve(tr.Zones.Points, step.Reading), num, num2);
	}

	private static bool ReachedCurveBeforeSafety(ClimbShape c, string profile)
	{
		if (c.FirstSafetyIdx > 0 && c.FirstSafetyReading >= 85.0 && c.LastBefore >= c.CurveAtLastReading - 2 * GpuFanCurveService.Spec(profile).StepPct)
		{
			return c.Increases >= 2;
		}
		return false;
	}

	private static string Describe(ClimbShape c)
	{
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(40, 5);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bKn());
		defaultInterpolatedStringHandler.AppendFormatted(c.LastBefore);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bKO());
		defaultInterpolatedStringHandler.AppendFormatted(F(c.LastReadingBefore));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bKo());
		defaultInterpolatedStringHandler.AppendFormatted(c.CurveAtLastReading);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bKP());
		defaultInterpolatedStringHandler.AppendFormatted(c.Increases);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bKp());
		defaultInterpolatedStringHandler.AppendFormatted(c.Decreases);
		return defaultInterpolatedStringHandler.ToStringAndClear();
	}

	private static Heat HeatOf(Trace tr)
	{
		List<Step> steps = tr.Steps;
		double half = steps[steps.Count - 1].T / 2.0;
		List<Step> source = tr.Steps.Where((Step s) => s.T > half).ToList();
		List<int> source2 = source.Select((Step s) => s.Cmd).ToList();
		return new Heat(tr.Steps.Count((Step s) => s.T <= 300.0 && s.Note == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fyi()), tr.Steps.Count((Step s) => s.T > 300.0 && s.Note == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fyi()), source2.Min(), source2.Max(), source.Count((Step s) => s.Action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZU() && s.Cmd != s.PrevCmd), source2.Average());
	}

	private static bool Settled(Heat h, string profile)
	{
		if (h.WarmSafety + h.SteadySafety == 0 && h.TailMin >= 0)
		{
			return h.TailMax - h.TailMin <= GpuFanCurveService.Spec(profile).StepPct;
		}
		return false;
	}

	private static bool NoSteadySafetyCycle(Heat h)
	{
		return h.SteadySafety == 0;
	}

	private static bool Steady(Heat h, string profile)
	{
		if (h.WarmSafety + h.SteadySafety == 0 && h.TailChanges <= 2)
		{
			return h.TailMax - h.TailMin <= GpuFanCurveService.Spec(profile).StepPct;
		}
		return false;
	}

	private static bool Pumps(Heat h)
	{
		if (h.TailChanges >= 10)
		{
			return h.SteadySafety == 0;
		}
		return false;
	}

	private static string Describe(Heat h)
	{
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(44, 6);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bKQ());
		defaultInterpolatedStringHandler.AppendFormatted(h.TailMin);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CH());
		defaultInterpolatedStringHandler.AppendFormatted(h.TailMax);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bKq());
		defaultInterpolatedStringHandler.AppendFormatted(F(h.TailMean));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bKR());
		defaultInterpolatedStringHandler.AppendFormatted(h.TailChanges);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bKr());
		defaultInterpolatedStringHandler.AppendFormatted(h.WarmSafety);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bKS());
		defaultInterpolatedStringHandler.AppendFormatted(h.SteadySafety);
		return defaultInterpolatedStringHandler.ToStringAndClear();
	}

	public static int Run(string[] args)
	{
		_fail = 0;
		_trace = args.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bKs());
		CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
		(string, double, int, double, bool)[] array = new(string, double, int, double, bool)[4]
		{
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHU(), 64.0, 40, 0.25, true),
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHt(), 68.0, 40, 0.25, true),
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHU(), 64.0, 0, 0.25, false),
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHU(), 64.0, 40, 0.4, true)
		};
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler;
		for (int i = 0; i < array.Length; i++)
		{
			(string, double, int, double, bool) tuple = array[i];
			string item = tuple.Item1;
			double item2 = tuple.Item2;
			int item3 = tuple.Item3;
			double item4 = tuple.Item4;
			bool item5 = tuple.Item5;
			List<double> readings = Climb(item2, item4, 2.0);
			Trace tr = Drive(item, Tonight, item3, Live, readings, 2.0);
			Trace tr2 = Drive(item, Tonight, item3, Old, readings, 2.0);
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(18, 3);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bKT());
			defaultInterpolatedStringHandler.AppendFormatted(item);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bKt());
			defaultInterpolatedStringHandler.AppendFormatted(item3);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
			defaultInterpolatedStringHandler.AppendFormatted(F(item4));
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bKU());
			Dump(defaultInterpolatedStringHandler.ToStringAndClear(), tr);
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(17, 3);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bKT());
			defaultInterpolatedStringHandler.AppendFormatted(item);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bKt());
			defaultInterpolatedStringHandler.AppendFormatted(item3);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
			defaultInterpolatedStringHandler.AppendFormatted(F(item4));
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bKu());
			Dump(defaultInterpolatedStringHandler.ToStringAndClear(), tr2);
			ClimbShape c = ShapeOf(tr, item);
			ClimbShape c2 = ShapeOf(tr2, item);
			bool flag = !(item == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHU()) || item3 != 40 || item4 != 0.25;
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(44, 3);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bKV());
			defaultInterpolatedStringHandler.AppendFormatted(item);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bKv());
			defaultInterpolatedStringHandler.AppendFormatted(item3);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bw());
			defaultInterpolatedStringHandler.AppendFormatted(F(item4));
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bKW());
			R(defaultInterpolatedStringHandler.ToStringAndClear(), ReachedCurveBeforeSafety(c, item) && (!flag || !ReachedCurveBeforeSafety(c2, item)), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bKw() + Describe(c) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bKX() + Describe(c2));
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(42, 3);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bKV());
			defaultInterpolatedStringHandler.AppendFormatted(item);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bKv());
			defaultInterpolatedStringHandler.AppendFormatted(item3);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bw());
			defaultInterpolatedStringHandler.AppendFormatted(F(item4));
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bKx());
			string name = defaultInterpolatedStringHandler.ToStringAndClear();
			bool ok = c.Decreases == 0 && c.Increases >= 1 && c2.Decreases > 0 == item5;
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(26, 4);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bKY());
			defaultInterpolatedStringHandler.AppendFormatted(c.Decreases);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bKy());
			defaultInterpolatedStringHandler.AppendFormatted(c.Increases);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.asa());
			defaultInterpolatedStringHandler.AppendFormatted(item5 ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bKZ() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.vL());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bKp());
			defaultInterpolatedStringHandler.AppendFormatted(c2.Decreases);
			R(name, ok, defaultInterpolatedStringHandler.ToStringAndClear());
		}
		double[] item6 = new double[1];
		double[] array2 = new double[10] { 0.0, 0.6, -0.5, 0.2, -0.7, 0.4, 0.8, -0.3, -0.6, 0.1 };
		(double[], string)[] array3 = new(double[], string)[2]
		{
			(item6, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bKz()),
			(array2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bkA())
		};
		for (int j = 0; j < array3.Length; j++)
		{
			(double[], string) tuple2 = array3[j];
			double[] item7 = tuple2.Item1;
			string item8 = tuple2.Item2;
			Trace tr3 = Closed(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHU(), Tonight, 40, Live, 80.0, -0.45, 1500.0, item7);
			Trace tr4 = Closed(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHU(), Tonight, 40, Old, 80.0, -0.45, 1500.0, item7);
			Dump(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bka() + item8 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bKU(), tr3);
			Dump(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bka() + item8 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bKu(), tr4);
			Heat h = HeatOf(tr3);
			Heat h2 = HeatOf(tr4);
			R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bkB() + item8 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bkb(), Settled(h, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHU()) && !Settled(h2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHU()) && h2.WarmSafety + h2.SteadySafety > 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bKw() + Describe(h) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bKX() + Describe(h2));
		}
		array3 = new(double[], string)[2]
		{
			(item6, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bKz()),
			(array2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bkA())
		};
		for (int k = 0; k < array3.Length; k++)
		{
			(double[], string) tuple3 = array3[k];
			double[] item9 = tuple3.Item1;
			string item10 = tuple3.Item2;
			Trace tr5 = Closed(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHt(), Tonight, 40, Live, 80.0, -0.45, 1500.0, item9);
			Trace tr6 = Closed(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHt(), Tonight, 40, Old, 80.0, -0.45, 1500.0, item9);
			Dump(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bkC() + item10 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bKU(), tr5);
			Dump(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bkC() + item10 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bKu(), tr6);
			Heat h3 = HeatOf(tr5);
			Heat h4 = HeatOf(tr6);
			string name2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bkc() + item10 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bkD();
			bool ok2 = NoSteadySafetyCycle(h3) && !NoSteadySafetyCycle(h4) && h3.TailMin > h4.TailMin && h3.TailMax < h4.TailMax;
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(28, 3);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bKw());
			defaultInterpolatedStringHandler.AppendFormatted(Describe(h3));
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EV());
			defaultInterpolatedStringHandler.AppendFormatted((h3.TailMax - h3.TailMin <= GpuFanCurveService.Spec(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHt()).StepPct) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bkE() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bkd());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bke());
			defaultInterpolatedStringHandler.AppendFormatted(Describe(h4));
			R(name2, ok2, defaultInterpolatedStringHandler.ToStringAndClear());
		}
		List<double> readings2 = Enumerable.Repeat(70.0, 4500).ToList();
		Trace trace = Drive(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHU(), Tonight, 0, Live, readings2, 2.0, Glitch);
		Trace trace2 = Drive(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHU(), Tonight, 0, Live with
		{
			StallsNeverAge = true
		}, readings2, 2.0, Glitch);
		string name3 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bkF();
		bool ok3 = trace.StallKickTimes.Count == 2 && trace.LearnedAt < 0.0 && trace2.StallKickTimes.Count == 2 && trace2.LearnedAt >= 0.0;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(60, 4);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bkf());
		defaultInterpolatedStringHandler.AppendFormatted(trace.StallKickTimes.Count);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bka());
		defaultInterpolatedStringHandler.AppendFormatted((trace.LearnedAt < 0.0) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bfi() : F(trace.LearnedAt));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.asa());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bkG());
		defaultInterpolatedStringHandler.AppendFormatted(trace2.StallKickTimes.Count);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bkg());
		defaultInterpolatedStringHandler.AppendFormatted(F(trace2.LearnedAt));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bV());
		R(name3, ok3, defaultInterpolatedStringHandler.ToStringAndClear());
		(string, double)[] array4 = new(string, double)[2]
		{
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHU(), 64.0),
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHt(), 70.0)
		};
		for (int l = 0; l < array4.Length; l++)
		{
			(string, double) tuple4 = array4[l];
			string item11 = tuple4.Item1;
			List<double> readings3 = Enumerable.Repeat(tuple4.Item2, 900).ToList();
			Trace trace3 = Drive(item11, Tonight, 0, Live, readings3, 2.0, Weak);
			Trace trace4 = Drive(item11, Tonight, 0, Live, readings3, 2.0);
			double num7 = ((trace3.StallKickTimes.Count >= 2) ? (trace3.StallKickTimes[1] - trace3.StallKickTimes[0]) : double.NaN);
			string name4 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bkH() + item11 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bkh();
			bool ok4 = trace3.StallKickTimes.Count >= 2 && trace3.LearnedAt == trace3.StallKickTimes[1] && num7 < 200.0 && trace4.StallKickTimes.Count == 0 && trace4.LearnedAt < 0.0;
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(64, 4);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bkI());
			defaultInterpolatedStringHandler.AppendFormatted(F(trace3.LearnedAt));
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bki());
			defaultInterpolatedStringHandler.AppendFormatted(F(num7));
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bkJ());
			defaultInterpolatedStringHandler.AppendFormatted(F(600.0));
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bkj());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bkK());
			defaultInterpolatedStringHandler.AppendFormatted(trace4.StallKickTimes.Count);
			R(name4, ok4, defaultInterpolatedStringHandler.ToStringAndClear());
		}
		array4 = new(string, double)[2]
		{
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHU(), 64.0),
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHt(), 70.0)
		};
		for (int m = 0; m < array4.Length; m++)
		{
			(string, double) tuple5 = array4[m];
			string item12 = tuple5.Item1;
			List<double> readings4 = Enumerable.Repeat(tuple5.Item2, 900).ToList();
			Trace trace5 = Drive(item12, Tonight, GpuFanCurveService.FloorDuty(0, 45), Live, readings4, 2.0, Weak2);
			Trace trace6 = Drive(item12, Tonight, GpuFanCurveService.FloorDuty(0, 0), Live, readings4, 2.0, Weak2);
			string name5 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bkH() + item12 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bkk();
			bool ok5 = trace5.StallKickTimes.Count == 0 && trace5.LearnedAt < 0.0 && trace6.StallKickTimes.Count >= 2;
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(47, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bkL());
			defaultInterpolatedStringHandler.AppendFormatted(trace5.StallKickTimes.Count);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bkl());
			defaultInterpolatedStringHandler.AppendFormatted(trace6.StallKickTimes.Count);
			R(name5, ok5, defaultInterpolatedStringHandler.ToStringAndClear());
		}
		int num8 = MinEmitted(GpuFanCurveService.FloorDuty(0, 40));
		int num9 = MinEmitted(GpuFanCurveService.FloorDuty(0, 0));
		string name6 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bkM();
		bool ok6 = num8 >= 40 && num9 < 40;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(83, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bkm());
		defaultInterpolatedStringHandler.AppendFormatted(num8);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bkN());
		defaultInterpolatedStringHandler.AppendFormatted(num9);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BUR());
		R(name6, ok6, defaultInterpolatedStringHandler.ToStringAndClear());
		List<double> readings5 = new List<double> { 60.0, 70.0, 70.0, 70.0, 70.0 };
		Trace trace7 = Drive(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHU(), Tonight, 0, Live, readings5, 2.0);
		Trace trace8 = Drive(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHU(), Tonight, 0, Old, readings5, 2.0);
		GpuFanCurveService.FanProfileSpec fanProfileSpec = GpuFanCurveService.Spec(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHU());
		double num10 = 60.0 + 10.0 * (1.0 - Math.Pow(1.0 - 2.0 / fanProfileSpec.EmaSec, 4.0));
		string name7 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bkn();
		List<Step> steps = trace7.Steps;
		int num11;
		if (Math.Abs(steps[steps.Count - 1].Ema - num10) < 0.01)
		{
			List<Step> steps2 = trace8.Steps;
			num11 = ((Math.Abs(steps2[steps2.Count - 1].Ema - num10) > 0.5) ? 1 : 0);
		}
		else
		{
			num11 = 0;
		}
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(50, 3);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bkO());
		List<Step> steps3 = trace7.Steps;
		defaultInterpolatedStringHandler.AppendFormatted(F(steps3[steps3.Count - 1].Ema));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BAb());
		defaultInterpolatedStringHandler.AppendFormatted(F(num10));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bko());
		List<Step> steps4 = trace8.Steps;
		defaultInterpolatedStringHandler.AppendFormatted(F(steps4[steps4.Count - 1].Ema));
		R(name7, (byte)num11 != 0, defaultInterpolatedStringHandler.ToStringAndClear());
		double[] array5 = new double[2] { 1.5, 2.0 };
		foreach (double num12 in array5)
		{
			string[] array6 = new string[3]
			{
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHt(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHU(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHu()
			};
			foreach (string text in array6)
			{
				string[] array7 = new string[7]
				{
					_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bKL(),
					_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bKN(),
					_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bKM(),
					_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bKm(),
					_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bKl(),
					_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZx(),
					_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.TO()
				};
				foreach (string text2 in array7)
				{
					List<double> readings6 = SimScenario(text2);
					Func<double, int, double?> rpm = ((text2 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZx()) ? ((Func<double, int, double?>)((double _, int num6) => (num6 >= 0) ? new double?(0.0) : null)) : null);
					Trace trace9 = Drive(text, SimDefault, 0, Live, readings6, num12, rpm);
					Trace trace10 = Drive(text, SimDefault, 0, Old, readings6, num12, rpm);
					defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(11, 3);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bkP());
					defaultInterpolatedStringHandler.AppendFormatted(text);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
					defaultInterpolatedStringHandler.AppendFormatted(text2);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
					defaultInterpolatedStringHandler.AppendFormatted(F(num12));
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bKU());
					Dump(defaultInterpolatedStringHandler.ToStringAndClear(), trace9);
					defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(10, 3);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bkP());
					defaultInterpolatedStringHandler.AppendFormatted(text);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
					defaultInterpolatedStringHandler.AppendFormatted(text2);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
					defaultInterpolatedStringHandler.AppendFormatted(F(num12));
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bKu());
					Dump(defaultInterpolatedStringHandler.ToStringAndClear(), trace10);
					(bool ok, string why) tuple6 = WithinBounds(text2, text, trace9, trace10);
					bool item13 = tuple6.ok;
					string item14 = tuple6.why;
					defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(7, 3);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bkp());
					defaultInterpolatedStringHandler.AppendFormatted(F(num12));
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bkQ());
					defaultInterpolatedStringHandler.AppendFormatted(text);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
					defaultInterpolatedStringHandler.AppendFormatted(text2);
					string name8 = defaultInterpolatedStringHandler.ToStringAndClear();
					bool ok7 = item13;
					defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(56, 7);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bkq());
					defaultInterpolatedStringHandler.AppendFormatted(trace9.Changes);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bkR());
					defaultInterpolatedStringHandler.AppendFormatted(trace9.Transitions);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bGa());
					List<Step> steps5 = trace9.Steps;
					defaultInterpolatedStringHandler.AppendFormatted(steps5[steps5.Count - 1].Cmd);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bkr());
					defaultInterpolatedStringHandler.AppendFormatted(trace10.Changes);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bkR());
					defaultInterpolatedStringHandler.AppendFormatted(trace10.Transitions);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bGa());
					List<Step> steps6 = trace10.Steps;
					defaultInterpolatedStringHandler.AppendFormatted(steps6[steps6.Count - 1].Cmd);
					defaultInterpolatedStringHandler.AppendFormatted(item14);
					R(name8, ok7, defaultInterpolatedStringHandler.ToStringAndClear());
				}
			}
		}
		GpuFanCurveService.ScanAnchors tonight = Tonight;
		GpuFanCurveService.ScanAnchors scanAnchors = new GpuFanCurveService.ScanAnchors(49.0, 49.0, 76.1, -0.0645);
		GpuFanCurveService.ScanAnchors scanAnchors2 = new GpuFanCurveService.ScanAnchors(41.0, 41.0, 66.8, -0.2271);
		(string, string, GpuFanCurveService.ScanAnchors, int, (double, double), double, bool, double, bool)[] array8 = new(string, string, GpuFanCurveService.ScanAnchors, int, (double, double), double, bool, double, bool)[7]
		{
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHu(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bkS(), tonight, 40, (75.0, -0.45), 55.0, true, 5.0, true),
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHu(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bks(), tonight, 40, Plant(tonight, 78.0), 50.0, true, 4.0, true),
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHu(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bkT(), scanAnchors2, 0, Plant(scanAnchors2, 53.0), 50.0, true, 5.0, true),
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHU(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bks(), tonight, 40, Plant(tonight, 78.0), 50.0, true, 7.0, true),
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHU(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bkt(), scanAnchors, 0, Plant(scanAnchors, 72.0), 55.0, true, 4.0, true),
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHt(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bkU(), tonight, 40, Plant(tonight, 78.0), 50.0, false, 5.0, false),
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHt(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bku(), tonight, 0, Plant(tonight, 78.0), 50.0, false, 5.0, true)
		};
		for (int num15 = 0; num15 < array8.Length; num15++)
		{
			(string, string, GpuFanCurveService.ScanAnchors, int, (double, double), double, bool, double, bool) tuple7 = array8[num15];
			string item15 = tuple7.Item1;
			string item16 = tuple7.Item2;
			GpuFanCurveService.ScanAnchors item17 = tuple7.Item3;
			int item18 = tuple7.Item4;
			(double, double) item19 = tuple7.Item5;
			double item20 = tuple7.Item6;
			bool item21 = tuple7.Item7;
			double item22 = tuple7.Rest.Item1;
			bool item23 = tuple7.Rest.Item2;
			Trace tr7 = Closed(item15, item17, item18, Live, item19.Item1 + item22, item19.Item2, 1800.0, array2, item20);
			Trace tr8 = Closed(item15, item17, item18, PreReview, item19.Item1 + item22, item19.Item2, 1800.0, array2, item20);
			Trace tr9 = Closed(item15, item17, item18, Old, item19.Item1 + item22, item19.Item2, 1800.0, array2, item20);
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(11, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bkV());
			defaultInterpolatedStringHandler.AppendFormatted(item15);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
			defaultInterpolatedStringHandler.AppendFormatted(item16);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bKU());
			Dump(defaultInterpolatedStringHandler.ToStringAndClear(), tr7);
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(17, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bkV());
			defaultInterpolatedStringHandler.AppendFormatted(item15);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
			defaultInterpolatedStringHandler.AppendFormatted(item16);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bkv());
			Dump(defaultInterpolatedStringHandler.ToStringAndClear(), tr8);
			Heat h5 = HeatOf(tr7);
			Heat h6 = HeatOf(tr8);
			Heat h7 = HeatOf(tr9);
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(28, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bkW());
			defaultInterpolatedStringHandler.AppendFormatted(item15);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bw());
			defaultInterpolatedStringHandler.AppendFormatted(item16);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bkw());
			string name9 = defaultInterpolatedStringHandler.ToStringAndClear();
			bool ok8 = Steady(h5, item15) && (!item23 || Pumps(h6)) && (item21 ? Steady(h7, item15) : (!Steady(h7, item15)));
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(51, 4);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bKw());
			defaultInterpolatedStringHandler.AppendFormatted(Describe(h5));
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bkX());
			defaultInterpolatedStringHandler.AppendFormatted(Describe(h6));
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bkx());
			defaultInterpolatedStringHandler.AppendFormatted(item21 ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bky() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bkY());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bkZ());
			defaultInterpolatedStringHandler.AppendFormatted(Describe(h7));
			R(name9, ok8, defaultInterpolatedStringHandler.ToStringAndClear());
		}
		array4 = new(string, double)[3]
		{
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHU(), 72.0),
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHu(), 72.0),
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHt(), 74.0)
		};
		for (int num16 = 0; num16 < array4.Length; num16++)
		{
			(string, double) tuple8 = array4[num16];
			string item24 = tuple8.Item1;
			double baseC = tuple8.Item2;
			(int, int, int, int) tuple9 = After(Drive(item24, Tonight, 0, Live, Series(1), 2.0));
			(int, int, int, int) tuple10 = After(Drive(item24, Tonight, 0, PreReview, Series(1), 2.0));
			(int, int, int, int) tuple11 = After(Drive(item24, Tonight, 0, Old, Series(1), 2.0));
			(int, int, int, int) tuple12 = After(Drive(item24, Tonight, 0, Live, Series(3), 2.0));
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(42, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bkz());
			defaultInterpolatedStringHandler.AppendFormatted(item24);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bLA());
			defaultInterpolatedStringHandler.AppendFormatted(F(baseC + 6.0));
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bLa());
			string name10 = defaultInterpolatedStringHandler.ToStringAndClear();
			bool ok9 = tuple9.Item2 == 0 && tuple9.Item4 == tuple9.Item1 && tuple11.Item2 == 0 && tuple10.Item3 > tuple10.Item1 && tuple12.Item3 > tuple12.Item1;
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(95, 9);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bLB());
			defaultInterpolatedStringHandler.AppendFormatted(tuple9.Item1);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bLb());
			defaultInterpolatedStringHandler.AppendFormatted(tuple9.Item2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bLC());
			defaultInterpolatedStringHandler.AppendFormatted(tuple10.Item1);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BMS());
			defaultInterpolatedStringHandler.AppendFormatted(tuple10.Item3);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BMS());
			defaultInterpolatedStringHandler.AppendFormatted(tuple10.Item4);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bLb());
			defaultInterpolatedStringHandler.AppendFormatted(tuple10.Item2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.asa());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bLc());
			defaultInterpolatedStringHandler.AppendFormatted(tuple11.Item2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bLD());
			defaultInterpolatedStringHandler.AppendFormatted(tuple12.Item1);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BMS());
			defaultInterpolatedStringHandler.AppendFormatted(tuple12.Item3);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BUR());
			R(name10, ok9, defaultInterpolatedStringHandler.ToStringAndClear());
			List<double> Series(int spikeLen)
			{
				return Enumerable.Repeat(baseC, 150).Concat(Enumerable.Repeat(baseC + 6.0, spikeLen)).Concat(Enumerable.Repeat(baseC, 150))
					.ToList();
			}
		}
		FanCardAloneRows.Rows(R);
		string value;
		if (_fail != 0)
		{
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(29, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bLd());
			defaultInterpolatedStringHandler.AppendFormatted(_fail);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aaI());
			value = defaultInterpolatedStringHandler.ToStringAndClear();
		}
		else
		{
			value = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bLE();
		}
		Console.WriteLine(value);
		return (_fail != 0) ? 1 : 0;
		static (int Before, int Changes, int Max, int Final) After(Trace t)
		{
			int cmd = t.Steps[149].Cmd;
			int item25 = t.Steps.Skip(150).Count((Step s) => s.Action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZU() && s.Cmd != s.PrevCmd);
			int item26 = t.Steps.Skip(150).Max((Step s) => s.Cmd);
			List<Step> steps7 = t.Steps;
			return (Before: cmd, Changes: item25, Max: item26, Final: steps7[steps7.Count - 1].Cmd);
		}
		static double? Glitch(double t, int num6)
		{
			double? result;
			if (num6 < 0)
			{
				result = null;
			}
			else
			{
				bool flag2 = ((t >= 600.0 && (t < 608.0 || (t >= 7800.0 && t < 7808.0))) ? true : false);
				result = ((!flag2) ? 1200 : 0);
			}
			return result;
		}
		static int MinEmitted(int floor)
		{
			GpuFanCurveService.FanTargetState fanTargetState = new GpuFanCurveService.FanTargetState(80.0, -0.3, floor, 60.0);
			int num18 = 101;
			for (int num19 = 0; num19 < 300; num19++)
			{
				GpuFanCurveService.FanTick fanTick = fanTargetState.Tick((double)num19 * 2.0, 60.0);
				if (fanTick.Action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZU() && fanTick.Pct < num18)
				{
					num18 = fanTick.Pct;
				}
			}
			return num18;
		}
		static (double TAt80, double Slope) Plant(GpuFanCurveService.ScanAnchors a, double ownFanPct)
		{
			double num17 = Math.Max(-0.6, 2.0 * a.SlopeCPerPct);
			return (TAt80: a.LoadC + num17 * (80.0 - ownFanPct), Slope: num17);
		}
		static double? Weak(double t, int num6)
		{
			if (num6 >= 0)
			{
				return (num6 >= 45) ? 1200 : 0;
			}
			return null;
		}
		static double? Weak2(double t, int num6)
		{
			if (num6 >= 0)
			{
				return (num6 >= 45) ? 1200 : 0;
			}
			return null;
		}
	}

	private static int Reversals(Trace tr)
	{
		int num = 0;
		int num2 = 0;
		foreach (Step step in tr.Steps)
		{
			if (!(step.Action != _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZU()) && !(step.Note != _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.azc()) && step.PrevCmd >= 0 && step.Cmd != step.PrevCmd)
			{
				int num3 = Math.Sign(step.Cmd - step.PrevCmd);
				if (num2 != 0 && num3 != num2)
				{
					num++;
				}
				num2 = num3;
			}
		}
		return num;
	}

	private static (bool ok, string why) WithinBounds(string name, string profile, Trace live, Trace old)
	{
		int step = GpuFanCurveService.Spec(profile).StepPct;
		List<string> list = new List<string>();
		if (live.Transitions > old.Transitions)
		{
			list.Add(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bLe());
		}
		string text = string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG(), from x in live.Steps.Select((Step s, int i) => (s: s, i: i)).Where(delegate((Step s, int i) x)
			{
				(Step, int) tuple2 = x;
				return tuple2.Item1.Note == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fyi();
			})
			select x.i);
		string text2 = string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG(), from x in old.Steps.Select((Step s, int i) => (s: s, i: i)).Where(delegate((Step s, int i) x)
			{
				(Step, int) tuple = x;
				return tuple.Item1.Note == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fyi();
			})
			select x.i);
		if (text != text2)
		{
			list.Add(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bLF() + text + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BVB() + text2);
		}
		int num = Reversals(live);
		int num2 = Reversals(old);
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler;
		if (name != _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.TO() && num > num2)
		{
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(13, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bLf());
			defaultInterpolatedStringHandler.AppendFormatted(num);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bLG());
			defaultInterpolatedStringHandler.AppendFormatted(num2);
			list.Add(defaultInterpolatedStringHandler.ToStringAndClear());
		}
		List<Step> steps = live.Steps;
		int cmd = steps[steps.Count - 1].Cmd;
		List<Step> steps2 = old.Steps;
		int cmd2 = steps2[steps2.Count - 1].Cmd;
		if (name != _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZx() && (cmd < 0 != cmd2 < 0 || Math.Abs(cmd - cmd2) > 2 * step))
		{
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(10, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bLg());
			defaultInterpolatedStringHandler.AppendFormatted(cmd);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BVB());
			defaultInterpolatedStringHandler.AppendFormatted(cmd2);
			list.Add(defaultInterpolatedStringHandler.ToStringAndClear());
		}
		if (name != null)
		{
			int count;
			switch (name.Length)
			{
			case 5:
			{
				char c = name[1];
				if (c != 'o')
				{
					switch (c)
					{
					case 'p':
						if (name == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bKl() && RisesAfter(live, 16))
						{
							list.Add(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bLi());
						}
						break;
					case 't':
						if (name == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZx() && Kicks(live) < Kicks(old))
						{
							defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(15, 2);
							defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bLJ());
							defaultInterpolatedStringHandler.AppendFormatted(Kicks(live));
							defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bgY());
							defaultInterpolatedStringHandler.AppendFormatted(Kicks(old));
							list.Add(defaultInterpolatedStringHandler.ToStringAndClear());
						}
						break;
					}
					break;
				}
				if (!(name == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bKL()))
				{
					break;
				}
				goto IL_0543;
			}
			case 7:
				if (!(name == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bKN()))
				{
					break;
				}
				goto IL_0543;
			case 6:
				if (name == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bKM() && Reach(live) > Reach(old))
				{
					defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(19, 2);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bLh());
					defaultInterpolatedStringHandler.AppendFormatted(Reach(live));
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bLG());
					defaultInterpolatedStringHandler.AppendFormatted(Reach(old));
					list.Add(defaultInterpolatedStringHandler.ToStringAndClear());
				}
				break;
			case 8:
				if (name == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bKm() && RisesAfter(live, 10))
				{
					list.Add(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bLI());
				}
				break;
			case 4:
				{
					if (name == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.TO())
					{
						if (Travel(live) > Travel(old) + step)
						{
							defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(11, 3);
							defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bLj());
							defaultInterpolatedStringHandler.AppendFormatted(Travel(live));
							defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bLG());
							defaultInterpolatedStringHandler.AppendFormatted(Travel(old));
							defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.rJ());
							defaultInterpolatedStringHandler.AppendFormatted(step);
							list.Add(defaultInterpolatedStringHandler.ToStringAndClear());
						}
						bool item = list.Count == 0;
						defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(15, 4);
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bLK());
						defaultInterpolatedStringHandler.AppendFormatted(num);
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
						defaultInterpolatedStringHandler.AppendFormatted(num2);
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bLk());
						defaultInterpolatedStringHandler.AppendFormatted(Travel(live));
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
						defaultInterpolatedStringHandler.AppendFormatted(Travel(old));
						return (ok: item, why: defaultInterpolatedStringHandler.ToStringAndClear() + ((list.Count == 0) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX() : (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bLL() + string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.rS(), list))));
					}
					break;
				}
				IL_0543:
				count = live.Steps.Count / 2;
				if (live.Steps.Skip(count).Any((Step s) => s.Action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZU() && s.Cmd != s.PrevCmd))
				{
					list.Add(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bLH());
				}
				break;
			}
		}
		bool item2 = list.Count == 0;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(6, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bLK());
		defaultInterpolatedStringHandler.AppendFormatted(num);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
		defaultInterpolatedStringHandler.AppendFormatted(num2);
		return (ok: item2, why: defaultInterpolatedStringHandler.ToStringAndClear() + ((list.Count == 0) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX() : (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bLL() + string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.rS(), list))));
		static int Kicks(Trace t)
		{
			return t.Steps.Count((Step s) => s.Note == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bgS());
		}
		int Reach(Trace t)
		{
			return t.Steps.FindIndex(delegate(Step s)
			{
				if (s.Cmd >= 0)
				{
					int cmd3 = s.Cmd;
					List<Step> steps3 = t.Steps;
					return cmd3 >= steps3[steps3.Count - 1].Cmd - 2 * step;
				}
				return false;
			});
		}
		static bool RisesAfter(Trace t, int from)
		{
			return t.Steps.Skip(from).Any((Step s) => s.Action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZU() && s.Note == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.azc() && s.PrevCmd >= 0 && s.Cmd > s.PrevCmd);
		}
		static int Travel(Trace t)
		{
			return t.Steps.Skip(20).Take(40).Where(delegate(Step s)
			{
				Step step2 = s;
				if (step2.Action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZU())
				{
					step2 = s;
					if (step2.Note == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.azc())
					{
						step2 = s;
						return step2.PrevCmd >= 0;
					}
				}
				return false;
			})
				.Sum((Step s) => Math.Abs(s.Cmd - s.PrevCmd));
		}
	}
}
