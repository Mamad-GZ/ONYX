using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.CompilerServices;
using ONYX.App.Services;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Engine;

internal sealed class JournallingPort : IGpuPort
{
	private readonly IGpuPort _inner;

	private readonly RunJournal _j;

	private LeverSet _last = LeverSet.Stock;

	private int _lastRequestedMemKhz;

	private int? _lastSeatedMemKhz;

	private string _lastMemoryLevers = LeverSet.Stock.Brief();

	private string _why = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();

	internal const string LightPrefix = "light · ";

	internal JournallingPort(IGpuPort inner, RunJournal journal)
	{
		_inner = inner;
		_j = journal;
	}

	public LeverWrite Write(LeverSet want)
	{
		_lastRequestedMemKhz = want.MemOffsetKhz;
		_lastMemoryLevers = want.Brief();
		LeverWrite result = _inner.Write(want);
		_lastSeatedMemKhz = ((result.Seat == LeverSeat.Seated) ? new int?(result.Actual.MemOffsetKhz) : null);
		if (result.Seat != 0)
		{
			_last = result.Actual;
		}
		RunJournal j = _j;
		string intent = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CYN() + want.Brief() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cY();
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(2, 2);
		defaultInterpolatedStringHandler.AppendFormatted(result.Seat);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cz());
		defaultInterpolatedStringHandler.AppendFormatted(result.Why);
		j.Step(intent, defaultInterpolatedStringHandler.ToStringAndClear(), result.AmdShapeReadBack, result.AmdClockCeilingMhz, result.AmdClockToleranceMhz, new int[6]
		{
			result.Actual.CoreOffsetKhz,
			result.Actual.ClockLockMhz,
			result.Actual.MemOffsetKhz,
			result.Actual.PowerCapPcm,
			result.Actual.AmdVoltCapMv,
			result.Actual.AmdPowerPct
		});
		return result;
	}

	public void Label(string why)
	{
		_why = why;
		_inner.Label(why);
	}

	public BenchObserved Bench(int seconds, bool sampled)
	{
		BenchObserved result = _inner.Bench(seconds, sampled);
		RunJournal j = _j;
		string why;
		if (_why.Length <= 0)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(14, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gdV());
			defaultInterpolatedStringHandler.AppendFormatted(seconds);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bV());
			why = defaultInterpolatedStringHandler.ToStringAndClear();
		}
		else
		{
			why = _why;
		}
		j.Bench(why, seconds, sampled, result.Hz, result.Score, result.Hash, _last.CoreOffsetKhz, _last.ClockLockMhz, result.TimedOut, !result.Failure.Present && result.Score <= 0.0 && !result.TimedOut, result.Failure.IsCancelled, new Dictionary<string, object>
		{
			[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bYX()] = result.Mv,
			[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dNN()] = result.PeakMv,
			[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bt()] = result.Watt,
			[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dNP()] = result.Mhz,
			[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dNq()] = result.EdgeC,
			[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gdv()] = result.HotC,
			[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dNs()] = result.FanPct,
			[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bIY()] = result.Samples,
			[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dNr()] = result.MaxEdgeC,
			[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dNS()] = result.MaxHotC,
			[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dNn()] = result.MvStep,
			[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dNR()] = result.EdgeStep,
			[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dNo()] = result.WStep,
			[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dNm()] = result.MvIqr,
			[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dNO()] = result.WIqr,
			[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CXT()] = result.MemC,
			[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gdW()] = result.InLoadMhz,
			[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dNp()] = result.InLoadClockUpperMhz,
			[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dNQ()] = result.InLoadClockStepMhz
		}, result.Failure, result.WorkerExitCode);
		return result;
	}

	public BenchObserved Burst(int seconds)
	{
		BenchObserved result = _inner.Burst(seconds);
		_j.Bench(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dNz() + ((_why.Length > 0) ? _why : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gdw()), seconds, sampled: false, 0, result.Score, result.Hash, _last.CoreOffsetKhz, _last.ClockLockMhz, result.TimedOut, !result.Failure.Present && result.Score <= 0.0 && !result.TimedOut, result.Failure.IsCancelled, new Dictionary<string, object>(), result.Failure, result.WorkerExitCode);
		return result;
	}

	public BenchObserved Light(int seconds)
	{
		BenchObserved result = _inner.Light(seconds);
		_j.Bench(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cFf() + ((_why.Length > 0) ? _why : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gdw()), seconds, sampled: true, result.Hz, result.Score, result.Hash, _last.CoreOffsetKhz, _last.ClockLockMhz, result.TimedOut, !result.Failure.Present && result.Score <= 0.0 && !result.TimedOut, result.Failure.IsCancelled, new Dictionary<string, object>
		{
			[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bYX()] = result.Mv,
			[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dNN()] = result.PeakMv,
			[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bt()] = result.Watt,
			[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dNP()] = result.Mhz,
			[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dNq()] = result.EdgeC,
			[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gdv()] = result.HotC,
			[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dNs()] = result.FanPct,
			[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bIY()] = result.Samples,
			[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dNr()] = result.MaxEdgeC,
			[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dNS()] = result.MaxHotC,
			[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gdW()] = result.InLoadMhz,
			[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eSf()] = result.LightCoverage,
			[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eSG()] = _last.Brief()
		}, result.Failure, result.WorkerExitCode);
		return result;
	}

	public void LightThermalPolicy(EngineTuning.ThermT thermal, ThermalRules.StockPeak? stock)
	{
		_inner.LightThermalPolicy(thermal, stock);
	}

	public bool CoolDown()
	{
		bool flag = _inner.CoolDown();
		_j.Step(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CvM(), flag ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bPc() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gdX());
		return flag;
	}

	public void PinFan(int pct)
	{
		_inner.PinFan(pct);
		RunJournal j = _j;
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(9, 1);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eSU());
		defaultInterpolatedStringHandler.AppendFormatted(pct);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZA());
		j.Step(defaultInterpolatedStringHandler.ToStringAndClear(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.esE());
	}

	public void ReleaseFan()
	{
		_inner.ReleaseFan();
		_j.Step(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eSu(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.esE());
	}

	public void RestoreStock()
	{
		_inner.RestoreStock();
		_j.Step(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cdt(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.esE());
	}

	public void RecoverDriver()
	{
		_inner.RecoverDriver();
		_j.Step(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DOY(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.esE());
	}

	public void PreCool()
	{
		_inner.PreCool();
		_j.Step(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cvR(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.esE());
	}

	public MemObserved MemBench(int seconds)
	{
		MemObserved result = _inner.MemBench(seconds);
		RunJournal j = _j;
		IFormatProvider invariantCulture = CultureInfo.InvariantCulture;
		DefaultInterpolatedStringHandler handler = new DefaultInterpolatedStringHandler(5, 6, invariantCulture);
		handler.AppendFormatted(result.Gbps, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.vb());
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.PZ());
		handler.AppendFormatted(result.Errors);
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.PZ());
		handler.AppendFormatted(result.Ok);
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.PZ());
		float? memC = result.MemC;
		handler.AppendFormatted((!memC.HasValue) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bw() : memC.GetValueOrDefault().ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ui(), CultureInfo.InvariantCulture));
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.PZ());
		handler.AppendFormatted(result.TimedOut);
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.PZ());
		handler.AppendFormatted(result.MemThrottled);
		string text = string.Create(invariantCulture, ref handler);
		string text2;
		if (!result.Failure.Present && !result.WorkerExitCode.HasValue)
		{
			text2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		}
		else
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(3, 3);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.PZ());
			defaultInterpolatedStringHandler.AppendFormatted(result.Failure.Kind);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.PZ());
			defaultInterpolatedStringHandler.AppendFormatted(result.Failure.NativeCode);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.PZ());
			defaultInterpolatedStringHandler.AppendFormatted(result.WorkerExitCode?.ToString(CultureInfo.InvariantCulture) ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bw());
			text2 = defaultInterpolatedStringHandler.ToStringAndClear();
		}
		string observation = text + text2;
		int requestedOffsetKhz = result.Evidence?.RequestedOffsetKhz ?? _lastRequestedMemKhz;
		MemBenchEvidence evidence = result.Evidence;
		j.MemoryStep(observation, new MemBenchContext(requestedOffsetKhz, ((object)evidence != null) ? evidence.SeatedOffsetKhz : _lastSeatedMemKhz, seconds, _why, result.Evidence, _lastMemoryLevers));
		return result;
	}

	public AbortReason ShouldAbort()
	{
		return _inner.ShouldAbort();
	}
}
