using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Threading;

namespace ONYX.Rgb;

public sealed class RgbDiagnosticJournal : IDisposable
{
	private sealed record Entry(long Seq, string Utc, long AgeMs, string Text);

	private sealed record EvidenceEntry(Entry Event, string Category);

	private sealed record FailureEntry(Entry First, Entry Latest, string Category, long Count);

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
			string build = (assembly.GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion ?? assembly.GetName().Version?.ToString() ?? "unknown") + " mvid=" + assembly.ManifestModule.ModuleVersionId;
			Current = new RgbDiagnosticJournal(directory, role, build);
			AppDomain.CurrentDomain.ProcessExit += (object? _, EventArgs _) =>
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
		_session = Clean(session ?? Guid.NewGuid().ToString("N"));
		_utc = utc ?? ((Func<DateTime>)(() => DateTime.UtcNow));
		Record("rgb: diagnostic session started; hardware writes and physical LED output are distinct");
		if (!manual)
		{
			_timer = new Timer((object? _) =>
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
			if (!_disposed && (!_states.TryGetValue(key, out Entry value2) || !(value2.Text == value)))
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
			throw new ArgumentException("Invalid diagnostic state scope.");
		}
		Dictionary<string, string> next = new Dictionary<string, string>(StringComparer.Ordinal);
		foreach (KeyValuePair<string, string> value2 in values)
		{
			if (!value2.Key.StartsWith(prefix, StringComparison.Ordinal) || value2.Key.Length > 96)
			{
				throw new ArgumentException("Diagnostic state key is outside its scope.");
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
				if (!_states.TryGetValue(item.Key, out Entry value) || !(value.Text == item.Value))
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
			throw new ArgumentException("Diagnostic status exceeds its bound.");
		}
		Dictionary<string, string> next = new Dictionary<string, string>(StringComparer.Ordinal);
		foreach (KeyValuePair<string, string> value2 in values)
		{
			if (!Owned(value2.Key) || value2.Key.Length > 96)
			{
				throw new ArgumentException("Diagnostic status key is outside its scope.");
			}
			next[value2.Key] = Clean(value2.Value);
		}
		string utc = _utc().ToUniversalTime().ToString("O", CultureInfo.InvariantCulture);
		long ageMs = (long)Stopwatch.GetElapsedTime(_start).TotalMilliseconds;
		lock (_gate)
		{
			if (_disposed)
			{
				return;
			}
			string[] array = _states.Keys.Where((string key2) => Owned(key2) && !next.ContainsKey(key2)).ToArray();
			foreach (string key in array)
			{
				_states.Remove(key);
				_sequence++;
			}
			foreach (KeyValuePair<string, string> item in next)
			{
				if (!_states.TryGetValue(item.Key, out Entry value) || !(value.Text == item.Value))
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
			bool flag;
			switch (text)
			{
			case "status":
			case "transports":
			case "ram_gate":
			case "status_capture":
				flag = true;
				break;
			default:
				flag = false;
				break;
			}
			if (!flag && !text.StartsWith("device_", StringComparison.Ordinal))
			{
				return text.StartsWith("group_", StringComparison.Ordinal);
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
				int num = 1024 - " [truncated]".Length;
				if (num > 0 && char.IsHighSurrogate(value[num - 1]) && char.IsLowSurrogate(value[num]))
				{
					num--;
				}
				value = value.Substring(0, num) + " [truncated]";
				_evidenceTruncated++;
			}
			Entry entry = NewEntry(value);
			if (failure)
			{
				if (_failures.TryGetValue(key, out FailureEntry value2))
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
		int num = (key.StartsWith("support/", StringComparison.Ordinal) ? key.IndexOf(':', 8) : (-1));
		return ((num > 8 && num <= 40) ? key.Substring(0, num + 1) : "") + "sha256:" + Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(key)));
	}

	private static string EvidenceCategory(string key)
	{
		if (!key.StartsWith("support/", StringComparison.Ordinal))
		{
			return "other";
		}
		int num = key.IndexOf(':', "support/".Length);
		if (num < 0 || num > "support/".Length + 32)
		{
			return "other";
		}
		int length = "support/".Length;
		string text = key.Substring(length, num - length);
		bool flag;
		switch (text)
		{
		case "platform":
		case "topology":
		case "protocol":
		case "discovery":
		case "lifecycle":
		case "ram_eligibility":
		case "address_scan":
		case "controller_identity":
		case "config":
		case "hid_descriptor":
		case "scene":
		case "performance":
		case "runtime":
			flag = true;
			break;
		default:
			flag = false;
			break;
		}
		if (!flag)
		{
			return "other";
		}
		return text;
	}

	private Entry NewEntry(string text)
	{
		return new Entry(++_sequence, _utc().ToUniversalTime().ToString("O", CultureInfo.InvariantCulture), (long)Stopwatch.GetElapsedTime(_start).TotalMilliseconds, Clean(text));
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
			return text.Substring(0, 1024) + " [truncated]";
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
				array4 = _states.OrderBy((KeyValuePair<string, Entry> x) => x.Key, StringComparer.Ordinal).ToArray();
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
				string text = Path.Combine(_directory, "rgb-diagnostics.jsonl");
				string text2 = text + ".tmp";
				using (FileStream fileStream = new FileStream(text2, FileMode.Create, FileAccess.Write, FileShare.Read))
				{
					WriteJson(fileStream, (Utf8JsonWriter w) =>
					{
						w.WriteString("kind", "manifest");
						w.WriteNumber("schema", 1);
						w.WriteString("role", _role);
						w.WriteString("session", _session);
						w.WriteString("build", _build);
						w.WriteNumber("sequence", seq);
						w.WriteString("captured_utc", _utc().ToUniversalTime().ToString("O", CultureInfo.InvariantCulture));
						w.WriteNumber("once_omitted", onceOmitted);
						w.WriteNumber("states_omitted", stateOmitted);
						w.WriteNumber("evidence_omitted", evidenceOmitted);
						w.WriteNumber("evidence_truncated", evidenceTruncated);
						w.WriteNumber("failures_omitted", failureOmitted);
						w.WriteNumber("deferred_routine_omitted", deferredRoutineOmitted);
						w.WriteNumber("deferred_failure_admissions_omitted", deferredFailureAdmissionsOmitted);
						w.WriteNumber("deferred_failure_observations_coalesced", deferredFailureObservationsCoalesced);
						w.WriteNumber("recent_evicted", recentEvicted);
						w.WriteNumber("write_failures", _writeFailures);
						w.WriteString("last_write_failure_type", _lastWriteFailureType);
						w.WriteNumber("last_write_failure_hresult", _lastWriteFailureHResult);
						w.WriteString("coverage", "first + bounded once + latest states + critical evidence + first/latest failures + recent; up to 2s flush delay; no physical-output verification");
					});
					Entry[] array7 = array;
					foreach (Entry e in array7)
					{
						WriteEntry(fileStream, "first", null, e);
					}
					array7 = array2;
					foreach (Entry e2 in array7)
					{
						WriteEntry(fileStream, "once", null, e2);
					}
					KeyValuePair<string, Entry>[] array8 = array4;
					for (int num = 0; num < array8.Length; num++)
					{
						KeyValuePair<string, Entry> keyValuePair = array8[num];
						WriteEntry(fileStream, "state", keyValuePair.Key, keyValuePair.Value);
					}
					EvidenceEntry[] array9 = array5;
					foreach (EvidenceEntry evidenceEntry in array9)
					{
						WriteEntry(fileStream, "evidence", null, evidenceEntry.Event, evidenceEntry.Category);
					}
					FailureEntry[] array10 = array6;
					foreach (FailureEntry failureEntry in array10)
					{
						WriteEntry(fileStream, "first_failure", null, failureEntry.First, failureEntry.Category, failureEntry.Count, failureEntry.First.Seq);
						WriteEntry(fileStream, "latest_failure", null, failureEntry.Latest, failureEntry.Category, failureEntry.Count, failureEntry.First.Seq);
					}
					array7 = array3;
					foreach (Entry e3 in array7)
					{
						WriteEntry(fileStream, "recent", null, e3);
					}
					fileStream.Flush();
				}
				if (!_rotated)
				{
					if (File.Exists(text))
					{
						File.Move(text, text + ".previous", overwrite: true);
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
		WriteJson(stream, (Utf8JsonWriter w) =>
		{
			w.WriteString("kind", kind);
			if (key != null)
			{
				w.WriteString("key", key);
			}
			if (category != null)
			{
				w.WriteString("category", category);
			}
			if (count.HasValue)
			{
				w.WriteNumber("occurrences", count.Value);
			}
			if (count.HasValue)
			{
				w.WriteString("occurrences_scope", "retained_observations");
			}
			if (firstSeq.HasValue)
			{
				w.WriteNumber("first_seq", firstSeq.Value);
			}
			w.WriteNumber("seq", e.Seq);
			w.WriteString("utc", e.Utc);
			w.WriteNumber("age_ms", e.AgeMs);
			w.WriteString("text", e.Text);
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
