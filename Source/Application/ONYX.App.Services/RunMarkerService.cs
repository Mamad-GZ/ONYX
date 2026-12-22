using System;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using System.Xml;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services;

public static class RunMarkerService
{
	public enum PreviousOutcome
	{
		Clean,
		WindowsShutdown,
		IntentionalRestart,
		Upgraded,
		Died,
		Unknown
	}

	private sealed record SysRec(string Provider, int Id, int Level, DateTime TimeUtc, long Rid, Dictionary<string, string> Named, string Binary)
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GMD());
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
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GAB());
			builder.Append(Level.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GMe());
			builder.Append(TimeUtc.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GMF());
			builder.Append(Rid.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fTq());
			builder.Append(Named);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GMf());
			builder.Append((object?)Binary);
			return true;
		}
	}

	public enum MachineDeath
	{
		Unknown,
		None,
		Ambiguous,
		PowerButton,
		BlueScreen
	}

	private static readonly string MarkerPath = Path.Combine(LogService.LogDirectory, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ELm());

	private static readonly object Gate = new object();

	private const string StateRunning = "running";

	private const string StateShutdown = "shutdown";

	private const string StateRestart = "restart";

	private static readonly TimeSpan Heartbeat = TimeSpan.FromMinutes(1.0);

	private static Timer? _timer;

	private static string _version = string.Empty;

	private static DateTime _startedUtc;

	private static string? _latchedState;

	private static DateTime? _shutdownNotedUtc;

	private static bool _disarmed;

	private static string _phase = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();

	private static int _prevPid;

	private static DateTime? _prevLastSeenUtc;

	internal static readonly string NvmlHostFramePrefix = typeof(NvmlHost).FullName + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dd();

	internal const string SystemCrashFilter = "(Provider[@Name='Microsoft-Windows-Kernel-Power'] and EventID=41) or (Provider[@Name='EventLog'] and EventID=6008) or (Provider[@Name='Microsoft-Windows-WER-SystemErrorReporting'] and (EventID=1001 or EventID=1019)) or (Provider[@Name='Microsoft-Windows-WHEA-Logger'] and (Level=1 or Level=2 or Level=3))";

	internal static readonly TimeSpan SystemLookBack = TimeSpan.FromMinutes(10.0);

	internal const int SystemReadCap = 200;

	internal static readonly TimeSpan ShutdownGrace = TimeSpan.FromMinutes(10.0);

	public static string CurrentPhase => _phase;

	public static PreviousOutcome Previous { get; private set; } = PreviousOutcome.Clean;


	internal static int PreviousPid => _prevPid;

	internal static DateTime? PreviousLastSeenUtc => _prevLastSeenUtc;

	public static string? PreviousDetail { get; private set; }

	public static MachineDeath PreviousMachineDeath { get; private set; }

	public static long PreviousBugcheck { get; private set; }

	public static string PreviousSuspectedDriver { get; private set; } = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();


	public static void SetPhase(string phase)
	{
		try
		{
			string text = (phase ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()).Trim().Replace('|', '/');
			if (!(text == _phase))
			{
				_phase = text;
				if (!_disarmed)
				{
					Write(_latchedState ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.anE());
				}
			}
		}
		catch
		{
		}
	}

	public static void ClearPhase()
	{
		SetPhase(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
	}

	private static string? ReadWindowsCrashRecord()
	{
		if (_prevPid > 0)
		{
			DateTime? prevLastSeenUtc = _prevLastSeenUtc;
			if (prevLastSeenUtc.HasValue)
			{
				DateTime valueOrDefault = prevLastSeenUtc.GetValueOrDefault();
				return ReadWindowsCrashRecordFor(_prevPid, valueOrDefault);
			}
		}
		return null;
	}

	internal static string? ReadWindowsCrashRecordFor(int prevPid, DateTime seen)
	{
		try
		{
			string text = seen.AddMinutes(-5.0).ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aNy(), CultureInfo.InvariantCulture);
			string text2 = seen.AddMinutes(5.0).ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aNy(), CultureInfo.InvariantCulture);
			string query = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EkH() + text + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ekh() + text2 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EkI();
			using EventLogReader eventLogReader = new EventLogReader(new EventLogQuery(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DwN(), PathType.LogName, query)
			{
				ReverseDirection = true
			});
			for (EventRecord eventRecord = eventLogReader.ReadEvent(); eventRecord != null; eventRecord = eventLogReader.ReadEvent())
			{
				using (eventRecord)
				{
					IList<EventProperty> properties = eventRecord.Properties;
					if (properties.Count >= 10 && (properties[0].Value?.ToString() ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()).StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.tU(), StringComparison.OrdinalIgnoreCase) && (!int.TryParse(properties[8].Value?.ToString() ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), NumberStyles.Integer, CultureInfo.InvariantCulture, out var result) || result == prevPid))
					{
						string value = properties[3].Value?.ToString() ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oj();
						string value2 = properties[6].Value?.ToString() ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oj();
						string value3 = properties[7].Value?.ToString() ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oj();
						DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(43, 3);
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eki());
						defaultInterpolatedStringHandler.AppendFormatted(value);
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EkJ());
						defaultInterpolatedStringHandler.AppendFormatted(value2);
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ekj());
						defaultInterpolatedStringHandler.AppendFormatted(value3);
						return defaultInterpolatedStringHandler.ToStringAndClear();
					}
				}
			}
			return null;
		}
		catch (Exception ex)
		{
			LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EkK() + ex.GetType().Name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ekk());
			return null;
		}
	}

	private static string? ReadDotnetCrashRecord()
	{
		DateTime? prevLastSeenUtc = _prevLastSeenUtc;
		if (prevLastSeenUtc.HasValue)
		{
			return ReadDotnetCrashRecordFor(prevLastSeenUtc.GetValueOrDefault());
		}
		return null;
	}

	internal static string? ReadDotnetCrashRecordFor(DateTime seen)
	{
		try
		{
			string text = seen.AddMinutes(-5.0).ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aNy(), CultureInfo.InvariantCulture);
			string text2 = seen.AddMinutes(5.0).ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aNy(), CultureInfo.InvariantCulture);
			string query = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EkL() + text + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ekh() + text2 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EkI();
			using EventLogReader eventLogReader = new EventLogReader(new EventLogQuery(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DwN(), PathType.LogName, query)
			{
				ReverseDirection = true
			});
			for (EventRecord eventRecord = eventLogReader.ReadEvent(); eventRecord != null; eventRecord = eventLogReader.ReadEvent())
			{
				using (eventRecord)
				{
					string text3 = ((eventRecord.Properties.Count <= 0) ? null : eventRecord.Properties[0].Value?.ToString());
					if (text3 == null)
					{
						text3 = eventRecord.FormatDescription();
					}
					string text4 = ParseDotnetCrashText(text3);
					if (text4 != null)
					{
						return text4;
					}
				}
			}
			return null;
		}
		catch (Exception ex)
		{
			LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ekl() + ex.GetType().Name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
			return null;
		}
	}

	internal static string? ParseDotnetCrashText(string? text, int maxFrames = 10)
	{
		if (string.IsNullOrWhiteSpace(text))
		{
			return null;
		}
		string[] source = (from l in text.Split('\n')
			select l.Trim()).ToArray();
		if (!source.Any((string l) => l.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GMG(), StringComparison.OrdinalIgnoreCase)))
		{
			return null;
		}
		if (source.Any((string l) => l.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ahl() + NvmlHostFramePrefix, StringComparison.Ordinal)))
		{
			return null;
		}
		string text2 = source.FirstOrDefault((string l) => l.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EkM(), StringComparison.Ordinal))?.Substring(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EkM().Length).Trim();
		List<string> list = (from l in source.SkipWhile((string l) => !l.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GMg(), StringComparison.Ordinal)).Skip(1)
			where l.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ahl(), StringComparison.Ordinal)
			select l.Substring(3)).ToList();
		if (string.IsNullOrEmpty(text2) && list.Count == 0)
		{
			return null;
		}
		StringBuilder stringBuilder = new StringBuilder(string.IsNullOrEmpty(text2) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oj() : text2);
		if (list.Count > 0)
		{
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CKq()).Append(string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cng(), list.Take(maxFrames)));
		}
		if (list.Count > maxFrames)
		{
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ekm()).Append(list.Count - maxFrames).Append(')');
		}
		return stringBuilder.ToString();
	}

	internal static string SystemCrashQuery(DateTime fromUtc, DateTime toUtc)
	{
		return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EkN() + Iso(fromUtc) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ekh() + Iso(toUtc) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EkI();
		static string Iso(DateTime t)
		{
			return DateTime.SpecifyKind(t, DateTimeKind.Utc).ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aNy(), CultureInfo.InvariantCulture);
		}
	}

	private static string? ReadSystemCrashRecord(out MachineDeath death, out (long Code, string Driver) bug, string path = "System", PathType type = PathType.LogName)
	{
		death = MachineDeath.Unknown;
		bug = (Code: 0L, Driver: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		DateTime? prevLastSeenUtc = _prevLastSeenUtc;
		if (prevLastSeenUtc.HasValue)
		{
			return ReadSystemCrashRecordFor(prevLastSeenUtc.GetValueOrDefault(), DateTime.UtcNow, out death, out bug, path, type);
		}
		return null;
	}

	internal static string ReadSystemCrashRecordFor(DateTime lastSeenUtc, DateTime nowUtc, string path = "System", PathType type = PathType.LogName)
	{
		MachineDeath death;
		return ReadSystemCrashRecordFor(lastSeenUtc, nowUtc, out death, path, type);
	}

	internal static string ReadSystemCrashRecordFor(DateTime lastSeenUtc, DateTime nowUtc, out MachineDeath death, string path = "System", PathType type = PathType.LogName)
	{
		(long, string) bug;
		return ReadSystemCrashRecordFor(lastSeenUtc, nowUtc, out death, out bug, path, type);
	}

	internal static string ReadSystemCrashRecordFor(DateTime lastSeenUtc, DateTime nowUtc, out MachineDeath death, out (long Code, string Driver) bug, string path = "System", PathType type = PathType.LogName)
	{
		death = MachineDeath.Unknown;
		bug = (Code: 0L, Driver: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		try
		{
			using EventLogReader eventLogReader = new EventLogReader(new EventLogQuery(path, type, SystemCrashQuery(lastSeenUtc - SystemLookBack, nowUtc)));
			List<string> list = new List<string>();
			EventRecord eventRecord = eventLogReader.ReadEvent();
			while (eventRecord != null && list.Count < 200)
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
			death = ClassifyMachineDeath(list, lastSeenUtc, list.Count >= 200);
			bug = BugcheckAfter(list, lastSeenUtc);
			return SummarizeSystemCrash(list, lastSeenUtc);
		}
		catch (Exception ex)
		{
			LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ekn() + ex.GetType().Name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DcP() + ex.GetType().Name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh();
		}
	}

	private static SysRec? ParseSysRec(string xml)
	{
		XmlDocument doc = new XmlDocument();
		doc.LoadXml(xml);
		string provider = doc.GetElementsByTagName(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EkO()).Cast<XmlNode>().FirstOrDefault()?.Attributes?[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dfX()]?.Value ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		string s = doc.GetElementsByTagName(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eko()).Cast<XmlNode>().FirstOrDefault()?.Attributes?[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DbQ()]?.Value ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		if (!int.TryParse(Text(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EkP()), NumberStyles.Integer, CultureInfo.InvariantCulture, out var result))
		{
			return null;
		}
		if (!DateTime.TryParse(s, CultureInfo.InvariantCulture, DateTimeStyles.AdjustToUniversal | DateTimeStyles.AssumeUniversal, out var result2))
		{
			return null;
		}
		int.TryParse(Text(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ekp()), NumberStyles.Integer, CultureInfo.InvariantCulture, out var result3);
		long.TryParse(Text(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EkQ()), NumberStyles.Integer, CultureInfo.InvariantCulture, out var result4);
		Dictionary<string, string> dictionary = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
		foreach (XmlNode item in doc.GetElementsByTagName(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ekq()))
		{
			string text = item.Attributes?[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dfX()]?.Value;
			if (!string.IsNullOrEmpty(text))
			{
				dictionary[text] = item.InnerText.Trim();
			}
		}
		return new SysRec(provider, result, result3, result2, result4, dictionary, Text(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EkR()).Trim());
		string Text(string tag)
		{
			return doc.GetElementsByTagName(tag).Cast<XmlNode>().FirstOrDefault()?.InnerText ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		}
	}

	internal static string SummarizeSystemCrash(IEnumerable<string> xmls, DateTime lastSeenUtc)
	{
		List<SysRec> list = new List<SysRec>();
		foreach (string xml in xmls)
		{
			try
			{
				SysRec sysRec4 = ParseSysRec(xml);
				if ((object)sysRec4 != null)
				{
					list.Add(sysRec4);
				}
			}
			catch
			{
			}
		}
		list.Sort((SysRec a, SysRec b) => (a.TimeUtc != b.TimeUtc) ? a.TimeUtc.CompareTo(b.TimeUtc) : a.Rid.CompareTo(b.Rid));
		HashSet<SysRec> paired = new HashSet<SysRec>();
		List<string> list2 = new List<string>();
		Dictionary<(int, int), (int, int, string, string)> dictionary = new Dictionary<(int, int), (int, int, string, string)>();
		int num = 0;
		int num2 = 0;
		foreach (SysRec r in list)
		{
			string provider = r.Provider;
			if (!(provider == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BWa()))
			{
				if (!(provider == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BWr()))
				{
					if (!(provider == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BWL()))
					{
						if (!(provider == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ekr()))
						{
							continue;
						}
						(int, int) key3 = (r.Id, r.Level);
						if (dictionary.TryGetValue(key3, out var value))
						{
							(int, int, string, string) value2 = value;
							value2.Item2 = value.Item2 + 1;
							dictionary[key3] = value2;
							continue;
						}
						string value3 = r.Level switch
						{
							1 => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.sb(), 
							2 => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.My(), 
							3 => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.se(), 
							_ => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aEG() + r.Level.ToString(CultureInfo.InvariantCulture), 
						};
						string text = string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oW(), from k in new string[4]
							{
								_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eky(),
								_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EkZ(),
								_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ekz(),
								_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ELA()
							}.Where(r.Named.ContainsKey)
							select k + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET() + r.Named[k]);
						int count = list2.Count;
						DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(15, 2);
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ELa());
						defaultInterpolatedStringHandler.AppendFormatted(r.Id.ToString(CultureInfo.InvariantCulture));
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EV());
						defaultInterpolatedStringHandler.AppendFormatted(value3);
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
						dictionary[key3] = (count, 1, defaultInterpolatedStringHandler.ToStringAndClear(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET() + Z(r.TimeUtc) + ((text.Length > 0) ? (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cz() + text) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()));
						list2.Add(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
					}
					else if (r.Id == 1001)
					{
						if (num <= 3)
						{
							list2.Add(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ekw() + V(r, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ByB()) + ((r.Named.TryGetValue(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EkX(), out var value4) && value4.Length > 0) ? (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ekx() + value4) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()));
						}
					}
					else if (r.Id == 1019 && num <= 3)
					{
						list2.Add(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EkY() + V(r, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bye()));
					}
				}
				else if (r.Id == 6008 && num <= 3 && !paired.Contains(r))
				{
					string text2 = LastSign(r);
					if (text2 != null)
					{
						list2.Add(text2);
					}
				}
			}
			else
			{
				if (r.Id != 41)
				{
					continue;
				}
				if (++num > 3)
				{
					num2++;
					continue;
				}
				long.TryParse(V(r, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BWB()), NumberStyles.Integer, CultureInfo.InvariantCulture, out var result);
				long.TryParse(V(r, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BWC()), NumberStyles.Integer, CultureInfo.InvariantCulture, out var result2);
				long.TryParse(V(r, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BWb()), NumberStyles.Integer, CultureInfo.InvariantCulture, out var result3);
				DateTime? dateTime = null;
				if (result2 > 0)
				{
					try
					{
						DateTime dateTime2 = DateTime.FromFileTimeUtc(result2);
						if (dateTime2 < r.TimeUtc && dateTime2 > r.TimeUtc.AddDays(-30.0))
						{
							dateTime = dateTime2;
						}
					}
					catch
					{
					}
				}
				string text3;
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2;
				if (result == 0L)
				{
					if (result3 <= 0)
					{
						if (dateTime.HasValue)
						{
							DateTime valueOrDefault = dateTime.GetValueOrDefault();
							text3 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eks() + Z(valueOrDefault);
						}
						else
						{
							text3 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EkS();
						}
					}
					else
					{
						text3 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EkT();
					}
				}
				else
				{
					defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(14, 1);
					defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ekt());
					defaultInterpolatedStringHandler2.AppendFormatted(((result & 0xF0000000u) == 268435456) ? (result & 0xFFFFFFF) : result, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bZC());
					text3 = defaultInterpolatedStringHandler2.ToStringAndClear();
				}
				string value5 = text3;
				defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(119, 6);
				defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EkU());
				defaultInterpolatedStringHandler2.AppendFormatted(Z(r.TimeUtc));
				defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eku());
				defaultInterpolatedStringHandler2.AppendFormatted(V(r, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BWB()));
				defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oW());
				defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EkV());
				defaultInterpolatedStringHandler2.AppendFormatted(V(r, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BWC()));
				defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ekv());
				defaultInterpolatedStringHandler2.AppendFormatted(V(r, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BWb()));
				defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oW());
				defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EkW());
				defaultInterpolatedStringHandler2.AppendFormatted(V(r, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BWc()));
				defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EV());
				defaultInterpolatedStringHandler2.AppendFormatted(value5);
				defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
				list2.Add(defaultInterpolatedStringHandler2.ToStringAndClear());
				SysRec sysRec5 = list.FirstOrDefault((SysRec x) => x.Provider == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BWr() && x.Id == 6008 && !paired.Contains(x) && Math.Abs((x.TimeUtc - r.TimeUtc).TotalMinutes) <= 5.0);
				if ((object)sysRec5 != null)
				{
					string text4 = LastSign(sysRec5);
					if (text4 != null)
					{
						paired.Add(sysRec5);
						list2.Add(text4);
					}
				}
			}
		}
		foreach (var value6 in dictionary.Values)
		{
			list2[value6.Item1] = value6.Item3 + ((value6.Item2 > 1) ? (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ELB() + value6.Item2.ToString(CultureInfo.InvariantCulture) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ELb()) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()) + value6.Item4;
		}
		if (num2 > 0)
		{
			list2.Add(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.rJ() + num2.ToString(CultureInfo.InvariantCulture) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ELC());
		}
		if (list2.Count != 0)
		{
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ELc() + string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.asa(), list2);
		}
		return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dcg();
		string? LastSign(SysRec sysRec3)
		{
			DateTime? dateTime3 = WakeDiagnosticsService.CrashUtcFrom6008(sysRec3.Binary);
			if (!dateTime3.HasValue)
			{
				return null;
			}
			DateTime valueOrDefault2 = dateTime3.GetValueOrDefault();
			TimeSpan timeSpan = valueOrDefault2 - lastSeenUtc;
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler3 = new DefaultInterpolatedStringHandler(28, 2);
			defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GMH());
			defaultInterpolatedStringHandler3.AppendFormatted(Z(valueOrDefault2));
			defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GMh());
			defaultInterpolatedStringHandler3.AppendFormatted(Humanize(timeSpan.Duration()));
			defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
			return defaultInterpolatedStringHandler3.ToStringAndClear() + ((timeSpan >= TimeSpan.Zero) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GMI() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GAi()) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GMi();
		}
		static string V(SysRec sysRec3, string key2)
		{
			return sysRec3.Named.GetValueOrDefault(key2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oj());
		}
		static string Z(DateTime utc)
		{
			return utc.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.zs(), CultureInfo.InvariantCulture) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dnK();
		}
	}

	internal static MachineDeath ClassifyMachineDeath(IEnumerable<string> xmls, DateTime lastSeenUtc, bool truncated)
	{
		MachineDeath machineDeath = MachineDeath.None;
		foreach (string xml in xmls)
		{
			SysRec sysRec;
			try
			{
				sysRec = ParseSysRec(xml);
			}
			catch
			{
				continue;
			}
			if ((object)sysRec == null || sysRec.TimeUtc <= lastSeenUtc)
			{
				continue;
			}
			MachineDeath machineDeath2 = MachineDeath.None;
			string provider = sysRec.Provider;
			if (!(provider == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BWL()))
			{
				if (!(provider == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BWr()))
				{
					if (provider == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BWa() && sysRec.Id == 41)
					{
						long.TryParse(sysRec.Named.GetValueOrDefault(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BWB(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs()), NumberStyles.Integer, CultureInfo.InvariantCulture, out var result);
						long.TryParse(sysRec.Named.GetValueOrDefault(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BWb(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs()), NumberStyles.Integer, CultureInfo.InvariantCulture, out var result2);
						long.TryParse(sysRec.Named.GetValueOrDefault(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BWC(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs()), NumberStyles.Integer, CultureInfo.InvariantCulture, out var result3);
						bool flag = false;
						if (result3 > 0)
						{
							try
							{
								DateTime dateTime = DateTime.FromFileTimeUtc(result3);
								flag = dateTime > lastSeenUtc && dateTime < sysRec.TimeUtc;
							}
							catch
							{
							}
						}
						machineDeath2 = ((result != 0L) ? MachineDeath.BlueScreen : ((result2 <= 0) ? (flag ? MachineDeath.PowerButton : MachineDeath.Ambiguous) : MachineDeath.Ambiguous));
					}
				}
				else if (sysRec.Id == 6008)
				{
					machineDeath2 = MachineDeath.Ambiguous;
				}
			}
			else if (sysRec.Id == 1001)
			{
				machineDeath2 = MachineDeath.BlueScreen;
			}
			if (machineDeath2 > machineDeath)
			{
				machineDeath = machineDeath2;
			}
		}
		if (!(machineDeath == MachineDeath.None && truncated))
		{
			return machineDeath;
		}
		return MachineDeath.Unknown;
	}

	internal static (long Code, string Driver) BugcheckAfter(IEnumerable<string> xmls, DateTime lastSeenUtc)
	{
		long num = 0L;
		long num2 = 0L;
		string text = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		foreach (string xml in xmls)
		{
			SysRec sysRec;
			try
			{
				sysRec = ParseSysRec(xml);
			}
			catch
			{
				continue;
			}
			if ((object)sysRec == null || sysRec.TimeUtc <= lastSeenUtc)
			{
				continue;
			}
			string provider = sysRec.Provider;
			long result2;
			if (!(provider == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BWa()))
			{
				if (!(provider == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BWL()))
				{
					continue;
				}
				if (sysRec.Id == 1001)
				{
					string text2 = sysRec.Named.GetValueOrDefault(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ByB(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()).Trim();
					if (text2.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dY(), StringComparison.OrdinalIgnoreCase))
					{
						string text3 = text2;
						text2 = text3.Substring(2, text3.Length - 2);
					}
					if (num2 == 0L && long.TryParse(text2, NumberStyles.HexNumber, CultureInfo.InvariantCulture, out var result))
					{
						num2 = (((result & 0xF0000000u) == 268435456) ? (result & 0xFFFFFFF) : result);
					}
				}
				else if (sysRec.Id == 1019 && text.Length == 0)
				{
					text = sysRec.Named.GetValueOrDefault(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bye(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()).Trim();
				}
			}
			else if (sysRec.Id == 41 && long.TryParse(sysRec.Named.GetValueOrDefault(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BWB(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs()), NumberStyles.Integer, CultureInfo.InvariantCulture, out result2) && result2 != 0L && num == 0L)
			{
				num = (((result2 & 0xF0000000u) == 268435456) ? (result2 & 0xFFFFFFF) : result2);
			}
		}
		return (Code: (num != 0L) ? num : num2, Driver: text);
	}

	public static void Initialize(string version)
	{
		try
		{
			_version = version;
			_startedUtc = DateTime.UtcNow;
			_phase = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.tH();
			ReadPrevious(version);
			Write(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.anE());
			_timer = new Timer(delegate
			{
				Tick();
			}, null, Heartbeat, Heartbeat);
		}
		catch
		{
		}
	}

	private static void Tick()
	{
		try
		{
			lock (Gate)
			{
				if (!_disarmed)
				{
					Write(_latchedState ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.anE());
				}
			}
		}
		catch
		{
		}
	}

	internal static (PreviousOutcome Outcome, string? Detail) JudgeMarkerText(string? text, string currentVersion, (string Path, PathType Type)? systemLog = null)
	{
		var (item, item2, _) = JudgeMarkerEvidence(text, currentVersion, systemLog);
		return (Outcome: item, Detail: item2);
	}

	internal static (PreviousOutcome Outcome, string? Detail, MachineDeath Machine) JudgeMarkerEvidence(string? text, string currentVersion, (string Path, PathType Type)? systemLog = null)
	{
		var (item, item2, item3, _, _) = JudgeMarkerEvidenceFull(text, currentVersion, systemLog);
		return (Outcome: item, Detail: item2, Machine: item3);
	}

	internal static (PreviousOutcome Outcome, string? Detail, MachineDeath Machine, long Bugcheck, string Driver) JudgeMarkerEvidenceFull(string? text, string currentVersion, (string Path, PathType Type)? systemLog = null)
	{
		PreviousOutcome previous = Previous;
		string previousDetail = PreviousDetail;
		MachineDeath previousMachineDeath = PreviousMachineDeath;
		long previousBugcheck = PreviousBugcheck;
		string previousSuspectedDriver = PreviousSuspectedDriver;
		int prevPid = _prevPid;
		DateTime? prevLastSeenUtc = _prevLastSeenUtc;
		try
		{
			ReadPreviousFrom(text, currentVersion, readCrashRecord: false, systemLog);
			return (Outcome: Previous, Detail: PreviousDetail, Machine: PreviousMachineDeath, Bugcheck: PreviousBugcheck, Driver: PreviousSuspectedDriver);
		}
		finally
		{
			Previous = previous;
			PreviousDetail = previousDetail;
			PreviousMachineDeath = previousMachineDeath;
			PreviousBugcheck = previousBugcheck;
			PreviousSuspectedDriver = previousSuspectedDriver;
			_prevPid = prevPid;
			_prevLastSeenUtc = prevLastSeenUtc;
		}
	}

	private static void ReadPrevious(string currentVersion)
	{
		string text = null;
		try
		{
			if (File.Exists(MarkerPath))
			{
				text = File.ReadAllText(MarkerPath).Trim();
			}
		}
		catch
		{
		}
		ReadPreviousFrom(text, currentVersion, readCrashRecord: true);
	}

	private static void ReadPreviousFrom(string? text, string currentVersion, bool readCrashRecord, (string Path, PathType Type)? systemLog = null)
	{
		PreviousMachineDeath = MachineDeath.Unknown;
		PreviousBugcheck = 0L;
		PreviousSuspectedDriver = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		if (string.IsNullOrWhiteSpace(text))
		{
			Previous = PreviousOutcome.Clean;
			PreviousDetail = null;
			return;
		}
		string[] array = text.Split('|');
		if (array.Length < 4)
		{
			Previous = PreviousOutcome.Unknown;
			PreviousDetail = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ELD();
			LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ELd() + PreviousDetail);
			return;
		}
		string text2 = array[0];
		string text3 = ((array.Length > 1) ? array[1] : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oj());
		string text4 = ((array.Length > 2) ? array[2] : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oj());
		DateTime? dateTime = ParseUtc((array.Length > 3) ? array[3] : null);
		DateTime? dateTime2 = ParseUtc((array.Length > 4) ? array[4] : null) ?? dateTime;
		string value = ((dateTime.HasValue && dateTime2.HasValue && dateTime2 >= dateTime) ? Humanize(dateTime2.Value - dateTime.Value) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oj());
		string value2 = (dateTime2.HasValue ? Humanize(DateTime.UtcNow - dateTime2.Value) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oj());
		string text5 = ((array.Length > 5 && array[5].Length > 0) ? array[5] : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		string value3 = ((text5.Length > 0) ? (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ELe() + text5 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ayj()) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ELE());
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(32, 5);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bZB());
		defaultInterpolatedStringHandler.AppendFormatted(text3);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ELF());
		defaultInterpolatedStringHandler.AppendFormatted(text4);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ELf());
		defaultInterpolatedStringHandler.AppendFormatted(value);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ELG());
		defaultInterpolatedStringHandler.AppendFormatted(value2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ELg());
		defaultInterpolatedStringHandler.AppendFormatted(value3);
		string text6 = defaultInterpolatedStringHandler.ToStringAndClear();
		_prevPid = (int.TryParse(text3, out var result) ? result : 0);
		_prevLastSeenUtc = dateTime2;
		DateTime? notedAtUtc = ParseUtc((array.Length > 7) ? array[7] : null);
		if (text2 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aNZ() && !ShutdownClaimHolds(notedAtUtc, dateTime2))
		{
			text2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.anE();
		}
		if (!(text2 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aNZ()))
		{
			if (text2 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.pu())
			{
				Previous = PreviousOutcome.IntentionalRestart;
				PreviousDetail = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ELH() + text6 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ELi();
				LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ELd() + PreviousDetail + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ELI());
				return;
			}
			if (!string.IsNullOrEmpty(text4) && text4 != _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oj() && text4 != currentVersion)
			{
				Previous = PreviousOutcome.Upgraded;
				PreviousDetail = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ELH() + text6 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ELJ() + currentVersion;
				LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ELd() + PreviousDetail + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ELI());
				return;
			}
			string text7 = ((array.Length > 6) ? array[6] : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			string text8 = ExeStamp();
			if (text7.Length > 0 && text8.Length > 0 && text7 != text8)
			{
				Previous = PreviousOutcome.Upgraded;
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(48, 2);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ELH());
				defaultInterpolatedStringHandler.AppendFormatted(text6);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ELj());
				defaultInterpolatedStringHandler.AppendFormatted(currentVersion);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
				PreviousDetail = defaultInterpolatedStringHandler.ToStringAndClear() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ELK();
				LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ELd() + PreviousDetail + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ELI());
				return;
			}
			Previous = PreviousOutcome.Died;
			string text9 = (readCrashRecord ? ReadWindowsCrashRecord() : null);
			string text10 = (readCrashRecord ? ReadDotnetCrashRecord() : null);
			MachineDeath death = MachineDeath.Unknown;
			(long, string) bug = (0L, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			object obj;
			if (!readCrashRecord)
			{
				if (systemLog.HasValue)
				{
					(string, PathType) valueOrDefault = systemLog.GetValueOrDefault();
					obj = ReadSystemCrashRecord(out death, out bug, valueOrDefault.Item1, valueOrDefault.Item2);
				}
				else
				{
					obj = null;
				}
			}
			else
			{
				obj = ReadSystemCrashRecord(out death, out bug, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uW());
			}
			string text11 = (string)obj;
			PreviousMachineDeath = death;
			PreviousBugcheck = bug.Item1;
			PreviousSuspectedDriver = bug.Item2;
			PreviousDetail = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ELH() + text6 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ELk() + ((text9 != null) ? (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ELl() + text9) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ELL()) + ((text10 != null) ? (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ELM() + text10) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()) + ((text11 != null) ? (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.asa() + text11) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ELd() + PreviousDetail);
		}
		else
		{
			Previous = PreviousOutcome.WindowsShutdown;
			PreviousDetail = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ELH() + text6 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ELh();
			LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ELd() + PreviousDetail + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ELI());
		}
	}

	internal static bool ShutdownClaimHolds(DateTime? notedAtUtc, DateTime? lastSeenUtc)
	{
		if (notedAtUtc.HasValue)
		{
			DateTime valueOrDefault = notedAtUtc.GetValueOrDefault();
			if (lastSeenUtc.HasValue)
			{
				return lastSeenUtc.GetValueOrDefault() - valueOrDefault <= ShutdownGrace;
			}
		}
		return true;
	}

	private static DateTime? ParseUtc(string? iso)
	{
		if (string.IsNullOrWhiteSpace(iso) || !DateTime.TryParse(iso, null, DateTimeStyles.RoundtripKind, out var result))
		{
			return null;
		}
		return result;
	}

	private static string Humanize(TimeSpan span)
	{
		if (span.TotalSeconds < 0.0)
		{
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oj();
		}
		if (span.TotalHours >= 1.0)
		{
			return span.TotalHours.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ui(), CultureInfo.InvariantCulture) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bT();
		}
		if (span.TotalMinutes >= 1.0)
		{
			return span.TotalMinutes.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ui(), CultureInfo.InvariantCulture) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bu();
		}
		return span.TotalSeconds.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs(), CultureInfo.InvariantCulture) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bV();
	}

	public static void NoteWindowsShutdown(string version)
	{
		try
		{
			_version = version;
			_latchedState = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aNZ();
			_shutdownNotedUtc = DateTime.UtcNow;
			Write(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aNZ());
		}
		catch
		{
		}
	}

	public static void NoteIntentionalRestart(string version)
	{
		try
		{
			_version = version;
			_latchedState = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.pu();
			Write(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.pu());
		}
		catch
		{
		}
	}

	public static void Disarm()
	{
		try
		{
			try
			{
				_timer?.Dispose();
			}
			catch
			{
			}
			_timer = null;
			lock (Gate)
			{
				_disarmed = true;
				if (File.Exists(MarkerPath))
				{
					File.Delete(MarkerPath);
				}
			}
		}
		catch
		{
		}
	}

	internal static string ExeStamp()
	{
		try
		{
			string processPath = Environment.ProcessPath;
			return (string.IsNullOrEmpty(processPath) || !File.Exists(processPath)) ? string.Empty : File.GetLastWriteTimeUtc(processPath).Ticks.ToString(CultureInfo.InvariantCulture);
		}
		catch
		{
			return string.Empty;
		}
	}

	internal static string MarkerLine(string state, int pid, string version, DateTime startedUtc, DateTime lastSeenUtc, string phase, string exeStamp, DateTime? shutdownNotedUtc)
	{
		string text = ((!shutdownNotedUtc.HasValue) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX() : Iso(shutdownNotedUtc.GetValueOrDefault()));
		string value = text;
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(7, 8);
		defaultInterpolatedStringHandler.AppendFormatted(state);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kc());
		defaultInterpolatedStringHandler.AppendFormatted(pid.ToString(CultureInfo.InvariantCulture));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kc());
		defaultInterpolatedStringHandler.AppendFormatted(version);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kc());
		defaultInterpolatedStringHandler.AppendFormatted(Iso(startedUtc));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kc());
		defaultInterpolatedStringHandler.AppendFormatted(Iso(lastSeenUtc));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kc());
		defaultInterpolatedStringHandler.AppendFormatted(phase);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kc());
		defaultInterpolatedStringHandler.AppendFormatted(exeStamp);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kc());
		defaultInterpolatedStringHandler.AppendFormatted(value);
		return defaultInterpolatedStringHandler.ToStringAndClear();
		static string Iso(DateTime t)
		{
			return t.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aNy(), CultureInfo.InvariantCulture);
		}
	}

	private static void Write(string state)
	{
		lock (Gate)
		{
			Directory.CreateDirectory(LogService.LogDirectory);
			string text = MarkerPath + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.iU();
			using (FileStream fileStream = new FileStream(text, FileMode.Create, FileAccess.Write, FileShare.None))
			{
				using StreamWriter streamWriter = new StreamWriter(fileStream);
				streamWriter.Write(MarkerLine(state, Environment.ProcessId, _version, _startedUtc, DateTime.UtcNow, _phase, ExeStamp(), _shutdownNotedUtc));
				streamWriter.Flush();
				fileStream.Flush(flushToDisk: true);
			}
			File.Move(text, MarkerPath, overwrite: true);
		}
	}
}
