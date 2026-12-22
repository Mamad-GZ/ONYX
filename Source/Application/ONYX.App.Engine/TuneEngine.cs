using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using ONYX.App.Services;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Engine;

internal static class TuneEngine
{
	[Flags]
	internal enum Mutation : long
	{
		None = 0L,
		WalkDownRefIsPreMargin = 1L,
		WalkDownNeedsNonEmptyCurve = 2L,
		GateIgnoresLeverSeat = 4L,
		NoShippedPointFromSoak = 8L,
		NoDegenerateReport = 0x10L,
		HidesUnverifiedLock = 0x200L,
		GateGoldenIsLiteral = 0x100L,
		AllowIdenticalGateRetry = 0x20L,
		MarginAppliedTwice = 0x40L,
		CeilingIgnoresRunBoundary = 0x80L,
		BaselineNoNoiseGate = 0x400L,
		BaselineNoRetry = 0x800L,
		ScanKneeWithoutConfirm = 0x1000L,
		ScanForgetsTheHang = 0x2000L,
		ScanNoBisect = 0x4000L,
		ScanIgnoresRememberedAnchor = 0x8000L,
		PerfGateFloorFromColdBaseline = 0x10000L,
		PerfGateNoRetry = 0x20000L,
		PerfClaimWithoutFloor = 0x40000L,
		UvNoExhaustionGuard = 0x80000L,
		UvProbeIgnoresArtifact = 0x100000L,
		UvNoLockDeepensUnlocked = 0x200000L,
		UvBackOffFloorIsOneBin = 0x400000L,
		UvLockedRefIsShort = 0x800000L,
		RunIgnoresStuckClock = 0x1000000L,
		RunHotRefDeathEndsRun = 0x2000000L,
		RunMaxCoolOnRejectedUv = 0x4000000L,
		BaselineNoNoisePersist = 0x8000000L,
		AssemblerReportBaselineIsCold = 0x10000000L,
		AmdRunVetoIgnoresLeverRegime = 0x20000000L,
		AssemblerCoolBlockedIgnoresCap = 0x40000000L,
		WarmUpDeathEndsRun = 0x80000000L,
		AmdCombNoPlateauStop = 0x100000000L,
		AmdCombIgnoresArtifact = 0x200000000L,
		AmdCombForgetsTheHang = 0x400000000L,
		AmdCombIgnoresAnchor = 0x800000000L,
		AmdCombNoMargin = 0x1000000000L,
		AmdCombRawBest = 0x2000000000L,
		AmdCombIgnoresFatalCeiling = 0x4000000000L,
		AmdCombNoGate = 0x8000000000L,
		AmdCombGateNoRetry = 0x10000000000L,
		AmdCombGateBackOffHalfStep = 0x20000000000L,
		AmdCombGateDeathNotFatal = 0x40000000000L,
		AmdMaxCoolNoGate = 0x80000000000L,
		AmdMaxCoolVerdictFromProbe = 0x100000000000L,
		AmdMaxCoolIgnoresTrade = 0x200000000000L,
		AmdCoolNoGate = 0x400000000000L,
		AmdCoolVerdictFromProbe = 0x800000000000L,
		AmdCoolIgnoresVoltageVeto = 0x1000000000000L,
		AmdCoolNoPerfFloor = 0x2000000000000L,
		AmdUvIgnoresInvertedLever = 0x4000000000000L,
		AmdRunUvNoRetry = 0x8000000000000L,
		AmdRunMaxCoolsWithDeadLever = 0x10000000000000L,
		AmdRunIgnoresPowerFatal = 0x20000000000000L,
		AmdAssemblerReportBaselineIsCold = 0x40000000000000L,
		AmdAssemblerPerfWithUvFromRequest = 0x80000000000000L,
		VramPhaseDropsMemTemp = 0x100000000000000L,
		VramGainSinglePair = 0x200000000000000L,
		VramAssemblerAppliesSlowerOffset = 0x400000000000000L,
		AmdUvIgnoresBoughtClock = 0x800000000000000L,
		AmdCoolIgnoresTrade = 0x1000000000000000L,
		AmdPairedPowerPinByClock = 0x2000000000000000L,
		AmdAssemblerBoughtClockOwnsCooling = 0x4000000000000000L,
		AmdRunIgnoresStockLimited = long.MinValue
	}

	internal readonly record struct Setup(int LastGoodKhz, int FatalKhz, int LockMhz, int MvFloor, double StockScore, double UnstableRatio, int MaxScanKhz = 0, int RunBoundaryKhz = 0, int WarmUpFanPct = 0, PowerCapPhase.Setup? CapSetup = null, int Level = 3, int StepKhz = 0, string Golden = "", double ScoreGainFactor = 0.0, double PowerFloor = 0.0, bool Terminal = true, EngineTuning? Tuning = null)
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
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gbC());
			builder.Append(LastGoodKhz.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gba());
			builder.Append(FatalKhz.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gCE());
			builder.Append(LockMhz.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eTb());
			builder.Append(MvFloor.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GZn());
			builder.Append(StockScore.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gbe());
			builder.Append(UnstableRatio.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gbA());
			builder.Append(MaxScanKhz.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.geR());
			builder.Append(RunBoundaryKhz.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gat());
			builder.Append(WarmUpFanPct.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gEW());
			builder.Append(CapSetup.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GAB());
			builder.Append(Level.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GnK());
			builder.Append(StepKhz.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GZp());
			builder.Append((object?)Golden);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GaS());
			builder.Append(ScoreGainFactor.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FZB());
			builder.Append(PowerFloor.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ger());
			builder.Append(Terminal.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GZQ());
			builder.Append(Tuning.ToString());
			return true;
		}
	}

	internal readonly record struct UvOutcome(bool Accepted, int ShippedKhz, int LockMhz, bool LockUnverified, string CurveNv, int MvFloor, int LadderRungs, string Note, BenchObserved? Soak, BenchObserved? LockedRef, bool NoLockPath)
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.geS());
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
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gCD());
			builder.Append(ShippedKhz.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gCE());
			builder.Append(LockMhz.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eTc());
			builder.Append(LockUnverified.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eTB());
			builder.Append((object?)CurveNv);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eTb());
			builder.Append(MvFloor.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eTC());
			builder.Append(LadderRungs.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eTD());
			builder.Append((object?)Note);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GZs());
			builder.Append(Soak.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ges());
			builder.Append(LockedRef.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gCG());
			builder.Append(NoLockPath.ToString());
			return true;
		}
	}

	internal const int StepKhz = 30000;

	internal const int BenchSeconds = 10;

	internal const int LongBenchSeconds = 20;

	internal const int BinKhz = 15000;

	internal static int WalkDownReachKhz => EngineTuning.Builtin.Uv.WalkDownReachKhz;

	internal static int WalkDownMaxSteps => WalkDownMaxStepsFor(EngineTuning.Builtin.Uv);

	internal static int ScanFlatLimit => EngineTuning.Builtin.Scan.FlatLimitSteps;

	internal static int WalkDownMaxStepsFor(EngineTuning.UvT u)
	{
		return u.WalkDownReachKhz / 15000;
	}

	internal static bool ScanHitFlat(int flatSteps, EngineTuning.ScanT t)
	{
		return flatSteps >= t.FlatLimitSteps;
	}

	internal static bool ScanHitFlat(int flatSteps)
	{
		return ScanHitFlat(flatSteps, EngineTuning.Builtin.Scan);
	}

	internal static IEnumerable<TuneIntent> WarmUp(TuneCtx ctx, int fanPct, Mutation mut = Mutation.None, EngineTuning? tuning = null)
	{
		EngineTuning.WarmT tw = (tuning ?? EngineTuning.Builtin).Warm;
		EngineTuning.ThermT tt = (tuning ?? EngineTuning.Builtin).Therm;
		yield return new TuneIntent.Say(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gFf(), 1);
		if (fanPct > 0)
		{
			yield return new TuneIntent.PinFan(fanPct);
		}
		int pinned = fanPct;
		int budget = tw.BudgetSeconds;
		int spent = 0;
		double prevScore = 0.0;
		float? prevT = null;
		while (spent < budget)
		{
			yield return new TuneIntent.Bench(tw.BenchSeconds, Sampled: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fCE());
			spent += tw.BenchSeconds;
			BenchObserved bench = ctx.Bench;
			if (bench.Died)
			{
				if (!mut.HasFlag(Mutation.WarmUpDeathEndsRun))
				{
					yield return new TuneIntent.Say(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gFG(), 1);
				}
				else
				{
					yield return new TuneIntent.DeclareStop(AbortReason.BenchTimedOut, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gFg(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gFH());
				}
				break;
			}
			if (pinned > 0 && WarmUpRules.NearBrake(bench.PeakEdgeC, bench.PeakHotC, tt.BrakeEdgeC, tt.BrakeHotspotC, tw.HeadroomC))
			{
				int num = WarmUpRules.NextFanPct(pinned, tw.FanStepPct, tw.FanCeilingPct);
				if (num > pinned)
				{
					pinned = num;
					yield return new TuneIntent.PinFan(num);
					prevT = null;
					prevScore = 0.0;
					budget += tw.FanEscalationBonusSeconds;
					continue;
				}
				yield return new TuneIntent.Say(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gFh(), 1);
				break;
			}
			if (prevT.HasValue)
			{
				float valueOrDefault = prevT.GetValueOrDefault();
				float? edgeC = bench.EdgeC;
				if (edgeC.HasValue && WarmUpRules.TempPlateau(edgeC.GetValueOrDefault(), valueOrDefault, tw))
				{
					break;
				}
			}
			if (bench.EdgeC.HasValue || !WarmUpRules.ScorePlateau(bench.Score, prevScore, tw))
			{
				prevT = bench.EdgeC;
				prevScore = bench.Score;
				continue;
			}
			break;
		}
	}

	internal static IEnumerable<TuneIntent> UvPhase(TuneCtx ctx, Setup s, Mutation mut = Mutation.None)
	{
		EngineTuning tuneAll = s.Tuning ?? EngineTuning.Builtin;
		EngineTuning.UvT tuneUv = tuneAll.Uv;
		List<(int Khz, int Drop)> curve = new List<(int, int)>(16);
		int? stockMv = null;
		int step = ((s.StepKhz > 0) ? s.StepKhz : 30000);
		if (s.WarmUpFanPct > 0)
		{
			foreach (TuneIntent item in WarmUp(ctx, s.WarmUpFanPct, Mutation.None))
			{
				yield return item;
			}
		}
		yield return new TuneIntent.Say(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.geT(), 5);
		yield return new TuneIntent.SetLevers(new LeverSet(0, s.LockMhz, 0, 0, 0, 0), (s.LockMhz > 0) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fPw() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.get());
		bool lockUnverified = ctx.LeversUnverified && !mut.HasFlag(Mutation.HidesUnverifiedLock);
		if (lockUnverified)
		{
			yield return new TuneIntent.Say(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.geU(), 5);
		}
		if (!ctx.LeversSeated)
		{
			if (s.LockMhz != 0)
			{
				yield return new TuneIntent.Say(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.geu(), 5);
				if (mut.HasFlag(Mutation.UvNoLockDeepensUnlocked))
				{
					foreach (TuneIntent item2 in UvPhase(ctx, s with
					{
						LockMhz = 0,
						WarmUpFanPct = 0
					}, mut))
					{
						yield return item2;
					}
					yield break;
				}
				ShippedOffsetKhz keep = new ShippedOffsetKhz(s.LastGoodKhz);
				PowerCapPhase.Setup? capSetup = s.CapSetup;
				if (capSetup.HasValue)
				{
					PowerCapPhase.Setup valueOrDefault = capSetup.GetValueOrDefault();
					foreach (TuneIntent item3 in PowerCapPhase.Run(ctx, valueOrDefault with
					{
						ShippedOffsetKhz = keep.Khz,
						Golden = s.Golden
					}))
					{
						yield return item3;
					}
				}
				ctx.Uv = new UvOutcome(Accepted: false, keep.Khz, 0, LockUnverified: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), s.MvFloor, 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.geV(), null, null, NoLockPath: true);
				if (s.Terminal)
				{
					yield return new TuneIntent.Finish(keep, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), s.MvFloor, 0, LockUnverified: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gev());
				}
			}
			else
			{
				yield return new TuneIntent.DeclareStop(AbortReason.HelperRefused, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cWB(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.geW());
			}
			yield break;
		}
		int seconds = ((s.LockMhz > 0 && !mut.HasFlag(Mutation.UvLockedRefIsShort)) ? tuneAll.Gate.SoakSeconds : tuneAll.Base.BenchSeconds);
		yield return new TuneIntent.Bench(seconds, Sampled: true, (s.LockMhz > 0) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gew() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bYx());
		BenchObserved stock = ctx.Bench;
		BenchObserved? lockedRef = null;
		double lockedRefScore = 0.0;
		if (stock.Died)
		{
			if (s.LockMhz <= 0)
			{
				yield return new TuneIntent.DeclareStop(AbortReason.BenchTimedOut, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.geX(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gex());
				yield break;
			}
			yield return new TuneIntent.Say(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.geY(), 5);
		}
		else
		{
			lockedRef = stock;
			lockedRefScore = stock.Score;
			stockMv = (int?)(stock.Mv ?? stock.PeakMv);
		}
		string golden = ((!mut.HasFlag(Mutation.GateGoldenIsLiteral)) ? ((s.Golden.Length > 0) ? s.Golden : stock.Hash) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bYw());
		double probeFloor = HardGateFloor.Undervolt(s.StockScore, s.UnstableRatio);
		double gateFloor = HardGateFloor.UndervoltSameRegime(lockedRefScore, s.StockScore, s.UnstableRatio);
		int ceiling = CeilingKhz(mut.HasFlag(Mutation.CeilingIgnoresRunBoundary) ? s with
		{
			RunBoundaryKhz = 0
		} : s);
		int start = s.LastGoodKhz + step;
		yield return new TuneIntent.PlanSweep(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bfb(), start, ceiling, step);
		int deepened = 0;
		int eff = s.LastGoodKhz;
		bool exhausted = false;
		float? prevMv = null;
		float? prevW = null;
		double prevScore = 0.0;
		int noDrop = 0;
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler;
		for (int probe = start; probe <= ceiling; probe += step)
		{
			yield return new TuneIntent.SetLevers(new LeverSet(probe, s.LockMhz, 0, 0, 0, 0), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gey());
			if (!ctx.LeversSeated)
			{
				break;
			}
			yield return new TuneIntent.Say(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eOQ(), 5);
			int benchSeconds = tuneUv.BenchSeconds;
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(13, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.geZ());
			defaultInterpolatedStringHandler.AppendFormatted(probe / 1000);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aeb());
			yield return new TuneIntent.Bench(benchSeconds, Sampled: true, defaultInterpolatedStringHandler.ToStringAndClear());
			BenchObserved bench = ctx.Bench;
			bool flag = !mut.HasFlag(Mutation.UvProbeIgnoresArtifact) && golden.Length > 0 && bench.Hash.Length > 0 && bench.Hash != golden;
			if (bench.Died || flag || bench.Score < probeFloor)
			{
				break;
			}
			deepened++;
			eff = probe;
			float? num = bench.Mv ?? bench.PeakMv;
			if (stockMv.HasValue)
			{
				int valueOrDefault2 = stockMv.GetValueOrDefault();
				if (num.HasValue)
				{
					float valueOrDefault3 = num.GetValueOrDefault();
					if ((float)valueOrDefault2 > valueOrDefault3)
					{
						curve.Add((probe, (int)Math.Round((float)valueOrDefault2 - valueOrDefault3)));
					}
				}
			}
			if (!(s.ScoreGainFactor > 0.0) || mut.HasFlag(Mutation.UvNoExhaustionGuard))
			{
				continue;
			}
			int num2;
			if (num.HasValue)
			{
				float valueOrDefault4 = num.GetValueOrDefault();
				if (prevMv.HasValue)
				{
					num2 = ((prevMv.GetValueOrDefault() - valueOrDefault4 >= (float)s.MvFloor) ? 1 : 0);
					goto IL_0ab1;
				}
			}
			num2 = 0;
			goto IL_0ab1;
			IL_0ab1:
			bool flag2 = (byte)num2 != 0;
			float? watt = bench.Watt;
			int num3;
			if (watt.HasValue)
			{
				float valueOrDefault5 = watt.GetValueOrDefault();
				if (prevW.HasValue)
				{
					num3 = (((double)(prevW.GetValueOrDefault() - valueOrDefault5) >= s.PowerFloor) ? 1 : 0);
					goto IL_0b07;
				}
			}
			num3 = 0;
			goto IL_0b07;
			IL_0b07:
			bool flag3 = (byte)num3 != 0;
			bool flag4 = prevScore > 0.0 && bench.Score > prevScore * s.ScoreGainFactor;
			if (prevMv.HasValue || prevW.HasValue)
			{
				if (!flag2 && !flag3 && !flag4)
				{
					int num4 = noDrop + 1;
					noDrop = num4;
					if (num4 >= 2)
					{
						yield return new TuneIntent.Say(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eOq(), 5);
						exhausted = true;
						break;
					}
				}
				else
				{
					noDrop = 0;
				}
			}
			watt = bench.Watt;
			if (watt.HasValue)
			{
				float valueOrDefault6 = watt.GetValueOrDefault();
				prevW = valueOrDefault6;
			}
			if (num.HasValue)
			{
				float valueOrDefault7 = num.GetValueOrDefault();
				prevMv = valueOrDefault7;
			}
			prevScore = bench.Score;
		}
		string axis = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bfb();
		int steps = deepened;
		bool degenerate = deepened == 0 && !mut.HasFlag(Mutation.NoDegenerateReport);
		string why;
		if (deepened != 0)
		{
			if (!exhausted)
			{
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(16, 1);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gez());
				defaultInterpolatedStringHandler.AppendFormatted(eff / 1000);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aeb());
				why = defaultInterpolatedStringHandler.ToStringAndClear();
			}
			else
			{
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(27, 1);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gFA());
				defaultInterpolatedStringHandler.AppendFormatted(eff / 1000);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aeb());
				why = defaultInterpolatedStringHandler.ToStringAndClear();
			}
		}
		else
		{
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(36, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gFa());
			defaultInterpolatedStringHandler.AppendFormatted(ceiling / 1000);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gFB());
			defaultInterpolatedStringHandler.AppendFormatted(start / 1000);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aeb());
			why = defaultInterpolatedStringHandler.ToStringAndClear();
		}
		yield return new TuneIntent.ClosePhase(axis, steps, degenerate, why);
		ShippedOffsetKhz shipped = new ShippedOffsetKhz(mut.HasFlag(Mutation.MarginAppliedTwice) ? Math.Max(0, eff - 30000) : GpuTuneService.UvDeepeningMarginKhz(eff, s.LastGoodKhz, s.Level, tuneAll.Margin));
		string curveText = Render(curve);
		LeverSet gateLevers = new LeverSet(shipped.Khz, s.LockMhz, 0, 0, 0, 0);
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(27, 1);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ged());
		defaultInterpolatedStringHandler.AppendFormatted(40);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dKx());
		yield return new TuneIntent.Say(defaultInterpolatedStringHandler.ToStringAndClear(), 6);
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(25, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gFb());
		defaultInterpolatedStringHandler.AppendFormatted(shipped.Khz / 1000);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gEZ());
		defaultInterpolatedStringHandler.AppendFormatted(s.LockMhz);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aeb());
		yield return new TuneIntent.HardGate(gateLevers, gateFloor, golden, defaultInterpolatedStringHandler.ToStringAndClear());
		TuneObs.Gate gate = ctx.Gate;
		BenchObserved? soak = null;
		string rejected = null;
		if ((object)gate != null && gate.LeverNotSeated && !mut.HasFlag(Mutation.GateIgnoresLeverSeat))
		{
			rejected = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bFu();
		}
		else if ((object)gate != null && !gate.Ok)
		{
			if (shipped.Khz <= 0)
			{
				rejected = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gFC();
			}
			else
			{
				int val = (mut.HasFlag(Mutation.UvBackOffFloorIsOneBin) ? 15000 : Math.Max(s.LastGoodKhz, 15000));
				ShippedOffsetKhz keep = new ShippedOffsetKhz(Math.Max(val, shipped.Khz - 15000));
				LeverSet retryLevers = new LeverSet(keep.Khz, s.LockMhz, 0, 0, 0, 0);
				if (retryLevers == gateLevers && !mut.HasFlag(Mutation.AllowIdenticalGateRetry))
				{
					rejected = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bFt();
				}
				else
				{
					yield return new TuneIntent.Say(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.geE(), 5);
					defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(22, 1);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gFb());
					defaultInterpolatedStringHandler.AppendFormatted(keep.Khz / 1000);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gzt());
					yield return new TuneIntent.HardGate(retryLevers, gateFloor, golden, defaultInterpolatedStringHandler.ToStringAndClear());
					TuneObs.Gate gate2 = ctx.Gate;
					if ((object)gate2 != null && gate2.Ok)
					{
						shipped = keep;
						soak = gate2.Soak;
					}
					else
					{
						rejected = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BoQ();
					}
				}
			}
		}
		else if ((object)gate != null && gate.Ok)
		{
			soak = gate.Soak;
		}
		if (rejected != null)
		{
			ctx.Uv = new UvOutcome(Accepted: false, 0, s.LockMhz, lockUnverified, curveText, s.MvFloor, 0, rejected, null, lockedRef, NoLockPath: false);
			if (s.Terminal)
			{
				yield return new TuneIntent.Finish(new ShippedOffsetKhz(0), curveText, s.MvFloor, 0, lockUnverified, rejected);
			}
			yield break;
		}
		float? num5 = soak?.Mv ?? soak?.PeakMv;
		if (!mut.HasFlag(Mutation.NoShippedPointFromSoak) && stockMv.HasValue)
		{
			int valueOrDefault8 = stockMv.GetValueOrDefault();
			if (num5.HasValue)
			{
				float valueOrDefault9 = num5.GetValueOrDefault();
				if ((float)valueOrDefault8 > valueOrDefault9 && curve.All(((int Khz, int Drop) c) => c.Khz != shipped.Khz))
				{
					curve.Add((shipped.Khz, (int)Math.Round((float)valueOrDefault8 - valueOrDefault9)));
					curveText = Render(curve);
				}
			}
		}
		WalkDownRef walkRef = new WalkDownRef(mut.HasFlag(Mutation.WalkDownRefIsPreMargin) ? eff : shipped.Khz);
		if (stockMv.HasValue)
		{
			int probe = stockMv.GetValueOrDefault();
			if (LadderNeedsMore(curveText, walkRef, s.MvFloor) && (!mut.HasFlag(Mutation.WalkDownNeedsNonEmptyCurve) || curve.Count > 0))
			{
				yield return new TuneIntent.Say(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gFc(), 5);
				int probe2 = ((curve.Count > 0) ? curve.Min(((int Khz, int Drop) c) => c.Khz) : (walkRef.Khz + 15000));
				int walked = 0;
				yield return new TuneIntent.PlanSweep(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gFD(), probe2 - 15000, 15000, 15000);
				int down = probe2 - 15000;
				while (down >= 15000 && walked < WalkDownMaxStepsFor(tuneUv))
				{
					yield return new TuneIntent.SetLevers(new LeverSet(down, s.LockMhz, 0, 0, 0, 0), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gFd());
					if (ctx.LeversSeated)
					{
						int benchSeconds2 = tuneUv.BenchSeconds;
						defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(18, 1);
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gFE());
						defaultInterpolatedStringHandler.AppendFormatted(down / 1000);
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aeb());
						yield return new TuneIntent.Bench(benchSeconds2, Sampled: true, defaultInterpolatedStringHandler.ToStringAndClear());
						BenchObserved bench2 = ctx.Bench;
						if (bench2.Died)
						{
							break;
						}
						float? num6 = bench2.Mv ?? bench2.PeakMv;
						if (!num6.HasValue)
						{
							break;
						}
						float valueOrDefault10 = num6.GetValueOrDefault();
						if ((float)probe <= valueOrDefault10)
						{
							break;
						}
						if (curve.All(((int Khz, int Drop) x) => x.Khz != down))
						{
							curve.Add((down, (int)Math.Round((float)probe - valueOrDefault10)));
						}
						curveText = Render(curve);
						if (!LadderNeedsMore(curveText, walkRef, s.MvFloor))
						{
							break;
						}
					}
					down -= 15000;
					walked++;
				}
				yield return new TuneIntent.ClosePhase(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gFD(), walked, walked == 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gFe());
			}
		}
		if (s.LockMhz == 0)
		{
			PowerCapPhase.Setup? capSetup2 = s.CapSetup;
			if (capSetup2.HasValue)
			{
				PowerCapPhase.Setup valueOrDefault11 = capSetup2.GetValueOrDefault();
				foreach (TuneIntent item4 in PowerCapPhase.Run(ctx, valueOrDefault11 with
				{
					ShippedOffsetKhz = shipped.Khz,
					Golden = golden
				}))
				{
					yield return item4;
				}
			}
		}
		int ladderRungs = CountRungs(curveText, shipped, s.MvFloor);
		string note = ((!GpuTuneService.CurveDropAt(curveText, shipped.Khz).HasValue) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gFF() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT());
		ctx.Uv = new UvOutcome(Accepted: true, shipped.Khz, s.LockMhz, lockUnverified, curveText, s.MvFloor, ladderRungs, note, soak, lockedRef, NoLockPath: false);
		if (s.Terminal)
		{
			yield return new TuneIntent.Finish(shipped, curveText, s.MvFloor, ladderRungs, lockUnverified, note);
		}
	}

	internal static int CeilingKhz(Setup s)
	{
		return GpuTuneService.UvDeepeningCeilingKhz((s.MaxScanKhz > 0) ? s.MaxScanKhz : (s.LastGoodKhz + 240000), s.FatalKhz, s.Level, s.RunBoundaryKhz, (s.Tuning ?? EngineTuning.Builtin).Margin);
	}

	internal static int CountRungs(string curve, ShippedOffsetKhz shipped, int mvFloor)
	{
		if (string.IsNullOrEmpty(curve) || shipped.Khz <= 0)
		{
			return 0;
		}
		List<int> list = new List<int> { shipped.Khz };
		int[] array = new int[2] { 2, 1 };
		foreach (int level in array)
		{
			int? num = LadderOracleBridge(curve, level, shipped.Khz, mvFloor);
			if (num.HasValue)
			{
				int x = num.GetValueOrDefault();
				if (list.All((int p) => x < p))
				{
					list.Add(x);
				}
			}
		}
		return list.Count;
	}

	private static int? LadderOracleBridge(string curve, int level, int shippedKhz, int mvFloor)
	{
		return GpuTuneService.NvUvOffsetForLevel(curve, level, shippedKhz, mvFloor);
	}

	private static bool LadderNeedsMore(string curve, WalkDownRef r, int mvFloor)
	{
		return GpuTuneService.UvWalkDownNeeded(curve, r.Khz, mvFloor);
	}

	private static string Render(List<(int Khz, int Drop)> c)
	{
		return string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.PZ(), c.OrderByDescending(((int Khz, int Drop) x) => x.Khz).Select(delegate((int Khz, int Drop) x)
		{
			IFormatProvider invariantCulture = CultureInfo.InvariantCulture;
			DefaultInterpolatedStringHandler handler = new DefaultInterpolatedStringHandler(1, 2, invariantCulture);
			handler.AppendFormatted(x.Khz);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CU());
			handler.AppendFormatted(x.Drop);
			return string.Create(invariantCulture, ref handler);
		}));
	}
}
