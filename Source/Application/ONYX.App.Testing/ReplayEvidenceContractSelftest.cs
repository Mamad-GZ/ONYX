using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using ONYX.App.Engine;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Testing;

internal static class ReplayEvidenceContractSelftest
{
	private static string Step(string intent, string obs)
	{
		return JsonSerializer.Serialize(new
		{
			kind = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.baq(),
			intent = intent,
			obs = obs
		});
	}

	internal static void Run(Action<string, bool, string> check)
	{
		string text11 = Step(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ceT(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cet());
		Expect(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ceU(), ReplayEvidenceContract.Kind.LegacyHeavyBurst, new string[1] { text11 });
		Expect(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ceu(), ReplayEvidenceContract.Kind.LegacyHeavyBurst, new string[2]
		{
			text11,
			Step(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ceV(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cev())
		});
		Expect(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ceW(), ReplayEvidenceContract.Kind.Unknown, new string[1] { Step(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ceT(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cew()) });
		Expect(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ceX(), ReplayEvidenceContract.Kind.Unknown, new string[1] { Step(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ceT(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cet().Replace(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cex(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX())) });
		Expect(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ceY(), ReplayEvidenceContract.Kind.Unknown, new string[1] { Step(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ceT(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cet().Replace(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cey(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ceZ())) });
		Expect(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cez(), ReplayEvidenceContract.Kind.Unknown, new string[1] { Step(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cFA(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cet()) });
		string[] array = new string[4]
		{
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ke(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ne(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cFa()
		};
		foreach (string text12 in array)
		{
			Expect(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cFB() + text12, ReplayEvidenceContract.Kind.Unknown, new string[1] { Step(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ceT(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cet().Replace(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cFb(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cFC() + text12)) });
		}
		array = new string[5]
		{
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cFc(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cFD(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cFd(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cFE(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cFe()
		};
		foreach (string text13 in array)
		{
			Expect(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cFF() + text13, ReplayEvidenceContract.Kind.Unknown, new string[2] { text11, text13 });
		}
		array = new string[2]
		{
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cFf(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cFG()
		};
		foreach (string text14 in array)
		{
			Expect(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cFg(), ReplayEvidenceContract.Kind.Unknown, new string[2]
			{
				text11,
				JsonSerializer.Serialize(new
				{
					kind = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CdG(),
					why = text14 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cFH(),
					score = 1
				})
			});
		}
		array = new string[3]
		{
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cFh(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cFI(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cFi()
		};
		foreach (string text15 in array)
		{
			string text16 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cFJ() + text15;
			string[] array2 = new string[1];
			string intent = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ceT();
			string text17 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cFj();
			string text18 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG();
			string text19 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cet();
			array2[0] = Step(intent, text17 + text15 + text18 + text19.Substring(1, text19.Length - 1));
			Expect(text16, ReplayEvidenceContract.Kind.Unknown, array2);
		}
		Expect(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cFK(), ReplayEvidenceContract.Kind.CurrentDeclared, new string[2]
		{
			text11,
			Step(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ceV(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cFk())
		});
		Expect(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cFL(), ReplayEvidenceContract.Kind.Unknown, new string[2]
		{
			text11,
			Step(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ceV(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cFl())
		});
		Expect(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cFM(), ReplayEvidenceContract.Kind.Unknown, new string[2]
		{
			text11,
			Step(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ceV(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cFm())
		});
		Expect(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cFN(), ReplayEvidenceContract.Kind.Unknown, new string[2]
		{
			text11,
			Step(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ceV(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cFn())
		});
		array = new string[4]
		{
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ke(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ne(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cFO(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.apz()
		};
		foreach (string text20 in array)
		{
			Expect(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cFo() + text20, ReplayEvidenceContract.Kind.Invalid, new string[2]
			{
				text11,
				Step(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ceV(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cFP() + text20 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bAY())
			});
		}
		Expect(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cFp(), ReplayEvidenceContract.Kind.Invalid, new string[2]
		{
			text11,
			Step(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ceV(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cFj())
		});
		Expect(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cFQ(), ReplayEvidenceContract.Kind.Invalid, new string[2]
		{
			text11,
			Step(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ceV(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bah())
		});
		Expect(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cFq(), ReplayEvidenceContract.Kind.Invalid, new string[3]
		{
			text11,
			Step(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ceV(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cev()),
			Step(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ceV(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cev())
		});
		Expect(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cFR(), ReplayEvidenceContract.Kind.Invalid, new string[2] { text11, text11 });
		Expect(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cFr(), ReplayEvidenceContract.Kind.Invalid, new string[2]
		{
			text11,
			Step(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cFA(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cet())
		});
		Expect(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cFS(), ReplayEvidenceContract.Kind.Invalid, new string[2]
		{
			text11,
			Step(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ceV(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cFs())
		});
		Expect(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cFT(), ReplayEvidenceContract.Kind.Invalid, new string[1] { Step(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ceT(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cet().Replace(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cFb(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cFt())) });
		Expect(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cFU(), ReplayEvidenceContract.Kind.Invalid, new string[2]
		{
			text11,
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cFu()
		});
		Expect(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cFV(), ReplayEvidenceContract.Kind.Invalid, new string[2]
		{
			text11,
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cFv()
		});
		string[][] array3 = new string[4][]
		{
			new string[1] { Step(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ceT(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cFj()) },
			new string[1] { Step(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cFA(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cFj()) },
			new string[1] { Step(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ceV(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cFj()) },
			new string[1] { Step(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ceV(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cFk()) }
		};
		foreach (string[] lines in array3)
		{
			(EngineJournal.Verdict, TuneCtx, TuneOutcome, AmdRun.Setup?, NvRun.Setup?) tuple = EngineJournal.Replay(lines);
			check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cFW(), EngineJournal.IsEngineRun(lines) && !tuple.Item1.Agrees && !tuple.Item1.LegacyEvidenceGap && tuple.Item2 == null && (object)tuple.Item3 == null && tuple.Item1.Line.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bmI(), StringComparison.Ordinal), tuple.Item1.Line);
		}
		void Expect(string text10, ReplayEvidenceContract.Kind kind, string[] rows)
		{
			ReplayEvidenceContract.Evidence evidence = ReplayEvidenceContract.Read(rows);
			check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cfd() + text10, evidence.Kind == kind, evidence.Kind.ToString() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cz() + evidence.Why);
		}
	}

	internal static void CheckActualLegacy(IReadOnlyList<string> journal, Action<string, bool, string> check)
	{
		ReplayEvidenceContract.Evidence evidence = ReplayEvidenceContract.Read(journal);
		check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cFw(), evidence.IsLegacyHeavyBurst, evidence.Why);
		ReplayEvidenceContract.Evidence evidence2 = ReplayEvidenceContract.Read(journal.Concat(new string[1] { _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cFc() }).ToArray());
		check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cFX(), !evidence2.IsLegacyHeavyBurst, evidence2.Kind.ToString() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cz() + evidence2.Why);
		ReplayEvidenceContract.Evidence evidence3 = ReplayEvidenceContract.Read(journal.Concat(new string[1] { Step(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ceT(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cFj()) }).ToArray());
		check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cFx(), evidence3.Kind == ReplayEvidenceContract.Kind.Invalid, evidence3.Why);
		(EngineJournal.Verdict, TuneCtx, TuneOutcome, AmdRun.Setup?, NvRun.Setup?) tuple = EngineJournal.Replay(journal);
		string arg = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cFY();
		int num;
		if (tuple.Item1.LegacyEvidenceGap && !tuple.Item1.Agrees && tuple.Item2 == null)
		{
			TuneOutcome item = tuple.Item3;
			num = (((object)item != null && !item.Finished && item.Reason == AbortReason.MeasurementUnavailable && item.Failure.Kind == MeasurementFailureKind.CoverageUnavailable) ? 1 : 0);
		}
		else
		{
			num = 0;
		}
		check(arg, (byte)num != 0, tuple.Item1.Line);
		int num2 = EngineJournal.TryReadCaps(journal)?.ResultRow ?? 3;
		string[] array = WithCaps(journal, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cFy() + num2 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cFZ());
		(EngineJournal.Verdict, TuneCtx, TuneOutcome, AmdRun.Setup?, NvRun.Setup?) tuple2 = EngineJournal.Replay(array);
		string arg2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cFz();
		int num3;
		if (!tuple2.Item1.LegacyEvidenceGap && !tuple2.Item1.Agrees && tuple2.Item2 == null)
		{
			TuneOutcome item2 = tuple2.Item3;
			if ((object)item2 != null && !item2.Finished && item2.Reason == AbortReason.MeasurementUnavailable && item2.Failure.Kind == MeasurementFailureKind.CoverageUnavailable)
			{
				MeasurementFailure failure = tuple2.Item3.Failure;
				MeasurementFailure? obj = tuple.Item3?.Failure;
				num3 = ((failure == obj) ? 1 : 0);
				goto IL_0241;
			}
		}
		num3 = 0;
		goto IL_0241;
		IL_0241:
		check(arg2, (byte)num3 != 0, tuple2.Item1.Line);
		string[] lines = WithObservation(array, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ceT(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cFj());
		(EngineJournal.Verdict, TuneCtx, TuneOutcome, AmdRun.Setup?, NvRun.Setup?) tuple3 = EngineJournal.Replay(lines);
		check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cfA(), EngineJournal.IsEngineRun(lines) && !tuple3.Item1.LegacyEvidenceGap && !tuple3.Item1.Agrees && tuple3.Item2 == null && (object)tuple3.Item3 == null && tuple3.Item1.Line.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bmI(), StringComparison.Ordinal), tuple3.Item1.Line);
		string[] array2 = new string[4]
		{
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cFy() + num2 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cfa(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cFy() + num2 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cfB(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cFy() + num2 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cfb(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cFj()
		};
		foreach (string text in array2)
		{
			(EngineJournal.Verdict, TuneCtx, TuneOutcome, AmdRun.Setup?, NvRun.Setup?) tuple4 = EngineJournal.Replay(WithCaps(journal, text));
			check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cfC() + text, EngineJournal.IsEngineRun(WithCaps(journal, text)) && !tuple4.Item1.Agrees && !tuple4.Item1.LegacyEvidenceGap && tuple4.Item2 == null && (object)tuple4.Item3 == null && tuple4.Item1.Line.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bmI(), StringComparison.Ordinal), tuple4.Item1.Line);
		}
	}

	private static string[] WithCaps(IReadOnlyList<string> journal, string payload)
	{
		return WithObservation(journal, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ceV(), payload);
	}

	private static string[] WithObservation(IReadOnlyList<string> journal, string stepIntent, string payload)
	{
		string[] array = journal.ToArray();
		for (int i = 0; i < array.Length; i++)
		{
			using JsonDocument jsonDocument = JsonDocument.Parse(array[i]);
			JsonElement rootElement = jsonDocument.RootElement;
			if (!rootElement.TryGetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CXq(), out var value) || value.GetString() != _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.baq() || !rootElement.TryGetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cfc(), out var value2) || value2.GetString() != stepIntent)
			{
				continue;
			}
			Dictionary<string, JsonElement> dictionary = JsonSerializer.Deserialize<Dictionary<string, JsonElement>>(array[i]);
			dictionary[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cfD()] = JsonSerializer.SerializeToElement(payload);
			array[i] = JsonSerializer.Serialize(dictionary);
			return array;
		}
		return array.Concat(new string[1] { Step(stepIntent, payload) }).ToArray();
	}
}
