using System;
using System.Linq;
using System.Runtime.CompilerServices;
using ONYX.App.Engine;
using ONYX.App.Services;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Testing;

internal static class GpuProfileRegressionSelftest
{
	private sealed class Port : IGpuPort
	{
		[CompilerGenerated]
		private LightCoverageEvidence? _003Creference_003EP;

		[CompilerGenerated]
		private LightCoverageEvidence? _003Ccandidate_003EP;

		internal int Writes;

		internal int Recovered;

		internal int LightCalls;

		internal bool ReferenceDies;

		internal bool CandidateDies;

		internal bool ReferenceTimeout;

		internal bool Readback;

		public Port(LightCoverageEvidence? reference, LightCoverageEvidence? candidate)
		{
			_003Creference_003EP = reference;
			_003Ccandidate_003EP = candidate;
			Readback = true;
		}

		public LeverWrite Write(LeverSet want)
		{
			Writes++;
			return new LeverWrite(LeverSeat.Seated, want, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BQn(), Readback);
		}

		public BenchObserved Bench(int seconds, bool sampled)
		{
			return GpuProfileRegressionSelftest.Bench(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.btl(), (LightCoverageEvidence?)null);
		}

		public BenchObserved Burst(int seconds)
		{
			return GpuProfileRegressionSelftest.Bench(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.btl(), (LightCoverageEvidence?)null);
		}

		public BenchObserved Light(int seconds)
		{
			bool flag = LightCalls++ == 0;
			BenchObserved benchObserved = GpuProfileRegressionSelftest.Bench(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.SI(), flag ? _003Creference_003EP : _003Ccandidate_003EP);
			if (!(flag ? ReferenceDies : CandidateDies))
			{
				return benchObserved;
			}
			return benchObserved with
			{
				Score = 0.0,
				Hash = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(),
				TimedOut = (flag && ReferenceTimeout)
			};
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
			Recovered++;
		}

		public void PreCool()
		{
		}

		public bool CoolDown()
		{
			return true;
		}

		public MemObserved MemBench(int seconds)
		{
			return new MemObserved(0.0, -1L, Ok: false);
		}
	}

	private sealed class Effects : IRunEffects
	{
		internal int Crashes;

		internal int Uv;

		internal int Core;

		public void RememberCrash(string phase, int uvMv, int fmaxDeltaMhz, string evidence)
		{
			Crashes++;
			Uv = uvMv;
			Core = fmaxDeltaMhz;
		}

		public void Say(string text, int stage)
		{
		}

		public void RememberFatal(int khz, string evidence)
		{
		}

		public void RememberAnchor(int khz, string evidence)
		{
		}

		public void RememberPrevCap(int pcm)
		{
		}

		public void PersistNoise(GpuTuneService.NoiseFloor floor)
		{
		}

		public void Gate(string label, bool passed, string why)
		{
		}

		public void Close(string axis, int steps, bool degenerate, string why)
		{
		}

		public void MemStep(int offKhz, string verdict, double gbps, double bestGbps, long errors, float? memC)
		{
		}
	}

	internal static int Run()
	{
		int failed = 0;
		double scoreGainFactor = 1.0016377678179103;
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bTz(), !AmdUvPhase.IsPlateauTransition(1112.0, 1112.0, 311.0, 311.0, 3993.27, 4016.94, 5.0, 1.0, scoreGainFactor));
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.btA(), !AmdUvPhase.IsPlateauTransition(1112.0, 1112.0, 311.0, 311.0, 4016.94, 4036.14, 5.0, 1.0, scoreGainFactor));
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bta(), AmdUvPhase.IsPlateauTransition(1112.0, 1112.0, 311.0, 311.0, 4000.0, 4000.0, 5.0, 1.0, scoreGainFactor));
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.btB(), !AmdUvPhase.IsPlateauTransition(double.NaN, 1112.0, 311.0, 311.0, 4000.0, 4000.0, 5.0, 1.0, scoreGainFactor));
		LightCoverageEvidence reference = Evidence(10000L, 2510f);
		LightCoverageEvidence lightCoverageEvidence = Evidence(50000L, 2510f);
		string text2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.btb();
		double? heavyClockStep = 1.0;
		Check(text2, LightCoverageRules.Covered(reference, lightCoverageEvidence, 2490.0, 20, out var why, null, 0.0, heavyClockStep));
		string text3 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.btC();
		heavyClockStep = 1.0;
		Check(text3, !LightCoverageRules.Covered(null, null, 2490.0, 20, out why, null, 0.0, heavyClockStep));
		string text4 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.btc();
		LightCoverageEvidence reference2 = Evidence(10000L, 545f);
		LightCoverageEvidence candidate = Evidence(50000L, 545f);
		heavyClockStep = 1.0;
		Check(text4, !LightCoverageRules.Covered(reference2, candidate, 2490.0, 20, out why, null, 0.0, heavyClockStep));
		string text5 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.btD();
		LightCoverageEvidence reference3 = Evidence(10000L, 2490f);
		LightCoverageEvidence candidate2 = Evidence(50000L, 2490f);
		heavyClockStep = 0.0;
		Check(text5, !LightCoverageRules.Covered(reference3, candidate2, 2490.0, 20, out why, null, 0.0, heavyClockStep));
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.btd(), LightCoverageRules.Covered(Evidence(10000L, 2250f), Evidence(50000L, 2250f), double.NaN, 20, out why, 2250.0, 1.0));
		string text6 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.btE();
		LightCoverageEvidence candidate3 = lightCoverageEvidence with
		{
			Samples = lightCoverageEvidence.Samples.Take(4).ToArray()
		};
		heavyClockStep = 1.0;
		Check(text6, !LightCoverageRules.Covered(reference, candidate3, 2490.0, 20, out why, null, 0.0, heavyClockStep));
		string text7 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bte();
		LightCoverageEvidence candidate4 = lightCoverageEvidence with
		{
			Trace = lightCoverageEvidence.Trace with
			{
				AdapterLuid = 2L
			}
		};
		heavyClockStep = 1.0;
		Check(text7, !LightCoverageRules.Covered(reference, candidate4, 2490.0, 20, out why, null, 0.0, heavyClockStep));
		Port port = new Port(reference, lightCoverageEvidence);
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.btF(), Gate(port).Ok && port.Writes == 3);
		port = new Port(reference, lightCoverageEvidence)
		{
			ReferenceDies = true
		};
		TuneObs.Gate gate = Gate(port);
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.btf(), !gate.Ok && !gate.Died && gate.Failure.Present && port.Recovered == 1 && port.Writes == 2);
		port = new Port(null, lightCoverageEvidence);
		gate = Gate(port);
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.btG(), gate.Failure.Present && port.Writes == 2);
		port = new Port(reference, lightCoverageEvidence)
		{
			CandidateDies = true
		};
		gate = Gate(port);
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.btg(), gate.Died && !gate.Failure.Present);
		port = new Port(reference, lightCoverageEvidence)
		{
			Readback = false
		};
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.btH(), Gate(port).Failure.Present && port.LightCalls == 0);
		port = new Port(reference, lightCoverageEvidence);
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bth(), Gate(port, 0).Failure.Present && port.LightCalls == 0);
		Effects effects = new Effects();
		port = new Port(reference, lightCoverageEvidence)
		{
			ReferenceDies = true
		};
		Gate(port, 20, effects, live: true, maxcool: true);
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.btI(), effects.Crashes == 1 && effects.Uv == 0 && effects.Core == -200);
		effects = new Effects();
		Gate(new Port(reference, lightCoverageEvidence)
		{
			ReferenceDies = true
		}, 20, effects, live: false, maxcool: true);
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bti(), effects.Crashes == 0);
		effects = new Effects();
		Gate(new Port(reference, lightCoverageEvidence)
		{
			ReferenceDies = true,
			ReferenceTimeout = true
		}, 20, effects, live: true, maxcool: true);
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.btJ(), effects.Crashes == 0);
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(40, 1);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.btj());
		defaultInterpolatedStringHandler.AppendFormatted(failed);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BHz());
		Console.WriteLine(defaultInterpolatedStringHandler.ToStringAndClear());
		return (failed != 0) ? 1 : 0;
		void Check(string text, bool ok)
		{
			Console.WriteLine((ok ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vy() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.VY()) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET() + text);
			if (!ok)
			{
				failed++;
			}
		}
	}

	private static LightCoverageEvidence Evidence(long start, float clock)
	{
		return new LightCoverageEvidence(new LightWorkTrace(1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.btK(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.btk(), 4098u, 29615u, 1u, 1L, start, start + 20000, 20.0), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.btL(), (from i in Enumerable.Range(0, 72)
			select new LightCoverageSample(start + 2000 + i * 250, start + 2001 + i * 250, clock, 1112f, 70f, 150f, 60f, 80f)).ToArray());
	}

	private static BenchObserved Bench(string hash, LightCoverageEvidence? evidence = null)
	{
		float? edgeC = 60f;
		float? hotC = 80f;
		float? watt = 311f;
		float? mhz = 2490f;
		float? mv = 1112f;
		float? peakMv = 1112f;
		float? fanPct = 70f;
		float? inLoadMhz = 2490f;
		float? inLoadClockUpperMhz = 2490f;
		float? inLoadClockStepMhz = 1f;
		return new BenchObserved(4000.0, hash, edgeC, hotC, watt, mhz, mv, peakMv, fanPct, 80, TimedOut: false, Sampled: true, null, null, null, null, null, null, null, PinBroken: false, null, 0, inLoadMhz, default(MeasurementFailure), null, evidence, inLoadClockUpperMhz, inLoadClockStepMhz);
	}

	private static TuneObs.Gate Gate(Port port, int seconds = 20, IRunEffects? effects = null, bool live = false, bool maxcool = false)
	{
		EngineTuning value = EngineTuning.Builtin with
		{
			Gate = EngineTuning.Builtin.Gate with
			{
				LightSeconds = seconds
			}
		};
		return (TuneObs.Gate)new LiveCardSink(port, live, effects, value).Execute(new TuneIntent.HardGate(new LeverSet(maxcool ? (-200000) : 0, 0, 0, 0, -45, 0), 3900.0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.btl(), maxcool ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.btm() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.btM()));
	}
}
