using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.RegularExpressions;
using ONYX.App.Engine;
using ONYX.App.Services;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Testing;

internal static class EngineReplay
{
	private sealed record Card(string Name, SimPort.Spec Spec, TuneEngine.Setup Setup, int? MaxGateAttempts = null, bool ExpectFinish = true, string? ExpectRejected = null)
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fAV());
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
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fAw());
			builder.Append(MaxGateAttempts.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fAX());
			builder.Append(ExpectFinish.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fAx());
			builder.Append((object?)ExpectRejected);
			return true;
		}
	}

	private static readonly TuneEngine.Mutation[] AllMutants = new TuneEngine.Mutation[8]
	{
		TuneEngine.Mutation.WalkDownRefIsPreMargin,
		TuneEngine.Mutation.WalkDownNeedsNonEmptyCurve | TuneEngine.Mutation.NoShippedPointFromSoak,
		TuneEngine.Mutation.GateIgnoresLeverSeat,
		TuneEngine.Mutation.NoShippedPointFromSoak,
		TuneEngine.Mutation.NoDegenerateReport,
		TuneEngine.Mutation.AllowIdenticalGateRetry,
		TuneEngine.Mutation.GateGoldenIsLiteral,
		TuneEngine.Mutation.HidesUnverifiedLock
	};

	private static List<Card> Cards()
	{
		List<Card> obj = new List<Card>
		{
			new Card(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bFq(), SimPort.Spec.Rtx3070Ti, new TuneEngine.Setup(210000, 270000, 1950, 12, 1604.0, 0.97, 0, 0, 0, null, 3, 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()))
		};
		string name = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bFR();
		SimPort.Spec rtx3070Ti = SimPort.Spec.Rtx3070Ti;
		TuneEngine.Setup setup = new TuneEngine.Setup(210000, 270000, 1950, 12, 1604.0, 0.97, 0, 0, 0, null, 3, 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX())
		{
			LastGoodKhz = 210000
		};
		TuneEngine.Setup setup2 = setup;
		obj.Add(new Card(name, rtx3070Ti, setup2));
		obj.Add(new Card(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bFr(), SimPort.Spec.Rtx3080Short, new TuneEngine.Setup(150000, 0, 1905, 24, 2302.0, 0.97, 0, 0, 0, null, 3, 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX())));
		obj.Add(new Card(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bFS(), SimPort.Spec.PascalNoVolt, new TuneEngine.Setup(60000, 150000, 1900, 0, 900.0, 0.97, 0, 0, 0, null, 3, 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX())));
		obj.Add(new Card(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bFs(), SimPort.Spec.SoakBreaker, new TuneEngine.Setup(30000, 0, 1920, 12, 1200.0, 0.97, 0, 0, 0, null, 3, 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX())));
		obj.Add(new Card(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bFT(), SimPort.Spec.SoakBreakerNoRoom, new TuneEngine.Setup(15000, 0, 1920, 12, 1200.0, 0.97, 0, 0, 0, null, 3, 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()), 1, ExpectFinish: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bFt()));
		obj.Add(new Card(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bFU(), SimPort.Spec.GateWriteRefused, new TuneEngine.Setup(60000, 0, 2010, 12, 1800.0, 0.97, 0, 0, 0, null, 3, 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()), null, ExpectFinish: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bFu()));
		obj.Add(new Card(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bFV(), SimPort.Spec.LockUnreadable, new TuneEngine.Setup(90000, 0, 1900, 12, 1500.0, 0.97, 0, 0, 0, null, 3, 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX())));
		obj.Add(new Card(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bFv(), SimPort.Spec.BurstBreaker, new TuneEngine.Setup(30000, 0, 1900, 12, 900.0, 0.97, 0, 0, 0, null, 3, 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()), 2));
		obj.Add(new Card(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bFW(), SimPort.Spec.Rx9070XtFanDecay, new TuneEngine.Setup(30000, 0, 0, 5, 5325.0, 0.97, 0, 0, 0, null, 3, 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX())));
		return obj;
	}

	private static (TuneOutcome Out, SimPort Card) Run(Card c, TuneEngine.Mutation mut = TuneEngine.Mutation.None)
	{
		SimPort port;
		FaultInjector sink = SimCard.Of(c.Spec, out port);
		TuneCtx ctx = new TuneCtx();
		return (Out: TunePump.Drive(ctx, TuneEngine.UvPhase(ctx, c.Setup, mut), sink), Card: port);
	}

	private static List<(string Check, bool Ok, string Detail)> Assert(Card c, TuneOutcome o, SimPort sim)
	{
		List<(string, bool, string)> r = new List<(string, bool, string)>();
		int num = o.Trace.Count((string t) => t.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.esa(), StringComparison.Ordinal) || t.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.esb(), StringComparison.Ordinal));
		string text2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bFw();
		bool item2 = num == 1;
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(10, 1);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bFX());
		defaultInterpolatedStringHandler.AppendFormatted(num);
		Chk(text2, item2, defaultInterpolatedStringHandler.ToStringAndClear());
		string text3 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bFx();
		bool item3 = sim.Final == LeverSet.Stock && sim.RestoreCalls >= 1;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(16, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bFY());
		defaultInterpolatedStringHandler.AppendFormatted(sim.Final.Brief());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bFy());
		defaultInterpolatedStringHandler.AppendFormatted(sim.RestoreCalls);
		Chk(text3, item3, defaultInterpolatedStringHandler.ToStringAndClear());
		if (c.Setup.FatalKhz > 0)
		{
			int num2 = sim.Applied.Count((string a) => ParseCore(a) >= c.Setup.FatalKhz / 1000);
			string text4 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bFZ();
			bool item4 = num2 == 0;
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(22, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bFz());
			defaultInterpolatedStringHandler.AppendFormatted(num2);
			Chk(text4, item4, defaultInterpolatedStringHandler.ToStringAndClear());
		}
		int num3 = o.Trace.Count((string t) => t.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eQC(), StringComparison.Ordinal));
		int num4 = o.Trace.Count((string t) => t.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eQc(), StringComparison.Ordinal));
		string text5 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bfA();
		bool item5 = num3 == num4;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(12, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bfa());
		defaultInterpolatedStringHandler.AppendFormatted(num3);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bfB());
		defaultInterpolatedStringHandler.AppendFormatted(num4);
		Chk(text5, item5, defaultInterpolatedStringHandler.ToStringAndClear());
		if (StepsOf(o.Trace, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bfb()) == 0)
		{
			Chk(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bfC(), o.Trace.Any((string t) => t.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fAY(), StringComparison.Ordinal) && t.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fAy())), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bfc());
		}
		if (o.Trace.Any((string t) => t.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fAZ(), StringComparison.Ordinal)))
		{
			Chk(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bfD(), o.Trace.Any((string t) => t.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CYn(), StringComparison.Ordinal)) && !string.IsNullOrEmpty(o.CurveNv), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bfd() + Trim(o.CurveNv));
		}
		if (c.Spec.RefuseWritesAfterInstability)
		{
			string text6 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bfE();
			bool item6 = o.Finished && o.Shipped.Khz == 0 && o.Note == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bFu() && !o.Trace.Any((string t) => t.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CYn(), StringComparison.Ordinal) && t.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DHG()));
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(24, 3);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bfe());
			defaultInterpolatedStringHandler.AppendFormatted(o.Finished);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bfF());
			defaultInterpolatedStringHandler.AppendFormatted(o.Shipped);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bff());
			defaultInterpolatedStringHandler.AppendFormatted(o.Note);
			Chk(text6, item6, defaultInterpolatedStringHandler.ToStringAndClear());
		}
		if (c.Spec.BurstUnstableAtKhz > 0)
		{
			string text7 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bfG();
			bool item7 = sim.Bursts >= 1;
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(13, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bfg());
			defaultInterpolatedStringHandler.AppendFormatted(sim.Bursts);
			Chk(text7, item7, defaultInterpolatedStringHandler.ToStringAndClear());
			string text8 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bfH();
			bool item8 = o.Finished && o.Shipped.Khz < c.Spec.BurstUnstableAtKhz;
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(38, 3);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bfh());
			defaultInterpolatedStringHandler.AppendFormatted(o.Shipped);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bfI());
			defaultInterpolatedStringHandler.AppendFormatted(c.Spec.BurstUnstableAtKhz / 1000);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bfi());
			defaultInterpolatedStringHandler.AppendFormatted(o.Finished);
			Chk(text8, item8, defaultInterpolatedStringHandler.ToStringAndClear());
			if (o.Finished)
			{
				sim.Write(new LeverSet(o.Shipped.Khz, c.Setup.LockMhz, 0, 0, 0, 0));
				BenchObserved benchObserved = sim.Burst(12);
				sim.RestoreStock();
				string text9 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bfJ();
				bool item9 = !benchObserved.Died;
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(24, 2);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bfj());
				defaultInterpolatedStringHandler.AppendFormatted(o.Shipped);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
				defaultInterpolatedStringHandler.AppendFormatted(benchObserved.Died ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bfk() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bfK());
				Chk(text9, item9, defaultInterpolatedStringHandler.ToStringAndClear());
			}
		}
		int num5 = o.Trace.Count((string t) => t.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CYn(), StringComparison.Ordinal));
		int? maxGateAttempts = c.MaxGateAttempts;
		if (maxGateAttempts.HasValue)
		{
			int valueOrDefault = maxGateAttempts.GetValueOrDefault();
			string text10 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bfL();
			bool item10 = num5 <= valueOrDefault;
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(19, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bfl());
			defaultInterpolatedStringHandler.AppendFormatted(num5);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bAI());
			defaultInterpolatedStringHandler.AppendFormatted(valueOrDefault);
			Chk(text10, item10, defaultInterpolatedStringHandler.ToStringAndClear());
		}
		string text11 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bfM();
		bool item11 = o.LockUnverified == c.Spec.LockNotReadable;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(31, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bfm());
		defaultInterpolatedStringHandler.AppendFormatted(o.LockUnverified);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bfN());
		defaultInterpolatedStringHandler.AppendFormatted(!c.Spec.LockNotReadable);
		Chk(text11, item11, defaultInterpolatedStringHandler.ToStringAndClear());
		string text12 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bfn();
		bool item12 = o.Finished == c.ExpectFinish;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(25, 3);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bfe());
		defaultInterpolatedStringHandler.AppendFormatted(o.Finished);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bfO());
		defaultInterpolatedStringHandler.AppendFormatted(c.ExpectFinish);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bff());
		defaultInterpolatedStringHandler.AppendFormatted(o.Note);
		Chk(text12, item12, defaultInterpolatedStringHandler.ToStringAndClear());
		if (!o.Finished)
		{
			return r;
		}
		string expectRejected = c.ExpectRejected;
		if (expectRejected != null)
		{
			string text13 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bfo();
			bool item13 = o.Shipped.Khz == 0 && o.Note == expectRejected && o.LadderRungs == 0;
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(36, 4);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bfh());
			defaultInterpolatedStringHandler.AppendFormatted(o.Shipped);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bff());
			defaultInterpolatedStringHandler.AppendFormatted(o.Note);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bfP());
			defaultInterpolatedStringHandler.AppendFormatted(o.LadderRungs);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bfp());
			defaultInterpolatedStringHandler.AppendFormatted(expectRejected);
			Chk(text13, item13, defaultInterpolatedStringHandler.ToStringAndClear());
			return r;
		}
		string text14 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bfQ();
		bool item14 = o.Shipped.Khz > 0;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(14, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bfh());
		defaultInterpolatedStringHandler.AppendFormatted(o.Shipped);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bff());
		defaultInterpolatedStringHandler.AppendFormatted(o.Note);
		Chk(text14, item14, defaultInterpolatedStringHandler.ToStringAndClear());
		if (!c.Spec.VoltReadable)
		{
			string text15 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bfq();
			bool item15 = o.LadderRungs == 0;
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(13, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bfR());
			defaultInterpolatedStringHandler.AppendFormatted(o.LadderRungs);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bfr());
			defaultInterpolatedStringHandler.AppendFormatted(Trim(o.CurveNv));
			Chk(text15, item15, defaultInterpolatedStringHandler.ToStringAndClear());
			return r;
		}
		string text16 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bfS();
		bool hasValue = GpuTuneService.CurveDropAt(o.CurveNv, o.Shipped.Khz).HasValue;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(15, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bfh());
		defaultInterpolatedStringHandler.AppendFormatted(o.Shipped);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bfr());
		defaultInterpolatedStringHandler.AppendFormatted(Trim(o.CurveNv));
		Chk(text16, hasValue, defaultInterpolatedStringHandler.ToStringAndClear());
		int khz = o.Shipped.Khz;
		int? v = LadderOracle.NvUvOffsetForLevel(o.CurveNv, 2, khz, o.MvFloor);
		int? v2 = LadderOracle.NvUvOffsetForLevel(o.CurveNv, 1, khz, o.MvFloor);
		int num6 = ((v.HasValue && v.GetValueOrDefault() < khz) ? 1 : 0);
		int num7 = 1 + num6;
		int num8;
		if (v.HasValue)
		{
			int valueOrDefault2 = v.GetValueOrDefault();
			if (v2.HasValue && v2.GetValueOrDefault() < valueOrDefault2)
			{
				num8 = 1;
				goto IL_09fc;
			}
		}
		num8 = 0;
		goto IL_09fc;
		IL_09fc:
		int num9 = num7 + num8;
		string text17 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bfs();
		bool item16 = o.LadderRungs == num9;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(28, 5);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bfm());
		defaultInterpolatedStringHandler.AppendFormatted(o.LadderRungs);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bfT());
		defaultInterpolatedStringHandler.AppendFormatted(num9);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bft());
		defaultInterpolatedStringHandler.AppendFormatted(khz / 1000);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bfU());
		defaultInterpolatedStringHandler.AppendFormatted(Show(v));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bfu());
		defaultInterpolatedStringHandler.AppendFormatted(Show(v2));
		Chk(text17, item16, defaultInterpolatedStringHandler.ToStringAndClear());
		Chk(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bfV(), o.LadderRungs >= 1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bfv());
		if (GpuTuneService.UvWalkDownNeeded(o.CurveNv, khz, o.MvFloor))
		{
			Chk(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bfW(), o.Trace.Any(delegate(string t)
			{
				if (t.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eSS(), StringComparison.Ordinal))
				{
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(4, 1);
					defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.rJ());
					defaultInterpolatedStringHandler2.AppendFormatted(15);
					defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aeb());
					return t.Contains(defaultInterpolatedStringHandler2.ToStringAndClear());
				}
				return false;
			}), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bfw() + Trim(o.CurveNv));
		}
		return r;
		void Chk(string text, bool item, string detail)
		{
			r.Add((c.Name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL() + text, item, detail));
		}
	}

	internal static int Run(bool mutants)
	{
		List<Card> list = Cards();
		int num = 0;
		int num2 = 0;
		List<string> list2 = new List<string>();
		Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bfX());
		foreach (Card item3 in list)
		{
			var (o, sim) = Run(item3, TuneEngine.Mutation.None);
			foreach (var (text, flag, text2) in Assert(item3, o, sim))
			{
				if (flag)
				{
					num++;
					continue;
				}
				num2++;
				list2.Add(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BtF() + text + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cz() + text2);
			}
		}
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(30, 3);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qk());
		defaultInterpolatedStringHandler.AppendFormatted(num);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bfx());
		defaultInterpolatedStringHandler.AppendFormatted(num2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bfY());
		defaultInterpolatedStringHandler.AppendFormatted(list.Count);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bfy());
		Console.WriteLine(defaultInterpolatedStringHandler.ToStringAndClear());
		foreach (string item4 in list2)
		{
			Console.WriteLine(item4);
		}
		Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bfZ());
		int num3 = 0;
		int num4 = 0;
		int num5 = 0;
		foreach (Card item5 in list)
		{
			int num6 = Run(item5, TuneEngine.Mutation.None).Out.Trace.Count + 2;
			for (int i = 1; i <= num6; i++)
			{
				num5++;
				SimPort port;
				FaultInjector faultInjector = SimCard.Of(item5.Spec, out port);
				faultInjector.ThrowAtIntent = i;
				TuneCtx ctx = new TuneCtx();
				bool flag2 = false;
				try
				{
					TunePump.Drive(ctx, TuneEngine.UvPhase(ctx, item5.Setup, TuneEngine.Mutation.None), faultInjector);
				}
				catch
				{
					flag2 = true;
				}
				bool flag3 = i <= faultInjector.Seen;
				if (port.Final == LeverSet.Stock && port.RestoreCalls >= 1 && flag2 == flag3)
				{
					num3++;
					continue;
				}
				num4++;
				if (num4 <= 5)
				{
					defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(49, 6);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BtF());
					defaultInterpolatedStringHandler.AppendFormatted(item5.Name);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bfz());
					defaultInterpolatedStringHandler.AppendFormatted(i);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bGA());
					defaultInterpolatedStringHandler.AppendFormatted(flag2);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bfO());
					defaultInterpolatedStringHandler.AppendFormatted(flag3);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bGa());
					defaultInterpolatedStringHandler.AppendFormatted(port.Final.Brief());
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bFy());
					defaultInterpolatedStringHandler.AppendFormatted(port.RestoreCalls);
					Console.WriteLine(defaultInterpolatedStringHandler.ToStringAndClear());
				}
			}
			for (int j = 1; j <= num6; j++)
			{
				num5++;
				SimPort port2;
				FaultInjector faultInjector2 = SimCard.Of(item5.Spec, out port2);
				faultInjector2.AbortAtIntent = j;
				TuneCtx ctx2 = new TuneCtx();
				TunePump.Drive(ctx2, TuneEngine.UvPhase(ctx2, item5.Setup, TuneEngine.Mutation.None), faultInjector2);
				if (port2.Final == LeverSet.Stock && port2.RestoreCalls >= 1)
				{
					num3++;
					continue;
				}
				num4++;
				if (num4 <= 5)
				{
					defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(22, 3);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BtF());
					defaultInterpolatedStringHandler.AppendFormatted(item5.Name);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bGB());
					defaultInterpolatedStringHandler.AppendFormatted(j);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bGb());
					defaultInterpolatedStringHandler.AppendFormatted(port2.Final.Brief());
					Console.WriteLine(defaultInterpolatedStringHandler.ToStringAndClear());
				}
			}
		}
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(35, 3);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qk());
		defaultInterpolatedStringHandler.AppendFormatted(num3);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bfx());
		defaultInterpolatedStringHandler.AppendFormatted(num4);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bfY());
		defaultInterpolatedStringHandler.AppendFormatted(num5);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bGC());
		Console.WriteLine(defaultInterpolatedStringHandler.ToStringAndClear());
		num += num3;
		num2 += num4;
		if (mutants)
		{
			Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bGc());
			int num7 = 0;
			TuneEngine.Mutation[] allMutants = AllMutants;
			foreach (TuneEngine.Mutation mutation in allMutants)
			{
				List<string> list3 = new List<string>();
				foreach (Card item6 in list)
				{
					var (o2, sim2) = Run(item6, mutation);
					list3.AddRange(from x in Assert(item6, o2, sim2)
						where !x.Ok
						select x.Check);
				}
				if (list3.Count == 0)
				{
					num7++;
					num2++;
					defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(58, 1);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bGD());
					defaultInterpolatedStringHandler.AppendFormatted(mutation);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bGd());
					Console.WriteLine(defaultInterpolatedStringHandler.ToStringAndClear());
				}
				else
				{
					num++;
					defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(30, 3);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bGE());
					defaultInterpolatedStringHandler.AppendFormatted(mutation);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vx());
					defaultInterpolatedStringHandler.AppendFormatted(list3.Count);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bGe());
					defaultInterpolatedStringHandler.AppendFormatted(list3[0]);
					Console.WriteLine(defaultInterpolatedStringHandler.ToStringAndClear());
				}
			}
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(18, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qk());
			defaultInterpolatedStringHandler.AppendFormatted(AllMutants.Length - num7);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
			defaultInterpolatedStringHandler.AppendFormatted(AllMutants.Length);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bGF());
			Console.WriteLine(defaultInterpolatedStringHandler.ToStringAndClear());
		}
		(int Pass, int Fail) tuple4 = PhaseSelftest.Run(mutants);
		int item = tuple4.Pass;
		int item2 = tuple4.Fail;
		num += item;
		num2 += item2;
		string value;
		if (num2 != 0)
		{
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(34, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bGf());
			defaultInterpolatedStringHandler.AppendFormatted(num2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BNY());
			defaultInterpolatedStringHandler.AppendFormatted(num);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BNy());
			value = defaultInterpolatedStringHandler.ToStringAndClear();
		}
		else
		{
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(35, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bGG());
			defaultInterpolatedStringHandler.AppendFormatted(num);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BJw());
			value = defaultInterpolatedStringHandler.ToStringAndClear();
		}
		Console.WriteLine(value);
		return (num2 != 0) ? 1 : 0;
	}

	private static int StepsOf(IReadOnlyList<string> trace, string axis)
	{
		string text = trace.FirstOrDefault((string x) => x.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eQc() + axis + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cY(), StringComparison.Ordinal));
		if (text == null)
		{
			return -1;
		}
		Match match = Regex.Match(text, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bGg());
		if (!match.Success)
		{
			return -1;
		}
		return int.Parse(match.Groups[1].Value, CultureInfo.InvariantCulture);
	}

	private static int ParseCore(string brief)
	{
		Match match = Regex.Match(brief, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bGH());
		if (!match.Success)
		{
			return 0;
		}
		return int.Parse(match.Groups[1].Value, CultureInfo.InvariantCulture);
	}

	private static string Show(int? v)
	{
		if (v.HasValue)
		{
			return (v.GetValueOrDefault() / 1000).ToString(CultureInfo.InvariantCulture);
		}
		return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BGr();
	}

	private static string Trim(string s)
	{
		if (s.Length > 60)
		{
			return s.Substring(0, 60) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BDv();
		}
		return s;
	}
}
