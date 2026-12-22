using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using ONYX.App.Engine;
using ONYX.App.Models;
using ONYX.App.Services;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Testing;

internal static class PhaseSelftest
{
	private sealed class RecordingEffects : IRunEffects
	{
		internal readonly List<string> Events = new List<string>();

		internal readonly List<GpuTuneService.NoiseFloor> Floors = new List<GpuTuneService.NoiseFloor>();

		internal readonly List<(int OffKhz, string Verdict, float? MemC)> MemSteps = new List<(int, string, float?)>();

		public void Say(string text, int stage)
		{
			List<string> events = Events;
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(4, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fbe());
			defaultInterpolatedStringHandler.AppendFormatted(stage);
			events.Add(defaultInterpolatedStringHandler.ToStringAndClear());
		}

		public void RememberFatal(int khz, string evidence)
		{
			List<string> events = Events;
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(6, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fbF());
			defaultInterpolatedStringHandler.AppendFormatted(khz);
			events.Add(defaultInterpolatedStringHandler.ToStringAndClear());
		}

		public void RememberAnchor(int khz, string evidence)
		{
			List<string> events = Events;
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(7, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fbf());
			defaultInterpolatedStringHandler.AppendFormatted(khz);
			events.Add(defaultInterpolatedStringHandler.ToStringAndClear());
		}

		public void RememberCrash(string phase, int uvMv, int fmaxDeltaMhz, string evidence)
		{
			List<string> events = Events;
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(7, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fbG());
			defaultInterpolatedStringHandler.AppendFormatted(phase);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CU());
			defaultInterpolatedStringHandler.AppendFormatted(uvMv);
			events.Add(defaultInterpolatedStringHandler.ToStringAndClear());
		}

		public void RememberPrevCap(int pcm)
		{
			List<string> events = Events;
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(8, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fbg());
			defaultInterpolatedStringHandler.AppendFormatted(pcm);
			events.Add(defaultInterpolatedStringHandler.ToStringAndClear());
		}

		public void PersistNoise(GpuTuneService.NoiseFloor floor)
		{
			Floors.Add(floor);
			Events.Add(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bKL());
		}

		public void Gate(string label, bool passed, string why)
		{
			Events.Add(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.esD() + label + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CU() + (passed ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fbH() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZQ()));
		}

		public void Close(string axis, int steps, bool degenerate, string why)
		{
			Events.Add(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fbh() + axis);
		}

		public void MemStep(int offKhz, string verdict, double gbps, double bestGbps, long errors, float? memC)
		{
			List<string> events = Events;
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(5, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.esd());
			defaultInterpolatedStringHandler.AppendFormatted(offKhz / 1000);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CU());
			defaultInterpolatedStringHandler.AppendFormatted(verdict);
			events.Add(defaultInterpolatedStringHandler.ToStringAndClear());
			MemSteps.Add((offKhz, verdict, memC));
		}
	}

	private sealed class FakeAmd
	{
		internal readonly List<string> Calls = new List<string>();

		internal readonly List<(bool Open, int CallsBefore)> Markers = new List<(bool, int)>();

		internal double BenchScore = 1000.0;

		internal bool ResetOk = true;

		internal bool VoltOk = true;

		internal bool PowerOk = true;

		internal bool CoreOk = true;

		internal AmdGpuPort.Readback Back = new AmdGpuPort.Readback(null, null, null, null);

		internal Func<int, AmdGpuPort.Readback>? BackAfterResets;

		internal bool MarkerArmed
		{
			get
			{
				if (Markers.Count > 0)
				{
					List<(bool Open, int CallsBefore)> markers = Markers;
					return markers[markers.Count - 1].Open;
				}
				return false;
			}
		}

		internal string MarkerTrail => string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG(), Markers.Select(delegate((bool Open, int CallsBefore) m)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 2);
			defaultInterpolatedStringHandler.AppendFormatted(m.Open ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ghv() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ghV());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BZn());
			defaultInterpolatedStringHandler.AppendFormatted(m.CallsBefore);
			return defaultInterpolatedStringHandler.ToStringAndClear();
		}));

		internal bool Reset()
		{
			Calls.Add(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZv());
			return ResetOk;
		}

		internal bool Volt(int mv)
		{
			List<string> calls = Calls;
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(4, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.esH());
			defaultInterpolatedStringHandler.AppendFormatted(mv);
			calls.Add(defaultInterpolatedStringHandler.ToStringAndClear());
			return VoltOk;
		}

		internal bool Power(int pct)
		{
			List<string> calls = Calls;
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(5, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MM());
			defaultInterpolatedStringHandler.AppendFormatted(pct);
			calls.Add(defaultInterpolatedStringHandler.ToStringAndClear());
			return PowerOk;
		}

		internal bool Core(int mhz)
		{
			List<string> calls = Calls;
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(4, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kt());
			defaultInterpolatedStringHandler.AppendFormatted(mhz);
			calls.Add(defaultInterpolatedStringHandler.ToStringAndClear());
			return CoreOk;
		}

		internal AmdGpuPort Port(List<int>? attempts = null)
		{
			List<int> attempts2 = attempts;
			return new AmdGpuPort(Core, Volt, Power, Reset, () => BackAfterResets?.Invoke(Calls.Count((string c) => c == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZv())) ?? Back, (int sec, bool sampled) => new BenchObserved(BenchScore, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), null, null, null, null, null, null, null, 1, TimedOut: false, sampled), () => AbortReason.None, null, null, null, null, null, delegate(int k)
			{
				attempts2?.Add(k);
			}, delegate(bool o)
			{
				Markers.Add((o, Calls.Count));
			});
		}
	}

	private sealed class TapePort : IGpuPort
	{
		internal LeverSet Seat = LeverSet.Stock;

		internal float? MemC = 61f;

		internal int Hz = 2;

		public LeverWrite Write(LeverSet want)
		{
			return new LeverWrite(LeverSeat.Seated, Seat, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fbI());
		}

		public BenchObserved Bench(int seconds, bool sampled)
		{
			string hash = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CxC();
			float? edgeC = 60f;
			float? watt = 100f;
			float? mhz = 2500f;
			float? mv = 900f;
			float? peakMv = 900f;
			float? fanPct = 70f;
			bool sampled2 = sampled;
			float? memC = MemC;
			int hz = Hz;
			return new BenchObserved(1000.0, hash, edgeC, null, watt, mhz, mv, peakMv, fanPct, 4, TimedOut: false, sampled2, null, null, null, null, null, null, null, PinBroken: false, memC, hz);
		}

		public BenchObserved Burst(int seconds)
		{
			return Bench(seconds, sampled: false);
		}

		public BenchObserved Light(int seconds)
		{
			return Bench(seconds, sampled: true);
		}

		public MemObserved MemBench(int seconds)
		{
			return new MemObserved(500.0, 0L, Ok: true, MemC);
		}

		public void PinFan(int pct)
		{
		}

		public void ReleaseFan()
		{
		}

		public void RestoreStock()
		{
		}

		public AbortReason ShouldAbort()
		{
			return AbortReason.None;
		}

		public void RecoverDriver()
		{
		}

		public (float? EdgeC, float? HotC) Sense()
		{
			return (EdgeC: 60f, HotC: null);
		}

		public void Label(string why)
		{
		}

		public void PreCool()
		{
		}

		public bool CoolDown()
		{
			return true;
		}
	}

	private static readonly GpuTuneService.NoiseFloor Unknown = GpuTuneService.NoiseFloor.Unknown;

	private static readonly GpuTuneService.NoiseFloor GoodStored = new GpuTuneService.NoiseFloor(0.2, 0.5, 0.3, 2.0, 5.0, 1.0, 1.0, Measured: true, Pinned: true, 5);

	private static readonly GpuTuneService.NoiseFloor Quiet = new GpuTuneService.NoiseFloor(0.0, 0.0, 0.0, 0.0, 5.0, 1.0, 1.0, Measured: true, Pinned: true, 2);

	private static readonly TuneEngine.Mutation[] Mutants = new TuneEngine.Mutation[53]
	{
		TuneEngine.Mutation.BaselineNoNoiseGate,
		TuneEngine.Mutation.AmdRunVetoIgnoresLeverRegime,
		TuneEngine.Mutation.AmdRunIgnoresStockLimited,
		TuneEngine.Mutation.BaselineNoRetry,
		TuneEngine.Mutation.ScanKneeWithoutConfirm,
		TuneEngine.Mutation.ScanForgetsTheHang,
		TuneEngine.Mutation.ScanNoBisect,
		TuneEngine.Mutation.ScanIgnoresRememberedAnchor,
		TuneEngine.Mutation.PerfGateFloorFromColdBaseline,
		TuneEngine.Mutation.PerfGateNoRetry,
		TuneEngine.Mutation.PerfClaimWithoutFloor,
		TuneEngine.Mutation.UvNoExhaustionGuard,
		TuneEngine.Mutation.UvProbeIgnoresArtifact,
		TuneEngine.Mutation.UvNoLockDeepensUnlocked,
		TuneEngine.Mutation.UvBackOffFloorIsOneBin,
		TuneEngine.Mutation.UvLockedRefIsShort,
		TuneEngine.Mutation.RunIgnoresStuckClock,
		TuneEngine.Mutation.RunHotRefDeathEndsRun,
		TuneEngine.Mutation.RunMaxCoolOnRejectedUv,
		TuneEngine.Mutation.BaselineNoNoisePersist,
		TuneEngine.Mutation.AssemblerReportBaselineIsCold,
		TuneEngine.Mutation.AssemblerCoolBlockedIgnoresCap,
		TuneEngine.Mutation.WarmUpDeathEndsRun,
		TuneEngine.Mutation.AmdCombNoPlateauStop,
		TuneEngine.Mutation.AmdCombIgnoresArtifact,
		TuneEngine.Mutation.AmdCombForgetsTheHang,
		TuneEngine.Mutation.AmdCombIgnoresAnchor,
		TuneEngine.Mutation.AmdCombNoMargin,
		TuneEngine.Mutation.AmdCombRawBest,
		TuneEngine.Mutation.AmdCombIgnoresFatalCeiling,
		TuneEngine.Mutation.AmdCombNoGate,
		TuneEngine.Mutation.AmdCombGateNoRetry,
		TuneEngine.Mutation.AmdCombGateBackOffHalfStep,
		TuneEngine.Mutation.AmdCombGateDeathNotFatal,
		TuneEngine.Mutation.AmdMaxCoolNoGate,
		TuneEngine.Mutation.AmdMaxCoolVerdictFromProbe,
		TuneEngine.Mutation.AmdMaxCoolIgnoresTrade,
		TuneEngine.Mutation.AmdCoolNoGate,
		TuneEngine.Mutation.AmdCoolVerdictFromProbe,
		TuneEngine.Mutation.AmdCoolIgnoresVoltageVeto,
		TuneEngine.Mutation.AmdCoolNoPerfFloor,
		TuneEngine.Mutation.AmdCoolIgnoresTrade,
		TuneEngine.Mutation.AmdUvIgnoresInvertedLever,
		TuneEngine.Mutation.AmdRunUvNoRetry,
		TuneEngine.Mutation.AmdRunMaxCoolsWithDeadLever,
		TuneEngine.Mutation.AmdRunIgnoresPowerFatal,
		TuneEngine.Mutation.AmdAssemblerReportBaselineIsCold,
		TuneEngine.Mutation.AmdAssemblerPerfWithUvFromRequest,
		TuneEngine.Mutation.AmdPairedPowerPinByClock,
		TuneEngine.Mutation.AmdAssemblerBoughtClockOwnsCooling,
		TuneEngine.Mutation.VramPhaseDropsMemTemp,
		TuneEngine.Mutation.VramGainSinglePair,
		TuneEngine.Mutation.VramAssemblerAppliesSlowerOffset
	};

	private static SimPort.Spec ScanCard => SimPort.Spec.Rtx3070Ti with
	{
		HangAtKhz = 0
	};

	private static SimPort.Spec RunCard => ScanCard with
	{
		LockSavesPower = true
	};

	private static SimPort.Spec DeepCard => RunCard with
	{
		FlatFromKhz = 150000
	};

	private static ResultAssembler.Inputs In => new ResultAssembler.Inputs(3, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.YH(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cpw(), FanPinHeld: true, null, null);

	private static SimPort.Spec Rdna4 => ScanCard with
	{
		AmdBoostCeilingMhz = 2450,
		StockMv = 940,
		MvQuantum = 1,
		VoltReadable = true
	};

	private static SimPort.Spec Rdna4NoFmaxReach => Rdna4 with
	{
		AmdBoostCeilingMhz = 3200
	};

	private static SimPort.Spec AmdCard => ScanCard with
	{
		AmdUvUnstableAtMv = -75
	};

	private static SimPort.Spec HotAtStockCard => AmdCard with
	{
		Name = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CRo(),
		HotBaseC = 107f,
		HotPerUvMvC = 0.12f
	};

	private static AmdResultAssembler.Inputs AmdIn => new AmdResultAssembler.Inputs(3, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.YH(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cpw(), FanPinHeld: true, null, null);

	private static SimPort.Spec MemCard => SimPort.Spec.Rtx3070Ti with
	{
		HangAtKhz = 0,
		MemBaseGbps = 400.0
	};

	private static BaselinePhase.Setup Base(bool gate = true, GpuTuneService.NoiseFloor? stored = null)
	{
		return new BaselinePhase.Setup(LeverSet.Stock, 2, 10, stored ?? Unknown, FanPinned: true, gate, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dl(), 2);
	}

	private static (TuneOutcome Out, BaselinePhase.Outcome? Got, SimPort Sim) Drive(SimPort.Spec spec, BaselinePhase.Setup s, TuneEngine.Mutation mut = TuneEngine.Mutation.None)
	{
		SimPort simPort = new SimPort(spec);
		TuneCtx ctx = new TuneCtx();
		BaselinePhase.Outcome? got = null;
		return (Out: TunePump.Drive(ctx, BaselinePhase.Run(ctx, s, delegate(BaselinePhase.Outcome x)
		{
			got = x;
		}, mut), new LiveCardSink(simPort)), Got: got, Sim: simPort);
	}

	private static int Benches(TuneOutcome o)
	{
		return o.Trace.Count((string t) => t.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eSS(), StringComparison.Ordinal));
	}

	private static List<(string Check, bool Ok, string Detail)> Assert(TuneEngine.Mutation mut)
	{
		List<(string, bool, string)> r = new List<(string, bool, string)>();
		(TuneOutcome Out, BaselinePhase.Outcome? Got, SimPort Sim) tuple = Drive(SimPort.Spec.Rtx3070Ti with
		{
			ScoreJitterPct = 0.4
		}, Base(), mut);
		TuneOutcome item13 = tuple.Out;
		BaselinePhase.Outcome? item14 = tuple.Got;
		SimPort item15 = tuple.Sim;
		string text2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CnY();
		bool item16 = Benches(item13) == 2 && item14.HasValue && item13.Reason == AbortReason.None;
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(21, 3);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cny());
		defaultInterpolatedStringHandler.AppendFormatted(Benches(item13));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ayV());
		defaultInterpolatedStringHandler.AppendFormatted((!item14.HasValue) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ke() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aDR());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.em());
		defaultInterpolatedStringHandler.AppendFormatted(item13.Reason);
		Chk(text2, item16, defaultInterpolatedStringHandler.ToStringAndClear());
		double num = Math.Sqrt(2.0) * 0.4 / NoiseRules.C4(2);
		string text3 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CnZ();
		int num2;
		if (item14.HasValue)
		{
			BaselinePhase.Outcome valueOrDefault = item14.GetValueOrDefault();
			if (Math.Abs(valueOrDefault.Fresh.ScorePct - num) < 1E-06 && valueOrDefault.Fresh.Measured)
			{
				num2 = ((valueOrDefault.Fresh.Runs == 2) ? 1 : 0);
				goto IL_05cd;
			}
		}
		num2 = 0;
		goto IL_05cd;
		IL_0164:
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(36, 3);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.COe());
		BaselinePhase.Outcome? item17;
		defaultInterpolatedStringHandler.AppendFormatted(item17?.Noise.Rank);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.COF());
		defaultInterpolatedStringHandler.AppendFormatted(item17?.Fresh.Rank);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.COf());
		defaultInterpolatedStringHandler.AppendFormatted(GoodStored.Rank);
		string text4;
		int num3;
		Chk(text4, (byte)num3 != 0, defaultInterpolatedStringHandler.ToStringAndClear());
		(TuneOutcome Out, BaselinePhase.Outcome? Got, SimPort Sim) tuple2 = Drive(SimPort.Spec.Rtx3070Ti with
		{
			ScoreJitterPct = 3.0
		}, Base(), mut);
		TuneOutcome item18 = tuple2.Out;
		BaselinePhase.Outcome? item19 = tuple2.Got;
		string text5 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.COG();
		bool item20 = Benches(item18) == 4 && !item18.Finished && item18.Note == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.COg() && (item19?.NoiseRemeasured ?? false);
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(26, 3);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cny());
		defaultInterpolatedStringHandler.AppendFormatted(Benches(item18));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bff());
		defaultInterpolatedStringHandler.AppendFormatted(item18.Note);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.COH());
		defaultInterpolatedStringHandler.AppendFormatted(item19?.NoiseRemeasured);
		Chk(text5, item20, defaultInterpolatedStringHandler.ToStringAndClear());
		Chk(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.COh(), item18.Trace.Any((string t) => t.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fbi(), StringComparison.Ordinal)), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.COI() + item18.Trace.LastOrDefault());
		(TuneOutcome Out, BaselinePhase.Outcome? Got, SimPort Sim) tuple3 = Drive(SimPort.Spec.Rtx3070Ti with
		{
			DieOnBench = 1
		}, Base(), mut);
		TuneOutcome item21 = tuple3.Out;
		BaselinePhase.Outcome? item22 = tuple3.Got;
		SimPort item23 = tuple3.Sim;
		string text6 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.COi();
		bool item24 = Benches(item21) == 3 && item22.HasValue && item22.GetValueOrDefault().Retried && item21.Reason == AbortReason.None;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(31, 4);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cny());
		defaultInterpolatedStringHandler.AppendFormatted(Benches(item21));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.COJ());
		defaultInterpolatedStringHandler.AppendFormatted(item22?.Retried);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.em());
		defaultInterpolatedStringHandler.AppendFormatted(item21.Reason);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bff());
		defaultInterpolatedStringHandler.AppendFormatted(item21.Note);
		Chk(text6, item24, defaultInterpolatedStringHandler.ToStringAndClear());
		string text7 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.COj();
		bool item25 = item23.Recoveries == 1 && item21.Trace.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.COK());
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(11, 1);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.COk());
		defaultInterpolatedStringHandler.AppendFormatted(item23.Recoveries);
		Chk(text7, item25, defaultInterpolatedStringHandler.ToStringAndClear());
		(TuneOutcome Out, BaselinePhase.Outcome? Got, SimPort Sim) tuple4 = Drive(SimPort.Spec.Rtx3070Ti with
		{
			UnstableAtKhz = 0
		}, Base(), mut);
		TuneOutcome item26 = tuple4.Out;
		BaselinePhase.Outcome? item27 = tuple4.Got;
		string text8 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.COL();
		bool item28 = !item26.Finished && item26.Note == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.COl() && !item27.HasValue && Benches(item26) == 2;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(19, 3);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.COM());
		defaultInterpolatedStringHandler.AppendFormatted(item26.Note);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.COm());
		defaultInterpolatedStringHandler.AppendFormatted(Benches(item26));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ayV());
		defaultInterpolatedStringHandler.AppendFormatted((!item27.HasValue) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ke() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aDR());
		Chk(text8, item28, defaultInterpolatedStringHandler.ToStringAndClear());
		return r;
		IL_05cd:
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(25, 3);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cnz());
		defaultInterpolatedStringHandler.AppendFormatted(item14?.Fresh.ScorePct, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BpD());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.COA());
		defaultInterpolatedStringHandler.AppendFormatted(num, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BpD());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.COa());
		defaultInterpolatedStringHandler.AppendFormatted(item14?.Fresh.Runs);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
		Chk(text3, (byte)num2 != 0, defaultInterpolatedStringHandler.ToStringAndClear());
		string text9 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.COB();
		int num4;
		if (item14.HasValue)
		{
			BaselinePhase.Outcome valueOrDefault2 = item14.GetValueOrDefault();
			if (valueOrDefault2.Golden.Length > 0 && valueOrDefault2.Golden == valueOrDefault2.Last.Hash)
			{
				num4 = ((valueOrDefault2.Golden != _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bYw()) ? 1 : 0);
				goto IL_06fb;
			}
		}
		num4 = 0;
		goto IL_06fb;
		IL_06fb:
		Chk(text9, (byte)num4 != 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.COb() + item14?.Golden);
		string text10 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.COC();
		int num5;
		if (item14.HasValue)
		{
			BaselinePhase.Outcome valueOrDefault3 = item14.GetValueOrDefault();
			if (valueOrDefault3.Fresh.MvQuantum == 6.0)
			{
				num5 = ((Math.Abs(valueOrDefault3.Fresh.TempQuantum - 7.0 / 256.0) < 1E-06) ? 1 : 0);
				goto IL_0789;
			}
		}
		num5 = 0;
		goto IL_0789;
		IL_0789:
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(23, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.COc());
		defaultInterpolatedStringHandler.AppendFormatted(item14?.Fresh.MvQuantum);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.COD());
		defaultInterpolatedStringHandler.AppendFormatted(item14?.Fresh.TempQuantum);
		Chk(text10, (byte)num5 != 0, defaultInterpolatedStringHandler.ToStringAndClear());
		string text11 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bFx();
		bool item29 = item15.Final == LeverSet.Stock && item15.RestoreCalls >= 1;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(16, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bFY());
		defaultInterpolatedStringHandler.AppendFormatted(item15.Final.Brief());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bFy());
		defaultInterpolatedStringHandler.AppendFormatted(item15.RestoreCalls);
		Chk(text11, item29, defaultInterpolatedStringHandler.ToStringAndClear());
		string text12 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.COd();
		int num6;
		if (item14.HasValue)
		{
			BaselinePhase.Outcome valueOrDefault4 = item14.GetValueOrDefault();
			num6 = ((valueOrDefault4.Noise == valueOrDefault4.Fresh) ? 1 : 0);
		}
		else
		{
			num6 = 0;
		}
		Chk(text12, (byte)num6 != 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		item17 = Drive(SimPort.Spec.Rtx3070Ti with
		{
			ScoreJitterPct = 0.4
		}, Base(gate: true, GoodStored), mut).Got;
		text4 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.COE();
		if (item17.HasValue)
		{
			BaselinePhase.Outcome valueOrDefault5 = item17.GetValueOrDefault();
			if (valueOrDefault5.Noise == GoodStored)
			{
				num3 = ((valueOrDefault5.Fresh != GoodStored) ? 1 : 0);
				goto IL_0164;
			}
		}
		num3 = 0;
		goto IL_0164;
		void Chk(string text, bool item12, string d)
		{
			r.Add((_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CYH() + text, item12, d));
		}
	}

	private static ClockScanPhase.Setup Scan(SimPort.Spec spec, int fatalKhz = 0, int anchorKhz = 0)
	{
		return new ClockScanPhase.Setup(spec.StockScore, new SimPort(spec).Bench(1, sampled: false).Hash, 30000, ClockScanRules.Ceiling(driverAnswered: true, 1000000, 0, EngineTuning.Builtin.Scan), fatalKhz, anchorKhz, 3);
	}

	private static (TuneOutcome Out, ClockScanPhase.Outcome? Got, SimPort Sim) DriveScan(SimPort.Spec spec, ClockScanPhase.Setup s, TuneEngine.Mutation mut = TuneEngine.Mutation.None)
	{
		SimPort simPort = new SimPort(spec);
		TuneCtx tuneCtx = new TuneCtx();
		return (Out: TunePump.Drive(tuneCtx, ClockScanPhase.Run(tuneCtx, s, mut), new LiveCardSink(simPort)), Got: tuneCtx.Scan, Sim: simPort);
	}

	private static int BenchesAt(TuneOutcome o, int khz)
	{
		return o.Trace.Count(delegate(string t)
		{
			if (t.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eSS(), StringComparison.Ordinal))
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(5, 1);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.rJ());
				defaultInterpolatedStringHandler.AppendFormatted(khz / 1000);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CfO());
				return t.Contains(defaultInterpolatedStringHandler.ToStringAndClear());
			}
			return false;
		});
	}

	private static List<(string Check, bool Ok, string Detail)> AssertScan(TuneEngine.Mutation mut)
	{
		List<(string, bool, string)> r = new List<(string, bool, string)>();
		(TuneOutcome Out, ClockScanPhase.Outcome? Got, SimPort Sim) tuple = DriveScan(ScanCard, Scan(ScanCard), mut);
		TuneOutcome item17 = tuple.Out;
		ClockScanPhase.Outcome? item18 = tuple.Got;
		SimPort item19 = tuple.Sim;
		string text2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CON();
		bool item20 = item17.Trace.Count((string t) => t == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fbJ()) == 1;
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(14, 1);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.COn());
		defaultInterpolatedStringHandler.AppendFormatted(item17.Trace.Count((string t) => t.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fBT(), StringComparison.Ordinal)));
		Chk(text2, item20, defaultInterpolatedStringHandler.ToStringAndClear());
		string text3 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.COO();
		int num;
		if (item18.HasValue)
		{
			ClockScanPhase.Outcome valueOrDefault = item18.GetValueOrDefault();
			if (valueOrDefault.LastGoodKhz == 210000 && valueOrDefault.BisectTried && valueOrDefault.Stop == ScanStop.Unstable && valueOrDefault.FailedKhz == 270000)
			{
				num = (valueOrDefault.FailedWasHang ? 1 : 0);
				goto IL_02a9;
			}
		}
		num = 0;
		goto IL_02a9;
		IL_0cee:
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(31, 4);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CoP());
		ClockScanPhase.Outcome? item21;
		defaultInterpolatedStringHandler.AppendFormatted(item21.HasValue ? new int?(item21.GetValueOrDefault().FailedKhz / 1000) : null);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.COp());
		defaultInterpolatedStringHandler.AppendFormatted(item21?.FailedWasHang);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.COW());
		defaultInterpolatedStringHandler.AppendFormatted(item21.HasValue ? new int?(item21.GetValueOrDefault().LastGoodKhz / 1000) : null);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cop());
		TuneOutcome item22;
		defaultInterpolatedStringHandler.AppendFormatted(item22.Trace.Count((string t) => t.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fBT(), StringComparison.Ordinal)));
		object text4;
		int num2;
		Chk((string)text4, (byte)num2 != 0, defaultInterpolatedStringHandler.ToStringAndClear());
		return r;
		IL_02a9:
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(37, 5);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.COo());
		defaultInterpolatedStringHandler.AppendFormatted(item18.HasValue ? new int?(item18.GetValueOrDefault().LastGoodKhz / 1000) : null);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.COP());
		defaultInterpolatedStringHandler.AppendFormatted(item18?.BisectTried);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aze());
		defaultInterpolatedStringHandler.AppendFormatted(item18?.Stop);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bPO());
		defaultInterpolatedStringHandler.AppendFormatted(item18.HasValue ? new int?(item18.GetValueOrDefault().FailedKhz / 1000) : null);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.COp());
		defaultInterpolatedStringHandler.AppendFormatted(item18?.FailedWasHang);
		Chk(text3, (byte)num != 0, defaultInterpolatedStringHandler.ToStringAndClear());
		string text5 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.COQ();
		bool item23 = item17.Trace.Count((string t) => t == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fbj()) == 1 && item18.HasValue && item18.GetValueOrDefault().PreMarginKhz == 255000;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(19, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.COq());
		defaultInterpolatedStringHandler.AppendFormatted(item18.HasValue ? new int?(item18.GetValueOrDefault().PreMarginKhz / 1000) : null);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.COR());
		defaultInterpolatedStringHandler.AppendFormatted(item17.Trace.Count((string t) => t.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fBt(), StringComparison.Ordinal)));
		Chk(text5, item23, defaultInterpolatedStringHandler.ToStringAndClear());
		string text6 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.COr();
		bool item24 = item18.HasValue && Math.Abs(item18.GetValueOrDefault().LastGoodScore - ScanCard.StockScore) < 1E-09;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(16, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.COS());
		defaultInterpolatedStringHandler.AppendFormatted(item18?.LastGoodScore, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.vb());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.COs());
		defaultInterpolatedStringHandler.AppendFormatted(ScanCard.StockScore);
		Chk(text6, item24, defaultInterpolatedStringHandler.ToStringAndClear());
		string text7 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.COj();
		bool item25 = item19.Recoveries == 1;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(11, 1);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.COk());
		defaultInterpolatedStringHandler.AppendFormatted(item19.Recoveries);
		Chk(text7, item25, defaultInterpolatedStringHandler.ToStringAndClear());
		string text8 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.COT();
		bool item26 = item18.HasValue && item18.GetValueOrDefault().Steps == 10;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(6, 1);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bat());
		defaultInterpolatedStringHandler.AppendFormatted(item18?.Steps);
		Chk(text8, item26, defaultInterpolatedStringHandler.ToStringAndClear());
		Chk(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bFx(), item19.Final == LeverSet.Stock && item19.RestoreCalls >= 1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bFY() + item19.Final.Brief());
		SimPort.Spec spec = SimPort.Spec.Rtx3080Short with
		{
			ArtifactAtKhz = 0,
			KneeAtKhz = 180000
		};
		(TuneOutcome Out, ClockScanPhase.Outcome? Got, SimPort Sim) tuple2 = DriveScan(spec, Scan(spec), mut);
		TuneOutcome item27 = tuple2.Out;
		ClockScanPhase.Outcome? item28 = tuple2.Got;
		string text9 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.COt();
		int num3;
		if (BenchesAt(item27, 180000) == 2)
		{
			if (item28.HasValue)
			{
				ClockScanPhase.Outcome valueOrDefault2 = item28.GetValueOrDefault();
				if (valueOrDefault2.KneeConfirmed)
				{
					num3 = ((valueOrDefault2.Stop == ScanStop.Knee) ? 1 : 0);
					goto IL_0732;
				}
			}
			num3 = 0;
		}
		else
		{
			num3 = 0;
		}
		goto IL_0732;
		IL_0123:
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(39, 4);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.COU());
		TuneOutcome item29;
		defaultInterpolatedStringHandler.AppendFormatted(BenchesAt(item29, 180000));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.COu());
		ClockScanPhase.Outcome? item30;
		defaultInterpolatedStringHandler.AppendFormatted(item30?.KneeConfirmed);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aze());
		defaultInterpolatedStringHandler.AppendFormatted(item30?.Stop);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.COW());
		defaultInterpolatedStringHandler.AppendFormatted(item30.HasValue ? new int?(item30.GetValueOrDefault().LastGoodKhz / 1000) : null);
		string text10;
		int num4;
		Chk(text10, (byte)num4 != 0, defaultInterpolatedStringHandler.ToStringAndClear());
		SimPort.Spec spec2 = ScanCard with
		{
			FlatFromKhz = 120000
		};
		(TuneOutcome Out, ClockScanPhase.Outcome? Got, SimPort Sim) tuple3 = DriveScan(spec2, Scan(spec2), mut);
		TuneOutcome item31 = tuple3.Out;
		ClockScanPhase.Outcome? item32 = tuple3.Got;
		string text11 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Coi();
		int num5;
		if (item32.HasValue)
		{
			ClockScanPhase.Outcome valueOrDefault3 = item32.GetValueOrDefault();
			if (valueOrDefault3.Stop == ScanStop.Flat && valueOrDefault3.BestKhz == 120000 && valueOrDefault3.LastGoodKhz == 90000)
			{
				num5 = ((valueOrDefault3.Steps == 7) ? 1 : 0);
				goto IL_082d;
			}
		}
		num5 = 0;
		goto IL_082d;
		IL_082d:
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(28, 4);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CEi());
		defaultInterpolatedStringHandler.AppendFormatted(item32?.Stop);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CoJ());
		defaultInterpolatedStringHandler.AppendFormatted(item32.HasValue ? new int?(item32.GetValueOrDefault().BestKhz / 1000) : null);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.COW());
		defaultInterpolatedStringHandler.AppendFormatted(item32.HasValue ? new int?(item32.GetValueOrDefault().LastGoodKhz / 1000) : null);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CEJ());
		defaultInterpolatedStringHandler.AppendFormatted(item32?.Steps);
		Chk(text11, (byte)num5 != 0, defaultInterpolatedStringHandler.ToStringAndClear());
		Chk(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Coj(), !item31.Trace.Any((string t) => t.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fBt(), StringComparison.Ordinal)), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CoK());
		SimPort.Spec spec3 = ScanCard with
		{
			ClampAtKhz = 100000
		};
		(TuneOutcome Out, ClockScanPhase.Outcome? Got, SimPort Sim) tuple4 = DriveScan(spec3, Scan(spec3), mut);
		TuneOutcome item33 = tuple4.Out;
		ClockScanPhase.Outcome? item34 = tuple4.Got;
		string text12 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cok();
		int num6;
		if (item34.HasValue)
		{
			ClockScanPhase.Outcome valueOrDefault4 = item34.GetValueOrDefault();
			if (valueOrDefault4.Stop == ScanStop.ReadbackCeiling && valueOrDefault4.LastGoodKhz == 60000)
			{
				num6 = ((BenchesAt(item33, 120000) == 0) ? 1 : 0);
				goto IL_1216;
			}
		}
		num6 = 0;
		goto IL_1216;
		IL_0b6a:
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(28, 3);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Con());
		ClockScanPhase.Outcome? item35;
		defaultInterpolatedStringHandler.AppendFormatted(item35?.AnchorCapped);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.COW());
		defaultInterpolatedStringHandler.AppendFormatted(item35.HasValue ? new int?(item35.GetValueOrDefault().LastGoodKhz / 1000) : null);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CoO());
		defaultInterpolatedStringHandler.AppendFormatted(item35.HasValue ? new int?(item35.GetValueOrDefault().PreMarginKhz / 1000) : null);
		object text13;
		int num7;
		Chk((string)text13, (byte)num7 != 0, defaultInterpolatedStringHandler.ToStringAndClear());
		SimPort.Spec spec4 = ScanCard with
		{
			StallAtKhz = 270000
		};
		(TuneOutcome Out, ClockScanPhase.Outcome? Got, SimPort Sim) tuple5 = DriveScan(spec4, Scan(spec4), mut);
		item22 = tuple5.Out;
		item21 = tuple5.Got;
		text4 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Coo();
		if (item21.HasValue)
		{
			ClockScanPhase.Outcome valueOrDefault5 = item21.GetValueOrDefault();
			if (valueOrDefault5.FailedKhz == 270000 && !valueOrDefault5.FailedWasHang && valueOrDefault5.LastGoodKhz == 225000)
			{
				num2 = ((!item22.Trace.Any((string t) => t.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fBT(), StringComparison.Ordinal))) ? 1 : 0);
				goto IL_0cee;
			}
		}
		num2 = 0;
		goto IL_0cee;
		IL_0e14:
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(15, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.COv());
		defaultInterpolatedStringHandler.AppendFormatted(item28.HasValue ? new int?(item28.GetValueOrDefault().BestKhz / 1000) : null);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.COW());
		defaultInterpolatedStringHandler.AppendFormatted(item28.HasValue ? new int?(item28.GetValueOrDefault().LastGoodKhz / 1000) : null);
		string text14;
		int num8;
		Chk(text14, (byte)num8 != 0, defaultInterpolatedStringHandler.ToStringAndClear());
		Chk(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.COw(), item27.Trace.Any((string t) => t == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fbK()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.COX());
		EngineTuning.ScanT scan = EngineTuning.Builtin.Scan;
		double num9 = ClockScanRules.MergedPeak(3788.0, 3690.0);
		string text15 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.COx();
		bool item36 = !ClockScanRules.LooksLikeKnee(3725.0, num9, scan);
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(56, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.COY());
		defaultInterpolatedStringHandler.AppendFormatted(num9, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ui());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.COy());
		defaultInterpolatedStringHandler.AppendFormatted(num9 * scan.KneeRatio, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ui());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.COZ());
		Chk(text15, item36, defaultInterpolatedStringHandler.ToStringAndClear());
		Chk(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.COz(), ClockScanRules.LooksLikeKnee(3725.0, 3788.0, scan), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CoA());
		Chk(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Coa(), ClockScanRules.LooksLikeKnee(3600.0, ClockScanRules.MergedPeak(4147.0, 4140.0), scan), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CoB());
		Chk(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cob(), Math.Abs(ClockScanRules.MergedPeak(3788.0, 0.0) - 3788.0) < 0.01, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CoC());
		Chk(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Coc(), !ClockScanRules.AnchorIsEvidenced(knee: true, 0, 30000, 30000), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CoD());
		Chk(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cod(), ClockScanRules.AnchorIsEvidenced(knee: true, 0, 150000, 30000), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CoE());
		Chk(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Coe(), ClockScanRules.AnchorIsEvidenced(knee: false, 180000, 30000, 30000), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CoF());
		SimPort.Spec spec5 = SimPort.Spec.Rtx3080Short with
		{
			ArtifactAtKhz = 0,
			KneeAtKhz = 180000
		};
		var (tuneOutcome, outcome, _) = DriveScan(spec5, Scan(spec5), mut);
		var (tuneOutcome2, outcome2, _) = DriveScan(spec5, Scan(spec5)with
		{
			PeakRecheck = false
		}, mut);
		Chk(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cof(), tuneOutcome.Trace.Any((string x) => x.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eSS(), StringComparison.Ordinal) && x.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fbk(), StringComparison.Ordinal)), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CoG());
		Chk(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cog(), !tuneOutcome2.Trace.Any((string x) => x.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fbL(), StringComparison.Ordinal)), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CoH());
		string text16 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Coh();
		int num10;
		if (outcome.HasValue)
		{
			ClockScanPhase.Outcome valueOrDefault6 = outcome.GetValueOrDefault();
			if (valueOrDefault6.BestKhz == 150000 && valueOrDefault6.LastGoodKhz == 120000 && valueOrDefault6.Stop == ScanStop.Knee)
			{
				if (outcome2.HasValue)
				{
					valueOrDefault6 = outcome2.GetValueOrDefault();
					if (valueOrDefault6.BestKhz == 150000 && valueOrDefault6.LastGoodKhz == 120000)
					{
						num10 = ((valueOrDefault6.Stop == ScanStop.Knee) ? 1 : 0);
						goto IL_137a;
					}
				}
				num10 = 0;
				goto IL_137a;
			}
		}
		num10 = 0;
		goto IL_137a;
		IL_0732:
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(29, 3);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.COU());
		defaultInterpolatedStringHandler.AppendFormatted(BenchesAt(item27, 180000));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.COu());
		defaultInterpolatedStringHandler.AppendFormatted(item28?.KneeConfirmed);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aze());
		defaultInterpolatedStringHandler.AppendFormatted(item28?.Stop);
		Chk(text9, (byte)num3 != 0, defaultInterpolatedStringHandler.ToStringAndClear());
		text14 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.COV();
		if (item28.HasValue)
		{
			ClockScanPhase.Outcome valueOrDefault7 = item28.GetValueOrDefault();
			if (valueOrDefault7.BestKhz == 150000)
			{
				num8 = ((valueOrDefault7.LastGoodKhz == 120000) ? 1 : 0);
				goto IL_0e14;
			}
		}
		num8 = 0;
		goto IL_0e14;
		IL_137a:
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(12, 6);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BQR());
		defaultInterpolatedStringHandler.AppendFormatted(outcome.HasValue ? new int?(outcome.GetValueOrDefault().BestKhz / 1000) : null);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
		defaultInterpolatedStringHandler.AppendFormatted(outcome.HasValue ? new int?(outcome.GetValueOrDefault().LastGoodKhz / 1000) : null);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
		defaultInterpolatedStringHandler.AppendFormatted(outcome?.Stop);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BQc());
		defaultInterpolatedStringHandler.AppendFormatted(outcome2.HasValue ? new int?(outcome2.GetValueOrDefault().BestKhz / 1000) : null);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
		defaultInterpolatedStringHandler.AppendFormatted(outcome2.HasValue ? new int?(outcome2.GetValueOrDefault().LastGoodKhz / 1000) : null);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
		defaultInterpolatedStringHandler.AppendFormatted(outcome2?.Stop);
		Chk(text16, (byte)num10 != 0, defaultInterpolatedStringHandler.ToStringAndClear());
		SimPort.Spec spec6 = ScanCard with
		{
			KneeAtKhz = 180000,
			KneeIsTransient = true
		};
		(TuneOutcome Out, ClockScanPhase.Outcome? Got, SimPort Sim) tuple8 = DriveScan(spec6, Scan(spec6), mut);
		item29 = tuple8.Out;
		item30 = tuple8.Got;
		text10 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CoI();
		if (BenchesAt(item29, 180000) == 2)
		{
			if (item30.HasValue)
			{
				ClockScanPhase.Outcome valueOrDefault8 = item30.GetValueOrDefault();
				if (!valueOrDefault8.KneeConfirmed && valueOrDefault8.Stop == ScanStop.Unstable)
				{
					num4 = ((valueOrDefault8.LastGoodKhz == 210000) ? 1 : 0);
					goto IL_0123;
				}
			}
			num4 = 0;
		}
		else
		{
			num4 = 0;
		}
		goto IL_0123;
		IL_0a0d:
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(36, 4);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CoM());
		ClockScanPhase.Outcome? item37;
		defaultInterpolatedStringHandler.AppendFormatted(item37.HasValue ? new int?(item37.GetValueOrDefault().CeilingKhz / 1000) : null);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aze());
		defaultInterpolatedStringHandler.AppendFormatted(item37?.Stop);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.COW());
		defaultInterpolatedStringHandler.AppendFormatted(item37.HasValue ? new int?(item37.GetValueOrDefault().LastGoodKhz / 1000) : null);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Com());
		int num11;
		defaultInterpolatedStringHandler.AppendFormatted(num11);
		string text17;
		int num12;
		Chk(text17, (byte)num12 != 0, defaultInterpolatedStringHandler.ToStringAndClear());
		item35 = DriveScan(ScanCard, Scan(ScanCard, 0, 60000), mut).Got;
		text13 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CoN();
		if (item35.HasValue)
		{
			ClockScanPhase.Outcome valueOrDefault9 = item35.GetValueOrDefault();
			if (valueOrDefault9.AnchorCapped && valueOrDefault9.LastGoodKhz == 15000)
			{
				num7 = ((valueOrDefault9.PreMarginKhz == 255000) ? 1 : 0);
				goto IL_0b6a;
			}
		}
		num7 = 0;
		goto IL_0b6a;
		IL_1216:
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(28, 3);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CEi());
		defaultInterpolatedStringHandler.AppendFormatted(item34?.Stop);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.COW());
		defaultInterpolatedStringHandler.AppendFormatted(item34.HasValue ? new int?(item34.GetValueOrDefault().LastGoodKhz / 1000) : null);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CoL());
		defaultInterpolatedStringHandler.AppendFormatted(BenchesAt(item33, 120000));
		Chk(text12, (byte)num6 != 0, defaultInterpolatedStringHandler.ToStringAndClear());
		(TuneOutcome Out, ClockScanPhase.Outcome? Got, SimPort Sim) tuple9 = DriveScan(ScanCard, Scan(ScanCard, 150000), mut);
		item37 = tuple9.Got;
		num11 = tuple9.Sim.Applied.Count((string a) => a.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fbl()) || a.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fbM()));
		text17 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Col();
		if (item37.HasValue)
		{
			ClockScanPhase.Outcome valueOrDefault10 = item37.GetValueOrDefault();
			if (valueOrDefault10.CeilingKhz == 120000 && valueOrDefault10.Stop == ScanStop.Ceiling && valueOrDefault10.LastGoodKhz == 90000)
			{
				num12 = ((num11 == 0) ? 1 : 0);
				goto IL_0a0d;
			}
		}
		num12 = 0;
		goto IL_0a0d;
		void Chk(string text, bool item16, string d)
		{
			r.Add((_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CYh() + text, item16, d));
		}
	}

	private static PerfGatePhase.Setup Perf(SimPort.Spec spec, int offsetKhz, double? baseline = null)
	{
		return new PerfGatePhase.Setup(offsetKhz, spec.StockScore, baseline ?? spec.StockScore, new SimPort(spec).Bench(1, sampled: false).Hash, Quiet.ScoreGainFactor, 30000);
	}

	private static (TuneOutcome Out, PerfGatePhase.Outcome? Got, SimPort Sim) DrivePerf(SimPort.Spec spec, PerfGatePhase.Setup s, TuneEngine.Mutation mut = TuneEngine.Mutation.None)
	{
		SimPort simPort = new SimPort(spec);
		TuneCtx tuneCtx = new TuneCtx();
		return (Out: TunePump.Drive(tuneCtx, PerfGatePhase.Run(tuneCtx, s, mut), new LiveCardSink(simPort)), Got: tuneCtx.Perf, Sim: simPort);
	}

	private static List<(string Check, bool Ok, string Detail)> AssertPerf(TuneEngine.Mutation mut)
	{
		List<(string, bool, string)> r = new List<(string, bool, string)>();
		double num = (Quiet.ScoreGainFactor - 1.0) * 100.0;
		(TuneOutcome Out, PerfGatePhase.Outcome? Got, SimPort Sim) tuple = DrivePerf(ScanCard, Perf(ScanCard, 210000), mut);
		TuneOutcome item16 = tuple.Out;
		PerfGatePhase.Outcome? item17 = tuple.Got;
		SimPort item18 = tuple.Sim;
		string text2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CoQ();
		int num2;
		if (item17.HasValue)
		{
			PerfGatePhase.Outcome valueOrDefault = item17.GetValueOrDefault();
			if (valueOrDefault.OffsetKhz == 210000 && valueOrDefault.GateAttempts == 1 && valueOrDefault.Why == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BkV())
			{
				num2 = (valueOrDefault.Perf.HasValue ? 1 : 0);
				goto IL_09b1;
			}
		}
		num2 = 0;
		goto IL_09b1;
		IL_00ca:
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(22, 3);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Coq());
		PerfGatePhase.Outcome? item19;
		defaultInterpolatedStringHandler.AppendFormatted(item19.HasValue ? new int?(item19.GetValueOrDefault().OffsetKhz / 1000) : null);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.en());
		defaultInterpolatedStringHandler.AppendFormatted(item19?.GateAttempts);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BJp());
		defaultInterpolatedStringHandler.AppendFormatted(item19?.Why);
		string text3;
		int num3;
		Chk(text3, (byte)num3 != 0, defaultInterpolatedStringHandler.ToStringAndClear());
		(TuneOutcome Out, PerfGatePhase.Outcome? Got, SimPort Sim) tuple2 = DrivePerf(SimPort.Spec.SoakBreaker, Perf(SimPort.Spec.SoakBreaker, 75000), mut);
		TuneOutcome item20 = tuple2.Out;
		PerfGatePhase.Outcome? item21 = tuple2.Got;
		string text4 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CoX();
		int num4;
		if (item21.HasValue)
		{
			PerfGatePhase.Outcome valueOrDefault2 = item21.GetValueOrDefault();
			if (valueOrDefault2.OffsetKhz == 0 && valueOrDefault2.GateAttempts == 2 && valueOrDefault2.Why == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BoQ() && !valueOrDefault2.Perf.HasValue)
			{
				num4 = ((item20.Trace.Count((string t) => t.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eSS(), StringComparison.Ordinal)) == 1) ? 1 : 0);
				goto IL_0d96;
			}
		}
		num4 = 0;
		goto IL_0d96;
		IL_025a:
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(22, 3);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Coq());
		PerfGatePhase.Outcome? item22;
		defaultInterpolatedStringHandler.AppendFormatted(item22.HasValue ? new int?(item22.GetValueOrDefault().OffsetKhz / 1000) : null);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.en());
		defaultInterpolatedStringHandler.AppendFormatted(item22?.GateAttempts);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BJp());
		defaultInterpolatedStringHandler.AppendFormatted(item22?.Why);
		string text5;
		int num5;
		Chk(text5, (byte)num5 != 0, defaultInterpolatedStringHandler.ToStringAndClear());
		(TuneOutcome Out, PerfGatePhase.Outcome? Got, SimPort Sim) tuple3 = DrivePerf(ScanCard, Perf(ScanCard, 0), mut);
		TuneOutcome item23 = tuple3.Out;
		PerfGatePhase.Outcome? item24 = tuple3.Got;
		string text6 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CPD();
		int num6;
		if (item24.HasValue)
		{
			PerfGatePhase.Outcome valueOrDefault3 = item24.GetValueOrDefault();
			if (valueOrDefault3.OffsetKhz == 0 && valueOrDefault3.Why == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CPd() && valueOrDefault3.GateAttempts == 0)
			{
				num6 = ((item23.Trace.Count == 1) ? 1 : 0);
				goto IL_0ba1;
			}
		}
		num6 = 0;
		goto IL_0ba1;
		IL_03b4:
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(14, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BQK());
		defaultInterpolatedStringHandler.AppendFormatted(item17?.ClaimGainPct, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.vb());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CoV());
		defaultInterpolatedStringHandler.AppendFormatted(item17?.ClaimFloorPct, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.vb());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BUR());
		string text7;
		int num7;
		Chk(text7, (byte)num7 != 0, defaultInterpolatedStringHandler.ToStringAndClear());
		string text8 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cov();
		bool item25 = item16.Trace.Count((string t) => t.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eSS(), StringComparison.Ordinal)) == 2 && item16.Trace.Count((string t) => t.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CYn(), StringComparison.Ordinal)) == 1;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(15, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cny());
		defaultInterpolatedStringHandler.AppendFormatted(item16.Trace.Count((string t) => t.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eSS(), StringComparison.Ordinal)));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CoW());
		defaultInterpolatedStringHandler.AppendFormatted(item16.Trace.Count((string t) => t.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CYn(), StringComparison.Ordinal)));
		Chk(text8, item25, defaultInterpolatedStringHandler.ToStringAndClear());
		Chk(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bFx(), item18.Final == LeverSet.Stock && item18.RestoreCalls >= 1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bFY() + item18.Final.Brief());
		item19 = DrivePerf(SimPort.Spec.SoakBreaker, Perf(SimPort.Spec.SoakBreaker, 60000), mut).Got;
		text3 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cow();
		if (item19.HasValue)
		{
			PerfGatePhase.Outcome valueOrDefault4 = item19.GetValueOrDefault();
			if (valueOrDefault4.OffsetKhz == 45000 && valueOrDefault4.GateAttempts == 2)
			{
				num3 = ((valueOrDefault4.Why == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BkV()) ? 1 : 0);
				goto IL_00ca;
			}
		}
		num3 = 0;
		goto IL_00ca;
		IL_0624:
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(22, 3);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Coq());
		PerfGatePhase.Outcome? item26;
		defaultInterpolatedStringHandler.AppendFormatted(item26.HasValue ? new int?(item26.GetValueOrDefault().OffsetKhz / 1000) : null);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.en());
		defaultInterpolatedStringHandler.AppendFormatted(item26?.GateAttempts);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BJp());
		defaultInterpolatedStringHandler.AppendFormatted(item26?.Why);
		string text9;
		int num8;
		Chk(text9, (byte)num8 != 0, defaultInterpolatedStringHandler.ToStringAndClear());
		SimPort.Spec spec = SimPort.Spec.SoakBreaker with
		{
			SoakUnstableAtKhz = 30000,
			SoakScoreFactor = 1.02
		};
		item22 = DrivePerf(spec, Perf(spec, 60000, spec.StockScore * 1.12), mut).Got;
		text5 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CPc();
		if (item22.HasValue)
		{
			PerfGatePhase.Outcome valueOrDefault5 = item22.GetValueOrDefault();
			if (valueOrDefault5.OffsetKhz == 60000 && valueOrDefault5.GateAttempts == 1)
			{
				num5 = ((valueOrDefault5.Why == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BkV()) ? 1 : 0);
				goto IL_025a;
			}
		}
		num5 = 0;
		goto IL_025a;
		IL_079e:
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(35, 5);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Coq());
		PerfGatePhase.Outcome? item27;
		defaultInterpolatedStringHandler.AppendFormatted(item27.HasValue ? new int?(item27.GetValueOrDefault().OffsetKhz / 1000) : null);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BJp());
		defaultInterpolatedStringHandler.AppendFormatted(item27?.Why);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Coz());
		defaultInterpolatedStringHandler.AppendFormatted(item27?.ClaimGainPct, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CPA());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CPa());
		defaultInterpolatedStringHandler.AppendFormatted(item27?.TunedScore, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.vb());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CPB());
		defaultInterpolatedStringHandler.AppendFormatted(item27?.AbStockScore, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.vb());
		string text10;
		int num9;
		Chk(text10, (byte)num9 != 0, defaultInterpolatedStringHandler.ToStringAndClear());
		SimPort.Spec spec2 = ScanCard with
		{
			ClampAtKhz = 100000
		};
		(TuneOutcome Out, PerfGatePhase.Outcome? Got, SimPort Sim) tuple4 = DrivePerf(spec2, Perf(spec2, 210000), mut);
		TuneOutcome item28 = tuple4.Out;
		item26 = tuple4.Got;
		text9 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CPb();
		if (item26.HasValue)
		{
			PerfGatePhase.Outcome valueOrDefault6 = item26.GetValueOrDefault();
			if (valueOrDefault6.OffsetKhz == 0 && valueOrDefault6.GateAttempts == 1 && valueOrDefault6.Why == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CPC())
			{
				num8 = ((item28.Trace.Count((string t) => t.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eSS(), StringComparison.Ordinal)) == 1) ? 1 : 0);
				goto IL_0624;
			}
		}
		num8 = 0;
		goto IL_0624;
		IL_09b1:
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(22, 3);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Coq());
		defaultInterpolatedStringHandler.AppendFormatted(item17.HasValue ? new int?(item17.GetValueOrDefault().OffsetKhz / 1000) : null);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.en());
		defaultInterpolatedStringHandler.AppendFormatted(item17?.GateAttempts);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BJp());
		defaultInterpolatedStringHandler.AppendFormatted(item17?.Why);
		Chk(text2, (byte)num2 != 0, defaultInterpolatedStringHandler.ToStringAndClear());
		string text11 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CoR();
		bool item29 = item17.HasValue && Math.Abs(item17.GetValueOrDefault().AbStockScore - ScanCard.StockScore) < 1E-09;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(15, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cor());
		defaultInterpolatedStringHandler.AppendFormatted(item17?.AbStockScore, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.vb());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CoS());
		defaultInterpolatedStringHandler.AppendFormatted(ScanCard.StockScore);
		Chk(text11, item29, defaultInterpolatedStringHandler.ToStringAndClear());
		string text12 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cos();
		int num10;
		if (item17.HasValue)
		{
			PerfGatePhase.Outcome valueOrDefault7 = item17.GetValueOrDefault();
			BenchObserved? perf = valueOrDefault7.Perf;
			if (perf.HasValue)
			{
				BenchObserved valueOrDefault8 = perf.GetValueOrDefault();
				if (Math.Abs(valueOrDefault7.TunedScore - valueOrDefault8.Score) < 1E-09)
				{
					num10 = ((valueOrDefault8.Samples >= 35) ? 1 : 0);
					goto IL_0c16;
				}
			}
		}
		num10 = 0;
		goto IL_0c16;
		IL_0ba1:
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(11, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CPE());
		defaultInterpolatedStringHandler.AppendFormatted(item24?.Why);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CPe());
		defaultInterpolatedStringHandler.AppendFormatted(item23.Trace.Count);
		Chk(text6, (byte)num6 != 0, defaultInterpolatedStringHandler.ToStringAndClear());
		return r;
		IL_0c16:
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(21, 3);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CoT());
		defaultInterpolatedStringHandler.AppendFormatted(item17?.TunedScore, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.vb());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cot());
		defaultInterpolatedStringHandler.AppendFormatted(item17?.Perf?.Score, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.vb());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CoU());
		defaultInterpolatedStringHandler.AppendFormatted(item17?.Perf?.Samples);
		Chk(text12, (byte)num10 != 0, defaultInterpolatedStringHandler.ToStringAndClear());
		text7 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cou();
		if (item17.HasValue)
		{
			PerfGatePhase.Outcome valueOrDefault9 = item17.GetValueOrDefault();
			if (valueOrDefault9.ClaimGainPct > valueOrDefault9.ClaimFloorPct)
			{
				num7 = ((Math.Abs(valueOrDefault9.ClaimFloorPct - num) < 1E-09) ? 1 : 0);
				goto IL_03b4;
			}
		}
		num7 = 0;
		goto IL_03b4;
		IL_0d96:
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(31, 4);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Coq());
		defaultInterpolatedStringHandler.AppendFormatted(item21.HasValue ? new int?(item21.GetValueOrDefault().OffsetKhz / 1000) : null);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.en());
		defaultInterpolatedStringHandler.AppendFormatted(item21?.GateAttempts);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BJp());
		defaultInterpolatedStringHandler.AppendFormatted(item21?.Why);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.COm());
		defaultInterpolatedStringHandler.AppendFormatted(item20.Trace.Count((string t) => t.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eSS(), StringComparison.Ordinal)));
		Chk(text4, (byte)num4 != 0, defaultInterpolatedStringHandler.ToStringAndClear());
		(TuneOutcome Out, PerfGatePhase.Outcome? Got, SimPort Sim) tuple5 = DrivePerf(SimPort.Spec.BurstBreaker, Perf(SimPort.Spec.BurstBreaker, 90000), mut);
		PerfGatePhase.Outcome? item30 = tuple5.Got;
		SimPort item31 = tuple5.Sim;
		string text13 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cox();
		int num11;
		if (item30.HasValue)
		{
			PerfGatePhase.Outcome valueOrDefault10 = item30.GetValueOrDefault();
			if (valueOrDefault10.OffsetKhz == 75000 && valueOrDefault10.GateAttempts == 2 && valueOrDefault10.Why == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BkV())
			{
				num11 = ((item31.Recoveries == 1) ? 1 : 0);
				goto IL_0f29;
			}
		}
		num11 = 0;
		goto IL_0f29;
		IL_0f29:
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(34, 4);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Coq());
		defaultInterpolatedStringHandler.AppendFormatted(item30.HasValue ? new int?(item30.GetValueOrDefault().OffsetKhz / 1000) : null);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.en());
		defaultInterpolatedStringHandler.AppendFormatted(item30?.GateAttempts);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BJp());
		defaultInterpolatedStringHandler.AppendFormatted(item30?.Why);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CoY());
		defaultInterpolatedStringHandler.AppendFormatted(item31.Recoveries);
		Chk(text13, (byte)num11 != 0, defaultInterpolatedStringHandler.ToStringAndClear());
		SimPort.Spec spec3 = ScanCard with
		{
			FlatFromKhz = 100
		};
		item27 = DrivePerf(spec3, Perf(spec3, 210000), mut).Got;
		text10 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Coy();
		if (item27.HasValue)
		{
			PerfGatePhase.Outcome valueOrDefault11 = item27.GetValueOrDefault();
			if (valueOrDefault11.OffsetKhz == 0 && valueOrDefault11.Why == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CoZ() && !valueOrDefault11.Perf.HasValue && item27.HasValue)
			{
				PerfGatePhase.Outcome valueOrDefault12 = item27.GetValueOrDefault();
				num9 = ((Math.Abs(valueOrDefault12.TunedScore - valueOrDefault12.AbStockScore) < 1E-09) ? 1 : 0);
				goto IL_079e;
			}
		}
		num9 = 0;
		goto IL_079e;
		void Chk(string text, bool item15, string d)
		{
			r.Add((_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CYI() + text, item15, d));
		}
	}

	private static TuneEngine.Setup Uv(SimPort.Spec spec, int lastGoodKhz, int lockMhz = 1950, int fatalKhz = 0, bool terminal = true, PowerCapPhase.Setup? cap = null)
	{
		return new TuneEngine.Setup(lastGoodKhz, fatalKhz, lockMhz, 12, spec.StockScore, 0.97, 450000, 0, 0, cap, 3, 0, new SimPort(spec).Bench(1, sampled: false).Hash, 1.0015, 2.0, terminal);
	}

	private static (TuneOutcome Out, TuneCtx Ctx, SimPort Sim) DriveUv(SimPort.Spec spec, TuneEngine.Setup s, TuneEngine.Mutation mut = TuneEngine.Mutation.None)
	{
		SimPort simPort = new SimPort(spec);
		TuneCtx tuneCtx = new TuneCtx();
		return (Out: TunePump.Drive(tuneCtx, TuneEngine.UvPhase(tuneCtx, s, mut), new LiveCardSink(simPort)), Ctx: tuneCtx, Sim: simPort);
	}

	private static int UvProbes(TuneOutcome o)
	{
		return o.Trace.Count((string t) => t.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eSS(), StringComparison.Ordinal) && t.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CPo()));
	}

	private static List<(string Check, bool Ok, string Detail)> AssertUv(TuneEngine.Mutation mut)
	{
		List<(string, bool, string)> r = new List<(string, bool, string)>();
		SimPort.Spec spec = ScanCard with
		{
			FlatFromKhz = 240000,
			MvFloorMv = 880,
			UnstableAtKhz = 400000
		};
		TuneOutcome item13 = DriveUv(spec, Uv(spec, 210000), mut).Out;
		string text2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CPF();
		bool item14 = UvProbes(item13) == 3 && item13.Trace.Any((string t) => t.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fAY(), StringComparison.Ordinal) && t.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fbm())) && item13.Finished && item13.Shipped.Khz == 270000;
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(23, 3);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CPf());
		defaultInterpolatedStringHandler.AppendFormatted(UvProbes(item13));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bfF());
		defaultInterpolatedStringHandler.AppendFormatted(item13.Shipped);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bfB());
		defaultInterpolatedStringHandler.AppendFormatted(item13.Trace.FirstOrDefault((string t) => t.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fAY(), StringComparison.Ordinal)));
		Chk(text2, item14, defaultInterpolatedStringHandler.ToStringAndClear());
		SimPort.Spec spec2 = ScanCard with
		{
			ArtifactAtKhz = 270000,
			UnstableAtKhz = 500000
		};
		TuneOutcome item15 = DriveUv(spec2, Uv(spec2, 210000), mut).Out;
		string text3 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CPG();
		bool item16 = UvProbes(item15) == 2 && item15.Finished && item15.Shipped.Khz == 210000;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(22, 3);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CPf());
		defaultInterpolatedStringHandler.AppendFormatted(UvProbes(item15));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bfF());
		defaultInterpolatedStringHandler.AppendFormatted(item15.Shipped);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bff());
		defaultInterpolatedStringHandler.AppendFormatted(item15.Note);
		Chk(text3, item16, defaultInterpolatedStringHandler.ToStringAndClear());
		SimPort.Spec spec3 = SimPort.Spec.Rtx3070Ti with
		{
			RefuseLock = true
		};
		PowerCapPhase.Setup value = new PowerCapPhase.Setup(0, 300000, 200000, 1604.0, 1.005, 1400.0, 0, 300000, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		(TuneOutcome Out, TuneCtx Ctx, SimPort Sim) tuple = DriveUv(spec3, Uv(spec3, 210000, 1950, 0, terminal: true, value), mut);
		TuneOutcome item17 = tuple.Out;
		TuneCtx item18 = tuple.Ctx;
		SimPort item19 = tuple.Sim;
		string text4 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CPg();
		int num;
		PowerCapPhase.Outcome? powerCap;
		TuneEngine.UvOutcome? uv;
		if (UvProbes(item17) == 0)
		{
			uv = item18.Uv;
			if (uv.HasValue)
			{
				TuneEngine.UvOutcome valueOrDefault = uv.GetValueOrDefault();
				if (valueOrDefault.NoLockPath && valueOrDefault.ShippedKhz == 210000)
				{
					powerCap = item18.PowerCap;
					if (powerCap.HasValue)
					{
						PowerCapPhase.Outcome valueOrDefault2 = powerCap.GetValueOrDefault();
						if (valueOrDefault2.Accepted && valueOrDefault2.OffsetKhz == 210000 && item17.Finished && item17.Shipped.Khz == 210000)
						{
							num = ((!item19.Applied.Any((string a) => a.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fbN()))) ? 1 : 0);
							goto IL_0384;
						}
					}
				}
			}
		}
		num = 0;
		goto IL_0384;
		IL_0384:
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(30, 5);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CPf());
		defaultInterpolatedStringHandler.AppendFormatted(UvProbes(item17));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CPH());
		defaultInterpolatedStringHandler.AppendFormatted(item18.Uv?.NoLockPath);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bAI());
		defaultInterpolatedStringHandler.AppendFormatted(item18.PowerCap?.Accepted);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BZn());
		powerCap = item18.PowerCap;
		defaultInterpolatedStringHandler.AppendFormatted(powerCap.HasValue ? new int?(powerCap.GetValueOrDefault().OffsetKhz / 1000) : null);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bfF());
		defaultInterpolatedStringHandler.AppendFormatted(item17.Shipped);
		Chk(text4, (byte)num != 0, defaultInterpolatedStringHandler.ToStringAndClear());
		var (tuneOutcome, tuneCtx, _) = DriveUv(ScanCard, Uv(ScanCard, 210000), mut);
		Chk(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CPh(), tuneOutcome.Trace.Any(delegate(string t)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(35, 1);
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eSS());
			defaultInterpolatedStringHandler2.AppendFormatted(40);
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fbn());
			return t.StartsWith(defaultInterpolatedStringHandler2.ToStringAndClear(), StringComparison.Ordinal);
		}) && (tuneCtx.Uv?.LockedRef.HasValue ?? false), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CPI() + string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qg(), tuneOutcome.Trace.Skip(1).Take(3)));
		SimPort.Spec spec4 = SimPort.Spec.SoakBreaker with
		{
			SoakUnstableAtKhz = 40000
		};
		(TuneOutcome Out, TuneCtx Ctx, SimPort Sim) tuple3 = DriveUv(spec4, Uv(spec4, 45000, 1950, 105000), mut);
		TuneOutcome item20 = tuple3.Out;
		TuneCtx item21 = tuple3.Ctx;
		string text5 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CPi();
		int num2;
		if (item20.Finished && item20.Shipped.Khz == 0 && item20.Note == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bFt())
		{
			uv = item21.Uv;
			num2 = ((uv.HasValue && !uv.GetValueOrDefault().Accepted) ? 1 : 0);
		}
		else
		{
			num2 = 0;
		}
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(14, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bfh());
		defaultInterpolatedStringHandler.AppendFormatted(item20.Shipped);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bff());
		defaultInterpolatedStringHandler.AppendFormatted(item20.Note);
		Chk(text5, (byte)num2 != 0, defaultInterpolatedStringHandler.ToStringAndClear());
		(TuneOutcome Out, TuneCtx Ctx, SimPort Sim) tuple4 = DriveUv(SimPort.Spec.SoakBreaker, Uv(SimPort.Spec.SoakBreaker, 45000, 1950, 0, terminal: false), mut);
		TuneOutcome item22 = tuple4.Out;
		TuneCtx item23 = tuple4.Ctx;
		string text6 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CPJ();
		uv = item23.Uv;
		int num3;
		if (uv.HasValue)
		{
			TuneEngine.UvOutcome valueOrDefault3 = uv.GetValueOrDefault();
			if (!valueOrDefault3.Accepted && valueOrDefault3.Note == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BoQ() && item22.Reason == AbortReason.None && !item22.Finished)
			{
				num3 = ((!item22.Trace.Any((string t) => t.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.esb(), StringComparison.Ordinal) || t.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.esa(), StringComparison.Ordinal))) ? 1 : 0);
				goto IL_0734;
			}
		}
		num3 = 0;
		goto IL_0734;
		IL_08ab:
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(10, 3);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.asz());
		TuneCtx item24;
		defaultInterpolatedStringHandler.AppendFormatted(item24.Uv?.Accepted);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
		uv = item24.Uv;
		defaultInterpolatedStringHandler.AppendFormatted(uv.HasValue ? new int?(uv.GetValueOrDefault().ShippedKhz / 1000) : null);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cot());
		defaultInterpolatedStringHandler.AppendFormatted((!(item24.Uv?.Soak).HasValue) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ke() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aDR());
		object text7;
		int num4;
		Chk((string)text7, (byte)num4 != 0, defaultInterpolatedStringHandler.ToStringAndClear());
		return r;
		IL_0734:
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(22, 4);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.asz());
		defaultInterpolatedStringHandler.AppendFormatted(item23.Uv?.Accepted);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
		defaultInterpolatedStringHandler.AppendFormatted(item23.Uv?.Note);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.em());
		defaultInterpolatedStringHandler.AppendFormatted(item22.Reason);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CPj());
		defaultInterpolatedStringHandler.AppendFormatted(item22.Finished);
		Chk(text6, (byte)num3 != 0, defaultInterpolatedStringHandler.ToStringAndClear());
		(TuneOutcome Out, TuneCtx Ctx, SimPort Sim) tuple5 = DriveUv(ScanCard, Uv(ScanCard, 210000, 1950, 0, terminal: false), mut);
		TuneOutcome item25 = tuple5.Out;
		item24 = tuple5.Ctx;
		text7 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CPK();
		uv = item24.Uv;
		if (uv.HasValue)
		{
			TuneEngine.UvOutcome valueOrDefault4 = uv.GetValueOrDefault();
			if (valueOrDefault4.Accepted && valueOrDefault4.ShippedKhz > 0 && valueOrDefault4.Soak.HasValue && valueOrDefault4.LockMhz == 1950 && !item25.Finished)
			{
				num4 = ((item25.Reason == AbortReason.None) ? 1 : 0);
				goto IL_08ab;
			}
		}
		num4 = 0;
		goto IL_08ab;
		void Chk(string text, bool item12, string d)
		{
			r.Add((_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CYi() + text, item12, d));
		}
	}

	private static NvRun.Setup RunSetup(bool temp = true, PowerCapPhase.Setup? cap = null, int warm = 0, EngineTuning? tuning = null)
	{
		return new NvRun.Setup(warm > 0, warm, Unknown, FanPinned: true, (tuning ?? EngineTuning.Builtin).Scan.StepKhz, 450000, 0, 0, 3, temp, cap, tuning);
	}

	private static (TuneOutcome Out, TuneCtx Ctx, SimPort Sim) DriveRun(SimPort.Spec spec, NvRun.Setup s, TuneEngine.Mutation mut = TuneEngine.Mutation.None)
	{
		SimPort simPort = new SimPort(spec);
		TuneCtx tuneCtx = new TuneCtx();
		return (Out: TunePump.Drive(tuneCtx, NvRun.Run(tuneCtx, s, mut), new LiveCardSink(simPort, writesToRealSettings: false, null, s.Tuning)), Ctx: tuneCtx, Sim: simPort);
	}

	private static int At(TuneOutcome o, string tag)
	{
		int num = 0;
		foreach (string item in o.Trace)
		{
			if (item.Contains(tag, StringComparison.Ordinal))
			{
				return num;
			}
			num++;
		}
		return int.MaxValue;
	}

	private static List<(string Check, bool Ok, string Detail)> AssertRun(TuneEngine.Mutation mut)
	{
		List<(string, bool, string)> r = new List<(string, bool, string)>();
		(TuneOutcome, TuneCtx, SimPort) tuple = DriveRun(RunCard, RunSetup(), mut);
		TuneOutcome o = tuple.Item1;
		TuneCtx item23 = tuple.Item2;
		string[] array = new string[6]
		{
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CPk(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CPL(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CPl(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CPM(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CPm(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CPN()
		};
		bool flag = true;
		for (int i = 1; i < array.Length; i++)
		{
			flag &= At(o, array[i - 1]) < At(o, array[i]) && At(o, array[i]) != int.MaxValue;
		}
		Chk(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CPn(), flag, string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET(), array.Select((string t) => t + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BZn() + ((At(o, t) == int.MaxValue) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bw() : At(o, t).ToString()))));
		string text3 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CPO();
		int num;
		TuneEngine.UvOutcome? uv;
		if (At(o, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CPo()) == int.MaxValue)
		{
			uv = item23.Uv;
			if (uv.HasValue)
			{
				TuneEngine.UvOutcome valueOrDefault = uv.GetValueOrDefault();
				if (valueOrDefault.Accepted)
				{
					num = ((valueOrDefault.ShippedKhz == 210000) ? 1 : 0);
					goto IL_015e;
				}
			}
			num = 0;
		}
		else
		{
			num = 0;
		}
		goto IL_015e;
		IL_015e:
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(10, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CPP());
		defaultInterpolatedStringHandler.AppendFormatted(At(o, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CPo()));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bwq());
		uv = item23.Uv;
		defaultInterpolatedStringHandler.AppendFormatted(uv.HasValue ? new int?(uv.GetValueOrDefault().ShippedKhz / 1000) : null);
		Chk(text3, (byte)num != 0, defaultInterpolatedStringHandler.ToStringAndClear());
		string text4 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CPp();
		NvRun.Outcome? run = item23.Run;
		int num2;
		if (run.HasValue)
		{
			NvRun.Outcome valueOrDefault2 = run.GetValueOrDefault();
			if (valueOrDefault2.LockMhz == 1950 && valueOrDefault2.UvSkip == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX() && !valueOrDefault2.ClockStuck && valueOrDefault2.Cold.HasValue && valueOrDefault2.Hot.HasValue)
			{
				uv = item23.Uv;
				num2 = ((uv.HasValue && uv.GetValueOrDefault().LockMhz == 1950) ? 1 : 0);
				goto IL_1ead;
			}
		}
		num2 = 0;
		goto IL_1ead;
		IL_0298:
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(49, 6);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.asY());
		TuneCtx item24;
		defaultInterpolatedStringHandler.AppendFormatted((!(item24.Run?.Hot).HasValue) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ke() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZU());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CPY());
		defaultInterpolatedStringHandler.AppendFormatted(item24.Run?.UvSkip);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cpa());
		TuneOutcome item25;
		defaultInterpolatedStringHandler.AppendFormatted(item25.Trace.Count((string t) => t.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fbO(), StringComparison.Ordinal)));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CPj());
		defaultInterpolatedStringHandler.AppendFormatted(item25.Finished);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.em());
		defaultInterpolatedStringHandler.AppendFormatted(item25.Reason);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bff());
		defaultInterpolatedStringHandler.AppendFormatted(item25.Note);
		string text5;
		int num3;
		Chk(text5, (byte)num3 != 0, defaultInterpolatedStringHandler.ToStringAndClear());
		(TuneOutcome Out, TuneCtx Ctx, SimPort Sim) tuple2 = DriveRun(RunCard with
		{
			SoakUnstableAtKhz = 1
		}, RunSetup(), mut);
		TuneOutcome item26 = tuple2.Out;
		TuneCtx item27 = tuple2.Ctx;
		string text6 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CpB();
		uv = item27.Uv;
		int num4;
		if (uv.HasValue && !uv.GetValueOrDefault().Accepted && !item27.MaxCool.HasValue && item27.Perf.HasValue)
		{
			run = item27.Run;
			if (run.HasValue && run.GetValueOrDefault().UvSkip == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX() && item26.Finished && item26.Shipped.Khz == 0)
			{
				num4 = ((item26.Reason == AbortReason.None) ? 1 : 0);
				goto IL_1287;
			}
		}
		num4 = 0;
		goto IL_1287;
		IL_04c8:
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(29, 4);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bfe());
		TuneOutcome item28;
		defaultInterpolatedStringHandler.AppendFormatted(item28.Finished);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.em());
		defaultInterpolatedStringHandler.AppendFormatted(item28.Reason);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bff());
		defaultInterpolatedStringHandler.AppendFormatted(item28.Note);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CPV());
		TuneCtx item29;
		PerfGatePhase.Outcome? perf = item29.Perf;
		defaultInterpolatedStringHandler.AppendFormatted(perf.HasValue ? new int?(perf.GetValueOrDefault().OffsetKhz / 1000) : null);
		string text7;
		int num5;
		Chk(text7, (byte)num5 != 0, defaultInterpolatedStringHandler.ToStringAndClear());
		TuneOutcome item30 = DriveRun(RunCard, RunSetup(temp: true, null, 60), mut).Out;
		string text8 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cpf();
		bool item31 = At(item30, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CpF()) < At(item30, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CPk()) && item30.Finished;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(25, 3);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CpG());
		defaultInterpolatedStringHandler.AppendFormatted(At(item30, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CpF()));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cpg());
		defaultInterpolatedStringHandler.AppendFormatted(At(item30, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CPk()));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CPj());
		defaultInterpolatedStringHandler.AppendFormatted(item30.Finished);
		Chk(text8, item31, defaultInterpolatedStringHandler.ToStringAndClear());
		string text9 = Path.Combine(Path.GetTempPath(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CpH());
		Directory.CreateDirectory(text9);
		(string, SimPort.Spec)[] array2 = new(string, SimPort.Spec)[2]
		{
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cph(), RunCard),
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CpI(), SimPort.Spec.SoakBreaker)
		};
		for (int j = 0; j < array2.Length; j++)
		{
			(string, SimPort.Spec) tuple3 = array2[j];
			string item32 = tuple3.Item1;
			SimPort.Spec item33 = tuple3.Item2;
			string path = Path.Combine(text9, item32 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cdu());
			if (File.Exists(path))
			{
				File.Delete(path);
			}
			TuneCtx tuneCtx = new TuneCtx();
			TuneOutcome tuneOutcome;
			using (RunJournal journal = RunJournal.OpenAtPath(path))
			{
				tuneOutcome = TunePump.Drive(tuneCtx, NvRun.Run(tuneCtx, RunSetup(), mut), new LiveCardSink(new JournallingPort(new SimPort(item33), journal)));
			}
			JournalPort journalPort = JournalPort.FromLines(File.ReadLines(path));
			TuneCtx tuneCtx2 = new TuneCtx();
			TuneOutcome tuneOutcome2 = TunePump.Drive(tuneCtx2, NvRun.Run(tuneCtx2, RunSetup(), mut), new LiveCardSink(journalPort));
			Comparison.Report report = Comparison.CompareDecisions(tuneOutcome, tuneOutcome2);
			string text10 = item32 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cpi();
			bool item34 = report.Fail == 0 && journalPort.RanOutOfTape == 0 && journalPort.Divergences.Count == 0;
			string line = report.Line;
			string text11 = ((report.Divergences.Count > 0) ? (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ti() + report.Divergences[0]) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(13, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CpJ());
			defaultInterpolatedStringHandler.AppendFormatted(journalPort.RanOutOfTape);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cpj());
			defaultInterpolatedStringHandler.AppendFormatted((journalPort.Divergences.Count > 0) ? journalPort.Divergences[0] : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kw());
			Chk(text10, item34, line + text11 + defaultInterpolatedStringHandler.ToStringAndClear());
			string text12 = item32 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CpK();
			bool item35 = tuneCtx2.Perf?.OffsetKhz == tuneCtx.Perf?.OffsetKhz && tuneCtx2.Uv?.ShippedKhz == tuneCtx.Uv?.ShippedKhz && tuneCtx2.Uv?.Accepted == tuneCtx.Uv?.Accepted && tuneCtx2.MaxCool?.Accepted == tuneCtx.MaxCool?.Accepted && tuneCtx2.Run?.LockMhz == tuneCtx.Run?.LockMhz && tuneOutcome2.Finished == tuneOutcome.Finished;
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(28, 8);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cpk());
			defaultInterpolatedStringHandler.AppendFormatted(tuneCtx.Perf?.OffsetKhz);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
			defaultInterpolatedStringHandler.AppendFormatted(tuneCtx2.Perf?.OffsetKhz);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CpL());
			defaultInterpolatedStringHandler.AppendFormatted(tuneCtx.Uv?.ShippedKhz);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
			defaultInterpolatedStringHandler.AppendFormatted(tuneCtx2.Uv?.ShippedKhz);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cpl());
			defaultInterpolatedStringHandler.AppendFormatted(tuneCtx.MaxCool?.Accepted);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
			defaultInterpolatedStringHandler.AppendFormatted(tuneCtx2.MaxCool?.Accepted);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CpM());
			defaultInterpolatedStringHandler.AppendFormatted(tuneCtx.Run?.LockMhz);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
			defaultInterpolatedStringHandler.AppendFormatted(tuneCtx2.Run?.LockMhz);
			Chk(text12, item35, defaultInterpolatedStringHandler.ToStringAndClear());
		}
		return r;
		IL_0de6:
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(18, 4);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.asz());
		TuneCtx item36;
		defaultInterpolatedStringHandler.AppendFormatted(item36.Uv?.NoLockPath);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
		uv = item36.Uv;
		defaultInterpolatedStringHandler.AppendFormatted(uv.HasValue ? new int?(uv.GetValueOrDefault().ShippedKhz / 1000) : null);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bAI());
		defaultInterpolatedStringHandler.AppendFormatted(item36.PowerCap?.Accepted);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bfF());
		TuneOutcome item37;
		defaultInterpolatedStringHandler.AppendFormatted(item37.Shipped);
		string text13;
		int num6;
		Chk(text13, (byte)num6 != 0, defaultInterpolatedStringHandler.ToStringAndClear());
		(TuneOutcome Out, TuneCtx Ctx, SimPort Sim) tuple4 = DriveRun(RunCard with
		{
			FanPinDecayPerBench = 3
		}, RunSetup(temp: true, null, 60), mut);
		TuneOutcome item38 = tuple4.Out;
		TuneCtx item39 = tuple4.Ctx;
		BaselinePhase.Outcome value = item39.Run.Value.Cold.Value;
		string text14 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cpc();
		bool item40 = item38.Finished && item39.Run.Value.PinBroken && !value.Fresh.Pinned && !ResultAssembler.Assemble(item39, In, mut).Result.FanPinHeld.Value;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(32, 3);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CpD());
		defaultInterpolatedStringHandler.AppendFormatted(item39.Run?.PinBroken);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cpd());
		defaultInterpolatedStringHandler.AppendFormatted(value.Fresh.Pinned);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CPj());
		defaultInterpolatedStringHandler.AppendFormatted(item38.Finished);
		Chk(text14, item40, defaultInterpolatedStringHandler.ToStringAndClear());
		TuneCtx item41 = DriveRun(RunCard, RunSetup(temp: true, null, 60), mut).Ctx;
		string text15 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CpE();
		run = item41.Run;
		bool item42 = run.HasValue && !run.GetValueOrDefault().PinBroken && item41.Run.Value.Cold.Value.Fresh.Pinned && ResultAssembler.Assemble(item41, In, mut).Result.FanPinHeld.GetValueOrDefault();
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(22, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CpD());
		defaultInterpolatedStringHandler.AppendFormatted(item41.Run?.PinBroken);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cpd());
		defaultInterpolatedStringHandler.AppendFormatted(item41.Run?.Cold?.Fresh.Pinned);
		Chk(text15, item42, defaultInterpolatedStringHandler.ToStringAndClear());
		(TuneOutcome Out, TuneCtx Ctx, SimPort Sim) tuple5 = DriveRun(RunCard with
		{
			DieOnBench = 1
		}, RunSetup(temp: true, null, 60), mut);
		item28 = tuple5.Out;
		item29 = tuple5.Ctx;
		text7 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cpe();
		if (item28.Finished)
		{
			perf = item29.Perf;
			if (perf.HasValue && perf.GetValueOrDefault().OffsetKhz == 210000)
			{
				num5 = ((At(item28, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CpF()) < At(item28, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CPk())) ? 1 : 0);
				goto IL_04c8;
			}
		}
		num5 = 0;
		goto IL_04c8;
		IL_1287:
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(38, 6);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.asz());
		defaultInterpolatedStringHandler.AppendFormatted(item27.Uv?.Accepted);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
		defaultInterpolatedStringHandler.AppendFormatted(item27.Uv?.Note);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cpb());
		defaultInterpolatedStringHandler.AppendFormatted((!item27.MaxCool.HasValue) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ke() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZU());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CPV());
		perf = item27.Perf;
		defaultInterpolatedStringHandler.AppendFormatted(perf.HasValue ? new int?(perf.GetValueOrDefault().OffsetKhz / 1000) : null);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bfF());
		defaultInterpolatedStringHandler.AppendFormatted(item26.Shipped);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CPj());
		defaultInterpolatedStringHandler.AppendFormatted(item26.Finished);
		Chk(text6, (byte)num4 != 0, defaultInterpolatedStringHandler.ToStringAndClear());
		SimPort.Spec spec = RunCard with
		{
			RefuseLock = true
		};
		PowerCapPhase.Setup value2 = new PowerCapPhase.Setup(0, 300000, 200000, 1604.0, 1.005, 1400.0, 0, 300000, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		(TuneOutcome Out, TuneCtx Ctx, SimPort Sim) tuple6 = DriveRun(spec, RunSetup(temp: true, value2), mut);
		item37 = tuple6.Out;
		item36 = tuple6.Ctx;
		text13 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CpC();
		uv = item36.Uv;
		if (uv.HasValue)
		{
			TuneEngine.UvOutcome valueOrDefault3 = uv.GetValueOrDefault();
			if (valueOrDefault3.NoLockPath && valueOrDefault3.ShippedKhz == 210000 && item36.PowerCap.HasValue && !item36.MaxCool.HasValue && item37.Finished)
			{
				num6 = ((item37.Shipped.Khz == 210000) ? 1 : 0);
				goto IL_0de6;
			}
		}
		num6 = 0;
		goto IL_0de6;
		IL_168c:
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(38, 6);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CPu());
		TuneCtx item43;
		ClockScanPhase.Outcome? scan = item43.Scan;
		defaultInterpolatedStringHandler.AppendFormatted(scan.HasValue ? new int?(scan.GetValueOrDefault().FailedKhz / 1000) : null);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CPV());
		perf = item43.Perf;
		defaultInterpolatedStringHandler.AppendFormatted(perf.HasValue ? new int?(perf.GetValueOrDefault().OffsetKhz / 1000) : null);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bwq());
		defaultInterpolatedStringHandler.AppendFormatted(item43.Uv?.Accepted);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
		uv = item43.Uv;
		defaultInterpolatedStringHandler.AppendFormatted(uv.HasValue ? new int?(uv.GetValueOrDefault().ShippedKhz / 1000) : null);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CPv());
		TuneOutcome item44;
		defaultInterpolatedStringHandler.AppendFormatted(At(item44, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CPo()));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CPW());
		defaultInterpolatedStringHandler.AppendFormatted(At(item44, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CPN()));
		string text16;
		int num7;
		Chk(text16, (byte)num7 != 0, defaultInterpolatedStringHandler.ToStringAndClear());
		(TuneOutcome Out, TuneCtx Ctx, SimPort Sim) tuple7 = DriveRun(RunCard, RunSetup(temp: false), mut);
		TuneOutcome item45 = tuple7.Out;
		TuneCtx item46 = tuple7.Ctx;
		string text17 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CPw();
		int num8;
		if (!item46.Uv.HasValue && !item46.MaxCool.HasValue)
		{
			run = item46.Run;
			if (run.HasValue && run.GetValueOrDefault().UvSkip == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CPX())
			{
				perf = item46.Perf;
				if (perf.HasValue && perf.GetValueOrDefault().OffsetKhz == 210000 && item45.Finished && item45.Shipped.Khz == 0)
				{
					num8 = (item45.Note.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CPx(), StringComparison.Ordinal) ? 1 : 0);
					goto IL_1b64;
				}
			}
		}
		num8 = 0;
		goto IL_1b64;
		IL_190f:
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(20, 4);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CPs());
		defaultInterpolatedStringHandler.AppendFormatted(item23.MaxCool?.Accepted);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
		defaultInterpolatedStringHandler.AppendFormatted(item23.MaxCool?.Why);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DU());
		MaxCoolPhase.Outcome? maxCool = item23.MaxCool;
		defaultInterpolatedStringHandler.AppendFormatted(maxCool.HasValue ? new int?(maxCool.GetValueOrDefault().OffsetKhz / 1000) : null);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CPT());
		defaultInterpolatedStringHandler.AppendFormatted(item23.MaxCool?.LockMhz);
		string text18;
		int num9;
		Chk(text18, (byte)num9 != 0, defaultInterpolatedStringHandler.ToStringAndClear());
		(TuneOutcome Out, TuneCtx Ctx, SimPort Sim) tuple8 = DriveRun(DeepCard, RunSetup(), mut);
		item44 = tuple8.Out;
		item43 = tuple8.Ctx;
		text16 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CPt();
		scan = item43.Scan;
		if (scan.HasValue && scan.GetValueOrDefault().FailedKhz == 0)
		{
			perf = item43.Perf;
			if (perf.HasValue)
			{
				PerfGatePhase.Outcome valueOrDefault4 = perf.GetValueOrDefault();
				if (valueOrDefault4.OffsetKhz > 0)
				{
					uv = item43.Uv;
					if (uv.HasValue)
					{
						TuneEngine.UvOutcome valueOrDefault5 = uv.GetValueOrDefault();
						if (valueOrDefault5.Accepted && valueOrDefault5.ShippedKhz > valueOrDefault4.OffsetKhz && At(item44, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CPU()) < At(item44, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CPo()) && At(item44, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CPo()) < At(item44, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CPN()) && item44.Finished)
						{
							num7 = ((item44.Shipped.Khz == valueOrDefault5.ShippedKhz) ? 1 : 0);
							goto IL_168c;
						}
					}
				}
			}
		}
		num7 = 0;
		goto IL_168c;
		IL_1ead:
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(12, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CPQ());
		defaultInterpolatedStringHandler.AppendFormatted(item23.Run);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CPq());
		defaultInterpolatedStringHandler.AppendFormatted(item23.Uv?.LockMhz);
		Chk(text4, (byte)num2 != 0, defaultInterpolatedStringHandler.ToStringAndClear());
		string text19 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CPR();
		perf = item23.Perf;
		int num10;
		if (perf.HasValue && perf.GetValueOrDefault().OffsetKhz == 210000)
		{
			uv = item23.Uv;
			if (uv.HasValue)
			{
				TuneEngine.UvOutcome valueOrDefault6 = uv.GetValueOrDefault();
				if (valueOrDefault6.Accepted && valueOrDefault6.ShippedKhz >= 210000 && o.Finished)
				{
					num10 = ((o.Shipped.Khz == valueOrDefault6.ShippedKhz) ? 1 : 0);
					goto IL_1d00;
				}
			}
		}
		num10 = 0;
		goto IL_1d00;
		IL_1d00:
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(29, 5);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CPr());
		perf = item23.Perf;
		defaultInterpolatedStringHandler.AppendFormatted(perf.HasValue ? new int?(perf.GetValueOrDefault().OffsetKhz / 1000) : null);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bwq());
		defaultInterpolatedStringHandler.AppendFormatted(item23.Uv?.Accepted);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
		uv = item23.Uv;
		defaultInterpolatedStringHandler.AppendFormatted(uv.HasValue ? new int?(uv.GetValueOrDefault().ShippedKhz / 1000) : null);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bfF());
		defaultInterpolatedStringHandler.AppendFormatted(o.Shipped);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CPj());
		defaultInterpolatedStringHandler.AppendFormatted(o.Finished);
		Chk(text19, (byte)num10 != 0, defaultInterpolatedStringHandler.ToStringAndClear());
		text18 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CPS();
		maxCool = item23.MaxCool;
		if (maxCool.HasValue)
		{
			MaxCoolPhase.Outcome valueOrDefault7 = maxCool.GetValueOrDefault();
			if (valueOrDefault7.Accepted && valueOrDefault7.OffsetKhz == item23.Uv.Value.ShippedKhz)
			{
				num9 = ((valueOrDefault7.LockMhz == MaxCoolPhase.LockFor(1950, EngineTuning.Builtin.MaxCool)) ? 1 : 0);
				goto IL_190f;
			}
		}
		num9 = 0;
		goto IL_190f;
		IL_1b64:
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(24, 4);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.asz());
		defaultInterpolatedStringHandler.AppendFormatted((!item46.Uv.HasValue) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ke() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZU());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CPY());
		defaultInterpolatedStringHandler.AppendFormatted(item46.Run?.UvSkip);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bfF());
		defaultInterpolatedStringHandler.AppendFormatted(item45.Shipped);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bff());
		defaultInterpolatedStringHandler.AppendFormatted(item45.Note);
		Chk(text17, (byte)num8 != 0, defaultInterpolatedStringHandler.ToStringAndClear());
		(TuneOutcome Out, TuneCtx Ctx, SimPort Sim) tuple9 = DriveRun(RunCard with
		{
			StuckClockMhz = 600
		}, RunSetup(), mut);
		TuneOutcome item47 = tuple9.Out;
		TuneCtx item48 = tuple9.Ctx;
		string text20 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CPy();
		run = item48.Run;
		int num11;
		if (run.HasValue)
		{
			NvRun.Outcome valueOrDefault8 = run.GetValueOrDefault();
			if (valueOrDefault8.ClockStuck && valueOrDefault8.LockMhz == 0 && valueOrDefault8.UvSkip == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CPZ() && !item48.Uv.HasValue)
			{
				perf = item48.Perf;
				if (perf.HasValue && perf.GetValueOrDefault().OffsetKhz == 210000)
				{
					num11 = (item47.Finished ? 1 : 0);
					goto IL_14e1;
				}
			}
		}
		num11 = 0;
		goto IL_14e1;
		IL_14e1:
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(18, 3);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CPQ());
		defaultInterpolatedStringHandler.AppendFormatted(item48.Run);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bwq());
		defaultInterpolatedStringHandler.AppendFormatted((!item48.Uv.HasValue) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ke() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZU());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CPj());
		defaultInterpolatedStringHandler.AppendFormatted(item47.Finished);
		Chk(text20, (byte)num11 != 0, defaultInterpolatedStringHandler.ToStringAndClear());
		(TuneOutcome Out, TuneCtx Ctx, SimPort Sim) tuple10 = DriveRun(RunCard with
		{
			DieFromStockBench = 5
		}, RunSetup(), mut);
		item25 = tuple10.Out;
		item24 = tuple10.Ctx;
		text5 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CPz();
		run = item24.Run;
		if (run.HasValue)
		{
			NvRun.Outcome valueOrDefault9 = run.GetValueOrDefault();
			if (!valueOrDefault9.Hot.HasValue && valueOrDefault9.LockMhz == 0 && valueOrDefault9.UvSkip == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CpA() && !item24.Uv.HasValue)
			{
				perf = item24.Perf;
				if (perf.HasValue && perf.GetValueOrDefault().OffsetKhz == 210000 && item25.Finished && item25.Reason == AbortReason.None)
				{
					num3 = ((item25.Trace.Count((string t) => t.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CPM(), StringComparison.Ordinal)) == 2) ? 1 : 0);
					goto IL_0298;
				}
			}
		}
		num3 = 0;
		goto IL_0298;
		void Chk(string text2, bool item22, string d)
		{
			r.Add((_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CYJ() + text2, item22, d));
		}
	}

	private static List<(string Check, bool Ok, string Detail)> AssertEffects(TuneEngine.Mutation mut)
	{
		List<(string, bool, string)> r = new List<(string, bool, string)>();
		RecordingEffects recordingEffects = new RecordingEffects();
		TuneCtx ctx = new TuneCtx();
		TuneOutcome tuneOutcome = TunePump.Drive(ctx, NvRun.Run(ctx, RunSetup(), mut), new LiveCardSink(new SimPort(RunCard), writesToRealSettings: true, recordingEffects));
		int num = recordingEffects.Events.IndexOf(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bKL());
		int num2 = recordingEffects.Events.LastIndexOf(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bKL());
		int num3 = recordingEffects.Events.IndexOf(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cpm());
		int num4 = recordingEffects.Events.FindIndex((string e) => e.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fbo(), StringComparison.Ordinal));
		string text5 = string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET(), recordingEffects.Events.Where((string e) => e == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bKL() || e.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.esD(), StringComparison.Ordinal) || e.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fbh(), StringComparison.Ordinal)));
		string text6 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CpN();
		bool item2 = recordingEffects.Floors.Count == 2 && recordingEffects.Floors[0].Runs == 2 && num >= 0 && num < num3 && num3 < num2 && num2 < num4 && tuneOutcome.Finished;
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(8, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cpn());
		defaultInterpolatedStringHandler.AppendFormatted(recordingEffects.Floors.Count);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
		defaultInterpolatedStringHandler.AppendFormatted(text5);
		Chk(text6, item2, defaultInterpolatedStringHandler.ToStringAndClear());
		Chk(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CpO(), num3 >= 0 && num4 > num3 && recordingEffects.Events[num4].EndsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cpo(), StringComparison.Ordinal), text5);
		Chk(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CpP(), recordingEffects.Events.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cpp()) && recordingEffects.Events.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CpQ()) && recordingEffects.Events.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cpq()), text5);
		RecordingEffects recordingEffects2 = new RecordingEffects();
		TuneCtx ctx2 = new TuneCtx();
		TunePump.Drive(ctx2, NvRun.Run(ctx2, RunSetup(), mut), new LiveCardSink(new SimPort(RunCard), writesToRealSettings: false, recordingEffects2));
		string text7 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CpR();
		bool item3 = recordingEffects2.Floors.Count == 0 && recordingEffects2.Events.Any((string e) => e.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.esD(), StringComparison.Ordinal));
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(14, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cpn());
		defaultInterpolatedStringHandler.AppendFormatted(recordingEffects2.Floors.Count);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CoW());
		defaultInterpolatedStringHandler.AppendFormatted(recordingEffects2.Events.Count((string e) => e.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.esD(), StringComparison.Ordinal)));
		Chk(text7, item3, defaultInterpolatedStringHandler.ToStringAndClear());
		string text8 = Path.Combine(Path.GetTempPath(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CpH());
		Directory.CreateDirectory(text8);
		string path = Path.Combine(text8, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cpr());
		if (File.Exists(path))
		{
			File.Delete(path);
		}
		using (RunJournal journal = RunJournal.OpenAtPath(path))
		{
			TuneCtx ctx3 = new TuneCtx();
			TunePump.Drive(ctx3, NvRun.Run(ctx3, RunSetup(), mut), new LiveCardSink(new JournallingPort(new SimPort(RunCard), journal)));
		}
		string text9 = File.ReadAllText(path);
		string text10 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CpS();
		bool item4 = text9.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cps(), StringComparison.Ordinal) && text9.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CpT(), StringComparison.Ordinal) && text9.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cpt(), StringComparison.Ordinal) && !text9.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CpU(), StringComparison.Ordinal);
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(23, 4);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cpu());
		defaultInterpolatedStringHandler.AppendFormatted(text9.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cps(), StringComparison.Ordinal));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CpV());
		defaultInterpolatedStringHandler.AppendFormatted(text9.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CpT(), StringComparison.Ordinal));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cpv());
		defaultInterpolatedStringHandler.AppendFormatted(text9.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cpt(), StringComparison.Ordinal));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CpW());
		defaultInterpolatedStringHandler.AppendFormatted(text9.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CpU(), StringComparison.Ordinal));
		Chk(text10, item4, defaultInterpolatedStringHandler.ToStringAndClear());
		return r;
		void Chk(string text4, bool item, string d)
		{
			r.Add((_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CYj() + text4, item, d));
		}
	}

	private static List<(string Check, bool Ok, string Detail)> AssertResult(TuneEngine.Mutation mut)
	{
		List<(string, bool, string)> r = new List<(string, bool, string)>();
		TuneCtx item7 = DriveRun(RunCard, RunSetup(), mut).Ctx;
		ResultAssembler.Assembled assembled = ResultAssembler.Assemble(item7, In, mut);
		TuneResult result = assembled.Result;
		PerfGatePhase.Outcome value = item7.Perf.Value;
		TuneEngine.UvOutcome value2 = item7.Uv.Value;
		MaxCoolPhase.Outcome value3 = item7.MaxCool.Value;
		BenchObserved last = item7.Run.Value.Hot.Value.Last;
		string text2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CpX();
		bool item8 = result.OffsetKhz.GetValueOrDefault() == 210000 && result.TunedMpxs == value.TunedScore && result.PerfHotC == (value.Perf?.PeakHotC).GetValueOrDefault() && result.PerfPlPct == 0;
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(23, 3);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Coq());
		defaultInterpolatedStringHandler.AppendFormatted(result.OffsetKhz);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.asX());
		defaultInterpolatedStringHandler.AppendFormatted(result.TunedMpxs, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cpx());
		defaultInterpolatedStringHandler.AppendFormatted(result.PerfHotC);
		Chk(text2, item8, defaultInterpolatedStringHandler.ToStringAndClear());
		string text3 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CpY();
		bool item9 = result.EffOffsetKhz == value2.ShippedKhz && result.EffLockMhz.GetValueOrDefault() == 1950 && result.EffCapPcm == 0 && result.TempEffC == value2.Soak.Value.EdgeC && result.UvDeltaMv > 0 && result.CoolBlockedReason == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(34, 5);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cpy());
		defaultInterpolatedStringHandler.AppendFormatted(result.EffOffsetKhz);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CPT());
		defaultInterpolatedStringHandler.AppendFormatted(result.EffLockMhz);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bAI());
		defaultInterpolatedStringHandler.AppendFormatted(result.EffCapPcm);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CpZ());
		defaultInterpolatedStringHandler.AppendFormatted(result.UvDeltaMv);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cpz());
		defaultInterpolatedStringHandler.AppendFormatted(result.CoolBlockedReason);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ayj());
		Chk(text3, item9, defaultInterpolatedStringHandler.ToStringAndClear());
		string text4 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CQA();
		bool item10 = result.StockHotC == last.PeakHotC.GetValueOrDefault() && result.TempStockC == last.EdgeC && result.PowerStockW == last.Watt && result.BaselineMpxs == value.AbStockScore;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(30, 4);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BlG());
		defaultInterpolatedStringHandler.AppendFormatted(result.StockHotC);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CQa());
		defaultInterpolatedStringHandler.AppendFormatted(result.TempStockC);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bke());
		defaultInterpolatedStringHandler.AppendFormatted(result.BaselineMpxs, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CQB());
		defaultInterpolatedStringHandler.AppendFormatted(value.AbStockScore, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
		Chk(text4, item10, defaultInterpolatedStringHandler.ToStringAndClear());
		string text5 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CQb();
		TuneResult.MaxCool maxCooling = result.MaxCooling;
		int num;
		if ((object)maxCooling != null && maxCooling.LockMhz == value3.LockMhz && maxCooling.OffsetKhz == value3.OffsetKhz && maxCooling.HotC == value3.HotC.GetValueOrDefault())
		{
			TuneResult.LadderBase ladder = result.Ladder;
			if ((object)ladder != null && ladder.L3CoreKhz.GetValueOrDefault() == 210000 && ladder.L3UvOffKhz == result.EffOffsetKhz && ladder.L3McLockMhz == value3.LockMhz && result.CalibLevel == 3 && result.FanPinHeld.GetValueOrDefault())
			{
				num = (assembled.MaxCoolSaved ? 1 : 0);
				goto IL_0be7;
			}
		}
		num = 0;
		goto IL_0be7;
		IL_05fa:
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(24, 4);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CQI());
		TuneCtx item11;
		defaultInterpolatedStringHandler.AppendFormatted(item11.PowerCap?.Accepted);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
		defaultInterpolatedStringHandler.AppendFormatted(item11.PowerCap?.CapPcm);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CQi());
		TuneResult result2;
		defaultInterpolatedStringHandler.AppendFormatted(result2.EffCapPcm);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cpz());
		defaultInterpolatedStringHandler.AppendFormatted(result2.CoolBlockedReason);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ayj());
		string text6;
		int num2;
		Chk(text6, (byte)num2 != 0, defaultInterpolatedStringHandler.ToStringAndClear());
		ResultAssembler.Assembled assembled2 = ResultAssembler.Assemble(DriveRun(RunCard with
		{
			RefuseLock = true
		}, RunSetup(), mut).Ctx, In, mut);
		string text7 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CQJ();
		bool item12 = assembled2.Result.CoolBlockedReason == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CQj() && assembled2.Result.EffOffsetKhz == 0 && assembled2.Result.EffCapPcm == 0 && assembled2.Result.OffsetKhz.GetValueOrDefault() == 210000;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(18, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CQK());
		defaultInterpolatedStringHandler.AppendFormatted(assembled2.Result.CoolBlockedReason);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CQk());
		defaultInterpolatedStringHandler.AppendFormatted(assembled2.Result.EffOffsetKhz);
		Chk(text7, item12, defaultInterpolatedStringHandler.ToStringAndClear());
		return r;
		IL_0813:
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(22, 4);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CPr());
		TuneCtx item13;
		defaultInterpolatedStringHandler.AppendFormatted(item13.Perf?.OffsetKhz);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
		defaultInterpolatedStringHandler.AppendFormatted((!(item13.Perf?.Perf).HasValue) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CQe() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CdG());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cpx());
		TuneResult result3;
		defaultInterpolatedStringHandler.AppendFormatted(result3.PerfHotC);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CQf());
		defaultInterpolatedStringHandler.AppendFormatted(result3.PerfPowerW);
		string text8;
		int num3;
		Chk(text8, (byte)num3 != 0, defaultInterpolatedStringHandler.ToStringAndClear());
		string text9 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CQG();
		bool item14 = result3.EffOffsetKhz == 0 && result3.EffLockMhz == 0 && !result3.TempEffC.HasValue && !result3.PowerEffW.HasValue && result3.UvDeltaMv == 0 && (object)result3.MaxCooling == null && result3.UvCurveNv == item13.Uv.Value.CurveNv;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(25, 4);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cpy());
		defaultInterpolatedStringHandler.AppendFormatted(result3.EffOffsetKhz);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CQg());
		defaultInterpolatedStringHandler.AppendFormatted(result3.TempEffC);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CpZ());
		defaultInterpolatedStringHandler.AppendFormatted(result3.UvDeltaMv);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CQH());
		defaultInterpolatedStringHandler.AppendFormatted(((object)result3.MaxCooling == null) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ke() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZU());
		Chk(text9, item14, defaultInterpolatedStringHandler.ToStringAndClear());
		PowerCapPhase.Setup value4 = new PowerCapPhase.Setup(0, 300000, 200000, 0.0, 0.0, 0.0, 0, 300000, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		item11 = DriveRun(RunCard with
		{
			RefuseLock = true
		}, RunSetup(temp: true, value4), mut).Ctx;
		result2 = ResultAssembler.Assemble(item11, In, mut).Result;
		text6 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CQh();
		PowerCapPhase.Outcome? powerCap = item11.PowerCap;
		if (powerCap.HasValue)
		{
			PowerCapPhase.Outcome valueOrDefault = powerCap.GetValueOrDefault();
			if (valueOrDefault.Accepted && result2.EffCapPcm == valueOrDefault.CapPcm && result2.EffOffsetKhz.GetValueOrDefault() == 210000 && result2.EffLockMhz == 0 && result2.CoolBlockedReason == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX())
			{
				num2 = ((result2.TempEffC == valueOrDefault.Confirm.Value.EdgeC) ? 1 : 0);
				goto IL_05fa;
			}
		}
		num2 = 0;
		goto IL_05fa;
		IL_0be7:
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(20, 5);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CQC());
		defaultInterpolatedStringHandler.AppendFormatted(((object)result.MaxCooling == null) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ke() : result.MaxCooling.LockMhz.ToString());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CQc());
		defaultInterpolatedStringHandler.AppendFormatted(result.Ladder?.L3CoreKhz);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
		defaultInterpolatedStringHandler.AppendFormatted(result.Ladder?.L3UvOffKhz);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
		defaultInterpolatedStringHandler.AppendFormatted(result.Ladder?.L3McLockMhz);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BXA());
		defaultInterpolatedStringHandler.AppendFormatted(result.CalibLevel);
		Chk(text5, (byte)num != 0, defaultInterpolatedStringHandler.ToStringAndClear());
		TuneCtx item15 = DriveRun(RunCard with
		{
			WarmDropPct = 3.0
		}, RunSetup(), mut).Ctx;
		ResultAssembler.Assembled assembled3 = ResultAssembler.Assemble(item15, In, mut);
		double score = item15.Run.Value.Cold.Value.Score;
		double abStockScore = item15.Perf.Value.AbStockScore;
		string text10 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CQD();
		bool item16 = abStockScore > 0.0 && Math.Abs(abStockScore - score) > 1.0 && assembled3.Result.BaselineMpxs == abStockScore;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(17, 3);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CQd());
		defaultInterpolatedStringHandler.AppendFormatted(score, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CQB());
		defaultInterpolatedStringHandler.AppendFormatted(abStockScore, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CFj());
		defaultInterpolatedStringHandler.AppendFormatted(assembled3.Result.BaselineMpxs, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
		Chk(text10, item16, defaultInterpolatedStringHandler.ToStringAndClear());
		TuneCtx item17 = DriveRun(RunCard with
		{
			FlatFromKhz = 100
		}, RunSetup(), mut).Ctx;
		TuneResult result4 = ResultAssembler.Assemble(item17, In, mut).Result;
		string text11 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CQE();
		PerfGatePhase.Outcome? perf = item17.Perf;
		bool item18 = perf.HasValue && perf.GetValueOrDefault().OffsetKhz == 0 && result4.OffsetKhz == 0 && result4.PerfHotC == 0f && result4.PerfPowerW == 0f && result4.TunedMpxs == result4.BaselineMpxs;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(28, 5);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CPr());
		defaultInterpolatedStringHandler.AppendFormatted(item17.Perf?.OffsetKhz);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
		defaultInterpolatedStringHandler.AppendFormatted((!(item17.Perf?.Perf).HasValue) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CQe() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CdG());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cpx());
		defaultInterpolatedStringHandler.AppendFormatted(result4.PerfHotC);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.asX());
		defaultInterpolatedStringHandler.AppendFormatted(result4.TunedMpxs, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bke());
		defaultInterpolatedStringHandler.AppendFormatted(result4.BaselineMpxs, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
		Chk(text11, item18, defaultInterpolatedStringHandler.ToStringAndClear());
		item13 = DriveRun(RunCard with
		{
			SoakUnstableAtKhz = 1
		}, RunSetup(), mut).Ctx;
		result3 = ResultAssembler.Assemble(item13, In, mut).Result;
		text8 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CQF();
		perf = item13.Perf;
		if (perf.HasValue)
		{
			PerfGatePhase.Outcome valueOrDefault2 = perf.GetValueOrDefault();
			if (valueOrDefault2.OffsetKhz == 0 && !valueOrDefault2.Perf.HasValue && result3.OffsetKhz == 0 && result3.PerfHotC == 0f && result3.PerfPowerW == 0f)
			{
				num3 = ((result3.PerfFanPct == 0f) ? 1 : 0);
				goto IL_0813;
			}
		}
		num3 = 0;
		goto IL_0813;
		void Chk(string text, bool item6, string d)
		{
			r.Add((_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CYK() + text, item6, d));
		}
	}

	private static AmdCombinedPhase.Setup Comb(SimPort.Spec spec, int ceilingMhz = 450, double gain = 1.0, int anchor = 0, int fatal = 0, string golden = "", bool benchBase = false)
	{
		return new AmdCombinedPhase.Setup(spec.StockScore, ceilingMhz, 30, -60, 0, golden, 3, anchor, fatal, gain, benchBase);
	}

	private static (TuneOutcome Out, AmdCombinedPhase.Outcome? Got, SimPort Sim) DriveComb(SimPort.Spec spec, AmdCombinedPhase.Setup s, TuneEngine.Mutation mut = TuneEngine.Mutation.None)
	{
		SimPort simPort = new SimPort(spec);
		TuneCtx tuneCtx = new TuneCtx();
		return (Out: TunePump.Drive(tuneCtx, AmdCombinedPhase.Run(tuneCtx, s, mut), new LiveCardSink(simPort)), Got: tuneCtx.AmdCombined, Sim: simPort);
	}

	private static List<(string Check, bool Ok, string Detail)> AssertAmdComb(TuneEngine.Mutation mut)
	{
		List<(string, bool, string)> r = new List<(string, bool, string)>();
		SimPort.Spec spec = ScanCard with
		{
			FlatFromKhz = 150000
		};
		(TuneOutcome Out, AmdCombinedPhase.Outcome? Got, SimPort Sim) tuple = DriveComb(spec, Comb(spec, 450, 1.0, 0, 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()), mut);
		TuneOutcome item19 = tuple.Out;
		AmdCombinedPhase.Outcome? item20 = tuple.Got;
		int num = GpuTuneService.AmdCoreMarginMhz(150, 0, 3);
		string text2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CQL();
		int num2;
		if (item20.HasValue)
		{
			AmdCombinedPhase.Outcome valueOrDefault = item20.GetValueOrDefault();
			if (valueOrDefault.Why == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CQl() && valueOrDefault.BestMhz == 150 && valueOrDefault.RawBestMhz == 150 && valueOrDefault.StepsWalked == 7 && item20.Value.ShippedMhz == num && item20.Value.Best.HasValue)
			{
				num2 = ((item20.Value.Best.Value.Score == item20.Value.BestScore) ? 1 : 0);
				goto IL_0e77;
			}
		}
		num2 = 0;
		goto IL_0e77;
		IL_012d:
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(18, 3);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CPE());
		AmdCombinedPhase.Outcome? item21;
		defaultInterpolatedStringHandler.AppendFormatted(item21?.Why);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CoJ());
		defaultInterpolatedStringHandler.AppendFormatted(item21?.BestMhz);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CQp());
		TuneOutcome item22;
		defaultInterpolatedStringHandler.AppendFormatted(item22.Trace.Any((string t) => t.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fBt(), StringComparison.Ordinal)));
		string text3;
		int num3;
		Chk(text3, (byte)num3 != 0, defaultInterpolatedStringHandler.ToStringAndClear());
		SimPort.Spec spec2 = ScanCard with
		{
			DieOnBench = 4
		};
		(TuneOutcome Out, AmdCombinedPhase.Outcome? Got, SimPort Sim) tuple2 = DriveComb(spec2, Comb(spec2, 450, 1.0, 0, 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()), mut);
		TuneOutcome item23 = tuple2.Out;
		AmdCombinedPhase.Outcome? item24 = tuple2.Got;
		string text4 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CQQ();
		int num4;
		if (item24.HasValue)
		{
			AmdCombinedPhase.Outcome valueOrDefault2 = item24.GetValueOrDefault();
			if (valueOrDefault2.Why == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CEz() && valueOrDefault2.BestMhz == 90 && item23.Trace.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CQq()))
			{
				num4 = (item23.Trace.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CQP()) ? 1 : 0);
				goto IL_0d1d;
			}
		}
		num4 = 0;
		goto IL_0d1d;
		IL_02a6:
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(37, 4);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.COo());
		AmdCombinedPhase.Outcome? item25;
		defaultInterpolatedStringHandler.AppendFormatted(item25?.LastGoodMhz);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BJp());
		defaultInterpolatedStringHandler.AppendFormatted(item25?.GateWhy);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.en());
		defaultInterpolatedStringHandler.AppendFormatted(item25?.GateAttempts);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CQW());
		defaultInterpolatedStringHandler.AppendFormatted(item25?.Perf?.Samples);
		string text5;
		int num5;
		Chk(text5, (byte)num5 != 0, defaultInterpolatedStringHandler.ToStringAndClear());
		SimPort.Spec spec3 = spec with
		{
			SoakUnstableAtKhz = 120000
		};
		AmdCombinedPhase.Outcome? item26 = DriveComb(spec3, Comb(spec3, 450, 1.0, 0, 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()), mut).Got;
		string text6 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CQw();
		int num6;
		if (item26.HasValue)
		{
			AmdCombinedPhase.Outcome valueOrDefault3 = item26.GetValueOrDefault();
			if (valueOrDefault3.LastGoodMhz == 90 && valueOrDefault3.GateWhy == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CQX() && valueOrDefault3.GateAttempts == 2)
			{
				num6 = ((item26.Value.LastGoodMhz == GpuTuneService.AmdCoreMarginMhz(120, 0, 3)) ? 1 : 0);
				goto IL_10ec;
			}
		}
		num6 = 0;
		goto IL_10ec;
		IL_0478:
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(22, 3);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CQz());
		AmdCombinedPhase.Outcome? item27;
		defaultInterpolatedStringHandler.AppendFormatted(item27?.BaseFailed);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bke());
		defaultInterpolatedStringHandler.AppendFormatted(item27?.BaseScore);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BJp());
		defaultInterpolatedStringHandler.AppendFormatted(item27?.Why);
		string text7;
		int num7;
		Chk(text7, (byte)num7 != 0, defaultInterpolatedStringHandler.ToStringAndClear());
		return r;
		IL_0548:
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(23, 4);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CPE());
		AmdCombinedPhase.Outcome? item28;
		defaultInterpolatedStringHandler.AppendFormatted(item28?.Why);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CoJ());
		defaultInterpolatedStringHandler.AppendFormatted(item28?.BestMhz);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CQM());
		defaultInterpolatedStringHandler.AppendFormatted(item28?.RawBestMhz);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CQm());
		defaultInterpolatedStringHandler.AppendFormatted(item28?.StepsWalked);
		string text8;
		int num8;
		Chk(text8, (byte)num8 != 0, defaultInterpolatedStringHandler.ToStringAndClear());
		SimPort.Spec obj = ScanCard with
		{
			ArtifactAtKhz = 120000
		};
		string hash = new SimPort(obj).Bench(1, sampled: false).Hash;
		(TuneOutcome Out, AmdCombinedPhase.Outcome? Got, SimPort Sim) tuple3 = DriveComb(obj, Comb(obj, 450, 1.0, 0, 0, hash), mut);
		item22 = tuple3.Out;
		item21 = tuple3.Got;
		text3 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CQo();
		if (item21.HasValue)
		{
			AmdCombinedPhase.Outcome valueOrDefault4 = item21.GetValueOrDefault();
			if (valueOrDefault4.Why == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aES() && valueOrDefault4.BestMhz == 90)
			{
				num3 = (item22.Trace.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CQP()) ? 1 : 0);
				goto IL_012d;
			}
		}
		num3 = 0;
		goto IL_012d;
		IL_0703:
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(24, 3);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CQz());
		AmdCombinedPhase.Outcome? item29;
		defaultInterpolatedStringHandler.AppendFormatted(item29?.BaseFailed);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BJp());
		defaultInterpolatedStringHandler.AppendFormatted(item29?.Why);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CQm());
		defaultInterpolatedStringHandler.AppendFormatted(item29?.StepsWalked);
		string text9;
		int num9;
		Chk(text9, (byte)num9 != 0, defaultInterpolatedStringHandler.ToStringAndClear());
		item27 = DriveComb(spec, Comb(spec, 450, 1.0, 0, 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), benchBase: true), mut).Got;
		text7 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CqA();
		if (item27.HasValue)
		{
			AmdCombinedPhase.Outcome valueOrDefault5 = item27.GetValueOrDefault();
			if (!valueOrDefault5.BaseFailed && valueOrDefault5.Why == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CQl())
			{
				num7 = ((item27.Value.BaseScore == spec.StockScore) ? 1 : 0);
				goto IL_0478;
			}
		}
		num7 = 0;
		goto IL_0478;
		IL_0852:
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(22, 3);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.COv());
		AmdCombinedPhase.Outcome? item30;
		defaultInterpolatedStringHandler.AppendFormatted(item30?.BestMhz);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CQS());
		defaultInterpolatedStringHandler.AppendFormatted(item30?.AnchorCapped);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bfF());
		defaultInterpolatedStringHandler.AppendFormatted(item30?.ShippedMhz);
		string text10;
		int num10;
		Chk(text10, (byte)num10 != 0, defaultInterpolatedStringHandler.ToStringAndClear());
		AmdCombinedPhase.Outcome? item31 = DriveComb(spec, Comb(spec, 450, 1.0, 0, 240, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()), mut).Got;
		int num11 = BoundaryMemory.ClampCeiling(450000, 240000, 30000) / 1000;
		int num12 = GpuTuneService.AmdCoreMarginMhz(150, 240, 3);
		string text11 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CQs();
		int num13;
		if (item31.HasValue)
		{
			AmdCombinedPhase.Outcome valueOrDefault6 = item31.GetValueOrDefault();
			if (valueOrDefault6.CeilingMhz == num11 && valueOrDefault6.CeilingMhz < 240 && valueOrDefault6.ShippedMhz == num12)
			{
				num13 = ((valueOrDefault6.ShippedMhz < valueOrDefault6.BestMhz) ? 1 : 0);
				goto IL_09d7;
			}
		}
		num13 = 0;
		goto IL_09d7;
		IL_09d7:
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(43, 5);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CoM());
		defaultInterpolatedStringHandler.AppendFormatted(item31?.CeilingMhz);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CQT());
		defaultInterpolatedStringHandler.AppendFormatted(num11);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CQt());
		defaultInterpolatedStringHandler.AppendFormatted(item31?.BestMhz);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bfF());
		defaultInterpolatedStringHandler.AppendFormatted(item31?.ShippedMhz);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CQT());
		defaultInterpolatedStringHandler.AppendFormatted(num12);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
		Chk(text11, (byte)num13 != 0, defaultInterpolatedStringHandler.ToStringAndClear());
		AmdCombinedPhase.Outcome? item32 = DriveComb(spec, Comb(spec, 450, 1.0, 0, 120, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()), mut).Got;
		string text12 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CQU();
		bool item33 = item32.HasValue && item32.GetValueOrDefault().Why == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CQu() && item32.Value.CeilingMhz < 120 && item32.Value.BestMhz <= item32.Value.CeilingMhz;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(19, 3);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CPE());
		defaultInterpolatedStringHandler.AppendFormatted(item32?.Why);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CQV());
		defaultInterpolatedStringHandler.AppendFormatted(item32?.CeilingMhz);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CoJ());
		defaultInterpolatedStringHandler.AppendFormatted(item32?.BestMhz);
		Chk(text12, item33, defaultInterpolatedStringHandler.ToStringAndClear());
		(TuneOutcome Out, AmdCombinedPhase.Outcome? Got, SimPort Sim) tuple4 = DriveComb(spec, Comb(spec, 450, 1.0, 0, 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()), mut);
		TuneOutcome item34 = tuple4.Out;
		item25 = tuple4.Got;
		text5 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CQv();
		if (item25.HasValue)
		{
			AmdCombinedPhase.Outcome valueOrDefault7 = item25.GetValueOrDefault();
			if (valueOrDefault7.LastGoodMhz == 120 && valueOrDefault7.GateWhy == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bmr() && valueOrDefault7.GateAttempts == 1)
			{
				BenchObserved? perf = item25.Value.Perf;
				if (perf.HasValue && perf.GetValueOrDefault().Samples == 35)
				{
					num5 = (item34.Trace.Any((string t) => t.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CYn(), StringComparison.Ordinal) && t.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fbp(), StringComparison.Ordinal)) ? 1 : 0);
					goto IL_02a6;
				}
			}
		}
		num5 = 0;
		goto IL_02a6;
		IL_0d1d:
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(17, 3);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CPE());
		defaultInterpolatedStringHandler.AppendFormatted(item24?.Why);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CoJ());
		defaultInterpolatedStringHandler.AppendFormatted(item24?.BestMhz);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CQR());
		defaultInterpolatedStringHandler.AppendFormatted(item23.Trace.Any((string t) => t.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fBT(), StringComparison.Ordinal)));
		Chk(text4, (byte)num4 != 0, defaultInterpolatedStringHandler.ToStringAndClear());
		item30 = DriveComb(spec, Comb(spec, 450, 1.0, 90, 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()), mut).Got;
		text10 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CQr();
		if (item30.HasValue)
		{
			AmdCombinedPhase.Outcome valueOrDefault8 = item30.GetValueOrDefault();
			if (valueOrDefault8.BestMhz == 90 && valueOrDefault8.AnchorCapped && valueOrDefault8.RawBestMhz == 150)
			{
				num10 = ((item30.Value.ShippedMhz == GpuTuneService.AmdCoreMarginMhz(90, 0, 3)) ? 1 : 0);
				goto IL_0852;
			}
		}
		num10 = 0;
		goto IL_0852;
		IL_0e77:
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(42, 6);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CPE());
		defaultInterpolatedStringHandler.AppendFormatted(item20?.Why);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CoJ());
		defaultInterpolatedStringHandler.AppendFormatted(item20?.BestMhz);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CQM());
		defaultInterpolatedStringHandler.AppendFormatted(item20?.RawBestMhz);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CQm());
		defaultInterpolatedStringHandler.AppendFormatted(item20?.StepsWalked);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bfF());
		defaultInterpolatedStringHandler.AppendFormatted(item20?.ShippedMhz);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CQN());
		defaultInterpolatedStringHandler.AppendFormatted(num);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
		Chk(text2, (byte)num2 != 0, defaultInterpolatedStringHandler.ToStringAndClear());
		Chk(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CQn(), item19.Trace.Any((string t) => t.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CYN(), StringComparison.Ordinal) && t.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CWE(), StringComparison.Ordinal) && t.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fbP(), StringComparison.Ordinal)), string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qg(), item19.Trace.Where((string t) => t.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CYN(), StringComparison.Ordinal)).Take(2)));
		SimPort.Spec spec4 = ScanCard with
		{
			FlatFromKhz = 120000,
			ScoreJitterPct = 0.2
		};
		item28 = DriveComb(spec4, Comb(spec4, 450, 1.005, 0, 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()), mut).Got;
		text8 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CQO();
		if (item28.HasValue)
		{
			AmdCombinedPhase.Outcome valueOrDefault9 = item28.GetValueOrDefault();
			if (valueOrDefault9.Why == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CQl() && valueOrDefault9.BestMhz == 120)
			{
				num8 = ((valueOrDefault9.RawBestMhz == 150) ? 1 : 0);
				goto IL_0548;
			}
		}
		num8 = 0;
		goto IL_0548;
		IL_10ec:
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(24, 3);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.COo());
		defaultInterpolatedStringHandler.AppendFormatted(item26?.LastGoodMhz);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BJp());
		defaultInterpolatedStringHandler.AppendFormatted(item26?.GateWhy);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.en());
		defaultInterpolatedStringHandler.AppendFormatted(item26?.GateAttempts);
		Chk(text6, (byte)num6 != 0, defaultInterpolatedStringHandler.ToStringAndClear());
		SimPort.Spec spec5 = spec with
		{
			DieOnBench = 8
		};
		(TuneOutcome Out, AmdCombinedPhase.Outcome? Got, SimPort Sim) tuple5 = DriveComb(spec5, Comb(spec5, 450, 1.0, 0, 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()), mut);
		TuneOutcome item35 = tuple5.Out;
		AmdCombinedPhase.Outcome? item36 = tuple5.Got;
		int num14 = GpuTuneService.AmdCoreMarginMhz(120, 120, 3);
		string text13 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CQx();
		bool item37 = item36.HasValue && item36.GetValueOrDefault().GateWhy == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CQX() && item36.Value.LastGoodMhz == num14 && num14 < 90 && item35.Trace.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CQq());
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(31, 4);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.COo());
		defaultInterpolatedStringHandler.AppendFormatted(item36?.LastGoodMhz);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CQT());
		defaultInterpolatedStringHandler.AppendFormatted(num14);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CQY());
		defaultInterpolatedStringHandler.AppendFormatted(item36?.GateWhy);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CQR());
		defaultInterpolatedStringHandler.AppendFormatted(item35.Trace.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CQq()));
		Chk(text13, item37, defaultInterpolatedStringHandler.ToStringAndClear());
		item29 = DriveComb(ScanCard with
		{
			DieOnBench = 1
		}, Comb(ScanCard, 450, 1.0, 0, 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), benchBase: true), mut).Got;
		text9 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CQy();
		if (item29.HasValue)
		{
			AmdCombinedPhase.Outcome valueOrDefault10 = item29.GetValueOrDefault();
			if (valueOrDefault10.BaseFailed && valueOrDefault10.Why == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CQZ() && valueOrDefault10.StepsWalked == 0)
			{
				num9 = ((valueOrDefault10.BestMhz == 0) ? 1 : 0);
				goto IL_0703;
			}
		}
		num9 = 0;
		goto IL_0703;
		void Chk(string text, bool item18, string d)
		{
			r.Add((_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CYk() + text, item18, d));
		}
	}

	private static AmdMaxCoolPhase.Setup Mc(SimPort.Spec spec, double tempFloor = 1.0, bool gate = true, int driverFloor = -1000)
	{
		return new AmdMaxCoolPhase.Setup(1950f, driverFloor, -60, spec.StockScore, null, null, 200f, spec.EdgeBaseC, 2.0, tempFloor, 0, spec.StockMv, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), gate);
	}

	private static (TuneOutcome Out, AmdMaxCoolPhase.Outcome? Got) DriveMc(SimPort.Spec spec, AmdMaxCoolPhase.Setup s, TuneEngine.Mutation mut = TuneEngine.Mutation.None)
	{
		TuneCtx tuneCtx = new TuneCtx();
		return (Out: TunePump.Drive(tuneCtx, AmdMaxCoolPhase.Run(tuneCtx, s, mut), new LiveCardSink(new SimPort(spec))), Got: tuneCtx.AmdMaxCool);
	}

	private static List<(string Check, bool Ok, string Detail)> AssertAmdMaxCool(TuneEngine.Mutation mut)
	{
		List<(string, bool, string)> r = new List<(string, bool, string)>();
		int first = AmdMaxCoolPhase.FirstDelta(1950f, -1000);
		(TuneOutcome Out, AmdMaxCoolPhase.Outcome? Got) tuple = DriveMc(ScanCard, Mc(ScanCard), mut);
		TuneOutcome item18 = tuple.Out;
		AmdMaxCoolPhase.Outcome? item19 = tuple.Got;
		string text2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cqa();
		int num;
		if (item19.HasValue)
		{
			AmdMaxCoolPhase.Outcome valueOrDefault = item19.GetValueOrDefault();
			if (valueOrDefault.Accepted && !valueOrDefault.VoltageMediated && item19.Value.FmaxDeltaMhz == first)
			{
				BenchObserved? soak = item19.Value.Soak;
				if (soak.HasValue && soak.GetValueOrDefault().Samples == 35)
				{
					num = (item18.Trace.Any(delegate(string t)
					{
						if (t.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CYn(), StringComparison.Ordinal))
						{
							DefaultInterpolatedStringHandler defaultInterpolatedStringHandler3 = new DefaultInterpolatedStringHandler(28, 1);
							defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fCH());
							defaultInterpolatedStringHandler3.AppendFormatted(first);
							defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fCh());
							return t.Contains(defaultInterpolatedStringHandler3.ToStringAndClear(), StringComparison.Ordinal);
						}
						return false;
					}) ? 1 : 0);
					goto IL_02f0;
				}
			}
		}
		num = 0;
		goto IL_02f0;
		IL_0de4:
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(50, 5);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cqj());
		List<string> list;
		defaultInterpolatedStringHandler.AppendFormatted(string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qg(), list));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bAh());
		TuneOutcome item20;
		defaultInterpolatedStringHandler.AppendFormatted(item20.Trace.Any((string t) => t.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eSW(), StringComparison.Ordinal)));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CqB());
		AmdMaxCoolPhase.Outcome? item21;
		defaultInterpolatedStringHandler.AppendFormatted(item21?.Accepted);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CqK());
		defaultInterpolatedStringHandler.AppendFormatted(item21?.AtFactoryVolt);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BJp());
		defaultInterpolatedStringHandler.AppendFormatted(item21?.Why);
		string text3;
		int num2;
		Chk(text3, (byte)num2 != 0, defaultInterpolatedStringHandler.ToStringAndClear());
		(TuneOutcome Out, AmdMaxCoolPhase.Outcome? Got) tuple2 = DriveMc(ScanCard, Mc(ScanCard)with
		{
			DiedBefore = true,
			DiedUvMv = 0
		}, mut);
		TuneOutcome item22 = tuple2.Out;
		AmdMaxCoolPhase.Outcome? item23 = tuple2.Got;
		string text4 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cqk();
		int num3;
		if (!item22.Trace.Any((string t) => t.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CYN(), StringComparison.Ordinal) || t.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eSS(), StringComparison.Ordinal)) && item22.Trace.Any((string t) => t.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fbS(), StringComparison.Ordinal) && t.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fbs(), StringComparison.Ordinal)) && item23.HasValue)
		{
			AmdMaxCoolPhase.Outcome valueOrDefault2 = item23.GetValueOrDefault();
			if (!valueOrDefault2.Accepted && valueOrDefault2.Retired && !valueOrDefault2.Hung)
			{
				num3 = (item23.Value.Why.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CqL(), StringComparison.Ordinal) ? 1 : 0);
				goto IL_00f4;
			}
		}
		num3 = 0;
		goto IL_00f4;
		IL_02f0:
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(27, 4);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CqB());
		defaultInterpolatedStringHandler.AppendFormatted(item19?.Accepted);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cqb());
		defaultInterpolatedStringHandler.AppendFormatted(item19?.FmaxDeltaMhz);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cot());
		defaultInterpolatedStringHandler.AppendFormatted(item19?.Soak?.Samples);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BJp());
		defaultInterpolatedStringHandler.AppendFormatted(item19?.Why);
		Chk(text2, (byte)num != 0, defaultInterpolatedStringHandler.ToStringAndClear());
		(TuneOutcome Out, AmdMaxCoolPhase.Outcome? Got) tuple3 = DriveMc(ScanCard, Mc(ScanCard, 1.0, gate: true, -30), mut);
		TuneOutcome item24 = tuple3.Out;
		AmdMaxCoolPhase.Outcome? item25 = tuple3.Got;
		bool flag = item24.Trace.Any((string t) => t.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CYn(), StringComparison.Ordinal));
		string text5 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CqC();
		bool item26 = item25.HasValue && item25.GetValueOrDefault().Accepted && item25.Value.FmaxDeltaMhz == -30 && flag;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(28, 4);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CqB());
		defaultInterpolatedStringHandler.AppendFormatted(item25?.Accepted);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BJp());
		defaultInterpolatedStringHandler.AppendFormatted(item25?.Why);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cqb());
		defaultInterpolatedStringHandler.AppendFormatted(item25?.FmaxDeltaMhz);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cqc());
		defaultInterpolatedStringHandler.AppendFormatted(flag);
		Chk(text5, item26, defaultInterpolatedStringHandler.ToStringAndClear());
		SimPort.Spec spec = ScanCard with
		{
			NegDeltaScorePenalty = 0.055
		};
		AmdMaxCoolPhase.Outcome? item27 = DriveMc(spec, Mc(spec, 1.0, gate: true, -10), mut).Got;
		string text6 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CqD();
		bool item28 = item27.HasValue && !item27.GetValueOrDefault().Accepted && item27.Value.Why.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BlO(), StringComparison.Ordinal);
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(23, 4);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CqB());
		defaultInterpolatedStringHandler.AppendFormatted(item27?.Accepted);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BJp());
		defaultInterpolatedStringHandler.AppendFormatted(item27?.Why);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CPV());
		defaultInterpolatedStringHandler.AppendFormatted(item27?.PerfPct, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uo());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.asx());
		defaultInterpolatedStringHandler.AppendFormatted(item27?.PowerW);
		Chk(text6, item28, defaultInterpolatedStringHandler.ToStringAndClear());
		SimPort.Spec spec2 = ScanCard with
		{
			SoakPowerReboundW = 60f
		};
		AmdMaxCoolPhase.Outcome? item29 = DriveMc(spec2, Mc(spec2, 7.0), mut).Got;
		string text7 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cqd();
		bool item30 = item29.HasValue && !item29.GetValueOrDefault().Accepted && item29.Value.Why.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CqE(), StringComparison.Ordinal);
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(14, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CqB());
		defaultInterpolatedStringHandler.AppendFormatted(item29?.Accepted);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BJp());
		defaultInterpolatedStringHandler.AppendFormatted(item29?.Why);
		Chk(text7, item30, defaultInterpolatedStringHandler.ToStringAndClear());
		SimPort.Spec spec3 = ScanCard with
		{
			ClockFloorMhz = 1930f
		};
		AmdMaxCoolPhase.Outcome? item31 = DriveMc(spec3, Mc(spec3), mut).Got;
		string text8 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cqe();
		int num4;
		if (item31.HasValue)
		{
			AmdMaxCoolPhase.Outcome valueOrDefault3 = item31.GetValueOrDefault();
			if (valueOrDefault3.Accepted && valueOrDefault3.VoltageMediated)
			{
				num4 = (item31.Value.Why.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CqF(), StringComparison.Ordinal) ? 1 : 0);
				goto IL_0b77;
			}
		}
		num4 = 0;
		goto IL_0b77;
		IL_0899:
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(63, 5);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CqH());
		TuneOutcome item32;
		defaultInterpolatedStringHandler.AppendFormatted(item32.Trace.FirstOrDefault((string t) => t.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eSW(), StringComparison.Ordinal)) ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kw());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cqh());
		AmdMaxCoolPhase.Outcome? item33;
		defaultInterpolatedStringHandler.AppendFormatted(item33?.Accepted);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CqI());
		defaultInterpolatedStringHandler.AppendFormatted(item33?.Unstable);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.asa());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cqi());
		TuneOutcome item34;
		defaultInterpolatedStringHandler.AppendFormatted(item34.Trace.Any((string t) => t.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eSW(), StringComparison.Ordinal)));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cqh());
		AmdMaxCoolPhase.Outcome? item35;
		defaultInterpolatedStringHandler.AppendFormatted(item35?.Accepted);
		string text9;
		int num5;
		Chk(text9, (byte)num5 != 0, defaultInterpolatedStringHandler.ToStringAndClear());
		SimPort.Spec spec4;
		(TuneOutcome Out, AmdMaxCoolPhase.Outcome? Got) tuple4 = DriveMc(spec4, Mc(spec4)with
		{
			DiedBefore = true,
			DiedUvMv = -60
		}, mut);
		item20 = tuple4.Out;
		item21 = tuple4.Got;
		list = item20.Trace.Where((string t) => t.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CYN(), StringComparison.Ordinal) && t.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fbQ(), StringComparison.Ordinal)).ToList();
		text3 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CqJ();
		if (list.Count > 0 && list.All((string t) => t.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fbq(), StringComparison.Ordinal) || t.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fbR(), StringComparison.Ordinal)) && !item20.Trace.Any((string t) => t.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eSW(), StringComparison.Ordinal)) && item21.HasValue)
		{
			AmdMaxCoolPhase.Outcome valueOrDefault4 = item21.GetValueOrDefault();
			if (!valueOrDefault4.Unstable && !valueOrDefault4.Hung && !valueOrDefault4.Retired)
			{
				num2 = ((!item21.Value.Accepted || (item21.Value.AtFactoryVolt && item20.Trace.Any((string t) => t.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CYn(), StringComparison.Ordinal) && t.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fbr(), StringComparison.Ordinal)))) ? 1 : 0);
				goto IL_0de4;
			}
		}
		num2 = 0;
		goto IL_0de4;
		IL_0b77:
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(30, 4);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CqB());
		defaultInterpolatedStringHandler.AppendFormatted(item31?.Accepted);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cqf());
		defaultInterpolatedStringHandler.AppendFormatted(item31?.VoltageMediated);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BJp());
		defaultInterpolatedStringHandler.AppendFormatted(item31?.Why);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cqb());
		defaultInterpolatedStringHandler.AppendFormatted(item31?.FmaxDeltaMhz);
		Chk(text8, (byte)num4 != 0, defaultInterpolatedStringHandler.ToStringAndClear());
		spec4 = ScanCard with
		{
			HangCappedAtUvMv = -60
		};
		int value = AmdMaxCoolPhase.FirstDelta(1950f, -1000);
		(TuneOutcome Out, AmdMaxCoolPhase.Outcome? Got) tuple5 = DriveMc(spec4, Mc(spec4), mut);
		item32 = tuple5.Out;
		item33 = tuple5.Got;
		(TuneOutcome Out, AmdMaxCoolPhase.Outcome? Got) tuple6 = DriveMc(ScanCard, Mc(ScanCard), mut);
		item34 = tuple6.Out;
		item35 = tuple6.Got;
		text9 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CqG();
		IReadOnlyList<string> trace = item32.Trace;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(28, 1);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cqg());
		defaultInterpolatedStringHandler.AppendFormatted(value, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BSI());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CfO());
		if (trace.Contains(defaultInterpolatedStringHandler.ToStringAndClear()) && item33.HasValue)
		{
			AmdMaxCoolPhase.Outcome valueOrDefault5 = item33.GetValueOrDefault();
			if (!valueOrDefault5.Accepted && valueOrDefault5.Unstable && valueOrDefault5.Hung && !valueOrDefault5.Retired && !item34.Trace.Any((string t) => t.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eSW(), StringComparison.Ordinal)))
			{
				num5 = ((item35?.Accepted ?? false) ? 1 : 0);
				goto IL_0899;
			}
		}
		num5 = 0;
		goto IL_0899;
		IL_00f4:
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(21, 3);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cql());
		defaultInterpolatedStringHandler.AppendFormatted(string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qg(), item22.Trace));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cqh());
		defaultInterpolatedStringHandler.AppendFormatted(item23?.Accepted);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BJp());
		defaultInterpolatedStringHandler.AppendFormatted(item23?.Why);
		Chk(text4, (byte)num3 != 0, defaultInterpolatedStringHandler.ToStringAndClear());
		(int, bool, int, int?)[] array = new(int, bool, int, int?)[6]
		{
			(-60, false, 0, -60),
			(-60, true, -60, 0),
			(-60, true, -90, 0),
			(-45, true, -60, 0),
			(-60, true, 0, null),
			(0, true, -30, 0)
		};
		List<string> list2 = array.Where(((int Cap, bool Died, int DiedUv, int? Want) x) => AmdMaxCoolPhase.UvAfterDeath(x.Cap, x.Died, x.DiedUv) != x.Want).Select(delegate((int Cap, bool Died, int DiedUv, int? Want) x)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(11, 5);
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aeo());
			defaultInterpolatedStringHandler2.AppendFormatted(x.Cap);
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG());
			defaultInterpolatedStringHandler2.AppendFormatted(x.Died);
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG());
			defaultInterpolatedStringHandler2.AppendFormatted(x.DiedUv);
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fbT());
			defaultInterpolatedStringHandler2.AppendFormatted(AmdMaxCoolPhase.UvAfterDeath(x.Cap, x.Died, x.DiedUv)?.ToString() ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fbt());
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BAb());
			defaultInterpolatedStringHandler2.AppendFormatted(x.Want?.ToString() ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fbt());
			return defaultInterpolatedStringHandler2.ToStringAndClear();
		}).ToList();
		string text10 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CqM();
		bool item36 = list2.Count == 0;
		string item37;
		if (list2.Count != 0)
		{
			item37 = string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET(), list2);
		}
		else
		{
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(5, 1);
			defaultInterpolatedStringHandler.AppendFormatted(array.Length);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cqm());
			item37 = defaultInterpolatedStringHandler.ToStringAndClear();
		}
		Chk(text10, item36, item37);
		return r;
		void Chk(string text, bool item16, string item17)
		{
			r.Add((_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CYL() + text, item16, item17));
		}
	}

	private static AmdClockCoolPhase.Setup Cc(SimPort.Spec spec, double tempFloor = 1.0, bool gate = true, int driverFloor = -1000, float? stockHotC = null)
	{
		return new AmdClockCoolPhase.Setup(1950f, driverFloor, spec.StockScore, 200f, spec.EdgeBaseC, new SimPort(spec).Bench(1, sampled: false).Mv, stockHotC, 2.0, tempFloor, 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), gate);
	}

	private static (TuneOutcome Out, AmdClockCoolPhase.Outcome? Got) DriveCc(SimPort.Spec spec, AmdClockCoolPhase.Setup s, TuneEngine.Mutation mut = TuneEngine.Mutation.None)
	{
		TuneCtx tuneCtx = new TuneCtx();
		return (Out: TunePump.Drive(tuneCtx, AmdClockCoolPhase.Run(tuneCtx, s, mut), new LiveCardSink(new SimPort(spec))), Got: tuneCtx.AmdClockCool);
	}

	private static AmdPowerCoolPhase.Setup Pc(SimPort.Spec spec, int floorPct = -30, bool gate = true, float? stockHotC = null)
	{
		return new AmdPowerCoolPhase.Setup(floorPct, spec.StockScore, 300f, spec.EdgeBaseC, stockHotC, new SimPort(spec).Bench(1, sampled: false).Mv, 2.0, 1.0, 20, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), gate);
	}

	private static (TuneOutcome Out, AmdPowerCoolPhase.Outcome? Got) DrivePc(SimPort.Spec spec, AmdPowerCoolPhase.Setup s, TuneEngine.Mutation mut = TuneEngine.Mutation.None)
	{
		TuneCtx tuneCtx = new TuneCtx();
		return (Out: TunePump.Drive(tuneCtx, AmdPowerCoolPhase.Run(tuneCtx, s, mut), new LiveCardSink(new SimPort(spec))), Got: tuneCtx.AmdPowerCool);
	}

	private static AmdPairedPhase.Setup Pp(SimPort.Spec spec, bool gate = true, int uvFloor = -100, int driverFloor = -500, int powerFloor = -30)
	{
		return new AmdPairedPhase.Setup(1950f, driverFloor, powerFloor, spec.StockScore, 200f, spec.EdgeBaseC, null, new SimPort(spec).Bench(1, sampled: false).Mv, uvFloor, 2.0, 1.0, 20, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), gate);
	}

	private static (TuneOutcome Out, AmdPairedPhase.Outcome? Got) DrivePp(SimPort.Spec spec, AmdPairedPhase.Setup s, TuneEngine.Mutation mut = TuneEngine.Mutation.None)
	{
		TuneCtx tuneCtx = new TuneCtx();
		return (Out: TunePump.Drive(tuneCtx, AmdPairedPhase.Run(tuneCtx, s, mut), new LiveCardSink(new SimPort(spec))), Got: tuneCtx.AmdPaired);
	}

	private static List<(string Check, bool Ok, string Detail)> AssertAmdPaired(TuneEngine.Mutation mut)
	{
		List<(string, bool, string)> r = new List<(string, bool, string)>();
		Chk(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CqN(), AmdPairedPhase.PinHeld(2776f, 2777f) && AmdPairedPhase.PinHeld(2425f, 2777f) && !AmdPairedPhase.PinHeld(2937f, 2777f) && !AmdPairedPhase.PinHeld(null, 2777f), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cqn());
		Chk(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CqO(), AmdPairedPhase.PowerPinHeld(297f, 329f, -10) && AmdPairedPhase.PowerPinHeld(296f, 329f, -10) && !AmdPairedPhase.PowerPinHeld(329f, 329f, -10) && !AmdPairedPhase.PowerPinHeld(305f, 329f, -10) && !AmdPairedPhase.PowerPinHeld(null, 329f, -10) && !AmdPairedPhase.PowerPinHeld(297f, null, -10) && !AmdPairedPhase.PowerPinHeld(297f, 329f, 0), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cqo());
		Chk(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CqP(), !AmdPairedPhase.StillMoving(770f, 770f, 1.0) && !AmdPairedPhase.StillMoving(770f, 769f, 1.0) && AmdPairedPhase.StillMoving(866f, 840f, 1.0) && AmdPairedPhase.StillMoving(null, 866f, 1.0), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cqp());
		var (tuneOutcome, outcome) = DrivePp(Rdna4, Pp(Rdna4), mut);
		int num;
		if (outcome.HasValue)
		{
			AmdPairedPhase.Outcome valueOrDefault = outcome.GetValueOrDefault();
			if (valueOrDefault.Accepted)
			{
				num = ((valueOrDefault.PinKind == AmdPairedPhase.Pin.Fmax) ? 1 : 0);
				goto IL_0fa5;
			}
		}
		num = 0;
		goto IL_0fa5;
		IL_025e:
		int num2;
		bool flag = (byte)num2 != 0;
		string text2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CqQ();
		bool flag2;
		bool item19 = flag2 && flag && outcome.Value.UvMv < 0;
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(27, 6);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BkE());
		defaultInterpolatedStringHandler.AppendFormatted(outcome?.PinKind);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bwq());
		defaultInterpolatedStringHandler.AppendFormatted(outcome?.UvMv);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cqq());
		defaultInterpolatedStringHandler.AppendFormatted(outcome?.Mv, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.asx());
		defaultInterpolatedStringHandler.AppendFormatted(outcome?.PowerW, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CqR());
		defaultInterpolatedStringHandler.AppendFormatted(outcome?.Mhz, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BJp());
		defaultInterpolatedStringHandler.AppendFormatted(outcome?.Why);
		Chk(text2, item19, defaultInterpolatedStringHandler.ToStringAndClear());
		string text3 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cqr();
		int num3;
		if (outcome.HasValue && outcome.GetValueOrDefault().Why == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BkU())
		{
			BenchObserved? soak = outcome.Value.Soak;
			if (soak.HasValue && soak.GetValueOrDefault().Samples == 35)
			{
				num3 = (tuneOutcome.Trace.Any((string t) => t.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CYn(), StringComparison.Ordinal) && t.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fbU(), StringComparison.Ordinal)) ? 1 : 0);
				goto IL_1247;
			}
		}
		num3 = 0;
		goto IL_1247;
		IL_049b:
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(100, 11);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CqT());
		TuneOutcome item20;
		defaultInterpolatedStringHandler.AppendFormatted(item20.Trace.FirstOrDefault((string t) => t.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eSW(), StringComparison.Ordinal)) ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kw());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cqt());
		AmdPairedPhase.Outcome? item21;
		defaultInterpolatedStringHandler.AppendFormatted(item21?.PinKind);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bwq());
		defaultInterpolatedStringHandler.AppendFormatted(item21?.UvMv);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CqU());
		defaultInterpolatedStringHandler.AppendFormatted(item21?.Why);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.asa());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cqu());
		TuneOutcome item22;
		defaultInterpolatedStringHandler.AppendFormatted(item22.Trace.Any((string t) => t.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eSW(), StringComparison.Ordinal)));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bwq());
		AmdPairedPhase.Outcome? item23;
		defaultInterpolatedStringHandler.AppendFormatted(item23?.UvMv);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CqU());
		defaultInterpolatedStringHandler.AppendFormatted(item23?.Why);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.asa());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CqV());
		TuneOutcome item24;
		defaultInterpolatedStringHandler.AppendFormatted(item24.Trace.Any((string t) => t.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eSW(), StringComparison.Ordinal)));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bwq());
		AmdPairedPhase.Outcome? item25;
		defaultInterpolatedStringHandler.AppendFormatted(item25?.UvMv);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BMo());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cqv());
		TuneOutcome item26;
		defaultInterpolatedStringHandler.AppendFormatted(item26.Trace.Any((string t) => t.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eSW(), StringComparison.Ordinal)));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bwq());
		AmdPairedPhase.Outcome? item27;
		defaultInterpolatedStringHandler.AppendFormatted(item27?.UvMv);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.adz());
		string text4;
		int num4;
		Chk(text4, (byte)num4 != 0, defaultInterpolatedStringHandler.ToStringAndClear());
		AmdPairedPhase.Outcome? item28 = DrivePp(Rdna4NoFmaxReach, Pp(Rdna4NoFmaxReach), mut).Got;
		string text5 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CqW();
		int num5;
		if (item28.HasValue)
		{
			AmdPairedPhase.Outcome valueOrDefault2 = item28.GetValueOrDefault();
			if (valueOrDefault2.Accepted && valueOrDefault2.PinKind == AmdPairedPhase.Pin.Power)
			{
				num5 = ((item28.Value.PinPowerPct < 0) ? 1 : 0);
				goto IL_0e89;
			}
		}
		num5 = 0;
		goto IL_0e89;
		IL_07f0:
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(19, 3);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BkE());
		AmdPairedPhase.Outcome? item29;
		defaultInterpolatedStringHandler.AppendFormatted(item29?.PinKind);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cqh());
		defaultInterpolatedStringHandler.AppendFormatted(item29?.Accepted);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BJp());
		defaultInterpolatedStringHandler.AppendFormatted(item29?.Why);
		string text6;
		int num6;
		Chk(text6, (byte)num6 != 0, defaultInterpolatedStringHandler.ToStringAndClear());
		SimPort.Spec spec = Rdna4NoFmaxReach with
		{
			PowerCutPerfSlope = 1.5
		};
		AmdPairedPhase.Outcome? item30 = DrivePp(spec, Pp(spec), mut).Got;
		string text7 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CRB();
		int num7;
		if (item30.HasValue)
		{
			AmdPairedPhase.Outcome valueOrDefault3 = item30.GetValueOrDefault();
			if (!valueOrDefault3.Accepted && valueOrDefault3.PinKind == AmdPairedPhase.Pin.Power)
			{
				num7 = (item30.Value.Why.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CRb(), StringComparison.Ordinal) ? 1 : 0);
				goto IL_093e;
			}
		}
		num7 = 0;
		goto IL_093e;
		IL_093e:
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(19, 3);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BkE());
		defaultInterpolatedStringHandler.AppendFormatted(item30?.PinKind);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cqh());
		defaultInterpolatedStringHandler.AppendFormatted(item30?.Accepted);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BJp());
		defaultInterpolatedStringHandler.AppendFormatted(item30?.Why);
		Chk(text7, (byte)num7 != 0, defaultInterpolatedStringHandler.ToStringAndClear());
		SimPort.Spec spec2 = Rdna4NoFmaxReach with
		{
			SoakPowerCreepW = 30
		};
		AmdPairedPhase.Outcome? item31 = DrivePp(spec2, Pp(spec2), mut).Got;
		string text8 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CRC();
		int num8;
		if (item31.HasValue)
		{
			AmdPairedPhase.Outcome valueOrDefault4 = item31.GetValueOrDefault();
			if (!valueOrDefault4.Accepted && valueOrDefault4.PinKind == AmdPairedPhase.Pin.Power)
			{
				num8 = (item31.Value.Why.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CRc(), StringComparison.Ordinal) ? 1 : 0);
				goto IL_1021;
			}
		}
		num8 = 0;
		goto IL_1021;
		IL_0a8d:
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(22, 4);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BkE());
		AmdPairedPhase.Outcome? item32;
		defaultInterpolatedStringHandler.AppendFormatted(item32?.PinKind);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bwq());
		defaultInterpolatedStringHandler.AppendFormatted(item32?.UvMv);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CqY());
		defaultInterpolatedStringHandler.AppendFormatted(item32?.Curve?.Count);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BJp());
		defaultInterpolatedStringHandler.AppendFormatted(item32?.Why);
		string text9;
		int num9;
		Chk(text9, (byte)num9 != 0, defaultInterpolatedStringHandler.ToStringAndClear());
		item29 = DrivePp(Rdna4NoFmaxReach, Pp(Rdna4NoFmaxReach)with
		{
			UvFloorPowerPinMv = 0
		}, mut).Got;
		text6 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CRA();
		if (item29.HasValue)
		{
			AmdPairedPhase.Outcome valueOrDefault5 = item29.GetValueOrDefault();
			if (!valueOrDefault5.Accepted && valueOrDefault5.PinKind == AmdPairedPhase.Pin.None)
			{
				num6 = (item29.Value.Why.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CRa(), StringComparison.Ordinal) ? 1 : 0);
				goto IL_07f0;
			}
		}
		num6 = 0;
		goto IL_07f0;
		IL_0c37:
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(14, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CqB());
		AmdPairedPhase.Outcome? item33;
		defaultInterpolatedStringHandler.AppendFormatted(item33?.Accepted);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BJp());
		defaultInterpolatedStringHandler.AppendFormatted(item33?.Why);
		string text10;
		int num10;
		Chk(text10, (byte)num10 != 0, defaultInterpolatedStringHandler.ToStringAndClear());
		SimPort.Spec spec3 = Rdna4 with
		{
			SoakCeilingCreepMhz = 400
		};
		AmdPairedPhase.Outcome? item34 = DrivePp(spec3, Pp(spec3), mut).Got;
		string text11 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CRE();
		bool item35 = item34.HasValue && !item34.GetValueOrDefault().Accepted && item34.Value.Why.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CRe(), StringComparison.Ordinal);
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(14, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CqB());
		defaultInterpolatedStringHandler.AppendFormatted(item34?.Accepted);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BJp());
		defaultInterpolatedStringHandler.AppendFormatted(item34?.Why);
		Chk(text11, item35, defaultInterpolatedStringHandler.ToStringAndClear());
		AmdPairedPhase.Outcome? item36 = DrivePp(Rdna4, Pp(Rdna4), mut).Got;
		string text12 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CRF();
		IReadOnlyList<AmdPairedPhase.Point> readOnlyList = item36?.Curve;
		bool item37 = readOnlyList != null && readOnlyList.Count > 0;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(6, 1);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bfd());
		defaultInterpolatedStringHandler.AppendFormatted(item36?.Curve?.Count);
		Chk(text12, item37, defaultInterpolatedStringHandler.ToStringAndClear());
		return r;
		IL_0e89:
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(17, 3);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BkE());
		defaultInterpolatedStringHandler.AppendFormatted(item28?.PinKind);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cqw());
		defaultInterpolatedStringHandler.AppendFormatted(item28?.PinPowerPct);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CqX());
		defaultInterpolatedStringHandler.AppendFormatted(item28?.Why);
		Chk(text5, (byte)num5 != 0, defaultInterpolatedStringHandler.ToStringAndClear());
		string text13 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cqx();
		int num11;
		if (item28.HasValue)
		{
			AmdPairedPhase.Outcome valueOrDefault6 = item28.GetValueOrDefault();
			if (valueOrDefault6.Accepted && valueOrDefault6.UvMv == -100)
			{
				readOnlyList = valueOrDefault6.Curve;
				if (readOnlyList != null)
				{
					num11 = ((readOnlyList.Count == 3) ? 1 : 0);
					goto IL_15ab;
				}
			}
		}
		num11 = 0;
		goto IL_15ab;
		IL_0fa5:
		flag2 = (byte)num != 0;
		if (outcome.HasValue)
		{
			AmdPairedPhase.Outcome valueOrDefault7 = outcome.GetValueOrDefault();
			float? mv = valueOrDefault7.Mv;
			if (mv.HasValue && mv.GetValueOrDefault() < 893f)
			{
				mv = valueOrDefault7.PowerW;
				if (mv.HasValue && mv.GetValueOrDefault() < 184f)
				{
					num2 = (AmdPairedPhase.PinHeld(valueOrDefault7.Mhz, 1950f) ? 1 : 0);
					goto IL_025e;
				}
			}
		}
		num2 = 0;
		goto IL_025e;
		IL_1021:
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(19, 3);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BkE());
		defaultInterpolatedStringHandler.AppendFormatted(item31?.PinKind);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cqh());
		defaultInterpolatedStringHandler.AppendFormatted(item31?.Accepted);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BJp());
		defaultInterpolatedStringHandler.AppendFormatted(item31?.Why);
		Chk(text8, (byte)num8 != 0, defaultInterpolatedStringHandler.ToStringAndClear());
		AmdPairedPhase.Outcome? item38 = DrivePp(Rdna4NoFmaxReach, Pp(Rdna4NoFmaxReach, gate: true, -100, -500, 0), mut).Got;
		string text14 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CRD();
		int num12;
		if (item38.HasValue)
		{
			AmdPairedPhase.Outcome valueOrDefault8 = item38.GetValueOrDefault();
			if (!valueOrDefault8.Accepted && valueOrDefault8.PinKind == AmdPairedPhase.Pin.None)
			{
				num12 = (item38.Value.Why.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CRa(), StringComparison.Ordinal) ? 1 : 0);
				goto IL_115d;
			}
		}
		num12 = 0;
		goto IL_115d;
		IL_115d:
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(14, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CqB());
		defaultInterpolatedStringHandler.AppendFormatted(item38?.Accepted);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BJp());
		defaultInterpolatedStringHandler.AppendFormatted(item38?.Why);
		Chk(text14, (byte)num12 != 0, defaultInterpolatedStringHandler.ToStringAndClear());
		item33 = DrivePp(Rdna4, Pp(Rdna4, gate: true, 0), mut).Got;
		text10 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CRd();
		if (item33.HasValue)
		{
			AmdPairedPhase.Outcome valueOrDefault9 = item33.GetValueOrDefault();
			if (!valueOrDefault9.Accepted)
			{
				num10 = ((valueOrDefault9.PinKind == AmdPairedPhase.Pin.None) ? 1 : 0);
				goto IL_0c37;
			}
		}
		num10 = 0;
		goto IL_0c37;
		IL_1247:
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(10, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CPE());
		defaultInterpolatedStringHandler.AppendFormatted(outcome?.Why);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cot());
		defaultInterpolatedStringHandler.AppendFormatted(outcome?.Soak?.Samples);
		Chk(text3, (byte)num3 != 0, defaultInterpolatedStringHandler.ToStringAndClear());
		(TuneOutcome Out, AmdPairedPhase.Outcome? Got) tuple2 = DrivePp(Rdna4NoFmaxReach with
		{
			HangAtUvMv = -100
		}, Pp(Rdna4NoFmaxReach), mut);
		item20 = tuple2.Out;
		item21 = tuple2.Got;
		(TuneOutcome Out, AmdPairedPhase.Outcome? Got) tuple3 = DrivePp(Rdna4NoFmaxReach with
		{
			HangAtUvMv = -100,
			RefusePinAtOrBelowMv = -100
		}, Pp(Rdna4NoFmaxReach), mut);
		item22 = tuple3.Out;
		item23 = tuple3.Got;
		(TuneOutcome Out, AmdPairedPhase.Outcome? Got) tuple4 = DrivePp(Rdna4NoFmaxReach, Pp(Rdna4NoFmaxReach), mut);
		item24 = tuple4.Out;
		item25 = tuple4.Got;
		(TuneOutcome Out, AmdPairedPhase.Outcome? Got) tuple5 = DrivePp(Rdna4NoFmaxReach with
		{
			HangAtUvMv = -100,
			RefuseUvAtOrBelowMv = -100
		}, Pp(Rdna4NoFmaxReach), mut);
		item26 = tuple5.Out;
		item27 = tuple5.Got;
		text4 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CqS();
		if (item20.Trace.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cqs()) && !item20.Trace.Any((string t) => t.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fbu(), StringComparison.Ordinal)) && item21.HasValue)
		{
			AmdPairedPhase.Outcome valueOrDefault10 = item21.GetValueOrDefault();
			if (valueOrDefault10.Accepted && valueOrDefault10.PinKind == AmdPairedPhase.Pin.Power && valueOrDefault10.UvMv == -75 && !item22.Trace.Any((string t) => t.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eSW(), StringComparison.Ordinal)) && item23.HasValue)
			{
				valueOrDefault10 = item23.GetValueOrDefault();
				if (valueOrDefault10.Accepted && valueOrDefault10.PinKind == AmdPairedPhase.Pin.Power && valueOrDefault10.UvMv == -75 && !item24.Trace.Any((string t) => t.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eSW(), StringComparison.Ordinal)) && item25.HasValue)
				{
					valueOrDefault10 = item25.GetValueOrDefault();
					if (valueOrDefault10.Accepted && valueOrDefault10.UvMv == -100 && !item26.Trace.Any((string t) => t.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eSW(), StringComparison.Ordinal)))
					{
						if (item27.HasValue)
						{
							valueOrDefault10 = item27.GetValueOrDefault();
							if (valueOrDefault10.Accepted && valueOrDefault10.PinKind == AmdPairedPhase.Pin.Power)
							{
								num4 = ((valueOrDefault10.UvMv == -75) ? 1 : 0);
								goto IL_049b;
							}
						}
						num4 = 0;
						goto IL_049b;
					}
				}
			}
		}
		num4 = 0;
		goto IL_049b;
		IL_15ab:
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(17, 3);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.asz());
		defaultInterpolatedStringHandler.AppendFormatted(item28?.UvMv);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CqY());
		defaultInterpolatedStringHandler.AppendFormatted(item28?.Curve?.Count);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BJp());
		defaultInterpolatedStringHandler.AppendFormatted(item28?.Why);
		Chk(text13, (byte)num11 != 0, defaultInterpolatedStringHandler.ToStringAndClear());
		Chk(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cqy(), AmdPairedPhase.Ladder(-60).SequenceEqual(new int[2] { -50, -60 }) && AmdPairedPhase.Ladder(-45).SequenceEqual(new int[1] { -45 }) && AmdPairedPhase.Ladder(-90).SequenceEqual(new int[3] { -50, -75, -90 }) && AmdPairedPhase.Ladder(-120).SequenceEqual(new int[3] { -50, -75, -100 }) && AmdPairedPhase.Ladder(0).Length == 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CqZ());
		item32 = DrivePp(Rdna4NoFmaxReach, Pp(Rdna4NoFmaxReach)with
		{
			UvFloorPowerPinMv = -60
		}, mut).Got;
		text9 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cqz();
		if (item32.HasValue)
		{
			AmdPairedPhase.Outcome valueOrDefault11 = item32.GetValueOrDefault();
			if (valueOrDefault11.Accepted && valueOrDefault11.PinKind == AmdPairedPhase.Pin.Power && valueOrDefault11.UvMv == -60)
			{
				readOnlyList = valueOrDefault11.Curve;
				if (readOnlyList != null)
				{
					num9 = ((readOnlyList.Count == 2) ? 1 : 0);
					goto IL_0a8d;
				}
			}
		}
		num9 = 0;
		goto IL_0a8d;
		void Chk(string text, bool item18, string d)
		{
			r.Add((_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CYl() + text, item18, d));
		}
	}

	private static List<(string Check, bool Ok, string Detail)> AssertAmdPowerCool(TuneEngine.Mutation mut)
	{
		List<(string, bool, string)> r = new List<(string, bool, string)>();
		(TuneOutcome, AmdPowerCoolPhase.Outcome?) tuple = DrivePc(ScanCard, Pc(ScanCard), mut);
		TuneOutcome o = tuple.Item1;
		AmdPowerCoolPhase.Outcome? item9 = tuple.Item2;
		int num = new string[3]
		{
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CRf(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CRG(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CRg()
		}.Count((string p) => o.Trace.Any((string t) => t.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eSS(), StringComparison.Ordinal) && t.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fCI() + p, StringComparison.Ordinal)));
		string text2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CRH();
		int num2;
		if (num == 3)
		{
			IReadOnlyList<AmdPowerCoolPhase.Point> readOnlyList = item9?.Curve;
			num2 = ((readOnlyList != null && readOnlyList.Count == 3) ? 1 : 0);
		}
		else
		{
			num2 = 0;
		}
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(13, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bfR());
		defaultInterpolatedStringHandler.AppendFormatted(num);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bfr());
		defaultInterpolatedStringHandler.AppendFormatted(item9?.Curve?.Count);
		Chk(text2, (byte)num2 != 0, defaultInterpolatedStringHandler.ToStringAndClear());
		SimPort.Spec spec = ScanCard with
		{
			PowerCutPerfSlope = 0.1
		};
		AmdPowerCoolPhase.Outcome? item10 = DrivePc(spec, Pc(spec), mut).Got;
		string text3 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CRh();
		int num3;
		if (item10.HasValue)
		{
			AmdPowerCoolPhase.Outcome valueOrDefault = item10.GetValueOrDefault();
			if (valueOrDefault.Accepted && valueOrDefault.PowerPct == -30)
			{
				IReadOnlyList<AmdPowerCoolPhase.Point> curve = item10.Value.Curve;
				num3 = ((curve != null && curve.Count == 3) ? 1 : 0);
				goto IL_06fb;
			}
		}
		num3 = 0;
		goto IL_06fb;
		IL_01d7:
		int num4;
		bool flag;
		int num5 = num4 & (flag ? 1 : 0);
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(23, 3);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CqB());
		AmdPowerCoolPhase.Outcome? item11;
		defaultInterpolatedStringHandler.AppendFormatted(item11?.Accepted);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CRI());
		defaultInterpolatedStringHandler.AppendFormatted(item11?.PowerPct);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CRJ());
		defaultInterpolatedStringHandler.AppendFormatted(string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG(), item11?.Curve?.Select(delegate(AmdPowerCoolPhase.Point p)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(1, 2);
			defaultInterpolatedStringHandler2.AppendFormatted(p.Pct);
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CU());
			defaultInterpolatedStringHandler2.AppendFormatted(p.PerfPct, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uo());
			return defaultInterpolatedStringHandler2.ToStringAndClear();
		}) ?? new string[0]));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cY());
		string text4;
		Chk(text4, (byte)num5 != 0, defaultInterpolatedStringHandler.ToStringAndClear());
		(TuneOutcome Out, AmdPowerCoolPhase.Outcome? Got) tuple2 = DrivePc(ScanCard, Pc(ScanCard), mut);
		TuneOutcome item12 = tuple2.Out;
		AmdPowerCoolPhase.Outcome? item13 = tuple2.Got;
		string text5 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CRj();
		int num6;
		if (item13.HasValue)
		{
			AmdPowerCoolPhase.Outcome valueOrDefault2 = item13.GetValueOrDefault();
			if (valueOrDefault2.Accepted && valueOrDefault2.Why == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BkU())
			{
				BenchObserved? soak = item13.Value.Soak;
				if (soak.HasValue && soak.GetValueOrDefault().Samples == 35)
				{
					num6 = (item12.Trace.Any((string t) => t.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CYn(), StringComparison.Ordinal) && t.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fbV(), StringComparison.Ordinal)) ? 1 : 0);
					goto IL_03c1;
				}
			}
		}
		num6 = 0;
		goto IL_03c1;
		IL_03c1:
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(10, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CPE());
		defaultInterpolatedStringHandler.AppendFormatted(item13?.Why);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cot());
		defaultInterpolatedStringHandler.AppendFormatted(item13?.Soak?.Samples);
		Chk(text5, (byte)num6 != 0, defaultInterpolatedStringHandler.ToStringAndClear());
		SimPort.Spec spec2 = ScanCard with
		{
			PowerCutPerfSlope = 1.0
		};
		AmdPowerCoolPhase.Outcome? item14 = DrivePc(spec2, Pc(spec2), mut).Got;
		string text6 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CRK();
		int num7;
		if (item14.HasValue && !item14.GetValueOrDefault().Accepted)
		{
			IReadOnlyList<AmdPowerCoolPhase.Point> curve2 = item14.Value.Curve;
			if (curve2 != null && curve2.Count == 3)
			{
				num7 = (item14.Value.Why.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ir(), StringComparison.Ordinal) ? 1 : 0);
				goto IL_0513;
			}
		}
		num7 = 0;
		goto IL_0513;
		IL_06fb:
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(21, 3);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CqB());
		defaultInterpolatedStringHandler.AppendFormatted(item10?.Accepted);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CRI());
		defaultInterpolatedStringHandler.AppendFormatted(item10?.PowerPct);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bfr());
		defaultInterpolatedStringHandler.AppendFormatted(item10?.Curve?.Count);
		Chk(text3, (byte)num3 != 0, defaultInterpolatedStringHandler.ToStringAndClear());
		item11 = DrivePc(ScanCard, Pc(ScanCard), mut).Got;
		double powerCoolPerfFloorPct = EngineTuning.Builtin.Amd.PowerCoolPerfFloorPct;
		IReadOnlyList<AmdPowerCoolPhase.Point> readOnlyList2 = item11?.Curve;
		flag = readOnlyList2 != null && readOnlyList2.Count == 3 && readOnlyList2[0].PerfPct < powerCoolPerfFloorPct && readOnlyList2[1].PerfPct < powerCoolPerfFloorPct;
		text4 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CRi();
		if (item11.HasValue)
		{
			AmdPowerCoolPhase.Outcome valueOrDefault3 = item11.GetValueOrDefault();
			if (valueOrDefault3.Accepted)
			{
				num4 = ((valueOrDefault3.PowerPct == -7) ? 1 : 0);
				goto IL_01d7;
			}
		}
		num4 = 0;
		goto IL_01d7;
		IL_0513:
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(21, 3);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CqB());
		defaultInterpolatedStringHandler.AppendFormatted(item14?.Accepted);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BJp());
		defaultInterpolatedStringHandler.AppendFormatted(item14?.Why);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bfr());
		defaultInterpolatedStringHandler.AppendFormatted(item14?.Curve?.Count);
		Chk(text6, (byte)num7 != 0, defaultInterpolatedStringHandler.ToStringAndClear());
		AmdPowerCoolPhase.Outcome? item15 = DrivePc(ScanCard, Pc(ScanCard, 0), mut).Got;
		bool flag2 = item15.HasValue && !item15.GetValueOrDefault().Accepted;
		if (flag2)
		{
			IReadOnlyList<AmdPowerCoolPhase.Point> curve3 = item15.Value.Curve;
			flag2 = ((curve3 == null || curve3.Count == 0) ? true : false);
		}
		string text7 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CRk();
		bool item16 = flag2;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(14, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CqB());
		defaultInterpolatedStringHandler.AppendFormatted(item15?.Accepted);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BJp());
		defaultInterpolatedStringHandler.AppendFormatted(item15?.Why);
		Chk(text7, item16, defaultInterpolatedStringHandler.ToStringAndClear());
		return r;
		void Chk(string text, bool item8, string d)
		{
			r.Add((_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CYM() + text, item8, d));
		}
	}

	private static List<(string Check, bool Ok, string Detail)> AssertAmdClockCool(TuneEngine.Mutation mut)
	{
		List<(string, bool, string)> r = new List<(string, bool, string)>();
		int first = AmdMaxCoolPhase.FirstDelta(1950f, -1000);
		(TuneOutcome Out, AmdClockCoolPhase.Outcome? Got) tuple = DriveCc(ScanCard, Cc(ScanCard), mut);
		TuneOutcome item12 = tuple.Out;
		AmdClockCoolPhase.Outcome? item13 = tuple.Got;
		string text2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CRj();
		int num;
		if (item13.HasValue)
		{
			AmdClockCoolPhase.Outcome valueOrDefault = item13.GetValueOrDefault();
			if (valueOrDefault.Accepted && valueOrDefault.Why == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BkU() && item13.Value.DeltaMhz == first)
			{
				BenchObserved? soak = item13.Value.Soak;
				if (soak.HasValue && soak.GetValueOrDefault().Samples == 35 && item13.Value.PerfPct >= EngineTuning.Builtin.Amd.ClockCoolPerfFloorPct && item13.Value.Mv < (float)ScanCard.StockMv)
				{
					num = (item12.Trace.Any(delegate(string t)
					{
						if (t.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CYn(), StringComparison.Ordinal))
						{
							DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(26, 1);
							defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fCJ());
							defaultInterpolatedStringHandler2.AppendFormatted(first);
							defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aeb());
							return t.Contains(defaultInterpolatedStringHandler2.ToStringAndClear(), StringComparison.Ordinal);
						}
						return false;
					}) ? 1 : 0);
					goto IL_0165;
				}
			}
		}
		num = 0;
		goto IL_0165;
		IL_0165:
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(37, 6);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CqB());
		defaultInterpolatedStringHandler.AppendFormatted(item13?.Accepted);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BJp());
		defaultInterpolatedStringHandler.AppendFormatted(item13?.Why);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cqb());
		defaultInterpolatedStringHandler.AppendFormatted(item13?.DeltaMhz);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CPV());
		defaultInterpolatedStringHandler.AppendFormatted(item13?.PerfPct, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uo());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CRL());
		defaultInterpolatedStringHandler.AppendFormatted(item13?.Mv);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cot());
		defaultInterpolatedStringHandler.AppendFormatted(item13?.Soak?.Samples);
		Chk(text2, (byte)num != 0, defaultInterpolatedStringHandler.ToStringAndClear());
		BenchObserved benchObserved = new SimPort(ScanCard).Bench(20, sampled: true);
		AmdClockCoolPhase.Setup s = Cc(ScanCard, 1.0, gate: true, -1000, 84f)with
		{
			StockTempC = 48f,
			StockPowerW = null
		};
		AmdClockCoolPhase.Judge judge = AmdClockCoolPhase.JudgeOf(benchObserved with
		{
			EdgeC = 49f,
			MaxHotC = 74f
		}, s, voltageVeto: false);
		AmdClockCoolPhase.Judge judge2 = AmdClockCoolPhase.JudgeOf(benchObserved with
		{
			EdgeC = 49f,
			MaxHotC = 84f
		}, s, voltageVeto: false);
		AmdClockCoolPhase.Judge judge3 = AmdClockCoolPhase.JudgeOf(benchObserved with
		{
			EdgeC = 49f,
			MaxHotC = null,
			HotC = null
		}, s, voltageVeto: false);
		string text3 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CRl();
		bool item14 = judge.TempWin && !judge2.TempWin && !judge3.TempWin;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(31, 3);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CRM());
		defaultInterpolatedStringHandler.AppendFormatted(judge.TempWin);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bJr());
		defaultInterpolatedStringHandler.AppendFormatted(judge2.TempWin);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.arh());
		defaultInterpolatedStringHandler.AppendFormatted(judge3.TempWin);
		Chk(text3, item14, defaultInterpolatedStringHandler.ToStringAndClear());
		SimPort.Spec spec = ScanCard with
		{
			MvFloorMv = ScanCard.StockMv
		};
		AmdClockCoolPhase.Outcome? item15 = DriveCc(spec, Cc(spec), mut).Got;
		string text4 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CRm();
		bool item16 = item15.HasValue && !item15.GetValueOrDefault().Accepted && item15.Value.Why.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CRN(), StringComparison.Ordinal);
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(18, 3);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CqB());
		defaultInterpolatedStringHandler.AppendFormatted(item15?.Accepted);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BJp());
		defaultInterpolatedStringHandler.AppendFormatted(item15?.Why);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CRL());
		defaultInterpolatedStringHandler.AppendFormatted(item15?.Mv);
		Chk(text4, item16, defaultInterpolatedStringHandler.ToStringAndClear());
		SimPort.Spec spec2 = ScanCard with
		{
			NegDeltaScorePenalty = 0.1
		};
		(TuneOutcome Out, AmdClockCoolPhase.Outcome? Got) tuple2 = DriveCc(spec2, Cc(spec2), mut);
		TuneOutcome item17 = tuple2.Out;
		AmdClockCoolPhase.Outcome? item18 = tuple2.Got;
		bool flag = item17.Trace.Any((string t) => t.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CYn(), StringComparison.Ordinal));
		string text5 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CRn();
		bool item19 = item18.HasValue && !item18.GetValueOrDefault().Accepted && item18.Value.PerfPct < EngineTuning.Builtin.Amd.ClockCoolPerfFloorPct && item18.Value.Why.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CJT(), StringComparison.Ordinal) && !flag;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(27, 4);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CqB());
		defaultInterpolatedStringHandler.AppendFormatted(item18?.Accepted);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CPV());
		defaultInterpolatedStringHandler.AppendFormatted(item18?.PerfPct, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uo());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BJp());
		defaultInterpolatedStringHandler.AppendFormatted(item18?.Why);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cqc());
		defaultInterpolatedStringHandler.AppendFormatted(flag);
		Chk(text5, item19, defaultInterpolatedStringHandler.ToStringAndClear());
		(TuneOutcome Out, AmdClockCoolPhase.Outcome? Got) tuple3 = DriveCc(ScanCard, Cc(ScanCard, 1.0, gate: true, -30), mut);
		TuneOutcome item20 = tuple3.Out;
		AmdClockCoolPhase.Outcome? item21 = tuple3.Got;
		bool flag2 = item20.Trace.Any((string t) => t.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CYn(), StringComparison.Ordinal));
		string text6 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CqC();
		bool item22 = item21.HasValue && item21.GetValueOrDefault().Accepted && item21.Value.DeltaMhz == -30 && flag2;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(37, 6);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CqB());
		defaultInterpolatedStringHandler.AppendFormatted(item21?.Accepted);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BJp());
		defaultInterpolatedStringHandler.AppendFormatted(item21?.Why);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cqb());
		defaultInterpolatedStringHandler.AppendFormatted(item21?.DeltaMhz);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CPV());
		defaultInterpolatedStringHandler.AppendFormatted(item21?.PerfPct, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uo());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.asx());
		defaultInterpolatedStringHandler.AppendFormatted(item21?.PowerW);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cqc());
		defaultInterpolatedStringHandler.AppendFormatted(flag2);
		Chk(text6, item22, defaultInterpolatedStringHandler.ToStringAndClear());
		SimPort.Spec spec3 = ScanCard with
		{
			NegDeltaScorePenalty = 0.12
		};
		(TuneOutcome Out, AmdClockCoolPhase.Outcome? Got) tuple4 = DriveCc(spec3, Cc(spec3, 1.0, gate: true, -30), mut);
		TuneOutcome item23 = tuple4.Out;
		AmdClockCoolPhase.Outcome? item24 = tuple4.Got;
		bool flag3 = item23.Trace.Any((string t) => t.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CYn(), StringComparison.Ordinal));
		string text7 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CRO();
		bool item25 = item24.HasValue && !item24.GetValueOrDefault().Accepted && item24.Value.Why.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BlO(), StringComparison.Ordinal) && !flag3;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(30, 5);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CqB());
		defaultInterpolatedStringHandler.AppendFormatted(item24?.Accepted);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BJp());
		defaultInterpolatedStringHandler.AppendFormatted(item24?.Why);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CPV());
		defaultInterpolatedStringHandler.AppendFormatted(item24?.PerfPct, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uo());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.asx());
		defaultInterpolatedStringHandler.AppendFormatted(item24?.PowerW);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cqc());
		defaultInterpolatedStringHandler.AppendFormatted(flag3);
		Chk(text7, item25, defaultInterpolatedStringHandler.ToStringAndClear());
		SimPort.Spec spec4 = ScanCard with
		{
			SoakPowerReboundW = 60f
		};
		AmdClockCoolPhase.Outcome? item26 = DriveCc(spec4, Cc(spec4, 5.0), mut).Got;
		string text8 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cqd();
		bool item27 = item26.HasValue && !item26.GetValueOrDefault().Accepted && item26.Value.Why.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CqE(), StringComparison.Ordinal);
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(14, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CqB());
		defaultInterpolatedStringHandler.AppendFormatted(item26?.Accepted);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BJp());
		defaultInterpolatedStringHandler.AppendFormatted(item26?.Why);
		Chk(text8, item27, defaultInterpolatedStringHandler.ToStringAndClear());
		return r;
		void Chk(string text, bool item11, string d)
		{
			r.Add((_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fCi() + text, item11, d));
		}
	}

	private static AmdRun.Setup AmdSetup(bool volt = true, bool power = true, bool powerFatal = false, int level = 3, EngineTuning? tuning = null, int powerFloorPct = -30, int driverFloorDelta = -1000, GpuTuneService.NoiseFloor? noise = null)
	{
		return new AmdRun.Setup(WarmUp: false, 0, noise ?? Unknown, FanPinned: true, level, HasTempSensor: true, volt, -150, 15, power, 15, powerFatal, powerFloorPct, 450, 30, 0, 0, driverFloorDelta, tuning);
	}

	private static (TuneOutcome Out, TuneCtx Ctx) DriveAmd(SimPort.Spec spec, AmdRun.Setup s, TuneEngine.Mutation mut = TuneEngine.Mutation.None, EngineTuning? tuning = null)
	{
		TuneCtx tuneCtx = new TuneCtx();
		return (Out: TunePump.Drive(tuneCtx, AmdRun.Run(tuneCtx, s, mut), new LiveCardSink(new SimPort(spec), writesToRealSettings: false, null, tuning)), Ctx: tuneCtx);
	}

	private static List<(string Check, bool Ok, string Detail)> AssertAmdRun(TuneEngine.Mutation mut)
	{
		List<(string, bool, string)> r = new List<(string, bool, string)>();
		SimPort.Spec obj = AmdCard with
		{
			AmdUvUnstableAtMv = 0,
			HangAtUvMv = -75
		};
		(TuneOutcome Out, TuneCtx Ctx) tuple = DriveAmd(obj, AmdSetup(), mut);
		TuneOutcome item48 = tuple.Out;
		TuneCtx item49 = tuple.Ctx;
		(TuneOutcome Out, TuneCtx Ctx) tuple2 = DriveAmd(obj with
		{
			RefuseUvAtOrBelowMv = -75
		}, AmdSetup(), mut);
		TuneOutcome item50 = tuple2.Out;
		TuneCtx item51 = tuple2.Ctx;
		(TuneOutcome Out, TuneCtx Ctx) tuple3 = DriveAmd(AmdCard, AmdSetup(), mut);
		TuneOutcome item52 = tuple3.Out;
		TuneCtx item53 = tuple3.Ctx;
		string text8 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CRP();
		int num;
		AmdRun.Outcome? amd;
		if (item48.Trace.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CRp()) && !item50.Trace.Any((string t) => t.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eSW(), StringComparison.Ordinal)) && !item50.Trace.Any((string t) => t.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eSS(), StringComparison.Ordinal) && t.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fbv(), StringComparison.Ordinal)))
		{
			amd = item49.Amd;
			if (amd.HasValue && amd.GetValueOrDefault().UvCapMv == -30)
			{
				amd = item51.Amd;
				if (amd.HasValue && amd.GetValueOrDefault().UvCapMv == -30)
				{
					amd = item53.Amd;
					if (amd.HasValue && amd.GetValueOrDefault().UvCapMv == -30)
					{
						num = ((!item52.Trace.Any((string t) => t.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fbu(), StringComparison.Ordinal))) ? 1 : 0);
						goto IL_2932;
					}
				}
			}
		}
		num = 0;
		goto IL_2932;
		IL_2dc1:
		string text9;
		int num2;
		TuneOutcome item54;
		TuneCtx item55;
		Chk(text9, (byte)num2 != 0, ShowSweep(item54, item55));
		SimPort.Spec spec = AmdCard with
		{
			HangAtKhz = 90000,
			AmdFactoryPowerClockCapMhz = 1866f,
			AmdCappedNoiseDriftPctPerStep = 0.6,
			AmdFactoryPowerCapLiftMhzPerMv = 4f
		};
		EngineTuning? tuning = null;
		AmdRun.Setup s = AmdSetup(volt: true, power: true, powerFatal: false, 3, tuning)with
		{
			FactoryPowerForSweep = true,
			StockTopClockMhz = 1950
		};
		(TuneOutcome Out, TuneCtx Ctx) tuple4 = DriveAmd(spec, s, mut);
		TuneOutcome item56 = tuple4.Out;
		TuneCtx item57 = tuple4.Ctx;
		string text10 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CrS();
		int num3;
		AmdCombinedPhase.Outcome? amdCombined;
		if (item56.Finished)
		{
			amd = item57.Amd;
			if (amd.HasValue)
			{
				AmdRun.Outcome valueOrDefault = amd.GetValueOrDefault();
				if (!valueOrDefault.PlOpened && valueOrDefault.UvCapMv < 0 && valueOrDefault.LastGoodMhz > 0)
				{
					amdCombined = item57.AmdCombined;
					if (amdCombined.HasValue)
					{
						AmdCombinedPhase.Outcome valueOrDefault2 = amdCombined.GetValueOrDefault();
						if (valueOrDefault2.BestMhz == 60)
						{
							string why = valueOrDefault2.Why;
							if (!(why == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aSI()) && !(why == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aSh()) && !(why == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Crq()))
							{
								num3 = (item56.Trace.Any((string t) => t.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fCA(), StringComparison.Ordinal)) ? 1 : 0);
								goto IL_3984;
							}
						}
					}
				}
			}
		}
		num3 = 0;
		goto IL_3984;
		IL_0fb2:
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(38, 8);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.asz());
		AmdRun.Outcome? amd2;
		defaultInterpolatedStringHandler.AppendFormatted(amd2?.UvCapMv);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
		defaultInterpolatedStringHandler.AppendFormatted(amd2?.UvWhy);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CRx());
		defaultInterpolatedStringHandler.AppendFormatted(amd2?.PlOpened);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
		defaultInterpolatedStringHandler.AppendFormatted(amd2?.PerfPlPct);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CRY());
		defaultInterpolatedStringHandler.AppendFormatted(amd2?.LastGoodMhz);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CQH());
		TuneCtx item58;
		defaultInterpolatedStringHandler.AppendFormatted(item58.AmdMaxCool?.Accepted);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CPj());
		TuneOutcome o;
		defaultInterpolatedStringHandler.AppendFormatted(o.Finished);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bfF());
		defaultInterpolatedStringHandler.AppendFormatted(o.Shipped);
		string text11;
		int num4;
		Chk(text11, (byte)num4 != 0, defaultInterpolatedStringHandler.ToStringAndClear());
		string[] array = new string[7]
		{
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CPk(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CPM(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Crb(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CrC(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Crc(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CrD(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Crd()
		};
		bool flag = true;
		for (int j = 1; j < array.Length; j++)
		{
			flag &= At(o, array[j - 1]) < At(o, array[j]) && At(o, array[j]) != int.MaxValue;
		}
		Chk(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CPn(), flag, string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET(), array.Select((string t) => t + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BZn() + ((At(o, t) == int.MaxValue) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bw() : At(o, t).ToString()))));
		Chk(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CrE(), o.Trace.Any((string t) => t.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CYN(), StringComparison.Ordinal) && t.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fbY(), StringComparison.Ordinal) && t.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fby(), StringComparison.Ordinal) && t.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fbP(), StringComparison.Ordinal)) && o.Trace.Any((string t) => t.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CYN(), StringComparison.Ordinal) && !t.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fbZ(), StringComparison.Ordinal) && t.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fby(), StringComparison.Ordinal) && t.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Crd(), StringComparison.Ordinal)), string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qg(), o.Trace.Where((string t) => t.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fbP(), StringComparison.Ordinal) || t.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fbz(), StringComparison.Ordinal)).Take(3)));
		(TuneOutcome Out, TuneCtx Ctx) tuple5 = DriveAmd(AmdCard with
		{
			AmdUvInverted = true
		}, AmdSetup(), mut);
		TuneOutcome item59 = tuple5.Out;
		TuneCtx item60 = tuple5.Ctx;
		string text12 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cre();
		amd = item60.Amd;
		int num5;
		if (amd.HasValue)
		{
			AmdRun.Outcome valueOrDefault3 = amd.GetValueOrDefault();
			if (valueOrDefault3.UvCapMv == 0 && valueOrDefault3.LeverDead && valueOrDefault3.UvWhy == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CrF())
			{
				AmdUvPhase.Outcome? amdUv = item60.AmdUv;
				if (amdUv.HasValue && amdUv.GetValueOrDefault().Why == AmdUvPhase.Stop.LeverInverted)
				{
					AmdClockCoolPhase.Outcome? amdClockCool = item60.AmdClockCool;
					if (amdClockCool.HasValue && amdClockCool.GetValueOrDefault().Accepted && !item60.AmdMaxCool.HasValue)
					{
						num5 = (item59.Finished ? 1 : 0);
						goto IL_0863;
					}
				}
			}
		}
		num5 = 0;
		goto IL_0863;
		IL_06f8:
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(36, 5);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bfe());
		TuneOutcome item61;
		defaultInterpolatedStringHandler.AppendFormatted(item61.Finished);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.em());
		defaultInterpolatedStringHandler.AppendFormatted(item61.Reason);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CRu());
		TuneCtx item62;
		defaultInterpolatedStringHandler.AppendFormatted(item62.StockLimited ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.zP());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bwq());
		AmdRun.Outcome? amd3;
		defaultInterpolatedStringHandler.AppendFormatted(amd3?.UvCapMv);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
		defaultInterpolatedStringHandler.AppendFormatted(amd3?.UvWhy);
		string text13;
		int num6;
		Chk(text13, (byte)num6 != 0, defaultInterpolatedStringHandler.ToStringAndClear());
		string text14 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CRV();
		int num7;
		if (item61.Trace.Any((string t) => t.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eSp(), StringComparison.Ordinal)))
		{
			ThermalRules.StockPeak? stockPeak = item62.StockPeak;
			if (stockPeak.HasValue)
			{
				float? hotC = stockPeak.GetValueOrDefault().HotC;
				if (hotC.HasValue)
				{
					num7 = ((hotC.GetValueOrDefault() >= 110f) ? 1 : 0);
					goto IL_324a;
				}
			}
			num7 = 0;
		}
		else
		{
			num7 = 0;
		}
		goto IL_324a;
		IL_324a:
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(29, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BQH());
		defaultInterpolatedStringHandler.AppendFormatted(item62.StockPeak);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CRv());
		defaultInterpolatedStringHandler.AppendFormatted(item61.Trace.Any((string t) => t.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eSp(), StringComparison.Ordinal)));
		Chk(text14, (byte)num7 != 0, defaultInterpolatedStringHandler.ToStringAndClear());
		string text15 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CRW();
		int num8;
		if (!item62.AmdPaired.HasValue && !item62.AmdCombined.HasValue && amd3.HasValue)
		{
			AmdRun.Outcome valueOrDefault4 = amd3.GetValueOrDefault();
			if (!valueOrDefault4.PlOpened && valueOrDefault4.LastGoodMhz == 0)
			{
				num8 = ((!item61.Trace.Any((string t) => t.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fbX(), StringComparison.Ordinal) || t.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.tO(), StringComparison.Ordinal) || t.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fbx(), StringComparison.Ordinal))) ? 1 : 0);
				goto IL_0d9f;
			}
		}
		num8 = 0;
		goto IL_0d9f;
		IL_2856:
		string text16;
		int num9;
		TuneOutcome item63;
		TuneCtx item64;
		Chk(text16, (byte)num9 != 0, ShowSweep(item63, item64));
		AmdRun.Setup setup;
		(TuneOutcome Out, TuneCtx Ctx) tuple6 = DriveAmd(AmdCard with
		{
			HangAtKhz = 90000
		}, setup, mut);
		item54 = tuple6.Out;
		item55 = tuple6.Ctx;
		text9 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Crr();
		if (item54.Finished)
		{
			amd = item55.Amd;
			if (amd.HasValue)
			{
				AmdRun.Outcome valueOrDefault5 = amd.GetValueOrDefault();
				if (!valueOrDefault5.PlOpened && valueOrDefault5.LastGoodMhz > 0)
				{
					amdCombined = item55.AmdCombined;
					if (amdCombined.HasValue)
					{
						AmdCombinedPhase.Outcome valueOrDefault6 = amdCombined.GetValueOrDefault();
						if (valueOrDefault6.BestMhz == 60)
						{
							num2 = ((!(valueOrDefault6.Why == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Crq())) ? 1 : 0);
							goto IL_2dc1;
						}
					}
					num2 = 0;
					goto IL_2dc1;
				}
			}
		}
		num2 = 0;
		goto IL_2dc1;
		IL_3984:
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(8, 1);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.asz());
		defaultInterpolatedStringHandler.AppendFormatted(item57.Amd?.UvCapMv);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BMo());
		Chk(text10, (byte)num3 != 0, defaultInterpolatedStringHandler.ToStringAndClear() + ShowSweep(item56, item57));
		tuning = null;
		(TuneOutcome Out, TuneCtx Ctx) tuple7 = DriveAmd(spec, AmdSetup(volt: false, power: true, powerFatal: false, 3, tuning)with
		{
			FactoryPowerForSweep = true,
			StockTopClockMhz = 1950
		}, mut);
		TuneOutcome item65 = tuple7.Out;
		TuneCtx item66 = tuple7.Ctx;
		string text17 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Crs();
		int num10;
		if (item65.Finished && item65.Shipped.Khz == 0)
		{
			amd = item66.Amd;
			if (amd.HasValue)
			{
				AmdRun.Outcome valueOrDefault7 = amd.GetValueOrDefault();
				if (valueOrDefault7.UvCapMv == 0 && valueOrDefault7.LastGoodMhz == 0)
				{
					amdCombined = item66.AmdCombined;
					if (amdCombined.HasValue)
					{
						AmdCombinedPhase.Outcome valueOrDefault8 = amdCombined.GetValueOrDefault();
						if (valueOrDefault8.Why == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aSI())
						{
							num10 = ((valueOrDefault8.StepsWalked == 0) ? 1 : 0);
							goto IL_1eeb;
						}
					}
					num10 = 0;
					goto IL_1eeb;
				}
			}
		}
		num10 = 0;
		goto IL_1eeb;
		IL_1eeb:
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(8, 1);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.asz());
		defaultInterpolatedStringHandler.AppendFormatted(item66.Amd?.UvCapMv);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BMo());
		Chk(text17, (byte)num10 != 0, defaultInterpolatedStringHandler.ToStringAndClear() + ShowSweep(item65, item66));
		TuneCtx item67 = DriveAmd(AmdCard with
		{
			AmdUvSoakUnstableAtMv = -30
		}, AmdSetup(), mut).Ctx;
		string text18 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CrT();
		amd = item67.Amd;
		int num11;
		if (amd.HasValue)
		{
			AmdRun.Outcome valueOrDefault9 = amd.GetValueOrDefault();
			if (valueOrDefault9.UvCapMv == -15 && valueOrDefault9.UvWhy == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Crt())
			{
				num11 = ((item67.AmdMaxCool?.Accepted ?? false) ? 1 : 0);
				goto IL_0216;
			}
		}
		num11 = 0;
		goto IL_0216;
		IL_13f5:
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(12, 3);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.asz());
		TuneCtx tuneCtx;
		defaultInterpolatedStringHandler.AppendFormatted(tuneCtx.Amd?.UvCapMv);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
		defaultInterpolatedStringHandler.AppendFormatted(tuneCtx.Amd?.UvWhy);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CrV());
		SimPort simPort;
		defaultInterpolatedStringHandler.AppendFormatted(simPort.Lights);
		string text19;
		int num12;
		Chk(text19, (byte)num12 != 0, defaultInterpolatedStringHandler.ToStringAndClear());
		TuneCtx item68 = DriveAmd(AmdCard with
		{
			AmdUvLightDiesAtMv = -15
		}, AmdSetup(), mut).Ctx;
		string text20 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Crv();
		amd = item68.Amd;
		int num13;
		if (amd.HasValue)
		{
			AmdRun.Outcome valueOrDefault10 = amd.GetValueOrDefault();
			if (valueOrDefault10.UvCapMv == 0)
			{
				num13 = ((valueOrDefault10.UvWhy == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BoQ()) ? 1 : 0);
				goto IL_21f4;
			}
		}
		num13 = 0;
		goto IL_21f4;
		IL_0cde:
		string text21;
		int num14;
		TuneOutcome item69;
		TuneCtx item70;
		Chk(text21, (byte)num14 != 0, ShowSweep(item69, item70));
		SimPort.Spec spec2;
		(TuneOutcome Out, TuneCtx Ctx) tuple8 = DriveAmd(spec2, setup with
		{
			StockTopClockMhz = 0
		}, mut);
		TuneOutcome item71 = tuple8.Out;
		TuneCtx item72 = tuple8.Ctx;
		string text22 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CrQ();
		int num15;
		if (item71.Finished && item71.Shipped.Khz == 0)
		{
			amdCombined = item72.AmdCombined;
			if (amdCombined.HasValue)
			{
				AmdCombinedPhase.Outcome valueOrDefault11 = amdCombined.GetValueOrDefault();
				if (valueOrDefault11.Why == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Crq() && valueOrDefault11.StepsWalked == 1)
				{
					num15 = ((valueOrDefault11.BestMhz == 0) ? 1 : 0);
					goto IL_3180;
				}
			}
			num15 = 0;
		}
		else
		{
			num15 = 0;
		}
		goto IL_3180;
		IL_2024:
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(14, 4);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.asz());
		TuneCtx item73;
		defaultInterpolatedStringHandler.AppendFormatted(item73.Amd?.UvCapMv);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
		defaultInterpolatedStringHandler.AppendFormatted(item73.Amd?.UvWhy);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CQH());
		defaultInterpolatedStringHandler.AppendFormatted((!item73.AmdMaxCool.HasValue) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ke() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZU());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CRY());
		defaultInterpolatedStringHandler.AppendFormatted(item73.AmdCombined?.LastGoodMhz);
		string text23;
		int num16;
		Chk(text23, (byte)num16 != 0, defaultInterpolatedStringHandler.ToStringAndClear());
		simPort = new SimPort(AmdCard with
		{
			AmdUvLightDiesAtMv = -30
		});
		tuneCtx = new TuneCtx();
		TunePump.Drive(tuneCtx, AmdRun.Run(tuneCtx, AmdSetup(), mut), new LiveCardSink(simPort));
		text19 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cru();
		amd = tuneCtx.Amd;
		if (amd.HasValue)
		{
			AmdRun.Outcome valueOrDefault12 = amd.GetValueOrDefault();
			if (valueOrDefault12.UvCapMv == -15 && valueOrDefault12.UvWhy == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Crt())
			{
				num12 = ((simPort.Lights > 0) ? 1 : 0);
				goto IL_13f5;
			}
		}
		num12 = 0;
		goto IL_13f5;
		IL_0d9f:
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(27, 4);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CRw());
		defaultInterpolatedStringHandler.AppendFormatted(item62.AmdPaired.HasValue);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CRX());
		defaultInterpolatedStringHandler.AppendFormatted(item62.AmdCombined.HasValue);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CRx());
		defaultInterpolatedStringHandler.AppendFormatted(amd3?.PlOpened);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CRY());
		defaultInterpolatedStringHandler.AppendFormatted(amd3?.LastGoodMhz);
		Chk(text15, (byte)num8 != 0, defaultInterpolatedStringHandler.ToStringAndClear());
		string text24 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CRy();
		bool item74 = item62.AmdMaxCool?.Accepted ?? false;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(8, 1);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CPs());
		defaultInterpolatedStringHandler.AppendFormatted(item62.AmdMaxCool?.Accepted);
		Chk(text24, item74, defaultInterpolatedStringHandler.ToStringAndClear());
		string text25 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CRZ();
		int num17;
		if (amd3.HasValue)
		{
			AmdRun.Outcome valueOrDefault13 = amd3.GetValueOrDefault();
			BenchObserved? uvSoak = valueOrDefault13.UvSoak;
			if (uvSoak.HasValue)
			{
				BenchObserved valueOrDefault14 = uvSoak.GetValueOrDefault();
				BaselinePhase.Outcome? hot = valueOrDefault13.Hot;
				if (hot.HasValue)
				{
					BaselinePhase.Outcome valueOrDefault15 = hot.GetValueOrDefault();
					float? peakHotC = valueOrDefault14.PeakHotC;
					if (peakHotC.HasValue)
					{
						float valueOrDefault16 = peakHotC.GetValueOrDefault();
						peakHotC = valueOrDefault15.Last.PeakHotC;
						if (peakHotC.HasValue)
						{
							float valueOrDefault17 = peakHotC.GetValueOrDefault();
							num17 = ((valueOrDefault16 < valueOrDefault17) ? 1 : 0);
							goto IL_184f;
						}
					}
				}
			}
		}
		num17 = 0;
		goto IL_184f;
		IL_03e2:
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(50, 3);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Crm());
		TuneCtx item75;
		defaultInterpolatedStringHandler.AppendFormatted(item75.AmdCombined?.Why);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
		TuneCtx item76;
		defaultInterpolatedStringHandler.AppendFormatted(item76.AmdCombined?.Why);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CrN());
		int[] array2;
		defaultInterpolatedStringHandler.AppendFormatted(array2.Length);
		string text26 = defaultInterpolatedStringHandler.ToStringAndClear();
		string text27;
		TuneOutcome oF;
		TuneOutcome oB;
		if (array2.Length != 1)
		{
			text27 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		}
		else
		{
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(18, 3);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Crn());
			defaultInterpolatedStringHandler.AppendFormatted(array2[0]);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CrO());
			defaultInterpolatedStringHandler.AppendFormatted(oF.Trace[array2[0]]);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cro());
			defaultInterpolatedStringHandler.AppendFormatted(oB.Trace[array2[0]]);
			text27 = defaultInterpolatedStringHandler.ToStringAndClear();
		}
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(57, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CrP());
		TuneOutcome item77;
		defaultInterpolatedStringHandler.AppendFormatted(array2.Length == 1 && item77.Trace.Contains(oF.Trace[array2[0]]));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CRx());
		defaultInterpolatedStringHandler.AppendFormatted(item75.Amd?.PlOpened);
		string text28;
		int num18;
		Chk(text28, (byte)num18 != 0, text26 + text27 + defaultInterpolatedStringHandler.ToStringAndClear());
		spec2 = AmdCard with
		{
			HangAtKhz = 90000,
			AmdFactoryPowerClockCapMhz = 1866f,
			AmdCappedNoiseDriftPctPerStep = 0.6
		};
		tuning = null;
		setup = AmdSetup(volt: false, power: true, powerFatal: false, 3, tuning)with
		{
			FactoryPowerForSweep = true,
			StockTopClockMhz = 1950
		};
		(TuneOutcome Out, TuneCtx Ctx) tuple9 = DriveAmd(spec2, setup, mut);
		item69 = tuple9.Out;
		item70 = tuple9.Ctx;
		text21 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Crp();
		if (item69.Finished && item69.Shipped.Khz == 0)
		{
			amd = item70.Amd;
			if (amd.HasValue && amd.GetValueOrDefault().LastGoodMhz == 0)
			{
				amdCombined = item70.AmdCombined;
				if (amdCombined.HasValue)
				{
					AmdCombinedPhase.Outcome valueOrDefault18 = amdCombined.GetValueOrDefault();
					if (valueOrDefault18.Why == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aSI() && valueOrDefault18.StepsWalked == 0)
					{
						num14 = ((!item69.Trace.Any((string t) => t.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CrD(), StringComparison.Ordinal))) ? 1 : 0);
						goto IL_0cde;
					}
				}
			}
		}
		num14 = 0;
		goto IL_0cde;
		IL_2f59:
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(12, 3);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CrH());
		TuneCtx item78;
		defaultInterpolatedStringHandler.AppendFormatted(item78.Amd?.PlOpened);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
		defaultInterpolatedStringHandler.AppendFormatted(item78.Amd?.PerfPlPct);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Crh());
		TuneOutcome item79;
		defaultInterpolatedStringHandler.AppendFormatted(item79.Trace.Any((string t) => t.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fbY(), StringComparison.Ordinal)));
		string text29;
		int num19;
		Chk(text29, (byte)num19 != 0, defaultInterpolatedStringHandler.ToStringAndClear());
		SimPort.Spec spec3 = AmdCard with
		{
			HangAtKhz = 90000
		};
		tuning = null;
		(TuneOutcome Out, TuneCtx Ctx) tuple10 = DriveAmd(spec3, AmdSetup(volt: true, power: true, powerFatal: false, 3, tuning)with
		{
			FactoryPowerForSweep = true
		}, mut);
		TuneOutcome item80 = tuple10.Out;
		TuneCtx item81 = tuple10.Ctx;
		string text30 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CrI();
		int num20;
		if (!item80.Trace.Any(OpensPower))
		{
			amd = item81.Amd;
			if (amd.HasValue)
			{
				AmdRun.Outcome valueOrDefault19 = amd.GetValueOrDefault();
				if (!valueOrDefault19.PlOpened && valueOrDefault19.PerfPlPct == 0 && !valueOrDefault19.StockPowerBench.HasValue && item80.Trace.Any((string t) => t.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CrD(), StringComparison.Ordinal)))
				{
					num20 = (item80.Trace.Any((string t) => t.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fCA(), StringComparison.Ordinal)) ? 1 : 0);
					goto IL_334d;
				}
			}
		}
		num20 = 0;
		goto IL_334d;
		IL_184f:
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(23, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CRz());
		defaultInterpolatedStringHandler.AppendFormatted(amd3?.UvSoak?.PeakHotC);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CrA());
		defaultInterpolatedStringHandler.AppendFormatted(amd3?.Hot?.Last.PeakHotC);
		Chk(text25, (byte)num17 != 0, defaultInterpolatedStringHandler.ToStringAndClear());
		(TuneOutcome Out, TuneCtx Ctx) tuple11 = DriveAmd(HotAtStockCard with
		{
			HotPerUvMvC = -0.5f
		}, AmdSetup(), mut);
		TuneOutcome item82 = tuple11.Out;
		TuneCtx item83 = tuple11.Ctx;
		string text31 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cra();
		bool item84 = !item82.Finished && item82.Reason == AbortReason.ThermalBrake && item83.StockLimited != null;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(23, 3);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bfe());
		defaultInterpolatedStringHandler.AppendFormatted(item82.Finished);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.em());
		defaultInterpolatedStringHandler.AppendFormatted(item82.Reason);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bff());
		defaultInterpolatedStringHandler.AppendFormatted(item82.Note);
		Chk(text31, item84, defaultInterpolatedStringHandler.ToStringAndClear());
		(TuneOutcome, TuneCtx) tuple12 = DriveAmd(AmdCard, AmdSetup(), mut);
		o = tuple12.Item1;
		item58 = tuple12.Item2;
		amd2 = item58.Amd;
		text11 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CrB();
		if (amd2.HasValue)
		{
			AmdRun.Outcome valueOrDefault20 = amd2.GetValueOrDefault();
			if (valueOrDefault20.UvCapMv == -30 && !valueOrDefault20.LeverDead && valueOrDefault20.UvWhy == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BkV() && valueOrDefault20.PlOpened && valueOrDefault20.PerfPlPct == 0 && valueOrDefault20.LastGoodMhz == 210)
			{
				AmdMaxCoolPhase.Outcome? amdMaxCool = item58.AmdMaxCool;
				if (amdMaxCool.HasValue && amdMaxCool.GetValueOrDefault().Accepted && !item58.AmdClockCool.HasValue && o.Finished && o.Shipped.Khz == 210000)
				{
					BenchObserved? perfObs = amd2.Value.PerfObs;
					if (perfObs.HasValue && perfObs.GetValueOrDefault().Samples == 9)
					{
						perfObs = amd2.Value.UvSoak;
						num4 = ((perfObs.HasValue && perfObs.GetValueOrDefault().Samples == 35) ? 1 : 0);
						goto IL_0fb2;
					}
				}
			}
		}
		num4 = 0;
		goto IL_0fb2;
		IL_0b04:
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(24, 4);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.asY());
		TuneCtx item85;
		defaultInterpolatedStringHandler.AppendFormatted((!(item85.Amd?.Hot).HasValue) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ke() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZU());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bwq());
		defaultInterpolatedStringHandler.AppendFormatted(item85.Amd?.UvWhy);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CRY());
		defaultInterpolatedStringHandler.AppendFormatted(item85.AmdCombined?.LastGoodMhz);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CPj());
		TuneOutcome item86;
		defaultInterpolatedStringHandler.AppendFormatted(item86.Finished);
		string text32;
		int num21;
		Chk(text32, (byte)num21 != 0, defaultInterpolatedStringHandler.ToStringAndClear());
		(TuneOutcome Out, TuneCtx Ctx) tuple13 = DriveAmd(AmdCard, AmdSetup(volt: true, power: true, powerFatal: true), mut);
		item79 = tuple13.Out;
		item78 = tuple13.Ctx;
		text29 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Crg();
		amd = item78.Amd;
		if (amd.HasValue)
		{
			AmdRun.Outcome valueOrDefault21 = amd.GetValueOrDefault();
			if (!valueOrDefault21.PlOpened && valueOrDefault21.PerfPlPct == 0 && !valueOrDefault21.StockPowerBench.HasValue && item79.Finished)
			{
				num19 = ((!item79.Trace.Any((string t) => t.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CYN(), StringComparison.Ordinal) && t.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fbY(), StringComparison.Ordinal))) ? 1 : 0);
				goto IL_2f59;
			}
		}
		num19 = 0;
		goto IL_2f59;
		IL_1bb7:
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(73, 9);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CRQ());
		TuneOutcome item87;
		defaultInterpolatedStringHandler.AppendFormatted(item87.Trace.FirstOrDefault((string t) => t.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eSW(), StringComparison.Ordinal)) ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kw());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CQH());
		TuneCtx item88;
		defaultInterpolatedStringHandler.AppendFormatted(item88.AmdMaxCool?.Accepted);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
		defaultInterpolatedStringHandler.AppendFormatted(item88.AmdMaxCool?.Why);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.asa());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CRs());
		TuneCtx item89;
		defaultInterpolatedStringHandler.AppendFormatted(item89.AmdMaxCool?.Accepted);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
		defaultInterpolatedStringHandler.AppendFormatted(item89.AmdMaxCool?.Why);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CqK());
		defaultInterpolatedStringHandler.AppendFormatted(item89.AmdMaxCool?.AtFactoryVolt);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bwq());
		defaultInterpolatedStringHandler.AppendFormatted(item89.Amd?.UvCapMv);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.asa());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CRT());
		TuneOutcome item90;
		defaultInterpolatedStringHandler.AppendFormatted(item90.Trace.FirstOrDefault((string t) => t.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eSW(), StringComparison.Ordinal)) ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kw());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CRt());
		TuneCtx item91;
		defaultInterpolatedStringHandler.AppendFormatted(AmdResultAssembler.Assemble(item91, AmdIn, mut).Result.AmdMaxCoolCrash);
		string text33;
		int num22;
		Chk(text33, (byte)num22 != 0, defaultInterpolatedStringHandler.ToStringAndClear());
		(TuneOutcome Out, TuneCtx Ctx) tuple14 = DriveAmd(HotAtStockCard, AmdSetup(), mut);
		item61 = tuple14.Out;
		item62 = tuple14.Ctx;
		amd3 = item62.Amd;
		text13 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CRU();
		if (item61.Finished && item62.StockLimited != null && amd3.HasValue)
		{
			AmdRun.Outcome valueOrDefault22 = amd3.GetValueOrDefault();
			if (valueOrDefault22.UvCapMv < 0 && valueOrDefault22.UvWhy == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BkV())
			{
				num6 = ((item61.Reason != AbortReason.ThermalBrake) ? 1 : 0);
				goto IL_06f8;
			}
		}
		num6 = 0;
		goto IL_06f8;
		IL_2932:
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(91, 5);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CRQ());
		defaultInterpolatedStringHandler.AppendFormatted(item48.Trace.FirstOrDefault((string t) => t.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eSW(), StringComparison.Ordinal)) ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kw());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bAI());
		defaultInterpolatedStringHandler.AppendFormatted(item49.Amd?.UvCapMv);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CRq());
		defaultInterpolatedStringHandler.AppendFormatted(item51.Amd?.UvCapMv);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CqT());
		defaultInterpolatedStringHandler.AppendFormatted(item50.Trace.Any((string t) => t.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eSW(), StringComparison.Ordinal)));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CRR());
		defaultInterpolatedStringHandler.AppendFormatted(item53.Amd?.UvCapMv);
		Chk(text8, (byte)num != 0, defaultInterpolatedStringHandler.ToStringAndClear());
		SimPort.Spec spec4 = AmdCard with
		{
			HangCappedAtUvMv = -30
		};
		(TuneOutcome Out, TuneCtx Ctx) tuple15 = DriveAmd(spec4, AmdSetup(), mut);
		item87 = tuple15.Out;
		item88 = tuple15.Ctx;
		tuning = null;
		(TuneOutcome Out, TuneCtx Ctx) tuple16 = DriveAmd(spec4, AmdSetup(volt: true, power: true, powerFatal: false, 3, tuning)with
		{
			MaxCoolDiedBefore = true,
			MaxCoolDiedUvMv = -30
		}, mut);
		TuneOutcome item92 = tuple16.Out;
		item89 = tuple16.Ctx;
		SimPort.Spec spec5 = AmdCard with
		{
			HangCappedAtUvMv = 0
		};
		tuning = null;
		(TuneOutcome Out, TuneCtx Ctx) tuple17 = DriveAmd(spec5, AmdSetup(volt: true, power: true, powerFatal: false, 3, tuning)with
		{
			MaxCoolDiedBefore = true,
			MaxCoolDiedUvMv = -30
		}, mut);
		item90 = tuple17.Out;
		item91 = tuple17.Ctx;
		text33 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CRr();
		if (item87.Trace.Any((string t) => t.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fbW(), StringComparison.Ordinal)))
		{
			AmdMaxCoolPhase.Outcome? amdMaxCool2 = item88.AmdMaxCool;
			if (amdMaxCool2.HasValue)
			{
				AmdMaxCoolPhase.Outcome valueOrDefault23 = amdMaxCool2.GetValueOrDefault();
				if (!valueOrDefault23.Accepted && valueOrDefault23.Unstable && !item92.Trace.Any((string t) => t.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eSW(), StringComparison.Ordinal)))
				{
					amdMaxCool2 = item89.AmdMaxCool;
					if (amdMaxCool2.HasValue && !amdMaxCool2.GetValueOrDefault().Unstable && item92.Trace.Where((string t) => t.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CYN(), StringComparison.Ordinal) && t.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fbQ(), StringComparison.Ordinal)).All((string t) => t.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fbq(), StringComparison.Ordinal) || t.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fbR(), StringComparison.Ordinal)) && item87.Finished && item92.Finished)
					{
						amd = item89.Amd;
						if (amd.HasValue && amd.GetValueOrDefault().UvCapMv == -30 && AmdResultAssembler.Assemble(item88, AmdIn, mut).Result.AmdMaxCoolCrash == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CRS() && AmdResultAssembler.Assemble(item89, AmdIn, mut).Result.AmdMaxCoolCrash == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX() && item90.Trace.Any((string t) => t.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fbw(), StringComparison.Ordinal)))
						{
							num22 = ((AmdResultAssembler.Assemble(item91, AmdIn, mut).Result.AmdMaxCoolCrash == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oF()) ? 1 : 0);
							goto IL_1bb7;
						}
					}
				}
			}
		}
		num22 = 0;
		goto IL_1bb7;
		IL_334d:
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(46, 7);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cri());
		defaultInterpolatedStringHandler.AppendFormatted(item80.Trace.Count(OpensPower));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CRx());
		defaultInterpolatedStringHandler.AppendFormatted(item81.Amd?.PlOpened);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
		defaultInterpolatedStringHandler.AppendFormatted(item81.Amd?.PerfPlPct);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CrJ());
		defaultInterpolatedStringHandler.AppendFormatted((!(item81.Amd?.StockPowerBench).HasValue) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CrK() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Crj());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Crk());
		defaultInterpolatedStringHandler.AppendFormatted(item81.AmdCombined?.StepsWalked);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BJp());
		defaultInterpolatedStringHandler.AppendFormatted(item81.AmdCombined?.Why);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CpV());
		defaultInterpolatedStringHandler.AppendFormatted(item81.AmdCombined?.GateWhy);
		Chk(text30, (byte)num20 != 0, defaultInterpolatedStringHandler.ToStringAndClear());
		(TuneOutcome Out, TuneCtx Ctx) tuple18 = DriveAmd(spec3, AmdSetup(), mut);
		TuneOutcome item93 = tuple18.Out;
		TuneCtx item94 = tuple18.Ctx;
		string text34 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CrL();
		bool item95 = item93.Trace.Any((string t) => OpensPower(t) && t.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fbY(), StringComparison.Ordinal) && t.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fCa(), StringComparison.Ordinal)) && item93.Trace.Any((string t) => OpensPower(t) && t.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fbY(), StringComparison.Ordinal) && t.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fbP(), StringComparison.Ordinal)) && (item94.Amd?.PlOpened ?? false);
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(21, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cri());
		defaultInterpolatedStringHandler.AppendFormatted(item93.Trace.Count(OpensPower));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CRx());
		defaultInterpolatedStringHandler.AppendFormatted(item94.Amd?.PlOpened);
		Chk(text34, item95, defaultInterpolatedStringHandler.ToStringAndClear());
		SimPort.Spec spec6 = spec3 with
		{
			AmdFactoryPowerClockCapMhz = 1866f,
			AmdCappedNoiseDriftPctPerStep = 0.6
		};
		tuning = null;
		AmdRun.Setup s2 = AmdSetup(volt: true, power: true, powerFatal: false, 3, tuning)with
		{
			FactoryPowerForSweep = true,
			StockTopClockMhz = 1950
		};
		tuning = null;
		tuple12 = DriveAmd(spec6, AmdSetup(volt: true, power: true, powerFatal: true, 3, tuning)with
		{
			FactoryPowerForSweep = true,
			StockTopClockMhz = 1950
		}, mut);
		oF = tuple12.Item1;
		item75 = tuple12.Item2;
		tuple12 = DriveAmd(spec6, s2, mut);
		oB = tuple12.Item1;
		item76 = tuple12.Item2;
		item77 = DriveAmd(spec6, AmdSetup(volt: true, power: true, powerFatal: true), mut).Out;
		array2 = ((oF.Trace.Count == oB.Trace.Count) ? (from i in Enumerable.Range(0, oF.Trace.Count)
			where oF.Trace[i] != oB.Trace[i]
			select i).ToArray() : Array.Empty<int>());
		amdCombined = item75.AmdCombined;
		int num23;
		if (amdCombined.HasValue && amdCombined.GetValueOrDefault().Why == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aSI())
		{
			amdCombined = item76.AmdCombined;
			num23 = ((amdCombined.HasValue && amdCombined.GetValueOrDefault().Why == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aSI()) ? 1 : 0);
		}
		else
		{
			num23 = 0;
		}
		bool num24 = (byte)num23 != 0;
		text28 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Crl();
		if (num24 && array2.Length == 1 && oF.Trace[array2[0]].StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CrM(), StringComparison.Ordinal) && oB.Trace[array2[0]].StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CrM(), StringComparison.Ordinal) && item77.Trace.Contains(oF.Trace[array2[0]]) && !item77.Trace.Contains(oB.Trace[array2[0]]))
		{
			amd = item75.Amd;
			if (amd.HasValue && !amd.GetValueOrDefault().PlOpened)
			{
				num18 = ((!oF.Trace.Any(OpensPower)) ? 1 : 0);
				goto IL_03e2;
			}
		}
		num18 = 0;
		goto IL_03e2;
		IL_0863:
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(24, 6);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.asz());
		defaultInterpolatedStringHandler.AppendFormatted(item60.Amd?.UvCapMv);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
		defaultInterpolatedStringHandler.AppendFormatted(item60.Amd?.UvWhy);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Brd());
		defaultInterpolatedStringHandler.AppendFormatted(item60.Amd?.LeverDead);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aze());
		defaultInterpolatedStringHandler.AppendFormatted(item60.AmdUv?.Why);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Crf());
		defaultInterpolatedStringHandler.AppendFormatted(item60.AmdClockCool?.Accepted);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CQH());
		defaultInterpolatedStringHandler.AppendFormatted((!item60.AmdMaxCool.HasValue) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ke() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZU());
		Chk(text12, (byte)num5 != 0, defaultInterpolatedStringHandler.ToStringAndClear());
		(TuneOutcome Out, TuneCtx Ctx) tuple19 = DriveAmd(AmdCard, AmdSetup(volt: false), mut);
		item86 = tuple19.Out;
		item85 = tuple19.Ctx;
		text32 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CrG();
		amd = item85.Amd;
		if (amd.HasValue)
		{
			AmdRun.Outcome valueOrDefault24 = amd.GetValueOrDefault();
			if (!valueOrDefault24.Hot.HasValue && valueOrDefault24.UvCapMv == 0 && valueOrDefault24.UvWhy == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kw() && !item85.AmdUv.HasValue && !item85.AmdMaxCool.HasValue && !item85.AmdClockCool.HasValue)
			{
				amdCombined = item85.AmdCombined;
				if (amdCombined.HasValue && amdCombined.GetValueOrDefault().LastGoodMhz > 0)
				{
					num21 = (item86.Finished ? 1 : 0);
					goto IL_0b04;
				}
			}
		}
		num21 = 0;
		goto IL_0b04;
		IL_0216:
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(8, 3);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.asz());
		defaultInterpolatedStringHandler.AppendFormatted(item67.Amd?.UvCapMv);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
		defaultInterpolatedStringHandler.AppendFormatted(item67.Amd?.UvWhy);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CQH());
		defaultInterpolatedStringHandler.AppendFormatted(item67.AmdMaxCool?.Accepted);
		Chk(text18, (byte)num11 != 0, defaultInterpolatedStringHandler.ToStringAndClear());
		item73 = DriveAmd(AmdCard with
		{
			AmdUvSoakUnstableAtMv = -15
		}, AmdSetup(), mut).Ctx;
		text23 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CrU();
		amd = item73.Amd;
		if (amd.HasValue)
		{
			AmdRun.Outcome valueOrDefault25 = amd.GetValueOrDefault();
			if (valueOrDefault25.UvCapMv == 0 && valueOrDefault25.UvWhy == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BoQ() && !valueOrDefault25.LeverDead && !item73.AmdMaxCool.HasValue && !item73.AmdClockCool.HasValue)
			{
				amdCombined = item73.AmdCombined;
				num16 = ((amdCombined.HasValue && amdCombined.GetValueOrDefault().LastGoodMhz > 0) ? 1 : 0);
				goto IL_2024;
			}
		}
		num16 = 0;
		goto IL_2024;
		IL_3180:
		Chk(text22, (byte)num15 != 0, ShowSweep(item71, item72));
		(TuneOutcome Out, TuneCtx Ctx) tuple20 = DriveAmd(spec2, AmdSetup(volt: false), mut);
		item63 = tuple20.Out;
		item64 = tuple20.Ctx;
		text16 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CrR();
		if (item63.Finished)
		{
			amd = item64.Amd;
			if (amd.HasValue)
			{
				AmdRun.Outcome valueOrDefault26 = amd.GetValueOrDefault();
				if (valueOrDefault26.PlOpened && valueOrDefault26.LastGoodMhz > 0)
				{
					amdCombined = item64.AmdCombined;
					num9 = ((amdCombined.HasValue && amdCombined.GetValueOrDefault().BestMhz == 60) ? 1 : 0);
					goto IL_2856;
				}
			}
		}
		num9 = 0;
		goto IL_2856;
		IL_21f4:
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(4, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.asz());
		defaultInterpolatedStringHandler.AppendFormatted(item68.Amd?.UvCapMv);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
		defaultInterpolatedStringHandler.AppendFormatted(item68.Amd?.UvWhy);
		Chk(text20, (byte)num13 != 0, defaultInterpolatedStringHandler.ToStringAndClear());
		EngineTuning value = EngineTuning.Builtin with
		{
			Gate = EngineTuning.Builtin.Gate with
			{
				LightSeconds = 0
			}
		};
		SimPort simPort2 = new SimPort(AmdCard with
		{
			AmdUvLightDiesAtMv = -30
		});
		TuneCtx tuneCtx2 = new TuneCtx();
		TuneOutcome tuneOutcome4 = TunePump.Drive(tuneCtx2, AmdRun.Run(tuneCtx2, AmdSetup(volt: true, power: true, powerFatal: false, 3, value), mut), new LiveCardSink(simPort2, writesToRealSettings: false, null, value));
		string text35 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CrW();
		bool item96 = !tuneOutcome4.Finished && tuneOutcome4.Reason == AbortReason.MeasurementUnavailable && !tuneCtx2.Amd.HasValue && simPort2.Lights == 0;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(35, 3);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Crw());
		defaultInterpolatedStringHandler.AppendFormatted(tuneCtx2.Amd?.UvCapMv);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
		defaultInterpolatedStringHandler.AppendFormatted(tuneCtx2.Amd?.UvWhy);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CrV());
		defaultInterpolatedStringHandler.AppendFormatted(simPort2.Lights);
		Chk(text35, item96, defaultInterpolatedStringHandler.ToStringAndClear());
		SimPort simPort3 = new SimPort(AmdCard);
		TuneCtx ctx = new TuneCtx();
		TunePump.Drive(ctx, AmdRun.Run(ctx, AmdSetup(volt: false), mut), new LiveCardSink(simPort3));
		string text36 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CrX();
		bool item97 = simPort3.Lights == 0;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(68, 1);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Crx());
		defaultInterpolatedStringHandler.AppendFormatted(simPort3.Lights);
		Chk(text36, item97, defaultInterpolatedStringHandler.ToStringAndClear());
		string text37 = Path.Combine(Path.GetTempPath(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CpH());
		Directory.CreateDirectory(text37);
		string path = Path.Combine(text37, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CrY());
		if (File.Exists(path))
		{
			File.Delete(path);
		}
		TuneCtx tuneCtx3 = new TuneCtx();
		AmdRun.Setup setup2 = AmdSetup();
		TuneOutcome tuneOutcome5;
		using (RunJournal runJournal = RunJournal.OpenAtPath(path))
		{
			EngineJournal.WriteSetup(runJournal, setup2);
			tuneOutcome5 = TunePump.Drive(tuneCtx3, AmdRun.Run(tuneCtx3, setup2, mut), new LiveCardSink(new JournallingPort(new SimPort(AmdCard), runJournal)));
			EngineJournal.WriteOutcome(runJournal, tuneCtx3, tuneOutcome5);
		}
		JournalPort journalPort = JournalPort.FromLines(File.ReadLines(path));
		TuneCtx tuneCtx4 = new TuneCtx();
		TuneOutcome b = TunePump.Drive(tuneCtx4, AmdRun.Run(tuneCtx4, setup2, mut), new LiveCardSink(journalPort));
		Comparison.Report report = Comparison.CompareDecisions(tuneOutcome5, b);
		string text38 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cry();
		bool item98 = report.Fail == 0 && journalPort.RanOutOfTape == 0 && journalPort.Divergences.Count == 0 && tuneCtx4.Amd?.UvCapMv == tuneCtx3.Amd?.UvCapMv && tuneCtx4.Amd?.LastGoodMhz == tuneCtx3.Amd?.LastGoodMhz && tuneCtx4.AmdMaxCool?.Accepted == tuneCtx3.AmdMaxCool?.Accepted;
		string line = report.Line;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(13, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CpJ());
		defaultInterpolatedStringHandler.AppendFormatted(journalPort.RanOutOfTape);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cpj());
		defaultInterpolatedStringHandler.AppendFormatted((journalPort.Divergences.Count > 0) ? journalPort.Divergences[0] : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kw());
		Chk(text38, item98, line + defaultInterpolatedStringHandler.ToStringAndClear());
		string[] array3 = File.ReadAllLines(path);
		string text39 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CrZ();
		int num25 = ((EngineJournal.IsEngineRun(array3) && EngineJournal.TryReadSetupAmd(array3) == setup2 && !EngineJournal.TryReadSetup(array3).HasValue) ? 1 : 0);
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(8, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Crz());
		defaultInterpolatedStringHandler.AppendFormatted(EngineJournal.TryReadSetupAmd(array3).HasValue);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CSA());
		defaultInterpolatedStringHandler.AppendFormatted(EngineJournal.TryReadSetup(array3).HasValue);
		Chk(text39, (byte)num25 != 0, defaultInterpolatedStringHandler.ToStringAndClear());
		EngineJournal.Verdict verdict = EngineJournal.SelfCheck(array3);
		Chk(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CSa(), verdict.Agrees, verdict.Line);
		List<string> list = new List<string>();
		bool flag2 = false;
		string[] array4 = array3;
		foreach (string text40 in array4)
		{
			if (!flag2 && text40.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CSB(), StringComparison.Ordinal))
			{
				flag2 = true;
				list.Add(text40.Replace(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CSb(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CSC()));
			}
			else
			{
				list.Add(text40);
			}
		}
		EngineJournal.Verdict verdict2 = EngineJournal.SelfCheck(list);
		Chk(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CSc(), flag2 && !verdict2.Agrees && !verdict2.Interrupted, flag2 ? verdict2.Line : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CSD());
		List<string> list2 = new List<string>();
		bool flag3 = false;
		array4 = array3;
		foreach (string text41 in array4)
		{
			if (!flag3 && text41.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CSd(), StringComparison.Ordinal))
			{
				flag3 = true;
				list2.Add(text41.Replace(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CSE(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CSe()).Replace(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CSF(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CSf()));
			}
			else
			{
				list2.Add(text41);
			}
		}
		EngineJournal.Verdict verdict3 = EngineJournal.SelfCheck(list2);
		Chk(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CSG(), flag3 && !verdict3.Agrees && verdict3.Line.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bmO(), StringComparison.Ordinal), flag3 ? verdict3.Line : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CSg());
		List<string> list3 = new List<string>();
		bool flag4 = false;
		array4 = array3;
		foreach (string text42 in array4)
		{
			if (!flag4 && text42.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CSd(), StringComparison.Ordinal))
			{
				flag4 = true;
				list3.Add(text42.Replace(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CSH(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CSh()).Replace(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CSI(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CSi()).Replace(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CSJ(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CSj())
					.Replace(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CSK(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CSk()));
			}
			else
			{
				list3.Add(text42);
			}
		}
		EngineJournal.Verdict verdict4 = EngineJournal.SelfCheck(list3);
		string text43 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CSL();
		bool item99 = flag4 && verdict4.Interrupted && !verdict4.Agrees && verdict4.Line.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CSl(), StringComparison.Ordinal);
		string item100;
		if (!flag4)
		{
			item100 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CSg();
		}
		else
		{
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(18, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CSM());
			defaultInterpolatedStringHandler.AppendFormatted(verdict4.Interrupted);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ds());
			defaultInterpolatedStringHandler.AppendFormatted(verdict4.Line);
			item100 = defaultInterpolatedStringHandler.ToStringAndClear();
		}
		Chk(text43, item99, item100);
		return r;
		void Chk(string text7, bool item46, string item47)
		{
			r.Add((_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CYm() + text7, item46, item47));
		}
		static bool OpensPower(string t)
		{
			if (t.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CYN(), StringComparison.Ordinal) || t.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CYn(), StringComparison.Ordinal))
			{
				return t.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CYO(), StringComparison.Ordinal);
			}
			return false;
		}
		static string ShowSweep(TuneOutcome tuneOutcome3, TuneCtx c)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(57, 8);
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CYo());
			defaultInterpolatedStringHandler2.AppendFormatted(tuneOutcome3.Shipped.Khz / 1000);
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CYP());
			defaultInterpolatedStringHandler2.AppendFormatted(c.Amd?.LastGoodMhz);
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CRx());
			defaultInterpolatedStringHandler2.AppendFormatted(c.Amd?.PlOpened);
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BJp());
			defaultInterpolatedStringHandler2.AppendFormatted(c.AmdCombined?.Why);
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CQm());
			defaultInterpolatedStringHandler2.AppendFormatted(c.AmdCombined?.StepsWalked);
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.COv());
			defaultInterpolatedStringHandler2.AppendFormatted(c.AmdCombined?.BestMhz);
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CpV());
			defaultInterpolatedStringHandler2.AppendFormatted(c.AmdCombined?.GateWhy);
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CPj());
			defaultInterpolatedStringHandler2.AppendFormatted(tuneOutcome3.Finished);
			return defaultInterpolatedStringHandler2.ToStringAndClear();
		}
	}

	private static List<(string Check, bool Ok, string Detail)> AssertAmdPairedInRun(TuneEngine.Mutation mut)
	{
		List<(string, bool, string)> result = new List<(string, bool, string)>();
		SimPort.Spec spec = Rdna4 with
		{
			AmdUvInverted = false,
			PowerLimited = false
		};
		TuneOutcome item = DriveAmd(spec, AmdSetup(), mut).Out;
		bool ok2 = item.Trace.Any((string t) => t.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bOE(), StringComparison.Ordinal));
		Chk(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CSm(), ok2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CSN() + string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.asa(), item.Trace.Where((string t) => t.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eQc(), StringComparison.Ordinal))));
		AmdUvPhase.Outcome? amdUv = DriveAmd(spec, AmdSetup(), mut).Ctx.AmdUv;
		string n2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CSn();
		int num;
		if (amdUv.HasValue)
		{
			AmdUvPhase.Outcome valueOrDefault = amdUv.GetValueOrDefault();
			if (valueOrDefault.BoughtClock && !valueOrDefault.LeverDead)
			{
				num = ((valueOrDefault.CapMv < 0) ? 1 : 0);
				goto IL_144a;
			}
		}
		num = 0;
		goto IL_144a;
		IL_06f3:
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(20, 4);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CRw());
		AmdPairedPhase.Outcome? amdPaired;
		defaultInterpolatedStringHandler.AppendFormatted(amdPaired?.Accepted);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
		defaultInterpolatedStringHandler.AppendFormatted(amdPaired?.PinKind);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CsL());
		(TuneOutcome, TuneCtx) item2;
		defaultInterpolatedStringHandler.AppendFormatted(item2.Item2.AmdPowerCool?.Accepted);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
		defaultInterpolatedStringHandler.AppendFormatted(item2.Item2.AmdPowerCool?.Why);
		string n3;
		int num2;
		Chk(n3, (byte)num2 != 0, defaultInterpolatedStringHandler.ToStringAndClear());
		GpuTuneService.NoiseFloor noiseFloor = new GpuTuneService.NoiseFloor(0.085, 0.886, 0.886, 4.43, 1.0, 1.0, 1.0, Measured: true, Pinned: true, 20);
		SimPort.Spec spec2;
		SimPort.Spec spec3 = spec2 with
		{
			AmdMvReadSkewMv = 10
		};
		GpuTuneService.NoiseFloor noise = noiseFloor;
		(TuneOutcome, TuneCtx) tuple = DriveAmd(spec3, AmdSetup(volt: true, power: true, powerFatal: false, 3, null, -30, -1000, noise), mut);
		AmdRun.Outcome value = tuple.Item2.Amd.Value;
		TuneResult result2 = AmdResultAssembler.Assemble(tuple.Item2, AmdIn, mut).Result;
		string n4 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Csl();
		AmdUvPhase.Outcome? amdUv2 = tuple.Item2.AmdUv;
		int num3;
		if (amdUv2.HasValue && amdUv2.GetValueOrDefault().BoughtClock && value.UvWhy == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BkV() && value.UvCapMv < 0)
		{
			AmdPairedPhase.Outcome? amdPaired2 = tuple.Item2.AmdPaired;
			if (amdPaired2.HasValue)
			{
				AmdPairedPhase.Outcome valueOrDefault2 = amdPaired2.GetValueOrDefault();
				if (valueOrDefault2.Accepted && valueOrDefault2.PinKind == AmdPairedPhase.Pin.Power && result2.AmdCoolPowerPct < 0)
				{
					num3 = (result2.PowerEffW.HasValue ? 1 : 0);
					goto IL_0c2c;
				}
			}
		}
		num3 = 0;
		goto IL_0c2c;
		IL_1b5b:
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(53, 10);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CRw());
		defaultInterpolatedStringHandler.AppendFormatted(amdPaired?.Accepted);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
		defaultInterpolatedStringHandler.AppendFormatted(amdPaired?.PinKind);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
		defaultInterpolatedStringHandler.AppendFormatted(amdPaired?.UvMv);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZG());
		defaultInterpolatedStringHandler.AppendFormatted(amdPaired?.PowerW, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CSz());
		defaultInterpolatedStringHandler.AppendFormatted(item2.Item2.Amd?.UvCapMv);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CsA());
		int num4;
		defaultInterpolatedStringHandler.AppendFormatted(num4);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Csa());
		int num5;
		defaultInterpolatedStringHandler.AppendFormatted(num5);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cpb());
		defaultInterpolatedStringHandler.AppendFormatted(item2.Item2.AmdMaxCool?.Accepted);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
		defaultInterpolatedStringHandler.AppendFormatted(item2.Item2.AmdMaxCool?.PowerW, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bny());
		defaultInterpolatedStringHandler.AppendFormatted(item2.Item2.AmdMaxCool?.Why);
		string n5;
		int num6;
		Chk(n5, (byte)num6 != 0, defaultInterpolatedStringHandler.ToStringAndClear());
		TuneCtx item3 = DriveAmd(AmdCard with
		{
			AmdUvInverted = true
		}, AmdSetup(), mut).Ctx;
		item3.AmdClockCool = null;
		item3.AmdMaxCool = null;
		item3.AmdPaired = new AmdPairedPhase.Outcome(Accepted: true, AmdPairedPhase.Pin.Power, 0, -10, -75, 100.7, 49f, 244f, 909f, 77f, 70f, 2915f, 5630.0, Unstable: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BkU());
		item3.AmdPowerCool = new AmdPowerCoolPhase.Outcome(Accepted: true, -30, 96.5, 48f, 213f, 850f, 74f, 70f, 5400.0, Unstable: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BkU());
		TuneResult result3 = AmdResultAssembler.Assemble(item3, AmdIn, mut).Result;
		AmdResultAssembler.CoolSlot coolSlot = AmdResultAssembler.CoolOwner(item3.AmdClockCool, item3.AmdPaired, item3.AmdPowerCool);
		string n6 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CsB();
		bool ok3 = coolSlot == AmdResultAssembler.CoolSlot.Power && result3.PowerEffW.GetValueOrDefault() == 213f && result3.TempEffC.GetValueOrDefault() == 48f && result3.AmdCoolPowerPct.GetValueOrDefault() == -30 && result3.AmdCoolUvMv == 0;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(20, 5);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bnj());
		defaultInterpolatedStringHandler.AppendFormatted(coolSlot);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.asx());
		defaultInterpolatedStringHandler.AppendFormatted(result3.PowerEffW);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Csb());
		defaultInterpolatedStringHandler.AppendFormatted(result3.TempEffC);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CRx());
		defaultInterpolatedStringHandler.AppendFormatted(result3.AmdCoolPowerPct);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bwq());
		defaultInterpolatedStringHandler.AppendFormatted(result3.AmdCoolUvMv);
		Chk(n6, ok3, defaultInterpolatedStringHandler.ToStringAndClear());
		AmdPowerCoolPhase.Outcome? amdPowerCool = item3.AmdPowerCool;
		item3.AmdPowerCool = amdPowerCool.Value with
		{
			PowerW = 250f
		};
		TuneResult result4 = AmdResultAssembler.Assemble(item3, AmdIn, mut).Result;
		AmdResultAssembler.CoolSlot coolSlot2 = AmdResultAssembler.CoolOwner(item3.AmdClockCool, item3.AmdPaired, item3.AmdPowerCool);
		string n7 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CsC();
		bool ok4 = coolSlot2 == AmdResultAssembler.CoolSlot.Paired && result4.PowerEffW.GetValueOrDefault() == 244f && result4.TempEffC.GetValueOrDefault() == 49f && result4.AmdCoolPowerPct.GetValueOrDefault() == -10 && result4.AmdCoolUvMv.GetValueOrDefault() == -75;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(20, 5);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bnj());
		defaultInterpolatedStringHandler.AppendFormatted(coolSlot2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.asx());
		defaultInterpolatedStringHandler.AppendFormatted(result4.PowerEffW);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Csb());
		defaultInterpolatedStringHandler.AppendFormatted(result4.TempEffC);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CRx());
		defaultInterpolatedStringHandler.AppendFormatted(result4.AmdCoolPowerPct);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bwq());
		defaultInterpolatedStringHandler.AppendFormatted(result4.AmdCoolUvMv);
		Chk(n7, ok4, defaultInterpolatedStringHandler.ToStringAndClear());
		TuneCtx item4 = DriveAmd(AmdCard with
		{
			AmdUvInverted = true
		}, AmdSetup(), mut).Ctx;
		item4.AmdMaxCool = null;
		item4.AmdPaired = null;
		AmdClockCoolPhase.Outcome? amdClockCool = item4.AmdClockCool;
		float valueOrDefault3 = (amdClockCool?.PowerW).GetValueOrDefault();
		item4.AmdPowerCool = PcAt(valueOrDefault3 - 17f);
		TuneResult result5 = AmdResultAssembler.Assemble(item4, AmdIn, mut).Result;
		AmdResultAssembler.CoolSlot coolSlot3 = AmdResultAssembler.CoolOwner(item4.AmdClockCool, item4.AmdPaired, item4.AmdPowerCool);
		string n8 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Csc();
		bool ok5 = amdClockCool.HasValue && amdClockCool.GetValueOrDefault().Accepted && coolSlot3 == AmdResultAssembler.CoolSlot.Power && result5.PowerEffW == valueOrDefault3 - 17f && result5.AmdCoolPowerPct.GetValueOrDefault() == -15 && result5.AmdCoolDeltaMhz == 0 && result5.AmdCoolUvMv == 0;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(25, 6);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CsD());
		defaultInterpolatedStringHandler.AppendFormatted(amdClockCool?.Accepted);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
		defaultInterpolatedStringHandler.AppendFormatted(valueOrDefault3, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Csd());
		defaultInterpolatedStringHandler.AppendFormatted(coolSlot3);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.asx());
		defaultInterpolatedStringHandler.AppendFormatted(result5.PowerEffW, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CRx());
		defaultInterpolatedStringHandler.AppendFormatted(result5.AmdCoolPowerPct);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CRY());
		defaultInterpolatedStringHandler.AppendFormatted(result5.AmdCoolDeltaMhz);
		Chk(n8, ok5, defaultInterpolatedStringHandler.ToStringAndClear());
		item4.AmdPowerCool = PcAt(valueOrDefault3 + 17f);
		TuneResult result6 = AmdResultAssembler.Assemble(item4, AmdIn, mut).Result;
		AmdResultAssembler.CoolSlot coolSlot4 = AmdResultAssembler.CoolOwner(item4.AmdClockCool, item4.AmdPaired, item4.AmdPowerCool);
		string n9 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CsE();
		int num7;
		if (amdClockCool.HasValue)
		{
			AmdClockCoolPhase.Outcome valueOrDefault4 = amdClockCool.GetValueOrDefault();
			if (valueOrDefault4.Accepted && coolSlot4 == AmdResultAssembler.CoolSlot.Clock && result6.PowerEffW == valueOrDefault4.PowerW && result6.AmdCoolDeltaMhz == valueOrDefault4.DeltaMhz)
			{
				num7 = ((result6.AmdCoolPowerPct == 0) ? 1 : 0);
				goto IL_2501;
			}
		}
		num7 = 0;
		goto IL_2501;
		IL_0322:
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(63, 12);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CRw());
		AmdPairedPhase.Outcome? amdPaired3;
		defaultInterpolatedStringHandler.AppendFormatted(amdPaired3?.Accepted);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
		defaultInterpolatedStringHandler.AppendFormatted(amdPaired3?.PinKind);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
		defaultInterpolatedStringHandler.AppendFormatted(amdPaired3?.PowerW, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bny());
		defaultInterpolatedStringHandler.AppendFormatted(amdPaired3?.TempC, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CSs());
		defaultInterpolatedStringHandler.AppendFormatted(amdPaired3?.UvMv);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BJp());
		defaultInterpolatedStringHandler.AppendFormatted(amdPaired3?.Why);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CST());
		TuneResult result7;
		defaultInterpolatedStringHandler.AppendFormatted(result7.PowerEffW, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bny());
		defaultInterpolatedStringHandler.AppendFormatted(result7.TempEffC, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CSt());
		defaultInterpolatedStringHandler.AppendFormatted(result7.AmdCoolUvMv);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CSU());
		defaultInterpolatedStringHandler.AppendFormatted(result7.AmdCoolPowerPct);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CSu());
		AmdRun.Outcome amdP;
		defaultInterpolatedStringHandler.AppendFormatted(amdP.UvSoak?.Watt, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bny());
		defaultInterpolatedStringHandler.AppendFormatted(amdP.UvSoak?.EdgeC, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZg());
		string n10;
		int num8;
		Chk(n10, (byte)num8 != 0, defaultInterpolatedStringHandler.ToStringAndClear());
		(TuneOutcome, TuneCtx) item5 = DriveAmd(spec2, AmdSetup(volt: true, power: true, powerFatal: false, 3, null, 0), mut);
		TuneResult result8 = AmdResultAssembler.Assemble(item5.Item2, AmdIn, mut).Result;
		string n11 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CSV();
		amdUv2 = item5.Item2.AmdUv;
		int num9;
		if (amdUv2.HasValue && amdUv2.GetValueOrDefault().BoughtClock)
		{
			AmdPairedPhase.Outcome? amdPaired4 = item5.Item2.AmdPaired;
			if (amdPaired4.HasValue && !amdPaired4.GetValueOrDefault().Accepted && result8.AmdPerfWithUv.GetValueOrDefault() && result8.AmdUvDeltaMv < 0 && !result8.TempEffC.HasValue && !result8.PowerEffW.HasValue)
			{
				num9 = ((result8.AmdUvGainPct == 0.0) ? 1 : 0);
				goto IL_09a5;
			}
		}
		num9 = 0;
		goto IL_09a5;
		IL_185f:
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(41, 5);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CQI());
		defaultInterpolatedStringHandler.AppendFormatted(amdP.UvCapMv);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CSR());
		defaultInterpolatedStringHandler.AppendFormatted(amdPaired3?.UvMv);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CRJ());
		defaultInterpolatedStringHandler.AppendFormatted(string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG(), amdPaired3?.Curve?.Select((AmdPairedPhase.Point pt) => pt.UvMv) ?? Array.Empty<int>()));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CSr());
		defaultInterpolatedStringHandler.AppendFormatted(AmdSetup().UvFloorMv);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BJp());
		defaultInterpolatedStringHandler.AppendFormatted(amdPaired3?.Why);
		object n12;
		int num10;
		Chk((string)n12, (byte)num10 != 0, defaultInterpolatedStringHandler.ToStringAndClear());
		(TuneOutcome, TuneCtx) item6;
		result7 = AmdResultAssembler.Assemble(item6.Item2, AmdIn, mut).Result;
		n10 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CSS();
		if (amdPaired3.HasValue)
		{
			AmdPairedPhase.Outcome valueOrDefault5 = amdPaired3.GetValueOrDefault();
			if (valueOrDefault5.Accepted && valueOrDefault5.PinKind == AmdPairedPhase.Pin.Power && result7.PowerEffW == valueOrDefault5.PowerW && result7.TempEffC == valueOrDefault5.TempC && result7.AmdCoolUvMv == valueOrDefault5.UvMv && result7.AmdCoolPowerPct == valueOrDefault5.PinPowerPct)
			{
				BenchObserved? uvSoak = amdP.UvSoak;
				if (uvSoak.HasValue)
				{
					BenchObserved valueOrDefault6 = uvSoak.GetValueOrDefault();
					num8 = ((result7.PowerEffW != valueOrDefault6.Watt || result7.TempEffC != valueOrDefault6.EdgeC) ? 1 : 0);
					goto IL_0322;
				}
			}
		}
		num8 = 0;
		goto IL_0322;
		IL_0c23:
		bool flag;
		bool flag2 = flag;
		goto IL_0ea0;
		IL_0149:
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(19, 3);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CSO());
		(TuneOutcome, TuneCtx) tuple2;
		defaultInterpolatedStringHandler.AppendFormatted(tuple2.Item2.AmdUv?.BoughtClock);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CsM());
		defaultInterpolatedStringHandler.AppendFormatted(tuple2.Item2.Amd?.UvWhy);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bAI());
		defaultInterpolatedStringHandler.AppendFormatted(tuple2.Item2.Amd?.UvCapMv);
		string n13;
		int num11;
		Chk(n13, (byte)num11 != 0, defaultInterpolatedStringHandler.ToStringAndClear());
		SimPort.Spec spec4 = AmdCard with
		{
			MvFloorMv = ScanCard.StockMv
		};
		EngineTuning? tuning = null;
		(TuneOutcome, TuneCtx) tuple3 = DriveAmd(spec4, AmdSetup(volt: true, power: true, powerFatal: false, 3, tuning)with
		{
			VoltLeverIsOffset = true
		}, mut);
		amdUv2 = tuple3.Item2.AmdUv;
		flag2 = amdUv2.HasValue && !amdUv2.GetValueOrDefault().BoughtClock;
		AmdRun.Outcome? amd;
		if (flag2)
		{
			amd = tuple3.Item2.Amd;
			if (amd.HasValue)
			{
				AmdRun.Outcome valueOrDefault7 = amd.GetValueOrDefault();
				string uvWhy = valueOrDefault7.UvWhy;
				if ((uvWhy == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BkV() || uvWhy == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Crt()) && valueOrDefault7.UvCapMv < 0)
				{
					flag = true;
					goto IL_0c23;
				}
			}
			flag = false;
			goto IL_0c23;
		}
		goto IL_0ea0;
		IL_0c2c:
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(43, 8);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CSO());
		defaultInterpolatedStringHandler.AppendFormatted(tuple.Item2.AmdUv?.BoughtClock);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CsM());
		defaultInterpolatedStringHandler.AppendFormatted(value.UvWhy);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bAI());
		defaultInterpolatedStringHandler.AppendFormatted(value.UvCapMv);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CSv());
		defaultInterpolatedStringHandler.AppendFormatted(tuple.Item2.AmdPaired?.Accepted);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
		defaultInterpolatedStringHandler.AppendFormatted(tuple.Item2.AmdPaired?.PinKind);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
		defaultInterpolatedStringHandler.AppendFormatted(tuple.Item2.AmdPaired?.Why);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CSU());
		defaultInterpolatedStringHandler.AppendFormatted(result2.AmdCoolPowerPct);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Csm());
		defaultInterpolatedStringHandler.AppendFormatted(result2.PowerEffW, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
		Chk(n4, (byte)num3 != 0, defaultInterpolatedStringHandler.ToStringAndClear());
		tuple2 = DriveAmd(AmdCard with
		{
			MvFloorMv = ScanCard.StockMv
		}, AmdSetup(), mut);
		n13 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CsN();
		amdUv2 = tuple2.Item2.AmdUv;
		if (amdUv2.HasValue && !amdUv2.GetValueOrDefault().BoughtClock)
		{
			amd = tuple2.Item2.Amd;
			if (amd.HasValue)
			{
				AmdRun.Outcome valueOrDefault8 = amd.GetValueOrDefault();
				if (valueOrDefault8.UvWhy == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bop())
				{
					num11 = ((valueOrDefault8.UvCapMv == 0) ? 1 : 0);
					goto IL_0149;
				}
			}
			num11 = 0;
		}
		else
		{
			num11 = 0;
		}
		goto IL_0149;
		IL_0ea0:
		string n14 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Csn();
		bool ok6 = flag2;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(19, 3);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CSO());
		defaultInterpolatedStringHandler.AppendFormatted(tuple3.Item2.AmdUv?.BoughtClock);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CsM());
		defaultInterpolatedStringHandler.AppendFormatted(tuple3.Item2.Amd?.UvWhy);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bAI());
		defaultInterpolatedStringHandler.AppendFormatted(tuple3.Item2.Amd?.UvCapMv);
		Chk(n14, ok6, defaultInterpolatedStringHandler.ToStringAndClear());
		return result;
		IL_144a:
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(18, 3);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CSO());
		defaultInterpolatedStringHandler.AppendFormatted(amdUv?.BoughtClock);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Brd());
		defaultInterpolatedStringHandler.AppendFormatted(amdUv?.LeverDead);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bAI());
		defaultInterpolatedStringHandler.AppendFormatted(amdUv?.CapMv);
		Chk(n2, (byte)num != 0, defaultInterpolatedStringHandler.ToStringAndClear());
		int lastGoodMv = amdUv.Value.LastGoodMv;
		int item7 = GpuTuneService.AmdUvCapFor(lastGoodMv, mechanismFloor: false, AmdSetup().UvStepMv, 1).CapMv;
		int item8 = GpuTuneService.AmdUvCapFor(lastGoodMv, mechanismFloor: false, AmdSetup().UvStepMv, 3).CapMv;
		string n15 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CSo();
		bool ok7 = amdUv.Value.CapMv == item7 && item7 != item8;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(22, 4);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CQI());
		defaultInterpolatedStringHandler.AppendFormatted(amdUv.Value.CapMv);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bfu());
		defaultInterpolatedStringHandler.AppendFormatted(item7);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CSP());
		defaultInterpolatedStringHandler.AppendFormatted(item8);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.COW());
		defaultInterpolatedStringHandler.AppendFormatted(lastGoodMv);
		Chk(n15, ok7, defaultInterpolatedStringHandler.ToStringAndClear());
		TuneResult result9 = AmdResultAssembler.Assemble(DriveAmd(spec, AmdSetup(), mut).Ctx, AmdIn, mut).Result;
		string n16 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CSp();
		bool ok8 = result9.AmdUvBoughtClock.GetValueOrDefault() && result9.AmdUvDeltaMv < 0 && result9.AmdPerfWithUv.GetValueOrDefault();
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(23, 3);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CSO());
		defaultInterpolatedStringHandler.AppendFormatted(result9.AmdUvBoughtClock);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bwq());
		defaultInterpolatedStringHandler.AppendFormatted(result9.AmdUvDeltaMv);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CSQ());
		defaultInterpolatedStringHandler.AppendFormatted(result9.AmdPerfWithUv);
		Chk(n16, ok8, defaultInterpolatedStringHandler.ToStringAndClear());
		spec2 = spec with
		{
			AmdBoostCeilingMhz = 3200
		};
		item6 = DriveAmd(spec2, AmdSetup(), mut);
		amdP = item6.Item2.Amd.Value;
		amdPaired3 = item6.Item2.AmdPaired;
		bool flag3 = AmdPairedPhase.Ladder(AmdSetup().UvFloorMv).Min() < amdP.UvCapMv;
		n12 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CSq();
		if (amdP.UvCapMv < 0 && flag3 && amdPaired3.HasValue)
		{
			AmdPairedPhase.Outcome valueOrDefault9 = amdPaired3.GetValueOrDefault();
			IReadOnlyList<AmdPairedPhase.Point> curve = valueOrDefault9.Curve;
			if (curve != null && curve.Count > 0 && valueOrDefault9.Curve.All((AmdPairedPhase.Point pt) => pt.UvMv >= amdP.UvCapMv))
			{
				num10 = ((!valueOrDefault9.Accepted || valueOrDefault9.UvMv >= amdP.UvCapMv) ? 1 : 0);
				goto IL_185f;
			}
		}
		num10 = 0;
		goto IL_185f;
		IL_09a5:
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(53, 7);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CSO());
		defaultInterpolatedStringHandler.AppendFormatted(item5.Item2.AmdUv?.BoughtClock);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CSv());
		defaultInterpolatedStringHandler.AppendFormatted(item5.Item2.AmdPaired?.Accepted);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
		defaultInterpolatedStringHandler.AppendFormatted(item5.Item2.AmdPaired?.Why);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CSQ());
		defaultInterpolatedStringHandler.AppendFormatted(result8.AmdPerfWithUv);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CQg());
		defaultInterpolatedStringHandler.AppendFormatted(result8.TempEffC);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CSW());
		defaultInterpolatedStringHandler.AppendFormatted(result8.PowerEffW);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Coz());
		defaultInterpolatedStringHandler.AppendFormatted(result8.AmdUvGainPct);
		Chk(n11, (byte)num9 != 0, defaultInterpolatedStringHandler.ToStringAndClear());
		(TuneOutcome, TuneCtx) item9 = DriveAmd(spec2 with
		{
			AmdUvSoakUnstableAtMv = -45
		}, AmdSetup(), mut);
		AmdPairedPhase.Outcome? amdPaired5 = item9.Item2.AmdPaired;
		string n17 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CSw();
		amd = item9.Item2.Amd;
		int num12;
		if (amd.HasValue)
		{
			AmdRun.Outcome valueOrDefault10 = amd.GetValueOrDefault();
			if (valueOrDefault10.UvWhy == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BoQ() && valueOrDefault10.UvCapMv == 0)
			{
				amdUv2 = item9.Item2.AmdUv;
				if (amdUv2.HasValue && amdUv2.GetValueOrDefault().BoughtClock && amdPaired5.HasValue)
				{
					AmdPairedPhase.Outcome valueOrDefault11 = amdPaired5.GetValueOrDefault();
					if (!valueOrDefault11.Accepted && valueOrDefault11.PinKind == AmdPairedPhase.Pin.None)
					{
						num12 = ((!item9.Item1.Trace.Any((string t) => t.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eSS(), StringComparison.Ordinal) && t.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fCB(), StringComparison.Ordinal))) ? 1 : 0);
						goto IL_0f96;
					}
				}
			}
		}
		num12 = 0;
		goto IL_0f96;
		IL_0f96:
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(29, 6);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CSX());
		defaultInterpolatedStringHandler.AppendFormatted(item9.Item2.Amd?.UvWhy);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bAI());
		defaultInterpolatedStringHandler.AppendFormatted(item9.Item2.Amd?.UvCapMv);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CSx());
		defaultInterpolatedStringHandler.AppendFormatted(item9.Item2.AmdUv?.BoughtClock);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CSv());
		defaultInterpolatedStringHandler.AppendFormatted(amdPaired5?.Accepted);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
		defaultInterpolatedStringHandler.AppendFormatted(amdPaired5?.PinKind);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
		defaultInterpolatedStringHandler.AppendFormatted(amdPaired5?.Why);
		Chk(n17, (byte)num12 != 0, defaultInterpolatedStringHandler.ToStringAndClear());
		string n18 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CSY();
		bool ok9 = item6.Item2.AmdPowerCool.HasValue && item6.Item1.Trace.Any((string t) => t.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fCb(), StringComparison.Ordinal));
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(22, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CSy());
		defaultInterpolatedStringHandler.AppendFormatted(item6.Item2.AmdPowerCool?.Accepted);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
		defaultInterpolatedStringHandler.AppendFormatted(item6.Item2.AmdPowerCool?.Why);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bOg());
		Chk(n18, ok9, defaultInterpolatedStringHandler.ToStringAndClear() + string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.asa(), item6.Item1.Trace.Where((string t) => t.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eQc(), StringComparison.Ordinal))));
		item2 = DriveAmd(spec, AmdSetup(volt: true, power: true, powerFatal: false, 3, null, -30, -500), mut);
		amdPaired = item2.Item2.AmdPaired;
		List<string> list = item2.Item1.Trace.Where((string t) => t.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eQc(), StringComparison.Ordinal)).ToList();
		num4 = list.FindIndex((string t) => t.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bOE(), StringComparison.Ordinal));
		num5 = list.FindIndex((string t) => t.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bOe(), StringComparison.Ordinal));
		n5 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CSZ();
		if (amdPaired.HasValue)
		{
			AmdPairedPhase.Outcome valueOrDefault12 = amdPaired.GetValueOrDefault();
			if (valueOrDefault12.Accepted && valueOrDefault12.PinKind == AmdPairedPhase.Pin.Fmax)
			{
				amd = item2.Item2.Amd;
				if (amd.HasValue)
				{
					AmdRun.Outcome valueOrDefault13 = amd.GetValueOrDefault();
					if (valueOrDefault13.UvCapMv < 0 && valueOrDefault12.UvMv < valueOrDefault13.UvCapMv && num4 >= 0 && num5 > num4)
					{
						AmdMaxCoolPhase.Outcome? amdMaxCool = item2.Item2.AmdMaxCool;
						if (amdMaxCool.HasValue)
						{
							AmdMaxCoolPhase.Outcome valueOrDefault14 = amdMaxCool.GetValueOrDefault();
							if (!valueOrDefault14.Accepted)
							{
								num6 = ((!valueOrDefault14.PowerW.HasValue || !valueOrDefault12.PowerW.HasValue || valueOrDefault14.PowerW >= valueOrDefault12.PowerW) ? 1 : 0);
								goto IL_1b5b;
							}
						}
					}
				}
			}
		}
		num6 = 0;
		goto IL_1b5b;
		IL_2501:
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(25, 6);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CsD());
		defaultInterpolatedStringHandler.AppendFormatted(amdClockCool?.Accepted);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
		defaultInterpolatedStringHandler.AppendFormatted(valueOrDefault3, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Csd());
		defaultInterpolatedStringHandler.AppendFormatted(coolSlot4);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.asx());
		defaultInterpolatedStringHandler.AppendFormatted(result6.PowerEffW, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CRY());
		defaultInterpolatedStringHandler.AppendFormatted(result6.AmdCoolDeltaMhz);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CRx());
		defaultInterpolatedStringHandler.AppendFormatted(result6.AmdCoolPowerPct);
		Chk(n9, (byte)num7 != 0, defaultInterpolatedStringHandler.ToStringAndClear());
		AmdClockCoolPhase.Outcome? amdClockCool2;
		if (amdClockCool.HasValue)
		{
			AmdClockCoolPhase.Outcome valueOrDefault15 = amdClockCool.GetValueOrDefault();
			amdClockCool2 = valueOrDefault15 with
			{
				PowerW = null
			};
		}
		else
		{
			amdClockCool2 = null;
		}
		item4.AmdClockCool = amdClockCool2;
		item4.AmdPowerCool = PcAt(valueOrDefault3 - 60f);
		AmdResultAssembler.CoolSlot coolSlot5 = AmdResultAssembler.CoolOwner(item4.AmdClockCool, item4.AmdPaired, item4.AmdPowerCool);
		string n19 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cse();
		bool ok10 = amdClockCool.HasValue && amdClockCool.GetValueOrDefault().Accepted && coolSlot5 == AmdResultAssembler.CoolSlot.Clock;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(35, 3);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CsD());
		defaultInterpolatedStringHandler.AppendFormatted(amdClockCool?.Accepted);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CsF());
		defaultInterpolatedStringHandler.AppendFormatted(coolSlot5);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Csf());
		defaultInterpolatedStringHandler.AppendFormatted(valueOrDefault3 - 60f, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
		Chk(n19, ok10, defaultInterpolatedStringHandler.ToStringAndClear());
		item4.AmdClockCool = amdClockCool;
		item4.AmdPowerCool = PcAt(valueOrDefault3 - 60f)with
		{
			PowerW = null
		};
		AmdResultAssembler.CoolSlot coolSlot6 = AmdResultAssembler.CoolOwner(item4.AmdClockCool, item4.AmdPaired, item4.AmdPowerCool);
		string n20 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CsG();
		bool ok11 = amdClockCool.HasValue && amdClockCool.GetValueOrDefault().Accepted && coolSlot6 == AmdResultAssembler.CoolSlot.Clock;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(35, 3);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CsD());
		defaultInterpolatedStringHandler.AppendFormatted(amdClockCool?.Accepted);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CsF());
		defaultInterpolatedStringHandler.AppendFormatted(coolSlot6);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Csg());
		defaultInterpolatedStringHandler.AppendFormatted(valueOrDefault3, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CsH());
		Chk(n20, ok11, defaultInterpolatedStringHandler.ToStringAndClear());
		(TuneOutcome, TuneCtx) item10 = DriveAmd(AmdCard with
		{
			AmdUvInverted = true
		}, AmdSetup(), mut);
		(string, (TuneOutcome, TuneCtx), AmdRun.Setup)[] array = new(string, (TuneOutcome, TuneCtx), AmdRun.Setup)[5]
		{
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Csh(), item6, AmdSetup()),
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CsI(), item9, AmdSetup()),
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Csi(), item10, AmdSetup()),
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CsJ(), item2, AmdSetup(volt: true, power: true, powerFatal: false, 3, null, -30, -500)),
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Csj(), item5, AmdSetup(volt: true, power: true, powerFatal: false, 3, null, 0))
		};
		for (int i = 0; i < array.Length; i++)
		{
			(string, (TuneOutcome, TuneCtx), AmdRun.Setup) tuple4 = array[i];
			string item11 = tuple4.Item1;
			(TuneOutcome Out, TuneCtx Ctx) run = tuple4.Item2;
			AmdRun.Setup item12 = tuple4.Item3;
			AmdRun.PhasePlan.Regime regime = AmdRun.PhasePlan.Of(run.Ctx, item12);
			bool num13 = Ran(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bOE()) == AmdRun.PhasePlan.Paired(regime) && Ran(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bOe()) == AmdRun.PhasePlan.MaxCool(regime) && Ran(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bOF()) == AmdRun.PhasePlan.ClockCool(regime) && Ran(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bOf()) == AmdRun.PhasePlan.PowerCool(regime) && Ran(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bOd()) == AmdRun.PhasePlan.Uv(regime);
			string n21 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CsK() + item11 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh();
			bool ok12 = num13;
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(18, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bOG());
			defaultInterpolatedStringHandler.AppendFormatted(regime);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bOg());
			Chk(n21, ok12, defaultInterpolatedStringHandler.ToStringAndClear() + string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.asa(), run.Out.Trace.Where((string t) => t.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eQc(), StringComparison.Ordinal))));
			bool Ran(string phase)
			{
				return run.Out.Trace.Any((string t) => t.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eQc(), StringComparison.Ordinal) && t.Contains(phase, StringComparison.Ordinal));
			}
		}
		n3 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Csk();
		if (amdPaired.HasValue)
		{
			AmdPairedPhase.Outcome valueOrDefault16 = amdPaired.GetValueOrDefault();
			if (valueOrDefault16.Accepted && valueOrDefault16.PinKind == AmdPairedPhase.Pin.Fmax && item2.Item2.AmdPowerCool.HasValue)
			{
				num2 = (item2.Item1.Trace.Any((string t) => t.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fCb(), StringComparison.Ordinal)) ? 1 : 0);
				goto IL_06f3;
			}
		}
		num2 = 0;
		goto IL_06f3;
		static void Chk(string n, bool ok, string d)
		{
		}
		static AmdPowerCoolPhase.Outcome PcAt(float w)
		{
			return new AmdPowerCoolPhase.Outcome(Accepted: true, -15, 96.2, 48f, w, 921f, 79f, 55f, 4936.0, Unstable: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BkU());
		}
	}

	private static List<(string Check, bool Ok, string Detail)> AssertAmdResult(TuneEngine.Mutation mut)
	{
		List<(string, bool, string)> r = new List<(string, bool, string)>();
		TuneCtx item7 = DriveAmd(AmdCard, AmdSetup(), mut).Ctx;
		TuneResult result = AmdResultAssembler.Assemble(item7, AmdIn, mut).Result;
		AmdRun.Outcome value = item7.Amd.Value;
		string text2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CsO();
		bool item8 = value.Hot.HasValue && result.OffsetKhz.GetValueOrDefault() == 210000 && result.TunedMpxs == value.LastGoodScore && result.BaselineMpxs == value.Hot.Value.Score && result.PerfPlPct == 0 && result.PerfHotC == (value.PerfObs?.PeakHotC).GetValueOrDefault() && result.EffLockMhz == 0 && result.EffOffsetKhz == 0;
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(24, 4);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Coq());
		defaultInterpolatedStringHandler.AppendFormatted(result.OffsetKhz);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.asX());
		defaultInterpolatedStringHandler.AppendFormatted(result.TunedMpxs, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bke());
		defaultInterpolatedStringHandler.AppendFormatted(result.BaselineMpxs, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CRx());
		defaultInterpolatedStringHandler.AppendFormatted(result.PerfPlPct);
		Chk(text2, item8, defaultInterpolatedStringHandler.ToStringAndClear());
		string text3 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cso();
		int num;
		if (value.UvSoak.HasValue && result.AmdUvDeltaMv.GetValueOrDefault() == -30 && result.AmdPerfWithUv.GetValueOrDefault() && result.TempEffC == value.UvSoak.Value.EdgeC && result.PowerEffW == value.UvSoak.Value.Watt && result.UvDeltaMv > 0)
		{
			TuneResult.LadderBase ladder = result.Ladder;
			if ((object)ladder != null)
			{
				int? l3AmdUvMv = ladder.L3AmdUvMv;
				if (l3AmdUvMv.HasValue && l3AmdUvMv.GetValueOrDefault() == -30)
				{
					int? l3CoreKhz = ladder.L3CoreKhz;
					if (l3CoreKhz.HasValue && l3CoreKhz.GetValueOrDefault() == 210000 && result.UvLastGoodMv.GetValueOrDefault() == -60)
					{
						string uvCurve = result.UvCurve;
						if (uvCurve != null && uvCurve.Length > 0)
						{
							num = (result.UvCurve.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CsP(), StringComparison.Ordinal) ? 1 : 0);
							goto IL_07a0;
						}
					}
				}
			}
		}
		num = 0;
		goto IL_07a0;
		IL_03d6:
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(17, 3);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Csu());
		TuneResult result2;
		defaultInterpolatedStringHandler.AppendFormatted(result2.AmdCoolDeltaMhz);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bwq());
		defaultInterpolatedStringHandler.AppendFormatted(result2.AmdUvDeltaMv);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CsQ());
		defaultInterpolatedStringHandler.AppendFormatted(result2.AmdPerfWithUv);
		string text4;
		int num2;
		Chk(text4, (byte)num2 != 0, defaultInterpolatedStringHandler.ToStringAndClear());
		TuneCtx item9 = DriveAmd(AmdCard with
		{
			AmdUvSoakUnstableAtMv = -15
		}, AmdSetup(), mut).Ctx;
		TuneResult result3 = AmdResultAssembler.Assemble(item9, AmdIn, mut).Result;
		string text5 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CsV();
		AmdUvPhase.Outcome? amdUv = item9.AmdUv;
		bool item10 = amdUv.HasValue && amdUv.GetValueOrDefault().CapMv == -30 && result3.AmdPerfWithUv == false && result3.AmdUvDeltaMv == 0 && !result3.TempEffC.HasValue;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(22, 3);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Csv());
		defaultInterpolatedStringHandler.AppendFormatted(item9.AmdUv?.CapMv);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CsQ());
		defaultInterpolatedStringHandler.AppendFormatted(result3.AmdPerfWithUv);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bwq());
		defaultInterpolatedStringHandler.AppendFormatted(result3.AmdUvDeltaMv);
		Chk(text5, item10, defaultInterpolatedStringHandler.ToStringAndClear());
		TuneCtx item11 = DriveAmd(AmdCard with
		{
			WarmDropPct = 3.0
		}, AmdSetup(), mut).Ctx;
		TuneResult result4 = AmdResultAssembler.Assemble(item11, AmdIn, mut).Result;
		double valueOrDefault = (item11.Amd?.Cold?.Score).GetValueOrDefault();
		double valueOrDefault2 = (item11.Amd?.Hot?.Score).GetValueOrDefault();
		string text6 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CsW();
		bool item12 = valueOrDefault2 > 0.0 && Math.Abs(valueOrDefault2 - valueOrDefault) > 1.0 && result4.BaselineMpxs == valueOrDefault2;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(18, 3);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CQd());
		defaultInterpolatedStringHandler.AppendFormatted(valueOrDefault, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aKq());
		defaultInterpolatedStringHandler.AppendFormatted(valueOrDefault2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CFj());
		defaultInterpolatedStringHandler.AppendFormatted(result4.BaselineMpxs, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
		Chk(text6, item12, defaultInterpolatedStringHandler.ToStringAndClear());
		return r;
		IL_07a0:
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(40, 5);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Csp());
		defaultInterpolatedStringHandler.AppendFormatted(result.AmdUvDeltaMv);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CsQ());
		defaultInterpolatedStringHandler.AppendFormatted(result.AmdPerfWithUv);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CQg());
		defaultInterpolatedStringHandler.AppendFormatted(result.TempEffC);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CpZ());
		defaultInterpolatedStringHandler.AppendFormatted(result.UvDeltaMv);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.COW());
		defaultInterpolatedStringHandler.AppendFormatted(result.UvLastGoodMv);
		Chk(text3, (byte)num != 0, defaultInterpolatedStringHandler.ToStringAndClear());
		string text7 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Csq();
		AmdMaxCoolPhase.Outcome? amdMaxCool = item7.AmdMaxCool;
		int num3;
		if (amdMaxCool.HasValue)
		{
			AmdMaxCoolPhase.Outcome valueOrDefault3 = amdMaxCool.GetValueOrDefault();
			if (result.AmdMaxCoolDeltaMhz == valueOrDefault3.FmaxDeltaMhz)
			{
				TuneResult.MaxCool maxCooling = result.MaxCooling;
				if ((object)maxCooling != null)
				{
					int? lockMhz = maxCooling.LockMhz;
					if (lockMhz.HasValue && lockMhz.GetValueOrDefault() == 0 && maxCooling.PerfPct == valueOrDefault3.PerfPct)
					{
						num3 = ((result.AmdCoolDeltaMhz == 0) ? 1 : 0);
						goto IL_08fb;
					}
				}
			}
		}
		num3 = 0;
		goto IL_08fb;
		IL_08fb:
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(14, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CsR());
		defaultInterpolatedStringHandler.AppendFormatted(result.AmdMaxCoolDeltaMhz);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Csr());
		defaultInterpolatedStringHandler.AppendFormatted(result.AmdCoolDeltaMhz);
		Chk(text7, (byte)num3 != 0, defaultInterpolatedStringHandler.ToStringAndClear());
		TuneCtx tuneCtx = new TuneCtx();
		BenchObserved value2 = new SimPort(Rdna4).Bench(40, sampled: true);
		tuneCtx.AmdPaired = new AmdPairedPhase.Outcome(Accepted: true, AmdPairedPhase.Pin.Fmax, -500, 0, -75, 99.1, 52f, 244f, 866f, 86f, 37f, 2776f, 5238.0, Unstable: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BkU(), value2);
		TuneCtx item13 = DriveAmd(AmdCard with
		{
			AmdUvInverted = true
		}, AmdSetup(), mut).Ctx;
		item13.AmdClockCool = null;
		item13.AmdMaxCool = null;
		item13.AmdPaired = tuneCtx.AmdPaired;
		TuneResult result5 = AmdResultAssembler.Assemble(item13, AmdIn, mut).Result;
		string text8 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CsS();
		bool item14 = result5.AmdCoolDeltaMhz.GetValueOrDefault() == -500 && result5.AmdCoolUvMv.GetValueOrDefault() == -75;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(9, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BJt());
		defaultInterpolatedStringHandler.AppendFormatted(result5.AmdCoolDeltaMhz);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bwq());
		defaultInterpolatedStringHandler.AppendFormatted(result5.AmdCoolUvMv);
		Chk(text8, item14, defaultInterpolatedStringHandler.ToStringAndClear());
		string text9 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Css();
		bool item15 = result5.PowerEffW.GetValueOrDefault() == 244f && result5.TempEffC.GetValueOrDefault() == 52f;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(5, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CsT());
		defaultInterpolatedStringHandler.AppendFormatted(result5.PowerEffW);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Csb());
		defaultInterpolatedStringHandler.AppendFormatted(result5.TempEffC);
		Chk(text9, item15, defaultInterpolatedStringHandler.ToStringAndClear());
		AmdPairedPhase.Outcome? amdPaired = tuneCtx.AmdPaired;
		item13.AmdPaired = amdPaired.Value with
		{
			PinKind = AmdPairedPhase.Pin.Power,
			PinFmaxMhz = 0,
			PinPowerPct = -10
		};
		TuneResult result6 = AmdResultAssembler.Assemble(item13, AmdIn, mut).Result;
		string text10 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cst();
		bool item16 = result6.AmdCoolPowerPct.GetValueOrDefault() == -10 && result6.AmdCoolUvMv.GetValueOrDefault() == -75;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(16, 3);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BLx());
		defaultInterpolatedStringHandler.AppendFormatted(result6.AmdCoolPowerPct);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bwq());
		defaultInterpolatedStringHandler.AppendFormatted(result6.AmdCoolUvMv);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CRY());
		defaultInterpolatedStringHandler.AppendFormatted(result6.AmdCoolDeltaMhz);
		Chk(text10, item16, defaultInterpolatedStringHandler.ToStringAndClear());
		TuneCtx item17 = DriveAmd(AmdCard with
		{
			AmdUvInverted = true
		}, AmdSetup(), mut).Ctx;
		result2 = AmdResultAssembler.Assemble(item17, AmdIn, mut).Result;
		text4 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CsU();
		AmdClockCoolPhase.Outcome? amdClockCool = item17.AmdClockCool;
		if (amdClockCool.HasValue)
		{
			AmdClockCoolPhase.Outcome valueOrDefault4 = amdClockCool.GetValueOrDefault();
			if (result2.AmdCoolDeltaMhz == valueOrDefault4.DeltaMhz && result2.AmdUvDeltaMv == 0 && result2.AmdPerfWithUv == false && result2.TempEffC == valueOrDefault4.TempC)
			{
				num2 = ((result2.AmdMaxCoolDeltaMhz == 0) ? 1 : 0);
				goto IL_03d6;
			}
		}
		num2 = 0;
		goto IL_03d6;
		void Chk(string text, bool item6, string d)
		{
			r.Add((_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CYp() + text, item6, d));
		}
	}

	private static VramPhase.Setup Vs(int ceilingKhz = 600000)
	{
		return new VramPhase.Setup(100000, ceilingKhz, 100000);
	}

	private static (TuneOutcome Out, TuneCtx Ctx, SimPort Sim) DriveVram(SimPort.Spec spec, VramPhase.Setup s, TuneEngine.Mutation mut = TuneEngine.Mutation.None, RecordingEffects? fx = null, int strikes = 0)
	{
		SimPort simPort = new SimPort(spec);
		TuneCtx tuneCtx = new TuneCtx
		{
			RecipeTimeoutStrikes = strikes
		};
		return (Out: TunePump.Drive(tuneCtx, VramPhase.Run(tuneCtx, s, mut), new LiveCardSink(simPort, fx != null, fx)), Ctx: tuneCtx, Sim: simPort);
	}

	private static VramGainPhase.Outcome Gain(double pct, int pairs, string why = "measured")
	{
		return new VramGainPhase.Outcome(pct, pairs, why);
	}

	private static string VramKey(VramPhase.Outcome? o, EngineTuning? t, TuneEngine.Mutation m)
	{
		if (o.HasValue)
		{
			VramPhase.Outcome valueOrDefault = o.GetValueOrDefault();
			VramResultAssembler.Assembled assembled = VramResultAssembler.Assemble(valueOrDefault, null, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BwZ(), null, 760000, 95000, m, t);
			TuneResult result = assembled.Result;
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(32, 5);
			defaultInterpolatedStringHandler.AppendFormatted(valueOrDefault);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Csw());
			defaultInterpolatedStringHandler.AppendFormatted(assembled.FinalOffKhz);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CsX());
			defaultInterpolatedStringHandler.AppendFormatted(assembled.Band);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Csx());
			defaultInterpolatedStringHandler.AppendFormatted(assembled.Bandwidth);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CsY());
			defaultInterpolatedStringHandler.AppendFormatted(assembled.BoundaryUnknown);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qg());
			string text = defaultInterpolatedStringHandler.ToStringAndClear();
			string text2;
			if ((object)result != null)
			{
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(26, 6);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BQc());
				defaultInterpolatedStringHandler.AppendFormatted(result.MemOffsetKhz);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eT());
				defaultInterpolatedStringHandler.AppendFormatted(result.MemLastCleanKhz);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Csy());
				defaultInterpolatedStringHandler.AppendFormatted(result.MemValidatedMin);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CsZ());
				defaultInterpolatedStringHandler.AppendFormatted(result.MemGainBand);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Csz());
				defaultInterpolatedStringHandler.AppendFormatted(result.MemBoundaryUnknown);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CTA());
				defaultInterpolatedStringHandler.AppendFormatted(result.MemProfile);
				text2 = defaultInterpolatedStringHandler.ToStringAndClear();
			}
			else
			{
				text2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CTa();
			}
			return text + text2;
		}
		return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ke();
	}

	private static List<(string Check, bool Ok, string Detail)> AssertVram(TuneEngine.Mutation mut)
	{
		List<(string, bool, string)> r = new List<(string, bool, string)>();
		RecordingEffects recordingEffects = new RecordingEffects();
		TuneCtx item14 = DriveVram(MemCard with
		{
			MemHotAtKhz = 300000
		}, Vs(), mut, recordingEffects).Ctx;
		string text10 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CTB();
		VramPhase.Outcome? vram = item14.Vram;
		int num;
		if (vram.HasValue)
		{
			VramPhase.Outcome valueOrDefault = vram.GetValueOrDefault();
			if (valueOrDefault.StopReason == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CTb() && valueOrDefault.LastCleanKhz == 200000 && valueOrDefault.StepsTested == 3 && recordingEffects.Events.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CTC()))
			{
				num = (recordingEffects.Events.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CTc()) ? 1 : 0);
				goto IL_0b0a;
			}
		}
		num = 0;
		goto IL_0b0a;
		IL_00c3:
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(25, 4);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.baQ());
		TuneCtx item15;
		defaultInterpolatedStringHandler.AppendFormatted(item15.Vram?.FirstGbps);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eT());
		defaultInterpolatedStringHandler.AppendFormatted(item15.Vram?.LastGbps);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CoJ());
		defaultInterpolatedStringHandler.AppendFormatted(item15.Vram?.BestGbps);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CTG());
		defaultInterpolatedStringHandler.AppendFormatted(item15.Vram?.LastTriedKhz);
		string text11;
		int num2;
		Chk(text11, (byte)num2 != 0, defaultInterpolatedStringHandler.ToStringAndClear());
		TuneCtx tuneCtx = new TuneCtx();
		SimPort simPort = new SimPort(MemCard);
		TunePump.Drive(tuneCtx, VramGainPhase.Run(tuneCtx, new VramGainPhase.Setup(300000), mut), new LiveCardSink(simPort));
		string text12 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CTg();
		VramGainPhase.Outcome? vramGain = tuneCtx.VramGain;
		int num3;
		if (vramGain.HasValue)
		{
			VramGainPhase.Outcome valueOrDefault2 = vramGain.GetValueOrDefault();
			if (valueOrDefault2.Pairs == 4 && Math.Abs(valueOrDefault2.GainPct - 0.75) < 1E-09)
			{
				num3 = ((simPort.MemBenches == 8) ? 1 : 0);
				goto IL_041d;
			}
		}
		num3 = 0;
		goto IL_041d;
		IL_02ba:
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(21, 3);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CPE());
		TuneCtx item16;
		defaultInterpolatedStringHandler.AppendFormatted(item16.Vram?.StopReason);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CsY());
		VramResultAssembler.Assembled assembled;
		defaultInterpolatedStringHandler.AppendFormatted(assembled.BoundaryUnknown);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bGa());
		defaultInterpolatedStringHandler.AppendFormatted(assembled.FinalOffKhz);
		string text13;
		int num4;
		Chk(text13, (byte)num4 != 0, defaultInterpolatedStringHandler.ToStringAndClear());
		TuneCtx item17;
		VramResultAssembler.Assembled assembled2 = VramResultAssembler.Assemble(item17.Vram.Value, Gain(-1.2, 4, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bay()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHU(), null, 600000, 100000, mut);
		string text14 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CTj();
		TuneResult result = assembled2.Result;
		int num5;
		if ((object)result != null)
		{
			int? memOffsetKhz = result.MemOffsetKhz;
			if (memOffsetKhz.HasValue && memOffsetKhz.GetValueOrDefault() == 0)
			{
				int? memLastCleanKhz = result.MemLastCleanKhz;
				if (memLastCleanKhz.HasValue && memLastCleanKhz.GetValueOrDefault() == 600000 && result.MemGainBand == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CTK() && assembled2.Slower)
				{
					num5 = ((assembled2.FinalOffKhz == 0) ? 1 : 0);
					goto IL_0cc2;
				}
			}
		}
		num5 = 0;
		goto IL_0cc2;
		IL_041d:
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(21, 3);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CEu());
		defaultInterpolatedStringHandler.AppendFormatted(tuneCtx.VramGain?.Pairs);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Coz());
		defaultInterpolatedStringHandler.AppendFormatted(tuneCtx.VramGain?.GainPct);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.COm());
		defaultInterpolatedStringHandler.AppendFormatted(simPort.MemBenches);
		Chk(text12, (byte)num3 != 0, defaultInterpolatedStringHandler.ToStringAndClear());
		item17 = DriveVram(MemCard, Vs(), mut).Ctx;
		VramResultAssembler.Assembled assembled3 = VramResultAssembler.Assemble(item17.Vram.Value, Gain(0.75, 4, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bay()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHU(), null, 600000, 100000, mut);
		string text15 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CTH();
		result = assembled3.Result;
		int num6;
		if ((object)result != null && result.MemBoundaryUnknown.GetValueOrDefault())
		{
			int? memLastCleanKhz2 = result.MemLastCleanKhz;
			if (memLastCleanKhz2.HasValue && memLastCleanKhz2.GetValueOrDefault() == 600000)
			{
				int? memValidatedMin = result.MemValidatedMin;
				if (memValidatedMin.HasValue && memValidatedMin.GetValueOrDefault() == 0 && result.MemGainBand == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bKL() && result.MemProfile == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHU() && assembled3.FinalOffKhz == GpuTuneService.MemFinalOffsetKhz(600000, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHU(), null) && assembled3.FinalOffKhz > 0)
				{
					num6 = (assembled3.Responded ? 1 : 0);
					goto IL_0867;
				}
			}
		}
		num6 = 0;
		goto IL_0867;
		IL_0629:
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(35, 4);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BmM());
		TuneOutcome item18;
		defaultInterpolatedStringHandler.AppendFormatted(item18.Reason);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CTe());
		TuneCtx item19;
		defaultInterpolatedStringHandler.AppendFormatted(item19.BenchTimeouts);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.arv());
		defaultInterpolatedStringHandler.AppendFormatted(item19.Vram?.StopReason);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CoY());
		SimPort item20;
		defaultInterpolatedStringHandler.AppendFormatted(item20.Recoveries);
		string text16;
		int num7;
		Chk(text16, (byte)num7 != 0, defaultInterpolatedStringHandler.ToStringAndClear());
		(TuneOutcome Out, TuneCtx Ctx, SimPort Sim) tuple = DriveVram(MemCard with
		{
			MemTimeoutAtKhz = 300000
		}, Vs(), mut, null, 1);
		TuneOutcome item21 = tuple.Out;
		TuneCtx item22 = tuple.Ctx;
		string text17 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CTF();
		bool item23 = item21.Reason == AbortReason.BenchTimedOut && !item22.Vram.HasValue;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(23, 3);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BmM());
		defaultInterpolatedStringHandler.AppendFormatted(item21.Reason);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.arv());
		defaultInterpolatedStringHandler.AppendFormatted((!item22.Vram.HasValue) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ke() : item22.Vram.Value.StopReason);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CTe());
		defaultInterpolatedStringHandler.AppendFormatted(item22.BenchTimeouts);
		Chk(text17, item23, defaultInterpolatedStringHandler.ToStringAndClear());
		item15 = DriveVram(MemCard, Vs(), mut).Ctx;
		text11 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CTf();
		vram = item15.Vram;
		if (vram.HasValue)
		{
			VramPhase.Outcome valueOrDefault3 = vram.GetValueOrDefault();
			if (valueOrDefault3.StopReason == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.baY() && valueOrDefault3.FirstGbps == 401.0 && valueOrDefault3.LastGbps == 406.0 && valueOrDefault3.BestGbps == 406.0)
			{
				num2 = ((valueOrDefault3.LastTriedKhz == 600000) ? 1 : 0);
				goto IL_00c3;
			}
		}
		num2 = 0;
		goto IL_00c3;
		IL_0e0b:
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(19, 3);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bat());
		TuneCtx item24;
		defaultInterpolatedStringHandler.AppendFormatted(item24.Vram?.StepsTested);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BJp());
		defaultInterpolatedStringHandler.AppendFormatted(item24.Vram?.StopReason);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kk());
		VramResultAssembler.Assembled assembled4;
		defaultInterpolatedStringHandler.AppendFormatted(((object)assembled4.Result == null) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ke() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZU());
		string text18;
		int num8;
		Chk(text18, (byte)num8 != 0, defaultInterpolatedStringHandler.ToStringAndClear());
		string text19 = GpuTuneService.MemNoOffsetText(item17.Vram.Value.StopReason, item17.Vram.Value.RefusalWhy, item17.Vram.Value.StepsTested, assembled2.Slower, -1.2, GpuTuneService.MemFinalOffsetKhz(assembled2.LastCleanKhz, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHU(), null), GpuVendor.Amd);
		Chk(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CTL(), text19.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CTl(), StringComparison.Ordinal) && text19.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CTM(), StringComparison.Ordinal) && text19.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CTm(), StringComparison.Ordinal), text19);
		string text20 = GpuTuneService.MemNoOffsetText(item17.Vram.Value.StopReason, item17.Vram.Value.RefusalWhy, item17.Vram.Value.StepsTested, slower: false, -1.2, 100000, GpuVendor.Amd);
		Chk(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CTN(), text20 != text19 && !text20.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CTl(), StringComparison.Ordinal), text20);
		string text21 = GpuTuneService.MemNoOffsetText(item24.Vram.Value.StopReason, item24.Vram.Value.RefusalWhy, item24.Vram.Value.StepsTested, assembled4.Slower, 0.0, 0, GpuVendor.Amd);
		Chk(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CTn(), text21.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CTO(), StringComparison.Ordinal) && text21.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CTo(), StringComparison.Ordinal), text21);
		Chk(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CTP(), !GpuTuneService.MemNoOffsetText(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CBi(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), 0, slower: false, 0.0, 0, GpuVendor.Amd).Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BKA(), StringComparison.Ordinal) && !GpuTuneService.MemNoOffsetText(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CBi(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.zb(), 0, slower: false, 0.0, 0, GpuVendor.Amd).Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BKA(), StringComparison.Ordinal), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CTp());
		Chk(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CTQ(), GpuTuneService.MemNoOffsetText(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CBi(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CTq(), 0, slower: false, 0.0, 0, GpuVendor.Amd).Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CTq(), StringComparison.Ordinal), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CTR());
		(string, string)[] array = new(string, string)[4]
		{
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CTr(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CTS()),
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CEz(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CTs()),
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CTb(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CTT()),
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CTJ(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CTt())
		};
		for (int i = 0; i < array.Length; i++)
		{
			var (text22, value) = array[i];
			Chk(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CTU() + text22, GpuTuneService.MemNoOffsetText(text22, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), 1, slower: false, 0.0, 0, GpuVendor.Amd).Contains(value, StringComparison.Ordinal), text22);
		}
		Chk(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CTu(), GpuTuneService.MemNoOffsetText(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CBi(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), 0, slower: false, 0.0, 0, GpuVendor.Amd) != GpuTuneService.MemNoOffsetText(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CBi(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), 1, slower: false, 0.0, 0, GpuVendor.Amd), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CTV());
		Chk(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CTv(), GpuTuneService.MemNoOffsetText(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.baY(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), 6, slower: true, -1.2, 1000000, GpuVendor.Amd).Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CTW(), StringComparison.Ordinal) && GpuTuneService.MemNoOffsetText(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.baY(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), 6, slower: true, -1.2, 1000000, GpuVendor.Nvidia).Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CTw(), StringComparison.Ordinal), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CTX());
		CultureInfo currentCulture = Thread.CurrentThread.CurrentCulture;
		Thread.CurrentThread.CurrentCulture = new CultureInfo(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aOC());
		string text23 = (-1.2).ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ayz());
		string text24 = GpuTuneService.MemNoOffsetText(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.baY(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), 6, slower: true, -1.2, 100000, GpuVendor.Amd);
		Thread.CurrentThread.CurrentCulture = currentCulture;
		Chk(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aOD(), text23 != _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CTM(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CTx());
		Chk(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CTY(), text24.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CTM(), StringComparison.Ordinal), text24);
		string user = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CTy();
		Chk(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CTZ(), user.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CTz(), StringComparison.Ordinal) && user.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CtA(), StringComparison.Ordinal), user);
		string[] serverTexts = new string[7]
		{
			GpuTuneService.MemNoOffsetText(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CBi(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CTq(), 0, slower: false, 0.0, 0, GpuVendor.Amd),
			GpuTuneService.MemNoOffsetText(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bBB(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), 0, slower: false, 0.0, 0, GpuVendor.Amd),
			GpuTuneService.MemNoOffsetText(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CTr(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), 1, slower: false, 0.0, 0, GpuVendor.Amd),
			GpuTuneService.MemNoOffsetText(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CEz(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), 1, slower: false, 0.0, 0, GpuVendor.Amd),
			GpuTuneService.MemNoOffsetText(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CTb(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), 1, slower: false, 0.0, 0, GpuVendor.Amd),
			GpuTuneService.MemNoOffsetText(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CTJ(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), 1, slower: false, 0.0, 0, GpuVendor.Amd),
			GpuTuneService.MemNoOffsetText(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.baY(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), 6, slower: true, -1.2, 100000, GpuVendor.Amd)
		};
		Chk(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cta(), serverTexts.All((string t) => t != user && t.Length > 0), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CtB());
		string[] leaks = new string[14]
		{
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CBi(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bBB(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.baY(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CTJ(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CTb(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CTr(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CEz(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ctb(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CtC(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aeb(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BUR(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aaD(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ctc(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bgW()
		};
		Chk(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CtD(), leaks.All((string x) => !user.Contains(x, StringComparison.OrdinalIgnoreCase)) && !user.Any(char.IsDigit), string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG(), leaks.Where((string x) => user.Contains(x, StringComparison.OrdinalIgnoreCase))));
		string[] array2 = new string[3]
		{
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ctd(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CtE(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cte()
		};
		Chk(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CtF(), array2.All((string l) => l.Length > 0 && l != user && leaks.All((string x) => !l.Contains(x, StringComparison.OrdinalIgnoreCase)) && !l.Any(char.IsDigit)) && array2.Distinct().Count() == array2.Length, string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qg(), array2.Where((string l) => leaks.Any((string x) => l.Contains(x, StringComparison.OrdinalIgnoreCase)) || l.Any(char.IsDigit))));
		string text25 = GpuTuneService.MemNoOffsetText(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ctc(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), 0, slower: false, 0.0, 0, GpuVendor.Nvidia, 106f, 105f);
		Chk(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ctf(), text25.Contains('°') && text25.Any(char.IsDigit), text25);
		Chk(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CtG(), leaks.Any((string x) => serverTexts[0].Contains(x, StringComparison.OrdinalIgnoreCase)), serverTexts[0]);
		string text26 = Path.Combine(Path.GetTempPath(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CpH());
		Directory.CreateDirectory(text26);
		string path = Path.Combine(text26, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ctg());
		if (File.Exists(path))
		{
			File.Delete(path);
		}
		TuneCtx tuneCtx2 = new TuneCtx();
		using (RunJournal journal = RunJournal.OpenAtPath(path))
		{
			TunePump.Drive(tuneCtx2, VramPhase.Run(tuneCtx2, Vs(), mut), new LiveCardSink(new JournallingPort(new SimPort(MemCard with
			{
				MemHotAtKhz = 300000
			}), journal)));
		}
		JournalPort journalPort = JournalPort.FromLines(File.ReadLines(path));
		TuneCtx tuneCtx3 = new TuneCtx();
		TunePump.Drive(tuneCtx3, VramPhase.Run(tuneCtx3, Vs(), mut), new LiveCardSink(journalPort));
		string text27 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CtH();
		bool item25 = tuneCtx2.Vram?.StopReason == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CTb() && tuneCtx3.Vram?.StopReason == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CTb() && tuneCtx3.Vram?.LastCleanKhz == tuneCtx2.Vram?.LastCleanKhz && journalPort.MemBenchesExhausted == 0;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(20, 3);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cth());
		defaultInterpolatedStringHandler.AppendFormatted(tuneCtx2.Vram?.StopReason);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CtI());
		defaultInterpolatedStringHandler.AppendFormatted(tuneCtx3.Vram?.StopReason);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cti());
		defaultInterpolatedStringHandler.AppendFormatted(journalPort.MemBenchesExhausted);
		Chk(text27, item25, defaultInterpolatedStringHandler.ToStringAndClear());
		r.AddRange(AssertVramMemCeiling(mut));
		return r;
		IL_09ec:
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(16, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CPE());
		TuneCtx item26;
		defaultInterpolatedStringHandler.AppendFormatted(item26.Vram?.StopReason);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CoY());
		SimPort item27;
		defaultInterpolatedStringHandler.AppendFormatted(item27.Recoveries);
		string text28;
		int num9;
		Chk(text28, (byte)num9 != 0, defaultInterpolatedStringHandler.ToStringAndClear());
		(TuneOutcome Out, TuneCtx Ctx, SimPort Sim) tuple3 = DriveVram(MemCard with
		{
			MemTimeoutAtKhz = 300000
		}, Vs(), mut);
		item18 = tuple3.Out;
		item19 = tuple3.Ctx;
		item20 = tuple3.Sim;
		text16 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CTE();
		if (item18.Reason == AbortReason.None && item19.BenchTimeouts == 1)
		{
			vram = item19.Vram;
			if (vram.HasValue)
			{
				VramPhase.Outcome valueOrDefault4 = vram.GetValueOrDefault();
				if (valueOrDefault4.StopReason == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CEz() && valueOrDefault4.LastCleanKhz == 200000)
				{
					num7 = ((item20.Recoveries == 1) ? 1 : 0);
					goto IL_0629;
				}
			}
		}
		num7 = 0;
		goto IL_0629;
		IL_0b0a:
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(25, 4);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CPE());
		defaultInterpolatedStringHandler.AppendFormatted(item14.Vram?.StopReason);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eT());
		defaultInterpolatedStringHandler.AppendFormatted(item14.Vram?.LastCleanKhz);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CEJ());
		defaultInterpolatedStringHandler.AppendFormatted(item14.Vram?.StepsTested);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CTD());
		defaultInterpolatedStringHandler.AppendFormatted(string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET(), recordingEffects.Events.Where((string e) => e.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.esd(), StringComparison.Ordinal))));
		Chk(text10, (byte)num != 0, defaultInterpolatedStringHandler.ToStringAndClear());
		(TuneOutcome Out, TuneCtx Ctx, SimPort Sim) tuple4 = DriveVram(MemCard with
		{
			MemCrashAtKhz = 300000
		}, Vs(), mut);
		item26 = tuple4.Ctx;
		item27 = tuple4.Sim;
		text28 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CTd();
		vram = item26.Vram;
		if (vram.HasValue)
		{
			VramPhase.Outcome valueOrDefault5 = vram.GetValueOrDefault();
			if (valueOrDefault5.StopReason == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CEz() && valueOrDefault5.LastCleanKhz == 200000)
			{
				num9 = ((item27.Recoveries == 1) ? 1 : 0);
				goto IL_09ec;
			}
		}
		num9 = 0;
		goto IL_09ec;
		IL_0867:
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(33, 4);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CTh());
		defaultInterpolatedStringHandler.AppendFormatted(assembled3.BoundaryUnknown);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bGa());
		defaultInterpolatedStringHandler.AppendFormatted(assembled3.FinalOffKhz);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CsX());
		defaultInterpolatedStringHandler.AppendFormatted(assembled3.Band);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CTI());
		defaultInterpolatedStringHandler.AppendFormatted(assembled3.Responded);
		Chk(text15, (byte)num6 != 0, defaultInterpolatedStringHandler.ToStringAndClear());
		item16 = DriveVram(MemCard with
		{
			MemKneeKhz = 300000
		}, Vs(), mut).Ctx;
		assembled = VramResultAssembler.Assemble(item16.Vram.Value, Gain(0.5, 4, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bay()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHU(), null, 600000, 100000, mut);
		text13 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CTi();
		vram = item16.Vram;
		if (vram.HasValue)
		{
			VramPhase.Outcome valueOrDefault6 = vram.GetValueOrDefault();
			if (valueOrDefault6.StopReason == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CTJ() && valueOrDefault6.LastCleanKhz == 300000)
			{
				result = assembled.Result;
				if ((object)result != null && !result.MemBoundaryUnknown.GetValueOrDefault(true))
				{
					num4 = ((assembled.FinalOffKhz > 0) ? 1 : 0);
					goto IL_02ba;
				}
			}
		}
		num4 = 0;
		goto IL_02ba;
		IL_0cc2:
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(18, 3);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bFY());
		defaultInterpolatedStringHandler.AppendFormatted(assembled2.FinalOffKhz);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eT());
		defaultInterpolatedStringHandler.AppendFormatted(assembled2.Result?.MemLastCleanKhz);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CsX());
		defaultInterpolatedStringHandler.AppendFormatted(assembled2.Band);
		Chk(text14, (byte)num5 != 0, defaultInterpolatedStringHandler.ToStringAndClear());
		item24 = DriveVram(MemCard with
		{
			RefuseAllWrites = true
		}, Vs(), mut).Ctx;
		assembled4 = VramResultAssembler.Assemble(item24.Vram.Value, null, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHU(), null, 600000, 100000, mut);
		text18 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CTk();
		vram = item24.Vram;
		if (vram.HasValue)
		{
			VramPhase.Outcome valueOrDefault7 = vram.GetValueOrDefault();
			if (valueOrDefault7.StepsTested == 0 && valueOrDefault7.StopReason == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CBi() && (object)assembled4.Result == null)
			{
				num8 = ((assembled4.FinalOffKhz == 0) ? 1 : 0);
				goto IL_0e0b;
			}
		}
		num8 = 0;
		goto IL_0e0b;
		void Chk(string text9, bool item13, string d)
		{
			r.Add((_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CYQ() + text9, item13, d));
		}
	}

	private static List<(string Check, bool Ok, string Detail)> AssertVramMemCeiling(TuneEngine.Mutation mut)
	{
		List<(string, bool, string)> r = new List<(string, bool, string)>();
		EngineTuning.VramT bv = EngineTuning.Builtin.Vram;
		RecordingEffects recordingEffects = new RecordingEffects();
		TuneCtx item39 = DriveVram(MemCard with
		{
			MemStockC = 92f
		}, T(92f), mut, recordingEffects).Ctx;
		string text10 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CtJ();
		VramPhase.Outcome? vram = item39.Vram;
		int num4;
		if (vram.HasValue)
		{
			VramPhase.Outcome valueOrDefault = vram.GetValueOrDefault();
			if (valueOrDefault.StopReason == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.baY() && valueOrDefault.LastCleanKhz == 760000 && valueOrDefault.StepsTested == 8 && valueOrDefault.CleanSteps == 8 && !recordingEffects.Events.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ctj()))
			{
				num4 = ((VramSweepRules.MemCeilingC(92f, bv) == 98f) ? 1 : 0);
				goto IL_1b59;
			}
		}
		num4 = 0;
		goto IL_1b59;
		IL_0b74:
		string text11;
		int num5;
		(float?, int, bool, bool, bool, bool, bool) tuple43;
		Chk(text11, (byte)num5 != 0, $"{tuple43}");
		int i;
		(float?, int, bool, bool, bool, bool, bool) tuple44 = Run(new(bool, float?, long)[2]
		{
			(true, 88f, 8000L),
			(true, 88f, 16000L)
		}, 88f, out i);
		string text12 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cur();
		int num7;
		int tick;
		float? num6;
		if (tuple44.Item3 && tuple44.Item2 == 2)
		{
			(num6, _, _, _, _, _, _) = tuple44;
			if (num6.HasValue && num6.GetValueOrDefault() == 88f)
			{
				num7 = ((16000 >= 2 * tick) ? 1 : 0);
				goto IL_67fe;
			}
		}
		num7 = 0;
		goto IL_67fe;
		IL_67fe:
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(16, 3);
		defaultInterpolatedStringHandler.AppendFormatted(tuple44);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CuS());
		defaultInterpolatedStringHandler.AppendFormatted(8);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cus());
		defaultInterpolatedStringHandler.AppendFormatted(tick);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fw());
		Chk(text12, (byte)num7 != 0, defaultInterpolatedStringHandler.ToStringAndClear());
		int calls7;
		(float?, int, bool, bool, bool, bool, bool) tuple46 = Run(new(bool, float?, long)[1] { (true, 88f, 8000L) }, null, out calls7);
		(float?, int, bool, bool, bool, bool, bool) value = Run(new(bool, float?, long)[1] { (false, null, 8000L) }, 88f, out i);
		string text13 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CuT();
		(num6, _, _, _, _, _, _) = tuple46;
		int num8;
		if (!num6.HasValue && tuple46.Item2 == 0 && calls7 == 0)
		{
			if (value.Item4)
			{
				num6 = value.Item1;
				num8 = ((!num6.HasValue) ? 1 : 0);
			}
			else
			{
				num8 = 0;
			}
		}
		else
		{
			num8 = 0;
		}
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(20, 3);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ceq());
		defaultInterpolatedStringHandler.AppendFormatted(tuple46);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cut());
		defaultInterpolatedStringHandler.AppendFormatted(calls7);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CuU());
		defaultInterpolatedStringHandler.AppendFormatted(value);
		Chk(text13, (byte)num8 != 0, defaultInterpolatedStringHandler.ToStringAndClear());
		List<(float, long)> list8 = Curve(0.14f, 10, tick);
		List<(float, long)> list9 = Curve(0.14f, 8, 8000L);
		string text14 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cuu();
		bool item40 = FirstSettled(list8) == 0 && FirstSettled(list9) == 0;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(96, 3);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CuV());
		defaultInterpolatedStringHandler.AppendFormatted(FirstSettled(list8));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cuv());
		defaultInterpolatedStringHandler.AppendFormatted(FirstSettled(list9));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CuW());
		defaultInterpolatedStringHandler.AppendFormatted(list8[1].Item1 - list8[0].Item1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.akE());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cuw());
		Chk(text14, item40, defaultInterpolatedStringHandler.ToStringAndClear());
		List<(float, long)> list10 = Curve(0f, 10, tick);
		string text15 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CuX();
		bool item41 = FirstSettled(list10) == 3;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(6, 1);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.baQ());
		defaultInterpolatedStringHandler.AppendFormatted(FirstSettled(list10));
		Chk(text15, item41, defaultInterpolatedStringHandler.ToStringAndClear());
		(bool, float?, long)[] tape = new(bool, float?, long)[4]
		{
			(true, 105f, 8000L),
			(true, 112f, 16000L),
			(true, 119f, 24000L),
			(true, 126f, 32000L)
		};
		float cap;
		float floor;
		float rise;
		(float?, int, bool, bool, bool, int) tuple48 = Tape(cap, floor, rise);
		(TuneOutcome Out, TuneCtx Ctx, SimPort Sim) tuple49 = DriveVram(MemCard with
		{
			MemStockC = 98f
		}, T(tuple48.Item1), mut);
		TuneCtx item42 = tuple49.Ctx;
		SimPort item43 = tuple49.Sim;
		string text16 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cux();
		int num9;
		if (tuple48.Item2 == 0 && tuple48.Item6 == 0 && !tuple48.Item3 && tuple48.Item5)
		{
			(num6, _, _, _, _, _) = tuple48;
			if (num6.HasValue && num6.GetValueOrDefault() == 98f && VramSweepRules.MemCeilingC(98f, bv) == 104f)
			{
				vram = item42.Vram;
				if (vram.HasValue)
				{
					VramPhase.Outcome valueOrDefault2 = vram.GetValueOrDefault();
					if (valueOrDefault2.StopReason == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.baY() && valueOrDefault2.StepsTested == 8 && valueOrDefault2.CleanSteps == 8)
					{
						num9 = ((item43.MemBenches == 8) ? 1 : 0);
						goto IL_2bf7;
					}
				}
			}
		}
		num9 = 0;
		goto IL_2bf7;
		IL_0c56:
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(15, 3);
		TuneCtx tuneCtx;
		defaultInterpolatedStringHandler.AppendFormatted(O(tuneCtx.Vram));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Coz());
		VramGainPhase.Outcome? vramGain = tuneCtx.VramGain;
		string value2;
		if (vramGain.HasValue)
		{
			VramGainPhase.Outcome valueOrDefault3 = vramGain.GetValueOrDefault();
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(11, 2);
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CEu());
			defaultInterpolatedStringHandler2.AppendFormatted(valueOrDefault3.Pairs);
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BJp());
			defaultInterpolatedStringHandler2.AppendFormatted(valueOrDefault3.Why);
			value2 = defaultInterpolatedStringHandler2.ToStringAndClear();
		}
		else
		{
			value2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ke();
		}
		defaultInterpolatedStringHandler.AppendFormatted(value2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.COm());
		SimPort simPort;
		defaultInterpolatedStringHandler.AppendFormatted(simPort.MemBenches);
		string text17;
		int num10;
		Chk(text17, (byte)num10 != 0, defaultInterpolatedStringHandler.ToStringAndClear());
		VramPhase.Outcome value3 = tuneCtx.Vram.Value;
		VramResultAssembler.Assembled assembled17 = VramResultAssembler.Assemble(value3, Gain(-1.2, 3, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CTb()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BwZ(), null, 760000, 95000, mut);
		VramResultAssembler.Assembled assembled18 = VramResultAssembler.Assemble(value3, Gain(-1.2, 4, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bay()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BwZ(), null, 760000, 95000, mut);
		string text18 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CtT();
		TuneResult result = assembled17.Result;
		int num11;
		if ((object)result != null)
		{
			int? memOffsetKhz = result.MemOffsetKhz;
			if (memOffsetKhz.HasValue && memOffsetKhz.GetValueOrDefault() == 484000)
			{
				int? memLastCleanKhz = result.MemLastCleanKhz;
				if (memLastCleanKhz.HasValue && memLastCleanKhz.GetValueOrDefault() == 570000 && assembled17.FinalOffKhz == 484000 && !assembled17.Slower && !VramSweepRules.GainComplete(3, bv) && !VramSweepRules.MeasuredSlower(-1.2, 3, bv))
				{
					num11 = ((GpuTuneService.MemGainLogText(Gain(-1.2, 3, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CTb()), bv) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ctt()) ? 1 : 0);
					goto IL_2efd;
				}
			}
		}
		num11 = 0;
		goto IL_2efd;
		IL_4507:
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(7, 2);
		(float?, int, bool, bool, bool, bool, bool) tuple51;
		defaultInterpolatedStringHandler.AppendFormatted(tuple51);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cut());
		int reference2;
		defaultInterpolatedStringHandler.AppendFormatted(reference2);
		string text19;
		int num12;
		Chk(text19, (byte)num12 != 0, defaultInterpolatedStringHandler.ToStringAndClear());
		int calls8;
		(float?, int, bool, bool, bool, bool, bool) tuple52 = Run(new(bool, float?, long)[4]
		{
			(true, 86f, 8000L),
			(true, 87f, 16000L),
			(true, 88f, 24000L),
			(true, 89f, 32000L)
		}, 85f, out calls8);
		string text20 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CVE();
		int num13;
		if (tuple52.Item2 == 4)
		{
			(num6, _, _, _, _, _, _) = tuple52;
			if (num6.HasValue && num6.GetValueOrDefault() == 89f && tuple52.Item7 && calls8 == 4)
			{
				num13 = ((VramSweepRules.UsableStockC(tuple52.Item1, tuple52.Item3, tuple52.Item5, tuple52.Item6, tuple52.Item7).GetValueOrDefault() == 89f) ? 1 : 0);
				goto IL_3efe;
			}
		}
		num13 = 0;
		goto IL_3efe;
		IL_11a4:
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(46, 5);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CtW());
		defaultInterpolatedStringHandler.AppendFormatted(assembled18.FinalOffKhz);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eT());
		defaultInterpolatedStringHandler.AppendFormatted(assembled18.LastCleanKhz);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CtP());
		defaultInterpolatedStringHandler.AppendFormatted(assembled18.Band);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ctu());
		defaultInterpolatedStringHandler.AppendFormatted(assembled18.Slower);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.asa());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ctw());
		defaultInterpolatedStringHandler.AppendFormatted(assembled17.Band);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aKG());
		string text21;
		int num14;
		Chk(text21, (byte)num14 != 0, defaultInterpolatedStringHandler.ToStringAndClear());
		(string Band, int Last, bool ArmsStickyVeto) tuple54 = Store(assembled17);
		string item44 = tuple54.Band;
		int item45 = tuple54.Last;
		bool item46 = tuple54.ArmsStickyVeto;
		(string Band, int Last, bool ArmsStickyVeto) tuple55 = Store(assembled18);
		string item47 = tuple55.Band;
		int item48 = tuple55.Last;
		bool item49 = tuple55.ArmsStickyVeto;
		string text22 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CtX();
		bool item50 = item44 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bKL() && item45 == 570000 && !item46 && item47 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CTK() && item48 == 570000 && item49;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(52, 6);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ctx());
		defaultInterpolatedStringHandler.AppendFormatted(item44);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CtY());
		defaultInterpolatedStringHandler.AppendFormatted(item45);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cty());
		defaultInterpolatedStringHandler.AppendFormatted(item46);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CtZ());
		defaultInterpolatedStringHandler.AppendFormatted(item47);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CtY());
		defaultInterpolatedStringHandler.AppendFormatted(item48);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cty());
		defaultInterpolatedStringHandler.AppendFormatted(item49);
		Chk(text22, item50, defaultInterpolatedStringHandler.ToStringAndClear());
		string text23 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ctz();
		bool item51 = new int[4] { 0, 1, 2, 3 }.All((int p) => !VramSweepRules.MeasuredSlower(-1.2, p, bv) && !VramSweepRules.GainComplete(p, bv)) && VramSweepRules.MeasuredSlower(-1.2, 4, bv) && VramSweepRules.MeasuredSlower(-1.2, 5, bv) && new string[4]
		{
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CUA(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CUa(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CUB(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CTb()
		}.All((string w) => GpuTuneService.MemGainLogText(Gain(-1.2, 0, w), bv).StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dpN() + w, StringComparison.Ordinal)) && VramSweepRules.GainBand(-1.2, slower: false, 2) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bKL() && VramSweepRules.GainBand(-1.2, slower: true, 4) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CTK();
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(34, 3);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CUb());
		defaultInterpolatedStringHandler.AppendFormatted(string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG(), new int[4] { 0, 1, 2, 3 }.Select((int p) => VramSweepRules.MeasuredSlower(-1.2, p, bv))));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CUC());
		defaultInterpolatedStringHandler.AppendFormatted(VramSweepRules.MeasuredSlower(-1.2, 4, bv));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CUc());
		defaultInterpolatedStringHandler.AppendFormatted(bv.GainPairs);
		Chk(text23, item51, defaultInterpolatedStringHandler.ToStringAndClear());
		string text24 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CUD();
		bool item52 = VramSweepRules.MemOverCeiling(103f, 96f, bv) && VramSweepRules.MemOverCeiling(102f, 96f, bv) && !VramSweepRules.MemOverCeiling(101f, 96f, bv) && !VramSweepRules.MemOverCeiling(null, 96f, bv) && VramSweepRules.MemOverCeiling(90f, null, bv) && !VramSweepRules.MemOverCeiling(89f, null, bv);
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(19, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CUd());
		defaultInterpolatedStringHandler.AppendFormatted(VramSweepRules.MemCeilingC(96f, bv));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bAi());
		defaultInterpolatedStringHandler.AppendFormatted(VramSweepRules.MemCeilingC(null, bv));
		Chk(text24, item52, defaultInterpolatedStringHandler.ToStringAndClear());
		TuneCtx item53 = DriveVram(MemCard with
		{
			MemStockC = 98f
		}, T(98f), mut).Ctx;
		string text25 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CUE();
		vram = item53.Vram;
		int num15;
		if (vram.HasValue)
		{
			VramPhase.Outcome valueOrDefault4 = vram.GetValueOrDefault();
			if (valueOrDefault4.StopReason == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.baY() && valueOrDefault4.LastCleanKhz == 760000 && valueOrDefault4.StepsTested == 8)
			{
				num15 = ((valueOrDefault4.CleanSteps == 8) ? 1 : 0);
				goto IL_170d;
			}
		}
		num15 = 0;
		goto IL_170d;
		IL_170d:
		Chk(text25, (byte)num15 != 0, O(item53.Vram));
		EngineTuning value4 = Plan((_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CUe(), 95.0));
		(TuneOutcome Out, TuneCtx Ctx, SimPort Sim) tuple56 = DriveVram(MemCard with
		{
			MemStockC = 98f
		}, T(98f, value4), mut);
		TuneCtx item54 = tuple56.Ctx;
		SimPort item55 = tuple56.Sim;
		(TuneOutcome Out, TuneCtx Ctx, SimPort Sim) tuple57 = DriveVram(MemCard with
		{
			MemStockC = 96f,
			MemCPerBench = 1f
		}, T(96f, value4), mut);
		TuneCtx item56 = tuple57.Ctx;
		SimPort item57 = tuple57.Sim;
		string text26 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CUF();
		vram = item54.Vram;
		int num16;
		if (vram.HasValue)
		{
			VramPhase.Outcome valueOrDefault5 = vram.GetValueOrDefault();
			if (valueOrDefault5.StopReason == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ctc() && valueOrDefault5.StepsTested == 0 && item55.MemBenches == 0 && NoMemWrite(item55))
			{
				vram = item56.Vram;
				if (vram.HasValue)
				{
					valueOrDefault5 = vram.GetValueOrDefault();
					if (valueOrDefault5.StopReason == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ctc() && valueOrDefault5.StepsTested == 0 && item57.MemBenches == 0)
					{
						num16 = (NoMemWrite(item57) ? 1 : 0);
						goto IL_1cbb;
					}
				}
			}
		}
		num16 = 0;
		goto IL_1cbb;
		IL_18a1:
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(14, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cto());
		VramResultAssembler.Assembled assembled19;
		TuneResult result2 = assembled19.Result;
		string value5;
		if ((object)result2 == null)
		{
			value5 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ke();
		}
		else
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler3 = new DefaultInterpolatedStringHandler(12, 2);
			defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BQc());
			defaultInterpolatedStringHandler3.AppendFormatted(result2.MemOffsetKhz);
			defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CtP());
			defaultInterpolatedStringHandler3.AppendFormatted(result2.MemGainBand);
			defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aKG());
			value5 = defaultInterpolatedStringHandler3.ToStringAndClear();
		}
		defaultInterpolatedStringHandler.AppendFormatted(value5);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ctr());
		defaultInterpolatedStringHandler.AppendFormatted(GpuTuneService.MemGainLogText(Gain(0.0, 4, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bay()), bv));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aKG());
		string text27;
		int num17;
		Chk(text27, (byte)num17 != 0, defaultInterpolatedStringHandler.ToStringAndClear());
		TuneCtx tuneCtx2 = new TuneCtx();
		SimPort simPort2 = new SimPort(MemCard with
		{
			MemStockC = 96f,
			MemCPerBench = 0.2f
		});
		TunePump.Drive(tuneCtx2, GpuTuneService.MemRun(tuneCtx2, T(96f), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BwZ(), null), new LiveCardSink(simPort2));
		string text28 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CtS();
		vram = tuneCtx2.Vram;
		int num18;
		if (vram.HasValue)
		{
			VramPhase.Outcome valueOrDefault6 = vram.GetValueOrDefault();
			if (valueOrDefault6.StopReason == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.baY() && valueOrDefault6.StepsTested == 8 && valueOrDefault6.CleanSteps == 8 && valueOrDefault6.LastCleanKhz == 760000)
			{
				vramGain = tuneCtx2.VramGain;
				if (vramGain.HasValue)
				{
					VramGainPhase.Outcome valueOrDefault7 = vramGain.GetValueOrDefault();
					if (valueOrDefault7.Pairs == 4 && valueOrDefault7.Why == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bay() && simPort2.MemBenches == 16 && VramSweepRules.MemCeilingC(null, bv) == 90f)
					{
						num18 = ((VramSweepRules.MemCeilingC(96f, bv) == 102f) ? 1 : 0);
						goto IL_465f;
					}
				}
			}
		}
		num18 = 0;
		goto IL_465f;
		IL_1b59:
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(17, 3);
		defaultInterpolatedStringHandler.AppendFormatted(O(item39.Vram));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CQV());
		defaultInterpolatedStringHandler.AppendFormatted(VramSweepRules.MemCeilingC(92f, bv));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CTD());
		defaultInterpolatedStringHandler.AppendFormatted(Ev(recordingEffects));
		Chk(text10, (byte)num4 != 0, defaultInterpolatedStringHandler.ToStringAndClear());
		TuneCtx item58 = DriveVram(MemCard with
		{
			MemStockC = 92f
		}, T(null), mut).Ctx;
		string text29 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CtK();
		vram = item58.Vram;
		int num19;
		if (vram.HasValue)
		{
			VramPhase.Outcome valueOrDefault8 = vram.GetValueOrDefault();
			if (valueOrDefault8.StopReason == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CTb() && valueOrDefault8.LastCleanKhz == 0 && valueOrDefault8.StepsTested == 1 && valueOrDefault8.CleanSteps == 0)
			{
				num19 = ((VramSweepRules.Judge(benchOk: true, 0L, 400.95, 0.0, 92f, bv) == VramSweepRules.Step.StopMemHot) ? 1 : 0);
				goto IL_30d3;
			}
		}
		num19 = 0;
		goto IL_30d3;
		IL_1cbb:
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(40, 5);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CUf());
		defaultInterpolatedStringHandler.AppendFormatted(O(item54.Vram));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.COm());
		defaultInterpolatedStringHandler.AppendFormatted(item55.MemBenches);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CUG());
		defaultInterpolatedStringHandler.AppendFormatted(string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kc(), item55.Applied));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CUg());
		defaultInterpolatedStringHandler.AppendFormatted(O(item56.Vram));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.COm());
		defaultInterpolatedStringHandler.AppendFormatted(item57.MemBenches);
		Chk(text26, (byte)num16 != 0, defaultInterpolatedStringHandler.ToStringAndClear());
		(TuneOutcome Out, TuneCtx Ctx, SimPort Sim) tuple58 = DriveVram(MemCard with
		{
			MemStockC = 105f
		}, T(105f), mut);
		TuneCtx item59 = tuple58.Ctx;
		SimPort item60 = tuple58.Sim;
		vram = item59.Vram;
		VramResultAssembler.Assembled assembled20 = ((!vram.HasValue) ? default(VramResultAssembler.Assembled) : VramResultAssembler.Assemble(vram.GetValueOrDefault(), null, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BwZ(), null, 760000, 95000, mut));
		VramResultAssembler.Assembled assembled21 = assembled20;
		TuneCtx tuneCtx3 = new TuneCtx();
		SimPort simPort3 = new SimPort(MemCard with
		{
			MemStockC = 105f
		});
		TunePump.Drive(tuneCtx3, GpuTuneService.MemRun(tuneCtx3, T(105f), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BwZ(), null), new LiveCardSink(simPort3));
		string text30 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CUH();
		vram = item59.Vram;
		int num20;
		if (vram.HasValue)
		{
			VramPhase.Outcome valueOrDefault9 = vram.GetValueOrDefault();
			if (valueOrDefault9.StopReason == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ctc() && valueOrDefault9.StepsTested == 0 && valueOrDefault9.LastCleanKhz == 0 && item60.MemBenches == 0 && NoMemWrite(item60))
			{
				result = assembled21.Result;
				if ((object)result != null)
				{
					int? memOffsetKhz2 = result.MemOffsetKhz;
					if (memOffsetKhz2.HasValue && memOffsetKhz2.GetValueOrDefault() == 0)
					{
						int? memLastCleanKhz2 = result.MemLastCleanKhz;
						if (memLastCleanKhz2.HasValue && memLastCleanKhz2.GetValueOrDefault() == 0)
						{
							int? memValidatedMin = result.MemValidatedMin;
							if (memValidatedMin.HasValue && memValidatedMin.GetValueOrDefault() == 0)
							{
								bool? memBoundaryUnknown = result.MemBoundaryUnknown;
								if (memBoundaryUnknown.HasValue && !memBoundaryUnknown.GetValueOrDefault() && result.MemProfile == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BwZ() && assembled21.FinalOffKhz == 0)
								{
									vram = tuneCtx3.Vram;
									if (vram.HasValue && vram.GetValueOrDefault().StopReason == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ctc() && !tuneCtx3.VramGain.HasValue && simPort3.MemBenches == 0)
									{
										num20 = (NoMemWrite(simPort3) ? 1 : 0);
										goto IL_219b;
									}
								}
							}
						}
					}
				}
			}
		}
		num20 = 0;
		goto IL_219b;
		IL_3efe:
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(7, 2);
		defaultInterpolatedStringHandler.AppendFormatted(tuple52);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cut());
		defaultInterpolatedStringHandler.AppendFormatted(calls8);
		Chk(text20, (byte)num13 != 0, defaultInterpolatedStringHandler.ToStringAndClear());
		EngineTuning value6 = Plan((_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CUe(), 90.0));
		SimPort.Spec s2 = MemCard with
		{
			MemStockC = 84f,
			MemCPerBench = 2f
		};
		(TuneCtx, SimPort) tuple59 = Head(s2, mut);
		string text31 = VramKey(tuple59.Item1.Vram, null, mut);
		(int, float?, TuneCtx, SimPort) tuple60 = Chain(s2, isAmd: false, value6, mut);
		string text32 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CVe();
		int num21;
		if (tuple60.Item1 == 0)
		{
			num6 = tuple60.Item2;
			if (!num6.HasValue && VramKey(tuple60.Item3.Vram, value6, mut) == text31 && tuple60.Item4.MemBenches == tuple59.Item2.MemBenches)
			{
				vram = tuple59.Item1.Vram;
				if (vram.HasValue)
				{
					VramPhase.Outcome valueOrDefault10 = vram.GetValueOrDefault();
					if (valueOrDefault10.StopReason == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CTb() && valueOrDefault10.LastCleanKhz == 95000 && valueOrDefault10.StepsTested == 2)
					{
						num21 = ((valueOrDefault10.CleanSteps == 1) ? 1 : 0);
						goto IL_341d;
					}
				}
				num21 = 0;
				goto IL_341d;
			}
		}
		num21 = 0;
		goto IL_341d;
		IL_219b:
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(39, 5);
		defaultInterpolatedStringHandler.AppendFormatted(O(item59.Vram));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.COm());
		defaultInterpolatedStringHandler.AppendFormatted(item60.MemBenches);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kk());
		TuneResult result3 = assembled21.Result;
		string value7;
		if ((object)result3 == null)
		{
			value7 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ke();
		}
		else
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler4 = new DefaultInterpolatedStringHandler(10, 2);
			defaultInterpolatedStringHandler4.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BQc());
			defaultInterpolatedStringHandler4.AppendFormatted(result3.MemOffsetKhz);
			defaultInterpolatedStringHandler4.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eT());
			defaultInterpolatedStringHandler4.AppendFormatted(result3.MemLastCleanKhz);
			value7 = defaultInterpolatedStringHandler4.ToStringAndClear();
		}
		defaultInterpolatedStringHandler.AppendFormatted(value7);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Coz());
		defaultInterpolatedStringHandler.AppendFormatted((!tuneCtx3.VramGain.HasValue) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ke() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZU());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CUh());
		defaultInterpolatedStringHandler.AppendFormatted(simPort3.MemBenches);
		Chk(text30, (byte)num20 != 0, defaultInterpolatedStringHandler.ToStringAndClear());
		(TuneOutcome Out, TuneCtx Ctx, SimPort Sim) tuple61 = DriveVram(MemCard with
		{
			MemStockC = 105f
		}, T(92f), mut);
		TuneCtx item61 = tuple61.Ctx;
		SimPort item62 = tuple61.Sim;
		TuneCtx tuneCtx4 = new TuneCtx();
		SimPort simPort4 = new SimPort(MemCard with
		{
			MemStockC = 92f
		});
		TunePump.Drive(tuneCtx4, GpuTuneService.MemRun(tuneCtx4, T(92f), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BwZ(), null), new LiveCardSink(simPort4));
		vram = tuneCtx4.Vram;
		VramResultAssembler.Assembled assembled22 = ((!vram.HasValue) ? default(VramResultAssembler.Assembled) : VramResultAssembler.Assemble(vram.GetValueOrDefault(), tuneCtx4.VramGain, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BwZ(), null, 760000, 95000, mut));
		VramResultAssembler.Assembled assembled23 = assembled22;
		string text33 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CUI();
		vram = item61.Vram;
		bool item63 = vram.HasValue && vram.GetValueOrDefault().StepsTested > 0 && item62.MemBenches > 0 && item62.Applied.Any((string x) => x.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fCc(), StringComparison.Ordinal)) && tuneCtx4.VramGain.HasValue && (object)assembled23.Result != null && simPort4.MemBenches > 0;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(23, 4);
		defaultInterpolatedStringHandler.AppendFormatted(O(item61.Vram));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.COm());
		defaultInterpolatedStringHandler.AppendFormatted(item62.MemBenches);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Coz());
		defaultInterpolatedStringHandler.AppendFormatted((!tuneCtx4.VramGain.HasValue) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ke() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZU());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kk());
		defaultInterpolatedStringHandler.AppendFormatted(((object)assembled23.Result == null) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ke() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZU());
		Chk(text33, item63, defaultInterpolatedStringHandler.ToStringAndClear());
		(int, int, string) tuple62 = Settle(MemCard with
		{
			MemStockC = 105f
		}, T(105f), mut);
		string text34 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CUi();
		(int, int, string) tuple63 = tuple62;
		bool item64 = tuple63.Item1 == 0 && tuple63.Item2 == 0 && tuple63.Item3 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ctc();
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(32, 3);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CUJ());
		defaultInterpolatedStringHandler.AppendFormatted(tuple62.Item1);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eT());
		defaultInterpolatedStringHandler.AppendFormatted(tuple62.Item2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BJp());
		defaultInterpolatedStringHandler.AppendFormatted(tuple62.Item3);
		Chk(text34, item64, defaultInterpolatedStringHandler.ToStringAndClear());
		(int, int, string) tuple64 = Settle(MemCard with
		{
			MemStockC = 104f,
			MemCPerBench = 1f
		}, T(104f), mut);
		string text35 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CUj();
		tuple63 = tuple64;
		bool item65 = tuple63.Item1 == 475000 && tuple63.Item2 == 570000 && tuple63.Item3 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CTb() && VramSweepRules.MemCeilingC(104f, bv) == 105f && !VramSweepRules.StockTooHot(104f, bv);
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(32, 3);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CUJ());
		defaultInterpolatedStringHandler.AppendFormatted(tuple64.Item1);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eT());
		defaultInterpolatedStringHandler.AppendFormatted(tuple64.Item2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BJp());
		defaultInterpolatedStringHandler.AppendFormatted(tuple64.Item3);
		Chk(text35, item65, defaultInterpolatedStringHandler.ToStringAndClear());
		(int, int, string) tuple65 = Settle(MemCard with
		{
			MemStockC = 98f,
			MemCPerBench = 1f
		}, T(98f), mut);
		string text36 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CUK();
		tuple63 = tuple65;
		bool item66 = tuple63.Item1 == 403000 && tuple63.Item2 == 475000 && tuple63.Item3 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CTb();
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(15, 3);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BQc());
		defaultInterpolatedStringHandler.AppendFormatted(tuple65.Item1);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eT());
		defaultInterpolatedStringHandler.AppendFormatted(tuple65.Item2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BJp());
		defaultInterpolatedStringHandler.AppendFormatted(tuple65.Item3);
		Chk(text36, item66, defaultInterpolatedStringHandler.ToStringAndClear());
		(int, int, string) tuple66 = Settle(MemCard with
		{
			MemCrashAtKhz = 95000
		}, T(null), mut);
		string text37 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CUk();
		tuple63 = tuple66;
		bool item67 = tuple63.Item1 == 0 && tuple63.Item2 == 0 && tuple63.Item3 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CEz() && VramSweepRules.MemRunMeasuredNothing(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CTb(), 0) && !VramSweepRules.MemRunMeasuredNothing(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CTb(), 1) && !VramSweepRules.MemRunMeasuredNothing(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ctc(), 0) && new string[6]
		{
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CEz(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CTr(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CTJ(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CBi(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.baY(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bBB()
		}.All((string x) => !VramSweepRules.MemRunMeasuredNothing(x, 0));
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(15, 3);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BQc());
		defaultInterpolatedStringHandler.AppendFormatted(tuple66.Item1);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eT());
		defaultInterpolatedStringHandler.AppendFormatted(tuple66.Item2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BJp());
		defaultInterpolatedStringHandler.AppendFormatted(tuple66.Item3);
		Chk(text37, item67, defaultInterpolatedStringHandler.ToStringAndClear());
		SimPort.Spec spec5 = MemCard with
		{
			MemStockC = 70f
		};
		num6 = 70f;
		(int, int, string) tuple67 = Settle(spec5, new VramPhase.Setup(95000, 0, 95000, null, num6), mut);
		string text38 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CUL();
		tuple63 = tuple67;
		bool item68 = tuple63.Item1 == 475000 && tuple63.Item2 == 570000 && tuple63.Item3 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bBB();
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(15, 3);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BQc());
		defaultInterpolatedStringHandler.AppendFormatted(tuple67.Item1);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eT());
		defaultInterpolatedStringHandler.AppendFormatted(tuple67.Item2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BJp());
		defaultInterpolatedStringHandler.AppendFormatted(tuple67.Item3);
		Chk(text38, item68, defaultInterpolatedStringHandler.ToStringAndClear());
		SimPort.Spec spec6 = MemCard with
		{
			MemStockC = 64f,
			MemCPer100Mhz = 0.4f
		};
		TuneCtx item69 = DriveVram(spec6, S(64f), mut).Ctx;
		TuneCtx item70 = DriveVram(spec6, S(null), mut).Ctx;
		string text39 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CUl();
		vram = item69.Vram;
		int num22;
		if (vram.HasValue)
		{
			VramPhase.Outcome valueOrDefault11 = vram.GetValueOrDefault();
			if (valueOrDefault11.StopReason == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.baY() && valueOrDefault11.LastCleanKhz == 1000000 && valueOrDefault11.StepsTested == 8 && item69.Vram == item70.Vram)
			{
				num22 = ((VramSweepRules.MemCeilingC(64f, bv) == 90f) ? 1 : 0);
				goto IL_31d3;
			}
		}
		num22 = 0;
		goto IL_31d3;
		IL_4aeb:
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(4, 2);
		TuneCtx item71;
		defaultInterpolatedStringHandler.AppendFormatted(O(item71.Vram));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Csx());
		VramResultAssembler.Assembled assembled24;
		defaultInterpolatedStringHandler.AppendFormatted(assembled24.Bandwidth);
		string text40;
		int num23;
		Chk(text40, (byte)num23 != 0, defaultInterpolatedStringHandler.ToStringAndClear());
		string text41 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cub();
		TuneCtx item72;
		vram = item72.Vram;
		VramResultAssembler.Assembled assembled25;
		int num24;
		if (vram.HasValue)
		{
			VramPhase.Outcome valueOrDefault12 = vram.GetValueOrDefault();
			if (valueOrDefault12.StopReason == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CTb() && valueOrDefault12.StepsTested == 2 && valueOrDefault12.CleanSteps == 1 && valueOrDefault12.LastCleanKhz == 95000 && assembled25.Bandwidth == VramSweepRules.BandwidthResponse.NotJudgeable)
			{
				num24 = ((GpuTuneService.MemBandwidthNote(assembled25.LastCleanKhz, assembled25.Bandwidth) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CuC()) ? 1 : 0);
				goto IL_5ecc;
			}
		}
		num24 = 0;
		goto IL_5ecc;
		IL_2cd4:
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(15, 3);
		TuneCtx tuneCtx5;
		defaultInterpolatedStringHandler.AppendFormatted(O(tuneCtx5.Vram));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Coz());
		vramGain = tuneCtx5.VramGain;
		string value8;
		if (vramGain.HasValue)
		{
			VramGainPhase.Outcome valueOrDefault13 = vramGain.GetValueOrDefault();
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler5 = new DefaultInterpolatedStringHandler(11, 2);
			defaultInterpolatedStringHandler5.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CEu());
			defaultInterpolatedStringHandler5.AppendFormatted(valueOrDefault13.Pairs);
			defaultInterpolatedStringHandler5.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BJp());
			defaultInterpolatedStringHandler5.AppendFormatted(valueOrDefault13.Why);
			value8 = defaultInterpolatedStringHandler5.ToStringAndClear();
		}
		else
		{
			value8 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ke();
		}
		defaultInterpolatedStringHandler.AppendFormatted(value8);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.COm());
		SimPort simPort5;
		defaultInterpolatedStringHandler.AppendFormatted(simPort5.MemBenches);
		string text42;
		int num25;
		Chk(text42, (byte)num25 != 0, defaultInterpolatedStringHandler.ToStringAndClear());
		string text43 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ctm();
		VramResultAssembler.Assembled assembled26;
		result = assembled26.Result;
		int num26;
		if ((object)result != null)
		{
			int? memOffsetKhz3 = result.MemOffsetKhz;
			if (memOffsetKhz3.HasValue && memOffsetKhz3.GetValueOrDefault() == 403000)
			{
				int? memLastCleanKhz3 = result.MemLastCleanKhz;
				if (memLastCleanKhz3.HasValue && memLastCleanKhz3.GetValueOrDefault() == 475000 && result.MemGainBand == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX() && assembled26.FinalOffKhz == 403000 && !assembled26.Slower && !new string[4]
				{
					_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bKL(),
					_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CtN(),
					_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ctn(),
					_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CTK()
				}.Contains<string>(assembled26.Result.MemGainBand) && !VramSweepRules.GainMeasured(0) && VramSweepRules.GainBand(0.0, slower: false, 0) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX())
				{
					num26 = ((GpuTuneService.MemGainLogText(tuneCtx5.VramGain, bv) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CtO()) ? 1 : 0);
					goto IL_484a;
				}
			}
		}
		num26 = 0;
		goto IL_484a;
		IL_2efd:
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(38, 5);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CtU());
		defaultInterpolatedStringHandler.AppendFormatted(assembled17.FinalOffKhz);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eT());
		defaultInterpolatedStringHandler.AppendFormatted(assembled17.LastCleanKhz);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CtP());
		defaultInterpolatedStringHandler.AppendFormatted(assembled17.Band);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ctu());
		defaultInterpolatedStringHandler.AppendFormatted(assembled17.Slower);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ctr());
		defaultInterpolatedStringHandler.AppendFormatted(GpuTuneService.MemGainLogText(Gain(-1.2, 3, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CTb()), bv));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aKG());
		Chk(text18, (byte)num11 != 0, defaultInterpolatedStringHandler.ToStringAndClear());
		text21 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CtV();
		result = assembled18.Result;
		if ((object)result != null)
		{
			int? memOffsetKhz4 = result.MemOffsetKhz;
			if (memOffsetKhz4.HasValue && memOffsetKhz4.GetValueOrDefault() == 0)
			{
				int? memLastCleanKhz4 = result.MemLastCleanKhz;
				if (memLastCleanKhz4.HasValue && memLastCleanKhz4.GetValueOrDefault() == 570000 && result.MemGainBand == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CTK() && assembled18.FinalOffKhz == 0 && assembled18.Slower && VramSweepRules.GainComplete(4, bv) && VramSweepRules.MeasuredSlower(-1.2, 4, bv))
				{
					num14 = ((GpuTuneService.MemGainLogText(Gain(-1.2, 4, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bay()), bv) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ctv()) ? 1 : 0);
					goto IL_11a4;
				}
			}
		}
		num14 = 0;
		goto IL_11a4;
		IL_30d3:
		Chk(text29, (byte)num19 != 0, O(item58.Vram));
		RecordingEffects recordingEffects2 = new RecordingEffects();
		TuneCtx item73 = DriveVram(MemCard with
		{
			MemStockC = 92f,
			MemCPerBench = 1f
		}, T(92f), mut, recordingEffects2).Ctx;
		string text44 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ctk();
		vram = item73.Vram;
		int num27;
		if (vram.HasValue)
		{
			VramPhase.Outcome valueOrDefault14 = vram.GetValueOrDefault();
			if (valueOrDefault14.StopReason == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CTb() && valueOrDefault14.LastCleanKhz == 475000 && valueOrDefault14.StepsTested == 6 && valueOrDefault14.CleanSteps == 5)
			{
				num27 = (recordingEffects2.Events.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CtL()) ? 1 : 0);
				goto IL_4197;
			}
		}
		num27 = 0;
		goto IL_4197;
		IL_31d3:
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(25, 3);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CUM());
		defaultInterpolatedStringHandler.AppendFormatted(O(item69.Vram));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CUm());
		defaultInterpolatedStringHandler.AppendFormatted(O(item70.Vram));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CQV());
		defaultInterpolatedStringHandler.AppendFormatted(VramSweepRules.MemCeilingC(64f, bv));
		Chk(text39, (byte)num22 != 0, defaultInterpolatedStringHandler.ToStringAndClear());
		TuneCtx item74 = DriveVram(MemCard with
		{
			MemStockC = 92f
		}, T(null), mut).Ctx;
		TuneCtx item75 = DriveVram(MemCard with
		{
			MemStockC = 92f
		}, T(float.NaN), mut).Ctx;
		string text45 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CUN();
		VramPhase.Outcome? vram2 = item74.Vram;
		int num28;
		if (vram2.HasValue)
		{
			VramPhase.Outcome valueOrDefault15 = vram2.GetValueOrDefault();
			if (valueOrDefault15.StopReason == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CTb() && valueOrDefault15.LastCleanKhz == 0 && valueOrDefault15.StepsTested == 1 && item75.Vram == item74.Vram)
			{
				num28 = (new float?[5]
				{
					null,
					float.NaN,
					0f,
					-5f,
					float.PositiveInfinity
				}.All((float? s) => VramSweepRules.MemCeilingC(s, bv) == 90f && !VramSweepRules.StockTooHot(s, bv)) ? 1 : 0);
				goto IL_66e0;
			}
		}
		num28 = 0;
		goto IL_66e0;
		IL_341d:
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(32, 5);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CVF());
		defaultInterpolatedStringHandler.AppendFormatted(tuple60.Item1);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.COm());
		defaultInterpolatedStringHandler.AppendFormatted(tuple60.Item4.MemBenches);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
		defaultInterpolatedStringHandler.AppendFormatted(tuple59.Item2.MemBenches);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CVf());
		defaultInterpolatedStringHandler.AppendFormatted(text31);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CVG());
		defaultInterpolatedStringHandler.AppendFormatted(VramKey(tuple60.Item3.Vram, value6, mut));
		Chk(text32, (byte)num21 != 0, defaultInterpolatedStringHandler.ToStringAndClear());
		(int, float?, TuneCtx, SimPort) tuple68 = Chain(s2, isAmd: false, null, mut);
		string text46 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CVg();
		int num29;
		if (tuple68.Item1 == 2 && tuple68.Item2.GetValueOrDefault() == 90f && VramSweepRules.MemCeilingC(90f, bv) == 96f && VramKey(tuple68.Item3.Vram, null, mut) != text31)
		{
			vram = tuple68.Item3.Vram;
			if (vram.HasValue)
			{
				VramPhase.Outcome valueOrDefault16 = vram.GetValueOrDefault();
				if (valueOrDefault16.StopReason == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CTb() && valueOrDefault16.LastCleanKhz == 190000 && valueOrDefault16.StepsTested == 3)
				{
					num29 = ((valueOrDefault16.CleanSteps == 2) ? 1 : 0);
					goto IL_42c6;
				}
			}
			num29 = 0;
		}
		else
		{
			num29 = 0;
		}
		goto IL_42c6;
		IL_35e8:
		string text47;
		int num30;
		List<string> list11;
		string text48;
		Chk(text47, (byte)num30 != 0, (list11.Count == 0) ? text48 : string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BCK(), list11));
		SimPort.Spec spec7;
		TuneCtx item76 = DriveVram(spec7, T(92f), mut).Ctx;
		TuneCtx item77 = DriveVram(spec7, T(105f), mut).Ctx;
		string text49 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CUQ();
		int num31;
		if (VramKey(item76.Vram, null, mut) != text48)
		{
			vram = item77.Vram;
			num31 = ((vram.HasValue && vram.GetValueOrDefault().StopReason == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ctc()) ? 1 : 0);
		}
		else
		{
			num31 = 0;
		}
		Chk(text49, (byte)num31 != 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CUq() + O(item76.Vram) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CUR() + O(item77.Vram));
		EngineTuning.VramT wide = bv with
		{
			MemTempRiseC = 20
		};
		string text50 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CUr();
		bool item78 = new float?[6] { 64f, 92f, 98f, 100f, 105f, 130f }.All((float? s) => VramSweepRules.MemCeilingC(s, wide) <= (float)bv.MemTempCeilingC) && VramSweepRules.MemCeilingC(98f, wide) == 105f && VramSweepRules.MemCeilingC(70f, wide) == 90f;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(7, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CUS());
		defaultInterpolatedStringHandler.AppendFormatted(VramSweepRules.MemCeilingC(98f, wide));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CUs());
		defaultInterpolatedStringHandler.AppendFormatted(VramSweepRules.MemCeilingC(70f, wide));
		Chk(text50, item78, defaultInterpolatedStringHandler.ToStringAndClear());
		Func<bool, int?, float?, float?> J = GpuTuneService.MemJunctionFrom;
		Func<bool, int?, bool> func = GpuTuneService.MemThrottledFrom;
		string text51 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CUT();
		bool item79 = J(arg1: true, 85, null).GetValueOrDefault() == 85f && func(arg1: true, 5) && VramSweepRules.Judge(benchOk: true, 0L, 400.0, 0.0, J(arg1: true, 85, null), bv, null, func(arg1: true, 5)) == VramSweepRules.Step.StopMemHot && VramSweepRules.MemCeilingC(null, bv) == 90f;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(32, 3);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CUt());
		defaultInterpolatedStringHandler.AppendFormatted(J(arg1: true, 85, null));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CUU());
		defaultInterpolatedStringHandler.AppendFormatted(func(arg1: true, 5));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CUu());
		defaultInterpolatedStringHandler.AppendFormatted(VramSweepRules.MemCeilingC(null, bv));
		Chk(text51, item79, defaultInterpolatedStringHandler.ToStringAndClear());
		string text52 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CUV();
		bool item80 = VramSweepRules.Judge(benchOk: true, 0L, 400.0, 0.0, J(arg1: true, 85, null), bv, null, func(arg1: true, 0)) == VramSweepRules.Step.Take && !func(arg1: true, 0) && !func(arg1: true, null) && !func(arg1: false, 5);
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(43, 3);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CUv());
		defaultInterpolatedStringHandler.AppendFormatted(func(arg1: true, 0));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CUW());
		defaultInterpolatedStringHandler.AppendFormatted(func(arg1: true, null));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CUw());
		defaultInterpolatedStringHandler.AppendFormatted(func(arg1: false, 5));
		Chk(text52, item80, defaultInterpolatedStringHandler.ToStringAndClear());
		List<int> list12 = new int[7] { 60, 70, 85, 89, 93, 104, 129 }.Where((int num3) => J(arg1: true, num3, null) != (float)num3).ToList();
		Chk(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CUX(), list12.Count == 0 && !J(arg1: true, 0, null).HasValue && !J(arg1: true, 130, null).HasValue && J(arg1: false, 93, 71f).GetValueOrDefault() == 71f && typeof(GpuTuneService).GetMember(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CUx(), BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic).Length == 0, (list12.Count == 0) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CUY() : string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG(), list12));
		RecordingEffects recordingEffects3 = new RecordingEffects();
		TuneCtx item81 = DriveVram(MemCard with
		{
			MemStockC = 85f,
			MemThrottleFromBench = 2
		}, T(null), mut, recordingEffects3).Ctx;
		(int, string, float?) tuple69 = recordingEffects3.MemSteps.FirstOrDefault(((int OffKhz, string Verdict, float? MemC) x) => x.Verdict == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CTb());
		string text53 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CUy();
		vram = item81.Vram;
		int num32;
		if (vram.HasValue)
		{
			VramPhase.Outcome valueOrDefault17 = vram.GetValueOrDefault();
			if (valueOrDefault17.StopReason == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CTb() && valueOrDefault17.StepsTested == 2 && valueOrDefault17.CleanSteps == 1 && valueOrDefault17.LastCleanKhz == 95000 && tuple69.Item3.GetValueOrDefault() == 85f)
			{
				num32 = (recordingEffects3.MemSteps.All(((int OffKhz, string Verdict, float? MemC) x) => x.MemC.GetValueOrDefault() == 85f) ? 1 : 0);
				goto IL_2088;
			}
		}
		num32 = 0;
		goto IL_2088;
		IL_3ddb:
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(26, 4);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CVF());
		(int, float?, TuneCtx, SimPort) tuple70;
		defaultInterpolatedStringHandler.AppendFormatted(tuple70.Item1);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CoS());
		defaultInterpolatedStringHandler.AppendFormatted(tuple70.Item2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CVh());
		(TuneCtx, SimPort) tuple71;
		defaultInterpolatedStringHandler.AppendFormatted(O(tuple71.Item1.Vram));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CVI());
		defaultInterpolatedStringHandler.AppendFormatted(O(tuple70.Item3.Vram));
		string text54;
		int num33;
		Chk(text54, (byte)num33 != 0, defaultInterpolatedStringHandler.ToStringAndClear());
		SimPort.Spec s3;
		(int, float?, TuneCtx, SimPort) tuple72 = Chain(s3, isAmd: false, value6, mut);
		string text55 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CVi();
		int num34;
		if (tuple72.Item1 == 0)
		{
			num6 = tuple72.Item2;
			if (!num6.HasValue)
			{
				num34 = ((VramKey(tuple72.Item3.Vram, value6, mut) == VramKey(tuple71.Item1.Vram, null, mut)) ? 1 : 0);
				goto IL_6d15;
			}
		}
		num34 = 0;
		goto IL_6d15;
		IL_0114:
		string text56;
		int num35;
		TuneCtx item82;
		TuneCtx item83;
		Chk(text56, (byte)num35 != 0, O(item82.Vram) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.asa() + O(item83.Vram));
		(string, int, int, int, string) tuple73 = Ui(MemCard with
		{
			MemStockC = 104f,
			MemCPerBench = 1f
		}, T(104f), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BwZ(), mut);
		string text57;
		_003C_003Ef__AnonymousDelegate0<string, int, MeasurementFailure, string> G;
		string fail;
		Chk(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cug(), tuple73.Item5 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CTb() && tuple73.Item4 < 0 && tuple73.Item3 == 0 && tuple73.Item2 == 475000 && tuple73.Item1 == text57 && G(tuple73.Item5, tuple73.Item2) == fail && G(tuple73.Item5, tuple73.Item3) == text57, Lbl(tuple73));
		(string, int, int, int, string) tuple74 = Ui(MemCard with
		{
			MemStockC = 98f,
			MemCPerBench = 1f
		}, T(98f), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dQ(), mut);
		(string, int, int, int, string) tuple75 = Ui(MemCard with
		{
			MemStockC = 105f
		}, T(105f), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BwZ(), mut);
		(string, int, int, int, string) tuple76 = Ui(MemCard with
		{
			MemCrashAtKhz = 95000
		}, T(null), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BwZ(), mut);
		string text58 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CuH();
		bool item84 = tuple74.Item5 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CTb() && tuple74.Item4 == 0 && tuple74.Item3 == 475000 && tuple74.Item1 == fail && tuple75.Item5 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ctc() && tuple75.Item4 == 0 && tuple75.Item3 == 0 && tuple75.Item2 == 0 && tuple75.Item1 == text57 && tuple76.Item5 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CEz() && tuple76.Item4 == 0 && tuple76.Item3 == 0 && tuple76.Item2 == 0 && tuple76.Item1 == fail;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(22, 3);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cuh());
		defaultInterpolatedStringHandler.AppendFormatted(Lbl(tuple74));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CuI());
		defaultInterpolatedStringHandler.AppendFormatted(Lbl(tuple75));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cui());
		defaultInterpolatedStringHandler.AppendFormatted(Lbl(tuple76));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cY());
		Chk(text58, item84, defaultInterpolatedStringHandler.ToStringAndClear());
		GpuTuneService svc = (GpuTuneService)RuntimeHelpers.GetUninitializedObject(typeof(GpuTuneService));
		typeof(GpuTuneService).GetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CuJ()).SetValue(svc, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ctc());
		string lastMemStopReason = svc.LastMemStopReason;
		FieldInfo fieldInfo = (from f in typeof(GpuTuneService).GetFields(BindingFlags.Instance | BindingFlags.NonPublic)
			where f.FieldType == typeof(int)
			select f).FirstOrDefault(delegate(FieldInfo f)
		{
			f.SetValue(svc, 1);
			if (svc.IsRunning)
			{
				return true;
			}
			f.SetValue(svc, 0);
			return false;
		});
		int? num36 = -1;
		if ((object)fieldInfo != null)
		{
			using (new GpuIdentityBusyFixture(GpuIdentityBusyFixture.Pending))
			{
				if (!svc.IsRunning)
				{
					throw new InvalidOperationException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cuj());
				}
				GpuIdentityBusyFixture.Progress progress = new GpuIdentityBusyFixture.Progress();
				Task<int?> task = svc.RunMemOcAsync(progress);
				if (!task.IsCompleted)
				{
					throw new InvalidOperationException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CuK());
				}
				Chk(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cuk(), svc.IsRunning && task.IsCompleted && !task.GetAwaiter().GetResult().HasValue && svc.LastMemStopReason == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ctc() && progress.Lines.Count == 1 && !string.IsNullOrWhiteSpace(svc.LastStopNote) && progress.Lines[0] == svc.LastStopNote, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CuL());
			}
			using (new GpuIdentityBusyFixture(GpuIdentityBusyFixture.Known))
			{
				if (!svc.IsRunning)
				{
					throw new InvalidOperationException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cuj());
				}
				Task<int?> task2 = svc.RunMemOcAsync(new GpuIdentityBusyFixture.Progress());
				Chk(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cul(), svc.IsRunning && task2.IsCompleted, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CuM());
				if (!task2.IsCompleted)
				{
					throw new InvalidOperationException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cum());
				}
				num36 = task2.GetAwaiter().GetResult();
			}
		}
		string text59 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CuN();
		bool item85 = (object)fieldInfo != null && lastMemStopReason == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ctc() && G(lastMemStopReason, 0) == text57 && !num36.HasValue && svc.LastMemStopReason == null && G(svc.LastMemStopReason, 0) == fail;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(22, 3);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CHg());
		defaultInterpolatedStringHandler.AppendFormatted(lastMemStopReason);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CHh());
		defaultInterpolatedStringHandler.AppendFormatted(svc.LastMemStopReason ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ke());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kk());
		defaultInterpolatedStringHandler.AppendFormatted((!num36.HasValue) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ke() : num36.ToString());
		Chk(text59, item85, defaultInterpolatedStringHandler.ToStringAndClear());
		string text60 = GpuTuneService.MemNoOffsetText(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cun(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), 0, slower: false, 0.0, 0, GpuVendor.Nvidia);
		CultureInfo currentCulture = Thread.CurrentThread.CurrentCulture;
		Thread.CurrentThread.CurrentCulture = new CultureInfo(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aOC());
		string text61 = GpuTuneService.MemNoOffsetText(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ctc(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), 0, slower: false, 0.0, 0, GpuVendor.Nvidia, 105.5f, 105f);
		Thread.CurrentThread.CurrentCulture = currentCulture;
		Chk(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CuO(), !text61.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cuo(), StringComparison.Ordinal) && text60.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CuP(), StringComparison.Ordinal) && text61.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cup(), StringComparison.Ordinal) && text61.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CuQ(), StringComparison.Ordinal) && text61 != fail && text61 != text57, text61);
		tick = 7000;
		cap = bv.MemTempCeilingC;
		floor = bv.MemTempFloorC;
		rise = bv.MemTempRiseC;
		(float?, int, bool, bool, bool, bool, bool) tuple77 = Run(new(bool, float?, long)[4]
		{
			(true, 87f, 8000L),
			(true, 88.5f, 16000L),
			(true, 89f, 24000L),
			(true, 89.2f, 32000L)
		}, 85f, out i);
		string text62 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cuq();
		(num6, _, _, _, _, _, _) = tuple77;
		Chk(text62, num6.HasValue && num6.GetValueOrDefault() == 89.2f && tuple77.Item2 == 4 && tuple77.Item3 && !tuple77.Item4 && !tuple77.Item5 && !tuple77.Item6, $"{tuple77}");
		tuple43 = Run(new(bool, float?, long)[4]
		{
			(true, 88f, 3000L),
			(true, 88f, 6000L),
			(true, 88f, 9000L),
			(true, 88f, 12000L)
		}, 88f, out i);
		text11 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CuR();
		if (!tuple43.Item3 && tuple43.Item2 == 4)
		{
			(num6, _, _, _, _, _, _) = tuple43;
			if (num6.HasValue && num6.GetValueOrDefault() == 88f)
			{
				num5 = (tuple43.Item7 ? 1 : 0);
				goto IL_0b74;
			}
		}
		num5 = 0;
		goto IL_0b74;
		IL_40ac:
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(9, 2);
		TuneCtx item86;
		defaultInterpolatedStringHandler.AppendFormatted(O(item86.Vram));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CQV());
		EngineTuning value9;
		defaultInterpolatedStringHandler.AppendFormatted(VramSweepRules.MemCeilingC(88f, value9.Vram));
		string text63;
		int num37;
		Chk(text63, (byte)num37 != 0, defaultInterpolatedStringHandler.ToStringAndClear());
		SimPort.Spec spec8;
		TuneCtx item87 = DriveVram(spec8, T(88f), mut).Ctx;
		string text64 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CUP();
		vram = item87.Vram;
		int num38;
		if (vram.HasValue)
		{
			VramPhase.Outcome valueOrDefault18 = vram.GetValueOrDefault();
			if (valueOrDefault18.StopReason == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.baY())
			{
				num38 = ((valueOrDefault18.LastCleanKhz == 760000) ? 1 : 0);
				goto IL_6e49;
			}
		}
		num38 = 0;
		goto IL_6e49;
		IL_4197:
		Chk(text44, (byte)num27 != 0, O(item73.Vram) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CTD() + Ev(recordingEffects2));
		RecordingEffects recordingEffects4 = new RecordingEffects();
		TuneCtx item88 = DriveVram(MemCard with
		{
			MemStockC = 96f,
			MemCPerBench = 1f
		}, T(96f), mut, recordingEffects4).Ctx;
		string text65 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ctl();
		vram = item88.Vram;
		int num39;
		if (vram.HasValue)
		{
			VramPhase.Outcome valueOrDefault19 = vram.GetValueOrDefault();
			if (valueOrDefault19.StopReason == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CTb() && valueOrDefault19.LastCleanKhz == 475000 && valueOrDefault19.StepsTested == 6 && valueOrDefault19.CleanSteps == 5 && recordingEffects4.Events.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CtL()))
			{
				num39 = ((VramSweepRules.MemCeilingC(96f, bv) == 102f) ? 1 : 0);
				goto IL_5cb4;
			}
		}
		num39 = 0;
		goto IL_5cb4;
		IL_42c6:
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(14, 3);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CVF());
		defaultInterpolatedStringHandler.AppendFormatted(tuple68.Item1);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CoS());
		defaultInterpolatedStringHandler.AppendFormatted(tuple68.Item2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
		defaultInterpolatedStringHandler.AppendFormatted(O(tuple68.Item3.Vram));
		Chk(text46, (byte)num29 != 0, defaultInterpolatedStringHandler.ToStringAndClear());
		s3 = MemCard with
		{
			MemStockC = 84f,
			MemCPerBench = 1f
		};
		tuple71 = Head(s3, mut);
		tuple70 = Chain(s3, isAmd: false, null, mut);
		text54 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CVH();
		if (tuple70.Item1 == 4 && tuple70.Item2.GetValueOrDefault() == 89f && VramSweepRules.MemCeilingC(89f, bv) == 95f)
		{
			vram = tuple71.Item1.Vram;
			if (vram.HasValue)
			{
				VramPhase.Outcome valueOrDefault20 = vram.GetValueOrDefault();
				if (valueOrDefault20.StopReason == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CTb() && valueOrDefault20.CleanSteps == 4 && valueOrDefault20.LastCleanKhz == 380000)
				{
					vram = tuple70.Item3.Vram;
					if (vram.HasValue)
					{
						valueOrDefault20 = vram.GetValueOrDefault();
						if (valueOrDefault20.StopReason == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CTb() && valueOrDefault20.CleanSteps == 5 && valueOrDefault20.LastCleanKhz == 475000)
						{
							num33 = ((tuple70.Item3.Vram.Value.CleanSteps >= tuple71.Item1.Vram.Value.CleanSteps) ? 1 : 0);
							goto IL_3ddb;
						}
					}
				}
			}
		}
		num33 = 0;
		goto IL_3ddb;
		IL_0efb:
		string text66;
		int num40;
		TuneCtx item89;
		Chk(text66, (byte)num40 != 0, O(item89.Vram));
		Chk(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CuA(), !GpuTuneService.MemStockC(isAmd: true, 95f).HasValue && GpuTuneService.MemStockC(isAmd: false, 95f).GetValueOrDefault() == 95f, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cua());
		item71 = DriveVram(MemCard with
		{
			MemStockC = 85f,
			MemCPerBench = 5f
		}, T(null), mut).Ctx;
		item72 = DriveVram(MemCard with
		{
			MemStockC = 80f,
			MemCPerBench = 5f
		}, T(null), mut).Ctx;
		vram = item71.Vram;
		VramResultAssembler.Assembled assembled27 = ((!vram.HasValue) ? default(VramResultAssembler.Assembled) : VramResultAssembler.Assemble(vram.GetValueOrDefault(), null, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BwZ(), null, 760000, 95000, mut));
		assembled24 = assembled27;
		vram = item72.Vram;
		VramResultAssembler.Assembled assembled28 = ((!vram.HasValue) ? default(VramResultAssembler.Assembled) : VramResultAssembler.Assemble(vram.GetValueOrDefault(), null, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BwZ(), null, 760000, 95000, mut));
		assembled25 = assembled28;
		text40 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CuB();
		vram = item71.Vram;
		if (vram.HasValue)
		{
			VramPhase.Outcome valueOrDefault21 = vram.GetValueOrDefault();
			if (valueOrDefault21.StopReason == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CTb() && valueOrDefault21.StepsTested == 1 && valueOrDefault21.CleanSteps == 0 && assembled24.Bandwidth == VramSweepRules.BandwidthResponse.NotJudgeable && assembled24.Responded)
			{
				num23 = ((GpuTuneService.MemBandwidthNote(assembled24.LastCleanKhz, assembled24.Bandwidth) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()) ? 1 : 0);
				goto IL_4aeb;
			}
		}
		num23 = 0;
		goto IL_4aeb;
		IL_465f:
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(15, 3);
		defaultInterpolatedStringHandler.AppendFormatted(O(tuneCtx2.Vram));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Coz());
		vramGain = tuneCtx2.VramGain;
		string value10;
		if (vramGain.HasValue)
		{
			VramGainPhase.Outcome valueOrDefault22 = vramGain.GetValueOrDefault();
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler6 = new DefaultInterpolatedStringHandler(11, 2);
			defaultInterpolatedStringHandler6.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CEu());
			defaultInterpolatedStringHandler6.AppendFormatted(valueOrDefault22.Pairs);
			defaultInterpolatedStringHandler6.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BJp());
			defaultInterpolatedStringHandler6.AppendFormatted(valueOrDefault22.Why);
			value10 = defaultInterpolatedStringHandler6.ToStringAndClear();
		}
		else
		{
			value10 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ke();
		}
		defaultInterpolatedStringHandler.AppendFormatted(value10);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.COm());
		defaultInterpolatedStringHandler.AppendFormatted(simPort2.MemBenches);
		Chk(text28, (byte)num18 != 0, defaultInterpolatedStringHandler.ToStringAndClear());
		tuneCtx = new TuneCtx();
		simPort = new SimPort(MemCard with
		{
			MemStockC = 96f,
			MemCPerBench = 0.2f,
			MemCPer100Mhz = 0.7f
		});
		TunePump.Drive(tuneCtx, GpuTuneService.MemRun(tuneCtx, T(96f), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BwZ(), null), new LiveCardSink(simPort));
		text17 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cts();
		vramGain = tuneCtx.VramGain;
		if (vramGain.HasValue)
		{
			VramGainPhase.Outcome valueOrDefault23 = vramGain.GetValueOrDefault();
			if (valueOrDefault23.Pairs == 3)
			{
				num10 = ((valueOrDefault23.Why == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CTb()) ? 1 : 0);
				goto IL_0c56;
			}
		}
		num10 = 0;
		goto IL_0c56;
		IL_484a:
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(22, 3);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cto());
		TuneResult result4 = assembled26.Result;
		string value11;
		if ((object)result4 == null)
		{
			value11 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ke();
		}
		else
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler7 = new DefaultInterpolatedStringHandler(18, 3);
			defaultInterpolatedStringHandler7.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BQc());
			defaultInterpolatedStringHandler7.AppendFormatted(result4.MemOffsetKhz);
			defaultInterpolatedStringHandler7.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eT());
			defaultInterpolatedStringHandler7.AppendFormatted(result4.MemLastCleanKhz);
			defaultInterpolatedStringHandler7.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CtP());
			defaultInterpolatedStringHandler7.AppendFormatted(result4.MemGainBand);
			defaultInterpolatedStringHandler7.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aKG());
			value11 = defaultInterpolatedStringHandler7.ToStringAndClear();
		}
		defaultInterpolatedStringHandler.AppendFormatted(value11);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ctp());
		defaultInterpolatedStringHandler.AppendFormatted(assembled26.Slower);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CtQ());
		defaultInterpolatedStringHandler.AppendFormatted(GpuTuneService.MemGainLogText(tuneCtx5.VramGain, bv));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aKG());
		Chk(text43, (byte)num26 != 0, defaultInterpolatedStringHandler.ToStringAndClear());
		vram = tuneCtx5.Vram;
		VramResultAssembler.Assembled assembled29 = ((!vram.HasValue) ? default(VramResultAssembler.Assembled) : VramResultAssembler.Assemble(vram.GetValueOrDefault(), Gain(0.0, 4, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bay()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BwZ(), null, 760000, 95000, mut));
		assembled19 = assembled29;
		text27 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ctq();
		result = assembled19.Result;
		if ((object)result != null)
		{
			int? memOffsetKhz5 = result.MemOffsetKhz;
			if (memOffsetKhz5.HasValue && memOffsetKhz5.GetValueOrDefault() == 403000)
			{
				int? memLastCleanKhz5 = result.MemLastCleanKhz;
				if (memLastCleanKhz5.HasValue && memLastCleanKhz5.GetValueOrDefault() == 475000 && result.MemGainBand == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bKL() && VramSweepRules.GainBand(0.0, slower: false, bv.GainPairs) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bKL())
				{
					num17 = ((GpuTuneService.MemGainLogText(Gain(0.0, 4, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bay()), bv) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CtR()) ? 1 : 0);
					goto IL_18a1;
				}
			}
		}
		num17 = 0;
		goto IL_18a1;
		IL_2bf7:
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(19, 3);
		defaultInterpolatedStringHandler.AppendFormatted(tuple48);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CuY());
		defaultInterpolatedStringHandler.AppendFormatted(O(item42.Vram));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.COm());
		defaultInterpolatedStringHandler.AppendFormatted(item43.MemBenches);
		Chk(text16, (byte)num9 != 0, defaultInterpolatedStringHandler.ToStringAndClear());
		(float?, int, bool, bool, bool, int) tuple80 = Tape(float.PositiveInfinity, 1000000f, float.PositiveInfinity);
		string text67 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cuy();
		int num41;
		if (tuple80.Item2 == 4 && !tuple80.Item3 && !tuple80.Item4 && !tuple80.Item5)
		{
			(num6, _, _, _, _, _) = tuple80;
			if (num6.HasValue && num6.GetValueOrDefault() == 126f)
			{
				num41 = ((tuple80.Item6 == 3) ? 1 : 0);
				goto IL_564e;
			}
		}
		num41 = 0;
		goto IL_564e;
		IL_4bdc:
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(7, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CVF());
		(int, float?, TuneCtx, SimPort) tuple82;
		defaultInterpolatedStringHandler.AppendFormatted(tuple82.Item1);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
		defaultInterpolatedStringHandler.AppendFormatted(O(tuple82.Item3.Vram));
		string text68;
		int num42;
		Chk(text68, (byte)num42 != 0, defaultInterpolatedStringHandler.ToStringAndClear());
		GpuTuneService.MemValidateStep Cont = GpuTuneService.MemValidateStep.Continue;
		GpuTuneService.MemValidateStep memValidateStep = GpuTuneService.MemValidateStep.TooHot;
		GpuTuneService.MemValidateStep memValidateStep2 = GpuTuneService.MemValidateStep.Unstable;
		Func<bool, long, float?, bool, int?, EngineTuning.VramT, GpuTuneService.MemValidateStep> J2 = GpuTuneService.JudgeMemValidateChunk;
		List<GpuTuneService.MemValidateStep> list13 = new float?[4] { 84f, 92f, 99f, 105f }.Select((float? t) => J2(arg1: true, 0L, t, arg4: false, null, bv)).ToList();
		Chk(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CVk(), list13.Take(3).All((GpuTuneService.MemValidateStep x) => x == Cont) && list13[3] == memValidateStep, string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG(), list13));
		List<GpuTuneService.MemValidateStep> list14 = new float?[6] { 70f, 75f, 80f, 85f, 104.9f, null }.Select((float? t) => J2(arg1: true, 0L, t, arg4: false, null, bv)).ToList();
		Chk(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CVL(), list14.All((GpuTuneService.MemValidateStep x) => x == Cont), string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG(), list14));
		Chk(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CVl(), J2(arg1: true, 0L, 93f, arg4: true, 0, bv) == Cont && J2(arg1: true, 0L, 93f, arg4: true, null, bv) == Cont && J2(arg1: true, 0L, 104f, arg4: true, null, bv) == Cont && J2(arg1: true, 0L, null, arg4: true, 5, bv) == memValidateStep && J2(arg1: true, 0L, 70f, arg4: true, 5, bv) == memValidateStep && J2(arg1: true, 0L, 80f, arg4: false, 5, bv) == Cont && J2(arg1: true, 0L, 105f, arg4: false, null, bv) == memValidateStep && J2(arg1: true, 4L, null, arg4: true, 5, bv) == memValidateStep2 && J2(arg1: true, 4L, 101f, arg4: false, null, bv) == memValidateStep2 && J2(arg1: false, 0L, 101f, arg4: false, null, bv) == memValidateStep2 && J2(arg1: true, 0L, 88f, arg4: false, null, Plan((_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CUe(), 85.0)).Vram) == memValidateStep, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		string text69 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CVM();
		bool item90 = 93f >= VramSweepRules.MemCeilingC(null, bv) && J2(arg1: true, 0L, 93f, arg4: true, 5, bv) == memValidateStep;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(6, 1);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CVA());
		defaultInterpolatedStringHandler.AppendFormatted(VramSweepRules.MemCeilingC(null, bv));
		Chk(text69, item90, defaultInterpolatedStringHandler.ToStringAndClear());
		_003C_003Ef__AnonymousDelegate1<bool?, string, bool, MeasurementFailure, string> _003C_003Ef__AnonymousDelegate = GpuTuneService.MemValidateStopUserLine;
		string text70 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cte();
		string text71 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CTb();
		Chk(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CVm(), _003C_003Ef__AnonymousDelegate(null, text71, arg3: false) == text70, _003C_003Ef__AnonymousDelegate(null, text71, arg3: false) ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ke());
		Chk(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CVN(), _003C_003Ef__AnonymousDelegate(false, text71, arg3: false) == null && _003C_003Ef__AnonymousDelegate(null, text71, arg3: true) == null && _003C_003Ef__AnonymousDelegate(true, text71, arg3: false) == null && _003C_003Ef__AnonymousDelegate(null, null, arg3: false) == null && _003C_003Ef__AnonymousDelegate(null, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CVn(), arg3: false) == null, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		GpuTuneService vsvc = (GpuTuneService)RuntimeHelpers.GetUninitializedObject(typeof(GpuTuneService));
		typeof(GpuTuneService).GetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CVO()).SetValue(vsvc, text71);
		string lastMemValidateStopReason = vsvc.LastMemValidateStopReason;
		FieldInfo fieldInfo2 = (from f in typeof(GpuTuneService).GetFields(BindingFlags.Instance | BindingFlags.NonPublic)
			where f.FieldType == typeof(int)
			select f).FirstOrDefault(delegate(FieldInfo f)
		{
			f.SetValue(vsvc, 1);
			if (vsvc.IsRunning)
			{
				return true;
			}
			f.SetValue(vsvc, 0);
			return false;
		});
		bool? flag = true;
		if ((object)fieldInfo2 != null)
		{
			using (new GpuIdentityBusyFixture(GpuIdentityBusyFixture.Pending))
			{
				if (!vsvc.IsRunning)
				{
					throw new InvalidOperationException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cuj());
				}
				GpuIdentityBusyFixture.Progress progress2 = new GpuIdentityBusyFixture.Progress();
				Task<bool?> task3 = vsvc.RunMemValidateAsync(1, progress2);
				if (!task3.IsCompleted)
				{
					throw new InvalidOperationException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CuK());
				}
				Chk(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CVo(), vsvc.IsRunning && task3.IsCompleted && !task3.GetAwaiter().GetResult().HasValue && vsvc.LastMemValidateStopReason == text71 && progress2.Lines.Count == 1 && !string.IsNullOrWhiteSpace(vsvc.LastStopNote) && progress2.Lines[0] == vsvc.LastStopNote, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CuL());
			}
			using (new GpuIdentityBusyFixture(GpuIdentityBusyFixture.Known))
			{
				if (!vsvc.IsRunning)
				{
					throw new InvalidOperationException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cuj());
				}
				Task<bool?> task4 = vsvc.RunMemValidateAsync(1, new GpuIdentityBusyFixture.Progress());
				Chk(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CVP(), vsvc.IsRunning && task4.IsCompleted, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CuM());
				if (!task4.IsCompleted)
				{
					throw new InvalidOperationException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cum());
				}
				flag = task4.GetAwaiter().GetResult();
			}
		}
		string text72 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CVp();
		bool item91 = (object)fieldInfo2 != null && lastMemValidateStopReason == text71 && _003C_003Ef__AnonymousDelegate(null, lastMemValidateStopReason, arg3: false) == text70 && !flag.HasValue && vsvc.LastMemValidateStopReason == null && _003C_003Ef__AnonymousDelegate(null, vsvc.LastMemValidateStopReason, arg3: false) == null;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(22, 3);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CHg());
		defaultInterpolatedStringHandler.AppendFormatted(lastMemValidateStopReason);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CHh());
		defaultInterpolatedStringHandler.AppendFormatted(vsvc.LastMemValidateStopReason ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ke());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kk());
		defaultInterpolatedStringHandler.AppendFormatted((!flag.HasValue) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ke() : flag.ToString());
		Chk(text72, item91, defaultInterpolatedStringHandler.ToStringAndClear());
		return r;
		IL_5ecc:
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(10, 3);
		defaultInterpolatedStringHandler.AppendFormatted(O(item72.Vram));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Csx());
		defaultInterpolatedStringHandler.AppendFormatted(assembled25.Bandwidth);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bff());
		defaultInterpolatedStringHandler.AppendFormatted(GpuTuneService.MemBandwidthNote(assembled25.LastCleanKhz, assembled25.Bandwidth));
		Chk(text41, (byte)num24 != 0, defaultInterpolatedStringHandler.ToStringAndClear());
		VramResultAssembler.Assembled assembled30 = VramResultAssembler.Assemble(new VramPhase.Outcome(1000000, 8, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.baY(), 737.0, 737.0, 737.0, 1000000, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), 8), Gain(0.1, 4, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bay()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BwZ(), null, 1000000, 125000, mut);
		string text73 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cuc();
		bool item92 = assembled30.Bandwidth == VramSweepRules.BandwidthResponse.DidNotRespond && !assembled30.Responded && GpuTuneService.MemBandwidthNote(assembled30.LastCleanKhz, assembled30.Bandwidth) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CuD();
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(3, 1);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cud());
		defaultInterpolatedStringHandler.AppendFormatted(assembled30.Bandwidth);
		Chk(text73, item92, defaultInterpolatedStringHandler.ToStringAndClear());
		vram = DriveVram(MemCard, Vs(), mut).Ctx.Vram;
		VramResultAssembler.Assembled assembled31 = ((!vram.HasValue) ? default(VramResultAssembler.Assembled) : VramResultAssembler.Assemble(vram.GetValueOrDefault(), Gain(0.75, 4, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bay()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BwZ(), null, 600000, 100000, mut));
		VramResultAssembler.Assembled assembled32 = assembled31;
		string text74 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CuE();
		bool item93 = assembled32.Bandwidth == VramSweepRules.BandwidthResponse.Responded && GpuTuneService.MemBandwidthNote(assembled32.LastCleanKhz, assembled32.Bandwidth) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(3, 1);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cud());
		defaultInterpolatedStringHandler.AppendFormatted(assembled32.Bandwidth);
		Chk(text74, item93, defaultInterpolatedStringHandler.ToStringAndClear());
		G = GpuTuneService.MemUserLineFor;
		fail = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CTy();
		text57 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ctd();
		Chk(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cue(), G(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ctc(), 0) == text57 && G(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CTb(), 0) == text57 && text57 != fail, G(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ctc(), 0) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qg() + G(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CTb(), 0));
		Chk(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CuF(), G(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CTK(), 500000) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CtE() && G(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CTK(), 500000) != fail, G(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CTK(), 500000));
		string[] source = new string[8]
		{
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CBi(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(),
			null,
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CEz(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CTr(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CTJ(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bBB(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.baY()
		};
		Chk(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cuf(), source.All((string x) => G(x, 0) == fail) && G(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CTb(), 380000) == fail, string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG(), source.Where((string x) => G(x, 0) != fail)));
		item82 = DriveVram(MemCard with
		{
			MemStockC = 92f
		}, T(null), mut).Ctx;
		item83 = DriveVram(MemCard with
		{
			MemStockC = 105f
		}, T(105f), mut).Ctx;
		text56 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CuG();
		vram = item82.Vram;
		if (vram.HasValue)
		{
			VramPhase.Outcome valueOrDefault24 = vram.GetValueOrDefault();
			if (G(valueOrDefault24.StopReason, valueOrDefault24.LastCleanKhz) == text57)
			{
				vram = item83.Vram;
				if (vram.HasValue)
				{
					VramPhase.Outcome valueOrDefault25 = vram.GetValueOrDefault();
					num35 = ((G(valueOrDefault25.StopReason, valueOrDefault25.LastCleanKhz) == text57) ? 1 : 0);
					goto IL_0114;
				}
			}
		}
		num35 = 0;
		goto IL_0114;
		IL_5cb4:
		Chk(text65, (byte)num39 != 0, O(item88.Vram) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CTD() + Ev(recordingEffects4));
		tuneCtx5 = new TuneCtx();
		simPort5 = new SimPort(MemCard with
		{
			MemStockC = 96f,
			MemCPerBench = 1f
		});
		TunePump.Drive(tuneCtx5, GpuTuneService.MemRun(tuneCtx5, T(96f), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BwZ(), null), new LiveCardSink(simPort5));
		vram = tuneCtx5.Vram;
		VramResultAssembler.Assembled assembled33 = ((!vram.HasValue) ? default(VramResultAssembler.Assembled) : VramResultAssembler.Assemble(vram.GetValueOrDefault(), tuneCtx5.VramGain, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BwZ(), null, 760000, 95000, mut));
		assembled26 = assembled33;
		text42 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CtM();
		vram = tuneCtx5.Vram;
		if (vram.HasValue)
		{
			VramPhase.Outcome valueOrDefault26 = vram.GetValueOrDefault();
			if (valueOrDefault26.StopReason == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CTb() && valueOrDefault26.StepsTested == 6 && valueOrDefault26.CleanSteps == 5 && valueOrDefault26.LastCleanKhz == 475000)
			{
				vramGain = tuneCtx5.VramGain;
				if (vramGain.HasValue)
				{
					VramGainPhase.Outcome valueOrDefault27 = vramGain.GetValueOrDefault();
					if (valueOrDefault27.Pairs == 0 && valueOrDefault27.Why == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CTb() && simPort5.MemBenches == 7)
					{
						num25 = ((VramSweepRules.MemCeilingC(96f, bv) == 102f) ? 1 : 0);
						goto IL_2cd4;
					}
				}
			}
		}
		num25 = 0;
		goto IL_2cd4;
		IL_2088:
		Chk(text53, (byte)num32 != 0, O(item81.Vram) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CUZ() + string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET(), recordingEffects3.MemSteps.Select(delegate((int OffKhz, string Verdict, float? MemC) x)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler10 = new DefaultInterpolatedStringHandler(2, 3);
			defaultInterpolatedStringHandler10.AppendFormatted(x.OffKhz / 1000);
			defaultInterpolatedStringHandler10.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CU());
			defaultInterpolatedStringHandler10.AppendFormatted(x.Verdict);
			defaultInterpolatedStringHandler10.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CU());
			defaultInterpolatedStringHandler10.AppendFormatted(x.MemC);
			return defaultInterpolatedStringHandler10.ToStringAndClear();
		})) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cY());
		item89 = DriveVram(MemCard with
		{
			MemStockC = 85f
		}, T(null), mut).Ctx;
		text66 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CUz();
		vram = item89.Vram;
		if (vram.HasValue)
		{
			VramPhase.Outcome valueOrDefault28 = vram.GetValueOrDefault();
			if (valueOrDefault28.StopReason == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.baY() && valueOrDefault28.StepsTested == 8)
			{
				num40 = ((valueOrDefault28.CleanSteps == 8) ? 1 : 0);
				goto IL_0efb;
			}
		}
		num40 = 0;
		goto IL_0efb;
		IL_651c:
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(7, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CVF());
		(int, float?, TuneCtx, SimPort) tuple83;
		defaultInterpolatedStringHandler.AppendFormatted(tuple83.Item1);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
		defaultInterpolatedStringHandler.AppendFormatted(O(tuple83.Item3.Vram));
		string text75;
		int num43;
		Chk(text75, (byte)num43 != 0, defaultInterpolatedStringHandler.ToStringAndClear());
		SimPort.Spec s4 = MemCard with
		{
			MemStockC = 58f,
			MemCPerBench = 2f
		};
		(TuneCtx, SimPort) tuple84 = Head(s4, mut);
		tuple82 = Chain(s4, isAmd: false, null, mut);
		text68 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CVK();
		if (tuple82.Item1 == 0)
		{
			num6 = tuple82.Item2;
			if (!num6.HasValue && VramSweepRules.MemCeilingC(60f, bv) == 90f && VramKey(tuple82.Item3.Vram, null, mut) == VramKey(tuple84.Item1.Vram, null, mut))
			{
				vram = tuple84.Item1.Vram;
				if (vram.HasValue)
				{
					VramPhase.Outcome valueOrDefault29 = vram.GetValueOrDefault();
					if (valueOrDefault29.StopReason == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.baY() && valueOrDefault29.LastCleanKhz == 760000)
					{
						num42 = ((valueOrDefault29.CleanSteps == 8) ? 1 : 0);
						goto IL_4bdc;
					}
				}
				num42 = 0;
				goto IL_4bdc;
			}
		}
		num42 = 0;
		goto IL_4bdc;
		IL_66e0:
		Chk(text45, (byte)num28 != 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CUn() + O(item74.Vram) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CUO() + O(item75.Vram));
		value9 = Plan((_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CUe(), 85.0));
		spec8 = MemCard with
		{
			MemStockC = 86f
		};
		item86 = DriveVram(spec8, T(88f, value9), mut).Ctx;
		text63 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CUo();
		vram = item86.Vram;
		if (vram.HasValue)
		{
			VramPhase.Outcome valueOrDefault30 = vram.GetValueOrDefault();
			if (valueOrDefault30.StopReason == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CTb() && valueOrDefault30.LastCleanKhz == 0 && valueOrDefault30.StepsTested == 1)
			{
				num37 = ((VramSweepRules.MemCeilingC(88f, value9.Vram) == 85f) ? 1 : 0);
				goto IL_40ac;
			}
		}
		num37 = 0;
		goto IL_40ac;
		IL_564e:
		Chk(text67, (byte)num41 != 0, $"{tuple80}");
		int calls9;
		(float?, int, bool, bool, bool, bool, bool) value12 = Run(tape, 106f, out calls9);
		string text76 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CuZ();
		num6 = value12.Item1;
		bool item94 = num6.HasValue && num6.GetValueOrDefault() == 106f && value12.Item2 == 0 && value12.Item5 && calls9 == 0;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(7, 2);
		defaultInterpolatedStringHandler.AppendFormatted(value12);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cut());
		defaultInterpolatedStringHandler.AppendFormatted(calls9);
		Chk(text76, item94, defaultInterpolatedStringHandler.ToStringAndClear());
		string text77 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cuz();
		bool item95 = !VramSweepRules.SoakCanBuyCeiling(84f, bv) && VramSweepRules.SoakCanBuyCeiling(85f, bv) && VramSweepRules.SoakCanBuyCeiling(89.9f, bv) && !VramSweepRules.SoakCanBuyCeiling(90f, bv) && !VramSweepRules.SoakCanBuyCeiling(98f, bv) && !VramSweepRules.SoakCanBuyCeiling(float.NaN, bv) && !VramSweepRules.SoakCanBuyCeiling(86f, bv with
		{
			MemTempRiseC = 0
		});
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(12, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CVA());
		defaultInterpolatedStringHandler.AppendFormatted(VramSweepRules.MemFloorC(bv));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CVa());
		defaultInterpolatedStringHandler.AppendFormatted(bv.MemTempRiseC);
		Chk(text77, item95, defaultInterpolatedStringHandler.ToStringAndClear());
		(float?, int, bool, bool, bool, bool, bool) tuple85 = Run(new(bool, float?, long)[2]
		{
			(true, 89.5f, 8000L),
			(true, 90f, 16000L)
		}, 89f, out i);
		string text78 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CVB();
		(num6, _, _, _, _, _, _) = tuple85;
		Chk(text78, num6.HasValue && num6.GetValueOrDefault() == 90f && tuple85.Item2 == 2 && tuple85.Item6 && !tuple85.Item3 && !tuple85.Item5 && GpuTuneService.MemTempSettled(new List<(float, long)>
		{
			(89f, 0L),
			(89.5f, 8000L),
			(90f, 16000L)
		}, tick, 1f), $"{tuple85}");
		Chk(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CVb(), !VramSweepRules.UsableStockC(92f, settled: false, atCap: false, atFloor: false, exhausted: false).HasValue && VramSweepRules.UsableStockC(92f, settled: true, atCap: false, atFloor: false, exhausted: false).GetValueOrDefault() == 92f && VramSweepRules.UsableStockC(92f, settled: false, atCap: true, atFloor: false, exhausted: false).GetValueOrDefault() == 92f && VramSweepRules.UsableStockC(92f, settled: false, atCap: false, atFloor: true, exhausted: false).GetValueOrDefault() == 92f && !VramSweepRules.UsableStockC(null, settled: true, atCap: true, atFloor: true, exhausted: true).HasValue, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		Chk(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CVC(), VramSweepRules.UsableStockC(89f, settled: false, atCap: false, atFloor: false, exhausted: true).GetValueOrDefault() == 89f && !VramSweepRules.UsableStockC(89f, settled: false, atCap: false, atFloor: false, exhausted: false).HasValue, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CVc());
		List<float> list15 = new float[7] { 84.1f, 85f, 86f, 87f, 88f, 89f, 89.9f }.Where((float x) => VramSweepRules.MemCeilingC(x, bv) < VramSweepRules.MemCeilingC(null, bv)).ToList();
		string text79 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CVD();
		bool item96 = list15.Count == 0 && VramSweepRules.MemCeilingC(89f, bv) == 95f && VramSweepRules.MemCeilingC(85f, bv) == 91f;
		string item97;
		if (list15.Count != 0)
		{
			item97 = string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG(), list15);
		}
		else
		{
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(6, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CVA());
			defaultInterpolatedStringHandler.AppendFormatted(VramSweepRules.MemCeilingC(null, bv));
			item97 = defaultInterpolatedStringHandler.ToStringAndClear();
		}
		Chk(text79, item96, item97);
		int cancelAfterOne = 0;
		tuple51 = RunAbortable(new(bool, float?, long)[4]
		{
			(true, 86f, 8000L),
			(true, 87f, 16000L),
			(true, 88f, 24000L),
			(true, 89f, 32000L)
		}, 85f, out reference2, () => cancelAfterOne++ >= 1);
		text19 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CVd();
		if (tuple51.Item2 == 1)
		{
			(num6, _, _, _, _, _, _) = tuple51;
			if (num6.HasValue && num6.GetValueOrDefault() == 86f && !tuple51.Item7 && !tuple51.Item3 && !tuple51.Item5 && !tuple51.Item6 && reference2 == 1)
			{
				num12 = ((!VramSweepRules.UsableStockC(tuple51.Item1, tuple51.Item3, tuple51.Item5, tuple51.Item6, tuple51.Item7).HasValue) ? 1 : 0);
				goto IL_4507;
			}
		}
		num12 = 0;
		goto IL_4507;
		IL_6d15:
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(18, 3);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CVF());
		defaultInterpolatedStringHandler.AppendFormatted(tuple72.Item1);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CVJ());
		defaultInterpolatedStringHandler.AppendFormatted(VramKey(tuple72.Item3.Vram, value6, mut));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CVh());
		defaultInterpolatedStringHandler.AppendFormatted(VramKey(tuple71.Item1.Vram, null, mut));
		Chk(text55, (byte)num34 != 0, defaultInterpolatedStringHandler.ToStringAndClear());
		tuple83 = Chain(s2, isAmd: true, null, mut);
		text75 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CVj();
		if (tuple83.Item1 == 0)
		{
			num6 = tuple83.Item2;
			if (!num6.HasValue)
			{
				num43 = ((VramKey(tuple83.Item3.Vram, null, mut) == text31) ? 1 : 0);
				goto IL_651c;
			}
		}
		num43 = 0;
		goto IL_651c;
		IL_6e49:
		Chk(text64, (byte)num38 != 0, O(item87.Vram));
		EngineTuning value13 = Plan((_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CUe(), 90.0));
		spec7 = MemCard with
		{
			MemStockC = 88f,
			MemCPerBench = 1f
		};
		TuneCtx item98 = DriveVram(spec7, T(null), mut).Ctx;
		text48 = VramKey(item98.Vram, null, mut);
		list11 = new List<string>();
		float?[] array = new float?[6] { null, 64f, 92f, 98f, 100f, 105f };
		for (i = 0; i < array.Length; i++)
		{
			float? stockMemC2 = array[i];
			string text80 = VramKey(DriveVram(spec7, T(stockMemC2, value13), mut).Ctx.Vram, value13, mut);
			if (text80 != text48)
			{
				list11.Add(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cfo() + ((!stockMemC2.HasValue) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ke() : stockMemC2.GetValueOrDefault().ToString(CultureInfo.InvariantCulture)) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cz() + text80);
			}
		}
		text47 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CUp();
		vram = item98.Vram;
		if (vram.HasValue)
		{
			VramPhase.Outcome valueOrDefault31 = vram.GetValueOrDefault();
			if (valueOrDefault31.StopReason == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CTb() && valueOrDefault31.LastCleanKhz == 95000 && valueOrDefault31.StepsTested == 2)
			{
				num30 = ((list11.Count == 0) ? 1 : 0);
				goto IL_35e8;
			}
		}
		num30 = 0;
		goto IL_35e8;
		static (int Extra, float? Stock, TuneCtx Ctx, SimPort Sim) Chain(SimPort.Spec s, bool isAmd, EngineTuning? t, TuneEngine.Mutation m)
		{
			EngineTuning engineTuning = t ?? EngineTuning.Builtin;
			SimPort sim = new SimPort(s);
			long at = 0L;
			float? memC = sim.MemBench(8).MemC;
			int memBenches = sim.MemBenches;
			(float?, int, bool, bool, bool, bool, bool) tuple88 = GpuTuneService.MemStockReference(isAmd, engineTuning.Vram, memC, at, delegate
			{
				MemObserved memObserved = sim.MemBench(8);
				at += 8000L;
				return (Ok: memObserved.Ok, C: memObserved.MemC, AtMs: at);
			}, () => false, 4, 7000L, engineTuning.Warm.TempPlateauC);
			int item101 = sim.MemBenches - memBenches;
			float? num46 = GpuTuneService.MemStockC(isAmd, VramSweepRules.UsableStockC(tuple88.Item1, tuple88.Item3, tuple88.Item5, tuple88.Item6, tuple88.Item7));
			TuneCtx tuneCtx6 = new TuneCtx();
			TunePump.Drive(tuneCtx6, VramPhase.Run(tuneCtx6, T(num46, t), m), new LiveCardSink(sim));
			return (Extra: item101, Stock: num46, Ctx: tuneCtx6, Sim: sim);
		}
		void Chk(string text9, bool item37, string item38)
		{
			r.Add((_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CYQ() + text9, item37, item38));
		}
		static List<(float C, long AtMs)> Curve(float perSec, int count, long stepMs)
		{
			return (from k in Enumerable.Range(0, count)
				select (80f + perSec * (float)k * (float)stepMs / 1000f, k * stepMs)).ToList();
		}
		static string Ev(RecordingEffects fx)
		{
			return string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET(), fx.Events.Where((string e) => e.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.esd(), StringComparison.Ordinal)));
		}
		int FirstSettled(List<(float C, long AtMs)> list7)
		{
			return Enumerable.Range(2, list7.Count - 1).FirstOrDefault((int count) => GpuTuneService.MemTempSettled(list7.Take(count).ToList(), tick, 1f));
		}
		static (TuneCtx Ctx, SimPort Sim) Head(SimPort.Spec s, TuneEngine.Mutation m)
		{
			SimPort simPort6 = new SimPort(s);
			simPort6.MemBench(8);
			TuneCtx tuneCtx7 = new TuneCtx();
			TunePump.Drive(tuneCtx7, VramPhase.Run(tuneCtx7, T(null), m), new LiveCardSink(simPort6));
			return (Ctx: tuneCtx7, Sim: simPort6);
		}
		static string Lbl((string Line, int Stored, int Run, int Off, string Why) tuple42)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler8 = new DefaultInterpolatedStringHandler(28, 4);
			defaultInterpolatedStringHandler8.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CPE());
			defaultInterpolatedStringHandler8.AppendFormatted(tuple42.Why);
			defaultInterpolatedStringHandler8.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DU());
			defaultInterpolatedStringHandler8.AppendFormatted(tuple42.Off);
			defaultInterpolatedStringHandler8.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CYR());
			defaultInterpolatedStringHandler8.AppendFormatted(tuple42.Run);
			defaultInterpolatedStringHandler8.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CYr());
			defaultInterpolatedStringHandler8.AppendFormatted(tuple42.Stored);
			defaultInterpolatedStringHandler8.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ds());
			string text81 = defaultInterpolatedStringHandler8.ToStringAndClear();
			string text82 = ((tuple42.Line == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ctd()) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CYs() : ((!(tuple42.Line == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CTy())) ? ((tuple42.Line == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CtE()) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CYS() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oj()) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZQ()));
			return text81 + text82;
		}
		static bool NoMemWrite(SimPort s)
		{
			return s.Applied.All((string x) => x.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fCC(), StringComparison.Ordinal));
		}
		static string O(VramPhase.Outcome? o)
		{
			if (!o.HasValue)
			{
				return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ke();
			}
			VramPhase.Outcome valueOrDefault33 = o.GetValueOrDefault();
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler9 = new DefaultInterpolatedStringHandler(24, 4);
			defaultInterpolatedStringHandler9.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CPE());
			defaultInterpolatedStringHandler9.AppendFormatted(valueOrDefault33.StopReason);
			defaultInterpolatedStringHandler9.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eT());
			defaultInterpolatedStringHandler9.AppendFormatted(valueOrDefault33.LastCleanKhz);
			defaultInterpolatedStringHandler9.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CEJ());
			defaultInterpolatedStringHandler9.AppendFormatted(valueOrDefault33.StepsTested);
			defaultInterpolatedStringHandler9.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CYq());
			defaultInterpolatedStringHandler9.AppendFormatted(valueOrDefault33.CleanSteps);
			return defaultInterpolatedStringHandler9.ToStringAndClear();
		}
		(float? C, int Benches, bool Settled, bool Died, bool AtCap, bool AtFloor, bool Exhausted) Run((bool, float?, long)[] script, float? firstC, out int calls6)
		{
			return RunAbortable(script, firstC, out calls6, () => false);
		}
		(float? C, int Benches, bool Settled, bool Died, bool AtCap, bool AtFloor, bool Exhausted) RunAbortable((bool, float?, long)[] script, float? firstC, out int reference, Func<bool> cancelled)
		{
			int l = 0;
			(float? StockC, int Benches, bool Settled, bool BenchDied, bool AtCap, bool AtFloor, bool Exhausted) result9 = GpuTuneService.MemStockPlateau(firstC, 0L, () => ((bool Ok, float? C, long AtMs))script[l++], cancelled, 4, tick, 1f, cap, floor, rise);
			reference = l;
			return result9;
		}
		static VramPhase.Setup S(float? stockMemC)
		{
			return new VramPhase.Setup(125000, 1000000, 125000, null, stockMemC);
		}
		static (int Off, int Last, string Why) Settle(SimPort.Spec spec4, VramPhase.Setup setup, TuneEngine.Mutation m)
		{
			AgentSettings agentSettings2 = new AgentSettings
			{
				GpuTuneMemOffsetKhz = 475000,
				GpuTuneMemLastCleanKhz = 570000,
				GpuTuneMemValidatedMin = 20,
				GpuTuneMemGainBand = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CtN(),
				GpuTuneMemProfile = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BwZ()
			};
			Dictionary<string, object> snapshot2 = AgentSettingsProjection.CaptureRunResults(agentSettings2, mem: true);
			AgentSettingsProjection.ClearRunResults(agentSettings2, mem: true);
			TuneCtx item100 = DriveVram(spec4, setup, m).Ctx;
			int? num45 = null;
			VramPhase.Outcome? vram4 = item100.Vram;
			if (vram4.HasValue)
			{
				VramResultAssembler.Assembled assembled35 = VramResultAssembler.Assemble(vram4.GetValueOrDefault(), null, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BwZ(), null, 760000, 95000, m);
				TuneResult result6 = assembled35.Result;
				if ((object)result6 != null)
				{
					AgentSettingsProjection.Commit(agentSettings2, result6);
					num45 = assembled35.FinalOffKhz;
				}
			}
			if (!num45.HasValue)
			{
				AgentSettingsProjection.RestoreRunResults(agentSettings2, snapshot2);
			}
			return (Off: agentSettings2.GpuTuneMemOffsetKhz, Last: agentSettings2.GpuTuneMemLastCleanKhz, Why: item100.Vram?.StopReason ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ke());
		}
		static (string Band, int Last, bool ArmsStickyVeto) Store(VramResultAssembler.Assembled assembled16)
		{
			AgentSettings agentSettings3 = new AgentSettings();
			TuneResult result7 = assembled16.Result;
			if ((object)result7 != null)
			{
				AgentSettingsProjection.Commit(agentSettings3, result7);
			}
			return (Band: agentSettings3.GpuTuneMemGainBand, Last: agentSettings3.GpuTuneMemLastCleanKhz, ArmsStickyVeto: string.Equals(agentSettings3.GpuTuneMemGainBand, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CTK(), StringComparison.Ordinal) && agentSettings3.GpuTuneMemLastCleanKhz > 0);
		}
		static VramPhase.Setup T(float? stockMemC, EngineTuning? tuning = null)
		{
			return new VramPhase.Setup(95000, 760000, 95000, tuning, stockMemC);
		}
		(float? C, int Benches, bool AtCap, bool Settled, bool AtFloor, int HotStarts) Tape(float exitCapC, float exitFloorC, float riseC)
		{
			int j = 0;
			int hotStarts = 0;
			float? before = 98f;
			(float?, int, bool, bool, bool, bool, bool) tuple89 = GpuTuneService.MemStockPlateau(98f, 0L, delegate
			{
				if (before >= cap)
				{
					hotStarts++;
				}
				(bool, float?, long) result8 = tape[j++];
				before = result8.Item2;
				return ((bool Ok, float? C, long AtMs))result8;
			}, () => false, 4, tick, 1f, exitCapC, exitFloorC, riseC);
			return (C: tuple89.Item1, Benches: tuple89.Item2, AtCap: tuple89.Item5, Settled: tuple89.Item3, AtFloor: tuple89.Item6, HotStarts: hotStarts);
		}
		static (string Line, int Stored, int Run, int Off, string Why) Ui(SimPort.Spec spec4, VramPhase.Setup setup, string profile, TuneEngine.Mutation m)
		{
			AgentSettings agentSettings = new AgentSettings
			{
				GpuTuneMemOffsetKhz = 403000,
				GpuTuneMemLastCleanKhz = 475000,
				GpuTuneMemValidatedMin = 20,
				GpuTuneMemGainBand = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CtN(),
				GpuTuneMemProfile = profile
			};
			Dictionary<string, object> snapshot = AgentSettingsProjection.CaptureRunResults(agentSettings, mem: true);
			AgentSettingsProjection.ClearRunResults(agentSettings, mem: true);
			TuneCtx item99 = DriveVram(spec4, setup, m).Ctx;
			GpuTuneService gpuTuneService = (GpuTuneService)RuntimeHelpers.GetUninitializedObject(typeof(GpuTuneService));
			int num44 = -1;
			VramPhase.Outcome? vram3 = item99.Vram;
			if (vram3.HasValue)
			{
				VramPhase.Outcome valueOrDefault32 = vram3.GetValueOrDefault();
				VramResultAssembler.Assembled assembled34 = VramResultAssembler.Assemble(valueOrDefault32, null, profile, null, 760000, 95000, m);
				TuneResult result5 = assembled34.Result;
				if ((object)result5 != null)
				{
					AgentSettingsProjection.Commit(agentSettings, result5);
					num44 = assembled34.FinalOffKhz;
					if (assembled34.FinalOffKhz == 0)
					{
						gpuTuneService.RecordMemStop(assembled34.Slower ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CTK() : valueOrDefault32.StopReason, assembled34.LastCleanKhz);
					}
				}
				else
				{
					gpuTuneService.RecordMemStop(valueOrDefault32.StopReason, 0);
				}
			}
			if (num44 < 0)
			{
				AgentSettingsProjection.RestoreRunResults(agentSettings, snapshot);
			}
			return (Line: GpuTuneService.MemUserLineFor(gpuTuneService.LastMemStopReason, gpuTuneService.LastMemStopLastCleanKhz), Stored: agentSettings.GpuTuneMemLastCleanKhz, Run: gpuTuneService.LastMemStopLastCleanKhz, Off: num44, Why: item99.Vram?.StopReason ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ke());
		}
	}

	private static List<(string Check, bool Ok, string Detail)> AssertTuning()
	{
		List<(string, bool, string)> r = new List<(string, bool, string)>();
		EngineTuning engineTuning = EngineTuningFactory.From(TuneRecipeService.Builtin);
		Chk(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CVQ(), engineTuning == EngineTuning.Builtin, $"{engineTuning == EngineTuning.Builtin}");
		EngineTuning engineTuning2 = EngineTuningFactory.From(TuneRecipeService.Builtin with
		{
			StepKhz = 60000
		});
		string text2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CVq();
		bool item2 = engineTuning2.Scan.StepKhz == 60000 && engineTuning2 == EngineTuning.Builtin with
		{
			Scan = EngineTuning.Builtin.Scan with
			{
				StepKhz = 60000
			}
		};
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(5, 1);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bLP());
		defaultInterpolatedStringHandler.AppendFormatted(engineTuning2.Scan.StepKhz);
		Chk(text2, item2, defaultInterpolatedStringHandler.ToStringAndClear());
		Chk(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CVR(), EngineTuning.Builtin.Scan.StepKhz == 30000 && EngineTuning.Builtin.Gate.SoakSeconds == 40 && EngineTuning.Builtin.Gate.BurstRepeats == 2 && EngineTuning.Builtin.Vram.StepBenchSeconds == 8 && EngineTuning.Builtin.MaxCool.LockRatio == 0.93 && EngineTuning.Builtin.Margin.BinsBase == 2, $"{EngineTuning.Builtin}");
		string text3 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CVr();
		EngineTuning.VramT vram = EngineTuning.Builtin.Vram;
		Chk(text3, vram.MemTempCeilingC == 105 && vram.MemTempFloorC == 90 && vram.MemTempRiseC == 6, $"{EngineTuning.Builtin.Vram}");
		return r;
		void Chk(string text, bool item, string d)
		{
			r.Add((_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CYT() + text, item, d));
		}
	}

	private static EngineTuning Plan(params (string Key, double Value)[] keys)
	{
		Dictionary<string, double> dictionary = new Dictionary<string, double>(StringComparer.Ordinal);
		for (int i = 0; i < keys.Length; i++)
		{
			(string Key, double Value) tuple = keys[i];
			string item = tuple.Key;
			double item2 = tuple.Value;
			dictionary[item] = item2;
		}
		EngineTuningEnvelope.Bound bound = EngineTuningEnvelope.Bind(EngineTuning.Builtin, dictionary);
		if (!bound.Ok)
		{
			throw new InvalidOperationException(bound.Error);
		}
		return bound.Tuning;
	}

	private static List<string> LeafDiff(EngineTuning a, EngineTuning b)
	{
		List<string> list = new List<string>();
		PropertyInfo[] properties = typeof(EngineTuning).GetProperties();
		foreach (PropertyInfo propertyInfo in properties)
		{
			if (propertyInfo.PropertyType.DeclaringType != typeof(EngineTuning))
			{
				continue;
			}
			object value = propertyInfo.GetValue(a);
			object value2 = propertyInfo.GetValue(b);
			if (object.Equals(value, value2))
			{
				continue;
			}
			PropertyInfo[] properties2 = propertyInfo.PropertyType.GetProperties();
			foreach (PropertyInfo propertyInfo2 in properties2)
			{
				if (propertyInfo2.GetIndexParameters().Length == 0 && !(propertyInfo2.Name == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CVS()) && !object.Equals(propertyInfo2.GetValue(value), propertyInfo2.GetValue(value2)))
				{
					list.Add(propertyInfo.Name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dd() + propertyInfo2.Name);
				}
			}
		}
		return list;
	}

	private static List<string> AllLeaves()
	{
		List<string> list = new List<string>();
		PropertyInfo[] properties = typeof(EngineTuning).GetProperties();
		foreach (PropertyInfo propertyInfo in properties)
		{
			if (propertyInfo.PropertyType.DeclaringType != typeof(EngineTuning))
			{
				continue;
			}
			PropertyInfo[] properties2 = propertyInfo.PropertyType.GetProperties();
			foreach (PropertyInfo propertyInfo2 in properties2)
			{
				if (propertyInfo2.GetIndexParameters().Length == 0 && !(propertyInfo2.Name == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CVS()))
				{
					list.Add(propertyInfo.Name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dd() + propertyInfo2.Name);
				}
			}
		}
		return list;
	}

	private static List<(string Check, bool Ok, string Detail)> AssertPlan()
	{
		List<(string, bool, string)> r = new List<(string, bool, string)>();
		SimPort.Spec runCard = RunCard;
		EngineTuning? tuning = null;
		TuneOutcome item30 = DriveRun(runCard, RunSetup(temp: true, null, 0, tuning), TuneEngine.Mutation.None).Out;
		SimPort.Spec runCard2 = RunCard;
		tuning = Plan((_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CVs(), 60000.0));
		TuneOutcome item31 = DriveRun(runCard2, RunSetup(temp: true, null, 0, tuning), TuneEngine.Mutation.None).Out;
		string text2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CVT();
		bool item32 = At(item30, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CPL()) != int.MaxValue && At(item31, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CPL()) == int.MaxValue && At(item31, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CVt()) != int.MaxValue;
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(23, 3);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CVU());
		defaultInterpolatedStringHandler.AppendFormatted(At(item30, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CPL()));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CVu());
		defaultInterpolatedStringHandler.AppendFormatted(At(item31, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CPL()));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CVV());
		defaultInterpolatedStringHandler.AppendFormatted(At(item31, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CVt()));
		Chk(text2, item32, defaultInterpolatedStringHandler.ToStringAndClear());
		SimPort.Spec runCard3 = RunCard;
		tuning = null;
		TuneCtx item33 = DriveRun(runCard3, RunSetup(temp: true, null, 0, tuning), TuneEngine.Mutation.None).Ctx;
		SimPort.Spec runCard4 = RunCard;
		tuning = Plan((_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CVv(), 4.0));
		TuneCtx item34 = DriveRun(runCard4, RunSetup(temp: true, null, 0, tuning), TuneEngine.Mutation.None).Ctx;
		int num = 15000;
		int num2 = item33.Scan?.PreMarginKhz ?? 0;
		string text3 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CVW();
		ClockScanPhase.Outcome? scan = item33.Scan;
		bool item35 = scan.HasValue && scan.GetValueOrDefault().FailedWasHang && item33.Scan?.LastGoodKhz == num2 - EngineTuning.Builtin.Margin.BinsHang * num && item34.Scan?.LastGoodKhz == num2 - 4 * num;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(16, 3);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CVw());
		defaultInterpolatedStringHandler.AppendFormatted(num2 / 1000);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bke());
		scan = item33.Scan;
		defaultInterpolatedStringHandler.AppendFormatted(scan.HasValue ? new int?(scan.GetValueOrDefault().LastGoodKhz / 1000) : null);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CVX());
		scan = item34.Scan;
		defaultInterpolatedStringHandler.AppendFormatted(scan.HasValue ? new int?(scan.GetValueOrDefault().LastGoodKhz / 1000) : null);
		Chk(text3, item35, defaultInterpolatedStringHandler.ToStringAndClear());
		SimPort.Spec runCard5 = RunCard;
		tuning = Plan((_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CVx(), 3.0));
		TuneOutcome item36 = DriveRun(runCard5, RunSetup(temp: true, null, 0, tuning), TuneEngine.Mutation.None).Out;
		string text4 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CVY();
		bool item37 = At(item36, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CVy()) != int.MaxValue && At(item30, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CPk()) != int.MaxValue;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(17, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CVZ());
		defaultInterpolatedStringHandler.AppendFormatted(At(item36, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CVy()));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CVz());
		defaultInterpolatedStringHandler.AppendFormatted(At(item30, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CPk()));
		Chk(text4, item37, defaultInterpolatedStringHandler.ToStringAndClear());
		SimPort.Spec spec = RunCard with
		{
			ScoreJitterPct = 1.0
		};
		tuning = null;
		(TuneOutcome Out, TuneCtx Ctx, SimPort Sim) tuple = DriveRun(spec, RunSetup(temp: true, null, 0, tuning), TuneEngine.Mutation.None);
		TuneOutcome item38 = tuple.Out;
		TuneCtx item39 = tuple.Ctx;
		tuning = Plan((_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CvA(), 0.5));
		TuneOutcome item40 = DriveRun(spec, RunSetup(temp: true, null, 0, tuning), TuneEngine.Mutation.None).Out;
		string text5 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cva();
		bool item41 = !item38.Trace.Any((string t) => t.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.esb(), StringComparison.Ordinal)) && item40.Trace.Any((string t) => t.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.esb(), StringComparison.Ordinal));
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(26, 3);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CvB());
		defaultInterpolatedStringHandler.AppendFormatted(item39.Run?.Cold?.Noise.ScorePct, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uN());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cvb());
		defaultInterpolatedStringHandler.AppendFormatted(item38.Trace.Count((string t) => t.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.esb(), StringComparison.Ordinal)));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CvC());
		defaultInterpolatedStringHandler.AppendFormatted(item40.Trace.Count((string t) => t.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.esb(), StringComparison.Ordinal)));
		Chk(text5, item41, defaultInterpolatedStringHandler.ToStringAndClear());
		SimPort.Spec runCard6 = RunCard;
		tuning = null;
		(TuneOutcome Out, TuneCtx Ctx, SimPort Sim) tuple2 = DriveRun(runCard6, RunSetup(temp: true, null, 0, tuning), TuneEngine.Mutation.None);
		TuneCtx item42 = tuple2.Ctx;
		SimPort item43 = tuple2.Sim;
		SimPort.Spec runCard7 = RunCard;
		tuning = Plan((_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cvc(), 20.0));
		SimPort item44 = DriveRun(runCard7, RunSetup(temp: true, null, 0, tuning), TuneEngine.Mutation.None).Sim;
		string text6 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CvD();
		bool item45 = item43.BenchSeconds.Count((int x) => x == EngineTuning.Builtin.Gate.SoakSeconds) > 0 && item44.BenchSeconds.Count((int x) => x == EngineTuning.Builtin.Gate.SoakSeconds) == 0 && item44.BenchSeconds.Count((int x) => x == 20) > item43.BenchSeconds.Count((int x) => x == 20);
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(31, 4);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cvd());
		defaultInterpolatedStringHandler.AppendFormatted(item43.BenchSeconds.Count((int x) => x == 40));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CvE());
		defaultInterpolatedStringHandler.AppendFormatted(item44.BenchSeconds.Count((int x) => x == 40));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cve());
		defaultInterpolatedStringHandler.AppendFormatted(item43.BenchSeconds.Count((int x) => x == 20));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CvF());
		defaultInterpolatedStringHandler.AppendFormatted(item44.BenchSeconds.Count((int x) => x == 20));
		Chk(text6, item45, defaultInterpolatedStringHandler.ToStringAndClear());
		SimPort.Spec runCard8 = RunCard;
		tuning = Plan((_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cvf(), 0.8));
		TuneCtx item46 = DriveRun(runCard8, RunSetup(temp: true, null, 0, tuning), TuneEngine.Mutation.None).Ctx;
		string text7 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CvG();
		bool item47 = item42.MaxCool?.LockMhz == MaxCoolPhase.LockFor(1950, EngineTuning.Builtin.MaxCool) && item46.MaxCool?.LockMhz == (int)Math.Round(1560.0);
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(11, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bkh());
		defaultInterpolatedStringHandler.AppendFormatted(item42.MaxCool?.LockMhz);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CVX());
		defaultInterpolatedStringHandler.AppendFormatted(item46.MaxCool?.LockMhz);
		Chk(text7, item47, defaultInterpolatedStringHandler.ToStringAndClear());
		SimPort.Spec deepCard = DeepCard;
		tuning = null;
		(TuneOutcome Out, TuneCtx Ctx, SimPort Sim) tuple3 = DriveRun(deepCard, RunSetup(temp: true, null, 0, tuning), TuneEngine.Mutation.None);
		TuneOutcome item48 = tuple3.Out;
		TuneCtx item49 = tuple3.Ctx;
		SimPort item50 = tuple3.Sim;
		SimPort.Spec deepCard2 = DeepCard;
		tuning = Plan((_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cvg(), 8.0));
		(TuneOutcome Out, TuneCtx Ctx, SimPort Sim) tuple4 = DriveRun(deepCard2, RunSetup(temp: true, null, 0, tuning), TuneEngine.Mutation.None);
		TuneOutcome item51 = tuple4.Out;
		TuneCtx item52 = tuple4.Ctx;
		SimPort item53 = tuple4.Sim;
		string text8 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CvH();
		bool item54 = item48.Trace.Count((string t) => t.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fCD(), StringComparison.Ordinal) && t.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bYW(), StringComparison.Ordinal)) > 0 && item51.Trace.Count((string t) => t.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fCd(), StringComparison.Ordinal) && t.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bYW(), StringComparison.Ordinal)) == item48.Trace.Count((string t) => t.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bYW(), StringComparison.Ordinal)) && item51.Trace.Count((string t) => t.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fCD(), StringComparison.Ordinal) && t.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bYW(), StringComparison.Ordinal)) == 0;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(24, 6);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cvh());
		defaultInterpolatedStringHandler.AppendFormatted(item48.Trace.Count((string t) => t.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bYW(), StringComparison.Ordinal)));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
		defaultInterpolatedStringHandler.AppendFormatted(item51.Trace.Count((string t) => t.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bYW(), StringComparison.Ordinal)));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BGq());
		TuneEngine.UvOutcome? uv = item49.Uv;
		defaultInterpolatedStringHandler.AppendFormatted(uv.HasValue ? new int?(uv.GetValueOrDefault().ShippedKhz / 1000) : null);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
		uv = item52.Uv;
		defaultInterpolatedStringHandler.AppendFormatted(uv.HasValue ? new int?(uv.GetValueOrDefault().ShippedKhz / 1000) : null);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CvI());
		defaultInterpolatedStringHandler.AppendFormatted(item50.BenchSeconds.Count((int x) => x == 10));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
		defaultInterpolatedStringHandler.AppendFormatted(item53.BenchSeconds.Count((int x) => x == 8));
		Chk(text8, item54, defaultInterpolatedStringHandler.ToStringAndClear());
		SimPort.Spec spec2 = RunCard with
		{
			EdgeBaseC = 82f
		};
		tuning = null;
		TuneOutcome item55 = DriveRun(spec2, RunSetup(temp: true, null, 40, tuning), TuneEngine.Mutation.None).Out;
		tuning = Plan((_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cvi(), 3.0));
		TuneOutcome item56 = DriveRun(spec2, RunSetup(temp: true, null, 40, tuning), TuneEngine.Mutation.None).Out;
		string text9 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CvJ();
		bool item57 = item55.Trace.Count((string t) => t.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eSU(), StringComparison.Ordinal)) > 1 && item56.Trace.Count((string t) => t.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eSU(), StringComparison.Ordinal)) == 1;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(18, 3);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cvj());
		defaultInterpolatedStringHandler.AppendFormatted(string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG(), item55.Trace.Where((string t) => t.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eSU(), StringComparison.Ordinal))));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CvK());
		defaultInterpolatedStringHandler.AppendFormatted(string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG(), item56.Trace.Where((string t) => t.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eSU(), StringComparison.Ordinal))));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cvk());
		defaultInterpolatedStringHandler.AppendFormatted(item55.Trace.Count((string t) => t.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fCE(), StringComparison.Ordinal)));
		Chk(text9, item57, defaultInterpolatedStringHandler.ToStringAndClear());
		SimPort.Spec spec3 = RunCard with
		{
			EdgeBaseC = 82f
		};
		tuning = null;
		TuneOutcome item58 = DriveRun(spec3, RunSetup(temp: true, null, 0, tuning), TuneEngine.Mutation.None).Out;
		tuning = Plan((_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CvL(), 78.0));
		TuneOutcome item59 = DriveRun(spec3, RunSetup(temp: true, null, 0, tuning), TuneEngine.Mutation.None).Out;
		string text10 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cvl();
		bool item60 = !item58.Trace.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CvM()) && item59.Trace.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CvM());
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(11, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bkh());
		defaultInterpolatedStringHandler.AppendFormatted(item58.Trace.Count((string t) => t == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CvM()));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CVX());
		defaultInterpolatedStringHandler.AppendFormatted(item59.Trace.Count((string t) => t == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CvM()));
		Chk(text10, item60, defaultInterpolatedStringHandler.ToStringAndClear());
		PowerCapPhase.Setup value = new PowerCapPhase.Setup(0, 300000, 200000, 1604.0, 1.005, 1400.0, 0, 300000, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		SimPort.Spec spec4 = RunCard with
		{
			RefuseLock = true
		};
		TuneOutcome item61 = DriveRun(spec4, RunSetup(temp: true, value), TuneEngine.Mutation.None).Out;
		TuneOutcome item62 = DriveRun(spec4, RunSetup(temp: true, value, 0, Plan((_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cvm(), 8.0))), TuneEngine.Mutation.None).Out;
		Chk(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CvN(), item61.Trace.Any((string t) => t.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fCD(), StringComparison.Ordinal) && t.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fCe(), StringComparison.Ordinal)) && item62.Trace.Any((string t) => t.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fCd(), StringComparison.Ordinal) && t.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fCe(), StringComparison.Ordinal)), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bkh() + item61.Trace.FirstOrDefault((string t) => t.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fCe(), StringComparison.Ordinal)) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CVX() + item62.Trace.FirstOrDefault((string t) => t.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fCe(), StringComparison.Ordinal)));
		SimPort.Spec spec5 = RunCard with
		{
			StuckClockMhz = 600,
			UnstableAtKhz = 75000
		};
		tuning = null;
		TuneCtx item63 = DriveRun(spec5, RunSetup(temp: true, null, 0, tuning), TuneEngine.Mutation.None).Ctx;
		tuning = Plan((_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cvn(), 10.0), (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CvO(), 1.0));
		TuneCtx item64 = DriveRun(spec5, RunSetup(temp: true, null, 0, tuning), TuneEngine.Mutation.None).Ctx;
		string text11 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cvo();
		NvRun.Outcome? run = item63.Run;
		int num3;
		if (run.HasValue && run.GetValueOrDefault().ClockStuck)
		{
			run = item64.Run;
			num3 = ((run.HasValue && !run.GetValueOrDefault().ClockStuck) ? 1 : 0);
		}
		else
		{
			num3 = 0;
		}
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(32, 7);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CvP());
		defaultInterpolatedStringHandler.AppendFormatted(item63.Run?.ClockStuck);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
		defaultInterpolatedStringHandler.AppendFormatted(item64.Run?.ClockStuck);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CPV());
		defaultInterpolatedStringHandler.AppendFormatted(item63.Perf?.TunedScore, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aKq());
		defaultInterpolatedStringHandler.AppendFormatted(item63.Run?.Hot?.Score, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DU());
		PerfGatePhase.Outcome? perf = item63.Perf;
		defaultInterpolatedStringHandler.AppendFormatted(perf.HasValue ? new int?(perf.GetValueOrDefault().OffsetKhz / 1000) : null);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cvp());
		defaultInterpolatedStringHandler.AppendFormatted(item63.Perf?.Perf?.Mhz);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
		defaultInterpolatedStringHandler.AppendFormatted(item63.Run?.Hot?.Last.Mhz);
		Chk(text11, (byte)num3 != 0, defaultInterpolatedStringHandler.ToStringAndClear());
		TuneCtx tuneCtx = new TuneCtx
		{
			Braked = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CvQ()
		};
		SimPort simPort = new SimPort(ScanCard);
		TuneOutcome tuneOutcome = TunePump.Drive(tuneCtx, AmdMaxCoolPhase.Run(tuneCtx, Mc(ScanCard), TuneEngine.Mutation.None), new LiveCardSink(simPort));
		TuneCtx tuneCtx2 = new TuneCtx
		{
			Braked = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cvq()
		};
		TuneOutcome tuneOutcome2 = TunePump.Drive(tuneCtx2, AmdClockCoolPhase.Run(tuneCtx2, Cc(ScanCard), TuneEngine.Mutation.None), new LiveCardSink(new SimPort(ScanCard)));
		string text12 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CvR();
		AmdMaxCoolPhase.Outcome? amdMaxCool = tuneCtx.AmdMaxCool;
		int num4;
		if (amdMaxCool.HasValue)
		{
			AmdMaxCoolPhase.Outcome valueOrDefault = amdMaxCool.GetValueOrDefault();
			if (!valueOrDefault.Accepted && valueOrDefault.Why.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cvr(), StringComparison.Ordinal))
			{
				AmdClockCoolPhase.Outcome? amdClockCool = tuneCtx2.AmdClockCool;
				if (amdClockCool.HasValue)
				{
					AmdClockCoolPhase.Outcome valueOrDefault2 = amdClockCool.GetValueOrDefault();
					if (!valueOrDefault2.Accepted && valueOrDefault2.Why.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cvr(), StringComparison.Ordinal) && simPort.BenchSeconds.Count == 0 && tuneOutcome.Trace.Any((string t) => t.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fCF(), StringComparison.Ordinal) && t.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cvr(), StringComparison.Ordinal)))
					{
						num4 = (tuneOutcome2.Trace.Any((string t) => t.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fCf(), StringComparison.Ordinal) && t.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cvr(), StringComparison.Ordinal)) ? 1 : 0);
						goto IL_17ce;
					}
				}
			}
		}
		num4 = 0;
		goto IL_17ce;
		IL_17ce:
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(16, 3);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CQC());
		defaultInterpolatedStringHandler.AppendFormatted(tuneCtx.AmdMaxCool?.Why);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Crf());
		defaultInterpolatedStringHandler.AppendFormatted(tuneCtx2.AmdClockCool?.Why);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.COm());
		defaultInterpolatedStringHandler.AppendFormatted(simPort.BenchSeconds.Count);
		Chk(text12, (byte)num4 != 0, defaultInterpolatedStringHandler.ToStringAndClear());
		EngineTuning value2 = Plan((_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CvS(), 1.0));
		SimPort.Spec spec6 = AmdCard with
		{
			FlatFromKhz = 60000
		};
		TuneOutcome item65 = DriveAmd(spec6, AmdSetup(), TuneEngine.Mutation.None).Out;
		TuneOutcome item66 = DriveAmd(spec6, AmdSetup(volt: true, power: true, powerFatal: false, 3, value2), TuneEngine.Mutation.None, value2).Out;
		string text13 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cvs();
		bool item67 = item66.Trace.Count((string t) => t.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fCG(), StringComparison.Ordinal)) < item65.Trace.Count((string t) => t.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fCG(), StringComparison.Ordinal));
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(16, 3);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CvT());
		defaultInterpolatedStringHandler.AppendFormatted(item65.Trace.Count((string t) => t.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fCG(), StringComparison.Ordinal)));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
		defaultInterpolatedStringHandler.AppendFormatted(item66.Trace.Count((string t) => t.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fCG(), StringComparison.Ordinal)));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cvt());
		defaultInterpolatedStringHandler.AppendFormatted(string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET(), item65.Trace.Where((string t) => t.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eQc(), StringComparison.Ordinal))));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cY());
		Chk(text13, item67, defaultInterpolatedStringHandler.ToStringAndClear());
		(int, int, int) tuple5 = GpuTuneService.MemSweepPlan(4050000, 1000000, EngineTuning.Builtin.Vram);
		EngineTuning.VramT vram = Plan((_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CvU(), 0.02)).Vram;
		(int, int, int) tuple6 = GpuTuneService.MemSweepPlan(4050000, 1000000, vram);
		string text14 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cvu();
		bool item68 = tuple5.Item1 == (int)(4050000.0 * EngineTuning.Builtin.Vram.MaxRelative) && tuple6.Item1 == 81000 && tuple6.Item2 < tuple5.Item2;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(19, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CvV());
		defaultInterpolatedStringHandler.AppendFormatted(tuple5.Item2 / 1000);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cvv());
		defaultInterpolatedStringHandler.AppendFormatted(tuple6.Item2 / 1000);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aeb());
		Chk(text14, item68, defaultInterpolatedStringHandler.ToStringAndClear());
		(int, int, int) tuple7 = GpuTuneService.MemSweepPlan(4050000, 1000000, Plan((_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CvW(), 16.0)).Vram);
		(int, int, int) tuple8 = GpuTuneService.MemSweepPlan(4050000, 1000000, Plan((_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cvw(), 25000.0)).Vram);
		string text15 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CvX();
		bool item69 = tuple5.Item3 == EngineTuning.Builtin.Vram.StepMinKhz && tuple7.Item3 == tuple5.Item3 && tuple8.Item3 == tuple5.Item2 / EngineTuning.Builtin.Vram.StepDivisor && tuple8.Item3 < tuple5.Item3;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(30, 3);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bkh());
		defaultInterpolatedStringHandler.AppendFormatted(tuple5.Item3 / 1000);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cvx());
		defaultInterpolatedStringHandler.AppendFormatted(tuple7.Item3 / 1000);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CvY());
		defaultInterpolatedStringHandler.AppendFormatted(tuple8.Item3 / 1000);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aeb());
		Chk(text15, item69, defaultInterpolatedStringHandler.ToStringAndClear());
		(int, int, int) tuple9 = GpuTuneService.MemSweepPlan(12500000, 1000000, EngineTuning.Builtin.Vram);
		(int, int, int) tuple10 = GpuTuneService.MemSweepPlan(12500000, 1000000, Plan((_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CvW(), 16.0)).Vram);
		string text16 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cvy();
		bool item70 = tuple9.Item3 == tuple9.Item2 / EngineTuning.Builtin.Vram.StepDivisor && tuple10.Item3 == tuple9.Item2 / 16 && tuple10.Item3 < tuple9.Item3;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(29, 3);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CvZ());
		defaultInterpolatedStringHandler.AppendFormatted(tuple9.Item2 / 1000);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cvz());
		defaultInterpolatedStringHandler.AppendFormatted(tuple9.Item3 / 1000);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cvx());
		defaultInterpolatedStringHandler.AppendFormatted(tuple10.Item3 / 1000);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aeb());
		Chk(text16, item70, defaultInterpolatedStringHandler.ToStringAndClear());
		(int, int, int) tuple11 = GpuTuneService.MemSweepPlan(0, 1000000, Plan((_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CWA(), 50000.0)).Vram);
		string text17 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CWa();
		bool item71 = GpuTuneService.MemSweepPlan(0, 1000000, EngineTuning.Builtin.Vram).RelCapKhz == EngineTuning.Builtin.Vram.UnreadableStockCapKhz && tuple11.Item1 == 50000 && tuple11.Item2 == 50000;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(19, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CvV());
		defaultInterpolatedStringHandler.AppendFormatted(GpuTuneService.MemSweepPlan(0, 1000000, EngineTuning.Builtin.Vram).RelCapKhz / 1000);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cvv());
		defaultInterpolatedStringHandler.AppendFormatted(tuple11.Item1 / 1000);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aeb());
		Chk(text17, item71, defaultInterpolatedStringHandler.ToStringAndClear());
		SimPort simPort2 = new SimPort(MemCard);
		TuneCtx ctx = new TuneCtx();
		TunePump.Drive(ctx, VramGainPhase.Run(ctx, new VramGainPhase.Setup(300000), TuneEngine.Mutation.None), new LiveCardSink(simPort2));
		SimPort simPort3 = new SimPort(MemCard);
		TuneCtx tuneCtx3 = new TuneCtx();
		EngineTuning value3 = Plan((_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CWB(), 2.0));
		TunePump.Drive(tuneCtx3, VramGainPhase.Run(tuneCtx3, new VramGainPhase.Setup(300000, 0, value3), TuneEngine.Mutation.None), new LiveCardSink(simPort3, writesToRealSettings: false, null, value3));
		string text18 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CWb();
		int num5;
		if (simPort2.MemBenches == 2 * EngineTuning.Builtin.Vram.GainPairs && simPort3.MemBenches == 4)
		{
			VramGainPhase.Outcome? vramGain = tuneCtx3.VramGain;
			num5 = ((vramGain.HasValue && vramGain.GetValueOrDefault().Pairs == 2) ? 1 : 0);
		}
		else
		{
			num5 = 0;
		}
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(18, 3);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bkh());
		defaultInterpolatedStringHandler.AppendFormatted(simPort2.MemBenches);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CVX());
		defaultInterpolatedStringHandler.AppendFormatted(simPort3.MemBenches);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ceh());
		defaultInterpolatedStringHandler.AppendFormatted(tuneCtx3.VramGain?.Pairs);
		Chk(text18, (byte)num5 != 0, defaultInterpolatedStringHandler.ToStringAndClear());
		return r;
		void Chk(string text, bool item29, string d)
		{
			r.Add((_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CYt() + text, item29, d));
		}
	}

	private static List<(string Check, bool Ok, string Detail)> AssertAmdPort()
	{
		List<(string, bool, string)> r = new List<(string, bool, string)>();
		FakeAmd fakeAmd = new FakeAmd();
		LeverWrite leverWrite = fakeAmd.Port().Write(LeverSet.Stock);
		string text2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CWC();
		bool item2 = fakeAmd.Calls.Count == 1 && fakeAmd.Calls[0] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZv() && leverWrite.Seat == LeverSeat.Seated;
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(14, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CWc());
		defaultInterpolatedStringHandler.AppendFormatted(string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG(), fakeAmd.Calls));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CWD());
		defaultInterpolatedStringHandler.AppendFormatted(leverWrite.Seat);
		Chk(text2, item2, defaultInterpolatedStringHandler.ToStringAndClear());
		FakeAmd fakeAmd2 = new FakeAmd
		{
			Back = new AmdGpuPort.Readback(-136, -60, null, null)
		};
		LeverWrite leverWrite2 = fakeAmd2.Port().Write(new LeverSet(-136000, 0, 0, 0, -60, 0));
		string text3 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CWd();
		bool item3 = fakeAmd2.Calls.Count == 3 && fakeAmd2.Calls[0] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZv() && fakeAmd2.Calls.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CWE()) && fakeAmd2.Calls.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CWe()) && !fakeAmd2.Calls.Any((string c) => c.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MM(), StringComparison.Ordinal)) && leverWrite2.Seat == LeverSeat.Seated;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(14, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CWc());
		defaultInterpolatedStringHandler.AppendFormatted(string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG(), fakeAmd2.Calls));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CWD());
		defaultInterpolatedStringHandler.AppendFormatted(leverWrite2.Seat);
		Chk(text3, item3, defaultInterpolatedStringHandler.ToStringAndClear());
		FakeAmd fakeAmd3 = new FakeAmd
		{
			ResetOk = false
		};
		LeverWrite leverWrite3 = fakeAmd3.Port().Write(new LeverSet(-136000, 0, 0, 0, -60, 0));
		string text4 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CWF();
		bool item4 = leverWrite3.Seat == LeverSeat.Refused && fakeAmd3.Calls.Count == 1 && leverWrite3.Why.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.pr(), StringComparison.Ordinal);
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(19, 3);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BJP());
		defaultInterpolatedStringHandler.AppendFormatted(leverWrite3.Seat);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CWf());
		defaultInterpolatedStringHandler.AppendFormatted(string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG(), fakeAmd3.Calls));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CWG());
		defaultInterpolatedStringHandler.AppendFormatted(leverWrite3.Why);
		Chk(text4, item4, defaultInterpolatedStringHandler.ToStringAndClear());
		FakeAmd obj = new FakeAmd
		{
			CoreOk = false
		};
		List<int> list = new List<int>();
		LeverWrite leverWrite4 = obj.Port(list).Write(new LeverSet(-136000, 0, 0, 0, -60, 0));
		string text5 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CWg();
		bool item5 = leverWrite4.Seat == LeverSeat.Refused && leverWrite4.Why.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CWH(), StringComparison.Ordinal) && list.Count == 2 && list[0] == -136000 && list[1] == 0;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(22, 3);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BJP());
		defaultInterpolatedStringHandler.AppendFormatted(leverWrite4.Seat);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BJp());
		defaultInterpolatedStringHandler.AppendFormatted(leverWrite4.Why);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CWh());
		defaultInterpolatedStringHandler.AppendFormatted(string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG(), list));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cY());
		Chk(text5, item5, defaultInterpolatedStringHandler.ToStringAndClear());
		LeverWrite leverWrite5 = new FakeAmd
		{
			Back = new AmdGpuPort.Readback(null, null, -50, null)
		}.Port().Write(new LeverSet(0, 0, 0, 0, -60, 15));
		string text6 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CWI();
		bool item6 = leverWrite5.Seat == LeverSeat.Refused && leverWrite5.Why.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MM(), StringComparison.Ordinal);
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(10, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BJP());
		defaultInterpolatedStringHandler.AppendFormatted(leverWrite5.Seat);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BJp());
		defaultInterpolatedStringHandler.AppendFormatted(leverWrite5.Why);
		Chk(text6, item6, defaultInterpolatedStringHandler.ToStringAndClear());
		LeverWrite leverWrite6 = new FakeAmd().Port().Write(new LeverSet(0, 0, 0, 0, -60, 0));
		string text7 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CWi();
		bool item7 = leverWrite6.Seat == LeverSeat.Unverified && leverWrite6.Actual.AmdVoltCapMv == -60;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(13, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BJP());
		defaultInterpolatedStringHandler.AppendFormatted(leverWrite6.Seat);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CWJ());
		defaultInterpolatedStringHandler.AppendFormatted(leverWrite6.Actual.Brief());
		Chk(text7, item7, defaultInterpolatedStringHandler.ToStringAndClear());
		LeverWrite leverWrite7 = new FakeAmd
		{
			Back = new AmdGpuPort.Readback(-136, -60, null, null)
		}.Port().Write(new LeverSet(-136000, 0, 0, 0, -60, 0));
		string text8 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CWj();
		bool item8 = leverWrite7.Seat == LeverSeat.Seated && leverWrite7.Actual.CoreOffsetKhz == -136000 && leverWrite7.Actual.AmdVoltCapMv == -60;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(13, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BJP());
		defaultInterpolatedStringHandler.AppendFormatted(leverWrite7.Seat);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CWJ());
		defaultInterpolatedStringHandler.AppendFormatted(leverWrite7.Actual.Brief());
		Chk(text8, item8, defaultInterpolatedStringHandler.ToStringAndClear());
		FakeAmd fakeAmd4 = new FakeAmd();
		List<int> list2 = new List<int>();
		fakeAmd4.Port(list2).RestoreStock();
		string text9 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CWK();
		bool item9 = fakeAmd4.Calls.Count == 1 && fakeAmd4.Calls[0] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZv() && list2.Count == 1 && list2[0] == 0;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(20, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CWc());
		defaultInterpolatedStringHandler.AppendFormatted(string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG(), fakeAmd4.Calls));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CWk());
		defaultInterpolatedStringHandler.AppendFormatted(string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG(), list2));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cY());
		Chk(text9, item9, defaultInterpolatedStringHandler.ToStringAndClear());
		FakeAmd fakeAmd5 = new FakeAmd();
		List<int> list3 = new List<int>();
		LeverWrite leverWrite8 = fakeAmd5.Port(list3).Write(new LeverSet(90000, 0, 0, 0, 0, 50));
		int num = fakeAmd5.Calls.IndexOf(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CWL());
		string text10 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CWl();
		bool item10 = fakeAmd5.Markers.Count == 1 && fakeAmd5.Markers[0].Open && num >= 0 && fakeAmd5.Markers[0].CallsBefore == num && fakeAmd5.Calls.SequenceEqual(new string[3]
		{
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZv(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CWL(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CWM()
		}) && list3.SequenceEqual(new int[1] { 90000 }) && leverWrite8.Seat != LeverSeat.Refused;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(37, 4);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CWm());
		defaultInterpolatedStringHandler.AppendFormatted(fakeAmd5.MarkerTrail);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CWN());
		defaultInterpolatedStringHandler.AppendFormatted(string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG(), fakeAmd5.Calls));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CWk());
		defaultInterpolatedStringHandler.AppendFormatted(string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG(), list3));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CWD());
		defaultInterpolatedStringHandler.AppendFormatted(leverWrite8.Seat);
		Chk(text10, item10, defaultInterpolatedStringHandler.ToStringAndClear());
		FakeAmd fakeAmd6 = new FakeAmd();
		List<int> list4 = new List<int>();
		AmdGpuPort amdGpuPort = fakeAmd6.Port(list4);
		amdGpuPort.Write(new LeverSet(0, 0, 0, 0, 0, 15));
		bool markerArmed = fakeAmd6.MarkerArmed;
		amdGpuPort.Write(new LeverSet(0, 0, 0, 0, 0, 15));
		bool markerArmed2 = fakeAmd6.MarkerArmed;
		amdGpuPort.Bench(10, sampled: true);
		bool markerArmed3 = fakeAmd6.MarkerArmed;
		string text11 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CWn();
		bool item11 = markerArmed && markerArmed2 && !markerArmed3;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(34, 4);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CWO());
		defaultInterpolatedStringHandler.AppendFormatted(markerArmed);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bke());
		defaultInterpolatedStringHandler.AppendFormatted(markerArmed2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CWo());
		defaultInterpolatedStringHandler.AppendFormatted(markerArmed3);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CWP());
		defaultInterpolatedStringHandler.AppendFormatted(fakeAmd6.MarkerTrail);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cY());
		Chk(text11, item11, defaultInterpolatedStringHandler.ToStringAndClear());
		int count = fakeAmd6.Markers.Count;
		amdGpuPort.Write(new LeverSet(30000, 0, 0, 0, 0, 15));
		string text12 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CWp();
		bool item12 = !fakeAmd6.MarkerArmed && !fakeAmd6.Markers.Skip(count).Any(((bool Open, int CallsBefore) m) => m.Open) && list4.LastOrDefault() == 30000;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(48, 4);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CWQ());
		defaultInterpolatedStringHandler.AppendFormatted(fakeAmd6.MarkerArmed);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CWq());
		defaultInterpolatedStringHandler.AppendFormatted(fakeAmd6.Markers.Skip(count).Count(((bool Open, int CallsBefore) m) => m.Open));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CWR());
		defaultInterpolatedStringHandler.AppendFormatted(list4.LastOrDefault());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CWP());
		defaultInterpolatedStringHandler.AppendFormatted(fakeAmd6.MarkerTrail);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cY());
		Chk(text12, item12, defaultInterpolatedStringHandler.ToStringAndClear());
		amdGpuPort.Write(new LeverSet(30000, 0, 0, 0, 0, 25));
		Chk(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CWr(), fakeAmd6.MarkerArmed, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CWm() + fakeAmd6.MarkerTrail + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cY());
		FakeAmd fakeAmd7 = new FakeAmd
		{
			BenchScore = 0.0
		};
		AmdGpuPort amdGpuPort2 = fakeAmd7.Port();
		amdGpuPort2.Write(new LeverSet(0, 0, 0, 0, 0, 50));
		amdGpuPort2.Bench(10, sampled: true);
		amdGpuPort2.Burst(12);
		Chk(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CWS(), fakeAmd7.MarkerArmed, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CWm() + fakeAmd7.MarkerTrail + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cY());
		FakeAmd fakeAmd8 = new FakeAmd
		{
			Back = new AmdGpuPort.Readback(null, null, 50, null)
		};
		AmdGpuPort amdGpuPort3 = fakeAmd8.Port();
		amdGpuPort3.Write(new LeverSet(0, 0, 0, 0, 0, 50));
		bool markerArmed4 = fakeAmd8.MarkerArmed;
		fakeAmd8.Back = new AmdGpuPort.Readback(null, null, 0, null);
		fakeAmd8.Calls.Clear();
		LeverWrite leverWrite9 = amdGpuPort3.Write(new LeverSet(60000, 0, 0, 0, 0, 0));
		string text13 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CWs();
		bool item13 = markerArmed4 && !fakeAmd8.MarkerArmed && fakeAmd8.Calls.Count > 0 && fakeAmd8.Calls[0] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZv() && !fakeAmd8.Calls.Any((string c) => c.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MM(), StringComparison.Ordinal)) && leverWrite9.Seat != LeverSeat.Refused;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(38, 4);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CWT());
		defaultInterpolatedStringHandler.AppendFormatted(markerArmed4);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CWP());
		defaultInterpolatedStringHandler.AppendFormatted(fakeAmd8.MarkerTrail);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CWN());
		defaultInterpolatedStringHandler.AppendFormatted(string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG(), fakeAmd8.Calls));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CWD());
		defaultInterpolatedStringHandler.AppendFormatted(leverWrite9.Seat);
		Chk(text13, item13, defaultInterpolatedStringHandler.ToStringAndClear());
		FakeAmd fakeAmd9 = new FakeAmd
		{
			Back = new AmdGpuPort.Readback(null, null, 50, null)
		};
		AmdGpuPort amdGpuPort4 = fakeAmd9.Port();
		amdGpuPort4.Write(new LeverSet(0, 0, 0, 0, 0, 50));
		LeverWrite leverWrite10 = amdGpuPort4.Write(new LeverSet(60000, 0, 0, 0, 0, 0));
		string text14 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CWt();
		bool item14 = leverWrite10.Seat == LeverSeat.Refused && leverWrite10.Why.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MM(), StringComparison.Ordinal) && fakeAmd9.MarkerArmed;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(21, 3);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BJP());
		defaultInterpolatedStringHandler.AppendFormatted(leverWrite10.Seat);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BJp());
		defaultInterpolatedStringHandler.AppendFormatted(leverWrite10.Why);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CWP());
		defaultInterpolatedStringHandler.AppendFormatted(fakeAmd9.MarkerTrail);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cY());
		Chk(text14, item14, defaultInterpolatedStringHandler.ToStringAndClear());
		amdGpuPort4.RestoreStock();
		bool markerArmed5 = fakeAmd9.MarkerArmed;
		fakeAmd9.Back = new AmdGpuPort.Readback(null, null, 0, null);
		amdGpuPort4.RestoreStock();
		string text15 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CWU();
		bool item15 = markerArmed5 && !fakeAmd9.MarkerArmed;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(29, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CWu());
		defaultInterpolatedStringHandler.AppendFormatted(markerArmed5);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CWP());
		defaultInterpolatedStringHandler.AppendFormatted(fakeAmd9.MarkerTrail);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cY());
		Chk(text15, item15, defaultInterpolatedStringHandler.ToStringAndClear());
		FakeAmd fakeAmd10 = new FakeAmd();
		AmdGpuPort amdGpuPort5 = fakeAmd10.Port();
		amdGpuPort5.Write(new LeverSet(0, 0, 0, 0, 0, 50));
		fakeAmd10.ResetOk = false;
		amdGpuPort5.RestoreStock();
		Chk(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CWV(), fakeAmd10.MarkerArmed, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CWm() + fakeAmd10.MarkerTrail + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cY());
		FakeAmd fakeAmd11 = new FakeAmd
		{
			PowerOk = false,
			Back = new AmdGpuPort.Readback(null, null, 20, null)
		};
		LeverWrite leverWrite11 = fakeAmd11.Port().Write(new LeverSet(0, 0, 0, 0, 0, 50));
		string text16 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CWv();
		bool item16 = leverWrite11.Seat == LeverSeat.Refused && leverWrite11.Why.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MM(), StringComparison.Ordinal) && fakeAmd11.MarkerArmed;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(21, 3);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BJP());
		defaultInterpolatedStringHandler.AppendFormatted(leverWrite11.Seat);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BJp());
		defaultInterpolatedStringHandler.AppendFormatted(leverWrite11.Why);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CWP());
		defaultInterpolatedStringHandler.AppendFormatted(fakeAmd11.MarkerTrail);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cY());
		Chk(text16, item16, defaultInterpolatedStringHandler.ToStringAndClear());
		FakeAmd fakeAmd12 = new FakeAmd();
		AmdGpuPort amdGpuPort6 = fakeAmd12.Port();
		amdGpuPort6.Write(new LeverSet(0, 0, 0, 0, 0, 50));
		amdGpuPort6.Write(new LeverSet(60000, 0, 0, 0, 0, 0));
		bool markerArmed6 = fakeAmd12.MarkerArmed;
		amdGpuPort6.RestoreStock();
		bool markerArmed7 = fakeAmd12.MarkerArmed;
		FakeAmd fakeAmd13 = new FakeAmd();
		AmdGpuPort amdGpuPort7 = fakeAmd13.Port();
		amdGpuPort7.Write(new LeverSet(0, 0, 0, 0, 0, 50));
		fakeAmd13.Back = new AmdGpuPort.Readback(null, null, 0, null);
		amdGpuPort7.Write(new LeverSet(60000, 0, 0, 0, 0, 0));
		string text17 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CWW();
		bool item17 = markerArmed6 && markerArmed7 && !fakeAmd13.MarkerArmed;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(79, 4);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CWw());
		defaultInterpolatedStringHandler.AppendFormatted(markerArmed6);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CWX());
		defaultInterpolatedStringHandler.AppendFormatted(markerArmed7);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CWP());
		defaultInterpolatedStringHandler.AppendFormatted(fakeAmd12.MarkerTrail);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CWx());
		defaultInterpolatedStringHandler.AppendFormatted(fakeAmd13.MarkerTrail);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cY());
		Chk(text17, item17, defaultInterpolatedStringHandler.ToStringAndClear());
		FakeAmd fakeAmd14 = new FakeAmd();
		AmdGpuPort amdGpuPort8 = fakeAmd14.Port();
		amdGpuPort8.Write(new LeverSet(0, 0, 0, 0, 0, 50));
		bool markerArmed8 = fakeAmd14.MarkerArmed;
		amdGpuPort8.Bench(10, sampled: true);
		bool markerArmed9 = fakeAmd14.MarkerArmed;
		amdGpuPort8.RestoreStock();
		amdGpuPort8.Write(new LeverSet(0, 0, 0, 0, 0, 50));
		string text18 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CWY();
		bool item18 = markerArmed8 && !markerArmed9 && fakeAmd14.MarkerArmed;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(28, 3);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CWO());
		defaultInterpolatedStringHandler.AppendFormatted(markerArmed8);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CWy());
		defaultInterpolatedStringHandler.AppendFormatted(markerArmed9);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CWP());
		defaultInterpolatedStringHandler.AppendFormatted(fakeAmd14.MarkerTrail);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cY());
		Chk(text18, item18, defaultInterpolatedStringHandler.ToStringAndClear());
		FakeAmd fakeAmd15 = new FakeAmd();
		AmdGpuPort amdGpuPort9 = fakeAmd15.Port();
		amdGpuPort9.Write(new LeverSet(0, 0, 0, 0, 0, 50));
		bool markerArmed10 = fakeAmd15.MarkerArmed;
		amdGpuPort9.Burst(12);
		FakeAmd fakeAmd16 = new FakeAmd
		{
			BenchScore = 0.0
		};
		AmdGpuPort amdGpuPort10 = fakeAmd16.Port();
		amdGpuPort10.Write(new LeverSet(0, 0, 0, 0, 0, 50));
		amdGpuPort10.Burst(12);
		string text19 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CWZ();
		bool item19 = markerArmed10 && !fakeAmd15.MarkerArmed && fakeAmd16.MarkerArmed;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(52, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CWz());
		defaultInterpolatedStringHandler.AppendFormatted(fakeAmd15.MarkerTrail);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CwA());
		defaultInterpolatedStringHandler.AppendFormatted(fakeAmd16.MarkerTrail);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cY());
		Chk(text19, item19, defaultInterpolatedStringHandler.ToStringAndClear());
		FakeAmd fakeAmd17 = new FakeAmd();
		AmdGpuPort amdGpuPort11 = fakeAmd17.Port();
		amdGpuPort11.Write(new LeverSet(0, 0, 0, 0, 0, 15));
		amdGpuPort11.Bench(10, sampled: true);
		amdGpuPort11.RecoverDriver();
		amdGpuPort11.Write(new LeverSet(30000, 0, 0, 0, 0, 15));
		FakeAmd fakeAmd18 = new FakeAmd();
		AmdGpuPort amdGpuPort12 = fakeAmd18.Port();
		amdGpuPort12.Write(new LeverSet(0, 0, 0, 0, 0, 15));
		amdGpuPort12.Bench(10, sampled: true);
		amdGpuPort12.Write(new LeverSet(30000, 0, 0, 0, 0, 15));
		string text20 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cwa();
		bool item20 = fakeAmd17.MarkerArmed && !fakeAmd18.MarkerArmed;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(67, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CwB());
		defaultInterpolatedStringHandler.AppendFormatted(fakeAmd17.MarkerTrail);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cwb());
		defaultInterpolatedStringHandler.AppendFormatted(fakeAmd18.MarkerTrail);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cY());
		Chk(text20, item20, defaultInterpolatedStringHandler.ToStringAndClear());
		(string, int, LeverSeat) tuple = Sweep(odn: true, powerReadable: false);
		(string, int, LeverSeat) tuple2 = Sweep(odn: true, powerReadable: true);
		(string, int, LeverSeat) tuple3 = Sweep(odn: false, powerReadable: false);
		string text21 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CwC();
		bool item21 = tuple.Item1 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bkc() && tuple.Item2 == -50 && tuple2.Item1 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZv() && tuple2.Item2 == 0 && tuple3.Item1 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZv() && tuple3.Item2 == 0;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(129, 7);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cwc());
		defaultInterpolatedStringHandler.AppendFormatted(tuple.Item1);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CwD());
		defaultInterpolatedStringHandler.AppendFormatted(tuple.Item2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cwd());
		defaultInterpolatedStringHandler.AppendFormatted(tuple.Item3);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.asa());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CwE());
		defaultInterpolatedStringHandler.AppendFormatted(tuple2.Item1);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cwe());
		defaultInterpolatedStringHandler.AppendFormatted(tuple2.Item2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.asa());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CwF());
		defaultInterpolatedStringHandler.AppendFormatted(tuple3.Item1);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cwe());
		defaultInterpolatedStringHandler.AppendFormatted(tuple3.Item2);
		Chk(text21, item21, defaultInterpolatedStringHandler.ToStringAndClear());
		return r;
		void Chk(string text, bool item, string d)
		{
			r.Add((_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CYU() + text, item, d));
		}
		static (string Trail, int Card, LeverSeat Seat) Sweep(bool odn, bool powerReadable)
		{
			int card = -50;
			List<string> calls = new List<string>();
			LeverWrite leverWrite12 = new AmdGpuPort((int _) => true, (int _) => true, delegate(int p)
			{
				calls.Add(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MM() + p.ToString(CultureInfo.InvariantCulture));
				card = p;
				return true;
			}, Reset, () => new AmdGpuPort.Readback(null, null, Cur(), null), (int sec, bool sampled) => new BenchObserved(1000.0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), null, null, null, null, null, null, null, 1, TimedOut: false, sampled), () => AbortReason.None).Write(new LeverSet(30000, 0, 0, 0, 0, 0));
			return (Trail: string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG(), calls), Card: card, Seat: leverWrite12.Seat);
			int? Cur()
			{
				if (!powerReadable)
				{
					return null;
				}
				return card;
			}
			bool Reset()
			{
				bool flag = GpuTuneService.AmdOdnPowerUnknown(odn, hasPowerLever: true, powerStockKnown: true, Cur());
				calls.Add(flag ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bkc() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZv());
				if (!flag)
				{
					card = 0;
				}
				return true;
			}
		}
	}

	private static List<(string Check, bool Ok, string Detail)> AssertAmdBaselineSeat()
	{
		List<(string, bool, string)> r = new List<(string, bool, string)>();
		(int, string)[] array = new(int, string)[3]
		{
			(-20, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cwf()),
			(20, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CwG()),
			(50, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cwg())
		};
		TuneOutcome item15;
		FakeAmd item16;
		string text21;
		string text22;
		string text23;
		int num3;
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler;
		for (int i = 0; i < array.Length; defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(37, 5), defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CEi()), defaultInterpolatedStringHandler.AppendFormatted(Stop(item15)), defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ayv()), defaultInterpolatedStringHandler.AppendFormatted(text22), defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CwK()), defaultInterpolatedStringHandler.AppendFormatted(item15.Human), defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cwk()), defaultInterpolatedStringHandler.AppendFormatted(text21), defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CwL()), defaultInterpolatedStringHandler.AppendFormatted(string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG(), item16.Calls)), defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cY()), Chk(text23, (byte)num3 != 0, defaultInterpolatedStringHandler.ToStringAndClear()), i++)
		{
			(int, string) tuple = array[i];
			int item13 = tuple.Item1;
			string item14 = tuple.Item2;
			(TuneOutcome O, FakeAmd F) tuple2 = Run(item13);
			item15 = tuple2.O;
			item16 = tuple2.F;
			text21 = GpuTuneService.AmdLeverNotSeatedNote(item15.Note);
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(60, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CwH());
			defaultInterpolatedStringHandler.AppendFormatted(item13, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BSI());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
			text22 = defaultInterpolatedStringHandler.ToStringAndClear();
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(24, 3);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cwh());
			defaultInterpolatedStringHandler.AppendFormatted((item13 < 0) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CwI() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bgr());
			defaultInterpolatedStringHandler.AppendFormatted(Math.Abs(item13));
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cwi());
			defaultInterpolatedStringHandler.AppendFormatted(item14);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
			text23 = defaultInterpolatedStringHandler.ToStringAndClear();
			if (Stop(item15) == text22 && item15.Reason == AbortReason.LeverNotSeated && item15.Human.Length == 0 && !item15.Trace.Any((string t) => t.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eSS(), StringComparison.Ordinal)))
			{
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(5, 1);
				defaultInterpolatedStringHandler.AppendFormatted(item13, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CwJ());
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cwj());
				if (text21.Contains(defaultInterpolatedStringHandler.ToStringAndClear(), StringComparison.Ordinal) && NoHelperWord(item15, text21) && item16.Calls.Count > 0)
				{
					num3 = ((item16.Calls[0] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZv()) ? 1 : 0);
					continue;
				}
			}
			num3 = 0;
		}
		TuneOutcome item17 = Run(0, resetOk: false).O;
		string text24 = GpuTuneService.AmdLeverNotSeatedNote(item17.Note);
		string text25 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cwl();
		bool item18 = Stop(item17) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CwM() && NoHelperWord(item17, text24) && text24.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cwm(), StringComparison.Ordinal) && !text24.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CwN(), StringComparison.Ordinal);
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(13, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CEi());
		defaultInterpolatedStringHandler.AppendFormatted(Stop(item17));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cwn());
		defaultInterpolatedStringHandler.AppendFormatted(text24);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ayj());
		Chk(text25, item18, defaultInterpolatedStringHandler.ToStringAndClear());
		TuneOutcome item19 = Run(0).O;
		string text26 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CwO();
		bool item20 = !item19.Trace.Any((string t) => t.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fCg(), StringComparison.Ordinal)) && item19.Trace.Any((string t) => t.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eSS(), StringComparison.Ordinal));
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(14, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CEi());
		defaultInterpolatedStringHandler.AppendFormatted(Stop(item19));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.COm());
		defaultInterpolatedStringHandler.AppendFormatted(item19.Trace.Count((string t) => t.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eSS(), StringComparison.Ordinal)));
		Chk(text26, item20, defaultInterpolatedStringHandler.ToStringAndClear());
		TuneOutcome item21 = Drive(SimPort.Spec.Rtx3070Ti with
		{
			RefuseAllWrites = true
		}, Base(), TuneEngine.Mutation.None).Out;
		string text27 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cwo();
		bool item22 = Stop(item21) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CwP() && item21.Reason == AbortReason.HelperRefused && item21.Human == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cwp();
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(14, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CEi());
		defaultInterpolatedStringHandler.AppendFormatted(Stop(item21));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CwK());
		defaultInterpolatedStringHandler.AppendFormatted(item21.Human);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ayj());
		Chk(text27, item22, defaultInterpolatedStringHandler.ToStringAndClear());
		LeverWrite leverWrite = new FakeAmd
		{
			PowerOk = false,
			Back = new AmdGpuPort.Readback(null, null, 0, null)
		}.Port().Write(new LeverSet(0, 0, 0, 0, 0, 15));
		LeverWrite leverWrite2 = new FakeAmd
		{
			Back = new AmdGpuPort.Readback(29, null, null, null)
		}.Port().Write(new LeverSet(200000, 0, 0, 0, 0, 0));
		string text28 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CwQ();
		bool item23 = AmdGpuPort.RefusedKind(leverWrite.Why) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cwq() && AmdGpuPort.RefusedKind(leverWrite2.Why) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CwR() && AmdGpuPort.RefusedKind(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cwr()) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cO();
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(29, 4);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CwS());
		defaultInterpolatedStringHandler.AppendFormatted(AmdGpuPort.RefusedKind(leverWrite.Why));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.adC());
		defaultInterpolatedStringHandler.AppendFormatted(leverWrite.Why);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cws());
		defaultInterpolatedStringHandler.AppendFormatted(AmdGpuPort.RefusedKind(leverWrite2.Why));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.adC());
		defaultInterpolatedStringHandler.AppendFormatted(leverWrite2.Why);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
		Chk(text28, item23, defaultInterpolatedStringHandler.ToStringAndClear());
		string[] array2 = new string[5]
		{
			GpuTuneService.AmdLeverNotSeatedNote(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CwT()),
			GpuTuneService.AmdLeverNotSeatedNote(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cwt()),
			GpuTuneService.AmdLeverNotSeatedNote(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CwU()),
			GpuTuneService.AmdLeverNotSeatedNote(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cwu()),
			GpuTuneService.AmdLeverNotSeatedNote(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CwV())
		};
		Chk(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cwv(), array2[0] != array2[1] && array2[1].Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CwW(), StringComparison.Ordinal) && array2[2].Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cww(), StringComparison.Ordinal) && array2[3] == array2[4] && array2[3] != array2[0] && !array2[3].Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CwX(), StringComparison.Ordinal) && array2.All((string text20) => text20.Length > 0 && !text20.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CYV()) && !text20.EndsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dd(), StringComparison.Ordinal)), string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qg(), array2));
		int[] array3 = new int[2] { -20, 50 };
		foreach (int num4 in array3)
		{
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(5, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MM());
			defaultInterpolatedStringHandler.AppendFormatted(num4);
			(TuneOutcome O, EngineJournal.Verdict V) tuple3 = Journalled(defaultInterpolatedStringHandler.ToStringAndClear(), new FakeAmd
			{
				Back = new AmdGpuPort.Readback(0, 0, num4, 0)
			});
			TuneOutcome item24 = tuple3.O;
			EngineJournal.Verdict item25 = tuple3.V;
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(39, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cwx());
			defaultInterpolatedStringHandler.AppendFormatted(num4, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BSI());
			string text29 = defaultInterpolatedStringHandler.ToStringAndClear();
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(49, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CwY());
			defaultInterpolatedStringHandler.AppendFormatted((num4 < 0) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CwI() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bgr());
			defaultInterpolatedStringHandler.AppendFormatted(Math.Abs(num4));
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cwy());
			Chk(defaultInterpolatedStringHandler.ToStringAndClear(), item25.Agrees && !item25.Interrupted && item24.Note == text29 && item25.Recorded?.Note == text29 && item25.Replayed?.Note == text29, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.COM() + item24.Note + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CwZ() + item25.Line);
		}
		var (tuneOutcome, verdict) = Journalled(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cwz(), new FakeAmd
		{
			Back = new AmdGpuPort.Readback(0, 0, 0, 0),
			ResetOk = false
		});
		Chk(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CXA(), verdict.Agrees && !verdict.Interrupted && tuneOutcome.Note == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CwT() && verdict.Replayed?.Note == tuneOutcome.Note, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.COM() + tuneOutcome.Note + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CwZ() + verdict.Line);
		string text30 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CXa();
		bool item26 = AmdGpuPort.RefusedKind(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CXB()) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CXb() && AmdGpuPort.RefusedKind(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CXC()) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CXb() && AmdGpuPort.RefusedKind(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CXc()) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cwz() && AmdGpuPort.RefusedKind(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CXD()) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CXb() && AmdGpuPort.RefusedKind(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CXd()) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cO();
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(28, 3);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CXE());
		defaultInterpolatedStringHandler.AppendFormatted(AmdGpuPort.RefusedKind(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CXB()));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CXe());
		defaultInterpolatedStringHandler.AppendFormatted(AmdGpuPort.RefusedKind(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CXC()));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CXF());
		defaultInterpolatedStringHandler.AppendFormatted(AmdGpuPort.RefusedKind(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CXd()));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ayj());
		Chk(text30, item26, defaultInterpolatedStringHandler.ToStringAndClear());
		(TuneOutcome O, EngineJournal.Verdict V) tuple5 = Journalled(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CXf(), new FakeAmd
		{
			BackAfterResets = (int num2) => new AmdGpuPort.Readback(0, 0, (num2 >= 2) ? 50 : 0, 0)
		});
		TuneOutcome item27 = tuple5.O;
		EngineJournal.Verdict item28 = tuple5.V;
		string text31 = GpuTuneService.AmdLeverNotSeatedNote(item27.Note);
		string text32 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CXG();
		bool item29 = Stop(item27) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CXg() && item27.Reason == AbortReason.LeverNotSeated && item27.Human.Length == 0 && item27.Trace.Any((string t) => t.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eSS(), StringComparison.Ordinal)) && text31.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CXH(), StringComparison.Ordinal) && NoHelperWord(item27, text31) && item28.Agrees;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(31, 4);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CEi());
		defaultInterpolatedStringHandler.AppendFormatted(Stop(item27));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CwK());
		defaultInterpolatedStringHandler.AppendFormatted(item27.Human);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cwk());
		defaultInterpolatedStringHandler.AppendFormatted(text31);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CXh());
		defaultInterpolatedStringHandler.AppendFormatted(item28.Line);
		Chk(text32, item29, defaultInterpolatedStringHandler.ToStringAndClear());
		string text33 = GpuTuneService.AmdLeverNotSeatedNote(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cwt());
		string text34 = GpuTuneService.ForeignAmdLeverText(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CwN(), -20, 9, Array.Empty<string>());
		string text35 = GpuTuneService.ForeignAmdLeverText(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CwN(), 50, 9, new string[1] { _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bOs() });
		string text36 = GpuTuneService.AmdStuckForeignPowerText(-20);
		string text37 = GpuTuneService.ForeignAmdLeverText(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CXI(), 69, 0, Array.Empty<string>());
		Chk(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CXi(), text33.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CXJ(), StringComparison.Ordinal) && text34.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CXj(), StringComparison.Ordinal) && text35.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CXH(), StringComparison.Ordinal) && text36.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CXJ(), StringComparison.Ordinal) && GpuTuneService.SignedPct(-20) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CXK() && GpuTuneService.SignedPct(50) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CXk() && !text37.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CXL(), StringComparison.Ordinal) && text37.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CXl(), StringComparison.Ordinal), string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qg(), text33, text34, text35, text36, text37));
		string text38 = GpuTuneService.AmdLeverNotSeatedNote(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cwt(), powerResetWritten: false);
		string text39 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CXM();
		bool item30 = text38 == GpuTuneService.AmdLeverNotSeatedNote(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CwV()) && text38 != text33;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(21, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CXm());
		defaultInterpolatedStringHandler.AppendFormatted(text38);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CXN());
		defaultInterpolatedStringHandler.AppendFormatted(text33);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ayj());
		Chk(text39, item30, defaultInterpolatedStringHandler.ToStringAndClear());
		string text40 = GpuTuneService.AmdLeverNotSeatedNote(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cwt());
		string text41 = GpuTuneService.AmdLeverNotSeatedNote(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CwT());
		string text42 = A(text40, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cwt());
		string text43 = A(text40, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CwU());
		string text44 = A(text41, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CwT());
		string text45 = A(text41, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CXn());
		string text46 = A(text41, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cwu());
		string text47 = A(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CXO(), null);
		Chk(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CXo(), text42 == text40 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dd() && text43 == text40 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dd() && text44 == text41 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CXP() && text45 == text41 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CXP() && text46 == text41 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CXP() && text47 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CXp(), string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qg(), text42, text44, text47));
		return r;
		static string A(string stop, string? key)
		{
			return GpuTuneService.CalibrationStopAlertText(stop, key);
		}
		void Chk(string text20, bool item12, string d)
		{
			r.Add((_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CYu() + text20, item12, d));
		}
		static (TuneOutcome O, EngineJournal.Verdict V) Journalled(string name, FakeAmd fa)
		{
			string text48 = Path.Combine(Path.GetTempPath(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CpH());
			Directory.CreateDirectory(text48);
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(20, 2);
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CYv());
			defaultInterpolatedStringHandler2.AppendFormatted(name);
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bw());
			defaultInterpolatedStringHandler2.AppendFormatted(Environment.ProcessId);
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cdu());
			string path = Path.Combine(text48, defaultInterpolatedStringHandler2.ToStringAndClear());
			if (File.Exists(path))
			{
				File.Delete(path);
			}
			AmdRun.Setup s = AmdSetup();
			TuneCtx ctx = new TuneCtx();
			TuneOutcome tuneOutcome2;
			using (RunJournal runJournal = RunJournal.OpenAtPath(path))
			{
				EngineJournal.WriteSetup(runJournal, s);
				tuneOutcome2 = TunePump.Drive(ctx, AmdRun.Run(ctx, s, TuneEngine.Mutation.None), new LiveCardSink(new JournallingPort(fa.Port(), runJournal)));
				EngineJournal.WriteOutcome(runJournal, ctx, tuneOutcome2);
			}
			EngineJournal.Verdict item31 = EngineJournal.SelfCheck(File.ReadAllLines(path));
			try
			{
				File.Delete(path);
			}
			catch
			{
			}
			return (O: tuneOutcome2, V: item31);
		}
		static bool NoHelperWord(TuneOutcome o, string note)
		{
			if (!o.Human.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CYV()) && !note.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CYV()))
			{
				return !o.Trace.Any((string t) => t.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CYV()));
			}
			return false;
		}
		static (TuneOutcome O, FakeAmd F) Run(int? powerReadback, bool resetOk = true)
		{
			FakeAmd fakeAmd = new FakeAmd
			{
				Back = new AmdGpuPort.Readback(0, 0, powerReadback, 0),
				ResetOk = resetOk
			};
			TuneCtx ctx2 = new TuneCtx();
			return (O: TunePump.Drive(ctx2, AmdRun.Run(ctx2, AmdSetup(), TuneEngine.Mutation.None), new LiveCardSink(fakeAmd.Port())), F: fakeAmd);
		}
		static string Stop(TuneOutcome o)
		{
			return o.Trace.FirstOrDefault((string t) => t.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.esb(), StringComparison.Ordinal)) ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.zP();
		}
	}

	private static List<(string Check, bool Ok, string Detail)> AssertJournalRow()
	{
		List<(string, bool, string)> r = new List<(string, bool, string)>();
		string text4 = Path.Combine(Path.GetTempPath(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CpH());
		Directory.CreateDirectory(text4);
		string path = Path.Combine(text4, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CXQ());
		if (File.Exists(path))
		{
			File.Delete(path);
		}
		TapePort inner = new TapePort
		{
			Seat = new LeverSet(90000, 2800, 0, 0, 0, 0)
		};
		using (RunJournal journal = RunJournal.OpenAtPath(path))
		{
			JournallingPort journallingPort = new JournallingPort(inner, journal);
			journallingPort.Label(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.zU());
			journallingPort.Write(new LeverSet(120000, 2800, 0, 0, 0, 0));
			journallingPort.Bench(10, sampled: true);
			journallingPort.Burst(12);
		}
		List<JsonElement> list = new List<JsonElement>();
		string[] array = File.ReadAllLines(path);
		foreach (string text5 in array)
		{
			if (text5.Length != 0 && text5[0] == '{')
			{
				JsonElement rootElement = JsonDocument.Parse(text5).RootElement;
				if (rootElement.TryGetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CXq(), out var value) && value.GetString() == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CdG())
				{
					list.Add(rootElement.Clone());
				}
			}
		}
		string text6 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CXR();
		bool item2 = list.Count == 2;
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(5, 1);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CXr());
		defaultInterpolatedStringHandler.AppendFormatted(list.Count);
		Chk(text6, item2, defaultInterpolatedStringHandler.ToStringAndClear());
		if (list.Count == 2)
		{
			JsonElement jsonElement = list[0];
			JsonElement property = jsonElement.GetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CXS());
			Chk(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CXs(), property.TryGetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CXT(), out var value2) && value2.ValueKind == JsonValueKind.Number && Math.Abs(value2.GetDouble() - 61.0) < 0.01, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CXt() + (property.TryGetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CXT(), out var value3) ? value3.ToString() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CXU()));
			string text7 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CXu();
			bool item3 = jsonElement.GetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CXV()).GetInt32() == 2 && jsonElement.GetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.byG()).GetBoolean();
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(12, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CXv());
			defaultInterpolatedStringHandler.AppendFormatted(jsonElement.GetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CXV()));
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CXW());
			defaultInterpolatedStringHandler.AppendFormatted(jsonElement.GetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.byG()));
			Chk(text7, item3, defaultInterpolatedStringHandler.ToStringAndClear());
			string text8 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CXw();
			bool item4 = jsonElement.GetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.byF()).GetInt32() == 90000 && jsonElement.GetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CXX()).GetInt32() == 2800;
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(10, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BQc());
			defaultInterpolatedStringHandler.AppendFormatted(jsonElement.GetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.byF()));
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CPT());
			defaultInterpolatedStringHandler.AppendFormatted(jsonElement.GetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CXX()));
			Chk(text8, item4, defaultInterpolatedStringHandler.ToStringAndClear());
			string text9 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CXx();
			bool item5 = list[1].GetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CXV()).GetInt32() == 0 && !list[1].GetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.byG()).GetBoolean();
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(3, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CXv());
			defaultInterpolatedStringHandler.AppendFormatted(list[1].GetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CXV()));
			Chk(text9, item5, defaultInterpolatedStringHandler.ToStringAndClear());
		}
		return r;
		void Chk(string text3, bool item, string d)
		{
			r.Add((_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CYW() + text3, item, d));
		}
	}

	private static List<(string Check, bool Ok, string Detail)> AssertObserveBridge()
	{
		List<(string, bool, string)> r = new List<(string, bool, string)>();
		Func<int, int?, int, bool> func = AmdGpuService.Landed;
		Chk(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CXY(), func(-500, -500, 0), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		Chk(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CXy(), !func(-500, 0, 0), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CXZ());
		Chk(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CXz(), func(2600, 2601, 2), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CxA());
		Chk(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cxa(), !func(2600, 2518, 2), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		Chk(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CxB(), func(-500, null, 0), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cxb());
		GpuTuneService.LoadStats st = new GpuTuneService.LoadStats(900f, 0f, 900f, 5f, 200f, 0f, 0f, 2500f, 60f, 0f, 62f, null, 55f, 70f, 8);
		BenchObserved benchObserved = GpuTuneService.ToObserved(1000.0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CxC(), st, timedOut: false, sampled: true, null, null, pinBroken: true);
		BenchObserved benchObserved2 = GpuTuneService.ToObserved(1000.0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CxC(), st, timedOut: false, sampled: true);
		string text3 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cxc();
		bool item7 = benchObserved.PinBroken && !benchObserved2.PinBroken;
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(12, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CxD());
		defaultInterpolatedStringHandler.AppendFormatted(benchObserved.PinBroken);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ly());
		defaultInterpolatedStringHandler.AppendFormatted(benchObserved2.PinBroken);
		Chk(text3, item7, defaultInterpolatedStringHandler.ToStringAndClear());
		BenchObserved benchObserved3 = GpuTuneService.ToObserved(1000.0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CxC(), GpuTuneService.LoadStats.Empty, timedOut: false, sampled: false, null, null, pinBroken: true);
		Chk(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cxd(), benchObserved3.PinBroken, $"{benchObserved3.PinBroken}");
		GpuTuneService.LoadStats st2 = GpuTuneService.LoadStats.Empty with
		{
			Mhz = 1308f,
			N = 21
		};
		GpuTuneService.LoadStats st3 = GpuTuneService.LoadStats.Empty with
		{
			Mhz = null,
			N = 21
		};
		Func<float?> clockBack = () => 836f;
		BenchObserved benchObserved4 = GpuTuneService.ToObserved(1262.0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CxC(), st2, timedOut: false, sampled: true, clockBack);
		string text4 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CxE();
		bool item8 = benchObserved4.Mhz.GetValueOrDefault() == 1308f && benchObserved4.InLoadMhz.GetValueOrDefault() == 1308f;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(12, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cxe());
		defaultInterpolatedStringHandler.AppendFormatted(benchObserved4.Mhz);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CxF());
		defaultInterpolatedStringHandler.AppendFormatted(benchObserved4.InLoadMhz);
		Chk(text4, item8, defaultInterpolatedStringHandler.ToStringAndClear());
		BenchObserved benchObserved5 = GpuTuneService.ToObserved(1262.0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CxC(), st3, timedOut: false, sampled: true, clockBack);
		string text5 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cxf();
		bool item9 = benchObserved5.Mhz.GetValueOrDefault() == 836f && !benchObserved5.InLoadMhz.HasValue;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(48, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cxe());
		defaultInterpolatedStringHandler.AppendFormatted(benchObserved5.Mhz);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CxG());
		defaultInterpolatedStringHandler.AppendFormatted((!benchObserved5.InLoadMhz.HasValue) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ke() : $"{benchObserved5.InLoadMhz}");
		Chk(text5, item9, defaultInterpolatedStringHandler.ToStringAndClear());
		string text6 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cxg();
		bool item10 = AmdCombinedPhase.FactoryPowerBaseVerdict(benchObserved5.InLoadMhz, 1366, 30) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aSh() && AmdCombinedPhase.FactoryPowerBaseVerdict(benchObserved5.Mhz, 1366, 30) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aSI() && AmdCombinedPhase.FactoryPowerBaseVerdict(benchObserved4.InLoadMhz, 1366, 30) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aSI();
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(63, 4);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CxH());
		defaultInterpolatedStringHandler.AppendFormatted(AmdCombinedPhase.FactoryPowerBaseVerdict(benchObserved5.InLoadMhz, 1366, 30));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cxh());
		defaultInterpolatedStringHandler.AppendFormatted(benchObserved5.Mhz);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bhm());
		defaultInterpolatedStringHandler.AppendFormatted(AmdCombinedPhase.FactoryPowerBaseVerdict(benchObserved5.Mhz, 1366, 30));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CxI());
		defaultInterpolatedStringHandler.AppendFormatted(AmdCombinedPhase.FactoryPowerBaseVerdict(benchObserved4.InLoadMhz, 1366, 30));
		Chk(text6, item10, defaultInterpolatedStringHandler.ToStringAndClear());
		BenchObserved benchObserved6 = GpuTuneService.ToObserved(1262.0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CxC(), GpuTuneService.LoadStats.Empty, timedOut: false, sampled: false, clockBack);
		Chk(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cxi(), !benchObserved6.Mhz.HasValue && !benchObserved6.InLoadMhz.HasValue, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cxe() + ((!benchObserved6.Mhz.HasValue) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ke() : $"{benchObserved6.Mhz}") + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CxF() + ((!benchObserved6.InLoadMhz.HasValue) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ke() : $"{benchObserved6.InLoadMhz}"));
		Func<float, float, double, double, bool> func2 = (float a, float b, double c, double d) => GpuTuneService.CoolingTradeIsWorthIt(a, b, c, d);
		Chk(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CxJ(), func2(304f, 229f, 5227.0, 5085.871), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cxj());
		Chk(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CxK(), func2(303f, 282f, 5286.0, 5211.996), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cxk());
		Chk(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CxL(), !func2(300f, 294f, 5000.0, 4500.0), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cxl());
		Chk(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CxM(), func2(128f, 96f, 100.0, 75.0), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cxm());
		Chk(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CxN(), func2(0f, 0f, 5000.0, 4000.0) && GpuTuneService.CoolingTradeIsWorthIt(null, 100f, 5000.0, 4000.0), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cxn());
		SimPort.Spec s = ScanCard with
		{
			AmdBoostCeilingMhz = 2450,
			StockMv = 940,
			MvQuantum = 1,
			VoltReadable = true
		};
		SimPort simPort = new SimPort(s);
		BenchObserved benchObserved7 = simPort.Bench(20, sampled: true);
		simPort.Write(new LeverSet(0, 0, 0, 0, -90, 0));
		BenchObserved benchObserved8 = simPort.Bench(20, sampled: true);
		simPort.Write(new LeverSet(-500000, 0, 0, 0, -90, 0));
		BenchObserved benchObserved9 = simPort.Bench(20, sampled: true);
		string text7 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CxO();
		int num;
		if (benchObserved8.Mhz > benchObserved7.Mhz)
		{
			float? watt = benchObserved8.Watt;
			if (watt.HasValue)
			{
				float valueOrDefault = watt.GetValueOrDefault();
				watt = benchObserved7.Watt;
				if (watt.HasValue)
				{
					float valueOrDefault2 = watt.GetValueOrDefault();
					if ((double)(Math.Abs(valueOrDefault - valueOrDefault2) / valueOrDefault2) < 0.05)
					{
						num = ((benchObserved8.Mv > benchObserved7.Mv * 0.97f) ? 1 : 0);
						goto IL_0a91;
					}
				}
			}
		}
		num = 0;
		goto IL_0a91;
		IL_0945:
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(55, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cxo());
		BenchObserved benchObserved10;
		defaultInterpolatedStringHandler.AppendFormatted(benchObserved10.Mhz, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BMS());
		BenchObserved benchObserved11;
		defaultInterpolatedStringHandler.AppendFormatted(benchObserved11.Mhz, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cxq());
		string text8;
		int num2;
		Chk(text8, (byte)num2 != 0, defaultInterpolatedStringHandler.ToStringAndClear());
		SimPort simPort2 = new SimPort(ScanCard with
		{
			StockMv = 940,
			MvQuantum = 1,
			VoltReadable = true
		});
		BenchObserved benchObserved12 = simPort2.Bench(20, sampled: true);
		simPort2.Write(new LeverSet(0, 0, 0, 0, -90, 0));
		BenchObserved benchObserved13 = simPort2.Bench(20, sampled: true);
		string text9 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CxR();
		float? mhz = benchObserved13.Mhz;
		int num3;
		if (mhz.HasValue)
		{
			float valueOrDefault3 = mhz.GetValueOrDefault();
			mhz = benchObserved12.Mhz;
			if (mhz.HasValue)
			{
				float valueOrDefault4 = mhz.GetValueOrDefault();
				if (Math.Abs(valueOrDefault3 - valueOrDefault4) < 1f)
				{
					num3 = ((benchObserved13.Watt < benchObserved12.Watt) ? 1 : 0);
					goto IL_0e0f;
				}
			}
		}
		num3 = 0;
		goto IL_0e0f;
		IL_0a91:
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(18, 6);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cxo());
		defaultInterpolatedStringHandler.AppendFormatted(benchObserved7.Mhz, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BMS());
		defaultInterpolatedStringHandler.AppendFormatted(benchObserved8.Mhz, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.asa());
		defaultInterpolatedStringHandler.AppendFormatted(benchObserved7.Watt, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BMS());
		defaultInterpolatedStringHandler.AppendFormatted(benchObserved8.Watt, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CxP());
		defaultInterpolatedStringHandler.AppendFormatted(benchObserved7.Mv, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BMS());
		defaultInterpolatedStringHandler.AppendFormatted(benchObserved8.Mv, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.adz());
		Chk(text7, (byte)num != 0, defaultInterpolatedStringHandler.ToStringAndClear());
		string text10 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cxp();
		int num4;
		if (benchObserved9.Mhz <= benchObserved7.Mhz + 1f && benchObserved9.Mv < benchObserved7.Mv * 0.95f)
		{
			mhz = benchObserved9.Watt;
			if (mhz.HasValue)
			{
				float valueOrDefault5 = mhz.GetValueOrDefault();
				mhz = benchObserved7.Watt;
				if (mhz.HasValue)
				{
					float valueOrDefault6 = mhz.GetValueOrDefault();
					num4 = ((valueOrDefault5 < valueOrDefault6 * 0.9f) ? 1 : 0);
					goto IL_0c8d;
				}
			}
		}
		num4 = 0;
		goto IL_0c8d;
		IL_0c8d:
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(18, 6);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cxo());
		defaultInterpolatedStringHandler.AppendFormatted(benchObserved7.Mhz, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BMS());
		defaultInterpolatedStringHandler.AppendFormatted(benchObserved9.Mhz, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.asa());
		defaultInterpolatedStringHandler.AppendFormatted(benchObserved7.Watt, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BMS());
		defaultInterpolatedStringHandler.AppendFormatted(benchObserved9.Watt, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CxP());
		defaultInterpolatedStringHandler.AppendFormatted(benchObserved7.Mv, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BMS());
		defaultInterpolatedStringHandler.AppendFormatted(benchObserved9.Mv, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.adz());
		Chk(text10, (byte)num4 != 0, defaultInterpolatedStringHandler.ToStringAndClear());
		SimPort simPort3 = new SimPort(s);
		benchObserved10 = simPort3.Bench(20, sampled: true);
		simPort3.Write(new LeverSet(-700000, 0, 0, 0, 0, 0));
		benchObserved11 = simPort3.Bench(20, sampled: true);
		text8 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CxQ();
		mhz = benchObserved11.Mhz;
		if (mhz.HasValue)
		{
			float valueOrDefault7 = mhz.GetValueOrDefault();
			mhz = benchObserved10.Mhz;
			if (mhz.HasValue)
			{
				float valueOrDefault8 = mhz.GetValueOrDefault();
				if (valueOrDefault7 < valueOrDefault8 - 100f)
				{
					num2 = ((Math.Abs(valueOrDefault7 - 1750f) < 5f) ? 1 : 0);
					goto IL_0945;
				}
			}
		}
		num2 = 0;
		goto IL_0945;
		IL_0e0f:
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(12, 4);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cxo());
		defaultInterpolatedStringHandler.AppendFormatted(benchObserved12.Mhz, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BMS());
		defaultInterpolatedStringHandler.AppendFormatted(benchObserved13.Mhz, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.asa());
		defaultInterpolatedStringHandler.AppendFormatted(benchObserved12.Watt, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BMS());
		defaultInterpolatedStringHandler.AppendFormatted(benchObserved13.Watt, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZC());
		Chk(text9, (byte)num3 != 0, defaultInterpolatedStringHandler.ToStringAndClear());
		Func<int, double> func3 = (int p) => GpuTuneService.AmdCoolPerfFloorPct(p);
		EngineTuning.AmdT amd = EngineTuning.Builtin.Amd;
		string text11 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cxr();
		bool item11 = func3(-30) == amd.PowerCoolPerfFloorPct && func3(-30) > func3(0);
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(13, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BLx());
		defaultInterpolatedStringHandler.AppendFormatted(func3(-30));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BLY());
		defaultInterpolatedStringHandler.AppendFormatted(func3(0));
		Chk(text11, item11, defaultInterpolatedStringHandler.ToStringAndClear());
		Chk(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CxS(), func3(0) == amd.ClockCoolPerfFloorPct, $"{func3(0)}");
		EngineTuning value = EngineTuning.Builtin with
		{
			Amd = amd with
			{
				PowerCoolPerfFloorPct = 93.0
			}
		};
		Chk(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cxs(), GpuTuneService.AmdCoolPerfFloorPct(-30, value) == 93.0, $"{GpuTuneService.AmdCoolPerfFloorPct(-30, value)}");
		Chk(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CxT(), 90.4 < func3(-30) && 90.4 >= func3(0), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cxt());
		GpuTuneService.TuneJudgeInput tuneJudgeInput = new GpuTuneService.TuneJudgeInput(IsAmd: true, 0, 0, 0, 0, 0.0, 304f, 213f, 48f, 49f, 2.0, 1.0, MaxCoolSaved: false);
		string item12 = GpuTuneService.JudgeOutcome(tuneJudgeInput).Outcome;
		string item13 = GpuTuneService.JudgeOutcome(tuneJudgeInput with
		{
			AmdCoolPowerPct = -30
		}).Outcome;
		Chk(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CxU(), item12 != item13, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cxu() + item12 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CxV() + item13);
		GpuTuneService.TuneJudgeInput obj = tuneJudgeInput with
		{
			AmdCoolPowerPct = -30,
			PowerEffW = 304f
		};
		string item14 = GpuTuneService.JudgeOutcome(obj).Outcome;
		string item15 = GpuTuneService.JudgeOutcome(obj with
		{
			HotStockC = 84f,
			HotEffC = 74f
		}).Outcome;
		Chk(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cxv(), item14 != item15, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CxW() + item14 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cxw() + item15);
		string item16 = GpuTuneService.JudgeOutcome(obj with
		{
			HotStockC = 84f,
			HotEffC = 84f
		}).Outcome;
		Chk(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CxX(), item16 == item14, item16 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BVB() + item14);
		string text12 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cxx() + Guid.NewGuid().ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Co());
		string key = text12 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CxY();
		Chk(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cxy(), GpuTuneService.SayOnce(text12) && !GpuTuneService.SayOnce(text12) && !GpuTuneService.SayOnce(text12), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CxZ());
		Chk(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cxz(), GpuTuneService.SayOnce(key), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		GpuTuneService.LoadStats loadStats = new GpuTuneService.LoadStats(900f, 0f, 900f, 5f, null, 0f, 0f, null, null, 0f, null, null, 58f, 70f, 8);
		BenchObserved benchObserved14 = GpuTuneService.ToObserved(1000.0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CxC(), loadStats, timedOut: false, sampled: true, () => 2700f, () => 95f);
		string text13 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CYA();
		bool item17 = benchObserved14.Mhz.GetValueOrDefault() == 2700f;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(4, 1);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cxe());
		defaultInterpolatedStringHandler.AppendFormatted(benchObserved14.Mhz);
		Chk(text13, item17, defaultInterpolatedStringHandler.ToStringAndClear());
		string text14 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CYa();
		bool item18 = benchObserved14.PeakHotC.GetValueOrDefault() == 95f;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(8, 1);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CYB());
		defaultInterpolatedStringHandler.AppendFormatted(benchObserved14.PeakHotC);
		Chk(text14, item18, defaultInterpolatedStringHandler.ToStringAndClear());
		string text15 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CYb();
		bool item19 = benchObserved14.MemC.GetValueOrDefault() == 58f;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(5, 1);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CXt());
		defaultInterpolatedStringHandler.AppendFormatted(benchObserved14.MemC);
		Chk(text15, item19, defaultInterpolatedStringHandler.ToStringAndClear());
		string text16 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CYC();
		bool item20 = !benchObserved14.EdgeC.HasValue && !benchObserved14.Watt.HasValue;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(8, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CYc());
		defaultInterpolatedStringHandler.AppendFormatted(benchObserved14.EdgeC);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CYD());
		defaultInterpolatedStringHandler.AppendFormatted(benchObserved14.Watt);
		Chk(text16, item20, defaultInterpolatedStringHandler.ToStringAndClear());
		BenchObserved benchObserved15 = GpuTuneService.ToObserved(1000.0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CxC(), loadStats, timedOut: false, sampled: false, () => 2700f, () => 95f);
		string text17 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CYd();
		bool item21 = !benchObserved15.Mhz.HasValue && !benchObserved15.HotC.HasValue && benchObserved15.Hz == 0;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(13, 3);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cxe());
		defaultInterpolatedStringHandler.AppendFormatted(benchObserved15.Mhz);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aKq());
		defaultInterpolatedStringHandler.AppendFormatted(benchObserved15.HotC);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CYE());
		defaultInterpolatedStringHandler.AppendFormatted(benchObserved15.Hz);
		Chk(text17, item21, defaultInterpolatedStringHandler.ToStringAndClear());
		BenchObserved benchObserved16 = GpuTuneService.ToObserved(1000.0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CxC(), loadStats with
		{
			Mhz = 2500f,
			MaxHotC = 70f
		}, timedOut: false, sampled: true, () => 2700f, () => 95f);
		string text18 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CYe();
		bool item22 = benchObserved16.Mhz.GetValueOrDefault() == 2500f && benchObserved16.PeakHotC.GetValueOrDefault() == 70f;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(9, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cxe());
		defaultInterpolatedStringHandler.AppendFormatted(benchObserved16.Mhz);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aKq());
		defaultInterpolatedStringHandler.AppendFormatted(benchObserved16.PeakHotC);
		Chk(text18, item22, defaultInterpolatedStringHandler.ToStringAndClear());
		return r;
		void Chk(string text2, bool item6, string d)
		{
			r.Add((_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CYw() + text2, item6, d));
		}
	}

	internal static (int Pass, int Fail) Run(bool mutants)
	{
		Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CYF());
		int num = 0;
		int num2 = 0;
		foreach (var (text, flag, text2) in Assert(TuneEngine.Mutation.None).Concat(AssertScan(TuneEngine.Mutation.None)).Concat(AssertPerf(TuneEngine.Mutation.None)).Concat(AssertUv(TuneEngine.Mutation.None))
			.Concat(AssertRun(TuneEngine.Mutation.None))
			.Concat(AssertEffects(TuneEngine.Mutation.None))
			.Concat(AssertResult(TuneEngine.Mutation.None))
			.Concat(AssertAmdComb(TuneEngine.Mutation.None))
			.Concat(AssertAmdMaxCool(TuneEngine.Mutation.None))
			.Concat(AssertAmdClockCool(TuneEngine.Mutation.None))
			.Concat(AssertAmdPowerCool(TuneEngine.Mutation.None))
			.Concat(AssertAmdPaired(TuneEngine.Mutation.None))
			.Concat(AssertAmdPairedInRun(TuneEngine.Mutation.None))
			.Concat(AssertAmdRun(TuneEngine.Mutation.None))
			.Concat(AssertAmdResult(TuneEngine.Mutation.None))
			.Concat(AssertVram(TuneEngine.Mutation.None))
			.Concat(AssertTuning())
			.Concat(AssertPlan())
			.Concat(AssertAmdPort())
			.Concat(AssertAmdBaselineSeat())
			.Concat(AssertJournalRow())
			.Concat(AssertObserveBridge()))
		{
			if (flag)
			{
				num++;
				continue;
			}
			num2++;
			Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BtF() + text + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cz() + text2);
		}
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(271, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qk());
		defaultInterpolatedStringHandler.AppendFormatted(num);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bfx());
		defaultInterpolatedStringHandler.AppendFormatted(num2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CYf());
		Console.WriteLine(defaultInterpolatedStringHandler.ToStringAndClear());
		if (mutants)
		{
			int num3 = 0;
			TuneEngine.Mutation[] mutants2 = Mutants;
			foreach (TuneEngine.Mutation mutation in mutants2)
			{
				List<string> list = (from x in Assert(mutation).Concat(AssertScan(mutation)).Concat(AssertPerf(mutation)).Concat(AssertUv(mutation))
						.Concat(AssertRun(mutation))
						.Concat(AssertEffects(mutation))
						.Concat(AssertResult(mutation))
						.Concat(AssertAmdComb(mutation))
						.Concat(AssertAmdMaxCool(mutation))
						.Concat(AssertAmdClockCool(mutation))
						.Concat(AssertAmdPowerCool(mutation))
						.Concat(AssertAmdPaired(mutation))
						.Concat(AssertAmdPairedInRun(mutation))
						.Concat(AssertAmdRun(mutation))
						.Concat(AssertAmdResult(mutation))
						.Concat(AssertVram(mutation))
					where !x.Ok
					select x.Check).ToList();
				if (list.Count == 0)
				{
					num3++;
					num2++;
					defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(64, 1);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bGD());
					defaultInterpolatedStringHandler.AppendFormatted(mutation);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CYG());
					Console.WriteLine(defaultInterpolatedStringHandler.ToStringAndClear());
				}
				else
				{
					num++;
					defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(30, 3);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bGE());
					defaultInterpolatedStringHandler.AppendFormatted(mutation);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vx());
					defaultInterpolatedStringHandler.AppendFormatted(list.Count);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bGe());
					defaultInterpolatedStringHandler.AppendFormatted(list[0]);
					Console.WriteLine(defaultInterpolatedStringHandler.ToStringAndClear());
				}
			}
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(24, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qk());
			defaultInterpolatedStringHandler.AppendFormatted(Mutants.Length - num3);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
			defaultInterpolatedStringHandler.AppendFormatted(Mutants.Length);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CYg());
			Console.WriteLine(defaultInterpolatedStringHandler.ToStringAndClear());
		}
		return (Pass: num, Fail: num2);
	}
}
