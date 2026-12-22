using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using ONYX.App.Engine;
using ONYX.App.Models;
using ONYX.App.Services;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Testing;

internal static class MeasurementFailureSuite
{
	private sealed class FixturePort : IGpuPort
	{
		[CompilerGenerated]
		private string _003Caxis_003EP;

		[CompilerGenerated]
		private MeasurementFailure _003Cfailure_003EP;

		[CompilerGenerated]
		private int _003CgoodBenches_003EP;

		[CompilerGenerated]
		private int? _003CexitCode_003EP;

		[CompilerGenerated]
		private bool _003CtimedOut_003EP;

		internal int Restores;

		internal int Recoveries;

		private int _benches;

		public FixturePort(string axis, MeasurementFailure failure, int goodBenches = 0, int? exitCode = null, bool timedOut = false)
		{
			_003Caxis_003EP = axis;
			_003Cfailure_003EP = failure;
			_003CgoodBenches_003EP = goodBenches;
			_003CexitCode_003EP = exitCode;
			_003CtimedOut_003EP = timedOut;
		}

		private BenchObserved Sample(bool bad)
		{
			double score = ((!bad) ? 100 : 0);
			string hash = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
			float? edgeC = 40f;
			float? watt = 50f;
			float? mhz = 1000f;
			float? mv = 800f;
			float? peakMv = 800f;
			float? fanPct = 30f;
			bool timedOut = bad && _003CtimedOut_003EP;
			MeasurementFailure failure = (bad ? _003Cfailure_003EP : default(MeasurementFailure));
			int? workerExitCode = (bad ? _003CexitCode_003EP : null);
			return new BenchObserved(score, hash, edgeC, null, watt, mhz, mv, peakMv, fanPct, 1, timedOut, Sampled: false, null, null, null, null, null, null, null, PinBroken: false, null, 0, null, failure, workerExitCode);
		}

		public LeverWrite Write(LeverSet want)
		{
			return new LeverWrite(LeverSeat.Seated, want, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BQn(), AmdShapeReadBack: true);
		}

		public BenchObserved Bench(int seconds, bool sampled)
		{
			string text = _003Caxis_003EP;
			bool flag = ((text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CdG() || text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ByW()) ? true : false);
			return Sample(flag && ++_benches > _003CgoodBenches_003EP);
		}

		public BenchObserved Burst(int seconds)
		{
			return Sample(_003Caxis_003EP == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.vD());
		}

		public BenchObserved Light(int seconds)
		{
			return Sample(_003Caxis_003EP == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.SI());
		}

		public MemObserved MemBench(int seconds)
		{
			long errors = -1L;
			MeasurementFailure failure = _003Cfailure_003EP;
			return new MemObserved(0.0, errors, Ok: false, null, TimedOut: false, MemThrottled: false, failure);
		}

		public AbortReason ShouldAbort()
		{
			return AbortReason.None;
		}

		public void RestoreStock()
		{
			Restores++;
		}

		public void RecoverDriver()
		{
			Recoveries++;
		}

		public void PreCool()
		{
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

		public void Label(string why)
		{
		}

		public void Attempt(int khz)
		{
		}
	}

	internal static int Run()
	{
		int pass = 0;
		int fail = 0;
		int[] array = new int[3] { 740, 5, 2 };
		foreach (int code in array)
		{
			WorkerRunner.WorkerResult worker = WorkerRunner.RunCore(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BQn(), 10, default(CancellationToken), dieWithApp: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CDN(), delegate
			{
				throw new Win32Exception(code);
			});
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(14, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CDn());
			defaultInterpolatedStringHandler.AppendFormatted(code);
			Check(defaultInterpolatedStringHandler.ToStringAndClear(), worker.Failure.Kind == MeasurementFailureKind.LaunchFailed && worker.Failure.NativeCode == code && !worker.Ok && !worker.TimedOut && !WorkerRunner.LastRunTimedOut);
			GpuTuneService.BenchRunResult benchRunResult = GpuTuneService.ParseBench(worker);
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(22, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CDO());
			defaultInterpolatedStringHandler.AppendFormatted(code);
			Check(defaultInterpolatedStringHandler.ToStringAndClear(), benchRunResult.Failure == worker.Failure && benchRunResult.Score == 0.0);
		}
		WorkerRunner.WorkerResult workerResult = WorkerRunner.RunCore(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BQn(), 10, default(CancellationToken), dieWithApp: false, null, delegate
		{
			throw new Exception(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fBS());
		});
		WorkerRunner.WorkerResult workerResult2 = WorkerRunner.RunCore(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BQn(), 10, default(CancellationToken), dieWithApp: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BQn(), (ProcessStartInfo _) => (Process?)null);
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CDo(), workerResult.Failure.IsFailure && workerResult2.Failure.IsFailure);
		using (CancellationTokenSource cancellationTokenSource = new CancellationTokenSource())
		{
			cancellationTokenSource.Cancel();
			int starts = 0;
			WorkerRunner.WorkerResult workerResult3 = WorkerRunner.RunCore(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BQn(), 10, cancellationTokenSource.Token, dieWithApp: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BQn(), delegate
			{
				starts++;
				return (Process?)null;
			});
			Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CDP(), starts == 0 && workerResult3.Failure.IsCancelled && !workerResult3.TimedOut);
			string[] array2 = new string[9]
			{
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CDp(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CDQ(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CDq(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CDR(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CDr(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CDS(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CDs(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CDT()
			};
			foreach (string text9 in array2)
			{
				Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CDt() + text9, GpuTuneService.ParseBench(Raw(text9)).Failure.Kind == MeasurementFailureKind.InvalidOutput);
			}
			GpuTuneService.BenchRunResult benchRunResult2 = GpuTuneService.ParseBench(Raw(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CDU()));
			GpuTuneService.BenchRunResult result = GpuTuneService.ParseBench(Raw(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CDu()));
			GpuTuneService.BenchRunResult benchRunResult3 = GpuTuneService.ParseBench(Raw(null, -1));
			GpuTuneService.BenchRunResult benchRunResult4 = GpuTuneService.ParseBench(Raw(null, -1, timeout: true));
			Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CDV(), benchRunResult2.Score == 123.5 && benchRunResult2.Hash == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CDv() && !benchRunResult2.Failure.Present);
			Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CDW(), result.Score == 0.0 && !result.Failure.Present);
			GpuTuneService.BenchRunResult benchRunResult5 = GpuTuneService.ParseBench(Raw(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CDw()));
			Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CDX(), benchRunResult5.Score == 0.0 && benchRunResult5.Hash == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZx() && !benchRunResult5.Failure.Present);
			GpuTuneService.BenchRunResult result2 = GpuTuneService.ParseBench(Raw(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CDx()));
			Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CDY(), result2.Score == 0.0 && result2.Hash == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZx() && !result2.Failure.Present && !GpuTuneService.CountsAsHang(result2, cancelled: false));
			Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CDy(), benchRunResult3.Score == 0.0 && !benchRunResult3.Failure.Present && !benchRunResult3.TimedOut && benchRunResult3.WorkerExitCode.GetValueOrDefault() == -1);
			Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CDZ(), benchRunResult4.TimedOut && !benchRunResult4.Failure.Present);
			array2 = new string[5]
			{
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CDz(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CdA(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cda(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CdB()
			};
			foreach (string text10 in array2)
			{
				Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cdb() + text10, GpuTuneService.ParseVram(Raw(text10)).Failure.IsFailure);
			}
			GpuTuneService.VramRunResult vramRunResult = GpuTuneService.ParseVram(Raw(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CdC()));
			Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cdc(), vramRunResult.Ok && vramRunResult.Errors == 3 && vramRunResult.Gbps == 400.0 && !vramRunResult.Failure.Present);
			Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CdD(), !GpuTuneService.ParseVram(Raw(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cdd())).Failure.Present);
			int calls = 0;
			(GpuTuneService.BenchRunResult, GpuTuneService.LoadStats) tuple = GpuTuneService.SelectBench(7, sampled: false, delegate
			{
				throw new Exception(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fBs());
			}, delegate
			{
				calls++;
				return new GpuTuneService.BenchRunResult(100 + calls, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EKz() + calls, TimedOut: false, default(MeasurementFailure));
			});
			Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CdE(), calls == 1 && tuple.Item1.Score == 101.0 && tuple.Item1.Hash == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cde());
			MeasurementFailure failed = new MeasurementFailure(MeasurementFailureKind.LaunchFailed, 740, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CdF());
			int fallbackReads = 0;
			BenchObserved benchObserved = GpuTuneService.ToObserved(new GpuTuneService.BenchRunResult(0.0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), TimedOut: false, failed), GpuTuneService.LoadStats.Empty, sampled: true, delegate
			{
				fallbackReads++;
				return 999f;
			}, delegate
			{
				fallbackReads++;
				return 90f;
			});
			Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cdf(), fallbackReads == 0 && !benchObserved.Died && benchObserved.Failure == failed);
			MeasurementFailureKind[] array3 = new MeasurementFailureKind[4]
			{
				MeasurementFailureKind.LaunchFailed,
				MeasurementFailureKind.InvalidOutput,
				MeasurementFailureKind.BackendUnavailable,
				MeasurementFailureKind.Cancelled
			};
			for (int j = 0; j < array3.Length; j++)
			{
				MeasurementFailureKind measurementFailureKind = array3[j];
				array2 = new string[5]
				{
					_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CdG(),
					_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cdg(),
					_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ByW(),
					_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.vD(),
					_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.SI()
				};
				foreach (string text11 in array2)
				{
					FixturePort fixturePort = new FixturePort(text11, new MeasurementFailure(measurementFailureKind, (measurementFailureKind == MeasurementFailureKind.LaunchFailed) ? 740 : 0));
					TuneCtx tuneCtx = new TuneCtx();
					TuneOutcome tuneOutcome = TunePump.Drive(tuneCtx, Plan(text11), new LiveCardSink(fixturePort));
					Check(measurementFailureKind.ToString() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET() + text11 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CdH(), !tuneOutcome.Finished && tuneOutcome.Reason == (AbortReason)((measurementFailureKind == MeasurementFailureKind.Cancelled) ? 1 : 7) && tuneOutcome.Failure.Kind == measurementFailureKind && fixturePort.Restores == 1 && fixturePort.Recoveries == 0 && tuneCtx.BenchTimeouts == 0 && !tuneOutcome.Trace.Any((string t) => t.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fBT()) || t.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eSW()) || t.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fBt())));
				}
			}
			FixturePort fixturePort2 = new FixturePort(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CdG(), default(MeasurementFailure));
			TuneOutcome tuneOutcome2 = TunePump.Drive(new TuneCtx(), Plan(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CdG()), new LiveCardSink(fixturePort2));
			Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cdh(), fixturePort2.Recoveries == 1 && fixturePort2.Restores == 1 && tuneOutcome2.Finished);
			Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CdI(), !GpuTuneService.CountsAsHang(new GpuTuneService.BenchRunResult(0.0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), TimedOut: false, failed), cancelled: false));
			Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cdi(), !GpuTuneService.CountsAsHang(new GpuTuneService.BenchRunResult(0.0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), TimedOut: false, new MeasurementFailure(MeasurementFailureKind.Cancelled)), cancelled: false));
			Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CdJ(), GpuTuneService.CountsAsHang(result, cancelled: false));
			Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cdj(), !GpuTuneService.CountsAsHang(new GpuTuneService.BenchRunResult(0.0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZx(), TimedOut: false, default(MeasurementFailure)), cancelled: false));
			Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CdK(), !GpuTuneService.CountsAsMemHang(new GpuTuneService.VramRunResult(0.0, -1L, Ok: false, TimedOut: false, failed), cancelled: false));
			Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cdk(), GpuTuneService.CountsAsMemHang(new GpuTuneService.VramRunResult(0.0, -1L, Ok: false, TimedOut: false, default(MeasurementFailure)), cancelled: false));
			FixturePort fixturePort3 = new FixturePort(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CdG(), failed, 1);
			TuneCtx tuneCtx2 = new TuneCtx();
			TuneOutcome tuneOutcome3 = TunePump.Drive(tuneCtx2, AfterGoodPlan(), new LiveCardSink(fixturePort3));
			Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CdL(), !tuneOutcome3.Finished && tuneOutcome3.Reason == AbortReason.MeasurementUnavailable && fixturePort3.Recoveries == 0 && fixturePort3.Restores == 1 && tuneCtx2.BenchTimeouts == 0 && tuneOutcome3.Observations.Any((string o) => o.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fBU())) && !tuneOutcome3.Trace.Any((string t) => t.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fBT())));
			array2 = new string[2]
			{
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.vD(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.SI()
			};
			foreach (string text12 in array2)
			{
				FixturePort fixturePort4 = new FixturePort(text12, default(MeasurementFailure), 0, null, timedOut: true);
				TuneCtx tuneCtx3 = new TuneCtx();
				TuneOutcome tuneOutcome4 = TunePump.Drive(tuneCtx3, TwoGatePlan(text12), new LiveCardSink(fixturePort4));
				if (text12 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.SI())
				{
					Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cdl(), !tuneOutcome4.Finished && tuneOutcome4.Reason == AbortReason.MeasurementUnavailable && tuneCtx3.BenchTimeouts == 0 && fixturePort4.Recoveries == 1 && fixturePort4.Restores == 1);
				}
				else
				{
					Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CdM() + text12 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cdm(), !tuneOutcome4.Finished && tuneOutcome4.Reason == AbortReason.BenchTimedOut && tuneCtx3.BenchTimeouts == 2 && fixturePort4.Recoveries == 1 && fixturePort4.Restores == 1);
				}
			}
			bool[] array4 = new bool[2] { true, false };
			for (int j = 0; j < array4.Length; j++)
			{
				bool failGain = array4[j];
				TuneCtx memCtx = new TuneCtx();
				int memKhz = 0;
				int warmups = 0;
				int gainCalls = 0;
				NvGpuPort port = GpuTuneService.NewMemPort(isAmd: true, null, delegate
				{
					throw new Exception(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fBu());
				}, () => AbortReason.None, delegate
				{
					if (memCtx.Vram.HasValue)
					{
						gainCalls++;
						if (failGain)
						{
							long errors = -1L;
							MeasurementFailure failure = failed;
							return new MemObserved(0.0, errors, Ok: false, null, TimedOut: false, MemThrottled: false, failure);
						}
					}
					return new MemObserved(220.0 * (1.0 + (double)memKhz / 1000.0 * 0.0002), 0L, Ok: true);
				}, delegate(int k)
				{
					memKhz = k;
					return true;
				}, () => (Ok: true, DeltaKhz: memKhz), delegate
				{
					warmups++;
				}, 2000, 2000);
				TuneOutcome tuneOutcome5 = TunePump.Drive(memCtx, GpuTuneService.MemRun(memCtx, new VramPhase.Setup(50000, 150000, 50000), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BwZ(), null), new LiveCardSink(port));
				string text13 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CdN() + failGain;
				VramPhase.Outcome? vram = memCtx.Vram;
				int num;
				if (vram.HasValue)
				{
					VramPhase.Outcome valueOrDefault = vram.GetValueOrDefault();
					if (valueOrDefault.LastCleanKhz == 150000 && valueOrDefault.StepsTested == 3)
					{
						num = ((gainCalls > 0) ? 1 : 0);
						goto IL_0e10;
					}
				}
				num = 0;
				goto IL_0e10;
				IL_0e10:
				Check(text13, (byte)num != 0);
				Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cdn() + failGain, GpuTuneService.HasUsableMemOutcome(memCtx, tuneOutcome5) == !failGain && ((!failGain) ? (tuneOutcome5.Reason == AbortReason.None) : (tuneOutcome5.Reason == AbortReason.MeasurementUnavailable && warmups == 0)));
				Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CdO() + failGain, memKhz == 0);
				AgentSettings settings = new AgentSettings
				{
					GpuTuneOffsetKhz = 120000,
					GpuTuneMemOffsetKhz = 90000,
					GpuTuneMemProfile = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BwZ(),
					GpuTuneCoreFatalKhz = 450000,
					GpuTuneCoreAnchorKhz = 360000,
					GpuTuneMemFatalKhz = 500000
				};
				Dictionary<string, object> dictionary = AgentSettingsProjection.CaptureRunResults(settings, mem: true);
				AgentSettingsProjection.ClearRunResults(settings, mem: true);
				if (!failGain)
				{
					AgentSettingsProjection.RestoreRunResults(settings, new Dictionary<string, object> { [_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cdo()] = 127000 });
				}
				GpuTuneService.CompleteRunProfile(settings, dictionary, GpuTuneService.HasUsableMemOutcome(memCtx, tuneOutcome5));
				Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CdP() + failGain, settings.GpuTuneMemOffsetKhz == (failGain ? 90000 : 127000) && settings.GpuTuneOffsetKhz == 120000 && settings.GpuTuneCoreFatalKhz == 450000 && settings.GpuTuneCoreAnchorKhz == 360000 && settings.GpuTuneMemFatalKhz == 500000);
				if (failGain)
				{
					Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cdp(), dictionary.All((KeyValuePair<string, object> pair) => object.Equals(pair.Value, typeof(AgentSettings).GetProperty(pair.Key).GetValue(settings))));
				}
			}
			array4 = new bool[2] { true, false };
			for (int j = 0; j < array4.Length; j++)
			{
				bool failRestore = array4[j];
				(TuneOutcome, TuneCtx, int) tuple2 = RunSuccessfulMemCleanupFixture(delegate
				{
					if (failRestore)
					{
						throw new AmdIoUnavailableException(new MeasurementFailure(MeasurementFailureKind.BackendUnavailable));
					}
				});
				TuneOutcome tuneOutcome6 = GpuTuneService.WithNativeCleanupFailure(tuple2.Item1, failRestore ? new MeasurementFailure(MeasurementFailureKind.BackendUnavailable) : default(MeasurementFailure));
				Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CdQ() + failRestore, tuple2.Item1.Finished && tuple2.Item2.Vram.HasValue && tuple2.Item3 == 1);
				Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cdq() + failRestore, GpuTuneService.HasUsableMemOutcome(tuple2.Item2, tuneOutcome6) == !failRestore && tuneOutcome6.Finished == !failRestore && tuple2.Item2.BenchTimeouts == 0 && !tuneOutcome6.Trace.Any((string t) => t.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fBT())));
				AgentSettings agentSettings = new AgentSettings
				{
					GpuTuneMemOffsetKhz = 127000,
					GpuTuneMemValidatedMin = 45
				};
				Dictionary<string, object> snapshot = AgentSettingsProjection.CaptureRunResults(agentSettings, mem: true);
				AgentSettingsProjection.ClearRunResults(agentSettings, mem: true);
				GpuTuneService.CompleteRunProfile(agentSettings, snapshot, tuneOutcome6.Finished);
				Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CdR() + failRestore, agentSettings.GpuTuneMemOffsetKhz == (failRestore ? 127000 : 0));
			}
			PublicFinalizationControls(Check);
			AgentSettings agentSettings2 = new AgentSettings
			{
				GpuTuneOffsetKhz = 120000,
				GpuTuneMemOffsetKhz = 90000,
				GpuTuneCoreFatalKhz = 450000
			};
			Dictionary<string, object> snapshot2 = AgentSettingsProjection.CaptureRunResults(agentSettings2, mem: false);
			AgentSettingsProjection.ClearRunResults(agentSettings2, mem: false);
			GpuTuneService.CompleteRunProfile(agentSettings2, snapshot2, producedResult: false);
			Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cdr(), agentSettings2.GpuTuneOffsetKhz == 120000 && agentSettings2.GpuTuneMemOffsetKhz == 90000 && agentSettings2.GpuTuneCoreFatalKhz == 450000);
			array4 = new bool[2] { true, false };
			for (int j = 0; j < array4.Length; j++)
			{
				bool failedGraphics = array4[j];
				List<string> events = new List<string>();
				int restored = 0;
				WorkerRunner.WorkerResult unavailable = new WorkerRunner.WorkerResult(null, TimedOut: false, Cancelled: false, -1, failed);
				FanScanLoadSession fanScanLoadSession = new FanScanLoadSession(default(CancellationToken), (CancellationToken t) => failedGraphics ? Task.FromResult(unavailable) : WaitSibling(t), (CancellationToken t) => failedGraphics ? WaitSibling(t) : Task.FromResult(unavailable), delegate
				{
					restored++;
					events.Add(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cdt());
					return Task.CompletedTask;
				});
				Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CdS() + failedGraphics, fanScanLoadSession.StartupFailure == failed);
				Task<WorkerRunner.WorkerResult> task = (failedGraphics ? fanScanLoadSession.Memory : fanScanLoadSession.Graphics);
				Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cds() + failedGraphics, !task.IsCompleted);
				fanScanLoadSession.DisposeAsync().AsTask().GetAwaiter()
					.GetResult();
				fanScanLoadSession.DisposeAsync().AsTask().GetAwaiter()
					.GetResult();
				Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CdT() + failedGraphics, task.IsCompletedSuccessfully && task.Result.Cancelled && restored == 1 && events.SequenceEqual(new string[2]
				{
					_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BIJ(),
					_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cdt()
				}));
				Task<WorkerRunner.WorkerResult> WaitSibling(CancellationToken token)
				{
					TaskCompletionSource<WorkerRunner.WorkerResult> done = new TaskCompletionSource<WorkerRunner.WorkerResult>(TaskCreationOptions.RunContinuationsAsynchronously);
					token.Register(delegate
					{
						events.Add(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BIJ());
						done.TrySetResult(new WorkerRunner.WorkerResult(null, TimedOut: false, Cancelled: true, -1, new MeasurementFailure(MeasurementFailureKind.Cancelled)));
					});
					return done.Task;
				}
			}
			string path = Path.Combine(Path.GetTempPath(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CdU() + Guid.NewGuid().ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Co()) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cdu());
			try
			{
				using (RunJournal journal = RunJournal.OpenAtPath(path))
				{
					new JournallingPort(new FixturePort(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CdG(), failed), journal).Bench(1, sampled: false);
				}
				BenchObserved benchObserved2 = JournalPort.FromLines(File.ReadAllLines(path)).Bench(1, sampled: false);
				Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CdV(), benchObserved2.Failure.Kind == failed.Kind && benchObserved2.Failure.NativeCode == 740 && benchObserved2.Failure.Detail == failed.Detail && !benchObserved2.Died);
				using (RunJournal journal2 = RunJournal.OpenAtPath(path))
				{
					JournallingPort journallingPort = new JournallingPort(new FixturePort(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cdg(), failed), journal2);
					journallingPort.Write(LeverSet.Stock);
					journallingPort.MemBench(1);
				}
				JournalPort journalPort = JournalPort.FromLines(File.ReadAllLines(path));
				journalPort.Write(LeverSet.Stock);
				MemObserved memObserved = journalPort.MemBench(1);
				Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cdv(), memObserved.Failure.Kind == failed.Kind && memObserved.Failure.NativeCode == 740);
				using (RunJournal journal3 = RunJournal.OpenAtPath(path))
				{
					new JournallingPort(new FixturePort(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cdg(), failed), journal3).MemBench(1);
				}
				Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CdW(), JournalPort.FromLines(File.ReadAllLines(path)).MemBench(1).Failure.Kind == MeasurementFailureKind.InvalidOutput);
				using (RunJournal journal4 = RunJournal.OpenAtPath(path))
				{
					new JournallingPort(new FixturePort(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CdG(), default(MeasurementFailure), 0, -42), journal4).Bench(1, sampled: false);
				}
				BenchObserved benchObserved3 = JournalPort.FromLines(File.ReadAllLines(path)).Bench(1, sampled: false);
				Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cdw(), benchObserved3.WorkerExitCode.GetValueOrDefault() == -42 && !benchObserved3.Failure.Present && benchObserved3.Died);
			}
			finally
			{
				try
				{
					File.Delete(path);
				}
				catch
				{
				}
			}
			Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CdX(), GpuTuneService.MeasurementStopText(failed).Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cdx()));
			Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CdY(), GpuTuneService.MemUserLineFor(null, 0, failed).Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cdx()));
			Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cdy(), GpuTuneService.MemValidateStopUserLine(null, null, cancelled: false, failed)?.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cdx()) ?? false);
			Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CdZ(), GpuTuneService.MemValidateStopUserLine(null, null, cancelled: true, failed) == null);
			string code2 = UiLang.Code;
			try
			{
				Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cdz(), UiLang.Set(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.rN()) || UiLang.IsEn);
				string text14 = GpuTuneService.MemValidateStopUserLine(null, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CEA(), cancelled: false, new MeasurementFailure(MeasurementFailureKind.BackendUnavailable));
				Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CEa(), text14 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CEB());
				Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CEb(), UiLang.T(text14) != text14 && !UiLang.T(text14).Any((char c) => c >= '\u0600' && c <= 'ۿ'));
				array3 = new MeasurementFailureKind[4]
				{
					MeasurementFailureKind.LaunchFailed,
					MeasurementFailureKind.InvalidOutput,
					MeasurementFailureKind.BackendUnavailable,
					MeasurementFailureKind.Cancelled
				};
				for (int j = 0; j < array3.Length; j++)
				{
					MeasurementFailureKind measurementFailureKind2 = array3[j];
					string text15 = GpuTuneService.MeasurementStopText(new MeasurementFailure(measurementFailureKind2, (measurementFailureKind2 == MeasurementFailureKind.LaunchFailed) ? 740 : 0));
					string text16 = UiLang.T(text15);
					Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CEC() + measurementFailureKind2, text16 != text15 && !text16.Any((char c) => c >= '\u0600' && c <= 'ۿ'));
					UiLang.Set(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.rm());
					Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CEc() + measurementFailureKind2, UiLang.T(text15) == text15);
					UiLang.Set(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.rN());
				}
			}
			finally
			{
				UiLang.Set(code2);
			}
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(38, 2);
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CED());
			defaultInterpolatedStringHandler2.AppendFormatted(pass);
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BHZ());
			defaultInterpolatedStringHandler2.AppendFormatted(fail);
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BHz());
			Console.WriteLine(defaultInterpolatedStringHandler2.ToStringAndClear());
			return (fail != 0) ? 1 : 0;
		}
		void Check(string text8, bool flag)
		{
			if (flag)
			{
				pass++;
			}
			else
			{
				fail++;
				Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fBv() + text8);
			}
		}
		static WorkerRunner.WorkerResult Raw(string? output, int exit = 0, bool timeout = false)
		{
			return new WorkerRunner.WorkerResult(output, timeout, Cancelled: false, exit);
		}
	}

	private static void PublicFinalizationControls(Action<string, bool> check)
	{
		bool[] array = new bool[2] { true, false };
		for (int i = 0; i < array.Length; i++)
		{
			bool isAmd = array[i];
			string[] array2 = new string[3]
			{
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Biv(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ayl(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BiW()
			};
			foreach (string stage in array2)
			{
				MeasurementFailure reported = default(MeasurementFailure);
				int releaseCalls = 0;
				int resetCalls = 0;
				int recoveries = 0;
				MeasurementFailure result = GpuTuneService.FinalizeNativeRunAsync(isAmd, delegate
				{
					releaseCalls++;
					if (stage == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Biv())
					{
						reported = new MeasurementFailure(MeasurementFailureKind.BackendUnavailable);
					}
					return Task.CompletedTask;
				}, delegate
				{
					resetCalls++;
					if (stage == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ayl())
					{
						if (isAmd)
						{
							throw new AmdIoUnavailableException(new MeasurementFailure(MeasurementFailureKind.BackendUnavailable));
						}
						throw new GpuTuneService.MeasurementUnavailableException(new MeasurementFailure(MeasurementFailureKind.BackendUnavailable));
					}
					return Task.CompletedTask;
				}, default(MeasurementFailure), () => reported, delegate
				{
					recoveries++;
					reported = default(MeasurementFailure);
					return Task.FromResult(result: true);
				}).GetAwaiter().GetResult();
				bool flag = stage != _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BiW();
				check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CEd() + isAmd + stage, result.Present == flag && reported.Present == (!isAmd && stage == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Biv()) && recoveries == ((isAmd && flag) ? 1 : 0));
				check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CEE() + isAmd + stage, releaseCalls == 1 && resetCalls == ((!isAmd || !(stage == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Biv())) ? 1 : 0));
				AgentSettings agentSettings = new AgentSettings
				{
					GpuTuneMemOffsetKhz = 90000,
					GpuTuneMemValidatedMin = 45
				};
				Dictionary<string, object> snapshot = AgentSettingsProjection.CaptureRunResults(agentSettings, mem: true);
				AgentSettingsProjection.RestoreRunResults(agentSettings, new Dictionary<string, object> { [_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cdo()] = 127000 });
				bool producedResult = GpuTuneService.PublicRunProducedResult(measuredResult: true, result);
				GpuTuneService.CompleteRunProfile(agentSettings, snapshot, producedResult);
				int? num = GpuTuneService.PublicRunResult((int?)127000, result);
				check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CEe() + isAmd + stage, num == (flag ? null : new int?(127000)) && agentSettings.GpuTuneMemOffsetKhz == (flag ? 90000 : 127000));
				GpuTuneService.CommitMemValidatedMinutes(agentSettings, 1, isAmd: false, delegate
				{
				});
				check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CEF() + isAmd + stage, GpuTuneService.PublicRunResult((bool?)true, result) == (flag ? null : new bool?(true)) && agentSettings.GpuTuneMemValidatedMin == 46);
			}
		}
		MeasurementFailure measurementFailure = new MeasurementFailure(MeasurementFailureKind.BackendUnavailable, 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CEf());
		MeasurementFailure result2 = GpuTuneService.FinalizeNativeRunAsync(isAmd: false, () => Task.CompletedTask, () => Task.CompletedTask, measurementFailure, () => default(MeasurementFailure)).GetAwaiter().GetResult();
		check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CEG(), result2 == measurementFailure && !GpuTuneService.PublicRunProducedResult(measuredResult: true, result2) && !GpuTuneService.PublicRunResult((int?)127000, result2).HasValue);
		int defaultCalls = 0;
		MeasurementFailure result3 = GpuTuneService.FinalizeNativeRunAsync(isAmd: false, () => Task.CompletedTask, delegate
		{
			defaultCalls++;
			return Task.CompletedTask;
		}).GetAwaiter().GetResult();
		check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CEg(), !result3.Present && defaultCalls == 1);
		check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CEH(), GpuTuneService.PublicRunProducedResult(measuredResult: true, default(MeasurementFailure)) && GpuTuneService.PublicRunResult((int?)0, default(MeasurementFailure)) == 0);
	}

	internal static (TuneOutcome Outcome, TuneCtx Context, int RestoreCalls) RunSuccessfulMemCleanupFixture(Action finalReset)
	{
		TuneCtx ctx = new TuneCtx();
		int memKhz = 0;
		bool cleanup = false;
		int restores = 0;
		NvGpuPort port = GpuTuneService.NewMemPort(isAmd: true, null, delegate
		{
			throw new Exception(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fBV());
		}, () => AbortReason.None, (int _) => new MemObserved(220.0 * (1.0 + (double)memKhz / 1000.0 * 0.0002), 0L, Ok: true), delegate(int k)
		{
			if (cleanup)
			{
				restores++;
				finalReset();
			}
			memKhz = k;
			return true;
		}, () => (Ok: true, DeltaKhz: memKhz), delegate
		{
		}, 2000, 2000);
		return (Outcome: TunePump.Drive(ctx, Plan(), new LiveCardSink(port)), Context: ctx, RestoreCalls: restores);
		IEnumerable<TuneIntent> Plan()
		{
			foreach (TuneIntent item in GpuTuneService.MemRun(ctx, new VramPhase.Setup(50000, 150000, 50000), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BwZ(), null))
			{
				yield return item;
			}
			cleanup = true;
			yield return new TuneIntent.Finish(new ShippedOffsetKhz(0), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), 0, 0, LockUnverified: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ghu());
		}
	}

	private static IEnumerable<TuneIntent> Plan(string axis)
	{
		yield return (axis == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CdG()) ? new TuneIntent.Bench(1, Sampled: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BQn()) : ((axis == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cdg()) ? ((TuneIntent)new TuneIntent.MemBench(1)) : ((TuneIntent)new TuneIntent.HardGate(new LeverSet(0, 0, 0, 0, (axis == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.SI()) ? (-25) : 0, 0), 1.0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BQn())));
		yield return new TuneIntent.RememberFatal(100000, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fBx());
		yield return new TuneIntent.Finish(new ShippedOffsetKhz(0), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), 0, 0, LockUnverified: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BQn());
	}

	private static IEnumerable<TuneIntent> AfterGoodPlan()
	{
		yield return new TuneIntent.Bench(1, Sampled: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fBW());
		yield return new TuneIntent.Bench(1, Sampled: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fBw());
		yield return new TuneIntent.RememberFatal(100000, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fBX());
		yield return new TuneIntent.Finish(new ShippedOffsetKhz(0), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), 0, 0, LockUnverified: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fBX());
	}

	private static IEnumerable<TuneIntent> TwoGatePlan(string axis)
	{
		LeverSet levers = new LeverSet(0, 0, 0, 0, (axis == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.SI()) ? (-25) : 0, 0);
		yield return new TuneIntent.HardGate(levers, 1.0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fBY());
		yield return new TuneIntent.HardGate(levers, 1.0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fBy());
		yield return new TuneIntent.Finish(new ShippedOffsetKhz(0), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), 0, 0, LockUnverified: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fBZ());
	}
}
