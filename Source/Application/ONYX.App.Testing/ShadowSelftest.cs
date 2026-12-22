using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using ONYX.App.Engine;
using ONYX.App.Services;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Testing;

internal static class ShadowSelftest
{
	private sealed record Case(string Name, SimPort.Spec Spec, TuneEngine.Setup Setup)
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fPV());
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
			RuntimeHelpers.EnsureSufficientExecutionStack();
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eBa());
			builder.Append((object?)Name);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fAv());
			builder.Append(Spec);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fAW());
			builder.Append(Setup.ToString());
			return true;
		}
	}

	private sealed class CapCardPort : IGpuPort
	{
		private readonly int _kneePcm;

		private readonly int _refuseAt;

		private readonly double _stock;

		private readonly double _belowKnee;

		private int _cap;

		private readonly double _confirmFactor;

		internal int Benches { get; private set; }

		internal List<int> CapsWritten { get; } = new List<int>();


		internal int Recoveries { get; private set; }

		internal List<(int Seconds, bool Sampled)> BenchCalls { get; } = new List<(int, bool)>();


		internal int DieAtBench { get; set; } = -1;


		internal CapCardPort(int kneePcm, double stock = 1000.0, double belowKnee = 0.8, int refuseCapAt = 0, double confirmFactor = 1.0)
		{
			_kneePcm = kneePcm;
			_stock = stock;
			_belowKnee = belowKnee;
			_refuseAt = refuseCapAt;
			_confirmFactor = confirmFactor;
		}

		public LeverWrite Write(LeverSet want)
		{
			if (want.PowerCapPcm != 0)
			{
				CapsWritten.Add(want.PowerCapPcm);
				if (_refuseAt != 0 && want.PowerCapPcm <= _refuseAt)
				{
					return LeverWrite.Refused(new LeverSet(want.CoreOffsetKhz, 0, 0, _cap, 0, 0), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fPv());
				}
				_cap = want.PowerCapPcm;
			}
			return new LeverWrite(LeverSeat.Seated, want, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		}

		public BenchObserved Bench(int seconds, bool sampled)
		{
			Benches++;
			BenchCalls.Add((seconds, sampled));
			if (Benches == DieAtBench)
			{
				return new BenchObserved(0.0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), null, null, null, null, null, null, null, 0, TimedOut: false, sampled);
			}
			double num = ((_cap != 0 && _cap < _kneePcm) ? (_stock * _belowKnee) : _stock);
			if (seconds >= EngineTuning.Builtin.Cap.ProbeBenchSeconds * 2)
			{
				num *= _confirmFactor;
			}
			return new BenchObserved(num, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cVL(), 60f, 80f, 200f, 1900f, 900f, 910f, 50f, 20, TimedOut: false, sampled);
		}

		public BenchObserved Burst(int seconds)
		{
			return Bench(seconds, sampled: false);
		}

		public BenchObserved Light(int seconds)
		{
			return Bench(seconds, sampled: true);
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
		}

		public void RecoverDriver()
		{
			Recoveries++;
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

	private sealed class TimingOutPort : IGpuPort
	{
		internal int Benches { get; private set; }

		public int Recoveries { get; private set; }

		public int PreCools { get; private set; }

		public LeverWrite Write(LeverSet want)
		{
			return new LeverWrite(LeverSeat.Seated, want, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		}

		public BenchObserved Bench(int seconds, bool sampled)
		{
			Benches++;
			return new BenchObserved(0.0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), null, null, null, null, null, null, null, 0, TimedOut: true, sampled);
		}

		public BenchObserved Burst(int seconds)
		{
			return Bench(seconds, sampled: false);
		}

		public BenchObserved Light(int seconds)
		{
			return Bench(seconds, sampled: true);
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
		}

		public void RecoverDriver()
		{
			Recoveries++;
		}

		public void PreCool()
		{
			PreCools++;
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

	private static string? FindUp(string folder)
	{
		string text = AppContext.BaseDirectory;
		for (int i = 0; i < 8; i++)
		{
			if (text == null)
			{
				break;
			}
			if (text.Length <= 0)
			{
				break;
			}
			string text2 = Path.Combine(text, folder);
			if (Directory.Exists(text2))
			{
				return text2;
			}
			text = Path.GetDirectoryName(text);
		}
		return null;
	}

	internal static int Run()
	{
		int pass = 0;
		int fail = 0;
		SimPort simPort = new SimPort(SimPort.Spec.Rtx3070Ti);
		LiveCardSink liveCardSink = new LiveCardSink(simPort);
		int restoreCalls = simPort.RestoreCalls;
		simPort.ArmAbort(AbortReason.Cancelled);
		TuneObs.Gate gate = liveCardSink.Execute(new TuneIntent.HardGate(new LeverSet(30000, 0, 0, 0, 0, 0), 1.0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cuy())) as TuneObs.Gate;
		string text20 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cuZ();
		bool ok2 = (object)gate != null && !gate.Ok && (gate.Why ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()).Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cuz(), StringComparison.Ordinal);
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(8, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Wu());
		defaultInterpolatedStringHandler.AppendFormatted(gate?.Ok);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BJp());
		defaultInterpolatedStringHandler.AppendFormatted(gate?.Why);
		Chk(text20, ok2, defaultInterpolatedStringHandler.ToStringAndClear());
		string text21 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cVA();
		bool ok3 = simPort.RestoreCalls > restoreCalls;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(16, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cVa());
		defaultInterpolatedStringHandler.AppendFormatted(restoreCalls);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vx());
		defaultInterpolatedStringHandler.AppendFormatted(simPort.RestoreCalls);
		Chk(text21, ok3, defaultInterpolatedStringHandler.ToStringAndClear());
		Chk(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cVB(), (object)gate != null && !gate.LeverNotSeated, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cVb());
		SimPort simPort2 = new SimPort(SimPort.Spec.ThermalBrakeCard);
		TuneCtx ctx = new TuneCtx();
		TuneOutcome tuneOutcome = TunePump.Drive(ctx, TuneEngine.UvPhase(ctx, new TuneEngine.Setup(210000, 300000, 1950, 12, 1604.0, 0.97, 0, 0, 0, null, 3, 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()), TuneEngine.Mutation.None), new LiveCardSink(simPort2));
		string text22 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cVC();
		bool ok4 = tuneOutcome.Reason == AbortReason.ThermalBrake;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(13, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BmM());
		defaultInterpolatedStringHandler.AppendFormatted(tuneOutcome.Reason);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bff());
		defaultInterpolatedStringHandler.AppendFormatted(tuneOutcome.Note);
		Chk(text22, ok4, defaultInterpolatedStringHandler.ToStringAndClear());
		Chk(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cVc(), tuneOutcome.Note.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kt(), StringComparison.Ordinal), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.COM() + tuneOutcome.Note);
		string text23 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cVD();
		bool ok5 = simPort2.RestoreCalls > 0 && simPort2.Final.CoreOffsetKhz == 0;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(17, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cVd());
		defaultInterpolatedStringHandler.AppendFormatted(simPort2.RestoreCalls);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ctI());
		defaultInterpolatedStringHandler.AppendFormatted(simPort2.Final.CoreOffsetKhz);
		Chk(text23, ok5, defaultInterpolatedStringHandler.ToStringAndClear());
		string text24 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cVE();
		bool ok6 = simPort2.CoolDowns == 1;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(39, 1);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cVe());
		defaultInterpolatedStringHandler.AppendFormatted(simPort2.CoolDowns);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cVF());
		Chk(text24, ok6, defaultInterpolatedStringHandler.ToStringAndClear());
		int num = tuneOutcome.Trace.ToList().IndexOf(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CvM());
		int num2 = tuneOutcome.Trace.Skip(Math.Max(0, num + 1)).Count((string t) => t.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eSS(), StringComparison.Ordinal) || t.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CYn(), StringComparison.Ordinal));
		string text25 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cVf();
		bool ok7 = num >= 0 && num2 >= 1;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(36, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cVG());
		defaultInterpolatedStringHandler.AppendFormatted(num);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cVg());
		defaultInterpolatedStringHandler.AppendFormatted(num2);
		Chk(text25, ok7, defaultInterpolatedStringHandler.ToStringAndClear());
		string text26 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cVH();
		bool ok8 = num >= 0 && num < tuneOutcome.Observations.Count && tuneOutcome.Observations[num].StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cVh(), StringComparison.Ordinal);
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(6, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cVI());
		defaultInterpolatedStringHandler.AppendFormatted(num);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cVi());
		defaultInterpolatedStringHandler.AppendFormatted((num >= 0 && num < tuneOutcome.Observations.Count) ? tuneOutcome.Observations[num] : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.zP());
		Chk(text26, ok8, defaultInterpolatedStringHandler.ToStringAndClear());
		SimPort simPort3 = new SimPort(SimPort.Spec.ThermalBrakeStuck);
		TuneCtx ctx2 = new TuneCtx();
		TuneOutcome tuneOutcome2 = TunePump.Drive(ctx2, TuneEngine.UvPhase(ctx2, new TuneEngine.Setup(210000, 300000, 1950, 12, 1604.0, 0.97, 0, 0, 0, null, 3, 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()), TuneEngine.Mutation.None), new LiveCardSink(simPort3));
		int num3 = tuneOutcome2.Trace.ToList().IndexOf(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CvM());
		int num4 = tuneOutcome2.Trace.Skip(Math.Max(0, num3 + 1)).Count((string t) => t.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eSS(), StringComparison.Ordinal) || t.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CYn(), StringComparison.Ordinal));
		string text27 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cVJ();
		bool ok9 = tuneOutcome2.Reason == AbortReason.ThermalBrake && simPort3.CoolDowns == 1 && num4 == 1 && tuneOutcome2.Trace.Count((string t) => t.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eSQ(), StringComparison.Ordinal)) == 1;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(48, 4);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BmM());
		defaultInterpolatedStringHandler.AppendFormatted(tuneOutcome2.Reason);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cVj());
		defaultInterpolatedStringHandler.AppendFormatted(simPort3.CoolDowns);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cVK());
		defaultInterpolatedStringHandler.AppendFormatted(num4);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cVk());
		defaultInterpolatedStringHandler.AppendFormatted(tuneOutcome2.Trace.Count((string t) => t.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eSQ(), StringComparison.Ordinal)));
		Chk(text27, ok9, defaultInterpolatedStringHandler.ToStringAndClear());
		TuneObs.Bench obs = new TuneObs.Bench(new BenchObserved(1600.0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cVL(), 88.8f, null, null, null, null, null, null, 9, TimedOut: false, Sampled: true, 90.06f));
		Chk(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cVl(), TunePump.BrakeOf(obs) != null, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cVM());
		TuneObs.Bench obs2 = new TuneObs.Bench(new BenchObserved(1600.0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cVL(), 70f, null, null, null, null, null, null, 9, TimedOut: false, Sampled: true, 71.3f));
		Chk(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cVm(), TunePump.BrakeOf(obs2) == null, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cVN());
		TuneObs.Gate obs3 = new TuneObs.Gate(Ok: true, Died: false, LeverNotSeated: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cVn(), new BenchObserved(1600.0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cVL(), 88.8f, null, null, null, null, null, null, 35, TimedOut: false, Sampled: true, 91.2f));
		Chk(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cVO(), TunePump.BrakeOf(obs3) != null, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cVo());
		SimPort port = new SimPort(SimPort.Spec.Rtx3070Ti);
		TuneCtx ctx3 = new TuneCtx();
		TuneOutcome tuneOutcome3 = TunePump.Drive(ctx3, TuneEngine.UvPhase(ctx3, new TuneEngine.Setup(210000, 300000, 1950, 12, 1604.0, 0.97, 0, 0, 0, null, 3, 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()), TuneEngine.Mutation.None), new LiveCardSink(port));
		string text28 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cVP();
		bool ok10 = tuneOutcome3.Reason != AbortReason.ThermalBrake;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(13, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BmM());
		defaultInterpolatedStringHandler.AppendFormatted(tuneOutcome3.Reason);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bff());
		defaultInterpolatedStringHandler.AppendFormatted(tuneOutcome3.Note);
		Chk(text28, ok10, defaultInterpolatedStringHandler.ToStringAndClear());
		EngineTuning.ThermT therm = EngineTuning.Builtin.Therm;
		ThermalRules.StockPeak value = new ThermalRules.StockPeak(84f, 112f);
		Chk(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cVp(), ThermalRules.BrakeReason(83f, 112f, therm, value) == null, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cVQ());
		string text29 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cVq();
		string text30 = ThermalRules.BrakeReason(83f, 115f, therm, value);
		Chk(text29, text30 != null && text30.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cVR(), StringComparison.Ordinal) && text30.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cVr(), StringComparison.Ordinal), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cVS());
		Chk(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cVs(), ThermalRules.BrakeReason(83f, 115f, therm, new ThermalRules.StockPeak(84f, 116f)) != null && ThermalRules.BrakeReason(83f, 114f, therm, new ThermalRules.StockPeak(84f, 116f)) == null, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		Chk(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cVT(), ThermalRules.BrakeReason(93f, null, therm, new ThermalRules.StockPeak(91f, null)) == null && ThermalRules.BrakeReason(94f, null, therm, new ThermalRules.StockPeak(91f, null)) != null, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		Chk(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cVt(), ThermalRules.BrakeReason(83f, 109f, therm, new ThermalRules.StockPeak(84f, 100f)) == null && ThermalRules.BrakeReason(83f, 110f, therm, new ThermalRules.StockPeak(84f, 100f)) != null, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		Chk(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cVU(), ThermalRules.BrakeReason(83f, 110f, therm, null) != null && ThermalRules.BrakeReason(83f, 109f, therm, null) == null, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		Chk(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cVu(), ThermalRules.BrakeReason(null, null, therm, value) == null, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cVV());
		TuneCtx ctx4 = new TuneCtx();
		IReadOnlyList<string> trace = TunePump.Drive(ctx4, TuneEngine.UvPhase(ctx4, Warm(70), TuneEngine.Mutation.None), new LiveCardSink(new SimPort(SimPort.Spec.Rtx3070Ti))).Trace;
		int num5 = IndexOfFirst(trace, (string x) => x.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fPW(), StringComparison.Ordinal));
		int num6 = IndexOfFirst(trace, (string x) => x.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fPw(), StringComparison.Ordinal));
		Chk(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cVv(), num5 >= 0, string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.asa(), trace.Take(4)));
		string text31 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cVW();
		bool ok11 = num5 >= 0 && num6 > num5;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(14, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cVw());
		defaultInterpolatedStringHandler.AppendFormatted(num5);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cVX());
		defaultInterpolatedStringHandler.AppendFormatted(num6);
		Chk(text31, ok11, defaultInterpolatedStringHandler.ToStringAndClear());
		Chk(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cVx(), trace.Count((string x) => x.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CpF(), StringComparison.Ordinal)) >= 2, string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.asa(), trace.Where((string x) => x.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fCE(), StringComparison.Ordinal))));
		TuneCtx ctx5 = new TuneCtx();
		TuneOutcome tuneOutcome4 = TunePump.Drive(ctx5, TuneEngine.UvPhase(ctx5, Warm(0), TuneEngine.Mutation.None), new LiveCardSink(new SimPort(SimPort.Spec.Rtx3070Ti)));
		Chk(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cVY(), !tuneOutcome4.Trace.Any((string x) => x.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fPX(), StringComparison.Ordinal)), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cVy());
		TuneCtx ctx6 = new TuneCtx();
		TuneOutcome tuneOutcome5 = TunePump.Drive(ctx6, TuneEngine.UvPhase(ctx6, Warm(70), TuneEngine.Mutation.None), new LiveCardSink(new SimPort(SimPort.Spec.ThermalBrakeCard)));
		Chk(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cVZ(), tuneOutcome5.Trace.Any((string x) => x.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fPx(), StringComparison.Ordinal)), string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.asa(), tuneOutcome5.Trace.Take(6)));
		string text32 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cVz();
		bool ok12 = !ThermalRules.Recovered(null, null);
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(12, 1);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cvA());
		defaultInterpolatedStringHandler.AppendFormatted(ThermalRules.Recovered(null, null));
		Chk(text32, ok12, defaultInterpolatedStringHandler.ToStringAndClear());
		Chk(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cva(), ThermalRules.Recovered(80f, null) && ThermalRules.Recovered(null, 100f), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cvB());
		Chk(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cvb(), !ThermalRules.Recovered(88f, null) && !ThermalRules.Recovered(80f, 108f), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cvC());
		string text33 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cvc();
		bool ok13 = TimeoutStrikes.EffectiveLimit(0) == 2 && TimeoutStrikes.EffectiveLimit(9) == 2;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(5, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cvD());
		defaultInterpolatedStringHandler.AppendFormatted(TimeoutStrikes.EffectiveLimit(0));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cvd());
		defaultInterpolatedStringHandler.AppendFormatted(TimeoutStrikes.EffectiveLimit(9));
		Chk(text33, ok13, defaultInterpolatedStringHandler.ToStringAndClear());
		Chk(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cvE(), TimeoutStrikes.EffectiveLimit(1) == 1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cve());
		Chk(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cvF(), !TunePump.TimedOutIn(new TuneObs.Bench(B(timedOut: false, 0.0))) && B(timedOut: false, 0.0).Died, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cvf());
		Chk(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cvG(), TunePump.TimedOutIn(new TuneObs.Bench(B(timedOut: true, 0.0))), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cvg());
		Chk(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cvH(), TunePump.TimedOutIn(new TuneObs.Gate(Ok: false, Died: true, LeverNotSeated: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cvh(), B(timedOut: true, 0.0))), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cvI());
		TimingOutPort timingOutPort = new TimingOutPort();
		TuneCtx tuneCtx = new TuneCtx();
		TuneOutcome tuneOutcome6 = TunePump.Drive(tuneCtx, ThreeBenches(), new LiveCardSink(timingOutPort));
		string text34 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cvi();
		bool ok14 = tuneOutcome6.Reason == AbortReason.BenchTimedOut && tuneCtx.BenchTimeouts == 2;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(22, 3);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BmM());
		defaultInterpolatedStringHandler.AppendFormatted(tuneOutcome6.Reason);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bwl());
		defaultInterpolatedStringHandler.AppendFormatted(tuneCtx.BenchTimeouts);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bff());
		defaultInterpolatedStringHandler.AppendFormatted(tuneOutcome6.Note);
		Chk(text34, ok14, defaultInterpolatedStringHandler.ToStringAndClear());
		string text35 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cvJ();
		bool ok15 = timingOutPort.Benches >= 2;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(42, 1);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cvj());
		defaultInterpolatedStringHandler.AppendFormatted(timingOutPort.Benches);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cvK());
		Chk(text35, ok15, defaultInterpolatedStringHandler.ToStringAndClear());
		string text36 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cvk();
		bool ok16 = timingOutPort.Recoveries == 1;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(56, 1);
		defaultInterpolatedStringHandler.AppendFormatted(timingOutPort.Recoveries);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cvL());
		Chk(text36, ok16, defaultInterpolatedStringHandler.ToStringAndClear() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cvl());
		string text37 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cvM();
		bool ok17 = timingOutPort.PreCools == 1;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(21, 1);
		defaultInterpolatedStringHandler.AppendFormatted(timingOutPort.PreCools);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cvm());
		Chk(text37, ok17, defaultInterpolatedStringHandler.ToStringAndClear());
		Chk(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cvN(), tuneOutcome6.Trace.Count((string t) => t == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cvR()) == 1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CSN() + string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.asa(), tuneOutcome6.Trace));
		int num7;
		if (tuneOutcome6.Trace.Count > 0)
		{
			IReadOnlyList<string> trace2 = tuneOutcome6.Trace;
			if (trace2[trace2.Count - 1].StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cvn(), StringComparison.Ordinal))
			{
				num7 = 1;
				goto IL_20d3;
			}
		}
		num7 = 0;
		goto IL_20d3;
		IL_4e8e:
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(13, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CPE());
		TuneCtx tuneCtx2;
		defaultInterpolatedStringHandler.AppendFormatted(tuneCtx2.Vram?.StopReason);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.COm());
		SimPort simPort4;
		defaultInterpolatedStringHandler.AppendFormatted(simPort4.MemBenches);
		string text38;
		int num8;
		Chk(text38, (byte)num8 != 0, defaultInterpolatedStringHandler.ToStringAndClear());
		(TuneCtx Ctx, CapCardPort Port) tuple7 = DriveCap(new CapCardPort(250000), Su());
		TuneCtx item = tuple7.Ctx;
		CapCardPort item2 = tuple7.Port;
		string text39 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cwe();
		PowerCapPhase.Outcome? powerCap = item.PowerCap;
		int num9;
		if (powerCap.HasValue)
		{
			PowerCapPhase.Outcome valueOrDefault = powerCap.GetValueOrDefault();
			if (valueOrDefault.Accepted && valueOrDefault.CapPcm == 255000 && valueOrDefault.Why == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BkV())
			{
				num9 = ((valueOrDefault.StopReason == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cwF()) ? 1 : 0);
				goto IL_4fbe;
			}
		}
		num9 = 0;
		goto IL_4fbe;
		IL_54d1:
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(9, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CQI());
		TuneCtx item3;
		defaultInterpolatedStringHandler.AppendFormatted(item3.PowerCap?.CapPcm);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BJp());
		defaultInterpolatedStringHandler.AppendFormatted(item3.PowerCap?.Why);
		string text40;
		int num10;
		Chk(text40, (byte)num10 != 0, defaultInterpolatedStringHandler.ToStringAndClear());
		CapCardPort capCardPort4 = new CapCardPort(0);
		TuneCtx tuneCtx3 = new TuneCtx();
		TunePump.Drive(tuneCtx3, PowerCapPhase.Run(tuneCtx3, Su(0, 300000)), new LiveCardSink(capCardPort4));
		string text41 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cwH();
		powerCap = tuneCtx3.PowerCap;
		int num11;
		if (powerCap.HasValue)
		{
			PowerCapPhase.Outcome valueOrDefault2 = powerCap.GetValueOrDefault();
			if (!valueOrDefault2.Accepted && valueOrDefault2.Why == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cwh())
			{
				num11 = ((capCardPort4.Benches == 0) ? 1 : 0);
				goto IL_1479;
			}
		}
		num11 = 0;
		goto IL_1479;
		IL_1c99:
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(10, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cWW());
		TuneCtx item4;
		defaultInterpolatedStringHandler.AppendFormatted(item4.Vram?.LastCleanKhz);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BJp());
		defaultInterpolatedStringHandler.AppendFormatted(item4.Vram?.StopReason);
		string text42;
		int num12;
		Chk(text42, (byte)num12 != 0, defaultInterpolatedStringHandler.ToStringAndClear());
		SimPort.Spec spec;
		TuneCtx item5 = DriveMem(spec with
		{
			MemCrashAtKhz = 300000
		}).Ctx;
		string text43 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cWX();
		VramPhase.Outcome? vram = item5.Vram;
		int num13;
		if (vram.HasValue)
		{
			VramPhase.Outcome valueOrDefault3 = vram.GetValueOrDefault();
			if (valueOrDefault3.LastCleanKhz == 200000)
			{
				num13 = ((valueOrDefault3.StopReason == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CEz()) ? 1 : 0);
				goto IL_53b6;
			}
		}
		num13 = 0;
		goto IL_53b6;
		IL_1da8:
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(10, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cWW());
		TuneCtx item6;
		defaultInterpolatedStringHandler.AppendFormatted(item6.Vram?.LastCleanKhz);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BJp());
		defaultInterpolatedStringHandler.AppendFormatted(item6.Vram?.StopReason);
		string text44;
		int num14;
		Chk(text44, (byte)num14 != 0, defaultInterpolatedStringHandler.ToStringAndClear());
		(TuneCtx Ctx, TuneOutcome Out, SimPort Port) tuple8 = DriveMem(spec);
		TuneCtx item7 = tuple8.Ctx;
		SimPort item8 = tuple8.Port;
		string text45 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cWY();
		int num15;
		if (item8.MemBenches == 6)
		{
			vram = item7.Vram;
			num15 = ((vram.HasValue && vram.GetValueOrDefault().StepsTested == 6) ? 1 : 0);
		}
		else
		{
			num15 = 0;
		}
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(28, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cWy());
		defaultInterpolatedStringHandler.AppendFormatted(item8.MemBenches);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cWZ());
		defaultInterpolatedStringHandler.AppendFormatted(item7.Vram?.StepsTested);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cWz());
		Chk(text45, (byte)num15 != 0, defaultInterpolatedStringHandler.ToStringAndClear());
		SimPort.Spec s3 = spec with
		{
			MemErrorsAtKhz = 400000
		};
		string text46 = Path.Combine(Path.GetTempPath(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cwA());
		try
		{
			Directory.Delete(text46, recursive: true);
		}
		catch
		{
		}
		Directory.CreateDirectory(text46);
		string path = Path.Combine(text46, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cwa());
		TuneCtx tuneCtx4 = new TuneCtx();
		using (RunJournal journal = RunJournal.OpenAtPath(path))
		{
			JournallingPort port2 = new JournallingPort(new SimPort(s3), journal);
			TunePump.Drive(tuneCtx4, VramPhase.Run(tuneCtx4, new VramPhase.Setup(100000, 600000, 100000), TuneEngine.Mutation.None), new LiveCardSink(port2));
		}
		JournalPort journalPort = JournalPort.FromLines(File.ReadLines(path));
		TuneCtx tuneCtx5 = new TuneCtx();
		TunePump.Drive(tuneCtx5, VramPhase.Run(tuneCtx5, new VramPhase.Setup(100000, 600000, 100000), TuneEngine.Mutation.None), new LiveCardSink(journalPort));
		string text47 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cwB();
		vram = tuneCtx4.Vram;
		int num16;
		if (vram.HasValue)
		{
			VramPhase.Outcome valueOrDefault4 = vram.GetValueOrDefault();
			vram = tuneCtx5.Vram;
			if (vram.HasValue)
			{
				VramPhase.Outcome valueOrDefault5 = vram.GetValueOrDefault();
				if (valueOrDefault4.LastCleanKhz == valueOrDefault5.LastCleanKhz && valueOrDefault4.StopReason == valueOrDefault5.StopReason)
				{
					num16 = ((valueOrDefault4.StepsTested == valueOrDefault5.StepsTested) ? 1 : 0);
					goto IL_5172;
				}
			}
		}
		num16 = 0;
		goto IL_5172;
		IL_20d3:
		int num17 = num7;
		string text48 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cvO();
		bool ok18 = tuneOutcome6.Trace.Count - num17 == tuneOutcome6.Observations.Count;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(31, 3);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cql());
		defaultInterpolatedStringHandler.AppendFormatted(tuneOutcome6.Trace.Count);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cvo());
		defaultInterpolatedStringHandler.AppendFormatted(num17);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cvP());
		defaultInterpolatedStringHandler.AppendFormatted(tuneOutcome6.Observations.Count);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cvp());
		Chk(text48, ok18, defaultInterpolatedStringHandler.ToStringAndClear() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cvQ());
		Chk(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cvq(), tuneOutcome6.Trace.Count > 0 && tuneOutcome6.Trace[0] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cvR(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cvr() + ((tuneOutcome6.Trace.Count > 0) ? tuneOutcome6.Trace[0] : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BGr()));
		Stopwatch stopwatch = Stopwatch.StartNew();
		MakePort(60f, 70f, AbortReason.None).PreCool();
		string text49 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cvS();
		bool ok19 = stopwatch.ElapsedMilliseconds < 500;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(40, 1);
		defaultInterpolatedStringHandler.AppendFormatted(stopwatch.ElapsedMilliseconds);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cvs());
		Chk(text49, ok19, defaultInterpolatedStringHandler.ToStringAndClear() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cvT());
		Stopwatch stopwatch2 = Stopwatch.StartNew();
		MakePort(95f, null, AbortReason.Cancelled).PreCool();
		string text50 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cvt();
		bool ok20 = stopwatch2.ElapsedMilliseconds < 500;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(39, 1);
		defaultInterpolatedStringHandler.AppendFormatted(stopwatch2.ElapsedMilliseconds);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cvU());
		Chk(text50, ok20, defaultInterpolatedStringHandler.ToStringAndClear() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cvu());
		Chk(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cvV(), tuneOutcome6.Trace.Count((string t) => t == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.COK()) == 1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CSN() + string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.asa(), tuneOutcome6.Trace));
		Chk(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cvv(), !TunePump.DiedIn(G(died: false, leverNotSeated: true)), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cvW());
		string text51 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cvw();
		bool ok21 = !TunePump.DiedIn(G(died: false, leverNotSeated: false));
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(46, 1);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cvX());
		defaultInterpolatedStringHandler.AppendFormatted(10);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cvx());
		Chk(text51, ok21, defaultInterpolatedStringHandler.ToStringAndClear() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cvY());
		Chk(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cvy(), TunePump.DiedIn(G(died: true, leverNotSeated: false)), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cvZ());
		Chk(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cvz(), !TunePump.TimedOutIn(G(died: true, leverNotSeated: false)), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cWA());
		SimPort.Spec spec2 = SimPort.Spec.Rtx3070Ti with
		{
			RefuseLock = true
		};
		TuneEngine.Setup setup = new TuneEngine.Setup(210000, 300000, 1950, 12, 1604.0, 0.97, 0, 0, 0, null, 3, 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		TuneOutcome item9 = DriveUv(spec2, setup).Out;
		string text52 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cWa();
		bool ok22 = item9.Note != _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cWB();
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(15, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.COM());
		defaultInterpolatedStringHandler.AppendFormatted(item9.Note);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CPj());
		defaultInterpolatedStringHandler.AppendFormatted(item9.Finished);
		Chk(text52, ok22, defaultInterpolatedStringHandler.ToStringAndClear());
		string text53 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cWb();
		bool finished = item9.Finished;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(23, 3);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bfe());
		defaultInterpolatedStringHandler.AppendFormatted(item9.Finished);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bff());
		defaultInterpolatedStringHandler.AppendFormatted(item9.Note);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.em());
		defaultInterpolatedStringHandler.AppendFormatted(item9.Reason);
		Chk(text53, finished, defaultInterpolatedStringHandler.ToStringAndClear());
		int num18 = item9.Trace.ToList().FindIndex((string t) => t.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fPY(), StringComparison.Ordinal));
		string text54 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cWC();
		bool ok23 = num18 >= 0 && !item9.Trace.Skip(num18).Any((string t) => t.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fPy(), StringComparison.Ordinal));
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(21, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cWc());
		defaultInterpolatedStringHandler.AppendFormatted(num18);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cWD());
		defaultInterpolatedStringHandler.AppendFormatted(string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.asa(), item9.Trace.Take(8)));
		Chk(text54, ok23, defaultInterpolatedStringHandler.ToStringAndClear());
		TuneOutcome item10 = DriveUv(spec2, setup with
		{
			WarmUpFanPct = 60
		}).Out;
		int value2 = item10.Trace.Count((string t) => t.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fCE(), StringComparison.Ordinal));
		int num19 = item10.Trace.Count((string t) => t.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fPZ(), StringComparison.Ordinal));
		string text55 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cWd();
		bool ok24 = num19 == 1;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(55, 2);
		defaultInterpolatedStringHandler.AppendFormatted(num19);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cWE());
		defaultInterpolatedStringHandler.AppendFormatted(value2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cWe());
		Chk(text55, ok24, defaultInterpolatedStringHandler.ToStringAndClear());
		TuneOutcome item11 = DriveUv(SimPort.Spec.Rtx3070Ti, setup).Out;
		string text56 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cWF();
		bool ok25 = item11.Finished && item11.Trace.Any((string t) => t.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fPy(), StringComparison.Ordinal));
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(9, 1);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bfe());
		defaultInterpolatedStringHandler.AppendFormatted(item11.Finished);
		Chk(text56, ok25, defaultInterpolatedStringHandler.ToStringAndClear());
		PowerCapPhase.Setup value3 = new PowerCapPhase.Setup(0, 300000, 200000, 1604.0, 1.005, 1400.0, 0, 300000, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		TuneCtx tuneCtx6 = new TuneCtx();
		TuneOutcome tuneOutcome7 = TunePump.Drive(tuneCtx6, TuneEngine.UvPhase(tuneCtx6, setup with
		{
			CapSetup = value3
		}, TuneEngine.Mutation.None), new LiveCardSink(new SimPort(spec2)));
		string text57 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cWf();
		powerCap = tuneCtx6.PowerCap;
		bool ok26 = powerCap.HasValue && powerCap.GetValueOrDefault().RungsProbed > 0;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(20, 3);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cWG());
		defaultInterpolatedStringHandler.AppendFormatted(tuneCtx6.PowerCap?.Why);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
		defaultInterpolatedStringHandler.AppendFormatted(tuneCtx6.PowerCap?.RungsProbed);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CPj());
		defaultInterpolatedStringHandler.AppendFormatted(tuneOutcome7.Finished);
		Chk(text57, ok26, defaultInterpolatedStringHandler.ToStringAndClear());
		List<string> list = tuneOutcome7.Trace.ToList();
		int num20 = list.FindIndex((string t) => t.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fPz(), StringComparison.Ordinal));
		int num21 = list.FindIndex((string t) => t.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.esa(), StringComparison.Ordinal));
		string text58 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cWg();
		bool ok27 = num20 >= 0 && num21 >= 0 && num20 < num21;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(13, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cWH());
		defaultInterpolatedStringHandler.AppendFormatted(num20);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cWh());
		defaultInterpolatedStringHandler.AppendFormatted(num21);
		Chk(text58, ok27, defaultInterpolatedStringHandler.ToStringAndClear());
		string text59 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cWI();
		powerCap = tuneCtx6.PowerCap;
		bool ok28 = powerCap.HasValue && powerCap.GetValueOrDefault().OffsetKhz > 0;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(7, 1);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Coq());
		defaultInterpolatedStringHandler.AppendFormatted(tuneCtx6.PowerCap?.OffsetKhz);
		Chk(text59, ok28, defaultInterpolatedStringHandler.ToStringAndClear());
		TuneCtx tuneCtx7 = new TuneCtx();
		TunePump.Drive(tuneCtx7, TuneEngine.UvPhase(tuneCtx7, setup with
		{
			CapSetup = value3
		}, TuneEngine.Mutation.None), new LiveCardSink(new SimPort(SimPort.Spec.Rtx3070Ti)));
		Chk(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cWi(), !tuneCtx7.PowerCap.HasValue, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cWG() + tuneCtx7.PowerCap?.Why);
		TuneCtx tuneCtx8 = new TuneCtx();
		TunePump.Drive(tuneCtx8, TuneEngine.UvPhase(tuneCtx8, setup, TuneEngine.Mutation.None), new LiveCardSink(new SimPort(spec2)));
		Chk(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cWJ(), !tuneCtx8.PowerCap.HasValue, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cWG() + tuneCtx8.PowerCap?.Why);
		TuneOutcome item12 = DriveUv(SimPort.Spec.Rtx3070Ti with
		{
			RefuseAllWrites = true
		}, setup with
		{
			LockMhz = 0
		}).Out;
		string text60 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cWj();
		bool ok29 = !item12.Finished && item12.Note == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cWB();
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(15, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.COM());
		defaultInterpolatedStringHandler.AppendFormatted(item12.Note);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CPj());
		defaultInterpolatedStringHandler.AppendFormatted(item12.Finished);
		Chk(text60, ok29, defaultInterpolatedStringHandler.ToStringAndClear());
		string[] lines = Sweep(new string[4]
		{
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cWK(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cWk(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cWL(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cWl()
		});
		Chk(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cWM(), EngineShadow.VramVerdict(lines, Quiet) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BLL(), EngineShadow.VramVerdict(lines, Quiet));
		string[] lines2 = Sweep(new string[4]
		{
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cWK(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cWk(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cWm(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cWN()
		});
		Chk(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cWn(), EngineShadow.VramVerdict(lines2, Quiet) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BLL(), EngineShadow.VramVerdict(lines2, Quiet));
		string[] lines3 = Sweep(new string[3]
		{
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cWK(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cWO(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cWN()
		});
		Chk(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cWo(), EngineShadow.VramVerdict(lines3, Quiet) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BLl(), EngineShadow.VramVerdict(lines3, Quiet));
		string[] lines4 = Sweep(new string[3]
		{
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cWK(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cWP(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cWp()
		});
		Chk(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cWQ(), EngineShadow.VramVerdict(lines4, Quiet) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CuC(), EngineShadow.VramVerdict(lines4, Quiet));
		Chk(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cWq(), EngineShadow.VramVerdict(Sweep(new string[1] { _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cWK() }), Quiet) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cWR());
		spec = SimPort.Spec.Rtx3070Ti with
		{
			MemBaseGbps = 400.0,
			MemKneeKhz = 0,
			MemErrorsAtKhz = 0,
			MemCrashAtKhz = 0
		};
		Chk(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cWr(), !VramSweepRules.BandwidthResponded(737.0, 737.0, 8), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cWS());
		Chk(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cWs(), VramSweepRules.BandwidthResponded(632.0, 674.0, 4) && VramSweepRules.BandwidthResponded(268.0, 295.0, 21), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cWT());
		Chk(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cWt(), VramSweepRules.BandwidthResponded(329.0, 337.0, 4), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cWU());
		Chk(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cWu(), !VramSweepRules.BandwidthResponded(737.0, 900.0, 1), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cWV());
		TuneCtx item13 = DriveMem(spec).Ctx;
		string text61 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cWv();
		vram = item13.Vram;
		int num22;
		if (vram.HasValue)
		{
			VramPhase.Outcome valueOrDefault6 = vram.GetValueOrDefault();
			if (valueOrDefault6.LastCleanKhz == 600000 && valueOrDefault6.StepsTested == 6)
			{
				num22 = ((valueOrDefault6.StopReason == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.baY()) ? 1 : 0);
				goto IL_562f;
			}
		}
		num22 = 0;
		goto IL_562f;
		IL_4fbe:
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(16, 4);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CQI());
		defaultInterpolatedStringHandler.AppendFormatted(item.PowerCap?.CapPcm);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BJp());
		defaultInterpolatedStringHandler.AppendFormatted(item.PowerCap?.Why);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
		defaultInterpolatedStringHandler.AppendFormatted(item.PowerCap?.StopReason);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cwf());
		defaultInterpolatedStringHandler.AppendFormatted(string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG(), item2.CapsWritten));
		Chk(text39, (byte)num9 != 0, defaultInterpolatedStringHandler.ToStringAndClear());
		item3 = DriveCap(new CapCardPort(0), Su(0, 285000)).Ctx;
		text40 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cwG();
		powerCap = item3.PowerCap;
		if (powerCap.HasValue)
		{
			PowerCapPhase.Outcome valueOrDefault7 = powerCap.GetValueOrDefault();
			if (valueOrDefault7.Accepted && valueOrDefault7.CapPcm == 285000 && valueOrDefault7.Why == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BkV())
			{
				num10 = ((valueOrDefault7.StopReason == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cwg()) ? 1 : 0);
				goto IL_54d1;
			}
		}
		num10 = 0;
		goto IL_54d1;
		IL_5172:
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(14, 4);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cwb());
		defaultInterpolatedStringHandler.AppendFormatted(tuneCtx4.Vram?.LastCleanKhz);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
		defaultInterpolatedStringHandler.AppendFormatted(tuneCtx4.Vram?.StopReason);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cwC());
		defaultInterpolatedStringHandler.AppendFormatted(tuneCtx5.Vram?.LastCleanKhz);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
		defaultInterpolatedStringHandler.AppendFormatted(tuneCtx5.Vram?.StopReason);
		Chk(text47, (byte)num16 != 0, defaultInterpolatedStringHandler.ToStringAndClear());
		string text62 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cwc();
		bool ok30 = journalPort.MemBenchesExhausted == 0;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(43, 1);
		defaultInterpolatedStringHandler.AppendFormatted(journalPort.MemBenchesExhausted);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cwD());
		Chk(text62, ok30, defaultInterpolatedStringHandler.ToStringAndClear() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cwd());
		simPort4 = new SimPort(spec);
		tuneCtx2 = new TuneCtx();
		TunePump.Drive(tuneCtx2, VramPhase.Run(tuneCtx2, new VramPhase.Setup(100000, 0, 100000), TuneEngine.Mutation.None), new LiveCardSink(simPort4));
		text38 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cwE();
		vram = tuneCtx2.Vram;
		if (vram.HasValue)
		{
			VramPhase.Outcome valueOrDefault8 = vram.GetValueOrDefault();
			if (valueOrDefault8.LastCleanKhz == 0 && valueOrDefault8.StepsTested == 0 && valueOrDefault8.StopReason == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bBB())
			{
				num8 = ((simPort4.MemBenches == 0) ? 1 : 0);
				goto IL_4e8e;
			}
		}
		num8 = 0;
		goto IL_4e8e;
		IL_16ad:
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(13, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CPE());
		TuneCtx item14;
		defaultInterpolatedStringHandler.AppendFormatted(item14.PowerCap?.Why);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.COm());
		CapCardPort item15;
		defaultInterpolatedStringHandler.AppendFormatted(item15.Benches);
		object text63;
		int num23;
		Chk((string)text63, (byte)num23 != 0, defaultInterpolatedStringHandler.ToStringAndClear());
		TuneCtx ctx7 = new TuneCtx();
		TuneOutcome tuneOutcome8 = TunePump.Drive(ctx7, PowerCapPhase.Run(ctx7, Su()), new LiveCardSink(new CapCardPort(250000)));
		List<string> list2 = tuneOutcome8.Trace.ToList();
		int num24 = list2.FindIndex((string t) => t.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fpA(), StringComparison.Ordinal));
		int num25 = list2.FindIndex((string t) => t.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.esg(), StringComparison.Ordinal) && t.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fpa(), StringComparison.Ordinal));
		string text64 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cwk();
		bool ok31 = num24 >= 0 && num25 > num24;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(25, 3);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bkm());
		defaultInterpolatedStringHandler.AppendFormatted(num24);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cwL());
		defaultInterpolatedStringHandler.AppendFormatted(num25);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cWD());
		defaultInterpolatedStringHandler.AppendFormatted(string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.asa(), tuneOutcome8.Trace));
		Chk(text64, ok31, defaultInterpolatedStringHandler.ToStringAndClear());
		Chk(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cwl(), tuneOutcome8.Trace.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cwM()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CSN() + string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.asa(), tuneOutcome8.Trace));
		CapCardPort item16 = DriveCap(new CapCardPort(250000), Su()).Port;
		List<(int, bool)> range = item16.BenchCalls.GetRange(0, item16.BenchCalls.Count - 1);
		Chk(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cwm(), range.Count > 0 && range.TrueForAll(((int Seconds, bool Sampled) tuple6) => tuple6.Seconds == 10 && !tuple6.Sampled), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cwN() + string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.asa(), item16.BenchCalls.ConvertAll(delegate((int Seconds, bool Sampled) tuple6)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler3 = new DefaultInterpolatedStringHandler(2, 2);
			defaultInterpolatedStringHandler3.AppendFormatted(tuple6.Seconds);
			defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bkQ());
			defaultInterpolatedStringHandler3.AppendFormatted(tuple6.Sampled);
			return defaultInterpolatedStringHandler3.ToStringAndClear();
		})));
		string text65 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cwn();
		List<(int Seconds, bool Sampled)> benchCalls = item16.BenchCalls;
		int num26;
		if (benchCalls[benchCalls.Count - 1].Seconds == 20)
		{
			List<(int Seconds, bool Sampled)> benchCalls2 = item16.BenchCalls;
			num26 = (benchCalls2[benchCalls2.Count - 1].Sampled ? 1 : 0);
		}
		else
		{
			num26 = 0;
		}
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(13, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cwO());
		List<(int, bool)> benchCalls3 = item16.BenchCalls;
		defaultInterpolatedStringHandler.AppendFormatted(benchCalls3[benchCalls3.Count - 1].Item1);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bkQ());
		List<(int, bool)> benchCalls4 = item16.BenchCalls;
		defaultInterpolatedStringHandler.AppendFormatted(benchCalls4[benchCalls4.Count - 1].Item2);
		Chk(text65, (byte)num26 != 0, defaultInterpolatedStringHandler.ToStringAndClear());
		(TuneCtx Ctx, CapCardPort Port) tuple9 = DriveCap(new CapCardPort(0), Su()with
		{
			DefPcm = 0
		});
		TuneCtx item17 = tuple9.Ctx;
		CapCardPort item18 = tuple9.Port;
		string text66 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cwo();
		bool ok32 = item17.PowerCap?.Why == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cwP() && item18.Benches == 0;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(13, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CPE());
		defaultInterpolatedStringHandler.AppendFormatted(item17.PowerCap?.Why);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.COm());
		defaultInterpolatedStringHandler.AppendFormatted(item18.Benches);
		Chk(text66, ok32, defaultInterpolatedStringHandler.ToStringAndClear());
		CapCardPort capCardPort5 = new CapCardPort(0)
		{
			DieAtBench = 2
		};
		TuneCtx item19 = DriveCap(capCardPort5, Su()).Ctx;
		string text67 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cwp();
		bool ok33 = capCardPort5.Recoveries == 1 && item19.PowerCap?.StopReason == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cwQ();
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(17, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.COk());
		defaultInterpolatedStringHandler.AppendFormatted(capCardPort5.Recoveries);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aze());
		defaultInterpolatedStringHandler.AppendFormatted(item19.PowerCap?.StopReason);
		Chk(text67, ok33, defaultInterpolatedStringHandler.ToStringAndClear());
		TuneCtx item20 = DriveCap(new CapCardPort(0, 1000.0, 0.8, 0, 0.85), Su()).Ctx;
		string text68 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cwq();
		powerCap = item20.PowerCap;
		int num27;
		if (powerCap.HasValue)
		{
			PowerCapPhase.Outcome valueOrDefault9 = powerCap.GetValueOrDefault();
			if (!valueOrDefault9.Accepted)
			{
				num27 = ((valueOrDefault9.Why == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cwR()) ? 1 : 0);
				goto IL_2f7c;
			}
		}
		num27 = 0;
		goto IL_2f7c;
		IL_562f:
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(17, 3);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cWW());
		defaultInterpolatedStringHandler.AppendFormatted(item13.Vram?.LastCleanKhz);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CEJ());
		defaultInterpolatedStringHandler.AppendFormatted(item13.Vram?.StepsTested);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BJp());
		defaultInterpolatedStringHandler.AppendFormatted(item13.Vram?.StopReason);
		Chk(text61, (byte)num22 != 0, defaultInterpolatedStringHandler.ToStringAndClear());
		item4 = DriveMem(spec with
		{
			MemErrorsAtKhz = 400000
		}).Ctx;
		text42 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cWw();
		vram = item4.Vram;
		if (vram.HasValue)
		{
			VramPhase.Outcome valueOrDefault10 = vram.GetValueOrDefault();
			if (valueOrDefault10.LastCleanKhz == 300000)
			{
				num12 = ((valueOrDefault10.StopReason == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CTr()) ? 1 : 0);
				goto IL_1c99;
			}
		}
		num12 = 0;
		goto IL_1c99;
		IL_53b6:
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(10, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cWW());
		defaultInterpolatedStringHandler.AppendFormatted(item5.Vram?.LastCleanKhz);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BJp());
		defaultInterpolatedStringHandler.AppendFormatted(item5.Vram?.StopReason);
		Chk(text43, (byte)num13 != 0, defaultInterpolatedStringHandler.ToStringAndClear());
		item6 = DriveMem(spec with
		{
			MemKneeKhz = 250000
		}).Ctx;
		text44 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cWx();
		vram = item6.Vram;
		if (vram.HasValue)
		{
			VramPhase.Outcome valueOrDefault11 = vram.GetValueOrDefault();
			if (valueOrDefault11.LastCleanKhz == 200000)
			{
				num14 = ((valueOrDefault11.StopReason == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CTJ()) ? 1 : 0);
				goto IL_1da8;
			}
		}
		num14 = 0;
		goto IL_1da8;
		IL_2f7c:
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(14, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CqB());
		defaultInterpolatedStringHandler.AppendFormatted(item20.PowerCap?.Accepted);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BJp());
		defaultInterpolatedStringHandler.AppendFormatted(item20.PowerCap?.Why);
		Chk(text68, (byte)num27 != 0, defaultInterpolatedStringHandler.ToStringAndClear());
		string[] lines5 = new string[3]
		{
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cwr(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cwS(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cws()
		};
		string[] array = new string[3]
		{
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cwT(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cwt(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cwU()
		};
		Chk(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cwu(), EngineShadow.MaxCoolVerdict(UvTape.Parse(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT(), lines5), Quiet) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BLL(), EngineShadow.MaxCoolVerdict(UvTape.Parse(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT(), lines5), Quiet));
		Chk(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cwV(), EngineShadow.MaxCoolVerdict(UvTape.Parse(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bfi(), array), Quiet) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BLL(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cwv());
		string[] lines6 = new string[3]
		{
			array[0],
			array[1],
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cwW()
		};
		Chk(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cww(), EngineShadow.MaxCoolVerdict(UvTape.Parse(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cwX(), lines6), Quiet) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BLl(), EngineShadow.MaxCoolVerdict(UvTape.Parse(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cwX(), lines6), Quiet));
		Chk(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cwx(), EngineShadow.MaxCoolVerdict(UvTape.Parse(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kw(), new string[1] { _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cwY() }), Quiet).Length == 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cwy());
		string text69 = FindUp(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ada());
		object obj2 = ((text69 == null) ? ((object)new string[0]) : ((object)Directory.GetFiles(text69).OrderBy<string, string>((string x) => x, StringComparer.Ordinal).ToArray()));
		int num28 = 0;
		int num29 = 0;
		int num30 = 0;
		int num31 = 0;
		int num32 = 0;
		string[] array2 = (string[])obj2;
		foreach (string path2 in array2)
		{
			string[] array3;
			try
			{
				array3 = MemReplay.ReadLogLines(path2);
			}
			catch
			{
				continue;
			}
			if (!array3.Any((string l) => l.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FyF(), StringComparison.Ordinal)))
			{
				continue;
			}
			List<string> list3 = new List<string>();
			string text70 = EngineShadow.AmdVerdict(Path.GetFileName(path2), array3, Quiet(list3));
			if (text70.Length != 0)
			{
				if (text70 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BLl() || ((text70 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BlN()) ? true : false))
				{
					Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cwZ() + string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.asa(), list3));
				}
				num32++;
				if (text70 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BLL())
				{
					num28++;
					num29++;
				}
				else if (text70 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BLl())
				{
					num28++;
					num30++;
				}
				else if (text70 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BlN())
				{
					num31++;
				}
				else
				{
					Chk(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cwz(), ok: false, Path.GetFileName(path2) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cz() + text70);
				}
			}
		}
		string text71 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cXA();
		bool ok34 = num32 == num28 + num31 && num28 == num29 + num30;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(43, 5);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cXa());
		defaultInterpolatedStringHandler.AppendFormatted(num32);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cXB());
		defaultInterpolatedStringHandler.AppendFormatted(num28);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cXb());
		defaultInterpolatedStringHandler.AppendFormatted(num29);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BLQ());
		defaultInterpolatedStringHandler.AppendFormatted(num30);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cXC());
		defaultInterpolatedStringHandler.AppendFormatted(num31);
		Chk(text71, ok34, defaultInterpolatedStringHandler.ToStringAndClear());
		string text72 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cXc();
		bool ok35 = num28 > 0;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(48, 1);
		defaultInterpolatedStringHandler.AppendFormatted(num28);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cXD());
		Chk(text72, ok35, defaultInterpolatedStringHandler.ToStringAndClear());
		string text73 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cXd();
		bool ok36 = num28 == 0 || num29 * 2 > num28;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(10, 2);
		defaultInterpolatedStringHandler.AppendFormatted(num29);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BmB());
		defaultInterpolatedStringHandler.AppendFormatted(num28);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cXE());
		Chk(text73, ok36, defaultInterpolatedStringHandler.ToStringAndClear());
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(114, 5);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cXe());
		defaultInterpolatedStringHandler.AppendFormatted(num29);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BLQ());
		defaultInterpolatedStringHandler.AppendFormatted(num30);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cXF());
		defaultInterpolatedStringHandler.AppendFormatted(num31);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cXf());
		defaultInterpolatedStringHandler.AppendFormatted(num28);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cXG());
		defaultInterpolatedStringHandler.AppendFormatted(num32);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cXg());
		Console.WriteLine(defaultInterpolatedStringHandler.ToStringAndClear());
		string text74 = Path.Combine(Path.GetTempPath(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cXH());
		Directory.CreateDirectory(text74);
		(string, SimPort.Spec)[] array4 = new(string, SimPort.Spec)[2]
		{
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cph(), SimPort.Spec.Rtx3070Ti with
			{
				HangAtKhz = 0,
				LockSavesPower = true
			}),
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bFs(), SimPort.Spec.SoakBreaker)
		};
		for (int j = 0; j < array4.Length; j++)
		{
			(string, SimPort.Spec) tuple10 = array4[j];
			string item21 = tuple10.Item1;
			SimPort.Spec item22 = tuple10.Item2;
			string path3 = Path.Combine(text74, item21 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cdu());
			if (File.Exists(path3))
			{
				File.Delete(path3);
			}
			NvRun.Setup setup2 = new NvRun.Setup(WarmUp: false, 0, GpuTuneService.NoiseFloor.Unknown, FanPinned: true, 30000, 450000, 0, 0, 3, HasTempSensor: true, null);
			using (RunJournal runJournal = RunJournal.OpenAtPath(path3))
			{
				TuneCtx ctx8 = new TuneCtx();
				EngineJournal.WriteSetup(runJournal, setup2);
				TuneOutcome o = TunePump.Drive(ctx8, NvRun.Run(ctx8, setup2, TuneEngine.Mutation.None), new LiveCardSink(new JournallingPort(new SimPort(item22), runJournal)));
				EngineJournal.WriteOutcome(runJournal, ctx8, o);
			}
			string[] array5 = File.ReadAllLines(path3);
			EngineJournal.Verdict verdict = EngineJournal.SelfCheck(array5);
			Chk(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cXh() + item21 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cXI(), verdict.Agrees, verdict.Line);
			string text75 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cXh() + item21 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cXi();
			NvRun.Setup? setup3 = EngineJournal.TryReadSetup(array5);
			int num33 = ((setup3.HasValue && setup3.GetValueOrDefault() == setup2) ? 1 : 0);
			Chk(text75, (byte)num33 != 0, $"{EngineJournal.TryReadSetup(array5)}");
			List<string> list4 = new List<string>();
			bool flag = false;
			array2 = array5;
			foreach (string text76 in array2)
			{
				if (!flag && text76.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cXJ(), StringComparison.Ordinal))
				{
					flag = true;
					list4.Add(text76.Replace(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CSb(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CSC()));
				}
				else
				{
					list4.Add(text76);
				}
			}
			EngineJournal.Verdict verdict2 = EngineJournal.SelfCheck(list4);
			Chk(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cXh() + item21 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cXj(), flag && !verdict2.Agrees, flag ? verdict2.Line : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cXK());
			List<string> list5 = new List<string>();
			bool flag2 = false;
			array2 = array5;
			foreach (string text77 in array2)
			{
				if (!flag2 && text77.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cXk(), StringComparison.Ordinal))
				{
					flag2 = true;
					list5.Add(text77.Replace(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cXL(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cXl()).Replace(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cXM(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cXm()));
				}
				else
				{
					list5.Add(text77);
				}
			}
			EngineJournal.Verdict verdict3 = EngineJournal.SelfCheck(list5);
			Chk(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cXh() + item21 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cXN(), flag2 && !verdict3.Agrees && verdict3.Line.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bmO(), StringComparison.Ordinal), flag2 ? verdict3.Line : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cXn());
		}
		EngineJournal.Verdict verdict4 = EngineJournal.SelfCheck(new string[1] { _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cXO() });
		Chk(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cXo(), !verdict4.Agrees && verdict4.Line.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cXP(), StringComparison.Ordinal), verdict4.Line);
		string text78 = Path.Combine(Path.GetTempPath(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cXp());
		try
		{
			Directory.Delete(text78, recursive: true);
		}
		catch
		{
		}
		Directory.CreateDirectory(text78);
		List<Case> list6 = new List<Case>
		{
			new Case(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cXQ(), SimPort.Spec.Rtx3070Ti, new TuneEngine.Setup(210000, 300000, 1950, 12, 1604.0, 0.97, 0, 0, 0, null, 3, 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX())),
			new Case(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cXq(), SimPort.Spec.Rtx3070Ti, new TuneEngine.Setup(210000, 270000, 1950, 12, 1604.0, 0.97, 0, 0, 0, null, 3, 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX())),
			new Case(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cXR(), SimPort.Spec.Rtx3080Short, new TuneEngine.Setup(150000, 0, 1905, 24, 2302.0, 0.97, 0, 0, 0, null, 3, 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX())),
			new Case(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bFs(), SimPort.Spec.SoakBreaker, new TuneEngine.Setup(30000, 0, 1920, 12, 1200.0, 0.97, 0, 0, 0, null, 3, 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX())),
			new Case(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cXr(), SimPort.Spec.LockUnreadable, new TuneEngine.Setup(90000, 0, 1900, 12, 1500.0, 0.97, 0, 0, 0, null, 3, 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX())),
			new Case(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cXS(), SimPort.Spec.PascalNoVolt, new TuneEngine.Setup(60000, 150000, 1900, 0, 900.0, 0.97, 0, 0, 0, null, 3, 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX())),
			new Case(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bFv(), SimPort.Spec.BurstBreaker, new TuneEngine.Setup(30000, 0, 1900, 12, 900.0, 0.97, 0, 0, 0, null, 3, 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()))
		};
		foreach (Case item26 in list6)
		{
			string path4 = Path.Combine(text78, item26.Name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cdu());
			TuneOutcome a;
			using (RunJournal journal2 = RunJournal.OpenAtPath(path4))
			{
				JournallingPort port3 = new JournallingPort(new SimPort(item26.Spec), journal2);
				TuneCtx ctx9 = new TuneCtx();
				a = TunePump.Drive(ctx9, TuneEngine.UvPhase(ctx9, item26.Setup, TuneEngine.Mutation.None), new LiveCardSink(port3));
			}
			JournalPort journalPort2 = JournalPort.FromLines(File.ReadLines(path4));
			TuneCtx ctx10 = new TuneCtx();
			TuneOutcome b = TunePump.Drive(ctx10, TuneEngine.UvPhase(ctx10, item26.Setup, TuneEngine.Mutation.None), new LiveCardSink(journalPort2));
			string text79 = item26.Name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cXs();
			bool ok37 = journalPort2.WritesInTape > 0 && journalPort2.BenchesInTape > 0;
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(16, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cXT());
			defaultInterpolatedStringHandler.AppendFormatted(journalPort2.WritesInTape);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.COm());
			defaultInterpolatedStringHandler.AppendFormatted(journalPort2.BenchesInTape);
			Chk(text79, ok37, defaultInterpolatedStringHandler.ToStringAndClear());
			string text80 = item26.Name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cXt();
			bool ok38 = journalPort2.RanOutOfTape == 0;
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(54, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cXU());
			defaultInterpolatedStringHandler.AppendFormatted(journalPort2.RanOutOfTape);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cuo());
			Chk(text80, ok38, defaultInterpolatedStringHandler.ToStringAndClear());
			Chk(item26.Name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cXu(), journalPort2.Divergences.Count == 0, (journalPort2.Divergences.Count > 0) ? journalPort2.Divergences[0] : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			Comparison.Report report = Comparison.CompareDecisions(a, b);
			Chk(item26.Name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cXV(), report.Fail == 0, report.Line + ((report.Divergences.Count > 0) ? (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ti() + report.Divergences[0]) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()));
			string text81 = item26.Name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cXv();
			bool ok39 = report.Undecidable == 0 && report.ObservationsDivergedAt < 0;
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(24, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cXW());
			defaultInterpolatedStringHandler.AppendFormatted(report.Undecidable);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cXw());
			defaultInterpolatedStringHandler.AppendFormatted(report.ObservationsDivergedAt);
			Chk(text81, ok39, defaultInterpolatedStringHandler.ToStringAndClear());
			Comparison.Report report2 = Comparison.Repeatability(a, b);
			Chk(item26.Name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cXX(), report2.Fail == 0, report2.Line);
			string text82 = item26.Name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cXx();
			bool ok40 = journalPort2.Final == LeverSet.Stock && journalPort2.RestoreCalls >= 1;
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(16, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bFY());
			defaultInterpolatedStringHandler.AppendFormatted(journalPort2.Final.Brief());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bFy());
			defaultInterpolatedStringHandler.AppendFormatted(journalPort2.RestoreCalls);
			Chk(text82, ok40, defaultInterpolatedStringHandler.ToStringAndClear());
		}
		string[] array6 = File.ReadAllLines(Path.Combine(text78, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cXY()));
		JournalPort journalPort3 = JournalPort.FromLines(array6.Take(array6.Length / 2));
		TuneCtx ctx11 = new TuneCtx();
		TuneEngine.Setup setup4 = list6[0].Setup;
		TunePump.Drive(ctx11, TuneEngine.UvPhase(ctx11, setup4, TuneEngine.Mutation.None), new LiveCardSink(journalPort3));
		Chk(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cXy(), journalPort3.RanOutOfTape > 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cXZ());
		JournalPort journalPort4 = JournalPort.FromLines(Array.Empty<string>());
		BenchObserved benchObserved = journalPort4.Bench(10, sampled: true);
		string text83 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cXz();
		bool ok41 = benchObserved.Died && benchObserved.Score == 0.0 && benchObserved.TimedOut;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(22, 3);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.COS());
		defaultInterpolatedStringHandler.AppendFormatted(benchObserved.Score);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CuU());
		defaultInterpolatedStringHandler.AppendFormatted(benchObserved.Died);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cxA());
		defaultInterpolatedStringHandler.AppendFormatted(benchObserved.TimedOut);
		Chk(text83, ok41, defaultInterpolatedStringHandler.ToStringAndClear());
		string text84 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cxa();
		bool ok42 = journalPort4.RanOutOfTape > 0;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(13, 1);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cxB());
		defaultInterpolatedStringHandler.AppendFormatted(journalPort4.RanOutOfTape);
		Chk(text84, ok42, defaultInterpolatedStringHandler.ToStringAndClear());
		try
		{
			Directory.Delete(text78, recursive: true);
		}
		catch
		{
		}
		string text85 = FindUp(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cxb());
		if (text85 == null)
		{
			fail++;
			Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cxC());
		}
		else
		{
			string[] files = Directory.GetFiles(text85, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cxc());
			Chk(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cxD(), files.Length != 0, text85 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cxd());
			foreach (string item27 in files.OrderBy<string, string>((string x) => x, StringComparer.Ordinal))
			{
				string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(item27);
				string text86;
				if (!fileNameWithoutExtension.EndsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cxE(), StringComparison.Ordinal))
				{
					text86 = fileNameWithoutExtension;
				}
				else
				{
					string text87 = fileNameWithoutExtension;
					text86 = text87.Substring(0, text87.Length - 8);
				}
				fileNameWithoutExtension = text86;
				string path5 = Path.Combine(text85, fileNameWithoutExtension + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cxe());
				if (!File.Exists(path5))
				{
					fail++;
					Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BtF() + fileNameWithoutExtension + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cxF());
					continue;
				}
				UvTape uvTape = UvTape.Parse(Path.GetFileName(path5), File.ReadLines(path5));
				if (uvTape.FieldShippedKhz <= 0)
				{
					fail++;
					Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BtF() + fileNameWithoutExtension + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cxf());
					continue;
				}
				JournalPort journalPort5 = JournalPort.FromLines(File.ReadLines(item27));
				TuneCtx ctx12 = new TuneCtx();
				TuneOutcome tuneOutcome9 = TunePump.Drive(ctx12, TuneEngine.UvPhase(ctx12, uvTape.ToSetup(), TuneEngine.Mutation.None), new LiveCardSink(journalPort5));
				string text88 = fileNameWithoutExtension + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cxG();
				bool ok43 = journalPort5.Divergences.Count == 0 && journalPort5.RanOutOfTape == 0;
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(26, 2);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cxg());
				defaultInterpolatedStringHandler.AppendFormatted(journalPort5.Divergences.Count);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cxH());
				defaultInterpolatedStringHandler.AppendFormatted(journalPort5.RanOutOfTape);
				Chk(text88, ok43, defaultInterpolatedStringHandler.ToStringAndClear() + ((journalPort5.Divergences.Count > 0) ? (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ti() + journalPort5.Divergences[0]) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()) + ((journalPort5.NeverMeasured.Count > 0) ? (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cxh() + string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oW(), journalPort5.NeverMeasured.Select(delegate(int x)
				{
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(4, 1);
					defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.rJ());
					defaultInterpolatedStringHandler2.AppendFormatted(x / 1000);
					defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aeb());
					return defaultInterpolatedStringHandler2.ToStringAndClear();
				}))) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()));
				string text89 = fileNameWithoutExtension + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cxI();
				bool ok44 = tuneOutcome9.Finished && tuneOutcome9.Shipped.Khz == uvTape.FieldShippedKhz;
				string text90;
				if (!tuneOutcome9.Finished)
				{
					text90 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cxi() + tuneOutcome9.Note;
				}
				else
				{
					defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(25, 2);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cxJ());
					defaultInterpolatedStringHandler.AppendFormatted(tuneOutcome9.Shipped.Khz / 1000);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cxj());
					defaultInterpolatedStringHandler.AppendFormatted(uvTape.FieldShippedKhz / 1000);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aeb());
					text90 = defaultInterpolatedStringHandler.ToStringAndClear();
				}
				Chk(text89, ok44, text90);
				string text91 = fileNameWithoutExtension + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cxK();
				bool ok45 = journalPort5.BurstsAssumed > 0 == !File.ReadLines(item27).Any((string l) => l.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fpB(), StringComparison.Ordinal));
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(41, 1);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cxk());
				defaultInterpolatedStringHandler.AppendFormatted(journalPort5.BurstsAssumed);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cxL());
				Chk(text91, ok45, defaultInterpolatedStringHandler.ToStringAndClear() + File.ReadLines(item27).Any((string l) => l.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fpB(), StringComparison.Ordinal)));
			}
		}
		string text92 = FindUp(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cxb());
		string text93 = ((text92 == null) ? null : Directory.GetFiles(text92, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cxc()).OrderBy<string, string>((string x) => x, StringComparer.Ordinal).FirstOrDefault());
		if (text93 == null)
		{
			fail++;
			Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cxl());
		}
		else
		{
			string fileNameWithoutExtension2 = Path.GetFileNameWithoutExtension(text93);
			string text94;
			if (!fileNameWithoutExtension2.EndsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cxE(), StringComparison.Ordinal))
			{
				text94 = fileNameWithoutExtension2;
			}
			else
			{
				string text95 = fileNameWithoutExtension2;
				text94 = text95.Substring(0, text95.Length - 8);
			}
			fileNameWithoutExtension2 = text94;
			UvTape uvTape2 = UvTape.Parse(fileNameWithoutExtension2, File.ReadLines(Path.Combine(text92, fileNameWithoutExtension2 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cxe())));
			JournalPort journalPort6 = JournalPort.FromLines(File.ReadLines(text93));
			TuneCtx ctx13 = new TuneCtx();
			TuneOutcome tuneOutcome10 = TunePump.Drive(ctx13, TuneEngine.UvPhase(ctx13, uvTape2.ToSetup(), TuneEngine.Mutation.None), new LiveCardSink(journalPort6));
			bool flag3 = journalPort6.Divergences.Count == 0 && journalPort6.RanOutOfTape == 0;
			bool flag4 = tuneOutcome10.Finished && tuneOutcome10.Shipped.Khz == uvTape2.FieldShippedKhz;
			Chk(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cxM(), flag3 && flag4, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cxm());
			int num34 = uvTape2.FieldShippedKhz + 15000;
			bool num35 = flag3 && tuneOutcome10.Finished && tuneOutcome10.Shipped.Khz != num34;
			string text96 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cxN();
			bool ok46 = num35;
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(34, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cxJ());
			defaultInterpolatedStringHandler.AppendFormatted(tuneOutcome10.Shipped.Khz / 1000);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cxn());
			defaultInterpolatedStringHandler.AppendFormatted(num34 / 1000);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aeb());
			Chk(text96, ok46, defaultInterpolatedStringHandler.ToStringAndClear());
			string path6 = Path.Combine(AppContext.BaseDirectory, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CH(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CH(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CH(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cxO(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cxo());
			string text97 = (File.Exists(path6) ? File.ReadAllText(path6) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			Chk(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cxP(), text97.Length > 0 && text97.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cxp(), StringComparison.Ordinal) && !text97.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cxQ(), StringComparison.Ordinal), (text97.Length == 0) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cxR() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cxq());
		}
		string text98 = FindUp(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cxb());
		string[] array7 = ((text98 == null) ? Array.Empty<string>() : Directory.GetFiles(text98, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cxc()).OrderBy<string, string>((string x) => x, StringComparer.Ordinal).ToArray());
		Chk(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cxr(), array7.Length != 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cxS());
		array2 = array7;
		foreach (string path7 in array2)
		{
			string fileNameWithoutExtension3 = Path.GetFileNameWithoutExtension(path7);
			string text99;
			if (!fileNameWithoutExtension3.EndsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cxE(), StringComparison.Ordinal))
			{
				text99 = fileNameWithoutExtension3;
			}
			else
			{
				string text100 = fileNameWithoutExtension3;
				text99 = text100.Substring(0, text100.Length - 8);
			}
			fileNameWithoutExtension3 = text99;
			JournalPort journalPort7 = JournalPort.FromLines(File.ReadLines(path7));
			int[] array8 = (from x in journalPort7.MeasuredLocks
				where x > 0
				orderby x
				select x).ToArray();
			if (array8.Length < 2)
			{
				fail++;
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(39, 2);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cxs());
				defaultInterpolatedStringHandler.AppendFormatted(fileNameWithoutExtension3);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cxT());
				defaultInterpolatedStringHandler.AppendFormatted(array8.Length);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
				Console.WriteLine(defaultInterpolatedStringHandler.ToStringAndClear());
				continue;
			}
			int num36 = array8[^1];
			int num37 = array8[0];
			string text101 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cxt() + fileNameWithoutExtension3 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cxU();
			bool ok47 = Math.Abs(MaxCoolPhase.LockFor(num36) - num37) <= 1;
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(39, 3);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cxu());
			defaultInterpolatedStringHandler.AppendFormatted(MaxCoolPhase.LockFor(num36));
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cxV());
			defaultInterpolatedStringHandler.AppendFormatted(num37);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cxv());
			defaultInterpolatedStringHandler.AppendFormatted(num36);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
			Chk(text101, ok47, defaultInterpolatedStringHandler.ToStringAndClear());
			BenchObserved? benchObserved2 = journalPort7.BenchAt(270000, num37);
			string text102 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cxt() + fileNameWithoutExtension3 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cxW();
			bool ok48 = benchObserved2.HasValue && MaxCoolPhase.ClockMoved(benchObserved2.Value.Mhz, num36);
			string text103;
			if (benchObserved2.HasValue)
			{
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(39, 2);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cxw());
				defaultInterpolatedStringHandler.AppendFormatted(benchObserved2.Value.Mhz, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cxX());
				defaultInterpolatedStringHandler.AppendFormatted(num36);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aeb());
				text103 = defaultInterpolatedStringHandler.ToStringAndClear();
			}
			else
			{
				text103 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cxx();
			}
			Chk(text102, ok48, text103);
		}
		string path8 = Path.Combine(Path.GetTempPath(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cxY());
		try
		{
			File.WriteAllText(path8, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cxy() + Environment.NewLine);
			using (new FileStream(path8, FileMode.Open, FileAccess.Write, FileShare.Read))
			{
				bool flag5 = false;
				try
				{
					File.ReadLines(path8).ToList();
					flag5 = true;
				}
				catch (IOException)
				{
				}
				Chk(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cxZ(), !flag5, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cxz());
				int num38 = 0;
				try
				{
					num38 = EngineShadow.ReadShared(path8).Length;
				}
				catch (Exception ex2)
				{
					num38 = -1;
					Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.zb() + ex2.GetType().Name);
				}
				string text104 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cYA();
				bool ok49 = num38 > 0;
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(3, 1);
				defaultInterpolatedStringHandler.AppendFormatted(num38);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cYa());
				Chk(text104, ok49, defaultInterpolatedStringHandler.ToStringAndClear());
			}
		}
		finally
		{
			try
			{
				File.Delete(path8);
			}
			catch
			{
			}
		}
		string value4;
		if (fail != 0)
		{
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(34, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cYB());
			defaultInterpolatedStringHandler.AppendFormatted(fail);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BNY());
			defaultInterpolatedStringHandler.AppendFormatted(pass);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BNy());
			value4 = defaultInterpolatedStringHandler.ToStringAndClear();
		}
		else
		{
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(55, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cYb());
			defaultInterpolatedStringHandler.AppendFormatted(pass);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BNz());
			defaultInterpolatedStringHandler.AppendFormatted(list6.Count);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cYC());
			value4 = defaultInterpolatedStringHandler.ToStringAndClear();
		}
		Console.WriteLine(value4);
		return (fail != 0) ? 1 : 0;
		IL_1479:
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(13, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CPE());
		defaultInterpolatedStringHandler.AppendFormatted(tuneCtx3.PowerCap?.Why);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.COm());
		defaultInterpolatedStringHandler.AppendFormatted(capCardPort4.Benches);
		Chk(text41, (byte)num11 != 0, defaultInterpolatedStringHandler.ToStringAndClear());
		TuneCtx item23 = DriveCap(new CapCardPort(0), Su(90)).Ctx;
		string text105 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cwI();
		powerCap = item23.PowerCap;
		bool ok50 = powerCap.HasValue && powerCap.GetValueOrDefault().RungsProbed == 2 && item23.PowerCap?.StopReason == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cwi();
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(12, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cwJ());
		defaultInterpolatedStringHandler.AppendFormatted(item23.PowerCap?.RungsProbed);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BJp());
		defaultInterpolatedStringHandler.AppendFormatted(item23.PowerCap?.Why);
		Chk(text105, ok50, defaultInterpolatedStringHandler.ToStringAndClear());
		(TuneCtx Ctx, CapCardPort Port) tuple11 = DriveCap(new CapCardPort(0, 1000.0, 0.8, 300000), Su());
		item14 = tuple11.Ctx;
		item15 = tuple11.Port;
		text63 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cwj();
		powerCap = item14.PowerCap;
		if (powerCap.HasValue)
		{
			PowerCapPhase.Outcome valueOrDefault12 = powerCap.GetValueOrDefault();
			if (!valueOrDefault12.Accepted && valueOrDefault12.Why == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cwK())
			{
				num23 = ((item15.Benches == 0) ? 1 : 0);
				goto IL_16ad;
			}
		}
		num23 = 0;
		goto IL_16ad;
		static BenchObserved B(bool timedOut, double score)
		{
			return new BenchObserved(score, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cVL(), 60f, null, null, null, null, null, null, 0, timedOut, Sampled: false);
		}
		void Chk(string text18, bool ok, string text19)
		{
			if (ok)
			{
				pass++;
			}
			else
			{
				fail++;
				Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BtF() + text18 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cz() + text19);
			}
		}
		static (TuneCtx Ctx, CapCardPort Port) DriveCap(CapCardPort capCardPort3, PowerCapPhase.Setup su)
		{
			TuneCtx tuneCtx11 = new TuneCtx();
			TunePump.Drive(tuneCtx11, PowerCapPhase.Run(tuneCtx11, su), new LiveCardSink(capCardPort3));
			return (Ctx: tuneCtx11, Port: capCardPort3);
		}
		static (TuneCtx Ctx, TuneOutcome Out, SimPort Port) DriveMem(SimPort.Spec s2)
		{
			SimPort simPort5 = new SimPort(s2);
			TuneCtx tuneCtx10 = new TuneCtx();
			TuneOutcome item25 = TunePump.Drive(tuneCtx10, VramPhase.Run(tuneCtx10, new VramPhase.Setup(100000, 600000, 100000), TuneEngine.Mutation.None), new LiveCardSink(simPort5));
			return (Ctx: tuneCtx10, Out: item25, Port: simPort5);
		}
		static (TuneCtx Ctx, TuneOutcome Out) DriveUv(SimPort.Spec s2, TuneEngine.Setup su)
		{
			TuneCtx tuneCtx9 = new TuneCtx();
			TuneOutcome item24 = TunePump.Drive(tuneCtx9, TuneEngine.UvPhase(tuneCtx9, su, TuneEngine.Mutation.None), new LiveCardSink(new SimPort(s2)));
			return (Ctx: tuneCtx9, Out: item24);
		}
		static TuneObs.Gate G(bool died, bool leverNotSeated)
		{
			return new TuneObs.Gate(Ok: false, died, leverNotSeated, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aYa(), default(BenchObserved));
		}
		static NvGpuPort MakePort(float? e, float? h, AbortReason ab)
		{
			return new NvGpuPort(null, (int _, bool _) => default(BenchObserved), () => ab, () => (e, h));
		}
		static PowerCapPhase.Setup Su(int recipeFloorPct = 0, int minPcm = 200000)
		{
			return new PowerCapPhase.Setup(120000, 300000, minPcm, 1000.0, 1.005, 900.0, recipeFloorPct, 300000, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cVL());
		}
		static string[] Sweep(string[] ls)
		{
			return ls;
		}
		static TuneEngine.Setup Warm(int pct)
		{
			return new TuneEngine.Setup(210000, 300000, 1950, 12, 1604.0, 0.97, 0, 0, pct, null, 3, 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		}
	}

	private static int IndexOfFirst(IReadOnlyList<string> xs, Func<string, bool> pred)
	{
		for (int i = 0; i < xs.Count; i++)
		{
			if (pred(xs[i]))
			{
				return i;
			}
		}
		return -1;
	}

	private static IEnumerable<TuneIntent> ThreeBenches()
	{
		yield return new TuneIntent.Bench(10, Sampled: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FIR());
		yield return new TuneIntent.Bench(10, Sampled: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FIV());
		yield return new TuneIntent.Bench(10, Sampled: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FIX());
	}

	private static void Quiet(string _)
	{
	}

	private static Action<string> Quiet(List<string> evidence)
	{
		return evidence.Add;
	}
}
