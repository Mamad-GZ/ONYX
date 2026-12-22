using System;
using System.Linq;
using System.Runtime.CompilerServices;
using ONYX.App.Engine;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Testing;

internal static class CompareSelftest
{
	internal static int Run()
	{
		int pass = 0;
		int fail = 0;
		SimPort.Spec rtx3070Ti = SimPort.Spec.Rtx3070Ti;
		TuneEngine.Setup setup = new TuneEngine.Setup(210000, 300000, 1950, 12, 1604.0, 0.97, 0, 0, 0, null, 3, 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		TuneOutcome tuneOutcome = Drive(rtx3070Ti, setup, TuneEngine.Mutation.None);
		TuneOutcome b = Drive(rtx3070Ti, setup, TuneEngine.Mutation.None);
		Comparison.Report report = Comparison.CompareDecisions(tuneOutcome, b);
		Chk(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BTW(), report.Fail == 0 && report.Undecidable == 0, report.Line);
		Chk(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BTw(), report.CoincidentalAgreement == 0, report.Line);
		string text2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BTX();
		bool flag2 = report.ObservationsDivergedAt < 0;
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(11, 1);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BTx());
		defaultInterpolatedStringHandler.AppendFormatted(report.ObservationsDivergedAt);
		Chk(text2, flag2, defaultInterpolatedStringHandler.ToStringAndClear());
		Comparison.Report report2 = Comparison.Repeatability(tuneOutcome, b);
		Chk(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BTY(), report2.Fail == 0, report2.Line);
		Chk(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BTy(), Comparison.Repeatability(tuneOutcome, tuneOutcome with
		{
			Observations = tuneOutcome.Observations.Take(3).ToList()
		}).Fail > 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BTZ());
		TuneEngine.Setup item = setup with
		{
			FatalKhz = 270000
		};
		(TuneEngine.Mutation, TuneEngine.Setup)[] array = new(TuneEngine.Mutation, TuneEngine.Setup)[3]
		{
			(TuneEngine.Mutation.WalkDownRefIsPreMargin, setup),
			(TuneEngine.Mutation.MarginAppliedTwice, item),
			(TuneEngine.Mutation.NoDegenerateReport, item)
		};
		for (int i = 0; i < array.Length; i++)
		{
			(TuneEngine.Mutation, TuneEngine.Setup) tuple = array[i];
			TuneEngine.Mutation item2 = tuple.Item1;
			TuneEngine.Setup item3 = tuple.Item2;
			TuneOutcome a = Drive(rtx3070Ti, item3, TuneEngine.Mutation.None);
			TuneOutcome b2 = Drive(rtx3070Ti, item3, item2);
			Comparison.Report report3 = Comparison.CompareDecisions(a, b2);
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(36, 1);
			defaultInterpolatedStringHandler.AppendFormatted(item2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BTz());
			Chk(defaultInterpolatedStringHandler.ToStringAndClear(), report3.Fail > 0, report3.Line + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BtA());
		}
		TuneOutcome b3 = Drive(SimPort.Spec.Rtx3080Short, setup with
		{
			StockScore = 2302.0,
			MvFloor = 24
		}, TuneEngine.Mutation.None);
		Comparison.Report report4 = Comparison.CompareDecisions(tuneOutcome, b3);
		Chk(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bta(), report4.Undecidable > 0 && report4.ObservationsDivergedAt >= 0, report4.Line + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BtB());
		Comparison.Report report5 = Comparison.Repeatability(tuneOutcome, b3);
		Chk(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Btb(), report5.Fail > 0, report5.Line);
		string text3 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BtC();
		bool flag3 = report4.CoincidentalAgreement <= report4.Undecidable;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(26, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Btc());
		defaultInterpolatedStringHandler.AppendFormatted(report4.CoincidentalAgreement);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BtD());
		defaultInterpolatedStringHandler.AppendFormatted(report4.Undecidable);
		Chk(text3, flag3, defaultInterpolatedStringHandler.ToStringAndClear());
		TuneOutcome b4 = Drive(SimPort.Spec.PascalNoVolt, new TuneEngine.Setup(60000, 150000, 1900, 0, 900.0, 0.97, 0, 0, 0, null, 3, 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()), TuneEngine.Mutation.None);
		Comparison.Report report6 = Comparison.CompareDecisions(tuneOutcome, b4);
		Chk(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Btd(), report6.PostStallCompared >= 0 && report6.IntentsCompared > 0, report6.Line);
		string value;
		if (fail != 0)
		{
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(35, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BtE());
			defaultInterpolatedStringHandler.AppendFormatted(fail);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BNY());
			defaultInterpolatedStringHandler.AppendFormatted(pass);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BNy());
			value = defaultInterpolatedStringHandler.ToStringAndClear();
		}
		else
		{
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(36, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bte());
			defaultInterpolatedStringHandler.AppendFormatted(pass);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BJw());
			value = defaultInterpolatedStringHandler.ToStringAndClear();
		}
		Console.WriteLine(value);
		return (fail != 0) ? 1 : 0;
		void Chk(string text, bool flag, string detail)
		{
			if (flag)
			{
				pass++;
			}
			else
			{
				fail++;
				Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BtF() + text + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cz() + detail);
			}
		}
		static TuneOutcome Drive(SimPort.Spec s, TuneEngine.Setup st, TuneEngine.Mutation m)
		{
			SimPort port;
			FaultInjector sink = SimCard.Of(s, out port);
			TuneCtx ctx = new TuneCtx();
			return TunePump.Drive(ctx, TuneEngine.UvPhase(ctx, st, m), sink);
		}
	}
}
