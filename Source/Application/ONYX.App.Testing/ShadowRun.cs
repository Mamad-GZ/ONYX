using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Runtime.CompilerServices;
using ONYX.App.Engine;
using ONYX.App.Services;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Testing;

internal static class ShadowRun
{
	internal static int Run(string[] args)
	{
		if (args.Length < 2)
		{
			Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cUw());
			Console.WriteLine();
			Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cUX());
			Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bwM() + LogService.LogDirectory);
			return 2;
		}
		string text = args[0];
		string text2 = args[1];
		string[] array = new string[2] { text, text2 };
		foreach (string text3 in array)
		{
			if (!File.Exists(text3))
			{
				Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cUx() + text3);
				return 2;
			}
		}
		string[] array2 = File.ReadAllLines(text);
		UvTape uvTape = UvTape.Parse(Path.GetFileName(text2), ReadLog(text2));
		Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cUY());
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(24, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cUy());
		defaultInterpolatedStringHandler.AppendFormatted(Path.GetFileName(text));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.vg());
		defaultInterpolatedStringHandler.AppendFormatted(array2.Length);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cUZ());
		Console.WriteLine(defaultInterpolatedStringHandler.ToStringAndClear());
		Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cUz() + Path.GetFileName(text2));
		Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cuA() + ((uvTape.Gpu.Length > 0) ? uvTape.Gpu : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oj()) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cua() + ((uvTape.AppVersion.Length > 0) ? uvTape.AppVersion : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oj()));
		Console.WriteLine();
		JournalPort journalPort = JournalPort.FromLines(array2);
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(53, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cuB());
		defaultInterpolatedStringHandler.AppendFormatted(journalPort.WritesInTape);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cub());
		defaultInterpolatedStringHandler.AppendFormatted(journalPort.BenchesInTape);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cuC());
		Console.WriteLine(defaultInterpolatedStringHandler.ToStringAndClear());
		if (journalPort.OffsetKeyed && !journalPort.LockRecorded)
		{
			Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cuc());
		}
		Console.WriteLine(journalPort.OffsetKeyed ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cud() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cuD());
		if (journalPort.RunId.Length > 0 && uvTape.RunId.Length > 0 && !string.Equals(journalPort.RunId, uvTape.RunId, StringComparison.OrdinalIgnoreCase))
		{
			Console.WriteLine();
			Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cuE() + journalPort.RunId + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cue() + uvTape.RunId);
			Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cuF());
			Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cuf());
			return 2;
		}
		int count = uvTape.Points.Count;
		if (journalPort.BenchesInTape < count)
		{
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(146, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cuG());
			defaultInterpolatedStringHandler.AppendFormatted(count);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cug());
			defaultInterpolatedStringHandler.AppendFormatted(journalPort.BenchesInTape);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cuH());
			Console.WriteLine(defaultInterpolatedStringHandler.ToStringAndClear());
		}
		else
		{
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(74, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cuh());
			defaultInterpolatedStringHandler.AppendFormatted(count);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cuI());
			Console.WriteLine(defaultInterpolatedStringHandler.ToStringAndClear());
		}
		if (!uvTape.IsReplayable(out var why))
		{
			Console.WriteLine();
			Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cui() + why + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cuJ());
			Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cuj());
			return 0;
		}
		TuneCtx ctx = new TuneCtx();
		TuneOutcome tuneOutcome = TunePump.Drive(ctx, TuneEngine.UvPhase(ctx, uvTape.ToSetup(), TuneEngine.Mutation.None), new LiveCardSink(journalPort));
		Console.WriteLine();
		Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cuK());
		Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cuk() + (tuneOutcome.Finished ? (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.rJ() + tuneOutcome.Shipped.Khz / 1000 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aeb()) : (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cuL() + tuneOutcome.Note)));
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(22, 1);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cul());
		defaultInterpolatedStringHandler.AppendFormatted(uvTape.FieldShippedKhz / 1000);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aeb());
		Console.WriteLine(defaultInterpolatedStringHandler.ToStringAndClear());
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(18, 1);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cuM());
		defaultInterpolatedStringHandler.AppendFormatted(tuneOutcome.LadderRungs);
		Console.WriteLine(defaultInterpolatedStringHandler.ToStringAndClear());
		Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cum() + tuneOutcome.CurveNv);
		if (tuneOutcome.LockUnverified)
		{
			Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cuN());
		}
		if (journalPort.NeverMeasured.Count > 0)
		{
			Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cun() + string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oW(), journalPort.NeverMeasured.OrderByDescending((int x) => x).Select(delegate(int x)
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(4, 1);
				defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.rJ());
				defaultInterpolatedStringHandler2.AppendFormatted(x / 1000);
				defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aeb());
				return defaultInterpolatedStringHandler2.ToStringAndClear();
			})));
		}
		else if (journalPort.RanOutOfTape > 0)
		{
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(58, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cuO());
			defaultInterpolatedStringHandler.AppendFormatted(journalPort.RanOutOfTape);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cuo());
			Console.WriteLine(defaultInterpolatedStringHandler.ToStringAndClear());
		}
		foreach (string item in journalPort.Divergences.Take(5))
		{
			Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cuP() + item);
		}
		if (journalPort.ReusedBenches > 0)
		{
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(63, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cup());
			defaultInterpolatedStringHandler.AppendFormatted(journalPort.ReusedBenches);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cuQ());
			Console.WriteLine(defaultInterpolatedStringHandler.ToStringAndClear() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cuq());
		}
		if (journalPort.BurstsAssumed > 0)
		{
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(64, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cup());
			defaultInterpolatedStringHandler.AppendFormatted(journalPort.BurstsAssumed);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cuR());
			Console.WriteLine(defaultInterpolatedStringHandler.ToStringAndClear() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cur());
		}
		if (journalPort.LightsAssumed > 0)
		{
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(70, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cup());
			defaultInterpolatedStringHandler.AppendFormatted(journalPort.LightsAssumed);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cuS());
			Console.WriteLine(defaultInterpolatedStringHandler.ToStringAndClear() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cus());
		}
		if (journalPort.CoolDownsAssumed > 0)
		{
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(65, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cup());
			defaultInterpolatedStringHandler.AppendFormatted(journalPort.CoolDownsAssumed);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cuT());
			Console.WriteLine(defaultInterpolatedStringHandler.ToStringAndClear() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cut());
		}
		bool num = journalPort.Divergences.Count == 0 && journalPort.RanOutOfTape == 0;
		bool flag = tuneOutcome.Finished && tuneOutcome.Shipped.Khz == uvTape.FieldShippedKhz;
		Console.WriteLine();
		if (!num)
		{
			Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cuU());
			Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cuu());
			Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cuV());
			int num2 = journalPort.MeasuredOffsets.DefaultIfEmpty(0).Max();
			if (uvTape.FieldShippedKhz > num2)
			{
				Console.WriteLine();
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(109, 2);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cuv());
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.rJ());
				defaultInterpolatedStringHandler.AppendFormatted(num2 / 1000);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cuW());
				defaultInterpolatedStringHandler.AppendFormatted(uvTape.FieldShippedKhz / 1000);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cAf());
				Console.WriteLine(defaultInterpolatedStringHandler.ToStringAndClear());
				Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cuw());
			}
			return 0;
		}
		Console.WriteLine(flag ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cux() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cuX());
		if (!flag)
		{
			Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cuY());
		}
		return 0;
	}

	private static IEnumerable<string> ReadLog(string path)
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
