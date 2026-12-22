using System;
using System.Linq;
using System.Runtime.CompilerServices;
using ONYX.App.Engine;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Testing;

internal sealed class AmdTapePort : IGpuPort
{
	private readonly AmdTape _t;

	private LeverSet _levers = LeverSet.Stock;

	internal int RanOutOfTape { get; private set; }

	internal int LightsUnavailable { get; private set; }

	internal AmdTapePort(AmdTape t)
	{
		_t = t;
	}

	public LeverWrite Write(LeverSet want)
	{
		bool flag = want.AmdVoltCapMv == 0 || _t.Steps.Any((AmdTape.Step x) => x.Mv == want.AmdVoltCapMv);
		if (want.CoreOffsetKhz != 0 && _t.FieldCapMv != 0 && want.AmdVoltCapMv != _t.FieldCapMv)
		{
			RanOutOfTape++;
			LeverSet levers = _levers;
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(32, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FZk());
			defaultInterpolatedStringHandler.AppendFormatted(_t.FieldCapMv);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FZL());
			defaultInterpolatedStringHandler.AppendFormatted(want.AmdVoltCapMv);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.adz());
			return LeverWrite.Refused(levers, defaultInterpolatedStringHandler.ToStringAndClear());
		}
		bool flag2 = want.CoreOffsetKhz == 0 || _t.CombSteps.Any(((int Mhz, double Score, double PctOfBase) x) => x.Mhz == want.CoreOffsetKhz / 1000) || _t.MaxCoolTries.Any(((int Attempt, int Delta, float ResultMhz) x) => x.Delta == want.CoreOffsetKhz / 1000);
		if (flag && flag2)
		{
			_levers = want;
			return new LeverWrite(LeverSeat.Seated, _levers, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FZl());
		}
		RanOutOfTape++;
		LeverSet levers2 = _levers;
		string why;
		if (flag)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(32, 1);
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FZM());
			defaultInterpolatedStringHandler2.AppendFormatted(want.CoreOffsetKhz / 1000);
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aeb());
			why = defaultInterpolatedStringHandler2.ToStringAndClear();
		}
		else
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler3 = new DefaultInterpolatedStringHandler(25, 1);
			defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FZm());
			defaultInterpolatedStringHandler3.AppendFormatted(want.AmdVoltCapMv);
			defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.adz());
			why = defaultInterpolatedStringHandler3.ToStringAndClear();
		}
		return LeverWrite.Refused(levers2, why);
	}

	private AmdTape.Gate? GateAt(LeverSet l)
	{
		int num = l.CoreOffsetKhz / 1000;
		string text;
		if (num < 0)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(8, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dug());
			defaultInterpolatedStringHandler.AppendFormatted(num);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aeb());
			text = defaultInterpolatedStringHandler.ToStringAndClear();
		}
		else
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(9, 1);
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BmR());
			defaultInterpolatedStringHandler2.AppendFormatted(num);
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aeb());
			text = defaultInterpolatedStringHandler2.ToStringAndClear();
		}
		string value = text;
		foreach (AmdTape.Gate gate in _t.Gates)
		{
			if (gate.Label.Contains(value, StringComparison.Ordinal))
			{
				return gate;
			}
		}
		return null;
	}

	public BenchObserved Bench(int seconds, bool sampled)
	{
		if (seconds >= 40 && _levers.CoreOffsetKhz != 0)
		{
			AmdTape.Gate? gate = GateAt(_levers);
			if (gate.HasValue)
			{
				AmdTape.Gate valueOrDefault = gate.GetValueOrDefault();
				return new BenchObserved(valueOrDefault.SoakScore, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), valueOrDefault.EdgeC, null, valueOrDefault.Watt, valueOrDefault.Mhz, valueOrDefault.Mv, valueOrDefault.Mv, null, 35, TimedOut: false, sampled);
			}
			RanOutOfTape++;
			return Missing(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FZN(), sampled);
		}
		if (_levers.CoreOffsetKhz != 0)
		{
			int cd = _levers.CoreOffsetKhz / 1000;
			(int, int, float) tuple = _t.MaxCoolTries.FirstOrDefault(((int Attempt, int Delta, float ResultMhz) x) => x.Delta == cd);
			if (cd < 0 && tuple.Item2 == cd)
			{
				return new BenchObserved(_t.StockScore, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), _t.StockTempC, null, _t.StockPowerW, tuple.Item3, _t.StockMv, _t.StockMv, null, 0, TimedOut: false, sampled);
			}
			(int, double, double) tuple2 = _t.CombSteps.FirstOrDefault(((int Mhz, double Score, double PctOfBase) x) => x.Mhz == cd);
			if (tuple2.Item1 != cd)
			{
				RanOutOfTape++;
				return Missing(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FZn(), sampled);
			}
			return new BenchObserved(tuple2.Item2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), null, null, null, null, null, null, null, 0, TimedOut: false, sampled);
		}
		int at = _levers.AmdVoltCapMv;
		if (at == 0)
		{
			return new BenchObserved(_t.StockScore, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), _t.StockTempC, null, _t.StockPowerW, null, _t.StockMv, _t.StockMv, null, 0, TimedOut: false, sampled);
		}
		AmdTape.Step step = _t.Steps.FirstOrDefault((AmdTape.Step x) => x.Mv == at);
		if (step.Mv != at)
		{
			RanOutOfTape++;
			return Missing(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FZO(), sampled);
		}
		return new BenchObserved(step.Score, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), step.TempC, null, step.PowerW, step.ClockMhz, step.MeasuredMv, step.MeasuredMv, null, 0, TimedOut: false, sampled);
	}

	public BenchObserved Burst(int seconds)
	{
		return Missing(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FZo(), sampled: false);
	}

	public BenchObserved Light(int seconds)
	{
		LightsUnavailable++;
		return Missing(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FZP(), sampled: false);
	}

	private static BenchObserved Missing(string detail, bool sampled)
	{
		string hash = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		bool sampled2 = sampled;
		MeasurementFailure failure = new MeasurementFailure(MeasurementFailureKind.CoverageUnavailable, 0, detail);
		return new BenchObserved(0.0, hash, null, null, null, null, null, null, null, 0, TimedOut: false, sampled2, null, null, null, null, null, null, null, PinBroken: false, null, 0, null, failure);
	}

	public bool CoolDown()
	{
		return true;
	}

	public void PinFan(int pct)
	{
	}

	public void ReleaseFan()
	{
	}

	public void RestoreStock()
	{
		_levers = LeverSet.Stock;
	}

	public void RecoverDriver()
	{
	}

	public void PreCool()
	{
	}

	public MemObserved MemBench(int seconds)
	{
		return new MemObserved(0.0, -1L, Ok: false);
	}

	public AbortReason ShouldAbort()
	{
		return AbortReason.None;
	}
}
