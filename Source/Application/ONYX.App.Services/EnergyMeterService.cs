using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Threading;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services;

public sealed class EnergyMeterService : IDisposable
{
	public const int SampleMs = 15000;

	public const int WindowDays = 30;

	private const double OtherComponentsW = 55.0;

	private const int IdleThresholdSec = 300;

	private const double MaxIntervalSec = 120.0;

	private const int RetentionDays = 45;

	private const double FlushIntervalSec = 300.0;

	private static readonly JsonSerializerOptions ReadOpts = new JsonSerializerOptions
	{
		PropertyNameCaseInsensitive = true
	};

	private static readonly JsonSerializerOptions WriteOpts = new JsonSerializerOptions
	{
		WriteIndented = false
	};

	private readonly object _gate = new object();

	private readonly object _io = new object();

	private readonly List<(string Month, string Json)> _pending = new List<(string, string)>();

	private readonly PowerInputs _in;

	private readonly string _dir;

	private readonly Func<DateTime> _now;

	private Timer? _timer;

	private bool _started;

	private DateTime _lastSampleUtc;

	private DateTime _lastFlushLocal;

	private int _ticking;

	private string _lastFlushKey = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();

	private double _liveW;

	private bool _liveValid;

	private string _loadedMonth = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();

	private Dictionary<string, EnergyHour> _hours = new Dictionary<string, EnergyHour>();

	private bool _dirty;

	private bool _readFailed;

	private bool _pruned;

	private bool _disposed;

	private readonly Dictionary<string, (DateTime Stamp, List<EnergyHour> List)> _fileCache = new Dictionary<string, (DateTime, List<EnergyHour>)>();

	public double? LiveW
	{
		get
		{
			lock (_gate)
			{
				return _liveValid ? new double?(_liveW) : null;
			}
		}
	}

	public EnergyMeterService(PowerInputs inputs, string? overrideDir = null, Func<DateTime>? nowLocal = null)
	{
		_in = inputs;
		_now = nowLocal ?? ((Func<DateTime>)(() => DateTime.Now));
		_dir = overrideDir ?? Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), InstallationIdentity.Current.FolderName, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ry());
		_lastFlushLocal = _now();
		_lastFlushKey = HourKey(_now());
	}

	public void Start()
	{
		lock (_gate)
		{
			if (_started)
			{
				return;
			}
			_started = true;
			LoadMonthLocked(_now());
			_lastSampleUtc = DateTime.UtcNow;
			_lastFlushLocal = _now();
			_lastFlushKey = HourKey(_now());
		}
		if (_timer == null)
		{
			_timer = new Timer(delegate
			{
				Tick();
			}, null, 15000, 15000);
		}
	}

	private static string HourKey(DateTime local)
	{
		return local.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bdn());
	}

	private static string MonthKey(DateTime local)
	{
		return local.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bdO());
	}

	public void Tick(double? forcedDtSec = null)
	{
		if (Interlocked.Exchange(ref _ticking, 1) == 1)
		{
			return;
		}
		try
		{
			TickCore(forcedDtSec);
		}
		finally
		{
			Volatile.Write(ref _ticking, 0);
		}
	}

	private void TickCore(double? forcedDtSec)
	{
		_in.Kick();
		DateTime utcNow = DateTime.UtcNow;
		double num = forcedDtSec ?? (utcNow - _lastSampleUtc).TotalSeconds;
		_lastSampleUtc = utcNow;
		double? num2 = _in.GpuW();
		double? num3 = _in.CpuW();
		bool flag = num > 0.0 && num <= 120.0;
		DateTime local = _now();
		if (!num2.HasValue || !num3.HasValue)
		{
			lock (_gate)
			{
				_liveValid = false;
				if (flag)
				{
					Bucket(local).BlindSec += num;
					_dirty = true;
				}
				MaybeFlushLocked(local);
			}
			DrainWrites();
			return;
		}
		double num4 = num2.Value + num3.Value + 55.0;
		lock (_gate)
		{
			_liveW = num4;
			_liveValid = true;
		}
		double num5 = num4 * num / 3600.0;
		string text;
		if (!_in.GameActive())
		{
			int? num6 = _in.IdleSeconds();
			text = ((!num6.HasValue || num6.GetValueOrDefault() < 300) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kH() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ny());
		}
		else
		{
			text = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qX();
		}
		string text2 = text;
		lock (_gate)
		{
			if (flag)
			{
				EnergyHour energyHour = Bucket(local);
				energyHour.Wh += num5;
				energyHour.CoveredSec += num;
				if (text2 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qX())
				{
					energyHour.WhGaming += num5;
				}
				else if (text2 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ny())
				{
					energyHour.WhIdle += num5;
				}
				else
				{
					energyHour.WhActive += num5;
				}
				_dirty = true;
			}
			MaybeFlushLocked(local);
		}
		DrainWrites();
	}

	private EnergyHour Bucket(DateTime local)
	{
		EnsureMonth(local);
		string text = HourKey(local);
		if (!_hours.TryGetValue(text, out var value))
		{
			value = new EnergyHour
			{
				Hour = text
			};
			_hours[text] = value;
		}
		return value;
	}

	private string FileFor(string month)
	{
		return Path.Combine(_dir, month + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aRZ());
	}

	private void EnsureMonth(DateTime local)
	{
		if (!(MonthKey(local) == _loadedMonth))
		{
			FlushLocked();
			LoadMonthLocked(local);
			_fileCache.Clear();
			PruneOld();
		}
	}

	private void LoadMonthLocked(DateTime local)
	{
		_loadedMonth = MonthKey(local);
		_hours = new Dictionary<string, EnergyHour>();
		_readFailed = false;
		string text = null;
		try
		{
			string path = FileFor(_loadedMonth);
			if (File.Exists(path))
			{
				text = File.ReadAllText(path);
				List<EnergyHour> list = JsonSerializer.Deserialize<List<EnergyHour>>(text, ReadOpts);
				if (list != null)
				{
					foreach (EnergyHour item in list)
					{
						if (item != null)
						{
							string hour = item.Hour;
							if (hour != null && hour.Length > 0)
							{
								_hours[item.Hour] = item;
							}
						}
					}
				}
			}
		}
		catch (Exception ex) when (DurableFile.IsContentCorruption(ex, text))
		{
			_hours.Clear();
			string value;
			try
			{
				string text2 = DurableFile.SetAside(FileFor(_loadedMonth));
				value = ((text2 != null) ? (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DMr() + Path.GetFileName(text2)) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DMR());
			}
			catch (Exception ex2)
			{
				_readFailed = true;
				value = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DMS() + ex2.GetType().Name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DUG();
			}
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(67, 3);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DUg());
			defaultInterpolatedStringHandler.AppendFormatted(_loadedMonth);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DUH());
			defaultInterpolatedStringHandler.AppendFormatted(ex.GetType().Name);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CaH());
			defaultInterpolatedStringHandler.AppendFormatted(value);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DUh());
			LogService.Warn(defaultInterpolatedStringHandler.ToStringAndClear());
		}
		catch (Exception ex3)
		{
			_hours.Clear();
			_readFailed = true;
			LogService.Error(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DUI() + _loadedMonth + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DUi(), ex3);
		}
		_dirty = false;
	}

	public void Flush()
	{
		lock (_gate)
		{
			FlushLocked();
		}
		DrainWrites();
	}

	private void MaybeFlushLocked(DateTime local)
	{
		if (!_dirty)
		{
			return;
		}
		string text = HourKey(local);
		bool num = _lastFlushKey.Length > 0 && !string.Equals(_lastFlushKey, text, StringComparison.Ordinal);
		double totalSeconds = (local - _lastFlushLocal).TotalSeconds;
		if (num || !(totalSeconds >= 0.0) || !(totalSeconds < 300.0))
		{
			_lastFlushKey = text;
			_lastFlushLocal = local;
			FlushLocked();
			if (!_pruned)
			{
				_pruned = true;
				PruneOld();
			}
		}
	}

	private void FlushLocked()
	{
		if (_dirty && _loadedMonth.Length != 0 && !_readFailed)
		{
			_pending.Add((_loadedMonth, JsonSerializer.Serialize(_hours.Values.ToList(), WriteOpts)));
			_dirty = false;
			_fileCache.Remove(_loadedMonth);
		}
	}

	private void DrainWrites()
	{
		List<(string, string)> list;
		lock (_gate)
		{
			if (_pending.Count == 0)
			{
				return;
			}
			list = new List<(string, string)>(_pending);
			_pending.Clear();
		}
		lock (_io)
		{
			foreach (var (month, text) in list)
			{
				try
				{
					DurableFile.WriteAllText(FileFor(month), text);
				}
				catch (Exception ex)
				{
					LogService.Error(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DUJ(), ex);
				}
			}
		}
	}

	private void PruneOld()
	{
		try
		{
			if (!Directory.Exists(_dir))
			{
				return;
			}
			string[] files = Directory.GetFiles(_dir, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bdP());
			if (files.Length == 0)
			{
				return;
			}
			DateTime dateTime = _now();
			DateTime dateTime2 = dateTime.AddDays(-45.0);
			DateTime dateTime3 = DateTime.MinValue;
			string[] array = files;
			foreach (string path in array)
			{
				try
				{
					DateTime lastWriteTime = File.GetLastWriteTime(path);
					if (lastWriteTime > dateTime3)
					{
						dateTime3 = lastWriteTime;
					}
				}
				catch
				{
				}
			}
			if (dateTime3 < dateTime2)
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(71, 1);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DUj());
				defaultInterpolatedStringHandler.AppendFormatted(45);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DUK());
				LogService.Warn(defaultInterpolatedStringHandler.ToStringAndClear() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DUk());
				return;
			}
			HashSet<string> hashSet = new HashSet<string>(StringComparer.Ordinal);
			DateTime dateTime4 = dateTime2;
			while (dateTime4 <= dateTime)
			{
				hashSet.Add(MonthKey(dateTime4));
				dateTime4 = dateTime4.AddDays(1.0);
			}
			array = files;
			foreach (string path2 in array)
			{
				string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(path2);
				if (hashSet.Contains(fileNameWithoutExtension) || string.Equals(fileNameWithoutExtension, _loadedMonth, StringComparison.Ordinal))
				{
					continue;
				}
				try
				{
					if (File.GetLastWriteTime(path2) >= dateTime2)
					{
						continue;
					}
				}
				catch
				{
					continue;
				}
				try
				{
					File.Delete(path2);
				}
				catch
				{
				}
			}
		}
		catch
		{
		}
	}

	private List<(DateTime Local, EnergyHour H)> RecentHours(DateTime sinceDay, DateTime local)
	{
		List<string> list = new List<string>();
		DateTime dateTime = sinceDay.Date;
		while (dateTime <= local.Date)
		{
			string text = MonthKey(dateTime);
			if (list.Count == 0 || !string.Equals(list[list.Count - 1], text, StringComparison.Ordinal))
			{
				list.Add(text);
			}
			dateTime = dateTime.AddDays(1.0);
		}
		List<EnergyHour> list2 = new List<EnergyHour>();
		foreach (string item in list)
		{
			if (item == _loadedMonth)
			{
				list2.AddRange(_hours.Values);
				continue;
			}
			List<EnergyHour> list3 = ReadMonthCached(item);
			if (list3 != null)
			{
				list2.AddRange(list3);
			}
		}
		List<(DateTime, EnergyHour)> list4 = new List<(DateTime, EnergyHour)>(list2.Count);
		foreach (EnergyHour item2 in list2)
		{
			if (DateTime.TryParseExact(item2.Hour, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bdn(), null, DateTimeStyles.None, out var result) && !(result.Date < sinceDay.Date) && !(result.Date > local.Date))
			{
				list4.Add((result, item2));
			}
		}
		return list4;
	}

	private List<EnergyHour>? ReadMonthCached(string month)
	{
		try
		{
			string path = FileFor(month);
			if (!File.Exists(path))
			{
				_fileCache.Remove(month);
				return null;
			}
			DateTime lastWriteTimeUtc = File.GetLastWriteTimeUtc(path);
			if (_fileCache.TryGetValue(month, out (DateTime, List<EnergyHour>) value) && value.Item1 == lastWriteTimeUtc)
			{
				return value.Item2;
			}
			List<EnergyHour> list = JsonSerializer.Deserialize<List<EnergyHour>>(File.ReadAllText(path), ReadOpts) ?? new List<EnergyHour>();
			_fileCache[month] = (lastWriteTimeUtc, list);
			return list;
		}
		catch
		{
			return null;
		}
	}

	public EnergyReport BuildReport(double tariffToman)
	{
		DateTime dateTime = _now();
		EnergyReport result;
		lock (_gate)
		{
			EnsureMonth(dateTime);
			if (_readFailed && _hours.Count == 0)
			{
				LoadMonthLocked(dateTime);
			}
			DateTime dateTime2 = dateTime.Date.AddDays(-29.0);
			List<(DateTime, EnergyHour)> list = RecentHours(dateTime2, dateTime);
			double num = 0.0;
			double num2 = 0.0;
			double num3 = 0.0;
			double num4 = 0.0;
			double num5 = 0.0;
			foreach (var item2 in list)
			{
				EnergyHour item = item2.Item2;
				num += item.Wh;
				num2 += item.WhGaming;
				num3 += item.WhIdle;
				num4 += item.WhActive;
				num5 += item.CoveredSec;
			}
			Dictionary<DateTime, (double, double, double)> dictionary = new Dictionary<DateTime, (double, double, double)>();
			foreach (var (dateTime3, energyHour) in list)
			{
				dictionary.TryGetValue(dateTime3.Date, out var value);
				dictionary[dateTime3.Date] = (value.Item1 + energyHour.Wh, value.Item2 + energyHour.CoveredSec, value.Item3 + energyHour.BlindSec);
			}
			List<EnergyDay> list2 = new List<EnergyDay>(30);
			for (int i = 0; i < 30; i++)
			{
				DateTime dateTime4 = dateTime2.AddDays(i);
				dictionary.TryGetValue(dateTime4, out var value2);
				list2.Add(new EnergyDay
				{
					Day = dateTime4.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DUL(), CultureInfo.InvariantCulture),
					Kwh = Math.Round(value2.Item1 / 1000.0, 3),
					CoveredSec = Math.Round(value2.Item2),
					BlindSec = Math.Round(value2.Item3),
					Today = (dateTime4 == dateTime.Date)
				});
			}
			double totalSeconds = (dateTime - dateTime2).TotalSeconds;
			int coverPct = ((totalSeconds > 0.0) ? ((int)Math.Clamp(Math.Round(num5 / totalSeconds * 100.0), 0.0, 100.0)) : 0);
			double num6 = num / 1000.0;
			double num7 = num2 + num3 + num4;
			result = new EnergyReport
			{
				LiveW = (_liveValid ? new int?((int)Math.Round(_liveW)) : null),
				WindowDays = 30,
				Kwh30d = Math.Round(num6, 1),
				Cost30dToman = ((tariffToman <= 0.0) ? 0.0 : ((tariffToman == Math.Floor(tariffToman)) ? Math.Round(num6 * tariffToman) : Math.Round(num6 * tariffToman, 2))),
				Tariff = tariffToman,
				CoverPct = coverPct,
				GamingKwh = Math.Round(num2 / 1000.0, 1),
				IdleKwh = Math.Round(num3 / 1000.0, 1),
				ActiveKwh = Math.Round(num4 / 1000.0, 1),
				IdleShare = ((num7 > 0.0) ? (num3 / num7) : 0.0),
				Days = list2
			};
		}
		DrainWrites();
		return result;
	}

	public void Dispose()
	{
		if (_disposed)
		{
			return;
		}
		_disposed = true;
		try
		{
			Timer timer = _timer;
			_timer = null;
			if (timer != null)
			{
				using ManualResetEvent manualResetEvent = new ManualResetEvent(initialState: false);
				if (timer.Dispose(manualResetEvent))
				{
					manualResetEvent.WaitOne(2000);
				}
			}
		}
		catch
		{
		}
		Flush();
	}
}
