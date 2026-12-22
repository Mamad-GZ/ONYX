using System;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ONYX.App.Models;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services;

public sealed class AccountSyncService : IDisposable
{
	public enum BeatDecision
	{
		Apply,
		Skip,
		AuthLost
	}

	public readonly record struct BeatOutcome(BeatDecision Decision, AccountHeartbeatResponse? Data, string Why, int? NextPollSeconds)
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.frY());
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
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fry());
			builder.Append(Decision.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fC());
			builder.Append(Data);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MO());
			builder.Append((object?)Why);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.frZ());
			builder.Append(NextPollSeconds.ToString());
			return true;
		}
	}

	private const int DefaultIntervalMs = 300000;

	private const int MinIntervalMs = 2000;

	private const int MaxIntervalMs = 900000;

	private const int KickFloorSeconds = 30;

	private const int FailFloorMs = 60000;

	private const double JitterFrac = 0.1;

	private const int JitterCapMs = 45000;

	private const int RefreshWhenDaysLeftBelow = 30;

	private readonly AgentSettingsService _settings;

	private readonly AccountApiClient _api;

	private Task<DeviceFingerprintPayload?>? _fpTask;

	private DeviceFingerprintPayload? _fp;

	private bool _pingGiftFingerprintRequestedThisRun;

	private bool _pingGiftFingerprintPending;

	private int _pingGiftFingerprintCollectionAttempts;

	private const int PingGiftFingerprintMaxCollectionAttempts = 2;

	private Task<SubmitSpecsRequest?>? _specsTask;

	private bool _specsBusy;

	private bool _tgBusy;

	private bool _tgAnsweredThisRun;

	private readonly Timer _timer;

	private readonly Random _rng = new Random();

	private bool _busy;

	private bool _warnedUnreadable;

	private int _fails;

	private int _baseIntervalMs = 300000;

	private DateTime _lastAttemptUtc = DateTime.MinValue;

	private Timer? _sessionTimer;

	private bool _sessionPollBusy;

	private int _sessionGeneration;

	public Func<DeviceFingerprintPayload>? FingerprintCollector { get; set; }

	public Func<SubmitSpecsRequest>? SpecsCollector { get; set; }

	public event Action<AccountHeartbeatResponse>? Beat;

	public event Action? AuthLost;

	public event Action? SignedOut;

	public event Action? SessionRevoked;

	public AccountSyncService(AgentSettingsService settings, AccountApiClient api)
	{
		_settings = settings;
		_api = api;
		_timer = new Timer
		{
			Interval = 300000
		};
		_timer.Tick += async delegate
		{
			try
			{
				await BeatAsync(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.frz()).ConfigureAwait(continueOnCapturedContext: true);
			}
			catch (Exception ex)
			{
				LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fSA() + ex.GetType().Name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET() + ex.Message);
			}
		};
	}

	private DeviceFingerprintPayload? FingerprintIfNeeded()
	{
		if (_settings.Settings.AccountFingerprintOk && !_pingGiftFingerprintPending)
		{
			return null;
		}
		if ((object)_fp != null)
		{
			return _fp;
		}
		Func<DeviceFingerprintPayload> collector = FingerprintCollector;
		if (collector == null)
		{
			return null;
		}
		if (_fpTask == null)
		{
			if (_pingGiftFingerprintPending)
			{
				if (_pingGiftFingerprintCollectionAttempts >= 2)
				{
					return null;
				}
				_pingGiftFingerprintCollectionAttempts++;
			}
			_fpTask = Task.Run(delegate
			{
				try
				{
					return collector();
				}
				catch (Exception ex)
				{
					LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fSa() + ex.GetType().Name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET() + ex.Message);
					return (DeviceFingerprintPayload)null;
				}
			});
			return null;
		}
		if (!_fpTask.IsCompleted)
		{
			return null;
		}
		_fp = ((_fpTask.Status == TaskStatus.RanToCompletion) ? _fpTask.Result : null);
		if ((object)_fp == null)
		{
			_fpTask = null;
			if (_pingGiftFingerprintPending && _pingGiftFingerprintCollectionAttempts >= 2)
			{
				_pingGiftFingerprintPending = false;
			}
		}
		return _fp;
	}

	private void ObserveAcceptedFingerprintResponse(AccountHeartbeatResponse data, bool fingerprintSent)
	{
		if (fingerprintSent && data.FingerprintOk.GetValueOrDefault() == 1)
		{
			if (!_settings.Settings.AccountFingerprintOk)
			{
				_settings.Settings.AccountFingerprintOk = true;
				_settings.Save();
				LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dlu());
			}
			_fp = null;
			_pingGiftFingerprintPending = false;
		}
		if (InstallationIdentity.Current.IsGlobal)
		{
			return;
		}
		if (_pingGiftFingerprintPending && data.PingDeviceGiftFingerprintRequired == 0)
		{
			_pingGiftFingerprintPending = false;
			_fp = null;
			Task<DeviceFingerprintPayload> fpTask = _fpTask;
			if (fpTask != null && fpTask.IsCompleted)
			{
				_fpTask = null;
			}
		}
		if (data.PingDeviceGiftFingerprintRequired.GetValueOrDefault() != 1 || _pingGiftFingerprintRequestedThisRun)
		{
			return;
		}
		_pingGiftFingerprintRequestedThisRun = true;
		if (!fingerprintSent)
		{
			_pingGiftFingerprintPending = true;
			_pingGiftFingerprintCollectionAttempts = ((_fpTask != null && !_fpTask.IsCompleted) ? 1 : 0);
			_fp = null;
			Task<DeviceFingerprintPayload> fpTask2 = _fpTask;
			if (fpTask2 != null && fpTask2.IsCompleted)
			{
				_fpTask = null;
			}
		}
	}

	private async Task TrySubmitSpecsAsync(string deviceUuid, string token)
	{
		if (_specsBusy || _settings.Settings.AccountSpecsSubmitted)
		{
			return;
		}
		Func<SubmitSpecsRequest> collector = SpecsCollector;
		if (collector == null)
		{
			return;
		}
		if (_specsTask == null)
		{
			_specsTask = Task.Run(delegate
			{
				try
				{
					return collector();
				}
				catch (Exception ex2)
				{
					LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fSB() + ex2.GetType().Name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET() + ex2.Message);
					return (SubmitSpecsRequest)null;
				}
			});
		}
		else
		{
			if (!_specsTask.IsCompleted)
			{
				return;
			}
			SubmitSpecsRequest submitSpecsRequest = ((_specsTask.Status == TaskStatus.RanToCompletion) ? _specsTask.Result : null);
			if ((object)submitSpecsRequest != null)
			{
				_specsBusy = true;
				try
				{
					ApiResult<SimpleResponse> apiResult = await _api.SubmitSpecsAsync(submitSpecsRequest with
					{
						DeviceUuid = deviceUuid,
						DeviceToken = token
					}).ConfigureAwait(continueOnCapturedContext: true);
					if (apiResult.TransportOk)
					{
						SimpleResponse data = apiResult.Data;
						if (data != null && data.Ok)
						{
							_settings.Settings.AccountSpecsSubmitted = true;
							_settings.Save();
							_specsTask = null;
							LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fSQ());
						}
					}
					return;
				}
				catch (Exception ex)
				{
					LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fSq() + ex.GetType().Name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET() + ex.Message);
					return;
				}
				finally
				{
					_specsBusy = false;
				}
			}
			_specsTask = null;
		}
	}

	private async Task TryReportTelegramAsync(string deviceUuid, string token)
	{
		if (_tgBusy || _tgAnsweredThisRun)
		{
			return;
		}
		long local = _settings.Settings.TelegramId;
		long accountTelegramId = _settings.Settings.AccountTelegramId;
		if (local == accountTelegramId)
		{
			return;
		}
		_tgBusy = true;
		try
		{
			if (local > 0)
			{
				ApiResult<AccountTelegramResponse> apiResult = await _api.TelegramLinkAsync(new AccountTelegramLinkRequest(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fSM(), deviceUuid, token, local)).ConfigureAwait(continueOnCapturedContext: true);
				if (apiResult.TransportOk && apiResult.Data != null)
				{
					_tgAnsweredThisRun = true;
					if (apiResult.Data.Ok && apiResult.Data.TelegramStatus == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kH())
					{
						_settings.Settings.AccountTelegramId = local;
						_settings.Save();
						LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fSm());
					}
					else if (apiResult.Data.Ok)
					{
						LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fSN() + (apiResult.Data.TelegramStatus ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oj()) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fSn());
					}
					else
					{
						LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fSO() + (apiResult.Data.Error ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oj()));
					}
				}
				return;
			}
			ApiResult<AccountTelegramResponse> apiResult2 = await _api.TelegramUnlinkAsync(new AccountTelegramUnlinkRequest(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fSo(), deviceUuid, token, accountTelegramId)).ConfigureAwait(continueOnCapturedContext: true);
			if (apiResult2.TransportOk && apiResult2.Data != null)
			{
				_tgAnsweredThisRun = true;
				if (apiResult2.Data.Ok)
				{
					_settings.Settings.AccountTelegramId = 0L;
					_settings.Save();
					LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fSP());
				}
			}
		}
		catch (Exception ex)
		{
			LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fSp() + ex.GetType().Name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET() + ex.Message);
		}
		finally
		{
			_tgBusy = false;
		}
	}

	public void Start()
	{
		if (!_timer.Enabled)
		{
			_timer.Start();
			StartSessionWatch();
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(29, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DlV());
			defaultInterpolatedStringHandler.AppendFormatted(300);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cHF());
			LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear());
		}
	}

	public void Stop()
	{
		StopSessionWatch();
		if (_timer.Enabled)
		{
			_timer.Stop();
			LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dlv());
		}
	}

	public async Task KickAsync(string reason)
	{
		if (!_timer.Enabled || (DateTime.UtcNow - _lastAttemptUtc).TotalSeconds < 30.0)
		{
			return;
		}
		LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fSg() + reason + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
		try
		{
			await BeatAsync(reason).ConfigureAwait(continueOnCapturedContext: true);
		}
		catch (Exception ex)
		{
			LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fSH() + ex.GetType().Name);
		}
	}

	public async Task RetryNowAsync()
	{
		_api.Breaker?.Rearm(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Sb());
		_lastAttemptUtc = DateTime.MinValue;
		await KickAsync(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Sb()).ConfigureAwait(continueOnCapturedContext: true);
	}

	public void Rearm(string reason)
	{
		_api.Breaker?.Rearm(reason);
		if (_fails != 0)
		{
			_fails = 0;
			ApplyInterval();
		}
	}

	private async Task BeatAsync(string why)
	{
		if (_busy)
		{
			return;
		}
		var (tokenState, saved) = DeviceTokenStore.Read();
		if (tokenState == DeviceTokenStore.TokenState.Unreadable)
		{
			if (!_warnedUnreadable)
			{
				_warnedUnreadable = true;
				LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fSb());
			}
			return;
		}
		_warnedUnreadable = false;
		if ((object)saved != null && saved.Complete)
		{
			DeviceTokenStore.Saved acct = saved;
			_busy = true;
			_lastAttemptUtc = DateTime.UtcNow;
			try
			{
				if (acct.UserId <= 0)
				{
					await MaybeRefreshTokenAsync(0, recoverIdentity: true).ConfigureAwait(continueOnCapturedContext: true);
					DeviceTokenStore.Saved saved2 = DeviceTokenStore.Load();
					if ((object)saved2 == null || !saved2.Complete || saved2.UserId <= 0 || saved2.DeviceUuid != acct.DeviceUuid)
					{
						RegisterFailure(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fSD(), null);
						return;
					}
					acct = saved2;
				}
				HeartbeatRequest r = new HeartbeatRequest(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.xm(), acct.DeviceUuid, acct.Token, AppInfo.Version);
				DeviceFingerprintPayload fp = FingerprintIfNeeded();
				(string Source, string EngineGen) tuple2 = TuneRecipeService.CacheTelemetry(_settings);
				string item = tuple2.Source;
				string item2 = tuple2.EngineGen;
				string gpuShadowVerdict = _settings.Settings.GpuShadowVerdict;
				DateTimeOffset clockRequestUtc = DateTimeOffset.UtcNow;
				long clockRequestTick = Stopwatch.GetTimestamp();
				ApiResult<AccountHeartbeatResponse> res = await _api.AccountHeartbeatAsync(r, fp, item, item2, string.IsNullOrEmpty(gpuShadowVerdict) ? null : gpuShadowVerdict).ConfigureAwait(continueOnCapturedContext: true);
				DateTimeOffset utcNow = DateTimeOffset.UtcNow;
				TimeSpan elapsedTime = Stopwatch.GetElapsedTime(clockRequestTick);
				BeatOutcome beatOutcome = Decide(res);
				if (DeviceTokenStore.Load() != acct)
				{
					return;
				}
				switch (beatOutcome.Decision)
				{
				case BeatDecision.Apply:
					RegisterSuccess(beatOutcome.Data);
					ObserveAcceptedFingerprintResponse(beatOutcome.Data, (object)fp != null);
					if (!_settings.Settings.AccountSpecsSubmitted)
					{
						_ = TrySubmitSpecsAsync(acct.DeviceUuid, acct.Token);
					}
					_ = TryReportTelegramAsync(acct.DeviceUuid, acct.Token);
					break;
				case BeatDecision.AuthLost:
					_fails = 0;
					RuntimeStatus.AccountFailStreak = 0;
					LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fSe());
					Stop();
					try
					{
						if (AccountHubWire.IsRevoked(beatOutcome.Data, beatOutcome.Data?.Reason))
						{
							this.SessionRevoked?.Invoke();
						}
						else
						{
							this.AuthLost?.Invoke();
						}
						break;
					}
					catch (Exception ex)
					{
						LogService.Error(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fSF(), ex);
						break;
					}
				default:
					RegisterFailure(beatOutcome.Why, beatOutcome.NextPollSeconds);
					break;
				}
				return;
			}
			finally
			{
				_busy = false;
			}
		}
		LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fSC());
		Stop();
		try
		{
			this.SignedOut?.Invoke();
		}
		catch (Exception ex2)
		{
			LogService.Error(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fSc(), ex2);
		}
	}

	public static BeatOutcome Decide(ApiResult<AccountHeartbeatResponse> res)
	{
		if (!res.TransportOk || res.Data == null)
		{
			return new BeatOutcome(BeatDecision.Skip, null, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DlW() + res.FailKind, null);
		}
		AccountHeartbeatResponse data = res.Data;
		if (data.Ok)
		{
			return new BeatOutcome(BeatDecision.Apply, data, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT(), data.NextPollSeconds);
		}
		if (string.Equals(data.Error, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.tP(), StringComparison.OrdinalIgnoreCase))
		{
			return new BeatOutcome(BeatDecision.AuthLost, data, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dlw(), null);
		}
		return new BeatOutcome(BeatDecision.Skip, data, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DlX() + (data.Error ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oj()), data.NextPollSeconds);
	}

	public static string DescribeDecision(BeatOutcome o)
	{
		return o.Decision switch
		{
			BeatDecision.Apply => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dlx(), 
			BeatDecision.AuthLost => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dly(), 
			_ => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DlZ(), 
		};
	}

	internal static string? NextGpuBoard(string? current, string? fromServer)
	{
		string text = fromServer?.Trim();
		if (string.IsNullOrEmpty(text) || text.Length > 120 || text.Any(char.IsControl))
		{
			return null;
		}
		if (!string.Equals(text, current, StringComparison.Ordinal))
		{
			return text;
		}
		return null;
	}

	private void RegisterSuccess(AccountHeartbeatResponse d)
	{
		bool flag = _fails > 0;
		_fails = 0;
		RuntimeStatus.AccountFailStreak = 0;
		_baseIntervalMs = BaseFromServer(d.NextPollSeconds);
		ApplyInterval();
		LegState.CacheTelegramService(d.TelegramService);
		string chip = GpuInfo.ShortChip(GpuInfo.PrimaryDescription);
		string text = GpuBoardIdentity.Key(GpuInfo.PrimaryPciId, chip);
		string text2 = d.GpuBoard?.Trim();
		if (text.Length > 0 && GpuBoardIdentity.Accepts(text2, chip) && (NextGpuBoard(_settings.Settings.GpuBoardName, text2) != null || _settings.Settings.GpuBoardIdentity != text))
		{
			_settings.Settings.GpuBoardName = text2;
			_settings.Settings.GpuBoardIdentity = text;
			_settings.Save();
			LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dlz() + text2);
		}
		try
		{
			this.Beat?.Invoke(d);
		}
		catch (Exception ex)
		{
			LogService.Error(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DMA(), ex);
		}
		if (flag)
		{
			LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DMa());
		}
		int? tokenExpiresInDays = d.TokenExpiresInDays;
		if (tokenExpiresInDays.HasValue)
		{
			int valueOrDefault = tokenExpiresInDays.GetValueOrDefault();
			_ = MaybeRefreshTokenAsync(valueOrDefault);
		}
	}

	private void RegisterFailure(string why, int? serverNextPollSeconds)
	{
		_fails++;
		RuntimeStatus.AccountFailStreak++;
		if (serverNextPollSeconds.HasValue)
		{
			_baseIntervalMs = BaseFromServer(serverNextPollSeconds);
		}
		int interval = _timer.Interval;
		ApplyInterval();
		if (_timer.Interval != interval)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(35, 3);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DMB());
			defaultInterpolatedStringHandler.AppendFormatted(_timer.Interval / 1000);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DMb());
			defaultInterpolatedStringHandler.AppendFormatted(_fails);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oW());
			defaultInterpolatedStringHandler.AppendFormatted(why);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
			LogService.Warn(defaultInterpolatedStringHandler.ToStringAndClear());
		}
	}

	public static int BaseFromServer(int? nextPollSeconds)
	{
		if (nextPollSeconds.HasValue)
		{
			int valueOrDefault = nextPollSeconds.GetValueOrDefault();
			if (valueOrDefault > 0)
			{
				return Math.Clamp(valueOrDefault * 1000, 2000, 900000);
			}
		}
		return 300000;
	}

	private void ApplyInterval()
	{
		int num = (((_api.Breaker?.Step ?? 0) >= 3) ? _api.Breaker.IntervalHintMs(_baseIntervalMs) : (_fails switch
		{
			0 => _baseIntervalMs, 
			1 => 15000, 
			2 => 30000, 
			3 => 60000, 
			_ => Math.Max(_baseIntervalMs, 60000), 
		}));
		int num2 = num;
		int num3 = (int)Math.Clamp((double)num2 * 0.1, 250.0, 45000.0);
		num2 = Math.Max(2000, num2 + _rng.Next(-num3, num3 + 1));
		if (_timer.Interval != num2)
		{
			_timer.Interval = num2;
		}
	}

	private async Task MaybeRefreshTokenAsync(int daysLeft, bool recoverIdentity = false)
	{
		try
		{
			if (daysLeft > 30 || daysLeft < 0)
			{
				return;
			}
			DeviceTokenStore.Saved acct = DeviceTokenStore.Load();
			if ((object)acct == null || !acct.Complete)
			{
				return;
			}
			DateTime? accountTokenRefreshAttemptUtc = LegState.AccountTokenRefreshAttemptUtc;
			TimeSpan timeSpan = ((recoverIdentity && acct.UserId <= 0) ? TimeSpan.FromMinutes(1.0) : TimeSpan.FromHours(24.0));
			if (accountTokenRefreshAttemptUtc.HasValue && DateTime.UtcNow - accountTokenRefreshAttemptUtc.Value < timeSpan)
			{
				return;
			}
			if (!DeviceTokenStore.SaveIfCurrent(acct, acct))
			{
				LogService.Error(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fSh());
				return;
			}
			LegState.MarkAccountTokenRefreshAttempt();
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(67, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fSI());
			defaultInterpolatedStringHandler.AppendFormatted(daysLeft);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fSi());
			LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear());
			ApiResult<AccountStateResponse> apiResult = await _api.AccountTokenRefreshAsync(new AccountTokenRefreshRequest(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.WP(), acct.DeviceUuid, acct.Token)).ConfigureAwait(continueOnCapturedContext: false);
			if (apiResult != null && apiResult.TransportOk)
			{
				AccountStateResponse data = apiResult.Data;
				if (data != null && data.Ok && !string.IsNullOrWhiteSpace(apiResult.Data.Token))
				{
					string deviceUuid = acct.DeviceUuid;
					string token = apiResult.Data.Token;
					long expiresAt = ((apiResult.Data.ExpiresAt > 0) ? apiResult.Data.ExpiresAt : acct.ExpiresAt);
					string callName = acct.CallName;
					string phone = acct.Phone;
					AccountUser user = apiResult.Data.User;
					if (!DeviceTokenStore.SaveIfCurrent(acct, new DeviceTokenStore.Saved(deviceUuid, token, expiresAt, callName, phone, Complete: true, (user != null && user.Id > 0) ? user.Id : acct.UserId)))
					{
						LogService.Error(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fSk());
					}
					else
					{
						LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fSL());
					}
					return;
				}
			}
			if (!apiResult.TransportOk)
			{
				LegState.ClearAccountTokenRefreshAttempt();
				LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fSJ() + apiResult.FailKind.ToString() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fSj());
			}
			else
			{
				LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fSK() + apiResult.Data?.Error + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
			}
		}
		catch (Exception ex)
		{
			LogService.WarnException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fSl(), ex);
		}
	}

	public void Dispose()
	{
		StopSessionWatch();
		_sessionTimer?.Dispose();
		_timer.Stop();
		_timer.Dispose();
	}

	private void StartSessionWatch()
	{
		if (_sessionTimer == null)
		{
			_sessionTimer = new Timer
			{
				Interval = 30000
			};
			_sessionTimer.Tick += async delegate
			{
				await CheckSessionAsync();
			};
		}
		_sessionTimer.Start();
		_ = CheckSessionAsync();
	}

	private void StopSessionWatch()
	{
		_sessionGeneration++;
		_sessionTimer?.Stop();
	}

	private async Task CheckSessionAsync()
	{
		if (_sessionPollBusy)
		{
			return;
		}
		Timer sessionTimer = _sessionTimer;
		if (sessionTimer == null || !sessionTimer.Enabled)
		{
			return;
		}
		DeviceTokenStore.Saved owner = DeviceTokenStore.Load();
		if ((object)owner == null || !owner.Complete)
		{
			return;
		}
		_sessionPollBusy = true;
		int generation = _sessionGeneration;
		try
		{
			ApiResult<AccountHubResponse> apiResult = await _api.AccountHubAsync(new AccountHubRequest
			{
				Action = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fSf(),
				DeviceUuid = owner.DeviceUuid,
				DeviceToken = owner.Token
			});
			if (generation != _sessionGeneration || DeviceTokenStore.Load() != owner || !apiResult.TransportOk)
			{
				return;
			}
			if (AccountHubWire.IsRevoked(apiResult.Data, apiResult.Data?.Reason))
			{
				Stop();
				this.SessionRevoked?.Invoke();
				return;
			}
			AccountHubResponse data = apiResult.Data;
			if (data != null && !data.Ok && data.Error == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.tP())
			{
				Stop();
				this.AuthLost?.Invoke();
			}
		}
		catch (Exception ex)
		{
			LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fSG() + ex.GetType().Name);
		}
		finally
		{
			_sessionPollBusy = false;
		}
	}
}
