using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using ONYX.Rgb;

namespace ONYX.NetworkHelper.Lighting.Host;

public sealed class RgbCrashBreaker : IRgbCrashBreaker
{
	public const string Folder = "rgb";

	public const string FileRel = "rgb\\breaker.json";

	public const string RecoveryFileRel = "rgb\\breaker-recovery.json";

	public const long WindowMs = 600000L;

	public const long TripMs = 86400000L;

	public const int UncleanToTrip = 2;

	public const int MaxUnclean = 8;

	public const int MaxFileChars = 4096;

	private static readonly string[] Keys = new string[5] { "v", "io_active", "unclean", "tripped_until", "stop_incomplete" };

	private readonly IRgbFileOps _files;

	private readonly IRgbClock _clock;

	private readonly bool _persistent;

	private readonly object _gate = new object();

	private bool _ioActive;

	private bool _stopIncomplete;

	private bool _stopReported;

	private bool _stopBegun;

	private long _trippedUntil;

	private List<long> _unclean = new List<long>();

	private long _recoveryUsedUntil;

	private bool _recoveryActive;

	private bool _recoveryInvalid;

	private bool _ioArmNeedsVerification;

	public bool PreviousStopIncomplete { get; }

	public bool Tripped
	{
		get
		{
			lock (_gate)
			{
				return !_recoveryActive && NowUnixMs() < _trippedUntil;
			}
		}
	}

	public bool RecoveryAvailable
	{
		get
		{
			lock (_gate)
			{
				return _persistent && !_recoveryInvalid && !_stopReported && !_ioActive && !_recoveryActive && NowUnixMs() < _trippedUntil && NowUnixMs() >= _recoveryUsedUntil;
			}
		}
	}

	public RgbCrashBreaker(IRgbFileOps files, IRgbClock clock)
	{
		_files = files ?? throw new ArgumentNullException("files");
		_clock = clock ?? throw new ArgumentNullException("clock");
		try
		{
			_persistent = _files.EnsureSecureFolder("rgb");
		}
		catch
		{
			_persistent = false;
		}
		if (!_persistent)
		{
			RgbLog.Once("breaker-not-persistent", "crash breaker not persistent (state folder not secured)");
		}
		long now = NowUnixMs();
		bool flag = false;
		if (_persistent)
		{
			string text = null;
			try
			{
				text = _files.ReadText("rgb\\breaker.json");
			}
			catch
			{
			}
			if (text != null)
			{
				if (TryParse(text, out bool ioActive, out List<long> unclean, out long trippedUntil, out bool stopIncomplete))
				{
					flag = ioActive;
					PreviousStopIncomplete = stopIncomplete;
					_unclean = unclean;
					_trippedUntil = trippedUntil;
				}
				else
				{
					RgbLog.Once("breaker-ignored", "crash breaker state ignored (invalid), starting fresh");
				}
			}
		}
		if (_persistent)
		{
			try
			{
				string text2 = _files.ReadText("rgb\\breaker-recovery.json");
				if (text2 == null && _files.Exists("rgb\\breaker-recovery.json"))
				{
					_recoveryInvalid = true;
				}
				if (text2 != null)
				{
					if (TryReadRecovery(text2, out var _, out var until))
					{
						_recoveryUsedUntil = until;
					}
					else
					{
						_recoveryInvalid = true;
					}
				}
			}
			catch
			{
				_recoveryInvalid = true;
			}
		}
		if (_recoveryInvalid || _recoveryUsedUntil > now)
		{
			RgbLog.Evidence("support/platform:recovery", "breaker:recovery-receipt", "rgb recovery receipt=" + (_recoveryInvalid ? "invalid_or_unreadable" : "budget_spent") + " used_until=" + _recoveryUsedUntil + " retry_authorized=0");
		}
		bool flag2 = flag || PreviousStopIncomplete;
		if (_trippedUntil > now + 86400000)
		{
			_trippedUntil = now + 86400000;
			flag2 = true;
		}
		_unclean = _unclean.Where((long t) => t <= now && now - t < 600000).ToList();
		if (PreviousStopIncomplete)
		{
			RgbLog.Evidence("support/platform:previous_shutdown", "breaker:previous-stop-incomplete", "previous rgb shutdown result=stop_incomplete io_active=" + (int)(flag ? 1 : 0) + " quiescence=unverified crash_counted=0 replay_authorized=0");
		}
		else if (flag)
		{
			_unclean.Add(now);
			RgbLog.Info("previous run ended with rgb I/O active (" + _unclean.Count + " in 10 min)");
		}
		if (_recoveryUsedUntil > now && (flag || PreviousStopIncomplete))
		{
			_trippedUntil = Math.Max(_trippedUntil, Math.Min(_recoveryUsedUntil, now + 86400000));
			RgbLog.Evidence("support/platform:recovery", "breaker:recovery-interrupted", "rgb recovery result=" + (PreviousStopIncomplete ? "stop_incomplete" : "unclean_exit") + " retry_authorized=0 history_preserved=1");
		}
		if (_unclean.Count >= 2 && now >= _trippedUntil)
		{
			_trippedUntil = now + 86400000;
			_unclean.Clear();
			flag2 = true;
			RgbLog.Once("breaker-tripped", "crash_breaker: two unclean exits with I/O active in 10 min, rgb off for 24 h");
		}
		if (_unclean.Count > 8)
		{
			_unclean = _unclean.Skip(_unclean.Count - 8).ToList();
		}
		_ioActive = false;
		if (flag2)
		{
			Persist();
		}
	}

	public bool TryRecover(out string? error)
	{
		lock (_gate)
		{
			error = null;
			if (!_persistent || _recoveryInvalid)
			{
				error = "recovery_unavailable";
				return false;
			}
			if (_stopReported || _ioActive)
			{
				error = "busy";
				return false;
			}
			long num = NowUnixMs();
			if (_recoveryActive || num < _recoveryUsedUntil)
			{
				error = "recovery_exhausted";
				return false;
			}
			if (num >= _trippedUntil)
			{
				error = "not_blocked";
				return false;
			}
			_recoveryUsedUntil = num + 86400000;
			string text = JsonSerializer.Serialize(new Dictionary<string, long>
			{
				["v"] = 1L,
				["started_at"] = num,
				["used_until"] = _recoveryUsedUntil,
				["trip_until"] = _trippedUntil
			});
			try
			{
				_files.WriteAtomic("rgb\\breaker-recovery.json", text);
				if (_files.ReadText("rgb\\breaker-recovery.json") != text)
				{
					throw new IOException("recovery receipt not verified");
				}
			}
			catch (Exception ex)
			{
				RgbLog.Evidence("support/platform:recovery", "breaker:recovery-persist", "rgb recovery result=persist_failed retry_authorized=0 error=" + ex.GetType().Name);
				error = "recovery_persist_failed";
				return false;
			}
			_recoveryActive = true;
			RgbLog.Evidence("support/platform:recovery", "breaker:recovery-started", "rgb recovery result=authorized attempt=1 history_preserved=1 trip_until=" + _trippedUntil + " used_until=" + _recoveryUsedUntil + " completion=not_verified");
			return true;
		}
	}

	private static bool TryReadRecovery(string text, out long started, out long until)
	{
		started = (until = 0L);
		if (text.Length > 4096)
		{
			return false;
		}
		try
		{
			using JsonDocument jsonDocument = JsonDocument.Parse(text, new JsonDocumentOptions
			{
				MaxDepth = 2
			});
			JsonElement rootElement = jsonDocument.RootElement;
			if (rootElement.ValueKind != JsonValueKind.Object)
			{
				return false;
			}
			string[] array = (from p in rootElement.EnumerateObject()
				select p.Name).ToArray();
			if (array.Length != 4 || array.Distinct(StringComparer.Ordinal).Count() != 4 || !new string[4] { "v", "started_at", "used_until", "trip_until" }.All(array.Contains))
			{
				return false;
			}
			int value;
			long value2;
			return rootElement.GetProperty("v").TryGetInt32(out value) && value == 1 && rootElement.GetProperty("started_at").TryGetInt64(out started) && started >= 0 && started <= 9223372036768375807L && rootElement.GetProperty("used_until").TryGetInt64(out until) && until == started + 86400000 && rootElement.GetProperty("trip_until").TryGetInt64(out value2) && value2 > started && value2 <= until;
		}
		catch
		{
			return false;
		}
	}

	public void MarkIoActive()
	{
		TryMarkIoActive();
	}

	// A deliberate stop (service stop / OS shutdown) has begun. Persisted before
	// teardown so a hard kill during shutdown is never counted as a crash: the next
	// start sees stop_incomplete and records evidence only (crash_counted=0).
	public void MarkStopBegun()
	{
		lock (_gate)
		{
			if (_stopReported)
			{
				return;
			}
			_stopBegun = true;
			_stopIncomplete = true;
			Persist();
		}
	}

	public void MarkCleanStop()
	{
		lock (_gate)
		{
			if (_stopReported)
			{
				return;
			}
			_stopReported = true;
			if (!_ioActive && !_stopIncomplete && !_recoveryActive)
			{
				return;
			}
			bool flag = _recoveryActive && _ioActive;
			_ioActive = false;
			_stopIncomplete = false;
			if (_recoveryActive)
			{
				_recoveryActive = false;
				if (flag)
				{
					_trippedUntil = 0L;
				}
				RgbLog.Evidence("support/platform:recovery", "breaker:recovery-clean", "rgb recovery result=" + (flag ? "clean_stop" : "cancelled_before_io") + " history_preserved=1 physical_output=not_verified");
			}
			Persist();
		}
	}

	public void MarkIncompleteStop()
	{
		lock (_gate)
		{
			if (!_stopReported)
			{
				_stopReported = true;
				_stopIncomplete = true;
				Persist();
				RgbLog.Evidence("support/platform:shutdown", "breaker:stop-incomplete", "rgb shutdown result=stop_incomplete io_active=" + (int)(_ioActive ? 1 : 0) + " quiescence=unverified crash_counted=0 replay_authorized=0");
			}
		}
	}

	private long NowUnixMs()
	{
		return new DateTimeOffset(DateTime.SpecifyKind(_clock.UtcNow, DateTimeKind.Utc)).ToUnixTimeMilliseconds();
	}

	private void Persist()
	{
		if (!_persistent)
		{
			return;
		}
		try
		{
			_files.WriteAtomic("rgb\\breaker.json", Serialize(_ioActive, _unclean, _trippedUntil, _stopIncomplete));
		}
		catch (Exception ex)
		{
			RgbLog.Once("breaker-write-fault", "crash breaker write failed: " + ex.GetType().Name);
		}
	}

	public static string Serialize(bool ioActive, IReadOnlyList<long> unclean, long trippedUntil, bool stopIncomplete = false)
	{
		using MemoryStream memoryStream = new MemoryStream();
		using (Utf8JsonWriter utf8JsonWriter = new Utf8JsonWriter(memoryStream))
		{
			utf8JsonWriter.WriteStartObject();
			utf8JsonWriter.WriteNumber("v", 2);
			utf8JsonWriter.WriteBoolean("io_active", ioActive);
			utf8JsonWriter.WriteBoolean("stop_incomplete", stopIncomplete);
			utf8JsonWriter.WriteStartArray("unclean");
			foreach (long item in unclean)
			{
				utf8JsonWriter.WriteNumberValue(item);
			}
			utf8JsonWriter.WriteEndArray();
			utf8JsonWriter.WriteNumber("tripped_until", trippedUntil);
			utf8JsonWriter.WriteEndObject();
		}
		return Encoding.UTF8.GetString(memoryStream.ToArray());
	}

	public static bool TryParse(string text, out bool ioActive, out List<long> unclean, out long trippedUntil)
	{
		bool stopIncomplete;
		return TryParse(text, out ioActive, out unclean, out trippedUntil, out stopIncomplete);
	}

	internal static bool TryParse(string text, out bool ioActive, out List<long> unclean, out long trippedUntil, out bool stopIncomplete)
	{
		ioActive = false;
		unclean = new List<long>();
		trippedUntil = 0L;
		stopIncomplete = false;
		if (text.Length > 4096)
		{
			return false;
		}
		try
		{
			using JsonDocument jsonDocument = JsonDocument.Parse(text, new JsonDocumentOptions
			{
				MaxDepth = 4
			});
			JsonElement rootElement = jsonDocument.RootElement;
			if (rootElement.ValueKind != JsonValueKind.Object)
			{
				return false;
			}
			HashSet<string> hashSet = new HashSet<string>(StringComparer.Ordinal);
			foreach (JsonProperty item in rootElement.EnumerateObject())
			{
				if (Array.IndexOf(Keys, item.Name) < 0 || !hashSet.Add(item.Name))
				{
					return false;
				}
			}
			int value2 = default;
			bool flag = !rootElement.TryGetProperty("v", out var value) || !value.TryGetInt32(out value2);
			if (!flag)
			{
				bool flag2 = (uint)(value2 - 1) <= 1u;
				flag = !flag2;
			}
			if (flag)
			{
				return false;
			}
			if (hashSet.Count != ((value2 == 1) ? 4 : 5) || (value2 == 1 && hashSet.Contains("stop_incomplete")))
			{
				return false;
			}
			JsonValueKind valueKind;
			if (value2 == 2)
			{
				JsonElement property = rootElement.GetProperty("stop_incomplete");
				valueKind = property.ValueKind;
				if (valueKind - 5 > JsonValueKind.Object)
				{
					return false;
				}
				stopIncomplete = property.GetBoolean();
			}
			JsonElement property2 = rootElement.GetProperty("io_active");
			valueKind = property2.ValueKind;
			if (valueKind - 5 > JsonValueKind.Object)
			{
				return false;
			}
			ioActive = property2.ValueKind == JsonValueKind.True;
			JsonElement property3 = rootElement.GetProperty("unclean");
			if (property3.ValueKind != JsonValueKind.Array || property3.GetArrayLength() > 8)
			{
				return false;
			}
			foreach (JsonElement item2 in property3.EnumerateArray())
			{
				if (item2.ValueKind != JsonValueKind.Number || !item2.TryGetInt64(out var value3) || value3 < 0)
				{
					return false;
				}
				unclean.Add(value3);
			}
			JsonElement property4 = rootElement.GetProperty("tripped_until");
			if (property4.ValueKind != JsonValueKind.Number || !property4.TryGetInt64(out trippedUntil) || trippedUntil < 0)
			{
				return false;
			}
			return true;
		}
		catch (Exception)
		{
			return false;
		}
	}

	public bool TryMarkIoActive()
	{
		lock (_gate)
		{
			if (_stopReported)
			{
				return false;
			}
			if (_ioActive && !_ioArmNeedsVerification)
			{
				return true;
			}
			if (_persistent && !TryPersistPower(active: true, _trippedUntil, "arm"))
			{
				return false;
			}
			_ioActive = true;
			if (!_stopBegun)
			{
				_stopIncomplete = false;
			}
			_ioArmNeedsVerification = false;
			return true;
		}
	}

	public bool TryMarkPowerQuiescent()
	{
		lock (_gate)
		{
			if (!_persistent || _stopReported || _stopIncomplete || !_ioActive)
			{
				return false;
			}
			_ioArmNeedsVerification = true;
			long num = (_recoveryActive ? 0 : _trippedUntil);
			if (!TryPersistPower(active: false, num, "quiescent"))
			{
				return false;
			}
			_ioActive = false;
			_trippedUntil = num;
			RgbLog.Evidence("support/lifecycle:power_checkpoint", "breaker:power-quiescent", "rgb power checkpoint result=quiescent io_active=0 retry_budget_preserved=1 terminal_stop=0");
			return true;
		}
	}

	private bool TryPersistPower(bool active, long until, string phase)
	{
		try
		{
			string text = Serialize(active, _unclean, until);
			_files.WriteAtomic("rgb\\breaker.json", text);
			if (_files.ReadText("rgb\\breaker.json") != text)
			{
				throw new IOException("RGB marker readback mismatch");
			}
			return true;
		}
		catch (Exception ex)
		{
			RgbLog.Evidence("support/lifecycle:power_marker_error", "breaker:power-marker:" + phase, "rgb power marker phase=" + phase + " result=persist_failed exception=" + ex.GetType().Name + " rgb_io_authorized=0", failure: true);
			return false;
		}
	}
}
