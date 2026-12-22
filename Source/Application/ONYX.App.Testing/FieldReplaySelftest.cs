using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using ONYX.App.Engine;
using ONYX.App.Models;
using ONYX.App.Services;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Testing;

internal static class FieldReplaySelftest
{
	private const int MinReplayed = 5;

	private const double OwnerPerfFloorPct = 90.0;

	private static readonly string[] HardRules = new string[11]
	{
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bnJ(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bnk(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bnM(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bnO(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bnp(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bnU(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bnv(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bnx(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bOA(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bOD(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bnf()
	};

	private static readonly string[] AdvisoryRules = new string[6]
	{
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bOC(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bns(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bnT(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bnu(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bnW(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bnw()
	};

	internal static int Run(string? dir)
	{
		if (dir == null)
		{
			dir = FindCorpus();
		}
		if (dir == null || !Directory.Exists(dir))
		{
			Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bmf());
			return 1;
		}
		int pass = 0;
		int fail = 0;
		ReplayEvidenceContractSelftest.Run(Chk);
		HistoricalGateAuditSink.CheckIdentityControls(Chk);
		Dictionary<string, (string, string)> dictionary = LoadAccepted(Path.Combine(dir, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bmG()));
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		int num4 = 0;
		int num5 = 0;
		int num6 = 0;
		int num7 = 0;
		int num8 = 0;
		int num9 = 0;
		int num10 = 0;
		int num11 = 0;
		int num12 = 0;
		int num13 = 0;
		int num14 = 0;
		int num15 = 0;
		bool flag = false;
		int num16 = 0;
		int num17 = 0;
		int num18 = 0;
		int num19 = 0;
		int num20 = 0;
		List<string> list = new List<string>();
		int violations = 0;
		Dictionary<string, int> dictionary2 = new Dictionary<string, int>(StringComparer.Ordinal);
		foreach (string item8 in HardRules.Concat(AdvisoryRules))
		{
			dictionary2[item8] = 0;
		}
		HashSet<string> hashSet = new HashSet<string>(StringComparer.Ordinal);
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler;
		foreach (string item9 in Directory.GetFiles(dir).OrderBy<string, string>((string x) => x, StringComparer.Ordinal))
		{
			if (item9.EndsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bmg(), StringComparison.OrdinalIgnoreCase) || item9.EndsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bmH(), StringComparison.OrdinalIgnoreCase))
			{
				continue;
			}
			List<string> lines;
			try
			{
				lines = ReadAll(item9).ToList();
			}
			catch (Exception ex)
			{
				Chk(Path.GetFileName(item9) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bmh(), ok: false, ex.GetType().Name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cz() + Trunc(ex.Message));
				continue;
			}
			int num21 = 0;
			foreach (IReadOnlyList<string> item10 in SplitJournals(lines))
			{
				num21++;
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 2);
				defaultInterpolatedStringHandler.AppendFormatted(Path.GetFileName(item9));
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fH());
				defaultInterpolatedStringHandler.AppendFormatted(num21);
				string text11 = defaultInterpolatedStringHandler.ToStringAndClear();
				try
				{
					if (!EngineJournal.IsEngineRun(item10))
					{
						continue;
					}
					string text12 = RunIdOf(item10);
					if (text12 != _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oj())
					{
						text11 = text12;
					}
					if (!hashSet.Add(text11))
					{
						continue;
					}
					(EngineJournal.Verdict V, TuneCtx? Ctx, TuneOutcome? Out, AmdRun.Setup? Amd, NvRun.Setup? Nv) tuple = EngineJournal.Replay(item10);
					EngineJournal.Verdict item = tuple.V;
					TuneCtx item2 = tuple.Ctx;
					TuneOutcome item3 = tuple.Out;
					AmdRun.Setup? item4 = tuple.Amd;
					NvRun.Setup? item5 = tuple.Nv;
					bool flag2 = false;
					if (item.Line.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bmI(), StringComparison.Ordinal))
					{
						Chk(text11 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bmi(), ok: false, item.Line);
						num8++;
						continue;
					}
					AmdRun.Setup valueOrDefault;
					string text13;
					int num22;
					JournalPort port;
					if (item.LegacyEvidenceGap && item4.HasValue)
					{
						valueOrDefault = item4.GetValueOrDefault();
						num13++;
						text13 = text11 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bmJ();
						if (item2 == null && !item.Agrees && (object)item3 != null && !item3.Finished && item3.Failure.Kind == MeasurementFailureKind.CoverageUnavailable)
						{
							port = item.Port;
							if (port != null && port.RanOutOfTape == 0)
							{
								num22 = ((item.Port.Divergences.Count == 0) ? 1 : 0);
								goto IL_0353;
							}
						}
						num22 = 0;
						goto IL_0353;
					}
					goto IL_0419;
					IL_0353:
					Chk(text13, (byte)num22 != 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bmj());
					Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bmK() + text11 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ti() + item.Line);
					if (!flag)
					{
						ReplayEvidenceContractSelftest.CheckActualLegacy(item10, Chk);
						flag = true;
					}
					(EngineJournal.Verdict, TuneCtx, TuneOutcome, int) tuple2 = HistoricalGateAuditSink.Replay(item10, valueOrDefault);
					item = tuple2.Item1;
					item2 = tuple2.Item2;
					item3 = tuple2.Item3;
					num15 += tuple2.Item4;
					flag2 = true;
					string text14 = text11 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bmk();
					port = item.Port;
					Chk(text14, port != null && port.LightsAssumed == 0 && port.BurstsAssumed == 0 && port.ReusedBenches == 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bmL());
					goto IL_0419;
					IL_0419:
					string text15 = ((!item4.HasValue) ? (item5.HasValue ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bml() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oj()) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BYR());
					string value = AppOf(item10);
					int num23 = item.Port?.RanOutOfTape ?? 0;
					int num24 = item.Port?.Divergences.Count ?? 0;
					string text16 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
					string text17;
					if (item.Interrupted)
					{
						text17 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bmM();
						num7++;
					}
					else if (item.Line.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bmm(), StringComparison.Ordinal))
					{
						if (item2 == null)
						{
							text17 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bmN();
							num2++;
							text16 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bmn();
						}
						else
						{
							text17 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BLL();
							num++;
						}
					}
					else if (item.Line.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bmO(), StringComparison.Ordinal))
					{
						text17 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bmO();
						num6++;
					}
					else if (item.Line.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bmo(), StringComparison.Ordinal))
					{
						if (num24 > 0)
						{
							string text18 = DivergenceFingerprint(item.Port.Divergences);
							(string, string) value3;
							if (dictionary.TryGetValue(text12, out var value2) && value2.Item1 == text18)
							{
								text17 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bmP();
								num4++;
								num12++;
								text16 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bmp() + text18 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cz() + value2.Item2;
								string[] array = item.Port.Divergences.ToArray();
								array[0] += _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bmQ();
								Chk(text11 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bmq(), DivergenceFingerprint(array) != value2.Item1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bmR());
							}
							else if (dictionary.TryGetValue(text12, out value3))
							{
								text17 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bmr();
								num5++;
								defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(98, 2);
								defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bmS());
								defaultInterpolatedStringHandler.AppendFormatted(value3.Item1);
								defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bms());
								defaultInterpolatedStringHandler.AppendFormatted(text18);
								defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bmT());
								text16 = defaultInterpolatedStringHandler.ToStringAndClear();
							}
							else
							{
								text17 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bmr();
								num5++;
								text16 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bmt() + text18;
							}
						}
						else if (num23 > 0)
						{
							text17 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bmP();
							num3++;
						}
						else
						{
							text17 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cy();
							num8++;
							Chk(text11 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bmU(), ok: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bmu());
						}
					}
					else
					{
						text17 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cy();
						num8++;
						if (item.Line.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bmV(), StringComparison.Ordinal))
						{
							Chk(text11 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bmv(), ok: false, item.Line);
						}
					}
					if (text17 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BLL() || text17 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bmN() || text17 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bmP() || text17 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bmr() || ((text17 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bmO()) ? true : false))
					{
						if (text15 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BYR())
						{
							num9++;
						}
						else if (text15 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bml())
						{
							num10++;
						}
					}
					defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(10, 6);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qk());
					defaultInterpolatedStringHandler.AppendFormatted(flag2 ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bmW() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
					defaultInterpolatedStringHandler.AppendFormatted<string>(text17, -16);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
					defaultInterpolatedStringHandler.AppendFormatted(text12);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
					defaultInterpolatedStringHandler.AppendFormatted<string>(text15, -3);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bmw());
					defaultInterpolatedStringHandler.AppendFormatted<string>(value, -7);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
					defaultInterpolatedStringHandler.AppendFormatted(Path.GetFileName(item9));
					string text19 = defaultInterpolatedStringHandler.ToStringAndClear();
					string text20 = ((text16.Length > 0) ? (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ti() + Trunc(text16)) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
					bool flag3 = ((text17 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BLL() || text17 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bmN()) ? true : false);
					Console.WriteLine(text19 + text20 + (flag3 ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX() : (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ti() + Trunc(item.Line))));
					if (num24 > 0)
					{
						Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bmX() + item.Port.Divergences[0]);
					}
					if ((object)item3 != null && item3.Failure.Present)
					{
						Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bmx() + item3.Failure.Key + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ti() + item3.Failure.Detail);
					}
					EngineJournal.Caps caps = EngineJournal.TryReadCaps(item10);
					(EngineJournal.ResultSummary? Row, int? Schema) tuple3 = EngineJournal.ReadResult(item10);
					EngineJournal.ResultSummary item6 = tuple3.Row;
					int? item7 = tuple3.Schema;
					bool flag4 = item.Recorded?.Finished ?? false;
					if ((object)caps == null)
					{
						num17++;
					}
					else
					{
						if (item7.HasValue)
						{
							int valueOrDefault2 = item7.GetValueOrDefault();
							if (valueOrDefault2 != caps.ResultRow)
							{
								string text21 = text11 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bmY();
								defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(46, 2);
								defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bmy());
								defaultInterpolatedStringHandler.AppendFormatted(caps.ResultRow);
								defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bmZ());
								defaultInterpolatedStringHandler.AppendFormatted(valueOrDefault2);
								Chk(text21, ok: false, defaultInterpolatedStringHandler.ToStringAndClear());
								goto IL_0a6d;
							}
						}
						if ((object)item6 == null)
						{
							if (item7.HasValue)
							{
								int valueOrDefault3 = item7.GetValueOrDefault();
								num18++;
								defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(35, 2);
								defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bmz());
								defaultInterpolatedStringHandler.AppendFormatted(valueOrDefault3);
								defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bNA());
								defaultInterpolatedStringHandler.AppendFormatted(3);
								defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bNa());
								text16 = defaultInterpolatedStringHandler.ToStringAndClear();
							}
							else if (!flag4)
							{
								num20++;
							}
							else
							{
								num19++;
								string text22 = text11 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bNB();
								defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(151, 2);
								defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bNb());
								defaultInterpolatedStringHandler.AppendFormatted(caps.ResultRow);
								defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bNC());
								defaultInterpolatedStringHandler.AppendFormatted(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bNc());
								defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bND());
								Chk(text22, ok: false, defaultInterpolatedStringHandler.ToStringAndClear());
							}
						}
					}
					goto IL_0a6d;
					IL_0a6d:
					if (item2 == null || (object)item3 == null || (!(text17 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BLL()) && !(text17 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bmO())))
					{
						continue;
					}
					if (item4.HasValue)
					{
						AmdRun.Setup valueOrDefault4 = item4.GetValueOrDefault();
						num11++;
						if (flag2)
						{
							num14++;
						}
						string key = (flag2 ? (text11 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bNd()) : text11);
						violations += Properties(key, item2, item3, valueOrDefault4, Chk, dictionary2, list);
						AmdResultAssembler.Inputs i = new AmdResultAssembler.Inputs(valueOrDefault4.Level, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bNE(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), valueOrDefault4.FanPinned, null, null);
						EngineJournal.ResultSummary resultSummary = EngineJournal.ResultSummary.Of(AmdResultAssembler.Assemble(item2, i, TuneEngine.Mutation.None).Result);
						HashSet<string> ignore = UnmeasuredAmd(item2);
						if ((object)item6 != null)
						{
							num16++;
							Chk(text11 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bNe(), item6.DiffAgainst(resultSummary, ignore) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bNF(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bNf() + item6.Brief() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bNG() + resultSummary.Brief() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ti() + item6.DiffAgainst(resultSummary, ignore));
						}
						Teeth(text11, resultSummary, ignore, dictionary2, Chk, ref violations);
					}
					else if (item5.HasValue)
					{
						NvRun.Setup valueOrDefault5 = item5.GetValueOrDefault();
						EngineJournal.ResultSummary resultSummary2 = EngineJournal.ResultSummary.Of(ResultAssembler.Assemble(item2, new ResultAssembler.Inputs(valueOrDefault5.Level, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bNE(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), valueOrDefault5.FanPinned, null, null), TuneEngine.Mutation.None).Result);
						HashSet<string> ignore2 = new HashSet<string>(EngineJournal.ResultSummary.VectorFields.Concat(EngineJournal.ResultSummary.LiveFields), StringComparer.Ordinal);
						if ((object)item6 != null)
						{
							num16++;
							Chk(text11 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bNe(), item6.DiffAgainst(resultSummary2, ignore2) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bNF(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bNf() + item6.Brief() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bNG() + resultSummary2.Brief() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ti() + item6.DiffAgainst(resultSummary2, ignore2));
						}
						Teeth(text11, resultSummary2, ignore2, dictionary2, Chk, ref violations);
					}
				}
				catch (Exception ex2)
				{
					Chk(text11 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bNg(), ok: false, ex2.GetType().Name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cz() + Trunc(ex2.Message));
				}
			}
		}
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(185, 12);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bNH());
		defaultInterpolatedStringHandler.AppendFormatted(num);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bNh());
		defaultInterpolatedStringHandler.AppendFormatted(num2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bNI());
		defaultInterpolatedStringHandler.AppendFormatted(num3);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bNh());
		defaultInterpolatedStringHandler.AppendFormatted(num4);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bNi());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bNJ());
		defaultInterpolatedStringHandler.AppendFormatted(num5);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bNj());
		defaultInterpolatedStringHandler.AppendFormatted(num6);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bNK());
		defaultInterpolatedStringHandler.AppendFormatted(num7);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bNk());
		defaultInterpolatedStringHandler.AppendFormatted(num8);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bNL());
		defaultInterpolatedStringHandler.AppendFormatted(num9);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bNl());
		defaultInterpolatedStringHandler.AppendFormatted(num10);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bNM());
		defaultInterpolatedStringHandler.AppendFormatted(num11);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bNm());
		defaultInterpolatedStringHandler.AppendFormatted(violations);
		Console.WriteLine(defaultInterpolatedStringHandler.ToStringAndClear());
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(136, 4);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bNN());
		defaultInterpolatedStringHandler.AppendFormatted(num11 - num14);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bNn());
		defaultInterpolatedStringHandler.AppendFormatted(num13);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bNO());
		defaultInterpolatedStringHandler.AppendFormatted(num14);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bNo());
		defaultInterpolatedStringHandler.AppendFormatted(num15);
		Console.WriteLine(defaultInterpolatedStringHandler.ToStringAndClear() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bNP());
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(155, 6);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bNp());
		defaultInterpolatedStringHandler.AppendFormatted(num16);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bNQ());
		defaultInterpolatedStringHandler.AppendFormatted(num17);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bNq());
		defaultInterpolatedStringHandler.AppendFormatted(num18);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bNR());
		defaultInterpolatedStringHandler.AppendFormatted(num19);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bNr());
		defaultInterpolatedStringHandler.AppendFormatted(num20);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bNS());
		defaultInterpolatedStringHandler.AppendFormatted(num12);
		Console.WriteLine(defaultInterpolatedStringHandler.ToStringAndClear() + ((num16 == 0) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bNs() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()));
		if (list.Count > 0)
		{
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(123, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bNT());
			defaultInterpolatedStringHandler.AppendFormatted(90.0);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bNt());
			defaultInterpolatedStringHandler.AppendFormatted(list.Count);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bNU());
			Console.WriteLine(defaultInterpolatedStringHandler.ToStringAndClear() + string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.asa(), list));
		}
		Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bNu() + string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.asa(), dictionary2.Select(delegate(KeyValuePair<string, int> kv)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(1, 2);
			defaultInterpolatedStringHandler2.AppendFormatted(kv.Key);
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cz());
			defaultInterpolatedStringHandler2.AppendFormatted(kv.Value);
			return defaultInterpolatedStringHandler2.ToStringAndClear() + ((AdvisoryRules.Contains(kv.Key) && kv.Value == 0) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fau() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		})));
		int num25 = num + num2 + num3 + num4 + num5 + num6;
		string text23 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bNV();
		bool ok2 = num25 >= 5;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(75, 2);
		defaultInterpolatedStringHandler.AppendFormatted(num25);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bNv());
		defaultInterpolatedStringHandler.AppendFormatted(5);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bNW());
		Chk(text23, ok2, defaultInterpolatedStringHandler.ToStringAndClear());
		string text24 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bNw();
		bool ok3 = num9 >= 1 && num10 >= 1;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(10, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bNX());
		defaultInterpolatedStringHandler.AppendFormatted(num9);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bNl());
		defaultInterpolatedStringHandler.AppendFormatted(num10);
		Chk(text24, ok3, defaultInterpolatedStringHandler.ToStringAndClear());
		string text25 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bNx();
		bool ok4 = num >= 1;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(6, 1);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bNY());
		defaultInterpolatedStringHandler.AppendFormatted(num);
		Chk(text25, ok4, defaultInterpolatedStringHandler.ToStringAndClear());
		string text26 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bNy();
		bool ok5 = num11 >= 1;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(87, 2);
		defaultInterpolatedStringHandler.AppendFormatted(num11);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EV());
		defaultInterpolatedStringHandler.AppendFormatted(num14);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bNZ());
		Chk(text26, ok5, defaultInterpolatedStringHandler.ToStringAndClear());
		string[] hardRules = HardRules;
		foreach (string text27 in hardRules)
		{
			Chk(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bNz() + text27 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bnA(), dictionary2[text27] >= 1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bna());
		}
		string text28 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bnB();
		bool ok6 = num5 == 0;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(136, 1);
		defaultInterpolatedStringHandler.AppendFormatted(num5);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bnb());
		Chk(text28, ok6, defaultInterpolatedStringHandler.ToStringAndClear());
		string text29 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bnC();
		bool ok7 = num6 == 0;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(28, 1);
		defaultInterpolatedStringHandler.AppendFormatted(num6);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bnc());
		Chk(text29, ok7, defaultInterpolatedStringHandler.ToStringAndClear());
		string value4;
		if (fail != 0)
		{
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(41, 3);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bnD());
			defaultInterpolatedStringHandler.AppendFormatted(fail);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BJV());
			defaultInterpolatedStringHandler.AppendFormatted(pass);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bnd());
			defaultInterpolatedStringHandler.AppendFormatted(num25);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bnE());
			value4 = defaultInterpolatedStringHandler.ToStringAndClear();
		}
		else
		{
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(47, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bne());
			defaultInterpolatedStringHandler.AppendFormatted(pass);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BNz());
			defaultInterpolatedStringHandler.AppendFormatted(num25);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bnF());
			value4 = defaultInterpolatedStringHandler.ToStringAndClear();
		}
		Console.WriteLine(value4);
		return (fail != 0) ? 1 : 0;
		void Chk(string text10, bool ok, string detail)
		{
			if (ok)
			{
				pass++;
			}
			else
			{
				fail++;
				Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BtF() + text10 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cz() + detail);
			}
		}
	}

	private static void P(Dictionary<string, int> evaluated, Action<string, bool, string> chk, string key, string name, bool ok, string detail, ref int violations)
	{
		evaluated[name] = ((!evaluated.TryGetValue(name, out var value)) ? 1 : (value + 1));
		if (!ok)
		{
			violations++;
		}
		chk(key + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL() + name, ok, detail);
	}

	private static void W(Dictionary<string, int> evaluated, string key, string name, bool ok, string detail, List<string> below)
	{
		evaluated[name] = ((!evaluated.TryGetValue(name, out var value)) ? 1 : (value + 1));
		if (!ok)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(3, 3);
			defaultInterpolatedStringHandler.AppendFormatted(key);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
			defaultInterpolatedStringHandler.AppendFormatted(name);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cz());
			defaultInterpolatedStringHandler.AppendFormatted(detail);
			below.Add(defaultInterpolatedStringHandler.ToStringAndClear());
		}
	}

	private static void Teeth(string key, EngineJournal.ResultSummary mine, HashSet<string> ignore, Dictionary<string, int> evaluated, Action<string, bool, string> chk, ref int violations)
	{
		List<string> list = EngineJournal.ResultSummary.LeverFields.Where(ignore.Contains).ToList();
		List<string> list2 = new List<string>();
		string[] leverFields = EngineJournal.ResultSummary.LeverFields;
		foreach (string field in leverFields)
		{
			string text = mine.DiffAgainst(mine.Tamper(field), ignore);
			if (!text.Split(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oW()).Any((string part) => part.StartsWith(field + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CU(), StringComparison.Ordinal)))
			{
				list2.Add(field + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vx() + text);
			}
		}
		P(evaluated, chk, key, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bnf(), list.Count == 0 && list2.Count == 0, ((list.Count > 0) ? (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bnG() + string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oW(), list) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.asa()) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()) + ((list2.Count > 0) ? (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bng() + string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.rS(), list2)) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()), ref violations);
	}

	private static string DivergenceFingerprint(IReadOnlyList<string> divergences)
	{
		return Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cZ(), divergences)))).Substring(0, 8).ToLowerInvariant();
	}

	private static HashSet<string> UnmeasuredAmd(TuneCtx ctx)
	{
		HashSet<string> hashSet = new HashSet<string>(EngineJournal.ResultSummary.LiveFields, StringComparer.Ordinal);
		AmdClockCoolPhase.Outcome? amdClockCool = ctx.AmdClockCool;
		AmdPairedPhase.Outcome? amdPaired = ctx.AmdPaired;
		AmdPowerCoolPhase.Outcome? amdPowerCool = ctx.AmdPowerCool;
		AmdResultAssembler.CoolSlot coolSlot = AmdResultAssembler.CoolOwner(amdClockCool, amdPaired, amdPowerCool);
		bool flag = ctx.AmdUv?.BoughtClock ?? false;
		AmdRun.Outcome? amd = ctx.Amd;
		(float?, float?) tuple;
		if (amd.HasValue)
		{
			AmdRun.Outcome valueOrDefault = amd.GetValueOrDefault();
			if (valueOrDefault.UvCapMv < 0)
			{
				BenchObserved? uvSoak = valueOrDefault.UvSoak;
				if (uvSoak.HasValue)
				{
					BenchObserved valueOrDefault2 = uvSoak.GetValueOrDefault();
					if (!flag)
					{
						tuple = (valueOrDefault2.Watt, valueOrDefault2.EdgeC);
						goto IL_0163;
					}
				}
			}
		}
		tuple = coolSlot switch
		{
			AmdResultAssembler.CoolSlot.Clock => (amdClockCool.Value.PowerW, amdClockCool.Value.TempC), 
			AmdResultAssembler.CoolSlot.Paired => (amdPaired.Value.PowerW, amdPaired.Value.TempC), 
			AmdResultAssembler.CoolSlot.Power => (amdPowerCool.Value.PowerW, amdPowerCool.Value.TempC), 
			_ => (null, null), 
		};
		goto IL_0163;
		IL_0163:
		(float?, float?) tuple2 = tuple;
		float? num;
		(num, _) = tuple2;
		if (!num.HasValue)
		{
			hashSet.Add(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bnH());
		}
		num = tuple2.Item2;
		if (!num.HasValue)
		{
			hashSet.Add(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bnh());
		}
		BaselinePhase.Outcome? outcome = amd?.Hot;
		if (!(outcome?.Last.Watt).HasValue)
		{
			hashSet.Add(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bnI());
		}
		if (!(outcome?.Last.EdgeC).HasValue)
		{
			hashSet.Add(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bni());
		}
		return hashSet;
	}

	private static int Properties(string key, TuneCtx ctx, TuneOutcome o, AmdRun.Setup s, Action<string, bool, string> chk, Dictionary<string, int> evaluated, List<string> advisoryBelow)
	{
		int violations = 0;
		EngineTuning value = s.Tuning ?? EngineTuning.Builtin;
		AmdClockCoolPhase.Outcome? amdClockCool = ctx.AmdClockCool;
		AmdPairedPhase.Outcome? amdPaired = ctx.AmdPaired;
		AmdPowerCoolPhase.Outcome? amdPowerCool = ctx.AmdPowerCool;
		AmdMaxCoolPhase.Outcome? amdMaxCool = ctx.AmdMaxCool;
		bool flag = ctx.AmdUv?.BoughtClock ?? false;
		int uvCap = ctx.Amd?.UvCapMv ?? 0;
		AmdResultAssembler.CoolSlot owner = AmdResultAssembler.CoolOwner(amdClockCool, amdPaired, amdPowerCool);
		List<(AmdResultAssembler.CoolSlot Slot, float? W, float? TempC)> accepted = new List<(AmdResultAssembler.CoolSlot, float?, float?)>();
		if (amdClockCool.HasValue)
		{
			AmdClockCoolPhase.Outcome valueOrDefault = amdClockCool.GetValueOrDefault();
			if (valueOrDefault.Accepted)
			{
				accepted.Add((AmdResultAssembler.CoolSlot.Clock, valueOrDefault.PowerW, valueOrDefault.TempC));
			}
		}
		if (amdPaired.HasValue)
		{
			AmdPairedPhase.Outcome valueOrDefault2 = amdPaired.GetValueOrDefault();
			if (valueOrDefault2.Accepted)
			{
				accepted.Add((AmdResultAssembler.CoolSlot.Paired, valueOrDefault2.PowerW, valueOrDefault2.TempC));
			}
		}
		if (amdPowerCool.HasValue)
		{
			AmdPowerCoolPhase.Outcome valueOrDefault3 = amdPowerCool.GetValueOrDefault();
			if (valueOrDefault3.Accepted)
			{
				accepted.Add((AmdResultAssembler.CoolSlot.Power, valueOrDefault3.PowerW, valueOrDefault3.TempC));
			}
		}
		(AmdResultAssembler.CoolSlot, float?, float?) tuple = accepted.FirstOrDefault(((AmdResultAssembler.CoolSlot Slot, float? W, float? TempC) a) => a.Slot == owner);
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler;
		if (accepted.Count > 0 && accepted.All(delegate((AmdResultAssembler.CoolSlot Slot, float? W, float? TempC) a)
		{
			float? item4 = a.W;
			return item4.HasValue;
		}))
		{
			string name12 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bnJ();
			bool ok12 = LowestWatt(owner);
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(21, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bnj());
			defaultInterpolatedStringHandler.AppendFormatted(owner);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
			defaultInterpolatedStringHandler.AppendFormatted(tuple.Item2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bnK());
			R(name12, ok12, defaultInterpolatedStringHandler.ToStringAndClear() + string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oW(), accepted.Select(delegate((AmdResultAssembler.CoolSlot Slot, float? W, float? TempC) a)
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler4 = new DefaultInterpolatedStringHandler(2, 2);
				defaultInterpolatedStringHandler4.AppendFormatted(a.Slot);
				defaultInterpolatedStringHandler4.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
				defaultInterpolatedStringHandler4.AppendFormatted(a.W, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
				defaultInterpolatedStringHandler4.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZC());
				return defaultInterpolatedStringHandler4.ToStringAndClear();
			})));
			AmdResultAssembler.CoolSlot item = accepted.OrderByDescending(((AmdResultAssembler.CoolSlot Slot, float? W, float? TempC) a) => a.W.Value).First().Slot;
			if (item != owner)
			{
				string name13 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bnk();
				bool ok13 = !LowestWatt(item);
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(88, 3);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bnL());
				defaultInterpolatedStringHandler.AppendFormatted(item);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bnl());
				defaultInterpolatedStringHandler.AppendFormatted(owner);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
				defaultInterpolatedStringHandler.AppendFormatted(tuple.Item2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bnK());
				R(name13, ok13, defaultInterpolatedStringHandler.ToStringAndClear() + string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oW(), accepted.Select(delegate((AmdResultAssembler.CoolSlot Slot, float? W, float? TempC) a)
				{
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler3 = new DefaultInterpolatedStringHandler(2, 2);
					defaultInterpolatedStringHandler3.AppendFormatted(a.Slot);
					defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
					defaultInterpolatedStringHandler3.AppendFormatted(a.W, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
					defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZC());
					return defaultInterpolatedStringHandler3.ToStringAndClear();
				})));
			}
		}
		if (flag && amdPaired.HasValue)
		{
			AmdPairedPhase.Outcome valueOrDefault4 = amdPaired.GetValueOrDefault();
			if (valueOrDefault4.Accepted && valueOrDefault4.PinKind == AmdPairedPhase.Pin.Power)
			{
				string name14 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bnM();
				bool ok14 = PinWithinCap(valueOrDefault4.UvMv);
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(29, 3);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bnm());
				defaultInterpolatedStringHandler.AppendFormatted(valueOrDefault4.UvMv);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bnN());
				defaultInterpolatedStringHandler.AppendFormatted(valueOrDefault4.PinPowerPct);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bnn());
				defaultInterpolatedStringHandler.AppendFormatted(uvCap);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.adz());
				R(name14, ok14, defaultInterpolatedStringHandler.ToStringAndClear());
				int num = uvCap - Math.Max(1, s.UvStepMv);
				string name15 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bnO();
				bool ok15 = !PinWithinCap(num);
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(52, 2);
				defaultInterpolatedStringHandler.AppendFormatted(num);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bno());
				defaultInterpolatedStringHandler.AppendFormatted(uvCap);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bnP());
				R(name15, ok15, defaultInterpolatedStringHandler.ToStringAndClear());
				int num2 = ((uvCap < 0) ? Math.Max(uvCap, s.UvFloorMv) : 0);
				int[] array = AmdPairedPhase.Ladder(num2);
				string name16 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bnp();
				bool ok16 = array.Length != 0 && array.All((int mv) => mv >= uvCap);
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(46, 4);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bnQ());
				defaultInterpolatedStringHandler.AppendFormatted(string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG(), array));
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bnq());
				defaultInterpolatedStringHandler.AppendFormatted(uvCap);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bnR());
				defaultInterpolatedStringHandler.AppendFormatted(num2);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bnr());
				defaultInterpolatedStringHandler.AppendFormatted(s.UvFloorMv);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
				R(name16, ok16, defaultInterpolatedStringHandler.ToStringAndClear());
			}
		}
		if (amdClockCool.HasValue)
		{
			AmdClockCoolPhase.Outcome valueOrDefault5 = amdClockCool.GetValueOrDefault();
			if (valueOrDefault5.Accepted)
			{
				Floor(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bnS(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bns(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bnT(), valueOrDefault5.PerfPct, value.Amd.ClockCoolPerfFloorPct);
			}
		}
		if (amdPowerCool.HasValue)
		{
			AmdPowerCoolPhase.Outcome valueOrDefault6 = amdPowerCool.GetValueOrDefault();
			if (valueOrDefault6.Accepted)
			{
				Floor(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bnt(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bnU(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bnu(), valueOrDefault6.PerfPct, value.Amd.PowerCoolPerfFloorPct);
			}
		}
		if (amdPaired.HasValue)
		{
			AmdPairedPhase.Outcome valueOrDefault7 = amdPaired.GetValueOrDefault();
			if (valueOrDefault7.Accepted)
			{
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(7, 1);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bnV());
				defaultInterpolatedStringHandler.AppendFormatted(valueOrDefault7.PinKind);
				Floor(defaultInterpolatedStringHandler.ToStringAndClear(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bnv(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bnW(), valueOrDefault7.PerfPct, GpuTuneService.AmdCoolPerfFloorPct((valueOrDefault7.PinKind == AmdPairedPhase.Pin.Power) ? valueOrDefault7.PinPowerPct : 0, value));
			}
		}
		if (amdMaxCool.HasValue)
		{
			AmdMaxCoolPhase.Outcome valueOrDefault8 = amdMaxCool.GetValueOrDefault();
			if (valueOrDefault8.Accepted)
			{
				Dictionary<string, int> evaluated2 = evaluated;
				string key2 = key;
				string name17 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bnw();
				bool ok17 = valueOrDefault8.PerfPct >= 89.95;
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(9, 1);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bnX());
				defaultInterpolatedStringHandler.AppendFormatted(valueOrDefault8.PerfPct, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uo());
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BUR());
				W(evaluated2, key2, name17, ok17, defaultInterpolatedStringHandler.ToStringAndClear(), advisoryBelow);
			}
		}
		if (flag)
		{
			BenchObserved? benchObserved = ctx.Amd?.UvSoak;
			if (benchObserved.HasValue)
			{
				BenchObserved valueOrDefault9 = benchObserved.GetValueOrDefault();
				AmdResultAssembler.Inputs i = new AmdResultAssembler.Inputs(s.Level, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bNE(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), s.FanPinned, null, null);
				TuneResult result = AmdResultAssembler.Assemble(ctx, i, TuneEngine.Mutation.None).Result;
				(float?, float?) tuple2 = owner switch
				{
					AmdResultAssembler.CoolSlot.Clock => (amdClockCool.Value.PowerW, amdClockCool.Value.TempC), 
					AmdResultAssembler.CoolSlot.Paired => (amdPaired.Value.PowerW, amdPaired.Value.TempC), 
					AmdResultAssembler.CoolSlot.Power => (amdPowerCool.Value.PowerW, amdPowerCool.Value.TempC), 
					_ => (null, null), 
				};
				string name18 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bnx();
				bool ok18 = result.PowerEffW == tuple2.Item1 && result.TempEffC == tuple2.Item2;
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(34, 7);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bnY());
				defaultInterpolatedStringHandler.AppendFormatted(result.PowerEffW, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bny());
				defaultInterpolatedStringHandler.AppendFormatted(result.TempEffC, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bnZ());
				defaultInterpolatedStringHandler.AppendFormatted(owner);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
				defaultInterpolatedStringHandler.AppendFormatted(tuple2.Item1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bny());
				defaultInterpolatedStringHandler.AppendFormatted(tuple2.Item2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bnz());
				defaultInterpolatedStringHandler.AppendFormatted(valueOrDefault9.Watt, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bny());
				defaultInterpolatedStringHandler.AppendFormatted(valueOrDefault9.EdgeC, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZg());
				R(name18, ok18, defaultInterpolatedStringHandler.ToStringAndClear());
				if (uvCap < 0 && (valueOrDefault9.Watt.HasValue || valueOrDefault9.EdgeC.HasValue))
				{
					TuneResult result2 = AmdResultAssembler.Assemble(ctx, i, TuneEngine.Mutation.AmdAssemblerBoughtClockOwnsCooling).Result;
					string name19 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bOA();
					bool ok19 = (!valueOrDefault9.Watt.HasValue || result2.PowerEffW == valueOrDefault9.Watt) && (!valueOrDefault9.EdgeC.HasValue || result2.TempEffC == valueOrDefault9.EdgeC) && (result2.PowerEffW != result.PowerEffW || result2.TempEffC != result.TempEffC);
					defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(115, 6);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bOa());
					defaultInterpolatedStringHandler.AppendFormatted(result2.PowerEffW, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bny());
					defaultInterpolatedStringHandler.AppendFormatted(result2.TempEffC, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bOB());
					defaultInterpolatedStringHandler.AppendFormatted(valueOrDefault9.Watt, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bny());
					defaultInterpolatedStringHandler.AppendFormatted(valueOrDefault9.EdgeC, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bOb());
					defaultInterpolatedStringHandler.AppendFormatted(result.PowerEffW, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bny());
					defaultInterpolatedStringHandler.AppendFormatted(result.TempEffC, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZg());
					R(name19, ok19, defaultInterpolatedStringHandler.ToStringAndClear());
				}
			}
		}
		AmdMaxCoolPhase.Outcome valueOrDefault10;
		string name20;
		int num3;
		if (flag && amdMaxCool.HasValue)
		{
			valueOrDefault10 = amdMaxCool.GetValueOrDefault();
			if (valueOrDefault10.Accepted && owner != 0 && (valueOrDefault10.PowerW.HasValue || valueOrDefault10.TempC.HasValue))
			{
				float? item2 = tuple.Item2;
				if (!item2.HasValue)
				{
					item2 = tuple.Item3;
					if (!item2.HasValue)
					{
						goto IL_0e02;
					}
				}
				name20 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bOC();
				item2 = valueOrDefault10.PowerW;
				if (item2.HasValue)
				{
					float valueOrDefault11 = item2.GetValueOrDefault();
					item2 = tuple.Item2;
					if (item2.HasValue)
					{
						float valueOrDefault12 = item2.GetValueOrDefault();
						if (valueOrDefault11 < valueOrDefault12)
						{
							num3 = 1;
							goto IL_0d42;
						}
					}
				}
				item2 = valueOrDefault10.TempC;
				if (item2.HasValue)
				{
					float valueOrDefault13 = item2.GetValueOrDefault();
					item2 = tuple.Item3;
					if (item2.HasValue)
					{
						float valueOrDefault14 = item2.GetValueOrDefault();
						num3 = ((valueOrDefault13 < valueOrDefault14) ? 1 : 0);
						goto IL_0d42;
					}
				}
				num3 = 0;
				goto IL_0d42;
			}
		}
		goto IL_0e02;
		IL_0e02:
		AmdRun.PhasePlan.Regime regime = AmdRun.PhasePlan.Of(ctx, s);
		string name21 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bOD();
		bool ok20 = Ran(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bOd()) == AmdRun.PhasePlan.Uv(regime) && Ran(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bOE()) == AmdRun.PhasePlan.Paired(regime) && Ran(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bOe()) == AmdRun.PhasePlan.MaxCool(regime) && Ran(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bOF()) == AmdRun.PhasePlan.ClockCool(regime) && Ran(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bOf()) == AmdRun.PhasePlan.PowerCool(regime);
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(18, 1);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bOG());
		defaultInterpolatedStringHandler.AppendFormatted(regime);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bOg());
		R(name21, ok20, defaultInterpolatedStringHandler.ToStringAndClear() + string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.asa(), o.Trace.Where((string t) => t.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eQc(), StringComparison.Ordinal))));
		return violations;
		IL_0d42:
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(19, 5);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bnX());
		defaultInterpolatedStringHandler.AppendFormatted(valueOrDefault10.PowerW, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bny());
		defaultInterpolatedStringHandler.AppendFormatted(valueOrDefault10.TempC, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bOc());
		defaultInterpolatedStringHandler.AppendFormatted(owner);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
		defaultInterpolatedStringHandler.AppendFormatted(tuple.Item2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bny());
		defaultInterpolatedStringHandler.AppendFormatted(tuple.Item3, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZg());
		R(name20, (byte)num3 != 0, defaultInterpolatedStringHandler.ToStringAndClear());
		goto IL_0e02;
		void Floor(string axis, string rule, string ownerRule, double perfPct, double configured)
		{
			bool ok21 = perfPct >= configured - 0.05;
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(16, 3);
			defaultInterpolatedStringHandler2.AppendFormatted(axis);
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
			defaultInterpolatedStringHandler2.AppendFormatted(perfPct, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uo());
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.faV());
			defaultInterpolatedStringHandler2.AppendFormatted(configured);
			R(rule, ok21, defaultInterpolatedStringHandler2.ToStringAndClear());
			Dictionary<string, int> evaluated3 = evaluated;
			string key3 = key;
			bool ok22 = perfPct >= 89.95;
			defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(22, 3);
			defaultInterpolatedStringHandler2.AppendFormatted(axis);
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
			defaultInterpolatedStringHandler2.AppendFormatted(perfPct, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uo());
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fav());
			defaultInterpolatedStringHandler2.AppendFormatted(configured);
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
			W(evaluated3, key3, ownerRule, ok22, defaultInterpolatedStringHandler2.ToStringAndClear(), advisoryBelow);
		}
		bool LowestWatt(AmdResultAssembler.CoolSlot slot)
		{
			(AmdResultAssembler.CoolSlot, float?, float?) tuple3 = accepted.FirstOrDefault(((AmdResultAssembler.CoolSlot Slot, float? W, float? TempC) a) => a.Slot == slot);
			if (accepted.Any(((AmdResultAssembler.CoolSlot Slot, float? W, float? TempC) a) => a.Slot == slot))
			{
				float? item3 = tuple3.Item2;
				if (item3.HasValue)
				{
					return tuple3.Item2.Value <= accepted.Min(((AmdResultAssembler.CoolSlot Slot, float? W, float? TempC) a) => a.W.Value) + 0.5f;
				}
			}
			return false;
		}
		bool PinWithinCap(int mv)
		{
			if (uvCap < 0)
			{
				return mv >= uvCap;
			}
			return false;
		}
		void R(string name11, bool ok11, string detail)
		{
			P(evaluated, chk, key, name11, ok11, detail, ref violations);
		}
		bool Ran(string phase)
		{
			return o.Trace.Any((string t) => t.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eQc(), StringComparison.Ordinal) && t.Contains(phase, StringComparison.Ordinal));
		}
	}

	private static Dictionary<string, (string Fp, string Why)> LoadAccepted(string path)
	{
		Dictionary<string, (string, string)> dictionary = new Dictionary<string, (string, string)>(StringComparer.Ordinal);
		if (!File.Exists(path))
		{
			return dictionary;
		}
		foreach (string item in File.ReadLines(path))
		{
			string text = item.Trim();
			if (text.Length != 0 && text[0] != '#')
			{
				string[] array = text.Split(' ', 3, StringSplitOptions.RemoveEmptyEntries);
				if (array.Length >= 3)
				{
					dictionary[array[0]] = (array[1], array[2].Trim());
				}
			}
		}
		return dictionary;
	}

	internal static IEnumerable<IReadOnlyList<string>> SplitJournals(IReadOnlyList<string> lines)
	{
		string text3 = lines.FirstOrDefault((string text2) => text2.Length > 0);
		if (text3 != null && text3[0] == '{')
		{
			yield return lines.Where((string text2) => text2.Length > 0 && text2[0] == '{').ToList();
			yield break;
		}
		List<string> list = null;
		foreach (string line in lines)
		{
			string i = line.TrimEnd('\r');
			if (i.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.zl(), StringComparison.Ordinal))
			{
				if (list != null && list.Count > 0)
				{
					yield return list;
				}
				list = (i.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EKw(), StringComparison.Ordinal) ? new List<string>() : null);
			}
			else if (list != null && i.Length > 0 && i[0] == '{')
			{
				list.Add(i);
			}
		}
		if (list != null && list.Count > 0)
		{
			yield return list;
		}
	}

	private static string RunIdOf(IReadOnlyList<string> journal)
	{
		try
		{
			using JsonDocument jsonDocument = JsonDocument.Parse(journal[0]);
			if (jsonDocument.RootElement.TryGetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bOH(), out var value))
			{
				return value.GetString() ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oj();
			}
		}
		catch (JsonException)
		{
		}
		return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oj();
	}

	private static string AppOf(IReadOnlyList<string> journal)
	{
		try
		{
			using JsonDocument jsonDocument = JsonDocument.Parse(journal[0]);
			if (jsonDocument.RootElement.TryGetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.azW(), out var value))
			{
				return value.GetString() ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oj();
			}
		}
		catch (JsonException)
		{
		}
		return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oj();
	}

	private static IEnumerable<string> ReadAll(string path)
	{
		if (!path.EndsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BCl(), StringComparison.OrdinalIgnoreCase))
		{
			return File.ReadLines(path);
		}
		using FileStream stream = File.OpenRead(path);
		using GZipStream stream2 = new GZipStream(stream, CompressionMode.Decompress);
		using StreamReader streamReader = new StreamReader(stream2);
		return streamReader.ReadToEnd().Split('\n');
	}

	private static string Trunc(string s)
	{
		if (s.Length > 110)
		{
			return s.Substring(0, 110) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BDv();
		}
		return s;
	}

	private static string? FindCorpus()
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
			string text2 = Path.Combine(text, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ada());
			if (Directory.Exists(text2))
			{
				return text2;
			}
			text = Path.GetDirectoryName(text);
		}
		return null;
	}
}
