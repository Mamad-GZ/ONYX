using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Threading;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.Rgb;

public sealed class RgbDiagnosticJournal : IDisposable
{
	private sealed record Entry(long Seq, string Utc, long AgeMs, string Text)
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.etG());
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
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.etg());
			builder.Append(Seq.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.etH());
			builder.Append((object?)Utc);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cp());
			builder.Append(AgeMs.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eoW());
			builder.Append((object?)Text);
			return true;
		}
	}

	private sealed record EvidenceEntry(Entry Event, string Category)
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eth());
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
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.etI());
			builder.Append(Event);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eti());
			builder.Append((object?)Category);
			return true;
		}
	}

	private sealed record FailureEntry(Entry First, Entry Latest, string Category, long Count)
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.etJ());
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
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.etj());
			builder.Append(First);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.etK());
			builder.Append(Latest);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eti());
			builder.Append((object?)Category);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kO());
			builder.Append(Count.ToString());
			return true;
		}
	}

	public const string FileName = "rgb-diagnostics.jsonl";

	public const int MaxLineChars = 1024;

	public const int FirstLimit = 96;

	public const int OnceLimit = 192;

	public const int RecentLimit = 256;

	public const int StateLimit = 64;

	public const int EvidenceLimit = 256;

	public const int EvidenceMaxLineChars = 1024;

	public const int FailureLimit = 64;

	public const int MaxPrivateKeyChars = 256;

	public const long MaxExportBytes = 8388608L;

	private readonly object _gate = new object();

	private readonly object _disk = new object();

	private readonly string _directory;

	private readonly string _role;

	private readonly string _build;

	private readonly string _session;

	private readonly Func<DateTime> _utc;

	private readonly List<Entry> _first = new List<Entry>();

	private readonly Dictionary<string, Entry> _once = new Dictionary<string, Entry>(StringComparer.Ordinal);

	private readonly Dictionary<string, Entry> _states = new Dictionary<string, Entry>(StringComparer.Ordinal);

	private readonly Dictionary<string, EvidenceEntry> _evidence = new Dictionary<string, EvidenceEntry>(StringComparer.Ordinal);

	private readonly Dictionary<string, FailureEntry> _failures = new Dictionary<string, FailureEntry>(StringComparer.Ordinal);

	private readonly Queue<Entry> _recent = new Queue<Entry>();

	private readonly Timer? _timer;

	private readonly long _start = Stopwatch.GetTimestamp();

	private long _sequence;

	private long _written = -1L;

	private long _onceOmitted;

	private long _stateOmitted;

	private long _writeFailures;

	private long _recentEvicted;

	private long _evidenceOmitted;

	private long _evidenceTruncated;

	private long _failureOmitted;

	private long _deferredRoutineOmitted;

	private long _deferredFailureAdmissionsOmitted;

	private long _deferredFailureObservationsCoalesced;

	private string? _lastWriteFailureType;

	private int _lastWriteFailureHResult;

	private bool _rotated;

	private bool _disposed;

	public static RgbDiagnosticJournal? Current { get; private set; }

	internal (string? Type, int HResult) LastWriteFailure
	{
		get
		{
			lock (_disk)
			{
				return (Type: _lastWriteFailureType, HResult: _lastWriteFailureHResult);
			}
		}
	}

	public static void Start(string directory, string role)
	{
		if (Current != null || RgbHardwareGuard.SelftestRunning)
		{
			return;
		}
		try
		{
			Assembly assembly = typeof(RgbDiagnosticJournal).Assembly;
			string build = (assembly.GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion ?? assembly.GetName().Version?.ToString() ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CP()) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.iI() + assembly.ManifestModule.ModuleVersionId;
			Current = new RgbDiagnosticJournal(directory, role, build);
			AppDomain.CurrentDomain.ProcessExit += delegate
			{
				Current?.Dispose();
			};
		}
		catch
		{
		}
	}

	public RgbDiagnosticJournal(string directory, string role, string build, bool manual = false, Func<DateTime>? utc = null, string? session = null)
	{
		_directory = directory;
		_role = Clean(role);
		_build = Clean(build);
		_session = Clean(session ?? Guid.NewGuid().ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Co()));
		_utc = utc ?? ((Func<DateTime>)(() => DateTime.UtcNow));
		Record(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ii());
		if (!manual)
		{
			_timer = new Timer(delegate
			{
				Flush();
			}, null, 2000, 2000);
		}
	}

	public void Record(string text, string? onceKey = null)
	{
		if (onceKey != null)
		{
			onceKey = PrivateKey(onceKey);
		}
		lock (_gate)
		{
			if (_disposed)
			{
				return;
			}
			Entry entry = NewEntry(text);
			if (_first.Count < 96)
			{
				_first.Add(entry);
			}
			if (onceKey != null)
			{
				if (_once.ContainsKey(onceKey) || _once.Count < 192)
				{
					_once[onceKey] = entry;
				}
				else
				{
					_onceOmitted++;
				}
			}
			Enqueue(entry);
		}
	}

	public void State(string key, string value)
	{
		key = ((key.Length > 96) ? key.Substring(0, 96) : key);
		value = Clean(value);
		lock (_gate)
		{
			if (!_disposed && (!_states.TryGetValue(key, out var value2) || !(value2.Text == value)))
			{
				if (!_states.ContainsKey(key) && _states.Count >= 64)
				{
					_stateOmitted++;
					_sequence++;
				}
				else
				{
					Entry entry = NewEntry(value);
					_states[key] = entry;
					Enqueue(entry);
				}
			}
		}
	}

	public void ReplaceStateScope(string prefix, IReadOnlyList<KeyValuePair<string, string>> values)
	{
		if (string.IsNullOrEmpty(prefix) || prefix.Length > 32 || values.Count > 64)
		{
			throw new ArgumentException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.iJ());
		}
		Dictionary<string, string> next = new Dictionary<string, string>(StringComparer.Ordinal);
		foreach (KeyValuePair<string, string> value2 in values)
		{
			if (!value2.Key.StartsWith(prefix, StringComparison.Ordinal) || value2.Key.Length > 96)
			{
				throw new ArgumentException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ij());
			}
			next[value2.Key] = Clean(value2.Value);
		}
		lock (_gate)
		{
			if (_disposed)
			{
				return;
			}
			string[] array = _states.Keys.Where((string text) => text.StartsWith(prefix, StringComparison.Ordinal) && !next.ContainsKey(text)).ToArray();
			foreach (string key in array)
			{
				_states.Remove(key);
				_sequence++;
			}
			foreach (KeyValuePair<string, string> item in next)
			{
				if (!_states.TryGetValue(item.Key, out var value) || !(value.Text == item.Value))
				{
					if (!_states.ContainsKey(item.Key) && _states.Count >= 64)
					{
						_stateOmitted++;
						_sequence++;
					}
					else
					{
						Entry entry = NewEntry(item.Value);
						_states[item.Key] = entry;
						Enqueue(entry);
					}
				}
			}
		}
	}

	public void RemoveState(string key)
	{
		lock (_gate)
		{
			if (!_disposed && _states.Remove(key))
			{
				_sequence++;
			}
		}
	}

	internal void ReplaceStatusSnapshot(IReadOnlyList<KeyValuePair<string, string>> values)
	{
		if (values.Count > 64)
		{
			throw new ArgumentException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.iK());
		}
		Dictionary<string, string> next = new Dictionary<string, string>(StringComparer.Ordinal);
		foreach (KeyValuePair<string, string> value2 in values)
		{
			if (!Owned(value2.Key) || value2.Key.Length > 96)
			{
				throw new ArgumentException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ik());
			}
			next[value2.Key] = Clean(value2.Value);
		}
		string utc = _utc().ToUniversalTime().ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.iL(), CultureInfo.InvariantCulture);
		long ageMs = (long)Stopwatch.GetElapsedTime(_start).TotalMilliseconds;
		lock (_gate)
		{
			if (_disposed)
			{
				return;
			}
			string[] array = _states.Keys.Where((string key2) => Owned(key2) && !next.ContainsKey(key2)).ToArray();
			foreach (string key3 in array)
			{
				_states.Remove(key3);
				_sequence++;
			}
			foreach (KeyValuePair<string, string> item in next)
			{
				if (!_states.TryGetValue(item.Key, out var value) || !(value.Text == item.Value))
				{
					if (!_states.ContainsKey(item.Key) && _states.Count >= 64)
					{
						_stateOmitted++;
						_sequence++;
					}
					else
					{
						Entry entry = new Entry(++_sequence, utc, ageMs, item.Value);
						_states[item.Key] = entry;
						Enqueue(entry);
					}
				}
			}
		}
		static bool Owned(string text)
		{
			if (!(text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.iy()) && !(text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.iZ()) && !(text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.iz()) && !(text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JA()) && 0 == 0 && !text.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ja(), StringComparison.Ordinal))
			{
				return text.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JB(), StringComparison.Ordinal);
			}
			return true;
		}
	}

	internal void DeferredCoverage(long routineOmitted, long failureAdmissionsOmitted, long failureObservationsCoalesced)
	{
		if (routineOmitted == 0L && failureAdmissionsOmitted == 0L && failureObservationsCoalesced == 0L)
		{
			return;
		}
		lock (_gate)
		{
			if (!_disposed)
			{
				_deferredRoutineOmitted = Add(_deferredRoutineOmitted, routineOmitted);
				_deferredFailureAdmissionsOmitted = Add(_deferredFailureAdmissionsOmitted, failureAdmissionsOmitted);
				_deferredFailureObservationsCoalesced = Add(_deferredFailureObservationsCoalesced, failureObservationsCoalesced);
				_sequence++;
			}
		}
		static long Add(long current, long count)
		{
			if (count > 0)
			{
				if (count <= long.MaxValue - current)
				{
					return current + count;
				}
				return long.MaxValue;
			}
			return current;
		}
	}

	public void Evidence(string key, string value, bool failure = false)
	{
		string category = EvidenceCategory(key);
		key = PrivateKey(key);
		lock (_gate)
		{
			if (_disposed)
			{
				return;
			}
			if (value.Length > 1024)
			{
				int num = 1024 - _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.il().Length;
				if (num > 0 && char.IsHighSurrogate(value[num - 1]) && char.IsLowSurrogate(value[num]))
				{
					num--;
				}
				value = value.Substring(0, num) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.il();
				_evidenceTruncated++;
			}
			Entry entry = NewEntry(value);
			if (failure)
			{
				if (_failures.TryGetValue(key, out var value2))
				{
					_failures[key] = value2 with
					{
						Latest = entry,
						Count = ((value2.Count == long.MaxValue) ? long.MaxValue : (value2.Count + 1))
					};
				}
				else if (_failures.Count < 64)
				{
					_failures[key] = new FailureEntry(entry, entry, category, 1L);
				}
				else
				{
					_failureOmitted++;
				}
			}
			if (!_evidence.ContainsKey(key) && _evidence.Count >= 256)
			{
				_evidenceOmitted++;
			}
			else
			{
				_evidence[key] = new EvidenceEntry(entry, category);
			}
		}
	}

	internal static string PrivateKey(string key)
	{
		if (key.Length <= 256)
		{
			return key;
		}
		int num = (key.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.iM(), StringComparison.Ordinal) ? key.IndexOf(':', 8) : (-1));
		return ((num > 8 && num <= 40) ? key.Substring(0, num + 1) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.im() + Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(key)));
	}

	private static string EvidenceCategory(string key)
	{
		if (!key.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.iM(), StringComparison.Ordinal))
		{
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cO();
		}
		int num = key.IndexOf(':', _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.iM().Length);
		if (num < 0 || num > _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.iM().Length + 32)
		{
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cO();
		}
		int length = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.iM().Length;
		string text = key.Substring(length, num - length);
		bool flag;
		if (text != null)
		{
			switch (text.Length)
			{
			case 8:
			{
				char c2 = text[1];
				if (c2 != 'l')
				{
					if (c2 != 'o')
					{
						if (c2 != 'r' || !(text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.iO()))
						{
							break;
						}
					}
					else if (!(text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.@in()))
					{
						break;
					}
				}
				else if (!(text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.iN()))
				{
					break;
				}
				goto IL_01be;
			}
			case 9:
			{
				char c = text[0];
				if (c != 'd')
				{
					if (c != 'l' || !(text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.@is()))
					{
						break;
					}
				}
				else if (!(text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.iT()))
				{
					break;
				}
				goto IL_01be;
			}
			case 15:
				if (!(text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.io()))
				{
					break;
				}
				goto IL_01be;
			case 12:
				if (!(text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.iP()))
				{
					break;
				}
				goto IL_01be;
			case 19:
				if (!(text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ip()))
				{
					break;
				}
				goto IL_01be;
			case 6:
				if (!(text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.iQ()))
				{
					break;
				}
				goto IL_01be;
			case 14:
				if (!(text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.iq()))
				{
					break;
				}
				goto IL_01be;
			case 5:
				if (!(text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.iR()))
				{
					break;
				}
				goto IL_01be;
			case 11:
				if (!(text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ir()))
				{
					break;
				}
				goto IL_01be;
			case 7:
				{
					if (!(text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.iS()))
					{
						break;
					}
					goto IL_01be;
				}
				IL_01be:
				flag = true;
				goto IL_01c4;
			}
		}
		flag = false;
		goto IL_01c4;
		IL_01c4:
		if (!flag)
		{
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cO();
		}
		return text;
	}

	private Entry NewEntry(string text)
	{
		return new Entry(++_sequence, _utc().ToUniversalTime().ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.iL(), CultureInfo.InvariantCulture), (long)Stopwatch.GetElapsedTime(_start).TotalMilliseconds, Clean(text));
	}

	private void Enqueue(Entry e)
	{
		if (_recent.Count == 256)
		{
			_recent.Dequeue();
			_recentEvicted++;
		}
		_recent.Enqueue(e);
	}

	internal static string Clean(string text)
	{
		if (text.Length > 1024)
		{
			return text.Substring(0, 1024) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.il();
		}
		return text;
	}

	public void Flush()
	{
		lock (_disk)
		{
			long seq;
			Entry[] array;
			Entry[] array2;
			Entry[] array3;
			KeyValuePair<string, Entry>[] array4;
			long onceOmitted;
			long stateOmitted;
			long recentEvicted;
			EvidenceEntry[] array5;
			long evidenceOmitted;
			long evidenceTruncated;
			FailureEntry[] array6;
			long failureOmitted;
			long deferredRoutineOmitted;
			long deferredFailureAdmissionsOmitted;
			long deferredFailureObservationsCoalesced;
			lock (_gate)
			{
				if (_written == _sequence)
				{
					return;
				}
				seq = _sequence;
				array = _first.ToArray();
				array2 = _once.Values.OrderBy((Entry x) => x.Seq).ToArray();
				array3 = _recent.ToArray();
				array4 = _states.OrderBy<KeyValuePair<string, Entry>, string>((KeyValuePair<string, Entry> x) => x.Key, StringComparer.Ordinal).ToArray();
				onceOmitted = _onceOmitted;
				stateOmitted = _stateOmitted;
				recentEvicted = _recentEvicted;
				array5 = _evidence.Values.OrderBy((EvidenceEntry x) => x.Event.Seq).ToArray();
				evidenceOmitted = _evidenceOmitted;
				evidenceTruncated = _evidenceTruncated;
				array6 = _failures.Values.OrderBy((FailureEntry x) => x.First.Seq).ToArray();
				failureOmitted = _failureOmitted;
				deferredRoutineOmitted = _deferredRoutineOmitted;
				deferredFailureAdmissionsOmitted = _deferredFailureAdmissionsOmitted;
				deferredFailureObservationsCoalesced = _deferredFailureObservationsCoalesced;
			}
			try
			{
				Directory.CreateDirectory(_directory);
				string text = Path.Combine(_directory, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.it());
				string text2 = text + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.iU();
				using (FileStream fileStream = new FileStream(text2, FileMode.Create, FileAccess.Write, FileShare.Read))
				{
					WriteJson(fileStream, delegate(Utf8JsonWriter w)
					{
						w.WriteString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CXq(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EiP());
						w.WriteNumber(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dM(), 1);
						w.WriteString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bDS(), _role);
						w.WriteString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aKF(), _session);
						w.WriteString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eip(), _build);
						w.WriteNumber(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.etk(), seq);
						w.WriteString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EiQ(), _utc().ToUniversalTime().ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.iL(), CultureInfo.InvariantCulture));
						w.WriteNumber(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EJL(), onceOmitted);
						w.WriteNumber(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EJl(), stateOmitted);
						w.WriteNumber(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EJN(), evidenceOmitted);
						w.WriteNumber(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EJn(), evidenceTruncated);
						w.WriteNumber(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EJO(), failureOmitted);
						w.WriteNumber(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EJo(), deferredRoutineOmitted);
						w.WriteNumber(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EJP(), deferredFailureAdmissionsOmitted);
						w.WriteNumber(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EJp(), deferredFailureObservationsCoalesced);
						w.WriteNumber(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EJM(), recentEvicted);
						w.WriteNumber(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EJm(), _writeFailures);
						w.WriteString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.etL(), _lastWriteFailureType);
						w.WriteNumber(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.etl(), _lastWriteFailureHResult);
						w.WriteString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EiK(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.etM());
					});
					Entry[] array7 = array;
					foreach (Entry e in array7)
					{
						WriteEntry(fileStream, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.iu(), null, e);
					}
					array7 = array2;
					foreach (Entry e2 in array7)
					{
						WriteEntry(fileStream, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.iV(), null, e2);
					}
					KeyValuePair<string, Entry>[] array8 = array4;
					for (int j = 0; j < array8.Length; j++)
					{
						KeyValuePair<string, Entry> keyValuePair = array8[j];
						WriteEntry(fileStream, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.iv(), keyValuePair.Key, keyValuePair.Value);
					}
					EvidenceEntry[] array9 = array5;
					foreach (EvidenceEntry evidenceEntry in array9)
					{
						WriteEntry(fileStream, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.iW(), null, evidenceEntry.Event, evidenceEntry.Category);
					}
					FailureEntry[] array10 = array6;
					foreach (FailureEntry failureEntry in array10)
					{
						WriteEntry(fileStream, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.iw(), null, failureEntry.First, failureEntry.Category, failureEntry.Count, failureEntry.First.Seq);
						WriteEntry(fileStream, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.iX(), null, failureEntry.Latest, failureEntry.Category, failureEntry.Count, failureEntry.First.Seq);
					}
					array7 = array3;
					foreach (Entry e3 in array7)
					{
						WriteEntry(fileStream, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ix(), null, e3);
					}
					fileStream.Flush();
				}
				if (!_rotated)
				{
					if (File.Exists(text))
					{
						File.Move(text, text + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.iY(), overwrite: true);
					}
					_rotated = true;
				}
				File.Move(text2, text, overwrite: true);
				lock (_gate)
				{
					_written = seq;
				}
			}
			catch (Exception ex)
			{
				_writeFailures++;
				_lastWriteFailureType = ex.GetType().Name;
				_lastWriteFailureHResult = ex.HResult;
			}
		}
	}

	private static void WriteEntry(Stream stream, string kind, string? key, Entry e, string? category = null, long? count = null, long? firstSeq = null)
	{
		string key2 = key;
		string category2 = category;
		WriteJson(stream, delegate(Utf8JsonWriter w)
		{
			w.WriteString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CXq(), kind);
			if (key2 != null)
			{
				w.WriteString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aKU(), key2);
			}
			if (category2 != null)
			{
				w.WriteString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eiq(), category2);
			}
			if (count.HasValue)
			{
				w.WriteNumber(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EiR(), count.Value);
			}
			if (count.HasValue)
			{
				w.WriteString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.etm(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.etN());
			}
			if (firstSeq.HasValue)
			{
				w.WriteNumber(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.etn(), firstSeq.Value);
			}
			w.WriteNumber(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EkG(), e.Seq);
			w.WriteString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.etO(), e.Utc);
			w.WriteNumber(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eto(), e.AgeMs);
			w.WriteString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cEs(), e.Text);
		});
	}

	private static void WriteJson(Stream stream, Action<Utf8JsonWriter> body)
	{
		using (Utf8JsonWriter utf8JsonWriter = new Utf8JsonWriter(stream))
		{
			utf8JsonWriter.WriteStartObject();
			body(utf8JsonWriter);
			utf8JsonWriter.WriteEndObject();
			utf8JsonWriter.Flush();
		}
		stream.WriteByte(10);
	}

	public void Dispose()
	{
		_timer?.Dispose();
		lock (_gate)
		{
			if (_disposed)
			{
				return;
			}
			_disposed = true;
		}
		Flush();
	}
}
