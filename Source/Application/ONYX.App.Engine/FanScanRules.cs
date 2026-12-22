using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Engine;

internal static class FanScanRules
{
	internal enum AbortKind
	{
		None,
		DriverRefused,
		CardTooHot,
		FanAlreadyMaxed,
		NoSteadyTemp,
		LoadDidNotLand,
		SensorUnreadable,
		FanStallsAtLowSpeed,
		Unexpected,
		HotEvenAtHighFan,
		HotspotAtLimit,
		SensorDropped
	}

	internal readonly record struct SettleSample(long AtMs, double? EdgeC, double? ThermalMaxC, bool Fresh)
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gdM());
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
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gdm());
			builder.Append(AtMs.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eRo());
			builder.Append(EdgeC.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gdN());
			builder.Append(ThermalMaxC.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fs());
			builder.Append(Fresh.ToString());
			return true;
		}
	}

	internal enum SettleEnd
	{
		Cool,
		Falling,
		Stuck,
		Blind,
		HotspotStuck
	}

	internal enum ProbeEnd
	{
		Clean,
		Edge,
		Hotspot,
		Blind
	}

	internal readonly record struct CardAlone(double TempC, double FanPin, bool Settled)
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gdn());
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
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MJ());
			builder.Append(TempC.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gdO());
			builder.Append(FanPin.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gdo());
			builder.Append(Settled.ToString());
			return true;
		}
	}

	internal const int ComfortableHeadroomC = 8;

	internal const int MaxedFanPct = 95;

	internal const double HotJunctionC = 100.0;

	internal const int MinSpanPct = 25;

	internal const int TightFallbackLowPct = 60;

	internal const int SettleMarginC = 2;

	internal const int OwnFanSurvivalGatePct = 70;

	internal const double WorstCoolSlopeCPerPct = 0.6;

	internal const int SettleTrendWindowMs = 20000;

	internal const int SettleTrendMinPoints = 5;

	internal const double SettleTauSec = 45.0;

	internal const int SettleJunctionMeanMs = 5000;

	internal const int StallGraceMs = 3000;

	internal const int StallConfirmMs = 4000;

	internal const int StallPctMax = 5;

	internal const int StallStepPct = 10;

	internal const int MaxStallStepUps = 3;

	internal const int MinMidSpanPct = 30;

	internal const int RecoveryMinMidSpanPct = 16;

	internal const int CutConfirmSamples = 2;

	internal const int StaleCutMs = 3000;

	internal const int CeilingStepMaxLowPct = 90;

	internal const int CardAloneMaxMs = 60000;

	internal const int CardAloneWindowMs = 30000;

	internal const double CardAloneSettleSlopeCPerSec = 0.01;

	internal const double CardAloneSettleFanSpanPct = 2.0;

	internal const int CardAloneTailMs = 10000;

	internal const double CardAloneFallingFanPts = 3.0;

	internal const double CardAloneUnderLineC = 1.5;

	internal static bool IsHotJunction(double? hotspotC)
	{
		if (hotspotC.HasValue)
		{
			return hotspotC.GetValueOrDefault() >= 100.0;
		}
		return false;
	}

	internal static (int Low, int High)? ProbePair(double baselineTempC, double? baselineFanPct, int ceilingC, double? hotspotHeadroomC = null)
	{
		double? num;
		if (baselineFanPct.HasValue)
		{
			double valueOrDefault = baselineFanPct.GetValueOrDefault();
			if (valueOrDefault > 0.0 && valueOrDefault <= 100.0)
			{
				num = valueOrDefault;
				goto IL_00ab;
			}
		}
		num = null;
		goto IL_00ab;
		IL_0041:
		double num2;
		double num3 = num2;
		double valueOrDefault2;
		double num4 = Math.Round(valueOrDefault2 - (num3 - 2.0) / 0.6, 6);
		if (num4 <= 30.0)
		{
			return (30, 90);
		}
		int num5 = (int)Math.Ceiling(num4);
		if (100 - num5 < 25)
		{
			return null;
		}
		return (num5, 100);
		IL_00ab:
		double? num6 = num;
		double num7 = (double)ceilingC - baselineTempC;
		if (num7 >= 8.0)
		{
			if (num6.HasValue)
			{
				valueOrDefault2 = num6.GetValueOrDefault();
				if (!(valueOrDefault2 < 70.0))
				{
					if (hotspotHeadroomC.HasValue)
					{
						double valueOrDefault3 = hotspotHeadroomC.GetValueOrDefault();
						if (valueOrDefault2 >= 95.0)
						{
							num2 = Math.Min(num7, valueOrDefault3);
							goto IL_0041;
						}
					}
					num2 = num7;
					goto IL_0041;
				}
			}
			return (30, 90);
		}
		int value = (int)Math.Round(num6.GetValueOrDefault(60.0), MidpointRounding.AwayFromZero);
		value = Math.Clamp(value, 30, 100);
		if (100 - value < 25)
		{
			return null;
		}
		return (value, 100);
	}

	internal static bool SettleCool(double edgeC, int edgeCeilingC, double? thermalMaxC, int hotspotCeilingC, bool junctionCut)
	{
		if (edgeC <= (double)(edgeCeilingC - 2))
		{
			if (thermalMaxC.HasValue)
			{
				return !(thermalMaxC.GetValueOrDefault() >= (double)(hotspotCeilingC - (junctionCut ? 2 : 0)));
			}
			return true;
		}
		return false;
	}

	internal static bool EdgeFalling(IReadOnlyList<SettleSample> samples, int ceilingC)
	{
		List<(double, double)> list = new List<(double, double)>();
		foreach (SettleSample sample in samples)
		{
			if (sample.Fresh)
			{
				double? edgeC = sample.EdgeC;
				if (edgeC.HasValue)
				{
					double valueOrDefault = edgeC.GetValueOrDefault();
					list.Add(((double)sample.AtMs / 1000.0, valueOrDefault));
				}
			}
		}
		if (list.Count != 0 && !(list[list.Count - 1].Item2 >= (double)ceilingC))
		{
			double tEnd = list[list.Count - 1].Item1;
			List<(double, double)> list2 = list.Where<(double, double)>(((double X, double Y) p) => p.X >= tEnd - 20.0).ToList();
			if (list2.Count < 5)
			{
				return false;
			}
			double num = list2.Average<(double, double)>(((double X, double Y) p) => p.X);
			double num2 = list2.Average<(double, double)>(((double X, double Y) p) => p.Y);
			double num3 = 0.0;
			double num4 = 0.0;
			foreach (var item3 in list2)
			{
				double item = item3.Item1;
				double item2 = item3.Item2;
				num3 += (item - num) * (item - num);
				num4 += (item - num) * (item2 - num2);
			}
			if (num3 <= 1E-09)
			{
				return false;
			}
			double num5 = num4 / num3;
			double num6 = num2 + num5 * (tEnd - num);
			if (num5 < 0.0)
			{
				return num6 + num5 * 45.0 <= (double)(ceilingC - 2);
			}
			return false;
		}
		return false;
	}

	internal static SettleEnd? SettleVerdict(IReadOnlyList<SettleSample> samples, long elapsedMs, int capMs, int edgeCeilingC, int hotspotCeilingC, bool junctionCut, int blindAbort)
	{
		int count = samples.Count;
		if (blindAbort > 0 && count >= blindAbort && Enumerable.Range(count - blindAbort, blindAbort).All((int i) => !samples[i].EdgeC.HasValue))
		{
			return SettleEnd.Blind;
		}
		List<SettleSample> list = samples.Where((SettleSample s) => s.Fresh && s.EdgeC.HasValue).ToList();
		if (list.Count >= 2 && list.Skip(list.Count - 2).All(Cool))
		{
			return SettleEnd.Cool;
		}
		if (elapsedMs < capMs)
		{
			return null;
		}
		if (list.Count == 0)
		{
			return SettleEnd.Stuck;
		}
		SettleSample last = list[list.Count - 1];
		List<double> list2 = list.Where(delegate(SettleSample s)
		{
			SettleSample settleSample2 = s;
			if (settleSample2.AtMs >= last.AtMs - 5000)
			{
				settleSample2 = s;
				return settleSample2.ThermalMaxC.HasValue;
			}
			return false;
		}).Select(delegate(SettleSample s)
		{
			SettleSample settleSample = s;
			return settleSample.ThermalMaxC.Value;
		}).ToList();
		if (list2.Count > 0 && list2.Average() >= (double)(hotspotCeilingC - (junctionCut ? 2 : 0)))
		{
			return SettleEnd.HotspotStuck;
		}
		if (last.EdgeC.Value <= (double)(edgeCeilingC - 2))
		{
			return SettleEnd.Falling;
		}
		return EdgeFalling(samples, edgeCeilingC) ? SettleEnd.Falling : SettleEnd.Stuck;
		bool Cool(SettleSample s)
		{
			return SettleCool(s.EdgeC.Value, edgeCeilingC, s.ThermalMaxC, hotspotCeilingC, junctionCut);
		}
	}

	internal static bool? ProbeFanStalled(IReadOnlyList<(long AtMs, double? Pct, double? Rpm)> samples, bool pctFallback)
	{
		long? num = null;
		bool flag = false;
		foreach (var (num2, num3, num4) in samples)
		{
			if (num2 < 3000)
			{
				continue;
			}
			if (!num4.HasValue && (!pctFallback || !num3.HasValue))
			{
				num = null;
				continue;
			}
			flag = true;
			bool flag2;
			if (num4.HasValue)
			{
				flag2 = num4.GetValueOrDefault() <= 0.0;
			}
			else
			{
				if (!num3.HasValue)
				{
					goto IL_00e0;
				}
				flag2 = num3.GetValueOrDefault() <= 5.0;
			}
			if (flag2)
			{
				long valueOrDefault = num.GetValueOrDefault();
				if (!num.HasValue)
				{
					valueOrDefault = num2;
					num = valueOrDefault;
				}
				if (num2 - num.Value >= 4000)
				{
					return true;
				}
				continue;
			}
			goto IL_00e0;
			IL_00e0:
			num = null;
		}
		if (!flag)
		{
			return null;
		}
		return false;
	}

	internal static (int Low, int High)? StallStepUp(int stalledLow, int high, double? ownFanPct, int stepUpsSoFar)
	{
		if (stepUpsSoFar >= 3)
		{
			return null;
		}
		int? num;
		if (ownFanPct.HasValue)
		{
			double valueOrDefault = ownFanPct.GetValueOrDefault();
			if (valueOrDefault > 0.0 && valueOrDefault <= 100.0)
			{
				num = (int)Math.Round(valueOrDefault, MidpointRounding.AwayFromZero);
				goto IL_0055;
			}
		}
		num = null;
		goto IL_0055;
		IL_0055:
		int? num2 = num;
		int num3 = stalledLow + 10;
		if (num2.HasValue)
		{
			int valueOrDefault2 = num2.GetValueOrDefault();
			if (num3 >= valueOrDefault2)
			{
				if (valueOrDefault2 <= stalledLow)
				{
					return null;
				}
				num3 = valueOrDefault2;
			}
		}
		int num4 = ((high - num3 >= 25) ? high : 100);
		if (num4 - num3 < 25)
		{
			return null;
		}
		return (num3, num4);
	}

	internal static double WorstScanSeconds(double rampAndPowerSec, int autoMs, int probeMs, int settleCapMs, double kickSec, double helperCallSec)
	{
		return rampAndPowerSec + (double)autoMs / 1000.0 + 4.0 * ((double)probeMs / 1000.0) + 3.0 * (kickSec + (double)settleCapMs / 1000.0) + 2.0 * ((double)settleCapMs / 1000.0 + (double)probeMs / 1000.0) + 60.0 + 11.0 * helperCallSec;
	}

	internal static int? MidProbe(int low, int high, int minSpanPct = 30)
	{
		if (high - low < minSpanPct)
		{
			return null;
		}
		return (int)Math.Round((double)(low + high) / 2.0, MidpointRounding.AwayFromZero);
	}

	internal static ProbeEnd? CutOf(double edgeC, double? thermalMaxC, int edgeCeilingC, int hotspotCeilingC)
	{
		if (!(edgeC >= (double)edgeCeilingC))
		{
			if (thermalMaxC.HasValue && thermalMaxC.GetValueOrDefault() >= (double)hotspotCeilingC)
			{
				return ProbeEnd.Hotspot;
			}
			return null;
		}
		return ProbeEnd.Edge;
	}

	internal static int ConfirmRun(int run, bool over, bool fresh)
	{
		if (over)
		{
			if (!fresh)
			{
				return run;
			}
			return run + 1;
		}
		return 0;
	}

	internal static bool CutConfirmed(int run, long overForMs)
	{
		if (run < 2)
		{
			return overForMs >= 3000;
		}
		return true;
	}

	internal static bool IsBound(ProbeEnd end)
	{
		if ((uint)(end - 1) <= 1u)
		{
			return true;
		}
		return false;
	}

	internal static (int Low, int High)? CeilingStepUp(int trippedLow, int reprobesSoFar, bool firstCeilingStep)
	{
		if (reprobesSoFar >= 3)
		{
			return null;
		}
		int num = (firstCeilingStep ? ((int)Math.Round((double)(trippedLow + 100) / 2.0, MidpointRounding.AwayFromZero)) : (trippedLow + 10));
		if (num <= trippedLow || num > 90)
		{
			return null;
		}
		return (num, 100);
	}

	internal static double CensoredFloor(double value, double atPct, int? edgeTripMaxPct, int ceilingC)
	{
		if (edgeTripMaxPct.HasValue)
		{
			int valueOrDefault = edgeTripMaxPct.GetValueOrDefault();
			if (atPct <= (double)valueOrDefault)
			{
				return Math.Max(value, ceilingC);
			}
		}
		return value;
	}

	internal static (int Low, int StallStepUps, bool Spun) SpinEvidence(IReadOnlyList<(int Pct, bool Stalled, bool Spun)> lowAttempts)
	{
		if (lowAttempts.Count == 0)
		{
			return (Low: 0, StallStepUps: 0, Spun: false);
		}
		int num = 0;
		int num2 = -1;
		for (int i = 0; i < lowAttempts.Count; i++)
		{
			if (lowAttempts[i].Stalled)
			{
				num++;
				num2 = i;
			}
		}
		if (num == 0)
		{
			return (Low: lowAttempts[0].Pct, StallStepUps: 0, Spun: lowAttempts[0].Spun);
		}
		if (num2 + 1 >= lowAttempts.Count)
		{
			return (Low: lowAttempts[num2].Pct, StallStepUps: num, Spun: false);
		}
		return (Low: lowAttempts[num2 + 1].Pct, StallStepUps: num, Spun: lowAttempts[num2 + 1].Spun);
	}

	internal static double FanTol(double level, double pts)
	{
		return Math.Max(pts, Math.Abs(level) * pts / 100.0);
	}

	internal static double FanPerPin(int lowPin, double? lowSensor, int highPin, double? highSensor)
	{
		if (!PinMapUsable(lowPin, lowSensor, highPin, highSensor))
		{
			return 1.0;
		}
		return (highSensor.Value - lowSensor.Value) / (double)(highPin - lowPin);
	}

	internal static bool CardAloneSettled(IReadOnlyList<(long AtMs, double TempC, double? FanPct)> samples, long nowMs, double fanPerPin)
	{
		if (samples.Count != 0 && samples[samples.Count - 1].AtMs - samples[0].AtMs >= 30000)
		{
			long num = nowMs - 30000;
			double num2 = 0.0;
			double num3 = 0.0;
			double num4 = 0.0;
			double num5 = 0.0;
			int num6 = 0;
			double num7 = double.MaxValue;
			double num8 = double.MinValue;
			int num9 = 0;
			foreach (var (num10, num11, num12) in samples)
			{
				if (num10 >= num && num10 <= nowMs)
				{
					double num13 = (double)num10 / 1000.0;
					num2 += num13;
					num3 += num11;
					num4 += num13 * num13;
					num5 += num13 * num11;
					num6++;
					if (num12.HasValue)
					{
						double valueOrDefault = num12.GetValueOrDefault();
						num7 = Math.Min(num7, valueOrDefault);
						num8 = Math.Max(num8, valueOrDefault);
						num9++;
					}
				}
			}
			if (num6 < 10)
			{
				return false;
			}
			double num14 = (double)num6 * num4 - num2 * num2;
			if (Math.Abs(num14) < 1E-09)
			{
				return false;
			}
			if (Math.Abs(((double)num6 * num5 - num2 * num3) / num14) > 0.01)
			{
				return false;
			}
			if (num9 >= 5)
			{
				return num8 - num7 <= 2.0 * fanPerPin;
			}
			return true;
		}
		return false;
	}

	internal static double PinFromSensor(double sensorPct, int lowPin, double? lowSensor, int highPin, double? highSensor)
	{
		if (!PinMapUsable(lowPin, lowSensor, highPin, highSensor))
		{
			return sensorPct;
		}
		return Math.Clamp((double)lowPin + (sensorPct - lowSensor.Value) * (double)(highPin - lowPin) / (highSensor.Value - lowSensor.Value), 0.0, 100.0);
	}

	internal static bool PinMapUsable(int lowPin, double? lowSensor, int highPin, double? highSensor)
	{
		if (lowSensor.HasValue)
		{
			double valueOrDefault = lowSensor.GetValueOrDefault();
			if (highSensor.HasValue)
			{
				double valueOrDefault2 = highSensor.GetValueOrDefault();
				if (highPin > lowPin)
				{
					return valueOrDefault2 - valueOrDefault >= FanTol(valueOrDefault2, 10.0);
				}
			}
		}
		return false;
	}

	internal static CardAlone? CardAloneFromTrace(IReadOnlyList<(long AtMs, double TempC, double? FanPct)> trace, bool released, bool settled, bool amd, int lowPct, double? lowSensor, int highPct, double? highSensor, double tLowC, double slopeCPerPct, double t100C, double lineAtOwnFan25C, double idleC)
	{
		return CardAloneEval(trace, released, settled, amd, lowPct, lowSensor, highPct, highSensor, tLowC, slopeCPerPct, t100C, lineAtOwnFan25C, idleC).Value;
	}

	internal static (CardAlone? Value, string Why) CardAloneEval(IReadOnlyList<(long AtMs, double TempC, double? FanPct)> trace, bool released, bool settled, bool amd, int lowPct, double? lowSensor, int highPct, double? highSensor, double tLowC, double slopeCPerPct, double t100C, double lineAtOwnFan25C, double idleC)
	{
		if (!released)
		{
			return (Value: null, Why: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eqS());
		}
		DefaultInterpolatedStringHandler handler;
		if (trace.Count != 0 && trace[trace.Count - 1].AtMs - trace[0].AtMs >= 30000)
		{
			if (slopeCPerPct > -0.05)
			{
				return (Value: null, Why: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eqT());
			}
			bool flag = PinMapUsable(lowPct, lowSensor, highPct, highSensor);
			if (amd && !flag)
			{
				return (Value: null, Why: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eqt());
			}
			long item = trace[trace.Count - 1].AtMs;
			double num = 0.0;
			double num2 = 0.0;
			double num3 = 0.0;
			int num4 = 0;
			int num5 = 0;
			int num6 = 0;
			foreach (var (num7, num8, num9) in trace)
			{
				if (num7 >= item - 10000)
				{
					num += num8;
					num4++;
					if (num9.HasValue)
					{
						double valueOrDefault = num9.GetValueOrDefault();
						if (valueOrDefault > 0.0)
						{
							num2 += valueOrDefault;
							num5++;
						}
					}
				}
				else if (num7 >= item - 20000 && num9.HasValue)
				{
					double valueOrDefault2 = num9.GetValueOrDefault();
					if (valueOrDefault2 > 0.0)
					{
						num3 += valueOrDefault2;
						num6++;
					}
				}
			}
			if (num4 == 0 || num5 == 0)
			{
				return (Value: null, Why: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eqU());
			}
			if (!settled && num6 > 0 && num3 / (double)num6 - num2 / (double)num5 >= 3.0 * FanPerPin(lowPct, lowSensor, highPct, highSensor))
			{
				handler = new DefaultInterpolatedStringHandler(46, 2);
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.equ());
				handler.AppendFormatted(num3 / (double)num6, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vx());
				handler.AppendFormatted(num2 / (double)num5, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
				return (Value: null, Why: handler.ToStringAndClear());
			}
			double num10 = Math.Clamp(flag ? PinFromSensor(num2 / (double)num5, lowPct, lowSensor, highPct, highSensor) : (num2 / (double)num5), 1.0, 100.0);
			double num11 = tLowC + slopeCPerPct * (num10 - (double)lowPct);
			double num12 = (settled ? (num / (double)num4) : num11);
			if (OffLine(num12))
			{
				handler = new DefaultInterpolatedStringHandler(60, 2);
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eqV());
				handler.AppendFormatted(num12, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ui());
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eqv());
				handler.AppendFormatted(num10, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eqW());
				return (Value: null, Why: handler.ToStringAndClear());
			}
			string item2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
			if (settled && num12 < num11 - 1.5)
			{
				IFormatProvider invariantCulture = CultureInfo.InvariantCulture;
				handler = new DefaultInterpolatedStringHandler(177, 3, invariantCulture);
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eqw());
				handler.AppendFormatted(num11 - num12, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ui());
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eqX());
				handler.AppendFormatted(num12, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ui());
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eqv());
				handler.AppendFormatted(num10, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ui());
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eqx());
				item2 = string.Create(invariantCulture, ref handler);
				settled = false;
				num12 = num11;
				if (OffLine(num12))
				{
					handler = new DefaultInterpolatedStringHandler(60, 2);
					handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eqV());
					handler.AppendFormatted(num12, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ui());
					handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eqv());
					handler.AppendFormatted(num10, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
					handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eqW());
					return (Value: null, Why: handler.ToStringAndClear());
				}
			}
			if (num12 < idleC + 6.0)
			{
				return (Value: null, Why: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eqY());
			}
			return (Value: new CardAlone(Math.Round(num12, 1), Math.Round(num10, 1), settled), Why: item2);
		}
		handler = new DefaultInterpolatedStringHandler(15, 1);
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BLn());
		long value = ((trace.Count > 1) ? ((trace[trace.Count - 1].AtMs - trace[0].AtMs) / 1000) : 0);
		handler.AppendFormatted(value);
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eqs());
		return (Value: null, Why: handler.ToStringAndClear());
		bool OffLine(double t)
		{
			if (!(t < t100C - 0.05))
			{
				return t > Math.Max(t100C, lineAtOwnFan25C + 1.0) + 0.05;
			}
			return true;
		}
	}

	internal static string Recommend(bool slopeTrusted, double loadC, bool hotJunction = false)
	{
		if (!(loadC >= 83.0) && !(!slopeTrusted && hotJunction))
		{
			if (slopeTrusted)
			{
				if (!(loadC < 70.0))
				{
					return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHU();
				}
				return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHt();
			}
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHU();
		}
		return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHu();
	}

	internal static string RivalTunerHeadline(string who)
	{
		return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eqy() + who + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eqZ();
	}

	internal static string UserHeadline(AbortKind kind)
	{
		return kind switch
		{
			AbortKind.DriverRefused => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eqz(), 
			AbortKind.CardTooHot => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eRA(), 
			AbortKind.HotEvenAtHighFan => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eRa(), 
			AbortKind.HotspotAtLimit => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eRB(), 
			AbortKind.FanAlreadyMaxed => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eRb(), 
			AbortKind.NoSteadyTemp => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eRC(), 
			AbortKind.SensorDropped => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eRc(), 
			AbortKind.LoadDidNotLand => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eRD(), 
			AbortKind.FanStallsAtLowSpeed => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eRd(), 
			AbortKind.SensorUnreadable => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eRE(), 
			_ => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eRe(), 
		};
	}
}
