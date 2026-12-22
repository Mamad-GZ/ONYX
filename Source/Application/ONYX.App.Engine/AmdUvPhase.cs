using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using ONYX.App.Services;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Engine;

internal static class AmdUvPhase
{
	internal readonly record struct Setup(int FloorMv, int StepMv, double StockScore, double UnstableRatio, int Level, float? StockMv = null, float? StockClockMhz = null, double MvFloor = 0.0, float? StockWatt = null, double PowerFloorW = 0.0, double ScoreGainFactor = double.NaN)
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
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gBN());
			builder.Append(FloorMv.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gBn());
			builder.Append(StepMv.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GZn());
			builder.Append(StockScore.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gbe());
			builder.Append(UnstableRatio.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GAB());
			builder.Append(Level.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FZE());
			builder.Append(StockMv.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gBO());
			builder.Append(StockClockMhz.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eTb());
			builder.Append(MvFloor.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gBo());
			builder.Append(StockWatt.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GaX());
			builder.Append(PowerFloorW.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GaS());
			builder.Append(ScoreGainFactor.ToString());
			return true;
		}
	}

	internal enum Stop
	{
		OurCap,
		Instability,
		MechanismFloor,
		BoughtClock,
		Crash,
		LeverInverted
	}

	internal readonly record struct Point(int Mv, double Score, float? MeasuredMv, float? EdgeC = null, float? Watt = null, float? Mhz = null)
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
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fyu());
			builder.Append(Mv.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FyV());
			builder.Append(Score.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FyX());
			builder.Append(MeasuredMv.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eRo());
			builder.Append(EdgeC.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eRO());
			builder.Append(Watt.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eRm());
			builder.Append(Mhz.ToString());
			return true;
		}
	}

	internal readonly record struct Outcome(int LastGoodMv, int CapMv, int MarginMv, Stop Why, int StepsWalked, bool LeverDead = false, IReadOnlyList<Point>? Curve = null, bool BoughtClock = false)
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
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gBP());
			builder.Append(LastGoodMv.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gBp());
			builder.Append(CapMv.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gBQ());
			builder.Append(MarginMv.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MO());
			builder.Append(Why.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GzG());
			builder.Append(StepsWalked.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gBB());
			builder.Append(LeverDead.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gAv());
			builder.Append(Curve);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gBq());
			builder.Append(BoughtClock.ToString());
			return true;
		}
	}

	internal static Point? MeasuredPoint(IReadOnlyList<Point>? curve, int mv)
	{
		if (curve == null)
		{
			return null;
		}
		foreach (Point item in curve)
		{
			if (item.Mv == mv)
			{
				return item;
			}
		}
		return null;
	}

	internal static float? MeasuredAt(IReadOnlyList<Point>? curve, int mv)
	{
		if (curve == null)
		{
			return null;
		}
		foreach (Point item in curve)
		{
			if (item.Mv == mv)
			{
				return item.MeasuredMv;
			}
		}
		return null;
	}

	internal static bool IsPlateauTransition(double previousMv, double currentMv, double previousWatt, double currentWatt, double previousScore, double currentScore, double mvFloor, double powerFloor, double scoreGainFactor)
	{
		if (!double.IsFinite(previousMv) || !double.IsFinite(currentMv) || !double.IsFinite(previousWatt) || !double.IsFinite(currentWatt) || !double.IsFinite(previousScore) || !double.IsFinite(currentScore) || previousMv <= 0.0 || currentMv <= 0.0 || previousWatt <= 0.0 || currentWatt <= 0.0 || previousScore <= 0.0 || currentScore <= 0.0)
		{
			return false;
		}
		if (!double.IsFinite(mvFloor) || !double.IsFinite(powerFloor) || !double.IsFinite(scoreGainFactor) || mvFloor <= 0.0 || powerFloor <= 0.0 || scoreGainFactor <= 1.0)
		{
			return false;
		}
		bool flag = previousMv - currentMv >= mvFloor;
		bool flag2 = previousWatt - currentWatt >= powerFloor;
		double num = previousScore * scoreGainFactor;
		if (!double.IsFinite(num))
		{
			return false;
		}
		bool flag3 = currentScore > num;
		if (!flag && !flag2)
		{
			return !flag3;
		}
		return false;
	}

	internal static string Wire(Stop s)
	{
		return s switch
		{
			Stop.OurCap => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CQu(), 
			Stop.Instability => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.epT(), 
			Stop.MechanismFloor => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.adU(), 
			Stop.BoughtClock => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ept(), 
			Stop.LeverInverted => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BPi(), 
			_ => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CEz(), 
		};
	}

	public static IEnumerable<TuneIntent> Run(TuneCtx ctx, Setup s, TuneEngine.Mutation mut = TuneEngine.Mutation.None)
	{
		yield return new TuneIntent.Say(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gBR(), 3);
		int lastGood = 0;
		int walked = 0;
		Stop stop = Stop.OurCap;
		bool leverDead = false;
		List<Point> curve = new List<Point>();
		int flat = 0;
		Point? previous = null;
		yield return new TuneIntent.PlanSweep(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bOd(), -s.StepMv, s.FloorMv, s.StepMv);
		Point point;
		for (int mv = -s.StepMv; mv >= s.FloorMv; previous = point, lastGood = mv, mv -= s.StepMv, walked++)
		{
			LeverSet want = new LeverSet(0, 0, 0, 0, mv, 0);
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(5, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dhy());
			defaultInterpolatedStringHandler.AppendFormatted(mv);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.adz());
			yield return new TuneIntent.SetLevers(want, defaultInterpolatedStringHandler.ToStringAndClear());
			if (!ctx.LeversSeated)
			{
				stop = Stop.OurCap;
				break;
			}
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(5, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dhy());
			defaultInterpolatedStringHandler.AppendFormatted(mv);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.adz());
			yield return new TuneIntent.Bench(10, Sampled: true, defaultInterpolatedStringHandler.ToStringAndClear());
			BenchObserved bench = ctx.Bench;
			float? num = bench.Mv ?? bench.PeakMv;
			point = new Point(mv, bench.Score, num, bench.EdgeC, bench.Watt, bench.Mhz);
			curve.Add(point);
			if (!double.IsFinite(bench.Score))
			{
				stop = Stop.OurCap;
				break;
			}
			if (bench.Died || bench.Score <= 0.0)
			{
				stop = Stop.Crash;
				if (ClockScanRules.WasHang(bench.Score, bench.Hash == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZx()))
				{
					yield return new TuneIntent.RememberCrash(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bOd(), mv, 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gzp());
				}
				break;
			}
			if (mv == -s.StepMv && !mut.HasFlag(TuneEngine.Mutation.AmdUvIgnoresInvertedLever) && GpuTuneService.VoltageLeverInverted(s.StockMv, num, s.StockClockMhz, bench.Mhz, s.MvFloor, out var _))
			{
				leverDead = true;
				stop = Stop.LeverInverted;
				yield return new TuneIntent.Say(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gBr(), 3);
				break;
			}
			if (bench.Score < s.StockScore * s.UnstableRatio)
			{
				stop = Stop.Instability;
				break;
			}
			if (previous.HasValue)
			{
				Point valueOrDefault = previous.GetValueOrDefault();
				if (IsPlateauTransition(((double?)valueOrDefault.MeasuredMv).GetValueOrDefault(double.NaN), ((double?)num).GetValueOrDefault(double.NaN), ((double?)valueOrDefault.Watt).GetValueOrDefault(double.NaN), ((double?)bench.Watt).GetValueOrDefault(double.NaN), valueOrDefault.Score, bench.Score, s.MvFloor, s.PowerFloorW, s.ScoreGainFactor))
				{
					int num2 = flat + 1;
					flat = num2;
					if (num2 >= 2)
					{
						lastGood = mv;
						stop = Stop.MechanismFloor;
						break;
					}
					continue;
				}
			}
			flat = 0;
		}
		Point? point2 = ((lastGood != 0) ? MeasuredPoint(curve, lastGood) : null);
		bool boughtClock = false;
		if (!mut.HasFlag(TuneEngine.Mutation.AmdUvIgnoresBoughtClock) && point2.HasValue)
		{
			Point valueOrDefault2 = point2.GetValueOrDefault();
			if (GpuTuneService.VoltageLeverBoughtClock(s.StockWatt, valueOrDefault2.Watt, s.StockClockMhz, valueOrDefault2.Mhz, s.PowerFloorW))
			{
				boughtClock = true;
				stop = Stop.BoughtClock;
				yield return new TuneIntent.Say(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gBS(), 3);
			}
		}
		int level = (boughtClock ? Math.Min((s.Level <= 0) ? 1 : s.Level, 1) : s.Level);
		var (capMv, marginMv) = GpuTuneService.AmdUvCapFor(lastGood, stop == Stop.MechanismFloor, s.StepMv, level);
		if (leverDead)
		{
			capMv = 0;
			marginMv = 0;
		}
		yield return new TuneIntent.SetLevers(new LeverSet(0, 0, 0, 0, lastGood, 0), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		ctx.AmdUv = new Outcome(lastGood, capMv, marginMv, stop, walked, leverDead, curve, boughtClock);
		yield return new TuneIntent.ClosePhase(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bOd(), walked, lastGood == 0, Wire(stop));
	}
}
