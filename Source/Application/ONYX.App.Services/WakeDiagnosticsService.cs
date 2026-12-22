using System;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Xml;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services;

public sealed class WakeDiagnosticsService
{
	private sealed record Rec(string Provider, int Id, DateTime TimeUtc, Dictionary<string, string> Data, string Binary)
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gob());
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
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GMd());
			builder.Append((object?)Provider);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GME());
			builder.Append(Id.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GMe());
			builder.Append(TimeUtc.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fC());
			builder.Append(Data);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GMf());
			builder.Append((object?)Binary);
			return true;
		}
	}

	private readonly object _gate = new object();

	private List<WakeEvent> _cache = new List<WakeEvent>();

	private DateTime _cacheAtUtc = DateTime.MinValue;

	private bool _reading;

	private string? _readError;

	private DiagTimeline? _timeline;

	private static readonly Regex TaskPath = new Regex(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Etk(), RegexOptions.Compiled);

	private static readonly Regex NetworkDevice = new Regex(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EtL(), RegexOptions.IgnoreCase | RegexOptions.Compiled);

	public static string OwnerMarker => InstallationIdentity.Current.FolderName;

	public List<WakeEvent> Cached
	{
		get
		{
			lock (_gate)
			{
				return _cache;
			}
		}
	}

	public bool ReadFailed
	{
		get
		{
			lock (_gate)
			{
				return _readError != null;
			}
		}
	}

	public DiagTimeline? Timeline
	{
		get
		{
			lock (_gate)
			{
				return _timeline;
			}
		}
	}

	internal static bool OwnsSource(string value)
	{
		if (value.Contains(OwnerMarker, StringComparison.OrdinalIgnoreCase))
		{
			return !value.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.tV(), StringComparison.OrdinalIgnoreCase);
		}
		return false;
	}

	public void RefreshAsync(Action? onDone = null, int maxAgeSec = 60)
	{
		Action onDone2 = onDone;
		lock (_gate)
		{
			if (_reading)
			{
				return;
			}
			if ((DateTime.UtcNow - _cacheAtUtc).TotalSeconds < (double)maxAgeSec && _cache.Count > 0)
			{
				onDone2?.Invoke();
				return;
			}
			_reading = true;
		}
		Task.Run(delegate
		{
			DiagTimeline timeline = null;
			string readError = null;
			List<WakeEvent> cache;
			try
			{
				List<string> xmls = ReadXml();
				cache = Build(xmls, 30, DateTime.Now);
				timeline = BuildTimeline(xmls, DateTime.UtcNow, TimeZoneInfo.Local, 7);
			}
			catch (Exception ex)
			{
				LogService.Error(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.God(), ex);
				cache = new List<WakeEvent>();
				readError = ex.GetType().Name;
			}
			lock (_gate)
			{
				_cache = cache;
				_timeline = timeline;
				_cacheAtUtc = DateTime.UtcNow;
				_readError = readError;
				_reading = false;
			}
			try
			{
				onDone2?.Invoke();
			}
			catch
			{
			}
		});
	}

	internal static DiagTimeline BuildLive(int dayCount = 7)
	{
		return BuildTimeline(ReadXml(), DateTime.UtcNow, TimeZoneInfo.Local, dayCount);
	}

	private static List<string> ReadXml()
	{
		using EventLogReader eventLogReader = new EventLogReader(new EventLogQuery(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uW(), PathType.LogName, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ETk())
		{
			ReverseDirection = true
		});
		List<string> list = new List<string>();
		EventRecord eventRecord = eventLogReader.ReadEvent();
		while (eventRecord != null && list.Count < 3000)
		{
			using (eventRecord)
			{
				try
				{
					list.Add(eventRecord.ToXml());
				}
				catch
				{
				}
			}
			eventRecord = eventLogReader.ReadEvent();
		}
		return list;
	}

	internal static List<WakeEvent> Build(IEnumerable<string> xmls, int max, DateTime nowLocal)
	{
		List<Rec> list = new List<Rec>();
		foreach (string xml in xmls)
		{
			try
			{
				Rec rec3 = ParseRec(xml);
				if ((object)rec3 != null)
				{
					list.Add(rec3);
				}
			}
			catch
			{
			}
		}
		list.Sort((Rec a, Rec b) => b.TimeUtc.CompareTo(a.TimeUtc));
		List<(DateTime Logged, DateTime? Crash)> source = (from rec2 in list
			where rec2.Id == 6008 && rec2.Provider == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BWr()
			select (Logged: rec2.TimeUtc, Crash: CrashUtcFrom6008(rec2.Binary))).Where(delegate((DateTime Logged, DateTime? Crash) t)
		{
			DateTime? item = t.Crash;
			return item.HasValue;
		}).ToList();
		List<WakeEvent> list2 = new List<WakeEvent>();
		foreach (Rec r in list)
		{
			if (list2.Count >= max)
			{
				break;
			}
			WakeEvent wakeEvent = null;
			if (r.Provider == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BWa() && r.Id == 41)
			{
				DateTime? crash6008Utc = (from t in source
					where Math.Abs((t.Logged - r.TimeUtc).TotalMinutes) <= 5.0
					select t.Crash).FirstOrDefault();
				wakeEvent = Shutdown(r, crash6008Utc);
			}
			else if (r.Provider == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EOT() && r.Id == 1)
			{
				wakeEvent = Wake(r);
			}
			if (wakeEvent != null)
			{
				wakeEvent.TimeText = wakeEvent.WhenLocal.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Sg(), CultureInfo.InvariantCulture);
				wakeEvent.RelWhen = Rel(wakeEvent.WhenLocal, nowLocal);
				list2.Add(wakeEvent);
			}
		}
		list2.Sort((WakeEvent a, WakeEvent b) => b.WhenLocal.CompareTo(a.WhenLocal));
		return list2;
	}

	internal static DiagTimeline BuildTimeline(IEnumerable<string> xmls, DateTime nowUtc, TimeZoneInfo tz, int dayCount)
	{
		List<Rec> list = new List<Rec>();
		foreach (string xml in xmls)
		{
			try
			{
				Rec rec3 = ParseRec(xml);
				if ((object)rec3 != null)
				{
					list.Add(rec3);
				}
			}
			catch
			{
			}
		}
		list.Sort((Rec a, Rec rec2) => a.TimeUtc.CompareTo(rec2.TimeUtc));
		List<DateTime> list2 = (from rec2 in list
			where rec2.Provider == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EOt() && rec2.Id == 12
			select DataUtc(rec2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ETR()) ?? rec2.TimeUtc into t
			orderby t
			select t).ToList();
		List<DateTime> list3 = (from rec2 in list
			where rec2.Provider == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EOt() && rec2.Id == 13
			select DataUtc(rec2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GoC()) ?? rec2.TimeUtc into t
			orderby t
			select t).ToList();
		List<(DateTime At, string Label)> who = (from rec2 in list
			where rec2.Provider == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Goc() && rec2.Id == 1074
			select (At: rec2.TimeUtc, Label: WhoLabel(rec2.Data.GetValueOrDefault(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ByB(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()), rec2.Data.GetValueOrDefault(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GoD(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX())))).ToList();
		List<(DateTime, int)> source = (from rec2 in list
			where rec2.Provider == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BWa() && rec2.Id == 42
			select (At: rec2.TimeUtc, Reason: ParseInt(rec2.Data, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dgx()))).ToList();
		List<(DateTime Logged, DateTime? Crash)> source2 = (from rec2 in list
			where rec2.Id == 6008 && rec2.Provider == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BWr()
			select (Logged: rec2.TimeUtc, Crash: CrashUtcFrom6008(rec2.Binary))).Where(delegate((DateTime Logged, DateTime? Crash) t)
		{
			DateTime? item = t.Crash;
			return item.HasValue;
		}).ToList();
		List<DiagItem> list4 = new List<DiagItem>();
		List<(DateTime, bool)> list5 = new List<(DateTime, bool)>();
		List<(DateTime At, string, string)> list6 = new List<(DateTime At, string, string)>();
		List<WakeEvent> list7 = new List<WakeEvent>();
		foreach (DateTime s in list3)
		{
			bool flag = list2.Any((DateTime dateTime3) => dateTime3 > s && dateTime3 <= s.AddMinutes(3.0));
			list4.Add(new DiagItem
			{
				AtUtc = s,
				Kind = (flag ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.pu() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kd()),
				Text = (flag ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ETl() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ETL()),
				Small = WhoNear(s)
			});
			list5.Add((s, false));
		}
		foreach (DateTime b in list2)
		{
			if (!list3.Any((DateTime dateTime3) => dateTime3 < b && dateTime3 >= b.AddMinutes(-3.0)))
			{
				list4.Add(new DiagItem
				{
					AtUtc = b,
					Kind = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kv(),
					Text = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ETM()
				});
			}
			list5.Add((b, true));
		}
		foreach (Rec r in list.Where((Rec rec2) => rec2.Provider == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BWa() && rec2.Id == 41))
		{
			DateTime? crash6008Utc = (from t in source2
				where Math.Abs((t.Logged - r.TimeUtc).TotalMinutes) <= 5.0
				select t.Crash).FirstOrDefault();
			WakeEvent wakeEvent = Shutdown(r, crash6008Utc);
			if (wakeEvent.TimeExact)
			{
				list4.Add(new DiagItem
				{
					AtUtc = wakeEvent.WhenUtc,
					Kind = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CEz(),
					Text = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ETm(),
					Small = wakeEvent.Cause
				});
				list5.Add((wakeEvent.WhenUtc, false));
				list6.Add((wakeEvent.WhenUtc, Hm(wakeEvent.WhenUtc), wakeEvent.CauseShort));
				continue;
			}
			DateTime cur = list2.Where((DateTime dateTime3) => dateTime3 <= r.TimeUtc.AddMinutes(1.0)).Select((Func<DateTime, DateTime?>)((DateTime value2) => value2)).LastOrDefault() ?? r.TimeUtc;
			DateTime? dateTime4 = list.Where((Rec x) => x.TimeUtc < cur.AddMinutes(-1.0)).Select((Func<Rec, DateTime?>)((Rec x) => x.TimeUtc)).LastOrDefault();
			DateTime valueOrDefault = dateTime4.GetValueOrDefault(cur);
			list4.Add(new DiagItem
			{
				AtUtc = valueOrDefault,
				Time = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DIX(),
				Kind = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CEz(),
				Text = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ETN(),
				Small = wakeEvent.Cause,
				From = ((!dateTime4.HasValue) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX() : Hm(dateTime4.Value)),
				Until = Hm(cur),
				UntilDate = Iso(cur)
			});
			list5.Add((valueOrDefault, false));
			list6.Add((valueOrDefault, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), wakeEvent.CauseShort));
		}
		foreach (Rec item2 in list.Where((Rec rec2) => rec2.Provider == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EOT() && rec2.Id == 1))
		{
			WakeEvent wakeEvent2 = Wake(item2);
			list7.Add(wakeEvent2);
			DateTime? sleepUtc = wakeEvent2.SleepUtc;
			if (!sleepUtc.HasValue)
			{
				continue;
			}
			DateTime sl = sleepUtc.GetValueOrDefault();
			DateTime whenUtc = wakeEvent2.WhenUtc;
			if (wakeEvent2.PowerState >= 5 && who.Any(((DateTime At, string Label) x) => x.At <= sl.AddSeconds(30.0) && x.At >= sl.AddMinutes(-3.0)))
			{
				list4.Add(new DiagItem
				{
					AtUtc = sl,
					Kind = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kd(),
					Text = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ETL(),
					Small = WhoNear(sl)
				});
				list4.Add(new DiagItem
				{
					AtUtc = whenUtc,
					Kind = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kv(),
					Text = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ETM()
				});
				list5.Add((sl, false));
				list5.Add((whenUtc, true));
				continue;
			}
			string text = (source.Any<(DateTime, int)>(((DateTime At, int Reason) k) => Math.Abs((k.At - sl).TotalMinutes) <= 2.0 && k.Reason == 7) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ETn() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			string badge = ((!wakeEvent2.Unknown) ? (wakeEvent2.Wanted ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bfi()) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ETO());
			string text2 = ((wakeEvent2.By.Length > 0) ? wakeEvent2.By : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ETo());
			string text3 = Dur(whenUtc - sl) + ((wakeEvent2.PowerState == 5) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ETp() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ETP());
			if (L(sl).Date == L(whenUtc).Date)
			{
				list4.Add(new DiagItem
				{
					AtUtc = sl,
					Kind = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Efc(),
					Text = text3,
					Small = ((text.Length > 0) ? (text + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cjf() + text2) : text2),
					Badge = badge
				});
			}
			else
			{
				list4.Add(new DiagItem
				{
					AtUtc = sl,
					Kind = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Efc(),
					Text = text3,
					Small = text
				});
				list4.Add(new DiagItem
				{
					AtUtc = whenUtc,
					Kind = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bys(),
					Text = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ETQ(),
					Small = text2,
					Badge = badge
				});
			}
			list5.Add((sl, false));
			list5.Add((whenUtc, true));
		}
		DateTime date = L(nowUtc).Date;
		DateTime startUtc = TimeZoneInfo.ConvertTimeToUtc(DateTime.SpecifyKind(date.AddDays(-(dayCount - 1)), DateTimeKind.Unspecified), tz);
		list5.Sort(((DateTime At, bool On) a, (DateTime At, bool On) tuple3) => a.At.CompareTo(tuple3.At));
		bool flag2 = list5.Count == 0 || !list5[0].Item2;
		foreach (var item3 in list5)
		{
			if (item3.Item1 > startUtc)
			{
				break;
			}
			flag2 = item3.Item2;
		}
		List<(DateTime, DateTime)> list8 = new List<(DateTime, DateTime)>();
		DateTime dateTime5 = startUtc;
		foreach (var item4 in list5.Where<(DateTime, bool)>(((DateTime At, bool On) t) => t.At > startUtc && t.At <= nowUtc))
		{
			if (flag2 && item4.Item1 > dateTime5)
			{
				list8.Add((dateTime5, item4.Item1));
			}
			flag2 = item4.Item2;
			(dateTime5, _) = item4;
		}
		if (flag2 && nowUtc > dateTime5)
		{
			list8.Add((dateTime5, nowUtc));
		}
		if (flag2)
		{
			list4.Add(new DiagItem
			{
				AtUtc = nowUtc,
				Kind = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kv(),
				Text = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ETq()
			});
		}
		DiagTimeline diagTimeline = new DiagTimeline();
		for (int i = 0; i < dayCount; i++)
		{
			DateTime value3 = date.AddDays(-i);
			DateTime dA = TimeZoneInfo.ConvertTimeToUtc(DateTime.SpecifyKind(value3, DateTimeKind.Unspecified), tz);
			DateTime dB = TimeZoneInfo.ConvertTimeToUtc(DateTime.SpecifyKind(value3.AddDays(1.0), DateTimeKind.Unspecified), tz);
			List<DiagItem> list9 = (from x in list4
				where x.AtUtc >= dA && x.AtUtc < dB && x.AtUtc <= nowUtc
				orderby x.AtUtc
				select x).ToList();
			foreach (DiagItem item5 in list9)
			{
				if (item5.Time.Length == 0)
				{
					item5.Time = Hm(item5.AtUtc);
				}
			}
			double num = list8.Sum<(DateTime, DateTime)>(((DateTime A, DateTime B) tuple3) => Math.Max(0.0, (Min(tuple3.B, dB) - Max(tuple3.A, dA)).TotalMinutes));
			diagTimeline.Days.Add(new DiagDay
			{
				Date = value3.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DUL(), CultureInfo.InvariantCulture),
				Items = list9,
				Crashes = list9.Count((DiagItem x) => x.Kind == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CEz()),
				OnMinutes = (int)Math.Round(num),
				NoData = (list9.Count == 0 && num < 1.0)
			});
		}
		List<(DateTime At, string, string)> list10 = (from c in list6
			where c.At >= startUtc && c.At <= nowUtc
			orderby c.At
			select c).ToList();
		diagTimeline.Crashes = list10.Count;
		if (list10.Count > 0)
		{
			(DateTime At, string, string) tuple5 = list10[list10.Count - 1];
			diagTimeline.LastCrashDate = Iso(tuple5.Item1);
			diagTimeline.LastCrashTime = tuple5.Item2;
			diagTimeline.LastCrashCause = tuple5.Item3;
		}
		diagTimeline.Unwanted = list7.Count((WakeEvent w) => !w.Wanted && !w.Unknown && w.WhenUtc >= startUtc && w.WhenUtc <= nowUtc);
		return diagTimeline;
		string Hm(DateTime u)
		{
			return L(u).ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Sg(), CultureInfo.InvariantCulture);
		}
		string Iso(DateTime u)
		{
			return L(u).ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DUL(), CultureInfo.InvariantCulture);
		}
		DateTime L(DateTime u)
		{
			return TimeZoneInfo.ConvertTimeFromUtc(DateTime.SpecifyKind(u, DateTimeKind.Utc), tz);
		}
		string WhoNear(DateTime t)
		{
			return (from w in who
				where w.At <= t.AddSeconds(30.0) && w.At >= t.AddMinutes(-3.0)
				orderby w.At descending
				select w.Label).FirstOrDefault() ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		}
	}

	private static DateTime Min(DateTime a, DateTime b)
	{
		if (!(a < b))
		{
			return b;
		}
		return a;
	}

	private static DateTime Max(DateTime a, DateTime b)
	{
		if (!(a > b))
		{
			return b;
		}
		return a;
	}

	private static DateTime? DataUtc(Rec r, string key)
	{
		if (!DateTime.TryParse(r.Data.GetValueOrDefault(key, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()), CultureInfo.InvariantCulture, DateTimeStyles.AdjustToUniversal | DateTimeStyles.AssumeUniversal, out var result) || result.Year <= 2000)
		{
			return null;
		}
		return result;
	}

	internal static DateTime? WakeUtcOf(string xml)
	{
		Rec rec = ParseRec(xml);
		if ((object)rec == null || !(rec.Provider == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EOT()) || rec.Id != 1)
		{
			return null;
		}
		return Wake(rec).WhenUtc;
	}

	internal static DateTime? BootUtcOf(string xml)
	{
		Rec rec = ParseRec(xml);
		if ((object)rec == null || !(rec.Provider == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EOt()) || rec.Id != 12)
		{
			return null;
		}
		return DataUtc(rec, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ETR()) ?? rec.TimeUtc;
	}

	internal static string WhoLabel(string param1, string param6 = "")
	{
		string text = param6.Trim();
		if (text.StartsWith(PowerActionExecutor.CommentPrefix, StringComparison.Ordinal))
		{
			string text2 = text;
			int length = PowerActionExecutor.CommentPrefix.Length;
			string text3 = text2.Substring(length, text2.Length - length);
			if (!(text3 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.rx()))
			{
				if (!(text3 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BHm()))
				{
					if (text3 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MM())
					{
						return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DIq();
					}
					return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DIR();
				}
				return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DIQ();
			}
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ETr();
		}
		string text4 = param1.Trim();
		int num = text4.IndexOf(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EV(), StringComparison.Ordinal);
		if (num > 0)
		{
			text4 = text4.Substring(0, num);
		}
		string text5 = Path.GetFileName(text4).ToLowerInvariant();
		string text6 = text5;
		if (text6 != null)
		{
			switch (text6.Length)
			{
			case 12:
				switch (text6[0])
				{
				case 's':
					if (text6 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EFQ())
					{
						return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DIS();
					}
					goto end_IL_00bf;
				case 'w':
					if (text6 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EbG())
					{
						return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dwf();
					}
					goto end_IL_00bf;
				case 'e':
					break;
				case 't':
					goto IL_01f6;
				default:
					goto end_IL_00bf;
				}
				if (!(text6 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ss()))
				{
					break;
				}
				goto IL_0206;
			case 19:
			{
				char c = text6[1];
				if (c != 'o')
				{
					if (c != 'u' || !(text6 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ETU()))
					{
						break;
					}
				}
				else if (!(text6 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ETt()))
				{
					break;
				}
				goto IL_020c;
			}
			case 27:
				if (!(text6 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ETS()))
				{
					break;
				}
				goto IL_0206;
			case 20:
				if (!(text6 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ETT()))
				{
					break;
				}
				goto IL_020c;
			case 13:
				if (!(text6 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ETu()))
				{
					break;
				}
				goto IL_020c;
			case 21:
				if (!(text6 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ETV()))
				{
					break;
				}
				goto IL_020c;
			case 0:
				{
					return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
				}
				IL_01f6:
				if (!(text6 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ETs()))
				{
					break;
				}
				goto IL_020c;
				IL_0206:
				return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ETv();
				IL_020c:
				return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ETW();
				end_IL_00bf:
				break;
			}
		}
		if (text5.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ETw(), StringComparison.Ordinal))
		{
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DIR();
		}
		return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ETX() + text5;
	}

	private static string Fa(long n)
	{
		return string.Concat(from c in n.ToString(CultureInfo.InvariantCulture)
			select (c >= '0' && c <= '9') ? ((char)(1776 + (c - 48))) : c);
	}

	internal static string Dur(TimeSpan d)
	{
		if (d < TimeSpan.Zero)
		{
			d = TimeSpan.Zero;
		}
		if (d.TotalMinutes < 1.0)
		{
			return Fa((long)d.TotalSeconds) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EIV();
		}
		if (d.TotalHours < 1.0)
		{
			return Fa((long)d.TotalMinutes) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dlz();
		}
		long n = (long)d.TotalHours;
		long num = d.Minutes;
		if (num != 0L)
		{
			return Fa(n) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ETx() + Fa(num) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dlz();
		}
		return Fa(n) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ETY();
	}

	private static Rec? ParseRec(string xml)
	{
		XmlDocument xmlDocument = new XmlDocument();
		xmlDocument.LoadXml(xml);
		string provider = xmlDocument.GetElementsByTagName(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EkO()).Cast<XmlNode>().FirstOrDefault()?.Attributes?[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dfX()]?.Value ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		string s = xmlDocument.GetElementsByTagName(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EkP()).Cast<XmlNode>().FirstOrDefault()?.InnerText ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		string s2 = xmlDocument.GetElementsByTagName(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eko()).Cast<XmlNode>().FirstOrDefault()?.Attributes?[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DbQ()]?.Value ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		if (!int.TryParse(s, out var result))
		{
			return null;
		}
		if (!DateTime.TryParse(s2, CultureInfo.InvariantCulture, DateTimeStyles.AdjustToUniversal | DateTimeStyles.AssumeUniversal, out var result2))
		{
			return null;
		}
		Dictionary<string, string> dictionary = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
		foreach (XmlNode item in xmlDocument.GetElementsByTagName(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ekq()))
		{
			string text = item.Attributes?[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dfX()]?.Value;
			if (!string.IsNullOrEmpty(text))
			{
				dictionary[text] = item.InnerText;
			}
		}
		string text2 = xmlDocument.GetElementsByTagName(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EkR()).Cast<XmlNode>().FirstOrDefault()?.InnerText ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		return new Rec(provider, result, result2, dictionary, text2.Trim());
	}

	internal static DateTime? CrashUtcFrom6008(string hex)
	{
		if (hex.Length < 64)
		{
			return null;
		}
		try
		{
			return new DateTime(W(0), W(1), W(3), W(4), W(5), W(6), DateTimeKind.Utc);
		}
		catch
		{
			return null;
		}
		int W(int word)
		{
			return Convert.ToInt32(hex.Substring(32 + word * 4 + 2, 2) + hex.Substring(32 + word * 4, 2), 16);
		}
	}

	private static WakeEvent Shutdown(Rec r, DateTime? crash6008Utc)
	{
		DateTime bootUtc = r.TimeUtc;
		DateTime? dateTime = null;
		if (long.TryParse(r.Data.GetValueOrDefault(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BWC(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs()), out var result) && result > 0)
		{
			try
			{
				DateTime dateTime2 = DateTime.FromFileTimeUtc(result);
				if (Plausible(dateTime2))
				{
					dateTime = dateTime2;
				}
			}
			catch
			{
			}
		}
		DateTime? dateTime3;
		if (crash6008Utc.HasValue)
		{
			DateTime valueOrDefault = crash6008Utc.GetValueOrDefault();
			if (Plausible(valueOrDefault))
			{
				dateTime3 = valueOrDefault;
				goto IL_0088;
			}
		}
		dateTime3 = null;
		goto IL_0088;
		IL_0088:
		DateTime? dateTime4 = dateTime3;
		DateTime? dateTime5 = ((!dateTime.HasValue) ? dateTime4 : ((!dateTime4.HasValue) ? dateTime : ((dateTime > dateTime4) ? dateTime : dateTime4)));
		long result2 = 0L;
		long.TryParse(r.Data.GetValueOrDefault(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BWB(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs()), out result2);
		int num = ParseInt(r.Data, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BWb());
		string text;
		string causeShort;
		if (result2 != 0L)
		{
			if ((result2 & 0xF0000000u) == 268435456)
			{
				result2 &= 0xFFFFFFF;
			}
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(16, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ETy());
			defaultInterpolatedStringHandler.AppendFormatted(result2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bZC());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
			text = defaultInterpolatedStringHandler.ToStringAndClear();
			causeShort = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ETX() + text;
		}
		else if (num > 0)
		{
			text = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dho();
			causeShort = text;
		}
		else if (dateTime.HasValue)
		{
			text = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DhM();
			causeShort = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DIv();
		}
		else
		{
			text = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dhk();
			causeShort = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ETZ();
		}
		return new WakeEvent
		{
			WhenUtc = dateTime5.GetValueOrDefault(bootUtc),
			WhenLocal = dateTime5.GetValueOrDefault(bootUtc).ToLocalTime(),
			TimeExact = dateTime5.HasValue,
			Source = ((!dateTime5.HasValue) ? (text + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ETz()) : text),
			Wanted = false,
			Kind = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EtA(),
			Cause = text,
			CauseShort = causeShort,
			BootUtc = bootUtc
		};
		bool Plausible(DateTime u)
		{
			if (u < bootUtc)
			{
				return u > bootUtc.AddDays(-30.0);
			}
			return false;
		}
	}

	private static WakeEvent Wake(Rec r)
	{
		Dictionary<string, string> data = r.Data;
		int num = ParseInt(data, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eta());
		string text = data.GetValueOrDefault(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EtB(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()).Trim();
		string text2 = data.GetValueOrDefault(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Etb(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()).Trim();
		string text3 = data.GetValueOrDefault(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EtC(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()).Trim();
		DateTime result;
		DateTime dateTime = ((DateTime.TryParse(data.GetValueOrDefault(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Etc(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()), CultureInfo.InvariantCulture, DateTimeStyles.AdjustToUniversal | DateTimeStyles.AssumeUniversal, out result) && result.Year > 2000) ? result : r.TimeUtc);
		WakeEvent wakeEvent = new WakeEvent
		{
			WhenUtc = dateTime,
			WhenLocal = dateTime.ToLocalTime(),
			Kind = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bys(),
			PowerState = ParseInt(data, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EtD())
		};
		if (DateTime.TryParse(data.GetValueOrDefault(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Etd(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()), CultureInfo.InvariantCulture, DateTimeStyles.AdjustToUniversal | DateTimeStyles.AssumeUniversal, out var result2) && result2.Year > 2000 && result2 <= dateTime)
		{
			wakeEvent.SleepUtc = result2;
		}
		Match match = TaskPath.Match(text);
		object obj;
		if (match == null || !match.Success)
		{
			Match match2 = TaskPath.Match(text3);
			obj = ((match2 != null && match2.Success) ? match2.Groups[1].Value : null);
		}
		else
		{
			obj = match.Groups[1].Value;
		}
		string text4 = (string)obj;
		if (OwnsSource(text) || OwnsSource(text2) || OwnsSource(text3))
		{
			wakeEvent.Source = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dhw();
			wakeEvent.Wanted = true;
			wakeEvent.Ours = true;
			wakeEvent.By = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EtE();
		}
		else if (num == 8 || text2.Length > 0 || text4 != null)
		{
			string text5 = ((text4 != null) ? TaskLabel(text4) : ShortOwner(text2));
			wakeEvent.Source = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ete() + text5;
			wakeEvent.Wanted = false;
			wakeEvent.By = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EtF() + text5;
		}
		else if (text.Length > 0)
		{
			wakeEvent.Source = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Etf() + text;
			wakeEvent.Wanted = !NetworkDevice.IsMatch(text);
			wakeEvent.By = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EtG() + text;
		}
		else if (num == 1)
		{
			wakeEvent.Source = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DIe();
			wakeEvent.Wanted = true;
			wakeEvent.By = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Etg();
		}
		else
		{
			wakeEvent.Source = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EtH();
			wakeEvent.Unknown = true;
		}
		return wakeEvent;
	}

	private static string TaskLabel(string task)
	{
		if (task.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eth(), StringComparison.OrdinalIgnoreCase) || task.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EtI(), StringComparison.OrdinalIgnoreCase))
		{
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ETW();
		}
		return ShortOwner(task);
	}

	private static int ParseInt(Dictionary<string, string> d, string key)
	{
		if (!d.TryGetValue(key, out var value) || !int.TryParse(value, out var result))
		{
			return -1;
		}
		return result;
	}

	private static string ShortOwner(string owner)
	{
		string text = owner.Trim().Trim('{', '}');
		int num = text.LastIndexOfAny(new char[2] { '\\', '/' });
		if (num >= 0 && num < text.Length - 1)
		{
			string text2 = text;
			int num2 = num + 1;
			text = text2.Substring(num2, text2.Length - num2);
		}
		if (text.Length <= 48)
		{
			return text;
		}
		return text.Substring(0, 48);
	}

	private static string Rel(DateTime whenLocal, DateTime nowLocal)
	{
		TimeSpan timeSpan = nowLocal - whenLocal;
		if (timeSpan.TotalMinutes < 60.0)
		{
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eti();
		}
		if (timeSpan.TotalHours < 24.0)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(9, 1);
			defaultInterpolatedStringHandler.AppendFormatted((int)timeSpan.TotalHours);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EtJ());
			return defaultInterpolatedStringHandler.ToStringAndClear();
		}
		int num = (int)timeSpan.TotalDays;
		switch (num)
		{
		case 1:
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dfj();
		case 2:
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Etj();
		default:
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(8, 1);
			defaultInterpolatedStringHandler2.AppendFormatted(num);
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EtK());
			return defaultInterpolatedStringHandler2.ToStringAndClear();
		}
		}
	}
}
