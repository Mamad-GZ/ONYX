using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using ONYX.App.Models;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services;

public sealed class LogAlertService
{
	private sealed record Reservation(string Sig, string StampIso, string DayUtc)
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ggq());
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
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GgR());
			builder.Append((object?)Sig);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ggr());
			builder.Append((object?)StampIso);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GgS());
			builder.Append((object?)DayUtc);
			return true;
		}
	}

	private enum SendOutcome
	{
		Ok,
		NotConfigured,
		NoPayload,
		Failed,
		ThrottledStored,
		Spooled
	}

	private readonly AgentSettingsService _settings;

	private readonly AccountApiClient _api;

	private const int MaxPerDay = 3;

	private static readonly TimeSpan SignatureCooldown = TimeSpan.FromHours(24.0);

	private static readonly TimeSpan StartupGrace = TimeSpan.FromSeconds(45.0);

	private static readonly TimeSpan SettleDelay = TimeSpan.FromSeconds(5.0);

	private const int MaxSpoolFiles = 8;

	private const string SendingSuffix = ".sending";

	private static readonly TimeSpan SpoolMaxAge = TimeSpan.FromHours(72.0);

	private static readonly TimeSpan SpoolRetryDelay = TimeSpan.FromSeconds(20.0);

	private static readonly TimeSpan SpoolRetryPeriod = TimeSpan.FromMinutes(15.0);

	private const int MaxSpoolChars = 2097152;

	private const int MaxRawBytes = 1048576;

	private readonly DateTime _startedUtc = DateTime.UtcNow;

	private readonly object _gate = new object();

	private readonly object _spoolGate = new object();

	private int _flushing;

	private Timer? _spoolTimer;

	private volatile bool _sending;

	private string? _pendingTrigger;

	private Reservation? _reserved;

	private string? _graceLevel;

	private string? _graceMessage;

	private bool _graceUsed;

	private static readonly string[] Environmental = new string[11]
	{
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dzo(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dzP(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dzp(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dzQ(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dzq(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dzR(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dzr(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dzS(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dzs(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dzT(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dzt()
	};

	private static readonly string[] AlwaysImportant = new string[16]
	{
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dzU(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cHK(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dzu(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dzV(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dzv(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dzW(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dzw(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dzX(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dzx(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dFO(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dzc(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dzY(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dzd(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dzy(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dzZ(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dzz()
	};

	private static readonly TimeSpan HelperRecheckDelay = TimeSpan.FromMinutes(2.0);

	private int _helperRecheckPending;

	private static readonly string[] EnvironmentalApiFailureMarkers = new string[7]
	{
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EAA(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EAa(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EAB(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EAb(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EAC(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EAc(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EAD()
	};

	private static readonly string[] ExpectedSweepCauses = new string[4]
	{
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EAd(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EAE(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EAe(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EAF()
	};

	private bool _legacyMigrateFailedLogged;

	private const int MaxJournalBytes = 2097152;

	private const int MaxHwReportBytes = 65536;

	private const int MaxCrashReportsPerDay = 2;

	private static string SpoolDir => Path.Combine(LogService.LogDirectory, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dzb());

	private static string LegacySpoolPath => Path.Combine(LogService.LogDirectory, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dzC());

	public LogAlertService(AgentSettingsService settings, AccountApiClient api)
	{
		_settings = settings;
		_api = api;
	}

	public void Start()
	{
		Task.Run((Func<Task?>)FlushSpoolAsync);
		_spoolTimer = new Timer(delegate
		{
			Task.Run((Func<Task?>)FlushSpoolAsync);
		}, null, SpoolRetryPeriod, SpoolRetryPeriod);
		LogService.WarnOrErrorLogged += OnLogLine;
	}

	public void Stop()
	{
		LogService.WarnOrErrorLogged -= OnLogLine;
		Timer? spoolTimer = _spoolTimer;
		_spoolTimer = null;
		spoolTimer?.Dispose();
	}

	private void OnLogLine(string level, string message)
	{
		if (_settings.Settings.AutoLogReportOn && IsImportant(level, message))
		{
			TimeSpan timeSpan = DateTime.UtcNow - _startedUtc;
			if (timeSpan < StartupGrace)
			{
				RememberDuringGrace(level, message, StartupGrace - timeSpan);
			}
			else if (!_sending)
			{
				TryStartSend(message);
			}
		}
	}

	private void TryStartSend(string message)
	{
		if (IsHelperUnavailable(message))
		{
			StartHelperRecheck(message);
		}
		else
		{
			TryStartSendNow(message);
		}
	}

	private bool TryStartSendNow(string message)
	{
		lock (_gate)
		{
			if (_sending)
			{
				return false;
			}
			if (!TryReserve(Signature(message), out Reservation reservation))
			{
				return false;
			}
			_sending = true;
			_reserved = reservation;
			_pendingTrigger = message;
		}
		Task.Run((Func<Task?>)SendAsync);
		return true;
	}

	internal static bool IsHelperUnavailable(string message)
	{
		return message.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dzc(), StringComparison.OrdinalIgnoreCase);
	}

	internal static bool HelperRecheckReports(bool reachableAfterDelay)
	{
		return !reachableAfterDelay;
	}

	private void StartHelperRecheck(string message)
	{
		if (!CouldReport(Signature(message)) || Interlocked.Exchange(ref _helperRecheckPending, 1) == 1)
		{
			return;
		}
		Task.Run(async delegate
		{
			_ = 1;
			try
			{
				await Task.Delay(HelperRecheckDelay).ConfigureAwait(continueOnCapturedContext: false);
				bool reachableAfterDelay;
				try
				{
					reachableAfterDelay = await new NetworkHelperClient().IsAvailableAsync(forceRefresh: true).ConfigureAwait(continueOnCapturedContext: false);
				}
				catch
				{
					reachableAfterDelay = false;
				}
				if (!HelperRecheckReports(reachableAfterDelay))
				{
					LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gJc());
				}
				else
				{
					LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gJD());
					if (!TryStartSendNow(message))
					{
						LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gJd());
					}
				}
			}
			catch
			{
			}
			finally
			{
				Interlocked.Exchange(ref _helperRecheckPending, 0);
			}
		});
	}

	private bool CouldReport(string sig)
	{
		lock (_gate)
		{
			AgentSettings settings = _settings.Settings;
			string text = DateTime.UtcNow.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DUL(), CultureInfo.InvariantCulture);
			if (settings.LogReportDayUtc == text && settings.LogReportCountToday >= 3)
			{
				return false;
			}
			Dictionary<string, string> logReportSeen = settings.LogReportSeen;
			string value;
			DateTime result;
			return logReportSeen == null || !logReportSeen.TryGetValue(sig, out value) || !DateTime.TryParse(value, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out result) || !(DateTime.UtcNow - result < SignatureCooldown);
		}
	}

	private void RememberDuringGrace(string level, string message, TimeSpan remaining)
	{
		bool flag;
		lock (_gate)
		{
			if (_graceUsed)
			{
				return;
			}
			flag = _graceMessage == null;
			if (flag || (level == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZK() && _graceLevel != _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZK()))
			{
				_graceLevel = level;
				_graceMessage = message;
			}
		}
		if (!flag)
		{
			return;
		}
		TimeSpan wait = remaining + TimeSpan.FromSeconds(1.0);
		Task.Run(async delegate
		{
			try
			{
				await Task.Delay(wait).ConfigureAwait(continueOnCapturedContext: false);
				FlushGraceLine();
			}
			catch
			{
			}
		});
	}

	private void FlushGraceLine()
	{
		string graceMessage;
		lock (_gate)
		{
			if (_graceUsed)
			{
				return;
			}
			_graceUsed = true;
			graceMessage = _graceMessage;
			_graceMessage = null;
		}
		if (graceMessage != null && _settings.Settings.AutoLogReportOn)
		{
			LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dzD());
			TryStartSend(graceMessage);
		}
	}

	internal static bool IsImportant(string level, string message)
	{
		if (IsEnvironmentalApiFailure(message))
		{
			return false;
		}
		string text = message.ToLowerInvariant();
		string[] environmental = Environmental;
		foreach (string value in environmental)
		{
			if (text.Contains(value))
			{
				return false;
			}
		}
		if (text.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dzd()))
		{
			environmental = ExpectedSweepCauses;
			foreach (string value2 in environmental)
			{
				if (text.Contains(value2))
				{
					return false;
				}
			}
		}
		environmental = AlwaysImportant;
		foreach (string value3 in environmental)
		{
			if (text.Contains(value3))
			{
				return true;
			}
		}
		return level == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZK();
	}

	internal static bool IsEnvironmentalApiFailure(string message)
	{
		if (!message.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dzE(), StringComparison.Ordinal))
		{
			return false;
		}
		int num = message.IndexOf(' ', 4);
		if (num < 0)
		{
			return false;
		}
		string[] environmentalApiFailureMarkers = EnvironmentalApiFailureMarkers;
		foreach (string text in environmentalApiFailureMarkers)
		{
			if (string.CompareOrdinal(message, num, text, 0, text.Length) == 0)
			{
				return true;
			}
		}
		return false;
	}

	internal static string Signature(string message)
	{
		string input = Regex.Replace(message, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dze(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Co());
		input = Regex.Replace(input, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DcW(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bZC());
		input = Regex.Replace(input, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bwd(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET()).Trim();
		if (input.Length > 160)
		{
			return input.Substring(0, 160);
		}
		return input;
	}

	private bool TryReserve(string sig, out Reservation? reservation)
	{
		reservation = null;
		AgentSettings settings = _settings.Settings;
		DateTime utcNow = DateTime.UtcNow;
		string text = utcNow.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DUL(), CultureInfo.InvariantCulture);
		if (settings.LogReportDayUtc != text)
		{
			settings.LogReportDayUtc = text;
			settings.LogReportCountToday = 0;
		}
		if (settings.LogReportCountToday >= 3)
		{
			return false;
		}
		AgentSettings agentSettings = settings;
		if (agentSettings.LogReportSeen == null)
		{
			Dictionary<string, string> dictionary2 = (agentSettings.LogReportSeen = new Dictionary<string, string>());
		}
		if (settings.LogReportSeen.TryGetValue(sig, out var value) && DateTime.TryParse(value, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out var result) && utcNow - result < SignatureCooldown)
		{
			return false;
		}
		string text2 = utcNow.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aNy());
		settings.LogReportSeen[sig] = text2;
		if (settings.LogReportSeen.Count > 60)
		{
			foreach (string item in settings.LogReportSeen.OrderBy((KeyValuePair<string, string> kv) => kv.Value).Take(20).Select(delegate(KeyValuePair<string, string> kv)
			{
				KeyValuePair<string, string> keyValuePair = kv;
				return keyValuePair.Key;
			})
				.ToList())
			{
				settings.LogReportSeen.Remove(item);
			}
		}
		settings.LogReportCountToday++;
		_settings.Save();
		reservation = new Reservation(sig, text2, text);
		return true;
	}

	private void Rollback(Reservation? r)
	{
		if ((object)r == null)
		{
			return;
		}
		lock (_gate)
		{
			AgentSettings settings = _settings.Settings;
			if (settings.LogReportDayUtc == r.DayUtc && settings.LogReportCountToday > 0)
			{
				settings.LogReportCountToday--;
			}
			Dictionary<string, string> logReportSeen = settings.LogReportSeen;
			if (logReportSeen != null && logReportSeen.TryGetValue(r.Sig, out var value) && value == r.StampIso)
			{
				logReportSeen.Remove(r.Sig);
			}
			_settings.Save();
		}
	}

	private static bool KeepsReservation(SendOutcome outcome)
	{
		if (outcome == SendOutcome.Ok || (uint)(outcome - 4) <= 1u)
		{
			return true;
		}
		return false;
	}

	internal static IEnumerable<(string Outcome, bool Keeps)> ReservationPolicy()
	{
		return Enum.GetValues<SendOutcome>().Select(delegate(SendOutcome o)
		{
			SendOutcome sendOutcome = o;
			return (sendOutcome.ToString(), KeepsReservation(o));
		});
	}

	private async Task SendAsync()
	{
		Reservation reserved = _reserved;
		string trigger = _pendingTrigger ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		try
		{
			await Task.Delay(SettleDelay).ConfigureAwait(continueOnCapturedContext: false);
			SendOutcome sendOutcome = await SendPackageAsync(trigger, spoolOnFailure: true).ConfigureAwait(continueOnCapturedContext: false);
			if (KeepsReservation(sendOutcome))
			{
				LogService.Info(sendOutcome switch
				{
					SendOutcome.Ok => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GgY(), 
					SendOutcome.ThrottledStored => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ggy(), 
					_ => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GgZ(), 
				});
			}
			else
			{
				Rollback(reserved);
				LogService.Info(sendOutcome switch
				{
					SendOutcome.Failed => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ggz(), 
					SendOutcome.NotConfigured => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GHA(), 
					_ => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GHa(), 
				});
			}
		}
		catch (Exception ex)
		{
			Rollback(reserved);
			LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GHB() + ex.GetType().Name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
		}
		finally
		{
			_reserved = null;
			_sending = false;
		}
	}

	internal static (string Uuid, string Token)? AccountIdentity()
	{
		DeviceTokenStore.Saved saved = DeviceTokenStore.Load();
		if ((object)saved == null || !saved.Complete || string.IsNullOrEmpty(saved.DeviceUuid) || string.IsNullOrEmpty(saved.Token))
		{
			return null;
		}
		return (saved.DeviceUuid, saved.Token);
	}

	private async Task<SendOutcome> SendPackageAsync(string trigger, bool spoolOnFailure, (string Name, byte[] Bytes)? extra = null)
	{
		if (!AccountIdentity().HasValue)
		{
			return SendOutcome.NotConfigured;
		}
		string gz = await Task.Run(() => ReadLogGzipBase64(extra)).ConfigureAwait(continueOnCapturedContext: false);
		if (extra.HasValue && gz != null && gz.Length > 2097152)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(88, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GHb());
			defaultInterpolatedStringHandler.AppendFormatted(extra.Value.Name);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ebp());
			defaultInterpolatedStringHandler.AppendFormatted(gz.Length / 1024);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GHC());
			LogService.Warn(defaultInterpolatedStringHandler.ToStringAndClear());
			gz = await Task.Run(() => ReadLogGzipBase64()).ConfigureAwait(continueOnCapturedContext: false);
		}
		if (gz == null)
		{
			return SendOutcome.NoPayload;
		}
		SendOutcome sendOutcome = await PostPackageAsync(trigger, gz).ConfigureAwait(continueOnCapturedContext: false);
		if (sendOutcome != SendOutcome.Failed || !spoolOnFailure)
		{
			return sendOutcome;
		}
		if (SpoolWrite(trigger, gz, null))
		{
			return SendOutcome.Spooled;
		}
		if (gz.Length > 0 && gz.Length <= 2097152)
		{
			CountLostPackage(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GHc());
		}
		return sendOutcome;
	}

	private async Task<SendOutcome> PostPackageAsync(string trigger, string gzBase64)
	{
		LogService.Info("LogAlert: upload disabled by policy (local only) trigger=" + trigger);
		return SendOutcome.Ok;
		if (true)
		{
			return SendOutcome.Failed;
		}
		AgentSettings s = _settings.Settings;
		(string, string)? tuple = AccountIdentity();
		if (tuple.HasValue)
		{
			(string, string) valueOrDefault = tuple.GetValueOrDefault();
			string item = valueOrDefault.Item1;
			string item2 = valueOrDefault.Item2;
			ApiResult<SimpleResponse> apiResult = await _api.LogReportAsync(new LogReportRequest(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ggv(), item, item2, AppInfo.Version, trigger, gzBase64, s.LogReportsLostCount)).ConfigureAwait(continueOnCapturedContext: false);
			if (apiResult != null && apiResult.TransportOk)
			{
				SimpleResponse data = apiResult.Data;
				if (data != null && data.Ok)
				{
					bool num = string.Equals(apiResult.Data.Status, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GgW(), StringComparison.OrdinalIgnoreCase);
					if (s.LogReportsLostCount > 0)
					{
						DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(46, 1);
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ggw());
						defaultInterpolatedStringHandler.AppendFormatted(s.LogReportsLostCount);
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GgX());
						LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear());
						s.LogReportsLostCount = 0;
						_settings.Save();
					}
					if (num)
					{
						LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ggx());
						return SendOutcome.ThrottledStored;
					}
					return SendOutcome.Ok;
				}
			}
			return SendOutcome.Failed;
		}
		return SendOutcome.NotConfigured;
	}

	private static FileInfo[] SpoolFiles()
	{
		DirectoryInfo directoryInfo = new DirectoryInfo(SpoolDir);
		if (!directoryInfo.Exists)
		{
			return Array.Empty<FileInfo>();
		}
		FileInfo[] files = directoryInfo.GetFiles(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dzF());
		Array.Sort(files, (FileInfo a, FileInfo b) => string.CompareOrdinal(a.Name, b.Name));
		return files;
	}

	private static string SpoolStampName(string stampIso)
	{
		DateTime result;
		return (DateTime.TryParse(stampIso, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out result) ? result.ToUniversalTime() : DateTime.UtcNow).ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dzf(), CultureInfo.InvariantCulture);
	}

	private bool SpoolWrite(string trigger, string gzBase64, string? keepStampIso)
	{
		bool result = false;
		try
		{
			if (gzBase64.Length == 0 || gzBase64.Length > 2097152)
			{
				if (keepStampIso == null && gzBase64.Length > 0)
				{
					CountLostPackage(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DJu());
				}
				return false;
			}
			lock (_spoolGate)
			{
				Directory.CreateDirectory(SpoolDir);
				string text = keepStampIso ?? DateTime.UtcNow.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aNy());
				string text2 = SpoolStampName(text);
				string text3 = Path.Combine(SpoolDir, text2 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dzG());
				for (int i = 1; i < 100; i++)
				{
					if (!File.Exists(text3))
					{
						break;
					}
					text3 = Path.Combine(SpoolDir, text2 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bw() + i + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dzG());
				}
				string text4 = text3 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.iU();
				File.WriteAllLines(text4, new string[4]
				{
					_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Uk(),
					text,
					OneLine(trigger),
					gzBase64
				});
				File.Move(text4, text3, overwrite: true);
				result = true;
				FileInfo[] array = SpoolFiles();
				for (int j = 0; j < array.Length - 8; j++)
				{
					try
					{
						array[j].Delete();
					}
					catch
					{
						continue;
					}
					CountLostPackage(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dzg());
				}
			}
		}
		catch
		{
		}
		return result;
	}

	private (string Stamp, string Trigger, string Payload, string Sending)? SpoolTake()
	{
		try
		{
			lock (_spoolGate)
			{
				FileInfo[] array = SpoolFiles();
				foreach (FileInfo fileInfo in array)
				{
					string[] array2;
					try
					{
						array2 = File.ReadAllLines(fileInfo.FullName);
					}
					catch
					{
						continue;
					}
					string text = fileInfo.FullName + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dzH();
					try
					{
						File.Move(fileInfo.FullName, text);
					}
					catch
					{
						continue;
					}
					try
					{
						File.SetLastWriteTimeUtc(text, DateTime.UtcNow);
					}
					catch
					{
					}
					if (array2.Length >= 4 && array2[0] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Uk() && array2[3].Length > 0)
					{
						return (array2[1], array2[2], array2[3], text);
					}
					if (SpoolDrop(text))
					{
						CountLostPackage(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dzh());
					}
				}
				return null;
			}
		}
		catch
		{
			return null;
		}
	}

	private void SpoolPutBack(string sendingPath)
	{
		lock (_spoolGate)
		{
			try
			{
				int length = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dzH().Length;
				File.Move(sendingPath, sendingPath.Substring(0, sendingPath.Length - length), overwrite: true);
			}
			catch
			{
			}
		}
	}

	private bool SpoolDrop(string sendingPath)
	{
		lock (_spoolGate)
		{
			try
			{
				File.Delete(sendingPath);
				return !File.Exists(sendingPath);
			}
			catch
			{
				return false;
			}
		}
	}

	private void ReclaimOrphanedSends()
	{
		try
		{
			DirectoryInfo directoryInfo = new DirectoryInfo(SpoolDir);
			if (!directoryInfo.Exists)
			{
				return;
			}
			lock (_spoolGate)
			{
				FileInfo[] files = directoryInfo.GetFiles(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dzI());
				foreach (FileInfo fileInfo in files)
				{
					if (!(DateTime.UtcNow - fileInfo.LastWriteTimeUtc < SpoolRetryPeriod))
					{
						SpoolPutBack(fileInfo.FullName);
						LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dzi());
					}
				}
			}
		}
		catch
		{
		}
	}

	private void DiscardSpool()
	{
		try
		{
			lock (_spoolGate)
			{
				if (!File.Exists(LegacySpoolPath) && !Directory.Exists(SpoolDir))
				{
					return;
				}
				try
				{
					File.Delete(LegacySpoolPath);
				}
				catch
				{
				}
				try
				{
					if (Directory.Exists(SpoolDir))
					{
						Directory.Delete(SpoolDir, recursive: true);
					}
				}
				catch
				{
				}
				LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dzJ());
			}
		}
		catch
		{
		}
	}

	private async Task FlushSpoolAsync()
	{
		if (Interlocked.Exchange(ref _flushing, 1) == 1)
		{
			return;
		}
		try
		{
			if (!_settings.Settings.AutoLogReportOn)
			{
				DiscardSpool();
				return;
			}
			ReclaimOrphanedSends();
			MigrateLegacySpool();
			await Task.Delay(SpoolRetryDelay).ConfigureAwait(continueOnCapturedContext: false);
			string sending;
			while (true)
			{
				(string, string, string, string)? tuple = SpoolTake();
				if (!tuple.HasValue)
				{
					return;
				}
				string s;
				string text;
				string gzBase;
				(s, text, gzBase, sending) = tuple.Value;
				if (!DateTime.TryParse(s, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out var result) || DateTime.UtcNow - result > SpoolMaxAge)
				{
					if (SpoolDrop(sending))
					{
						_settings.Settings.LogReportsLostCount++;
						_settings.Save();
						LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ggs());
					}
					continue;
				}
				if (!_settings.Settings.AutoLogReportOn)
				{
					SpoolPutBack(sending);
					return;
				}
				bool delivered = false;
				try
				{
					SendOutcome sendOutcome = await PostPackageAsync(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GgT() + text, gzBase).ConfigureAwait(continueOnCapturedContext: false);
					bool flag = ((sendOutcome == SendOutcome.Ok || sendOutcome == SendOutcome.ThrottledStored) ? true : false);
					delivered = flag;
				}
				catch (Exception ex)
				{
					LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ggt() + ex.GetType().Name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
				}
				if (!delivered)
				{
					break;
				}
				SpoolDrop(sending);
				LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GgU());
			}
			SpoolPutBack(sending);
			LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ggu());
		}
		catch (Exception ex2)
		{
			LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GgV() + ex2.GetType().Name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
		}
		finally
		{
			Interlocked.Exchange(ref _flushing, 0);
		}
	}

	private void MigrateLegacySpool()
	{
		try
		{
			string[] array;
			lock (_spoolGate)
			{
				if (!File.Exists(LegacySpoolPath))
				{
					return;
				}
				array = File.ReadAllLines(LegacySpoolPath);
			}
			if (array.Length < 4 || array[0] != _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Uk() || array[3].Length == 0 || array[3].Length > 2097152)
			{
				File.Delete(LegacySpoolPath);
				CountLostPackage(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dzj());
			}
			else if (!SpoolWrite(array[2], array[3], array[1]))
			{
				if (!_legacyMigrateFailedLogged)
				{
					_legacyMigrateFailedLogged = true;
					LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dzK());
				}
			}
			else
			{
				File.Delete(LegacySpoolPath);
			}
		}
		catch
		{
		}
	}

	private static string OneLine(string s)
	{
		string text = s.Replace('\r', ' ').Replace('\n', ' ').Trim();
		if (text.Length == 0)
		{
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bw();
		}
		if (text.Length > 400)
		{
			return text.Substring(0, 400);
		}
		return text;
	}

	private void CountLostPackage(string why)
	{
		_settings.Settings.LogReportsLostCount++;
		_settings.Save();
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(62, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dzk());
		defaultInterpolatedStringHandler.AppendFormatted(why);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dzL());
		defaultInterpolatedStringHandler.AppendFormatted(_settings.Settings.LogReportsLostCount);
		LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear());
	}

	internal static string? HwReportBlock(string[] lines)
	{
		int num = -1;
		for (int num2 = lines.Length - 1; num2 >= 0; num2--)
		{
			if (lines[num2].Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dzl(), StringComparison.Ordinal))
			{
				num = num2;
				break;
			}
		}
		if (num < 0)
		{
			return null;
		}
		int num3 = num;
		int num4 = 0;
		int num5 = num - 1;
		while (num5 >= 0 && num4 < 40)
		{
			if (lines[num5].Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dzl(), StringComparison.Ordinal))
			{
				num3 = num5;
				num4 = 0;
			}
			else
			{
				num4++;
			}
			num5--;
		}
		return string.Join(Environment.NewLine, lines[num3..(num + 1)]);
	}

	internal static (string Name, byte[] Bytes)? NewestHwReportBytes()
	{
		try
		{
			string text;
			using (FileStream stream = new FileStream(LogService.LogFilePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete))
			{
				using StreamReader streamReader = new StreamReader(stream, Encoding.UTF8);
				text = streamReader.ReadToEnd();
			}
			string text2 = HwReportBlock(text.Split('\n'));
			if (text2 == null || text2.Length <= 0)
			{
				return null;
			}
			byte[] array = Encoding.UTF8.GetBytes(text2);
			if (array.Length > 65536)
			{
				array = array[^65536..];
			}
			return (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.zj(), array);
		}
		catch
		{
			return null;
		}
	}

	internal static (string Name, byte[] Bytes)? NewestJournalBytes()
	{
		try
		{
			string directoryName = Path.GetDirectoryName(LogService.LogFilePath);
			if (string.IsNullOrEmpty(directoryName) || !Directory.Exists(directoryName))
			{
				return null;
			}
			FileInfo fileInfo = (from f in new DirectoryInfo(directoryName).GetFiles(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dzM())
				orderby f.LastWriteTimeUtc descending
				select f).FirstOrDefault();
			if (fileInfo == null || fileInfo.Length == 0L)
			{
				return null;
			}
			using FileStream fileStream = new FileStream(fileInfo.FullName, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
			int num = (int)Math.Min(fileInfo.Length, 2097152L);
			fileStream.Seek(fileInfo.Length - num, SeekOrigin.Begin);
			byte[] array = new byte[num];
			int num2 = fileStream.Read(array, 0, num);
			return (num2 <= 0) ? null : new(string, byte[])?((fileInfo.Name, (num2 == num) ? array : array[..num2]));
		}
		catch
		{
			return null;
		}
	}

	internal static string? BuildLogPackageBase64((string Name, byte[] Bytes)? extra = null)
	{
		return ReadLogGzipBase64(extra);
	}

	private static string? ReadLogGzipBase64((string Name, byte[] Bytes)? extra = null)
	{
		try
		{
			byte[] bytes = Encoding.UTF8.GetBytes(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BVE() + Environment.NewLine);
			byte[] bytes2 = Encoding.UTF8.GetBytes(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dzm() + Environment.NewLine);
			byte[] array = ReadTailBytes(LogService.LogFilePath, 1048576 - bytes.Length);
			int num = 1048576 - bytes.Length - ((array != null) ? array.Length : 0) - bytes2.Length;
			byte[] array2 = ((num > 4096) ? ReadTailBytes(LogService.OldLogFilePath, num) : null);
			if ((array == null || array.Length == 0) && (array2 == null || array2.Length == 0))
			{
				if (extra.HasValue)
				{
					byte[] item = extra.GetValueOrDefault().Bytes;
					if (item != null && item.Length != 0)
					{
						goto IL_00b0;
					}
				}
				return null;
			}
			goto IL_00b0;
			IL_00b0:
			(string, byte[])? tuple = NewestJournalBytes();
			byte[] array3;
			using (MemoryStream memoryStream = new MemoryStream())
			{
				if (array2 != null && array2.Length != 0)
				{
					memoryStream.Write(bytes2, 0, bytes2.Length);
					memoryStream.Write(array2, 0, array2.Length);
				}
				if (array != null && array.Length != 0)
				{
					memoryStream.Write(bytes, 0, bytes.Length);
					memoryStream.Write(array, 0, array.Length);
				}
				if (tuple.HasValue)
				{
					byte[] item2 = tuple.GetValueOrDefault().Item2;
					if (item2 != null && item2.Length != 0)
					{
						byte[] bytes3 = Encoding.UTF8.GetBytes(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.zl() + tuple.Value.Item1 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.zM() + Environment.NewLine);
						memoryStream.Write(bytes3, 0, bytes3.Length);
						memoryStream.Write(tuple.Value.Item2, 0, tuple.Value.Item2.Length);
					}
				}
				if (extra.HasValue)
				{
					byte[] item3 = extra.GetValueOrDefault().Bytes;
					if (item3 != null && item3.Length != 0)
					{
						byte[] bytes4 = Encoding.UTF8.GetBytes(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.zl() + extra.Value.Name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.zM() + Environment.NewLine);
						memoryStream.Write(bytes4, 0, bytes4.Length);
						memoryStream.Write(extra.Value.Bytes, 0, extra.Value.Bytes.Length);
					}
				}
				array3 = memoryStream.ToArray();
			}
			using MemoryStream memoryStream2 = new MemoryStream();
			using (GZipStream gZipStream = new GZipStream(memoryStream2, CompressionLevel.Optimal, leaveOpen: true))
			{
				gZipStream.Write(array3, 0, array3.Length);
			}
			return Convert.ToBase64String(memoryStream2.ToArray());
		}
		catch
		{
			return null;
		}
	}

	private static byte[]? ReadTailBytes(string path, int maxBytes)
	{
		if (maxBytes <= 0)
		{
			return null;
		}
		try
		{
			if (!File.Exists(path))
			{
				return null;
			}
			using FileStream fileStream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
			long length = fileStream.Length;
			if (length == 0L)
			{
				return null;
			}
			int num = (int)Math.Min(length, maxBytes);
			fileStream.Seek(length - num, SeekOrigin.Begin);
			byte[] array = new byte[num];
			int i;
			int num2;
			for (i = 0; i < num; i += num2)
			{
				num2 = fileStream.Read(array, i, num - i);
				if (num2 <= 0)
				{
					break;
				}
			}
			if (i <= 0)
			{
				return null;
			}
			if (i != num)
			{
				Array.Resize(ref array, i);
			}
			if (num < length)
			{
				int num3 = Array.IndexOf(array, (byte)10);
				if (num3 >= 0 && num3 + 1 < array.Length)
				{
					array = array[(num3 + 1)..];
				}
			}
			return array;
		}
		catch
		{
			return null;
		}
	}

	public void ReportAbnormalPreviousSession(string reason)
	{
		if (!_settings.Settings.AutoLogReportOn)
		{
			return;
		}
		AgentSettings settings = _settings.Settings;
		string today = DateTime.UtcNow.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DUL(), CultureInfo.InvariantCulture);
		if (settings.LogReportCrashDayUtc != today)
		{
			settings.LogReportCrashDayUtc = today;
			settings.LogReportCrashCountToday = 0;
		}
		if (settings.LogReportCrashCountToday >= 2)
		{
			LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dzN());
			return;
		}
		settings.LogReportCrashCountToday++;
		_settings.Save();
		LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dzn() + reason + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dzO());
		Task.Run(async delegate
		{
			_ = 1;
			try
			{
				await Task.Delay(TimeSpan.FromSeconds(25.0)).ConfigureAwait(continueOnCapturedContext: false);
				(string Name, byte[] Bytes)? dump = null;
				string dumpPath = CrashDumpService.FindForPreviousSession(RunMarkerService.PreviousPid, RunMarkerService.PreviousLastSeenUtc);
				if (dumpPath != null)
				{
					dump = CrashDumpService.Package(dumpPath);
					string message;
					if (dump.HasValue)
					{
						DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(44, 2);
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gJE());
						defaultInterpolatedStringHandler.AppendFormatted(Path.GetFileName(dumpPath));
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gJe());
						defaultInterpolatedStringHandler.AppendFormatted(dump.Value.Bytes.Length / 1024);
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gJF());
						message = defaultInterpolatedStringHandler.ToStringAndClear();
					}
					else
					{
						message = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gJE() + Path.GetFileName(dumpPath) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gJf();
					}
					LogService.Info(message);
				}
				else
				{
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(53, 1);
					defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gJG());
					defaultInterpolatedStringHandler2.AppendFormatted(RunMarkerService.PreviousPid);
					defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
					LogService.Info(defaultInterpolatedStringHandler2.ToStringAndClear());
				}
				SendOutcome sendOutcome = await SendPackageAsync(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gJg() + reason, spoolOnFailure: true, dump).ConfigureAwait(continueOnCapturedContext: false);
				if (sendOutcome == SendOutcome.Ok && dumpPath != null && dump.HasValue)
				{
					CrashDumpService.Delete(dumpPath);
				}
				CrashDumpService.Prune();
				if (!KeepsReservation(sendOutcome))
				{
					RollbackCrashSlot(today);
				}
				LogService.Info(sendOutcome switch
				{
					SendOutcome.Ok => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gJH(), 
					SendOutcome.ThrottledStored => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gJh(), 
					SendOutcome.Spooled => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gJI(), 
					_ => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gJi(), 
				});
			}
			catch (Exception ex)
			{
				RollbackCrashSlot(today);
				LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gJJ() + ex.GetType().Name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gJj());
			}
		});
	}

	private void RollbackCrashSlot(string reservedDay)
	{
		try
		{
			AgentSettings settings = _settings.Settings;
			if (!(settings.LogReportCrashDayUtc != reservedDay) && settings.LogReportCrashCountToday > 0)
			{
				settings.LogReportCrashCountToday--;
				_settings.Save();
			}
		}
		catch
		{
		}
	}

	public async Task<bool> SendManualAsync(string reason)
	{
		return await SendPackageAsync(reason, spoolOnFailure: false).ConfigureAwait(continueOnCapturedContext: false) == SendOutcome.Ok;
	}
}
