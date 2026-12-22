using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.Json;
using ONYX.App.Models;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services;

public sealed class PerfHistoryService
{
	private const int MaxSessions = 1000;

	private readonly string _dir;

	private readonly string _file;

	private readonly object _lock = new object();

	private List<PerfSessionDto> _sessions = new List<PerfSessionDto>();

	private bool _loaded;

	private bool _testMode;

	public PerfHistoryService()
	{
		_dir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), InstallationIdentity.Current.FolderName);
		_file = Path.Combine(_dir, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EDv());
	}

	private void EnsureLoaded()
	{
		if (_loaded)
		{
			return;
		}
		try
		{
			if (File.Exists(_file))
			{
				string json = File.ReadAllText(_file);
				JsonSerializerOptions options = new JsonSerializerOptions
				{
					PropertyNameCaseInsensitive = true
				};
				_sessions = JsonSerializer.Deserialize<List<PerfSessionDto>>(json, options) ?? new List<PerfSessionDto>();
			}
		}
		catch
		{
			_sessions = new List<PerfSessionDto>();
		}
		_loaded = true;
	}

	public void Append(PerfSessionDto session)
	{
		if (session == null)
		{
			return;
		}
		lock (_lock)
		{
			EnsureLoaded();
			_sessions.Add(session);
			if (_sessions.Count > 1000)
			{
				_sessions.RemoveRange(0, _sessions.Count - 1000);
			}
			SaveLocked();
		}
	}

	public List<PerfSessionDto> GetSessions()
	{
		lock (_lock)
		{
			EnsureLoaded();
			return new List<PerfSessionDto>(_sessions);
		}
	}

	public static string RangeSinceUtc(string range, DateTime nowLocal)
	{
		if (!(range == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aBI()))
		{
			if (range == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aBi())
			{
				return DateTime.SpecifyKind(nowLocal.Date.AddDays(-7.0), DateTimeKind.Local).ToUniversalTime().ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aNy());
			}
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		}
		return DateTime.SpecifyKind(nowLocal.Date, DateTimeKind.Local).ToUniversalTime().ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aNy());
	}

	public static string RangeSinceUtc(string range)
	{
		return RangeSinceUtc(range, DateTime.Now);
	}

	public static DateTime? ParseSince(string sinceUtc)
	{
		if (string.IsNullOrEmpty(sinceUtc) || !DateTime.TryParse(sinceUtc, null, DateTimeStyles.RoundtripKind, out var result))
		{
			return null;
		}
		return result.ToUniversalTime();
	}

	private static bool TryWindow(PerfSessionDto s, out DateTime startUtc, out DateTime endUtc)
	{
		startUtc = default(DateTime);
		endUtc = default(DateTime);
		if (!DateTime.TryParse(s.StartedAt, null, DateTimeStyles.RoundtripKind, out var result))
		{
			return false;
		}
		startUtc = result.ToUniversalTime();
		endUtc = startUtc.AddSeconds(Math.Max(0, s.DurationSeconds));
		return true;
	}

	public static long SecondsInRange(PerfSessionDto s, DateTime? fromUtc)
	{
		long result = Math.Max(0, s.DurationSeconds);
		if (!fromUtc.HasValue)
		{
			return result;
		}
		if (!TryWindow(s, out var startUtc, out var endUtc))
		{
			return 0L;
		}
		if (endUtc <= fromUtc.Value)
		{
			return 0L;
		}
		if (startUtc >= fromUtc.Value)
		{
			return result;
		}
		return (long)(endUtc - fromUtc.Value).TotalSeconds;
	}

	public static bool OverlapsRange(PerfSessionDto s, DateTime? fromUtc)
	{
		if (!fromUtc.HasValue)
		{
			return true;
		}
		if (!TryWindow(s, out var startUtc, out var endUtc))
		{
			return false;
		}
		if (!(endUtc > fromUtc.Value))
		{
			return startUtc >= fromUtc.Value;
		}
		return true;
	}

	public List<PerfSessionDto> GetSessionsSince(string sinceUtc)
	{
		lock (_lock)
		{
			EnsureLoaded();
			if (string.IsNullOrEmpty(sinceUtc))
			{
				return new List<PerfSessionDto>(_sessions);
			}
			DateTime? from = ParseSince(sinceUtc);
			return _sessions.Where((PerfSessionDto s) => OverlapsRange(s, from)).ToList();
		}
	}

	public List<TimeplayGameDto> GetTimeplay(string sinceUtc = "")
	{
		lock (_lock)
		{
			EnsureLoaded();
			return AggregateTimeplay(_sessions, sinceUtc);
		}
	}

	public static List<TimeplayGameDto> AggregateTimeplay(IEnumerable<PerfSessionDto> sessions, string sinceUtc)
	{
		DateTime? from = ParseSince(sinceUtc);
		return (from s in sessions
			where !string.IsNullOrWhiteSpace(s.GameName)
			select new
			{
				GameName = s.GameName,
				Seconds = SecondsInRange(s, @from)
			} into x
			where x.Seconds > 0
			group x by x.GameName into g
			select new TimeplayGameDto
			{
				GameName = g.Key,
				TotalSeconds = g.Sum(x => x.Seconds)
			} into t
			orderby t.TotalSeconds descending
			select t).ToList();
	}

	public void SeedForTest(IEnumerable<PerfSessionDto> sessions)
	{
		lock (_lock)
		{
			_sessions = sessions.ToList();
			_loaded = true;
			_testMode = true;
		}
	}

	public List<PerfSessionDto> PendingUpload(int max)
	{
		lock (_lock)
		{
			EnsureLoaded();
			return _sessions.Where((PerfSessionDto s) => !s.Uploaded).Take(max).ToList();
		}
	}

	public bool HasPendingUpload()
	{
		lock (_lock)
		{
			EnsureLoaded();
			return _sessions.Any((PerfSessionDto s) => !s.Uploaded);
		}
	}

	public int MarkUploaded(IEnumerable<PerfSessionDto> sent)
	{
		HashSet<string> hashSet = new HashSet<string>(sent.Select((PerfSessionDto s) => s.GameName + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kc() + s.StartedAt), StringComparer.Ordinal);
		if (hashSet.Count == 0)
		{
			return 0;
		}
		lock (_lock)
		{
			EnsureLoaded();
			int num = 0;
			foreach (PerfSessionDto session in _sessions)
			{
				if (!session.Uploaded && hashSet.Contains(session.GameName + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kc() + session.StartedAt))
				{
					session.Uploaded = true;
					num++;
				}
			}
			if (num > 0)
			{
				SaveLocked();
			}
			return num;
		}
	}

	public int DeleteGame(string gameName)
	{
		if (string.IsNullOrWhiteSpace(gameName))
		{
			return 0;
		}
		lock (_lock)
		{
			EnsureLoaded();
			int num = _sessions.RemoveAll((PerfSessionDto s) => string.Equals(s.GameName, gameName, StringComparison.OrdinalIgnoreCase));
			if (num > 0)
			{
				SaveLocked();
			}
			return num;
		}
	}

	public void Clear()
	{
		lock (_lock)
		{
			_sessions = new List<PerfSessionDto>();
			_loaded = true;
			SaveLocked();
		}
	}

	private void SaveLocked()
	{
		if (_testMode)
		{
			return;
		}
		try
		{
			Directory.CreateDirectory(_dir);
			JsonSerializerOptions options = new JsonSerializerOptions
			{
				WriteIndented = false
			};
			File.WriteAllText(_file, JsonSerializer.Serialize(_sessions, options));
		}
		catch
		{
		}
	}
}
