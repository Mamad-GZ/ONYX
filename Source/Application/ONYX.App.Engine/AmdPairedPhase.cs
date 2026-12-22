using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using ONYX.App.Services;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Engine;

internal static class AmdPairedPhase
{
	internal readonly record struct Setup(float LoadClockMhz, int DriverFloorDelta, int PowerFloorPct, double StockScore, float? StockPowerW, float? StockTempC, float? StockHotC, float? StockMv, int UvFloorMv, double PowerFloor, double TempFloor, int BenchSeconds, string Golden = "", bool Gate = true, EngineTuning? Tuning = null, int? UvFloorPowerPinMv = null, bool VoltageVeto = true)
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GZM());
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
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GZm());
			builder.Append(LoadClockMhz.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GZN());
			builder.Append(DriverFloorDelta.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gAS());
			builder.Append(PowerFloorPct.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GZn());
			builder.Append(StockScore.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GZO());
			builder.Append(StockPowerW.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GZo());
			builder.Append(StockTempC.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FZD());
			builder.Append(StockHotC.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FZE());
			builder.Append(StockMv.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gAs());
			builder.Append(UvFloorMv.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FZB());
			builder.Append(PowerFloor.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FZc());
			builder.Append(TempFloor.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gAT());
			builder.Append(BenchSeconds.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GZp());
			builder.Append((object?)Golden);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eQp());
			builder.Append(Gate.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GZQ());
			builder.Append(Tuning.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gAt());
			builder.Append(UvFloorPowerPinMv.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GZq());
			builder.Append(VoltageVeto.ToString());
			return true;
		}
	}

	internal enum Pin
	{
		None,
		Fmax,
		Power
	}

	internal readonly record struct Outcome(bool Accepted, Pin PinKind, int PinFmaxMhz, int PinPowerPct, int UvMv, double PerfPct, float? TempC, float? PowerW, float? Mv, float? HotC, float? FanPct, float? Mhz, double Score, bool Unstable, string Why, BenchObserved? Soak = null, IReadOnlyList<Point>? Curve = null)
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GmS());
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
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GZR());
			builder.Append(Accepted.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gAU());
			builder.Append(PinKind.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gAu());
			builder.Append(PinFmaxMhz.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gAV());
			builder.Append(PinPowerPct.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gAk());
			builder.Append(UvMv.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FZF());
			builder.Append(PerfPct.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FyW());
			builder.Append(TempC.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Mj());
			builder.Append(PowerW.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eRN());
			builder.Append(Mv.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eRP());
			builder.Append(HotC.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.esR());
			builder.Append(FanPct.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eRm());
			builder.Append(Mhz.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FyV());
			builder.Append(Score.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GZS());
			builder.Append(Unstable.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MO());
			builder.Append((object?)Why);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GZs());
			builder.Append(Soak.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gAv());
			builder.Append(Curve);
			return true;
		}
	}

	internal readonly record struct Point(int UvMv, double Score, double PerfPct, float? Watt, float? Mv, float? Mhz)
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fRG());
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
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gAW());
			builder.Append(UvMv.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FyV());
			builder.Append(Score.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FZF());
			builder.Append(PerfPct.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eRO());
			builder.Append(Watt.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eRN());
			builder.Append(Mv.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eRm());
			builder.Append(Mhz.ToString());
			return true;
		}
	}

	internal static int[] Ladder(int uvFloorMv)
	{
		if (uvFloorMv >= 0)
		{
			return Array.Empty<int>();
		}
		int[] array = new int[3] { -50, -75, -100 };
		List<int> list = new List<int>();
		int[] array2 = array;
		foreach (int num in array2)
		{
			if (num >= uvFloorMv)
			{
				list.Add(num);
			}
		}
		if (list.Count == 0)
		{
			list.Add(uvFloorMv);
		}
		if (uvFloorMv > array[^1] && !list.Contains(uvFloorMv))
		{
			list.Add(uvFloorMv);
		}
		return list.ToArray();
	}

	internal static bool PinHeld(float? measuredMhz, float stockLoadMhz)
	{
		if (measuredMhz.HasValue)
		{
			float valueOrDefault = measuredMhz.GetValueOrDefault();
			if (stockLoadMhz > 0f)
			{
				return valueOrDefault <= stockLoadMhz * 1.01f;
			}
		}
		return false;
	}

	internal static bool PowerPinHeld(float? measuredW, float? stockW, int pinPct)
	{
		if (pinPct < 0 && measuredW.HasValue)
		{
			float valueOrDefault = measuredW.GetValueOrDefault();
			if (stockW.HasValue)
			{
				float valueOrDefault2 = stockW.GetValueOrDefault();
				if (valueOrDefault2 > 0f)
				{
					return valueOrDefault <= valueOrDefault2 * (1f + (float)pinPct / 100f) * 1.02f;
				}
			}
		}
		return false;
	}

	internal static int SoftPowerPin(int powerFloorPct)
	{
		if (powerFloorPct >= 0)
		{
			return 0;
		}
		return Math.Max(powerFloorPct, -10);
	}

	internal static bool Held(Pin kind, BenchObserved o, Setup s, int pinPowerPct, TuneEngine.Mutation mut)
	{
		return kind switch
		{
			Pin.Fmax => PinHeld(o.Mhz, s.LoadClockMhz), 
			Pin.Power => mut.HasFlag(TuneEngine.Mutation.AmdPairedPowerPinByClock) ? PinHeld(o.Mhz, s.LoadClockMhz) : PowerPinHeld(o.Watt, s.StockPowerW, pinPowerPct), 
			_ => false, 
		};
	}

	internal static bool StillMoving(float? prevMv, float? nowMv, double quantum)
	{
		if (prevMv.HasValue)
		{
			float valueOrDefault = prevMv.GetValueOrDefault();
			if (nowMv.HasValue)
			{
				float valueOrDefault2 = nowMv.GetValueOrDefault();
				return (double)Math.Abs(valueOrDefault - valueOrDefault2) > Math.Max(quantum, 2.0);
			}
		}
		return true;
	}

	public static IEnumerable<TuneIntent> Run(TuneCtx ctx, Setup s, TuneEngine.Mutation mut = TuneEngine.Mutation.None)
	{
		EngineTuning tuneAll = s.Tuning ?? EngineTuning.Builtin;
		AmdCoolJudge.Stock stock = new AmdCoolJudge.Stock(s.StockScore, s.StockPowerW, s.StockTempC, s.StockHotC, s.StockMv);
		bool veto = s.VoltageVeto && !mut.HasFlag(TuneEngine.Mutation.AmdCoolIgnoresVoltageVeto);
		AmdCoolJudge.Floors floors = new AmdCoolJudge.Floors(s.PowerFloor, s.TempFloor, tuneAll.Amd.ClockCoolPerfFloorPct);
		int[] ladderFmax = Ladder(s.UvFloorMv);
		int[] ladderPower = Ladder(s.UvFloorPowerPinMv ?? s.UvFloorMv);
		if ((ladderFmax.Length == 0 && ladderPower.Length == 0) || s.LoadClockMhz <= 0f)
		{
			ctx.AmdPaired = new Outcome(Accepted: false, Pin.None, 0, 0, 0, 0.0, null, null, null, null, null, null, 0.0, Unstable: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gAw());
			yield return new TuneIntent.ClosePhase(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bOE(), 0, Degenerate: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bBB());
			yield break;
		}
		yield return new TuneIntent.Say(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gAX(), 4);
		Pin pin = Pin.None;
		int pinFmax = 0;
		int pinPower = 0;
		int attempts = 0;
		BenchObserved firstStep = default(BenchObserved);
		int num = SoftPowerPin(s.PowerFloorPct);
		List<(Pin, int, int)> list = new List<(Pin, int, int)>();
		if (s.DriverFloorDelta < 0 && ladderFmax.Length != 0)
		{
			list.Add((Pin.Fmax, s.DriverFloorDelta, 0));
		}
		if (num < 0 && ladderPower.Length != 0)
		{
			list.Add((Pin.Power, 0, num));
		}
		int[] ladder = ladderFmax;
		foreach (var c in list)
		{
			attempts++;
			ladder = ((c.Item1 == Pin.Fmax) ? ladderFmax : ladderPower);
			int probeUv = ladder[0];
			string text;
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler;
			if (c.Item1 != Pin.Fmax)
			{
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(7, 1);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DuH());
				defaultInterpolatedStringHandler.AppendFormatted(c.Item3);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BUR());
				text = defaultInterpolatedStringHandler.ToStringAndClear();
			}
			else
			{
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(8, 1);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dug());
				defaultInterpolatedStringHandler.AppendFormatted(c.Item2);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aeb());
				text = defaultInterpolatedStringHandler.ToStringAndClear();
			}
			string label = text;
			LeverSet want = Levers(c.Item2, c.Item3, probeUv);
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(17, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gAx());
			defaultInterpolatedStringHandler.AppendFormatted(label);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gAY());
			defaultInterpolatedStringHandler.AppendFormatted(probeUv);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.adz());
			yield return new TuneIntent.SetLevers(want, defaultInterpolatedStringHandler.ToStringAndClear());
			if (!ctx.LeversSeated)
			{
				continue;
			}
			yield return new TuneIntent.Bench(s.BenchSeconds, Sampled: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gAy() + label + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gAZ());
			BenchObserved bench = ctx.Bench;
			if (bench.Died || bench.Score <= 0.0)
			{
				if (c.Item1 == Pin.Power && ClockScanRules.WasHang(bench.Score, bench.Hash == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZx()))
				{
					yield return new TuneIntent.RememberCrash(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dIV(), probeUv, 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gAz());
				}
			}
			else if (Held(c.Item1, bench, s, c.Item3, mut))
			{
				pin = c.Item1;
				pinFmax = c.Item2;
				pinPower = c.Item3;
				firstStep = bench;
				break;
			}
		}
		if (pin == Pin.None)
		{
			ctx.AmdPaired = new Outcome(Accepted: false, Pin.None, 0, 0, 0, 0.0, null, null, null, null, null, null, 0.0, Unstable: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gaA());
			yield return new TuneIntent.ClosePhase(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bOE(), attempts, Degenerate: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gaa());
			yield break;
		}
		floors = floors with
		{
			PerfPct = GpuTuneService.AmdCoolPerfFloorPct((pin == Pin.Power) ? pinPower : 0, tuneAll)
		};
		List<Point> curve = new List<Point>();
		int bestUv = 0;
		BenchObserved best = default(BenchObserved);
		float? prevMv = null;
		bool reuse = true;
		int[] array = ladder;
		foreach (int uv in array)
		{
			string braked = ctx.Braked;
			if (braked != null)
			{
				ctx.AmdPaired = new Outcome(Accepted: false, pin, pinFmax, pinPower, 0, 0.0, null, null, null, null, null, null, 0.0, Unstable: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GZw() + braked, null, curve);
				yield return new TuneIntent.ClosePhase(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bOE(), attempts, Degenerate: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cvr());
				yield break;
			}
			BenchObserved benchObserved;
			if (reuse)
			{
				benchObserved = firstStep;
				reuse = false;
			}
			else
			{
				attempts++;
				LeverSet want2 = Levers(pinFmax, pinPower, uv);
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(21, 1);
				defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gAx());
				defaultInterpolatedStringHandler2.AppendFormatted(uv);
				defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gaB());
				yield return new TuneIntent.SetLevers(want2, defaultInterpolatedStringHandler2.ToStringAndClear());
				if (!ctx.LeversSeated)
				{
					break;
				}
				int benchSeconds = s.BenchSeconds;
				defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(9, 1);
				defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bnm());
				defaultInterpolatedStringHandler2.AppendFormatted(uv);
				defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.adz());
				yield return new TuneIntent.Bench(benchSeconds, Sampled: true, defaultInterpolatedStringHandler2.ToStringAndClear());
				benchObserved = ctx.Bench;
			}
			if (benchObserved.Died || benchObserved.Score <= 0.0)
			{
				if (pin == Pin.Power && ClockScanRules.WasHang(benchObserved.Score, benchObserved.Hash == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZx()))
				{
					yield return new TuneIntent.RememberCrash(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dIV(), uv, 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gAz());
				}
				break;
			}
			if (!Held(pin, benchObserved, s, pinPower, mut))
			{
				break;
			}
			float? num2 = benchObserved.Mv ?? benchObserved.PeakMv;
			double perfPct = ((s.StockScore > 0.0) ? (benchObserved.Score / s.StockScore * 100.0) : 0.0);
			curve.Add(new Point(uv, benchObserved.Score, perfPct, benchObserved.Watt, num2, benchObserved.Mhz));
			if (AmdCoolJudge.Accepts(AmdCoolJudge.Of(benchObserved, stock, floors, veto)))
			{
				bestUv = uv;
				best = benchObserved;
			}
			if (!StillMoving(prevMv, num2, tuneAll.Amd.CombPlateauSteps))
			{
				break;
			}
			prevMv = num2;
		}
		if (bestUv == 0)
		{
			string why = ((curve.Count == 0) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gaC() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gab());
			ctx.AmdPaired = new Outcome(Accepted: false, pin, pinFmax, pinPower, 0, 0.0, null, null, null, null, null, null, 0.0, Unstable: false, why, null, curve);
			yield return new TuneIntent.ClosePhase(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bOE(), attempts, Degenerate: true, why);
			yield break;
		}
		BenchObserved final = best;
		AmdClockCoolPhase.Judge i = AmdCoolJudge.Of(best, stock, floors, veto);
		if (s.Gate && !mut.HasFlag(TuneEngine.Mutation.AmdCoolNoGate))
		{
			LeverSet levers = Levers(pinFmax, pinPower, bestUv);
			double floorScore = HardGateFloor.Cooling(s.StockScore, tuneAll.Gate);
			string golden = s.Golden;
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler3 = new DefaultInterpolatedStringHandler(17, 2);
			defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gac());
			defaultInterpolatedStringHandler3.AppendFormatted(bestUv);
			defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gaD());
			string value;
			if (pin != Pin.Fmax)
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler4 = new DefaultInterpolatedStringHandler(7, 1);
				defaultInterpolatedStringHandler4.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DuH());
				defaultInterpolatedStringHandler4.AppendFormatted(pinPower);
				defaultInterpolatedStringHandler4.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BUR());
				value = defaultInterpolatedStringHandler4.ToStringAndClear();
			}
			else
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler5 = new DefaultInterpolatedStringHandler(8, 1);
				defaultInterpolatedStringHandler5.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dug());
				defaultInterpolatedStringHandler5.AppendFormatted(pinFmax);
				defaultInterpolatedStringHandler5.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aeb());
				value = defaultInterpolatedStringHandler5.ToStringAndClear();
			}
			defaultInterpolatedStringHandler3.AppendFormatted(value);
			yield return new TuneIntent.HardGate(levers, floorScore, golden, defaultInterpolatedStringHandler3.ToStringAndClear());
			TuneObs.Gate g = ctx.Gate;
			if (!g.Ok)
			{
				string label = (g.LeverNotSeated ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GZz() : (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GZZ() + g.Why + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh()));
				if (g.Died && !g.Stalled && pin == Pin.Power)
				{
					yield return new TuneIntent.RememberCrash(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dIV(), bestUv, 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gad());
				}
				ctx.AmdPaired = new Outcome(Accepted: false, pin, pinFmax, pinPower, bestUv, i.PerfPct, best.EdgeC, best.Watt, best.Mv ?? best.PeakMv, best.PeakHotC, best.FanPct, best.Mhz, best.Score, g.Died, label, null, curve);
				yield return new TuneIntent.ClosePhase(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bOE(), attempts, Degenerate: true, label);
				yield break;
			}
			if (!mut.HasFlag(TuneEngine.Mutation.AmdCoolVerdictFromProbe))
			{
				final = g.Soak;
				AmdClockCoolPhase.Judge judge = AmdCoolJudge.Of(final, stock, floors, veto);
				bool flag = Held(pin, final, s, pinPower, mut);
				if (!AmdCoolJudge.Accepts(judge) || !flag)
				{
					string text2;
					if (!flag)
					{
						if (pin != Pin.Power)
						{
							text2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gaE();
						}
						else
						{
							defaultInterpolatedStringHandler3 = new DefaultInterpolatedStringHandler(79, 3);
							defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gae());
							defaultInterpolatedStringHandler3.AppendFormatted(final.Watt, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
							defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gaF());
							defaultInterpolatedStringHandler3.AppendFormatted(s.StockPowerW, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
							defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FPr());
							defaultInterpolatedStringHandler3.AppendFormatted(pinPower);
							defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZA());
							text2 = defaultInterpolatedStringHandler3.ToStringAndClear();
						}
					}
					else
					{
						text2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GzA() + AmdCoolJudge.NotOffered(bad: false, leverSet: true, judge, floors.PerfPct, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gaf());
					}
					string why2 = text2;
					ctx.AmdPaired = new Outcome(Accepted: false, pin, pinFmax, pinPower, bestUv, judge.PerfPct, final.EdgeC, final.Watt, final.Mv ?? final.PeakMv, final.PeakHotC, final.FanPct, final.Mhz, final.Score, Unstable: false, why2, final, curve);
					yield return new TuneIntent.ClosePhase(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bOE(), attempts, Degenerate: true, why2);
					yield break;
				}
				i = judge;
			}
		}
		ctx.AmdPaired = new Outcome(Accepted: true, pin, pinFmax, pinPower, bestUv, i.PerfPct, final.EdgeC, final.Watt, final.Mv ?? final.PeakMv, final.PeakHotC, final.FanPct, final.Mhz, final.Score, Unstable: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BkU(), final, curve);
		yield return new TuneIntent.ClosePhase(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bOE(), attempts, Degenerate: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BkV());
		static LeverSet Levers(int fmaxMhz, int powerPct, int uvMv)
		{
			return new LeverSet(fmaxMhz * 1000, 0, 0, 0, uvMv, powerPct);
		}
	}
}
