using System;
using System.Runtime.CompilerServices;
using ONYX.App.Services;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Engine;

internal sealed class LiveCardSink : TunePump.ISink
{
	private readonly IGpuPort _port;

	private readonly IRunEffects? _effects;

	private readonly EngineTuning _t;

	internal bool WritesToRealSettings { get; }

	internal LiveCardSink(IGpuPort port, bool writesToRealSettings = false, IRunEffects? effects = null, EngineTuning? tuning = null)
	{
		_port = port;
		WritesToRealSettings = writesToRealSettings;
		_effects = effects;
		_t = tuning ?? EngineTuning.Builtin;
	}

	public AbortReason ShouldAbort()
	{
		return _port.ShouldAbort();
	}

	public void RestoreStock()
	{
		_port.RestoreStock();
	}

	public void RecoverDriver()
	{
		_port.RecoverDriver();
	}

	public void PreCool()
	{
		_port.PreCool();
	}

	public bool CoolDown()
	{
		return _port.CoolDown();
	}

	public TuneObs Execute(TuneIntent intent)
	{
		if (!(intent is TuneIntent.PinFan pinFan))
		{
			if (!(intent is TuneIntent.ReleaseFan))
			{
				if (!(intent is TuneIntent.PlanSweep))
				{
					if (!(intent is TuneIntent.ClosePhase closePhase))
					{
						if (!(intent is TuneIntent.MemStep memStep))
						{
							if (!(intent is TuneIntent.Say say))
							{
								if (!(intent is TuneIntent.RememberFatal rememberFatal))
								{
									if (!(intent is TuneIntent.RememberAnchor rememberAnchor))
									{
										if (!(intent is TuneIntent.RememberCrash rememberCrash))
										{
											if (!(intent is TuneIntent.RememberPrevCap rememberPrevCap))
											{
												if (!(intent is TuneIntent.RememberNoise rememberNoise))
												{
													if (!(intent is TuneIntent.SetLevers setLevers))
													{
														if (!(intent is TuneIntent.Bench bench))
														{
															if (!(intent is TuneIntent.MemBench memBench))
															{
																if (intent is TuneIntent.HardGate hardGate)
																{
																	TuneObs.Gate gate = Gate(hardGate);
																	_effects?.Gate(hardGate.Label, gate.Ok, gate.Why);
																	return gate;
																}
																return new TuneObs.Ack();
															}
															MemObserved memObserved = _port.MemBench(memBench.Seconds);
															return new TuneObs.Mem(memObserved.Gbps, memObserved.Errors, memObserved.Ok, memObserved.MemC, memObserved.TimedOut, memObserved.MemThrottled, memObserved.Failure, memObserved.WorkerExitCode);
														}
														_port.Label(bench.Why);
														return new TuneObs.Bench(_port.Bench(bench.Seconds, bench.Sampled));
													}
													_port.Label(setLevers.Why);
													LeverWrite leverWrite = _port.Write(setLevers.Want);
													return new TuneObs.Levers(leverWrite.Seat, leverWrite.Actual, leverWrite.Why, leverWrite.Failure);
												}
												if (!WritesToRealSettings)
												{
													return new TuneObs.Ack();
												}
												_effects?.PersistNoise(rememberNoise.Floor);
												return new TuneObs.Ack();
											}
											if (!WritesToRealSettings)
											{
												return new TuneObs.Ack();
											}
											_effects?.RememberPrevCap(rememberPrevCap.Pcm);
											return new TuneObs.Ack();
										}
										if (!WritesToRealSettings)
										{
											return new TuneObs.Ack();
										}
										_effects?.RememberCrash(rememberCrash.Phase, rememberCrash.UvMv, rememberCrash.FmaxDeltaMhz, rememberCrash.Evidence);
										return new TuneObs.Ack();
									}
									if (!WritesToRealSettings)
									{
										return new TuneObs.Ack();
									}
									_effects?.RememberAnchor(rememberAnchor.Khz, rememberAnchor.Evidence);
									return new TuneObs.Ack();
								}
								if (!WritesToRealSettings)
								{
									return new TuneObs.Ack();
								}
								_effects?.RememberFatal(rememberFatal.Khz, rememberFatal.Evidence);
								return new TuneObs.Ack();
							}
							_effects?.Say(say.Text, say.Stage);
							return new TuneObs.Ack();
						}
						_effects?.MemStep(memStep.OffKhz, memStep.Verdict, memStep.Gbps, memStep.BestGbps, memStep.Errors, memStep.MemC);
						return new TuneObs.Ack();
					}
					_effects?.Close(closePhase.Axis, closePhase.Steps, closePhase.Degenerate, closePhase.Why);
					return new TuneObs.Ack();
				}
				return new TuneObs.Ack();
			}
			_port.ReleaseFan();
			return new TuneObs.Ack();
		}
		_port.PinFan(pinFan.Pct);
		return new TuneObs.Ack();
	}

	private TuneObs.Gate Gate(TuneIntent.HardGate g)
	{
		_port.Label(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dkB() + g.Label);
		LeverWrite leverWrite = _port.Write(g.Levers);
		if (leverWrite.Failure.Present)
		{
			return new TuneObs.Gate(Ok: false, Died: false, LeverNotSeated: false, leverWrite.Why, default(BenchObserved), Stalled: false, leverWrite.Failure);
		}
		if (leverWrite.Seat == LeverSeat.Refused)
		{
			return new TuneObs.Gate(Ok: false, Died: false, LeverNotSeated: true, leverWrite.Why, default(BenchObserved));
		}
		AbortReason abortReason = _port.ShouldAbort();
		if (abortReason != 0)
		{
			_port.RestoreStock();
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(22, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gKd());
			defaultInterpolatedStringHandler.AppendFormatted(abortReason);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
			return new TuneObs.Gate(Ok: false, Died: false, LeverNotSeated: false, defaultInterpolatedStringHandler.ToStringAndClear(), default(BenchObserved));
		}
		BenchObserved soak = _port.Bench(_t.Gate.SoakSeconds, sampled: true);
		if (soak.Failure.Present)
		{
			return new TuneObs.Gate(Ok: false, Died: false, LeverNotSeated: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gKE() + soak.Failure.Key, soak, Stalled: false, soak.Failure);
		}
		if (soak.Died)
		{
			return new TuneObs.Gate(Ok: false, Died: true, LeverNotSeated: false, soak.TimedOut ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gKF() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gKe(), soak, soak.Hash == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZx());
		}
		if (g.Golden.Length > 0 && soak.Hash.Length > 0 && soak.Hash != g.Golden)
		{
			return new TuneObs.Gate(Ok: false, Died: false, LeverNotSeated: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gKf() + soak.Hash + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh(), soak);
		}
		if (soak.Score < g.FloorScore)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(18, 2);
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gKG());
			defaultInterpolatedStringHandler2.AppendFormatted(soak.Score, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dkF());
			defaultInterpolatedStringHandler2.AppendFormatted(g.FloorScore, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
			return new TuneObs.Gate(Ok: false, Died: false, LeverNotSeated: false, defaultInterpolatedStringHandler2.ToStringAndClear(), soak);
		}
		for (int i = 1; i <= _t.Gate.BurstRepeats; i++)
		{
			AbortReason abortReason2 = _port.ShouldAbort();
			if (abortReason2 != 0)
			{
				_port.RestoreStock();
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler3 = new DefaultInterpolatedStringHandler(24, 2);
				defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gKg());
				defaultInterpolatedStringHandler3.AppendFormatted(i);
				defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EV());
				defaultInterpolatedStringHandler3.AppendFormatted(abortReason2);
				defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
				return new TuneObs.Gate(Ok: false, Died: false, LeverNotSeated: false, defaultInterpolatedStringHandler3.ToStringAndClear(), soak);
			}
			BenchObserved benchObserved = _port.Burst(_t.Gate.BurstSeconds);
			if (benchObserved.Failure.Present)
			{
				return new TuneObs.Gate(Ok: false, Died: false, LeverNotSeated: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gKH() + benchObserved.Failure.Key, soak, Stalled: false, benchObserved.Failure);
			}
			if (benchObserved.Died)
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler4 = new DefaultInterpolatedStringHandler(8, 3);
				defaultInterpolatedStringHandler4.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cpt());
				defaultInterpolatedStringHandler4.AppendFormatted(i);
				defaultInterpolatedStringHandler4.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
				defaultInterpolatedStringHandler4.AppendFormatted(_t.Gate.BurstRepeats);
				defaultInterpolatedStringHandler4.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
				defaultInterpolatedStringHandler4.AppendFormatted(benchObserved.TimedOut ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eEM() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DHf());
				string why = defaultInterpolatedStringHandler4.ToStringAndClear();
				BenchObserved soak2 = soak;
				bool stalled = benchObserved.Hash == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZx();
				bool timedOut = benchObserved.TimedOut;
				return new TuneObs.Gate(Ok: false, Died: true, LeverNotSeated: false, why, soak2, stalled, default(MeasurementFailure), timedOut);
			}
			if (g.Golden.Length > 0 && benchObserved.Hash.Length > 0 && benchObserved.Hash != g.Golden)
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler5 = new DefaultInterpolatedStringHandler(24, 3);
				defaultInterpolatedStringHandler5.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cpt());
				defaultInterpolatedStringHandler5.AppendFormatted(i);
				defaultInterpolatedStringHandler5.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
				defaultInterpolatedStringHandler5.AppendFormatted(_t.Gate.BurstRepeats);
				defaultInterpolatedStringHandler5.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gKh());
				defaultInterpolatedStringHandler5.AppendFormatted(benchObserved.Hash);
				defaultInterpolatedStringHandler5.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
				return new TuneObs.Gate(Ok: false, Died: false, LeverNotSeated: false, defaultInterpolatedStringHandler5.ToStringAndClear(), soak);
			}
		}
		if (g.Levers.AmdVoltCapMv < 0)
		{
			if (_t.Gate.LightSeconds <= 0)
			{
				return Uncovered(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eQj());
			}
			if (leverWrite.Seat != LeverSeat.Seated || !leverWrite.AmdShapeReadBack)
			{
				return Uncovered(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eQJ());
			}
			AbortReason abortReason3 = _port.ShouldAbort();
			if (abortReason3 != 0)
			{
				_port.RestoreStock();
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler6 = new DefaultInterpolatedStringHandler(32, 1);
				defaultInterpolatedStringHandler6.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gKI());
				defaultInterpolatedStringHandler6.AppendFormatted(abortReason3);
				defaultInterpolatedStringHandler6.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
				return new TuneObs.Gate(Ok: false, Died: false, LeverNotSeated: false, defaultInterpolatedStringHandler6.ToStringAndClear(), soak);
			}
			LeverSet want = g.Levers with
			{
				AmdVoltCapMv = 0
			};
			_port.LightThermalPolicy(_t.Therm, g.StockPeak);
			_port.Label(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dkB() + g.Label + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gKi());
			LeverWrite leverWrite2 = _port.Write(want);
			if (leverWrite2.Seat != LeverSeat.Seated || !leverWrite2.AmdShapeReadBack)
			{
				return Uncovered(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gKJ());
			}
			AbortReason abortReason4 = _port.ShouldAbort();
			if (abortReason4 != 0)
			{
				_port.RestoreStock();
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler7 = new DefaultInterpolatedStringHandler(33, 1);
				defaultInterpolatedStringHandler7.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gKj());
				defaultInterpolatedStringHandler7.AppendFormatted(abortReason4);
				defaultInterpolatedStringHandler7.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
				return new TuneObs.Gate(Ok: false, Died: false, LeverNotSeated: false, defaultInterpolatedStringHandler7.ToStringAndClear(), soak, Stalled: false, new MeasurementFailure(MeasurementFailureKind.Cancelled));
			}
			BenchObserved benchObserved2 = _port.Light(_t.Gate.LightSeconds);
			if (benchObserved2.Failure.Present)
			{
				return new TuneObs.Gate(Ok: false, Died: false, LeverNotSeated: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gKK(), soak, Stalled: false, benchObserved2.Failure);
			}
			if (benchObserved2.Died)
			{
				if (_port.ShouldAbort() == AbortReason.None)
				{
					if (!benchObserved2.TimedOut && benchObserved2.Hash != _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZx() && GpuTuneService.IsMaxCoolLabel(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dkB() + g.Label) && leverWrite2.Actual.AmdVoltCapMv == 0 && leverWrite2.Actual.CoreOffsetKhz < 0 && ClockScanRules.WasHang(benchObserved2.Score, stalled: false))
					{
						Execute(new TuneIntent.RememberCrash(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bOe(), 0, leverWrite2.Actual.CoreOffsetKhz / 1000, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gKk()));
					}
					_port.RecoverDriver();
				}
				return Uncovered(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gKL());
			}
			if (benchObserved2.Hash.Length == 0 || !double.IsFinite(benchObserved2.Score))
			{
				return Uncovered(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gKl());
			}
			string text4 = ThermalRules.BrakeReason(benchObserved2.PeakEdgeC, benchObserved2.PeakHotC, _t.Therm, g.StockPeak);
			if (text4 != null)
			{
				return Uncovered(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gKM() + text4);
			}
			if (!LightCoverageRules.TryCoverageTarget(benchObserved2.LightCoverage, ((double?)soak.InLoadClockUpperMhz).GetValueOrDefault(double.NaN), _t.Gate.LightSeconds, out var _, out var why2, leverWrite2.AmdClockCeilingMhz, leverWrite2.AmdClockToleranceMhz, soak.InLoadClockStepMhz))
			{
				return Uncovered(why2);
			}
			AbortReason abortReason5 = _port.ShouldAbort();
			if (abortReason5 != 0)
			{
				_port.RestoreStock();
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler8 = new DefaultInterpolatedStringHandler(32, 1);
				defaultInterpolatedStringHandler8.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gKm());
				defaultInterpolatedStringHandler8.AppendFormatted(abortReason5);
				defaultInterpolatedStringHandler8.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
				return new TuneObs.Gate(Ok: false, Died: false, LeverNotSeated: false, defaultInterpolatedStringHandler8.ToStringAndClear(), soak, Stalled: false, new MeasurementFailure(MeasurementFailureKind.Cancelled));
			}
			_port.Label(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dkB() + g.Label + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gKN());
			LeverWrite leverWrite3 = _port.Write(g.Levers);
			if (leverWrite3.Seat != LeverSeat.Seated || !leverWrite3.AmdShapeReadBack || leverWrite3.Actual != leverWrite.Actual || leverWrite2.Actual with
			{
				AmdVoltCapMv = leverWrite3.Actual.AmdVoltCapMv
			} != leverWrite3.Actual || leverWrite2.AmdClockCeilingMhz != leverWrite3.AmdClockCeilingMhz || leverWrite2.AmdClockToleranceMhz != leverWrite3.AmdClockToleranceMhz)
			{
				return Uncovered(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gKn());
			}
			AbortReason abortReason6 = _port.ShouldAbort();
			if (abortReason6 != 0)
			{
				_port.RestoreStock();
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler9 = new DefaultInterpolatedStringHandler(33, 1);
				defaultInterpolatedStringHandler9.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gKO());
				defaultInterpolatedStringHandler9.AppendFormatted(abortReason6);
				defaultInterpolatedStringHandler9.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
				return new TuneObs.Gate(Ok: false, Died: false, LeverNotSeated: false, defaultInterpolatedStringHandler9.ToStringAndClear(), soak, Stalled: false, new MeasurementFailure(MeasurementFailureKind.Cancelled));
			}
			BenchObserved benchObserved3 = _port.Light(_t.Gate.LightSeconds);
			if (benchObserved3.Failure.Present)
			{
				return new TuneObs.Gate(Ok: false, Died: false, LeverNotSeated: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gKo() + benchObserved3.Failure.Key, soak, Stalled: false, benchObserved3.Failure);
			}
			if (benchObserved3.Died)
			{
				string why3 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gKP() + (benchObserved3.TimedOut ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eEM() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DHf());
				BenchObserved soak3 = soak;
				bool stalled2 = benchObserved3.Hash == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZx();
				bool timedOut2 = benchObserved3.TimedOut;
				return new TuneObs.Gate(Ok: false, Died: true, LeverNotSeated: false, why3, soak3, stalled2, default(MeasurementFailure), timedOut2);
			}
			if (benchObserved3.Hash.Length > 0 && benchObserved3.Hash != benchObserved2.Hash)
			{
				return new TuneObs.Gate(Ok: false, Died: false, LeverNotSeated: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gKp() + benchObserved3.Hash + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh(), soak);
			}
			if (benchObserved3.Hash.Length == 0 || !double.IsFinite(benchObserved3.Score))
			{
				return Uncovered(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gKQ());
			}
			string text5 = ThermalRules.BrakeReason(benchObserved3.PeakEdgeC, benchObserved3.PeakHotC, _t.Therm, g.StockPeak);
			if (text5 != null)
			{
				return Uncovered(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gKq() + text5);
			}
			if (!LightCoverageRules.Covered(benchObserved2.LightCoverage, benchObserved3.LightCoverage, ((double?)soak.InLoadClockUpperMhz).GetValueOrDefault(double.NaN), _t.Gate.LightSeconds, out var why4, out var candidateClockShortfall, leverWrite2.AmdClockCeilingMhz, leverWrite2.AmdClockToleranceMhz, soak.InLoadClockStepMhz))
			{
				if (candidateClockShortfall && g.Label.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gBf(), StringComparison.Ordinal))
				{
					return new TuneObs.Gate(Ok: false, Died: false, LeverNotSeated: false, why4, soak);
				}
				return Uncovered(why4);
			}
			return new TuneObs.Gate(Ok: true, Died: false, LeverNotSeated: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gKR() + why4, soak);
		}
		return new TuneObs.Gate(Ok: true, Died: false, LeverNotSeated: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dkk(), soak);
		TuneObs.Gate Uncovered(string text3)
		{
			return new TuneObs.Gate(Ok: false, Died: false, LeverNotSeated: false, text3, soak, Stalled: false, new MeasurementFailure(MeasurementFailureKind.CoverageUnavailable, 0, text3));
		}
	}
}
