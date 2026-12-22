using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using ONYX.App.Services;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Testing;

internal static class FpsAccuracySelftest
{
	public static int Run()
	{
		int failed = 0;
		int count = 0;
		FpsMonitorService fpsMonitorService = New();
		fpsMonitorService.FeedSteadyForTest(16.666666666666668, 600);
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.boC(), Near(fpsMonitorService.GetLiveSample().Fps, 60.0));
		fpsMonitorService.AgeLastFrameForTest(3000L);
		string text3 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.boc();
		FpsMonitorService.LiveSample liveSample = fpsMonitorService.GetLiveSample();
		Check(text3, (object)liveSample != null && !liveSample.Fps.HasValue && !liveSample.FrameMs.HasValue);
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.boD(), Near(fpsMonitorService.GetLiveSample().Low1Fps, 60.0));
		fpsMonitorService.FeedSteadyForTest(16.666666666666668, 60);
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bod(), Near(fpsMonitorService.GetLiveSample().Fps, 60.0));
		FpsMonitorService fpsMonitorService2 = New();
		for (int i = 0; i < 40; i++)
		{
			fpsMonitorService2.AcceptRowForTest(250.0);
		}
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.boE(), fpsMonitorService2.Snapshot().Frames == 40 && fpsMonitorService2.Snapshot().Gaps == 0L && Near(fpsMonitorService2.GetLiveSample().Fps, 4.0));
		FpsMonitorService fpsMonitorService3 = New();
		fpsMonitorService3.FeedCsvForTest(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.boe());
		double num14 = 0.0;
		double[] array = new double[9] { 129.2344, 58.285, 57.4992, 174.2242, 14.3127, 174.8469, 127.3882, 212.4791, 58.6099 };
		foreach (double num15 in array)
		{
			num14 += num15;
			fpsMonitorService3.FeedCsvForTest(FormattableString.Invariant(FormattableStringFactory.Create(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.boF(), num14, num15)));
		}
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bof(), Near(fpsMonitorService3.GetLiveSample().Fps, 8.939));
		for (int k = 0; k < 100; k++)
		{
			num14 += 14.285714285714286;
			fpsMonitorService3.FeedCsvForTest(FormattableString.Invariant(FormattableStringFactory.Create(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.boF(), num14, 14.285714285714286)));
		}
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.boG(), Near(fpsMonitorService3.GetLiveSample().Fps, 70.0));
		FpsMonitorService fpsMonitorService4 = New();
		fpsMonitorService4.FeedCsvForTest(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bog());
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler;
		for (int l = 1; l <= 30; l++)
		{
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(28, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.boH());
			defaultInterpolatedStringHandler.AppendFormatted(l * 100);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.boh());
			fpsMonitorService4.FeedCsvForTest(defaultInterpolatedStringHandler.ToStringAndClear());
		}
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.boI(), Near(fpsMonitorService4.GetLiveSample().Fps, 10.0));
		fpsMonitorService4.FeedCsvForTest(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.boi());
		for (int m = 1; m <= 210; m++)
		{
			fpsMonitorService4.FeedCsvForTest(FormattableString.Invariant(FormattableStringFactory.Create(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.boJ(), (double)m * 1000.0 / 70.0, 14.285714285714286, 14.285714285714286)));
		}
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.boj(), Near(fpsMonitorService4.GetLiveSample().Fps, 70.0) && !fpsMonitorService4.GetLiveSample().DisplayedFps.HasValue);
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.boK(), Near(fpsMonitorService4.GetLiveSample().Low1Fps, 70.0));
		FpsMonitorService fpsMonitorService5 = New();
		fpsMonitorService5.FeedSteadyForTest(16.666666666666668, 600);
		for (int n = 0; n < 12; n++)
		{
			fpsMonitorService5.AcceptRowForTest(500.0);
		}
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bok(), Near(fpsMonitorService5.GetLiveSample().Fps, 2.0));
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.boL(), Near(fpsMonitorService5.GetLiveSample().Low1Fps, 2.0));
		fpsMonitorService5.AcceptRowForTest(double.NaN);
		fpsMonitorService5.AcceptRowForTest(double.PositiveInfinity);
		fpsMonitorService5.AcceptRowForTest(-1.0);
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bol(), fpsMonitorService5.Snapshot().Frames == 612);
		FpsMonitorService fpsMonitorService6 = New();
		fpsMonitorService6.FeedCsvForTest(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.boM());
		for (int num16 = 0; num16 < 8; num16++)
		{
			fpsMonitorService6.FeedCsvForTest(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bom());
		}
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.boN(), fpsMonitorService6.Snapshot().Frames == 8 && FpsMonitorService.ComputeMetrics(fpsMonitorService6.Snapshot()).P99FrameTimeMs > 11000.0);
		bool[] array2 = new bool[2] { true, false };
		foreach (bool flag in array2)
		{
			FpsMonitorService fpsMonitorService7 = New();
			fpsMonitorService7.FeedCsvForTest(flag ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.boO() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bon());
			for (int num17 = 0; num17 < 180; num17++)
			{
				fpsMonitorService7.FeedCsvForTest(flag ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.boP() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.boo());
			}
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(34, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bop());
			defaultInterpolatedStringHandler.AppendFormatted(flag);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.boQ());
			Check(defaultInterpolatedStringHandler.ToStringAndClear(), Near(fpsMonitorService7.GetLiveSample().Fps, 60.0) && fpsMonitorService7.GetLiveSample().Metric == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.boq());
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(45, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bop());
			defaultInterpolatedStringHandler.AppendFormatted(flag);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.boR());
			Check(defaultInterpolatedStringHandler.ToStringAndClear(), Near(fpsMonitorService7.GetLiveSample().DisplayedFps, 30.0));
		}
		FpsMonitorService fpsMonitorService8 = New();
		fpsMonitorService8.FeedCsvForTest(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bor());
		for (int num18 = 1; num18 <= 90; num18++)
		{
			Feed(fpsMonitorService8, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.boS(), (double)num18 * 33.333333, 33.333333, display: false);
		}
		for (int num19 = 1; num19 <= 360; num19++)
		{
			double num20 = 3000.0 + (double)num19 * 16.666667;
			Feed(fpsMonitorService8, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bos(), num20, 16.666667, display: true);
			if (num19 % 2 == 0)
			{
				Feed(fpsMonitorService8, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.boS(), num20, 33.333333, display: false);
			}
		}
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.boT(), Near(fpsMonitorService8.GetLiveSample().Fps, 60.0));
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bot(), Near(fpsMonitorService8.GetLiveSample().Low1Fps, 60.0));
		fpsMonitorService8.FeedCsvForTest(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.boM());
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.boU(), !fpsMonitorService8.GetLiveSample().Fps.HasValue && !fpsMonitorService8.GetLiveSample().DisplayedFps.HasValue);
		FpsMonitorService fpsMonitorService9 = New();
		fpsMonitorService9.FeedCsvForTest(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bor());
		for (int num21 = 1; num21 <= 180; num21++)
		{
			Feed(fpsMonitorService9, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bos(), (double)num21 * 16.666667, 16.666667, display: true);
		}
		fpsMonitorService9.AdvanceEventClockForTest(9000.0);
		Feed(fpsMonitorService9, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bos(), 3016.666667, 16.666667, display: true);
		string text4 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bou();
		liveSample = fpsMonitorService9.GetLiveSample();
		Check(text4, (object)liveSample != null && !liveSample.Fps.HasValue && !liveSample.DisplayedFps.HasValue);
		Feed(fpsMonitorService9, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bos(), 12000.0, 16.666667, display: true);
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.boV(), Near(fpsMonitorService9.GetLiveSample().Fps, 60.0));
		fpsMonitorService9.AgeLastFrameForTest(3000L);
		fpsMonitorService9.FeedCsvForTest(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bov());
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.boW(), !fpsMonitorService9.GetLiveSample().Fps.HasValue && Near(fpsMonitorService9.GetLiveSample().DisplayedFps, 60.0));
		fpsMonitorService9.FeedCsvForTest(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bow());
		for (int num22 = 0; num22 < 180; num22++)
		{
			fpsMonitorService9.FeedCsvForTest(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.boX());
		}
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.box(), fpsMonitorService9.Snapshot().Frames == 180 && fpsMonitorService9.Snapshot().Metric == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.boq() && Near(fpsMonitorService9.GetLiveSample().Fps, 30.0));
		FpsMonitorService fpsMonitorService10 = New();
		fpsMonitorService10.FeedCsvForTest(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bor());
		for (int num23 = 1; num23 <= 180; num23++)
		{
			Feed(fpsMonitorService10, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.boS(), (double)num23 * 33.333333, 33.333333, display: true);
			Feed(fpsMonitorService10, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bos(), (double)num23 * 33.333333, 16.666667, display: true);
		}
		string text5 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.boY();
		liveSample = fpsMonitorService10.GetLiveSample();
		Check(text5, (object)liveSample != null && !liveSample.Fps.HasValue && liveSample.Quality == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.boy());
		FpsChainSelection fpsChainSelection = new FpsChainSelection();
		fpsChainSelection.Observe(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.vL(), 1000.0, null);
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.boZ(), fpsChainSelection.Choose(null) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.vL());
		fpsChainSelection.Observe(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.boz(), 1001.0, null);
		bool flag2 = fpsChainSelection.Ambiguous && fpsChainSelection.Choose(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.vL()) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.vL() && fpsChainSelection.Ambiguous;
		string text6 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.vL();
		for (int num24 = 0; num24 <= 16; num24++)
		{
			fpsChainSelection.Observe(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.boz(), 4000 + num24 * 250, null);
			text6 = fpsChainSelection.Choose(text6);
		}
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bPA(), flag2 && text6 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.boz() && !fpsChainSelection.Ambiguous);
		fpsChainSelection.Reset();
		for (int num25 = 0; num25 < 80; num25++)
		{
			fpsChainSelection.Observe(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bPa() + num25, num25, null);
		}
		fpsChainSelection.Choose(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bPB());
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bPb(), fpsChainSelection.Ambiguous && fpsChainSelection.Reason == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bPC());
		text6 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bPB();
		for (int num26 = 0; num26 <= 16; num26++)
		{
			fpsChainSelection.Observe(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bPc(), 4000 + num26 * 250, true);
			text6 = fpsChainSelection.Choose(text6);
		}
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bPD(), text6 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bPc() && !fpsChainSelection.Ambiguous);
		RtssFpsSource rtssFpsSource = new RtssFpsSource();
		string[] gameExes = new string[1] { _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bPd() };
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bPE(), (object)rtssFpsSource.Evaluate(new RtssApp[1] { App(42, 1000u, 60.0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bPd()) }, 42, (IReadOnlyCollection<string>)(object)gameExes, 1000L) == null);
		FpsMonitorService.LiveSample liveSample2 = rtssFpsSource.Evaluate(new RtssApp[2]
		{
			App(42, 2000u, 60.0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bPd()),
			App(99, 2000u, 999.0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bPd())
		}, 42, (IReadOnlyCollection<string>)(object)gameExes, 2000L);
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bPe(), (object)liveSample2 != null && liveSample2.Source == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bPF() && liveSample2.Metric == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bPf() && Near(liveSample2.Fps, 60.0));
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bPG(), !(liveSample2?.Low1Fps).HasValue && (object)liveSample2 != null && liveSample2.Sparkline.Length == 0);
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bPg(), (object)rtssFpsSource.Evaluate(new RtssApp[1] { App(42, 2000u, 60.0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bPd()) }, 42, (IReadOnlyCollection<string>)(object)gameExes, 5001L) == null);
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bPH(), (object)rtssFpsSource.Evaluate(new RtssApp[1] { App(43, 3000u, 60.0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bPd()) }, 43, (IReadOnlyCollection<string>)(object)gameExes, 5100L) == null);
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bPh(), (object)rtssFpsSource.Evaluate(new RtssApp[1] { App(43, 4000u, 60.0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bPI()) }, 43, (IReadOnlyCollection<string>)(object)gameExes, 5200L) == null);
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bPi(), (object)rtssFpsSource.Evaluate(Array.Empty<RtssApp>(), 0, (IReadOnlyCollection<string>)(object)gameExes, 5300L) == null);
		rtssFpsSource.Evaluate(new RtssApp[1] { App(77, 1000u, 60.0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bPJ()) }, 77, (IReadOnlyCollection<string>)(object)new string[1] { _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bPJ() }, 5400L);
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bPj(), (object)rtssFpsSource.Evaluate(new RtssApp[1] { App(77, 2000u, 60.0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bPJ()) }, 77, (IReadOnlyCollection<string>)(object)new string[1] { _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bPJ() }, 5500L) == null);
		rtssFpsSource.Evaluate(new RtssApp[1] { App(42, 4294966795u, 60.0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bPd()) }, 42, (IReadOnlyCollection<string>)(object)gameExes, 6000L);
		string text7 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bPK();
		FpsMonitorService.LiveSample liveSample3 = rtssFpsSource.Evaluate(new RtssApp[1] { App(42, 499u, 60.0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bPd()) }, 42, (IReadOnlyCollection<string>)(object)gameExes, 7000L);
		Check(text7, (object)liveSample3 != null && liveSample3.Fps.GetValueOrDefault() == 60.0);
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bPk(), (object)rtssFpsSource.Evaluate(new RtssApp[1] { App(42, 100u, 60.0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bPd()) }, 42, (IReadOnlyCollection<string>)(object)gameExes, 7100L) == null);
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bPL(), GameTrackerService.RejectHeuristicTarget(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bPJ()));
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bPl(), GameTrackerService.RejectHeuristicTarget(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bPM()));
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bPm(), !GameTrackerService.RejectHeuristicTarget(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bPN()));
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(37, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bPn());
		defaultInterpolatedStringHandler.AppendFormatted(count);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bPO());
		defaultInterpolatedStringHandler.AppendFormatted(failed);
		Console.WriteLine(defaultInterpolatedStringHandler.ToStringAndClear());
		return (failed != 0) ? 1 : 0;
		static RtssApp App(int pid, uint time, double fps = 60.0, string name5 = "game.exe")
		{
			return new RtssApp(pid, name5, 7u, fps, 1u, 0, 0, 0, 0, time);
		}
		void Check(string text2, bool ok)
		{
			count++;
			if (!ok)
			{
				failed++;
			}
			Console.WriteLine((ok ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vy() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.VY()) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET() + text2);
		}
		static void Feed(FpsMonitorService s, string chain, double num13, double ms, bool display)
		{
			s.FeedCsvForTest(FormattableString.Invariant(FormattableStringFactory.Create(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bPo(), chain, num13, ms, display ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bPp() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bPP(), display ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Uk() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bPP())));
		}
		static bool Near(double? value, double expected)
		{
			if (value.HasValue)
			{
				return Math.Abs(value.GetValueOrDefault() - expected) < 0.01;
			}
			return false;
		}
		static FpsMonitorService New()
		{
			FpsMonitorService fpsMonitorService11 = new FpsMonitorService();
			fpsMonitorService11.BeginCaptureForTest();
			return fpsMonitorService11;
		}
	}
}
