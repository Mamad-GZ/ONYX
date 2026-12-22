using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using ONYX.App.Engine;
using ONYX.App.Testing;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services;

internal static class EngineShadow
{
	private static readonly HashSet<string> NotCoveredYet = new HashSet<string>(StringComparer.Ordinal) { _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cWB() };

	private static readonly Regex ReMemClean = new Regex(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CcF());

	private static readonly Regex ReMemRegress = new Regex(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CcO());

	private static readonly Regex ReMemDone = new Regex(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dux());

	private static readonly Regex ReMemHardStop = new Regex(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DuY());

	internal static void Compare(string journalPath, string runId, AgentSettingsService? settings = null)
	{
		string text = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		string text2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		try
		{
			if (!File.Exists(journalPath))
			{
				return;
			}
			string[] lines = ReadShared(journalPath);
			if (EngineJournal.IsEngineRun(lines))
			{
				EngineJournal.Verdict verdict = EngineJournal.SelfCheck(lines);
				text = (verdict.Interrupted ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DUN() : ((!verdict.LegacyEvidenceGap) ? (verdict.Agrees ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DUM() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DUl()) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DUm()));
				if (verdict.Interrupted || verdict.LegacyEvidenceGap)
				{
					Say(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DUn() + runId + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ti() + verdict.Line);
				}
				else if (verdict.Agrees)
				{
					Say(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DUn() + runId + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DUO() + verdict.Line);
				}
				else
				{
					LogService.Error(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DUo() + runId + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DUO() + verdict.Line);
				}
				text2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DUP();
				return;
			}
			string[] array = RunLines(runId);
			if (array.Length == 0)
			{
				Say(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DUp() + runId + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DUQ());
				return;
			}
			if (array.Any((string l) => l.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FyF(), StringComparison.Ordinal)))
			{
				text = AmdVerdict(runId, array);
				AmdTape t = AmdTape.Parse(runId, array);
				text = Worst(text, AmdCombinedVerdict(t));
				text2 = Worst(AmdCoolVerdict(t), AmdMaxCoolVerdict(t));
				return;
			}
			UvTape uvTape = UvTape.Parse(runId, array);
			if (uvTape.FieldShippedKhz <= 0)
			{
				Say(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DUn() + runId + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DUq());
				return;
			}
			text2 = MaxCoolVerdict(uvTape);
			JournalPort journalPort = JournalPort.FromLines(ReadShared(journalPath));
			TuneCtx ctx = new TuneCtx();
			TuneOutcome tuneOutcome = TunePump.Drive(ctx, TuneEngine.UvPhase(ctx, uvTape.ToSetup(), TuneEngine.Mutation.None), new LiveCardSink(journalPort));
			if (journalPort.Divergences.Count > 0 || journalPort.RanOutOfTape > 0)
			{
				text = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BlN();
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(61, 3);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DUn());
				defaultInterpolatedStringHandler.AppendFormatted(runId);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DUR());
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cxg());
				defaultInterpolatedStringHandler.AppendFormatted(journalPort.Divergences.Count);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cxH());
				defaultInterpolatedStringHandler.AppendFormatted(journalPort.RanOutOfTape);
				Say(defaultInterpolatedStringHandler.ToStringAndClear() + ((journalPort.NeverMeasured.Count > 0) ? (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DUr() + string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oW(), journalPort.NeverMeasured.Select(delegate(int x)
				{
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler5 = new DefaultInterpolatedStringHandler(4, 1);
					defaultInterpolatedStringHandler5.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.rJ());
					defaultInterpolatedStringHandler5.AppendFormatted(x / 1000);
					defaultInterpolatedStringHandler5.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aeb());
					return defaultInterpolatedStringHandler5.ToStringAndClear();
				}))) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()) + ((journalPort.Divergences.Count > 0) ? (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cnx() + journalPort.Divergences[0]) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()));
			}
			else if (tuneOutcome.Finished && tuneOutcome.Shipped.Khz == uvTape.FieldShippedKhz)
			{
				text = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BLL();
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(64, 3);
				defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DUn());
				defaultInterpolatedStringHandler2.AppendFormatted(runId);
				defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DUS());
				defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BSo());
				defaultInterpolatedStringHandler2.AppendFormatted(tuneOutcome.Shipped.Khz / 1000);
				defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aEP());
				defaultInterpolatedStringHandler2.AppendFormatted(tuneOutcome.LadderRungs);
				defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DUs());
				string text3 = defaultInterpolatedStringHandler2.ToStringAndClear();
				string text4;
				if (journalPort.BurstsAssumed <= 0)
				{
					text4 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
				}
				else
				{
					defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(54, 1);
					defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ti());
					defaultInterpolatedStringHandler2.AppendFormatted(journalPort.BurstsAssumed);
					defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DUT());
					text4 = defaultInterpolatedStringHandler2.ToStringAndClear();
				}
				string text5;
				if (journalPort.LightsAssumed <= 0)
				{
					text5 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
				}
				else
				{
					defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(64, 1);
					defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ti());
					defaultInterpolatedStringHandler2.AppendFormatted(journalPort.LightsAssumed);
					defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DUt());
					text5 = defaultInterpolatedStringHandler2.ToStringAndClear();
				}
				Say(text3 + text4 + text5);
			}
			else if (!tuneOutcome.Finished && NotCoveredYet.Contains(tuneOutcome.Note))
			{
				text = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DUU();
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler3 = new DefaultInterpolatedStringHandler(78, 3);
				defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DUn());
				defaultInterpolatedStringHandler3.AppendFormatted(runId);
				defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DUu());
				defaultInterpolatedStringHandler3.AppendFormatted(tuneOutcome.Note);
				defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bgO());
				defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DUV());
				defaultInterpolatedStringHandler3.AppendFormatted(uvTape.FieldShippedKhz / 1000);
				defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DUv());
				Say(defaultInterpolatedStringHandler3.ToStringAndClear() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DUW());
			}
			else
			{
				text = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BLl();
				string[] obj = new string[6]
				{
					_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DUw(),
					runId,
					_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DUX(),
					null,
					null,
					null
				};
				string text6;
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler4;
				if (!tuneOutcome.Finished)
				{
					text6 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DUx() + tuneOutcome.Note + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh();
				}
				else
				{
					defaultInterpolatedStringHandler4 = new DefaultInterpolatedStringHandler(23, 1);
					defaultInterpolatedStringHandler4.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DUY());
					defaultInterpolatedStringHandler4.AppendFormatted(tuneOutcome.Shipped.Khz / 1000);
					defaultInterpolatedStringHandler4.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aeb());
					text6 = defaultInterpolatedStringHandler4.ToStringAndClear();
				}
				obj[3] = text6;
				defaultInterpolatedStringHandler4 = new DefaultInterpolatedStringHandler(29, 1);
				defaultInterpolatedStringHandler4.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DUy());
				defaultInterpolatedStringHandler4.AppendFormatted(uvTape.FieldShippedKhz / 1000);
				defaultInterpolatedStringHandler4.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DUv());
				obj[4] = defaultInterpolatedStringHandler4.ToStringAndClear();
				obj[5] = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DUZ();
				LogService.Error(string.Concat(obj));
			}
		}
		catch (Exception ex)
		{
			Say(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DUz() + ex.GetType().Name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
		}
		finally
		{
			try
			{
				if (settings != null && (settings.Settings.GpuShadowVerdict != text || settings.Settings.GpuShadowMaxCoolVerdict != text2))
				{
					settings.Settings.GpuShadowVerdict = text;
					settings.Settings.GpuShadowMaxCoolVerdict = text2;
					settings.Save();
				}
			}
			catch
			{
			}
		}
	}

	internal static string AmdVerdict(string runId, string[] lines, Action<string>? say = null)
	{
		AmdTape amdTape = AmdTape.Parse(runId, lines);
		string skipReason = amdTape.SkipReason;
		if (skipReason != null)
		{
			(say ?? new Action<string>(Say))(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DuA() + runId + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dua() + skipReason);
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		}
		AmdTapePort amdTapePort = new AmdTapePort(amdTape);
		TuneCtx tuneCtx = new TuneCtx();
		GpuTuneService.NoiseFloor noiseFloor = new GpuTuneService.NoiseFloor(amdTape.NoiseScorePct, amdTape.NoisePowerW, amdTape.NoiseTempC, amdTape.NoiseMvSd, amdTape.NoiseMvQuantum, amdTape.NoiseTempQuantum, amdTape.NoisePowerQuantum, Measured: true, Pinned: false, 1);
		int floorMv;
		if (amdTape.SweepFloorMv == 0)
		{
			List<AmdTape.Step> steps = amdTape.Steps;
			floorMv = steps[steps.Count - 1].Mv;
		}
		else
		{
			floorMv = amdTape.SweepFloorMv;
		}
		TunePump.Drive(tuneCtx, AmdUvPhase.Run(tuneCtx, new AmdUvPhase.Setup(floorMv, (amdTape.StepMv > 0) ? amdTape.StepMv : 15, amdTape.StockScore, noiseFloor.UnstableRatio, 0, (amdTape.StockMv > 0f) ? new float?(amdTape.StockMv) : null, (amdTape.StockClockMhz > 0f) ? new float?(amdTape.StockClockMhz) : null, noiseFloor.MvFloor, (amdTape.StockPowerW > 0f) ? new float?(amdTape.StockPowerW) : null, noiseFloor.PowerFloor, noiseFloor.ScoreGainFactor), TuneEngine.Mutation.None), new LiveCardSink(amdTapePort));
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler;
		if (amdTapePort.RanOutOfTape > 0)
		{
			Action<string>? obj = say ?? new Action<string>(Say);
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(98, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DuA());
			defaultInterpolatedStringHandler.AppendFormatted(runId);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DuB());
			defaultInterpolatedStringHandler.AppendFormatted(amdTapePort.RanOutOfTape);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dub());
			obj(defaultInterpolatedStringHandler.ToStringAndClear());
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BlN();
		}
		AmdUvPhase.Outcome? amdUv = tuneCtx.AmdUv;
		bool num = amdUv.HasValue && amdUv.GetValueOrDefault().CapMv == amdTape.FieldCapMv;
		Action<string> action = say ?? new Action<string>(Say);
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(43, 3);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DuA());
		defaultInterpolatedStringHandler.AppendFormatted(runId);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DuC());
		defaultInterpolatedStringHandler.AppendFormatted(amdUv?.CapMv);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Duc());
		defaultInterpolatedStringHandler.AppendFormatted(amdTape.FieldCapMv);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DuD());
		string text = defaultInterpolatedStringHandler.ToStringAndClear();
		string text2 = (num ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DuE() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dud());
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(31, 3);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Due());
		defaultInterpolatedStringHandler.AppendFormatted(amdUv?.Why);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DuF());
		defaultInterpolatedStringHandler.AppendFormatted(amdUv?.BoughtClock);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Duf());
		defaultInterpolatedStringHandler.AppendFormatted(amdUv?.StepsWalked);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
		action(text + text2 + defaultInterpolatedStringHandler.ToStringAndClear());
		if (!num)
		{
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BLl();
		}
		return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BLL();
	}

	internal static string AmdCoolVerdict(AmdTape t, Action<string>? say = null)
	{
		string coolSkipReason = t.CoolSkipReason;
		if (coolSkipReason != null)
		{
			(say ?? new Action<string>(Say))(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DuG() + t.Name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dua() + coolSkipReason);
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		}
		AmdTape.CoolObs value = t.Cool.Value;
		bool value2 = t.CoolFieldAccepted.Value;
		AmdCoolJudge.Stock s = new AmdCoolJudge.Stock(100.0, value.StockW, value.StockC, value.StockHotC, value.StockMv);
		double perfPct = value.PerfPct;
		string hash = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		float? effC = value.EffC;
		float? effW = value.EffW;
		float? effMv = value.EffMv;
		float? effMv2 = value.EffMv;
		float? effHotC = value.EffHotC;
		BenchObserved o = new BenchObserved(perfPct, hash, effC, null, effW, null, effMv, effMv2, null, 0, TimedOut: false, Sampled: false, null, effHotC);
		bool flag = t.CoolSavedPowerPct < 0 || value.AppliedPowerPct < 0;
		AmdCoolJudge.Floors f = new AmdCoolJudge.Floors(value.PowerFloor, value.TempFloor, GpuTuneService.AmdCoolPerfFloorPct(flag ? (-1) : 0));
		AmdClockCoolPhase.Judge j = AmdCoolJudge.Of(o, s, f, voltageVeto: true);
		bool flag2 = AmdCoolJudge.Accepts(j);
		bool flag3 = flag2 == value2;
		string text;
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler;
		if (!flag)
		{
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(8, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dug());
			defaultInterpolatedStringHandler.AppendFormatted(value.AppliedFmaxMhz);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aeb());
			text = defaultInterpolatedStringHandler.ToStringAndClear();
		}
		else
		{
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(7, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DuH());
			defaultInterpolatedStringHandler.AppendFormatted((t.CoolSavedPowerPct < 0) ? t.CoolSavedPowerPct : value.AppliedPowerPct);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BUR());
			text = defaultInterpolatedStringHandler.ToStringAndClear();
		}
		string value3 = text;
		Action<string>? obj = say ?? new Action<string>(Say);
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(67, 9);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Duh());
		defaultInterpolatedStringHandler.AppendFormatted(flag2 ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dui() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DuI());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DuJ());
		defaultInterpolatedStringHandler.AppendFormatted(value2 ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BkV() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Duj());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bhm());
		defaultInterpolatedStringHandler.AppendFormatted(flag3 ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BLL() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dud());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aeo());
		defaultInterpolatedStringHandler.AppendFormatted(value3);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oW());
		defaultInterpolatedStringHandler.AppendFormatted(value.FromSoak ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ByW() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.zU());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DuK());
		defaultInterpolatedStringHandler.AppendFormatted(value.PerfPct, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uo());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bGm());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Duk());
		defaultInterpolatedStringHandler.AppendFormatted(j.PowerWin);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
		defaultInterpolatedStringHandler.AppendFormatted(j.TempWin);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DuL());
		defaultInterpolatedStringHandler.AppendFormatted(j.WorthIt);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
		obj(defaultInterpolatedStringHandler.ToStringAndClear());
		if (!flag3)
		{
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BLl();
		}
		return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BLL();
	}

	internal static string AmdCombinedVerdict(AmdTape t, Action<string>? say = null)
	{
		if (t.CombSteps.Count == 0 || t.FieldCombMhz == 0 || t.CombBaseScore <= 0.0)
		{
			(say ?? new Action<string>(Say))(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dul() + t.Name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DuM());
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		}
		TuneCtx tuneCtx = new TuneCtx();
		double combBaseScore = t.CombBaseScore;
		int ceilingMhz;
		if (t.CombCeilingMhz <= 0)
		{
			List<(int Mhz, double Score, double PctOfBase)> combSteps = t.CombSteps;
			ceilingMhz = combSteps[combSteps.Count - 1].Mhz;
		}
		else
		{
			ceilingMhz = t.CombCeilingMhz;
		}
		TuneOutcome tuneOutcome = TunePump.Drive(tuneCtx, AmdCombinedPhase.Run(tuneCtx, new AmdCombinedPhase.Setup(combBaseScore, ceilingMhz, (t.CombStepMhz > 0) ? t.CombStepMhz : 30, t.FieldCapMv, 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()), TuneEngine.Mutation.None), new LiveCardSink(new AmdTapePort(t)));
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler;
		if (tuneOutcome.Failure.Kind == MeasurementFailureKind.CoverageUnavailable)
		{
			Action<string>? obj = say ?? new Action<string>(Say);
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(82, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dul());
			defaultInterpolatedStringHandler.AppendFormatted(t.Name);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dum());
			defaultInterpolatedStringHandler.AppendFormatted(tuneOutcome.Failure.Detail);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
			obj(defaultInterpolatedStringHandler.ToStringAndClear());
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BlN();
		}
		AmdCombinedPhase.Outcome? amdCombined = tuneCtx.AmdCombined;
		(int, double, double) tuple = t.CombSteps.OrderByDescending(((int Mhz, double Score, double PctOfBase) x) => x.Score).First();
		int num;
		if (amdCombined.HasValue)
		{
			AmdCombinedPhase.Outcome valueOrDefault = amdCombined.GetValueOrDefault();
			if (valueOrDefault.BestMhz == tuple.Item1)
			{
				num = ((valueOrDefault.BestMhz >= t.FieldCombMhz) ? 1 : 0);
				goto IL_01f4;
			}
		}
		num = 0;
		goto IL_01f4;
		IL_01f4:
		bool flag = (byte)num != 0;
		Action<string>? obj2 = say ?? new Action<string>(Say);
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(72, 5);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DuN());
		defaultInterpolatedStringHandler.AppendFormatted(amdCombined?.BestMhz);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dun());
		defaultInterpolatedStringHandler.AppendFormatted(tuple.Item1);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aen());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DuO());
		defaultInterpolatedStringHandler.AppendFormatted(t.FieldCombMhz);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Duo());
		defaultInterpolatedStringHandler.AppendFormatted(flag ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BLL() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dud());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EV());
		defaultInterpolatedStringHandler.AppendFormatted(amdCombined?.Why);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
		obj2(defaultInterpolatedStringHandler.ToStringAndClear());
		if (!flag)
		{
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BLl();
		}
		return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BLL();
	}

	internal static string AmdMaxCoolVerdict(AmdTape t, Action<string>? say = null)
	{
		string failedClause;
		return AmdMaxCoolVerdict(t, out failedClause, say);
	}

	internal static string AmdMaxCoolVerdict(AmdTape t, out string failedClause, Action<string>? say = null)
	{
		failedClause = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		string maxCoolSkipReason = t.MaxCoolSkipReason;
		if (maxCoolSkipReason != null)
		{
			(say ?? new Action<string>(Say))(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DuP() + t.Name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dua() + maxCoolSkipReason);
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		}
		AmdTape.MaxCoolObs value = t.MaxCoolVs.Value;
		bool value2 = t.MaxCoolFieldAccepted.Value;
		float? stockW = value.StockW;
		double maxCoolPerfPct = t.MaxCoolPerfPct;
		AmdMaxCoolPhase.Setup s = new AmdMaxCoolPhase.Setup(t.MaxCoolLoadClockMhz, t.MaxCoolDriverFloorMhz, 0, 100.0, value.BaseW, value.BaseC, stockW, null, value.PowerFloor, value.TempFloor, 0, null, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		string hash = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		float? effC = value.EffC;
		float? effW = value.EffW;
		float? mhz;
		if (t.MaxCoolTries.Count <= 0)
		{
			mhz = null;
		}
		else
		{
			List<(int, int, float)> maxCoolTries = t.MaxCoolTries;
			mhz = maxCoolTries[maxCoolTries.Count - 1].Item3;
		}
		AmdMaxCoolPhase.Judge j = AmdMaxCoolPhase.JudgeOf(new BenchObserved(maxCoolPerfPct, hash, effC, null, effW, mhz, null, null, null, 0, TimedOut: false, Sampled: false), s, ignoreTrade: false);
		if (j.BeatsCool && maxCoolPerfPct <= 0.0)
		{
			(say ?? new Action<string>(Say))(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DuP() + t.Name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dup());
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BlN();
		}
		bool flag = AmdMaxCoolPhase.Accepts(j);
		string text = ((!j.BeatsCool) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DuQ() : ((!j.PerfOk) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bTD() : ((!j.WorthIt) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BlO() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX())));
		failedClause = text;
		bool flag2 = flag == value2;
		Action<string>? obj = say ?? new Action<string>(Say);
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(89, 11);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Duq());
		defaultInterpolatedStringHandler.AppendFormatted(flag ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dui() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DuI());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DuJ());
		defaultInterpolatedStringHandler.AppendFormatted(value2 ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BkV() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Duj());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bhm());
		defaultInterpolatedStringHandler.AppendFormatted(flag2 ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BLL() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dud());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DuR());
		defaultInterpolatedStringHandler.AppendFormatted(value.AppliedFmaxMhz);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dur());
		defaultInterpolatedStringHandler.AppendFormatted(value.Basis);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DuS());
		defaultInterpolatedStringHandler.AppendFormatted(j.SavesW, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ui());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bny());
		defaultInterpolatedStringHandler.AppendFormatted(j.SavesC, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ui());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dus());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DuT());
		defaultInterpolatedStringHandler.AppendFormatted(j.BeatsCool);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DuK());
		defaultInterpolatedStringHandler.AppendFormatted(maxCoolPerfPct, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uo());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dut());
		defaultInterpolatedStringHandler.AppendFormatted(j.PerfOk);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DuL());
		defaultInterpolatedStringHandler.AppendFormatted(j.WorthIt);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
		obj(defaultInterpolatedStringHandler.ToStringAndClear());
		if (!flag2)
		{
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BLl();
		}
		return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BLL();
	}

	internal static string MaxCoolVerdict(UvTape tape, Action<string>? say = null)
	{
		bool? maxCoolAccepted = tape.MaxCoolAccepted;
		if (maxCoolAccepted.HasValue)
		{
			bool valueOrDefault = maxCoolAccepted.GetValueOrDefault();
			(double, double, int)? maxCoolClock = tape.MaxCoolClock;
			if (maxCoolClock.HasValue)
			{
				(double, double, int) valueOrDefault2 = maxCoolClock.GetValueOrDefault();
				(double, double)? maxCoolPower = tape.MaxCoolPower;
				int num;
				if (maxCoolPower.HasValue)
				{
					(double, double) valueOrDefault3 = maxCoolPower.GetValueOrDefault();
					num = ((valueOrDefault3.Item1 >= valueOrDefault3.Item2) ? 1 : 0);
				}
				else
				{
					num = 0;
				}
				bool powerWin = (byte)num != 0;
				maxCoolPower = tape.MaxCoolTemp;
				int num2;
				if (maxCoolPower.HasValue)
				{
					(double, double) valueOrDefault4 = maxCoolPower.GetValueOrDefault();
					num2 = ((valueOrDefault4.Item1 >= valueOrDefault4.Item2) ? 1 : 0);
				}
				else
				{
					num2 = 0;
				}
				bool tempWin = (byte)num2 != 0;
				bool clockOk = MaxCoolPhase.ClockMoved((float)valueOrDefault2.Item2, valueOrDefault2.Item1);
				(bool, string) tuple = MaxCoolPhase.Decide(unstable: false, clockOk, powerWin, tempWin, tape.MaxCoolMeasuredBlind, tape.MaxCoolBasis);
				bool flag = tuple.Item1 == valueOrDefault;
				Action<string>? obj = say ?? new Action<string>(Say);
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(38, 4);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Duq());
				defaultInterpolatedStringHandler.AppendFormatted(tuple.Item1 ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dui() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DuI());
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DuJ());
				defaultInterpolatedStringHandler.AppendFormatted(valueOrDefault ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BkV() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Duj());
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bhm());
				defaultInterpolatedStringHandler.AppendFormatted(flag ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BLL() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dud());
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EV());
				defaultInterpolatedStringHandler.AppendFormatted(tuple.Item2);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
				obj(defaultInterpolatedStringHandler.ToStringAndClear());
				if (!flag)
				{
					return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BLl();
				}
				return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BLL();
			}
		}
		return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
	}

	internal static string VramVerdict(string[] lines, Action<string>? say = null)
	{
		List<(int, double)> list = new List<(int, double)>();
		int? num = null;
		bool flag = false;
		foreach (string input in lines)
		{
			Match match = ReMemClean.Match(input);
			if (match.Success)
			{
				list.Add((int.Parse(match.Groups[1].Value), double.Parse(match.Groups[2].Value)));
				continue;
			}
			Match match2 = ReMemRegress.Match(input);
			if (match2.Success)
			{
				list.Add((int.Parse(match2.Groups[1].Value), double.Parse(match2.Groups[2].Value)));
				continue;
			}
			if (ReMemHardStop.IsMatch(input))
			{
				flag = true;
			}
			Match match3 = ReMemDone.Match(input);
			if (match3.Success)
			{
				num = int.Parse(match3.Groups[1].Value);
			}
		}
		if (num.HasValue)
		{
			int valueOrDefault = num.GetValueOrDefault();
			if (list.Count != 0)
			{
				if (flag)
				{
					(say ?? new Action<string>(Say))(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DuU());
					return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CuC();
				}
				double num2 = 0.0;
				int num3 = 0;
				foreach (var (num4, num5) in list)
				{
					if (VramSweepRules.Regressed(num5, num2))
					{
						break;
					}
					num2 = Math.Max(num2, num5);
					num3 = num4;
				}
				bool flag2 = num3 == valueOrDefault;
				Action<string>? obj = say ?? new Action<string>(Say);
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(55, 4);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Duu());
				defaultInterpolatedStringHandler.AppendFormatted(num3);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cxj());
				defaultInterpolatedStringHandler.AppendFormatted(valueOrDefault);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DuV());
				defaultInterpolatedStringHandler.AppendFormatted(list.Count);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Duv());
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DuW());
				defaultInterpolatedStringHandler.AppendFormatted(flag2 ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BLL() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dud());
				obj(defaultInterpolatedStringHandler.ToStringAndClear());
				if (!flag2)
				{
					return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BLl();
				}
				return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BLL();
			}
		}
		return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
	}

	internal static string WorstVerdict(string a, string b)
	{
		return Worst(a, b);
	}

	private static string Worst(string a, string b)
	{
		if (Rank(a) < Rank(b))
		{
			return b;
		}
		return a;
		static int Rank(string v)
		{
			if (v == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BLl() || v == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DUl())
			{
				return 3;
			}
			if (v == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BlN() || v == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DUm())
			{
				return 2;
			}
			if (v == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BLL() || v == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DUM())
			{
				return 1;
			}
			return 0;
		}
	}

	private static void Say(string m)
	{
		LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Duw() + m);
	}

	private static string[] RunLines(string runId)
	{
		try
		{
			string marker = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DuX() + runId + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bxp();
			string[] array = ReadShared(LogService.LogFilePath);
			int num = Array.FindLastIndex(array, (string l) => l.Contains(marker, StringComparison.Ordinal));
			return (num < 0) ? Array.Empty<string>() : array[num..];
		}
		catch
		{
			return Array.Empty<string>();
		}
	}

	internal static string[] ReadShared(string path)
	{
		using FileStream stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
		using StreamReader streamReader = new StreamReader(stream);
		return streamReader.ReadToEnd().Split('\n');
	}
}
