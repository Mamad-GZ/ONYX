using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.Json;
using ONYX.App.Engine;
using ONYX.App.Services;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Testing;

internal static class JournalSelftest
{
	internal static int Run()
	{
		int pass = 0;
		int fail = 0;
		string text6 = Path.Combine(Path.GetTempPath(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bYS());
		try
		{
			Directory.Delete(text6, recursive: true);
		}
		catch
		{
		}
		Directory.CreateDirectory(text6);
		string path = Path.Combine(text6, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bYs());
		List<string> list = new List<string>();
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler;
		using (RunJournal runJournal = OpenAt(path))
		{
			Chk(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bYT(), runJournal.Alive, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bYt() + runJournal.Path);
			runJournal.Header(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bYU(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bYu(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.YH(), new Dictionary<string, object>
			{
				[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bYV()] = 300000,
				[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bYv()] = 270000
			});
			runJournal.Bench(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bYW(), 10, sampled: true, 2, 1593.0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bYw(), 255000, 1950, timedOut: false, stalled: false, cancelled: false, new Dictionary<string, object>
			{
				[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bYX()] = 875f,
				[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bIY()] = 9
			});
			runJournal.Bench(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bYx(), 10, sampled: false, 0, 0.0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), null, 0, timedOut: true, stalled: false, cancelled: false, new Dictionary<string, object>());
			runJournal.Step(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bYY(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bYy());
			runJournal.End(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ayc(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			string text7 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bYZ();
			bool ok2 = runJournal.Written == 5;
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(8, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bYz());
			defaultInterpolatedStringHandler.AppendFormatted(runJournal.Written);
			Chk(text7, ok2, defaultInterpolatedStringHandler.ToStringAndClear());
		}
		try
		{
			list.AddRange(File.ReadAllLines(path));
		}
		catch (Exception ex)
		{
			Chk(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.byA(), ok: false, ex.Message);
		}
		string text8 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bya();
		bool ok3 = list.Count == 5;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(6, 1);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZk());
		defaultInterpolatedStringHandler.AppendFormatted(list.Count);
		Chk(text8, ok3, defaultInterpolatedStringHandler.ToStringAndClear());
		List<JsonElement> list2 = new List<JsonElement>();
		foreach (string item3 in list)
		{
			try
			{
				list2.Add(JsonDocument.Parse(item3).RootElement.Clone());
			}
			catch (Exception ex2)
			{
				Chk(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.byB(), ok: false, ex2.Message + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.byb() + Trim(item3));
			}
		}
		if (list2.Count == 5)
		{
			List<int> list3 = list2.Select((JsonElement d) => d.GetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EkG()).GetInt32()).ToList();
			Chk(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.byC(), list3.SequenceEqual(Enumerable.Range(1, list3.Count)), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.byc() + string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG(), list3) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cY());
			Chk(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.byD(), list2[0].GetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.byd()).TryGetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bYV(), out var value) && value.GetInt32() == 300000, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.byE());
			Chk(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bye(), list2[1].GetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.byF()).GetInt32() == 255000, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.byf());
			(string, int)[] array = new(string, int)[2]
			{
				(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.byG(), 1),
				(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.byG(), 2)
			};
			for (int i = 0; i < array.Length; i++)
			{
				(string, int) tuple = array[i];
				string item = tuple.Item1;
				int item2 = tuple.Item2;
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(25, 2);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ayj());
				defaultInterpolatedStringHandler.AppendFormatted(item);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.byg());
				defaultInterpolatedStringHandler.AppendFormatted(item2);
				string text9 = defaultInterpolatedStringHandler.ToStringAndClear();
				JsonElement value2;
				bool flag = list2[item2].TryGetProperty(item, out value2);
				if (flag)
				{
					flag = (int)(value2.ValueKind - 5) <= 1;
				}
				Chk(text9, flag, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.byH());
			}
			Chk(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.byh(), list2[2].GetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.byI()).GetBoolean() && list2[2].GetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.byF()).ValueKind == JsonValueKind.Null, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.byi());
		}
		RunJournal runJournal2 = OpenAt(Path.Combine(text6, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.byJ(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.byj()));
		Chk(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.byK(), !runJournal2.Alive, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.byk());
		try
		{
			runJournal2.Header(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ua(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.byL(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.byl(), new Dictionary<string, object>());
			runJournal2.Bench(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bt(), 1, sampled: true, 1, 1.0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bT(), 1, 0, timedOut: false, stalled: false, cancelled: false, new Dictionary<string, object>());
			runJournal2.Step(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aJv(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aJw());
			runJournal2.End(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BsJ(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bIY());
			runJournal2.Dispose();
			string text10 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.byM();
			bool ok4 = runJournal2.Written == 0;
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(8, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bYz());
			defaultInterpolatedStringHandler.AppendFormatted(runJournal2.Written);
			Chk(text10, ok4, defaultInterpolatedStringHandler.ToStringAndClear());
		}
		catch (Exception ex3)
		{
			Chk(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bym(), ok: false, ex3.GetType().Name);
		}
		try
		{
			SimPort simPort = new SimPort(SimPort.Spec.Rtx3070Ti);
			JournallingPort journallingPort = new JournallingPort(new SimPort(SimPort.Spec.Rtx3070Ti), runJournal2);
			LeverWrite leverWrite = simPort.Write(new LeverSet(30000, 1950, 0, 0, 0, 0));
			LeverWrite leverWrite2 = journallingPort.Write(new LeverSet(30000, 1950, 0, 0, 0, 0));
			string text11 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.byN();
			bool ok5 = leverWrite == leverWrite2;
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(16, 4);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.byn());
			defaultInterpolatedStringHandler.AppendFormatted(leverWrite.Seat);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
			defaultInterpolatedStringHandler.AppendFormatted(leverWrite.Why);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.byO());
			defaultInterpolatedStringHandler.AppendFormatted(leverWrite2.Seat);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
			defaultInterpolatedStringHandler.AppendFormatted(leverWrite2.Why);
			Chk(text11, ok5, defaultInterpolatedStringHandler.ToStringAndClear());
			BenchObserved benchObserved = simPort.Bench(10, sampled: true);
			BenchObserved benchObserved2 = journallingPort.Bench(10, sampled: true);
			string text12 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.byo();
			bool ok6 = benchObserved == benchObserved2;
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(26, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.byP());
			defaultInterpolatedStringHandler.AppendFormatted(benchObserved.Score, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.byp());
			defaultInterpolatedStringHandler.AppendFormatted(benchObserved2.Score, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
			Chk(text12, ok6, defaultInterpolatedStringHandler.ToStringAndClear());
		}
		catch (Exception ex4)
		{
			Chk(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.byQ(), ok: false, ex4.GetType().Name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cz() + ex4.Message);
		}
		string text13 = J(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.byq());
		string text14 = J(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.byR());
		string text15 = J(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.byr());
		JournalPort journalPort = JournalPort.FromLines(new string[3] { text13, text14, text15 });
		BenchObserved benchObserved3 = journalPort.Bench(12, sampled: true);
		BenchObserved benchObserved4 = journalPort.Bench(12, sampled: true);
		string text16 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.byS();
		bool ok7 = benchObserved3.MaxEdgeC.GetValueOrDefault() == 88.5f;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(9, 1);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bys());
		defaultInterpolatedStringHandler.AppendFormatted(benchObserved3.MaxEdgeC);
		Chk(text16, ok7, defaultInterpolatedStringHandler.ToStringAndClear());
		string text17 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.byT();
		bool ok8 = benchObserved3.MaxHotC.GetValueOrDefault() == 104f;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(8, 1);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.byt());
		defaultInterpolatedStringHandler.AppendFormatted(benchObserved3.MaxHotC);
		Chk(text17, ok8, defaultInterpolatedStringHandler.ToStringAndClear());
		string text18 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.byU();
		bool ok9 = benchObserved3.PeakEdgeC.GetValueOrDefault() == 88.5f && benchObserved3.EdgeC.GetValueOrDefault() == 84f;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(11, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BQH());
		defaultInterpolatedStringHandler.AppendFormatted(benchObserved3.PeakEdgeC);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.byu());
		defaultInterpolatedStringHandler.AppendFormatted(benchObserved3.EdgeC);
		Chk(text18, ok9, defaultInterpolatedStringHandler.ToStringAndClear());
		string text19 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.byV();
		bool ok10 = !benchObserved3.HotC.HasValue && benchObserved3.PeakHotC.GetValueOrDefault() == 104f;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(11, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.byv());
		defaultInterpolatedStringHandler.AppendFormatted(benchObserved3.HotC);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.byW());
		defaultInterpolatedStringHandler.AppendFormatted(benchObserved3.PeakHotC);
		Chk(text19, ok10, defaultInterpolatedStringHandler.ToStringAndClear());
		string text20 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.byw();
		bool ok11 = !benchObserved4.MaxEdgeC.HasValue && !benchObserved4.MaxHotC.HasValue;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(16, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.byX());
		defaultInterpolatedStringHandler.AppendFormatted(benchObserved4.MaxEdgeC);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.byx());
		defaultInterpolatedStringHandler.AppendFormatted(benchObserved4.MaxHotC);
		Chk(text20, ok11, defaultInterpolatedStringHandler.ToStringAndClear());
		string text21 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.byY();
		bool ok12 = benchObserved4.PeakEdgeC.GetValueOrDefault() == 71f && !benchObserved4.PeakHotC.HasValue;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(18, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.byy());
		defaultInterpolatedStringHandler.AppendFormatted(benchObserved4.PeakEdgeC);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.byZ());
		defaultInterpolatedStringHandler.AppendFormatted(benchObserved4.PeakHotC);
		Chk(text21, ok12, defaultInterpolatedStringHandler.ToStringAndClear());
		try
		{
			Directory.Delete(text6, recursive: true);
		}
		catch
		{
		}
		string value3;
		if (fail != 0)
		{
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(35, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.byz());
			defaultInterpolatedStringHandler.AppendFormatted(fail);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BNY());
			defaultInterpolatedStringHandler.AppendFormatted(pass);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BNy());
			value3 = defaultInterpolatedStringHandler.ToStringAndClear();
		}
		else
		{
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(36, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bZA());
			defaultInterpolatedStringHandler.AppendFormatted(pass);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BJw());
			value3 = defaultInterpolatedStringHandler.ToStringAndClear();
		}
		Console.WriteLine(value3);
		return (fail != 0) ? 1 : 0;
		void Chk(string text5, bool ok, string detail)
		{
			if (ok)
			{
				pass++;
			}
			else
			{
				fail++;
				Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BtF() + text5 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cz() + detail);
			}
		}
		static string J(string s)
		{
			return s.Replace('\'', '"');
		}
	}

	private static RunJournal OpenAt(string path)
	{
		return RunJournal.OpenAtPath(path);
	}

	private static string Trim(string s)
	{
		if (s.Length > 90)
		{
			return s.Substring(0, 90) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BDv();
		}
		return s;
	}
}
