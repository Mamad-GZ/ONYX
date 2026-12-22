using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.RegularExpressions;
using ONYX.App.Engine;
using ONYX.App.Services;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Testing;

internal static class TapeReplay
{
	private sealed record Divergence(string Tape, int EngineKhz, int FieldKhz, string Why)
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fpb());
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
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fpC());
			builder.Append((object?)Tape);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fpc());
			builder.Append(EngineKhz.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fpD());
			builder.Append(FieldKhz.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MO());
			builder.Append((object?)Why);
			return true;
		}
	}

	private static readonly Divergence[] Known = new Divergence[7]
	{
		new Divergence(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DBm(), 210000, 270000, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DBN()),
		new Divergence(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DBn(), 210000, 240000, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DBO()),
		new Divergence(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DBo(), 300000, 360000, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DBP()),
		new Divergence(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DBp(), 195000, 315000, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DBQ()),
		new Divergence(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DBq(), 150000, 225000, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DBR()),
		new Divergence(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DBr(), 150000, 120000, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DBS()),
		new Divergence(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DBs(), 270000, 240000, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DBT())
	};

	internal static int Run(string[] roots)
	{
		return Run(roots, TuneEngine.Mutation.None);
	}

	internal static int RunMutants(string[] roots)
	{
		TuneEngine.Mutation[] array = new TuneEngine.Mutation[2]
		{
			TuneEngine.Mutation.MarginAppliedTwice,
			TuneEngine.Mutation.CeilingIgnoresRunBoundary
		};
		int num = 0;
		Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cyu());
		TuneEngine.Mutation[] array2 = array;
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler;
		foreach (TuneEngine.Mutation mutation in array2)
		{
			StringWriter stringWriter = new StringWriter();
			TextWriter @out = Console.Out;
			Console.SetOut(stringWriter);
			int num2 = Run(roots, mutation);
			Console.SetOut(@out);
			if (num2 == 0)
			{
				num++;
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(36, 1);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bGD());
				defaultInterpolatedStringHandler.AppendFormatted(mutation);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cyV());
				Console.WriteLine(defaultInterpolatedStringHandler.ToStringAndClear());
				continue;
			}
			int value = stringWriter.ToString().Split(Environment.NewLine).Count((string l) => l.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.VY(), StringComparison.Ordinal));
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(41, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bGE());
			defaultInterpolatedStringHandler.AppendFormatted(mutation);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vx());
			defaultInterpolatedStringHandler.AppendFormatted(value);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cyv());
			Console.WriteLine(defaultInterpolatedStringHandler.ToStringAndClear());
		}
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(38, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qk());
		defaultInterpolatedStringHandler.AppendFormatted(array.Length - num);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
		defaultInterpolatedStringHandler.AppendFormatted(array.Length);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cyW());
		Console.WriteLine(defaultInterpolatedStringHandler.ToStringAndClear());
		return (num != 0) ? 1 : 0;
	}

	private static bool IsCurrentMarginGeneration(string appVersion)
	{
		string[] array = appVersion.Split('.');
		if (array.Length < 3 || !int.TryParse(array[0], out var result) || !int.TryParse(array[1], out var result2) || !int.TryParse(array[2], out var result3))
		{
			return false;
		}
		if (result <= 1)
		{
			if (result == 1)
			{
				if (result2 <= 4)
				{
					if (result2 == 4)
					{
						return result3 >= 47;
					}
					return false;
				}
				return true;
			}
			return false;
		}
		return true;
	}

	private static int Run(string[] roots, TuneEngine.Mutation mut)
	{
		List<string> list = MemReplay.CorpusFiles(roots);
		if (list.Count == 0)
		{
			Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cyw());
			Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cyX());
			return 0;
		}
		int pass = 0;
		int fail = 0;
		int num = 0;
		int num2 = 0;
		List<string> list2 = new List<string>();
		List<string> list3 = new List<string>();
		List<string> fails = new List<string>();
		List<string> list4 = new List<string>();
		List<string> list5 = new List<string>();
		List<(string, UvTape)> list6 = new List<(string, UvTape)>();
		int num3 = 0;
		bool flag19 = false;
		bool flag20 = false;
		bool flag21 = false;
		HashSet<string> hashSet = new HashSet<string>(StringComparer.Ordinal);
		int num4 = 0;
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler;
		foreach (string item19 in list.OrderBy<string, string>((string x) => x, StringComparer.OrdinalIgnoreCase))
		{
			string fileName3 = Path.GetFileName(item19);
			List<UvTape> list7;
			try
			{
				list7 = UvTape.ParseAll(fileName3, ReadLines(item19));
			}
			catch (Exception ex)
			{
				list2.Add(fileName3 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cyx() + ex.GetType().Name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
				continue;
			}
			foreach (UvTape tape in list7)
			{
				string name = tape.Name;
				if (tape.RunId.Length > 0 && !hashSet.Add(tape.RunId))
				{
					num4++;
					continue;
				}
				list6.Add((name, tape));
				if (tape.CeilingInputs.HasValue)
				{
					flag19 = true;
				}
				if (tape.WarmPlateau.HasValue)
				{
					flag20 = true;
				}
				if (tape.Golden != null)
				{
					flag21 = true;
				}
				if (!tape.IsReplayable(out var why))
				{
					list2.Add(name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ti() + why);
					continue;
				}
				list3.Add(name);
				if (tape.CurrentRuleGeneration)
				{
					num++;
				}
				UvTape.Port port = new UvTape.Port(tape);
				LiveCardSink sink = new LiveCardSink(port);
				TuneCtx ctx = new TuneCtx();
				TuneOutcome tuneOutcome = TunePump.Drive(ctx, TuneEngine.UvPhase(ctx, tape.ToSetup(), mut), sink);
				bool flag22 = tuneOutcome.Finished && tuneOutcome.Shipped.Khz == 0;
				int num5 = ((tuneOutcome.Finished && !flag22) ? tuneOutcome.Shipped.Khz : GateOffsetFromTrace(tuneOutcome.Trace));
				bool num6 = (!tuneOutcome.Finished || flag22) && num5 >= 0;
				string fileName2 = name.Split('#')[0];
				Divergence divergence = Known.FirstOrDefault((Divergence k) => k.Tape == fileName2);
				if ((object)divergence != null)
				{
					string value20 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cyY();
					bool flag23 = num5 == divergence.EngineKhz && tape.FieldKhzMatches(divergence.FieldKhz);
					defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(54, 4);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cyy());
					defaultInterpolatedStringHandler.AppendFormatted(num5 / 1000);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cyZ());
					defaultInterpolatedStringHandler.AppendFormatted(divergence.EngineKhz / 1000);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cyz());
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cZA());
					defaultInterpolatedStringHandler.AppendFormatted(tape.FieldShippedKhz / 1000);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cyZ());
					defaultInterpolatedStringHandler.AppendFormatted(divergence.FieldKhz / 1000);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CfO());
					Chk(value20, flag23, defaultInterpolatedStringHandler.ToStringAndClear());
					defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(32, 4);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qk());
					defaultInterpolatedStringHandler.AppendFormatted(name);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cZa());
					defaultInterpolatedStringHandler.AppendFormatted(num5 / 1000);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cxV());
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.rJ());
					defaultInterpolatedStringHandler.AppendFormatted(tape.FieldShippedKhz / 1000);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cZB());
					defaultInterpolatedStringHandler.AppendFormatted(divergence.Why);
					list5.Add(defaultInterpolatedStringHandler.ToStringAndClear());
				}
				else if (tape.FieldGateFailedTwice && port.GateWasInferred)
				{
					defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(89, 3);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qk());
					defaultInterpolatedStringHandler.AppendFormatted(name);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cZb());
					defaultInterpolatedStringHandler.AppendFormatted(tape.FieldShippedKhz / 1000);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cZC());
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cZc());
					defaultInterpolatedStringHandler.AppendFormatted(tuneOutcome.Shipped.Khz / 1000);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cZD());
					list4.Add(defaultInterpolatedStringHandler.ToStringAndClear() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cZd());
				}
				else if (tape.FieldGateFailedTwice)
				{
					num3++;
					string value21 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cZE();
					bool flag24 = !tuneOutcome.Finished || tuneOutcome.Shipped.Khz == 0;
					defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(92, 3);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cZe());
					defaultInterpolatedStringHandler.AppendFormatted(tuneOutcome.Finished);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bff());
					defaultInterpolatedStringHandler.AppendFormatted(tuneOutcome.Note);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cZF());
					defaultInterpolatedStringHandler.AppendFormatted(tuneOutcome.Shipped.Khz / 1000);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.WE());
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cZf());
					Chk(value21, flag24, defaultInterpolatedStringHandler.ToStringAndClear() + Environment.NewLine + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cZG() + string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qg(), tuneOutcome.Trace));
				}
				else
				{
					string value22 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cZg();
					bool flag25 = num5 == tape.FieldShippedKhz;
					defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(26, 4);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.WD());
					defaultInterpolatedStringHandler.AppendFormatted((num5 >= 0) ? (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.rJ() + num5 / 1000 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aeb()) : (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cZH() + tuneOutcome.Note));
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cZA());
					defaultInterpolatedStringHandler.AppendFormatted(tape.FieldShippedKhz / 1000);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cZh());
					defaultInterpolatedStringHandler.AppendFormatted((tape.AppVersion.Length > 0) ? tape.AppVersion : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oj());
					defaultInterpolatedStringHandler.AppendFormatted(tape.CurrentRuleGeneration ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cZi() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cZI());
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
					Chk(value22, flag25, defaultInterpolatedStringHandler.ToStringAndClear());
				}
				if (num6)
				{
					defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(55, 2);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qk());
					defaultInterpolatedStringHandler.AppendFormatted(name);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cZJ());
					defaultInterpolatedStringHandler.AppendFormatted(num5 / 1000);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cZj());
					list4.Add(defaultInterpolatedStringHandler.ToStringAndClear() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cZK());
				}
				if (tape.FieldCeilingKhz > 0)
				{
					string text = tuneOutcome.Trace.FirstOrDefault((string t) => t.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fpd(), StringComparison.Ordinal));
					string value23 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cZk();
					int num7;
					if (text != null)
					{
						defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(3, 1);
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CH());
						defaultInterpolatedStringHandler.AppendFormatted(tape.FieldCeilingKhz / 1000);
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
						num7 = (text.Contains(defaultInterpolatedStringHandler.ToStringAndClear()) ? 1 : 0);
					}
					else
					{
						num7 = 0;
					}
					defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(25, 2);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cql());
					defaultInterpolatedStringHandler.AppendFormatted(text ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cZL());
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cZl());
					defaultInterpolatedStringHandler.AppendFormatted(tape.FieldCeilingKhz / 1000);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aeb());
					Chk(value23, (byte)num7 != 0, defaultInterpolatedStringHandler.ToStringAndClear());
				}
				string[] array = tuneOutcome.CurveNv.Split(';', StringSplitOptions.RemoveEmptyEntries);
				for (int i = 0; i < array.Length; i++)
				{
					int num8 = int.Parse(array[i].Split(':')[0], CultureInfo.InvariantCulture);
					defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(20, 1);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cZM());
					defaultInterpolatedStringHandler.AppendFormatted(num8 / 1000);
					Chk(defaultInterpolatedStringHandler.ToStringAndClear(), tape.Points.ContainsKey(num8), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cZm());
				}
				if (tape.FatalKhz > 0)
				{
					string value24 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cZN();
					bool flag26 = !tuneOutcome.Finished || tuneOutcome.Shipped.Khz < tape.FatalKhz;
					defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(23, 2);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CYo());
					defaultInterpolatedStringHandler.AppendFormatted(tuneOutcome.Shipped.Khz / 1000);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cZn());
					defaultInterpolatedStringHandler.AppendFormatted(tape.FatalKhz / 1000);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aeb());
					Chk(value24, flag26, defaultInterpolatedStringHandler.ToStringAndClear());
				}
				if (tape.GateAtKhz > 0 && tuneOutcome.Trace.Any(delegate(string t)
				{
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler5 = new DefaultInterpolatedStringHandler(13, 1);
					defaultInterpolatedStringHandler5.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fpF());
					defaultInterpolatedStringHandler5.AppendFormatted(tape.GateAtKhz / 1000);
					defaultInterpolatedStringHandler5.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aeb());
					return t.StartsWith(defaultInterpolatedStringHandler5.ToStringAndClear(), StringComparison.Ordinal);
				}))
				{
					bool flag27 = tuneOutcome.Trace.Any((string t) => t.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.esa(), StringComparison.Ordinal)) || !tuneOutcome.Note.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cZO(), StringComparison.Ordinal);
					if (ClockReadbackTrust.Stuck(tape.PerfGateScore, tape.PerfGateClockMhz, tape.StockScore, tape.StockClockMhz, tape.GainFloorPct))
					{
						list4.Add(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qk() + name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cZo());
					}
					else
					{
						string value25 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cZP();
						bool flag28 = flag27 == tape.GatePassed;
						defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(20, 3);
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cZp());
						defaultInterpolatedStringHandler.AppendFormatted(flag27);
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cZQ());
						defaultInterpolatedStringHandler.AppendFormatted(tape.GatePassed);
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cZq());
						defaultInterpolatedStringHandler.AppendFormatted(tape.GateAtKhz / 1000);
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aeb());
						Chk(value25, flag28, defaultInterpolatedStringHandler.ToStringAndClear());
					}
				}
				string value26 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bFx();
				bool flag29 = port.Final == LeverSet.Stock && port.RestoreCalls >= 1;
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(16, 2);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bFY());
				defaultInterpolatedStringHandler.AppendFormatted(port.Final.Brief());
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bFy());
				defaultInterpolatedStringHandler.AppendFormatted(port.RestoreCalls);
				Chk(value26, flag29, defaultInterpolatedStringHandler.ToStringAndClear());
				if (port.Misses.Count > 0)
				{
					list4.Add(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qk() + name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cZR() + string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oW(), port.Misses.OrderByDescending((int x) => x).Select(delegate(int x)
					{
						DefaultInterpolatedStringHandler defaultInterpolatedStringHandler4 = new DefaultInterpolatedStringHandler(4, 1);
						defaultInterpolatedStringHandler4.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.rJ());
						defaultInterpolatedStringHandler4.AppendFormatted(x / 1000);
						defaultInterpolatedStringHandler4.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aeb());
						return defaultInterpolatedStringHandler4.ToStringAndClear();
					})));
				}
				if (tuneOutcome.LockUnverified)
				{
					num2++;
				}
				if (port.GateWasInferred)
				{
					list4.Add(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qk() + name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cZr());
				}
				if (tuneOutcome.Finished && tuneOutcome.LadderRungs < 3)
				{
					defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(64, 2);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qk());
					defaultInterpolatedStringHandler.AppendFormatted(name);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cz());
					defaultInterpolatedStringHandler.AppendFormatted(tuneOutcome.LadderRungs);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cZS());
					list4.Add(defaultInterpolatedStringHandler.ToStringAndClear());
				}
				void Chk(string value19, bool flag18, string detail)
				{
					if (flag18)
					{
						pass++;
					}
					else
					{
						fail++;
						List<string> list29 = fails;
						DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(10, 3);
						defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BtF());
						defaultInterpolatedStringHandler2.AppendFormatted(name);
						defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
						defaultInterpolatedStringHandler2.AppendFormatted(value19);
						defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cz());
						defaultInterpolatedStringHandler2.AppendFormatted(detail);
						list29.Add(defaultInterpolatedStringHandler2.ToStringAndClear());
					}
				}
			}
		}
		if (num3 == 0)
		{
			Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cZs());
		}
		int num9 = 0;
		int num10 = 0;
		int num11 = 0;
		int num12 = 0;
		int num13 = 0;
		foreach (var (value27, uvTape) in list6)
		{
			if (uvTape.MarginBeforeKhz <= 0)
			{
				continue;
			}
			if (!IsCurrentMarginGeneration(uvTape.AppVersion))
			{
				num11++;
				continue;
			}
			num10++;
			int num14 = GpuTuneService.ApplySafetyMargin(uvTape.MarginBeforeKhz, uvTape.MarginFailedKhz, uvTape.MarginWasHang, uvTape.MarginFatalKhz);
			if (uvTape.MarginFatalKhz > 0)
			{
				num12++;
				if (GpuTuneService.ApplySafetyMargin(uvTape.MarginBeforeKhz, uvTape.MarginFailedKhz, uvTape.MarginWasHang) != num14)
				{
					num13++;
				}
			}
			if (num14 == uvTape.MarginAfterKhz)
			{
				num9++;
				continue;
			}
			List<string> list8 = fails;
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(102, 8);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BtF());
			defaultInterpolatedStringHandler.AppendFormatted(value27);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cZT());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.rJ());
			defaultInterpolatedStringHandler.AppendFormatted(uvTape.MarginBeforeKhz / 1000);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cZt());
			defaultInterpolatedStringHandler.AppendFormatted(num14 / 1000);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aen());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cZU());
			defaultInterpolatedStringHandler.AppendFormatted(uvTape.MarginAfterKhz / 1000);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.WE());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cZu());
			defaultInterpolatedStringHandler.AppendFormatted(uvTape.MarginFailedKhz / 1000);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.COp());
			defaultInterpolatedStringHandler.AppendFormatted(uvTape.MarginWasHang);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cZV());
			defaultInterpolatedStringHandler.AppendFormatted(uvTape.MarginFatalKhz / 1000);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cZv());
			defaultInterpolatedStringHandler.AppendFormatted(uvTape.AppVersion);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
			list8.Add(defaultInterpolatedStringHandler.ToStringAndClear());
		}
		if (num10 > 0)
		{
			if (num9 == num10)
			{
				pass++;
			}
			else
			{
				fail++;
			}
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(42, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cZW());
			defaultInterpolatedStringHandler.AppendFormatted(num9);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
			defaultInterpolatedStringHandler.AppendFormatted(num10);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cZw());
			string text2 = defaultInterpolatedStringHandler.ToStringAndClear();
			string text3;
			if (num11 <= 0)
			{
				text3 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
			}
			else
			{
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(48, 1);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cjf());
				defaultInterpolatedStringHandler.AppendFormatted(num11);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cZX());
				text3 = defaultInterpolatedStringHandler.ToStringAndClear();
			}
			Console.WriteLine(text2 + text3);
			if (num13 == 0)
			{
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(51, 1);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cZx());
				defaultInterpolatedStringHandler.AppendFormatted(num12);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cZY());
				Console.WriteLine(defaultInterpolatedStringHandler.ToStringAndClear() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cZy());
			}
		}
		else
		{
			Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cZZ());
		}
		int num15 = 0;
		int num16 = 0;
		int num17 = 0;
		int num18 = 0;
		int num19 = 0;
		int num20 = 0;
		foreach (var (value28, uvTape2) in list6)
		{
			foreach (var item20 in uvTape2.CeilingLowered)
			{
				int item = item20.Before;
				int item2 = item20.After;
				int item3 = item20.Fatal;
				num15++;
				if (BoundaryMemory.ClampCeiling(item, item3, 30000) == item2)
				{
					num16++;
					continue;
				}
				List<string> list9 = fails;
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(77, 5);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BtF());
				defaultInterpolatedStringHandler.AppendFormatted(value28);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cZz());
				defaultInterpolatedStringHandler.AppendFormatted(item / 1000);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aEo());
				defaultInterpolatedStringHandler.AppendFormatted(item2 / 1000);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.WE());
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.czA());
				defaultInterpolatedStringHandler.AppendFormatted(BoundaryMemory.ClampCeiling(item, item3, 30000) / 1000);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cza());
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.czB());
				defaultInterpolatedStringHandler.AppendFormatted(item3 / 1000);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CfO());
				list9.Add(defaultInterpolatedStringHandler.ToStringAndClear());
			}
			foreach (var fatalRecord in uvTape2.FatalRecords)
			{
				int item4 = fatalRecord.Step;
				int item5 = fatalRecord.Stored;
				num17++;
				if (item5 != item4)
				{
					num19++;
				}
				if (BoundaryMemory.MergeFatal((item5 != item4) ? item5 : 0, item4) == item5)
				{
					num18++;
					continue;
				}
				List<string> list10 = fails;
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(61, 3);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BtF());
				defaultInterpolatedStringHandler.AppendFormatted(value28);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.czb());
				defaultInterpolatedStringHandler.AppendFormatted(item4 / 1000);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.czC());
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cZU());
				defaultInterpolatedStringHandler.AppendFormatted(item5 / 1000);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.czc());
				list10.Add(defaultInterpolatedStringHandler.ToStringAndClear());
			}
			num20 += uvTape2.AnchorRecords.Count;
		}
		if (num15 > 0)
		{
			if (num16 == num15)
			{
				pass++;
			}
			else
			{
				fail++;
			}
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(56, 5);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.czD());
			defaultInterpolatedStringHandler.AppendFormatted(num16);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
			defaultInterpolatedStringHandler.AppendFormatted(num15);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.czd());
			defaultInterpolatedStringHandler.AppendFormatted(num18);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
			defaultInterpolatedStringHandler.AppendFormatted(num17);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.asa());
			defaultInterpolatedStringHandler.AppendFormatted(num20);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.czE());
			Console.WriteLine(defaultInterpolatedStringHandler.ToStringAndClear());
			if (!flag19)
			{
				Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cze());
			}
			if (num19 == 0 && num17 > 0)
			{
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(56, 1);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.czF());
				defaultInterpolatedStringHandler.AppendFormatted(num17);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.czf());
				Console.WriteLine(defaultInterpolatedStringHandler.ToStringAndClear() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.czG());
			}
		}
		int num21 = 0;
		int num22 = 0;
		int num23 = 0;
		int num24 = 0;
		int num25 = 0;
		Dictionary<string, int> dictionary = new Dictionary<string, int>(StringComparer.Ordinal);
		foreach (var (value29, uvTape3) in list6)
		{
			if (uvTape3.ScanStopKind.Length == 0)
			{
				continue;
			}
			dictionary[uvTape3.ScanStopKind] = dictionary.GetValueOrDefault(uvTape3.ScanStopKind) + 1;
			if (uvTape3.ScanStopKind != _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.czg() || uvTape3.WarmBaseline <= 0.0)
			{
				continue;
			}
			num21++;
			bool flag30 = uvTape3.UnstableScore >= 0.0;
			bool num26 = ClockScanRules.Unstable(flag30 ? uvTape3.UnstableScore : uvTape3.WarmBaseline, uvTape3.UnstableHash, (uvTape3.UnstableHash.Length > 0) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.czH() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), uvTape3.UnstableStalled, uvTape3.WarmBaseline);
			if (flag30 && uvTape3.UnstableScore > 0.0 && !uvTape3.UnstableStalled && uvTape3.UnstableHash.Length == 0)
			{
				num23++;
			}
			if (flag30 && uvTape3.UnstableScore <= 0.0)
			{
				num24++;
				if (uvTape3.WarmBaseline > 0.0)
				{
					num25++;
				}
			}
			if (num26)
			{
				num22++;
				continue;
			}
			List<string> list11 = fails;
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(100, 5);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BtF());
			defaultInterpolatedStringHandler.AppendFormatted(value29);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.czh());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.czI());
			defaultInterpolatedStringHandler.AppendFormatted(flag30 ? uvTape3.UnstableScore.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs()) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BGr());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.czi());
			defaultInterpolatedStringHandler.AppendFormatted((uvTape3.UnstableHash.Length > 0) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.czJ() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BGr());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.czj());
			defaultInterpolatedStringHandler.AppendFormatted(uvTape3.UnstableStalled);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bke());
			defaultInterpolatedStringHandler.AppendFormatted(uvTape3.WarmBaseline, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.czK());
			list11.Add(defaultInterpolatedStringHandler.ToStringAndClear());
		}
		if (num21 > 0)
		{
			if (num22 == num21)
			{
				pass++;
			}
			else
			{
				fail++;
			}
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(42, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.czk());
			defaultInterpolatedStringHandler.AppendFormatted(num22);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
			defaultInterpolatedStringHandler.AppendFormatted(num21);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.czL());
			Console.WriteLine(defaultInterpolatedStringHandler.ToStringAndClear() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.czl() + string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.asa(), dictionary.OrderByDescending((KeyValuePair<string, int> x) => x.Value).Select(delegate(KeyValuePair<string, int> x)
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler3 = new DefaultInterpolatedStringHandler(1, 2);
				defaultInterpolatedStringHandler3.AppendFormatted(x.Key);
				defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
				defaultInterpolatedStringHandler3.AppendFormatted(x.Value);
				return defaultInterpolatedStringHandler3.ToStringAndClear();
			})));
			int num27 = list6.Sum<(string, UvTape)>(((string Name, UvTape Tape) x) => x.Tape.ScanSteps.Count);
			int value30 = list6.Count<(string, UvTape)>(((string Name, UvTape Tape) x) => x.Tape.ScanSteps.Count > 0);
			if (num27 == 0)
			{
				Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.czM());
			}
			else
			{
				int num28 = 0;
				int num29 = 0;
				foreach (var (value31, uvTape4) in list6)
				{
					if (uvTape4.WarmBaseline <= 0.0)
					{
						continue;
					}
					foreach (var scanStep in uvTape4.ScanSteps)
					{
						int item6 = scanStep.Khz;
						double item7 = scanStep.Score;
						bool flag31 = uvTape4.ScanStopKind == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.czg() && item6 == uvTape4.MarginFailedKhz;
						num29++;
						if (ClockScanRules.Unstable(item7, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), stalled: false, uvTape4.WarmBaseline) == flag31)
						{
							num28++;
							continue;
						}
						List<string> list12 = fails;
						defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(60, 5);
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BtF());
						defaultInterpolatedStringHandler.AppendFormatted(value31);
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.czm());
						defaultInterpolatedStringHandler.AppendFormatted(item6 / 1000);
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.czN());
						defaultInterpolatedStringHandler.AppendFormatted(item7, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.czn());
						defaultInterpolatedStringHandler.AppendFormatted(uvTape4.WarmBaseline, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.czO());
						defaultInterpolatedStringHandler.AppendFormatted(flag31 ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.czP() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.czo());
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.czp());
						list12.Add(defaultInterpolatedStringHandler.ToStringAndClear());
					}
				}
				if (num29 > 0)
				{
					if (num28 == num29)
					{
						pass++;
					}
					else
					{
						fail++;
					}
				}
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(35, 3);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.czQ());
				defaultInterpolatedStringHandler.AppendFormatted(num28);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
				defaultInterpolatedStringHandler.AppendFormatted(num29);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.czq());
				defaultInterpolatedStringHandler.AppendFormatted(value30);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.czR());
				Console.WriteLine(defaultInterpolatedStringHandler.ToStringAndClear());
			}
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(28, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.czr());
			defaultInterpolatedStringHandler.AppendFormatted(EngineTuning.Builtin.Scan.StableFloorRatio);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.czS());
			defaultInterpolatedStringHandler.AppendFormatted(num23);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
			Console.WriteLine(defaultInterpolatedStringHandler.ToStringAndClear() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.czs());
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(46, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.czT());
			defaultInterpolatedStringHandler.AppendFormatted(num25);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BmB());
			defaultInterpolatedStringHandler.AppendFormatted(num24);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.czt());
			Console.WriteLine(defaultInterpolatedStringHandler.ToStringAndClear() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.czU());
			if (!flag21)
			{
				Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.czu());
			}
		}
		int num30 = 0;
		int num31 = 0;
		int num32 = 0;
		int num33 = 0;
		foreach (var item21 in list6)
		{
			var (value32, _) = item21;
			foreach (var item22 in item21.Item2.WarmFan)
			{
				float item8 = item22.EdgeC;
				float item9 = item22.HotC;
				int item10 = item22.Pct;
				bool item11 = item22.Raised;
				num30++;
				if (item11)
				{
					num32++;
				}
				else
				{
					num33++;
				}
				bool flag32 = WarmUpRules.NearBrake(item8, item9, GpuTuneService.ThermalBrakeEdgeC, GpuTuneService.ThermalBrakeHotspotC, GpuTuneService.ThermalHeadroomC);
				int fanEscalationStepPct = GpuTuneService.FanEscalationStepPct;
				int num34 = 85;
				bool flag33 = ((!item11) ? (WarmUpRules.NextFanPct(item10, fanEscalationStepPct, num34) == item10) : (WarmUpRules.NextFanPct(item10 - fanEscalationStepPct, fanEscalationStepPct, num34) == item10 || item10 == num34));
				if (flag32 && flag33)
				{
					num31++;
					continue;
				}
				List<string> list13 = fails;
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(54, 7);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BtF());
				defaultInterpolatedStringHandler.AppendFormatted(value32);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.czV());
				defaultInterpolatedStringHandler.AppendFormatted(item8, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ui());
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.czv());
				defaultInterpolatedStringHandler.AppendFormatted(item9, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ui());
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.czW());
				defaultInterpolatedStringHandler.AppendFormatted(item10);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BUq());
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.czw());
				defaultInterpolatedStringHandler.AppendFormatted(item11);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.czX());
				defaultInterpolatedStringHandler.AppendFormatted(flag32);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.czx());
				defaultInterpolatedStringHandler.AppendFormatted(flag33);
				list13.Add(defaultInterpolatedStringHandler.ToStringAndClear());
			}
		}
		if (num30 > 0)
		{
			if (num31 == num30)
			{
				pass++;
			}
			else
			{
				fail++;
			}
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(57, 4);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.czY());
			defaultInterpolatedStringHandler.AppendFormatted(num31);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
			defaultInterpolatedStringHandler.AppendFormatted(num30);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.czy());
			defaultInterpolatedStringHandler.AppendFormatted(num32);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.czZ());
			defaultInterpolatedStringHandler.AppendFormatted(num33);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.czz());
			Console.WriteLine(defaultInterpolatedStringHandler.ToStringAndClear());
		}
		int num35 = list6.Count<(string, UvTape)>(((string Name, UvTape Tape) x) => x.Tape.WarmSeconds > 0);
		if (num35 > 0 && !flag20)
		{
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(96, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DAA());
			defaultInterpolatedStringHandler.AppendFormatted(num35);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DAa());
			defaultInterpolatedStringHandler.AppendFormatted(EngineTuning.Builtin.Warm.TempPlateauC);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DAB());
			Console.WriteLine(defaultInterpolatedStringHandler.ToStringAndClear() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DAb());
		}
		Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DAC());
		if (num30 > 0)
		{
			Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DAc());
		}
		int num36 = 0;
		int num37 = 0;
		int num38 = 0;
		int num39 = 0;
		int num40 = 0;
		int num41 = 0;
		int num42 = 0;
		foreach (var item23 in list6)
		{
			string item12 = item23.Item1;
			UvTape item13 = item23.Item2;
			(int, int, int, int, int)? ceilingInputs = item13.CeilingInputs;
			if (ceilingInputs.HasValue)
			{
				(int, int, int, int, int) valueOrDefault = ceilingInputs.GetValueOrDefault();
				num36++;
				int num43 = ClockScanRules.Ceiling(valueOrDefault.Item2 >= 0, valueOrDefault.Item2, valueOrDefault.Item4, EngineTuning.Builtin.Scan);
				int num44 = BoundaryMemory.ClampCeiling(num43, valueOrDefault.Item5, 30000);
				if (valueOrDefault.Item5 > 0 && num43 < valueOrDefault.Item5)
				{
					num38++;
				}
				if (num44 == valueOrDefault.Item1)
				{
					num37++;
				}
				else
				{
					List<string> list14 = fails;
					defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(79, 6);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BtF());
					defaultInterpolatedStringHandler.AppendFormatted(item12);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DAD());
					defaultInterpolatedStringHandler.AppendFormatted(valueOrDefault.Item1 / 1000);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.czC());
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DAd());
					defaultInterpolatedStringHandler.AppendFormatted(num44 / 1000);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DAE());
					defaultInterpolatedStringHandler.AppendFormatted(valueOrDefault.Item2 / 1000);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DAe());
					defaultInterpolatedStringHandler.AppendFormatted(valueOrDefault.Item4 / 1000);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DAF());
					defaultInterpolatedStringHandler.AppendFormatted(valueOrDefault.Item5 / 1000);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
					list14.Add(defaultInterpolatedStringHandler.ToStringAndClear());
				}
			}
			(float, float)? warmPlateau = item13.WarmPlateau;
			if (warmPlateau.HasValue)
			{
				(float, float) valueOrDefault2 = warmPlateau.GetValueOrDefault();
				num39++;
				if (WarmUpRules.TempPlateau(valueOrDefault2.Item1, valueOrDefault2.Item2, EngineTuning.Builtin.Warm))
				{
					num40++;
				}
				else
				{
					List<string> list15 = fails;
					defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(76, 3);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BtF());
					defaultInterpolatedStringHandler.AppendFormatted(item12);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DAf());
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aeo());
					defaultInterpolatedStringHandler.AppendFormatted(valueOrDefault2.Item2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ui());
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BMS());
					defaultInterpolatedStringHandler.AppendFormatted(valueOrDefault2.Item1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ui());
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DAG());
					list15.Add(defaultInterpolatedStringHandler.ToStringAndClear());
				}
			}
			string golden = item13.Golden;
			if (golden != null)
			{
				num41++;
				if (golden.Length == 0)
				{
					num42++;
				}
			}
		}
		if (num36 > 0)
		{
			if (num37 == num36)
			{
				pass++;
			}
			else
			{
				fail++;
			}
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(69, 3);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DAg());
			defaultInterpolatedStringHandler.AppendFormatted(num37);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
			defaultInterpolatedStringHandler.AppendFormatted(num36);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DAH());
			defaultInterpolatedStringHandler.AppendFormatted(num38);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DAh());
			Console.WriteLine(defaultInterpolatedStringHandler.ToStringAndClear());
		}
		else
		{
			Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DAI());
		}
		if (num39 > 0)
		{
			if (num40 == num39)
			{
				pass++;
			}
			else
			{
				fail++;
			}
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(41, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DAi());
			defaultInterpolatedStringHandler.AppendFormatted(num40);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
			defaultInterpolatedStringHandler.AppendFormatted(num39);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DAJ());
			Console.WriteLine(defaultInterpolatedStringHandler.ToStringAndClear());
		}
		else
		{
			Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DAj());
		}
		if (num41 > 0)
		{
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(49, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DAK());
			defaultInterpolatedStringHandler.AppendFormatted(num41);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DAk());
			defaultInterpolatedStringHandler.AppendFormatted(num42);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DAL());
			Console.WriteLine(defaultInterpolatedStringHandler.ToStringAndClear() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DAl());
		}
		else
		{
			Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DAM());
		}
		List<double> list16 = (from x in list6.SelectMany<(string, UvTape), double>(((string Name, UvTape Tape) x) => x.Tape.NoiseSdPct)
			orderby x
			select x).ToList();
		if (list16.Count > 0)
		{
			int num45 = list16.Count((double x) => !NoiseGate.Usable(x));
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(79, 6);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DAm());
			defaultInterpolatedStringHandler.AppendFormatted(list16.Count);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DAN());
			defaultInterpolatedStringHandler.AppendFormatted(list16[list16.Count / 2], _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.vb());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bme());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DAn());
			defaultInterpolatedStringHandler.AppendFormatted(list16[(int)((double)list16.Count * 0.9)], _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.vb());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DAO());
			defaultInterpolatedStringHandler.AppendFormatted(list16[list16.Count - 1], _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.vb());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bme());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DAo());
			defaultInterpolatedStringHandler.AppendFormatted(EngineTuning.Builtin.Noise.MaxScoreSdPct, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ui());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DAP());
			defaultInterpolatedStringHandler.AppendFormatted(num45);
			Console.WriteLine(defaultInterpolatedStringHandler.ToStringAndClear());
			if (list16.Count >= 20)
			{
				bool num46 = num45 <= list16.Count / 20;
				if (num46)
				{
					pass++;
				}
				else
				{
					fail++;
				}
				if (!num46)
				{
					List<string> list17 = fails;
					defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(72, 3);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DAp());
					defaultInterpolatedStringHandler.AppendFormatted(EngineTuning.Builtin.Noise.MaxScoreSdPct);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DAQ());
					defaultInterpolatedStringHandler.AppendFormatted(num45);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BmB());
					defaultInterpolatedStringHandler.AppendFormatted(list16.Count);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DAq());
					list17.Add(defaultInterpolatedStringHandler.ToStringAndClear());
				}
			}
		}
		List<(string, UvTape)> list18 = list6.Where<(string, UvTape)>(((string Name, UvTape Tape) x) => x.Tape.CapRungs.Count > 0).ToList();
		int num47 = 0;
		int num48 = 0;
		foreach (var item24 in list18.Select<(string, UvTape), (string, UvTape)>(((string Name, UvTape Tape) x) => (Name: x.Name, Tape: x.Tape)))
		{
			string item14 = item24.Item1;
			UvTape item15 = item24.Item2;
			double? capChosenPct = item15.CapChosenPct;
			if (!capChosenPct.HasValue)
			{
				continue;
			}
			double valueOrDefault3 = capChosenPct.GetValueOrDefault();
			double? num49 = null;
			foreach (var (value33, num50, num51) in item15.CapRungs)
			{
				if (num50 < num51)
				{
					break;
				}
				num49 = value33;
			}
			num47++;
			if (num49.HasValue && Math.Abs(num49.GetValueOrDefault() - valueOrDefault3) < 0.05)
			{
				num48++;
				pass++;
				continue;
			}
			fail++;
			List<string> list19 = fails;
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(56, 3);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DAR());
			defaultInterpolatedStringHandler.AppendFormatted(item14);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DAr());
			defaultInterpolatedStringHandler.AppendFormatted(num49?.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ui()) ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BGr());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BUq());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DAS());
			defaultInterpolatedStringHandler.AppendFormatted(valueOrDefault3, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ui());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DAs());
			list19.Add(defaultInterpolatedStringHandler.ToStringAndClear());
		}
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(72, 4);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DAT());
		defaultInterpolatedStringHandler.AppendFormatted(num48);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BmB());
		defaultInterpolatedStringHandler.AppendFormatted(num47);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DAt());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aeo());
		defaultInterpolatedStringHandler.AppendFormatted(list18.Count);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DAU());
		defaultInterpolatedStringHandler.AppendFormatted(list18.Sum<(string, UvTape)>(((string Name, UvTape Tape) x) => x.Tape.CapRungs.Count));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CGB());
		Console.WriteLine(defaultInterpolatedStringHandler.ToStringAndClear() + ((num47 == 0) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DAu() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()));
		int num52 = list6.Count<(string, UvTape)>(((string Name, UvTape Tape) x) => x.Tape.BurstPulses > 0);
		int value34 = list6.Sum<(string, UvTape)>(((string Name, UvTape Tape) x) => x.Tape.BurstPulses);
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(46, 3);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DAV());
		defaultInterpolatedStringHandler.AppendFormatted(num52);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BmB());
		defaultInterpolatedStringHandler.AppendFormatted(list6.Count);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DAv());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aeo());
		defaultInterpolatedStringHandler.AppendFormatted(value34);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DAW());
		Console.WriteLine(defaultInterpolatedStringHandler.ToStringAndClear() + ((num52 == 0) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DAw() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()));
		List<(string, UvTape)> list20 = list6.Where<(string, UvTape)>(((string Name, UvTape Tape) x) => x.Tape.MaxCoolAccepted.HasValue && x.Tape.MaxCoolClock.HasValue).ToList();
		int num53 = 0;
		List<string> list21 = new List<string>();
		int num54 = 0;
		List<string> list22 = new List<string>();
		int num55 = 0;
		foreach (var item25 in list20)
		{
			UvTape item16 = item25.Item2;
			(double, double, int) value35 = item16.MaxCoolClock.Value;
			if (MaxCoolPhase.LockFor((int)Math.Round(value35.Item1)) == value35.Item3)
			{
				num54++;
			}
			else
			{
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(17, 3);
				defaultInterpolatedStringHandler.AppendFormatted(item25.Item1);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DAr());
				defaultInterpolatedStringHandler.AppendFormatted(MaxCoolPhase.LockFor((int)Math.Round(value35.Item1)));
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BMX());
				defaultInterpolatedStringHandler.AppendFormatted(value35.Item3);
				list22.Add(defaultInterpolatedStringHandler.ToStringAndClear());
			}
			(double, double)? maxCoolPower = item16.MaxCoolPower;
			int num56;
			if (maxCoolPower.HasValue)
			{
				(double, double) valueOrDefault4 = maxCoolPower.GetValueOrDefault();
				num56 = ((valueOrDefault4.Item1 >= valueOrDefault4.Item2) ? 1 : 0);
			}
			else
			{
				num56 = 0;
			}
			bool flag34 = (byte)num56 != 0;
			maxCoolPower = item16.MaxCoolTemp;
			int num57;
			if (maxCoolPower.HasValue)
			{
				(double, double) valueOrDefault5 = maxCoolPower.GetValueOrDefault();
				num57 = ((valueOrDefault5.Item1 >= valueOrDefault5.Item2) ? 1 : 0);
			}
			else
			{
				num57 = 0;
			}
			bool flag35 = (byte)num57 != 0;
			bool maxCoolMeasuredBlind = item16.MaxCoolMeasuredBlind;
			bool flag36 = MaxCoolPhase.ClockMoved((float)value35.Item2, value35.Item1);
			(bool, string) tuple7 = MaxCoolPhase.Decide(unstable: false, flag36, flag34, flag35, maxCoolMeasuredBlind, item16.MaxCoolBasis);
			if (!flag36 && !(flag34 || flag35 || maxCoolMeasuredBlind))
			{
				num55++;
			}
			if (tuple7.Item1 == item16.MaxCoolAccepted)
			{
				num53++;
				continue;
			}
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(20, 4);
			defaultInterpolatedStringHandler.AppendFormatted(item25.Item1);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DAr());
			defaultInterpolatedStringHandler.AppendFormatted(tuple7.Item1 ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DAx() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DAX());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BMX());
			defaultInterpolatedStringHandler.AppendFormatted(item16.MaxCoolAccepted.Value ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DAx() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DAX());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EV());
			defaultInterpolatedStringHandler.AppendFormatted(tuple7.Item2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
			list21.Add(defaultInterpolatedStringHandler.ToStringAndClear());
		}
		int num58 = list20.Count<(string, UvTape)>(((string Name, UvTape Tape) x) => x.Tape.MaxCoolAccepted.GetValueOrDefault());
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(60, 6);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DAY());
		defaultInterpolatedStringHandler.AppendFormatted(num53);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BmB());
		defaultInterpolatedStringHandler.AppendFormatted(list20.Count);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DAy());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aeo());
		defaultInterpolatedStringHandler.AppendFormatted(num58);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DAZ());
		defaultInterpolatedStringHandler.AppendFormatted(list20.Count - num58);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DAz());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DaA());
		defaultInterpolatedStringHandler.AppendFormatted(num54);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BmB());
		defaultInterpolatedStringHandler.AppendFormatted(list20.Count);
		Console.WriteLine(defaultInterpolatedStringHandler.ToStringAndClear() + ((list20.Count == 0) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Daa() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()));
		if (list20.Count > 0)
		{
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(52, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DaB());
			defaultInterpolatedStringHandler.AppendFormatted(num55);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dab());
			Console.WriteLine(defaultInterpolatedStringHandler.ToStringAndClear() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DaC().Replace(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dac(), num55.ToString()) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DaD());
		}
		foreach (string item26 in list21.Take(6))
		{
			Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dad() + item26);
		}
		foreach (string item27 in list22.Take(3))
		{
			Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DaE() + item27);
		}
		int num59 = list6.Count<(string, UvTape)>(((string Name, UvTape Tape) x) => x.Tape.ScanStopKind == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DHF());
		List<(float, float, int, bool)> list23 = list6.SelectMany<(string, UvTape), (float, float, int, bool)>(((string Name, UvTape Tape) x) => x.Tape.WarmFan).ToList();
		float value36 = ((list23.Count > 0) ? list23.Max<(float, float, int, bool)>(((float EdgeC, float HotC, int Pct, bool Raised) w) => w.EdgeC) : 0f);
		float value37 = ((list23.Count > 0) ? list23.Max<(float, float, int, bool)>(((float EdgeC, float HotC, int Pct, bool Raised) w) => w.HotC) : 0f);
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(96, 6);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dae());
		defaultInterpolatedStringHandler.AppendFormatted(num59);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BmB());
		defaultInterpolatedStringHandler.AppendFormatted(list6.Count);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DaF());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Daf());
		defaultInterpolatedStringHandler.AppendFormatted(value36, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ui());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DaG());
		defaultInterpolatedStringHandler.AppendFormatted(value37, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ui());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dag());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DaH());
		defaultInterpolatedStringHandler.AppendFormatted(EngineTuning.Builtin.Therm.BrakeEdgeC);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
		defaultInterpolatedStringHandler.AppendFormatted(EngineTuning.Builtin.Therm.BrakeHotspotC);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
		Console.WriteLine(defaultInterpolatedStringHandler.ToStringAndClear() + ((num59 == 0) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dah() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()));
		List<(string, UvTape)> list24 = list6.Where<(string, UvTape)>(delegate((string Name, UvTape Tape) x)
		{
			string recipeInEffect = x.Tape.RecipeInEffect;
			return recipeInEffect != null && recipeInEffect.Length > 0;
		}).ToList();
		int value38 = list24.Count<(string, UvTape)>(((string Name, UvTape Tape) x) => x.Tape.RecipeFromServer.GetValueOrDefault());
		int value39 = list24.Count<(string, UvTape)>(((string Name, UvTape Tape) x) => x.Tape.RecipeEngine == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eb());
		int value40 = list24.Count<(string, UvTape)>(((string Name, UvTape Tape) x) => x.Tape.RecipeTuneOn == false);
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(82, 5);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DaI());
		defaultInterpolatedStringHandler.AppendFormatted(list24.Count);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BmB());
		defaultInterpolatedStringHandler.AppendFormatted(list6.Count);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dai());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DaJ());
		defaultInterpolatedStringHandler.AppendFormatted(value38);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Daj());
		defaultInterpolatedStringHandler.AppendFormatted(value39);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DaK());
		defaultInterpolatedStringHandler.AppendFormatted(value40);
		Console.WriteLine(defaultInterpolatedStringHandler.ToStringAndClear() + ((list24.Count == 0) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dak() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()));
		int num60 = 0;
		int num61 = 0;
		int num62 = 0;
		foreach (var (value41, uvTape5) in list6)
		{
			foreach (var kneeTransient in uvTape5.KneeTransients)
			{
				int khz = kneeTransient.Khz;
				double item17 = kneeTransient.First;
				double item18 = kneeTransient.Confirm;
				num60++;
				List<(int, double)> list25 = uvTape5.ScanSteps.Where(((int Khz, double Score) x) => x.Khz < khz).ToList();
				if (list25.Count != 0)
				{
					double num63 = list25.Max<(int, double)>(((int Khz, double Score) x) => x.Score);
					bool flag37 = ClockScanRules.LooksLikeKnee(item17, num63, EngineTuning.Builtin.Scan);
					bool flag38 = ClockScanRules.KneeConfirmed(item18, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), num63, EngineTuning.Builtin.Scan);
					if (flag37 && !flag38)
					{
						num61++;
					}
					else
					{
						List<string> list26 = fails;
						defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(78, 7);
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BtF());
						defaultInterpolatedStringHandler.AppendFormatted(value41);
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DaL());
						defaultInterpolatedStringHandler.AppendFormatted(khz / 1000);
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dal());
						defaultInterpolatedStringHandler.AppendFormatted(item17, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DaM());
						defaultInterpolatedStringHandler.AppendFormatted(item18, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dam());
						defaultInterpolatedStringHandler.AppendFormatted(num63, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DaN());
						defaultInterpolatedStringHandler.AppendFormatted(flag37);
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.COu());
						defaultInterpolatedStringHandler.AppendFormatted(flag38);
						list26.Add(defaultInterpolatedStringHandler.ToStringAndClear());
					}
					int num64 = Math.Max(0, list25.OrderByDescending<(int, double), double>(((int Khz, double Score) x) => x.Score).First().Item1 - 30000);
					num62 = Math.Max(num62, (uvTape5.MarginAfterKhz - num64) / 1000);
				}
			}
		}
		if (num60 > 0)
		{
			if (num61 == num60)
			{
				pass++;
			}
			else
			{
				fail++;
			}
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(56, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dan());
			defaultInterpolatedStringHandler.AppendFormatted(num61);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
			defaultInterpolatedStringHandler.AppendFormatted(num60);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DaO());
			string text4 = defaultInterpolatedStringHandler.ToStringAndClear();
			string text5;
			if (num62 <= 0)
			{
				text5 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
			}
			else
			{
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(37, 1);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dao());
				defaultInterpolatedStringHandler.AppendFormatted(num62);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DaP());
				text5 = defaultInterpolatedStringHandler.ToStringAndClear();
			}
			Console.WriteLine(text4 + text5);
			Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dap());
		}
		else
		{
			Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DaQ());
		}
		int num65 = 0;
		double num66 = 0.0;
		foreach (var (value42, uvTape6) in list6)
		{
			if (!(uvTape6.LockedRefMv <= 0f) && !(uvTape6.FreeRefMv <= 0f) && !(uvTape6.AppliedMv <= 0f))
			{
				num65++;
				float num67 = uvTape6.FreeRefMv - uvTape6.LockedRefMv;
				num66 = Math.Max(num66, num67);
				if (num67 >= 0f)
				{
					pass++;
					continue;
				}
				fail++;
				List<string> list27 = fails;
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(66, 3);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BtF());
				defaultInterpolatedStringHandler.AppendFormatted(value42);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Daq());
				defaultInterpolatedStringHandler.AppendFormatted(uvTape6.LockedRefMv, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DaR());
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dar());
				defaultInterpolatedStringHandler.AppendFormatted(uvTape6.FreeRefMv, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DaS());
				list27.Add(defaultInterpolatedStringHandler.ToStringAndClear());
			}
		}
		if (num65 > 0)
		{
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(116, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Das());
			defaultInterpolatedStringHandler.AppendFormatted(num65);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DaT());
			defaultInterpolatedStringHandler.AppendFormatted(num66, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dat());
			Console.WriteLine(defaultInterpolatedStringHandler.ToStringAndClear());
		}
		else
		{
			Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DaU());
		}
		List<string> list28 = new List<string>();
		int num68 = 0;
		int num69 = 0;
		int num70 = 0;
		double num71 = double.MaxValue;
		foreach (var (value43, uvTape7) in list6)
		{
			if (uvTape7.PerfGateScore <= 0.0 || uvTape7.StockScore <= 0.0)
			{
				num69++;
				continue;
			}
			if (!uvTape7.PerfGateClockMhz.HasValue || !uvTape7.StockClockMhz.HasValue)
			{
				num70++;
			}
			num71 = Math.Min(num71, uvTape7.GainFloorPct);
			bool flag39 = ClockReadbackTrust.Stuck(uvTape7.PerfGateScore, uvTape7.PerfGateClockMhz, uvTape7.StockScore, uvTape7.StockClockMhz, uvTape7.GainFloorPct);
			bool gateCollapsed = uvTape7.GateCollapsed;
			if (flag39 != gateCollapsed)
			{
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(84, 8);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BtF());
				defaultInterpolatedStringHandler.AppendFormatted(value43);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dau());
				defaultInterpolatedStringHandler.AppendFormatted(flag39);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DaV());
				defaultInterpolatedStringHandler.AppendFormatted(gateCollapsed);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dav());
				defaultInterpolatedStringHandler.AppendFormatted(uvTape7.PerfGateScore, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BZn());
				defaultInterpolatedStringHandler.AppendFormatted(uvTape7.PerfGateClockMhz, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DaW());
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Daw());
				defaultInterpolatedStringHandler.AppendFormatted(uvTape7.StockScore, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BZn());
				defaultInterpolatedStringHandler.AppendFormatted(uvTape7.StockClockMhz, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DaX());
				defaultInterpolatedStringHandler.AppendFormatted(uvTape7.GainFloorPct);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZA());
				list28.Add(defaultInterpolatedStringHandler.ToStringAndClear());
			}
			else if (flag39)
			{
				pass++;
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(48, 4);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dax());
				defaultInterpolatedStringHandler.AppendFormatted(value43);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DaY());
				defaultInterpolatedStringHandler.AppendFormatted(uvTape7.StockClockMhz, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aeb());
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Day());
				defaultInterpolatedStringHandler.AppendFormatted(uvTape7.PerfGateScore, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BMS());
				defaultInterpolatedStringHandler.AppendFormatted(uvTape7.StockScore, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
				list28.Add(defaultInterpolatedStringHandler.ToStringAndClear());
			}
			else
			{
				pass++;
				num68++;
			}
		}
		foreach (string item28 in list28.Where((string l) => l.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fpE(), StringComparison.Ordinal)))
		{
			fail++;
			fails.Add(item28);
		}
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(126, 4);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DaZ());
		defaultInterpolatedStringHandler.AppendFormatted(list28.Count((string l) => l.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fpe(), StringComparison.Ordinal)));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Daz());
		defaultInterpolatedStringHandler.AppendFormatted(num68);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DBA());
		defaultInterpolatedStringHandler.AppendFormatted(num69);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DBa());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oW());
		defaultInterpolatedStringHandler.AppendFormatted(num70);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DBB());
		Console.WriteLine(defaultInterpolatedStringHandler.ToStringAndClear());
		if (num70 == 0)
		{
			Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DBb());
		}
		if (num71 < double.MaxValue)
		{
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(51, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DBC());
			defaultInterpolatedStringHandler.AppendFormatted(num71, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uN());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DBc());
			defaultInterpolatedStringHandler.AppendFormatted(EngineTuning.Builtin.Guard.ClockStuckMinGainPct);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DBD());
			Console.WriteLine(defaultInterpolatedStringHandler.ToStringAndClear() + ((num71 < EngineTuning.Builtin.Guard.ClockStuckMinGainPct) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DBE() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DBd()));
		}
		foreach (string item29 in list28.Where((string l) => l.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fpe(), StringComparison.Ordinal)))
		{
			Console.WriteLine(item29);
		}
		if (num4 > 0)
		{
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(63, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bmg());
			defaultInterpolatedStringHandler.AppendFormatted(num4);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DBe());
			Console.WriteLine(defaultInterpolatedStringHandler.ToStringAndClear() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DBF());
		}
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(80, 4);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DBf());
		defaultInterpolatedStringHandler.AppendFormatted(list3.Count);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DBG());
		defaultInterpolatedStringHandler.AppendFormatted(list.Count);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DBg());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ti());
		defaultInterpolatedStringHandler.AppendFormatted(num);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DBH());
		defaultInterpolatedStringHandler.AppendFormatted(list3.Count - num);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DBh());
		Console.WriteLine(defaultInterpolatedStringHandler.ToStringAndClear());
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(14, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qk());
		defaultInterpolatedStringHandler.AppendFormatted(pass);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bfx());
		defaultInterpolatedStringHandler.AppendFormatted(fail);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BPf());
		Console.WriteLine(defaultInterpolatedStringHandler.ToStringAndClear());
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(46, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qk());
		defaultInterpolatedStringHandler.AppendFormatted(num2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aez());
		defaultInterpolatedStringHandler.AppendFormatted(list3.Count);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DBI());
		Console.WriteLine(defaultInterpolatedStringHandler.ToStringAndClear());
		foreach (string item30 in fails)
		{
			Console.WriteLine(item30);
		}
		if (list5.Count > 0)
		{
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(44, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aFQ());
			defaultInterpolatedStringHandler.AppendFormatted(list5.Count);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DBi());
			Console.WriteLine(defaultInterpolatedStringHandler.ToStringAndClear());
			foreach (string item31 in list5)
			{
				Console.WriteLine(item31);
			}
		}
		if (list4.Count > 0)
		{
			Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DBJ());
			foreach (string item32 in list4)
			{
				Console.WriteLine(item32);
			}
		}
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(33, 1);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DBj());
		defaultInterpolatedStringHandler.AppendFormatted(list2.Count);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DBK());
		Console.WriteLine(defaultInterpolatedStringHandler.ToStringAndClear());
		foreach (IGrouping<string, string> item33 in from g in list2.GroupBy(delegate(string x)
			{
				int num72 = x.IndexOf(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ti(), StringComparison.Ordinal) + 3;
				return x.Substring(num72, x.Length - num72);
			})
			orderby g.Count() descending
			select g)
		{
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(4, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qk());
			defaultInterpolatedStringHandler.AppendFormatted(item33.Count(), 3);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qk());
			defaultInterpolatedStringHandler.AppendFormatted(item33.Key);
			Console.WriteLine(defaultInterpolatedStringHandler.ToStringAndClear());
		}
		string value44;
		if (fail != 0)
		{
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(32, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DBk());
			defaultInterpolatedStringHandler.AppendFormatted(fail);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BNY());
			defaultInterpolatedStringHandler.AppendFormatted(pass);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BNy());
			value44 = defaultInterpolatedStringHandler.ToStringAndClear();
		}
		else
		{
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(82, 3);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DBL());
			defaultInterpolatedStringHandler.AppendFormatted(pass);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BNz());
			defaultInterpolatedStringHandler.AppendFormatted(list3.Count);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BnA());
			defaultInterpolatedStringHandler.AppendFormatted(list3.Count - list5.Count);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DBl());
			value44 = defaultInterpolatedStringHandler.ToStringAndClear();
		}
		Console.WriteLine(value44);
		return (fail != 0) ? 1 : 0;
	}

	private static int GateOffsetFromTrace(IReadOnlyList<string> trace)
	{
		for (int num = trace.Count - 1; num >= 0; num--)
		{
			Match match = Regex.Match(trace[num], _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DBM());
			if (match.Success)
			{
				return int.Parse(match.Groups[1].Value, CultureInfo.InvariantCulture) * 1000;
			}
		}
		return -1;
	}

	private static IEnumerable<string> ReadLines(string path)
	{
		using Stream fs = File.OpenRead(path);
		using Stream s = (path.EndsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BCl(), StringComparison.OrdinalIgnoreCase) ? new GZipStream(fs, CompressionMode.Decompress) : fs);
		using StreamReader sr = new StreamReader(s);
		while (true)
		{
			string text = sr.ReadLine();
			if (text != null)
			{
				yield return text;
				continue;
			}
			break;
		}
	}
}
