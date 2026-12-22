using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Diagnostics.Eventing.Reader;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services;

internal sealed class DriverResetWitness : IDisposable
{
	internal const int PeriodMs = 60000;

	internal static readonly TimeSpan Grace = TimeSpan.FromMinutes(10.0);

	private readonly AgentSettingsService _settings;

	private readonly Func<bool> _shouldRead;

	private readonly Func<GpuTuneService.GpuFailure, bool> _onFailure;

	private readonly Action<DateTime> _onResetObserved;

	private readonly Action _onWakeGap;

	private readonly DateTime _startUtc = DateTime.UtcNow;

	private readonly Stopwatch _mono = Stopwatch.StartNew();

	private Timer? _timer;

	private int _busy;

	private volatile bool _disposed;

	private long _lastTickMs = -1L;

	private DateTime _readFloor = DateTime.MinValue;

	private readonly HashSet<DateTime> _seenSkips = new HashSet<DateTime>();

	private readonly HashSet<DateTime> _seenResets = new HashSet<DateTime>();

	private readonly HashSet<DateTime> _seenSuperseded = new HashSet<DateTime>();

	private readonly Dictionary<string, int> _skipCounts = new Dictionary<string, int>(StringComparer.Ordinal);

	private readonly HashSet<string> _skipLoggedThisHour = new HashSet<string>(StringComparer.Ordinal);

	private DateTime _skipHourStart = DateTime.UtcNow;

	private readonly HashSet<string> _warned = new HashSet<string>(StringComparer.Ordinal);

	internal DriverResetWitness(AgentSettingsService settings, Func<bool> shouldRead, Func<GpuTuneService.GpuFailure, bool> onFailure, Action<DateTime> onResetObserved, Action onWakeGap)
	{
		_settings = settings;
		_shouldRead = shouldRead;
		_onFailure = onFailure;
		_onResetObserved = onResetObserved;
		_onWakeGap = onWakeGap;
	}

	internal void Start()
	{
		if (_timer == null && !_disposed)
		{
			_timer = new Timer(delegate
			{
				Tick();
			}, null, 60000, 60000);
			LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dtl());
		}
	}

	internal void Kick()
	{
		if (!_disposed)
		{
			ThreadPool.QueueUserWorkItem(delegate
			{
				Tick();
			});
		}
	}

	internal static bool ShouldRead(GpuLiveJournal.Timeline tl, DateTime fromUtc, DateTime nowUtc, bool tuneRunning)
	{
		if (!tuneRunning && !tl.IsUnreadable)
		{
			return tl.AnyLiveIn(fromUtc, nowUtc);
		}
		return false;
	}

	internal static bool TickGapIsSleep(long prevMs, long nowMs)
	{
		if (prevMs >= 0)
		{
			return nowMs - prevMs > 120000;
		}
		return false;
	}

	private void Tick()
	{
		if (_disposed || Interlocked.Exchange(ref _busy, 1) != 0)
		{
			return;
		}
		try
		{
			DateTime utcNow = DateTime.UtcNow;
			long elapsedMilliseconds = _mono.ElapsedMilliseconds;
			if (TickGapIsSleep(Interlocked.Exchange(ref _lastTickMs, elapsedMilliseconds), elapsedMilliseconds))
			{
				GpuLiveJournal.NoteWake(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DtM());
				_onWakeGap();
			}
			if (!_shouldRead())
			{
				return;
			}
			DateTime dateTime = GpuTuneService.EffectiveHandledUtc(_settings.Settings, utcNow);
			GpuLiveJournal.Timeline timeline = GpuLiveJournal.Load();
			if (timeline.IsUnreadable)
			{
				WarnOnce(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dtm() + timeline.Error, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DtN() + timeline.Error + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dtn());
				return;
			}
			DateTime dateTime2 = new DateTime[3]
			{
				dateTime,
				_readFloor,
				utcNow.AddHours(-24.0)
			}.Max().AddMinutes(-2.0);
			if (!ShouldRead(timeline, dateTime2, utcNow, RuntimeStatus.TuneRunning))
			{
				return;
			}
			TdrWatchService.EvidenceRead evidenceRead = TdrWatchService.ReadEvidence(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uW(), PathType.LogName, dateTime2, utcNow);
			string error = evidenceRead.Error;
			if (error != null)
			{
				WarnOnce(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DtO() + error, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dto() + error + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dtn());
				return;
			}
			if (evidenceRead.Truncated)
			{
				string key = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DtP() + DateTime.UtcNow.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dtp(), CultureInfo.InvariantCulture);
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(130, 2);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DtQ());
				defaultInterpolatedStringHandler.AppendFormatted(evidenceRead.Scanned);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dtq());
				defaultInterpolatedStringHandler.AppendFormatted(evidenceRead.OldestReachedUtc, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DtR());
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dtr());
				WarnOnce(key, defaultInterpolatedStringHandler.ToStringAndClear());
			}
			GpuTuneService.LoggedJudgement loggedJudgement = GpuTuneService.JudgeLoggedResets(evidenceRead, TdrWatchService.ReadAppResets(dateTime2), timeline, dateTime, utcNow, null, liveWitness: true);
			LogSkips(loggedJudgement, utcNow);
			Dispatch(loggedJudgement, _startUtc, _seenResets, _seenSuperseded, _onFailure, _onResetObserved, delegate(GpuTuneService.GpuFailure sc)
			{
				GpuTuneService.RecordSupersededCap(_settings, sc);
			});
			_readFloor = ((loggedJudgement.Pending.Count > 0) ? loggedJudgement.Pending.Min((GpuTuneService.Incident p) => p.T0).AddSeconds(-1.0) : utcNow);
		}
		catch (Exception ex)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(36, 2);
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DtS());
			defaultInterpolatedStringHandler2.AppendFormatted(ex.GetType().Name);
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cz());
			defaultInterpolatedStringHandler2.AppendFormatted(ex.Message);
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
			LogService.Warn(defaultInterpolatedStringHandler2.ToStringAndClear());
		}
		finally
		{
			Volatile.Write(ref _busy, 0);
		}
	}

	internal static void Dispatch(GpuTuneService.LoggedJudgement j, DateTime processStartUtc, HashSet<DateTime> seenResets, HashSet<DateTime> seenSuperseded, Func<GpuTuneService.GpuFailure, bool> onFailure, Action<DateTime> onResetObserved, Action<GpuTuneService.GpuFailure> recordSuperseded)
	{
		foreach (GpuTuneService.GpuFailure supersededCap in j.SupersededCaps)
		{
			if (seenSuperseded.Add(supersededCap.AtUtc))
			{
				recordSuperseded(supersededCap);
			}
		}
		GpuTuneService.GpuFailure charge = j.Charge;
		bool flag = (object)charge != null && onFailure(charge);
		foreach (GpuTuneService.Incident resetsNotOur in j.ResetsNotOurs)
		{
			if (!(resetsNotOur.TJudge < processStartUtc) && seenResets.Add(resetsNotOur.T0) && (!flag || !j.Charged.Contains(resetsNotOur)))
			{
				onResetObserved(resetsNotOur.T1);
			}
		}
	}

	private void LogSkips(GpuTuneService.LoggedJudgement j, DateTime now)
	{
		if (now - _skipHourStart >= TimeSpan.FromHours(1.0))
		{
			foreach (KeyValuePair<string, int> item in _skipCounts.Where((KeyValuePair<string, int> kv) => kv.Value > 0))
			{
				item.Deconstruct(out var key, out var value);
				string value2 = key;
				int value3 = value;
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(97, 2);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dts());
				defaultInterpolatedStringHandler.AppendFormatted(value3);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DtT());
				defaultInterpolatedStringHandler.AppendFormatted(value2);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dtt());
				LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear());
			}
			_skipCounts.Clear();
			_skipLoggedThisHour.Clear();
			_skipHourStart = now;
			if (_seenSkips.Count > 512)
			{
				_seenSkips.Clear();
			}
		}
		foreach (GpuTuneService.IncidentSkip item2 in j.Skipped)
		{
			if (_seenSkips.Add(item2.Inc.T0))
			{
				if (_skipLoggedThisHour.Add(item2.Key))
				{
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(58, 6);
					defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DtU());
					defaultInterpolatedStringHandler2.AppendFormatted(item2.Inc.T0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DtR());
					defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dtu());
					defaultInterpolatedStringHandler2.AppendFormatted(item2.Inc.T1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DtR());
					defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DtV());
					defaultInterpolatedStringHandler2.AppendFormatted(item2.Inc.Subjects);
					defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dtv());
					defaultInterpolatedStringHandler2.AppendFormatted(item2.Reason);
					defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CzO());
					defaultInterpolatedStringHandler2.AppendFormatted(item2.Key);
					defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cYc());
					defaultInterpolatedStringHandler2.AppendFormatted(item2.Facts);
					LogService.Info(defaultInterpolatedStringHandler2.ToStringAndClear());
				}
				else
				{
					_skipCounts[item2.Key] = _skipCounts.GetValueOrDefault(item2.Key) + 1;
				}
			}
		}
	}

	private void WarnOnce(string key, string text)
	{
		lock (_warned)
		{
			if (!_warned.Add(key))
			{
				return;
			}
		}
		LogService.Warn(text);
	}

	public void Dispose()
	{
		_disposed = true;
		try
		{
			_timer?.Dispose();
		}
		catch
		{
		}
		long num = Environment.TickCount64 + 5000;
		while (Volatile.Read(ref _busy) != 0 && Environment.TickCount64 < num)
		{
			Thread.Sleep(20);
		}
		if (Volatile.Read(ref _busy) != 0)
		{
			LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DtW());
		}
	}
}
