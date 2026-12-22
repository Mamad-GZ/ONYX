using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using ONYX.App.Services;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Testing;

internal static class WakeDiagSelftest
{
	private static int _fail;

	private static void R(string name, bool ok, string failDetail)
	{
		string value;
		if (!ok)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(7, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.afo());
			defaultInterpolatedStringHandler.AppendFormatted<string>(name, -44);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
			defaultInterpolatedStringHandler.AppendFormatted(failDetail);
			value = defaultInterpolatedStringHandler.ToStringAndClear();
		}
		else
		{
			value = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bVc() + name;
		}
		Console.WriteLine(value);
		if (!ok)
		{
			_fail++;
		}
	}

	private static List<WakeEvent> B(params string[] xmls)
	{
		return WakeDiagnosticsService.Build(xmls, 30, new DateTime(2026, 9, 21, 12, 0, 0));
	}

	private static DateTime Utc(WakeEvent e)
	{
		DateTime dateTime = e.WhenLocal.ToUniversalTime();
		return dateTime.AddTicks(-(dateTime.Ticks % 10000000));
	}

	private static string D(WakeEvent? e)
	{
		if (e != null)
		{
			IFormatProvider invariantCulture = CultureInfo.InvariantCulture;
			DefaultInterpolatedStringHandler handler = new DefaultInterpolatedStringHandler(49, 7, invariantCulture);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DhG());
			handler.AppendFormatted(Utc(e), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.zs());
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dhg());
			handler.AppendFormatted(e.TimeExact);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DhH());
			handler.AppendFormatted(e.Source);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dhh());
			handler.AppendFormatted(e.Wanted);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cXC());
			handler.AppendFormatted(e.Unknown);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DhI());
			handler.AppendFormatted(e.Ours);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.WU());
			handler.AppendFormatted(e.Kind);
			return string.Create(invariantCulture, ref handler);
		}
		return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.zP();
	}

	public static int Run()
	{
		_fail = 0;
		WakeEvent wakeEvent = B(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dhi()).Single();
		R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DhJ(), !wakeEvent.TimeExact && Utc(wakeEvent) == new DateTime(2026, 9, 9, 20, 10, 34, DateTimeKind.Utc), D(wakeEvent));
		WakeEvent wakeEvent2 = B(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dhi(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dhj()).Single();
		R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DhK(), wakeEvent2.TimeExact && Utc(wakeEvent2) == new DateTime(2026, 9, 9, 20, 4, 39, DateTimeKind.Utc) && wakeEvent2.Source == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dhk(), D(wakeEvent2));
		WakeEvent wakeEvent3 = B(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DhL()).Single();
		R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dhl(), wakeEvent3.TimeExact && Utc(wakeEvent3) == new DateTime(2026, 9, 12, 14, 18, 5, DateTimeKind.Utc) && wakeEvent3.Source == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DhM(), D(wakeEvent3));
		R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dhm(), (new DateTime(2026, 9, 12, 16, 54, 45, DateTimeKind.Utc) - Utc(wakeEvent3)).TotalHours > 2.5, D(wakeEvent3));
		WakeEvent wakeEvent4 = B(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DhN(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dhn()).Single();
		R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DhO(), wakeEvent4.Source == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dho() && wakeEvent4.TimeExact, D(wakeEvent4));
		WakeEvent wakeEvent5 = B(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DhP(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dhp()).Single();
		R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DhQ(), wakeEvent5.Source == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dhq(), D(wakeEvent5));
		WakeEvent wakeEvent6 = B(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DhR(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dhr()).Single();
		R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DhS(), wakeEvent6.Source == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dhs(), D(wakeEvent6));
		List<WakeEvent> list = (from e in B(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dhi(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dhn())
			where e.Kind == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EtA()
			select e).ToList();
		R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DhT(), list.Count == 1 && !list[0].TimeExact, D(list.FirstOrDefault()));
		R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dht(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DhU().Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dhu()) && _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DhU().Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DhV()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dhv());
		WakeEvent wakeEvent7 = B(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DhU()).Single();
		R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DhW(), wakeEvent7.Ours && wakeEvent7.Wanted && wakeEvent7.Source == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dhw(), D(wakeEvent7));
		R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DhX(), Utc(wakeEvent7) == new DateTime(2026, 9, 5, 22, 28, 38, DateTimeKind.Utc), D(wakeEvent7));
		WakeEvent wakeEvent8 = B(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DhU().Replace(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dhx(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DhY())).Single();
		R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dhy(), !wakeEvent8.Ours && !wakeEvent8.Wanted && wakeEvent8.Source == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DhZ(), D(wakeEvent8));
		WakeEvent wakeEvent9 = B(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dhz()).Single();
		R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DIA(), wakeEvent9.Wanted && !wakeEvent9.Unknown && !wakeEvent9.Ours && wakeEvent9.Source == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DIa(), D(wakeEvent9));
		WakeEvent wakeEvent10 = B(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dhz().Replace(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DIB(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DIb())).Single();
		R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DIC(), !wakeEvent10.Wanted && !wakeEvent10.Unknown, D(wakeEvent10));
		WakeEvent wakeEvent11 = B(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DIc()).Single();
		R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DID(), wakeEvent11.Unknown && !wakeEvent11.Wanted && wakeEvent11.Kind == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bys(), D(wakeEvent11));
		WakeEvent wakeEvent12 = B(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DId()).Single();
		R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DIE(), wakeEvent12.Wanted && !wakeEvent12.Ours && wakeEvent12.Source == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DIe(), D(wakeEvent12));
		List<WakeEvent> list2 = B(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DIc(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DhL(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dhj(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DhU(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dhi(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dhz(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DId(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DhN(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dhn());
		bool flag = list2.Zip(list2.Skip(1), (WakeEvent a, WakeEvent b) => a.WhenLocal >= b.WhenLocal).All((bool x) => x);
		R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DIF(), list2.Count == 7 && flag, string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qg(), list2.Select(D)));
		R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DIf(), list2.Where((WakeEvent e) => e.Kind == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EtA()).All((WakeEvent e) => e.TimeExact), string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qg(), list2.Select(D)));
		R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DIG(), B(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DIg(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DId()).Count == 1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		TimeZoneInfo tz = TimeZoneInfo.FindSystemTimeZoneById(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DIH());
		DiagTimeline diagTimeline = WakeDiagnosticsService.BuildTimeline(WakeFx.SeqA, new DateTime(2026, 9, 21, 8, 0, 0, DateTimeKind.Utc), tz, 3);
		DiagDay diagDay = diagTimeline.Days[0];
		DiagDay diagDay2 = diagTimeline.Days[1];
		DiagDay diagDay3 = diagTimeline.Days[2];
		R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DIh(), diagDay.Date == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DII() && diagDay2.Date == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DIi() && diagDay3.Date == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DIJ(), string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG(), diagTimeline.Days.Select((DiagDay d) => d.Date)));
		R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DIj(), Rows(diagDay) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DIK(), Rows(diagDay));
		R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DIk(), Rows(diagDay2) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DIL(), Rows(diagDay2));
		R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DIl(), Rows(diagDay3) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DIM(), Rows(diagDay3));
		string name = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DIm();
		bool ok = Math.Abs(diagDay.OnMinutes - 280) <= 1 && Math.Abs(diagDay2.OnMinutes - 701) <= 1 && Math.Abs(diagDay3.OnMinutes - 628) <= 1;
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(2, 3);
		defaultInterpolatedStringHandler.AppendFormatted(diagDay.OnMinutes);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG());
		defaultInterpolatedStringHandler.AppendFormatted(diagDay2.OnMinutes);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG());
		defaultInterpolatedStringHandler.AppendFormatted(diagDay3.OnMinutes);
		R(name, ok, defaultInterpolatedStringHandler.ToStringAndClear());
		string name2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DIN();
		bool ok2 = diagTimeline.Crashes == 0 && diagTimeline.LastCrashDate == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX() && diagTimeline.Unwanted == 0;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(18, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DIn());
		defaultInterpolatedStringHandler.AppendFormatted(diagTimeline.Crashes);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DIO());
		defaultInterpolatedStringHandler.AppendFormatted(diagTimeline.Unwanted);
		R(name2, ok2, defaultInterpolatedStringHandler.ToStringAndClear());
		string[] array = WakeFx.SeqA.Select((string x) => (x.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fRh()) && x.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fRI())) ? x.Replace(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fRI(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fRi() + PowerActionExecutor.CommentPrefix + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fRJ()) : x).ToArray();
		DiagTimeline diagTimeline2 = WakeDiagnosticsService.BuildTimeline(array, new DateTime(2026, 9, 21, 8, 0, 0, DateTimeKind.Utc), tz, 1);
		R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DIo(), array.Count((string x) => x.Contains(PowerActionExecutor.CommentPrefix)) == 1 && diagTimeline2.Days[0].Items.Any((DiagItem x) => x.Kind == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.pu() && x.Small == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ETr()), Rows(diagTimeline2.Days[0]));
		R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DIP(), WakeDiagnosticsService.WhoLabel(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DIp(), PowerActionExecutor.CommentPrefix + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BHm()) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DIQ() && WakeDiagnosticsService.WhoLabel(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DIp(), PowerActionExecutor.CommentPrefix + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MM()) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DIq() && WakeDiagnosticsService.WhoLabel(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DIp(), PowerActionExecutor.CommentPrefix + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ua()) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DIR() && WakeDiagnosticsService.WhoLabel(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DIp(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DIr()) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DIS(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		DiagTimeline diagTimeline3 = WakeDiagnosticsService.BuildTimeline(WakeFx.SeqB, new DateTime(2026, 9, 16, 10, 0, 0, DateTimeKind.Utc), tz, 1);
		R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DIs(), Rows(diagTimeline3.Days[0]) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DIT(), Rows(diagTimeline3.Days[0]));
		DiagTimeline diagTimeline4 = WakeDiagnosticsService.BuildTimeline(new string[1] { _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DhL() }, new DateTime(2026, 9, 12, 18, 0, 0, DateTimeKind.Utc), tz, 1);
		string name3 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DIt();
		bool ok3 = Rows(diagTimeline4.Days[0]) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DIU() && diagTimeline4.Days[0].Crashes == 1 && diagTimeline4.Crashes == 1 && diagTimeline4.LastCrashDate == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DIu() && diagTimeline4.LastCrashTime == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DIV() && diagTimeline4.LastCrashCause == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DIv();
		string text = Rows(diagTimeline4.Days[0]);
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(17, 4);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DIW());
		defaultInterpolatedStringHandler.AppendFormatted(diagTimeline4.Crashes);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eT());
		defaultInterpolatedStringHandler.AppendFormatted(diagTimeline4.LastCrashDate);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
		defaultInterpolatedStringHandler.AppendFormatted(diagTimeline4.LastCrashTime);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
		defaultInterpolatedStringHandler.AppendFormatted(diagTimeline4.LastCrashCause);
		R(name3, ok3, text + defaultInterpolatedStringHandler.ToStringAndClear());
		DiagTimeline diagTimeline5 = WakeDiagnosticsService.BuildTimeline(new string[1] { _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dhi() }, new DateTime(2026, 9, 10, 8, 0, 0, DateTimeKind.Utc), tz, 1);
		DiagItem diagItem = diagTimeline5.Days[0].Items.FirstOrDefault((DiagItem x) => x.Kind == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CEz());
		string name4 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DIw();
		bool ok4 = diagItem != null && diagItem.Time == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DIX() && diagItem.Until == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DIx() && diagItem.UntilDate == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DIY() && diagTimeline5.LastCrashTime == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		string failDetail;
		if (diagItem != null)
		{
			string text2 = Row(diagItem);
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(14, 3);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DIy());
			defaultInterpolatedStringHandler.AppendFormatted(diagItem.From);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DIZ());
			defaultInterpolatedStringHandler.AppendFormatted(diagItem.Until);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
			defaultInterpolatedStringHandler.AppendFormatted(diagItem.UntilDate);
			failDetail = text2 + defaultInterpolatedStringHandler.ToStringAndClear();
		}
		else
		{
			failDetail = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.zP();
		}
		R(name4, ok4, failDetail);
		R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DIz(), WakeDiagnosticsService.Dur(TimeSpan.FromSeconds(15.6)) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DiA() && WakeDiagnosticsService.Dur(TimeSpan.FromMinutes(21.0)) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dia() && WakeDiagnosticsService.Dur(new TimeSpan(5, 34, 0)) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DiB() && WakeDiagnosticsService.Dur(TimeSpan.FromHours(9.0)) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dib(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		string value;
		if (_fail != 0)
		{
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(26, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DiC());
			defaultInterpolatedStringHandler.AppendFormatted(_fail);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aaI());
			value = defaultInterpolatedStringHandler.ToStringAndClear();
		}
		else
		{
			value = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dic();
		}
		Console.WriteLine(value);
		return (_fail != 0) ? 1 : 0;
		static string Row(DiagItem x)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(8, 5);
			defaultInterpolatedStringHandler2.AppendFormatted(x.Time);
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
			defaultInterpolatedStringHandler2.AppendFormatted(x.Kind);
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DiD());
			defaultInterpolatedStringHandler2.AppendFormatted(x.Text);
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Did());
			defaultInterpolatedStringHandler2.AppendFormatted(x.Small);
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.vz());
			defaultInterpolatedStringHandler2.AppendFormatted(x.Badge);
			return defaultInterpolatedStringHandler2.ToStringAndClear();
		}
		static string Rows(DiagDay d)
		{
			return string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qg(), d.Items.Select(Row));
		}
	}
}
