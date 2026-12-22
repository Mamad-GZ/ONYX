using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using ONYX.App.Services;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Engine;

internal static class NvRun
{
	internal readonly record struct Setup(bool WarmUp, int WarmUpFanPct, GpuTuneService.NoiseFloor StoredNoise, bool FanPinned, int StepKhz, int MaxScanKhz, int FatalKhz, int AnchorKhz, int Level, bool HasTempSensor, PowerCapPhase.Setup? CapSetup, EngineTuning? Tuning = null)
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
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GnK());
			builder.Append(StepKhz.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gbA());
			builder.Append(MaxScanKhz.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gba());
			builder.Append(FatalKhz.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gbB());
			builder.Append(AnchorKhz.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GAB());
			builder.Append(Level.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gaV());
			builder.Append(HasTempSensor.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gEW());
			builder.Append(CapSetup.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GZQ());
			builder.Append(Tuning.ToString());
			return true;
		}
	}

	internal readonly record struct Outcome(BaselinePhase.Outcome? Cold, BaselinePhase.Outcome? Hot, int LockMhz, string UvSkip, bool ClockStuck, bool PinBroken)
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
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gCE());
			builder.Append(LockMhz.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gCe());
			builder.Append((object?)UvSkip);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gEw());
			builder.Append(ClockStuck.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.esv());
			builder.Append(PinBroken.ToString());
			return true;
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
		foreach (TuneIntent item2 in BaselinePhase.Run(ctx, new BaselinePhase.Setup(LeverSet.Stock, (s.Tuning ?? EngineTuning.Builtin).Base.Runs, (s.Tuning ?? EngineTuning.Builtin).Base.BenchSeconds, s.StoredNoise, s.FanPinned, GateOnNoise: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dl(), 2, Optional: false, s.Tuning), delegate(BaselinePhase.Outcome x)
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
		BaselinePhase.Outcome valueOrDefault = cold.GetValueOrDefault();
		string golden = valueOrDefault.Golden;
		double baseline = valueOrDefault.Score;
		GpuTuneService.NoiseFloor coldNoise = valueOrDefault.Noise;
		foreach (TuneIntent item3 in ClockScanPhase.Run(ctx, new ClockScanPhase.Setup(baseline, golden, s.StepKhz, s.MaxScanKhz, s.FatalKhz, s.AnchorKhz, s.Level, 3, s.Tuning), mut))
		{
			yield return item3;
		}
		ClockScanPhase.Outcome scan = ctx.Scan.Value;
		foreach (TuneIntent item4 in PerfGatePhase.Run(ctx, new PerfGatePhase.Setup(scan.LastGoodKhz, scan.LastGoodScore, baseline, golden, coldNoise.ScoreGainFactor, s.StepKhz, 4, s.Tuning), mut))
		{
			yield return item4;
		}
		PerfGatePhase.Outcome perf = ctx.Perf.Value;
		BaselinePhase.Outcome? hot = null;
		if (s.HasTempSensor)
		{
			foreach (TuneIntent item5 in BaselinePhase.Run(ctx, new BaselinePhase.Setup(LeverSet.Stock, (s.Tuning ?? EngineTuning.Builtin).Base.Runs, (s.Tuning ?? EngineTuning.Builtin).Base.BenchSeconds, s.StoredNoise, s.FanPinned, GateOnNoise: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CXf(), 5, !mut.HasFlag(TuneEngine.Mutation.RunHotRefDeathEndsRun), s.Tuning), delegate(BaselinePhase.Outcome x)
			{
				hot = x;
			}, mut))
			{
				yield return item5;
			}
		}
		double stockHot = hot?.Score ?? 0.0;
		GpuTuneService.NoiseFloor nvNoise = hot?.Noise ?? coldNoise;
		float? clockB = hot?.Last.Mhz;
		bool stuck = hot.HasValue && !mut.HasFlag(TuneEngine.Mutation.RunIgnoresStuckClock) && ClockReadbackTrust.Stuck(perf.TunedScore, perf.Perf?.Mhz, stockHot, clockB, (nvNoise.ScoreGainFactor - 1.0) * 100.0, (s.Tuning ?? EngineTuning.Builtin).Guard);
		int num;
		if (!stuck && stockHot > 0.0 && clockB.HasValue)
		{
			float valueOrDefault2 = clockB.GetValueOrDefault();
			if (valueOrDefault2 > 100f)
			{
				num = (int)Math.Round(valueOrDefault2);
				goto IL_09aa;
			}
		}
		num = 0;
		goto IL_09aa;
		IL_09aa:
		int lockMhz = num;
		string uvSkip = ((!s.HasTempSensor) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CPX() : ((!hot.HasValue) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CpA() : ((!stuck) ? ((lockMhz == 0) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gEX() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CPZ())));
		if (stuck)
		{
			yield return new TuneIntent.Say(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gEx(), 5);
		}
		bool pinBroken = (cold?.Last.PinBroken ?? false) || (hot?.Last.PinBroken ?? false) || (perf.Perf?.PinBroken ?? false);
		ctx.Run = new Outcome(cold, hot, lockMhz, uvSkip, stuck, pinBroken);
		if (uvSkip.Length == 0)
		{
			int offsetKhz = perf.OffsetKhz;
			int coreFatalKhz = scan.CoreFatalKhz;
			int mvFloor = (int)Math.Ceiling(nvNoise.MvFloor);
			double unstableRatio = nvNoise.UnstableRatio;
			int ceilingKhz = scan.CeilingKhz;
			int failedKhz = scan.FailedKhz;
			PowerCapPhase.Setup? capSetup = s.CapSetup;
			PowerCapPhase.Setup? capSetup2;
			if (capSetup.HasValue)
			{
				PowerCapPhase.Setup valueOrDefault3 = capSetup.GetValueOrDefault();
				capSetup2 = valueOrDefault3 with
				{
					StockHotScore = stockHot,
					ScoreGainFactor = nvNoise.ScoreGainFactor,
					FloorScore = HardGateFloor.Undervolt(stockHot, nvNoise.UnstableRatio),
					Tuning = s.Tuning
				};
			}
			else
			{
				capSetup2 = null;
			}
			foreach (TuneIntent item6 in TuneEngine.UvPhase(ctx, new TuneEngine.Setup(offsetKhz, coreFatalKhz, lockMhz, mvFloor, stockHot, unstableRatio, ceilingKhz, failedKhz, 0, capSetup2, s.Level, s.StepKhz, golden, nvNoise.ScoreGainFactor, nvNoise.PowerFloor, Terminal: false, s.Tuning), mut))
			{
				yield return item6;
			}
			TuneEngine.UvOutcome? uv = ctx.Uv;
			if (uv.HasValue)
			{
				TuneEngine.UvOutcome valueOrDefault4 = uv.GetValueOrDefault();
				if (!valueOrDefault4.NoLockPath && (valueOrDefault4.Accepted || mut.HasFlag(TuneEngine.Mutation.RunMaxCoolOnRejectedUv)) && lockMhz > 0 && hot.HasValue)
				{
					BaselinePhase.Outcome valueOrDefault5 = hot.GetValueOrDefault();
					foreach (TuneIntent item7 in MaxCoolPhase.Run(ctx, new MaxCoolPhase.Setup(valueOrDefault4.ShippedKhz, lockMhz, stockHot, valueOrDefault4.Soak?.Watt, valueOrDefault4.Soak?.EdgeC, valueOrDefault5.Last.Watt, valueOrDefault5.Last.EdgeC, (valueOrDefault4.LockedRef?.Mv ?? valueOrDefault4.LockedRef?.PeakMv) ?? valueOrDefault5.Last.Mv ?? valueOrDefault5.Last.PeakMv, nvNoise.PowerFloor, nvNoise.TempFloor, golden, s.Tuning)))
					{
						yield return item7;
					}
				}
			}
		}
		TuneEngine.UvOutcome? uv2 = ctx.Uv;
		int num2;
		if (uv2.HasValue)
		{
			TuneEngine.UvOutcome valueOrDefault6 = uv2.GetValueOrDefault();
			if (valueOrDefault6.Accepted || valueOrDefault6.NoLockPath)
			{
				num2 = valueOrDefault6.ShippedKhz;
				goto IL_0774;
			}
		}
		num2 = 0;
		goto IL_0774;
		IL_0774:
		int khz = num2;
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(12, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gCU());
		defaultInterpolatedStringHandler.AppendFormatted(perf.OffsetKhz / 1000);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.djC());
		defaultInterpolatedStringHandler.AppendFormatted(perf.Why);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
		string text = defaultInterpolatedStringHandler.ToStringAndClear();
		string text2;
		if (uvSkip.Length <= 0)
		{
			if (uv2.HasValue)
			{
				TuneEngine.UvOutcome valueOrDefault7 = uv2.GetValueOrDefault();
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(24, 3);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gEy());
				defaultInterpolatedStringHandler.AppendFormatted(valueOrDefault7.ShippedKhz / 1000);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gEZ());
				defaultInterpolatedStringHandler.AppendFormatted(valueOrDefault7.LockMhz);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.djC());
				defaultInterpolatedStringHandler.AppendFormatted(valueOrDefault7.Accepted ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BkV() : valueOrDefault7.Note);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
				text2 = defaultInterpolatedStringHandler.ToStringAndClear();
			}
			else
			{
				text2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gEY();
			}
		}
		else
		{
			text2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gEz() + uvSkip;
		}
		MaxCoolPhase.Outcome? maxCool = ctx.MaxCool;
		string text3;
		if (maxCool.HasValue)
		{
			MaxCoolPhase.Outcome valueOrDefault8 = maxCool.GetValueOrDefault();
			text3 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dhF() + (valueOrDefault8.Accepted ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BkV() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Duj());
		}
		else
		{
			text3 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		}
		string note = text + text2 + text3;
		yield return new TuneIntent.Finish(new ShippedOffsetKhz(khz), uv2?.CurveNv ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), uv2?.MvFloor ?? ((int)Math.Ceiling(nvNoise.MvFloor)), uv2?.LadderRungs ?? 0, uv2?.LockUnverified ?? false, note);
	}
}
