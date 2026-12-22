using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using ONYX.App.Engine;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Testing;

internal sealed class HistoricalGateAuditSink : TunePump.ISink
{
	internal sealed record Identity(string? Requested, string Phase, int Seconds, bool Sampled, bool InitialUnwritten = false, int? InitialCoreKhz = null, int? InitialLockMhz = null)
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DPB());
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
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gLE());
			builder.Append((object?)Requested);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.erG());
			builder.Append((object?)Phase);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.erB());
			builder.Append(Seconds.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.esr());
			builder.Append(Sampled.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gLe());
			builder.Append(InitialUnwritten.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gLF());
			builder.Append(InitialCoreKhz.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gLf());
			builder.Append(InitialLockMhz.ToString());
			return true;
		}
	}

	private readonly JournalPort _port;

	private readonly LiveCardSink _ordinary;

	private readonly EngineTuning _tuning;

	private readonly List<Identity> _benches;

	private LeverSet _requested = LeverSet.Stock;

	private bool _requestKnown;

	private bool _beforeFirstWrite = true;

	private int _next;

	internal int GatesAudited { get; private set; }

	internal string? IdentityFailure { get; private set; }

	internal bool AllBenchesConsumed => _next == _benches.Count;

	private HistoricalGateAuditSink(JournalPort port, IReadOnlyList<string> lines, EngineTuning tuning)
	{
		if (!ReplayEvidenceContract.Read(lines).IsLegacyHeavyBurst)
		{
			throw new ArgumentException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gHz(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.KU());
		}
		if (port.OffsetKeyed)
		{
			throw new ArgumentException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ghA(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gha());
		}
		_port = port;
		_ordinary = new LiveCardSink(port, writesToRealSettings: false, null, tuning);
		_tuning = tuning;
		_benches = ReadIdentities(lines);
	}

	public AbortReason ShouldAbort()
	{
		return _port.ShouldAbort();
	}

	public void RestoreStock()
	{
		_requested = LeverSet.Stock;
		_requestKnown = true;
		_beforeFirstWrite = false;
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
		if (intent is TuneIntent.HardGate gate)
		{
			return HistoricalGate(gate);
		}
		if (intent is TuneIntent.Bench bench)
		{
			_port.Label(bench.Why);
			return new TuneObs.Bench(Read(bench.Why, bench.Seconds, bench.Sampled, burst: false));
		}
		if (intent is TuneIntent.SetLevers)
		{
			_beforeFirstWrite = false;
		}
		TuneObs tuneObs = _ordinary.Execute(intent);
		if (intent is TuneIntent.SetLevers setLevers && tuneObs is TuneObs.Levers { Seat: not LeverSeat.Refused, Failure: { Present: false } })
		{
			_requested = setLevers.Want;
			_requestKnown = true;
		}
		return tuneObs;
	}

	private TuneObs.Gate HistoricalGate(TuneIntent.HardGate gate)
	{
		string text = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dkB() + gate.Label;
		_port.Label(text);
		_beforeFirstWrite = false;
		LeverWrite leverWrite = _port.Write(gate.Levers);
		if (leverWrite.Failure.Present)
		{
			return new TuneObs.Gate(Ok: false, Died: false, LeverNotSeated: false, leverWrite.Why, default(BenchObserved), Stalled: false, leverWrite.Failure);
		}
		if (leverWrite.Seat == LeverSeat.Refused)
		{
			return new TuneObs.Gate(Ok: false, Died: false, LeverNotSeated: true, leverWrite.Why, default(BenchObserved));
		}
		_requested = gate.Levers;
		_requestKnown = true;
		BenchObserved benchObserved = Read(text, _tuning.Gate.SoakSeconds, sampled: true, burst: false);
		if (benchObserved.Failure.Present)
		{
			return new TuneObs.Gate(Ok: false, Died: false, LeverNotSeated: false, benchObserved.Failure.Key, benchObserved, Stalled: false, benchObserved.Failure);
		}
		if (benchObserved.Died)
		{
			string why = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ghB();
			BenchObserved soak = benchObserved;
			bool stalled = benchObserved.Hash == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZx();
			bool timedOut = benchObserved.TimedOut;
			return new TuneObs.Gate(Ok: false, Died: true, LeverNotSeated: false, why, soak, stalled, default(MeasurementFailure), timedOut);
		}
		if (gate.Golden.Length > 0 && benchObserved.Hash.Length > 0 && gate.Golden != benchObserved.Hash)
		{
			return new TuneObs.Gate(Ok: false, Died: false, LeverNotSeated: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ghb(), benchObserved);
		}
		if (benchObserved.Score < gate.FloorScore)
		{
			return new TuneObs.Gate(Ok: false, Died: false, LeverNotSeated: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ghC(), benchObserved);
		}
		for (int i = 0; i < _tuning.Gate.BurstRepeats; i++)
		{
			BenchObserved benchObserved2 = Read(text, _tuning.Gate.BurstSeconds, sampled: false, burst: true);
			if (benchObserved2.Failure.Present)
			{
				return new TuneObs.Gate(Ok: false, Died: false, LeverNotSeated: false, benchObserved2.Failure.Key, benchObserved, Stalled: false, benchObserved2.Failure);
			}
			if (benchObserved2.Died)
			{
				string why2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ghc();
				BenchObserved soak2 = benchObserved;
				bool stalled2 = benchObserved2.Hash == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZx();
				bool timedOut2 = benchObserved2.TimedOut;
				return new TuneObs.Gate(Ok: false, Died: true, LeverNotSeated: false, why2, soak2, stalled2, default(MeasurementFailure), timedOut2);
			}
			if (gate.Golden.Length > 0 && benchObserved2.Hash.Length > 0 && gate.Golden != benchObserved2.Hash)
			{
				return new TuneObs.Gate(Ok: false, Died: false, LeverNotSeated: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ghD(), benchObserved);
			}
		}
		GatesAudited++;
		return new TuneObs.Gate(Ok: true, Died: false, LeverNotSeated: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ghd(), benchObserved);
	}

	private BenchObserved Read(string phase, int seconds, bool sampled, bool burst)
	{
		if (_next >= _benches.Count || !Matches(_benches[_next], _requestKnown ? _requested.Brief() : null, phase, seconds, sampled, burst, _beforeFirstWrite))
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(59, 6);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ghE());
			defaultInterpolatedStringHandler.AppendFormatted(_next);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ghe());
			defaultInterpolatedStringHandler.AppendFormatted(_requested.Brief());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ghF());
			defaultInterpolatedStringHandler.AppendFormatted(phase);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ghf());
			defaultInterpolatedStringHandler.AppendFormatted(seconds);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CXW());
			defaultInterpolatedStringHandler.AppendFormatted(sampled);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cpv());
			defaultInterpolatedStringHandler.AppendFormatted(burst);
			string text = defaultInterpolatedStringHandler.ToStringAndClear();
			string text2;
			if (_next >= _benches.Count)
			{
				text2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ghG();
			}
			else
			{
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(11, 1);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ghg());
				defaultInterpolatedStringHandler.AppendFormatted(_benches[_next]);
				text2 = defaultInterpolatedStringHandler.ToStringAndClear();
			}
			IdentityFailure = text + text2;
			string hash = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
			bool sampled2 = sampled;
			MeasurementFailure failure = new MeasurementFailure(MeasurementFailureKind.InvalidOutput, 0, IdentityFailure);
			return new BenchObserved(0.0, hash, null, null, null, null, null, null, null, 0, TimedOut: false, sampled2, null, null, null, null, null, null, null, PinBroken: false, null, 0, null, failure);
		}
		_next++;
		if (!burst)
		{
			return _port.Bench(seconds, sampled);
		}
		return _port.Burst(seconds);
	}

	internal static bool Matches(Identity row, string? requested, string phase, int seconds, bool sampled, bool burst, bool initialUnwritten = false)
	{
		if (((requested != null && row.Requested == requested) || (requested == null && row.Requested == null && initialUnwritten && row.InitialUnwritten && phase == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fCE() && sampled && !burst && row.InitialCoreKhz == 0 && row.InitialLockMhz == 0)) && row.Seconds == seconds && row.Sampled == sampled)
		{
			if (!burst)
			{
				return row.Phase == phase;
			}
			if (!(row.Phase == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dNz() + phase))
			{
				return row.Phase == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ghH() + phase;
			}
			return true;
		}
		return false;
	}

	internal static void CheckIdentityControls(Action<string, bool, string> check)
	{
		Identity identity = new Identity(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ghh(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ghI(), 40, Sampled: true);
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ghi(), Matches(identity, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ghh(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ghI(), 40, sampled: true, burst: false));
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ghJ(), !Matches(identity, LeverSet.Stock.Brief(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ghI(), 40, sampled: true, burst: false));
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ghj(), !Matches(identity, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ghh(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ghK(), 40, sampled: true, burst: false));
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ghk(), !Matches(identity, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ghh(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ghI(), 60, sampled: true, burst: false));
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ghL(), !Matches(identity, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ghh(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ghI(), 40, sampled: false, burst: false));
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ghl(), !Matches(identity, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ghh(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ghI(), 40, sampled: true, burst: true));
		Identity row = identity with
		{
			Phase = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ghM(),
			Seconds = 12,
			Sampled = false
		};
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ghm(), Matches(row, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ghh(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ghI(), 12, sampled: false, burst: true));
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ghN(), !Matches(row, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ghh(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ghI(), 12, sampled: false, burst: false));
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ghn(), !Matches(row, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ghh(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ghK(), 12, sampled: false, burst: true));
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ghO(), !Matches(identity with
		{
			Requested = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gho()
		}, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ghh(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ghI(), 40, sampled: true, burst: false));
		Identity identity2 = new Identity(null, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fCE(), 10, Sampled: true, InitialUnwritten: true, 0, 0);
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ghP(), Matches(identity2, null, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fCE(), 10, sampled: true, burst: false, initialUnwritten: true));
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ghp(), !Matches(identity2, LeverSet.Stock.Brief(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fCE(), 10, sampled: true, burst: false, initialUnwritten: true));
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ghQ(), !Matches(identity2, null, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fCE(), 10, sampled: true, burst: false));
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ghq(), !Matches(identity2 with
		{
			InitialCoreKhz = null
		}, null, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fCE(), 10, sampled: true, burst: false, initialUnwritten: true));
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ghR(), !Matches(identity2 with
		{
			InitialCoreKhz = 30000
		}, null, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fCE(), 10, sampled: true, burst: false, initialUnwritten: true));
		void C(string key, bool result)
		{
			check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ght() + key, result, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ghU());
		}
	}

	private static List<Identity> ReadIdentities(IReadOnlyList<string> lines)
	{
		List<Identity> list = new List<Identity>();
		string requested = null;
		bool initialUnwritten = true;
		foreach (string line in lines)
		{
			using JsonDocument jsonDocument = JsonDocument.Parse(line);
			JsonElement rootElement = jsonDocument.RootElement;
			if (!rootElement.TryGetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CXq(), out var value))
			{
				continue;
			}
			if (value.GetString() == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.baq())
			{
				string text = rootElement.GetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cfc()).GetString() ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
				if (text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cdt())
				{
					requested = LeverSet.Stock.Brief();
					initialUnwritten = false;
				}
				else if (text.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CYN(), StringComparison.Ordinal) && text.EndsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cY(), StringComparison.Ordinal))
				{
					initialUnwritten = false;
					string text2 = rootElement.GetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cfD()).GetString() ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
					if (text2.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gdx(), StringComparison.Ordinal) || text2.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gdY(), StringComparison.Ordinal))
					{
						string text3 = text;
						requested = text3.Substring(7, text3.Length - 1 - 7);
					}
				}
			}
			else if (value.GetString() == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CdG())
			{
				list.Add(new Identity(requested, rootElement.GetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EKY()).GetString() ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), rootElement.GetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EKy()).GetInt32(), rootElement.GetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.byG()).GetBoolean(), initialUnwritten, (rootElement.TryGetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.byF(), out var value2) && value2.TryGetInt32(out var value3)) ? new int?(value3) : null, (rootElement.TryGetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CXX(), out var value4) && value4.TryGetInt32(out var value5)) ? new int?(value5) : null));
			}
		}
		return list;
	}

	internal static (EngineJournal.Verdict V, TuneCtx? Ctx, TuneOutcome Out, int Gates) Replay(IReadOnlyList<string> lines, AmdRun.Setup setup)
	{
		EngineJournal.Summary summary = EngineJournal.TryReadOutcome(lines);
		JournalPort journalPort = JournalPort.FromLines(lines);
		TuneCtx tuneCtx = new TuneCtx();
		HistoricalGateAuditSink historicalGateAuditSink = new HistoricalGateAuditSink(journalPort, lines, setup.Tuning ?? EngineTuning.Builtin);
		TuneOutcome tuneOutcome = TunePump.Drive(tuneCtx, AmdRun.Run(tuneCtx, setup, TuneEngine.Mutation.None), historicalGateAuditSink);
		EngineJournal.Summary summary2 = EngineJournal.Summary.Of(tuneCtx, tuneOutcome);
		if (journalPort.Divergences.Count > 0 || journalPort.RanOutOfTape > 0)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(57, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eQh());
			defaultInterpolatedStringHandler.AppendFormatted(journalPort.RanOutOfTape);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eQI());
			defaultInterpolatedStringHandler.AppendFormatted(journalPort.Divergences.Count);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eQi());
			return (V: new EngineJournal.Verdict(Agrees: false, defaultInterpolatedStringHandler.ToStringAndClear() + ((journalPort.Divergences.Count > 0) ? (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ti() + journalPort.Divergences[0]) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()), summary, summary2, journalPort), Ctx: null, Out: tuneOutcome, Gates: historicalGateAuditSink.GatesAudited);
		}
		if (historicalGateAuditSink.IdentityFailure != null || tuneOutcome.Failure.Present || (tuneOutcome.Finished && !historicalGateAuditSink.AllBenchesConsumed))
		{
			return (V: new EngineJournal.Verdict(Agrees: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ghr() + (historicalGateAuditSink.IdentityFailure ?? tuneOutcome.Failure.Key) + (historicalGateAuditSink.AllBenchesConsumed ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ghS()), summary, summary2, journalPort), Ctx: null, Out: tuneOutcome, Gates: historicalGateAuditSink.GatesAudited);
		}
		bool num = summary == summary2;
		return (V: new EngineJournal.Verdict(num, num ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ghT() : (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ghs() + summary?.DiffAgainst(summary2)), summary, summary2, journalPort), Ctx: tuneCtx.Amd.HasValue ? tuneCtx : null, Out: tuneOutcome, Gates: historicalGateAuditSink.GatesAudited);
	}
}
