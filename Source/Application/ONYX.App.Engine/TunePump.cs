using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.CompilerServices;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Engine;

internal static class TunePump
{
	internal interface ISink
	{
		TuneObs Execute(TuneIntent intent);

		AbortReason ShouldAbort();

		void RestoreStock();

		void RecoverDriver();

		void PreCool();

		bool CoolDown();
	}

	internal static string? BrakeOf(TuneObs obs)
	{
		return BrakeOf(obs, EngineTuning.Builtin.Therm);
	}

	internal static string? BrakeOf(TuneObs obs, EngineTuning.ThermT t)
	{
		return BrakeOf(obs, t, null);
	}

	internal static string? BrakeOf(TuneObs obs, EngineTuning.ThermT t, ThermalRules.StockPeak? stock)
	{
		if (!(obs is TuneObs.Bench { Result: { PeakEdgeC: var peakEdgeC } result }))
		{
			if (obs is TuneObs.Gate { Soak: { PeakEdgeC: var peakEdgeC2 } soak })
			{
				return ThermalRules.BrakeReason(peakEdgeC2, soak.PeakHotC, t, stock);
			}
			return null;
		}
		return ThermalRules.BrakeReason(peakEdgeC, result.PeakHotC, t, stock);
	}

	internal static (float? EdgeC, float? HotC) PeakOf(TuneObs obs)
	{
		if (!(obs is TuneObs.Bench { Result: { PeakEdgeC: var peakEdgeC } result }))
		{
			if (obs is TuneObs.Gate { Soak: { PeakEdgeC: var peakEdgeC2 } soak })
			{
				return (EdgeC: peakEdgeC2, HotC: soak.PeakHotC);
			}
			return (EdgeC: null, HotC: null);
		}
		return (EdgeC: peakEdgeC, HotC: result.PeakHotC);
	}

	internal static bool DiedIn(TuneObs obs)
	{
		if (obs is TuneObs.Bench { Result: var result })
		{
			return result.Died;
		}
		if (obs is TuneObs.Gate gate)
		{
			return gate.Died;
		}
		if (obs is TuneObs.Mem mem)
		{
			return !mem.Ok;
		}
		return false;
	}

	internal static bool TimedOutIn(TuneObs obs)
	{
		if (obs is TuneObs.Bench { Result: var result })
		{
			return result.TimedOut;
		}
		if (!(obs is TuneObs.Gate gate))
		{
			if (obs is TuneObs.Mem mem)
			{
				return mem.TimedOut;
			}
			return false;
		}
		if (!gate.TimedOut)
		{
			return gate.Soak.TimedOut;
		}
		return true;
	}

	internal static MeasurementFailure FailureIn(TuneObs obs)
	{
		if (obs is TuneObs.Levers levers)
		{
			return levers.Failure;
		}
		if (obs is TuneObs.Bench { Result: var result })
		{
			return result.Failure;
		}
		if (obs is TuneObs.Mem mem)
		{
			return mem.Failure;
		}
		if (obs is TuneObs.Gate { Failure: var failure } gate)
		{
			if (!failure.Present)
			{
				return gate.Soak.Failure;
			}
			return gate.Failure;
		}
		return default(MeasurementFailure);
	}

	internal static TuneOutcome Drive(TuneCtx ctx, IEnumerable<TuneIntent> engine, ISink sink, int maxIntents = 4096)
	{
		List<string> list = new List<string>(128);
		List<string> list2 = new List<string>(128);
		bool finished = false;
		AbortReason reason = AbortReason.None;
		ShippedOffsetKhz shipped = new ShippedOffsetKhz(0);
		string curveNv = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		int mvFloor = 0;
		int ladderRungs = 0;
		bool lockUnverified = false;
		string note = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		string human = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		MeasurementFailure failure = default(MeasurementFailure);
		try
		{
			sink.PreCool();
			list.Add(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cvR());
			list2.Add(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eSI());
			using IEnumerator<TuneIntent> enumerator = engine.GetEnumerator();
			TuneObs tuneObs = new TuneObs.Ack();
			int num = 0;
			while (true)
			{
				AbortReason abortReason = sink.ShouldAbort();
				if (abortReason != 0)
				{
					reason = abortReason;
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(6, 1);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cvn());
					defaultInterpolatedStringHandler.AppendFormatted(abortReason);
					list.Add(defaultInterpolatedStringHandler.ToStringAndClear());
					break;
				}
				if (++num > maxIntents)
				{
					reason = AbortReason.None;
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(44, 1);
					defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eSi());
					defaultInterpolatedStringHandler2.AppendFormatted(maxIntents);
					defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eSJ());
					note = defaultInterpolatedStringHandler2.ToStringAndClear();
					list.Add(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eSj());
					break;
				}
				TuneIntent tuneIntent;
				try
				{
					if (!enumerator.MoveNext())
					{
						break;
					}
					tuneIntent = enumerator.Current;
					goto IL_015c;
				}
				catch (Exception ex)
				{
					list.Add(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eSK() + ex.GetType().Name);
					note = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eSk() + ex.GetType().Name;
				}
				break;
				IL_015c:
				list.Add(Describe(tuneIntent));
				if (tuneIntent is TuneIntent.SetLevers setLevers)
				{
					ctx.LeversAtStock = setLevers.Want == LeverSet.Stock;
				}
				else if (tuneIntent is TuneIntent.HardGate hardGate)
				{
					ctx.LeversAtStock = hardGate.Levers == LeverSet.Stock;
				}
				if (tuneIntent is TuneIntent.Finish finish)
				{
					finished = true;
					shipped = finish.Shipped;
					curveNv = finish.CurveNv;
					mvFloor = finish.MvFloor;
					ladderRungs = finish.LadderRungs;
					lockUnverified = finish.LockUnverified;
					note = finish.Note;
					break;
				}
				if (tuneIntent is TuneIntent.DeclareStop declareStop)
				{
					reason = declareStop.Reason;
					note = declareStop.NoteKey;
					human = declareStop.Human;
					break;
				}
				if (tuneIntent is TuneIntent.HardGate hardGate2)
				{
					tuneIntent = hardGate2 with
					{
						StockPeak = ((ctx.StockLimited == null) ? null : ctx.StockPeak)
					};
				}
				tuneObs = sink.Execute(tuneIntent);
				if (tuneObs is TuneObs.Abort abort)
				{
					reason = abort.Reason;
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler3 = new DefaultInterpolatedStringHandler(11, 1);
					defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eSL());
					defaultInterpolatedStringHandler3.AppendFormatted(abort.Reason);
					list.Add(defaultInterpolatedStringHandler3.ToStringAndClear());
					break;
				}
				MeasurementFailure measurementFailure = FailureIn(tuneObs);
				if (measurementFailure.Present)
				{
					failure = measurementFailure;
					reason = (measurementFailure.IsCancelled ? AbortReason.Cancelled : AbortReason.MeasurementUnavailable);
					note = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eSl() + measurementFailure.Key;
					list2.Add(Observed(tuneObs));
					list.Add(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eSM() + measurementFailure.Key);
					break;
				}
				if (TimedOutIn(tuneObs))
				{
					ctx.BenchTimeouts++;
					if (TimeoutStrikes.Untrustworthy(ctx.BenchTimeouts, ctx.RecipeTimeoutStrikes))
					{
						reason = AbortReason.BenchTimedOut;
						DefaultInterpolatedStringHandler defaultInterpolatedStringHandler4 = new DefaultInterpolatedStringHandler(50, 1);
						defaultInterpolatedStringHandler4.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eSm());
						defaultInterpolatedStringHandler4.AppendFormatted(ctx.BenchTimeouts);
						defaultInterpolatedStringHandler4.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eSN());
						note = defaultInterpolatedStringHandler4.ToStringAndClear();
						defaultInterpolatedStringHandler4 = new DefaultInterpolatedStringHandler(15, 1);
						defaultInterpolatedStringHandler4.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eSn());
						defaultInterpolatedStringHandler4.AppendFormatted(ctx.BenchTimeouts);
						list.Add(defaultInterpolatedStringHandler4.ToStringAndClear());
						list2.Add(Observed(tuneObs));
						break;
					}
				}
				if (DiedIn(tuneObs))
				{
					// A died/uncertain step is never a starting point for a deeper
					// or more aggressive attempt: stop, recover the driver and let
					// the caller roll the card back to stock.
					list2.Add(Observed(tuneObs));
					ctx.Last = tuneObs;
					reason = AbortReason.MeasurementUnavailable;
					note = "تست به دلیل ناپایداری کارت گرافیک متوقف شد.";
					list.Add(note);
					try
					{
						sink.RecoverDriver();
					}
					catch
					{
					}
					break;
				}
				list2.Add(Observed(tuneObs));
				ctx.Last = tuneObs;
				string text = BrakeOf(tuneObs, ctx.Therm, (ctx.StockLimited == null) ? null : ctx.StockPeak);
				if (text != null)
				{
					if (!ctx.BrakeRecoveryUsed)
					{
						ctx.BrakeRecoveryUsed = true;
						bool flag2 = sink.CoolDown();
						list.Add(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CvM());
						list2.Add(flag2 ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eSo() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eSO());
						if (flag2)
						{
							continue;
						}
					}
					if (ctx.LeversAtStock)
					{
						(float? EdgeC, float? HotC) tuple = PeakOf(tuneObs);
						float? item = tuple.EdgeC;
						float? item2 = tuple.HotC;
						ctx.StockPeak = (ctx.StockPeak ?? new ThermalRules.StockPeak(null, null)).Merge(item, item2);
						if (ctx.StockLimited == null)
						{
							ctx.StockLimited = text;
							list.Add(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eSp() + text);
							list2.Add(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eSp() + text);
						}
					}
					else
					{
						if (ctx.Braked != null)
						{
							reason = AbortReason.ThermalBrake;
							note = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eSq() + text;
							list.Add(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eSR() + text);
							break;
						}
						ctx.Braked = text;
						list.Add(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eSQ() + text);
						list2.Add(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eSQ() + text);
					}
				}

			}
		}
		finally
		{
			try
			{
				sink.RestoreStock();
			}
			catch
			{
			}
		}
		return new TuneOutcome(finished, reason, shipped, curveNv, mvFloor, ladderRungs, lockUnverified, note, list, list2, human, failure);
	}

	internal static string Describe(TuneIntent i)
	{
		DefaultInterpolatedStringHandler handler;
		if (!(i is TuneIntent.SetLevers setLevers))
		{
			if (!(i is TuneIntent.Bench bench))
			{
				if (!(i is TuneIntent.HardGate hardGate))
				{
					if (!(i is TuneIntent.PinFan pinFan))
					{
						if (!(i is TuneIntent.ReleaseFan))
						{
							if (!(i is TuneIntent.Say say))
							{
								if (!(i is TuneIntent.RememberFatal rememberFatal))
								{
									if (!(i is TuneIntent.RememberAnchor rememberAnchor))
									{
										if (!(i is TuneIntent.RememberCrash rememberCrash))
										{
											if (!(i is TuneIntent.RememberPrevCap rememberPrevCap))
											{
												if (!(i is TuneIntent.RememberNoise rememberNoise))
												{
													if (!(i is TuneIntent.MemBench memBench))
													{
														if (!(i is TuneIntent.MemStep memStep))
														{
															if (!(i is TuneIntent.PlanSweep planSweep))
															{
																if (!(i is TuneIntent.ClosePhase closePhase))
																{
																	if (!(i is TuneIntent.Finish finish))
																	{
																		if (i is TuneIntent.DeclareStop declareStop)
																		{
																			handler = new DefaultInterpolatedStringHandler(7, 2);
																			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.esb());
																			handler.AppendFormatted(declareStop.Reason);
																			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CU());
																			handler.AppendFormatted(declareStop.NoteKey);
																			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
																			return handler.ToStringAndClear();
																		}
																		return i.GetType().Name;
																	}
																	handler = new DefaultInterpolatedStringHandler(15, 3);
																	handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.esa());
																	handler.AppendFormatted(finish.Shipped);
																	handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bfP());
																	handler.AppendFormatted(finish.LadderRungs);
																	handler.AppendFormatted(finish.LockUnverified ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.esB() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
																	handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
																	return handler.ToStringAndClear();
																}
																handler = new DefaultInterpolatedStringHandler(17, 4);
																handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eQc());
																handler.AppendFormatted(closePhase.Axis);
																handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eSz());
																handler.AppendFormatted(closePhase.Steps);
																handler.AppendFormatted(closePhase.Degenerate ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.esA() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
																handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EV());
																handler.AppendFormatted(closePhase.Why);
																handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
																return handler.ToStringAndClear();
															}
															handler = new DefaultInterpolatedStringHandler(15, 4);
															handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eQC());
															handler.AppendFormatted(planSweep.Axis);
															handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aFi());
															handler.AppendFormatted(planSweep.StartKhz / 1000);
															handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CH());
															handler.AppendFormatted(planSweep.CeilingKhz / 1000);
															handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eSZ());
															handler.AppendFormatted(planSweep.StepKhz / 1000);
															return handler.ToStringAndClear();
														}
														handler = new DefaultInterpolatedStringHandler(14, 2);
														handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eSy());
														handler.AppendFormatted(memStep.OffKhz / 1000);
														handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.WE());
														handler.AppendFormatted(memStep.Verdict);
														handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
														return handler.ToStringAndClear();
													}
													handler = new DefaultInterpolatedStringHandler(11, 1);
													handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eSY());
													handler.AppendFormatted(memBench.Seconds);
													handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cHF());
													return handler.ToStringAndClear();
												}
												IFormatProvider invariantCulture = CultureInfo.InvariantCulture;
												handler = new DefaultInterpolatedStringHandler(12, 2, invariantCulture);
												handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eSX());
												handler.AppendFormatted(rememberNoise.Floor.ScorePct, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.vb());
												handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eSx());
												handler.AppendFormatted(rememberNoise.Floor.Runs);
												handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
												return string.Create(invariantCulture, ref handler);
											}
											if (rememberPrevCap.Pcm <= 0)
											{
												return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cwM();
											}
											handler = new DefaultInterpolatedStringHandler(9, 1);
											handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eSw());
											handler.AppendFormatted(rememberPrevCap.Pcm);
											handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
											return handler.ToStringAndClear();
										}
										handler = new DefaultInterpolatedStringHandler(10, 3);
										handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eSW());
										handler.AppendFormatted(rememberCrash.Phase);
										handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
										handler.AppendFormatted(rememberCrash.UvMv);
										handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.adz());
										string value;
										if (rememberCrash.FmaxDeltaMhz == 0)
										{
											value = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
										}
										else
										{
											DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(4, 1);
											defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
											defaultInterpolatedStringHandler.AppendFormatted(rememberCrash.FmaxDeltaMhz, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BSI());
											defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aeb());
											value = defaultInterpolatedStringHandler.ToStringAndClear();
										}
										handler.AppendFormatted(value);
										handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
										return handler.ToStringAndClear();
									}
									handler = new DefaultInterpolatedStringHandler(12, 1);
									handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eSv());
									handler.AppendFormatted(rememberAnchor.Khz / 1000);
									handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CfO());
									return handler.ToStringAndClear();
								}
								handler = new DefaultInterpolatedStringHandler(11, 1);
								handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eSV());
								handler.AppendFormatted(rememberFatal.Khz / 1000);
								handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CfO());
								return handler.ToStringAndClear();
							}
							return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CrM() + Short(say.Text) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh();
						}
						return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eSu();
					}
					handler = new DefaultInterpolatedStringHandler(9, 1);
					handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eSU());
					handler.AppendFormatted(pinFan.Pct);
					handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZA());
					return handler.ToStringAndClear();
				}
				handler = new DefaultInterpolatedStringHandler(16, 3);
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CYn());
				handler.AppendFormatted(hardGate.Levers.Brief());
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eSt());
				handler.AppendFormatted(hardGate.FloorScore, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EV());
				handler.AppendFormatted(hardGate.Label);
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
				return handler.ToStringAndClear();
			}
			handler = new DefaultInterpolatedStringHandler(12, 3);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eSS());
			handler.AppendFormatted(bench.Seconds);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eSs());
			handler.AppendFormatted(bench.Sampled ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.byG() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dfm());
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eST());
			handler.AppendFormatted(bench.Why);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
			return handler.ToStringAndClear();
		}
		handler = new DefaultInterpolatedStringHandler(11, 2);
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CYN());
		handler.AppendFormatted(setLevers.Want.Brief());
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eSr());
		handler.AppendFormatted(setLevers.Why);
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
		return handler.ToStringAndClear();
	}

	internal static string Observed(TuneObs o)
	{
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler;
		if (!(o is TuneObs.Levers levers))
		{
			if (!(o is TuneObs.Bench bench))
			{
				if (!(o is TuneObs.Gate gate))
				{
					if (!(o is TuneObs.Mem mem))
					{
						if (o is TuneObs.Abort abort)
						{
							defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(6, 1);
							defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cvn());
							defaultInterpolatedStringHandler.AppendFormatted(abort.Reason);
							return defaultInterpolatedStringHandler.ToStringAndClear();
						}
						return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.esE();
					}
					defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(6, 3);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.esd());
					defaultInterpolatedStringHandler.AppendFormatted(mem.Gbps, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.vb());
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CU());
					defaultInterpolatedStringHandler.AppendFormatted(mem.Errors);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CU());
					string value = ((!mem.Failure.Present) ? (mem.Ok ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cNd()) : mem.Failure.Key);
					defaultInterpolatedStringHandler.AppendFormatted(value);
					return defaultInterpolatedStringHandler.ToStringAndClear();
				}
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(7, 3);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.esD());
				defaultInterpolatedStringHandler.AppendFormatted(gate.Ok ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bfi());
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CU());
				defaultInterpolatedStringHandler.AppendFormatted(gate.Soak.Score, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.vb());
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CU());
				defaultInterpolatedStringHandler.AppendFormatted(gate.Soak.Mv?.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.vb()) ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bw());
				return defaultInterpolatedStringHandler.ToStringAndClear() + (FailureIn(gate).Present ? (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CU() + FailureIn(gate).Key) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			}
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(9, 4);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.esc());
			defaultInterpolatedStringHandler.AppendFormatted(bench.Result.Score, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.vb());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CU());
			defaultInterpolatedStringHandler.AppendFormatted(bench.Result.Hash);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CU());
			defaultInterpolatedStringHandler.AppendFormatted(bench.Result.Mv?.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.vb()) ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bw());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CU());
			string value2 = (bench.Result.Failure.Present ? bench.Result.Failure.Key : ((!bench.Result.TimedOut) ? (bench.Result.Died ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DHf() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT()) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bsG()));
			defaultInterpolatedStringHandler.AppendFormatted(value2);
			return defaultInterpolatedStringHandler.ToStringAndClear();
		}
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(8, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.esC());
		defaultInterpolatedStringHandler.AppendFormatted(levers.Seat);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CU());
		defaultInterpolatedStringHandler.AppendFormatted(levers.Actual.Brief());
		return defaultInterpolatedStringHandler.ToStringAndClear();
	}

	private static string Short(string s)
	{
		if (s.Length > 24)
		{
			return s.Substring(0, 24) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BDv();
		}
		return s;
	}
}
