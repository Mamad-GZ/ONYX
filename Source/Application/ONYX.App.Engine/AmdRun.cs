using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using ONYX.App.Services;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Engine;

internal static class AmdRun
{
	internal readonly record struct Setup(bool WarmUp, int WarmUpFanPct, GpuTuneService.NoiseFloor StoredNoise, bool FanPinned, int Level, bool HasTempSensor, bool HasVoltLever, int UvFloorMv, int UvStepMv, bool HasPowerLever, int PowerMaxPct, bool PowerOpenIsFatalHere, int PowerFloorPct, int FmaxCeilingMhz, int StepMhz, int FatalMhz, int AnchorMhz, int DriverFloorDelta, EngineTuning? Tuning = null, bool VoltLeverIsOffset = false, bool FactoryPowerForSweep = false, int StockTopClockMhz = 0, bool MaxCoolDiedBefore = false, int MaxCoolDiedUvMv = 0)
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
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gaT());
			builder.Append(WarmUp.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gat());
			builder.Append(WarmUpFanPct.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gaU());
			builder.Append(StoredNoise);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gau());
			builder.Append(FanPinned.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GAB());
			builder.Append(Level.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gaV());
			builder.Append(HasTempSensor.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gav());
			builder.Append(HasVoltLever.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gAs());
			builder.Append(UvFloorMv.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gaW());
			builder.Append(UvStepMv.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gaw());
			builder.Append(HasPowerLever.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gaX());
			builder.Append(PowerMaxPct.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gax());
			builder.Append(PowerOpenIsFatalHere.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gAS());
			builder.Append(PowerFloorPct.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gaY());
			builder.Append(FmaxCeilingMhz.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gzb());
			builder.Append(StepMhz.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GzD());
			builder.Append(FatalMhz.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gzc());
			builder.Append(AnchorMhz.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GZN());
			builder.Append(DriverFloorDelta.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GZQ());
			builder.Append(Tuning.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gay());
			builder.Append(VoltLeverIsOffset.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gaZ());
			builder.Append(FactoryPowerForSweep.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gze());
			builder.Append(StockTopClockMhz.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gaz());
			builder.Append(MaxCoolDiedBefore.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gBA());
			builder.Append(MaxCoolDiedUvMv.ToString());
			return true;
		}
	}

	internal readonly record struct Outcome(BaselinePhase.Outcome? Cold, BaselinePhase.Outcome? Hot, int UvCapMv, bool LeverDead, string UvWhy, BenchObserved? UvSoak, double UvFinalScore, bool PlOpened, int PerfPlPct, BenchObserved? StockPowerBench, int LastGoodMhz, double LastGoodScore, BenchObserved? PerfObs, bool PinBroken)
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
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gBa());
			builder.Append(Cold.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GtG());
			builder.Append(Hot.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GzC());
			builder.Append(UvCapMv.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gBB());
			builder.Append(LeverDead.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gBb());
			builder.Append((object?)UvWhy);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gBC());
			builder.Append(UvSoak.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gBc());
			builder.Append(UvFinalScore.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gBD());
			builder.Append(PlOpened.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gBd());
			builder.Append(PerfPlPct.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gBE());
			builder.Append(StockPowerBench.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gzj());
			builder.Append(LastGoodMhz.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GzK());
			builder.Append(LastGoodScore.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gBe());
			builder.Append(PerfObs.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.esv());
			builder.Append(PinBroken.ToString());
			return true;
		}
	}

	internal static class PhasePlan
	{
		internal readonly record struct Regime(bool StockOk, bool ClockOk, bool HasVoltLever, bool HasPowerLever, bool PowerFloorOpen, bool UvAccepted, bool LeverDead, bool BoughtClock, bool? ClockCoolAccepted, bool StockLimited = false)
		{
			[CompilerGenerated]
			public override string ToString()
			{
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gKa());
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
				builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gKB());
				builder.Append(StockOk.ToString());
				builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gKb());
				builder.Append(ClockOk.ToString());
				builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gav());
				builder.Append(HasVoltLever.ToString());
				builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gaw());
				builder.Append(HasPowerLever.ToString());
				builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gKC());
				builder.Append(PowerFloorOpen.ToString());
				builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gCF());
				builder.Append(UvAccepted.ToString());
				builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gBB());
				builder.Append(LeverDead.ToString());
				builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gBq());
				builder.Append(BoughtClock.ToString());
				builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gKc());
				builder.Append(ClockCoolAccepted.ToString());
				builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gKD());
				builder.Append(StockLimited.ToString());
				return true;
			}
		}

		internal static bool Uv(Regime r)
		{
			return r.StockOk;
		}

		internal static bool MaxCool(Regime r)
		{
			if (r.UvAccepted && r.ClockOk)
			{
				return r.StockOk;
			}
			return false;
		}

		internal static bool ClockCool(Regime r)
		{
			if (!MaxCool(r) && r.LeverDead && r.ClockOk)
			{
				return r.StockOk;
			}
			return false;
		}

		internal static bool Paired(Regime r)
		{
			if ((r.LeverDead || r.BoughtClock) && r.HasVoltLever && r.ClockOk && r.StockOk && !r.ClockCoolAccepted.GetValueOrDefault())
			{
				return !r.StockLimited;
			}
			return false;
		}

		internal static bool PairedEarly(Regime r)
		{
			if (Paired(r) && r.BoughtClock)
			{
				return r.UvAccepted;
			}
			return false;
		}

		internal static bool PowerCool(Regime r)
		{
			if ((r.ClockCoolAccepted == false || r.BoughtClock) && r.HasPowerLever && r.PowerFloorOpen)
			{
				return r.StockOk;
			}
			return false;
		}

		internal static Regime Of(TuneCtx ctx, Setup s)
		{
			BaselinePhase.Outcome? outcome = ctx.Amd?.Hot;
			double num = outcome?.Score ?? 0.0;
			float? num2 = outcome?.Last.Mhz;
			bool stockOk = num > 0.0 && outcome.HasValue;
			int num3 = ((num2.HasValue && num2.GetValueOrDefault() > 100f) ? 1 : 0);
			bool hasVoltLever = s.HasVoltLever;
			bool hasPowerLever = s.HasPowerLever;
			bool powerFloorOpen = s.PowerFloorPct < 0;
			Outcome? amd = ctx.Amd;
			return new Regime(stockOk, (byte)num3 != 0, hasVoltLever, hasPowerLever, powerFloorOpen, amd.HasValue && amd.GetValueOrDefault().UvCapMv < 0, ctx.Amd?.LeverDead ?? false, ctx.AmdUv?.BoughtClock ?? false, ctx.AmdClockCool?.Accepted, ctx.StockLimited != null);
		}
	}

	internal static IEnumerable<TuneIntent> Run(TuneCtx ctx, Setup s, TuneEngine.Mutation mut = TuneEngine.Mutation.None)
	{
		ctx.Tuning = s.Tuning;
		if (s.WarmUp)
		{
			foreach (TuneIntent item in TuneEngine.WarmUp(ctx, s.WarmUpFanPct, mut, s.Tuning))
			{
				yield return item;
			}
		}
		BaselinePhase.Outcome? cold = null;
		foreach (TuneIntent item2 in BaselinePhase.Run(ctx, new BaselinePhase.Setup(LeverSet.Stock, (s.Tuning ?? EngineTuning.Builtin).Base.Runs, (s.Tuning ?? EngineTuning.Builtin).Base.BenchSeconds, s.StoredNoise, s.FanPinned, GateOnNoise: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dl(), 2, Optional: false, s.Tuning, AbortReason.LeverNotSeated, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()), delegate(BaselinePhase.Outcome x)
		{
			cold = x;
		}, mut))
		{
			yield return item2;
		}
		if (!cold.HasValue)
		{
			yield break;
		}
		BaselinePhase.Outcome c0 = cold.GetValueOrDefault();
		string golden = c0.Golden;
		BaselinePhase.Outcome? hot = null;
		if (s.HasVoltLever && s.HasTempSensor)
		{
			foreach (TuneIntent item3 in BaselinePhase.Run(ctx, new BaselinePhase.Setup(LeverSet.Stock, (s.Tuning ?? EngineTuning.Builtin).Base.Runs, (s.Tuning ?? EngineTuning.Builtin).Base.BenchSeconds, s.StoredNoise, s.FanPinned, GateOnNoise: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CXf(), 3, Optional: true, s.Tuning, AbortReason.LeverNotSeated, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()), delegate(BaselinePhase.Outcome x)
			{
				hot = x;
			}, mut))
			{
				yield return item3;
			}
		}
		double stockHot = hot?.Score ?? 0.0;
		GpuTuneService.NoiseFloor noise = hot?.Noise ?? c0.Noise;
		float? voltStock = hot?.Last.Mv ?? hot?.Last.PeakMv;
		float? stockClock = hot?.Last.Mhz;
		bool stockLimited = ctx.StockLimited != null && !mut.HasFlag(TuneEngine.Mutation.AmdRunIgnoresStockLimited);
		int uvCap = 0;
		bool leverDead = false;
		bool boughtClock = false;
		bool voltageVeto = true;
		string uvWhy = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kw();
		BenchObserved? uvSoak = null;
		double uvFinal = 0.0;
		bool stockOk = stockHot > 0.0 && hot.HasValue;
		int num = ((stockClock.HasValue && stockClock.GetValueOrDefault() > 100f) ? 1 : 0);
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler;
		if (PhasePlan.Uv(new PhasePlan.Regime(stockOk, (byte)num != 0, s.HasVoltLever, s.HasPowerLever, s.PowerFloorPct < 0, UvAccepted: false, LeverDead: false, BoughtClock: false, null, stockLimited)))
		{
			foreach (TuneIntent item4 in AmdUvPhase.Run(ctx, new AmdUvPhase.Setup(s.UvFloorMv, s.UvStepMv, stockHot, noise.UnstableRatio, s.Level, voltStock, stockClock, noise.MvFloor, hot?.Last.Watt, noise.PowerFloor, noise.ScoreGainFactor), mut))
			{
				yield return item4;
			}
			AmdUvPhase.Outcome value = ctx.AmdUv.Value;
			leverDead = value.LeverDead;
			boughtClock = value.BoughtClock;
			voltageVeto = (!boughtClock && !s.VoltLeverIsOffset) || mut.HasFlag(TuneEngine.Mutation.AmdRunVetoIgnoresLeverRegime);
			int cap = value.CapMv;
			if (leverDead)
			{
				cap = 0;
				uvWhy = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CrF();
			}
			if (cap < 0 && voltageVeto && GpuTuneService.UvCapAboveAdaptive(voltStock, AmdUvPhase.MeasuredAt(value.Curve, cap)))
			{
				yield return new TuneIntent.Say(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gBF(), 3);
				cap = 0;
				leverDead = true;
				uvWhy = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bop();
			}
			if (cap < 0)
			{
				double floor = HardGateFloor.Undervolt(stockHot, noise.UnstableRatio);
				LeverSet levers = new LeverSet(0, 0, 0, 0, cap, 0);
				string golden2 = golden;
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(16, 1);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gBf());
				defaultInterpolatedStringHandler.AppendFormatted(cap);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.adz());
				yield return new TuneIntent.HardGate(levers, floor, golden2, defaultInterpolatedStringHandler.ToStringAndClear());
				TuneObs.Gate gate = ctx.Gate;
				if (gate.LeverNotSeated)
				{
					uvWhy = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BoR();
				}
				else if (gate.Ok)
				{
					uvCap = cap;
					uvSoak = gate.Soak;
					uvFinal = gate.Soak.Score;
					uvWhy = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BkV();
				}
				else
				{
					int back = Math.Min(0, cap + s.UvStepMv);
					if (back >= 0 || mut.HasFlag(TuneEngine.Mutation.AmdRunUvNoRetry))
					{
						uvWhy = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Boq();
					}
					else
					{
						defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(43, 1);
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gBG());
						defaultInterpolatedStringHandler.AppendFormatted(back);
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.adz());
						yield return new TuneIntent.Say(defaultInterpolatedStringHandler.ToStringAndClear(), 3);
						LeverSet levers2 = new LeverSet(0, 0, 0, 0, back, 0);
						string golden3 = golden;
						defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(24, 1);
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gBf());
						defaultInterpolatedStringHandler.AppendFormatted(back);
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gBg());
						yield return new TuneIntent.HardGate(levers2, floor, golden3, defaultInterpolatedStringHandler.ToStringAndClear());
						TuneObs.Gate gate2 = ctx.Gate;
						if (gate2.LeverNotSeated)
						{
							uvWhy = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bor();
						}
						else if (gate2.Ok)
						{
							uvCap = back;
							uvSoak = gate2.Soak;
							uvFinal = gate2.Soak.Score;
							uvWhy = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Crt();
						}
						else
						{
							uvWhy = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BoQ();
						}
					}
				}
			}
		}
		bool stockOk2 = stockHot > 0.0 && hot.HasValue;
		int num2 = ((stockClock.HasValue && stockClock.GetValueOrDefault() > 100f) ? 1 : 0);
		PhasePlan.Regime regime = new PhasePlan.Regime(stockOk2, (byte)num2 != 0, s.HasVoltLever, s.HasPowerLever, s.PowerFloorPct < 0, uvCap < 0, leverDead, boughtClock, null, stockLimited);
		bool pairedEarly = PhasePlan.PairedEarly(regime);
		if (pairedEarly)
		{
			foreach (TuneIntent item5 in PairedPhase())
			{
				yield return item5;
			}
		}
		AmdPairedPhase.Outcome? outcome;
		AmdPairedPhase.Outcome? amdPaired;
		if (!pairedEarly)
		{
			outcome = null;
		}
		else
		{
			amdPaired = ctx.AmdPaired;
			if (amdPaired.HasValue)
			{
				AmdPairedPhase.Outcome valueOrDefault = amdPaired.GetValueOrDefault();
				if (valueOrDefault.Accepted)
				{
					outcome = valueOrDefault;
					goto IL_1b7c;
				}
			}
			outcome = null;
		}
		goto IL_1b7c;
		IL_0e79:
		AmdCombinedPhase.Outcome outcome2 = default(AmdCombinedPhase.Outcome);
		string text;
		string text2;
		bool flag;
		string[] obj = new string[11]
		{
			text,
			text2,
			flag ? (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gBK() + outcome2.Why + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cY()) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dhs(),
			(uvCap < 0) ? (uvCap + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.adz()) : (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gBk() + uvWhy),
			null,
			null,
			null,
			null,
			null,
			null
		};
		AmdMaxCoolPhase.Outcome? amdMaxCool = ctx.AmdMaxCool;
		string text3;
		if (amdMaxCool.HasValue)
		{
			AmdMaxCoolPhase.Outcome valueOrDefault2 = amdMaxCool.GetValueOrDefault();
			text3 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dhF() + (valueOrDefault2.Accepted ? (valueOrDefault2.FmaxDeltaMhz + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aeb()) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Duj());
		}
		else
		{
			text3 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		}
		obj[5] = text3;
		AmdClockCoolPhase.Outcome? amdClockCool = ctx.AmdClockCool;
		string text4;
		if (amdClockCool.HasValue)
		{
			AmdClockCoolPhase.Outcome valueOrDefault3 = amdClockCool.GetValueOrDefault();
			text4 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gBL() + (valueOrDefault3.Accepted ? (valueOrDefault3.DeltaMhz + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aeb()) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Duj());
		}
		else
		{
			text4 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		}
		obj[6] = text4;
		amdPaired = ctx.AmdPaired;
		string text7;
		if (amdPaired.HasValue)
		{
			AmdPairedPhase.Outcome valueOrDefault4 = amdPaired.GetValueOrDefault();
			string text5 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gBl();
			string text6;
			if (!valueOrDefault4.Accepted)
			{
				text6 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Duj();
			}
			else
			{
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(6, 2);
				defaultInterpolatedStringHandler.AppendFormatted(valueOrDefault4.UvMv);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gaD());
				defaultInterpolatedStringHandler.AppendFormatted(valueOrDefault4.PinKind);
				text6 = defaultInterpolatedStringHandler.ToStringAndClear();
			}
			text7 = text5 + text6;
		}
		else
		{
			text7 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		}
		obj[7] = text7;
		AmdPowerCoolPhase.Outcome? amdPowerCool = ctx.AmdPowerCool;
		string text8;
		if (amdPowerCool.HasValue)
		{
			AmdPowerCoolPhase.Outcome valueOrDefault5 = amdPowerCool.GetValueOrDefault();
			text8 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gBM() + (valueOrDefault5.Accepted ? (valueOrDefault5.PowerPct + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BUR()) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Duj());
		}
		else
		{
			text8 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		}
		obj[8] = text8;
		obj[9] = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.efo();
		ref string reference = ref obj[10];
		bool plOpened;
		int num3;
		object obj2 = ((!plOpened) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ayl() : ((num3 > 0) ? (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.rJ() + num3 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BUR()) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gBm()));
		reference = (string)obj2;
		string note = string.Concat(obj);
		int lastGood;
		yield return new TuneIntent.Finish(new ShippedOffsetKhz(lastGood * 1000), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), 0, 0, LockUnverified: false, note);
		yield break;
		IL_1b7c:
		AmdPairedPhase.Outcome? outcome3 = outcome;
		if (PhasePlan.MaxCool(regime) && stockClock.HasValue)
		{
			float valueOrDefault6 = stockClock.GetValueOrDefault();
			if (hot.HasValue)
			{
				BaselinePhase.Outcome valueOrDefault7 = hot.GetValueOrDefault();
				foreach (TuneIntent item6 in AmdMaxCoolPhase.Run(ctx, new AmdMaxCoolPhase.Setup(valueOrDefault6, s.DriverFloorDelta, uvCap, stockHot, pairedEarly ? outcome3?.PowerW : uvSoak?.Watt, pairedEarly ? outcome3?.TempC : uvSoak?.EdgeC, valueOrDefault7.Last.Watt, valueOrDefault7.Last.EdgeC, noise.PowerFloor, noise.TempFloor, 0, voltStock, golden, Gate: true, s.Tuning, s.MaxCoolDiedBefore, s.MaxCoolDiedUvMv), mut))
				{
					yield return item6;
				}
				goto IL_1157;
			}
		}
		if (PhasePlan.ClockCool(regime) && !mut.HasFlag(TuneEngine.Mutation.AmdRunMaxCoolsWithDeadLever) && stockClock.HasValue)
		{
			float valueOrDefault8 = stockClock.GetValueOrDefault();
			if (hot.HasValue)
			{
				BaselinePhase.Outcome valueOrDefault9 = hot.GetValueOrDefault();
				foreach (TuneIntent item7 in AmdClockCoolPhase.Run(ctx, new AmdClockCoolPhase.Setup(valueOrDefault8, s.DriverFloorDelta, stockHot, valueOrDefault9.Last.Watt, valueOrDefault9.Last.EdgeC, voltStock, valueOrDefault9.Last.PeakHotC, noise.PowerFloor, noise.TempFloor, 0, golden, Gate: true, s.Tuning, voltageVeto), mut))
				{
					yield return item7;
				}
				goto IL_1157;
			}
		}
		if (leverDead && mut.HasFlag(TuneEngine.Mutation.AmdRunMaxCoolsWithDeadLever) && stockClock.HasValue)
		{
			float valueOrDefault10 = stockClock.GetValueOrDefault();
			if (valueOrDefault10 > 100f && hot.HasValue)
			{
				BaselinePhase.Outcome valueOrDefault11 = hot.GetValueOrDefault();
				foreach (TuneIntent item8 in AmdMaxCoolPhase.Run(ctx, new AmdMaxCoolPhase.Setup(valueOrDefault10, s.DriverFloorDelta, 0, stockHot, null, null, valueOrDefault11.Last.Watt, valueOrDefault11.Last.EdgeC, noise.PowerFloor, noise.TempFloor, 0, voltStock, golden, Gate: true, s.Tuning), mut))
				{
					yield return item8;
				}
			}
		}
		goto IL_1157;
		IL_1157:
		if (!pairedEarly)
		{
			foreach (TuneIntent item9 in PairedPhase())
			{
				yield return item9;
			}
		}
		if (PhasePlan.PowerCool(regime with
		{
			ClockCoolAccepted = ctx.AmdClockCool?.Accepted
		}) && hot.HasValue)
		{
			BaselinePhase.Outcome valueOrDefault12 = hot.GetValueOrDefault();
			foreach (TuneIntent item10 in AmdPowerCoolPhase.Run(ctx, new AmdPowerCoolPhase.Setup(s.PowerFloorPct, stockHot, valueOrDefault12.Last.Watt, valueOrDefault12.Last.EdgeC, valueOrDefault12.Last.PeakHotC, voltStock, noise.PowerFloor, noise.TempFloor, 20, golden, Gate: true, s.Tuning, voltageVeto), mut))
			{
				yield return item10;
			}
		}
		plOpened = false;
		AmdCombinedPhase.Outcome? comb0 = null;
		if (!stockLimited)
		{
			if (s.HasPowerLever)
			{
				if (s.PowerOpenIsFatalHere && !mut.HasFlag(TuneEngine.Mutation.AmdRunIgnoresPowerFatal))
				{
					yield return new TuneIntent.Say(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gBH(), 5);
				}
				else if (s.FactoryPowerForSweep)
				{
					if (s.Level > 1)
					{
						yield return new TuneIntent.Say(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gBh(), 5);
					}
				}
				else if (s.Level > 1)
				{
					yield return new TuneIntent.SetLevers(new LeverSet(0, 0, 0, 0, uvCap, s.PowerMaxPct), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fbx());
					plOpened = ctx.LeversSeated;
				}
			}
			foreach (TuneIntent item11 in AmdCombinedPhase.Run(ctx, new AmdCombinedPhase.Setup(0.0, s.FmaxCeilingMhz, s.StepMhz, uvCap, plOpened ? s.PowerMaxPct : 0, golden, s.Level, s.AnchorMhz, s.FatalMhz, noise.ScoreGainFactor, BenchBase: true, 5, s.Tuning, s.FactoryPowerForSweep && !plOpened, s.StockTopClockMhz), mut))
			{
				yield return item11;
			}
			comb0 = ctx.AmdCombined.Value;
		}
		else
		{
			yield return new TuneIntent.Say(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gBI(), 5);
		}
		lastGood = comb0?.LastGoodMhz ?? 0;
		double lastGoodScore = ((lastGood > 0) ? comb0.Value.LastGoodScore : (comb0?.BaseScore ?? 0.0));
		BenchObserved? perfObs = ((lastGood > 0) ? comb0.Value.Perf : comb0?.Base);
		num3 = 0;
		BenchObserved? sp = null;
		if (s.HasPowerLever && s.Level > 1 && plOpened)
		{
			yield return new TuneIntent.SetLevers(new LeverSet(lastGood * 1000, 0, 0, 0, uvCap, 0), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fbz());
			if (!ctx.LeversSeated)
			{
				num3 = GpuTuneService.DecidePerfPowerPct(new GpuTuneService.PowerCapDecisionInput(BenchUsable: false, 0.0, lastGoodScore, noise.ScoreGainFactor, s.FanPinned, s.PowerMaxPct));
			}
			else
			{
				yield return new TuneIntent.Say(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gBi(), 6);
				yield return new TuneIntent.Bench(10, Sampled: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fbz());
				BenchObserved bench = ctx.Bench;
				bool flag2 = bench.Score > 0.0 && (golden.Length <= 0 || bench.Hash.Length <= 0 || !(bench.Hash != golden));
				bool flag3 = c0.Last.PinBroken || (hot?.Last.PinBroken ?? false) || bench.PinBroken;
				num3 = GpuTuneService.DecidePerfPowerPct(new GpuTuneService.PowerCapDecisionInput(flag2, bench.Score, lastGoodScore, noise.ScoreGainFactor, s.FanPinned && !flag3, s.PowerMaxPct));
				sp = bench;
				if (num3 == 0 && flag2)
				{
					lastGoodScore = bench.Score;
					perfObs = bench;
				}
			}
		}
		bool pinBroken = c0.Last.PinBroken || (hot?.Last.PinBroken ?? false) || (perfObs?.PinBroken ?? false);
		ctx.Amd = new Outcome(cold, hot, uvCap, leverDead, uvWhy, uvSoak, uvFinal, plOpened, num3, sp, lastGood, lastGoodScore, perfObs, pinBroken);
		text = (stockLimited ? (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gBJ() + ctx.StockLimited + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.TK()) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(12, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BmR());
		defaultInterpolatedStringHandler.AppendFormatted(lastGood);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.djC());
		defaultInterpolatedStringHandler.AppendFormatted(comb0?.GateWhy ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gBj());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
		text2 = defaultInterpolatedStringHandler.ToStringAndClear();
		if (comb0.HasValue)
		{
			string why = comb0.GetValueOrDefault().Why;
			if (why == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aSI() || why == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aSh() || why == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Crq())
			{
				flag = true;
				goto IL_0e79;
			}
		}
		flag = false;
		goto IL_0e79;
		IEnumerable<TuneIntent> PairedPhase()
		{
			if (PhasePlan.Paired(regime with
			{
				ClockCoolAccepted = ctx.AmdClockCool?.Accepted
			}) && stockClock.HasValue)
			{
				float valueOrDefault13 = stockClock.GetValueOrDefault();
				if (hot.HasValue)
				{
					BaselinePhase.Outcome valueOrDefault14 = hot.GetValueOrDefault();
					foreach (TuneIntent item12 in AmdPairedPhase.Run(ctx, new AmdPairedPhase.Setup(valueOrDefault13, s.DriverFloorDelta, s.PowerFloorPct, stockHot, valueOrDefault14.Last.Watt, valueOrDefault14.Last.EdgeC, valueOrDefault14.Last.PeakHotC, voltStock, s.UvFloorMv, UvFloorPowerPinMv: (!boughtClock) ? s.UvFloorMv : ((uvCap < 0) ? Math.Max(uvCap, s.UvFloorMv) : 0), VoltageVeto: voltageVeto, PowerFloor: noise.PowerFloor, TempFloor: noise.TempFloor, BenchSeconds: 20, Golden: golden, Gate: true, Tuning: s.Tuning), mut))
					{
						yield return item12;
					}
				}
			}
		}
	}
}
